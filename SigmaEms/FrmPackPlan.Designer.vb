<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPackPlan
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPackPlan))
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
        Me.ProductsForPlanningBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.ProductsForPlanningBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPlanning = New SigmaEms.DataSetPlanning()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ProductsForPlanningBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.ProductsForPlanningDataGridView = New System.Windows.Forms.DataGridView()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductionCell = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProductionCellsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SGR = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PlanPriority = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShopFloorWip = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShopFloorWipForPackPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SmtWipForPackPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.PackPlanDataGridView = New System.Windows.Forms.DataGridView()
        Me.PlanDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Shift = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PackPlanProductID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProductsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PackPlanQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PackPlanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DateTimePickerFromDate = New System.Windows.Forms.DateTimePicker()
        Me.txtFromDate = New System.Windows.Forms.MaskedTextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.BtnCreatePackPlan = New System.Windows.Forms.Button()
        Me.btnPrdCells = New System.Windows.Forms.Button()
        Me.ProductsForPlanningTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ProductsForPlanningTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager()
        Me.PackPlanTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.PackPlanTableAdapter()
        Me.ProductsListTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ProductsListTableAdapter()
        Me.ProductionCellsListTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ProductionCellsListTableAdapter()
        Me.btnUpdateWip = New System.Windows.Forms.Button()
        Me.btnReleasePlan = New System.Windows.Forms.Button()
        Me.txtWeekNb = New System.Windows.Forms.MaskedTextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.ProductsForPlanningBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ProductsForPlanningBindingNavigator.SuspendLayout()
        CType(Me.ProductsForPlanningBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsForPlanningDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductionCellsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PackPlanDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PackPlanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ProductsForPlanningBindingNavigator
        '
        Me.ProductsForPlanningBindingNavigator.AddNewItem = Nothing
        Me.ProductsForPlanningBindingNavigator.BindingSource = Me.ProductsForPlanningBindingSource
        Me.ProductsForPlanningBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ProductsForPlanningBindingNavigator.DeleteItem = Nothing
        Me.ProductsForPlanningBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ProductsForPlanningBindingNavigatorSaveItem})
        Me.ProductsForPlanningBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ProductsForPlanningBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ProductsForPlanningBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ProductsForPlanningBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ProductsForPlanningBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ProductsForPlanningBindingNavigator.Name = "ProductsForPlanningBindingNavigator"
        Me.ProductsForPlanningBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ProductsForPlanningBindingNavigator.Size = New System.Drawing.Size(1347, 25)
        Me.ProductsForPlanningBindingNavigator.TabIndex = 0
        Me.ProductsForPlanningBindingNavigator.Text = "BindingNavigator1"
        '
        'ProductsForPlanningBindingSource
        '
        Me.ProductsForPlanningBindingSource.DataMember = "ProductsForPlanning"
        Me.ProductsForPlanningBindingSource.DataSource = Me.DataSetPlanning
        '
        'DataSetPlanning
        '
        Me.DataSetPlanning.DataSetName = "DataSetPlanning"
        Me.DataSetPlanning.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'ProductsForPlanningBindingNavigatorSaveItem
        '
        Me.ProductsForPlanningBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ProductsForPlanningBindingNavigatorSaveItem.Image = CType(resources.GetObject("ProductsForPlanningBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ProductsForPlanningBindingNavigatorSaveItem.Name = "ProductsForPlanningBindingNavigatorSaveItem"
        Me.ProductsForPlanningBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.ProductsForPlanningBindingNavigatorSaveItem.Text = "Save Data"
        '
        'ProductsForPlanningDataGridView
        '
        Me.ProductsForPlanningDataGridView.AllowUserToAddRows = False
        Me.ProductsForPlanningDataGridView.AllowUserToDeleteRows = False
        Me.ProductsForPlanningDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProductsForPlanningDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle15
        Me.ProductsForPlanningDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProductsForPlanningDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductID, Me.ProductCode, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.ProductionCell, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.SGR, Me.PlanPriority, Me.ShopFloorWip, Me.ShopFloorWipForPackPlan, Me.SmtWipForPackPlan})
        Me.ProductsForPlanningDataGridView.DataSource = Me.ProductsForPlanningBindingSource
        Me.ProductsForPlanningDataGridView.Location = New System.Drawing.Point(12, 87)
        Me.ProductsForPlanningDataGridView.Name = "ProductsForPlanningDataGridView"
        Me.ProductsForPlanningDataGridView.RowHeadersWidth = 25
        Me.ProductsForPlanningDataGridView.Size = New System.Drawing.Size(868, 568)
        Me.ProductsForPlanningDataGridView.TabIndex = 1
        '
        'ProductID
        '
        Me.ProductID.DataPropertyName = "ProductID"
        Me.ProductID.HeaderText = "ProductID"
        Me.ProductID.Name = "ProductID"
        Me.ProductID.ReadOnly = True
        Me.ProductID.Visible = False
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ProductCode.DefaultCellStyle = DataGridViewCellStyle16
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ProductDescription"
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle17
        Me.DataGridViewTextBoxColumn3.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Project"
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle18
        Me.DataGridViewTextBoxColumn4.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 60
        '
        'ProductionCell
        '
        Me.ProductionCell.DataPropertyName = "ProductionCell"
        Me.ProductionCell.DataSource = Me.ProductionCellsListBindingSource
        Me.ProductionCell.DisplayMember = "ProductionCellName"
        Me.ProductionCell.HeaderText = "Cell"
        Me.ProductionCell.Name = "ProductionCell"
        Me.ProductionCell.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProductionCell.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ProductionCell.ValueMember = "ProductionCellName"
        Me.ProductionCell.Width = 160
        '
        'ProductionCellsListBindingSource
        '
        Me.ProductionCellsListBindingSource.DataMember = "ProductionCellsList"
        Me.ProductionCellsListBindingSource.DataSource = Me.DataSetPlanning
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "ProductType"
        DataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.DataGridViewTextBoxColumn5.DefaultCellStyle = DataGridViewCellStyle19
        Me.DataGridViewTextBoxColumn5.HeaderText = "Product Type"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 50
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "UnitPriceUSD"
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle20
        Me.DataGridViewTextBoxColumn6.HeaderText = "Unit Price (USD)"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Width = 50
        '
        'SGR
        '
        Me.SGR.DataPropertyName = "SGR"
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.SGR.DefaultCellStyle = DataGridViewCellStyle21
        Me.SGR.HeaderText = "SGR"
        Me.SGR.Name = "SGR"
        Me.SGR.Width = 50
        '
        'PlanPriority
        '
        Me.PlanPriority.DataPropertyName = "PlanPriority"
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.PlanPriority.DefaultCellStyle = DataGridViewCellStyle22
        Me.PlanPriority.HeaderText = "Plan Priority"
        Me.PlanPriority.Name = "PlanPriority"
        Me.PlanPriority.Width = 50
        '
        'ShopFloorWip
        '
        Me.ShopFloorWip.DataPropertyName = "ShopFloorWip"
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle23.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ShopFloorWip.DefaultCellStyle = DataGridViewCellStyle23
        Me.ShopFloorWip.HeaderText = "Shop Floor WIP"
        Me.ShopFloorWip.Name = "ShopFloorWip"
        Me.ShopFloorWip.ReadOnly = True
        Me.ShopFloorWip.Width = 60
        '
        'ShopFloorWipForPackPlan
        '
        Me.ShopFloorWipForPackPlan.DataPropertyName = "ShopFloorWipForPackPlan"
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.ShopFloorWipForPackPlan.DefaultCellStyle = DataGridViewCellStyle24
        Me.ShopFloorWipForPackPlan.HeaderText = "Shop Floor WIP for pack plan"
        Me.ShopFloorWipForPackPlan.Name = "ShopFloorWipForPackPlan"
        Me.ShopFloorWipForPackPlan.Width = 80
        '
        'SmtWipForPackPlan
        '
        Me.SmtWipForPackPlan.DataPropertyName = "SmtWipForPackPlan"
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle25.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmtWipForPackPlan.DefaultCellStyle = DataGridViewCellStyle25
        Me.SmtWipForPackPlan.HeaderText = "SMT WIP"
        Me.SmtWipForPackPlan.Name = "SmtWipForPackPlan"
        Me.SmtWipForPackPlan.ReadOnly = True
        Me.SmtWipForPackPlan.Width = 60
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(36, 52)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 48
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(265, 55)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 47
        Me.filterLabel.Text = "Filter"
        '
        'PackPlanDataGridView
        '
        Me.PackPlanDataGridView.AllowUserToDeleteRows = False
        Me.PackPlanDataGridView.AutoGenerateColumns = False
        Me.PackPlanDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PackPlanDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PackPlanDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PlanDate, Me.Shift, Me.PackPlanProductID, Me.PackPlanQty})
        Me.PackPlanDataGridView.DataSource = Me.PackPlanBindingSource
        Me.PackPlanDataGridView.Location = New System.Drawing.Point(892, 87)
        Me.PackPlanDataGridView.Name = "PackPlanDataGridView"
        Me.PackPlanDataGridView.ReadOnly = True
        Me.PackPlanDataGridView.Size = New System.Drawing.Size(443, 568)
        Me.PackPlanDataGridView.TabIndex = 48
        '
        'PlanDate
        '
        Me.PlanDate.DataPropertyName = "PlanDate"
        DataGridViewCellStyle26.Format = "dd-MM-yyyy (ddd)"
        DataGridViewCellStyle26.NullValue = Nothing
        Me.PlanDate.DefaultCellStyle = DataGridViewCellStyle26
        Me.PlanDate.HeaderText = "Plan Date"
        Me.PlanDate.Name = "PlanDate"
        Me.PlanDate.ReadOnly = True
        '
        'Shift
        '
        Me.Shift.DataPropertyName = "Shift"
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Shift.DefaultCellStyle = DataGridViewCellStyle27
        Me.Shift.HeaderText = "Shift"
        Me.Shift.Name = "Shift"
        Me.Shift.ReadOnly = True
        Me.Shift.Width = 50
        '
        'PackPlanProductID
        '
        Me.PackPlanProductID.DataPropertyName = "ProductID"
        Me.PackPlanProductID.DataSource = Me.ProductsListBindingSource
        Me.PackPlanProductID.DisplayMember = "ProductCode"
        Me.PackPlanProductID.HeaderText = "Product Code"
        Me.PackPlanProductID.Name = "PackPlanProductID"
        Me.PackPlanProductID.ReadOnly = True
        Me.PackPlanProductID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PackPlanProductID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.PackPlanProductID.ValueMember = "ProductID"
        Me.PackPlanProductID.Width = 170
        '
        'ProductsListBindingSource
        '
        Me.ProductsListBindingSource.DataMember = "ProductsList"
        Me.ProductsListBindingSource.DataSource = Me.DataSetPlanning
        '
        'PackPlanQty
        '
        Me.PackPlanQty.DataPropertyName = "Qty"
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.PackPlanQty.DefaultCellStyle = DataGridViewCellStyle28
        Me.PackPlanQty.HeaderText = "Qty"
        Me.PackPlanQty.Name = "PackPlanQty"
        Me.PackPlanQty.ReadOnly = True
        Me.PackPlanQty.Width = 60
        '
        'PackPlanBindingSource
        '
        Me.PackPlanBindingSource.DataMember = "PackPlan"
        Me.PackPlanBindingSource.DataSource = Me.DataSetPlanning
        '
        'DateTimePickerFromDate
        '
        Me.DateTimePickerFromDate.Location = New System.Drawing.Point(635, 6)
        Me.DateTimePickerFromDate.Name = "DateTimePickerFromDate"
        Me.DateTimePickerFromDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerFromDate.TabIndex = 51
        '
        'txtFromDate
        '
        Me.txtFromDate.Location = New System.Drawing.Point(563, 6)
        Me.txtFromDate.Mask = "00->LLL-0000"
        Me.txtFromDate.Name = "txtFromDate"
        Me.txtFromDate.Size = New System.Drawing.Size(92, 20)
        Me.txtFromDate.TabIndex = 50
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(499, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(58, 13)
        Me.Label5.TabIndex = 49
        Me.Label5.Text = "Start Date:"
        '
        'BtnCreatePackPlan
        '
        Me.BtnCreatePackPlan.Location = New System.Drawing.Point(782, 4)
        Me.BtnCreatePackPlan.Name = "BtnCreatePackPlan"
        Me.BtnCreatePackPlan.Size = New System.Drawing.Size(98, 23)
        Me.BtnCreatePackPlan.TabIndex = 52
        Me.BtnCreatePackPlan.Text = "Create Pack Plan"
        Me.BtnCreatePackPlan.UseVisualStyleBackColor = True
        '
        'btnPrdCells
        '
        Me.btnPrdCells.Location = New System.Drawing.Point(563, 49)
        Me.btnPrdCells.Name = "btnPrdCells"
        Me.btnPrdCells.Size = New System.Drawing.Size(92, 23)
        Me.btnPrdCells.TabIndex = 53
        Me.btnPrdCells.Text = "Production Cells"
        Me.btnPrdCells.UseVisualStyleBackColor = True
        '
        'ProductsForPlanningTableAdapter
        '
        Me.ProductsForPlanningTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.PackPlanTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsForPlanningTableAdapter = Me.ProductsForPlanningTableAdapter
        Me.TableAdapterManager.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PackPlanTableAdapter
        '
        Me.PackPlanTableAdapter.ClearBeforeFill = True
        '
        'ProductsListTableAdapter
        '
        Me.ProductsListTableAdapter.ClearBeforeFill = True
        '
        'ProductionCellsListTableAdapter
        '
        Me.ProductionCellsListTableAdapter.ClearBeforeFill = True
        '
        'btnUpdateWip
        '
        Me.btnUpdateWip.Location = New System.Drawing.Point(675, 4)
        Me.btnUpdateWip.Name = "btnUpdateWip"
        Me.btnUpdateWip.Size = New System.Drawing.Size(75, 23)
        Me.btnUpdateWip.TabIndex = 54
        Me.btnUpdateWip.Text = "Update WIP"
        Me.btnUpdateWip.UseVisualStyleBackColor = True
        '
        'btnReleasePlan
        '
        Me.btnReleasePlan.Location = New System.Drawing.Point(1115, 4)
        Me.btnReleasePlan.Name = "btnReleasePlan"
        Me.btnReleasePlan.Size = New System.Drawing.Size(93, 23)
        Me.btnReleasePlan.TabIndex = 57
        Me.btnReleasePlan.Text = "Release Plan"
        Me.btnReleasePlan.UseVisualStyleBackColor = True
        '
        'txtWeekNb
        '
        Me.txtWeekNb.Location = New System.Drawing.Point(1059, 6)
        Me.txtWeekNb.Mask = "0000"
        Me.txtWeekNb.Name = "txtWeekNb"
        Me.txtWeekNb.Size = New System.Drawing.Size(50, 20)
        Me.txtWeekNb.TabIndex = 56
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(997, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 13)
        Me.Label2.TabIndex = 55
        Me.Label2.Text = "Week No."
        '
        'FrmPackPlan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1347, 675)
        Me.Controls.Add(Me.btnReleasePlan)
        Me.Controls.Add(Me.txtWeekNb)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnUpdateWip)
        Me.Controls.Add(Me.btnPrdCells)
        Me.Controls.Add(Me.BtnCreatePackPlan)
        Me.Controls.Add(Me.DateTimePickerFromDate)
        Me.Controls.Add(Me.txtFromDate)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.PackPlanDataGridView)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.ProductsForPlanningDataGridView)
        Me.Controls.Add(Me.ProductsForPlanningBindingNavigator)
        Me.Name = "FrmPackPlan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pack Plan"
        CType(Me.ProductsForPlanningBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ProductsForPlanningBindingNavigator.ResumeLayout(False)
        Me.ProductsForPlanningBindingNavigator.PerformLayout()
        CType(Me.ProductsForPlanningBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsForPlanningDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductionCellsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PackPlanDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PackPlanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPlanning As SigmaEms.DataSetPlanning
    Friend WithEvents ProductsForPlanningBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsForPlanningTableAdapter As SigmaEms.DataSetPlanningTableAdapters.ProductsForPlanningTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager
    Friend WithEvents ProductsForPlanningBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ProductsForPlanningBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents ProductsForPlanningDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents PackPlanBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PackPlanTableAdapter As SigmaEms.DataSetPlanningTableAdapters.PackPlanTableAdapter
    Friend WithEvents PackPlanDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ProductsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsListTableAdapter As SigmaEms.DataSetPlanningTableAdapters.ProductsListTableAdapter
    Friend WithEvents DateTimePickerFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtFromDate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents BtnCreatePackPlan As System.Windows.Forms.Button
    Friend WithEvents ProductionCellsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductionCellsListTableAdapter As SigmaEms.DataSetPlanningTableAdapters.ProductionCellsListTableAdapter
    Friend WithEvents btnPrdCells As System.Windows.Forms.Button
    Friend WithEvents ProductID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductionCell As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SGR As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PlanPriority As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ShopFloorWip As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ShopFloorWipForPackPlan As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SmtWipForPackPlan As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PlanDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Shift As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PackPlanProductID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PackPlanQty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnUpdateWip As System.Windows.Forms.Button
    Friend WithEvents btnReleasePlan As System.Windows.Forms.Button
    Friend WithEvents txtWeekNb As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
