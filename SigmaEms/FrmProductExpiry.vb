Public Class FrmProductExpiry
    Private Sub ProductsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductsBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.ProductsBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetMaster)

    End Sub

    Private Sub FrmProductExpiry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetMaster.Products' table. You can move, or remove it, as needed.
        Me.ProductsTableAdapter.Fill(Me.DataSetMaster.Products)

    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Try

            Dim dgv As DataGridView = Me.ProductsDataGridView
            Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
            ProductsBindingSource.RemoveFilter()
            If col.ValueType.ToString.Contains("String") Then
                Me.ProductsBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
            Else
                Me.ProductsBindingSource.Filter = col.DataPropertyName.ToString & " = " & txtFilter.Text
            End If
            Me.Refresh()
            If dgv.RowCount > 0 Then
                dgv.CurrentCell = dgv(col.Index, 0)
            End If

        Catch ex As Exception
            ProductsBindingSource.RemoveFilter()
        End Try
    End Sub

    Private Sub ProductsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ProductsDataGridView.CellEnter
        Dim col As DataGridViewColumn = ProductsDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.HeaderText.ToString
    End Sub
End Class