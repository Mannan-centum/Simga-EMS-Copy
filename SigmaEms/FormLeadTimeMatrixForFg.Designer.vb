<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLeadTimeMatrixForFg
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
        Me.ButtonBrowse = New System.Windows.Forms.Button()
        Me.ButtonProcessData = New System.Windows.Forms.Button()
        Me.TextBoxFilePath = New System.Windows.Forms.TextBox()
        Me.CheckBoxIncludeMfrParts = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'ButtonBrowse
        '
        Me.ButtonBrowse.Location = New System.Drawing.Point(612, 12)
        Me.ButtonBrowse.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonBrowse.Name = "ButtonBrowse"
        Me.ButtonBrowse.Size = New System.Drawing.Size(100, 30)
        Me.ButtonBrowse.TabIndex = 0
        Me.ButtonBrowse.Text = "Browse"
        Me.ButtonBrowse.UseVisualStyleBackColor = True
        '
        'ButtonProcessData
        '
        Me.ButtonProcessData.Location = New System.Drawing.Point(289, 79)
        Me.ButtonProcessData.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonProcessData.Name = "ButtonProcessData"
        Me.ButtonProcessData.Size = New System.Drawing.Size(148, 30)
        Me.ButtonProcessData.TabIndex = 1
        Me.ButtonProcessData.Text = "Process Data"
        Me.ButtonProcessData.UseVisualStyleBackColor = True
        '
        'TextBoxFilePath
        '
        Me.TextBoxFilePath.Location = New System.Drawing.Point(16, 16)
        Me.TextBoxFilePath.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxFilePath.Name = "TextBoxFilePath"
        Me.TextBoxFilePath.Size = New System.Drawing.Size(588, 23)
        Me.TextBoxFilePath.TabIndex = 2
        '
        'CheckBoxIncludeMfrParts
        '
        Me.CheckBoxIncludeMfrParts.AutoSize = True
        Me.CheckBoxIncludeMfrParts.Location = New System.Drawing.Point(12, 104)
        Me.CheckBoxIncludeMfrParts.Name = "CheckBoxIncludeMfrParts"
        Me.CheckBoxIncludeMfrParts.Size = New System.Drawing.Size(200, 21)
        Me.CheckBoxIncludeMfrParts.TabIndex = 3
        Me.CheckBoxIncludeMfrParts.Text = "Include Manufactured Parts"
        Me.CheckBoxIncludeMfrParts.UseVisualStyleBackColor = True
        '
        'FormLeadTimeMatrixForFg
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(726, 137)
        Me.Controls.Add(Me.CheckBoxIncludeMfrParts)
        Me.Controls.Add(Me.TextBoxFilePath)
        Me.Controls.Add(Me.ButtonProcessData)
        Me.Controls.Add(Me.ButtonBrowse)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(742, 176)
        Me.MinimumSize = New System.Drawing.Size(742, 176)
        Me.Name = "FormLeadTimeMatrixForFg"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lead Time Matrix"
        Me.TopMost = True
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonBrowse As Button
    Friend WithEvents ButtonProcessData As Button
    Friend WithEvents TextBoxFilePath As TextBox
    Friend WithEvents CheckBoxIncludeMfrParts As CheckBox
End Class
