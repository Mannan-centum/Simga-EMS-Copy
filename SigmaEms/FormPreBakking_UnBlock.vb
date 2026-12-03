Public Class FormPreBakking_UnBlock
    Private Sub TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblBlockedSerialnosForPreBakeBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetMaster)

    End Sub

    Private Sub FormPreBakking_UnBlock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetMaster.TblBlockedSerialnosForPreBake' table. You can move, or remove it, as needed.
        Me.TblBlockedSerialnosForPreBakeTableAdapter.Fill(Me.DataSetMaster.TblBlockedSerialnosForPreBake)

    End Sub

    Private Sub TxtFilter_TextChanged(sender As Object, e As EventArgs) Handles TxtFilter.TextChanged

        Try

            Dim dgv As DataGridView = Me.TblBlockedSerialnosForPreBakeDataGridView
            Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
            TblBlockedSerialnosForPreBakeBindingSource.RemoveFilter()

            If col.ValueType.ToString.Contains("String") Then

                Me.TblBlockedSerialnosForPreBakeBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & TxtFilter.Text & "%'"

            Else
                Me.TblBlockedSerialnosForPreBakeBindingSource.Filter = col.DataPropertyName.ToString & " = " & TxtFilter.Text
            End If

            Me.Refresh()
            If dgv.RowCount > 0 Then
                dgv.CurrentCell = dgv(col.Index, 0)
            End If

        Catch ex As Exception
            TblBlockedSerialnosForPreBakeBindingSource.RemoveFilter()
        End Try




    End Sub

    Private Sub TblBlockedSerialnosForPreBakeDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles TblBlockedSerialnosForPreBakeDataGridView.CellEnter
        Dim col As DataGridViewColumn = TblBlockedSerialnosForPreBakeDataGridView.CurrentCell.OwningColumn
        Lblfiltter.Text = "Filter by " & col.HeaderText.ToString
    End Sub

    Private Sub TblBlockedSerialnosForPreBakeDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles TblBlockedSerialnosForPreBakeDataGridView.CellEndEdit
        If e.ColumnIndex = 5 Then
            Try

                TblBlockedSerialnosForPreBakeDataGridView.CurrentRow.Cells("DataGridViewTextBoxColumn6").Value = Now

            Catch ex As Exception

            End Try

        End If

    End Sub


    Private Sub TblBlockedSerialnosForPreBakeDataGridView_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs) Handles TblBlockedSerialnosForPreBakeDataGridView.RowPrePaint

        Dim dgv As DataGridViewRow = TblBlockedSerialnosForPreBakeDataGridView.Rows(e.RowIndex)

        If dgv.Cells("DataGridViewTextBoxColumn7").Value = "Blocked" Then
            TblBlockedSerialnosForPreBakeDataGridView.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.Red
        Else
            TblBlockedSerialnosForPreBakeDataGridView.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGreen
        End If


    End Sub
End Class