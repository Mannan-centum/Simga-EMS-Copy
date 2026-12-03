Imports System.Drawing
Imports System.Windows.Forms
Imports System.Linq
Imports ClosedXML.Excel

''' <summary>
''' Stage Revert (Bulk) - request/approval workflow for bulk stage reverts.
'''
''' ANY logged-in Sigma user can open this form and submit a revert request
''' (Serial Number / Current Stage / Revert Back Stage, from the same quality-approved
''' Excel sheet as before) - they cannot revert anything themselves. They pick one
''' approver from a dropdown (anyone holding Sig_QualityRevertApproval or Sig_Admin);
''' the request then appears in that approver's "Pending Approvals" tab. Only the
''' approver can validate, revert, or reject it. The requester can track status in
''' "My Requests" without asking Quality directly.
'''
''' Three tabs:
'''   Submit Request    - everyone. Upload sheet, preview (read-only validation,
'''                        same checks the approver will re-run), pick approver, submit.
'''                        Rows are parsed and stored in Tbl_StageRevertRequestRow at
'''                        submission time - not the raw file - so the approver's
'''                        screen loads them exactly like a browsed Excel file.
'''   My Requests       - everyone. Status of requests they submitted, with a
'''                        per-row detail drill-down.
'''   Pending Approvals - only if the current user holds Sig_QualityRevertApproval or
'''                        Sig_Admin (tab is not added otherwise). Lists requests
'''                        assigned to them (or every pending/in-progress request, if
'''                        Sig_Admin). Opening one loads its rows into the same
'''                        validate/revert workspace an approver could also reach by
'''                        directly browsing their own Excel file (ad-hoc, no request
'''                        tracking) - both paths converge on the same grid so the
'''                        revert/undo logic is not duplicated.
'''
''' clearLastOp / eSig_ClearLastOperation only reverts ONE stage per call - it has
''' no concept of a target stage. So for each row the workspace:
'''   1) Validates the serial exists and is not Closed/Rework/blocked - hard
'''      rejections. It also checks the unit's ACTUAL current stage against the
'''      sheet's "Current Stage" column, but a mismatch does NOT block the row - it
'''      is flagged (status "Mismatch", shown orange) so the approver can see the
'''      sheet is stale/wrong before confirming. The revert always steps back from
'''      the unit's ACTUAL stage, never the sheet's claimed one.
'''   2) On Revert, calls clearLastOp repeatedly, re-checking the actual current
'''      stage after each call, until it reaches "Revert Back Stage" or a safety
'''      cap (20 steps) is hit / the stage stops changing.
'''   3) Releases the sub-assembly marriages of the unlinked bookings ('(ULK)' suffix,
'''      eSig_ReleaseStageRevertSubAssemblies) - clearLastOp leaves them behind, which
'''      otherwise blocks re-marrying the same sub-assemblies with "already linked".
''' Every successful revert is logged to BlockedUnblockedSerialNumbers for audit.
'''
''' UNDO: before each clearLastOp call, the exact WorkOrderOpSerialNbs row about to be
''' removed (and the serial's WipStage at that moment) is journalled to
''' Tbl_StageRevertUndo under a per-run BatchID. "Undo / History" (in the Pending
''' Approvals tab) lists every batch ever run through this screen and replays one
''' backwards via eSig_UndoStageRevertBatch - see sql/Tbl_StageRevertUndo.sql for the
''' known limitation on what it does and does not restore. A request's BatchID is
''' recorded once it is reverted (Tbl_StageRevertRequest.BatchID) so the request
''' itself stays traceable to the undo journal, but Undo is not request-aware beyond
''' that - it works on the batch, same as before.
'''
''' Code-only form (no designer). Opened unconditionally from FrmSigmaEmsMain
''' (treeSigma_AfterSelect, "NodeStageRevertBulk") - no role check to OPEN it, only to
''' act as an approver inside it. See sql/StageRevertBulk_Role.sql to grant the
''' approver role.
''' </summary>
Public Class FrmStageRevertBulk
    Inherits Form

    Private ReadOnly mySig As New SigmaDataHandler
    Private isApprover As Boolean
    Private isAdmin As Boolean

    ' ===== Shared =====
    Private tabMain As TabControl
    Private tabSubmit As TabPage
    Private tabMyRequests As TabPage
    Private tabApprove As TabPage

    Private Class RevertRow
        Public Property RequestRowID As Integer = -1 ' -1 = ad-hoc (not sourced from a request)
        Public Property SerialNumber As String
        Public Property SheetCurrentStage As String
        Public Property SheetTargetStage As String
        Public Property ActualStage As String = ""
        Public Property IsReady As Boolean = False
        Public Property Status As String = ""
        Public Property Message As String = ""
        Public Property GridRowIndex As Integer = -1
        ' Set when the serial's WipStage was a "[...]" rejection-flow marker
        ' (see TblRejectionFlow / UpdateWipStageForRejectionFlow) rather than a plain
        ' stage. Such units ARE allowed through bulk revert, but the open TblRejectionFlow
        ' record must be closed alongside the stage revert or it is left dangling,
        ' pointing at a stage the unit no longer reflects.
        Public Property IsInRejectionFlow As Boolean = False
        ' The sheet's "Revert Back Stage" resolved against the work order's actual routing
        ' by ValidateRow - RevertOneRow stops on these, never on the raw sheet text.
        Public Property TargetSeq As Integer = -1
        Public Property TargetNorm As String = ""
    End Class

    ' ===== Submit Request tab =====
    Private txtSubmitFilePath As TextBox
    Private btnSubmitBrowse As Button
    Private btnSubmitPreview As Button
    Private btnDownloadTemplate As Button
    Private dgvSubmitPreview As DataGridView
    Private lblSubmitSummary As Label
    Private cmbApprover As ComboBox
    Private lblApproverWarning As Label
    Private btnSubmitRequest As Button
    Private ReadOnly submitRows As New List(Of RevertRow)

    ' ===== My Requests tab =====
    Private btnRefreshMyRequests As Button
    Private btnRaiseAgain As Button
    Private dgvMyRequests As DataGridView
    Private dgvMyRequestDetail As DataGridView

    ' ===== Pending Approvals tab =====
    Private btnRefreshPending As Button
    Private dgvPendingRequests As DataGridView
    Private btnOpenRequest As Button
    Private btnReassignRequest As Button
    Private btnRejectSelectedRows As Button
    Private lblCurrentRequest As Label
    Private txtFilePath As TextBox
    Private btnBrowse As Button
    Private btnValidate As Button
    Private btnExportResults As Button
    Private btnRevert As Button
    Private btnRejectRequest As Button
    Private btnUndo As Button
    Private dgvResults As DataGridView
    Private lblSummary As Label
    Private ReadOnly rowsToProcess As New List(Of RevertRow)
    Private currentRequestId As Integer = -1
    Private currentRequestRequestedBy As String = ""

    Private ReadOnly mailer As New Mailer

    Public Sub New()
        mySig.OpenConnection()
        isApprover = currentUserDbRoles.Contains("Sig_QualityRevertApproval") OrElse currentUserDbRoles.Contains("Sig_Admin")
        isAdmin = currentUserDbRoles.Contains("Sig_Admin")
        InitUI()
        LoadApprovers()
        LoadMyRequests()
        If isApprover Then LoadPendingRequests()
    End Sub

    Private Sub InitUI()
        Me.Text = "Stage Revert Request"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(1040, 680)
        Me.MinimumSize = New Size(860, 560)

        tabMain = New TabControl() With {
            .Dock = DockStyle.Fill
        }

        BuildSubmitTab()
        BuildMyRequestsTab()
        tabMain.TabPages.Add(tabSubmit)
        tabMain.TabPages.Add(tabMyRequests)

        If isApprover Then
            BuildApproveTab()
            tabMain.TabPages.Add(tabApprove)
        End If

        Me.Controls.Add(tabMain)
    End Sub

#Region "Submit Request tab"

    Private Sub BuildSubmitTab()
        tabSubmit = New TabPage("Submit Request")

        Dim lblInfo As New Label() With {
            .Text = "Upload the quality-approved sheet (Serial Number / Current Stage / Revert Back Stage), preview it, pick an approver, and submit." & vbCrLf &
                    "You cannot revert serials yourself - the chosen approver reviews and performs the revert. No sheet handy? Use ""Download Template"".",
            .AutoSize = True,
            .ForeColor = Color.DimGray,
            .Location = New Point(16, 14)
        }

        Dim lblFile As New Label() With {.Text = "Excel File:", .AutoSize = True, .Location = New Point(16, 62)}
        txtSubmitFilePath = New TextBox() With {.ReadOnly = True, .Location = New Point(90, 58), .Size = New Size(460, 24)}
        btnSubmitBrowse = New Button() With {.Text = "Browse...", .Size = New Size(100, 28), .Location = New Point(560, 56)}
        AddHandler btnSubmitBrowse.Click, AddressOf btnSubmitBrowse_Click
        btnSubmitPreview = New Button() With {.Text = "Preview", .Size = New Size(100, 28), .Location = New Point(670, 56), .Enabled = False}
        AddHandler btnSubmitPreview.Click, AddressOf btnSubmitPreview_Click
        btnDownloadTemplate = New Button() With {.Text = "Download Template", .Size = New Size(150, 28), .Location = New Point(780, 56)}
        AddHandler btnDownloadTemplate.Click, AddressOf btnDownloadTemplate_Click

        ' Approver row + Submit sit ABOVE the grid, fixed/top-anchored - not Bottom-anchored.
        ' A control's Anchor is resolved against its parent's size AT THE TIME it's added
        ' to a Controls collection; this TabPage isn't added to the TabControl (and the
        ' TabControl isn't added to the Form) until after this method returns, so its size
        ' here is still the placeholder default, not the ~1000x600 it ends up at. Anything
        ' anchored Bottom at construction time computes its "distance from the bottom" off
        ' that wrong placeholder size, then jumps somewhere unpredictable once the real
        ' layout happens - which is why the approver row/Submit button were going missing.
        Dim lblApprover As New Label() With {.Text = "Assign to approver:", .AutoSize = True, .Location = New Point(16, 100)}
        cmbApprover = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(150, 96),
            .Size = New Size(300, 24)
        }
        btnSubmitRequest = New Button() With {
            .Text = "Submit Request",
            .Size = New Size(160, 32),
            .Location = New Point(466, 94),
            .Enabled = False,
            .BackColor = Color.LightYellow
        }
        AddHandler btnSubmitRequest.Click, AddressOf btnSubmitRequest_Click
        lblApproverWarning = New Label() With {
            .Text = "No approvers are set up yet - ask IT to grant the Sig_QualityRevertApproval role to someone.",
            .AutoSize = True,
            .ForeColor = Color.Red,
            .Visible = False,
            .Location = New Point(150, 126)
        }

        lblSubmitSummary = New Label() With {.Text = "", .AutoSize = True, .Location = New Point(16, 154)}

        dgvSubmitPreview = New DataGridView() With {
            .Location = New Point(16, 178),
            .Size = New Size(970, 380),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        dgvSubmitPreview.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn() With {.HeaderText = "Serial Number", .Name = "SerialNumber", .FillWeight = 24},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Sheet Current Stage", .Name = "SheetCurrentStage", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Revert Back Stage", .Name = "SheetTargetStage", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Actual Current Stage", .Name = "ActualStage", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Status", .Name = "Status", .FillWeight = 10},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Message", .Name = "Message", .FillWeight = 18}
        })

        tabSubmit.Controls.AddRange(New Control() {
            lblInfo, lblFile, txtSubmitFilePath, btnSubmitBrowse, btnSubmitPreview, btnDownloadTemplate,
            lblApprover, cmbApprover, btnSubmitRequest, lblApproverWarning, lblSubmitSummary, dgvSubmitPreview
        })
    End Sub

    ' The template ships as a binary resource embedded in the assembly at build time
    ' (My Project\Resources.resx -> Resources\Templates\RevertBackStageTemplate.xlsx),
    ' not a path on any one machine or file share - so every build carries its own copy
    ' and every user gets the same file, with no dependency on a network path being
    ' reachable or a personal Downloads folder surviving a laptop reimage.
    Private Sub btnDownloadTemplate_Click(sender As Object, e As EventArgs)
        Using saveDialog As New SaveFileDialog With {
            .Filter = "Excel Files (*.xlsx)|*.xlsx",
            .FileName = "Revert Back Stage Template.xlsx"
        }
            If saveDialog.ShowDialog() = DialogResult.OK Then
                Try
                    IO.File.WriteAllBytes(saveDialog.FileName, My.Resources.RevertBackStageTemplate)
                    MessageBox.Show("Template saved to:" & vbCrLf & saveDialog.FileName, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Could not save the template:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    ' DataSource-bound so the dropdown shows "Full Name (LoginID)" (DisplayText) while
    ' SelectedValue still gives the raw login ID (UserName) actually submitted.
    Private Sub LoadApprovers()
        Try
            cmbApprover.DataSource = Nothing
            Dim dt As DataTable = mySig.GetStageRevertApprovers()
            cmbApprover.DataSource = dt
            cmbApprover.DisplayMember = "DisplayText"
            cmbApprover.ValueMember = "UserName"
            cmbApprover.SelectedIndex = -1

            ' An empty dropdown (no role granted to anyone yet) looks identical to a
            ' broken control - make the actual cause visible instead of silent.
            lblApproverWarning.Visible = (dt.Rows.Count = 0)
        Catch ex As Exception
            MessageBox.Show("Could not load the approver list:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSubmitBrowse_Click(sender As Object, e As EventArgs)
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                txtSubmitFilePath.Text = openFileDialog.FileName
                dgvSubmitPreview.Rows.Clear()
                submitRows.Clear()
                lblSubmitSummary.Text = ""
                btnSubmitPreview.Enabled = True
                btnSubmitRequest.Enabled = False
            End If
        End Using
    End Sub

    Private Sub btnSubmitPreview_Click(sender As Object, e As EventArgs)
        dgvSubmitPreview.Rows.Clear()
        submitRows.Clear()

        Try
            Cursor = Cursors.WaitCursor
            Using workbook As New XLWorkbook(txtSubmitFilePath.Text)
                Dim worksheet = workbook.Worksheet(1)
                For Each xlRow In worksheet.RowsUsed()
                    Dim serial As String = Convert.ToString(xlRow.Cell(1).Value).Trim()
                    If serial.IsNullOrWhiteSpace() Then Continue For
                    If serial.Equals("SERIAL NUMBER", StringComparison.OrdinalIgnoreCase) Then Continue For ' header row

                    Dim row As New RevertRow With {
                        .SerialNumber = serial,
                        .SheetCurrentStage = Convert.ToString(xlRow.Cell(2).Value).Trim(),
                        .SheetTargetStage = Convert.ToString(xlRow.Cell(3).Value).Trim()
                    }
                    ValidateRow(row)
                    submitRows.Add(row)
                    AddOrUpdateGridRow(dgvSubmitPreview, row)
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not read the Excel file:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try

        Dim rejected As Integer = submitRows.Where(Function(r) r.Status = "Rejected").Count()
        lblSubmitSummary.Text = "Total: " & submitRows.Count & "   Rejected (likely won't process): " & rejected
        btnSubmitRequest.Enabled = submitRows.Count > 0
    End Sub

    Private Sub btnSubmitRequest_Click(sender As Object, e As EventArgs)
        If submitRows.Count = 0 Then
            MessageBox.Show("Preview a file first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If cmbApprover.SelectedIndex < 0 Then
            MessageBox.Show("Pick an approver to assign this request to.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim approverLoginId As String = cmbApprover.SelectedValue.ToString()
        Dim approverDisplay As String = cmbApprover.Text

        Dim rejected As Integer = submitRows.Where(Function(r) r.Status = "Rejected").Count()
        Dim warningLine As String = If(rejected > 0, rejected & " row(s) look Rejected already (e.g. serial not found) - they will still be submitted, but the approver likely can't process them." & vbCrLf & vbCrLf, "")
        If MessageBox.Show(
            warningLine & "Submit this request (" & submitRows.Count & " serial(s)) to " & approverDisplay & "?",
            "Stage Revert Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim tuples = submitRows.Select(Function(r) New Tuple(Of String, String, String)(r.SerialNumber, r.SheetCurrentStage, r.SheetTargetStage)).ToList()
            Dim requestId As Integer = mySig.SubmitStageRevertRequest(currentUserName, approverLoginId, tuples)
            Dim approverNotified As Boolean = False
            Try
                Dim approverEmail As String = mySig.GetEmailForLogin(approverLoginId)
                If Not approverEmail.IsNullOrWhiteSpace() Then
                    approverNotified = mailer.sendStageRevertRequestSubmittedMail(approverEmail, requestId, currentUserName, submitRows.Count)
                End If
            Catch
                approverNotified = False
                ' Notification failure must never be mistaken for the request itself failing - it already saved.
            End Try

            If approverNotified Then
                MessageBox.Show("Request #" & requestId & " submitted to " & approverDisplay & ".", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Request #" & requestId & " submitted to " & approverDisplay & "." & vbCrLf & vbCrLf &
                                "Could not email them automatically - please let " & approverDisplay & " know directly that this request is waiting for their review.",
                                "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            txtSubmitFilePath.Clear()
            dgvSubmitPreview.Rows.Clear()
            submitRows.Clear()
            lblSubmitSummary.Text = ""
            btnSubmitPreview.Enabled = False
            btnSubmitRequest.Enabled = False
            LoadMyRequests()
        Catch ex As Exception
            MessageBox.Show("Could not submit the request:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "My Requests tab"

    Private Sub BuildMyRequestsTab()
        tabMyRequests = New TabPage("My Requests")

        Dim lblInfo As New Label() With {
            .Text = "Requests you have submitted, most recent first. Select one to see per-serial status.",
            .AutoSize = True,
            .ForeColor = Color.DimGray,
            .Location = New Point(16, 14)
        }

        btnRefreshMyRequests = New Button() With {.Text = "Refresh", .Size = New Size(90, 28), .Location = New Point(886, 10)}
        AddHandler btnRefreshMyRequests.Click, Sub(s, ev) LoadMyRequests()

        btnRaiseAgain = New Button() With {.Text = "Raise Rejected Again", .Size = New Size(150, 28), .Location = New Point(726, 10)}
        AddHandler btnRaiseAgain.Click, AddressOf btnRaiseAgain_Click

        dgvMyRequests = New DataGridView() With {
            .Location = New Point(16, 50),
            .Size = New Size(970, 220),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        dgvMyRequests.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn() With {.HeaderText = "Request #", .Name = "RequestID", .FillWeight = 10},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Assigned To", .Name = "AssignedTo", .FillWeight = 14},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Requested At", .Name = "RequestedAt", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Status", .Name = "Status", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Rows", .Name = "RowCount", .FillWeight = 8},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Closed By", .Name = "ClosedBy", .FillWeight = 14},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Closed At", .Name = "ClosedAt", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Reject Reason", .Name = "RejectReason", .FillWeight = 18}
        })
        AddHandler dgvMyRequests.SelectionChanged, AddressOf dgvMyRequests_SelectionChanged

        Dim lblDetail As New Label() With {.Text = "Row detail:", .AutoSize = True, .Location = New Point(16, 282), .Anchor = AnchorStyles.Left}

        dgvMyRequestDetail = New DataGridView() With {
            .Location = New Point(16, 306),
            .Size = New Size(970, 220),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        dgvMyRequestDetail.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn() With {.HeaderText = "Serial Number", .Name = "SerialNumber", .FillWeight = 26},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Sheet Current Stage", .Name = "SheetCurrentStage", .FillWeight = 18},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Revert Back Stage", .Name = "SheetTargetStage", .FillWeight = 18},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Row Status", .Name = "RowStatus", .FillWeight = 14},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Row Message", .Name = "RowMessage", .FillWeight = 24}
        })

        tabMyRequests.Controls.AddRange(New Control() {lblInfo, btnRaiseAgain, btnRefreshMyRequests, dgvMyRequests, lblDetail, dgvMyRequestDetail})
    End Sub

    Private Sub LoadMyRequests()
        Try
            dgvMyRequests.Rows.Clear()
            dgvMyRequestDetail.Rows.Clear()
            Dim dt As DataTable = mySig.GetMyStageRevertRequests(currentUserName)

            Dim logins As New List(Of String)
            For Each r As DataRow In dt.Rows
                logins.Add(Convert.ToString(r("AssignedTo")))
                If Not IsDBNull(r("ClosedBy")) Then logins.Add(Convert.ToString(r("ClosedBy")))
            Next
            Dim names As Dictionary(Of String, String) = mySig.GetDisplayNamesForLogins(logins)

            For Each r As DataRow In dt.Rows
                dgvMyRequests.Rows.Add(
                    r("RequestID"), DisplayNameFor(names, Convert.ToString(r("AssignedTo"))), Convert.ToDateTime(r("RequestedAt")).ToString("yyyy-MM-dd HH:mm:ss"),
                    r("Status"), r("RowCount"),
                    If(IsDBNull(r("ClosedBy")), "", DisplayNameFor(names, Convert.ToString(r("ClosedBy")))),
                    If(IsDBNull(r("ClosedAt")), "", Convert.ToDateTime(r("ClosedAt")).ToString("yyyy-MM-dd HH:mm:ss")),
                    If(IsDBNull(r("RejectReason")), "", r("RejectReason")))
            Next
        Catch ex As Exception
            MessageBox.Show("Could not load your requests:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' "Full Name (LoginID)" when a LoginNames match exists, else just the raw login ID.
    Private Function DisplayNameFor(names As Dictionary(Of String, String), loginId As String) As String
        If loginId.IsNullOrWhiteSpace() Then Return loginId
        Dim fullName As String = Nothing
        If names.TryGetValue(loginId, fullName) AndAlso Not fullName.IsNullOrWhiteSpace() Then
            Return fullName & " (" & loginId & ")"
        End If
        Return loginId
    End Function

    Private Sub dgvMyRequests_SelectionChanged(sender As Object, e As EventArgs)
        dgvMyRequestDetail.Rows.Clear()
        If dgvMyRequests.CurrentRow Is Nothing Then Return
        Try
            Dim requestId As Integer = Convert.ToInt32(dgvMyRequests.CurrentRow.Cells("RequestID").Value)
            Dim dt As DataTable = mySig.GetStageRevertRequestRows(requestId)
            For Each r As DataRow In dt.Rows
                dgvMyRequestDetail.Rows.Add(
                    r("SerialNumber"), r("SheetCurrentStage"), r("SheetTargetStage"),
                    If(IsDBNull(r("RowStatus")), "Pending", r("RowStatus")),
                    If(IsDBNull(r("RowMessage")), "", r("RowMessage")))
            Next
        Catch ex As Exception
            MessageBox.Show("Could not load request detail:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Re-raises the rejected rows of one of the user's own requests as a brand-new
    ' request. Rejected rows are terminal on their original request (the approver's
    ' decision stands there), so the new request gets fresh rows (RowStatus NULL) that
    ' are validated against the unit's actual stage and can be reverted like any other.
    ' Whole request Rejected -> every row not already Reverted; otherwise just the rows
    ' that were individually rejected.
    Private Sub btnRaiseAgain_Click(sender As Object, e As EventArgs)
        If dgvMyRequests.CurrentRow Is Nothing Then
            MessageBox.Show("Select a request first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim oldRequestId As Integer = Convert.ToInt32(dgvMyRequests.CurrentRow.Cells("RequestID").Value)
        Dim requestRejected As Boolean = Convert.ToString(dgvMyRequests.CurrentRow.Cells("Status").Value) = "Rejected"

        Dim tuples As New List(Of Tuple(Of String, String, String))
        Try
            For Each r As DataRow In mySig.GetStageRevertRequestRows(oldRequestId).Rows
                Dim rowStatus As String = If(IsDBNull(r("RowStatus")), "", Convert.ToString(r("RowStatus")))
                If rowStatus = "Rejected" OrElse (requestRejected AndAlso rowStatus <> "Reverted") Then
                    tuples.Add(New Tuple(Of String, String, String)(
                        Convert.ToString(r("SerialNumber")),
                        If(IsDBNull(r("SheetCurrentStage")), Nothing, Convert.ToString(r("SheetCurrentStage"))),
                        If(IsDBNull(r("SheetTargetStage")), Nothing, Convert.ToString(r("SheetTargetStage")))))
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Could not read request #" & oldRequestId & ":" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        If tuples.Count = 0 Then
            MessageBox.Show("Request #" & oldRequestId & " has no rejected rows to raise again.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim dt As DataTable = mySig.GetStageRevertApprovers()
        Using dlg As New Form() With {
            .Text = "Raise Rejected Rows Again (Request #" & oldRequestId & ")",
            .StartPosition = FormStartPosition.CenterParent,
            .Size = New Size(420, 160),
            .MinimizeBox = False,
            .MaximizeBox = False
        }
            Dim lbl As New Label() With {.Text = tuples.Count & " serial(s) - assign to approver:", .AutoSize = True, .Location = New Point(16, 20)}
            Dim cmb As New ComboBox() With {
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Location = New Point(16, 46),
                .Size = New Size(370, 24),
                .DataSource = dt,
                .DisplayMember = "DisplayText",
                .ValueMember = "UserName"
            }
            Dim btnOk As New Button() With {.Text = "Submit", .Size = New Size(100, 28), .Location = New Point(196, 84)}
            Dim btnCancel As New Button() With {.Text = "Cancel", .Size = New Size(90, 28), .Location = New Point(302, 84)}
            AddHandler btnOk.Click, Sub(s, ev) dlg.DialogResult = DialogResult.OK
            AddHandler btnCancel.Click, Sub(s, ev) dlg.DialogResult = DialogResult.Cancel
            dlg.Controls.AddRange(New Control() {lbl, cmb, btnOk, btnCancel})
            dlg.AcceptButton = btnOk

            If dlg.ShowDialog(Me) <> DialogResult.OK OrElse cmb.SelectedIndex < 0 Then Return

            Dim approverLoginId As String = cmb.SelectedValue.ToString()
            Dim approverDisplay As String = cmb.Text

            Try
                Dim requestId As Integer = mySig.SubmitStageRevertRequest(currentUserName, approverLoginId, tuples)
                Dim approverNotified As Boolean = False
                Try
                    Dim approverEmail As String = mySig.GetEmailForLogin(approverLoginId)
                    If Not approverEmail.IsNullOrWhiteSpace() Then
                        approverNotified = mailer.sendStageRevertRequestSubmittedMail(approverEmail, requestId, currentUserName, tuples.Count)
                    End If
                Catch
                    approverNotified = False
                    ' Notification failure must never be mistaken for the request itself failing - it already saved.
                End Try

                Dim msg As String = "Request #" & requestId & " (" & tuples.Count & " serial(s) re-raised from request #" & oldRequestId & ") submitted to " & approverDisplay & "."
                If approverNotified Then
                    MessageBox.Show(msg, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show(msg & vbCrLf & vbCrLf & "Could not email them automatically - please let " & approverDisplay & " know directly that this request is waiting for their review.",
                                    "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                LoadMyRequests()
            Catch ex As Exception
                MessageBox.Show("Could not submit the request:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

#End Region

#Region "Pending Approvals tab"

    Private Sub BuildApproveTab()
        tabApprove = New TabPage("Pending Approvals")

        btnRefreshPending = New Button() With {.Text = "Refresh Queue", .Size = New Size(110, 26), .Location = New Point(16, 12)}
        AddHandler btnRefreshPending.Click, Sub(s, ev) LoadPendingRequests()

        dgvPendingRequests = New DataGridView() With {
            .Location = New Point(16, 44),
            .Size = New Size(970, 150),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        dgvPendingRequests.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn() With {.HeaderText = "Request #", .Name = "RequestID", .FillWeight = 10},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Requested By", .Name = "RequestedBy", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Requested At", .Name = "RequestedAt", .FillWeight = 18},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Assigned To", .Name = "AssignedTo", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Status", .Name = "Status", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Rows", .Name = "RowCount", .FillWeight = 8}
        })

        btnOpenRequest = New Button() With {.Text = "Open Selected Request", .Size = New Size(160, 28), .Location = New Point(16, 200)}
        AddHandler btnOpenRequest.Click, AddressOf btnOpenRequest_Click

        btnReassignRequest = New Button() With {.Text = "Reassign...", .Size = New Size(100, 28), .Location = New Point(186, 200), .Enabled = False}
        AddHandler btnReassignRequest.Click, AddressOf btnReassignRequest_Click

        lblCurrentRequest = New Label() With {
            .Text = "Working on: (ad-hoc - browse a file directly, or open a request above)",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Location = New Point(296, 205)
        }

        Dim lblFile As New Label() With {.Text = "Excel File:", .AutoSize = True, .Location = New Point(16, 240)}
        txtFilePath = New TextBox() With {.ReadOnly = True, .Location = New Point(90, 236), .Size = New Size(560, 24)}
        btnBrowse = New Button() With {.Text = "Browse...", .Size = New Size(100, 28), .Location = New Point(660, 234)}
        AddHandler btnBrowse.Click, AddressOf btnBrowse_Click
        btnValidate = New Button() With {.Text = "Validate File", .Size = New Size(120, 28), .Location = New Point(770, 234)}
        AddHandler btnValidate.Click, AddressOf btnValidate_Click

        dgvResults = New DataGridView() With {
            .Location = New Point(16, 276),
            .Size = New Size(970, 235),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = True,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        dgvResults.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn() With {.HeaderText = "Serial Number", .Name = "SerialNumber", .FillWeight = 22},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Sheet Current Stage", .Name = "SheetCurrentStage", .FillWeight = 15},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Revert Back Stage", .Name = "SheetTargetStage", .FillWeight = 15},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Actual Current Stage", .Name = "ActualStage", .FillWeight = 15},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Status", .Name = "Status", .FillWeight = 10},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Message", .Name = "Message", .FillWeight = 18}
        })

        ' Fixed positions (no Bottom anchor) right below dgvResults's own fixed bottom
        ' edge (276 + 235 = 511) - safe regardless of when this TabPage actually gets
        ' its final size (see the comment in BuildSubmitTab on why Bottom-anchoring a
        ' control at construction time here is unreliable).
        '
        ' lblSummary gets its OWN row above the buttons rather than sharing one with
        ' them - with real data ("Total: 114   Ready: 1   Mismatch...   Failed: 0")
        ' it's easily wide enough to run into whatever button sits to its right.
        lblSummary = New Label() With {.Text = "", .AutoSize = True, .MaximumSize = New Size(970, 0), .Location = New Point(16, 515)}

        btnExportResults = New Button() With {.Text = "Export to Excel", .Size = New Size(130, 32), .Location = New Point(16, 546)}
        AddHandler btnExportResults.Click, AddressOf btnExportResults_Click

        btnUndo = New Button() With {.Text = "Undo / History...", .Size = New Size(140, 32), .Location = New Point(356, 546)}
        AddHandler btnUndo.Click, AddressOf btnUndo_Click

        btnRejectSelectedRows = New Button() With {.Text = "Reject Selected Rows", .Size = New Size(150, 32), .Location = New Point(506, 546), .Enabled = False}
        AddHandler btnRejectSelectedRows.Click, AddressOf btnRejectSelectedRows_Click

        btnRejectRequest = New Button() With {.Text = "Reject Request", .Size = New Size(130, 32), .Location = New Point(666, 546), .Enabled = False, .BackColor = Color.MistyRose}
        AddHandler btnRejectRequest.Click, AddressOf btnRejectRequest_Click

        btnRevert = New Button() With {.Text = "Revert Validated Rows", .Size = New Size(180, 32), .Location = New Point(806, 546), .Enabled = False, .BackColor = Color.MistyRose}
        AddHandler btnRevert.Click, AddressOf btnRevert_Click

        tabApprove.Controls.AddRange(New Control() {
            btnRefreshPending, dgvPendingRequests, btnOpenRequest, btnReassignRequest, lblCurrentRequest,
            lblFile, txtFilePath, btnBrowse, btnValidate,
            dgvResults, lblSummary, btnExportResults, btnUndo, btnRejectSelectedRows, btnRejectRequest, btnRevert
        })
    End Sub

    ' Exports exactly what's currently shown in dgvResults - i.e. whatever the approver
    ' is looking at right now, whether that's a request's rows (btnOpenRequest_Click) or
    ' an ad-hoc browsed file (btnValidate_Click), post-revert included (AddOrUpdateGridRow
    ' updates Status/Message in place) - so a snapshot taken after a revert pass captures
    ' the real outcome, not just the pre-revert validation preview.
    Private Sub btnExportResults_Click(sender As Object, e As EventArgs)
        If dgvResults.Rows.Count = 0 Then
            MessageBox.Show("Nothing to export - browse/validate a file or open a request first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using saveDialog As New SaveFileDialog With {
            .Filter = "Excel Files (*.xlsx)|*.xlsx",
            .FileName = "StageRevertPreview_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".xlsx"
        }
            If saveDialog.ShowDialog() <> DialogResult.OK Then Return

            Try
                Using workbook As New XLWorkbook()
                    Dim worksheet = workbook.Worksheets.Add("Stage Revert Preview")

                    For colIndex As Integer = 0 To dgvResults.Columns.Count - 1
                        worksheet.Cell(1, colIndex + 1).Value = dgvResults.Columns(colIndex).HeaderText
                    Next
                    worksheet.Row(1).Style.Font.Bold = True

                    For rowIndex As Integer = 0 To dgvResults.Rows.Count - 1
                        Dim gridRow As DataGridViewRow = dgvResults.Rows(rowIndex)
                        For colIndex As Integer = 0 To dgvResults.Columns.Count - 1
                            worksheet.Cell(rowIndex + 2, colIndex + 1).Value = Convert.ToString(gridRow.Cells(colIndex).Value)
                        Next
                    Next

                    worksheet.Columns().AdjustToContents()
                    workbook.SaveAs(saveDialog.FileName)
                End Using

                MessageBox.Show("Exported " & dgvResults.Rows.Count & " row(s) to:" & vbCrLf & saveDialog.FileName, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Could not export the data:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub LoadPendingRequests()
        Try
            dgvPendingRequests.Rows.Clear()
            Dim dt As DataTable = mySig.GetPendingStageRevertRequests(currentUserName, isAdmin)

            Dim logins As New List(Of String)
            For Each r As DataRow In dt.Rows
                logins.Add(Convert.ToString(r("RequestedBy")))
                logins.Add(Convert.ToString(r("AssignedTo")))
            Next
            Dim names As Dictionary(Of String, String) = mySig.GetDisplayNamesForLogins(logins)

            For Each r As DataRow In dt.Rows
                Dim requestedByLoginId As String = Convert.ToString(r("RequestedBy"))
                Dim rowIdx As Integer = dgvPendingRequests.Rows.Add(
                    r("RequestID"), DisplayNameFor(names, requestedByLoginId), Convert.ToDateTime(r("RequestedAt")).ToString("yyyy-MM-dd HH:mm:ss"),
                    DisplayNameFor(names, Convert.ToString(r("AssignedTo"))), r("Status"), r("RowCount"))
                dgvPendingRequests.Rows(rowIdx).Tag = requestedByLoginId ' raw login id, for email lookup - the visible cell holds the friendly display text
            Next
        Catch ex As Exception
            MessageBox.Show("Could not load the pending queue:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnOpenRequest_Click(sender As Object, e As EventArgs)
        If dgvPendingRequests.CurrentRow Is Nothing Then
            MessageBox.Show("Select a request in the queue first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim requestId As Integer = Convert.ToInt32(dgvPendingRequests.CurrentRow.Cells("RequestID").Value)
        Dim requestedByDisplay As String = Convert.ToString(dgvPendingRequests.CurrentRow.Cells("RequestedBy").Value)
        Dim requestedByLoginId As String = Convert.ToString(dgvPendingRequests.CurrentRow.Tag)

        Try
            mySig.MarkStageRevertRequestInProgress(requestId)
            currentRequestId = requestId
            currentRequestRequestedBy = requestedByLoginId
            txtFilePath.Clear()
            rowsToProcess.Clear()
            dgvResults.Rows.Clear()

            Dim dt As DataTable = mySig.GetStageRevertRequestRows(requestId)
            For Each r As DataRow In dt.Rows
                Dim row As New RevertRow With {
                    .RequestRowID = Convert.ToInt32(r("RequestRowID")),
                    .SerialNumber = Convert.ToString(r("SerialNumber")),
                    .SheetCurrentStage = Convert.ToString(r("SheetCurrentStage")),
                    .SheetTargetStage = Convert.ToString(r("SheetTargetStage"))
                }
                If Not IsDBNull(r("RowStatus")) AndAlso Convert.ToString(r("RowStatus")) = "Reverted" Then
                    ' Already reverted in an earlier pass over this request - keep that
                    ' outcome rather than re-validating (its actual stage has moved on).
                    row.Status = "Reverted"
                    row.IsReady = True
                    row.Message = Convert.ToString(r("RowMessage"))
                ElseIf Not IsDBNull(r("RowStatus")) AndAlso Convert.ToString(r("RowStatus")) = "Rejected" Then
                    ' Rejected by an approver - honour that decision instead of re-validating it
                    ' back to Ready (which would make it silently revertable on the next pass).
                    ' The requester gets it reverted by raising it again from My Requests.
                    row.Status = "Rejected"
                    row.IsReady = False
                    row.Message = Convert.ToString(r("RowMessage"))
                Else
                    ValidateRow(row)
                End If
                rowsToProcess.Add(row)
                AddOrUpdateGridRow(dgvResults, row)
            Next

            lblCurrentRequest.Text = "Working on: Request #" & requestId & " from " & requestedByDisplay
            btnRejectRequest.Enabled = True
            btnReassignRequest.Enabled = True
            btnRejectSelectedRows.Enabled = True
            UpdateSummary()
            btnRevert.Enabled = HasActionableRows()
            LoadPendingRequests()
        Catch ex As Exception
            MessageBox.Show("Could not open the request:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRejectRequest_Click(sender As Object, e As EventArgs)
        If currentRequestId <= 0 Then
            MessageBox.Show("Open a request first - ad-hoc (browsed) reverts aren't tied to a request to reject.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim reason As String = Microsoft.VisualBasic.Interaction.InputBox("Reason for rejecting this request:", "Reject Request", "")
        If reason.IsNullOrWhiteSpace() Then Return

        Dim requestId As Integer = currentRequestId
        Dim requestedByLoginId As String = currentRequestRequestedBy
        Try
            mySig.RejectStageRevertRequest(requestId, currentUserName, reason)
            Dim notified As Boolean = NotifyRequesterClosed(requestId, requestedByLoginId, "Rejected", 0, 0, 0, reason)
            If notified Then
                MessageBox.Show("Request #" & requestId & " rejected.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Request #" & requestId & " rejected." & vbCrLf & vbCrLf &
                                "Could not email the requester (" & requestedByLoginId & ") automatically - please let them know directly.",
                                "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            currentRequestId = -1
            currentRequestRequestedBy = ""
            rowsToProcess.Clear()
            dgvResults.Rows.Clear()
            lblCurrentRequest.Text = "Working on: (ad-hoc - browse a file directly, or open a request above)"
            btnRejectRequest.Enabled = False
            btnReassignRequest.Enabled = False
            btnRejectSelectedRows.Enabled = False
            btnRevert.Enabled = False
            UpdateSummary()
            LoadPendingRequests()
        Catch ex As Exception
            MessageBox.Show("Could not reject the request:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Rejects only the rows currently selected in the results grid - for a
    ' mixed-quality sheet where some serials are fine and some are wrong/duplicate,
    ' without forcing the approver to reject (or hold up) the whole request.
    Private Sub btnRejectSelectedRows_Click(sender As Object, e As EventArgs)
        If currentRequestId <= 0 Then
            MessageBox.Show("Open a request first - ad-hoc (browsed) rows aren't tracked per-request to reject individually.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If dgvResults.SelectedRows.Count = 0 Then
            MessageBox.Show("Select one or more rows in the grid first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedGridIndexes As New HashSet(Of Integer)
        For Each gridRow As DataGridViewRow In dgvResults.SelectedRows
            selectedGridIndexes.Add(gridRow.Index)
        Next
        Dim selectedRows = rowsToProcess.Where(Function(r) selectedGridIndexes.Contains(r.GridRowIndex) AndAlso r.Status <> "Reverted").ToList()
        If selectedRows.Count = 0 Then
            MessageBox.Show("None of the selected rows can be rejected (already reverted).", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim reason As String = Microsoft.VisualBasic.Interaction.InputBox("Reason for rejecting " & selectedRows.Count & " selected row(s):", "Reject Selected Rows", "")
        If reason.IsNullOrWhiteSpace() Then Return

        Try
            Dim requestRowIds = selectedRows.Where(Function(r) r.RequestRowID > 0).Select(Function(r) r.RequestRowID).ToList()
            If requestRowIds.Count > 0 Then mySig.RejectStageRevertRequestRows(requestRowIds, reason)

            For Each row In selectedRows
                row.Status = "Rejected"
                row.Message = reason
                row.IsReady = False
                AddOrUpdateGridRow(dgvResults, row)
            Next

            mySig.UpdateStageRevertRequestProgress(currentRequestId, currentUserName)
            Dim notified As Boolean = CheckAndNotifyIfRequestCompleted()

            UpdateSummary()
            btnRevert.Enabled = HasActionableRows()
            LoadPendingRequests()

            If Not notified Then
                MessageBox.Show(selectedRows.Count & " row(s) rejected. This closed the request, but the requester (" & currentRequestRequestedBy & ") could not be emailed automatically - please let them know directly.",
                                "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Could not reject the selected rows:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Reassigns the currently open request to a different approver - e.g. the
    ' current approver is out. Sig_Admin can reassign any open request; a regular
    ' approver can only reassign a request they currently have open (they got there
    ' via the same role-gated tab in the first place, so no extra check is needed
    ' beyond a request being open).
    Private Sub btnReassignRequest_Click(sender As Object, e As EventArgs)
        If currentRequestId <= 0 Then
            MessageBox.Show("Open a request first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim dt As DataTable = mySig.GetStageRevertApprovers()
        Using dlg As New Form() With {
            .Text = "Reassign Request #" & currentRequestId,
            .StartPosition = FormStartPosition.CenterParent,
            .Size = New Size(420, 160),
            .MinimizeBox = False,
            .MaximizeBox = False
        }
            Dim lbl As New Label() With {.Text = "Reassign to:", .AutoSize = True, .Location = New Point(16, 20)}
            Dim cmb As New ComboBox() With {
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Location = New Point(16, 46),
                .Size = New Size(370, 24),
                .DataSource = dt,
                .DisplayMember = "DisplayText",
                .ValueMember = "UserName"
            }
            Dim btnOk As New Button() With {.Text = "Reassign", .Size = New Size(100, 28), .Location = New Point(196, 84)}
            Dim btnCancel As New Button() With {.Text = "Cancel", .Size = New Size(90, 28), .Location = New Point(302, 84)}
            AddHandler btnOk.Click, Sub(s, ev) dlg.DialogResult = DialogResult.OK
            AddHandler btnCancel.Click, Sub(s, ev) dlg.DialogResult = DialogResult.Cancel
            dlg.Controls.AddRange(New Control() {lbl, cmb, btnOk, btnCancel})
            dlg.AcceptButton = btnOk

            If dlg.ShowDialog(Me) <> DialogResult.OK OrElse cmb.SelectedIndex < 0 Then Return

            Dim newApproverLoginId As String = cmb.SelectedValue.ToString()
            Dim newApproverDisplay As String = cmb.Text
            If newApproverLoginId.Equals(currentUserName, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("This request is already with you.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Try
                mySig.ReassignStageRevertRequest(currentRequestId, newApproverLoginId)

                Dim newApproverNotified As Boolean = False
                Try
                    Dim newApproverEmail As String = mySig.GetEmailForLogin(newApproverLoginId)
                    If Not newApproverEmail.IsNullOrWhiteSpace() Then
                        newApproverNotified = mailer.sendStageRevertRequestReassignedMail(newApproverEmail, currentRequestId, currentRequestRequestedBy, currentUserName)
                    End If
                Catch
                    newApproverNotified = False
                End Try

                If newApproverNotified Then
                    MessageBox.Show("Request #" & currentRequestId & " reassigned to " & newApproverDisplay & ".", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Request #" & currentRequestId & " reassigned to " & newApproverDisplay & "." & vbCrLf & vbCrLf &
                                    "Could not email them automatically - please let " & newApproverDisplay & " know directly.",
                                    "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                currentRequestId = -1
                currentRequestRequestedBy = ""
                rowsToProcess.Clear()
                dgvResults.Rows.Clear()
                lblCurrentRequest.Text = "Working on: (ad-hoc - browse a file directly, or open a request above)"
                btnRejectRequest.Enabled = False
                btnReassignRequest.Enabled = False
                btnRejectSelectedRows.Enabled = False
                btnRevert.Enabled = False
                UpdateSummary()
                LoadPendingRequests()
            Catch ex As Exception
                MessageBox.Show("Could not reassign the request:" & vbCrLf & ex.Message, "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' Sends the requester their closed-request notification, resolving the email
    ' only if we actually have a login id to resolve (ad-hoc reverts have none).
    ' Returns True when there was nothing to notify (ad-hoc, no requester login) or
    ' the email was actually sent; False when a real requester exists but no email
    ' could be resolved (or sending threw) - callers must tell the current user to
    ' follow up manually in that case, rather than let it pass silently.
    Private Function NotifyRequesterClosed(requestId As Integer, requestedByLoginId As String, status As String,
                                            revertedCount As Integer, rejectedCount As Integer, failedCount As Integer, rejectReason As String) As Boolean
        If requestedByLoginId.IsNullOrWhiteSpace() Then Return True
        Try
            Dim requesterEmail As String = mySig.GetEmailForLogin(requestedByLoginId)
            If Not requesterEmail.IsNullOrWhiteSpace() Then
                Return mailer.sendStageRevertRequestClosedMail(requesterEmail, requestId, status, currentUserName, revertedCount, rejectedCount, failedCount, rejectReason)
            End If
            Return False
        Catch
            Return False
        End Try
    End Function

    ' After a per-row reject (which can complete a request without a Revert pass),
    ' check whether the request just became Completed and notify the requester if so.
    ' Returns True when there's nothing to report to the caller (not yet completed,
    ' or completed and notified fine); False when completed but the requester
    ' couldn't be auto-notified - caller must tell the current user to follow up.
    Private Function CheckAndNotifyIfRequestCompleted() As Boolean
        If rowsToProcess.All(Function(r) r.Status = "Reverted" OrElse r.Status = "Rejected") Then
            Dim reverted As Integer = rowsToProcess.Where(Function(r) r.Status = "Reverted").Count()
            Dim rejectedRows As Integer = rowsToProcess.Where(Function(r) r.Status = "Rejected").Count()
            Return NotifyRequesterClosed(currentRequestId, currentRequestRequestedBy, "Completed", reverted, rejectedRows, 0, "")
        End If
        Return True
    End Function

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs)
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                txtFilePath.Text = openFileDialog.FileName
                currentRequestId = -1 ' ad-hoc - browsing a file directly leaves any opened request behind
                currentRequestRequestedBy = ""
                lblCurrentRequest.Text = "Working on: (ad-hoc upload - not linked to a request)"
                btnRejectRequest.Enabled = False
                btnReassignRequest.Enabled = False
                btnRejectSelectedRows.Enabled = False
                btnRevert.Enabled = False
                dgvResults.Rows.Clear()
                rowsToProcess.Clear()
                lblSummary.Text = ""
            End If
        End Using
    End Sub

    Private Sub btnValidate_Click(sender As Object, e As EventArgs)
        If txtFilePath.Text.IsNullOrWhiteSpace() Then
            MessageBox.Show("Select an Excel file first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        dgvResults.Rows.Clear()
        rowsToProcess.Clear()
        btnRevert.Enabled = False

        Try
            Cursor = Cursors.WaitCursor
            Using workbook As New XLWorkbook(txtFilePath.Text)
                Dim worksheet = workbook.Worksheet(1)
                For Each xlRow In worksheet.RowsUsed()
                    Dim serial As String = Convert.ToString(xlRow.Cell(1).Value).Trim()
                    If serial.IsNullOrWhiteSpace() Then Continue For
                    If serial.Equals("SERIAL NUMBER", StringComparison.OrdinalIgnoreCase) Then Continue For ' header row

                    Dim row As New RevertRow With {
                        .SerialNumber = serial,
                        .SheetCurrentStage = Convert.ToString(xlRow.Cell(2).Value).Trim(),
                        .SheetTargetStage = Convert.ToString(xlRow.Cell(3).Value).Trim()
                    }
                    ValidateRow(row)
                    rowsToProcess.Add(row)
                    AddOrUpdateGridRow(dgvResults, row)
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not read the Excel file:" & vbCrLf & ex.Message,
                            "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try

        UpdateSummary()
        btnRevert.Enabled = HasActionableRows()
    End Sub

    ' "Actionable" = validated as revertable (Ready or Mismatch) and not already
    ' successfully reverted. Excludes "Reverted" so clicking Revert again after a
    ' run (e.g. to retry rows that failed / hit the safety cap) does not silently
    ' re-run clearLastOp and re-log a duplicate audit entry for units already done.
    Private Function HasActionableRows() As Boolean
        Return rowsToProcess.Any(Function(r) r.IsReady AndAlso r.Status <> "Reverted")
    End Function

    ' Leading op-seq number ("230-POST LOAD..." / "220 X- RAY..." -> 230 / 220), or -1.
    Private Function LeadingSeq(stage As String) As Integer
        If stage Is Nothing Then Return -1
        Dim s As String = stage.Trim()
        Dim i As Integer = 0
        While i < s.Length AndAlso Char.IsDigit(s(i))
            i += 1
        End While
        If i = 0 OrElse i = s.Length OrElse Char.IsLetterOrDigit(s(i)) Then Return -1
        Dim n As Integer
        If Integer.TryParse(s.Substring(0, i), n) Then Return n
        Return -1
    End Function

    ' Comparison key for stage names typed into shop-floor sheets: drops a leading op-seq
    ' (whether followed by "-" or a space), then everything that isn't a letter/digit, so
    ' "220 X- RAY INSPECTION PTH", "220-X-RAY INSPECTION PTH" and "X-RAY INSPECTION PTH"
    ' all compare equal.
    Private Function NormalizeStage(stage As String) As String
        If stage Is Nothing Then Return ""
        Dim s As String = stage.Trim().ToUpperInvariant()
        If LeadingSeq(s) > 0 Then
            Dim i As Integer = 0
            While i < s.Length AndAlso Char.IsDigit(s(i))
                i += 1
            End While
            s = s.Substring(i)
        End If
        Return New String(s.Where(Function(c) Char.IsLetterOrDigit(c)).ToArray())
    End Function

    ' Read-only - safe to run for any user (Submit tab preview, or the approver
    ' workspace). Never mutates anything.
    Private Sub ValidateRow(row As RevertRow)
        If row.SheetCurrentStage.IsNullOrWhiteSpace() OrElse row.SheetTargetStage.IsNullOrWhiteSpace() Then
            row.Status = "Rejected"
            row.Message = "Current Stage / Revert Back Stage missing in sheet"
            Return
        End If

        Dim woId As Long = mySig.getWorkOrderIdForASerialNb(row.SerialNumber)
        If woId <= 0 Then
            row.Status = "Rejected"
            row.Message = "Serial number not found"
            Return
        End If

        Dim wipStage As String = mySig.getWipStageForASerialNb(row.SerialNumber)
        If wipStage Is Nothing Then wipStage = ""
        If wipStage.IsNullOrWhiteSpace() Then
            row.Status = "Rejected"
            row.Message = "Could not read WIP stage for this serial"
            Return
        End If
        ' " (Rework)" / " (ReInspection)" are just the Fail markers FrmStageOut appends to the
        ' stage. Reverting is safe: eSig_ClearLastOperation unlinks the Fail row in place
        ' (SerialNumber + '(ULK)') and resets WipStage from that row's stage, so the marker is
        ' dropped and its rejection rows stop matching the serial (HasOpenReworkRejection
        ' joins on SerialNumber) - nothing is left blocking the unit. Any other "(...)"
        ' marker (e.g. Scrap) is still refused.
        Dim wipStageNoReworkMarker As String = wipStage.Replace("(Rework)", "").Replace("(ReInspection)", "")
        If wipStage.ToUpper() = "CLOSED" OrElse wipStage.ToUpper().Contains("SHORT CLOSED") OrElse
           wipStageNoReworkMarker.Contains("("c) Then
            row.Status = "Rejected"
            row.Message = "Unit is Closed / in Rework / blocked (WIP stage: '" & wipStage & "') - not supported by bulk revert"
            Return
        End If

        ' A "[" in WipStage is NOT a blocked/Rework marker - it means the unit is inside an
        ' active rejection flow (Stage[TargetStage], tracked in TblRejectionFlow - see
        ' SigmaDataHandler.UpdateWipStageForRejectionFlow). That's a normal, revertable
        ' in-process state, but the open TblRejectionFlow record must be closed once the
        ' stage revert succeeds (in RevertOneRow), or it's left pointing at a stage the
        ' unit no longer reflects.
        row.IsInRejectionFlow = wipStage.Contains("["c)

        Dim stageGroup As String = ""
        Dim actualStage As String = mySig.getCurrentStageForASerialNb(woId, row.SerialNumber, stageGroup)
        If actualStage.IsNullOrWhiteSpace() Then
            row.Status = "Rejected"
            row.Message = "Could not resolve the current stage for this serial"
            Return
        End If
        row.ActualStage = actualStage

        ' Resolve the target against the WO's routing BEFORE allowing any revert. Matching the
        ' raw sheet text in the revert loop let a target that never matches (e.g. "220 X- RAY
        ' INSPECTION PTH" - space instead of "-" after the op-seq) step the unit back all the
        ' way to Kitting until the safety cap hit.
        Dim currentSeq As Integer = LeadingSeq(actualStage)
        Dim targetNorm As String = NormalizeStage(row.SheetTargetStage)
        Dim sheetTargetSeq As Integer = LeadingSeq(row.SheetTargetStage)
        Dim matchSeqs As New List(Of Integer)
        For Each op As DataRow In mySig.GetWoRoutingForSerialNb(row.SerialNumber).Rows
            If NormalizeStage(Convert.ToString(op("Stage"))) = targetNorm OrElse
               NormalizeStage(Convert.ToString(op("OperationName"))) = targetNorm Then
                matchSeqs.Add(Convert.ToInt32(op("OperationSequenceNumber")))
            End If
        Next
        If targetNorm = "" OrElse matchSeqs.Count = 0 Then
            row.Status = "Rejected"
            row.Message = "Revert Back Stage '" & row.SheetTargetStage & "' is not a stage in this work order's routing"
            Return
        End If
        Dim targetSeq As Integer
        If sheetTargetSeq > 0 AndAlso matchSeqs.Contains(sheetTargetSeq) Then
            targetSeq = sheetTargetSeq
        ElseIf currentSeq > 0 AndAlso matchSeqs.Any(Function(q) q <= currentSeq) Then
            targetSeq = matchSeqs.Where(Function(q) q <= currentSeq).Max()
        Else
            targetSeq = matchSeqs.Max()
        End If
        ' Equal is only valid for a unit that failed AT the target (still carries the Fail
        ' marker) - reverting removes just the Fail row.
        If currentSeq > 0 AndAlso (targetSeq > currentSeq OrElse (targetSeq = currentSeq AndAlso Not HasReworkMarker(wipStage))) Then
            row.Status = "Rejected"
            row.Message = "Revert Back Stage '" & row.SheetTargetStage & "' (op " & targetSeq & ") is not before the current stage '" & actualStage & "'"
            Return
        End If
        row.TargetSeq = targetSeq
        row.TargetNorm = targetNorm

        row.IsReady = True
        If NormalizeStage(actualStage) <> NormalizeStage(row.SheetCurrentStage) Then
            row.Status = "Mismatch"
            row.Message = "Sheet says current stage '" & row.SheetCurrentStage & "' but actual is '" & actualStage & "' - will revert from the actual stage"
        Else
            row.Status = "Ready"
            row.Message = ""
        End If
    End Sub

    Private Sub AddOrUpdateGridRow(grid As DataGridView, row As RevertRow)
        If row.GridRowIndex < 0 Then
            row.GridRowIndex = grid.Rows.Add(row.SerialNumber, row.SheetCurrentStage, row.SheetTargetStage, row.ActualStage, row.Status, row.Message)
        Else
            Dim gridRow = grid.Rows(row.GridRowIndex)
            gridRow.Cells("ActualStage").Value = row.ActualStage
            gridRow.Cells("Status").Value = row.Status
            gridRow.Cells("Message").Value = row.Message
        End If

        Dim color As Color = Color.White
        Select Case row.Status
            Case "Ready" : color = Color.LightYellow
            Case "Mismatch" : color = Color.Orange
            Case "Reverted" : color = Color.PaleGreen
            Case "Rejected", "Failed" : color = Color.MistyRose
        End Select
        grid.Rows(row.GridRowIndex).DefaultCellStyle.BackColor = color
    End Sub

    Private Sub UpdateSummary()
        Dim ready As Integer = rowsToProcess.Where(Function(r) r.Status = "Ready").Count()
        Dim mismatch As Integer = rowsToProcess.Where(Function(r) r.Status = "Mismatch").Count()
        Dim reverted As Integer = rowsToProcess.Where(Function(r) r.Status = "Reverted").Count()
        Dim rejected As Integer = rowsToProcess.Where(Function(r) r.Status = "Rejected").Count()
        Dim failed As Integer = rowsToProcess.Where(Function(r) r.Status = "Failed").Count()
        lblSummary.Text = "Total: " & rowsToProcess.Count & "   Ready: " & ready & "   Mismatch (stage differs): " & mismatch &
                          "   Reverted: " & reverted & "   Rejected: " & rejected & "   Failed: " & failed
    End Sub

    Private Sub btnRevert_Click(sender As Object, e As EventArgs)
        ' Excludes rows already "Reverted" - lets the approver click Revert again
        ' (e.g. to retry rows that failed / hit the safety cap) without re-running
        ' already-completed reverts and re-logging duplicate audit entries.
        Dim readyRows = rowsToProcess.Where(Function(r) r.IsReady AndAlso r.Status <> "Reverted").ToList()
        If readyRows.Count = 0 Then
            MessageBox.Show("No validated rows are left to revert. Click Validate File first, or everything already reverted successfully.",
                            "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim mismatchCount As Integer = readyRows.Where(Function(r) r.Status = "Mismatch").Count()
        Dim warningLine As String = ""
        If mismatchCount > 0 Then
            warningLine = mismatchCount & " of these are flagged ORANGE (Mismatch) - the sheet's 'Current Stage' did not match the unit's actual stage. " &
                          "They will still be reverted, stepping back from their ACTUAL current stage to the sheet's 'Revert Back Stage'." & vbCrLf & vbCrLf
        End If

        If MessageBox.Show(
            "This will revert " & readyRows.Count & " serial number(s) in the LIVE production database." & vbCrLf & vbCrLf &
            warningLine &
            "Each will be stepped back stage-by-stage until it reaches its 'Revert Back Stage'. This cannot be undone automatically." & vbCrLf & vbCrLf &
            "Continue?",
            "Stage Revert Request", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
            Return
        End If

        Dim batchId As Integer
        Try
            batchId = mySig.BeginStageRevertBatch()
        Catch ex As Exception
            MessageBox.Show("Could not start an undo batch - aborting before touching any data:" & vbCrLf & ex.Message,
                            "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        btnRevert.Enabled = False
        btnValidate.Enabled = False
        btnBrowse.Enabled = False
        btnOpenRequest.Enabled = False
        Cursor = Cursors.WaitCursor
        Try
            For Each row In readyRows
                RevertOneRow(row, batchId)
                AddOrUpdateGridRow(dgvResults, row)
                If row.RequestRowID > 0 Then
                    Try
                        mySig.UpdateStageRevertRequestRowStatus(row.RequestRowID, row.Status, row.Message)
                    Catch
                        ' Row-status bookkeeping failure must not be mistaken for the
                        ' revert itself failing - the revert already happened.
                    End Try
                End If
                Application.DoEvents()
            Next
        Finally
            Cursor = Cursors.Default
            btnValidate.Enabled = True
            btnBrowse.Enabled = True
            btnOpenRequest.Enabled = True
            btnRevert.Enabled = HasActionableRows() ' re-enable so failed rows can be retried
        End Try

        Dim requesterNotifyWarning As String = ""
        If currentRequestId > 0 Then
            Try
                mySig.UpdateStageRevertRequestProgress(currentRequestId, currentUserName, batchId)
                If Not CheckAndNotifyIfRequestCompleted() Then
                    requesterNotifyWarning = vbCrLf & vbCrLf & "Note: this closed the request, but the requester (" & currentRequestRequestedBy & ") could not be emailed automatically - please let them know directly."
                End If
                LoadPendingRequests()
            Catch ex As Exception
                MessageBox.Show("Reverts completed, but the request's status could not be updated:" & vbCrLf & ex.Message,
                                "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If

        UpdateSummary()
        Dim reverted As Integer = readyRows.Where(Function(r) r.Status = "Reverted").Count()
        Dim failed As Integer = readyRows.Where(Function(r) r.Status = "Failed").Count()
        Dim retryHint As String = If(failed > 0, vbCrLf & vbCrLf & failed & " row(s) failed - click Revert Validated Rows again to retry them.", "")
        MessageBox.Show("Done.  Reverted: " & reverted & "   Failed: " & failed & retryHint & requesterNotifyWarning,
                        "Stage Revert Request", MessageBoxButtons.OK, If(requesterNotifyWarning = "", MessageBoxIcon.Information, MessageBoxIcon.Warning))
    End Sub

    ' clearLastOp/eSig_ClearLastOperation only steps back ONE operation per call and
    ' has no target-stage parameter, so reaching an arbitrary "Revert Back Stage"
    ' means calling it repeatedly and re-checking the actual stage after each call.
    ' MaxSteps bounds the loop so a bad/mistyped target can never strip an unbounded
    ' number of completed stages off a unit.
    Private Sub RevertOneRow(row As RevertRow, batchId As Integer)
        Const MaxSteps As Integer = 20
        If row.TargetNorm = "" OrElse row.TargetSeq <= 0 Then
            row.Status = "Failed"
            row.Message = "Revert Back Stage was not resolved against the routing - validate again"
            Return
        End If

        Try
            Dim woId As Long = mySig.getWorkOrderIdForASerialNb(row.SerialNumber)
            Dim stageGroup As String = ""
            Dim currentStage As String = mySig.getCurrentStageForASerialNb(woId, row.SerialNumber, stageGroup)
            Dim steps As Integer = 0

            ' Also keep stepping while the unit still carries a Fail marker: a unit that failed AT
            ' the target stage already reports that stage, but is still in Rework until its Fail
            ' row is reverted.
            While Not IsAtTarget(currentStage, row) OrElse
                  HasReworkMarker(mySig.getWipStageForASerialNb(row.SerialNumber))
                ' Overshoot guard: never step back past the target's op sequence.
                Dim curSeq As Integer = LeadingSeq(currentStage)
                If curSeq > 0 AndAlso curSeq < row.TargetSeq Then
                    row.Status = "Failed"
                    row.Message = "Stopped at '" & currentStage & "' - already before the target (op " & row.TargetSeq & ") after " & steps & " step(s) (undoable via Undo / History)"
                    Return
                End If
                If steps >= MaxSteps Then
                    row.Status = "Failed"
                    row.Message = "Safety limit (" & MaxSteps & " steps) reached without reaching target; stopped at '" & currentStage & "'"
                    Return
                End If

                ' Journal the exact row clearLastOp is about to remove (see
                ' sql/Tbl_StageRevertUndo.sql) BEFORE calling it, so Undo can restore it.
                ' If the journal write fails, abort this row without touching production
                ' data - no undo-safety net means no mutation.
                Dim lastOpId As Long = mySig.GetWorkorderOpsrialnumid(row.SerialNumber)
                If lastOpId <= 0 Then
                    row.Status = "Failed"
                    row.Message = "Could not identify the operation record to revert; stopped after " & steps & " step(s)"
                    Return
                End If
                Dim snapshotDt As DataTable = mySig.GetWorkOrderOpSerialNbSnapshot(lastOpId)
                If snapshotDt.Rows.Count = 0 Then
                    row.Status = "Failed"
                    row.Message = "Could not snapshot the operation record before reverting (undo-safety); stopped after " & steps & " step(s)"
                    Return
                End If
                Dim wipStageBeforeRaw As String = mySig.getWipStageForASerialNb(row.SerialNumber)
                mySig.InsertStageRevertUndoStep(batchId, row.SerialNumber, steps + 1, snapshotDt.Rows(0), wipStageBeforeRaw, currentUserName)

                Dim before As String = currentStage
                mySig.clearLastOp(row.SerialNumber)
                steps += 1
                currentStage = mySig.getCurrentStageForASerialNb(woId, row.SerialNumber, stageGroup)

                ' Reverting a Fail row can leave the computed stage unchanged and only drop the
                ' (Rework) marker from WipStage - that is progress, not a stuck proc.
                Dim wipStageAfterRaw As String = mySig.getWipStageForASerialNb(row.SerialNumber)
                If currentStage.Equals(before, StringComparison.OrdinalIgnoreCase) AndAlso
                   String.Equals(wipStageAfterRaw, wipStageBeforeRaw, StringComparison.OrdinalIgnoreCase) Then
                    row.Status = "Failed"
                    row.Message = "Stage did not change after revert call; stuck at '" & currentStage & "' after " & steps & " step(s) (undoable via Undo / History)"
                    Return
                End If
            End While

            ' clearLastOp leaves the unlinked bookings' sub-assembly marriages in place, so
            ' the unit's own sub-assemblies would read "already linked" when it is staged out
            ' again at the marriage stage. Release them here. Runs even when steps = 0 so a
            ' retry after a failed release (stage already at target) still finishes the job.
            Dim releasedCount As Integer
            Try
                releasedCount = mySig.ReleaseStageRevertSubAssemblies(batchId, row.SerialNumber)
            Catch ex As Exception
                row.ActualStage = currentStage
                row.Status = "Failed"
                row.Message = "Stage reverted to '" & currentStage & "' but sub-assembly marriages were not released (" & ex.Message & ") - click Revert again to retry"
                Return
            End Try

            row.ActualStage = currentStage
            row.Status = "Reverted"
            row.Message = steps & " step(s) - now at '" & currentStage & "'" &
                          If(releasedCount > 0, ", " & releasedCount & " sub-assembly link(s) released", "") &
                          " (undo batch #" & batchId & ")"

            If row.IsInRejectionFlow Then
                ' clearLastOp only touches WorkOrderOpSerialNbs/WipStage - it knows nothing
                ' about TblRejectionFlow, so the open flow record must be closed explicitly
                ' or it's left dangling against a stage the unit no longer reflects.
                If mySig.CloseRejectionFlowForManualRevert(row.SerialNumber) Then
                    row.Message &= " | rejection flow closed manually"
                End If
            End If

            mySig.InsertBlockedUnblockedSN(
                New List(Of String) From {row.SerialNumber},
                "STAGE REVERT BULK",
                currentUserName,
                "From '" & row.SheetCurrentStage & "' to '" & row.SheetTargetStage & "' (" & steps & " step(s), undo batch #" & batchId & ") via FrmStageRevertBulk" &
                If(currentRequestId > 0, " (request #" & currentRequestId & ")", ""))
        Catch ex As Exception
            row.Status = "Failed"
            row.Message = "Error: " & ex.Message
        End Try
    End Sub

    Private Function IsAtTarget(currentStage As String, row As RevertRow) As Boolean
        If NormalizeStage(currentStage) <> row.TargetNorm Then Return False
        Dim curSeq As Integer = LeadingSeq(currentStage)
        Return curSeq <= 0 OrElse curSeq = row.TargetSeq
    End Function

    ' The Fail markers FrmStageOut appends to WipStage (" (Rework)" / " (ReInspection)").
    Private Function HasReworkMarker(wipStage As String) As Boolean
        If wipStage Is Nothing Then Return False
        Return wipStage.Contains("(Rework)") OrElse wipStage.Contains("(ReInspection)")
    End Function

    Private Sub btnUndo_Click(sender As Object, e As EventArgs)
        ShowUndoHistoryDialog()
    End Sub

    ' Lists every batch ever run through this screen (persisted in Tbl_StageRevertUndo,
    ' so it survives closing/reopening the form - the approver may not notice the mistake
    ' until later) and lets the approver undo one. Undo restores the core stage-out
    ' row(s) and WipStage only - see the KNOWN LIMITATION note in
    ' sql/Tbl_StageRevertUndo.sql for what it does NOT cover.
    Private Sub ShowUndoHistoryDialog()
        Dim dlg As New Form() With {
            .Text = "Stage Revert - Undo / History",
            .StartPosition = FormStartPosition.CenterParent,
            .Size = New Size(720, 440),
            .MinimizeBox = False,
            .MaximizeBox = False
        }

        Dim lblHdr As New Label() With {
            .Text = "Past Stage Revert (Bulk) batches, most recent first. Undo restores the reverted serial(s) to their state immediately before that batch ran.",
            .AutoSize = True,
            .MaximumSize = New Size(680, 0),
            .Location = New Point(12, 12)
        }

        Dim dgvBatches As New DataGridView() With {
            .Location = New Point(12, 56),
            .Size = New Size(680, 280),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        dgvBatches.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn() With {.HeaderText = "Batch #", .Name = "BatchID", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.HeaderText = "When", .Name = "BatchTime", .FillWeight = 24},
            New DataGridViewTextBoxColumn() With {.HeaderText = "By", .Name = "CreatedBy", .FillWeight = 16},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Serials", .Name = "SerialCount", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Steps", .Name = "StepCount", .FillWeight = 12},
            New DataGridViewTextBoxColumn() With {.HeaderText = "Status", .Name = "StatusCol", .FillWeight = 16}
        })

        Dim btnUndoSelected As New Button() With {
            .Text = "Undo Selected Batch",
            .Size = New Size(160, 30),
            .Location = New Point(12, 362),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .BackColor = Color.MistyRose
        }
        Dim btnRefresh As New Button() With {
            .Text = "Refresh",
            .Size = New Size(90, 30),
            .Location = New Point(182, 362),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }
        Dim btnCloseDlg As New Button() With {
            .Text = "Close",
            .Size = New Size(90, 30),
            .Location = New Point(602, 362),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        }

        Dim loadBatches As Action = Sub()
            dgvBatches.Rows.Clear()
            Try
                Dim dt As DataTable = mySig.GetStageRevertBatches()
                For Each r As DataRow In dt.Rows
                    Dim isUndone As Boolean = (Convert.ToInt32(r("IsUndone")) = 1)
                    Dim rowIdx As Integer = dgvBatches.Rows.Add(
                        r("BatchID"), Convert.ToDateTime(r("BatchTime")).ToString("yyyy-MM-dd HH:mm:ss"),
                        r("CreatedBy"), r("SerialCount"), r("StepCount"),
                        If(isUndone, "Undone", "Active"))
                    If isUndone Then
                        dgvBatches.Rows(rowIdx).DefaultCellStyle.BackColor = Color.LightGray
                        dgvBatches.Rows(rowIdx).DefaultCellStyle.ForeColor = Color.DimGray
                    End If
                Next
            Catch ex As Exception
                MessageBox.Show("Could not load revert batches:" & vbCrLf & ex.Message,
                                "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        AddHandler btnRefresh.Click, Sub(s, ev) loadBatches()
        AddHandler btnCloseDlg.Click, Sub(s, ev) dlg.Close()
        AddHandler btnUndoSelected.Click, Sub(s, ev)
                                               If dgvBatches.CurrentRow Is Nothing Then
                                                   MessageBox.Show("Select a batch first.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                                   Return
                                               End If
                                               Dim batchId As Integer = Convert.ToInt32(dgvBatches.CurrentRow.Cells("BatchID").Value)
                                               If Convert.ToString(dgvBatches.CurrentRow.Cells("StatusCol").Value) = "Undone" Then
                                                   MessageBox.Show("Batch #" & batchId & " has already been undone.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                                   Return
                                               End If
                                               Dim serialCount = dgvBatches.CurrentRow.Cells("SerialCount").Value
                                               Dim stepCount = dgvBatches.CurrentRow.Cells("StepCount").Value

                                               If MessageBox.Show(
                                                   "Undo batch #" & batchId & "?" & vbCrLf & vbCrLf &
                                                   "This will restore " & serialCount & " serial(s) (" & stepCount & " step(s)) to their state immediately before that revert batch ran, in the LIVE production database." & vbCrLf & vbCrLf &
                                                   "This restores the stage-out record and WIP stage only - it does not restore any rejection / sub-assembly / backend-trace records that may also have been affected by the original revert." & vbCrLf & vbCrLf &
                                                   "Continue?",
                                                   "Stage Revert Request", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                                                   Return
                                               End If

                                               Try
                                                   mySig.UndoStageRevertBatch(batchId, currentUserName)
                                                   MessageBox.Show("Batch #" & batchId & " undone.", "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                                   loadBatches()
                                                   RevalidateLoadedRows()
                                               Catch ex As Exception
                                                   MessageBox.Show("Could not undo batch #" & batchId & ":" & vbCrLf & ex.Message,
                                                                   "Stage Revert Request", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                               End Try
                                           End Sub

        dlg.Controls.AddRange(New Control() {lblHdr, dgvBatches, btnUndoSelected, btnRefresh, btnCloseDlg})
        loadBatches()
        dlg.ShowDialog(Me)
    End Sub

    ' Re-runs validation against the currently loaded rows (ad-hoc file or opened
    ' request) so the grid reflects reality after an Undo restores a serial's stage.
    Private Sub RevalidateLoadedRows()
        If rowsToProcess.Count = 0 Then Return
        For Each row In rowsToProcess
            row.IsReady = False
            row.Status = ""
            row.Message = ""
            row.ActualStage = ""
            ValidateRow(row)
            AddOrUpdateGridRow(dgvResults, row)
            If row.RequestRowID > 0 Then
                Try
                    mySig.UpdateStageRevertRequestRowStatus(row.RequestRowID, row.Status, row.Message)
                Catch
                End Try
            End If
        Next
        UpdateSummary()
        btnRevert.Enabled = HasActionableRows()
    End Sub

#End Region

    Private Sub FrmStageRevertBulk_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'FrmStageRevertBulk
        '
        Me.ClientSize = New System.Drawing.Size(674, 261)
        Me.Name = "FrmStageRevertBulk"
        Me.ResumeLayout(False)

    End Sub
End Class
