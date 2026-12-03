<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMacId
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
        Me.DataGridViewFreshMacIds = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ButtonBrowse = New System.Windows.Forms.Button()
        Me.ButtonUpload = New System.Windows.Forms.Button()
        Me.TextBoxFilePath = New System.Windows.Forms.TextBox()
        CType(Me.DataGridViewFreshMacIds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridViewFreshMacIds
        '
        Me.DataGridViewFreshMacIds.AllowUserToAddRows = False
        Me.DataGridViewFreshMacIds.AllowUserToDeleteRows = False
        Me.DataGridViewFreshMacIds.AllowUserToResizeRows = False
        Me.DataGridViewFreshMacIds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewFreshMacIds.Location = New System.Drawing.Point(16, 90)
        Me.DataGridViewFreshMacIds.Name = "DataGridViewFreshMacIds"
        Me.DataGridViewFreshMacIds.ReadOnly = True
        Me.DataGridViewFreshMacIds.RowHeadersVisible = False
        Me.DataGridViewFreshMacIds.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridViewFreshMacIds.Size = New System.Drawing.Size(279, 461)
        Me.DataGridViewFreshMacIds.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(13, 70)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 17)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Mac IDs"
        '
        'ButtonBrowse
        '
        Me.ButtonBrowse.Location = New System.Drawing.Point(139, 41)
        Me.ButtonBrowse.Name = "ButtonBrowse"
        Me.ButtonBrowse.Size = New System.Drawing.Size(75, 23)
        Me.ButtonBrowse.TabIndex = 5
        Me.ButtonBrowse.Text = "Browse"
        Me.ButtonBrowse.UseVisualStyleBackColor = True
        '
        'ButtonUpload
        '
        Me.ButtonUpload.Location = New System.Drawing.Point(220, 41)
        Me.ButtonUpload.Name = "ButtonUpload"
        Me.ButtonUpload.Size = New System.Drawing.Size(75, 23)
        Me.ButtonUpload.TabIndex = 6
        Me.ButtonUpload.Text = "Upload"
        Me.ButtonUpload.UseVisualStyleBackColor = True
        '
        'TextBoxFilePath
        '
        Me.TextBoxFilePath.Location = New System.Drawing.Point(11, 15)
        Me.TextBoxFilePath.Name = "TextBoxFilePath"
        Me.TextBoxFilePath.ReadOnly = True
        Me.TextBoxFilePath.Size = New System.Drawing.Size(284, 20)
        Me.TextBoxFilePath.TabIndex = 7
        '
        'FormMacId
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(311, 563)
        Me.Controls.Add(Me.TextBoxFilePath)
        Me.Controls.Add(Me.ButtonUpload)
        Me.Controls.Add(Me.ButtonBrowse)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.DataGridViewFreshMacIds)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(327, 602)
        Me.MinimumSize = New System.Drawing.Size(327, 602)
        Me.Name = "FormMacId"
        Me.Text = "FormMacId"
        CType(Me.DataGridViewFreshMacIds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridViewFreshMacIds As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents ButtonBrowse As Button
    Friend WithEvents ButtonUpload As Button
    Friend WithEvents TextBoxFilePath As TextBox
End Class
