Public Class FrmMasterList

    Private Sub MasterListBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles MasterListBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.MasterListBindingSource.EndEdit()
        Me.MasterListTableAdapter.Update(Me.DataSetMaster.MasterList)
    End Sub

    Private Sub FrmMasterList_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmMasterList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MasterListTableAdapter.Fill(Me.DataSetMaster.MasterList)
    End Sub

End Class