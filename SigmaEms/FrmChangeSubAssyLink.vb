Public Class FrmChangeSubAssyLink

    Dim mySig As New SigmaDataHandler

    Private Sub txtParentSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtParentSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtParentSerialNb.Text = UCase(txtParentSerialNb.Text)
            Me.LinkedSubAssySerialNbsTableAdapter.Fill(Me.DataSetPPC.LinkedSubAssySerialNbs, txtParentSerialNb.Text)
            txtParentSerialNb.Text = ""
        End If
    End Sub

    Private Sub FrmChangeSubAssyLink_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub FrmChangeSubAssyLink_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each col As DataGridViewColumn In LinkedSubAssySerialNbsDataGridView.Columns
            If Not col.Name = "colNewSlNb" Then
                col.ReadOnly = True
                col.DefaultCellStyle.BackColor = Color.LightGray
            End If
        Next
        If LinkedSubAssySerialNbsDataGridView.RowCount > 0 Then
            LinkedSubAssySerialNbsDataGridView.CurrentCell = LinkedSubAssySerialNbsDataGridView("colNewSlNb", 0)
        End If
        mySig.OpenConnection()
    End Sub

    Private Sub LinkedSubAssySerialNbsDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles LinkedSubAssySerialNbsDataGridView.CellEndEdit
        Dim saDgv As DataGridView = LinkedSubAssySerialNbsDataGridView
        Dim cleanedSerialNb As String = UCase(saDgv.CurrentRow.Cells("colNewSlNb").Value.ToString().Replace(vbCr, "").Replace(vbLf, "").Trim())
        saDgv.CurrentRow.Cells("colNewSlNb").Value = cleanedSerialNb

        If mySig.getProductCodeForASerialNb(saDgv.CurrentRow.Cells("colNewSlNb").Value) <> saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value Then
            MsgBox("Serial number '" & saDgv.CurrentRow.Cells("colNewSlNb").Value & "' does not belong to product code '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", MsgBoxStyle.Information)
            saDgv.CurrentRow.Cells("colNewSlNb").Value = ""
            Exit Sub
        End If

        If mySig.isSubAssySlNbAlreadyExist(saDgv.CurrentRow.Cells("colNewSlNb").Value) = True Then
            MsgBox("Serial number '" & saDgv.CurrentRow.Cells("colNewSlNb").Value & "' already linked", MsgBoxStyle.Information)
            saDgv.CurrentRow.Cells("colNewSlNb").Value = ""
            Exit Sub
        End If

        Dim wipStage As String = mySig.getWipStageForASerialNb(saDgv.CurrentRow.Cells("colNewSlNb").Value)
        If wipStage <> "Closed" Then
            MsgBox("Serial number '" & saDgv.CurrentRow.Cells("colNewSlNb").Value & "' is pending for " & wipStage, True)
            saDgv.CurrentRow.Cells("colNewSlNb").Value = ""
            Exit Sub
        End If

    End Sub

    Private Sub btnUpdateChanges_Click(sender As Object, e As EventArgs) Handles btnUpdateChanges.Click
        If LinkedSubAssySerialNbsDataGridView.RowCount = 0 Then Exit Sub

        Dim parentSlNb As String = LinkedSubAssySerialNbsDataGridView.CurrentRow.Cells("SerialNumber").Value
        Dim parentSlNbWipStage As String = mySig.getWipStageForASerialNb(parentSlNb)
        If parentSlNbWipStage = "Closed" Then
            MsgBox("Pack stage cleared for this parent serial number. Sub-assembly serial numbers cannot be changed", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Are you sure you want to change the serial numbers?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.No Then
            Exit Sub
        End If

        Dim changedSlNbs As Long = 0
        For Each row As DataGridViewRow In LinkedSubAssySerialNbsDataGridView.Rows
            Dim newSlNb As String = TryCast(row.Cells("colNewSlNb").Value, String)
            If newSlNb Is Nothing Then newSlNb = ""
            If newSlNb.Length > 0 Then
                If mySig.changeSubAssySlNb(CLng(row.Cells("WoOpSlNbSubAssyID").Value), row.Cells("colNewSlNb").Value) = 1 Then
                    changedSlNbs = changedSlNbs + 1
                End If
            End If
        Next
        Me.LinkedSubAssySerialNbsTableAdapter.Fill(Me.DataSetPPC.LinkedSubAssySerialNbs, parentSlNb)
        MsgBox(changedSlNbs & " serial number(s) changed", MsgBoxStyle.Information)
    End Sub

End Class