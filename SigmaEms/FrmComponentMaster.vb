
Imports System.Text.RegularExpressions
Imports ClosedXML.Excel
Public Class FrmComponentMaster
    Dim SigmaDataHandler As New SigmaDataHandler
    Dim filterTxt As String = ""

    Private Sub ComponentMasterBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ComponentMasterBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.ComponentMasterBindingSource.EndEdit()

        Me.ComponentMasterTableAdapter.Update(Me.DataSetMaster.ComponentMaster)


    End Sub

    Private Sub FrmComponentMaster_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If DataSetMaster.HasChanges() Then
            Dim msgRslt As MsgBoxResult = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If msgRslt = MsgBoxResult.Yes Then saveData()
            If msgRslt = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmComponentMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        formload()
    End Sub

    Private Sub formload()
        Me.MeasureUnitsForCompMasterTableAdapter.Fill(Me.DataSetMaster.MeasureUnitsForCompMaster)
        Me.ComponentMasterTableAdapter.Fill(Me.DataSetMaster.ComponentMaster)

        CheckUserPermissions()
    End Sub

    Private Sub CheckUserPermissions()
        If currentUserDbRoles.Contains("Sig_Component_Master_Quality") Then
            For Each column As DataGridViewColumn In ComponentMasterDataGridView.Columns
                If column.Name = "ShelfLifeConcessionExpiryDate" Or column.Name = "ShelfLifeConcessionApplicableDateCodes" Or
                    column.Name = "ShelfLifeConcessionNoteNo" Then
                    column.ReadOnly = False
                End If
            Next
            btnExtractNomVals.Visible = False
        ElseIf currentUserDbRoles.Contains("Sig_Component_Master") Then
            For Each column As DataGridViewColumn In ComponentMasterDataGridView.Columns
                If column.Name = "DataGridViewTextBoxColumn2" Or column.Name = "ComponentDescription" Or
                    column.Name = "NominalValue" Or column.Name = "MeasurementUnit" Or column.Name = "PercentageTolerance" Then
                    column.ReadOnly = False
                End If
            Next
        End If
    End Sub

    Private Sub ComponentMasterDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles ComponentMasterDataGridView.CellEndEdit
        Dim colName As String = ComponentMasterDataGridView.CurrentCell.OwningColumn.Name
        If colName = "ShelfLifeConcessionExpiryDate" Or colName = "ShelfLifeConcessionApplicableDateCodes" Or colName = "ShelfLifeConcessionNoteNo" Then
            Me.ComponentMasterDataGridView.CurrentRow.Cells("ShelfLifeConcessionUpdatedBy").Value = currentUserName
            Me.ComponentMasterDataGridView.CurrentRow.Cells("ShelfLifeConcessionUpdatedDate").Value = Now
        Else

            If colName = "MeasurementUnit" Then
                Dim MeasurementUnit = Me.ComponentMasterDataGridView.CurrentRow.Cells("MeasurementUnit").Value

                If Not Regex.Match(MeasurementUnit, "^[a-z]*$", RegexOptions.IgnoreCase).Success Then
                    Me.ComponentMasterDataGridView.CurrentRow.Cells("MeasurementUnit").Value = ""
                    MsgBox("Invalid Format")
                    Return

                End If
            End If

            Me.ComponentMasterDataGridView.CurrentRow.Cells("UpdatedBy").Value = currentUserName
            Me.ComponentMasterDataGridView.CurrentRow.Cells("UpdatedDate").Value = Now
        End If
        'For Each row As DataGridViewRow In ComponentMasterDataGridView.Rows
        Dim DatecodeLen As String = Me.ComponentMasterDataGridView.CurrentRow.Cells("ShelfLifeConcessionApplicableDateCodes").Value.ToString()

        For i = 0 To DatecodeLen.Length - 1
            If Char.IsLetter(DatecodeLen.Chars(i)) Then
                Me.ComponentMasterDataGridView.CurrentRow.Cells("ShelfLifeConcessionApplicableDateCodes").Value = ""
                MsgBox("Invalid DateCode")
                Return
            End If
        Next

        If Not DatecodeLen.Length = 4 And Not DatecodeLen.Length = 6 Then
            Me.ComponentMasterDataGridView.CurrentRow.Cells("ShelfLifeConcessionApplicableDateCodes").Value = ""
            MsgBox("Invalid DateCode")
            Return
        End If
        'Next
        'If Me.ComponentMasterDataGridView.IsCurrentRowDirty Then
        'End If
    End Sub

    Private Sub btnExtractNomVals_Click(sender As Object, e As EventArgs) Handles btnExtractNomVals.Click
        extractNominalValues()
    End Sub

    Private Sub extractNominalValues()
        For Each row As DataGridViewRow In ComponentMasterDataGridView.Rows
            If (Not row.IsNewRow) And (IsDBNull(row.Cells("NominalValue").Value)) Then
                Try
                    Dim descript As String = row.Cells("ComponentDescription").Value
                    descript = descript.Replace("     ", " ").Replace("    ", " ").Replace("   ", " ").Replace("  ", " ")
                    Dim splitDescript As New List(Of String)
                    splitDescript.Clear()
                    splitDescript = Split(descript, " ").ToList

                    If splitDescript.Count < 3 Then
                        splitDescript.Clear()
                        splitDescript = Split(descript, ",").ToList
                    End If

                    Dim unitOfMeasure As String = ""
                    Dim percentageTolerance As String = ""
                    Dim codeTolerance As String = ""
                    Dim nominalValue As String = ""

                    For i = 0 To splitDescript.Count - 1 'Logic 1 -> Works for A10 series projects
                        If splitDescript(i).Contains("%") And IsNumeric(splitDescript(i).Replace("%", "").Replace("+/-", "").Replace("±", "").Replace(",", ".")) Then
                            percentageTolerance = splitDescript(i).Replace("%", "").Replace("+/-", "").Replace("±", "").Replace(",", ".")
                        End If

                        Select Case splitDescript(i)
                            Case "B"
                                codeTolerance = "0.1"
                            Case "C"
                                codeTolerance = "0.25"
                            Case "D"
                                codeTolerance = "0.5"
                            Case "F"
                                codeTolerance = "1"
                            Case "G"
                                codeTolerance = "2"
                            Case "J"
                                codeTolerance = "5"
                            Case "K"
                                codeTolerance = "10"
                            Case "M"
                                codeTolerance = "20"
                        End Select

                        If percentageTolerance = "" Then
                            If splitDescript(i).Contains("%") Then
                                If splitDescript.Count > 1 Then
                                    If IsNumeric(splitDescript(i - 1)) Then
                                        percentageTolerance = splitDescript(i - 1).Replace(",", ".")
                                    End If
                                End If
                            End If
                        End If

                        If splitDescript(i).Contains("R") And IsNumeric(splitDescript(i).Replace("R", "")) Then
                            nominalValue = splitDescript(i).Replace("R", "").Replace(",", ".")
                            unitOfMeasure = "OHM"
                        End If
                        If splitDescript(i).Contains("R") And IsNumeric(splitDescript(i).Replace("R", ".")) Then
                            nominalValue = splitDescript(i).Replace("R", ".").Replace(",", ".")
                            unitOfMeasure = "OHM"
                        End If
                        If splitDescript(i).Contains("E") And IsNumeric(splitDescript(i).Replace("E", "")) Then
                            nominalValue = splitDescript(i).Replace("E", "").Replace(",", ".")
                            unitOfMeasure = "OHM"
                        End If
                        If splitDescript(i).Contains("OHM") And IsNumeric(splitDescript(i).Replace("OHM", "")) Then
                            nominalValue = splitDescript(i).Replace("OHM", "").Replace(",", ".")
                            unitOfMeasure = "OHM"
                        End If
                        If splitDescript(i).Contains("Ohm") And IsNumeric(splitDescript(i).Replace("Ohm", "")) Then
                            nominalValue = splitDescript(i).Replace("Ohm", "").Replace(",", ".")
                            unitOfMeasure = "OHM"
                        End If
                        If splitDescript(i).Contains("ohm") And IsNumeric(splitDescript(i).Replace("ohm", "")) Then
                            nominalValue = splitDescript(i).Replace("ohm", "").Replace(",", ".")
                            unitOfMeasure = "OHM"
                        End If
                        If splitDescript(i).Contains("U") And IsNumeric(splitDescript(i).Replace("U", "")) Then
                            nominalValue = splitDescript(i).Replace("U", "").Replace(",", ".")
                            unitOfMeasure = "OHM"
                        End If
                        If splitDescript(i).Contains("K") And IsNumeric(splitDescript(i).Replace("K", "")) Then
                            nominalValue = splitDescript(i).Replace("K", "").Replace(",", ".")
                            unitOfMeasure = "KOHM"
                        End If
                        If splitDescript(i).Contains("K") And IsNumeric(splitDescript(i).Replace("K", ".")) Then
                            nominalValue = splitDescript(i).Replace("K", ".").Replace(",", ".")
                            unitOfMeasure = "KOHM"
                        End If
                        If splitDescript(i).Contains("KOHM") And IsNumeric(splitDescript(i).Replace("KOHM", "")) Then
                            nominalValue = splitDescript(i).Replace("KOHM", "").Replace(",", ".")
                            unitOfMeasure = "KOHM"
                        End If
                        If splitDescript(i).Contains("KOhm") And IsNumeric(splitDescript(i).Replace("KOhm", "")) Then
                            nominalValue = splitDescript(i).Replace("KOhm", "").Replace(",", ".")
                            unitOfMeasure = "KOHM"
                        End If
                        If splitDescript(i).Contains("Kohm") And IsNumeric(splitDescript(i).Replace("Kohm", "")) Then
                            nominalValue = splitDescript(i).Replace("Kohm", "").Replace(",", ".")
                            unitOfMeasure = "KOHM"
                        End If
                        If splitDescript(i).Contains("kohm") And IsNumeric(splitDescript(i).Replace("kohm", "")) Then
                            nominalValue = splitDescript(i).Replace("kohm", "").Replace(",", ".")
                            unitOfMeasure = "KOHM"
                        End If
                        If splitDescript(i).Contains("kU") And IsNumeric(splitDescript(i).Replace("kU", "")) Then
                            nominalValue = splitDescript(i).Replace("kU", "").Replace(",", ".")
                            unitOfMeasure = "KOHM"
                        End If
                        If splitDescript(i).Contains("M") And IsNumeric(splitDescript(i).Replace("M", "")) Then
                            nominalValue = splitDescript(i).Replace("M", "").Replace(",", ".")
                            unitOfMeasure = "MOHM"
                        End If
                        If splitDescript(i).Contains("M") And IsNumeric(splitDescript(i).Replace("M", ".")) Then
                            nominalValue = splitDescript(i).Replace("M", ".").Replace(",", ".")
                            unitOfMeasure = "MOHM"
                        End If
                        If splitDescript(i).Contains("MOHM") And IsNumeric(splitDescript(i).Replace("MOHM", "")) Then
                            nominalValue = splitDescript(i).Replace("MOHM", "").Replace(",", ".")
                            unitOfMeasure = "MOHM"
                        End If
                        If splitDescript(i).Contains("MOhm") And IsNumeric(splitDescript(i).Replace("MOhm", "")) Then
                            nominalValue = splitDescript(i).Replace("MOhm", "").Replace(",", ".")
                            unitOfMeasure = "MOHM"
                        End If
                        If splitDescript(i).Contains("Mohm") And IsNumeric(splitDescript(i).Replace("Mohm", "")) Then
                            nominalValue = splitDescript(i).Replace("Mohm", "").Replace(",", ".")
                            unitOfMeasure = "MOHM"
                        End If
                        If splitDescript(i).Contains("MU") And IsNumeric(splitDescript(i).Replace("MU", "")) Then
                            nominalValue = splitDescript(i).Replace("MU", "").Replace(",", ".")
                            unitOfMeasure = "MOHM"
                        End If
                        If splitDescript(i).Contains("PF") And IsNumeric(splitDescript(i).Replace("PF", "")) Then
                            nominalValue = splitDescript(i).Replace("PF", "").Replace(",", ".")
                            unitOfMeasure = "PF"
                        End If
                        If splitDescript(i).Contains("pF") And IsNumeric(splitDescript(i).Replace("pF", "")) Then
                            nominalValue = splitDescript(i).Replace("pF", "").Replace(",", ".")
                            unitOfMeasure = "PF"
                        End If
                        If splitDescript(i).Contains("PFD") And IsNumeric(splitDescript(i).Replace("PFD", "")) Then
                            nominalValue = splitDescript(i).Replace("PFD", "").Replace(",", ".")
                            unitOfMeasure = "PFD"
                        End If
                        If splitDescript(i).Contains("NF") And IsNumeric(splitDescript(i).Replace("NF", "")) Then
                            nominalValue = splitDescript(i).Replace("NF", "").Replace(",", ".")
                            unitOfMeasure = "NF"
                        End If
                        If splitDescript(i).Contains("nF") And IsNumeric(splitDescript(i).Replace("nF", "")) Then
                            nominalValue = splitDescript(i).Replace("nF", "").Replace(",", ".")
                            unitOfMeasure = "NF"
                        End If
                        If splitDescript(i).Contains("nf") And IsNumeric(splitDescript(i).Replace("nf", "")) Then
                            nominalValue = splitDescript(i).Replace("nf", "").Replace(",", ".")
                            unitOfMeasure = "NF"
                        End If
                        If splitDescript(i).Contains("UF") And IsNumeric(splitDescript(i).Replace("UF", "")) Then
                            nominalValue = splitDescript(i).Replace("UF", "").Replace(",", ".")
                            unitOfMeasure = "UF"
                        End If
                        If splitDescript(i).Contains("UFD") And IsNumeric(splitDescript(i).Replace("UFD", "")) Then
                            nominalValue = splitDescript(i).Replace("UFD", "").Replace(",", ".")
                            unitOfMeasure = "UFD"
                        End If
                        If splitDescript(i).Contains("uF") And IsNumeric(splitDescript(i).Replace("uF", "")) Then
                            nominalValue = splitDescript(i).Replace("uF", "").Replace(",", ".")
                            unitOfMeasure = "UF"
                        End If
                        If splitDescript(i).Contains("UH") And IsNumeric(splitDescript(i).Replace("UH", "")) Then
                            nominalValue = splitDescript(i).Replace("UH", "").Replace(",", ".")
                            unitOfMeasure = "UH"
                        End If
                        If splitDescript(i).Contains("uH") And IsNumeric(splitDescript(i).Replace("uH", "")) Then
                            nominalValue = splitDescript(i).Replace("uH", "").Replace(",", ".")
                            unitOfMeasure = "uH"
                        End If
                        If splitDescript(i).Contains("NH") And IsNumeric(splitDescript(i).Replace("NH", "")) Then
                            nominalValue = splitDescript(i).Replace("NH", "").Replace(",", ".")
                            unitOfMeasure = "NH"
                        End If
                    Next

                    If Strings.Right(nominalValue, 1) = "." Then nominalValue = Strings.Left(nominalValue, nominalValue.Length - 1)
                    If percentageTolerance = "" Then percentageTolerance = codeTolerance

                    If unitOfMeasure.Length > 0 And nominalValue.Length > 0 And percentageTolerance.Length > 0 And IsNumeric(nominalValue) And IsNumeric(percentageTolerance) Then
                        row.Cells("MeasurementUnit").Value = unitOfMeasure
                        row.Cells("NominalValue").Value = nominalValue
                        row.Cells("PercentageTolerance").Value = percentageTolerance

                    Else 'Logic 2 -> Works for Rafael projects

                        unitOfMeasure = ""
                        percentageTolerance = ""
                        codeTolerance = ""
                        nominalValue = ""

                        For i = 0 To splitDescript.Count - 1
                            If splitDescript(i).Contains("%") And IsNumeric(splitDescript(i).Replace("%", "").Replace("+/-", "").Replace("±", "").Replace(",", ".")) Then
                                percentageTolerance = splitDescript(i).Replace("%", "").Replace("+/-", "").Replace("±", "").Replace(",", ".")
                            End If

                            Select Case splitDescript(i)
                                Case "B"
                                    codeTolerance = "0.1"
                                Case "C"
                                    codeTolerance = "0.25"
                                Case "D"
                                    codeTolerance = "0.5"
                                Case "F"
                                    codeTolerance = "1"
                                Case "G"
                                    codeTolerance = "2"
                                Case "J"
                                    codeTolerance = "5"
                                Case "K"
                                    codeTolerance = "10"
                                Case "M"
                                    codeTolerance = "20"
                            End Select

                            If percentageTolerance = "" Then
                                If splitDescript(i).Contains("%") Then
                                    If splitDescript.Count > 1 Then
                                        If IsNumeric(splitDescript(i - 1)) Then
                                            percentageTolerance = splitDescript(i - 1).Replace(",", ".")
                                        End If
                                    End If
                                End If
                            End If

                            If splitDescript(i).Contains("OHM") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "OHM"
                                End If
                            End If

                            If splitDescript(i).Contains("Ohm") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "OHM"
                                End If

                                If splitDescript(i - 1) = "K" Then
                                    If IsNumeric(splitDescript(i - 2)) Then
                                        nominalValue = splitDescript(i - 2).Replace(",", ".")
                                        unitOfMeasure = "KOHM"
                                    End If
                                End If

                                If splitDescript(i - 1) = "M" Then
                                    If IsNumeric(splitDescript(i - 2)) Then
                                        nominalValue = splitDescript(i - 2).Replace(",", ".")
                                        unitOfMeasure = "MOHM"
                                    End If
                                End If

                            End If

                            If splitDescript(i).Contains("KOHM") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "KOHM"
                                End If
                            End If
                            If splitDescript(i).Contains("KOhm") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "KOHM"
                                End If
                            End If

                            If splitDescript(i).Contains("MOHM") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "MOHM"
                                End If
                            End If
                            If splitDescript(i).Contains("MOhm") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "MOHM"
                                End If
                            End If

                            If splitDescript(i).Contains("UFD") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "UF"
                                End If
                            End If
                            If splitDescript(i) = "UF" Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "UF"
                                End If
                            End If
                            If splitDescript(i) = "uF" Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "UF"
                                End If
                            End If
                            If splitDescript(i).Contains("PFD") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "PF"
                                End If
                            End If
                            If splitDescript(i).Contains("PF") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "PF"
                                End If
                            End If
                            If splitDescript(i).Contains("NFD") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "NF"
                                End If
                            End If
                            If splitDescript(i).Contains("KOHM") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "KOHM"
                                End If
                            End If
                            If splitDescript(i).Contains("UH") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "UH"
                                End If
                            End If
                            If splitDescript(i).Contains("NH") Then
                                If IsNumeric(splitDescript(i - 1)) Then
                                    nominalValue = splitDescript(i - 1).Replace(",", ".")
                                    unitOfMeasure = "NH"
                                End If
                            End If
                        Next

                        If percentageTolerance = "" Then percentageTolerance = codeTolerance

                        If unitOfMeasure.Length > 0 And nominalValue.Length > 0 And percentageTolerance.Length > 0 And IsNumeric(nominalValue) And IsNumeric(percentageTolerance) Then
                            row.Cells("MeasurementUnit").Value = unitOfMeasure
                            row.Cells("NominalValue").Value = nominalValue
                            row.Cells("PercentageTolerance").Value = percentageTolerance
                        End If

                    End If
                Catch ex As Exception

                End Try
            End If
        Next
        saveData()
    End Sub

    Private Sub ComponentMasterDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ComponentMasterDataGridView.CellEnter
        Dim col As DataGridViewColumn = ComponentMasterDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.DataPropertyName.ToString
    End Sub

    Private Sub applyFilter()
        Dim bs As New BindingSource
        bs = Me.ComponentMasterBindingSource
        Dim dgv As DataGridView = Me.ComponentMasterDataGridView
        If dgv.RowCount = 0 Then Exit Sub

        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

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

        Logger.WriteEntry("Filter string => " & filterTxt)

        bs.Filter = filterTxt
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub clearFilter()
        Dim bs As New BindingSource
        bs = Me.ComponentMasterBindingSource
        bs.RemoveFilter()
        filterTxt = ""
        txtFilter.Text = ""
        Me.Refresh()
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        If txtFilter.TextLength > 0 Then
            applyFilter()
        Else
            clearFilter()
        End If
    End Sub

    Private Sub ButtonExtendShelfLife_Click(sender As Object, e As EventArgs) Handles ButtonExtendShelfLife.Click

        Dim dataGridViewRow = ComponentMasterDataGridView.CurrentRow

        Using form = New FrmComponentMasterDateCodes
            form.TextBoxCPN.Text = Convert.ToString(dataGridViewRow.Cells("DataGridViewTextBoxColumn2").Value)
            form.TextBoxCPN.Tag = Convert.ToInt32(dataGridViewRow.Cells("ComponentID").Value)
            form.ShowDialog()
        End Using
    End Sub

    Private Sub BtnBrowse_Click(sender As Object, e As EventArgs) Handles BtnBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            TextBoxFilePath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub BtnUpload_Click(sender As Object, e As EventArgs) Handles BtnUpload.Click
        If TextBoxFilePath.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If



        Try

            StatusLabel.Text = "Updating min max values.Please wait . . ."


            Application.DoEvents()
            'Threading.Thread.Sleep(4000)
            Cursor = Cursors.WaitCursor

            Dim filePath As String = TextBoxFilePath.Text
            'Open the Excel file using ClosedXML.
            Using workBook As New XLWorkbook(filePath)
                'Read the first Sheet from Excel file.
                Dim workSheet As IXLWorksheet = workBook.Worksheet("Passive")

                'Create a new DataTable.
                Dim dt As New DataTable()

                'Loop through the Worksheet rows.
                Dim firstRow As Boolean = True
                For Each row As IXLRow In workSheet.Rows()
                    'Use the first row to add columns to DataTable.
                    If firstRow Then
                        For Each cell As IXLCell In row.Cells()
                            dt.Columns.Add(cell.Value.ToString())
                        Next
                        firstRow = False
                    Else
                        'Add rows to DataTable.
                        dt.Rows.Add()

                        Dim i As Integer = 0


                        Try
                            For Each cell As IXLCell In row.Cells()

                                dt.Rows(dt.Rows.Count - 1)(i) = cell.Value

                                i += 1
                            Next
                        Catch ex As Exception

                        End Try


                    End If

                    'dataGridView1.DataSource = dt
                Next




                For Each row As DataRow In dt.Rows


                    Dim Componentpartnumber = row("CPN").ToString().Trim().Replace(" ", "")

                    Dim Measurementunit = row("MeasurementUnit").ToString().Trim()

                    Dim NominalValue = row("NominalValue").ToString().Trim()

                    Dim Percentagetolerance = row("PercentageTolerance").ToString().Trim()


                    If Not (Componentpartnumber.IsNullOrWhiteSpace() Or Componentpartnumber.Contains("part")) Then


                        If Not Regex.Match(Measurementunit, "^[a-z]*$", RegexOptions.IgnoreCase).Success Then

                            DataGridViewUploadedParts.Rows.Add(Componentpartnumber, "Invalid Format")
                            Continue For
                        End If

                        If (IsNumeric(NominalValue)) = False Then

                            DataGridViewUploadedParts.Rows.Add(Componentpartnumber, "Invalid Format")

                            Continue For

                        End If

                        If (IsNumeric(Percentagetolerance)) = False Then

                            DataGridViewUploadedParts.Rows.Add(Componentpartnumber, "Invalid Format")
                            Continue For
                        End If


                        Dim ComponentDetails As DataTable = New DataTable()
                        ComponentDetails = SigmaDataHandler.GetComponentPartfromMaster(Componentpartnumber, 0)



                        If ComponentDetails.Rows.Count = 1 Then

                            Dim PartDetail As DataTable = New DataTable()
                            PartDetail = SigmaDataHandler.GetComponentPartfromMaster(Componentpartnumber, 1)

                            If PartDetail.Rows.Count = 1 Then
                                SigmaDataHandler.UpdateComponentMaster(Componentpartnumber, Measurementunit, NominalValue, Percentagetolerance)
                                DataGridViewUploadedParts.Rows.Add(Componentpartnumber, "Updated")
                            Else
                                DataGridViewUploadedParts.Rows.Add(Componentpartnumber, "Already Updated")
                            End If


                        ElseIf ComponentDetails.Rows.Count = 0 Then

                            DataGridViewUploadedParts.Rows.Add(Componentpartnumber, "Not Available")

                        ElseIf ComponentDetails.Rows.Count > 1 Then

                            DataGridViewUploadedParts.Rows.Add(Componentpartnumber, "Duplicate")

                        End If
                    End If


                Next




                StatusLabel.Text = "..Completed.."

                Threading.Thread.Sleep(5000)

                formload()
                Application.DoEvents()
                exportRptDgv("UpdatedParts")
                DataGridViewUploadedParts.Rows.Clear()
                Application.DoEvents()

            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
            DataGridViewUploadedParts.Rows.Clear()
        Finally
            TextBoxFilePath.Clear()
            Cursor = Cursors.Default

        End Try

    End Sub

    Private Sub exportRptDgv(ByVal exportFileName As String)
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & exportFileName & ".txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In DataGridViewUploadedParts.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.HeaderText & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In DataGridViewUploadedParts.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In DataGridViewUploadedParts.Columns
                'If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).FormattedValue & vbTab
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).FormattedValue.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_").Replace("""", "") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next
        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
    End Sub

    Private Sub btnDownloadTemplate_Click(sender As Object, e As EventArgs) Handles btnDownloadTemplate.Click
        Dim sourcePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\ComponentMaster\Min & Max template.xlsx"
        Dim localPath As String = "C:\Users\" & Environment.UserName & "\Desktop\Min & Max template.xlsx"

        Try
            Dim localDirectory As String = System.IO.Path.GetDirectoryName(localPath)
            If Not System.IO.Directory.Exists(localDirectory) Then
                System.IO.Directory.CreateDirectory(localDirectory)
            End If
            System.IO.File.Copy(sourcePath, localPath, True)
            Process.Start(localPath)
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub

End Class