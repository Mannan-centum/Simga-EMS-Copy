Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' RMA inwarding detail page for a single RMA.
''' The header is read back from RMA_TrackerDetails. Project and Received Qty are always
''' read-only (Received Qty is derived from the scanned rows); Recive date, ERO No and BOE are
''' correctable until the RMA is submitted; Demand loading and Routing completion are editable
''' flags on that same header row. The grid captures one line per received unit and is saved to
''' RMA_TrackerDetails_Items with RMAID as the foreign key.
'''
''' Scanning a serial into "Received serial number" auto-fills Product code, Project
''' discription and Closed date from the unit's work order, and Inward date from the RMA's
''' Recive date. Product code and Project discription are never typed by hand; Closed date and
''' Inward date are auto-filled but may be corrected until submission.
'''
''' Save as Draft stores the rows with no batch id. Submit allocates the batch id
''' (project prefix + running 2-digit sequence, e.g. A16-01), stamps it on every row and
''' stamps RMA_TrackerDetails.Submittiondate.
'''
''' Submission locks the batch it applied to, not the RMA. An issued batch is history: it is
''' shown read-only, and so are the RMA-level Recive date / ERO No / BOE. More units can still
''' be received against the same RMA by picking "(new batch)" in the Batch ID list, which opens
''' a fresh editable sheet with Save as Draft and Submit live. Saves are therefore scoped to
''' the batch on screen - see SigmaDataHandler.SaveRmaTrackerItems, which must never go back to
''' deleting every row for the RMA. The Action column's "-" deletes a single unit straight
''' through to the database and works on any batch.
''' Code-only form (no designer) - controls built in InitUI().
''' </summary>
Friend Class FrmRmaInwardingDetail
    Inherits Form

    Private ReadOnly mySig As SigmaDataHandler
    Private ReadOnly rmaId As Integer

    ''' <summary>Suffix marking the one entry in the Batch ID picker that is not yet issued.</summary>
    Private Const NewBatchSuffix As String = "   (new batch)"

    Private txtProject As TextBox
    Private txtReceivedQty As TextBox
    Private cmbBatchId As ComboBox
    Private txtEroNo As TextBox
    Private txtBoe As TextBox
    Private dtpReceiveDate As DateTimePicker
    Private chkDemandLoading As CheckBox
    Private lblDemandLoadingStamp As Label
    Private chkRoutingCompletion As CheckBox
    Private lblRoutingCompletionStamp As Label
    Private dgvItems As DataGridView
    Private btnSaveDraft As Button
    Private btnSubmit As Button
    Private lblStatus As Label

    Private headerProject As String = ""
    Private headerCategory As String = ""
    Private headerReceiveDate As Object = DBNull.Value
    Private currentBatchId As String = ""
    ''' <summary>
    ''' False while the batch on screen holds rows filed against a different RMA - saving
    ''' replaces rows by RMAID, so editing another RMA's batch here would re-file its units.
    ''' </summary>
    Private selectedBatchOwnedByThisRma As Boolean = True
    Private headerLoaded As Boolean = False
    Private isSubmitted As Boolean = False
    Private canEdit As Boolean = True
    Private suppressBatchChange As Boolean = False
    Private lastBatchSelection As String = ""
    ''' <summary>When Demand loading was ticked - a Date, or DBNull while unticked.</summary>
    Private demandLoadingStamp As Object = DBNull.Value
    Private suppressDemandStamp As Boolean = False
    ''' <summary>When Routing completion was ticked - a Date, or DBNull while unticked.</summary>
    Private routingCompletionStamp As Object = DBNull.Value
    Private suppressRoutingStamp As Boolean = False
    ''' <summary>
    ''' RMA_TrackerDetails.Submittiondate - the moment this RMA was submitted from this page,
    ''' or DBNull while it is still open. It is the single gate on the whole page: while it is
    ''' NULL the operator may scan, correct Recive date / ERO No / BOE and the per-row Closed
    ''' date / Inward date, save drafts and submit; once it is stamped everything is frozen and
    ''' only the Action column's "-" still works. isSubmitted mirrors it - see ApplySubmittedState.
    ''' </summary>
    Private submissionStamp As Object = DBNull.Value

    Public Sub New(handler As SigmaDataHandler, id As Integer)
        mySig = handler
        rmaId = id
        InitUI()
        headerLoaded = LoadHeader()
        If headerLoaded Then
            LoadItems()
            ' Runs last: LoadItems ends in UpdateStatus, which would otherwise overwrite the
            ' submitted-record message with the scanned-unit count.
            ApplySubmittedState()
        End If
    End Sub

    ''' <summary>
    ''' The header load runs in the constructor, before this form has a window handle, so a
    ''' failure cannot close the form there. Close once it is actually on screen instead.
    ''' </summary>
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        If Not headerLoaded Then
            Me.Close()
            Exit Sub
        End If

        ' Told once on opening, not just shown in the status line: the operator needs to know
        ' why the buttons are dead before trying to use them.
        If isSubmitted Then
            Dim stampText As String = ""
            If Not IsDBNull(submissionStamp) Then
                stampText = vbCrLf & "Submitted on : " &
                            Convert.ToDateTime(submissionStamp).ToString("dd-MMM-yyyy HH:mm")
            End If
            MsgBox("This RMA has already been submitted." & stampText &
                   If(currentBatchId.Length > 0, vbCrLf & "Batch ID     : " & currentBatchId, "") &
                   vbCrLf & vbCrLf &
                   "The submitted batch is shown read-only, and the Recive date, ERO No and BOE" & vbCrLf &
                   "are locked. To receive more units, pick the new batch in the Batch ID list -" & vbCrLf &
                   "Save as Draft and Submit work for that batch." & vbCrLf & vbCrLf &
                   "To take a unit off a batch, use the ""-"" button in the Action column.",
                   MsgBoxStyle.Information, "Already Submitted")
        End If
    End Sub

#Region "UI"

    Private Sub InitUI()
        Me.Text = "RMA Inwarding - Details"
        Me.StartPosition = FormStartPosition.CenterParent
        ' Wide enough for the full column set including Action, so the grid does not open with
        ' a horizontal scrollbar hiding the button the operator is looking for.
        Me.ClientSize = New Size(1020, 600)
        Me.MinimumSize = New Size(860, 520)

        ' ---- header: left block ----
        txtProject = HeaderBox(150, 20, 210)
        txtReceivedQty = HeaderBox(150, 52, 210)
        cmbBatchId = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(150, 84),
            .Size = New Size(210, 24),
            .MaxDropDownItems = 15
        }
        AddHandler cmbBatchId.SelectedIndexChanged, AddressOf cmbBatchId_SelectedIndexChanged

        ' ---- header: right block ----
        ' ERO No / BOE / Recive date are correctable until submission, so unlike the other
        ' header boxes they are not permanently read-only - SetHeaderEditable drives them.
        txtEroNo = HeaderBox(620, 20, 210)
        txtEroNo.MaxLength = 100
        txtBoe = HeaderBox(620, 52, 210)
        txtBoe.MaxLength = 100

        ' ShowCheckBox so a record with no Recive date can round-trip as NULL rather than
        ' silently acquiring today's date the first time the page is saved.
        dtpReceiveDate = New DateTimePicker() With {
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd-MMM-yyyy",
            .Location = New Point(620, 84),
            .Size = New Size(210, 24),
            .ShowCheckBox = True,
            .MaxDate = Date.Today,
            .Value = Date.Today
        }
        AddHandler dtpReceiveDate.ValueChanged, AddressOf dtpReceiveDate_ValueChanged

        chkDemandLoading = New CheckBox() With {
            .Text = "", .AutoSize = True, .Location = New Point(624, 118)}
        AddHandler chkDemandLoading.CheckedChanged, AddressOf chkDemandLoading_CheckedChanged

        lblDemandLoadingStamp = New Label() With {
            .Text = "",
            .AutoSize = True,
            .ForeColor = Color.DimGray,
            .Location = New Point(648, 120)
        }

        chkRoutingCompletion = New CheckBox() With {
            .Text = "", .AutoSize = True, .Location = New Point(624, 148)}
        AddHandler chkRoutingCompletion.CheckedChanged, AddressOf chkRoutingCompletion_CheckedChanged

        lblRoutingCompletionStamp = New Label() With {
            .Text = "",
            .AutoSize = True,
            .ForeColor = Color.DimGray,
            .Location = New Point(648, 150)
        }

        ' ---- item grid ----
        dgvItems = New DataGridView() With {
            .Location = New Point(20, 190),
            .Size = New Size(980, 340),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .AllowUserToAddRows = True,
            .AllowUserToDeleteRows = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.CellSelect,
            .BackgroundColor = Color.White
        }

        Dim colSlNo As New DataGridViewTextBoxColumn() With {
            .HeaderText = "Sl no", .Name = "SlNo", .Width = 55, .ReadOnly = True}
        Dim colProductCode As New DataGridViewTextBoxColumn() With {
            .HeaderText = "Product code", .Name = "ProductCode", .Width = 165, .ReadOnly = True}
        Dim colDescription As New DataGridViewTextBoxColumn() With {
            .HeaderText = "Project discription", .Name = "Description", .Width = 230, .ReadOnly = True}
        Dim colSerial As New DataGridViewTextBoxColumn() With {
            .HeaderText = "Received serial number", .Name = "Serial", .Width = 190, .MaxInputLength = 100}
        ' Closed date / Inward date are auto-filled from the scan but stay correctable until
        ' submission, so they are not permanently read-only - SetHeaderEditable drives them.
        ' Closed date is picked from a calendar rather than typed, so a correction cannot be
        ' entered in a format the grid then rejects.
        Dim colClosedDate As New CalendarColumn() With {
            .HeaderText = "Closed date", .Name = "ClosedDate", .Width = 125,
            .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "dd-MMM-yyyy"}}
        Dim colInwardDate As New DataGridViewTextBoxColumn() With {
            .HeaderText = "Inward date", .Name = "InwardDate", .Width = 125, .MaxInputLength = 30,
            .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "dd-MMM-yyyy"}}

        ' Action: one "-" button per row that deletes that unit from the table. Live whether or
        ' not the RMA is submitted - see dgvItems_CellContentClick.
        Dim colAction As New DataGridViewButtonColumn() With {
            .HeaderText = "Action", .Name = "Action", .Width = 60,
            .Text = "-", .UseColumnTextForButtonValue = True,
            .FlatStyle = FlatStyle.Standard}

        dgvItems.Columns.AddRange(New DataGridViewColumn() {colSlNo, colProductCode, colDescription,
                                                            colSerial, colClosedDate, colInwardDate,
                                                            colAction})

        ' The columns that are never typed are greyed, so it is obvious which cells are entry.
        For Each name As String In New String() {"SlNo", "ProductCode", "Description"}
            dgvItems.Columns(name).DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245)
        Next

        AddHandler dgvItems.CellEndEdit, AddressOf dgvItems_CellEndEdit
        AddHandler dgvItems.UserDeletedRow, AddressOf dgvItems_UserDeletedRow
        AddHandler dgvItems.CellContentClick, AddressOf dgvItems_CellContentClick

        lblStatus = New Label() With {
            .Text = "",
            .AutoSize = True,
            .ForeColor = Color.DimGray,
            .Location = New Point(20, 548),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }

        btnSaveDraft = New Button() With {
            .Text = "Save as Draft",
            .Location = New Point(700, 542),
            .Size = New Size(120, 32),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        }
        AddHandler btnSaveDraft.Click, AddressOf btnSaveDraft_Click

        btnSubmit = New Button() With {
            .Text = "Submit",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Location = New Point(832, 542),
            .Size = New Size(120, 32),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        }
        AddHandler btnSubmit.Click, AddressOf btnSubmit_Click

        Me.Controls.AddRange(New Control() {
            HeaderLabel("Project", 20, 23), txtProject,
            HeaderLabel("Received Qty", 20, 55), txtReceivedQty,
            HeaderLabel("Batch ID", 20, 87), cmbBatchId,
            HeaderLabel("ERO No", 490, 23), txtEroNo,
            HeaderLabel("BOE", 490, 55), txtBoe,
            HeaderLabel("Recive date", 490, 87), dtpReceiveDate,
            HeaderLabel("Demand loading", 490, 119), chkDemandLoading, lblDemandLoadingStamp,
            HeaderLabel("Routing completion", 490, 149), chkRoutingCompletion, lblRoutingCompletionStamp,
            dgvItems, lblStatus, btnSaveDraft, btnSubmit})
    End Sub

    Private Function HeaderLabel(text As String, x As Integer, y As Integer) As Label
        Return New Label() With {.Text = text, .AutoSize = True, .Location = New Point(x, y)}
    End Function

    Private Function HeaderBox(x As Integer, y As Integer, width As Integer) As TextBox
        Return New TextBox() With {
            .Location = New Point(x, y),
            .Size = New Size(width, 24),
            .ReadOnly = True,
            .BackColor = Color.FromArgb(245, 245, 245),
            .BorderStyle = BorderStyle.FixedSingle
        }
    End Function

#End Region

#Region "Load"

    ''' <summary>
    ''' Fills the read-only header from RMA_TrackerDetails.
    ''' Returns False when the RMA is missing or unreadable, which closes the page in OnShown.
    ''' </summary>
    Private Function LoadHeader() As Boolean
        Try
            Dim dt As DataTable = mySig.GetRmaTrackerDetailById(rmaId)
            If dt.Rows.Count = 0 Then
                MsgBox("RMA " & rmaId & " could not be found.", MsgBoxStyle.Exclamation)
                Return False
            End If

            Dim row As DataRow = dt.Rows(0)
            headerProject = FieldText(row("Project"))
            headerCategory = FieldText(row("RecivedateCategory"))
            headerReceiveDate = row("Recivedate")

            txtProject.Text = headerProject
            txtEroNo.Text = FieldText(row("ERONo"))
            txtBoe.Text = FieldText(row("BOE"))
            ShowReceiveDate(row("Recivedate"))
            ' Received Qty is derived from the scanned rows, so UpdateStatus fills it - not the
            ' stored column, which would be stale until the next save.

            ' Restoring the tick must not be mistaken for the operator ticking it now, which
            ' would overwrite the stored stamp with the current time.
            suppressDemandStamp = True
            chkDemandLoading.Checked = IsYes(FieldText(row("Demandloading")))
            suppressDemandStamp = False
            demandLoadingStamp = row("DemandloadingDatetimeStamp")
            ShowDemandLoadingStamp()

            suppressRoutingStamp = True
            chkRoutingCompletion.Checked = IsYes(FieldText(row("Routingcompletion")))
            suppressRoutingStamp = False
            routingCompletionStamp = row("RoutingCompletionDatetimeStamp")
            ShowRoutingCompletionStamp()

            ' A NULL Submittiondate means this RMA has not been submitted yet, which is what
            ' keeps the correctable fields open - see ApplySubmittedState.
            submissionStamp = row("Submittiondate")
            isSubmitted = Not IsDBNull(submissionStamp)

            currentBatchId = mySig.GetRmaBatchId(rmaId)
            LoadBatchIds()
            Me.Text = "RMA Inwarding - Details (RMA " & rmaId & ")"
            Return True
        Catch ex As Exception
            MsgBox("Could not load the RMA header: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Ticking Demand loading stamps the moment it happened and shows it beside the box;
    ''' clearing the tick removes the stamp so it can never outlive the flag it belongs to.
    ''' The value is written to RMA_TrackerDetails.DemandloadingDatetimeStamp on save.
    ''' </summary>
    Private Sub chkDemandLoading_CheckedChanged(sender As Object, e As EventArgs)
        If suppressDemandStamp Then Exit Sub

        If chkDemandLoading.Checked Then
            demandLoadingStamp = Date.Now
        Else
            demandLoadingStamp = DBNull.Value
        End If
        ShowDemandLoadingStamp()
    End Sub

    Private Sub ShowDemandLoadingStamp()
        If demandLoadingStamp Is Nothing OrElse IsDBNull(demandLoadingStamp) Then
            lblDemandLoadingStamp.Text = ""
        Else
            lblDemandLoadingStamp.Text = Convert.ToDateTime(demandLoadingStamp).ToString("dd-MMM-yyyy HH:mm")
        End If
    End Sub

    ''' <summary>
    ''' Same contract as Demand loading: ticking Routing completion stamps the moment it
    ''' happened and shows it beside the box, clearing the tick removes the stamp.
    ''' The value is written to RMA_TrackerDetails.RoutingCompletionDatetimeStamp on save.
    ''' </summary>
    Private Sub chkRoutingCompletion_CheckedChanged(sender As Object, e As EventArgs)
        If suppressRoutingStamp Then Exit Sub

        If chkRoutingCompletion.Checked Then
            routingCompletionStamp = Date.Now
        Else
            routingCompletionStamp = DBNull.Value
        End If
        ShowRoutingCompletionStamp()
    End Sub

    Private Sub ShowRoutingCompletionStamp()
        If routingCompletionStamp Is Nothing OrElse IsDBNull(routingCompletionStamp) Then
            lblRoutingCompletionStamp.Text = ""
        Else
            lblRoutingCompletionStamp.Text = Convert.ToDateTime(routingCompletionStamp).ToString("dd-MMM-yyyy HH:mm")
        End If
    End Sub

    ''' <summary>
    ''' Shows a stored Recive date in the picker. An unticked box means NULL, so a record that
    ''' never carried a date does not silently acquire today's on the next save. A stored date
    ''' later than today (only possible on legacy data) pushes MaxDate out rather than throwing.
    ''' </summary>
    Private Sub ShowReceiveDate(value As Object)
        If value Is Nothing OrElse IsDBNull(value) Then
            dtpReceiveDate.Checked = False
            Exit Sub
        End If

        Dim stored As Date = Convert.ToDateTime(value).Date
        If stored > dtpReceiveDate.MaxDate Then dtpReceiveDate.MaxDate = stored
        dtpReceiveDate.Value = stored
        dtpReceiveDate.Checked = True
    End Sub

    ''' <summary>The Recive date currently on screen - a Date, or DBNull when unticked.</summary>
    Private Function CurrentReceiveDate() As Object
        If Not dtpReceiveDate.Checked Then Return DBNull.Value
        Return dtpReceiveDate.Value.Date
    End Function

    ''' <summary>
    ''' Inward date defaults to the RMA's Recive date, so correcting the date has to update what
    ''' the next scan will use. Rows already on screen keep the date they were filled with -
    ''' they are editable in their own right, and silently rewriting them would undo a
    ''' deliberate per-row correction.
    ''' </summary>
    Private Sub dtpReceiveDate_ValueChanged(sender As Object, e As EventArgs)
        headerReceiveDate = CurrentReceiveDate()
    End Sub

    ''' <summary>
    ''' Fills the Batch ID picker with every batch already issued for this RMA's project, plus
    ''' one not-yet-issued entry marked "(new batch)". Picking an existing batch adds this RMA
    ''' to it; picking the new one allocates the next number in the project's sequence.
    ''' Defaults to the RMA's own batch when it already has one, otherwise to the new batch.
    ''' </summary>
    Private Sub LoadBatchIds()
        Try
            ' Selecting items in code must not be mistaken for the operator changing the batch.
            suppressBatchChange = True
            cmbBatchId.Items.Clear()

            For Each existing As String In mySig.GetRmaBatchIdsForProject(headerProject)
                cmbBatchId.Items.Add(existing)
            Next

            Dim nextId As String = mySig.GetNextRmaBatchId(headerProject)
            If nextId.Length > 0 Then cmbBatchId.Items.Add(nextId & NewBatchSuffix)

            If currentBatchId.Length > 0 AndAlso cmbBatchId.Items.Contains(currentBatchId) Then
                cmbBatchId.SelectedItem = currentBatchId
            ElseIf cmbBatchId.Items.Count > 0 Then
                cmbBatchId.SelectedIndex = cmbBatchId.Items.Count - 1
            End If
            lastBatchSelection = FieldText(cmbBatchId.SelectedItem)
        Catch ex As Exception
            MsgBox("Could not load the batch list: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            suppressBatchChange = False
        End Try
    End Sub

    ''' <summary>
    ''' Switching the batch reloads the grid to match: an existing batch shows the rows filed
    ''' under it, the "(new batch)" entry shows an empty sheet ready for scanning.
    ''' Confirms first when rows are on screen, so a stray click cannot discard a scan session.
    ''' </summary>
    Private Sub cmbBatchId_SelectedIndexChanged(sender As Object, e As EventArgs)
        If suppressBatchChange Then Exit Sub

        ' Only worth warning about when the rows on screen could actually have unsaved edits -
        ' a read-only batch being viewed has nothing to lose.
        If canEdit AndAlso CommittedRowCount() > 0 Then
            If MsgBox("Changing the batch will replace the rows currently on screen." & vbCrLf &
                      "Anything not saved will be lost. Continue?",
                      MsgBoxStyle.OkCancel Or MsgBoxStyle.Question, "Change Batch") <> MsgBoxResult.Ok Then
                suppressBatchChange = True
                cmbBatchId.SelectedItem = lastBatchSelection
                suppressBatchChange = False
                Exit Sub
            End If
        End If

        lastBatchSelection = FieldText(cmbBatchId.SelectedItem)
        LoadItemsForSelectedBatch()
    End Sub

    ''' <summary>
    ''' Loads the rows belonging to the selected batch. A batch filed against a different RMA is
    ''' shown read-only - saving replaces rows by RMAID, so editing another RMA's batch here
    ''' would re-file its units under this one.
    ''' </summary>
    Private Sub LoadItemsForSelectedBatch()
        Try
            dgvItems.Rows.Clear()
            selectedBatchOwnedByThisRma = True

            Dim batch As String = SelectedBatchId()
            If IsNewBatchSelected() OrElse batch.Length = 0 Then
                ' The new batch is not empty by definition - a draft saved against it carries no
                ' batch id yet, so those rows are shown here rather than being stranded.
                LoadUnbatchedItems()
                RenumberRows()
                SetGridEditable(True)
                UpdateStatus()
                Exit Sub
            End If

            Dim dt As DataTable = mySig.GetRmaTrackerItemsByBatch(batch)
            For Each row As DataRow In dt.Rows
                If IsDBNull(row("RMAID")) OrElse Convert.ToInt32(row("RMAID")) <> rmaId Then
                    selectedBatchOwnedByThisRma = False
                End If
                AddItemRow(row)
            Next

            RenumberRows()
            SetGridEditable(IsSelectedBatchEditable())
            UpdateStatus()

            If Not selectedBatchOwnedByThisRma Then
                lblStatus.ForeColor = Color.DarkOrange
                lblStatus.Text = "Batch " & batch & " is filed against another RMA - shown read-only."
            End If
        Catch ex As Exception
            MsgBox("Could not load the batch items: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ''' <summary>
    ''' Loads this RMA's rows that carry no batch id - the working draft for a batch that has
    ''' not been issued yet.
    ''' </summary>
    Private Sub LoadUnbatchedItems()
        Dim dt As DataTable = mySig.GetRmaTrackerItems(rmaId)
        For Each row As DataRow In dt.Rows
            If FieldText(row("BatchID")).Trim().Length = 0 Then AddItemRow(row)
        Next
    End Sub

    ''' <summary>
    ''' Applies the submitted/open state to the whole page. Submission is the point after which
    ''' the record stops being editable: while Submittiondate is NULL the operator may scan, fix
    ''' Recive date / ERO No / BOE and the per-row Closed date / Inward date, save drafts and
    ''' submit; once it is stamped the page is frozen and the Action column's "-" is the only
    ''' change still possible.
    ''' Called after every load and every save, so the two states can never drift apart.
    ''' </summary>
    Private Sub ApplySubmittedState()
        ' The RMA-level header fields are settled at submission and never reopen, even while a
        ' further batch is being entered - they describe the consignment, not the batch.
        SetHeaderEditable(Not isSubmitted)
        SetGridEditable(IsSelectedBatchEditable())

        If Not isSubmitted Then Exit Sub

        chkDemandLoading.Enabled = False
        chkRoutingCompletion.Enabled = False
        ' The batch picker stays live: a submitted RMA can still start a new batch.
        cmbBatchId.Enabled = True
        ShowSubmittedStatus()
    End Sub

    ''' <summary>
    ''' True when the batch on screen may be edited. Submission locks the batch it applied to,
    ''' not the RMA: an already-issued batch is history and is shown read-only, while the
    ''' "(new batch)" entry is a fresh sheet and stays fully editable, which is what lets units
    ''' be added to a submitted RMA under a new batch id.
    ''' </summary>
    Private Function IsSelectedBatchEditable() As Boolean
        If IsNewBatchSelected() Then Return True
        If Not selectedBatchOwnedByThisRma Then Return False
        Return Not isSubmitted
    End Function

    ''' <summary>
    ''' The locked-record notice. Set from more than one place because UpdateStatus rewrites
    ''' the same label with the scanned-unit count.
    ''' </summary>
    Private Sub ShowSubmittedStatus()
        If Not isSubmitted Then Exit Sub

        If IsNewBatchSelected() Then
            lblStatus.ForeColor = Color.DarkGreen
            lblStatus.Text = "New batch - " & ScannedCountText() &
                             ". Save as Draft, or Submit to issue the batch id."
            Exit Sub
        End If

        Dim stampText As String = ""
        If Not IsDBNull(submissionStamp) Then
            stampText = " on " & Convert.ToDateTime(submissionStamp).ToString("dd-MMM-yyyy HH:mm")
        End If

        lblStatus.ForeColor = Color.DarkOrange
        lblStatus.Text = "Already submitted" & stampText &
                         If(currentBatchId.Length > 0, " - batch " & currentBatchId, "") &
                         " shown read-only. Pick the new batch to add more units."
    End Sub

    ''' <summary>
    ''' Opens or locks the three RMA-level header fields, which are correctable only until the
    ''' RMA is submitted. Read-only rather than disabled, so a locked value can still be read
    ''' and copied off the screen.
    ''' </summary>
    Private Sub SetHeaderEditable(editable As Boolean)
        Dim back As Color = If(editable, Color.White, Color.FromArgb(245, 245, 245))

        txtEroNo.ReadOnly = Not editable
        txtEroNo.BackColor = back
        txtBoe.ReadOnly = Not editable
        txtBoe.BackColor = back
        dtpReceiveDate.Enabled = editable
    End Sub

    ''' <summary>
    ''' Enables or disables entry for the batch on screen. The per-row Closed date / Inward date
    ''' follow this gate rather than the header's: rows being scanned into a new batch are new
    ''' work and stay correctable even when the RMA itself was submitted long ago.
    ''' Product code / Project discription / Sl no stay permanently read-only - setting
    ''' DataGridView.ReadOnly would silently undo that.
    ''' </summary>
    Private Sub SetGridEditable(editable As Boolean)
        canEdit = editable
        Dim back As Color = If(editable, Color.White, Color.FromArgb(245, 245, 245))

        dgvItems.Columns("Serial").ReadOnly = Not editable
        dgvItems.Columns("ClosedDate").ReadOnly = Not editable
        dgvItems.Columns("InwardDate").ReadOnly = Not editable
        dgvItems.Columns("ClosedDate").DefaultCellStyle.BackColor = back
        dgvItems.Columns("InwardDate").DefaultCellStyle.BackColor = back
        dgvItems.AllowUserToAddRows = editable
        dgvItems.AllowUserToDeleteRows = editable
        btnSaveDraft.Enabled = editable
        btnSubmit.Enabled = editable
    End Sub

    Private Function CommittedRowCount() As Integer
        Dim n As Integer = 0
        For Each gridRow As DataGridViewRow In dgvItems.Rows
            If Not gridRow.IsNewRow Then n += 1
        Next
        Return n
    End Function

    ''' <summary>
    ''' Appends one stored item row to the grid. RMAID_Items is kept on the row's Tag so the
    ''' Action column can delete exactly that row rather than matching on serial number.
    ''' </summary>
    Private Sub AddItemRow(row As DataRow)
        Dim index As Integer = dgvItems.Rows.Add()
        Dim gridRow As DataGridViewRow = dgvItems.Rows(index)
        If row.Table.Columns.Contains("RMAID_Items") AndAlso Not IsDBNull(row("RMAID_Items")) Then
            gridRow.Tag = Convert.ToInt32(row("RMAID_Items"))
        End If
        gridRow.Cells("ProductCode").Value = FieldText(row("ProductCode"))
        gridRow.Cells("Description").Value = FieldText(row("Projectdiscription"))
        gridRow.Cells("Serial").Value = FieldText(row("Receivedserialnumber"))
        If Not IsDBNull(row("Closeddate")) Then gridRow.Cells("ClosedDate").Value = Convert.ToDateTime(row("Closeddate"))
        If Not IsDBNull(row("Inwarddate")) Then gridRow.Cells("InwardDate").Value = Convert.ToDateTime(row("Inwarddate"))
    End Sub

    ''' <summary>
    ''' The selected batch id with the "(new batch)" marker stripped off.
    ''' </summary>
    Private Function SelectedBatchId() As String
        Dim display As String = FieldText(cmbBatchId.SelectedItem).Trim()
        Dim marker As String = NewBatchSuffix.Trim()
        If display.EndsWith(marker) Then
            Return display.Substring(0, display.Length - marker.Length).Trim()
        End If
        Return display
    End Function

    ''' <summary>True when the operator picked the not-yet-issued batch.</summary>
    Private Function IsNewBatchSelected() As Boolean
        Return FieldText(cmbBatchId.SelectedItem).Trim().EndsWith(NewBatchSuffix.Trim())
    End Function

    ''' <summary>
    ''' Loads this RMA's own saved rows on open. Deliberately keyed on RMAID, not on the batch:
    ''' a draft is stored with no batch id, so a batch-keyed load would hide it.
    ''' </summary>
    Private Sub LoadItems()
        Try
            ' A submitted RMA may hold more than one batch, so it opens on the batch the picker
            ' selected rather than on every row it owns - mixing batches in one grid would let a
            ' save re-file them under whichever batch happened to be selected.
            If isSubmitted Then
                LoadItemsForSelectedBatch()
                Exit Sub
            End If

            Dim dt As DataTable = mySig.GetRmaTrackerItems(rmaId)
            dgvItems.Rows.Clear()

            For Each row As DataRow In dt.Rows
                AddItemRow(row)
            Next

            RenumberRows()
            UpdateStatus()
        Catch ex As Exception
            MsgBox("Could not load the RMA items: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

#End Region

#Region "Serial scan"

    ''' <summary>
    ''' When a serial is scanned or typed, look it up and fill the read-only columns.
    ''' Rejects a serial that is unknown to Sigma or already present on another row.
    ''' </summary>
    Private Sub dgvItems_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Exit Sub

        Dim columnName As String = dgvItems.Columns(e.ColumnIndex).Name
        ' Closed date is not checked here - its calendar editing control can only produce a
        ' real date or a blank, so there is nothing to reject.
        If columnName = "InwardDate" Then
            ValidateDateCell(dgvItems.Rows(e.RowIndex), columnName)
            Exit Sub
        End If

        If columnName <> "Serial" Then Exit Sub

        Dim gridRow As DataGridViewRow = dgvItems.Rows(e.RowIndex)
        Dim serial As String = FieldText(gridRow.Cells("Serial").Value).Trim()

        If serial.Length = 0 Then
            ClearLookupCells(gridRow)
            RenumberRows()
            UpdateStatus()
            Exit Sub
        End If

        gridRow.Cells("Serial").Value = serial

        If IsDuplicateSerial(serial, e.RowIndex) Then
            MsgBox("Serial number " & serial & " has already been added to this RMA.", MsgBoxStyle.Exclamation)
            gridRow.Cells("Serial").Value = Nothing
            ClearLookupCells(gridRow)
            UpdateStatus()
            Exit Sub
        End If

        Try
            Dim info As DataTable = mySig.GetSerialInfoForRma(serial)
            If info.Rows.Count = 0 Then
                MsgBox("Serial number " & serial & " was not found in Sigma. Please check the scan.",
                       MsgBoxStyle.Exclamation)
                gridRow.Cells("Serial").Value = Nothing
                ClearLookupCells(gridRow)
                UpdateStatus()
                Exit Sub
            End If

            Dim found As DataRow = info.Rows(0)
            Dim productCode As String = FieldText(found("ProductCode"))

            ' A product code carries its project code as the first three characters, so a unit
            ' from another project is caught before it is ever added to this RMA.
            If Not BelongsToThisProject(productCode) Then
                MsgBox("Serial number " & serial & " does not belong to this project." & vbCrLf & vbCrLf &
                       "Project      : " & headerProject & vbCrLf &
                       "Product code : " & productCode,
                       MsgBoxStyle.Exclamation, "Wrong Project")
                gridRow.Cells("Serial").Value = Nothing
                ClearLookupCells(gridRow)
                UpdateStatus()
                Exit Sub
            End If

            gridRow.Cells("ProductCode").Value = productCode
            gridRow.Cells("Description").Value = FieldText(found("ProductDescription"))
            If IsDBNull(found("ClosedDate")) Then
                gridRow.Cells("ClosedDate").Value = Nothing
            Else
                gridRow.Cells("ClosedDate").Value = Convert.ToDateTime(found("ClosedDate"))
            End If
            ' Inward date is the date this RMA was received - the same for every unit on it.
            If IsDBNull(headerReceiveDate) Then
                gridRow.Cells("InwardDate").Value = Nothing
            Else
                gridRow.Cells("InwardDate").Value = Convert.ToDateTime(headerReceiveDate)
            End If
        Catch ex As Exception
            MsgBox("Could not look up serial number " & serial & ": " & ex.Message, MsgBoxStyle.Critical)
            ClearLookupCells(gridRow)
        End Try

        RenumberRows()
        UpdateStatus()
    End Sub

    Private Sub dgvItems_UserDeletedRow(sender As Object, e As DataGridViewRowEventArgs)
        RenumberRows()
        UpdateStatus()
    End Sub

    ''' <summary>
    ''' Turns a typed Closed date / Inward date into a real Date, or rejects it. The cell is
    ''' stored as a Date rather than the typed text so the column's dd-MMM-yyyy format applies
    ''' and CollectItems can hand it straight to SQL Server; an unparseable entry is cleared
    ''' rather than left on screen looking saved. A blank cell is allowed - both columns are
    ''' nullable, and a unit whose work order never closed genuinely has no closed date.
    ''' </summary>
    Private Sub ValidateDateCell(gridRow As DataGridViewRow, columnName As String)
        Dim cell As DataGridViewCell = gridRow.Cells(columnName)
        Dim text As String = FieldText(cell.Value).Trim()

        If text.Length = 0 Then
            cell.Value = Nothing
            Exit Sub
        End If

        Dim parsed As Date
        If Date.TryParse(text, parsed) Then
            cell.Value = parsed.Date
        Else
            MsgBox(dgvItems.Columns(columnName).HeaderText & " could not be read as a date: " & text &
                   vbCrLf & vbCrLf & "Please enter it as dd-MMM-yyyy, for example 09-Aug-2026.",
                   MsgBoxStyle.Exclamation)
            cell.Value = Nothing
        End If
    End Sub

    ''' <summary>
    ''' The Action column's "-" deletes the whole unit row from RMA_TrackerDetails_Items, and
    ''' then from the grid. It works whether or not the RMA has been submitted - on a submitted
    ''' record it is the only correction left, and on an open one it saves reaching for the
    ''' grid's own row delete.
    ''' The delete is written straight through rather than waiting for a save, so a submitted
    ''' record (which has no Save as Draft to press) can be corrected at all. That makes the
    ''' confirmation the only chance to stop it.
    ''' </summary>
    Private Sub dgvItems_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        If dgvItems.Columns(e.ColumnIndex).Name <> "Action" Then Exit Sub

        Dim gridRow As DataGridViewRow = dgvItems.Rows(e.RowIndex)
        If gridRow.IsNewRow Then Exit Sub

        ' Only a stored row can be deleted by id. A row scanned but not yet saved has no id, so
        ' removing it from the grid is the whole job.
        Dim itemId As Integer = -1
        If gridRow.Tag IsNot Nothing Then itemId = Convert.ToInt32(gridRow.Tag)

        Dim serial As String = FieldText(gridRow.Cells("Serial").Value).Trim()
        If MsgBox("Delete this unit from the RMA?" & vbCrLf & vbCrLf &
                  "Serial : " & If(serial.Length > 0, serial, "(blank)") & vbCrLf & vbCrLf &
                  If(itemId >= 0,
                     "The row is deleted from the table straight away." & vbCrLf & "This cannot be undone.",
                     "This row has not been saved yet - it is only removed from the list."),
                  MsgBoxStyle.OkCancel Or MsgBoxStyle.Exclamation, "Delete Unit") <> MsgBoxResult.Ok Then
            Exit Sub
        End If

        Try
            If itemId >= 0 Then mySig.DeleteRmaTrackerItem(rmaId, itemId)
        Catch ex As Exception
            MsgBox("Could not delete the unit: " & ex.Message & vbCrLf & vbCrLf &
                   "Nothing has been deleted.", MsgBoxStyle.Critical)
            Exit Sub
        End Try

        dgvItems.Rows.RemoveAt(e.RowIndex)
        RenumberRows()
        UpdateStatus()
    End Sub

    ''' <summary>
    ''' True when the scanned unit's product code belongs to this RMA's project - the first
    ''' three characters must match ("A16-Hitachi Energy" accepts "A161KHW002296R0001",
    ''' "TR1-Trixell" accepts "TR163124781"). Checked against WorkOrder, where 15,813 of 15,841
    ''' rows follow the convention; the handful that do not are test/dummy product codes.
    ''' If either value is too short to carry a code the check is skipped rather than blocking
    ''' the operator on data it cannot judge.
    ''' </summary>
    Private Function BelongsToThisProject(productCode As String) As Boolean
        Dim projectKey As String = FirstThree(headerProject)
        Dim productKey As String = FirstThree(productCode)
        If projectKey.Length < 3 OrElse productKey.Length < 3 Then Return True
        Return String.Compare(projectKey, productKey, True) = 0
    End Function

    Private Function FirstThree(value As String) As String
        If value Is Nothing Then Return ""
        Dim text As String = value.Trim()
        If text.Length < 3 Then Return text
        Return text.Substring(0, 3)
    End Function

    Private Sub ClearLookupCells(gridRow As DataGridViewRow)
        gridRow.Cells("ProductCode").Value = Nothing
        gridRow.Cells("Description").Value = Nothing
        gridRow.Cells("ClosedDate").Value = Nothing
        gridRow.Cells("InwardDate").Value = Nothing
    End Sub

    Private Function IsDuplicateSerial(serial As String, exceptRowIndex As Integer) As Boolean
        For Each gridRow As DataGridViewRow In dgvItems.Rows
            If gridRow.IsNewRow OrElse gridRow.Index = exceptRowIndex Then Continue For
            If String.Compare(FieldText(gridRow.Cells("Serial").Value).Trim(), serial, True) = 0 Then Return True
        Next
        Return False
    End Function

    Private Sub RenumberRows()
        Dim n As Integer = 0
        For Each gridRow As DataGridViewRow In dgvItems.Rows
            If gridRow.IsNewRow Then Continue For
            n += 1
            gridRow.Cells("SlNo").Value = n
        Next
    End Sub

    ''' <summary>
    ''' Received Qty is the number of serials scanned, so it is recomputed after every scan,
    ''' clear and row delete. Saving writes this same number to RMA_TrackerDetails.RecivedQTY.
    ''' </summary>
    Private Sub UpdateStatus()
        txtReceivedQty.Text = CollectItems().Rows.Count.ToString()
        lblStatus.ForeColor = Color.DimGray
        lblStatus.Text = ScannedCountText()
        ' The locked notice outranks the count - it explains why nothing can be pressed.
        ShowSubmittedStatus()
    End Sub

    Private Function ScannedCountText() As String
        Dim scanned As Integer = CollectItems().Rows.Count
        If scanned = 1 Then Return "1 unit scanned"
        Return scanned & " units scanned"
    End Function

#End Region

#Region "Save"

    ''' <summary>
    ''' The rows that will be written - every row carrying a serial number.
    ''' </summary>
    Private Function CollectItems() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("ProductCode", GetType(String))
        dt.Columns.Add("Projectdiscription", GetType(String))
        dt.Columns.Add("Receivedserialnumber", GetType(String))
        dt.Columns.Add("Closeddate", GetType(Date))
        dt.Columns.Add("Inwarddate", GetType(Date))

        For Each gridRow As DataGridViewRow In dgvItems.Rows
            If gridRow.IsNewRow Then Continue For
            Dim serial As String = FieldText(gridRow.Cells("Serial").Value).Trim()
            If serial.Length = 0 Then Continue For

            Dim row As DataRow = dt.NewRow()
            row("ProductCode") = FieldText(gridRow.Cells("ProductCode").Value)
            row("Projectdiscription") = FieldText(gridRow.Cells("Description").Value)
            row("Receivedserialnumber") = serial
            row("Closeddate") = CellDate(gridRow.Cells("ClosedDate"))
            row("Inwarddate") = CellDate(gridRow.Cells("InwardDate"))
            dt.Rows.Add(row)
        Next

        Return dt
    End Function

    ''' <summary>
    ''' How many units this RMA holds in batches other than the one being saved. The save
    ''' replaces the target batch and the unbatched draft rows and leaves every other batch
    ''' alone, so this is exactly what will survive it.
    ''' </summary>
    Private Function UnitsInOtherBatches(batchId As String) As Integer
        Dim target As String = ""
        If batchId IsNot Nothing Then target = batchId.Trim()

        Dim n As Integer = 0
        For Each row As DataRow In mySig.GetRmaTrackerItems(rmaId).Rows
            Dim rowBatch As String = FieldText(row("BatchID")).Trim()
            If rowBatch.Length = 0 Then Continue For
            If String.Compare(rowBatch, target, True) = 0 Then Continue For
            n += 1
        Next
        Return n
    End Function

    ''' <summary>
    ''' A draft never claims a brand-new batch number - that is allocated at submit - but it
    ''' does keep an existing batch the operator has already picked.
    ''' </summary>
    Private Sub btnSaveDraft_Click(sender As Object, e As EventArgs)
        Dim draftBatch As String = ""
        If Not IsNewBatchSelected() Then draftBatch = SelectedBatchId()
        SaveRows(draftBatch, False)
    End Sub

    ''' <summary>
    ''' Final submission: allocates the batch id if this RMA does not already have one,
    ''' then saves every row stamped with it.
    ''' </summary>
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs)
        Dim items As DataTable = CollectItems()

        If items.Rows.Count = 0 Then
            MsgBox("Scan at least one serial number before submitting.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Dim batchId As String
        Try
            ' Re-resolve a brand-new batch at submit time, so a number issued by someone else
            ' since this page opened cannot be handed out twice.
            If IsNewBatchSelected() Then
                batchId = mySig.GetNextRmaBatchId(headerProject)
            Else
                batchId = SelectedBatchId()
            End If
        Catch ex As Exception
            MsgBox("Could not allocate a batch id: " & ex.Message, MsgBoxStyle.Critical)
            Exit Sub
        End Try

        If batchId.Length = 0 Then
            MsgBox("Please select a Batch ID.", MsgBoxStyle.Exclamation)
            cmbBatchId.Focus()
            Exit Sub
        End If

        ' Demand loading and Routing completion are not mandatory, but submitting without them
        ' should be a deliberate choice rather than a silent pass. Warn, name exactly which are
        ' missing, and let the operator either go back and tick them or submit as-is.
        Dim missing As New List(Of String)
        If Not chkDemandLoading.Checked Then missing.Add("Demand loading")
        If Not chkRoutingCompletion.Checked Then missing.Add("Routing completion")

        Dim prompt As String = "Submit " & items.Rows.Count & " unit(s) under batch " & batchId & "?"
        Dim style As MsgBoxStyle = MsgBoxStyle.OkCancel Or MsgBoxStyle.Question

        If missing.Count > 0 Then
            Dim names As String = String.Join(" and ", missing.ToArray())
            Dim isAre As String = If(missing.Count = 1, " is", " are")
            Dim itThem As String = If(missing.Count = 1, "it", "them")
            prompt = names & isAre & " not selected." & vbCrLf & vbCrLf &
                     "Choose Cancel to go back and tick " & itThem & "," & vbCrLf &
                     "or OK to submit without " & itThem & "." & vbCrLf & vbCrLf & prompt
            style = MsgBoxStyle.OkCancel Or MsgBoxStyle.Exclamation
        End If

        If MsgBox(prompt, style, "Confirm Submit") <> MsgBoxResult.Ok Then Exit Sub

        SaveRows(batchId, True)
    End Sub

    Private Sub SaveRows(batchId As String, isSubmit As Boolean)
        ' Both buttons are disabled whenever the batch on screen is read-only, so this is
        ' unreachable by clicking - it is here so a future caller cannot overwrite a submitted
        ' batch, or another RMA's batch, silently.
        If Not IsSelectedBatchEditable() Then
            MsgBox("Batch " & SelectedBatchId() & " has already been submitted and is shown read-only." & vbCrLf & vbCrLf &
                   "To add more units, pick the new batch in the Batch ID list." & vbCrLf &
                   "Nothing has been saved.", MsgBoxStyle.Information, "Already Submitted")
            Exit Sub
        End If

        Try
            btnSaveDraft.Enabled = False
            btnSubmit.Enabled = False

            Dim items As DataTable = CollectItems()

            ' Received Qty and the label describe the whole RMA, so the batches that are not on
            ' screen have to be counted in - this grid holds one batch, not the consignment.
            Dim totalUnits As Integer = UnitsInOtherBatches(batchId) + items.Rows.Count

            ' The label was written at inwarding, before anything had been scanned, so this is
            ' the first point where the qty is known. Rebuild it - from the values on screen,
            ' which are the corrected ones - and store the same string on header and item rows.
            Dim receiveDate As Object = CurrentReceiveDate()
            Dim newCategory As String = headerCategory
            If Not IsDBNull(receiveDate) Then
                newCategory = mySig.BuildRecivedateCategory(Convert.ToDateTime(receiveDate),
                                                            headerProject,
                                                            totalUnits.ToString(),
                                                            txtEroNo.Text, txtBoe.Text)
            End If

            mySig.SaveRmaTrackerItems(rmaId, items, batchId, newCategory)
            ' Received Qty is the unit count across every batch - persisted on every save,
            ' draft included.
            mySig.UpdateRmaHeaderOnSave(rmaId,
                                        totalUnits.ToString(),
                                        If(chkDemandLoading.Checked, "Yes", "No"),
                                        If(chkRoutingCompletion.Checked, "Yes", "No"),
                                        demandLoadingStamp,
                                        newCategory,
                                        routingCompletionStamp,
                                        receiveDate,
                                        txtEroNo.Text,
                                        txtBoe.Text)
            headerCategory = newCategory
            headerReceiveDate = receiveDate

            ' Stamped only after the rows are safely stored: the stamp is what locks the record,
            ' so setting it before a failed save would lock an RMA that never saved.
            If isSubmit Then
                submissionStamp = mySig.StampRmaSubmissionDate(rmaId)
                isSubmitted = Not IsDBNull(submissionStamp)
            End If

            currentBatchId = batchId
            ' Re-read the picker so a newly issued batch shows as a real, selectable entry.
            If batchId.Length > 0 Then LoadBatchIds()
            UpdateStatus()

            Dim qtyText As String = "Units in this batch: " & items.Rows.Count
            If totalUnits <> items.Rows.Count Then qtyText = qtyText & vbCrLf & "Received Qty (all batches): " & totalUnits

            If isSubmit Then
                MsgBox("Submitted. Batch ID: " & batchId & vbCrLf & qtyText, MsgBoxStyle.Information)
                ' The rows stay on screen: locking is what protects them now, not clearing.
                ApplySubmittedState()
            Else
                MsgBox("Draft saved." & vbCrLf & qtyText, MsgBoxStyle.Information)
            End If
        Catch ex As Exception
            MsgBox("Could not save the RMA items: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            ' Restore whatever the page is still allowed to do. SetGridEditable forces both
            ' buttons off once isSubmitted is set, so a submitted record cannot come back.
            SetGridEditable(canEdit)
        End Try
    End Sub

#End Region

#Region "Helpers"

    Private Function FieldText(value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then Return ""
        Return Convert.ToString(value)
    End Function

    ''' <summary>
    ''' A date cell as a Date, or DBNull when it is empty. Both forms of empty have to be
    ''' handled: a cell that was never filled holds Nothing, while one cleared through the
    ''' calendar comes back as DBNull, and Convert.ToDateTime would throw on the second.
    ''' </summary>
    Private Function CellDate(cell As DataGridViewCell) As Object
        If cell Is Nothing OrElse cell.Value Is Nothing OrElse IsDBNull(cell.Value) Then Return DBNull.Value

        Dim text As String = Convert.ToString(cell.Value).Trim()
        If text.Length = 0 Then Return DBNull.Value

        Dim parsed As Date
        If TypeOf cell.Value Is Date Then Return CDate(cell.Value)
        If Date.TryParse(text, parsed) Then Return parsed.Date
        Return DBNull.Value
    End Function

    Private Function IsYes(value As String) As Boolean
        If value Is Nothing Then Return False
        Dim text As String = value.Trim()
        Return String.Compare(text, "Yes", True) = 0 OrElse
               String.Compare(text, "Y", True) = 0 OrElse
               String.Compare(text, "True", True) = 0 OrElse
               String.Compare(text, "1", True) = 0
    End Function

#End Region

End Class

''' <summary>
''' A DataGridView column whose cells are edited with a drop-down calendar instead of free
''' text. WinForms ships no such column, so the three pieces below are the standard
''' host-a-control pattern: the column carries the cell template, the cell names the editing
''' control type, and the control implements IDataGridViewEditingControl so the grid can drive
''' it. Used for Closed date - see FrmRmaInwardingDetail.InitUI.
''' </summary>
Friend Class CalendarColumn
    Inherits DataGridViewColumn

    Public Sub New()
        MyBase.New(New CalendarCell())
    End Sub

    Public Overrides Property CellTemplate As DataGridViewCell
        Get
            Return MyBase.CellTemplate
        End Get
        Set(value As DataGridViewCell)
            ' The grid clones this template for every row, so anything but a CalendarCell would
            ' silently give the column ordinary text cells again.
            If value IsNot Nothing AndAlso
               Not value.GetType().IsAssignableFrom(GetType(CalendarCell)) Then
                Throw New InvalidCastException("CalendarColumn requires a CalendarCell template.")
            End If
            MyBase.CellTemplate = value
        End Set
    End Property

End Class

''' <summary>
''' The cell behind CalendarColumn. Values are held as Dates so the column's dd-MMM-yyyy format
''' applies and CollectItems can hand them straight to SQL Server; an empty cell stays empty
''' rather than defaulting to today, because a unit whose work order never closed genuinely has
''' no closed date.
''' </summary>
Friend Class CalendarCell
    Inherits DataGridViewTextBoxCell

    Public Sub New()
        Me.Style.Format = "dd-MMM-yyyy"
    End Sub

    Public Overrides ReadOnly Property EditType As Type
        Get
            Return GetType(CalendarEditingControl)
        End Get
    End Property

    Public Overrides ReadOnly Property ValueType As Type
        Get
            Return GetType(Date)
        End Get
    End Property

    ''' <summary>Nothing, not today - a new row starts with no closed date.</summary>
    Public Overrides ReadOnly Property DefaultNewRowValue As Object
        Get
            Return Nothing
        End Get
    End Property

    Public Overrides Sub InitializeEditingControl(rowIndex As Integer,
                                                  initialFormattedValue As Object,
                                                  dataGridViewCellStyle As DataGridViewCellStyle)
        MyBase.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle)

        Dim picker As CalendarEditingControl = TryCast(Me.DataGridView.EditingControl, CalendarEditingControl)
        If picker Is Nothing Then Exit Sub

        If Me.Value Is Nothing OrElse IsDBNull(Me.Value) Then
            ' Unticked means "no date"; the picker still opens on today so the calendar is usable.
            picker.Value = Date.Today
            picker.Checked = False
        Else
            picker.Value = Convert.ToDateTime(Me.Value)
            picker.Checked = True
        End If
    End Sub

End Class

''' <summary>
''' The drop-down calendar hosted in a CalendarCell while it is being edited. ShowCheckBox is
''' what lets a date be cleared again: unticked round-trips to an empty cell, so a date entered
''' by mistake can be taken back out rather than only replaced.
''' </summary>
Friend Class CalendarEditingControl
    Inherits DateTimePicker
    Implements IDataGridViewEditingControl

    Private gridView As DataGridView
    Private valueChanged As Boolean = False
    Private rowIndexValue As Integer

    Public Sub New()
        Me.Format = DateTimePickerFormat.Custom
        Me.CustomFormat = "dd-MMM-yyyy"
        Me.ShowCheckBox = True
    End Sub

    ''' <summary>
    ''' The cell's text while editing. Blank when unticked, which is how the grid is told the
    ''' cell has no date - returning today's date instead would invent one on every edit.
    ''' </summary>
    Public Property EditingControlFormattedValue As Object _
        Implements IDataGridViewEditingControl.EditingControlFormattedValue
        Get
            If Not Me.Checked Then Return ""
            Return Me.Value.ToString("dd-MMM-yyyy", Globalization.CultureInfo.InvariantCulture)
        End Get
        Set(value As Object)
            Dim text As String = If(value Is Nothing, "", Convert.ToString(value)).Trim()
            If text.Length = 0 Then
                Me.Checked = False
                Exit Property
            End If

            Dim parsed As Date
            If Date.TryParse(text, parsed) Then
                Me.Value = parsed
                Me.Checked = True
            Else
                Me.Checked = False
            End If
        End Set
    End Property

    Public Function GetEditingControlFormattedValue(context As DataGridViewDataErrorContexts) As Object _
        Implements IDataGridViewEditingControl.GetEditingControlFormattedValue
        Return EditingControlFormattedValue
    End Function

    Public Sub ApplyCellStyleToEditingControl(dataGridViewCellStyle As DataGridViewCellStyle) _
        Implements IDataGridViewEditingControl.ApplyCellStyleToEditingControl
        Me.Font = dataGridViewCellStyle.Font
        Me.CalendarForeColor = dataGridViewCellStyle.ForeColor
        Me.CalendarMonthBackground = dataGridViewCellStyle.BackColor
    End Sub

    Public Property EditingControlRowIndex As Integer _
        Implements IDataGridViewEditingControl.EditingControlRowIndex
        Get
            Return rowIndexValue
        End Get
        Set(value As Integer)
            rowIndexValue = value
        End Set
    End Property

    ''' <summary>
    ''' The picker handles its own arrow keys - without this the grid would steal them and move
    ''' the selection instead of changing the date.
    ''' </summary>
    Public Function EditingControlWantsInputKey(key As Keys,
                                                dataGridViewWantsInputKey As Boolean) As Boolean _
        Implements IDataGridViewEditingControl.EditingControlWantsInputKey
        Select Case key And Keys.KeyCode
            Case Keys.Left, Keys.Up, Keys.Down, Keys.Right,
                 Keys.Home, Keys.End, Keys.PageDown, Keys.PageUp, Keys.Space
                Return True
            Case Else
                Return Not dataGridViewWantsInputKey
        End Select
    End Function

    Public Sub PrepareEditingControlForEdit(selectAll As Boolean) _
        Implements IDataGridViewEditingControl.PrepareEditingControlForEdit
        ' Nothing to prepare - a DateTimePicker has no selectable text.
    End Sub

    Public ReadOnly Property RepositionEditingControlOnValueChange As Boolean _
        Implements IDataGridViewEditingControl.RepositionEditingControlOnValueChange
        Get
            Return False
        End Get
    End Property

    Public Property EditingControlDataGridView As DataGridView _
        Implements IDataGridViewEditingControl.EditingControlDataGridView
        Get
            Return gridView
        End Get
        Set(value As DataGridView)
            gridView = value
        End Set
    End Property

    Public Property EditingControlValueChanged As Boolean _
        Implements IDataGridViewEditingControl.EditingControlValueChanged
        Get
            Return valueChanged
        End Get
        Set(value As Boolean)
            valueChanged = value
        End Set
    End Property

    Public ReadOnly Property EditingPanelCursor As Cursor _
        Implements IDataGridViewEditingControl.EditingPanelCursor
        Get
            Return MyBase.Cursor
        End Get
    End Property

    ''' <summary>
    ''' Ticking, unticking or picking a date all raise this. The grid has to be told, or it
    ''' treats the cell as unedited and discards the new value when focus leaves.
    ''' </summary>
    Protected Overrides Sub OnValueChanged(eventargs As EventArgs)
        valueChanged = True
        If gridView IsNot Nothing Then gridView.NotifyCurrentCellDirty(True)
        MyBase.OnValueChanged(eventargs)
    End Sub

End Class
