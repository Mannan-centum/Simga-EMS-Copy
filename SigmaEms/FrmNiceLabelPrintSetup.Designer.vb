<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNiceLabelPrintSetup
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvProjects = New System.Windows.Forms.DataGridView()
        Me.lblProject = New System.Windows.Forms.Label()
        Me.lblProjectVal = New System.Windows.Forms.Label()
        Me.lblWo = New System.Windows.Forms.Label()
        Me.lblSetWo = New System.Windows.Forms.Label()
        Me.txtWorkOrder = New System.Windows.Forms.TextBox()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblCurrentWo = New System.Windows.Forms.Label()
        Me.lblCurrentWoVal = New System.Windows.Forms.Label()
        Me.pnlAdmin = New System.Windows.Forms.Panel()
        Me.lblAdminHeader = New System.Windows.Forms.Label()
        Me.lblAdminProject = New System.Windows.Forms.Label()
        Me.txtAdminProject = New System.Windows.Forms.TextBox()
        Me.lblAdminQuery = New System.Windows.Forms.Label()
        Me.txtAdminQuery = New System.Windows.Forms.TextBox()
        Me.btnAddProject = New System.Windows.Forms.Button()
        Me.btnDeleteProject = New System.Windows.Forms.Button()
        Me.btnUploadImage = New System.Windows.Forms.Button()
        Me.lblImageFile = New System.Windows.Forms.Label()
        CType(Me.dgvProjects, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvProjects
        '
        Me.dgvProjects.AllowUserToAddRows = False
        Me.dgvProjects.AllowUserToDeleteRows = False
        Me.dgvProjects.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProjects.Location = New System.Drawing.Point(12, 35)
        Me.dgvProjects.MultiSelect = False
        Me.dgvProjects.Name = "dgvProjects"
        Me.dgvProjects.ReadOnly = True
        Me.dgvProjects.RowHeadersVisible = False
        Me.dgvProjects.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvProjects.Size = New System.Drawing.Size(760, 180)
        Me.dgvProjects.TabIndex = 0
        '
        'lblProject
        '
        Me.lblProject.Location = New System.Drawing.Point(12, 12)
        Me.lblProject.Name = "lblProject"
        Me.lblProject.Size = New System.Drawing.Size(200, 18)
        Me.lblProject.TabIndex = 1
        Me.lblProject.Text = "Select Project:"
        '
        'lblProjectVal
        '
        Me.lblProjectVal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblProjectVal.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblProjectVal.Location = New System.Drawing.Point(148, 222)
        Me.lblProjectVal.Name = "lblProjectVal"
        Me.lblProjectVal.Size = New System.Drawing.Size(400, 18)
        Me.lblProjectVal.TabIndex = 5
        '
        'lblWo
        '
        Me.lblWo.Location = New System.Drawing.Point(12, 248)
        Me.lblWo.Name = "lblWo"
        Me.lblWo.Size = New System.Drawing.Size(130, 18)
        Me.lblWo.TabIndex = 4
        Me.lblWo.Text = "Current Work Order:"
        '
        'lblSetWo
        '
        Me.lblSetWo.Location = New System.Drawing.Point(12, 278)
        Me.lblSetWo.Name = "lblSetWo"
        Me.lblSetWo.Size = New System.Drawing.Size(130, 18)
        Me.lblSetWo.TabIndex = 7
        Me.lblSetWo.Text = "Enter Work Order:"
        '
        'txtWorkOrder
        '
        Me.txtWorkOrder.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtWorkOrder.Location = New System.Drawing.Point(148, 275)
        Me.txtWorkOrder.Name = "txtWorkOrder"
        Me.txtWorkOrder.Size = New System.Drawing.Size(250, 20)
        Me.txtWorkOrder.TabIndex = 1
        '
        'btnApply
        '
        Me.btnApply.Enabled = False
        Me.btnApply.Location = New System.Drawing.Point(420, 272)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(90, 28)
        Me.btnApply.TabIndex = 2
        Me.btnApply.Text = "Apply"
        '
        'lblStatus
        '
        Me.lblStatus.Location = New System.Drawing.Point(12, 315)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(760, 60)
        Me.lblStatus.TabIndex = 6
        '
        'lblCurrentWo
        '
        Me.lblCurrentWo.Location = New System.Drawing.Point(12, 222)
        Me.lblCurrentWo.Name = "lblCurrentWo"
        Me.lblCurrentWo.Size = New System.Drawing.Size(130, 18)
        Me.lblCurrentWo.TabIndex = 2
        Me.lblCurrentWo.Text = "Selected Project:"
        '
        'lblCurrentWoVal
        '
        Me.lblCurrentWoVal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblCurrentWoVal.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblCurrentWoVal.Location = New System.Drawing.Point(148, 248)
        Me.lblCurrentWoVal.Name = "lblCurrentWoVal"
        Me.lblCurrentWoVal.Size = New System.Drawing.Size(300, 18)
        Me.lblCurrentWoVal.TabIndex = 3
        '
        'FrmNiceLabelPrintSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 380)
        Me.Controls.Add(Me.dgvProjects)
        Me.Controls.Add(Me.lblProject)
        Me.Controls.Add(Me.lblCurrentWo)
        Me.Controls.Add(Me.lblCurrentWoVal)
        Me.Controls.Add(Me.lblWo)
        Me.Controls.Add(Me.lblProjectVal)
        Me.Controls.Add(Me.lblSetWo)
        Me.Controls.Add(Me.txtWorkOrder)
        Me.Controls.Add(Me.btnApply)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.pnlAdmin)
        '
        'pnlAdmin
        '
        Me.pnlAdmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdmin.Location = New System.Drawing.Point(12, 390)
        Me.pnlAdmin.Name = "pnlAdmin"
        Me.pnlAdmin.Size = New System.Drawing.Size(760, 195)
        Me.pnlAdmin.TabIndex = 10
        Me.pnlAdmin.Visible = False
        Me.pnlAdmin.Controls.Add(Me.lblAdminHeader)
        Me.pnlAdmin.Controls.Add(Me.lblAdminProject)
        Me.pnlAdmin.Controls.Add(Me.txtAdminProject)
        Me.pnlAdmin.Controls.Add(Me.lblAdminQuery)
        Me.pnlAdmin.Controls.Add(Me.txtAdminQuery)
        Me.pnlAdmin.Controls.Add(Me.btnAddProject)
        Me.pnlAdmin.Controls.Add(Me.btnDeleteProject)
        Me.pnlAdmin.Controls.Add(Me.btnUploadImage)
        Me.pnlAdmin.Controls.Add(Me.lblImageFile)
        '
        'lblAdminHeader
        '
        Me.lblAdminHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblAdminHeader.Location = New System.Drawing.Point(5, 8)
        Me.lblAdminHeader.Name = "lblAdminHeader"
        Me.lblAdminHeader.Size = New System.Drawing.Size(748, 18)
        Me.lblAdminHeader.TabIndex = 0
        Me.lblAdminHeader.Text = "Admin — Manage Projects"
        '
        'lblAdminProject
        '
        Me.lblAdminProject.Location = New System.Drawing.Point(5, 35)
        Me.lblAdminProject.Name = "lblAdminProject"
        Me.lblAdminProject.Size = New System.Drawing.Size(130, 18)
        Me.lblAdminProject.TabIndex = 1
        Me.lblAdminProject.Text = "Project Name:"
        '
        'txtAdminProject
        '
        Me.txtAdminProject.Location = New System.Drawing.Point(140, 32)
        Me.txtAdminProject.Name = "txtAdminProject"
        Me.txtAdminProject.Size = New System.Drawing.Size(200, 20)
        Me.txtAdminProject.TabIndex = 2
        '
        'lblAdminQuery
        '
        Me.lblAdminQuery.Location = New System.Drawing.Point(5, 65)
        Me.lblAdminQuery.Name = "lblAdminQuery"
        Me.lblAdminQuery.Size = New System.Drawing.Size(748, 18)
        Me.lblAdminQuery.TabIndex = 3
        Me.lblAdminQuery.Text = "Query Template (use {WO} as work order placeholder):"
        '
        'txtAdminQuery
        '
        Me.txtAdminQuery.Location = New System.Drawing.Point(5, 85)
        Me.txtAdminQuery.Multiline = True
        Me.txtAdminQuery.Name = "txtAdminQuery"
        Me.txtAdminQuery.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtAdminQuery.Size = New System.Drawing.Size(748, 65)
        Me.txtAdminQuery.TabIndex = 4
        '
        'btnAddProject
        '
        Me.btnAddProject.Location = New System.Drawing.Point(5, 160)
        Me.btnAddProject.Name = "btnAddProject"
        Me.btnAddProject.Size = New System.Drawing.Size(130, 28)
        Me.btnAddProject.TabIndex = 5
        Me.btnAddProject.Text = "Add / Update Project"
        '
        'btnDeleteProject
        '
        Me.btnDeleteProject.ForeColor = System.Drawing.Color.DarkRed
        Me.btnDeleteProject.Location = New System.Drawing.Point(630, 160)
        Me.btnDeleteProject.Name = "btnDeleteProject"
        Me.btnDeleteProject.Size = New System.Drawing.Size(123, 28)
        Me.btnDeleteProject.TabIndex = 6
        Me.btnDeleteProject.Text = "Delete Selected Project"
        '
        'btnUploadImage
        '
        Me.btnUploadImage.Location = New System.Drawing.Point(145, 160)
        Me.btnUploadImage.Name = "btnUploadImage"
        Me.btnUploadImage.Size = New System.Drawing.Size(110, 28)
        Me.btnUploadImage.TabIndex = 7
        Me.btnUploadImage.Text = "Upload Image..."
        '
        'lblImageFile
        '
        Me.lblImageFile.AutoEllipsis = True
        Me.lblImageFile.ForeColor = System.Drawing.Color.DimGray
        Me.lblImageFile.Location = New System.Drawing.Point(262, 166)
        Me.lblImageFile.Name = "lblImageFile"
        Me.lblImageFile.Size = New System.Drawing.Size(360, 18)
        Me.lblImageFile.TabIndex = 8
        Me.lblImageFile.Text = "(no label image selected)"
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "FrmNiceLabelPrintSetup"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "NiceLabel Print Setup"
        CType(Me.dgvProjects, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvProjects As System.Windows.Forms.DataGridView
    Friend WithEvents lblProject As System.Windows.Forms.Label
    Friend WithEvents lblProjectVal As System.Windows.Forms.Label
    Friend WithEvents lblCurrentWo As System.Windows.Forms.Label
    Friend WithEvents lblCurrentWoVal As System.Windows.Forms.Label
    Friend WithEvents lblWo As System.Windows.Forms.Label
    Friend WithEvents lblSetWo As System.Windows.Forms.Label
    Friend WithEvents txtWorkOrder As System.Windows.Forms.TextBox
    Friend WithEvents btnApply As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents pnlAdmin As System.Windows.Forms.Panel
    Friend WithEvents lblAdminHeader As System.Windows.Forms.Label
    Friend WithEvents lblAdminProject As System.Windows.Forms.Label
    Friend WithEvents txtAdminProject As System.Windows.Forms.TextBox
    Friend WithEvents lblAdminQuery As System.Windows.Forms.Label
    Friend WithEvents txtAdminQuery As System.Windows.Forms.TextBox
    Friend WithEvents btnAddProject As System.Windows.Forms.Button
    Friend WithEvents btnDeleteProject As System.Windows.Forms.Button
    Friend WithEvents btnUploadImage As System.Windows.Forms.Button
    Friend WithEvents lblImageFile As System.Windows.Forms.Label
End Class
