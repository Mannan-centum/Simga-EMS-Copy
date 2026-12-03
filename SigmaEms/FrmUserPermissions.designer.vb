<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUserPermissions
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUserPermissions))
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.LoginNamesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LoginNamesTableAdapter = New SigmaEms.DataSetMasterTableAdapters.LoginNamesTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.LoginPermissionsTableAdapter = New SigmaEms.DataSetMasterTableAdapters.LoginPermissionsTableAdapter()
        Me.ProjectAndStageListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectAndStageListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProjectAndStageListTableAdapter()
        Me.LoginPermissionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.LoginNamesBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.LoginNamesBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnClearPw = New System.Windows.Forms.Button()
        Me.btnCheckSelectedRows = New System.Windows.Forms.Button()
        Me.btnDeselectAll = New System.Windows.Forms.Button()
        Me.txtUserName = New System.Windows.Forms.TextBox()
        Me.txtLoginName = New System.Windows.Forms.TextBox()
        Me.LabelUserName = New System.Windows.Forms.Label()
        Me.btnCreateAuthorisation = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtFilterStage = New System.Windows.Forms.TextBox()
        Me.txtFilterProject = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtFilterPermissionProject = New System.Windows.Forms.TextBox()
        Me.txtFilterPermissionStage = New System.Windows.Forms.TextBox()
        Me.LoginPermissionsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProjectAndStageListDataGridView = New System.Windows.Forms.DataGridView()
        Me.colSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Project = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoginNamesDataGridView = New System.Windows.Forms.DataGridView()
        Me.colUserSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.UserLoginName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UserName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.Userstat = New System.Windows.Forms.Label()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnRemoveUser = New System.Windows.Forms.Button()
        Me.btnRemoveRoles = New System.Windows.Forms.Button()
        Me.LoginRolesMasterListDataGridView = New System.Windows.Forms.DataGridView()
        Me.colSelectRoles = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoginRolesMasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.unrUserNametxtbox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSearchRole = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LoginRolesMasterListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.LoginRolesMasterListTableAdapter()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginNamesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectAndStageListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginPermissionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.LoginNamesBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LoginNamesBindingNavigator.SuspendLayout()
        CType(Me.LoginPermissionsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectAndStageListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginNamesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginRolesMasterListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginRolesMasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LoginNamesBindingSource
        '
        Me.LoginNamesBindingSource.DataMember = "LoginNames"
        Me.LoginNamesBindingSource.DataSource = Me.DataSetMaster
        '
        'LoginNamesTableAdapter
        '
        Me.LoginNamesTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.FeedersTableAdapter = Nothing
        Me.TableAdapterManager.FGsTableAdapter = Nothing
        Me.TableAdapterManager.FQACheckListMasterTableAdapter = Nothing
        Me.TableAdapterManager.LoginNamesTableAdapter = Me.LoginNamesTableAdapter
        Me.TableAdapterManager.LoginPermissionsTableAdapter = Me.LoginPermissionsTableAdapter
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
        'LoginPermissionsTableAdapter
        '
        Me.LoginPermissionsTableAdapter.ClearBeforeFill = True
        '
        'ProjectAndStageListBindingSource
        '
        Me.ProjectAndStageListBindingSource.DataMember = "ProjectAndStageList"
        Me.ProjectAndStageListBindingSource.DataSource = Me.DataSetMaster
        '
        'ProjectAndStageListTableAdapter
        '
        Me.ProjectAndStageListTableAdapter.ClearBeforeFill = True
        '
        'LoginPermissionsBindingSource
        '
        Me.LoginPermissionsBindingSource.DataMember = "LoginPermissions"
        Me.LoginPermissionsBindingSource.DataSource = Me.DataSetMaster
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Location = New System.Drawing.Point(12, 12)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1327, 586)
        Me.TabControl1.TabIndex = 16
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.LoginNamesBindingNavigator)
        Me.TabPage1.Controls.Add(Me.Button1)
        Me.TabPage1.Controls.Add(Me.btnClearPw)
        Me.TabPage1.Controls.Add(Me.btnCheckSelectedRows)
        Me.TabPage1.Controls.Add(Me.btnDeselectAll)
        Me.TabPage1.Controls.Add(Me.txtUserName)
        Me.TabPage1.Controls.Add(Me.txtLoginName)
        Me.TabPage1.Controls.Add(Me.LabelUserName)
        Me.TabPage1.Controls.Add(Me.btnCreateAuthorisation)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Controls.Add(Me.txtFilterStage)
        Me.TabPage1.Controls.Add(Me.txtFilterProject)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.txtFilterPermissionProject)
        Me.TabPage1.Controls.Add(Me.txtFilterPermissionStage)
        Me.TabPage1.Controls.Add(Me.LoginPermissionsDataGridView)
        Me.TabPage1.Controls.Add(Me.ProjectAndStageListDataGridView)
        Me.TabPage1.Controls.Add(Me.LoginNamesDataGridView)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1319, 560)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Operators and stages"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'LoginNamesBindingNavigator
        '
        Me.LoginNamesBindingNavigator.AddNewItem = Nothing
        Me.LoginNamesBindingNavigator.BindingSource = Me.LoginNamesBindingSource
        Me.LoginNamesBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.LoginNamesBindingNavigator.DeleteItem = Nothing
        Me.LoginNamesBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.LoginNamesBindingNavigatorSaveItem})
        Me.LoginNamesBindingNavigator.Location = New System.Drawing.Point(3, 3)
        Me.LoginNamesBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.LoginNamesBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.LoginNamesBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.LoginNamesBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.LoginNamesBindingNavigator.Name = "LoginNamesBindingNavigator"
        Me.LoginNamesBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.LoginNamesBindingNavigator.Size = New System.Drawing.Size(1313, 25)
        Me.LoginNamesBindingNavigator.TabIndex = 30
        Me.LoginNamesBindingNavigator.Text = "BindingNavigator1"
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
        'LoginNamesBindingNavigatorSaveItem
        '
        Me.LoginNamesBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.LoginNamesBindingNavigatorSaveItem.Image = CType(resources.GetObject("LoginNamesBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.LoginNamesBindingNavigatorSaveItem.Name = "LoginNamesBindingNavigatorSaveItem"
        Me.LoginNamesBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.LoginNamesBindingNavigatorSaveItem.Text = "Save Data"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(344, 531)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 29
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'btnClearPw
        '
        Me.btnClearPw.Location = New System.Drawing.Point(5, 531)
        Me.btnClearPw.Name = "btnClearPw"
        Me.btnClearPw.Size = New System.Drawing.Size(333, 23)
        Me.btnClearPw.TabIndex = 28
        Me.btnClearPw.Text = "Clear Password"
        Me.btnClearPw.UseVisualStyleBackColor = True
        '
        'btnCheckSelectedRows
        '
        Me.btnCheckSelectedRows.Location = New System.Drawing.Point(344, 84)
        Me.btnCheckSelectedRows.Name = "btnCheckSelectedRows"
        Me.btnCheckSelectedRows.Size = New System.Drawing.Size(125, 23)
        Me.btnCheckSelectedRows.TabIndex = 27
        Me.btnCheckSelectedRows.Text = "Check &Selected Rows"
        Me.btnCheckSelectedRows.UseVisualStyleBackColor = True
        '
        'btnDeselectAll
        '
        Me.btnDeselectAll.Location = New System.Drawing.Point(344, 55)
        Me.btnDeselectAll.Name = "btnDeselectAll"
        Me.btnDeselectAll.Size = New System.Drawing.Size(125, 23)
        Me.btnDeselectAll.TabIndex = 26
        Me.btnDeselectAll.Text = "&De-Select All"
        Me.btnDeselectAll.UseVisualStyleBackColor = True
        '
        'txtUserName
        '
        Me.txtUserName.Location = New System.Drawing.Point(146, 39)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(168, 20)
        Me.txtUserName.TabIndex = 25
        '
        'txtLoginName
        '
        Me.txtLoginName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtLoginName.Location = New System.Drawing.Point(47, 39)
        Me.txtLoginName.Name = "txtLoginName"
        Me.txtLoginName.Size = New System.Drawing.Size(100, 20)
        Me.txtLoginName.TabIndex = 24
        '
        'LabelUserName
        '
        Me.LabelUserName.AutoSize = True
        Me.LabelUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelUserName.ForeColor = System.Drawing.Color.Red
        Me.LabelUserName.Location = New System.Drawing.Point(472, 42)
        Me.LabelUserName.Name = "LabelUserName"
        Me.LabelUserName.Size = New System.Drawing.Size(73, 13)
        Me.LabelUserName.TabIndex = 23
        Me.LabelUserName.Text = "User Name:"
        '
        'btnCreateAuthorisation
        '
        Me.btnCreateAuthorisation.Location = New System.Drawing.Point(685, 42)
        Me.btnCreateAuthorisation.Name = "btnCreateAuthorisation"
        Me.btnCreateAuthorisation.Size = New System.Drawing.Size(121, 23)
        Me.btnCreateAuthorisation.TabIndex = 22
        Me.btnCreateAuthorisation.Text = "&Create Authorisation"
        Me.btnCreateAuthorisation.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(472, 70)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(29, 13)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "Filter"
        '
        'txtFilterStage
        '
        Me.txtFilterStage.Location = New System.Drawing.Point(607, 86)
        Me.txtFilterStage.Name = "txtFilterStage"
        Me.txtFilterStage.Size = New System.Drawing.Size(199, 20)
        Me.txtFilterStage.TabIndex = 20
        '
        'txtFilterProject
        '
        Me.txtFilterProject.Location = New System.Drawing.Point(475, 86)
        Me.txtFilterProject.Name = "txtFilterProject"
        Me.txtFilterProject.Size = New System.Drawing.Size(132, 20)
        Me.txtFilterProject.TabIndex = 19
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(975, 70)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(29, 13)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "Filter"
        '
        'txtFilterPermissionProject
        '
        Me.txtFilterPermissionProject.Location = New System.Drawing.Point(978, 86)
        Me.txtFilterPermissionProject.Name = "txtFilterPermissionProject"
        Me.txtFilterPermissionProject.Size = New System.Drawing.Size(150, 20)
        Me.txtFilterPermissionProject.TabIndex = 33
        '
        'txtFilterPermissionStage
        '
        Me.txtFilterPermissionStage.Location = New System.Drawing.Point(1128, 86)
        Me.txtFilterPermissionStage.Name = "txtFilterPermissionStage"
        Me.txtFilterPermissionStage.Size = New System.Drawing.Size(174, 20)
        Me.txtFilterPermissionStage.TabIndex = 34
        '
        'LoginPermissionsDataGridView
        '
        Me.LoginPermissionsDataGridView.AllowUserToAddRows = False
        Me.LoginPermissionsDataGridView.AutoGenerateColumns = False
        Me.LoginPermissionsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LoginPermissionsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7})
        Me.LoginPermissionsDataGridView.DataSource = Me.LoginPermissionsBindingSource
        Me.LoginPermissionsDataGridView.Location = New System.Drawing.Point(838, 112)
        Me.LoginPermissionsDataGridView.Name = "LoginPermissionsDataGridView"
        Me.LoginPermissionsDataGridView.ReadOnly = True
        Me.LoginPermissionsDataGridView.Size = New System.Drawing.Size(464, 413)
        Me.LoginPermissionsDataGridView.TabIndex = 18
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "UserLoginName"
        Me.DataGridViewTextBoxColumn5.HeaderText = "User Login Name"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "Project"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Width = 150
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 150
        '
        'ProjectAndStageListDataGridView
        '
        Me.ProjectAndStageListDataGridView.AllowUserToAddRows = False
        Me.ProjectAndStageListDataGridView.AllowUserToDeleteRows = False
        Me.ProjectAndStageListDataGridView.AutoGenerateColumns = False
        Me.ProjectAndStageListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProjectAndStageListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colSelect, Me.Project, Me.Stage})
        Me.ProjectAndStageListDataGridView.DataSource = Me.ProjectAndStageListBindingSource
        Me.ProjectAndStageListDataGridView.Location = New System.Drawing.Point(344, 112)
        Me.ProjectAndStageListDataGridView.Name = "ProjectAndStageListDataGridView"
        Me.ProjectAndStageListDataGridView.Size = New System.Drawing.Size(488, 413)
        Me.ProjectAndStageListDataGridView.TabIndex = 17
        '
        'colSelect
        '
        Me.colSelect.HeaderText = "Select"
        Me.colSelect.Name = "colSelect"
        Me.colSelect.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.colSelect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.colSelect.Width = 70
        '
        'Project
        '
        Me.Project.DataPropertyName = "Project"
        Me.Project.HeaderText = "Project"
        Me.Project.Name = "Project"
        Me.Project.ReadOnly = True
        Me.Project.Width = 150
        '
        'Stage
        '
        Me.Stage.DataPropertyName = "Stage"
        Me.Stage.HeaderText = "Stage"
        Me.Stage.Name = "Stage"
        Me.Stage.ReadOnly = True
        Me.Stage.Width = 200
        '
        'LoginNamesDataGridView
        '
        Me.LoginNamesDataGridView.AutoGenerateColumns = False
        Me.LoginNamesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LoginNamesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colUserSelect, Me.UserLoginName, Me.UserName})
        Me.LoginNamesDataGridView.DataSource = Me.LoginNamesBindingSource
        Me.LoginNamesDataGridView.Location = New System.Drawing.Point(5, 61)
        Me.LoginNamesDataGridView.Name = "LoginNamesDataGridView"
        Me.LoginNamesDataGridView.Size = New System.Drawing.Size(333, 464)
        Me.LoginNamesDataGridView.TabIndex = 16
        '
        'colUserSelect
        '
        Me.colUserSelect.HeaderText = "Select"
        Me.colUserSelect.Name = "colUserSelect"
        Me.colUserSelect.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.colUserSelect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.colUserSelect.Width = 50
        '
        'UserLoginName
        '
        Me.UserLoginName.DataPropertyName = "UserLoginName"
        Me.UserLoginName.HeaderText = "User Login Name"
        Me.UserLoginName.Name = "UserLoginName"
        '
        'UserName
        '
        Me.UserName.DataPropertyName = "UserName"
        Me.UserName.HeaderText = "User Name"
        Me.UserName.Name = "UserName"
        Me.UserName.Width = 120
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.Userstat)
        Me.TabPage2.Controls.Add(Me.Chart1)
        Me.TabPage2.Controls.Add(Me.btnSave)
        Me.TabPage2.Controls.Add(Me.btnRemoveUser)
        Me.TabPage2.Controls.Add(Me.btnRemoveRoles)
        Me.TabPage2.Controls.Add(Me.LoginRolesMasterListDataGridView)
        Me.TabPage2.Controls.Add(Me.unrUserNametxtbox)
        Me.TabPage2.Controls.Add(Me.Label2)
        Me.TabPage2.Controls.Add(Me.txtSearchRole)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1319, 560)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Users and Roles"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'Userstat
        '
        Me.Userstat.AutoSize = True
        Me.Userstat.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Userstat.ForeColor = System.Drawing.Color.LightSeaGreen
        Me.Userstat.Location = New System.Drawing.Point(442, 9)
        Me.Userstat.Name = "Userstat"
        Me.Userstat.Size = New System.Drawing.Size(73, 13)
        Me.Userstat.TabIndex = 24
        Me.Userstat.Text = "User Name:"
        '
        'Chart1
        '
        ChartArea1.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea1)
        Me.Chart1.Enabled = False
        Legend1.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend1)
        Me.Chart1.Location = New System.Drawing.Point(656, 70)
        Me.Chart1.Name = "Chart1"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.Chart1.Series.Add(Series1)
        Me.Chart1.Size = New System.Drawing.Size(502, 446)
        Me.Chart1.TabIndex = 7
        Me.Chart1.Text = "Chart1"
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(320, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(95, 23)
        Me.btnSave.TabIndex = 6
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnRemoveUser
        '
        Me.btnRemoveUser.BackColor = System.Drawing.Color.Red
        Me.btnRemoveUser.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnRemoveUser.Location = New System.Drawing.Point(1188, 61)
        Me.btnRemoveUser.Name = "btnRemoveUser"
        Me.btnRemoveUser.Size = New System.Drawing.Size(95, 23)
        Me.btnRemoveUser.TabIndex = 5
        Me.btnRemoveUser.Text = "Remove User"
        Me.btnRemoveUser.UseVisualStyleBackColor = False
        '
        'btnRemoveRoles
        '
        Me.btnRemoveRoles.BackColor = System.Drawing.Color.LightCoral
        Me.btnRemoveRoles.Location = New System.Drawing.Point(1146, 32)
        Me.btnRemoveRoles.Name = "btnRemoveRoles"
        Me.btnRemoveRoles.Size = New System.Drawing.Size(137, 23)
        Me.btnRemoveRoles.TabIndex = 4
        Me.btnRemoveRoles.Text = "Remove Roles Accsess"
        Me.btnRemoveRoles.UseVisualStyleBackColor = False
        '
        'LoginRolesMasterListDataGridView
        '
        Me.LoginRolesMasterListDataGridView.AllowUserToDeleteRows = False
        Me.LoginRolesMasterListDataGridView.AutoGenerateColumns = False
        Me.LoginRolesMasterListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LoginRolesMasterListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colSelectRoles, Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4})
        Me.LoginRolesMasterListDataGridView.DataSource = Me.LoginRolesMasterListBindingSource
        Me.LoginRolesMasterListDataGridView.Location = New System.Drawing.Point(12, 58)
        Me.LoginRolesMasterListDataGridView.Name = "LoginRolesMasterListDataGridView"
        Me.LoginRolesMasterListDataGridView.Size = New System.Drawing.Size(591, 480)
        Me.LoginRolesMasterListDataGridView.TabIndex = 3
        '
        'colSelectRoles
        '
        Me.colSelectRoles.FillWeight = 51.09488!
        Me.colSelectRoles.HeaderText = "Select"
        Me.colSelectRoles.Name = "colSelectRoles"
        Me.colSelectRoles.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.colSelectRoles.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.colSelectRoles.Width = 70
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "RoleName"
        Me.DataGridViewTextBoxColumn1.FillWeight = 99.61456!
        Me.DataGridViewTextBoxColumn1.HeaderText = "RoleName"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Width = 136
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "RoleDescription"
        Me.DataGridViewTextBoxColumn2.FillWeight = 117.3824!
        Me.DataGridViewTextBoxColumn2.HeaderText = "RoleDescription"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 161
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "RoleRemarks"
        Me.DataGridViewTextBoxColumn3.FillWeight = 131.908!
        Me.DataGridViewTextBoxColumn3.HeaderText = "RoleRemarks"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 181
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "RoleID"
        Me.DataGridViewTextBoxColumn4.HeaderText = "RoleID"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Visible = False
        '
        'LoginRolesMasterListBindingSource
        '
        Me.LoginRolesMasterListBindingSource.DataMember = "LoginRolesMasterList"
        Me.LoginRolesMasterListBindingSource.DataSource = Me.DataSetMaster
        '
        'unrUserNametxtbox
        '
        Me.unrUserNametxtbox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.unrUserNametxtbox.Location = New System.Drawing.Point(75, 6)
        Me.unrUserNametxtbox.Name = "unrUserNametxtbox"
        Me.unrUserNametxtbox.Size = New System.Drawing.Size(218, 20)
        Me.unrUserNametxtbox.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "User Name"
        '
        'txtSearchRole
        '
        Me.txtSearchRole.Location = New System.Drawing.Point(75, 32)
        Me.txtSearchRole.Name = "txtSearchRole"
        Me.txtSearchRole.Size = New System.Drawing.Size(218, 20)
        Me.txtSearchRole.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(9, 35)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(66, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Search Role"
        '
        'LoginRolesMasterListTableAdapter
        '
        Me.LoginRolesMasterListTableAdapter.ClearBeforeFill = True
        '
        'FrmUserPermissions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1348, 607)
        Me.Controls.Add(Me.TabControl1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmUserPermissions"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "User Management"
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginNamesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectAndStageListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginPermissionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.LoginNamesBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LoginNamesBindingNavigator.ResumeLayout(False)
        Me.LoginNamesBindingNavigator.PerformLayout()
        CType(Me.LoginPermissionsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectAndStageListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginNamesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginRolesMasterListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginRolesMasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents LoginNamesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LoginNamesTableAdapter As SigmaEms.DataSetMasterTableAdapters.LoginNamesTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents ProjectAndStageListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectAndStageListTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProjectAndStageListTableAdapter
    Friend WithEvents LoginPermissionsTableAdapter As SigmaEms.DataSetMasterTableAdapters.LoginPermissionsTableAdapter
    Friend WithEvents LoginPermissionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents Button1 As Button
    Friend WithEvents btnClearPw As Button
    Friend WithEvents btnCheckSelectedRows As Button
    Friend WithEvents btnDeselectAll As Button
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents txtLoginName As TextBox
    Friend WithEvents LabelUserName As Label
    Friend WithEvents btnCreateAuthorisation As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtFilterStage As TextBox
    Friend WithEvents txtFilterProject As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtFilterPermissionProject As TextBox
    Friend WithEvents txtFilterPermissionStage As TextBox
    Friend WithEvents LoginPermissionsDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents ProjectAndStageListDataGridView As DataGridView
    Friend WithEvents colSelect As DataGridViewCheckBoxColumn
    Friend WithEvents Project As DataGridViewTextBoxColumn
    Friend WithEvents Stage As DataGridViewTextBoxColumn
    Friend WithEvents LoginNamesDataGridView As DataGridView
    Friend WithEvents colUserSelect As DataGridViewCheckBoxColumn
    Friend WithEvents UserLoginName As DataGridViewTextBoxColumn
    Friend WithEvents UserName As DataGridViewTextBoxColumn
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents LoginNamesBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents LoginNamesBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents unrUserNametxtbox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSearchRole As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents LoginRolesMasterListBindingSource As BindingSource
    Friend WithEvents LoginRolesMasterListTableAdapter As DataSetMasterTableAdapters.LoginRolesMasterListTableAdapter
    Friend WithEvents LoginRolesMasterListDataGridView As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnRemoveUser As Button
    Friend WithEvents btnRemoveRoles As Button
    Friend WithEvents colSelectRoles As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents Chart1 As DataVisualization.Charting.Chart
    Friend WithEvents Userstat As Label
End Class
