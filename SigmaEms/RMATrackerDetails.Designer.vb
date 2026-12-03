<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RMATrackerDetails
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.tabTracker = New System.Windows.Forms.TabControl()
        Me.tabThales = New System.Windows.Forms.TabPage()
        Me.tabIndustrial = New System.Windows.Forms.TabPage()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.tabTracker.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.lblTitle.Size = New System.Drawing.Size(884, 40)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "RMA Tracker"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tabTracker
        '
        Me.tabTracker.Controls.Add(Me.tabThales)
        Me.tabTracker.Controls.Add(Me.tabIndustrial)
        Me.tabTracker.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabTracker.Location = New System.Drawing.Point(0, 40)
        Me.tabTracker.Name = "tabTracker"
        Me.tabTracker.SelectedIndex = 0
        Me.tabTracker.Size = New System.Drawing.Size(884, 457)
        Me.tabTracker.TabIndex = 1
        '
        'tabThales
        '
        Me.tabThales.Location = New System.Drawing.Point(4, 22)
        Me.tabThales.Name = "tabThales"
        Me.tabThales.Padding = New System.Windows.Forms.Padding(3)
        Me.tabThales.Size = New System.Drawing.Size(876, 431)
        Me.tabThales.TabIndex = 0
        Me.tabThales.Text = "Thales Tracker"
        Me.tabThales.UseVisualStyleBackColor = True
        '
        'tabIndustrial
        '
        Me.tabIndustrial.Location = New System.Drawing.Point(4, 22)
        Me.tabIndustrial.Name = "tabIndustrial"
        Me.tabIndustrial.Padding = New System.Windows.Forms.Padding(3)
        Me.tabIndustrial.Size = New System.Drawing.Size(876, 431)
        Me.tabIndustrial.TabIndex = 1
        Me.tabIndustrial.Text = "Industrial Tracker"
        Me.tabIndustrial.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblStatus.ForeColor = System.Drawing.Color.DimGray
        Me.lblStatus.Location = New System.Drawing.Point(0, 497)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.lblStatus.Size = New System.Drawing.Size(884, 24)
        Me.lblStatus.TabIndex = 2
        Me.lblStatus.Text = ""
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'RMATrackerDetails
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 521)
        Me.Controls.Add(Me.tabTracker)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblStatus)
        Me.MinimumSize = New System.Drawing.Size(700, 420)
        Me.Name = "RMATrackerDetails"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RMA Tracker Details"
        Me.tabTracker.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents tabTracker As System.Windows.Forms.TabControl
    Friend WithEvents tabThales As System.Windows.Forms.TabPage
    Friend WithEvents tabIndustrial As System.Windows.Forms.TabPage
    Friend WithEvents lblStatus As System.Windows.Forms.Label
End Class
