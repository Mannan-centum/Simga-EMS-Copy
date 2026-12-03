Imports ClosedXML.Excel
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports OfficeOpenXml
Public Class FormNewPlannedSchedules

    Dim mysig As New SigmaDataHandler
    Private Sub ButtonBrowse_Click(sender As Object, e As EventArgs) Handles ButtonBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            TextBoxFilePath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub btnupload_Click(sender As Object, e As EventArgs) Handles btnupload.Click
        If TextBoxFilePath.Text Is Nothing Then
            MessageBox.Show("Select the Excel File to upload")
            Exit Sub
        ElseIf Len(txtyear.Text.ToString()) <> 4 Then
            MessageBox.Show("Enter Valid Year")
            txtyear.Clear()
            Exit Sub
        End If
        DataGridView1.DataSource = ReadExcelFile(TextBoxFilePath.Text)


        If mysig.ISPMSchedulesexistsforyear(txtyear.Text) >= 1 Then
            MessageBox.Show("Planned Date has already updated for current year")
            Exit Sub
        End If

        mysig.UpdatePMSchedules(ReadExcelFile(TextBoxFilePath.Text), txtyear.Text)

        MessageBox.Show("Data Updated successfully")

    End Sub


    Private Function ReadExcelFile(filepath As String) As DataTable
        Dim dt As New DataTable()

        ' Define and add columns to the DataTable
        dt.Columns.Add(New DataColumn("MachineName", GetType(String)))
        dt.Columns.Add(New DataColumn("MonthName", GetType(String)))
        dt.Columns.Add(New DataColumn("PlannedDate", GetType(Date)))

        ' Initialize EPPlus package
        Using package As New ExcelPackage(New FileInfo(filepath))
            Dim worksheetName As String = "PM Machine Schedule"
            Dim worksheet As ExcelWorksheet = package.Workbook.Worksheets(worksheetName)

            ' Check if the specified worksheet exists
            If worksheet Is Nothing Then
                MessageBox.Show(worksheetName & " sheet is not available in the selected Excel file")
                Return dt
            End If

            ' Get the start and end columns of the worksheet
            Dim startColumn As Integer = worksheet.Dimension.Start.Column
            Dim endColumn As Integer = worksheet.Dimension.End.Column

            Dim MachineNameCol As Integer = -1
            Dim MonthNameCol As Integer = -1
            Dim PlannedDateCol As Integer = -1

            ' Find the column indices for MachineName, MonthName, and PlannedDate
            For col As Integer = startColumn To endColumn
                Dim headerValue As String = worksheet.Cells(1, col).Text
                If headerValue.Equals("MachineName", StringComparison.OrdinalIgnoreCase) Then
                    MachineNameCol = col
                ElseIf headerValue.Equals("MonthName", StringComparison.OrdinalIgnoreCase) Then
                    MonthNameCol = col
                ElseIf headerValue.Equals("PlannedDate", StringComparison.OrdinalIgnoreCase) Then
                    PlannedDateCol = col
                End If
            Next

            ' Check if all columns were found
            If MachineNameCol = -1 OrElse MonthNameCol = -1 OrElse PlannedDateCol = -1 Then
                MessageBox.Show("One or more required columns (MachineName, MonthName, PlannedDate) are missing in the sheet.")
                Return dt
            End If

            ' Read data starting from row 2 (assuming row 1 is header)
            For row As Integer = 2 To worksheet.Dimension.End.Row
                Dim machineName As String = worksheet.Cells(row, MachineNameCol).Text
                Dim monthName As String = worksheet.Cells(row, MonthNameCol).Text
                Dim plannedDateText As String = worksheet.Cells(row, PlannedDateCol).Text

                ' Parse the PlannedDate column to Date if it’s not empty
                Dim plannedDate As DateTime
                If DateTime.TryParse(plannedDateText, plannedDate) Then
                    dt.Rows.Add(machineName, monthName, plannedDate)
                Else
                    dt.Rows.Add(machineName, monthName, DBNull.Value)
                End If
            Next
        End Using
        Return dt
    End Function

End Class