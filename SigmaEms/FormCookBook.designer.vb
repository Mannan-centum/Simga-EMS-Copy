<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormCookBook
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormCookBook))
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.suggestionsdgv = New System.Windows.Forms.DataGridView()
        Me.lblDefectCode = New System.Windows.Forms.Label()
        Me.lblproductcode = New System.Windows.Forms.Label()
        Me.lbldesc = New System.Windows.Forms.Label()
        Me.Panelbarchart = New System.Windows.Forms.Panel()
        Me.Panelpyramidchart = New System.Windows.Forms.Panel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.btncontinue = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.debughistorydgv = New System.Windows.Forms.DataGridView()
        Me.GroupBox1.SuspendLayout()
        CType(Me.suggestionsdgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.debughistorydgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(86, 12)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(228, 20)
        Me.txtSerialNb.TabIndex = 56
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 13)
        Me.Label1.TabIndex = 57
        Me.Label1.Text = "Serial No."
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.suggestionsdgv)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 49)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(721, 291)
        Me.GroupBox1.TabIndex = 58
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Suggestions"
        '
        'suggestionsdgv
        '
        Me.suggestionsdgv.AllowUserToAddRows = False
        Me.suggestionsdgv.AllowUserToDeleteRows = False
        Me.suggestionsdgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.suggestionsdgv.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.suggestionsdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.suggestionsdgv.Location = New System.Drawing.Point(6, 19)
        Me.suggestionsdgv.Name = "suggestionsdgv"
        Me.suggestionsdgv.ReadOnly = True
        Me.suggestionsdgv.Size = New System.Drawing.Size(704, 266)
        Me.suggestionsdgv.TabIndex = 0
        '
        'lblDefectCode
        '
        Me.lblDefectCode.AutoSize = True
        Me.lblDefectCode.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDefectCode.Location = New System.Drawing.Point(332, 9)
        Me.lblDefectCode.Name = "lblDefectCode"
        Me.lblDefectCode.Size = New System.Drawing.Size(0, 22)
        Me.lblDefectCode.TabIndex = 59
        '
        'lblproductcode
        '
        Me.lblproductcode.AutoSize = True
        Me.lblproductcode.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblproductcode.Location = New System.Drawing.Point(740, 68)
        Me.lblproductcode.Name = "lblproductcode"
        Me.lblproductcode.Size = New System.Drawing.Size(123, 22)
        Me.lblproductcode.TabIndex = 60
        Me.lblproductcode.Text = "Product Code"
        '
        'lbldesc
        '
        Me.lbldesc.AutoSize = True
        Me.lbldesc.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldesc.Location = New System.Drawing.Point(740, 99)
        Me.lbldesc.Name = "lbldesc"
        Me.lbldesc.Size = New System.Drawing.Size(104, 22)
        Me.lbldesc.TabIndex = 61
        Me.lbldesc.Text = "Description"
        '
        'Panelbarchart
        '
        Me.Panelbarchart.Location = New System.Drawing.Point(6, 19)
        Me.Panelbarchart.Name = "Panelbarchart"
        Me.Panelbarchart.Size = New System.Drawing.Size(709, 298)
        Me.Panelbarchart.TabIndex = 62
        '
        'Panelpyramidchart
        '
        Me.Panelpyramidchart.Location = New System.Drawing.Point(6, 19)
        Me.Panelpyramidchart.Name = "Panelpyramidchart"
        Me.Panelpyramidchart.Size = New System.Drawing.Size(416, 325)
        Me.Panelpyramidchart.TabIndex = 63
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Panelpyramidchart)
        Me.GroupBox2.Location = New System.Drawing.Point(744, 124)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(428, 349)
        Me.GroupBox2.TabIndex = 64
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Top Repair Actions"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Panelbarchart)
        Me.GroupBox3.Location = New System.Drawing.Point(13, 346)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(721, 323)
        Me.GroupBox3.TabIndex = 65
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "CPN vs Occurrence"
        '
        'btncontinue
        '
        Me.btncontinue.Enabled = False
        Me.btncontinue.Location = New System.Drawing.Point(1097, 10)
        Me.btncontinue.Name = "btncontinue"
        Me.btncontinue.Size = New System.Drawing.Size(75, 23)
        Me.btncontinue.TabIndex = 66
        Me.btncontinue.Text = "Continue>>"
        Me.btncontinue.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.debughistorydgv)
        Me.GroupBox4.Location = New System.Drawing.Point(744, 479)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(428, 190)
        Me.GroupBox4.TabIndex = 67
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Actions Taken For This Board"
        '
        'debughistorydgv
        '
        Me.debughistorydgv.AllowUserToAddRows = False
        Me.debughistorydgv.AllowUserToDeleteRows = False
        Me.debughistorydgv.BackgroundColor = System.Drawing.SystemColors.InactiveCaption
        Me.debughistorydgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.debughistorydgv.Location = New System.Drawing.Point(6, 19)
        Me.debughistorydgv.Name = "debughistorydgv"
        Me.debughistorydgv.ReadOnly = True
        Me.debughistorydgv.Size = New System.Drawing.Size(416, 165)
        Me.debughistorydgv.TabIndex = 0
        '
        'FormCookBook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Azure
        Me.ClientSize = New System.Drawing.Size(1184, 675)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.btncontinue)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.lbldesc)
        Me.Controls.Add(Me.lblproductcode)
        Me.Controls.Add(Me.lblDefectCode)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormCookBook"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cook Book"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.suggestionsdgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.debughistorydgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtSerialNb As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents suggestionsdgv As DataGridView
    Friend WithEvents lblDefectCode As Label
    Friend WithEvents lblproductcode As Label
    Friend WithEvents lbldesc As Label
    Friend WithEvents Panelbarchart As Panel
    Friend WithEvents Panelpyramidchart As Panel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents btncontinue As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents debughistorydgv As DataGridView
End Class
