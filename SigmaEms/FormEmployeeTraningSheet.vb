Imports System.Linq
Imports ClosedXML.Excel

Public Class FormEmployeeTraningSheet
    Private Const TemplatePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\TrainingcertificateBulkBlock\Bulk Blocking Template.xlsx"

    Private Sub LoginNamesBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles LoginNamesBindingNavigatorSaveItem.Click
        SaveData()

    End Sub

    Private Sub Form111111111_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetMaster.LoginNames' table. You can move, or remove it, as needed.
        Me.LoginNamesTableAdapter.Fill(Me.DataSetMaster.LoginNames)

    End Sub

    ' Employee-ID filter from the last Excel upload ("" = no upload active). The "Filter by" text box
    ' narrows within it; clearing the box goes back to the uploaded list; Show All drops it.
    Private uploadFilter As String = ""
    Private uploadCount As Integer = 0

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Dim dgv As DataGridView = Me.LoginNamesDataGridView
        Dim col As DataGridViewColumn = If(dgv.CurrentCell IsNot Nothing, dgv.CurrentCell.OwningColumn, dgv.Columns(0))
        Dim manualFilter As String = ""
        If txtFilter.Text <> "" Then
            If col.ValueType Is Nothing OrElse col.ValueType.ToString.Contains("String") Then
                manualFilter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text.Replace("'", "''") & "%'"
            Else
                manualFilter = col.DataPropertyName.ToString & " = '" & txtFilter.Text.Replace("'", "''") & "'"
            End If
        End If
        ApplyFilter(manualFilter)
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub ApplyFilter(manualFilter As String)
        Dim parts As New List(Of String)
        If uploadFilter <> "" Then parts.Add("(" & uploadFilter & ")")
        If manualFilter <> "" Then parts.Add("(" & manualFilter & ")")
        Try
            If parts.Count = 0 Then
                LoginNamesBindingSource.RemoveFilter()
            Else
                LoginNamesBindingSource.Filter = String.Join(" AND ", parts)
            End If
        Catch ex As Exception
            ' Invalid manual value (e.g. text in a date column) - keep just the upload filter
            If uploadFilter <> "" Then
                LoginNamesBindingSource.Filter = uploadFilter
            Else
                LoginNamesBindingSource.RemoveFilter()
            End If
        End Try
        Me.Refresh()
    End Sub

    Private Sub LoginNamesDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles LoginNamesDataGridView.CellEnter
        Dim col As DataGridViewColumn = LoginNamesDataGridView.Columns(e.ColumnIndex)
        UpdateFilterLabel(col)
    End Sub

    Private Sub UpdateFilterLabel(col As DataGridViewColumn)
        filterLabel.Text = "Filter by " & col.HeaderText.ToString
        If uploadFilter <> "" Then filterLabel.Text &= " (Excel upload: " & uploadCount & " employees)"
    End Sub

    Private Sub btnShowAll_Click(sender As Object, e As EventArgs) Handles btnShowAll.Click
        uploadFilter = ""
        uploadCount = 0
        btnShowAll.Enabled = False
        txtFilter.Clear()
        ApplyFilter("")
        Dim dgv As DataGridView = LoginNamesDataGridView
        UpdateFilterLabel(If(dgv.CurrentCell IsNot Nothing, dgv.CurrentCell.OwningColumn, dgv.Columns(0)))
    End Sub
    Private Sub FrmComponentMaster_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If DataSetMaster.HasChanges() Then
            Dim msgRslt As MsgBoxResult = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If msgRslt = MsgBoxResult.Yes Then SaveData()
            If msgRslt = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub SaveData()
        Me.Validate()
        Me.LoginNamesBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetMaster)
    End Sub

    Private Sub btnDownloadTemplate_Click(sender As Object, e As EventArgs) Handles btnDownloadTemplate.Click
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files|*.xlsx"
            sfd.FileName = "Bulk Blocking Template.xlsx"
            sfd.Title = "Save Template As"
            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    System.IO.File.Copy(TemplatePath, sfd.FileName, True)
                    MsgBox("Template downloaded successfully.")
                Catch ex As Exception
                    MsgBox("Failed to download template: " & ex.Message)
                End Try
            End If
        End Using
    End Sub

    ' Applies the sheet's Training Exp.Date per EmpoyeeID (asks before overwriting an existing date),
    ' and filters the grid to the uploaded employees. Nothing is saved until the user clicks Save.
    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Dim filePath As String
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Excel Files|*.xlsx"
            ofd.Title = "Select Employee ID File"
            If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub
            filePath = ofd.FileName
        End Using

        ' One entry per Excel row, in sheet order; date is Nothing when the cell is blank or invalid
        Dim uploaded As New List(Of KeyValuePair(Of String, Date?))
        Dim badDates As New List(Of String)
        Try
            ' FileShare.ReadWrite so the upload still works while the sheet is open in Excel
            Using fs As New System.IO.FileStream(filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite)
                Using workbook As New XLWorkbook(fs)
                    Dim ws = workbook.Worksheets.First()
                    Dim headerRow = ws.FirstRowUsed()
                    If headerRow Is Nothing Then
                        MsgBox("The selected file is empty.")
                        Exit Sub
                    End If

                    Dim idCol As Integer = 0
                    Dim dateCol As Integer = 0
                    For Each cell In headerRow.CellsUsed()
                        Dim key As String = NormalizeHeader(cell.Value.ToString())
                        If key = "EMPOYEEID" OrElse key = "EMPLOYEEID" OrElse key = "EMPID" Then idCol = cell.Address.ColumnNumber
                        If key = "TRAININGEXPDATE" OrElse key = "TRAININGEXPIRYDATE" Then dateCol = cell.Address.ColumnNumber
                    Next
                    If idCol = 0 OrElse dateCol = 0 Then
                        MsgBox("The file must have the columns 'EmpoyeeID' and 'Training Exp.Date'. Please use Download Template.")
                        Exit Sub
                    End If

                    For Each row In ws.RowsUsed().Where(Function(r) r.RowNumber() > headerRow.RowNumber())
                        Dim empId As String = row.Cell(idCol).Value.ToString().Trim()
                        If empId = "" Then Continue For
                        Dim dateValue As Object = row.Cell(dateCol).Value
                        Dim expDate As Date
                        If dateValue Is Nothing OrElse dateValue.ToString().Trim() = "" Then
                            uploaded.Add(New KeyValuePair(Of String, Date?)(empId, Nothing))
                        ElseIf TryReadDate(dateValue, expDate) Then
                            uploaded.Add(New KeyValuePair(Of String, Date?)(empId, expDate))
                        Else
                            badDates.Add(empId & " (" & dateValue.ToString() & ")")
                            uploaded.Add(New KeyValuePair(Of String, Date?)(empId, Nothing))
                        End If
                    Next
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Failed to read the Excel file: " & ex.Message)
            Exit Sub
        End Try

        If uploaded.Count = 0 Then
            MsgBox("No Employee IDs found in the file.")
            Exit Sub
        End If

        ' Same EmpoyeeID on several rows: keep only the earliest valid date, ignore the others
        Dim firstSeen As New List(Of String)
        Dim earliest As New Dictionary(Of String, Date?)(StringComparer.OrdinalIgnoreCase)
        Dim allDates As New Dictionary(Of String, List(Of Date))(StringComparer.OrdinalIgnoreCase)
        For Each item In uploaded
            If Not earliest.ContainsKey(item.Key) Then
                firstSeen.Add(item.Key)
                earliest(item.Key) = Nothing
                allDates(item.Key) = New List(Of Date)
            End If
            If item.Value.HasValue Then
                allDates(item.Key).Add(item.Value.Value)
                If Not earliest(item.Key).HasValue OrElse item.Value.Value < earliest(item.Key).Value Then earliest(item.Key) = item.Value
            End If
        Next
        Dim multipleDates As New List(Of String)
        For Each id In firstSeen
            Dim distinctDates = allDates(id).Distinct().OrderBy(Function(d) d).ToList()
            If distinctDates.Count > 1 Then
                multipleDates.Add(id & " (used " & distinctDates(0).ToString("dd-MMM-yyyy") & ", ignored " &
                                  String.Join(", ", distinctDates.Skip(1).Select(Function(d) d.ToString("dd-MMM-yyyy"))) & ")")
            End If
        Next
        Dim collapsed = firstSeen.Select(Function(id) New KeyValuePair(Of String, Date?)(id, earliest(id))).ToList()

        LoginNamesBindingSource.EndEdit()
        Dim rowsById As New Dictionary(Of String, DataRow)(StringComparer.OrdinalIgnoreCase)
        For Each dr As DataRow In DataSetMaster.LoginNames.Rows
            If dr.RowState = DataRowState.Deleted Then Continue For
            rowsById(dr("UserLoginName").ToString().Trim()) = dr
        Next

        Dim matchedIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim notFound As New List(Of String)
        Dim skipped As New List(Of String)
        Dim updatedCount As Integer = 0
        For Each item In collapsed
            Dim dr As DataRow = Nothing
            If Not rowsById.TryGetValue(item.Key, dr) Then
                If Not notFound.Contains(item.Key, StringComparer.OrdinalIgnoreCase) Then notFound.Add(item.Key)
                Continue For
            End If
            matchedIds.Add(item.Key)
            If Not item.Value.HasValue Then Continue For

            Dim newDate As Date = item.Value.Value
            If IsDBNull(dr("TrainingExpDate")) Then
                dr("TrainingExpDate") = newDate
                updatedCount += 1
            Else
                Dim oldDate As Date = CDate(dr("TrainingExpDate")).Date
                If oldDate = newDate Then Continue For
                ' Date already present - ask before overwriting; No skips this employee and continues with the rest
                Dim answer As MsgBoxResult = MsgBox("Employee " & item.Key & " (" & dr("UserName").ToString() & ") already has Training Exp.Date " &
                                                    oldDate.ToString("dd-MMM-yyyy") & "." & vbCrLf & vbCrLf &
                                                    "Would you like to change it to " & newDate.ToString("dd-MMM-yyyy") & "?",
                                                    MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Training Exp.Date already present")
                If answer = MsgBoxResult.Yes Then
                    dr("TrainingExpDate") = newDate
                    updatedCount += 1
                Else
                    skipped.Add(item.Key)
                End If
            End If
        Next


        If matchedIds.Count > 0 Then
            uploadFilter = "UserLoginName IN (" & String.Join(",", matchedIds.Select(Function(id) "'" & id.Replace("'", "''") & "'")) & ")"
            uploadCount = matchedIds.Count
            btnShowAll.Enabled = True
        Else
            uploadFilter = ""
            uploadCount = 0
            btnShowAll.Enabled = False
        End If
        ' Select the Empoyee ID column so "Filter by" works on it, same as clicking that column
        Dim dgv As DataGridView = LoginNamesDataGridView
        Dim empIdCol As DataGridViewColumn = dgv.Columns("DataGridViewTextBoxColumn2")
        txtFilter.Clear()
        ApplyFilter("")
        If dgv.RowCount > 0 Then dgv.CurrentCell = dgv(empIdCol.Index, 0)
        UpdateFilterLabel(empIdCol)

        ' Not saved here - the new dates only show in the grid until the user clicks Save
        Dim msg As String = updatedCount & " employee(s) Training Exp.Date updated on screen." & vbCrLf & "Click Save to save the changes."
        If multipleDates.Count > 0 Then msg &= vbCrLf & vbCrLf & "Multiple dates for the same Employee ID - earliest date used: " & String.Join(", ", multipleDates)
        If skipped.Count > 0 Then msg &= vbCrLf & vbCrLf & "Not changed (No selected): " & String.Join(", ", skipped)
        If notFound.Count > 0 Then msg &= vbCrLf & vbCrLf & "Employee ID not found: " & String.Join(", ", notFound)
        If badDates.Count > 0 Then msg &= vbCrLf & vbCrLf & "Invalid date (ignored): " & String.Join(", ", badDates)
        MsgBox(msg)
    End Sub

    Private Function NormalizeHeader(text As String) As String
        Return text.Replace(" ", "").Replace(".", "").Replace("_", "").Trim().ToUpperInvariant()
    End Function

    ' Accepts a real Excel date cell, an OA date number, or text like 31-12-2026 / 31/12/2026.
    Private Function TryReadDate(value As Object, ByRef result As Date) As Boolean
        If TypeOf value Is Date Then
            result = CDate(value).Date
            Return True
        End If
        If TypeOf value Is Double Then
            Try
                result = Date.FromOADate(CDbl(value)).Date
                Return True
            Catch
                Return False
            End Try
        End If
        Dim s As String = value.ToString().Trim()
        If s = "" Then Return False
        Dim formats() As String = {"dd-MM-yyyy", "dd/MM/yyyy", "dd.MM.yyyy", "d-M-yyyy", "d/M/yyyy", "dd-MMM-yyyy", "d-MMM-yyyy", "dd-MMM-yy", "yyyy-MM-dd"}
        If Date.TryParseExact(s, formats, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, result) Then
            result = result.Date
            Return True
        End If
        Return False
    End Function
End Class