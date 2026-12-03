Imports System.Net
Imports System.Net.Sockets
Imports System.Text
Imports System.Threading
Imports System.Windows.Controls
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class FrmPpRunSerialNbLinkNew
    Dim mySig As New SigmaDataHandler
    Private listenerSocket As Socket
    Private clientSocket As Socket
    Private listenerThread As Thread
    Dim pcbaSerialNumbersSet As New HashSet(Of String)
    Dim linkstarttime As DateTime = Now
    Dim linkendtime As DateTime = Now
    Public serialnumbersforapanelnumber As New Dictionary(Of Long, List(Of String))
    ' Voice alert for exhausted / low components (calls operator to change reel)
    Private speaker As New System.Speech.Synthesis.SpeechSynthesizer
    Private announcedLowComponents As New HashSet(Of String)
    ' Linking balance gate ('PpLinkBalanceGate'): looked up once per run, not per scan.
    Private linkBalanceGateByRun As New Dictionary(Of Long, Boolean)
    Private linkBalanceBlocked As Boolean = False
    ' A live reel is listed once it is at/below 10% of loaded qty or has this many boards left or fewer.
    Private Const ReelLowBoards As Integer = 20
    Private reelStatus As DataTable
    Private Sub FrmPpRunSerialNbLinkNew_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()
        'Keep the AOI gate's recent-link pool trimmed. Once per session, bounded inside the proc.
        mySig.PurgeTraceabilityLinkPool()
        Me.KeyPreview = True 'enable key preview to handle CTRL-C and CTRL-V
        Me.chkScanPcbaSlNb.Checked = False
        Me.AutoScroll = True
        setupVoice()
        ExceedComponentsDataGridView.DataSource = Nothing
        ExceedComponentsDataGridView.Columns.Clear()
        ExceedComponentsDataGridView.AutoGenerateColumns = True
        Lblexceedqty.Text = "REELS TO CHANGE - most urgent first"
        msgListBox.HorizontalScrollbar = True
        addReduceBalanceButton()

        If RunIDTextBox.TextLength > 0 Then
            Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs, CInt(TraceabilityNumberTextBox.Text))
        End If
    End Sub

    Private Sub FrmPpRunSerialNbLinkNew_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
        Try
            speaker.SpeakAsyncCancelAll()
            speaker.Dispose()
        Catch
        End Try
    End Sub

    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtScanStr.TextLength > 0 Then

                If mySig.isLoadingVerificationCompleted(CLng(TraceabilityNumberTextBox.Text)) = False Then
                    addMessage("Loading verification not completed for this traceability number")
                    txtScanStr.Text = ""
                    txtScanStr.Focus()
                    Exit Sub
                End If

                txtScanStr.Text = UCase(txtScanStr.Text)
                If chkScanPanelNb.Checked = True Then
                    If Not IsNumeric(txtScanStr.Text.Replace("-T", "").Replace("-B", "")) Then
                        addMessage(txtScanStr.Text & " is not a valid panel number")
                        txtScanStr.Text = ""
                        Exit Sub
                    End If
                    Dim panelNb As Long = CLng(txtScanStr.Text.Replace("-T", "").Replace("-B", ""))
                    If Not serialnumbersforapanelnumber.ContainsKey(panelNb) Then
                        Exit Sub
                    End If
                    Dim slNbsList As List(Of String) = serialnumbersforapanelnumber(panelNb)

                    linkBalanceBlocked = False
                    For i = 0 To slNbsList.Count - 1
                        markTraceability(slNbsList(i))
                        If linkBalanceBlocked Then Exit For 'the rest of the panel would hit the same empty reel
                    Next
                Else
                    If validatewonbandpartnb(txtScanStr.Text) Then
                        markTraceability(txtScanStr.Text)
                    End If


                End If
                txtScanStr.Text = ""
                txtBoardRemarks.Text = ""
                Dim toChange As String = RefreshReelStatus()
                If toChange <> "" Then addMessage("Reels to change: " & toChange)
                announceExhaustedComponents()
            End If
        End If
    End Sub

#Region "Reduce reel balance (droppings)"
    ' Parts lost on the line (droppings, pick-up rejects, splice loss) are never charged by linking,
    ' so the recorded balance stays higher than the reel. The operator can only REDUCE a live reel's
    ' balance - never increase it. The rules (qty > 0, reason, live reel, not below 0) and the audit
    ' row live in eSig_ReducePpRunItemBalance, so they hold whatever the screen does.
    ' Added in code next to the reel list label, positioned relative to it (not hardcoded): a control
    ' added at runtime does not get the form's AutoScaleMode scaling.
    Private WithEvents btnReduceReelBalance As System.Windows.Forms.Button

    Private Sub addReduceBalanceButton()
        btnReduceReelBalance = New System.Windows.Forms.Button()
        btnReduceReelBalance.Text = "Reduce Reel Balance (droppings)"
        btnReduceReelBalance.AutoSize = True
        btnReduceReelBalance.BackColor = Color.White
        btnReduceReelBalance.Location = New Point(Lblexceedqty.Right + 20, Lblexceedqty.Top - 2)
        Me.Controls.Add(btnReduceReelBalance)
        btnReduceReelBalance.BringToFront()
    End Sub

    Private Sub btnReduceReelBalance_Click(sender As Object, e As EventArgs) Handles btnReduceReelBalance.Click
        If RunIDTextBox.TextLength = 0 Then
            MsgBox("Load a traceability number first.", MsgBoxStyle.Information)
            Return
        End If
        Dim runId As Long = CLng(RunIDTextBox.Text)
        Dim reels As DataTable = mySig.GetLiveReelsForRun(runId)
        If reels Is Nothing OrElse reels.Rows.Count = 0 Then
            MsgBox("No live reels found for this traceability number.", MsgBoxStyle.Information)
            Return
        End If

        Using dlg As New System.Windows.Forms.Form()
            dlg.Text = "Reduce Reel Balance - Traceability " & TraceabilityNumberTextBox.Text
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.Size = New Size(760, 560)
            dlg.MinimizeBox = False
            dlg.MaximizeBox = False
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog

            Dim lblInfo As New System.Windows.Forms.Label()
            lblInfo.Text = "Select the reel, enter the quantity lost (droppings / rejects) and the reason." & vbCrLf &
                           "The balance can only be REDUCED, never increased, and not below 0."
            lblInfo.Location = New Point(12, 10)
            lblInfo.Size = New Size(720, 36)

            Dim grid As New System.Windows.Forms.DataGridView()
            grid.Location = New Point(12, 50)
            grid.Size = New Size(720, 330)
            grid.ReadOnly = True
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.MultiSelect = False
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            grid.RowHeadersVisible = False
            grid.DataSource = reels

            Dim lblQty As New System.Windows.Forms.Label()
            lblQty.Text = "Quantity to reduce:"
            lblQty.Location = New Point(12, 395)
            lblQty.AutoSize = True
            Dim numQty As New System.Windows.Forms.NumericUpDown()
            numQty.Location = New Point(140, 392)
            numQty.Width = 100
            numQty.Minimum = 1
            numQty.Maximum = 1

            Dim lblReason As New System.Windows.Forms.Label()
            lblReason.Text = "Reason:"
            lblReason.Location = New Point(12, 430)
            lblReason.AutoSize = True
            Dim txtReason As New System.Windows.Forms.TextBox()
            txtReason.Location = New Point(140, 427)
            txtReason.Width = 592
            txtReason.MaxLength = 500

            Dim btnOk As New System.Windows.Forms.Button()
            btnOk.Text = "Reduce Balance"
            btnOk.Location = New Point(500, 470)
            btnOk.Size = New Size(120, 30)
            Dim btnCancel As New System.Windows.Forms.Button()
            btnCancel.Text = "Cancel"
            btnCancel.Location = New Point(632, 470)
            btnCancel.Size = New Size(100, 30)
            btnCancel.DialogResult = DialogResult.Cancel
            dlg.CancelButton = btnCancel

            ' The max follows the selected reel's balance, so the operator cannot ask for more than it holds.
            Dim syncMax As Action =
                Sub()
                    Dim bal As Integer = 0
                    If grid.CurrentRow IsNot Nothing Then bal = CInt(grid.CurrentRow.Cells("Balance").Value)
                    btnOk.Enabled = bal > 0
                    numQty.Maximum = Math.Max(bal, 1)
                End Sub
            AddHandler grid.DataBindingComplete,
                Sub()
                    If grid.Columns.Contains("RunItemID") Then grid.Columns("RunItemID").Visible = False
                    syncMax()
                End Sub
            AddHandler grid.SelectionChanged, Sub() syncMax()

            AddHandler btnOk.Click,
                Sub()
                    If grid.CurrentRow Is Nothing Then Return
                    If txtReason.Text.Trim().Length = 0 Then
                        MsgBox("Enter the reason for reducing the balance.", MsgBoxStyle.Exclamation)
                        txtReason.Focus()
                        Return
                    End If
                    Dim runItemId As Integer = CInt(grid.CurrentRow.Cells("RunItemID").Value)
                    Dim feeder As String = Convert.ToString(grid.CurrentRow.Cells("Feeder").Value)
                    Dim part As String = Convert.ToString(grid.CurrentRow.Cells("Part Number").Value)
                    Dim bal As Integer = CInt(grid.CurrentRow.Cells("Balance").Value)
                    Dim qty As Integer = CInt(numQty.Value)
                    If MsgBox("Reduce feeder " & feeder & " / " & part & " by " & qty & "?" & vbCrLf & vbCrLf &
                              "Balance " & bal & "  ->  " & (bal - qty) & vbCrLf & vbCrLf &
                              "This cannot be undone from this screen.",
                              MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm") <> MsgBoxResult.Yes Then Return

                    Dim newBal As Integer = 0
                    Dim err As String = ""
                    If mySig.ReducePpRunItemBalance(runItemId, qty, txtReason.Text.Trim(), newBal, err) Then
                        addMessage("Balance reduced: feeder " & feeder & " / " & part & " " & bal & " -> " & newBal &
                                   " (" & qty & " lost: " & txtReason.Text.Trim() & ")")
                        dlg.DialogResult = DialogResult.OK
                        dlg.Close()
                    Else
                        MsgBox(err, MsgBoxStyle.Exclamation)
                        ' Balance may have moved (a board was linked meanwhile) - reload the true values.
                        Dim fresh As DataTable = mySig.GetLiveReelsForRun(runId)
                        If fresh IsNot Nothing Then grid.DataSource = fresh
                    End If
                End Sub

            dlg.Controls.AddRange(New System.Windows.Forms.Control() {lblInfo, grid, lblQty, numQty, lblReason, txtReason, btnOk, btnCancel})
            dlg.ShowDialog(Me)
        End Using

        ' Reflect the new balance in the reel list / red screen straight away.
        Dim toChange As String = RefreshReelStatus()
        If toChange <> "" Then addMessage("Reels to change: " & toChange)
        announceExhaustedComponents()
        txtScanStr.Focus()
    End Sub
#End Region

    ' Rebinds the reel list and sets the red screen; returns the reels needing operator action as one line ("" = none).
    Private Function RefreshReelStatus() As String
        If RunIDTextBox.TextLength = 0 Then Return ""
        Dim runId As Long = CLng(RunIDTextBox.Text)
        Dim dt As DataTable = mySig.GetReelChangeStatus(runId, ReelLowBoards, mySig.IsPcbBatchLinkEnabledForRun(runId))
        If dt Is Nothing Then Return ""
        reelStatus = dt

        Dim grid As DataGridView = ExceedComponentsDataGridView
        grid.DataSource = reelStatus
        If grid.Columns.Contains("Priority") Then grid.Columns("Priority").Visible = False
        If grid.Columns.Contains("Action") Then grid.Columns("Action").FillWeight = 300

        Dim needAction As New List(Of String)
        For Each r As DataRow In reelStatus.Rows
            If CInt(r("Priority")) < 4 Then
                needAction.Add("Feeder " & Convert.ToString(r("Feeder")) & " / " & Convert.ToString(r("Part Number")) & ": " & Convert.ToString(r("Action")))
            End If
        Next
        Me.BackColor = If(needAction.Count > 0, Color.Tomato, DefaultBackColor)
        Return String.Join(" | ", needAction.ToArray())
    End Function

    Private Sub ExceedComponentsDataGridView_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles ExceedComponentsDataGridView.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim item As DataRowView = TryCast(ExceedComponentsDataGridView.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If item Is Nothing Then Return
        Dim back As Color
        Dim fore As Color = Color.Black
        Select Case CInt(item("Priority"))
            Case 1
                back = Color.Red
                fore = Color.White
            Case 2
                back = Color.Orange
            Case 3
                back = Color.Yellow
            Case Else
                back = Color.LightGreen
        End Select
        e.CellStyle.BackColor = back
        e.CellStyle.ForeColor = fore
        e.CellStyle.SelectionBackColor = back
        e.CellStyle.SelectionForeColor = fore
    End Sub

    ' Speaks out feeders that need operator action (red / orange / yellow rows of the reel list - a verified
    ' advance reel swaps in by itself and is not announced) so the operator changes the reel without watching the screen.
    ' Announces only the feeder location (side + track) - natural for TTS, no robotic part numbers.
    ' Each feeder is announced once; it re-announces if it leaves and re-enters the list (reel changed).
    ' Multiple newly-low feeders are combined into one natural sentence: "feeders A, B and C are running low".
    Private Sub announceExhaustedComponents()
        Try
            Dim currentLow As New HashSet(Of String)
            Dim emptyFeeders As New List(Of String)
            Dim lowFeeders As New List(Of String)
            Dim newLowCpns As New List(Of String) 'low-warning feeders to mark announced only if we actually speak

            If reelStatus Is Nothing Then Return
            For Each row As DataRow In reelStatus.Rows
                Dim priority As Integer = CInt(row("Priority"))
                If priority >= 4 Then Continue For
                Dim key As String = Convert.ToString(row("Feeder")).Trim() & "|" & Convert.ToString(row("Part Number")).Trim()
                currentLow.Add(key)

                Dim label As String = feederLabel(Convert.ToString(row("Feeder")))
                If label.Length = 0 Then Continue For 'cannot locate the feeder - nothing useful to say

                If priority = 1 Then
                    ' No balance for the next board - re-announce EVERY scan until the reel is registered.
                    emptyFeeders.Add(label)
                ElseIf Not announcedLowComponents.Contains(key) Then
                    ' Early "running low" heads-up - announce once.
                    lowFeeders.Add(label)
                    newLowCpns.Add(key)
                End If
            Next

            ' Allow a feeder to alert again later if it leaves the low list (reel registered, balance reset)
            announcedLowComponents.RemoveWhere(Function(c) Not currentLow.Contains(c))

            Dim parts As New List(Of String)
            If emptyFeeders.Count > 0 Then parts.Add(joinFeeders(emptyFeeders) & If(emptyFeeders.Count = 1, " is empty", " are empty"))
            If lowFeeders.Count > 0 Then parts.Add(joinFeeders(lowFeeders) & If(lowFeeders.Count = 1, " is running low", " are running low"))

            If parts.Count > 0 Then
                ' Don't interrupt an in-progress alert (rapid scans) - let it finish, then it re-fires next scan.
                If speaker.State = System.Speech.Synthesis.SynthesizerState.Ready Then
                    ' Prefix the SMT line (the whole run belongs to one line) so the right operator reacts
                    ' when several machines sit side-by-side in parallel.
                    Dim linePrefix As String = ""
                    If SmtLineTextBox.Text.Trim().Length > 0 Then linePrefix = "Line " & SmtLineTextBox.Text.Trim() & ". "
                    Dim msg As String = "Attention. " & linePrefix & String.Join(". ", parts) & ". Please change the reel."
                    speaker.SpeakAsync(msg)
                    ' Mark low-warnings announced only now that they were actually spoken
                    For Each c As String In newLowCpns
                        announcedLowComponents.Add(c)
                    Next
                End If
            End If
        Catch ex As Exception
            ' Voice alert must never break the linking flow
            Logger.WriteEntry("Voice alert error: " & ex.Message)
        End Try
    End Sub

    ' Joins feeder labels into a natural list: 1 -> "feeder 6", 2 -> "feeder 6 and feeder 53",
    ' 3+ -> "feeder 6, feeder 53 and feeder 12".
    Private Function joinFeeders(ByVal items As List(Of String)) As String
        If items.Count = 0 Then Return ""
        If items.Count = 1 Then Return items(0)
        If items.Count = 2 Then Return items(0) & " and " & items(1)
        Dim head As String = String.Join(", ", items.GetRange(0, items.Count - 1).ToArray())
        Return head & " and " & items(items.Count - 1)
    End Function

    ' Builds a natural feeder locator that works for EVERY machine/format in production:
    '   - SIPLACE family ("$X..$L2$T006", "$MID..$L1059", "$X..$L2001", "$MID..$L2") -> "left feeder 6"
    '     side: $L1 = right, $L2 = left;  track: digits after $T, else digits right after the side char.
    '   - any other / manual feeder label ("1- 10-CP 2", "01-01-12") -> spoken as-is ("feeder 1- 10-CP 2").
    ' Returns "" ONLY for blank / placeholder ("0") values, so a real feeder is never skipped (the old
    ' parser returned "" for ~98% of positions, which is why the voice was silent in production).
    Private Function feederLabel(ByVal feederPos As String) As String
        Dim p As String = feederPos.Trim()
        If p.Length = 0 Then Return ""

        Dim li As Integer = p.IndexOf("$L")
        If li >= 0 AndAlso li + 2 < p.Length Then
            Dim sc As Char = p(li + 2)
            Dim side As String = ""
            If sc = "1"c Then
                side = "right"
            ElseIf sc = "2"c Then
                side = "left"
            End If
            Dim track As String = ""
            Dim ti As Integer = p.IndexOf("$T", li)
            If ti >= 0 Then
                track = digitsAt(p, ti + 2)
            Else
                track = digitsAt(p, li + 3) 'digits right after "$L" + the side digit
            End If
            Dim loc As String = side
            If track.Length > 0 Then
                loc = Trim(loc & " feeder " & track)
            ElseIf loc.Length > 0 Then
                loc = loc & " side"
            End If
            If loc.Length > 0 Then Return loc
        End If

        ' Free-form / manual feeder label - speak it as-is (operators recognise their own slot label).
        Dim raw As String = p.Replace("$", " ").Replace("_", " ")
        Do While raw.Contains("  ")
            raw = raw.Replace("  ", " ")
        Loop
        raw = raw.Trim()
        If raw.Length = 0 OrElse raw = "0" Then Return ""
        Return "feeder " & raw
    End Function

    ' Reads consecutive digits from s starting at startIdx, trimming leading zeros ("006" -> "6").
    Private Function digitsAt(ByVal s As String, ByVal startIdx As Integer) As String
        Dim d As String = ""
        Dim i As Integer = startIdx
        Do While i < s.Length AndAlso Char.IsDigit(s(i))
            d &= s(i)
            i += 1
        Loop
        If d.Length = 0 Then Return ""
        Return CInt(d).ToString() 'trim leading zeros
    End Function
    Public Function validatewonbandpartnb(ScannedStr As String) As Boolean

        If mySig.getWorkOrderNbForASerialNb(ScannedStr) <> Me.WorkOrderNumberMaskedTextBox.Text Then
            addMessage("Serial no. " & ScannedStr & " does not belong to " & Me.WorkOrderNumberMaskedTextBox.Text)
            txtScanStr.Text = ""
            txtScanStr.Focus()
            Return False
        End If
        Return True
    End Function

    ' "" = OK to link. Otherwise the text for the stop pop-up, naming every reel that cannot supply
    ' this board. Gate off for the product, or the check could not run -> "" (never halt the line
    ' over a lookup failure; the AOI gate re-checks for a negative balance downstream).
    Private Function linkBalanceBlockReason(ByVal runId As Long, ByVal pcbBatchLink As Boolean) As String
        If Not linkBalanceGateByRun.ContainsKey(runId) Then
            linkBalanceGateByRun(runId) = mySig.IsPpLinkBalanceGateEnabledForRun(runId)
        End If
        If Not linkBalanceGateByRun(runId) Then Return ""

        Dim reasons As New List(Of String)

        ' One serial, one PCB date code. Not needed on a PCB-batch-linked run: there the legacy
        ' rows are left out of the fan-out altogether and each board gets exactly its batch row.
        If Not pcbBatchLink Then
            Dim multiPcb As List(Of String) = mySig.GetPcbPartsWithMultipleLiveRows(runId)
            If multiPcb IsNot Nothing AndAlso multiPcb.Count > 0 Then
                reasons.Add("More than one PCB date code is open at the same time - every board linked now " &
                            "would get ALL of them:" & vbCrLf & vbCrLf & "  " & String.Join(vbCrLf & "  ", multiPcb) &
                            vbCrLf & vbCrLf & "Contact IT / Quality to close the extra PCB rows in traceability.")
            End If
        End If

        ' A verified Advance Reel Change waiting behind an empty reel is swapped in first, so this
        ' board is charged to the new reel. Without this, an advance reel verified after the old one
        ' ran out never swaps in (the swap trigger needs an update this stop would prevent).
        Dim swapped As Integer = mySig.ApplyVerifiedAdvanceReels(runId)
        If swapped > 0 Then
            addMessage(swapped & " advance reel(s) swapped in - exhausted reel(s) replaced.")
            RefreshReelStatus()
        End If

        Dim shortRows As DataTable = mySig.GetFeedersShortForNextBoard(runId, pcbBatchLink)
        If shortRows IsNot Nothing AndAlso shortRows.Rows.Count > 0 Then
            Dim lines As New StringBuilder()
            For Each r As DataRow In shortRows.Rows
                lines.AppendLine("  Feeder " & Convert.ToString(r("FeederPosition")) &
                                 "   Part " & Convert.ToString(r("ComponentPartNumber")) &
                                 "   Balance " & Convert.ToString(r("BalanceQty")) &
                                 "  (needs " & Convert.ToString(r("QtyPerBoard")) & " per board)")
            Next
            reasons.Add("Component balance is not enough for this board. Linking it would make the balance negative:" &
                        vbCrLf & vbCrLf & lines.ToString() & vbCrLf &
                        "Register the reel change in the traceability form (or complete the Advance Reel Change " &
                        "verification for this feeder - it then swaps in automatically), then scan the board again.")
        End If

        Return String.Join(vbCrLf & vbCrLf, reasons.ToArray())
    End Function

    Private Sub markTraceability(ByVal ScannedStr As String)

        If Me.chkScanPcbaSlNb.Checked = True Or Me.chkScanPanelNb.Checked = True Then
            linkstarttime = Now
            If CInt(Me.WorkOrderQtyTextBox.Text) = pcbaSerialNumbersSet.Count Then
                MsgBox("Linked serial numbers quantity cannot exceed Workorder quantity", MsgBoxStyle.Information)
                Exit Sub
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            Dim dgvLink As DataGridView = Me.PP_TraceabilityLinkNewSerialNbsDataGridView
            dgvLink.Focus()
            Dim linkedSerialNbsCount As Integer = dgvLink.RowCount - 1

            'Check if the serial number is already linked

            If pcbaSerialNumbersSet.Contains(ScannedStr) Then
                addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number")
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If

            ' Two stations link the same boards: the conveyor auto-scanner, and the catch-up station
            ' before AOI that scans every board. The set above only holds what THIS PC loaded, so ask
            ' the DB too (one seek on UX_PP_TLNSN_TraceNb_Serial). Must run before the balance stop:
            ' a board already linked by the other station is done, not "blocked by an empty reel".
            ' A lookup error returns 0 and falls through - the DB trigger/unique key still refuses a
            ' second header row.
            If mySig.getTraceIDForSlnb(CLng(TraceabilityNumberTextBox.Text), ScannedStr) > 0 Then
                pcbaSerialNumbersSet.Add(ScannedStr)
                addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number (by another station) - nothing to do")
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If

            Dim pcbBatchLink As Boolean = mySig.IsPcbBatchLinkEnabledForRun(CLng(RunIDTextBox.Text))

            ' Negative balance is not allowed: if any live reel cannot supply this board, stop BEFORE
            ' anything is linked. Linking anyway is what drives a reel negative - the board gets a
            ' record for a reel that was already used up, i.e. its real reel was never registered.
            Dim balanceStop As String = linkBalanceBlockReason(CLng(RunIDTextBox.Text), pcbBatchLink)
            If balanceStop <> "" Then
                linkBalanceBlocked = True
                addMessage("Linking STOPPED for " & ScannedStr & " - see the pop-up.")
                MsgBox("Serial " & ScannedStr & " NOT linked." & vbCrLf & vbCrLf & balanceStop, MsgBoxStyle.Critical, "Linking stopped")
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If

            ' PCB batch traceability: link this board to the bare-PCB batch it was actually baked
            ' in, resolved from its own 'PCB BAKING IN' record. The boards are shuffled after
            ' baking, so scan order here says nothing about the PCB - only that record does.
            ' Runs BEFORE the blanket fan-out so a board with no bake-in record is rejected
            ' without leaving a half-linked serial behind.
            If pcbBatchLink Then
                Dim pcbErr As String = ""
                If Not mySig.LinkPcbBatchForSerial(ScannedStr, CLng(RunIDTextBox.Text), pcbErr) Then
                    addMessage(pcbErr)
                    MsgBox(pcbErr, MsgBoxStyle.Exclamation)
                    txtScanStr.Text = ""
                    txtScanStr.Focus()
                    Exit Sub
                End If
            End If

            ' A failure here must be visible. Previously this Exit Sub'd silently, which is what let
            ' a half-linked board pass for a scan that never registered.
            Dim linkErr As String = ""
            ' pcbBatchLink also keeps a leftover legacy 'PCB' pseudo-row out of the fan-out - one
            ' serial, one PCB date code.
            If mySig.getRunitemsandlinkSerialNo(ScannedStr, CLng(RunIDTextBox.Text), linkErr, pcbBatchLink) = False Then
                addMessage(linkErr)
                MsgBox(linkErr, MsgBoxStyle.Critical)
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If

            dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount)
            dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount).Value = Me.TraceabilityNumberTextBox.Text
            dgvLink("PcbaSerialNumber", linkedSerialNbsCount).Value = ScannedStr
            dgvLink("LinkDgvOperator", linkedSerialNbsCount).Value = currentUserName
            dgvLink("LinkedDate", linkedSerialNbsCount).Value = mySig.GetSysDate()
            ' DateTime.Now
            pcbaSerialNumbersSet.Add(ScannedStr)

            Me.PP_TraceabilityLinkNewSerialNbsBindingSource.EndEdit()
            dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", dgvLink.RowCount - 1)
            Try
                Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Update(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs)
            Catch ex As System.Data.SqlClient.SqlException When ex.Number = 2627 OrElse ex.Number = 2601
                ' The other station saved this board in the same instant (UX_PP_TLNSN_TraceNb_Serial).
                ' Its component links are the same rows (skip-if-exists), so nothing is half-linked.
                ' Drop the pending grid row, or every later save on this PC would retry it and fail.
                Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs.RejectChanges()
                addMessage("Serial no. " & ScannedStr & " was linked by another station at the same moment - nothing to do")
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End Try
            LabelLinkedQty.Text = pcbaSerialNumbersSet.Count
            linkendtime = Now
            If txtBoardRemarks.Text <> "" Then
                Dim traceid = mySig.getTraceIDForSlnb(TraceabilityNumberTextBox.Text, ScannedStr)
                If traceid > 0 Then
                    mySig.appendpplinkremarks(traceid, txtBoardRemarks.Text)
                End If
            End If

            'Auto stage-out for 'COMPONENT ASSEMBLY AND SOLDERING' stage for Rafael products - 28/12/2016
            If mySig.getWipStageForASerialNb(ScannedStr).Contains("COMPONENT ASSEMBLY AND SOLDERING") Then
                Dim woOpSlNbId As Long = mySig.autoStageOutgetWoOpSerialNbIdForASerialNb(ScannedStr)
                If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
                    mySig.appendWoOpSerialNb(mySig.autoStageOutgetWoOpIdForASerialNb(ScannedStr), ScannedStr, "P", "")
                    Dim currentStageGroup As String = ""
                    Dim currentStage As String = mySig.getCurrentStageForASerialNb(mySig.getWorkOrderIdForASerialNb(ScannedStr), ScannedStr, currentStageGroup)
                    If currentStage = "" Then
                        currentStage = "Closed"
                        currentStageGroup = "Closed"
                    End If
                    mySig.updateWipStageForASerialNb(ScannedStr, currentStage, currentStageGroup)
                    Logger.WriteEntry("Auto stage-out done for stage 'COMPONENT ASSEMBLY AND SOLDERING'. Serial No. " & ScannedStr)
                End If

            End If
            '--------End of  auto stage-out
            Dim timetook = DateDiff(DateInterval.Second, linkstarttime, linkendtime)
            If timetook > 0 Then
                Label6.Text = "last linking took " & timetook * 1000 & " milliseconds"
            End If
            txtScanStr.Focus()
                Exit Sub
            End If
    End Sub

    Private Sub FrmPpRun_MouseWheel(sender As Object, e As MouseEventArgs) Handles Me.MouseWheel
        If e.Delta > 0 Then
            Me.PP_RunBindingSource.MovePrevious()
        Else
            Me.PP_RunBindingSource.MoveNext()
        End If
    End Sub

    Private Sub chkScanPcbaSlNb_CheckedChanged(sender As Object, e As EventArgs) Handles chkScanPcbaSlNb.CheckedChanged
        chkScanPanelNb.CheckState = CheckState.Unchecked
    End Sub

    Private Sub chkScanPanelNb_CheckedChanged(sender As Object, e As EventArgs) Handles chkScanPanelNb.CheckedChanged
        chkScanPcbaSlNb.CheckState = CheckState.Unchecked
    End Sub

    Private Sub addMessage(ByVal messageTxt As String)
        msgListBox.Items.Add(Now & " - " & messageTxt)
        msgListBox.SelectedIndex = (msgListBox.Items.Count) - 1 'show the last info in the list
    End Sub

    ' Selects a female voice for the alerts. Prefers Indian English, then US/UK female voices that are
    ' commonly installed; falls back to any female voice, and finally to the system default if none exist.
    Private Sub setupVoice()
        Try
            speaker.Volume = 100
            Dim preferred() As String = {"Microsoft Heera Desktop", "Microsoft Heera", "Microsoft Zira Desktop", "Microsoft Zira",
                                         "Microsoft Hazel Desktop", "Microsoft Hazel", "Microsoft Susan"}
            Dim installed As New List(Of String)
            For Each v In speaker.GetInstalledVoices()
                If v.Enabled Then installed.Add(v.VoiceInfo.Name)
            Next
            For Each name As String In preferred
                If installed.Contains(name) Then
                    speaker.SelectVoice(name)
                    Return
                End If
            Next
            speaker.SelectVoiceByHints(System.Speech.Synthesis.VoiceGender.Female) 'any installed female voice
        Catch ex As Exception
            ' keep the system default voice if a female voice cannot be selected
            Logger.WriteEntry("Voice selection error: " & ex.Message)
        End Try
    End Sub

    Private Sub txtTraceNbFilter_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTraceNbFilter.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.DataSetPp.PP_Run.Clear()
            Me.DataSetPp.PP_TraceabilityLink.Clear()

            If txtTraceNbFilter.TextLength = 0 Then Exit Sub
            Dim PCBAPartnumber = mySig.getPCBPartnumberforTrsacebility(CLng(txtTraceNbFilter.Text))

            If PCBAPartnumber.Contains("R01") Then
                If mySig.isr01TraceabilityCompleted((txtTraceNbFilter.Text).ToString()) = False Then 'Control implemented to block serial number linking if traceability is not completed - 2.0.0.59 - 12/05/2017
                    MsgBox("Traceability not completed for this traceability number", MsgBoxStyle.Information)
                    txtTraceNbFilter.Text = ""
                    Exit Sub
                End If
            End If

            If mySig.isTraceabilityCompleted(CLng(txtTraceNbFilter.Text)) = False Then 'Control implemented to block serial number linking if traceability is not completed - 2.0.0.59 - 12/05/2017
                MsgBox("Traceability not completed for this traceability number", MsgBoxStyle.Information)
                txtTraceNbFilter.Text = ""
                Exit Sub
            End If

            Me.PP_RunTableAdapter.Fill(Me.DataSetPp.PP_Run)
            Application.DoEvents()
            Dim bs As BindingSource = Me.PP_RunBindingSource
            If txtTraceNbFilter.TextLength = 0 Then
                bs.RemoveFilter()
            Else
                If IsNumeric(Me.txtTraceNbFilter.Text) Then
                    bs.Filter = "TraceabilityNumber = " & Me.txtTraceNbFilter.Text
                End If
            End If
            Application.DoEvents()

            If RunIDTextBox.TextLength > 0 Then
                Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs, CInt(TraceabilityNumberTextBox.Text))
                Dim toChange As String = RefreshReelStatus()
                If toChange <> "" Then addMessage("Reels to change: " & toChange)
                announcedLowComponents.Clear() 'reset voice-alert state for the newly loaded traceability
                chkScanPcbaSlNb.Checked = False
                chkScanPanelNb.Checked = False
                Application.DoEvents()

                LabelLinkedQty.Text = PP_TraceabilityLinkNewSerialNbsDataGridView.RowCount - 1
            End If
            pcbaSerialNumbersSet.Clear()

            For Each row As DataGridViewRow In PP_TraceabilityLinkNewSerialNbsDataGridView.Rows
                If Not row.IsNewRow Then
                    Dim value = row.Cells("PcbaSerialNumber").Value
                    If value IsNot Nothing Then
                        pcbaSerialNumbersSet.Add(value.ToString())
                    End If
                End If
            Next
            If WorkOrderNumberMaskedTextBox.Text <> "" Then
                Dim woid As Integer = mySig.getWorkOrderIdForWoNb(WorkOrderNumberMaskedTextBox.Text)
                serialnumbersforapanelnumber = mySig.getserialNumbersAndLinkedPanelNumbers(woid)
            End If

        End If
    End Sub

    Private Sub btnconnect_Click(sender As Object, e As EventArgs) Handles btnconnect.Click
        Dim ip As String = txtIP.Text
        Dim port As Integer = Convert.ToInt32(txtPort.Text)
        StartListening(ip, port)
    End Sub
    Private Sub StartListening(ip As String, port As Integer)
        Try
            listenerSocket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
            Dim localEndPoint As New IPEndPoint(IPAddress.Parse(ip), port)
            listenerSocket.Bind(localEndPoint)
            listenerSocket.Listen(10)
            listenerThread = New Thread(AddressOf ListenForClients)
            listenerThread.IsBackground = True
            listenerThread.Start()
            MessageBox.Show("Listening for connections on " & ip & ":" & port)
        Catch ex As Exception
            MessageBox.Show("Error starting listener: " & ex.Message)
        End Try
    End Sub
    Private Sub ListenForClients()
        While True
            Try
                clientSocket = listenerSocket.Accept()
                If clientSocket.Connected Then
                    MessageBox.Show("Scanner Connected Successfully.")
                    Invoke(New Action(Sub()
                                          txtScanStr.ReadOnly = True
                                          BeginReceive()
                                      End Sub))
                End If
            Catch ex As Exception
                MessageBox.Show("Error accepting client: " & ex.Message)
            End Try
        End While
    End Sub

    Private Sub BeginReceive()
        Dim state As New StateObject()
        state.workSocket = clientSocket
        clientSocket.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, New AsyncCallback(AddressOf ReceiveCallback), state)
    End Sub

    Private Sub ReceiveCallback(ar As IAsyncResult)
        Try
            Dim state As StateObject = CType(ar.AsyncState, StateObject)
            Dim client As Socket = state.workSocket

            Dim bytesRead As Integer = client.EndReceive(ar)
            If bytesRead > 0 Then
                state.sb.Append(Encoding.ASCII.GetString(state.buffer, 0, bytesRead))
                client.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, New AsyncCallback(AddressOf ReceiveCallback), state)
            End If

            If state.sb.Length > 1 Then
                Invoke(New Action(Sub()
                                      'txtScanStr.AppendText(state.sb.ToString())
                                      txtScanStr.Text = state.sb.ToString()
                                      txtScanStr_KeyDown(New Object, New KeyEventArgs(Keys.Enter))
                                      addMessage(state.sb.ToString())
                                      state.sb.Clear()
                                  End Sub))
            End If
        Catch ex As Exception
            MessageBox.Show("Error receiving data: " & ex.Message)
        End Try
    End Sub
    Public Class StateObject
        Public workSocket As Socket = Nothing
        Public Const BufferSize As Integer = 1024
        Public buffer(BufferSize) As Byte
        Public sb As New StringBuilder()
    End Class



End Class

#Region "Comments"
'Public Class FrmPpRunSerialNbLinkNew
'    Dim mySig As New SigmaDataHandler
'    'Private Sub PP_RunBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
'    '    Me.Validate()
'    '    Me.PP_RunBindingSource.EndEdit()
'    '    Me.TableAdapterManager.UpdateAll(Me.DataSetPp)
'    'End Sub

'    Private Sub FrmPpRunSerialNbLinkNew_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        mySig.OpenConnection()
'        Me.KeyPreview = True 'enable key preview to handle CTRL-C and CTRL-V
'        Me.chkScanPcbaSlNb.Checked = False
'        Me.AutoScroll = True

'        If RunIDTextBox.TextLength > 0 Then
'            Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs, CInt(TraceabilityNumberTextBox.Text))
'        End If
'    End Sub

'    'Private Sub FillToolStripButton_Click(sender As Object, e As EventArgs)
'    '    Try
'    '        Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs, CInt(TraceabilityNumberTextBox.Text))
'    '    Catch ex As System.Exception
'    '        System.Windows.Forms.MessageBox.Show(ex.Message)
'    '    End Try
'    'End Sub

'    Private Sub FrmPpRunSerialNbLinkNew_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
'        mySig.CloseConnection()
'    End Sub

'    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown
'        If e.KeyCode = Keys.Enter Then
'            If txtScanStr.TextLength > 0 Then
'                txtScanStr.Text = UCase(txtScanStr.Text)
'                If chkScanPanelNb.Checked = True Then
'                    If Not IsNumeric(txtScanStr.Text.Replace("-T", "").Replace("-B", "")) Then
'                        addMessage(txtScanStr.Text & " is not a valid panel number")
'                        txtScanStr.Text = ""
'                        Exit Sub
'                    End If
'                    Dim panelNb As Long = CLng(txtScanStr.Text.Replace("-T", "").Replace("-B", ""))
'                    Dim slNbsList As List(Of String) = mySig.getSerialNbsForAPanelNb(panelNb)
'                    For i = 0 To slNbsList.Count - 1
'                        markTraceability(slNbsList(i))
'                    Next
'                Else
'                    markTraceability(txtScanStr.Text)
'                End If
'                txtScanStr.Text = ""
'                'Me.ExceedComponentsTableAdapter.Fill(Me.DataSetPp.ExceedComponents, CInt(TraceabilityNumberTextBox.Text))
'            End If
'        End If
'    End Sub

'    Private Sub markTraceability(ByVal ScannedStr As String)
'        If Me.chkScanPcbaSlNb.Checked = True Or Me.chkScanPanelNb.Checked = True Then
'            If mySig.isLoadingVerificationCompleted(CLng(TraceabilityNumberTextBox.Text)) = False Then
'                addMessage("Loading verification not completed for this traceability number")
'                txtScanStr.Text = ""
'                txtScanStr.Focus()
'                Exit Sub
'            End If

'            If mySig.getProductCodeForASerialNb(ScannedStr) <> Me.PcbaPartNumberTextBox.Text Then
'                addMessage("Serial no. " & ScannedStr & " does not belong to " & Me.PcbaPartNumberTextBox.Text)
'                txtScanStr.Text = ""
'                txtScanStr.Focus()
'                Exit Sub
'            End If
'            'Check if the serial number is belongs to this workorder

'            If mySig.getWorkOrderNbForASerialNb(ScannedStr) <> Me.WorkOrderNumberMaskedTextBox.Text Then
'                addMessage("Serial no. " & ScannedStr & " does not belong to " & Me.WorkOrderNumberMaskedTextBox.Text)
'                txtScanStr.Text = ""
'                txtScanStr.Focus()
'                Exit Sub
'            End If

'            If CInt(Me.WorkOrderQtyTextBox.Text) = PP_TraceabilityLinkNewSerialNbsDataGridView.RowCount - 1 Then
'                MsgBox("Linked serial numbers quantity cannot exceed Workorder quantity", MsgBoxStyle.Information)
'                Exit Sub
'            End If


'            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
'            'If Me.WorkOrderNumberMaskedTextBox.Text = "EPB230954-01" Then
'            'Dim RunItems As New DataTable
'            '    RunItems = mySig.PPRunItems(Me.RunIDTextBox.Text)



'            'For Each item In RunItems.Rows

'            '    If mySig.AllowReelChangeOver(item("ComponentPartNumber"), Me.RunIDTextBox.Text) = 1 Then

'            '        MsgBox("Exceeded quantity of loaded components : " + item("ComponentPartNumber") + " .Please change reel", MsgBoxStyle.Information)

'            '        'Exit Sub

'            '    End If

'            'Next

'            '  End If


'            'Dim count As DataTable = New DataTable

'            'count = mySig.AllowReelChange(TraceabilityNumberTextBox.Text)
'            'If (count.Rows.Count > 0) Then
'            '    addMessage("Exceeded quantity of some loaded components.Please change reel")
'            'End If

'Dim RunItems As New DataTable
'RunItems = mySig.PPRunItems(Me.RunIDTextBox.Text)
'For Each item In RunItems.Rows

'If mySig.AllowReelChangeOver(item("ComponentPartNumber"), Me.RunIDTextBox.Text) = 1 Then

''                    addMessage("Exceeded quantity of some loaded components.Please change reel")

'End If

'Next

'            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

'            Dim dgvLink As DataGridView = Me.PP_TraceabilityLinkNewSerialNbsDataGridView
'                dgvLink.Focus()
'                Dim linkedSerialNbsCount As Integer = dgvLink.RowCount - 1

'            'Check if the serial number is already linked

'            For Each row As DataGridViewRow In PP_TraceabilityLinkNewSerialNbsDataGridView.Rows
'                If Not row.IsNewRow Then
'                    If row.Cells("PcbaSerialNumber").Value = ScannedStr Then
'                        addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number")
'                        txtScanStr.Text = ""
'                        txtScanStr.Focus()
'                        Exit Sub
'                    End If
'                End If
'            Next


'            'Dim sllinked As DataTable = New DataTable
'            'sllinked = mySig.SLLinkedDetails(TraceabilityNumberTextBox.Text, ScannedStr)
'            'If sllinked.Rows.Count > 0 Then
'            '    addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number")
'            '    Exit Sub
'            'End If





'            If mySig.getRunitemsandlinkSerialNo(ScannedStr, RunIDTextBox.Text) = False Then
'                    Exit Sub
'                End If

'                dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount)
'                dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount).Value = Me.TraceabilityNumberTextBox.Text
'                dgvLink("PcbaSerialNumber", linkedSerialNbsCount).Value = ScannedStr
'                dgvLink("LinkDgvOperator", linkedSerialNbsCount).Value = currentUserName
'                dgvLink("LinkedDate", linkedSerialNbsCount).Value = Now

'                Me.PP_TraceabilityLinkNewSerialNbsBindingSource.EndEdit()
'                dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", dgvLink.RowCount - 1)
'                Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Update(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs)
'                LabelLinkedQty.Text = PP_TraceabilityLinkNewSerialNbsDataGridView.RowCount - 1

'                'Auto stage-out for 'COMPONENT ASSEMBLY AND SOLDERING' stage for Rafael products - 28/12/2016
'                If mySig.getWipStageForASerialNb(ScannedStr).Contains("COMPONENT ASSEMBLY AND SOLDERING") Then
'                    Dim woOpSlNbId As Long = mySig.autoStageOutgetWoOpSerialNbIdForASerialNb(ScannedStr)
'                    If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
'                        mySig.appendWoOpSerialNb(mySig.autoStageOutgetWoOpIdForASerialNb(ScannedStr), ScannedStr, "P", "")
'                        Dim currentStageGroup As String = ""
'                        Dim currentStage As String = mySig.getCurrentStageForASerialNb(mySig.getWorkOrderIdForASerialNb(ScannedStr), ScannedStr, currentStageGroup)
'                        If currentStage = "" Then
'                            currentStage = "Closed"
'                            currentStageGroup = "Closed"
'                        End If
'                        mySig.updateWipStageForASerialNb(ScannedStr, currentStage, currentStageGroup)
'                        Logger.WriteEntry("Auto stage-out done for stage 'COMPONENT ASSEMBLY AND SOLDERING'. Serial No. " & ScannedStr)
'                    End If
'                End If
'                '--------End of  auto stage-out

'                txtScanStr.Focus()
'                Exit Sub
'            End If
'    End Sub

'    Private Sub FrmPpRun_MouseWheel(sender As Object, e As MouseEventArgs) Handles Me.MouseWheel
'        If e.Delta > 0 Then
'            Me.PP_RunBindingSource.MovePrevious()
'        Else
'            Me.PP_RunBindingSource.MoveNext()
'        End If
'    End Sub

'    Private Sub chkScanPcbaSlNb_CheckedChanged(sender As Object, e As EventArgs) Handles chkScanPcbaSlNb.CheckedChanged
'        chkScanPanelNb.CheckState = CheckState.Unchecked
'    End Sub

'    Private Sub chkScanPanelNb_CheckedChanged(sender As Object, e As EventArgs) Handles chkScanPanelNb.CheckedChanged
'        chkScanPcbaSlNb.CheckState = CheckState.Unchecked
'    End Sub

'    Private Sub addMessage(ByVal messageTxt As String)
'        msgListBox.Items.Add(Now & " - " & messageTxt)
'        msgListBox.SelectedIndex = (msgListBox.Items.Count) - 1 'show the last info in the list
'    End Sub

'    Private Sub txtTraceNbFilter_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTraceNbFilter.KeyDown
'        If e.KeyCode = Keys.Enter Then

'            Me.DataSetPp.PP_Run.Clear()
'            Me.DataSetPp.PP_TraceabilityLink.Clear()

'            If txtTraceNbFilter.TextLength = 0 Then Exit Sub
'            Dim PCBAPartnumber = mySig.getPCBPartnumberforTrsacebility(CLng(txtTraceNbFilter.Text))

'            If PCBAPartnumber.Contains("R01") Then
'                If mySig.isr01TraceabilityCompleted((txtTraceNbFilter.Text).ToString()) = False Then 'Control implemented to block serial number linking if traceability is not completed - 2.0.0.59 - 12/05/2017
'                    MsgBox("Traceability not completed for this traceability number", MsgBoxStyle.Information)
'                    txtTraceNbFilter.Text = ""
'                    Exit Sub
'                End If
'            End If

'            If mySig.isTraceabilityCompleted(CLng(txtTraceNbFilter.Text)) = False Then 'Control implemented to block serial number linking if traceability is not completed - 2.0.0.59 - 12/05/2017
'                MsgBox("Traceability not completed for this traceability number", MsgBoxStyle.Information)
'                txtTraceNbFilter.Text = ""
'                Exit Sub
'            End If

'            Me.PP_RunTableAdapter.Fill(Me.DataSetPp.PP_Run)
'            Application.DoEvents()
'            Dim bs As BindingSource = Me.PP_RunBindingSource
'            If txtTraceNbFilter.TextLength = 0 Then
'                bs.RemoveFilter()
'            Else
'                If IsNumeric(Me.txtTraceNbFilter.Text) Then
'                    bs.Filter = "TraceabilityNumber = " & Me.txtTraceNbFilter.Text
'                End If
'            End If
'            Application.DoEvents()

'            If RunIDTextBox.TextLength > 0 Then
'                Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs, CInt(TraceabilityNumberTextBox.Text))
'                Me.ExceedComponentsTableAdapter.Fill(Me.DataSetPp.ExceedComponents, CInt(TraceabilityNumberTextBox.Text))
'                chkScanPcbaSlNb.Checked = False
'                chkScanPanelNb.Checked = False
'                Application.DoEvents()

'                LabelLinkedQty.Text = PP_TraceabilityLinkNewSerialNbsDataGridView.RowCount - 1
'            End If

'        End If
'    End Sub



'End Class






'Dim sllinked As DataTable = New DataTable
'sllinked = mySig.SLLinkedDetails(TraceabilityNumberTextBox.Text, ScannedStr)
'If sllinked.Rows.Count > 0 Then
'    addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number")
'    Exit Sub
'End If

'Private Sub PP_RunBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
'    Me.Validate()
'    Me.PP_RunBindingSource.EndEdit()
'    Me.TableAdapterManager.UpdateAll(Me.DataSetPp)
'End Sub



'Private Sub FillToolStripButton_Click(sender As Object, e As EventArgs)
'    Try
'        Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs, CInt(TraceabilityNumberTextBox.Text))
'    Catch ex As System.Exception
'        System.Windows.Forms.MessageBox.Show(ex.Message)
'    End Try
'End Sub

'If Me.chkScanPcbaSlNb.Checked = True Or Me.chkScanPanelNb.Checked = True Then
'    If mySig.isLoadingVerificationCompleted(CLng(TraceabilityNumberTextBox.Text)) = False Then
'        addMessage("Loading verification not completed for this traceability number")
'        txtScanStr.Text = ""
'        txtScanStr.Focus()
'        Exit Sub
'    End If

'    If mySig.getProductCodeForASerialNb(ScannedStr) <> Me.PcbaPartNumberTextBox.Text Then
'        addMessage("Serial no. " & ScannedStr & " does not belong to " & Me.PcbaPartNumberTextBox.Text)
'        txtScanStr.Text = ""
'        txtScanStr.Focus()
'        Exit Sub
'    End If
'    'Check if the serial number is belongs to this workorder

'    If mySig.getWorkOrderNbForASerialNb(ScannedStr) <> Me.WorkOrderNumberMaskedTextBox.Text Then
'        addMessage("Serial no. " & ScannedStr & " does not belong to " & Me.WorkOrderNumberMaskedTextBox.Text)
'        txtScanStr.Text = ""
'        txtScanStr.Focus()
'        Exit Sub
'    End If

'    If CInt(Me.WorkOrderQtyTextBox.Text) = PP_TraceabilityLinkNewSerialNbsDataGridView.RowCount - 1 Then
'        MsgBox("Linked serial numbers quantity cannot exceed Workorder quantity", MsgBoxStyle.Information)
'        Exit Sub
'    End If


'    Dim count As DataTable = New DataTable

'    count = mySig.AllowReelChange(TraceabilityNumberTextBox.Text)
'    If (count.Rows.Count > 0) Then
'        addMessage("Exceeded quantity of some loaded components.Please change reel")
'    End If

'    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
'    '  ' If Me.WorkOrderNumberMaskedTextBox.Text = "EPB230954-01" Then


'    '  'End If




'    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''




'    Dim dgvLink As DataGridView = Me.PP_TraceabilityLinkNewSerialNbsDataGridView
'    dgvLink.Focus()
'    Dim linkedSerialNbsCount As Integer = dgvLink.RowCount - 1

'    'Check if the serial number is already linked
'    For Each row As DataGridViewRow In PP_TraceabilityLinkNewSerialNbsDataGridView.Rows
'        If Not row.IsNewRow Then
'            If row.Cells("PcbaSerialNumber").Value = ScannedStr Then
'                addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number")
'                txtScanStr.Text = ""
'                txtScanStr.Focus()
'                Exit Sub
'            End If
'        End If
'    Next

'    If mySig.getRunitemsandlinkSerialNo(ScannedStr, RunIDTextBox.Text) = False Then
'        Exit Sub
'    End If

'    dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount)
'    dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount).Value = Me.TraceabilityNumberTextBox.Text
'    dgvLink("PcbaSerialNumber", linkedSerialNbsCount).Value = ScannedStr
'    dgvLink("LinkDgvOperator", linkedSerialNbsCount).Value = currentUserName
'    dgvLink("LinkedDate", linkedSerialNbsCount).Value = Now

'    Me.PP_TraceabilityLinkNewSerialNbsBindingSource.EndEdit()
'    dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", dgvLink.RowCount - 1)
'    Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.Update(Me.DataSetPp.PP_TraceabilityLinkNewSerialNbs)
'    LabelLinkedQty.Text = PP_TraceabilityLinkNewSerialNbsDataGridView.RowCount - 1

'    'Auto stage-out for 'COMPONENT ASSEMBLY AND SOLDERING' stage for Rafael products - 28/12/2016
'    If mySig.getWipStageForASerialNb(ScannedStr).Contains("COMPONENT ASSEMBLY AND SOLDERING") Then
'        Dim woOpSlNbId As Long = mySig.autoStageOutgetWoOpSerialNbIdForASerialNb(ScannedStr)
'        If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
'            mySig.appendWoOpSerialNb(mySig.autoStageOutgetWoOpIdForASerialNb(ScannedStr), ScannedStr, "P", "")
'            Dim currentStageGroup As String = ""
'            Dim currentStage As String = mySig.getCurrentStageForASerialNb(mySig.getWorkOrderIdForASerialNb(ScannedStr), ScannedStr, currentStageGroup)
'            If currentStage = "" Then
'                currentStage = "Closed"
'                currentStageGroup = "Closed"
'            End If
'            mySig.updateWipStageForASerialNb(ScannedStr, currentStage, currentStageGroup)
'            Logger.WriteEntry("Auto stage-out done for stage 'COMPONENT ASSEMBLY AND SOLDERING'. Serial No. " & ScannedStr)
'        End If
'    End If
'    '--------End of  auto stage-out



'    'Dim RunItems As New DataTable
'    'RunItems = mySig.PPRunItems(Me.RunIDTextBox.Text)

'    'For Each item In RunItems.Rows

'    '    If mySig.AllowReelChangeOver(item("ComponentPartNumber"), Me.RunIDTextBox.Text) = 1 Then


'    '        addMessage("Exceeded quantity of some loaded components.Please change reel")
'    '    End If

'    'Next

'    txtScanStr.Focus()
'    Exit Sub
'End If






''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
'If Me.WorkOrderNumberMaskedTextBox.Text = "EPB230954-01" Then
'Dim RunItems As New DataTable
'    RunItems = mySig.PPRunItems(Me.RunIDTextBox.Text)





'For Each item In RunItems.Rows



'    If mySig.AllowReelChangeOver(item("ComponentPartNumber"), Me.RunIDTextBox.Text) = 1 Then



'        MsgBox("Exceeded quantity of loaded components : " + item("ComponentPartNumber") + " .Please change reel", MsgBoxStyle.Information)



'        'Exit Sub



'    End If



'Next



'  End If


'For Each row As DataGridViewRow In PP_TraceabilityLinkNewSerialNbsDataGridView.Rows
'If Not row.IsNewRow Then
'If row.Cells("PcbaSerialNumber").Value = ScannedStr Then
'addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number")
'txtScanStr.Text = ""
'txtScanStr.Focus()
'Exit Sub
'End If
'End If
'Next




#End Region