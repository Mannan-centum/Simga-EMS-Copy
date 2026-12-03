Public Class FrmOperationTimings

    Private Sub ProductsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductsBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.OperationActivityBindingSource.EndEdit()
        Me.OperationActivityTableAdapter.Update(Me.DataSetMaster.OperationActivity)
    End Sub

    Private Sub FrmOperationTimings_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmOperationTimings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MachinesListTableAdapter.Fill(Me.DataSetMaster.MachinesList)
        Try
            Me.ProductsTableAdapter.Fill(Me.DataSetMaster.Products)
        Catch ex As ConstraintException
            For Each row As DataRow In Me.DataSetMaster.Products.Rows
                If row.HasErrors Then
                    Debug.WriteLine(row.RowError)
                End If
            Next
            Throw
        End Try
        Me.AutoScroll = True
    End Sub

    Private Sub ProductsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ProductsDataGridView.CellEnter
        Dim col As DataGridViewColumn = ProductsDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.HeaderText.ToString
        saveData()
        Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, CInt(ProductsDataGridView.CurrentRow.Cells("ProductID").Value))
        Me.prdLabel.Text = ProductsDataGridView.CurrentRow.Cells("ProductCode").Value
    End Sub

    Private Sub OperationDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles OperationDataGridView.CellEnter
        saveData()
        Me.OperationActivityTableAdapter.Fill(Me.DataSetMaster.OperationActivity, CInt(OperationDataGridView.CurrentRow.Cells("OperationID").Value))
        Me.opLabel.Text = OperationDataGridView.CurrentRow.Cells("OperationName").Value
    End Sub

    Private Sub OperationActivityDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles OperationActivityDataGridView.CellEnter
        Dim dgv As DataGridView = Me.OperationActivityDataGridView
        If dgv.CurrentCell.ReadOnly = True Then SendKeys.Send("{TAB}")
        If IsDBNull(dgv.CurrentRow.Cells("MachineUsed").Value) And dgv.CurrentCell.OwningColumn.Name = "TotalMachineSeconds" Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub OperationActivityDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles OperationActivityDataGridView.CellEndEdit
        Dim dgv As DataGridView = Me.OperationActivityDataGridView
        If (Not IsDBNull(dgv.CurrentRow.Cells("TotalManSeconds").Value)) And
            (Not IsDBNull(dgv.CurrentRow.Cells("NumberOfPieces").Value)) Then
            dgv.CurrentRow.Cells("NbManSecondsPerPiece").Value = dgv.CurrentRow.Cells("TotalManSeconds").Value / dgv.CurrentRow.Cells("NumberOfPieces").Value
        End If
        If (Not IsDBNull(dgv.CurrentRow.Cells("TotalMachineSeconds").Value)) And
            (Not IsDBNull(dgv.CurrentRow.Cells("NumberOfPieces").Value)) Then
            dgv.CurrentRow.Cells("NbMachineSecondsPerPiece").Value = dgv.CurrentRow.Cells("TotalMachineSeconds").Value / dgv.CurrentRow.Cells("NumberOfPieces").Value
        End If
        dgv.CurrentRow.Cells("UpdatedBy").Value = currentUserName
        dgv.CurrentRow.Cells("UpdatedDate").Value = Now
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        If txtFilter.TextLength = 0 Then
            Me.ProductsBindingSource.RemoveFilter()
        Else
            Dim dgv As DataGridView = Me.ProductsDataGridView
            Try
                If dgv.CurrentCell.OwningColumn IsNot Nothing Then
                    Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
                    Me.ProductsBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
                    Me.Refresh()
                End If

            Catch ex As Exception

            End Try

        End If
    End Sub

    Private Sub ProductsDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles ProductsDataGridView.CellContentClick

    End Sub
End Class