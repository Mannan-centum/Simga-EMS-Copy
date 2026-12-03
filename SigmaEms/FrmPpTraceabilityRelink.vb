Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports ClosedXML.Excel

''' <summary>
''' Manual correction tool: links a list of serial numbers to the CORRECT PP_RunItems row for a
''' given component part number + traceability number. If a serial is already linked to a
''' DIFFERENT row of that same component (the wrong lot/date-code/receipt), that link is removed
''' automatically - the operator only has to pick the correct row, not identify the wrong one.
''' Does not touch FrmPpRunVal/FrmPpRunSerialNbLinkNew or PP_RunItems quantities - traceability-link
''' fix only.
''' </summary>
Public Class FrmPpTraceabilityRelink
    Inherits Form

    Private WithEvents txtTraceabilityNumber As New TextBox
    Private WithEvents txtComponentPartNumber As New TextBox
    Private WithEvents btnLoad As New Button
    Private WithEvents dgvRunItems As New DataGridView
    Private WithEvents btnSetTarget As New Button
    Private WithEvents btnLoadLinkedSerials As New Button
    Private WithEvents btnUploadSerials As New Button
    Private WithEvents txtSerials As New TextBox
    Private WithEvents btnCheckLinks As New Button
    Private WithEvents dgvSerialPreview As New DataGridView
    Private WithEvents btnRelink As New Button
    Private WithEvents btnBulkRelinkUpload As New Button
    Private WithEvents btnUnlinkByDateCode As New Button
    Private lblTarget As New Label
    Private lblStatus As New Label

    Private mySig As New SigmaDataHandler
    Private targetRunItemId As Integer = 0

    Public Sub New()
        InitUI()
        mySig.OpenConnection()
    End Sub

    Private Sub InitUI()
        Me.Text = "PP Traceability Component Relink"
        Me.Width = 900
        Me.Height = 700
        Me.StartPosition = FormStartPosition.CenterScreen

        Dim lblTrace As New Label With {.Text = "Traceability Number:", .Location = New Point(12, 15), .AutoSize = True}
        txtTraceabilityNumber.Location = New Point(160, 12)
        txtTraceabilityNumber.Width = 150

        Dim lblCpn As New Label With {.Text = "Component Part Number:", .Location = New Point(330, 15), .AutoSize = True}
        txtComponentPartNumber.Location = New Point(490, 12)
        txtComponentPartNumber.Width = 200

        btnLoad.Text = "Load Rows"
        btnLoad.Location = New Point(700, 10)
        btnLoad.Width = 100

        dgvRunItems.Location = New Point(12, 45)
        dgvRunItems.Size = New Size(860, 180)
        dgvRunItems.ReadOnly = True
        dgvRunItems.AllowUserToAddRows = False
        dgvRunItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRunItems.MultiSelect = False
        dgvRunItems.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right

        btnSetTarget.Text = "Select as Correct Component Row"
        btnSetTarget.Location = New Point(12, 235)
        btnSetTarget.Width = 220

        lblTarget.Text = "Target: (none)"
        lblTarget.Location = New Point(240, 240)
        lblTarget.AutoSize = True

        btnLoadLinkedSerials.Text = "Load Serials Linked to Selected Row"
        btnLoadLinkedSerials.Location = New Point(12, 265)
        btnLoadLinkedSerials.Width = 220

        btnUploadSerials.Text = "Upload Serials Excel && Link"
        btnUploadSerials.Location = New Point(240, 265)
        btnUploadSerials.Width = 220

        Dim lblSerials As New Label With {.Text = "Serial Numbers (one per line):", .Location = New Point(12, 300), .AutoSize = True}
        txtSerials.Location = New Point(12, 320)
        txtSerials.Size = New Size(860, 70)
        txtSerials.Multiline = True
        txtSerials.ScrollBars = ScrollBars.Vertical
        txtSerials.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right

        btnCheckLinks.Text = "Check Links (Highlight)"
        btnCheckLinks.Location = New Point(12, 395)
        btnCheckLinks.Width = 220
        btnCheckLinks.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        Dim lblPreviewKey As New Label With {
            .Text = "Green = already correct   Yellow = linked to a different row (will move)   Blue = not linked yet (will add)",
            .Location = New Point(240, 400), .AutoSize = True, .Anchor = AnchorStyles.Top Or AnchorStyles.Left}

        dgvSerialPreview.Location = New Point(12, 425)
        dgvSerialPreview.Size = New Size(860, 150)
        dgvSerialPreview.ReadOnly = True
        dgvSerialPreview.AllowUserToAddRows = False
        dgvSerialPreview.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        btnRelink.Text = "Link Serials to Target"
        btnRelink.Location = New Point(12, 585)
        btnRelink.Width = 200
        btnRelink.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        btnBulkRelinkUpload.Text = "Bulk Relink (Multi-Traceability) Excel"
        btnBulkRelinkUpload.Location = New Point(btnRelink.Right + 10, btnRelink.Top)
        btnBulkRelinkUpload.Size = New Size(240, 23)
        btnBulkRelinkUpload.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        btnUnlinkByDateCode.Text = "Unlink by Date Code"
        btnUnlinkByDateCode.Location = New Point(btnBulkRelinkUpload.Right + 10, btnRelink.Top)
        btnUnlinkByDateCode.Size = New Size(160, 23)
        btnUnlinkByDateCode.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        lblStatus.Location = New Point(btnUnlinkByDateCode.Right + 10, 590)
        lblStatus.AutoSize = True
        lblStatus.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left

        Me.Controls.AddRange(New Control() {lblTrace, txtTraceabilityNumber, lblCpn, txtComponentPartNumber, btnLoad,
                                             dgvRunItems, btnSetTarget, lblTarget,
                                             btnLoadLinkedSerials, btnUploadSerials, lblSerials, txtSerials,
                                             btnCheckLinks, lblPreviewKey, dgvSerialPreview, btnRelink, btnBulkRelinkUpload, btnUnlinkByDateCode, lblStatus})
    End Sub

    ' Removes a serial's link to the reel(s) of one date code on this traceability number. A link is never
    ' removed if it is the serial's only link for that part - that would leave the board with no record.
    Private Sub btnUnlinkByDateCode_Click(sender As Object, e As EventArgs) Handles btnUnlinkByDateCode.Click
        Dim choice = MsgBox("Unlink from an Excel file?" & vbCrLf & vbCrLf &
                            "Yes = Excel (columns: TraceabilityNumber, SerialNumber, ComponentPartNumber, DateCode)" & vbCrLf &
                            "No = use the Traceability Number, Serial Numbers and Component Part Number on screen",
                            MsgBoxStyle.YesNoCancel Or MsgBoxStyle.Question, "Unlink by Date Code")
        If choice = MsgBoxResult.Cancel Then Return

        ' One request per row: TraceabilityNumber, SerialNumber, ComponentPartNumber (may be blank), DateCode.
        Dim requests As New List(Of String())
        If choice = MsgBoxResult.Yes Then
            Using ofd As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
                If ofd.ShowDialog() <> DialogResult.OK Then Return
                Try
                    requests = ReadUnlinkExcel(ofd.FileName)
                Catch ex As Exception
                    MsgBox("Could not read file: " & ex.Message, MsgBoxStyle.Critical)
                    Return
                End Try
            End Using
        Else
            Dim trace As String = txtTraceabilityNumber.Text.Trim()
            Dim serials As List(Of String) = ParseSerials()
            If trace = "" OrElse serials.Count = 0 Then
                MsgBox("Enter the Traceability Number and the Serial Number(s) (one per line) first.", MsgBoxStyle.Exclamation)
                Return
            End If
            Dim dateCode As String = InputBox("Date Code to unlink from these serial(s):", "Unlink by Date Code").Trim()
            If dateCode = "" Then Return
            For Each sn In serials
                requests.Add({trace, sn, txtComponentPartNumber.Text.Trim(), dateCode})
            Next
        End If
        If requests.Count = 0 Then
            SetStatus("No rows to process.", False)
            Return
        End If

        Dim links As DataTable = Nothing
        Dim notFound As Integer = 0
        Try
            For Each req In requests
                Dim found As DataTable = mySig.GetPpLinksByDateCode(req(0), req(3), New List(Of String) From {req(1)}, req(2))
                If found.Rows.Count = 0 Then notFound += 1
                found.Columns.Add("TraceabilityNumber", GetType(String))
                For Each r As DataRow In found.Rows
                    r("TraceabilityNumber") = req(0)
                Next
                If links Is Nothing Then links = found.Clone()
                For Each r As DataRow In found.Rows
                    If links.Select("NewTraceLinkID = " & CInt(r("NewTraceLinkID"))).Length = 0 Then links.ImportRow(r)
                Next
            Next
        Catch ex As Exception
            SetStatus("Lookup failed: " & ex.Message, False)
            Return
        End Try

        links.Columns.Add("Status", GetType(String))
        ' A board must keep at least one link per part: per traceability+serial+part, remove at most (total links - 1).
        Dim toRemove As New List(Of Integer)
        Dim removedPerKey As New Dictionary(Of String, Integer)
        For Each r As DataRow In links.Rows
            Dim key As String = r("TraceabilityNumber").ToString() & "|" & r("PcbaSerialNumber").ToString() & "|" & r("ComponentPartNumber").ToString()
            Dim sameDc As Integer = links.Select("TraceabilityNumber = '" & r("TraceabilityNumber").ToString().Replace("'", "''") &
                                                 "' AND PcbaSerialNumber = '" & r("PcbaSerialNumber").ToString().Replace("'", "''") &
                                                 "' AND ComponentPartNumber = '" & r("ComponentPartNumber").ToString().Replace("'", "''") &
                                                 "' AND ManufacturerDateCode = '" & r("ManufacturerDateCode").ToString().Replace("'", "''") & "'").Length
            Dim totalLinks As Integer = CInt(r("OtherLinksForPart")) + sameDc
            Dim already As Integer = If(removedPerKey.ContainsKey(key), removedPerKey(key), 0)
            If already < totalLinks - 1 Then
                r("Status") = "Will unlink"
                toRemove.Add(CInt(r("NewTraceLinkID")))
                removedPerKey(key) = already + 1
            Else
                r("Status") = "Kept - only link left for this part"
            End If
        Next
        dgvSerialPreview.DataSource = links
        For Each row As DataGridViewRow In dgvSerialPreview.Rows
            row.DefaultCellStyle.BackColor = If(Convert.ToString(row.Cells("Status").Value) = "Will unlink", Color.LightSalmon, Color.LightGray)
        Next

        Dim notFoundText As String = If(notFound > 0, vbCrLf & notFound & " request row(s) matched no link.", "")
        If toRemove.Count = 0 Then
            SetStatus("Nothing to unlink." & If(notFound > 0, " " & notFound & " row(s) matched no link.", ""), False)
            Return
        End If

        Dim kept As Integer = links.Rows.Count - toRemove.Count
        If MsgBox("Unlink " & toRemove.Count & " link(s)?" &
                  If(kept > 0, vbCrLf & kept & " link(s) kept because they are the serial's only link left for that part.", "") &
                  notFoundText & vbCrLf & vbCrLf & "Rows to remove are shown in red.", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm unlink") <> MsgBoxResult.Yes Then
            Return
        End If

        Dim errMsg As String = ""
        Dim removed As Integer = mySig.UnlinkPpTraceabilityLinks(toRemove, errMsg)
        If errMsg <> "" Then
            SetStatus("Unlink failed, nothing changed: " & errMsg, False)
            Return
        End If
        For Each r As DataRow In links.Rows
            If Convert.ToString(r("Status")) = "Will unlink" Then
                r("Status") = "Unlinked"
                Logger.WriteEntry("PP relink - unlinked by " & currentUserName & ": serial " & r("PcbaSerialNumber").ToString() &
                                  ", trace " & r("TraceabilityNumber").ToString() & ", part " & r("ComponentPartNumber").ToString() &
                                  ", date code " & r("ManufacturerDateCode").ToString() &
                                  ", RunItemID " & r("RunItemID").ToString() & ", NewTraceLinkID " & r("NewTraceLinkID").ToString())
            End If
        Next
        SetStatus(removed & " link(s) unlinked." & If(notFound > 0, " " & notFound & " row(s) matched no link.", ""), True)
    End Sub

    ' Headers matched by name in any order. Every one of the four must be present, so a renamed column
    ' stops the upload instead of silently processing blank values.
    Private Function ReadUnlinkExcel(filepath As String) As List(Of String())
        Dim aliases As New Dictionary(Of String, Integer) From {
            {"TRACEABILITYNUMBER", 0}, {"TRACEABILITYNO", 0}, {"TRACEABILITY", 0},
            {"SERIALNUMBER", 1}, {"SERIALNO", 1}, {"PCBASERIALNUMBER", 1}, {"BOARDSLNO", 1}, {"SLNO", 1},
            {"COMPONENTPARTNUMBER", 2}, {"COMPONENTPARTNO", 2}, {"PARTNUMBER", 2}, {"CPN", 2},
            {"DATECODE", 3}, {"MANUFACTURERDATECODE", 3}}
        Dim result As New List(Of String())
        Using wb As New XLWorkbook(filepath)
            Dim ws = wb.Worksheets.First()
            Dim rows = ws.RowsUsed().ToList()
            If rows.Count = 0 Then Return result
            Dim colOf(3) As Integer
            For Each cell In rows(0).Cells()
                Dim key As String = New String(cell.Value.ToString().ToUpperInvariant().Where(AddressOf Char.IsLetterOrDigit).ToArray())
                If aliases.ContainsKey(key) AndAlso colOf(aliases(key)) = 0 Then colOf(aliases(key)) = cell.Address.ColumnNumber
            Next
            Dim names() As String = {"TraceabilityNumber", "SerialNumber", "ComponentPartNumber", "DateCode"}
            Dim missing = Enumerable.Range(0, 4).Where(Function(i) colOf(i) = 0).Select(Function(i) names(i)).ToList()
            If missing.Count > 0 Then Throw New Exception("Missing column(s): " & String.Join(", ", missing) & ". Expected headers: " & String.Join(", ", names))
            For i = 1 To rows.Count - 1
                Dim vals(3) As String
                For fieldIdx As Integer = 0 To 3
                    vals(fieldIdx) = rows(i).Cell(colOf(fieldIdx)).Value.ToString().Trim()
                Next
                If vals(0) = "" AndAlso vals(1) = "" Then Continue For
                If vals(0) = "" OrElse vals(1) = "" OrElse vals(3) = "" Then
                    Throw New Exception("Row " & rows(i).RowNumber() & ": TraceabilityNumber, SerialNumber and DateCode are required.")
                End If
                result.Add(vals)
            Next
        End Using
        Return result
    End Function

    Private Sub SetStatus(text As String, ok As Boolean)
        lblStatus.Text = text
        lblStatus.ForeColor = If(ok, Color.Green, Color.Red)
    End Sub

    Private Function ParseSerials() As List(Of String)
        Return txtSerials.Text.Split({Environment.NewLine, vbCr, vbLf}, StringSplitOptions.RemoveEmptyEntries) _
                                .Select(Function(s) s.Trim()).Where(Function(s) s <> "").Distinct().ToList()
    End Function

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        If txtTraceabilityNumber.Text.Trim() = "" OrElse txtComponentPartNumber.Text.Trim() = "" Then
            SetStatus("Enter Traceability Number and Component Part Number.", False)
            Return
        End If
        targetRunItemId = 0
        lblTarget.Text = "Target: (none)"
        dgvSerialPreview.DataSource = Nothing
        Dim dt As DataTable = mySig.GetPpRunItemsForTraceabilityAndPart(txtTraceabilityNumber.Text.Trim(), txtComponentPartNumber.Text.Trim())
        dgvRunItems.DataSource = dt
        SetStatus(dt.Rows.Count & " row(s) found.", True)
    End Sub

    Private Sub btnSetTarget_Click(sender As Object, e As EventArgs) Handles btnSetTarget.Click
        If dgvRunItems.CurrentRow Is Nothing Then Return
        targetRunItemId = CInt(dgvRunItems.CurrentRow.Cells("RunItemID").Value)
        lblTarget.Text = "Target: RunItemID " & targetRunItemId & "  (Lot " & dgvRunItems.CurrentRow.Cells("LotNumber").Value & ")"
        dgvSerialPreview.DataSource = Nothing
    End Sub

    Private Sub btnLoadLinkedSerials_Click(sender As Object, e As EventArgs) Handles btnLoadLinkedSerials.Click
        If dgvRunItems.CurrentRow Is Nothing Then
            SetStatus("Select a row in the grid first.", False)
            Return
        End If
        Dim runItemId As Integer = CInt(dgvRunItems.CurrentRow.Cells("RunItemID").Value)
        Dim dt As DataTable = mySig.GetSerialsLinkedToRunItem(runItemId)
        Dim serials As New List(Of String)
        For Each row As DataRow In dt.Rows
            serials.Add(row("PcbaSerialNumber").ToString())
        Next
        txtSerials.Text = String.Join(Environment.NewLine, serials)
        SetStatus(serials.Count & " serial(s) currently linked to RunItemID " & runItemId & ".", True)
    End Sub

    ' Builds the color-coded preview grid for whatever serials are currently in txtSerials.
    Private Function ShowLinkPreview() As List(Of String)
        Dim serials As List(Of String) = ParseSerials()
        If serials.Count = 0 Then
            SetStatus("Enter at least one serial number.", False)
            Return serials
        End If
        If targetRunItemId = 0 Then
            SetStatus("Select the correct component row first.", False)
            Return New List(Of String)
        End If

        Dim dt As DataTable = mySig.GetCurrentLinksForSerials(txtTraceabilityNumber.Text.Trim(), txtComponentPartNumber.Text.Trim(), serials)
        dt.Columns.Add("Status")
        For Each row As DataRow In dt.Rows
            If IsDBNull(row("RunItemID")) Then
                row("Status") = "Not linked - will be added"
            ElseIf CInt(row("RunItemID")) = targetRunItemId Then
                row("Status") = "Already linked to target - no change"
            Else
                row("Status") = "Linked to RunItemID " & row("RunItemID") & " (Lot " & row("LotNumber").ToString() & ") - will move"
            End If
        Next
        dgvSerialPreview.DataSource = dt

        For Each row As DataGridViewRow In dgvSerialPreview.Rows
            If row.IsNewRow Then Continue For
            Dim runItemCell = row.Cells("RunItemID").Value
            If runItemCell Is Nothing OrElse IsDBNull(runItemCell) Then
                row.DefaultCellStyle.BackColor = Color.LightBlue
            ElseIf CInt(runItemCell) = targetRunItemId Then
                row.DefaultCellStyle.BackColor = Color.LightGreen
            Else
                row.DefaultCellStyle.BackColor = Color.LightYellow
            End If
        Next

        Return serials
    End Function

    Private Sub btnCheckLinks_Click(sender As Object, e As EventArgs) Handles btnCheckLinks.Click
        Dim serials As List(Of String) = ShowLinkPreview()
        If serials.Count > 0 Then SetStatus(serials.Count & " serial(s) checked.", True)
    End Sub

    Private Sub btnRelink_Click(sender As Object, e As EventArgs) Handles btnRelink.Click
        If targetRunItemId = 0 Then
            SetStatus("Select the correct component row first.", False)
            Return
        End If

        Dim serials As List(Of String) = ParseSerials()
        If serials.Count = 0 Then
            SetStatus("Enter at least one serial number.", False)
            Return
        End If

        If MsgBox("Link " & serials.Count & " serial(s) to RunItemID " & targetRunItemId & "? Any existing link to a different row of this component will be removed.",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question) <> MsgBoxResult.Yes Then Return

        Dim errMsg As String = ""
        Dim processed As Integer = mySig.RelinkPpTraceabilitySerials(txtTraceabilityNumber.Text.Trim(), txtComponentPartNumber.Text.Trim(), targetRunItemId, serials, errMsg)
        If errMsg <> "" Then
            SetStatus("Relink failed: " & errMsg, False)
        Else
            SetStatus(processed & " serial(s) now linked to RunItemID " & targetRunItemId & ".", True)
        End If
    End Sub

    Private Sub btnUploadSerials_Click(sender As Object, e As EventArgs) Handles btnUploadSerials.Click
        If targetRunItemId = 0 Then
            SetStatus("Select the correct component row first.", False)
            Return
        End If

        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            If openFileDialog.ShowDialog() <> DialogResult.OK Then Return

            Dim serials As List(Of String)
            Try
                serials = ReadSerialsFromExcel(openFileDialog.FileName)
            Catch ex As Exception
                SetStatus("Could not read file: " & ex.Message, False)
                Return
            End Try

            If serials.Count = 0 Then
                SetStatus("No serial numbers found in the file.", False)
                Return
            End If

            txtSerials.Text = String.Join(Environment.NewLine, serials)
            ShowLinkPreview()

            If MsgBox("Link " & serials.Count & " serial(s) from this file to RunItemID " & targetRunItemId & "? Any existing link to a different row of this component will be removed.",
                      MsgBoxStyle.YesNo Or MsgBoxStyle.Question) <> MsgBoxResult.Yes Then Return

            Dim errMsg As String = ""
            Dim processed As Integer = mySig.RelinkPpTraceabilitySerials(txtTraceabilityNumber.Text.Trim(), txtComponentPartNumber.Text.Trim(), targetRunItemId, serials, errMsg)
            If errMsg <> "" Then
                SetStatus("Relink failed: " & errMsg, False)
            Else
                SetStatus(processed & " serial(s) from file now linked to RunItemID " & targetRunItemId & ".", True)
            End If
        End Using
    End Sub

    Private Sub btnBulkRelinkUpload_Click(sender As Object, e As EventArgs) Handles btnBulkRelinkUpload.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            If openFileDialog.ShowDialog() <> DialogResult.OK Then Return

            Dim uploadRows As DataTable
            Try
                uploadRows = ReadBulkRelinkExcel(openFileDialog.FileName)
            Catch ex As Exception
                SetStatus("Could not read file: " & ex.Message, False)
                Return
            End Try

            If uploadRows.Rows.Count = 0 Then
                SetStatus("No rows found in the file.", False)
                Return
            End If

            If MsgBox("Process " & uploadRows.Rows.Count & " row(s) from this file? Each serial is linked only if its Traceability Number already has a matching Part Number/Receipt/Lot/Date Code combination - otherwise it's skipped.",
                      MsgBoxStyle.YesNo Or MsgBoxStyle.Question) <> MsgBoxResult.Yes Then Return

            Dim errMsg As String = ""
            Dim results As DataTable = mySig.BulkRelinkPpTraceabilityFromCombinations(uploadRows, errMsg)
            If errMsg <> "" Then
                SetStatus("Bulk relink failed: " & errMsg, False)
                Return
            End If

            dgvSerialPreview.DataSource = results
            Dim linkedCount As Integer = results.AsEnumerable().Count(Function(r) r("Status").ToString().StartsWith("Linked"))
            SetStatus(linkedCount & " of " & results.Rows.Count & " row(s) linked. " & (results.Rows.Count - linkedCount) & " skipped (combination not found).", True)
        End Using
    End Sub

    ' Reads a multi-traceability bulk relink sheet: TraceabilityNumber, SerialNumber,
    ' ComponentPartNumber, IgaReceiptNumber, LotNumber, ManufacturerDateCode. Header matching is
    ' case/space-insensitive, same convention as ReadSerialsFromExcel.
    Private Function ReadBulkRelinkExcel(filepath As String) As DataTable
        Dim dt As New DataTable()
        For Each colName In New String() {"TraceabilityNumber", "SerialNumber", "ComponentPartNumber", "IgaReceiptNumber", "LotNumber", "ManufacturerDateCode"}
            dt.Columns.Add(colName)
        Next

        Dim aliases As New Dictionary(Of String, String) From {
            {"TRACEABILITYNUMBER", "TraceabilityNumber"},
            {"TRACENUMBER", "TraceabilityNumber"},
            {"SERIALNUMBER", "SerialNumber"},
            {"PCBASERIALNUMBER", "SerialNumber"},
            {"COMPONENTPARTNUMBER", "ComponentPartNumber"},
            {"PARTNUMBER", "ComponentPartNumber"},
            {"IGARECEIPTNUMBER", "IgaReceiptNumber"},
            {"RECEIPTNUMBER", "IgaReceiptNumber"},
            {"IGANUMBER", "IgaReceiptNumber"},
            {"LOTNUMBER", "LotNumber"},
            {"MANUFACTURERDATECODE", "ManufacturerDateCode"},
            {"DATECODE", "ManufacturerDateCode"},
            {"MFRDATECODE", "ManufacturerDateCode"}
        }

        Using workbook As New XLWorkbook(filepath)
            Dim worksheet = workbook.Worksheets.First()
            Dim headerRow = worksheet.FirstRowUsed()
            Dim rows = worksheet.RowsUsed().ToList()

            Dim colMap As New Dictionary(Of Integer, String)
            For Each cell In headerRow.Cells()
                Dim key As String = New String(cell.Value.ToString().ToUpperInvariant().Where(AddressOf Char.IsLetterOrDigit).ToArray())
                If aliases.ContainsKey(key) Then
                    colMap(cell.Address.ColumnNumber) = aliases(key)
                End If
            Next

            For i = 1 To rows.Count - 1
                Dim dataRow = rows(i)
                Dim newRow = dt.NewRow()
                For Each kvp In colMap
                    newRow(kvp.Value) = dataRow.Cell(kvp.Key).Value.ToString().Trim()
                Next
                dt.Rows.Add(newRow)
            Next
        End Using

        Return dt
    End Function

    ' Reads every non-blank cell in the first used column of the first worksheet as a serial
    ' number. Skips a first cell that looks like a header (e.g. "Serial Number") so the file
    ' doesn't need to be free of headers before uploading.
    Private Function ReadSerialsFromExcel(filepath As String) As List(Of String)
        Dim serials As New List(Of String)
        Dim headerAliases As New HashSet(Of String) From {"SERIALNUMBER", "SERIALNO", "SLNO", "PCBASERIALNUMBER"}

        Using workbook As New XLWorkbook(filepath)
            Dim worksheet = workbook.Worksheets.First()
            Dim usedCells = worksheet.Column(1).CellsUsed().ToList()

            For Each cell In usedCells
                Dim val As String = cell.Value.ToString().Trim()
                If val = "" Then Continue For
                Dim normalized As String = New String(val.ToUpperInvariant().Where(AddressOf Char.IsLetterOrDigit).ToArray())
                If headerAliases.Contains(normalized) Then Continue For
                serials.Add(val)
            Next
        End Using

        Return serials.Distinct().ToList()
    End Function

End Class
