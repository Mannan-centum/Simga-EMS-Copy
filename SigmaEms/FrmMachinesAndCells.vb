Public Class FrmMachinesAndCells

    Private Sub saveData()
        Me.Validate()
        Me.MachinesBindingSource.EndEdit()
        Me.MachinesTableAdapter.Update(Me.DataSetMaster.Machines)
        Me.ProductionCellsBindingSource.EndEdit()
        Me.ProductionCellsTableAdapter.Update(Me.DataSetMaster.ProductionCells)
    End Sub

    Private Sub FrmMasters_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If DataSetMaster.HasChanges() Then
            Dim msgRslt As MsgBoxResult = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If msgRslt = MsgBoxResult.Yes Then saveData()
            If msgRslt = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmMasters_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProductionCellsTableAdapter.Fill(Me.DataSetMaster.ProductionCells)
        Me.MachinesTableAdapter.Fill(Me.DataSetMaster.Machines)
    End Sub

    Private Sub MachinesDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles MachinesDataGridView.CellEndEdit
        If Me.MachinesDataGridView.IsCurrentRowDirty Then
            Me.MachinesDataGridView.CurrentRow.Cells("UpdatedBy").Value = currentUserName
            Me.MachinesDataGridView.CurrentRow.Cells("UpdatedDate").Value = Now
        End If
    End Sub

    Private Sub MachinesDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles MachinesDataGridView.CellEnter
        If MachinesDataGridView.CurrentCell.ReadOnly = True Then SendKeys.Send("{TAB}")
    End Sub

End Class