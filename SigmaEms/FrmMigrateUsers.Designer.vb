<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMigrateUsers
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
        Me.btnGetOrphanedUsers = New System.Windows.Forms.Button()
        Me.dgvUsers = New System.Windows.Forms.DataGridView()
        Me.UserName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnCreateLogins = New System.Windows.Forms.Button()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnGetOrphanedUsers
        '
        Me.btnGetOrphanedUsers.Location = New System.Drawing.Point(12, 22)
        Me.btnGetOrphanedUsers.Name = "btnGetOrphanedUsers"
        Me.btnGetOrphanedUsers.Size = New System.Drawing.Size(138, 23)
        Me.btnGetOrphanedUsers.TabIndex = 0
        Me.btnGetOrphanedUsers.Text = "Get Orphaned Users"
        Me.btnGetOrphanedUsers.UseVisualStyleBackColor = True
        '
        'dgvUsers
        '
        Me.dgvUsers.AllowUserToAddRows = False
        Me.dgvUsers.AllowUserToDeleteRows = False
        Me.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUsers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UserName, Me.SID})
        Me.dgvUsers.Location = New System.Drawing.Point(12, 51)
        Me.dgvUsers.Name = "dgvUsers"
        Me.dgvUsers.ReadOnly = True
        Me.dgvUsers.Size = New System.Drawing.Size(463, 394)
        Me.dgvUsers.TabIndex = 1
        '
        'UserName
        '
        Me.UserName.HeaderText = "User Name"
        Me.UserName.Name = "UserName"
        Me.UserName.ReadOnly = True
        Me.UserName.Width = 150
        '
        'SID
        '
        Me.SID.HeaderText = "SID"
        Me.SID.Name = "SID"
        Me.SID.ReadOnly = True
        Me.SID.Width = 250
        '
        'btnCreateLogins
        '
        Me.btnCreateLogins.Location = New System.Drawing.Point(498, 51)
        Me.btnCreateLogins.Name = "btnCreateLogins"
        Me.btnCreateLogins.Size = New System.Drawing.Size(104, 23)
        Me.btnCreateLogins.TabIndex = 2
        Me.btnCreateLogins.Text = "Create Logins"
        Me.btnCreateLogins.UseVisualStyleBackColor = True
        '
        'FrmMigrateUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 457)
        Me.Controls.Add(Me.btnCreateLogins)
        Me.Controls.Add(Me.dgvUsers)
        Me.Controls.Add(Me.btnGetOrphanedUsers)
        Me.Name = "FrmMigrateUsers"
        Me.Text = "Migrate Users to another SQL Server Instance"
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnGetOrphanedUsers As System.Windows.Forms.Button
    Friend WithEvents dgvUsers As System.Windows.Forms.DataGridView
    Friend WithEvents UserName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnCreateLogins As System.Windows.Forms.Button
End Class
