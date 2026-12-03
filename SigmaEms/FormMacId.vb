Imports ClosedXML.Excel

Public Class FormMacId

    Dim SigmaDataHandler As New SigmaDataHandler
    Dim productId As Long = 0L
    Private Sub FormMacId_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        productId = Convert.ToInt64(FrmProductMaster.ProductIDTextBox.Text)

        DataGridViewFreshMacIds.DataSource = SigmaDataHandler.GetMacIdsForProductId(productId)
    End Sub

    Private Sub ButtonBrowse_Click(sender As Object, e As EventArgs) Handles ButtonBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            TextBoxFilePath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub ButtonUpload_Click(sender As Object, e As EventArgs) Handles ButtonUpload.Click
        If TextBoxFilePath.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If

        Try
            Cursor = Cursors.WaitCursor

            Using xLRows = New XLWorkbook(TextBoxFilePath.Text).Worksheet(1).Rows()


                For Each xLRow In xLRows

                    Dim macIdCell = Convert.ToString(xLRow.Cell(1).Value)

                    If Not macIdCell.IsNullOrWhiteSpace() Then
                        SigmaDataHandler.InsertMacIdForProdcut(productId, macIdCell)
                    End If
                Next
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            TextBoxFilePath.Clear()
            Cursor = Cursors.Default
            DataGridViewFreshMacIds.DataSource = SigmaDataHandler.GetMacIdsForProductId(productId)
            MsgBox("MAC ID(s) Uploaded")
        End Try

    End Sub
End Class