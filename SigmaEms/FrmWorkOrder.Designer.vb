<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmWorkOrder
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtWoNb = New System.Windows.Forms.MaskedTextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtWoDate = New System.Windows.Forms.MaskedTextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtWoQty = New System.Windows.Forms.TextBox()
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.TwolvlApprovedProductsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnCreateWo = New System.Windows.Forms.Button()
        Me.ProductListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.ProductListTableAdapter()
        Me.WorkOrderDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BinCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderQtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductDescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderPriorityDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductionCellDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProjectDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BomRevNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AssemblyDrawingRevNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RoutingRevNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNoFormatDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NoOfBoardsPerPanelDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderSerialNosTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderSerialNosTableAdapter()
        Me.WorkOrderSerialNosDataGridView = New System.Windows.Forms.DataGridView()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PanelNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderSerialNosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LabelWoSlNbs = New System.Windows.Forms.Label()
        Me.ApprovedProductsListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.ApprovedProductsListTableAdapter()
        Me.txtSlNbInfo = New System.Windows.Forms.TextBox()
        Me.btnClearFilter = New System.Windows.Forms.Button()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnDeleteWo = New System.Windows.Forms.Button()
        Me.txtFilterPrdList = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.DateTimePickerWoDate = New System.Windows.Forms.DateTimePicker()
        Me.chkPromptSlNb = New System.Windows.Forms.CheckBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCustPoNb = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnBaanWo = New System.Windows.Forms.Button()
        Me.txtWoPriority = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.DataSetDespatch = New SigmaEms.DataSetDespatch()
        Me.DespatchBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DespatchTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.DespatchTableAdapter()
        Me.TableAdapterManager1 = New SigmaEms.DataSetDespatchTableAdapters.TableAdapterManager()
        Me.PanelPromptSerialNb = New System.Windows.Forms.Panel()
        Me.txtbincode = New System.Windows.Forms.TextBox()
        Me.LblBincode = New System.Windows.Forms.Label()
        Me.txtMiscellaneous = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.cmbLine = New System.Windows.Forms.ComboBox()
        Me.lblPcbMake = New System.Windows.Forms.Label()
        Me.cmbPcbMake = New System.Windows.Forms.ComboBox()
        Me.txtecnnumber = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ApprovedProductsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.TwolvlApprovedProductsListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.twolvlApprovedProductsListTableAdapter()
        Me.WorkOrderTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderTableAdapter()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.TwolvlApprovedProductsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderSerialNosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderSerialNosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataSetDespatch, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DespatchBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelPromptSerialNb.SuspendLayout()
        CType(Me.ApprovedProductsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(30, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Work Order No."
        '
        'txtWoNb
        '
        Me.txtWoNb.Location = New System.Drawing.Point(178, 17)
        Me.txtWoNb.Mask = ">AAAAAAAAA-00"
        Me.txtWoNb.Name = "txtWoNb"
        Me.txtWoNb.Size = New System.Drawing.Size(134, 20)
        Me.txtWoNb.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(30, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(91, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Work Order Date:"
        '
        'txtWoDate
        '
        Me.txtWoDate.Location = New System.Drawing.Point(178, 43)
        Me.txtWoDate.Mask = "00->LLL-0000"
        Me.txtWoDate.Name = "txtWoDate"
        Me.txtWoDate.Size = New System.Drawing.Size(134, 20)
        Me.txtWoDate.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(30, 72)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(84, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Work Order Qty."
        '
        'txtWoQty
        '
        Me.txtWoQty.Location = New System.Drawing.Point(178, 69)
        Me.txtWoQty.Name = "txtWoQty"
        Me.txtWoQty.ReadOnly = True
        Me.txtWoQty.Size = New System.Drawing.Size(72, 20)
        Me.txtWoQty.TabIndex = 5
        '
        'cmbProducts
        '
        Me.cmbProducts.DataSource = Me.TwolvlApprovedProductsListBindingSource
        Me.cmbProducts.DisplayMember = "Prd"
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(178, 166)
        Me.cmbProducts.Name = "cmbProducts"
        Me.cmbProducts.Size = New System.Drawing.Size(434, 21)
        Me.cmbProducts.TabIndex = 6
        Me.cmbProducts.ValueMember = "ProductID"
        '
        'TwolvlApprovedProductsListBindingSource
        '
        Me.TwolvlApprovedProductsListBindingSource.DataMember = "twolvlApprovedProductsList"
        Me.TwolvlApprovedProductsListBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(30, 169)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Product:"
        '
        'btnCreateWo
        '
        Me.btnCreateWo.Location = New System.Drawing.Point(390, 15)
        Me.btnCreateWo.Name = "btnCreateWo"
        Me.btnCreateWo.Size = New System.Drawing.Size(111, 23)
        Me.btnCreateWo.TabIndex = 8
        Me.btnCreateWo.Text = "&Create Work Order"
        Me.btnCreateWo.UseVisualStyleBackColor = True
        '
        'ProductListTableAdapter
        '
        Me.ProductListTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderDataGridView
        '
        Me.WorkOrderDataGridView.AllowUserToAddRows = False
        Me.WorkOrderDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.WorkOrderDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.WorkOrderDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderID, Me.WorkOrderNumber, Me.BinCodeDataGridViewTextBoxColumn, Me.WorkOrderDate, Me.WorkOrderQtyDataGridViewTextBoxColumn, Me.ProductCode, Me.ProductDescriptionDataGridViewTextBoxColumn, Me.WorkOrderPriorityDataGridViewTextBoxColumn, Me.ProductionCellDataGridViewTextBoxColumn, Me.ProjectDataGridViewTextBoxColumn, Me.ProductType, Me.BomRevNoDataGridViewTextBoxColumn, Me.AssemblyDrawingRevNoDataGridViewTextBoxColumn, Me.RoutingRevNoDataGridViewTextBoxColumn, Me.SerialNoFormatDataGridViewTextBoxColumn, Me.NoOfBoardsPerPanelDataGridViewTextBoxColumn})
        Me.WorkOrderDataGridView.DataSource = Me.WorkOrderBindingSource
        Me.WorkOrderDataGridView.Location = New System.Drawing.Point(12, 252)
        Me.WorkOrderDataGridView.Name = "WorkOrderDataGridView"
        Me.WorkOrderDataGridView.ReadOnly = True
        Me.WorkOrderDataGridView.Size = New System.Drawing.Size(843, 388)
        Me.WorkOrderDataGridView.TabIndex = 9
        '
        'WorkOrderID
        '
        Me.WorkOrderID.DataPropertyName = "WorkOrderID"
        Me.WorkOrderID.HeaderText = "WorkOrderID"
        Me.WorkOrderID.Name = "WorkOrderID"
        Me.WorkOrderID.ReadOnly = True
        Me.WorkOrderID.Visible = False
        '
        'WorkOrderNumber
        '
        Me.WorkOrderNumber.DataPropertyName = "WorkOrderNumber"
        Me.WorkOrderNumber.HeaderText = "Workorder No."
        Me.WorkOrderNumber.Name = "WorkOrderNumber"
        Me.WorkOrderNumber.ReadOnly = True
        '
        'BinCodeDataGridViewTextBoxColumn
        '
        Me.BinCodeDataGridViewTextBoxColumn.DataPropertyName = "BinCode"
        Me.BinCodeDataGridViewTextBoxColumn.HeaderText = "BinCode"
        Me.BinCodeDataGridViewTextBoxColumn.Name = "BinCodeDataGridViewTextBoxColumn"
        Me.BinCodeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'WorkOrderDate
        '
        Me.WorkOrderDate.DataPropertyName = "WorkOrderDate"
        Me.WorkOrderDate.HeaderText = "Work Order Date"
        Me.WorkOrderDate.Name = "WorkOrderDate"
        Me.WorkOrderDate.ReadOnly = True
        '
        'WorkOrderQtyDataGridViewTextBoxColumn
        '
        Me.WorkOrderQtyDataGridViewTextBoxColumn.DataPropertyName = "WorkOrderQty"
        Me.WorkOrderQtyDataGridViewTextBoxColumn.HeaderText = "Work Order Qty"
        Me.WorkOrderQtyDataGridViewTextBoxColumn.Name = "WorkOrderQtyDataGridViewTextBoxColumn"
        Me.WorkOrderQtyDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        '
        'ProductDescriptionDataGridViewTextBoxColumn
        '
        Me.ProductDescriptionDataGridViewTextBoxColumn.DataPropertyName = "ProductDescription"
        Me.ProductDescriptionDataGridViewTextBoxColumn.HeaderText = "Product Description"
        Me.ProductDescriptionDataGridViewTextBoxColumn.Name = "ProductDescriptionDataGridViewTextBoxColumn"
        Me.ProductDescriptionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'WorkOrderPriorityDataGridViewTextBoxColumn
        '
        Me.WorkOrderPriorityDataGridViewTextBoxColumn.DataPropertyName = "WorkOrderPriority"
        Me.WorkOrderPriorityDataGridViewTextBoxColumn.HeaderText = "Priority"
        Me.WorkOrderPriorityDataGridViewTextBoxColumn.Name = "WorkOrderPriorityDataGridViewTextBoxColumn"
        Me.WorkOrderPriorityDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ProductionCellDataGridViewTextBoxColumn
        '
        Me.ProductionCellDataGridViewTextBoxColumn.DataPropertyName = "ProductionCell"
        Me.ProductionCellDataGridViewTextBoxColumn.HeaderText = "ProductionCell"
        Me.ProductionCellDataGridViewTextBoxColumn.Name = "ProductionCellDataGridViewTextBoxColumn"
        Me.ProductionCellDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ProjectDataGridViewTextBoxColumn
        '
        Me.ProjectDataGridViewTextBoxColumn.DataPropertyName = "Project"
        Me.ProjectDataGridViewTextBoxColumn.HeaderText = "Project"
        Me.ProjectDataGridViewTextBoxColumn.Name = "ProjectDataGridViewTextBoxColumn"
        Me.ProjectDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ProductType
        '
        Me.ProductType.DataPropertyName = "ProductType"
        Me.ProductType.HeaderText = "ProductType"
        Me.ProductType.Name = "ProductType"
        Me.ProductType.ReadOnly = True
        '
        'BomRevNoDataGridViewTextBoxColumn
        '
        Me.BomRevNoDataGridViewTextBoxColumn.DataPropertyName = "BomRevNo"
        Me.BomRevNoDataGridViewTextBoxColumn.HeaderText = "Bom Rev No"
        Me.BomRevNoDataGridViewTextBoxColumn.Name = "BomRevNoDataGridViewTextBoxColumn"
        Me.BomRevNoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AssemblyDrawingRevNoDataGridViewTextBoxColumn
        '
        Me.AssemblyDrawingRevNoDataGridViewTextBoxColumn.DataPropertyName = "AssemblyDrawingRevNo"
        Me.AssemblyDrawingRevNoDataGridViewTextBoxColumn.HeaderText = "Assembly Drawing Rev No"
        Me.AssemblyDrawingRevNoDataGridViewTextBoxColumn.Name = "AssemblyDrawingRevNoDataGridViewTextBoxColumn"
        Me.AssemblyDrawingRevNoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RoutingRevNoDataGridViewTextBoxColumn
        '
        Me.RoutingRevNoDataGridViewTextBoxColumn.DataPropertyName = "RoutingRevNo"
        Me.RoutingRevNoDataGridViewTextBoxColumn.HeaderText = "Routing Rev No"
        Me.RoutingRevNoDataGridViewTextBoxColumn.Name = "RoutingRevNoDataGridViewTextBoxColumn"
        Me.RoutingRevNoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'SerialNoFormatDataGridViewTextBoxColumn
        '
        Me.SerialNoFormatDataGridViewTextBoxColumn.DataPropertyName = "SerialNoFormat"
        Me.SerialNoFormatDataGridViewTextBoxColumn.HeaderText = "Serial No. Format"
        Me.SerialNoFormatDataGridViewTextBoxColumn.Name = "SerialNoFormatDataGridViewTextBoxColumn"
        Me.SerialNoFormatDataGridViewTextBoxColumn.ReadOnly = True
        '
        'NoOfBoardsPerPanelDataGridViewTextBoxColumn
        '
        Me.NoOfBoardsPerPanelDataGridViewTextBoxColumn.DataPropertyName = "NoOfBoardsPerPanel"
        Me.NoOfBoardsPerPanelDataGridViewTextBoxColumn.HeaderText = "No of Boards Per Panel"
        Me.NoOfBoardsPerPanelDataGridViewTextBoxColumn.Name = "NoOfBoardsPerPanelDataGridViewTextBoxColumn"
        Me.NoOfBoardsPerPanelDataGridViewTextBoxColumn.ReadOnly = True
        '
        'WorkOrderBindingSource
        '
        Me.WorkOrderBindingSource.DataMember = "WorkOrder"
        Me.WorkOrderBindingSource.DataSource = Me.DataSetPPC
        '
        'WorkOrderSerialNosTableAdapter
        '
        Me.WorkOrderSerialNosTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderSerialNosDataGridView
        '
        Me.WorkOrderSerialNosDataGridView.AllowUserToAddRows = False
        Me.WorkOrderSerialNosDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderSerialNosDataGridView.AutoGenerateColumns = False
        Me.WorkOrderSerialNosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderSerialNosDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SerialNumber, Me.PanelNumber})
        Me.WorkOrderSerialNosDataGridView.DataSource = Me.WorkOrderSerialNosBindingSource
        Me.WorkOrderSerialNosDataGridView.Location = New System.Drawing.Point(872, 160)
        Me.WorkOrderSerialNosDataGridView.Name = "WorkOrderSerialNosDataGridView"
        Me.WorkOrderSerialNosDataGridView.ReadOnly = True
        Me.WorkOrderSerialNosDataGridView.Size = New System.Drawing.Size(365, 488)
        Me.WorkOrderSerialNosDataGridView.TabIndex = 11
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.ReadOnly = True
        Me.SerialNumber.Width = 200
        '
        'PanelNumber
        '
        Me.PanelNumber.DataPropertyName = "PanelNumber"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.PanelNumber.DefaultCellStyle = DataGridViewCellStyle2
        Me.PanelNumber.HeaderText = "Panel Number"
        Me.PanelNumber.Name = "PanelNumber"
        Me.PanelNumber.ReadOnly = True
        '
        'WorkOrderSerialNosBindingSource
        '
        Me.WorkOrderSerialNosBindingSource.DataMember = "WorkOrderSerialNos"
        Me.WorkOrderSerialNosBindingSource.DataSource = Me.DataSetPPC
        '
        'LabelWoSlNbs
        '
        Me.LabelWoSlNbs.AutoSize = True
        Me.LabelWoSlNbs.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelWoSlNbs.ForeColor = System.Drawing.Color.Red
        Me.LabelWoSlNbs.Location = New System.Drawing.Point(869, 9)
        Me.LabelWoSlNbs.Name = "LabelWoSlNbs"
        Me.LabelWoSlNbs.Size = New System.Drawing.Size(92, 13)
        Me.LabelWoSlNbs.TabIndex = 12
        Me.LabelWoSlNbs.Text = "Serial Numbers"
        '
        'ApprovedProductsListTableAdapter
        '
        Me.ApprovedProductsListTableAdapter.ClearBeforeFill = True
        '
        'txtSlNbInfo
        '
        Me.txtSlNbInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSlNbInfo.Location = New System.Drawing.Point(872, 26)
        Me.txtSlNbInfo.Multiline = True
        Me.txtSlNbInfo.Name = "txtSlNbInfo"
        Me.txtSlNbInfo.Size = New System.Drawing.Size(365, 105)
        Me.txtSlNbInfo.TabIndex = 13
        '
        'btnClearFilter
        '
        Me.btnClearFilter.Location = New System.Drawing.Point(8, 19)
        Me.btnClearFilter.Name = "btnClearFilter"
        Me.btnClearFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnClearFilter.TabIndex = 50
        Me.btnClearFilter.TabStop = False
        Me.btnClearFilter.Text = "Clear Filter"
        Me.btnClearFilter.UseVisualStyleBackColor = True
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.Location = New System.Drawing.Point(89, 19)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnApplyFilter.TabIndex = 49
        Me.btnApplyFilter.TabStop = False
        Me.btnApplyFilter.Text = "&Apply Filter"
        Me.btnApplyFilter.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(170, 21)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(232, 20)
        Me.txtFilter.TabIndex = 48
        Me.txtFilter.TabStop = False
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(408, 24)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 47
        Me.filterLabel.Text = "Filter"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnClearFilter)
        Me.GroupBox1.Controls.Add(Me.filterLabel)
        Me.GroupBox1.Controls.Add(Me.txtFilter)
        Me.GroupBox1.Controls.Add(Me.btnApplyFilter)
        Me.GroupBox1.Location = New System.Drawing.Point(20, 193)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(687, 53)
        Me.GroupBox1.TabIndex = 51
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filter Work Orders"
        '
        'btnDeleteWo
        '
        Me.btnDeleteWo.Location = New System.Drawing.Point(728, 652)
        Me.btnDeleteWo.Name = "btnDeleteWo"
        Me.btnDeleteWo.Size = New System.Drawing.Size(127, 23)
        Me.btnDeleteWo.TabIndex = 52
        Me.btnDeleteWo.Text = "Delete Work Order"
        Me.btnDeleteWo.UseVisualStyleBackColor = True
        '
        'txtFilterPrdList
        '
        Me.txtFilterPrdList.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.txtFilterPrdList.Location = New System.Drawing.Point(618, 166)
        Me.txtFilterPrdList.Name = "txtFilterPrdList"
        Me.txtFilterPrdList.Size = New System.Drawing.Size(102, 20)
        Me.txtFilterPrdList.TabIndex = 53
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(619, 150)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(88, 13)
        Me.Label5.TabIndex = 54
        Me.Label5.Text = "Filter Product List"
        '
        'DateTimePickerWoDate
        '
        Me.DateTimePickerWoDate.Location = New System.Drawing.Point(293, 43)
        Me.DateTimePickerWoDate.Name = "DateTimePickerWoDate"
        Me.DateTimePickerWoDate.Size = New System.Drawing.Size(19, 20)
        Me.DateTimePickerWoDate.TabIndex = 55
        '
        'chkPromptSlNb
        '
        Me.chkPromptSlNb.AutoSize = True
        Me.chkPromptSlNb.Location = New System.Drawing.Point(4, 7)
        Me.chkPromptSlNb.Name = "chkPromptSlNb"
        Me.chkPromptSlNb.Size = New System.Drawing.Size(161, 17)
        Me.chkPromptSlNb.TabIndex = 56
        Me.chkPromptSlNb.Text = "Prompt starting serial number"
        Me.chkPromptSlNb.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(30, 98)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(148, 13)
        Me.Label6.TabIndex = 57
        Me.Label6.Text = "Customer Purchase Order No."
        '
        'txtCustPoNb
        '
        Me.txtCustPoNb.Location = New System.Drawing.Point(178, 95)
        Me.txtCustPoNb.Name = "txtCustPoNb"
        Me.txtCustPoNb.Size = New System.Drawing.Size(134, 20)
        Me.txtCustPoNb.TabIndex = 58
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(318, 98)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(171, 13)
        Me.Label7.TabIndex = 59
        Me.Label7.Text = "(Required only for Rafael products)"
        '
        'btnBaanWo
        '
        Me.btnBaanWo.Location = New System.Drawing.Point(745, 164)
        Me.btnBaanWo.Name = "btnBaanWo"
        Me.btnBaanWo.Size = New System.Drawing.Size(110, 23)
        Me.btnBaanWo.TabIndex = 60
        Me.btnBaanWo.Text = "BAAN Work Orders"
        Me.btnBaanWo.UseVisualStyleBackColor = True
        '
        'txtWoPriority
        '
        Me.txtWoPriority.Location = New System.Drawing.Point(178, 121)
        Me.txtWoPriority.Name = "txtWoPriority"
        Me.txtWoPriority.Size = New System.Drawing.Size(72, 20)
        Me.txtWoPriority.TabIndex = 62
        Me.txtWoPriority.TabStop = False
        Me.txtWoPriority.Text = "999"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(30, 124)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(96, 13)
        Me.Label8.TabIndex = 61
        Me.Label8.Text = "Work Order Priority"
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
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.CustomersTableAdapter = Nothing
        Me.TableAdapterManager1.DespatchSerialNumbersTableAdapter = Nothing
        Me.TableAdapterManager1.DespatchTableAdapter = Me.DespatchTableAdapter
        Me.TableAdapterManager1.ForecastCustNameListTableAdapter = Nothing
        Me.TableAdapterManager1.ForecastPeriodTableAdapter = Nothing
        Me.TableAdapterManager1.ForecastQtyTableAdapter = Nothing
        Me.TableAdapterManager1.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = SigmaEms.DataSetDespatchTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PanelPromptSerialNb
        '
        Me.PanelPromptSerialNb.Controls.Add(Me.chkPromptSlNb)
        Me.PanelPromptSerialNb.Location = New System.Drawing.Point(543, 645)
        Me.PanelPromptSerialNb.Margin = New System.Windows.Forms.Padding(2)
        Me.PanelPromptSerialNb.Name = "PanelPromptSerialNb"
        Me.PanelPromptSerialNb.Size = New System.Drawing.Size(177, 30)
        Me.PanelPromptSerialNb.TabIndex = 63
        '
        'txtbincode
        '
        Me.txtbincode.Location = New System.Drawing.Point(405, 66)
        Me.txtbincode.Name = "txtbincode"
        Me.txtbincode.Size = New System.Drawing.Size(132, 20)
        Me.txtbincode.TabIndex = 67
        '
        'LblBincode
        '
        Me.LblBincode.AutoSize = True
        Me.LblBincode.Location = New System.Drawing.Point(339, 69)
        Me.LblBincode.Name = "LblBincode"
        Me.LblBincode.Size = New System.Drawing.Size(56, 13)
        Me.LblBincode.TabIndex = 66
        Me.LblBincode.Text = "Bin Code :"
        '
        'txtMiscellaneous
        '
        Me.txtMiscellaneous.Location = New System.Drawing.Point(630, 39)
        Me.txtMiscellaneous.MaxLength = 200
        Me.txtMiscellaneous.Multiline = True
        Me.txtMiscellaneous.Name = "txtMiscellaneous"
        Me.txtMiscellaneous.Size = New System.Drawing.Size(219, 61)
        Me.txtMiscellaneous.TabIndex = 69
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(544, 42)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(80, 13)
        Me.Label9.TabIndex = 68
        Me.Label9.Text = "Miscellaneous :"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(339, 124)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(30, 13)
        Me.Label10.TabIndex = 70
        Me.Label10.Text = "Line:"
        '
        'cmbLine
        '
        Me.cmbLine.FormattingEnabled = True
        Me.cmbLine.Items.AddRange(New Object() {"", "3", "3_ASMPT", "4", "5", "3/5", "4/5"})
        Me.cmbLine.Location = New System.Drawing.Point(375, 121)
        Me.cmbLine.Name = "cmbLine"
        Me.cmbLine.Size = New System.Drawing.Size(47, 21)
        Me.cmbLine.TabIndex = 71
        '
        'lblPcbMake
        '
        Me.lblPcbMake.AutoSize = True
        Me.lblPcbMake.Location = New System.Drawing.Point(339, 45)
        Me.lblPcbMake.Name = "lblPcbMake"
        Me.lblPcbMake.Size = New System.Drawing.Size(61, 13)
        Me.lblPcbMake.TabIndex = 200
        Me.lblPcbMake.Text = "PCB Make:"
        Me.lblPcbMake.Visible = False
        '
        'cmbPcbMake
        '
        Me.cmbPcbMake.FormattingEnabled = True
        Me.cmbPcbMake.Items.AddRange(New Object() {"", "HSX", "Wontech", "Sunshine"})
        Me.cmbPcbMake.Location = New System.Drawing.Point(405, 42)
        Me.cmbPcbMake.Name = "cmbPcbMake"
        Me.cmbPcbMake.Size = New System.Drawing.Size(90, 21)
        Me.cmbPcbMake.TabIndex = 201
        Me.cmbPcbMake.Visible = False
        '
        'txtecnnumber
        '
        Me.txtecnnumber.Location = New System.Drawing.Point(630, 117)
        Me.txtecnnumber.Name = "txtecnnumber"
        Me.txtecnnumber.ReadOnly = True
        Me.txtecnnumber.Size = New System.Drawing.Size(140, 20)
        Me.txtecnnumber.TabIndex = 77
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(547, 121)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(72, 13)
        Me.Label11.TabIndex = 76
        Me.Label11.Text = "ECN Number:"
        '
        'ApprovedProductsListBindingSource
        '
        Me.ApprovedProductsListBindingSource.DataMember = "ApprovedProductsList"
        Me.ApprovedProductsListBindingSource.DataSource = Me.DataSetPPC
        '
        'ProductListBindingSource
        '
        Me.ProductListBindingSource.DataMember = "ProductList"
        Me.ProductListBindingSource.DataSource = Me.DataSetPPC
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
        Me.TableAdapterManager.OperationParametersListTableAdapter = Nothing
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
        'TwolvlApprovedProductsListTableAdapter
        '
        Me.TwolvlApprovedProductsListTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderTableAdapter
        '
        Me.WorkOrderTableAdapter.ClearBeforeFill = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(645, 9)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 78
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'FrmWorkOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1257, 687)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtecnnumber)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.cmbLine)
        Me.Controls.Add(Me.cmbPcbMake)
        Me.Controls.Add(Me.lblPcbMake)
        Me.Controls.Add(Me.btnDeleteWo)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtMiscellaneous)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtbincode)
        Me.Controls.Add(Me.LblBincode)
        Me.Controls.Add(Me.PanelPromptSerialNb)
        Me.Controls.Add(Me.txtWoPriority)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.btnBaanWo)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtCustPoNb)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.DateTimePickerWoDate)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtFilterPrdList)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtSlNbInfo)
        Me.Controls.Add(Me.LabelWoSlNbs)
        Me.Controls.Add(Me.WorkOrderSerialNosDataGridView)
        Me.Controls.Add(Me.WorkOrderDataGridView)
        Me.Controls.Add(Me.btnCreateWo)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbProducts)
        Me.Controls.Add(Me.txtWoQty)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtWoDate)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtWoNb)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FrmWorkOrder"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Work Order"
        CType(Me.TwolvlApprovedProductsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderSerialNosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderSerialNosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DataSetDespatch, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DespatchBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelPromptSerialNb.ResumeLayout(False)
        Me.PanelPromptSerialNb.PerformLayout()
        CType(Me.ApprovedProductsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtWoNb As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtWoDate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtWoQty As System.Windows.Forms.TextBox
    Friend WithEvents cmbProducts As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnCreateWo As System.Windows.Forms.Button
    Friend WithEvents DataSetPPC As SigmaEms.DataSetPPC
    Friend WithEvents ProductListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductListTableAdapter As SigmaEms.DataSetPPCTableAdapters.ProductListTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents WorkOrderSerialNosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderSerialNosTableAdapter As SigmaEms.DataSetPPCTableAdapters.WorkOrderSerialNosTableAdapter
    Friend WithEvents WorkOrderSerialNosDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LabelWoSlNbs As System.Windows.Forms.Label
    Friend WithEvents ApprovedProductsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ApprovedProductsListTableAdapter As SigmaEms.DataSetPPCTableAdapters.ApprovedProductsListTableAdapter
    Friend WithEvents SerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PanelNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtSlNbInfo As System.Windows.Forms.TextBox
    Friend WithEvents btnClearFilter As System.Windows.Forms.Button
    Friend WithEvents btnApplyFilter As System.Windows.Forms.Button
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDeleteWo As System.Windows.Forms.Button
    Friend WithEvents txtFilterPrdList As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents DateTimePickerWoDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkPromptSlNb As System.Windows.Forms.CheckBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtCustPoNb As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents btnBaanWo As Button
    Friend WithEvents txtWoPriority As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents DataSetDespatch As DataSetDespatch
    Friend WithEvents DespatchBindingSource As BindingSource
    Friend WithEvents DespatchTableAdapter As DataSetDespatchTableAdapters.DespatchTableAdapter
    Friend WithEvents TableAdapterManager1 As DataSetDespatchTableAdapters.TableAdapterManager
    Friend WithEvents PanelPromptSerialNb As Panel
    Friend WithEvents txtbincode As TextBox
    Friend WithEvents LblBincode As Label
    Friend WithEvents TwolvlApprovedProductsListBindingSource As BindingSource
    Friend WithEvents TwolvlApprovedProductsListTableAdapter As DataSetPPCTableAdapters.twolvlApprovedProductsListTableAdapter
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents cmbLine As ComboBox
    Friend WithEvents lblPcbMake As Label
    Friend WithEvents cmbPcbMake As ComboBox
    Friend WithEvents txtMiscellaneous As TextBox
    Friend WithEvents txtecnnumber As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents WorkOrderBindingSource As BindingSource
    Friend WithEvents WorkOrderTableAdapter As DataSetPPCTableAdapters.WorkOrderTableAdapter
    Friend WithEvents WorkOrderID As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents BinCodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderDate As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderQtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents ProductDescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderPriorityDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProductionCellDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProjectDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProductType As DataGridViewTextBoxColumn
    Friend WithEvents BomRevNoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents AssemblyDrawingRevNoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RoutingRevNoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SerialNoFormatDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NoOfBoardsPerPanelDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Button1 As Button
End Class
