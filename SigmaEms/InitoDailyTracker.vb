Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq

Public Class InitoDailyTracker
    Inherits Form

    '========================
    ' FIELDS
    '========================
    Private ReadOnly SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
    Private ReadOnly _dataHandler As New SigmaDataHandler

    Private ReadOnly OnlineStages As String() = {
        "PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN",
        "PRE EOL+QR SCANNING",
        "EOL + QR SCANNING",
        "MANUAL QC 1",
        "MANUAL QC 2",
        "BATTERY CAP LASER ETCH",
        "BATTERY PLACE & FIRM WARE FLASHING"
    }

    Private Const CameraQcStage As String = "Camera QC"

    Private _stageRows As New List(Of StageRowData)
    Private _reportDate As Date = Today

    ' Monthly required quantity fetched via SigmaDataHandler -> Tbl_ProgramSpecifics
    Private _monthlyQty As Integer = 0

    ' Snapshot of all production metrics used for queue calculations
    ' Key = metric name, Value = cumulative count from month-start to end of report day
    Private _stageMetrics As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

    '========================
    ' CONTROLS
    '========================
    Private WithEvents DtpReportDate As New DateTimePicker
    Private WithEvents BtnRefresh As New Button
    Private WithEvents BtnSave As New Button
    Private WithEvents DgvStages As New DataGridView
    Private LblStatus As New Label

    '========================
    ' DAY BOUNDARIES
    ' A production day runs from 06:00 of the report date to 06:00 of the next day
    ' (covering Shift 1, Shift 2, and Shift 3 combined).
    '========================
    Private Shared Function GetDayStart(reportDate As Date) As Date
        Return reportDate.Date.AddHours(6)   ' 06:00 AM on report date
    End Function

    Private Shared Function GetDayEnd(reportDate As Date) As Date
        Return reportDate.Date.AddDays(1).AddHours(6)  ' 06:00 AM next day
    End Function

    Private Shared Function IsDayCompleted(reportDate As Date) As Boolean
        Return Now >= GetDayEnd(reportDate)
    End Function

    '========================
    ' INIT
    '========================
    Public Sub New()
        Me.Text = "Inito Daily Output Tracker"
        Me.Size = New Size(1100, 620)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Size(900, 500)
        InitUI()
    End Sub

    Private Sub InitUI()
        Dim lblDate As New Label With {
            .Text = "Report Date:",
            .Location = New Point(15, 18),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10)
        }

        DtpReportDate.Location = New Point(110, 14)
        DtpReportDate.Width = 130
        DtpReportDate.Format = DateTimePickerFormat.Short
        DtpReportDate.Value = _reportDate

        BtnRefresh.Text = "Load Data"
        BtnRefresh.Location = New Point(700, 12)
        BtnRefresh.Size = New Size(100, 28)
        BtnRefresh.Font = New Font("Segoe UI", 9)
        BtnRefresh.BackColor = Color.SteelBlue
        BtnRefresh.ForeColor = Color.White
        BtnRefresh.FlatStyle = FlatStyle.Flat

        BtnSave.Text = "Save Report"
        BtnSave.Location = New Point(815, 12)
        BtnSave.Size = New Size(110, 28)
        BtnSave.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        BtnSave.BackColor = Color.DarkGreen
        BtnSave.ForeColor = Color.White
        BtnSave.FlatStyle = FlatStyle.Flat

        LblStatus.Location = New Point(15, 48)
        LblStatus.Size = New Size(1060, 22)
        LblStatus.Font = New Font("Segoe UI", 9, FontStyle.Italic)
        LblStatus.ForeColor = Color.DimGray

        DgvStages.Location = New Point(15, 76)
        DgvStages.Size = New Size(1060, 480)
        DgvStages.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        DgvStages.RowHeadersWidth = 30
        DgvStages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvStages.AllowUserToAddRows = False
        DgvStages.AllowUserToDeleteRows = False
        DgvStages.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStage", .HeaderText = "Stage", .ReadOnly = True, .FillWeight = 25})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colType", .HeaderText = "Type", .ReadOnly = True, .FillWeight = 8})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colWaiting", .HeaderText = "Waiting in Queue", .FillWeight = 10})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colTarget", .HeaderText = "Target", .FillWeight = 10})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colTotal", .HeaderText = "Total Qty", .ReadOnly = True, .FillWeight = 10})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPassed", .HeaderText = "Passed Qty", .ReadOnly = True, .FillWeight = 10})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colFailed", .HeaderText = "Failed Qty", .ReadOnly = True, .FillWeight = 10})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colFPY", .HeaderText = "FPY %", .ReadOnly = True, .FillWeight = 10})
        DgvStages.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status", .ReadOnly = True, .FillWeight = 7})

        Me.Controls.AddRange(New Control() {
            lblDate, DtpReportDate,
            BtnRefresh, BtnSave,
            LblStatus,
            DgvStages
        })
    End Sub

    '========================
    ' FORM EVENTS
    '========================
    Private Sub InitoDailyTracker_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            SigmaEmsConn.Open()
            _dataHandler.OpenConnection()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Error opening connection: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InitoDailyTracker_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Close()
        _dataHandler.CloseConnection()
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles BtnRefresh.Click
        _reportDate = DtpReportDate.Value.Date
        LoadData()
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        SaveReport()
    End Sub

    Private Sub DgvStages_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DgvStages.CellEndEdit
        Dim row = DgvStages.Rows(e.RowIndex)
        Dim rowType As String = ""
        If row.Cells("colType").Value IsNot Nothing Then rowType = row.Cells("colType").Value.ToString()
        If rowType = "Offline" Then
            RecalculateOfflineRow(row)
            RecalculateOfflineQueueForRow(row)
        End If
    End Sub

    '========================
    ' CORE LOGIC
    '========================
    Private Sub LoadData()
        ' A day is only complete once all 3 shifts have ended (06:00 next day)
        If Not IsDayCompleted(_reportDate) Then
            LblStatus.Text = "Day " & _reportDate.ToString("dd-MMM-yyyy") & " has not yet completed (ends 06:00 AM next day). Data entry is locked."
            LblStatus.ForeColor = Color.DarkOrange
            DgvStages.Rows.Clear()
            BtnSave.Enabled = False
            Return
        End If

        LblStatus.Text = "Loading daily data for " & _reportDate.ToString("dd-MMM-yyyy") & "..."
        LblStatus.ForeColor = Color.DimGray
        DgvStages.Rows.Clear()
        _stageRows.Clear()

        ' Full day window: 06:00 report date → 06:00 next day (all 3 shifts)
        Dim dayStart As Date = GetDayStart(_reportDate)
        Dim dayEnd As Date = GetDayEnd(_reportDate)

        ' Fetch monthly required production quantity via SigmaDataHandler -> Tbl_ProgramSpecifics
        _monthlyQty = _dataHandler.GetInitoMonthlyRequiredQty(_reportDate)

        If _monthlyQty = 0 Then
            LblStatus.Text = "Warning: Monthly required qty not configured in Tbl_ProgramSpecifics for " & _reportDate.ToString("MM-yyyy") & ". Queue calculations will show 0."
            LblStatus.ForeColor = Color.DarkOrange
        End If

        ' Fetch per-day targets for all stages from Tbl_ProgramSpecifics once
        Dim stageTargets As Dictionary(Of String, Integer) = _dataHandler.GetInitoStageTargets()

        ' Fetch all cumulative production metrics up to the end of the full day
        FetchAllStageMetrics(dayEnd)

        ' Camera QC — sourced from Tbl_InitoIWRTestLogs (full day)
        Dim cameraQc As New StageRowData With {.StageName = CameraQcStage, .IsOnline = True}
        FetchCameraQcData(cameraQc, dayStart, dayEnd)
        cameraQc.WaitingInQueue = CalculateWaitingInQueue(CameraQcStage)
        _stageRows.Add(cameraQc)

        ' Other online stages — sourced from WorkOrderOpSerialNbs_Temp (full day)
        For Each stage In OnlineStages
            Dim sd As New StageRowData With {.StageName = stage, .IsOnline = True}
            FetchOnlineStageData(sd, stage, dayStart, dayEnd)
            sd.WaitingInQueue = CalculateWaitingInQueue(stage)
            _stageRows.Add(sd)
        Next

        ' Offline stages — manual entry
        For Each offlineStage In GetOfflineStages()
            Dim sd As New StageRowData With {.StageName = offlineStage, .IsOnline = False}
            sd.WaitingInQueue = CalculateWaitingInQueue(offlineStage)
            _stageRows.Add(sd)
        Next

        ' Load previously saved values for this date (no shift key — one record per stage per day)
        Dim savedData As List(Of StageRowData) = LoadSavedReport(_reportDate)

        For Each sd In _stageRows
            Dim saved As StageRowData = savedData.FirstOrDefault(Function(x) x.StageName = sd.StageName)
            If saved IsNot Nothing Then
                sd.Target = If(saved.Target <> 0, saved.Target,
                               If(stageTargets.ContainsKey(sd.StageName), stageTargets(sd.StageName), 0))
                If Not sd.IsOnline Then
                    sd.TotalQty = saved.TotalQty
                    sd.PassedQty = saved.PassedQty
                    sd.FailedQty = saved.FailedQty
                    sd.WaitingInQueue = CalculateWaitingInQueue(sd.StageName, sd)
                Else
                    If saved.WaitingInQueue <> 0 Then sd.WaitingInQueue = saved.WaitingInQueue
                End If
            Else
                If stageTargets.ContainsKey(sd.StageName) Then
                    sd.Target = stageTargets(sd.StageName)
                End If
            End If
            AddGridRow(sd)
        Next

        ' Online queue is auto-calculated — lock colWaiting for online rows
        For Each row As DataGridViewRow In DgvStages.Rows
            If If(row.Cells("colType").Value IsNot Nothing, row.Cells("colType").Value.ToString(), "") = "Online" Then
                row.Cells("colWaiting").ReadOnly = True
            End If
        Next

        BtnSave.Enabled = True
        LblStatus.Text = _reportDate.ToString("dd-MMM-yyyy") & " (06:00 AM → next day 06:00 AM) | " & _stageRows.Count & " stages loaded."
        LblStatus.ForeColor = Color.DarkGreen
    End Sub

    '========================
    ' MONTHLY QTY + METRICS
    '========================
    ''' <summary>
    ''' Fetches all cumulative production metrics from the start of the report month
    ''' up to <paramref name="asOfDate"/> (end of the full report day).
    ''' </summary>
    Private Sub FetchAllStageMetrics(asOfDate As Date)
        _stageMetrics.Clear()

        Dim monthStart As New Date(_reportDate.Year, _reportDate.Month, 1)

        ' ── Camera ──────────────────────────────────────────────────────────────
        Dim sqlCamera As String =
"
WITH ParsedLogs AS
(
    SELECT
        x.xmlcol.value('(/v)[6]', 'varchar(50)') AS component_id,
        x.xmlcol.value('(/v)[5]', 'varchar(20)') AS status
    FROM Tbl_InitoIWRTestLogs t
    CROSS APPLY (
        SELECT CAST('<v>' + REPLACE(t.QRData, ',', '</v><v>') + '</v>' AS XML)
    ) x(xmlcol)
    WHERE QRData LIKE '%,camera,%'
      AND EventStamp >= @MonthStart
      AND EventStamp <= @AsOf
),
FinalStatus AS
(
    SELECT
        component_id,
        CASE
            WHEN SUM(CASE WHEN status = 'PASS' THEN 1 ELSE 0 END) > 0
                 THEN 'PASS'
            ELSE 'FAIL'
        END AS final_status
    FROM ParsedLogs
    GROUP BY component_id
)
SELECT
    COUNT(*)                                                AS TotalCameraUnique,
    SUM(CASE WHEN final_status = 'PASS' THEN 1 ELSE 0 END) AS PassCameraUnique,
    SUM(CASE WHEN final_status = 'FAIL' THEN 1 ELSE 0 END) AS FailCameraUnique
FROM FinalStatus
"
        Using cmd As New SqlCommand(sqlCamera, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@MonthStart", monthStart)
            cmd.Parameters.AddWithValue("@AsOf", asOfDate)
            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    SetMetric(_stageMetrics, "TotalCameraUnique", reader, 0)
                    SetMetric(_stageMetrics, "PassCameraUnique", reader, 1)
                    SetMetric(_stageMetrics, "FailCameraUnique", reader, 2)
                End If
            End Using
        End Using

        ' ── Online stages ────────────────────────────────────────────────────────
        Dim onlineStageMetricMap As New Dictionary(Of String, String) From {
            {"PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN", "PcbaAssembly"},
            {"PRE EOL+QR SCANNING", "PreEol"},
            {"EOL + QR SCANNING", "Eol"},
            {"MANUAL QC 1", "ManualQc1"},
            {"MANUAL QC 2", "ManualQc2"},
            {"BATTERY CAP LASER ETCH", "LaserEtch"},
            {"BATTERY PLACE & FIRM WARE FLASHING", "FwFlash"}
        }
        onlineStageMetricMap.Add("Camera DST Sticking Stage", "CameraDstSticking")

        Dim stageList As String = String.Join(",", onlineStageMetricMap.Keys.Select(Function(s) "'" & s.Replace("'", "''") & "'"))

        Dim sqlOnline As String =
            "SELECT WorkOrderOperations.Stage," &
            "  SUM(1) AS Total," &
            "  SUM(CASE WHEN PassFail = 'P' THEN 1 ELSE 0 END) AS Passed," &
            "  SUM(CASE WHEN PassFail = 'F' THEN 1 ELSE 0 END) AS Failed " &
            "FROM WorkOrder " &
            "INNER JOIN WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID " &
            "INNER JOIN WorkOrderOpSerialNbs_Temp ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs_Temp.WorkOrderOperationID " &
            "WHERE WorkOrderOpSerialNbs_Temp.OutDateTime >= @MonthStart " &
            "  AND WorkOrderOpSerialNbs_Temp.OutDateTime <= @AsOf " &
            "  AND WorkOrderOperations.Stage IN (" & stageList & ") " &
            "GROUP BY WorkOrderOperations.Stage"

        Using cmd As New SqlCommand(sqlOnline, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@MonthStart", monthStart)
            cmd.Parameters.AddWithValue("@AsOf", asOfDate)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim stage As String = reader.GetString(0)
                    If onlineStageMetricMap.ContainsKey(stage) Then
                        Dim prefix As String = onlineStageMetricMap(stage)
                        _stageMetrics(prefix & "Total") = If(IsDBNull(reader(1)), 0, Convert.ToInt32(reader(1)))
                        _stageMetrics(prefix & "Passed") = If(IsDBNull(reader(2)), 0, Convert.ToInt32(reader(2)))
                        _stageMetrics(prefix & "Failed") = If(IsDBNull(reader(3)), 0, Convert.ToInt32(reader(3)))
                    End If
                End While
            End Using
        End Using

        ' ── Offline saved totals (month-to-date) ────────────────────────────────
        Dim sqlOffline As String =
            "SELECT StageName," &
            "  SUM(TotalQty)  AS Total," &
            "  SUM(PassedQty) AS Passed," &
            "  SUM(FailedQty) AS Failed " &
            "FROM Tbl_InitoDailyOutput " &
            "WHERE ReportDate >= @MonthStart " &
            "  AND ReportDate <= @ReportDate " &
            "GROUP BY StageName"

        Using cmd As New SqlCommand(sqlOffline, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@MonthStart", monthStart)
            cmd.Parameters.AddWithValue("@ReportDate", _reportDate)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim sName As String = reader.GetString(0)
                    Dim key As String = "Saved_" & sName
                    _stageMetrics(key & "_Total") = If(IsDBNull(reader(1)), 0, Convert.ToInt32(reader(1)))
                    _stageMetrics(key & "_Pass") = If(IsDBNull(reader(2)), 0, Convert.ToInt32(reader(2)))
                    _stageMetrics(key & "_Fail") = If(IsDBNull(reader(3)), 0, Convert.ToInt32(reader(3)))
                End While
            End Using
        End Using
    End Sub

    Private Shared Sub SetMetric(dict As Dictionary(Of String, Integer), key As String, reader As SqlDataReader, ordinal As Integer)
        dict(key) = If(IsDBNull(reader(ordinal)), 0, Convert.ToInt32(reader(ordinal)))
    End Sub

    Private Function GetOfflineMetric(stageName As String, metricSuffix As String,
                                      Optional currentRow As StageRowData = Nothing) As Integer
        Dim key As String = "Saved_" & stageName & "_" & metricSuffix
        Dim val As Integer = 0
        _stageMetrics.TryGetValue(key, val)
        If currentRow IsNot Nothing Then
            Select Case metricSuffix
                Case "Total" : val += currentRow.TotalQty
                Case "Pass" : val += currentRow.PassedQty
                Case "Fail" : val += currentRow.FailedQty
            End Select
        End If
        Return val
    End Function

    Private Function GetMetric(key As String) As Integer
        Dim val As Integer = 0
        _stageMetrics.TryGetValue(key, val)
        Return val
    End Function

    '========================
    ' WAITING IN QUEUE CALCULATOR
    '========================
    Private Function CalculateWaitingInQueue(stageName As String,
                                             Optional currentRow As StageRowData = Nothing) As Integer
        Dim q As Integer = 0
        Dim M As Integer = _monthlyQty

        Select Case stageName
            Case "CAMERA DST CUT"
                q = M - GetOfflineMetric("CAMERA DST CUT", "Total", currentRow)
            Case "IB Painted"
                q = M - (GetOfflineMetric("IB Painted", "Pass", currentRow) + GetOfflineMetric("IB Painted", "Fail", currentRow))
            Case "BSC Painted"
                q = M - (GetOfflineMetric("BSC Painted", "Pass", currentRow) + GetOfflineMetric("BSC Painted", "Fail", currentRow))
            Case "BSC Foam with DST Cut"
                q = M - (GetOfflineMetric("BSC Foam with DST Cut", "Total", currentRow) \ 2)
            Case "Calib Printing LH"
                q = M - GetOfflineMetric("Calib Printing LH", "Total", currentRow)
            Case "Calib Printing RH"
                q = M - GetOfflineMetric("Calib Printing RH", "Total", currentRow)
            Case "Calib Chart LH Sheet Qc"
                q = GetOfflineMetric("Calib Printing LH", "Pass", Nothing) -
                    (GetOfflineMetric("Calib Chart LH Sheet Qc", "Pass", currentRow) + GetOfflineMetric("Calib Chart LH Sheet Qc", "Fail", currentRow))
            Case "Calib Chart RH Sheet Qc"
                q = GetOfflineMetric("Calib Printing RH", "Pass", Nothing) -
                    (GetOfflineMetric("Calib Chart RH Sheet Qc", "Pass", currentRow) + GetOfflineMetric("Calib Chart RH Sheet Qc", "Fail", currentRow))
            Case "Calib Chart Cut LH"
                q = GetOfflineMetric("Calib Chart LH Sheet Qc", "Pass", Nothing) -
                    (GetOfflineMetric("Calib Chart Cut LH", "Pass", currentRow) + GetOfflineMetric("Calib Chart Cut LH", "Fail", currentRow))
            Case "Calib Chart Cut RH"
                q = GetOfflineMetric("Calib Chart RH Sheet Qc", "Pass", Nothing) -
                    (GetOfflineMetric("Calib Chart Cut RH", "Pass", currentRow) + GetOfflineMetric("Calib Chart Cut RH", "Fail", currentRow))
            Case "Cut Collimator DST"
                q = M - GetOfflineMetric("Cut Collimator DST", "Total", currentRow)
            Case "Cut Camera Foam"
                q = M - GetOfflineMetric("Cut Camera Foam", "Total", currentRow)
            Case "PCBA Assembly"
                q = M - GetOfflineMetric("PCBA Assembly", "Total", currentRow)
            Case "IB + Calib Chart"
                q = GetOfflineMetric("IB Painted", "Pass", Nothing) -
                    (GetOfflineMetric("IB + Calib Chart", "Pass", currentRow) + GetOfflineMetric("IB + Calib Chart", "Fail", currentRow))
            Case "BSC + Foam"
                q = GetOfflineMetric("BSC Painted", "Pass", Nothing) -
                    (GetOfflineMetric("BSC + Foam", "Pass", currentRow) + GetOfflineMetric("BSC + Foam", "Fail", currentRow))
            Case "BASE SUB ASSEMBLY"
                q = M - (GetOfflineMetric("BASE SUB ASSEMBLY", "Pass", currentRow) + GetOfflineMetric("BASE SUB ASSEMBLY", "Fail", currentRow))
            Case "Sensor Engine Assembly with screwing"
                Dim leastMat = Math.Min(Math.Min(
                    GetOfflineMetric("PCBA Assembly", "Pass", Nothing),
                    GetOfflineMetric("BASE SUB ASSEMBLY", "Pass", Nothing)),
                    GetMetric("OsaTotal"))
                q = leastMat - GetOfflineMetric("Sensor Engine Assembly with screwing", "Total", currentRow)
            Case CameraQcStage
                q = M - (GetMetric("PassCameraUnique") + GetMetric("FailCameraUnique"))
            Case "PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN"
                q = GetOfflineMetric("PCBA Assembly", "Total", Nothing) - GetMetric("PcbaAssemblyTotal")
            Case "PRE EOL+QR SCANNING"
                q = GetMetric("PcbaAssemblyPassed") - GetMetric("CameraDstStickingTotal")
            Case "MANUAL QC 1"
                q = GetMetric("PreEolPassed") - GetMetric("ManualQc1Total")
            Case "EOL + QR SCANNING"
                q = GetMetric("ManualQc1Passed") - GetMetric("EolTotal")
            Case "MANUAL QC 2"
                q = GetMetric("EolPassed") - GetMetric("ManualQc2Total")
            Case "BATTERY CAP LASER ETCH"
                q = GetMetric("ManualQc2Passed") - GetMetric("LaserEtchTotal")
            Case "BATTERY PLACE & FIRM WARE FLASHING"
                q = GetMetric("LaserEtchPassed") - GetMetric("FwFlashTotal")
            Case "OSA Assembly + OSA Inspection"
                q = Math.Min(GetOfflineMetric("IB + Calib Chart", "Pass", Nothing),
                             GetOfflineMetric("BSC + Foam", "Pass", Nothing)) - GetMetric("OsaTotal")
            Case "Top Base Gluing + Top Sub-Assembly"
                q = GetMetric("ManualQc1Passed") - GetMetric("TopGluingTotal")
            Case "Packaging JIG-(Flashing)", "Final Packing Device Box, IFU Envelope added here"
                q = GetMetric("FwFlashPassed") - GetMetric("PackingTotal")
            Case Else
                q = 0
        End Select

        Return Math.Max(q, 0)
    End Function

    '========================
    ' OFFLINE ROW LIVE QUEUE RECALCULATION
    '========================
    Private Sub RecalculateOfflineQueueForRow(row As DataGridViewRow)
        Dim stageName As String = If(row.Cells("colStage").Value IsNot Nothing, row.Cells("colStage").Value.ToString(), "")
        If stageName = "" Then Return

        Dim liveRow As New StageRowData With {.StageName = stageName, .IsOnline = False}
        Integer.TryParse(If(row.Cells("colTotal").Value IsNot Nothing, row.Cells("colTotal").Value.ToString(), ""), liveRow.TotalQty)
        Integer.TryParse(If(row.Cells("colPassed").Value IsNot Nothing, row.Cells("colPassed").Value.ToString(), ""), liveRow.PassedQty)
        Integer.TryParse(If(row.Cells("colFailed").Value IsNot Nothing, row.Cells("colFailed").Value.ToString(), ""), liveRow.FailedQty)

        Dim newQueue As Integer = CalculateWaitingInQueue(stageName, liveRow)
        row.Cells("colWaiting").Value = If(newQueue = 0, "", newQueue.ToString())
    End Sub

    '========================
    ' DATABASE FETCH METHODS
    '========================
    Private Sub FetchCameraQcData(sd As StageRowData, dayStart As Date, dayEnd As Date)
        Dim sql As String =
"
WITH ParsedLogs AS
(
    SELECT
        QRData,
        EventStamp,
        x.xmlcol.value('(/v)[6]', 'varchar(50)') AS component_id,
        x.xmlcol.value('(/v)[5]', 'varchar(20)') AS status
    FROM Tbl_InitoIWRTestLogs t
    CROSS APPLY (
        SELECT CAST('<v>' + REPLACE(t.QRData, ',', '</v><v>') + '</v>' AS XML)
    ) x(xmlcol)
    WHERE QRData LIKE '%,camera,%'
      AND EventStamp BETWEEN @DayStart AND @DayEnd
),
FinalStatus AS
(
    SELECT
        component_id,
        CASE
            WHEN SUM(CASE WHEN status = 'PASS' THEN 1 ELSE 0 END) > 0
                 THEN 'PASS'
            ELSE 'FAIL'
        END AS final_status
    FROM ParsedLogs
    GROUP BY component_id
)
SELECT
    SUM(CASE WHEN final_status = 'PASS' THEN 1 ELSE 0 END) AS PassedQty,
    SUM(CASE WHEN final_status = 'FAIL' THEN 1 ELSE 0 END) AS FailedQty
FROM FinalStatus
"
        Using cmd As New SqlCommand(sql, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@DayStart", dayStart)
            cmd.Parameters.AddWithValue("@DayEnd", dayEnd)
            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim passed = If(IsDBNull(reader(0)), 0, Convert.ToInt32(reader(0)))
                    Dim failed = If(IsDBNull(reader(1)), 0, Convert.ToInt32(reader(1)))
                    sd.PassedQty = passed
                    sd.FailedQty = failed
                    sd.TotalQty = passed + failed
                    sd.FirstPassQty = passed
                End If
            End Using
        End Using
    End Sub

    Private Sub FetchOnlineStageData(sd As StageRowData, stage As String, dayStart As Date, dayEnd As Date)
        Dim sql As String =
            "SELECT " &
            "  (SELECT COUNT(*) FROM WorkOrder" &
            "   INNER JOIN WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID" &
            "   INNER JOIN WorkOrderOpSerialNbs_Temp ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs_Temp.WorkOrderOperationID" &
            "   WHERE WorkOrderOpSerialNbs_Temp.OutDateTime BETWEEN @DayStart AND @DayEnd" &
            "     AND WorkOrderOperations.Stage = @Stage) AS TotalQty," &
            "  (SELECT COUNT(*) FROM WorkOrder" &
            "   INNER JOIN WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID" &
            "   INNER JOIN WorkOrderOpSerialNbs_Temp ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs_Temp.WorkOrderOperationID" &
            "   WHERE WorkOrderOpSerialNbs_Temp.OutDateTime BETWEEN @DayStart AND @DayEnd" &
            "     AND WorkOrderOperations.Stage = @Stage AND PassFail = 'P') AS PassedQty," &
            "  (SELECT COUNT(*) FROM WorkOrder" &
            "   INNER JOIN WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID" &
            "   INNER JOIN WorkOrderOpSerialNbs_Temp ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs_Temp.WorkOrderOperationID" &
            "   WHERE WorkOrderOpSerialNbs_Temp.OutDateTime BETWEEN @DayStart AND @DayEnd" &
            "     AND WorkOrderOperations.Stage = @Stage AND RejectCount = 0) AS FirstPassQty," &
            "  (SELECT COUNT(*) FROM WorkOrder" &
            "   INNER JOIN WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID" &
            "   INNER JOIN WorkOrderOpSerialNbs_Temp ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs_Temp.WorkOrderOperationID" &
            "   WHERE WorkOrderOpSerialNbs_Temp.OutDateTime BETWEEN @DayStart AND @DayEnd" &
            "     AND WorkOrderOperations.Stage = @Stage AND PassFail = 'F') AS FailedQty"

        Using cmd As New SqlCommand(sql, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@DayStart", dayStart)
            cmd.Parameters.AddWithValue("@DayEnd", dayEnd)
            cmd.Parameters.AddWithValue("@Stage", stage)
            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    sd.TotalQty = If(IsDBNull(reader(0)), 0, Convert.ToInt32(reader(0)))
                    sd.PassedQty = If(IsDBNull(reader(1)), 0, Convert.ToInt32(reader(1)))
                    sd.FirstPassQty = If(IsDBNull(reader(2)), 0, Convert.ToInt32(reader(2)))
                    sd.FailedQty = If(IsDBNull(reader(3)), 0, Convert.ToInt32(reader(3)))
                End If
            End Using
        End Using
    End Sub

    Private Function GetOfflineStages() As List(Of String)
        Dim stages As New List(Of String)
        Using cmd As New SqlCommand(
            "SELECT InitoNGOfflineStages FROM MasterList WHERE InitoNGOfflineStages IS NOT NULL ORDER BY InitoNGOfflineStages",
            SigmaEmsConn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    stages.Add(reader.GetString(0))
                End While
            End Using
        End Using
        Return stages
    End Function

    ''' <summary>
    ''' Loads the saved daily report — one record per stage per date (no shift key).
    ''' </summary>
    Private Function LoadSavedReport(reportDate As Date) As List(Of StageRowData)
        Dim result As New List(Of StageRowData)
        Dim sql As String =
            "SELECT StageName, WaitingInQueue, Target, TotalQty, PassedQty, FailedQty " &
            "FROM Tbl_InitoDailyOutput WHERE ReportDate = @ReportDate"
        Using cmd As New SqlCommand(sql, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ReportDate", reportDate)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    result.Add(New StageRowData With {
                        .StageName = reader.GetString(0),
                        .WaitingInQueue = If(IsDBNull(reader(1)), 0, Convert.ToInt32(reader(1))),
                        .Target = If(IsDBNull(reader(2)), 0, Convert.ToInt32(reader(2))),
                        .TotalQty = If(IsDBNull(reader(3)), 0, Convert.ToInt32(reader(3))),
                        .PassedQty = If(IsDBNull(reader(4)), 0, Convert.ToInt32(reader(4))),
                        .FailedQty = If(IsDBNull(reader(5)), 0, Convert.ToInt32(reader(5)))
                    })
                End While
            End Using
        End Using
        Return result
    End Function

    '========================
    ' GRID HELPERS
    '========================
    Private Sub AddGridRow(sd As StageRowData)
        Dim fpy As String = ""
        If sd.TotalQty > 0 Then
            Dim fpyVal As Integer = If(sd.IsOnline, sd.FirstPassQty, sd.PassedQty)
            fpy = Format(fpyVal / sd.TotalQty * 100, "0.0") & "%"
        End If

        Dim statusText As String = If(sd.IsOnline AndAlso sd.TotalQty > 0, "Auto", If(sd.IsOnline, "No Data", "Manual"))
        Dim waitingStr As String = If(sd.WaitingInQueue = 0, "", sd.WaitingInQueue.ToString())
        Dim targetStr As String = If(sd.Target = 0, "", sd.Target.ToString())
        Dim totalStr As String = If(sd.IsOnline, sd.TotalQty.ToString(), If(sd.TotalQty = 0, "", sd.TotalQty.ToString()))
        Dim passedStr As String = If(sd.IsOnline, sd.PassedQty.ToString(), If(sd.PassedQty = 0, "", sd.PassedQty.ToString()))
        Dim failedStr As String = If(sd.IsOnline, sd.FailedQty.ToString(), If(sd.FailedQty = 0, "", sd.FailedQty.ToString()))

        Dim rowIdx As Integer = DgvStages.Rows.Add(
            sd.StageName,
            If(sd.IsOnline, "Online", "Offline"),
            waitingStr, targetStr, totalStr, passedStr, failedStr,
            fpy, statusText
        )

        Dim row = DgvStages.Rows(rowIdx)
        If sd.IsOnline Then
            row.DefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
            row.Cells("colTotal").ReadOnly = True
            row.Cells("colPassed").ReadOnly = True
            row.Cells("colFailed").ReadOnly = True
            row.Cells("colWaiting").ReadOnly = True
        Else
            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 253, 240)
            row.Cells("colTotal").ReadOnly = False
            row.Cells("colPassed").ReadOnly = False
            row.Cells("colFailed").ReadOnly = False
            row.Cells("colWaiting").ReadOnly = True
        End If
    End Sub

    Private Sub RecalculateOfflineRow(row As DataGridViewRow)
        Dim passed As Integer = 0
        Dim failed As Integer = 0
        Dim userTypedTotal As Integer = 0
        Dim totalVal As String = If(row.Cells("colTotal").Value IsNot Nothing, row.Cells("colTotal").Value.ToString(), "")
        Integer.TryParse(If(row.Cells("colPassed").Value IsNot Nothing, row.Cells("colPassed").Value.ToString(), ""), passed)
        Integer.TryParse(If(row.Cells("colFailed").Value IsNot Nothing, row.Cells("colFailed").Value.ToString(), ""), failed)
        Dim hasUserTotal As Boolean = Integer.TryParse(totalVal, userTypedTotal)

        Dim total As Integer = If(passed > 0 OrElse failed > 0, passed + failed, If(hasUserTotal, userTypedTotal, 0))
        If passed > 0 OrElse failed > 0 Then
            row.Cells("colTotal").Value = total.ToString()
        End If
        row.Cells("colFPY").Value = If(total > 0, Format(passed / total * 100, "0.0") & "%", "")
    End Sub

    '========================
    ' SAVE REPORT
    '========================
    Private Sub SaveReport()
        ' Validate offline rows have totals entered
        For Each row As DataGridViewRow In DgvStages.Rows
            If If(row.Cells("colType").Value IsNot Nothing, row.Cells("colType").Value.ToString(), "") = "Offline" Then
                Dim total As Integer = 0
                If Not Integer.TryParse(If(row.Cells("colTotal").Value IsNot Nothing, row.Cells("colTotal").Value.ToString(), ""), total) Then
                    MessageBox.Show("Please enter Total Qty for offline stage:" & vbCrLf &
                                    If(row.Cells("colStage").Value IsNot Nothing, row.Cells("colStage").Value.ToString(), ""),
                                    "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If
        Next

        ' UPSERT — keyed by ReportDate + StageName only (no Shift column)
        Dim sql As String =
            "IF EXISTS (SELECT 1 FROM Tbl_InitoDailyOutput WHERE ReportDate = @ReportDate AND StageName = @StageName) " &
            "    UPDATE Tbl_InitoDailyOutput " &
            "    SET WaitingInQueue = @WaitingInQueue, Target = @Target, TotalQty = @TotalQty, PassedQty = @PassedQty, FailedQty = @FailedQty, FPY = @FPY " &
            "    WHERE ReportDate = @ReportDate AND StageName = @StageName " &
            "ELSE " &
            "    INSERT INTO Tbl_InitoDailyOutput (ReportDate, StageName, WaitingInQueue, Target, TotalQty, PassedQty, FailedQty, FPY) " &
            "    VALUES (@ReportDate, @StageName, @WaitingInQueue, @Target, @TotalQty, @PassedQty, @FailedQty, @FPY)"

        Try
            For Each row As DataGridViewRow In DgvStages.Rows
                Dim stageName As String = If(row.Cells("colStage").Value IsNot Nothing, row.Cells("colStage").Value.ToString(), "")
                Dim waitingInQueue As Integer = 0
                Dim target As Integer = 0
                Dim total As Integer = 0
                Dim passed As Integer = 0
                Dim failed As Integer = 0

                Integer.TryParse(If(row.Cells("colWaiting").Value IsNot Nothing, row.Cells("colWaiting").Value.ToString(), ""), waitingInQueue)
                Integer.TryParse(If(row.Cells("colTarget").Value IsNot Nothing, row.Cells("colTarget").Value.ToString(), ""), target)
                Integer.TryParse(If(row.Cells("colTotal").Value IsNot Nothing, row.Cells("colTotal").Value.ToString(), ""), total)
                Integer.TryParse(If(row.Cells("colPassed").Value IsNot Nothing, row.Cells("colPassed").Value.ToString(), ""), passed)
                Integer.TryParse(If(row.Cells("colFailed").Value IsNot Nothing, row.Cells("colFailed").Value.ToString(), ""), failed)

                Dim fpyVal As Double = If(total > 0, Math.Round(passed / total * 100, 2), 0)

                Using cmd As New SqlCommand(sql, SigmaEmsConn)
                    cmd.Parameters.AddWithValue("@ReportDate", _reportDate)
                    cmd.Parameters.AddWithValue("@StageName", stageName)
                    cmd.Parameters.AddWithValue("@WaitingInQueue", waitingInQueue)
                    cmd.Parameters.AddWithValue("@Target", target)
                    cmd.Parameters.AddWithValue("@TotalQty", total)
                    cmd.Parameters.AddWithValue("@PassedQty", passed)
                    cmd.Parameters.AddWithValue("@FailedQty", failed)
                    cmd.Parameters.AddWithValue("@FPY", fpyVal)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            LblStatus.Text = "Report saved for " & _reportDate.ToString("dd-MMM-yyyy")
            LblStatus.ForeColor = Color.DarkGreen
        Catch ex As SqlException
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class

'========================
' DATA MODEL
'========================
Public Class StageRowData
    Public Property StageName As String
    Public Property IsOnline As Boolean
    Public Property WaitingInQueue As Integer
    Public Property Target As Integer
    Public Property TotalQty As Integer
    Public Property PassedQty As Integer
    Public Property FirstPassQty As Integer
    Public Property FailedQty As Integer
End Class