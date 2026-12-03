<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDebug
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
        Dim DefectDetailsLabel As System.Windows.Forms.Label
        Dim LblRespDept As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDebug))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.DebugDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.DebugByTextBox = New System.Windows.Forms.TextBox()
        Me.DebugDateTextBox = New System.Windows.Forms.TextBox()
        Me.RepairDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentLocationTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPackageTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.ReworkTableAdapter = New SigmaEms.DataSetPPCTableAdapters.ReworkTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cmbDept = New System.Windows.Forms.ComboBox()
        Me.Txtrejectid = New System.Windows.Forms.TextBox()
        Me.lblrejectid = New System.Windows.Forms.Label()
        Me.ButtonAddLocation = New System.Windows.Forms.Button()
        Me.DefectDetailsTextBox = New System.Windows.Forms.TextBox()
        Me.DebugActionComboBox = New System.Windows.Forms.ComboBox()
        Me.DebugActionsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RepairActionComboBox = New System.Windows.Forms.ComboBox()
        Me.RepairActionListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.ProductIDTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderInfoForASerialNbTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderInfoForASerialNbTableAdapter()
        Me.RepairActionListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.RepairActionListTableAdapter()
        Me.DebugActionsListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.DebugActionsListTableAdapter()
        Me.ViewUnitLocWoOperationsDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderOpSerialNbID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MarkElephant = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Emp = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OutDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ViewUnitLocWoOperationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.ViewUnitLocWoOperationsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.ViewUnitLocWoOperationsTableAdapter()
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
        DefectDetailsLabel = New System.Windows.Forms.Label()
        LblRespDept = New System.Windows.Forms.Label()
        CType(Me.ReworkBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ReworkBindingNavigator.SuspendLayout()
        CType(Me.ReworkBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.DebugActionsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        'RejectedByLabel
        '
        RejectedByLabel.AutoSize = True
        RejectedByLabel.Location = New System.Drawing.Point(37, 182)
        RejectedByLabel.Name = "RejectedByLabel"
        RejectedByLabel.Size = New System.Drawing.Size(68, 13)
        RejectedByLabel.TabIndex = 13
        RejectedByLabel.Text = "Rejected By:"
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
        'DebugActionLabel
        '
        DebugActionLabel.AutoSize = True
        DebugActionLabel.Location = New System.Drawing.Point(35, 290)
        DebugActionLabel.Name = "DebugActionLabel"
        DebugActionLabel.Size = New System.Drawing.Size(75, 13)
        DebugActionLabel.TabIndex = 17
        DebugActionLabel.Text = "Debug Action:"
        '
        'DebugDescriptionLabel
        '
        DebugDescriptionLabel.AutoSize = True
        DebugDescriptionLabel.Location = New System.Drawing.Point(36, 264)
        DebugDescriptionLabel.Name = "DebugDescriptionLabel"
        DebugDescriptionLabel.Size = New System.Drawing.Size(98, 13)
        DebugDescriptionLabel.TabIndex = 19
        DebugDescriptionLabel.Text = "Debug Description:"
        '
        'DebugByLabel
        '
        DebugByLabel.AutoSize = True
        DebugByLabel.Location = New System.Drawing.Point(37, 474)
        DebugByLabel.Name = "DebugByLabel"
        DebugByLabel.Size = New System.Drawing.Size(57, 13)
        DebugByLabel.TabIndex = 21
        DebugByLabel.Text = "Debug By:"
        '
        'DebugDateLabel
        '
        DebugDateLabel.AutoSize = True
        DebugDateLabel.Location = New System.Drawing.Point(37, 500)
        DebugDateLabel.Name = "DebugDateLabel"
        DebugDateLabel.Size = New System.Drawing.Size(68, 13)
        DebugDateLabel.TabIndex = 23
        DebugDateLabel.Text = "Debug Date:"
        '
        'RepairActionLabel
        '
        RepairActionLabel.AutoSize = True
        RepairActionLabel.Location = New System.Drawing.Point(37, 317)
        RepairActionLabel.Name = "RepairActionLabel"
        RepairActionLabel.Size = New System.Drawing.Size(74, 13)
        RepairActionLabel.TabIndex = 25
        RepairActionLabel.Text = "Repair Action:"
        '
        'RepairDescriptionLabel
        '
        RepairDescriptionLabel.AutoSize = True
        RepairDescriptionLabel.Location = New System.Drawing.Point(37, 344)
        RepairDescriptionLabel.Name = "RepairDescriptionLabel"
        RepairDescriptionLabel.Size = New System.Drawing.Size(97, 13)
        RepairDescriptionLabel.TabIndex = 27
        RepairDescriptionLabel.Text = "Repair Description:"
        '
        'ComponentLocationLabel
        '
        ComponentLocationLabel.AutoSize = True
        ComponentLocationLabel.Location = New System.Drawing.Point(37, 370)
        ComponentLocationLabel.Name = "ComponentLocationLabel"
        ComponentLocationLabel.Size = New System.Drawing.Size(108, 13)
        ComponentLocationLabel.TabIndex = 29
        ComponentLocationLabel.Text = "Component Location:"
        '
        'ComponentPartNumberLabel
        '
        ComponentPartNumberLabel.AutoSize = True
        ComponentPartNumberLabel.Location = New System.Drawing.Point(37, 396)
        ComponentPartNumberLabel.Name = "ComponentPartNumberLabel"
        ComponentPartNumberLabel.Size = New System.Drawing.Size(126, 13)
        ComponentPartNumberLabel.TabIndex = 31
        ComponentPartNumberLabel.Text = "Component Part Number:"
        '
        'ComponentDescriptionLabel
        '
        ComponentDescriptionLabel.AutoSize = True
        ComponentDescriptionLabel.Location = New System.Drawing.Point(37, 422)
        ComponentDescriptionLabel.Name = "ComponentDescriptionLabel"
        ComponentDescriptionLabel.Size = New System.Drawing.Size(120, 13)
        ComponentDescriptionLabel.TabIndex = 33
        ComponentDescriptionLabel.Text = "Component Description:"
        '
        'ComponentPackageLabel
        '
        ComponentPackageLabel.AutoSize = True
        ComponentPackageLabel.Location = New System.Drawing.Point(37, 448)
        ComponentPackageLabel.Name = "ComponentPackageLabel"
        ComponentPackageLabel.Size = New System.Drawing.Size(110, 13)
        ComponentPackageLabel.TabIndex = 35
        ComponentPackageLabel.Text = "Component Package:"
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(35, 14)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 0
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(35, 40)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 2
        WorkOrderDateLabel.Text = "Work Order Date:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(35, 66)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 4
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(35, 92)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 6
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(35, 118)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 8
        ProjectLabel.Text = "Project:"
        '
        'OperationSequenceNumberLabel
        '
        OperationSequenceNumberLabel.AutoSize = True
        OperationSequenceNumberLabel.Location = New System.Drawing.Point(35, 144)
        OperationSequenceNumberLabel.Name = "OperationSequenceNumberLabel"
        OperationSequenceNumberLabel.Size = New System.Drawing.Size(148, 13)
        OperationSequenceNumberLabel.TabIndex = 10
        OperationSequenceNumberLabel.Text = "Operation Sequence Number:"
        '
        'OperationNameLabel
        '
        OperationNameLabel.AutoSize = True
        OperationNameLabel.Location = New System.Drawing.Point(35, 170)
        OperationNameLabel.Name = "OperationNameLabel"
        OperationNameLabel.Size = New System.Drawing.Size(87, 13)
        OperationNameLabel.TabIndex = 12
        OperationNameLabel.Text = "Operation Name:"
        '
        'StageLabel
        '
        StageLabel.AutoSize = True
        StageLabel.Location = New System.Drawing.Point(35, 196)
        StageLabel.Name = "StageLabel"
        StageLabel.Size = New System.Drawing.Size(38, 13)
        StageLabel.TabIndex = 14
        StageLabel.Text = "Stage:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(35, 222)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 16
        SerialNumberLabel.Text = "Serial Number:"
        '
        'OperatorLabel
        '
        OperatorLabel.AutoSize = True
        OperatorLabel.Location = New System.Drawing.Point(35, 248)
        OperatorLabel.Name = "OperatorLabel"
        OperatorLabel.Size = New System.Drawing.Size(51, 13)
        OperatorLabel.TabIndex = 18
        OperatorLabel.Text = "Operator:"
        '
        'OutDateTimeLabel
        '
        OutDateTimeLabel.AutoSize = True
        OutDateTimeLabel.Location = New System.Drawing.Point(35, 274)
        OutDateTimeLabel.Name = "OutDateTimeLabel"
        OutDateTimeLabel.Size = New System.Drawing.Size(79, 13)
        OutDateTimeLabel.TabIndex = 20
        OutDateTimeLabel.Text = "Out Date Time:"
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
        'LblRespDept
        '
        LblRespDept.AutoSize = True
        LblRespDept.Location = New System.Drawing.Point(35, 238)
        LblRespDept.Name = "LblRespDept"
        LblRespDept.Size = New System.Drawing.Size(126, 13)
        LblRespDept.TabIndex = 42
        LblRespDept.Text = "Responsible Department:"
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
        Me.ReworkBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ReworkBindingNavigator.Size = New System.Drawing.Size(649, 31)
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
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
        'DebugDescriptionTextBox
        '
        Me.DebugDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugDescription", True))
        Me.DebugDescriptionTextBox.Location = New System.Drawing.Point(184, 261)
        Me.DebugDescriptionTextBox.Name = "DebugDescriptionTextBox"
        Me.DebugDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.DebugDescriptionTextBox.TabIndex = 18
        '
        'DebugByTextBox
        '
        Me.DebugByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugBy", True))
        Me.DebugByTextBox.Location = New System.Drawing.Point(185, 471)
        Me.DebugByTextBox.Name = "DebugByTextBox"
        Me.DebugByTextBox.ReadOnly = True
        Me.DebugByTextBox.Size = New System.Drawing.Size(155, 20)
        Me.DebugByTextBox.TabIndex = 22
        Me.DebugByTextBox.TabStop = False
        '
        'DebugDateTextBox
        '
        Me.DebugDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "DebugDate", True))
        Me.DebugDateTextBox.Location = New System.Drawing.Point(185, 497)
        Me.DebugDateTextBox.Name = "DebugDateTextBox"
        Me.DebugDateTextBox.ReadOnly = True
        Me.DebugDateTextBox.Size = New System.Drawing.Size(155, 20)
        Me.DebugDateTextBox.TabIndex = 24
        Me.DebugDateTextBox.TabStop = False
        '
        'RepairDescriptionTextBox
        '
        Me.RepairDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "RepairDescription", True))
        Me.RepairDescriptionTextBox.Location = New System.Drawing.Point(185, 341)
        Me.RepairDescriptionTextBox.Name = "RepairDescriptionTextBox"
        Me.RepairDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.RepairDescriptionTextBox.TabIndex = 28
        '
        'ComponentLocationTextBox
        '
        Me.ComponentLocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentLocation", True))
        Me.ComponentLocationTextBox.Location = New System.Drawing.Point(185, 367)
        Me.ComponentLocationTextBox.Name = "ComponentLocationTextBox"
        Me.ComponentLocationTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ComponentLocationTextBox.TabIndex = 30
        '
        'ComponentPartNumberTextBox
        '
        Me.ComponentPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentPartNumber", True))
        Me.ComponentPartNumberTextBox.Location = New System.Drawing.Point(185, 393)
        Me.ComponentPartNumberTextBox.Name = "ComponentPartNumberTextBox"
        Me.ComponentPartNumberTextBox.ReadOnly = True
        Me.ComponentPartNumberTextBox.Size = New System.Drawing.Size(155, 20)
        Me.ComponentPartNumberTextBox.TabIndex = 32
        Me.ComponentPartNumberTextBox.TabStop = False
        '
        'ComponentDescriptionTextBox
        '
        Me.ComponentDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentDescription", True))
        Me.ComponentDescriptionTextBox.Location = New System.Drawing.Point(185, 419)
        Me.ComponentDescriptionTextBox.Name = "ComponentDescriptionTextBox"
        Me.ComponentDescriptionTextBox.ReadOnly = True
        Me.ComponentDescriptionTextBox.Size = New System.Drawing.Size(284, 20)
        Me.ComponentDescriptionTextBox.TabIndex = 34
        Me.ComponentDescriptionTextBox.TabStop = False
        '
        'ComponentPackageTextBox
        '
        Me.ComponentPackageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "ComponentPackage", True))
        Me.ComponentPackageTextBox.Location = New System.Drawing.Point(185, 445)
        Me.ComponentPackageTextBox.Name = "ComponentPackageTextBox"
        Me.ComponentPackageTextBox.ReadOnly = True
        Me.ComponentPackageTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ComponentPackageTextBox.TabIndex = 36
        Me.ComponentPackageTextBox.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(23, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 13)
        Me.Label1.TabIndex = 51
        Me.Label1.Text = "Serial No."
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(92, 32)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(228, 20)
        Me.txtSerialNb.TabIndex = 1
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
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.cmbDept)
        Me.Panel1.Controls.Add(LblRespDept)
        Me.Panel1.Controls.Add(Me.Txtrejectid)
        Me.Panel1.Controls.Add(Me.lblrejectid)
        Me.Panel1.Controls.Add(Me.ButtonAddLocation)
        Me.Panel1.Controls.Add(DefectDetailsLabel)
        Me.Panel1.Controls.Add(Me.DefectDetailsTextBox)
        Me.Panel1.Controls.Add(Me.DebugActionComboBox)
        Me.Panel1.Controls.Add(Me.RepairActionComboBox)
        Me.Panel1.Controls.Add(Me.ReworkBindingNavigator)
        Me.Panel1.Controls.Add(RejectGroupNumberLabel)
        Me.Panel1.Controls.Add(Me.RejectGroupNumberTextBox)
        Me.Panel1.Controls.Add(DefectCodeLabel)
        Me.Panel1.Controls.Add(Me.DefectCodeTextBox)
        Me.Panel1.Controls.Add(QuantityLabel)
        Me.Panel1.Controls.Add(Me.QuantityTextBox)
        Me.Panel1.Controls.Add(TechnologyLabel)
        Me.Panel1.Controls.Add(Me.ComponentPackageTextBox)
        Me.Panel1.Controls.Add(Me.TechnologyTextBox)
        Me.Panel1.Controls.Add(ComponentPackageLabel)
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
        Me.Panel1.Controls.Add(ComponentLocationLabel)
        Me.Panel1.Controls.Add(DebugDescriptionLabel)
        Me.Panel1.Controls.Add(Me.RepairDescriptionTextBox)
        Me.Panel1.Controls.Add(Me.DebugDescriptionTextBox)
        Me.Panel1.Controls.Add(RepairDescriptionLabel)
        Me.Panel1.Controls.Add(DebugByLabel)
        Me.Panel1.Controls.Add(Me.DebugByTextBox)
        Me.Panel1.Controls.Add(RepairActionLabel)
        Me.Panel1.Controls.Add(DebugDateLabel)
        Me.Panel1.Controls.Add(Me.DebugDateTextBox)
        Me.Panel1.Controls.Add(Me.WoOpSlNbRejectIDTextBox)
        Me.Panel1.Controls.Add(Me.WorkOrderOpSerialNbIDTextBox)
        Me.Panel1.Location = New System.Drawing.Point(529, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(651, 557)
        Me.Panel1.TabIndex = 53
        '
        'cmbDept
        '
        Me.cmbDept.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.ReworkBindingSource, "ResponsibleDept", True))
        Me.cmbDept.DataBindings.Add(New System.Windows.Forms.Binding("SelectedItem", Me.ReworkBindingSource, "ResponsibleDept", True))
        Me.cmbDept.FormattingEnabled = True
        Me.cmbDept.Items.AddRange(New Object() {"Testing", "Production", "Quality", "Process", "NPI", "Equipment"})
        Me.cmbDept.Location = New System.Drawing.Point(185, 234)
        Me.cmbDept.Name = "cmbDept"
        Me.cmbDept.Size = New System.Drawing.Size(121, 21)
        Me.cmbDept.TabIndex = 43
        '
        'Txtrejectid
        '
        Me.Txtrejectid.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ReworkBindingSource, "WoOpSlNbRejectID", True))
        Me.Txtrejectid.Location = New System.Drawing.Point(537, 500)
        Me.Txtrejectid.Name = "Txtrejectid"
        Me.Txtrejectid.Size = New System.Drawing.Size(100, 20)
        Me.Txtrejectid.TabIndex = 41
        Me.Txtrejectid.WordWrap = False
        '
        'lblrejectid
        '
        Me.lblrejectid.AutoSize = True
        Me.lblrejectid.Location = New System.Drawing.Point(503, 500)
        Me.lblrejectid.Name = "lblrejectid"
        Me.lblrejectid.Size = New System.Drawing.Size(15, 13)
        Me.lblrejectid.TabIndex = 40
        Me.lblrejectid.Text = "id"
        Me.lblrejectid.Visible = False
        '
        'ButtonAddLocation
        '
        Me.ButtonAddLocation.Location = New System.Drawing.Point(268, 3)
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
        'DebugActionComboBox
        '
        Me.DebugActionComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.ReworkBindingSource, "DebugAction", True))
        Me.DebugActionComboBox.DataSource = Me.DebugActionsListBindingSource
        Me.DebugActionComboBox.DisplayMember = "DebugAction"
        Me.DebugActionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.DebugActionComboBox.FormattingEnabled = True
        Me.DebugActionComboBox.Location = New System.Drawing.Point(184, 287)
        Me.DebugActionComboBox.Name = "DebugActionComboBox"
        Me.DebugActionComboBox.Size = New System.Drawing.Size(231, 21)
        Me.DebugActionComboBox.TabIndex = 20
        Me.DebugActionComboBox.ValueMember = "DebugAction"
        '
        'DebugActionsListBindingSource
        '
        Me.DebugActionsListBindingSource.DataMember = "DebugActionsList"
        Me.DebugActionsListBindingSource.DataSource = Me.DataSetPPC
        '
        'RepairActionComboBox
        '
        Me.RepairActionComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.ReworkBindingSource, "RepairAction", True))
        Me.RepairActionComboBox.DataSource = Me.RepairActionListBindingSource
        Me.RepairActionComboBox.DisplayMember = "RepairAction"
        Me.RepairActionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.RepairActionComboBox.FormattingEnabled = True
        Me.RepairActionComboBox.Location = New System.Drawing.Point(185, 314)
        Me.RepairActionComboBox.Name = "RepairActionComboBox"
        Me.RepairActionComboBox.Size = New System.Drawing.Size(208, 21)
        Me.RepairActionComboBox.TabIndex = 21
        Me.RepairActionComboBox.ValueMember = "RepairAction"
        '
        'RepairActionListBindingSource
        '
        Me.RepairActionListBindingSource.DataMember = "RepairActionList"
        Me.RepairActionListBindingSource.DataSource = Me.DataSetPPC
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
        Me.Panel2.Controls.Add(Me.ProductIDTextBox)
        Me.Panel2.Location = New System.Drawing.Point(12, 74)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(511, 306)
        Me.Panel2.TabIndex = 54
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(189, 11)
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
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(189, 37)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(158, 20)
        Me.WorkOrderDateTextBox.TabIndex = 3
        Me.WorkOrderDateTextBox.TabStop = False
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(189, 63)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(158, 20)
        Me.ProductCodeTextBox.TabIndex = 5
        Me.ProductCodeTextBox.TabStop = False
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(189, 89)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(196, 20)
        Me.ProductDescriptionTextBox.TabIndex = 7
        Me.ProductDescriptionTextBox.TabStop = False
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Project", True))
        Me.ProjectTextBox.Location = New System.Drawing.Point(189, 115)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(158, 20)
        Me.ProjectTextBox.TabIndex = 9
        Me.ProjectTextBox.TabStop = False
        '
        'OperationSequenceNumberTextBox
        '
        Me.OperationSequenceNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "OperationSequenceNumber", True))
        Me.OperationSequenceNumberTextBox.Location = New System.Drawing.Point(189, 141)
        Me.OperationSequenceNumberTextBox.Name = "OperationSequenceNumberTextBox"
        Me.OperationSequenceNumberTextBox.ReadOnly = True
        Me.OperationSequenceNumberTextBox.Size = New System.Drawing.Size(65, 20)
        Me.OperationSequenceNumberTextBox.TabIndex = 11
        Me.OperationSequenceNumberTextBox.TabStop = False
        '
        'OperationNameTextBox
        '
        Me.OperationNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "OperationName", True))
        Me.OperationNameTextBox.Location = New System.Drawing.Point(189, 167)
        Me.OperationNameTextBox.Name = "OperationNameTextBox"
        Me.OperationNameTextBox.ReadOnly = True
        Me.OperationNameTextBox.Size = New System.Drawing.Size(196, 20)
        Me.OperationNameTextBox.TabIndex = 13
        Me.OperationNameTextBox.TabStop = False
        '
        'StageTextBox
        '
        Me.StageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Stage", True))
        Me.StageTextBox.Location = New System.Drawing.Point(189, 193)
        Me.StageTextBox.Name = "StageTextBox"
        Me.StageTextBox.ReadOnly = True
        Me.StageTextBox.Size = New System.Drawing.Size(144, 20)
        Me.StageTextBox.TabIndex = 15
        Me.StageTextBox.TabStop = False
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(189, 219)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(196, 20)
        Me.SerialNumberTextBox.TabIndex = 17
        Me.SerialNumberTextBox.TabStop = False
        '
        'OperatorTextBox
        '
        Me.OperatorTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Operator", True))
        Me.OperatorTextBox.Location = New System.Drawing.Point(189, 245)
        Me.OperatorTextBox.Name = "OperatorTextBox"
        Me.OperatorTextBox.ReadOnly = True
        Me.OperatorTextBox.Size = New System.Drawing.Size(144, 20)
        Me.OperatorTextBox.TabIndex = 19
        Me.OperatorTextBox.TabStop = False
        '
        'OutDateTimeTextBox
        '
        Me.OutDateTimeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "OutDateTime", True))
        Me.OutDateTimeTextBox.Location = New System.Drawing.Point(189, 271)
        Me.OutDateTimeTextBox.Name = "OutDateTimeTextBox"
        Me.OutDateTimeTextBox.ReadOnly = True
        Me.OutDateTimeTextBox.Size = New System.Drawing.Size(144, 20)
        Me.OutDateTimeTextBox.TabIndex = 21
        Me.OutDateTimeTextBox.TabStop = False
        '
        'WorkOrderOpSerialNbIDTextBox1
        '
        Me.WorkOrderOpSerialNbIDTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "WorkOrderOpSerialNbID", True))
        Me.WorkOrderOpSerialNbIDTextBox1.Location = New System.Drawing.Point(300, 271)
        Me.WorkOrderOpSerialNbIDTextBox1.Name = "WorkOrderOpSerialNbIDTextBox1"
        Me.WorkOrderOpSerialNbIDTextBox1.Size = New System.Drawing.Size(33, 20)
        Me.WorkOrderOpSerialNbIDTextBox1.TabIndex = 23
        Me.WorkOrderOpSerialNbIDTextBox1.TabStop = False
        '
        'ProductIDTextBox
        '
        Me.ProductIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductID", True))
        Me.ProductIDTextBox.Location = New System.Drawing.Point(263, 271)
        Me.ProductIDTextBox.Name = "ProductIDTextBox"
        Me.ProductIDTextBox.Size = New System.Drawing.Size(31, 20)
        Me.ProductIDTextBox.TabIndex = 24
        Me.ProductIDTextBox.TabStop = False
        '
        'WorkOrderInfoForASerialNbTableAdapter
        '
        Me.WorkOrderInfoForASerialNbTableAdapter.ClearBeforeFill = True
        '
        'RepairActionListTableAdapter
        '
        Me.RepairActionListTableAdapter.ClearBeforeFill = True
        '
        'DebugActionsListTableAdapter
        '
        Me.DebugActionsListTableAdapter.ClearBeforeFill = True
        '
        'ViewUnitLocWoOperationsDataGridView
        '
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToAddRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToDeleteRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AutoGenerateColumns = False
        Me.ViewUnitLocWoOperationsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ViewUnitLocWoOperationsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderOpSerialNbID, Me.DataGridViewTextBoxColumn23, Me.MarkElephant, Me.Stage, Me.Emp, Me.OutDateTime, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn29})
        Me.ViewUnitLocWoOperationsDataGridView.DataSource = Me.ViewUnitLocWoOperationsBindingSource
        Me.ViewUnitLocWoOperationsDataGridView.Location = New System.Drawing.Point(12, 386)
        Me.ViewUnitLocWoOperationsDataGridView.Name = "ViewUnitLocWoOperationsDataGridView"
        Me.ViewUnitLocWoOperationsDataGridView.Size = New System.Drawing.Size(511, 183)
        Me.ViewUnitLocWoOperationsDataGridView.TabIndex = 55
        '
        'WorkOrderOpSerialNbID
        '
        Me.WorkOrderOpSerialNbID.DataPropertyName = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.HeaderText = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.Name = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.ReadOnly = True
        Me.WorkOrderOpSerialNbID.Visible = False
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "OperationSequenceNumber"
        Me.DataGridViewTextBoxColumn23.HeaderText = "Op. No."
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        Me.DataGridViewTextBoxColumn23.Width = 50
        '
        'MarkElephant
        '
        Me.MarkElephant.HeaderText = "Mark Elephant"
        Me.MarkElephant.Name = "MarkElephant"
        '
        'Stage
        '
        Me.Stage.DataPropertyName = "Stage"
        Me.Stage.HeaderText = "Stage"
        Me.Stage.Name = "Stage"
        Me.Stage.ReadOnly = True
        Me.Stage.Width = 150
        '
        'Emp
        '
        Me.Emp.DataPropertyName = "Operator"
        Me.Emp.HeaderText = "Operator"
        Me.Emp.Name = "Emp"
        Me.Emp.ReadOnly = True
        Me.Emp.Width = 70
        '
        'OutDateTime
        '
        Me.OutDateTime.DataPropertyName = "OutDateTime"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.OutDateTime.DefaultCellStyle = DataGridViewCellStyle1
        Me.OutDateTime.HeaderText = "OutDateTime"
        Me.OutDateTime.Name = "OutDateTime"
        Me.OutDateTime.ReadOnly = True
        Me.OutDateTime.Width = 130
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "PassFail"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn28.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn28.HeaderText = "Pass / Fail"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        Me.DataGridViewTextBoxColumn28.Width = 50
        '
        'DataGridViewTextBoxColumn29
        '
        Me.DataGridViewTextBoxColumn29.DataPropertyName = "RejectCount"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn29.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn29.HeaderText = "Reject Count"
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.ReadOnly = True
        Me.DataGridViewTextBoxColumn29.Width = 50
        '
        'ViewUnitLocWoOperationsBindingSource
        '
        Me.ViewUnitLocWoOperationsBindingSource.DataMember = "ViewUnitLocWoOperations"
        Me.ViewUnitLocWoOperationsBindingSource.DataSource = Me.DataSetReports
        '
        'DataSetReports
        '
        Me.DataSetReports.DataSetName = "DataSetReports"
        Me.DataSetReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ViewUnitLocWoOperationsTableAdapter
        '
        Me.ViewUnitLocWoOperationsTableAdapter.ClearBeforeFill = True
        '
        'FrmDebug
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1198, 586)
        Me.Controls.Add(Me.ViewUnitLocWoOperationsDataGridView)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmDebug"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Debug"
        CType(Me.ReworkBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ReworkBindingNavigator.ResumeLayout(False)
        Me.ReworkBindingNavigator.PerformLayout()
        CType(Me.ReworkBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DebugActionsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents DebugDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DebugByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DebugDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RepairDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentLocationTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentPartNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentPackageTextBox As System.Windows.Forms.TextBox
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
    Friend WithEvents RepairActionComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RepairActionListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RepairActionListTableAdapter As SigmaEms.DataSetPPCTableAdapters.RepairActionListTableAdapter
    Friend WithEvents ProductIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DebugActionComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DebugActionsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DebugActionsListTableAdapter As SigmaEms.DataSetPPCTableAdapters.DebugActionsListTableAdapter
    Friend WithEvents DefectDetailsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonAddLocation As Button
    Friend WithEvents Txtrejectid As TextBox
    Friend WithEvents lblrejectid As Label
    Friend WithEvents cmbDept As ComboBox
    Friend WithEvents ViewUnitLocWoOperationsDataGridView As DataGridView
    Friend WithEvents WorkOrderOpSerialNbID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents MarkElephant As DataGridViewCheckBoxColumn
    Friend WithEvents Stage As DataGridViewTextBoxColumn
    Friend WithEvents Emp As DataGridViewTextBoxColumn
    Friend WithEvents OutDateTime As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As DataGridViewTextBoxColumn
    Friend WithEvents ViewUnitLocWoOperationsBindingSource As BindingSource
    Friend WithEvents DataSetReports As DataSetReports
    Friend WithEvents ViewUnitLocWoOperationsTableAdapter As DataSetReportsTableAdapters.ViewUnitLocWoOperationsTableAdapter
End Class
