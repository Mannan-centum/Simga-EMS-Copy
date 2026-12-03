<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SerialNumberShortClose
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
        Me.BtnLoad = New System.Windows.Forms.Button()
        Me.BtnBrows = New System.Windows.Forms.Button()
        Me.txtbulkpath = New System.Windows.Forms.TextBox()
        Me.DownloadBtn = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnLoad
        '
        Me.BtnLoad.BackColor = System.Drawing.Color.DimGray
        Me.BtnLoad.Font = New System.Drawing.Font("Nirmala UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnLoad.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnLoad.Location = New System.Drawing.Point(151, 60)
        Me.BtnLoad.Name = "BtnLoad"
        Me.BtnLoad.Size = New System.Drawing.Size(78, 34)
        Me.BtnLoad.TabIndex = 82
        Me.BtnLoad.Text = "Load"
        Me.BtnLoad.UseVisualStyleBackColor = False
        '
        'BtnBrows
        '
        Me.BtnBrows.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.BtnBrows.Font = New System.Drawing.Font("Nirmala Text", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnBrows.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnBrows.Location = New System.Drawing.Point(61, 60)
        Me.BtnBrows.Name = "BtnBrows"
        Me.BtnBrows.Size = New System.Drawing.Size(84, 34)
        Me.BtnBrows.TabIndex = 80
        Me.BtnBrows.Text = "Browse"
        Me.BtnBrows.UseVisualStyleBackColor = False
        '
        'txtbulkpath
        '
        Me.txtbulkpath.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.txtbulkpath.Location = New System.Drawing.Point(61, 34)
        Me.txtbulkpath.Name = "txtbulkpath"
        Me.txtbulkpath.ReadOnly = True
        Me.txtbulkpath.Size = New System.Drawing.Size(647, 20)
        Me.txtbulkpath.TabIndex = 80
        '
        'DownloadBtn
        '
        Me.DownloadBtn.BackColor = System.Drawing.Color.PaleTurquoise
        Me.DownloadBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DownloadBtn.Location = New System.Drawing.Point(633, 109)
        Me.DownloadBtn.Name = "DownloadBtn"
        Me.DownloadBtn.Size = New System.Drawing.Size(75, 23)
        Me.DownloadBtn.TabIndex = 83
        Me.DownloadBtn.Text = "Dowload"
        Me.DownloadBtn.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Nirmala Text", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label1.Location = New System.Drawing.Point(393, 112)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(234, 17)
        Me.Label1.TabIndex = 84
        Me.Label1.Text = "Downlaod Excel File Format From Here"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Nirmala Text", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label2.Location = New System.Drawing.Point(60, 116)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(204, 17)
        Me.Label2.TabIndex = 86
        Me.Label2.Text = "Excel File Should Look Like this ->"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.SigmaEms.My.Resources.Resources.SL_Short_Close
        Me.PictureBox1.Location = New System.Drawing.Point(63, 136)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(645, 301)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 85
        Me.PictureBox1.TabStop = False
        '
        'SerialNumberShortClose
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightBlue
        Me.ClientSize = New System.Drawing.Size(794, 449)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DownloadBtn)
        Me.Controls.Add(Me.BtnLoad)
        Me.Controls.Add(Me.BtnBrows)
        Me.Controls.Add(Me.txtbulkpath)
        Me.Name = "SerialNumberShortClose"
        Me.Text = "Serial Number Short Close"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnLoad As Button
    Friend WithEvents BtnBrows As Button
    Friend WithEvents txtbulkpath As TextBox
    Friend WithEvents DownloadBtn As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
End Class
