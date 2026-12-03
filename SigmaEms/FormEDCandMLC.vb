Imports System.IO
Imports DataTable = System.Data.DataTable
Imports OfficeOpenXml

Public Class FormEDCandMLC
    Private Sub Browse_Click(sender As Object, e As EventArgs) Handles Browse.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Title = "Select a File"
        openFileDialog.Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls|All Files (*.*)|*.*"
        openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            TextBox1.Text = Path.GetFileName(openFileDialog.FileName)
            TextBox1.Tag = openFileDialog.FileName
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
    End Sub

    Private Sub Load_Click(sender As Object, e As EventArgs) Handles Load.Click
        If TextBox1.Text = "" Then
            MessageBox.Show("Please select a file first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim filePath As String = ""
        If TextBox1.Tag IsNot Nothing AndAlso File.Exists(TextBox1.Tag.ToString()) Then
            filePath = TextBox1.Tag.ToString()
        Else
            MessageBox.Show("File path is missing. Please browse and select the file again.",
                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & filePath &
                       ";Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1';"

            Using conn As New OleDb.OleDbConnection(connString)
                conn.Open()
                Dim dtSchema As DataTable = conn.GetOleDbSchemaTable(OleDb.OleDbSchemaGuid.Tables, Nothing)
                Dim sheetName As String = dtSchema.Rows(0)("TABLE_NAME").ToString()
                Dim query As String = "SELECT [PartNumber], [Description], [PlanQty] FROM [" & sheetName & "]"

                Using adapter As New OleDb.OleDbDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    DataGridView1.AutoGenerateColumns = False
                    DataGridView1.Columns("PartNumber").DataPropertyName = "PartNumber"
                    DataGridView1.Columns("Description").DataPropertyName = "Description"
                    DataGridView1.Columns("PlanQty").DataPropertyName = "PlanQty"
                    DataGridView1.DataSource = dt

                    DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                    DataGridView1.Columns("PartNumber").Width = 250
                    DataGridView1.Columns("Description").Width = 250
                    DataGridView1.Columns("PlanQty").Width = 250

                    MessageBox.Show(dt.Rows.Count & " records loaded successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Replace the persisted masterlist with this newly loaded sheet
                    ReplaceEDCandMLCMasterlist(dt)

                    ' Collect PartNumbers (and their Plan Qty) from Excel
                    Dim excelPartNumbers As New List(Of String)()
                    Dim planQtyMap As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
                    For Each row As DataRow In dt.Rows
                        Dim pn As String = row("PartNumber").ToString().Trim()
                        If Not String.IsNullOrEmpty(pn) Then
                            excelPartNumbers.Add(pn)
                            Dim planQty As Decimal = 0
                            Decimal.TryParse(row("PlanQty").ToString(), planQty)
                            planQtyMap(pn) = planQty
                        End If
                    Next

                    ' For each PartNumber fetch sub-assembly product codes from SigmaEms SP
                    Dim subToParent As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
                    Dim subAssemblyCodes As List(Of String) = FetchSubAssemblyProductCodes(excelPartNumbers, subToParent)

                    ' Union: Excel PartNumbers first, then any sub-assembly codes not already present
                    Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    Dim allCodes As New List(Of String)()
                    For Each pn As String In excelPartNumbers
                        If seen.Add(pn) Then allCodes.Add(pn)
                    Next
                    For Each code As String In subAssemblyCodes
                        If seen.Add(code) Then allCodes.Add(code)
                    Next

                    ' Plan Qty per code: Excel FG codes use their own Plan Qty;
                    ' sub-assembly codes inherit the Plan Qty of the FG they were derived from
                    Dim codePlanQtyMap As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
                    For Each kvp As KeyValuePair(Of String, Decimal) In planQtyMap
                        codePlanQtyMap(kvp.Key) = kvp.Value
                    Next
                    For Each code As String In subAssemblyCodes
                        If Not codePlanQtyMap.ContainsKey(code) Then
                            Dim parentPn As String = Nothing
                            Dim parentPlanQty As Decimal = 0
                            If subToParent.TryGetValue(code, parentPn) Then planQtyMap.TryGetValue(parentPn, parentPlanQty)
                            codePlanQtyMap(code) = parentPlanQty
                        End If
                    Next

                    ' Fetch stock details for every product code and show merged results
                    Dim mergedStock As New DataTable()
                    Dim notFound As New List(Of String)()
                    Dim bomQtyColName As String = Nothing

                    For Each code As String In allCodes
                        Dim stockDt As DataTable = FetchStockDetails(code)
                        If stockDt IsNot Nothing AndAlso stockDt.Rows.Count > 0 Then
                            If mergedStock.Columns.Count = 0 Then
                                mergedStock = stockDt.Clone()
                                bomQtyColName = FindColumnByKeywords(mergedStock, "BOM", "QTY")

                                mergedStock.Columns.Add("Plan Qty", GetType(Decimal))
                                mergedStock.Columns.Add("Required Qty", GetType(Decimal))

                                If bomQtyColName IsNot Nothing Then
                                    mergedStock.Columns("Plan Qty").SetOrdinal(mergedStock.Columns(bomQtyColName).Ordinal)
                                    mergedStock.Columns("Required Qty").SetOrdinal(mergedStock.Columns(bomQtyColName).Ordinal + 1)
                                End If
                            End If

                            Dim planQtyValue As Decimal = 0
                            codePlanQtyMap.TryGetValue(code, planQtyValue)

                            For Each stockRow As DataRow In stockDt.Rows
                                Dim newRow As DataRow = mergedStock.NewRow()
                                For Each col As DataColumn In stockDt.Columns
                                    newRow(col.ColumnName) = stockRow(col.ColumnName)
                                Next

                                Dim bomQtyValue As Decimal = 0
                                If bomQtyColName IsNot Nothing Then
                                    Decimal.TryParse(stockRow(bomQtyColName).ToString(), bomQtyValue)
                                End If

                                newRow("Plan Qty") = planQtyValue
                                newRow("Required Qty") = planQtyValue * bomQtyValue
                                mergedStock.Rows.Add(newRow)
                            Next
                        Else
                            notFound.Add(code)
                        End If
                    Next

                    DataGridView2.AutoGenerateColumns = True
                    DataGridView2.DataSource = If(mergedStock.Rows.Count > 0, mergedStock, Nothing)
                    DataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                    DataGridView2.ReadOnly = True
                    DataGridView2.AllowUserToAddRows = False

                    If notFound.Count > 0 Then
                        MessageBox.Show("No stock details found for " & notFound.Count & " code(s):" &
                            Environment.NewLine & String.Join(", ", notFound),
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If

                    ' Fetch baking part details (Multi-Level BOM with Preferred MPN) for every product code
                    Dim bakingStock As New DataTable()

                    For Each code As String In allCodes
                        Dim bakingDt As DataTable = FetchBakingPartDetails(code)
                        If bakingDt IsNot Nothing AndAlso bakingDt.Rows.Count > 0 Then
                            If bakingStock.Columns.Count = 0 Then
                                bakingStock = bakingDt.Clone()
                            End If
                            For Each bakingRow As DataRow In bakingDt.Rows
                                Dim newRow As DataRow = bakingStock.NewRow()
                                For i As Integer = 0 To bakingDt.Columns.Count - 1
                                    newRow(i) = bakingRow(i)
                                Next
                                bakingStock.Rows.Add(newRow)
                            Next
                        End If
                    Next

                    Dim msdOnly As DataTable = FilterMsdRows(bakingStock)
                    DataGridView3.AutoGenerateColumns = True
                    DataGridView3.DataSource = If(msdOnly.Rows.Count > 0, msdOnly, Nothing)
                    DataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                    DataGridView3.ReadOnly = True
                    DataGridView3.AllowUserToAddRows = False
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading file: " & ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Wipes [cen_mis].[dbo].[EDCandMLCPartMasterList] and reloads it with the current Excel sheet's
    ''' (PartNumber, Description, PlanQty) — the table always mirrors only the most recently loaded file.
    Private Sub ReplaceEDCandMLCMasterlist(dt As DataTable)
        Dim sqlConnStr As String = My.Settings.cenmisConnectionString

        Using sqlConn As New SqlClient.SqlConnection(sqlConnStr)
            sqlConn.Open()
            Using tran As SqlClient.SqlTransaction = sqlConn.BeginTransaction()
                Try
                    Using delCmd As New SqlClient.SqlCommand("DELETE FROM dbo.EDCandMLCPartMasterList", sqlConn, tran)
                        delCmd.ExecuteNonQuery()
                    End Using

                    Using insCmd As New SqlClient.SqlCommand(
                        "INSERT INTO dbo.EDCandMLCPartMasterList (PartNumber, Description, PlanQty, LoadedBy) " &
                        "VALUES (@PartNumber, @Description, @PlanQty, @LoadedBy)", sqlConn, tran)
                        insCmd.Parameters.Add("@PartNumber", SqlDbType.NVarChar, 100)
                        insCmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                        insCmd.Parameters.Add("@PlanQty", SqlDbType.Decimal)
                        insCmd.Parameters.Add("@LoadedBy", SqlDbType.NVarChar, 50)

                        For Each row As DataRow In dt.Rows
                            Dim pn As String = row("PartNumber").ToString().Trim()
                            If String.IsNullOrEmpty(pn) Then Continue For

                            Dim planQty As Decimal = 0
                            Decimal.TryParse(row("PlanQty").ToString(), planQty)

                            insCmd.Parameters("@PartNumber").Value = pn
                            insCmd.Parameters("@Description").Value = row("Description").ToString()
                            insCmd.Parameters("@PlanQty").Value = planQty
                            insCmd.Parameters("@LoadedBy").Value = If(String.IsNullOrEmpty(currentUserName), CObj(DBNull.Value), currentUserName)
                            insCmd.ExecuteNonQuery()
                        Next
                    End Using

                    tran.Commit()
                Catch
                    tran.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Function FetchSubAssemblyProductCodes(partNumbers As List(Of String), subToParent As Dictionary(Of String, String)) As List(Of String)
        Dim result As New List(Of String)()
        If partNumbers.Count = 0 Then Return result

        Dim sqlConnStr As String = My.Settings.SigmaEmsConnectionString

        Try
            Using sqlConn As New SqlClient.SqlConnection(sqlConnStr)
                sqlConn.Open()
                For Each pn As String In partNumbers
                    Using cmd As New SqlClient.SqlCommand("Report_FG_Part_Number_And_Sub_assembly_part_Number_Matrix", sqlConn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.CommandTimeout = 60
                        cmd.Parameters.AddWithValue("@ProductCode", pn)

                        Using reader As SqlClient.SqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                Dim code As String = reader("SubAssemblyProductCode").ToString().Trim()
                                If Not String.IsNullOrEmpty(code) Then
                                    result.Add(code)
                                    subToParent(code) = pn
                                End If
                            End While
                        End Using
                    End Using
                Next
            End Using
        Catch ex As SqlClient.SqlException
            MessageBox.Show("SQL Error fetching sub-assembly codes: " & ex.Message,
                "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return result
    End Function

    ''' Finds a column whose name contains every given keyword (case-insensitive), e.g. FindColumnByKeywords(dt, "BOM", "QTY").
    Private Function FindColumnByKeywords(source As DataTable, ParamArray keywords() As String) As String
        For Each col As DataColumn In source.Columns
            Dim upper As String = col.ColumnName.ToUpper()
            Dim allMatch As Boolean = True
            For Each kw As String In keywords
                If Not upper.Contains(kw.ToUpper()) Then
                    allMatch = False
                    Exit For
                End If
            Next
            If allMatch Then Return col.ColumnName
        Next
        Return Nothing
    End Function

    Private Function FetchStockDetails(productCode As String) As DataTable
        Dim sqlConnStr As String = My.Settings.cenmisConnectionString
        Try
            Using sqlConn As New SqlClient.SqlConnection(sqlConnStr)
                sqlConn.Open()
                Using cmd As New SqlClient.SqlCommand("GetFGComponentStockDetails", sqlConn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.CommandTimeout = 60
                    cmd.Parameters.AddWithValue("@FGItemNo", productCode)
                    Using adapter As New SqlClient.SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        Return dt
                    End Using
                End Using
            End Using
        Catch ex As SqlClient.SqlException
            MessageBox.Show("SQL Error for " & productCode & ": " & ex.Message,
                "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
        End If
    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick
    End Sub

    Private Function FilterMsdRows(source As DataTable) As DataTable
        Dim filtered As DataTable = source.Clone()
        If source.Rows.Count = 0 Then Return filtered

        ' Find the "FG and Sub Assy Item No" column (SP may name it slightly differently)
        Dim itemNoCol As String = Nothing
        For Each col As DataColumn In source.Columns
            Dim upper As String = col.ColumnName.ToUpper()
            If upper.Contains("SUB ASSY ITEM NO") OrElse upper.Contains("SUB_ASSY_ITEM_NO") OrElse
               upper.Contains("SUBASSYNO") Then
                itemNoCol = col.ColumnName
                Exit For
            End If
        Next

        If itemNoCol Is Nothing Then Return source  ' column not identified — return all rows unfiltered

        For Each row As DataRow In source.Rows
            If row(itemNoCol).ToString().ToUpper().Contains("_MSD") Then
                filtered.ImportRow(row)
            End If
        Next
        Return filtered
    End Function

    Private Function FetchBakingPartDetails(productCode As String) As DataTable
        Dim sqlConnStr As String = My.Settings.cenmisConnectionString
        Try
            Using sqlConn As New SqlClient.SqlConnection(sqlConnStr)
                sqlConn.Open()
                Using cmd As New SqlClient.SqlCommand("[CRP_Report_Multi_Level_BOM with Preferred MPN]", sqlConn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.CommandTimeout = 60
                    cmd.Parameters.AddWithValue("@MainItem", productCode)
                    Using adapter As New SqlClient.SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        Return dt
                    End Using
                End Using
            End Using
        Catch ex As SqlClient.SqlException
            MessageBox.Show("SQL Error (Baking) for " & productCode & ": " & ex.Message,
                "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Private Sub DataGridView3_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellContentClick
    End Sub

    Private Sub BtnExportExcel_Click(sender As Object, e As EventArgs) Handles BtnExportExcel.Click
        Dim activeGrid As DataGridView
        Dim sheetName As String

        If TabControl1.SelectedTab Is TabPage1 Then
            activeGrid = DataGridView2
            sheetName = "Warehouse Stock Details"
        Else
            activeGrid = DataGridView3
            sheetName = "Baking Part Details"
        End If

        If activeGrid.DataSource Is Nothing OrElse activeGrid.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
        saveDialog.FileName = sheetName.Replace(" ", "_") & "_" & Format(Now, "yyyyMMdd_HHmmss")
        saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        If saveDialog.ShowDialog() <> DialogResult.OK Then Exit Sub

        Try
            Using pkg As New ExcelPackage()
                Dim ws As ExcelWorksheet = pkg.Workbook.Worksheets.Add(sheetName)

                For col As Integer = 0 To activeGrid.Columns.Count - 1
                    ws.Cells(1, col + 1).Value = activeGrid.Columns(col).HeaderText
                    ws.Cells(1, col + 1).Style.Font.Bold = True
                Next

                For row As Integer = 0 To activeGrid.Rows.Count - 1
                    For col As Integer = 0 To activeGrid.Columns.Count - 1
                        Dim cellVal As Object = activeGrid.Rows(row).Cells(col).Value
                        ws.Cells(row + 2, col + 1).Value = If(cellVal IsNot Nothing, cellVal.ToString(), "")
                    Next
                Next

                ws.Cells(ws.Dimension.Address).AutoFitColumns()
                pkg.SaveAs(New FileInfo(saveDialog.FileName))
            End Using

            MessageBox.Show("Exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Export failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
