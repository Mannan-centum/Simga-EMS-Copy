<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSkillLevels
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSkillLevels))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.SkillLevelsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SkillLevelsTableAdapter = New SigmaEms.DataSetMasterTableAdapters.SkillLevelsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.SkillLevelsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.SkillLevelsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.SkillLevelsDataGridView = New System.Windows.Forms.DataGridView()
        Me.UserLoginName = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmployeeListForSkillMatrixBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SkillLevel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.LoginNamesForAReporteeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationsListForSkillMatrixBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LoginNamesForAReporteeTableAdapter = New SigmaEms.DataSetMasterTableAdapters.LoginNamesForAReporteeTableAdapter()
        Me.OperationsListForSkillMatrixTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationsListForSkillMatrixTableAdapter()
        Me.EmployeeListForSkillMatrixTableAdapter = New SigmaEms.DataSetMasterTableAdapters.EmployeeListForSkillMatrixTableAdapter()
        Me.LoginNamesForAReporteeDataGridView = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbSkills = New System.Windows.Forms.ComboBox()
        Me.btnClearList = New System.Windows.Forms.Button()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.usrLoginName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col1SkillLevel = New System.Windows.Forms.DataGridViewComboBoxColumn()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SkillLevelsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SkillLevelsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SkillLevelsBindingNavigator.SuspendLayout()
        CType(Me.SkillLevelsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeListForSkillMatrixBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginNamesForAReporteeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationsListForSkillMatrixBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginNamesForAReporteeDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SkillLevelsBindingSource
        '
        Me.SkillLevelsBindingSource.DataMember = "SkillLevels"
        Me.SkillLevelsBindingSource.DataSource = Me.DataSetMaster
        '
        'SkillLevelsTableAdapter
        '
        Me.SkillLevelsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.FeedersTableAdapter = Nothing
        Me.TableAdapterManager.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager.MachinesTableAdapter = Nothing
        Me.TableAdapterManager.MasterListTableAdapter = Nothing
        Me.TableAdapterManager.MeasureUnitsForCompMasterTableAdapter = Nothing
        Me.TableAdapterManager.OperationActivityTableAdapter = Nothing
        Me.TableAdapterManager.OperationMasterListTableAdapter = Nothing
        Me.TableAdapterManager.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherLinkItemsListTableAdapter = Nothing
        Me.TableAdapterManager.ProductBomTableAdapter = Nothing
        Me.TableAdapterManager.ProductDateCodePatternsTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductLabelsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsTableAdapter = Nothing
        Me.TableAdapterManager.ProductTypeListTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsListTableAdapter = Nothing
        Me.TableAdapterManager.SkillLevelsTableAdapter = Me.SkillLevelsTableAdapter
        Me.TableAdapterManager.SkillMatrixProjectListTableAdapter = Nothing
        Me.TableAdapterManager.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager.StagesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'SkillLevelsBindingNavigator
        '
        Me.SkillLevelsBindingNavigator.AddNewItem = Nothing
        Me.SkillLevelsBindingNavigator.BindingSource = Me.SkillLevelsBindingSource
        Me.SkillLevelsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.SkillLevelsBindingNavigator.DeleteItem = Nothing
        Me.SkillLevelsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.SkillLevelsBindingNavigatorSaveItem})
        Me.SkillLevelsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.SkillLevelsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.SkillLevelsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.SkillLevelsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.SkillLevelsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.SkillLevelsBindingNavigator.Name = "SkillLevelsBindingNavigator"
        Me.SkillLevelsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.SkillLevelsBindingNavigator.Size = New System.Drawing.Size(838, 25)
        Me.SkillLevelsBindingNavigator.TabIndex = 0
        Me.SkillLevelsBindingNavigator.Text = "BindingNavigator1"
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
        'SkillLevelsBindingNavigatorSaveItem
        '
        Me.SkillLevelsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.SkillLevelsBindingNavigatorSaveItem.Image = CType(resources.GetObject("SkillLevelsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.SkillLevelsBindingNavigatorSaveItem.Name = "SkillLevelsBindingNavigatorSaveItem"
        Me.SkillLevelsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.SkillLevelsBindingNavigatorSaveItem.Text = "Save Data"
        '
        'SkillLevelsDataGridView
        '
        Me.SkillLevelsDataGridView.AllowUserToAddRows = False
        Me.SkillLevelsDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SkillLevelsDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.SkillLevelsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.SkillLevelsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UserLoginName, Me.OperationName, Me.SkillLevel, Me.Remarks, Me.UpdatedBy, Me.UpdatedDate})
        Me.SkillLevelsDataGridView.DataSource = Me.SkillLevelsBindingSource
        Me.SkillLevelsDataGridView.Location = New System.Drawing.Point(12, 209)
        Me.SkillLevelsDataGridView.Name = "SkillLevelsDataGridView"
        Me.SkillLevelsDataGridView.Size = New System.Drawing.Size(815, 338)
        Me.SkillLevelsDataGridView.TabIndex = 1
        '
        'UserLoginName
        '
        Me.UserLoginName.DataPropertyName = "UserLoginName"
        Me.UserLoginName.DataSource = Me.EmployeeListForSkillMatrixBindingSource
        Me.UserLoginName.DisplayMember = "DisplayText"
        Me.UserLoginName.HeaderText = "Employee"
        Me.UserLoginName.Name = "UserLoginName"
        Me.UserLoginName.ReadOnly = True
        Me.UserLoginName.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.UserLoginName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.UserLoginName.ValueMember = "UserLoginName"
        Me.UserLoginName.Width = 150
        '
        'EmployeeListForSkillMatrixBindingSource
        '
        Me.EmployeeListForSkillMatrixBindingSource.DataMember = "EmployeeListForSkillMatrix"
        Me.EmployeeListForSkillMatrixBindingSource.DataSource = Me.DataSetMaster
        '
        'OperationName
        '
        Me.OperationName.DataPropertyName = "OperationName"
        Me.OperationName.HeaderText = "Operation"
        Me.OperationName.Name = "OperationName"
        Me.OperationName.ReadOnly = True
        Me.OperationName.Width = 200
        '
        'SkillLevel
        '
        Me.SkillLevel.DataPropertyName = "SkillLevel"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.SkillLevel.DefaultCellStyle = DataGridViewCellStyle2
        Me.SkillLevel.HeaderText = "Skill Level"
        Me.SkillLevel.Name = "SkillLevel"
        Me.SkillLevel.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SkillLevel.Width = 70
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        '
        'UpdatedBy
        '
        Me.UpdatedBy.DataPropertyName = "UpdatedBy"
        Me.UpdatedBy.HeaderText = "Updated By"
        Me.UpdatedBy.Name = "UpdatedBy"
        Me.UpdatedBy.ReadOnly = True
        '
        'UpdatedDate
        '
        Me.UpdatedDate.DataPropertyName = "UpdatedDate"
        Me.UpdatedDate.HeaderText = "Updated Date"
        Me.UpdatedDate.Name = "UpdatedDate"
        Me.UpdatedDate.ReadOnly = True
        Me.UpdatedDate.Width = 130
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.Info
        Me.Label1.Location = New System.Drawing.Point(365, 38)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Employees:"
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(763, 54)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(64, 23)
        Me.btnAdd.TabIndex = 5
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'LoginNamesForAReporteeBindingSource
        '
        Me.LoginNamesForAReporteeBindingSource.DataMember = "LoginNamesForAReportee"
        Me.LoginNamesForAReporteeBindingSource.DataSource = Me.DataSetMaster
        '
        'OperationsListForSkillMatrixBindingSource
        '
        Me.OperationsListForSkillMatrixBindingSource.DataMember = "OperationsListForSkillMatrix"
        Me.OperationsListForSkillMatrixBindingSource.DataSource = Me.DataSetMaster
        '
        'LoginNamesForAReporteeTableAdapter
        '
        Me.LoginNamesForAReporteeTableAdapter.ClearBeforeFill = True
        '
        'OperationsListForSkillMatrixTableAdapter
        '
        Me.OperationsListForSkillMatrixTableAdapter.ClearBeforeFill = True
        '
        'EmployeeListForSkillMatrixTableAdapter
        '
        Me.EmployeeListForSkillMatrixTableAdapter.ClearBeforeFill = True
        '
        'LoginNamesForAReporteeDataGridView
        '
        Me.LoginNamesForAReporteeDataGridView.AllowUserToAddRows = False
        Me.LoginNamesForAReporteeDataGridView.AllowUserToDeleteRows = False
        Me.LoginNamesForAReporteeDataGridView.AutoGenerateColumns = False
        Me.LoginNamesForAReporteeDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LoginNamesForAReporteeDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.usrLoginName, Me.col1SkillLevel})
        Me.LoginNamesForAReporteeDataGridView.DataSource = Me.LoginNamesForAReporteeBindingSource
        Me.LoginNamesForAReporteeDataGridView.Location = New System.Drawing.Point(362, 54)
        Me.LoginNamesForAReporteeDataGridView.Name = "LoginNamesForAReporteeDataGridView"
        Me.LoginNamesForAReporteeDataGridView.RowHeadersWidth = 25
        Me.LoginNamesForAReporteeDataGridView.Size = New System.Drawing.Size(395, 140)
        Me.LoginNamesForAReporteeDataGridView.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.Info
        Me.Label2.Location = New System.Drawing.Point(12, 38)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(29, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Skill:"
        '
        'cmbSkills
        '
        Me.cmbSkills.DataSource = Me.OperationsListForSkillMatrixBindingSource
        Me.cmbSkills.DisplayMember = "OperationName"
        Me.cmbSkills.FormattingEnabled = True
        Me.cmbSkills.Location = New System.Drawing.Point(12, 54)
        Me.cmbSkills.Name = "cmbSkills"
        Me.cmbSkills.Size = New System.Drawing.Size(344, 21)
        Me.cmbSkills.TabIndex = 11
        Me.cmbSkills.ValueMember = "OperationName"
        '
        'btnClearList
        '
        Me.btnClearList.Location = New System.Drawing.Point(460, 28)
        Me.btnClearList.Name = "btnClearList"
        Me.btnClearList.Size = New System.Drawing.Size(75, 23)
        Me.btnClearList.TabIndex = 12
        Me.btnClearList.Text = "Clear List"
        Me.btnClearList.UseVisualStyleBackColor = True
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "Usr"
        Me.DataGridViewTextBoxColumn1.HeaderText = "Employee"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 280
        '
        'usrLoginName
        '
        Me.usrLoginName.DataPropertyName = "UserLoginName"
        Me.usrLoginName.HeaderText = "User Login Name"
        Me.usrLoginName.Name = "usrLoginName"
        Me.usrLoginName.ReadOnly = True
        Me.usrLoginName.Visible = False
        '
        'col1SkillLevel
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.col1SkillLevel.DefaultCellStyle = DataGridViewCellStyle3
        Me.col1SkillLevel.HeaderText = "Skill Level   "
        Me.col1SkillLevel.Items.AddRange(New Object() {"", "1", "2", "3", "4"})
        Me.col1SkillLevel.Name = "col1SkillLevel"
        Me.col1SkillLevel.Width = 60
        '
        'FrmSkillLevels
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(838, 555)
        Me.Controls.Add(Me.btnClearList)
        Me.Controls.Add(Me.cmbSkills)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.LoginNamesForAReporteeDataGridView)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.SkillLevelsDataGridView)
        Me.Controls.Add(Me.SkillLevelsBindingNavigator)
        Me.Name = "FrmSkillLevels"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Skill Levels"
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SkillLevelsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SkillLevelsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SkillLevelsBindingNavigator.ResumeLayout(False)
        Me.SkillLevelsBindingNavigator.PerformLayout()
        CType(Me.SkillLevelsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeListForSkillMatrixBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginNamesForAReporteeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationsListForSkillMatrixBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginNamesForAReporteeDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents SkillLevelsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SkillLevelsTableAdapter As SigmaEms.DataSetMasterTableAdapters.SkillLevelsTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents SkillLevelsBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents SkillLevelsBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents SkillLevelsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents LoginNamesForAReporteeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LoginNamesForAReporteeTableAdapter As SigmaEms.DataSetMasterTableAdapters.LoginNamesForAReporteeTableAdapter
    Friend WithEvents OperationsListForSkillMatrixBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationsListForSkillMatrixTableAdapter As SigmaEms.DataSetMasterTableAdapters.OperationsListForSkillMatrixTableAdapter
    Friend WithEvents EmployeeListForSkillMatrixBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeListForSkillMatrixTableAdapter As SigmaEms.DataSetMasterTableAdapters.EmployeeListForSkillMatrixTableAdapter
    Friend WithEvents UserLoginName As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents OperationName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SkillLevel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Remarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UpdatedBy As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LoginNamesForAReporteeDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbSkills As System.Windows.Forms.ComboBox
    Friend WithEvents btnClearList As System.Windows.Forms.Button
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents usrLoginName As DataGridViewTextBoxColumn
    Friend WithEvents col1SkillLevel As DataGridViewComboBoxColumn
End Class
