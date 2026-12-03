Imports System.Windows.Forms

Public Class FrmFGAgeingTracker

    Dim filterText, TempColumn As String
    Dim isFilterApplied = False
    Private Sub FG_Ageing_TrackerBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles FG_Ageing_TrackerBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.FG_Ageing_TrackerBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetFGAgeingTracker)

    End Sub

    Private Sub FrmFGAgeingTracker_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetFGAgeingTracker.InventoryDateList' table. You can move, or remove it, as needed.
        Me.InventoryDateListTableAdapter.Fill(Me.DataSetFGAgeingTracker.InventoryDateList)
        'TODO: This line of code loads data into the 'DataSetFGAgeingTracker.FG_Ageing_Tracker' table. You can move, or remove it, as needed.
        Me.FG_Ageing_TrackerTableAdapter.Fill(Me.DataSetFGAgeingTracker.FG_Ageing_Tracker)

        cbxDateList.SelectedIndex = -1
    End Sub

    Private Sub FG_Ageing_TrackerDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles FG_Ageing_TrackerDataGridView.CellEndEdit
        FG_Ageing_TrackerDataGridView.CurrentRow.Cells("UpdatedBy").Value = currentUserName
        FG_Ageing_TrackerDataGridView.CurrentRow.Cells("UpdatedDate").Value = Now
    End Sub

    Private Sub cbxDateList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDateList.SelectedIndexChanged

        If cbxDateList.SelectedIndex <> -1 Then

            Dim bs As BindingSource = Me.FG_Ageing_TrackerBindingSource
            bs.Filter = "InventoryDate = '" & cbxDateList.SelectedValue & "'"

        End If

    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged

        Try
            If txtFilter.Text.Length <> 0 Then
                If FG_Ageing_TrackerDataGridView.CurrentCell IsNot Nothing Then
                    TempColumn = FG_Ageing_TrackerDataGridView.CurrentCell.OwningColumn.Name
                End If
                isFilterApplied = True
                If cbxDateList.SelectedIndex <> -1 Then
                    FG_Ageing_TrackerBindingSource.Filter = "InventoryDate = '" & cbxDateList.SelectedValue & "' And " & filterText.TrimStart & " LIKE '%" & txtFilter.Text & "%'"
                Else
                    FG_Ageing_TrackerBindingSource.Filter = filterText.TrimStart & " LIKE '%" & txtFilter.Text & "%'"
                End If
            Else
                isFilterApplied = False
                If cbxDateList.SelectedIndex <> -1 Then
                    FG_Ageing_TrackerBindingSource.Filter = "InventoryDate = '" & cbxDateList.SelectedValue & "'"
                Else
                    FG_Ageing_TrackerBindingSource.RemoveFilter()
                End If

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub FG_Ageing_TrackerDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles FG_Ageing_TrackerDataGridView.CellEnter

        Try
            If Not isFilterApplied Then
                TempColumn = FG_Ageing_TrackerDataGridView.CurrentCell.OwningColumn.Name
            End If
            FG_Ageing_TrackerDataGridView.CurrentCell = FG_Ageing_TrackerDataGridView(TempColumn, e.RowIndex)
            filterText = FG_Ageing_TrackerDataGridView.CurrentCell.OwningColumn.DataPropertyName
            lblTextFilter.Text = filterText
            txtFilter.Focus()
        Catch ex As Exception

        End Try

    End Sub
End Class