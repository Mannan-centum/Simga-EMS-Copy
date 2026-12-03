<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPpRunSerialNbLink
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
        Dim RunIDLabel As System.Windows.Forms.Label
        Dim TraceabilityNumberLabel As System.Windows.Forms.Label
        Dim RunDateLabel As System.Windows.Forms.Label
        Dim BomProductNameLabel As System.Windows.Forms.Label
        Dim PcbaPartNumberLabel As System.Windows.Forms.Label
        Dim PcbPartNumberLabel As System.Windows.Forms.Label
        Dim RevisionNumberLabel As System.Windows.Forms.Label
        Dim SmtLineLabel As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim WorkOrderQtyLabel As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPpRunSerialNbLink))
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.PP_RunBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.PP_RunBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.RunIDTextBox = New System.Windows.Forms.TextBox()
        Me.TraceabilityNumberTextBox = New System.Windows.Forms.TextBox()
        Me.RunDateTextBox = New System.Windows.Forms.TextBox()
        Me.BomProductNameTextBox = New System.Windows.Forms.TextBox()
        Me.PcbaPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.PcbPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.RevisionNumberTextBox = New System.Windows.Forms.TextBox()
        Me.SmtLineTextBox = New System.Windows.Forms.TextBox()
        Me.dgvNbBoards = New System.Windows.Forms.DataGridView()
        Me.colSetNb = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNbBoards = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PP_TraceabilityLinkDataGridView = New System.Windows.Forms.DataGridView()
        Me.chkScanPcbaSlNb = New System.Windows.Forms.CheckBox()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.WorkOrderQtyTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderNumberMaskedTextBox = New System.Windows.Forms.MaskedTextBox()
        Me.chkScanPanelNb = New System.Windows.Forms.CheckBox()
        Me.msgListBox = New System.Windows.Forms.ListBox()
        Me.LabelLinkedQty = New System.Windows.Forms.Label()
        Me.txtTraceNbFilter = New System.Windows.Forms.TextBox()
        Me.PP_RunBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPp = New SigmaEms.DataSetPp()
        Me.PP_TraceabilityLinkBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_RunTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_RunTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.PP_TraceabilityLinkTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_TraceabilityLinkTableAdapter()
        Me.LinkDgvTraceabilityNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LinkDgvSetNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PcbaSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LinkedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        RunIDLabel = New System.Windows.Forms.Label()
        TraceabilityNumberLabel = New System.Windows.Forms.Label()
        RunDateLabel = New System.Windows.Forms.Label()
        BomProductNameLabel = New System.Windows.Forms.Label()
        PcbaPartNumberLabel = New System.Windows.Forms.Label()
        PcbPartNumberLabel = New System.Windows.Forms.Label()
        RevisionNumberLabel = New System.Windows.Forms.Label()
        SmtLineLabel = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        WorkOrderQtyLabel = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        CType(Me.PP_RunBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PP_RunBindingNavigator.SuspendLayout()
        CType(Me.dgvNbBoards, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_TraceabilityLinkDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_TraceabilityLinkBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RunIDLabel
        '
        RunIDLabel.AutoSize = True
        RunIDLabel.Location = New System.Drawing.Point(617, 46)
        RunIDLabel.Name = "RunIDLabel"
        RunIDLabel.Size = New System.Drawing.Size(44, 13)
        RunIDLabel.TabIndex = 1
        RunIDLabel.Text = "Run ID:"
        '
        'TraceabilityNumberLabel
        '
        TraceabilityNumberLabel.AutoSize = True
        TraceabilityNumberLabel.Location = New System.Drawing.Point(17, 46)
        TraceabilityNumberLabel.Name = "TraceabilityNumberLabel"
        TraceabilityNumberLabel.Size = New System.Drawing.Size(104, 13)
        TraceabilityNumberLabel.TabIndex = 3
        TraceabilityNumberLabel.Text = "Traceability Number:"
        '
        'RunDateLabel
        '
        RunDateLabel.AutoSize = True
        RunDateLabel.Location = New System.Drawing.Point(17, 72)
        RunDateLabel.Name = "RunDateLabel"
        RunDateLabel.Size = New System.Drawing.Size(56, 13)
        RunDateLabel.TabIndex = 5
        RunDateLabel.Text = "Run Date:"
        '
        'BomProductNameLabel
        '
        BomProductNameLabel.AutoSize = True
        BomProductNameLabel.Location = New System.Drawing.Point(17, 98)
        BomProductNameLabel.Name = "BomProductNameLabel"
        BomProductNameLabel.Size = New System.Drawing.Size(78, 13)
        BomProductNameLabel.TabIndex = 7
        BomProductNameLabel.Text = "Product Name:"
        '
        'PcbaPartNumberLabel
        '
        PcbaPartNumberLabel.AutoSize = True
        PcbaPartNumberLabel.Location = New System.Drawing.Point(306, 46)
        PcbaPartNumberLabel.Name = "PcbaPartNumberLabel"
        PcbaPartNumberLabel.Size = New System.Drawing.Size(100, 13)
        PcbaPartNumberLabel.TabIndex = 9
        PcbaPartNumberLabel.Text = "PCBA Part Number:"
        '
        'PcbPartNumberLabel
        '
        PcbPartNumberLabel.AutoSize = True
        PcbPartNumberLabel.Location = New System.Drawing.Point(306, 72)
        PcbPartNumberLabel.Name = "PcbPartNumberLabel"
        PcbPartNumberLabel.Size = New System.Drawing.Size(93, 13)
        PcbPartNumberLabel.TabIndex = 11
        PcbPartNumberLabel.Text = "PCB Part Number:"
        '
        'RevisionNumberLabel
        '
        RevisionNumberLabel.AutoSize = True
        RevisionNumberLabel.Location = New System.Drawing.Point(306, 98)
        RevisionNumberLabel.Name = "RevisionNumberLabel"
        RevisionNumberLabel.Size = New System.Drawing.Size(91, 13)
        RevisionNumberLabel.TabIndex = 13
        RevisionNumberLabel.Text = "Revision Number:"
        '
        'SmtLineLabel
        '
        SmtLineLabel.AutoSize = True
        SmtLineLabel.Location = New System.Drawing.Point(375, 124)
        SmtLineLabel.Name = "SmtLineLabel"
        SmtLineLabel.Size = New System.Drawing.Size(56, 13)
        SmtLineLabel.TabIndex = 17
        SmtLineLabel.Text = "SMT Line:"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(17, 173)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(32, 13)
        Label2.TabIndex = 31
        Label2.Text = "Scan"
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(17, 124)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 31
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderQtyLabel
        '
        WorkOrderQtyLabel.AutoSize = True
        WorkOrderQtyLabel.Location = New System.Drawing.Point(237, 124)
        WorkOrderQtyLabel.Name = "WorkOrderQtyLabel"
        WorkOrderQtyLabel.Size = New System.Drawing.Size(84, 13)
        WorkOrderQtyLabel.TabIndex = 34
        WorkOrderQtyLabel.Text = "Work Order Qty:"
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(300, 7)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(106, 13)
        Label3.TabIndex = 312
        Label3.Text = "Filter Traceability No."
        '
        'PP_RunBindingNavigator
        '
        Me.PP_RunBindingNavigator.AddNewItem = Nothing
        Me.PP_RunBindingNavigator.BindingSource = Me.PP_RunBindingSource
        Me.PP_RunBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.PP_RunBindingNavigator.DeleteItem = Nothing
        Me.PP_RunBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.PP_RunBindingNavigatorSaveItem})
        Me.PP_RunBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.PP_RunBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.PP_RunBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.PP_RunBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.PP_RunBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.PP_RunBindingNavigator.Name = "PP_RunBindingNavigator"
        Me.PP_RunBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.PP_RunBindingNavigator.Size = New System.Drawing.Size(751, 25)
        Me.PP_RunBindingNavigator.TabIndex = 0
        Me.PP_RunBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'PP_RunBindingNavigatorSaveItem
        '
        Me.PP_RunBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PP_RunBindingNavigatorSaveItem.Image = CType(resources.GetObject("PP_RunBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.PP_RunBindingNavigatorSaveItem.Name = "PP_RunBindingNavigatorSaveItem"
        Me.PP_RunBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.PP_RunBindingNavigatorSaveItem.Text = "Save Data"
        '
        'RunIDTextBox
        '
        Me.RunIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "RunID", True))
        Me.RunIDTextBox.Location = New System.Drawing.Point(667, 43)
        Me.RunIDTextBox.Name = "RunIDTextBox"
        Me.RunIDTextBox.Size = New System.Drawing.Size(47, 20)
        Me.RunIDTextBox.TabIndex = 2
        '
        'TraceabilityNumberTextBox
        '
        Me.TraceabilityNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "TraceabilityNumber", True))
        Me.TraceabilityNumberTextBox.Location = New System.Drawing.Point(127, 43)
        Me.TraceabilityNumberTextBox.Name = "TraceabilityNumberTextBox"
        Me.TraceabilityNumberTextBox.ReadOnly = True
        Me.TraceabilityNumberTextBox.Size = New System.Drawing.Size(81, 20)
        Me.TraceabilityNumberTextBox.TabIndex = 4
        '
        'RunDateTextBox
        '
        Me.RunDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "RunDate", True))
        Me.RunDateTextBox.Location = New System.Drawing.Point(127, 69)
        Me.RunDateTextBox.Name = "RunDateTextBox"
        Me.RunDateTextBox.ReadOnly = True
        Me.RunDateTextBox.Size = New System.Drawing.Size(130, 20)
        Me.RunDateTextBox.TabIndex = 6
        '
        'BomProductNameTextBox
        '
        Me.BomProductNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "BomProductName", True))
        Me.BomProductNameTextBox.Location = New System.Drawing.Point(127, 95)
        Me.BomProductNameTextBox.Name = "BomProductNameTextBox"
        Me.BomProductNameTextBox.ReadOnly = True
        Me.BomProductNameTextBox.Size = New System.Drawing.Size(151, 20)
        Me.BomProductNameTextBox.TabIndex = 8
        '
        'PcbaPartNumberTextBox
        '
        Me.PcbaPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "PcbaPartNumber", True))
        Me.PcbaPartNumberTextBox.Location = New System.Drawing.Point(412, 43)
        Me.PcbaPartNumberTextBox.Name = "PcbaPartNumberTextBox"
        Me.PcbaPartNumberTextBox.ReadOnly = True
        Me.PcbaPartNumberTextBox.Size = New System.Drawing.Size(151, 20)
        Me.PcbaPartNumberTextBox.TabIndex = 10
        '
        'PcbPartNumberTextBox
        '
        Me.PcbPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "PcbPartNumber", True))
        Me.PcbPartNumberTextBox.Location = New System.Drawing.Point(412, 69)
        Me.PcbPartNumberTextBox.Name = "PcbPartNumberTextBox"
        Me.PcbPartNumberTextBox.ReadOnly = True
        Me.PcbPartNumberTextBox.Size = New System.Drawing.Size(151, 20)
        Me.PcbPartNumberTextBox.TabIndex = 12
        '
        'RevisionNumberTextBox
        '
        Me.RevisionNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "RevisionNumber", True))
        Me.RevisionNumberTextBox.Location = New System.Drawing.Point(412, 95)
        Me.RevisionNumberTextBox.Name = "RevisionNumberTextBox"
        Me.RevisionNumberTextBox.ReadOnly = True
        Me.RevisionNumberTextBox.Size = New System.Drawing.Size(45, 20)
        Me.RevisionNumberTextBox.TabIndex = 14
        '
        'SmtLineTextBox
        '
        Me.SmtLineTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "SmtLine", True))
        Me.SmtLineTextBox.Location = New System.Drawing.Point(437, 121)
        Me.SmtLineTextBox.Name = "SmtLineTextBox"
        Me.SmtLineTextBox.ReadOnly = True
        Me.SmtLineTextBox.Size = New System.Drawing.Size(41, 20)
        Me.SmtLineTextBox.TabIndex = 70
        '
        'dgvNbBoards
        '
        Me.dgvNbBoards.AllowUserToAddRows = False
        Me.dgvNbBoards.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvNbBoards.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvNbBoards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvNbBoards.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colSetNb, Me.colNbBoards})
        Me.dgvNbBoards.Location = New System.Drawing.Point(569, 41)
        Me.dgvNbBoards.Name = "dgvNbBoards"
        Me.dgvNbBoards.ReadOnly = True
        Me.dgvNbBoards.RowHeadersWidth = 25
        Me.dgvNbBoards.Size = New System.Drawing.Size(168, 149)
        Me.dgvNbBoards.TabIndex = 85
        '
        'colSetNb
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colSetNb.DefaultCellStyle = DataGridViewCellStyle5
        Me.colSetNb.HeaderText = "Set No."
        Me.colSetNb.Name = "colSetNb"
        Me.colSetNb.ReadOnly = True
        Me.colSetNb.Width = 50
        '
        'colNbBoards
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colNbBoards.DefaultCellStyle = DataGridViewCellStyle6
        Me.colNbBoards.HeaderText = "No. of Boards"
        Me.colNbBoards.Name = "colNbBoards"
        Me.colNbBoards.ReadOnly = True
        Me.colNbBoards.Width = 70
        '
        'PP_TraceabilityLinkDataGridView
        '
        Me.PP_TraceabilityLinkDataGridView.AllowUserToDeleteRows = False
        Me.PP_TraceabilityLinkDataGridView.AutoGenerateColumns = False
        Me.PP_TraceabilityLinkDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_TraceabilityLinkDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LinkDgvTraceabilityNumber, Me.LinkDgvSetNumber, Me.PcbaSerialNumber, Me.LinkedDate})
        Me.PP_TraceabilityLinkDataGridView.DataSource = Me.PP_TraceabilityLinkBindingSource
        Me.PP_TraceabilityLinkDataGridView.Location = New System.Drawing.Point(62, 244)
        Me.PP_TraceabilityLinkDataGridView.Name = "PP_TraceabilityLinkDataGridView"
        Me.PP_TraceabilityLinkDataGridView.ReadOnly = True
        Me.PP_TraceabilityLinkDataGridView.Size = New System.Drawing.Size(501, 149)
        Me.PP_TraceabilityLinkDataGridView.TabIndex = 95
        '
        'chkScanPcbaSlNb
        '
        Me.chkScanPcbaSlNb.AutoSize = True
        Me.chkScanPcbaSlNb.Location = New System.Drawing.Point(62, 221)
        Me.chkScanPcbaSlNb.Name = "chkScanPcbaSlNb"
        Me.chkScanPcbaSlNb.Size = New System.Drawing.Size(131, 17)
        Me.chkScanPcbaSlNb.TabIndex = 90
        Me.chkScanPcbaSlNb.Text = "Scan PCBA Serial No."
        Me.chkScanPcbaSlNb.UseVisualStyleBackColor = True
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(62, 170)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.Size = New System.Drawing.Size(501, 20)
        Me.txtScanStr.TabIndex = 80
        '
        'WorkOrderQtyTextBox
        '
        Me.WorkOrderQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "WorkOrderQty", True))
        Me.WorkOrderQtyTextBox.Location = New System.Drawing.Point(327, 121)
        Me.WorkOrderQtyTextBox.Name = "WorkOrderQtyTextBox"
        Me.WorkOrderQtyTextBox.ReadOnly = True
        Me.WorkOrderQtyTextBox.Size = New System.Drawing.Size(42, 20)
        Me.WorkOrderQtyTextBox.TabIndex = 65
        '
        'WorkOrderNumberMaskedTextBox
        '
        Me.WorkOrderNumberMaskedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberMaskedTextBox.Location = New System.Drawing.Point(128, 121)
        Me.WorkOrderNumberMaskedTextBox.Mask = ">LLL000000-00"
        Me.WorkOrderNumberMaskedTextBox.Name = "WorkOrderNumberMaskedTextBox"
        Me.WorkOrderNumberMaskedTextBox.ReadOnly = True
        Me.WorkOrderNumberMaskedTextBox.Size = New System.Drawing.Size(100, 20)
        Me.WorkOrderNumberMaskedTextBox.TabIndex = 60
        '
        'chkScanPanelNb
        '
        Me.chkScanPanelNb.AutoSize = True
        Me.chkScanPanelNb.Location = New System.Drawing.Point(230, 221)
        Me.chkScanPanelNb.Name = "chkScanPanelNb"
        Me.chkScanPanelNb.Size = New System.Drawing.Size(101, 17)
        Me.chkScanPanelNb.TabIndex = 101
        Me.chkScanPanelNb.Text = "Scan Panel No."
        Me.chkScanPanelNb.UseVisualStyleBackColor = True
        '
        'msgListBox
        '
        Me.msgListBox.FormattingEnabled = True
        Me.msgListBox.Location = New System.Drawing.Point(12, 414)
        Me.msgListBox.Name = "msgListBox"
        Me.msgListBox.Size = New System.Drawing.Size(725, 95)
        Me.msgListBox.TabIndex = 103
        '
        'LabelLinkedQty
        '
        Me.LabelLinkedQty.AutoSize = True
        Me.LabelLinkedQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelLinkedQty.ForeColor = System.Drawing.Color.Red
        Me.LabelLinkedQty.Location = New System.Drawing.Point(373, 222)
        Me.LabelLinkedQty.Name = "LabelLinkedQty"
        Me.LabelLinkedQty.Size = New System.Drawing.Size(26, 13)
        Me.LabelLinkedQty.TabIndex = 104
        Me.LabelLinkedQty.Text = "Qty"
        '
        'txtTraceNbFilter
        '
        Me.txtTraceNbFilter.BackColor = System.Drawing.SystemColors.Window
        Me.txtTraceNbFilter.Location = New System.Drawing.Point(412, 4)
        Me.txtTraceNbFilter.Name = "txtTraceNbFilter"
        Me.txtTraceNbFilter.Size = New System.Drawing.Size(109, 20)
        Me.txtTraceNbFilter.TabIndex = 310
        Me.txtTraceNbFilter.TabStop = False
        '
        'PP_RunBindingSource
        '
        Me.PP_RunBindingSource.DataMember = "PP_Run"
        Me.PP_RunBindingSource.DataSource = Me.DataSetPp
        '
        'DataSetPp
        '
        Me.DataSetPp.DataSetName = "DataSetPp"
        Me.DataSetPp.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PP_TraceabilityLinkBindingSource
        '
        Me.PP_TraceabilityLinkBindingSource.DataMember = "PP_TraceabilityLink"
        Me.PP_TraceabilityLinkBindingSource.DataSource = Me.DataSetPp
        '
        'PP_RunTableAdapter
        '
        Me.PP_RunTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.PP_BomItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_BomTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunTableAdapter = Me.PP_RunTableAdapter
        Me.TableAdapterManager.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PP_TraceabilityLinkTableAdapter
        '
        Me.PP_TraceabilityLinkTableAdapter.ClearBeforeFill = True
        '
        'LinkDgvTraceabilityNumber
        '
        Me.LinkDgvTraceabilityNumber.DataPropertyName = "TraceabilityNumber"
        Me.LinkDgvTraceabilityNumber.HeaderText = "Traceability No."
        Me.LinkDgvTraceabilityNumber.Name = "LinkDgvTraceabilityNumber"
        Me.LinkDgvTraceabilityNumber.ReadOnly = True
        Me.LinkDgvTraceabilityNumber.Width = 80
        '
        'LinkDgvSetNumber
        '
        Me.LinkDgvSetNumber.DataPropertyName = "SetNumber"
        Me.LinkDgvSetNumber.HeaderText = "Set No."
        Me.LinkDgvSetNumber.Name = "LinkDgvSetNumber"
        Me.LinkDgvSetNumber.ReadOnly = True
        Me.LinkDgvSetNumber.Width = 60
        '
        'PcbaSerialNumber
        '
        Me.PcbaSerialNumber.DataPropertyName = "PcbaSerialNumber"
        Me.PcbaSerialNumber.HeaderText = "PCBA Serial No."
        Me.PcbaSerialNumber.Name = "PcbaSerialNumber"
        Me.PcbaSerialNumber.ReadOnly = True
        Me.PcbaSerialNumber.Width = 150
        '
        'LinkedDate
        '
        Me.LinkedDate.DataPropertyName = "LinkedDate"
        Me.LinkedDate.HeaderText = "Linked Date"
        Me.LinkedDate.Name = "LinkedDate"
        Me.LinkedDate.ReadOnly = True
        Me.LinkedDate.Width = 140
        '
        'FrmPpRunSerialNbLink
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(751, 521)
        Me.Controls.Add(Label3)
        Me.Controls.Add(Me.txtTraceNbFilter)
        Me.Controls.Add(Me.LabelLinkedQty)
        Me.Controls.Add(Me.msgListBox)
        Me.Controls.Add(Me.chkScanPanelNb)
        Me.Controls.Add(Me.WorkOrderNumberMaskedTextBox)
        Me.Controls.Add(WorkOrderQtyLabel)
        Me.Controls.Add(Me.WorkOrderQtyTextBox)
        Me.Controls.Add(WorkOrderNumberLabel)
        Me.Controls.Add(Label2)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Me.chkScanPcbaSlNb)
        Me.Controls.Add(Me.PP_TraceabilityLinkDataGridView)
        Me.Controls.Add(Me.dgvNbBoards)
        Me.Controls.Add(RunIDLabel)
        Me.Controls.Add(Me.RunIDTextBox)
        Me.Controls.Add(TraceabilityNumberLabel)
        Me.Controls.Add(Me.TraceabilityNumberTextBox)
        Me.Controls.Add(RunDateLabel)
        Me.Controls.Add(Me.RunDateTextBox)
        Me.Controls.Add(BomProductNameLabel)
        Me.Controls.Add(Me.BomProductNameTextBox)
        Me.Controls.Add(PcbaPartNumberLabel)
        Me.Controls.Add(Me.PcbaPartNumberTextBox)
        Me.Controls.Add(PcbPartNumberLabel)
        Me.Controls.Add(Me.PcbPartNumberTextBox)
        Me.Controls.Add(RevisionNumberLabel)
        Me.Controls.Add(Me.RevisionNumberTextBox)
        Me.Controls.Add(SmtLineLabel)
        Me.Controls.Add(Me.SmtLineTextBox)
        Me.Controls.Add(Me.PP_RunBindingNavigator)
        Me.Name = "FrmPpRunSerialNbLink"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SMT Traceability (Serial Number Link)"
        CType(Me.PP_RunBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PP_RunBindingNavigator.ResumeLayout(False)
        Me.PP_RunBindingNavigator.PerformLayout()
        CType(Me.dgvNbBoards, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_TraceabilityLinkDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_TraceabilityLinkBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPp As SigmaEms.DataSetPp
    Friend WithEvents PP_RunBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PP_RunTableAdapter As SigmaEms.DataSetPpTableAdapters.PP_RunTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents PP_RunBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents PP_RunBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents RunIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TraceabilityNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RunDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BomProductNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PcbaPartNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PcbPartNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RevisionNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SmtLineTextBox As System.Windows.Forms.TextBox
    Friend WithEvents dgvNbBoards As System.Windows.Forms.DataGridView
    Friend WithEvents colSetNb As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNbBoards As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PP_TraceabilityLinkBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PP_TraceabilityLinkTableAdapter As SigmaEms.DataSetPpTableAdapters.PP_TraceabilityLinkTableAdapter
    Friend WithEvents PP_TraceabilityLinkDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents chkScanPcbaSlNb As System.Windows.Forms.CheckBox
    Friend WithEvents txtScanStr As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderQtyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderNumberMaskedTextBox As System.Windows.Forms.MaskedTextBox
    Friend WithEvents chkScanPanelNb As System.Windows.Forms.CheckBox
    Friend WithEvents msgListBox As System.Windows.Forms.ListBox
    Friend WithEvents LabelLinkedQty As System.Windows.Forms.Label
    Friend WithEvents txtTraceNbFilter As System.Windows.Forms.TextBox
    Friend WithEvents LinkDgvTraceabilityNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LinkDgvSetNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PcbaSerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LinkedDate As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
