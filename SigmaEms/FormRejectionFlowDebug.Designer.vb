<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRejectionFlowDebug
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
        Dim DebugDescriptionLabel As System.Windows.Forms.Label
        Dim DebugByLabel As System.Windows.Forms.Label
        Dim DefectDetailsLabel As System.Windows.Forms.Label
        Dim ComponentPackageLabel As System.Windows.Forms.Label
        Dim ComponentDescriptionLabel As System.Windows.Forms.Label
        Dim ComponentPartNumberLabel As System.Windows.Forms.Label
        Dim ComponentLocationLabel As System.Windows.Forms.Label
        Dim RepairDescriptionLabel As System.Windows.Forms.Label
        Dim RejectedDateLabel As System.Windows.Forms.Label
        Dim DebugActionLabel As System.Windows.Forms.Label
        Dim RepairActionLabel1 As System.Windows.Forms.Label
        Dim DebugDateLabel1 As System.Windows.Forms.Label
        Dim SerialNumberLabel As System.Windows.Forms.Label
        Dim StageLabel As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim RejectionFlowIdLabel1 As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim ProductIDLabel As System.Windows.Forms.Label
        Dim WorkOrderDateLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormRejectionFlowDebug))
        Me.TblRejectionFlowRejectionsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.TblRejectionFlowRejectionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetRejectionFlow = New SigmaEms.DataSetRejectionFlow()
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
        Me.DebugDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.DebugByTextBox = New System.Windows.Forms.TextBox()
        Me.DefectDetailsTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPackageTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentLocationTextBox = New System.Windows.Forms.TextBox()
        Me.RepairDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedDateTextBox = New System.Windows.Forms.TextBox()
        Me.DebugActionComboBox = New System.Windows.Forms.ComboBox()
        Me.DebugActionsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RepairActionComboBox = New System.Windows.Forms.ComboBox()
        Me.RepairActionListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DebugDateTextBox = New System.Windows.Forms.TextBox()
        Me.SerialNumberTextBox = New System.Windows.Forms.TextBox()
        Me.TblRejectionFlowBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StageTextBox = New System.Windows.Forms.TextBox()
        Me.TextBoxSerialNumberScan = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ButtonAddLocation = New System.Windows.Forms.Button()
        Me.TblRejectionFlowRejectionsTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.TblRejectionFlowRejectionsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetRejectionFlowTableAdapters.TableAdapterManager()
        Me.TblRejectionFlowTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.TblRejectionFlowTableAdapter()
        Me.DebugActionsListTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.DebugActionsListTableAdapter()
        Me.DataSetRejectionFlowBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RepairActionListTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.RepairActionListTableAdapter()
        Me.RejectionFlowIdTextBox = New System.Windows.Forms.TextBox()
        Me.DataTableWorkOrderDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataTableWorkOrderDetailsTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.DataTableWorkOrderDetailsTableAdapter()
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ProjectTextBox = New System.Windows.Forms.TextBox()
        Me.ProductIDTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderDateTextBox = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        RejectionIdLabel = New System.Windows.Forms.Label()
        RejectGroupNumberLabel = New System.Windows.Forms.Label()
        DefectCodeLabel = New System.Windows.Forms.Label()
        QuantityLabel = New System.Windows.Forms.Label()
        TechnologyLabel = New System.Windows.Forms.Label()
        RejectedByLabel = New System.Windows.Forms.Label()
        DebugDescriptionLabel = New System.Windows.Forms.Label()
        DebugByLabel = New System.Windows.Forms.Label()
        DefectDetailsLabel = New System.Windows.Forms.Label()
        ComponentPackageLabel = New System.Windows.Forms.Label()
        ComponentDescriptionLabel = New System.Windows.Forms.Label()
        ComponentPartNumberLabel = New System.Windows.Forms.Label()
        ComponentLocationLabel = New System.Windows.Forms.Label()
        RepairDescriptionLabel = New System.Windows.Forms.Label()
        RejectedDateLabel = New System.Windows.Forms.Label()
        DebugActionLabel = New System.Windows.Forms.Label()
        RepairActionLabel1 = New System.Windows.Forms.Label()
        DebugDateLabel1 = New System.Windows.Forms.Label()
        SerialNumberLabel = New System.Windows.Forms.Label()
        StageLabel = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        RejectionFlowIdLabel1 = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        ProductIDLabel = New System.Windows.Forms.Label()
        WorkOrderDateLabel = New System.Windows.Forms.Label()
        CType(Me.TblRejectionFlowRejectionsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblRejectionFlowRejectionsBindingNavigator.SuspendLayout()
        CType(Me.TblRejectionFlowRejectionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetRejectionFlow, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DebugActionsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRejectionFlowBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.DataSetRejectionFlowBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataTableWorkOrderDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'RejectionIdLabel
        '
        RejectionIdLabel.AutoSize = True
        RejectionIdLabel.Location = New System.Drawing.Point(124, 507)
        RejectionIdLabel.Name = "RejectionIdLabel"
        RejectionIdLabel.Size = New System.Drawing.Size(67, 13)
        RejectionIdLabel.TabIndex = 2
        RejectionIdLabel.Text = "Rejection Id:"
        RejectionIdLabel.Visible = False
        '
        'RejectGroupNumberLabel
        '
        RejectGroupNumberLabel.AutoSize = True
        RejectGroupNumberLabel.Location = New System.Drawing.Point(40, 47)
        RejectGroupNumberLabel.Name = "RejectGroupNumberLabel"
        RejectGroupNumberLabel.Size = New System.Drawing.Size(113, 13)
        RejectGroupNumberLabel.TabIndex = 6
        RejectGroupNumberLabel.Text = "Reject Group Number:"
        '
        'DefectCodeLabel
        '
        DefectCodeLabel.AutoSize = True
        DefectCodeLabel.Location = New System.Drawing.Point(83, 73)
        DefectCodeLabel.Name = "DefectCodeLabel"
        DefectCodeLabel.Size = New System.Drawing.Size(70, 13)
        DefectCodeLabel.TabIndex = 8
        DefectCodeLabel.Text = "Defect Code:"
        '
        'QuantityLabel
        '
        QuantityLabel.AutoSize = True
        QuantityLabel.Location = New System.Drawing.Point(104, 124)
        QuantityLabel.Name = "QuantityLabel"
        QuantityLabel.Size = New System.Drawing.Size(49, 13)
        QuantityLabel.TabIndex = 10
        QuantityLabel.Text = "Quantity:"
        '
        'TechnologyLabel
        '
        TechnologyLabel.AutoSize = True
        TechnologyLabel.Location = New System.Drawing.Point(87, 150)
        TechnologyLabel.Name = "TechnologyLabel"
        TechnologyLabel.Size = New System.Drawing.Size(66, 13)
        TechnologyLabel.TabIndex = 12
        TechnologyLabel.Text = "Technology:"
        '
        'RejectedByLabel
        '
        RejectedByLabel.AutoSize = True
        RejectedByLabel.Location = New System.Drawing.Point(85, 176)
        RejectedByLabel.Name = "RejectedByLabel"
        RejectedByLabel.Size = New System.Drawing.Size(68, 13)
        RejectedByLabel.TabIndex = 14
        RejectedByLabel.Text = "Rejected By:"
        '
        'DebugDescriptionLabel
        '
        DebugDescriptionLabel.AutoSize = True
        DebugDescriptionLabel.Location = New System.Drawing.Point(55, 228)
        DebugDescriptionLabel.Name = "DebugDescriptionLabel"
        DebugDescriptionLabel.Size = New System.Drawing.Size(98, 13)
        DebugDescriptionLabel.TabIndex = 24
        DebugDescriptionLabel.Text = "Debug Description:"
        '
        'DebugByLabel
        '
        DebugByLabel.AutoSize = True
        DebugByLabel.Location = New System.Drawing.Point(96, 438)
        DebugByLabel.Name = "DebugByLabel"
        DebugByLabel.Size = New System.Drawing.Size(57, 13)
        DebugByLabel.TabIndex = 26
        DebugByLabel.Text = "Debug By:"
        '
        'DefectDetailsLabel
        '
        DefectDetailsLabel.AutoSize = True
        DefectDetailsLabel.Location = New System.Drawing.Point(76, 98)
        DefectDetailsLabel.Name = "DefectDetailsLabel"
        DefectDetailsLabel.Size = New System.Drawing.Size(77, 13)
        DefectDetailsLabel.TabIndex = 62
        DefectDetailsLabel.Text = "Defect Details:"
        '
        'ComponentPackageLabel
        '
        ComponentPackageLabel.AutoSize = True
        ComponentPackageLabel.Location = New System.Drawing.Point(43, 412)
        ComponentPackageLabel.Name = "ComponentPackageLabel"
        ComponentPackageLabel.Size = New System.Drawing.Size(110, 13)
        ComponentPackageLabel.TabIndex = 40
        ComponentPackageLabel.Text = "Component Package:"
        '
        'ComponentDescriptionLabel
        '
        ComponentDescriptionLabel.AutoSize = True
        ComponentDescriptionLabel.Location = New System.Drawing.Point(33, 386)
        ComponentDescriptionLabel.Name = "ComponentDescriptionLabel"
        ComponentDescriptionLabel.Size = New System.Drawing.Size(120, 13)
        ComponentDescriptionLabel.TabIndex = 38
        ComponentDescriptionLabel.Text = "Component Description:"
        '
        'ComponentPartNumberLabel
        '
        ComponentPartNumberLabel.AutoSize = True
        ComponentPartNumberLabel.Location = New System.Drawing.Point(27, 360)
        ComponentPartNumberLabel.Name = "ComponentPartNumberLabel"
        ComponentPartNumberLabel.Size = New System.Drawing.Size(126, 13)
        ComponentPartNumberLabel.TabIndex = 36
        ComponentPartNumberLabel.Text = "Component Part Number:"
        '
        'ComponentLocationLabel
        '
        ComponentLocationLabel.AutoSize = True
        ComponentLocationLabel.Location = New System.Drawing.Point(45, 334)
        ComponentLocationLabel.Name = "ComponentLocationLabel"
        ComponentLocationLabel.Size = New System.Drawing.Size(108, 13)
        ComponentLocationLabel.TabIndex = 34
        ComponentLocationLabel.Text = "Component Location:"
        '
        'RepairDescriptionLabel
        '
        RepairDescriptionLabel.AutoSize = True
        RepairDescriptionLabel.Location = New System.Drawing.Point(56, 308)
        RepairDescriptionLabel.Name = "RepairDescriptionLabel"
        RepairDescriptionLabel.Size = New System.Drawing.Size(97, 13)
        RepairDescriptionLabel.TabIndex = 32
        RepairDescriptionLabel.Text = "Repair Description:"
        '
        'RejectedDateLabel
        '
        RejectedDateLabel.AutoSize = True
        RejectedDateLabel.Location = New System.Drawing.Point(74, 204)
        RejectedDateLabel.Name = "RejectedDateLabel"
        RejectedDateLabel.Size = New System.Drawing.Size(79, 13)
        RejectedDateLabel.TabIndex = 71
        RejectedDateLabel.Text = "Rejected Date:"
        '
        'DebugActionLabel
        '
        DebugActionLabel.AutoSize = True
        DebugActionLabel.Location = New System.Drawing.Point(78, 254)
        DebugActionLabel.Name = "DebugActionLabel"
        DebugActionLabel.Size = New System.Drawing.Size(75, 13)
        DebugActionLabel.TabIndex = 72
        DebugActionLabel.Text = "Debug Action:"
        '
        'RepairActionLabel1
        '
        RepairActionLabel1.AutoSize = True
        RepairActionLabel1.Location = New System.Drawing.Point(79, 281)
        RepairActionLabel1.Name = "RepairActionLabel1"
        RepairActionLabel1.Size = New System.Drawing.Size(74, 13)
        RepairActionLabel1.TabIndex = 73
        RepairActionLabel1.Text = "Repair Action:"
        '
        'DebugDateLabel1
        '
        DebugDateLabel1.AutoSize = True
        DebugDateLabel1.Location = New System.Drawing.Point(85, 464)
        DebugDateLabel1.Name = "DebugDateLabel1"
        DebugDateLabel1.Size = New System.Drawing.Size(68, 13)
        DebugDateLabel1.TabIndex = 74
        DebugDateLabel1.Text = "Debug Date:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(62, 42)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 75
        SerialNumberLabel.Text = "Serial Number:"
        '
        'StageLabel
        '
        StageLabel.AutoSize = True
        StageLabel.Location = New System.Drawing.Point(100, 68)
        StageLabel.Name = "StageLabel"
        StageLabel.Size = New System.Drawing.Size(38, 13)
        StageLabel.TabIndex = 76
        StageLabel.Text = "Stage:"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(81, 46)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(104, 13)
        Label1.TabIndex = 79
        Label1.Text = "Scan Serial Number:"
        '
        'RejectionFlowIdLabel1
        '
        RejectionFlowIdLabel1.AutoSize = True
        RejectionFlowIdLabel1.Location = New System.Drawing.Point(19, 507)
        RejectionFlowIdLabel1.Name = "RejectionFlowIdLabel1"
        RejectionFlowIdLabel1.Size = New System.Drawing.Size(92, 13)
        RejectionFlowIdLabel1.TabIndex = 80
        RejectionFlowIdLabel1.Text = "Rejection Flow Id:"
        RejectionFlowIdLabel1.Visible = False
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(33, 95)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 82
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(63, 147)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 86
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(35, 173)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 88
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(95, 199)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 90
        ProjectLabel.Text = "Project:"
        '
        'ProductIDLabel
        '
        ProductIDLabel.AutoSize = True
        ProductIDLabel.Location = New System.Drawing.Point(204, 507)
        ProductIDLabel.Name = "ProductIDLabel"
        ProductIDLabel.Size = New System.Drawing.Size(61, 13)
        ProductIDLabel.TabIndex = 92
        ProductIDLabel.Text = "Product ID:"
        ProductIDLabel.Visible = False
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(47, 121)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 95
        WorkOrderDateLabel.Text = "Work Order Date:"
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
        Me.TblRejectionFlowRejectionsBindingNavigator.Size = New System.Drawing.Size(472, 25)
        Me.TblRejectionFlowRejectionsBindingNavigator.TabIndex = 0
        Me.TblRejectionFlowRejectionsBindingNavigator.Text = "BindingNavigator1"
        '
        'TblRejectionFlowRejectionsBindingSource
        '
        Me.TblRejectionFlowRejectionsBindingSource.DataMember = "TblRejectionFlowRejections"
        Me.TblRejectionFlowRejectionsBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'DataSetRejectionFlow
        '
        Me.DataSetRejectionFlow.DataSetName = "DataSetRejectionFlow"
        Me.DataSetRejectionFlow.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        Me.RejectionIdTextBox.Location = New System.Drawing.Point(118, 503)
        Me.RejectionIdTextBox.Name = "RejectionIdTextBox"
        Me.RejectionIdTextBox.ReadOnly = True
        Me.RejectionIdTextBox.Size = New System.Drawing.Size(73, 20)
        Me.RejectionIdTextBox.TabIndex = 3
        '
        'RejectGroupNumberTextBox
        '
        Me.RejectGroupNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RejectGroupNumber", True))
        Me.RejectGroupNumberTextBox.Location = New System.Drawing.Point(159, 44)
        Me.RejectGroupNumberTextBox.Name = "RejectGroupNumberTextBox"
        Me.RejectGroupNumberTextBox.ReadOnly = True
        Me.RejectGroupNumberTextBox.Size = New System.Drawing.Size(71, 20)
        Me.RejectGroupNumberTextBox.TabIndex = 7
        '
        'DefectCodeTextBox
        '
        Me.DefectCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DefectCode", True))
        Me.DefectCodeTextBox.Location = New System.Drawing.Point(159, 70)
        Me.DefectCodeTextBox.Name = "DefectCodeTextBox"
        Me.DefectCodeTextBox.ReadOnly = True
        Me.DefectCodeTextBox.Size = New System.Drawing.Size(286, 20)
        Me.DefectCodeTextBox.TabIndex = 9
        '
        'QuantityTextBox
        '
        Me.QuantityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "Quantity", True))
        Me.QuantityTextBox.Location = New System.Drawing.Point(159, 121)
        Me.QuantityTextBox.Name = "QuantityTextBox"
        Me.QuantityTextBox.ReadOnly = True
        Me.QuantityTextBox.Size = New System.Drawing.Size(71, 20)
        Me.QuantityTextBox.TabIndex = 11
        '
        'TechnologyTextBox
        '
        Me.TechnologyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "Technology", True))
        Me.TechnologyTextBox.Location = New System.Drawing.Point(159, 147)
        Me.TechnologyTextBox.Name = "TechnologyTextBox"
        Me.TechnologyTextBox.ReadOnly = True
        Me.TechnologyTextBox.Size = New System.Drawing.Size(286, 20)
        Me.TechnologyTextBox.TabIndex = 13
        '
        'RejectedByTextBox
        '
        Me.RejectedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RejectedBy", True))
        Me.RejectedByTextBox.Location = New System.Drawing.Point(159, 173)
        Me.RejectedByTextBox.Name = "RejectedByTextBox"
        Me.RejectedByTextBox.ReadOnly = True
        Me.RejectedByTextBox.Size = New System.Drawing.Size(200, 20)
        Me.RejectedByTextBox.TabIndex = 15
        '
        'DebugDescriptionTextBox
        '
        Me.DebugDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DebugDescription", True))
        Me.DebugDescriptionTextBox.Location = New System.Drawing.Point(159, 225)
        Me.DebugDescriptionTextBox.Name = "DebugDescriptionTextBox"
        Me.DebugDescriptionTextBox.Size = New System.Drawing.Size(286, 20)
        Me.DebugDescriptionTextBox.TabIndex = 25
        '
        'DebugByTextBox
        '
        Me.DebugByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DebugBy", True))
        Me.DebugByTextBox.Location = New System.Drawing.Point(159, 435)
        Me.DebugByTextBox.Name = "DebugByTextBox"
        Me.DebugByTextBox.ReadOnly = True
        Me.DebugByTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DebugByTextBox.TabIndex = 27
        '
        'DefectDetailsTextBox
        '
        Me.DefectDetailsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DefectDetails", True))
        Me.DefectDetailsTextBox.Location = New System.Drawing.Point(159, 95)
        Me.DefectDetailsTextBox.Name = "DefectDetailsTextBox"
        Me.DefectDetailsTextBox.ReadOnly = True
        Me.DefectDetailsTextBox.Size = New System.Drawing.Size(286, 20)
        Me.DefectDetailsTextBox.TabIndex = 63
        '
        'ComponentPackageTextBox
        '
        Me.ComponentPackageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentPackage", True))
        Me.ComponentPackageTextBox.Location = New System.Drawing.Point(159, 409)
        Me.ComponentPackageTextBox.Name = "ComponentPackageTextBox"
        Me.ComponentPackageTextBox.ReadOnly = True
        Me.ComponentPackageTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ComponentPackageTextBox.TabIndex = 41
        '
        'ComponentDescriptionTextBox
        '
        Me.ComponentDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentDescription", True))
        Me.ComponentDescriptionTextBox.Location = New System.Drawing.Point(159, 383)
        Me.ComponentDescriptionTextBox.Name = "ComponentDescriptionTextBox"
        Me.ComponentDescriptionTextBox.ReadOnly = True
        Me.ComponentDescriptionTextBox.Size = New System.Drawing.Size(286, 20)
        Me.ComponentDescriptionTextBox.TabIndex = 39
        '
        'ComponentPartNumberTextBox
        '
        Me.ComponentPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentPartNumber", True))
        Me.ComponentPartNumberTextBox.Location = New System.Drawing.Point(159, 357)
        Me.ComponentPartNumberTextBox.Name = "ComponentPartNumberTextBox"
        Me.ComponentPartNumberTextBox.ReadOnly = True
        Me.ComponentPartNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ComponentPartNumberTextBox.TabIndex = 37
        '
        'ComponentLocationTextBox
        '
        Me.ComponentLocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "ComponentLocation", True))
        Me.ComponentLocationTextBox.Location = New System.Drawing.Point(159, 331)
        Me.ComponentLocationTextBox.Name = "ComponentLocationTextBox"
        Me.ComponentLocationTextBox.Size = New System.Drawing.Size(71, 20)
        Me.ComponentLocationTextBox.TabIndex = 35
        '
        'RepairDescriptionTextBox
        '
        Me.RepairDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RepairDescription", True))
        Me.RepairDescriptionTextBox.Location = New System.Drawing.Point(159, 305)
        Me.RepairDescriptionTextBox.Name = "RepairDescriptionTextBox"
        Me.RepairDescriptionTextBox.Size = New System.Drawing.Size(286, 20)
        Me.RepairDescriptionTextBox.TabIndex = 33
        '
        'RejectedDateTextBox
        '
        Me.RejectedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RejectedDate", True))
        Me.RejectedDateTextBox.Location = New System.Drawing.Point(159, 199)
        Me.RejectedDateTextBox.Name = "RejectedDateTextBox"
        Me.RejectedDateTextBox.ReadOnly = True
        Me.RejectedDateTextBox.Size = New System.Drawing.Size(200, 20)
        Me.RejectedDateTextBox.TabIndex = 72
        '
        'DebugActionComboBox
        '
        Me.DebugActionComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DebugAction", True))
        Me.DebugActionComboBox.DataSource = Me.DebugActionsListBindingSource
        Me.DebugActionComboBox.DisplayMember = "DebugAction"
        Me.DebugActionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.DebugActionComboBox.FormattingEnabled = True
        Me.DebugActionComboBox.Location = New System.Drawing.Point(159, 251)
        Me.DebugActionComboBox.Name = "DebugActionComboBox"
        Me.DebugActionComboBox.Size = New System.Drawing.Size(233, 21)
        Me.DebugActionComboBox.TabIndex = 73
        Me.DebugActionComboBox.ValueMember = "DebugAction"
        '
        'DebugActionsListBindingSource
        '
        Me.DebugActionsListBindingSource.DataMember = "DebugActionsList"
        Me.DebugActionsListBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'RepairActionComboBox
        '
        Me.RepairActionComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "RepairAction", True))
        Me.RepairActionComboBox.DataSource = Me.RepairActionListBindingSource
        Me.RepairActionComboBox.DisplayMember = "RepairAction"
        Me.RepairActionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.RepairActionComboBox.FormattingEnabled = True
        Me.RepairActionComboBox.Location = New System.Drawing.Point(159, 278)
        Me.RepairActionComboBox.Name = "RepairActionComboBox"
        Me.RepairActionComboBox.Size = New System.Drawing.Size(233, 21)
        Me.RepairActionComboBox.TabIndex = 74
        Me.RepairActionComboBox.ValueMember = "RepairAction"
        '
        'RepairActionListBindingSource
        '
        Me.RepairActionListBindingSource.DataMember = "RepairActionList"
        Me.RepairActionListBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'DebugDateTextBox
        '
        Me.DebugDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowRejectionsBindingSource, "DebugDate", True))
        Me.DebugDateTextBox.Location = New System.Drawing.Point(159, 461)
        Me.DebugDateTextBox.Name = "DebugDateTextBox"
        Me.DebugDateTextBox.ReadOnly = True
        Me.DebugDateTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DebugDateTextBox.TabIndex = 75
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(144, 39)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SerialNumberTextBox.TabIndex = 76
        '
        'TblRejectionFlowBindingSource
        '
        Me.TblRejectionFlowBindingSource.DataMember = "TblRejectionFlow"
        Me.TblRejectionFlowBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'StageTextBox
        '
        Me.StageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowBindingSource, "Stage", True))
        Me.StageTextBox.Location = New System.Drawing.Point(144, 65)
        Me.StageTextBox.Name = "StageTextBox"
        Me.StageTextBox.ReadOnly = True
        Me.StageTextBox.Size = New System.Drawing.Size(200, 20)
        Me.StageTextBox.TabIndex = 77
        '
        'TextBoxSerialNumberScan
        '
        Me.TextBoxSerialNumberScan.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxSerialNumberScan.Location = New System.Drawing.Point(191, 43)
        Me.TextBoxSerialNumberScan.Name = "TextBoxSerialNumberScan"
        Me.TextBoxSerialNumberScan.Size = New System.Drawing.Size(201, 20)
        Me.TextBoxSerialNumberScan.TabIndex = 78
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.ButtonAddLocation)
        Me.Panel1.Controls.Add(Me.RejectGroupNumberTextBox)
        Me.Panel1.Controls.Add(Me.DefectDetailsTextBox)
        Me.Panel1.Controls.Add(DefectDetailsLabel)
        Me.Panel1.Controls.Add(Me.ComponentPackageTextBox)
        Me.Panel1.Controls.Add(ComponentPackageLabel)
        Me.Panel1.Controls.Add(Me.ComponentDescriptionTextBox)
        Me.Panel1.Controls.Add(ComponentDescriptionLabel)
        Me.Panel1.Controls.Add(DebugDateLabel1)
        Me.Panel1.Controls.Add(Me.ComponentPartNumberTextBox)
        Me.Panel1.Controls.Add(Me.DebugDateTextBox)
        Me.Panel1.Controls.Add(ComponentPartNumberLabel)
        Me.Panel1.Controls.Add(Me.TblRejectionFlowRejectionsBindingNavigator)
        Me.Panel1.Controls.Add(RepairActionLabel1)
        Me.Panel1.Controls.Add(Me.ComponentLocationTextBox)
        Me.Panel1.Controls.Add(Me.RepairActionComboBox)
        Me.Panel1.Controls.Add(ComponentLocationLabel)
        Me.Panel1.Controls.Add(DebugActionLabel)
        Me.Panel1.Controls.Add(Me.RepairDescriptionTextBox)
        Me.Panel1.Controls.Add(Me.DebugActionComboBox)
        Me.Panel1.Controls.Add(RepairDescriptionLabel)
        Me.Panel1.Controls.Add(RejectedDateLabel)
        Me.Panel1.Controls.Add(Me.DebugByTextBox)
        Me.Panel1.Controls.Add(Me.RejectedDateTextBox)
        Me.Panel1.Controls.Add(DebugByLabel)
        Me.Panel1.Controls.Add(Me.DebugDescriptionTextBox)
        Me.Panel1.Controls.Add(DebugDescriptionLabel)
        Me.Panel1.Controls.Add(Me.RejectedByTextBox)
        Me.Panel1.Controls.Add(RejectedByLabel)
        Me.Panel1.Controls.Add(RejectGroupNumberLabel)
        Me.Panel1.Controls.Add(Me.TechnologyTextBox)
        Me.Panel1.Controls.Add(TechnologyLabel)
        Me.Panel1.Controls.Add(DefectCodeLabel)
        Me.Panel1.Controls.Add(Me.QuantityTextBox)
        Me.Panel1.Controls.Add(Me.DefectCodeTextBox)
        Me.Panel1.Controls.Add(QuantityLabel)
        Me.Panel1.Location = New System.Drawing.Point(475, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(474, 508)
        Me.Panel1.TabIndex = 80
        '
        'ButtonAddLocation
        '
        Me.ButtonAddLocation.Location = New System.Drawing.Point(245, 1)
        Me.ButtonAddLocation.Name = "ButtonAddLocation"
        Me.ButtonAddLocation.Size = New System.Drawing.Size(93, 23)
        Me.ButtonAddLocation.TabIndex = 76
        Me.ButtonAddLocation.Text = "Add Location"
        Me.ButtonAddLocation.UseVisualStyleBackColor = True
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
        Me.TableAdapterManager.TblRejectionFlowTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetRejectionFlowTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TblRejectionFlowTableAdapter
        '
        Me.TblRejectionFlowTableAdapter.ClearBeforeFill = True
        '
        'DebugActionsListTableAdapter
        '
        Me.DebugActionsListTableAdapter.ClearBeforeFill = True
        '
        'DataSetRejectionFlowBindingSource
        '
        Me.DataSetRejectionFlowBindingSource.DataSource = Me.DataSetRejectionFlow
        Me.DataSetRejectionFlowBindingSource.Position = 0
        '
        'RepairActionListTableAdapter
        '
        Me.RepairActionListTableAdapter.ClearBeforeFill = True
        '
        'RejectionFlowIdTextBox
        '
        Me.RejectionFlowIdTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblRejectionFlowBindingSource, "RejectionFlowId", True))
        Me.RejectionFlowIdTextBox.Location = New System.Drawing.Point(20, 503)
        Me.RejectionFlowIdTextBox.Name = "RejectionFlowIdTextBox"
        Me.RejectionFlowIdTextBox.ReadOnly = True
        Me.RejectionFlowIdTextBox.Size = New System.Drawing.Size(91, 20)
        Me.RejectionFlowIdTextBox.TabIndex = 81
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
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(144, 92)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(200, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 83
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(144, 144)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ProductCodeTextBox.TabIndex = 87
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(144, 170)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ProductDescriptionTextBox.TabIndex = 89
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "Project", True))
        Me.ProjectTextBox.Location = New System.Drawing.Point(144, 196)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ProjectTextBox.TabIndex = 91
        '
        'ProductIDTextBox
        '
        Me.ProductIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "ProductID", True))
        Me.ProductIDTextBox.Location = New System.Drawing.Point(196, 503)
        Me.ProductIDTextBox.Name = "ProductIDTextBox"
        Me.ProductIDTextBox.ReadOnly = True
        Me.ProductIDTextBox.Size = New System.Drawing.Size(69, 20)
        Me.ProductIDTextBox.TabIndex = 93
        '
        'WorkOrderDateTextBox
        '
        Me.WorkOrderDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataTableWorkOrderDetailsBindingSource, "WorkOrderDate", True))
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(144, 118)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(200, 20)
        Me.WorkOrderDateTextBox.TabIndex = 96
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.ProductCodeTextBox)
        Me.Panel2.Controls.Add(WorkOrderDateLabel)
        Me.Panel2.Controls.Add(Me.SerialNumberTextBox)
        Me.Panel2.Controls.Add(Me.WorkOrderDateTextBox)
        Me.Panel2.Controls.Add(SerialNumberLabel)
        Me.Panel2.Controls.Add(WorkOrderNumberLabel)
        Me.Panel2.Controls.Add(Me.StageTextBox)
        Me.Panel2.Controls.Add(Me.WorkOrderNumberTextBox)
        Me.Panel2.Controls.Add(StageLabel)
        Me.Panel2.Controls.Add(ProductCodeLabel)
        Me.Panel2.Controls.Add(Me.ProjectTextBox)
        Me.Panel2.Controls.Add(ProjectLabel)
        Me.Panel2.Controls.Add(ProductDescriptionLabel)
        Me.Panel2.Controls.Add(Me.ProductDescriptionTextBox)
        Me.Panel2.Location = New System.Drawing.Point(62, 129)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(376, 255)
        Me.Panel2.TabIndex = 97
        '
        'FormRejectionFlowDebug
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(969, 540)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(ProductIDLabel)
        Me.Controls.Add(Me.ProductIDTextBox)
        Me.Controls.Add(RejectionFlowIdLabel1)
        Me.Controls.Add(Me.RejectionFlowIdTextBox)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.TextBoxSerialNumberScan)
        Me.Controls.Add(RejectionIdLabel)
        Me.Controls.Add(Me.RejectionIdTextBox)
        Me.Name = "FormRejectionFlowDebug"
        Me.Text = "FormRejectionFlowDebug"
        CType(Me.TblRejectionFlowRejectionsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblRejectionFlowRejectionsBindingNavigator.ResumeLayout(False)
        Me.TblRejectionFlowRejectionsBindingNavigator.PerformLayout()
        CType(Me.TblRejectionFlowRejectionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetRejectionFlow, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DebugActionsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRejectionFlowBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataSetRejectionFlowBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataTableWorkOrderDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents DebugDescriptionTextBox As TextBox
    Friend WithEvents DebugByTextBox As TextBox
    Friend WithEvents DefectDetailsTextBox As TextBox
    Friend WithEvents ComponentPackageTextBox As TextBox
    Friend WithEvents ComponentDescriptionTextBox As TextBox
    Friend WithEvents ComponentPartNumberTextBox As TextBox
    Friend WithEvents ComponentLocationTextBox As TextBox
    Friend WithEvents RepairDescriptionTextBox As TextBox
    Friend WithEvents RejectedDateTextBox As TextBox
    Friend WithEvents DebugActionComboBox As ComboBox
    Friend WithEvents RepairActionComboBox As ComboBox
    Friend WithEvents DebugDateTextBox As TextBox
    Friend WithEvents TblRejectionFlowBindingSource As BindingSource
    Friend WithEvents TblRejectionFlowTableAdapter As DataSetRejectionFlowTableAdapters.TblRejectionFlowTableAdapter
    Friend WithEvents SerialNumberTextBox As TextBox
    Friend WithEvents StageTextBox As TextBox
    Friend WithEvents TextBoxSerialNumberScan As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents DebugActionsListBindingSource As BindingSource
    Friend WithEvents DebugActionsListTableAdapter As DataSetRejectionFlowTableAdapters.DebugActionsListTableAdapter
    Friend WithEvents DataSetRejectionFlowBindingSource As BindingSource
    Friend WithEvents RepairActionListBindingSource As BindingSource
    Friend WithEvents RepairActionListTableAdapter As DataSetRejectionFlowTableAdapters.RepairActionListTableAdapter
    Friend WithEvents RejectionFlowIdTextBox As TextBox
    Friend WithEvents DataTableWorkOrderDetailsBindingSource As BindingSource
    Friend WithEvents DataTableWorkOrderDetailsTableAdapter As DataSetRejectionFlowTableAdapters.DataTableWorkOrderDetailsTableAdapter
    Friend WithEvents WorkOrderNumberTextBox As TextBox
    Friend WithEvents ProductCodeTextBox As TextBox
    Friend WithEvents ProductDescriptionTextBox As TextBox
    Friend WithEvents ProjectTextBox As TextBox
    Friend WithEvents ProductIDTextBox As TextBox
    Friend WithEvents WorkOrderDateTextBox As TextBox
    Friend WithEvents ButtonAddLocation As Button
    Friend WithEvents Panel2 As Panel
End Class
