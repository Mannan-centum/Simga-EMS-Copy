Imports ClosedXML.Excel
Imports System.Data
Public Class InitoStripLotvalidation

    Dim mysig As New SigmaDataHandler


    Private Sub selectExcelfile()
        Dim openfiledialog As New OpenFileDialog()

        openfiledialog.Filter = "Excel Files|*.xlsx;*.xls|All Files|*.*"
        openfiledialog.Title = "Select an Excel File"

        If openfiledialog.ShowDialog() = DialogResult.OK Then
            Dim selectedfilepath As String = openfiledialog.FileName
            txtfilepath.Text = selectedfilepath
        End If

    End Sub

    Private Function ReadExcelToDataTable(filePath As String) As DataTable
        Dim dt As New DataTable()

        dt.Columns.Add("Strip UPC", GetType(String))
        dt.Columns.Add("DC UPC", GetType(String))
        dt.Columns.Add("SPFS UPC", GetType(String))

        Using workbook As New XLWorkbook(filePath)
            Dim worksheet = workbook.Worksheet(1)

            Dim stripUPCColumn = worksheet.Row(1).Cells().FirstOrDefault(Function(cell) cell.Value.ToString().ToUpper() = "STRIP UPC")?.Address.ColumnNumber
            Dim dcUPCColumn = worksheet.Row(1).Cells().FirstOrDefault(Function(cell) cell.Value.ToString().ToUpper() = "DC UPC")?.Address.ColumnNumber
            Dim spfsUPCColumn = worksheet.Row(1).Cells().FirstOrDefault(Function(cell) cell.Value.ToString().ToUpper() = "SPFS UPC")?.Address.ColumnNumber

            If stripUPCColumn Is Nothing Or dcUPCColumn Is Nothing Or spfsUPCColumn Is Nothing Then
                MessageBox.Show("One or more required columns are not available. Please check the column headers.")
                Return Nothing
            End If

            For Each row In worksheet.RowsUsed().Skip(1)
                Dim stripUPC = row.Cell(stripUPCColumn.Value).GetValue(Of String)()
                Dim dcUPC = row.Cell(dcUPCColumn.Value).GetValue(Of String)()
                Dim spfsUPC = row.Cell(spfsUPCColumn.Value).GetValue(Of String)()
                dt.Rows.Add(stripUPC, dcUPC, spfsUPC)
            Next
        End Using

        Return dt
    End Function

    Private Sub InitoStripLotvalidation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPPC.Initostripdata' table. You can move, or remove it, as needed.
        Me.InitostripdataTableAdapter.Fill(Me.DataSetPPC.Initostripdata)

    End Sub

    Private Sub btnselect_Click_1(sender As Object, e As EventArgs) Handles btnselect.Click
        selectExcelfile()
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        If txtfilepath.Text = "" Then
            MessageBox.Show("Select the File Path")
            Exit Sub
        End If

        Dim dataTable = ReadExcelToDataTable(txtfilepath.Text)
        If dataTable Is Nothing Then
            Exit Sub
        End If

        mysig.Insertintostripdata(dataTable)
        Me.InitostripdataTableAdapter.Fill(Me.DataSetPPC.Initostripdata)
    End Sub
End Class