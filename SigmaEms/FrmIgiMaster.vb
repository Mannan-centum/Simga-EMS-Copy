Public Class FrmIgiMaster

    Private Sub IGI_ParametersBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles IGI_ParametersBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.IGI_ParametersBindingSource.EndEdit()
        Me.IGI_ParametersTableAdapter.Update(Me.DataSetQa.IGI_Parameters)
        Me.IGI_Parameters_ProjectsBindingSource.EndEdit()
        Me.IGI_Parameters_ProjectsTableAdapter.Update(Me.DataSetQa.IGI_Parameters_Projects)
    End Sub

    Private Sub FrmIgiMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProjectListForIgiMasterTableAdapter.Fill(Me.DataSetQa.ProjectListForIgiMaster)
        Me.IGI_ItemCategoriesListTableAdapter.Fill(Me.DataSetQa.IGI_ItemCategoriesList)
        Me.IGI_Parameters_ProjectsTableAdapter.Fill(Me.DataSetQa.IGI_Parameters_Projects)
        Me.IGI_ParametersTableAdapter.Fill(Me.DataSetQa.IGI_Parameters)
    End Sub

    Private Sub FrmIgiMaster_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetQa.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub IGI_Parameters_ProjectsDataGridView_Enter(sender As Object, e As EventArgs) Handles IGI_Parameters_ProjectsDataGridView.Enter
        saveData()
    End Sub

    Private Sub IGI_ParametersDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles IGI_ParametersDataGridView.CellEnter
        If IsDBNull(IGI_ParametersDataGridView.CurrentRow.Cells("IgiInspectionParameter").Value) Then
            txtInspParameter.Text = ""
        Else
            txtInspParameter.Text = "Applicable projects for parameter: " & vbCrLf & vbCrLf & IGI_ParametersDataGridView.CurrentRow.Cells("IgiInspectionParameter").Value
        End If
    End Sub


End Class