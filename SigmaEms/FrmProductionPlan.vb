Public Class FrmProductionPlan

    Dim mySig As New SigmaDataHandler

    Private Sub PlanDurationBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles PlanDurationBindingNavigatorSaveItem.Click
        SaveData()
    End Sub

    Private Sub SaveData()
        Me.Validate()
        Me.PlanDurationBindingSource.EndEdit()
        Me.PlanProductQtyBindingSource.EndEdit()
        Me.PlanDurationTableAdapter.Update(Me.DataSetPPC.PlanDuration)
        Me.PlanProductQtyTableAdapter.Update(Me.DataSetPPC.PlanProductQty)
    End Sub

    Private Sub FrmProductionPlan_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetPPC.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then SaveData()
            If res = MsgBoxResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        mySig.CloseConnection()
    End Sub

    Private Sub btnReleasePlan_Click(sender As Object, e As EventArgs) Handles btnReleasePlan.Click
        'SaveData()
        'If Not txtWeekNb.MaskCompleted Then
        '    MsgBox("Enter the week number", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'If mySig.isPlanReleasedForWeek(txtWeekNb.Text) Then
        '    MsgBox("Plan already released for this week", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'If MsgBox("Are you sure you want to release the plan for week " & txtWeekNb.Text & "?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then
        '    Exit Sub
        'End If

        'mySig.PlanMasterAppend(CLng(txtWeekNb.Text))
    End Sub

    Private Sub FrmProductionPlan_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.PlanProductQtyDataGridView

            'get the clip board contents
            cli = My.Computer.Clipboard.GetText
            'split the text into cells based on TAB caharacter
            Dim CellsArray As String() = cli.Split(vbTab)

            For j = 0 To UBound(CellsArray)
                If IsNumeric(CellsArray(j)) Then
                    dgv.CurrentCell.Value = CellsArray(j)
                Else
                    dgv.CurrentCell.Value = DBNull.Value
                End If

                If dgv.CurrentCell.ColumnIndex = 23 Then
                    Exit For
                Else
                    dgv.CurrentCell = dgv(dgv.CurrentCell.ColumnIndex + 1, dgv.CurrentCell.RowIndex)
                End If
            Next
            dgv.CurrentCell = dgv(2, dgv.CurrentCell.RowIndex + 1)
        End If
    End Sub

    Private Sub FrmProductionPlan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProductListForPlanTableAdapter.Fill(Me.DataSetPPC.ProductListForPlan)
        Me.PlanProductQtyTableAdapter.Fill(Me.DataSetPPC.PlanProductQty)
        Me.PlanDurationTableAdapter.Fill(Me.DataSetPPC.PlanDuration)
        My.Computer.Clipboard.Clear()   'clear clipboard
        Me.KeyPreview = True    'enable key preview to handle CTRL-V
        Me.AutoScroll = True

        For Each col As DataGridViewColumn In PlanDurationDataGridView.Columns
            If col.DataPropertyName.ToString.Contains("No") Then col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next

        For Each col As DataGridViewColumn In PlanProductQtyDataGridView.Columns
            If col.DataPropertyName.ToString.Contains("Qty") Then
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                col.HeaderText = PlanDurationDataGridView(CInt(Replace(col.DataPropertyName.ToString, "Qty", "")), 0).Value
            End If
        Next
        mySig.OpenConnection()
    End Sub

    Private Sub PlanProductQtyDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles PlanProductQtyDataGridView.CellEndEdit
        If e.ColumnIndex = 0 Then
            Dim dgv As DataGridView = Me.PlanProductQtyDataGridView

            For i = 0 To dgv.RowCount - 2
                If (CStr(dgv(0, i).Value) = CStr(dgv(0, dgv.CurrentRow.Index).Value)) And (dgv.CurrentCell.RowIndex <> i) Then
                    MsgBox("This product code is already available", MsgBoxStyle.Information)
                    dgv.Rows.RemoveAt(dgv.CurrentRow.Index)
                    dgv.CurrentCell = dgv(e.ColumnIndex, i)
                    Exit Sub
                End If
            Next

            dgv(1, dgv.CurrentRow.Index).Value = mySig.GetDescriptionAndProjectForAProductCode(CStr(dgv(0, dgv.CurrentRow.Index).Value))
        End If
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        System.Diagnostics.Process.Start("http://centumts2012/Reports/Pages/Report.aspx?ItemPath=%2fOCXO%2fSigma%2fProduction+Plan")
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        System.Diagnostics.Process.Start("http://centumts2012/Reports/Pages/Report.aspx?ItemPath=%2fOCXO%2fSigma%2fMan+Power+Plan")
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        System.Diagnostics.Process.Start("http://centumts2012/Reports/Pages/Report.aspx?ItemPath=%2fOCXO%2fSigma%2fMachine+Capacity")
    End Sub

    Private Sub TxtFilterPrdCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtFilterPrdCode.TextChanged
        Dim bs As BindingSource = Me.PlanProductQtyBindingSource
        bs.Filter = "ProductCode LIKE '%" & Me.TxtFilterPrdCode.Text & "%'"
    End Sub

    Private Sub TxtFilterDescript_TextChanged(sender As Object, e As EventArgs) Handles TxtFilterDescript.TextChanged
        Dim bs As BindingSource = Me.PlanProductQtyBindingSource
        bs.Filter = "ProductDescription LIKE '%" & Me.TxtFilterDescript.Text & "%'"
    End Sub

    Private Sub DateTimePickerFromDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerFromDate.ValueChanged
        txtFromDate.Text = Format(DateTimePickerFromDate.Value, "dd-MMM-yyyy")
    End Sub

    Private Sub btnUpdateDate_Click(sender As Object, e As EventArgs) Handles btnUpdateDate.Click
        Dim startDate As Date = CDate(txtFromDate.Text)

        Dim planShift As Integer = 1
        For i = 1 To 21
            If planShift > 3 Then
                startDate = startDate.AddDays(1)
                planShift = 1
            End If
            PlanDurationDataGridView(i, 0).Value = Format(startDate, "dd-MMM-yyyy") & "[" & planShift & "]"
            PlanProductQtyDataGridView.Columns(i + 2).HeaderText = Format(startDate, "dd-MMM-yyyy") & "[" & planShift & "]"
            planShift = planShift + 1
        Next
        SaveData()
    End Sub

    Private Sub btnClearPlan_Click(sender As Object, e As EventArgs) Handles btnClearPlan.Click
        If MsgBox("Plan quantity will be cleared for selected rows. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
            Exit Sub
        End If
        Dim dgv As DataGridView = Me.PlanProductQtyDataGridView
        For Each row As DataGridViewRow In dgv.Rows
            If row.Selected = True And row.IsNewRow = False Then
                For i = 3 To dgv.ColumnCount - 1
                    row.Cells(i).Value = DBNull.Value
                Next
            End If
        Next
        SaveData()
    End Sub

End Class