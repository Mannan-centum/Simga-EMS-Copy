Imports System.Data
Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class FrmFailureAnalysisforEmpID

    Dim sqlCmd As New SqlCommand

    Private Sub FrmFailureAnalysisforEmpID_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetMaster.EmployeeListForSkillMatrix' table. You can move, or remove it, as needed.
        Me.EmployeeListForSkillMatrixTableAdapter.Fill(Me.DataSetMaster.EmployeeListForSkillMatrix)

        EmployeelistComboBox.SelectedIndex = -1
        cmbProducts.SelectedIndex = -1
        cmbWorkOrder.SelectedIndex = -1
        cmbStage.SelectedIndex = -1
        rb2.Checked = True

        Chart1.Legends("Legend1").Enabled = False
        With Chart1
            .BackColor = Color.FloralWhite
            .BorderSkin.SkinStyle = BorderSkinStyle.Emboss
            .BorderlineColor = Color.Maroon
            .BorderlineWidth = 1
            .BorderlineDashStyle = ChartDashStyle.Solid
        End With
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()

        'txtFromDate.Text = Format(Now.AddDays(-1), "dd-MMM-yyyy")
        'txtToDate.Text = Format(Now, "dd-MMM-yyyy")
        cmbShift.SelectedIndex = 0
    End Sub

    Private Sub EmployeelistComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles EmployeelistComboBox.SelectedIndexChanged
        If EmployeelistComboBox.SelectedIndex = -1 Then Exit Sub
        Me.ProductsListTableAdapter.Fill(Me.DataSetReports.ProductsList, "%")
        Me.WorkOrderNosListTableAdapter.Fill(Me.DataSetReports.WorkOrderNosList, cmbProducts.SelectedValue)
        Me.WorkOrderStagesListTableAdapter.Fill(Me.DataSetReports.WorkOrderStagesList, cmbWorkOrder.SelectedValue, cmbProducts.SelectedValue)
    End Sub

    Private Sub cmbProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProducts.SelectedIndexChanged
        If cmbProducts.SelectedIndex = -1 Then Exit Sub
        Me.WorkOrderNosListTableAdapter.Fill(Me.DataSetReports.WorkOrderNosList, cmbProducts.SelectedValue)
        Me.WorkOrderStagesListTableAdapter.Fill(Me.DataSetReports.WorkOrderStagesList, cmbWorkOrder.SelectedValue, cmbProducts.SelectedValue)
    End Sub

    Private Sub cmbWorkOrder_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbWorkOrder.SelectedIndexChanged
        If cmbWorkOrder.SelectedIndex = -1 Then Exit Sub
        Me.WorkOrderStagesListTableAdapter.Fill(Me.DataSetReports.WorkOrderStagesList, cmbWorkOrder.SelectedValue, cmbProducts.SelectedValue)
    End Sub

    Private Sub btnQuery_Click(sender As Object, e As EventArgs) Handles btnQuery.Click
        dgvQuery.DataSource = Nothing
        dgvQuery.Columns.Clear()

        dgvYield.DataSource = Nothing
        dgvYield.Columns.Clear()

        Chart1.Titles.Clear()
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Application.DoEvents()

        runQuery()
        updateYieldData()
    End Sub

    Private Sub updateYieldData()
        Application.DoEvents()
        Dim sqlConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
        Dim cmdTxt As String = "EmpFailureAnalysisYieldData"
        If chkShowDetails.Checked = True Then
            cmdTxt = "EmpFailureAnalysisYieldDataWithDetails"
        End If

        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.Connection = sqlConn
        sqlCmd.CommandText = cmdTxt
        sqlCmd.Parameters.Clear()
        sqlConn.Open()

        sqlCmd.Parameters.AddWithValue("@Emp", EmployeelistComboBox.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@ProductCode", cmbProducts.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@WorkOrderNumber", cmbWorkOrder.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@Stage", cmbStage.SelectedValue)
        If txtFromDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate("2016-01-01"), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        End If
        If txtToDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(CDate(txtToDate.Text), "yyyy-MM-dd") & " " & txtTimeTo.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(Now, "yyyy-MM-dd") & " " & txtTimeTo.Text))
        End If

        Dim da As New SqlDataAdapter(sqlCmd)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvYield.DataSource = dt
        sqlConn.Close()

        dgvYield.Columns("FirstPassYield").DefaultCellStyle.Format = "P"
        dgvYield.Columns("FinalYield").DefaultCellStyle.Format = "P"

        For Each col As DataGridViewColumn In dgvYield.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        Next

    End Sub

    Private Sub runQuery()


        Dim sqlConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
        Dim cmdTxt As String = ""

        Dim checkedRb As RadioButton = GroupBox1.Controls.OfType(Of RadioButton).FirstOrDefault(Function(r) r.Checked = True)
        Dim checkedOption As Integer = CInt(Replace(checkedRb.Name, "rb", ""))
        Select Case checkedOption
            Case 1
                If chkShowDetails.Checked = True Then
                    cmdTxt = "EmpFailureAnalysisByLocationWithDetails"
                Else
                    cmdTxt = "EmpFailureAnalysisByLocation"
                End If
            Case 2
                If chkShowDetails.Checked = True Then
                    cmdTxt = "EmpFailureAnalysisByDefectCodeWithDetails"
                Else
                    cmdTxt = "EmpFailureAnalysisByDefectCode"
                End If
            Case 3
                If chkShowDetails.Checked = True Then
                    cmdTxt = "EmpFailureAnalysisByLocationAndDefectCodeWithDetails"
                Else
                    cmdTxt = "EmpFailureAnalysisByLocationAndDefectCode"
                End If
        End Select

        If chkViewSerialNbDetails.Checked = True Then
            cmdTxt = "EmpFailureAnalysisSerialNumberDetails"
        End If

        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.Connection = sqlConn
        sqlCmd.CommandText = cmdTxt
        sqlCmd.CommandTimeout = 300
        sqlCmd.Parameters.Clear()
        sqlConn.Open()

        sqlCmd.Parameters.AddWithValue("@Emp", EmployeelistComboBox.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@ProductCode", cmbProducts.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@WorkOrderNumber", cmbWorkOrder.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@Stage", cmbStage.SelectedValue)
        If txtFromDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate("2016-01-01"), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        End If
        If txtToDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(CDate(txtToDate.Text), "yyyy-MM-dd") & " " & txtTimeTo.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(Now, "yyyy-MM-dd") & " " & txtTimeTo.Text))
        End If

        Dim da As New SqlDataAdapter(sqlCmd)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvQuery.DataSource = dt
        sqlConn.Close()

        For Each col As DataGridViewColumn In dgvQuery.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        Next

        Dim xList As New List(Of String)
        Dim yList As New List(Of Long)
        For Each row As DataGridViewRow In dgvQuery.Rows
            If IsDBNull(row.Cells(dgvQuery.ColumnCount - 2).Value) Then
                xList.Add("")
            Else
                xList.Add(row.Cells(dgvQuery.ColumnCount - 2).Value)
            End If
            yList.Add(row.Cells(dgvQuery.ColumnCount - 1).Value)
            If yList.Count = 6 Then Exit For 'show only top 6
        Next

        Chart1.Titles.Clear()
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Dim chartAreaName As String = "c1"
        Chart1.ChartAreas.Add(chartAreaName)
        Dim seriesName As String = chartAreaName & "_s"
        Chart1.Series.Add(seriesName)

        With Chart1.Series(seriesName)
            .ChartArea = chartAreaName
            .ChartType = DataVisualization.Charting.SeriesChartType.Column
            .Color = Color.Blue
            .Points.DataBindXY(xList, yList)
        End With

    End Sub


    Private Sub cmbShift_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbShift.SelectedIndexChanged
        Select Case cmbShift.Text
            Case "(All)"
                txtTimeFrom.Text = "12:00 AM"
                txtTimeTo.Text = "11:59 PM"
            Case "First"
                txtTimeFrom.Text = "06:00 AM"
                txtTimeTo.Text = "02:00 PM"
            Case "Second"
                txtTimeFrom.Text = "02:00 PM"
                txtTimeTo.Text = "10:00 PM"
            Case "Night"
                txtTimeFrom.Text = "10:00 PM"
                txtTimeTo.Text = "06:00 AM"
        End Select
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        exportYieldData()
        exportQueryData()
    End Sub

    Private Sub exportYieldData()
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\Yield.txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In dgvYield.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.DataPropertyName.ToString & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In dgvYield.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In dgvYield.Columns
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).Value.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next

        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
    End Sub

    Private Sub exportQueryData()
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\Defect Details.txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In dgvQuery.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.DataPropertyName.ToString & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In dgvQuery.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In dgvQuery.Columns
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).Value.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next

        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
    End Sub


    Private Sub DateTimePickerFromDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerFromDate.ValueChanged
        txtFromDate.Text = Format(DateTimePickerFromDate.Value, "dd-MMM-yyyy")
    End Sub

    Private Sub DateTimePickerToDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerToDate.ValueChanged
        txtToDate.Text = Format(DateTimePickerToDate.Value, "dd-MMM-yyyy")
    End Sub

End Class