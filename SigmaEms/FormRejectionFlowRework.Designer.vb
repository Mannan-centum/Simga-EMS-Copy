<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRejectionFlowRework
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
        Dim RejectionIdLabel As System.Windows.Forms.Label
        Dim RejectGroupNumberLabel As System.Windows.Forms.Label
        Dim DefectCodeLabel As System.Windows.Forms.Label
        Dim QuantityLabel As System.Windows.Forms.Label
        Dim TechnologyLabel As System.Windows.Forms.Label
        Dim RejectedByLabel As System.Windows.Forms.Label
        Dim RejectedDateLabel As System.Windows.Forms.Label
        Dim DebugDescriptionLabel As System.Windows.Forms.Label
        Dim DebugByLabel As System.Windows.Forms.Label
        Dim DebugDateLabel As System.Windows.Forms.Label
        Dim RepairDescriptionLabel As System.Windows.Forms.Label
        Dim ComponentLocationLabel As System.Windows.Forms.Label
        Dim ComponentPartNumberLabel As System.Windows.Forms.Label
        Dim ComponentDescriptionLabel As System.Windows.Forms.Label
        Dim ComponentSerialNbLabel As System.Windows.Forms.Label
        Dim IgaReceiptNumberLabel As System.Windows.Forms.Label
        Dim SupplierLotNumberLabel As System.Windows.Forms.Label
        Dim ManufacturerPartNumberLabel As System.Windows.Forms.Label
        Dim ManufacturerDateCodeLabel As System.Windows.Forms.Label
        Dim ReworkDescriptionLabel As System.Windows.Forms.Label
        Dim ReworkDoneByLabel As System.Windows.Forms.Label
        Dim DefectDetailsLabel As System.Windows.Forms.Label
        Dim SolderWirePartNumberLabel As System.Windows.Forms.Label
        Dim SolderWireGRNLabel As System.Windows.Forms.Label
        Dim FluxGRNLabel As System.Windows.Forms.Label
        Dim RejectionFlowIdLabel As System.Windows.Forms.Label
        Dim StageLabel As System.Windows.Forms.Label
        Dim SerialNumberLabel As System.Windows.Forms.Label
        Dim ReworkDoneDateLabel As System.Windows.Forms.Label
        Dim DebugActionLabel As System.Windows.Forms.Label
        Dim RepairActionLabel As System.Windows.Forms.Label
        Dim FluxPartNumberLabel As System.Windows.Forms.Label
        Dim ComponentPackageLabel As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim WorkOrderDateLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim ProductIDLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormRejectionFlowRework))
        Me.DataSetRejectionFlow = New SigmaEms.DataSetRejectionFlow()
        Me.TblRejectionFlowRejectionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblRejectionFlowRejectionsTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.TblRejectionFlowRejectionsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetRejectionFlowTableAdapters.TableAdapterManager()
        Me.TblRejectionFlowTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.TblRejectionFlowTableAdapter()
        Me.TblRejectionFlowRejectionsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TblRejectionFlowRejectionsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.RejectionIdTextBox = New System.Windows.Forms.TextBox()
        Me.RejectGroupNumberTextBox = New System.Windows.Forms.TextBox()
        Me.DefectCodeTextBox = New System.Windows.Forms.TextBox()
        Me.QuantityTextBox = New System.Windows.Forms.TextBox()
        Me.TechnologyTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedByTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedDateTextBox = New System.Windows.Forms.TextBox()
        Me.DebugDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.DebugByTextBox = New System.Windows.Forms.TextBox()
        Me.DebugDateTextBox = New System.Windows.Forms.TextBox()
        Me.RepairDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentLocationTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentSerialNbTextBox = New System.Windows.Forms.TextBox()
        Me.IgaReceiptNumberTextBox = New System.Windows.Forms.TextBox()
        Me.SupplierLotNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ManufacturerPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ManufacturerDateCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ReworkDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ReworkDoneByTextBox = New System.Windows.Forms.TextBox()
        Me.DefectDetailsTextBox = New System.Windows.Forms.TextBox()
        Me.SolderWirePartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.SolderWireGRNTextBox = New System.Windows.Forms.TextBox()
        Me.FluxGRNTextBox = New System.Windows.Forms.TextBox()
        Me.TblRejectionFlowBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RejectionFlowIdTextBox = New System.Windows.Forms.TextBox()
        Me.StageTextBox = New System.Windows.Forms.TextBox()
        Me.SerialNumberTextBox = New System.Windows.Forms.TextBox()
        Me.TblRejectionFlowRejectionsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ReworkDoneDateTextBox = New System.Windows.Forms.TextBox()
        Me.DebugActionTextBox = New System.Windows.Forms.TextBox()
        Me.RepairActionTextBox = New System.Windows.Forms.TextBox()
        Me.FluxPartNumberComboBox = New System.Windows.Forms.ComboBox()
        Me.ComponentPackageTextBox = New System.Windows.Forms.TextBox()
        Me.TextBoxSerialNumberScan = New System.Windows.Forms.TextBox()
        Me.DataTableWorkOrderDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataTableWorkOrderDetailsTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.DataTableWorkOrderDetailsTableAdapter()
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderDateTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ProjectTextBox = New System.Windows.Forms.TextBox()
        Me.ProductIDTextBox = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        RejectionIdLabel = New System.Windows.Forms.Label()
        RejectGroupNumberLabel = New System.Windows.Forms.Label()
        DefectCodeLabel = New System.Windows.Forms.Label()
        QuantityLabel = New System.Windows.Forms.Label()
        TechnologyLabel = New System.Windows.Forms.Label()
        RejectedByLabel = New System.Windows.Forms.Label()
        RejectedDateLabel = New System.Windows.Forms.Label()
        DebugDescriptionLabel = New System.Windows.Forms.Label()
        DebugByLabel = New System.Windows.Forms.Label()
        DebugDateLabel = New System.Windows.Forms.Label()
        RepairDescriptionLabel = New System.Windows.Forms.Label()
        ComponentLocationLabel = New System.Windows.Forms.Label()
        ComponentPartNumberLabel = New System.Windows.Forms.Label()
        ComponentDescriptionLabel = New System.Windows.Forms.Label()
        ComponentSerialNbLabel = New System.Windows.Forms.Label()
        IgaReceiptNumberLabel = New System.Windows.Forms.Label()
        SupplierLotNumberLabel = New System.Windows.Forms.Label()
        ManufacturerPartNumberLabel = New System.Windows.Forms.Label()
        ManufacturerDateCodeLabel = New System.Windows.Forms.Label()
        ReworkDescriptionLabel = New System.Windows.Forms.Label()
        ReworkDoneByLabel = New System.Windows.Forms.Label()
        DefectDetailsLabel = New System.Windows.Forms.Label()
        SolderWirePartNumberLabel = New System.Windows.Forms.Label()
        SolderWireGRNLabel = New System.Windows.Forms.Label()
        FluxGRNLabel = New System.Windows.Forms.Label()
        RejectionFlowIdLabel = New System.Windows.Forms.Label()
        StageLabel = New System.Windows.Forms.Label()
        SerialNumberLabel = New System.Windows.Forms.Label()
        ReworkDoneDateLabel = New System.Windows.Forms.Label()
        DebugActionLabel = New System.Windows.Forms.Label()
        RepairActionLabel = New System.Windows.Forms.Label()
        FluxPartNumberLabel = New System.Windows.Forms.Label()
        ComponentPackageLabel = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        WorkOrderDateLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        ProductIDLabel = New System.Windows.Forms.Label()
        CType(Me.DataSetRejectionFlow, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRejectionFlowRejectionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRejectionFlowRejectionsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblRejectionFlowRejectionsBindingNavigator.SuspendLayout()
        CType(Me.TblRejectionFlowBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRejectionFlowRejectionsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataTableWorkOrderDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'RejectionIdLabel
        '
        RejectionIdLabel.AutoSize = True
        RejectionIdLabel.Location = New System.Drawing.Point(49, 707)
        RejectionIdLabel.Name = "RejectionIdLabel"
        RejectionIdLabel.Size = New System.Drawing.Size(67, 13)
        RejectionIdLabel.TabIndex = 2
        RejectionIdLabel.Text = "Rejection Id:"
        RejectionIdLabel.Visible = False
        '
        'RejectGroupNumberLabel
        '
        RejectGroupNumberLabel.AutoSize = True
        RejectGroupNumberLabel.Location = New System.Drawing.Point(31, 39)
        RejectGroupNumberLabel.Name = "RejectGroupNumberLabel"
        RejectGroupNumberLabel.Size = New System.Drawing.Size(113, 13)
        RejectGroupNumberLabel.TabIndex = 6
        RejectGroupNumberLabel.Text = "Reject Group Number:"
        '
        'DefectCodeLabel
        '
        DefectCodeLabel.AutoSize = True
        DefectCodeLabel.Location = New System.Drawing.Point(74, 65)
        DefectCodeLabel.Name = "DefectCodeLabel"
        DefectCodeLabel.Size = New System.Drawing.Size(70, 13)
        DefectCodeLabel.TabIndex = 8
        DefectCodeLabel.Text = "Defect Code:"
        '
        'QuantityLabel
        '
        QuantityLabel.AutoSize = True
        QuantityLabel.Location = New System.Drawing.Point(95, 117)
        QuantityLabel.Name = "QuantityLabel"
        QuantityLabel.Size = New System.Drawing.Size(49, 13)
        QuantityLabel.TabIndex = 10
        QuantityLabel.Text = "Quantity:"
        '
        'TechnologyLabel
        '
        TechnologyLabel.AutoSize = True
        TechnologyLabel.Location = New System.Drawing.Point(78, 143)
        TechnologyLabel.Name = "TechnologyLabel"
        TechnologyLabel.Size = New System.Drawing.Size(66, 13)
        TechnologyLabel.TabIndex = 12
        TechnologyLabel.Text = "Technology:"
        '
        'RejectedByLabel
        '
        RejectedByLabel.AutoSize = True
        RejectedByLabel.Location = New System.Drawing.Point(76, 169)
        RejectedByLabel.Name = "RejectedByLabel"
        RejectedByLabel.Size = New System.Drawing.Size(68, 13)
        RejectedByLabel.TabIndex = 14
        RejectedByLabel.Text = "Rejected By:"
        '
        'RejectedDateLabel
        '
        RejectedDateLabel.AutoSize = True
        RejectedDateLabel.Location = New System.Drawing.Point(65, 195)
        RejectedDateLabel.Name = "RejectedDateLabel"
        RejectedDateLabel.Size = New System.Drawing.Size(79, 13)
        RejectedDateLabel.TabIndex = 16
        RejectedDateLabel.Text = "Rejected Date:"
        '
        'DebugDescriptionLabel
        '
        DebugDescriptionLabel.AutoSize = True
        DebugDescriptionLabel.Location = New System.Drawing.Point(46, 247)
        DebugDescriptionLabel.Name = "DebugDescriptionLabel"
        DebugDescriptionLabel.Size = New System.Drawing.Size(98, 13)
        DebugDescriptionLabel.TabIndex = 24
        DebugDescriptionLabel.Text = "Debug Description:"
        '
        'DebugByLabel
        '
        DebugByLabel.AutoSize = True
        DebugByLabel.Location = New System.Drawing.Point(87, 273)
        DebugByLabel.Name = "DebugByLabel"
        DebugByLabel.Size = New System.Drawing.Size(57, 13)
        DebugByLabel.TabIndex = 26
        DebugByLabel.Text = "Debug By:"
        '
        'DebugDateLabel
        '
        DebugDateLabel.AutoSize = True
        DebugDateLabel.Location = New System.Drawing.Point(76, 299)
        DebugDateLabel.Name = "DebugDateLabel"
        DebugDateLabel.Size = New System.Drawing.Size(68, 13)
        DebugDateLabel.TabIndex = 28
        DebugDateLabel.Text = "Debug Date:"
        '
        'RepairDescriptionLabel
        '
        RepairDescriptionLabel.AutoSize = True
        RepairDescriptionLabel.Location = New System.Drawing.Point(47, 352)
        RepairDescriptionLabel.Name = "RepairDescriptionLabel"
        RepairDescriptionLabel.Size = New System.Drawing.Size(97, 13)
        RepairDescriptionLabel.TabIndex = 32
        RepairDescriptionLabel.Text = "Repair Description:"
        '
        'ComponentLocationLabel
        '
        ComponentLocationLabel.AutoSize = True
        ComponentLocationLabel.Location = New System.Drawing.Point(36, 378)
        ComponentLocationLabel.Name = "ComponentLocationLabel"
        ComponentLocationLabel.Size = New System.Drawing.Size(108, 13)
        ComponentLocationLabel.TabIndex = 34
        ComponentLocationLabel.Text = "Component Location:"
        '
        'ComponentPartNumberLabel
        '
        ComponentPartNumberLabel.AutoSize = True
        ComponentPartNumberLabel.Location = New System.Drawing.Point(18, 404)
        ComponentPartNumberLabel.Name = "ComponentPartNumberLabel"
        ComponentPartNumberLabel.Size = New System.Drawing.Size(126, 13)
        ComponentPartNumberLabel.TabIndex = 36
        ComponentPartNumberLabel.Text = "Component Part Number:"
        '
        'ComponentDescriptionLabel
        '
        ComponentDescriptionLabel.AutoSize = True
        ComponentDescriptionLabel.Location = New System.Drawing.Point(24, 430)
        ComponentDescriptionLabel.Name = "ComponentDescriptionLabel"
        ComponentDescriptionLabel.Size = New System.Drawing.Size(120, 13)
        ComponentDescriptionLabel.TabIndex = 38
        ComponentDescriptionLabel.Text = "Component Description:"
        '
        'ComponentSerialNbLabel
        '
        ComponentSerialNbLabel.AutoSize = True
        ComponentSerialNbLabel.Location = New System.Drawing.Point(19, 560)
        ComponentSerialNbLabel.Name = "ComponentSerialNbLabel"
        ComponentSerialNbLabel.Size = New System.Drawing.Size(110, 13)
        ComponentSerialNbLabel.TabIndex = 42
        ComponentSerialNbLabel.Text = "Component Serial Nb:"
        ComponentSerialNbLabel.Visible = False
        '
        'IgaReceiptNumberLabel
        '
        IgaReceiptNumberLabel.AutoSize = True
        IgaReceiptNumberLabel.Location = New System.Drawing.Point(13, 561)
        IgaReceiptNumberLabel.Name = "IgaReceiptNumberLabel"
        IgaReceiptNumberLabel.Size = New System.Drawing.Size(131, 13)
        IgaReceiptNumberLabel.TabIndex = 46
        IgaReceiptNumberLabel.Text = "Component GRN Number:"
        '
        'SupplierLotNumberLabel
        '
        SupplierLotNumberLabel.AutoSize = True
        SupplierLotNumberLabel.Location = New System.Drawing.Point(38, 587)
        SupplierLotNumberLabel.Name = "SupplierLotNumberLabel"
        SupplierLotNumberLabel.Size = New System.Drawing.Size(106, 13)
        SupplierLotNumberLabel.TabIndex = 48
        SupplierLotNumberLabel.Text = "Supplier Lot Number:"
        '
        'ManufacturerPartNumberLabel
        '
        ManufacturerPartNumberLabel.AutoSize = True
        ManufacturerPartNumberLabel.Location = New System.Drawing.Point(9, 613)
        ManufacturerPartNumberLabel.Name = "ManufacturerPartNumberLabel"
        ManufacturerPartNumberLabel.Size = New System.Drawing.Size(135, 13)
        ManufacturerPartNumberLabel.TabIndex = 50
        ManufacturerPartNumberLabel.Text = "Manufacturer Part Number:"
        '
        'ManufacturerDateCodeLabel
        '
        ManufacturerDateCodeLabel.AutoSize = True
        ManufacturerDateCodeLabel.Location = New System.Drawing.Point(17, 639)
        ManufacturerDateCodeLabel.Name = "ManufacturerDateCodeLabel"
        ManufacturerDateCodeLabel.Size = New System.Drawing.Size(127, 13)
        ManufacturerDateCodeLabel.TabIndex = 52
        ManufacturerDateCodeLabel.Text = "Manufacturer Date Code:"
        '
        'ReworkDescriptionLabel
        '
        ReworkDescriptionLabel.AutoSize = True
        ReworkDescriptionLabel.Location = New System.Drawing.Point(41, 665)
        ReworkDescriptionLabel.Name = "ReworkDescriptionLabel"
        ReworkDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ReworkDescriptionLabel.TabIndex = 54
        ReworkDescriptionLabel.Text = "Rework Description:"
        '
        'ReworkDoneByLabel
        '
        ReworkDoneByLabel.AutoSize = True
        ReworkDoneByLabel.Location = New System.Drawing.Point(53, 691)
        ReworkDoneByLabel.Name = "ReworkDoneByLabel"
        ReworkDoneByLabel.Size = New System.Drawing.Size(91, 13)
        ReworkDoneByLabel.TabIndex = 56
        ReworkDoneByLabel.Text = "Rework Done By:"
        '
        'DefectDetailsLabel
        '
        DefectDetailsLabel.AutoSize = True
        DefectDetailsLabel.Location = New System.Drawing.Point(67, 91)
        DefectDetailsLabel.Name = "DefectDetailsLabel"
        DefectDetailsLabel.Size = New System.Drawing.Size(77, 13)
        DefectDetailsLabel.TabIndex = 62
        DefectDetailsLabel.Text = "Defect Details:"
        '
        'SolderWirePartNumberLabel
        '
        SolderWirePartNumberLabel.AutoSize = True
        SolderWirePartNumberLabel.Location = New System.Drawing.Point(17, 456)
        SolderWirePartNumberLabel.Name = "SolderWirePartNumberLabel"
        SolderWirePartNumberLabel.Size = New System.Drawing.Size(127, 13)
        SolderWirePartNumberLabel.TabIndex = 64
        SolderWirePartNumberLabel.Text = "Solder Wire Part Number:"
        '
        'SolderWireGRNLabel
        '
        SolderWireGRNLabel.AutoSize = True
        SolderWireGRNLabel.Location = New System.Drawing.Point(52, 482)
        SolderWireGRNLabel.Name = "SolderWireGRNLabel"
        SolderWireGRNLabel.Size = New System.Drawing.Size(92, 13)
        SolderWireGRNLabel.TabIndex = 68
        SolderWireGRNLabel.Text = "Solder Wire GRN:"
        '
        'FluxGRNLabel
        '
        FluxGRNLabel.AutoSize = True
        FluxGRNLabel.Location = New System.Drawing.Point(88, 535)
        FluxGRNLabel.Name = "FluxGRNLabel"
        FluxGRNLabel.Size = New System.Drawing.Size(56, 13)
        FluxGRNLabel.TabIndex = 70
        FluxGRNLabel.Text = "Flux GRN:"
        '
        'RejectionFlowIdLabel
        '
        RejectionFlowIdLabel.AutoSize = True
        RejectionFlowIdLabel.Location = New System.Drawing.Point(132, 706)
        RejectionFlowIdLabel.Name = "RejectionFlowIdLabel"
        RejectionFlowIdLabel.Size = New System.Drawing.Size(92, 13)
        RejectionFlowIdLabel.TabIndex = 71
        RejectionFlowIdLabel.Text = "Rejection Flow Id:"
        RejectionFlowIdLabel.Visible = False
        '
        'StageLabel
        '
        StageLabel.AutoSize = True
        StageLabel.Location = New System.Drawing.Point(103, 56)
        StageLabel.Name = "StageLabel"
        StageLabel.Size = New System.Drawing.Size(38, 13)
        StageLabel.TabIndex = 75
        StageLabel.Text = "Stage:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(65, 30)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 77
        SerialNumberLabel.Text = "Serial Number:"
        '
        'ReworkDoneDateLabel
        '
        ReworkDoneDateLabel.AutoSize = True
        ReworkDoneDateLabel.Location = New System.Drawing.Point(42, 717)
        ReworkDoneDateLabel.Name = "ReworkDoneDateLabel"
        ReworkDoneDateLabel.Size = New System.Drawing.Size(102, 13)
        ReworkDoneDateLabel.TabIndex = 79
        ReworkDoneDateLabel.Text = "Rework Done Date:"
        '
        'DebugActionLabel
        '
        DebugActionLabel.AutoSize = True
        DebugActionLabel.Location = New System.Drawing.Point(69, 221)
        DebugActionLabel.Name = "DebugActionLabel"
        DebugActionLabel.Size = New System.Drawing.Size(75, 13)
        DebugActionLabel.TabIndex = 80
        DebugActionLabel.Text = "Debug Action:"
        '
        'RepairActionLabel
        '
        RepairActionLabel.AutoSize = True
        RepairActionLabel.Location = New System.Drawing.Point(70, 326)
        RepairActionLabel.Name = "RepairActionLabel"
        RepairActionLabel.Size = New System.Drawing.Size(74, 13)
        RepairActionLabel.TabIndex = 81
        RepairActionLabel.Text = "Repair Action:"
        '
        'FluxPartNumberLabel
        '
        FluxPartNumberLabel.AutoSize = True
        FluxPartNumberLabel.Location = New System.Drawing.Point(53, 508)
        FluxPartNumberLabel.Name = "FluxPartNumberLabel"
        FluxPartNumberLabel.Size = New System.Drawing.Size(91, 13)
        FluxPartNumberLabel.TabIndex = 82
        FluxPartNumberLabel.Text = "Flux Part Number:"
        '
        'ComponentPackageLabel
        '
        ComponentPackageLabel.AutoSize = True
        ComponentPackageLabel.Location = New System.Drawing.Point(17, 534)
        ComponentPackageLabel.Name = "ComponentPackageLabel"
        ComponentPackageLabel.Size = New System.Drawing.Size(110, 13)
        ComponentPackageLabel.TabIndex = 40
        ComponentPackageLabel.Text = "Component Package:"
        ComponentPackageLabel.Visible = False
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(75, 69)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(104, 13)
        Label1.TabIndex = 85
        Label1.Text = "Scan Serial Number:"
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(28, 79)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 85
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(42, 105)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 87
        WorkOrderDateLabel.Text = "Work Order Date:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(58, 131)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 89
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(30, 157)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 91
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(90, 183)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 93
        ProjectLabel.Text = "Project:"
        '
        'ProductIDLabel
        '
        ProductIDLabel.AutoSize = True
        ProductIDLabel.Location = New System.Drawing.Point(243, 707)
        ProductIDLabel.Name = "ProductIDLabel"
        ProductIDLabel.Size = New System.Drawing.Size(61, 13)
        ProductIDLabel.TabIndex = 95
        ProductIDLabel.Text = "Product ID:"
        ProductIDLabel.Visible = False
        '
        'DataSetRejectionFlow
        '
        Me.DataSetRejectionFlow.DataSetName = "DataSetRejectionFlow"
        Me.DataSetRejectionFlow.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblRejectionFlowRejectionsBindingSource
        '
        Me.TblRejectionFlowRejectionsBindingSource.DataMember = "TblRejectionFlowRejections"
        Me.TblRejectionFlowRejectionsBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'TblRejectionFlowRejectionsTableAdapter
        '
        Me.TblRejectionFlowRejectionsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.TblRejectionFlowRejectionsTableAdapter = Me.TblRejectionFlowRejectionsTableAdapter
        Me.TableAdapterManager.TblRejectionFlowTableAdapter = Me.TblRejectionFlowTableAdapter
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetRejectionFlowTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TblRejectionFlowTableAdapter
        '
        Me.TblRejectionFlowTableAdapter.ClearBeforeFill = True
        '
        'TblRejectionFlowRejectionsBindingNavigator
        '
        Me.TblRejectionFlowRejectionsBindingNavigator.AddNewItem = Nothing
        Me.TblRejectionFlowRejectionsBindingNavigator.BindingSource = Me.TblRejectionFlowRejectionsBindingSource
        Me.TblRejectionFlowRejectionsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblRejectionFlowRejectionsBindingNavigator.DeleteItem = Nothing
        Me.TblRejectionFlowRejectionsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.TblRejectionFlowRejectionsBindingNavigatorSaveItem})
        Me.TblRejectionFlowRejectionsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblRejectionFlowRejectionsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblRejectionFlowRejectionsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblRejectionFlowRejectionsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblRejectionFlowRejectionsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblRejectionFlowRejectionsBindingNavigator.Name = "TblRejectionFlowRejectionsBindingNavigator"
        Me.TblRejectionFlowRejectionsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblRejectionFlowRejectionsBindingNavigator.Size = New System.Drawing.Size(421, 25)
        Me.TblRejectionFlowRejectionsBindingNavigator.TabIndex = 0
        Me.TblRejectionFlowRejectionsBindingNavigator.Text = "BindingNavigator1"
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
        'TblRejectionFlowRejectionsBindingNavigatorSaveItem
        '
        Me.TblRejectionFlowRejectionsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblRejectionFlowRejectionsBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblRejectionFlowRejectionsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblRejectionFlowRejectionsBindingNavigatorSaveItem.Name = "TblRejectionFlowRejectionsBindingNavigatorSaveItem"
        Me.TblRejectionFlowRejectionsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TblRejectionFlowRejectionsBindingNavigatorSaveItem.Text = "Save Data"
        '
        'RejectionIdTextBox
        '
        Me.RejectionIdTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RejectionId", True))
        Me.RejectionIdTextBox.Location = New System.Drawing.Point(43, 703)
        Me.RejectionIdTextBox.Name = "RejectionIdTextBox"
        Me.RejectionIdTextBox.ReadOnly = True
        Me.RejectionIdTextBox.Size = New System.Drawing.Size(83, 20)
        Me.RejectionIdTextBox.TabIndex = 3
        '
        'RejectGroupNumberTextBox
        '
        Me.RejectGroupNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RejectGroupNumber", True))
        Me.RejectGroupNumberTextBox.Location = New System.Drawing.Point(150, 36)
        Me.RejectGroupNumberTextBox.Name = "RejectGroupNumberTextBox"
        Me.RejectGroupNumberTextBox.ReadOnly = True
        Me.RejectGroupNumberTextBox.Size = New System.Drawing.Size(73, 20)
        Me.RejectGroupNumberTextBox.TabIndex = 7
        '
        'DefectCodeTextBox
        '
        Me.DefectCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DefectCode", True))
        Me.DefectCodeTextBox.Location = New System.Drawing.Point(150, 62)
        Me.DefectCodeTextBox.Name = "DefectCodeTextBox"
        Me.DefectCodeTextBox.ReadOnly = True
        Me.DefectCodeTextBox.Size = New System.Drawing.Size(257, 20)
        Me.DefectCodeTextBox.TabIndex = 9
        '
        'QuantityTextBox
        '
        Me.QuantityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "Quantity", True))
        Me.QuantityTextBox.Location = New System.Drawing.Point(150, 114)
        Me.QuantityTextBox.Name = "QuantityTextBox"
        Me.QuantityTextBox.ReadOnly = True
        Me.QuantityTextBox.Size = New System.Drawing.Size(73, 20)
        Me.QuantityTextBox.TabIndex = 11
        '
        'TechnologyTextBox
        '
        Me.TechnologyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "Technology", True))
        Me.TechnologyTextBox.Location = New System.Drawing.Point(150, 140)
        Me.TechnologyTextBox.Name = "TechnologyTextBox"
        Me.TechnologyTextBox.ReadOnly = True
        Me.TechnologyTextBox.Size = New System.Drawing.Size(257, 20)
        Me.TechnologyTextBox.TabIndex = 13
        '
        'RejectedByTextBox
        '
        Me.RejectedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RejectedBy", True))
        Me.RejectedByTextBox.Location = New System.Drawing.Point(150, 166)
        Me.RejectedByTextBox.Name = "RejectedByTextBox"
        Me.RejectedByTextBox.ReadOnly = True
        Me.RejectedByTextBox.Size = New System.Drawing.Size(200, 20)
        Me.RejectedByTextBox.TabIndex = 15
        '
        'RejectedDateTextBox
        '
        Me.RejectedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RejectedDate", True))
        Me.RejectedDateTextBox.Location = New System.Drawing.Point(150, 192)
        Me.RejectedDateTextBox.Name = "RejectedDateTextBox"
        Me.RejectedDateTextBox.ReadOnly = True
        Me.RejectedDateTextBox.Size = New System.Drawing.Size(200, 20)
        Me.RejectedDateTextBox.TabIndex = 17
        '
        'DebugDescriptionTextBox
        '
        Me.DebugDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DebugDescription", True))
        Me.DebugDescriptionTextBox.Location = New System.Drawing.Point(150, 244)
        Me.DebugDescriptionTextBox.Name = "DebugDescriptionTextBox"
        Me.DebugDescriptionTextBox.ReadOnly = True
        Me.DebugDescriptionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DebugDescriptionTextBox.TabIndex = 25
        '
        'DebugByTextBox
        '
        Me.DebugByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DebugBy", True))
        Me.DebugByTextBox.Location = New System.Drawing.Point(150, 270)
        Me.DebugByTextBox.Name = "DebugByTextBox"
        Me.DebugByTextBox.ReadOnly = True
        Me.DebugByTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DebugByTextBox.TabIndex = 27
        '
        'DebugDateTextBox
        '
        Me.DebugDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DebugDate", True))
        Me.DebugDateTextBox.Location = New System.Drawing.Point(150, 296)
        Me.DebugDateTextBox.Name = "DebugDateTextBox"
        Me.DebugDateTextBox.ReadOnly = True
        Me.DebugDateTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DebugDateTextBox.TabIndex = 29
        '
        'RepairDescriptionTextBox
        '
        Me.RepairDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RepairDescription", True))
        Me.RepairDescriptionTextBox.Location = New System.Drawing.Point(150, 349)
        Me.RepairDescriptionTextBox.Name = "RepairDescriptionTextBox"
        Me.RepairDescriptionTextBox.ReadOnly = True
        Me.RepairDescriptionTextBox.Size = New System.Drawing.Size(257, 20)
        Me.RepairDescriptionTextBox.TabIndex = 33
        '
        'ComponentLocationTextBox
        '
        Me.ComponentLocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentLocation", True))
        Me.ComponentLocationTextBox.Location = New System.Drawing.Point(150, 375)
        Me.ComponentLocationTextBox.Name = "ComponentLocationTextBox"
        Me.ComponentLocationTextBox.ReadOnly = True
        Me.ComponentLocationTextBox.Size = New System.Drawing.Size(73, 20)
        Me.ComponentLocationTextBox.TabIndex = 35
        '
        'ComponentPartNumberTextBox
        '
        Me.ComponentPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentPartNumber", True))
        Me.ComponentPartNumberTextBox.Location = New System.Drawing.Point(150, 401)
        Me.ComponentPartNumberTextBox.Name = "ComponentPartNumberTextBox"
        Me.ComponentPartNumberTextBox.ReadOnly = True
        Me.ComponentPartNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ComponentPartNumberTextBox.TabIndex = 37
        '
        'ComponentDescriptionTextBox
        '
        Me.ComponentDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentDescription", True))
        Me.ComponentDescriptionTextBox.Location = New System.Drawing.Point(150, 427)
        Me.ComponentDescriptionTextBox.Name = "ComponentDescriptionTextBox"
        Me.ComponentDescriptionTextBox.ReadOnly = True
        Me.ComponentDescriptionTextBox.Size = New System.Drawing.Size(257, 20)
        Me.ComponentDescriptionTextBox.TabIndex = 39
        '
        'ComponentSerialNbTextBox
        '
        Me.ComponentSerialNbTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentSerialNb", True))
        Me.ComponentSerialNbTextBox.Location = New System.Drawing.Point(12, 557)
        Me.ComponentSerialNbTextBox.Name = "ComponentSerialNbTextBox"
        Me.ComponentSerialNbTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ComponentSerialNbTextBox.TabIndex = 43
        Me.ComponentSerialNbTextBox.Visible = False
        '
        'IgaReceiptNumberTextBox
        '
        Me.IgaReceiptNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "IgaReceiptNumber", True))
        Me.IgaReceiptNumberTextBox.Location = New System.Drawing.Point(150, 558)
        Me.IgaReceiptNumberTextBox.Name = "IgaReceiptNumberTextBox"
        Me.IgaReceiptNumberTextBox.ReadOnly = True
        Me.IgaReceiptNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.IgaReceiptNumberTextBox.TabIndex = 47
        '
        'SupplierLotNumberTextBox
        '
        Me.SupplierLotNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "SupplierLotNumber", True))
        Me.SupplierLotNumberTextBox.Location = New System.Drawing.Point(150, 584)
        Me.SupplierLotNumberTextBox.Name = "SupplierLotNumberTextBox"
        Me.SupplierLotNumberTextBox.ReadOnly = True
        Me.SupplierLotNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SupplierLotNumberTextBox.TabIndex = 49
        '
        'ManufacturerPartNumberTextBox
        '
        Me.ManufacturerPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ManufacturerPartNumber", True))
        Me.ManufacturerPartNumberTextBox.Location = New System.Drawing.Point(150, 610)
        Me.ManufacturerPartNumberTextBox.Name = "ManufacturerPartNumberTextBox"
        Me.ManufacturerPartNumberTextBox.ReadOnly = True
        Me.ManufacturerPartNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ManufacturerPartNumberTextBox.TabIndex = 51
        '
        'ManufacturerDateCodeTextBox
        '
        Me.ManufacturerDateCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ManufacturerDateCode", True))
        Me.ManufacturerDateCodeTextBox.Location = New System.Drawing.Point(150, 636)
        Me.ManufacturerDateCodeTextBox.Name = "ManufacturerDateCodeTextBox"
        Me.ManufacturerDateCodeTextBox.ReadOnly = True
        Me.ManufacturerDateCodeTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ManufacturerDateCodeTextBox.TabIndex = 53
        '
        'ReworkDescriptionTextBox
        '
        Me.ReworkDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ReworkDescription", True))
        Me.ReworkDescriptionTextBox.Location = New System.Drawing.Point(150, 662)
        Me.ReworkDescriptionTextBox.Name = "ReworkDescriptionTextBox"
        Me.ReworkDescriptionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ReworkDescriptionTextBox.TabIndex = 55
        '
        'ReworkDoneByTextBox
        '
        Me.ReworkDoneByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ReworkDoneBy", True))
        Me.ReworkDoneByTextBox.Location = New System.Drawing.Point(150, 688)
        Me.ReworkDoneByTextBox.Name = "ReworkDoneByTextBox"
        Me.ReworkDoneByTextBox.ReadOnly = True
        Me.ReworkDoneByTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ReworkDoneByTextBox.TabIndex = 57
        '
        'DefectDetailsTextBox
        '
        Me.DefectDetailsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DefectDetails", True))
        Me.DefectDetailsTextBox.Location = New System.Drawing.Point(150, 88)
        Me.DefectDetailsTextBox.Name = "DefectDetailsTextBox"
        Me.DefectDetailsTextBox.ReadOnly = True
        Me.DefectDetailsTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DefectDetailsTextBox.TabIndex = 63
        '
        'SolderWirePartNumberTextBox
        '
        Me.SolderWirePartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "SolderWirePartNumber", True))
        Me.SolderWirePartNumberTextBox.Location = New System.Drawing.Point(150, 453)
        Me.SolderWirePartNumberTextBox.Name = "SolderWirePartNumberTextBox"
        Me.SolderWirePartNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SolderWirePartNumberTextBox.TabIndex = 65
        '
        'SolderWireGRNTextBox
        '
        Me.SolderWireGRNTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "SolderWireGRN", True))
        Me.SolderWireGRNTextBox.Location = New System.Drawing.Point(150, 479)
        Me.SolderWireGRNTextBox.Name = "SolderWireGRNTextBox"
        Me.SolderWireGRNTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SolderWireGRNTextBox.TabIndex = 69
        '
        'FluxGRNTextBox
        '
        Me.FluxGRNTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "FluxGRN", True))
        Me.FluxGRNTextBox.Location = New System.Drawing.Point(150, 532)
        Me.FluxGRNTextBox.Name = "FluxGRNTextBox"
        Me.FluxGRNTextBox.Size = New System.Drawing.Size(200, 20)
        Me.FluxGRNTextBox.TabIndex = 71
        '
        'TblRejectionFlowBindingSource
        '
        Me.TblRejectionFlowBindingSource.DataMember = "TblRejectionFlow"
        Me.TblRejectionFlowBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'RejectionFlowIdTextBox
        '
        Me.RejectionFlowIdTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowBindingSource, "RejectionFlowId", True))
        Me.RejectionFlowIdTextBox.Location = New System.Drawing.Point(126, 703)
        Me.RejectionFlowIdTextBox.Name = "RejectionFlowIdTextBox"
        Me.RejectionFlowIdTextBox.ReadOnly = True
        Me.RejectionFlowIdTextBox.Size = New System.Drawing.Size(111, 20)
        Me.RejectionFlowIdTextBox.TabIndex = 72
        '
        'StageTextBox
        '
        Me.StageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowBindingSource, "Stage", True))
        Me.StageTextBox.Location = New System.Drawing.Point(147, 50)
        Me.StageTextBox.Name = "StageTextBox"
        Me.StageTextBox.ReadOnly = True
        Me.StageTextBox.Size = New System.Drawing.Size(200, 20)
        Me.StageTextBox.TabIndex = 76
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(147, 24)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SerialNumberTextBox.TabIndex = 78
        '
        'TblRejectionFlowRejectionsBindingSource1
        '
        Me.TblRejectionFlowRejectionsBindingSource1.DataMember = "FK_TblRejectionFlowRejections_TblRejectionFlow"
        Me.TblRejectionFlowRejectionsBindingSource1.DataSource = Me.TblRejectionFlowBindingSource
        '
        'ReworkDoneDateTextBox
        '
        Me.ReworkDoneDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource1, "ReworkDoneDate", True))
        Me.ReworkDoneDateTextBox.Location = New System.Drawing.Point(150, 714)
        Me.ReworkDoneDateTextBox.Name = "ReworkDoneDateTextBox"
        Me.ReworkDoneDateTextBox.ReadOnly = True
        Me.ReworkDoneDateTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ReworkDoneDateTextBox.TabIndex = 80
        '
        'DebugActionTextBox
        '
        Me.DebugActionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource1, "DebugAction", True))
        Me.DebugActionTextBox.Location = New System.Drawing.Point(150, 218)
        Me.DebugActionTextBox.Name = "DebugActionTextBox"
        Me.DebugActionTextBox.ReadOnly = True
        Me.DebugActionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DebugActionTextBox.TabIndex = 81
        '
        'RepairActionTextBox
        '
        Me.RepairActionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource1, "RepairAction", True))
        Me.RepairActionTextBox.Location = New System.Drawing.Point(150, 323)
        Me.RepairActionTextBox.Name = "RepairActionTextBox"
        Me.RepairActionTextBox.ReadOnly = True
        Me.RepairActionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.RepairActionTextBox.TabIndex = 82
        '
        'FluxPartNumberComboBox
        '
        Me.FluxPartNumberComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource1, "FluxPartNumber", True))
        Me.FluxPartNumberComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.FluxPartNumberComboBox.FormattingEnabled = True
        Me.FluxPartNumberComboBox.Location = New System.Drawing.Point(150, 505)
        Me.FluxPartNumberComboBox.Name = "FluxPartNumberComboBox"
        Me.FluxPartNumberComboBox.Size = New System.Drawing.Size(257, 21)
        Me.FluxPartNumberComboBox.TabIndex = 83
        '
        'ComponentPackageTextBox
        '
        Me.ComponentPackageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentPackage", True))
        Me.ComponentPackageTextBox.Location = New System.Drawing.Point(12, 531)
        Me.ComponentPackageTextBox.Name = "ComponentPackageTextBox"
        Me.ComponentPackageTextBox.ReadOnly = True
        Me.ComponentPackageTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ComponentPackageTextBox.TabIndex = 41
        Me.ComponentPackageTextBox.Visible = False
        '
        'TextBoxSerialNumberScan
        '
        Me.TextBoxSerialNumberScan.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxSerialNumberScan.Location = New System.Drawing.Point(185, 66)
        Me.TextBoxSerialNumberScan.Name = "TextBoxSerialNumberScan"
        Me.TextBoxSerialNumberScan.Size = New System.Drawing.Size(201, 20)
        Me.TextBoxSerialNumberScan.TabIndex = 84
        '
        'DataTableWorkOrderDetailsBindingSource
        '
        Me.DataTableWorkOrderDetailsBindingSource.DataMember = "DataTableWorkOrderDetails"
        Me.DataTableWorkOrderDetailsBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'DataTableWorkOrderDetailsTableAdapter
        '
        Me.DataTableWorkOrderDetailsTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(147, 76)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 86
        '
        'WorkOrderDateTextBox
        '
        Me.WorkOrderDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "WorkOrderDate", True))
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(147, 102)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(200, 20)
        Me.WorkOrderDateTextBox.TabIndex = 88
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(147, 128)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ProductCodeTextBox.TabIndex = 90
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(147, 154)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ProductDescriptionTextBox.TabIndex = 92
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "Project", True))
        Me.ProjectTextBox.Location = New System.Drawing.Point(147, 180)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ProjectTextBox.TabIndex = 94
        '
        'ProductIDTextBox
        '
        Me.ProductIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "ProductID", True))
        Me.ProductIDTextBox.Location = New System.Drawing.Point(243, 703)
        Me.ProductIDTextBox.Name = "ProductIDTextBox"
        Me.ProductIDTextBox.ReadOnly = True
        Me.ProductIDTextBox.Size = New System.Drawing.Size(87, 20)
        Me.ProductIDTextBox.TabIndex = 96
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(RejectGroupNumberLabel)
        Me.Panel1.Controls.Add(Me.FluxGRNTextBox)
        Me.Panel1.Controls.Add(FluxGRNLabel)
        Me.Panel1.Controls.Add(Me.SolderWireGRNTextBox)
        Me.Panel1.Controls.Add(SolderWireGRNLabel)
        Me.Panel1.Controls.Add(Me.SolderWirePartNumberTextBox)
        Me.Panel1.Controls.Add(SolderWirePartNumberLabel)
        Me.Panel1.Controls.Add(Me.DefectDetailsTextBox)
        Me.Panel1.Controls.Add(DefectDetailsLabel)
        Me.Panel1.Controls.Add(Me.ReworkDoneByTextBox)
        Me.Panel1.Controls.Add(ReworkDoneByLabel)
        Me.Panel1.Controls.Add(Me.ReworkDescriptionTextBox)
        Me.Panel1.Controls.Add(ReworkDescriptionLabel)
        Me.Panel1.Controls.Add(Me.ManufacturerDateCodeTextBox)
        Me.Panel1.Controls.Add(ManufacturerDateCodeLabel)
        Me.Panel1.Controls.Add(FluxPartNumberLabel)
        Me.Panel1.Controls.Add(Me.ManufacturerPartNumberTextBox)
        Me.Panel1.Controls.Add(Me.FluxPartNumberComboBox)
        Me.Panel1.Controls.Add(ManufacturerPartNumberLabel)
        Me.Panel1.Controls.Add(RepairActionLabel)
        Me.Panel1.Controls.Add(Me.SupplierLotNumberTextBox)
        Me.Panel1.Controls.Add(Me.RepairActionTextBox)
        Me.Panel1.Controls.Add(SupplierLotNumberLabel)
        Me.Panel1.Controls.Add(DebugActionLabel)
        Me.Panel1.Controls.Add(Me.IgaReceiptNumberTextBox)
        Me.Panel1.Controls.Add(Me.DebugActionTextBox)
        Me.Panel1.Controls.Add(IgaReceiptNumberLabel)
        Me.Panel1.Controls.Add(Me.TblRejectionFlowRejectionsBindingNavigator)
        Me.Panel1.Controls.Add(ReworkDoneDateLabel)
        Me.Panel1.Controls.Add(Me.ReworkDoneDateTextBox)
        Me.Panel1.Controls.Add(Me.ComponentDescriptionTextBox)
        Me.Panel1.Controls.Add(ComponentDescriptionLabel)
        Me.Panel1.Controls.Add(Me.ComponentPartNumberTextBox)
        Me.Panel1.Controls.Add(ComponentPartNumberLabel)
        Me.Panel1.Controls.Add(Me.ComponentLocationTextBox)
        Me.Panel1.Controls.Add(ComponentLocationLabel)
        Me.Panel1.Controls.Add(Me.RepairDescriptionTextBox)
        Me.Panel1.Controls.Add(RepairDescriptionLabel)
        Me.Panel1.Controls.Add(Me.DebugDateTextBox)
        Me.Panel1.Controls.Add(Me.RejectGroupNumberTextBox)
        Me.Panel1.Controls.Add(DebugDateLabel)
        Me.Panel1.Controls.Add(DefectCodeLabel)
        Me.Panel1.Controls.Add(Me.DebugByTextBox)
        Me.Panel1.Controls.Add(Me.DefectCodeTextBox)
        Me.Panel1.Controls.Add(DebugByLabel)
        Me.Panel1.Controls.Add(QuantityLabel)
        Me.Panel1.Controls.Add(Me.DebugDescriptionTextBox)
        Me.Panel1.Controls.Add(Me.QuantityTextBox)
        Me.Panel1.Controls.Add(DebugDescriptionLabel)
        Me.Panel1.Controls.Add(TechnologyLabel)
        Me.Panel1.Controls.Add(Me.RejectedDateTextBox)
        Me.Panel1.Controls.Add(Me.TechnologyTextBox)
        Me.Panel1.Controls.Add(RejectedDateLabel)
        Me.Panel1.Controls.Add(RejectedByLabel)
        Me.Panel1.Controls.Add(Me.RejectedByTextBox)
        Me.Panel1.Location = New System.Drawing.Point(492, 1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(423, 746)
        Me.Panel1.TabIndex = 97
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.SerialNumberTextBox)
        Me.Panel2.Controls.Add(SerialNumberLabel)
        Me.Panel2.Controls.Add(WorkOrderNumberLabel)
        Me.Panel2.Controls.Add(Me.StageTextBox)
        Me.Panel2.Controls.Add(Me.WorkOrderNumberTextBox)
        Me.Panel2.Controls.Add(StageLabel)
        Me.Panel2.Controls.Add(WorkOrderDateLabel)
        Me.Panel2.Controls.Add(Me.ProjectTextBox)
        Me.Panel2.Controls.Add(Me.WorkOrderDateTextBox)
        Me.Panel2.Controls.Add(ProjectLabel)
        Me.Panel2.Controls.Add(ProductCodeLabel)
        Me.Panel2.Controls.Add(Me.ProductDescriptionTextBox)
        Me.Panel2.Controls.Add(Me.ProductCodeTextBox)
        Me.Panel2.Controls.Add(ProductDescriptionLabel)
        Me.Panel2.Location = New System.Drawing.Point(53, 183)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(375, 225)
        Me.Panel2.TabIndex = 98
        '
        'FormRejectionFlowRework
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(927, 758)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(ProductIDLabel)
        Me.Controls.Add(Me.ProductIDTextBox)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.TextBoxSerialNumberScan)
        Me.Controls.Add(RejectionFlowIdLabel)
        Me.Controls.Add(Me.RejectionFlowIdTextBox)
        Me.Controls.Add(RejectionIdLabel)
        Me.Controls.Add(Me.RejectionIdTextBox)
        Me.Controls.Add(ComponentPackageLabel)
        Me.Controls.Add(Me.ComponentPackageTextBox)
        Me.Controls.Add(ComponentSerialNbLabel)
        Me.Controls.Add(Me.ComponentSerialNbTextBox)
        Me.Name = "FormRejectionFlowRework"
        Me.Text = "FormRejectionFlowRework"
        CType(Me.DataSetRejectionFlow, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRejectionFlowRejectionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRejectionFlowRejectionsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblRejectionFlowRejectionsBindingNavigator.ResumeLayout(False)
        Me.TblRejectionFlowRejectionsBindingNavigator.PerformLayout()
        CType(Me.TblRejectionFlowBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRejectionFlowRejectionsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataTableWorkOrderDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetRejectionFlow As DataSetRejectionFlow
    Friend WithEvents TblRejectionFlowRejectionsBindingSource As BindingSource
    Friend WithEvents TblRejectionFlowRejectionsTableAdapter As DataSetRejectionFlowTableAdapters.TblRejectionFlowRejectionsTableAdapter
    Friend WithEvents TableAdapterManager As DataSetRejectionFlowTableAdapters.TableAdapterManager
    Friend WithEvents TblRejectionFlowRejectionsBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TblRejectionFlowRejectionsBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents RejectionIdTextBox As TextBox
    Friend WithEvents RejectGroupNumberTextBox As TextBox
    Friend WithEvents DefectCodeTextBox As TextBox
    Friend WithEvents QuantityTextBox As TextBox
    Friend WithEvents TechnologyTextBox As TextBox
    Friend WithEvents RejectedByTextBox As TextBox
    Friend WithEvents RejectedDateTextBox As TextBox
    Friend WithEvents DebugDescriptionTextBox As TextBox
    Friend WithEvents DebugByTextBox As TextBox
    Friend WithEvents DebugDateTextBox As TextBox
    Friend WithEvents RepairDescriptionTextBox As TextBox
    Friend WithEvents ComponentLocationTextBox As TextBox
    Friend WithEvents ComponentPartNumberTextBox As TextBox
    Friend WithEvents ComponentDescriptionTextBox As TextBox
    Friend WithEvents ComponentSerialNbTextBox As TextBox
    Friend WithEvents IgaReceiptNumberTextBox As TextBox
    Friend WithEvents SupplierLotNumberTextBox As TextBox
    Friend WithEvents ManufacturerPartNumberTextBox As TextBox
    Friend WithEvents ManufacturerDateCodeTextBox As TextBox
    Friend WithEvents ReworkDescriptionTextBox As TextBox
    Friend WithEvents ReworkDoneByTextBox As TextBox
    Friend WithEvents DefectDetailsTextBox As TextBox
    Friend WithEvents SolderWirePartNumberTextBox As TextBox
    Friend WithEvents SolderWireGRNTextBox As TextBox
    Friend WithEvents FluxGRNTextBox As TextBox
    Friend WithEvents TblRejectionFlowTableAdapter As DataSetRejectionFlowTableAdapters.TblRejectionFlowTableAdapter
    Friend WithEvents TblRejectionFlowBindingSource As BindingSource
    Friend WithEvents RejectionFlowIdTextBox As TextBox
    Friend WithEvents StageTextBox As TextBox
    Friend WithEvents SerialNumberTextBox As TextBox
    Friend WithEvents TblRejectionFlowRejectionsBindingSource1 As BindingSource
    Friend WithEvents ReworkDoneDateTextBox As TextBox
    Friend WithEvents DebugActionTextBox As TextBox
    Friend WithEvents RepairActionTextBox As TextBox
    Friend WithEvents FluxPartNumberComboBox As ComboBox
    Friend WithEvents ComponentPackageTextBox As TextBox
    Friend WithEvents TextBoxSerialNumberScan As TextBox
    Friend WithEvents DataTableWorkOrderDetailsBindingSource As BindingSource
    Friend WithEvents DataTableWorkOrderDetailsTableAdapter As DataSetRejectionFlowTableAdapters.DataTableWorkOrderDetailsTableAdapter
    Friend WithEvents WorkOrderNumberTextBox As TextBox
    Friend WithEvents WorkOrderDateTextBox As TextBox
    Friend WithEvents ProductCodeTextBox As TextBox
    Friend WithEvents ProductDescriptionTextBox As TextBox
    Friend WithEvents ProjectTextBox As TextBox
    Friend WithEvents ProductIDTextBox As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
End Class
