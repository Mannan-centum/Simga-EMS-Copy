Public Class FrmFeeders

    Private Sub FeedersBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles FeedersBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.FeedersBindingSource.EndEdit()
        Me.FeedersTableAdapter.Update(Me.DataSetMaster.Feeders)
    End Sub

    Private Sub FrmFeeders_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FeedersTableAdapter.Fill(Me.DataSetMaster.Feeders)
    End Sub

    Private Sub FrmFeeders_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FeedersDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles FeedersDataGridView.CellEndEdit
        Dim dgv As DataGridView = Me.FeedersDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "ProblemDescription" Then
            dgv.CurrentRow.Cells("ProblemDate").Value = Now
            dgv.CurrentRow.Cells("ProblemReportedBy").Value = currentUserName

            dgv.CurrentRow.Cells("RepairAction").Value = DBNull.Value
            dgv.CurrentRow.Cells("RepairedDate").Value = DBNull.Value
            dgv.CurrentRow.Cells("RepairedBy").Value = DBNull.Value
        End If

        If dgv.CurrentCell.OwningColumn.Name = "RepairAction" Then
            dgv.CurrentRow.Cells("RepairedDate").Value = Now
            dgv.CurrentRow.Cells("RepairedBy").Value = currentUserName
        End If

    End Sub

End Class