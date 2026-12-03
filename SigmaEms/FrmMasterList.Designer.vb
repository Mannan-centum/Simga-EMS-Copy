<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMasterList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMasterList))
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.MasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MasterListTableAdapter = New SigmaEms.DataSetMasterTableAdapters.MasterListTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.MasterListBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.MasterListBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.MasterListDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Technology = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RepairAction = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StageGroups = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SkillMatrixStages = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MasterListBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MasterListBindingNavigator.SuspendLayout()
        CType(Me.MasterListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MasterListBindingSource
        '
        Me.MasterListBindingSource.DataMember = "MasterList"
        Me.MasterListBindingSource.DataSource = Me.DataSetMaster
        '
        'MasterListTableAdapter
        '
        Me.MasterListTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager.MachinesTableAdapter = Nothing
        Me.TableAdapterManager.MasterListTableAdapter = Me.MasterListTableAdapter
        Me.TableAdapterManager.OperationActivityTableAdapter = Nothing
        Me.TableAdapterManager.OperationMasterListTableAdapter = Nothing
        Me.TableAdapterManager.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.ProductBomTableAdapter = Nothing
        Me.TableAdapterManager.ProductDateCodePatternsTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsTableAdapter = Nothing
        Me.TableAdapterManager.ProductTypeListTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsListTableAdapter = Nothing
        Me.TableAdapterManager.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager.StagesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'MasterListBindingNavigator
        '
        Me.MasterListBindingNavigator.AddNewItem = Nothing
        Me.MasterListBindingNavigator.BindingSource = Me.MasterListBindingSource
        Me.MasterListBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.MasterListBindingNavigator.DeleteItem = Nothing
        Me.MasterListBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.MasterListBindingNavigatorSaveItem})
        Me.MasterListBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.MasterListBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.MasterListBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.MasterListBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.MasterListBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.MasterListBindingNavigator.Name = "MasterListBindingNavigator"
        Me.MasterListBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.MasterListBindingNavigator.Size = New System.Drawing.Size(943, 25)
        Me.MasterListBindingNavigator.TabIndex = 0
        Me.MasterListBindingNavigator.Text = "BindingNavigator1"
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
        'MasterListBindingNavigatorSaveItem
        '
        Me.MasterListBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.MasterListBindingNavigatorSaveItem.Image = CType(resources.GetObject("MasterListBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.MasterListBindingNavigatorSaveItem.Name = "MasterListBindingNavigatorSaveItem"
        Me.MasterListBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.MasterListBindingNavigatorSaveItem.Text = "Save Data"
        '
        'MasterListDataGridView
        '
        Me.MasterListDataGridView.AutoGenerateColumns = False
        Me.MasterListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MasterListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.Technology, Me.RepairAction, Me.StageGroups, Me.SkillMatrixStages})
        Me.MasterListDataGridView.DataSource = Me.MasterListBindingSource
        Me.MasterListDataGridView.Location = New System.Drawing.Point(12, 45)
        Me.MasterListDataGridView.Name = "MasterListDataGridView"
        Me.MasterListDataGridView.Size = New System.Drawing.Size(919, 534)
        Me.MasterListDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "ProjectNames"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Project Names"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 150
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ProductTypes"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Product Types"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'Technology
        '
        Me.Technology.DataPropertyName = "Technology"
        Me.Technology.HeaderText = "Technology"
        Me.Technology.Name = "Technology"
        Me.Technology.Width = 200
        '
        'RepairAction
        '
        Me.RepairAction.DataPropertyName = "RepairAction"
        Me.RepairAction.HeaderText = "Repair Action"
        Me.RepairAction.Name = "RepairAction"
        '
        'StageGroups
        '
        Me.StageGroups.DataPropertyName = "StageGroups"
        Me.StageGroups.HeaderText = "Stage Groups"
        Me.StageGroups.Name = "StageGroups"
        '
        'SkillMatrixStages
        '
        Me.SkillMatrixStages.DataPropertyName = "SkillMatrixStages"
        Me.SkillMatrixStages.HeaderText = "Skill Matrix Stages"
        Me.SkillMatrixStages.Name = "SkillMatrixStages"
        Me.SkillMatrixStages.Width = 150
        '
        'FrmMasterList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(943, 591)
        Me.Controls.Add(Me.MasterListDataGridView)
        Me.Controls.Add(Me.MasterListBindingNavigator)
        Me.Name = "FrmMasterList"
        Me.Text = "Master List"
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MasterListBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MasterListBindingNavigator.ResumeLayout(False)
        Me.MasterListBindingNavigator.PerformLayout()
        CType(Me.MasterListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents MasterListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MasterListTableAdapter As SigmaEms.DataSetMasterTableAdapters.MasterListTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents MasterListBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents MasterListBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents MasterListDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Technology As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RepairAction As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents StageGroups As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SkillMatrixStages As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
