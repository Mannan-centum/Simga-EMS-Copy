Imports System.Data
Imports System.Data.SqlClient

Public Class FrmReports

    Dim filterTxt As String = ""
    Dim prmDic As New Dictionary(Of String, String)
    Dim sqlCmd As New SqlCommand

    Private Sub btnLoadReport_Click(sender As Object, e As EventArgs) Handles btnLoadReport.Click
        Dim row As DataGridViewRow = ESig_StoredProcedureListForReportsDataGridView.CurrentRow
        Logger.WriteEntry("Loading '" & row.Cells("spName").Value & "'...")
        dgvReport.DataSource = Nothing
        clearFilters()
        statusLabel.Text = "Loading..."
        Application.DoEvents()

        sqlCmd.Parameters.Clear()
        sqlCmd.CommandTimeout = 180
        For Each kvp As KeyValuePair(Of String, String) In prmDic
            Select Case kvp.Key
                Case "@RETURN_VALUE"
                    'ignore
                Case "@FromDate"
                    sqlCmd.Parameters.AddWithValue("@FromDate", dtpFromDate.Value.Date)
                Case "@ToDate"
                    sqlCmd.Parameters.AddWithValue("@ToDate", dtpToDate.Value.Date)
                Case Else
            End Select
        Next

        Dim da As New SqlDataAdapter(sqlCmd)
        Dim dt As New DataTable

        If dgvParameters.Visible = True Then
            For Each prmCol As DataGridViewColumn In dgvParameters.Columns
                sqlCmd.Parameters.Add(New SqlParameter(prmCol.Name, ""))
            Next
            For Each prmRow As DataGridViewRow In dgvParameters.Rows
                For Each prmCol As DataGridViewColumn In dgvParameters.Columns
                    Dim prmValue As String = TryCast(prmRow.Cells(prmCol.Name).Value, String)
                    If prmValue Is Nothing Then prmValue = ""
                    If prmValue.Length > 0 Then
                        sqlCmd.Parameters(prmCol.Name).Value = prmValue
                    End If
                Next
                If Not prmRow.IsNewRow Then da.Fill(dt)
            Next
        Else
            Try
                da.Fill(dt)

            Catch ex As Exception
                MsgBox(ex.Message)
                Return
            End Try
        End If
        dgvReport.DataSource = dt

        Dim rowCount As Long = dgvReport.RowCount
        statusLabel.Text = "Completed. Row count: " & rowCount

        For Each col As DataGridViewColumn In dgvReport.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        Next

        Application.DoEvents()
        Logger.WriteEntry("Loading completed. Row count = " & rowCount)
    End Sub


    Private Sub FrmReports_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If dgvParameters.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.dgvParameters

            'get the clip board contents
            cli = My.Computer.Clipboard.GetText
            'split into lines based on CR / LF characters
            Dim LinesArray As String() = cli.Split(vbCrLf)
            'for each line
            For i As Integer = 0 To (UBound(LinesArray) - 1)
                dgv.Rows.Add()
                dgv(0, i).Value = LinesArray(i).Replace(vbLf, "")
            Next
        End If
    End Sub

    Private Sub FrmReports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Try
        Me.ESig_StoredProcedureListForReportsTableAdapter.Fill(Me.DataSetMaster.eSig_StoredProcedureListForReports)
        'Catch ex As Exception
        'End Try
        Me.KeyPreview = True 'enable key preview to handle CTRL-C and CTRL-V
        Me.AutoScroll = True

        Me.dtpFromDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpFromDate.Format = DateTimePickerFormat.Custom
        Me.dtpToDate.CustomFormat = "dd-MMM-yyyy"
        Me.dtpToDate.Format = DateTimePickerFormat.Custom
    End Sub

    Private Sub ESig_StoredProcedureListForReportsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ESig_StoredProcedureListForReportsDataGridView.CellEnter
        txtFilterStr.Text = ""
        dgvReport.DataSource = Nothing
        clearFilters()
        statusLabel.Text = ""
        Dim row As DataGridViewRow = ESig_StoredProcedureListForReportsDataGridView.CurrentRow
        Dim sqlConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString.Replace("SigmaEms", row.Cells("dbName").Value))
        Dim cmdTxt As String = "dbo." & row.Cells("spName").Value
        spNameLabel.Text = Replace(row.Cells("spName").Value, "_", " ").Replace("Report", "")

        'Dim sqlCmd As New SqlCommand
        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.Connection = sqlConn
        sqlCmd.CommandText = cmdTxt
        sqlConn.Open()

        Dim helpInfoCmdStr As String = ""
        Try
            helpInfoCmdStr = "SELECT OBJECT_DEFINITION (OBJECT_ID(N'" & cmdTxt & "'))"
            Dim helpInfoCmd As New SqlCommand(helpInfoCmdStr, sqlConn)
            helpInfoCmd.CommandType = CommandType.Text
            Dim helpInfo As String = helpInfoCmd.ExecuteScalar
            Dim startIndex As Integer = InStr(helpInfo, "/*help")
            Dim endIndex As Integer = InStr(helpInfo, "help*/")
            If startIndex <> 0 Then
                helpInfo = helpInfo.Substring(startIndex + 6, endIndex - startIndex - 8)
                txtFilterStr.Text = helpInfo
            End If
        Catch ex As Exception
            Logger.WriteException(ex.Message, "Error in executing '" & helpInfoCmdStr)
        End Try

        'Get the parameters defined for the stored procedure
        prmDic.Clear()
        SqlCommandBuilder.DeriveParameters(sqlCmd)
        For Each prm As SqlParameter In sqlCmd.Parameters
            prmDic.Add(prm.ParameterName, Replace(prm.ParameterName, "@", "").Replace("_", " "))
        Next
        sqlCmd.Parameters.Clear()

        LabelFromDate.Visible = False
        LabelToDate.Visible = False
        dtpFromDate.Visible = False
        dtpToDate.Visible = False
        dgvParameters.Visible = False
        dgvParameters.Columns.Clear()

        For Each kvp As KeyValuePair(Of String, String) In prmDic
            Select Case kvp.Key
                Case "@RETURN_VALUE"
                    'ignore
                Case "@FromDate"
                    LabelFromDate.Visible = True
                    dtpFromDate.Visible = True
                Case "@ToDate"
                    LabelToDate.Visible = True
                    dtpToDate.Visible = True
                Case Else
                    dgvParameters.Visible = True
                    dgvParameters.Columns.Add(kvp.Key, kvp.Value)
            End Select
        Next

        If dgvParameters.Visible = True Then
            For Each col As DataGridViewColumn In dgvParameters.Columns
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
            Next
        End If

        sqlConn.Close()
    End Sub

    Private Sub txtFilterRpts_TextChanged(sender As Object, e As EventArgs) Handles txtFilterRpts.TextChanged
        Dim bs As BindingSource = Me.ESig_StoredProcedureListForReportsBindingSource
        bs.Filter = "DisplayName LIKE '%" & txtFilterRpts.Text & "%'"
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Logger.WriteEntry("Exporting '" & spNameLabel.Text & "'...")
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & spNameLabel.Text & ".txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim rptTitleStr As String
            If dtpFromDate.Visible = True Then
                rptTitleStr = Trim(spNameLabel.Text.Replace("_", " ").Replace("Report", "").Replace("DR", "")) &
                                    vbTab & vbTab & "From" & vbTab & dtpFromDate.Value.Date & vbTab & "To" & vbTab & dtpToDate.Value.Date &
                                    Environment.NewLine & Environment.NewLine
            Else
                rptTitleStr = Trim(spNameLabel.Text.Replace("_", " ").Replace("Report", "").Replace("DR", "")) &
                                    vbTab & vbTab & "Date" & vbTab & Now &
                                    Environment.NewLine & Environment.NewLine
            End If
            Dim rptTitle As Byte() = New System.Text.UTF8Encoding(True).GetBytes(rptTitleStr)
            fs.Write(rptTitle, 0, rptTitle.Length)

            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In dgvReport.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.DataPropertyName.ToString & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In dgvReport.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In dgvReport.Columns
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).Value.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next
        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
        Logger.WriteEntry("Export completed. Rows exported = " & dgvReport.RowCount)
    End Sub

    Private Sub dgvReport_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvReport.CellEnter
        Dim col As DataGridViewColumn
        col = dgvReport.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.DataPropertyName.ToString
    End Sub

    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        Dim bs As New BindingSource
        bs.DataSource = Me.dgvReport.DataSource
        Dim dgv As DataGridView = Me.dgvReport
        If dgv.RowCount = 0 Then Exit Sub

        Dim col As DataGridViewColumn
        col = dgv.CurrentCell.OwningColumn

        If filterTxt.Length = 0 Then
            filterTxt = "("
        Else
            filterTxt = filterTxt & " AND ("
        End If

        Dim splitArr() As String = Split(txtFilter.Text, ";")
        For i = 0 To UBound(splitArr)
            If col.ValueType.ToString.Contains("String") Then
                filterTxt = filterTxt & col.DataPropertyName.ToString & " LIKE '%" & splitArr(i) & "%' OR "
            Else
                filterTxt = filterTxt & col.DataPropertyName.ToString & " = " & splitArr(i) & " OR "
            End If
        Next
        filterTxt = filterTxt.Remove(filterTxt.Length - 4) & ")"

        Logger.WriteEntry("Filter string => " & filterTxt)
        txtFilterStr.Text = "Filter Condition: " & filterTxt

        bs.Filter = filterTxt
        statusLabel.Text = "Row Count: " & dgv.RowCount
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        clearFilters()
    End Sub

    Private Sub clearFilters()
        Dim bs As New BindingSource
        bs.DataSource = Me.dgvReport.DataSource
        bs.RemoveFilter()
        filterTxt = ""
        txtFilter.Text = ""
        If txtFilterStr.Text.Contains("Filter Condition:") Then txtFilterStr.Text = ""
        statusLabel.Text = "Row Count: " & dgvReport.RowCount
        Me.Refresh()
    End Sub

    Private Sub txtFilter_Enter(sender As Object, e As EventArgs) Handles txtFilter.Enter
        statusLabel.Text = "Use semi colon (;) to filter a column based on OR condition"
    End Sub

    Private Sub HideSelectedColumnsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HideSelectedColumnsToolStripMenuItem.Click
        Dim dgv As DataGridView = dgvReport
        For Each _cell As DataGridViewCell In dgv.CurrentRow.Cells
            If _cell.Selected = True Then
                _cell.OwningColumn.Visible = False
            End If
        Next
    End Sub

    Private Sub UnhideAllColumnsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UnhideAllColumnsToolStripMenuItem.Click
        For Each col As DataGridViewColumn In dgvReport.Columns
            col.Visible = True
        Next
    End Sub

    Private Sub ESig_StoredProcedureListForReportsDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles ESig_StoredProcedureListForReportsDataGridView.DataError
        'Just handle data error event for the ESig_StoredProcedureListForReportsDataGridView to avoid error during filtering
        Logger.WriteEntry("DataGridView data error while filtering")
    End Sub

    Private Sub WIPAtaglanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WIPAtaglanceToolStripMenuItem.Click
        FrmWipAtAGlance.Close()
        FrmWipAtAGlance.Show()
    End Sub

    Private Sub ViewUnitLocationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewUnitLocationToolStripMenuItem.Click
        FrmViewUnitLocation.Close()
        FrmViewUnitLocation.Show()
    End Sub

    Private Sub FailureAnalysisToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FailureAnalysisToolStripMenuItem.Click
        'FrmFailureAnalysis.Close()
        'FrmFailureAnalysis.Show()
    End Sub

    Private Sub ProjectToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProjectToolStripMenuItem.Click
        FrmFailureAnalysis.Close()
        FrmFailureAnalysis.Show()
    End Sub

    Private Sub EmployeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EmployeeToolStripMenuItem.Click
        FrmFailureAnalysisforEmpID.Close()
        FrmFailureAnalysisforEmpID.Show()
    End Sub

    Private Sub G09ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles G09ToolStripMenuItem.Click
        FailureAnalysisG09.Close()
        FailureAnalysisG09.Show()
    End Sub

    Private Sub SerialNumberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SerialNumberToolStripMenuItem.Click
        FrmSerialNbFailureAnalysis.Close()
        FrmSerialNbFailureAnalysis.Show()
    End Sub

    Private Sub ViewUnitLocationArchiveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewUnitLocationArchiveToolStripMenuItem.Click
        FrmViewArchiveUnitLocation.Close()
        FrmViewArchiveUnitLocation.Show()
    End Sub

    Private Sub ElephantChart_Click(sender As Object, e As EventArgs) Handles ElephantChart.Click
        FormQualyphant.Close()
        FormQualyphant.Show()
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged

    End Sub

    Private Sub filterLabel_Click(sender As Object, e As EventArgs) Handles filterLabel.Click

    End Sub

    'Private Sub ViewUnitLocationArchiveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewUnitLocationArchiveToolStripMenuItem.Click
    '    View_Unit_Location_Archive.Close()
    '    View_Unit_Location_Archive.Show()
    'End Sub
End Class