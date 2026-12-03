Imports Org.BouncyCastle.Bcpg
Imports ClosedXML.Excel
Public Class FormCycleCount
    Dim filtertext As String = ""
    Dim sigmaDataHandler As New SigmaDataHandler
    Dim LNDBHandler As New baanLiveDbHandler

    Private Sub Tbl_CycleCountBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles Tbl_CycleCountBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.Tbl_CycleCountBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetCycleCount)
    End Sub
    Private Sub dgvfill()

        If Not currentUserDbRoles.Contains("Sig_CycleCountAdmin") Then


            Me.Tbl_CycleCountTableAdapter.Fill(Me.DataSetCycleCount.Tbl_CycleCount, currentUserName, 0)

        Else
            Me.Tbl_CycleCountTableAdapter.Fill(Me.DataSetCycleCount.Tbl_CycleCount, "", 1)
        End If
        If Tbl_CycleCountDataGridView.Rows.Count > 0 Then
            Tbl_CycleCountDataGridView.Rows(0).Selected = True
        End If
    End Sub
    Private Sub FormCycleCount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvfill()

    End Sub

    Private Sub Tbl_CycleCountDataGridView_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles Tbl_CycleCountDataGridView.ColumnHeaderMouseClick
        Label1.Text = "Filter by" & " " & Tbl_CycleCountDataGridView.Columns(e.ColumnIndex).Name
        filtertext = Tbl_CycleCountDataGridView.Columns(e.ColumnIndex).Name
    End Sub



    Private Sub ScannedItemTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles ScannedItemTextBox.KeyDown
        If e.KeyCode = Keys.Enter Then
            dgvfill()

            If TextBoxrunningTagNumber.Text.Length > 0 Then
                'If ScannedItemTextBox.Text.Contains("!"c) Then
                Dim partnumber = ScannedItemTextBox.Text.Trim
                LNDBHandler.OpenConnection()
                    Dim desc() = LNDBHandler.getDescriptionOfCPN(partnumber).Split("@")
                    LNDBHandler.CloseConnection()
                    If desc IsNot Nothing Then
                        sigmaDataHandler.OpenConnection()
                    sigmaDataHandler.AppendCycleCount("EWP" & TextBoxrunningTagNumber.Text, partnumber, desc(0), "EWP", "", desc(1), 0)
                    sigmaDataHandler.CloseConnection()
                    dgvfill()
                    ScannedItemTextBox.Clear()
                    Else
                        MessageBox.Show("Part number not found in LN", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        ScannedItemTextBox.Clear()
                    End If
                'ElseIf ScannedItemTextBox.Text.Length > 0 Then
                '    Dim SerialNumber = ScannedItemTextBox.Text.Trim
                '    sigmaDataHandler.OpenConnection()
                '    Dim parantSerialnumber = sigmaDataHandler.GetCentumSerialNb(SerialNumber)
                '    sigmaDataHandler.CloseConnection()
                '    If parantSerialnumber Is Nothing Then
                '        sigmaDataHandler.OpenConnection()
                '        Dim desc = sigmaDataHandler.getProductCodeandDescforslnb(SerialNumber)
                '        sigmaDataHandler.CloseConnection()
                '        If desc.Count > 0 Then
                '            For Each item In desc
                '                sigmaDataHandler.OpenConnection()
                '                sigmaDataHandler.AppendCycleCount(TextBoxrunningTagNumber.Text, item.Key, item.Value, "", "", "", 0)
                '                sigmaDataHandler.CloseConnection()
                '            Next
                '            Me.Tbl_CycleCountTableAdapter.Fill(Me.DataSetCycleCount.Tbl_CycleCount)
                '            ScannedItemTextBox.Clear()
                '        End If
                '    Else
                '        sigmaDataHandler.OpenConnection()
                '        Dim desc = sigmaDataHandler.getProductCodeandDescforslnb(parantSerialnumber)
                '        sigmaDataHandler.CloseConnection()
                '        If desc.Count > 0 Then
                '            For Each item In desc
                '                sigmaDataHandler.OpenConnection()
                '                sigmaDataHandler.AppendCycleCount(TextBoxrunningTagNumber.Text, item.Key, item.Value, "", "", "", 0)
                '                sigmaDataHandler.CloseConnection()
                '            Next
                '            Me.Tbl_CycleCountTableAdapter.Fill(Me.DataSetCycleCount.Tbl_CycleCount)
                '            ScannedItemTextBox.Clear()
                '        End If
                '    End If


                'End If
            Else
                MessageBox.Show("Please Enter Tag Number", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ScannedItemTextBox.Clear()
            End If

        End If
    End Sub

    Private Function isfound(partnumber As String) As Boolean
        For Each row As DataGridViewRow In Tbl_CycleCountDataGridView.Rows
            If row.Cells(1).Value IsNot Nothing Then
                Dim cellValue As String = row.Cells(1).Value.ToString()
                If cellValue = partnumber Then
                    Tbl_CycleCountDataGridView.CurrentCell = Tbl_CycleCountDataGridView.Rows(row.Index).Cells(1)
                    Tbl_CycleCountDataGridView.Rows(row.Index).Selected = True
                    Return True
                End If
            End If
        Next
        Return False
    End Function

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        OpenFileDialog1.Filter = "Excel File|*.xlsx"
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            txtExcelFile.Text = OpenFileDialog1.FileName
        End If
    End Sub

    'Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click

    '    If txtExcelFile.TextLength = 0 Then
    '        MsgBox("Select the forecast quantity excel file", vbInformation)
    '        Exit Sub
    '    End If

    '    btnBrowse.Enabled = False
    '    btnImport.Enabled = False
    '    Me.Cursor = Cursors.WaitCursor

    '    Dim xlApp As Microsoft.Office.Interop.Excel.Application = Nothing
    '    Dim xlWorkBook As Microsoft.Office.Interop.Excel.Workbook = Nothing
    '    Dim xlWorkSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

    '    Try
    '        Dim sheetName As String = "Sheet1"
    '        xlApp = New Microsoft.Office.Interop.Excel.Application
    '        xlApp.Visible = False                                        ' Keep Excel hidden
    '        xlWorkBook = xlApp.Workbooks.Open(txtExcelFile.Text)
    '        xlWorkSheet = CType(xlWorkBook.Sheets(sheetName), Microsoft.Office.Interop.Excel.Worksheet)

    '        Dim rng As Microsoft.Office.Interop.Excel.Range = xlWorkSheet.UsedRange
    '        Dim lastRow As Integer = rng.Rows.Count                      ' Actual last row with data
    '        Dim lastCol As Integer = rng.Columns.Count

    '        Dim data As New List(Of List(Of String))

    '        For rCnt = 2 To lastRow                                      ' Start from row 2, stop at actual last row
    '            Dim rowValues As New List(Of String)
    '            Dim hasData As Boolean = False

    '            For cCnt = 1 To lastCol
    '                Dim cell As Microsoft.Office.Interop.Excel.Range =
    '                    CType(rng.Cells(rCnt, cCnt), Microsoft.Office.Interop.Excel.Range)
    '                Dim cellValue As String = If(cell.Value IsNot Nothing, cell.Value.ToString().Trim(), "")

    '                If Not String.IsNullOrEmpty(cellValue) Then
    '                    hasData = True
    '                End If

    '                rowValues.Add(If(String.IsNullOrEmpty(cellValue), "N/A", cellValue))
    '            Next

    '            If hasData Then
    '                data.Add(rowValues)
    '            End If
    '        Next

    '        sigmaDataHandler.OpenConnection()
    '        For Each valList In data
    '            If valList.Count >= 7 Then
    '                sigmaDataHandler.AppendCycleCount(
    '                    valList(0)?.Trim(),
    '                    valList(1)?.Trim(),
    '                    valList(2)?.Trim(),
    '                    valList(3)?.Trim(),
    '                    valList(4)?.Trim(),
    '                    valList(5)?.Trim(),
    '                    valList(6)?.Trim()
    '                )
    '            End If
    '        Next
    '        sigmaDataHandler.CloseConnection()

    '        dgvfill()
    '        MsgBox("Import completed successfully.", vbInformation)

    '    Catch ex As Exception
    '        MsgBox("Error during import: " & ex.Message, vbCritical)

    '    Finally
    '        ' Always clean up Excel objects
    '        If xlWorkBook IsNot Nothing Then xlWorkBook.Close(False)
    '        If xlApp IsNot Nothing Then xlApp.Quit()
    '        ReleaseObject(xlWorkSheet)
    '        ReleaseObject(xlWorkBook)
    '        ReleaseObject(xlApp)

    '        btnBrowse.Enabled = True
    '        btnImport.Enabled = True
    '        Me.Cursor = Cursors.Default
    '    End Try
    'End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        If txtExcelFile.TextLength = 0 Then
            MsgBox("Select the forecast quantity excel file", vbInformation)
            Exit Sub
        End If

        btnBrowse.Enabled = False
        btnImport.Enabled = False
        Me.Cursor = Cursors.WaitCursor

        Try
            Dim data As New List(Of List(Of String))

            ' ClosedXML automatically releases file lock when Using block exits (even on error)
            Using workbook As New ClosedXML.Excel.XLWorkbook(txtExcelFile.Text)
                Dim ws As ClosedXML.Excel.IXLWorksheet = Nothing

                ' Check if sheet exists
                If Not workbook.TryGetWorksheet("Sheet1", ws) Then
                    MsgBox("Sheet 'Sheet1' not found in the selected Excel file.", vbExclamation)
                    Exit Sub
                End If

                Dim lastRow As Integer = If(ws.LastRowUsed() IsNot Nothing, ws.LastRowUsed().RowNumber(), 0)
                Dim lastCol As Integer = If(ws.LastColumnUsed() IsNot Nothing, ws.LastColumnUsed().ColumnNumber(), 0)

                If lastRow < 2 OrElse lastCol = 0 Then
                    MsgBox("No data found in the Excel file.", vbExclamation)
                    Exit Sub
                End If

                For rCnt = 2 To lastRow
                    Dim rowValues As New List(Of String)
                    Dim hasData As Boolean = False

                    For cCnt = 1 To lastCol
                        Dim cellValue As String = ws.Cell(rCnt, cCnt).GetString().Trim()

                        If Not String.IsNullOrEmpty(cellValue) Then
                            hasData = True
                        End If

                        rowValues.Add(If(String.IsNullOrEmpty(cellValue), "N/A", cellValue))
                    Next

                    If hasData Then
                        data.Add(rowValues)
                    End If
                Next

            End Using  ' <-- File is fully released here, whether success or exception

            ' DB operations outside Using block (file already released)
            sigmaDataHandler.OpenConnection()
            Try
                For Each valList In data
                    If valList.Count >= 7 Then
                        sigmaDataHandler.AppendCycleCount(
                        valList(0)?.Trim(),
                        valList(1)?.Trim(),
                        valList(2)?.Trim(),
                        valList(3)?.Trim(),
                        valList(4)?.Trim(),
                        valList(5)?.Trim(),
                        valList(6)?.Trim()
                    )
                    End If
                Next
            Finally
                sigmaDataHandler.CloseConnection()  ' Always close DB connection
            End Try

            dgvfill()
            MsgBox("Import completed successfully.", vbInformation)

        Catch ex As Exception
            MsgBox("Excel error: " & ex.Message, vbCritical)
        Catch ex As IO.IOException
            MsgBox("File is in use or cannot be accessed: " & ex.Message, vbCritical)
        Catch ex As Exception
            MsgBox("Error during import: " & ex.Message, vbCritical)
        Finally
            btnBrowse.Enabled = True
            btnImport.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
    End Sub


    Private Sub ReleaseObject(ByVal obj As Object)
        Try
            If obj IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
                obj = Nothing
            End If
        Catch ex As Exception
            MsgBox("Error releasing object: " & ex.Message, vbExclamation)
        Finally
            GC.Collect()
        End Try
    End Sub

    Private Sub filtertexttextbox_TextChanged(sender As Object, e As EventArgs) Handles filtertexttextbox.TextChanged
        If filtertext.Length > 0 Then
            Tbl_CycleCountBindingSource.Filter = filtertext & " like '%" & filtertexttextbox.Text & "%'"
        End If
    End Sub

    Private Sub FormCycleCount_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Me.Validate()
        Me.Tbl_CycleCountBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetCycleCount)
    End Sub


    Private Sub Tbl_CycleCountDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles Tbl_CycleCountDataGridView.DataError
        MessageBox.Show("Error in cell [" & e.ColumnIndex & ", " & e.RowIndex & "]: " & e.Exception.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Tbl_CycleCountDataGridView.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = DBNull.Value

        e.ThrowException = False

    End Sub


End Class