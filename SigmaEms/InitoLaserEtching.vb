Imports System.IO
Imports System.Text.RegularExpressions
Imports QRCoder
Public Class InitoLaserEtching
    Dim mysig As New SigmaDataHandler
    Dim slnblist As New HashSet(Of String)
    Dim baseCoverEolDate As Date? = Nothing
    Dim currentBaseCover As String = ""
    Dim currentMainboard As String = ""
    ' Incident re-etch (IWR (01)-prefix defect): when the scanned NG is in Tbl_InitoIwrIncidentEtch this
    ' holds the correct datamatrix to etch VERBATIM (no EOL rewrite). Empty for normal etching.
    Dim currentIncidentQR As String = ""

    Sub loadnewQR()
        Dim qrToEtch As String

        If currentIncidentQR <> "" Then
            ' Incident re-etch: etch the correct datamatrix from the Excel/incident table VERBATIM.
            ' No EOL YYWW/date recalculation and no WorkOrderSerialNos rewrite - the value is final.
            qrToEtch = currentIncidentQR
        Else
            If Not baseCoverEolDate.HasValue Then
                lblPending.Text = "Please scan base cover first"
                Return
            End If

            Dim originalQR As String = slnblist(0)

            ' Update the QR with EOL date in YYWW and YYMMDD format
            qrToEtch = UpdateQRWithEolDate(originalQR, baseCoverEolDate.Value)

            ' Update in database
            mysig.UpdateQRWithEolDate(originalQR, qrToEtch)
        End If

        ' Parse the QR to etch
        Dim matches As MatchCollection = Regex.Matches(qrToEtch, "\((\d+)\)([^\(]+)")

        ' Create files with the etch data
        CreateOrOverwriteTextFile("C:\Etch Data", "Date.txt", If(baseCoverEolDate.HasValue, baseCoverEolDate.Value.ToString("yyyy-MM-dd"), Date.Now.ToString("yyyy-MM-dd")))
        CreateOrOverwriteTextFile("C:\Etch Data", "Lot.txt", matches(matches.Count - 1).Groups(2).Value)
        CreateOrOverwriteTextFile("C:\Etch Data", "Slnb.txt", matches(1).Groups(2).Value)
        CreateOrOverwriteTextFile("C:\Etch Data", "QRData.txt", qrToEtch)
        CreateOrOverwriteTextFile("C:\Etch Data", "SNBP1.txt", "(" & matches(0).Groups(1).Value & ")" & matches(0).Groups(2).Value)
        CreateOrOverwriteTextFile("C:\Etch Data", "SNBP2.txt", "(" & matches(1).Groups(1).Value & ")" & matches(1).Groups(2).Value)
        CreateOrOverwriteTextFile("C:\Etch Data", "SNBP3.txt", "(" & matches(2).Groups(1).Value & ")" & matches(2).Groups(2).Value)
        CreateOrOverwriteTextFile("C:\Etch Data", "SNBP4.txt", "(" & matches(3).Groups(1).Value & ")" & matches(3).Groups(2).Value)

        lblPending.Text = "Pending : " & slnblist.Count
    End Sub

    Private Function UpdateQRWithEolDate(originalQR As String, eolDate As Date) As String
        ' Format: (01)89080275170018(21)CEN2604IW00003(11)260123(10)AD
        ' Update both:
        ' 1. (21) YYWW part: CEN2604IW00003 -> CEN[YYWW]IW00003
        ' 2. (11) YYMMDD part: 260123 -> [YYMMDD]

        Dim updatedQR As String = originalQR

        ' Calculate YYWW (Year-Week) from EOL date
        Dim yy As String = eolDate.ToString("yy")
        Dim weekNumber As Integer = GetIso8601WeekOfYear(eolDate)
        Dim ww As String = weekNumber.ToString("D2") ' Format as 2 digits with leading zero
        Dim yyww As String = yy & ww

        ' Calculate YYMMDD from EOL date
        Dim yymmdd As String = eolDate.ToString("yyMMdd")

        ' Update (21) group - replace YYWW in pattern CEN[YYWW]IW
        ' Pattern: (21) followed by CEN, then 4 digits (YYWW), then IW
        Dim pattern21 As String = "\(21\)(CEN)\d{4}(IW)"
        Dim replacement21 As String = "(21)${1}" & yyww & "${2}"
        updatedQR = Regex.Replace(updatedQR, pattern21, replacement21)

        ' Update (11) group - replace YYMMDD
        Dim pattern11 As String = "\(11\)\d{6}"
        Dim replacement11 As String = "(11)" & yymmdd
        updatedQR = Regex.Replace(updatedQR, pattern11, replacement11)

        Return updatedQR
    End Function

    ''' <summary>
    ''' Gets the ISO 8601 week number for a given date
    ''' ISO 8601 week starts on Monday and week 1 contains the first Thursday of the year
    ''' </summary>
    Private Function GetIso8601WeekOfYear(dateValue As Date) As Integer
        ' ISO 8601 week date standard
        Dim day As DayOfWeek = Globalization.CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(dateValue)

        ' If Sunday, make it 7 instead of 0 for ISO calculation
        Dim dayNumber As Integer = If(day = DayOfWeek.Sunday, 7, CInt(day))

        ' Find the Thursday of this week (ISO week contains this Thursday)
        Dim thursday As Date = dateValue.AddDays(4 - dayNumber)

        ' Get the year of this Thursday (this is the ISO year)
        Dim isoYear As Integer = thursday.Year

        ' Get January 4th of the ISO year (always in week 1)
        Dim jan4 As New Date(isoYear, 1, 4)

        ' Find the Monday of week 1 (containing January 4th)
        Dim jan4DayNumber As Integer = If(jan4.DayOfWeek = DayOfWeek.Sunday, 7, CInt(jan4.DayOfWeek))
        Dim weekOneMonday As Date = jan4.AddDays(1 - jan4DayNumber)

        ' Calculate week number
        Dim weekNumber As Integer = CInt(Math.Floor((thursday - weekOneMonday).TotalDays / 7)) + 1

        Return weekNumber
    End Function

    Sub ValidateQR()
        Try
            Dim scannedQR As String = TxtValidate.Text.Trim().ToUpper()
            Dim isIncident As Boolean = (currentIncidentQR <> "")
            Dim expectedOriginalQR As String
            Dim expectedUpdatedQR As String
            If isIncident Then
                ' Incident re-etch: expect the verbatim correct datamatrix (no EOL rewrite).
                expectedOriginalQR = currentIncidentQR.ToUpper()
                expectedUpdatedQR = currentIncidentQR.ToUpper()
            Else
                expectedOriginalQR = slnblist(0).ToUpper()
                expectedUpdatedQR = UpdateQRWithEolDate(slnblist(0), baseCoverEolDate.Value).ToUpper()
            End If

            If scannedQR = expectedOriginalQR OrElse scannedQR = expectedUpdatedQR Then

                ' Get product info for stage out
                Dim productid = mysig.GetProductIdForProductCode(mysig.getProductCodeForASerialNb(currentMainboard))
                Dim wipstage = mysig.getWipStageForASerialNb(currentMainboard)

                ' Create clsAutoStageOut instance for stage out
                Dim clsautostageout As New clsAutoStageOut("", "")
                clsautostageout.openConnection()

                ' Prepare subassemblies dictionary with battery cover
                Dim subassemblies As New Dictionary(Of String, String)

                ' Get subassembly list for this product and stage
                Dim subassylist = clsautostageout.getsubassembilesList(productid, wipstage.Substring(0, 3))

                ' Extract battery cover serial number from scanned QR
                Dim matches As MatchCollection = Regex.Matches(scannedQR, "\((\d+)\)([^\(]+)")
                Dim batteryCoverSerialNumber As String = ""
                If matches.Count > 1 Then
                    batteryCoverSerialNumber = matches(1).Groups(2).Value
                End If

                For Each subassy In subassylist
                    If subassy.Contains("Customer Serial No.") Then
                        ' Add battery cover to subassemblies
                        subassemblies.Add(subassy, batteryCoverSerialNumber)
                        Exit For
                    End If
                Next

                ' Stage out mainboard with battery cover marriage. For incident devices the datamatrix
                ' is used verbatim; otherwise the EOL-updated WO serial is used.
                Dim updatedQR As String = If(isIncident, currentIncidentQR, UpdateQRWithEolDate(slnblist(0), baseCoverEolDate.Value))
                Dim stagedMainboard As String = currentMainboard
                Dim incidentNG As String = currentBaseCover
                clsautostageout.updatePassFailInitoNG(currentMainboard, "P", updatedQR, subassemblies)

                ' Update selection for printing
                mysig.UpdateSelectForPrinting(updatedQR)

                If isIncident Then
                    mysig.MarkIncidentEtched(incidentNG, currentUserName)
                    slnblist.Remove(updatedQR)   ' harmless no-op if not in the WO list
                Else
                    slnblist.Remove(slnblist(0))
                End If

                ' Reset for next scan
                baseCoverEolDate = Nothing
                currentBaseCover = ""
                currentMainboard = ""
                currentIncidentQR = ""
                lblBaseCoverInfo.Text = ""

                ' Load next QR only if there are more
                If slnblist.Count > 0 Then
                    lblPending.Text = "Pending : " & slnblist.Count & " - Please scan base cover"
                Else
                    lblPending.Text = "No pending items"
                End If

                MessageBox.Show($"Battery cover {batteryCoverSerialNumber} successfully married to mainboard {stagedMainboard}{vbCrLf}Mainboard staged out from BATTERY CAP LASER ETCH",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                TxtValidate.Clear()
                TxtBaseCoverScan.Focus()

                clsautostageout.closeConnection()
            Else
                MessageBox.Show($"Scanned data does not match expected QR code.{vbCrLf}Expected: {expectedUpdatedQR}{vbCrLf}Scanned: {scannedQR}",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtValidate.Clear()
                TxtValidate.Focus()
            End If
        Catch ex As Exception
            MessageBox.Show("Error during validation: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtValidate.Clear()
            TxtValidate.Focus()
        End Try
    End Sub

    Private btnIwrFlashStageOut As Button

    Private Sub InitoLaserEtching_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysig.OpenConnection()

        If currentUserDbRoles.Contains("Sig_Admin") Then
            TxtValidate.ShortcutsEnabled = True

            ' One-off IWR (01)-prefix incident tool (admin only): stage the re-etched boards out of
            ' flashing (410) using their stored packaging PASS log - no physical re-flashing.
            btnIwrFlashStageOut = New Button() With {
                .Text = "IWR: Stage Out Flashing (Admin)",
                .AutoSize = True,
                .BackColor = Color.FromArgb(192, 57, 43),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Location = New Point(20, Math.Max(20, Me.ClientSize.Height - 60)),
                .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
            }
            AddHandler btnIwrFlashStageOut.Click, Sub(s As Object, ev As EventArgs) RunIwrIncidentFlashingStageOut()
            Me.Controls.Add(btnIwrFlashStageOut)
            btnIwrFlashStageOut.BringToFront()
        Else
            TxtValidate.ShortcutsEnabled = False
        End If

        ' FG selection is no longer chosen here - exactly one work order is enabled for etching by
        ' FrmInitoLaserEtchPlanning. The operator is simply told which product / WO / Lot they are etching.

        LoadActiveEtch()
    End Sub

    ''' <summary>
    ''' IWR (01)-prefix incident, Part D: batch-stage the re-etched main boards out of
    ''' 410 BATTERY PLACE & FIRM WARE FLASHING using the SAME stage-out path the etch form uses
    ''' (clsAutoStageOut.updatePassFailInitoNG). Each board is advanced only if it still has its
    ''' stored packaging PASS log - so nothing is physically re-flashed. One-off, admin only.
    ''' </summary>
    Private Sub RunIwrIncidentFlashingStageOut()
        Try
            Dim dt = mysig.GetIncidentMbsAtFlashing()
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                MessageBox.Show("No incident main boards are currently at flashing (410).", "IWR Flashing Stage-Out", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            If MessageBox.Show($"Stage out {dt.Rows.Count} main board(s) from FLASHING (410) using their stored packaging PASS log (no re-flashing)?{vbCrLf}This advances each to the next stage.",
                               "Confirm IWR Flashing Stage-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return
            End If

            Dim passed As Integer = 0, skippedNoLog As Integer = 0, failed As Integer = 0
            Dim errs As New System.Text.StringBuilder()

            Dim cls As New clsAutoStageOut("", "")
            cls.openConnection()
            For Each row As DataRow In dt.Rows
                Dim mb As String = Convert.ToString(row("MB"))
                Dim iwr As String = Convert.ToString(row("IWR"))
                Try
                    ' Safety gate: only advance boards that actually have a packaging (flashing) PASS log.
                    Dim log As String = mysig.GetLatestQrByTokenAndStation(iwr, "packaging")
                    If log Is Nothing OrElse log.ToUpper().IndexOf("PASS") < 0 Then
                        skippedNoLog += 1
                        errs.AppendLine("SKIP (no packaging PASS log): " & mb & " / " & iwr)
                        Continue For
                    End If

                    ' Marry the sub-assemblies exactly as the packaging (410) log-capture stage-out does:
                    ' at this stage that is the Battery QR CODE, taken from the stored packaging log.
                    Dim m As Dictionary(Of String, String) = InitoTestLogCapture.GetFullQrMap(log)
                    Dim batteryVal As String = If(m.ContainsKey("battery"), m("battery"), "")
                    Dim uuidVal As String = If(m.ContainsKey("uuid"), m("uuid"), "IWR (01)-prefix incident")
                    If String.IsNullOrEmpty(batteryVal) Then
                        skippedNoLog += 1
                        errs.AppendLine("SKIP (no battery in packaging log): " & mb & " / " & iwr)
                        Continue For
                    End If

                    ' Idempotent battery marriage: if the battery is already linked to a DIFFERENT board
                    ' that is a real error - report and skip. If already linked to THIS board (original
                    ' packaging before the reset), advance the stage but don't create a duplicate marriage.
                    Dim battParent As String = mysig.getParentSerialNumberForSubAssemblySerialNumber(batteryVal)
                    If battParent <> "" AndAlso Not battParent.Equals(mb, StringComparison.OrdinalIgnoreCase) Then
                        failed += 1
                        errs.AppendLine("FAIL (battery " & batteryVal & " linked to " & battParent & ", not " & mb & ")")
                        Continue For
                    End If

                    Dim productid = mysig.GetProductIdForProductCode(mysig.getProductCodeForASerialNb(mb))
                    Dim wip As String = mysig.getWipStageForASerialNb(mb)
                    Dim subassemblies As New Dictionary(Of String, String)
                    If battParent = "" Then   ' not yet married -> marry now, as the packaging path does
                        For Each subassy In cls.getsubassembilesList(productid, CInt(wip.Substring(0, 3)))
                            If subassy.Contains("Battery QR CODE") Then
                                subassemblies.Add(subassy, batteryVal)
                            End If
                        Next
                    End If

                    cls.updatePassFailInitoNG(mb, "P", uuidVal, subassemblies)
                    passed += 1
                Catch exRow As Exception
                    failed += 1
                    errs.AppendLine("FAIL: " & mb & " - " & exRow.Message)
                End Try
            Next
            cls.closeConnection()

            Dim msg As String = $"IWR flashing stage-out complete.{vbCrLf}Advanced: {passed}{vbCrLf}Skipped (no PASS log): {skippedNoLog}{vbCrLf}Failed: {failed}"
            If errs.Length > 0 Then msg &= vbCrLf & vbCrLf & errs.ToString()
            MessageBox.Show(msg, "IWR Flashing Stage-Out", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error during IWR flashing stage-out: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private ReadOnly ProductColors As New Dictionary(Of String, Color) From {
        {"IN1NG000-001", Color.FromArgb(30, 115, 190)},
        {"IN1NG000-021_D", Color.FromArgb(142, 68, 173)},
        {"IN1NG000-020_A", Color.FromArgb(39, 174, 96)},
        {"IN1NG000-031_A", Color.FromArgb(211, 84, 0)},
        {"IN1NG000-037_A", Color.FromArgb(192, 57, 43)},
        {"IN1NG000-038_A", Color.FromArgb(22, 160, 133)}
    }

    ''' <summary>
    ''' Loads the single globally-enabled etch work order (set in FrmInitoLaserEtchPlanning) and informs
    ''' the operator which product / WO / Lot they are etching. No FG selection needed.
    ''' </summary>
    Private Sub LoadActiveEtch()
        ' Reset scan state
        baseCoverEolDate = Nothing
        currentBaseCover = ""
        currentMainboard = ""
        lblBaseCoverInfo.Text = ""

        Dim dt = mysig.GetActiveInitoLaserEtchWo()
        If dt.Rows.Count = 0 Then
            ' Nothing enabled by planning - block scanning and tell the operator.
            slnblist = New HashSet(Of String)()
            TxtBaseCoverScan.Enabled = False
            TxtValidate.Enabled = False
            lblSelectedProduct.Text = "No work order enabled for laser etching"
            lblSelectedProduct.BackColor = Color.Gray
            lblPending.Text = "No work order enabled for laser etching - contact Quality / Line lead."
            Return
        End If

        Dim productCode As String = Convert.ToString(dt.Rows(0)("ProductCode"))
        Dim wo As String = Convert.ToString(dt.Rows(0)("WorkOrderNumber"))
        Dim lot As String = If(IsDBNull(dt.Rows(0)("Lot")), "", Convert.ToString(dt.Rows(0)("Lot")))

        Dim bannerColor As Color = If(ProductColors.ContainsKey(productCode), ProductColors(productCode), Color.SeaGreen)
        lblSelectedProduct.Text = "✔  " & productCode & "  —  WO " & wo & If(lot = "", "", "  —  Lot " & lot)
        lblSelectedProduct.BackColor = bannerColor

        slnblist = mysig.getSerialnumbersForActiveInitoLaser()
        TxtBaseCoverScan.Enabled = True
        TxtValidate.Enabled = True
        lblPending.Text = "WO " & wo & If(lot = "", "", "  |  Lot " & lot) & "  |  Pending : " & slnblist.Count & " - Please scan base cover"
        TxtBaseCoverScan.Focus()
    End Sub

    Private Sub TxtValidate_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtValidate.KeyDown
        If e.KeyCode = Keys.Enter Then
            ValidateQR()
        End If
    End Sub

    Private Sub TxtBaseCoverScan_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtBaseCoverScan.KeyDown
        If e.KeyCode = Keys.Enter Then
            ProcessBaseCoverScan()
        End If
    End Sub

    Private Sub ProcessBaseCoverScan()
        lblBaseCoverInfo.Text = ""
        Try
            Dim scannedBaseCover As String = TxtBaseCoverScan.Text.Trim().ToUpper()

            If String.IsNullOrEmpty(scannedBaseCover) Then
                MessageBox.Show("Please scan a valid base cover serial number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtBaseCoverScan.Clear()
                TxtBaseCoverScan.Focus()
                Return
            End If

            ' Get parent mainboard serial number and EOL date
            Dim parentMainboardInfo As Tuple(Of String, Date?) = mysig.GetParentMainboardAndEolDate(scannedBaseCover)

            If parentMainboardInfo IsNot Nothing AndAlso Not String.IsNullOrEmpty(parentMainboardInfo.Item1) Then
                Dim parentSerialNumber As String = parentMainboardInfo.Item1
                Dim eolDate As Date? = parentMainboardInfo.Item2

                ' Verify mainboard is in BATTERY CAP LASER ETCH stage
                Dim wipstage = mysig.getWipStageForASerialNb(parentSerialNumber)

                If Not wipstage.Contains("BATTERY CAP LASER ETCH") Then
                    lblBaseCoverInfo.Text = $"Base Cover: {scannedBaseCover} | Parent: {parentSerialNumber} | Wrong Stage: {wipstage}"
                    lblBaseCoverInfo.ForeColor = Color.Red
                    MessageBox.Show($"Mainboard {parentSerialNumber} is not in BATTERY CAP LASER ETCH stage.{vbCrLf}Current stage: {wipstage}{vbCrLf}Please ensure mainboard is in laser etch stage first.",
                                    "Stage Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    TxtBaseCoverScan.Clear()
                    TxtBaseCoverScan.Focus()
                    Return
                End If

                If eolDate.HasValue Then
                    baseCoverEolDate = Date.Now
                    currentBaseCover = scannedBaseCover
                    currentMainboard = parentSerialNumber

                    ' Incident re-etch: if the scanned NG is in the incident batch, etch the correct
                    ' datamatrix from the incident table instead of the WO-order serial.
                    currentIncidentQR = mysig.GetIncidentEtchDatamatrix(scannedBaseCover)
                    If currentIncidentQR <> "" Then
                        lblBaseCoverInfo.Text = $"INCIDENT RE-ETCH | NG: {scannedBaseCover} | MB: {parentSerialNumber} | QR: {currentIncidentQR}"
                        lblBaseCoverInfo.ForeColor = Color.DarkOrange
                    Else
                        lblBaseCoverInfo.Text = $"Base Cover: {scannedBaseCover} | Parent: {parentSerialNumber} | EOL Date: {baseCoverEolDate.Value.ToString("yyyy-MM-dd")}"
                        lblBaseCoverInfo.ForeColor = Color.Green
                    End If

                    ' Load QR now that we have a valid base cover (incident QR or next WO serial)
                    If currentIncidentQR <> "" OrElse slnblist.Count > 0 Then
                        loadnewQR()
                    End If

                    TxtBaseCoverScan.Clear()
                    TxtValidate.Focus()
                Else
                    lblBaseCoverInfo.Text = $"Base Cover: {scannedBaseCover} | Parent: {parentSerialNumber} | EOL Date: Not Found"
                    lblBaseCoverInfo.ForeColor = Color.Orange
                    MessageBox.Show($"Parent mainboard found ({parentSerialNumber}) but EOL date not available.{vbCrLf}Cannot proceed without EOL date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    TxtBaseCoverScan.Clear()
                    TxtBaseCoverScan.Focus()
                End If
            Else
                lblBaseCoverInfo.Text = $"Base Cover: {scannedBaseCover} | Parent: Not Found"
                lblBaseCoverInfo.ForeColor = Color.Red
                MessageBox.Show("Parent mainboard serial number not found for the scanned base cover.{vbCrLf}Please verify the serial number or complete preeol stage first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                TxtBaseCoverScan.Clear()
                TxtBaseCoverScan.Focus()
            End If

        Catch ex As Exception
            MessageBox.Show($"Error processing base cover scan: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblBaseCoverInfo.Text = "Error processing base cover"
            lblBaseCoverInfo.ForeColor = Color.Red
            TxtBaseCoverScan.Clear()
            TxtBaseCoverScan.Focus()
        End Try
    End Sub

    Public Sub CreateOrOverwriteTextFile(ByVal folderPath As String,
                                          ByVal fileName As String,
                                          ByVal fileContent As String)
        Try
            ' Ensure the directory exists
            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If

            ' Combine folder path and file name
            Dim fullFilePath As String = Path.Combine(folderPath, fileName)

            ' Create or overwrite the file
            File.WriteAllText(fullFilePath, fileContent)

        Catch ex As Exception
            ' Handle errors (log or rethrow as needed)
            Throw New Exception("Error creating or overwriting text file: " & ex.Message)
        End Try
    End Sub

End Class