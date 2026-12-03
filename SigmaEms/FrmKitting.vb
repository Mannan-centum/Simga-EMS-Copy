Public Class FrmKitting

    Private Sub KittingBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles KittingBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.KittingBindingSource.EndEdit()
        Me.KittingTableAdapter.Update(Me.DataSetPlanning.Kitting)
    End Sub

    Private Sub FrmKitting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetPlanning.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmKitting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProductListForKittingTableAdapter.Fill(Me.DataSetPlanning.ProductListForKitting)
        Me.KittingTableAdapter.Fill(Me.DataSetPlanning.Kitting)
    End Sub

    Private Sub KittingDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles KittingDataGridView.CellContentClick
        If KittingDataGridView.CurrentCell.OwningColumn.Name = "KitReceived" Then
            If IsDBNull(KittingDataGridView.CurrentRow.Cells("KitReceivedDate").Value) Then
                If MsgBox("Are you sure you want to mark this kit as received?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then
                    Exit Sub
                End If
                KittingDataGridView.CurrentRow.Cells("KitReceivedBy").Value = currentUserName
                KittingDataGridView.CurrentRow.Cells("KitReceivedDate").Value = Now
                Me.KittingBindingSource.EndEdit()
            End If
        End If
    End Sub

    Private Sub KittingDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles KittingDataGridView.CellEndEdit
        If KittingDataGridView.CurrentCell.OwningColumn.Name = "KitQty" Then
            KittingDataGridView.CurrentRow.Cells("KittingStartTime").Value = Now
            KittingDataGridView.CurrentRow.Cells("KittingDoneBy").Value = currentUserName
            KittingDataGridView.CurrentRow.Cells("KitStatus").Value = "IN-PROGRESS"
        End If
        If KittingDataGridView.CurrentCell.OwningColumn.Name = "KitStatus" Then
            If KittingDataGridView.CurrentCell.Value = "READY" Then
                KittingDataGridView.CurrentRow.Cells("KittingEndTime").Value = Now
            End If
        End If
    End Sub


End Class