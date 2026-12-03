<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLabelPrintT08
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
        Me.btntestprint = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.BtnPrint = New System.Windows.Forms.Button()
        Me.TxtSerialnumber = New System.Windows.Forms.TextBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btntestprint
        '
        Me.btntestprint.Location = New System.Drawing.Point(602, 28)
        Me.btntestprint.Name = "btntestprint"
        Me.btntestprint.Size = New System.Drawing.Size(75, 23)
        Me.btntestprint.TabIndex = 9
        Me.btntestprint.Text = "Test Print"
        Me.btntestprint.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(723, 15)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(53, 45)
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.Location = New System.Drawing.Point(12, 66)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(764, 420)
        Me.ListBox1.TabIndex = 7
        '
        'BtnPrint
        '
        Me.BtnPrint.Location = New System.Drawing.Point(446, 28)
        Me.BtnPrint.Name = "BtnPrint"
        Me.BtnPrint.Size = New System.Drawing.Size(149, 23)
        Me.BtnPrint.TabIndex = 6
        Me.BtnPrint.Text = "Print Serial Number"
        Me.BtnPrint.UseVisualStyleBackColor = True
        '
        'TxtSerialnumber
        '
        Me.TxtSerialnumber.Location = New System.Drawing.Point(36, 31)
        Me.TxtSerialnumber.Name = "TxtSerialnumber"
        Me.TxtSerialnumber.Size = New System.Drawing.Size(404, 20)
        Me.TxtSerialnumber.TabIndex = 5
        '
        'FormLabelPrintT08
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(788, 527)
        Me.Controls.Add(Me.btntestprint)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.BtnPrint)
        Me.Controls.Add(Me.TxtSerialnumber)
        Me.Name = "FormLabelPrintT08"
        Me.Text = "Form Label Print T08"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btntestprint As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents BtnPrint As Button
    Friend WithEvents TxtSerialnumber As TextBox
End Class
