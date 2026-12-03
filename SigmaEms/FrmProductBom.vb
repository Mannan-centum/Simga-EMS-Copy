Public Class FrmProductBom
    Dim mySig As New SigmaDataHandler

    Dim OperationList As New List(Of String)
    Dim isLoading As Boolean = False

    Private Sub ProductBomBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductBomBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.ProductBomBindingSource.EndEdit()
        Me.ProductBomTableAdapter.Update(Me.DataSetMaster.ProductBom)
    End Sub

    Private Sub FrmProductBom_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmProductBom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.txtPrdId.Text = FrmProductMaster.ProductIDTextBox.Text
        Me.Text = "BOM (" & FrmProductMaster.ProductCodeTextBox.Text & " - " & FrmProductMaster.ProductDescriptionTextBox.Text & ")"
        Me.ProductBomTableAdapter.Fill(Me.DataSetMaster.ProductBom, CInt(Me.txtPrdId.Text))
        If FrmProductMaster.ApprovedByTextBox.TextLength > 0 Then 'Approved product
            Me.ProductBomDataGridView.ReadOnly = True
            Me.ProductBomDataGridView.AllowUserToDeleteRows = False
        End If

        If mySig.IsuseNewbackendtraceenabled(CInt(Me.txtPrdId.Text)) Then
            isLoading = True
            Backendtrace.CheckState = CheckState.Checked
            isLoading = False
        End If
        OperationList = mySig.LoadOperationsFromDatabase(CInt(Me.txtPrdId.Text))
        StyleOperationColumn()
        AddBlankToCategoryDropdown()
    End Sub

    Private Sub AddBlankToCategoryDropdown()
        If ProductBomDataGridView.Columns.Contains("ComponentCategory") Then
            Dim catCol = TryCast(ProductBomDataGridView.Columns("ComponentCategory"), DataGridViewComboBoxColumn)
            If catCol IsNot Nothing AndAlso Not catCol.Items.Contains("") Then
                catCol.Items.Insert(0, "")
            End If
        End If
    End Sub

    Private Sub ProductBomDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles ProductBomDataGridView.DataError
        If e.ColumnIndex >= 0 AndAlso
           ProductBomDataGridView.Columns(e.ColumnIndex).Name = "ComponentCategory" Then
            e.ThrowException = False
        End If
    End Sub
    Private Sub StyleOperationColumn()
        ' Only style if grid is NOT read-only (unapproved product)
        If ProductBomDataGridView.ReadOnly Then Exit Sub

        If ProductBomDataGridView.Columns.Contains("OperationName") Then
            Dim col = ProductBomDataGridView.Columns("OperationName")
            col.DefaultCellStyle.BackColor = Color.LightYellow
            col.DefaultCellStyle.ForeColor = Color.DarkBlue
            col.ToolTipText = "Click to select operations"
            col.ReadOnly = True  ' Prevent direct typing; use popup only
            col.Width = 200
        End If
    End Sub

    Private Sub ProductBomDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles ProductBomDataGridView.KeyDown
        If ProductBomDataGridView.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V

            Dim cli As String = ""
            Dim dgv As DataGridView = Me.ProductBomDataGridView

            cli = My.Computer.Clipboard.GetText 'get the clip board contents
            Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters

            For i As Integer = 0 To UBound(LinesArray) - 1
                Dim CellsArray As String() = LinesArray(i).Split(vbTab)
                Dim partnb = Len(replaceControlChars(CellsArray(0)))
                Dim partnbTrim = Len(replaceControlChars(CellsArray(0)).Trim())
                If partnb <> partnbTrim Then
                    MsgBox("The Component " & replaceControlChars(CellsArray(0)).Trim() & " Contains Space. Please remove the space and update the BOM")
                    Exit Sub
                End If

                dgv.Rows(dgv.RowCount - 1).Cells("ProductID").Value = txtPrdId.Text
                For j As Integer = 1 To dgv.ColumnCount - 2
                    If j - 1 >= 0 AndAlso j - 1 < CellsArray.Length Then
                        Dim cellTxt1 As String = replaceControlChars(CellsArray(j - 1)).Trim()
                        Dim cellTxt As String = cellTxt1.Trim()
                        If cellTxt.Length = 0 Then
                            dgv.Rows(dgv.RowCount - 1).Cells(j).Value = DBNull.Value
                            If dgv.Rows(dgv.RowCount - 1).Cells(j).OwningColumn.Name = "InsertedBy" Then
                                dgv.Rows(dgv.RowCount - 1).Cells(j).Value = currentUserName
                            End If
                        Else
                            If dgv.Rows(dgv.RowCount - 1).Cells(j).OwningColumn.Name = "InsertedBy" Then
                                dgv.Rows(dgv.RowCount - 1).Cells(j).Value = currentUserName
                            ElseIf dgv.Rows(dgv.RowCount - 1).Cells(j).OwningColumn.Name = "CompLocation" Then
                                dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt).Replace(",", ";") & ";"
                            ElseIf dgv.Rows(dgv.RowCount - 1).Cells(j).OwningColumn.Name = "CompDescription" Then
                                dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt).Replace("'", "-")

                            ElseIf dgv.Rows(dgv.RowCount - 1).Cells(j).OwningColumn.Name = "ComponentCategory" Then

                            Else
                                dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt)
                            End If
                        End If
                        dgv.Rows(dgv.RowCount - 1).Cells("InsertedBy").Value = currentUserName
                    End If

                Next

                ProductBomBindingSource.EndEdit()
                dgv.CurrentCell = dgv("ComponentPartNb", dgv.RowCount - 1) 'goto last record to commit the changes
            Next
        End If
    End Sub

    Public Function replaceControlChars(ByVal s As String) As String
        replaceControlChars = Trim(s.Replace(ControlChars.Lf, "").Replace(ControlChars.Cr, "").Replace(ControlChars.CrLf, ""))
    End Function

    Private Sub ProductBomDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles ProductBomDataGridView.CellEndEdit
        ProductBomDataGridView.CurrentRow.Cells("ProductID").Value = txtPrdId.Text
    End Sub

    Private Sub Backendtrace_CheckedChanged(sender As Object, e As EventArgs) Handles Backendtrace.CheckedChanged
        If Backendtrace.CheckState = CheckState.Checked Then
            If Not isLoading Then
                Dim withStage As Integer = 0
                For Each r As DataGridViewRow In ProductBomDataGridView.Rows
                    If r.IsNewRow Then Continue For
                    If Convert.ToString(r.Cells("OperationName").Value).Trim() <> "" Then withStage += 1
                Next
                If withStage = 0 Then
                    MessageBox.Show("Select the Operation Name (stage) for at least one part number before enabling New Backend Trace.",
                                    "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Backendtrace.CheckState = CheckState.Unchecked
                    Exit Sub
                End If
            End If

            'If mySig.iscomponentlocationavailable(CInt(Me.txtPrdId.Text)) < 1 Then
            '    MessageBox.Show("Please Specify Stage wise Component Locations", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    Backendtrace.CheckState = CheckState.Unchecked

            '    Me.ProductBomTableAdapter.UpdateQuery(0, CInt(Me.txtPrdId.Text))

            'Else
            Me.ProductBomTableAdapter.UpdateQuery(1, CInt(Me.txtPrdId.Text))
            'End If
        End If
    End Sub

    Private Sub ProductBomDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles ProductBomDataGridView.CellClick

        ' Ignore header row, read-only grid (approved product), or wrong column
        If e.RowIndex < 0 Then Exit Sub
        'If ProductBomDataGridView.ReadOnly Then Exit Sub
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            If ProductBomDataGridView.Columns(e.ColumnIndex).Name <> "OperationName" Then Exit Sub
        End If


        ' No operations loaded? Warn user
        'If operationOptions Is Nothing OrElse operationOptions.Count = 0 Then
        '    MessageBox.Show("No operations available for this product.",
        '                   "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '    Exit Sub
        'End If

        Dim cell = ProductBomDataGridView.Rows(e.RowIndex).Cells("OperationName")
        Dim currentValue As String = ""

        If cell.Value IsNot Nothing AndAlso cell.Value IsNot DBNull.Value Then
            currentValue = cell.Value.ToString()
        End If

        ' Position popup below the clicked cell
        Dim cellRect = ProductBomDataGridView.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, True)
        Dim screenPos = ProductBomDataGridView.PointToScreen(New Point(cellRect.Left, cellRect.Bottom))

        Using popup As New MultiSelectDropdown()
            popup.AvailableOptions = OperationList
            popup.LoadOptions(currentValue)
            popup.Location = screenPos
            popup.StartPosition = FormStartPosition.Manual

            If popup.ShowDialog() = DialogResult.OK Then
                ' Join selected values as comma-separated and set in cell
                cell.Value = String.Join(", ", popup.SelectedValues)
            End If
        End Using
    End Sub

    ' Change cursor to hand when hovering OperationName column
    Private Sub ProductBomDataGridView_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) _
            Handles ProductBomDataGridView.CellMouseEnter
        If e.RowIndex >= 0 AndAlso
           e.ColumnIndex >= 0 AndAlso
           Not ProductBomDataGridView.ReadOnly AndAlso
           ProductBomDataGridView.Columns(e.ColumnIndex).Name = "OperationName" Then
            ProductBomDataGridView.Cursor = Cursors.Hand
        Else
            ProductBomDataGridView.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub ProductBomDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles ProductBomDataGridView.CellContentClick

    End Sub
End Class