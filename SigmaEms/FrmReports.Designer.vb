<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReports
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmReports))
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.ESig_StoredProcedureListForReportsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ESig_StoredProcedureListForReportsTableAdapter = New SigmaEms.DataSetMasterTableAdapters.eSig_StoredProcedureListForReportsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.ESig_StoredProcedureListForReportsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripDropDownButton1 = New System.Windows.Forms.ToolStripDropDownButton()
        Me.WIPAtaglanceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewUnitLocationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ElephantChart = New System.Windows.Forms.ToolStripMenuItem()
        Me.FailureAnalysisToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EmployeeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProjectToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.G09ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SerialNumberToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewUnitLocationArchiveToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ESig_StoredProcedureListForReportsDataGridView = New System.Windows.Forms.DataGridView()
        Me.dbName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.spName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtFilterRpts = New System.Windows.Forms.TextBox()
        Me.btnLoadReport = New System.Windows.Forms.Button()
        Me.spNameLabel = New System.Windows.Forms.Label()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.LabelFromDate = New System.Windows.Forms.Label()
        Me.LabelToDate = New System.Windows.Forms.Label()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.dgvReport = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.HideSelectedColumnsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UnhideAllColumnsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.dgvParameters = New System.Windows.Forms.DataGridView()
        Me.txtFilterStr = New System.Windows.Forms.TextBox()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.statusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.btnClearFilter = New System.Windows.Forms.Button()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_StoredProcedureListForReportsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_StoredProcedureListForReportsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ESig_StoredProcedureListForReportsBindingNavigator.SuspendLayout()
        CType(Me.ESig_StoredProcedureListForReportsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.dgvParameters, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ESig_StoredProcedureListForReportsBindingSource
        '
        Me.ESig_StoredProcedureListForReportsBindingSource.DataMember = "eSig_StoredProcedureListForReports"
        Me.ESig_StoredProcedureListForReportsBindingSource.DataSource = Me.DataSetMaster
        '
        'ESig_StoredProcedureListForReportsTableAdapter
        '
        Me.ESig_StoredProcedureListForReportsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.FeedersTableAdapter = Nothing
        Me.TableAdapterManager.FGsTableAdapter = Nothing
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
        Me.TableAdapterManager.OperationSICTableAdapter = Nothing
        Me.TableAdapterManager.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherLinkItemsListTableAdapter = Nothing
        Me.TableAdapterManager.ParametersMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProductBomTableAdapter = Nothing
        Me.TableAdapterManager.ProductDateCodePatternsTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductLabelsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsTableAdapter = Nothing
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
        'ESig_StoredProcedureListForReportsBindingNavigator
        '
        Me.ESig_StoredProcedureListForReportsBindingNavigator.AddNewItem = Nothing
        Me.ESig_StoredProcedureListForReportsBindingNavigator.BindingSource = Me.ESig_StoredProcedureListForReportsBindingSource
        Me.ESig_StoredProcedureListForReportsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ESig_StoredProcedureListForReportsBindingNavigator.DeleteItem = Nothing
        Me.ESig_StoredProcedureListForReportsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ToolStripDropDownButton1})
        Me.ESig_StoredProcedureListForReportsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ESig_StoredProcedureListForReportsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ESig_StoredProcedureListForReportsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ESig_StoredProcedureListForReportsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ESig_StoredProcedureListForReportsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ESig_StoredProcedureListForReportsBindingNavigator.Name = "ESig_StoredProcedureListForReportsBindingNavigator"
        Me.ESig_StoredProcedureListForReportsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ESig_StoredProcedureListForReportsBindingNavigator.Size = New System.Drawing.Size(1132, 25)
        Me.ESig_StoredProcedureListForReportsBindingNavigator.TabIndex = 0
        Me.ESig_StoredProcedureListForReportsBindingNavigator.Text = "BindingNavigator1"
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
        'ToolStripDropDownButton1
        '
        Me.ToolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripDropDownButton1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.WIPAtaglanceToolStripMenuItem, Me.ViewUnitLocationToolStripMenuItem, Me.ElephantChart, Me.FailureAnalysisToolStripMenuItem, Me.ViewUnitLocationArchiveToolStripMenuItem})
        Me.ToolStripDropDownButton1.Image = CType(resources.GetObject("ToolStripDropDownButton1.Image"), System.Drawing.Image)
        Me.ToolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripDropDownButton1.Name = "ToolStripDropDownButton1"
        Me.ToolStripDropDownButton1.Size = New System.Drawing.Size(91, 22)
        Me.ToolStripDropDownButton1.Text = "More Reports"
        '
        'WIPAtaglanceToolStripMenuItem
        '
        Me.WIPAtaglanceToolStripMenuItem.Name = "WIPAtaglanceToolStripMenuItem"
        Me.WIPAtaglanceToolStripMenuItem.Size = New System.Drawing.Size(216, 22)
        Me.WIPAtaglanceToolStripMenuItem.Text = "WIP At-a-glance"
        '
        'ViewUnitLocationToolStripMenuItem
        '
        Me.ViewUnitLocationToolStripMenuItem.Name = "ViewUnitLocationToolStripMenuItem"
        Me.ViewUnitLocationToolStripMenuItem.Size = New System.Drawing.Size(216, 22)
        Me.ViewUnitLocationToolStripMenuItem.Text = "View Unit &Location"
        '
        'ElephantChart
        '
        Me.ElephantChart.Name = "ElephantChart"
        Me.ElephantChart.Size = New System.Drawing.Size(216, 22)
        Me.ElephantChart.Text = "Elephant Chart"
        '
        'FailureAnalysisToolStripMenuItem
        '
        Me.FailureAnalysisToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EmployeeToolStripMenuItem, Me.ProjectToolStripMenuItem, Me.G09ToolStripMenuItem, Me.SerialNumberToolStripMenuItem})
        Me.FailureAnalysisToolStripMenuItem.Name = "FailureAnalysisToolStripMenuItem"
        Me.FailureAnalysisToolStripMenuItem.Size = New System.Drawing.Size(216, 22)
        Me.FailureAnalysisToolStripMenuItem.Text = "&Failure Analysis"
        '
        'EmployeeToolStripMenuItem
        '
        Me.EmployeeToolStripMenuItem.Name = "EmployeeToolStripMenuItem"
        Me.EmployeeToolStripMenuItem.Size = New System.Drawing.Size(126, 22)
        Me.EmployeeToolStripMenuItem.Text = "Employee"
        '
        'ProjectToolStripMenuItem
        '
        Me.ProjectToolStripMenuItem.Name = "ProjectToolStripMenuItem"
        Me.ProjectToolStripMenuItem.Size = New System.Drawing.Size(126, 22)
        Me.ProjectToolStripMenuItem.Text = "Project"
        '
        'G09ToolStripMenuItem
        '
        Me.G09ToolStripMenuItem.Name = "G09ToolStripMenuItem"
        Me.G09ToolStripMenuItem.Size = New System.Drawing.Size(126, 22)
        Me.G09ToolStripMenuItem.Text = "G09"
        '
        'SerialNumberToolStripMenuItem
        '
        Me.SerialNumberToolStripMenuItem.Name = "SerialNumberToolStripMenuItem"
        Me.SerialNumberToolStripMenuItem.Size = New System.Drawing.Size(126, 22)
        Me.SerialNumberToolStripMenuItem.Text = "Serial Number"
        '
        'ViewUnitLocationArchiveToolStripMenuItem
        '
        Me.ViewUnitLocationArchiveToolStripMenuItem.Name = "ViewUnitLocationArchiveToolStripMenuItem"
        Me.ViewUnitLocationArchiveToolStripMenuItem.Size = New System.Drawing.Size(216, 22)
        Me.ViewUnitLocationArchiveToolStripMenuItem.Text = "View Unit Location Archive"
        '
        'ESig_StoredProcedureListForReportsDataGridView
        '
        Me.ESig_StoredProcedureListForReportsDataGridView.AllowUserToAddRows = False
        Me.ESig_StoredProcedureListForReportsDataGridView.AllowUserToDeleteRows = False
        Me.ESig_StoredProcedureListForReportsDataGridView.AutoGenerateColumns = False
        Me.ESig_StoredProcedureListForReportsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ESig_StoredProcedureListForReportsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dbName, Me.spName, Me.DataGridViewTextBoxColumn3})
        Me.ESig_StoredProcedureListForReportsDataGridView.DataSource = Me.ESig_StoredProcedureListForReportsBindingSource
        Me.ESig_StoredProcedureListForReportsDataGridView.Location = New System.Drawing.Point(12, 92)
        Me.ESig_StoredProcedureListForReportsDataGridView.Name = "ESig_StoredProcedureListForReportsDataGridView"
        Me.ESig_StoredProcedureListForReportsDataGridView.ReadOnly = True
        Me.ESig_StoredProcedureListForReportsDataGridView.RowHeadersWidth = 25
        Me.ESig_StoredProcedureListForReportsDataGridView.Size = New System.Drawing.Size(313, 353)
        Me.ESig_StoredProcedureListForReportsDataGridView.TabIndex = 1
        '
        'dbName
        '
        Me.dbName.DataPropertyName = "dbName"
        Me.dbName.HeaderText = "dbName"
        Me.dbName.Name = "dbName"
        Me.dbName.ReadOnly = True
        Me.dbName.Visible = False
        '
        'spName
        '
        Me.spName.DataPropertyName = "spName"
        Me.spName.HeaderText = "spName"
        Me.spName.Name = "spName"
        Me.spName.ReadOnly = True
        Me.spName.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "DisplayName"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Reports"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Width = 260
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.Location = New System.Drawing.Point(924, 52)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnApplyFilter.TabIndex = 32
        Me.btnApplyFilter.Text = "&Apply Filter"
        Me.btnApplyFilter.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(695, 54)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 31
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(692, 36)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 30
        Me.filterLabel.Text = "Filter"
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(445, 52)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(93, 23)
        Me.btnExport.TabIndex = 29
        Me.btnExport.Text = "&Export to Excel"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 57)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 13)
        Me.Label1.TabIndex = 28
        Me.Label1.Text = "Filter Reports"
        '
        'txtFilterRpts
        '
        Me.txtFilterRpts.Location = New System.Drawing.Point(87, 54)
        Me.txtFilterRpts.Name = "txtFilterRpts"
        Me.txtFilterRpts.Size = New System.Drawing.Size(238, 20)
        Me.txtFilterRpts.TabIndex = 27
        '
        'btnLoadReport
        '
        Me.btnLoadReport.Location = New System.Drawing.Point(340, 52)
        Me.btnLoadReport.Name = "btnLoadReport"
        Me.btnLoadReport.Size = New System.Drawing.Size(75, 23)
        Me.btnLoadReport.TabIndex = 26
        Me.btnLoadReport.Text = "&Load Report"
        Me.btnLoadReport.UseVisualStyleBackColor = True
        '
        'spNameLabel
        '
        Me.spNameLabel.AutoSize = True
        Me.spNameLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.spNameLabel.ForeColor = System.Drawing.Color.Red
        Me.spNameLabel.Location = New System.Drawing.Point(692, 9)
        Me.spNameLabel.Name = "spNameLabel"
        Me.spNameLabel.Size = New System.Drawing.Size(81, 13)
        Me.spNameLabel.TabIndex = 33
        Me.spNameLabel.Text = "Report Name"
        '
        'dtpToDate
        '
        Me.dtpToDate.Location = New System.Drawing.Point(558, 5)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(118, 20)
        Me.dtpToDate.TabIndex = 35
        '
        'LabelFromDate
        '
        Me.LabelFromDate.AutoSize = True
        Me.LabelFromDate.Location = New System.Drawing.Point(317, 9)
        Me.LabelFromDate.Name = "LabelFromDate"
        Me.LabelFromDate.Size = New System.Drawing.Size(56, 13)
        Me.LabelFromDate.TabIndex = 36
        Me.LabelFromDate.Text = "From Date"
        '
        'LabelToDate
        '
        Me.LabelToDate.AutoSize = True
        Me.LabelToDate.Location = New System.Drawing.Point(506, 9)
        Me.LabelToDate.Name = "LabelToDate"
        Me.LabelToDate.Size = New System.Drawing.Size(46, 13)
        Me.LabelToDate.TabIndex = 37
        Me.LabelToDate.Text = "To Date"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Location = New System.Drawing.Point(379, 5)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(121, 20)
        Me.dtpFromDate.TabIndex = 34
        '
        'dgvReport
        '
        Me.dgvReport.AllowUserToAddRows = False
        Me.dgvReport.AllowUserToDeleteRows = False
        Me.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReport.ContextMenuStrip = Me.ContextMenuStrip1
        Me.dgvReport.Location = New System.Drawing.Point(340, 92)
        Me.dgvReport.Name = "dgvReport"
        Me.dgvReport.ReadOnly = True
        Me.dgvReport.Size = New System.Drawing.Size(780, 491)
        Me.dgvReport.TabIndex = 38
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HideSelectedColumnsToolStripMenuItem, Me.UnhideAllColumnsToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(198, 48)
        '
        'HideSelectedColumnsToolStripMenuItem
        '
        Me.HideSelectedColumnsToolStripMenuItem.Name = "HideSelectedColumnsToolStripMenuItem"
        Me.HideSelectedColumnsToolStripMenuItem.Size = New System.Drawing.Size(197, 22)
        Me.HideSelectedColumnsToolStripMenuItem.Text = "&Hide Selected Columns"
        '
        'UnhideAllColumnsToolStripMenuItem
        '
        Me.UnhideAllColumnsToolStripMenuItem.Name = "UnhideAllColumnsToolStripMenuItem"
        Me.UnhideAllColumnsToolStripMenuItem.Size = New System.Drawing.Size(197, 22)
        Me.UnhideAllColumnsToolStripMenuItem.Text = "&Unhide All Columns"
        '
        'dgvParameters
        '
        Me.dgvParameters.BackgroundColor = System.Drawing.SystemColors.Info
        Me.dgvParameters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvParameters.Location = New System.Drawing.Point(12, 455)
        Me.dgvParameters.Name = "dgvParameters"
        Me.dgvParameters.Size = New System.Drawing.Size(313, 128)
        Me.dgvParameters.TabIndex = 39
        '
        'txtFilterStr
        '
        Me.txtFilterStr.BackColor = System.Drawing.SystemColors.Info
        Me.txtFilterStr.ForeColor = System.Drawing.Color.Blue
        Me.txtFilterStr.Location = New System.Drawing.Point(12, 589)
        Me.txtFilterStr.Multiline = True
        Me.txtFilterStr.Name = "txtFilterStr"
        Me.txtFilterStr.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtFilterStr.Size = New System.Drawing.Size(1118, 51)
        Me.txtFilterStr.TabIndex = 41
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.statusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 646)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1132, 22)
        Me.StatusStrip1.TabIndex = 40
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'statusLabel
        '
        Me.statusLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.statusLabel.ForeColor = System.Drawing.Color.Red
        Me.statusLabel.Name = "statusLabel"
        Me.statusLabel.Size = New System.Drawing.Size(10, 17)
        Me.statusLabel.Text = " "
        '
        'btnClearFilter
        '
        Me.btnClearFilter.Location = New System.Drawing.Point(1016, 52)
        Me.btnClearFilter.Name = "btnClearFilter"
        Me.btnClearFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnClearFilter.TabIndex = 42
        Me.btnClearFilter.Text = "Clear Filter"
        Me.btnClearFilter.UseVisualStyleBackColor = True
        '
        'FrmReports
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1132, 668)
        Me.Controls.Add(Me.btnClearFilter)
        Me.Controls.Add(Me.txtFilterStr)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.dgvParameters)
        Me.Controls.Add(Me.dgvReport)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.LabelFromDate)
        Me.Controls.Add(Me.LabelToDate)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.spNameLabel)
        Me.Controls.Add(Me.btnApplyFilter)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtFilterRpts)
        Me.Controls.Add(Me.btnLoadReport)
        Me.Controls.Add(Me.ESig_StoredProcedureListForReportsDataGridView)
        Me.Controls.Add(Me.ESig_StoredProcedureListForReportsBindingNavigator)
        Me.Name = "FrmReports"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Reports"
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_StoredProcedureListForReportsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_StoredProcedureListForReportsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ESig_StoredProcedureListForReportsBindingNavigator.ResumeLayout(False)
        Me.ESig_StoredProcedureListForReportsBindingNavigator.PerformLayout()
        CType(Me.ESig_StoredProcedureListForReportsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.dgvParameters, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents ESig_StoredProcedureListForReportsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ESig_StoredProcedureListForReportsTableAdapter As SigmaEms.DataSetMasterTableAdapters.eSig_StoredProcedureListForReportsTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents ESig_StoredProcedureListForReportsBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ESig_StoredProcedureListForReportsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnApplyFilter As System.Windows.Forms.Button
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtFilterRpts As System.Windows.Forms.TextBox
    Friend WithEvents btnLoadReport As System.Windows.Forms.Button
    Friend WithEvents spNameLabel As System.Windows.Forms.Label
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents LabelFromDate As System.Windows.Forms.Label
    Friend WithEvents LabelToDate As System.Windows.Forms.Label
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dgvReport As System.Windows.Forms.DataGridView
    Friend WithEvents dgvParameters As System.Windows.Forms.DataGridView
    Friend WithEvents txtFilterStr As System.Windows.Forms.TextBox
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents statusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents btnClearFilter As System.Windows.Forms.Button
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents HideSelectedColumnsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UnhideAllColumnsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents dbName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents spName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ToolStripDropDownButton1 As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents WIPAtaglanceToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ViewUnitLocationToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents FailureAnalysisToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EmployeeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProjectToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents G09ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SerialNumberToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewUnitLocationArchiveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ElephantChart As ToolStripMenuItem
End Class
