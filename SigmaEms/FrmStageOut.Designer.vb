<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmStageOut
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
        Dim DefectCodeLabel As System.Windows.Forms.Label
        Dim QuantityLabel As System.Windows.Forms.Label
        Dim RepairActionLabel As System.Windows.Forms.Label
        Dim RepairDescriptionLabel As System.Windows.Forms.Label
        Dim ComponentLocationLabel As System.Windows.Forms.Label
        Dim ComponentPartNumberLabel As System.Windows.Forms.Label
        Dim ComponentDescriptionLabel As System.Windows.Forms.Label
        Dim ComponentSerialNbLabel As System.Windows.Forms.Label
        Dim TechnologyLabel As System.Windows.Forms.Label
        Dim ComponentPackageLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStageOut))
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.ProductListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbWoNb = New System.Windows.Forms.ComboBox()
        Me.WoNumbersForPrdIDBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbStage = New System.Windows.Forms.ComboBox()
        Me.StagesForAWorkOrderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.ProductListTableAdapter()
        Me.WoNumbersForPrdIDTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WoNumbersForPrdIDTableAdapter()
        Me.StagesForAWorkOrderTableAdapter = New SigmaEms.DataSetPPCTableAdapters.StagesForAWorkOrderTableAdapter()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbPassFail = New System.Windows.Forms.ComboBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.statusListBox = New System.Windows.Forms.ListBox()
        Me.btnClearList = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.MarkElephantchartdgv = New System.Windows.Forms.DataGridView()
        Me.LblDFM = New System.Windows.Forms.Label()
        Me.CmbDFM = New System.Windows.Forms.ComboBox()
        Me.ButtonAddDefect = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtFilterDefects = New System.Windows.Forms.TextBox()
        Me.PanelRepairAction = New System.Windows.Forms.Panel()
        Me.RepairActionComboBox = New System.Windows.Forms.ComboBox()
        Me.WorkOrderOpSerialNbRejectionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RepairActionListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnViewPrdBom = New System.Windows.Forms.Button()
        Me.ComponentPackageTextBox = New System.Windows.Forms.TextBox()
        Me.RepairDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentLocationTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentSerialNbTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ComponentDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.DefectCodeComboBox = New System.Windows.Forms.ComboBox()
        Me.DefectCodesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TechnologyComboBox = New System.Windows.Forms.ComboBox()
        Me.TechnologyListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.defectsList = New System.Windows.Forms.ListBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cmbDefectType = New System.Windows.Forms.ComboBox()
        Me.DefectTypesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BindingNavigator1 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.WoOpSlNbRejectIDTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbIDTextBox = New System.Windows.Forms.TextBox()
        Me.RejectGroupNumberTextBox = New System.Windows.Forms.TextBox()
        Me.QuantityTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedDateTextBox = New System.Windows.Forms.TextBox()
        Me.RejectedByTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbRejectionsTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.DefectTypesListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.DefectTypesListTableAdapter()
        Me.TechnologyListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.TechnologyListTableAdapter()
        Me.RepairActionListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.RepairActionListTableAdapter()
        Me.OperationSubAssembliesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationSubAssembliesListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.OperationSubAssembliesListTableAdapter()
        Me.OperationSubAssembliesListDataGridView = New System.Windows.Forms.DataGridView()
        Me.SubAssemblyPattern = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SubAssemblyProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SubAssemblySlNb = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DefectCodesListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.DefectCodesListTableAdapter()
        Me.LabelWipQty = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.LabelPanelNb = New System.Windows.Forms.Label()
        Me.txtPanelNb = New System.Windows.Forms.TextBox()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.OperationParametersListDataGridView = New System.Windows.Forms.DataGridView()
        Me.OpParameterID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ParameterName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ParameterValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationParametersListBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnWoStageOut = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.LabelPrmOptions = New System.Windows.Forms.Label()
        Me.cmbPrmOptions = New System.Windows.Forms.ComboBox()
        Me.DataSetPlanning = New SigmaEms.DataSetPlanning()
        Me.ESig_TopPriorityWorkOrdersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ESig_TopPriorityWorkOrdersTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.eSig_TopPriorityWorkOrdersTableAdapter()
        Me.TableAdapterManager1 = New SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager()
        Me.ESig_TopPriorityWorkOrdersDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderPriority = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.OperationSIC_ListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationSIC_ListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.OperationSIC_ListTableAdapter()
        Me.OperationSIC_ListDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewLinkColumn()
        Me.SIC_Link = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TextBoxPartNumber = New System.Windows.Forms.TextBox()
        Me.LabelPartNumber = New System.Windows.Forms.Label()
        Me.TextBoxRevNo = New System.Windows.Forms.TextBox()
        Me.LabelRevNo = New System.Windows.Forms.Label()
        Me.PanelReworkHistory = New System.Windows.Forms.Panel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.DataGridViewReworkHistory = New System.Windows.Forms.DataGridView()
        Me.TextBoxSerialNumberDataMatrix = New System.Windows.Forms.TextBox()
        Me.LabelSerialNumberDataMatrix = New System.Windows.Forms.Label()
        Me.ButtonWorkOrderStageIn = New System.Windows.Forms.Button()
        Me.TextBoxBotSerialNumber = New System.Windows.Forms.TextBox()
        Me.LabelBotSerialNumber = New System.Windows.Forms.Label()
        Me.TextBoxTopSerialNumber = New System.Windows.Forms.TextBox()
        Me.LabelTopSerialNumber = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.TextBoxMacId = New System.Windows.Forms.TextBox()
        Me.LabelMacID = New System.Windows.Forms.Label()
        Me.PanelSICdocumentNo = New System.Windows.Forms.Panel()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lnkQualityAlert = New System.Windows.Forms.LinkLabel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.LabelBatchQty = New System.Windows.Forms.Label()
        Me.TxtPanelID = New System.Windows.Forms.TextBox()
        Me.lblGetWipQty = New System.Windows.Forms.LinkLabel()
        Me.CheckBoxFreze = New System.Windows.Forms.CheckBox()
        Me.LeadLeadFreeImg = New System.Windows.Forms.PictureBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.cleaningtext = New System.Windows.Forms.Label()
        Me.boarcount = New System.Windows.Forms.Label()
        Me.OperationParametersListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationParametersListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.OperationParametersListTableAdapter()
        Me.cmbNotSerialNumber = New System.Windows.Forms.ComboBox()
        Me.btnchooseFile = New System.Windows.Forms.Button()
        Me.txtfileupload = New System.Windows.Forms.TextBox()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.txtprintserialnumber = New System.Windows.Forms.TextBox()
        DefectCodeLabel = New System.Windows.Forms.Label()
        QuantityLabel = New System.Windows.Forms.Label()
        RepairActionLabel = New System.Windows.Forms.Label()
        RepairDescriptionLabel = New System.Windows.Forms.Label()
        ComponentLocationLabel = New System.Windows.Forms.Label()
        ComponentPartNumberLabel = New System.Windows.Forms.Label()
        ComponentDescriptionLabel = New System.Windows.Forms.Label()
        ComponentSerialNbLabel = New System.Windows.Forms.Label()
        TechnologyLabel = New System.Windows.Forms.Label()
        ComponentPackageLabel = New System.Windows.Forms.Label()
        CType(Me.ProductListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WoNumbersForPrdIDBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StagesForAWorkOrderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.MarkElephantchartdgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelRepairAction.SuspendLayout()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DefectCodesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TechnologyListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DefectTypesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.OperationSubAssembliesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationSubAssembliesListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.OperationParametersListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationParametersListBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_TopPriorityWorkOrdersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_TopPriorityWorkOrdersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationSIC_ListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationSIC_ListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelReworkHistory.SuspendLayout()
        CType(Me.DataGridViewReworkHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelSICdocumentNo.SuspendLayout()
        CType(Me.LeadLeadFreeImg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationParametersListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DefectCodeLabel
        '
        DefectCodeLabel.AutoSize = True
        DefectCodeLabel.Location = New System.Drawing.Point(13, 45)
        DefectCodeLabel.Name = "DefectCodeLabel"
        DefectCodeLabel.Size = New System.Drawing.Size(70, 13)
        DefectCodeLabel.TabIndex = 20
        DefectCodeLabel.Text = "Defect Code:"
        '
        'QuantityLabel
        '
        QuantityLabel.AutoSize = True
        QuantityLabel.Location = New System.Drawing.Point(13, 71)
        QuantityLabel.Name = "QuantityLabel"
        QuantityLabel.Size = New System.Drawing.Size(49, 13)
        QuantityLabel.TabIndex = 22
        QuantityLabel.Text = "Quantity:"
        '
        'RepairActionLabel
        '
        RepairActionLabel.AutoSize = True
        RepairActionLabel.Location = New System.Drawing.Point(10, 17)
        RepairActionLabel.Name = "RepairActionLabel"
        RepairActionLabel.Size = New System.Drawing.Size(74, 13)
        RepairActionLabel.TabIndex = 24
        RepairActionLabel.Text = "Repair Action:"
        '
        'RepairDescriptionLabel
        '
        RepairDescriptionLabel.AutoSize = True
        RepairDescriptionLabel.Location = New System.Drawing.Point(10, 43)
        RepairDescriptionLabel.Name = "RepairDescriptionLabel"
        RepairDescriptionLabel.Size = New System.Drawing.Size(97, 13)
        RepairDescriptionLabel.TabIndex = 26
        RepairDescriptionLabel.Text = "Repair Description:"
        '
        'ComponentLocationLabel
        '
        ComponentLocationLabel.AutoSize = True
        ComponentLocationLabel.Location = New System.Drawing.Point(10, 69)
        ComponentLocationLabel.Name = "ComponentLocationLabel"
        ComponentLocationLabel.Size = New System.Drawing.Size(108, 13)
        ComponentLocationLabel.TabIndex = 28
        ComponentLocationLabel.Text = "Component Location:"
        '
        'ComponentPartNumberLabel
        '
        ComponentPartNumberLabel.AutoSize = True
        ComponentPartNumberLabel.Location = New System.Drawing.Point(10, 95)
        ComponentPartNumberLabel.Name = "ComponentPartNumberLabel"
        ComponentPartNumberLabel.Size = New System.Drawing.Size(126, 13)
        ComponentPartNumberLabel.TabIndex = 30
        ComponentPartNumberLabel.Text = "Component Part Number:"
        '
        'ComponentDescriptionLabel
        '
        ComponentDescriptionLabel.AutoSize = True
        ComponentDescriptionLabel.Location = New System.Drawing.Point(10, 121)
        ComponentDescriptionLabel.Name = "ComponentDescriptionLabel"
        ComponentDescriptionLabel.Size = New System.Drawing.Size(120, 13)
        ComponentDescriptionLabel.TabIndex = 32
        ComponentDescriptionLabel.Text = "Component Description:"
        '
        'ComponentSerialNbLabel
        '
        ComponentSerialNbLabel.AutoSize = True
        ComponentSerialNbLabel.Location = New System.Drawing.Point(10, 173)
        ComponentSerialNbLabel.Name = "ComponentSerialNbLabel"
        ComponentSerialNbLabel.Size = New System.Drawing.Size(110, 13)
        ComponentSerialNbLabel.TabIndex = 34
        ComponentSerialNbLabel.Text = "Component Serial No."
        '
        'TechnologyLabel
        '
        TechnologyLabel.AutoSize = True
        TechnologyLabel.Location = New System.Drawing.Point(13, 97)
        TechnologyLabel.Name = "TechnologyLabel"
        TechnologyLabel.Size = New System.Drawing.Size(66, 13)
        TechnologyLabel.TabIndex = 36
        TechnologyLabel.Text = "Technology:"
        '
        'ComponentPackageLabel
        '
        ComponentPackageLabel.AutoSize = True
        ComponentPackageLabel.Location = New System.Drawing.Point(10, 147)
        ComponentPackageLabel.Name = "ComponentPackageLabel"
        ComponentPackageLabel.Size = New System.Drawing.Size(110, 13)
        ComponentPackageLabel.TabIndex = 41
        ComponentPackageLabel.Text = "Component Package:"
        '
        'cmbProducts
        '
        Me.cmbProducts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbProducts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbProducts.DataSource = Me.ProductListBindingSource
        Me.cmbProducts.DisplayMember = "Prd"
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(29, 34)
        Me.cmbProducts.Name = "cmbProducts"
        Me.cmbProducts.Size = New System.Drawing.Size(410, 21)
        Me.cmbProducts.TabIndex = 0
        Me.cmbProducts.ValueMember = "ProductID"
        '
        'ProductListBindingSource
        '
        Me.ProductListBindingSource.DataMember = "ProductList"
        Me.ProductListBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Product:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(462, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Work Order No."
        '
        'cmbWoNb
        '
        Me.cmbWoNb.DataSource = Me.WoNumbersForPrdIDBindingSource
        Me.cmbWoNb.DisplayMember = "WorkOrderNumber"
        Me.cmbWoNb.FormattingEnabled = True
        Me.cmbWoNb.Location = New System.Drawing.Point(465, 34)
        Me.cmbWoNb.Name = "cmbWoNb"
        Me.cmbWoNb.Size = New System.Drawing.Size(160, 21)
        Me.cmbWoNb.TabIndex = 2
        Me.cmbWoNb.ValueMember = "WorkOrderID"
        '
        'WoNumbersForPrdIDBindingSource
        '
        Me.WoNumbersForPrdIDBindingSource.DataMember = "WoNumbersForPrdID"
        Me.WoNumbersForPrdIDBindingSource.DataSource = Me.DataSetPPC
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(685, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(35, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Stage"
        '
        'cmbStage
        '
        Me.cmbStage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbStage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbStage.DataSource = Me.StagesForAWorkOrderBindingSource
        Me.cmbStage.DisplayMember = "OperationStages"
        Me.cmbStage.FormattingEnabled = True
        Me.cmbStage.Location = New System.Drawing.Point(688, 34)
        Me.cmbStage.Name = "cmbStage"
        Me.cmbStage.Size = New System.Drawing.Size(204, 21)
        Me.cmbStage.TabIndex = 4
        Me.cmbStage.ValueMember = "WorkOrderOperationID"
        '
        'StagesForAWorkOrderBindingSource
        '
        Me.StagesForAWorkOrderBindingSource.DataMember = "StagesForAWorkOrder"
        Me.StagesForAWorkOrderBindingSource.DataSource = Me.DataSetPPC
        '
        'ProductListTableAdapter
        '
        Me.ProductListTableAdapter.ClearBeforeFill = True
        '
        'WoNumbersForPrdIDTableAdapter
        '
        Me.WoNumbersForPrdIDTableAdapter.ClearBeforeFill = True
        '
        'StagesForAWorkOrderTableAdapter
        '
        Me.StagesForAWorkOrderTableAdapter.ClearBeforeFill = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(15, 139)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Serial Number:"
        '
        'txtSerialNb
        '
        Me.txtSerialNb.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSerialNb.Location = New System.Drawing.Point(97, 136)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.ShortcutsEnabled = False
        Me.txtSerialNb.Size = New System.Drawing.Size(173, 20)
        Me.txtSerialNb.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(22, 87)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Pass / Fail: "
        '
        'cmbPassFail
        '
        Me.cmbPassFail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPassFail.FormattingEnabled = True
        Me.cmbPassFail.Items.AddRange(New Object() {"Pass", "Fail"})
        Me.cmbPassFail.Location = New System.Drawing.Point(104, 84)
        Me.cmbPassFail.Name = "cmbPassFail"
        Me.cmbPassFail.Size = New System.Drawing.Size(83, 21)
        Me.cmbPassFail.TabIndex = 10
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(214, 82)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(63, 23)
        Me.btnSave.TabIndex = 11
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'statusListBox
        '
        Me.statusListBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.statusListBox.BackColor = System.Drawing.SystemColors.Window
        Me.statusListBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.statusListBox.FormattingEnabled = True
        Me.statusListBox.Location = New System.Drawing.Point(682, 80)
        Me.statusListBox.Name = "statusListBox"
        Me.statusListBox.Size = New System.Drawing.Size(593, 550)
        Me.statusListBox.TabIndex = 12
        Me.statusListBox.TabStop = False
        '
        'btnClearList
        '
        Me.btnClearList.Location = New System.Drawing.Point(971, 32)
        Me.btnClearList.Name = "btnClearList"
        Me.btnClearList.Size = New System.Drawing.Size(75, 23)
        Me.btnClearList.TabIndex = 13
        Me.btnClearList.TabStop = False
        Me.btnClearList.Text = "&Clear List"
        Me.btnClearList.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.MarkElephantchartdgv)
        Me.Panel1.Controls.Add(Me.LblDFM)
        Me.Panel1.Controls.Add(Me.CmbDFM)
        Me.Panel1.Controls.Add(Me.ButtonAddDefect)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.txtFilterDefects)
        Me.Panel1.Controls.Add(Me.PanelRepairAction)
        Me.Panel1.Controls.Add(Me.DefectCodeComboBox)
        Me.Panel1.Controls.Add(Me.TechnologyComboBox)
        Me.Panel1.Controls.Add(Me.defectsList)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.cmbDefectType)
        Me.Panel1.Controls.Add(TechnologyLabel)
        Me.Panel1.Controls.Add(Me.BindingNavigator1)
        Me.Panel1.Controls.Add(QuantityLabel)
        Me.Panel1.Controls.Add(Me.WoOpSlNbRejectIDTextBox)
        Me.Panel1.Controls.Add(Me.WorkOrderOpSerialNbIDTextBox)
        Me.Panel1.Controls.Add(Me.RejectGroupNumberTextBox)
        Me.Panel1.Controls.Add(DefectCodeLabel)
        Me.Panel1.Controls.Add(Me.QuantityTextBox)
        Me.Panel1.Controls.Add(Me.RejectedDateTextBox)
        Me.Panel1.Controls.Add(Me.RejectedByTextBox)
        Me.Panel1.Location = New System.Drawing.Point(18, 259)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(650, 459)
        Me.Panel1.TabIndex = 14
        Me.Panel1.Visible = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(10, 345)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(76, 13)
        Me.Label15.TabIndex = 52
        Me.Label15.Text = "Mark Elephant"
        '
        'MarkElephantchartdgv
        '
        Me.MarkElephantchartdgv.AllowUserToAddRows = False
        Me.MarkElephantchartdgv.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.MarkElephantchartdgv.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.MarkElephantchartdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.MarkElephantchartdgv.DefaultCellStyle = DataGridViewCellStyle2
        Me.MarkElephantchartdgv.Location = New System.Drawing.Point(8, 361)
        Me.MarkElephantchartdgv.Name = "MarkElephantchartdgv"
        Me.MarkElephantchartdgv.RowHeadersWidth = 62
        Me.MarkElephantchartdgv.Size = New System.Drawing.Size(618, 93)
        Me.MarkElephantchartdgv.TabIndex = 51
        '
        'LblDFM
        '
        Me.LblDFM.AutoSize = True
        Me.LblDFM.Location = New System.Drawing.Point(338, 12)
        Me.LblDFM.Name = "LblDFM"
        Me.LblDFM.Size = New System.Drawing.Size(123, 13)
        Me.LblDFM.TabIndex = 48
        Me.LblDFM.Text = "SELECT DFM Locations"
        '
        'CmbDFM
        '
        Me.CmbDFM.FormattingEnabled = True
        Me.CmbDFM.Items.AddRange(New Object() {"P1", "P2"})
        Me.CmbDFM.Location = New System.Drawing.Point(478, 10)
        Me.CmbDFM.Name = "CmbDFM"
        Me.CmbDFM.Size = New System.Drawing.Size(121, 21)
        Me.CmbDFM.TabIndex = 47
        '
        'ButtonAddDefect
        '
        Me.ButtonAddDefect.Location = New System.Drawing.Point(230, 3)
        Me.ButtonAddDefect.Name = "ButtonAddDefect"
        Me.ButtonAddDefect.Size = New System.Drawing.Size(80, 23)
        Me.ButtonAddDefect.TabIndex = 44
        Me.ButtonAddDefect.TabStop = False
        Me.ButtonAddDefect.Text = "Add Defect"
        Me.ButtonAddDefect.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(411, 58)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(90, 13)
        Me.Label8.TabIndex = 43
        Me.Label8.Text = "Filter defect types"
        '
        'txtFilterDefects
        '
        Me.txtFilterDefects.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.txtFilterDefects.Location = New System.Drawing.Point(414, 74)
        Me.txtFilterDefects.Name = "txtFilterDefects"
        Me.txtFilterDefects.Size = New System.Drawing.Size(212, 20)
        Me.txtFilterDefects.TabIndex = 42
        Me.txtFilterDefects.TabStop = False
        '
        'PanelRepairAction
        '
        Me.PanelRepairAction.Controls.Add(Me.RepairActionComboBox)
        Me.PanelRepairAction.Controls.Add(Me.btnViewPrdBom)
        Me.PanelRepairAction.Controls.Add(ComponentPackageLabel)
        Me.PanelRepairAction.Controls.Add(RepairActionLabel)
        Me.PanelRepairAction.Controls.Add(Me.ComponentPackageTextBox)
        Me.PanelRepairAction.Controls.Add(Me.RepairDescriptionTextBox)
        Me.PanelRepairAction.Controls.Add(RepairDescriptionLabel)
        Me.PanelRepairAction.Controls.Add(Me.ComponentLocationTextBox)
        Me.PanelRepairAction.Controls.Add(ComponentLocationLabel)
        Me.PanelRepairAction.Controls.Add(Me.ComponentSerialNbTextBox)
        Me.PanelRepairAction.Controls.Add(ComponentPartNumberLabel)
        Me.PanelRepairAction.Controls.Add(ComponentSerialNbLabel)
        Me.PanelRepairAction.Controls.Add(Me.ComponentPartNumberTextBox)
        Me.PanelRepairAction.Controls.Add(Me.ComponentDescriptionTextBox)
        Me.PanelRepairAction.Controls.Add(ComponentDescriptionLabel)
        Me.PanelRepairAction.Location = New System.Drawing.Point(7, 133)
        Me.PanelRepairAction.Name = "PanelRepairAction"
        Me.PanelRepairAction.Size = New System.Drawing.Size(383, 203)
        Me.PanelRepairAction.TabIndex = 24
        '
        'RepairActionComboBox
        '
        Me.RepairActionComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.WorkOrderOpSerialNbRejectionsBindingSource, "RepairAction", True))
        Me.RepairActionComboBox.DataSource = Me.RepairActionListBindingSource
        Me.RepairActionComboBox.DisplayMember = "RepairAction"
        Me.RepairActionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.RepairActionComboBox.FormattingEnabled = True
        Me.RepairActionComboBox.Location = New System.Drawing.Point(138, 13)
        Me.RepairActionComboBox.Name = "RepairActionComboBox"
        Me.RepairActionComboBox.Size = New System.Drawing.Size(231, 21)
        Me.RepairActionComboBox.TabIndex = 25
        Me.RepairActionComboBox.ValueMember = "RepairAction"
        '
        'WorkOrderOpSerialNbRejectionsBindingSource
        '
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataMember = "WorkOrderOpSerialNbRejections"
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataSource = Me.DataSetPPC
        '
        'RepairActionListBindingSource
        '
        Me.RepairActionListBindingSource.DataMember = "RepairActionList"
        Me.RepairActionListBindingSource.DataSource = Me.DataSetPPC
        '
        'btnViewPrdBom
        '
        Me.btnViewPrdBom.Location = New System.Drawing.Point(289, 64)
        Me.btnViewPrdBom.Name = "btnViewPrdBom"
        Me.btnViewPrdBom.Size = New System.Drawing.Size(80, 23)
        Me.btnViewPrdBom.TabIndex = 43
        Me.btnViewPrdBom.TabStop = False
        Me.btnViewPrdBom.Text = "&View BOM"
        Me.btnViewPrdBom.UseVisualStyleBackColor = True
        '
        'ComponentPackageTextBox
        '
        Me.ComponentPackageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "ComponentPackage", True))
        Me.ComponentPackageTextBox.Location = New System.Drawing.Point(138, 144)
        Me.ComponentPackageTextBox.Name = "ComponentPackageTextBox"
        Me.ComponentPackageTextBox.ReadOnly = True
        Me.ComponentPackageTextBox.Size = New System.Drawing.Size(121, 20)
        Me.ComponentPackageTextBox.TabIndex = 42
        Me.ComponentPackageTextBox.TabStop = False
        '
        'RepairDescriptionTextBox
        '
        Me.RepairDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "RepairDescription", True))
        Me.RepairDescriptionTextBox.Location = New System.Drawing.Point(138, 40)
        Me.RepairDescriptionTextBox.Name = "RepairDescriptionTextBox"
        Me.RepairDescriptionTextBox.Size = New System.Drawing.Size(231, 20)
        Me.RepairDescriptionTextBox.TabIndex = 27
        '
        'ComponentLocationTextBox
        '
        Me.ComponentLocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "ComponentLocation", True))
        Me.ComponentLocationTextBox.Location = New System.Drawing.Point(138, 66)
        Me.ComponentLocationTextBox.Name = "ComponentLocationTextBox"
        Me.ComponentLocationTextBox.Size = New System.Drawing.Size(136, 20)
        Me.ComponentLocationTextBox.TabIndex = 29
        '
        'ComponentSerialNbTextBox
        '
        Me.ComponentSerialNbTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "ComponentSerialNb", True))
        Me.ComponentSerialNbTextBox.Location = New System.Drawing.Point(138, 170)
        Me.ComponentSerialNbTextBox.Name = "ComponentSerialNbTextBox"
        Me.ComponentSerialNbTextBox.Size = New System.Drawing.Size(231, 20)
        Me.ComponentSerialNbTextBox.TabIndex = 35
        '
        'ComponentPartNumberTextBox
        '
        Me.ComponentPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "ComponentPartNumber", True))
        Me.ComponentPartNumberTextBox.Location = New System.Drawing.Point(138, 92)
        Me.ComponentPartNumberTextBox.Name = "ComponentPartNumberTextBox"
        Me.ComponentPartNumberTextBox.ReadOnly = True
        Me.ComponentPartNumberTextBox.Size = New System.Drawing.Size(188, 20)
        Me.ComponentPartNumberTextBox.TabIndex = 31
        Me.ComponentPartNumberTextBox.TabStop = False
        '
        'ComponentDescriptionTextBox
        '
        Me.ComponentDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "ComponentDescription", True))
        Me.ComponentDescriptionTextBox.Location = New System.Drawing.Point(138, 118)
        Me.ComponentDescriptionTextBox.Name = "ComponentDescriptionTextBox"
        Me.ComponentDescriptionTextBox.ReadOnly = True
        Me.ComponentDescriptionTextBox.Size = New System.Drawing.Size(231, 20)
        Me.ComponentDescriptionTextBox.TabIndex = 33
        Me.ComponentDescriptionTextBox.TabStop = False
        '
        'DefectCodeComboBox
        '
        Me.DefectCodeComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.DefectCodeComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.DefectCodeComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.WorkOrderOpSerialNbRejectionsBindingSource, "DefectCode", True))
        Me.DefectCodeComboBox.DataSource = Me.DefectCodesListBindingSource
        Me.DefectCodeComboBox.DisplayMember = "DefectCode"
        Me.DefectCodeComboBox.FormattingEnabled = True
        Me.DefectCodeComboBox.Location = New System.Drawing.Point(89, 42)
        Me.DefectCodeComboBox.Name = "DefectCodeComboBox"
        Me.DefectCodeComboBox.Size = New System.Drawing.Size(283, 21)
        Me.DefectCodeComboBox.TabIndex = 21
        Me.DefectCodeComboBox.ValueMember = "DefectCode"
        '
        'DefectCodesListBindingSource
        '
        Me.DefectCodesListBindingSource.DataMember = "DefectCodesList"
        Me.DefectCodesListBindingSource.DataSource = Me.DataSetPPC
        '
        'TechnologyComboBox
        '
        Me.TechnologyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.WorkOrderOpSerialNbRejectionsBindingSource, "Technology", True))
        Me.TechnologyComboBox.DataSource = Me.TechnologyListBindingSource
        Me.TechnologyComboBox.DisplayMember = "Technology"
        Me.TechnologyComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TechnologyComboBox.FormattingEnabled = True
        Me.TechnologyComboBox.Location = New System.Drawing.Point(89, 94)
        Me.TechnologyComboBox.Name = "TechnologyComboBox"
        Me.TechnologyComboBox.Size = New System.Drawing.Size(240, 21)
        Me.TechnologyComboBox.TabIndex = 23
        Me.TechnologyComboBox.ValueMember = "Technology"
        '
        'TechnologyListBindingSource
        '
        Me.TechnologyListBindingSource.DataMember = "TechnologyList"
        Me.TechnologyListBindingSource.DataSource = Me.DataSetPPC
        '
        'defectsList
        '
        Me.defectsList.FormattingEnabled = True
        Me.defectsList.Location = New System.Drawing.Point(414, 137)
        Me.defectsList.Name = "defectsList"
        Me.defectsList.Size = New System.Drawing.Size(212, 199)
        Me.defectsList.TabIndex = 39
        Me.defectsList.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(411, 94)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(160, 13)
        Me.Label6.TabIndex = 38
        Me.Label6.Text = "Search defect types by category"
        '
        'cmbDefectType
        '
        Me.cmbDefectType.DataSource = Me.DefectTypesListBindingSource
        Me.cmbDefectType.DisplayMember = "DefectType"
        Me.cmbDefectType.FormattingEnabled = True
        Me.cmbDefectType.Location = New System.Drawing.Point(414, 110)
        Me.cmbDefectType.Name = "cmbDefectType"
        Me.cmbDefectType.Size = New System.Drawing.Size(212, 21)
        Me.cmbDefectType.TabIndex = 37
        Me.cmbDefectType.TabStop = False
        Me.cmbDefectType.ValueMember = "DefectType"
        '
        'DefectTypesListBindingSource
        '
        Me.DefectTypesListBindingSource.DataMember = "DefectTypesList"
        Me.DefectTypesListBindingSource.DataSource = Me.DataSetPPC
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Nothing
        Me.BindingNavigator1.BindingSource = Me.WorkOrderOpSerialNbRejectionsBindingSource
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Dock = System.Windows.Forms.DockStyle.None
        Me.BindingNavigator1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorDeleteItem, Me.BindingNavigatorSeparator2})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 0)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(258, 31)
        Me.BindingNavigator1.TabIndex = 8
        Me.BindingNavigator1.Text = "BindingNavigator1"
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
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'WoOpSlNbRejectIDTextBox
        '
        Me.WoOpSlNbRejectIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "WoOpSlNbRejectID", True))
        Me.WoOpSlNbRejectIDTextBox.Location = New System.Drawing.Point(431, 140)
        Me.WoOpSlNbRejectIDTextBox.Name = "WoOpSlNbRejectIDTextBox"
        Me.WoOpSlNbRejectIDTextBox.Size = New System.Drawing.Size(56, 20)
        Me.WoOpSlNbRejectIDTextBox.TabIndex = 15
        Me.WoOpSlNbRejectIDTextBox.TabStop = False
        '
        'WorkOrderOpSerialNbIDTextBox
        '
        Me.WorkOrderOpSerialNbIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "WorkOrderOpSerialNbID", True))
        Me.WorkOrderOpSerialNbIDTextBox.Location = New System.Drawing.Point(431, 166)
        Me.WorkOrderOpSerialNbIDTextBox.Name = "WorkOrderOpSerialNbIDTextBox"
        Me.WorkOrderOpSerialNbIDTextBox.Size = New System.Drawing.Size(56, 20)
        Me.WorkOrderOpSerialNbIDTextBox.TabIndex = 17
        Me.WorkOrderOpSerialNbIDTextBox.TabStop = False
        '
        'RejectGroupNumberTextBox
        '
        Me.RejectGroupNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "RejectGroupNumber", True))
        Me.RejectGroupNumberTextBox.Location = New System.Drawing.Point(431, 192)
        Me.RejectGroupNumberTextBox.Name = "RejectGroupNumberTextBox"
        Me.RejectGroupNumberTextBox.Size = New System.Drawing.Size(56, 20)
        Me.RejectGroupNumberTextBox.TabIndex = 19
        Me.RejectGroupNumberTextBox.TabStop = False
        '
        'QuantityTextBox
        '
        Me.QuantityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "Quantity", True))
        Me.QuantityTextBox.Location = New System.Drawing.Point(89, 68)
        Me.QuantityTextBox.Name = "QuantityTextBox"
        Me.QuantityTextBox.Size = New System.Drawing.Size(56, 20)
        Me.QuantityTextBox.TabIndex = 22
        '
        'RejectedDateTextBox
        '
        Me.RejectedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "RejectedDate", True))
        Me.RejectedDateTextBox.Location = New System.Drawing.Point(431, 244)
        Me.RejectedDateTextBox.Name = "RejectedDateTextBox"
        Me.RejectedDateTextBox.Size = New System.Drawing.Size(56, 20)
        Me.RejectedDateTextBox.TabIndex = 41
        '
        'RejectedByTextBox
        '
        Me.RejectedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderOpSerialNbRejectionsBindingSource, "RejectedBy", True))
        Me.RejectedByTextBox.Location = New System.Drawing.Point(431, 218)
        Me.RejectedByTextBox.Name = "RejectedByTextBox"
        Me.RejectedByTextBox.Size = New System.Drawing.Size(56, 20)
        Me.RejectedByTextBox.TabIndex = 40
        '
        'WorkOrderOpSerialNbRejectionsTableAdapter
        '
        Me.WorkOrderOpSerialNbRejectionsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ApprovedProductsListTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentBakingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.InitostripdataTableAdapter = Nothing
        Me.TableAdapterManager.OperationParametersListTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
        Me.TableAdapterManager.PlanMasterTableAdapter = Nothing
        Me.TableAdapterManager.PlanProductQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductListTableAdapter = Me.ProductListTableAdapter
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
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Me.WorkOrderOpSerialNbRejectionsTableAdapter
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Nothing
        '
        'DefectTypesListTableAdapter
        '
        Me.DefectTypesListTableAdapter.ClearBeforeFill = True
        '
        'TechnologyListTableAdapter
        '
        Me.TechnologyListTableAdapter.ClearBeforeFill = True
        '
        'RepairActionListTableAdapter
        '
        Me.RepairActionListTableAdapter.ClearBeforeFill = True
        '
        'OperationSubAssembliesListBindingSource
        '
        Me.OperationSubAssembliesListBindingSource.DataMember = "OperationSubAssembliesList"
        Me.OperationSubAssembliesListBindingSource.DataSource = Me.DataSetPPC
        '
        'OperationSubAssembliesListTableAdapter
        '
        Me.OperationSubAssembliesListTableAdapter.ClearBeforeFill = True
        '
        'OperationSubAssembliesListDataGridView
        '
        Me.OperationSubAssembliesListDataGridView.AllowUserToAddRows = False
        Me.OperationSubAssembliesListDataGridView.AllowUserToDeleteRows = False
        Me.OperationSubAssembliesListDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationSubAssembliesListDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.OperationSubAssembliesListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationSubAssembliesListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SubAssemblyPattern, Me.SubAssemblyProductCode, Me.SubAssemblySlNb})
        Me.OperationSubAssembliesListDataGridView.DataSource = Me.OperationSubAssembliesListBindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.OperationSubAssembliesListDataGridView.DefaultCellStyle = DataGridViewCellStyle4
        Me.OperationSubAssembliesListDataGridView.Location = New System.Drawing.Point(298, 102)
        Me.OperationSubAssembliesListDataGridView.Name = "OperationSubAssembliesListDataGridView"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationSubAssembliesListDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.OperationSubAssembliesListDataGridView.RowHeadersWidth = 62
        Me.OperationSubAssembliesListDataGridView.Size = New System.Drawing.Size(377, 148)
        Me.OperationSubAssembliesListDataGridView.TabIndex = 15
        Me.OperationSubAssembliesListDataGridView.Visible = False
        '
        'SubAssemblyPattern
        '
        Me.SubAssemblyPattern.DataPropertyName = "SubAssemblyPattern"
        Me.SubAssemblyPattern.HeaderText = "SubAssemblyPattern"
        Me.SubAssemblyPattern.MinimumWidth = 8
        Me.SubAssemblyPattern.Name = "SubAssemblyPattern"
        Me.SubAssemblyPattern.ReadOnly = True
        Me.SubAssemblyPattern.Visible = False
        Me.SubAssemblyPattern.Width = 150
        '
        'SubAssemblyProductCode
        '
        Me.SubAssemblyProductCode.DataPropertyName = "SubAssemblyProductCode"
        Me.SubAssemblyProductCode.HeaderText = "Sub-assembly Product Code"
        Me.SubAssemblyProductCode.MinimumWidth = 8
        Me.SubAssemblyProductCode.Name = "SubAssemblyProductCode"
        Me.SubAssemblyProductCode.ReadOnly = True
        Me.SubAssemblyProductCode.Width = 150
        '
        'SubAssemblySlNb
        '
        Me.SubAssemblySlNb.HeaderText = "Sub-assembly Serial No."
        Me.SubAssemblySlNb.MinimumWidth = 8
        Me.SubAssemblySlNb.Name = "SubAssemblySlNb"
        Me.SubAssemblySlNb.Width = 160
        '
        'DefectCodesListTableAdapter
        '
        Me.DefectCodesListTableAdapter.ClearBeforeFill = True
        '
        'LabelWipQty
        '
        Me.LabelWipQty.AutoSize = True
        Me.LabelWipQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelWipQty.ForeColor = System.Drawing.Color.Red
        Me.LabelWipQty.Location = New System.Drawing.Point(937, 58)
        Me.LabelWipQty.Name = "LabelWipQty"
        Me.LabelWipQty.Size = New System.Drawing.Size(14, 13)
        Me.LabelWipQty.TabIndex = 16
        Me.LabelWipQty.Text = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Red
        Me.Label7.Location = New System.Drawing.Point(873, 58)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(58, 13)
        Me.Label7.TabIndex = 17
        Me.Label7.Text = "WIP Qty:"
        '
        'LabelPanelNb
        '
        Me.LabelPanelNb.AutoSize = True
        Me.LabelPanelNb.Location = New System.Drawing.Point(13, 248)
        Me.LabelPanelNb.Name = "LabelPanelNb"
        Me.LabelPanelNb.Size = New System.Drawing.Size(77, 13)
        Me.LabelPanelNb.TabIndex = 18
        Me.LabelPanelNb.Text = "Panel Number:"
        Me.LabelPanelNb.Visible = False
        '
        'txtPanelNb
        '
        Me.txtPanelNb.Location = New System.Drawing.Point(99, 243)
        Me.txtPanelNb.Name = "txtPanelNb"
        Me.txtPanelNb.Size = New System.Drawing.Size(103, 20)
        Me.txtPanelNb.TabIndex = 19
        Me.txtPanelNb.TabStop = False
        Me.txtPanelNb.Visible = False
        '
        'StatusStrip1
        '
        Me.StatusStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 707)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1052, 22)
        Me.StatusStrip1.TabIndex = 20
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(10, 17)
        Me.StatusLabel.Text = " "
        '
        'OperationParametersListDataGridView
        '
        Me.OperationParametersListDataGridView.AllowUserToAddRows = False
        Me.OperationParametersListDataGridView.AllowUserToDeleteRows = False
        Me.OperationParametersListDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationParametersListDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.OperationParametersListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationParametersListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.OpParameterID, Me.ParameterName, Me.ParameterValue})
        Me.OperationParametersListDataGridView.DataSource = Me.OperationParametersListBindingSource1
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.OperationParametersListDataGridView.DefaultCellStyle = DataGridViewCellStyle7
        Me.OperationParametersListDataGridView.Location = New System.Drawing.Point(688, 78)
        Me.OperationParametersListDataGridView.Name = "OperationParametersListDataGridView"
        Me.OperationParametersListDataGridView.RowHeadersWidth = 25
        Me.OperationParametersListDataGridView.Size = New System.Drawing.Size(350, 130)
        Me.OperationParametersListDataGridView.TabIndex = 21
        Me.OperationParametersListDataGridView.Visible = False
        '
        'OpParameterID
        '
        Me.OpParameterID.DataPropertyName = "OpParameterID"
        Me.OpParameterID.HeaderText = "OpParameterID"
        Me.OpParameterID.MinimumWidth = 8
        Me.OpParameterID.Name = "OpParameterID"
        Me.OpParameterID.ReadOnly = True
        Me.OpParameterID.Visible = False
        Me.OpParameterID.Width = 150
        '
        'ParameterName
        '
        Me.ParameterName.DataPropertyName = "ParameterName"
        Me.ParameterName.HeaderText = "Parameter Name"
        Me.ParameterName.MinimumWidth = 8
        Me.ParameterName.Name = "ParameterName"
        Me.ParameterName.ReadOnly = True
        Me.ParameterName.Width = 150
        '
        'ParameterValue
        '
        Me.ParameterValue.HeaderText = "Parameter Value"
        Me.ParameterValue.MinimumWidth = 8
        Me.ParameterValue.Name = "ParameterValue"
        Me.ParameterValue.Width = 150
        '
        'OperationParametersListBindingSource1
        '
        Me.OperationParametersListBindingSource1.DataMember = "OperationParametersList"
        Me.OperationParametersListBindingSource1.DataSource = Me.DataSetPPC
        '
        'btnWoStageOut
        '
        Me.btnWoStageOut.Location = New System.Drawing.Point(899, 5)
        Me.btnWoStageOut.Name = "btnWoStageOut"
        Me.btnWoStageOut.Size = New System.Drawing.Size(147, 23)
        Me.btnWoStageOut.TabIndex = 22
        Me.btnWoStageOut.Text = "Work Order Stage-Out"
        Me.btnWoStageOut.UseVisualStyleBackColor = True
        Me.btnWoStageOut.Visible = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(25, 688)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(52, 13)
        Me.Label9.TabIndex = 23
        Me.Label9.Text = "Remarks:"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(83, 685)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(592, 20)
        Me.txtRemarks.TabIndex = 24
        '
        'LabelPrmOptions
        '
        Me.LabelPrmOptions.AutoSize = True
        Me.LabelPrmOptions.Location = New System.Drawing.Point(685, 219)
        Me.LabelPrmOptions.Name = "LabelPrmOptions"
        Me.LabelPrmOptions.Size = New System.Drawing.Size(127, 13)
        Me.LabelPrmOptions.TabIndex = 25
        Me.LabelPrmOptions.Text = "Parameter Value Options:"
        Me.LabelPrmOptions.Visible = False
        '
        'cmbPrmOptions
        '
        Me.cmbPrmOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPrmOptions.FormattingEnabled = True
        Me.cmbPrmOptions.Location = New System.Drawing.Point(818, 216)
        Me.cmbPrmOptions.Name = "cmbPrmOptions"
        Me.cmbPrmOptions.Size = New System.Drawing.Size(220, 21)
        Me.cmbPrmOptions.TabIndex = 26
        Me.cmbPrmOptions.Visible = False
        '
        'DataSetPlanning
        '
        Me.DataSetPlanning.DataSetName = "DataSetPlanning"
        Me.DataSetPlanning.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ESig_TopPriorityWorkOrdersBindingSource
        '
        Me.ESig_TopPriorityWorkOrdersBindingSource.DataMember = "eSig_TopPriorityWorkOrders"
        Me.ESig_TopPriorityWorkOrdersBindingSource.DataSource = Me.DataSetPlanning
        '
        'ESig_TopPriorityWorkOrdersTableAdapter
        '
        Me.ESig_TopPriorityWorkOrdersTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.Connection = Nothing
        Me.TableAdapterManager1.KittingTableAdapter = Nothing
        Me.TableAdapterManager1.PackPlanTableAdapter = Nothing
        Me.TableAdapterManager1.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductsForPlanningTableAdapter = Nothing
        Me.TableAdapterManager1.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager1.PurchaseKPITableAdapter = Nothing
        Me.TableAdapterManager1.ThalesSerialNumberMaster1TableAdapter = Nothing
        Me.TableAdapterManager1.ThalesSerialNumbersMainTableAdapter = Nothing
        Me.TableAdapterManager1.ThalesSerialNumbersTableAdapter = Nothing
        Me.TableAdapterManager1.TOFTrackerTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager1.WorkOrderKittingStatusTableAdapter = Nothing
        '
        'ESig_TopPriorityWorkOrdersDataGridView
        '
        Me.ESig_TopPriorityWorkOrdersDataGridView.AllowUserToAddRows = False
        Me.ESig_TopPriorityWorkOrdersDataGridView.AllowUserToDeleteRows = False
        Me.ESig_TopPriorityWorkOrdersDataGridView.AutoGenerateColumns = False
        Me.ESig_TopPriorityWorkOrdersDataGridView.BackgroundColor = System.Drawing.SystemColors.ActiveCaption
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ESig_TopPriorityWorkOrdersDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.ESig_TopPriorityWorkOrdersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ESig_TopPriorityWorkOrdersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderPriority, Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5})
        Me.ESig_TopPriorityWorkOrdersDataGridView.DataSource = Me.ESig_TopPriorityWorkOrdersBindingSource
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ESig_TopPriorityWorkOrdersDataGridView.DefaultCellStyle = DataGridViewCellStyle9
        Me.ESig_TopPriorityWorkOrdersDataGridView.Location = New System.Drawing.Point(27, 560)
        Me.ESig_TopPriorityWorkOrdersDataGridView.Name = "ESig_TopPriorityWorkOrdersDataGridView"
        Me.ESig_TopPriorityWorkOrdersDataGridView.ReadOnly = True
        Me.ESig_TopPriorityWorkOrdersDataGridView.RowHeadersVisible = False
        Me.ESig_TopPriorityWorkOrdersDataGridView.RowHeadersWidth = 62
        Me.ESig_TopPriorityWorkOrdersDataGridView.Size = New System.Drawing.Size(648, 109)
        Me.ESig_TopPriorityWorkOrdersDataGridView.TabIndex = 26
        '
        'WorkOrderPriority
        '
        Me.WorkOrderPriority.DataPropertyName = "WorkOrderPriority"
        Me.WorkOrderPriority.HeaderText = "Priority"
        Me.WorkOrderPriority.MinimumWidth = 8
        Me.WorkOrderPriority.Name = "WorkOrderPriority"
        Me.WorkOrderPriority.ReadOnly = True
        Me.WorkOrderPriority.Width = 50
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "WorkOrderNumber"
        Me.DataGridViewTextBoxColumn1.HeaderText = "Work Order Number"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 150
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "WorkOrderDate"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Work Order Date"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 90
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ProductCode"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Product Code"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Width = 170
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 160
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "WIPQty"
        Me.DataGridViewTextBoxColumn5.HeaderText = "WIP Qty"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 50
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Red
        Me.Label10.Location = New System.Drawing.Point(24, 518)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(121, 13)
        Me.Label10.TabIndex = 27
        Me.Label10.Text = "Priority Work Orders"
        '
        'OperationSIC_ListBindingSource
        '
        Me.OperationSIC_ListBindingSource.DataMember = "OperationSIC_List"
        Me.OperationSIC_ListBindingSource.DataSource = Me.DataSetPPC
        '
        'OperationSIC_ListTableAdapter
        '
        Me.OperationSIC_ListTableAdapter.ClearBeforeFill = True
        '
        'OperationSIC_ListDataGridView
        '
        Me.OperationSIC_ListDataGridView.AllowUserToAddRows = False
        Me.OperationSIC_ListDataGridView.AllowUserToDeleteRows = False
        Me.OperationSIC_ListDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationSIC_ListDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.OperationSIC_ListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationSIC_ListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn6, Me.SIC_Link})
        Me.OperationSIC_ListDataGridView.DataSource = Me.OperationSIC_ListBindingSource
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.OperationSIC_ListDataGridView.DefaultCellStyle = DataGridViewCellStyle11
        Me.OperationSIC_ListDataGridView.Location = New System.Drawing.Point(404, 323)
        Me.OperationSIC_ListDataGridView.Name = "OperationSIC_ListDataGridView"
        Me.OperationSIC_ListDataGridView.ReadOnly = True
        Me.OperationSIC_ListDataGridView.RowHeadersVisible = False
        Me.OperationSIC_ListDataGridView.RowHeadersWidth = 62
        Me.OperationSIC_ListDataGridView.Size = New System.Drawing.Size(272, 64)
        Me.OperationSIC_ListDataGridView.TabIndex = 29
        Me.OperationSIC_ListDataGridView.Visible = False
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "SIC_Name"
        Me.DataGridViewTextBoxColumn6.HeaderText = "SICs for this stage"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn6.Width = 265
        '
        'SIC_Link
        '
        Me.SIC_Link.DataPropertyName = "SIC_Link"
        Me.SIC_Link.HeaderText = "SIC_Link"
        Me.SIC_Link.MinimumWidth = 8
        Me.SIC_Link.Name = "SIC_Link"
        Me.SIC_Link.ReadOnly = True
        Me.SIC_Link.Visible = False
        Me.SIC_Link.Width = 150
        '
        'TextBoxPartNumber
        '
        Me.TextBoxPartNumber.Location = New System.Drawing.Point(96, 194)
        Me.TextBoxPartNumber.Name = "TextBoxPartNumber"
        Me.TextBoxPartNumber.Size = New System.Drawing.Size(173, 20)
        Me.TextBoxPartNumber.TabIndex = 30
        Me.TextBoxPartNumber.Visible = False
        '
        'LabelPartNumber
        '
        Me.LabelPartNumber.AutoSize = True
        Me.LabelPartNumber.Location = New System.Drawing.Point(22, 194)
        Me.LabelPartNumber.Name = "LabelPartNumber"
        Me.LabelPartNumber.Size = New System.Drawing.Size(69, 13)
        Me.LabelPartNumber.TabIndex = 31
        Me.LabelPartNumber.Text = "Part Number:"
        Me.LabelPartNumber.Visible = False
        '
        'TextBoxRevNo
        '
        Me.TextBoxRevNo.Location = New System.Drawing.Point(99, 217)
        Me.TextBoxRevNo.Name = "TextBoxRevNo"
        Me.TextBoxRevNo.Size = New System.Drawing.Size(104, 20)
        Me.TextBoxRevNo.TabIndex = 33
        Me.TextBoxRevNo.TabStop = False
        Me.TextBoxRevNo.Visible = False
        '
        'LabelRevNo
        '
        Me.LabelRevNo.AutoSize = True
        Me.LabelRevNo.Location = New System.Drawing.Point(43, 221)
        Me.LabelRevNo.Name = "LabelRevNo"
        Me.LabelRevNo.Size = New System.Drawing.Size(47, 13)
        Me.LabelRevNo.TabIndex = 32
        Me.LabelRevNo.Text = "Rev No:"
        Me.LabelRevNo.Visible = False
        '
        'PanelReworkHistory
        '
        Me.PanelReworkHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelReworkHistory.Controls.Add(Me.Label11)
        Me.PanelReworkHistory.Controls.Add(Me.DataGridViewReworkHistory)
        Me.PanelReworkHistory.Location = New System.Drawing.Point(25, 328)
        Me.PanelReworkHistory.Name = "PanelReworkHistory"
        Me.PanelReworkHistory.Size = New System.Drawing.Size(650, 171)
        Me.PanelReworkHistory.TabIndex = 34
        Me.PanelReworkHistory.Visible = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(4, 5)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(79, 13)
        Me.Label11.TabIndex = 36
        Me.Label11.Text = "Rework History"
        '
        'DataGridViewReworkHistory
        '
        Me.DataGridViewReworkHistory.AllowUserToAddRows = False
        Me.DataGridViewReworkHistory.AllowUserToDeleteRows = False
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewReworkHistory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.DataGridViewReworkHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewReworkHistory.DefaultCellStyle = DataGridViewCellStyle13
        Me.DataGridViewReworkHistory.Location = New System.Drawing.Point(1, 21)
        Me.DataGridViewReworkHistory.Name = "DataGridViewReworkHistory"
        Me.DataGridViewReworkHistory.ReadOnly = True
        Me.DataGridViewReworkHistory.RowHeadersWidth = 62
        Me.DataGridViewReworkHistory.Size = New System.Drawing.Size(649, 172)
        Me.DataGridViewReworkHistory.TabIndex = 35
        '
        'TextBoxSerialNumberDataMatrix
        '
        Me.TextBoxSerialNumberDataMatrix.Location = New System.Drawing.Point(493, 256)
        Me.TextBoxSerialNumberDataMatrix.Name = "TextBoxSerialNumberDataMatrix"
        Me.TextBoxSerialNumberDataMatrix.Size = New System.Drawing.Size(142, 20)
        Me.TextBoxSerialNumberDataMatrix.TabIndex = 36
        Me.TextBoxSerialNumberDataMatrix.TabStop = False
        Me.TextBoxSerialNumberDataMatrix.Visible = False
        '
        'LabelSerialNumberDataMatrix
        '
        Me.LabelSerialNumberDataMatrix.AutoSize = True
        Me.LabelSerialNumberDataMatrix.Location = New System.Drawing.Point(367, 259)
        Me.LabelSerialNumberDataMatrix.Name = "LabelSerialNumberDataMatrix"
        Me.LabelSerialNumberDataMatrix.Size = New System.Drawing.Size(120, 13)
        Me.LabelSerialNumberDataMatrix.TabIndex = 35
        Me.LabelSerialNumberDataMatrix.Text = "Customer Serial Number"
        Me.LabelSerialNumberDataMatrix.Visible = False
        '
        'ButtonWorkOrderStageIn
        '
        Me.ButtonWorkOrderStageIn.Location = New System.Drawing.Point(740, 5)
        Me.ButtonWorkOrderStageIn.Name = "ButtonWorkOrderStageIn"
        Me.ButtonWorkOrderStageIn.Size = New System.Drawing.Size(152, 23)
        Me.ButtonWorkOrderStageIn.TabIndex = 37
        Me.ButtonWorkOrderStageIn.Text = "Work Order Stage-In"
        Me.ButtonWorkOrderStageIn.UseVisualStyleBackColor = True
        Me.ButtonWorkOrderStageIn.Visible = False
        '
        'TextBoxBotSerialNumber
        '
        Me.TextBoxBotSerialNumber.Location = New System.Drawing.Point(493, 282)
        Me.TextBoxBotSerialNumber.Name = "TextBoxBotSerialNumber"
        Me.TextBoxBotSerialNumber.Size = New System.Drawing.Size(142, 20)
        Me.TextBoxBotSerialNumber.TabIndex = 39
        Me.TextBoxBotSerialNumber.TabStop = False
        Me.TextBoxBotSerialNumber.Visible = False
        '
        'LabelBotSerialNumber
        '
        Me.LabelBotSerialNumber.AutoSize = True
        Me.LabelBotSerialNumber.Location = New System.Drawing.Point(333, 285)
        Me.LabelBotSerialNumber.Name = "LabelBotSerialNumber"
        Me.LabelBotSerialNumber.Size = New System.Drawing.Size(156, 13)
        Me.LabelBotSerialNumber.TabIndex = 38
        Me.LabelBotSerialNumber.Text = "Bottom Customer Serial Number"
        Me.LabelBotSerialNumber.Visible = False
        '
        'TextBoxTopSerialNumber
        '
        Me.TextBoxTopSerialNumber.Location = New System.Drawing.Point(159, 301)
        Me.TextBoxTopSerialNumber.Name = "TextBoxTopSerialNumber"
        Me.TextBoxTopSerialNumber.Size = New System.Drawing.Size(142, 20)
        Me.TextBoxTopSerialNumber.TabIndex = 41
        Me.TextBoxTopSerialNumber.TabStop = False
        Me.TextBoxTopSerialNumber.Visible = False
        '
        'LabelTopSerialNumber
        '
        Me.LabelTopSerialNumber.AutoSize = True
        Me.LabelTopSerialNumber.Location = New System.Drawing.Point(11, 305)
        Me.LabelTopSerialNumber.Name = "LabelTopSerialNumber"
        Me.LabelTopSerialNumber.Size = New System.Drawing.Size(142, 13)
        Me.LabelTopSerialNumber.TabIndex = 40
        Me.LabelTopSerialNumber.Text = "Top Customer Serial Number"
        Me.LabelTopSerialNumber.Visible = False
        '
        'Timer1
        '
        '
        'TextBoxMacId
        '
        Me.TextBoxMacId.Location = New System.Drawing.Point(96, 275)
        Me.TextBoxMacId.Name = "TextBoxMacId"
        Me.TextBoxMacId.Size = New System.Drawing.Size(140, 20)
        Me.TextBoxMacId.TabIndex = 43
        '
        'LabelMacID
        '
        Me.LabelMacID.AutoSize = True
        Me.LabelMacID.Location = New System.Drawing.Point(39, 281)
        Me.LabelMacID.Name = "LabelMacID"
        Me.LabelMacID.Size = New System.Drawing.Size(48, 13)
        Me.LabelMacID.TabIndex = 44
        Me.LabelMacID.Text = "MAC Id :"
        '
        'PanelSICdocumentNo
        '
        Me.PanelSICdocumentNo.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PanelSICdocumentNo.Controls.Add(Me.TextBox1)
        Me.PanelSICdocumentNo.Controls.Add(Me.Label12)
        Me.PanelSICdocumentNo.Location = New System.Drawing.Point(18, 162)
        Me.PanelSICdocumentNo.Name = "PanelSICdocumentNo"
        Me.PanelSICdocumentNo.Size = New System.Drawing.Size(267, 26)
        Me.PanelSICdocumentNo.TabIndex = 45
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(79, 3)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(185, 20)
        Me.TextBox1.TabIndex = 1
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(7, 7)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(70, 13)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "SIC Doc.No :"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(22, 59)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(66, 13)
        Me.Label13.TabIndex = 49
        Me.Label13.Text = "Quality Alert:"
        '
        'lnkQualityAlert
        '
        Me.lnkQualityAlert.AutoSize = True
        Me.lnkQualityAlert.Location = New System.Drawing.Point(94, 59)
        Me.lnkQualityAlert.Name = "lnkQualityAlert"
        Me.lnkQualityAlert.Size = New System.Drawing.Size(0, 13)
        Me.lnkQualityAlert.TabIndex = 48
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Red
        Me.Label14.Location = New System.Drawing.Point(719, 60)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(67, 13)
        Me.Label14.TabIndex = 50
        Me.Label14.Text = "Batch Qty:"
        '
        'LabelBatchQty
        '
        Me.LabelBatchQty.AutoSize = True
        Me.LabelBatchQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelBatchQty.ForeColor = System.Drawing.Color.Red
        Me.LabelBatchQty.Location = New System.Drawing.Point(792, 61)
        Me.LabelBatchQty.Name = "LabelBatchQty"
        Me.LabelBatchQty.Size = New System.Drawing.Size(14, 13)
        Me.LabelBatchQty.TabIndex = 51
        Me.LabelBatchQty.Text = "0"
        '
        'TxtPanelID
        '
        Me.TxtPanelID.Location = New System.Drawing.Point(118, 111)
        Me.TxtPanelID.Name = "TxtPanelID"
        Me.TxtPanelID.Size = New System.Drawing.Size(152, 20)
        Me.TxtPanelID.TabIndex = 54
        '
        'lblGetWipQty
        '
        Me.lblGetWipQty.AutoSize = True
        Me.lblGetWipQty.Location = New System.Drawing.Point(975, 59)
        Me.lblGetWipQty.Name = "lblGetWipQty"
        Me.lblGetWipQty.Size = New System.Drawing.Size(68, 13)
        Me.lblGetWipQty.TabIndex = 56
        Me.lblGetWipQty.TabStop = True
        Me.lblGetWipQty.Text = "Get Wip Qty."
        '
        'CheckBoxFreze
        '
        Me.CheckBoxFreze.AutoSize = True
        Me.CheckBoxFreze.Enabled = False
        Me.CheckBoxFreze.Location = New System.Drawing.Point(298, 78)
        Me.CheckBoxFreze.Name = "CheckBoxFreze"
        Me.CheckBoxFreze.Size = New System.Drawing.Size(87, 17)
        Me.CheckBoxFreze.TabIndex = 57
        Me.CheckBoxFreze.Text = "Freze Values"
        Me.CheckBoxFreze.UseVisualStyleBackColor = True
        '
        'LeadLeadFreeImg
        '
        Me.LeadLeadFreeImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.LeadLeadFreeImg.Location = New System.Drawing.Point(391, 58)
        Me.LeadLeadFreeImg.Name = "LeadLeadFreeImg"
        Me.LeadLeadFreeImg.Size = New System.Drawing.Size(48, 42)
        Me.LeadLeadFreeImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.LeadLeadFreeImg.TabIndex = 58
        Me.LeadLeadFreeImg.TabStop = False
        '
        'cleaningtext
        '
        Me.cleaningtext.AutoSize = True
        Me.cleaningtext.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cleaningtext.ForeColor = System.Drawing.Color.Brown
        Me.cleaningtext.Location = New System.Drawing.Point(460, 61)
        Me.cleaningtext.Name = "cleaningtext"
        Me.cleaningtext.Size = New System.Drawing.Size(194, 13)
        Me.cleaningtext.TabIndex = 59
        Me.cleaningtext.Text = "Total Grouped Vs Total Log Files"
        '
        'boarcount
        '
        Me.boarcount.AutoSize = True
        Me.boarcount.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.boarcount.Location = New System.Drawing.Point(540, 78)
        Me.boarcount.Name = "boarcount"
        Me.boarcount.Size = New System.Drawing.Size(35, 20)
        Me.boarcount.TabIndex = 60
        Me.boarcount.Text = "0-0"
        '
        'OperationParametersListBindingSource
        '
        Me.OperationParametersListBindingSource.DataMember = "OperationParametersList"
        Me.OperationParametersListBindingSource.DataSource = Me.DataSetPPC
        '
        'OperationParametersListTableAdapter
        '
        Me.OperationParametersListTableAdapter.ClearBeforeFill = True
        '
        'cmbNotSerialNumber
        '
        Me.cmbNotSerialNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbNotSerialNumber.FormattingEnabled = True
        Me.cmbNotSerialNumber.Items.AddRange(New Object() {"Panel ID", "BOX ID", "NG Base Code", "IWR Number", "IWR QR"})
        Me.cmbNotSerialNumber.Location = New System.Drawing.Point(18, 111)
        Me.cmbNotSerialNumber.Name = "cmbNotSerialNumber"
        Me.cmbNotSerialNumber.Size = New System.Drawing.Size(90, 21)
        Me.cmbNotSerialNumber.TabIndex = 61
        '
        'btnchooseFile
        '
        Me.btnchooseFile.Location = New System.Drawing.Point(15, 227)
        Me.btnchooseFile.Name = "btnchooseFile"
        Me.btnchooseFile.Size = New System.Drawing.Size(75, 23)
        Me.btnchooseFile.TabIndex = 63
        Me.btnchooseFile.Text = "Choose File"
        Me.btnchooseFile.UseVisualStyleBackColor = True
        '
        'txtfileupload
        '
        Me.txtfileupload.Location = New System.Drawing.Point(97, 229)
        Me.txtfileupload.Name = "txtfileupload"
        Me.txtfileupload.Size = New System.Drawing.Size(153, 20)
        Me.txtfileupload.TabIndex = 64
        '
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Location = New System.Drawing.Point(277, 133)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(75, 23)
        Me.btnPrint.TabIndex = 65
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'txtprintserialnumber
        '
        Me.txtprintserialnumber.Location = New System.Drawing.Point(96, 203)
        Me.txtprintserialnumber.Name = "txtprintserialnumber"
        Me.txtprintserialnumber.ReadOnly = True
        Me.txtprintserialnumber.Size = New System.Drawing.Size(174, 20)
        Me.txtprintserialnumber.TabIndex = 66
        '
        'FrmStageOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1052, 729)
        Me.Controls.Add(Me.txtprintserialnumber)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.txtfileupload)
        Me.Controls.Add(Me.btnchooseFile)
        Me.Controls.Add(Me.cmbNotSerialNumber)
        Me.Controls.Add(Me.boarcount)
        Me.Controls.Add(Me.cleaningtext)
        Me.Controls.Add(Me.LeadLeadFreeImg)
        Me.Controls.Add(Me.CheckBoxFreze)
        Me.Controls.Add(Me.lblGetWipQty)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.TxtPanelID)
        Me.Controls.Add(Me.LabelBatchQty)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.lnkQualityAlert)
        Me.Controls.Add(Me.PanelSICdocumentNo)
        Me.Controls.Add(Me.LabelMacID)
        Me.Controls.Add(Me.TextBoxMacId)
        Me.Controls.Add(Me.ButtonWorkOrderStageIn)
        Me.Controls.Add(Me.LabelSerialNumberDataMatrix)
        Me.Controls.Add(Me.TextBoxTopSerialNumber)
        Me.Controls.Add(Me.LabelTopSerialNumber)
        Me.Controls.Add(Me.TextBoxBotSerialNumber)
        Me.Controls.Add(Me.LabelBotSerialNumber)
        Me.Controls.Add(Me.TextBoxSerialNumberDataMatrix)
        Me.Controls.Add(Me.TextBoxRevNo)
        Me.Controls.Add(Me.LabelRevNo)
        Me.Controls.Add(Me.txtRemarks)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.btnWoStageOut)
        Me.Controls.Add(Me.OperationParametersListDataGridView)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.txtPanelNb)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.LabelWipQty)
        Me.Controls.Add(Me.OperationSubAssembliesListDataGridView)
        Me.Controls.Add(Me.btnClearList)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.cmbPassFail)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cmbStage)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cmbWoNb)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbProducts)
        Me.Controls.Add(Me.cmbPrmOptions)
        Me.Controls.Add(Me.LabelPrmOptions)
        Me.Controls.Add(Me.LabelPartNumber)
        Me.Controls.Add(Me.TextBoxPartNumber)
        Me.Controls.Add(Me.LabelPanelNb)
        Me.Controls.Add(Me.statusListBox)
        Me.Controls.Add(Me.PanelReworkHistory)
        Me.Controls.Add(Me.OperationSIC_ListDataGridView)
        Me.Controls.Add(Me.ESig_TopPriorityWorkOrdersDataGridView)
        Me.Controls.Add(Me.Label10)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmStageOut"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stage Out"
        CType(Me.ProductListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WoNumbersForPrdIDBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StagesForAWorkOrderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.MarkElephantchartdgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelRepairAction.ResumeLayout(False)
        Me.PanelRepairAction.PerformLayout()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepairActionListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DefectCodesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TechnologyListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DefectTypesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.OperationSubAssembliesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationSubAssembliesListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.OperationParametersListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationParametersListBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_TopPriorityWorkOrdersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_TopPriorityWorkOrdersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationSIC_ListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationSIC_ListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelReworkHistory.ResumeLayout(False)
        Me.PanelReworkHistory.PerformLayout()
        CType(Me.DataGridViewReworkHistory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelSICdocumentNo.ResumeLayout(False)
        Me.PanelSICdocumentNo.PerformLayout()
        CType(Me.LeadLeadFreeImg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationParametersListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbProducts As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbWoNb As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbStage As System.Windows.Forms.ComboBox
    Friend WithEvents DataSetPPC As SigmaEms.DataSetPPC
    Friend WithEvents ProductListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductListTableAdapter As SigmaEms.DataSetPPCTableAdapters.ProductListTableAdapter
    Friend WithEvents WoNumbersForPrdIDBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents StagesForAWorkOrderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WoNumbersForPrdIDTableAdapter As SigmaEms.DataSetPPCTableAdapters.WoNumbersForPrdIDTableAdapter
    Friend WithEvents StagesForAWorkOrderTableAdapter As SigmaEms.DataSetPPCTableAdapters.StagesForAWorkOrderTableAdapter
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtSerialNb As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cmbPassFail As System.Windows.Forms.ComboBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents statusListBox As System.Windows.Forms.ListBox
    Friend WithEvents btnClearList As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents WorkOrderOpSerialNbRejectionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderOpSerialNbRejectionsTableAdapter As SigmaEms.DataSetPPCTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents BindingNavigator1 As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ComponentSerialNbTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WoOpSlNbRejectIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderOpSerialNbIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ComponentPartNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RejectGroupNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RepairDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents QuantityTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cmbDefectType As System.Windows.Forms.ComboBox
    Friend WithEvents defectsList As System.Windows.Forms.ListBox
    Friend WithEvents DefectTypesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DefectTypesListTableAdapter As SigmaEms.DataSetPPCTableAdapters.DefectTypesListTableAdapter
    Friend WithEvents TechnologyComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents TechnologyListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TechnologyListTableAdapter As SigmaEms.DataSetPPCTableAdapters.TechnologyListTableAdapter
    Friend WithEvents RejectedDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RejectedByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RepairActionComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RepairActionListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RepairActionListTableAdapter As SigmaEms.DataSetPPCTableAdapters.RepairActionListTableAdapter
    Friend WithEvents ComponentPackageTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OperationSubAssembliesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationSubAssembliesListTableAdapter As SigmaEms.DataSetPPCTableAdapters.OperationSubAssembliesListTableAdapter
    Friend WithEvents OperationSubAssembliesListDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DefectCodeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DefectCodesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DefectCodesListTableAdapter As SigmaEms.DataSetPPCTableAdapters.DefectCodesListTableAdapter
    Friend WithEvents LabelWipQty As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents BindingNavigatorDeleteItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents LabelPanelNb As System.Windows.Forms.Label
    Friend WithEvents txtPanelNb As System.Windows.Forms.TextBox
    Friend WithEvents btnViewPrdBom As System.Windows.Forms.Button
    Friend WithEvents SubAssemblyPattern As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SubAssemblyProductCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SubAssemblySlNb As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PanelRepairAction As System.Windows.Forms.Panel
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents txtFilterDefects As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents OperationParametersListDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnWoStageOut As System.Windows.Forms.Button
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtRemarks As System.Windows.Forms.TextBox
    Friend WithEvents LabelPrmOptions As Label
    Friend WithEvents cmbPrmOptions As ComboBox
    Friend WithEvents DataSetPlanning As DataSetPlanning
    Friend WithEvents ESig_TopPriorityWorkOrdersBindingSource As BindingSource
    Friend WithEvents ESig_TopPriorityWorkOrdersTableAdapter As DataSetPlanningTableAdapters.eSig_TopPriorityWorkOrdersTableAdapter
    Friend WithEvents TableAdapterManager1 As DataSetPlanningTableAdapters.TableAdapterManager
    Friend WithEvents ESig_TopPriorityWorkOrdersDataGridView As DataGridView
    Friend WithEvents Label10 As Label
    Friend WithEvents WorkOrderPriority As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents OperationSIC_ListBindingSource As BindingSource
    Friend WithEvents OperationSIC_ListTableAdapter As DataSetPPCTableAdapters.OperationSIC_ListTableAdapter
    Friend WithEvents OperationSIC_ListDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewLinkColumn
    Friend WithEvents SIC_Link As DataGridViewTextBoxColumn
    Friend WithEvents TextBoxPartNumber As TextBox
    Friend WithEvents LabelPartNumber As Label
    Friend WithEvents TextBoxRevNo As TextBox
    Friend WithEvents LabelRevNo As Label
    Friend WithEvents PanelReworkHistory As Panel
    Friend WithEvents DataGridViewReworkHistory As DataGridView
    Friend WithEvents Label11 As Label
    Friend WithEvents TextBoxSerialNumberDataMatrix As TextBox
    Friend WithEvents LabelSerialNumberDataMatrix As Label
    Friend WithEvents ComponentLocationTextBox As TextBox
    Friend WithEvents ButtonWorkOrderStageIn As Button
    Friend WithEvents ButtonAddDefect As Button
    Friend WithEvents TextBoxBotSerialNumber As TextBox
    Friend WithEvents LabelBotSerialNumber As Label
    Friend WithEvents TextBoxTopSerialNumber As TextBox
    Friend WithEvents LabelTopSerialNumber As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents TextBoxMacId As TextBox
    Friend WithEvents LabelMacID As Label
    Friend WithEvents PanelSICdocumentNo As Panel
    Friend WithEvents Label12 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents lnkQualityAlert As LinkLabel
    Friend WithEvents Label14 As Label
    Friend WithEvents LabelBatchQty As Label
    Friend WithEvents LblDFM As Label
    Friend WithEvents CmbDFM As ComboBox
    Friend WithEvents TxtPanelID As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents MarkElephantchartdgv As DataGridView
    Friend WithEvents lblGetWipQty As LinkLabel
    Friend WithEvents CheckBoxFreze As CheckBox
    Friend WithEvents LeadLeadFreeImg As PictureBox
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents cleaningtext As Label
    Friend WithEvents boarcount As Label
    Friend WithEvents OpParameterID As DataGridViewTextBoxColumn
    Friend WithEvents ParameterName As DataGridViewTextBoxColumn
    Friend WithEvents ParameterValue As DataGridViewTextBoxColumn
    Friend WithEvents OperationParametersListBindingSource1 As BindingSource
    Friend WithEvents OperationParametersListBindingSource As BindingSource
    Friend WithEvents OperationParametersListTableAdapter As DataSetPPCTableAdapters.OperationParametersListTableAdapter
    Friend WithEvents cmbNotSerialNumber As ComboBox
    Friend WithEvents btnchooseFile As Button
    Friend WithEvents txtfileupload As TextBox
    Friend WithEvents btnPrint As Button
    Friend WithEvents txtprintserialnumber As TextBox
End Class
