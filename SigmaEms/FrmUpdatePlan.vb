Public Class FrmUpdatePlan

    Dim mySig As New SigmaDataHandler

    Private Sub PlanMasterBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles PlanMasterBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.PlanMasterBindingSource.EndEdit()
        Me.PlanMasterTableAdapter.Update(Me.DataSetPPC.PlanMaster)
    End Sub

    Private Sub FillToolStripButton_Click(sender As Object, e As EventArgs) Handles FillToolStripButton.Click
        Me.PlanMasterTableAdapter.Fill(Me.DataSetPPC.PlanMaster, CType(WeekNumberToolStripTextBox.Text, Integer))
    End Sub

    Private Sub FrmUpdatePlan_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetPPC.HasChanges() Then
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

    Private Sub FrmUpdatePlan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProductListForPlanTableAdapter.Fill(Me.DataSetPPC.ProductListForPlan)
        mySig.OpenConnection()
    End Sub

    Private Sub WeekNumberToolStripTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles WeekNumberToolStripTextBox.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.PlanMasterTableAdapter.Fill(Me.DataSetPPC.PlanMaster, CType(WeekNumberToolStripTextBox.Text, Integer))
        End If
    End Sub

    Private Sub PlanMasterDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles PlanMasterDataGridView.CellEndEdit
        Dim dgv As DataGridView = PlanMasterDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "ProductCode" Then
            Dim prdCode As String = dgv.CurrentCell.Value
            Dim prdDescript As String = ""
            Dim unitPrice As Double = -1
            mySig.getDescriptionAndUnitPrice(prdCode, prdDescript, unitPrice)

            If unitPrice = -1 Then
                MsgBox("Unit price not updated for this product in pack plan master. Unit price will be updated as '0'", MsgBoxStyle.Information)
                unitPrice = 0
            End If
            dgv.CurrentRow.Cells("ProductDescription").Value = prdDescript
            dgv.CurrentRow.Cells("UnitPriceUSD").Value = unitPrice
            dgv.CurrentRow.Cells("WeekNumber").Value = WeekNumberToolStripTextBox.Text
        End If
    End Sub

End Class