Public Class FrmDefectsMaster

    Private Sub DefectsMasterBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles DefectsMasterBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.DefectsMasterBindingSource.EndEdit()
        Me.DefectsMasterTableAdapter.Update(Me.DataSetMaster.DefectsMaster)
    End Sub

    Private Sub FrmDefectsMaster_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmDefectsMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DefectsMasterTableAdapter.Fill(Me.DataSetMaster.DefectsMaster)
    End Sub

End Class