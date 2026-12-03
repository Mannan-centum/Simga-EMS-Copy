<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProductMaster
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
        Dim ProductIDLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProductionCellLabel1 As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim ProductTypeLabel As System.Windows.Forms.Label
        Dim BomRevNoLabel As System.Windows.Forms.Label
        Dim AssemblyDrawingRevNoLabel As System.Windows.Forms.Label
        Dim RoutingRevNoLabel As System.Windows.Forms.Label
        Dim SerialNoFormatLabel As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim UpdatedByLabel As System.Windows.Forms.Label
        Dim ApprovedByLabel As System.Windows.Forms.Label
        Dim NoOfBoardsPerPanelLabel As System.Windows.Forms.Label
        Dim ProductRevisionLabel As System.Windows.Forms.Label
        Dim DoNotResetSerialNbLabel As System.Windows.Forms.Label
        Dim XRayLocationsForSmtLabel As System.Windows.Forms.Label
        Dim XRayLocationsForPthLabel As System.Windows.Forms.Label
        Dim CustomerBomRevLabel As System.Windows.Forms.Label
        Dim CustomerBomAmendmentLabel As System.Windows.Forms.Label
        Dim DataPackRevLabel As System.Windows.Forms.Label
        Dim AssemblyDrawingNoLabel As System.Windows.Forms.Label
        Dim ELRevisionLabel As System.Windows.Forms.Label
        Dim TravellerDocNoLabel As System.Windows.Forms.Label
        Dim TravellerDocRevLabel As System.Windows.Forms.Label
        Dim TravellerNotesLabel As System.Windows.Forms.Label
        Dim ChemestryLabel1 As System.Windows.Forms.Label
        Dim SMTLineLabel As System.Windows.Forms.Label
        Dim Label7 As System.Windows.Forms.Label
        Dim RemarksLabel As System.Windows.Forms.Label
        Dim Label9 As System.Windows.Forms.Label
        Dim Label12 As System.Windows.Forms.Label
        Dim Label10 As System.Windows.Forms.Label
        Dim Label11 As System.Windows.Forms.Label
        Dim Label8 As System.Windows.Forms.Label
        Dim Label13 As System.Windows.Forms.Label
        Dim Label14 As System.Windows.Forms.Label
        Dim Label15 As System.Windows.Forms.Label
        Dim OperationIDLabel As System.Windows.Forms.Label
        Dim PalletCodeLabel As System.Windows.Forms.Label
        Dim TypeOfPalletLabel As System.Windows.Forms.Label
        Dim RemarksLabel1 As System.Windows.Forms.Label
        Dim UseForProductionLabel As System.Windows.Forms.Label
        Dim PalletIDLabel As System.Windows.Forms.Label
        Dim Label16 As System.Windows.Forms.Label
        Dim Label17 As System.Windows.Forms.Label
        Dim Label18 As System.Windows.Forms.Label
        Dim Label19 As System.Windows.Forms.Label
        Dim Label20 As System.Windows.Forms.Label
        Dim Label21 As System.Windows.Forms.Label
        Dim Label22 As System.Windows.Forms.Label
        Dim Label23 As System.Windows.Forms.Label
        Dim Label24 As System.Windows.Forms.Label
        Dim Label25 As System.Windows.Forms.Label
        Dim Label26 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProductMaster))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.ProductsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.ProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ProductsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.ProductIDTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.OperationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationDataGridView = New System.Windows.Forms.DataGridView()
        Me.OperationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationName = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.OperationMasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.YieldLossPercentage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StageGroup = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StageInRequired = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ComponetsList = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TravellerDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TravellerSequenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TravellerRemark = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CTQs = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SICDocumentNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RejectionFlowSequenceNumbers = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationName_Locked = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.LockedHours = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LockedOperations = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.HoursLocked = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherLinkItemsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MachinesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnAddNew = New System.Windows.Forms.Button()
        Me.opLabel = New System.Windows.Forms.Label()
        Me.ProductsTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.OperationTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationTableAdapter()
        Me.ProductionCellComboBox = New System.Windows.Forms.ComboBox()
        Me.ProductionCellsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectComboBox = New System.Windows.Forms.ComboBox()
        Me.ProjectsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductionCellsListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductionCellsListTableAdapter()
        Me.ProjectsListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProjectsListTableAdapter()
        Me.MachinesListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.MachinesListTableAdapter()
        Me.ProductTypeComboBox = New System.Windows.Forms.ComboBox()
        Me.ProductTypeListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductTypeListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductTypeListTableAdapter()
        Me.BomRevNoTextBox = New System.Windows.Forms.TextBox()
        Me.AssemblyDrawingRevNoTextBox = New System.Windows.Forms.TextBox()
        Me.RoutingRevNoTextBox = New System.Windows.Forms.TextBox()
        Me.SerialNoFormatTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDateCodePatternsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductDateCodePatternsTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductDateCodePatternsTableAdapter()
        Me.ProductDateCodePatternsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DateCodePattern = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DateCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ConvertToStr = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.OperationSubAssembliesDataGridView = New System.Windows.Forms.DataGridView()
        Me.SubAssemblyProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SubAssemblyPattern = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationSubAssembliesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductCodesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationSubAssembliesTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationSubAssembliesTableAdapter()
        Me.ProductCodesListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductCodesListTableAdapter()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.txtOtherSaPattern = New System.Windows.Forms.TextBox()
        Me.txtSlNbExampleStr = New System.Windows.Forms.TextBox()
        Me.OperationMasterListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationMasterListTableAdapter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.cmbIsAlphaNumeric = New System.Windows.Forms.CheckBox()
        Me.TxtSQP = New System.Windows.Forms.TextBox()
        Me.ELRevisionTextBox = New System.Windows.Forms.TextBox()
        Me.ChemestryComboBox = New System.Windows.Forms.ComboBox()
        Me.DoNotResetSerialNbCheckBox = New System.Windows.Forms.CheckBox()
        Me.ProductRevisionTextBox = New System.Windows.Forms.TextBox()
        Me.NoOfBoardsPerPanelTextBox = New System.Windows.Forms.TextBox()
        Me.txtProjectFilter = New System.Windows.Forms.TextBox()
        Me.txtPrdDescFilter = New System.Windows.Forms.TextBox()
        Me.txtPrdCodeFilter = New System.Windows.Forms.TextBox()
        Me.UpdatedByTextBox = New System.Windows.Forms.TextBox()
        Me.ApprovedByTextBox = New System.Windows.Forms.TextBox()
        Me.btnEditProduct = New System.Windows.Forms.Button()
        Me.btnProductBom = New System.Windows.Forms.Button()
        Me.cmbPrdCodeList = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnAddPrdCode = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbOtherSA = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnAddOtherSA = New System.Windows.Forms.Button()
        Me.btnApprove = New System.Windows.Forms.Button()
        Me.ProductLabelsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductLabelsTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductLabelsTableAdapter()
        Me.OtherLinkItemsListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OtherLinkItemsListTableAdapter()
        Me.ParametersMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblProductConsumablesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnCreateStage = New System.Windows.Forms.Button()
        Me.btnRemoveStage = New System.Windows.Forms.Button()
        Me.TabControl2 = New System.Windows.Forms.TabControl()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.OperationSICDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SIC_Link = New System.Windows.Forms.DataGridViewLinkColumn()
        Me.OperationSICBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.GenerateBtn = New System.Windows.Forms.Button()
        Me.cmbDataKeys = New System.Windows.Forms.ComboBox()
        Me.TabPage10 = New System.Windows.Forms.TabPage()
        Me.TxtCycleLimit = New System.Windows.Forms.TextBox()
        Me.OperationPalletConfigBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.OrderOfScanTextBox = New System.Windows.Forms.TextBox()
        Me.BindingNavigator1 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem1 = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem1 = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.OperationIDTextBox = New System.Windows.Forms.TextBox()
        Me.PalletCodeTextBox = New System.Windows.Forms.TextBox()
        Me.RemarksTextBox = New System.Windows.Forms.TextBox()
        Me.UseForProductionCheckBox = New System.Windows.Forms.CheckBox()
        Me.PalletIDTextBox = New System.Windows.Forms.TextBox()
        Me.OperationSICTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationSICTableAdapter()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.TblProductConsumablesTableAdapter = New SigmaEms.DataSetMasterTableAdapters.TblProductConsumablesTableAdapter()
        Me.ParametersMasterTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ParametersMasterTableAdapter()
        Me.ButtonMacId = New System.Windows.Forms.Button()
        Me.TabPage7 = New System.Windows.Forms.TabPage()
        Me.XRayLocationsForPthTextBox = New System.Windows.Forms.TextBox()
        Me.XRayLocationsForSmtTextBox = New System.Windows.Forms.TextBox()
        Me.TabPage6 = New System.Windows.Forms.TabPage()
        Me.TblProductConsumablesDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.AssemblyDrawingNoTextBox = New System.Windows.Forms.TextBox()
        Me.DataPackRevTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerBomAmendmentTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerBomRevTextBox = New System.Windows.Forms.TextBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.TravellerNotesTextBox = New System.Windows.Forms.TextBox()
        Me.TravellerDocRevTextBox = New System.Windows.Forms.TextBox()
        Me.TravellerDocNoTextBox = New System.Windows.Forms.TextBox()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.ProductLabelsDataGridView = New System.Windows.Forms.DataGridView()
        Me.LabelArtWorkName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LabelPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage9 = New System.Windows.Forms.TabPage()
        Me.btnaddlblvariable = New System.Windows.Forms.Button()
        Me.txtlblvariablevalue = New System.Windows.Forms.TextBox()
        Me.txtlblvariablename = New System.Windows.Forms.TextBox()
        Me.Tbl_StageLabelVariablesDataGridView = New System.Windows.Forms.DataGridView()
        Me.VariableName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Value = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LabelVariableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Tbl_StageLabelVariablesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TabPage8 = New System.Windows.Forms.TabPage()
        Me.SMTLineTextBox = New System.Windows.Forms.TextBox()
        Me.btnSelectSmtLines = New System.Windows.Forms.Button()
        Me.TabPage14 = New System.Windows.Forms.TabPage()
        Me.cmbSelectiveLine = New System.Windows.Forms.ComboBox()
        Me.RemarksRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.BtnCopyOperations = New System.Windows.Forms.Button()
        Me.TxtprocductId = New System.Windows.Forms.TextBox()
        Me.BtnSeconlvlaprv = New System.Windows.Forms.Button()
        Me.txtSecondlvlaprv = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.txtFAIApprovedDate = New System.Windows.Forms.TextBox()
        Me.txtFAIINumber = New System.Windows.Forms.TextBox()
        Me.btnSelectFile = New System.Windows.Forms.Button()
        Me.btnUpload = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtFAIDCMApprover = New System.Windows.Forms.TextBox()
        Me.cmbxRoutingType = New System.Windows.Forms.ComboBox()
        Me.txtRoutingType = New System.Windows.Forms.TextBox()
        Me.diviationCheckBox = New System.Windows.Forms.CheckBox()
        Me.Refreshcompbtn = New System.Windows.Forms.Button()
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.ToolTip2 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Tbl_StageLabelVariablesTableAdapter = New SigmaEms.DataSetMasterTableAdapters.Tbl_StageLabelVariablesTableAdapter()
        Me.TabControl3 = New System.Windows.Forms.TabControl()
        Me.TabPage11 = New System.Windows.Forms.TabPage()
        Me.TabPage12 = New System.Windows.Forms.TabPage()
        Me.TabPage13 = New System.Windows.Forms.TabPage()
        Me.txtescapproval = New System.Windows.Forms.TextBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.RafelProductapproval = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.txtECNQualityApproval = New System.Windows.Forms.TextBox()
        Me.BtnQualityApproveECN = New System.Windows.Forms.Button()
        Me.QualityApprovalTextBox = New System.Windows.Forms.TextBox()
        Me.BtnQualityApproval = New System.Windows.Forms.Button()
        Me.OperationPalletConfigTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationPalletConfigTableAdapter()
        Me.chkUnderValidation = New System.Windows.Forms.CheckBox()
        Me.btnpreview = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        ProductIDLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProductionCellLabel1 = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        ProductTypeLabel = New System.Windows.Forms.Label()
        BomRevNoLabel = New System.Windows.Forms.Label()
        AssemblyDrawingRevNoLabel = New System.Windows.Forms.Label()
        RoutingRevNoLabel = New System.Windows.Forms.Label()
        SerialNoFormatLabel = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        UpdatedByLabel = New System.Windows.Forms.Label()
        ApprovedByLabel = New System.Windows.Forms.Label()
        NoOfBoardsPerPanelLabel = New System.Windows.Forms.Label()
        ProductRevisionLabel = New System.Windows.Forms.Label()
        DoNotResetSerialNbLabel = New System.Windows.Forms.Label()
        XRayLocationsForSmtLabel = New System.Windows.Forms.Label()
        XRayLocationsForPthLabel = New System.Windows.Forms.Label()
        CustomerBomRevLabel = New System.Windows.Forms.Label()
        CustomerBomAmendmentLabel = New System.Windows.Forms.Label()
        DataPackRevLabel = New System.Windows.Forms.Label()
        AssemblyDrawingNoLabel = New System.Windows.Forms.Label()
        ELRevisionLabel = New System.Windows.Forms.Label()
        TravellerDocNoLabel = New System.Windows.Forms.Label()
        TravellerDocRevLabel = New System.Windows.Forms.Label()
        TravellerNotesLabel = New System.Windows.Forms.Label()
        ChemestryLabel1 = New System.Windows.Forms.Label()
        SMTLineLabel = New System.Windows.Forms.Label()
        Label7 = New System.Windows.Forms.Label()
        RemarksLabel = New System.Windows.Forms.Label()
        Label9 = New System.Windows.Forms.Label()
        Label12 = New System.Windows.Forms.Label()
        Label10 = New System.Windows.Forms.Label()
        Label11 = New System.Windows.Forms.Label()
        Label8 = New System.Windows.Forms.Label()
        Label13 = New System.Windows.Forms.Label()
        Label14 = New System.Windows.Forms.Label()
        Label15 = New System.Windows.Forms.Label()
        OperationIDLabel = New System.Windows.Forms.Label()
        PalletCodeLabel = New System.Windows.Forms.Label()
        TypeOfPalletLabel = New System.Windows.Forms.Label()
        RemarksLabel1 = New System.Windows.Forms.Label()
        UseForProductionLabel = New System.Windows.Forms.Label()
        PalletIDLabel = New System.Windows.Forms.Label()
        Label16 = New System.Windows.Forms.Label()
        Label17 = New System.Windows.Forms.Label()
        Label18 = New System.Windows.Forms.Label()
        Label19 = New System.Windows.Forms.Label()
        Label20 = New System.Windows.Forms.Label()
        Label21 = New System.Windows.Forms.Label()
        Label22 = New System.Windows.Forms.Label()
        Label23 = New System.Windows.Forms.Label()
        Label24 = New System.Windows.Forms.Label()
        Label25 = New System.Windows.Forms.Label()
        Label26 = New System.Windows.Forms.Label()
        CType(Me.ProductsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ProductsBindingNavigator.SuspendLayout()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationMasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OtherLinkItemsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MachinesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductionCellsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductTypeListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductDateCodePatternsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductDateCodePatternsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationSubAssembliesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationSubAssembliesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductCodesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.ProductLabelsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ParametersMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblProductConsumablesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl2.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        CType(Me.OperationSICDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationSICBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage4.SuspendLayout()
        Me.TabPage10.SuspendLayout()
        CType(Me.OperationPalletConfigBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        Me.TabPage7.SuspendLayout()
        Me.TabPage6.SuspendLayout()
        CType(Me.TblProductConsumablesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.ProductLabelsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabPage9.SuspendLayout()
        CType(Me.Tbl_StageLabelVariablesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Tbl_StageLabelVariablesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage8.SuspendLayout()
        Me.TabPage14.SuspendLayout()
        Me.TabControl3.SuspendLayout()
        Me.TabPage11.SuspendLayout()
        Me.TabPage12.SuspendLayout()
        Me.TabPage13.SuspendLayout()
        Me.SuspendLayout()
        '
        'ProductIDLabel
        '
        ProductIDLabel.AutoSize = True
        ProductIDLabel.Location = New System.Drawing.Point(657, 81)
        ProductIDLabel.Name = "ProductIDLabel"
        ProductIDLabel.Size = New System.Drawing.Size(61, 13)
        ProductIDLabel.TabIndex = 1
        ProductIDLabel.Text = "Product ID:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(9, 10)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(86, 13)
        ProductCodeLabel.TabIndex = 3
        ProductCodeLabel.Text = "Product Part No."
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(9, 36)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 5
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProductionCellLabel1
        '
        ProductionCellLabel1.AutoSize = True
        ProductionCellLabel1.Location = New System.Drawing.Point(9, 89)
        ProductionCellLabel1.Name = "ProductionCellLabel1"
        ProductionCellLabel1.Size = New System.Drawing.Size(84, 13)
        ProductionCellLabel1.TabIndex = 44
        ProductionCellLabel1.Text = "Cell / SMT Line:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(9, 116)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 45
        ProjectLabel.Text = "Project:"
        '
        'ProductTypeLabel
        '
        ProductTypeLabel.AutoSize = True
        ProductTypeLabel.Location = New System.Drawing.Point(9, 62)
        ProductTypeLabel.Name = "ProductTypeLabel"
        ProductTypeLabel.Size = New System.Drawing.Size(74, 13)
        ProductTypeLabel.TabIndex = 300
        ProductTypeLabel.Text = "Product Type:"
        '
        'BomRevNoLabel
        '
        BomRevNoLabel.AutoSize = True
        BomRevNoLabel.Location = New System.Drawing.Point(10, 140)
        BomRevNoLabel.Name = "BomRevNoLabel"
        BomRevNoLabel.Size = New System.Drawing.Size(115, 13)
        BomRevNoLabel.TabIndex = 300
        BomRevNoLabel.Text = "Internal BOM Rev No :"
        '
        'AssemblyDrawingRevNoLabel
        '
        AssemblyDrawingRevNoLabel.AutoSize = True
        AssemblyDrawingRevNoLabel.Location = New System.Drawing.Point(10, 166)
        AssemblyDrawingRevNoLabel.Name = "AssemblyDrawingRevNoLabel"
        AssemblyDrawingRevNoLabel.Size = New System.Drawing.Size(114, 13)
        AssemblyDrawingRevNoLabel.TabIndex = 301
        AssemblyDrawingRevNoLabel.Text = "Assy Drawing Rev No:"
        '
        'RoutingRevNoLabel
        '
        RoutingRevNoLabel.AutoSize = True
        RoutingRevNoLabel.Location = New System.Drawing.Point(10, 192)
        RoutingRevNoLabel.Name = "RoutingRevNoLabel"
        RoutingRevNoLabel.Size = New System.Drawing.Size(124, 13)
        RoutingRevNoLabel.TabIndex = 302
        RoutingRevNoLabel.Text = "Customer BOM Rev No :"
        '
        'SerialNoFormatLabel
        '
        SerialNoFormatLabel.AutoSize = True
        SerialNoFormatLabel.Location = New System.Drawing.Point(9, 355)
        SerialNoFormatLabel.Name = "SerialNoFormatLabel"
        SerialNoFormatLabel.Size = New System.Drawing.Size(88, 13)
        SerialNoFormatLabel.TabIndex = 303
        SerialNoFormatLabel.Text = "Serial No Format:"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(9, 400)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(50, 13)
        Label2.TabIndex = 308
        Label2.Text = "Example:"
        '
        'UpdatedByLabel
        '
        UpdatedByLabel.AutoSize = True
        UpdatedByLabel.Location = New System.Drawing.Point(15, 23)
        UpdatedByLabel.Name = "UpdatedByLabel"
        UpdatedByLabel.Size = New System.Drawing.Size(55, 13)
        UpdatedByLabel.TabIndex = 306
        UpdatedByLabel.Text = "Edited By:"
        '
        'ApprovedByLabel
        '
        ApprovedByLabel.AutoSize = True
        ApprovedByLabel.Location = New System.Drawing.Point(17, 75)
        ApprovedByLabel.Name = "ApprovedByLabel"
        ApprovedByLabel.Size = New System.Drawing.Size(83, 13)
        ApprovedByLabel.TabIndex = 307
        ApprovedByLabel.Text = "1) Approved By:"
        '
        'NoOfBoardsPerPanelLabel
        '
        NoOfBoardsPerPanelLabel.AutoSize = True
        NoOfBoardsPerPanelLabel.Location = New System.Drawing.Point(10, 289)
        NoOfBoardsPerPanelLabel.Name = "NoOfBoardsPerPanelLabel"
        NoOfBoardsPerPanelLabel.Size = New System.Drawing.Size(118, 13)
        NoOfBoardsPerPanelLabel.TabIndex = 308
        NoOfBoardsPerPanelLabel.Text = "No of boards per panel:"
        '
        'ProductRevisionLabel
        '
        ProductRevisionLabel.AutoSize = True
        ProductRevisionLabel.Location = New System.Drawing.Point(9, 239)
        ProductRevisionLabel.Name = "ProductRevisionLabel"
        ProductRevisionLabel.Size = New System.Drawing.Size(91, 13)
        ProductRevisionLabel.TabIndex = 308
        ProductRevisionLabel.Text = "Product Revision:"
        '
        'DoNotResetSerialNbLabel
        '
        DoNotResetSerialNbLabel.AutoSize = True
        DoNotResetSerialNbLabel.Location = New System.Drawing.Point(10, 312)
        DoNotResetSerialNbLabel.Name = "DoNotResetSerialNbLabel"
        DoNotResetSerialNbLabel.Size = New System.Drawing.Size(107, 13)
        DoNotResetSerialNbLabel.TabIndex = 308
        DoNotResetSerialNbLabel.Text = "Do Not Reset Sl No.:"
        '
        'XRayLocationsForSmtLabel
        '
        XRayLocationsForSmtLabel.AutoSize = True
        XRayLocationsForSmtLabel.Location = New System.Drawing.Point(8, 25)
        XRayLocationsForSmtLabel.Name = "XRayLocationsForSmtLabel"
        XRayLocationsForSmtLabel.Size = New System.Drawing.Size(124, 13)
        XRayLocationsForSmtLabel.TabIndex = 0
        XRayLocationsForSmtLabel.Text = "XRay Locations For Smt:"
        '
        'XRayLocationsForPthLabel
        '
        XRayLocationsForPthLabel.AutoSize = True
        XRayLocationsForPthLabel.Location = New System.Drawing.Point(10, 98)
        XRayLocationsForPthLabel.Name = "XRayLocationsForPthLabel"
        XRayLocationsForPthLabel.Size = New System.Drawing.Size(122, 13)
        XRayLocationsForPthLabel.TabIndex = 2
        XRayLocationsForPthLabel.Text = "XRay Locations For Pth:"
        '
        'CustomerBomRevLabel
        '
        CustomerBomRevLabel.AutoSize = True
        CustomerBomRevLabel.Location = New System.Drawing.Point(53, 9)
        CustomerBomRevLabel.Name = "CustomerBomRevLabel"
        CustomerBomRevLabel.Size = New System.Drawing.Size(104, 13)
        CustomerBomRevLabel.TabIndex = 0
        CustomerBomRevLabel.Text = "Customer BOM Rev:"
        '
        'CustomerBomAmendmentLabel
        '
        CustomerBomAmendmentLabel.AutoSize = True
        CustomerBomAmendmentLabel.Location = New System.Drawing.Point(17, 35)
        CustomerBomAmendmentLabel.Name = "CustomerBomAmendmentLabel"
        CustomerBomAmendmentLabel.Size = New System.Drawing.Size(140, 13)
        CustomerBomAmendmentLabel.TabIndex = 2
        CustomerBomAmendmentLabel.Text = "Customer BOM Amendment:"
        '
        'DataPackRevLabel
        '
        DataPackRevLabel.AutoSize = True
        DataPackRevLabel.Location = New System.Drawing.Point(5, 61)
        DataPackRevLabel.Name = "DataPackRevLabel"
        DataPackRevLabel.Size = New System.Drawing.Size(84, 13)
        DataPackRevLabel.TabIndex = 4
        DataPackRevLabel.Text = "Data Pack Rev:"
        '
        'AssemblyDrawingNoLabel
        '
        AssemblyDrawingNoLabel.AutoSize = True
        AssemblyDrawingNoLabel.Location = New System.Drawing.Point(44, 87)
        AssemblyDrawingNoLabel.Name = "AssemblyDrawingNoLabel"
        AssemblyDrawingNoLabel.Size = New System.Drawing.Size(113, 13)
        AssemblyDrawingNoLabel.TabIndex = 6
        AssemblyDrawingNoLabel.Text = "Assembly Drawing No:"
        '
        'ELRevisionLabel
        '
        ELRevisionLabel.AutoSize = True
        ELRevisionLabel.Location = New System.Drawing.Point(9, 215)
        ELRevisionLabel.Name = "ELRevisionLabel"
        ELRevisionLabel.Size = New System.Drawing.Size(67, 13)
        ELRevisionLabel.TabIndex = 8
        ELRevisionLabel.Text = "EL Revision:"
        '
        'TravellerDocNoLabel
        '
        TravellerDocNoLabel.AutoSize = True
        TravellerDocNoLabel.Location = New System.Drawing.Point(10, 18)
        TravellerDocNoLabel.Name = "TravellerDocNoLabel"
        TravellerDocNoLabel.Size = New System.Drawing.Size(91, 13)
        TravellerDocNoLabel.TabIndex = 0
        TravellerDocNoLabel.Text = "Traveller Doc No:"
        '
        'TravellerDocRevLabel
        '
        TravellerDocRevLabel.AutoSize = True
        TravellerDocRevLabel.Location = New System.Drawing.Point(216, 18)
        TravellerDocRevLabel.Name = "TravellerDocRevLabel"
        TravellerDocRevLabel.Size = New System.Drawing.Size(97, 13)
        TravellerDocRevLabel.TabIndex = 2
        TravellerDocRevLabel.Text = "Traveller Doc Rev:"
        '
        'TravellerNotesLabel
        '
        TravellerNotesLabel.AutoSize = True
        TravellerNotesLabel.Location = New System.Drawing.Point(10, 41)
        TravellerNotesLabel.Name = "TravellerNotesLabel"
        TravellerNotesLabel.Size = New System.Drawing.Size(82, 13)
        TravellerNotesLabel.TabIndex = 4
        TravellerNotesLabel.Text = "Traveller Notes:"
        '
        'ChemestryLabel1
        '
        ChemestryLabel1.AutoSize = True
        ChemestryLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        ChemestryLabel1.Location = New System.Drawing.Point(10, 337)
        ChemestryLabel1.Name = "ChemestryLabel1"
        ChemestryLabel1.Size = New System.Drawing.Size(58, 13)
        ChemestryLabel1.TabIndex = 2
        ChemestryLabel1.Text = "Chemistry :"
        '
        'SMTLineLabel
        '
        SMTLineLabel.AutoSize = True
        SMTLineLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        SMTLineLabel.Location = New System.Drawing.Point(12, 21)
        SMTLineLabel.Name = "SMTLineLabel"
        SMTLineLabel.Size = New System.Drawing.Size(76, 17)
        SMTLineLabel.TabIndex = 0
        SMTLineLabel.Text = "SMT Line :"
        '
        'Label7
        '
        Label7.AutoSize = True
        Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label7.Location = New System.Drawing.Point(21, 67)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(157, 17)
        Label7.TabIndex = 2
        Label7.Text = "Example : Line-4;Line-3"
        '
        'RemarksLabel
        '
        RemarksLabel.AutoSize = True
        RemarksLabel.Location = New System.Drawing.Point(18, 158)
        RemarksLabel.Name = "RemarksLabel"
        RemarksLabel.Size = New System.Drawing.Size(52, 13)
        RemarksLabel.TabIndex = 328
        RemarksLabel.Text = "Remarks:"
        '
        'Label9
        '
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(17, 118)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(83, 13)
        Label9.TabIndex = 336
        Label9.Text = "2) Approved By:"
        '
        'Label12
        '
        Label12.AutoSize = True
        Label12.Location = New System.Drawing.Point(139, 42)
        Label12.Name = "Label12"
        Label12.Size = New System.Drawing.Size(128, 13)
        Label12.TabIndex = 350
        Label12.Text = "FAI Cust. Approved Date:"
        '
        'Label10
        '
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(9, 42)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(66, 13)
        Label10.TabIndex = 348
        Label10.Text = "FAI Number:"
        '
        'Label11
        '
        Label11.AutoSize = True
        Label11.Location = New System.Drawing.Point(9, 91)
        Label11.Name = "Label11"
        Label11.Size = New System.Drawing.Size(90, 13)
        Label11.TabIndex = 354
        Label11.Text = "FAI Approved By:"
        '
        'Label8
        '
        Label8.AutoSize = True
        Label8.Location = New System.Drawing.Point(708, 317)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(74, 13)
        Label8.TabIndex = 334
        Label8.Text = "Routing Type:"
        '
        'Label13
        '
        Label13.AutoSize = True
        Label13.Location = New System.Drawing.Point(173, 61)
        Label13.Name = "Label13"
        Label13.Size = New System.Drawing.Size(67, 13)
        Label13.TabIndex = 10
        Label13.Text = "EL Revision:"
        '
        'Label14
        '
        Label14.AutoSize = True
        Label14.Location = New System.Drawing.Point(183, 289)
        Label14.Name = "Label14"
        Label14.Size = New System.Drawing.Size(32, 13)
        Label14.TabIndex = 310
        Label14.Text = "SPQ:"
        '
        'Label15
        '
        Label15.AutoSize = True
        Label15.Location = New System.Drawing.Point(179, 98)
        Label15.Name = "Label15"
        Label15.Size = New System.Drawing.Size(78, 13)
        Label15.TabIndex = 32
        Label15.Text = "Order Of Scan:"
        '
        'OperationIDLabel
        '
        OperationIDLabel.AutoSize = True
        OperationIDLabel.Location = New System.Drawing.Point(231, 11)
        OperationIDLabel.Name = "OperationIDLabel"
        OperationIDLabel.Size = New System.Drawing.Size(70, 13)
        OperationIDLabel.TabIndex = 17
        OperationIDLabel.Text = "Operation ID:"
        '
        'PalletCodeLabel
        '
        PalletCodeLabel.AutoSize = True
        PalletCodeLabel.Location = New System.Drawing.Point(9, 46)
        PalletCodeLabel.Name = "PalletCodeLabel"
        PalletCodeLabel.Size = New System.Drawing.Size(64, 13)
        PalletCodeLabel.TabIndex = 19
        PalletCodeLabel.Text = "Pallet Code:"
        '
        'TypeOfPalletLabel
        '
        TypeOfPalletLabel.AutoSize = True
        TypeOfPalletLabel.Location = New System.Drawing.Point(9, 72)
        TypeOfPalletLabel.Name = "TypeOfPalletLabel"
        TypeOfPalletLabel.Size = New System.Drawing.Size(77, 13)
        TypeOfPalletLabel.TabIndex = 21
        TypeOfPalletLabel.Text = "Type Of Pallet:"
        '
        'RemarksLabel1
        '
        RemarksLabel1.AutoSize = True
        RemarksLabel1.Location = New System.Drawing.Point(9, 154)
        RemarksLabel1.Name = "RemarksLabel1"
        RemarksLabel1.Size = New System.Drawing.Size(52, 13)
        RemarksLabel1.TabIndex = 25
        RemarksLabel1.Text = "Remarks:"
        '
        'UseForProductionLabel
        '
        UseForProductionLabel.AutoSize = True
        UseForProductionLabel.Location = New System.Drawing.Point(9, 201)
        UseForProductionLabel.Name = "UseForProductionLabel"
        UseForProductionLabel.Size = New System.Drawing.Size(101, 13)
        UseForProductionLabel.TabIndex = 27
        UseForProductionLabel.Text = "Use For Production:"
        '
        'PalletIDLabel
        '
        PalletIDLabel.AutoSize = True
        PalletIDLabel.Location = New System.Drawing.Point(9, 225)
        PalletIDLabel.Name = "PalletIDLabel"
        PalletIDLabel.Size = New System.Drawing.Size(50, 13)
        PalletIDLabel.TabIndex = 29
        PalletIDLabel.Text = "Pallet ID:"
        PalletIDLabel.Visible = False
        '
        'Label16
        '
        Label16.AutoSize = True
        Label16.Location = New System.Drawing.Point(11, 27)
        Label16.Name = "Label16"
        Label16.Size = New System.Drawing.Size(150, 13)
        Label16.TabIndex = 355
        Label16.Text = "Quality Approval For First Build"
        '
        'Label17
        '
        Label17.AutoSize = True
        Label17.Location = New System.Drawing.Point(9, 125)
        Label17.Name = "Label17"
        Label17.Size = New System.Drawing.Size(48, 13)
        Label17.TabIndex = 35
        Label17.Text = "Supplier:"
        '
        'Label18
        '
        Label18.AutoSize = True
        Label18.Location = New System.Drawing.Point(9, 99)
        Label18.Name = "Label18"
        Label18.Size = New System.Drawing.Size(53, 13)
        Label18.TabIndex = 37
        Label18.Text = "Cycle limit"
        '
        'Label19
        '
        Label19.AutoSize = True
        Label19.Location = New System.Drawing.Point(11, 85)
        Label19.Name = "Label19"
        Label19.Size = New System.Drawing.Size(153, 13)
        Label19.TabIndex = 358
        Label19.Text = "Quality Approval For ECN Build"
        '
        'Label20
        '
        Label20.AutoSize = True
        Label20.Location = New System.Drawing.Point(986, 319)
        Label20.Name = "Label20"
        Label20.Size = New System.Drawing.Size(88, 13)
        Label20.TabIndex = 313
        Label20.Text = "Under Validation:"
        '
        'Label21
        '
        Label21.AutoSize = True
        Label21.Location = New System.Drawing.Point(11, 149)
        Label21.Name = "Label21"
        Label21.Size = New System.Drawing.Size(156, 13)
        Label21.TabIndex = 361
        Label21.Text = "Quality Approval For Rafel Build"
        '
        'Label22
        '
        Label22.AutoSize = True
        Label22.Location = New System.Drawing.Point(7, 113)
        Label22.Name = "Label22"
        Label22.Size = New System.Drawing.Size(80, 13)
        Label22.TabIndex = 12
        Label22.Text = "Test Doc_Rev:"
        '
        'Label23
        '
        Label23.AutoSize = True
        Label23.Location = New System.Drawing.Point(14, 207)
        Label23.Name = "Label23"
        Label23.Size = New System.Drawing.Size(152, 13)
        Label23.TabIndex = 364
        Label23.Text = "Quality Approval For ESC Build"
        '
        'Label24
        '
        Label24.AutoSize = True
        Label24.Location = New System.Drawing.Point(6, 264)
        Label24.Name = "Label24"
        Label24.Size = New System.Drawing.Size(91, 13)
        Label24.TabIndex = 313
        Label24.Text = "Routing Revision:"
        '
        'Label25
        '
        Label25.AutoSize = True
        Label25.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label25.Location = New System.Drawing.Point(7, 27)
        Label25.Name = "Label25"
        Label25.Size = New System.Drawing.Size(104, 17)
        Label25.TabIndex = 1
        Label25.Text = "Selective Line :"
        '
        'Label26
        '
        Label26.AutoSize = True
        Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label26.Location = New System.Drawing.Point(6, 65)
        Label26.Name = "Label26"
        Label26.Size = New System.Drawing.Size(275, 17)
        Label26.TabIndex = 3
        Label26.Text = "Select the qualified selective soldering line"
        '
        'ProductsBindingNavigator
        '
        Me.ProductsBindingNavigator.AddNewItem = Nothing
        Me.ProductsBindingNavigator.BindingSource = Me.ProductsBindingSource
        Me.ProductsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ProductsBindingNavigator.DeleteItem = Nothing
        Me.ProductsBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ProductsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ProductsBindingNavigatorSaveItem})
        Me.ProductsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ProductsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ProductsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ProductsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ProductsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ProductsBindingNavigator.Name = "ProductsBindingNavigator"
        Me.ProductsBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.ProductsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ProductsBindingNavigator.Size = New System.Drawing.Size(1419, 31)
        Me.ProductsBindingNavigator.TabIndex = 0
        Me.ProductsBindingNavigator.Text = "BindingNavigator1"
        '
        'ProductsBindingSource
        '
        Me.ProductsBindingSource.DataMember = "Products"
        Me.ProductsBindingSource.DataSource = Me.DataSetMaster
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'ProductsBindingNavigatorSaveItem
        '
        Me.ProductsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ProductsBindingNavigatorSaveItem.Image = CType(resources.GetObject("ProductsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ProductsBindingNavigatorSaveItem.Name = "ProductsBindingNavigatorSaveItem"
        Me.ProductsBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.ProductsBindingNavigatorSaveItem.Text = "Save Data"
        '
        'ProductIDTextBox
        '
        Me.ProductIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ProductID", True))
        Me.ProductIDTextBox.Location = New System.Drawing.Point(724, 78)
        Me.ProductIDTextBox.Name = "ProductIDTextBox"
        Me.ProductIDTextBox.Size = New System.Drawing.Size(68, 20)
        Me.ProductIDTextBox.TabIndex = 300
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(131, 7)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(142, 20)
        Me.ProductCodeTextBox.TabIndex = 20
        Me.ProductCodeTextBox.Tag = "ProductCode"
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(131, 33)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(142, 20)
        Me.ProductDescriptionTextBox.TabIndex = 30
        '
        'OperationBindingSource
        '
        Me.OperationBindingSource.DataMember = "FK_Operation_Products"
        Me.OperationBindingSource.DataSource = Me.ProductsBindingSource
        '
        'OperationDataGridView
        '
        Me.OperationDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OperationDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.OperationDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.OperationID, Me.DataGridViewTextBoxColumn3, Me.OperationName, Me.YieldLossPercentage, Me.Stage, Me.StageGroup, Me.StageInRequired, Me.ComponetsList, Me.TravellerDescription, Me.TravellerSequenceNo, Me.TravellerRemark, Me.CTQs, Me.SICDocumentNo, Me.RejectionFlowSequenceNumbers, Me.OperationName_Locked, Me.LockedHours, Me.LockedOperations, Me.HoursLocked, Me.UpdatedBy, Me.UpdatedDate})
        Me.OperationDataGridView.DataSource = Me.OperationBindingSource
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.OperationDataGridView.DefaultCellStyle = DataGridViewCellStyle6
        Me.OperationDataGridView.Location = New System.Drawing.Point(413, 54)
        Me.OperationDataGridView.Name = "OperationDataGridView"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.OperationDataGridView.RowHeadersWidth = 62
        Me.OperationDataGridView.Size = New System.Drawing.Size(1258, 253)
        Me.OperationDataGridView.TabIndex = 100
        '
        'OperationID
        '
        Me.OperationID.DataPropertyName = "OperationID"
        Me.OperationID.HeaderText = "OperationID"
        Me.OperationID.MinimumWidth = 8
        Me.OperationID.Name = "OperationID"
        Me.OperationID.ReadOnly = True
        Me.OperationID.Visible = False
        Me.OperationID.Width = 150
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "OperationSequenceNumber"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn3.HeaderText = "Operation Seq No."
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 60
        '
        'OperationName
        '
        Me.OperationName.DataPropertyName = "OperationName"
        Me.OperationName.DataSource = Me.OperationMasterListBindingSource
        Me.OperationName.DisplayMember = "OperationName"
        Me.OperationName.HeaderText = "Operation Name"
        Me.OperationName.MinimumWidth = 8
        Me.OperationName.Name = "OperationName"
        Me.OperationName.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.OperationName.ValueMember = "OperationName"
        Me.OperationName.Width = 210
        '
        'OperationMasterListBindingSource
        '
        Me.OperationMasterListBindingSource.DataMember = "OperationMasterList"
        Me.OperationMasterListBindingSource.DataSource = Me.DataSetMaster
        '
        'YieldLossPercentage
        '
        Me.YieldLossPercentage.DataPropertyName = "YieldLossPercentage"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.YieldLossPercentage.DefaultCellStyle = DataGridViewCellStyle3
        Me.YieldLossPercentage.HeaderText = "Yield Loss (%)"
        Me.YieldLossPercentage.MinimumWidth = 8
        Me.YieldLossPercentage.Name = "YieldLossPercentage"
        Me.YieldLossPercentage.Width = 50
        '
        'Stage
        '
        Me.Stage.DataPropertyName = "Stage"
        Me.Stage.HeaderText = "Stage"
        Me.Stage.MinimumWidth = 8
        Me.Stage.Name = "Stage"
        Me.Stage.ReadOnly = True
        Me.Stage.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Stage.Width = 120
        '
        'StageGroup
        '
        Me.StageGroup.DataPropertyName = "StageGroup"
        Me.StageGroup.HeaderText = "Stage Group"
        Me.StageGroup.MinimumWidth = 8
        Me.StageGroup.Name = "StageGroup"
        Me.StageGroup.ReadOnly = True
        Me.StageGroup.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.StageGroup.Width = 70
        '
        'StageInRequired
        '
        Me.StageInRequired.DataPropertyName = "StageInRequired"
        Me.StageInRequired.HeaderText = "Stage In Required"
        Me.StageInRequired.MinimumWidth = 8
        Me.StageInRequired.Name = "StageInRequired"
        Me.StageInRequired.Width = 150
        '
        'ComponetsList
        '
        Me.ComponetsList.DataPropertyName = "ComponetsList"
        Me.ComponetsList.HeaderText = "ComponetsList"
        Me.ComponetsList.MinimumWidth = 8
        Me.ComponetsList.Name = "ComponetsList"
        Me.ComponetsList.Width = 220
        '
        'TravellerDescription
        '
        Me.TravellerDescription.DataPropertyName = "TravellerDescription"
        Me.TravellerDescription.HeaderText = "Traveller Description"
        Me.TravellerDescription.MinimumWidth = 8
        Me.TravellerDescription.Name = "TravellerDescription"
        Me.TravellerDescription.Width = 150
        '
        'TravellerSequenceNo
        '
        Me.TravellerSequenceNo.DataPropertyName = "TravellerSequenceNo"
        Me.TravellerSequenceNo.HeaderText = "Traveller Sequence No"
        Me.TravellerSequenceNo.MinimumWidth = 8
        Me.TravellerSequenceNo.Name = "TravellerSequenceNo"
        Me.TravellerSequenceNo.Width = 150
        '
        'TravellerRemark
        '
        Me.TravellerRemark.DataPropertyName = "TravellerRemark"
        Me.TravellerRemark.HeaderText = "Traveller Remark"
        Me.TravellerRemark.MinimumWidth = 8
        Me.TravellerRemark.Name = "TravellerRemark"
        Me.TravellerRemark.Width = 70
        '
        'CTQs
        '
        Me.CTQs.DataPropertyName = "CTQs"
        Me.CTQs.HeaderText = "CTQs"
        Me.CTQs.MinimumWidth = 8
        Me.CTQs.Name = "CTQs"
        Me.CTQs.Width = 200
        '
        'SICDocumentNo
        '
        Me.SICDocumentNo.DataPropertyName = "SICDocumentNo"
        Me.SICDocumentNo.HeaderText = "SIC Document No"
        Me.SICDocumentNo.MinimumWidth = 8
        Me.SICDocumentNo.Name = "SICDocumentNo"
        Me.SICDocumentNo.Width = 150
        '
        'RejectionFlowSequenceNumbers
        '
        Me.RejectionFlowSequenceNumbers.DataPropertyName = "RejectionFlowSequenceNumbers"
        Me.RejectionFlowSequenceNumbers.HeaderText = "RejectionFlowSequenceNumbers"
        Me.RejectionFlowSequenceNumbers.MinimumWidth = 8
        Me.RejectionFlowSequenceNumbers.Name = "RejectionFlowSequenceNumbers"
        Me.RejectionFlowSequenceNumbers.Width = 150
        '
        'OperationName_Locked
        '
        Me.OperationName_Locked.DataPropertyName = "OperationName_Locked"
        Me.OperationName_Locked.DataSource = Me.OperationMasterListBindingSource
        Me.OperationName_Locked.DisplayMember = "OperationName"
        Me.OperationName_Locked.HeaderText = "OperationName_Locked"
        Me.OperationName_Locked.MinimumWidth = 8
        Me.OperationName_Locked.Name = "OperationName_Locked"
        Me.OperationName_Locked.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.OperationName_Locked.ValueMember = "OperationName"
        Me.OperationName_Locked.Visible = False
        Me.OperationName_Locked.Width = 210
        '
        'LockedHours
        '
        Me.LockedHours.DataPropertyName = "LockedHours"
        Me.LockedHours.HeaderText = "LockedHours"
        Me.LockedHours.MinimumWidth = 8
        Me.LockedHours.Name = "LockedHours"
        Me.LockedHours.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.LockedHours.Visible = False
        Me.LockedHours.Width = 150
        '
        'LockedOperations
        '
        Me.LockedOperations.DataPropertyName = "LockedOperations"
        Me.LockedOperations.DataSource = Me.OperationMasterListBindingSource
        Me.LockedOperations.DisplayMember = "OperationName"
        Me.LockedOperations.HeaderText = "LockedOperations"
        Me.LockedOperations.MinimumWidth = 8
        Me.LockedOperations.Name = "LockedOperations"
        Me.LockedOperations.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.LockedOperations.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.LockedOperations.Width = 150
        '
        'HoursLocked
        '
        Me.HoursLocked.DataPropertyName = "HoursLocked"
        Me.HoursLocked.HeaderText = "LockedHours"
        Me.HoursLocked.MinimumWidth = 8
        Me.HoursLocked.Name = "HoursLocked"
        Me.HoursLocked.Width = 150
        '
        'UpdatedBy
        '
        Me.UpdatedBy.DataPropertyName = "UpdatedBy"
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.UpdatedBy.DefaultCellStyle = DataGridViewCellStyle4
        Me.UpdatedBy.HeaderText = "Updated By"
        Me.UpdatedBy.MinimumWidth = 8
        Me.UpdatedBy.Name = "UpdatedBy"
        Me.UpdatedBy.ReadOnly = True
        Me.UpdatedBy.Width = 50
        '
        'UpdatedDate
        '
        Me.UpdatedDate.DataPropertyName = "UpdatedDate"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.UpdatedDate.DefaultCellStyle = DataGridViewCellStyle5
        Me.UpdatedDate.HeaderText = "Updated Date"
        Me.UpdatedDate.MinimumWidth = 8
        Me.UpdatedDate.Name = "UpdatedDate"
        Me.UpdatedDate.ReadOnly = True
        Me.UpdatedDate.Width = 80
        '
        'OtherLinkItemsListBindingSource
        '
        Me.OtherLinkItemsListBindingSource.DataMember = "OtherLinkItemsList"
        Me.OtherLinkItemsListBindingSource.DataSource = Me.DataSetMaster
        '
        'MachinesListBindingSource
        '
        Me.MachinesListBindingSource.DataMember = "MachinesList"
        Me.MachinesListBindingSource.DataSource = Me.DataSetMaster
        '
        'btnAddNew
        '
        Me.btnAddNew.Location = New System.Drawing.Point(276, 2)
        Me.btnAddNew.Name = "btnAddNew"
        Me.btnAddNew.Size = New System.Drawing.Size(75, 23)
        Me.btnAddNew.TabIndex = 10
        Me.btnAddNew.Text = "&Add New"
        Me.btnAddNew.UseVisualStyleBackColor = True
        '
        'opLabel
        '
        Me.opLabel.AutoSize = True
        Me.opLabel.ForeColor = System.Drawing.Color.Red
        Me.opLabel.Location = New System.Drawing.Point(630, 345)
        Me.opLabel.Name = "opLabel"
        Me.opLabel.Size = New System.Drawing.Size(84, 13)
        Me.opLabel.TabIndex = 44
        Me.opLabel.Text = "Operation Name"
        '
        'ProductsTableAdapter
        '
        Me.ProductsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.FeedersTableAdapter = Nothing
        Me.TableAdapterManager.FGsTableAdapter = Nothing
        Me.TableAdapterManager.FQACheckListMasterTableAdapter = Nothing
        Me.TableAdapterManager.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager.LoginRolesMasterListTableAdapter = Nothing
        Me.TableAdapterManager.MachinesTableAdapter = Nothing
        Me.TableAdapterManager.MasterListTableAdapter = Nothing
        Me.TableAdapterManager.MeasureUnitsForCompMasterTableAdapter = Nothing
        Me.TableAdapterManager.OperationActivityTableAdapter = Nothing
        Me.TableAdapterManager.OperationCycleTimeTableAdapter = Nothing
        Me.TableAdapterManager.OperationMachinesTableAdapter = Nothing
        Me.TableAdapterManager.OperationMasterListTableAdapter = Nothing
        Me.TableAdapterManager.OperationPalletConfigTableAdapter = Nothing
        Me.TableAdapterManager.OperationSICTableAdapter = Nothing
        Me.TableAdapterManager.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherLinkItemsListTableAdapter = Nothing
        Me.TableAdapterManager.ParametersMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProductBomTableAdapter = Nothing
        Me.TableAdapterManager.ProductDateCodePatternsTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductLabelsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsTableAdapter = Me.ProductsTableAdapter
        Me.TableAdapterManager.ProductTypeListTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsListTableAdapter = Nothing
        Me.TableAdapterManager.SkillLevelsTableAdapter = Nothing
        Me.TableAdapterManager.SkillMatrixProjectListTableAdapter = Nothing
        Me.TableAdapterManager.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager.StagesTableAdapter = Nothing
        Me.TableAdapterManager.Tbl_CTMasterPlanTableAdapter = Nothing
        Me.TableAdapterManager.Tbl_StageLabelVariablesTableAdapter = Nothing
        Me.TableAdapterManager.TblBlockedSerialnosForPreBakeTableAdapter = Nothing
        Me.TableAdapterManager.TblConcessionSerialNumberBlockTableAdapter = Nothing
        Me.TableAdapterManager.TblProductConsumablesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'OperationTableAdapter
        '
        Me.OperationTableAdapter.ClearBeforeFill = True
        '
        'ProductionCellComboBox
        '
        Me.ProductionCellComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.ProductsBindingSource, "ProductionCell", True))
        Me.ProductionCellComboBox.DataSource = Me.ProductionCellsListBindingSource
        Me.ProductionCellComboBox.DisplayMember = "ProductionCellName"
        Me.ProductionCellComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ProductionCellComboBox.FormattingEnabled = True
        Me.ProductionCellComboBox.Location = New System.Drawing.Point(131, 86)
        Me.ProductionCellComboBox.Name = "ProductionCellComboBox"
        Me.ProductionCellComboBox.Size = New System.Drawing.Size(142, 21)
        Me.ProductionCellComboBox.TabIndex = 40
        Me.ProductionCellComboBox.ValueMember = "ProductionCellName"
        '
        'ProductionCellsListBindingSource
        '
        Me.ProductionCellsListBindingSource.DataMember = "ProductionCellsList"
        Me.ProductionCellsListBindingSource.DataSource = Me.DataSetMaster
        '
        'ProjectComboBox
        '
        Me.ProjectComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.ProductsBindingSource, "Project", True))
        Me.ProjectComboBox.DataSource = Me.ProjectsListBindingSource
        Me.ProjectComboBox.DisplayMember = "ProjectNames"
        Me.ProjectComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ProjectComboBox.FormattingEnabled = True
        Me.ProjectComboBox.Location = New System.Drawing.Point(131, 113)
        Me.ProjectComboBox.Name = "ProjectComboBox"
        Me.ProjectComboBox.Size = New System.Drawing.Size(142, 21)
        Me.ProjectComboBox.TabIndex = 50
        Me.ProjectComboBox.ValueMember = "ProjectNames"
        '
        'ProjectsListBindingSource
        '
        Me.ProjectsListBindingSource.DataMember = "ProjectsList"
        Me.ProjectsListBindingSource.DataSource = Me.DataSetMaster
        '
        'ProductionCellsListTableAdapter
        '
        Me.ProductionCellsListTableAdapter.ClearBeforeFill = True
        '
        'ProjectsListTableAdapter
        '
        Me.ProjectsListTableAdapter.ClearBeforeFill = True
        '
        'MachinesListTableAdapter
        '
        Me.MachinesListTableAdapter.ClearBeforeFill = True
        '
        'ProductTypeComboBox
        '
        Me.ProductTypeComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.ProductsBindingSource, "ProductType", True))
        Me.ProductTypeComboBox.DataSource = Me.ProductTypeListBindingSource
        Me.ProductTypeComboBox.DisplayMember = "ProductTypes"
        Me.ProductTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ProductTypeComboBox.FormattingEnabled = True
        Me.ProductTypeComboBox.Location = New System.Drawing.Point(131, 59)
        Me.ProductTypeComboBox.Name = "ProductTypeComboBox"
        Me.ProductTypeComboBox.Size = New System.Drawing.Size(108, 21)
        Me.ProductTypeComboBox.TabIndex = 35
        Me.ProductTypeComboBox.ValueMember = "ProductTypes"
        '
        'ProductTypeListBindingSource
        '
        Me.ProductTypeListBindingSource.DataMember = "ProductTypeList"
        Me.ProductTypeListBindingSource.DataSource = Me.DataSetMaster
        '
        'ProductTypeListTableAdapter
        '
        Me.ProductTypeListTableAdapter.ClearBeforeFill = True
        '
        'BomRevNoTextBox
        '
        Me.BomRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "BomRevNo", True))
        Me.BomRevNoTextBox.Location = New System.Drawing.Point(132, 137)
        Me.BomRevNoTextBox.Name = "BomRevNoTextBox"
        Me.BomRevNoTextBox.Size = New System.Drawing.Size(63, 20)
        Me.BomRevNoTextBox.TabIndex = 60
        '
        'AssemblyDrawingRevNoTextBox
        '
        Me.AssemblyDrawingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "AssemblyDrawingRevNo", True))
        Me.AssemblyDrawingRevNoTextBox.Location = New System.Drawing.Point(132, 163)
        Me.AssemblyDrawingRevNoTextBox.Name = "AssemblyDrawingRevNoTextBox"
        Me.AssemblyDrawingRevNoTextBox.Size = New System.Drawing.Size(63, 20)
        Me.AssemblyDrawingRevNoTextBox.TabIndex = 70
        '
        'RoutingRevNoTextBox
        '
        Me.RoutingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "CustomerBomRev", True))
        Me.RoutingRevNoTextBox.Location = New System.Drawing.Point(132, 189)
        Me.RoutingRevNoTextBox.Name = "RoutingRevNoTextBox"
        Me.RoutingRevNoTextBox.Size = New System.Drawing.Size(63, 20)
        Me.RoutingRevNoTextBox.TabIndex = 80
        '
        'SerialNoFormatTextBox
        '
        Me.SerialNoFormatTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "SerialNoFormat", True))
        Me.SerialNoFormatTextBox.Location = New System.Drawing.Point(13, 371)
        Me.SerialNoFormatTextBox.Name = "SerialNoFormatTextBox"
        Me.SerialNoFormatTextBox.Size = New System.Drawing.Size(260, 20)
        Me.SerialNoFormatTextBox.TabIndex = 90
        Me.ToolTip1.SetToolTip(Me.SerialNoFormatTextBox, resources.GetString("SerialNoFormatTextBox.ToolTip"))
        '
        'ProductDateCodePatternsBindingSource
        '
        Me.ProductDateCodePatternsBindingSource.DataMember = "FK_ProductDateCodePatterns_Products"
        Me.ProductDateCodePatternsBindingSource.DataSource = Me.ProductsBindingSource
        '
        'ProductDateCodePatternsTableAdapter
        '
        Me.ProductDateCodePatternsTableAdapter.ClearBeforeFill = True
        '
        'ProductDateCodePatternsDataGridView
        '
        Me.ProductDateCodePatternsDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProductDateCodePatternsDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.ProductDateCodePatternsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProductDateCodePatternsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DateCodePattern, Me.DateCode, Me.ConvertToStr})
        Me.ProductDateCodePatternsDataGridView.DataSource = Me.ProductDateCodePatternsBindingSource
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ProductDateCodePatternsDataGridView.DefaultCellStyle = DataGridViewCellStyle12
        Me.ProductDateCodePatternsDataGridView.Location = New System.Drawing.Point(414, 384)
        Me.ProductDateCodePatternsDataGridView.Name = "ProductDateCodePatternsDataGridView"
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProductDateCodePatternsDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle13
        Me.ProductDateCodePatternsDataGridView.RowHeadersWidth = 25
        Me.ProductDateCodePatternsDataGridView.Size = New System.Drawing.Size(199, 248)
        Me.ProductDateCodePatternsDataGridView.TabIndex = 303
        Me.ProductDateCodePatternsDataGridView.TabStop = False
        '
        'DateCodePattern
        '
        Me.DateCodePattern.DataPropertyName = "DateCodePattern"
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DateCodePattern.DefaultCellStyle = DataGridViewCellStyle9
        Me.DateCodePattern.HeaderText = "Pattern"
        Me.DateCodePattern.MinimumWidth = 8
        Me.DateCodePattern.Name = "DateCodePattern"
        Me.DateCodePattern.Width = 50
        '
        'DateCode
        '
        Me.DateCode.DataPropertyName = "DateCode"
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DateCode.DefaultCellStyle = DataGridViewCellStyle10
        Me.DateCode.HeaderText = "Number"
        Me.DateCode.MinimumWidth = 8
        Me.DateCode.Name = "DateCode"
        Me.DateCode.Width = 50
        '
        'ConvertToStr
        '
        Me.ConvertToStr.DataPropertyName = "ConvertToStr"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.ConvertToStr.DefaultCellStyle = DataGridViewCellStyle11
        Me.ConvertToStr.HeaderText = "Convert to"
        Me.ConvertToStr.MinimumWidth = 8
        Me.ConvertToStr.Name = "ConvertToStr"
        Me.ConvertToStr.Width = 50
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(411, 359)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(163, 13)
        Me.Label1.TabIndex = 304
        Me.Label1.Text = "Serial number date code patterns"
        '
        'OperationSubAssembliesDataGridView
        '
        Me.OperationSubAssembliesDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationSubAssembliesDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle14
        Me.OperationSubAssembliesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationSubAssembliesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SubAssemblyProductCode, Me.SubAssemblyPattern})
        Me.OperationSubAssembliesDataGridView.DataSource = Me.OperationSubAssembliesBindingSource
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.OperationSubAssembliesDataGridView.DefaultCellStyle = DataGridViewCellStyle15
        Me.OperationSubAssembliesDataGridView.Location = New System.Drawing.Point(6, 82)
        Me.OperationSubAssembliesDataGridView.Name = "OperationSubAssembliesDataGridView"
        Me.OperationSubAssembliesDataGridView.ReadOnly = True
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationSubAssembliesDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle16
        Me.OperationSubAssembliesDataGridView.RowHeadersWidth = 62
        Me.OperationSubAssembliesDataGridView.Size = New System.Drawing.Size(382, 153)
        Me.OperationSubAssembliesDataGridView.TabIndex = 0
        '
        'SubAssemblyProductCode
        '
        Me.SubAssemblyProductCode.DataPropertyName = "SubAssemblyProductCode"
        Me.SubAssemblyProductCode.HeaderText = "Sub Assembly Product Code"
        Me.SubAssemblyProductCode.MinimumWidth = 8
        Me.SubAssemblyProductCode.Name = "SubAssemblyProductCode"
        Me.SubAssemblyProductCode.ReadOnly = True
        Me.SubAssemblyProductCode.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SubAssemblyProductCode.Width = 200
        '
        'SubAssemblyPattern
        '
        Me.SubAssemblyPattern.DataPropertyName = "SubAssemblyPattern"
        Me.SubAssemblyPattern.HeaderText = "Pattern"
        Me.SubAssemblyPattern.MinimumWidth = 8
        Me.SubAssemblyPattern.Name = "SubAssemblyPattern"
        Me.SubAssemblyPattern.ReadOnly = True
        Me.SubAssemblyPattern.Width = 150
        '
        'OperationSubAssembliesBindingSource
        '
        Me.OperationSubAssembliesBindingSource.DataMember = "FK_OperationSubAssemblies_Operation"
        Me.OperationSubAssembliesBindingSource.DataSource = Me.OperationBindingSource
        '
        'ProductCodesListBindingSource
        '
        Me.ProductCodesListBindingSource.DataMember = "ProductCodesList"
        Me.ProductCodesListBindingSource.DataSource = Me.DataSetMaster
        '
        'OperationSubAssembliesTableAdapter
        '
        Me.OperationSubAssembliesTableAdapter.ClearBeforeFill = True
        '
        'ProductCodesListTableAdapter
        '
        Me.ProductCodesListTableAdapter.ClearBeforeFill = True
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 20000
        Me.ToolTip1.InitialDelay = 200
        Me.ToolTip1.ReshowDelay = 100
        '
        'txtOtherSaPattern
        '
        Me.txtOtherSaPattern.Location = New System.Drawing.Point(270, 46)
        Me.txtOtherSaPattern.Name = "txtOtherSaPattern"
        Me.txtOtherSaPattern.Size = New System.Drawing.Size(93, 20)
        Me.txtOtherSaPattern.TabIndex = 319
        Me.ToolTip1.SetToolTip(Me.txtOtherSaPattern, "A – Only Alphabets" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "9 - Only Numeric" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "X - Any Alpha Numeric" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "NA - Not Applicable " &
        "(No pattern restriction)" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[ ] - Fixed text should be enclosed within square brac" &
        "kets")
        '
        'txtSlNbExampleStr
        '
        Me.txtSlNbExampleStr.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtSlNbExampleStr.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSlNbExampleStr.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtSlNbExampleStr.Location = New System.Drawing.Point(65, 397)
        Me.txtSlNbExampleStr.Name = "txtSlNbExampleStr"
        Me.txtSlNbExampleStr.ReadOnly = True
        Me.txtSlNbExampleStr.Size = New System.Drawing.Size(207, 20)
        Me.txtSlNbExampleStr.TabIndex = 307
        Me.txtSlNbExampleStr.TabStop = False
        '
        'OperationMasterListTableAdapter
        '
        Me.OperationMasterListTableAdapter.ClearBeforeFill = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.TextBox4)
        Me.Panel1.Controls.Add(Label24)
        Me.Panel1.Controls.Add(Me.cmbIsAlphaNumeric)
        Me.Panel1.Controls.Add(Me.TxtSQP)
        Me.Panel1.Controls.Add(Label14)
        Me.Panel1.Controls.Add(ELRevisionLabel)
        Me.Panel1.Controls.Add(ChemestryLabel1)
        Me.Panel1.Controls.Add(Me.ELRevisionTextBox)
        Me.Panel1.Controls.Add(Me.ChemestryComboBox)
        Me.Panel1.Controls.Add(DoNotResetSerialNbLabel)
        Me.Panel1.Controls.Add(Me.DoNotResetSerialNbCheckBox)
        Me.Panel1.Controls.Add(ProductRevisionLabel)
        Me.Panel1.Controls.Add(Me.ProductRevisionTextBox)
        Me.Panel1.Controls.Add(NoOfBoardsPerPanelLabel)
        Me.Panel1.Controls.Add(Me.NoOfBoardsPerPanelTextBox)
        Me.Panel1.Controls.Add(Me.ProductCodeTextBox)
        Me.Panel1.Controls.Add(Label2)
        Me.Panel1.Controls.Add(Me.ProductDescriptionTextBox)
        Me.Panel1.Controls.Add(Me.txtSlNbExampleStr)
        Me.Panel1.Controls.Add(ProductDescriptionLabel)
        Me.Panel1.Controls.Add(ProductCodeLabel)
        Me.Panel1.Controls.Add(Me.ProductionCellComboBox)
        Me.Panel1.Controls.Add(ProductionCellLabel1)
        Me.Panel1.Controls.Add(Me.ProjectComboBox)
        Me.Panel1.Controls.Add(ProjectLabel)
        Me.Panel1.Controls.Add(SerialNoFormatLabel)
        Me.Panel1.Controls.Add(Me.ProductTypeComboBox)
        Me.Panel1.Controls.Add(Me.SerialNoFormatTextBox)
        Me.Panel1.Controls.Add(ProductTypeLabel)
        Me.Panel1.Controls.Add(RoutingRevNoLabel)
        Me.Panel1.Controls.Add(Me.BomRevNoTextBox)
        Me.Panel1.Controls.Add(Me.RoutingRevNoTextBox)
        Me.Panel1.Controls.Add(BomRevNoLabel)
        Me.Panel1.Controls.Add(AssemblyDrawingRevNoLabel)
        Me.Panel1.Controls.Add(Me.AssemblyDrawingRevNoTextBox)
        Me.Panel1.Location = New System.Drawing.Point(22, 30)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(297, 445)
        Me.Panel1.TabIndex = 15
        '
        'TextBox4
        '
        Me.TextBox4.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "RoutingRevNo", True))
        Me.TextBox4.Location = New System.Drawing.Point(131, 261)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(141, 20)
        Me.TextBox4.TabIndex = 314
        '
        'cmbIsAlphaNumeric
        '
        Me.cmbIsAlphaNumeric.AutoSize = True
        Me.cmbIsAlphaNumeric.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.ProductsBindingSource, "AlphaNumericSerialNbs", True))
        Me.cmbIsAlphaNumeric.Location = New System.Drawing.Point(11, 425)
        Me.cmbIsAlphaNumeric.Name = "cmbIsAlphaNumeric"
        Me.cmbIsAlphaNumeric.Size = New System.Drawing.Size(206, 17)
        Me.cmbIsAlphaNumeric.TabIndex = 312
        Me.cmbIsAlphaNumeric.Text = "Use Alpha Numeric Numbers In Sl No."
        Me.cmbIsAlphaNumeric.UseVisualStyleBackColor = True
        '
        'TxtSQP
        '
        Me.TxtSQP.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "StandardPackQuantity", True))
        Me.TxtSQP.Location = New System.Drawing.Point(221, 286)
        Me.TxtSQP.Name = "TxtSQP"
        Me.TxtSQP.Size = New System.Drawing.Size(52, 20)
        Me.TxtSQP.TabIndex = 311
        '
        'ELRevisionTextBox
        '
        Me.ELRevisionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ELRevision", True))
        Me.ELRevisionTextBox.Location = New System.Drawing.Point(130, 212)
        Me.ELRevisionTextBox.Name = "ELRevisionTextBox"
        Me.ELRevisionTextBox.Size = New System.Drawing.Size(63, 20)
        Me.ELRevisionTextBox.TabIndex = 9
        '
        'ChemestryComboBox
        '
        Me.ChemestryComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "Chemestry", True))
        Me.ChemestryComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChemestryComboBox.FormattingEnabled = True
        Me.ChemestryComboBox.Items.AddRange(New Object() {"Leaded Clean", "Lead Free Clean", "Leaded No Clean", "Lead Free No Clean", "NA"})
        Me.ChemestryComboBox.Location = New System.Drawing.Point(132, 334)
        Me.ChemestryComboBox.Name = "ChemestryComboBox"
        Me.ChemestryComboBox.Size = New System.Drawing.Size(142, 21)
        Me.ChemestryComboBox.TabIndex = 3
        '
        'DoNotResetSerialNbCheckBox
        '
        Me.DoNotResetSerialNbCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.ProductsBindingSource, "DoNotResetSerialNb", True))
        Me.DoNotResetSerialNbCheckBox.Location = New System.Drawing.Point(132, 307)
        Me.DoNotResetSerialNbCheckBox.Name = "DoNotResetSerialNbCheckBox"
        Me.DoNotResetSerialNbCheckBox.Size = New System.Drawing.Size(45, 24)
        Me.DoNotResetSerialNbCheckBox.TabIndex = 309
        Me.DoNotResetSerialNbCheckBox.UseVisualStyleBackColor = True
        '
        'ProductRevisionTextBox
        '
        Me.ProductRevisionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ProductRevision", True))
        Me.ProductRevisionTextBox.Location = New System.Drawing.Point(131, 236)
        Me.ProductRevisionTextBox.Name = "ProductRevisionTextBox"
        Me.ProductRevisionTextBox.Size = New System.Drawing.Size(141, 20)
        Me.ProductRevisionTextBox.TabIndex = 82
        '
        'NoOfBoardsPerPanelTextBox
        '
        Me.NoOfBoardsPerPanelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "NoOfBoardsPerPanel", True))
        Me.NoOfBoardsPerPanelTextBox.Location = New System.Drawing.Point(132, 286)
        Me.NoOfBoardsPerPanelTextBox.Name = "NoOfBoardsPerPanelTextBox"
        Me.NoOfBoardsPerPanelTextBox.Size = New System.Drawing.Size(45, 20)
        Me.NoOfBoardsPerPanelTextBox.TabIndex = 85
        '
        'txtProjectFilter
        '
        Me.txtProjectFilter.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtProjectFilter.Location = New System.Drawing.Point(316, 143)
        Me.txtProjectFilter.Name = "txtProjectFilter"
        Me.txtProjectFilter.Size = New System.Drawing.Size(90, 20)
        Me.txtProjectFilter.TabIndex = 311
        Me.txtProjectFilter.TabStop = False
        '
        'txtPrdDescFilter
        '
        Me.txtPrdDescFilter.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtPrdDescFilter.Location = New System.Drawing.Point(315, 63)
        Me.txtPrdDescFilter.Name = "txtPrdDescFilter"
        Me.txtPrdDescFilter.Size = New System.Drawing.Size(90, 20)
        Me.txtPrdDescFilter.TabIndex = 310
        Me.txtPrdDescFilter.TabStop = False
        '
        'txtPrdCodeFilter
        '
        Me.txtPrdCodeFilter.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtPrdCodeFilter.Location = New System.Drawing.Point(316, 37)
        Me.txtPrdCodeFilter.Name = "txtPrdCodeFilter"
        Me.txtPrdCodeFilter.Size = New System.Drawing.Size(89, 20)
        Me.txtPrdCodeFilter.TabIndex = 309
        Me.txtPrdCodeFilter.TabStop = False
        '
        'UpdatedByTextBox
        '
        Me.UpdatedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "UpdatedBy", True))
        Me.UpdatedByTextBox.Location = New System.Drawing.Point(16, 39)
        Me.UpdatedByTextBox.Name = "UpdatedByTextBox"
        Me.UpdatedByTextBox.ReadOnly = True
        Me.UpdatedByTextBox.Size = New System.Drawing.Size(155, 20)
        Me.UpdatedByTextBox.TabIndex = 307
        '
        'ApprovedByTextBox
        '
        Me.ApprovedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ApprovedBy", True))
        Me.ApprovedByTextBox.Location = New System.Drawing.Point(18, 91)
        Me.ApprovedByTextBox.Name = "ApprovedByTextBox"
        Me.ApprovedByTextBox.ReadOnly = True
        Me.ApprovedByTextBox.Size = New System.Drawing.Size(198, 20)
        Me.ApprovedByTextBox.TabIndex = 308
        '
        'btnEditProduct
        '
        Me.btnEditProduct.Location = New System.Drawing.Point(187, 37)
        Me.btnEditProduct.Name = "btnEditProduct"
        Me.btnEditProduct.Size = New System.Drawing.Size(88, 23)
        Me.btnEditProduct.TabIndex = 310
        Me.btnEditProduct.Text = "&Edit Product"
        Me.btnEditProduct.UseVisualStyleBackColor = True
        '
        'btnProductBom
        '
        Me.btnProductBom.Location = New System.Drawing.Point(414, 322)
        Me.btnProductBom.Name = "btnProductBom"
        Me.btnProductBom.Size = New System.Drawing.Size(81, 23)
        Me.btnProductBom.TabIndex = 312
        Me.btnProductBom.Text = "&BOM"
        Me.btnProductBom.UseVisualStyleBackColor = True
        '
        'cmbPrdCodeList
        '
        Me.cmbPrdCodeList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbPrdCodeList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbPrdCodeList.DataSource = Me.ProductCodesListBindingSource
        Me.cmbPrdCodeList.DisplayMember = "ProductCode"
        Me.cmbPrdCodeList.FormattingEnabled = True
        Me.cmbPrdCodeList.Location = New System.Drawing.Point(90, 12)
        Me.cmbPrdCodeList.Name = "cmbPrdCodeList"
        Me.cmbPrdCodeList.Size = New System.Drawing.Size(252, 21)
        Me.cmbPrdCodeList.TabIndex = 313
        Me.cmbPrdCodeList.ValueMember = "ProductCode"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 13)
        Me.Label3.TabIndex = 314
        Me.Label3.Text = "Sub Assembly:"
        '
        'btnAddPrdCode
        '
        Me.btnAddPrdCode.Location = New System.Drawing.Point(348, 10)
        Me.btnAddPrdCode.Name = "btnAddPrdCode"
        Me.btnAddPrdCode.Size = New System.Drawing.Size(45, 23)
        Me.btnAddPrdCode.TabIndex = 315
        Me.btnAddPrdCode.Text = "Add"
        Me.btnAddPrdCode.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 49)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(41, 13)
        Me.Label4.TabIndex = 316
        Me.Label4.Text = "Others:"
        '
        'cmbOtherSA
        '
        Me.cmbOtherSA.DataSource = Me.OtherLinkItemsListBindingSource
        Me.cmbOtherSA.DisplayMember = "OtherLinkingItemsList"
        Me.cmbOtherSA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbOtherSA.FormattingEnabled = True
        Me.cmbOtherSA.Location = New System.Drawing.Point(47, 46)
        Me.cmbOtherSA.Name = "cmbOtherSA"
        Me.cmbOtherSA.Size = New System.Drawing.Size(148, 21)
        Me.cmbOtherSA.TabIndex = 317
        Me.cmbOtherSA.ValueMember = "OtherLinkingItemsList"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(201, 53)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(44, 13)
        Me.Label5.TabIndex = 318
        Me.Label5.Text = "Pattern:"
        '
        'btnAddOtherSA
        '
        Me.btnAddOtherSA.Location = New System.Drawing.Point(369, 44)
        Me.btnAddOtherSA.Name = "btnAddOtherSA"
        Me.btnAddOtherSA.Size = New System.Drawing.Size(45, 23)
        Me.btnAddOtherSA.TabIndex = 320
        Me.btnAddOtherSA.Text = "Add"
        Me.btnAddOtherSA.UseVisualStyleBackColor = True
        '
        'btnApprove
        '
        Me.btnApprove.Location = New System.Drawing.Point(222, 89)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(55, 23)
        Me.btnApprove.TabIndex = 322
        Me.btnApprove.Text = "Approve"
        Me.btnApprove.UseVisualStyleBackColor = True
        '
        'ProductLabelsBindingSource
        '
        Me.ProductLabelsBindingSource.DataMember = "FK_ProductLabels_Products"
        Me.ProductLabelsBindingSource.DataSource = Me.ProductsBindingSource
        '
        'ProductLabelsTableAdapter
        '
        Me.ProductLabelsTableAdapter.ClearBeforeFill = True
        '
        'OtherLinkItemsListTableAdapter
        '
        Me.OtherLinkItemsListTableAdapter.ClearBeforeFill = True
        '
        'ParametersMasterBindingSource
        '
        Me.ParametersMasterBindingSource.DataMember = "ParametersMaster"
        Me.ParametersMasterBindingSource.DataSource = Me.DataSetMaster
        '
        'TblProductConsumablesBindingSource
        '
        Me.TblProductConsumablesBindingSource.DataMember = "FK_TblProductConsumables_Products"
        Me.TblProductConsumablesBindingSource.DataSource = Me.ProductsBindingSource
        '
        'btnCreateStage
        '
        Me.btnCreateStage.Location = New System.Drawing.Point(872, 28)
        Me.btnCreateStage.Name = "btnCreateStage"
        Me.btnCreateStage.Size = New System.Drawing.Size(92, 23)
        Me.btnCreateStage.TabIndex = 325
        Me.btnCreateStage.Text = "Create Stage"
        Me.btnCreateStage.UseVisualStyleBackColor = True
        '
        'btnRemoveStage
        '
        Me.btnRemoveStage.ForeColor = System.Drawing.Color.Red
        Me.btnRemoveStage.Location = New System.Drawing.Point(1103, 25)
        Me.btnRemoveStage.Name = "btnRemoveStage"
        Me.btnRemoveStage.Size = New System.Drawing.Size(88, 23)
        Me.btnRemoveStage.TabIndex = 326
        Me.btnRemoveStage.Text = "Remove Stage"
        Me.btnRemoveStage.UseVisualStyleBackColor = True
        '
        'TabControl2
        '
        Me.TabControl2.Controls.Add(Me.TabPage5)
        Me.TabControl2.Controls.Add(Me.TabPage4)
        Me.TabControl2.Controls.Add(Me.TabPage10)
        Me.TabControl2.Location = New System.Drawing.Point(619, 363)
        Me.TabControl2.Name = "TabControl2"
        Me.TabControl2.SelectedIndex = 0
        Me.TabControl2.Size = New System.Drawing.Size(482, 273)
        Me.TabControl2.TabIndex = 327
        '
        'TabPage5
        '
        Me.TabPage5.AutoScroll = True
        Me.TabPage5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TabPage5.Controls.Add(Me.Label6)
        Me.TabPage5.Controls.Add(Me.OperationSICDataGridView)
        Me.TabPage5.Location = New System.Drawing.Point(4, 22)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(474, 247)
        Me.TabPage5.TabIndex = 1
        Me.TabPage5.Text = "SIC"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(230, 222)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(222, 13)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Double click on SIC Link cell to select SIC file"
        '
        'OperationSICDataGridView
        '
        Me.OperationSICDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationSICDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle17
        Me.OperationSICDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationSICDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.SIC_Link})
        Me.OperationSICDataGridView.DataSource = Me.OperationSICBindingSource
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.OperationSICDataGridView.DefaultCellStyle = DataGridViewCellStyle18
        Me.OperationSICDataGridView.Location = New System.Drawing.Point(6, 11)
        Me.OperationSICDataGridView.Name = "OperationSICDataGridView"
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OperationSICDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle19
        Me.OperationSICDataGridView.RowHeadersWidth = 25
        Me.OperationSICDataGridView.Size = New System.Drawing.Size(446, 208)
        Me.OperationSICDataGridView.TabIndex = 0
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "SIC_Seq_No"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Seq No."
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 50
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "SIC_Name"
        Me.DataGridViewTextBoxColumn5.HeaderText = "SIC Name"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Width = 150
        '
        'SIC_Link
        '
        Me.SIC_Link.DataPropertyName = "SIC_Link"
        Me.SIC_Link.HeaderText = "SIC Link"
        Me.SIC_Link.MinimumWidth = 8
        Me.SIC_Link.Name = "SIC_Link"
        Me.SIC_Link.ReadOnly = True
        Me.SIC_Link.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SIC_Link.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SIC_Link.Width = 200
        '
        'OperationSICBindingSource
        '
        Me.OperationSICBindingSource.DataMember = "FK_OperationSIC_Operation"
        Me.OperationSICBindingSource.DataSource = Me.OperationBindingSource
        '
        'TabPage4
        '
        Me.TabPage4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TabPage4.Controls.Add(Me.GenerateBtn)
        Me.TabPage4.Controls.Add(Me.cmbDataKeys)
        Me.TabPage4.Controls.Add(Me.OperationSubAssembliesDataGridView)
        Me.TabPage4.Controls.Add(Me.cmbPrdCodeList)
        Me.TabPage4.Controls.Add(Me.btnAddOtherSA)
        Me.TabPage4.Controls.Add(Me.Label4)
        Me.TabPage4.Controls.Add(Me.txtOtherSaPattern)
        Me.TabPage4.Controls.Add(Me.cmbOtherSA)
        Me.TabPage4.Controls.Add(Me.Label3)
        Me.TabPage4.Controls.Add(Me.btnAddPrdCode)
        Me.TabPage4.Controls.Add(Me.Label5)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(474, 247)
        Me.TabPage4.TabIndex = 0
        Me.TabPage4.Text = "Sub Assembly"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'GenerateBtn
        '
        Me.GenerateBtn.Location = New System.Drawing.Point(394, 87)
        Me.GenerateBtn.Name = "GenerateBtn"
        Me.GenerateBtn.Size = New System.Drawing.Size(72, 23)
        Me.GenerateBtn.TabIndex = 331
        Me.GenerateBtn.Text = "Generate"
        Me.GenerateBtn.UseVisualStyleBackColor = True
        '
        'cmbDataKeys
        '
        Me.cmbDataKeys.FormattingEnabled = True
        Me.cmbDataKeys.Items.AddRange(New Object() {"P4LV;Green", "P4LV;Red", "P4LX;Green", "P4LX;Red", "P4LTB;Green", "P4LTB;Red", "O4CVA;White"})
        Me.cmbDataKeys.Location = New System.Drawing.Point(243, 46)
        Me.cmbDataKeys.Name = "cmbDataKeys"
        Me.cmbDataKeys.Size = New System.Drawing.Size(125, 21)
        Me.cmbDataKeys.TabIndex = 329
        '
        'TabPage10
        '
        Me.TabPage10.Controls.Add(Label18)
        Me.TabPage10.Controls.Add(Me.TxtCycleLimit)
        Me.TabPage10.Controls.Add(Label17)
        Me.TabPage10.Controls.Add(Me.TextBox2)
        Me.TabPage10.Controls.Add(Me.ComboBox1)
        Me.TabPage10.Controls.Add(Label15)
        Me.TabPage10.Controls.Add(Me.OrderOfScanTextBox)
        Me.TabPage10.Controls.Add(Me.BindingNavigator1)
        Me.TabPage10.Controls.Add(OperationIDLabel)
        Me.TabPage10.Controls.Add(Me.OperationIDTextBox)
        Me.TabPage10.Controls.Add(PalletCodeLabel)
        Me.TabPage10.Controls.Add(Me.PalletCodeTextBox)
        Me.TabPage10.Controls.Add(TypeOfPalletLabel)
        Me.TabPage10.Controls.Add(RemarksLabel1)
        Me.TabPage10.Controls.Add(Me.RemarksTextBox)
        Me.TabPage10.Controls.Add(UseForProductionLabel)
        Me.TabPage10.Controls.Add(Me.UseForProductionCheckBox)
        Me.TabPage10.Controls.Add(PalletIDLabel)
        Me.TabPage10.Controls.Add(Me.PalletIDTextBox)
        Me.TabPage10.Location = New System.Drawing.Point(4, 22)
        Me.TabPage10.Name = "TabPage10"
        Me.TabPage10.Size = New System.Drawing.Size(474, 247)
        Me.TabPage10.TabIndex = 2
        Me.TabPage10.Text = "Pallet Config."
        Me.TabPage10.UseVisualStyleBackColor = True
        '
        'TxtCycleLimit
        '
        Me.TxtCycleLimit.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "CycleLimit", True))
        Me.TxtCycleLimit.Location = New System.Drawing.Point(116, 96)
        Me.TxtCycleLimit.Name = "TxtCycleLimit"
        Me.TxtCycleLimit.Size = New System.Drawing.Size(46, 20)
        Me.TxtCycleLimit.TabIndex = 38
        '
        'OperationPalletConfigBindingSource
        '
        Me.OperationPalletConfigBindingSource.DataMember = "OperationPalletConfig"
        Me.OperationPalletConfigBindingSource.DataSource = Me.DataSetMaster
        '
        'TextBox2
        '
        Me.TextBox2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "Supplier", True))
        Me.TextBox2.Location = New System.Drawing.Point(116, 121)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(326, 20)
        Me.TextBox2.TabIndex = 36
        '
        'ComboBox1
        '
        Me.ComboBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "TypeOfPallet", True))
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"AOI PTH PALLET", "X RAY PALLET", "FPT -TOP PALLET", "FPT-BOT PALLET", "WAVE SODLERING TOP PALLET", "WAVE SODLERING BOT PALLET", "SELECTIVE SODLERING TOP PALLET", "SELECTIVE SODLERING BOT PALLET", "MACHINE DI WATER CLEANING PALLET", "PRESS FIT JIG", "STENCIL-TOP", "STENCIL-BOT", "SUPPORTING TEMPLATE-TOP", "SUPPORTING TEMPLATE-BOT", "MACHINE DEPAENLLING PALLET", "MANUAL SOLDERING JIG", "MECHANICAL SCREWING JIG", "CONFORMAL COATING PALLET- TOP SIDE", "CONFORMAL COATING PALLET- BOT SIDE", "CONFORMAL COATING PALLET CURING - TOP SIDE", "CONFORMAL COATING PALLET CURING - BOT SIDE", "OTHER’S"})
        Me.ComboBox1.Location = New System.Drawing.Point(116, 69)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(326, 21)
        Me.ComboBox1.TabIndex = 34
        '
        'OrderOfScanTextBox
        '
        Me.OrderOfScanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "OrderOfScan", True))
        Me.OrderOfScanTextBox.Location = New System.Drawing.Point(260, 95)
        Me.OrderOfScanTextBox.Name = "OrderOfScanTextBox"
        Me.OrderOfScanTextBox.Size = New System.Drawing.Size(46, 20)
        Me.OrderOfScanTextBox.TabIndex = 33
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.BindingNavigator1.BindingSource = Me.OperationPalletConfigBindingSource
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem1
        Me.BindingNavigator1.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.BindingNavigator1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem1, Me.BindingNavigatorMovePreviousItem1, Me.BindingNavigatorSeparator3, Me.BindingNavigatorPositionItem1, Me.BindingNavigatorCountItem1, Me.BindingNavigatorSeparator4, Me.BindingNavigatorMoveNextItem1, Me.BindingNavigatorMoveLastItem1, Me.BindingNavigatorSeparator5, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 0)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem1
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem1
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem1
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem1
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem1
        Me.BindingNavigator1.Size = New System.Drawing.Size(474, 31)
        Me.BindingNavigator1.TabIndex = 31
        Me.BindingNavigator1.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem1
        '
        Me.BindingNavigatorCountItem1.Name = "BindingNavigatorCountItem1"
        Me.BindingNavigatorCountItem1.Size = New System.Drawing.Size(35, 28)
        Me.BindingNavigatorCountItem1.Text = "of {0}"
        Me.BindingNavigatorCountItem1.ToolTipText = "Total number of items"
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
        'BindingNavigatorMoveFirstItem1
        '
        Me.BindingNavigatorMoveFirstItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem1.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem1.Name = "BindingNavigatorMoveFirstItem1"
        Me.BindingNavigatorMoveFirstItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem1.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveFirstItem1.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem1
        '
        Me.BindingNavigatorMovePreviousItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem1.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem1.Name = "BindingNavigatorMovePreviousItem1"
        Me.BindingNavigatorMovePreviousItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem1.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMovePreviousItem1.Text = "Move previous"
        '
        'BindingNavigatorSeparator3
        '
        Me.BindingNavigatorSeparator3.Name = "BindingNavigatorSeparator3"
        Me.BindingNavigatorSeparator3.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorPositionItem1
        '
        Me.BindingNavigatorPositionItem1.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem1.AutoSize = False
        Me.BindingNavigatorPositionItem1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem1.Name = "BindingNavigatorPositionItem1"
        Me.BindingNavigatorPositionItem1.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem1.Text = "0"
        Me.BindingNavigatorPositionItem1.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator4
        '
        Me.BindingNavigatorSeparator4.Name = "BindingNavigatorSeparator4"
        Me.BindingNavigatorSeparator4.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorMoveNextItem1
        '
        Me.BindingNavigatorMoveNextItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem1.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem1.Name = "BindingNavigatorMoveNextItem1"
        Me.BindingNavigatorMoveNextItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem1.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveNextItem1.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem1
        '
        Me.BindingNavigatorMoveLastItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem1.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem1.Name = "BindingNavigatorMoveLastItem1"
        Me.BindingNavigatorMoveLastItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem1.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveLastItem1.Text = "Move last"
        '
        'BindingNavigatorSeparator5
        '
        Me.BindingNavigatorSeparator5.Name = "BindingNavigatorSeparator5"
        Me.BindingNavigatorSeparator5.Size = New System.Drawing.Size(6, 31)
        '
        'OperationIDTextBox
        '
        Me.OperationIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "OperationID", True))
        Me.OperationIDTextBox.Location = New System.Drawing.Point(338, 4)
        Me.OperationIDTextBox.Name = "OperationIDTextBox"
        Me.OperationIDTextBox.Size = New System.Drawing.Size(104, 20)
        Me.OperationIDTextBox.TabIndex = 18
        '
        'PalletCodeTextBox
        '
        Me.PalletCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "PalletCode", True))
        Me.PalletCodeTextBox.Location = New System.Drawing.Point(116, 43)
        Me.PalletCodeTextBox.Name = "PalletCodeTextBox"
        Me.PalletCodeTextBox.Size = New System.Drawing.Size(326, 20)
        Me.PalletCodeTextBox.TabIndex = 20
        '
        'RemarksTextBox
        '
        Me.RemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "Remarks", True))
        Me.RemarksTextBox.Location = New System.Drawing.Point(116, 151)
        Me.RemarksTextBox.Multiline = True
        Me.RemarksTextBox.Name = "RemarksTextBox"
        Me.RemarksTextBox.Size = New System.Drawing.Size(326, 39)
        Me.RemarksTextBox.TabIndex = 26
        '
        'UseForProductionCheckBox
        '
        Me.UseForProductionCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.OperationPalletConfigBindingSource, "UseForProduction", True))
        Me.UseForProductionCheckBox.Location = New System.Drawing.Point(116, 196)
        Me.UseForProductionCheckBox.Name = "UseForProductionCheckBox"
        Me.UseForProductionCheckBox.Size = New System.Drawing.Size(19, 24)
        Me.UseForProductionCheckBox.TabIndex = 28
        Me.UseForProductionCheckBox.UseVisualStyleBackColor = True
        '
        'PalletIDTextBox
        '
        Me.PalletIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OperationPalletConfigBindingSource, "PalletID", True))
        Me.PalletIDTextBox.Location = New System.Drawing.Point(116, 222)
        Me.PalletIDTextBox.Name = "PalletIDTextBox"
        Me.PalletIDTextBox.Size = New System.Drawing.Size(104, 20)
        Me.PalletIDTextBox.TabIndex = 30
        Me.PalletIDTextBox.Visible = False
        '
        'OperationSICTableAdapter
        '
        Me.OperationSICTableAdapter.ClearBeforeFill = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'TblProductConsumablesTableAdapter
        '
        Me.TblProductConsumablesTableAdapter.ClearBeforeFill = True
        '
        'ParametersMasterTableAdapter
        '
        Me.ParametersMasterTableAdapter.ClearBeforeFill = True
        '
        'ButtonMacId
        '
        Me.ButtonMacId.Location = New System.Drawing.Point(518, 322)
        Me.ButtonMacId.Name = "ButtonMacId"
        Me.ButtonMacId.Size = New System.Drawing.Size(81, 23)
        Me.ButtonMacId.TabIndex = 328
        Me.ButtonMacId.Text = "&MAC ID"
        Me.ButtonMacId.UseVisualStyleBackColor = True
        '
        'TabPage7
        '
        Me.TabPage7.Controls.Add(XRayLocationsForPthLabel)
        Me.TabPage7.Controls.Add(Me.XRayLocationsForPthTextBox)
        Me.TabPage7.Controls.Add(Me.XRayLocationsForSmtTextBox)
        Me.TabPage7.Controls.Add(XRayLocationsForSmtLabel)
        Me.TabPage7.Location = New System.Drawing.Point(4, 22)
        Me.TabPage7.Name = "TabPage7"
        Me.TabPage7.Size = New System.Drawing.Size(377, 137)
        Me.TabPage7.TabIndex = 4
        Me.TabPage7.Text = "X-Ray Locations"
        Me.TabPage7.UseVisualStyleBackColor = True
        '
        'XRayLocationsForPthTextBox
        '
        Me.XRayLocationsForPthTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "XRayLocationsForPth", True))
        Me.XRayLocationsForPthTextBox.Location = New System.Drawing.Point(135, 77)
        Me.XRayLocationsForPthTextBox.Multiline = True
        Me.XRayLocationsForPthTextBox.Name = "XRayLocationsForPthTextBox"
        Me.XRayLocationsForPthTextBox.Size = New System.Drawing.Size(224, 53)
        Me.XRayLocationsForPthTextBox.TabIndex = 3
        '
        'XRayLocationsForSmtTextBox
        '
        Me.XRayLocationsForSmtTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "XRayLocationsForSmt", True))
        Me.XRayLocationsForSmtTextBox.Location = New System.Drawing.Point(136, 9)
        Me.XRayLocationsForSmtTextBox.Multiline = True
        Me.XRayLocationsForSmtTextBox.Name = "XRayLocationsForSmtTextBox"
        Me.XRayLocationsForSmtTextBox.Size = New System.Drawing.Size(224, 53)
        Me.XRayLocationsForSmtTextBox.TabIndex = 1
        '
        'TabPage6
        '
        Me.TabPage6.AutoScroll = True
        Me.TabPage6.Controls.Add(Me.TblProductConsumablesDataGridView)
        Me.TabPage6.Location = New System.Drawing.Point(4, 22)
        Me.TabPage6.Name = "TabPage6"
        Me.TabPage6.Size = New System.Drawing.Size(377, 137)
        Me.TabPage6.TabIndex = 3
        Me.TabPage6.Text = "Consumables"
        Me.TabPage6.UseVisualStyleBackColor = True
        '
        'TblProductConsumablesDataGridView
        '
        Me.TblProductConsumablesDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle20.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblProductConsumablesDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle20
        Me.TblProductConsumablesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblProductConsumablesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8})
        Me.TblProductConsumablesDataGridView.DataSource = Me.TblProductConsumablesBindingSource
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle21.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblProductConsumablesDataGridView.DefaultCellStyle = DataGridViewCellStyle21
        Me.TblProductConsumablesDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.TblProductConsumablesDataGridView.Name = "TblProductConsumablesDataGridView"
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle22.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblProductConsumablesDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle22
        Me.TblProductConsumablesDataGridView.RowHeadersWidth = 20
        Me.TblProductConsumablesDataGridView.Size = New System.Drawing.Size(374, 137)
        Me.TblProductConsumablesDataGridView.TabIndex = 0
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "Chemistry"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Chemistry"
        Me.DataGridViewTextBoxColumn6.Items.AddRange(New Object() {"LEADED CLEAN", "LEADED NOCLEAN", "LEADFREE CLEAN", "LEADFREE NOCLEAN"})
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn6.Width = 110
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "ParameterName"
        Me.DataGridViewTextBoxColumn7.DataSource = Me.ParametersMasterBindingSource
        Me.DataGridViewTextBoxColumn7.DisplayMember = "ParameterName"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Parameter Name"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn7.ValueMember = "ParameterName"
        Me.DataGridViewTextBoxColumn7.Width = 170
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "AvailableValues"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Available Values"
        Me.DataGridViewTextBoxColumn8.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn8.Width = 220
        '
        'TabPage3
        '
        Me.TabPage3.AutoScroll = True
        Me.TabPage3.Controls.Add(Me.TextBox3)
        Me.TabPage3.Controls.Add(Label22)
        Me.TabPage3.Controls.Add(Label13)
        Me.TabPage3.Controls.Add(Me.TextBox1)
        Me.TabPage3.Controls.Add(Me.AssemblyDrawingNoTextBox)
        Me.TabPage3.Controls.Add(Me.DataPackRevTextBox)
        Me.TabPage3.Controls.Add(Me.CustomerBomAmendmentTextBox)
        Me.TabPage3.Controls.Add(Me.CustomerBomRevTextBox)
        Me.TabPage3.Controls.Add(AssemblyDrawingNoLabel)
        Me.TabPage3.Controls.Add(DataPackRevLabel)
        Me.TabPage3.Controls.Add(CustomerBomAmendmentLabel)
        Me.TabPage3.Controls.Add(CustomerBomRevLabel)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(377, 137)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "COC Details"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'TextBox3
        '
        Me.TextBox3.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "TestDocumentandRev", True))
        Me.TextBox3.Location = New System.Drawing.Point(83, 110)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(288, 20)
        Me.TextBox3.TabIndex = 13
        '
        'TextBox1
        '
        Me.TextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ELRevision", True))
        Me.TextBox1.Location = New System.Drawing.Point(246, 58)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(72, 20)
        Me.TextBox1.TabIndex = 11
        '
        'AssemblyDrawingNoTextBox
        '
        Me.AssemblyDrawingNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "AssemblyDrawingNo", True))
        Me.AssemblyDrawingNoTextBox.Location = New System.Drawing.Point(163, 84)
        Me.AssemblyDrawingNoTextBox.Name = "AssemblyDrawingNoTextBox"
        Me.AssemblyDrawingNoTextBox.Size = New System.Drawing.Size(167, 20)
        Me.AssemblyDrawingNoTextBox.TabIndex = 7
        '
        'DataPackRevTextBox
        '
        Me.DataPackRevTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "DataPackRev", True))
        Me.DataPackRevTextBox.Location = New System.Drawing.Point(95, 58)
        Me.DataPackRevTextBox.Name = "DataPackRevTextBox"
        Me.DataPackRevTextBox.Size = New System.Drawing.Size(72, 20)
        Me.DataPackRevTextBox.TabIndex = 5
        '
        'CustomerBomAmendmentTextBox
        '
        Me.CustomerBomAmendmentTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "CustomerBomAmendment", True))
        Me.CustomerBomAmendmentTextBox.Location = New System.Drawing.Point(163, 32)
        Me.CustomerBomAmendmentTextBox.Name = "CustomerBomAmendmentTextBox"
        Me.CustomerBomAmendmentTextBox.Size = New System.Drawing.Size(133, 20)
        Me.CustomerBomAmendmentTextBox.TabIndex = 3
        '
        'CustomerBomRevTextBox
        '
        Me.CustomerBomRevTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "CustomerBomRev", True))
        Me.CustomerBomRevTextBox.Location = New System.Drawing.Point(163, 6)
        Me.CustomerBomRevTextBox.Name = "CustomerBomRevTextBox"
        Me.CustomerBomRevTextBox.Size = New System.Drawing.Size(72, 20)
        Me.CustomerBomRevTextBox.TabIndex = 1
        '
        'TabPage2
        '
        Me.TabPage2.AutoScroll = True
        Me.TabPage2.Controls.Add(TravellerNotesLabel)
        Me.TabPage2.Controls.Add(Me.TravellerNotesTextBox)
        Me.TabPage2.Controls.Add(Me.TravellerDocRevTextBox)
        Me.TabPage2.Controls.Add(Me.TravellerDocNoTextBox)
        Me.TabPage2.Controls.Add(TravellerDocRevLabel)
        Me.TabPage2.Controls.Add(TravellerDocNoLabel)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(377, 137)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Traveller Details"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'TravellerNotesTextBox
        '
        Me.TravellerNotesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "TravellerNotes", True))
        Me.TravellerNotesTextBox.Location = New System.Drawing.Point(9, 57)
        Me.TravellerNotesTextBox.Multiline = True
        Me.TravellerNotesTextBox.Name = "TravellerNotesTextBox"
        Me.TravellerNotesTextBox.Size = New System.Drawing.Size(362, 70)
        Me.TravellerNotesTextBox.TabIndex = 5
        '
        'TravellerDocRevTextBox
        '
        Me.TravellerDocRevTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "TravellerDocRev", True))
        Me.TravellerDocRevTextBox.Location = New System.Drawing.Point(319, 15)
        Me.TravellerDocRevTextBox.Name = "TravellerDocRevTextBox"
        Me.TravellerDocRevTextBox.Size = New System.Drawing.Size(52, 20)
        Me.TravellerDocRevTextBox.TabIndex = 3
        '
        'TravellerDocNoTextBox
        '
        Me.TravellerDocNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "TravellerDocNo", True))
        Me.TravellerDocNoTextBox.Location = New System.Drawing.Point(107, 15)
        Me.TravellerDocNoTextBox.Name = "TravellerDocNoTextBox"
        Me.TravellerDocNoTextBox.Size = New System.Drawing.Size(83, 20)
        Me.TravellerDocNoTextBox.TabIndex = 1
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.ProductLabelsDataGridView)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(377, 137)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Product Labels"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'ProductLabelsDataGridView
        '
        Me.ProductLabelsDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle23.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProductLabelsDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle23
        Me.ProductLabelsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProductLabelsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LabelArtWorkName, Me.LabelPartNumber})
        Me.ProductLabelsDataGridView.DataSource = Me.ProductLabelsBindingSource
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle24.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ProductLabelsDataGridView.DefaultCellStyle = DataGridViewCellStyle24
        Me.ProductLabelsDataGridView.Location = New System.Drawing.Point(8, 8)
        Me.ProductLabelsDataGridView.Name = "ProductLabelsDataGridView"
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle25.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle25.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle25.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProductLabelsDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle25
        Me.ProductLabelsDataGridView.RowHeadersWidth = 25
        Me.ProductLabelsDataGridView.Size = New System.Drawing.Size(328, 121)
        Me.ProductLabelsDataGridView.TabIndex = 323
        Me.ProductLabelsDataGridView.TabStop = False
        '
        'LabelArtWorkName
        '
        Me.LabelArtWorkName.DataPropertyName = "LabelArtWorkName"
        Me.LabelArtWorkName.HeaderText = "Label Art Work Name"
        Me.LabelArtWorkName.MinimumWidth = 8
        Me.LabelArtWorkName.Name = "LabelArtWorkName"
        Me.LabelArtWorkName.Width = 150
        '
        'LabelPartNumber
        '
        Me.LabelPartNumber.DataPropertyName = "LabelPartNumber"
        Me.LabelPartNumber.HeaderText = "Label Part Number"
        Me.LabelPartNumber.MinimumWidth = 8
        Me.LabelPartNumber.Name = "LabelPartNumber"
        Me.LabelPartNumber.Width = 120
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage9)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage6)
        Me.TabControl1.Controls.Add(Me.TabPage7)
        Me.TabControl1.Controls.Add(Me.TabPage8)
        Me.TabControl1.Controls.Add(Me.TabPage14)
        Me.TabControl1.Location = New System.Drawing.Point(21, 481)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(385, 163)
        Me.TabControl1.TabIndex = 324
        '
        'TabPage9
        '
        Me.TabPage9.AutoScroll = True
        Me.TabPage9.Controls.Add(Me.btnaddlblvariable)
        Me.TabPage9.Controls.Add(Me.txtlblvariablevalue)
        Me.TabPage9.Controls.Add(Me.txtlblvariablename)
        Me.TabPage9.Controls.Add(Me.Tbl_StageLabelVariablesDataGridView)
        Me.TabPage9.Location = New System.Drawing.Point(4, 22)
        Me.TabPage9.Name = "TabPage9"
        Me.TabPage9.Size = New System.Drawing.Size(377, 137)
        Me.TabPage9.TabIndex = 6
        Me.TabPage9.Text = "Label Contents"
        Me.TabPage9.UseVisualStyleBackColor = True
        '
        'btnaddlblvariable
        '
        Me.btnaddlblvariable.Location = New System.Drawing.Point(228, 7)
        Me.btnaddlblvariable.Name = "btnaddlblvariable"
        Me.btnaddlblvariable.Size = New System.Drawing.Size(45, 23)
        Me.btnaddlblvariable.TabIndex = 330
        Me.btnaddlblvariable.Text = "Add"
        Me.btnaddlblvariable.UseVisualStyleBackColor = True
        '
        'txtlblvariablevalue
        '
        Me.txtlblvariablevalue.Location = New System.Drawing.Point(122, 7)
        Me.txtlblvariablevalue.Name = "txtlblvariablevalue"
        Me.txtlblvariablevalue.Size = New System.Drawing.Size(100, 20)
        Me.txtlblvariablevalue.TabIndex = 363
        '
        'txtlblvariablename
        '
        Me.txtlblvariablename.Location = New System.Drawing.Point(12, 7)
        Me.txtlblvariablename.Name = "txtlblvariablename"
        Me.txtlblvariablename.Size = New System.Drawing.Size(100, 20)
        Me.txtlblvariablename.TabIndex = 362
        '
        'Tbl_StageLabelVariablesDataGridView
        '
        Me.Tbl_StageLabelVariablesDataGridView.AllowUserToAddRows = False
        Me.Tbl_StageLabelVariablesDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle26.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle26.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle26.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle26.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle26.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Tbl_StageLabelVariablesDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle26
        Me.Tbl_StageLabelVariablesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Tbl_StageLabelVariablesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.VariableName, Me.Value, Me.ProductID, Me.LabelVariableID})
        Me.Tbl_StageLabelVariablesDataGridView.DataSource = Me.Tbl_StageLabelVariablesBindingSource
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle27.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle27.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle27.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle27.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle27.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Tbl_StageLabelVariablesDataGridView.DefaultCellStyle = DataGridViewCellStyle27
        Me.Tbl_StageLabelVariablesDataGridView.Location = New System.Drawing.Point(9, 30)
        Me.Tbl_StageLabelVariablesDataGridView.Name = "Tbl_StageLabelVariablesDataGridView"
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle28.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle28.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle28.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle28.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle28.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle28.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Tbl_StageLabelVariablesDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle28
        Me.Tbl_StageLabelVariablesDataGridView.RowHeadersWidth = 62
        Me.Tbl_StageLabelVariablesDataGridView.Size = New System.Drawing.Size(354, 93)
        Me.Tbl_StageLabelVariablesDataGridView.TabIndex = 361
        '
        'VariableName
        '
        Me.VariableName.DataPropertyName = "VariableName"
        Me.VariableName.HeaderText = "VariableName"
        Me.VariableName.MinimumWidth = 8
        Me.VariableName.Name = "VariableName"
        Me.VariableName.ReadOnly = True
        Me.VariableName.Width = 150
        '
        'Value
        '
        Me.Value.DataPropertyName = "Value"
        Me.Value.HeaderText = "Value"
        Me.Value.MinimumWidth = 8
        Me.Value.Name = "Value"
        Me.Value.Width = 150
        '
        'ProductID
        '
        Me.ProductID.DataPropertyName = "ProductID"
        Me.ProductID.HeaderText = "ProductID"
        Me.ProductID.MinimumWidth = 8
        Me.ProductID.Name = "ProductID"
        Me.ProductID.Visible = False
        Me.ProductID.Width = 150
        '
        'LabelVariableID
        '
        Me.LabelVariableID.DataPropertyName = "LabelVariableID"
        Me.LabelVariableID.HeaderText = "LabelVariableID"
        Me.LabelVariableID.MinimumWidth = 8
        Me.LabelVariableID.Name = "LabelVariableID"
        Me.LabelVariableID.ReadOnly = True
        Me.LabelVariableID.Visible = False
        Me.LabelVariableID.Width = 150
        '
        'Tbl_StageLabelVariablesBindingSource
        '
        Me.Tbl_StageLabelVariablesBindingSource.DataMember = "Tbl_StageLabelVariables"
        Me.Tbl_StageLabelVariablesBindingSource.DataSource = Me.DataSetMaster
        '
        'TabPage8
        '
        Me.TabPage8.AutoScroll = True
        Me.TabPage8.Controls.Add(Label7)
        Me.TabPage8.Controls.Add(SMTLineLabel)
        Me.TabPage8.Controls.Add(Me.SMTLineTextBox)
        Me.TabPage8.Controls.Add(Me.btnSelectSmtLines)
        Me.TabPage8.Location = New System.Drawing.Point(4, 22)
        Me.TabPage8.Name = "TabPage8"
        Me.TabPage8.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage8.Size = New System.Drawing.Size(377, 137)
        Me.TabPage8.TabIndex = 5
        Me.TabPage8.Text = "SMT Line"
        Me.TabPage8.UseVisualStyleBackColor = True
        '
        'SMTLineTextBox
        '
        Me.SMTLineTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "SMTLine", True))
        Me.SMTLineTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SMTLineTextBox.Location = New System.Drawing.Point(94, 18)
        Me.SMTLineTextBox.Multiline = True
        Me.SMTLineTextBox.Name = "SMTLineTextBox"
        Me.SMTLineTextBox.ReadOnly = True
        Me.SMTLineTextBox.Size = New System.Drawing.Size(255, 28)
        Me.SMTLineTextBox.TabIndex = 1
        '
        'btnSelectSmtLines
        '
        Me.btnSelectSmtLines.BackColor = System.Drawing.Color.SteelBlue
        Me.btnSelectSmtLines.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSelectSmtLines.ForeColor = System.Drawing.Color.White
        Me.btnSelectSmtLines.Location = New System.Drawing.Point(94, 95)
        Me.btnSelectSmtLines.Name = "btnSelectSmtLines"
        Me.btnSelectSmtLines.Size = New System.Drawing.Size(140, 30)
        Me.btnSelectSmtLines.TabIndex = 2
        Me.btnSelectSmtLines.Text = "Select Lines"
        Me.btnSelectSmtLines.UseVisualStyleBackColor = False
        '
        'TabPage14
        '
        Me.TabPage14.Controls.Add(Me.cmbSelectiveLine)
        Me.TabPage14.Controls.Add(Label26)
        Me.TabPage14.Controls.Add(Label25)
        Me.TabPage14.Location = New System.Drawing.Point(4, 22)
        Me.TabPage14.Name = "TabPage14"
        Me.TabPage14.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage14.Size = New System.Drawing.Size(377, 137)
        Me.TabPage14.TabIndex = 7
        Me.TabPage14.Text = "Selective Line"
        Me.TabPage14.UseVisualStyleBackColor = True
        '
        'cmbSelectiveLine
        '
        Me.cmbSelectiveLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSelectiveLine.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSelectiveLine.FormattingEnabled = True
        Me.cmbSelectiveLine.Items.AddRange(New Object() {"", "Selective Line 1", "Selective Line 2", "Selective Line 3", "Selective Line 4", "Selective Line 5"})
        Me.cmbSelectiveLine.Location = New System.Drawing.Point(116, 24)
        Me.cmbSelectiveLine.Name = "cmbSelectiveLine"
        Me.cmbSelectiveLine.Size = New System.Drawing.Size(255, 24)
        Me.cmbSelectiveLine.TabIndex = 2
        '
        'RemarksRichTextBox
        '
        Me.RemarksRichTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "Remarks", True))
        Me.RemarksRichTextBox.Location = New System.Drawing.Point(18, 174)
        Me.RemarksRichTextBox.Name = "RemarksRichTextBox"
        Me.RemarksRichTextBox.Size = New System.Drawing.Size(257, 111)
        Me.RemarksRichTextBox.TabIndex = 329
        Me.RemarksRichTextBox.Text = ""
        '
        'BtnCopyOperations
        '
        Me.BtnCopyOperations.Enabled = False
        Me.BtnCopyOperations.Location = New System.Drawing.Point(687, 2)
        Me.BtnCopyOperations.Name = "BtnCopyOperations"
        Me.BtnCopyOperations.Size = New System.Drawing.Size(108, 23)
        Me.BtnCopyOperations.TabIndex = 330
        Me.BtnCopyOperations.Text = "Copy Operations"
        Me.BtnCopyOperations.UseVisualStyleBackColor = True
        '
        'TxtprocductId
        '
        Me.TxtprocductId.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ProductID", True))
        Me.TxtprocductId.Location = New System.Drawing.Point(803, 28)
        Me.TxtprocductId.Name = "TxtprocductId"
        Me.TxtprocductId.Size = New System.Drawing.Size(63, 20)
        Me.TxtprocductId.TabIndex = 331
        Me.TxtprocductId.WordWrap = False
        '
        'BtnSeconlvlaprv
        '
        Me.BtnSeconlvlaprv.Location = New System.Drawing.Point(222, 132)
        Me.BtnSeconlvlaprv.Name = "BtnSeconlvlaprv"
        Me.BtnSeconlvlaprv.Size = New System.Drawing.Size(55, 23)
        Me.BtnSeconlvlaprv.TabIndex = 338
        Me.BtnSeconlvlaprv.Text = "Approve"
        Me.BtnSeconlvlaprv.UseVisualStyleBackColor = True
        '
        'txtSecondlvlaprv
        '
        Me.txtSecondlvlaprv.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "SecondLevelApprovedBy", True))
        Me.txtSecondlvlaprv.Location = New System.Drawing.Point(18, 134)
        Me.txtSecondlvlaprv.Name = "txtSecondlvlaprv"
        Me.txtSecondlvlaprv.ReadOnly = True
        Me.txtSecondlvlaprv.Size = New System.Drawing.Size(198, 20)
        Me.txtSecondlvlaprv.TabIndex = 337
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Location = New System.Drawing.Point(246, 58)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePicker1.TabIndex = 351
        '
        'txtFAIApprovedDate
        '
        Me.txtFAIApprovedDate.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "FAICustomerApprovedDate", True))
        Me.txtFAIApprovedDate.Location = New System.Drawing.Point(142, 58)
        Me.txtFAIApprovedDate.Name = "txtFAIApprovedDate"
        Me.txtFAIApprovedDate.ReadOnly = True
        Me.txtFAIApprovedDate.Size = New System.Drawing.Size(106, 20)
        Me.txtFAIApprovedDate.TabIndex = 349
        '
        'txtFAIINumber
        '
        Me.txtFAIINumber.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "FAINumber", True))
        Me.txtFAIINumber.Location = New System.Drawing.Point(10, 58)
        Me.txtFAIINumber.Name = "txtFAIINumber"
        Me.txtFAIINumber.Size = New System.Drawing.Size(126, 20)
        Me.txtFAIINumber.TabIndex = 347
        '
        'btnSelectFile
        '
        Me.btnSelectFile.Location = New System.Drawing.Point(7, 6)
        Me.btnSelectFile.Name = "btnSelectFile"
        Me.btnSelectFile.Size = New System.Drawing.Size(98, 23)
        Me.btnSelectFile.TabIndex = 352
        Me.btnSelectFile.Text = "Select FAI Doc"
        Me.btnSelectFile.UseVisualStyleBackColor = True
        '
        'btnUpload
        '
        Me.btnUpload.Location = New System.Drawing.Point(111, 6)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(75, 23)
        Me.btnUpload.TabIndex = 353
        Me.btnUpload.Text = "Upload"
        Me.btnUpload.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(214, 105)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(55, 23)
        Me.Button1.TabIndex = 356
        Me.Button1.Text = "Approve"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'txtFAIDCMApprover
        '
        Me.txtFAIDCMApprover.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "FAIDCMApprovedBy", True))
        Me.txtFAIDCMApprover.Location = New System.Drawing.Point(10, 107)
        Me.txtFAIDCMApprover.Name = "txtFAIDCMApprover"
        Me.txtFAIDCMApprover.ReadOnly = True
        Me.txtFAIDCMApprover.Size = New System.Drawing.Size(198, 20)
        Me.txtFAIDCMApprover.TabIndex = 355
        '
        'cmbxRoutingType
        '
        Me.cmbxRoutingType.DisplayMember = "ProjectNames"
        Me.cmbxRoutingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbxRoutingType.FormattingEnabled = True
        Me.cmbxRoutingType.Items.AddRange(New Object() {"NPI", "RMA", "Re-Screening", "Testing", "Validation", "TOF", "Rework", "Mass-Production"})
        Me.cmbxRoutingType.Location = New System.Drawing.Point(893, 314)
        Me.cmbxRoutingType.Name = "cmbxRoutingType"
        Me.cmbxRoutingType.Size = New System.Drawing.Size(88, 21)
        Me.cmbxRoutingType.TabIndex = 310
        Me.cmbxRoutingType.ValueMember = "ProjectNames"
        '
        'txtRoutingType
        '
        Me.txtRoutingType.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "RoutingType", True))
        Me.txtRoutingType.Location = New System.Drawing.Point(788, 314)
        Me.txtRoutingType.Name = "txtRoutingType"
        Me.txtRoutingType.ReadOnly = True
        Me.txtRoutingType.Size = New System.Drawing.Size(99, 20)
        Me.txtRoutingType.TabIndex = 310
        '
        'diviationCheckBox
        '
        Me.diviationCheckBox.AutoSize = True
        Me.diviationCheckBox.Location = New System.Drawing.Point(1197, 30)
        Me.diviationCheckBox.Name = "diviationCheckBox"
        Me.diviationCheckBox.Size = New System.Drawing.Size(15, 14)
        Me.diviationCheckBox.TabIndex = 357
        Me.diviationCheckBox.UseVisualStyleBackColor = True
        Me.diviationCheckBox.Visible = False
        '
        'Refreshcompbtn
        '
        Me.Refreshcompbtn.Location = New System.Drawing.Point(803, 2)
        Me.Refreshcompbtn.Name = "Refreshcompbtn"
        Me.Refreshcompbtn.Size = New System.Drawing.Size(152, 23)
        Me.Refreshcompbtn.TabIndex = 358
        Me.Refreshcompbtn.Text = "Refresh Component Master"
        Me.Refreshcompbtn.UseVisualStyleBackColor = True
        '
        'cmbProducts
        '
        Me.cmbProducts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbProducts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbProducts.DisplayMember = "Prd"
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(357, 4)
        Me.cmbProducts.Name = "cmbProducts"
        Me.cmbProducts.Size = New System.Drawing.Size(324, 21)
        Me.cmbProducts.TabIndex = 359
        Me.ToolTip2.SetToolTip(Me.cmbProducts, "Select the product you want to copy operations from")
        Me.cmbProducts.ValueMember = "ProductID"
        '
        'Tbl_StageLabelVariablesTableAdapter
        '
        Me.Tbl_StageLabelVariablesTableAdapter.ClearBeforeFill = True
        '
        'TabControl3
        '
        Me.TabControl3.Controls.Add(Me.TabPage11)
        Me.TabControl3.Controls.Add(Me.TabPage12)
        Me.TabControl3.Controls.Add(Me.TabPage13)
        Me.TabControl3.Location = New System.Drawing.Point(1103, 314)
        Me.TabControl3.Name = "TabControl3"
        Me.TabControl3.SelectedIndex = 0
        Me.TabControl3.Size = New System.Drawing.Size(308, 323)
        Me.TabControl3.TabIndex = 360
        '
        'TabPage11
        '
        Me.TabPage11.Controls.Add(UpdatedByLabel)
        Me.TabPage11.Controls.Add(Me.UpdatedByTextBox)
        Me.TabPage11.Controls.Add(Me.btnEditProduct)
        Me.TabPage11.Controls.Add(Me.ApprovedByTextBox)
        Me.TabPage11.Controls.Add(ApprovedByLabel)
        Me.TabPage11.Controls.Add(Me.btnApprove)
        Me.TabPage11.Controls.Add(Me.RemarksRichTextBox)
        Me.TabPage11.Controls.Add(RemarksLabel)
        Me.TabPage11.Controls.Add(Me.txtSecondlvlaprv)
        Me.TabPage11.Controls.Add(Label9)
        Me.TabPage11.Controls.Add(Me.BtnSeconlvlaprv)
        Me.TabPage11.Location = New System.Drawing.Point(4, 22)
        Me.TabPage11.Name = "TabPage11"
        Me.TabPage11.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage11.Size = New System.Drawing.Size(300, 297)
        Me.TabPage11.TabIndex = 0
        Me.TabPage11.Text = "NPI"
        Me.TabPage11.UseVisualStyleBackColor = True
        '
        'TabPage12
        '
        Me.TabPage12.Controls.Add(Me.btnUpload)
        Me.TabPage12.Controls.Add(Me.btnSelectFile)
        Me.TabPage12.Controls.Add(Me.txtFAIApprovedDate)
        Me.TabPage12.Controls.Add(Me.txtFAIINumber)
        Me.TabPage12.Controls.Add(Label10)
        Me.TabPage12.Controls.Add(Label12)
        Me.TabPage12.Controls.Add(Me.Button1)
        Me.TabPage12.Controls.Add(Label11)
        Me.TabPage12.Controls.Add(Me.DateTimePicker1)
        Me.TabPage12.Controls.Add(Me.txtFAIDCMApprover)
        Me.TabPage12.Location = New System.Drawing.Point(4, 22)
        Me.TabPage12.Name = "TabPage12"
        Me.TabPage12.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage12.Size = New System.Drawing.Size(300, 297)
        Me.TabPage12.TabIndex = 1
        Me.TabPage12.Text = "FAI"
        Me.TabPage12.UseVisualStyleBackColor = True
        '
        'TabPage13
        '
        Me.TabPage13.Controls.Add(Label23)
        Me.TabPage13.Controls.Add(Me.txtescapproval)
        Me.TabPage13.Controls.Add(Me.Button4)
        Me.TabPage13.Controls.Add(Label21)
        Me.TabPage13.Controls.Add(Me.RafelProductapproval)
        Me.TabPage13.Controls.Add(Me.Button2)
        Me.TabPage13.Controls.Add(Label19)
        Me.TabPage13.Controls.Add(Me.txtECNQualityApproval)
        Me.TabPage13.Controls.Add(Me.BtnQualityApproveECN)
        Me.TabPage13.Controls.Add(Label16)
        Me.TabPage13.Controls.Add(Me.QualityApprovalTextBox)
        Me.TabPage13.Controls.Add(Me.BtnQualityApproval)
        Me.TabPage13.Location = New System.Drawing.Point(4, 22)
        Me.TabPage13.Name = "TabPage13"
        Me.TabPage13.Size = New System.Drawing.Size(300, 297)
        Me.TabPage13.TabIndex = 2
        Me.TabPage13.Text = "Quality"
        Me.TabPage13.UseVisualStyleBackColor = True
        '
        'txtescapproval
        '
        Me.txtescapproval.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ESCQualityApproval", True))
        Me.txtescapproval.Location = New System.Drawing.Point(17, 229)
        Me.txtescapproval.Name = "txtescapproval"
        Me.txtescapproval.ReadOnly = True
        Me.txtescapproval.Size = New System.Drawing.Size(198, 20)
        Me.txtescapproval.TabIndex = 362
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(221, 227)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(55, 23)
        Me.Button4.TabIndex = 363
        Me.Button4.Text = "Approve"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'RafelProductapproval
        '
        Me.RafelProductapproval.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ProductQualityApproval", True))
        Me.RafelProductapproval.Location = New System.Drawing.Point(14, 171)
        Me.RafelProductapproval.Name = "RafelProductapproval"
        Me.RafelProductapproval.ReadOnly = True
        Me.RafelProductapproval.Size = New System.Drawing.Size(198, 20)
        Me.RafelProductapproval.TabIndex = 359
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(218, 169)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(55, 23)
        Me.Button2.TabIndex = 360
        Me.Button2.Text = "Approve"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'txtECNQualityApproval
        '
        Me.txtECNQualityApproval.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "ECNQualityApproval", True))
        Me.txtECNQualityApproval.Location = New System.Drawing.Point(14, 107)
        Me.txtECNQualityApproval.Name = "txtECNQualityApproval"
        Me.txtECNQualityApproval.ReadOnly = True
        Me.txtECNQualityApproval.Size = New System.Drawing.Size(198, 20)
        Me.txtECNQualityApproval.TabIndex = 356
        '
        'BtnQualityApproveECN
        '
        Me.BtnQualityApproveECN.Location = New System.Drawing.Point(218, 105)
        Me.BtnQualityApproveECN.Name = "BtnQualityApproveECN"
        Me.BtnQualityApproveECN.Size = New System.Drawing.Size(55, 23)
        Me.BtnQualityApproveECN.TabIndex = 357
        Me.BtnQualityApproveECN.Text = "Approve"
        Me.BtnQualityApproveECN.UseVisualStyleBackColor = True
        '
        'QualityApprovalTextBox
        '
        Me.QualityApprovalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductsBindingSource, "QualityApproval", True))
        Me.QualityApprovalTextBox.Location = New System.Drawing.Point(14, 49)
        Me.QualityApprovalTextBox.Name = "QualityApprovalTextBox"
        Me.QualityApprovalTextBox.ReadOnly = True
        Me.QualityApprovalTextBox.Size = New System.Drawing.Size(198, 20)
        Me.QualityApprovalTextBox.TabIndex = 323
        '
        'BtnQualityApproval
        '
        Me.BtnQualityApproval.Location = New System.Drawing.Point(218, 47)
        Me.BtnQualityApproval.Name = "BtnQualityApproval"
        Me.BtnQualityApproval.Size = New System.Drawing.Size(55, 23)
        Me.BtnQualityApproval.TabIndex = 324
        Me.BtnQualityApproval.Text = "Approve"
        Me.BtnQualityApproval.UseVisualStyleBackColor = True
        '
        'OperationPalletConfigTableAdapter
        '
        Me.OperationPalletConfigTableAdapter.ClearBeforeFill = True
        '
        'chkUnderValidation
        '
        Me.chkUnderValidation.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.ProductsBindingSource, "IsUnderValidation", True))
        Me.chkUnderValidation.Location = New System.Drawing.Point(1080, 314)
        Me.chkUnderValidation.Name = "chkUnderValidation"
        Me.chkUnderValidation.Size = New System.Drawing.Size(21, 24)
        Me.chkUnderValidation.TabIndex = 361
        Me.chkUnderValidation.UseVisualStyleBackColor = True
        '
        'btnpreview
        '
        Me.btnpreview.Location = New System.Drawing.Point(976, 344)
        Me.btnpreview.Name = "btnpreview"
        Me.btnpreview.Size = New System.Drawing.Size(114, 23)
        Me.btnpreview.TabIndex = 362
        Me.btnpreview.Text = "Preview Traveller"
        Me.btnpreview.UseVisualStyleBackColor = True
        Me.btnpreview.Visible = False
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(970, 28)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(131, 23)
        Me.Button3.TabIndex = 363
        Me.Button3.Text = "Add New Stage"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'FrmProductMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1419, 656)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.btnpreview)
        Me.Controls.Add(Label20)
        Me.Controls.Add(Me.chkUnderValidation)
        Me.Controls.Add(Me.TabControl3)
        Me.Controls.Add(Me.cmbProducts)
        Me.Controls.Add(Me.Refreshcompbtn)
        Me.Controls.Add(Me.diviationCheckBox)
        Me.Controls.Add(Me.txtRoutingType)
        Me.Controls.Add(Me.cmbxRoutingType)
        Me.Controls.Add(Label8)
        Me.Controls.Add(Me.TxtprocductId)
        Me.Controls.Add(Me.BtnCopyOperations)
        Me.Controls.Add(Me.ButtonMacId)
        Me.Controls.Add(Me.TabControl2)
        Me.Controls.Add(Me.btnRemoveStage)
        Me.Controls.Add(Me.btnCreateStage)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.opLabel)
        Me.Controls.Add(Me.btnProductBom)
        Me.Controls.Add(Me.txtProjectFilter)
        Me.Controls.Add(Me.txtPrdDescFilter)
        Me.Controls.Add(Me.txtPrdCodeFilter)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ProductDateCodePatternsDataGridView)
        Me.Controls.Add(Me.btnAddNew)
        Me.Controls.Add(Me.OperationDataGridView)
        Me.Controls.Add(ProductIDLabel)
        Me.Controls.Add(Me.ProductIDTextBox)
        Me.Controls.Add(Me.ProductsBindingNavigator)
        Me.Name = "FrmProductMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Product Master"
        CType(Me.ProductsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ProductsBindingNavigator.ResumeLayout(False)
        Me.ProductsBindingNavigator.PerformLayout()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationMasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OtherLinkItemsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MachinesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductionCellsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductTypeListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductDateCodePatternsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductDateCodePatternsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationSubAssembliesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationSubAssembliesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductCodesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.ProductLabelsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ParametersMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblProductConsumablesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl2.ResumeLayout(False)
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        CType(Me.OperationSICDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationSICBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        Me.TabPage10.ResumeLayout(False)
        Me.TabPage10.PerformLayout()
        CType(Me.OperationPalletConfigBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        Me.TabPage7.ResumeLayout(False)
        Me.TabPage7.PerformLayout()
        Me.TabPage6.ResumeLayout(False)
        CType(Me.TblProductConsumablesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage1.ResumeLayout(False)
        CType(Me.ProductLabelsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage9.ResumeLayout(False)
        Me.TabPage9.PerformLayout()
        CType(Me.Tbl_StageLabelVariablesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Tbl_StageLabelVariablesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage8.ResumeLayout(False)
        Me.TabPage8.PerformLayout()
        Me.TabPage14.ResumeLayout(False)
        Me.TabPage14.PerformLayout()
        Me.TabControl3.ResumeLayout(False)
        Me.TabPage11.ResumeLayout(False)
        Me.TabPage11.PerformLayout()
        Me.TabPage12.ResumeLayout(False)
        Me.TabPage12.PerformLayout()
        Me.TabPage13.ResumeLayout(False)
        Me.TabPage13.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents ProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProductsTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents ProductsBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ProductsBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents ProductIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OperationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationTableAdapter As SigmaEms.DataSetMasterTableAdapters.OperationTableAdapter
    Friend WithEvents OperationDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnAddNew As System.Windows.Forms.Button
    Friend WithEvents opLabel As System.Windows.Forms.Label
    Friend WithEvents ProductionCellComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ProjectComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ProductionCellsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductionCellsListTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProductionCellsListTableAdapter
    Friend WithEvents ProjectsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectsListTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProjectsListTableAdapter
    Friend WithEvents MachinesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MachinesListTableAdapter As SigmaEms.DataSetMasterTableAdapters.MachinesListTableAdapter
    Friend WithEvents ProductTypeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ProductTypeListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductTypeListTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProductTypeListTableAdapter
    Friend WithEvents BomRevNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AssemblyDrawingRevNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RoutingRevNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SerialNoFormatTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductDateCodePatternsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductDateCodePatternsTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProductDateCodePatternsTableAdapter
    Friend WithEvents ProductDateCodePatternsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnCopyRows As System.Windows.Forms.Button
    Friend WithEvents btnPasteRows As System.Windows.Forms.Button
    Friend WithEvents OperationSubAssembliesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationSubAssembliesTableAdapter As SigmaEms.DataSetMasterTableAdapters.OperationSubAssembliesTableAdapter
    Friend WithEvents OperationSubAssembliesDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ProductCodesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductCodesListTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProductCodesListTableAdapter
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents txtSlNbExampleStr As System.Windows.Forms.TextBox
    Friend WithEvents DateCodePattern As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DateCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ConvertToStr As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OperationMasterListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationMasterListTableAdapter As SigmaEms.DataSetMasterTableAdapters.OperationMasterListTableAdapter
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents UpdatedByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ApprovedByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents btnEditProduct As System.Windows.Forms.Button
    Friend WithEvents txtPrdCodeFilter As System.Windows.Forms.TextBox
    Friend WithEvents txtProjectFilter As System.Windows.Forms.TextBox
    Friend WithEvents txtPrdDescFilter As System.Windows.Forms.TextBox
    Friend WithEvents NoOfBoardsPerPanelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents btnProductBom As System.Windows.Forms.Button
    Friend WithEvents cmbPrdCodeList As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnAddPrdCode As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents cmbOtherSA As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtOtherSaPattern As System.Windows.Forms.TextBox
    Friend WithEvents btnAddOtherSA As System.Windows.Forms.Button
    Friend WithEvents SubAssemblyProductCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SubAssemblyPattern As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnApprove As System.Windows.Forms.Button
    Friend WithEvents ProductRevisionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductLabelsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductLabelsTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProductLabelsTableAdapter
    Friend WithEvents OtherLinkItemsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OtherLinkItemsListTableAdapter As SigmaEms.DataSetMasterTableAdapters.OtherLinkItemsListTableAdapter
    Friend WithEvents DoNotResetSerialNbCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents btnCreateStage As System.Windows.Forms.Button
    Friend WithEvents btnRemoveStage As System.Windows.Forms.Button
    Friend WithEvents TabControl2 As TabControl
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents OperationSICBindingSource As BindingSource
    Friend WithEvents OperationSICTableAdapter As DataSetMasterTableAdapters.OperationSICTableAdapter
    Friend WithEvents OperationSICDataGridView As DataGridView
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Label6 As Label
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents SIC_Link As DataGridViewLinkColumn
    Friend WithEvents TblProductConsumablesBindingSource As BindingSource
    Friend WithEvents TblProductConsumablesTableAdapter As DataSetMasterTableAdapters.TblProductConsumablesTableAdapter
    Friend WithEvents ParametersMasterBindingSource As BindingSource
    Friend WithEvents ParametersMasterTableAdapter As DataSetMasterTableAdapters.ParametersMasterTableAdapter
    Friend WithEvents ButtonMacId As Button
    Friend WithEvents TabPage7 As TabPage
    Friend WithEvents XRayLocationsForPthTextBox As TextBox
    Friend WithEvents XRayLocationsForSmtTextBox As TextBox
    Friend WithEvents TabPage6 As TabPage
    Friend WithEvents TblProductConsumablesDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents ELRevisionTextBox As TextBox
    Friend WithEvents AssemblyDrawingNoTextBox As TextBox
    Friend WithEvents DataPackRevTextBox As TextBox
    Friend WithEvents CustomerBomAmendmentTextBox As TextBox
    Friend WithEvents CustomerBomRevTextBox As TextBox
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TravellerNotesTextBox As TextBox
    Friend WithEvents TravellerDocRevTextBox As TextBox
    Friend WithEvents TravellerDocNoTextBox As TextBox
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents ProductLabelsDataGridView As DataGridView
    Friend WithEvents LabelArtWorkName As DataGridViewTextBoxColumn
    Friend WithEvents LabelPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents ChemestryComboBox As ComboBox
    Friend WithEvents TabPage8 As TabPage
    Friend WithEvents SMTLineTextBox As TextBox
    Friend WithEvents btnSelectSmtLines As System.Windows.Forms.Button
    Friend WithEvents RemarksRichTextBox As RichTextBox
    Friend WithEvents BtnCopyOperations As Button
    Friend WithEvents TxtprocductId As TextBox
    Friend WithEvents cmbDataKeys As ComboBox
    Friend WithEvents BtnSeconlvlaprv As Button
    Friend WithEvents txtSecondlvlaprv As TextBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents txtFAIApprovedDate As TextBox
    Friend WithEvents txtFAIINumber As TextBox
    Friend WithEvents btnSelectFile As Button
    Friend WithEvents btnUpload As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents txtFAIDCMApprover As TextBox
    Friend WithEvents cmbxRoutingType As ComboBox
    Friend WithEvents txtRoutingType As TextBox
    Friend WithEvents diviationCheckBox As CheckBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Refreshcompbtn As Button
    Friend WithEvents cmbProducts As ComboBox
    Friend WithEvents ToolTip2 As ToolTip
    Friend WithEvents TabPage9 As TabPage
    Friend WithEvents Tbl_StageLabelVariablesBindingSource As BindingSource
    Friend WithEvents Tbl_StageLabelVariablesTableAdapter As DataSetMasterTableAdapters.Tbl_StageLabelVariablesTableAdapter
    Friend WithEvents Tbl_StageLabelVariablesDataGridView As DataGridView
    Friend WithEvents btnaddlblvariable As Button
    Friend WithEvents txtlblvariablevalue As TextBox
    Friend WithEvents txtlblvariablename As TextBox
    Friend WithEvents VariableName As DataGridViewTextBoxColumn
    Friend WithEvents Value As DataGridViewTextBoxColumn
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents LabelVariableID As DataGridViewTextBoxColumn
    Friend WithEvents TxtSQP As TextBox
    Friend WithEvents cmbIsAlphaNumeric As CheckBox
    Friend WithEvents TabPage10 As TabPage
    Friend WithEvents OrderOfScanTextBox As TextBox
    Friend WithEvents BindingNavigator1 As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem1 As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator3 As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem1 As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator4 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator5 As ToolStripSeparator
    Friend WithEvents OperationIDTextBox As TextBox
    Friend WithEvents PalletCodeTextBox As TextBox
    Friend WithEvents RemarksTextBox As TextBox
    Friend WithEvents UseForProductionCheckBox As CheckBox
    Friend WithEvents PalletIDTextBox As TextBox
    Friend WithEvents TabControl3 As TabControl
    Friend WithEvents TabPage11 As TabPage
    Friend WithEvents TabPage12 As TabPage
    Friend WithEvents TabPage13 As TabPage
    Friend WithEvents QualityApprovalTextBox As TextBox
    Friend WithEvents BtnQualityApproval As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents OperationPalletConfigBindingSource As BindingSource
    Friend WithEvents OperationPalletConfigTableAdapter As DataSetMasterTableAdapters.OperationPalletConfigTableAdapter
    Friend WithEvents TxtCycleLimit As TextBox
    Friend WithEvents txtECNQualityApproval As TextBox
    Friend WithEvents BtnQualityApproveECN As Button
    Friend WithEvents chkUnderValidation As CheckBox
    Friend WithEvents RafelProductapproval As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents btnpreview As Button
    Friend WithEvents OperationID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents OperationName As DataGridViewComboBoxColumn
    Friend WithEvents YieldLossPercentage As DataGridViewTextBoxColumn
    Friend WithEvents Stage As DataGridViewTextBoxColumn
    Friend WithEvents StageGroup As DataGridViewTextBoxColumn
    Friend WithEvents StageInRequired As DataGridViewCheckBoxColumn
    Friend WithEvents ComponetsList As DataGridViewTextBoxColumn
    Friend WithEvents TravellerDescription As DataGridViewTextBoxColumn
    Friend WithEvents TravellerSequenceNo As DataGridViewTextBoxColumn
    Friend WithEvents TravellerRemark As DataGridViewTextBoxColumn
    Friend WithEvents CTQs As DataGridViewTextBoxColumn
    Friend WithEvents SICDocumentNo As DataGridViewTextBoxColumn
    Friend WithEvents RejectionFlowSequenceNumbers As DataGridViewTextBoxColumn
    Friend WithEvents OperationName_Locked As DataGridViewComboBoxColumn
    Friend WithEvents LockedHours As DataGridViewTextBoxColumn
    Friend WithEvents LockedOperations As DataGridViewComboBoxColumn
    Friend WithEvents HoursLocked As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedBy As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDate As DataGridViewTextBoxColumn
    Friend WithEvents GenerateBtn As Button
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents txtescapproval As TextBox
    Friend WithEvents Button4 As Button
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TabPage14 As TabPage
    Friend WithEvents cmbSelectiveLine As ComboBox
End Class
