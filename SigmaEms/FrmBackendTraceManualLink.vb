Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Manual backend traceability linking, for work orders built before per-serial linking
''' existed. Those work orders have reels in WorkOrderBackEndTrace but nothing in
''' BackendTraceabilityLinkSlnbs, because either Products.BackendTrace was off or every
''' ProductBom.OperationName was blank - the INNER JOIN in
''' esig_LinkNewBackendTraceForSerialNumber could never match, so it silently wrote no rows.
''' The customer-visible SSRS report is work-order scoped, so a serial lookup returns EVERY
''' reel on the work order, which is why one board appears to carry two or three date codes.
'''
''' HOW IT WORKS
'''   1. Load a work order. Each component part number is classed automatically:
'''        "Automatic"       - every reel of it has the same date code, GRN and lot, so the
'''                            answer is knowable without asking anyone.
'''        "Scan per serial" - it was supplied as genuinely different reels, so only the
'''                            shop floor knows which board got which.
'''   2. "Create Automatic Links" links every serial for the Automatic parts only.
'''   3. For EACH "Scan per serial" part, tick the date code currently being consumed. Ticks
'''      accumulate across parts - one per part - and are listed under "Armed date codes".
'''   4. Scan a board once. It is linked to EVERY armed reel in one transaction, so a pass
'''      through the boards covers all the remaining parts together rather than one pass per
'''      part.
'''
''' WHY IT IS SCAN-DRIVEN AND QUANTITY-CAPPED
''' Auto-linking an ambiguous part would assert a date code the reel could not have supplied
''' - e.g. putting all 102 boards on a reel that only covered 26. That is worse than leaving
''' it blank: a wrong specific answer ships, whereas a missing one gets questioned. So
''' ambiguous parts are never guessed, and a reel cannot be armed once it has supplied its
''' LoadedQty / QtyPerBoard boards - the ceiling forces the operator onto the next date code
''' exactly where the physical reel ran out. Same principle as the PCB baking batch capture
''' in FrmStageOut.
'''
''' A scan is ALL-OR-NOTHING across the armed parts. If any armed reel has run out, nothing
''' is written and the message names the part needing a new date code - so a board is never
''' left linked for some of its components and not others.
'''
''' THE INVARIANT, enforced in SigmaDataHandler: exactly ONE link per (serial, CPN).
''' Scanning a board that already sits on another reel of the same part MOVES it rather than
''' adding a second - two reels for one part on one board is the defect being repaired.
'''
''' BackendTraceabilityLinkSlnbs has no provenance columns (BackendTraceId,
''' WorkOrderBackEndPartID, WorkOrderOperationID, Serialnumber only), so a manual link is
''' indistinguishable from a scanned one there. Every action is therefore logged to
''' BlockedUnblockedSerialNumbers via InsertBlockedUnblockedSN. NOTE that table's Action
''' column is varchar(20) and Remarks varchar(250) - overrunning either throws "String or
''' binary data would be truncated" and takes the link down with it.
'''
''' Code-only form (no designer), default-instance access. Acting requires
''' Sig_BackendTraceLink or Sig_Admin; without it the screen is read-only so anyone can
''' still inspect a work order. See sql/BackendTraceManualLink_Role.sql.
''' </summary>
Public Class FrmBackendTraceManualLink
    Inherits Form

    Private ReadOnly mySig As New SigmaDataHandler
    Private isAllowed As Boolean
    Private currentWoId As Integer = 0
    Private currentWoNumber As String = ""
    Private currentCpn As String = ""
    Private suppressCheckEvents As Boolean = False

    ' CPN -> the reel currently armed for it. At most one reel per part; several parts may be
    ' armed at once, which is what lets a single scan cover them all.
    Private ReadOnly armedReels As New Dictionary(Of String, Integer)
    Private ReadOnly armedDateCodes As New Dictionary(Of String, String)

    ' Parts with only one distinct reel. The quantity ceiling is NOT enforced for these:
    ' the reel is the only possible source, so there is nothing to switch to when it is
    ' "used up", and LoadedQty for consumables is often a partial figure anyway (e.g.
    ' GENPB000242 records 10 pieces on a 102 board order). Blocking there would stop the
    ' line over a bookkeeping artefact. The ceiling only earns its keep where the operator
    ' genuinely has to choose between date codes.
    Private ReadOnly singleChoiceCpns As New List(Of String)

    ' Every component part number on the work order. Scanning is blocked until ALL of them
    ' are armed: a board linked to only some of its parts looks like complete traceability
    ' while silently omitting components, which is worse than an obviously missing record.
    Private ReadOnly allCpns As New List(Of String)

    Private txtWo As TextBox
    Private btnLoad As Button
    Private cmbOperation As ComboBox
    Private lblWoInfo As Label
    Private btnAuto As Button
    Private btnClearCpn As Button

    Private dgvCpns As DataGridView
    Private dgvReels As DataGridView
    Private lblReelHeader As Label

    Private lblScanTarget As Label
    Private lstArmed As ListBox
    Private btnUnarmAll As Button
    Private btnCheck As Button
    Private txtScan As TextBox
    Private lblScanResult As Label
    Private lstLog As ListBox

    Private Const ColSelect As String = "SelectReel"

    Public Sub New()
        isAllowed = currentUserDbRoles.Contains("Sig_BackendTraceLink") OrElse currentUserDbRoles.Contains("Sig_Admin")
        InitUI()
    End Sub

    Private Sub InitUI()
        Me.Text = "Backend Traceability - Manual Linking"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(1280, 760)
        Me.MinimumSize = New Size(1040, 620)

        ' ---------- top bar ----------
        Dim pnlTop As New Panel()
        pnlTop.Dock = DockStyle.Top
        pnlTop.Height = 80
        Me.Controls.Add(pnlTop)

        Dim lblWo As New Label()
        lblWo.Text = "Work Order No."
        lblWo.Location = New Point(12, 15)
        lblWo.AutoSize = True
        pnlTop.Controls.Add(lblWo)

        txtWo = New TextBox()
        txtWo.Location = New Point(110, 12)
        txtWo.Width = 170
        pnlTop.Controls.Add(txtWo)
        AddHandler txtWo.KeyDown, AddressOf txtWo_KeyDown

        btnLoad = New Button()
        btnLoad.Text = "Load"
        btnLoad.Location = New Point(288, 10)
        btnLoad.Width = 70
        pnlTop.Controls.Add(btnLoad)
        AddHandler btnLoad.Click, AddressOf btnLoad_Click

        Dim lblOp As New Label()
        lblOp.Text = "Stamp links with stage"
        lblOp.Location = New Point(376, 15)
        lblOp.AutoSize = True
        pnlTop.Controls.Add(lblOp)

        cmbOperation = New ComboBox()
        cmbOperation.Location = New Point(512, 12)
        cmbOperation.Width = 230
        cmbOperation.DropDownStyle = ComboBoxStyle.DropDownList
        pnlTop.Controls.Add(cmbOperation)

        btnAuto = New Button()
        btnAuto.Text = "Create Automatic Links"
        btnAuto.Location = New Point(756, 10)
        btnAuto.Width = 165
        pnlTop.Controls.Add(btnAuto)
        AddHandler btnAuto.Click, AddressOf btnAuto_Click

        btnClearCpn = New Button()
        btnClearCpn.Text = "Clear Links for Selected Part"
        btnClearCpn.Location = New Point(930, 10)
        btnClearCpn.Width = 195
        pnlTop.Controls.Add(btnClearCpn)
        AddHandler btnClearCpn.Click, AddressOf btnClearCpn_Click

        lblWoInfo = New Label()
        lblWoInfo.Location = New Point(12, 48)
        lblWoInfo.AutoSize = True
        lblWoInfo.ForeColor = Color.DimGray
        pnlTop.Controls.Add(lblWoInfo)

        ' ---------- right: arming + scanning ----------
        Dim pnlScan As New Panel()
        pnlScan.Dock = DockStyle.Right
        pnlScan.Width = 400
        Me.Controls.Add(pnlScan)

        lblScanTarget = New Label()
        lblScanTarget.Text = "Tick a date code for each part you are scanning."
        lblScanTarget.Location = New Point(12, 10)
        lblScanTarget.Size = New Size(376, 34)
        lblScanTarget.Font = New Font(Me.Font, FontStyle.Bold)
        pnlScan.Controls.Add(lblScanTarget)

        Dim lblArmedCaption As New Label()
        lblArmedCaption.Text = "Armed date codes - a scan links the board to all of these"
        lblArmedCaption.Location = New Point(12, 48)
        lblArmedCaption.AutoSize = True
        pnlScan.Controls.Add(lblArmedCaption)

        lstArmed = New ListBox()
        lstArmed.Location = New Point(12, 68)
        lstArmed.Size = New Size(376, 110)
        pnlScan.Controls.Add(lstArmed)

        btnUnarmAll = New Button()
        btnUnarmAll.Text = "Un-tick all"
        btnUnarmAll.Location = New Point(12, 184)
        btnUnarmAll.Width = 100
        pnlScan.Controls.Add(btnUnarmAll)
        AddHandler btnUnarmAll.Click, AddressOf btnUnarmAll_Click

        btnCheck = New Button()
        btnCheck.Text = "Check completeness"
        btnCheck.Location = New Point(122, 184)
        btnCheck.Width = 150
        pnlScan.Controls.Add(btnCheck)
        AddHandler btnCheck.Click, AddressOf btnCheck_Click

        Dim lblScanCaption As New Label()
        lblScanCaption.Text = "Scan serial number"
        lblScanCaption.Location = New Point(12, 220)
        lblScanCaption.AutoSize = True
        pnlScan.Controls.Add(lblScanCaption)

        txtScan = New TextBox()
        txtScan.Location = New Point(12, 240)
        txtScan.Width = 376
        txtScan.Font = New Font(Me.Font.FontFamily, 12)
        txtScan.Enabled = False
        pnlScan.Controls.Add(txtScan)
        AddHandler txtScan.KeyDown, AddressOf txtScan_KeyDown

        lblScanResult = New Label()
        lblScanResult.Location = New Point(12, 276)
        lblScanResult.Size = New Size(376, 46)
        pnlScan.Controls.Add(lblScanResult)

        Dim lblLog As New Label()
        lblLog.Text = "This session"
        lblLog.Location = New Point(12, 328)
        lblLog.AutoSize = True
        pnlScan.Controls.Add(lblLog)

        lstLog = New ListBox()
        lstLog.Location = New Point(12, 348)
        lstLog.Size = New Size(376, 300)
        lstLog.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Bottom
        pnlScan.Controls.Add(lstLog)

        ' ---------- left: parts over reels ----------
        Dim split As New SplitContainer()
        split.Dock = DockStyle.Fill
        split.Orientation = Orientation.Horizontal
        Me.Controls.Add(split)
        split.BringToFront()
        ' after the form has sized it - a distance larger than the default height throws
        split.SplitterDistance = 330

        Dim lblCpnHeader As New Label()
        lblCpnHeader.Text = "Component part numbers"
        lblCpnHeader.Dock = DockStyle.Top
        lblCpnHeader.Height = 20
        split.Panel1.Controls.Add(lblCpnHeader)

        dgvCpns = New DataGridView()
        dgvCpns.Dock = DockStyle.Fill
        dgvCpns.ReadOnly = True
        dgvCpns.AllowUserToAddRows = False
        dgvCpns.AllowUserToDeleteRows = False
        dgvCpns.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCpns.MultiSelect = False
        dgvCpns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        split.Panel1.Controls.Add(dgvCpns)
        dgvCpns.BringToFront()
        AddHandler dgvCpns.SelectionChanged, AddressOf dgvCpns_SelectionChanged

        lblReelHeader = New Label()
        lblReelHeader.Text = "Date codes for the selected part - tick the one you are scanning"
        lblReelHeader.Dock = DockStyle.Top
        lblReelHeader.Height = 20
        split.Panel2.Controls.Add(lblReelHeader)

        dgvReels = New DataGridView()
        dgvReels.Dock = DockStyle.Fill
        dgvReels.AllowUserToAddRows = False
        dgvReels.AllowUserToDeleteRows = False
        dgvReels.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReels.MultiSelect = False
        dgvReels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        split.Panel2.Controls.Add(dgvReels)
        dgvReels.BringToFront()
        AddHandler dgvReels.CellValueChanged, AddressOf dgvReels_CellValueChanged
        AddHandler dgvReels.CurrentCellDirtyStateChanged, AddressOf dgvReels_CurrentCellDirtyStateChanged

        If Not isAllowed Then
            btnAuto.Enabled = False
            btnClearCpn.Enabled = False
            btnUnarmAll.Enabled = False
            lblScanTarget.Text = "Read-only - Sig_BackendTraceLink or Sig_Admin required to change links."
            lblScanTarget.ForeColor = Color.Firebrick
        End If

        AddHandler Me.FormClosing, AddressOf Form_Closing
    End Sub

    Private Sub Form_Closing(sender As Object, e As FormClosingEventArgs)
        mySig.CloseConnection()
    End Sub

    ' ================= loading =================

    Private Sub txtWo_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadWorkOrder()
        End If
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs)
        LoadWorkOrder()
    End Sub

    Private Sub LoadWorkOrder()
        Dim woNb As String = txtWo.Text.Trim()
        If woNb.Length = 0 Then Exit Sub

        Try
            mySig.OpenConnection()
            currentWoId = mySig.GetWorkOrderIdForWoNumber(woNb)
            If currentWoId = 0 Then
                MsgBox("Work order '" & woNb & "' not found.", MsgBoxStyle.Information)
                Exit Sub
            End If
            currentWoNumber = woNb
            UnarmAll()

            Dim stages As DataTable = mySig.GetWorkOrderStages(currentWoId)
            cmbOperation.DataSource = stages
            cmbOperation.DisplayMember = "DisplayText"
            cmbOperation.ValueMember = "WorkOrderOperationID"
            SelectDefaultStage(stages)

            RefreshCpns(True)
        Catch ex As Exception
            Logger.WriteException(ex.Message, "FrmBackendTraceManualLink.LoadWorkOrder")
            MsgBox("Could not load work order: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' A component is mounted once, so all links get ONE stage rather than one per stage.
    ' Legacy work orders cannot derive it per CPN anyway - OperationName is blank.
    Private Sub SelectDefaultStage(stages As DataTable)
        If stages Is Nothing OrElse stages.Rows.Count = 0 Then Exit Sub
        For i As Integer = 0 To stages.Rows.Count - 1
            If stages.Rows(i)("Stage").ToString().ToUpper() = "SELECTIVE SOLDERING" Then
                cmbOperation.SelectedIndex = i
                Exit Sub
            End If
        Next
        cmbOperation.SelectedIndex = 0
    End Sub

    ' autoArm is only true on load. Re-running after each scan must not silently re-arm a
    ' part the operator deliberately un-ticked.
    Private Sub RefreshCpns(Optional autoArm As Boolean = False)
        Dim keepCpn As String = currentCpn
        Dim summary As DataTable = mySig.GetBackendCpnSummaryForWo(currentWoId)
        dgvCpns.DataSource = summary

        Dim total As Integer = 0, needScan As Integer = 0, done As Integer = 0
        singleChoiceCpns.Clear()
        allCpns.Clear()

        For Each dr As DataRow In summary.Rows
            total += 1
            Dim cpn As String = dr("ComponentPartNb").ToString()
            allCpns.Add(cpn)

            If dr("Mode").ToString() = "Scan per serial" Then
                needScan += 1
            Else
                singleChoiceCpns.Add(cpn)
                ' Only one possible reel, so arm it for the operator rather than making them
                ' tick ten parts by hand before they can scan anything.
                If autoArm AndAlso Not armedReels.ContainsKey(cpn) Then
                    armedReels(cpn) = Convert.ToInt32(dr("FirstPartID"))
                    armedDateCodes(cpn) = dr("FirstDateCode").ToString()
                End If
            End If

            If Convert.ToInt32(dr("SerialsLinked")) >= Convert.ToInt32(dr("SerialsTotal")) Then done += 1
        Next

        If autoArm Then RefreshArmedList()

        lblWoInfo.Text = "WorkOrderID " & currentWoId & "   |   " & total & " part numbers   |   " &
                         needScan & " need scanning   |   " & done & " of " & total & " fully linked"

        ColourCpnRows()
        ReselectCpn(keepCpn)
    End Sub

    Private Sub ReselectCpn(cpn As String)
        If cpn Is Nothing OrElse cpn.Length = 0 Then Exit Sub
        For Each row As DataGridViewRow In dgvCpns.Rows
            If SafeCell(row, "ComponentPartNb") = cpn Then
                row.Selected = True
                dgvCpns.CurrentCell = row.Cells(0)
                Exit Sub
            End If
        Next
    End Sub

    Private Sub ColourCpnRows()
        For Each row As DataGridViewRow In dgvCpns.Rows
            Dim linked As Integer = 0, totalSerials As Integer = 0
            Integer.TryParse(SafeCell(row, "SerialsLinked"), linked)
            Integer.TryParse(SafeCell(row, "SerialsTotal"), totalSerials)

            If totalSerials > 0 AndAlso linked >= totalSerials Then
                row.DefaultCellStyle.BackColor = Color.LightGreen           ' complete
            ElseIf SafeCell(row, "Mode") = "Scan per serial" Then
                row.DefaultCellStyle.BackColor = Color.LightSalmon          ' needs the operator
            Else
                row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow ' automatic, not yet run
            End If
        Next
    End Sub

    ' ================= reel arming =================

    ' Switching part does NOT clear other parts' ticks - accumulating them across parts is
    ' the whole point, so one pass of the boards covers every remaining part.
    Private Sub dgvCpns_SelectionChanged(sender As Object, e As EventArgs)
        If dgvCpns.CurrentRow Is Nothing Then Exit Sub
        currentCpn = SafeCell(dgvCpns.CurrentRow, "ComponentPartNb")
        RefreshReels()
    End Sub

    Private Sub RefreshReels()
        If currentWoId = 0 OrElse currentCpn.Length = 0 Then Exit Sub

        Dim reels As DataTable = mySig.GetBackendReelsForCpn(currentWoId, currentCpn)

        suppressCheckEvents = True
        dgvReels.DataSource = reels
        If Not dgvReels.Columns.Contains(ColSelect) Then
            Dim chk As New DataGridViewCheckBoxColumn()
            chk.Name = ColSelect
            chk.HeaderText = "Scan this"
            chk.Width = 70
            dgvReels.Columns.Insert(0, chk)
        End If

        For Each col As DataGridViewColumn In dgvReels.Columns
            col.ReadOnly = (col.Name <> ColSelect)
        Next

        Dim armedPartId As Integer = 0
        If armedReels.ContainsKey(currentCpn) Then armedPartId = armedReels(currentCpn)

        ' Remaining is derived here rather than in SQL so an uncapped reel (QtyPerBoard 0 or
        ' missing) shows as unknown instead of being given a fabricated ceiling.
        For Each row As DataGridViewRow In dgvReels.Rows
            Dim capacity As Integer = -1, linked As Integer = 0
            Integer.TryParse(SafeCell(row, "BoardCapacity"), capacity)
            Integer.TryParse(SafeCell(row, "BoardsLinked"), linked)
            Dim partId As Integer = CInt("0" & SafeCell(row, "WorkOrderBackEndPartID"))

            If capacity >= 0 AndAlso linked >= capacity AndAlso Not singleChoiceCpns.Contains(currentCpn) Then
                row.DefaultCellStyle.BackColor = Color.Gainsboro
                row.Cells(ColSelect).ReadOnly = True
                row.Cells(ColSelect).Value = False
            Else
                row.DefaultCellStyle.BackColor = dgvReels.DefaultCellStyle.BackColor
                row.Cells(ColSelect).ReadOnly = Not isAllowed
                row.Cells(ColSelect).Value = (partId = armedPartId AndAlso armedPartId > 0)
            End If
        Next
        suppressCheckEvents = False

        lblReelHeader.Text = "Date codes for " & currentCpn &
                             " - tick the one you are scanning (grey = fully consumed)"
    End Sub

    ' Commit the tick immediately rather than on focus loss, so the scan box arms on click.
    Private Sub dgvReels_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If dgvReels.IsCurrentCellDirty Then
            dgvReels.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    ' CellValueChanged, not CellContentClick: the click event fires BEFORE the checkbox
    ' commits, so reading .Value there gives the stale value and the grid's own commit then
    ' undoes whatever we set. Paired with CommitEdit above, this fires once with the real value.
    Private Sub dgvReels_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If suppressCheckEvents OrElse Not isAllowed Then Exit Sub
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        If dgvReels.Columns(e.ColumnIndex).Name <> ColSelect Then Exit Sub

        Dim row As DataGridViewRow = dgvReels.Rows(e.RowIndex)

        If Not CBool(If(row.Cells(ColSelect).Value, False)) Then
            UnarmCpn(currentCpn)
            Exit Sub
        End If

        Dim capacity As Integer = -1, linked As Integer = 0
        Integer.TryParse(SafeCell(row, "BoardCapacity"), capacity)
        Integer.TryParse(SafeCell(row, "BoardsLinked"), linked)
        If capacity >= 0 AndAlso linked >= capacity AndAlso Not singleChoiceCpns.Contains(currentCpn) Then
            suppressCheckEvents = True
            row.Cells(ColSelect).Value = False
            suppressCheckEvents = False
            UnarmCpn(currentCpn)
            MsgBox("This date code has already supplied all of its boards. Tick the next one.",
                   MsgBoxStyle.Information)
            Exit Sub
        End If

        ' one date code per part - this is what stops a board being attributed to two reels
        suppressCheckEvents = True
        For Each r As DataGridViewRow In dgvReels.Rows
            If r.Index <> e.RowIndex Then r.Cells(ColSelect).Value = False
        Next
        suppressCheckEvents = False

        armedReels(currentCpn) = CInt(SafeCell(row, "WorkOrderBackEndPartID"))
        armedDateCodes(currentCpn) = SafeCell(row, "DateCode")
        RefreshArmedList()
    End Sub

    Private Sub UnarmCpn(cpn As String)
        If cpn Is Nothing OrElse cpn.Length = 0 Then Exit Sub
        If armedReels.ContainsKey(cpn) Then armedReels.Remove(cpn)
        If armedDateCodes.ContainsKey(cpn) Then armedDateCodes.Remove(cpn)
        RefreshArmedList()
    End Sub

    Private Sub btnUnarmAll_Click(sender As Object, e As EventArgs)
        UnarmAll()
        RefreshReels()
    End Sub

    Private Sub UnarmAll()
        armedReels.Clear()
        armedDateCodes.Clear()
        RefreshArmedList()
    End Sub

    Private Sub RefreshArmedList()
        lstArmed.Items.Clear()
        For Each cpn As String In armedReels.Keys
            Dim state As String = ReelProgressText(cpn, armedReels(cpn))
            lstArmed.Items.Add(cpn & "   date code " & armedDateCodes(cpn) & "   " & state)
        Next

        If Not isAllowed Then Exit Sub

        ' Every part must be armed before a single board can be scanned - see allCpns.
        Dim missing As New List(Of String)
        For Each cpn As String In allCpns
            If Not armedReels.ContainsKey(cpn) Then missing.Add(cpn)
        Next

        txtScan.Enabled = (allCpns.Count > 0 AndAlso missing.Count = 0)

        If allCpns.Count = 0 Then
            lblScanTarget.Text = "Load a work order."
            lblScanTarget.ForeColor = Color.Black
        ElseIf missing.Count > 0 Then
            Dim names As String = String.Join(", ", missing.ToArray())
            If names.Length > 90 Then names = names.Substring(0, 90) & "..."
            lblScanTarget.Text = armedReels.Count & " of " & allCpns.Count &
                                 " parts armed. Still to tick: " & names
            lblScanTarget.ForeColor = Color.Firebrick
            txtScan.Text = ""
        Else
            lblScanTarget.Text = "Ready - all " & allCpns.Count &
                                 " parts armed. Each scan links the board to every one of them."
            lblScanTarget.ForeColor = Color.DarkGreen
            txtScan.Focus()
        End If
    End Sub

    Private Function ReelProgressText(cpn As String, partId As Integer) As String
        Try
            Dim reels As DataTable = mySig.GetBackendReelsForCpn(currentWoId, cpn)
            For Each dr As DataRow In reels.Rows
                If Convert.ToInt32(dr("WorkOrderBackEndPartID")) = partId Then
                    Dim cap As String = If(IsDBNull(dr("BoardCapacity")), "?", dr("BoardCapacity").ToString())
                    Return "(" & dr("BoardsLinked").ToString() & " of " & cap & ")"
                End If
            Next
        Catch ex As Exception
            Logger.WriteException(ex.Message, "FrmBackendTraceManualLink.ReelProgressText")
        End Try
        Return ""
    End Function

    ' ================= scanning =================

    Private Sub txtScan_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim serial As String = txtScan.Text.Trim()
        txtScan.Text = ""
        If serial.Length = 0 Then Exit Sub
        LinkScannedSerial(serial)
    End Sub

    Private Sub LinkScannedSerial(serial As String)
        If Not isAllowed OrElse armedReels.Count = 0 Then Exit Sub

        Try
            If Not mySig.IsSerialOnWorkOrder(currentWoId, serial) Then
                ShowScanResult(serial & " is not on work order " & currentWoNumber & ".", False)
                Exit Sub
            End If

            ' Work out what this scan needs to do BEFORE writing anything, so a board is
            ' never left linked for some of its parts and not others.
            Dim toLink As New List(Of Integer)
            Dim alreadyOk As New List(Of String)
            Dim blocked As New List(Of String)

            For Each cpn As String In armedReels.Keys
                Dim partId As Integer = armedReels(cpn)
                If mySig.GetSerialCurrentReelForCpn(currentWoId, cpn, serial) = partId Then
                    alreadyOk.Add(cpn)                        ' consumes no further capacity
                ElseIf HasCapacityRemaining(cpn, partId) Then
                    toLink.Add(partId)
                Else
                    blocked.Add(cpn)
                End If
            Next

            If blocked.Count > 0 Then
                ShowScanResult("Nothing linked. Date code used up for: " & String.Join(", ", blocked.ToArray()) &
                               ". Tick the next date code for those parts.", False)
                RefreshReels()
                RefreshArmedList()
                Exit Sub
            End If

            If toLink.Count = 0 Then
                ShowScanResult(serial & " is already linked to all armed date codes.", False)
                Exit Sub
            End If

            mySig.AssignSerialToReels(currentWoId, CInt(cmbOperation.SelectedValue), serial, toLink)

            Dim detail As New List(Of String)
            For Each cpn As String In armedReels.Keys
                If armedDateCodes.ContainsKey(cpn) Then detail.Add(cpn & "=" & armedDateCodes(cpn))
            Next

            Dim one As New List(Of String)
            one.Add(serial)
            mySig.InsertBlockedUnblockedSN(one, "BACKEND TRACE LINK", currentUserName,
                                           ClampRemark("WO " & currentWoNumber & " - " & toLink.Count &
                                                       " part(s) linked: " & String.Join(", ", detail.ToArray())))

            ShowScanResult(serial & " linked to " & toLink.Count & " part(s).", True)
            lstLog.Items.Insert(0, serial & "  ->  " & String.Join(", ", detail.ToArray()))

            RefreshCpns()
            RefreshReels()
            RefreshArmedList()
        Catch ex As Exception
            Logger.WriteException(ex.Message, "FrmBackendTraceManualLink.LinkScannedSerial")
            ShowScanResult("Failed, nothing was changed: " & ex.Message, False)
        End Try
    End Sub

    ' Re-read from the database, not the grid, so two people working the same work order
    ' cannot both spend the last board of a reel.
    Private Function HasCapacityRemaining(cpn As String, partId As Integer) As Boolean
        ' Only one reel to choose from - the ceiling would block with nowhere to switch to.
        If singleChoiceCpns.Contains(cpn) Then Return True

        Dim reels As DataTable = mySig.GetBackendReelsForCpn(currentWoId, cpn)
        For Each dr As DataRow In reels.Rows
            If Convert.ToInt32(dr("WorkOrderBackEndPartID")) = partId Then
                If IsDBNull(dr("BoardCapacity")) Then Return True          ' uncapped
                Return Convert.ToInt32(dr("BoardsLinked")) < Convert.ToInt32(dr("BoardCapacity"))
            End If
        Next
        Return False
    End Function

    Private Sub ShowScanResult(message As String, ok As Boolean)
        lblScanResult.Text = message
        lblScanResult.ForeColor = If(ok, Color.DarkGreen, Color.Firebrick)
        If Not ok Then Beep()
    End Sub

    ' ================= bulk actions =================

    Private Sub btnAuto_Click(sender As Object, e As EventArgs)
        If Not isAllowed OrElse currentWoId = 0 Then Exit Sub
        If cmbOperation.SelectedValue Is Nothing Then
            MsgBox("Select the stage to stamp the links with.", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Link every serial for the parts marked 'Automatic' on work order " &
                  currentWoNumber & "?" & vbCrLf & vbCrLf &
                  "Parts supplied as more than one date code are deliberately skipped - " &
                  "those must be scanned per serial so a board is never given a date code " &
                  "its reel could not have supplied.",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Create Automatic Links") <> MsgBoxResult.Yes Then
            Exit Sub
        End If

        Try
            Me.Cursor = Cursors.WaitCursor
            Dim inserted As Integer = mySig.CreateBaselineBackendLinks(currentWoId, CInt(cmbOperation.SelectedValue))

            If inserted > 0 Then
                mySig.InsertBlockedUnblockedSN(mySig.GetSerialsForWorkOrder(currentWoId),
                                               "BACKEND TRACE AUTO", currentUserName,
                                               ClampRemark("WO " & currentWoNumber & " - " & inserted &
                                                           " links created for unambiguous parts, stage " &
                                                           cmbOperation.Text))
            End If

            RefreshCpns()
            MsgBox(inserted & " link(s) created.", MsgBoxStyle.Information)
        Catch ex As Exception
            Logger.WriteException(ex.Message, "FrmBackendTraceManualLink.btnAuto_Click")
            MsgBox("Automatic linking failed: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    ' Proves the repair is actually finished: every board linked to every part number, not
    ' just one or two. Lists the shortfalls so they can be scanned rather than just reporting
    ' a number.
    Private Sub btnCheck_Click(sender As Object, e As EventArgs)
        If currentWoId = 0 Then Exit Sub

        Try
            Me.Cursor = Cursors.WaitCursor
            Dim rows As DataTable = mySig.GetSerialCompletenessForWo(currentWoId)

            Dim complete As Integer = 0
            Dim notLinked As Integer = 0
            ' NOT named "partial" - that is a VB.NET keyword (partial classes) and the IDE
            ' capitalises it into one, which mangles the declaration.
            Dim partialSerials As New List(Of String)
            Dim partsTotal As Integer = 0

            For Each dr As DataRow In rows.Rows
                Dim linked As Integer = Convert.ToInt32(dr("PartsLinked"))
                partsTotal = Convert.ToInt32(dr("PartsTotal"))
                If linked >= partsTotal AndAlso partsTotal > 0 Then
                    complete += 1
                ElseIf linked = 0 Then
                    notLinked += 1
                Else
                    partialSerials.Add(dr("SerialNumber").ToString() & " (" & linked & " of " & partsTotal & ")")
                End If
            Next

            lstLog.Items.Clear()
            For Each s As String In partialSerials
                lstLog.Items.Add("INCOMPLETE  " & s)
            Next

            Dim msg As String = "Work order " & currentWoNumber & " - " & rows.Rows.Count & " serials, " &
                                partsTotal & " component part numbers" & vbCrLf & vbCrLf &
                                complete & " fully linked (all " & partsTotal & " parts)" & vbCrLf &
                                partialSerials.Count & " partially linked" & vbCrLf &
                                notLinked & " not linked at all"

            If partialSerials.Count > 0 Then
                msg = msg & vbCrLf & vbCrLf & "The partially linked serials are listed under 'This session'. " &
                            "These would show a customer some components but not others."
            ElseIf notLinked = 0 Then
                msg = msg & vbCrLf & vbCrLf & "Every board carries every part number."
            End If

            MsgBox(msg, MsgBoxStyle.Information, "Completeness")
        Catch ex As Exception
            Logger.WriteException(ex.Message, "FrmBackendTraceManualLink.btnCheck_Click")
            MsgBox("Could not check completeness: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnClearCpn_Click(sender As Object, e As EventArgs)
        If Not isAllowed OrElse currentWoId = 0 OrElse currentCpn.Length = 0 Then Exit Sub

        If MsgBox("Remove ALL backend traceability links for part " & currentCpn &
                  " on work order " & currentWoNumber & "?" & vbCrLf & vbCrLf &
                  "Use this to undo links created against the wrong date code. The serials " &
                  "become unlinked and can then be scanned onto the correct reel.",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Exclamation, "Clear Links") <> MsgBoxResult.Yes Then
            Exit Sub
        End If

        Try
            Me.Cursor = Cursors.WaitCursor
            Dim removed As Integer = mySig.DeleteLinksForCpn(currentWoId, currentCpn)
            UnarmCpn(currentCpn)
            RefreshCpns()
            RefreshReels()
            MsgBox(removed & " link(s) removed for " & currentCpn & ".", MsgBoxStyle.Information)
        Catch ex As Exception
            Logger.WriteException(ex.Message, "FrmBackendTraceManualLink.btnClearCpn_Click")
            MsgBox("Could not clear links: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    ' ================= helpers =================

    ' BlockedUnblockedSerialNumbers.Remarks is varchar(250); overrunning it throws
    ' "String or binary data would be truncated" and rolls the link back with it.
    ' DO NOT use Left() here - inside a Form that resolves to Control.Left (an Integer
    ' property), not Microsoft.VisualBasic.Strings.Left, and fails to compile with BC32016.
    Private Function ClampRemark(text As String) As String
        If text Is Nothing Then Return ""
        If text.Length <= 250 Then Return text
        Return text.Substring(0, 250)
    End Function

    Private Function SafeCell(row As DataGridViewRow, columnName As String) As String
        If row Is Nothing OrElse row.DataGridView Is Nothing Then Return ""
        If Not row.DataGridView.Columns.Contains(columnName) Then Return ""
        Dim v As Object = row.Cells(columnName).Value
        If v Is Nothing OrElse IsDBNull(v) Then Return ""
        Return v.ToString()
    End Function

End Class
