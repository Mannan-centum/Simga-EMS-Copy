<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFeeders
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFeeders))
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.FeedersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FeedersTableAdapter = New SigmaEms.DataSetMasterTableAdapters.FeedersTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.FeedersBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.FeedersBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.FeedersDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProblemDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProblemDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProblemReportedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RepairAction = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RepairedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RepairedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FeedersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FeedersBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FeedersBindingNavigator.SuspendLayout()
        CType(Me.FeedersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FeedersBindingSource
        '
        Me.FeedersBindingSource.DataMember = "Feeders"
        Me.FeedersBindingSource.DataSource = Me.DataSetMaster
        '
        'FeedersTableAdapter
        '
        Me.FeedersTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.FeedersTableAdapter = Me.FeedersTableAdapter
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
        Me.TableAdapterManager.SkillLevelsTableAdapter = Nothing
        Me.TableAdapterManager.SkillMatrixProjectListTableAdapter = Nothing
        Me.TableAdapterManager.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager.StagesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'FeedersBindingNavigator
        '
        Me.FeedersBindingNavigator.AddNewItem = Nothing
        Me.FeedersBindingNavigator.BindingSource = Me.FeedersBindingSource
        Me.FeedersBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.FeedersBindingNavigator.DeleteItem = Nothing
        Me.FeedersBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.FeedersBindingNavigatorSaveItem})
        Me.FeedersBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.FeedersBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.FeedersBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.FeedersBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.FeedersBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.FeedersBindingNavigator.Name = "FeedersBindingNavigator"
        Me.FeedersBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.FeedersBindingNavigator.Size = New System.Drawing.Size(1126, 25)
        Me.FeedersBindingNavigator.TabIndex = 0
        Me.FeedersBindingNavigator.Text = "BindingNavigator1"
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
        'FeedersBindingNavigatorSaveItem
        '
        Me.FeedersBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.FeedersBindingNavigatorSaveItem.Image = CType(resources.GetObject("FeedersBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.FeedersBindingNavigatorSaveItem.Name = "FeedersBindingNavigatorSaveItem"
        Me.FeedersBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.FeedersBindingNavigatorSaveItem.Text = "Save Data"
        '
        'FeedersDataGridView
        '
        Me.FeedersDataGridView.AllowUserToDeleteRows = False
        Me.FeedersDataGridView.AutoGenerateColumns = False
        Me.FeedersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.FeedersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.ProblemDescription, Me.ProblemDate, Me.ProblemReportedBy, Me.RepairAction, Me.RepairedDate, Me.RepairedBy})
        Me.FeedersDataGridView.DataSource = Me.FeedersBindingSource
        Me.FeedersDataGridView.Location = New System.Drawing.Point(12, 41)
        Me.FeedersDataGridView.Name = "FeedersDataGridView"
        Me.FeedersDataGridView.Size = New System.Drawing.Size(1102, 527)
        Me.FeedersDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "FeederSerialNo"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Feeder Serial No."
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "WidthXPitch"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Width X Pitch"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 70
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "FeederType"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Feeder Type"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 70
        '
        'ProblemDescription
        '
        Me.ProblemDescription.DataPropertyName = "ProblemDescription"
        Me.ProblemDescription.HeaderText = "Problem Description"
        Me.ProblemDescription.Name = "ProblemDescription"
        Me.ProblemDescription.Width = 200
        '
        'ProblemDate
        '
        Me.ProblemDate.DataPropertyName = "ProblemDate"
        Me.ProblemDate.HeaderText = "Problem Date"
        Me.ProblemDate.Name = "ProblemDate"
        Me.ProblemDate.ReadOnly = True
        Me.ProblemDate.Width = 130
        '
        'ProblemReportedBy
        '
        Me.ProblemReportedBy.DataPropertyName = "ProblemReportedBy"
        Me.ProblemReportedBy.HeaderText = "Problem Reported By"
        Me.ProblemReportedBy.Name = "ProblemReportedBy"
        Me.ProblemReportedBy.ReadOnly = True
        Me.ProblemReportedBy.Width = 70
        '
        'RepairAction
        '
        Me.RepairAction.DataPropertyName = "RepairAction"
        Me.RepairAction.HeaderText = "Repair Action"
        Me.RepairAction.Name = "RepairAction"
        Me.RepairAction.Width = 200
        '
        'RepairedDate
        '
        Me.RepairedDate.DataPropertyName = "RepairedDate"
        Me.RepairedDate.HeaderText = "Repaired Date"
        Me.RepairedDate.Name = "RepairedDate"
        Me.RepairedDate.ReadOnly = True
        Me.RepairedDate.Width = 130
        '
        'RepairedBy
        '
        Me.RepairedBy.DataPropertyName = "RepairedBy"
        Me.RepairedBy.HeaderText = "Repaired By"
        Me.RepairedBy.Name = "RepairedBy"
        Me.RepairedBy.ReadOnly = True
        Me.RepairedBy.Width = 70
        '
        'FrmFeeders
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1126, 580)
        Me.Controls.Add(Me.FeedersDataGridView)
        Me.Controls.Add(Me.FeedersBindingNavigator)
        Me.Name = "FrmFeeders"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Feeders"
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FeedersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FeedersBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FeedersBindingNavigator.ResumeLayout(False)
        Me.FeedersBindingNavigator.PerformLayout()
        CType(Me.FeedersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents FeedersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FeedersTableAdapter As SigmaEms.DataSetMasterTableAdapters.FeedersTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents FeedersBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents FeedersBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents FeedersDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProblemDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProblemDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProblemReportedBy As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RepairAction As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RepairedDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RepairedBy As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
