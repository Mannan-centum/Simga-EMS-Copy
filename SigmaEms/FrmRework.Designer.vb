<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRework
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
        Dim RejectGroupNumberLabel As System.Windows.Forms.Label
        Dim DefectCodeLabel As System.Windows.Forms.Label
        Dim QuantityLabel As System.Windows.Forms.Label
        Dim TechnologyLabel As System.Windows.Forms.Label
        Dim RejectedByLabel As System.Windows.Forms.Label
        Dim RejectedDateLabel As System.Windows.Forms.Label
        Dim DebugActionLabel As System.Windows.Forms.Label
        Dim DebugDescriptionLabel As System.Windows.Forms.Label
        Dim DebugByLabel As System.Windows.Forms.Label
        Dim DebugDateLabel As System.Windows.Forms.Label
        Dim RepairActionLabel As System.Windows.Forms.Label
        Dim RepairDescriptionLabel As System.Windows.Forms.Label
        Dim ComponentLocationLabel As System.Windows.Forms.Label
        Dim ComponentPartNumberLabel As System.Windows.Forms.Label
        Dim ComponentDescriptionLabel As System.Windows.Forms.Label
        Dim ComponentPackageLabel As System.Windows.Forms.Label
        Dim ComponentSerialNbLabel As System.Windows.Forms.Label
        Dim ManufacturerPartNumberLabel As System.Windows.Forms.Label
        Dim ManufacturerDateCodeLabel As System.Windows.Forms.Label
        Dim ReworkDescriptionLabel As System.Windows.Forms.Label
        Dim ReworkDoneByLabel As System.Windows.Forms.Label
        Dim ReworkDoneDateLabel As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim WorkOrderDateLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim OperationSequenceNumberLabel As System.Windows.Forms.Label
        Dim OperationNameLabel As System.Windows.Forms.Label
        Dim StageLabel As System.Windows.Forms.Label
        Dim SerialNumberLabel As System.Windows.Forms.Label
        Dim OperatorLabel As System.Windows.Forms.Label
        Dim OutDateTimeLabel As System.Windows.Forms.Label
        Dim ScrapDeclaredLabel As System.Windows.Forms.Label
        Dim IgaReceiptNumberLabel As System.Windows.Forms.Label
        Dim SupplierLotNumberLabel As System.Windows.Forms.Label
        Dim AfterReworkInspectionRemarksLabel As System.Windows.Forms.Label
        Dim AfterReworkInspectedByLabel As System.Windows.Forms.Label
        Dim AfterReworkInspectedDateLabel As System.Windows.Forms.Label
        Dim AfterReworkInspectionResultLabel As System.Windows.Forms.Label
        Dim SolderWirePartNumberLabel As System.Windows.Forms.Label
        Dim FluxPartNumberLabel As System.Windows.Forms.Label
        Dim SolderWireGRNLabel As System.Windows.Forms.Label
        Dim FluxGRNLabel As System.Windows.Forms.Label
        Dim PCBPartNOLabel As System.Windows.Forms.Label
        Dim Label9 As System.Windows.Forms.Label
        Dim Label10 As System.Windows.Forms.Label
        Dim Label8 As System.Windows.Forms.Label
        Dim Label7 As System.Windows.Forms.Label
        Dim QualityInspectionRemarksLabel As System.Windows.Forms.Label
        Dim Label12 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRework))
        Me.ReworkBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.ReworkBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ReworkBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.WoOpSlNbRejectIDTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbIDTextBox = New System.Windows.Forms.TextBox()
        Me.RejectGroupNumberTextBox = New System.Windows.Forms.TextBox()
        Me.DefectCodeTextBox = New System.Windows.Forms.TextBox()
        Me.QuantityTextBox = New System.Windows.Forms.TextBox()
        Me.TechnologyTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedByTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedDateTextBox = New System.Windows.Forms.TextBox()
        Me.DebugActionTextBox = New System.Windows.Forms.TextBox()
        Me.DebugDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.DebugByTextBox = New System.Windows.Forms.TextBox()
        Me.DebugDateTextBox = New System.Windows.Forms.TextBox()
        Me.RepairActionTextBox = New System.Windows.Forms.TextBox()
        Me.RepairDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentLocationTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentSerialNbTextBox = New System.Windows.Forms.TextBox()
        Me.ManufacturerPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ManufacturerDateCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ReworkDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ReworkDoneByTextBox = New System.Windows.Forms.TextBox()
        Me.ReworkDoneDateTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtfluxPartNo = New System.Windows.Forms.TextBox()
        Me.lnkChecklist = New System.Windows.Forms.LinkLabel()
        Me.SolderWireGRNTextBox = New System.Windows.Forms.TextBox()
        Me.FluxGRNTextBox = New System.Windows.Forms.TextBox()
        Me.SolderWirePartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.SupplierLotNumberTextBox = New System.Windows.Forms.TextBox()
        Me.IgaReceiptNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ScrapDeclaredCheckBox = New System.Windows.Forms.CheckBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderInfoForASerialNbBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderDateTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ProjectTextBox = New System.Windows.Forms.TextBox()
        Me.OperationSequenceNumberTextBox = New System.Windows.Forms.TextBox()
        Me.OperationNameTextBox = New System.Windows.Forms.TextBox()
        Me.StageTextBox = New System.Windows.Forms.TextBox()
        Me.SerialNumberTextBox = New System.Windows.Forms.TextBox()
        Me.OperatorTextBox = New System.Windows.Forms.TextBox()
        Me.OutDateTimeTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbIDTextBox1 = New System.Windows.Forms.TextBox()
        Me.txtScanReplacementComp = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.AfterReworkInspectionRemarksTextBox = New System.Windows.Forms.TextBox()
        Me.AfterReworkInspectedByTextBox = New System.Windows.Forms.TextBox()
        Me.AfterReworkInspectedDateTextBox = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.AfterReworkInspectionResultComboBox = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.PCBPartNOTextBox = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.DataSetPp = New SigmaEms.DataSetPp()
        Me.BomPrdNameListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BomPrdNameListTableAdapter = New SigmaEms.DataSetPpTableAdapters.BomPrdNameListTableAdapter()
        Me.TableAdapterManager1 = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.ReworkStageIn = New System.Windows.Forms.Button()
        Me.ReworkOut = New System.Windows.Forms.Button()
        Me.ComponentPackageTextBox = New System.Windows.Forms.TextBox()
        Me.ChangeSubAssembly = New System.Windows.Forms.Button()
        Me.PanelDefectiveComponent = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.QualityInspectionResultComboBox = New System.Windows.Forms.ComboBox()
        Me.EngineeringInspectionResultComboBox = New System.Windows.Forms.ComboBox()
        Me.EngineeringInspectionRemarksTextBox = New System.Windows.Forms.TextBox()
        Me.EngineeringInspectionApprovedByTextBox = New System.Windows.Forms.TextBox()
        Me.QualityInspectionRemarksTextBox = New System.Windows.Forms.TextBox()
        Me.QualityInspectionApprovedByTextBox = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ReworkTableAdapter = New SigmaEms.DataSetPPCTableAdapters.ReworkTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.WorkOrderInfoForASerialNbTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderInfoForASerialNbTableAdapter()
        Me.LinkedSubAssySerialNbsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LinkedSubAssySerialNbsTableAdapter = New SigmaEms.DataSetPPCTableAdapters.LinkedSubAssySerialNbsTableAdapter()
        Me.MSLCompOtimTextBox = New System.Windows.Forms.TextBox()
        Me.MSLHoursTextBox = New System.Windows.Forms.TextBox()
        Me.MSLOidTextBox = New System.Windows.Forms.TextBox()
        Me.MSLCompCtimTextBox = New System.Windows.Forms.TextBox()
        RejectGroupNumberLabel = New System.Windows.Forms.Label()
        DefectCodeLabel = New System.Windows.Forms.Label()
        QuantityLabel = New System.Windows.Forms.Label()
        TechnologyLabel = New System.Windows.Forms.Label()
        RejectedByLabel = New System.Windows.Forms.Label()
        RejectedDateLabel = New System.Windows.Forms.Label()
        DebugActionLabel = New System.Windows.Forms.Label()
        DebugDescriptionLabel = New System.Windows.Forms.Label()
        DebugByLabel = New System.Windows.Forms.Label()
        DebugDateLabel = New System.Windows.Forms.Label()
        RepairActionLabel = New System.Windows.Forms.Label()
        RepairDescriptionLabel = New System.Windows.Forms.Label()
        ComponentLocationLabel = New System.Windows.Forms.Label()
        ComponentPartNumberLabel = New System.Windows.Forms.Label()
        ComponentDescriptionLabel = New System.Windows.Forms.Label()
        ComponentPackageLabel = New System.Windows.Forms.Label()
        ComponentSerialNbLabel = New System.Windows.Forms.Label()
        ManufacturerPartNumberLabel = New System.Windows.Forms.Label()
        ManufacturerDateCodeLabel = New System.Windows.Forms.Label()
        ReworkDescriptionLabel = New System.Windows.Forms.Label()
        ReworkDoneByLabel = New System.Windows.Forms.Label()
        ReworkDoneDateLabel = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        WorkOrderDateLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        OperationSequenceNumberLabel = New System.Windows.Forms.Label()
        OperationNameLabel = New System.Windows.Forms.Label()
        StageLabel = New System.Windows.Forms.Label()
        SerialNumberLabel = New System.Windows.Forms.Label()
        OperatorLabel = New System.Windows.Forms.Label()
        OutDateTimeLabel = New System.Windows.Forms.Label()
        ScrapDeclaredLabel = New System.Windows.Forms.Label()
        IgaReceiptNumberLabel = New System.Windows.Forms.Label()
        SupplierLotNumberLabel = New System.Windows.Forms.Label()
        AfterReworkInspectionRemarksLabel = New System.Windows.Forms.Label()
        AfterReworkInspectedByLabel = New System.Windows.Forms.Label()
        AfterReworkInspectedDateLabel = New System.Windows.Forms.Label()
        AfterReworkInspectionResultLabel = New System.Windows.Forms.Label()
        SolderWirePartNumberLabel = New System.Windows.Forms.Label()
        FluxPartNumberLabel = New System.Windows.Forms.Label()
        SolderWireGRNLabel = New System.Windows.Forms.Label()
        FluxGRNLabel = New System.Windows.Forms.Label()
        PCBPartNOLabel = New System.Windows.Forms.Label()
        Label9 = New System.Windows.Forms.Label()
        Label10 = New System.Windows.Forms.Label()
        Label8 = New System.Windows.Forms.Label()
        Label7 = New System.Windows.Forms.Label()
        QualityInspectionRemarksLabel = New System.Windows.Forms.Label()
        Label12 = New System.Windows.Forms.Label()
        CType(Me.ReworkBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ReworkBindingNavigator.SuspendLayout()
        CType(Me.ReworkBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BomPrdNameListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDefectiveComponent.SuspendLayout()
        CType(Me.LinkedSubAssySerialNbsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RejectGroupNumberLabel
        '
        RejectGroupNumberLabel.AutoSize = True
        RejectGroupNumberLabel.Location = New System.Drawing.Point(32, 31)
        RejectGroupNumberLabel.Name = "RejectGroupNumberLabel"
        RejectGroupNumberLabel.Size = New System.Drawing.Size(127, 13)
        RejectGroupNumberLabel.TabIndex = 5
        RejectGroupNumberLabel.Text = "Rejection Group Number:"
        '
        'DefectCodeLabel
        '
        DefectCodeLabel.AutoSize = True
        DefectCodeLabel.Location = New System.Drawing.Point(89, 57)
        DefectCodeLabel.Name = "DefectCodeLabel"
        DefectCodeLabel.Size = New System.Drawing.Size(70, 13)
        DefectCodeLabel.TabIndex = 7
        DefectCodeLabel.Text = "Defect Code:"
        '
        'QuantityLabel
        '
        QuantityLabel.AutoSize = True
        QuantityLabel.Location = New System.Drawing.Point(110, 83)
        QuantityLabel.Name = "QuantityLabel"
        QuantityLabel.Size = New System.Drawing.Size(49, 13)
        QuantityLabel.TabIndex = 9
        QuantityLabel.Text = "Quantity:"
        '
        'TechnologyLabel
        '
        TechnologyLabel.AutoSize = True
        TechnologyLabel.Location = New System.Drawing.Point(93, 109)
        TechnologyLabel.Name = "TechnologyLabel"
        TechnologyLabel.Size = New System.Drawing.Size(66, 13)
        TechnologyLabel.TabIndex = 11
        TechnologyLabel.Text = "Technology:"
        '
        'RejectedByLabel
        '
        RejectedByLabel.AutoSize = True
        RejectedByLabel.Location = New System.Drawing.Point(91, 135)
        RejectedByLabel.Name = "RejectedByLabel"
        RejectedByLabel.Size = New System.Drawing.Size(68, 13)
        RejectedByLabel.TabIndex = 13
        RejectedByLabel.Text = "Rejected By:"
        '
        'RejectedDateLabel
        '
        RejectedDateLabel.AutoSize = True
        RejectedDateLabel.Location = New System.Drawing.Point(80, 161)
        RejectedDateLabel.Name = "RejectedDateLabel"
        RejectedDateLabel.Size = New System.Drawing.Size(79, 13)
        RejectedDateLabel.TabIndex = 15
        RejectedDateLabel.Text = "Rejected Date:"
        '
        'DebugActionLabel
        '
        DebugActionLabel.AutoSize = True
        DebugActionLabel.Location = New System.Drawing.Point(84, 187)
        DebugActionLabel.Name = "DebugActionLabel"
        DebugActionLabel.Size = New System.Drawing.Size(75, 13)
        DebugActionLabel.TabIndex = 17
        DebugActionLabel.Text = "Debug Action:"
        '
        'DebugDescriptionLabel
        '
        DebugDescriptionLabel.AutoSize = True
        DebugDescriptionLabel.Location = New System.Drawing.Point(61, 214)
        DebugDescriptionLabel.Name = "DebugDescriptionLabel"
        DebugDescriptionLabel.Size = New System.Drawing.Size(98, 13)
        DebugDescriptionLabel.TabIndex = 19
        DebugDescriptionLabel.Text = "Debug Description:"
        '
        'DebugByLabel
        '
        DebugByLabel.AutoSize = True
        DebugByLabel.Location = New System.Drawing.Point(102, 240)
        DebugByLabel.Name = "DebugByLabel"
        DebugByLabel.Size = New System.Drawing.Size(57, 13)
        DebugByLabel.TabIndex = 21
        DebugByLabel.Text = "Debug By:"
        '
        'DebugDateLabel
        '
        DebugDateLabel.AutoSize = True
        DebugDateLabel.Location = New System.Drawing.Point(91, 266)
        DebugDateLabel.Name = "DebugDateLabel"
        DebugDateLabel.Size = New System.Drawing.Size(68, 13)
        DebugDateLabel.TabIndex = 23
        DebugDateLabel.Text = "Debug Date:"
        '
        'RepairActionLabel
        '
        RepairActionLabel.AutoSize = True
        RepairActionLabel.Location = New System.Drawing.Point(85, 292)
        RepairActionLabel.Name = "RepairActionLabel"
        RepairActionLabel.Size = New System.Drawing.Size(74, 13)
        RepairActionLabel.TabIndex = 25
        RepairActionLabel.Text = "Repair Action:"
        '
        'RepairDescriptionLabel
        '
        RepairDescriptionLabel.AutoSize = True
        RepairDescriptionLabel.Location = New System.Drawing.Point(14, 319)
        RepairDescriptionLabel.Name = "RepairDescriptionLabel"
        RepairDescriptionLabel.Size = New System.Drawing.Size(145, 13)
        RepairDescriptionLabel.TabIndex = 27
        RepairDescriptionLabel.Text = "Repair Description: (Optional)"
        '
        'ComponentLocationLabel
        '
        ComponentLocationLabel.AutoSize = True
        ComponentLocationLabel.Location = New System.Drawing.Point(51, 345)
        ComponentLocationLabel.Name = "ComponentLocationLabel"
        ComponentLocationLabel.Size = New System.Drawing.Size(108, 13)
        ComponentLocationLabel.TabIndex = 29
        ComponentLocationLabel.Text = "Component Location:"
        '
        'ComponentPartNumberLabel
        '
        ComponentPartNumberLabel.AutoSize = True
        ComponentPartNumberLabel.Location = New System.Drawing.Point(33, 371)
        ComponentPartNumberLabel.Name = "ComponentPartNumberLabel"
        ComponentPartNumberLabel.Size = New System.Drawing.Size(126, 13)
        ComponentPartNumberLabel.TabIndex = 31
        ComponentPartNumberLabel.Text = "Component Part Number:"
        '
        'ComponentDescriptionLabel
        '
        ComponentDescriptionLabel.AutoSize = True
        ComponentDescriptionLabel.Location = New System.Drawing.Point(39, 397)
        ComponentDescriptionLabel.Name = "ComponentDescriptionLabel"
        ComponentDescriptionLabel.Size = New System.Drawing.Size(120, 13)
        ComponentDescriptionLabel.TabIndex = 33
        ComponentDescriptionLabel.Text = "Component Description:"
        '
        'ComponentPackageLabel
        '
        ComponentPackageLabel.AutoSize = True
        ComponentPackageLabel.Location = New System.Drawing.Point(843, 633)
        ComponentPackageLabel.Name = "ComponentPackageLabel"
        ComponentPackageLabel.Size = New System.Drawing.Size(110, 13)
        ComponentPackageLabel.TabIndex = 35
        ComponentPackageLabel.Text = "Component Package:"
        ComponentPackageLabel.Visible = False
        '
        'ComponentSerialNbLabel
        '
        ComponentSerialNbLabel.AutoSize = True
        ComponentSerialNbLabel.Location = New System.Drawing.Point(834, 668)
        ComponentSerialNbLabel.Name = "ComponentSerialNbLabel"
        ComponentSerialNbLabel.Size = New System.Drawing.Size(110, 13)
        ComponentSerialNbLabel.TabIndex = 37
        ComponentSerialNbLabel.Text = "Component Serial No."
        ComponentSerialNbLabel.Visible = False
        '
        'ManufacturerPartNumberLabel
        '
        ManufacturerPartNumberLabel.AutoSize = True
        ManufacturerPartNumberLabel.Location = New System.Drawing.Point(24, 570)
        ManufacturerPartNumberLabel.Name = "ManufacturerPartNumberLabel"
        ManufacturerPartNumberLabel.Size = New System.Drawing.Size(135, 13)
        ManufacturerPartNumberLabel.TabIndex = 41
        ManufacturerPartNumberLabel.Text = "Manufacturer Part Number:"
        '
        'ManufacturerDateCodeLabel
        '
        ManufacturerDateCodeLabel.AutoSize = True
        ManufacturerDateCodeLabel.Location = New System.Drawing.Point(32, 595)
        ManufacturerDateCodeLabel.Name = "ManufacturerDateCodeLabel"
        ManufacturerDateCodeLabel.Size = New System.Drawing.Size(127, 13)
        ManufacturerDateCodeLabel.TabIndex = 43
        ManufacturerDateCodeLabel.Text = "Manufacturer Date Code:"
        '
        'ReworkDescriptionLabel
        '
        ReworkDescriptionLabel.AutoSize = True
        ReworkDescriptionLabel.Location = New System.Drawing.Point(56, 622)
        ReworkDescriptionLabel.Name = "ReworkDescriptionLabel"
        ReworkDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ReworkDescriptionLabel.TabIndex = 45
        ReworkDescriptionLabel.Text = "Rework Description:"
        '
        'ReworkDoneByLabel
        '
        ReworkDoneByLabel.AutoSize = True
        ReworkDoneByLabel.Location = New System.Drawing.Point(68, 670)
        ReworkDoneByLabel.Name = "ReworkDoneByLabel"
        ReworkDoneByLabel.Size = New System.Drawing.Size(91, 13)
        ReworkDoneByLabel.TabIndex = 47
        ReworkDoneByLabel.Text = "Rework Done By:"
        '
        'ReworkDoneDateLabel
        '
        ReworkDoneDateLabel.AutoSize = True
        ReworkDoneDateLabel.Location = New System.Drawing.Point(57, 694)
        ReworkDoneDateLabel.Name = "ReworkDoneDateLabel"
        ReworkDoneDateLabel.Size = New System.Drawing.Size(102, 13)
        ReworkDoneDateLabel.TabIndex = 49
        ReworkDoneDateLabel.Text = "Rework Done Date:"
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(12, 41)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 0
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(26, 67)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 2
        WorkOrderDateLabel.Text = "Work Order Date:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(42, 93)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 4
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(14, 119)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 6
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(74, 145)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 8
        ProjectLabel.Text = "Project:"
        '
        'OperationSequenceNumberLabel
        '
        OperationSequenceNumberLabel.AutoSize = True
        OperationSequenceNumberLabel.Location = New System.Drawing.Point(22, 171)
        OperationSequenceNumberLabel.Name = "OperationSequenceNumberLabel"
        OperationSequenceNumberLabel.Size = New System.Drawing.Size(95, 13)
        OperationSequenceNumberLabel.TabIndex = 10
        OperationSequenceNumberLabel.Text = "Operation Seq No."
        '
        'OperationNameLabel
        '
        OperationNameLabel.AutoSize = True
        OperationNameLabel.Location = New System.Drawing.Point(30, 197)
        OperationNameLabel.Name = "OperationNameLabel"
        OperationNameLabel.Size = New System.Drawing.Size(87, 13)
        OperationNameLabel.TabIndex = 12
        OperationNameLabel.Text = "Operation Name:"
        '
        'StageLabel
        '
        StageLabel.AutoSize = True
        StageLabel.Location = New System.Drawing.Point(79, 223)
        StageLabel.Name = "StageLabel"
        StageLabel.Size = New System.Drawing.Size(38, 13)
        StageLabel.TabIndex = 14
        StageLabel.Text = "Stage:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(41, 249)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 16
        SerialNumberLabel.Text = "Serial Number:"
        '
        'OperatorLabel
        '
        OperatorLabel.AutoSize = True
        OperatorLabel.Location = New System.Drawing.Point(66, 275)
        OperatorLabel.Name = "OperatorLabel"
        OperatorLabel.Size = New System.Drawing.Size(51, 13)
        OperatorLabel.TabIndex = 18
        OperatorLabel.Text = "Operator:"
        '
        'OutDateTimeLabel
        '
        OutDateTimeLabel.AutoSize = True
        OutDateTimeLabel.Location = New System.Drawing.Point(38, 301)
        OutDateTimeLabel.Name = "OutDateTimeLabel"
        OutDateTimeLabel.Size = New System.Drawing.Size(79, 13)
        OutDateTimeLabel.TabIndex = 20
        OutDateTimeLabel.Text = "Out Date Time:"
        '
        'ScrapDeclaredLabel
        '
        ScrapDeclaredLabel.AutoSize = True
        ScrapDeclaredLabel.Location = New System.Drawing.Point(75, 647)
        ScrapDeclaredLabel.Name = "ScrapDeclaredLabel"
        ScrapDeclaredLabel.Size = New System.Drawing.Size(84, 13)
        ScrapDeclaredLabel.TabIndex = 50
        ScrapDeclaredLabel.Text = "Scrap Declared:"
        '
        'IgaReceiptNumberLabel
        '
        IgaReceiptNumberLabel.AutoSize = True
        IgaReceiptNumberLabel.Location = New System.Drawing.Point(28, 517)
        IgaReceiptNumberLabel.Name = "IgaReceiptNumberLabel"
        IgaReceiptNumberLabel.Size = New System.Drawing.Size(131, 13)
        IgaReceiptNumberLabel.TabIndex = 50
        IgaReceiptNumberLabel.Text = "Component GRN Number:"
        '
        'SupplierLotNumberLabel
        '
        SupplierLotNumberLabel.AutoSize = True
        SupplierLotNumberLabel.Location = New System.Drawing.Point(53, 543)
        SupplierLotNumberLabel.Name = "SupplierLotNumberLabel"
        SupplierLotNumberLabel.Size = New System.Drawing.Size(106, 13)
        SupplierLotNumberLabel.TabIndex = 51
        SupplierLotNumberLabel.Text = "Supplier Lot Number:"
        '
        'AfterReworkInspectionRemarksLabel
        '
        AfterReworkInspectionRemarksLabel.AutoSize = True
        AfterReworkInspectionRemarksLabel.Location = New System.Drawing.Point(8, 46)
        AfterReworkInspectionRemarksLabel.Name = "AfterReworkInspectionRemarksLabel"
        AfterReworkInspectionRemarksLabel.Size = New System.Drawing.Size(104, 13)
        AfterReworkInspectionRemarksLabel.TabIndex = 57
        AfterReworkInspectionRemarksLabel.Text = "Inspection Remarks:"
        '
        'AfterReworkInspectedByLabel
        '
        AfterReworkInspectedByLabel.AutoSize = True
        AfterReworkInspectedByLabel.Location = New System.Drawing.Point(40, 71)
        AfterReworkInspectedByLabel.Name = "AfterReworkInspectedByLabel"
        AfterReworkInspectedByLabel.Size = New System.Drawing.Size(72, 13)
        AfterReworkInspectedByLabel.TabIndex = 58
        AfterReworkInspectedByLabel.Text = "Inspected By:"
        '
        'AfterReworkInspectedDateLabel
        '
        AfterReworkInspectedDateLabel.AutoSize = True
        AfterReworkInspectedDateLabel.Location = New System.Drawing.Point(29, 97)
        AfterReworkInspectedDateLabel.Name = "AfterReworkInspectedDateLabel"
        AfterReworkInspectedDateLabel.Size = New System.Drawing.Size(83, 13)
        AfterReworkInspectedDateLabel.TabIndex = 59
        AfterReworkInspectedDateLabel.Text = "Inspected Date:"
        '
        'AfterReworkInspectionResultLabel
        '
        AfterReworkInspectionResultLabel.AutoSize = True
        AfterReworkInspectionResultLabel.Location = New System.Drawing.Point(20, 19)
        AfterReworkInspectionResultLabel.Name = "AfterReworkInspectionResultLabel"
        AfterReworkInspectionResultLabel.Size = New System.Drawing.Size(92, 13)
        AfterReworkInspectionResultLabel.TabIndex = 60
        AfterReworkInspectionResultLabel.Text = "Inspection Result:"
        '
        'SolderWirePartNumberLabel
        '
        SolderWirePartNumberLabel.AutoSize = True
        SolderWirePartNumberLabel.Location = New System.Drawing.Point(32, 423)
        SolderWirePartNumberLabel.Name = "SolderWirePartNumberLabel"
        SolderWirePartNumberLabel.Size = New System.Drawing.Size(127, 13)
        SolderWirePartNumberLabel.TabIndex = 56
        SolderWirePartNumberLabel.Text = "Solder Wire Part Number:"
        '
        'FluxPartNumberLabel
        '
        FluxPartNumberLabel.AutoSize = True
        FluxPartNumberLabel.Location = New System.Drawing.Point(68, 468)
        FluxPartNumberLabel.Name = "FluxPartNumberLabel"
        FluxPartNumberLabel.Size = New System.Drawing.Size(91, 13)
        FluxPartNumberLabel.TabIndex = 57
        FluxPartNumberLabel.Text = "Flux Part Number:"
        '
        'SolderWireGRNLabel
        '
        SolderWireGRNLabel.AutoSize = True
        SolderWireGRNLabel.Location = New System.Drawing.Point(67, 446)
        SolderWireGRNLabel.Name = "SolderWireGRNLabel"
        SolderWireGRNLabel.Size = New System.Drawing.Size(92, 13)
        SolderWireGRNLabel.TabIndex = 62
        SolderWireGRNLabel.Text = "Solder Wire GRN:"
        '
        'FluxGRNLabel
        '
        FluxGRNLabel.AutoSize = True
        FluxGRNLabel.Location = New System.Drawing.Point(103, 495)
        FluxGRNLabel.Name = "FluxGRNLabel"
        FluxGRNLabel.Size = New System.Drawing.Size(56, 13)
        FluxGRNLabel.TabIndex = 63
        FluxGRNLabel.Text = "Flux GRN:"
        '
        'PCBPartNOLabel
        '
        PCBPartNOLabel.AutoSize = True
        PCBPartNOLabel.Location = New System.Drawing.Point(35, 30)
        PCBPartNOLabel.Name = "PCBPartNOLabel"
        PCBPartNOLabel.Size = New System.Drawing.Size(69, 13)
        PCBPartNOLabel.TabIndex = 63
        PCBPartNOLabel.Text = "PCBPart NO:"
        '
        'Label9
        '
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(45, 204)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(71, 13)
        Label9.TabIndex = 68
        Label9.Text = "Approved By:"
        '
        'Label10
        '
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(24, 178)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(92, 13)
        Label10.TabIndex = 66
        Label10.Text = "Inspection Result:"
        '
        'Label8
        '
        Label8.AutoSize = True
        Label8.Location = New System.Drawing.Point(45, 104)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(71, 13)
        Label8.TabIndex = 63
        Label8.Text = "Approved By:"
        '
        'Label7
        '
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(24, 78)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(92, 13)
        Label7.TabIndex = 61
        Label7.Text = "Inspection Result:"
        '
        'QualityInspectionRemarksLabel
        '
        QualityInspectionRemarksLabel.AutoSize = True
        QualityInspectionRemarksLabel.Location = New System.Drawing.Point(61, 237)
        QualityInspectionRemarksLabel.Name = "QualityInspectionRemarksLabel"
        QualityInspectionRemarksLabel.Size = New System.Drawing.Size(55, 13)
        QualityInspectionRemarksLabel.TabIndex = 70
        QualityInspectionRemarksLabel.Text = " Remarks:"
        AddHandler QualityInspectionRemarksLabel.Click, AddressOf Me.QualityInspectionRemarksLabel_Click
        '
        'Label12
        '
        Label12.AutoSize = True
        Label12.Location = New System.Drawing.Point(61, 127)
        Label12.Name = "Label12"
        Label12.Size = New System.Drawing.Size(55, 13)
        Label12.TabIndex = 75
        Label12.Text = " Remarks:"
        '
        'ReworkBindingNavigator
        '
        Me.ReworkBindingNavigator.AddNewItem = Nothing
        Me.ReworkBindingNavigator.BindingSource = Me.ReworkBindingSource
        Me.ReworkBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ReworkBindingNavigator.DeleteItem = Nothing
        Me.ReworkBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ReworkBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ReworkBindingNavigatorSaveItem})
        Me.ReworkBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ReworkBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ReworkBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ReworkBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ReworkBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ReworkBindingNavigator.Name = "ReworkBindingNavigator"
        Me.ReworkBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.ReworkBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ReworkBindingNavigator.Size = New System.Drawing.Size(457, 31)
        Me.ReworkBindingNavigator.TabIndex = 0
        Me.ReworkBindingNavigator.Text = "BindingNavigator1"
        '
        'ReworkBindingSource
        '
        Me.ReworkBindingSource.DataMember = "Rework"
        Me.ReworkBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 28)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 31)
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
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'ReworkBindingNavigatorSaveItem
        '
        Me.ReworkBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ReworkBindingNavigatorSaveItem.Image = CType(resources.GetObject("ReworkBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ReworkBindingNavigatorSaveItem.Name = "ReworkBindingNavigatorSaveItem"
        Me.ReworkBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.ReworkBindingNavigatorSaveItem.Text = "Save Data"
        '
        'WoOpSlNbRejectIDTextBox
        '
        Me.WoOpSlNbRejectIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "WoOpSlNbRejectID", True))
        Me.WoOpSlNbRejectIDTextBox.Location = New System.Drawing.Point(326, 54)
        Me.WoOpSlNbRejectIDTextBox.Name = "WoOpSlNbRejectIDTextBox"
        Me.WoOpSlNbRejectIDTextBox.Size = New System.Drawing.Size(26, 20)
        Me.WoOpSlNbRejectIDTextBox.TabIndex = 2
        Me.WoOpSlNbRejectIDTextBox.TabStop = False
        '
        'WorkOrderOpSerialNbIDTextBox
        '
        Me.WorkOrderOpSerialNbIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "WorkOrderOpSerialNbID", True))
        Me.WorkOrderOpSerialNbIDTextBox.Location = New System.Drawing.Point(363, 54)
        Me.WorkOrderOpSerialNbIDTextBox.Name = "WorkOrderOpSerialNbIDTextBox"
        Me.WorkOrderOpSerialNbIDTextBox.Size = New System.Drawing.Size(29, 20)
        Me.WorkOrderOpSerialNbIDTextBox.TabIndex = 4
        Me.WorkOrderOpSerialNbIDTextBox.TabStop = False
        '
        'RejectGroupNumberTextBox
        '
        Me.RejectGroupNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RejectGroupNumber", True))
        Me.RejectGroupNumberTextBox.Location = New System.Drawing.Point(160, 28)
        Me.RejectGroupNumberTextBox.Name = "RejectGroupNumberTextBox"
        Me.RejectGroupNumberTextBox.ReadOnly = True
        Me.RejectGroupNumberTextBox.Size = New System.Drawing.Size(50, 20)
        Me.RejectGroupNumberTextBox.TabIndex = 6
        Me.RejectGroupNumberTextBox.TabStop = False
        '
        'DefectCodeTextBox
        '
        Me.DefectCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DefectCode", True))
        Me.DefectCodeTextBox.Location = New System.Drawing.Point(160, 54)
        Me.DefectCodeTextBox.Name = "DefectCodeTextBox"
        Me.DefectCodeTextBox.ReadOnly = True
        Me.DefectCodeTextBox.Size = New System.Drawing.Size(284, 20)
        Me.DefectCodeTextBox.TabIndex = 8
        Me.DefectCodeTextBox.TabStop = False
        '
        'QuantityTextBox
        '
        Me.QuantityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "Quantity", True))
        Me.QuantityTextBox.Location = New System.Drawing.Point(160, 80)
        Me.QuantityTextBox.Name = "QuantityTextBox"
        Me.QuantityTextBox.ReadOnly = True
        Me.QuantityTextBox.Size = New System.Drawing.Size(50, 20)
        Me.QuantityTextBox.TabIndex = 10
        Me.QuantityTextBox.TabStop = False
        '
        'TechnologyTextBox
        '
        Me.TechnologyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "Technology", True))
        Me.TechnologyTextBox.Location = New System.Drawing.Point(160, 106)
        Me.TechnologyTextBox.Name = "TechnologyTextBox"
        Me.TechnologyTextBox.ReadOnly = True
        Me.TechnologyTextBox.Size = New System.Drawing.Size(232, 20)
        Me.TechnologyTextBox.TabIndex = 12
        Me.TechnologyTextBox.TabStop = False
        '
        'RejectedByTextBox
        '
        Me.RejectedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RejectedBy", True))
        Me.RejectedByTextBox.Location = New System.Drawing.Point(160, 132)
        Me.RejectedByTextBox.Name = "RejectedByTextBox"
        Me.RejectedByTextBox.ReadOnly = True
        Me.RejectedByTextBox.Size = New System.Drawing.Size(155, 20)
        Me.RejectedByTextBox.TabIndex = 14
        Me.RejectedByTextBox.TabStop = False
        '
        'RejectedDateTextBox
        '
        Me.RejectedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RejectedDate", True))
        Me.RejectedDateTextBox.Location = New System.Drawing.Point(160, 158)
        Me.RejectedDateTextBox.Name = "RejectedDateTextBox"
        Me.RejectedDateTextBox.ReadOnly = True
        Me.RejectedDateTextBox.Size = New System.Drawing.Size(155, 20)
        Me.RejectedDateTextBox.TabIndex = 16
        Me.RejectedDateTextBox.TabStop = False
        '
        'DebugActionTextBox
        '
        Me.DebugActionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugAction", True))
        Me.DebugActionTextBox.Location = New System.Drawing.Point(160, 184)
        Me.DebugActionTextBox.Name = "DebugActionTextBox"
        Me.DebugActionTextBox.ReadOnly = True
        Me.DebugActionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.DebugActionTextBox.TabIndex = 18
        Me.DebugActionTextBox.TabStop = False
        '
        'DebugDescriptionTextBox
        '
        Me.DebugDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugDescription", True))
        Me.DebugDescriptionTextBox.Location = New System.Drawing.Point(160, 211)
        Me.DebugDescriptionTextBox.Name = "DebugDescriptionTextBox"
        Me.DebugDescriptionTextBox.ReadOnly = True
        Me.DebugDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.DebugDescriptionTextBox.TabIndex = 20
        Me.DebugDescriptionTextBox.TabStop = False
        '
        'DebugByTextBox
        '
        Me.DebugByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugBy", True))
        Me.DebugByTextBox.Location = New System.Drawing.Point(160, 237)
        Me.DebugByTextBox.Name = "DebugByTextBox"
        Me.DebugByTextBox.ReadOnly = True
        Me.DebugByTextBox.Size = New System.Drawing.Size(155, 20)
        Me.DebugByTextBox.TabIndex = 22
        Me.DebugByTextBox.TabStop = False
        '
        'DebugDateTextBox
        '
        Me.DebugDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugDate", True))
        Me.DebugDateTextBox.Location = New System.Drawing.Point(160, 263)
        Me.DebugDateTextBox.Name = "DebugDateTextBox"
        Me.DebugDateTextBox.ReadOnly = True
        Me.DebugDateTextBox.Size = New System.Drawing.Size(155, 20)
        Me.DebugDateTextBox.TabIndex = 24
        Me.DebugDateTextBox.TabStop = False
        '
        'RepairActionTextBox
        '
        Me.RepairActionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RepairAction", True))
        Me.RepairActionTextBox.Location = New System.Drawing.Point(160, 289)
        Me.RepairActionTextBox.Name = "RepairActionTextBox"
        Me.RepairActionTextBox.ReadOnly = True
        Me.RepairActionTextBox.Size = New System.Drawing.Size(232, 20)
        Me.RepairActionTextBox.TabIndex = 26
        Me.RepairActionTextBox.TabStop = False
        '
        'RepairDescriptionTextBox
        '
        Me.RepairDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RepairDescription", True))
        Me.RepairDescriptionTextBox.Location = New System.Drawing.Point(160, 316)
        Me.RepairDescriptionTextBox.Name = "RepairDescriptionTextBox"
        Me.RepairDescriptionTextBox.ReadOnly = True
        Me.RepairDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.RepairDescriptionTextBox.TabIndex = 28
        Me.RepairDescriptionTextBox.TabStop = False
        '
        'ComponentLocationTextBox
        '
        Me.ComponentLocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentLocation", True))
        Me.ComponentLocationTextBox.Location = New System.Drawing.Point(160, 342)
        Me.ComponentLocationTextBox.Name = "ComponentLocationTextBox"
        Me.ComponentLocationTextBox.ReadOnly = True
        Me.ComponentLocationTextBox.Size = New System.Drawing.Size(66, 20)
        Me.ComponentLocationTextBox.TabIndex = 30
        Me.ComponentLocationTextBox.TabStop = False
        '
        'ComponentPartNumberTextBox
        '
        Me.ComponentPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentPartNumber", True))
        Me.ComponentPartNumberTextBox.Location = New System.Drawing.Point(160, 368)
        Me.ComponentPartNumberTextBox.Name = "ComponentPartNumberTextBox"
        Me.ComponentPartNumberTextBox.ReadOnly = True
        Me.ComponentPartNumberTextBox.Size = New System.Drawing.Size(155, 20)
        Me.ComponentPartNumberTextBox.TabIndex = 32
        Me.ComponentPartNumberTextBox.TabStop = False
        '
        'ComponentDescriptionTextBox
        '
        Me.ComponentDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentDescription", True))
        Me.ComponentDescriptionTextBox.Location = New System.Drawing.Point(160, 394)
        Me.ComponentDescriptionTextBox.Name = "ComponentDescriptionTextBox"
        Me.ComponentDescriptionTextBox.ReadOnly = True
        Me.ComponentDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.ComponentDescriptionTextBox.TabIndex = 34
        Me.ComponentDescriptionTextBox.TabStop = False
        '
        'ComponentSerialNbTextBox
        '
        Me.ComponentSerialNbTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentSerialNb", True))
        Me.ComponentSerialNbTextBox.Location = New System.Drawing.Point(951, 665)
        Me.ComponentSerialNbTextBox.Name = "ComponentSerialNbTextBox"
        Me.ComponentSerialNbTextBox.Size = New System.Drawing.Size(155, 20)
        Me.ComponentSerialNbTextBox.TabIndex = 38
        Me.ComponentSerialNbTextBox.Visible = False
        '
        'ManufacturerPartNumberTextBox
        '
        Me.ManufacturerPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ManufacturerPartNumber", True))
        Me.ManufacturerPartNumberTextBox.Location = New System.Drawing.Point(160, 567)
        Me.ManufacturerPartNumberTextBox.Name = "ManufacturerPartNumberTextBox"
        Me.ManufacturerPartNumberTextBox.ReadOnly = True
        Me.ManufacturerPartNumberTextBox.Size = New System.Drawing.Size(232, 20)
        Me.ManufacturerPartNumberTextBox.TabIndex = 46
        '
        'ManufacturerDateCodeTextBox
        '
        Me.ManufacturerDateCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ManufacturerDateCode", True))
        Me.ManufacturerDateCodeTextBox.Location = New System.Drawing.Point(160, 592)
        Me.ManufacturerDateCodeTextBox.Name = "ManufacturerDateCodeTextBox"
        Me.ManufacturerDateCodeTextBox.ReadOnly = True
        Me.ManufacturerDateCodeTextBox.Size = New System.Drawing.Size(155, 20)
        Me.ManufacturerDateCodeTextBox.TabIndex = 48
        '
        'ReworkDescriptionTextBox
        '
        Me.ReworkDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ReworkDescription", True))
        Me.ReworkDescriptionTextBox.Location = New System.Drawing.Point(160, 619)
        Me.ReworkDescriptionTextBox.Name = "ReworkDescriptionTextBox"
        Me.ReworkDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.ReworkDescriptionTextBox.TabIndex = 50
        '
        'ReworkDoneByTextBox
        '
        Me.ReworkDoneByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ReworkDoneBy", True))
        Me.ReworkDoneByTextBox.Location = New System.Drawing.Point(160, 667)
        Me.ReworkDoneByTextBox.Name = "ReworkDoneByTextBox"
        Me.ReworkDoneByTextBox.ReadOnly = True
        Me.ReworkDoneByTextBox.Size = New System.Drawing.Size(155, 20)
        Me.ReworkDoneByTextBox.TabIndex = 54
        Me.ReworkDoneByTextBox.TabStop = False
        '
        'ReworkDoneDateTextBox
        '
        Me.ReworkDoneDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ReworkDoneDate", True))
        Me.ReworkDoneDateTextBox.Location = New System.Drawing.Point(160, 691)
        Me.ReworkDoneDateTextBox.Name = "ReworkDoneDateTextBox"
        Me.ReworkDoneDateTextBox.ReadOnly = True
        Me.ReworkDoneDateTextBox.Size = New System.Drawing.Size(155, 20)
        Me.ReworkDoneDateTextBox.TabIndex = 56
        Me.ReworkDoneDateTextBox.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 13)
        Me.Label1.TabIndex = 51
        Me.Label1.Text = "Serial No."
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(78, 24)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(228, 20)
        Me.txtSerialNb.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtfluxPartNo)
        Me.Panel1.Controls.Add(Me.lnkChecklist)
        Me.Panel1.Controls.Add(SolderWireGRNLabel)
        Me.Panel1.Controls.Add(FluxGRNLabel)
        Me.Panel1.Controls.Add(Me.SolderWireGRNTextBox)
        Me.Panel1.Controls.Add(FluxPartNumberLabel)
        Me.Panel1.Controls.Add(Me.FluxGRNTextBox)
        Me.Panel1.Controls.Add(SolderWirePartNumberLabel)
        Me.Panel1.Controls.Add(Me.SolderWirePartNumberTextBox)
        Me.Panel1.Controls.Add(SupplierLotNumberLabel)
        Me.Panel1.Controls.Add(Me.SupplierLotNumberTextBox)
        Me.Panel1.Controls.Add(IgaReceiptNumberLabel)
        Me.Panel1.Controls.Add(Me.IgaReceiptNumberTextBox)
        Me.Panel1.Controls.Add(ScrapDeclaredLabel)
        Me.Panel1.Controls.Add(Me.ScrapDeclaredCheckBox)
        Me.Panel1.Controls.Add(ReworkDoneByLabel)
        Me.Panel1.Controls.Add(Me.ReworkDescriptionTextBox)
        Me.Panel1.Controls.Add(Me.ReworkDoneByTextBox)
        Me.Panel1.Controls.Add(Me.ReworkBindingNavigator)
        Me.Panel1.Controls.Add(ReworkDoneDateLabel)
        Me.Panel1.Controls.Add(Me.ReworkDoneDateTextBox)
        Me.Panel1.Controls.Add(ReworkDescriptionLabel)
        Me.Panel1.Controls.Add(Me.ManufacturerDateCodeTextBox)
        Me.Panel1.Controls.Add(ManufacturerDateCodeLabel)
        Me.Panel1.Controls.Add(RejectGroupNumberLabel)
        Me.Panel1.Controls.Add(Me.ManufacturerPartNumberTextBox)
        Me.Panel1.Controls.Add(Me.RejectGroupNumberTextBox)
        Me.Panel1.Controls.Add(ManufacturerPartNumberLabel)
        Me.Panel1.Controls.Add(DefectCodeLabel)
        Me.Panel1.Controls.Add(Me.DefectCodeTextBox)
        Me.Panel1.Controls.Add(QuantityLabel)
        Me.Panel1.Controls.Add(Me.QuantityTextBox)
        Me.Panel1.Controls.Add(TechnologyLabel)
        Me.Panel1.Controls.Add(Me.TechnologyTextBox)
        Me.Panel1.Controls.Add(RejectedByLabel)
        Me.Panel1.Controls.Add(Me.ComponentDescriptionTextBox)
        Me.Panel1.Controls.Add(Me.RejectedByTextBox)
        Me.Panel1.Controls.Add(ComponentDescriptionLabel)
        Me.Panel1.Controls.Add(RejectedDateLabel)
        Me.Panel1.Controls.Add(Me.ComponentPartNumberTextBox)
        Me.Panel1.Controls.Add(Me.RejectedDateTextBox)
        Me.Panel1.Controls.Add(ComponentPartNumberLabel)
        Me.Panel1.Controls.Add(DebugActionLabel)
        Me.Panel1.Controls.Add(Me.ComponentLocationTextBox)
        Me.Panel1.Controls.Add(Me.DebugActionTextBox)
        Me.Panel1.Controls.Add(ComponentLocationLabel)
        Me.Panel1.Controls.Add(DebugDescriptionLabel)
        Me.Panel1.Controls.Add(Me.RepairDescriptionTextBox)
        Me.Panel1.Controls.Add(Me.DebugDescriptionTextBox)
        Me.Panel1.Controls.Add(RepairDescriptionLabel)
        Me.Panel1.Controls.Add(DebugByLabel)
        Me.Panel1.Controls.Add(Me.RepairActionTextBox)
        Me.Panel1.Controls.Add(Me.DebugByTextBox)
        Me.Panel1.Controls.Add(RepairActionLabel)
        Me.Panel1.Controls.Add(DebugDateLabel)
        Me.Panel1.Controls.Add(Me.DebugDateTextBox)
        Me.Panel1.Controls.Add(Me.WoOpSlNbRejectIDTextBox)
        Me.Panel1.Controls.Add(Me.WorkOrderOpSerialNbIDTextBox)
        Me.Panel1.Location = New System.Drawing.Point(357, 6)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(459, 733)
        Me.Panel1.TabIndex = 53
        '
        'txtfluxPartNo
        '
        Me.txtfluxPartNo.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "FluxPartNumber", True))
        Me.txtfluxPartNo.Location = New System.Drawing.Point(160, 465)
        Me.txtfluxPartNo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtfluxPartNo.Name = "txtfluxPartNo"
        Me.txtfluxPartNo.Size = New System.Drawing.Size(284, 20)
        Me.txtfluxPartNo.TabIndex = 70
        '
        'lnkChecklist
        '
        Me.lnkChecklist.AutoSize = True
        Me.lnkChecklist.Location = New System.Drawing.Point(394, 642)
        Me.lnkChecklist.Name = "lnkChecklist"
        Me.lnkChecklist.Size = New System.Drawing.Size(50, 13)
        Me.lnkChecklist.TabIndex = 69
        Me.lnkChecklist.TabStop = True
        Me.lnkChecklist.Text = "Checklist"
        '
        'SolderWireGRNTextBox
        '
        Me.SolderWireGRNTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "SolderWireGRN", True))
        Me.SolderWireGRNTextBox.Location = New System.Drawing.Point(160, 443)
        Me.SolderWireGRNTextBox.Name = "SolderWireGRNTextBox"
        Me.SolderWireGRNTextBox.Size = New System.Drawing.Size(155, 20)
        Me.SolderWireGRNTextBox.TabIndex = 63
        '
        'FluxGRNTextBox
        '
        Me.FluxGRNTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "FluxGRN", True))
        Me.FluxGRNTextBox.Location = New System.Drawing.Point(160, 492)
        Me.FluxGRNTextBox.Name = "FluxGRNTextBox"
        Me.FluxGRNTextBox.Size = New System.Drawing.Size(155, 20)
        Me.FluxGRNTextBox.TabIndex = 64
        '
        'SolderWirePartNumberTextBox
        '
        Me.SolderWirePartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "SolderWirePartNumber", True))
        Me.SolderWirePartNumberTextBox.Location = New System.Drawing.Point(160, 420)
        Me.SolderWirePartNumberTextBox.Name = "SolderWirePartNumberTextBox"
        Me.SolderWirePartNumberTextBox.Size = New System.Drawing.Size(284, 20)
        Me.SolderWirePartNumberTextBox.TabIndex = 57
        '
        'SupplierLotNumberTextBox
        '
        Me.SupplierLotNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "SupplierLotNumber", True))
        Me.SupplierLotNumberTextBox.Location = New System.Drawing.Point(160, 540)
        Me.SupplierLotNumberTextBox.Name = "SupplierLotNumberTextBox"
        Me.SupplierLotNumberTextBox.Size = New System.Drawing.Size(191, 20)
        Me.SupplierLotNumberTextBox.TabIndex = 44
        '
        'IgaReceiptNumberTextBox
        '
        Me.IgaReceiptNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "IgaReceiptNumber", True))
        Me.IgaReceiptNumberTextBox.Location = New System.Drawing.Point(160, 514)
        Me.IgaReceiptNumberTextBox.Name = "IgaReceiptNumberTextBox"
        Me.IgaReceiptNumberTextBox.Size = New System.Drawing.Size(155, 20)
        Me.IgaReceiptNumberTextBox.TabIndex = 42
        '
        'ScrapDeclaredCheckBox
        '
        Me.ScrapDeclaredCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.ReworkBindingSource, "ScrapDeclared", True))
        Me.ScrapDeclaredCheckBox.Location = New System.Drawing.Point(160, 642)
        Me.ScrapDeclaredCheckBox.Name = "ScrapDeclaredCheckBox"
        Me.ScrapDeclaredCheckBox.Size = New System.Drawing.Size(155, 24)
        Me.ScrapDeclaredCheckBox.TabIndex = 52
        Me.ScrapDeclaredCheckBox.Text = "Declare as scrap"
        Me.ScrapDeclaredCheckBox.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(WorkOrderNumberLabel)
        Me.Panel2.Controls.Add(Me.WorkOrderNumberTextBox)
        Me.Panel2.Controls.Add(WorkOrderDateLabel)
        Me.Panel2.Controls.Add(Me.WorkOrderDateTextBox)
        Me.Panel2.Controls.Add(ProductCodeLabel)
        Me.Panel2.Controls.Add(Me.ProductCodeTextBox)
        Me.Panel2.Controls.Add(ProductDescriptionLabel)
        Me.Panel2.Controls.Add(Me.ProductDescriptionTextBox)
        Me.Panel2.Controls.Add(ProjectLabel)
        Me.Panel2.Controls.Add(Me.ProjectTextBox)
        Me.Panel2.Controls.Add(OperationSequenceNumberLabel)
        Me.Panel2.Controls.Add(Me.OperationSequenceNumberTextBox)
        Me.Panel2.Controls.Add(OperationNameLabel)
        Me.Panel2.Controls.Add(Me.OperationNameTextBox)
        Me.Panel2.Controls.Add(StageLabel)
        Me.Panel2.Controls.Add(Me.StageTextBox)
        Me.Panel2.Controls.Add(SerialNumberLabel)
        Me.Panel2.Controls.Add(Me.SerialNumberTextBox)
        Me.Panel2.Controls.Add(OperatorLabel)
        Me.Panel2.Controls.Add(Me.OperatorTextBox)
        Me.Panel2.Controls.Add(OutDateTimeLabel)
        Me.Panel2.Controls.Add(Me.OutDateTimeTextBox)
        Me.Panel2.Controls.Add(Me.WorkOrderOpSerialNbIDTextBox1)
        Me.Panel2.Location = New System.Drawing.Point(12, 81)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(332, 371)
        Me.Panel2.TabIndex = 54
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(119, 38)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(112, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 1
        Me.WorkOrderNumberTextBox.TabStop = False
        '
        'WorkOrderInfoForASerialNbBindingSource
        '
        Me.WorkOrderInfoForASerialNbBindingSource.DataMember = "WorkOrderInfoForASerialNb"
        Me.WorkOrderInfoForASerialNbBindingSource.DataSource = Me.DataSetPPC
        '
        'WorkOrderDateTextBox
        '
        Me.WorkOrderDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "WorkOrderDate", True))
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(119, 64)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(158, 20)
        Me.WorkOrderDateTextBox.TabIndex = 3
        Me.WorkOrderDateTextBox.TabStop = False
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(119, 90)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(158, 20)
        Me.ProductCodeTextBox.TabIndex = 5
        Me.ProductCodeTextBox.TabStop = False
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(119, 116)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(196, 20)
        Me.ProductDescriptionTextBox.TabIndex = 7
        Me.ProductDescriptionTextBox.TabStop = False
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Project", True))
        Me.ProjectTextBox.Location = New System.Drawing.Point(119, 142)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(158, 20)
        Me.ProjectTextBox.TabIndex = 9
        Me.ProjectTextBox.TabStop = False
        '
        'OperationSequenceNumberTextBox
        '
        Me.OperationSequenceNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "OperationSequenceNumber", True))
        Me.OperationSequenceNumberTextBox.Location = New System.Drawing.Point(119, 168)
        Me.OperationSequenceNumberTextBox.Name = "OperationSequenceNumberTextBox"
        Me.OperationSequenceNumberTextBox.ReadOnly = True
        Me.OperationSequenceNumberTextBox.Size = New System.Drawing.Size(65, 20)
        Me.OperationSequenceNumberTextBox.TabIndex = 11
        Me.OperationSequenceNumberTextBox.TabStop = False
        '
        'OperationNameTextBox
        '
        Me.OperationNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "OperationName", True))
        Me.OperationNameTextBox.Location = New System.Drawing.Point(119, 194)
        Me.OperationNameTextBox.Name = "OperationNameTextBox"
        Me.OperationNameTextBox.ReadOnly = True
        Me.OperationNameTextBox.Size = New System.Drawing.Size(196, 20)
        Me.OperationNameTextBox.TabIndex = 13
        Me.OperationNameTextBox.TabStop = False
        '
        'StageTextBox
        '
        Me.StageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Stage", True))
        Me.StageTextBox.Location = New System.Drawing.Point(119, 220)
        Me.StageTextBox.Name = "StageTextBox"
        Me.StageTextBox.ReadOnly = True
        Me.StageTextBox.Size = New System.Drawing.Size(144, 20)
        Me.StageTextBox.TabIndex = 15
        Me.StageTextBox.TabStop = False
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(119, 246)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(196, 20)
        Me.SerialNumberTextBox.TabIndex = 17
        Me.SerialNumberTextBox.TabStop = False
        '
        'OperatorTextBox
        '
        Me.OperatorTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Operator", True))
        Me.OperatorTextBox.Location = New System.Drawing.Point(119, 272)
        Me.OperatorTextBox.Name = "OperatorTextBox"
        Me.OperatorTextBox.ReadOnly = True
        Me.OperatorTextBox.Size = New System.Drawing.Size(144, 20)
        Me.OperatorTextBox.TabIndex = 19
        Me.OperatorTextBox.TabStop = False
        '
        'OutDateTimeTextBox
        '
        Me.OutDateTimeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "OutDateTime", True))
        Me.OutDateTimeTextBox.Location = New System.Drawing.Point(119, 298)
        Me.OutDateTimeTextBox.Name = "OutDateTimeTextBox"
        Me.OutDateTimeTextBox.ReadOnly = True
        Me.OutDateTimeTextBox.Size = New System.Drawing.Size(144, 20)
        Me.OutDateTimeTextBox.TabIndex = 21
        Me.OutDateTimeTextBox.TabStop = False
        '
        'WorkOrderOpSerialNbIDTextBox1
        '
        Me.WorkOrderOpSerialNbIDTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "WorkOrderOpSerialNbID", True))
        Me.WorkOrderOpSerialNbIDTextBox1.Location = New System.Drawing.Point(208, 298)
        Me.WorkOrderOpSerialNbIDTextBox1.Name = "WorkOrderOpSerialNbIDTextBox1"
        Me.WorkOrderOpSerialNbIDTextBox1.Size = New System.Drawing.Size(45, 20)
        Me.WorkOrderOpSerialNbIDTextBox1.TabIndex = 23
        Me.WorkOrderOpSerialNbIDTextBox1.TabStop = False
        '
        'txtScanReplacementComp
        '
        Me.txtScanReplacementComp.Location = New System.Drawing.Point(12, 529)
        Me.txtScanReplacementComp.Name = "txtScanReplacementComp"
        Me.txtScanReplacementComp.Size = New System.Drawing.Size(332, 20)
        Me.txtScanReplacementComp.TabIndex = 55
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 510)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 13)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = "Scan Replaced Component"
        '
        'AfterReworkInspectionRemarksTextBox
        '
        Me.AfterReworkInspectionRemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "AfterReworkInspectionRemarks", True))
        Me.AfterReworkInspectionRemarksTextBox.Location = New System.Drawing.Point(118, 43)
        Me.AfterReworkInspectionRemarksTextBox.Name = "AfterReworkInspectionRemarksTextBox"
        Me.AfterReworkInspectionRemarksTextBox.Size = New System.Drawing.Size(188, 20)
        Me.AfterReworkInspectionRemarksTextBox.TabIndex = 58
        '
        'AfterReworkInspectedByTextBox
        '
        Me.AfterReworkInspectedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "AfterReworkInspectedBy", True))
        Me.AfterReworkInspectedByTextBox.Location = New System.Drawing.Point(118, 69)
        Me.AfterReworkInspectedByTextBox.Name = "AfterReworkInspectedByTextBox"
        Me.AfterReworkInspectedByTextBox.ReadOnly = True
        Me.AfterReworkInspectedByTextBox.Size = New System.Drawing.Size(100, 20)
        Me.AfterReworkInspectedByTextBox.TabIndex = 59
        '
        'AfterReworkInspectedDateTextBox
        '
        Me.AfterReworkInspectedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "AfterReworkInspectedDate", True))
        Me.AfterReworkInspectedDateTextBox.Location = New System.Drawing.Point(118, 95)
        Me.AfterReworkInspectedDateTextBox.Name = "AfterReworkInspectedDateTextBox"
        Me.AfterReworkInspectedDateTextBox.ReadOnly = True
        Me.AfterReworkInspectedDateTextBox.Size = New System.Drawing.Size(135, 20)
        Me.AfterReworkInspectedDateTextBox.TabIndex = 60
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(AfterReworkInspectionResultLabel)
        Me.Panel3.Controls.Add(Me.AfterReworkInspectionResultComboBox)
        Me.Panel3.Controls.Add(AfterReworkInspectedDateLabel)
        Me.Panel3.Controls.Add(Me.AfterReworkInspectedDateTextBox)
        Me.Panel3.Controls.Add(Me.AfterReworkInspectionRemarksTextBox)
        Me.Panel3.Controls.Add(AfterReworkInspectedByLabel)
        Me.Panel3.Controls.Add(AfterReworkInspectionRemarksLabel)
        Me.Panel3.Controls.Add(Me.AfterReworkInspectedByTextBox)
        Me.Panel3.Location = New System.Drawing.Point(822, 97)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(318, 136)
        Me.Panel3.TabIndex = 61
        '
        'AfterReworkInspectionResultComboBox
        '
        Me.AfterReworkInspectionResultComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "AfterReworkInspectionResult", True))
        Me.AfterReworkInspectionResultComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.AfterReworkInspectionResultComboBox.FormattingEnabled = True
        Me.AfterReworkInspectionResultComboBox.Items.AddRange(New Object() {"Pass", "Fail"})
        Me.AfterReworkInspectionResultComboBox.Location = New System.Drawing.Point(118, 16)
        Me.AfterReworkInspectionResultComboBox.Name = "AfterReworkInspectionResultComboBox"
        Me.AfterReworkInspectionResultComboBox.Size = New System.Drawing.Size(101, 21)
        Me.AfterReworkInspectionResultComboBox.TabIndex = 61
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(822, 81)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(234, 13)
        Me.Label3.TabIndex = 62
        Me.Label3.Text = "Inspection After Rework (only for testing failures)"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(PCBPartNOLabel)
        Me.Panel4.Controls.Add(Me.PCBPartNOTextBox)
        Me.Panel4.Controls.Add(Me.Label4)
        Me.Panel4.Location = New System.Drawing.Point(822, 15)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(318, 59)
        Me.Panel4.TabIndex = 63
        '
        'PCBPartNOTextBox
        '
        Me.PCBPartNOTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "PCBPartNO", True))
        Me.PCBPartNOTextBox.Location = New System.Drawing.Point(110, 27)
        Me.PCBPartNOTextBox.Name = "PCBPartNOTextBox"
        Me.PCBPartNOTextBox.Size = New System.Drawing.Size(197, 20)
        Me.PCBPartNOTextBox.TabIndex = 64
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(9, 4)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(114, 13)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Box Build PCB Part No"
        '
        'DataSetPp
        '
        Me.DataSetPp.DataSetName = "DataSetPp"
        Me.DataSetPp.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.Connection = Nothing
        Me.TableAdapterManager1.PP_BomItemsTableAdapter = Nothing
        Me.TableAdapterManager1.PP_BomTableAdapter = Nothing
        Me.TableAdapterManager1.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter = Nothing
        Me.TableAdapterManager1.PP_Run_MSL_TrackingTableAdapter = Nothing
        Me.TableAdapterManager1.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager1.PP_RunTableAdapter = Nothing
        Me.TableAdapterManager1.PP_TraceabilityLinkNewSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager1.PP_TraceabilityLinkNewTableAdapter = Nothing
        Me.TableAdapterManager1.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ReworkStageIn
        '
        Me.ReworkStageIn.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReworkStageIn.Location = New System.Drawing.Point(825, 693)
        Me.ReworkStageIn.Name = "ReworkStageIn"
        Me.ReworkStageIn.Size = New System.Drawing.Size(145, 46)
        Me.ReworkStageIn.TabIndex = 64
        Me.ReworkStageIn.Text = "Rework In"
        Me.ReworkStageIn.UseVisualStyleBackColor = True
        Me.ReworkStageIn.Visible = False
        '
        'ReworkOut
        '
        Me.ReworkOut.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReworkOut.Location = New System.Drawing.Point(997, 693)
        Me.ReworkOut.Name = "ReworkOut"
        Me.ReworkOut.Size = New System.Drawing.Size(146, 46)
        Me.ReworkOut.TabIndex = 65
        Me.ReworkOut.Text = "Rework Out"
        Me.ReworkOut.UseVisualStyleBackColor = True
        Me.ReworkOut.Visible = False
        '
        'ComponentPackageTextBox
        '
        Me.ComponentPackageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentPackage", True))
        Me.ComponentPackageTextBox.Location = New System.Drawing.Point(954, 630)
        Me.ComponentPackageTextBox.Name = "ComponentPackageTextBox"
        Me.ComponentPackageTextBox.ReadOnly = True
        Me.ComponentPackageTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ComponentPackageTextBox.TabIndex = 36
        Me.ComponentPackageTextBox.TabStop = False
        Me.ComponentPackageTextBox.Visible = False
        '
        'ChangeSubAssembly
        '
        Me.ChangeSubAssembly.Location = New System.Drawing.Point(11, 564)
        Me.ChangeSubAssembly.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ChangeSubAssembly.Name = "ChangeSubAssembly"
        Me.ChangeSubAssembly.Size = New System.Drawing.Size(135, 39)
        Me.ChangeSubAssembly.TabIndex = 66
        Me.ChangeSubAssembly.Text = "Change Sub Assembly"
        Me.ChangeSubAssembly.UseVisualStyleBackColor = True
        '
        'PanelDefectiveComponent
        '
        Me.PanelDefectiveComponent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelDefectiveComponent.Controls.Add(Me.Label13)
        Me.PanelDefectiveComponent.Controls.Add(Me.QualityInspectionResultComboBox)
        Me.PanelDefectiveComponent.Controls.Add(Me.EngineeringInspectionResultComboBox)
        Me.PanelDefectiveComponent.Controls.Add(Label12)
        Me.PanelDefectiveComponent.Controls.Add(Me.EngineeringInspectionRemarksTextBox)
        Me.PanelDefectiveComponent.Controls.Add(Me.EngineeringInspectionApprovedByTextBox)
        Me.PanelDefectiveComponent.Controls.Add(QualityInspectionRemarksLabel)
        Me.PanelDefectiveComponent.Controls.Add(Me.QualityInspectionRemarksTextBox)
        Me.PanelDefectiveComponent.Controls.Add(Me.QualityInspectionApprovedByTextBox)
        Me.PanelDefectiveComponent.Controls.Add(Label9)
        Me.PanelDefectiveComponent.Controls.Add(Label10)
        Me.PanelDefectiveComponent.Controls.Add(Me.Label11)
        Me.PanelDefectiveComponent.Controls.Add(Label8)
        Me.PanelDefectiveComponent.Controls.Add(Label7)
        Me.PanelDefectiveComponent.Controls.Add(Me.Label6)
        Me.PanelDefectiveComponent.Controls.Add(Me.Label5)
        Me.PanelDefectiveComponent.Location = New System.Drawing.Point(822, 246)
        Me.PanelDefectiveComponent.Name = "PanelDefectiveComponent"
        Me.PanelDefectiveComponent.Size = New System.Drawing.Size(343, 277)
        Me.PanelDefectiveComponent.TabIndex = 68
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(8, 29)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(243, 13)
        Me.Label13.TabIndex = 78
        Me.Label13.Text = "(Refer 03-THA-QMS-ENG-16040 before Approval)"
        '
        'QualityInspectionResultComboBox
        '
        Me.QualityInspectionResultComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "QualityInspectionResult", True))
        Me.QualityInspectionResultComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.QualityInspectionResultComboBox.FormattingEnabled = True
        Me.QualityInspectionResultComboBox.Items.AddRange(New Object() {"Approved", "Rejected"})
        Me.QualityInspectionResultComboBox.Location = New System.Drawing.Point(124, 175)
        Me.QualityInspectionResultComboBox.Name = "QualityInspectionResultComboBox"
        Me.QualityInspectionResultComboBox.Size = New System.Drawing.Size(94, 21)
        Me.QualityInspectionResultComboBox.TabIndex = 77
        '
        'EngineeringInspectionResultComboBox
        '
        Me.EngineeringInspectionResultComboBox.BackColor = System.Drawing.SystemColors.Info
        Me.EngineeringInspectionResultComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "EngineeringInspectionResult", True))
        Me.EngineeringInspectionResultComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.EngineeringInspectionResultComboBox.FormattingEnabled = True
        Me.EngineeringInspectionResultComboBox.Items.AddRange(New Object() {"Approved", "Rejected"})
        Me.EngineeringInspectionResultComboBox.Location = New System.Drawing.Point(124, 74)
        Me.EngineeringInspectionResultComboBox.Name = "EngineeringInspectionResultComboBox"
        Me.EngineeringInspectionResultComboBox.Size = New System.Drawing.Size(93, 21)
        Me.EngineeringInspectionResultComboBox.TabIndex = 76
        '
        'EngineeringInspectionRemarksTextBox
        '
        Me.EngineeringInspectionRemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "EngineeringInspectionRemarks", True))
        Me.EngineeringInspectionRemarksTextBox.Location = New System.Drawing.Point(124, 127)
        Me.EngineeringInspectionRemarksTextBox.Name = "EngineeringInspectionRemarksTextBox"
        Me.EngineeringInspectionRemarksTextBox.Size = New System.Drawing.Size(182, 20)
        Me.EngineeringInspectionRemarksTextBox.TabIndex = 74
        '
        'EngineeringInspectionApprovedByTextBox
        '
        Me.EngineeringInspectionApprovedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "EngineeringInspectionApprovedBy", True))
        Me.EngineeringInspectionApprovedByTextBox.Location = New System.Drawing.Point(124, 101)
        Me.EngineeringInspectionApprovedByTextBox.Name = "EngineeringInspectionApprovedByTextBox"
        Me.EngineeringInspectionApprovedByTextBox.ReadOnly = True
        Me.EngineeringInspectionApprovedByTextBox.Size = New System.Drawing.Size(150, 20)
        Me.EngineeringInspectionApprovedByTextBox.TabIndex = 73
        '
        'QualityInspectionRemarksTextBox
        '
        Me.QualityInspectionRemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "QualityInspectionRemarks", True))
        Me.QualityInspectionRemarksTextBox.Location = New System.Drawing.Point(124, 233)
        Me.QualityInspectionRemarksTextBox.Name = "QualityInspectionRemarksTextBox"
        Me.QualityInspectionRemarksTextBox.Size = New System.Drawing.Size(182, 20)
        Me.QualityInspectionRemarksTextBox.TabIndex = 71
        '
        'QualityInspectionApprovedByTextBox
        '
        Me.QualityInspectionApprovedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "QualityInspectionApprovedBy", True))
        Me.QualityInspectionApprovedByTextBox.Location = New System.Drawing.Point(124, 204)
        Me.QualityInspectionApprovedByTextBox.Name = "QualityInspectionApprovedByTextBox"
        Me.QualityInspectionApprovedByTextBox.ReadOnly = True
        Me.QualityInspectionApprovedByTextBox.Size = New System.Drawing.Size(150, 20)
        Me.QualityInspectionApprovedByTextBox.TabIndex = 70
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(15, 154)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(94, 15)
        Me.Label11.TabIndex = 65
        Me.Label11.Text = "Quality Approval"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(14, 52)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(124, 15)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Engineering Approval"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(3, 4)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(203, 17)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Defective Component Approval"
        '
        'ReworkTableAdapter
        '
        Me.ReworkTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ApprovedProductsListTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentBakingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.InitostripdataTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
        Me.TableAdapterManager.PlanMasterTableAdapter = Nothing
        Me.TableAdapterManager.PlanProductQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductListTableAdapter = Nothing
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.ReworkTableAdapter = Me.ReworkTableAdapter
        Me.TableAdapterManager.TblReflowControlLimit_MasterTableAdapter = Nothing
        Me.TableAdapterManager.TblReflowControlLimitTableAdapter = Nothing
        Me.TableAdapterManager.TechnologyListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPPCTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WoReworkChecklistTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderListForBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbReInspectionTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Nothing
        '
        'WorkOrderInfoForASerialNbTableAdapter
        '
        Me.WorkOrderInfoForASerialNbTableAdapter.ClearBeforeFill = True
        '
        'LinkedSubAssySerialNbsBindingSource
        '
        Me.LinkedSubAssySerialNbsBindingSource.DataMember = "LinkedSubAssySerialNbs"
        Me.LinkedSubAssySerialNbsBindingSource.DataSource = Me.DataSetPPC
        '
        'LinkedSubAssySerialNbsTableAdapter
        '
        Me.LinkedSubAssySerialNbsTableAdapter.ClearBeforeFill = True
        '
        'MSLCompOtimTextBox
        '
        Me.MSLCompOtimTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "MSLCompOtim", True))
        Me.MSLCompOtimTextBox.Location = New System.Drawing.Point(711, 515)
        Me.MSLCompOtimTextBox.Name = "MSLCompOtimTextBox"
        Me.MSLCompOtimTextBox.Size = New System.Drawing.Size(100, 20)
        Me.MSLCompOtimTextBox.TabIndex = 73
        '
        'MSLHoursTextBox
        '
        Me.MSLHoursTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "MSLHours", True))
        Me.MSLHoursTextBox.Location = New System.Drawing.Point(711, 496)
        Me.MSLHoursTextBox.Name = "MSLHoursTextBox"
        Me.MSLHoursTextBox.Size = New System.Drawing.Size(100, 20)
        Me.MSLHoursTextBox.TabIndex = 76
        '
        'MSLOidTextBox
        '
        Me.MSLOidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "MSLOid", True))
        Me.MSLOidTextBox.Location = New System.Drawing.Point(711, 534)
        Me.MSLOidTextBox.Name = "MSLOidTextBox"
        Me.MSLOidTextBox.Size = New System.Drawing.Size(100, 20)
        Me.MSLOidTextBox.TabIndex = 74
        '
        'MSLCompCtimTextBox
        '
        Me.MSLCompCtimTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "MSLCompCtim", True))
        Me.MSLCompCtimTextBox.Location = New System.Drawing.Point(711, 553)
        Me.MSLCompCtimTextBox.Name = "MSLCompCtimTextBox"
        Me.MSLCompCtimTextBox.Size = New System.Drawing.Size(100, 20)
        Me.MSLCompCtimTextBox.TabIndex = 75
        '
        'FrmRework
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1229, 745)
        Me.Controls.Add(Me.PanelDefectiveComponent)
        Me.Controls.Add(Me.ChangeSubAssembly)
        Me.Controls.Add(Me.ReworkOut)
        Me.Controls.Add(Me.ReworkStageIn)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtScanReplacementComp)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ComponentSerialNbTextBox)
        Me.Controls.Add(ComponentSerialNbLabel)
        Me.Controls.Add(Me.ComponentPackageTextBox)
        Me.Controls.Add(ComponentPackageLabel)
        Me.Controls.Add(Me.MSLCompOtimTextBox)
        Me.Controls.Add(Me.MSLHoursTextBox)
        Me.Controls.Add(Me.MSLOidTextBox)
        Me.Controls.Add(Me.MSLCompCtimTextBox)
        Me.Name = "FrmRework"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Rework"
        CType(Me.ReworkBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ReworkBindingNavigator.ResumeLayout(False)
        Me.ReworkBindingNavigator.PerformLayout()
        CType(Me.ReworkBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BomPrdNameListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDefectiveComponent.ResumeLayout(False)
        Me.PanelDefectiveComponent.PerformLayout()
        CType(Me.LinkedSubAssySerialNbsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPPC As SigmaEms.DataSetPPC
    Friend WithEvents ReworkBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ReworkTableAdapter As SigmaEms.DataSetPPCTableAdapters.ReworkTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents ReworkBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ReworkBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents WoOpSlNbRejectIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderOpSerialNbIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RejectGroupNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DefectCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents QuantityTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TechnologyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RejectedByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RejectedDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DebugActionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DebugDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DebugByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DebugDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RepairActionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RepairDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentLocationTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentPartNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentSerialNbTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ManufacturerPartNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ManufacturerDateCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReworkDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReworkDoneByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReworkDoneDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSerialNb As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents WorkOrderInfoForASerialNbBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderInfoForASerialNbTableAdapter As SigmaEms.DataSetPPCTableAdapters.WorkOrderInfoForASerialNbTableAdapter
    Friend WithEvents WorkOrderNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProjectTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OperationSequenceNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OperationNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StageTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SerialNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OperatorTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OutDateTimeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderOpSerialNbIDTextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents ScrapDeclaredCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents IgaReceiptNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SupplierLotNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents txtScanReplacementComp As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents AfterReworkInspectionRemarksTextBox As TextBox
    Friend WithEvents AfterReworkInspectedByTextBox As TextBox
    Friend WithEvents AfterReworkInspectedDateTextBox As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents AfterReworkInspectionResultComboBox As ComboBox
    Friend WithEvents SolderWireGRNTextBox As TextBox
    Friend WithEvents FluxGRNTextBox As TextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents PCBPartNOTextBox As TextBox
    Friend WithEvents DataSetPp As DataSetPp
    Friend WithEvents BomPrdNameListBindingSource As BindingSource
    Friend WithEvents BomPrdNameListTableAdapter As DataSetPpTableAdapters.BomPrdNameListTableAdapter
    Friend WithEvents TableAdapterManager1 As DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents ReworkStageIn As Button
    Friend WithEvents ReworkOut As Button
    Friend WithEvents ComponentPackageTextBox As TextBox
    Friend WithEvents LinkedSubAssySerialNbsBindingSource As BindingSource
    Friend WithEvents LinkedSubAssySerialNbsTableAdapter As DataSetPPCTableAdapters.LinkedSubAssySerialNbsTableAdapter
    Friend WithEvents ChangeSubAssembly As Button
    Friend WithEvents PanelDefectiveComponent As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents SolderWirePartNumberTextBox As TextBox
    Friend WithEvents QualityInspectionRemarksTextBox As TextBox
    Friend WithEvents QualityInspectionApprovedByTextBox As TextBox
    Friend WithEvents EngineeringInspectionRemarksTextBox As TextBox
    Friend WithEvents EngineeringInspectionApprovedByTextBox As TextBox
    Friend WithEvents QualityInspectionResultComboBox As ComboBox
    Friend WithEvents EngineeringInspectionResultComboBox As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents lnkChecklist As LinkLabel
    Friend WithEvents MSLCompOtimTextBox As TextBox
    Friend WithEvents MSLHoursTextBox As TextBox
    Friend WithEvents MSLOidTextBox As TextBox
    Friend WithEvents MSLCompCtimTextBox As TextBox
    Friend WithEvents txtfluxPartNo As TextBox
End Class
