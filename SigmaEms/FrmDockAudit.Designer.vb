<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDockAudit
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
        Dim Label4 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDockAudit))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DockAuditLotBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.DockAuditLotBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetQa = New SigmaEms.DataSetQa()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.DockAuditLotBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.DockAuditLotDataGridView = New System.Windows.Forms.DataGridView()
        Me.DockAuditID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DockAuditDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Project = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyOffered = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyInspected = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DockAuditResult = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AuditedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DockAuditDefectsMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.cmbProject = New System.Windows.Forms.ComboBox()
        Me.ProjectNamesForDockAuditBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.cmbPrd = New System.Windows.Forms.ComboBox()
        Me.PrdListForDockAuditBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.txtQtyOffered = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnCreateNew = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.DockAuditLotTableAdapter = New SigmaEms.DataSetQaTableAdapters.DockAuditLotTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetQaTableAdapters.TableAdapterManager()
        Me.ProjectNamesForDockAuditTableAdapter = New SigmaEms.DataSetQaTableAdapters.ProjectNamesForDockAuditTableAdapter()
        Me.PrdListForDockAuditTableAdapter = New SigmaEms.DataSetQaTableAdapters.PrdListForDockAuditTableAdapter()
        Me.DockAuditDefectsMasterTableAdapter = New SigmaEms.DataSetQaTableAdapters.DockAuditDefectsMasterTableAdapter()
        Me.DockAuditLotSerialNosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DockAuditLotSerialNosTableAdapter = New SigmaEms.DataSetQaTableAdapters.DockAuditLotSerialNosTableAdapter()
        Me.DockAuditLotSerialNosDataGridView = New System.Windows.Forms.DataGridView()
        Me.DockAuditLotSerialNbID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DockAuditLotSerialNosDefectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DockAuditLotSerialNosDefectsTableAdapter = New SigmaEms.DataSetQaTableAdapters.DockAuditLotSerialNosDefectsTableAdapter()
        Me.DockAuditLotSerialNosDefectsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DefectCode = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DefectCategory = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DefectFileLink = New System.Windows.Forms.DataGridViewLinkColumn()
        Me.colBrowseFile = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.LabelInspectedQty = New System.Windows.Forms.Label()
        Me.txtScanSlNbToAdd = New System.Windows.Forms.TextBox()
        Me.LabelSerialNb = New System.Windows.Forms.Label()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.txtFilterPrd = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        CType(Me.DockAuditLotBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DockAuditLotBindingNavigator.SuspendLayout()
        CType(Me.DockAuditLotBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DockAuditLotDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DockAuditDefectsMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectNamesForDockAuditBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PrdListForDockAuditBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.DockAuditLotSerialNosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DockAuditLotSerialNosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DockAuditLotSerialNosDefectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DockAuditLotSerialNosDefectsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(9, 366)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(104, 13)
        Label4.TabIndex = 57
        Label4.Text = "Scan Serial Number:"
        '
        'DockAuditLotBindingNavigator
        '
        Me.DockAuditLotBindingNavigator.AddNewItem = Nothing
        Me.DockAuditLotBindingNavigator.BindingSource = Me.DockAuditLotBindingSource
        Me.DockAuditLotBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.DockAuditLotBindingNavigator.DeleteItem = Nothing
        Me.DockAuditLotBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.DockAuditLotBindingNavigatorSaveItem})
        Me.DockAuditLotBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.DockAuditLotBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.DockAuditLotBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.DockAuditLotBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.DockAuditLotBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.DockAuditLotBindingNavigator.Name = "DockAuditLotBindingNavigator"
        Me.DockAuditLotBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.DockAuditLotBindingNavigator.Size = New System.Drawing.Size(991, 25)
        Me.DockAuditLotBindingNavigator.TabIndex = 0
        Me.DockAuditLotBindingNavigator.Text = "BindingNavigator1"
        '
        'DockAuditLotBindingSource
        '
        Me.DockAuditLotBindingSource.DataMember = "DockAuditLot"
        Me.DockAuditLotBindingSource.DataSource = Me.DataSetQa
        '
        'DataSetQa
        '
        Me.DataSetQa.DataSetName = "DataSetQa"
        Me.DataSetQa.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'DockAuditLotBindingNavigatorSaveItem
        '
        Me.DockAuditLotBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.DockAuditLotBindingNavigatorSaveItem.Image = CType(resources.GetObject("DockAuditLotBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.DockAuditLotBindingNavigatorSaveItem.Name = "DockAuditLotBindingNavigatorSaveItem"
        Me.DockAuditLotBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.DockAuditLotBindingNavigatorSaveItem.Text = "Save Data"
        '
        'DockAuditLotDataGridView
        '
        Me.DockAuditLotDataGridView.AllowUserToDeleteRows = False
        Me.DockAuditLotDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DockAuditLotDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DockAuditLotDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DockAuditLotDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DockAuditLotDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DockAuditID, Me.DockAuditDate, Me.Project, Me.ProductCode, Me.ProductDescription, Me.QtyOffered, Me.QtyInspected, Me.DockAuditResult, Me.AuditedBy})
        Me.DockAuditLotDataGridView.DataSource = Me.DockAuditLotBindingSource
        Me.DockAuditLotDataGridView.Location = New System.Drawing.Point(12, 108)
        Me.DockAuditLotDataGridView.Name = "DockAuditLotDataGridView"
        Me.DockAuditLotDataGridView.Size = New System.Drawing.Size(967, 237)
        Me.DockAuditLotDataGridView.TabIndex = 1
        '
        'DockAuditID
        '
        Me.DockAuditID.DataPropertyName = "DockAuditID"
        Me.DockAuditID.HeaderText = "DockAuditID"
        Me.DockAuditID.Name = "DockAuditID"
        Me.DockAuditID.ReadOnly = True
        Me.DockAuditID.Visible = False
        '
        'DockAuditDate
        '
        Me.DockAuditDate.DataPropertyName = "DockAuditDate"
        Me.DockAuditDate.HeaderText = "Dock Audit Date"
        Me.DockAuditDate.Name = "DockAuditDate"
        Me.DockAuditDate.ReadOnly = True
        Me.DockAuditDate.Width = 130
        '
        'Project
        '
        Me.Project.DataPropertyName = "Project"
        Me.Project.HeaderText = "Project"
        Me.Project.Name = "Project"
        Me.Project.ReadOnly = True
        Me.Project.Width = 110
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        Me.ProductCode.Width = 160
        '
        'ProductDescription
        '
        Me.ProductDescription.DataPropertyName = "ProductDescription"
        Me.ProductDescription.HeaderText = "Product Description"
        Me.ProductDescription.Name = "ProductDescription"
        Me.ProductDescription.ReadOnly = True
        Me.ProductDescription.Width = 160
        '
        'QtyOffered
        '
        Me.QtyOffered.DataPropertyName = "QtyOffered"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.QtyOffered.DefaultCellStyle = DataGridViewCellStyle2
        Me.QtyOffered.HeaderText = "Qty Offered"
        Me.QtyOffered.Name = "QtyOffered"
        Me.QtyOffered.ReadOnly = True
        Me.QtyOffered.Width = 60
        '
        'QtyInspected
        '
        Me.QtyInspected.DataPropertyName = "QtyInspected"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.QtyInspected.DefaultCellStyle = DataGridViewCellStyle3
        Me.QtyInspected.HeaderText = "Qty Inspected"
        Me.QtyInspected.Name = "QtyInspected"
        Me.QtyInspected.Width = 60
        '
        'DockAuditResult
        '
        Me.DockAuditResult.DataPropertyName = "DockAuditResult"
        Me.DockAuditResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.DockAuditResult.HeaderText = "Dock Audit Result"
        Me.DockAuditResult.Items.AddRange(New Object() {"Pass", "Fail"})
        Me.DockAuditResult.Name = "DockAuditResult"
        Me.DockAuditResult.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DockAuditResult.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'AuditedBy
        '
        Me.AuditedBy.DataPropertyName = "AuditedBy"
        Me.AuditedBy.HeaderText = "Audited By"
        Me.AuditedBy.Name = "AuditedBy"
        Me.AuditedBy.ReadOnly = True
        Me.AuditedBy.Width = 120
        '
        'DockAuditDefectsMasterBindingSource
        '
        Me.DockAuditDefectsMasterBindingSource.DataMember = "DockAuditDefectsMaster"
        Me.DockAuditDefectsMasterBindingSource.DataSource = Me.DataSetQa
        '
        'cmbProject
        '
        Me.cmbProject.DataSource = Me.ProjectNamesForDockAuditBindingSource
        Me.cmbProject.DisplayMember = "ProjectNames"
        Me.cmbProject.FormattingEnabled = True
        Me.cmbProject.Location = New System.Drawing.Point(57, 19)
        Me.cmbProject.Name = "cmbProject"
        Me.cmbProject.Size = New System.Drawing.Size(155, 21)
        Me.cmbProject.TabIndex = 3
        Me.cmbProject.ValueMember = "ProjectNames"
        '
        'ProjectNamesForDockAuditBindingSource
        '
        Me.ProjectNamesForDockAuditBindingSource.DataMember = "ProjectNamesForDockAudit"
        Me.ProjectNamesForDockAuditBindingSource.DataSource = Me.DataSetQa
        '
        'cmbPrd
        '
        Me.cmbPrd.DataSource = Me.PrdListForDockAuditBindingSource
        Me.cmbPrd.DisplayMember = "Prd"
        Me.cmbPrd.FormattingEnabled = True
        Me.cmbPrd.Location = New System.Drawing.Point(271, 19)
        Me.cmbPrd.Name = "cmbPrd"
        Me.cmbPrd.Size = New System.Drawing.Size(325, 21)
        Me.cmbPrd.TabIndex = 4
        Me.cmbPrd.ValueMember = "Prd"
        '
        'PrdListForDockAuditBindingSource
        '
        Me.PrdListForDockAuditBindingSource.DataMember = "PrdListForDockAudit"
        Me.PrdListForDockAuditBindingSource.DataSource = Me.DataSetQa
        '
        'txtQtyOffered
        '
        Me.txtQtyOffered.Location = New System.Drawing.Point(672, 19)
        Me.txtQtyOffered.Name = "txtQtyOffered"
        Me.txtQtyOffered.Size = New System.Drawing.Size(59, 20)
        Me.txtQtyOffered.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Project:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(218, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Product:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(602, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Qty Offered:"
        '
        'btnCreateNew
        '
        Me.btnCreateNew.Location = New System.Drawing.Point(776, 17)
        Me.btnCreateNew.Name = "btnCreateNew"
        Me.btnCreateNew.Size = New System.Drawing.Size(158, 23)
        Me.btnCreateNew.TabIndex = 9
        Me.btnCreateNew.Text = "Create New Dock Audit Lot"
        Me.btnCreateNew.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.cmbPrd)
        Me.Panel1.Controls.Add(Me.btnCreateNew)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txtQtyOffered)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.cmbProject)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Location = New System.Drawing.Point(12, 33)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(967, 62)
        Me.Panel1.TabIndex = 10
        '
        'DockAuditLotTableAdapter
        '
        Me.DockAuditLotTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.DockAuditLotSerialNosDefectsTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotTableAdapter = Me.DockAuditLotTableAdapter
        Me.TableAdapterManager.IGI_ItemCategoriesListTableAdapter = Nothing
        Me.TableAdapterManager.IGI_Parameters_ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ParametersTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNbDefectsTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionTableAdapter = Nothing
        Me.TableAdapterManager.ProjectListForIgiMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProjectNamesForDockAuditTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetQaTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ProjectNamesForDockAuditTableAdapter
        '
        Me.ProjectNamesForDockAuditTableAdapter.ClearBeforeFill = True
        '
        'PrdListForDockAuditTableAdapter
        '
        Me.PrdListForDockAuditTableAdapter.ClearBeforeFill = True
        '
        'DockAuditDefectsMasterTableAdapter
        '
        Me.DockAuditDefectsMasterTableAdapter.ClearBeforeFill = True
        '
        'DockAuditLotSerialNosBindingSource
        '
        Me.DockAuditLotSerialNosBindingSource.DataMember = "FK_DockAuditLotSerialNos_DockAuditLot"
        Me.DockAuditLotSerialNosBindingSource.DataSource = Me.DockAuditLotBindingSource
        '
        'DockAuditLotSerialNosTableAdapter
        '
        Me.DockAuditLotSerialNosTableAdapter.ClearBeforeFill = True
        '
        'DockAuditLotSerialNosDataGridView
        '
        Me.DockAuditLotSerialNosDataGridView.AllowUserToDeleteRows = False
        Me.DockAuditLotSerialNosDataGridView.AutoGenerateColumns = False
        Me.DockAuditLotSerialNosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DockAuditLotSerialNosDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DockAuditLotSerialNbID, Me.DataGridViewTextBoxColumn2, Me.SerialNumber})
        Me.DockAuditLotSerialNosDataGridView.DataSource = Me.DockAuditLotSerialNosBindingSource
        Me.DockAuditLotSerialNosDataGridView.Location = New System.Drawing.Point(12, 389)
        Me.DockAuditLotSerialNosDataGridView.Name = "DockAuditLotSerialNosDataGridView"
        Me.DockAuditLotSerialNosDataGridView.ReadOnly = True
        Me.DockAuditLotSerialNosDataGridView.Size = New System.Drawing.Size(332, 225)
        Me.DockAuditLotSerialNosDataGridView.TabIndex = 11
        '
        'DockAuditLotSerialNbID
        '
        Me.DockAuditLotSerialNbID.DataPropertyName = "DockAuditLotSerialNbID"
        Me.DockAuditLotSerialNbID.HeaderText = "DockAuditLotSerialNbID"
        Me.DockAuditLotSerialNbID.Name = "DockAuditLotSerialNbID"
        Me.DockAuditLotSerialNbID.ReadOnly = True
        Me.DockAuditLotSerialNbID.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "DockAuditID"
        Me.DataGridViewTextBoxColumn2.HeaderText = "DockAuditID"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Visible = False
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.ReadOnly = True
        Me.SerialNumber.Width = 250
        '
        'DockAuditLotSerialNosDefectsBindingSource
        '
        Me.DockAuditLotSerialNosDefectsBindingSource.DataMember = "FK_DockAuditLotSerialNosDefects_DockAuditLotSerialNos"
        Me.DockAuditLotSerialNosDefectsBindingSource.DataSource = Me.DockAuditLotSerialNosBindingSource
        '
        'DockAuditLotSerialNosDefectsTableAdapter
        '
        Me.DockAuditLotSerialNosDefectsTableAdapter.ClearBeforeFill = True
        '
        'DockAuditLotSerialNosDefectsDataGridView
        '
        Me.DockAuditLotSerialNosDefectsDataGridView.AutoGenerateColumns = False
        Me.DockAuditLotSerialNosDefectsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DockAuditLotSerialNosDefectsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DefectCode, Me.DefectCategory, Me.DefectFileLink, Me.colBrowseFile})
        Me.DockAuditLotSerialNosDefectsDataGridView.DataSource = Me.DockAuditLotSerialNosDefectsBindingSource
        Me.DockAuditLotSerialNosDefectsDataGridView.Location = New System.Drawing.Point(350, 389)
        Me.DockAuditLotSerialNosDefectsDataGridView.Name = "DockAuditLotSerialNosDefectsDataGridView"
        Me.DockAuditLotSerialNosDefectsDataGridView.Size = New System.Drawing.Size(629, 139)
        Me.DockAuditLotSerialNosDefectsDataGridView.TabIndex = 12
        '
        'DefectCode
        '
        Me.DefectCode.DataPropertyName = "DefectCode"
        Me.DefectCode.DataSource = Me.DockAuditDefectsMasterBindingSource
        Me.DefectCode.DisplayMember = "DefectCode"
        Me.DefectCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.DefectCode.HeaderText = "Defect Code"
        Me.DefectCode.Name = "DefectCode"
        Me.DefectCode.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DefectCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DefectCode.ValueMember = "DefectCode"
        Me.DefectCode.Width = 200
        '
        'DefectCategory
        '
        Me.DefectCategory.DataPropertyName = "DefectCategory"
        Me.DefectCategory.HeaderText = "Defect Category"
        Me.DefectCategory.Name = "DefectCategory"
        Me.DefectCategory.ReadOnly = True
        Me.DefectCategory.Width = 60
        '
        'DefectFileLink
        '
        Me.DefectFileLink.DataPropertyName = "DefectFileLink"
        Me.DefectFileLink.HeaderText = "Defect File Link"
        Me.DefectFileLink.Name = "DefectFileLink"
        Me.DefectFileLink.ReadOnly = True
        Me.DefectFileLink.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DefectFileLink.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DefectFileLink.Width = 230
        '
        'colBrowseFile
        '
        Me.colBrowseFile.HeaderText = "Select File"
        Me.colBrowseFile.Name = "colBrowseFile"
        Me.colBrowseFile.Text = ">>>"
        Me.colBrowseFile.UseColumnTextForButtonValue = True
        Me.colBrowseFile.Width = 70
        '
        'LabelInspectedQty
        '
        Me.LabelInspectedQty.AutoSize = True
        Me.LabelInspectedQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelInspectedQty.ForeColor = System.Drawing.Color.Red
        Me.LabelInspectedQty.Location = New System.Drawing.Point(9, 617)
        Me.LabelInspectedQty.Name = "LabelInspectedQty"
        Me.LabelInspectedQty.Size = New System.Drawing.Size(11, 13)
        Me.LabelInspectedQty.TabIndex = 59
        Me.LabelInspectedQty.Text = "-"
        '
        'txtScanSlNbToAdd
        '
        Me.txtScanSlNbToAdd.Location = New System.Drawing.Point(119, 363)
        Me.txtScanSlNbToAdd.Name = "txtScanSlNbToAdd"
        Me.txtScanSlNbToAdd.Size = New System.Drawing.Size(186, 20)
        Me.txtScanSlNbToAdd.TabIndex = 58
        '
        'LabelSerialNb
        '
        Me.LabelSerialNb.AutoSize = True
        Me.LabelSerialNb.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelSerialNb.ForeColor = System.Drawing.Color.Red
        Me.LabelSerialNb.Location = New System.Drawing.Point(347, 366)
        Me.LabelSerialNb.Name = "LabelSerialNb"
        Me.LabelSerialNb.Size = New System.Drawing.Size(11, 13)
        Me.LabelSerialNb.TabIndex = 60
        Me.LabelSerialNb.Text = "-"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'txtFilterPrd
        '
        Me.txtFilterPrd.Location = New System.Drawing.Point(284, 5)
        Me.txtFilterPrd.Name = "txtFilterPrd"
        Me.txtFilterPrd.Size = New System.Drawing.Size(195, 20)
        Me.txtFilterPrd.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(485, 8)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(74, 13)
        Me.Label5.TabIndex = 61
        Me.Label5.Text = "Filter Products"
        '
        'FrmDockAudit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(991, 639)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtFilterPrd)
        Me.Controls.Add(Me.LabelSerialNb)
        Me.Controls.Add(Me.LabelInspectedQty)
        Me.Controls.Add(Me.txtScanSlNbToAdd)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Me.DockAuditLotSerialNosDefectsDataGridView)
        Me.Controls.Add(Me.DockAuditLotSerialNosDataGridView)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.DockAuditLotDataGridView)
        Me.Controls.Add(Me.DockAuditLotBindingNavigator)
        Me.Name = "FrmDockAudit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Dock Audit"
        CType(Me.DockAuditLotBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DockAuditLotBindingNavigator.ResumeLayout(False)
        Me.DockAuditLotBindingNavigator.PerformLayout()
        CType(Me.DockAuditLotBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DockAuditLotDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DockAuditDefectsMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectNamesForDockAuditBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PrdListForDockAuditBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DockAuditLotSerialNosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DockAuditLotSerialNosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DockAuditLotSerialNosDefectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DockAuditLotSerialNosDefectsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetQa As DataSetQa
    Friend WithEvents DockAuditLotBindingSource As BindingSource
    Friend WithEvents DockAuditLotTableAdapter As DataSetQaTableAdapters.DockAuditLotTableAdapter
    Friend WithEvents TableAdapterManager As DataSetQaTableAdapters.TableAdapterManager
    Friend WithEvents DockAuditLotBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents DockAuditLotBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents DockAuditLotDataGridView As DataGridView
    Friend WithEvents cmbProject As ComboBox
    Friend WithEvents cmbPrd As ComboBox
    Friend WithEvents txtQtyOffered As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnCreateNew As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents ProjectNamesForDockAuditBindingSource As BindingSource
    Friend WithEvents ProjectNamesForDockAuditTableAdapter As DataSetQaTableAdapters.ProjectNamesForDockAuditTableAdapter
    Friend WithEvents PrdListForDockAuditBindingSource As BindingSource
    Friend WithEvents PrdListForDockAuditTableAdapter As DataSetQaTableAdapters.PrdListForDockAuditTableAdapter
    Friend WithEvents DockAuditDefectsMasterBindingSource As BindingSource
    Friend WithEvents DockAuditDefectsMasterTableAdapter As DataSetQaTableAdapters.DockAuditDefectsMasterTableAdapter
    Friend WithEvents DockAuditLotSerialNosBindingSource As BindingSource
    Friend WithEvents DockAuditLotSerialNosTableAdapter As DataSetQaTableAdapters.DockAuditLotSerialNosTableAdapter
    Friend WithEvents DockAuditLotSerialNosDataGridView As DataGridView
    Friend WithEvents DockAuditLotSerialNosDefectsBindingSource As BindingSource
    Friend WithEvents DockAuditLotSerialNosDefectsTableAdapter As DataSetQaTableAdapters.DockAuditLotSerialNosDefectsTableAdapter
    Friend WithEvents DockAuditLotSerialNosDefectsDataGridView As DataGridView
    Friend WithEvents LabelInspectedQty As Label
    Friend WithEvents txtScanSlNbToAdd As TextBox
    Friend WithEvents DockAuditID As DataGridViewTextBoxColumn
    Friend WithEvents DockAuditDate As DataGridViewTextBoxColumn
    Friend WithEvents Project As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents ProductDescription As DataGridViewTextBoxColumn
    Friend WithEvents QtyOffered As DataGridViewTextBoxColumn
    Friend WithEvents QtyInspected As DataGridViewTextBoxColumn
    Friend WithEvents DockAuditResult As DataGridViewComboBoxColumn
    Friend WithEvents AuditedBy As DataGridViewTextBoxColumn
    Friend WithEvents DockAuditLotSerialNbID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents SerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents LabelSerialNb As Label
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents DefectCode As DataGridViewComboBoxColumn
    Friend WithEvents DefectCategory As DataGridViewTextBoxColumn
    Friend WithEvents DefectFileLink As DataGridViewLinkColumn
    Friend WithEvents colBrowseFile As DataGridViewButtonColumn
    Friend WithEvents txtFilterPrd As TextBox
    Friend WithEvents Label5 As Label
End Class
