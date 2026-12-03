Imports ClosedXML.Excel

Public Class FormRevertSerialNumbers

    Dim SigmaDataHandler As New SigmaDataHandler
    Private Sub ButtonBrowse_Click(sender As Object, e As EventArgs) Handles ButtonBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            TextBoxFilePath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub ButtonRevert_Click(sender As Object, e As EventArgs) Handles ButtonRevert.Click
        If TextBoxFilePath.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If

        Dim serialNumber = String.Empty
        Try
            Cursor = Cursors.WaitCursor
            SigmaDataHandler.OpenConnection()

            Using xLRows = New XLWorkbook(TextBoxFilePath.Text).Worksheet(1).Rows()
                For Each xLRow In xLRows

                    serialNumber = Convert.ToString(xLRow.Cell(1).Value)

                    If Not serialNumber.IsNullOrWhiteSpace() Then
                        SigmaDataHandler.clearLastOp(serialNumber)
                    End If
                Next
            End Using

        Catch ex As Exception
            MsgBox($"SL No{serialNumber}{vbLf}{ex.Message}")
        Finally
            SigmaDataHandler.CloseConnection()
            TextBoxFilePath.Clear()
            Cursor = Cursors.Default
            MsgBox("Done")
        End Try
    End Sub
End Class