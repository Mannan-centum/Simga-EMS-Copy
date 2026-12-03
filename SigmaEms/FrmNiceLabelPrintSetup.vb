Imports System.IO

Public Class FrmNiceLabelPrintSetup

    Dim mySig As New SigmaDataHandler

    ' Reference label images live on the file share, one per project, named <ProjectName>.png.
    Private Const LabelImageFolder As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\ThalesNiceLabelPrintImage"

    ' Image picked via Upload Image; written to the share only when Add / Update succeeds.
    Private pendingImagePath As String = ""

    Private Sub FrmNiceLabelPrintSetup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()
        LoadProjects()
        If currentUserDbRoles.Contains("Sig_Admin") Then
            pnlAdmin.Visible = True
            Me.ClientSize = New System.Drawing.Size(784, 600)
        End If
    End Sub

    Private Sub FrmNiceLabelPrintSetup_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub LoadProjects()
        Dim dt As DataTable = mySig.GetNiceLabelProjects()
        dgvProjects.DataSource = dt
        If dgvProjects.Columns.Count > 0 Then
            dgvProjects.Columns("ProjectName").HeaderText = "Project Name"
            dgvProjects.Columns("CurrentWorkOrder").HeaderText = "Current Work Order"
            dgvProjects.Columns("UpdatedBy").HeaderText = "Last Updated By"
            dgvProjects.Columns("UpdatedAt").HeaderText = "Updated At"
        End If
        lblStatus.Text = ""
    End Sub

    Private Sub dgvProjects_SelectionChanged(sender As Object, e As EventArgs) Handles dgvProjects.SelectionChanged
        If dgvProjects.CurrentRow Is Nothing OrElse dgvProjects.CurrentRow.IsNewRow Then Exit Sub
        Dim projectName As String = dgvProjects.CurrentRow.Cells("ProjectName").Value.ToString()
        lblProjectVal.Text = projectName
        Dim curWo As String = If(IsDBNull(dgvProjects.CurrentRow.Cells("CurrentWorkOrder").Value), "",
                                 dgvProjects.CurrentRow.Cells("CurrentWorkOrder").Value.ToString())
        lblCurrentWoVal.Text = If(curWo = "", "(not set)", curWo)
        txtWorkOrder.Text = curWo
        btnApply.Enabled = True
        lblStatus.Text = ""
        If pnlAdmin.Visible Then
            txtAdminProject.Text = projectName
            txtAdminQuery.Text = mySig.GetNiceLabelQueryTemplate(projectName)
            pendingImagePath = ""
            lblImageFile.Text = If(File.Exists(GetLabelImagePath(projectName)),
                                   "Existing image on share (upload to replace)",
                                   "(no label image selected)")
        End If
    End Sub

    Private Function GetLabelImagePath(ByVal projectName As String) As String
        Dim safeName As String = projectName.Trim()
        For Each c As Char In Path.GetInvalidFileNameChars()
            safeName = safeName.Replace(c, "_"c)
        Next
        Return Path.Combine(LabelImageFolder, safeName & ".png")
    End Function

    ' Loads via a byte copy so the file on the share is never held open/locked,
    ' otherwise a later Add / Update could not overwrite it.
    Private Function LoadReferenceLabelImage(ByVal projectName As String) As Image
        Dim imgPath As String = GetLabelImagePath(projectName)
        Try
            If Not File.Exists(imgPath) Then Return Nothing
            Using ms As New MemoryStream(File.ReadAllBytes(imgPath))
                Using img As Image = Image.FromStream(ms)
                    Return New Bitmap(img)
                End Using
            End Using
        Catch ex As Exception
            Logger.WriteEntry("FrmNiceLabelPrintSetup.LoadReferenceLabelImage failed for " & imgPath & ": " & ex.Message)
            MessageBox.Show("Could not load the reference label image:" & vbCrLf & imgPath & vbCrLf & vbCrLf & ex.Message,
                            "Label Image", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End Try
    End Function

    Private Sub btnUploadImage_Click(sender As Object, e As EventArgs) Handles btnUploadImage.Click
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select reference label image"
            ofd.Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            If ofd.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            ' Reject non-images now rather than after the project has been saved.
            Try
                Using fs As New FileStream(ofd.FileName, FileMode.Open, FileAccess.Read)
                    Using img As Image = Image.FromStream(fs)
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("The selected file is not a valid image." & vbCrLf & ex.Message,
                                "Invalid Image", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End Try
            pendingImagePath = ofd.FileName
            lblImageFile.Text = Path.GetFileName(ofd.FileName) & "  (saved on Add / Update)"
        End Using
    End Sub

    ' Always stored as PNG so the click-time lookup only has one name to check.
    Private Sub SaveLabelImageToShare(ByVal projectName As String, ByVal sourcePath As String)
        Dim targetPath As String = GetLabelImagePath(projectName)
        If Not Directory.Exists(LabelImageFolder) Then Directory.CreateDirectory(LabelImageFolder)
        Using ms As New MemoryStream(File.ReadAllBytes(sourcePath))
            Using img As Image = Image.FromStream(ms)
                Using bmp As New Bitmap(img)
                    bmp.Save(targetPath, Imaging.ImageFormat.Png)
                End Using
            End Using
        End Using
    End Sub

    ' Shown on Apply: the operator verifies the label against the reference image
    ' before the view is switched. Returns True only if they confirm it matches.
    Private Function ConfirmReferenceLabel(ByVal projectName As String, ByVal wo As String, ByVal refImage As Image) As Boolean
        Using dlg As New Form()
            dlg.Text = "Verify Label - " & projectName
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False
            dlg.ShowInTaskbar = False
            dlg.ClientSize = New Size(520, 360)

            Dim lblInfo As New Label()
            lblInfo.Text = "Project: " & projectName & "   Work Order: " & wo & vbCrLf &
                           "Verify the label matches this reference before printing."
            lblInfo.Dock = DockStyle.Top
            lblInfo.Height = 40
            lblInfo.TextAlign = ContentAlignment.MiddleCenter
            lblInfo.Font = New Font(lblInfo.Font, FontStyle.Bold)

            Dim pic As New PictureBox()
            pic.Image = refImage
            pic.SizeMode = PictureBoxSizeMode.Zoom
            pic.Dock = DockStyle.Fill
            pic.BackColor = Color.White

            Dim pnlButtons As New FlowLayoutPanel()
            pnlButtons.Dock = DockStyle.Bottom
            pnlButtons.Height = 42
            pnlButtons.FlowDirection = FlowDirection.RightToLeft
            pnlButtons.Padding = New Padding(4)

            Dim btnCancel As New Button()
            btnCancel.Text = "Cancel"
            btnCancel.DialogResult = DialogResult.Cancel
            btnCancel.Size = New Size(100, 30)

            Dim btnOk As New Button()
            btnOk.Text = "Label Matches - Apply"
            btnOk.DialogResult = DialogResult.OK
            btnOk.Size = New Size(160, 30)

            pnlButtons.Controls.Add(btnCancel)
            pnlButtons.Controls.Add(btnOk)

            dlg.Controls.Add(pic)
            dlg.Controls.Add(lblInfo)
            dlg.Controls.Add(pnlButtons)
            ' No AcceptButton: a stray Enter from a scanner must not confirm the label.
            dlg.CancelButton = btnCancel
            Return dlg.ShowDialog(Me) = DialogResult.OK
        End Using
    End Function

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        If lblProjectVal.Text = "" Then
            MessageBox.Show("Select a project first.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If txtWorkOrder.Text.Trim() = "" Then
            MessageBox.Show("Enter a work order number.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim project As String = lblProjectVal.Text
        Dim wo As String = txtWorkOrder.Text.Trim()

        ' If a reference image exists, verifying it is the confirmation step;
        ' otherwise fall back to the plain confirm.
        Dim refImage As Image = LoadReferenceLabelImage(project)
        If refImage IsNot Nothing Then
            Try
                If Not ConfirmReferenceLabel(project, wo, refImage) Then Exit Sub
            Finally
                refImage.Dispose()
            End Try
        Else
            If MsgBox("Apply project '" & project & "' with work order '" & wo & "'?" & vbCrLf & vbCrLf &
                      "NiceLabel will print serials for this work order on the next print.",
                      MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        End If

        Try
            Cursor = Cursors.WaitCursor
            mySig.ApplyNiceLabelProject(project, wo, currentUserName)
            ' Reload first — LoadProjects clears lblStatus, which used to wipe this message.
            LoadProjects()
            lblStatus.ForeColor = Color.DarkGreen
            lblStatus.Text = "Done! NiceLabel_ActivePrint view updated." & vbCrLf &
                             "Project: " & project & "   Work Order: " & wo
        Catch ex As Exception
            lblStatus.ForeColor = Color.Red
            lblStatus.Text = "Error: " & ex.Message
            Logger.WriteEntry("FrmNiceLabelPrintSetup.btnApply_Click failed: " & ex.Message)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnAddProject_Click(sender As Object, e As EventArgs) Handles btnAddProject.Click
        Dim projectName As String = txtAdminProject.Text.Trim()
        Dim queryTemplate As String = txtAdminQuery.Text.Trim()
        If projectName = "" Then
            MessageBox.Show("Enter a project name.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If queryTemplate = "" Then
            MessageBox.Show("Enter a query template.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Not queryTemplate.Contains("{WO}") Then
            MessageBox.Show("Query template must contain {WO} as the work order placeholder.", "Invalid Template", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If MsgBox("Add/update project '" & projectName & "'?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        Try
            Cursor = Cursors.WaitCursor
            mySig.AddNiceLabelProject(projectName, queryTemplate)

            ' Project row is committed; an image failure is reported separately so it
            ' isn't mistaken for the project save having failed.
            Dim imageMsg As String = ""
            If pendingImagePath <> "" Then
                Try
                    SaveLabelImageToShare(projectName, pendingImagePath)
                    imageMsg = " Label image saved."
                Catch imgEx As Exception
                    Logger.WriteEntry("FrmNiceLabelPrintSetup.SaveLabelImageToShare failed: " & imgEx.Message)
                    MessageBox.Show("Project saved, but the label image could not be saved to:" & vbCrLf &
                                    LabelImageFolder & vbCrLf & vbCrLf & imgEx.Message,
                                    "Label Image", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    imageMsg = " Label image NOT saved."
                End Try
            End If

            txtAdminProject.Text = ""
            txtAdminQuery.Text = ""
            pendingImagePath = ""
            lblImageFile.Text = "(no label image selected)"
            LoadProjects()
            lblStatus.ForeColor = If(imageMsg.Contains("NOT"), Color.DarkOrange, Color.DarkGreen)
            lblStatus.Text = "Project '" & projectName & "' saved." & imageMsg
        Catch ex As Exception
            lblStatus.ForeColor = Color.Red
            lblStatus.Text = "Error: " & ex.Message
            Logger.WriteEntry("FrmNiceLabelPrintSetup.btnAddProject_Click failed: " & ex.Message)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnDeleteProject_Click(sender As Object, e As EventArgs) Handles btnDeleteProject.Click
        If dgvProjects.CurrentRow Is Nothing OrElse dgvProjects.CurrentRow.IsNewRow Then
            MessageBox.Show("Select a project to delete.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim projectName As String = dgvProjects.CurrentRow.Cells("ProjectName").Value.ToString()
        If MsgBox("Delete project '" & projectName & "'? This cannot be undone.", MsgBoxStyle.YesNo + MsgBoxStyle.Critical) = MsgBoxResult.No Then Exit Sub
        Try
            Cursor = Cursors.WaitCursor
            mySig.DeleteNiceLabelProject(projectName)
            lblProjectVal.Text = ""
            lblCurrentWoVal.Text = ""
            txtWorkOrder.Text = ""
            btnApply.Enabled = False
            LoadProjects()
            lblStatus.ForeColor = Color.DarkGreen
            lblStatus.Text = "Project '" & projectName & "' deleted."
        Catch ex As Exception
            lblStatus.ForeColor = Color.Red
            lblStatus.Text = "Error: " & ex.Message
            Logger.WriteEntry("FrmNiceLabelPrintSetup.btnDeleteProject_Click failed: " & ex.Message)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

End Class