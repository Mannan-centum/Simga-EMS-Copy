<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPpRun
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
        Dim RunIDLabel As System.Windows.Forms.Label
        Dim TraceabilityNumberLabel As System.Windows.Forms.Label
        Dim RunDateLabel As System.Windows.Forms.Label
        Dim BomProductNameLabel As System.Windows.Forms.Label
        Dim PcbaPartNumberLabel As System.Windows.Forms.Label
        Dim PcbPartNumberLabel As System.Windows.Forms.Label
        Dim RevisionNumberLabel As System.Windows.Forms.Label
        Dim SmtLineLabel As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim WorkOrderQtyLabel As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim Label4 As System.Windows.Forms.Label
        Dim Label5 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPpRun))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.PP_RunBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.PP_RunBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPp = New SigmaEms.DataSetPp()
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
        Me.PP_RunTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_RunTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.cmbPrdList = New System.Windows.Forms.ComboBox()
        Me.BomPrdNameListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BomPrdNameListTableAdapter = New SigmaEms.DataSetPpTableAdapters.BomPrdNameListTableAdapter()
        Me.btnNewRun = New System.Windows.Forms.Button()
        Me.PP_RunItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_RunItemsTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_RunItemsTableAdapter()
        Me.PP_RunItemsDataGridView = New System.Windows.Forms.DataGridView()
        Me.btnChangeReels = New System.Windows.Forms.Button()
        Me.PP_TraceabilityLinkBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_TraceabilityLinkTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_TraceabilityLinkTableAdapter()
        Me.PP_TraceabilityLinkDataGridView = New System.Windows.Forms.DataGridView()
        Me.LinkDgvTraceabilityNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LinkDgvSetNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PcbaSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.chkScanPcbaSlNb = New System.Windows.Forms.CheckBox()
        Me.LinkLabelPreviewLoadingList = New System.Windows.Forms.LinkLabel()
        Me.LinkLabelTraceabilityReport = New System.Windows.Forms.LinkLabel()
        Me.WorkOrderQtyTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderNumberMaskedTextBox = New System.Windows.Forms.MaskedTextBox()
        Me.chkScanPanelNb = New System.Windows.Forms.CheckBox()
        Me.msgListBox = New System.Windows.Forms.ListBox()
        Me.LabelLinkedQty = New System.Windows.Forms.Label()
        Me.txtTraceNbFilter = New System.Windows.Forms.TextBox()
        Me.btnLoadingVerify = New System.Windows.Forms.Button()
        Me.RemarksTextBox = New System.Windows.Forms.TextBox()
        Me.LinkLabelKitIssueRpt = New System.Windows.Forms.LinkLabel()
        Me.txtPrdFilter = New System.Windows.Forms.TextBox()
        Me.btnDeleteTrace = New System.Windows.Forms.Button()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.SelectForReelChange = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ReelChanged = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.SetNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ChangedSetNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FeederPosition = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyPerBoard = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NominalValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MeasurementUnit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PercentageTolerance = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IgaReceiptNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SupplierLotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ManufacturerPartNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ManufacturerDateCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BodyMark = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MSLHours = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoadedQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BalanceQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScannedByOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScanDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VerifiedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StorageLocation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        RunIDLabel = New System.Windows.Forms.Label()
        TraceabilityNumberLabel = New System.Windows.Forms.Label()
        RunDateLabel = New System.Windows.Forms.Label()
        BomProductNameLabel = New System.Windows.Forms.Label()
        PcbaPartNumberLabel = New System.Windows.Forms.Label()
        PcbPartNumberLabel = New System.Windows.Forms.Label()
        RevisionNumberLabel = New System.Windows.Forms.Label()
        SmtLineLabel = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        WorkOrderQtyLabel = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        CType(Me.PP_RunBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PP_RunBindingNavigator.SuspendLayout()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BomPrdNameListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_RunItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_RunItemsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_TraceabilityLinkBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_TraceabilityLinkDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RunIDLabel
        '
        RunIDLabel.AutoSize = True
        RunIDLabel.Location = New System.Drawing.Point(595, 199)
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
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(581, 25)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(77, 13)
        Label1.TabIndex = 24
        Label1.Text = "Select Product"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(289, 166)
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
        'Label4
        '
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(494, 124)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(52, 13)
        Label4.TabIndex = 314
        Label4.Text = "Remarks:"
        '
        'Label5
        '
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(665, 72)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(82, 13)
        Label5.TabIndex = 318
        Label5.Text = "Work Order No."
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
        Me.PP_RunBindingNavigator.Size = New System.Drawing.Size(1276, 25)
        Me.PP_RunBindingNavigator.TabIndex = 0
        Me.PP_RunBindingNavigator.Text = "BindingNavigator1"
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
        Me.RunIDTextBox.Location = New System.Drawing.Point(645, 196)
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
        Me.SmtLineTextBox.Size = New System.Drawing.Size(41, 20)
        Me.SmtLineTextBox.TabIndex = 70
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
        Me.TableAdapterManager.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunTableAdapter = Me.PP_RunTableAdapter
        Me.TableAdapterManager.PP_TraceabilityLinkNewSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkNewTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'cmbPrdList
        '
        Me.cmbPrdList.DataSource = Me.BomPrdNameListBindingSource
        Me.cmbPrdList.DisplayMember = "BomProductName"
        Me.cmbPrdList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPrdList.FormattingEnabled = True
        Me.cmbPrdList.Location = New System.Drawing.Point(584, 41)
        Me.cmbPrdList.Name = "cmbPrdList"
        Me.cmbPrdList.Size = New System.Drawing.Size(297, 21)
        Me.cmbPrdList.TabIndex = 19
        Me.cmbPrdList.ValueMember = "BomProductName"
        '
        'BomPrdNameListBindingSource
        '
        Me.BomPrdNameListBindingSource.DataMember = "BomPrdNameList"
        Me.BomPrdNameListBindingSource.DataSource = Me.DataSetPp
        '
        'BomPrdNameListTableAdapter
        '
        Me.BomPrdNameListTableAdapter.ClearBeforeFill = True
        '
        'btnNewRun
        '
        Me.btnNewRun.Location = New System.Drawing.Point(584, 67)
        Me.btnNewRun.Name = "btnNewRun"
        Me.btnNewRun.Size = New System.Drawing.Size(75, 23)
        Me.btnNewRun.TabIndex = 25
        Me.btnNewRun.Text = "&New Run"
        Me.btnNewRun.UseVisualStyleBackColor = True
        '
        'PP_RunItemsBindingSource
        '
        Me.PP_RunItemsBindingSource.DataMember = "FK_PP_RunItems_PP_Run"
        Me.PP_RunItemsBindingSource.DataSource = Me.PP_RunBindingSource
        '
        'PP_RunItemsTableAdapter
        '
        Me.PP_RunItemsTableAdapter.ClearBeforeFill = True
        '
        'PP_RunItemsDataGridView
        '
        Me.PP_RunItemsDataGridView.AllowUserToAddRows = False
        Me.PP_RunItemsDataGridView.AllowUserToDeleteRows = False
        Me.PP_RunItemsDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PP_RunItemsDataGridView.AutoGenerateColumns = False
        Me.PP_RunItemsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_RunItemsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SelectForReelChange, Me.ReelChanged, Me.SetNumber, Me.ChangedSetNumber, Me.FeederPosition, Me.ComponentPartNumber, Me.ComponentDescription, Me.QtyPerBoard, Me.NominalValue, Me.MeasurementUnit, Me.PercentageTolerance, Me.IgaReceiptNumber, Me.LotNumber, Me.SupplierLotNumber, Me.ManufacturerPartNo, Me.ManufacturerDateCode, Me.BodyMark, Me.MSLHours, Me.LoadedQty, Me.BalanceQty, Me.ScannedByOperator, Me.ScanDateTime, Me.VerifiedBy, Me.Remarks, Me.StorageLocation})
        Me.PP_RunItemsDataGridView.DataSource = Me.PP_RunItemsBindingSource
        Me.PP_RunItemsDataGridView.Location = New System.Drawing.Point(12, 196)
        Me.PP_RunItemsDataGridView.Name = "PP_RunItemsDataGridView"
        Me.PP_RunItemsDataGridView.RowHeadersWidth = 25
        Me.PP_RunItemsDataGridView.Size = New System.Drawing.Size(1244, 388)
        Me.PP_RunItemsDataGridView.TabIndex = 100
        '
        'btnChangeReels
        '
        Me.btnChangeReels.Location = New System.Drawing.Point(12, 161)
        Me.btnChangeReels.Name = "btnChangeReels"
        Me.btnChangeReels.Size = New System.Drawing.Size(135, 23)
        Me.btnChangeReels.TabIndex = 75
        Me.btnChangeReels.Text = "&Change Selected Reels"
        Me.btnChangeReels.UseVisualStyleBackColor = True
        '
        'PP_TraceabilityLinkBindingSource
        '
        Me.PP_TraceabilityLinkBindingSource.DataMember = "PP_TraceabilityLink"
        Me.PP_TraceabilityLinkBindingSource.DataSource = Me.DataSetPp
        '
        'PP_TraceabilityLinkTableAdapter
        '
        Me.PP_TraceabilityLinkTableAdapter.ClearBeforeFill = True
        '
        'PP_TraceabilityLinkDataGridView
        '
        Me.PP_TraceabilityLinkDataGridView.AllowUserToDeleteRows = False
        Me.PP_TraceabilityLinkDataGridView.AutoGenerateColumns = False
        Me.PP_TraceabilityLinkDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_TraceabilityLinkDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LinkDgvTraceabilityNumber, Me.LinkDgvSetNumber, Me.PcbaSerialNumber})
        Me.PP_TraceabilityLinkDataGridView.DataSource = Me.PP_TraceabilityLinkBindingSource
        Me.PP_TraceabilityLinkDataGridView.Location = New System.Drawing.Point(1228, 41)
        Me.PP_TraceabilityLinkDataGridView.Name = "PP_TraceabilityLinkDataGridView"
        Me.PP_TraceabilityLinkDataGridView.ReadOnly = True
        Me.PP_TraceabilityLinkDataGridView.Size = New System.Drawing.Size(63, 149)
        Me.PP_TraceabilityLinkDataGridView.TabIndex = 95
        Me.PP_TraceabilityLinkDataGridView.Visible = False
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
        'chkScanPcbaSlNb
        '
        Me.chkScanPcbaSlNb.AutoSize = True
        Me.chkScanPcbaSlNb.Location = New System.Drawing.Point(1168, 15)
        Me.chkScanPcbaSlNb.Name = "chkScanPcbaSlNb"
        Me.chkScanPcbaSlNb.Size = New System.Drawing.Size(131, 17)
        Me.chkScanPcbaSlNb.TabIndex = 90
        Me.chkScanPcbaSlNb.Text = "Scan PCBA Serial No."
        Me.chkScanPcbaSlNb.UseVisualStyleBackColor = True
        Me.chkScanPcbaSlNb.Visible = False
        '
        'LinkLabelPreviewLoadingList
        '
        Me.LinkLabelPreviewLoadingList.AutoSize = True
        Me.LinkLabelPreviewLoadingList.Location = New System.Drawing.Point(887, 44)
        Me.LinkLabelPreviewLoadingList.Name = "LinkLabelPreviewLoadingList"
        Me.LinkLabelPreviewLoadingList.Size = New System.Drawing.Size(64, 13)
        Me.LinkLabelPreviewLoadingList.TabIndex = 33
        Me.LinkLabelPreviewLoadingList.TabStop = True
        Me.LinkLabelPreviewLoadingList.Text = "Loading List"
        '
        'LinkLabelTraceabilityReport
        '
        Me.LinkLabelTraceabilityReport.AutoSize = True
        Me.LinkLabelTraceabilityReport.Location = New System.Drawing.Point(887, 69)
        Me.LinkLabelTraceabilityReport.Name = "LinkLabelTraceabilityReport"
        Me.LinkLabelTraceabilityReport.Size = New System.Drawing.Size(96, 13)
        Me.LinkLabelTraceabilityReport.TabIndex = 34
        Me.LinkLabelTraceabilityReport.TabStop = True
        Me.LinkLabelTraceabilityReport.Text = "Traceability Report"
        '
        'WorkOrderQtyTextBox
        '
        Me.WorkOrderQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "WorkOrderQty", True))
        Me.WorkOrderQtyTextBox.Location = New System.Drawing.Point(327, 121)
        Me.WorkOrderQtyTextBox.Name = "WorkOrderQtyTextBox"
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
        Me.chkScanPanelNb.Location = New System.Drawing.Point(1190, 41)
        Me.chkScanPanelNb.Name = "chkScanPanelNb"
        Me.chkScanPanelNb.Size = New System.Drawing.Size(101, 17)
        Me.chkScanPanelNb.TabIndex = 101
        Me.chkScanPanelNb.Text = "Scan Panel No."
        Me.chkScanPanelNb.UseVisualStyleBackColor = True
        Me.chkScanPanelNb.Visible = False
        '
        'msgListBox
        '
        Me.msgListBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.msgListBox.FormattingEnabled = True
        Me.msgListBox.Location = New System.Drawing.Point(12, 590)
        Me.msgListBox.Name = "msgListBox"
        Me.msgListBox.Size = New System.Drawing.Size(1244, 56)
        Me.msgListBox.TabIndex = 103
        '
        'LabelLinkedQty
        '
        Me.LabelLinkedQty.AutoSize = True
        Me.LabelLinkedQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelLinkedQty.ForeColor = System.Drawing.Color.Red
        Me.LabelLinkedQty.Location = New System.Drawing.Point(1196, 171)
        Me.LabelLinkedQty.Name = "LabelLinkedQty"
        Me.LabelLinkedQty.Size = New System.Drawing.Size(26, 13)
        Me.LabelLinkedQty.TabIndex = 104
        Me.LabelLinkedQty.Text = "Qty"
        Me.LabelLinkedQty.Visible = False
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
        'btnLoadingVerify
        '
        Me.btnLoadingVerify.Location = New System.Drawing.Point(153, 161)
        Me.btnLoadingVerify.Name = "btnLoadingVerify"
        Me.btnLoadingVerify.Size = New System.Drawing.Size(125, 23)
        Me.btnLoadingVerify.TabIndex = 311
        Me.btnLoadingVerify.Text = "Loading Verification"
        Me.btnLoadingVerify.UseVisualStyleBackColor = True
        '
        'RemarksTextBox
        '
        Me.RemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "Remarks", True))
        Me.RemarksTextBox.Location = New System.Drawing.Point(552, 121)
        Me.RemarksTextBox.Name = "RemarksTextBox"
        Me.RemarksTextBox.Size = New System.Drawing.Size(191, 20)
        Me.RemarksTextBox.TabIndex = 315
        '
        'LinkLabelKitIssueRpt
        '
        Me.LinkLabelKitIssueRpt.AutoSize = True
        Me.LinkLabelKitIssueRpt.Location = New System.Drawing.Point(549, 105)
        Me.LinkLabelKitIssueRpt.Name = "LinkLabelKitIssueRpt"
        Me.LinkLabelKitIssueRpt.Size = New System.Drawing.Size(82, 13)
        Me.LinkLabelKitIssueRpt.TabIndex = 316
        Me.LinkLabelKitIssueRpt.TabStop = True
        Me.LinkLabelKitIssueRpt.Text = "Kit Issue Report"
        '
        'txtPrdFilter
        '
        Me.txtPrdFilter.BackColor = System.Drawing.SystemColors.Info
        Me.txtPrdFilter.Location = New System.Drawing.Point(753, 69)
        Me.txtPrdFilter.Name = "txtPrdFilter"
        Me.txtPrdFilter.Size = New System.Drawing.Size(128, 20)
        Me.txtPrdFilter.TabIndex = 317
        '
        'btnDeleteTrace
        '
        Me.btnDeleteTrace.Location = New System.Drawing.Point(527, 1)
        Me.btnDeleteTrace.Name = "btnDeleteTrace"
        Me.btnDeleteTrace.Size = New System.Drawing.Size(112, 23)
        Me.btnDeleteTrace.TabIndex = 319
        Me.btnDeleteTrace.Text = "Delete Traceability"
        Me.btnDeleteTrace.UseVisualStyleBackColor = True
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(327, 163)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.ShortcutsEnabled = False
        Me.txtScanStr.Size = New System.Drawing.Size(442, 20)
        Me.txtScanStr.TabIndex = 320
        '
        'SelectForReelChange
        '
        Me.SelectForReelChange.DataPropertyName = "SelectForReelChange"
        Me.SelectForReelChange.HeaderText = "Select Reel Change"
        Me.SelectForReelChange.Name = "SelectForReelChange"
        Me.SelectForReelChange.Width = 55
        '
        'ReelChanged
        '
        Me.ReelChanged.DataPropertyName = "ReelChanged"
        Me.ReelChanged.HeaderText = "Reel Changed"
        Me.ReelChanged.Name = "ReelChanged"
        Me.ReelChanged.ReadOnly = True
        Me.ReelChanged.Width = 60
        '
        'SetNumber
        '
        Me.SetNumber.DataPropertyName = "SetNumber"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.SetNumber.DefaultCellStyle = DataGridViewCellStyle1
        Me.SetNumber.HeaderText = "Set No."
        Me.SetNumber.Name = "SetNumber"
        Me.SetNumber.ReadOnly = True
        Me.SetNumber.Width = 40
        '
        'ChangedSetNumber
        '
        Me.ChangedSetNumber.DataPropertyName = "ChangedSetNumber"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.ChangedSetNumber.DefaultCellStyle = DataGridViewCellStyle2
        Me.ChangedSetNumber.HeaderText = "Changed Set No."
        Me.ChangedSetNumber.Name = "ChangedSetNumber"
        Me.ChangedSetNumber.ReadOnly = True
        Me.ChangedSetNumber.Visible = False
        Me.ChangedSetNumber.Width = 60
        '
        'FeederPosition
        '
        Me.FeederPosition.DataPropertyName = "FeederPosition"
        Me.FeederPosition.HeaderText = "Feeder Position"
        Me.FeederPosition.Name = "FeederPosition"
        Me.FeederPosition.ReadOnly = True
        Me.FeederPosition.Width = 60
        '
        'ComponentPartNumber
        '
        Me.ComponentPartNumber.DataPropertyName = "ComponentPartNumber"
        Me.ComponentPartNumber.HeaderText = "Component Part Number"
        Me.ComponentPartNumber.Name = "ComponentPartNumber"
        Me.ComponentPartNumber.ReadOnly = True
        '
        'ComponentDescription
        '
        Me.ComponentDescription.DataPropertyName = "ComponentDescription"
        Me.ComponentDescription.HeaderText = "Component Description"
        Me.ComponentDescription.Name = "ComponentDescription"
        Me.ComponentDescription.ReadOnly = True
        Me.ComponentDescription.Width = 120
        '
        'QtyPerBoard
        '
        Me.QtyPerBoard.DataPropertyName = "QtyPerBoard"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.QtyPerBoard.DefaultCellStyle = DataGridViewCellStyle3
        Me.QtyPerBoard.HeaderText = "Qty. Per Board"
        Me.QtyPerBoard.Name = "QtyPerBoard"
        Me.QtyPerBoard.ReadOnly = True
        Me.QtyPerBoard.Width = 50
        '
        'NominalValue
        '
        Me.NominalValue.DataPropertyName = "NominalValue"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.NominalValue.DefaultCellStyle = DataGridViewCellStyle4
        Me.NominalValue.HeaderText = "Nominal Value"
        Me.NominalValue.Name = "NominalValue"
        Me.NominalValue.ReadOnly = True
        Me.NominalValue.Width = 50
        '
        'MeasurementUnit
        '
        Me.MeasurementUnit.DataPropertyName = "MeasurementUnit"
        Me.MeasurementUnit.HeaderText = "Unit"
        Me.MeasurementUnit.Name = "MeasurementUnit"
        Me.MeasurementUnit.ReadOnly = True
        Me.MeasurementUnit.Width = 45
        '
        'PercentageTolerance
        '
        Me.PercentageTolerance.DataPropertyName = "PercentageTolerance"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.PercentageTolerance.DefaultCellStyle = DataGridViewCellStyle5
        Me.PercentageTolerance.HeaderText = "% Tolerance"
        Me.PercentageTolerance.Name = "PercentageTolerance"
        Me.PercentageTolerance.ReadOnly = True
        Me.PercentageTolerance.Width = 60
        '
        'IgaReceiptNumber
        '
        Me.IgaReceiptNumber.DataPropertyName = "IgaReceiptNumber"
        Me.IgaReceiptNumber.HeaderText = "IGA Receipt No."
        Me.IgaReceiptNumber.Name = "IgaReceiptNumber"
        Me.IgaReceiptNumber.ReadOnly = True
        Me.IgaReceiptNumber.Width = 80
        '
        'LotNumber
        '
        Me.LotNumber.DataPropertyName = "LotNumber"
        Me.LotNumber.HeaderText = "Lot Number"
        Me.LotNumber.Name = "LotNumber"
        Me.LotNumber.ReadOnly = True
        Me.LotNumber.Width = 80
        '
        'SupplierLotNumber
        '
        Me.SupplierLotNumber.DataPropertyName = "SupplierLotNumber"
        Me.SupplierLotNumber.HeaderText = "Supplier Lot Number"
        Me.SupplierLotNumber.Name = "SupplierLotNumber"
        Me.SupplierLotNumber.ReadOnly = True
        Me.SupplierLotNumber.Width = 80
        '
        'ManufacturerPartNo
        '
        Me.ManufacturerPartNo.DataPropertyName = "ManufacturerPartNo"
        Me.ManufacturerPartNo.HeaderText = "MPN"
        Me.ManufacturerPartNo.Name = "ManufacturerPartNo"
        Me.ManufacturerPartNo.ReadOnly = True
        Me.ManufacturerPartNo.Width = 70
        '
        'ManufacturerDateCode
        '
        Me.ManufacturerDateCode.DataPropertyName = "ManufacturerDateCode"
        Me.ManufacturerDateCode.HeaderText = "Manufacturer Date Code"
        Me.ManufacturerDateCode.Name = "ManufacturerDateCode"
        Me.ManufacturerDateCode.ReadOnly = True
        Me.ManufacturerDateCode.Width = 70
        '
        'BodyMark
        '
        Me.BodyMark.DataPropertyName = "BodyMark"
        Me.BodyMark.HeaderText = "BodyMark"
        Me.BodyMark.Name = "BodyMark"
        Me.BodyMark.ReadOnly = True
        Me.BodyMark.Width = 70
        '
        'MSLHours
        '
        Me.MSLHours.DataPropertyName = "MSLHours"
        Me.MSLHours.HeaderText = "MSLHours"
        Me.MSLHours.Name = "MSLHours"
        '
        'LoadedQty
        '
        Me.LoadedQty.DataPropertyName = "LoadedQty"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.LoadedQty.DefaultCellStyle = DataGridViewCellStyle6
        Me.LoadedQty.HeaderText = "Loaded Qty."
        Me.LoadedQty.Name = "LoadedQty"
        Me.LoadedQty.Width = 50
        '
        'BalanceQty
        '
        Me.BalanceQty.DataPropertyName = "BalanceQty"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.BalanceQty.DefaultCellStyle = DataGridViewCellStyle7
        Me.BalanceQty.HeaderText = "Balance Qty."
        Me.BalanceQty.Name = "BalanceQty"
        Me.BalanceQty.ReadOnly = True
        Me.BalanceQty.Width = 50
        '
        'ScannedByOperator
        '
        Me.ScannedByOperator.DataPropertyName = "Operator"
        Me.ScannedByOperator.HeaderText = "Operator"
        Me.ScannedByOperator.Name = "ScannedByOperator"
        Me.ScannedByOperator.ReadOnly = True
        Me.ScannedByOperator.Width = 50
        '
        'ScanDateTime
        '
        Me.ScanDateTime.DataPropertyName = "ScanDateTime"
        Me.ScanDateTime.HeaderText = "Scan Date Time"
        Me.ScanDateTime.Name = "ScanDateTime"
        Me.ScanDateTime.ReadOnly = True
        Me.ScanDateTime.Width = 90
        '
        'VerifiedBy
        '
        Me.VerifiedBy.DataPropertyName = "VerifiedBy"
        Me.VerifiedBy.HeaderText = "Verified By"
        Me.VerifiedBy.Name = "VerifiedBy"
        Me.VerifiedBy.ReadOnly = True
        Me.VerifiedBy.Width = 50
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        Me.Remarks.Width = 50
        '
        'StorageLocation
        '
        Me.StorageLocation.DataPropertyName = "StorageLocation"
        Me.StorageLocation.HeaderText = "Storage Location"
        Me.StorageLocation.Name = "StorageLocation"
        Me.StorageLocation.ReadOnly = True
        Me.StorageLocation.Width = 80
        '
        'FrmPpRun
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1276, 666)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Me.btnDeleteTrace)
        Me.Controls.Add(Label5)
        Me.Controls.Add(Me.txtPrdFilter)
        Me.Controls.Add(Me.LinkLabelKitIssueRpt)
        Me.Controls.Add(Me.RemarksTextBox)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Label3)
        Me.Controls.Add(Me.btnLoadingVerify)
        Me.Controls.Add(Me.txtTraceNbFilter)
        Me.Controls.Add(Me.LabelLinkedQty)
        Me.Controls.Add(Me.msgListBox)
        Me.Controls.Add(Me.chkScanPanelNb)
        Me.Controls.Add(Me.WorkOrderNumberMaskedTextBox)
        Me.Controls.Add(WorkOrderQtyLabel)
        Me.Controls.Add(Me.WorkOrderQtyTextBox)
        Me.Controls.Add(Me.LinkLabelTraceabilityReport)
        Me.Controls.Add(Me.LinkLabelPreviewLoadingList)
        Me.Controls.Add(WorkOrderNumberLabel)
        Me.Controls.Add(Label2)
        Me.Controls.Add(Me.chkScanPcbaSlNb)
        Me.Controls.Add(Me.PP_TraceabilityLinkDataGridView)
        Me.Controls.Add(Me.btnChangeReels)
        Me.Controls.Add(Me.PP_RunItemsDataGridView)
        Me.Controls.Add(Me.btnNewRun)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.cmbPrdList)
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
        Me.Name = "FrmPpRun"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SMT Traceability"
        CType(Me.PP_RunBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PP_RunBindingNavigator.ResumeLayout(False)
        Me.PP_RunBindingNavigator.PerformLayout()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BomPrdNameListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_RunItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_RunItemsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_TraceabilityLinkBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_TraceabilityLinkDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents cmbPrdList As System.Windows.Forms.ComboBox
    Friend WithEvents BomPrdNameListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BomPrdNameListTableAdapter As SigmaEms.DataSetPpTableAdapters.BomPrdNameListTableAdapter
    Friend WithEvents btnNewRun As System.Windows.Forms.Button
    Friend WithEvents PP_RunItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PP_RunItemsTableAdapter As SigmaEms.DataSetPpTableAdapters.PP_RunItemsTableAdapter
    Friend WithEvents PP_RunItemsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnChangeReels As System.Windows.Forms.Button
    Friend WithEvents PP_TraceabilityLinkBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PP_TraceabilityLinkTableAdapter As SigmaEms.DataSetPpTableAdapters.PP_TraceabilityLinkTableAdapter
    Friend WithEvents PP_TraceabilityLinkDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LinkDgvTraceabilityNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LinkDgvSetNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PcbaSerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkScanPcbaSlNb As System.Windows.Forms.CheckBox
    Friend WithEvents LinkLabelPreviewLoadingList As System.Windows.Forms.LinkLabel
    Friend WithEvents LinkLabelTraceabilityReport As System.Windows.Forms.LinkLabel
    Friend WithEvents WorkOrderQtyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderNumberMaskedTextBox As System.Windows.Forms.MaskedTextBox
    Friend WithEvents chkScanPanelNb As System.Windows.Forms.CheckBox
    Friend WithEvents msgListBox As System.Windows.Forms.ListBox
    Friend WithEvents LabelLinkedQty As System.Windows.Forms.Label
    Friend WithEvents txtTraceNbFilter As System.Windows.Forms.TextBox
    Friend WithEvents btnLoadingVerify As System.Windows.Forms.Button
    Friend WithEvents RemarksTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LinkLabelKitIssueRpt As System.Windows.Forms.LinkLabel
    Friend WithEvents txtPrdFilter As System.Windows.Forms.TextBox
    Friend WithEvents btnDeleteTrace As System.Windows.Forms.Button
    Friend WithEvents txtScanStr As TextBox
    Friend WithEvents SelectForReelChange As DataGridViewCheckBoxColumn
    Friend WithEvents ReelChanged As DataGridViewCheckBoxColumn
    Friend WithEvents SetNumber As DataGridViewTextBoxColumn
    Friend WithEvents ChangedSetNumber As DataGridViewTextBoxColumn
    Friend WithEvents FeederPosition As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents ComponentDescription As DataGridViewTextBoxColumn
    Friend WithEvents QtyPerBoard As DataGridViewTextBoxColumn
    Friend WithEvents NominalValue As DataGridViewTextBoxColumn
    Friend WithEvents MeasurementUnit As DataGridViewTextBoxColumn
    Friend WithEvents PercentageTolerance As DataGridViewTextBoxColumn
    Friend WithEvents IgaReceiptNumber As DataGridViewTextBoxColumn
    Friend WithEvents LotNumber As DataGridViewTextBoxColumn
    Friend WithEvents SupplierLotNumber As DataGridViewTextBoxColumn
    Friend WithEvents ManufacturerPartNo As DataGridViewTextBoxColumn
    Friend WithEvents ManufacturerDateCode As DataGridViewTextBoxColumn
    Friend WithEvents BodyMark As DataGridViewTextBoxColumn
    Friend WithEvents MSLHours As DataGridViewTextBoxColumn
    Friend WithEvents LoadedQty As DataGridViewTextBoxColumn
    Friend WithEvents BalanceQty As DataGridViewTextBoxColumn
    Friend WithEvents ScannedByOperator As DataGridViewTextBoxColumn
    Friend WithEvents ScanDateTime As DataGridViewTextBoxColumn
    Friend WithEvents VerifiedBy As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
    Friend WithEvents StorageLocation As DataGridViewTextBoxColumn
End Class
