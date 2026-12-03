<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMaterialPlanning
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMaterialPlanning))
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.MP_FG_Plan_QtyBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.MP_FG_Plan_QtyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetSigmaLocalDb = New SigmaEms.DataSetSigmaLocalDb()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.MP_FG_Plan_QtyBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.MP_FG_Plan_QtyDataGridView = New System.Windows.Forms.DataGridView()
        Me.FG_Part_Number = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Plan_Qty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerRequiredDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Priority = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FG_Part_ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnExtractBom = New System.Windows.Forms.Button()
        Me.MP_BOMDataGridView = New System.Windows.Forms.DataGridView()
        Me.FG_Part_Number_BOM = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyPerUnit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MP_BOMBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.btnExtractStock = New System.Windows.Forms.Button()
        Me.btnCalcShortages = New System.Windows.Forms.Button()
        Me.MP_ShortagesDataGridView = New System.Windows.Forms.DataGridView()
        Me.PartNb = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TotalStock = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ERM_On_Hold = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EDC_On_Hold = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ECM = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MP_ShortagesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnExport = New System.Windows.Forms.Button()
        Me.chkExcludeEwpAllocatedStock = New System.Windows.Forms.CheckBox()
        Me.btnCtb = New System.Windows.Forms.Button()
        Me.dgvReports = New System.Windows.Forms.DataGridView()
        Me.MP_FG_Plan_QtyTableAdapter = New SigmaEms.DataSetSigmaLocalDbTableAdapters.MP_FG_Plan_QtyTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetSigmaLocalDbTableAdapters.TableAdapterManager()
        Me.MP_BOMTableAdapter = New SigmaEms.DataSetSigmaLocalDbTableAdapters.MP_BOMTableAdapter()
        Me.MP_ShortagesTableAdapter = New SigmaEms.DataSetSigmaLocalDbTableAdapters.MP_ShortagesTableAdapter()
        Me.btnCtbConsolidatedReport = New System.Windows.Forms.Button()
        Me.CheckBoxExcludeGENParts = New System.Windows.Forms.CheckBox()
        Me.BtnCanDo = New System.Windows.Forms.Button()
        CType(Me.MP_FG_Plan_QtyBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MP_FG_Plan_QtyBindingNavigator.SuspendLayout()
        CType(Me.MP_FG_Plan_QtyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetSigmaLocalDb, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MP_FG_Plan_QtyDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MP_BOMDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MP_BOMBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.MP_ShortagesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MP_ShortagesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvReports, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MP_FG_Plan_QtyBindingNavigator
        '
        Me.MP_FG_Plan_QtyBindingNavigator.AddNewItem = Nothing
        Me.MP_FG_Plan_QtyBindingNavigator.BindingSource = Me.MP_FG_Plan_QtyBindingSource
        Me.MP_FG_Plan_QtyBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.MP_FG_Plan_QtyBindingNavigator.DeleteItem = Nothing
        Me.MP_FG_Plan_QtyBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.MP_FG_Plan_QtyBindingNavigatorSaveItem})
        Me.MP_FG_Plan_QtyBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.MP_FG_Plan_QtyBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.MP_FG_Plan_QtyBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.MP_FG_Plan_QtyBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.MP_FG_Plan_QtyBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.MP_FG_Plan_QtyBindingNavigator.Name = "MP_FG_Plan_QtyBindingNavigator"
        Me.MP_FG_Plan_QtyBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.MP_FG_Plan_QtyBindingNavigator.Size = New System.Drawing.Size(1004, 25)
        Me.MP_FG_Plan_QtyBindingNavigator.TabIndex = 0
        Me.MP_FG_Plan_QtyBindingNavigator.Text = "BindingNavigator1"
        '
        'MP_FG_Plan_QtyBindingSource
        '
        Me.MP_FG_Plan_QtyBindingSource.DataMember = "MP_FG_Plan_Qty"
        Me.MP_FG_Plan_QtyBindingSource.DataSource = Me.DataSetSigmaLocalDb
        '
        'DataSetSigmaLocalDb
        '
        Me.DataSetSigmaLocalDb.DataSetName = "DataSetSigmaLocalDb"
        Me.DataSetSigmaLocalDb.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'MP_FG_Plan_QtyBindingNavigatorSaveItem
        '
        Me.MP_FG_Plan_QtyBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.MP_FG_Plan_QtyBindingNavigatorSaveItem.Image = CType(resources.GetObject("MP_FG_Plan_QtyBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.MP_FG_Plan_QtyBindingNavigatorSaveItem.Name = "MP_FG_Plan_QtyBindingNavigatorSaveItem"
        Me.MP_FG_Plan_QtyBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.MP_FG_Plan_QtyBindingNavigatorSaveItem.Text = "Save Data"
        '
        'MP_FG_Plan_QtyDataGridView
        '
        Me.MP_FG_Plan_QtyDataGridView.AutoGenerateColumns = False
        Me.MP_FG_Plan_QtyDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MP_FG_Plan_QtyDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.FG_Part_Number, Me.Plan_Qty, Me.CustomerRequiredDate, Me.Priority, Me.FG_Part_ID})
        Me.MP_FG_Plan_QtyDataGridView.DataSource = Me.MP_FG_Plan_QtyBindingSource
        Me.MP_FG_Plan_QtyDataGridView.Location = New System.Drawing.Point(21, 39)
        Me.MP_FG_Plan_QtyDataGridView.Name = "MP_FG_Plan_QtyDataGridView"
        Me.MP_FG_Plan_QtyDataGridView.Size = New System.Drawing.Size(504, 230)
        Me.MP_FG_Plan_QtyDataGridView.TabIndex = 1
        '
        'FG_Part_Number
        '
        Me.FG_Part_Number.DataPropertyName = "FG_Part_Number"
        Me.FG_Part_Number.HeaderText = "FG Part Number"
        Me.FG_Part_Number.Name = "FG_Part_Number"
        Me.FG_Part_Number.Width = 200
        '
        'Plan_Qty
        '
        Me.Plan_Qty.DataPropertyName = "Plan_Qty"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Plan_Qty.DefaultCellStyle = DataGridViewCellStyle7
        Me.Plan_Qty.HeaderText = "Plan Qty"
        Me.Plan_Qty.Name = "Plan_Qty"
        Me.Plan_Qty.Width = 80
        '
        'CustomerRequiredDate
        '
        Me.CustomerRequiredDate.DataPropertyName = "CustomerRequiredDate"
        Me.CustomerRequiredDate.HeaderText = "CRD"
        Me.CustomerRequiredDate.Name = "CustomerRequiredDate"
        Me.CustomerRequiredDate.Width = 90
        '
        'Priority
        '
        Me.Priority.DataPropertyName = "Priority"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Priority.DefaultCellStyle = DataGridViewCellStyle8
        Me.Priority.HeaderText = "Priority"
        Me.Priority.Name = "Priority"
        Me.Priority.Width = 70
        '
        'FG_Part_ID
        '
        Me.FG_Part_ID.DataPropertyName = "FG_Part_ID"
        Me.FG_Part_ID.HeaderText = "FG_Part_ID"
        Me.FG_Part_ID.Name = "FG_Part_ID"
        Me.FG_Part_ID.Visible = False
        '
        'btnExtractBom
        '
        Me.btnExtractBom.Location = New System.Drawing.Point(531, 12)
        Me.btnExtractBom.Name = "btnExtractBom"
        Me.btnExtractBom.Size = New System.Drawing.Size(94, 23)
        Me.btnExtractBom.TabIndex = 2
        Me.btnExtractBom.Text = "Extract BOM"
        Me.btnExtractBom.UseVisualStyleBackColor = True
        '
        'MP_BOMDataGridView
        '
        Me.MP_BOMDataGridView.AllowUserToAddRows = False
        Me.MP_BOMDataGridView.AllowUserToDeleteRows = False
        Me.MP_BOMDataGridView.AutoGenerateColumns = False
        Me.MP_BOMDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MP_BOMDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.FG_Part_Number_BOM, Me.ComponentPartNumber, Me.QtyPerUnit})
        Me.MP_BOMDataGridView.DataSource = Me.MP_BOMBindingSource
        Me.MP_BOMDataGridView.Location = New System.Drawing.Point(531, 39)
        Me.MP_BOMDataGridView.Name = "MP_BOMDataGridView"
        Me.MP_BOMDataGridView.ReadOnly = True
        Me.MP_BOMDataGridView.Size = New System.Drawing.Size(461, 230)
        Me.MP_BOMDataGridView.TabIndex = 3
        '
        'FG_Part_Number_BOM
        '
        Me.FG_Part_Number_BOM.DataPropertyName = "FG_Part_Number"
        Me.FG_Part_Number_BOM.HeaderText = "FG Part Number"
        Me.FG_Part_Number_BOM.Name = "FG_Part_Number_BOM"
        Me.FG_Part_Number_BOM.ReadOnly = True
        Me.FG_Part_Number_BOM.Width = 150
        '
        'ComponentPartNumber
        '
        Me.ComponentPartNumber.DataPropertyName = "ComponentPartNumber"
        Me.ComponentPartNumber.HeaderText = "CPN"
        Me.ComponentPartNumber.Name = "ComponentPartNumber"
        Me.ComponentPartNumber.ReadOnly = True
        Me.ComponentPartNumber.Width = 170
        '
        'QtyPerUnit
        '
        Me.QtyPerUnit.DataPropertyName = "QtyPerUnit"
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.QtyPerUnit.DefaultCellStyle = DataGridViewCellStyle9
        Me.QtyPerUnit.HeaderText = "Qty Per Unit"
        Me.QtyPerUnit.Name = "QtyPerUnit"
        Me.QtyPerUnit.ReadOnly = True
        Me.QtyPerUnit.Width = 80
        '
        'MP_BOMBindingSource
        '
        Me.MP_BOMBindingSource.DataMember = "MP_BOM"
        Me.MP_BOMBindingSource.DataSource = Me.DataSetSigmaLocalDb
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 579)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1004, 22)
        Me.StatusStrip1.TabIndex = 4
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.StatusLabel.ForeColor = System.Drawing.Color.Red
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(10, 17)
        Me.StatusLabel.Text = " "
        '
        'btnExtractStock
        '
        Me.btnExtractStock.Location = New System.Drawing.Point(642, 12)
        Me.btnExtractStock.Name = "btnExtractStock"
        Me.btnExtractStock.Size = New System.Drawing.Size(116, 23)
        Me.btnExtractStock.TabIndex = 5
        Me.btnExtractStock.Text = "Extract Stock"
        Me.btnExtractStock.UseVisualStyleBackColor = True
        '
        'btnCalcShortages
        '
        Me.btnCalcShortages.Location = New System.Drawing.Point(21, 275)
        Me.btnCalcShortages.Name = "btnCalcShortages"
        Me.btnCalcShortages.Size = New System.Drawing.Size(139, 23)
        Me.btnCalcShortages.TabIndex = 6
        Me.btnCalcShortages.Text = "Calculate Shortages"
        Me.btnCalcShortages.UseVisualStyleBackColor = True
        '
        'MP_ShortagesDataGridView
        '
        Me.MP_ShortagesDataGridView.AllowUserToAddRows = False
        Me.MP_ShortagesDataGridView.AllowUserToDeleteRows = False
        Me.MP_ShortagesDataGridView.AutoGenerateColumns = False
        Me.MP_ShortagesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MP_ShortagesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PartNb, Me.ItemDescription, Me.ItemType, Me.DataGridViewTextBoxColumn2, Me.TotalStock, Me.ERM_On_Hold, Me.EDC_On_Hold, Me.ECM})
        Me.MP_ShortagesDataGridView.DataSource = Me.MP_ShortagesBindingSource
        Me.MP_ShortagesDataGridView.Location = New System.Drawing.Point(21, 304)
        Me.MP_ShortagesDataGridView.Name = "MP_ShortagesDataGridView"
        Me.MP_ShortagesDataGridView.ReadOnly = True
        Me.MP_ShortagesDataGridView.Size = New System.Drawing.Size(971, 259)
        Me.MP_ShortagesDataGridView.TabIndex = 7
        '
        'PartNb
        '
        Me.PartNb.DataPropertyName = "ComponentPartNumber"
        Me.PartNb.HeaderText = "Component Part No."
        Me.PartNb.Name = "PartNb"
        Me.PartNb.ReadOnly = True
        Me.PartNb.Width = 150
        '
        'ItemDescription
        '
        Me.ItemDescription.DataPropertyName = "ItemDescription"
        Me.ItemDescription.HeaderText = "Item Description"
        Me.ItemDescription.Name = "ItemDescription"
        Me.ItemDescription.ReadOnly = True
        '
        'ItemType
        '
        Me.ItemType.DataPropertyName = "ItemType"
        Me.ItemType.HeaderText = "Item Type"
        Me.ItemType.Name = "ItemType"
        Me.ItemType.ReadOnly = True
        Me.ItemType.Width = 60
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "TotalDemand"
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle10
        Me.DataGridViewTextBoxColumn2.HeaderText = "Total Demand"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 80
        '
        'TotalStock
        '
        Me.TotalStock.DataPropertyName = "TotalStock"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.TotalStock.DefaultCellStyle = DataGridViewCellStyle11
        Me.TotalStock.HeaderText = "On Hand Stock"
        Me.TotalStock.Name = "TotalStock"
        Me.TotalStock.ReadOnly = True
        Me.TotalStock.Width = 80
        '
        'ERM_On_Hold
        '
        Me.ERM_On_Hold.DataPropertyName = "ERM_On_Hold"
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.ERM_On_Hold.DefaultCellStyle = DataGridViewCellStyle12
        Me.ERM_On_Hold.HeaderText = "ERM on Hold"
        Me.ERM_On_Hold.Name = "ERM_On_Hold"
        Me.ERM_On_Hold.ReadOnly = True
        Me.ERM_On_Hold.Width = 80
        '
        'EDC_On_Hold
        '
        Me.EDC_On_Hold.DataPropertyName = "EDC_On_Hold"
        Me.EDC_On_Hold.HeaderText = "EDC"
        Me.EDC_On_Hold.Name = "EDC_On_Hold"
        Me.EDC_On_Hold.ReadOnly = True
        '
        'ECM
        '
        Me.ECM.DataPropertyName = "ECM_On_Hold"
        Me.ECM.HeaderText = "ECM"
        Me.ECM.Name = "ECM"
        Me.ECM.ReadOnly = True
        '
        'MP_ShortagesBindingSource
        '
        Me.MP_ShortagesBindingSource.DataMember = "MP_Shortages"
        Me.MP_ShortagesBindingSource.DataSource = Me.DataSetSigmaLocalDb
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(870, 275)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(122, 23)
        Me.btnExport.TabIndex = 30
        Me.btnExport.Text = "&Export to Excel"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'chkExcludeEwpAllocatedStock
        '
        Me.chkExcludeEwpAllocatedStock.AutoSize = True
        Me.chkExcludeEwpAllocatedStock.Enabled = False
        Me.chkExcludeEwpAllocatedStock.Location = New System.Drawing.Point(779, 16)
        Me.chkExcludeEwpAllocatedStock.Name = "chkExcludeEwpAllocatedStock"
        Me.chkExcludeEwpAllocatedStock.Size = New System.Drawing.Size(167, 17)
        Me.chkExcludeEwpAllocatedStock.TabIndex = 31
        Me.chkExcludeEwpAllocatedStock.Text = "Exclude EWP allocated stock"
        Me.chkExcludeEwpAllocatedStock.UseVisualStyleBackColor = True
        '
        'btnCtb
        '
        Me.btnCtb.Location = New System.Drawing.Point(166, 275)
        Me.btnCtb.Name = "btnCtb"
        Me.btnCtb.Size = New System.Drawing.Size(75, 23)
        Me.btnCtb.TabIndex = 32
        Me.btnCtb.Text = "CTB"
        Me.btnCtb.UseVisualStyleBackColor = True
        '
        'dgvReports
        '
        Me.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReports.Location = New System.Drawing.Point(881, 284)
        Me.dgvReports.Name = "dgvReports"
        Me.dgvReports.Size = New System.Drawing.Size(12, 10)
        Me.dgvReports.TabIndex = 33
        '
        'MP_FG_Plan_QtyTableAdapter
        '
        Me.MP_FG_Plan_QtyTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.CTB_Excluded_CPNsTableAdapter = Nothing
        Me.TableAdapterManager.MP_BOMTableAdapter = Nothing
        Me.TableAdapterManager.MP_FG_Plan_QtyTableAdapter = Me.MP_FG_Plan_QtyTableAdapter
        Me.TableAdapterManager.MP_ShortagesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetSigmaLocalDbTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'MP_BOMTableAdapter
        '
        Me.MP_BOMTableAdapter.ClearBeforeFill = True
        '
        'MP_ShortagesTableAdapter
        '
        Me.MP_ShortagesTableAdapter.ClearBeforeFill = True
        '
        'btnCtbConsolidatedReport
        '
        Me.btnCtbConsolidatedReport.Location = New System.Drawing.Point(531, 275)
        Me.btnCtbConsolidatedReport.Name = "btnCtbConsolidatedReport"
        Me.btnCtbConsolidatedReport.Size = New System.Drawing.Size(135, 23)
        Me.btnCtbConsolidatedReport.TabIndex = 34
        Me.btnCtbConsolidatedReport.Text = "CTB Consolidated Report"
        Me.btnCtbConsolidatedReport.UseVisualStyleBackColor = True
        '
        'CheckBoxExcludeGENParts
        '
        Me.CheckBoxExcludeGENParts.AutoSize = True
        Me.CheckBoxExcludeGENParts.Location = New System.Drawing.Point(262, 279)
        Me.CheckBoxExcludeGENParts.Margin = New System.Windows.Forms.Padding(2)
        Me.CheckBoxExcludeGENParts.Name = "CheckBoxExcludeGENParts"
        Me.CheckBoxExcludeGENParts.Size = New System.Drawing.Size(117, 17)
        Me.CheckBoxExcludeGENParts.TabIndex = 36
        Me.CheckBoxExcludeGENParts.Text = "Exclude GEN Parts"
        Me.CheckBoxExcludeGENParts.UseVisualStyleBackColor = True
        '
        'BtnCanDo
        '
        Me.BtnCanDo.Location = New System.Drawing.Point(738, 274)
        Me.BtnCanDo.Name = "BtnCanDo"
        Me.BtnCanDo.Size = New System.Drawing.Size(75, 23)
        Me.BtnCanDo.TabIndex = 37
        Me.BtnCanDo.Text = "Can Do"
        Me.BtnCanDo.UseVisualStyleBackColor = True
        '
        'FrmMaterialPlanning
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1004, 601)
        Me.Controls.Add(Me.BtnCanDo)
        Me.Controls.Add(Me.CheckBoxExcludeGENParts)
        Me.Controls.Add(Me.btnCtbConsolidatedReport)
        Me.Controls.Add(Me.btnCtb)
        Me.Controls.Add(Me.chkExcludeEwpAllocatedStock)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.MP_ShortagesDataGridView)
        Me.Controls.Add(Me.btnCalcShortages)
        Me.Controls.Add(Me.btnExtractStock)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MP_BOMDataGridView)
        Me.Controls.Add(Me.btnExtractBom)
        Me.Controls.Add(Me.MP_FG_Plan_QtyDataGridView)
        Me.Controls.Add(Me.MP_FG_Plan_QtyBindingNavigator)
        Me.Controls.Add(Me.dgvReports)
        Me.Name = "FrmMaterialPlanning"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Material Planning"
        CType(Me.MP_FG_Plan_QtyBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MP_FG_Plan_QtyBindingNavigator.ResumeLayout(False)
        Me.MP_FG_Plan_QtyBindingNavigator.PerformLayout()
        CType(Me.MP_FG_Plan_QtyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetSigmaLocalDb, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MP_FG_Plan_QtyDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MP_BOMDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MP_BOMBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.MP_ShortagesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MP_ShortagesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvReports, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetSigmaLocalDb As DataSetSigmaLocalDb
    Friend WithEvents MP_FG_Plan_QtyBindingSource As BindingSource
    Friend WithEvents MP_FG_Plan_QtyTableAdapter As DataSetSigmaLocalDbTableAdapters.MP_FG_Plan_QtyTableAdapter
    Friend WithEvents TableAdapterManager As DataSetSigmaLocalDbTableAdapters.TableAdapterManager
    Friend WithEvents MP_FG_Plan_QtyBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents MP_FG_Plan_QtyBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents MP_FG_Plan_QtyDataGridView As DataGridView
    Friend WithEvents btnExtractBom As Button
    Friend WithEvents MP_BOMBindingSource As BindingSource
    Friend WithEvents MP_BOMTableAdapter As DataSetSigmaLocalDbTableAdapters.MP_BOMTableAdapter
    Friend WithEvents MP_BOMDataGridView As DataGridView
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents StatusLabel As ToolStripStatusLabel
    Friend WithEvents btnExtractStock As Button
    Friend WithEvents btnCalcShortages As Button
    Friend WithEvents MP_ShortagesBindingSource As BindingSource
    Friend WithEvents MP_ShortagesTableAdapter As DataSetSigmaLocalDbTableAdapters.MP_ShortagesTableAdapter
    Friend WithEvents MP_ShortagesDataGridView As DataGridView
    Friend WithEvents btnExport As Button
    Friend WithEvents chkExcludeEwpAllocatedStock As CheckBox
    Friend WithEvents FG_Part_Number_BOM As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents QtyPerUnit As DataGridViewTextBoxColumn
    Friend WithEvents btnCtb As Button
    Friend WithEvents FG_Part_Number As DataGridViewTextBoxColumn
    Friend WithEvents Plan_Qty As DataGridViewTextBoxColumn
    Friend WithEvents CustomerRequiredDate As DataGridViewTextBoxColumn
    Friend WithEvents Priority As DataGridViewTextBoxColumn
    Friend WithEvents FG_Part_ID As DataGridViewTextBoxColumn
    Friend WithEvents dgvReports As DataGridView
    Friend WithEvents btnCtbConsolidatedReport As Button
    Friend WithEvents CheckBoxExcludeGENParts As CheckBox
    Friend WithEvents PartNb As DataGridViewTextBoxColumn
    Friend WithEvents ItemDescription As DataGridViewTextBoxColumn
    Friend WithEvents ItemType As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents TotalStock As DataGridViewTextBoxColumn
    Friend WithEvents ERM_On_Hold As DataGridViewTextBoxColumn
    Friend WithEvents EDC_On_Hold As DataGridViewTextBoxColumn
    Friend WithEvents ECM As DataGridViewTextBoxColumn
    Friend WithEvents BtnCanDo As Button
End Class
