Imports ClosedXML.Excel
Imports Microsoft.Office.Interop
Public Class FormMPNBlock

    Dim mySig As New SigmaDataHandler
    Dim filterTxt As String = ""
    Private Sub FormMPNBlock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetMPNBlock.TblMPNBlock' table. You can move, or remove it, as needed.
        Me.TblMPNBlockTableAdapter.Fill(Me.DataSetMPNBlock.TblMPNBlock)
        'TODO: This line of code loads data into the 'DataSetMPNBlock.TblMPNBlock' table. You can move, or remove it, as needed.
        Me.TblMPNBlockTableAdapter.Fill(Me.DataSetMPNBlock.TblMPNBlock)


    End Sub



    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        TxtBlockedDate.Text = Now
        TxtBlockedBy.Text = currentUserName
        Me.Validate()
        Me.TblMPNBlockBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetMPNBlock)
    End Sub

    Private Sub BtnAddNew_Click(sender As Object, e As EventArgs) Handles BtnAddNew.Click
        TblMPNBlockBindingSource.AddNew()
    End Sub

    Private Sub BtnBrowse_Click(sender As Object, e As EventArgs) Handles BtnBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            TxtBulk.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        If TxtBulk.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If

        Try
            Cursor = Cursors.WaitCursor


            Using xLRows = New XLWorkbook(TxtBulk.Text).Worksheet(1).Rows()

                Dim xLRow = xLRows.Skip(1).Take(1).FirstOrDefault()
                For Each xLRow In xLRows

                    Dim CPN = Convert.ToString(xLRow.Cell(1).Value)
                    Dim MPN = Convert.ToString(xLRow.Cell(2).Value)
                    Dim MFR = Convert.ToString(xLRow.Cell(3).Value)
                    Dim BlockedType = Convert.ToString(xLRow.Cell(4).Value)
                    Dim BlockReference = Convert.ToString(xLRow.Cell(5).Value)
                    Dim BlockedBy = currentUserName
                    Dim BlockedDate = Now

                    If Not CPN.IsNullOrWhiteSpace() And CPN <> "CPN" Then
                        mySig.InsertMPNBlock(CPN, MPN, MFR, BlockedType, BlockReference, BlockedBy, BlockedDate)
                    End If

                Next
                ' End If
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            TxtBulk.Clear()
            Cursor = Cursors.Default
            TblMPNBlockDataGridView.DataSource = mySig.GetMPNdetails()
            MsgBox("Data Uploaded")
        End Try

    End Sub
    Private Sub applyFilter()
        Dim bs As New BindingSource
        bs = Me.TblMPNBlockBindingSource
        Dim dgv As DataGridView = Me.TblMPNBlockDataGridView
        If dgv.RowCount = 0 Then Exit Sub

        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

        If filterTxt.Length = 0 Then
            filterTxt = "("
        Else
            filterTxt = filterTxt & " AND ("
        End If

        Dim splitArr() As String = Split(txtfilter.Text, ";")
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
        bs = Me.TblMPNBlockBindingSource
        bs.RemoveFilter()
        filterTxt = ""
        txtfilter.Text = ""
        Me.Refresh()
    End Sub
    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtfilter.TextChanged
        If txtfilter.TextLength > 0 Then
            applyFilter()
        Else
            clearFilter()
        End If
    End Sub
    Private Sub TblMPNBlockDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles TblMPNBlockDataGridView.CellEnter
        Dim col As DataGridViewColumn = TblMPNBlockDataGridView.CurrentCell.OwningColumn
        LblFilter.Text = "Filter by " & col.DataPropertyName.ToString
    End Sub
End Class