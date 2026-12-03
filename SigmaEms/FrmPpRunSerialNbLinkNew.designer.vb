<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPpRunSerialNbLinkNew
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
        Me.components = New System.ComponentModel.Container()
        Dim WorkOrderQtyLabel As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim RunIDLabel As System.Windows.Forms.Label
        Dim TraceabilityNumberLabel As System.Windows.Forms.Label
        Dim RunDateLabel As System.Windows.Forms.Label
        Dim BomProductNameLabel As System.Windows.Forms.Label
        Dim PcbaPartNumberLabel As System.Windows.Forms.Label
        Dim PcbPartNumberLabel As System.Windows.Forms.Label
        Dim RevisionNumberLabel As System.Windows.Forms.Label
        Dim SmtLineLabel As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim Label4 As System.Windows.Forms.Label
        Dim Label5 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPpRunSerialNbLinkNew))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.WorkOrderNumberMaskedTextBox = New System.Windows.Forms.MaskedTextBox()
        Me.PP_RunBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPp = New SigmaEms.DataSetPp()
        Me.WorkOrderQtyTextBox = New System.Windows.Forms.TextBox()
        Me.RunIDTextBox = New System.Windows.Forms.TextBox()
        Me.TraceabilityNumberTextBox = New System.Windows.Forms.TextBox()
        Me.RunDateTextBox = New System.Windows.Forms.TextBox()
        Me.BomProductNameTextBox = New System.Windows.Forms.TextBox()
        Me.PcbaPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.PcbPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.RevisionNumberTextBox = New System.Windows.Forms.TextBox()
        Me.SmtLineTextBox = New System.Windows.Forms.TextBox()
        Me.txtTraceNbFilter = New System.Windows.Forms.TextBox()
        Me.LabelLinkedQty = New System.Windows.Forms.Label()
        Me.msgListBox = New System.Windows.Forms.ListBox()
        Me.chkScanPanelNb = New System.Windows.Forms.CheckBox()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.chkScanPcbaSlNb = New System.Windows.Forms.CheckBox()
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LinkDgvTraceabilityNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PcbaSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LinkDgvOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LinkedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PP_TraceabilityLinkNewSerialNbsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_RunTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_RunTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.PP_TraceabilityLinkNewSerialNbsTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_TraceabilityLinkNewSerialNbsTableAdapter()
        Me.ExceedComponentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ExceedComponentsTableAdapter = New SigmaEms.DataSetPpTableAdapters.ExceedComponentsTableAdapter()
        Me.ExceedComponentsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FeederPosition = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CanDoQTY = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Lblexceedqty = New System.Windows.Forms.Label()
        Me.txtBoardRemarks = New System.Windows.Forms.TextBox()
        Me.btnconnect = New System.Windows.Forms.Button()
        Me.txtPort = New System.Windows.Forms.TextBox()
        Me.txtIP = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        WorkOrderQtyLabel = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        RunIDLabel = New System.Windows.Forms.Label()
        TraceabilityNumberLabel = New System.Windows.Forms.Label()
        RunDateLabel = New System.Windows.Forms.Label()
        BomProductNameLabel = New System.Windows.Forms.Label()
        PcbaPartNumberLabel = New System.Windows.Forms.Label()
        PcbPartNumberLabel = New System.Windows.Forms.Label()
        RevisionNumberLabel = New System.Windows.Forms.Label()
        SmtLineLabel = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        CType(Me.PP_RunBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PP_RunBindingNavigator.SuspendLayout()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_TraceabilityLinkNewSerialNbsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_TraceabilityLinkNewSerialNbsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExceedComponentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExceedComponentsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WorkOrderQtyLabel
        '
        WorkOrderQtyLabel.AutoSize = True
        WorkOrderQtyLabel.Location = New System.Drawing.Point(301, 353)
        WorkOrderQtyLabel.Name = "WorkOrderQtyLabel"
        WorkOrderQtyLabel.Size = New System.Drawing.Size(84, 13)
        WorkOrderQtyLabel.TabIndex = 87
        WorkOrderQtyLabel.Text = "Work Order Qty:"
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(15, 379)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 86
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'RunIDLabel
        '
        RunIDLabel.AutoSize = True
        RunIDLabel.Location = New System.Drawing.Point(170, 301)
        RunIDLabel.Name = "RunIDLabel"
        RunIDLabel.Size = New System.Drawing.Size(44, 13)
        RunIDLabel.TabIndex = 71
        RunIDLabel.Text = "Run ID:"
        '
        'TraceabilityNumberLabel
        '
        TraceabilityNumberLabel.AutoSize = True
        TraceabilityNumberLabel.Location = New System.Drawing.Point(17, 74)
        TraceabilityNumberLabel.Name = "TraceabilityNumberLabel"
        TraceabilityNumberLabel.Size = New System.Drawing.Size(104, 13)
        TraceabilityNumberLabel.TabIndex = 73
        TraceabilityNumberLabel.Text = "Traceability Number:"
        '
        'RunDateLabel
        '
        RunDateLabel.AutoSize = True
        RunDateLabel.Location = New System.Drawing.Point(15, 327)
        RunDateLabel.Name = "RunDateLabel"
        RunDateLabel.Size = New System.Drawing.Size(56, 13)
        RunDateLabel.TabIndex = 75
        RunDateLabel.Text = "Run Date:"
        '
        'BomProductNameLabel
        '
        BomProductNameLabel.AutoSize = True
        BomProductNameLabel.Location = New System.Drawing.Point(15, 353)
        BomProductNameLabel.Name = "BomProductNameLabel"
        BomProductNameLabel.Size = New System.Drawing.Size(78, 13)
        BomProductNameLabel.TabIndex = 77
        BomProductNameLabel.Text = "Product Name:"
        '
        'PcbaPartNumberLabel
        '
        PcbaPartNumberLabel.AutoSize = True
        PcbaPartNumberLabel.Location = New System.Drawing.Point(15, 301)
        PcbaPartNumberLabel.Name = "PcbaPartNumberLabel"
        PcbaPartNumberLabel.Size = New System.Drawing.Size(100, 13)
        PcbaPartNumberLabel.TabIndex = 79
        PcbaPartNumberLabel.Text = "PCBA Part Number:"
        '
        'PcbPartNumberLabel
        '
        PcbPartNumberLabel.AutoSize = True
        PcbPartNumberLabel.Location = New System.Drawing.Point(301, 301)
        PcbPartNumberLabel.Name = "PcbPartNumberLabel"
        PcbPartNumberLabel.Size = New System.Drawing.Size(93, 13)
        PcbPartNumberLabel.TabIndex = 81
        PcbPartNumberLabel.Text = "PCB Part Number:"
        '
        'RevisionNumberLabel
        '
        RevisionNumberLabel.AutoSize = True
        RevisionNumberLabel.Location = New System.Drawing.Point(301, 327)
        RevisionNumberLabel.Name = "RevisionNumberLabel"
        RevisionNumberLabel.Size = New System.Drawing.Size(91, 13)
        RevisionNumberLabel.TabIndex = 83
        RevisionNumberLabel.Text = "Revision Number:"
        '
        'SmtLineLabel
        '
        SmtLineLabel.AutoSize = True
        SmtLineLabel.Location = New System.Drawing.Point(36, 108)
        SmtLineLabel.Name = "SmtLineLabel"
        SmtLineLabel.Size = New System.Drawing.Size(56, 13)
        SmtLineLabel.TabIndex = 85
        SmtLineLabel.Text = "SMT Line:"
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(299, 8)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(106, 13)
        Label3.TabIndex = 314
        Label3.Text = "Filter Traceability No."
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(35, 158)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(32, 13)
        Label2.TabIndex = 315
        Label2.Text = "Scan"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(18, 213)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(49, 13)
        Label1.TabIndex = 324
        Label1.Text = "Remarks"
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(599, 39)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(60, 13)
        Label4.TabIndex = 332
        Label4.Text = "Scanner IP"
        '
        'Label5
        '
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(705, 39)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(26, 13)
        Label5.TabIndex = 333
        Label5.Text = "Port"
        '
        'PP_RunBindingNavigator
        '
        Me.PP_RunBindingNavigator.AddNewItem = Nothing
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
        Me.PP_RunBindingNavigator.Size = New System.Drawing.Size(1184, 25)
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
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
        'WorkOrderNumberMaskedTextBox
        '
        Me.WorkOrderNumberMaskedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberMaskedTextBox.Location = New System.Drawing.Point(122, 376)
        Me.WorkOrderNumberMaskedTextBox.Mask = ">AAAAAAAAA-00"
        Me.WorkOrderNumberMaskedTextBox.Name = "WorkOrderNumberMaskedTextBox"
        Me.WorkOrderNumberMaskedTextBox.ReadOnly = True
        Me.WorkOrderNumberMaskedTextBox.Size = New System.Drawing.Size(100, 20)
        Me.WorkOrderNumberMaskedTextBox.TabIndex = 88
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
        'WorkOrderQtyTextBox
        '
        Me.WorkOrderQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "WorkOrderQty", True))
        Me.WorkOrderQtyTextBox.Location = New System.Drawing.Point(407, 350)
        Me.WorkOrderQtyTextBox.Name = "WorkOrderQtyTextBox"
        Me.WorkOrderQtyTextBox.ReadOnly = True
        Me.WorkOrderQtyTextBox.Size = New System.Drawing.Size(42, 20)
        Me.WorkOrderQtyTextBox.TabIndex = 89
        '
        'RunIDTextBox
        '
        Me.RunIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "RunID", True))
        Me.RunIDTextBox.Location = New System.Drawing.Point(220, 298)
        Me.RunIDTextBox.Name = "RunIDTextBox"
        Me.RunIDTextBox.Size = New System.Drawing.Size(47, 20)
        Me.RunIDTextBox.TabIndex = 72
        '
        'TraceabilityNumberTextBox
        '
        Me.TraceabilityNumberTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TraceabilityNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "TraceabilityNumber", True))
        Me.TraceabilityNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TraceabilityNumberTextBox.Location = New System.Drawing.Point(129, 67)
        Me.TraceabilityNumberTextBox.Name = "TraceabilityNumberTextBox"
        Me.TraceabilityNumberTextBox.ReadOnly = True
        Me.TraceabilityNumberTextBox.Size = New System.Drawing.Size(467, 28)
        Me.TraceabilityNumberTextBox.TabIndex = 74
        '
        'RunDateTextBox
        '
        Me.RunDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "RunDate", True))
        Me.RunDateTextBox.Location = New System.Drawing.Point(121, 324)
        Me.RunDateTextBox.Name = "RunDateTextBox"
        Me.RunDateTextBox.ReadOnly = True
        Me.RunDateTextBox.Size = New System.Drawing.Size(130, 20)
        Me.RunDateTextBox.TabIndex = 76
        '
        'BomProductNameTextBox
        '
        Me.BomProductNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "BomProductName", True))
        Me.BomProductNameTextBox.Location = New System.Drawing.Point(121, 350)
        Me.BomProductNameTextBox.Name = "BomProductNameTextBox"
        Me.BomProductNameTextBox.ReadOnly = True
        Me.BomProductNameTextBox.Size = New System.Drawing.Size(151, 20)
        Me.BomProductNameTextBox.TabIndex = 78
        '
        'PcbaPartNumberTextBox
        '
        Me.PcbaPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "PcbaPartNumber", True))
        Me.PcbaPartNumberTextBox.Location = New System.Drawing.Point(121, 298)
        Me.PcbaPartNumberTextBox.Name = "PcbaPartNumberTextBox"
        Me.PcbaPartNumberTextBox.ReadOnly = True
        Me.PcbaPartNumberTextBox.Size = New System.Drawing.Size(151, 20)
        Me.PcbaPartNumberTextBox.TabIndex = 80
        '
        'PcbPartNumberTextBox
        '
        Me.PcbPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "PcbPartNumber", True))
        Me.PcbPartNumberTextBox.Location = New System.Drawing.Point(407, 298)
        Me.PcbPartNumberTextBox.Name = "PcbPartNumberTextBox"
        Me.PcbPartNumberTextBox.ReadOnly = True
        Me.PcbPartNumberTextBox.Size = New System.Drawing.Size(151, 20)
        Me.PcbPartNumberTextBox.TabIndex = 82
        '
        'RevisionNumberTextBox
        '
        Me.RevisionNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "RevisionNumber", True))
        Me.RevisionNumberTextBox.Location = New System.Drawing.Point(407, 324)
        Me.RevisionNumberTextBox.Name = "RevisionNumberTextBox"
        Me.RevisionNumberTextBox.ReadOnly = True
        Me.RevisionNumberTextBox.Size = New System.Drawing.Size(45, 20)
        Me.RevisionNumberTextBox.TabIndex = 84
        '
        'SmtLineTextBox
        '
        Me.SmtLineTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SmtLineTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "SmtLine", True))
        Me.SmtLineTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SmtLineTextBox.Location = New System.Drawing.Point(127, 101)
        Me.SmtLineTextBox.Name = "SmtLineTextBox"
        Me.SmtLineTextBox.ReadOnly = True
        Me.SmtLineTextBox.Size = New System.Drawing.Size(278, 28)
        Me.SmtLineTextBox.TabIndex = 90
        '
        'txtTraceNbFilter
        '
        Me.txtTraceNbFilter.BackColor = System.Drawing.SystemColors.Window
        Me.txtTraceNbFilter.Location = New System.Drawing.Point(411, 5)
        Me.txtTraceNbFilter.Name = "txtTraceNbFilter"
        Me.txtTraceNbFilter.Size = New System.Drawing.Size(109, 20)
        Me.txtTraceNbFilter.TabIndex = 313
        Me.txtTraceNbFilter.TabStop = False
        '
        'LabelLinkedQty
        '
        Me.LabelLinkedQty.AutoSize = True
        Me.LabelLinkedQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelLinkedQty.ForeColor = System.Drawing.Color.Navy
        Me.LabelLinkedQty.Location = New System.Drawing.Point(1039, 46)
        Me.LabelLinkedQty.Name = "LabelLinkedQty"
        Me.LabelLinkedQty.Size = New System.Drawing.Size(52, 29)
        Me.LabelLinkedQty.TabIndex = 320
        Me.LabelLinkedQty.Text = "Qty"
        '
        'msgListBox
        '
        Me.msgListBox.FormattingEnabled = True
        Me.msgListBox.Location = New System.Drawing.Point(12, 604)
        Me.msgListBox.Name = "msgListBox"
        Me.msgListBox.Size = New System.Drawing.Size(1160, 69)
        Me.msgListBox.TabIndex = 319
        '
        'chkScanPanelNb
        '
        Me.chkScanPanelNb.AutoSize = True
        Me.chkScanPanelNb.Location = New System.Drawing.Point(261, 181)
        Me.chkScanPanelNb.Name = "chkScanPanelNb"
        Me.chkScanPanelNb.Size = New System.Drawing.Size(101, 17)
        Me.chkScanPanelNb.TabIndex = 318
        Me.chkScanPanelNb.Text = "Scan Panel No."
        Me.chkScanPanelNb.UseVisualStyleBackColor = True
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(80, 155)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.Size = New System.Drawing.Size(501, 20)
        Me.txtScanStr.TabIndex = 316
        '
        'chkScanPcbaSlNb
        '
        Me.chkScanPcbaSlNb.AutoSize = True
        Me.chkScanPcbaSlNb.Location = New System.Drawing.Point(93, 181)
        Me.chkScanPcbaSlNb.Name = "chkScanPcbaSlNb"
        Me.chkScanPcbaSlNb.Size = New System.Drawing.Size(131, 17)
        Me.chkScanPcbaSlNb.TabIndex = 317
        Me.chkScanPcbaSlNb.Text = "Scan PCBA Serial No."
        Me.chkScanPcbaSlNb.UseVisualStyleBackColor = True
        '
        'PP_TraceabilityLinkNewSerialNbsDataGridView
        '
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.AllowUserToDeleteRows = False
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.AutoGenerateColumns = False
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.LinkDgvTraceabilityNumber, Me.PcbaSerialNumber, Me.LinkDgvOperator, Me.LinkedDate})
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.DataSource = Me.PP_TraceabilityLinkNewSerialNbsBindingSource
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.Location = New System.Drawing.Point(602, 80)
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.Name = "PP_TraceabilityLinkNewSerialNbsDataGridView"
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.ReadOnly = True
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.Size = New System.Drawing.Size(570, 340)
        Me.PP_TraceabilityLinkNewSerialNbsDataGridView.TabIndex = 321
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "TraceID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "TraceID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'LinkDgvTraceabilityNumber
        '
        Me.LinkDgvTraceabilityNumber.DataPropertyName = "TraceabilityNumber"
        Me.LinkDgvTraceabilityNumber.HeaderText = "Traceability No."
        Me.LinkDgvTraceabilityNumber.Name = "LinkDgvTraceabilityNumber"
        Me.LinkDgvTraceabilityNumber.ReadOnly = True
        '
        'PcbaSerialNumber
        '
        Me.PcbaSerialNumber.DataPropertyName = "PcbaSerialNumber"
        Me.PcbaSerialNumber.HeaderText = "PCBA Serial No."
        Me.PcbaSerialNumber.Name = "PcbaSerialNumber"
        Me.PcbaSerialNumber.ReadOnly = True
        '
        'LinkDgvOperator
        '
        Me.LinkDgvOperator.DataPropertyName = "Operator"
        Me.LinkDgvOperator.HeaderText = "Operator"
        Me.LinkDgvOperator.Name = "LinkDgvOperator"
        Me.LinkDgvOperator.ReadOnly = True
        '
        'LinkedDate
        '
        Me.LinkedDate.DataPropertyName = "LinkedDate"
        Me.LinkedDate.HeaderText = "Linked Date"
        Me.LinkedDate.Name = "LinkedDate"
        Me.LinkedDate.ReadOnly = True
        '
        'PP_TraceabilityLinkNewSerialNbsBindingSource
        '
        Me.PP_TraceabilityLinkNewSerialNbsBindingSource.DataMember = "PP_TraceabilityLinkNewSerialNbs"
        Me.PP_TraceabilityLinkNewSerialNbsBindingSource.DataSource = Me.DataSetPp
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
        Me.TableAdapterManager.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PP_Run_MSL_TrackingTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunItems_AdvanceTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunTableAdapter = Me.PP_RunTableAdapter
        Me.TableAdapterManager.PP_TraceabilityLinkNewSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkNewTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PP_TraceabilityLinkNewSerialNbsTableAdapter
        '
        Me.PP_TraceabilityLinkNewSerialNbsTableAdapter.ClearBeforeFill = True
        '
        'ExceedComponentsBindingSource
        '
        Me.ExceedComponentsBindingSource.DataMember = "ExceedComponents"
        Me.ExceedComponentsBindingSource.DataSource = Me.DataSetPp
        '
        'ExceedComponentsTableAdapter
        '
        Me.ExceedComponentsTableAdapter.ClearBeforeFill = True
        '
        'ExceedComponentsDataGridView
        '
        Me.ExceedComponentsDataGridView.AllowUserToAddRows = False
        Me.ExceedComponentsDataGridView.AllowUserToDeleteRows = False
        Me.ExceedComponentsDataGridView.AutoGenerateColumns = False
        Me.ExceedComponentsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.ExceedComponentsDataGridView.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ExceedComponentsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ExceedComponentsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn4, Me.FeederPosition, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn9, Me.CanDoQTY})
        Me.ExceedComponentsDataGridView.DataSource = Me.ExceedComponentsBindingSource
        Me.ExceedComponentsDataGridView.Location = New System.Drawing.Point(12, 443)
        Me.ExceedComponentsDataGridView.Name = "ExceedComponentsDataGridView"
        Me.ExceedComponentsDataGridView.ReadOnly = True
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExceedComponentsDataGridView.RowsDefaultCellStyle = DataGridViewCellStyle1
        Me.ExceedComponentsDataGridView.Size = New System.Drawing.Size(1160, 155)
        Me.ExceedComponentsDataGridView.TabIndex = 322
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ComponentPartNumber"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Component Part Number"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'FeederPosition
        '
        Me.FeederPosition.DataPropertyName = "FeederPosition"
        Me.FeederPosition.HeaderText = "Feeder Position"
        Me.FeederPosition.Name = "FeederPosition"
        Me.FeederPosition.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "QtyPerBoard"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Qty Per Board"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "BalanceQty"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Balance Qty"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'CanDoQTY
        '
        Me.CanDoQTY.DataPropertyName = "Can Do QTY"
        Me.CanDoQTY.HeaderText = "Can Do QTY"
        Me.CanDoQTY.Name = "CanDoQTY"
        Me.CanDoQTY.ReadOnly = True
        '
        'Lblexceedqty
        '
        Me.Lblexceedqty.AutoSize = True
        Me.Lblexceedqty.BackColor = System.Drawing.SystemColors.Info
        Me.Lblexceedqty.Font = New System.Drawing.Font("Modern No. 20", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lblexceedqty.Location = New System.Drawing.Point(12, 423)
        Me.Lblexceedqty.Name = "Lblexceedqty"
        Me.Lblexceedqty.Size = New System.Drawing.Size(466, 17)
        Me.Lblexceedqty.TabIndex = 323
        Me.Lblexceedqty.Text = "Exceeding Quantity of Loaded Component Details (less than 10%)"
        '
        'txtBoardRemarks
        '
        Me.txtBoardRemarks.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.txtBoardRemarks.Location = New System.Drawing.Point(80, 210)
        Me.txtBoardRemarks.MaxLength = 100
        Me.txtBoardRemarks.Multiline = True
        Me.txtBoardRemarks.Name = "txtBoardRemarks"
        Me.txtBoardRemarks.Size = New System.Drawing.Size(501, 62)
        Me.txtBoardRemarks.TabIndex = 325
        '
        'btnconnect
        '
        Me.btnconnect.Location = New System.Drawing.Point(814, 53)
        Me.btnconnect.Name = "btnconnect"
        Me.btnconnect.Size = New System.Drawing.Size(75, 23)
        Me.btnconnect.TabIndex = 331
        Me.btnconnect.Text = "Connect"
        Me.btnconnect.UseVisualStyleBackColor = True
        '
        'txtPort
        '
        Me.txtPort.Location = New System.Drawing.Point(708, 55)
        Me.txtPort.Name = "txtPort"
        Me.txtPort.Size = New System.Drawing.Size(100, 20)
        Me.txtPort.TabIndex = 330
        Me.txtPort.Text = "9004"
        '
        'txtIP
        '
        Me.txtIP.Location = New System.Drawing.Point(602, 55)
        Me.txtIP.Name = "txtIP"
        Me.txtIP.Size = New System.Drawing.Size(100, 20)
        Me.txtIP.TabIndex = 329
        Me.txtIP.Text = "192.168.100.10"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Navy
        Me.Label6.Location = New System.Drawing.Point(599, 423)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(27, 15)
        Me.Label6.TabIndex = 334
        Me.Label6.Text = "Qty"
        '
        'FrmPpRunSerialNbLinkNew
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1184, 681)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Label5)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Me.btnconnect)
        Me.Controls.Add(Me.txtPort)
        Me.Controls.Add(Me.txtIP)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.txtBoardRemarks)
        Me.Controls.Add(Me.Lblexceedqty)
        Me.Controls.Add(Me.ExceedComponentsDataGridView)
        Me.Controls.Add(Me.PP_TraceabilityLinkNewSerialNbsDataGridView)
        Me.Controls.Add(Me.LabelLinkedQty)
        Me.Controls.Add(Me.msgListBox)
        Me.Controls.Add(Me.chkScanPanelNb)
        Me.Controls.Add(Label2)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Me.chkScanPcbaSlNb)
        Me.Controls.Add(Label3)
        Me.Controls.Add(Me.txtTraceNbFilter)
        Me.Controls.Add(Me.WorkOrderNumberMaskedTextBox)
        Me.Controls.Add(WorkOrderQtyLabel)
        Me.Controls.Add(Me.WorkOrderQtyTextBox)
        Me.Controls.Add(WorkOrderNumberLabel)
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
        Me.Controls.Add(RunIDLabel)
        Me.Controls.Add(Me.RunIDTextBox)
        Me.Name = "FrmPpRunSerialNbLinkNew"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SMT Traceability (Serial Number Link)"
        CType(Me.PP_RunBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PP_RunBindingNavigator.ResumeLayout(False)
        Me.PP_RunBindingNavigator.PerformLayout()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_TraceabilityLinkNewSerialNbsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_TraceabilityLinkNewSerialNbsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExceedComponentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExceedComponentsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPp As DataSetPp
    Friend WithEvents PP_RunBindingSource As BindingSource
    Friend WithEvents PP_RunTableAdapter As DataSetPpTableAdapters.PP_RunTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents PP_RunBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents PP_RunBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents WorkOrderNumberMaskedTextBox As MaskedTextBox
    Friend WithEvents WorkOrderQtyTextBox As TextBox
    Friend WithEvents RunIDTextBox As TextBox
    Friend WithEvents TraceabilityNumberTextBox As TextBox
    Friend WithEvents RunDateTextBox As TextBox
    Friend WithEvents BomProductNameTextBox As TextBox
    Friend WithEvents PcbaPartNumberTextBox As TextBox
    Friend WithEvents PcbPartNumberTextBox As TextBox
    Friend WithEvents RevisionNumberTextBox As TextBox
    Friend WithEvents SmtLineTextBox As TextBox
    Friend WithEvents txtTraceNbFilter As TextBox
    Friend WithEvents LabelLinkedQty As Label
    Friend WithEvents msgListBox As ListBox
    Friend WithEvents chkScanPanelNb As CheckBox
    Friend WithEvents txtScanStr As TextBox
    Friend WithEvents chkScanPcbaSlNb As CheckBox
    Friend WithEvents PP_TraceabilityLinkNewSerialNbsBindingSource As BindingSource
    Friend WithEvents PP_TraceabilityLinkNewSerialNbsTableAdapter As DataSetPpTableAdapters.PP_TraceabilityLinkNewSerialNbsTableAdapter
    Friend WithEvents PP_TraceabilityLinkNewSerialNbsDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents LinkDgvTraceabilityNumber As DataGridViewTextBoxColumn
    Friend WithEvents PcbaSerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents LinkDgvOperator As DataGridViewTextBoxColumn
    Friend WithEvents LinkedDate As DataGridViewTextBoxColumn
    Friend WithEvents ExceedComponentsBindingSource As BindingSource
    Friend WithEvents ExceedComponentsTableAdapter As DataSetPpTableAdapters.ExceedComponentsTableAdapter
    Friend WithEvents ExceedComponentsDataGridView As DataGridView
    Friend WithEvents Lblexceedqty As Label
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents txtBoardRemarks As TextBox
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents FeederPosition As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents CanDoQTY As DataGridViewTextBoxColumn
    Friend WithEvents btnconnect As Button
    Friend WithEvents txtPort As TextBox
    Friend WithEvents txtIP As TextBox
    Friend WithEvents Label6 As Label
End Class
