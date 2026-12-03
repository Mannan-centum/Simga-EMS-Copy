Public Class FrmProductionCells

    Private Sub ProductionCellsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductionCellsBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.ProductionCellsBindingSource.EndEdit()
        Me.ProductionCellsTableAdapter.Update(Me.DataSetPlanning.ProductionCells)
    End Sub

    Private Sub FrmProductionCells_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetPlanning.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmProductionCells_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProductionCellsTableAdapter.Fill(Me.DataSetPlanning.ProductionCells)
    End Sub

End Class