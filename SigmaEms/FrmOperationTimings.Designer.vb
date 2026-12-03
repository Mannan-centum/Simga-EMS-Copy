<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOperationTimings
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOperationTimings))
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
        Me.ProductsDataGridView = New System.Windows.Forms.DataGridView()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ApprovedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationDataGridView = New System.Windows.Forms.DataGridView()
        Me.OperationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationActivityBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationActivityDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NumberOfPieces = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TotalManSeconds = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NbManSecondsPerPiece = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MachineUsed = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.MachinesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TotalMachineSeconds = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NbMachineSecondsPerPiece = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProcessControlTimeInSeconds = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.opLabel = New System.Windows.Forms.Label()
        Me.prdLabel = New System.Windows.Forms.Label()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.ProductsTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.OperationActivityTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationActivityTableAdapter()
        Me.OperationTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationTableAdapter()
        Me.MachinesListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.MachinesListTableAdapter()
        CType(Me.ProductsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ProductsBindingNavigator.SuspendLayout()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationActivityBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationActivityDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MachinesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ProductsBindingNavigator
        '
        Me.ProductsBindingNavigator.AddNewItem = Nothing
        Me.ProductsBindingNavigator.BindingSource = Me.ProductsBindingSource
        Me.ProductsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ProductsBindingNavigator.DeleteItem = Nothing
        Me.ProductsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ProductsBindingNavigatorSaveItem})
        Me.ProductsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ProductsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ProductsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ProductsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ProductsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ProductsBindingNavigator.Name = "ProductsBindingNavigator"
        Me.ProductsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ProductsBindingNavigator.Size = New System.Drawing.Size(1144, 25)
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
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
        'ProductsBindingNavigatorSaveItem
        '
        Me.ProductsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ProductsBindingNavigatorSaveItem.Image = CType(resources.GetObject("ProductsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ProductsBindingNavigatorSaveItem.Name = "ProductsBindingNavigatorSaveItem"
        Me.ProductsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.ProductsBindingNavigatorSaveItem.Text = "Save Data"
        '
        'ProductsDataGridView
        '
        Me.ProductsDataGridView.AllowUserToAddRows = False
        Me.ProductsDataGridView.AllowUserToDeleteRows = False
        Me.ProductsDataGridView.AutoGenerateColumns = False
        Me.ProductsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProductsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductID, Me.ProductCode, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.ApprovedBy})
        Me.ProductsDataGridView.DataSource = Me.ProductsBindingSource
        Me.ProductsDataGridView.Location = New System.Drawing.Point(12, 39)
        Me.ProductsDataGridView.Name = "ProductsDataGridView"
        Me.ProductsDataGridView.ReadOnly = True
        Me.ProductsDataGridView.Size = New System.Drawing.Size(569, 180)
        Me.ProductsDataGridView.TabIndex = 1
        Me.ProductsDataGridView.TabStop = False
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
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ProductionCell"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Production Cell"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 70
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "Project"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 80
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ProductType"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Product Type"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'ApprovedBy
        '
        Me.ApprovedBy.DataPropertyName = "ApprovedBy"
        Me.ApprovedBy.HeaderText = "Approved By"
        Me.ApprovedBy.Name = "ApprovedBy"
        Me.ApprovedBy.ReadOnly = True
        '
        'OperationBindingSource
        '
        Me.OperationBindingSource.DataMember = "FK_Operation_Products"
        Me.OperationBindingSource.DataSource = Me.ProductsBindingSource
        '
        'OperationDataGridView
        '
        Me.OperationDataGridView.AllowUserToAddRows = False
        Me.OperationDataGridView.AllowUserToDeleteRows = False
        Me.OperationDataGridView.AutoGenerateColumns = False
        Me.OperationDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.OperationID, Me.DataGridViewTextBoxColumn8, Me.OperationName, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11})
        Me.OperationDataGridView.DataSource = Me.OperationBindingSource
        Me.OperationDataGridView.Location = New System.Drawing.Point(597, 39)
        Me.OperationDataGridView.Name = "OperationDataGridView"
        Me.OperationDataGridView.ReadOnly = True
        Me.OperationDataGridView.Size = New System.Drawing.Size(494, 205)
        Me.OperationDataGridView.TabIndex = 3
        Me.OperationDataGridView.TabStop = False
        '
        'OperationID
        '
        Me.OperationID.DataPropertyName = "OperationID"
        Me.OperationID.HeaderText = "OperationID"
        Me.OperationID.Name = "OperationID"
        Me.OperationID.ReadOnly = True
        Me.OperationID.Visible = False
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "OperationSequenceNumber"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Operation Seq No."
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Width = 70
        '
        'OperationName
        '
        Me.OperationName.DataPropertyName = "OperationName"
        Me.OperationName.HeaderText = "Operation Name"
        Me.OperationName.Name = "OperationName"
        Me.OperationName.ReadOnly = True
        Me.OperationName.Width = 200
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "YieldLossPercentage"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Yield Loss %"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Width = 60
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'OperationActivityBindingSource
        '
        Me.OperationActivityBindingSource.DataMember = "FK_OperationActivity_Operation"
        Me.OperationActivityBindingSource.DataSource = Me.OperationBindingSource
        '
        'OperationActivityDataGridView
        '
        Me.OperationActivityDataGridView.AutoGenerateColumns = False
        Me.OperationActivityDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationActivityDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn12, Me.NumberOfPieces, Me.TotalManSeconds, Me.NbManSecondsPerPiece, Me.MachineUsed, Me.TotalMachineSeconds, Me.NbMachineSecondsPerPiece, Me.ProcessControlTimeInSeconds, Me.UpdatedBy, Me.UpdatedDate})
        Me.OperationActivityDataGridView.DataSource = Me.OperationActivityBindingSource
        Me.OperationActivityDataGridView.Location = New System.Drawing.Point(12, 255)
        Me.OperationActivityDataGridView.Name = "OperationActivityDataGridView"
        Me.OperationActivityDataGridView.RowHeadersWidth = 25
        Me.OperationActivityDataGridView.Size = New System.Drawing.Size(1120, 323)
        Me.OperationActivityDataGridView.TabIndex = 4
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "Activity"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Activity"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.Width = 380
        '
        'NumberOfPieces
        '
        Me.NumberOfPieces.DataPropertyName = "NumberOfPieces"
        Me.NumberOfPieces.HeaderText = "Number of Pieces"
        Me.NumberOfPieces.Name = "NumberOfPieces"
        Me.NumberOfPieces.Width = 70
        '
        'TotalManSeconds
        '
        Me.TotalManSeconds.DataPropertyName = "TotalManSeconds"
        Me.TotalManSeconds.HeaderText = "Total Man Seconds"
        Me.TotalManSeconds.Name = "TotalManSeconds"
        Me.TotalManSeconds.Width = 70
        '
        'NbManSecondsPerPiece
        '
        Me.NbManSecondsPerPiece.DataPropertyName = "NbManSecondsPerPiece"
        Me.NbManSecondsPerPiece.HeaderText = "No. of Man Seconds Per Piece"
        Me.NbManSecondsPerPiece.Name = "NbManSecondsPerPiece"
        '
        'MachineUsed
        '
        Me.MachineUsed.DataPropertyName = "MachineUsed"
        Me.MachineUsed.DataSource = Me.MachinesListBindingSource
        Me.MachineUsed.DisplayMember = "MachineType"
        Me.MachineUsed.HeaderText = "Machine Used"
        Me.MachineUsed.Name = "MachineUsed"
        Me.MachineUsed.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.MachineUsed.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.MachineUsed.ValueMember = "MachineID"
        Me.MachineUsed.Width = 200
        '
        'MachinesListBindingSource
        '
        Me.MachinesListBindingSource.DataMember = "MachinesList"
        Me.MachinesListBindingSource.DataSource = Me.DataSetMaster
        '
        'TotalMachineSeconds
        '
        Me.TotalMachineSeconds.DataPropertyName = "TotalMachineSeconds"
        Me.TotalMachineSeconds.HeaderText = "Total Machine Seconds"
        Me.TotalMachineSeconds.Name = "TotalMachineSeconds"
        Me.TotalMachineSeconds.Width = 70
        '
        'NbMachineSecondsPerPiece
        '
        Me.NbMachineSecondsPerPiece.DataPropertyName = "NbMachineSecondsPerPiece"
        Me.NbMachineSecondsPerPiece.HeaderText = "No. of Machine Seconds Per Piece(Locked Until this hours(Eg: Baking ))"
        Me.NbMachineSecondsPerPiece.Name = "NbMachineSecondsPerPiece"
        '
        'ProcessControlTimeInSeconds
        '
        Me.ProcessControlTimeInSeconds.DataPropertyName = "ProcessControlTimeInSeconds"
        Me.ProcessControlTimeInSeconds.HeaderText = "Process Control Time In Seconds(Locked after this hours (Eg:SMT to Cleaning))"
        Me.ProcessControlTimeInSeconds.Name = "ProcessControlTimeInSeconds"
        '
        'UpdatedBy
        '
        Me.UpdatedBy.DataPropertyName = "UpdatedBy"
        Me.UpdatedBy.HeaderText = "UpdatedBy"
        Me.UpdatedBy.Name = "UpdatedBy"
        Me.UpdatedBy.ReadOnly = True
        '
        'UpdatedDate
        '
        Me.UpdatedDate.DataPropertyName = "UpdatedDate"
        Me.UpdatedDate.HeaderText = "UpdatedDate"
        Me.UpdatedDate.Name = "UpdatedDate"
        Me.UpdatedDate.ReadOnly = True
        '
        'opLabel
        '
        Me.opLabel.AutoSize = True
        Me.opLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opLabel.ForeColor = System.Drawing.Color.Red
        Me.opLabel.Location = New System.Drawing.Point(12, 236)
        Me.opLabel.Name = "opLabel"
        Me.opLabel.Size = New System.Drawing.Size(98, 13)
        Me.opLabel.TabIndex = 45
        Me.opLabel.Text = "Operation Name"
        '
        'prdLabel
        '
        Me.prdLabel.AutoSize = True
        Me.prdLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prdLabel.ForeColor = System.Drawing.Color.Red
        Me.prdLabel.Location = New System.Drawing.Point(594, 23)
        Me.prdLabel.Name = "prdLabel"
        Me.prdLabel.Size = New System.Drawing.Size(51, 13)
        Me.prdLabel.TabIndex = 46
        Me.prdLabel.Text = "Product"
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(250, 5)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 48
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(479, 8)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 47
        Me.filterLabel.Text = "Filter"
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
        Me.TableAdapterManager.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager.LoginRolesMasterListTableAdapter = Nothing
        Me.TableAdapterManager.MachinesTableAdapter = Nothing
        Me.TableAdapterManager.MasterListTableAdapter = Nothing
        Me.TableAdapterManager.MeasureUnitsForCompMasterTableAdapter = Nothing
        Me.TableAdapterManager.OperationActivityTableAdapter = Me.OperationActivityTableAdapter
        Me.TableAdapterManager.OperationCycleTimeTableAdapter = Nothing
        Me.TableAdapterManager.OperationMachinesTableAdapter = Nothing
        Me.TableAdapterManager.OperationMasterListTableAdapter = Nothing
        Me.TableAdapterManager.OperationSICTableAdapter = Nothing
        Me.TableAdapterManager.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Me.OperationTableAdapter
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
        'OperationActivityTableAdapter
        '
        Me.OperationActivityTableAdapter.ClearBeforeFill = True
        '
        'OperationTableAdapter
        '
        Me.OperationTableAdapter.ClearBeforeFill = True
        '
        'MachinesListTableAdapter
        '
        Me.MachinesListTableAdapter.ClearBeforeFill = True
        '
        'FrmOperationTimings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1144, 590)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.prdLabel)
        Me.Controls.Add(Me.opLabel)
        Me.Controls.Add(Me.OperationActivityDataGridView)
        Me.Controls.Add(Me.OperationDataGridView)
        Me.Controls.Add(Me.ProductsDataGridView)
        Me.Controls.Add(Me.ProductsBindingNavigator)
        Me.Name = "FrmOperationTimings"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Operation Timings"
        CType(Me.ProductsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ProductsBindingNavigator.ResumeLayout(False)
        Me.ProductsBindingNavigator.PerformLayout()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationActivityBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationActivityDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MachinesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents OperationTableAdapter As SigmaEms.DataSetMasterTableAdapters.OperationTableAdapter
    Friend WithEvents ProductsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents OperationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationActivityTableAdapter As SigmaEms.DataSetMasterTableAdapters.OperationActivityTableAdapter
    Friend WithEvents OperationDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents OperationActivityBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationActivityDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents opLabel As System.Windows.Forms.Label
    Friend WithEvents OperationID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OperationName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents prdLabel As System.Windows.Forms.Label
    Friend WithEvents MachinesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MachinesListTableAdapter As SigmaEms.DataSetMasterTableAdapters.MachinesListTableAdapter
    Friend WithEvents txtFilter As TextBox
    Friend WithEvents filterLabel As Label
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents ApprovedBy As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents NumberOfPieces As DataGridViewTextBoxColumn
    Friend WithEvents TotalManSeconds As DataGridViewTextBoxColumn
    Friend WithEvents NbManSecondsPerPiece As DataGridViewTextBoxColumn
    Friend WithEvents MachineUsed As DataGridViewComboBoxColumn
    Friend WithEvents TotalMachineSeconds As DataGridViewTextBoxColumn
    Friend WithEvents NbMachineSecondsPerPiece As DataGridViewTextBoxColumn
    Friend WithEvents ProcessControlTimeInSeconds As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedBy As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDate As DataGridViewTextBoxColumn
End Class
