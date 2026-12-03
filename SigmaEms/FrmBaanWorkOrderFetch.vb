Public Class FrmBaanWorkOrderFetch

    Dim mySig As New SigmaDataHandler

    Private Sub btnListBaanWo_Click(sender As Object, e As EventArgs) Handles btnListBaanWo.Click
        Me.BaanReleasedPrdOrdersTableAdapter.Fill(Me.DataSetLiveBaan.BaanReleasedPrdOrders, txtLastEpbInSigma.Text)
    End Sub

    Private Sub FrmBaanWorkOrderFetch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtLastEpbInSigma.Text = lastEpbWoNb
        mySig.OpenConnection()
    End Sub

    Private Sub FrmBaanWorkOrderFetch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub


    Private Sub btnCreateWo_Click(sender As Object, e As EventArgs) Handles btnCreateWo.Click
        For Each row As DataGridViewRow In BaanReleasedPrdOrdersDataGridView.Rows
            If row.Cells("SelectWo").Value = True Then
                Dim createWo As Boolean = True
                Dim prdCode As String = row.Cells("ProductCode").Value
                Dim prdId As Long = mySig.getPrdIdForApprovedProduct(prdCode)
                If prdId <= 0 Then
                    createWo = False
                End If

                Dim baanWoNb As String = row.Cells("OrderNo").Value
                If mySig.isWorkOrderCreated(baanWoNb) = True Then
                    createWo = False
                End If

                If createWo = True Then
                    FrmWorkOrder.txtWoNb.Text = row.Cells("OrderNo").Value & "-01"
                    FrmWorkOrder.txtWoDate.Text = Format(Now, "dd-MMM-yyyy")
                    FrmWorkOrder.txtWoQty.Text = row.Cells("Qty").Value
                    FrmWorkOrder.cmbProducts.SelectedValue = prdId
                    FrmWorkOrder.CreateWorkOrder()
                    row.DefaultCellStyle.BackColor = Color.PaleGreen
                Else
                    row.DefaultCellStyle.BackColor = Color.Tomato
                End If
            End If
        Next
    End Sub

    Private Sub BaanReleasedPrdOrdersDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles BaanReleasedPrdOrdersDataGridView.CellEnter
        filterLabel.Text = "Filter by " & BaanReleasedPrdOrdersDataGridView.CurrentCell.OwningColumn.HeaderText.ToString
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Dim dgv As DataGridView = Me.BaanReleasedPrdOrdersDataGridView
        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
        BaanReleasedPrdOrdersBindingSource.RemoveFilter()
        If col.ValueType.ToString.Contains("String") Then
            Me.BaanReleasedPrdOrdersBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
        Else
            Me.BaanReleasedPrdOrdersBindingSource.Filter = col.DataPropertyName.ToString & " = " & txtFilter.Text
        End If
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub


End Class