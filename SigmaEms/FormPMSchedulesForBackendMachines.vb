Imports System.Data
Imports System.Data.OleDb
Imports System.Windows.Forms
Imports ExcelDataReader
Imports System.IO
Imports OfficeOpenXml
Imports System.Data.SqlClient
Imports Excel = Microsoft.Office.Interop.Excel
Public Class PM_Schedules_For_Backend_Machines
    Private Connectionstring As String = My.Settings.SigmaEmsConnectionString

    Dim mySig As New SigmaDataHandler
    Private Sub PM_Schedules_For_Backend_Machines_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Getdata(DateTime.Now.Year)
    End Sub
    Private isLoading As Boolean = False

    Private Sub Getdata(year As Integer)
        isLoading = True
        Dim query As String = ""
        If year > 0 Then

            query = "
                        SELECT        ScheduledYear, Plan1.MachineName, January_Planned, January_Actual, February_Planned, February_Actual, March_Planned, March_Actual, April_Planned, April_Actual, May_Planned, May_Actual, June_Planned, June_Actual, 
                         July_Planned, July_Actual, August_Planned, August_Actual, September_Planned, September_Actual, October_Planned, October_Actual, November_Planned, November_Actual, December_Planned, December_Actual
                        FROM            (SELECT        MachineName, ScheduledYear, CONVERT(Date, [January]) AS [January_Planned], [February] AS [February_Planned], [March] AS [March_Planned], [April] AS [April_Planned], [May] AS [May_Planned], 
                                                    [June] AS [June_Planned], [July] AS [July_Planned], [August] AS [August_Planned], [September] AS [September_Planned], [October] AS [October_Planned], [November] AS [November_Planned], 
                                                    [December] AS [December_Planned]
                          FROM            (SELECT        MachineName, ScheduledYear, CONVERT(Date, PlannedDate) AS PlannedDate, DateName(MONTH, PlannedDate) AS MonthName
                                                    FROM            PMMachineSchedule  where ScheduledYear = @year) AS SourceTable PIVOT (MAX(PlannedDate) FOR MonthName IN ([January], [February], [March], [April], [May], [June], [July], [August], [September], [October], [November], [December])) 
                                                    AS PivotTable) AS Plan1 INNER JOIN
                             (SELECT        MachineName, [January] AS [January_Actual], [February] AS [February_Actual], [March] AS [March_Actual], [April] AS [April_Actual], [May] AS [May_Actual], [June] AS [June_Actual], [July] AS [July_Actual], 
                                                         [August] AS [August_Actual], [September] AS [September_Actual], [October] AS [October_Actual], [November] AS [November_Actual], [December] AS [December_Actual]
                               FROM            (SELECT      MachineName, CONVERT(Date, ActualPMDate) AS ActualPMDate,MonthName
                                                         FROM            PMMachineSchedule where ScheduledYear = @year) AS SourceTable PIVOT (MAX(ActualPMDate) FOR MonthName IN ([January], [February], [March], [April], [May], [June], [July], [August], [September], [October], [November], 
                                                         [December])) AS PivotTable) AS Actual ON Plan1.MachineName = Actual.MachineName
                    "
        Else
            query = "select * from View_PMMachineScheduleTracker"
        End If
        Using connection As New SqlConnection(Connectionstring)
            Try
                connection.Open()
                Using command As New SqlCommand(query, connection)
                    command.Parameters.AddWithValue("@year", year)

                    Using reader As SqlDataReader = command.ExecuteReader()
                        PMSchedulesDatagridview.Rows.Clear()
                        If reader.HasRows Then
                            While reader.Read()

                                Dim rowIndex As Integer = PMSchedulesDatagridview.Rows.Add()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("ScheduledYear").Value = reader("ScheduledYear").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MachineName").Value = reader("MachineName").ToString()

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JanPlan").Value = reader("January_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JanPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JanActual").Value = reader("January_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JanActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("FebPlan").Value = reader("February_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("FebPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("FebActual").Value = reader("February_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("FebActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MarPlan").Value = reader("March_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MarPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MarActual").Value = reader("March_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MarActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AprPlan").Value = reader("April_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AprPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AprActual").Value = reader("April_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AprActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MayPlan").Value = reader("May_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MayPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MayActual").Value = reader("May_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("MayActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JunPlan").Value = reader("June_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JunPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JunActual").Value = reader("June_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JunActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JulyPlan").Value = reader("July_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JulyPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JulyActual").Value = reader("July_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("JulyActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AugPlan").Value = reader("August_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AugPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AugActual").Value = reader("August_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("AugActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("SepPlan").Value = reader("September_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("SepPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("SepActual").Value = reader("September_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("SepActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("OctPlan").Value = reader("October_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("OctPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("OctActual").Value = reader("October_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("OctActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("NovPlan").Value = reader("November_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("NovPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("NovActual").Value = reader("November_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("NovActual").Style.BackColor = Color.LightGreen

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("DecPlan").Value = reader("December_Planned").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("DecPlan").Style.BackColor = Color.LightBlue

                                PMSchedulesDatagridview.Rows(rowIndex).Cells("DecActual").Value = reader("December_Actual").ToString()
                                PMSchedulesDatagridview.Rows(rowIndex).Cells("DecActual").Style.BackColor = Color.LightGreen

                                ' Add more columns as needed for other months...
                            End While
                        End If
                    End Using
                End Using
            Catch ex As Exception
                ' Handle any errors that occur during data loading
                MessageBox.Show("Error: " & ex.Message)
            Finally
                ' Ensure the connection is closed
                connection.Close()
            End Try
        End Using
        isLoading = False
    End Sub

    Private Sub PMSchedulesDatagridview_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles PMSchedulesDatagridview.CellValueChanged
        If isLoading Then
            Return
        End If
        If e.RowIndex >= 0 Then
            Dim column As DataGridViewColumn = PMSchedulesDatagridview.Columns(e.ColumnIndex)
            Dim cellValue As Object = PMSchedulesDatagridview.Rows(e.RowIndex).Cells(e.ColumnIndex).Value

            Dim newValue As String
            If cellValue Is Nothing OrElse String.IsNullOrWhiteSpace(cellValue.ToString()) Then
                newValue = Nothing
            Else
                newValue = cellValue.ToString()
            End If

            Dim MachineName As String = PMSchedulesDatagridview.Rows(e.RowIndex).Cells("MachineName").Value.ToString()
            Dim datapropertyName As String
            Dim MonthName As String
            If column.Name <> "MachineName" Then

                Dim index As Integer = column.HeaderText.IndexOf("-")
                datapropertyName = column.HeaderText.Substring(0, 3)

                MonthName = mySig.GetMonthName(datapropertyName, MachineName)
                Dim scheduledYear As Integer = PMSchedulesDatagridview.Rows(e.RowIndex).Cells("Scheduledyear").Value()
                mySig.UpdatePMMachineTracker(MachineName, MonthName, newValue, scheduledYear)
                Getdata(Year(DateTime.Now))
            End If
        End If
    End Sub

    Private Sub Export_Excel_Click(sender As Object, e As EventArgs) Handles Export_Excel.Click
        Dim excelapp As New Excel.Application()
        Dim workbook As Excel.Workbook = excelapp.Workbooks.Add()
        Dim worksheet As Excel.Worksheet = DirectCast(workbook.Worksheets(1), Excel.Worksheet)

        ' Check if there are rows in the DataGridView
        If PMSchedulesDatagridview.Rows.Count = 0 Then
            MessageBox.Show("No data to export!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Export headers to Excel
        Try
            For j As Integer = 0 To PMSchedulesDatagridview.Columns.Count - 1
                worksheet.Cells(1, j + 1) = PMSchedulesDatagridview.Columns(j).HeaderText
            Next

            ' Export data to Excel
            For I As Integer = 0 To PMSchedulesDatagridview.Rows.Count - 1
                For j As Integer = 0 To PMSchedulesDatagridview.Columns.Count - 1
                    ' Ensure that the cell value is not Nothing before converting to string
                    Dim cellValue = PMSchedulesDatagridview.Rows(I).Cells(j).Value

                    If cellValue IsNot Nothing Then
                        worksheet.Cells(I + 2, j + 1) = cellValue.ToString() ' Start from row 2 for data
                    Else
                        worksheet.Cells(I + 2, j + 1) = String.Empty ' or set a default value like "N/A"
                    End If
                Next
            Next

            ' Save the Excel file
            Dim saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "Excel Files|*.xlsx|All Files|*.*"
            saveFileDialog.FileName = "PM Schedule For Backend"
            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                workbook.SaveAs(saveFileDialog.FileName)
                workbook.Close()
                excelapp.Quit()
                ReleaseObject(worksheet)
                ReleaseObject(workbook)
                ReleaseObject(excelapp)
                MessageBox.Show("Data exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Ensure proper cleanup in case of errors
            If worksheet IsNot Nothing Then ReleaseObject(worksheet)
            If workbook IsNot Nothing Then ReleaseObject(workbook)
            'If excelapp IsNot Nothing Then excelapp.Quit()
        End Try
    End Sub

    Private Sub ReleaseObject(obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub

    Private Sub btnExportToExcel_Click(sender As Object, e As EventArgs) Handles btnExportToExcel.Click
        ' Fetch data from the database
        Dim dt As DataTable = mySig.GetPMMachineScheduleData()

        ' Get the path to the Downloads folder
        Dim downloadsPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")

        ' Specify the Excel file path in the Downloads folder
        Dim excelFilePath As String = Path.Combine(downloadsPath, "PMMachineScheduleForBackend.xlsx")

        ' Export to Excel using EPPlus
        Using package As New ExcelPackage()
            ' Create an Excel worksheet
            Dim worksheet As ExcelWorksheet = package.Workbook.Worksheets.Add("PM Machine Schedule")

            ' Load the DataTable into the worksheet, starting from cell A1
            worksheet.Cells("A1").LoadFromDataTable(dt, True)

            ' Save the Excel file
            Using stream As New FileStream(excelFilePath, FileMode.Create)
                package.SaveAs(stream)
            End Using
        End Using

        ' Optional: Show a message or open the file automatically
        MessageBox.Show("Data exported successfully to: " & excelFilePath)
    End Sub

    Private Sub Button1_Click_2(sender As Object, e As EventArgs) Handles btnExportToExcel.Click

    End Sub

    'Private Sub btnaddnew_Click(sender As Object, e As EventArgs)
    '    mySig.AddNewMachineForPMSchedule(txtmachinename.Text)
    '    txtmachinename.Clear()
    '    Getdata()
    'End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If currentUserDbRoles.Contains("Sig_ExtendMachinePlannedDate") Then
            FormPlannedMaintenance.Close()
            FormPlannedMaintenance.ShowDialog()
        Else
            MessageBox.Show("Access Denied")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnUploadData.Click
        FormNewPlannedSchedules.Show()
    End Sub

    Private Sub txtscheuledyear_KeyDown(sender As Object, e As KeyEventArgs) Handles txtscheuledyear.KeyDown

        If e.KeyCode = Keys.Enter Then
            If txtscheuledyear.Text = "" Then
                Getdata(DateTime.Now.Year)
            Else
                Getdata(txtscheuledyear.Text)
            End If
        End If

    End Sub
End Class