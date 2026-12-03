<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCocSignatureUpload
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvSignatures = New System.Windows.Forms.DataGridView()
        Me.lblSignatureId = New System.Windows.Forms.Label()
        Me.txtSignatureId = New System.Windows.Forms.TextBox()
        Me.lblEmployeeId = New System.Windows.Forms.Label()
        Me.txtEmployeeId = New System.Windows.Forms.TextBox()
        Me.lblPersonName = New System.Windows.Forms.Label()
        Me.txtPersonName = New System.Windows.Forms.TextBox()
        Me.lblDesignation = New System.Windows.Forms.Label()
        Me.txtDesignation = New System.Windows.Forms.TextBox()
        Me.lblImagePath = New System.Windows.Forms.Label()
        Me.txtImagePath = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.chkActive = New System.Windows.Forms.CheckBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        CType(Me.dgvSignatures, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvSignatures
        '
        Me.dgvSignatures.AllowUserToAddRows = False
        Me.dgvSignatures.AllowUserToDeleteRows = False
        Me.dgvSignatures.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSignatures.Location = New System.Drawing.Point(12, 12)
        Me.dgvSignatures.Name = "dgvSignatures"
        Me.dgvSignatures.ReadOnly = True
        Me.dgvSignatures.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSignatures.Size = New System.Drawing.Size(560, 180)
        Me.dgvSignatures.TabIndex = 0
        '
        'lblSignatureId
        '
        Me.lblSignatureId.AutoSize = True
        Me.lblSignatureId.Location = New System.Drawing.Point(12, 210)
        Me.lblSignatureId.Name = "lblSignatureId"
        Me.lblSignatureId.Size = New System.Drawing.Size(67, 13)
        Me.lblSignatureId.TabIndex = 1
        Me.lblSignatureId.Text = "Signature ID:"
        '
        'txtSignatureId
        '
        Me.txtSignatureId.Location = New System.Drawing.Point(110, 207)
        Me.txtSignatureId.Name = "txtSignatureId"
        Me.txtSignatureId.Size = New System.Drawing.Size(80, 20)
        Me.txtSignatureId.TabIndex = 2
        '
        'lblEmployeeId
        '
        Me.lblEmployeeId.AutoSize = True
        Me.lblEmployeeId.Location = New System.Drawing.Point(210, 210)
        Me.lblEmployeeId.Name = "lblEmployeeId"
        Me.lblEmployeeId.Size = New System.Drawing.Size(67, 13)
        Me.lblEmployeeId.TabIndex = 13
        Me.lblEmployeeId.Text = "Employee ID:"
        '
        'txtEmployeeId
        '
        Me.txtEmployeeId.Location = New System.Drawing.Point(290, 207)
        Me.txtEmployeeId.Name = "txtEmployeeId"
        Me.txtEmployeeId.Size = New System.Drawing.Size(120, 20)
        Me.txtEmployeeId.TabIndex = 14
        '
        'lblPersonName
        '
        Me.lblPersonName.AutoSize = True
        Me.lblPersonName.Location = New System.Drawing.Point(12, 240)
        Me.lblPersonName.Name = "lblPersonName"
        Me.lblPersonName.Size = New System.Drawing.Size(74, 13)
        Me.lblPersonName.TabIndex = 3
        Me.lblPersonName.Text = "Person Name:"
        '
        'txtPersonName
        '
        Me.txtPersonName.Location = New System.Drawing.Point(110, 237)
        Me.txtPersonName.Name = "txtPersonName"
        Me.txtPersonName.Size = New System.Drawing.Size(300, 20)
        Me.txtPersonName.TabIndex = 4
        '
        'lblDesignation
        '
        Me.lblDesignation.AutoSize = True
        Me.lblDesignation.Location = New System.Drawing.Point(12, 270)
        Me.lblDesignation.Name = "lblDesignation"
        Me.lblDesignation.Size = New System.Drawing.Size(67, 13)
        Me.lblDesignation.TabIndex = 5
        Me.lblDesignation.Text = "Designation:"
        '
        'txtDesignation
        '
        Me.txtDesignation.Location = New System.Drawing.Point(110, 267)
        Me.txtDesignation.Name = "txtDesignation"
        Me.txtDesignation.Size = New System.Drawing.Size(300, 20)
        Me.txtDesignation.TabIndex = 6
        '
        'lblImagePath
        '
        Me.lblImagePath.AutoSize = True
        Me.lblImagePath.Location = New System.Drawing.Point(12, 300)
        Me.lblImagePath.Name = "lblImagePath"
        Me.lblImagePath.Size = New System.Drawing.Size(63, 13)
        Me.lblImagePath.TabIndex = 7
        Me.lblImagePath.Text = "Image File:"
        '
        'txtImagePath
        '
        Me.txtImagePath.Location = New System.Drawing.Point(110, 297)
        Me.txtImagePath.Name = "txtImagePath"
        Me.txtImagePath.ReadOnly = True
        Me.txtImagePath.Size = New System.Drawing.Size(380, 20)
        Me.txtImagePath.TabIndex = 8
        '
        'btnBrowse
        '
        Me.btnBrowse.Location = New System.Drawing.Point(496, 295)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(76, 23)
        Me.btnBrowse.TabIndex = 9
        Me.btnBrowse.Text = "Browse..."
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'chkActive
        '
        Me.chkActive.AutoSize = True
        Me.chkActive.Location = New System.Drawing.Point(110, 327)
        Me.chkActive.Name = "chkActive"
        Me.chkActive.Size = New System.Drawing.Size(56, 17)
        Me.chkActive.TabIndex = 10
        Me.chkActive.Text = "Active"
        Me.chkActive.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(380, 380)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(95, 27)
        Me.btnSave.TabIndex = 11
        Me.btnSave.Text = "Save Signature"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(481, 380)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(91, 27)
        Me.btnClose.TabIndex = 12
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'FrmCocSignatureUpload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 425)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.chkActive)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.txtImagePath)
        Me.Controls.Add(Me.lblImagePath)
        Me.Controls.Add(Me.txtDesignation)
        Me.Controls.Add(Me.lblDesignation)
        Me.Controls.Add(Me.txtPersonName)
        Me.Controls.Add(Me.lblPersonName)
        Me.Controls.Add(Me.txtEmployeeId)
        Me.Controls.Add(Me.lblEmployeeId)
        Me.Controls.Add(Me.txtSignatureId)
        Me.Controls.Add(Me.lblSignatureId)
        Me.Controls.Add(Me.dgvSignatures)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCocSignatureUpload"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "COC Signature Manager"
        CType(Me.dgvSignatures, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents dgvSignatures As System.Windows.Forms.DataGridView
    Friend WithEvents lblSignatureId As System.Windows.Forms.Label
    Friend WithEvents txtSignatureId As System.Windows.Forms.TextBox
    Friend WithEvents lblEmployeeId As System.Windows.Forms.Label
    Friend WithEvents txtEmployeeId As System.Windows.Forms.TextBox
    Friend WithEvents lblPersonName As System.Windows.Forms.Label
    Friend WithEvents txtPersonName As System.Windows.Forms.TextBox
    Friend WithEvents lblDesignation As System.Windows.Forms.Label
    Friend WithEvents txtDesignation As System.Windows.Forms.TextBox
    Friend WithEvents lblImagePath As System.Windows.Forms.Label
    Friend WithEvents txtImagePath As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents chkActive As System.Windows.Forms.CheckBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button

End Class
