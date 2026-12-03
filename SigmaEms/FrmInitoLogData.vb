Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports ClosedXML.Excel

Public Class FrmInitoLogData


    Dim mySig As New SigmaDataHandler

    Private Sub FrmInitoLogData_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        If txtbulkpath.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If

        Dim dt As DataTable = readExceldata(txtbulkpath.Text)

        Dim serialnumber As String = ""

        For Each row As DataRow In dt.Rows

            serialnumber = mySig.getinitoparentserialnumber(row("DEVICE ID"))

            AdvancedDataGridView1.Rows.Add(row("DATE"), row("TIME"), row("DUT NUMBER"), row("DEVICE ID"), serialnumber, row("FLASHING"), row("NORMAL MODE MAX CURRENT"), row("NORMAL MODE MIN CURRENT"), row("TEST MODE MAXIMUM CURRENT"), row("TEST MODE MINIMUM CURRENT"), row("LED WHITE TP8"), row("G TP(TP6)_PEAK"), row("G TP(TP6)_BASE"), row("R TP(TP7)"), row("R TP(TP7)_PEAK"), row("R TP(TP7)BASE"), row("RESULT"), row("TESTED BY"))
        Next

    End Sub


    Public Function readExceldata(filepath As String)
        Dim dt As New DataTable()

        Using workbook As New XLWorkbook(filepath)

            Dim worksheet = workbook.Worksheets.First()

            Dim firstRowused = worksheet.FirstRowUsed()

            Dim ColumnRow = firstRowused.RowUsed()
            Dim rows = worksheet.RowsUsed().ToList()

            For Each cell In ColumnRow.Cells()
                dt.Columns.Add(cell.Value.ToString())
            Next

            For i = 1 To rows.Count - 1
                Dim dataRow = rows(i)
                Dim newRow = dt.NewRow()
                For j = 0 To dt.Columns.Count - 1
                    newRow(j) = dataRow.Cell(j + 1).Value.ToString()
                Next
                dt.Rows.Add(newRow)
            Next

            'Dgvmonthplandetails.DataSource = dt

        End Using

        Return dt
    End Function

    Private Sub BtnBrows_Click(sender As Object, e As EventArgs) Handles BtnBrows.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            txtbulkpath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim wb As New XLWorkbook()
        Dim ws As IXLWorksheet = wb.Worksheets.Add("Sheet1")

        For colIndex As Integer = 0 To AdvancedDataGridView1.ColumnCount - 1
            ws.Cell(1, colIndex + 1).Value = AdvancedDataGridView1.Columns(colIndex).HeaderText
        Next

        For rowIndex As Integer = 0 To AdvancedDataGridView1.RowCount - 1
            For colIndex As Integer = 0 To AdvancedDataGridView1.ColumnCount - 1
                Dim cellValue As Object = AdvancedDataGridView1.Rows(rowIndex).Cells(colIndex).Value
                ws.Cell(rowIndex + 2, colIndex + 1).Value = If(cellValue IsNot Nothing, cellValue.ToString(), "")
            Next
        Next

        Dim savePath As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\Downloads\InitoSerialNumberInfo.xlsx"

        wb.SaveAs(savePath)

        MessageBox.Show("Data exported successfully to " & savePath)

        txtbulkpath.Text = ""

    End Sub
End Class