<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEmployeeList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEmployeeList))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.LoginNamesBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.LoginNamesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.LoginNamesBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.LoginNamesDataGridView = New System.Windows.Forms.DataGridView()
        Me.ReportingToEmpListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SkillMatrixProjectListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.LoginNamesTableAdapter = New SigmaEms.DataSetMasterTableAdapters.LoginNamesTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.ReportingToEmpListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ReportingToEmpListTableAdapter()
        Me.SkillMatrixProjectListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.SkillMatrixProjectListTableAdapter()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.UserLoginName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UserName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeePhoto = New System.Windows.Forms.DataGridViewImageColumn()
        Me.colUploadImage = New System.Windows.Forms.DataGridViewButtonColumn()
        CType(Me.LoginNamesBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LoginNamesBindingNavigator.SuspendLayout()
        CType(Me.LoginNamesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginNamesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReportingToEmpListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SkillMatrixProjectListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LoginNamesBindingNavigator
        '
        Me.LoginNamesBindingNavigator.AddNewItem = Nothing
        Me.LoginNamesBindingNavigator.BindingSource = Me.LoginNamesBindingSource
        Me.LoginNamesBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.LoginNamesBindingNavigator.DeleteItem = Nothing
        Me.LoginNamesBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.LoginNamesBindingNavigatorSaveItem})
        Me.LoginNamesBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.LoginNamesBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.LoginNamesBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.LoginNamesBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.LoginNamesBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.LoginNamesBindingNavigator.Name = "LoginNamesBindingNavigator"
        Me.LoginNamesBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.LoginNamesBindingNavigator.Size = New System.Drawing.Size(970, 25)
        Me.LoginNamesBindingNavigator.TabIndex = 0
        Me.LoginNamesBindingNavigator.Text = "BindingNavigator1"
        '
        'LoginNamesBindingSource
        '
        Me.LoginNamesBindingSource.DataMember = "LoginNames"
        Me.LoginNamesBindingSource.DataSource = Me.DataSetMaster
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
        'LoginNamesDataGridView
        '
        Me.LoginNamesDataGridView.AllowUserToDeleteRows = False
        Me.LoginNamesDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.LoginNamesDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.LoginNamesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LoginNamesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UserLoginName, Me.UserName, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.EmployeePhoto, Me.colUploadImage})
        Me.LoginNamesDataGridView.DataSource = Me.LoginNamesBindingSource
        Me.LoginNamesDataGridView.Location = New System.Drawing.Point(12, 92)
        Me.LoginNamesDataGridView.Name = "LoginNamesDataGridView"
        Me.LoginNamesDataGridView.Size = New System.Drawing.Size(946, 466)
        Me.LoginNamesDataGridView.TabIndex = 1
        '
        'ReportingToEmpListBindingSource
        '
        Me.ReportingToEmpListBindingSource.DataMember = "ReportingToEmpList"
        Me.ReportingToEmpListBindingSource.DataSource = Me.DataSetMaster
        '
        'SkillMatrixProjectListBindingSource
        '
        Me.SkillMatrixProjectListBindingSource.DataMember = "SkillMatrixProjectList"
        Me.SkillMatrixProjectListBindingSource.DataSource = Me.DataSetMaster
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(54, 53)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 50
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(283, 56)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 49
        Me.filterLabel.Text = "Filter"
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
        Me.TableAdapterManager.LoginNamesTableAdapter = Me.LoginNamesTableAdapter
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
        Me.TableAdapterManager.SkillLevelsTableAdapter = Nothing
        Me.TableAdapterManager.SkillMatrixProjectListTableAdapter = Nothing
        Me.TableAdapterManager.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager.StagesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ReportingToEmpListTableAdapter
        '
        Me.ReportingToEmpListTableAdapter.ClearBeforeFill = True
        '
        'SkillMatrixProjectListTableAdapter
        '
        Me.SkillMatrixProjectListTableAdapter.ClearBeforeFill = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'UserLoginName
        '
        Me.UserLoginName.DataPropertyName = "UserLoginName"
        Me.UserLoginName.HeaderText = "Employee User ID"
        Me.UserLoginName.Name = "UserLoginName"
        Me.UserLoginName.ReadOnly = True
        '
        'UserName
        '
        Me.UserName.DataPropertyName = "UserName"
        Me.UserName.HeaderText = "Employee Name"
        Me.UserName.Name = "UserName"
        Me.UserName.ReadOnly = True
        Me.UserName.Width = 180
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ReportingTo"
        Me.DataGridViewTextBoxColumn4.DataSource = Me.ReportingToEmpListBindingSource
        Me.DataGridViewTextBoxColumn4.DisplayMember = "DisplayText"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Reporting To"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn4.ValueMember = "UserLoginName"
        Me.DataGridViewTextBoxColumn4.Width = 200
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "PresentProject"
        Me.DataGridViewTextBoxColumn5.DataSource = Me.SkillMatrixProjectListBindingSource
        Me.DataGridViewTextBoxColumn5.DisplayMember = "SkillMatrixProjects"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Present Project"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn5.ValueMember = "SkillMatrixProjects"
        Me.DataGridViewTextBoxColumn5.Width = 130
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "DateOfLeaving"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn6.HeaderText = "Date of Leaving"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'EmployeePhoto
        '
        Me.EmployeePhoto.DataPropertyName = "EmployeePhoto"
        Me.EmployeePhoto.HeaderText = "Employee Photo"
        Me.EmployeePhoto.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom
        Me.EmployeePhoto.Name = "EmployeePhoto"
        '
        'colUploadImage
        '
        Me.colUploadImage.HeaderText = "Upload Photo"
        Me.colUploadImage.Name = "colUploadImage"
        Me.colUploadImage.Text = ">>>"
        Me.colUploadImage.UseColumnTextForButtonValue = True
        Me.colUploadImage.Width = 70
        '
        'FrmEmployeeList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(970, 570)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.LoginNamesDataGridView)
        Me.Controls.Add(Me.LoginNamesBindingNavigator)
        Me.Name = "FrmEmployeeList"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Employee List"
        CType(Me.LoginNamesBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LoginNamesBindingNavigator.ResumeLayout(False)
        Me.LoginNamesBindingNavigator.PerformLayout()
        CType(Me.LoginNamesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginNamesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReportingToEmpListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SkillMatrixProjectListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents LoginNamesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LoginNamesTableAdapter As SigmaEms.DataSetMasterTableAdapters.LoginNamesTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents LoginNamesBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents LoginNamesBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents LoginNamesDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ReportingToEmpListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ReportingToEmpListTableAdapter As SigmaEms.DataSetMasterTableAdapters.ReportingToEmpListTableAdapter
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents SkillMatrixProjectListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SkillMatrixProjectListTableAdapter As SigmaEms.DataSetMasterTableAdapters.SkillMatrixProjectListTableAdapter
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents UserLoginName As DataGridViewTextBoxColumn
    Friend WithEvents UserName As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents EmployeePhoto As DataGridViewImageColumn
    Friend WithEvents colUploadImage As DataGridViewButtonColumn
End Class
