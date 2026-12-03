<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBlockUnblock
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
        Me.Wipstagegirdview = New System.Windows.Forms.DataGridView()
        Me.Wipstage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WipQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WoDatagridview = New System.Windows.Forms.DataGridView()
        Me.btncheckallrows = New System.Windows.Forms.Button()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.Tabblock = New System.Windows.Forms.TabPage()
        Me.BlockGridview = New Zuby.ADGV.AdvancedDataGridView()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WIP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Checkblock = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Cmbwipstage = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.btnbulkunblock = New System.Windows.Forms.Button()
        Me.txtfilepath = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtremark = New System.Windows.Forms.TextBox()
        Me.unblockGridview = New Zuby.ADGV.AdvancedDataGridView()
        Me.blockedSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.blockedWipstage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Unblockcheck = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.btnunblock = New System.Windows.Forms.Button()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btngate = New System.Windows.Forms.Button()
        Me.GateEntryDataGridView = New Zuby.ADGV.AdvancedDataGridView()
        Me.GateEntrySerialNumbers = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SacnnedDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CheckGateEntry = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.TblFgBlockedSerialNumbersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.TabPageSmtLine = New System.Windows.Forms.TabPage()
        Me.lblSmtLine = New System.Windows.Forms.Label()
        Me.txtCurrentSmtLine = New System.Windows.Forms.TextBox()
        Me.btnSelectWoSmtLines = New System.Windows.Forms.Button()
        Me.btnUpdateSmtLine = New System.Windows.Forms.Button()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.cmbSelectiveLineWo = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtworkroder = New System.Windows.Forms.TextBox()
        Me.btnLoaddata = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.WorkOrderWipQtyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderWipQtyTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderWipQtyTableAdapter()
        Me.TblFgBlockedSerialNumbersTableAdapter = New SigmaEms.DataSetReportsTableAdapters.TblFgBlockedSerialNumbersTableAdapter()
        CType(Me.Wipstagegirdview, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WoDatagridview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.Tabblock.SuspendLayout()
        CType(Me.BlockGridview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.unblockGridview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage1.SuspendLayout()
        CType(Me.GateEntryDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblFgBlockedSerialNumbersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPageSmtLine.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        CType(Me.WorkOrderWipQtyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Wipstagegirdview
        '
        Me.Wipstagegirdview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.Wipstagegirdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Wipstagegirdview.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Wipstage, Me.WipQty})
        Me.Wipstagegirdview.Location = New System.Drawing.Point(12, 173)
        Me.Wipstagegirdview.Name = "Wipstagegirdview"
        Me.Wipstagegirdview.Size = New System.Drawing.Size(371, 545)
        Me.Wipstagegirdview.TabIndex = 4
        '
        'Wipstage
        '
        Me.Wipstage.HeaderText = "Wip Stage"
        Me.Wipstage.Name = "Wipstage"
        Me.Wipstage.ReadOnly = True
        '
        'WipQty
        '
        Me.WipQty.HeaderText = "Wip Qty"
        Me.WipQty.Name = "WipQty"
        Me.WipQty.ReadOnly = True
        '
        'WoDatagridview
        '
        Me.WoDatagridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WoDatagridview.Location = New System.Drawing.Point(3, 53)
        Me.WoDatagridview.Name = "WoDatagridview"
        Me.WoDatagridview.Size = New System.Drawing.Size(1163, 81)
        Me.WoDatagridview.TabIndex = 5
        '
        'btncheckallrows
        '
        Me.btncheckallrows.Location = New System.Drawing.Point(432, 140)
        Me.btncheckallrows.Name = "btncheckallrows"
        Me.btncheckallrows.Size = New System.Drawing.Size(107, 27)
        Me.btncheckallrows.TabIndex = 7
        Me.btncheckallrows.Text = "Select All Rows"
        Me.btncheckallrows.UseVisualStyleBackColor = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.Tabblock)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPageSmtLine)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(428, 173)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(729, 559)
        Me.TabControl1.TabIndex = 8
        '
        'Tabblock
        '
        Me.Tabblock.Controls.Add(Me.BlockGridview)
        Me.Tabblock.Controls.Add(Me.Label3)
        Me.Tabblock.Controls.Add(Me.txtRemarks)
        Me.Tabblock.Controls.Add(Me.Button1)
        Me.Tabblock.Controls.Add(Me.Cmbwipstage)
        Me.Tabblock.Controls.Add(Me.Label1)
        Me.Tabblock.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tabblock.Location = New System.Drawing.Point(4, 25)
        Me.Tabblock.Name = "Tabblock"
        Me.Tabblock.Padding = New System.Windows.Forms.Padding(3)
        Me.Tabblock.Size = New System.Drawing.Size(721, 530)
        Me.Tabblock.TabIndex = 0
        Me.Tabblock.Text = "Block"
        Me.Tabblock.UseVisualStyleBackColor = True
        '
        'BlockGridview
        '
        Me.BlockGridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.BlockGridview.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SerialNumber, Me.WIP, Me.Checkblock})
        Me.BlockGridview.FilterAndSortEnabled = True
        Me.BlockGridview.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.BlockGridview.Location = New System.Drawing.Point(7, 48)
        Me.BlockGridview.MaxFilterButtonImageHeight = 23
        Me.BlockGridview.Name = "BlockGridview"
        Me.BlockGridview.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BlockGridview.Size = New System.Drawing.Size(706, 320)
        Me.BlockGridview.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.BlockGridview.TabIndex = 53
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Serial Number"
        Me.SerialNumber.MinimumWidth = 24
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.SerialNumber.Width = 300
        '
        'WIP
        '
        Me.WIP.DataPropertyName = "WIP"
        Me.WIP.HeaderText = "WIP Stage"
        Me.WIP.MinimumWidth = 24
        Me.WIP.Name = "WIP"
        Me.WIP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.WIP.Width = 240
        '
        'Checkblock
        '
        Me.Checkblock.HeaderText = "Check block"
        Me.Checkblock.MinimumWidth = 24
        Me.Checkblock.Name = "Checkblock"
        Me.Checkblock.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Checkblock.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.Checkblock.Width = 120
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 377)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(70, 16)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Remarks"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(78, 374)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(432, 64)
        Me.txtRemarks.TabIndex = 51
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(516, 415)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(99, 23)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "Block"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Cmbwipstage
        '
        Me.Cmbwipstage.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cmbwipstage.FormattingEnabled = True
        Me.Cmbwipstage.Location = New System.Drawing.Point(78, 8)
        Me.Cmbwipstage.Name = "Cmbwipstage"
        Me.Cmbwipstage.Size = New System.Drawing.Size(233, 21)
        Me.Cmbwipstage.TabIndex = 50
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 15)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Wip Stage:"
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.btnbulkunblock)
        Me.TabPage2.Controls.Add(Me.txtfilepath)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Controls.Add(Me.txtremark)
        Me.TabPage2.Controls.Add(Me.unblockGridview)
        Me.TabPage2.Controls.Add(Me.btnunblock)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(721, 530)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Unblock"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'btnbulkunblock
        '
        Me.btnbulkunblock.Location = New System.Drawing.Point(470, 18)
        Me.btnbulkunblock.Name = "btnbulkunblock"
        Me.btnbulkunblock.Size = New System.Drawing.Size(133, 26)
        Me.btnbulkunblock.TabIndex = 57
        Me.btnbulkunblock.Text = "Bulk Unblock"
        Me.btnbulkunblock.UseVisualStyleBackColor = True
        '
        'txtfilepath
        '
        Me.txtfilepath.Location = New System.Drawing.Point(8, 20)
        Me.txtfilepath.Name = "txtfilepath"
        Me.txtfilepath.Size = New System.Drawing.Size(456, 22)
        Me.txtfilepath.TabIndex = 56
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(5, 447)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 16)
        Me.Label4.TabIndex = 54
        Me.Label4.Text = "Remarks"
        '
        'txtremark
        '
        Me.txtremark.Location = New System.Drawing.Point(77, 444)
        Me.txtremark.Multiline = True
        Me.txtremark.Name = "txtremark"
        Me.txtremark.Size = New System.Drawing.Size(432, 64)
        Me.txtremark.TabIndex = 55
        '
        'unblockGridview
        '
        Me.unblockGridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.unblockGridview.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.blockedSerialNumber, Me.blockedWipstage, Me.Remarks, Me.Unblockcheck})
        Me.unblockGridview.FilterAndSortEnabled = True
        Me.unblockGridview.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.unblockGridview.Location = New System.Drawing.Point(6, 50)
        Me.unblockGridview.MaxFilterButtonImageHeight = 23
        Me.unblockGridview.Name = "unblockGridview"
        Me.unblockGridview.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.unblockGridview.Size = New System.Drawing.Size(709, 388)
        Me.unblockGridview.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.unblockGridview.TabIndex = 4
        '
        'blockedSerialNumber
        '
        Me.blockedSerialNumber.HeaderText = "SerialNumber"
        Me.blockedSerialNumber.MinimumWidth = 24
        Me.blockedSerialNumber.Name = "blockedSerialNumber"
        Me.blockedSerialNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.blockedSerialNumber.Width = 250
        '
        'blockedWipstage
        '
        Me.blockedWipstage.HeaderText = "Wip Stage"
        Me.blockedWipstage.MinimumWidth = 24
        Me.blockedWipstage.Name = "blockedWipstage"
        Me.blockedWipstage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.blockedWipstage.Width = 200
        '
        'Remarks
        '
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.MinimumWidth = 24
        Me.Remarks.Name = "Remarks"
        Me.Remarks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Unblockcheck
        '
        Me.Unblockcheck.HeaderText = "Unblock Check "
        Me.Unblockcheck.MinimumWidth = 24
        Me.Unblockcheck.Name = "Unblockcheck"
        Me.Unblockcheck.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Unblockcheck.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.Unblockcheck.Width = 140
        '
        'btnunblock
        '
        Me.btnunblock.Location = New System.Drawing.Point(628, 18)
        Me.btnunblock.Name = "btnunblock"
        Me.btnunblock.Size = New System.Drawing.Size(87, 26)
        Me.btnunblock.TabIndex = 1
        Me.btnunblock.Text = "Unblock"
        Me.btnunblock.UseVisualStyleBackColor = True
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.btngate)
        Me.TabPage1.Controls.Add(Me.GateEntryDataGridView)
        Me.TabPage1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(721, 530)
        Me.TabPage1.TabIndex = 2
        Me.TabPage1.Text = "Gate Entry Unblock"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'btngate
        '
        Me.btngate.Location = New System.Drawing.Point(517, 17)
        Me.btngate.Name = "btngate"
        Me.btngate.Size = New System.Drawing.Size(75, 23)
        Me.btngate.TabIndex = 2
        Me.btngate.Text = "Unblock"
        Me.btngate.UseVisualStyleBackColor = True
        '
        'GateEntryDataGridView
        '
        Me.GateEntryDataGridView.AutoGenerateColumns = False
        Me.GateEntryDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GateEntryDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.GateEntrySerialNumbers, Me.SacnnedDateTime, Me.CheckGateEntry})
        Me.GateEntryDataGridView.DataSource = Me.TblFgBlockedSerialNumbersBindingSource
        Me.GateEntryDataGridView.FilterAndSortEnabled = True
        Me.GateEntryDataGridView.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.GateEntryDataGridView.Location = New System.Drawing.Point(6, 46)
        Me.GateEntryDataGridView.MaxFilterButtonImageHeight = 23
        Me.GateEntryDataGridView.Name = "GateEntryDataGridView"
        Me.GateEntryDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.GateEntryDataGridView.Size = New System.Drawing.Size(586, 452)
        Me.GateEntryDataGridView.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.GateEntryDataGridView.TabIndex = 0
        '
        'GateEntrySerialNumbers
        '
        Me.GateEntrySerialNumbers.DataPropertyName = "SerialNumber"
        Me.GateEntrySerialNumbers.HeaderText = "SerialNumber"
        Me.GateEntrySerialNumbers.MinimumWidth = 24
        Me.GateEntrySerialNumbers.Name = "GateEntrySerialNumbers"
        Me.GateEntrySerialNumbers.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.GateEntrySerialNumbers.Width = 270
        '
        'SacnnedDateTime
        '
        Me.SacnnedDateTime.DataPropertyName = "ScannedDateTime"
        Me.SacnnedDateTime.HeaderText = "ScannedDateTime"
        Me.SacnnedDateTime.MinimumWidth = 24
        Me.SacnnedDateTime.Name = "SacnnedDateTime"
        Me.SacnnedDateTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.SacnnedDateTime.Width = 150
        '
        'CheckGateEntry
        '
        Me.CheckGateEntry.HeaderText = "Check Unblock"
        Me.CheckGateEntry.MinimumWidth = 24
        Me.CheckGateEntry.Name = "CheckGateEntry"
        Me.CheckGateEntry.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CheckGateEntry.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.CheckGateEntry.Width = 120
        '
        'TblFgBlockedSerialNumbersBindingSource
        '
        Me.TblFgBlockedSerialNumbersBindingSource.DataMember = "TblFgBlockedSerialNumbers"
        Me.TblFgBlockedSerialNumbersBindingSource.DataSource = Me.DataSetReports
        '
        'DataSetReports
        '
        Me.DataSetReports.DataSetName = "DataSetReports"
        Me.DataSetReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TabPageSmtLine
        '
        Me.TabPageSmtLine.Controls.Add(Me.lblSmtLine)
        Me.TabPageSmtLine.Controls.Add(Me.txtCurrentSmtLine)
        Me.TabPageSmtLine.Controls.Add(Me.btnSelectWoSmtLines)
        Me.TabPageSmtLine.Controls.Add(Me.btnUpdateSmtLine)
        Me.TabPageSmtLine.Location = New System.Drawing.Point(4, 25)
        Me.TabPageSmtLine.Name = "TabPageSmtLine"
        Me.TabPageSmtLine.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageSmtLine.Size = New System.Drawing.Size(721, 530)
        Me.TabPageSmtLine.TabIndex = 3
        Me.TabPageSmtLine.Text = "SMT Line"
        Me.TabPageSmtLine.UseVisualStyleBackColor = True
        '
        'lblSmtLine
        '
        Me.lblSmtLine.AutoSize = True
        Me.lblSmtLine.Location = New System.Drawing.Point(15, 28)
        Me.lblSmtLine.Name = "lblSmtLine"
        Me.lblSmtLine.Size = New System.Drawing.Size(113, 16)
        Me.lblSmtLine.TabIndex = 0
        Me.lblSmtLine.Text = "Current SMT Line:"
        '
        'txtCurrentSmtLine
        '
        Me.txtCurrentSmtLine.Location = New System.Drawing.Point(150, 25)
        Me.txtCurrentSmtLine.Name = "txtCurrentSmtLine"
        Me.txtCurrentSmtLine.ReadOnly = True
        Me.txtCurrentSmtLine.Size = New System.Drawing.Size(320, 22)
        Me.txtCurrentSmtLine.TabIndex = 1
        '
        'btnSelectWoSmtLines
        '
        Me.btnSelectWoSmtLines.BackColor = System.Drawing.Color.SteelBlue
        Me.btnSelectWoSmtLines.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSelectWoSmtLines.ForeColor = System.Drawing.Color.White
        Me.btnSelectWoSmtLines.Location = New System.Drawing.Point(150, 65)
        Me.btnSelectWoSmtLines.Name = "btnSelectWoSmtLines"
        Me.btnSelectWoSmtLines.Size = New System.Drawing.Size(140, 30)
        Me.btnSelectWoSmtLines.TabIndex = 2
        Me.btnSelectWoSmtLines.Text = "Select Lines"
        Me.btnSelectWoSmtLines.UseVisualStyleBackColor = False
        '
        'btnUpdateSmtLine
        '
        Me.btnUpdateSmtLine.BackColor = System.Drawing.Color.SeaGreen
        Me.btnUpdateSmtLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdateSmtLine.ForeColor = System.Drawing.Color.White
        Me.btnUpdateSmtLine.Location = New System.Drawing.Point(310, 65)
        Me.btnUpdateSmtLine.Name = "btnUpdateSmtLine"
        Me.btnUpdateSmtLine.Size = New System.Drawing.Size(160, 30)
        Me.btnUpdateSmtLine.TabIndex = 3
        Me.btnUpdateSmtLine.Text = "Update SMT Line"
        Me.btnUpdateSmtLine.UseVisualStyleBackColor = False
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.Button3)
        Me.TabPage3.Controls.Add(Me.cmbSelectiveLineWo)
        Me.TabPage3.Controls.Add(Me.Label5)
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(721, 530)
        Me.TabPage3.TabIndex = 4
        Me.TabPage3.Text = "Selective Line"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.SeaGreen
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.ForeColor = System.Drawing.Color.White
        Me.Button3.Location = New System.Drawing.Point(300, 65)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(160, 30)
        Me.Button3.TabIndex = 4
        Me.Button3.Text = "Update Selective Lines"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'cmbSelectiveLineWo
        '
        Me.cmbSelectiveLineWo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSelectiveLineWo.FormattingEnabled = True
        Me.cmbSelectiveLineWo.Items.AddRange(New Object() {"", "Selective Line 1", "Selective Line 2", "Selective Line 3", "Selective Line 4", "Selective Line 5"})
        Me.cmbSelectiveLineWo.Location = New System.Drawing.Point(152, 24)
        Me.cmbSelectiveLineWo.Name = "cmbSelectiveLineWo"
        Me.cmbSelectiveLineWo.Size = New System.Drawing.Size(320, 24)
        Me.cmbSelectiveLineWo.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 24)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(140, 16)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Current Selective Line:"
        '
        'txtworkroder
        '
        Me.txtworkroder.Location = New System.Drawing.Point(114, 25)
        Me.txtworkroder.Name = "txtworkroder"
        Me.txtworkroder.Size = New System.Drawing.Size(227, 20)
        Me.txtworkroder.TabIndex = 9
        '
        'btnLoaddata
        '
        Me.btnLoaddata.Location = New System.Drawing.Point(368, 21)
        Me.btnLoaddata.Name = "btnLoaddata"
        Me.btnLoaddata.Size = New System.Drawing.Size(76, 26)
        Me.btnLoaddata.TabIndex = 10
        Me.btnLoaddata.Text = "LoadData"
        Me.btnLoaddata.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 28)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 13)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Enter WO# or SL#"
        '
        'WorkOrderWipQtyBindingSource
        '
        Me.WorkOrderWipQtyBindingSource.DataMember = "WorkOrderWipQty"
        Me.WorkOrderWipQtyBindingSource.DataSource = Me.DataSetReports
        '
        'WorkOrderWipQtyTableAdapter
        '
        Me.WorkOrderWipQtyTableAdapter.ClearBeforeFill = True
        '
        'TblFgBlockedSerialNumbersTableAdapter
        '
        Me.TblFgBlockedSerialNumbersTableAdapter.ClearBeforeFill = True
        '
        'FrmBlockUnblock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1169, 744)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnLoaddata)
        Me.Controls.Add(Me.txtworkroder)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.btncheckallrows)
        Me.Controls.Add(Me.WoDatagridview)
        Me.Controls.Add(Me.Wipstagegirdview)
        Me.Name = "FrmBlockUnblock"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Block and Unblock Serial Numbers"
        CType(Me.Wipstagegirdview, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WoDatagridview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.Tabblock.ResumeLayout(False)
        Me.Tabblock.PerformLayout()
        CType(Me.BlockGridview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.unblockGridview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage1.ResumeLayout(False)
        CType(Me.GateEntryDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblFgBlockedSerialNumbersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPageSmtLine.ResumeLayout(False)
        Me.TabPageSmtLine.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        CType(Me.WorkOrderWipQtyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents WorkOrderWipQtyBindingSource As BindingSource
    Friend WithEvents DataSetReports As DataSetReports
    Friend WithEvents WorkOrderWipQtyTableAdapter As DataSetReportsTableAdapters.WorkOrderWipQtyTableAdapter
    Friend WithEvents Wipstagegirdview As DataGridView
    Friend WithEvents WoDatagridview As DataGridView
    Friend WithEvents btncheckallrows As Button
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents Tabblock As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Button1 As Button
    Friend WithEvents Cmbwipstage As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnunblock As Button
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents GateEntryDataGridView As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents btngate As Button
    Friend WithEvents Wipstage As DataGridViewTextBoxColumn
    Friend WithEvents WipQty As DataGridViewTextBoxColumn
    Friend WithEvents txtworkroder As TextBox
    Friend WithEvents btnLoaddata As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents unblockGridview As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents blockedSerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents blockedWipstage As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
    Friend WithEvents Unblockcheck As DataGridViewCheckBoxColumn
    Friend WithEvents BlockGridview As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents SerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents WIP As DataGridViewTextBoxColumn
    Friend WithEvents Checkblock As DataGridViewCheckBoxColumn
    Friend WithEvents btnbulkunblock As Button
    Friend WithEvents txtfilepath As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtremark As TextBox
    Friend WithEvents TblFgBlockedSerialNumbersBindingSource As BindingSource
    Friend WithEvents TblFgBlockedSerialNumbersTableAdapter As DataSetReportsTableAdapters.TblFgBlockedSerialNumbersTableAdapter
    Friend WithEvents GateEntrySerialNumbers As DataGridViewTextBoxColumn
    Friend WithEvents SacnnedDateTime As DataGridViewTextBoxColumn
    Friend WithEvents CheckGateEntry As DataGridViewCheckBoxColumn
    Friend WithEvents TabPageSmtLine As TabPage
    Friend WithEvents lblSmtLine As Label
    Friend WithEvents txtCurrentSmtLine As TextBox
    Friend WithEvents btnSelectWoSmtLines As Button
    Friend WithEvents btnUpdateSmtLine As Button
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents Button3 As Button
    Friend WithEvents cmbSelectiveLineWo As ComboBox
    Friend WithEvents Label5 As Label
End Class
