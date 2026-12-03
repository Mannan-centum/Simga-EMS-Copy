Imports System.Text
Imports System.Net.Mail
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports DomainLoginInAppication
Imports System.Threading

Public Class FrmProductMaster

    Dim copiedLines As New List(Of String)
    Dim SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
    Dim mySig As New SigmaDataHandler
    Dim productandwocount As New Dictionary(Of Integer, Integer)


    Private Sub ProductsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductsBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.ProductsBindingSource.EndEdit()
        Me.ProductsTableAdapter.Update(Me.DataSetMaster.Products)
        Me.OperationBindingSource.EndEdit()
        Me.OperationTableAdapter.Update(Me.DataSetMaster.Operation)
        Me.ProductDateCodePatternsBindingSource.EndEdit()
        Me.ProductDateCodePatternsTableAdapter.Update(Me.DataSetMaster.ProductDateCodePatterns)
        Me.OperationSubAssembliesBindingSource.EndEdit()
        Me.OperationSubAssembliesTableAdapter.Update(Me.DataSetMaster.OperationSubAssemblies)
        Me.ProductLabelsBindingSource.EndEdit()
        Me.ProductLabelsTableAdapter.Update(Me.DataSetMaster.ProductLabels)
        Me.OperationSICBindingSource.EndEdit()
        Me.OperationSICTableAdapter.Update(Me.DataSetMaster.OperationSIC)
        Me.TblProductConsumablesBindingSource.EndEdit()
        Me.TblProductConsumablesTableAdapter.Update(Me.DataSetMaster.TblProductConsumables)
        Me.Tbl_StageLabelVariablesBindingSource.EndEdit()
        Me.Tbl_StageLabelVariablesTableAdapter.Update(Me.DataSetMaster.Tbl_StageLabelVariables)
        Me.OperationPalletConfigBindingSource.EndEdit()
        Me.OperationPalletConfigTableAdapter.Update(Me.DataSetMaster.OperationPalletConfig)
        Me.Refresh()
    End Sub

    Private Sub FrmProductMaster_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        saveData()
        mySig.CloseConnection()
    End Sub


    Private Sub FrmProductMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()
        'TODO: This line of code loads data into the 'DataSetMaster.ParametersMaster' table. You can move, or remove it, as needed.
        Me.ParametersMasterTableAdapter.Fill(Me.DataSetMaster.ParametersMaster)
        Me.TblProductConsumablesTableAdapter.Fill(Me.DataSetMaster.TblProductConsumables)
        Me.OperationSICTableAdapter.Fill(Me.DataSetMaster.OperationSIC)
        Me.OtherLinkItemsListTableAdapter.Fill(Me.DataSetMaster.OtherLinkItemsList)
        Me.ProductLabelsTableAdapter.Fill(Me.DataSetMaster.ProductLabels)
        Me.OperationMasterListTableAdapter.Fill(Me.DataSetMaster.OperationMasterList)
        Me.ProductCodesListTableAdapter.Fill(Me.DataSetMaster.ProductCodesList)
        Me.OperationSubAssembliesTableAdapter.Fill(Me.DataSetMaster.OperationSubAssemblies)
        Me.ProductDateCodePatternsTableAdapter.Fill(Me.DataSetMaster.ProductDateCodePatterns)
        Me.ProductTypeListTableAdapter.Fill(Me.DataSetMaster.ProductTypeList)
        Me.MachinesListTableAdapter.Fill(Me.DataSetMaster.MachinesList)
        Me.ProjectsListTableAdapter.Fill(Me.DataSetMaster.ProjectsList)
        Me.ProductionCellsListTableAdapter.Fill(Me.DataSetMaster.ProductionCellsList)
        Try
            Me.ProductsTableAdapter.Fill(Me.DataSetMaster.Products)
        Catch ex As Exception

        End Try

        Me.ProductsBindingSource.MoveLast()
        If Not IsNumeric(ProductIDTextBox.Text) Then Exit Sub
        Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, CInt(ProductIDTextBox.Text))
        Me.Tbl_StageLabelVariablesTableAdapter.Fill(Me.DataSetMaster.Tbl_StageLabelVariables, CInt(ProductIDTextBox.Text))

        Me.AutoScroll = True

        If currentUserDbRoles.Contains("Sig_ProductSecondLevelApprover") Then
            BtnSeconlvlaprv.Enabled = True
            diviationCheckBox.Visible = True
        Else
            BtnSeconlvlaprv.Enabled = False
        End If

        If currentUserDbRoles.Contains("Sig_AppendCompMasterFromProductBom") Then
            Refreshcompbtn.Visible = True
        End If


        GenerateBtn.Visible = False


        cmbDataKeys.Visible = False
        cmbPrdCodeList.SelectedIndex = -1
        cmbOtherSA.SelectedIndex = -1
        productandwocount = mySig.FAI()
        FrmWorkOrder.ProductListTableAdapter.Fill(FrmWorkOrder.DataSetPPC.ProductList)
        cmbProducts.DataSource = FrmWorkOrder.DataSetPPC.ProductList
        cmbProducts.Refresh()

    End Sub

    Private Sub btnSelectSmtLines_Click(sender As Object, e As EventArgs) Handles btnSelectSmtLines.Click
        If ProductsBindingSource.Current Is Nothing Then
            MessageBox.Show("Select or create a product first.", "SMT Line", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using picker As New MultiSelectDropdown()
            picker.Text = "Select SMT Line(s)"
            picker.StartPosition = FormStartPosition.CenterParent
            picker.AvailableOptions = New List(Of String) From {"Line-1", "Line-2", "Line-3", "Line-3_ASMPT", "Line-4", "Line-5"}
            picker.LoadOptions(SMTLineTextBox.Text.Replace(";", ","))   ' pre-tick saved lines
            If picker.ShowDialog(Me) = DialogResult.OK Then
                SMTLineTextBox.Text = String.Join(";", picker.SelectedValues)   ' e.g. "Line-1;Line-2"
                SMTLineTextBox.DataBindings("Text").WriteValue()               ' push into the bound Products row
            End If
        End Using
    End Sub

    ' Loads the single-select Selective Line combo from the current product row.
    ' Legacy multi-values (e.g. "Selective Line 1;Selective Line 2") display blank but are left untouched.
    Private Sub LoadSelectiveLineCombo()
        Dim cur As String = ""
        Dim drv = TryCast(ProductsBindingSource.Current, DataRowView)
        If drv IsNot Nothing AndAlso Not IsDBNull(drv("SelectiveLine")) Then cur = drv("SelectiveLine").ToString()
        If cmbSelectiveLine.Items.Contains(cur) Then
            cmbSelectiveLine.SelectedItem = cur
        Else
            cmbSelectiveLine.SelectedIndex = -1
        End If
    End Sub

    Private Sub cmbSelectiveLine_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cmbSelectiveLine.SelectionChangeCommitted
        Dim drv = TryCast(ProductsBindingSource.Current, DataRowView)
        If drv IsNot Nothing Then drv("SelectiveLine") = cmbSelectiveLine.Text   ' persisted with the normal product save
    End Sub

    Private Sub ProductsBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles ProductsBindingSource.CurrentChanged
        'If Not IsNumeric(ProductIDTextBox.Text) Then Exit Sub
        'Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, CInt(ProductIDTextBox.Text))

        'If currentUserDbRoles.Contains("Sig_Product_Approver") Then 'Product approvers cannot edit product master
        '    btnAddNew.Enabled = False
        '    btnEditProduct.Enabled = False
        '    toggleControls(False)
        'Else
        '    If ApprovedByTextBox.TextLength = 0 Then 'Un-approved product. Allow editing
        '        toggleControls(True)
        '    Else 'Approved product. Don't allow editing
        '        toggleControls(False)
        '    End If
        'End If
        LoadSelectiveLineCombo()
        _LoadOperations()
    End Sub

    Private Sub _LoadOperations()
        If Not IsNumeric(ProductIDTextBox.Text) Then Exit Sub
        Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, CInt(ProductIDTextBox.Text))
        showExampleSerialNbString()

        If currentUserDbRoles.Contains("Sig_Product_Approver") Then 'Product approvers cannot edit product master
            btnAddNew.Enabled = False
            btnEditProduct.Enabled = False
            toggleControls(False)
        Else
            If ApprovedByTextBox.TextLength = 0 Then 'Un-approved product. Allow editing
                toggleControls(True)
                Try
                    If mySig.CheckOperationExists(ProductIDTextBox.Text) = 0 Then
                        BtnCopyOperations.Enabled = True
                    Else
                        BtnCopyOperations.Enabled = False
                    End If
                Catch ex As Exception
                    BtnCopyOperations.Enabled = False
                End Try
            Else 'Approved product. Don't allow editing
                toggleControls(False)
            End If

            'If ProjectComboBox.Text.Contains("Thales") Then 'temp
            '    toggleControls(True)
            'End If

        End If
        Me.Tbl_StageLabelVariablesTableAdapter.Fill(Me.DataSetMaster.Tbl_StageLabelVariables, CInt(ProductIDTextBox.Text))
    End Sub

    Private Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        toggleFiltering(False)
        Me.ProductsBindingSource.RemoveFilter()
        Me.ProductsBindingSource.AddNew()
        Me.ProductionCellComboBox.SelectedIndex = -1
        Me.ProjectComboBox.SelectedIndex = -1
        Me.ProductTypeComboBox.SelectedIndex = -1
        ProductCodeTextBox.Focus()
        Dim checkboxColumnIndex As Integer = 5

        ' Check if the checkbox column index is valid
        If checkboxColumnIndex >= 0 AndAlso checkboxColumnIndex < OperationDataGridView.Columns.Count Then
            ' Set the checkbox value to True for the newly added row
            OperationDataGridView.Rows(OperationDataGridView.Rows.Count - 1).Cells(checkboxColumnIndex).Value = True

        End If
    End Sub

    Private Sub toggleFiltering(ByVal isVisible As Boolean)
        If isVisible = True Then
            txtPrdCodeFilter.Visible = True
            txtPrdDescFilter.Visible = True
            txtProjectFilter.Visible = True
        Else
            txtPrdCodeFilter.Visible = False
            txtPrdDescFilter.Visible = False
            txtProjectFilter.Visible = False
        End If
    End Sub

    Private Sub OperationDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles OperationDataGridView.CellEnter
        'If OperationDataGridView.CurrentCell.ReadOnly = True Then SendKeys.Send("{TAB}")
        Dim dgv As DataGridView = Me.OperationDataGridView


        If dgv.CurrentCell.OwningColumn.Name = "LockedHours" Then
            dgv.CurrentCell.ReadOnly = True
        End If

        If OperationDataGridView.CurrentCell.OwningColumn.Name = "TravellerDescription" Then 'do not allow adding traveller description if there is no stage booking in this operation
            If btnCreateStage.Enabled = True Then 'editable product
                Dim stg As String = TryCast(OperationDataGridView.CurrentRow.Cells("Stage").Value, String)
                If stg Is Nothing Then stg = ""
                If stg.Length = 0 Then
                    OperationDataGridView.CurrentCell.ReadOnly = True
                Else
                    OperationDataGridView.CurrentCell.ReadOnly = False
                End If
            End If
        End If

        If IsDBNull(OperationDataGridView.CurrentRow.Cells("OperationName").Value) Then
            Me.opLabel.Text = ""
        Else
            Me.opLabel.Text = OperationDataGridView.CurrentRow.Cells("OperationName").Value
        End If
        Dim opId As Long = dgv.CurrentRow.Cells("OperationID").Value
        Me.OperationPalletConfigTableAdapter.Fill(Me.DataSetMaster.OperationPalletConfig, opId)
        OperationIDTextBox.Text = opId
    End Sub

    Private Sub OperationDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles OperationDataGridView.CellEndEdit
        Dim dgv As DataGridView = Me.OperationDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "OperationName" Then
            Dim opName As String = TryCast(dgv.CurrentRow.Cells("OperationName").Value, String)
            If opName Is Nothing Then opName = ""
            If opName = "" Then Exit Sub
            Dim stageArr() As String = Split(mySig.getStageDetailsForAOpName(dgv.CurrentRow.Cells("OperationName").Value), "!!")
            dgv.CurrentRow.Cells("Stage").Value = stageArr(0)
            dgv.CurrentRow.Cells("StageGroup").Value = stageArr(1)
            If dgv.CurrentRow.Cells("OperationName").Value = "ETL TOF FUNCTIONAL TEST" Then

                dgv.CurrentRow.Cells("CTQs").Value = "Ensure After testing Respective License key is placed on the respective PCBAs (Red, Green, White-4)"
            End If
            'update process parameter if the operation is changed
            'Disabled - 2.0.0.56 - 09/05/2017
            'If Not IsDBNull(dgv.CurrentRow.Cells("UpdatedDate").Value) Then
            '    saveData()
            '    Dim opId As Long = dgv.CurrentRow.Cells("OperationID").Value
            '    mySig.createOpParameters(opId)
            '    Me.OperationSubAssembliesTableAdapter.Fill(Me.DataSetMaster.OperationSubAssemblies)
            'End If
        End If

        If IsDBNull(dgv.CurrentRow.Cells("YieldLossPercentage").Value) Then
            dgv.CurrentRow.Cells("YieldLossPercentage").Value = 0
        End If
        dgv.CurrentRow.Cells("UpdatedBy").Value = currentUserName
        dgv.CurrentRow.Cells("UpdatedDate").Value = Now
    End Sub

    Private Sub OperationDataGridView_Enter(sender As Object, e As EventArgs) Handles OperationDataGridView.Enter
        saveData()
        If ProductIDTextBox.TextLength > 0 Then
            If CLng(ProductIDTextBox.Text) > 0 Then
                toggleFiltering(True)
                Dim checkboxColumnIndex As Integer = 5

                ' Check if the checkbox column index is valid
                If checkboxColumnIndex >= 0 AndAlso checkboxColumnIndex < OperationDataGridView.Columns.Count Then
                    ' Set the checkbox value to True for the newly added row
                    OperationDataGridView.Rows(OperationDataGridView.Rows.Count - 1).Cells(checkboxColumnIndex).Value = True
                Else
                    OperationDataGridView.Rows(OperationDataGridView.Rows.Count - 1).Cells(checkboxColumnIndex).Value = False
                End If
            End If
        End If
    End Sub

    Private Sub ProductCodeTextBox_Enter(sender As Object, e As EventArgs) Handles ProductCodeTextBox.Enter
        If OperationDataGridView.Rows.Count > 1 Then
            Me.ProductCodeTextBox.ReadOnly = True
        Else
            Me.ProductCodeTextBox.ReadOnly = False
        End If
    End Sub

    Private Sub btnCopyRows_Click(sender As Object, e As EventArgs)


        Dim colCount As Integer = (Me.OperationDataGridView.ColumnCount) - 1

        copiedLines.Clear()

        For Each _row As DataGridViewRow In Me.OperationDataGridView.Rows
            If _row.Selected = True And Not _row.IsNewRow Then

                Dim rowStr = String.Empty

                For i = 0 To colCount
                    If _row.Cells(i).OwningColumn.Name = "OperationID" Or _row.Cells(i).OwningColumn.Name = "UpdatedBy" Or _row.Cells(i).OwningColumn.Name = "UpdatedDate" Then
                        'don't copy 'UpdatedBy' details
                    Else
                        If IsDBNull(_row.Cells(i).Value) Then
                            _row.Cells(i).Value = String.Empty
                        End If

                        rowStr = $"{rowStr}{_row.Cells(i).Value.ToString}|"

                    End If
                Next
                copiedLines.Add(rowStr)
            End If
        Next
    End Sub

    Private Sub btnPasteRows_Click(sender As Object, e As EventArgs)
        If copiedLines.Count > 0 Then
            Dim dgv As DataGridView = Me.OperationDataGridView

            'for each line
            OperationBindingSource.AddNew()
            For i As Integer = 0 To copiedLines.Count - 1
                'split the line into cells based on TAB character
                Dim CellsArray As String() = copiedLines(i).Split("|")
                'put the array values in gridview cells
                For n1 As Integer = 1 To dgv.ColumnCount - 1

                    Select Case dgv.Rows(dgv.RowCount - 2).Cells(n1).OwningColumn.Name
                        Case "UpdatedBy"
                            dgv.Rows(dgv.RowCount - 2).Cells(n1).Value = currentUserName
                        Case "UpdatedDate"
                            dgv.Rows(dgv.RowCount - 2).Cells(n1).Value = Now
                        Case Else
                            If CellsArray(n1 - 1).IsNullOrWhiteSpace() Then
                                dgv.Rows(dgv.RowCount - 2).Cells(n1).Value = DBNull.Value
                            Else
                                dgv.Rows(dgv.RowCount - 2).Cells(n1).Value = CellsArray(n1 - 1)
                            End If
                    End Select
                Next
                OperationBindingSource.EndEdit()
                If i <> copiedLines.Count - 1 Then OperationBindingSource.AddNew()
            Next
        End If
    End Sub

    Private Sub ProductDateCodePatternsDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles ProductDateCodePatternsDataGridView.KeyDown
        If ProductDateCodePatternsDataGridView.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.ProductDateCodePatternsDataGridView

            cli = My.Computer.Clipboard.GetText 'get the clip board contents
            Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters

            For i As Integer = 0 To UBound(LinesArray) - 1
                Dim CellsArray As String() = LinesArray(i).Split(vbTab)
                For j As Integer = 0 To dgv.ColumnCount - 1
                    Dim cellTxt As String = replaceControlChars(CellsArray(j))
                    If cellTxt.Length = 0 Then
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = DBNull.Value
                    Else
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt)
                    End If
                Next
                ProductDateCodePatternsBindingSource.EndEdit()
                dgv.CurrentCell = dgv("DateCodePattern", dgv.RowCount - 1) 'goto last record to commit the changes
            Next
        End If
    End Sub

    Private Sub ProductLabelsDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles ProductLabelsDataGridView.KeyDown
        If ProductLabelsDataGridView.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.ProductLabelsDataGridView

            cli = My.Computer.Clipboard.GetText 'get the clip board contents
            Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters

            For i As Integer = 0 To UBound(LinesArray) - 1
                Dim CellsArray As String() = LinesArray(i).Split(vbTab)
                For j As Integer = 0 To dgv.ColumnCount - 1
                    Dim cellTxt As String = replaceControlChars(CellsArray(j))
                    If cellTxt.Length = 0 Then
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = DBNull.Value
                    Else
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt)
                    End If
                Next
                ProductLabelsBindingSource.EndEdit()
                dgv.CurrentCell = dgv("LabelArtWorkName", dgv.RowCount - 1) 'goto last record to commit the changes
            Next
        End If
    End Sub

    Private Sub OperationSubAssembliesDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles OperationSubAssembliesDataGridView.KeyDown
        If OperationSubAssembliesDataGridView.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.OperationSubAssembliesDataGridView

            cli = My.Computer.Clipboard.GetText 'get the clip board contents
            Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters

            For i As Integer = 0 To UBound(LinesArray) - 1
                Dim CellsArray As String() = LinesArray(i).Split(vbTab)
                For j As Integer = 0 To dgv.ColumnCount - 1
                    Dim cellTxt As String = replaceControlChars(CellsArray(j))
                    If cellTxt.Length = 0 Then
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = DBNull.Value
                    Else
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt)
                    End If
                Next
                OperationSubAssembliesBindingSource.EndEdit()
                dgv.CurrentCell = dgv("SubAssemblyProductCode", dgv.RowCount - 1) 'goto last record to commit the changes
            Next
        End If
    End Sub

    Private Function replaceControlChars(ByVal s As String) As String
        replaceControlChars = Trim(s.Replace(ControlChars.Lf, "").Replace(ControlChars.Cr, "").Replace(ControlChars.CrLf, ""))
    End Function

    Private Sub ProductDateCodePatternsDataGridView_RowValidated(sender As Object, e As DataGridViewCellEventArgs) Handles ProductDateCodePatternsDataGridView.RowValidated
        showExampleSerialNbString()
    End Sub

    Private Sub ProductDateCodePatternsDataGridView_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles ProductDateCodePatternsDataGridView.DataBindingComplete
        showExampleSerialNbString()
    End Sub

    Private Sub SerialNoFormatTextBox_Validated(sender As Object, e As EventArgs) Handles SerialNoFormatTextBox.Validated
        showExampleSerialNbString()
    End Sub

    Private Sub showExampleSerialNbString()
        Application.DoEvents()
        Dim serialNbPattern As String = Me.SerialNoFormatTextBox.Text
        Dim masterFormatList As List(Of String) = getStrGroups(serialNbPattern)

        Dim dateCodePatternConvList As New Dictionary(Of String, String)
        dateCodePatternConvList.Clear()
        For Each row As DataGridViewRow In ProductDateCodePatternsDataGridView.Rows
            If Not row.IsNewRow Then
                If Not dateCodePatternConvList.ContainsKey(row.Cells("DateCodePattern").Value & ";" & row.Cells("DateCode").Value) Then
                    dateCodePatternConvList.Add(row.Cells("DateCodePattern").Value & ";" & row.Cells("DateCode").Value, row.Cells("ConvertToStr").Value)
                End If
            End If
        Next

        Dim slNbStrLength As Integer
        For i = 0 To masterFormatList.Count - 1
            If masterFormatList(i).Contains("$") Then 'date code
                Dim dtStr As String = masterFormatList(i)
                Dim currYear As String = Year(Now)
                Dim currMonth As String = Month(Now)
                Dim currDate As String = Now.Day
                Dim JD As String = Now.DayOfYear 'Julian date(GetDayOfYear )

                Dim cult = System.Globalization.CultureInfo.CurrentCulture
                Dim currWeek As String = cult.Calendar.GetWeekOfYear(Now(), Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday)

                If dtStr.Contains("YYYY") Then 'year code

                    If dateCodePatternConvList.ContainsKey("YYYY;" & currYear) Then
                        dtStr = dtStr.Replace("YYYY", dateCodePatternConvList.Item("YYYY;" & currYear))
                    Else
                        dtStr = dtStr.Replace("YYYY", currYear)
                    End If

                ElseIf dtStr.Contains("YY") Then

                    If dateCodePatternConvList.ContainsKey("YY;" & Strings.Right(currYear, 2)) Then
                        dtStr = dtStr.Replace("YY", dateCodePatternConvList.Item("YY;" & Strings.Right(currYear, 2)))
                    Else
                        dtStr = dtStr.Replace("YY", Strings.Right(currYear, 2))
                    End If


                ElseIf dtStr.Contains("Y") Then

                    If dateCodePatternConvList.ContainsKey("Y;" & Strings.Right(currYear, 1)) Then
                        dtStr = dtStr.Replace("Y", dateCodePatternConvList.Item("Y;" & Strings.Right(currYear, 1)))
                    Else
                        dtStr = dtStr.Replace("Y", Strings.Right(currYear, 1))
                    End If

                End If



                If dtStr.Contains("MM") Then 'month code
                    If dateCodePatternConvList.ContainsKey("MM;" & Strings.Right("0" & currMonth, 2)) Then
                        dtStr = dtStr.Replace("MM", dateCodePatternConvList.Item("MM;" & Strings.Right("0" & currMonth, 2)))
                    Else
                        dtStr = dtStr.Replace("MM", Strings.Right("0" & currMonth, 2))
                    End If
                End If

                If dtStr.Contains("WW") Then 'week code
                    If dateCodePatternConvList.ContainsKey("WW;" & Strings.Right("0" & currWeek, 2)) Then
                        dtStr = dtStr.Replace("WW", dateCodePatternConvList.Item("WW;" & Strings.Right("0" & currWeek, 2)))
                    Else
                        dtStr = dtStr.Replace("WW", Strings.Right("0" & currWeek, 2))
                    End If
                End If

                If dtStr.Contains("DD") Then 'Day code

                    If dateCodePatternConvList.ContainsKey("DD;" & Strings.Right("0" & currDate, 2)) Then

                        dtStr = dtStr.Replace("DD", dateCodePatternConvList.Item("DD;" & Strings.Right("0" & currDate, 2)))
                    Else
                        dtStr = dtStr.Replace("DD", Strings.Right("0" & currDate, 2))
                    End If

                End If


                If dtStr.Contains("JD") Then 'Julian Date code

                    If dateCodePatternConvList.ContainsKey("JD;" & Strings.Right("0" & JD, 3)) Then

                        dtStr = dtStr.Replace("JD", dateCodePatternConvList.Item("JD;" & Strings.Right("0" & JD, 3)))
                    Else
                        dtStr = dtStr.Replace("JD", Strings.Right("0" & JD, 3))
                    End If

                End If

                masterFormatList(i) = dtStr
            End If

            If masterFormatList(i).Contains("!") Then 'serial number
                slNbStrLength = masterFormatList(i).Replace("!", "").Length
            End If
        Next

        Dim formattedSlNb As String = ""
        For i = 0 To masterFormatList.Count - 1
            If masterFormatList(i).Contains("!") Then 'serial number
                formattedSlNb = formattedSlNb & "!" & Format(1, StrDup(masterFormatList(i).Length - 2, "0")) & "!"
            Else
                formattedSlNb = formattedSlNb & masterFormatList(i)
            End If
        Next
        Dim serialnumberbuddy As New FrmWorkOrder
        'txtSlNbExampleStr.Text = formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", "")
        serialnumberbuddy.txtWoNb.Text = "EPB123123-01"
        txtSlNbExampleStr.Text = serialnumberbuddy.replacevriables(formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", ""), ProductRevisionTextBox.Text, ProductCodeTextBox.Text)
    End Sub

    Private Function getStrGroups(ByVal strFormat As String) As List(Of String)
        Dim grpStrList As New List(Of String)
        Dim grpStr As String = ""
        Dim currSpChr As String = ""
        For i = 0 To strFormat.Length - 1
            Dim s As String = strFormat.Substring(i, 1)
            If s = "%" Or s = "$" Or s = "!" Then
                If currSpChr <> s Then 'starting tag
                    grpStr = grpStr & s
                    currSpChr = s
                Else 'ending tag
                    grpStr = grpStr & s
                    grpStrList.Add(grpStr)
                    grpStr = ""
                    currSpChr = ""
                End If
            Else
                grpStr = grpStr & s
            End If
        Next
        getStrGroups = grpStrList
    End Function

    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click

        If mySig.getBomComponentsCount(CLng(Me.ProductIDTextBox.Text)) = 0 Then
            MsgBox("BOM not updated for this product", MsgBoxStyle.Information)
            Exit Sub
        End If

        If ProductTypeComboBox.Text.Contains("PCBA") And NoOfBoardsPerPanelTextBox.TextLength = 0 Then
            MsgBox("Number of boards per panel is not updated", MsgBoxStyle.Information)
            Exit Sub
        End If


        'Dim isSequenceMentioned = Me.OperationTableAdapter.isSequenceMentioned(CLng(Me.ProductIDTextBox.Text))

        'Dim isSequenceMising = Me.OperationTableAdapter.isSequenceMissing(CLng(Me.ProductIDTextBox.Text))

        'If ProductCodeTextBox.Text.StartsWith("R01") Then
        '    If isSequenceMentioned > 0 Then`
        '        If isSequenceMising > 0 Then
        '            MsgBox("Traveller Sequence No is Missing", MsgBoxStyle.Information)
        '            Exit Sub
        '        End If
        '    ElseIf isSequenceMentioned <= 0 Then
        '        If MessageBox.Show("Traveller Sequence Number is Missing are your sure you want to stil Approve?", "Sigma EMS", MessageBoxButtons.YesNo) = DialogResult.No Then
        '            Exit Sub
        '        End If
        '    End If
        'End If

        If Not currentUserDbRoles.Contains("Sig_Product_Approver") Then
            MsgBox("You are not authorised to approve", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim productsran2yrsago As New List(Of Integer)
        productsran2yrsago = mySig.FAITwoYears()

        If (productsran2yrsago.Exists(Function(x) x = CLng(ProductIDTextBox.Text))) And Not (ProductCodeTextBox.Text.ToUpper.Contains("_R") Or ProductCodeTextBox.Text.ToUpper.Contains("-R")) Then
            txtRoutingType.Text = "NPI"
        End If

        If txtRoutingType.Text = "" Then
            MsgBox("Routing Type Not Selected", MsgBoxStyle.Information)
            Exit Sub
        End If


        If ProductCodeTextBox.Text.Substring(0, 3) = "R01" Then
            Dim GetravellerSequencecount = mySig.GetTravellerSequenceandDescriptionCount(CLng(ProductIDTextBox.Text))

            If GetravellerSequencecount.Count > 0 Then

                If GetravellerSequencecount(0) > 0 And GetravellerSequencecount(1) = 0 Then
                    If MessageBox.Show("Traveller Sequence Number is Missing Are your sure you still want to Approve?", "Sigma EMS", MessageBoxButtons.YesNo) = DialogResult.No Then
                        Exit Sub
                    End If
                ElseIf GetravellerSequencecount(0) > 0 And GetravellerSequencecount(1) <> GetravellerSequencecount(0) Then
                    MessageBox.Show("Traveller Sequence Number is missing Please check.", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If
        End If


        If ELRevisionTextBox.Text = "" And mySig.getProgramSpecifics("FrmProductMaster", "btnApprove_Click", ProductCodeTextBox.Text.Substring(0, 3), "none") Then
            MsgBox("EL Revision not updated", MsgBoxStyle.Information)
            Exit Sub
        End If

        If mySig.getProgramSpecifics("FrmProductMaster", "btnApprove_Click", ProductCodeTextBox.Text.Substring(0, 3), "none") Then
            If MessageBox.Show("Is EL revision correct", "EL revision", MessageBoxButtons.YesNo) = DialogResult.No Then
                Exit Sub
            End If
        End If


        If productandwocount.ContainsKey(CLng(ProductIDTextBox.Text)) Then
            If (productandwocount(CLng(ProductIDTextBox.Text)) = 1 And txtRoutingType.Text = "NPI") And txtFAIDCMApprover.Text = "" Then
                MsgBox("FAI is not approved", MsgBoxStyle.Information)
                Exit Sub
            End If
        End If

        If ApprovedByTextBox.TextLength = 0 Then
            ApprovedByTextBox.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"

            toggleControls(False)
            'If productandwocount.ContainsKey(CLng(ProductIDTextBox.Text)) Then
            '    If txtRoutingType.Text = "NPI" And productandwocount(CLng(ProductIDTextBox.Text)) <= 2 Then
            '        Mailer2()
            '        MsgBox("Product is waiting for 2nd level approval", MsgBoxStyle.Information)
            '    Else
            '        txtSecondlvlaprv.Text = "_"

            '    End If
            'Else
            '    If txtRoutingType.Text = "NPI" Then
            '        Mailer2()
            '        MsgBox("Product is waiting for 2nd level approval", MsgBoxStyle.Information)
            '    Else
            '        txtSecondlvlaprv.Text = "_"
            '    End If
            'End If
            txtSecondlvlaprv.Text = "_"
            saveData()


            Mailer1()

        End If
    End Sub

    Private Sub toggleControls(ByVal _enable As Boolean)
        If _enable = True Then
            Me.Panel1.Enabled = True
            Me.OperationDataGridView.ReadOnly = False
            Me.OperationDataGridView.AllowUserToDeleteRows = True
            For Each col As DataGridViewColumn In Me.OperationDataGridView.Columns
                If col.Name = "Stage" Or col.Name = "StageGroup" Or col.Name = "UpdatedBy" Or col.Name = "UpdatedDate" Then
                    col.ReadOnly = True
                End If
            Next
            Me.ProductDateCodePatternsDataGridView.ReadOnly = False
            Me.ProductDateCodePatternsDataGridView.AllowUserToDeleteRows = True
            'Me.OperationSubAssembliesDataGridView.ReadOnly = False
            Me.OperationSubAssembliesDataGridView.AllowUserToDeleteRows = True
            'Me.OperationSICDataGridView.ReadOnly = False
            'Me.OperationSICDataGridView.Columns("SIC_Link").ReadOnly = True
            'Me.OperationSICDataGridView.AllowUserToDeleteRows = True
            'btnCopyRows.Enabled = True
            'btnPasteRows.Enabled = True
            btnAddPrdCode.Enabled = True
            btnAddOtherSA.Enabled = True
            btnCreateStage.Enabled = True
            btnRemoveStage.Enabled = True
            cmbxRoutingType.Enabled = True
            txtFAIINumber.ReadOnly = False
            chkUnderValidation.Enabled = True
        Else
            Me.Panel1.Enabled = False
            Me.OperationDataGridView.ReadOnly = True
            Me.OperationDataGridView.AllowUserToDeleteRows = False
            Me.ProductDateCodePatternsDataGridView.ReadOnly = True
            Me.ProductDateCodePatternsDataGridView.AllowUserToDeleteRows = False
            Me.OperationSubAssembliesDataGridView.ReadOnly = True
            Me.OperationSubAssembliesDataGridView.AllowUserToDeleteRows = False
            'Me.OperationSICDataGridView.ReadOnly = True
            'Me.OperationSICDataGridView.AllowUserToDeleteRows = False
            'btnCopyRows.Enabled = False
            'btnPasteRows.Enabled = False
            btnAddPrdCode.Enabled = False
            btnAddOtherSA.Enabled = False
            btnCreateStage.Enabled = False
            btnRemoveStage.Enabled = False
            cmbxRoutingType.Enabled = False
            txtFAIINumber.ReadOnly = True
            chkUnderValidation.Enabled = False
        End If

    End Sub

    Private Sub btnEditProduct_Click(sender As Object, e As EventArgs) Handles btnEditProduct.Click
        If ApprovedByTextBox.TextLength = 0 Then Exit Sub
        If MsgBox("Approvals will be cleared for this product. Are you sure you want to edit?", vbYesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then
            UpdatedByTextBox.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
            ApprovedByTextBox.Text = ""
            txtSecondlvlaprv.Text = ""
            saveData()
            Mailer()
            toggleControls(True)
        End If
    End Sub

    Private Sub txtPrdCodeFilter_TextChanged(sender As Object, e As EventArgs) Handles txtPrdCodeFilter.TextChanged
        Dim bs As BindingSource = Me.ProductsBindingSource
        bs.Filter = "ProductCode LIKE '%" & Me.txtPrdCodeFilter.Text & "%'"
        _LoadOperations()

        If ProductCodeTextBox.Text.StartsWith("R01") Then
            btnpreview.Visible = True
        ElseIf ProductCodeTextBox.Text.StartsWith("A16") Then
            GenerateBtn.Visible = True
        Else
            btnpreview.Visible = False
            GenerateBtn.Visible = False
        End If


    End Sub

    Private Sub txtPrdDescFilter_TextChanged(sender As Object, e As EventArgs) Handles txtPrdDescFilter.TextChanged
        Dim bs As BindingSource = Me.ProductsBindingSource
        bs.Filter = "ProductDescription LIKE '%" & Me.txtPrdDescFilter.Text & "%'"
        _LoadOperations()

        If ProductCodeTextBox.Text.StartsWith("R01") Then
            btnpreview.Visible = True
        Else
            btnpreview.Visible = False
        End If

    End Sub

    Private Sub txtProjectFilter_TextChanged(sender As Object, e As EventArgs) Handles txtProjectFilter.TextChanged
        Dim bs As BindingSource = Me.ProductsBindingSource
        bs.Filter = "Project LIKE '%" & Me.txtProjectFilter.Text & "%'"
        _LoadOperations()

        If ProductCodeTextBox.Text.StartsWith("R01") Then
            btnpreview.Visible = True
        Else
            btnpreview.Visible = False
        End If

    End Sub

    Private Sub btnProductBom_Click(sender As Object, e As EventArgs) Handles btnProductBom.Click
        FrmProductBom.Close()
        FrmProductBom.ShowDialog()
    End Sub

    Private Sub btnAddPrdCode_Click(sender As Object, e As EventArgs) Handles btnAddPrdCode.Click

        Dim dgv As DataGridView = Me.OperationSubAssembliesDataGridView

        Dim parentProductCode As String = ProductCodeTextBox.Text.Trim()
        Dim componentCode As String = cmbPrdCodeList.Text
        Dim currentOperationId As Long = CLng(OperationDataGridView.CurrentRow.Cells("OperationID").Value)

        If ProductCodeTextBox.Text.StartsWith("A16") And Not mySig.Getquantities(currentOperationId, componentCode, parentProductCode) Then
            Exit Sub
        End If

        Dim stage As String = OperationDataGridView.CurrentRow.Cells("Stage").Value.ToString()

        'If Not parentProductCode.StartsWith("A16", StringComparison.OrdinalIgnoreCase) Then
        '    OperationSubAssembliesBindingSource.AddNew()
        '    Dim drv As DataRowView = CType(OperationSubAssembliesBindingSource.Current, DataRowView)

        '    drv("OperationID") = currentOperationId
        '    drv("SubAssemblyProductCode") = componentCode
        '    drv("SubAssemblyPattern") = pattern

        '    OperationSubAssembliesBindingSource.EndEdit()
        '    cmbPrdCodeList.SelectedIndex = -1

        '    Exit Sub
        'End If

        dgv.CurrentCell = dgv("SubAssemblyProductCode", dgv.RowCount - 1)
        dgv.CurrentRow.Cells("SubAssemblyProductCode").Value = cmbPrdCodeList.Text
        dgv.CurrentRow.Cells("SubAssemblyPattern").Value = "Sub Assembly"
        OperationSubAssembliesBindingSource.EndEdit()
        dgv.CurrentCell = dgv("SubAssemblyProductCode", 0)
        cmbPrdCodeList.SelectedIndex = -1
    End Sub
    'Private Sub btnAddPrdCode_Click(sender As Object, e As EventArgs) Handles btnAddPrdCode.Click
    '    Dim dgv As DataGridView = Me.OperationSubAssembliesDataGridView
    '    If dgv.Rows.Count = 0 Then
    '        dgv.Rows.Add()
    '    End If
    '    dgv.CurrentCell = dgv("SubAssemblyProductCode", dgv.Rows.Count - 1)
    '    dgv.CurrentRow.Cells("SubAssemblyProductCode").Value = cmbPrdCodeList.Text
    '    dgv.CurrentRow.Cells("SubAssemblyPattern").Value = "Sub Assembly"
    '    OperationSubAssembliesBindingSource.EndEdit()
    '    dgv.CurrentCell = dgv("SubAssemblyProductCode", 0)
    '    cmbPrdCodeList.SelectedIndex = -1
    'End Sub

    Private Sub btnAddOtherSA_Click(sender As Object, e As EventArgs) Handles btnAddOtherSA.Click
        Dim dgv As DataGridView = Me.OperationSubAssembliesDataGridView
        If cmbOtherSA.SelectedIndex = -1 Then
            MsgBox("Select a category code and click 'Add'", MsgBoxStyle.Information)
            Exit Sub
        End If
        If txtOtherSaPattern.TextLength = 0 And cmbDataKeys.Text.Length = 0 And Not cmbOtherSA.SelectedValue = "DataKey Product Code" Then
            MsgBox("Enter the pattern and click 'Add'", MsgBoxStyle.Information)
            Exit Sub
        End If

        dgv.CurrentCell = dgv("SubAssemblyProductCode", dgv.RowCount - 1)
        dgv.CurrentRow.Cells("SubAssemblyProductCode").Value = cmbOtherSA.Text
        If Not cmbOtherSA.SelectedValue = "DataKeys" Then
            dgv.CurrentRow.Cells("SubAssemblyPattern").Value = txtOtherSaPattern.Text
        Else
            dgv.CurrentRow.Cells("SubAssemblyPattern").Value = cmbDataKeys.SelectedItem
        End If
        'dgv.CurrentRow.Cells("SubAssemblyPattern").Value = txtOtherSaPattern.Text
        OperationSubAssembliesBindingSource.EndEdit()
        dgv.CurrentCell = dgv("SubAssemblyProductCode", 0)
        cmbOtherSA.SelectedIndex = -1
        txtOtherSaPattern.Text = ""
    End Sub

    Private Sub cmbOtherSA_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbOtherSA.SelectedIndexChanged
        If cmbOtherSA.SelectedIndex = -1 Then Exit Sub
        If cmbOtherSA.Text = "Process Parameter" Then
            Me.Label5.Text = "Name:"
        ElseIf cmbOtherSA.Text = "DataKeys" Then
            cmbDataKeys.Visible = True
            txtOtherSaPattern.Visible = False
        Else
            Me.Label5.Text = "Pattern:"
            cmbDataKeys.Visible = False
            txtOtherSaPattern.Visible = True
        End If
    End Sub

    Private Sub btnCreateStage_Click(sender As Object, e As EventArgs) Handles btnCreateStage.Click
        Dim selectedRowsCount As Long = 0
        For Each _row As DataGridViewRow In OperationDataGridView.Rows
            If _row.Selected = True And _row.IsNewRow = False Then
                selectedRowsCount = selectedRowsCount + 1
            End If
        Next

        If selectedRowsCount = 0 Then
            MsgBox("No rows selected for creating stage", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Stage will be created and traveller parameters will be updated for the selected operations. Are you sure you want to create stage?",
                  MsgBoxStyle.YesNo + MsgBoxStyle.Question + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then

            For Each row As DataGridViewRow In OperationDataGridView.Rows
                If row.Selected = True And row.IsNewRow = False Then

                    Dim stg As String = TryCast(row.Cells("Stage").Value, String)
                    If stg Is Nothing Then stg = ""
                    If stg.Length = 0 Then
                        'Check if this operation is configured as stage booking not required in operation master list
                        If mySig.isStageNotRequired(row.Cells("OperationName").Value) = False Then
                            row.Cells("Stage").Value = row.Cells("OperationName").Value
                            row.Cells("UpdatedBy").Value = currentUserName
                            row.Cells("UpdatedDate").Value = Now
                        End If
                    End If

                End If
            Next
            saveData()

            'Operation parameters creation disabled in product master because parameters defined for a stage 
            'will be selected from parameters master instead of operation sub-assemblies table - 2.0.0.56 - 09/05/2017
            'For Each row As DataGridViewRow In OperationDataGridView.Rows
            '    If row.Selected = True And row.IsNewRow = False Then
            '        Dim opId As Long = row.Cells("OperationID").Value
            '        mySig.createOpParameters(opId)
            '    End If
            'Next
            Me.OperationSubAssembliesTableAdapter.Fill(Me.DataSetMaster.OperationSubAssemblies)
        End If

    End Sub

    Private Sub btnRemoveStage_Click(sender As Object, e As EventArgs) Handles btnRemoveStage.Click
        If MsgBox("Stage booking will be cleared for operation " & OperationDataGridView.CurrentRow.Cells("OperationName").Value & ". Are you sure?", MsgBoxStyle.Question + MsgBoxStyle.YesNo + vbDefaultButton2) = MsgBoxResult.Yes Then
            OperationDataGridView.CurrentRow.Cells("Stage").Value = DBNull.Value
            OperationDataGridView.CurrentRow.Cells("UpdatedBy").Value = currentUserName
            OperationDataGridView.CurrentRow.Cells("UpdatedDate").Value = Now
            saveData()
        End If
    End Sub

    Private Sub OperationSICDataGridView_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles OperationSICDataGridView.CellDoubleClick
        If OperationSICDataGridView.CurrentCell.OwningColumn.Name = "SIC_Link" Then
            If OpenFileDialog1.ShowDialog = DialogResult.OK Then
                OperationSICDataGridView.CurrentCell.Value = OpenFileDialog1.FileName
            End If
        End If
    End Sub

    Private Sub OperationSICDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles OperationSICDataGridView.CellContentClick
        If TypeOf OperationSICDataGridView.Columns(e.ColumnIndex) Is DataGridViewLinkColumn Then
            Dim fileName As String = OperationSICDataGridView.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString()
            Process.Start(String.Format("{0}", fileName))
        End If
    End Sub

    Private Sub ButtonMacId_Click(sender As Object, e As EventArgs) Handles ButtonMacId.Click
        FormMacId.Close()
        FormMacId.ShowDialog()
    End Sub




    'Private Sub TblProductConsumablesDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles TblProductConsumablesDataGridView.CellEnter
    '    If e.ColumnIndex = 2 Then


    '        If TblProductConsumablesDataGridView(e.ColumnIndex, e.RowIndex).Value Then

    '        End If
    '    End If
    'End Sub

    Public Sub Mailer()
        Using mm As New MailMessage()
            Try
                Dim editby As String = UpdatedByTextBox.Text
                Dim status As String
                If UpdatedByTextBox.Text = "" Then
                    status = "Approved"
                ElseIf ApprovedByTextBox.Text = "" Then
                    status = "Edited"
                Else
                    status = ""
                End If
                Dim Emp As String = UpdatedByTextBox.Text.Substring(0, UpdatedByTextBox.Text.IndexOf("(") - 1)
                Dim approver As String = mySig.GetProdutApproverMail(Emp)

                Dim prodcuteditedBy As String = mySig.GetProdutEditorMail(Emp)
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                mm.To.Add(approver)
                mm.CC.Add(prodcuteditedBy)
                mm.Subject = ProductCodeTextBox.Text & " has been Edited by " & editby

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<table border='1'>")
                tableContent.AppendLine("<tr><th>Product Code</th><td>" & ProductCodeTextBox.Text & "</td></tr>")
                tableContent.AppendLine("<tr><th>User Name</th><td>" & editby & "</td></tr>")
                tableContent.AppendLine("<tr><th>Remarks</th><td>" & RemarksRichTextBox.Text & "</td></tr>")
                tableContent.AppendLine("<tr><th>Status</th><td>" & status & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Dim smtp As New SmtpClient()
                smtp.Host = "automail.centum.in"
                smtp.UseDefaultCredentials = False
                smtp.Port = 25

                smtp.Send(mm)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub
    Public Sub Mailer1()
        Using mm As New MailMessage()
            Try
                Dim Approvedby As String = ApprovedByTextBox.Text
                Dim editby As String = UpdatedByTextBox.Text
                Dim status As String
                If UpdatedByTextBox.Text = "" Then
                    status = "Approved"
                ElseIf ApprovedByTextBox.Text = "" Then
                    status = "Edited"
                Else
                    status = "Approved"
                End If
                Dim Emp As String = UpdatedByTextBox.Text.Substring(0, UpdatedByTextBox.Text.IndexOf("(") - 1)
                Dim approver As String = mySig.GetProdutApproverMail(Emp)

                Dim prodcuteditedBy As String = mySig.GetProdutEditorMail(Emp)
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                mm.To.Add(prodcuteditedBy)
                mm.CC.Add(approver)
                mm.Subject = ProductCodeTextBox.Text & " has been Approved By " & Approvedby

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<table border='1'>")
                tableContent.AppendLine("<tr><th>Product Code</th><td>" & ProductCodeTextBox.Text & "</td></tr>")
                tableContent.AppendLine("<tr><th>User Name</th><td>" & editby & "</td></tr>")
                tableContent.AppendLine("<tr><th>Remarks</th><td>" & RemarksRichTextBox.Text & "</td></tr>")
                tableContent.AppendLine("<tr><th>Status</th><td>" & status & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Dim smtp As New SmtpClient()
                smtp.Host = "automail.centum.in"
                smtp.UseDefaultCredentials = False
                smtp.Port = 25

                smtp.Send(mm)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub
    Public Sub Mailer2()
        Using mm As New MailMessage()
            Try
                Dim Approvedby As String = ApprovedByTextBox.Text
                Dim editby As String = UpdatedByTextBox.Text
                Dim status As String
                status = "Waiting for second level approval"
                Dim Emp As String = UpdatedByTextBox.Text.Substring(0, UpdatedByTextBox.Text.IndexOf("(") - 1)
                'Dim approver As String = mySig.GetProdutApproverMail(Emp)

                Dim prodcuteditedBy As String = mySig.GetProdutEditorMail(Emp)
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                mm.To.Add("manojkumarp@centumelectronics.com")
                mm.CC.Add("EMS-NPI@centumelectronics.com")
                mm.Subject = ProductCodeTextBox.Text & " has been Approved By " & Approvedby

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<table border='1'>")
                tableContent.AppendLine("<tr><th>Product Code</th><td>" & ProductCodeTextBox.Text & "</td></tr>")
                tableContent.AppendLine("<tr><th>User Name</th><td>" & editby & "</td></tr>")
                tableContent.AppendLine("<tr><th>Remarks</th><td>" & RemarksRichTextBox.Text & "</td></tr>")
                tableContent.AppendLine("<tr><th>Status</th><td>" & status & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Dim smtp As New SmtpClient()
                smtp.Host = "automail.centum.in"
                smtp.UseDefaultCredentials = False
                smtp.Port = 25

                smtp.Send(mm)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub
    Private Sub BtnCopyOperations_Click(sender As Object, e As EventArgs) Handles BtnCopyOperations.Click
        Dim Product = TxtprocductId.Text
        If Product <> -1 Then
            If MessageBox.Show("You are about to import operations of " & cmbProducts.Text & " to " & ProductCodeTextBox.Text, "Confirm", MessageBoxButtons.OKCancel) = DialogResult.OK Then
                Dim datatable As DataTable = mySig.GetOperation(cmbProducts.SelectedValue)
                mySig.AppendOperationsForAProduct(datatable, Product)
                Me.Refresh()
                OperationDataGridView.Refresh()
                Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, CInt(ProductIDTextBox.Text))
            End If

        Else
            MsgBox("Please save this product first and then copy the operations")
        End If


    End Sub



    Private Sub BtnSeconlvlaprv_Click(sender As Object, e As EventArgs) Handles BtnSeconlvlaprv.Click
        If ApprovedByTextBox.TextLength > 0 Then
            If txtSecondlvlaprv.TextLength = 0 Then
                If (diviationCheckBox.CheckState = CheckState.Checked And txtRoutingType.Text = "NPI") Then
                    txtSecondlvlaprv.Text = "_"
                    saveData()
                    toggleControls(False)
                Else
                    txtSecondlvlaprv.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                    saveData()
                    toggleControls(False)
                End If
            Else
                MsgBox("1st level approval pending")
            End If


        End If
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        If Panel1.Enabled = True Then
            txtFAIApprovedDate.Text = DateTimePicker1.Value.Date
        End If
    End Sub


    Private Sub btnSelectFile_Click(sender As Object, e As EventArgs) Handles btnSelectFile.Click

        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            txtFAIINumber.Text = OpenFileDialog1.SafeFileName
            OpenFileDialog1.Tag = OpenFileDialog1.FileName
        End If
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Dim sourceFilePath As String = If(TryCast(OpenFileDialog1.Tag, String), String.Empty)
        Dim newFileName As String = TxtprocductId.Text
        Dim networkFolderPath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\FAIDocuments"

        If String.IsNullOrWhiteSpace(sourceFilePath) Or String.IsNullOrWhiteSpace(newFileName) Then
            MessageBox.Show("Please select a file and enter a new file name.")
            Return
        End If

        Dim fileExtension As String = Path.GetExtension(sourceFilePath)
        Dim destFilePath As String = Path.Combine(networkFolderPath, newFileName & fileExtension)
        Using dvImpersonator As New dvImpersonator()
            dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
            Try
                Try
                    File.Copy(sourceFilePath, destFilePath)
                    MessageBox.Show("File uploaded successfully.")
                Catch ex As Exception
                    MessageBox.Show($"Error uploading file: {ex.Message}")
                End Try

            Catch ex As Exception
                MessageBox.Show($"Error uploading file: {ex.Message}")
            End Try

        End Using

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not currentUserDbRoles.Contains("Sig_FAIApprover") Then
            MsgBox("You are not authorised to approve", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Not Len(txtFAIINumber.Text) > 0 Then
            MsgBox("FAI Number is empty", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Not Len(txtFAIApprovedDate.Text) > 0 Then
            MsgBox("FAI Approved date is empty, select date by clicking on arrow", MsgBoxStyle.Information)
            Exit Sub
        End If

        If txtFAIDCMApprover.TextLength = 0 Then
            txtFAIDCMApprover.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
            saveData()
        End If

    End Sub

    Private Sub cmbxRoutingType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbxRoutingType.SelectedIndexChanged
        txtRoutingType.Text = cmbxRoutingType.SelectedItem
    End Sub

    Private Sub ProductCodeTextBox_TextChanged(sender As Object, e As EventArgs) Handles ProductCodeTextBox.TextChanged
        cmbxRoutingType.Items.Clear()
        _LoadOperations()
        If ProductCodeTextBox.Text.ToUpper.Contains("_R") Or ProductCodeTextBox.Text.ToUpper.Contains("-R") Then
            cmbxRoutingType.Items.Add("RMA")
            cmbxRoutingType.Items.Add("ReScreening")
            cmbxRoutingType.Items.Add("Rework")
        ElseIf ProductCodeTextBox.Text.ToUpper.Contains("VAL") Then
            cmbxRoutingType.Items.Add("Validation")
        ElseIf productandwocount.ContainsKey(TxtprocductId.Text) Then
            If productandwocount(CLng(TxtprocductId.Text)) > 15 Then
                cmbxRoutingType.Items.Add("MassProduction")
            Else
                cmbxRoutingType.Items.Add("NPI")
            End If
        Else
            cmbxRoutingType.Items.Add("NPI")
        End If
        If ProductCodeTextBox.Text.ToUpper.Contains("A16") Then
            cmbxRoutingType.Items.Add("TOF")
        End If
        If ProductCodeTextBox.Text.ToUpper.Contains("IN1") Then
            cmbxRoutingType.Items.Add("ECN")
        End If
        If ProjectComboBox.Text.ToUpper.Contains("AD4") Then
            cmbxRoutingType.Items.Add("COS")
            cmbxRoutingType.Items.Add("COTS")
        End If
        If cmbIsAlphaNumeric.CheckState = CheckState.Checked Then
            cmbIsAlphaNumeric.Enabled = False
        Else
            cmbIsAlphaNumeric.Enabled = True
            cmbIsAlphaNumeric.CheckState = CheckState.Unchecked
        End If

    End Sub

    Private Sub Refreshcompbtn_Click(sender As Object, e As EventArgs) Handles Refreshcompbtn.Click
        mySig.AppendCompMasterFromProductBom()
        mySig.UpdateComponentMasterMixMaxValues()
    End Sub

    Private Sub btnaddlblvariable_Click(sender As Object, e As EventArgs) Handles btnaddlblvariable.Click
        mySig.appendstageLabelVariables(productid:=ProductIDTextBox.Text, "CLPVAR" & txtlblvariablename.Text, txtlblvariablevalue.Text)
        Me.Tbl_StageLabelVariablesTableAdapter.Fill(Me.DataSetMaster.Tbl_StageLabelVariables, CInt(ProductIDTextBox.Text))
        txtlblvariablename.Clear()
        txtlblvariablevalue.Clear()
    End Sub

    Private Sub ProductTypeComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ProductTypeComboBox.SelectedIndexChanged
        If ProductCodeTextBox.ReadOnly = False Then
            If ProductTypeComboBox.Text = "COS & COTs’ Model" Then
                txtFAIINumber.Text = "NA"
                txtFAIApprovedDate.Text = Today
                txtFAIDCMApprover.Text = "NA"
                txtSecondlvlaprv.Text = "NA"
            End If
        End If

    End Sub
    Private Sub PalletCodeTextBox_TextChanged(sender As Object, e As EventArgs) Handles PalletCodeTextBox.TextChanged
        Dim opId As Long = OperationDataGridView.CurrentRow.Cells("OperationID").Value
        OperationIDTextBox.Text = opId
        OperationDataGridView.CurrentRow.Cells("StageInRequired").Value = True
    End Sub

    Private Sub BtnQualityApproval_Click(sender As Object, e As EventArgs) Handles BtnQualityApproval.Click
        If productandwocount.ContainsKey(CLng(ProductIDTextBox.Text)) Then
            MsgBox(productandwocount(ProductIDTextBox.Text) & " Work order is already released for this product")
        Else
            If Not currentUserDbRoles.Contains("Sig_ProductQuality_Approver") Then
                MsgBox("You are not authorised to approve", MsgBoxStyle.Information)
                Exit Sub
            End If
            If ProductCodeTextBox.Text.StartsWith("R01") Then
                Dim result As DialogResult = MessageBox.Show(
                      "1.Check for part list verification completion and MRB approvals" & vbCrLf &
                      "2.Check for 04-QMS-ENG-3698 Rafael Technical data pack review and approvals from CFT",
                      "Sigma Ems",
                      MessageBoxButtons.OKCancel,
                      MessageBoxIcon.Information)

                If result = DialogResult.Cancel Then
                    Exit Sub
                End If
            End If
            If QualityApprovalTextBox.Text = "" Then
                QualityApprovalTextBox.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                saveData()
            End If
        End If
    End Sub

    Private Sub BtnQualityApproveECN_Click(sender As Object, e As EventArgs) Handles BtnQualityApproveECN.Click
        If Not currentUserDbRoles.Contains("Sig_ProductQuality_Approver") Then
            MsgBox("You are not authorised to approve", MsgBoxStyle.Information)
            Exit Sub
        End If
        txtECNQualityApproval.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
        saveData()
    End Sub


    Private Sub chkUnderValidation_MouseUp(sender As Object, e As MouseEventArgs) Handles chkUnderValidation.MouseUp
        Me.Cursor = Cursors.WaitCursor
        If chkUnderValidation.CheckState = CheckState.Checked Then
            txtSecondlvlaprv.Text = "_"
            saveData()
            MsgBox("This Product is marked as under validation (Only dummy work orders shall be released)", MsgBoxStyle.Information)
        ElseIf chkUnderValidation.CheckState = CheckState.Unchecked Then
            txtSecondlvlaprv.Clear()
            saveData()
            MsgBox("This Product is ready for production", MsgBoxStyle.Information)
        End If

        Me.Cursor = Cursors.Default
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Not currentUserDbRoles.Contains("Sig_NPIProductQuality_Approver") Then
            MsgBox("You are not authorised to approve", MsgBoxStyle.Information)
            Exit Sub
        End If
        RafelProductapproval.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
        saveData()
    End Sub

    Private Sub btnpreview_Click(sender As Object, e As EventArgs) Handles btnpreview.Click
        Dim RptPathStr As String

        If ProductCodeTextBox.Text.Contains("FTNM30200B") Or ProductCodeTextBox.Text.Contains("FTNM30220B") Or ProductCodeTextBox.Text.Contains("H39920B") Or ProductCodeTextBox.Text.Contains("H32318A") Or ProductCodeTextBox.Text.Contains("H32307A") Or ProductCodeTextBox.Text.Contains("H32311B") Then
            RptPathStr = "http://ctmdb/reports/report/EMS/Rafael%20Travellers/(FTNM30200B-FTNM30220B)-(H39920B-H32318A-H32307A-H32311B%20)%20Traveller?SerialNumber=" & ProductCodeTextBox.Text & ""
            System.Diagnostics.Process.Start(RptPathStr)

        ElseIf ProductCodeTextBox.Text.Contains("CZ5G2020A") Or ProductCodeTextBox.Text.Contains("CZ5G2900A") Then
            RptPathStr = "http://ctmdb/reports/report/EMS/Rafael%20Travellers/CZ5G2020A-CZ5G2900A%20Traveller?SerialNumber=" & ProductCodeTextBox.Text & ""
            System.Diagnostics.Process.Start(RptPathStr)

        ElseIf ProductCodeTextBox.Text.Contains("FTNL22100A") Then
            RptPathStr = "http://ctmdb/reports/report/EMS/Rafael%20Travellers/FTNL22100A%20Travller?SerialNumber=" & ProductCodeTextBox.Text & ""
            System.Diagnostics.Process.Start(RptPathStr)

        ElseIf ProductCodeTextBox.Text.Contains("FTNL22100A") Then
            RptPathStr = "http://ctmdb/reports/report/EMS/Rafael%20Travellers/FTNM31000B%20-%20BACKPLANE%20ASSY%C2%A0Traveller?SerialNumber=" & ProductCodeTextBox.Text & ""
            System.Diagnostics.Process.Start(RptPathStr)
        End If

    End Sub

    Private Sub GenerateBtn_Click(sender As Object, e As EventArgs) Handles GenerateBtn.Click
        '  Validate operation
        If OperationDataGridView.CurrentRow Is Nothing Then
            MsgBox("Please select PACK operation first.", MsgBoxStyle.Information)
            Exit Sub
        End If
        '   validate Subassembly

        Dim operationId As Long =
        CLng(OperationDataGridView.CurrentRow.Cells("OperationID").Value)

        Dim stageName As String =
        OperationDataGridView.CurrentRow.Cells("Stage").Value.ToString()

        ' Product context
        Dim parentProductCode As String = ProductCodeTextBox.Text.Trim()

        'Validation if Product code starts with -> A16
        'If Not parentProductCode.StartsWith("A16", StringComparison.OrdinalIgnoreCase) Then
        '    ' Do nothing → feature not applicable
        '    MessageBox.Show(
        '        "Generation is only Enabled for A16",
        '        "Information",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Information
        '    )
        '    Exit Sub
        'End If

        Dim dgv As DataGridView = OperationSubAssembliesDataGridView

        If Not HasSubAssemblyBom(parentProductCode) Then
            MessageBox.Show(
                "Sub-Assembly BOM is not defined for this product.",
                "Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
            Exit Sub
        End If

        '  Get BOM for product
        Dim bomTable As New DataTable
        Dim anyGenerated As Boolean = False

        Using con As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
            Dim sql As String = "
                       SELECT pb.ComponentPartNb,
                       pb.Quantity,
                       pb.ComponentCategory
                       FROM ProductBom pb
                       INNER JOIN Products p ON p.ProductID = pb.ProductID
                       WHERE p.ProductCode = @ProductCode
                       AND pb.ComponentCategory = 'Sub Assembly'
                        "

            Dim selectedStage As String = OperationDataGridView.CurrentRow.Cells("Stage").Value.ToString()

            If String.IsNullOrEmpty(selectedStage) Then
                MessageBox.Show(
        "No BOM category mapping defined for stage: " & selectedStage,
        "Configuration Missing",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning
    )
                Exit Sub
            End If

            Using cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@ProductCode", parentProductCode)
                cmd.Parameters.AddWithValue("@ComponentCategory", selectedStage)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(bomTable)
                End Using
            End Using
        End Using

        Using con As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
            con.Open()

            Dim tran As SqlTransaction = con.BeginTransaction()

            Try

                For Each bomRow As DataRow In bomTable.Rows

                    Dim componentCode As String = bomRow("ComponentPartNb").ToString()
                    Dim bomQty As Integer = CInt(bomRow("Quantity"))
                    Dim componentCategory As String = bomRow("ComponentCategory").ToString()


                    Dim existingQty As Integer =
                GetExistingRowCountFromDB(operationId, componentCode, componentCategory, con, tran)

                    If existingQty > bomQty Then
                        MsgBox($"Component {componentCode} has MORE rows than BOM quantity." &
                       vbCrLf & "Please remove extra rows manually.",
                       MsgBoxStyle.Critical)

                        tran.Rollback()
                        Exit Sub
                    End If

                    Dim toGenerate As Integer = bomQty - existingQty

                    For i As Integer = 1 To toGenerate

                        Dim insertCmd As New SqlCommand("
                INSERT INTO OperationSubAssemblies
                (OperationID, SubAssemblyProductCode, SubAssemblyPattern)
                VALUES (@OpId,@Code,@Pattern)", con, tran)

                        insertCmd.Parameters.AddWithValue("@OpId", operationId)
                        insertCmd.Parameters.AddWithValue("@Code", componentCode)
                        insertCmd.Parameters.AddWithValue("@Pattern", componentCategory)
                        If insertCmd.ExecuteNonQuery() > 0 Then
                            anyGenerated = True
                        End If
                    Next
                Next

                tran.Commit()

            Catch ex As Exception
                tran.Rollback()
                MsgBox(ex.Message)
            End Try
        End Using

        'OperationSubAssembliesTableAdapter.Fill(SigmaEmsDataSet.OperationSubAssemblies)
        'OperationSubAssembliesBindingSource.ResetBindings(False)
        RefreshOperationSubAssemblies(operationId)


        If anyGenerated Then
            MsgBox("Sub-assemblies generated successfully as per BOM quantity.",
                   MsgBoxStyle.Information)
        Else
            MsgBox("All sub-assemblies already exist as per BOM. Nothing to generate.",
                   MsgBoxStyle.Information)
        End If
    End Sub

    Private Function GetExistingRowCountFromDB(operationId As Long, componentCode As String, pattern As String, con As SqlConnection, tran As SqlTransaction) As Integer

        Dim cmd As New SqlCommand("
        SELECT COUNT(*)
        FROM OperationSubAssemblies
        WHERE OperationID=@OpId
        AND SubAssemblyProductCode=@Code
        AND SubAssemblyPattern=@Pattern", con, tran)

        cmd.Parameters.AddWithValue("@OpId", operationId)
        cmd.Parameters.AddWithValue("@Code", componentCode)
        cmd.Parameters.AddWithValue("@Pattern", pattern)

        Return Convert.ToInt32(cmd.ExecuteScalar())
    End Function

    Private Sub RefreshOperationSubAssemblies(operationId As Long)

        Dim dt As New DataTable()

        Using con As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)

            Dim sql As String = "
        SELECT *
        FROM OperationSubAssemblies
        WHERE OperationID = @OpId
        "

            Using cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@OpId", operationId)

                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        OperationSubAssembliesDataGridView.DataSource = dt

    End Sub

    Private Function HasSubAssemblyBom(productCode As String) As Boolean

        Dim conStr As String = SigmaEms.My.Settings.SigmaEmsConnectionString
        Dim sql As String = "
        SELECT COUNT(*) 
        FROM ProductBom pb
        INNER JOIN Products p ON p.ProductID = pb.ProductID
        WHERE p.ProductCode = @ProductCode
          AND pb.ComponentCategory = 'Sub Assembly'
    "

        Using con As New SqlConnection(conStr)
            Using cmd As New SqlCommand(sql, con)


                cmd.Parameters.AddWithValue("@ProductCode", productCode)
                con.Open()

                Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim newForm As New AddNewStage()
        newForm.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If Not currentUserDbRoles.Contains("Sig_ProductQuality_Approver") Then
            MsgBox("You are not authorised to approve", MsgBoxStyle.Information)
            Exit Sub
        End If
        txtescapproval.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
        saveData()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class