Imports System.IO

Public Class FrmEmployeeList

    Dim mySig As New SigmaDataHandler

    Private Sub LoginNamesBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles LoginNamesBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.LoginNamesBindingSource.EndEdit()
        Me.LoginNamesTableAdapter.Update(Me.DataSetMaster.LoginNames)
    End Sub

    Private Sub FrmEmployeeList_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        mySig.CloseConnection()
    End Sub

    Private Sub FrmEmployeeList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SkillMatrixProjectListTableAdapter.Fill(Me.DataSetMaster.SkillMatrixProjectList)
        Me.ReportingToEmpListTableAdapter.Fill(Me.DataSetMaster.ReportingToEmpList)
        Me.LoginNamesTableAdapter.Fill(Me.DataSetMaster.LoginNames)
        mySig.OpenConnection()
    End Sub

    Private Sub LoginNamesDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles LoginNamesDataGridView.CellEnter
        Dim col As DataGridViewColumn = LoginNamesDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.HeaderText.ToString
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Dim dgv As DataGridView = Me.LoginNamesDataGridView
        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
        LoginNamesBindingSource.RemoveFilter()
        If col.ValueType.ToString.Contains("String") Then
            Me.LoginNamesBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
        Else
            Me.LoginNamesBindingSource.Filter = col.DataPropertyName.ToString & " = " & txtFilter.Text
        End If
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub LoginNamesDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles LoginNamesDataGridView.DataError
        'Just to avoid combobox error
    End Sub

    Private Sub LoginNamesDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles LoginNamesDataGridView.CellContentClick
        If LoginNamesDataGridView.CurrentCell.OwningColumn.Name = "colUploadImage" Then
            OpenFileDialog1.Filter = "Image files (bmp, png, jpg)|*.bmp;*.png;*.jpg"
            If OpenFileDialog1.ShowDialog = DialogResult.OK Then
                Dim imgFile As String = OpenFileDialog1.FileName
                Dim fileStream As New FileStream(imgFile, FileMode.Open, FileAccess.Read)
                Dim binaryReader As New BinaryReader(fileStream)
                Dim arrayOfBytes() As Byte = binaryReader.ReadBytes(fileStream.Length)
                If arrayOfBytes.Length > 20480 Then
                    MsgBox("Image file size can't exceed 20 KB", MsgBoxStyle.Information)
                    Exit Sub
                End If
                mySig.uploadEmployeePhoto(arrayOfBytes, LoginNamesDataGridView.CurrentRow.Cells("UserLoginName").Value)
                LoginNamesBindingSource.DataSource = LoginNamesTableAdapter.GetData
                LoginNamesBindingSource.ResetBindings(False)
            End If
        End If
    End Sub

End Class