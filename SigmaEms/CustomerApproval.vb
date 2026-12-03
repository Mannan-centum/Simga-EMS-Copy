Imports DomainLoginInAppication

Public Class CustomerApproval

    ' How the form was opened from CustomerApprovalIndex:
    '   NewEntry - enter a WO, upload documents, Submit (Approvals section hidden).
    '   Details  - a saved record, everything read-only (Download still works).
    '   Approval - a saved record, read-only except the Approvals rows the user's role allows.
    Public Enum CustomerApprovalMode
        NewEntry
        Details
        Approval
    End Enum

    ' Set these before ShowDialog(); defaults keep the plain new-entry behaviour.
    Public Property OpenMode As CustomerApprovalMode = CustomerApprovalMode.NewEntry
    Public Property CustomerIdToLoad As Integer = -1

    Private ReadOnly mySig As New SigmaDataHandler

    ' CustomerApprovalStage.CustomerID of the record on screen; -1 when nothing is submitted yet.
    Private currentCustomerId As Integer = -1

    ' Which approval row(s) the logged-in user may act on (from Login.AccessibleRoles).
    Private isApprover1 As Boolean = False
    Private isApprover2 As Boolean = False

    ' Saved decision per level ("" = not decided yet).
    Private approval1Status As String = ""
    Private approval2Status As String = ""

    ' True while the entry inputs must stay read-only (saved record / Details / Approval mode).
    Private entryLocked As Boolean = False

    Private Const ProductAuditChecklistFolder As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\CustomerApproval\ProductAuditChecklists"
    Private Const FairDocFolder As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\CustomerApproval\FAIRDoc"
    Private Const CustomerConcessionsFolder As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\CustomerApproval\CustomerConcessions"
    Private Const CustomerObservationFolder As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\CustomerApproval\CustomerObservation"

    Public Const StatusApproved As String = "Approved"
    Public Const StatusRejected As String = "Rejected"

    ' Optional documents 2-4: ticking "Not Applicable" shows NA in the file box instead of a file.
    ' Saved to the Checkboxfor... columns as NA (ticked) / Uploaded (file attached).
    Private Const DocNotApplicable As String = "NA"
    Private Const DocUploaded As String = "Uploaded"

    Private Sub CustomerApproval_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Submit stays disabled until a work order's details are loaded.
        btnSubmit.Enabled = False
        ' Employee ID is always the approver's login, never typed.
        txtEmployeeID1.ReadOnly = True
        txtEmployeeID2.ReadOnly = True

        GetApproverRoles(mySig, isApprover1, isApprover2)

        If OpenMode = CustomerApprovalMode.NewEntry Then
            ' Approvals are given from the index's Approval button, not while entering.
            grpApprovals.Visible = False
            Return
        End If

        ' Details / Approval: show one saved record, not editable as an entry.
        Me.Text = If(OpenMode = CustomerApprovalMode.Details, "Customer Approval - Details", "Customer Approval - Approval")
        EnablePageScroll()
        txtWorkOrderNumber.ReadOnly = True
        btnSubmit.Visible = False
        SetEntryInputsLocked(True)

        Try
            Dim dt As DataTable = mySig.GetCustomerApprovalStageById(CustomerIdToLoad)
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Customer Approval record " & CustomerIdToLoad & " was not found.", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                grpApprovals.Visible = False
                Return
            End If
            txtWorkOrderNumber.Text = Convert.ToString(dt.Rows(0)("WorkOrderNumber"))
            ShowSavedApproval(dt.Rows(0))
        Catch ex As Exception
            MessageBox.Show("Failed to load Customer Approval: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Error)
            grpApprovals.Visible = False
        End Try
    End Sub

    ' Details / Approval only: the whole page scrolls. The page is taller than a 768-high laptop
    ' screen, and AutoScroll only shows a scroll bar when the window is smaller than its content,
    ' so the window is also shrunk to the screen's working area (and centred) when it doesn't fit.
    Private Sub EnablePageScroll()
        Me.AutoScroll = True
        Dim area As System.Drawing.Rectangle = Screen.FromPoint(Cursor.Position).WorkingArea
        If Me.Height <= area.Height AndAlso Me.Width <= area.Width Then Return
        Me.Size = New System.Drawing.Size(Math.Min(Me.Width, area.Width), Math.Min(Me.Height, area.Height))
        Me.Location = New System.Drawing.Point(area.Left + (area.Width - Me.Width) \ 2, area.Top + (area.Height - Me.Height) \ 2)
    End Sub

    ' Reads Login.AccessibleRoles fresh for the logged-in User ID (not the list cached at sign-in).
    ' Shared so CustomerApprovalIndex gates its Approval button with the same rule.
    ' Can't verify -> neither role (fail closed).
    Public Shared Sub GetApproverRoles(ByVal sig As SigmaDataHandler, ByRef approver1 As Boolean, ByRef approver2 As Boolean)
        approver1 = False
        approver2 = False
        Dim roles As New List(Of String)
        Try
            For Each r As String In sig.GetAccessibleRolesForLogin(currentUserName.Trim()).Split(","c)
                If r.Trim() <> "" Then roles.Add(r.Trim().ToUpperInvariant())
            Next
        Catch ex As Exception
            MessageBox.Show("Could not verify approval access: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
        approver1 = roles.Contains("SIG_CUSTOMERQUALITYAPPROVAL_APPROVAL1")
        approver2 = roles.Contains("SIG_CUSTOMERHEADAPPROVAL_APPROVAL2")
    End Sub

    ' Enables only what the mode + role + saved decision allow.
    Private Sub ApplyApprovalAccess()
        Select Case OpenMode
            Case CustomerApprovalMode.NewEntry
                grpApprovals.Visible = False
                Return
            Case CustomerApprovalMode.Details
                grpApprovals.Visible = True
                SetApprovalRowEnabled(txtRemarks1, btnApprove1, btnReject1, False)
                SetApprovalRowEnabled(txtRemarks2, btnApprove2, btnReject2, False)
            Case CustomerApprovalMode.Approval
                grpApprovals.Visible = isApprover1 OrElse isApprover2
                ' A level that is already Approved/Rejected can't be decided again.
                SetApprovalRowEnabled(txtRemarks1, btnApprove1, btnReject1, isApprover1 AndAlso approval1Status = "")
                SetApprovalRowEnabled(txtRemarks2, btnApprove2, btnReject2, isApprover2 AndAlso approval2Status = "")
                ' Undecided own row shows the logged-in user - they can only approve as themselves.
                If isApprover1 AndAlso approval1Status = "" Then txtEmployeeID1.Text = currentUserName.Trim()
                If isApprover2 AndAlso approval2Status = "" Then txtEmployeeID2.Text = currentUserName.Trim()
        End Select
    End Sub

    Private Sub SetApprovalRowEnabled(ByVal remarks As TextBox, ByVal approve As Button, ByVal reject As Button, ByVal enabled As Boolean)
        remarks.ReadOnly = Not enabled
        approve.Enabled = enabled
        reject.Enabled = enabled
    End Sub

    Private Sub txtWorkOrderNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles txtWorkOrderNumber.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True
        If OpenMode <> CustomerApprovalMode.NewEntry Then Return
        LoadWorkOrderDetails(txtWorkOrderNumber.Text.Trim())
    End Sub

    Private Sub LoadWorkOrderDetails(ByVal woNb As String)
        ClearWorkOrderDetails()
        If woNb = "" Then
            MessageBox.Show("Enter a Work Order Number.", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Already submitted -> show the saved record and its files instead of a fresh entry.
            Dim saved As DataTable = mySig.GetCustomerApprovalStageForWo(woNb)
            If saved.Rows.Count > 0 Then
                ShowSavedApproval(saved.Rows(0))
                Return
            End If

            Dim dt As DataTable = mySig.GetCustomerApprovalWoDetails(woNb)
            If dt.Rows.Count = 0 Then
                MessageBox.Show("No details found for Work Order " & woNb & ".", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtWorkOrderNumber.SelectAll()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            txtProject.Text = Convert.ToString(row("Project"))
            txtProduct.Text = Convert.ToString(row("ProductCode"))
            txtProductDescription.Text = Convert.ToString(row("ProductDescription"))
            txtTotalSerialNumbers.Text = Convert.ToString(row("SerialNumberCount"))
            btnSubmit.Enabled = True
        Catch ex As Exception
            MessageBox.Show("Failed to load Work Order details: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ShowSavedApproval(ByVal row As DataRow)
        currentCustomerId = CInt(row("CustomerID"))
        txtProject.Text = Convert.ToString(row("Project"))
        txtProduct.Text = Convert.ToString(row("ProductCode"))
        txtProductDescription.Text = Convert.ToString(row("ProductDescription"))
        txtTotalSerialNumbers.Text = Convert.ToString(row("TotalSerialnumber"))

        approval1Status = Convert.ToString(row("Approver1Status")).Trim()
        approval2Status = Convert.ToString(row("Approver2Status")).Trim()
        txtEmployeeID1.Text = Convert.ToString(row("Approver1EmployeeID"))
        txtRemarks1.Text = Convert.ToString(row("Approver1Remarks"))
        ShowApprovalStatus(lblStatus1, approval1Status, row("Approver1Date"))
        txtEmployeeID2.Text = Convert.ToString(row("Approver2EmployeeID"))
        txtRemarks2.Text = Convert.ToString(row("Approver2Remarks"))
        ShowApprovalStatus(lblStatus2, approval2Status, row("Approver2Date"))

        txtOverallRemarks.Text = Convert.ToString(row("OverallRemarks"))
        ' NA ticks come from the row, so set them first - they must show even if the share is unreachable.
        Dim na2 As Boolean = ShowSavedNa(chkNaDoc2, row("CheckboxforFAIRDoc"))
        Dim na3 As Boolean = ShowSavedNa(chkNaDoc3, row("CheckboxforCustomerConcessiondeviation"))
        Dim na4 As Boolean = ShowSavedNa(chkNaDoc4, row("CheckboxforObservationAndComments"))
        ShowSavedFiles(na2, na3, na4)

        ' Already submitted - a second Submit would create a duplicate record.
        btnSubmit.Enabled = False
        SetEntryInputsLocked(True)
        ApplyApprovalAccess()
    End Sub

    ' Status sits right after the Employee ID box: "Approved (30-09-2026)" in green,
    ' "Rejected (30-09-2026)" in red, "Pending" while undecided.
    Private Sub ShowApprovalStatus(ByVal lbl As Label, ByVal status As String, ByVal decidedOn As Object)
        If status = "" Then
            lbl.Text = If(currentCustomerId < 0, "", "Pending")
            lbl.ForeColor = System.Drawing.Color.DarkOrange
            Return
        End If
        Dim text As String = status
        If decidedOn IsNot Nothing AndAlso decidedOn IsNot DBNull.Value Then
            text &= " (" & CDate(decidedOn).ToString("dd-MM-yyyy") & ")"
        End If
        lbl.Text = text
        If String.Equals(status, StatusApproved, StringComparison.OrdinalIgnoreCase) Then
            lbl.ForeColor = System.Drawing.Color.Green
        ElseIf String.Equals(status, StatusRejected, StringComparison.OrdinalIgnoreCase) Then
            lbl.ForeColor = System.Drawing.Color.Red
        Else
            lbl.ForeColor = System.Drawing.SystemColors.ControlText
        End If
    End Sub

    ' Saved optional document's NA tick: ticked -> "NA" in the box. Returns whether it was NA.
    Private Function ShowSavedNa(ByVal chk As CheckBox, ByVal savedFlag As Object) As Boolean
        Dim isNa As Boolean = String.Equals(Convert.ToString(savedFlag).Trim(), DocNotApplicable, StringComparison.OrdinalIgnoreCase)
        chk.Checked = isNa   ' fires chkNaDoc_CheckedChanged, which sets "NA" / clears the box
        Return isNa
    End Function

    ' Fills each document box with the file saved on the share (UNC) for this record.
    ' One impersonated logon for all four lookups - the share is reached as the domain service
    ' account, same as every other upload in Sigma, not as the operator's Windows login.
    Private Sub ShowSavedFiles(ByVal na2 As Boolean, ByVal na3 As Boolean, ByVal na4 As Boolean)
        Try
            Using impersonator As New dvImpersonator()
                impersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
                txtDoc1.Text = FindSavedFile(ProductAuditChecklistFolder, currentCustomerId)
                If Not na2 Then txtDoc2.Text = FindSavedFile(FairDocFolder, currentCustomerId)
                If Not na3 Then txtDoc3.Text = FindSavedFile(CustomerConcessionsFolder, currentCustomerId)
                If Not na4 Then txtDoc4.Text = FindSavedFile(CustomerObservationFolder, currentCustomerId)
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not read saved files from the share: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' New-entry inputs (files, NA ticks, Overall Remarks) are fixed once a record is saved or shown read-only.
    Private Sub SetEntryInputsLocked(ByVal locked As Boolean)
        entryLocked = locked
        btnUpload1.Enabled = Not locked
        txtDoc1.ReadOnly = locked
        For Each c As CheckBox In {chkNaDoc2, chkNaDoc3, chkNaDoc4}
            c.Enabled = Not locked
            ApplyNaState(c)
        Next
        txtOverallRemarks.ReadOnly = locked
    End Sub

    Private Sub chkNaDoc_CheckedChanged(sender As Object, e As EventArgs) Handles chkNaDoc2.CheckedChanged, chkNaDoc3.CheckedChanged, chkNaDoc4.CheckedChanged
        Dim chk As CheckBox = DirectCast(sender, CheckBox)
        Dim txt As TextBox = OptionalDocBox(chk)
        If chk.Checked Then
            txt.Text = DocNotApplicable
        ElseIf txt.Text = DocNotApplicable Then
            txt.Text = ""
        End If
        ApplyNaState(chk)
    End Sub

    ' Ticked NA -> no file can be picked; unticked -> Upload is available (and the file mandatory).
    Private Sub ApplyNaState(ByVal chk As CheckBox)
        Dim txt As TextBox = OptionalDocBox(chk)
        Dim btn As Button = If(chk Is chkNaDoc2, btnUpload2, If(chk Is chkNaDoc3, btnUpload3, btnUpload4))
        btn.Enabled = Not entryLocked AndAlso Not chk.Checked
        txt.ReadOnly = entryLocked OrElse chk.Checked
    End Sub

    Private Function OptionalDocBox(ByVal chk As CheckBox) As TextBox
        Return If(chk Is chkNaDoc2, txtDoc2, If(chk Is chkNaDoc3, txtDoc3, txtDoc4))
    End Function

    ' Files are saved as "<CustomerID>.<ext>" - returns the full UNC path, or "" if none is on the share.
    ' Caller must already be logged on to the share (ShowSavedFiles).
    Private Function FindSavedFile(ByVal folder As String, ByVal customerId As Integer) As String
        If Not System.IO.Directory.Exists(folder) Then Return ""
        Dim files As String() = System.IO.Directory.GetFiles(folder, customerId.ToString() & ".*")
        If files.Length > 0 Then Return files(0)
        Return ""
    End Function

    Private Sub ClearWorkOrderDetails()
        currentCustomerId = -1
        approval1Status = ""
        approval2Status = ""
        txtProject.Text = ""
        txtProduct.Text = ""
        txtProductDescription.Text = ""
        txtTotalSerialNumbers.Text = ""
        chkNaDoc2.Checked = False
        chkNaDoc3.Checked = False
        chkNaDoc4.Checked = False
        txtDoc1.Text = ""
        txtDoc2.Text = ""
        txtDoc3.Text = ""
        txtDoc4.Text = ""
        txtOverallRemarks.Text = ""
        SetEntryInputsLocked(OpenMode <> CustomerApprovalMode.NewEntry)
        txtEmployeeID1.Text = ""
        txtRemarks1.Text = ""
        ShowApprovalStatus(lblStatus1, "", Nothing)
        txtEmployeeID2.Text = ""
        txtRemarks2.Text = ""
        ShowApprovalStatus(lblStatus2, "", Nothing)
        btnSubmit.Enabled = False
    End Sub

    Private Sub btnUpload1_Click(sender As Object, e As EventArgs) Handles btnUpload1.Click
        PickFile(txtDoc1, "Select Product Audit Checklist")
    End Sub

    Private Sub btnDownload1_Click(sender As Object, e As EventArgs) Handles btnDownload1.Click
        DownloadSavedFile(txtDoc1, ProductAuditChecklistFolder, "Product Audit Checklist", "ProductAuditChecklist")
    End Sub

    Private Sub btnUpload2_Click(sender As Object, e As EventArgs) Handles btnUpload2.Click
        PickFile(txtDoc2, "Select FAIR Document")
    End Sub

    Private Sub btnDownload2_Click(sender As Object, e As EventArgs) Handles btnDownload2.Click
        DownloadSavedFile(txtDoc2, FairDocFolder, "FAIR Document", "FAIR")
    End Sub

    Private Sub btnUpload3_Click(sender As Object, e As EventArgs) Handles btnUpload3.Click
        PickFile(txtDoc3, "Select Customer Concessions/Deviations")
    End Sub

    Private Sub btnDownload3_Click(sender As Object, e As EventArgs) Handles btnDownload3.Click
        DownloadSavedFile(txtDoc3, CustomerConcessionsFolder, "Customer Concessions/Deviations", "CustomerConcessions")
    End Sub

    Private Sub btnUpload4_Click(sender As Object, e As EventArgs) Handles btnUpload4.Click
        PickFile(txtDoc4, "Select Customer Observations and Comments")
    End Sub

    Private Sub btnDownload4_Click(sender As Object, e As EventArgs) Handles btnDownload4.Click
        DownloadSavedFile(txtDoc4, CustomerObservationFolder, "Customer Observations and Comments", "CustomerObservation")
    End Sub

    ' Picks the local file only - it is copied to the share (named by the new ID) on Submit.
    Private Sub PickFile(ByVal target As TextBox, ByVal title As String)
        Using dlg As New OpenFileDialog()
            dlg.Title = title
            dlg.Filter = "All Files (*.*)|*.*"
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                target.Text = dlg.FileName
            End If
        End Using
    End Sub

    ' Saves a copy of the document stored on the share for this record wherever the user picks.
    ' The share (UNC) is read under the impersonated logon; the local copy is written as the user.
    Private Sub DownloadSavedFile(ByVal source As TextBox, ByVal folder As String, ByVal docName As String, ByVal fileTag As String)
        Dim path As String = source.Text.Trim()
        If currentCustomerId < 0 OrElse path = "" OrElse Not path.StartsWith(folder, StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("No saved " & docName & " for this Work Order.", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim savePath As String
        Using dlg As New SaveFileDialog()
            dlg.Title = "Save " & docName
            Dim ext As String = System.IO.Path.GetExtension(path)
            dlg.FileName = txtWorkOrderNumber.Text.Trim() & "_" & fileTag & ext
            dlg.Filter = "Original format (*" & ext & ")|*" & ext & "|All Files (*.*)|*.*"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            savePath = dlg.FileName
        End Using

        Dim fileBytes As Byte() = Nothing
        Me.Cursor = Cursors.WaitCursor
        Try
            Using impersonator As New dvImpersonator()
                impersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
                If Not System.IO.File.Exists(path) Then
                    MessageBox.Show("File not found on the share:" & vbCrLf & path, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                fileBytes = System.IO.File.ReadAllBytes(path)
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not read the file from the share: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            Me.Cursor = Cursors.Default
        End Try

        Try
            System.IO.File.WriteAllBytes(savePath, fileBytes)
            MessageBox.Show("Downloaded to:" & vbCrLf & savePath, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Download failed: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim woNb As String = txtWorkOrderNumber.Text.Trim()
        If woNb = "" OrElse txtProduct.Text = "" Then
            MessageBox.Show("Enter a Work Order Number and press Enter to load its details first.", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' (picked file box, destination folder, display name, NA checkbox) per document.
        ' Document 1 has no NA option - it is always mandatory.
        Dim docs As New List(Of Tuple(Of TextBox, String, String, CheckBox)) From {
            Tuple.Create(txtDoc1, ProductAuditChecklistFolder, "Product Audit Checklist", CType(Nothing, CheckBox)),
            Tuple.Create(txtDoc2, FairDocFolder, "FAIR Document", chkNaDoc2),
            Tuple.Create(txtDoc3, CustomerConcessionsFolder, "Customer Concessions/Deviations", chkNaDoc3),
            Tuple.Create(txtDoc4, CustomerObservationFolder, "Customer Observations and Comments", chkNaDoc4)
        }
        Dim files As New List(Of KeyValuePair(Of String, String))
        For Each doc As Tuple(Of TextBox, String, String, CheckBox) In docs
            If doc.Item4 IsNot Nothing AndAlso doc.Item4.Checked Then Continue For   ' NA - nothing to upload
            Dim src As String = doc.Item1.Text.Trim()
            If src = "" Then
                MessageBox.Show(If(doc.Item4 Is Nothing,
                                   doc.Item3 & " is mandatory. Please upload the file.",
                                   "Please upload the " & doc.Item3 & " file, or tick Not Applicable (NA)."),
                                "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If Not System.IO.File.Exists(src) Then
                MessageBox.Show(doc.Item3 & " file not found:" & vbCrLf & src, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            files.Add(New KeyValuePair(Of String, String)(src, doc.Item2))
        Next

        Me.Cursor = Cursors.WaitCursor
        Try
            ' The copies go to the UNC share, so the whole submit (insert + copies) runs under the
            ' impersonated domain logon - same as every other Sigma upload. The DB uses SQL auth, so it is unaffected.
            Dim approvalId As Integer
            Using impersonator As New dvImpersonator()
                impersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
                approvalId = mySig.SubmitCustomerApproval(woNb, txtProject.Text, txtProduct.Text, txtProductDescription.Text,
                                                          txtTotalSerialNumbers.Text, txtOverallRemarks.Text.Trim(),
                                                          NaFlag(chkNaDoc2), NaFlag(chkNaDoc3), NaFlag(chkNaDoc4), files)
            End Using
            Me.Cursor = Cursors.Default
            ' Show where each file was saved on the share.
            For Each doc As Tuple(Of TextBox, String, String, CheckBox) In docs
                If doc.Item4 IsNot Nothing AndAlso doc.Item4.Checked Then Continue For
                Dim src As String = doc.Item1.Text.Trim()
                doc.Item1.Text = System.IO.Path.Combine(doc.Item2, approvalId.ToString() & System.IO.Path.GetExtension(src))
            Next
            currentCustomerId = approvalId
            btnSubmit.Enabled = False
            SetEntryInputsLocked(True)
            MessageBox.Show("Customer Approval submitted. ID: " & approvalId, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            MessageBox.Show("Submit failed: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Value stored in the Checkboxfor... column for an optional document.
    Private Function NaFlag(ByVal chk As CheckBox) As String
        Return If(chk.Checked, DocNotApplicable, DocUploaded)
    End Function

#Region "Approve / Reject"

    Private Sub btnApprove1_Click(sender As Object, e As EventArgs) Handles btnApprove1.Click
        RecordDecision(1, StatusApproved)
    End Sub

    Private Sub btnReject1_Click(sender As Object, e As EventArgs) Handles btnReject1.Click
        RecordDecision(1, StatusRejected)
    End Sub

    Private Sub btnApprove2_Click(sender As Object, e As EventArgs) Handles btnApprove2.Click
        RecordDecision(2, StatusApproved)
    End Sub

    Private Sub btnReject2_Click(sender As Object, e As EventArgs) Handles btnReject2.Click
        RecordDecision(2, StatusRejected)
    End Sub

    Private Sub RecordDecision(ByVal level As Integer, ByVal status As String)
        ' Re-check the role at click time - the buttons are only a convenience.
        Dim allowed As Boolean = If(level = 1, isApprover1, isApprover2)
        If OpenMode <> CustomerApprovalMode.Approval OrElse Not allowed OrElse currentCustomerId < 0 Then
            MessageBox.Show("You are not allowed to give Approval " & level & ".", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim remarksBox As TextBox = If(level = 1, txtRemarks1, txtRemarks2)
        Dim remarks As String = remarksBox.Text.Trim()
        If status = StatusRejected AndAlso remarks = "" Then
            MessageBox.Show("Remarks are mandatory when rejecting.", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            remarksBox.Focus()
            Return
        End If

        If MessageBox.Show(If(status = StatusApproved, "Approve", "Reject") & " Approval " & level & " for Work Order " & txtWorkOrderNumber.Text & "?",
                           "Customer Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            If Not mySig.SetCustomerApprovalDecision(currentCustomerId, level, status, currentUserName.Trim(), remarks) Then
                MessageBox.Show("Approval " & level & " has already been decided by someone else. Reloading.", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Approval " & level & ": " & status, "Customer Approval", MessageBoxButtons.OK,
                                If(status = StatusApproved, MessageBoxIcon.Information, MessageBoxIcon.Exclamation))
            End If
            ' Reload so the status/colour, date, Employee ID and button state come from what's actually saved
            ' (the Employee ID box then shows the user name stored with the decision).
            Dim dt As DataTable = mySig.GetCustomerApprovalStageById(currentCustomerId)
            If dt.Rows.Count > 0 Then ShowSavedApproval(dt.Rows(0))
        Catch ex As Exception
            MessageBox.Show("Failed to save Approval " & level & ": " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

End Class
