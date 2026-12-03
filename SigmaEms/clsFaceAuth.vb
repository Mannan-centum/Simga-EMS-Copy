Imports System.Globalization
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>
''' Face authentication state for FrmStageOut.
'''
''' The face app runs on the station as a presence beacon and overwrites
''' C:\ProgramData\FaceAuth\presence.json every second with the person it
''' sees closest to the camera (HMAC-signed payload). This class reads
''' that file and turns it into a 3-state result:
'''
'''   Green — the logged-in user was verified recently
'''   Amber — no face / unknown face / beacon down, within grace time (warn only)
'''   Red   — a DIFFERENT enrolled person is at the station (persisting),
'''           or amber lasted too long
'''
''' Grace timers exist because operators look down at the board constantly —
''' the state must not flip on every glance away.
''' </summary>
Public Class clsFaceAuth

    Public Enum FaceState
        Green
        Amber
        Red
    End Enum

    'Paths shared with the face app beacon. The HMAC key is machine-local:
    'the beacon generates hmac.key on its first run and this class reads
    'the same file — the secret never lives in source control.
    Private Const PresenceFilePath As String = "C:\ProgramData\FaceAuth\presence.json"
    Private Const HmacKeyFilePath As String = "C:\ProgramData\FaceAuth\hmac.key"
    Private Const ScanRequestFilePath As String = "C:\ProgramData\FaceAuth\scan_request.json"
    Private cachedHmacKey As String = ""

    ''' <summary>Tell the beacon to start scanning (open camera + detect).
    ''' Call repeatedly while the face-auth stage-out form is active — it's a
    ''' heartbeat, so the beacon stops on its own when the form stops calling.</summary>
    Public Sub RequestScan(ByVal expectedUser As String)
        Try
            Dim ts As String = Date.Now.ToString("yyyy-MM-dd HH:mm:ss")
            Dim json As String = "{""ts"":""" & ts & """,""user"":""" & expectedUser & """}"
            IO.File.WriteAllText(ScanRequestFilePath, json)
        Catch ex As Exception
            ' A missing folder / IO error just means the beacon won't scan;
            ' the indicator will show "verification unavailable" (amber).
        End Try
    End Sub

    ''' <summary>Tell the beacon to stop scanning and release the camera
    ''' (light off). Call when leaving a face-auth stage or closing the form.</summary>
    Public Sub StopScan()
        Try
            If IO.File.Exists(ScanRequestFilePath) Then IO.File.Delete(ScanRequestFilePath)
        Catch ex As Exception
        End Try
    End Sub

    'Timing rules (seconds)
    Private Const StaleAfterSec As Double = 10      'file older than this = beacon down
    Private Const GreenGraceSec As Double = 20      'stay green this long after last good match
    Private Const RedAfterSec As Double = 90        'no good match for this long = red
    Private Const WrongPersonRedSec As Double = 10  'different person seen continuously = red

    Private ReadOnly startTime As Date = Date.Now   'reference before the first ever match
    Private lastGoodMatch As Date = Date.MinValue
    Private wrongPersonSince As Date = Date.MaxValue

    Public LastRecognizedUser As String = ""
    Public LastSimilarity As Double = 0
    Public StatusText As String = "starting"

    ''' <summary>Read the presence file and evaluate the state for the
    ''' expected (logged-in) user. Call every few seconds.</summary>
    Public Function Evaluate(ByVal expectedUser As String) As FaceState
        Dim rightNow As Date = Date.Now
        Dim user As String = ""
        Dim simText As String = ""
        Dim facesText As String = ""
        Dim ts As String = ""

        If Not readAndVerifyPresence(user, simText, facesText, ts) Then
            'Beacon down / stale / tampered file — never a frozen green
            LastRecognizedUser = ""
            LastSimilarity = 0
            StatusText = "verification unavailable"
            Return stateFromTimers(rightNow)
        End If

        LastRecognizedUser = user
        Double.TryParse(simText, NumberStyles.Float, CultureInfo.InvariantCulture, LastSimilarity)

        If user.Length > 0 AndAlso String.Equals(user, expectedUser, StringComparison.OrdinalIgnoreCase) Then
            'The logged-in user is at the station
            lastGoodMatch = rightNow
            wrongPersonSince = Date.MaxValue
            StatusText = "verified"
            Return FaceState.Green
        ElseIf user.Length > 0 Then
            'A DIFFERENT enrolled person is at the station — red only if it persists
            If wrongPersonSince = Date.MaxValue Then wrongPersonSince = rightNow
            If (rightNow - wrongPersonSince).TotalSeconds >= WrongPersonRedSec Then
                StatusText = "different operator: " & user
                Return FaceState.Red
            End If
            StatusText = "checking..."
            Return stateFromTimers(rightNow)
        Else
            'No face close to the camera, or an unenrolled/unclear face
            wrongPersonSince = Date.MaxValue
            If facesText = "0" Then
                StatusText = "no face detected"
            Else
                StatusText = "face not recognized"
            End If
            Return stateFromTimers(rightNow)
        End If
    End Function

    ''' <summary>Grace logic used whenever the expected user is not positively
    ''' seen right now: green within grace of the last good match, then amber,
    ''' then red.</summary>
    Private Function stateFromTimers(ByVal rightNow As Date) As FaceState
        Dim reference As Date = lastGoodMatch
        If reference = Date.MinValue Then reference = startTime 'never matched yet
        Dim sinceGood As Double = (rightNow - reference).TotalSeconds
        If lastGoodMatch <> Date.MinValue AndAlso sinceGood <= GreenGraceSec Then
            Return FaceState.Green
        ElseIf sinceGood <= RedAfterSec Then
            Return FaceState.Amber
        Else
            Return FaceState.Red
        End If
    End Function

    ''' <summary>Read presence.json, verify freshness and HMAC signature.
    ''' Returns False on any problem (missing, unreadable, stale, tampered).</summary>
    Private Function readAndVerifyPresence(ByRef user As String, ByRef simText As String,
                                           ByRef facesText As String, ByRef ts As String) As Boolean
        Dim raw As String
        Try
            raw = IO.File.ReadAllText(PresenceFilePath)
        Catch ex As Exception
            Return False
        End Try

        user = jsonString(raw, "user")
        Dim name As String = jsonString(raw, "name") 'display only, not signed
        simText = jsonNumber(raw, "similarity")
        facesText = jsonNumber(raw, "faces")
        ts = jsonString(raw, "ts")
        Dim sig As String = jsonString(raw, "sig")

        If ts.Length = 0 OrElse sig.Length = 0 Then Return False

        'Freshness: written-by timestamp must be recent (same machine clock)
        Dim fileTime As Date
        If Not Date.TryParseExact(ts, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                                  DateTimeStyles.None, fileTime) Then Return False
        If (Date.Now - fileTime).TotalSeconds > StaleAfterSec Then Return False

        'Signature: HMAC-SHA256 over "user|similarity(2dp)|faces|ts" — a
        'hand-edited file fails here
        Dim simD As Double
        Double.TryParse(simText, NumberStyles.Float, CultureInfo.InvariantCulture, simD)
        Dim msg As String = user & "|" & simD.ToString("0.00", CultureInfo.InvariantCulture) &
                            "|" & facesText & "|" & ts
        Return String.Equals(computeHmac(msg), sig, StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function hmacKey() As String
        'Cached after first successful read; missing file -> "" which makes
        'every signature check fail (fail closed, shows as unavailable)
        If cachedHmacKey.Length = 0 Then
            Try
                cachedHmacKey = IO.File.ReadAllText(HmacKeyFilePath).Trim()
            Catch ex As Exception
                cachedHmacKey = ""
            End Try
        End If
        Return cachedHmacKey
    End Function

    Private Function computeHmac(ByVal message As String) As String
        Dim key As String = hmacKey()
        If key.Length = 0 Then Return "" 'no key file -> verification fails
        Using h As New HMACSHA256(Encoding.ASCII.GetBytes(key))
            Dim hash As Byte() = h.ComputeHash(Encoding.UTF8.GetBytes(message))
            Dim sb As New StringBuilder(hash.Length * 2)
            For Each b As Byte In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    'Minimal JSON field extraction — the file format is fixed and produced
    'only by our own beacon, so a full JSON parser is unnecessary (net40).
    Private Function jsonString(ByVal raw As String, ByVal key As String) As String
        Dim m As Match = Regex.Match(raw, """" & key & """\s*:\s*""([^""]*)""")
        If m.Success Then Return m.Groups(1).Value
        Return ""
    End Function

    Private Function jsonNumber(ByVal raw As String, ByVal key As String) As String
        Dim m As Match = Regex.Match(raw, """" & key & """\s*:\s*([0-9.\-]+)")
        If m.Success Then Return m.Groups(1).Value
        Return ""
    End Function

End Class
