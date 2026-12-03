
Imports System.Data
Imports System.Data.SqlClient
Imports ClosedXML.Excel

Public Class FormSigStencilMasterList


    Dim connectionString As String = My.Settings.SigmaEmsConnectionString
    Private datatable As System.Data.DataTable
    Dim mysig As New SigmaDataHandler

    Private Sub FormSigStencilMasterList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtchemistry.DropDownStyle = ComboBoxStyle.DropDownList
        txtside.DropDownStyle = ComboBoxStyle.DropDownList
        'ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        Me.Tbl_SigStencilMasterListTableAdapter.Fill(Me.SigmaEmsDataSet.Tbl_SigStencilMasterList)
        textboxclear()
        LoadSlotData()
        ComboBox1.SelectedIndex = -1
    End Sub


    Private Sub Availableslots()
        Dim query As String = "SELECT SCID, RackNo,  ProductCode, Side, Chemistry, StencilToolingCode, Thickness, RefNo, Manufacturer, MFGDate, Changes, UpdationDate, Remarks FROM dbo.Tbl_SigStencilMasterList  
                                where  ProductCode is null or len(ProductCode) <=1"

        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(query, connection)
                Dim adapter As New SqlDataAdapter(command)
                datatable = New System.Data.DataTable()
                adapter.Fill(datatable)
            End Using
        End Using
        DataGridView1.DataSource = Nothing 'detach while swapping to avoid stale column-binding errors
        TblSigStencilMasterListBindingSource.Filter = Nothing
        TblSigStencilMasterListBindingSource.DataMember = Nothing 'designer ties this to the typed dataset member; a raw DataTable has none
        TblSigStencilMasterListBindingSource.DataSource = datatable
        DataGridView1.DataSource = TblSigStencilMasterListBindingSource
        ComboBox1.SelectedIndex = -1
    End Sub


    Private Sub getdata()
        ' Initialize the datatable
        Dim datatable As New System.Data.DataTable()

        Dim Query As String = "SELECT SCID,RackNo, ProductCode, Side, Chemistry, StencilToolingCode, Thickness, RefNo, Manufacturer, MFGDate, Changes, UpdationDate, Remarks FROM dbo.Tbl_SigStencilMasterList"
        Using connection As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(Query, connection)
                Try
                    connection.Open()
                    adapter.Fill(datatable)
                Catch ex As Exception
                    MessageBox.Show("Error fetching data: " & ex.Message)
                End Try
            End Using
        End Using
        ComboBox1.SelectedIndex = -1
        DataGridView1.DataSource = Nothing 'detach while swapping to avoid stale column-binding errors
        TblSigStencilMasterListBindingSource.Filter = Nothing
        TblSigStencilMasterListBindingSource.DataMember = Nothing 'designer ties this to the typed dataset member; a raw DataTable has none
        TblSigStencilMasterListBindingSource.DataSource = datatable
        DataGridView1.DataSource = TblSigStencilMasterListBindingSource
    End Sub


    Private Sub ComboBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ComboBox1.KeyPress
        e.Handled = True
    End Sub
    Private Sub textboxclear()
        ComboBox1.Text = ""
        txtrackno.Text = ""

        txtproductcode.Text = ""
        txtside.Text = ""
        txtchemistry.Text = ""
        txtstencilcode.Text = ""
        txtthickness.Text = ""
        txtrefno.Text = ""
        'txtmanufacturer.Text = ""
        txtmfgdate.Text = ""
        txtchanges.Text = ""
        txtupdationdate.Text = ""
        txtremarks.Text = ""
    End Sub


    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.CurrentRow IsNot Nothing Then
            Try
                Dim current_row As Integer = DataGridView1.CurrentRow.Index
                Debug.Print(current_row.ToString)
                txtrackno.Text = GetCellValue(DataGridView1, 2, current_row)

                txtproductcode.Text = GetCellValue(DataGridView1, 3, current_row)
                txtside.Text = GetCellValue(DataGridView1, 4, current_row)
                txtchemistry.Text = GetCellValue(DataGridView1, 5, current_row)
                txtstencilcode.Text = GetCellValue(DataGridView1, 6, current_row)
                txtthickness.Text = GetCellValue(DataGridView1, 7, current_row)
                txtrefno.Text = GetCellValue(DataGridView1, 8, current_row)
                ComboBox1.Text = GetCellValue(DataGridView1, 9, current_row)
                txtmfgdate.Text = GetCellValue(DataGridView1, 10, current_row)
                txtchanges.Text = GetCellValue(DataGridView1, 11, current_row)
                txtupdationdate.Text = GetCellValue(DataGridView1, 12, current_row)
                txtremarks.Text = GetCellValue(DataGridView1, 13, current_row)
            Catch ex As Exception
                Debug.Print("Error: " & ex.Message)
            End Try
        End If
    End Sub

    Private Function GetCellValue(dgv As DataGridView, colIndex As Integer, rowIndex As Integer) As String
        If dgv.Rows(rowIndex).Cells(colIndex).Value IsNot Nothing Then
            Return dgv.Rows(rowIndex).Cells(colIndex).Value.ToString()
        Else
            Return String.Empty
        End If
    End Function

    Private Sub DeleteRecordFromDatabase(SCID As Integer)
        Using connection As New SqlConnection(connectionString)
            connection.Open()
            Dim query As String = "DELETE FROM Tbl_SigStencilMasterList WHERE  SCID =@SCID"
            Using command As New SqlCommand(query, connection)

                'command.Parameters.AddWithValue("@RackNo", RackNo)
                'command.Parameters.AddWithValue("@ProductCode", ProductCode)
                'command.Parameters.AddWithValue("@Side", Side) 
                command.Parameters.AddWithValue("@SCID", SCID)

                Dim rowsaffected As Integer = command.ExecuteNonQuery()

                If rowsaffected = 0 Then
                    MessageBox.Show("No rows are deleted.")
                Else
                    MessageBox.Show("Record Deleted Successfully")
                End If
            End Using
        End Using
    End Sub

    'Private Sub Filterdata(filter As String)
    '    TblSigStencilMasterListBindingSource.Filter = filter
    'End Sub

    Private Function checkDuplicates(RackNo As String, ProductCode As String, Side As String, Optional excludeScid As Integer = -1) As Integer
        Dim connectionstring As String = My.Settings.SigmaEmsConnectionString
        Dim query As String = "
                           select 
                            case
	                            when COUNT(RackNo) >=1 then 1 else 0
                            end as Tbl_SigStencilMasterList
                            from (select * from Tbl_SigStencilMasterList where RackNo = @RackNo and ProductCode = @ProductCode and Side=@Side and SCID <> @ExcludeScid) As A"
        Dim SerialNumberCount As Integer = 0
        Using connection As New SqlConnection(connectionstring)
            Using Command As New SqlCommand(query, connection)
                Command.Parameters.AddWithValue("@RackNo", RackNo)
                Command.Parameters.AddWithValue("@ProductCode", ProductCode)
                Command.Parameters.AddWithValue("@Side", Side)
                Command.Parameters.AddWithValue("@ExcludeScid", excludeScid)
                Try
                    connection.Open()
                    Dim reader As SqlDataReader = Command.ExecuteReader()
                    If reader.HasRows Then
                        reader.Read()
                        SerialNumberCount = reader.GetInt32(0)
                    End If
                Catch ex As Exception
                    MessageBox.Show("An Error in checking row count :" & ex.Message)
                End Try
            End Using
        End Using
        Return SerialNumberCount
    End Function
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'LoadData("")
        txtfilter.Clear()
        textboxclear()
        LoadSlotData()
    End Sub

    Private Sub txtnewstencil_Click(sender As Object, e As EventArgs)
        'LoadData("")
        textboxclear()
    End Sub

    Private Sub exprtexcel_Click(sender As Object, e As EventArgs) Handles exprtexcel.Click
        ExportDataGridViewToExcel(DataGridView1)
    End Sub


    Private Sub ExportDataGridViewToExcel(dgv As DataGridView)
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "Excel Files|*.xlsx"
        saveFileDialog.Title = "Save as Excel File"
        saveFileDialog.FileName = "StencilMasterList.xlsx"

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            MessageBox.Show("Export cancelled.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using workbook As New XLWorkbook()
                Dim worksheet = workbook.Worksheets.Add("StencilMasterList")

                ' Export column headers
                For col As Integer = 0 To dgv.Columns.Count - 1
                    worksheet.Cell(1, col + 1).Value = dgv.Columns(col).HeaderText
                Next

                ' Export rows (skip the empty new-row placeholder)
                Dim excelRow As Integer = 2
                For Each row As DataGridViewRow In dgv.Rows
                    If row.IsNewRow Then Continue For
                    For col As Integer = 0 To dgv.Columns.Count - 1
                        If row.Cells(col).Value IsNot Nothing Then
                            worksheet.Cell(excelRow, col + 1).Value = row.Cells(col).Value.ToString()
                        End If
                    Next
                    excelRow += 1
                Next

                workbook.SaveAs(saveFileDialog.FileName)
            End Using
            MessageBox.Show("Data Exported Successfully to " & saveFileDialog.FileName, "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Export failed: " & ex.Message, "Export", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If currentUserDbRoles.Contains("Sig_StencilEngineer") Then
            If checkDuplicates(txtrackno.Text, txtproductcode.Text, txtside.Text) >= 1 Then
                MessageBox.Show("This Rackno " & txtrackno.Text & " already exists for this ProductCode " & txtproductcode.Text)
                textboxclear()
                Return
            End If
            SaveData()
            textboxclear()
        Else
            MsgBox("Access Denied.")
        End If

    End Sub

    Private Sub LoadSlotData(Optional rackNo As String = "", Optional productCode As String = "")
        Dim query As String = " Declare @AllocatedSlots as Int = (select COUNT(DISTINCT RackNo) FROM Tbl_SigStencilMasterList WHERE LEN(ProductCode) >= 1)

                                SELECT COUNT(distinct RackNo) AS TotalSlotsAvailable,
							
                                (SELECT COUNT(distinct RackNo)) - (COUNT(DISTINCT CASE WHEN ProductCode IS NULL OR LEN(ProductCode) <= 1 THEN RackNo ELSE NULL END)) as  AllocatedSlots,
                                COUNT(DISTINCT CASE WHEN ProductCode IS NULL OR LEN(ProductCode) <= 1 THEN RackNo ELSE NULL END) AS AvailableSlots
                                FROM Tbl_SigStencilMasterList"

        Dim whereClauses As New List(Of String)

        If Not String.IsNullOrEmpty(rackNo) Then
            whereClauses.Add("RackNo = @RackNo")
        End If

        If Not String.IsNullOrEmpty(productCode) Then
            whereClauses.Add("ProductCode = @ProductCode")
        End If

        If whereClauses.Count > 0 Then
            query &= " WHERE " & String.Join(" OR ", whereClauses)
        End If

        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(query, connection)
                If Not String.IsNullOrEmpty(rackNo) Then
                    command.Parameters.AddWithValue("@RackNo", rackNo)
                End If

                If Not String.IsNullOrEmpty(productCode) Then
                    command.Parameters.AddWithValue("@ProductCode", productCode)
                End If

                Try
                    connection.Open()
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            TextBoxTotalSlotsAvailable.Text = reader("TotalSlotsAvailable").ToString()
                            TextBoxAllocatedSlots.Text = reader("AllocatedSlots").ToString()
                            TextBoxAvailableSlots.Text = reader("AvailableSlots").ToString()
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub SaveData()
        If txtrackno.Text = "" OrElse txtproductcode.Text = "" OrElse txtside.Text = "" Then
            MessageBox.Show("Enter the required fields")
            Return
        End If
        Dim RackNo As String = txtrackno.Text

        ' Whitespace (NBSP/tab/CR/LF/double spaces from Excel paste) cleaned on save - see SigmaDataHandler.CleanToolingCode
        Dim ProductCode As String = SigmaDataHandler.CleanToolingCode(txtproductcode.Text, False)
        Dim Side As String = SigmaDataHandler.CleanToolingCode(txtside.Text, False)
        Dim Chemistry As String = txtchemistry.Text
        Dim stencilToolingCode As String = SigmaDataHandler.CleanToolingCode(txtstencilcode.Text, False)
        Dim Thickness As String = txtthickness.Text
        Dim RefNo As String = txtrefno.Text
        Dim Manufacturer As String = ComboBox1.Text
        Dim MFGDate As DateTime
        If Not DateTime.TryParse(txtmfgdate.Text, MFGDate) Then
            MessageBox.Show("Enter a valid MFG Date (e.g. 12-Jun-2026)", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim Changes As String = txtchanges.Text
        'Dim UpdationDate As DateTime = txtupdatedate.Text
        Dim Remarks As String = txtremarks.Text

        Dim query As String = "insert into Tbl_SigStencilMasterList(RackNo,ProductCode,Side,Chemistry,StencilToolingCode,Thickness,RefNo,Manufacturer,MFGDate,Changes,UpdationDate,Remarks)values
		                              (@RackNo,@ProductCode,@Side,@Chemistry,@StencilToolingCode,@Thickness,@RefNo,@Manufacturer,@MFGDate,@Changes,@UpdationDate,@Remarks)"

        Using connection As New SqlConnection(connectionString)
            Using Command As New SqlCommand(query, connection)
                Command.Parameters.AddWithValue("@RackNo", RackNo)

                Command.Parameters.AddWithValue("@ProductCode", ProductCode)
                Command.Parameters.AddWithValue("@Side", Side)
                Command.Parameters.AddWithValue("@Chemistry", Chemistry)
                Command.Parameters.AddWithValue("@StencilToolingCode", stencilToolingCode)
                Command.Parameters.AddWithValue("@Thickness", Thickness)
                Command.Parameters.AddWithValue("@RefNo", RefNo)
                Command.Parameters.AddWithValue("@Manufacturer", Manufacturer)
                Command.Parameters.AddWithValue("@MFGDate", MFGDate)
                Command.Parameters.AddWithValue("@Changes", Changes)
                Command.Parameters.AddWithValue("@UpdationDate", Today)
                Command.Parameters.AddWithValue("@Remarks", Remarks)

                Try
                    connection.Open()
                    Command.ExecuteNonQuery()
                    MessageBox.Show("Data Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    getdata()
                    textboxclear()
                Catch ex As Exception
                    MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub UpdateData()
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Select a record in the list to update.")
            Return
        End If
        If txtrackno.Text = "" Then
            MessageBox.Show("Enter the required fields")
            Return
        End If
        Dim RackNo As String = txtrackno.Text

        ' Whitespace (NBSP/tab/CR/LF/double spaces from Excel paste) cleaned on save - see SigmaDataHandler.CleanToolingCode
        Dim ProductCode As String = SigmaDataHandler.CleanToolingCode(txtproductcode.Text, False)
        Dim Side As String = SigmaDataHandler.CleanToolingCode(txtside.Text, False)
        Dim Chemistry As String = txtchemistry.Text
        Dim stencilToolingCode As String = SigmaDataHandler.CleanToolingCode(txtstencilcode.Text, False)
        Dim Thickness As String = txtthickness.Text
        Dim RefNo As String = txtrefno.Text
        Dim Manufacturer As String = ComboBox1.Text
        Dim MFGDate As DateTime
        If Not DateTime.TryParse(txtmfgdate.Text, MFGDate) Then
            MessageBox.Show("Enter a valid MFG Date (e.g. 12-Jun-2026)", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim Changes As String = txtchanges.Text
        'Dim UpdationDate As DateTime = txtupdatedate.Text
        Dim Remarks As String = txtremarks.Text

        Dim currentScid As Integer = -1
        Integer.TryParse(GetCellValue(DataGridView1, 0, DataGridView1.CurrentRow.Index), currentScid)
        If checkDuplicates(RackNo, ProductCode, Side, currentScid) >= 1 Then
            MessageBox.Show("This Rackno " & RackNo & " already exists for this ProductCode " & ProductCode)
            Return
        End If

        Dim query As String = "Update Tbl_SigStencilMasterList set RackNo=@RackNo , ProductCode=@ProductCode , Side = @Side , Chemistry = @Chemistry , StencilToolingCode = @StencilToolingCode , Thickness = @Thickness , RefNo = @RefNo , 
                               Manufacturer = @Manufacturer , MFGDate = @MFGDate , Changes= @changes , UpdationDate = @UpdationDate , Remarks = @Remarks  where SCID = @SCID"

        Using connection As New SqlConnection(connectionString)
            Using Command As New SqlCommand(query, connection)
                Command.Parameters.AddWithValue("@RackNo", RackNo)
                Command.Parameters.AddWithValue("@SCID", GetCellValue(DataGridView1, 0, DataGridView1.CurrentRow.Index))
                Command.Parameters.AddWithValue("@ProductCode", ProductCode)
                Command.Parameters.AddWithValue("@Side", Side)
                Command.Parameters.AddWithValue("@Chemistry", Chemistry)
                Command.Parameters.AddWithValue("@StencilToolingCode", stencilToolingCode)
                Command.Parameters.AddWithValue("@Thickness", Thickness)
                Command.Parameters.AddWithValue("@RefNo", RefNo)
                Command.Parameters.AddWithValue("@Manufacturer", Manufacturer)
                Command.Parameters.AddWithValue("@MFGDate", MFGDate)
                Command.Parameters.AddWithValue("@Changes", Changes)
                Command.Parameters.AddWithValue("@UpdationDate", Today)
                Command.Parameters.AddWithValue("@Remarks", Remarks)

                Try
                    connection.Open()
                    Dim rowsAffected As Integer = Command.ExecuteNonQuery()
                    If rowsAffected = 0 Then
                        MessageBox.Show("No record was updated. Please reselect the row and try again.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    MessageBox.Show("Data Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    getdata()
                    textboxclear()

                Catch ex As Exception
                    MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click

        If currentUserDbRoles.Contains("Sig_StencilEngineer") Then
            UpdateData()
            ComboBox1.SelectedIndex = -1
        Else
            MsgBox("Access Denied")
        End If


    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBoxAvailableSlots.TextChanged

    End Sub
    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs)
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        If Char.IsDigit(e.KeyChar) Then
            Return
        End If

        If e.KeyChar = "."c AndAlso Not DirectCast(sender, TextBox).Text.Contains(".") Then
            Return
        End If

        e.Handled = True
    End Sub


    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click

        If currentUserDbRoles.Contains("Sig_DeleteStencil") Then

            If DataGridView1.CurrentRow Is Nothing Then
                MessageBox.Show("Select a record in the list to delete.")
                Return
            End If

            Dim scidvalue As Object = DataGridView1.CurrentRow.Cells("DataGridViewTextBoxColumn1").Value

            If Not String.IsNullOrEmpty(scidvalue) Then
                Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)


                If result = DialogResult.Yes Then
                    DeleteRecordFromDatabase(Convert.ToInt32(scidvalue))

                    getdata()
                    textboxclear()
                Else
                    MessageBox.Show("Deletion canceled")
                End If
            Else
                Return
            End If
        Else
            MsgBox("Access Denied.")
        End If


    End Sub


    Private Sub Availableslotscheck_CheckedChanged(sender As Object, e As EventArgs) Handles Availableslotscheck.CheckedChanged
        If Availableslotscheck.Checked Then
            Availableslots()
            'textboxclear()
        Else
            getdata()
            textboxclear()
        End If
    End Sub



    Private Sub applyfilter()
        Try
            Dim dgv As DataGridView = Me.DataGridView1
            Dim col As DataGridViewColumn = dgv.CurrentCell?.OwningColumn
            If col Is Nothing Then Return 'empty grid / no cell selected - nothing to filter

            Dim safeText As String = txtfilter.Text.Replace("'", "''")
            Dim Filteroption As String

            If col.DataPropertyName = "MFGDate" Then
                Filteroption = col.DataPropertyName & " = '" & safeText & "'"
            Else
                Filteroption = col.DataPropertyName & " Like '%" & safeText & "%'"
            End If

            Me.TblSigStencilMasterListBindingSource.Filter = Filteroption
            Me.Refresh()
            If dgv.RowCount > 0 Then
                dgv.CurrentCell = dgv(col.Index, 0)
            Else
                Me.TblSigStencilMasterListBindingSource.Filter = Nothing
                Me.Refresh()
            End If
        Catch ex As Exception
            'ignore transient filter errors while typing
        End Try
    End Sub

    Private Sub TextBoxFilter_TextChanged(sender As Object, e As EventArgs) Handles txtfilter.TextChanged
        applyfilter()
    End Sub

    Private Sub btnPendinglist_Click(sender As Object, e As EventArgs) Handles btnPendinglist.Click
        Try
            'mysig.addupdatedsqueegees()
            'getpendingforupdatesqueegees()

            Dim dt As Data.DataTable = mysig.getstencilupdates()

            DataGridView1.DataSource = dt
            textboxclear()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class