Public Class FrmPackPlan

    Dim mySig As New SigmaDataHandler

    Private Sub ProductsForPlanningBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductsForPlanningBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.ProductsForPlanningBindingSource.EndEdit()
        Me.ProductsForPlanningTableAdapter.Update(Me.DataSetPlanning.ProductsForPlanning)
        Me.PackPlanBindingSource.EndEdit()
        Me.PackPlanTableAdapter.Update(Me.DataSetPlanning.PackPlan)
    End Sub

    Private Sub FrmPackPlan_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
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

    Private Sub FrmPackPlan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProductionCellsListTableAdapter.Fill(Me.DataSetPlanning.ProductionCellsList)
        Me.ProductsListTableAdapter.Fill(Me.DataSetPlanning.ProductsList)
        Me.PackPlanTableAdapter.Fill(Me.DataSetPlanning.PackPlan)
        Me.ProductsForPlanningTableAdapter.Fill(Me.DataSetPlanning.ProductsForPlanning)
        mySig.OpenConnection()
    End Sub

    Private Sub ProductsForPlanningDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ProductsForPlanningDataGridView.CellEnter
        Dim col As DataGridViewColumn = ProductsForPlanningDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.HeaderText.ToString
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Dim dgv As DataGridView = Me.ProductsForPlanningDataGridView
        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
        ProductsForPlanningBindingSource.RemoveFilter()
        If col.ValueType.ToString.Contains("String") Then
            Me.ProductsForPlanningBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
        Else
            Me.ProductsForPlanningBindingSource.Filter = col.DataPropertyName.ToString & " = " & txtFilter.Text
        End If
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub btnPrdCells_Click(sender As Object, e As EventArgs) Handles btnPrdCells.Click
        FrmProductionCells.Close()
        FrmProductionCells.ShowDialog()
    End Sub

    Private Sub DateTimePickerFromDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerFromDate.ValueChanged
        txtFromDate.Text = Format(DateTimePickerFromDate.Value, "dd-MMM-yyyy")
    End Sub

    Private Sub btnUpdateWip_Click(sender As Object, e As EventArgs) Handles btnUpdateWip.Click
        If MsgBox("Existing WIP quantities will be deleted before updating WIP. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.No Then
            Exit Sub
        End If
        Me.DataSetPlanning.ProductsForPlanning.Clear()
        Application.DoEvents()
        mySig.updateWipForPackPlan()
        Me.ProductsForPlanningTableAdapter.Fill(Me.DataSetPlanning.ProductsForPlanning)
        MsgBox("WIP updated. You can modify the shop floor WIP quantity required for pack plan", MsgBoxStyle.Information)
    End Sub

    Private Sub BtnCreatePackPlan_Click(sender As Object, e As EventArgs) Handles BtnCreatePackPlan.Click
        If txtFromDate.MaskCompleted = False Then
            MsgBox("Update the start date", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Existing pack plan will be deleted before creating new pack plan. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.No Then
            Exit Sub
        End If

        saveData()
        mySig.deletePackPlan()
        Me.DataSetPlanning.PackPlan.Clear()
        Application.DoEvents()

        'Create production cells and number of planned shifts dictionary 
        Dim prdCellsNbShiftsDic As New Dictionary(Of String, Integer)
        prdCellsNbShiftsDic.Clear()
        prdCellsNbShiftsDic = mySig.getPrdCellsNbShifts()

        'Create production cells and Pack Plan Start Days For SMT WIP dictionary
        Dim prdCellsSmtStartDaysDic As New Dictionary(Of String, Integer)
        prdCellsSmtStartDaysDic.Clear()
        prdCellsSmtStartDaysDic = mySig.getPrdCellsNbDaysForSmtWip()

        'Create production cells list
        Dim cellsDic As New Dictionary(Of String, String)
        cellsDic.Clear()
        For Each row As DataGridViewRow In ProductsForPlanningDataGridView.Rows
            If Not cellsDic.ContainsKey(row.Cells("ProductionCell").Value) Then
                cellsDic.Add(row.Cells("ProductionCell").Value, row.Cells("ProductionCell").Value)
            End If
        Next

        'Create sub assembly list for main products
        Dim mainPrdSaListDic As New Dictionary(Of String, List(Of String))
        mainPrdSaListDic.Clear()
        mainPrdSaListDic = mySig.getSubAssemblyListForMainProducts()

        Dim prdCodeSfWipDic As New Dictionary(Of String, Long) 'create shop floor wip dictionary
        prdCodeSfWipDic.Clear()
        For Each row As DataGridViewRow In ProductsForPlanningDataGridView.Rows
            If Not IsDBNull(row.Cells("ShopFloorWipForPackPlan").Value) Then
                prdCodeSfWipDic.Add(row.Cells("ProductCode").Value, row.Cells("ShopFloorWipForPackPlan").Value)
            End If
        Next

        Dim prdCodeSmtWipDic As New Dictionary(Of String, Long) 'create SMT wip dictionary
        prdCodeSmtWipDic.Clear()
        For Each row As DataGridViewRow In ProductsForPlanningDataGridView.Rows
            If Not IsDBNull(row.Cells("SmtWipForPackPlan").Value) Then
                prdCodeSmtWipDic.Add(row.Cells("ProductCode").Value, row.Cells("SmtWipForPackPlan").Value)
            End If
        Next

        PackPlanDataGridView.CurrentCell = PackPlanDataGridView("PlanDate", 0) 'select first row
        For Each kvp As KeyValuePair(Of String, String) In cellsDic
            ProductsForPlanningBindingSource.RemoveFilter()
            ProductsForPlanningBindingSource.Filter = "ProductionCell = '" & kvp.Key & "'"
            Application.DoEvents()

            Dim startDate As Date = CDate(txtFromDate.Text)
            Dim planDays As Integer = 91 '13 weeks pack plan
            Dim planShift As Integer = 1

            Dim nbShiftPerDay As Integer = prdCellsNbShiftsDic.Item(kvp.Key)

            For i = 1 To planDays * nbShiftPerDay
                If planShift > nbShiftPerDay Then
                    startDate = startDate.AddDays(1)
                    If startDate.DayOfWeek = DayOfWeek.Sunday Then
                        startDate = startDate.AddDays(1)
                    End If
                    planShift = 1
                End If

                Dim percentageSgrTakenAway As Double = 0
                Dim saPrdList As New List(Of String)
                For Each row As DataGridViewRow In ProductsForPlanningDataGridView.Rows
                    If Not IsDBNull(row.Cells("SGR").Value) And Not IsDBNull(row.Cells("ShopFloorWipForPackPlan").Value) Then
                        Dim wipQty As Long = prdCodeSfWipDic(row.Cells("ProductCode").Value)

                        'Check if sub assemblies available for this product. If available take the min of sub assembly wip
                        saPrdList.Clear()
                        If mainPrdSaListDic.ContainsKey(row.Cells("ProductCode").Value) Then
                            'MsgBox("Stop")
                            saPrdList = mainPrdSaListDic.Item(row.Cells("ProductCode").Value)
                            Dim saWip As Long = wipQty
                            For k = 0 To saPrdList.Count - 1
                                If prdCodeSfWipDic.ContainsKey(saPrdList(k)) Then 'if sub-assembly wip is updated then take the min of SA wip, else take the main assembly wip
                                    saWip = prdCodeSfWipDic(saPrdList(k))
                                End If
                                If saWip < wipQty Then
                                    wipQty = saWip
                                End If
                            Next
                        End If
                        'End of sub-assembly wip look up ----

                        Dim shiftGoRate As Long = row.Cells("SGR").Value
                        Dim plannedShiftsPerDay As Integer = nbShiftPerDay
                        For j = 1 To plannedShiftsPerDay
                            If wipQty > 0 Then
                                PackPlanDataGridView.CurrentRow.Cells("PlanDate").Value = startDate
                                PackPlanDataGridView.CurrentRow.Cells("Shift").Value = planShift
                                PackPlanDataGridView.CurrentRow.Cells("PackPlanProductID").Value = row.Cells("ProductID").Value
                                If wipQty >= shiftGoRate Then
                                    PackPlanDataGridView.CurrentRow.Cells("PackPlanQty").Value = CLng(shiftGoRate * (1 - percentageSgrTakenAway))
                                    wipQty = wipQty - (CLng(shiftGoRate * (1 - percentageSgrTakenAway)))
                                    planShift = planShift + 1
                                    percentageSgrTakenAway = 0
                                Else
                                    PackPlanDataGridView.CurrentRow.Cells("PackPlanQty").Value = wipQty
                                    percentageSgrTakenAway = wipQty / shiftGoRate
                                    wipQty = 0
                                End If

                                If mainPrdSaListDic.ContainsKey(row.Cells("ProductCode").Value) Then 'Reduce the sub assembly wip
                                    For n = 0 To saPrdList.Count - 1
                                        If prdCodeSfWipDic.ContainsKey(saPrdList(n)) Then
                                            prdCodeSfWipDic(saPrdList(n)) = prdCodeSfWipDic(saPrdList(n)) - CLng(PackPlanDataGridView.CurrentRow.Cells("PackPlanQty").Value)
                                        End If
                                    Next
                                End If

                                PackPlanBindingSource.EndEdit()
                                PackPlanDataGridView.CurrentCell = PackPlanDataGridView("PlanDate", PackPlanDataGridView.CurrentRow.Index + 1) 'goto next row
                                Application.DoEvents()

                            End If
                            If planShift > nbShiftPerDay Then Exit For
                        Next
                        prdCodeSfWipDic(row.Cells("ProductCode").Value) = wipQty 'update wip qty in dictionary
                    End If
                    If planShift > nbShiftPerDay Then Exit For
                Next
            Next

            'SMT pack plan starts from 'Start Date' + smtPackPlanStartDays days **************
            Dim smtPackPlanStartDays As Double = CDbl(prdCellsSmtStartDaysDic.Item(kvp.Key))
            Dim smtPackPlanStartDate As Date = CDate(txtFromDate.Text).AddDays(smtPackPlanStartDays)
            If startDate > smtPackPlanStartDate Then 'if the last plan date of backend pack plan is greater than SMT start date  
                smtPackPlanStartDate = startDate
            End If
            planDays = 84 '12 weeks
            planShift = 1

            For i = 1 To planDays * nbShiftPerDay
                If planShift > nbShiftPerDay Then
                    smtPackPlanStartDate = smtPackPlanStartDate.AddDays(1)
                    If smtPackPlanStartDate.DayOfWeek = DayOfWeek.Sunday Then
                        smtPackPlanStartDate = smtPackPlanStartDate.AddDays(1)
                    End If
                    planShift = 1
                End If

                Dim percentageSgrTakenAway As Double = 0
                For Each row As DataGridViewRow In ProductsForPlanningDataGridView.Rows
                    If Not IsDBNull(row.Cells("SGR").Value) And Not IsDBNull(row.Cells("SmtWipForPackPlan").Value) Then
                        Dim wipQty As Long = prdCodeSmtWipDic(row.Cells("ProductCode").Value)
                        Dim shiftGoRate As Long = row.Cells("SGR").Value
                        Dim plannedShiftsPerDay As Integer = nbShiftPerDay
                        For j = 1 To plannedShiftsPerDay
                            If wipQty > 0 Then
                                PackPlanDataGridView.CurrentRow.Cells("PlanDate").Value = smtPackPlanStartDate
                                PackPlanDataGridView.CurrentRow.Cells("Shift").Value = planShift
                                PackPlanDataGridView.CurrentRow.Cells("PackPlanProductID").Value = row.Cells("ProductID").Value
                                If wipQty >= shiftGoRate Then
                                    PackPlanDataGridView.CurrentRow.Cells("PackPlanQty").Value = CLng(shiftGoRate * (1 - percentageSgrTakenAway))
                                    wipQty = wipQty - (CLng(shiftGoRate * (1 - percentageSgrTakenAway)))
                                    planShift = planShift + 1
                                    percentageSgrTakenAway = 0
                                Else
                                    PackPlanDataGridView.CurrentRow.Cells("PackPlanQty").Value = wipQty
                                    percentageSgrTakenAway = wipQty / shiftGoRate
                                    wipQty = 0
                                End If

                                PackPlanBindingSource.EndEdit()
                                PackPlanDataGridView.CurrentCell = PackPlanDataGridView("PlanDate", PackPlanDataGridView.CurrentRow.Index + 1) 'goto next row
                                Application.DoEvents()

                            End If
                            If planShift > nbShiftPerDay Then Exit For
                        Next
                        prdCodeSmtWipDic(row.Cells("ProductCode").Value) = wipQty 'update wip qty in dictionary
                    End If
                    If planShift > nbShiftPerDay Then Exit For
                Next
            Next
            'End of SMT pack plan ****************

        Next
        ProductsForPlanningBindingSource.RemoveFilter()
        PackPlanDataGridView.CurrentCell = PackPlanDataGridView("PlanDate", 0) 'select first row

        saveData()







        'For Each row As DataGridViewRow In ProductsForPlanningDataGridView.Rows
        '    If row.IsNewRow Then Exit For
        '    If Not IsDBNull(row.Cells("ShopFloorWipForPackPlan").Value) Then
        '        Dim wipQty As Long = row.Cells("ShopFloorWipForPackPlan").Value
        '        Dim shiftGoRate As Long = row.Cells("SGR").Value
        '        Do While wipQty > 0
        '            PackPlanDataGridView.CurrentRow.Cells("PackPlanProductID").Value = row.Cells("ProductID").Value
        '            If wipQty > shiftGoRate Then
        '                PackPlanDataGridView.CurrentRow.Cells("PackPlanQty").Value = shiftGoRate
        '                wipQty = wipQty - shiftGoRate
        '            Else
        '                PackPlanDataGridView.CurrentRow.Cells("PackPlanQty").Value = wipQty
        '                wipQty = 0
        '            End If
        '            PackPlanDataGridView.CurrentCell = PackPlanDataGridView("PlanDate", PackPlanDataGridView.CurrentRow.Index + 1) 'goto next row
        '            Application.DoEvents()
        '        Loop
        '    End If
        'Next

    End Sub


    Private Sub btnReleasePlan_Click(sender As Object, e As EventArgs) Handles btnReleasePlan.Click
        saveData()
        If Not txtWeekNb.MaskCompleted Then
            MsgBox("Enter the week number", MsgBoxStyle.Information)
            Exit Sub
        End If

        If mySig.isPlanReleasedForWeek(txtWeekNb.Text) Then
            MsgBox("Plan already released for week number " & txtWeekNb.Text, MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Are you sure you want to release the plan for week " & txtWeekNb.Text & "?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then
            Exit Sub
        End If

        Dim weekPlanStartDate As Date = CDate(PackPlanDataGridView("PlanDate", 0).Value)
        Dim weekPlanEndDate As Date = weekPlanStartDate.AddDays(6)
        mySig.PlanMasterAppend(CLng(txtWeekNb.Text), weekPlanStartDate, weekPlanEndDate)
    End Sub

End Class