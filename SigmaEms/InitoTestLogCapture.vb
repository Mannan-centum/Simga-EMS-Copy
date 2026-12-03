Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

''' <summary>
''' Enhanced Inito QR Test Log Capture with component breakdown visualization
''' </summary>
Public Class InitoTestLogCapture
    Inherits Form

    '========================
    ' UI CONTROLS
    '========================
    Private WithEvents TxtScan As New TextBox
    Private WithEvents TxtSerialNb As New TextBox
    Private LblSetInfo As New Label
    Private LblSerialNbCaption As New Label
    Private WithEvents CmbResult As New ComboBox
    Private LblResultCaption As New Label
    Private LblResultOther As New Label
    Private TxtResultOther As New TextBox
    Private WithEvents BtnSave As New Button
    Private WithEvents LnkQuarantineReport As New LinkLabel
    Private WithEvents CmbStation As New ComboBox
    Private LblResult As New Label
    Private DgvComponents As New DataGridView
    Private stationAndStagemap As New Dictionary(Of String, String)
    Private mySig As New SigmaDataHandler
    Private scanCount As Integer = 0
    Private flashTimer As New Timer()
    Private originalBackColor As Color

    ' Station types the Serial Number / Result / Save section applies to. Everywhere else
    ' (camera, battery) the section is hidden - see SetQuriSectionVisible.
    ' The two manual-QC stations are included because the unit in hand there is the same NG board
    ' as at eol/preeol - the QC operator records the same Serial Number / Result against it.
    Private ReadOnly QuriStations As String() = {"assembly", "preeol", "eol", "packaging", "preeolqc", "eolqc"}

    ' Of those, the stations whose scanned unit is the NG board - its serial carries the "NG" type
    ' segment (CEN2622NG00001, layout [VENDOR:3][YYWW:4][TYPE:2][SEQ:5]). "assembly" is deliberately
    ' NOT here: there the MAIN board is scanned (…MB…), so requiring "NG" would reject every valid
    ' assembly serial. preeolqc / eolqc DO belong here: their scan resolves through the preeol log
    ' exactly as eol does, so the unit is the NG board.
    Private ReadOnly NgSerialStations As String() = {"preeol", "eol", "packaging", "preeolqc", "eolqc"}

    ' Guards the reject dialog against re-entry - it is raised from Leave, and it moves focus back
    ' into the box, which would otherwise re-trigger the same handler.
    Private _rejectingSerial As Boolean = False

    ' --- assembly serial SET -------------------------------------------------------------------
    ' At assembly one unit is five serials: the MB board plus its four married sub-assemblies. They
    ' are scanned into the Serial Number box separated by ";" and saved as five rows sharing one set
    ' number, which IS the MB serial.
    Private Const AssemblySetSize As Integer = 5

    ' SSRS Quarantine report, opened in the default browser from the link under Save. Note this is
    ' the ctmdb report server, NOT the centumts2012 one most other forms in this app render from.
    Private Const QuarantineReportUrl As String =
        "http://ctmdb/reports/report/EMS/Quality/Inito%20Quarantine%20Report"

    ' The MB serial anchoring the set being built - "" until the first (MB) scan. Held as state
    ' rather than read back out of the box, because a resumed set has its MB already in the DB and
    ' therefore NOT in the box.
    Private _setMbSerial As String = ""

    ' Serials already saved under _setMbSerial, and the result those rows carry. Non-empty means this
    ' is a resumed set, so only the remaining serials are scanned now.
    Private _setExisting As New List(Of String)
    Private _setExistingResult As String = ""

    ' Holds the pending QR for preeolqc/eolqc fail confirmation flow
    Private _pendingFailQr As String = Nothing

    ' Holds the selected failure categories from multi-select dropdown
    Private _selectedFailureCategories As New List(Of String)

    Private ReadOnly ManualQcFailureCategories As String() = {
    "Mirror Change",
    "BS Change",
    "Calib Chart Assembly Issue",
    "Dust on BS (Major)",
    "Dust on BS (Minor)",
    "Dust on Mirror (Major)",
    "Dust on Mirror (Minor)",
    "Dust on IB Wall (Major)",
    "Dust on Calib Chart (Major)",
    "Dust on Guide Rider (Major)",
    "Haze Issue (Major)",
    "Mirror Edge Issue (Major)",
    "Improper BS Assembly",
    "Quarantine",
    "Retest",
    "Light Hotspot",
    "Replace Guide Rider & Painted IB with Calib Charts",
    "Shutter Spring Improper Assembly",
    "IB Bridge Cleaning",
    "No Image Available",
    "No Strip Image",
    "Dust on QC Strips",
    "OSA Replacement",
    "Focus Issue / Image Clarity",
    "FOV Issue (Major)",
    "Tint Issue (Major)",
    "Camera Focus",
    "Right Side Light Hotspot",
    "Shutter Spring Issue",
    "Dust on IB Wall (Minor)",
    "Others (Major)"
}

    Public Sub New()
        Me.Text = "Inito QR Scan - Production"
        Me.Size = New Size(750, 635)
        Me.StartPosition = FormStartPosition.CenterScreen

        InitUI()
        mySig.OpenConnection()
        stationAndStagemap.Add("assembly", "320-PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN")
        stationAndStagemap.Add("preeol", "350-PRE EOL+QR SCANNING")
        stationAndStagemap.Add("eol", "390-EOL + QR SCANNING")
        stationAndStagemap.Add("packaging", "410-BATTERY PLACE & FIRM WARE FLASHING")
        stationAndStagemap.Add("preeolqc", "360-MANUAL QC 1")
        stationAndStagemap.Add("eolqc", "400-MANUAL QC 2")
    End Sub

    Private Sub InitUI()

        Dim lblStation As New Label With {
            .Text = "Station Type",
            .Location = New Point(20, 20),
            .AutoSize = True
        }

        CmbStation.Location = New Point(140, 15)
        CmbStation.Width = 300
        CmbStation.DropDownStyle = ComboBoxStyle.DropDownList
        CmbStation.Items.AddRange(New String() {
            "camera",
            "battery",
            "assembly",
            "preeol",
            "eol",
            "packaging",
            "eolqc",
            "preeolqc"
        })
        CmbStation.SelectedIndex = 0

        Dim lblScan As New Label With {
            .Text = "Scan QR",
            .Location = New Point(20, 60),
            .AutoSize = True
        }

        TxtScan.Location = New Point(140, 55)
        TxtScan.Width = 560
        TxtScan.Font = New Font("Consolas", 10)

        LblResult.Location = New Point(20, 95)
        LblResult.Size = New Size(680, 35)
        LblResult.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        LblResult.TextAlign = ContentAlignment.MiddleCenter
        LblResult.Text = "READY"
        LblResult.BackColor = Color.LightGray

        ' -------------------------------------------------------
        ' Serial Number box - laid out only, NOT wired to anything. It is a plain editable TextBox,
        ' so clicking or tabbing into it and scanning puts the scanned data straight into the box.
        ' Nothing reads TxtSerialNb yet, so what lands there has no effect on the scan, the WIP
        ' stage or the stage-out - it is display/entry only until it is connected.
        ' -------------------------------------------------------
        LblSerialNbCaption.Text = "Serial Number"
        LblSerialNbCaption.Location = New Point(20, 145)
        LblSerialNbCaption.AutoSize = True

        TxtSerialNb.Name = "TxtSerialNb"
        TxtSerialNb.Location = New Point(140, 140)
        TxtSerialNb.Width = 300
        TxtSerialNb.Font = New Font("Consolas", 10)

        ' Assembly only: which set is being built and how far along it is. Without this the operator
        ' cannot tell a resumed set (some serials already in the DB, not in the box) from a new one.
        LblSetInfo.Name = "LblSetInfo"
        LblSetInfo.Location = New Point(450, 145)
        LblSetInfo.AutoSize = True
        LblSetInfo.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        LblSetInfo.ForeColor = Color.DarkBlue
        LblSetInfo.Visible = False

        ' -------------------------------------------------------
        ' Result dropdown - laid out only, NOT wired to the scan, the WIP stage or the stage-out.
        ' The one behaviour it does have is purely local to the UI: picking "Other" reveals the
        ' free-text box beside it. Nothing reads CmbResult or TxtResultOther yet.
        ' -------------------------------------------------------
        LblResultCaption.Text = "Result"
        LblResultCaption.Location = New Point(20, 180)
        LblResultCaption.AutoSize = True

        CmbResult.Name = "CmbResult"
        CmbResult.Location = New Point(140, 175)
        CmbResult.Width = 200
        CmbResult.DropDownStyle = ComboBoxStyle.DropDownList
        CmbResult.Items.AddRange(New String() {
            "Error",
            "DUT Error",
            "Already Passed",
            "Moved to Hold Tray",
            "2-times fail",
            "Other"
        })
        ' Deliberately left unselected - a result should be the operator's pick, not a default.
        CmbResult.SelectedIndex = -1

        ' Shown only while "Other" is selected (see CmbResult_SelectedIndexChanged).
        LblResultOther.Name = "LblResultOther"
        LblResultOther.Text = "Other"
        LblResultOther.Location = New Point(355, 180)
        LblResultOther.AutoSize = True
        LblResultOther.Visible = False

        TxtResultOther.Name = "TxtResultOther"
        TxtResultOther.Location = New Point(405, 175)
        TxtResultOther.Width = 295
        TxtResultOther.Font = New Font("Consolas", 10)
        TxtResultOther.Visible = False

        ' Save - writes Station Type / Serial Number / Result to InitoQuri_SerialNumber. This is
        ' the only control on this form that writes to that table, and it does nothing else: no
        ' stage-out, no WIP move, no QR log.
        BtnSave.Name = "BtnSave"
        BtnSave.Text = "Save"
        BtnSave.Location = New Point(600, 208)
        BtnSave.Size = New Size(100, 30)
        BtnSave.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        BtnSave.BackColor = Color.SeaGreen
        BtnSave.ForeColor = Color.White
        BtnSave.FlatStyle = FlatStyle.Flat

        ' Read-only shortcut to the SSRS Quarantine report, sitting directly under Save. It is not
        ' tied to the section's visibility - the report covers the whole line, so it stays reachable
        ' from any Station Type, including the ones where the Serial / Result / Save section is hidden.
        LnkQuarantineReport.Name = "LnkQuarantineReport"
        LnkQuarantineReport.Text = "Inito Quarantine Report"
        LnkQuarantineReport.Location = New Point(520, 244)
        LnkQuarantineReport.Size = New Size(180, 18)
        LnkQuarantineReport.TextAlign = ContentAlignment.MiddleRight
        LnkQuarantineReport.Font = New Font("Segoe UI", 9, FontStyle.Underline)
        LnkQuarantineReport.LinkColor = Color.MediumBlue

        ' Explicit tab order, so the box can be reached by Tab as well as by clicking it.
        CmbStation.TabIndex = 0
        TxtScan.TabIndex = 1
        TxtSerialNb.TabIndex = 2
        CmbResult.TabIndex = 3
        TxtResultOther.TabIndex = 4
        BtnSave.TabIndex = 5
        LnkQuarantineReport.TabIndex = 6

        ' -------------------------------------------------------
        ' Failure Category Panel (visible only for preeolqc/eolqc FAIL)
        ' Now uses a multi-select button + label instead of a single ComboBox
        ' -------------------------------------------------------
        Dim PnlFailureCategory As New Panel With {
            .Name = "PnlFailureCategory",
            .Location = New Point(20, 270),
            .Size = New Size(680, 55),
            .Visible = False
        }

        Dim lblFailCat As New Label With {
            .Text = "Rework Failure:",
            .Location = New Point(0, 10),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .ForeColor = Color.DarkRed
        }

        ' Button that opens the MultiSelectDropdown
        Dim BtnSelectFailures As New Button With {
            .Name = "BtnSelectFailures",
            .Text = "Select Failure Categories...",
            .Location = New Point(120, 5),
            .Size = New Size(220, 28),
            .Font = New Font("Segoe UI", 9),
            .BackColor = Color.DarkOrange,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat
        }

        ' Confirm button — submits the selected categories
        Dim BtnConfirmFail As New Button With {
            .Name = "BtnConfirmFail",
            .Text = "Confirm FAIL",
            .Location = New Point(350, 5),
            .Size = New Size(110, 28),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .BackColor = Color.Crimson,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Enabled = False
        }

        ' Shows the selected categories as a summary
        Dim LblSelectedCategories As New Label With {
            .Name = "LblSelectedCategories",
            .Text = "No categories selected",
            .Location = New Point(120, 35),
            .Size = New Size(550, 16),
            .Font = New Font("Segoe UI", 8, FontStyle.Italic),
            .ForeColor = Color.DimGray
        }

        AddHandler BtnSelectFailures.Click, AddressOf BtnSelectFailures_Click
        AddHandler BtnConfirmFail.Click, AddressOf BtnConfirmFail_Click

        PnlFailureCategory.Controls.AddRange(New Control() {
            lblFailCat, BtnSelectFailures, BtnConfirmFail, LblSelectedCategories
        })

        ' Component Grid
        DgvComponents.Location = New Point(20, 335)
        DgvComponents.Size = New Size(680, 230)
        DgvComponents.ReadOnly = True
        DgvComponents.AllowUserToAddRows = False
        DgvComponents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvComponents.Columns.Add("Component", "Component")
        DgvComponents.Columns.Add("Value", "Value")

        Me.Controls.AddRange(New Control() {
            lblStation, CmbStation,
            lblScan, TxtScan,
            LblResult,
            LblSerialNbCaption, TxtSerialNb, LblSetInfo,
            LblResultCaption, CmbResult, LblResultOther, TxtResultOther,
            BtnSave, LnkQuarantineReport,
            PnlFailureCategory,
            DgvComponents
        })

        Dim LblScanCount As New Label With {
            .Name = "LblScanCount",
            .Text = "Scans: 0",
            .Location = New Point(500, 15),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        Me.Controls.Add(LblScanCount)

        ' CmbStation defaults to "camera", so the section starts hidden.
        SetQuriSectionVisible(IsQuriStation())

    End Sub

    '========================
    ' SERIAL / RESULT / SAVE SECTION
    '========================

    ''' <summary>True when the selected Station Type appears in the given list.</summary>
    Private Function StationIsOneOf(stations As String()) As Boolean
        Dim station As String = CmbStation.Text.Trim()
        For Each s As String In stations
            If String.Equals(s, station, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

    ''' <summary>True when the selected Station Type is one the section applies to.</summary>
    Private Function IsQuriStation() As Boolean
        Return StationIsOneOf(QuriStations)
    End Function

    ''' <summary>True when this station's serial must carry the "NG" board-type segment.</summary>
    Private Function RequiresNgSerial() As Boolean
        Return StationIsOneOf(NgSerialStations)
    End Function

    ''' <summary>True at the assembly station, the only one that builds a serial SET.</summary>
    Private Function IsAssemblyStation() As Boolean
        Return String.Equals(CmbStation.Text.Trim(), "assembly", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>True when a serial carries the "MB" board-type segment, i.e. it is a main board.</summary>
    Private Function ContainsMb(ByVal serial As String) As Boolean
        If String.IsNullOrEmpty(serial) Then Return False
        Return serial.IndexOf("MB", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    ''' <summary>The serials currently in the Serial Number box, split on ";", blanks dropped.</summary>
    Private Function ScannedSerials() As List(Of String)
        Dim list As New List(Of String)
        For Each part As String In TxtSerialNb.Text.Split(";"c)
            Dim value As String = part.Trim()
            If value <> "" Then list.Add(value)
        Next
        Return list
    End Function

    Private Function ListContains(ByVal list As List(Of String), ByVal value As String) As Boolean
        For Each item As String In list
            If String.Equals(item, value, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

    Private Function CountOf(ByVal list As List(Of String), ByVal value As String) As Integer
        Dim n As Integer = 0
        For Each item As String In list
            If String.Equals(item, value, StringComparison.OrdinalIgnoreCase) Then n += 1
        Next
        Return n
    End Function

    ''' <summary>
    ''' Rewrites the box from the accepted list and leaves the caret at the end, ALWAYS with a
    ''' trailing ";".
    ''' That separator is load-bearing: a keyboard-wedge scanner just types wherever the caret is,
    ''' so without it the next scan is appended onto the previous serial instead of becoming its own
    ''' entry. Omitting it once the set was full looked tidier but meant a 6th scan silently
    ''' concatenated onto the 5th serial - still 5 entries, so the limit check below never fired and
    ''' a corrupted serial went on to be saved. Keeping it means the 6th scan becomes a 6th entry
    ''' and is rejected properly.
    ''' </summary>
    Private Sub RenderSetBox(ByVal serials As List(Of String))
        Dim text As String = String.Join(";", serials.ToArray())
        If text <> "" Then text &= ";"
        TxtSerialNb.Text = text
        TxtSerialNb.SelectionStart = TxtSerialNb.Text.Length
        TxtSerialNb.SelectionLength = 0
        UpdateSetInfoLabel()
    End Sub

    ''' <summary>Drops the offending last scan, warns, and leaves the rest of the set intact.</summary>
    Private Sub RejectLastScan(ByVal banner As String, ByVal caption As String, ByVal message As String)
        If _rejectingSerial Then Return
        _rejectingSerial = True
        Try
            Dim serials As List(Of String) = ScannedSerials()
            If serials.Count > 0 Then serials.RemoveAt(serials.Count - 1)
            ShowResult(banner, Color.DarkRed)
            FlashUI(Color.MistyRose)
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            RenderSetBox(serials)
            TxtSerialNb.Focus()
        Finally
            _rejectingSerial = False
        End Try
    End Sub

    ''' <summary>
    ''' The duplicate-scan refusal. A serial may only ever be recorded once, so this fires for a
    ''' serial found anywhere in InitoQuri_SerialNumber - not just in the set being built.
    ''' clearWholeBox is for the MB scan: it anchors the set, so a rejected MB must leave nothing
    ''' behind for the next scan to be filed under.
    ''' </summary>
    Private Sub RejectDuplicateScan(ByVal serial As String, ByVal clearWholeBox As Boolean)
        If _rejectingSerial Then Return
        _rejectingSerial = True
        Try
            ShowResult("DUPLICATE SCAN - NOT ALLOWED", Color.OrangeRed)
            FlashUI(Color.MistyRose)
            MessageBox.Show("Duplication scan is not allowed." & vbCrLf & vbCrLf &
                            serial & " is already recorded.",
                            "Duplicate Scan", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            If clearWholeBox Then
                TxtSerialNb.Clear()
                UpdateSetInfoLabel()
            Else
                Dim serials As List(Of String) = ScannedSerials()
                If serials.Count > 0 Then serials.RemoveAt(serials.Count - 1)
                RenderSetBox(serials)
            End If
            TxtSerialNb.Focus()
        Finally
            _rejectingSerial = False
        End Try
    End Sub

    ''' <summary>Lists a set already in the table, so the operator sees what is there before adding.</summary>
    Private Sub ShowExistingSetPopup()
        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("Set " & _setMbSerial & " already has " & _setExisting.Count &
                      " of " & AssemblySetSize & " serial numbers:")
        sb.AppendLine()
        For Each s As String In _setExisting
            sb.AppendLine("    " & s)
        Next
        sb.AppendLine()
        If _setExistingResult <> "" Then sb.AppendLine("Saved result: " & _setExistingResult)
        If _setExisting.Count >= AssemblySetSize Then
            sb.AppendLine("This set is complete - there is nothing left to add.")
        Else
            sb.AppendLine("Scan the remaining " & (AssemblySetSize - _setExisting.Count) &
                          " serial number(s). The result you pick is applied to the whole set.")
        End If
        MessageBox.Show(sb.ToString(), "Existing Set", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ''' <summary>
    ''' Handles one scan into the Serial Number box at the assembly station.
    ''' The FIRST scan must be the MB serial, because it is the set number every other serial in the
    ''' unit is filed under - nothing else can be accepted until it is known. Re-scanning an MB that
    ''' already has rows lists them and resumes that set rather than starting a second one.
    ''' </summary>
    Private Sub HandleAssemblyScan()
        Dim serials As List(Of String) = ScannedSerials()
        If serials.Count = 0 Then
            UpdateSetInfoLabel()
            Return
        End If
        Dim latest As String = serials(serials.Count - 1)

        ' --- no set yet: this scan has to be the MB, and it selects the set -----------------
        If _setMbSerial = "" Then
            If Not ContainsMb(latest) Then
                ShowResult("SCAN THE MB SERIAL FIRST", Color.DarkRed)
                FlashUI(Color.MistyRose)
                MessageBox.Show("The first serial of a set must be the MB board serial." & vbCrLf & vbCrLf &
                                latest & " does not contain ""MB""." & vbCrLf & vbCrLf &
                                "Scan the MB board first - it is the set number the other four are saved under.",
                                "MB Serial Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtSerialNb.Clear()
                UpdateSetInfoLabel()
                TxtSerialNb.Focus()
                Return
            End If

            ' Resolve the set BEFORE anchoring on this serial, so a rejected MB never becomes the
            ' set number for whatever is scanned next.
            Dim existingResult As String = ""
            Dim existing As List(Of String) = mySig.GetInitoQuriSetSerials(latest, existingResult)

            ' No set of its own, yet already in the table: it was recorded as part of something else
            ' (another set, or another station), so it cannot open a set here.
            If existing.Count = 0 AndAlso mySig.InitoQuriSerialExists(latest) Then
                RejectDuplicateScan(latest, True)
                Return
            End If

            _setMbSerial = latest
            _setExisting = existing
            _setExistingResult = existingResult

            If _setExisting.Count > 0 Then
                ' Resumed set: the MB is already a row, so it is NOT re-scanned into the box.
                ShowExistingSetPopup()
                TxtSerialNb.Clear()
                UpdateSetInfoLabel()
                TxtSerialNb.Focus()
                Return
            End If

            ' New set: the MB is the first of the five rows.
            ShowResult("SET " & _setMbSerial & " STARTED", Color.SeaGreen)
            RenderSetBox(serials)
            TxtSerialNb.Focus()
            Return
        End If

        ' --- adding to a set ---------------------------------------------------------------
        If ContainsMb(latest) AndAlso Not String.Equals(latest, _setMbSerial, StringComparison.OrdinalIgnoreCase) Then
            RejectLastScan("WRONG SERIAL NUMBER", "Wrong Serial Number",
                           latest & " is a second MB board serial." & vbCrLf & vbCrLf &
                           "A set holds one MB board (" & _setMbSerial & ") plus its sub-assemblies." & vbCrLf &
                           "To start a different set, change the Station Type and back again.")
            Return
        End If
        ' Unique within the set being built - both what is in the box and what is already saved
        ' under this set number.
        If CountOf(serials, latest) > 1 OrElse ListContains(_setExisting, latest) Then
            RejectDuplicateScan(latest, False)
            Return
        End If
        ' ...and unique in the table. A sub-assembly recorded under any other set, or at any other
        ' station, must not be filed a second time under this one.
        If mySig.InitoQuriSerialExists(latest) Then
            RejectDuplicateScan(latest, False)
            Return
        End If
        If _setExisting.Count + serials.Count > AssemblySetSize Then
            RejectLastScan("SET IS FULL", "Set Full",
                           "A set holds " & AssemblySetSize & " serial numbers and this one is full." & vbCrLf & vbCrLf &
                           "Save it before starting another.")
            Return
        End If

        RenderSetBox(serials)
        TxtSerialNb.Focus()
    End Sub

    ''' <summary>
    ''' True when what is in the Serial Number box is not acceptable at this station. At preeol /
    ''' eol / packaging the unit is the NG board, so a serial without "NG" is the wrong label - an
    ''' MB board, a sub-assembly, or a mis-scan - and must not reach the saved row.
    ''' A blank box is NOT rejected here; BtnSave_Click reports that separately, so simply tabbing
    ''' through an empty field never raises a warning.
    ''' </summary>
    Private Function IsWrongSerialForStation() As Boolean
        Dim serialNb As String = TxtSerialNb.Text.Trim()
        If serialNb = "" Then Return False
        If Not RequiresNgSerial() Then Return False
        Return serialNb.IndexOf("NG", StringComparison.OrdinalIgnoreCase) < 0
    End Function

    ''' <summary>Refuses the entry: warns, clears the box, and puts the cursor back in it.</summary>
    Private Sub RejectWrongSerial()
        If _rejectingSerial Then Return
        _rejectingSerial = True
        Try
            TxtSerialNb.Clear()
            ShowResult("WRONG SERIAL NUMBER", Color.DarkRed)
            FlashUI(Color.MistyRose)
            MessageBox.Show("Wrong Serial number", "Wrong Serial Number",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtSerialNb.Focus()
        Finally
            _rejectingSerial = False
        End Try
    End Sub

    ''' <summary>
    ''' A scanner ends its scan with Enter, so this is where a scanned serial is checked. A good
    ''' serial hands focus to Result, which is the next thing the operator has to fill in.
    ''' </summary>
    Private Sub TxtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtSerialNb.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True

        ' Assembly collects a set, so Enter means "accept this scan and wait for the next one" -
        ' focus stays in the box until all five are in.
        If IsAssemblyStation() Then
            HandleAssemblyScan()
            Return
        End If

        If IsWrongSerialForStation() Then
            RejectWrongSerial()
            Return
        End If

        ' A serial may only be recorded once. Checked here, on the scan, so it is refused while the
        ' operator still has the board in hand rather than at Save.
        Dim scanned As String = TxtSerialNb.Text.Trim()
        If scanned <> "" AndAlso mySig.InitoQuriSerialExists(scanned) Then
            RejectDuplicateScan(scanned, True)
            Return
        End If

        CmbResult.Focus()
    End Sub

    ''' <summary>
    ''' Second check, for a scanner that sends no trailing Enter, or an operator who clicks straight
    ''' at another control - without this the bad serial would just sit in the box unchallenged.
    ''' </summary>
    Private Sub TxtSerialNb_Leave(sender As Object, e As EventArgs) Handles TxtSerialNb.Leave
        ' At assembly the box legitimately holds a ";"-separated set, which the single-serial NG
        ' check knows nothing about - the per-scan checks in HandleAssemblyScan cover it instead.
        If IsAssemblyStation() Then Return
        If IsWrongSerialForStation() Then RejectWrongSerial()
    End Sub

    ''' <summary>True when the Result pick is "Other", i.e. the free-text box is the real answer.</summary>
    Private Function IsOtherSelected() As Boolean
        Return CmbResult.SelectedItem IsNot Nothing AndAlso
               String.Equals(CmbResult.SelectedItem.ToString(), "Other", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Shows or hides the whole Serial Number / Result / Save section. The "Other" pair carries a
    ''' second condition on top of this one, so it is only ever visible when the section is showing
    ''' AND "Other" is the pick - never revealed by the section alone.
    ''' </summary>
    Private Sub SetQuriSectionVisible(visible As Boolean)
        LblSerialNbCaption.Visible = visible
        TxtSerialNb.Visible = visible
        LblResultCaption.Visible = visible
        CmbResult.Visible = visible
        BtnSave.Visible = visible
        LblSetInfo.Visible = visible AndAlso IsAssemblyStation()

        Dim showOther As Boolean = visible AndAlso IsOtherSelected()
        LblResultOther.Visible = showOther
        TxtResultOther.Visible = showOther
    End Sub

    ''' <summary>Empties the section, so nothing typed for one station can be saved against another.</summary>
    Private Sub ClearQuriSection()
        TxtSerialNb.Clear()
        CmbResult.SelectedIndex = -1
        TxtResultOther.Clear()
        ResetAssemblySet()
    End Sub

    ''' <summary>Forgets the set being built, so the next MB scan starts a fresh one.</summary>
    Private Sub ResetAssemblySet()
        _setMbSerial = ""
        _setExisting.Clear()
        _setExistingResult = ""
        UpdateSetInfoLabel()
    End Sub

    ''' <summary>Shows which set is being built and how many of the five are accounted for.</summary>
    Private Sub UpdateSetInfoLabel()
        If Not IsAssemblyStation() Then
            LblSetInfo.Text = ""
            Return
        End If
        If _setMbSerial = "" Then
            LblSetInfo.Text = "Scan the MB serial first"
            Return
        End If
        LblSetInfo.Text = "Set " & _setMbSerial & " - " &
                          (_setExisting.Count + ScannedSerials().Count) & " of " & AssemblySetSize
    End Sub

    ''' <summary>
    ''' The Station Type is saved as part of the row, so changing it invalidates whatever is already
    ''' in the section - it is cleared rather than left to be saved against the wrong station.
    ''' </summary>
    Private Sub CmbStation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbStation.SelectedIndexChanged
        ClearQuriSection()
        SetQuriSectionVisible(IsQuriStation())
        UpdateSetInfoLabel()
    End Sub

    ''' <summary>
    ''' Shows the free-text box only while "Other" is the selected Result, and empties it on every
    ''' other pick - otherwise a note typed against "Other" would sit behind a hidden control and
    ''' still be there if the box were later read.
    ''' </summary>
    Private Sub CmbResult_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbResult.SelectedIndexChanged
        Dim showOther As Boolean = IsQuriStation() AndAlso IsOtherSelected()
        LblResultOther.Visible = showOther
        TxtResultOther.Visible = showOther
        If showOther Then
            TxtResultOther.Focus()
        Else
            TxtResultOther.Clear()
        End If
    End Sub

    '========================
    ' SAVE
    '========================

    ''' <summary>
    ''' Writes the current Station Type / Serial Number / Result to InitoQuri_SerialNumber.
    ''' Standalone capture - it does not stage anything out, move a WIP stage or touch the QR log.
    ''' When the Result is "Other" the operator's free text is saved as the result, not the literal
    ''' word "Other", which would record nothing useful.
    ''' </summary>
    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Dim stages As String = CmbStation.Text.Trim()
        Dim serialNb As String = TxtSerialNb.Text.Trim()

        Dim isOther As Boolean = IsOtherSelected()
        Dim results As String = ""
        If CmbResult.SelectedItem IsNot Nothing Then results = CmbResult.SelectedItem.ToString()
        If isOther Then results = TxtResultOther.Text.Trim()

        ' What gets written, and under which set number. Assembly saves the whole set; every other
        ' station saves the one serial in the box with no set number at all.
        Dim toSave As New List(Of String)
        Dim setKey As String = ""

        If IsAssemblyStation() Then
            If _setMbSerial = "" Then
                MessageBox.Show("Scan the MB board serial first - it is the set number.",
                                "MB Serial Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtSerialNb.Focus()
                Return
            End If
            setKey = _setMbSerial
            toSave = ScannedSerials()

            If _setExisting.Count >= AssemblySetSize Then
                MessageBox.Show("Set " & _setMbSerial & " is already complete - all " & AssemblySetSize &
                                " serial numbers are saved." & vbCrLf & vbCrLf &
                                "There is nothing new to write.",
                                "Set Already Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim total As Integer = _setExisting.Count + toSave.Count
            If total <> AssemblySetSize Then
                MessageBox.Show("A set must hold exactly " & AssemblySetSize & " serial numbers." & vbCrLf & vbCrLf &
                                "Already saved:  " & _setExisting.Count & vbCrLf &
                                "Scanned now:    " & toSave.Count & vbCrLf &
                                "Total:          " & total & vbCrLf & vbCrLf &
                                "Scan the remaining " & (AssemblySetSize - total) & " before saving.",
                                "Incomplete Set", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtSerialNb.Focus()
                Return
            End If
        Else
            If serialNb = "" Then
                MessageBox.Show("Enter the Serial Number before saving.",
                                "Serial Number Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtSerialNb.Focus()
                Return
            End If
            ' Backstop. The KeyDown / Leave checks normally catch this first, but clicking Save
            ' directly from the box is one path where the warning could otherwise be dismissed and
            ' the row saved anyway.
            If IsWrongSerialForStation() Then
                RejectWrongSerial()
                Return
            End If
            toSave.Add(serialNb)
        End If

        If CmbResult.SelectedItem Is Nothing Then
            MessageBox.Show("Select a Result before saving.",
                            "Result Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CmbResult.Focus()
            Return
        End If
        If isOther AndAlso results = "" Then
            MessageBox.Show("Enter the Other result before saving.",
                            "Result Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtResultOther.Focus()
            Return
        End If

        ' The column widths are the real limit. Catch an over-long value here and say so, rather
        ' than letting SQL Server reject the whole insert with a String-or-binary-truncated error.
        ' Backstop for the duplicate rule. The scan-time checks normally catch this, but a scanner
        ' that sends no trailing Enter never reaches them - and nothing may be written twice.
        For Each sn As String In toSave
            If mySig.InitoQuriSerialExists(sn) Then
                ShowResult("DUPLICATE SCAN - NOT ALLOWED", Color.OrangeRed)
                FlashUI(Color.MistyRose)
                MessageBox.Show("Duplication scan is not allowed." & vbCrLf & vbCrLf &
                                sn & " is already recorded." & vbCrLf & vbCrLf &
                                "Nothing has been saved.",
                                "Duplicate Scan", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TxtSerialNb.Focus()
                Return
            End If
        Next

        For Each sn As String In toSave
            If sn.Length > 200 Then
                MessageBox.Show("Serial number [" & sn & "] is " & sn.Length &
                                " characters - the column holds 200." & vbCrLf &
                                "Check what was scanned into the Serial Number box.",
                                "Serial Number Too Long", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtSerialNb.Focus()
                Return
            End If
        Next
        If results.Length > 1000 Then
            MessageBox.Show("Result is " & results.Length & " characters - the column holds 1000.",
                            "Result Too Long", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtResultOther.Focus()
            Return
        End If

        ' Disabled for the round trip so a double-click cannot write the row twice - the table has
        ' no unique key, so a duplicate would simply be accepted.
        Dim errMsg As String = ""
        BtnSave.Enabled = False
        Try
            If mySig.SaveInitoQuriSerialNumbers(toSave, stages, results, setKey, errMsg) Then
                If setKey <> "" Then
                    ShowResult("SAVED SET " & setKey & " - " & toSave.Count & " serial(s)", Color.Green)
                Else
                    ShowResult("SAVED - " & toSave(0), Color.Green)
                End If
                FlashUI(Color.LightGreen)
                ' Ready for the next entry. Station Type is left alone - it does not change per board.
                ClearQuriSection()
                TxtSerialNb.Focus()
            Else
                ShowResult("SAVE FAILED", Color.DarkRed)
                FlashUI(Color.MistyRose)
                MessageBox.Show("The record was NOT saved - nothing has been written." & vbCrLf & vbCrLf & errMsg,
                                "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            BtnSave.Enabled = True
        End Try
    End Sub

    ''' <summary>
    ''' Opens the Quarantine report in the default browser. Wrapped because Process.Start throws if
    ''' no browser is registered on the station - a failed report link must never take the scan form
    ''' down mid-shift.
    ''' </summary>
    Private Sub LnkQuarantineReport_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkQuarantineReport.LinkClicked
        Try
            LnkQuarantineReport.LinkVisited = True
            System.Diagnostics.Process.Start(QuarantineReportUrl)
        Catch ex As Exception
            MessageBox.Show("Could not open the Quarantine report." & vbCrLf & vbCrLf &
                            QuarantineReportUrl & vbCrLf & vbCrLf & ex.Message,
                            "Report", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    '========================
    ' FLASH
    '========================
    Private Sub FlashUI(flashColor As Color)
        originalBackColor = Me.BackColor
        Me.BackColor = flashColor
        flashTimer.Interval = 120
        AddHandler flashTimer.Tick, AddressOf ResetFlash
        flashTimer.Start()
    End Sub

    Private Sub ResetFlash(sender As Object, e As EventArgs)
        flashTimer.Stop()
        RemoveHandler flashTimer.Tick, AddressOf ResetFlash
        Me.BackColor = originalBackColor
    End Sub

    Private Sub IncrementScanCount()
        scanCount += 1
        Dim lbl = DirectCast(Me.Controls("LblScanCount"), Label)
        lbl.Text = "Scans: " & scanCount
    End Sub

    '========================
    ' FAILURE CATEGORY PANEL HELPERS
    '========================
    Private Sub ShowFailureCategoryPanel(visible As Boolean)
        Dim pnl = DirectCast(Me.Controls("PnlFailureCategory"), Panel)
        pnl.Visible = visible
        If Not visible Then
            ResetFailureCategoryPanel(pnl)
        End If
    End Sub

    Private Sub ResetFailureCategoryPanel(pnl As Panel)
        _selectedFailureCategories.Clear()
        _pendingFailQr = Nothing
        Dim lbl = DirectCast(pnl.Controls("LblSelectedCategories"), Label)
        lbl.Text = "No categories selected"
        lbl.ForeColor = Color.DimGray
        Dim btnConfirm = DirectCast(pnl.Controls("BtnConfirmFail"), Button)
        btnConfirm.Enabled = False
    End Sub

    ''' <summary>
    ''' Opens the MultiSelectDropdown so the operator can pick one or more failure categories.
    ''' </summary>
    Private Sub BtnSelectFailures_Click(sender As Object, e As EventArgs)
        Dim dropdown As New MultiSelectDropdown With {
            .AvailableOptions = ManualQcFailureCategories.ToList()
        }

        ' Pre-load any already selected values
        Dim currentValue As String = String.Join(", ", _selectedFailureCategories)
        dropdown.LoadOptions(currentValue)

        If dropdown.ShowDialog() = DialogResult.OK AndAlso
           dropdown.SelectedValues IsNot Nothing AndAlso
           dropdown.SelectedValues.Count > 0 Then

            _selectedFailureCategories = dropdown.SelectedValues

            Dim pnl = DirectCast(Me.Controls("PnlFailureCategory"), Panel)
            Dim lbl = DirectCast(pnl.Controls("LblSelectedCategories"), Label)
            lbl.Text = String.Join(", ", _selectedFailureCategories)
            lbl.ForeColor = Color.DarkRed

            Dim btnConfirm = DirectCast(pnl.Controls("BtnConfirmFail"), Button)
            btnConfirm.Enabled = True
        End If
    End Sub

    ''' <summary>
    ''' Confirms the fail stage-out with all selected failure categories.
    ''' Each selected category is submitted as a separate defect entry.
    ''' </summary>
    Private Sub BtnConfirmFail_Click(sender As Object, e As EventArgs)
        If _pendingFailQr Is Nothing Then Return
        If _selectedFailureCategories Is Nothing OrElse _selectedFailureCategories.Count = 0 Then Return

        Dim parsedPending = ParseQr(_pendingFailQr)
        Dim mappedQR = GetFullQrMap(mySig.GetLatestQrByTokenAndStation(parsedPending.ComponentId, "preeol,"))
        ' Main board from the preeol log, else from the NG -> main board marriage (see ResolveMainBoard).
        Dim pcbaSerial As String = ResolveMainBoard(mappedQR, parsedPending.ComponentId)
        If String.IsNullOrEmpty(pcbaSerial) Then
            MissingPreeolBoard(Nothing, parsedPending.ComponentId)
            ShowFailureCategoryPanel(False)
            TxtScan.Focus()
            Return
        End If
        ' The stage-out remark is THIS station's test UUID - the QR just scanned. mappedQR is the
        ' unit's PRE-EOL log (used only to find the main board), so its uuid stamped Pre-EOL's UUID
        ' on every later stage and Report_InitoNG_Detailed_report showed it repeated (Oct-2026).
        Dim failRemarkUuid As String = parsedPending.UUID

        ' Check if main board is blocked before proceeding
        If IsSerialNumberBlocked(pcbaSerial) Then
            ShowFailureCategoryPanel(False)
            TxtScan.Focus()
            Return
        End If

        Dim wipstage = mySig.getWipStageForASerialNb(pcbaSerial)

        If wipstage.Contains(stationAndStagemap(CmbStation.Text)) Then
            Dim clsautostageout As New clsAutoStageOut("Rework", "")
            clsautostageout.openConnection()
            If CheckAndBlockOnExcessiveFails(pcbaSerial, wipstage, clsautostageout) Then
                ShowFailureCategoryPanel(False)
                TxtScan.Focus()
                Return
            End If

            Dim componentLocations As New List(Of String)
            Dim defectDetails As New List(Of String)
            For Each cat In _selectedFailureCategories
                componentLocations.Add("")
                defectDetails.Add("")
            Next

            clsautostageout.updatePassFailInitoNG(pcbaSerial, "F", failRemarkUuid,
                                                  Nothing, _selectedFailureCategories, componentLocations, defectDetails)

            Dim categoryDisplay As String = String.Join(" | ", _selectedFailureCategories)
            ShowResult("FAILED at " & parsedPending.StationType.ToUpper() & " - " & categoryDisplay, Color.Red)
            FlashUI(Color.MistyRose)
            LoadComponents(_pendingFailQr)
        Else
            ShowStageMismatchMessage(wipstage)
        End If

        ShowFailureCategoryPanel(False)
        TxtScan.Focus()
    End Sub

    '========================
    ' SCAN HANDLER
    '========================
    Private Sub TxtScan_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtScan.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If TxtScan.Text.Trim() = "" Then Return
            ProcessScan()
            IncrementScanCount()
        End If
    End Sub

    ' Rollback state for the scan currently being processed. The QR log row is inserted before the
    ' stage-out runs, so if processing does not complete we must delete that row again - otherwise the
    ' UK_QRData unique index turns every rescan into "DUPLICATE SCAN" and the board is stranded.
    Private _insertedQr As String = ""
    Private _scanCompleted As Boolean = False
    ' True when this scan's log row already existed, i.e. we are retrying a scan that logged but never
    ' completed. Lets the stage check distinguish "already processed" from "never processed".
    Private _wasDuplicateScan As Boolean = False
    ' Set by ResolveMainBoard when the scanned device is married to MORE THAN ONE main board, so the
    ' operator is told to get the marriage corrected instead of a board being guessed.
    Private _resolveAmbiguity As String = ""

    ''' <summary>
    ''' Wraps the scan processing so a QR that does not process as expected (bail-out or unexpected
    ''' error) has its just-inserted log row removed and the operator is asked to scan again.
    ''' </summary>
    Private Sub ProcessScan()
        _insertedQr = ""
        _scanCompleted = False
        _wasDuplicateScan = False
        _resolveAmbiguity = ""
        Try
            ProcessScanInner()
        Catch ex As Exception
            RollbackScanLog("Unexpected error while processing the scan:" & vbCrLf & ex.Message)
            Return
        End Try
        ' Reached a bail-out path (early Return) after the log was inserted - roll it back.
        If _insertedQr <> "" AndAlso Not _scanCompleted Then
            RollbackScanLog("")
        End If
    End Sub

    ''' <summary>Deletes the inserted QR log row and tells the operator to scan again.</summary>
    Private Sub RollbackScanLog(extraMessage As String)
        If _insertedQr = "" Then
            If extraMessage <> "" Then
                ShowResult("SCAN NOT PROCESSED", Color.DarkRed)
                FlashUI(Color.MistyRose)
                MessageBox.Show(extraMessage, "Scan Not Processed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Return
        End If

        Dim removed As Boolean = True
        Try
            mySig.DeleteInitoLog(_insertedQr)
        Catch ex As Exception
            removed = False
        End Try
        _insertedQr = ""

        ShowResult("NOT PROCESSED - SCAN AGAIN", Color.DarkRed)
        FlashUI(Color.MistyRose)
        DgvComponents.Rows.Clear()
        TxtScan.Clear()
        TxtScan.Focus()

        ' The bail-out paths already showed their own reason dialog, so don't stack a second one on
        ' top - the red banner tells the operator to scan again. Only pop a dialog when there is
        ' something new to say: an unexpected error, or a record we could not remove.
        If Not removed Then
            MessageBox.Show("This QR was not processed, and its scan record could NOT be removed." & vbCrLf & vbCrLf &
                            "Do not rescan yet - contact IT, otherwise the next scan will be rejected as a duplicate.",
                            "Scan Record Not Removed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        ElseIf extraMessage <> "" Then
            MessageBox.Show(extraMessage & vbCrLf & vbCrLf &
                            "The scan record has been removed - please SCAN THE QR AGAIN.",
                            "Scan Again", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ProcessScanInner()
        Dim input As String = TxtScan.Text.Trim()
        If input = "" Then Return

        ' =========================================
        ' CASE 1: FULL QR SCANNED
        ' =========================================
        If input.Contains(",") Then

            Dim qr As String = input
            Dim parsed = ParseQr(qr)

            If IsStationMismatch(parsed.StationType) Then
                ShowResult("WRONG STATION - QR IS FROM " & parsed.StationType.ToUpper(), Color.DarkRed)
                DgvComponents.Rows.Clear()
                TxtScan.Clear()
                Return
            End If

            Try
                mySig.InsertInitoLogs(qr)
                ' Remember what we inserted so it can be rolled back if processing does not complete.
                _insertedQr = qr
            Catch ex As SqlException
                If ex.Number = 2627 OrElse ex.Number = 2601 Then
                    ' The log row already exists (UK_QRData). That is EITHER a board that was already
                    ' processed, OR a board whose earlier scan logged but never completed - historically
                    ' the latter could never be recovered, because this branch aborted before the
                    ' stage-out. Carry on instead: the WIP-stage check below is the real guard against
                    ' double processing. If the board still sits at this station the work never happened
                    ' and the retry completes it; if it has already advanced, the stage check rejects it
                    ' as a duplicate. The existing log row is left untouched either way.
                    _wasDuplicateScan = True
                    ShowResult("RETRY - COMPLETING PREVIOUS INCOMPLETE SCAN", Color.DarkOrange)
                Else
                    ShowResult("DATABASE ERROR", Color.Red)
                    DgvComponents.Rows.Clear()
                    TxtScan.Clear()
                    Return
                End If
            End Try

            ' =========================================
            ' BLOCKED CHECK — resolve main board serial and check before any stage-out
            ' =========================================
            Dim mainBoardSerial As String = ""
            Dim mappedQRForBlockCheck As Dictionary(Of String, String) = Nothing

            If CmbStation.Text = "assembly" Then
                mainBoardSerial = parsed.ComponentId
            ElseIf CmbStation.Text = "packaging" Then
                Dim tempMap = GetFullQrMap(qr)
                Dim deviceVal As String = "" : If tempMap.ContainsKey("device") Then deviceVal = tempMap("device")
                If Not String.IsNullOrEmpty(deviceVal) Then
                    mappedQRForBlockCheck = GetFullQrMap(mySig.GetLatestQrByTokenAndStation(deviceVal, "preeol,"))
                    ' Marriage fallback, so a blocked board is still caught when the preeol log is missing.
                    mainBoardSerial = ResolveMainBoard(mappedQRForBlockCheck, deviceVal)
                End If
            ElseIf CmbStation.Text = "eol" OrElse CmbStation.Text = "eolqc" OrElse CmbStation.Text = "preeolqc" Then
                Dim preeolQr As String = mySig.GetLatestQrByTokenAndStation(parsed.ComponentId, "preeol,")
                mappedQRForBlockCheck = GetFullQrMap(preeolQr)
                ' Use the marriage fallback too, so a blocked board is still caught when its preeol
                ' log is missing (previously mainBoardSerial stayed empty and the block check was skipped).
                mainBoardSerial = ResolveMainBoard(mappedQRForBlockCheck, parsed.ComponentId)
            Else
                ' preeol — pcba is in the scanned QR itself
                Dim tempMap = GetFullQrMap(qr)
                If tempMap.ContainsKey("pcba") Then mainBoardSerial = tempMap("pcba")
            End If

            ' Retry of an already-logged QR: decide precisely whether the previous scan actually did its
            ' work by looking for a stage-out record for this board at this station's stage. A record
            ' means it was processed -> genuine duplicate, abort. No record means the earlier scan logged
            ' but never staged out -> let this scan complete it (self-heal).
            ' Log-only stations (camera / battery) have no stage-out to complete, so a repeat scan there
            ' is always a true duplicate - there is nothing to recover.
            If _wasDuplicateScan AndAlso Not stationAndStagemap.ContainsKey(CmbStation.Text) Then
                ShowResult("DUPLICATE SCAN", Color.OrangeRed)
                DgvComponents.Rows.Clear()
                TxtScan.Clear()
                Return
            End If

            If _wasDuplicateScan AndAlso Not String.IsNullOrEmpty(mainBoardSerial) AndAlso
               stationAndStagemap.ContainsKey(CmbStation.Text) Then
                Dim priorStageOutId As Integer = -1
                Try
                    priorStageOutId = CInt(mySig.getworderopserialNumberforstage(mainBoardSerial, stationAndStagemap(CmbStation.Text)))
                Catch ex As Exception
                    priorStageOutId = -1
                End Try
                If priorStageOutId > 0 Then
                    ShowResult("DUPLICATE SCAN - ALREADY PROCESSED", Color.OrangeRed)
                    MessageBox.Show("This QR has already been scanned and processed at this station." & vbCrLf & vbCrLf &
                                    "Board: " & mainBoardSerial & vbCrLf &
                                    "Station: " & stationAndStagemap(CmbStation.Text) & vbCrLf & vbCrLf &
                                    "No action needed.",
                                    "Duplicate Scan", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    DgvComponents.Rows.Clear()
                    TxtScan.Clear()
                    Return
                End If
            End If

            If Not String.IsNullOrEmpty(mainBoardSerial) AndAlso IsSerialNumberBlocked(mainBoardSerial) Then
                DgvComponents.Rows.Clear()
                TxtScan.Clear()
                Return
            End If

            ' =========================================
            ' REWORK CHECK — boards in rework must be handled via FrmRework
            ' =========================================
            If Not String.IsNullOrEmpty(mainBoardSerial) Then
                Dim currentWipForReworkCheck As String = mySig.getWipStageForASerialNb(mainBoardSerial)
                If Not String.IsNullOrEmpty(currentWipForReworkCheck) AndAlso currentWipForReworkCheck.Contains("(Rework)") Then
                    ShowResult("REWORK - USE REWORK FORM", Color.DarkOrange)
                    FlashUI(Color.MistyRose)
                    MessageBox.Show("Serial number " & mainBoardSerial & " is currently in REWORK stage." & vbCrLf &
                                    "(" & currentWipForReworkCheck & ")" & vbCrLf & vbCrLf &
                                    "Rework boards must be processed through the Rework form." & vbCrLf &
                                    "This station cannot process boards in rework.",
                                    "Board In Rework", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    DgvComponents.Rows.Clear()
                    TxtScan.Clear()
                    Return
                End If
            End If

            ' =========================================
            ' PASS / FAIL LOGIC (existing code continues here)
            ' =========================================
            Dim passStatus = mySig.IsLatestPassInitoNG(parsed.ComponentId, CmbStation.Text)

            If passStatus Is Nothing Then
                ShowResult("NOT TESTED", Color.DarkOrange)
                ShowFailureCategoryPanel(False)

            ElseIf passStatus.Value Then
                ' PASS CASE
                ShowFailureCategoryPanel(False)
                Dim clsautostageout As New clsAutoStageOut("", "")
                clsautostageout.openConnection()
                Dim mappedQR = GetFullQrMap(qr)

                If CmbStation.Text = "assembly" Then
                    Dim productid = mySig.GetProductIdForProductCode(mySig.getProductCodeForASerialNb(parsed.ComponentId))
                    Dim wipstage = mySig.getWipStageForASerialNb(parsed.ComponentId)
                    Dim subassemblies As New Dictionary(Of String, String)
                    If wipstage.Contains(stationAndStagemap(CmbStation.Text)) Then
                        Dim subassylist = clsautostageout.getsubassembilesList(productid, wipstage.Substring(0, 3))
                        For Each subassy In subassylist
                            If subassy.Contains("_PB") AndAlso mappedQR.ContainsKey("power_board") Then
                                subassemblies.Add(subassy, mappedQR("power_board"))
                            ElseIf subassy.Contains("_SIB") AndAlso mappedQR.ContainsKey("strip_illumination_board") Then
                                subassemblies.Add(subassy, mappedQR("strip_illumination_board"))
                            ElseIf subassy.Contains("_SSB") AndAlso mappedQR.ContainsKey("strip_side_board") Then
                                subassemblies.Add(subassy, mappedQR("strip_side_board"))
                            ElseIf subassy.Contains("CAM") AndAlso mappedQR.ContainsKey("qc_camera") Then
                                subassemblies.Add(subassy, mappedQR("qc_camera"))
                            End If
                        Next

                        ' Verify camera has a latest PASS log from Camera QC station
                        Dim cameraSerial As String = ""
                        If mappedQR.ContainsKey("camera") Then cameraSerial = mappedQR("camera")
                        If String.IsNullOrEmpty(cameraSerial) AndAlso mappedQR.ContainsKey("qc_camera") Then cameraSerial = mappedQR("qc_camera")

                        If String.IsNullOrEmpty(cameraSerial) Then
                            ShowResult("BLOCKED - NO CAMERA SERIAL IN QR", Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        Dim cameraPassStatus = mySig.IsLatestPassInitoNG(cameraSerial, "camera")
                        If cameraPassStatus Is Nothing Then
                            ShowResult("BLOCKED - CAMERA " & cameraSerial & " HAS NO TEST LOG", Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            MessageBox.Show("Camera serial " & cameraSerial & " has no test log from Camera QC station." & vbCrLf &
                                            "The camera must pass Camera QC before assembly.",
                                            "Camera Not Tested", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        ElseIf Not cameraPassStatus.Value Then
                            ShowResult("BLOCKED - CAMERA " & cameraSerial & " FAILED AT CAMERA QC", Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            MessageBox.Show("Camera serial " & cameraSerial & " has FAILED at Camera QC station." & vbCrLf &
                                            "Only cameras with a latest PASS status can be assembled.",
                                            "Camera QC Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        ' Check if any subassembly is already married to a different board
                        Dim pbVal As String = "" : If mappedQR.ContainsKey("power_board") Then pbVal = mappedQR("power_board")
                        Dim sibVal As String = "" : If mappedQR.ContainsKey("strip_illumination_board") Then sibVal = mappedQR("strip_illumination_board")
                        Dim ssbVal As String = "" : If mappedQR.ContainsKey("strip_side_board") Then ssbVal = mappedQR("strip_side_board")
                        Dim camVal As String = "" : If mappedQR.ContainsKey("qc_camera") Then camVal = mappedQR("qc_camera")

                        ' Verify all 4 PCB serials (MB + PB + SIB + SSB) come from the SAME PCB vendor.
                        ' The vendor is the first 3 chars of the serial (CEN / HSX / WON / SUN).
                        ' At the assembly station the main-board serial is parsed.ComponentId (QR index 5);
                        ' the "pcba" field (index 12) is only populated at later stations.
                        Dim mbVal As String = parsed.ComponentId

                        Dim pcbVendor As String = ""
                        For Each boardSerial In New String() {mbVal, pbVal, sibVal, ssbVal}
                            Dim vendor As String = PcbVendorPrefix(boardSerial)
                            If vendor = "" Then Continue For
                            If pcbVendor = "" Then
                                pcbVendor = vendor
                            ElseIf Not pcbVendor.Equals(vendor, StringComparison.OrdinalIgnoreCase) Then
                                ShowResult("BLOCKED - MIXED PCB VENDOR", Color.DarkRed)
                                FlashUI(Color.MistyRose)
                                MessageBox.Show("Please use the same PCB vendor for all units.", "Mixed PCB Vendor",
                                                MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                DgvComponents.Rows.Clear()
                                TxtScan.Clear()
                                Return
                            End If
                        Next

                        ' Verify board sub-assemblies have completed their production WO (WipStage = Closed)
                        If CheckSubassemblyIsClosedWip(pbVal, "Power Board") OrElse
                           CheckSubassemblyIsClosedWip(sibVal, "Strip Illumination Board") OrElse
                           CheckSubassemblyIsClosedWip(ssbVal, "Strip Side Board") Then
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        If CheckAndBlockIfSubassemblyAlreadyLinked(pbVal, parsed.ComponentId, "Assembly") OrElse
                           CheckAndBlockIfSubassemblyAlreadyLinked(sibVal, parsed.ComponentId, "Assembly") OrElse
                           CheckAndBlockIfSubassemblyAlreadyLinked(ssbVal, parsed.ComponentId, "Assembly") OrElse
                           CheckAndBlockIfSubassemblyAlreadyLinked(camVal, parsed.ComponentId, "Assembly") Then
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        clsautostageout.updatePassFailInitoNG(parsed.ComponentId, "P", mappedQR("uuid"), subassemblies)
                    Else
                        ShowStageMismatchMessage(mySig.getWipStageForASerialNb(parsed.ComponentId))
                        DgvComponents.Rows.Clear()
                        TxtScan.Clear()
                        Return
                    End If

                ElseIf CmbStation.Text = "preeol" Then
                    ' pcba comes from the scanned QR itself at this station.
                    If Not mappedQR.ContainsKey("pcba") OrElse String.IsNullOrEmpty(mappedQR("pcba")) Then
                        ShowResult("QR MISSING MAIN BOARD FIELD", Color.DarkRed)
                        FlashUI(Color.MistyRose)
                        DgvComponents.Rows.Clear()
                        TxtScan.Clear()
                        clsautostageout.closeConnection()
                        Return
                    End If
                    Dim productid = mySig.GetProductIdForProductCode(mySig.getProductCodeForASerialNb(mappedQR("pcba")))
                    Dim wipstage = mySig.getWipStageForASerialNb(mappedQR("pcba"))
                    Dim subassemblies As New Dictionary(Of String, String)
                    If Not String.IsNullOrEmpty(wipstage) AndAlso wipstage.Contains(stationAndStagemap(CmbStation.Text)) Then
                        Dim subassylist = clsautostageout.getsubassembilesList(productid, wipstage.Substring(0, 3))
                        For Each subassy In subassylist
                            If subassy.Contains("IN1NG001-005") AndAlso mappedQR.ContainsKey("osa") Then
                                subassemblies.Add(subassy, mappedQR("osa"))
                            ElseIf subassy.Contains("BASE -SENSOR TRACKER") AndAlso mappedQR.ContainsKey("base_cover") Then
                                subassemblies.Add(subassy, mappedQR("base_cover"))
                            End If
                        Next

                        Dim osaVal As String = "" : If mappedQR.ContainsKey("osa") Then osaVal = mappedQR("osa")
                        Dim bcVal As String = "" : If mappedQR.ContainsKey("base_cover") Then bcVal = mappedQR("base_cover")

                        ' Verify the NG board matches the Main board.
                        ' Main: CEN2622MB00001 (mappedQR("pcba")) vs NG: CEN2622NG00001 (mappedQR("main_board")).
                        ' Layout [VENDOR:3][YYWW:4][TYPE:2][SEQ:5] - prefix (first 7) and sequence (last 5)
                        ' must match; the 2-char type segment (MB vs NG) is expected to differ.
                        Dim mbBoard As String = mappedQR("pcba")
                        Dim ngBoard As String = "" : If mappedQR.ContainsKey("main_board") Then ngBoard = mappedQR("main_board")
                        If Not String.IsNullOrEmpty(ngBoard) AndAlso mbBoard.Length >= 12 AndAlso ngBoard.Length >= 12 Then
                            If Not mbBoard.Substring(0, 7).Equals(ngBoard.Substring(0, 7), StringComparison.OrdinalIgnoreCase) OrElse
                               Not Strings.Right(mbBoard, 5).Equals(Strings.Right(ngBoard, 5), StringComparison.OrdinalIgnoreCase) Then
                                ShowResult("BLOCKED - NG/MAIN BOARD MISMATCH", Color.DarkRed)
                                FlashUI(Color.MistyRose)
                                MessageBox.Show("NG board " & ngBoard & " does not match main board " & mbBoard & "." & vbCrLf &
                                                "Prefix and serial number must be identical.",
                                                "NG / Main Board Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                DgvComponents.Rows.Clear()
                                TxtScan.Clear()
                                Return
                            End If
                        End If

                        ' Verify OSA has completed its production WO (WipStage = Closed)
                        If CheckSubassemblyIsClosedWip(osaVal, "OSA") Then
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        If CheckAndBlockIfSubassemblyAlreadyLinked(osaVal, mappedQR("pcba"), "Pre-EOL") OrElse
                           CheckAndBlockIfSubassemblyAlreadyLinked(bcVal, mappedQR("pcba"), "Pre-EOL") Then
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        clsautostageout.updatePassFailInitoNG(mappedQR("pcba"), "P", mappedQR("uuid"), subassemblies)
                    Else
                        ShowStageMismatchMessage(mySig.getWipStageForASerialNb(mappedQR("pcba")))
                        DgvComponents.Rows.Clear()
                        TxtScan.Clear()
                        Return
                    End If

                ElseIf CmbStation.Text = "packaging" Then
                    Dim batteryVal As String = "" : If mappedQR.ContainsKey("battery") Then batteryVal = mappedQR("battery")
                    Dim batterycoverVal As String = "" : If mappedQR.ContainsKey("component_id") Then batterycoverVal = mappedQR("component_id")
                    Dim deviceVal As String = "" : If mappedQR.ContainsKey("device") Then deviceVal = mappedQR("device")

                    If String.IsNullOrEmpty(deviceVal) Then
                        ShowResult("QR MISSING DEVICE FIELD", Color.DarkRed)
                        DgvComponents.Rows.Clear()
                        TxtScan.Clear()
                        Return
                    End If

                    ' Same lookup the block check already ran for this scan - reuse it, don't query again.
                    mappedQR = If(mappedQRForBlockCheck, GetFullQrMap(mySig.GetLatestQrByTokenAndStation(deviceVal, "preeol,")))
                    ' Main board from the device's preeol log, else from the BASE -SENSOR TRACKER
                    ' marriage - same fallback as the eol/eolqc/preeolqc stations.
                    Dim pkgMb As String = ResolveMainBoard(mappedQR, deviceVal)
                    If String.IsNullOrEmpty(pkgMb) Then
                        MissingPreeolBoard(Nothing, deviceVal)
                        clsautostageout.closeConnection()
                        Return
                    End If
                    ' Remark = this station's own test UUID (the scanned QR), not the preeol log's.
                    Dim pkgRemarkUuid As String = parsed.UUID
                    Dim productid = mySig.GetProductIdForProductCode(mySig.getProductCodeForASerialNb(pkgMb))
                    Dim wipstage = mySig.getWipStageForASerialNb(pkgMb)
                    Dim subassemblies As New Dictionary(Of String, String)
                    If Not String.IsNullOrEmpty(wipstage) AndAlso wipstage.Contains(stationAndStagemap(CmbStation.Text)) Then
                        Dim subassylist = clsautostageout.getsubassembilesList(productid, wipstage.Substring(0, 3))
                        For Each subassy In subassylist
                            If subassy.Contains("Battery QR CODE") Then
                                subassemblies.Add(subassy, batteryVal)
                            End If
                        Next

                        ' Verify battery has a latest PASS log from Battery station
                        If String.IsNullOrEmpty(batteryVal) Then
                            ShowResult("BLOCKED - NO BATTERY SERIAL IN QR", Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        Dim batteryPassStatus = mySig.IsLatestPassInitoNG(batteryVal, "battery")
                        If batteryPassStatus Is Nothing Then
                            ShowResult("BLOCKED - BATTERY " & batteryVal & " HAS NO TEST LOG", Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            MessageBox.Show("Battery serial " & batteryVal & " has no test log from Battery station." & vbCrLf &
                                            "The battery must pass Battery test before packaging.",
                                            "Battery Not Tested", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        ElseIf Not batteryPassStatus.Value Then
                            ShowResult("BLOCKED - BATTERY " & batteryVal & " FAILED AT BATTERY STATION", Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            MessageBox.Show("Battery serial " & batteryVal & " has FAILED at Battery station." & vbCrLf &
                                            "Only batteries with a latest PASS status can be packaged.",
                                            "Battery Test Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        ' Check if battery is already linked to a different main board
                        If CheckAndBlockIfSubassemblyAlreadyLinked(batteryVal, pkgMb, "Packaging") Then
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                        Dim marriedMBforBatteryCover As String = mySig.getParentSerialNumberForSubAssemblySerialNumber(batterycoverVal)
                        If Not pkgMb.Equals(marriedMBforBatteryCover, StringComparison.OrdinalIgnoreCase) Then
                            ShowResult("BATTERY COVER MISMATCH - Expected: " & marriedMBforBatteryCover & ", Current: " & pkgMb, Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If
                        clsautostageout.updatePassFailInitoNG(pkgMb, "P", pkgRemarkUuid, subassemblies)
                    Else
                        ShowStageMismatchMessage(wipstage)
                        DgvComponents.Rows.Clear()
                        TxtScan.Clear()
                        Return
                    End If

                ElseIf CmbStation.Text = "eol" OrElse CmbStation.Text = "eolqc" OrElse CmbStation.Text = "preeolqc" Then
                    ' Same lookup the block check already ran for this scan - reuse it, don't query again.
                    mappedQR = If(mappedQRForBlockCheck, GetFullQrMap(mySig.GetLatestQrByTokenAndStation(parsed.ComponentId, "preeol,")))
                    ' Main board comes from the preeol log, or - when that log is missing - from the
                    ' NG -> main board marriage Sigma recorded at preeol stage-out.
                    Dim mbSerial As String = ResolveMainBoard(mappedQR, parsed.ComponentId)
                    If String.IsNullOrEmpty(mbSerial) Then
                        MissingPreeolBoard(Nothing, parsed.ComponentId)
                        clsautostageout.closeConnection()
                        Return
                    End If
                    ' The stage-out remark is this station's own test UUID - the QR just scanned. mappedQR
                    ' here is the unit's PRE-EOL log, so taking its uuid recorded Pre-EOL's UUID at every
                    ' later stage (Oct-2026); it is used only to resolve the main board.
                    Dim remarkUuid As String = parsed.UUID
                    Dim wipstage = mySig.getWipStageForASerialNb(mbSerial)
                    If Not String.IsNullOrEmpty(wipstage) AndAlso wipstage.Contains(stationAndStagemap(CmbStation.Text)) Then
                        If wipstage.Contains("[") AndAlso wipstage.Contains("]") Then
                            Dim rejectionFlowId As Long = mySig.GetRejectionFlowId(mbSerial)
                            Dim rejectCount = mySig.GetRejectionFlowRejectCount(rejectionFlowId)
                            mySig.DoPassStageOutForRejectionFlow(rejectionFlowId, rejectCount)
                            Dim nextIdForRejectionFlow = mySig.GetRejectionFlowId(mbSerial)
                            If nextIdForRejectionFlow = -1 Then
                                Dim newStage = mySig.getStageForWoOpSlNumId(mySig.GetRejectionFlowWorkOrderOpSlNumIdForId(rejectionFlowId))
                                mySig.UpdateWipStageToExitRejectionFlow(mbSerial, newStage)
                            ElseIf nextIdForRejectionFlow <> 0 Then
                                Dim newStage = mySig.GetRejectionFlowStageForId(nextIdForRejectionFlow)
                                mySig.UpdateWipStageForRejectionFlow(mbSerial, newStage)
                            End If
                        Else
                            clsautostageout.updatePassFailInitoNG(mbSerial, "P", remarkUuid)
                        End If
                    Else
                        ShowStageMismatchMessage(wipstage)
                        DgvComponents.Rows.Clear()
                        TxtScan.Clear()
                        Return
                    End If
                End If

                ShowResult("PASSED at " & parsed.StationType.ToUpper(), Color.Green)
                FlashUI(Color.LightGreen)

            Else
                ' FAIL CASE
                If CmbStation.Text = "preeolqc" OrElse CmbStation.Text = "eolqc" Then
                    ' The QR is parked for the Confirm-FAIL step, which needs this log row - keep it.
                    _scanCompleted = True
                    _pendingFailQr = qr
                    _selectedFailureCategories.Clear()
                    ShowFailureCategoryPanel(True)
                    ShowResult("SELECT FAILURE CATEGORIES AND CLICK CONFIRM FAIL", Color.DarkOrange)
                    TxtScan.Clear()
                    Return

                Else
                    Dim clsautostageout As New clsAutoStageOut("Debug", "")
                    clsautostageout.openConnection()
                    Dim mappedQR = GetFullQrMap(qr)

                    If CmbStation.Text = "assembly" Then
                        Dim wipstage = mySig.getWipStageForASerialNb(parsed.ComponentId)
                        If wipstage.Replace(" (Debug)", "").Equals(stationAndStagemap(CmbStation.Text)) Then
                            If CheckAndBlockOnExcessiveFails(parsed.ComponentId, wipstage, clsautostageout) Then
                                DgvComponents.Rows.Clear()
                                TxtScan.Clear()
                                Return
                            End If
                            clsautostageout.updatePassFailInitoNG(parsed.ComponentId, "F", mappedQR("uuid"))
                        Else
                            ShowStageMismatchMessage(wipstage)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                    ElseIf CmbStation.Text = "preeol" Then
                        ' pcba comes from the scanned QR itself at this station; a QR without a main
                        ' board field would otherwise crash on the missing key.
                        If Not mappedQR.ContainsKey("pcba") OrElse String.IsNullOrEmpty(mappedQR("pcba")) Then
                            ShowResult("QR MISSING MAIN BOARD FIELD", Color.DarkRed)
                            FlashUI(Color.MistyRose)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If
                        Dim wipstage = mySig.getWipStageForASerialNb(mappedQR("pcba"))
                        If wipstage.Replace(" (Debug)", "").Equals(stationAndStagemap(CmbStation.Text)) Then
                            If CheckAndBlockOnExcessiveFails(mappedQR("pcba"), wipstage, clsautostageout) Then
                                DgvComponents.Rows.Clear()
                                TxtScan.Clear()
                                Return
                            End If
                            clsautostageout.updatePassFailInitoNG(mappedQR("pcba"), "F", mappedQR("uuid"))
                        Else
                            ShowStageMismatchMessage(wipstage)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                    ElseIf CmbStation.Text = "packaging" Then
                        Dim failDeviceVal As String = If(mappedQR.ContainsKey("device"), mappedQR("device"), "")
                        mappedQR = If(mappedQRForBlockCheck, GetFullQrMap(mySig.GetLatestQrByTokenAndStation(failDeviceVal, "preeol,")))
                        Dim pkgFailMb As String = ResolveMainBoard(mappedQR, failDeviceVal)
                        If String.IsNullOrEmpty(pkgFailMb) Then
                            MissingPreeolBoard(Nothing, failDeviceVal)
                            Return
                        End If
                        ' Remark = this station's own test UUID (the scanned QR). The preeol log's uuid used
                        ' to be kept here, which repeated Pre-EOL's UUID on the packaging stage-out.
                        Dim pkgFailUuid As String = parsed.UUID
                        Dim wipstage = mySig.getWipStageForASerialNb(pkgFailMb)
                        If wipstage.Replace(" (Debug)", "").Equals(stationAndStagemap(CmbStation.Text)) Then
                            If CheckAndBlockOnExcessiveFails(pkgFailMb, wipstage, clsautostageout) Then
                                DgvComponents.Rows.Clear()
                                TxtScan.Clear()
                                Return
                            End If
                            clsautostageout.updatePassFailInitoNG(pkgFailMb, "F", pkgFailUuid)
                        Else
                            ShowStageMismatchMessage(wipstage)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If

                    ElseIf CmbStation.Text = "eol" Then
                        Dim eolFailUuid As String = parsed.UUID
                        mappedQR = If(mappedQRForBlockCheck, GetFullQrMap(mySig.GetLatestQrByTokenAndStation(parsed.ComponentId, "preeol,")))
                        Dim eolFailMb As String = ResolveMainBoard(mappedQR, parsed.ComponentId)
                        If String.IsNullOrEmpty(eolFailMb) Then
                            MissingPreeolBoard(Nothing, parsed.ComponentId)
                            Return
                        End If
                        Dim wipstage = mySig.getWipStageForASerialNb(eolFailMb)
                        If wipstage.Replace(" (Debug)", "").Equals(stationAndStagemap(CmbStation.Text)) Then
                            If CheckAndBlockOnExcessiveFails(eolFailMb, wipstage, clsautostageout) Then
                                DgvComponents.Rows.Clear()
                                TxtScan.Clear()
                                Return
                            End If
                            clsautostageout.updatePassFailInitoNG(eolFailMb, "F", eolFailUuid)
                        Else
                            ShowStageMismatchMessage(wipstage)
                            DgvComponents.Rows.Clear()
                            TxtScan.Clear()
                            Return
                        End If
                    End If

                    ShowResult("FAILED / ERROR at " & parsed.StationType.ToUpper(), Color.Red)
                    FlashUI(Color.MistyRose)
                End If
            End If

            ' Reaching here means the station logic ran to completion (stage-out done, or a log-only
            ' station such as camera / battery) - the inserted log row is kept.
            _scanCompleted = True
            LoadComponents(qr)
            TxtScan.Clear()
            Return
        End If

        ' =========================================
        ' CASE 2: DUT IDENTIFIER ONLY SCANNED
        ' =========================================
        If input.Contains("(") Then
            input = Regex.Match(input, "\(\s*21\s*\)([^()]+)").Groups(1).Value
        End If

        Dim latestQr As String = mySig.GetLatestQrByToken(input)

        If String.IsNullOrEmpty(latestQr) Then
            ShowResult("DUT NOT FOUND IN DATABASE", Color.DarkRed)
            DgvComponents.Rows.Clear()
            TxtScan.Clear()
            Return
        End If

        Dim fetched = ParseQr(latestQr)

        If Not String.Equals(fetched.ComponentId, input, StringComparison.OrdinalIgnoreCase) Then
            ShowResult("SCANNED TEXT IS NOT A DUT ID", Color.OrangeRed)
            DgvComponents.Rows.Clear()
            TxtScan.Clear()
            Return
        End If

        ShowStatusByStation(fetched.Status.ToUpper(), fetched.StationType.ToUpper())
        FlashUI(Color.LightBlue)

        LoadComponents(latestQr)
        TxtScan.Clear()
        TxtScan.BackColor = Color.LightYellow
        Dim t As New Timer With {.Interval = 100}
        AddHandler t.Tick,
            Sub()
                TxtScan.BackColor = Color.White
                t.Stop()
            End Sub
        t.Start()

    End Sub

    Private Sub ShowStageMismatchMessage(wipstage As String)
        ' A retry of an already-logged QR that no longer matches this station means the board really was
        ' processed before - report it as a duplicate rather than a confusing stage mismatch.
        If _wasDuplicateScan Then
            ShowResult("DUPLICATE SCAN - ALREADY PROCESSED", Color.OrangeRed)
            MessageBox.Show("This QR has already been scanned AND processed at this station." & vbCrLf & vbCrLf &
                            "Current DUT Stage: " & wipstage & vbCrLf &
                            "This station: " & stationAndStagemap(CmbStation.Text) & vbCrLf & vbCrLf &
                            "The board has already moved on - no action needed.",
                            "Duplicate Scan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        MessageBox.Show("The DUT does not belong to this stage." & vbCrLf & vbCrLf &
                        "Current DUT Stage: " & wipstage & vbCrLf &
                        "Required Stage: " & stationAndStagemap(CmbStation.Text) & vbCrLf & vbCrLf &
                        "Please move the DUT to the correct station.",
                        "Stage Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub ShowStatusByStation(status As String, station As String)
        Dim s = status.ToUpper()
        Dim st = station.ToLower()

        If st <> "eolqc" AndAlso st <> "preeolqc" Then
            Select Case s
                Case "PASS" : ShowResult("PASSED at " & station.ToUpper(), Color.Green)
                Case "FAIL" : ShowResult("FAILED at " & station.ToUpper(), Color.Red)
                Case "ERROR" : ShowResult("ERROR at " & station.ToUpper(), Color.DarkOrange)
                Case Else : ShowResult("UNKNOWN STATUS", Color.Gray)
            End Select
            Return
        End If

        Select Case s
            Case "PASS" : ShowResult("QC PASS at " & station.ToUpper(), Color.Green)
            Case "FAIL" : ShowResult("QC FAIL at " & station.ToUpper(), Color.Red)
            Case "RETEST" : ShowResult("QC RETEST REQUIRED", Color.Orange)
            Case "REWORK" : ShowResult("QC REWORK REQUIRED", Color.DarkOrange)
            Case "QUARANTINE" : ShowResult("QC QUARANTINED", Color.DarkRed)
            Case Else : ShowResult("UNKNOWN QC STATUS", Color.Gray)
        End Select
    End Sub

    Private Function ParseQr(qr As String) As InitoQrParsed
        Dim p = qr.Split(","c)
        Return New InitoQrParsed With {
            .Version = p(0).Trim(),
            .UUID = p(1).Trim(),
            .StationType = p(2).Trim().ToLower(),
            .CreatedAt = p(3).Trim(),
            .Status = p(4).Trim().ToUpper(),
            .ComponentId = p(5).Trim()
        }
    End Function

    Private Sub LoadComponents(qr As String)
        DgvComponents.Rows.Clear()
        For Each kvp In GetComponentMapFromQr(qr)
            DgvComponents.Rows.Add(kvp.Key, kvp.Value)
        Next
    End Sub

    Public Function GetComponentMapFromQr(qr As String) As Dictionary(Of String, String)
        If String.IsNullOrEmpty(qr) Then Return New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Dim parts = qr.Split(","c)
        Dim keys As String() = {
            "camera", "qc_camera", "main_board", "power_board",
            "strip_illumination_board", "strip_side_board", "pcba",
            "osa", "base_cover", "reserved_1", "eol_device",
            "reserved_2", "battery", "device", "serial_number"
        }
        Dim result As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Dim baseIndex As Integer = 6
        For i As Integer = 0 To keys.Length - 1
            Dim idx = baseIndex + i
            If idx >= parts.Length Then Exit For
            Dim value = parts(idx).Trim()
            If value = "" Then Continue For
            If keys(i).StartsWith("reserved") Then Continue For
            result(keys(i)) = value
        Next
        Return result
    End Function

    Public Function GetFullQrMap(qr As String) As Dictionary(Of String, String)
        ' Guard: the callers pass the result of GetLatestQrByTokenAndStation, which returns Nothing
        ' when no log exists for that component/station. Splitting Nothing threw an unhandled
        ' NullReferenceException and killed the scan; return an empty map so callers can react.
        If String.IsNullOrEmpty(qr) Then Return New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Dim parts = qr.Split(","c)
        Dim fields As String() = {
            "version", "uuid", "station_type", "created_at", "status", "component_id",
            "camera", "qc_camera", "main_board", "power_board",
            "strip_illumination_board", "strip_side_board", "pcba",
            "osa", "base_cover", "reserved_1", "eol_device",
            "reserved_2", "battery", "device", "serial_number"
        }
        Dim result As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        For i As Integer = 0 To fields.Length - 1
            If i >= parts.Length Then Exit For
            result(fields(i)) = parts(i).Trim()
        Next
        Return result
    End Function

    Private Sub ShowResult(text As String, clr As Color)
        LblResult.Text = text
        LblResult.BackColor = clr
        LblResult.ForeColor = Color.White
    End Sub

    ''' <summary>
    ''' Returns the 3-char PCB vendor prefix (CEN / HSX / WON / SUN) of a board serial
    ''' such as CEN2618MB04071. Returns "" for empty / too-short serials.
    ''' </summary>
    Private Function PcbVendorPrefix(serial As String) As String
        If String.IsNullOrEmpty(serial) OrElse serial.Length < 3 Then Return ""
        Return serial.Substring(0, 3)
    End Function

    Private Function IsStationMismatch(qrStation As String) As Boolean
        Return Not CmbStation.Text.Trim().ToLower() = qrStation.Trim().ToLower()
    End Function

    ''' <summary>
    ''' Checks if a subassembly serial number is already married to a DIFFERENT main board.
    ''' If so, blocks the current main board (pcba) and shows a message.
    ''' Returns True if blocked (caller should abort stage-out).
    ''' </summary>
    Private Function CheckAndBlockIfSubassemblyAlreadyLinked(subassySerialNb As String, currentPcba As String, stageLabel As String) As Boolean
        If String.IsNullOrEmpty(subassySerialNb) Then Return False

        ' Guard: if subassembly has never been linked, nothing to check
        If Not mySig.isSubAssySlNbAlreadyExist(subassySerialNb) Then Return False

        Dim existingParent As String = mySig.getParentSerialNumberForSubAssemblySerialNumber(subassySerialNb)

        If Not String.IsNullOrEmpty(existingParent) AndAlso
           Not existingParent.Equals(currentPcba, StringComparison.OrdinalIgnoreCase) Then

            ' Block the current main board
            Dim blockList As New List(Of String) From {currentPcba}
            mySig.AppendBlockedSerialNb(blockList, stationAndStagemap(CmbStation.Text),
                                        "Subassembly " & subassySerialNb & " already linked to " & existingParent & " - blocked at " & stageLabel)
            mySig.InsertBlockedUnblockedSN(blockList, "BLOCK", currentUserName)

            MessageBox.Show("BLOCKED: Subassembly " & subassySerialNb & " is already linked to main board " & existingParent & "." &
                            vbCrLf & vbCrLf &
                            "Current main board " & currentPcba & " has been BLOCKED." &
                            vbCrLf & "Please contact your supervisor.",
                            "Subassembly Conflict - Board Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            ShowResult("BLOCKED - SUBASSEMBLY ALREADY LINKED TO " & existingParent, Color.DarkRed)
            FlashUI(Color.MistyRose)
            Return True
        End If

        Return False
    End Function

    ''' <summary>
    ''' Returns True (abort) if the subassembly serial is non-empty and its WIP stage is not Closed.
    ''' Shows a descriptive error and flashes the UI. Does NOT block the main board.
    ''' </summary>
    Private Function CheckSubassemblyIsClosedWip(subassySerialNb As String, fieldLabel As String) As Boolean
        If String.IsNullOrEmpty(subassySerialNb) Then Return False
        Dim wip As String = mySig.getWipStageForASerialNb(subassySerialNb)
        If String.IsNullOrEmpty(wip) OrElse Not wip.Equals("Closed", StringComparison.OrdinalIgnoreCase) Then
            ShowResult(fieldLabel & " [" & subassySerialNb & "] is NOT closed — WIP: " & If(String.IsNullOrEmpty(wip), "Not found", wip), Color.DarkRed)
            FlashUI(Color.MistyRose)
            Return True
        End If
        Return False
    End Function

    ''' <summary>
    ''' MUST be called BEFORE updatePassFailInitoNG because that method moves the WIP stage
    ''' to rework, after which the stored procedure can no longer locate the operation record.
    ''' Returns True if the board should be blocked (>=3 prior fails means this is the 4th+).
    ''' </summary>
    Private Function CheckAndBlockOnExcessiveFails(mainBoardSn As String, wipStage As String, stageout As clsAutoStageOut) As Boolean
        Dim failCount As Integer = mySig.GetCurrentStageRejectCount(mainBoardSn)
        If failCount >= 1 Then
            Dim reason As String = "Failed " & (failCount + 1) & " time(s) at stage: " & wipStage
            mySig.AppendBlockedSerialNb(New List(Of String) From {mainBoardSn}, wipStage, reason)
            mySig.InsertBlockedUnblockedSN(New List(Of String) From {mainBoardSn}, "BLOCK", currentUserName)

            ShowResult("BLOCKED - " & reason, Color.DarkRed)
            FlashUI(Color.MistyRose)
            MessageBox.Show("MAIN BOARD BLOCKED" & vbCrLf & vbCrLf &
                            "Serial number " & mainBoardSn & " has failed " & (failCount + 1) &
                            " time(s) at this stage." & vbCrLf &
                            "It has been automatically blocked. Please contact Quality.",
                            "Excessive Failures", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return True
        End If
        Return False
    End Function
    ''' <summary>
    ''' Checks if a serial number is currently blocked.
    ''' Returns True if blocked (caller should abort stage-out).
    ''' </summary>
    ''' <summary>
    ''' True when a preeol-derived map has no usable main board ("pcba") - i.e. the device has no
    ''' PRE EOL log yet, or that log carries no main board. Shows an actionable operator message and
    ''' clears the scan. Guards every station that resolves its board through the preeol log; before
    ''' this, a missing preeol log crashed the app with an unhandled NullReferenceException.
    ''' </summary>
    ''' <summary>
    ''' Resolves the main board for a device at the post-preeol stations. Normally it comes from the
    ''' device's PRE EOL log, but that log can be absent (older boards, purged/lost log rows) even
    ''' though Sigma itself still knows the board through the NG -> main board marriage created at
    ''' preeol stage-out. Fall back to that marriage rather than stranding a board whose records are
    ''' otherwise complete. Returns "" when neither source knows the board.
    ''' </summary>
    Private Function ResolveMainBoard(mappedQR As Dictionary(Of String, String), token As String) As String
        _resolveAmbiguity = ""
        If mappedQR IsNot Nothing AndAlso mappedQR.ContainsKey("pcba") AndAlso Not String.IsNullOrEmpty(mappedQR("pcba")) Then
            Return mappedQR("pcba")
        End If
        If String.IsNullOrEmpty(token) Then Return ""
        Try
            ' Prefer the base-cover role (that is what this token is at these stations); fall back to
            ' any role only if that finds nothing.
            Dim parents As List(Of String) = mySig.GetParentSerialsForSubAssembly(token, "BASE -SENSOR TRACKER")
            If parents.Count = 0 Then parents = mySig.GetParentSerialsForSubAssembly(token, "")
            If parents.Count = 1 Then Return parents(0)
            If parents.Count > 1 Then
                ' Married to several boards - staging out a guessed board is worse than stopping.
                _resolveAmbiguity = String.Join(", ", parents.ToArray())
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try
        Return ""
    End Function

    Private Function MissingPreeolBoard(mappedQR As Dictionary(Of String, String), token As String) As Boolean
        If mappedQR IsNot Nothing AndAlso mappedQR.ContainsKey("pcba") AndAlso Not String.IsNullOrEmpty(mappedQR("pcba")) Then Return False

        ' Ambiguous marriage - do not guess which board to stage out.
        If _resolveAmbiguity <> "" Then
            ShowResult("AMBIGUOUS MARRIAGE FOR " & token, Color.DarkRed)
            FlashUI(Color.MistyRose)
            MessageBox.Show(token & " is married to MORE THAN ONE main board:" & vbCrLf & vbCrLf &
                            _resolveAmbiguity & vbCrLf & vbCrLf &
                            "Sigma will not guess which board to stage out. Please get the marriage " &
                            "corrected (Marry Change) before scanning this device again.",
                            "Ambiguous Marriage", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            DgvComponents.Rows.Clear()
            TxtScan.Clear()
            Return True
        End If

        ShowResult("NO PRE-EOL RECORD FOR " & token, Color.DarkRed)
        FlashUI(Color.MistyRose)
        MessageBox.Show("No PRE-EOL log with a main board was found for " & token & "." & vbCrLf & vbCrLf &
                        "The device must complete PRE EOL + QR SCANNING before it can be processed at this station." & vbCrLf &
                        "Please check the device / contact the line engineer.",
                        "Pre-EOL Record Missing", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        DgvComponents.Rows.Clear()
        TxtScan.Clear()
        Return True
    End Function

    Private Function IsSerialNumberBlocked(serialNb As String) As Boolean
        If String.IsNullOrEmpty(serialNb) Then Return False

        Dim blockedData As DataTable = mySig.BlockedSerialNb(serialNb)
        If blockedData IsNot Nothing AndAlso blockedData.Rows.Count > 0 Then
            ShowResult("BLOCKED - " & serialNb & " IS BLOCKED. CONTACT QUALITY TEAM.", Color.DarkRed)
            FlashUI(Color.MistyRose)
            MessageBox.Show("Serial number " & serialNb & " is currently BLOCKED." & vbCrLf & vbCrLf &
                            "This board cannot be processed until it is unblocked by the Quality team." & vbCrLf &
                            "Please contact your supervisor.",
                            "Serial Number Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return True
        End If

        Return False
    End Function
End Class

Public Class InitoQrParsed
    Public Property Version As String
    Public Property UUID As String
    Public Property StationType As String
    Public Property CreatedAt As String
    Public Property Status As String
    Public Property ComponentId As String
End Class