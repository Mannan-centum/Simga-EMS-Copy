<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDespatch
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
        Dim DespatchNumberLabel As System.Windows.Forms.Label
        Dim ShipmentDateLabel As System.Windows.Forms.Label
        Dim CustomerNameLabel As System.Windows.Forms.Label
        Dim CustomerAddressLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim PurchaseOrderNumberLabel As System.Windows.Forms.Label
        Dim CustomerBomRevLabel As System.Windows.Forms.Label
        Dim CustomerBomAmendmentLabel As System.Windows.Forms.Label
        Dim DataPackRevLabel As System.Windows.Forms.Label
        Dim AssemblyDrawingRevNoLabel As System.Windows.Forms.Label
        Dim AssemblyDrawingNoLabel As System.Windows.Forms.Label
        Dim RemarksLabel As System.Windows.Forms.Label
        Dim ReviewedOrCertifiedByLabel As System.Windows.Forms.Label
        Dim ReviewedOrCertifiedDateLabel As System.Windows.Forms.Label
        Dim CocFormatNumberLabel As System.Windows.Forms.Label
        Dim DelegatedSourceInspectorLabel As System.Windows.Forms.Label
        Dim ApprovedByLabel As System.Windows.Forms.Label
        Dim ApprovedDateLabel As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim Label4 As System.Windows.Forms.Label
        Dim InvoiceNumberLabel As System.Windows.Forms.Label
        Dim Label5 As System.Windows.Forms.Label
        Dim Label6 As System.Windows.Forms.Label
        Dim Label7 As System.Windows.Forms.Label
        Dim DespatchQtyLabel As System.Windows.Forms.Label
        Dim Label9 As System.Windows.Forms.Label
        Dim SubmittedByLabel As System.Windows.Forms.Label
        Dim SubmittedDateLabel As System.Windows.Forms.Label
        Dim SecondApprovalByLabel As System.Windows.Forms.Label
        Dim SecondApprovalDateLabel As System.Windows.Forms.Label
        Dim WorkOrderLabel As System.Windows.Forms.Label
        Dim lblsubassQty As System.Windows.Forms.Label
        Dim LblSubassembly As System.Windows.Forms.Label
        Dim Label10 As System.Windows.Forms.Label
        Dim Label11 As System.Windows.Forms.Label
        Dim Label12 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDespatch))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataSetDespatch = New SigmaEms.DataSetDespatch()
        Me.DespatchBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DespatchTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.DespatchTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetDespatchTableAdapters.TableAdapterManager()
        Me.DespatchBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.DespatchBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.DespatchIDTextBox = New System.Windows.Forms.TextBox()
        Me.DespatchNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ShipmentDateTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerAddressTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.PurchaseOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerBomRevTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerBomAmendmentTextBox = New System.Windows.Forms.TextBox()
        Me.DataPackRevTextBox = New System.Windows.Forms.TextBox()
        Me.AssemblyDrawingRevNoTextBox = New System.Windows.Forms.TextBox()
        Me.AssemblyDrawingNoTextBox = New System.Windows.Forms.TextBox()
        Me.RemarksTextBox = New System.Windows.Forms.TextBox()
        Me.ReviewedOrCertifiedByTextBox = New System.Windows.Forms.TextBox()
        Me.ReviewedOrCertifiedDateTextBox = New System.Windows.Forms.TextBox()
        Me.DelegatedSourceInspectorTextBox = New System.Windows.Forms.TextBox()
        Me.ApprovedByTextBox = New System.Windows.Forms.TextBox()
        Me.ApprovedDateTextBox = New System.Windows.Forms.TextBox()
        Me.CustomersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomersTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.CustomersTableAdapter()
        Me.CustomerNameTextBox = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TxtSubassemblyQty = New System.Windows.Forms.TextBox()
        Me.TxtSubassemblypart = New System.Windows.Forms.TextBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.SubmittedDateTextBox = New System.Windows.Forms.TextBox()
        Me.SubmittedByTextBox = New System.Windows.Forms.TextBox()
        Me.DespatchQtyTextBox = New System.Windows.Forms.TextBox()
        Me.InvoiceNumberTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderTextBox = New System.Windows.Forms.TextBox()
        Me.cmbCustName = New System.Windows.Forms.ComboBox()
        Me.txtPurchaseOrderNb = New System.Windows.Forms.TextBox()
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.btnCreateDespNote = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.subassemblyQtytxtbox = New System.Windows.Forms.TextBox()
        Me.Subassemblytextbox = New System.Windows.Forms.TextBox()
        Me.txtDespQty = New System.Windows.Forms.TextBox()
        Me.txtInvoiceNb = New System.Windows.Forms.TextBox()
        Me.txtFilterPrd = New System.Windows.Forms.TextBox()
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.ProductsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnAddNewDesp = New System.Windows.Forms.Button()
        Me.DespatchSerialNumbersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DespatchSerialNumbersTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.DespatchSerialNumbersTableAdapter()
        Me.DespatchSerialNumbersDataGridView = New System.Windows.Forms.DataGridView()
        Me.DespatchID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ConcessionNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtScanSlNbToAdd = New System.Windows.Forms.TextBox()
        Me.btnReviewed = New System.Windows.Forms.Button()
        Me.btnDeleteDespatch = New System.Windows.Forms.Button()
        Me.btnApprove = New System.Windows.Forms.Button()
        Me.ProductsListTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.ProductsListTableAdapter()
        Me.txtFilterDespatchNote = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.LinkLabelPreviewCoC = New System.Windows.Forms.LinkLabel()
        Me.CocFormatNumberTextBox = New System.Windows.Forms.TextBox()
        Me.SecondApprovalByTextBox = New System.Windows.Forms.TextBox()
        Me.SecondApprovalDateTextBox = New System.Windows.Forms.TextBox()
        Me.btnApproval2 = New System.Windows.Forms.Button()
        Me.btnUploadFai = New System.Windows.Forms.Button()
        Me.btnDownloadFai = New System.Windows.Forms.Button()
        Me.btnApproveFai = New System.Windows.Forms.Button()
        Me.btnGenerateCoc = New System.Windows.Forms.Button()
        Me.btnSaveCoc = New System.Windows.Forms.Button()
        Me.LinkLabelUlReport = New System.Windows.Forms.LinkLabel()
        Me.txtbulkpath = New System.Windows.Forms.TextBox()
        Me.BtnBrows = New System.Windows.Forms.Button()
        Me.BtnLoad = New System.Windows.Forms.Button()
        Me.txtScanBoxID = New System.Windows.Forms.TextBox()
        Me.LabelDespQty = New System.Windows.Forms.Label()
        Me.isrmverified = New System.Windows.Forms.TextBox()
        Me.BtnBulkLoadBoxIds = New System.Windows.Forms.Button()
        DespatchNumberLabel = New System.Windows.Forms.Label()
        ShipmentDateLabel = New System.Windows.Forms.Label()
        CustomerNameLabel = New System.Windows.Forms.Label()
        CustomerAddressLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        PurchaseOrderNumberLabel = New System.Windows.Forms.Label()
        CustomerBomRevLabel = New System.Windows.Forms.Label()
        CustomerBomAmendmentLabel = New System.Windows.Forms.Label()
        DataPackRevLabel = New System.Windows.Forms.Label()
        AssemblyDrawingRevNoLabel = New System.Windows.Forms.Label()
        AssemblyDrawingNoLabel = New System.Windows.Forms.Label()
        RemarksLabel = New System.Windows.Forms.Label()
        ReviewedOrCertifiedByLabel = New System.Windows.Forms.Label()
        ReviewedOrCertifiedDateLabel = New System.Windows.Forms.Label()
        CocFormatNumberLabel = New System.Windows.Forms.Label()
        DelegatedSourceInspectorLabel = New System.Windows.Forms.Label()
        ApprovedByLabel = New System.Windows.Forms.Label()
        ApprovedDateLabel = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        InvoiceNumberLabel = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        Label6 = New System.Windows.Forms.Label()
        Label7 = New System.Windows.Forms.Label()
        DespatchQtyLabel = New System.Windows.Forms.Label()
        Label9 = New System.Windows.Forms.Label()
        SubmittedByLabel = New System.Windows.Forms.Label()
        SubmittedDateLabel = New System.Windows.Forms.Label()
        SecondApprovalByLabel = New System.Windows.Forms.Label()
        SecondApprovalDateLabel = New System.Windows.Forms.Label()
        WorkOrderLabel = New System.Windows.Forms.Label()
        lblsubassQty = New System.Windows.Forms.Label()
        LblSubassembly = New System.Windows.Forms.Label()
        Label10 = New System.Windows.Forms.Label()
        Label11 = New System.Windows.Forms.Label()
        Label12 = New System.Windows.Forms.Label()
        CType(Me.DataSetDespatch, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DespatchBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DespatchBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DespatchBindingNavigator.SuspendLayout()
        CType(Me.CustomersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DespatchSerialNumbersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DespatchSerialNumbersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DespatchNumberLabel
        '
        DespatchNumberLabel.AutoSize = True
        DespatchNumberLabel.Location = New System.Drawing.Point(55, 10)
        DespatchNumberLabel.Name = "DespatchNumberLabel"
        DespatchNumberLabel.Size = New System.Drawing.Size(96, 13)
        DespatchNumberLabel.TabIndex = 3
        DespatchNumberLabel.Text = "Despatch Number:"
        '
        'ShipmentDateLabel
        '
        ShipmentDateLabel.AutoSize = True
        ShipmentDateLabel.Location = New System.Drawing.Point(71, 36)
        ShipmentDateLabel.Name = "ShipmentDateLabel"
        ShipmentDateLabel.Size = New System.Drawing.Size(80, 13)
        ShipmentDateLabel.TabIndex = 5
        ShipmentDateLabel.Text = "Shipment Date:"
        '
        'CustomerNameLabel
        '
        CustomerNameLabel.AutoSize = True
        CustomerNameLabel.Location = New System.Drawing.Point(66, 62)
        CustomerNameLabel.Name = "CustomerNameLabel"
        CustomerNameLabel.Size = New System.Drawing.Size(85, 13)
        CustomerNameLabel.TabIndex = 7
        CustomerNameLabel.Text = "Customer Name:"
        '
        'CustomerAddressLabel
        '
        CustomerAddressLabel.AutoSize = True
        CustomerAddressLabel.Location = New System.Drawing.Point(56, 88)
        CustomerAddressLabel.Name = "CustomerAddressLabel"
        CustomerAddressLabel.Size = New System.Drawing.Size(95, 13)
        CustomerAddressLabel.TabIndex = 9
        CustomerAddressLabel.Text = "Customer Address:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(68, 179)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 11
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(40, 205)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 13
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'PurchaseOrderNumberLabel
        '
        PurchaseOrderNumberLabel.AutoSize = True
        PurchaseOrderNumberLabel.Location = New System.Drawing.Point(19, 231)
        PurchaseOrderNumberLabel.Name = "PurchaseOrderNumberLabel"
        PurchaseOrderNumberLabel.Size = New System.Drawing.Size(124, 13)
        PurchaseOrderNumberLabel.TabIndex = 15
        PurchaseOrderNumberLabel.Text = "Purchase Order Number:"
        '
        'CustomerBomRevLabel
        '
        CustomerBomRevLabel.AutoSize = True
        CustomerBomRevLabel.Location = New System.Drawing.Point(42, 283)
        CustomerBomRevLabel.Name = "CustomerBomRevLabel"
        CustomerBomRevLabel.Size = New System.Drawing.Size(101, 13)
        CustomerBomRevLabel.TabIndex = 17
        CustomerBomRevLabel.Text = "Customer Bom Rev:"
        '
        'CustomerBomAmendmentLabel
        '
        CustomerBomAmendmentLabel.AutoSize = True
        CustomerBomAmendmentLabel.Location = New System.Drawing.Point(6, 309)
        CustomerBomAmendmentLabel.Name = "CustomerBomAmendmentLabel"
        CustomerBomAmendmentLabel.Size = New System.Drawing.Size(137, 13)
        CustomerBomAmendmentLabel.TabIndex = 19
        CustomerBomAmendmentLabel.Text = "Customer Bom Amendment:"
        '
        'DataPackRevLabel
        '
        DataPackRevLabel.AutoSize = True
        DataPackRevLabel.Location = New System.Drawing.Point(59, 335)
        DataPackRevLabel.Name = "DataPackRevLabel"
        DataPackRevLabel.Size = New System.Drawing.Size(84, 13)
        DataPackRevLabel.TabIndex = 21
        DataPackRevLabel.Text = "Data Pack Rev:"
        '
        'AssemblyDrawingRevNoLabel
        '
        AssemblyDrawingRevNoLabel.AutoSize = True
        AssemblyDrawingRevNoLabel.Location = New System.Drawing.Point(7, 361)
        AssemblyDrawingRevNoLabel.Name = "AssemblyDrawingRevNoLabel"
        AssemblyDrawingRevNoLabel.Size = New System.Drawing.Size(136, 13)
        AssemblyDrawingRevNoLabel.TabIndex = 23
        AssemblyDrawingRevNoLabel.Text = "Assembly Drawing Rev No:"
        '
        'AssemblyDrawingNoLabel
        '
        AssemblyDrawingNoLabel.AutoSize = True
        AssemblyDrawingNoLabel.Location = New System.Drawing.Point(232, 361)
        AssemblyDrawingNoLabel.Name = "AssemblyDrawingNoLabel"
        AssemblyDrawingNoLabel.Size = New System.Drawing.Size(113, 13)
        AssemblyDrawingNoLabel.TabIndex = 25
        AssemblyDrawingNoLabel.Text = "Assembly Drawing No:"
        '
        'RemarksLabel
        '
        RemarksLabel.AutoSize = True
        RemarksLabel.Location = New System.Drawing.Point(12, 535)
        RemarksLabel.Name = "RemarksLabel"
        RemarksLabel.Size = New System.Drawing.Size(52, 13)
        RemarksLabel.TabIndex = 27
        RemarksLabel.Text = "Remarks:"
        '
        'ReviewedOrCertifiedByLabel
        '
        ReviewedOrCertifiedByLabel.AutoSize = True
        ReviewedOrCertifiedByLabel.Location = New System.Drawing.Point(14, 587)
        ReviewedOrCertifiedByLabel.Name = "ReviewedOrCertifiedByLabel"
        ReviewedOrCertifiedByLabel.Size = New System.Drawing.Size(122, 13)
        ReviewedOrCertifiedByLabel.TabIndex = 29
        ReviewedOrCertifiedByLabel.Text = "Reviewed / Certified By:"
        '
        'ReviewedOrCertifiedDateLabel
        '
        ReviewedOrCertifiedDateLabel.AutoSize = True
        ReviewedOrCertifiedDateLabel.Location = New System.Drawing.Point(12, 613)
        ReviewedOrCertifiedDateLabel.Name = "ReviewedOrCertifiedDateLabel"
        ReviewedOrCertifiedDateLabel.Size = New System.Drawing.Size(133, 13)
        ReviewedOrCertifiedDateLabel.TabIndex = 31
        ReviewedOrCertifiedDateLabel.Text = "Reviewed / Certified Date:"
        '
        'CocFormatNumberLabel
        '
        CocFormatNumberLabel.AutoSize = True
        CocFormatNumberLabel.Location = New System.Drawing.Point(607, 8)
        CocFormatNumberLabel.Name = "CocFormatNumberLabel"
        CocFormatNumberLabel.Size = New System.Drawing.Size(96, 13)
        CocFormatNumberLabel.TabIndex = 33
        CocFormatNumberLabel.Text = "CoC Format Name:"
        '
        'DelegatedSourceInspectorLabel
        '
        DelegatedSourceInspectorLabel.AutoSize = True
        DelegatedSourceInspectorLabel.Location = New System.Drawing.Point(14, 561)
        DelegatedSourceInspectorLabel.Name = "DelegatedSourceInspectorLabel"
        DelegatedSourceInspectorLabel.Size = New System.Drawing.Size(143, 13)
        DelegatedSourceInspectorLabel.TabIndex = 35
        DelegatedSourceInspectorLabel.Text = "Delegated Source Inspector:"
        '
        'ApprovedByLabel
        '
        ApprovedByLabel.AutoSize = True
        ApprovedByLabel.Location = New System.Drawing.Point(509, 583)
        ApprovedByLabel.Name = "ApprovedByLabel"
        ApprovedByLabel.Size = New System.Drawing.Size(71, 13)
        ApprovedByLabel.TabIndex = 37
        ApprovedByLabel.Text = "Approved By:"
        '
        'ApprovedDateLabel
        '
        ApprovedDateLabel.AutoSize = True
        ApprovedDateLabel.Location = New System.Drawing.Point(512, 606)
        ApprovedDateLabel.Name = "ApprovedDateLabel"
        ApprovedDateLabel.Size = New System.Drawing.Size(82, 13)
        ApprovedDateLabel.TabIndex = 39
        ApprovedDateLabel.Text = "Approved Date:"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(266, 51)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(85, 13)
        Label1.TabIndex = 42
        Label1.Text = "Customer Name:"
        AddHandler Label1.Click, AddressOf Me.Label1_Click
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(498, 51)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(124, 13)
        Label2.TabIndex = 44
        Label2.Text = "Purchase Order Number:"
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(10, 51)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(229, 13)
        Label3.TabIndex = 46
        Label3.Text = "Scan a serial number to update product details:"
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(495, 141)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(104, 13)
        Label4.TabIndex = 52
        Label4.Text = "Scan Serial Number:"
        '
        'InvoiceNumberLabel
        '
        InvoiceNumberLabel.AutoSize = True
        InvoiceNumberLabel.Location = New System.Drawing.Point(58, 257)
        InvoiceNumberLabel.Name = "InvoiceNumberLabel"
        InvoiceNumberLabel.Size = New System.Drawing.Size(85, 13)
        InvoiceNumberLabel.TabIndex = 26
        InvoiceNumberLabel.Text = "Invoice Number:"
        '
        'Label5
        '
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(10, 7)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(80, 13)
        Label5.TabIndex = 50
        Label5.Text = "Select Product:"
        '
        'Label6
        '
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(444, 7)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(69, 13)
        Label6.TabIndex = 52
        Label6.Text = "Filter Product"
        '
        'Label7
        '
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(628, 51)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(85, 13)
        Label7.TabIndex = 53
        Label7.Text = "Invoice Number:"
        '
        'DespatchQtyLabel
        '
        DespatchQtyLabel.AutoSize = True
        DespatchQtyLabel.Location = New System.Drawing.Point(319, 235)
        DespatchQtyLabel.Name = "DespatchQtyLabel"
        DespatchQtyLabel.Size = New System.Drawing.Size(75, 13)
        DespatchQtyLabel.TabIndex = 26
        DespatchQtyLabel.Text = "Despatch Qty:"
        '
        'Label9
        '
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(714, 51)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(26, 13)
        Label9.TabIndex = 54
        Label9.Text = "Qty:"
        '
        'SubmittedByLabel
        '
        SubmittedByLabel.AutoSize = True
        SubmittedByLabel.Location = New System.Drawing.Point(319, 257)
        SubmittedByLabel.Name = "SubmittedByLabel"
        SubmittedByLabel.Size = New System.Drawing.Size(72, 13)
        SubmittedByLabel.TabIndex = 28
        SubmittedByLabel.Text = "Submitted By:"
        '
        'SubmittedDateLabel
        '
        SubmittedDateLabel.AutoSize = True
        SubmittedDateLabel.Location = New System.Drawing.Point(319, 306)
        SubmittedDateLabel.Name = "SubmittedDateLabel"
        SubmittedDateLabel.Size = New System.Drawing.Size(83, 13)
        SubmittedDateLabel.TabIndex = 30
        SubmittedDateLabel.Text = "Submitted Date:"
        '
        'SecondApprovalByLabel
        '
        SecondApprovalByLabel.AutoSize = True
        SecondApprovalByLabel.Location = New System.Drawing.Point(375, 565)
        SecondApprovalByLabel.Name = "SecondApprovalByLabel"
        SecondApprovalByLabel.Size = New System.Drawing.Size(71, 13)
        SecondApprovalByLabel.TabIndex = 60
        SecondApprovalByLabel.Text = "Approved By:"
        SecondApprovalByLabel.Visible = False
        '
        'SecondApprovalDateLabel
        '
        SecondApprovalDateLabel.AutoSize = True
        SecondApprovalDateLabel.Location = New System.Drawing.Point(641, 561)
        SecondApprovalDateLabel.Name = "SecondApprovalDateLabel"
        SecondApprovalDateLabel.Size = New System.Drawing.Size(82, 13)
        SecondApprovalDateLabel.TabIndex = 61
        SecondApprovalDateLabel.Text = "Approved Date:"
        SecondApprovalDateLabel.Visible = False
        '
        'WorkOrderLabel
        '
        WorkOrderLabel.AutoSize = True
        WorkOrderLabel.Location = New System.Drawing.Point(571, 26)
        WorkOrderLabel.Name = "WorkOrderLabel"
        WorkOrderLabel.Size = New System.Drawing.Size(65, 13)
        WorkOrderLabel.TabIndex = 33
        WorkOrderLabel.Text = "Work Order:"
        '
        'lblsubassQty
        '
        lblsubassQty.AutoSize = True
        lblsubassQty.Location = New System.Drawing.Point(775, 51)
        lblsubassQty.Name = "lblsubassQty"
        lblsubassQty.Size = New System.Drawing.Size(91, 13)
        lblsubassQty.TabIndex = 62
        lblsubassQty.Text = "Subassembly Qty:"
        '
        'LblSubassembly
        '
        LblSubassembly.AutoSize = True
        LblSubassembly.Location = New System.Drawing.Point(822, 7)
        LblSubassembly.Name = "LblSubassembly"
        LblSubassembly.Size = New System.Drawing.Size(98, 13)
        LblSubassembly.TabIndex = 61
        LblSubassembly.Text = "SubAssembly Part :"
        '
        'Label10
        '
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(311, 147)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(91, 13)
        Label10.TabIndex = 38
        Label10.Text = "Subassembly Qty:"
        '
        'Label11
        '
        Label11.AutoSize = True
        Label11.Location = New System.Drawing.Point(10, 147)
        Label11.Name = "Label11"
        Label11.Size = New System.Drawing.Size(98, 13)
        Label11.TabIndex = 36
        Label11.Text = "SubAssembly Part :"
        '
        'Label12
        '
        Label12.AutoSize = True
        Label12.Location = New System.Drawing.Point(495, 167)
        Label12.Name = "Label12"
        Label12.Size = New System.Drawing.Size(70, 13)
        Label12.TabIndex = 71
        Label12.Text = "Scan Box ID:"
        '
        'DataSetDespatch
        '
        Me.DataSetDespatch.DataSetName = "DataSetDespatch"
        Me.DataSetDespatch.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DespatchBindingSource
        '
        Me.DespatchBindingSource.DataMember = "Despatch"
        Me.DespatchBindingSource.DataSource = Me.DataSetDespatch
        '
        'DespatchTableAdapter
        '
        Me.DespatchTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.CustomersTableAdapter = Nothing
        Me.TableAdapterManager.DespatchSerialNumbersTableAdapter = Nothing
        Me.TableAdapterManager.DespatchTableAdapter = Me.DespatchTableAdapter
        Me.TableAdapterManager.ForecastCustNameListTableAdapter = Nothing
        Me.TableAdapterManager.ForecastPeriodTableAdapter = Nothing
        Me.TableAdapterManager.ForecastQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetDespatchTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'DespatchBindingNavigator
        '
        Me.DespatchBindingNavigator.AddNewItem = Nothing
        Me.DespatchBindingNavigator.BindingSource = Me.DespatchBindingSource
        Me.DespatchBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.DespatchBindingNavigator.DeleteItem = Nothing
        Me.DespatchBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.DespatchBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.DespatchBindingNavigatorSaveItem})
        Me.DespatchBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.DespatchBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.DespatchBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.DespatchBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.DespatchBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.DespatchBindingNavigator.Name = "DespatchBindingNavigator"
        Me.DespatchBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.DespatchBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.DespatchBindingNavigator.Size = New System.Drawing.Size(1033, 31)
        Me.DespatchBindingNavigator.TabIndex = 0
        Me.DespatchBindingNavigator.Text = "BindingNavigator1"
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
        'DespatchBindingNavigatorSaveItem
        '
        Me.DespatchBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.DespatchBindingNavigatorSaveItem.Image = CType(resources.GetObject("DespatchBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.DespatchBindingNavigatorSaveItem.Name = "DespatchBindingNavigatorSaveItem"
        Me.DespatchBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.DespatchBindingNavigatorSaveItem.Text = "Save Data"
        '
        'DespatchIDTextBox
        '
        Me.DespatchIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "DespatchID", True))
        Me.DespatchIDTextBox.Location = New System.Drawing.Point(528, 197)
        Me.DespatchIDTextBox.Name = "DespatchIDTextBox"
        Me.DespatchIDTextBox.Size = New System.Drawing.Size(49, 20)
        Me.DespatchIDTextBox.TabIndex = 2
        Me.DespatchIDTextBox.TabStop = False
        '
        'DespatchNumberTextBox
        '
        Me.DespatchNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "DespatchNumber", True))
        Me.DespatchNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DespatchNumberTextBox.Location = New System.Drawing.Point(157, 7)
        Me.DespatchNumberTextBox.Name = "DespatchNumberTextBox"
        Me.DespatchNumberTextBox.ReadOnly = True
        Me.DespatchNumberTextBox.Size = New System.Drawing.Size(79, 20)
        Me.DespatchNumberTextBox.TabIndex = 4
        '
        'ShipmentDateTextBox
        '
        Me.ShipmentDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "ShipmentDate", True))
        Me.ShipmentDateTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ShipmentDateTextBox.Location = New System.Drawing.Point(157, 33)
        Me.ShipmentDateTextBox.Name = "ShipmentDateTextBox"
        Me.ShipmentDateTextBox.ReadOnly = True
        Me.ShipmentDateTextBox.Size = New System.Drawing.Size(133, 20)
        Me.ShipmentDateTextBox.TabIndex = 6
        '
        'CustomerAddressTextBox
        '
        Me.CustomerAddressTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "CustomerAddress", True))
        Me.CustomerAddressTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CustomerAddressTextBox.Location = New System.Drawing.Point(157, 85)
        Me.CustomerAddressTextBox.Multiline = True
        Me.CustomerAddressTextBox.Name = "CustomerAddressTextBox"
        Me.CustomerAddressTextBox.ReadOnly = True
        Me.CustomerAddressTextBox.Size = New System.Drawing.Size(267, 53)
        Me.CustomerAddressTextBox.TabIndex = 10
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(149, 176)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(199, 20)
        Me.ProductCodeTextBox.TabIndex = 12
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(149, 202)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(267, 20)
        Me.ProductDescriptionTextBox.TabIndex = 14
        '
        'PurchaseOrderNumberTextBox
        '
        Me.PurchaseOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "PurchaseOrderNumber", True))
        Me.PurchaseOrderNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PurchaseOrderNumberTextBox.Location = New System.Drawing.Point(149, 228)
        Me.PurchaseOrderNumberTextBox.Name = "PurchaseOrderNumberTextBox"
        Me.PurchaseOrderNumberTextBox.ReadOnly = True
        Me.PurchaseOrderNumberTextBox.Size = New System.Drawing.Size(156, 20)
        Me.PurchaseOrderNumberTextBox.TabIndex = 16
        '
        'CustomerBomRevTextBox
        '
        Me.CustomerBomRevTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "CustomerBomRev", True))
        Me.CustomerBomRevTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CustomerBomRevTextBox.Location = New System.Drawing.Point(149, 280)
        Me.CustomerBomRevTextBox.Name = "CustomerBomRevTextBox"
        Me.CustomerBomRevTextBox.ReadOnly = True
        Me.CustomerBomRevTextBox.Size = New System.Drawing.Size(79, 20)
        Me.CustomerBomRevTextBox.TabIndex = 18
        '
        'CustomerBomAmendmentTextBox
        '
        Me.CustomerBomAmendmentTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "CustomerBomAmendment", True))
        Me.CustomerBomAmendmentTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CustomerBomAmendmentTextBox.Location = New System.Drawing.Point(149, 306)
        Me.CustomerBomAmendmentTextBox.Name = "CustomerBomAmendmentTextBox"
        Me.CustomerBomAmendmentTextBox.ReadOnly = True
        Me.CustomerBomAmendmentTextBox.Size = New System.Drawing.Size(100, 20)
        Me.CustomerBomAmendmentTextBox.TabIndex = 20
        '
        'DataPackRevTextBox
        '
        Me.DataPackRevTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "DataPackRev", True))
        Me.DataPackRevTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataPackRevTextBox.Location = New System.Drawing.Point(149, 332)
        Me.DataPackRevTextBox.Name = "DataPackRevTextBox"
        Me.DataPackRevTextBox.ReadOnly = True
        Me.DataPackRevTextBox.Size = New System.Drawing.Size(79, 20)
        Me.DataPackRevTextBox.TabIndex = 22
        '
        'AssemblyDrawingRevNoTextBox
        '
        Me.AssemblyDrawingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "AssemblyDrawingRevNo", True))
        Me.AssemblyDrawingRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AssemblyDrawingRevNoTextBox.Location = New System.Drawing.Point(149, 358)
        Me.AssemblyDrawingRevNoTextBox.Name = "AssemblyDrawingRevNoTextBox"
        Me.AssemblyDrawingRevNoTextBox.ReadOnly = True
        Me.AssemblyDrawingRevNoTextBox.Size = New System.Drawing.Size(79, 20)
        Me.AssemblyDrawingRevNoTextBox.TabIndex = 24
        '
        'AssemblyDrawingNoTextBox
        '
        Me.AssemblyDrawingNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "AssemblyDrawingNo", True))
        Me.AssemblyDrawingNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AssemblyDrawingNoTextBox.Location = New System.Drawing.Point(351, 358)
        Me.AssemblyDrawingNoTextBox.Name = "AssemblyDrawingNoTextBox"
        Me.AssemblyDrawingNoTextBox.ReadOnly = True
        Me.AssemblyDrawingNoTextBox.Size = New System.Drawing.Size(117, 20)
        Me.AssemblyDrawingNoTextBox.TabIndex = 26
        '
        'RemarksTextBox
        '
        Me.RemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "Remarks", True))
        Me.RemarksTextBox.Location = New System.Drawing.Point(163, 532)
        Me.RemarksTextBox.Name = "RemarksTextBox"
        Me.RemarksTextBox.Size = New System.Drawing.Size(283, 20)
        Me.RemarksTextBox.TabIndex = 28
        '
        'ReviewedOrCertifiedByTextBox
        '
        Me.ReviewedOrCertifiedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "ReviewedOrCertifiedBy", True))
        Me.ReviewedOrCertifiedByTextBox.Location = New System.Drawing.Point(163, 584)
        Me.ReviewedOrCertifiedByTextBox.Name = "ReviewedOrCertifiedByTextBox"
        Me.ReviewedOrCertifiedByTextBox.ReadOnly = True
        Me.ReviewedOrCertifiedByTextBox.Size = New System.Drawing.Size(114, 20)
        Me.ReviewedOrCertifiedByTextBox.TabIndex = 30
        Me.ReviewedOrCertifiedByTextBox.TabStop = False
        '
        'ReviewedOrCertifiedDateTextBox
        '
        Me.ReviewedOrCertifiedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "ReviewedOrCertifiedDate", True))
        Me.ReviewedOrCertifiedDateTextBox.Location = New System.Drawing.Point(162, 610)
        Me.ReviewedOrCertifiedDateTextBox.Name = "ReviewedOrCertifiedDateTextBox"
        Me.ReviewedOrCertifiedDateTextBox.ReadOnly = True
        Me.ReviewedOrCertifiedDateTextBox.Size = New System.Drawing.Size(189, 20)
        Me.ReviewedOrCertifiedDateTextBox.TabIndex = 32
        Me.ReviewedOrCertifiedDateTextBox.TabStop = False
        '
        'DelegatedSourceInspectorTextBox
        '
        Me.DelegatedSourceInspectorTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "DelegatedSourceInspector", True))
        Me.DelegatedSourceInspectorTextBox.Location = New System.Drawing.Point(163, 558)
        Me.DelegatedSourceInspectorTextBox.Name = "DelegatedSourceInspectorTextBox"
        Me.DelegatedSourceInspectorTextBox.Size = New System.Drawing.Size(188, 20)
        Me.DelegatedSourceInspectorTextBox.TabIndex = 36
        '
        'ApprovedByTextBox
        '
        Me.ApprovedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "ApprovedBy", True))
        Me.ApprovedByTextBox.Location = New System.Drawing.Point(602, 580)
        Me.ApprovedByTextBox.Name = "ApprovedByTextBox"
        Me.ApprovedByTextBox.ReadOnly = True
        Me.ApprovedByTextBox.Size = New System.Drawing.Size(149, 20)
        Me.ApprovedByTextBox.TabIndex = 38
        Me.ApprovedByTextBox.TabStop = False
        '
        'ApprovedDateTextBox
        '
        Me.ApprovedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "ApprovedDate", True))
        Me.ApprovedDateTextBox.Location = New System.Drawing.Point(605, 603)
        Me.ApprovedDateTextBox.Name = "ApprovedDateTextBox"
        Me.ApprovedDateTextBox.ReadOnly = True
        Me.ApprovedDateTextBox.Size = New System.Drawing.Size(203, 20)
        Me.ApprovedDateTextBox.TabIndex = 40
        Me.ApprovedDateTextBox.TabStop = False
        '
        'CustomersBindingSource
        '
        Me.CustomersBindingSource.DataMember = "Customers"
        Me.CustomersBindingSource.DataSource = Me.DataSetDespatch
        '
        'CustomersTableAdapter
        '
        Me.CustomersTableAdapter.ClearBeforeFill = True
        '
        'CustomerNameTextBox
        '
        Me.CustomerNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "CustomerName", True))
        Me.CustomerNameTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CustomerNameTextBox.Location = New System.Drawing.Point(157, 59)
        Me.CustomerNameTextBox.Name = "CustomerNameTextBox"
        Me.CustomerNameTextBox.ReadOnly = True
        Me.CustomerNameTextBox.Size = New System.Drawing.Size(267, 20)
        Me.CustomerNameTextBox.TabIndex = 8
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.TxtSubassemblyQty)
        Me.Panel1.Controls.Add(Label10)
        Me.Panel1.Controls.Add(Label11)
        Me.Panel1.Controls.Add(Me.TxtSubassemblypart)
        Me.Panel1.Controls.Add(Me.btnSubmit)
        Me.Panel1.Controls.Add(SubmittedDateLabel)
        Me.Panel1.Controls.Add(Me.SubmittedDateTextBox)
        Me.Panel1.Controls.Add(SubmittedByLabel)
        Me.Panel1.Controls.Add(Me.SubmittedByTextBox)
        Me.Panel1.Controls.Add(DespatchQtyLabel)
        Me.Panel1.Controls.Add(Me.DespatchQtyTextBox)
        Me.Panel1.Controls.Add(InvoiceNumberLabel)
        Me.Panel1.Controls.Add(Me.InvoiceNumberTextBox)
        Me.Panel1.Controls.Add(Me.CustomerAddressTextBox)
        Me.Panel1.Controls.Add(Me.CustomerNameTextBox)
        Me.Panel1.Controls.Add(Me.ProductDescriptionTextBox)
        Me.Panel1.Controls.Add(CustomerBomRevLabel)
        Me.Panel1.Controls.Add(ProductDescriptionLabel)
        Me.Panel1.Controls.Add(Me.CustomerBomRevTextBox)
        Me.Panel1.Controls.Add(CustomerBomAmendmentLabel)
        Me.Panel1.Controls.Add(DespatchNumberLabel)
        Me.Panel1.Controls.Add(Me.CustomerBomAmendmentTextBox)
        Me.Panel1.Controls.Add(CustomerNameLabel)
        Me.Panel1.Controls.Add(DataPackRevLabel)
        Me.Panel1.Controls.Add(Me.AssemblyDrawingNoTextBox)
        Me.Panel1.Controls.Add(CustomerAddressLabel)
        Me.Panel1.Controls.Add(ProductCodeLabel)
        Me.Panel1.Controls.Add(Me.DataPackRevTextBox)
        Me.Panel1.Controls.Add(Me.DespatchNumberTextBox)
        Me.Panel1.Controls.Add(AssemblyDrawingRevNoLabel)
        Me.Panel1.Controls.Add(Me.ProductCodeTextBox)
        Me.Panel1.Controls.Add(Me.ShipmentDateTextBox)
        Me.Panel1.Controls.Add(AssemblyDrawingNoLabel)
        Me.Panel1.Controls.Add(Me.AssemblyDrawingRevNoTextBox)
        Me.Panel1.Controls.Add(PurchaseOrderNumberLabel)
        Me.Panel1.Controls.Add(Me.PurchaseOrderNumberTextBox)
        Me.Panel1.Controls.Add(ShipmentDateLabel)
        Me.Panel1.Location = New System.Drawing.Point(12, 141)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(477, 388)
        Me.Panel1.TabIndex = 41
        '
        'TxtSubassemblyQty
        '
        Me.TxtSubassemblyQty.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "SubassemblyQty", True))
        Me.TxtSubassemblyQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSubassemblyQty.Location = New System.Drawing.Point(408, 144)
        Me.TxtSubassemblyQty.Name = "TxtSubassemblyQty"
        Me.TxtSubassemblyQty.ReadOnly = True
        Me.TxtSubassemblyQty.Size = New System.Drawing.Size(54, 20)
        Me.TxtSubassemblyQty.TabIndex = 39
        '
        'TxtSubassemblypart
        '
        Me.TxtSubassemblypart.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "Subassesmbly", True))
        Me.TxtSubassemblypart.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSubassemblypart.Location = New System.Drawing.Point(110, 144)
        Me.TxtSubassemblypart.Name = "TxtSubassemblypart"
        Me.TxtSubassemblypart.ReadOnly = True
        Me.TxtSubassemblypart.Size = New System.Drawing.Size(195, 20)
        Me.TxtSubassemblypart.TabIndex = 37
        '
        'btnSubmit
        '
        Me.btnSubmit.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnSubmit.Location = New System.Drawing.Point(256, 283)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(49, 23)
        Me.btnSubmit.TabIndex = 31
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = False
        '
        'SubmittedDateTextBox
        '
        Me.SubmittedDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "SubmittedDate", True))
        Me.SubmittedDateTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SubmittedDateTextBox.Location = New System.Drawing.Point(322, 322)
        Me.SubmittedDateTextBox.Name = "SubmittedDateTextBox"
        Me.SubmittedDateTextBox.ReadOnly = True
        Me.SubmittedDateTextBox.Size = New System.Drawing.Size(116, 20)
        Me.SubmittedDateTextBox.TabIndex = 26
        '
        'SubmittedByTextBox
        '
        Me.SubmittedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "SubmittedBy", True))
        Me.SubmittedByTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SubmittedByTextBox.Location = New System.Drawing.Point(322, 273)
        Me.SubmittedByTextBox.Name = "SubmittedByTextBox"
        Me.SubmittedByTextBox.ReadOnly = True
        Me.SubmittedByTextBox.Size = New System.Drawing.Size(116, 20)
        Me.SubmittedByTextBox.TabIndex = 26
        '
        'DespatchQtyTextBox
        '
        Me.DespatchQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "DespatchQty", True))
        Me.DespatchQtyTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DespatchQtyTextBox.Location = New System.Drawing.Point(396, 232)
        Me.DespatchQtyTextBox.Name = "DespatchQtyTextBox"
        Me.DespatchQtyTextBox.ReadOnly = True
        Me.DespatchQtyTextBox.Size = New System.Drawing.Size(66, 20)
        Me.DespatchQtyTextBox.TabIndex = 17
        '
        'InvoiceNumberTextBox
        '
        Me.InvoiceNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "InvoiceNumber", True))
        Me.InvoiceNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InvoiceNumberTextBox.Location = New System.Drawing.Point(149, 254)
        Me.InvoiceNumberTextBox.Name = "InvoiceNumberTextBox"
        Me.InvoiceNumberTextBox.ReadOnly = True
        Me.InvoiceNumberTextBox.Size = New System.Drawing.Size(117, 20)
        Me.InvoiceNumberTextBox.TabIndex = 17
        '
        'WorkOrderTextBox
        '
        Me.WorkOrderTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "WorkOrder", True))
        Me.WorkOrderTextBox.Location = New System.Drawing.Point(638, 22)
        Me.WorkOrderTextBox.Name = "WorkOrderTextBox"
        Me.WorkOrderTextBox.Size = New System.Drawing.Size(179, 20)
        Me.WorkOrderTextBox.TabIndex = 34
        '
        'cmbCustName
        '
        Me.cmbCustName.DataSource = Me.CustomersBindingSource
        Me.cmbCustName.DisplayMember = "CustomerName"
        Me.cmbCustName.FormattingEnabled = True
        Me.cmbCustName.Location = New System.Drawing.Point(269, 67)
        Me.cmbCustName.Name = "cmbCustName"
        Me.cmbCustName.Size = New System.Drawing.Size(219, 21)
        Me.cmbCustName.TabIndex = 4
        Me.cmbCustName.ValueMember = "CustomerName"
        '
        'txtPurchaseOrderNb
        '
        Me.txtPurchaseOrderNb.Location = New System.Drawing.Point(501, 67)
        Me.txtPurchaseOrderNb.Name = "txtPurchaseOrderNb"
        Me.txtPurchaseOrderNb.Size = New System.Drawing.Size(121, 20)
        Me.txtPurchaseOrderNb.TabIndex = 5
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(13, 67)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(226, 20)
        Me.txtSerialNb.TabIndex = 3
        '
        'btnCreateDespNote
        '
        Me.btnCreateDespNote.Location = New System.Drawing.Point(868, 64)
        Me.btnCreateDespNote.Name = "btnCreateDespNote"
        Me.btnCreateDespNote.Size = New System.Drawing.Size(128, 23)
        Me.btnCreateDespNote.TabIndex = 8
        Me.btnCreateDespNote.Text = "Create Despatch Note"
        Me.btnCreateDespNote.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.subassemblyQtytxtbox)
        Me.Panel2.Controls.Add(lblsubassQty)
        Me.Panel2.Controls.Add(Me.Subassemblytextbox)
        Me.Panel2.Controls.Add(LblSubassembly)
        Me.Panel2.Controls.Add(WorkOrderLabel)
        Me.Panel2.Controls.Add(Me.WorkOrderTextBox)
        Me.Panel2.Controls.Add(Me.txtDespQty)
        Me.Panel2.Controls.Add(Label9)
        Me.Panel2.Controls.Add(Me.txtInvoiceNb)
        Me.Panel2.Controls.Add(Label7)
        Me.Panel2.Controls.Add(Label6)
        Me.Panel2.Controls.Add(Me.txtFilterPrd)
        Me.Panel2.Controls.Add(Label5)
        Me.Panel2.Controls.Add(Me.cmbProducts)
        Me.Panel2.Controls.Add(Me.btnCreateDespNote)
        Me.Panel2.Controls.Add(Me.txtSerialNb)
        Me.Panel2.Controls.Add(Me.txtPurchaseOrderNb)
        Me.Panel2.Controls.Add(Label2)
        Me.Panel2.Controls.Add(Label3)
        Me.Panel2.Controls.Add(Me.cmbCustName)
        Me.Panel2.Controls.Add(Label1)
        Me.Panel2.Location = New System.Drawing.Point(12, 35)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1010, 97)
        Me.Panel2.TabIndex = 49
        Me.Panel2.Visible = False
        '
        'subassemblyQtytxtbox
        '
        Me.subassemblyQtytxtbox.Location = New System.Drawing.Point(785, 66)
        Me.subassemblyQtytxtbox.Name = "subassemblyQtytxtbox"
        Me.subassemblyQtytxtbox.Size = New System.Drawing.Size(62, 20)
        Me.subassemblyQtytxtbox.TabIndex = 60
        '
        'Subassemblytextbox
        '
        Me.Subassemblytextbox.Location = New System.Drawing.Point(823, 24)
        Me.Subassemblytextbox.Name = "Subassemblytextbox"
        Me.Subassemblytextbox.Size = New System.Drawing.Size(171, 20)
        Me.Subassemblytextbox.TabIndex = 59
        '
        'txtDespQty
        '
        Me.txtDespQty.Location = New System.Drawing.Point(717, 67)
        Me.txtDespQty.Name = "txtDespQty"
        Me.txtDespQty.Size = New System.Drawing.Size(58, 20)
        Me.txtDespQty.TabIndex = 7
        '
        'txtInvoiceNb
        '
        Me.txtInvoiceNb.Location = New System.Drawing.Point(631, 67)
        Me.txtInvoiceNb.Name = "txtInvoiceNb"
        Me.txtInvoiceNb.Size = New System.Drawing.Size(82, 20)
        Me.txtInvoiceNb.TabIndex = 6
        '
        'txtFilterPrd
        '
        Me.txtFilterPrd.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtFilterPrd.Location = New System.Drawing.Point(447, 24)
        Me.txtFilterPrd.Name = "txtFilterPrd"
        Me.txtFilterPrd.Size = New System.Drawing.Size(121, 20)
        Me.txtFilterPrd.TabIndex = 2
        '
        'cmbProducts
        '
        Me.cmbProducts.DataSource = Me.ProductsListBindingSource
        Me.cmbProducts.DisplayMember = "Prd"
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(13, 23)
        Me.cmbProducts.Name = "cmbProducts"
        Me.cmbProducts.Size = New System.Drawing.Size(431, 21)
        Me.cmbProducts.TabIndex = 1
        Me.cmbProducts.ValueMember = "ProductCode"
        '
        'ProductsListBindingSource
        '
        Me.ProductsListBindingSource.DataMember = "ProductsList"
        Me.ProductsListBindingSource.DataSource = Me.DataSetDespatch
        '
        'btnAddNewDesp
        '
        Me.btnAddNewDesp.Location = New System.Drawing.Point(248, 3)
        Me.btnAddNewDesp.Name = "btnAddNewDesp"
        Me.btnAddNewDesp.Size = New System.Drawing.Size(87, 23)
        Me.btnAddNewDesp.TabIndex = 50
        Me.btnAddNewDesp.Text = "Add New"
        Me.btnAddNewDesp.UseVisualStyleBackColor = True
        '
        'DespatchSerialNumbersBindingSource
        '
        Me.DespatchSerialNumbersBindingSource.DataMember = "DespatchSerialNumbers"
        Me.DespatchSerialNumbersBindingSource.DataSource = Me.DataSetDespatch
        '
        'DespatchSerialNumbersTableAdapter
        '
        Me.DespatchSerialNumbersTableAdapter.ClearBeforeFill = True
        '
        'DespatchSerialNumbersDataGridView
        '
        Me.DespatchSerialNumbersDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DespatchSerialNumbersDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DespatchSerialNumbersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DespatchSerialNumbersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DespatchID, Me.SerialNumber, Me.CustomerSerialNumber, Me.ConcessionNumber})
        Me.DespatchSerialNumbersDataGridView.DataSource = Me.DespatchSerialNumbersBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DespatchSerialNumbersDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.DespatchSerialNumbersDataGridView.Location = New System.Drawing.Point(494, 197)
        Me.DespatchSerialNumbersDataGridView.Name = "DespatchSerialNumbersDataGridView"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DespatchSerialNumbersDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DespatchSerialNumbersDataGridView.RowHeadersWidth = 62
        Me.DespatchSerialNumbersDataGridView.Size = New System.Drawing.Size(437, 332)
        Me.DespatchSerialNumbersDataGridView.TabIndex = 51
        '
        'DespatchID
        '
        Me.DespatchID.DataPropertyName = "DespatchID"
        Me.DespatchID.HeaderText = "DespatchID"
        Me.DespatchID.MinimumWidth = 8
        Me.DespatchID.Name = "DespatchID"
        Me.DespatchID.Visible = False
        Me.DespatchID.Width = 150
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Serial No."
        Me.SerialNumber.MinimumWidth = 8
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.ReadOnly = True
        Me.SerialNumber.Width = 150
        '
        'CustomerSerialNumber
        '
        Me.CustomerSerialNumber.DataPropertyName = "CustomerSerialNumber"
        Me.CustomerSerialNumber.HeaderText = "Customer Serial No."
        Me.CustomerSerialNumber.MinimumWidth = 8
        Me.CustomerSerialNumber.Name = "CustomerSerialNumber"
        Me.CustomerSerialNumber.ReadOnly = True
        Me.CustomerSerialNumber.Width = 150
        '
        'ConcessionNumber
        '
        Me.ConcessionNumber.DataPropertyName = "ConcessionNumber"
        Me.ConcessionNumber.HeaderText = "Concession No."
        Me.ConcessionNumber.MinimumWidth = 8
        Me.ConcessionNumber.Name = "ConcessionNumber"
        Me.ConcessionNumber.Width = 70
        '
        'txtScanSlNbToAdd
        '
        Me.txtScanSlNbToAdd.Location = New System.Drawing.Point(605, 138)
        Me.txtScanSlNbToAdd.Name = "txtScanSlNbToAdd"
        Me.txtScanSlNbToAdd.Size = New System.Drawing.Size(193, 20)
        Me.txtScanSlNbToAdd.TabIndex = 53
        '
        'btnReviewed
        '
        Me.btnReviewed.Location = New System.Drawing.Point(360, 608)
        Me.btnReviewed.Name = "btnReviewed"
        Me.btnReviewed.Size = New System.Drawing.Size(86, 23)
        Me.btnReviewed.TabIndex = 54
        Me.btnReviewed.Text = "Reviewed By"
        Me.btnReviewed.UseVisualStyleBackColor = True
        '
        'btnDeleteDespatch
        '
        Me.btnDeleteDespatch.BackColor = System.Drawing.Color.IndianRed
        Me.btnDeleteDespatch.ForeColor = System.Drawing.Color.White
        Me.btnDeleteDespatch.Location = New System.Drawing.Point(248, 608)
        Me.btnDeleteDespatch.Name = "btnDeleteDespatch"
        Me.btnDeleteDespatch.Size = New System.Drawing.Size(100, 23)
        Me.btnDeleteDespatch.TabIndex = 90
        Me.btnDeleteDespatch.Text = "Delete Despatch"
        Me.btnDeleteDespatch.UseVisualStyleBackColor = False
        Me.btnDeleteDespatch.Visible = False
        '
        'btnApprove
        '
        Me.btnApprove.Location = New System.Drawing.Point(814, 601)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(81, 23)
        Me.btnApprove.TabIndex = 55
        Me.btnApprove.Text = "Approved By"
        Me.btnApprove.UseVisualStyleBackColor = True
        '
        'ProductsListTableAdapter
        '
        Me.ProductsListTableAdapter.ClearBeforeFill = True
        '
        'txtFilterDespatchNote
        '
        Me.txtFilterDespatchNote.Location = New System.Drawing.Point(490, 5)
        Me.txtFilterDespatchNote.Name = "txtFilterDespatchNote"
        Me.txtFilterDespatchNote.Size = New System.Drawing.Size(91, 20)
        Me.txtFilterDespatchNote.TabIndex = 57
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(364, 8)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(122, 13)
        Me.Label8.TabIndex = 58
        Me.Label8.Text = "Find Despatch Note No."
        '
        'LinkLabelPreviewCoC
        '
        Me.LinkLabelPreviewCoC.AutoSize = True
        Me.LinkLabelPreviewCoC.Location = New System.Drawing.Point(811, 8)
        Me.LinkLabelPreviewCoC.Name = "LinkLabelPreviewCoC"
        Me.LinkLabelPreviewCoC.Size = New System.Drawing.Size(68, 13)
        Me.LinkLabelPreviewCoC.TabIndex = 59
        Me.LinkLabelPreviewCoC.TabStop = True
        Me.LinkLabelPreviewCoC.Text = "Preview CoC"
        '
        'CocFormatNumberTextBox
        '
        Me.CocFormatNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "CocFormatNumber", True))
        Me.CocFormatNumberTextBox.Location = New System.Drawing.Point(709, 5)
        Me.CocFormatNumberTextBox.Name = "CocFormatNumberTextBox"
        Me.CocFormatNumberTextBox.ReadOnly = True
        Me.CocFormatNumberTextBox.Size = New System.Drawing.Size(85, 20)
        Me.CocFormatNumberTextBox.TabIndex = 60
        '
        'SecondApprovalByTextBox
        '
        Me.SecondApprovalByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "SecondApprovalBy", True))
        Me.SecondApprovalByTextBox.Location = New System.Drawing.Point(486, 558)
        Me.SecondApprovalByTextBox.Name = "SecondApprovalByTextBox"
        Me.SecondApprovalByTextBox.ReadOnly = True
        Me.SecondApprovalByTextBox.Size = New System.Drawing.Size(149, 20)
        Me.SecondApprovalByTextBox.TabIndex = 61
        Me.SecondApprovalByTextBox.TabStop = False
        Me.SecondApprovalByTextBox.Visible = False
        '
        'SecondApprovalDateTextBox
        '
        Me.SecondApprovalDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "SecondApprovalDate", True))
        Me.SecondApprovalDateTextBox.Location = New System.Drawing.Point(732, 558)
        Me.SecondApprovalDateTextBox.Name = "SecondApprovalDateTextBox"
        Me.SecondApprovalDateTextBox.ReadOnly = True
        Me.SecondApprovalDateTextBox.Size = New System.Drawing.Size(205, 20)
        Me.SecondApprovalDateTextBox.TabIndex = 62
        Me.SecondApprovalDateTextBox.TabStop = False
        Me.SecondApprovalDateTextBox.Visible = False
        '
        'btnApproval2
        '
        Me.btnApproval2.Location = New System.Drawing.Point(943, 561)
        Me.btnApproval2.Name = "btnApproval2"
        Me.btnApproval2.Size = New System.Drawing.Size(75, 23)
        Me.btnApproval2.TabIndex = 63
        Me.btnApproval2.Text = "Approval 2"
        Me.btnApproval2.UseVisualStyleBackColor = True
        Me.btnApproval2.Visible = False
        '
        'btnUploadFai
        '
        Me.btnUploadFai.Location = New System.Drawing.Point(360, 633)
        Me.btnUploadFai.Name = "btnUploadFai"
        Me.btnUploadFai.Size = New System.Drawing.Size(95, 23)
        Me.btnUploadFai.TabIndex = 74
        Me.btnUploadFai.Text = "Upload FAI"
        Me.btnUploadFai.UseVisualStyleBackColor = True
        Me.btnUploadFai.Visible = False
        '
        'btnDownloadFai
        '
        Me.btnDownloadFai.Location = New System.Drawing.Point(460, 633)
        Me.btnDownloadFai.Name = "btnDownloadFai"
        Me.btnDownloadFai.Size = New System.Drawing.Size(100, 23)
        Me.btnDownloadFai.TabIndex = 78
        Me.btnDownloadFai.Text = "Download FAI"
        Me.btnDownloadFai.UseVisualStyleBackColor = True
        Me.btnDownloadFai.Visible = False
        '
        'btnApproveFai
        '
        Me.btnApproveFai.Location = New System.Drawing.Point(565, 633)
        Me.btnApproveFai.Name = "btnApproveFai"
        Me.btnApproveFai.Size = New System.Drawing.Size(95, 23)
        Me.btnApproveFai.TabIndex = 75
        Me.btnApproveFai.Text = "Approve FAI"
        Me.btnApproveFai.UseVisualStyleBackColor = True
        Me.btnApproveFai.Visible = False
        '
        'btnGenerateCoc
        '
        Me.btnGenerateCoc.Location = New System.Drawing.Point(665, 633)
        Me.btnGenerateCoc.Name = "btnGenerateCoc"
        Me.btnGenerateCoc.Size = New System.Drawing.Size(105, 23)
        Me.btnGenerateCoc.TabIndex = 76
        Me.btnGenerateCoc.Text = "Generate COC"
        Me.btnGenerateCoc.UseVisualStyleBackColor = True
        Me.btnGenerateCoc.Visible = False
        '
        'btnSaveCoc
        '
        Me.btnSaveCoc.Location = New System.Drawing.Point(775, 633)
        Me.btnSaveCoc.Name = "btnSaveCoc"
        Me.btnSaveCoc.Size = New System.Drawing.Size(95, 23)
        Me.btnSaveCoc.TabIndex = 77
        Me.btnSaveCoc.Text = "Save COC"
        Me.btnSaveCoc.UseVisualStyleBackColor = True
        Me.btnSaveCoc.Visible = False
        '
        'LinkLabelUlReport
        '
        Me.LinkLabelUlReport.AutoSize = True
        Me.LinkLabelUlReport.Location = New System.Drawing.Point(885, 8)
        Me.LinkLabelUlReport.Name = "LinkLabelUlReport"
        Me.LinkLabelUlReport.Size = New System.Drawing.Size(56, 13)
        Me.LinkLabelUlReport.TabIndex = 64
        Me.LinkLabelUlReport.TabStop = True
        Me.LinkLabelUlReport.Text = "UL Report"
        '
        'txtbulkpath
        '
        Me.txtbulkpath.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.txtbulkpath.Location = New System.Drawing.Point(494, 535)
        Me.txtbulkpath.Name = "txtbulkpath"
        Me.txtbulkpath.ReadOnly = True
        Me.txtbulkpath.Size = New System.Drawing.Size(281, 20)
        Me.txtbulkpath.TabIndex = 66
        '
        'BtnBrows
        '
        Me.BtnBrows.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnBrows.Location = New System.Drawing.Point(781, 533)
        Me.BtnBrows.Name = "BtnBrows"
        Me.BtnBrows.Size = New System.Drawing.Size(75, 22)
        Me.BtnBrows.TabIndex = 67
        Me.BtnBrows.Text = "Browse"
        Me.BtnBrows.UseVisualStyleBackColor = False
        '
        'BtnLoad
        '
        Me.BtnLoad.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnLoad.Location = New System.Drawing.Point(862, 533)
        Me.BtnLoad.Name = "BtnLoad"
        Me.BtnLoad.Size = New System.Drawing.Size(69, 23)
        Me.BtnLoad.TabIndex = 68
        Me.BtnLoad.Text = "Load"
        Me.BtnLoad.UseVisualStyleBackColor = False
        '
        'txtScanBoxID
        '
        Me.txtScanBoxID.Location = New System.Drawing.Point(605, 164)
        Me.txtScanBoxID.Name = "txtScanBoxID"
        Me.txtScanBoxID.Size = New System.Drawing.Size(193, 20)
        Me.txtScanBoxID.TabIndex = 72
        '
        'LabelDespQty
        '
        Me.LabelDespQty.AutoSize = True
        Me.LabelDespQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelDespQty.ForeColor = System.Drawing.Color.Red
        Me.LabelDespQty.Location = New System.Drawing.Point(804, 141)
        Me.LabelDespQty.Name = "LabelDespQty"
        Me.LabelDespQty.Size = New System.Drawing.Size(11, 13)
        Me.LabelDespQty.TabIndex = 56
        Me.LabelDespQty.Text = "-"
        '
        'isrmverified
        '
        Me.isrmverified.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DespatchBindingSource, "IsCustomerPOVerified", True))
        Me.isrmverified.Location = New System.Drawing.Point(935, 197)
        Me.isrmverified.Name = "isrmverified"
        Me.isrmverified.ReadOnly = True
        Me.isrmverified.Size = New System.Drawing.Size(72, 20)
        Me.isrmverified.TabIndex = 73
        '
        'BtnBulkLoadBoxIds
        '
        Me.BtnBulkLoadBoxIds.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnBulkLoadBoxIds.Location = New System.Drawing.Point(826, 161)
        Me.BtnBulkLoadBoxIds.Name = "BtnBulkLoadBoxIds"
        Me.BtnBulkLoadBoxIds.Size = New System.Drawing.Size(115, 23)
        Me.BtnBulkLoadBoxIds.TabIndex = 91
        Me.BtnBulkLoadBoxIds.Text = "Bulk Upload Box Id"
        Me.BtnBulkLoadBoxIds.UseVisualStyleBackColor = False
        '
        'FrmDespatch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1033, 663)
        Me.Controls.Add(Me.BtnBulkLoadBoxIds)
        Me.Controls.Add(Me.isrmverified)
        Me.Controls.Add(Me.txtScanBoxID)
        Me.Controls.Add(Label12)
        Me.Controls.Add(Me.BtnLoad)
        Me.Controls.Add(Me.BtnBrows)
        Me.Controls.Add(Me.txtbulkpath)
        Me.Controls.Add(Me.btnSaveCoc)
        Me.Controls.Add(Me.btnGenerateCoc)
        Me.Controls.Add(Me.btnApproveFai)
        Me.Controls.Add(Me.btnDownloadFai)
        Me.Controls.Add(Me.btnUploadFai)
        Me.Controls.Add(Me.LinkLabelUlReport)
        Me.Controls.Add(Me.btnApproval2)
        Me.Controls.Add(SecondApprovalDateLabel)
        Me.Controls.Add(Me.SecondApprovalDateTextBox)
        Me.Controls.Add(SecondApprovalByLabel)
        Me.Controls.Add(Me.SecondApprovalByTextBox)
        Me.Controls.Add(Me.CocFormatNumberTextBox)
        Me.Controls.Add(Me.LinkLabelPreviewCoC)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtFilterDespatchNote)
        Me.Controls.Add(Me.LabelDespQty)
        Me.Controls.Add(Me.btnApprove)
        Me.Controls.Add(Me.btnReviewed)
        Me.Controls.Add(Me.btnDeleteDespatch)
        Me.Controls.Add(Me.DespatchSerialNumbersDataGridView)
        Me.Controls.Add(Me.txtScanSlNbToAdd)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Me.btnAddNewDesp)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.RemarksTextBox)
        Me.Controls.Add(RemarksLabel)
        Me.Controls.Add(ReviewedOrCertifiedByLabel)
        Me.Controls.Add(Me.ReviewedOrCertifiedByTextBox)
        Me.Controls.Add(ReviewedOrCertifiedDateLabel)
        Me.Controls.Add(Me.ReviewedOrCertifiedDateTextBox)
        Me.Controls.Add(CocFormatNumberLabel)
        Me.Controls.Add(DelegatedSourceInspectorLabel)
        Me.Controls.Add(Me.DelegatedSourceInspectorTextBox)
        Me.Controls.Add(ApprovedByLabel)
        Me.Controls.Add(Me.ApprovedByTextBox)
        Me.Controls.Add(ApprovedDateLabel)
        Me.Controls.Add(Me.ApprovedDateTextBox)
        Me.Controls.Add(Me.DespatchBindingNavigator)
        Me.Controls.Add(Me.DespatchIDTextBox)
        Me.Name = "FrmDespatch"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Despatch"
        CType(Me.DataSetDespatch, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DespatchBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DespatchBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DespatchBindingNavigator.ResumeLayout(False)
        Me.DespatchBindingNavigator.PerformLayout()
        CType(Me.CustomersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DespatchSerialNumbersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DespatchSerialNumbersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetDespatch As SigmaEms.DataSetDespatch
    Friend WithEvents DespatchBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DespatchTableAdapter As SigmaEms.DataSetDespatchTableAdapters.DespatchTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetDespatchTableAdapters.TableAdapterManager
    Friend WithEvents DespatchBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents DespatchBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents DespatchIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DespatchNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ShipmentDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CustomerAddressTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PurchaseOrderNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CustomerBomRevTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CustomerBomAmendmentTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DataPackRevTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AssemblyDrawingRevNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AssemblyDrawingNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RemarksTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReviewedOrCertifiedByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReviewedOrCertifiedDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DelegatedSourceInspectorTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ApprovedByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ApprovedDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CustomersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomersTableAdapter As SigmaEms.DataSetDespatchTableAdapters.CustomersTableAdapter
    Friend WithEvents CustomerNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents cmbCustName As System.Windows.Forms.ComboBox
    Friend WithEvents txtPurchaseOrderNb As System.Windows.Forms.TextBox
    Friend WithEvents txtSerialNb As System.Windows.Forms.TextBox
    Friend WithEvents btnCreateDespNote As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnAddNewDesp As System.Windows.Forms.Button
    Friend WithEvents DespatchSerialNumbersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DespatchSerialNumbersTableAdapter As SigmaEms.DataSetDespatchTableAdapters.DespatchSerialNumbersTableAdapter
    Friend WithEvents DespatchSerialNumbersDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents txtScanSlNbToAdd As System.Windows.Forms.TextBox
    Friend WithEvents DespatchID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerSerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ConcessionNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnReviewed As System.Windows.Forms.Button
    Friend WithEvents btnApprove As System.Windows.Forms.Button
    Friend WithEvents btnDeleteDespatch As System.Windows.Forms.Button
    Friend WithEvents InvoiceNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents cmbProducts As System.Windows.Forms.ComboBox
    Friend WithEvents txtFilterPrd As System.Windows.Forms.TextBox
    Friend WithEvents txtInvoiceNb As System.Windows.Forms.TextBox
    Friend WithEvents ProductsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsListTableAdapter As SigmaEms.DataSetDespatchTableAdapters.ProductsListTableAdapter
    Friend WithEvents txtFilterDespatchNote As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents DespatchQtyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents txtDespQty As System.Windows.Forms.TextBox
    Friend WithEvents SubmittedDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SubmittedByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents btnSubmit As System.Windows.Forms.Button
    Friend WithEvents LinkLabelPreviewCoC As System.Windows.Forms.LinkLabel
    Friend WithEvents CocFormatNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SecondApprovalByTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SecondApprovalDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents btnApproval2 As System.Windows.Forms.Button
    Friend WithEvents LinkLabelUlReport As LinkLabel
    Friend WithEvents btnUploadFai As System.Windows.Forms.Button
    Friend WithEvents btnDownloadFai As System.Windows.Forms.Button
    Friend WithEvents btnApproveFai As System.Windows.Forms.Button
    Friend WithEvents btnGenerateCoc As System.Windows.Forms.Button
    Friend WithEvents btnSaveCoc As System.Windows.Forms.Button
    Friend WithEvents WorkOrderTextBox As TextBox
    Friend WithEvents txtbulkpath As TextBox
    Friend WithEvents BtnBrows As Button
    Friend WithEvents BtnLoad As Button
    Friend WithEvents subassemblyQtytxtbox As TextBox
    Friend WithEvents Subassemblytextbox As TextBox
    Friend WithEvents TxtSubassemblyQty As TextBox
    Friend WithEvents TxtSubassemblypart As TextBox
    Friend WithEvents txtScanBoxID As TextBox
    Friend WithEvents LabelDespQty As Label
    Friend WithEvents isrmverified As TextBox
    Friend WithEvents BtnBulkLoadBoxIds As Button
End Class
