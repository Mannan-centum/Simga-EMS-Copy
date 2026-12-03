Public Class FrmSqueegeeChemistryMasterList
    Private Sub FrmSqueegeeChemistryMasterList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'SigmaEmsDataSet.Tbl_SqueegeeChemistryList' table. You can move, or remove it, as needed.
        Me.Tbl_SqueegeeChemistryListTableAdapter.Fill(Me.SigmaEmsDataSet.Tbl_SqueegeeChemistryList)
        'TODO: This line of code loads data into the 'SigmaEmsDataSet1.Tbl_SqueegeeChemistryList' table. You can move, or remove it, as needed.
        'Me.Tbl_SqueegeeChemistryListTableAdapter.Fill(Me.SigmaEmsDataSet1.Tbl_SqueegeeChemistryList)

    End Sub
    Private Sub applyfilter()
        Try
            Dim dgv As DataGridView = Me.DataGridView1
            Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

            Me.TblSqueegeeChemistryListBindingSource.Filter = col.DataPropertyName.ToString & " Like '%" & TxtFilter.Text & "%'"
            Me.Refresh()

            If dgv.RowCount > 0 Then
                dgv.CurrentCell = dgv(col.Index, 0)
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim col As DataGridViewColumn = DataGridView1.CurrentCell.OwningColumn
        Labelfilterby.Text = "By " & col.DataPropertyName.ToString
    End Sub

    Private Sub TextBoxFilter_TextChanged(sender As Object, e As EventArgs) Handles TxtFilter.TextChanged
        applyfilter()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class