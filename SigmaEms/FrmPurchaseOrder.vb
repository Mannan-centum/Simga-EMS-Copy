Public Class FrmPurchaseOrder

    Private Sub PurchaseOrderBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles PurchaseOrderBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.PurchaseOrderBindingSource.EndEdit()
        Me.PurchaseOrderTableAdapter.Update(Me.DataSetQa.PurchaseOrder)
        Me.PurchaseOrderSerialNosBindingSource.EndEdit()
        Me.PurchaseOrderSerialNosTableAdapter.Update(Me.DataSetQa.PurchaseOrderSerialNos)
    End Sub

    Private Sub FrmPurchaseOrder_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetQa.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmPurchaseOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.PurchaseOrderSerialNosTableAdapter.Fill(Me.DataSetQa.PurchaseOrderSerialNos)
        Me.ProductsListForPurchaseOrderTableAdapter.Fill(Me.DataSetQa.ProductsListForPurchaseOrder)
        Me.PurchaseOrderTableAdapter.Fill(Me.DataSetQa.PurchaseOrder)
    End Sub

    Private Sub PurchaseOrderSerialNosDataGridView_Enter(sender As Object, e As EventArgs) Handles PurchaseOrderSerialNosDataGridView.Enter
        saveData()
    End Sub

    Private Sub PurchaseOrderSerialNosDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles PurchaseOrderSerialNosDataGridView.KeyDown
        If PurchaseOrderSerialNosDataGridView.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.PurchaseOrderSerialNosDataGridView

            cli = My.Computer.Clipboard.GetText 'get the clip board contents
            Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters

            For i As Integer = 0 To UBound(LinesArray) - 1
                dgv.Rows(dgv.RowCount - 1).Cells(0).Value = replaceControlChars(LinesArray(i))
                PurchaseOrderSerialNosBindingSource.EndEdit()
                dgv.CurrentCell = dgv("CustomerSerialNo", dgv.RowCount - 1) 'goto last record to commit the changes
            Next
        End If
    End Sub

    Public Function replaceControlChars(ByVal s As String) As String
        replaceControlChars = Trim(s.Replace(ControlChars.Lf, "").Replace(ControlChars.Cr, "").Replace(ControlChars.CrLf, ""))
    End Function

    Private Sub txtPrdFilter_TextChanged(sender As Object, e As EventArgs) Handles txtPrdFilter.TextChanged
        Me.ProductsListForPurchaseOrderBindingSource1.Filter = "Prd LIKE '%" & txtPrdFilter.Text & "%'"
    End Sub

    Private Sub btnSelectProduct_Click(sender As Object, e As EventArgs) Handles btnSelectProduct.Click
        Dim dgv As DataGridView = Me.PurchaseOrderDataGridView
        dgv.CurrentCell = dgv("ProductCode", dgv.RowCount - 1)
        dgv.CurrentCell.Value = cmbProductsList.SelectedValue
    End Sub

    Private Sub btnUpdateIssuedBy_Click(sender As Object, e As EventArgs) Handles btnUpdateIssuedBy.Click
        Dim selectedRows As Long = 0
        For Each row As DataGridViewRow In Me.PurchaseOrderSerialNosDataGridView.Rows
            If row.Selected = True And IsDBNull(row.Cells("SerialNoIssuedBy").Value) Then
                selectedRows = selectedRows + 1
            End If
        Next

        If selectedRows = 0 Then
            MsgBox("No rows selected for updating", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Selected labels will be marked as issued. Are you sure you want to mark these " & selectedRows & " labels as issued?",
                  MsgBoxStyle.Question + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            For Each row As DataGridViewRow In Me.PurchaseOrderSerialNosDataGridView.Rows
                If row.Selected = True And IsDBNull(row.Cells("SerialNoIssuedBy").Value) Then
                    row.Cells("SerialNoIssuedBy").Value = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                End If
            Next
            saveData()
        End If
    End Sub

    Private Sub PurchaseOrderDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles PurchaseOrderDataGridView.DataError
        'suppress combo box error
    End Sub

    Private Sub btnUpdateSlNbs_Click(sender As Object, e As EventArgs) Handles btnUpdateSlNbs.Click
        Dim dgv As DataGridView = PurchaseOrderSerialNosDataGridView
        If IsNumeric(txtSlNbFrom.Text) And IsNumeric(txtSlNbTo.Text) Then
            For i = CLng(txtSlNbFrom.Text) To CLng(txtSlNbTo.Text)
                dgv.CurrentCell = dgv("CustomerSerialNo", dgv.RowCount - 1) 'select the last row
                dgv.CurrentRow.Cells("CustomerSerialNo").Value = i
                PurchaseOrderSerialNosBindingSource.EndEdit()
                dgv.CurrentCell = dgv("CustomerSerialNo", 0) 'move to first row to save record
            Next
            saveData()
            txtSlNbFrom.Clear()
            txtSlNbTo.Clear()
        Else
            MsgBox("Enter valid numeric values for serial numbers", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub PurchaseOrderDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles PurchaseOrderDataGridView.CellEnter
        LabelSlNbs.Text = "Purchase order no. " & PurchaseOrderDataGridView.CurrentRow.Cells("PurchaseOrderNumber").Value
    End Sub

End Class