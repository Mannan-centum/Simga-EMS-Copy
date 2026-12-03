Imports System.Data
Imports System.Data.SqlClient

Public Class FormHitachiOrderDetails

    Private mySig As New SigmaDataHandler

    Private Sub FormHitachiOrderDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Hitachi TOF Tracker - Order Entry"
        AdvancedDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        mySig.OpenConnection()
        LoadGrid()
    End Sub

    Private Sub LoadGrid()
        AdvancedDataGridView1.DataSource = mySig.GetAllTofTrackerRecords()
    End Sub

    Private Sub ClearInputs()
        TxtOrder.Clear()
        TxtSerialNo.Clear()
        TxtAbbIdentNo.Clear()
        TxtOrder.Focus()
    End Sub

    'Auto-fetch ABB_IdentNo when Serial No is entered
    Private Sub TxtSerialNo_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtSerialNo.KeyDown
        If e.KeyCode = Keys.Enter Then FetchIdentNo()
    End Sub

    Private Sub FetchIdentNo()
        TxtSerialNo.Text = TxtSerialNo.Text.Trim()
        If TxtSerialNo.Text = "" Then Exit Sub
        TxtAbbIdentNo.Text = mySig.GetAbbIdentNoForSerialNb(TxtSerialNo.Text)
        If TxtAbbIdentNo.Text = "" Then
            MsgBox("ABB Ident No not found for serial number " & TxtSerialNo.Text, MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Dim orderNo As String = TxtOrder.Text.Trim()
        Dim serialNo As String = TxtSerialNo.Text.Trim()

        If TxtAbbIdentNo.Text.Trim() = "" Then FetchIdentNo()
        Dim abbIdentNo As String = TxtAbbIdentNo.Text.Trim()

        'Do not allow NULL/empty values for any of the three columns
        If orderNo = "" Then
            MsgBox("Please enter Order.", MsgBoxStyle.Information)
            TxtOrder.Focus()
            Exit Sub
        End If
        If serialNo = "" Then
            MsgBox("Please enter Serial No.", MsgBoxStyle.Information)
            TxtSerialNo.Focus()
            Exit Sub
        End If
        If abbIdentNo = "" Then
            MsgBox("ABB Ident No could not be fetched for the entered Serial No.", MsgBoxStyle.Information)
            Exit Sub
        End If

        'Check if serial number already exists in TOFTracker
        Dim existing As DataTable = mySig.GetTofTrackerRecord(serialNo)
        If existing.Rows.Count > 0 Then
            MsgBox("Serial number already available for OrderNo and ABB_IdentNo.", MsgBoxStyle.Information)
            ClearInputs()
            Exit Sub
        End If

        'Insert new record
        Try
            mySig.InsertTofTracker(orderNo, abbIdentNo, serialNo)
            MsgBox("Record saved successfully.", MsgBoxStyle.Information)
            LoadGrid()
            ClearInputs()
        Catch ex As Exception
            MsgBox("Error saving record: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnBulkUpload_Click(sender As Object, e As EventArgs) Handles BtnBulkUpload.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "Select bulk upload file (Column A = Order, Column B = Serial No)"
            dlg.Filter = "Excel Files (*.xlsx)|*.xlsx"
            If dlg.ShowDialog() <> DialogResult.OK Then Exit Sub

            Dim insertedCount As Integer = 0
            Dim duplicateCount As Integer = 0
            Dim skippedCount As Integer = 0

            Try
                Using wb As New ClosedXML.Excel.XLWorkbook(dlg.FileName)
                    Dim ws = wb.Worksheet(1)
                    For Each row In ws.RowsUsed()
                        Dim orderNo As String = Convert.ToString(row.Cell(1).Value).Trim()
                        Dim serialNo As String = Convert.ToString(row.Cell(2).Value).Trim().ToUpper()

                        'skip empty rows
                        If orderNo = "" AndAlso serialNo = "" Then Continue For
                        'skip header row
                        If orderNo.ToUpper() = "ORDER" OrElse serialNo = "SERIALNO" OrElse serialNo = "SERIAL NO" Then Continue For
                        'both fields are mandatory
                        If orderNo = "" OrElse serialNo = "" Then
                            skippedCount += 1
                            Continue For
                        End If

                        'fetch ABB Ident No automatically
                        Dim abbIdentNo As String = mySig.GetAbbIdentNoForSerialNb(serialNo)
                        If abbIdentNo = "" Then
                            MsgBox("ABB Ident No not found for serial number " & serialNo & ". Skipping this serial.", MsgBoxStyle.Information)
                            skippedCount += 1
                            Continue For
                        End If

                        'duplicate check - show message then continue to next serial
                        Dim existing As DataTable = mySig.GetTofTrackerRecord(serialNo)
                        If existing.Rows.Count > 0 Then
                            MsgBox("Serial number " & serialNo & " is already available.", MsgBoxStyle.Information)
                            duplicateCount += 1
                            Continue For
                        End If

                        'insert new record
                        mySig.InsertTofTracker(orderNo, abbIdentNo, serialNo)
                        insertedCount += 1
                    Next
                End Using
            Catch ex As Exception
                MsgBox("Error during bulk upload: " & ex.Message, MsgBoxStyle.Critical)
            End Try

            LoadGrid()
            MsgBox("Bulk upload completed." & vbLf &
                   "Inserted: " & insertedCount & vbLf &
                   "Already available: " & duplicateCount & vbLf &
                   "Skipped: " & skippedCount, MsgBoxStyle.Information)
        End Using
    End Sub

    Private Sub BtnDownloadTemplate_Click(sender As Object, e As EventArgs) Handles BtnDownloadTemplate.Click
        Using dlg As New SaveFileDialog()
            dlg.Title = "Save bulk upload template"
            dlg.Filter = "Excel Files (*.xlsx)|*.xlsx"
            dlg.FileName = "TOF_BulkUpload_Template.xlsx"
            If dlg.ShowDialog() <> DialogResult.OK Then Exit Sub
            Try
                Using wb As New ClosedXML.Excel.XLWorkbook()
                    Dim ws = wb.Worksheets.Add("TOF Upload")
                    ws.Cell(1, 1).Value = "Order"
                    ws.Cell(1, 2).Value = "Serial No"
                    ws.Row(1).Style.Font.Bold = True
                    ws.Columns().AdjustToContents()
                    wb.SaveAs(dlg.FileName)
                End Using
                MsgBox("Template saved to: " & dlg.FileName, MsgBoxStyle.Information)
            Catch ex As Exception
                MsgBox("Error creating template: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End Using
    End Sub

    Private Sub FormHitachiOrderDetails_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

End Class
