<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormReInspection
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
        Dim ReInspByLabel As System.Windows.Forms.Label
        Dim ReInspRemaksLabel As System.Windows.Forms.Label
        Dim ReInspStatusLabel As System.Windows.Forms.Label
        Dim LabelReinspDate As System.Windows.Forms.Label
        Dim OperatorLabel As System.Windows.Forms.Label
        Dim SerialNumberLabel As System.Windows.Forms.Label
        Dim StageLabel As System.Windows.Forms.Label
        Dim OperationNameLabel As System.Windows.Forms.Label
        Dim OperationSequenceNumberLabel As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim WorkOrderDateLabel As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim DefectDetailsLabel As System.Windows.Forms.Label
        Dim RejectGroupNumberLabel As System.Windows.Forms.Label
        Dim DefectCodeLabel As System.Windows.Forms.Label
        Dim QuantityLabel As System.Windows.Forms.Label
        Dim TechnologyLabel As System.Windows.Forms.Label
        Dim ComponentPackageLabel As System.Windows.Forms.Label
        Dim RejectedByLabel As System.Windows.Forms.Label
        Dim ComponentDescriptionLabel As System.Windows.Forms.Label
        Dim RejectedDateLabel As System.Windows.Forms.Label
        Dim ComponentPartNumberLabel As System.Windows.Forms.Label
        Dim ComponentLocationLabel As System.Windows.Forms.Label
        Dim DebugDescriptionLabel As System.Windows.Forms.Label
        Dim RepairDescriptionLabel As System.Windows.Forms.Label
        Dim DebugByLabel As System.Windows.Forms.Label
        Dim RepairActionLabel As System.Windows.Forms.Label
        Dim DebugDateLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormReInspection))
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ReInspDate = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbReInspectionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.ReInspStatusComboBox = New System.Windows.Forms.ComboBox()
        Me.ReInspByTextBox = New System.Windows.Forms.TextBox()
        Me.ReinspremarksTextBox = New System.Windows.Forms.TextBox()
        Me.BtnSave = New System.Windows.Forms.Button()
        Me.OperatorTextBox = New System.Windows.Forms.TextBox()
        Me.WorkorderInfoForReInspectionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderInfoForASerialNbBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SerialNumberTextBox = New System.Windows.Forms.TextBox()
        Me.StageTextBox = New System.Windows.Forms.TextBox()
        Me.OperationNameTextBox = New System.Windows.Forms.TextBox()
        Me.OperationSequenceNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ProjectTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderDateTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.OutDateTimeTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbIDTextBox1 = New System.Windows.Forms.TextBox()
        Me.ProductIDTextBox = New System.Windows.Forms.TextBox()
        Me.RepairActionListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ReworkBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DefectTypesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderInfoForASerialNbTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderInfoForASerialNbTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.WorkOrderOpSerialNbReInspectionTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderOpSerialNbReInspectionTableAdapter()
        Me.WorkOrderOpSerialNbRejectionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderOpSerialNbRejectionsTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter()
        Me.ReworkTableAdapter = New SigmaEms.DataSetPPCTableAdapters.ReworkTableAdapter()
        Me.RepairActionListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.RepairActionListTableAdapter()
        Me.DefectCodesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DefectCodesListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.DefectCodesListTableAdapter()
        Me.TechnologyListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TechnologyListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.TechnologyListTableAdapter()
        Me.DefectTypesListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.DefectTypesListTableAdapter()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Txtrejectid = New System.Windows.Forms.TextBox()
        Me.lblrejectid = New System.Windows.Forms.Label()
        Me.ButtonAddLocation = New System.Windows.Forms.Button()
        Me.DefectDetailsTextBox = New System.Windows.Forms.TextBox()
        Me.RepairActionComboBox = New System.Windows.Forms.ComboBox()
        Me.ReworkBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.RejectGroupNumberTextBox = New System.Windows.Forms.TextBox()
        Me.DefectCodeTextBox = New System.Windows.Forms.TextBox()
        Me.QuantityTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPackageTextBox = New System.Windows.Forms.TextBox()
        Me.TechnologyTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedByTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedDateTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentLocationTextBox = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.DebugDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.DebugByTextBox = New System.Windows.Forms.TextBox()
        Me.DebugDateTextBox = New System.Windows.Forms.TextBox()
        Me.WoOpSlNbRejectIDTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbIDTextBox = New System.Windows.Forms.TextBox()
        Me.DebugActionsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DebugActionsListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.DebugActionsListTableAdapter()
        Me.WorkorderInfoForReInspectionTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkorderInfoForReInspectionTableAdapter()
        ReInspByLabel = New System.Windows.Forms.Label()
        ReInspRemaksLabel = New System.Windows.Forms.Label()
        ReInspStatusLabel = New System.Windows.Forms.Label()
        LabelReinspDate = New System.Windows.Forms.Label()
        OperatorLabel = New System.Windows.Forms.Label()
        SerialNumberLabel = New System.Windows.Forms.Label()
        StageLabel = New System.Windows.Forms.Label()
        OperationNameLabel = New System.Windows.Forms.Label()
        OperationSequenceNumberLabel = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        WorkOrderDateLabel = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        DefectDetailsLabel = New System.Windows.Forms.Label()
        RejectGroupNumberLabel = New System.Windows.Forms.Label()
        DefectCodeLabel = New System.Windows.Forms.Label()
        QuantityLabel = New System.Windows.Forms.Label()
        TechnologyLabel = New System.Windows.Forms.Label()
        ComponentPackageLabel = New System.Windows.Forms.Label()
        RejectedByLabel = New System.Windows.Forms.Label()
        ComponentDescriptionLabel = New System.Windows.Forms.Label()
        RejectedDateLabel = New System.Windows.Forms.Label()
        ComponentPartNumberLabel = New System.Windows.Forms.Label()
        ComponentLocationLabel = New System.Windows.Forms.Label()
        DebugDescriptionLabel = New System.Windows.Forms.Label()
        RepairDescriptionLabel = New System.Windows.Forms.Label()
        DebugByLabel = New System.Windows.Forms.Label()
        RepairActionLabel = New System.Windows.Forms.Label()
        DebugDateLabel = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.WorkOrderOpSerialNbReInspectionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkorderInfoForReInspectionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReworkBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DefectTypesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DefectCodesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TechnologyListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.ReworkBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ReworkBindingNavigator.SuspendLayout()
        CType(Me.DebugActionsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ReInspByLabel
        '
        ReInspByLabel.AutoSize = True
        ReInspByLabel.Location = New System.Drawing.Point(13, 66)
        ReInspByLabel.Name = "ReInspByLabel"
        ReInspByLabel.Size = New System.Drawing.Size(86, 13)
        ReInspByLabel.TabIndex = 35
        ReInspByLabel.Text = "ReInspected By:"
        '
        'ReInspRemaksLabel
        '
        ReInspRemaksLabel.AutoSize = True
        ReInspRemaksLabel.Location = New System.Drawing.Point(13, 40)
        ReInspRemaksLabel.Name = "ReInspRemaksLabel"
        ReInspRemaksLabel.Size = New System.Drawing.Size(118, 13)
        ReInspRemaksLabel.TabIndex = 33
        ReInspRemaksLabel.Text = "ReInspection Remarks:"
        '
        'ReInspStatusLabel
        '
        ReInspStatusLabel.AutoSize = True
        ReInspStatusLabel.Location = New System.Drawing.Point(13, 13)
        ReInspStatusLabel.Name = "ReInspStatusLabel"
        ReInspStatusLabel.Size = New System.Drawing.Size(57, 13)
        ReInspStatusLabel.TabIndex = 32
        ReInspStatusLabel.Text = "Pass/Fail :"
        '
        'LabelReinspDate
        '
        LabelReinspDate.AutoSize = True
        LabelReinspDate.Location = New System.Drawing.Point(13, 94)
        LabelReinspDate.Name = "LabelReinspDate"
        LabelReinspDate.Size = New System.Drawing.Size(97, 13)
        LabelReinspDate.TabIndex = 37
        LabelReinspDate.Text = "ReInspected Date:"
        '
        'OperatorLabel
        '
        OperatorLabel.AutoSize = True
        OperatorLabel.Location = New System.Drawing.Point(27, 265)
        OperatorLabel.Name = "OperatorLabel"
        OperatorLabel.Size = New System.Drawing.Size(51, 13)
        OperatorLabel.TabIndex = 18
        OperatorLabel.Text = "Operator:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(27, 239)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 16
        SerialNumberLabel.Text = "Serial Number:"
        '
        'StageLabel
        '
        StageLabel.AutoSize = True
        StageLabel.Location = New System.Drawing.Point(27, 213)
        StageLabel.Name = "StageLabel"
        StageLabel.Size = New System.Drawing.Size(38, 13)
        StageLabel.TabIndex = 14
        StageLabel.Text = "Stage:"
        '
        'OperationNameLabel
        '
        OperationNameLabel.AutoSize = True
        OperationNameLabel.Location = New System.Drawing.Point(27, 187)
        OperationNameLabel.Name = "OperationNameLabel"
        OperationNameLabel.Size = New System.Drawing.Size(87, 13)
        OperationNameLabel.TabIndex = 12
        OperationNameLabel.Text = "Operation Name:"
        '
        'OperationSequenceNumberLabel
        '
        OperationSequenceNumberLabel.AutoSize = True
        OperationSequenceNumberLabel.Location = New System.Drawing.Point(27, 161)
        OperationSequenceNumberLabel.Name = "OperationSequenceNumberLabel"
        OperationSequenceNumberLabel.Size = New System.Drawing.Size(148, 13)
        OperationSequenceNumberLabel.TabIndex = 10
        OperationSequenceNumberLabel.Text = "Operation Sequence Number:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(27, 135)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 8
        ProjectLabel.Text = "Project:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(27, 109)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 6
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(27, 83)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 4
        ProductCodeLabel.Text = "Product Code:"
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(27, 57)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 2
        WorkOrderDateLabel.Text = "Work Order Date:"
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(27, 31)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 0
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(27, 289)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(79, 13)
        Label2.TabIndex = 25
        Label2.Text = "Out Date Time:"
        '
        'DefectDetailsLabel
        '
        DefectDetailsLabel.AutoSize = True
        DefectDetailsLabel.Location = New System.Drawing.Point(36, 103)
        DefectDetailsLabel.Name = "DefectDetailsLabel"
        DefectDetailsLabel.Size = New System.Drawing.Size(77, 13)
        DefectDetailsLabel.TabIndex = 36
        DefectDetailsLabel.Text = "Defect Details:"
        '
        'RejectGroupNumberLabel
        '
        RejectGroupNumberLabel.AutoSize = True
        RejectGroupNumberLabel.Location = New System.Drawing.Point(36, 51)
        RejectGroupNumberLabel.Name = "RejectGroupNumberLabel"
        RejectGroupNumberLabel.Size = New System.Drawing.Size(127, 13)
        RejectGroupNumberLabel.TabIndex = 5
        RejectGroupNumberLabel.Text = "Rejection Group Number:"
        '
        'DefectCodeLabel
        '
        DefectCodeLabel.AutoSize = True
        DefectCodeLabel.Location = New System.Drawing.Point(37, 77)
        DefectCodeLabel.Name = "DefectCodeLabel"
        DefectCodeLabel.Size = New System.Drawing.Size(70, 13)
        DefectCodeLabel.TabIndex = 7
        DefectCodeLabel.Text = "Defect Code:"
        '
        'QuantityLabel
        '
        QuantityLabel.AutoSize = True
        QuantityLabel.Location = New System.Drawing.Point(37, 130)
        QuantityLabel.Name = "QuantityLabel"
        QuantityLabel.Size = New System.Drawing.Size(49, 13)
        QuantityLabel.TabIndex = 9
        QuantityLabel.Text = "Quantity:"
        '
        'TechnologyLabel
        '
        TechnologyLabel.AutoSize = True
        TechnologyLabel.Location = New System.Drawing.Point(37, 156)
        TechnologyLabel.Name = "TechnologyLabel"
        TechnologyLabel.Size = New System.Drawing.Size(66, 13)
        TechnologyLabel.TabIndex = 11
        TechnologyLabel.Text = "Technology:"
        '
        'ComponentPackageLabel
        '
        ComponentPackageLabel.AutoSize = True
        ComponentPackageLabel.Location = New System.Drawing.Point(39, 395)
        ComponentPackageLabel.Name = "ComponentPackageLabel"
        ComponentPackageLabel.Size = New System.Drawing.Size(110, 13)
        ComponentPackageLabel.TabIndex = 35
        ComponentPackageLabel.Text = "Component Package:"
        '
        'RejectedByLabel
        '
        RejectedByLabel.AutoSize = True
        RejectedByLabel.Location = New System.Drawing.Point(37, 182)
        RejectedByLabel.Name = "RejectedByLabel"
        RejectedByLabel.Size = New System.Drawing.Size(68, 13)
        RejectedByLabel.TabIndex = 13
        RejectedByLabel.Text = "Rejected By:"
        '
        'ComponentDescriptionLabel
        '
        ComponentDescriptionLabel.AutoSize = True
        ComponentDescriptionLabel.Location = New System.Drawing.Point(39, 369)
        ComponentDescriptionLabel.Name = "ComponentDescriptionLabel"
        ComponentDescriptionLabel.Size = New System.Drawing.Size(120, 13)
        ComponentDescriptionLabel.TabIndex = 33
        ComponentDescriptionLabel.Text = "Component Description:"
        '
        'RejectedDateLabel
        '
        RejectedDateLabel.AutoSize = True
        RejectedDateLabel.Location = New System.Drawing.Point(37, 208)
        RejectedDateLabel.Name = "RejectedDateLabel"
        RejectedDateLabel.Size = New System.Drawing.Size(79, 13)
        RejectedDateLabel.TabIndex = 15
        RejectedDateLabel.Text = "Rejected Date:"
        '
        'ComponentPartNumberLabel
        '
        ComponentPartNumberLabel.AutoSize = True
        ComponentPartNumberLabel.Location = New System.Drawing.Point(39, 343)
        ComponentPartNumberLabel.Name = "ComponentPartNumberLabel"
        ComponentPartNumberLabel.Size = New System.Drawing.Size(126, 13)
        ComponentPartNumberLabel.TabIndex = 31
        ComponentPartNumberLabel.Text = "Component Part Number:"
        '
        'ComponentLocationLabel
        '
        ComponentLocationLabel.AutoSize = True
        ComponentLocationLabel.Location = New System.Drawing.Point(39, 317)
        ComponentLocationLabel.Name = "ComponentLocationLabel"
        ComponentLocationLabel.Size = New System.Drawing.Size(108, 13)
        ComponentLocationLabel.TabIndex = 29
        ComponentLocationLabel.Text = "Component Location:"
        '
        'DebugDescriptionLabel
        '
        DebugDescriptionLabel.AutoSize = True
        DebugDescriptionLabel.Location = New System.Drawing.Point(37, 234)
        DebugDescriptionLabel.Name = "DebugDescriptionLabel"
        DebugDescriptionLabel.Size = New System.Drawing.Size(98, 13)
        DebugDescriptionLabel.TabIndex = 19
        DebugDescriptionLabel.Text = "Debug Description:"
        '
        'RepairDescriptionLabel
        '
        RepairDescriptionLabel.AutoSize = True
        RepairDescriptionLabel.Location = New System.Drawing.Point(39, 291)
        RepairDescriptionLabel.Name = "RepairDescriptionLabel"
        RepairDescriptionLabel.Size = New System.Drawing.Size(97, 13)
        RepairDescriptionLabel.TabIndex = 27
        RepairDescriptionLabel.Text = "Repair Description:"
        '
        'DebugByLabel
        '
        DebugByLabel.AutoSize = True
        DebugByLabel.Location = New System.Drawing.Point(39, 421)
        DebugByLabel.Name = "DebugByLabel"
        DebugByLabel.Size = New System.Drawing.Size(57, 13)
        DebugByLabel.TabIndex = 21
        DebugByLabel.Text = "Debug By:"
        '
        'RepairActionLabel
        '
        RepairActionLabel.AutoSize = True
        RepairActionLabel.Location = New System.Drawing.Point(39, 264)
        RepairActionLabel.Name = "RepairActionLabel"
        RepairActionLabel.Size = New System.Drawing.Size(74, 13)
        RepairActionLabel.TabIndex = 25
        RepairActionLabel.Text = "Repair Action:"
        '
        'DebugDateLabel
        '
        DebugDateLabel.AutoSize = True
        DebugDateLabel.Location = New System.Drawing.Point(39, 447)
        DebugDateLabel.Name = "DebugDateLabel"
        DebugDateLabel.Size = New System.Drawing.Size(68, 13)
        DebugDateLabel.TabIndex = 23
        DebugDateLabel.Text = "Debug Date:"
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(97, 34)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(228, 20)
        Me.txtSerialNb.TabIndex = 55
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(28, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 13)
        Me.Label1.TabIndex = 56
        Me.Label1.Text = "Serial No."
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.ReInspDate)
        Me.Panel1.Controls.Add(LabelReinspDate)
        Me.Panel1.Controls.Add(Me.ReInspStatusComboBox)
        Me.Panel1.Controls.Add(Me.ReInspByTextBox)
        Me.Panel1.Controls.Add(ReInspByLabel)
        Me.Panel1.Controls.Add(Me.ReinspremarksTextBox)
        Me.Panel1.Controls.Add(ReInspRemaksLabel)
        Me.Panel1.Controls.Add(ReInspStatusLabel)
        Me.Panel1.Location = New System.Drawing.Point(409, 76)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(484, 140)
        Me.Panel1.TabIndex = 58
        '
        'ReInspDate
        '
        Me.ReInspDate.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbReInspectionBindingSource, "ReInspDate", True))
        Me.ReInspDate.Location = New System.Drawing.Point(161, 91)
        Me.ReInspDate.Name = "ReInspDate"
        Me.ReInspDate.ReadOnly = True
        Me.ReInspDate.Size = New System.Drawing.Size(152, 20)
        Me.ReInspDate.TabIndex = 38
        '
        'WorkOrderOpSerialNbReInspectionBindingSource
        '
        Me.WorkOrderOpSerialNbReInspectionBindingSource.DataMember = "WorkOrderOpSerialNbReInspection"
        Me.WorkOrderOpSerialNbReInspectionBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ReInspStatusComboBox
        '
        Me.ReInspStatusComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedItem", Me.WorkOrderOpSerialNbReInspectionBindingSource, "PassFail", True))
        Me.ReInspStatusComboBox.DisplayMember = "RepairAction"
        Me.ReInspStatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ReInspStatusComboBox.FormattingEnabled = True
        Me.ReInspStatusComboBox.Items.AddRange(New Object() {"", "Pass", "Fail"})
        Me.ReInspStatusComboBox.Location = New System.Drawing.Point(161, 10)
        Me.ReInspStatusComboBox.Name = "ReInspStatusComboBox"
        Me.ReInspStatusComboBox.Size = New System.Drawing.Size(208, 21)
        Me.ReInspStatusComboBox.TabIndex = 31
        Me.ReInspStatusComboBox.ValueMember = "RepairAction"
        '
        'ReInspByTextBox
        '
        Me.ReInspByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbReInspectionBindingSource, "ReInspBy", True))
        Me.ReInspByTextBox.Location = New System.Drawing.Point(161, 63)
        Me.ReInspByTextBox.Name = "ReInspByTextBox"
        Me.ReInspByTextBox.ReadOnly = True
        Me.ReInspByTextBox.Size = New System.Drawing.Size(152, 20)
        Me.ReInspByTextBox.TabIndex = 36
        '
        'ReinspremarksTextBox
        '
        Me.ReinspremarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbReInspectionBindingSource, "ReInspRemarks", True))
        Me.ReinspremarksTextBox.Location = New System.Drawing.Point(161, 37)
        Me.ReinspremarksTextBox.Name = "ReinspremarksTextBox"
        Me.ReinspremarksTextBox.Size = New System.Drawing.Size(284, 20)
        Me.ReinspremarksTextBox.TabIndex = 34
        '
        'BtnSave
        '
        Me.BtnSave.Location = New System.Drawing.Point(377, 37)
        Me.BtnSave.Name = "BtnSave"
        Me.BtnSave.Size = New System.Drawing.Size(75, 23)
        Me.BtnSave.TabIndex = 59
        Me.BtnSave.Text = "Save"
        Me.BtnSave.UseVisualStyleBackColor = True
        '
        'OperatorTextBox
        '
        Me.OperatorTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "Operator", True))
        Me.OperatorTextBox.Location = New System.Drawing.Point(181, 262)
        Me.OperatorTextBox.Name = "OperatorTextBox"
        Me.OperatorTextBox.ReadOnly = True
        Me.OperatorTextBox.Size = New System.Drawing.Size(144, 20)
        Me.OperatorTextBox.TabIndex = 19
        Me.OperatorTextBox.TabStop = False
        '
        'WorkorderInfoForReInspectionBindingSource
        '
        Me.WorkorderInfoForReInspectionBindingSource.DataMember = "WorkorderInfoForReInspection"
        Me.WorkorderInfoForReInspectionBindingSource.DataSource = Me.DataSetPPC
        '
        'WorkOrderInfoForASerialNbBindingSource
        '
        Me.WorkOrderInfoForASerialNbBindingSource.DataMember = "WorkOrderInfoForASerialNb"
        Me.WorkOrderInfoForASerialNbBindingSource.DataSource = Me.DataSetPPC
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(181, 236)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(196, 20)
        Me.SerialNumberTextBox.TabIndex = 17
        Me.SerialNumberTextBox.TabStop = False
        '
        'StageTextBox
        '
        Me.StageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "Stage", True))
        Me.StageTextBox.Location = New System.Drawing.Point(181, 210)
        Me.StageTextBox.Name = "StageTextBox"
        Me.StageTextBox.ReadOnly = True
        Me.StageTextBox.Size = New System.Drawing.Size(144, 20)
        Me.StageTextBox.TabIndex = 15
        Me.StageTextBox.TabStop = False
        '
        'OperationNameTextBox
        '
        Me.OperationNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "OperationName", True))
        Me.OperationNameTextBox.Location = New System.Drawing.Point(181, 184)
        Me.OperationNameTextBox.Name = "OperationNameTextBox"
        Me.OperationNameTextBox.ReadOnly = True
        Me.OperationNameTextBox.Size = New System.Drawing.Size(196, 20)
        Me.OperationNameTextBox.TabIndex = 13
        Me.OperationNameTextBox.TabStop = False
        '
        'OperationSequenceNumberTextBox
        '
        Me.OperationSequenceNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "OperationSequenceNumber", True))
        Me.OperationSequenceNumberTextBox.Location = New System.Drawing.Point(181, 158)
        Me.OperationSequenceNumberTextBox.Name = "OperationSequenceNumberTextBox"
        Me.OperationSequenceNumberTextBox.ReadOnly = True
        Me.OperationSequenceNumberTextBox.Size = New System.Drawing.Size(65, 20)
        Me.OperationSequenceNumberTextBox.TabIndex = 11
        Me.OperationSequenceNumberTextBox.TabStop = False
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "Project", True))
        Me.ProjectTextBox.Location = New System.Drawing.Point(181, 132)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(158, 20)
        Me.ProjectTextBox.TabIndex = 9
        Me.ProjectTextBox.TabStop = False
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(181, 106)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(196, 20)
        Me.ProductDescriptionTextBox.TabIndex = 7
        Me.ProductDescriptionTextBox.TabStop = False
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(181, 80)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(158, 20)
        Me.ProductCodeTextBox.TabIndex = 5
        Me.ProductCodeTextBox.TabStop = False
        '
        'WorkOrderDateTextBox
        '
        Me.WorkOrderDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "WorkOrderDate", True))
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(181, 54)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(158, 20)
        Me.WorkOrderDateTextBox.TabIndex = 3
        Me.WorkOrderDateTextBox.TabStop = False
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(181, 28)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(112, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 1
        Me.WorkOrderNumberTextBox.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Label2)
        Me.Panel2.Controls.Add(Me.OutDateTimeTextBox)
        Me.Panel2.Controls.Add(Me.WorkOrderOpSerialNbIDTextBox1)
        Me.Panel2.Controls.Add(Me.ProductIDTextBox)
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
        Me.Panel2.Location = New System.Drawing.Point(15, 76)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(388, 346)
        Me.Panel2.TabIndex = 57
        '
        'OutDateTimeTextBox
        '
        Me.OutDateTimeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "OutDateTime", True))
        Me.OutDateTimeTextBox.Location = New System.Drawing.Point(181, 293)
        Me.OutDateTimeTextBox.Name = "OutDateTimeTextBox"
        Me.OutDateTimeTextBox.ReadOnly = True
        Me.OutDateTimeTextBox.Size = New System.Drawing.Size(172, 20)
        Me.OutDateTimeTextBox.TabIndex = 26
        Me.OutDateTimeTextBox.TabStop = False
        '
        'WorkOrderOpSerialNbIDTextBox1
        '
        Me.WorkOrderOpSerialNbIDTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "WorkOrderOpSerialNbID", True))
        Me.WorkOrderOpSerialNbIDTextBox1.Location = New System.Drawing.Point(181, 293)
        Me.WorkOrderOpSerialNbIDTextBox1.Name = "WorkOrderOpSerialNbIDTextBox1"
        Me.WorkOrderOpSerialNbIDTextBox1.Size = New System.Drawing.Size(10, 20)
        Me.WorkOrderOpSerialNbIDTextBox1.TabIndex = 27
        Me.WorkOrderOpSerialNbIDTextBox1.TabStop = False
        '
        'ProductIDTextBox
        '
        Me.ProductIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkorderInfoForReInspectionBindingSource, "ProductID", True))
        Me.ProductIDTextBox.Location = New System.Drawing.Point(274, 293)
        Me.ProductIDTextBox.Name = "ProductIDTextBox"
        Me.ProductIDTextBox.Size = New System.Drawing.Size(19, 20)
        Me.ProductIDTextBox.TabIndex = 28
        Me.ProductIDTextBox.TabStop = False
        '
        'RepairActionListBindingSource
        '
        Me.RepairActionListBindingSource.DataMember = "RepairActionList"
        Me.RepairActionListBindingSource.DataSource = Me.DataSetPPC
        '
        'ReworkBindingSource
        '
        Me.ReworkBindingSource.DataMember = "Rework"
        Me.ReworkBindingSource.DataSource = Me.DataSetPPC
        '
        'DefectTypesListBindingSource
        '
        Me.DefectTypesListBindingSource.DataMember = "DefectTypesList"
        Me.DefectTypesListBindingSource.DataSource = Me.DataSetPPC
        '
        'WorkOrderInfoForASerialNbTableAdapter
        '
        Me.WorkOrderInfoForASerialNbTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ApprovedProductsListTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentBakingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.InitostripdataTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
        Me.TableAdapterManager.PlanMasterTableAdapter = Nothing
        Me.TableAdapterManager.PlanProductQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductListTableAdapter = Nothing
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.ReworkTableAdapter = Nothing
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
        'WorkOrderOpSerialNbReInspectionTableAdapter
        '
        Me.WorkOrderOpSerialNbReInspectionTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderOpSerialNbRejectionsBindingSource
        '
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataMember = "WorkOrderOpSerialNbRejections"
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataSource = Me.DataSetPPC
        '
        'WorkOrderOpSerialNbRejectionsTableAdapter
        '
        Me.WorkOrderOpSerialNbRejectionsTableAdapter.ClearBeforeFill = True
        '
        'ReworkTableAdapter
        '
        Me.ReworkTableAdapter.ClearBeforeFill = True
        '
        'RepairActionListTableAdapter
        '
        Me.RepairActionListTableAdapter.ClearBeforeFill = True
        '
        'DefectCodesListBindingSource
        '
        Me.DefectCodesListBindingSource.DataMember = "DefectCodesList"
        Me.DefectCodesListBindingSource.DataSource = Me.DataSetPPC
        '
        'DefectCodesListTableAdapter
        '
        Me.DefectCodesListTableAdapter.ClearBeforeFill = True
        '
        'TechnologyListBindingSource
        '
        Me.TechnologyListBindingSource.DataMember = "TechnologyList"
        Me.TechnologyListBindingSource.DataSource = Me.DataSetPPC
        '
        'TechnologyListTableAdapter
        '
        Me.TechnologyListTableAdapter.ClearBeforeFill = True
        '
        'DefectTypesListTableAdapter
        '
        Me.DefectTypesListTableAdapter.ClearBeforeFill = True
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.Txtrejectid)
        Me.Panel3.Controls.Add(Me.lblrejectid)
        Me.Panel3.Controls.Add(Me.ButtonAddLocation)
        Me.Panel3.Controls.Add(DefectDetailsLabel)
        Me.Panel3.Controls.Add(Me.DefectDetailsTextBox)
        Me.Panel3.Controls.Add(Me.RepairActionComboBox)
        Me.Panel3.Controls.Add(Me.ReworkBindingNavigator)
        Me.Panel3.Controls.Add(RejectGroupNumberLabel)
        Me.Panel3.Controls.Add(Me.RejectGroupNumberTextBox)
        Me.Panel3.Controls.Add(DefectCodeLabel)
        Me.Panel3.Controls.Add(Me.DefectCodeTextBox)
        Me.Panel3.Controls.Add(QuantityLabel)
        Me.Panel3.Controls.Add(Me.QuantityTextBox)
        Me.Panel3.Controls.Add(TechnologyLabel)
        Me.Panel3.Controls.Add(Me.ComponentPackageTextBox)
        Me.Panel3.Controls.Add(Me.TechnologyTextBox)
        Me.Panel3.Controls.Add(ComponentPackageLabel)
        Me.Panel3.Controls.Add(RejectedByLabel)
        Me.Panel3.Controls.Add(Me.ComponentDescriptionTextBox)
        Me.Panel3.Controls.Add(Me.RejectedByTextBox)
        Me.Panel3.Controls.Add(ComponentDescriptionLabel)
        Me.Panel3.Controls.Add(RejectedDateLabel)
        Me.Panel3.Controls.Add(Me.ComponentPartNumberTextBox)
        Me.Panel3.Controls.Add(Me.RejectedDateTextBox)
        Me.Panel3.Controls.Add(ComponentPartNumberLabel)
        Me.Panel3.Controls.Add(Me.ComponentLocationTextBox)
        Me.Panel3.Controls.Add(ComponentLocationLabel)
        Me.Panel3.Controls.Add(DebugDescriptionLabel)
        Me.Panel3.Controls.Add(Me.TextBox1)
        Me.Panel3.Controls.Add(Me.DebugDescriptionTextBox)
        Me.Panel3.Controls.Add(RepairDescriptionLabel)
        Me.Panel3.Controls.Add(DebugByLabel)
        Me.Panel3.Controls.Add(Me.DebugByTextBox)
        Me.Panel3.Controls.Add(RepairActionLabel)
        Me.Panel3.Controls.Add(DebugDateLabel)
        Me.Panel3.Controls.Add(Me.DebugDateTextBox)
        Me.Panel3.Controls.Add(Me.WoOpSlNbRejectIDTextBox)
        Me.Panel3.Controls.Add(Me.WorkOrderOpSerialNbIDTextBox)
        Me.Panel3.Location = New System.Drawing.Point(410, 235)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(665, 484)
        Me.Panel3.TabIndex = 60
        '
        'Txtrejectid
        '
        Me.Txtrejectid.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "WoOpSlNbRejectID", True))
        Me.Txtrejectid.Location = New System.Drawing.Point(536, 447)
        Me.Txtrejectid.Name = "Txtrejectid"
        Me.Txtrejectid.Size = New System.Drawing.Size(100, 20)
        Me.Txtrejectid.TabIndex = 39
        '
        'lblrejectid
        '
        Me.lblrejectid.AutoSize = True
        Me.lblrejectid.Location = New System.Drawing.Point(490, 447)
        Me.lblrejectid.Name = "lblrejectid"
        Me.lblrejectid.Size = New System.Drawing.Size(15, 13)
        Me.lblrejectid.TabIndex = 38
        Me.lblrejectid.Text = "id"
        '
        'ButtonAddLocation
        '
        Me.ButtonAddLocation.Location = New System.Drawing.Point(327, 3)
        Me.ButtonAddLocation.Name = "ButtonAddLocation"
        Me.ButtonAddLocation.Size = New System.Drawing.Size(90, 23)
        Me.ButtonAddLocation.TabIndex = 37
        Me.ButtonAddLocation.Text = "Add Location"
        Me.ButtonAddLocation.UseVisualStyleBackColor = True
        '
        'DefectDetailsTextBox
        '
        Me.DefectDetailsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DefectDetails", True))
        Me.DefectDetailsTextBox.Location = New System.Drawing.Point(185, 100)
        Me.DefectDetailsTextBox.Name = "DefectDetailsTextBox"
        Me.DefectDetailsTextBox.ReadOnly = True
        Me.DefectDetailsTextBox.Size = New System.Drawing.Size(305, 20)
        Me.DefectDetailsTextBox.TabIndex = 9
        '
        'RepairActionComboBox
        '
        Me.RepairActionComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.ReworkBindingSource, "RepairAction", True))
        Me.RepairActionComboBox.DataSource = Me.RepairActionListBindingSource
        Me.RepairActionComboBox.DisplayMember = "RepairAction"
        Me.RepairActionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.RepairActionComboBox.FormattingEnabled = True
        Me.RepairActionComboBox.Location = New System.Drawing.Point(187, 261)
        Me.RepairActionComboBox.Name = "RepairActionComboBox"
        Me.RepairActionComboBox.Size = New System.Drawing.Size(208, 21)
        Me.RepairActionComboBox.TabIndex = 21
        Me.RepairActionComboBox.ValueMember = "RepairAction"
        '
        'ReworkBindingNavigator
        '
        Me.ReworkBindingNavigator.AddNewItem = Nothing
        Me.ReworkBindingNavigator.BindingSource = Me.ReworkBindingSource
        Me.ReworkBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ReworkBindingNavigator.DeleteItem = Nothing
        Me.ReworkBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ReworkBindingNavigatorSaveItem})
        Me.ReworkBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ReworkBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ReworkBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ReworkBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ReworkBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ReworkBindingNavigator.Name = "ReworkBindingNavigator"
        Me.ReworkBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ReworkBindingNavigator.Size = New System.Drawing.Size(663, 25)
        Me.ReworkBindingNavigator.TabIndex = 0
        Me.ReworkBindingNavigator.Text = "BindingNavigator1"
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
        'ReworkBindingNavigatorSaveItem
        '
        Me.ReworkBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ReworkBindingNavigatorSaveItem.Image = CType(resources.GetObject("ReworkBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ReworkBindingNavigatorSaveItem.Name = "ReworkBindingNavigatorSaveItem"
        Me.ReworkBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.ReworkBindingNavigatorSaveItem.Text = "Save Data"
        '
        'RejectGroupNumberTextBox
        '
        Me.RejectGroupNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RejectGroupNumber", True))
        Me.RejectGroupNumberTextBox.Location = New System.Drawing.Point(185, 48)
        Me.RejectGroupNumberTextBox.Name = "RejectGroupNumberTextBox"
        Me.RejectGroupNumberTextBox.ReadOnly = True
        Me.RejectGroupNumberTextBox.Size = New System.Drawing.Size(50, 20)
        Me.RejectGroupNumberTextBox.TabIndex = 6
        Me.RejectGroupNumberTextBox.TabStop = False
        '
        'DefectCodeTextBox
        '
        Me.DefectCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DefectCode", True))
        Me.DefectCodeTextBox.Location = New System.Drawing.Point(185, 74)
        Me.DefectCodeTextBox.Name = "DefectCodeTextBox"
        Me.DefectCodeTextBox.ReadOnly = True
        Me.DefectCodeTextBox.Size = New System.Drawing.Size(284, 20)
        Me.DefectCodeTextBox.TabIndex = 8
        Me.DefectCodeTextBox.TabStop = False
        '
        'QuantityTextBox
        '
        Me.QuantityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "Quantity", True))
        Me.QuantityTextBox.Location = New System.Drawing.Point(185, 127)
        Me.QuantityTextBox.Name = "QuantityTextBox"
        Me.QuantityTextBox.ReadOnly = True
        Me.QuantityTextBox.Size = New System.Drawing.Size(50, 20)
        Me.QuantityTextBox.TabIndex = 10
        Me.QuantityTextBox.TabStop = False
        '
        'ComponentPackageTextBox
        '
        Me.ComponentPackageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentPackage", True))
        Me.ComponentPackageTextBox.Location = New System.Drawing.Point(187, 392)
        Me.ComponentPackageTextBox.Name = "ComponentPackageTextBox"
        Me.ComponentPackageTextBox.ReadOnly = True
        Me.ComponentPackageTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ComponentPackageTextBox.TabIndex = 36
        Me.ComponentPackageTextBox.TabStop = False
        '
        'TechnologyTextBox
        '
        Me.TechnologyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "Technology", True))
        Me.TechnologyTextBox.Location = New System.Drawing.Point(185, 153)
        Me.TechnologyTextBox.Name = "TechnologyTextBox"
        Me.TechnologyTextBox.ReadOnly = True
        Me.TechnologyTextBox.Size = New System.Drawing.Size(232, 20)
        Me.TechnologyTextBox.TabIndex = 12
        Me.TechnologyTextBox.TabStop = False
        '
        'ComponentDescriptionTextBox
        '
        Me.ComponentDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentDescription", True))
        Me.ComponentDescriptionTextBox.Location = New System.Drawing.Point(187, 366)
        Me.ComponentDescriptionTextBox.Name = "ComponentDescriptionTextBox"
        Me.ComponentDescriptionTextBox.ReadOnly = True
        Me.ComponentDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.ComponentDescriptionTextBox.TabIndex = 34
        Me.ComponentDescriptionTextBox.TabStop = False
        '
        'RejectedByTextBox
        '
        Me.RejectedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RejectedBy", True))
        Me.RejectedByTextBox.Location = New System.Drawing.Point(185, 179)
        Me.RejectedByTextBox.Name = "RejectedByTextBox"
        Me.RejectedByTextBox.ReadOnly = True
        Me.RejectedByTextBox.Size = New System.Drawing.Size(155, 20)
        Me.RejectedByTextBox.TabIndex = 14
        Me.RejectedByTextBox.TabStop = False
        '
        'ComponentPartNumberTextBox
        '
        Me.ComponentPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentPartNumber", True))
        Me.ComponentPartNumberTextBox.Location = New System.Drawing.Point(187, 340)
        Me.ComponentPartNumberTextBox.Name = "ComponentPartNumberTextBox"
        Me.ComponentPartNumberTextBox.ReadOnly = True
        Me.ComponentPartNumberTextBox.Size = New System.Drawing.Size(155, 20)
        Me.ComponentPartNumberTextBox.TabIndex = 32
        Me.ComponentPartNumberTextBox.TabStop = False
        '
        'RejectedDateTextBox
        '
        Me.RejectedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RejectedDate", True))
        Me.RejectedDateTextBox.Location = New System.Drawing.Point(185, 205)
        Me.RejectedDateTextBox.Name = "RejectedDateTextBox"
        Me.RejectedDateTextBox.ReadOnly = True
        Me.RejectedDateTextBox.Size = New System.Drawing.Size(155, 20)
        Me.RejectedDateTextBox.TabIndex = 16
        Me.RejectedDateTextBox.TabStop = False
        '
        'ComponentLocationTextBox
        '
        Me.ComponentLocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentLocation", True))
        Me.ComponentLocationTextBox.Location = New System.Drawing.Point(187, 314)
        Me.ComponentLocationTextBox.Name = "ComponentLocationTextBox"
        Me.ComponentLocationTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ComponentLocationTextBox.TabIndex = 30
        '
        'TextBox1
        '
        Me.TextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RepairDescription", True))
        Me.TextBox1.Location = New System.Drawing.Point(187, 288)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(284, 20)
        Me.TextBox1.TabIndex = 28
        '
        'DebugDescriptionTextBox
        '
        Me.DebugDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugDescription", True))
        Me.DebugDescriptionTextBox.Location = New System.Drawing.Point(185, 231)
        Me.DebugDescriptionTextBox.Name = "DebugDescriptionTextBox"
        Me.DebugDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.DebugDescriptionTextBox.TabIndex = 18
        '
        'DebugByTextBox
        '
        Me.DebugByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugBy", True))
        Me.DebugByTextBox.Location = New System.Drawing.Point(187, 418)
        Me.DebugByTextBox.Name = "DebugByTextBox"
        Me.DebugByTextBox.ReadOnly = True
        Me.DebugByTextBox.Size = New System.Drawing.Size(155, 20)
        Me.DebugByTextBox.TabIndex = 22
        Me.DebugByTextBox.TabStop = False
        '
        'DebugDateTextBox
        '
        Me.DebugDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugDate", True))
        Me.DebugDateTextBox.Location = New System.Drawing.Point(187, 444)
        Me.DebugDateTextBox.Name = "DebugDateTextBox"
        Me.DebugDateTextBox.ReadOnly = True
        Me.DebugDateTextBox.Size = New System.Drawing.Size(155, 20)
        Me.DebugDateTextBox.TabIndex = 24
        Me.DebugDateTextBox.TabStop = False
        '
        'WoOpSlNbRejectIDTextBox
        '
        Me.WoOpSlNbRejectIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "WoOpSlNbRejectID", True))
        Me.WoOpSlNbRejectIDTextBox.Location = New System.Drawing.Point(352, 74)
        Me.WoOpSlNbRejectIDTextBox.Name = "WoOpSlNbRejectIDTextBox"
        Me.WoOpSlNbRejectIDTextBox.Size = New System.Drawing.Size(26, 20)
        Me.WoOpSlNbRejectIDTextBox.TabIndex = 2
        Me.WoOpSlNbRejectIDTextBox.TabStop = False
        '
        'WorkOrderOpSerialNbIDTextBox
        '
        Me.WorkOrderOpSerialNbIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "WorkOrderOpSerialNbID", True))
        Me.WorkOrderOpSerialNbIDTextBox.Location = New System.Drawing.Point(389, 74)
        Me.WorkOrderOpSerialNbIDTextBox.Name = "WorkOrderOpSerialNbIDTextBox"
        Me.WorkOrderOpSerialNbIDTextBox.Size = New System.Drawing.Size(29, 20)
        Me.WorkOrderOpSerialNbIDTextBox.TabIndex = 4
        Me.WorkOrderOpSerialNbIDTextBox.TabStop = False
        '
        'DebugActionsListBindingSource
        '
        Me.DebugActionsListBindingSource.DataMember = "DebugActionsList"
        Me.DebugActionsListBindingSource.DataSource = Me.DataSetPPC
        '
        'DebugActionsListTableAdapter
        '
        Me.DebugActionsListTableAdapter.ClearBeforeFill = True
        '
        'WorkorderInfoForReInspectionTableAdapter
        '
        Me.WorkorderInfoForReInspectionTableAdapter.ClearBeforeFill = True
        '
        'FormReInspection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1258, 739)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.BtnSave)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormReInspection"
        Me.Text = "FormReInspection"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.WorkOrderOpSerialNbReInspectionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkorderInfoForReInspectionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReworkBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DefectTypesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DefectCodesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TechnologyListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.ReworkBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ReworkBindingNavigator.ResumeLayout(False)
        Me.ReworkBindingNavigator.PerformLayout()
        CType(Me.DebugActionsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents WorkOrderInfoForASerialNbBindingSource As BindingSource
    Friend WithEvents WorkOrderInfoForASerialNbTableAdapter As DataSetPPCTableAdapters.WorkOrderInfoForASerialNbTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents txtSerialNb As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents WorkOrderOpSerialNbReInspectionBindingSource As BindingSource
    Friend WithEvents WorkOrderOpSerialNbReInspectionTableAdapter As DataSetPPCTableAdapters.WorkOrderOpSerialNbReInspectionTableAdapter
    Friend WithEvents ReInspDate As TextBox
    Friend WithEvents ReInspStatusComboBox As ComboBox
    Friend WithEvents ReInspByTextBox As TextBox
    Friend WithEvents ReinspremarksTextBox As TextBox
    Friend WithEvents BtnSave As Button
    Friend WithEvents OperatorTextBox As TextBox
    Friend WithEvents SerialNumberTextBox As TextBox
    Friend WithEvents StageTextBox As TextBox
    Friend WithEvents OperationNameTextBox As TextBox
    Friend WithEvents OperationSequenceNumberTextBox As TextBox
    Friend WithEvents ProjectTextBox As TextBox
    Friend WithEvents ProductDescriptionTextBox As TextBox
    Friend WithEvents ProductCodeTextBox As TextBox
    Friend WithEvents WorkOrderDateTextBox As TextBox
    Friend WithEvents WorkOrderNumberTextBox As TextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents OutDateTimeTextBox As TextBox
    Friend WithEvents WorkOrderOpSerialNbIDTextBox1 As TextBox
    Friend WithEvents ProductIDTextBox As TextBox
    Friend WithEvents WorkOrderOpSerialNbRejectionsBindingSource As BindingSource
    Friend WithEvents WorkOrderOpSerialNbRejectionsTableAdapter As DataSetPPCTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter
    Friend WithEvents ReworkBindingSource As BindingSource
    Friend WithEvents ReworkTableAdapter As DataSetPPCTableAdapters.ReworkTableAdapter
    Friend WithEvents RepairActionListBindingSource As BindingSource
    Friend WithEvents RepairActionListTableAdapter As DataSetPPCTableAdapters.RepairActionListTableAdapter
    Friend WithEvents DefectCodesListBindingSource As BindingSource
    Friend WithEvents DefectCodesListTableAdapter As DataSetPPCTableAdapters.DefectCodesListTableAdapter
    Friend WithEvents TechnologyListBindingSource As BindingSource
    Friend WithEvents TechnologyListTableAdapter As DataSetPPCTableAdapters.TechnologyListTableAdapter
    Friend WithEvents DefectTypesListBindingSource As BindingSource
    Friend WithEvents DefectTypesListTableAdapter As DataSetPPCTableAdapters.DefectTypesListTableAdapter
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Txtrejectid As TextBox
    Friend WithEvents lblrejectid As Label
    Friend WithEvents ButtonAddLocation As Button
    Friend WithEvents DefectDetailsTextBox As TextBox
    Friend WithEvents RepairActionComboBox As ComboBox
    Friend WithEvents ReworkBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents ReworkBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents RejectGroupNumberTextBox As TextBox
    Friend WithEvents DefectCodeTextBox As TextBox
    Friend WithEvents QuantityTextBox As TextBox
    Friend WithEvents ComponentPackageTextBox As TextBox
    Friend WithEvents TechnologyTextBox As TextBox
    Friend WithEvents ComponentDescriptionTextBox As TextBox
    Friend WithEvents RejectedByTextBox As TextBox
    Friend WithEvents ComponentPartNumberTextBox As TextBox
    Friend WithEvents RejectedDateTextBox As TextBox
    Friend WithEvents ComponentLocationTextBox As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents DebugDescriptionTextBox As TextBox
    Friend WithEvents DebugByTextBox As TextBox
    Friend WithEvents DebugDateTextBox As TextBox
    Friend WithEvents WoOpSlNbRejectIDTextBox As TextBox
    Friend WithEvents WorkOrderOpSerialNbIDTextBox As TextBox
    Friend WithEvents DebugActionsListBindingSource As BindingSource
    Friend WithEvents DebugActionsListTableAdapter As DataSetPPCTableAdapters.DebugActionsListTableAdapter
    Friend WithEvents WorkorderInfoForReInspectionBindingSource As BindingSource
    Friend WithEvents WorkorderInfoForReInspectionTableAdapter As DataSetPPCTableAdapters.WorkorderInfoForReInspectionTableAdapter
End Class
