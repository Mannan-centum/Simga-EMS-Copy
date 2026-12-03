<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddNewStage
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
        Me.components = New System.ComponentModel.Container()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.Button1 = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.LblOperationName = New System.Windows.Forms.Label()
        Me.LblBookingStage = New System.Windows.Forms.Label()
        Me.LblStageGroup = New System.Windows.Forms.Label()
        Me.PanelHeader = New System.Windows.Forms.Panel()
        Me.LblTitle = New System.Windows.Forms.Label()
        Me.PanelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.Color.FromArgb(31, 73, 125)
        Me.PanelHeader.Controls.Add(Me.LblTitle)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(800, 52)
        Me.PanelHeader.TabIndex = 0
        '
        'LblTitle
        '
        Me.LblTitle.AutoSize = False
        Me.LblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.LblTitle.ForeColor = System.Drawing.Color.White
        Me.LblTitle.Location = New System.Drawing.Point(0, 0)
        Me.LblTitle.Name = "LblTitle"
        Me.LblTitle.Size = New System.Drawing.Size(800, 52)
        Me.LblTitle.TabIndex = 0
        Me.LblTitle.Text = "Add New Stage"
        Me.LblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblOperationName
        '
        Me.LblOperationName.AutoSize = True
        Me.LblOperationName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LblOperationName.Location = New System.Drawing.Point(20, 76)
        Me.LblOperationName.Name = "LblOperationName"
        Me.LblOperationName.Size = New System.Drawing.Size(100, 15)
        Me.LblOperationName.TabIndex = 6
        Me.LblOperationName.Text = "Operation Name"
        '
        'TextBox1
        '
        Me.TextBox1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.TextBox1.Location = New System.Drawing.Point(20, 97)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(230, 23)
        Me.TextBox1.TabIndex = 1
        '
        'LblBookingStage
        '
        Me.LblBookingStage.AutoSize = True
        Me.LblBookingStage.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LblBookingStage.Location = New System.Drawing.Point(275, 76)
        Me.LblBookingStage.Name = "LblBookingStage"
        Me.LblBookingStage.Size = New System.Drawing.Size(90, 15)
        Me.LblBookingStage.TabIndex = 7
        Me.LblBookingStage.Text = "Booking Stage"
        '
        'TextBox2
        '
        Me.TextBox2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.TextBox2.Location = New System.Drawing.Point(275, 97)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(230, 23)
        Me.TextBox2.TabIndex = 2
        '
        'LblStageGroup
        '
        Me.LblStageGroup.AutoSize = True
        Me.LblStageGroup.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LblStageGroup.Location = New System.Drawing.Point(530, 76)
        Me.LblStageGroup.Name = "LblStageGroup"
        Me.LblStageGroup.Size = New System.Drawing.Size(80, 15)
        Me.LblStageGroup.TabIndex = 8
        Me.LblStageGroup.Text = "Stage Group"
        '
        'ComboBox1
        '
        Me.ComboBox1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(530, 97)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(230, 23)
        Me.ComboBox1.TabIndex = 3
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(31, 73, 125)
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(325, 150)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(150, 34)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "Create Stage"
        Me.Button1.UseVisualStyleBackColor = False
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'AddNewStage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(800, 210)
        Me.Controls.Add(Me.PanelHeader)
        Me.Controls.Add(Me.LblOperationName)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.LblBookingStage)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.LblStageGroup)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Button1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "AddNewStage"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Add New Stage"
        Me.PanelHeader.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents Button1 As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents LblOperationName As Label
    Friend WithEvents LblBookingStage As Label
    Friend WithEvents LblStageGroup As Label
    Friend WithEvents PanelHeader As Panel
    Friend WithEvents LblTitle As Label
End Class
