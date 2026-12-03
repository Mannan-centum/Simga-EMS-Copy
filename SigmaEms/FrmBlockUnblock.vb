
Imports System.Linq
Imports System.Net.Mail
Imports System.Text
Imports ClosedXML.Excel

Public Class FrmBlockUnblock

    Dim mysig As New SigmaDataHandler

    Private Sub WorkOrderWipQtyDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs)

        Me.DataSetReports.WorkOrderWipStageSerialNbs.Columns("WipStage").MaxLength = 32422
    End Sub

    Private datatable As New DataTable

    Private Wodatatable As New DataTable

    Private Blockdatatable As New DataTable

    Private Unblockdatatable As New DataTable

    'Private GateEntryDatatable As New DataTable

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs)
        Getdata()
    End Sub

    Private Sub btncheckallrows_Click(sender As Object, e As EventArgs) Handles btncheckallrows.Click
        Dim currentTab As TabPage = TabControl1.SelectedTab

        If currentTab.Text = "Block" Then
            For Each row As DataGridViewRow In BlockGridview.Rows
                If row.Selected = True Then row.Cells("Checkblock").Value = True
            Next

            For Each row As DataGridViewRow In BlockGridview.Rows
                If row.Selected = False Then row.Cells("Checkblock").Value = False
            Next
        ElseIf currentTab.Text = "Unblock" Then
            For Each row As DataGridViewRow In unblockGridview.Rows
                If row.Selected = True Then row.Cells("Unblockcheck").Value = True
            Next

            For Each row As DataGridViewRow In unblockGridview.Rows
                If row.Selected = False Then row.Cells("Unblockcheck").Value = False
            Next
        ElseIf currentTab.Text = "Gate Entry Unblock" Then
            For Each row As DataGridViewRow In GateEntryDataGridView.Rows
                If row.Selected = True Then row.Cells("CheckGateEntry").Value = True
            Next

            For Each row As DataGridViewRow In GateEntryDataGridView.Rows
                If row.Selected = False Then row.Cells("CheckGateEntry").Value = False
            Next
        End If

    End Sub


    Private Sub Getdata()
        datatable.Clear()
        Wodatatable.Clear()
        Blockdatatable.Clear()
        Unblockdatatable.Clear()
        'GateEntryDatatable.Clear()

        mysig.FillWipstageQty(datatable, txtworkroder.Text)
        mysig.FillWorkorderData(Wodatatable, txtworkroder.Text)
        mysig.FillblockSerialNumber(Blockdatatable, txtworkroder.Text)
        mysig.FillUnblockSerialNumbers(Unblockdatatable, txtworkroder.Text)
        'mysig.FillGateEntrySerialNumbers(GateEntryDatatable)


        Wipstagegirdview.DataSource = Nothing
        WoDatagridview.DataSource = Nothing
        BlockGridview.DataSource = Nothing
        unblockGridview.DataSource = Nothing
        GateEntryDataGridView.DataSource = Nothing

        Wipstagegirdview.AutoGenerateColumns = False
        Wipstagegirdview.DataSource = datatable
        Wipstagegirdview.AllowUserToAddRows = False
        Wipstagegirdview.Columns("WipQty").DataPropertyName = "WipQty"
        Wipstagegirdview.Columns("Wipstage").DataPropertyName = "WipStage"


        WoDatagridview.DataSource = Wodatatable
        WoDatagridview.AllowUserToAddRows = False


        BlockGridview.AutoGenerateColumns = False
        BlockGridview.DataSource = Blockdatatable
        BlockGridview.AllowUserToAddRows = False
        BlockGridview.Columns("SerialNumber").DataPropertyName = "SerialNumber"
        BlockGridview.Columns("WIP").DataPropertyName = "WipStage"



        unblockGridview.AutoGenerateColumns = False
        unblockGridview.DataSource = Unblockdatatable
        unblockGridview.AllowUserToAddRows = False
        unblockGridview.Columns("blockedSerialNumber").DataPropertyName = "SerialNb"
        unblockGridview.Columns("blockedWipstage").DataPropertyName = "WIP"
        unblockGridview.Columns("Remarks").DataPropertyName = "Remarks"

        'mysig.FillUnblockSerialNumbers(Unblockdatatable, txtworkroder.Text)


        'mysig.FillGateEntrySerialNumbers(GateEntryDatatable)
        'GateEntryDataGridView.AutoGenerateColumns = False
        'GateEntryDataGridView.DataSource = GateEntryDatatable
        'GateEntryDataGridView.Columns("GateEntrySerialNumbers").DataPropertyName = "SerialNumber"
        'GateEntryDataGridView.Columns("SacnnedDateTime").DataPropertyName = "ScannedDateTime"

        Cmbwipstage.Items.Clear()
        Dim Operationslist As List(Of String) = mysig.GetWorkorderoperations(txtworkroder.Text)
        For Each operation In Operationslist
            Cmbwipstage.Items.Add(operation)
        Next
        Cmbwipstage.Items.Add("Closed")

        txtCurrentSmtLine.Text = mysig.GetSmtLineForWoNb(txtworkroder.Text)
        Dim curSelLine As String = mysig.GetSelectiveLineForWoNb(txtworkroder.Text)
        If cmbSelectiveLineWo.Items.Contains(curSelLine) Then
            cmbSelectiveLineWo.SelectedItem = curSelLine
        Else
            cmbSelectiveLineWo.SelectedIndex = -1   ' legacy multi-value: display blank, data untouched
        End If
    End Sub


    Private Sub clear()
        'txtblockfilter.Text = ""
        Cmbwipstage.Text = ""
        txtRemarks.Clear()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not currentUserDbRoles.Contains("Sig_BlockSns") Then
            MessageBox.Show("Your Not Authorized to Block SerialNumbers")
            Exit Sub
        End If

        Dim currentTab As TabPage = TabControl1.SelectedTab

        If currentTab.Text = "Block" Then
            If txtRemarks.Text = "" Then
                MessageBox.Show("Remarks is mandatory")
                Exit Sub
            End If

            If Cmbwipstage.Text <> "" Then
                If GetselectedserialNumbers(BlockGridview, "Checkblock", "SerialNumber") IsNot Nothing Then
                    mysig.AppendBlockedSerialNb(GetselectedserialNumbers(BlockGridview, "Checkblock", "SerialNumber"), Cmbwipstage.Text, txtRemarks.Text)
                    mysig.InsertBlockedUnblockedSN(GetselectedserialNumbers(BlockGridview, "Checkblock", "SerialNumber"), "BLOCK", currentUserName)
                    MessageBox.Show("SerialNumbers are blocked in " & Cmbwipstage.Text & " Stage")
                    Mailer(GetselectedserialNumbers(BlockGridview, "Checkblock", "SerialNumber"))
                    Getdata()
                    clear()
                    Exit Sub
                Else
                    MessageBox.Show("Select the Serial Numbers")
                    Exit Sub
                End If
            Else
                MessageBox.Show("Select a stage to block")
            End If
        Else
            MessageBox.Show("No tab is currently selected.")
        End If
    End Sub
    Public Sub Mailer(slNbsDic)
        Using mm As New MailMessage()
            Try
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                Dim recipients As String() = {"EMS-Quality@centumelectronics.com", "EMS-NPI@centumelectronics.com", "manojgr@centumelectronics.com", "anushahs@centumelectronics.com", "veenasr@centumelectronics.com", "sanjaynk@centumelectronics.com"}
                For Each mail In recipients
                    mm.To.Add(mail)
                Next
                mm.Bcc.Add("sigmasupport@centumelectronics.com")
                mm.Subject = "Serial Numbers Blocked In " & Cmbwipstage.Text

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<p>Remarks: " & txtRemarks.Text & "</p>")
                tableContent.AppendLine("<p>Blocked By (" & currentUserName & "-" & Environment.UserName & ")</p>")
                tableContent.AppendLine("<p>Blocked at- " & Date.Now & "</p>")
                tableContent.AppendLine("<table border='1'>")

                tableContent.AppendLine("<tr><th colspan='2'>SL Numbers</th></tr>")
                For Each key As String In slNbsDic
                    tableContent.AppendLine("<tr><td colspan='2'>" & key & "</td></tr>")
                Next

                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Dim smtp As New SmtpClient()
                smtp.Host = "automail.centum.in"
                smtp.UseDefaultCredentials = False
                smtp.Port = 25
                smtp.Send(mm)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub

    Public Sub FilteredDatatable(columnvalue As String)
        'Blockdatatable
        Dim filteredData = From row In Blockdatatable.AsEnumerable()
                           Where row.Field(Of String)("WipStage") = columnvalue
                           Select row
        If columnvalue IsNot Nothing Then
            If filteredData.Any() Then

                Dim filteredTable As DataTable = filteredData.CopyToDataTable()

                BlockGridview.DataSource = filteredTable
                BlockGridview.Columns("SerialNumber").DataPropertyName = "SerialNumber"
                BlockGridview.Columns("WIP").DataPropertyName = "WipStage"
            Else

                BlockGridview.DataSource = Blockdatatable
                BlockGridview.Columns("SerialNumber").DataPropertyName = "SerialNumber"
                BlockGridview.Columns("WIP").DataPropertyName = "WipStage"
            End If
        End If


    End Sub

    'Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)
    '    FilteredDatatable(txtblockfilter.Text)
    'End Sub


    Public Function GetselectedunblockSerialNumbers() As List(Of Tuple(Of String, String))
        Dim SerialNumberslist As New List(Of Tuple(Of String, String))()

        For Each row As DataGridViewRow In unblockGridview.Rows
            If Convert.ToBoolean(row.Cells("Unblockcheck").Value) Then
                Dim SerialNumber As String = row.Cells("blockedSerialNumber").Value.ToString()
                Dim Wipstage As String = row.Cells("blockedWipstage").Value.ToString()
                SerialNumberslist.Add(Tuple.Create(SerialNumber, Wipstage))
            End If
        Next
        Return SerialNumberslist
    End Function

    Public Function GetselectedserialNumbers(gridviewname As DataGridView, checkboxname As String, Serialnumbercol As String) As List(Of String)
        Dim checkedSerialNumbers As New List(Of String)

        For Each row As DataGridViewRow In gridviewname.Rows
            If Convert.ToBoolean(row.Cells(checkboxname).Value) Then
                Dim SerialNumber As String = row.Cells(Serialnumbercol).Value.ToString()
                checkedSerialNumbers.Add(SerialNumber)
            End If
        Next
        Return checkedSerialNumbers
    End Function

    Private Sub btnunblock_Click(sender As Object, e As EventArgs) Handles btnunblock.Click
        If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
            MessageBox.Show("Your Not Authorized to Unblock SerialNumbers")
            Exit Sub
        End If
        If MessageBox.Show("Are you sure you want to Unblock the Serial Numbers?", "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim currenttab As TabPage = TabControl1.SelectedTab
            If currenttab.Text = "Unblock" Then
                If GetselectedserialNumbers(unblockGridview, "Unblockcheck", "blockedSerialNumber") IsNot Nothing Then
                    'mysig.UnblockselectedSerialNumbers(GetselectedserialNumbers(unblockGridview, "Unblockcheck", "blockedSerialNumber"), "Unblock")
                    mysig.unblockstagewiseSerialNumbers(GetselectedunblockSerialNumbers())
                    mysig.InsertBlockedUnblockedSN(GetselectedserialNumbers(unblockGridview, "Unblockcheck", "blockedSerialNumber"), "UNBLOCK", currentUserName)
                    MessageBox.Show("Selected Serial Numbers are unblocked")
                    Getdata()
                    Exit Sub
                Else
                    MessageBox.Show("Select the Serial Numbers to unblock")
                End If
            Else
                MessageBox.Show("No tab is currently selected.")
            End If
        End If

    End Sub

    Private Sub GetgateentrySns()
        'mysig.FillGateEntrySerialNumbers(GateEntryDatatable)
        'GateEntryDataGridView.AutoGenerateColumns = False
        'GateEntryDataGridView.DataSource = GateEntryDatatable
        'GateEntryDataGridView.Columns("GateEntrySerialNumbers").DataPropertyName = "SerialNumber"
        'GateEntryDataGridView.Columns("SacnnedDateTime").DataPropertyName = "ScannedDateTime"
    End Sub

    Private Sub FrmBlockUnblock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetReports.TblFgBlockedSerialNumbers' table. You can move, or remove it, as needed.
        Me.TblFgBlockedSerialNumbersTableAdapter.Fill(Me.DataSetReports.TblFgBlockedSerialNumbers)

    End Sub

    'Private Sub btnGateentry_Click(sender As Object, e As EventArgs) Handles btnGateentry.Click

    '    If MessageBox.Show("Are you sure you want to Unblock the Serial Numbers?", "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
    '        Dim currenttab As TabPage = TabControl1.SelectedTab
    '        If currenttab.Text = "Gate Entry Unblock" Then
    '            If GetselectedserialNumbers(GateEntryDataGridView, "CheckGateEntry", "GateEntrySerialNumbers") IsNot Nothing Then
    '                mysig.UnblockselectedSerialNumbers(GetselectedserialNumbers(GateEntryDataGridView, "CheckGateEntry", "GateEntrySerialNumbers"), "Gate Entry Unblock")
    '                mysig.InsertBlockedUnblockedSN(GetselectedserialNumbers(GateEntryDataGridView, "CheckGateEntry", "GateEntrySerialNumbers"), "UNBLOCK", "E11996")
    '                MessageBox.Show("Selected Serial Numbers are unblocked")
    '                Getdata()
    '                Exit Sub
    '            Else
    '                MessageBox.Show("Select the Serial Numbers to unblock")
    '            End If
    '        Else
    '            MessageBox.Show("No tab is currently selected.")
    '        End If
    '    End If
    'End Sub


    Private Sub btngate_Click(sender As Object, e As EventArgs) Handles btngate.Click

        If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
            MessageBox.Show("Your Not Authorized to Unblock SerialNumbers")
            Exit Sub
        End If

        If MessageBox.Show("Are you sure you want to Unblock the Serial Numbers?", "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim currenttab As TabPage = TabControl1.SelectedTab
            If currenttab.Text = "Gate Entry Unblock" Then
                If GetselectedserialNumbers(GateEntryDataGridView, "CheckGateEntry", "GateEntrySerialNumbers") IsNot Nothing Then
                    mysig.UnblockselectedSerialNumbers(GetselectedserialNumbers(GateEntryDataGridView, "CheckGateEntry", "GateEntrySerialNumbers"), "Gate Entry Unblock")
                    mysig.InsertBlockedUnblockedSN(GetselectedserialNumbers(GateEntryDataGridView, "CheckGateEntry", "GateEntrySerialNumbers"), "UNBLOCK", currentUserName)
                    MessageBox.Show("Selected Serial Numbers are unblocked")
                    Me.TblFgBlockedSerialNumbersTableAdapter.Fill(Me.DataSetReports.TblFgBlockedSerialNumbers)
                    'Exit Sub
                Else
                    MessageBox.Show("Select the Serial Numbers to unblock")
                End If
            Else
                MessageBox.Show("No tab is currently selected.")
            End If
        End If
        Me.TblFgBlockedSerialNumbersTableAdapter.Fill(Me.DataSetReports.TblFgBlockedSerialNumbers)
    End Sub

    Private Sub Wipstagegirdview_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Wipstagegirdview.CellEnter
        'Wipstagegirdview

        Dim rowindex As Integer = Wipstagegirdview.CurrentCell.RowIndex

        Dim cellvalue As Object = Wipstagegirdview.Rows(rowindex).Cells(0).Value

        FilteredDatatable(cellvalue)

    End Sub

    Private Sub btnLoaddata_Click(sender As Object, e As EventArgs) Handles btnLoaddata.Click
        Getdata()
    End Sub

    Private Sub txtworkroder_KeyDown(sender As Object, e As KeyEventArgs) Handles txtworkroder.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True 'avoid the Windows ding
            Getdata()
        End If
    End Sub

    Private Sub btnbulkunblock_Click(sender As Object, e As EventArgs) Handles btnbulkunblock.Click
        If txtremark.Text = "" Then
            MessageBox.Show("Enter remarks before Unblock", "Enter Requried Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            txtfilepath.Text = openFileDialog.FileName
        End Using

        Dim serialNumber As New List(Of String)

        'Dim SerialNumberdic As New Dictionary(Of String)

        Try
            Cursor = Cursors.WaitCursor
            Using xLRows = New XLWorkbook(txtfilepath.Text).Worksheet(1).Rows()
                For Each xLRow In xLRows
                    serialNumber.Add(Convert.ToString(xLRow.Cell(1).Value))
                Next
            End Using
            If MessageBox.Show("Are you sure you want to Unblock the Serial Numbers?", "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Try
                    mysig.InsertBlockedUnblockedSN(serialNumber, "UNBLOCK", currentUserName, txtremark.Text)
                    mysig.UnblockBulkSerialNumbers(serialNumber)
                    'Mailer(serialNumber)
                    MsgBox("Unblocked Successfully")
                Catch ex As Exception
                    MessageBox.Show("Error in Unblocking ", ex.Message)
                End Try
            End If
        Catch ex As Exception
            MsgBox($"SL No{serialNumber}{vbLf}{ex.Message}")
        Finally
            'SigmaDataHandler.CloseConnection()
            txtfilepath.Clear()
            Cursor = Cursors.Default
            MsgBox("Done")
            Getdata()
        End Try
    End Sub

    Private Sub btnSelectWoSmtLines_Click(sender As Object, e As EventArgs) Handles btnSelectWoSmtLines.Click
        If txtworkroder.Text.Trim() = "" Then
            MessageBox.Show("Enter a work order number or serial number and click Load Data first.")
            Exit Sub
        End If
        Using picker As New MultiSelectDropdown()
            picker.Text = "Select SMT Line(s)"
            picker.StartPosition = FormStartPosition.CenterParent
            picker.AvailableOptions = New List(Of String) From {"Line-1", "Line-2", "Line-3", "Line-3_ASMPT", "Line-4", "Line-5"}
            picker.LoadOptions(txtCurrentSmtLine.Text.Replace(";", ","))   ' pre-tick current lines
            If picker.ShowDialog(Me) = DialogResult.OK Then
                txtCurrentSmtLine.Text = String.Join(";", picker.SelectedValues)   ' not saved until Update is clicked
            End If
        End Using
    End Sub

    Private Sub btnUpdateSmtLine_Click(sender As Object, e As EventArgs) Handles btnUpdateSmtLine.Click
        If Not (currentUserDbRoles.Contains("Sig_ReworkQualityApprover") OrElse currentUserDbRoles.Contains("Sig_Admin")) Then
            MessageBox.Show("You are not authorized to update the SMT Line")
            Exit Sub
        End If
        If txtworkroder.Text.Trim() = "" Then
            MessageBox.Show("Enter a work order number or serial number and click Load Data first.")
            Exit Sub
        End If

        Dim oldLines As String = mysig.GetSmtLineForWoNb(txtworkroder.Text)
        Dim newLines As String = txtCurrentSmtLine.Text.Trim()

        If MessageBox.Show("Update SMT Line for work order " & txtworkroder.Text & " from '" & oldLines & "' to '" & newLines & "'?",
                           "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            mysig.UpdateWorkOrderSmtLine(txtworkroder.Text, newLines)
            mysig.InsertBlockedUnblockedSN(New List(Of String) From {txtworkroder.Text}, "SMTLINE UPDATE", currentUserName, "SMTLine changed from '" & oldLines & "' to '" & newLines & "'")
            MessageBox.Show("SMT Line updated. Auto Sigma will re-process the blocked boards automatically within a few seconds (if it is running).")
            txtCurrentSmtLine.Text = mysig.GetSmtLineForWoNb(txtworkroder.Text)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Not (currentUserDbRoles.Contains("Sig_ReworkQualityApprover") OrElse currentUserDbRoles.Contains("Sig_Admin")) Then
            MessageBox.Show("You are not authorized to update the Selective Line")
            Exit Sub
        End If
        If txtworkroder.Text.Trim() = "" Then
            MessageBox.Show("Enter a work order number or serial number and click Load Data first.")
            Exit Sub
        End If

        Dim oldLines As String = mysig.GetSelectiveLineForWoNb(txtworkroder.Text)
        Dim newLines As String = cmbSelectiveLineWo.Text.Trim()

        If MessageBox.Show("Update Selective Line for work order " & txtworkroder.Text & " from '" & oldLines & "' to '" & newLines & "'?",
                           "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            mysig.UpdateWorkOrderSelectiveLine(txtworkroder.Text, newLines)
            mysig.InsertBlockedUnblockedSN(New List(Of String) From {txtworkroder.Text}, "SELECTIVELINE UPDATE", currentUserName, "SelectiveLine changed from '" & oldLines & "' to '" & newLines & "'")
            MessageBox.Show("Selective Line updated.")
            Dim refreshed As String = mysig.GetSelectiveLineForWoNb(txtworkroder.Text)
            If cmbSelectiveLineWo.Items.Contains(refreshed) Then
                cmbSelectiveLineWo.SelectedItem = refreshed
            Else
                cmbSelectiveLineWo.SelectedIndex = -1
            End If
        End If
    End Sub
End Class