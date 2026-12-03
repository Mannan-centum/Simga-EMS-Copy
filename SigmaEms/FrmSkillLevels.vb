Public Class FrmSkillLevels

    Dim mySig As New SigmaDataHandler
    Dim beforeEditSkillLevel As Integer

    Private Sub SkillLevelsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles SkillLevelsBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.SkillLevelsBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetMaster)
    End Sub

    Private Sub FrmSkillLevels_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmSkillLevels_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.EmployeeListForSkillMatrixTableAdapter.Fill(Me.DataSetMaster.EmployeeListForSkillMatrix)
        Me.SkillLevelsTableAdapter.Fill(Me.DataSetMaster.SkillLevels, currentUserName)
        Me.LoginNamesForAReporteeTableAdapter.Fill(Me.DataSetMaster.LoginNamesForAReportee, currentUserName)
        Me.OperationsListForSkillMatrixTableAdapter.Fill(Me.DataSetMaster.OperationsListForSkillMatrix)
        mySig.OpenConnection()
        cmbSkills.SelectedIndex = -1
    End Sub

    Private Sub btnClearList_Click(sender As Object, e As EventArgs) Handles btnClearList.Click
        Me.LoginNamesForAReporteeTableAdapter.Fill(Me.DataSetMaster.LoginNamesForAReportee, currentUserName)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If cmbSkills.SelectedIndex = -1 Then
            MsgBox("Select a skill", MsgBoxStyle.Information)
            Exit Sub
        End If
        For Each row As DataGridViewRow In LoginNamesForAReporteeDataGridView.Rows
            Dim skillLev As String = TryCast(row.Cells("col1SkillLevel").Value, String)
            If skillLev Is Nothing Then skillLev = ""
            If skillLev.Length > 0 Then
                If mySig.appendSkillLevel(row.Cells("usrLoginName").Value,
                                       cmbSkills.Text,
                                        row.Cells("col1SkillLevel").Value) = False Then
                    MsgBox("Skill '" & cmbSkills.Text & "' is already entered for user " & row.Cells("usrLoginName").Value & ". Update the skill level in below list instead of adding the skill.", MsgBoxStyle.Information)
                End If
            End If
        Next
        Me.SkillLevelsTableAdapter.Fill(Me.DataSetMaster.SkillLevels, currentUserName)
    End Sub

    Private Sub SkillLevelsDataGridView_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) Handles SkillLevelsDataGridView.CellBeginEdit
        Dim dgv As DataGridView = SkillLevelsDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "SkillLevel" Then
            beforeEditSkillLevel = dgv.CurrentCell.Value
        End If
    End Sub

    Private Sub SkillLevelsDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles SkillLevelsDataGridView.CellEndEdit
        Dim dgv As DataGridView = SkillLevelsDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "SkillLevel" Then
            If dgv.CurrentCell.Value > 4 Or dgv.CurrentCell.Value < 1 Then
                MsgBox("Skill level should be within 1 to 4", MsgBoxStyle.Information)
                dgv.CurrentCell.Value = beforeEditSkillLevel
            End If
        End If
        dgv.CurrentRow.Cells("UpdatedBy").Value = currentUserName
        dgv.CurrentRow.Cells("UpdatedDate").Value = Now
    End Sub


End Class