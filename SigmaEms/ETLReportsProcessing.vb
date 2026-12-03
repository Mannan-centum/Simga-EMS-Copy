Imports System.Text
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.parser
Imports System.Text.RegularExpressions
Imports System.IO
Public Class ETLReportsProcessing
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Using folderDialog As New FolderBrowserDialog()
            folderDialog.Description = "Select Folder Containing PDFs"
            If folderDialog.ShowDialog() = DialogResult.OK Then
                Dim folderPath As String = folderDialog.SelectedPath
                txtpath.Text = folderPath
                RenamePDFsInFolder(folderPath)
                MessageBox.Show("Done renaming PDFs in the folder!")
            End If
        End Using
    End Sub

    Private Sub RenamePDFsInFolder(folderPath As String)
        For Each pdfPath As String In Directory.GetFiles(folderPath, "*.pdf")
            Dim text As New StringBuilder()
            Using reader As New PdfReader(pdfPath)
                For page As Integer = 1 To reader.NumberOfPages
                    text.Append(PdfTextExtractor.GetTextFromPage(reader, page))
                    Exit For ' Remove this line if values may be elsewhere
                Next
            End Using
            Dim pageText As String = text.ToString()

            ' Adjust regex as needed for your exact PDF format
            Dim equipMatch = Regex.Match(pageText, "Equipment Type:\s*([^\r\n ]+)")
            Dim serialMatch = Regex.Match(pageText, "Serial Number:\s*([^\r\n ]+)")
            If equipMatch.Success AndAlso serialMatch.Success Then
                Dim equipmentType = equipMatch.Groups(1).Value
                Dim serialNumber = serialMatch.Groups(1).Value
                Dim newFileName As String = ""

                If pdfPath.Contains("ETLPacking List Report") Then
                    newFileName = $"{equipmentType}_Packing-List_{serialNumber}.pdf"
                ElseIf pdfPath.Contains("ETL Packing List Set of Mat Report") Then
                    newFileName = $"{equipmentType.Replace("SET OF MAT", "").Trim()}-SET-OF-MAT_Packing-List_{serialNumber}.pdf"
                ElseIf pdfPath.Contains("ETLTestReports") Then
                    newFileName = $"{equipmentType}_Test-Certificate_{serialNumber}.pdf"
                End If

                Dim newFilePath = System.IO.Path.Combine(folderPath, newFileName)
                'Prevent overwrite
                If Not File.Exists(newFilePath) Then
                        File.Move(pdfPath, newFilePath)
                    End If
                End If
        Next
    End Sub

End Class