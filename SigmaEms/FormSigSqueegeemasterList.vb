Imports System.Data
Imports System.Data.SqlClient
Imports ClosedXML.Excel

Public Class FormSigSqueegeemasterList
    Dim connectionString As String = My.Settings.SigmaEmsConnectionString
    Private datatable As System.Data.DataTable
    Private currentSqgid As Long = -1 'primary key of the row selected in the grid
    Dim mysig As New SigmaDataHandler

    Private Sub FormSigSqueegeemasterList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'SigmaEmsDataSet1.Tbl_SqueegeeMasterList' table. You can move, or remove it, as needed.
        Me.Tbl_SqueegeeMasterListTableAdapter1.Fill(Me.SigmaEmsDataSet1.Tbl_SqueegeeMasterList)

        textboxclear()
        txtchemistry.DropDownStyle = ComboBoxStyle.DropDownList

        'LoadRackNo()
        AddHandler txtlength.KeyPress, AddressOf TextBox_KeyPress
        'AddHandler txtwidth.KeyPress, AddressOf TextBox_KeyPress
        'AddHandler txtpcblayer.KeyPress, AddressOf TextBox_KeyPress

    End Sub

    Private Sub textboxclear()
        'txtrackno.Text = ""
        txtrackno.Text = ""
        txtproject.Text = ""
        txtproductcode.Text = ""
        txtdescription.Text = ""
        txtchemistry.Text = ""
        txtsqueegee1.Text = ""
        txtlength.Text = ""
        'txtwidth.Text = ""
        txtthickness.Text = ""
        'txtpcblayer.Text = ""
        'txtsurfacefinish.Text = ""
        txtchanges.Text = ""
        txtupdationdate.Text = ""
        txtremarks.Text = ""
        txtsqueegee2.Text = ""
        txtsqueegee1.Text = ""
    End Sub


    Private Sub getdata()
        ' Initialize the datatable
        Dim datatable As New System.Data.DataTable()
        Dim Query As String = "SELECT  SQGID, RackNo,ProductCode, Description, Project, Length, PCBThickness, ProcessChemistry, Squeegee1, Squeegee2, Changes, UpdationDate, Remarks
                           FROM dbo.Tbl_SqueegeeMasterList"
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
        DataGridView1.DataSource = Nothing 'detach while swapping to avoid stale column-binding errors
        TblSqueegeeMasterListBindingSource.Filter = Nothing
        TblSqueegeeMasterListBindingSource.DataMember = Nothing 'designer ties this to the typed dataset member; a raw DataTable has none
        TblSqueegeeMasterListBindingSource.DataSource = datatable
        DataGridView1.DataSource = TblSqueegeeMasterListBindingSource
    End Sub

    'Private Sub LoadRackNo()
    '    Dim Query As String = "select RackNo  from  Tbl_SqueegeeMasterList"
    '    Using connection As New SqlConnection(connectionString)
    '        Dim command As New SqlCommand(Query, connection)
    '        connection.Open()
    '        Using reader As SqlDataReader = command.ExecuteReader()
    '            txtrackno.Text.Clear()
    '            While reader.Read()
    '                txtrackno.Text.Add(reader("RackNo").ToString())
    '            End While
    '        End Using
    '    End Using
    '    txtrackno.Text = -1
    'End Sub

    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim current_row As Integer = DataGridView1.CurrentRow.Index
            Try
                Dim drv As DataRowView = TryCast(DataGridView1.CurrentRow.DataBoundItem, DataRowView)
                If drv IsNot Nothing AndAlso drv.Row.Table.Columns.Contains("SQGID") Then
                    currentSqgid = CLng(drv.Row("SQGID"))
                Else
                    currentSqgid = -1
                End If
                txtrackno.Text = GetCellValue(DataGridView1, 0, current_row)
                txtproject.Text = GetCellValue(DataGridView1, 1, current_row)
                txtproductcode.Text = GetCellValue(DataGridView1, 2, current_row)
                txtdescription.Text = GetCellValue(DataGridView1, 3, current_row)
                txtlength.Text = GetCellValue(DataGridView1, 4, current_row)
                'txtwidth.Text = GetCellValue(DataGridView1, 5, current_row)
                txtthickness.Text = GetCellValue(DataGridView1, 5, current_row)
                'txtpcblayer.Text = GetCellValue(DataGridView1, 7, current_row)
                'txtsurfacefinish.Text = GetCellValue(DataGridView1, 8, current_row)
                txtchemistry.Text = GetCellValue(DataGridView1, 6, current_row)
                txtsqueegee1.Text = GetCellValue(DataGridView1, 7, current_row)
                txtsqueegee2.Text = GetCellValue(DataGridView1, 8, current_row)
                txtchanges.Text = GetCellValue(DataGridView1, 9, current_row)
                txtupdationdate.Text = GetCellValue(DataGridView1, 10, current_row)
                txtremarks.Text = GetCellValue(DataGridView1, 11, current_row)
            Catch ex As Exception
                Debug.Print("Error: " & ex.Message)
            End Try
        End If
    End Sub

    ' Helper function to safely get cell value
    Private Function GetCellValue(dgv As DataGridView, colIndex As Integer, rowIndex As Integer) As String
        If dgv.Rows(rowIndex).Cells(colIndex).Value IsNot Nothing Then
            Return dgv.Rows(rowIndex).Cells(colIndex).Value.ToString()
        Else
            Return String.Empty
        End If
    End Function

    Private Sub DeleteRecordFromDatabase(sqgid As Long)
        Using connection As New SqlConnection(connectionString)
            connection.Open()
            Dim query As String = "DELETE FROM Tbl_SqueegeeMasterList WHERE SQGID = @SQGID"
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@SQGID", sqgid)

                Dim rowsaffected As Integer = command.ExecuteNonQuery()
                If rowsaffected = 0 Then
                    MessageBox.Show("No rows are deleted.")
                Else
                    MessageBox.Show("Record Deleted Successfully")
                End If
            End Using
        End Using
    End Sub

    Private Function checkDuplicates(ProductCode As String, Project As String, Optional excludeSqgid As Long = -1) As Integer
        Dim connectionstring As String = My.Settings.SigmaEmsConnectionString
        Dim query As String = "
                            select 
	                             case
		                            when count(ProductCode)>=1 then 1 else 0
	                            end as Squeegeecount from 
                            (select * from Tbl_SqueegeeMasterList where ProductCode = @ProductCode and Project = @Project and SQGID <> @ExcludeSqgid) as A"
        Dim SerialNumberCount As Integer = 0
        Using connection As New SqlConnection(connectionstring)
            Using Command As New SqlCommand(query, connection)
                Command.Parameters.AddWithValue("@ProductCode", ProductCode)
                Command.Parameters.AddWithValue("@Project", Project)
                Command.Parameters.AddWithValue("@ExcludeSqgid", excludeSqgid)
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

    Private Sub SaveData()
        If txtrackno.Text = "" OrElse txtproductcode.Text = "" OrElse txtproject.Text = "" OrElse txtsqueegee1.Text = "" OrElse txtsqueegee2.Text = "" Then
            MessageBox.Show("Enter the required fields")
            Return
        End If
        Dim RackNo As String = txtrackno.Text
        Dim Project As String = txtproject.Text
        ' Whitespace (NBSP/tab/CR/LF/double spaces from Excel paste) cleaned on save - see SigmaDataHandler.CleanToolingCode
        Dim ProductCode As String = SigmaDataHandler.CleanToolingCode(txtproductcode.Text, False)
        Dim description As String = txtdescription.Text
        Dim Chemistry As String = txtchemistry.Text
        Dim Squeegee1 As String = SigmaDataHandler.CleanToolingCode(txtsqueegee1.Text, False)
        Dim Squeegee2 As String = SigmaDataHandler.CleanToolingCode(txtsqueegee2.Text, False)
        Dim Length As Object = DBNull.Value
        If txtlength.Text.Trim() <> "" Then
            Dim lengthParsed As Double
            If Not Double.TryParse(txtlength.Text, lengthParsed) Then
                MessageBox.Show("Enter a valid numeric Length", "Invalid Length", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Length = lengthParsed
        End If
        'Dim width As Double = txtwidth.Text
        Dim Thickness As String = txtthickness.Text
        'Dim pcbLayer As String = txtpcblayer.Text
        Dim Changes As String = txtchanges.Text
        'Dim surfaceFinish As String = txtsurfacefinish.Text
        'Dim UpdationDate As DateTime = txtupdatedate.Text
        Dim Remarks As String = txtremarks.Text

        Dim query As String = "insert into Tbl_SqueegeeMasterList(Project,ProductCode,Description,ProcessChemistry,Squeegee1,Squeegee2,Length,PCBThickness,Changes,UpdationDate,Remarks,RackNo) values
			                    (@Project,@ProductCode,@Description,@ProcessChemistry,@Squeegee1,@Squeegee2,@Length,@PCBThickness,@Changes,@UpdationDate,@Remarks,@RackNo)"

        Using connection As New SqlConnection(connectionString)
            Using Command As New SqlCommand(query, connection)
                'Command.Parameters.AddWithValue("@RackNo", RackNo)
                Command.Parameters.AddWithValue("@Project", Project)
                Command.Parameters.AddWithValue("@ProductCode", ProductCode)
                Command.Parameters.AddWithValue("@Description", description)
                Command.Parameters.AddWithValue("@ProcessChemistry", Chemistry)
                Command.Parameters.AddWithValue("@Squeegee1", Squeegee1)
                Command.Parameters.AddWithValue("@Squeegee2", Squeegee2)
                Command.Parameters.AddWithValue("@Length", Length)
                Command.Parameters.AddWithValue("@RackNo", RackNo)
                'Command.Parameters.AddWithValue("@Width", width)
                Command.Parameters.AddWithValue("@PCBThickness", Thickness)
                'Command.Parameters.AddWithValue("@Layer", pcbLayer)
                'Command.Parameters.AddWithValue("@SurfaceFinish", surfaceFinish)
                Command.Parameters.AddWithValue("@Changes", Changes)
                Command.Parameters.AddWithValue("@UpdationDate", Today)
                Command.Parameters.AddWithValue("@Remarks", Remarks)
                Try
                    connection.Open()
                    Command.ExecuteNonQuery()
                    MessageBox.Show("Data Inserted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    textboxclear()
                Catch ex As Exception
                    MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub UpdateData()
        If currentSqgid <= 0 Then
            MessageBox.Show("Select a record in the list to update.")
            Return
        End If
        If txtproductcode.Text = "" OrElse txtproject.Text = "" Then
            MessageBox.Show("Enter the required fields")
            Return
        End If
        Dim RackNo As String = txtrackno.Text
        Dim Project As String = txtproject.Text
        ' Whitespace (NBSP/tab/CR/LF/double spaces from Excel paste) cleaned on save - see SigmaDataHandler.CleanToolingCode
        Dim ProductCode As String = SigmaDataHandler.CleanToolingCode(txtproductcode.Text, False)
        Dim description As String = txtdescription.Text
        Dim Chemistry As String = txtchemistry.Text
        Dim Squeegee1 As String = SigmaDataHandler.CleanToolingCode(txtsqueegee1.Text, False)
        Dim Squeegee2 As String = SigmaDataHandler.CleanToolingCode(txtsqueegee2.Text, False)
        Dim Length As Object = DBNull.Value
        If txtlength.Text.Trim() <> "" Then
            Dim lengthParsed As Double
            If Not Double.TryParse(txtlength.Text, lengthParsed) Then
                MessageBox.Show("Enter a valid numeric Length", "Invalid Length", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Length = lengthParsed
        End If
        'Dim width As Double = txtwidth.Text
        Dim Thickness As String = txtthickness.Text
        'Dim pcbLayer As String = txtpcblayer.Text
        Dim Changes As String = txtchanges.Text
        'Dim surfaceFinish As String = txtsurfacefinish.Text
        'Dim UpdationDate As DateTime = txtupdatedate.Text
        Dim Remarks As String = txtremarks.Text

        If checkDuplicates(ProductCode, Project, currentSqgid) >= 1 Then
            MessageBox.Show("This Productcode " & ProductCode & " already exists")
            Return
        End If

        Dim query As String = "
                                Update Tbl_SqueegeeMasterList set  RackNo=@RackNo,Project=@Project , ProductCode=@ProductCode ,Description=@Description,ProcessChemistry = @ProcessChemistry, Squeegee1 = @Squeegee1,Squeegee2 = @Squeegee2,
								Length=@Length,
								PCBThickness = @PCBThickness,
                                Changes= @changes , UpdationDate = @UpdationDate , Remarks = @Remarks  where  SQGID = @SQGID"

        Using connection As New SqlConnection(connectionString)
            Using Command As New SqlCommand(query, connection)
                Command.Parameters.AddWithValue("@Project", Project)
                Command.Parameters.AddWithValue("@ProductCode", ProductCode)
                Command.Parameters.AddWithValue("@Description", description)
                Command.Parameters.AddWithValue("@ProcessChemistry", Chemistry)
                Command.Parameters.AddWithValue("@Squeegee1", Squeegee1)
                Command.Parameters.AddWithValue("@Squeegee2", Squeegee2)
                Command.Parameters.AddWithValue("@Length", Length)
                'Command.Parameters.AddWithValue("@Width", width)
                Command.Parameters.AddWithValue("@PCBThickness", Thickness)
                'Command.Parameters.AddWithValue("@Layer", pcbLayer)
                'Command.Parameters.AddWithValue("@SurfaceFinish", surfaceFinish)
                Command.Parameters.AddWithValue("@Changes", Changes)
                Command.Parameters.AddWithValue("@UpdationDate", Today)
                Command.Parameters.AddWithValue("@Remarks", Remarks)
                Command.Parameters.AddWithValue("@RackNo", RackNo)
                Command.Parameters.AddWithValue("@SQGID", currentSqgid)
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


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'LoadRackNo()
        'LoadData("")
        getdata()
        txtfilter.Clear()
        textboxclear()
    End Sub

    Private Sub NumericOnlyKeyPress(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtlength.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        If Char.IsDigit(e.KeyChar) Then
            Return
        End If

        If e.KeyChar = "."c AndAlso Not CType(sender, System.Windows.Forms.TextBox).Text.Contains(".") Then
            Return
        End If

        e.Handled = True
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click


        If currentUserDbRoles.Contains("Sig_SqueegeeEng") Then

            If checkDuplicates(txtproductcode.Text, txtproject.Text) >= 1 Then
                MessageBox.Show("This Productcode " & txtproductcode.Text & " already exists")
                Return
            Else
                SaveData()
                getdata()
                textboxclear()
            End If
        Else
            MsgBox("Access Denied")
        End If


    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click

        If currentUserDbRoles.Contains("Sig_SqueegeeEng") Then
            UpdateData()
            textboxclear()
        Else
            MsgBox("Access Denied")
        End If


    End Sub

    Private Sub filter2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click

        If currentUserDbRoles.Contains("Sig_DeleteSqueegee") Then
            If currentSqgid <= 0 Then
                MessageBox.Show("Select a record in the list to delete.")
                Return
            End If
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                DeleteRecordFromDatabase(currentSqgid)
                getdata()
                textboxclear()
            Else
                MessageBox.Show("Deletion canceled")
            End If
        Else
            MessageBox.Show("Access Denied")
        End If


    End Sub
    Private Sub applyfilter()
        Try
            Dim dgv As DataGridView = Me.DataGridView1
            Dim col As DataGridViewColumn = dgv.CurrentCell?.OwningColumn
            If col Is Nothing Then Return 'empty grid / no cell selected - nothing to filter

            If txtfilter.Text.Trim() = "" Then 'filter box cleared - show all rows
                Me.TblSqueegeeMasterListBindingSource.Filter = Nothing
                Me.Refresh()
                Return
            End If

            Dim safeText As String = txtfilter.Text.Replace("'", "''")
            Dim Filteroption As String

            If col.DataPropertyName = "Length" Or col.DataPropertyName = "Width" OrElse col.DataPropertyName = "Layer" OrElse col.DataPropertyName = "ProcessChemistry" Then
                Filteroption = col.DataPropertyName & " = '" & safeText & "'"
            Else
                Filteroption = col.DataPropertyName & " Like '%" & safeText & "%'"
            End If

            Me.TblSqueegeeMasterListBindingSource.Filter = Filteroption
            Me.Refresh()
            If dgv.RowCount > 0 Then
                dgv.CurrentCell = dgv(col.Index, 0)
            Else
                Me.TblSqueegeeMasterListBindingSource.Filter = Nothing
                Me.Refresh()
            End If
        Catch ex As Exception
            'ignore transient filter errors while typing
        End Try
    End Sub

    Private Sub TextBoxFilter_TextChanged(sender As Object, e As EventArgs) Handles txtfilter.TextChanged
        applyfilter()
    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs) Handles Label16.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FormSqueegeRackLevelMasterList.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmSqueegeeChemistryMasterList.Show()
    End Sub

    Private Sub btnPendinglist_Click(sender As Object, e As EventArgs) Handles btnPendinglist.Click
        Try
            'mysig.addupdatedsqueegees()
            'getpendingforupdatesqueegees()

            Dim dt As Data.DataTable = mysig.getUpdatedqueegees()

            DataGridView1.DataSource = dt
            textboxclear()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub txtlength_TextChanged(sender As Object, e As EventArgs) Handles txtlength.TextChanged
        txtsqueegee1.Clear()
        txtsqueegee2.Clear()

        Dim chemistry As String = txtchemistry.Text

        If chemistry.ToString().Contains("-") Then
            chemistry = chemistry.Replace("-", " ")
        End If

        If txtlength.Text <> "" Then
            If txtchemistry.Text = "" Then
                'MessageBox.Show("Please select Chemistry type", "Select chemistry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Label8.Visible = True
                Label8.Text = "Please select Chemistry Type"
                Label8.ForeColor = Color.Red
                Exit Sub
            End If
            Label8.Visible = False
            Dim squeegeelist As List(Of String) = mysig.getsqueegeedata(txtlength.Text, chemistry)
            If squeegeelist.Count > 0 Then
                txtsqueegee1.Text = squeegeelist(0)
                txtsqueegee2.Text = squeegeelist(1)
                txtrackno.Text = squeegeelist(2)

            End If
        End If
    End Sub

    Private Sub exprtexcel_Click(sender As Object, e As EventArgs) Handles exprtexcel.Click
        ExportDataGridViewToExcel(DataGridView1)
    End Sub


    Private Sub ExportDataGridViewToExcel(dgv As DataGridView)
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "Excel Files|*.xlsx"
        saveFileDialog.Title = "Save as Excel File"
        saveFileDialog.FileName = "SqueegeeMasterList.xlsx"

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            MessageBox.Show("Export cancelled.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using workbook As New XLWorkbook()
                Dim worksheet = workbook.Worksheets.Add("SqueegeeMasterList")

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

    Private Sub txtproductcode_TextChanged(sender As Object, e As EventArgs) Handles txtproductcode.TextChanged

        Dim productcode As String = txtproductcode.Text.Trim()

        If productcode <> "" Then 'skip lookup when cleared - empty lookup was re-filling Project with a default row

            Dim prddata = mysig.getprddata(productcode)

            If prddata.Count > 1 Then

                txtproject.Text = prddata(2)
                txtdescription.Text = prddata(1)

            End If

        End If

    End Sub
End Class