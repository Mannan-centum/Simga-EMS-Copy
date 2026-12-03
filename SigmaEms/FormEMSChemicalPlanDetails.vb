Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports ClosedXML.Excel

Public Class FormEMSChemicalPlanDetails
    Private Sub FormEMSChemicalPlanDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'SigmaEmsDataSet1.EMSChemicalPlan' table. You can move, or remove it, as needed.
        Me.EMSChemicalPlanTableAdapter.Fill(Me.SigmaEmsDataSet1.EMSChemicalPlan)

    End Sub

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

        Dim dt As DataTable = readExceldata(txtbulkpath.Text)

        ' Build the full set of rows (parents + their sub-assemblies) BEFORE deleting,
        ' so a read / sub-assembly lookup failure can't wipe the existing table.
        Dim rowsToInsert As New List(Of Object())()
        Try
            Using sqlConn As New SqlConnection(My.Settings.SigmaEmsConnectionString)
                sqlConn.Open()
                For Each row As DataRow In dt.Rows
                    Dim partNumber As String = row("PartNumber").ToString().Trim()
                    If partNumber = "" Then Continue For

                    Dim description As String = row("Description").ToString()
                    Dim planQty As Double = CDbl(row("PlanQty"))
                    Dim unitPrice As Double = CDbl(row("UnitPrice"))
                    Dim planMonth As Object = row("PlanMonth")

                    ' Parent (the part number from the Excel)
                    rowsToInsert.Add(New Object() {partNumber, description, planQty, unitPrice, planMonth})

                    ' Sub-assemblies under it - inherit the parent's PlanQty, UnitPrice and PlanMonth
                    For Each subAsm As Tuple(Of String, String) In GetSubAssemblies(partNumber, sqlConn)
                        rowsToInsert.Add(New Object() {subAsm.Item1, subAsm.Item2, planQty, unitPrice, planMonth})
                    Next
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error while reading sub-assemblies: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return  ' nothing deleted yet - table is untouched
        End Try

        If rowsToInsert.Count = 0 Then
            MessageBox.Show("No rows to upload.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Me.EMSChemicalPlanTableAdapter.DeleteQuery()
        Try
            For Each r As Object() In rowsToInsert
                Me.EMSChemicalPlanTableAdapter.InsertQuery(r(0), r(1), CDbl(r(2)), CDbl(r(3)), r(4))
            Next
            MessageBox.Show("Data Saved Successfully")
            Me.EMSChemicalPlanTableAdapter.Fill(Me.SigmaEmsDataSet1.EMSChemicalPlan)  ' refresh grid
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' Returns the sub-assembly product codes (and description, if the SP provides one)
    ' for a given FG part number, via the FG/sub-assembly matrix stored procedure.
    Private Function GetSubAssemblies(partNumber As String, sqlConn As SqlConnection) As List(Of Tuple(Of String, String))
        Dim subs As New List(Of Tuple(Of String, String))()

        Using cmd As New SqlCommand("Report_FG_Part_Number_And_Sub_assembly_part_Number_Matrix", sqlConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandTimeout = 60
            cmd.Parameters.AddWithValue("@ProductCode", partNumber)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                ' Locate a description column once (any column other than the code that contains "DESC").
                Dim descOrdinal As Integer = -1
                For i As Integer = 0 To reader.FieldCount - 1
                    Dim name As String = reader.GetName(i).ToUpper()
                    If name <> "SUBASSEMBLYPRODUCTCODE" AndAlso name.Contains("DESC") Then
                        descOrdinal = i
                        Exit For
                    End If
                Next

                While reader.Read()
                    Dim code As String = reader("SubAssemblyProductCode").ToString().Trim()
                    If code <> "" Then
                        Dim desc As String = ""
                        If descOrdinal >= 0 AndAlso Not reader.IsDBNull(descOrdinal) Then
                            desc = reader.GetValue(descOrdinal).ToString().Trim()
                        End If
                        subs.Add(Tuple.Create(code, desc))
                    End If
                End While
            End Using
        End Using

        Return subs
    End Function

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


End Class