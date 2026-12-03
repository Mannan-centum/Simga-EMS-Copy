<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHumidityChamberLog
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
        Me.lblHeading = New System.Windows.Forms.Label()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearchWo = New System.Windows.Forms.TextBox()
        Me.dgvWorkOrders = New System.Windows.Forms.DataGridView()
        Me.lblSlNo = New System.Windows.Forms.Label()
        Me.txtSlNo = New System.Windows.Forms.TextBox()
        Me.lblRemarks = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.lblScanIn = New System.Windows.Forms.Label()
        Me.txtScanIn = New System.Windows.Forms.TextBox()
        Me.lblLog = New System.Windows.Forms.Label()
        Me.dgvChamberLog = New System.Windows.Forms.DataGridView()
        Me.lblScanOut = New System.Windows.Forms.Label()
        Me.txtScanOut = New System.Windows.Forms.TextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        CType(Me.dgvWorkOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvChamberLog, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeading
        '
        Me.lblHeading.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(12, 9)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(1010, 30)
        Me.lblHeading.TabIndex = 14
        Me.lblHeading.Text = "PCB/PCBA/COMPONENT DESSICATOR CHECK SHEET"
        Me.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(12, 53)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(63, 13)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "Search WO:"
        '
        'txtSearchWo
        '
        Me.txtSearchWo.Location = New System.Drawing.Point(90, 50)
        Me.txtSearchWo.Name = "txtSearchWo"
        Me.txtSearchWo.Size = New System.Drawing.Size(250, 20)
        Me.txtSearchWo.TabIndex = 1
        '
        'dgvWorkOrders
        '
        Me.dgvWorkOrders.AllowUserToAddRows = False
        Me.dgvWorkOrders.AllowUserToDeleteRows = False
        Me.dgvWorkOrders.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvWorkOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvWorkOrders.Location = New System.Drawing.Point(12, 80)
        Me.dgvWorkOrders.MultiSelect = False
        Me.dgvWorkOrders.Name = "dgvWorkOrders"
        Me.dgvWorkOrders.ReadOnly = True
        Me.dgvWorkOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvWorkOrders.Size = New System.Drawing.Size(1010, 200)
        Me.dgvWorkOrders.TabIndex = 2
        '
        'lblSlNo
        '
        Me.lblSlNo.AutoSize = True
        Me.lblSlNo.Location = New System.Drawing.Point(12, 296)
        Me.lblSlNo.Name = "lblSlNo"
        Me.lblSlNo.Size = New System.Drawing.Size(40, 13)
        Me.lblSlNo.TabIndex = 3
        Me.lblSlNo.Text = "SL No:"
        '
        'txtSlNo
        '
        Me.txtSlNo.Location = New System.Drawing.Point(90, 293)
        Me.txtSlNo.Name = "txtSlNo"
        Me.txtSlNo.Size = New System.Drawing.Size(120, 20)
        Me.txtSlNo.TabIndex = 4
        '
        'lblRemarks
        '
        Me.lblRemarks.AutoSize = True
        Me.lblRemarks.Location = New System.Drawing.Point(230, 296)
        Me.lblRemarks.Name = "lblRemarks"
        Me.lblRemarks.Size = New System.Drawing.Size(52, 13)
        Me.lblRemarks.TabIndex = 5
        Me.lblRemarks.Text = "Remarks:"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(300, 293)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(300, 20)
        Me.txtRemarks.TabIndex = 6
        '
        'lblScanIn
        '
        Me.lblScanIn.AutoSize = True
        Me.lblScanIn.Location = New System.Drawing.Point(620, 296)
        Me.lblScanIn.Name = "lblScanIn"
        Me.lblScanIn.Size = New System.Drawing.Size(86, 13)
        Me.lblScanIn.TabIndex = 7
        Me.lblScanIn.Text = "Scan Serial (IN):"
        '
        'txtScanIn
        '
        Me.txtScanIn.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtScanIn.Location = New System.Drawing.Point(730, 293)
        Me.txtScanIn.Name = "txtScanIn"
        Me.txtScanIn.Size = New System.Drawing.Size(250, 24)
        Me.txtScanIn.TabIndex = 8
        '
        'lblLog
        '
        Me.lblLog.AutoSize = True
        Me.lblLog.Location = New System.Drawing.Point(12, 330)
        Me.lblLog.Name = "lblLog"
        Me.lblLog.Size = New System.Drawing.Size(190, 13)
        Me.lblLog.TabIndex = 9
        Me.lblLog.Text = "Chamber log for selected work order:"
        '
        'dgvChamberLog
        '
        Me.dgvChamberLog.AllowUserToAddRows = False
        Me.dgvChamberLog.AllowUserToDeleteRows = False
        Me.dgvChamberLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvChamberLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvChamberLog.Location = New System.Drawing.Point(12, 353)
        Me.dgvChamberLog.MultiSelect = False
        Me.dgvChamberLog.Name = "dgvChamberLog"
        Me.dgvChamberLog.ReadOnly = True
        Me.dgvChamberLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvChamberLog.Size = New System.Drawing.Size(1010, 262)
        Me.dgvChamberLog.TabIndex = 10
        '
        'lblScanOut
        '
        Me.lblScanOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblScanOut.AutoSize = True
        Me.lblScanOut.Location = New System.Drawing.Point(12, 628)
        Me.lblScanOut.Name = "lblScanOut"
        Me.lblScanOut.Size = New System.Drawing.Size(98, 13)
        Me.lblScanOut.TabIndex = 11
        Me.lblScanOut.Text = "Scan Serial (OUT):"
        '
        'txtScanOut
        '
        Me.txtScanOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtScanOut.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtScanOut.Location = New System.Drawing.Point(140, 625)
        Me.txtScanOut.Name = "txtScanOut"
        Me.txtScanOut.Size = New System.Drawing.Size(250, 24)
        Me.txtScanOut.TabIndex = 12
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.Location = New System.Drawing.Point(410, 628)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(610, 30)
        Me.lblStatus.TabIndex = 13
        '
        'FrmHumidityChamberLog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1034, 681)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblSearch)
        Me.Controls.Add(Me.txtSearchWo)
        Me.Controls.Add(Me.dgvWorkOrders)
        Me.Controls.Add(Me.lblSlNo)
        Me.Controls.Add(Me.txtSlNo)
        Me.Controls.Add(Me.lblRemarks)
        Me.Controls.Add(Me.txtRemarks)
        Me.Controls.Add(Me.lblScanIn)
        Me.Controls.Add(Me.txtScanIn)
        Me.Controls.Add(Me.lblLog)
        Me.Controls.Add(Me.dgvChamberLog)
        Me.Controls.Add(Me.lblScanOut)
        Me.Controls.Add(Me.txtScanOut)
        Me.Controls.Add(Me.lblStatus)
        Me.Name = "FrmHumidityChamberLog"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Humidity Chamber Tracker"
        CType(Me.dgvWorkOrders, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvChamberLog, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As Label
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearchWo As TextBox
    Friend WithEvents dgvWorkOrders As DataGridView
    Friend WithEvents lblSlNo As Label
    Friend WithEvents txtSlNo As TextBox
    Friend WithEvents lblRemarks As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents lblScanIn As Label
    Friend WithEvents txtScanIn As TextBox
    Friend WithEvents lblLog As Label
    Friend WithEvents dgvChamberLog As DataGridView
    Friend WithEvents lblScanOut As Label
    Friend WithEvents txtScanOut As TextBox
    Friend WithEvents lblStatus As Label
End Class
