<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormStageOutBulk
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
        Me.ButtonStageOut = New System.Windows.Forms.Button()
        Me.TextBoxFilePath = New System.Windows.Forms.TextBox()
        Me.ButtonBrowse = New System.Windows.Forms.Button()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.ComboBoxStageName = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ButtonStageOut
        '
        Me.ButtonStageOut.Location = New System.Drawing.Point(358, 64)
        Me.ButtonStageOut.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonStageOut.Name = "ButtonStageOut"
        Me.ButtonStageOut.Size = New System.Drawing.Size(76, 23)
        Me.ButtonStageOut.TabIndex = 5
        Me.ButtonStageOut.Text = "Stage Out"
        Me.ButtonStageOut.UseVisualStyleBackColor = True
        '
        'TextBoxFilePath
        '
        Me.TextBoxFilePath.Location = New System.Drawing.Point(12, 25)
        Me.TextBoxFilePath.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxFilePath.Multiline = True
        Me.TextBoxFilePath.Name = "TextBoxFilePath"
        Me.TextBoxFilePath.ReadOnly = True
        Me.TextBoxFilePath.Size = New System.Drawing.Size(376, 26)
        Me.TextBoxFilePath.TabIndex = 4
        '
        'ButtonBrowse
        '
        Me.ButtonBrowse.Location = New System.Drawing.Point(396, 25)
        Me.ButtonBrowse.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonBrowse.Name = "ButtonBrowse"
        Me.ButtonBrowse.Size = New System.Drawing.Size(72, 26)
        Me.ButtonBrowse.TabIndex = 3
        Me.ButtonBrowse.Text = "Browse"
        Me.ButtonBrowse.UseVisualStyleBackColor = True
        '
        'ListBox1
        '
        Me.ListBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.Location = New System.Drawing.Point(12, 104)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(599, 342)
        Me.ListBox1.TabIndex = 6
        '
        'ComboBoxStageName
        '
        Me.ComboBoxStageName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxStageName.FormattingEnabled = True
        Me.ComboBoxStageName.ItemHeight = 13
        Me.ComboBoxStageName.Location = New System.Drawing.Point(135, 66)
        Me.ComboBoxStageName.Name = "ComboBoxStageName"
        Me.ComboBoxStageName.Size = New System.Drawing.Size(200, 21)
        Me.ComboBoxStageName.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 67)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(120, 17)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Operation Name :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(529, 74)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(0, 13)
        Me.Label2.TabIndex = 9
        '
        'FormStageOutBulk
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(632, 458)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ComboBoxStageName)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.ButtonStageOut)
        Me.Controls.Add(Me.TextBoxFilePath)
        Me.Controls.Add(Me.ButtonBrowse)
        Me.Name = "FormStageOutBulk"
        Me.Text = "FormStageOutBulk"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonStageOut As Button
    Friend WithEvents TextBoxFilePath As TextBox
    Friend WithEvents ButtonBrowse As Button
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents ComboBoxStageName As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
End Class
