Imports System.Runtime.InteropServices
Imports System.Windows.Forms.DataVisualization.Charting
Imports DocumentFormat.OpenXml.Drawing.Charts
Imports Zuby.ADGV

Public Class FormKittingStatus
    Dim mybaan As New baanLiveDbHandler_New
    Dim mysig As New SigmaDataHandler
    Dim filterTxt As String = ""
    Dim fromdate As Date = DateAdd(DateInterval.Day, -7, Now)
    Dim todate As Date = Now

    Private Sub FormKittingStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mybaan.OpenConnection()
        mysig.OpenConnection()
        loadData()
        If currentUserDbRoles.Contains("Sig_KittingTrackerPlan") Then
            GrpPlanning.Enabled = True
            GrpActual.Enabled = False
        ElseIf currentUserDbRoles.Contains("Sig_KittingTrackerActual") Then
            GrpPlanning.Enabled = False
            GrpActual.Enabled = True
        Else
            GrpPlanning.Enabled = False
            GrpActual.Enabled = False
            btnUpdateStatus.Enabled = False
        End If
        FromDP.Value = fromdate
        ToDP.Value = todate
        DateTimePicker1.MinDate = Now.Date.AddDays(3)
        updateTrendChart()
        updatePlanVsActualChart()
        updateAgingChart()
        updateAgingChartForKittingStartToMoved()
        Workordershortage()
        updateMonthlyPlanVsActualChart()
    End Sub
    Public Sub loadData()
        Dim woAging As System.Data.DataTable = mybaan.GetWOAgingReport()
        Dim woKitting As System.Data.DataTable = mysig.GetWorkOrderKittingStatus()
        Dim smtStartDates As System.Data.DataTable = mysig.GetSmtStartDates()
        Dim smtStartDateByWo As New Dictionary(Of String, Object)
        For Each row As DataRow In smtStartDates.Rows
            If Not IsDBNull(row("WorkOrderNumber")) Then
                smtStartDateByWo(row.Field(Of String)("WorkOrderNumber")) = row("SmtStartDate")
            End If
        Next
        Dim woNumbersForFgMoved = woAging.AsEnumerable().
            Select(Function(r) If(IsDBNull(r("Production Order")), Nothing, r.Field(Of String)("Production Order"))).
            Where(Function(w) Not String.IsNullOrWhiteSpace(w))
        Dim fgMovedDates As System.Data.DataTable = mysig.GetFgMovedDates(woNumbersForFgMoved)
        Dim fgMovedDateByWo As New Dictionary(Of String, Object)
        For Each row As DataRow In fgMovedDates.Rows
            If Not IsDBNull(row("WorkOrderNumber")) Then
                fgMovedDateByWo(row.Field(Of String)("WorkOrderNumber")) = row("FgMovedDate")
            End If
        Next
        Dim custDeliveryDates As System.Data.DataTable = mysig.GetCustomerDeliveryDatesFromLN(woNumbersForFgMoved)
        Dim custDeliveryDateByWo As New Dictionary(Of String, Object)
        For Each row As DataRow In custDeliveryDates.Rows
            If Not IsDBNull(row("WorkOrderNumber")) AndAlso Not IsDBNull(row("CustomerDeliveryDate")) Then
                custDeliveryDateByWo(row.Field(Of String)("WorkOrderNumber")) = row("CustomerDeliveryDate")
            End If
        Next
        Dim resultTable As New System.Data.DataTable()
        For Each col As DataColumn In woAging.Columns
            resultTable.Columns.Add(col.ColumnName, col.DataType)
        Next
        For Each col As DataColumn In woKitting.Columns
            If col.ColumnName <> "WorkOrderNumber" Then
                resultTable.Columns.Add(col.ColumnName, col.DataType)
            End If
        Next
        resultTable.Columns.Add("WOReleaseDate", GetType(Date))
        resultTable.Columns.Add("KitRequestedDate", GetType(Date))
        resultTable.Columns.Add("KitMovedDate", GetType(Date))
        resultTable.Columns.Add("KitPlanVsActualAging", GetType(Integer))
        resultTable.Columns.Add("SmtStartDate", GetType(Date))
        resultTable.Columns.Add("FGMovedDate", GetType(Date))
        resultTable.Columns.Add("MLTWorkOrder", GetType(Integer))
        Dim query = From aging In woAging.AsEnumerable()
                    Group Join kitting In woKitting.AsEnumerable()
                On aging.Field(Of String)("Production Order") Equals kitting.Field(Of String)("WorkOrderNumber") Into kittingGroup = Group
                    From kittingResult In kittingGroup.DefaultIfEmpty()
                    Select New With {
                    .agingRow = aging,
                    .kittingRow = kittingResult
                }
        For Each result In query
            Dim newRow As DataRow = resultTable.NewRow()
            For Each col As DataColumn In woAging.Columns
                newRow(col.ColumnName) = result.agingRow(col.ColumnName)
            Next
            If result.kittingRow IsNot Nothing Then
                For Each col As DataColumn In woKitting.Columns
                    If col.ColumnName <> "WorkOrderNumber" Then
                        newRow(col.ColumnName) = result.kittingRow(col.ColumnName)
                    End If
                Next
            End If
            Dim woNb As String = result.agingRow.Field(Of String)("Production Order")
            Dim releasedDateValue As Object = newRow("Released Date")
            If Not IsDBNull(releasedDateValue) AndAlso Not String.IsNullOrWhiteSpace(releasedDateValue.ToString()) AndAlso IsDate(releasedDateValue) Then
                newRow("WOReleaseDate") = CDate(releasedDateValue)
            End If
            If woNb IsNot Nothing AndAlso smtStartDateByWo.ContainsKey(woNb) Then
                newRow("SmtStartDate") = smtStartDateByWo(woNb)
            End If
            If woNb IsNot Nothing AndAlso fgMovedDateByWo.ContainsKey(woNb) Then
                newRow("FGMovedDate") = fgMovedDateByWo(woNb)
            End If

            If woNb IsNot Nothing AndAlso custDeliveryDateByWo.ContainsKey(woNb) Then
                newRow("CustomerDeliveryDate") = custDeliveryDateByWo(woNb)
            Else
                newRow("CustomerDeliveryDate") = DBNull.Value
            End If

            If Not IsDBNull(newRow("KitRequiredDateFromERM")) Then
                newRow("KitRequestedDate") = newRow("KitRequiredDateFromERM")
            End If

            If Not IsDBNull(newRow("KittingStatus")) AndAlso newRow("KittingStatus").ToString().Trim().ToLower() = "moved" AndAlso
               Not IsDBNull(newRow("StatusUpdatedBy")) Then
                Dim statusUpdatedBy As String = newRow("StatusUpdatedBy").ToString()
                If statusUpdatedBy.Contains("("c) AndAlso statusUpdatedBy.Contains(")"c) Then
                    Dim dateString As String = statusUpdatedBy.Split("("c)(1).Split(")"c)(0)
                    Dim movedDate As Date
                    If Date.TryParse(dateString, movedDate) Then
                        newRow("KitMovedDate") = movedDate
                    End If
                End If
            End If

            If Not IsDBNull(newRow("KitRequestedDate")) AndAlso Not IsDBNull(newRow("KitMovedDate")) Then
                Dim agingRequestedDate As Date = CDate(newRow("KitRequestedDate")).Date
                Dim agingMovedDate As Date = CDate(newRow("KitMovedDate")).Date
                newRow("KitPlanVsActualAging") = (agingMovedDate - agingRequestedDate).Days
            End If

            If Not IsDBNull(newRow("CTBDate")) AndAlso Not IsDBNull(newRow("FGMovedDate")) Then
                Dim ctbDate As Date = CDate(newRow("CTBDate")).Date
                Dim fgMovedDate As Date = CDate(newRow("FGMovedDate")).Date
                newRow("MLTWorkOrder") = (fgMovedDate - ctbDate).Days
            End If

            resultTable.Rows.Add(newRow)
        Next
        WOAdgv.DataSource = resultTable
        HideColumn(WOAdgv, "Creation Date")
        HideColumn(WOAdgv, "Planned Start Date")
        HideColumn(WOAdgv, "Actual Start Date")
        HideColumn(WOAdgv, "Production End Date")
        HideColumn(WOAdgv, "Aging in Days")
        HideColumn(WOAdgv, "Aging Bucket")
        HideColumn(WOAdgv, "Date for Aging Calculation")
        HideColumn(WOAdgv, "Released Date")
        HideColumn(WOAdgv, "Kit Requested Date")
        SetupWOReleaseDateColumn()
        SetupCustomerDeliveryDateColumn()
        SetupKitRequestedDateColumn()
        SetupKitMovedDateColumn()
        SetupKitPlanVsActualAgingColumn()
        SetupSmtStartDateColumn()
        SetupFgMovedDateColumn()
        SetupMLTWorkOrderColumn()
        ArrangeColumns(WOAdgv, {
            "Order Type", "Order Prefix", "Production Order", "Order Status", "Aging Status",
            "Item Prefix", "Item", "Description", "Warehouse",
            "Customer delivery date", "CTB Date", "Work order Released Date",
            "Order Quantity", "Delivered Quantity", "Scrapped Quantity", "Balance Quantity",
            "KitRequiredDateFromERM", "Kit revised date", "Line", "DateUpdatedBy", "KittingStatus",
            "Kit moved date", "Kit Plan VS Actual aging", "SMT start date", "FG moved date", "MLT-Workorder", "PartShortage"
        })
        updateChart()
        Label6.Text = CountRowsWithoutKittingStartDate()
        Label9.Text = CountRowsWithoutKittingStartDateEWP()
        Label10.Text = CountRowsWithoutKittingStartDateEFG()
        Label12.Text = resultTable.Rows.Count & " Row's"
        Dim index As Integer = WOAdgv.Columns("PartShortage").Index

        For Each row As DataGridViewRow In WOAdgv.Rows
            If Not IsDBNull(row.Cells("PartShortage").Value) Then
                row.Cells("PartShortage").Style.ForeColor = Color.Blue
                row.Cells("PartShortage").Value = row.Cells("PartShortage").Value.ToString()
            End If
        Next

    End Sub

    Private Function NormalizeColumnLabel(label As String) As String
        Return label.Replace(" ", "").Replace("_", "").ToLowerInvariant()
    End Function

    Private Function FindColumn(grid As DataGridView, columnLabel As String) As DataGridViewColumn
        Dim target As String = NormalizeColumnLabel(columnLabel)
        For Each col As DataGridViewColumn In grid.Columns
            If NormalizeColumnLabel(col.Name) = target OrElse NormalizeColumnLabel(col.HeaderText) = target Then
                Return col
            End If
        Next
        Return Nothing
    End Function

    Private Sub HideColumn(grid As DataGridView, columnLabel As String)
        Dim col As DataGridViewColumn = FindColumn(grid, columnLabel)
        If col IsNot Nothing Then col.Visible = False
    End Sub

    ' Places columns in the given order (by DisplayIndex); any column not named here keeps its
    ' current relative order and is pushed after the named ones - nothing is hidden or removed.
    Private Sub ArrangeColumns(grid As DataGridView, orderedLabels As String())
        Dim ordered As New List(Of DataGridViewColumn)
        For Each label In orderedLabels
            Dim col As DataGridViewColumn = FindColumn(grid, label)
            If col IsNot Nothing AndAlso Not ordered.Contains(col) Then
                ordered.Add(col)
            End If
        Next

        Dim leftover = grid.Columns.Cast(Of DataGridViewColumn)() _
            .OrderBy(Function(c) c.DisplayIndex) _
            .Where(Function(c) Not ordered.Contains(c))

        Dim finalOrder As New List(Of DataGridViewColumn)
        finalOrder.AddRange(ordered)
        finalOrder.AddRange(leftover)

        For i As Integer = 0 To finalOrder.Count - 1
            finalOrder(i).DisplayIndex = i
        Next
    End Sub

    ' Work order Released Date mirrors the aging report's own "Released Date" (Baan-side) - the two
    ' are treated as the same value, so this is a straight copy, not a separate SigmaEms lookup.
    Private Sub SetupWOReleaseDateColumn()
        Dim woReleaseDateCol As DataGridViewColumn = WOAdgv.Columns("WOReleaseDate")
        If woReleaseDateCol Is Nothing Then Exit Sub

        woReleaseDateCol.HeaderText = "Work order Released Date"
        woReleaseDateCol.DefaultCellStyle.Format = "dd-MMM-yyyy"
        woReleaseDateCol.DisplayIndex = WOAdgv.Columns.Count - 1
    End Sub

    ' Kit Requested Date mirrors KitRequiredDateFromERM (WorkOrderKittingStatus.KitStartDateERM) - read-only, informational.
    Private Sub SetupKitRequestedDateColumn()
        Dim col As DataGridViewColumn = WOAdgv.Columns("KitRequestedDate")
        If col Is Nothing Then Exit Sub

        col.HeaderText = "Kit Requested Date"
        col.DefaultCellStyle.Format = "dd-MMM-yyyy"
        col.DisplayIndex = WOAdgv.Columns.Count - 1
    End Sub

    ' Kit Moved Date is derived: when KittingStatus = 'Moved', the date is parsed out of
    ' StatusUpdatedBy ("<user> (dd-MMM-yyyy hh:mm tt)"), same extraction as updateMonthlyPlanVsActualChart.
    Private Sub SetupKitMovedDateColumn()
        Dim col As DataGridViewColumn = WOAdgv.Columns("KitMovedDate")
        If col Is Nothing Then Exit Sub

        col.HeaderText = "Kit Moved Date"
        col.DefaultCellStyle.Format = "dd-MMM-yyyy"
        col.DisplayIndex = WOAdgv.Columns.Count - 1
    End Sub

    ' Kit Plan vs Actual Aging = KitMovedDate - KitRequestedDate, in days. Blank unless the WO has moved.
    Private Sub SetupKitPlanVsActualAgingColumn()
        Dim col As DataGridViewColumn = WOAdgv.Columns("KitPlanVsActualAging")
        If col Is Nothing Then Exit Sub

        col.HeaderText = "Kit Plan vs Actual Aging"
        col.DisplayIndex = WOAdgv.Columns.Count - 1
    End Sub

    ' SMT Start Date = first-ever OriginalOutDateTime through the WO's first StageGroup='02-SMT' operation
    ' (ordered by OperationSequenceNumber) - see SigmaDataHandler.GetSmtStartDates. Read-only, informational.
    Private Sub SetupSmtStartDateColumn()
        Dim col As DataGridViewColumn = WOAdgv.Columns("SmtStartDate")
        If col Is Nothing Then Exit Sub

        col.HeaderText = "SMT Start Date"
        col.DefaultCellStyle.Format = "dd-MMM-yyyy"
        col.DisplayIndex = WOAdgv.Columns.Count - 1
    End Sub

    ' FG Moved Date = the OutDateTime of the serial number that brings the WO's cumulative closed
    ' count to 80% of its total serials (see SigmaDataHandler.GetFgMovedDates). Read-only, informational;
    ' blank until 80% of the WO's serials have reached WipStage = 'Closed'.
    Private Sub SetupFgMovedDateColumn()
        Dim col As DataGridViewColumn = WOAdgv.Columns("FGMovedDate")
        If col Is Nothing Then Exit Sub

        col.HeaderText = "FG Moved Date"
        col.DefaultCellStyle.Format = "dd-MMM-yyyy"
        col.DisplayIndex = WOAdgv.Columns.Count - 1
    End Sub

    ' MLT-Workorder = FG Moved Date minus CTB Date, in days. Computed in loadData(), read-only;
    ' blank whenever either input is blank (CTB Date not yet entered, or the WO hasn't reached
    ' the 80%-closed FG Moved Date threshold - see SigmaDataHandler.GetFgMovedDates).
    Private Sub SetupMLTWorkOrderColumn()
        Dim col As DataGridViewColumn = WOAdgv.Columns("MLTWorkOrder")
        If col Is Nothing Then Exit Sub

        col.HeaderText = "MLT-Workorder"
        col.ReadOnly = True
        col.DisplayIndex = WOAdgv.Columns.Count - 1
    End Sub

    ' Customer Delivery Date is now sourced live from LN on every load (see loadData() /
    ' GetCustomerDeliveryDatesFromLN) - display-only, never grid-edited or persisted back to
    ' WorkOrderKittingStatus. Kit Revised Date and CTB Date remain manual entry, each gated by
    ' its own independent role - a user can hold either, both, or neither:
    '   Kit Revised Date -> Sig_KittingTrackerCustomerDelivery (mirrors Sig_KittingTrackerPlan / Actual)
    '   CTB Date         -> Sig_KittingTrackerCTB
    Private Sub SetupCustomerDeliveryDateColumn()
        Dim custDeliveryCol As DataGridViewColumn = WOAdgv.Columns("CustomerDeliveryDate")
        If custDeliveryCol Is Nothing Then Exit Sub

        custDeliveryCol.HeaderText = "Customer Delivery Date"
        custDeliveryCol.DefaultCellStyle.Format = "dd-MMM-yyyy"
        custDeliveryCol.ReadOnly = True

        Dim creationDateCol As DataGridViewColumn = FindColumn(WOAdgv, "Creation Date")
        If creationDateCol Is Nothing Then creationDateCol = FindColumn(WOAdgv, "Released Date")
        If creationDateCol IsNot Nothing Then
            custDeliveryCol.DisplayIndex = creationDateCol.DisplayIndex + 1
        End If

        Dim kitRevisedCol As DataGridViewColumn = WOAdgv.Columns("KitRevisedDate")
        If kitRevisedCol IsNot Nothing Then
            kitRevisedCol.HeaderText = "Kit Revised Date"
            kitRevisedCol.DefaultCellStyle.Format = "dd-MMM-yyyy"
            kitRevisedCol.DisplayIndex = custDeliveryCol.DisplayIndex + 1
        End If

        Dim ctbDateCol As DataGridViewColumn = WOAdgv.Columns("CTBDate")
        If ctbDateCol IsNot Nothing Then
            ctbDateCol.HeaderText = "CTB Date"
            ctbDateCol.DefaultCellStyle.Format = "dd-MMM-yyyy"
            ctbDateCol.DisplayIndex = If(kitRevisedCol IsNot Nothing, kitRevisedCol.DisplayIndex, custDeliveryCol.DisplayIndex) + 1
        End If

        Dim canEditKitRevisedDate As Boolean =
            currentUserDbRoles.Contains("Sig_Admin") OrElse currentUserDbRoles.Contains("Sig_KittingTrackerCustomerDelivery")
        Dim canEditCTBDate As Boolean =
            currentUserDbRoles.Contains("Sig_Admin") OrElse currentUserDbRoles.Contains("Sig_KittingTrackerCTB")

        If canEditKitRevisedDate OrElse canEditCTBDate Then
            WOAdgv.ReadOnly = False
            For Each col As DataGridViewColumn In WOAdgv.Columns
                col.ReadOnly = True
            Next
            If kitRevisedCol IsNot Nothing Then kitRevisedCol.ReadOnly = Not canEditKitRevisedDate
            If ctbDateCol IsNot Nothing Then ctbDateCol.ReadOnly = Not canEditCTBDate
            custDeliveryCol.ReadOnly = True
        Else
            WOAdgv.ReadOnly = True
        End If
    End Sub

    Private Sub WOAdgv_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles WOAdgv.CellEndEdit
        Dim columnName As String = If(e.RowIndex >= 0, WOAdgv.Columns(e.ColumnIndex).Name, String.Empty)
        If columnName <> "KitRevisedDate" AndAlso columnName <> "CTBDate" Then Exit Sub
        Try
            Dim woValue As Object = WOAdgv.Rows(e.RowIndex).Cells("Production Order").Value
            If woValue Is Nothing OrElse IsDBNull(woValue) Then Exit Sub

            Dim cellValue As Object = WOAdgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value
            If cellValue Is Nothing OrElse IsDBNull(cellValue) OrElse String.IsNullOrWhiteSpace(cellValue.ToString()) Then
                ' User cleared the cell - persist that as NULL, otherwise the old DB value is left
                ' untouched and reappears the next time the form loads.
                If columnName = "KitRevisedDate" Then
                    mysig.ClearKitRevisedDate(woValue.ToString())
                Else
                    mysig.ClearCTBDate(woValue.ToString())
                End If
                Exit Sub
            End If

            If Not IsDate(cellValue) Then
                MessageBox.Show("Enter a valid date.")
                Exit Sub
            End If

            If columnName = "KitRevisedDate" Then
                mysig.UpdateKitRevisedDate(woValue.ToString(), CDate(cellValue))
            Else
                mysig.UpdateCTBDate(woValue.ToString(), CDate(cellValue))
            End If
        Catch ex As Exception
            MessageBox.Show("Failed to save date: " & ex.Message)
        End Try
    End Sub

    Private Sub WOAdgv_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WOAdgv.CellEnter
        Try
            mysig.appendppNewKittingStatus(WOAdgv.CurrentRow.Cells("Production Order").Value)
        Catch ex As Exception

        End Try
        Try
            btnUpdateStatus.Text = "Update Status For " & WOAdgv.CurrentRow.Cells("Production Order").Value
            Me.WorkOrderKittingStatusTableAdapter.Fill(Me.DataSetPlanning.WorkOrderKittingStatus, WOAdgv.CurrentRow.Cells("Production Order").Value)
        Catch ex As Exception

        End Try
        updateChart()

    End Sub

    Public Sub Workordershortage()
        Dim workordercolumn As Integer = -1
        Dim kitstatus As Integer = -1
        Dim Partshortage As Integer = -1
        ' Identify the relevant column indices
        For Each column As DataGridViewColumn In WOAdgv.Columns
            If column.HeaderText.ToUpper() = "PRODUCTION ORDER" Then
                workordercolumn = column.Index
            ElseIf column.HeaderText.ToUpper() = "KITTINGSTATUS" Then
                kitstatus = column.Index
            ElseIf column.HeaderText.ToUpper() = "PARTSHORTAGE" Then
                Partshortage = column.Index
            End If
        Next

        For Each row As DataGridViewRow In WOAdgv.Rows
            Dim cellvalue = row.Cells(kitstatus).Value

            If If(IsDBNull(row.Cells(kitstatus).Value), String.Empty, row.Cells(kitstatus).Value) <> "Moved" Then
                row.Cells(Partshortage).Value = "Check Part Shortages"

                If TypeOf row.Cells(Partshortage) Is DataGridViewLinkCell Then
                    Dim linkcell As DataGridViewLinkCell = CType(row.Cells(Partshortage), DataGridViewLinkCell)
                    linkcell.Value = "Check Part Shortages"
                End If
            Else
                row.Cells(Partshortage).Value = Nothing
            End If
        Next
    End Sub

    Private Sub btnUpdateStatus_Click(sender As Object, e As EventArgs) Handles btnUpdateStatus.Click

        Try
            savedate()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        txtUpdatedBy.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"

    End Sub

    Sub savedate()
        Try
            WorkOrderKittingStatusBindingSource.EndEdit()
            WorkOrderKittingStatusTableAdapter.Update(Me.DataSetPlanning.WorkOrderKittingStatus)
            Me.WorkOrderKittingStatusTableAdapter.Fill(Me.DataSetPlanning.WorkOrderKittingStatus, WOAdgv.CurrentRow.Cells("Production Order").Value)
            Label6.Text = CountRowsWithoutKittingStartDate()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub ExportToExcel(advancedDataGridView As AdvancedDataGridView)
        Me.Cursor = Cursors.WaitCursor
        Dim excelApp As Microsoft.Office.Interop.Excel.Application = New Microsoft.Office.Interop.Excel.Application()
        Dim workBook As Microsoft.Office.Interop.Excel.Workbook = excelApp.Workbooks.Add(Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet)
        Dim workSheet As Microsoft.Office.Interop.Excel.Worksheet = CType(workBook.Sheets(1), Microsoft.Office.Interop.Excel.Worksheet)

        ' Export only visible columns, in the same left-to-right order shown on screen (DisplayIndex),
        ' not the underlying collection order - otherwise hidden columns leak in and the order drifts
        ' from what the user actually arranged via ArrangeColumns.
        Dim visibleColumns = advancedDataGridView.Columns.Cast(Of DataGridViewColumn)() _
            .Where(Function(c) c.Visible) _
            .OrderBy(Function(c) c.DisplayIndex) _
            .ToList()

        For col As Integer = 0 To visibleColumns.Count - 1
            workSheet.Cells(1, col + 1) = visibleColumns(col).HeaderText
        Next
        For row As Integer = 0 To advancedDataGridView.Rows.Count - 1
            For col As Integer = 0 To visibleColumns.Count - 1
                workSheet.Cells(row + 2, col + 1) = advancedDataGridView.Rows(row).Cells(visibleColumns(col).Index).Value?.ToString()
            Next
        Next
        workSheet.Columns.AutoFit()
        excelApp.Visible = True
        Me.Cursor = Cursors.Default
        Marshal.ReleaseComObject(workSheet)
        Marshal.ReleaseComObject(workBook)
        Marshal.ReleaseComObject(excelApp)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        ExportToExcel(WOAdgv)
    End Sub

    Private Sub cmbLine_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLine.SelectedIndexChanged
        txtUpdatedBy.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
        If cmbLine.Text = "Not Required" Then
            cmbKittingStatus.Text = "Moved"
        End If
    End Sub

    Private Sub cmbKittingStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKittingStatus.SelectedIndexChanged
        txtStatus.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
    End Sub

    Private Sub WOAdgv_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles WOAdgv.DataBindingComplete
        updateChart()
    End Sub

    Public Sub updateChart()
        TabControl1.TabPages(0).Controls.Clear()
        Dim barChart As New DataVisualization.Charting.Chart()
        barChart.Dock = DockStyle.Fill
        Dim chartArea As New ChartArea("ChartArea")
        barChart.ChartAreas.Add(chartArea)
        chartArea.AxisX.MajorGrid.LineColor = Color.Transparent
        chartArea.AxisY.MajorGrid.LineColor = Color.Transparent
        Dim series As New Series("Kitting Status Count")
        series.ChartType = SeriesChartType.Bar
        barChart.Series.Add(series)
        Dim colors As Dictionary(Of String, Color) = New Dictionary(Of String, Color) From {
            {"Moved", Color.SteelBlue},
            {"Under Progress", Color.Green},
            {"Need To Start", Color.Orange},
            {"Ready With Official Shortage", Color.Red},
            {"Ready-Yet To Pick From Production", Color.Purple},
            {"Unknown", Color.Gray},
            {"Total Plan", Color.Cyan}
        }
        Dim statusCounts As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
        statusCounts.Add("Total Plan", 0)
        For Each row As DataGridViewRow In WOAdgv.Rows
            If Not row.IsNewRow Then
                Dim kittingStatus As String = If(IsDBNull(row.Cells("KittingStatus").Value) OrElse String.IsNullOrWhiteSpace(row.Cells("KittingStatus").Value?.ToString()), "Unknown", row.Cells("KittingStatus").Value.ToString())
                If statusCounts.ContainsKey(kittingStatus) Then
                    statusCounts(kittingStatus) += 1
                Else
                    statusCounts(kittingStatus) = 1
                End If
            End If
        Next
        Dim totalSum As Integer = 0
        For Each kvp As KeyValuePair(Of String, Integer) In statusCounts
            totalSum += kvp.Value
        Next

        statusCounts("Total Plan") = totalSum
        For Each statusCount In statusCounts
            Dim xValue As String = statusCount.Key
            Dim yValue As Integer = statusCount.Value

            Dim pointIndex As Integer = series.Points.AddXY(xValue, yValue)
            If colors.ContainsKey(xValue) Then
                series.Points(pointIndex).Color = colors(xValue)
            Else
                series.Points(pointIndex).Color = Color.LightBlue
            End If
        Next
        chartArea.AxisY.Title = "Count"
        chartArea.AxisX.Title = "Kitting Status"
        chartArea.AxisX.Interval = 1
        series.IsValueShownAsLabel = True
        barChart.Titles.Add("Kitting Status Count Summary")
        TabControl1.TabPages(0).Controls.Add(barChart)
    End Sub
    Public Sub updateTrendChart()
        ' Clear the previous chart, if any
        TabControl1.TabPages(1).Controls.Clear()

        ' Create a new Chart object and set its Dock property
        Dim trendChart As New DataVisualization.Charting.Chart()
        trendChart.Dock = DockStyle.Fill

        ' Create a new ChartArea and add it to the chart
        Dim trendChartArea As New ChartArea("TrendChartArea")
        trendChart.ChartAreas.Add(trendChartArea)
        trendChartArea.AxisX.MajorGrid.LineColor = Color.Transparent
        trendChartArea.AxisY.MajorGrid.LineColor = Color.Transparent

        ' Create a new Series for the trend and set its chart type
        Dim trendSeries As New Series("Count Over Time")
        trendSeries.ChartType = SeriesChartType.Line
        trendSeries.BorderWidth = 3
        trendSeries.MarkerStyle = MarkerStyle.Circle
        trendSeries.MarkerSize = 6

        trendChart.Series.Add(trendSeries)

        ' Create a dictionary to store the counts by date
        Dim dateCounts As New Dictionary(Of Date, Integer)

        ' Loop through the DataGridView rows to collect the counts
        For Each row As DataGridViewRow In WOAdgv.Rows
            If Not row.IsNewRow Then
                If warehousecmb.Text <> "" Then
                    If (row.Cells("WareHouse").Value <> warehousecmb.Text) Then
                        Continue For
                    End If
                End If

                ' Check for the KitRequiredDateFromERM column value and parse it to a date
                Dim kitStartDateValue As Object = row.Cells("KitRequiredDateFromERM").Value
                If kitStartDateValue IsNot Nothing AndAlso IsDate(kitStartDateValue) Then
                    Dim kitStartDate As Date = CDate(kitStartDateValue).Date ' Get only the date part
                    If kitStartDate >= fromdate And kitStartDate <= todate Then

                        ' Increment the count for the specific date
                        If dateCounts.ContainsKey(kitStartDate) Then
                            dateCounts(kitStartDate) += 1
                        Else
                            dateCounts(kitStartDate) = 1
                        End If
                    End If
                End If
            End If
        Next

        ' Sort the dates in ascending order
        Dim sortedDates = dateCounts.Keys.OrderBy(Function(d) d).ToList()

        ' Add the date-wise counts to the series points
        For Each dv In sortedDates
            Dim count As Integer = dateCounts(dv)
            trendSeries.Points.AddXY(dv.ToString("yyyy-MM-dd"), count)
        Next

        ' Set chart area properties and titles
        trendChartArea.AxisY.Title = "Count"
        trendChartArea.AxisX.Title = "Kit Start Date"
        trendChartArea.AxisX.Interval = 1
        trendChartArea.AxisX.LabelStyle.Angle = -45 ' Rotate labels for better readability
        trendChartArea.AxisX.LabelStyle.Format = "yyyy-MM-dd" ' Date format for X-axis labels

        trendSeries.IsValueShownAsLabel = True
        trendChart.Titles.Add("Kitting Start Date Trend")

        ' Add the chart to the second tab page
        TabControl1.TabPages(1).Controls.Add(trendChart)
    End Sub

    Public Sub updatePlanVsActualChart()
        ' Clear the previous chart, if any
        TabControl1.TabPages(2).Controls.Clear()

        ' Create a new Chart object and set its Dock property
        Dim planVsActualChart As New DataVisualization.Charting.Chart()
        planVsActualChart.Dock = DockStyle.Fill

        ' Create a new ChartArea and add it to the chart
        Dim planVsActualChartArea As New ChartArea("PlanVsActualChartArea")
        planVsActualChart.ChartAreas.Add(planVsActualChartArea)
        planVsActualChartArea.AxisX.MajorGrid.LineColor = Color.Transparent
        planVsActualChartArea.AxisY.MajorGrid.LineColor = Color.Transparent

        ' Create two Series: one for Planned and one for Actual
        Dim actualSeries As New Series("Actual")
        actualSeries.ChartType = SeriesChartType.Column
        actualSeries.Color = Color.SteelBlue

        Dim plannedSeries As New Series("Planned")
        plannedSeries.ChartType = SeriesChartType.Column
        plannedSeries.Color = Color.Orange
        planVsActualChart.Series.Add(plannedSeries)
        planVsActualChart.Series.Add(actualSeries)


        ' Create dictionaries to store the actual and planned counts by date
        Dim actualCounts As New Dictionary(Of Date, Integer)
        Dim plannedCounts As New Dictionary(Of Date, Integer)

        ' Loop through the DataGridView rows to collect actual counts
        For Each row As DataGridViewRow In WOAdgv.Rows
            If Not row.IsNewRow AndAlso row.Cells("KittingStatus").Value IsNot Nothing AndAlso row.Cells("KittingStatus").Value.ToString() = "Moved" Then
                If warehousecmb.Text <> "" Then
                    If (row.Cells("WareHouse").Value <> warehousecmb.Text) Then
                        Continue For
                    End If
                End If
                ' Extract the date from the UpdatedBy column
                Dim updatedByValue As String = row.Cells("StatusUpdatedBy").Value?.ToString()
                If Not String.IsNullOrEmpty(updatedByValue) AndAlso updatedByValue.Contains("(") AndAlso updatedByValue.Contains(")") Then
                    Dim dateString As String = updatedByValue.Split("("c)(1).Split(")"c)(0)
                    Dim actualDate As Date
                    If Date.TryParse(dateString, actualDate) Then
                        actualDate = actualDate.Date ' Use only the date part
                        If actualDate >= fromdate And actualDate <= todate Then
                            If actualCounts.ContainsKey(actualDate) Then
                                actualCounts(actualDate) += 1
                            Else
                                actualCounts(actualDate) = 1
                            End If
                        End If
                        ' Increment the count for the actual date

                    End If
                End If
            End If
        Next

        ' Transfer planned count calculation logic from updateTrendChart to here
        ' Assuming 'KitRequiredDateFromERM' column is used to determine planned counts as in updateTrendChart
        For Each row As DataGridViewRow In WOAdgv.Rows
            If Not row.IsNewRow Then
                Dim kitStartDateValue As Object = row.Cells("KitRequiredDateFromERM").Value
                If kitStartDateValue IsNot Nothing AndAlso IsDate(kitStartDateValue) Then
                    If warehousecmb.Text <> "" Then
                        If (row.Cells("WareHouse").Value <> warehousecmb.Text) Then
                            Continue For
                        End If
                    End If
                    Dim kitStartDate As Date = CDate(kitStartDateValue).Date ' Get only the date part
                    If kitStartDate >= fromdate And kitStartDate <= todate Then
                        ' Increment the count for the specific date in planned counts
                        If plannedCounts.ContainsKey(kitStartDate) Then
                            plannedCounts(kitStartDate) += 1
                        Else
                            plannedCounts(kitStartDate) = 1
                        End If
                    End If
                End If
            End If
        Next

        ' Sort the dates in ascending order
        Dim allDates = actualCounts.Keys.Union(plannedCounts.Keys).OrderBy(Function(d) d).ToList()

        ' Add the counts to the series points
        For Each dv In allDates
            Dim actualCount As Integer = If(actualCounts.ContainsKey(dv), actualCounts(dv), 0)
            Dim plannedCount As Integer = If(plannedCounts.ContainsKey(dv), plannedCounts(dv), 0)
            actualSeries.Points.AddXY(dv.ToString("yyyy-MM-dd"), actualCount)
            plannedSeries.Points.AddXY(dv.ToString("yyyy-MM-dd"), plannedCount)
        Next

        ' Set chart area properties and titles
        planVsActualChartArea.AxisY.Title = "Count"
        planVsActualChartArea.AxisX.Title = "Date"
        planVsActualChartArea.AxisX.Interval = 1
        planVsActualChartArea.AxisX.LabelStyle.Angle = -45 ' Rotate labels for better readability
        planVsActualChartArea.AxisX.LabelStyle.Format = "yyyy-MM-dd" ' Date format for X-axis labels
        planVsActualChart.Legends.Add(New DataVisualization.Charting.Legend("Legend"))
        planVsActualChart.Legends("Legend").Docking = Docking.Top ' Adjust position as needed
        planVsActualChart.Legends("Legend").Alignment = StringAlignment.Center
        planVsActualChart.Legends("Legend").BackColor = Color.Transparent
        actualSeries.IsValueShownAsLabel = True
        plannedSeries.IsValueShownAsLabel = True
        actualSeries.ToolTip = "#VALY Actual on #VALX"
        plannedSeries.ToolTip = "#VALY Planned on #VALX"

        planVsActualChart.Titles.Add("Plan vs. Actual Moved Count")

        ' Add the chart to the third tab page
        TabControl1.TabPages(2).Controls.Add(planVsActualChart)
    End Sub

    Public Sub updateAgingChart()
        ' Clear the previous chart, if any
        TabControl1.TabPages(3).Controls.Clear()

        ' Create a new Chart object and set its Dock property
        Dim agingChart As New DataVisualization.Charting.Chart()
        agingChart.Dock = DockStyle.Fill

        ' Create a new ChartArea and add it to the chart
        Dim agingChartArea As New ChartArea("AgingChartArea")
        agingChart.ChartAreas.Add(agingChartArea)
        agingChartArea.AxisX.MajorGrid.LineColor = Color.Transparent
        agingChartArea.AxisY.MajorGrid.LineColor = Color.Transparent

        ' Create a Series for the aging chart and set its chart type
        Dim agingSeries As New Series("Aging Days Count")
        agingSeries.ChartType = SeriesChartType.Column
        agingSeries.Color = Color.Purple

        agingChart.Series.Add(agingSeries)

        ' Create a dictionary to store the aging counts by category
        Dim agingCounts As New Dictionary(Of String, Integer) From {
        {"1 Day", 0},
        {"2 Days", 0},
        {"3 Days", 0},
        {">3 Days", 0}
    }

        ' Loop through the DataGridView rows to collect aging counts
        For Each row As DataGridViewRow In WOAdgv.Rows
            If Not row.IsNewRow Then
                ' Check for the ReleasedDate and KittingStartDateERM column values and parse them to dates
                Dim releasedDateValue As Object = row.Cells("Released Date").Value
                Dim kitStartDateValue As Object = row.Cells("KitRequiredDateFromERM").Value
                If warehousecmb.Text <> "" Then
                    If (row.Cells("WareHouse").Value <> warehousecmb.Text) Then
                        Continue For
                    End If
                End If
                If (kitStartDateValue Is Nothing Or String.IsNullOrEmpty(kitStartDateValue.ToString)) AndAlso IsDate(releasedDateValue) AndAlso row.Cells("Order Status").Value.ToString() <> "Planned" Then
                    Dim releasedDate As Date = CDate(releasedDateValue).Date
                    Dim kitStartDate As Date = Now.Date

                    ' Calculate the number of days between the two dates
                    Dim daysDifference As Integer = (kitStartDate - releasedDate).Days

                    ' Classify and count based on the difference
                    Select Case daysDifference
                        Case 1
                            agingCounts("1 Day") += 1
                        Case 2
                            agingCounts("2 Days") += 1
                        Case 3
                            agingCounts("3 Days") += 1
                        Case Else
                            If daysDifference > 3 Then
                                agingCounts(">3 Days") += 1
                            End If
                    End Select
                End If
            End If
        Next

        ' Add the counts to the series points
        For Each agingCategory In agingCounts.Keys
            agingSeries.Points.AddXY(agingCategory, agingCounts(agingCategory))
        Next

        ' Set chart area properties and titles
        agingChartArea.AxisY.Title = "Count"
        agingChartArea.AxisX.Title = "Aging Days"
        agingChartArea.AxisX.Interval = 1
        agingSeries.IsValueShownAsLabel = True
        agingChart.Titles.Add("Aging from Released Date to Today")

        ' Add the chart to the fourth tab page
        TabControl1.TabPages(3).Controls.Add(agingChart)
    End Sub
    Public Sub updateAgingChartForKittingStartToMoved()
        ' Clear the previous chart, if any
        TabControl1.TabPages(4).Controls.Clear()
        ' Create a new Chart object and set its Dock property
        Dim agingChart As New DataVisualization.Charting.Chart()
        agingChart.Dock = DockStyle.Fill

        ' Create a new ChartArea and add it to the chart
        Dim agingChartArea As New ChartArea("AgingKittingToMovedChartArea")
        agingChart.ChartAreas.Add(agingChartArea)
        agingChartArea.AxisX.MajorGrid.LineColor = Color.Transparent
        agingChartArea.AxisY.MajorGrid.LineColor = Color.Transparent

        ' Create a Series for the aging chart and set its chart type
        Dim agingSeries As New Series("Aging Days Count (Kit Start to Moved)")
        agingSeries.ChartType = SeriesChartType.Column
        agingSeries.Color = Color.Green

        agingChart.Series.Add(agingSeries)

        ' Create a dictionary to store the aging counts by category
        Dim agingCounts As New Dictionary(Of String, Integer) From {
        {"1 Day", 0},
        {"2 Days", 0},
        {"3 Days", 0},
        {">3 Days", 0}
    }

        ' Loop through the DataGridView rows to collect aging counts
        For Each row As DataGridViewRow In WOAdgv.Rows
            If Not row.IsNewRow AndAlso row.Cells("KittingStatus").Value IsNot Nothing AndAlso
           row.Cells("KittingStatus").Value.ToString() <> "Moved" And row.Cells("Order Status").Value.ToString() <> "Planned" Then

                ' Check for the KitRequiredDateFromERM and StatusUpdatedBy column values and parse them to dates
                Dim kitStartDateValue As Object = row.Cells("KitRequiredDateFromERM").Value
                Dim statusUpdatedByValue As String = row.Cells("StatusUpdatedBy").Value?.ToString()
                If warehousecmb.Text <> "" Then
                    If (row.Cells("WareHouse").Value <> warehousecmb.Text) Then
                        Continue For
                    End If
                End If
                If kitStartDateValue IsNot Nothing AndAlso IsDate(kitStartDateValue) AndAlso
               Not String.IsNullOrEmpty(statusUpdatedByValue) AndAlso
               statusUpdatedByValue.Contains("(") AndAlso statusUpdatedByValue.Contains(")") Then

                    ' Extract the date from the StatusUpdatedBy column
                    'Dim dateString As String = statusUpdatedByValue.Split("("c)(1).Split(")"c)(0)
                    Dim dateString As Date = Today
                    Dim updatedDate As Date
                    If Date.TryParse(dateString, updatedDate) Then
                        updatedDate = updatedDate.Date ' Use only the date part
                        Dim kitStartDate As Date = CDate(kitStartDateValue).Date

                        ' Calculate the number of days between the two dates
                        Dim daysDifference As Integer = (updatedDate - kitStartDate).Days

                        ' Classify and count based on the difference
                        Select Case daysDifference
                            Case 1
                                agingCounts("1 Day") += 1
                            Case 2
                                agingCounts("2 Days") += 1
                            Case 3
                                agingCounts("3 Days") += 1
                            Case Else
                                If daysDifference > 3 Then
                                    agingCounts(">3 Days") += 1
                                End If
                        End Select
                    End If
                End If
            End If
        Next

        ' Add the counts to the series points
        For Each agingCategory In agingCounts.Keys
            agingSeries.Points.AddXY(agingCategory, agingCounts(agingCategory))
        Next

        ' Set chart area properties and titles
        agingChartArea.AxisY.Title = "Count"
        agingChartArea.AxisX.Title = "Aging Days"
        agingChartArea.AxisX.Interval = 1
        agingSeries.IsValueShownAsLabel = True
        agingChart.Titles.Add("Aging from Kit Start Date to Status Updated Date (Moved)")

        ' Add the chart to the fifth tab page
        TabControl1.TabPages(4).Controls.Add(agingChart)
    End Sub


    Public Function CountRowsWithoutKittingStartDate() As Integer
        Dim dataTable As System.Data.DataTable = CType(WOAdgv.DataSource, System.Data.DataTable)
        Dim noKittingStartDateCount As Integer = dataTable.AsEnumerable().
        Count(Function(row) (IsDBNull(row("KitRequiredDateFromERM")) OrElse String.IsNullOrWhiteSpace(row("KitRequiredDateFromERM").ToString())) And (row("Order Status") <> "Planned") And (row("WareHouse") = "EFG" Or row("WareHouse") = "EWP"))
        Return noKittingStartDateCount
    End Function
    Public Function CountRowsWithoutKittingStartDateEFG() As Integer
        Dim dataTable As System.Data.DataTable = CType(WOAdgv.DataSource, System.Data.DataTable)
        Dim noKittingStartDateCount As Integer = dataTable.AsEnumerable().
        Count(Function(row) (IsDBNull(row("KitRequiredDateFromERM")) OrElse String.IsNullOrWhiteSpace(row("KitRequiredDateFromERM").ToString())) And row("WareHouse") = "EFG" And row("Order Status") <> "Planned")
        Return noKittingStartDateCount
    End Function
    Public Function CountRowsWithoutKittingStartDateEWP() As Integer
        Dim dataTable As System.Data.DataTable = CType(WOAdgv.DataSource, System.Data.DataTable)
        Dim noKittingStartDateCount As Integer = dataTable.AsEnumerable().
        Count(Function(row) (IsDBNull(row("KitRequiredDateFromERM")) OrElse String.IsNullOrWhiteSpace(row("KitRequiredDateFromERM").ToString())) And row("WareHouse") = "EWP" And row("Order Status") <> "Planned")
        Return noKittingStartDateCount
    End Function

    Private Sub BtnRefesh_Click(sender As Object, e As EventArgs) Handles BtnRefesh.Click
        loadData()
        Workordershortage()
    End Sub

    Private Sub WOAdgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles WOAdgv.CellFormatting
        If WOAdgv.Columns(e.ColumnIndex).Name = "KitRequiredDateFromERM" Then
            e.CellStyle.BackColor = Color.LightBlue ' Set background color for KitRequiredDateFromERM
        ElseIf WOAdgv.Columns(e.ColumnIndex).Name = "Line" Then
            e.CellStyle.BackColor = Color.LightBlue ' Set background color for Line
        ElseIf WOAdgv.Columns(e.ColumnIndex).Name = "KittingStatus" Then
            e.CellStyle.BackColor = Color.LightGray ' Set background color for KittingStatus
        End If
    End Sub

    Private Sub WOAdgv_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles WOAdgv.CellContentClick
        If e.ColumnIndex = WOAdgv.Columns("PartShortage").Index AndAlso e.ColumnIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = WOAdgv.Rows(e.RowIndex)
            Dim PartNumber As String = selectedRow.Cells("Item").Value.ToString()
            Dim reprotPath As String = String.Format("http://ctmdb/reports/report/EMS/Production/FG%20Item%20Wise%20Part%20Shortage?FGITem={0}&rs:ParameterLanguage =", PartNumber)
            Process.Start(reprotPath)
        End If
    End Sub

    Public Function getpartshortagecolumndata()

        Dim partnumberlist As New List(Of String)

        For Each row As DataGridViewRow In WOAdgv.Rows

            If Not row.IsNewRow Then

                Dim cellvalue As Object = row.Cells(25).Value

                Dim partnumber As Object = row.Cells(6).Value

                If cellvalue IsNot Nothing AndAlso Not IsDBNull(cellvalue) AndAlso cellvalue.ToString().Trim() <> "" Then

                    partnumberlist.Add(partnumber)
                End If

            End If


        Next
        Return partnumberlist
    End Function
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim a As List(Of String) = mysig.IsFGhaveshortages(getpartshortagecolumndata())


        For Each row As DataGridViewRow In WOAdgv.Rows
            Dim cellvalue = row.Cells(25).Value

            Dim partnumbervalue = row.Cells(6).Value()

            If If(IsDBNull(row.Cells(23).Value), String.Empty, row.Cells(23).Value) <> "Moved" Then

                'Dim a As Integer = mysig.IsFGhaveshortages(partnumbervalue)

                If a.Contains(partnumbervalue) Then
                    row.Cells(25).Style.BackColor = Color.Green
                Else
                    row.Cells(25).Style.BackColor = Color.OrangeRed
                End If

                row.Cells(25).Value = "Check Part Shortages"

                If TypeOf row.Cells(25) Is DataGridViewLinkCell Then
                    Dim linkcell As DataGridViewLinkCell = CType(row.Cells(25), DataGridViewLinkCell)
                    linkcell.Value = "Check Part Shortages"
                End If
            Else
                row.Cells(25).Value = Nothing
            End If
        Next


    End Sub

    Private Sub FromDP_ValueChanged(sender As Object, e As EventArgs) Handles FromDP.ValueChanged
        fromdate = FromDP.Value
        updateChart()
        updateTrendChart()
        updatePlanVsActualChart()
        updateAgingChart()
        updateAgingChartForKittingStartToMoved()
        updateMonthlyPlanVsActualChart()
    End Sub

    Private Sub ToDP_ValueChanged(sender As Object, e As EventArgs) Handles ToDP.ValueChanged
        todate = ToDP.Value
        updateChart()
        updateTrendChart()
        updatePlanVsActualChart()
        updateAgingChart()
        updateAgingChartForKittingStartToMoved()
        updateMonthlyPlanVsActualChart()
    End Sub

    Private Sub warehousecmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles warehousecmb.SelectedIndexChanged
        updateChart()
        updateTrendChart()
        updatePlanVsActualChart()
        updateAgingChart()
        updateAgingChartForKittingStartToMoved()
        updateMonthlyPlanVsActualChart()
    End Sub
    Public Sub updateMonthlyPlanVsActualChart()

        Dim dt As New System.Data.DataTable
        dt = mysig.GetWorkOrderKittingKPI()
        ' Clear previous chart
        TabControl1.TabPages(5).Controls.Clear()

        ' Chart setup
        Dim chart As New DataVisualization.Charting.Chart()
        chart.Dock = DockStyle.Fill

        Dim chartArea As New ChartArea("MonthlyPlanVsActual")
        chart.ChartAreas.Add(chartArea)
        chartArea.AxisX.MajorGrid.LineColor = Color.Transparent
        chartArea.AxisY.MajorGrid.LineColor = Color.Transparent

        ' Series for Planned and Actual
        Dim actualSeries As New Series("Actual") With {
        .ChartType = SeriesChartType.Column,
        .Color = Color.SteelBlue,
        .IsValueShownAsLabel = True,
        .ToolTip = "#VALY Actual in #VALX"
    }

        Dim plannedSeries As New Series("Planned") With {
        .ChartType = SeriesChartType.Column,
        .Color = Color.Orange,
        .IsValueShownAsLabel = True,
        .ToolTip = "#VALY Planned in #VALX"
    }

        chart.Series.Add(plannedSeries)
        chart.Series.Add(actualSeries)

        ' Dictionaries to hold counts per month
        Dim plannedCounts As New Dictionary(Of String, Integer)
        Dim actualCounts As New Dictionary(Of String, Integer)

        ' Loop through rows in the DataTable
        For Each row As DataRow In dt.Rows
            ' === Planned: KitStartDateERM ===
            If Not IsDBNull(row("KitStartDateERM")) Then
                Dim plannedDate As Date = CDate(row("KitStartDateERM"))
                If plannedDate >= fromdate AndAlso plannedDate <= todate Then
                    Dim monthKey As String = plannedDate.ToString("MMM-yyyy")
                    If plannedCounts.ContainsKey(monthKey) Then
                        plannedCounts(monthKey) += 1
                    Else
                        plannedCounts(monthKey) = 1
                    End If
                End If
            End If

            ' === Actual: From StatusUpdatedBy when KittingStatus = 'Moved' ===
            If row("KittingStatus")?.ToString().ToLower() = "moved" AndAlso Not IsDBNull(row("StatusUpdatedBy")) Then
                Dim statusUpdatedBy As String = row("StatusUpdatedBy").ToString()
                If statusUpdatedBy.Contains("("c) AndAlso statusUpdatedBy.Contains(")"c) Then
                    Dim dateString As String = statusUpdatedBy.Split("("c)(1).Split(")"c)(0)
                    Dim actualDate As Date
                    If Date.TryParse(dateString, actualDate) Then
                        If actualDate >= fromdate AndAlso actualDate <= todate Then
                            Dim monthKey As String = actualDate.ToString("MMM-yyyy")
                            If actualCounts.ContainsKey(monthKey) Then
                                actualCounts(monthKey) += 1
                            Else
                                actualCounts(monthKey) = 1
                            End If
                        End If
                    End If
                End If
            End If
        Next

        ' Get all unique months and sort
        Dim allMonths = plannedCounts.Keys.Union(actualCounts.Keys) _
                        .OrderBy(Function(m) Date.ParseExact(m, "MMM-yyyy", Nothing)).ToList()

        ' Add points to chart
        For Each monthKey In allMonths
            plannedSeries.Points.AddXY(monthKey, If(plannedCounts.ContainsKey(monthKey), plannedCounts(monthKey), 0))
            actualSeries.Points.AddXY(monthKey, If(actualCounts.ContainsKey(monthKey), actualCounts(monthKey), 0))
        Next

        ' Axis settings
        chartArea.AxisY.Title = "Work Orders"
        chartArea.AxisX.Title = "Month"
        chartArea.AxisX.Interval = 1
        chartArea.AxisX.LabelStyle.Angle = -45

        ' Legend
        chart.Legends.Add(New DataVisualization.Charting.Legend("Legend") With {
        .Docking = Docking.Top,
        .Alignment = StringAlignment.Center,
        .BackColor = Color.Transparent
    })

        chart.Titles.Add("Monthly Plan vs Actual (Moved) Work Orders")

        ' Add chart to TabControl
        TabControl1.TabPages(5).Controls.Add(chart)
    End Sub

End Class