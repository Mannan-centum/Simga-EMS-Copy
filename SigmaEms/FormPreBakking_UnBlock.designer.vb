<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPreBakking_UnBlock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormPreBakking_UnBlock))
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.TblBlockedSerialnosForPreBakeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblBlockedSerialnosForPreBakeTableAdapter = New SigmaEms.DataSetMasterTableAdapters.TblBlockedSerialnosForPreBakeTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.TblBlockedSerialnosForPreBakeBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblBlockedSerialnosForPreBakeDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TxtFilter = New System.Windows.Forms.TextBox()
        Me.Lblfiltter = New System.Windows.Forms.Label()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblBlockedSerialnosForPreBakeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblBlockedSerialnosForPreBakeBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.SuspendLayout()
        CType(Me.TblBlockedSerialnosForPreBakeDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblBlockedSerialnosForPreBakeBindingSource
        '
        Me.TblBlockedSerialnosForPreBakeBindingSource.DataMember = "TblBlockedSerialnosForPreBake"
        Me.TblBlockedSerialnosForPreBakeBindingSource.DataSource = Me.DataSetMaster
        '
        'TblBlockedSerialnosForPreBakeTableAdapter
        '
        Me.TblBlockedSerialnosForPreBakeTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.TblBlockedSerialnosForPreBakeTableAdapter = Me.TblBlockedSerialnosForPreBakeTableAdapter
        Me.TableAdapterManager.TblProductConsumablesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TblBlockedSerialnosForPreBakeBindingNavigator
        '
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.AddNewItem = Nothing
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.BindingSource = Me.TblBlockedSerialnosForPreBakeBindingSource
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.DeleteItem = Nothing
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem})
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.Name = "TblBlockedSerialnosForPreBakeBindingNavigator"
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.Size = New System.Drawing.Size(762, 25)
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.TabIndex = 0
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.Text = "BindingNavigator1"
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
        'TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem
        '
        Me.TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem.Name = "TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem"
        Me.TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem.Text = "Save Data"
        '
        'TblBlockedSerialnosForPreBakeDataGridView
        '
        Me.TblBlockedSerialnosForPreBakeDataGridView.AllowUserToAddRows = False
        Me.TblBlockedSerialnosForPreBakeDataGridView.AllowUserToDeleteRows = False
        Me.TblBlockedSerialnosForPreBakeDataGridView.AutoGenerateColumns = False
        Me.TblBlockedSerialnosForPreBakeDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblBlockedSerialnosForPreBakeDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7})
        Me.TblBlockedSerialnosForPreBakeDataGridView.DataSource = Me.TblBlockedSerialnosForPreBakeBindingSource
        Me.TblBlockedSerialnosForPreBakeDataGridView.Location = New System.Drawing.Point(12, 81)
        Me.TblBlockedSerialnosForPreBakeDataGridView.Name = "TblBlockedSerialnosForPreBakeDataGridView"
        Me.TblBlockedSerialnosForPreBakeDataGridView.Size = New System.Drawing.Size(743, 409)
        Me.TblBlockedSerialnosForPreBakeDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "SerialNumber"
        Me.DataGridViewTextBoxColumn2.HeaderText = "SerialNumber"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Operator"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Operator"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "BlockedDate"
        Me.DataGridViewTextBoxColumn5.HeaderText = "BlockedDate"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "Unblockeddate"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Unblockeddate"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "Status"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Status"
        Me.DataGridViewTextBoxColumn7.Items.AddRange(New Object() {"Blocked", "UnBlocked"})
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'TxtFilter
        '
        Me.TxtFilter.Location = New System.Drawing.Point(15, 53)
        Me.TxtFilter.Name = "TxtFilter"
        Me.TxtFilter.Size = New System.Drawing.Size(295, 20)
        Me.TxtFilter.TabIndex = 2
        '
        'Lblfiltter
        '
        Me.Lblfiltter.AutoSize = True
        Me.Lblfiltter.BackColor = System.Drawing.SystemColors.Info
        Me.Lblfiltter.Location = New System.Drawing.Point(330, 56)
        Me.Lblfiltter.Name = "Lblfiltter"
        Me.Lblfiltter.Size = New System.Drawing.Size(38, 13)
        Me.Lblfiltter.TabIndex = 3
        Me.Lblfiltter.Text = "Filter  :"
        '
        'FormPreBakking_UnBlock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(762, 502)
        Me.Controls.Add(Me.Lblfiltter)
        Me.Controls.Add(Me.TxtFilter)
        Me.Controls.Add(Me.TblBlockedSerialnosForPreBakeDataGridView)
        Me.Controls.Add(Me.TblBlockedSerialnosForPreBakeBindingNavigator)
        Me.Name = "FormPreBakking_UnBlock"
        Me.Text = "PreBakking_UnBlock"
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblBlockedSerialnosForPreBakeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblBlockedSerialnosForPreBakeBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.ResumeLayout(False)
        Me.TblBlockedSerialnosForPreBakeBindingNavigator.PerformLayout()
        CType(Me.TblBlockedSerialnosForPreBakeDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetMaster As DataSetMaster
    Friend WithEvents TblBlockedSerialnosForPreBakeBindingSource As BindingSource
    Friend WithEvents TblBlockedSerialnosForPreBakeTableAdapter As DataSetMasterTableAdapters.TblBlockedSerialnosForPreBakeTableAdapter
    Friend WithEvents TableAdapterManager As DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents TblBlockedSerialnosForPreBakeBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TblBlockedSerialnosForPreBakeBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblBlockedSerialnosForPreBakeDataGridView As DataGridView
    Friend WithEvents TxtFilter As TextBox
    Friend WithEvents Lblfiltter As Label
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewComboBoxColumn
End Class
