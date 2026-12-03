Imports System.Data
Imports System.Globalization
Imports System.Linq
Imports System.Text.RegularExpressions

''' <summary>
''' Serial Number Failure Analysis - scan one serial number and see the failure picture around it:
'''   Section 1 - the SCANNED SERIAL's own failures at the inspection stages (AOI SMT / PTH, AXI /
'''               X-Ray, PRI, PLI, Wave / Selective Inspection, Hand Loading 1, FVI) and the test
'''               stages (FPT, ICT, Functional Test, HiPot, Online Programming), with defect code,
'''               stage, location and the debug action taken - from normal stage-outs and from the
'''               rejection flow (re-inspection / retest after a fail), shown in "Recorded In".
'''   Section 2 - the same PRODUCT's 3 most recent OTHER work orders: failures found at FQA (FINAL
'''               VISUAL INSPECTION stage-outs + FQA lots) and Dock Audit (DOCK AUDIT stage-outs +
'''               Dock Audit lots), summarised ONE ROW PER DEFECT CODE with all its locations
'''               combined ("C18, C19") - no serial numbers or work order numbers in the rows.
''' Each section shows its counts above its grid.
'''
''' A re-test after rework flips the same booking back to 'P', so a failure is RejectCount > 0,
''' PassFail = 'F' or a logged defect - a fail booked without a defect shows as "(not recorded)".
'''
''' Read-only. Code-only form (no designer); opened from FrmSigmaEmsMain (Operation > Serial Number
''' Failure Analysis) and FrmReports (Failure Analysis > Serial Number).
''' Data: SigmaDataHandler.GetWoFailureAnalysisForSerial (stage lists live there).
''' </summary>
Public Class FrmSerialNbFailureAnalysis
    Inherits Form

    Private Const FormTitle As String = "Serial Number Failure Analysis"
    Private Const SerialSectionText As String = "Scanned serial: failures at inspection and test stages"
    ' Shown as the tooltip on Section 1's counts line - the title has no room for the full list.
    ' Keep in step with FailureSection1Stages in SigmaDataHandler.
    Private Const SerialSectionStages As String =
        "Stages included:" & vbCrLf &
        "  Inspection - AOI TOP / BOTTOM, AOI PTH-TOP / PTH-BOTTOM, AXI (SMT / PTH), X-RAY (SMT / PTH)," & vbCrLf &
        "               SOLDER PASTE INSPECTION (SPI), PRI TOP / BOT, POST LOAD INSPECTION (all)," & vbCrLf &
        "               WAVE INSPECTION, WAVE SOLDERING, SELECTIVE INSPECTION, RE INSPECTION," & vbCrLf &
        "               HAND LOADING 1, FINAL VISUAL INSPECTION, DOCK AUDIT" & vbCrLf &
        "  Test - FPT (TOP / BOTTOM) / Flying Probe, ICT, Functional Test / FCT, HiPot, Online Programming, Cold Test"
    Private Const GridDateFormat As String = "dd-MMM-yyyy HH:mm"
    Private Const InitialStatus As String = "Scan or type a serial number and press Enter."
    Private Const Section2Title As String = "Section 2 - Last 3 work orders of the product: FQA and Dock Audit failures"
    Private Const HoverHint As String = "  (Hover here for counts per work order.)"

    ' Visible columns, in display order.
    Private Shared ReadOnly Section1Columns As String() = {
        "Stage", "DefectCode", "Location", "FailDate", "DebugAction", "DebugDescription",
        "RepairAction", "ReworkDoneBy", "ReworkDoneDate", "Source"}
    Private Shared ReadOnly Section2Columns As String() = {"DefectCode", "Locations", "WorkOrders", "Occurrences", "BoardsAffected", "FoundAt"}

    Private Shared ReadOnly ColumnHeaders As New Dictionary(Of String, String) From {
        {"Stage", "Stage"}, {"DefectCode", "Defect Code"}, {"Location", "Location"},
        {"FailDate", "Fail Date"}, {"DebugAction", "Debug Action"}, {"DebugDescription", "Debug Description"},
        {"Source", "Recorded In"},
        {"RepairAction", "Repair Action"},
        {"ReworkDoneBy", "Rework Done By"}, {"ReworkDoneDate", "Rework Done Date"},
        {"Locations", "Locations"}, {"WorkOrders", "Work Orders"}, {"Occurrences", "Occurrences"},
        {"BoardsAffected", "Boards Affected"}, {"FoundAt", "Found At"}
    }

    Private ReadOnly mySig As New SigmaDataHandler

    Private Const InputRowHeight As Integer = 40

    Private btnValidate As Button
    Private lblValidateStatus As Label
    ' The serial whose results are on screen (as stored in WorkOrderSerialNos) - what Validate saves,
    ' even if the Serial Number box has been edited since.
    Private loadedSerial As String = ""

    Private pnlHeader As Panel
    Private flpInfo As FlowLayoutPanel
    Private txtSerialNumber As TextBox
    Private btnShow As Button
    Private lblInfoProduct As Label
    Private lblInfoWorkOrder As Label
    Private lblInfoWoDate As Label
    Private lblInfoProject As Label
    Private lblInfoStage As Label
    Private lblStatus As Label

    Private grpSerial As GroupBox
    Private lblSerialStats As Label
    Private dgvSerial As DataGridView
    Private grpPreviousWos As GroupBox
    Private lblPreviousWoStats As Label
    Private dgvPreviousWos As DataGridView

    Private ReadOnly statsToolTip As New ToolTip With {.AutoPopDelay = 20000}


    Public Sub New()
        InitUI()
    End Sub

    ' FrmFailureAnalysisBySerialNb overrides these to show the serial section on its own.
    ' Both are read from the constructor (InitUI), so an override must return a constant.
    Protected Overridable ReadOnly Property ShowPreviousWorkOrders As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overridable ReadOnly Property Caption As String
        Get
            Return FormTitle
        End Get
    End Property

    ' Validate button below the serial section - saves the serial to FailureAnalysisApproval.
    Protected Overridable ReadOnly Property ShowValidate As Boolean
        Get
            Return False
        End Get
    End Property

    Private ReadOnly Property SerialSectionTitle As String
        Get
            Return If(ShowPreviousWorkOrders, "Section 1 - ", "") & SerialSectionText
        End Get
    End Property

    Private Sub InitUI()
        Me.Text = Caption
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Size(760, If(ShowPreviousWorkOrders, 520, 360))
        ' Never open bigger than the screen it appears on (e.g. a 1366x768 shop-floor laptop).
        Dim area As Rectangle = Screen.FromPoint(Cursor.Position).WorkingArea
        Me.Size = New Size(Math.Min(1000, area.Width), Math.Min(If(ShowPreviousWorkOrders, 660, 480), area.Height))
        AddHandler Me.Shown, Sub()
                                 FitHeader()
                                 txtSerialNumber.Focus()
                             End Sub
        AddHandler Me.Resize, Sub() FitHeader()
        AddHandler Me.FormClosing, Sub() mySig.CloseConnection()

        Dim body As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = If(ShowPreviousWorkOrders, 2, 1), .Padding = New Padding(6, 0, 6, 6)}
        body.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        For i As Integer = 1 To body.RowCount
            body.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F / body.RowCount))
        Next

        grpSerial = BuildSection(SerialSectionTitle, lblSerialStats, dgvSerial)
        statsToolTip.SetToolTip(lblSerialStats, SerialSectionStages)
        statsToolTip.SetToolTip(grpSerial, SerialSectionStages)
        grpPreviousWos = BuildSection(Section2Title, lblPreviousWoStats, dgvPreviousWos)
        ' Few columns, and a defect code's location list can be long - fill the width and wrap.
        dgvPreviousWos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPreviousWos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvPreviousWos.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        body.Controls.Add(grpSerial, 0, 0)
        ' Section 2 is still built when hidden so the rest of the form never has to null-check it.
        If ShowPreviousWorkOrders Then body.Controls.Add(grpPreviousWos, 0, 1)

        ' Docked controls lay out last-added first, so the Fill control goes in first.
        Me.Controls.Add(body)
        If ShowValidate Then Me.Controls.Add(BuildValidateBar())
        Me.Controls.Add(BuildStatusBar())
        Me.Controls.Add(BuildSerialHeader())
    End Sub

    Private Function BuildSerialHeader() As Control
        pnlHeader = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 84,
            .Padding = New Padding(10, 6, 10, 2),
            .BackColor = Color.FromArgb(240, 244, 250)
        }

        Dim inputRow As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = InputRowHeight, .WrapContents = False}
        Dim lblSerial As New Label With {.Text = "Serial Number:", .AutoSize = True, .Margin = New Padding(0, 9, 6, 0)}
        lblSerial.Font = New Font(lblSerial.Font.FontFamily, 10, FontStyle.Bold)
        txtSerialNumber = New TextBox With {.Width = 360, .Margin = New Padding(0, 4, 6, 0)}
        txtSerialNumber.Font = New Font(txtSerialNumber.Font.FontFamily, 11)
        AddHandler txtSerialNumber.KeyDown, AddressOf txtSerialNumber_KeyDown
        btnShow = New Button With {.Text = "Show", .Width = 80, .Height = 30, .Margin = New Padding(0, 3, 0, 0)}
        AddHandler btnShow.Click, Sub() LookupSerial()
        inputRow.Controls.AddRange(New Control() {lblSerial, txtSerialNumber, btnShow})

        flpInfo = New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = True}
        lblInfoProduct = AddInfoField(flpInfo, "Product")
        lblInfoWorkOrder = AddInfoField(flpInfo, "Work Order")
        lblInfoWoDate = AddInfoField(flpInfo, "WO Date")
        lblInfoProject = AddInfoField(flpInfo, "Project")
        lblInfoStage = AddInfoField(flpInfo, "Current Stage")

        pnlHeader.Controls.Add(flpInfo)
        pnlHeader.Controls.Add(inputRow)
        Return pnlHeader
    End Function

    ' On a narrow form the info row wraps onto a second line - grow the header with it
    ' instead of clipping that line. Runs on resize and whenever the values change.
    Private Sub FitHeader()
        If pnlHeader Is Nothing OrElse flpInfo Is Nothing OrElse flpInfo.Width <= 0 Then Return
        Dim infoHeight As Integer = flpInfo.GetPreferredSize(New Size(flpInfo.Width, 0)).Height
        pnlHeader.Height = pnlHeader.Padding.Vertical + InputRowHeight + Math.Max(infoHeight, 26)
    End Sub

    Private Shared Function AddInfoField(row As FlowLayoutPanel, caption As String) As Label
        Dim captionLabel As New Label With {.Text = caption & ":", .AutoSize = True, .ForeColor = Color.DimGray, .Margin = New Padding(0, 7, 4, 0)}
        Dim valueLabel As New Label With {.Text = "-", .AutoSize = True, .Margin = New Padding(0, 4, 24, 0), .Padding = New Padding(3)}
        valueLabel.Font = New Font(valueLabel.Font, FontStyle.Bold)
        row.Controls.Add(captionLabel)
        row.Controls.Add(valueLabel)
        Return valueLabel
    End Function

    Private Function BuildValidateBar() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Bottom, .Height = 46, .Padding = New Padding(12, 6, 12, 8)}
        btnValidate = New Button With {.Text = "Validate", .Dock = DockStyle.Left, .Width = 130, .Enabled = False, .BackColor = Color.LightYellow}
        btnValidate.Font = New Font(btnValidate.Font, FontStyle.Bold)
        AddHandler btnValidate.Click, AddressOf btnValidate_Click
        lblValidateStatus = New Label With {.Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .Padding = New Padding(12, 0, 0, 0), .AutoEllipsis = True}
        bar.Controls.Add(lblValidateStatus)
        bar.Controls.Add(btnValidate)
        Return bar
    End Function

    Private Function BuildStatusBar() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Top, .Height = 30, .Padding = New Padding(10, 4, 10, 0)}
        lblStatus = New Label With {
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoEllipsis = True,
            .Text = InitialStatus
        }
        bar.Controls.Add(lblStatus)
        Return bar
    End Function

    Private Shared Function BuildSection(title As String, ByRef statsLabel As Label, ByRef grid As DataGridView) As GroupBox
        Dim group As New GroupBox With {.Text = title, .Dock = DockStyle.Fill, .Padding = New Padding(6)}
        group.Font = New Font(group.Font, FontStyle.Bold)

        statsLabel = New Label With {.Dock = DockStyle.Top, .Height = 36, .ForeColor = Color.FromArgb(40, 40, 40), .Text = "-"}
        statsLabel.Font = New Font(group.Font, FontStyle.Regular)

        grid = New DataGridView With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = True,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            .BackgroundColor = SystemColors.Window
        }
        grid.Font = New Font(group.Font, FontStyle.Regular)

        group.Controls.Add(grid)
        group.Controls.Add(statsLabel)
        Return group
    End Function

#Region "Lookup"

    Private Sub txtSerialNumber_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True
        LookupSerial()
    End Sub

    Private Sub LookupSerial()
        Dim serial As String = txtSerialNumber.Text.Trim()
        If serial = "" Then
            txtSerialNumber.Focus()
            Return
        End If

        btnShow.Enabled = False
        Cursor = Cursors.WaitCursor
        lblStatus.Text = "Loading failure details for " & serial & "..."
        Application.DoEvents()

        Try
            ShowResults(serial, mySig.GetWoFailureAnalysisForSerial(serial, ShowPreviousWorkOrders))
        Catch ex As Exception
            lblStatus.Text = "Could not load the failure details - see message."
            MessageBox.Show("Could not load the failure details:" & vbCrLf & ex.Message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
            btnShow.Enabled = True
        End Try

        ' Keep the serial visible but selected, so the next scan simply replaces it.
        txtSerialNumber.Text = serial
        txtSerialNumber.SelectAll()
        txtSerialNumber.Focus()
    End Sub

    Private Sub ShowResults(serial As String, ds As DataSet)
        Dim context As DataTable = ds.Tables("Context")
        If context Is Nothing OrElse context.Rows.Count = 0 Then
            ClearResults()
            lblStatus.Text = serial & " was not found."
            Return
        End If

        Dim ctx As DataRow = context.Rows(0)
        loadedSerial = CellText(ctx, "SerialNumber")
        Dim workOrder As String = CellText(ctx, "WorkOrderNumber")
        Dim productCode As String = CellText(ctx, "ProductCode")
        lblInfoProduct.Text = OrDash(productCode)
        lblInfoWorkOrder.Text = OrDash(workOrder)
        lblInfoWoDate.Text = FormatDate(ctx("WorkOrderDate"), "dd-MMM-yyyy")
        lblInfoProject.Text = OrDash(CellText(ctx, "Project"))
        lblInfoStage.Text = OrDash(CellText(ctx, "WipStage"))

        Dim failures As DataTable = ds.Tables("Failures")
        Dim inspected As DataTable = ds.Tables("Inspected")
        Dim previousWos As DataTable = ds.Tables("PreviousWorkOrders")

        dgvSerial.DataSource = New DataView(failures) With {.RowFilter = "Section = 1"}
        ShowColumns(dgvSerial, Section1Columns)
        grpSerial.Text = SerialSectionTitle.Replace("Scanned serial", "Serial " & serial)
        lblSerialStats.Text = DescribeSerialFailures(inspected, failures)

        If ShowPreviousWorkOrders Then
            dgvPreviousWos.DataSource = BuildDefectCodeSummary(RowsOf(failures, "2"))
            ShowColumns(dgvPreviousWos, Section2Columns)
            dgvPreviousWos.Columns("DefectCode").FillWeight = 18
            dgvPreviousWos.Columns("Locations").FillWeight = 38
            dgvPreviousWos.Columns("WorkOrders").FillWeight = 20
            dgvPreviousWos.Columns("Occurrences").FillWeight = 8
            dgvPreviousWos.Columns("BoardsAffected").FillWeight = 8
            dgvPreviousWos.Columns("FoundAt").FillWeight = 10
            grpPreviousWos.Text = Section2Title.Replace("of the product", "of " & productCode & " (excluding " & workOrder & ")")
            lblPreviousWoStats.Text = DescribePreviousWos(previousWos, inspected, failures, productCode)
            statsToolTip.SetToolTip(lblPreviousWoStats, ListPreviousWos(previousWos, inspected, failures))
        End If

        lblStatus.Text = serial & "  -  work order " & workOrder & ", product " & productCode & "."
        If ShowValidate Then RefreshValidateStatus()
        FitHeader()
    End Sub

    Private Sub ClearResults()
        loadedSerial = ""
        If ShowValidate Then SetValidateStatus("", Color.Black, False)
        dgvSerial.DataSource = Nothing
        dgvPreviousWos.DataSource = Nothing
        statsToolTip.SetToolTip(lblPreviousWoStats, "")
        For Each value As Label In New Label() {lblInfoProduct, lblInfoWorkOrder, lblInfoWoDate, lblInfoProject, lblInfoStage}
            value.Text = "-"
        Next
        grpSerial.Text = SerialSectionTitle
        grpPreviousWos.Text = Section2Title
        lblSerialStats.Text = "-"
        lblPreviousWoStats.Text = "-"
        FitHeader()
    End Sub

    ' One booking per stage (a re-test updates the same row), so stage-outs = stages done.
    Private Function DescribeSerialFailures(inspected As DataTable, failures As DataTable) As String
        Dim stageOuts As Integer = RowsOf(inspected, "1").Count
        If stageOuts = 0 Then Return "This serial has not been staged out at these stages yet."

        Dim failRows As List(Of DataRow) = RowsOf(failures, "1")
        If failRows.Count = 0 Then Return stageOuts & " stage-out(s) at these stages - no failures."

        Dim defectRecords As Integer = failRows.Where(Function(r) CellText(r, "DefectCode") <> "(not recorded)").Count()
        Dim byStage As List(Of String) = failRows.
            GroupBy(Function(r) CellText(r, "Stage"), StringComparer.OrdinalIgnoreCase).
            Select(Function(g) g.Key & " (" & g.Count() & ")").
            ToList()
        Return stageOuts & " stage-out(s) at these stages; failed at " & byStage.Count & " stage(s): " &
               String.Join(",  ", byStage) & ".   " & defectRecords & " defect record(s)."
    End Function

    Private Function DescribePreviousWos(previousWos As DataTable, inspected As DataTable, failures As DataTable, productCode As String) As String
        If previousWos Is Nothing OrElse previousWos.Rows.Count = 0 Then
            Return "No other work orders found for product " & productCode & "."
        End If

        ' Totals across the work orders; the per-work-order counts are in the tooltip.
        Dim inspectedRows As List(Of DataRow) = RowsOf(inspected, "2")
        Dim failRows As List(Of DataRow) = RowsOf(failures, "2")
        Dim woNumbers As IEnumerable(Of String) = previousWos.Rows.Cast(Of DataRow)().Select(Function(wo) CellText(wo, "WorkOrderNumber"))
        Dim woText As String = "Work orders " & String.Join(", ", woNumbers)
        Dim inspectedCount As Integer = DistinctSerials(inspectedRows)
        If inspectedCount = 0 Then Return woText & " - none has been through FQA / Dock Audit yet."

        Dim failedCount As Integer = DistinctSerials(failRows)
        Dim defectRecords As Integer = failRows.Where(Function(r) CellText(r, "DefectCode") <> "(not recorded)").Count()
        Dim notReached As Integer = previousWos.Rows.Cast(Of DataRow)().
            Count(Function(wo) Not inspectedRows.Any(Function(r) CellText(r, "WorkOrderID") = CellText(wo, "WorkOrderID")))
        Dim text As String = woText & ": " & inspectedCount & " board(s) inspected at FQA / Dock Audit, " & failedCount & " failed (" &
                             (CDbl(failedCount) / inspectedCount).ToString("0.0%", CultureInfo.InvariantCulture) & "), " &
                             defectRecords & " defect record(s)."
        If notReached > 0 Then text &= "  " & notReached & " of them not yet through FQA / Dock Audit."
        Return text & HoverHint
    End Function

    Private Function ListPreviousWos(previousWos As DataTable, inspected As DataTable, failures As DataTable) As String
        If previousWos Is Nothing OrElse previousWos.Rows.Count = 0 Then Return ""
        Dim inspectedRows As List(Of DataRow) = RowsOf(inspected, "2")
        Dim failRows As List(Of DataRow) = RowsOf(failures, "2")
        Dim lines As New List(Of String)
        For Each wo As DataRow In previousWos.Rows
            Dim woId As String = CellText(wo, "WorkOrderID")
            Dim woNumber As String = CellText(wo, "WorkOrderNumber")
            Dim inspectedCount As Integer = DistinctSerials(inspectedRows.Where(Function(r) CellText(r, "WorkOrderID") = woId))
            Dim failedCount As Integer = DistinctSerials(failRows.Where(Function(r) CellText(r, "WorkOrderNumber") = woNumber))
            Dim line As String = woNumber & " (" & FormatDate(wo("WorkOrderDate"), "dd-MMM-yyyy") & "): "
            lines.Add(line & If(inspectedCount = 0, "not yet through FQA / Dock Audit", inspectedCount & " inspected, " & failedCount & " failed"))
        Next
        Return String.Join(vbCrLf, lines)
    End Function

    ' Section 2 is one row per defect code: every location it was found at, combined and in board
    ' order ("C2, C10, C18"), the work orders it turned up in (newest first), and how often and on
    ' how many boards - no serial numbers.
    Private Shared Function BuildDefectCodeSummary(rows As List(Of DataRow)) As DataTable
        Dim dt As New DataTable("DefectCodeSummary")
        dt.Columns.Add("DefectCode", GetType(String))
        dt.Columns.Add("Locations", GetType(String))
        dt.Columns.Add("WorkOrders", GetType(String))
        dt.Columns.Add("Occurrences", GetType(Integer))
        dt.Columns.Add("BoardsAffected", GetType(Integer))
        dt.Columns.Add("FoundAt", GetType(String))

        Dim groups = rows.
            GroupBy(Function(r) If(CellText(r, "DefectCode") = "", "(blank)", CellText(r, "DefectCode")), StringComparer.OrdinalIgnoreCase).
            OrderByDescending(Function(g) g.Count()).
            ThenBy(Function(g) g.Key, StringComparer.OrdinalIgnoreCase)
        For Each g In groups
            Dim locations As List(Of String) = g.SelectMany(Function(r) SplitLocations(CellText(r, "Location"))).
                Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            locations.Sort(AddressOf CompareLocations)
            Dim foundAt As IEnumerable(Of String) = g.
                Select(Function(r) If(CellText(r, "Source").StartsWith("Dock", StringComparison.OrdinalIgnoreCase), "Dock Audit", "FQA")).
                Distinct().OrderBy(Function(s) s)
            Dim workOrders As IEnumerable(Of String) = g.
                GroupBy(Function(r) CellText(r, "WorkOrderNumber"), StringComparer.OrdinalIgnoreCase).
                OrderByDescending(Function(w) w.Max(Function(r) If(TypeOf r("WorkOrderDate") Is Date, CDate(r("WorkOrderDate")), Date.MinValue))).
                Select(Function(w) w.Key)
            dt.Rows.Add(g.Key, If(locations.Count = 0, "-", String.Join(", ", locations)), String.Join(", ", workOrders),
                        g.Count(), DistinctSerials(g), String.Join(", ", foundAt))
        Next
        Return dt
    End Function

    ' A location cell can itself hold several ("C18,C19" / "C18 C19").
    Private Shared Function SplitLocations(text As String) As IEnumerable(Of String)
        Return Regex.Split(text, "[,;/\s]+").
            Select(Function(s) s.Trim().ToUpperInvariant()).
            Where(Function(s) s.Any(AddressOf Char.IsLetterOrDigit))
    End Function

    Private Shared ReadOnly LocationPattern As New Regex("^([A-Za-z]*)(\d+)")

    ' C2 before C10: compare the letter prefix, then the number, then the whole text.
    Private Shared Function CompareLocations(a As String, b As String) As Integer
        Dim ma As Match = LocationPattern.Match(a)
        Dim mb As Match = LocationPattern.Match(b)
        If ma.Success AndAlso mb.Success Then
            Dim result As Integer = String.Compare(ma.Groups(1).Value, mb.Groups(1).Value, StringComparison.OrdinalIgnoreCase)
            If result <> 0 Then Return result
            Dim na As Long
            Dim nb As Long
            Long.TryParse(ma.Groups(2).Value, na)
            Long.TryParse(mb.Groups(2).Value, nb)
            result = na.CompareTo(nb)
            If result <> 0 Then Return result
        End If
        Return String.Compare(a, b, StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Sub ShowColumns(grid As DataGridView, columns As String())
        For Each col As DataGridViewColumn In grid.Columns
            col.Visible = columns.Contains(col.DataPropertyName)
            col.HeaderText = HeaderFor(col.DataPropertyName)
            If col.ValueType Is GetType(Date) Then col.DefaultCellStyle.Format = If(col.DataPropertyName = "WorkOrderDate", "dd-MMM-yyyy", GridDateFormat)
        Next
        For i As Integer = 0 To columns.Length - 1
            If grid.Columns.Contains(columns(i)) Then grid.Columns(columns(i)).DisplayIndex = i
        Next
    End Sub

#End Region

#Region "Validate (FailureAnalysisApproval)"

    ' Saves the on-screen serial + logged-in user's ID; the date is the server's (column default).
    ' A serial can be validated once - a second attempt says so and saves nothing.
    Private Sub btnValidate_Click(sender As Object, e As EventArgs)
        If loadedSerial = "" Then Return
        If String.IsNullOrWhiteSpace(currentUserName) Then
            MessageBox.Show("No logged-in user - log in to Sigma again before validating.", Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        btnValidate.Enabled = False
        Try
            Dim existing As DataRow = mySig.GetFailureAnalysisApproval(loadedSerial)
            If existing Is Nothing AndAlso mySig.InsertFailureAnalysisApproval(loadedSerial, currentUserName) Then
                RefreshValidateStatus()
                MessageBox.Show("Serial number " & loadedSerial & " validated.", Caption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Already validated - either before this click or by someone else a moment ago.
            If existing Is Nothing Then existing = mySig.GetFailureAnalysisApproval(loadedSerial)
            MessageBox.Show("This serial number is already validated." & If(existing Is Nothing, "", vbCrLf & vbCrLf & DescribeApproval(existing)),
                            Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            RefreshValidateStatus()
        Catch ex As Exception
            MessageBox.Show("Could not save the validation:" & vbCrLf & ex.Message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error)
            btnValidate.Enabled = True
        End Try
    End Sub

    ' Shown as soon as a serial is looked up, so an already-validated serial is visible before anyone clicks.
    Private Sub RefreshValidateStatus()
        Try
            Dim approval As DataRow = mySig.GetFailureAnalysisApproval(loadedSerial)
            If approval Is Nothing Then
                SetValidateStatus(loadedSerial & " - not validated yet.", Color.DimGray, True)
            Else
                SetValidateStatus(loadedSerial & " - " & DescribeApproval(approval), Color.DarkGreen, False)
            End If
        Catch ex As Exception
            ' e.g. sql/FailureAnalysisApproval.sql not run yet. Leave the button usable - clicking it reports the real error.
            SetValidateStatus("Validation status unavailable: " & ex.Message, Color.Firebrick, True)
        End Try
    End Sub

    Private Sub SetValidateStatus(text As String, textColor As Color, canValidate As Boolean)
        lblValidateStatus.Text = text
        lblValidateStatus.ForeColor = textColor
        btnValidate.Enabled = canValidate
    End Sub

    Private Shared Function DescribeApproval(approval As DataRow) As String
        Return "Validated by " & OrDash(CellText(approval, "EmployeeID")) & " on " & FormatDate(approval("ValidatedDate"), GridDateFormat) & "."
    End Function

#End Region

#Region "Helpers"

    Private Shared Function RowsOf(table As DataTable, section As String) As List(Of DataRow)
        If table Is Nothing Then Return New List(Of DataRow)
        Return table.Rows.Cast(Of DataRow)().Where(Function(r) CellText(r, "Section") = section).ToList()
    End Function

    Private Shared Function DistinctSerials(rows As IEnumerable(Of DataRow)) As Integer
        Return rows.Select(Function(r) CellText(r, "SerialNumber")).Distinct(StringComparer.OrdinalIgnoreCase).Count()
    End Function

    Private Shared Function HeaderFor(columnName As String) As String
        Dim header As String = Nothing
        If ColumnHeaders.TryGetValue(columnName, header) Then Return header
        Return columnName
    End Function

    Private Shared Function CellText(row As DataRow, column As String) As String
        If row Is Nothing OrElse Not row.Table.Columns.Contains(column) OrElse IsDBNull(row(column)) Then Return ""
        Return Convert.ToString(row(column)).Trim()
    End Function

    Private Shared Function OrDash(text As String) As String
        Return If(text = "", "-", text)
    End Function

    Private Shared Function FormatDate(value As Object, format As String) As String
        If value Is Nothing OrElse IsDBNull(value) OrElse Not TypeOf value Is Date Then Return "-"
        Return CDate(value).ToString(format, CultureInfo.InvariantCulture)
    End Function

#End Region

End Class
