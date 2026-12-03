Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports ClosedXML.Excel
Public Class FormEmsMonthPlanDetails


    Dim cen_misdbstring As New SqlConnection(SigmaEms.My.Settings.cenmisConnectionString)



    Private Sub FormEmsMonthPlanDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'SigmaEmsDataSet1.EMSPackPlan' table. You can move, or remove it, as needed.
        Me.EMSPackPlanTableAdapter.Fill(Me.SigmaEmsDataSet1.EMSPackPlan)

        Dim result As List(Of String) = Getmonths(10)

        'For Each month As String In result
        '    mnthyear.Items.Add(month)
        'Next

    End Sub


    Public Function Getmonths(num As Integer) As List(Of String)

        Dim list As New List(Of String)()

        Dim nextmonth As DateTime
        For i As Integer = 0 To num
            nextmonth = DateTime.Now.AddMonths(i)
            list.Add(nextmonth.ToString("MMMM yyyy"))
        Next
        Return list
    End Function

    Private Sub BtnBrows_Click(sender As Object, e As EventArgs) Handles BtnBrows.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            txtbulkpath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        If txtbulkpath.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If

        'If mnthyear.Text.IsNullOrWhiteSpace() Then
        '    MsgBox("Select Month and Year")
        '    Return
        'End If

        Dim dt As DataTable = readExceldata(txtbulkpath.Text)

        Me.EMSPackPlanTableAdapter.DeleteQuery()

        'If QtyTypeToUpload.SelectedIndex = -1 Then

        For Each row As DataRow In dt.Rows

            Me.EMSPackPlanTableAdapter.InsertQuery(row("PartNumber"), row("Description"), CDbl(row("PlanQty")), CDbl(row("UnitPrice")), "")

            'If Me.EMSPackPlanTableAdapter.ScalarQuery(row("PartNumber"), mnthyear.Text) > 0 Then
            '    Me.EMSPackPlanTableAdapter.UpdateQuery(CDbl(row("PlanQty")), CDbl(row("UnitPrice")), row("PartNumber"), mnthyear.Text)
            'Else
            '    Me.EMSPackPlanTableAdapter.InsertQuery(row("PartNumber"), row("Description"), CDbl(row("PlanQty")), CDbl(row("UnitPrice")), mnthyear.Text)
            'End If

        Next

        'ElseIf QtyTypeToUpload.Text = "QTY TO COMMUNICATE" Then

        'For Each row As DataRow In dt.Rows
        '        Dim qty As Double = 0 ' Default value

        '        If Not IsDBNull(row(1)) AndAlso Not String.IsNullOrWhiteSpace(row(1).ToString()) Then
        '            qty = CDbl(row(1)) ' Convert only if it's a valid number
        '        End If

        '        Me.EMSPackPlanTableAdapter.UpdateQtytoCommunicate(qty, row(0), mnthyear.Text)
        '    Next

        'ElseIf QtyTypeToUpload.Text = "Final Order Qty to the Supplier" Then
        '    For Each row As DataRow In dt.Rows
        '        Dim qty As Double = 0 ' Default value

        '        If Not IsDBNull(row(1)) AndAlso Not String.IsNullOrWhiteSpace(row(1).ToString()) Then
        '            qty = CDbl(row(1)) ' Convert only if it's a valid number
        '        End If

        '        Me.EMSPackPlanTableAdapter.UpdateQtyOrdered(qty, row(0), mnthyear.Text)
        '    Next
        'End If

        Me.EMSPackPlanTableAdapter.Fill(Me.SigmaEmsDataSet1.EMSPackPlan)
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


    Private Sub ProductsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ProductsBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.EMSPackPlanBindingSource.EndEdit()
        Me.EMSPackPlanTableAdapter.Update(Me.SigmaEmsDataSet1.EMSPackPlan)
    End Sub
End Class