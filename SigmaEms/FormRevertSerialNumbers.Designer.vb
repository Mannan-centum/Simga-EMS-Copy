<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRevertSerialNumbers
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
        Me.TextBoxFilePath = New System.Windows.Forms.TextBox()
        Me.ButtonRevert = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ButtonBrowse
        '
        Me.ButtonBrowse.Location = New System.Drawing.Point(194, 61)
        Me.ButtonBrowse.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonBrowse.Name = "ButtonBrowse"
        Me.ButtonBrowse.Size = New System.Drawing.Size(100, 30)
        Me.ButtonBrowse.TabIndex = 0
        Me.ButtonBrowse.Text = "Browse"
        Me.ButtonBrowse.UseVisualStyleBackColor = True
        '
        'TextBoxFilePath
        '
        Me.TextBoxFilePath.Location = New System.Drawing.Point(13, 30)
        Me.TextBoxFilePath.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TextBoxFilePath.Name = "TextBoxFilePath"
        Me.TextBoxFilePath.ReadOnly = True
        Me.TextBoxFilePath.Size = New System.Drawing.Size(571, 23)
        Me.TextBoxFilePath.TabIndex = 1
        '
        'ButtonRevert
        '
        Me.ButtonRevert.Location = New System.Drawing.Point(302, 61)
        Me.ButtonRevert.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonRevert.Name = "ButtonRevert"
        Me.ButtonRevert.Size = New System.Drawing.Size(100, 30)
        Me.ButtonRevert.TabIndex = 2
        Me.ButtonRevert.Text = "Revert"
        Me.ButtonRevert.UseVisualStyleBackColor = True
        '
        'FormRevertSerialNumbers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(597, 121)
        Me.Controls.Add(Me.ButtonRevert)
        Me.Controls.Add(Me.TextBoxFilePath)
        Me.Controls.Add(Me.ButtonBrowse)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "FormRevertSerialNumbers"
        Me.Text = "FormRevertSerialNumbers"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonBrowse As Button
    Friend WithEvents TextBoxFilePath As TextBox
    Friend WithEvents ButtonRevert As Button
End Class
