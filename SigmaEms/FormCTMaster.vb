Imports System.ComponentModel
Imports System.Windows.Controls
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class FormCTMaster
    Dim mysig As New SigmaDataHandler
    Private lastActiveDataGridView As DataGridView

    Private Sub FormCTMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetMaster._FGs' table. You can move, or remove it, as needed.
        Me.FGsTableAdapter1.Fill(Me.DataSetMaster.FGs)
        Me.Tbl_CTMasterPlanTableAdapter.Fill(Me.DataSetMaster.Tbl_CTMasterPlan)
        Me.OperationMachinesTableAdapter.Fill(Me.DataSetMaster.OperationMachines)
        ProductsTableAdapter.Fill(DataSetMaster.Products)
        mysig.OpenConnection()
        updateschart()
    End Sub
    Private Sub ProductsDataGridView_SelectionChanged(sender As Object, e As EventArgs) Handles ProductsDataGridView.SelectionChanged
        Try
            Dim productid = ProductsDataGridView.CurrentRow.Cells("ProductID").Value
            Me.ProductFamilyTableAdapter.Fill(Me.DataSetMaster.ProductFamily, productid)
            For Each row As DataGridViewRow In ProductFamilyDataGridView.Rows
                If Not row.IsNewRow Then
                    If row.Cells("FGID").Value.ToString() = row.Cells("FamilyProductID").Value.ToString() Then
                        GroupBox1.Text = "Product Family Of " & row.Cells("ProductCode").Value.ToString()
                        row.DefaultCellStyle.BackColor = Color.Yellow
                    End If
                End If
            Next
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ProductFamilyDataGridView_SelectionChanged(sender As Object, e As EventArgs) Handles ProductFamilyDataGridView.SelectionChanged
        Try
            Dim productid = ProductFamilyDataGridView.CurrentRow.Cells("FamilyProductID").Value
            Dim productcode = ProductFamilyDataGridView.CurrentRow.Cells("ProductCode").Value
            Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, productid)
            GroupBox3.Text = "Operations Of " & productcode
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ProductsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductsBindingNavigatorSaveItem.Click
        Me.Cursor = Cursors.WaitCursor
        mysig.disabletrigger("trg_UpdateCTVals", "OperationCycleTime")

        Me.Validate()
        OperationMachinesBindingSource.EndEdit()
        OperationMachinesTableAdapter.Update(DataSetMaster.OperationMachines)
        Try
            OperationCycleTimeBindingSource.EndEdit()
            OperationCycleTimeTableAdapter.Update(DataSetMaster.OperationCycleTime)
        Catch ex As Exception
            MessageBox.Show("Values Cannot be 0", "Oops", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            mysig.enabletrigger("trg_UpdateCTVals", "OperationCycleTime")
            mysig.redocalculationsforCT()
        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub ButtonADDCT_Click(sender As Object, e As EventArgs) Handles ButtonADDCT.Click
        mysig.AppendOperationCT(OperationDataGridView.CurrentRow.Cells("OperationID").Value, TextBoxManCT.Text, ComboBoxMachineName.Text, TextBoxMachineCT.Text, TextBoxChangeOverTime.Text, TextBoxXups.Text, TextBoxNoOfPallets.Text, TextBoxNoOfWorkStations.Text, TextBoxEfficiencyFactor.Text)
        TextBoxManCT.Clear()
        TextBoxMachineCT.Clear()
        TextBoxChangeOverTime.Clear()
        TextBoxXups.Clear()
        TextBoxNoOfPallets.Clear()
        TextBoxNoOfWorkStations.Clear()
        TextBoxEfficiencyFactor.Clear()
        updateschart()
    End Sub

    Private Sub OperationDataGridView_SelectionChanged(sender As Object, e As EventArgs) Handles OperationDataGridView.SelectionChanged
        Try
            Dim OperationID = OperationDataGridView.CurrentRow.Cells("OperationID").Value
            Dim Stage = OperationDataGridView.CurrentRow.Cells("OperationName").Value
            infolbl.Text = "Adding CT for Operation: " & Stage
            Me.OperationCycleTimeTableAdapter.Fill(Me.DataSetMaster.OperationCycleTime, OperationID)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        If lastActiveDataGridView Is Nothing Then
            MessageBox.Show("No active DataGridView.")
            Exit Sub
        End If
        Dim bs As New BindingSource
        bs.DataSource = lastActiveDataGridView.DataSource
        Dim dgv As DataGridView = lastActiveDataGridView
        If dgv.RowCount = 0 Then Exit Sub
        Dim col As DataGridViewColumn
        col = dgv.CurrentCell.OwningColumn
        Dim filterTxt As String = ""
        If filterTxt.Length = 0 Then
            filterTxt = "("
        Else
            filterTxt = filterTxt & " AND ("
        End If
        Dim splitArr() As String = Split(txtFilter.Text, ";")
        For i = 0 To UBound(splitArr)
            If col.ValueType.ToString.Contains("String") Then
                filterTxt = filterTxt & col.DataPropertyName.ToString & " LIKE '%" & splitArr(i) & "%' OR "
            Else
                filterTxt = filterTxt & col.DataPropertyName.ToString & " = " & splitArr(i) & " OR "
            End If
        Next
        filterTxt = filterTxt.Remove(filterTxt.Length - 4) & ")"
        bs.Filter = filterTxt
        dgv.DataSource = bs
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub ProductsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ProductsDataGridView.CellEnter
        Dim col As DataGridViewColumn
        col = ProductsDataGridView.CurrentCell.OwningColumn
        Filtergrp.Text = "Filter by " & col.DataPropertyName.ToString
        lastActiveDataGridView = ProductsDataGridView
    End Sub

    Private Sub ProductFamilyDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ProductFamilyDataGridView.CellEnter
        Dim col As DataGridViewColumn
        col = ProductFamilyDataGridView.CurrentCell.OwningColumn
        Filtergrp.Text = "Filter by " & col.DataPropertyName.ToString
        lastActiveDataGridView = ProductFamilyDataGridView
    End Sub

    Private Sub OperationDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles OperationDataGridView.CellEnter
        Dim col As DataGridViewColumn
        col = OperationDataGridView.CurrentCell.OwningColumn
        Filtergrp.Text = "Filter by " & col.DataPropertyName.ToString
        lastActiveDataGridView = OperationDataGridView
    End Sub

    Private Sub OperationCycleTimeDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs)
        Dim col As DataGridViewColumn
        col = OperationCycleTimeDataGridView.CurrentCell.OwningColumn
        Filtergrp.Text = "Filter by " & col.DataPropertyName.ToString
        lastActiveDataGridView = OperationCycleTimeDataGridView
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        Dim bs As New BindingSource
        bs.DataSource = lastActiveDataGridView.DataSource
        bs.RemoveFilter()
        txtFilter.Text = ""
        Me.Refresh()
    End Sub

    Sub updateschart()
        Dim data As New Dictionary(Of String, Double)
        Dim ctavailablecount = mysig.CTavailablecount
        Dim opcount = mysig.Operationscount
        data.Add("Updated: " & ctavailablecount, ctavailablecount)
        data.Add("Pending: " & opcount - ctavailablecount, opcount - ctavailablecount)
        Chart1.Series("Series1").Points.Clear()
        For Each kvp As KeyValuePair(Of String, Double) In data
            Chart1.Series("Series1").Points.AddXY(kvp.Key, kvp.Value)
        Next
        Chart1.ChartAreas(0).Area3DStyle.Enable3D = True
        Chart1.ChartAreas(0).Area3DStyle.Inclination = 45
        Chart1.ChartAreas(0).Area3DStyle.Rotation = 45
        Chart1.ChartAreas(0).Area3DStyle.Perspective = 10
        Chart1.ChartAreas(0).Area3DStyle.PointDepth = 100
        Chart1.ChartAreas(0).Area3DStyle.PointGapDepth = 100
        Chart1.BackColor = Color.Transparent
        Chart1.ChartAreas(0).BackColor = Color.Transparent
        Chart1.ChartAreas(0).BackSecondaryColor = Color.Transparent
        Chart1.ChartAreas(0).ShadowColor = Color.Transparent
        Chart1.Series("Series1").BackSecondaryColor = Color.Transparent
        Chart1.Series("Series1")("PieDrawingStyle") = "SoftEdge"
        Chart1.Legends(0).BackColor = Color.Transparent
    End Sub

    Private Sub FormCTMaster_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        mysig.CloseConnection()
    End Sub

    Private Sub PlanFGstxtbox_TextChanged(sender As Object, e As EventArgs) Handles PlanFGstxtbox.TextChanged
        Dim bs As New BindingSource
        bs.DataSource = FGsDataGridView.DataSource
        bs.Filter = "productcode like '%" & PlanFGstxtbox.Text & "%'"
        FGsDataGridView.DataSource = bs
    End Sub

    Private Sub BtnMoveToPlan_Click(sender As Object, e As EventArgs) Handles BtnMoveToPlan.Click
        Dim row As DataGridViewRow
        Try
            row = FGsDataGridView.SelectedRows(0)
        Catch ex As Exception
            MsgBox("None Selected")
            Exit Sub
        End Try
        Try
            mysig.moveFGtoPlanSheet(row.Cells("FGsProductID").Value, row.Cells("FGsProductCode").Value)
        Catch ex As Exception
            MsgBox(row.Cells("FGsProductCode").Value & " is alredy prensent in plan sheet")
            Exit Sub
        End Try

        Tbl_CTMasterPlanTableAdapter.Fill(DataSetMaster.Tbl_CTMasterPlan)
    End Sub

    Private Sub btnSavePlan_Click(sender As Object, e As EventArgs) Handles btnSavePlan.Click
        Tbl_CTMasterPlanBindingSource.EndEdit()
        Tbl_CTMasterPlanTableAdapter.Update(DataSetMaster.Tbl_CTMasterPlan)
        MsgBox("Changes Saved.")
    End Sub

    Private Sub btnApplyPlan_Click(sender As Object, e As EventArgs) Handles btnApplyPlan.Click
        If MessageBox.Show("Old Plan will be no more available", "Are you sure", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        lblStatus.Text = "Disabling trigger..."
        lblStatus.Refresh()

        mysig.disabletrigger("trg_UpdateCTVals", "OperationCycleTime")

        lblStatus.Text = "Calculating total steps..."
        lblStatus.Refresh()

        Dim totalSteps As Integer = 0
        For Each row As DataGridViewRow In Tbl_CTMasterPlanDataGridView.Rows
            Dim fgID = row.Cells("PlanProductID").Value
            Dim productfamilyidlist As List(Of Integer) = mysig.getProductFamilyForAnFG(fgID)
            For Each ProductID As Integer In productfamilyidlist
                Dim operationidsforfg = mysig.getoperationIdsForAProduct(ProductID)
                totalSteps += operationidsforfg.Count
            Next
        Next

        ProgressBarApplyPlan.Minimum = 0
        ProgressBarApplyPlan.Maximum = totalSteps
        ProgressBarApplyPlan.Value = 0
        ProgressBarApplyPlan.Step = 1
        ProgressBarApplyPlan.Visible = True

        lblStatus.Text = "Resetting Operation Cycle Time Plan..."
        lblStatus.Refresh()

        mysig.resetOperationCycleTimePlan()
        mysig.resetOperationCycleTimePlanTacttime()

        Dim stepsCompleted As Integer = 0

        lblStatus.Text = "Applying plan..."
        lblStatus.Refresh()

        For Each row As DataGridViewRow In Tbl_CTMasterPlanDataGridView.Rows
            Dim fgID = row.Cells("PlanProductID").Value
            Dim productfamilyidlist As New List(Of Integer)
            productfamilyidlist = mysig.getProductFamilyForAnFG(fgID)
            Dim planlist As New List(Of Integer)
            For i = 1 To 12
                Try
                    planlist.Add(row.Cells("Plan" & i).Value)
                Catch ex As Exception
                    planlist.Add(0)
                End Try
            Next
            For Each ProductID As Integer In productfamilyidlist
                Dim operationidsforfg = mysig.getoperationIdsForAProduct(ProductID)
                For Each operatioid In operationidsforfg
                    stepsCompleted += 1
                    lblStatus.Text = $"Applying plan for Operation ID: {operatioid}... ({stepsCompleted}/{totalSteps} done, {totalSteps - stepsCompleted} remaining)"
                    lblStatus.Refresh()

                    mysig.applyOperationCycleTimePlan(operatioid, planlist)
                    ProgressBarApplyPlan.PerformStep()
                Next
            Next
        Next

        lblStatus.Text = "Enabling trigger..."
        lblStatus.Refresh()

        mysig.enabletrigger("trg_UpdateCTVals", "OperationCycleTime")

        lblStatus.Text = "Redoing calculations for CT...Please Wait"
        lblStatus.Refresh()

        mysig.redocalculationsforCT()

        ProgressBarApplyPlan.Visible = False
        Me.Cursor = Cursors.Default

        lblStatus.Text = "Plan applied successfully."
        MessageBox.Show("Plan applied successfully.")
    End Sub
End Class