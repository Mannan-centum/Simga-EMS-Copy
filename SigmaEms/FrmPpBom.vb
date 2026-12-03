Public Class FrmPpBom

    Dim mySig As New SigmaDataHandler
    Dim formLoadingTime As DateTime
    Dim filterTxt As String = ""

    Private Sub PP_BomBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles PP_BomBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.PP_BomBindingSource.EndEdit()
        Me.PP_BomTableAdapter.Update(Me.DataSetPp.PP_Bom)
        Me.PP_BomItemsBindingSource.EndEdit()
        Me.PP_BomItemsTableAdapter.Update(Me.DataSetPp.PP_BomItems)
    End Sub

    Private Sub FrmPpBom_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetPp.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmPpBom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.PcbaPrdsCreatedInMasterTableAdapter.Fill(Me.DataSetPp.PcbaPrdsCreatedInMaster)
        Me.PCBAPartNbListTableAdapter.Fill(Me.DataSetPp.PCBAPartNbList)
        'Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems)
        Me.PP_BomTableAdapter.Fill(Me.DataSetPp.PP_Bom)
        Me.AutoScroll = True
        formLoadingTime = Now
    End Sub

    Private Sub PP_BomItemsDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles PP_BomItemsDataGridView.CellEndEdit
        PP_BomItemsDataGridView.CurrentRow.Cells("UpdatedBy").Value = currentUserName
        PP_BomItemsDataGridView.CurrentRow.Cells("UpdatedDate").Value = Now
    End Sub

    Private Sub PP_BomItemsDataGridView_Enter(sender As Object, e As EventArgs) Handles PP_BomItemsDataGridView.Enter
        saveData()
    End Sub

    Private Sub PP_BomItemsDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles PP_BomItemsDataGridView.KeyDown
        If PP_BomItemsDataGridView.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.PP_BomItemsDataGridView

            cli = My.Computer.Clipboard.GetText 'get the clip board contents

            ' Block pasting SIPLACE/XML feeder positions ($X...$L...$T...). These must be loaded via the
            ' "Upload List" button so the XML feeder order is preserved. Pasting a part-number-sorted sheet
            ' keeps the correct feeder values but flattens the loading order (feeder order != XML order).
            If System.Text.RegularExpressions.Regex.IsMatch(cli, "\$X\d+\$L\d+") Then
                MsgBox("The clipboard contains SIPLACE XML feeder positions ($X...$L...$T...)." & vbCrLf & vbCrLf &
                       "Pasting is not allowed for these because it loses the XML feeder order. " &
                       "Please load this list using the 'Upload List' button so the feeder order matches the XML.",
                       MsgBoxStyle.Exclamation, "Paste blocked")
                Exit Sub
            End If

            Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters

            For i As Integer = 0 To UBound(LinesArray) - 1
                Dim CellsArray As String() = LinesArray(i).Split(vbTab)
                For j As Integer = 0 To dgv.ColumnCount - 3
                    Dim cellTxt As String = replaceControlChars(CellsArray(j))
                    If cellTxt.Length = 0 Then
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = DBNull.Value
                    Else
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt)
                    End If
                Next
                dgv.Rows(dgv.RowCount - 1).Cells("UpdatedBy").Value = currentUserName
                dgv.Rows(dgv.RowCount - 1).Cells("UpdatedDate").Value = Now
                PP_BomItemsBindingSource.EndEdit()
                dgv.CurrentCell = dgv("ComponentPartNumber", dgv.RowCount - 1) 'goto last record to commit the changes
            Next
            saveData()
            mySig.OpenConnection()
            mySig.updateValuesInPpBomFromCompMaster()
            extractNominalValues(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value)
            mySig.CloseConnection()

            saveData()

            Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))
            'extractNominalValues()
            'Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))
            If PP_BomDataGridView.CurrentRow.Cells("PcbPartNumber").Value.ToString.StartsWith("SN01") Then
                mySig.OpenConnection()
                mySig.autofixsensatacpn(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value)
                mySig.CloseConnection()
            End If
            Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))
        End If
    End Sub

    Private Function replaceControlChars(ByVal s As String) As String
        replaceControlChars = Trim(s.Replace(ControlChars.Lf, "").Replace(ControlChars.Cr, "").Replace(ControlChars.CrLf, ""))
    End Function

    Private Sub PP_BomDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles PP_BomDataGridView.CellEnter
        Dim col As DataGridViewColumn = PP_BomDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.DataPropertyName.ToString
        If PP_BomDataGridView.CurrentRow.IsNewRow Then Exit Sub
        prdNameLabel.Text = "Items for product '" & PP_BomDataGridView.CurrentRow.Cells("BomProductName").Value & "'"
        Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))

        Dim approvedBy As String = TryCast(PP_BomDataGridView.CurrentRow.Cells("ApprovedBy").Value, String)
        If approvedBy Is Nothing Then approvedBy = ""
        If approvedBy.Length = 0 Then
            toggleControls(True)
            btnEditBom.Enabled = False
        Else
            toggleControls(False)
            btnEditBom.Enabled = True
        End If

        'Dim PCBA As String = PP_BomDataGridView.CurrentRow.Cells("BomProductName").Value

        'If currentUserDbRoles.Contains("Sig_PCBA_BOM_Approver") Then
        '    toggleControls(False) 'approvers cannot edit
        '    btnEditBom.Enabled = False
        'End If

    End Sub

    Private Sub PP_BomDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles PP_BomDataGridView.KeyDown
        If e.Control = True And e.KeyCode = Keys.F Then
            findInDgv = Me.PP_BomDataGridView
            FrmFind.Show()
        End If
    End Sub

    Private Sub btnExtractNomVal_Click(sender As Object, e As EventArgs) Handles btnExtractNomVal.Click
        extractNominalValues(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value)
        Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))
    End Sub

    Private Sub extractNominalValues()
        For Each row As DataGridViewRow In PP_BomItemsDataGridView.Rows
            If Not row.IsNewRow Then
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
                    Else
                        Try
                            Dim cmdt As New DataTable
                            cmdt = mySig.GetComponentPartfromMaster(PP_BomDataGridView.CurrentRow.Cells("PcbPartNumber").Value.ToString.Substring(0, 3) & row.Cells("ComponentPartNumber").Value, 0)
                            row.Cells("MeasurementUnit").Value = cmdt.Rows(0)("MeasurementUnit")
                            row.Cells("NominalValue").Value = cmdt.Rows(0)("NominalValue")
                            row.Cells("PercentageTolerance").Value = cmdt.Rows(0)("PercentageTolerance")
                        Catch ex As Exception

                        End Try

                    End If

                End If
            End If
        Next
        mySig.OpenConnection()
        mySig.updateValuesInPpBomFromCompMaster()
        extractNominalValues(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value)
        mySig.CloseConnection()

        saveData()


    End Sub

    Private Sub btnClearNomVals_Click(sender As Object, e As EventArgs) Handles btnClearNomVals.Click
        For Each row As DataGridViewRow In PP_BomItemsDataGridView.Rows
            If Not row.IsNewRow Then
                row.Cells("MeasurementUnit").Value = DBNull.Value
                row.Cells("NominalValue").Value = DBNull.Value
                row.Cells("PercentageTolerance").Value = DBNull.Value
            End If
        Next
    End Sub

    Private Sub applyFilter()
        'Dim bs As New BindingSource
        'bs = Me.PP_BomBindingSource
        'Dim dgv As DataGridView = Me.PP_BomDataGridView
        'If dgv.RowCount = 0 Then Exit Sub

        'Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

        'If filterTxt.Length = 0 Then
        '    filterTxt = "("
        'Else
        '    filterTxt = filterTxt & " AND ("
        'End If

        'Dim splitArr() As String = Split(txtFilter.Text, ";")
        'For i = 0 To UBound(splitArr)
        '    If col.ValueType.ToString.Contains("String") Then
        '        filterTxt = filterTxt & col.DataPropertyName.ToString & " LIKE '%" & splitArr(i) & "%' OR "
        '    Else
        '        filterTxt = filterTxt & col.DataPropertyName.ToString & " = " & splitArr(i) & " OR "
        '    End If
        'Next
        'filterTxt = filterTxt.Remove(filterTxt.Length - 4) & ")"

        'Logger.WriteEntry("Filter string => " & filterTxt)

        'bs.Filter = filterTxt

        Dim dgv As DataGridView = Me.PP_BomDataGridView
        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
        Me.PP_BomBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
        Me.PcbaPrdsCreatedInMasterBindingSource.Filter = "Prd LIKE '%" & txtFilter.Text & "%'"
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If

    End Sub

    'Private Sub clearFilter()
    '    'Dim bs As New BindingSource
    '    'bs = Me.PP_BomBindingSource
    '    'bs.RemoveFilter()
    '    Me.PP_BomBindingSource.RemoveFilter()
    '    Me.PcbaPrdsCreatedInMasterBindingSource.RemoveFilter()
    '    filterTxt = ""
    '    txtFilter.Text = ""
    '    Me.Refresh()
    'End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        'If txtFilter.TextLength > 0 Then
        '    applyFilter()
        'Else
        '    clearFilter()
        'End If
        applyFilter()
    End Sub

    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        If currentUserDbRoles.Contains("Sig_PCBA_BOM_Approver") Then
            If MsgBox("Are you sure you want to approve PCBA BOM '" & PP_BomDataGridView.CurrentRow.Cells("BomProductName").Value & "' ?", vbYesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then Exit Sub
            If PP_BomItemsDataGridView.Rows.Count = 0 Then
                MsgBox("No components in list")
                Exit Sub
            End If
            Dim dgv As DataGridView = PP_BomDataGridView
            Dim approvedBy As String = TryCast(dgv.CurrentRow.Cells("ApprovedBy").Value, String)
            If approvedBy Is Nothing Then approvedBy = ""

            Dim BOMSMTLine As String = TryCast(dgv.CurrentRow.Cells("SMTLine").Value, String)
            If BOMSMTLine Is Nothing Then
                MsgBox("Please select the SMT Line", MsgBoxStyle.Information)
                Exit Sub
            End If

            Dim flag = 0
            Dim BOMPartNumber As String = TryCast(dgv.CurrentRow.Cells("DataGridViewTextBoxColumn3").Value, String)

            Dim SMTLine As DataTable = New DataTable()
            SMTLine = mySig.GetSMTDetailsForProduct(BOMPartNumber)
            If SMTLine.Rows.Count > 0 Then
                For Each num As DataRow In SMTLine.Rows
                    Dim SMTLineList = num("SMTLine").Split(";")
                    For Each SMTLine1 In SMTLineList
                        If SMTLine1.ToString().ToUpper() = BOMSMTLine.ToUpper() Then
                            GoTo Jump
                        End If
                        flag = 1
                    Next
                Next
                If flag = 1 Then
                    MsgBox("SMT Line not macthing with the Product Master Data", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If
Jump:
            If approvedBy.Length = 0 Then
                dgv.CurrentRow.Cells("ApprovedBy").Value = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                dgv.CurrentRow.Cells("LoadingListApprovedBy").Value = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                saveData()
                toggleControls(False)
            Else
                MsgBox("This PCBA BOM is already approved", MsgBoxStyle.Information)
            End If
        ElseIf currentUserDbRoles.Contains("Sig_PCBA_BOM_Approver_Quality") Then
            Dim currentTime As DateTime = DateTime.Now
            Dim timedifference As TimeSpan = currentTime - formLoadingTime
            If timedifference.TotalSeconds < 120 Then
                MsgBox("Please go through the BOM Items and try after 2min", MsgBoxStyle.Information)
                Return
            End If
            Dim dgv As DataGridView = PP_BomDataGridView
            Dim approvedBy As String = TryCast(dgv.CurrentRow.Cells("ApprovedBy").Value, String)
            Dim Loadinglistapprovedby As String = TryCast(dgv.CurrentRow.Cells("LoadingListApprovedBy").Value, String)
            If Len(approvedBy) <= 0 Then
                MessageBox.Show("BOM not Approved!")
            ElseIf Len(approvedBy) >= 0 And Len(Loadinglistapprovedby) <= 0 Then
                dgv.CurrentRow.Cells("LoadingListApprovedBy").Value = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                saveData()
                MessageBox.Show("BOM Items Approved")
            End If

        Else
            MsgBox("You are not authorised to approve PCBA BOM", MsgBoxStyle.Information)
        End If
    End Sub
    Private Sub extractNominalValues(programid As Integer)
        mySig.OpenConnection()
        mySig.updateValuesInPpBomFromCompMasterforaprogram(programid)
        mySig.CloseConnection()
    End Sub
    Private Sub toggleControls(ByVal _enable As Boolean)
        If _enable = True Then
            PP_BomDataGridView.CurrentRow.ReadOnly = False
            PP_BomItemsDataGridView.ReadOnly = False
            PP_BomItemsDataGridView.AllowUserToDeleteRows = True
            btnClearNomVals.Enabled = True
            btnExtractNomVal.Enabled = True
        Else
            PP_BomDataGridView.CurrentRow.ReadOnly = True
            PP_BomItemsDataGridView.ReadOnly = True
            PP_BomItemsDataGridView.AllowUserToDeleteRows = False
            btnClearNomVals.Enabled = False
            btnExtractNomVal.Enabled = False
        End If
    End Sub

    Private Sub btnEditBom_Click(sender As Object, e As EventArgs) Handles btnEditBom.Click
        If MsgBox("Approval will be cleared for this product. Are you sure you want to edit?", vbYesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
            Exit Sub
        End If
        PP_BomDataGridView.CurrentRow.Cells("ApprovedBy").Value = DBNull.Value
        PP_BomDataGridView.CurrentRow.Cells("LoadingListApprovedBy").Value = DBNull.Value
        PP_BomDataGridView.CurrentRow.Cells("EditedBy").Value = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
        saveData()
        toggleControls(True)
    End Sub

    Private Sub PP_BomDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles PP_BomDataGridView.DataError
        'suppress combo box error
    End Sub
    Private Sub PP_BomDataGridView_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles PP_BomDataGridView.CellValidating
        If e.ColumnIndex >= 0 AndAlso e.RowIndex >= 0 Then
            Dim cellValue As String = e.FormattedValue.ToString()
            Dim trimmedValue As String = cellValue.Trim() ' Trim any leading or trailing spaces

            If cellValue <> trimmedValue Then
                ' Update the cell value with the trimmed value
                PP_BomDataGridView.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = trimmedValue
            End If
        End If
    End Sub

    Private Sub UploadListLine1_Click(sender As Object, e As EventArgs) Handles UploadListLine1.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "XML files (*.xml)|*.xml"
        openFileDialog.Title = "Select XML File"
        Dim machinecode As New Dictionary(Of String, String)
        machinecode.Add("1-1", "$X20011980$L1$T0")
        machinecode.Add("1-2", "$X20011980$L2$T0")
        machinecode.Add("2-1", "$X20011979$L1$T0")
        machinecode.Add("2-2", "$X20011979$L2$T0")
        machinecode.Add("3-1", "$X20011981$L1$T0")
        machinecode.Add("3-2", "$X20011981$L2$T0")

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Me.Cursor = Cursors.WaitCursor
            Dim xmlFilePath As String = openFileDialog.FileName
            Dim resultList As New List(Of BomFeederInfo)

            Dim doc As XDocument = XDocument.Load(xmlFilePath)
            Dim ns As XNamespace = "http://tempuri.org/ExportDsSetup.xsd"

            For Each machine In doc.Descendants(ns + "Machine")
                Dim machineName As String = machine.Element(ns + "MachineName")?.Value
                Dim FeederPos As String

                For Each table In machine.Elements(ns + "Table")
                    Dim tableLocation As String = table.Element(ns + "TableLocationName")?.Value
                    FeederPos = machineName.Substring(machineName.Length - 1)
                    FeederPos += "-" + tableLocation.Substring(0, 1)
                    For Each Feederr In table.Elements(ns + "Feeder")
                        Dim trackNr As String = Integer.Parse(Feederr.Element(ns + "TrackNr")?.Value).ToString("D2")
                        Dim feederType As String = Feederr.Element(ns + "Feedertype")?.Value

                        For Each division In Feederr.Elements(ns + "Division")
                            Dim component As String = division.Element(ns + "Component")?.Value
                            Dim pitch As String = division.Element(ns + "Pitch")?.Value
                            Dim pickups As String = division.Element(ns + "Pickups")?.Value
                            Dim compComment As String = division.Element(ns + "CompComment")?.Value

                            resultList.Add(New BomFeederInfo With {
                                .Machine = machineName,
                                .TableLocationName = tableLocation,
                                .feederpos = machinecode(FeederPos) + trackNr,
                                .TrackNr = trackNr,
                                .FeederType = feederType,
                                .Component = component,
                                .Pitch = pitch,
                                .Pickups = pickups,
                                .CompComment = compComment
                            })
                        Next
                    Next
                Next
            Next

            For Each item In resultList
                Dim newRow As DataRowView = CType(PP_BomItemsBindingSource.AddNew(), DataRowView)
                newRow("UpdatedBy") = currentUserName
                newRow("FeederPosition") = item.feederpos
                newRow("ComponentPartNumber") = item.Component
                newRow("ComponentDescription") = item.CompComment
                newRow("Feeder") = item.FeederType
                newRow("FeedPitch") = item.Pitch
                newRow("QtyPerBoard") = item.Pickups
                newRow("UpdatedDate") = Now
                PP_BomItemsBindingSource.EndEdit()
            Next
            saveData()
            mySig.OpenConnection()
            mySig.updateValuesInPpBomFromCompMaster()
            extractNominalValues(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value)
            mySig.CloseConnection()
            saveData()
            Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))
            Me.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub UploadListLine2_Click(sender As Object, e As EventArgs) Handles UploadListLine2.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "XML files (*.xml)|*.xml"
        openFileDialog.Title = "Select XML File"
        Dim machinecode As New Dictionary(Of String, String)
        machinecode.Add("1-1", "$X20011980$L1$T0")
        machinecode.Add("1-2", "$X20011980$L2$T0")
        machinecode.Add("2-1", "$X20011979$L1$T0")
        machinecode.Add("2-2", "$X20011979$L2$T0")
        machinecode.Add("3-1", "$X20011981$L1$T0")
        machinecode.Add("3-2", "$X20011981$L2$T0")


        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Me.Cursor = Cursors.WaitCursor
            Dim xmlFilePath As String = openFileDialog.FileName
            Dim resultList As New List(Of BomFeederInfo)

            Dim doc As XDocument = XDocument.Load(xmlFilePath)
            Dim ns As XNamespace = "http://tempuri.org/ExportDsSetup.xsd"

            ' Loop through each machine
            For Each machine In doc.Descendants(ns + "Machine")
                Dim machineName As String = machine.Element(ns + "MachineName")?.Value
                Dim FeederPos As String

                ' Loop through each table
                For Each table In machine.Elements(ns + "Table")
                    Dim tableLocation As String = table.Element(ns + "TableLocationName")?.Value
                    FeederPos = machineName.Substring(machineName.Length - 1)
                    FeederPos += "-" + tableLocation.Substring(0, 1)
                    ' Loop through each feeder
                    For Each Feederr In table.Elements(ns + "Feeder")
                        Dim trackNr As String = Integer.Parse(Feederr.Element(ns + "TrackNr")?.Value).ToString("D2")
                        Dim feederType As String = Feederr.Element(ns + "Feedertype")?.Value

                        ' Loop through each division (usually only 1)
                        For Each division In Feederr.Elements(ns + "Division")
                            Dim component As String = division.Element(ns + "Component")?.Value
                            Dim pitch As String = division.Element(ns + "Pitch")?.Value
                            Dim pickups As String = division.Element(ns + "Pickups")?.Value
                            Dim compComment As String = division.Element(ns + "CompComment")?.Value

                            resultList.Add(New BomFeederInfo With {
                                .Machine = machineName,
                                .TableLocationName = tableLocation,
                                .feederpos = machinecode(FeederPos) + trackNr,
                                .TrackNr = trackNr,
                                .FeederType = feederType,
                                .Component = component,
                                .Pitch = pitch,
                                .Pickups = pickups,
                                .CompComment = compComment
                            })
                        Next
                    Next
                Next
            Next
            Dim dgv As DataGridView = Me.PP_BomItemsDataGridView
            ' Output results to console (you can bind to a DataGridView here if needed)
            For Each item In resultList
                Dim newRow As DataRowView = CType(PP_BomItemsBindingSource.AddNew(), DataRowView)

                newRow("UpdatedBy") = currentUserName
                newRow("FeederPosition") = item.feederpos
                newRow("ComponentPartNumber") = item.Component
                newRow("ComponentDescription") = item.CompComment
                newRow("Feeder") = item.FeederType
                newRow("FeedPitch") = item.Pitch
                newRow("QtyPerBoard") = item.Pickups
                newRow("UpdatedDate") = Now

                PP_BomItemsBindingSource.EndEdit()
            Next
            saveData()
            mySig.OpenConnection()
            mySig.updateValuesInPpBomFromCompMaster()
            extractNominalValues(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value)
            mySig.CloseConnection()

            saveData()

            Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))
            Me.Cursor = Cursors.Default
        End If

    End Sub

    Private Sub UploadListLine3_Click(sender As Object, e As EventArgs) Handles UploadListLine3.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "XML files (*.xml)|*.xml"
        openFileDialog.Title = "Select XML File"
        Dim machinecode As New Dictionary(Of String, String)
        machinecode.Add("1-1", "$X20011980$L1$T0")
        machinecode.Add("1-2", "$X20011980$L2$T0")
        machinecode.Add("2-1", "$X20011979$L1$T0")
        machinecode.Add("2-2", "$X20011979$L2$T0")
        machinecode.Add("3-1", "$X20011981$L1$T0")
        machinecode.Add("3-2", "$X20011981$L2$T0")
        machinecode.Add("M1-s1", "$X20015248$L1$T0")
        machinecode.Add("M1-s2", "$X20015248$L2$T0")
        machinecode.Add("M2-s1", "$X20013575$L1$T0")
        machinecode.Add("M2-s2", "$X20013575$L2$T0")


        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Me.Cursor = Cursors.WaitCursor
            Dim xmlFilePath As String = openFileDialog.FileName
            Dim resultList As New List(Of BomFeederInfo)

            Dim doc As XDocument = XDocument.Load(xmlFilePath)
            Dim ns As XNamespace = "http://tempuri.org/ExportDsSetup.xsd"

            For Each machine In doc.Descendants(ns + "Machine")
                Dim machineName As String = machine.Element(ns + "MachineName")?.Value
                Dim FeederPos As String

                For Each table In machine.Elements(ns + "Table")
                    Dim tableLocation As String = table.Element(ns + "TableLocationName")?.Value
                    ' Line 3 (SX V3) modules map by "M<machineNr>-s<side>" => $X20015248 (M1) / $X20013575 (M2)
                    FeederPos = "M" + machineName.Substring(machineName.Length - 1)
                    FeederPos += "-s" + tableLocation.Substring(0, 1)
                    For Each Feederr In table.Elements(ns + "Feeder")
                        Dim trackNr As String = Integer.Parse(Feederr.Element(ns + "TrackNr")?.Value).ToString("D2")
                        Dim feederType As String = Feederr.Element(ns + "Feedertype")?.Value

                        For Each division In Feederr.Elements(ns + "Division")
                            Dim component As String = division.Element(ns + "Component")?.Value
                            Dim pitch As String = division.Element(ns + "Pitch")?.Value
                            Dim pickups As String = division.Element(ns + "Pickups")?.Value
                            Dim compComment As String = division.Element(ns + "CompComment")?.Value

                            resultList.Add(New BomFeederInfo With {
                                .Machine = machineName,
                                .TableLocationName = tableLocation,
                                .feederpos = machinecode(FeederPos) + trackNr,
                                .TrackNr = trackNr,
                                .FeederType = feederType,
                                .Component = component,
                                .Pitch = pitch,
                                .Pickups = pickups,
                                .CompComment = compComment
                            })
                        Next
                    Next
                Next
            Next

            For Each item In resultList
                Dim newRow As DataRowView = CType(PP_BomItemsBindingSource.AddNew(), DataRowView)
                newRow("UpdatedBy") = currentUserName
                newRow("FeederPosition") = item.feederpos
                newRow("ComponentPartNumber") = item.Component
                newRow("ComponentDescription") = item.CompComment
                newRow("Feeder") = item.FeederType
                newRow("FeedPitch") = item.Pitch
                newRow("QtyPerBoard") = item.Pickups
                newRow("UpdatedDate") = Now
                PP_BomItemsBindingSource.EndEdit()
            Next
            saveData()
            mySig.OpenConnection()
            mySig.updateValuesInPpBomFromCompMaster()
            extractNominalValues(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value)
            mySig.CloseConnection()
            saveData()
            Me.PP_BomItemsTableAdapter.Fill(Me.DataSetPp.PP_BomItems, CInt(PP_BomDataGridView.CurrentRow.Cells("BomProductID").Value))
            Me.Cursor = Cursors.Default
        End If
    End Sub

End Class
Public Class BomFeederInfo
    Public Property Machine As String
    Public Property TableLocationName As String
    Public Property feederpos As String
    Public Property TrackNr As String
    Public Property FeederType As String
    Public Property Component As String
    Public Property Pitch As String
    Public Property Pickups As String
    Public Property CompComment As String
End Class