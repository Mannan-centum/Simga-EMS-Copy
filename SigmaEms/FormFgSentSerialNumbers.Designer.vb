<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormFgSentSerialNumbers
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.LabelLastScannedSerialNumber = New System.Windows.Forms.Label()
        Me.RadioButtonCustomerSerialNumber = New System.Windows.Forms.RadioButton()
        Me.RadioButtonCentumSerialNumber = New System.Windows.Forms.RadioButton()
        Me.TextBoxSerialNumber = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.RadioButtonBoxID = New System.Windows.Forms.RadioButton()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 25.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(119, 21)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(642, 38)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Duplicate Serial Number Verification Stage"
        '
        'ListBox1
        '
        Me.ListBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 16
        Me.ListBox1.Location = New System.Drawing.Point(12, 236)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(860, 404)
        Me.ListBox1.TabIndex = 14
        '
        'LabelLastScannedSerialNumber
        '
        Me.LabelLastScannedSerialNumber.AutoSize = True
        Me.LabelLastScannedSerialNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelLastScannedSerialNumber.Location = New System.Drawing.Point(14, 196)
        Me.LabelLastScannedSerialNumber.Name = "LabelLastScannedSerialNumber"
        Me.LabelLastScannedSerialNumber.Size = New System.Drawing.Size(260, 24)
        Me.LabelLastScannedSerialNumber.TabIndex = 13
        Me.LabelLastScannedSerialNumber.Text = "Last Scanned Serial Number :"
        '
        'RadioButtonCustomerSerialNumber
        '
        Me.RadioButtonCustomerSerialNumber.AutoSize = True
        Me.RadioButtonCustomerSerialNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadioButtonCustomerSerialNumber.Location = New System.Drawing.Point(252, 99)
        Me.RadioButtonCustomerSerialNumber.Name = "RadioButtonCustomerSerialNumber"
        Me.RadioButtonCustomerSerialNumber.Size = New System.Drawing.Size(235, 28)
        Me.RadioButtonCustomerSerialNumber.TabIndex = 12
        Me.RadioButtonCustomerSerialNumber.TabStop = True
        Me.RadioButtonCustomerSerialNumber.Text = "Customer Serial Number"
        Me.RadioButtonCustomerSerialNumber.UseVisualStyleBackColor = True
        '
        'RadioButtonCentumSerialNumber
        '
        Me.RadioButtonCentumSerialNumber.AutoSize = True
        Me.RadioButtonCentumSerialNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadioButtonCentumSerialNumber.Location = New System.Drawing.Point(14, 99)
        Me.RadioButtonCentumSerialNumber.Name = "RadioButtonCentumSerialNumber"
        Me.RadioButtonCentumSerialNumber.Size = New System.Drawing.Size(220, 28)
        Me.RadioButtonCentumSerialNumber.TabIndex = 11
        Me.RadioButtonCentumSerialNumber.TabStop = True
        Me.RadioButtonCentumSerialNumber.Text = "Centum Serial Number"
        Me.RadioButtonCentumSerialNumber.UseVisualStyleBackColor = True
        '
        'TextBoxSerialNumber
        '
        Me.TextBoxSerialNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxSerialNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxSerialNumber.Location = New System.Drawing.Point(78, 150)
        Me.TextBoxSerialNumber.Name = "TextBoxSerialNumber"
        Me.TextBoxSerialNumber.Size = New System.Drawing.Size(358, 26)
        Me.TextBoxSerialNumber.TabIndex = 10
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(14, 150)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 24)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Scan:"
        '
        'RadioButtonBoxID
        '
        Me.RadioButtonBoxID.AutoSize = True
        Me.RadioButtonBoxID.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadioButtonBoxID.Location = New System.Drawing.Point(493, 99)
        Me.RadioButtonBoxID.Name = "RadioButtonBoxID"
        Me.RadioButtonBoxID.Size = New System.Drawing.Size(83, 28)
        Me.RadioButtonBoxID.TabIndex = 16
        Me.RadioButtonBoxID.TabStop = True
        Me.RadioButtonBoxID.Text = "Box ID"
        Me.RadioButtonBoxID.UseVisualStyleBackColor = True
        '
        'FormFgSentSerialNumbers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 661)
        Me.Controls.Add(Me.RadioButtonBoxID)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.LabelLastScannedSerialNumber)
        Me.Controls.Add(Me.RadioButtonCustomerSerialNumber)
        Me.Controls.Add(Me.RadioButtonCentumSerialNumber)
        Me.Controls.Add(Me.TextBoxSerialNumber)
        Me.Controls.Add(Me.Label1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormFgSentSerialNumbers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Shopfloor Final Gate"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents LabelLastScannedSerialNumber As Label
    Friend WithEvents RadioButtonCustomerSerialNumber As RadioButton
    Friend WithEvents RadioButtonCentumSerialNumber As RadioButton
    Friend WithEvents TextBoxSerialNumber As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents RadioButtonBoxID As RadioButton
End Class
