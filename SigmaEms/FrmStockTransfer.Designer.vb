<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmStockTransfer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStockTransfer))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.StockTrasferHeaderBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.StockTrasferHeaderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPurchase = New SigmaEms.DataSetPurchase()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.StockTrasferHeaderBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.StockTrasferHeaderDataGridView = New System.Windows.Forms.DataGridView()
        Me.STId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.STNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.STRequestedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Initiator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StoresApprover = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.StoresApproverBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectLeadApprover = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProjectLeadApproverBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PlanningApprover = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PlanningApproverBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PEApprover = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PEApproverBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CEApprover = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.CEApproverBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FinanceApprover = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.FinanceApproverBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.IGIApprover = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.IGIApproverBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StockTransferDetaileBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StockTransferDetaileDataGridView = New System.Windows.Forms.DataGridView()
        Me.StatusListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FinalStatusListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Button_Import = New System.Windows.Forms.Button()
        Me.ButtonAddNew = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.txtFilter1 = New System.Windows.Forms.TextBox()
        Me.filterLabel1 = New System.Windows.Forms.Label()
        Me.prdNameLabel = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SendMail = New System.Windows.Forms.Button()
        Me.StockTransferMasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StockTrasferHeaderTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.StockTrasferHeaderTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPurchaseTableAdapters.TableAdapterManager()
        Me.StockTransferDetaileTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.StockTransferDetaileTableAdapter()
        Me.StockTransferMasterListTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.StockTransferMasterListTableAdapter()
        Me.StockTransferMasterListBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.StatusListTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.StatusListTableAdapter()
        Me.StoresApproverTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.StoresApproverTableAdapter()
        Me.ProjectLeadApproverTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.ProjectLeadApproverTableAdapter()
        Me.PlanningApproverTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.PlanningApproverTableAdapter()
        Me.PEApproverTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.PEApproverTableAdapter()
        Me.CEApproverTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.CEApproverTableAdapter()
        Me.FinanceApproverTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.FinanceApproverTableAdapter()
        Me.IGIApproverTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.IGIApproverTableAdapter()
        Me.FinalStatusListTableAdapter = New SigmaEms.DataSetPurchaseTableAdapters.FinalStatusListTableAdapter()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PhysicalMPN = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StoresApproval = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProjectLeadApproval = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PlannerApproval = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PEApproval = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.CEApproval = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.IGIApproval = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.StoresUpdate = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.FinanceApproval = New System.Windows.Forms.DataGridViewComboBoxColumn()
        CType(Me.StockTrasferHeaderBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StockTrasferHeaderBindingNavigator.SuspendLayout()
        CType(Me.StockTrasferHeaderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPurchase, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockTrasferHeaderDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StoresApproverBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectLeadApproverBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PlanningApproverBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PEApproverBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CEApproverBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FinanceApproverBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.IGIApproverBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockTransferDetaileBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockTransferDetaileDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StatusListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FinalStatusListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockTransferMasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockTransferMasterListBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'StockTrasferHeaderBindingNavigator
        '
        Me.StockTrasferHeaderBindingNavigator.AddNewItem = Nothing
        Me.StockTrasferHeaderBindingNavigator.BindingSource = Me.StockTrasferHeaderBindingSource
        Me.StockTrasferHeaderBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.StockTrasferHeaderBindingNavigator.DeleteItem = Nothing
        Me.StockTrasferHeaderBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.StockTrasferHeaderBindingNavigatorSaveItem})
        Me.StockTrasferHeaderBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.StockTrasferHeaderBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.StockTrasferHeaderBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.StockTrasferHeaderBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.StockTrasferHeaderBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.StockTrasferHeaderBindingNavigator.Name = "StockTrasferHeaderBindingNavigator"
        Me.StockTrasferHeaderBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.StockTrasferHeaderBindingNavigator.Size = New System.Drawing.Size(1419, 25)
        Me.StockTrasferHeaderBindingNavigator.TabIndex = 0
        Me.StockTrasferHeaderBindingNavigator.Text = "BindingNavigator1"
        '
        'StockTrasferHeaderBindingSource
        '
        Me.StockTrasferHeaderBindingSource.DataMember = "StockTrasferHeader"
        Me.StockTrasferHeaderBindingSource.DataSource = Me.DataSetPurchase
        '
        'DataSetPurchase
        '
        Me.DataSetPurchase.DataSetName = "DataSetPurchase"
        Me.DataSetPurchase.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'StockTrasferHeaderBindingNavigatorSaveItem
        '
        Me.StockTrasferHeaderBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.StockTrasferHeaderBindingNavigatorSaveItem.Image = CType(resources.GetObject("StockTrasferHeaderBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.StockTrasferHeaderBindingNavigatorSaveItem.Name = "StockTrasferHeaderBindingNavigatorSaveItem"
        Me.StockTrasferHeaderBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.StockTrasferHeaderBindingNavigatorSaveItem.Text = "Save Data"
        '
        'StockTrasferHeaderDataGridView
        '
        Me.StockTrasferHeaderDataGridView.AllowUserToAddRows = False
        Me.StockTrasferHeaderDataGridView.AllowUserToDeleteRows = False
        Me.StockTrasferHeaderDataGridView.AutoGenerateColumns = False
        Me.StockTrasferHeaderDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.StockTrasferHeaderDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.STId, Me.STNo, Me.STRequestedDate, Me.Initiator, Me.StoresApprover, Me.ProjectLeadApprover, Me.PlanningApprover, Me.PEApprover, Me.CEApprover, Me.FinanceApprover, Me.IGIApprover})
        Me.StockTrasferHeaderDataGridView.DataSource = Me.StockTrasferHeaderBindingSource
        Me.StockTrasferHeaderDataGridView.Location = New System.Drawing.Point(12, 73)
        Me.StockTrasferHeaderDataGridView.Name = "StockTrasferHeaderDataGridView"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.StockTrasferHeaderDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.StockTrasferHeaderDataGridView.Size = New System.Drawing.Size(1055, 217)
        Me.StockTrasferHeaderDataGridView.TabIndex = 1
        '
        'STId
        '
        Me.STId.DataPropertyName = "STId"
        Me.STId.HeaderText = "STId"
        Me.STId.Name = "STId"
        Me.STId.ReadOnly = True
        Me.STId.Visible = False
        '
        'STNo
        '
        Me.STNo.DataPropertyName = "STNo"
        Me.STNo.HeaderText = "ST No"
        Me.STNo.Name = "STNo"
        Me.STNo.ReadOnly = True
        '
        'STRequestedDate
        '
        Me.STRequestedDate.DataPropertyName = "STRequestedDate"
        Me.STRequestedDate.HeaderText = "ST Requested Date"
        Me.STRequestedDate.Name = "STRequestedDate"
        '
        'Initiator
        '
        Me.Initiator.DataPropertyName = "Initiator"
        Me.Initiator.HeaderText = "Initiator"
        Me.Initiator.Name = "Initiator"
        '
        'StoresApprover
        '
        Me.StoresApprover.DataPropertyName = "StoresApprover"
        Me.StoresApprover.DataSource = Me.StoresApproverBindingSource
        Me.StoresApprover.DisplayMember = "StoresApprover"
        Me.StoresApprover.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.StoresApprover.HeaderText = "Stores Approver"
        Me.StoresApprover.Name = "StoresApprover"
        Me.StoresApprover.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.StoresApprover.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'StoresApproverBindingSource
        '
        Me.StoresApproverBindingSource.DataMember = "StoresApprover"
        Me.StoresApproverBindingSource.DataSource = Me.DataSetPurchase
        '
        'ProjectLeadApprover
        '
        Me.ProjectLeadApprover.DataPropertyName = "ProjectLeadApprover"
        Me.ProjectLeadApprover.DataSource = Me.ProjectLeadApproverBindingSource
        Me.ProjectLeadApprover.DisplayMember = "ProjectLeadApprover"
        Me.ProjectLeadApprover.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ProjectLeadApprover.HeaderText = "Project Lead Approver"
        Me.ProjectLeadApprover.Name = "ProjectLeadApprover"
        Me.ProjectLeadApprover.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProjectLeadApprover.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'ProjectLeadApproverBindingSource
        '
        Me.ProjectLeadApproverBindingSource.DataMember = "ProjectLeadApprover"
        Me.ProjectLeadApproverBindingSource.DataSource = Me.DataSetPurchase
        '
        'PlanningApprover
        '
        Me.PlanningApprover.DataPropertyName = "PlanningApprover"
        Me.PlanningApprover.DataSource = Me.PlanningApproverBindingSource
        Me.PlanningApprover.DisplayMember = "PlanningApprover"
        Me.PlanningApprover.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PlanningApprover.HeaderText = "Planning Approver"
        Me.PlanningApprover.Name = "PlanningApprover"
        Me.PlanningApprover.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PlanningApprover.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'PlanningApproverBindingSource
        '
        Me.PlanningApproverBindingSource.DataMember = "PlanningApprover"
        Me.PlanningApproverBindingSource.DataSource = Me.DataSetPurchase
        '
        'PEApprover
        '
        Me.PEApprover.DataPropertyName = "PEApprover"
        Me.PEApprover.DataSource = Me.PEApproverBindingSource
        Me.PEApprover.DisplayMember = "PEApprover"
        Me.PEApprover.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PEApprover.HeaderText = "PE Approver"
        Me.PEApprover.Name = "PEApprover"
        Me.PEApprover.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PEApprover.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'PEApproverBindingSource
        '
        Me.PEApproverBindingSource.DataMember = "PEApprover"
        Me.PEApproverBindingSource.DataSource = Me.DataSetPurchase
        '
        'CEApprover
        '
        Me.CEApprover.DataPropertyName = "CEApprover"
        Me.CEApprover.DataSource = Me.CEApproverBindingSource
        Me.CEApprover.DisplayMember = "CEApprover"
        Me.CEApprover.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CEApprover.HeaderText = "CE Approver"
        Me.CEApprover.Name = "CEApprover"
        Me.CEApprover.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CEApprover.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'CEApproverBindingSource
        '
        Me.CEApproverBindingSource.DataMember = "CEApprover"
        Me.CEApproverBindingSource.DataSource = Me.DataSetPurchase
        '
        'FinanceApprover
        '
        Me.FinanceApprover.DataPropertyName = "FinanceApprover"
        Me.FinanceApprover.DataSource = Me.FinanceApproverBindingSource
        Me.FinanceApprover.DisplayMember = "FinanceApprover"
        Me.FinanceApprover.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.FinanceApprover.HeaderText = "Finance Approver"
        Me.FinanceApprover.Name = "FinanceApprover"
        Me.FinanceApprover.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.FinanceApprover.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'FinanceApproverBindingSource
        '
        Me.FinanceApproverBindingSource.DataMember = "FinanceApprover"
        Me.FinanceApproverBindingSource.DataSource = Me.DataSetPurchase
        '
        'IGIApprover
        '
        Me.IGIApprover.DataPropertyName = "IGIApprover"
        Me.IGIApprover.DataSource = Me.IGIApproverBindingSource
        Me.IGIApprover.DisplayMember = "IGIApprover"
        Me.IGIApprover.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.IGIApprover.HeaderText = "IGI Approver"
        Me.IGIApprover.Name = "IGIApprover"
        Me.IGIApprover.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.IGIApprover.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'IGIApproverBindingSource
        '
        Me.IGIApproverBindingSource.DataMember = "IGIApprover"
        Me.IGIApproverBindingSource.DataSource = Me.DataSetPurchase
        '
        'StockTransferDetaileBindingSource
        '
        Me.StockTransferDetaileBindingSource.DataMember = "FK_StockTransferDetaile_StockTrasferHeader"
        Me.StockTransferDetaileBindingSource.DataSource = Me.StockTrasferHeaderBindingSource
        '
        'StockTransferDetaileDataGridView
        '
        Me.StockTransferDetaileDataGridView.AllowUserToAddRows = False
        Me.StockTransferDetaileDataGridView.AllowUserToDeleteRows = False
        Me.StockTransferDetaileDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.StockTransferDetaileDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.StockTransferDetaileDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.StockTransferDetaileDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn19, Me.PhysicalMPN, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn20, Me.StoresApproval, Me.ProjectLeadApproval, Me.PlannerApproval, Me.PEApproval, Me.CEApproval, Me.IGIApproval, Me.StoresUpdate, Me.FinanceApproval})
        Me.StockTransferDetaileDataGridView.DataSource = Me.StockTransferDetaileBindingSource
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.StockTransferDetaileDataGridView.DefaultCellStyle = DataGridViewCellStyle3
        Me.StockTransferDetaileDataGridView.Location = New System.Drawing.Point(12, 345)
        Me.StockTransferDetaileDataGridView.Name = "StockTransferDetaileDataGridView"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.StockTransferDetaileDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.StockTransferDetaileDataGridView.Size = New System.Drawing.Size(1395, 336)
        Me.StockTransferDetaileDataGridView.TabIndex = 2
        '
        'StatusListBindingSource
        '
        Me.StatusListBindingSource.DataMember = "StatusList"
        Me.StatusListBindingSource.DataSource = Me.DataSetPurchase
        '
        'FinalStatusListBindingSource
        '
        Me.FinalStatusListBindingSource.DataMember = "FinalStatusList"
        Me.FinalStatusListBindingSource.DataSource = Me.DataSetPurchase
        '
        'Button_Import
        '
        Me.Button_Import.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Import.Location = New System.Drawing.Point(947, 305)
        Me.Button_Import.Name = "Button_Import"
        Me.Button_Import.Size = New System.Drawing.Size(103, 30)
        Me.Button_Import.TabIndex = 3
        Me.Button_Import.Text = "Import"
        Me.Button_Import.UseVisualStyleBackColor = True
        '
        'ButtonAddNew
        '
        Me.ButtonAddNew.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonAddNew.Location = New System.Drawing.Point(606, 38)
        Me.ButtonAddNew.Name = "ButtonAddNew"
        Me.ButtonAddNew.Size = New System.Drawing.Size(103, 30)
        Me.ButtonAddNew.TabIndex = 4
        Me.ButtonAddNew.Text = "Add New"
        Me.ButtonAddNew.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(715, 44)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 54
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(944, 47)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 53
        Me.filterLabel.Text = "Filter"
        '
        'txtFilter1
        '
        Me.txtFilter1.Location = New System.Drawing.Point(1058, 311)
        Me.txtFilter1.Name = "txtFilter1"
        Me.txtFilter1.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter1.TabIndex = 58
        '
        'filterLabel1
        '
        Me.filterLabel1.AutoSize = True
        Me.filterLabel1.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel1.Location = New System.Drawing.Point(1287, 315)
        Me.filterLabel1.Name = "filterLabel1"
        Me.filterLabel1.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel1.TabIndex = 57
        Me.filterLabel1.Text = "Filter"
        '
        'prdNameLabel
        '
        Me.prdNameLabel.AutoSize = True
        Me.prdNameLabel.BackColor = System.Drawing.SystemColors.Info
        Me.prdNameLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prdNameLabel.ForeColor = System.Drawing.Color.Blue
        Me.prdNameLabel.Location = New System.Drawing.Point(12, 315)
        Me.prdNameLabel.Name = "prdNameLabel"
        Me.prdNameLabel.Size = New System.Drawing.Size(179, 20)
        Me.prdNameLabel.TabIndex = 59
        Me.prdNameLabel.Text = "Stock Transfer Detail"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.Info
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(12, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(191, 20)
        Me.Label1.TabIndex = 60
        Me.Label1.Text = "Stock Transfer Header"
        '
        'SendMail
        '
        Me.SendMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SendMail.Location = New System.Drawing.Point(500, 38)
        Me.SendMail.Name = "SendMail"
        Me.SendMail.Size = New System.Drawing.Size(100, 29)
        Me.SendMail.TabIndex = 63
        Me.SendMail.Text = "Send Email"
        Me.SendMail.UseVisualStyleBackColor = True
        '
        'StockTransferMasterListBindingSource
        '
        Me.StockTransferMasterListBindingSource.DataMember = "StockTransferMasterList"
        Me.StockTransferMasterListBindingSource.DataSource = Me.DataSetPurchase
        '
        'StockTrasferHeaderTableAdapter
        '
        Me.StockTrasferHeaderTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.CEApproverTableAdapter = Nothing
        Me.TableAdapterManager.FinalStatusListTableAdapter = Nothing
        Me.TableAdapterManager.FinanceApproverTableAdapter = Nothing
        Me.TableAdapterManager.IGIApproverTableAdapter = Nothing
        Me.TableAdapterManager.PEApproverTableAdapter = Nothing
        Me.TableAdapterManager.PlanningApproverTableAdapter = Nothing
        Me.TableAdapterManager.ProjectLeadApproverTableAdapter = Nothing
        Me.TableAdapterManager.StatusListTableAdapter = Nothing
        Me.TableAdapterManager.StockTransferDetaileTableAdapter = Me.StockTransferDetaileTableAdapter
        Me.TableAdapterManager.StockTransferMasterListTableAdapter = Nothing
        Me.TableAdapterManager.StockTrasferHeaderTableAdapter = Me.StockTrasferHeaderTableAdapter
        Me.TableAdapterManager.StoresApproverTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPurchaseTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'StockTransferDetaileTableAdapter
        '
        Me.StockTransferDetaileTableAdapter.ClearBeforeFill = True
        '
        'StockTransferMasterListTableAdapter
        '
        Me.StockTransferMasterListTableAdapter.ClearBeforeFill = True
        '
        'StockTransferMasterListBindingSource1
        '
        Me.StockTransferMasterListBindingSource1.DataMember = "StockTransferMasterList"
        Me.StockTransferMasterListBindingSource1.DataSource = Me.DataSetPurchase
        '
        'StatusListTableAdapter
        '
        Me.StatusListTableAdapter.ClearBeforeFill = True
        '
        'StoresApproverTableAdapter
        '
        Me.StoresApproverTableAdapter.ClearBeforeFill = True
        '
        'ProjectLeadApproverTableAdapter
        '
        Me.ProjectLeadApproverTableAdapter.ClearBeforeFill = True
        '
        'PlanningApproverTableAdapter
        '
        Me.PlanningApproverTableAdapter.ClearBeforeFill = True
        '
        'PEApproverTableAdapter
        '
        Me.PEApproverTableAdapter.ClearBeforeFill = True
        '
        'CEApproverTableAdapter
        '
        Me.CEApproverTableAdapter.ClearBeforeFill = True
        '
        'FinanceApproverTableAdapter
        '
        Me.FinanceApproverTableAdapter.ClearBeforeFill = True
        '
        'IGIApproverTableAdapter
        '
        Me.IGIApproverTableAdapter.ClearBeforeFill = True
        '
        'FinalStatusListTableAdapter
        '
        Me.FinalStatusListTableAdapter.ClearBeforeFill = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.Info
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Blue
        Me.Label2.Location = New System.Drawing.Point(1070, 48)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 17)
        Me.Label2.TabIndex = 62
        Me.Label2.Text = "Error Status"
        '
        'ListBox1
        '
        Me.ListBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 15
        Me.ListBox1.Location = New System.Drawing.Point(1073, 75)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(344, 214)
        Me.ListBox1.TabIndex = 61
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "STDetailD"
        Me.DataGridViewTextBoxColumn12.HeaderText = "STDetailD"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        Me.DataGridViewTextBoxColumn12.Visible = False
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "STId"
        Me.DataGridViewTextBoxColumn13.HeaderText = "STId"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.Visible = False
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "FromCPN"
        Me.DataGridViewTextBoxColumn15.HeaderText = "From CPN"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "MFR"
        Me.DataGridViewTextBoxColumn14.HeaderText = "MFR"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "MPN"
        Me.DataGridViewTextBoxColumn16.HeaderText = "MPN"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "ToCPN"
        Me.DataGridViewTextBoxColumn17.HeaderText = "To CPN"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "RequestedQty"
        Me.DataGridViewTextBoxColumn19.HeaderText = "Requested Qty"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'PhysicalMPN
        '
        Me.PhysicalMPN.DataPropertyName = "PhysicalMPN"
        Me.PhysicalMPN.HeaderText = "Physical MPN"
        Me.PhysicalMPN.Name = "PhysicalMPN"
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "StoresConfirmedQty"
        Me.DataGridViewTextBoxColumn18.HeaderText = "Physical Qty"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "StoresRemarks"
        Me.DataGridViewTextBoxColumn20.HeaderText = "Stores Remarks"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        '
        'StoresApproval
        '
        Me.StoresApproval.DataPropertyName = "StoresApproval"
        Me.StoresApproval.DataSource = Me.StatusListBindingSource
        Me.StoresApproval.DisplayMember = "Status"
        Me.StoresApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.StoresApproval.HeaderText = "Stores Approval"
        Me.StoresApproval.Name = "StoresApproval"
        Me.StoresApproval.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.StoresApproval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'ProjectLeadApproval
        '
        Me.ProjectLeadApproval.DataPropertyName = "ProjectLeadApproval"
        Me.ProjectLeadApproval.DataSource = Me.StatusListBindingSource
        Me.ProjectLeadApproval.DisplayMember = "Status"
        Me.ProjectLeadApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ProjectLeadApproval.HeaderText = "Project Lead Approval"
        Me.ProjectLeadApproval.Name = "ProjectLeadApproval"
        Me.ProjectLeadApproval.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProjectLeadApproval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'PlannerApproval
        '
        Me.PlannerApproval.DataPropertyName = "PlannerApproval"
        Me.PlannerApproval.DataSource = Me.StatusListBindingSource
        Me.PlannerApproval.DisplayMember = "Status"
        Me.PlannerApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PlannerApproval.HeaderText = "Planner Approval"
        Me.PlannerApproval.Name = "PlannerApproval"
        Me.PlannerApproval.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PlannerApproval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'PEApproval
        '
        Me.PEApproval.DataPropertyName = "PEApproval"
        Me.PEApproval.DataSource = Me.StatusListBindingSource
        Me.PEApproval.DisplayMember = "Status"
        Me.PEApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PEApproval.HeaderText = "PE Approval"
        Me.PEApproval.Name = "PEApproval"
        Me.PEApproval.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PEApproval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'CEApproval
        '
        Me.CEApproval.DataPropertyName = "CEApproval"
        Me.CEApproval.DataSource = Me.StatusListBindingSource
        Me.CEApproval.DisplayMember = "Status"
        Me.CEApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CEApproval.HeaderText = "CE Approval"
        Me.CEApproval.Name = "CEApproval"
        Me.CEApproval.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CEApproval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'IGIApproval
        '
        Me.IGIApproval.DataPropertyName = "IGIApproval"
        Me.IGIApproval.DataSource = Me.StatusListBindingSource
        Me.IGIApproval.DisplayMember = "Status"
        Me.IGIApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.IGIApproval.HeaderText = "IGI Approval"
        Me.IGIApproval.Name = "IGIApproval"
        Me.IGIApproval.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.IGIApproval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'StoresUpdate
        '
        Me.StoresUpdate.DataPropertyName = "StoresUpdate"
        Me.StoresUpdate.DataSource = Me.FinalStatusListBindingSource
        Me.StoresUpdate.DisplayMember = "FinalStatus"
        Me.StoresUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.StoresUpdate.HeaderText = "Stores Update"
        Me.StoresUpdate.Name = "StoresUpdate"
        Me.StoresUpdate.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.StoresUpdate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'FinanceApproval
        '
        Me.FinanceApproval.DataPropertyName = "FinanceApproval"
        Me.FinanceApproval.DataSource = Me.StatusListBindingSource
        Me.FinanceApproval.DisplayMember = "Status"
        Me.FinanceApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.FinanceApproval.HeaderText = "Finance Approval"
        Me.FinanceApproval.Name = "FinanceApproval"
        Me.FinanceApproval.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.FinanceApproval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'FrmStockTransfer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1419, 696)
        Me.Controls.Add(Me.SendMail)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.prdNameLabel)
        Me.Controls.Add(Me.txtFilter1)
        Me.Controls.Add(Me.filterLabel1)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.ButtonAddNew)
        Me.Controls.Add(Me.Button_Import)
        Me.Controls.Add(Me.StockTransferDetaileDataGridView)
        Me.Controls.Add(Me.StockTrasferHeaderDataGridView)
        Me.Controls.Add(Me.StockTrasferHeaderBindingNavigator)
        Me.Name = "FrmStockTransfer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmStockTransfer"
        CType(Me.StockTrasferHeaderBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StockTrasferHeaderBindingNavigator.ResumeLayout(False)
        Me.StockTrasferHeaderBindingNavigator.PerformLayout()
        CType(Me.StockTrasferHeaderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPurchase, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockTrasferHeaderDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StoresApproverBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectLeadApproverBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PlanningApproverBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PEApproverBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CEApproverBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FinanceApproverBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.IGIApproverBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockTransferDetaileBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockTransferDetaileDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StatusListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FinalStatusListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockTransferMasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockTransferMasterListBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPurchase As DataSetPurchase
    Friend WithEvents StockTrasferHeaderBindingSource As BindingSource
    Friend WithEvents StockTrasferHeaderTableAdapter As DataSetPurchaseTableAdapters.StockTrasferHeaderTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPurchaseTableAdapters.TableAdapterManager
    Friend WithEvents StockTrasferHeaderBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents StockTrasferHeaderBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents StockTransferDetaileTableAdapter As DataSetPurchaseTableAdapters.StockTransferDetaileTableAdapter
    Friend WithEvents StockTrasferHeaderDataGridView As DataGridView
    Friend WithEvents StockTransferDetaileBindingSource As BindingSource
    Friend WithEvents StockTransferDetaileDataGridView As DataGridView
    Friend WithEvents Button_Import As Button
    Friend WithEvents ButtonAddNew As Button
    Friend WithEvents txtFilter As TextBox
    Friend WithEvents filterLabel As Label
    Friend WithEvents StockTransferMasterListBindingSource As BindingSource
    Friend WithEvents StockTransferMasterListTableAdapter As DataSetPurchaseTableAdapters.StockTransferMasterListTableAdapter
    Friend WithEvents StockTransferMasterListBindingSource1 As BindingSource
    Friend WithEvents txtFilter1 As TextBox
    Friend WithEvents filterLabel1 As Label
    Friend WithEvents StatusListBindingSource As BindingSource
    Friend WithEvents StatusListTableAdapter As DataSetPurchaseTableAdapters.StatusListTableAdapter
    Friend WithEvents StoresApproverBindingSource As BindingSource
    Friend WithEvents StoresApproverTableAdapter As DataSetPurchaseTableAdapters.StoresApproverTableAdapter
    Friend WithEvents ProjectLeadApproverBindingSource As BindingSource
    Friend WithEvents ProjectLeadApproverTableAdapter As DataSetPurchaseTableAdapters.ProjectLeadApproverTableAdapter
    Friend WithEvents PlanningApproverBindingSource As BindingSource
    Friend WithEvents PlanningApproverTableAdapter As DataSetPurchaseTableAdapters.PlanningApproverTableAdapter
    Friend WithEvents PEApproverBindingSource As BindingSource
    Friend WithEvents PEApproverTableAdapter As DataSetPurchaseTableAdapters.PEApproverTableAdapter
    Friend WithEvents CEApproverBindingSource As BindingSource
    Friend WithEvents CEApproverTableAdapter As DataSetPurchaseTableAdapters.CEApproverTableAdapter
    Friend WithEvents FinanceApproverBindingSource As BindingSource
    Friend WithEvents FinanceApproverTableAdapter As DataSetPurchaseTableAdapters.FinanceApproverTableAdapter
    Friend WithEvents IGIApproverBindingSource As BindingSource
    Friend WithEvents IGIApproverTableAdapter As DataSetPurchaseTableAdapters.IGIApproverTableAdapter
    Friend WithEvents FinalStatusListBindingSource As BindingSource
    Friend WithEvents FinalStatusListTableAdapter As DataSetPurchaseTableAdapters.FinalStatusListTableAdapter
    Friend WithEvents prdNameLabel As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents STId As DataGridViewTextBoxColumn
    Friend WithEvents STNo As DataGridViewTextBoxColumn
    Friend WithEvents STRequestedDate As DataGridViewTextBoxColumn
    Friend WithEvents Initiator As DataGridViewTextBoxColumn
    Friend WithEvents StoresApprover As DataGridViewComboBoxColumn
    Friend WithEvents ProjectLeadApprover As DataGridViewComboBoxColumn
    Friend WithEvents PlanningApprover As DataGridViewComboBoxColumn
    Friend WithEvents PEApprover As DataGridViewComboBoxColumn
    Friend WithEvents CEApprover As DataGridViewComboBoxColumn
    Friend WithEvents FinanceApprover As DataGridViewComboBoxColumn
    Friend WithEvents IGIApprover As DataGridViewComboBoxColumn
    Friend WithEvents SendMail As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents PhysicalMPN As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents StoresApproval As DataGridViewComboBoxColumn
    Friend WithEvents ProjectLeadApproval As DataGridViewComboBoxColumn
    Friend WithEvents PlannerApproval As DataGridViewComboBoxColumn
    Friend WithEvents PEApproval As DataGridViewComboBoxColumn
    Friend WithEvents CEApproval As DataGridViewComboBoxColumn
    Friend WithEvents IGIApproval As DataGridViewComboBoxColumn
    Friend WithEvents StoresUpdate As DataGridViewComboBoxColumn
    Friend WithEvents FinanceApproval As DataGridViewComboBoxColumn
End Class
