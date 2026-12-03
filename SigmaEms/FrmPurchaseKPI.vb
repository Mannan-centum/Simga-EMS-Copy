Public Class FrmPurchaseKPI

    Dim mySig As New SigmaDataHandler

    Private Sub PurchaseKPIBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles PurchaseKPIBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.PurchaseKPIBindingSource.EndEdit()
        Me.PurchaseKPITableAdapter.Update(Me.DataSetPlanning.PurchaseKPI)
    End Sub

    Private Sub FrmPurchaseKPI_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetPlanning.HasChanges() Then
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

    Private Sub FrmPurchaseKPI_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.PurchaseKPITableAdapter.Fill(Me.DataSetPlanning.PurchaseKPI, currentUserName)
        For Each col As DataGridViewColumn In PurchaseKPIDataGridView.Columns
            If col.ValueType.ToString.Contains("Int32") Then
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
        Next
        mySig.OpenConnection()
        Me.Text = Me.Text & " (" & currentUserName & ")"
        PurchaseKPIDataGridView.CurrentCell = PurchaseKPIDataGridView("StatusDate", PurchaseKPIDataGridView.RowCount - 1)
    End Sub

    Private Sub PurchaseKPIDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles PurchaseKPIDataGridView.CellEndEdit
        PurchaseKPIDataGridView.CurrentRow.Cells("UpdatedBy").Value = currentUserName
        PurchaseKPIDataGridView.CurrentRow.Cells("UpdatedDateTime").Value = Now
        PurchaseKPIDataGridView.CurrentRow.Cells("LeadBuyer").Value = mySig.getLeadBuyerName(currentUserName)
        Me.PurchaseKPIBindingSource.EndEdit()
    End Sub

    Private Sub PurchaseKPIDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles PurchaseKPIDataGridView.CellEnter
        If PurchaseKPIDataGridView.CurrentRow.IsNewRow Then
            PurchaseKPIDataGridView.CurrentRow.ReadOnly = False
        Else
            If DateValue(CDate(PurchaseKPIDataGridView.CurrentRow.Cells("StatusDate").Value)) = DateValue(Now) Then
                PurchaseKPIDataGridView.CurrentRow.ReadOnly = False
            Else
                PurchaseKPIDataGridView.CurrentRow.ReadOnly = True
            End If
        End If
    End Sub

End Class