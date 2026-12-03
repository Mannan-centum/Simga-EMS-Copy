<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConcessionSerialNumberBlock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConcessionSerialNumberBlock))
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.TblConcessionSerialNumberBlockBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblConcessionSerialNumberBlockTableAdapter = New SigmaEms.DataSetMasterTableAdapters.TblConcessionSerialNumberBlockTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.TblConcessionSerialNumberBlockBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TblConcessionSerialNumberBlockBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblConcessionSerialNumberBlockDataGridView = New System.Windows.Forms.DataGridView()
        Me.CustomerSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlockStatus = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlockedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlockedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnblockedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnblockedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblConcessionSerialNumberBlockBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblConcessionSerialNumberBlockBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblConcessionSerialNumberBlockBindingNavigator.SuspendLayout()
        CType(Me.TblConcessionSerialNumberBlockDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblConcessionSerialNumberBlockBindingSource
        '
        Me.TblConcessionSerialNumberBlockBindingSource.DataMember = "TblConcessionSerialNumberBlock"
        Me.TblConcessionSerialNumberBlockBindingSource.DataSource = Me.DataSetMaster
        '
        'TblConcessionSerialNumberBlockTableAdapter
        '
        Me.TblConcessionSerialNumberBlockTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.TblBlockedSerialnosForPreBakeTableAdapter = Nothing
        Me.TableAdapterManager.TblConcessionSerialNumberBlockTableAdapter = Me.TblConcessionSerialNumberBlockTableAdapter
        Me.TableAdapterManager.TblProductConsumablesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TblConcessionSerialNumberBlockBindingNavigator
        '
        Me.TblConcessionSerialNumberBlockBindingNavigator.AddNewItem = Nothing
        Me.TblConcessionSerialNumberBlockBindingNavigator.BindingSource = Me.TblConcessionSerialNumberBlockBindingSource
        Me.TblConcessionSerialNumberBlockBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblConcessionSerialNumberBlockBindingNavigator.DeleteItem = Nothing
        Me.TblConcessionSerialNumberBlockBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.TblConcessionSerialNumberBlockBindingNavigatorSaveItem})
        Me.TblConcessionSerialNumberBlockBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblConcessionSerialNumberBlockBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblConcessionSerialNumberBlockBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblConcessionSerialNumberBlockBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblConcessionSerialNumberBlockBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblConcessionSerialNumberBlockBindingNavigator.Name = "TblConcessionSerialNumberBlockBindingNavigator"
        Me.TblConcessionSerialNumberBlockBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblConcessionSerialNumberBlockBindingNavigator.Size = New System.Drawing.Size(1081, 25)
        Me.TblConcessionSerialNumberBlockBindingNavigator.TabIndex = 0
        Me.TblConcessionSerialNumberBlockBindingNavigator.Text = "BindingNavigator1"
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
        'TblConcessionSerialNumberBlockBindingNavigatorSaveItem
        '
        Me.TblConcessionSerialNumberBlockBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblConcessionSerialNumberBlockBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblConcessionSerialNumberBlockBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblConcessionSerialNumberBlockBindingNavigatorSaveItem.Name = "TblConcessionSerialNumberBlockBindingNavigatorSaveItem"
        Me.TblConcessionSerialNumberBlockBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TblConcessionSerialNumberBlockBindingNavigatorSaveItem.Text = "Save Data"
        '
        'TblConcessionSerialNumberBlockDataGridView
        '
        Me.TblConcessionSerialNumberBlockDataGridView.AllowUserToDeleteRows = False
        Me.TblConcessionSerialNumberBlockDataGridView.AutoGenerateColumns = False
        Me.TblConcessionSerialNumberBlockDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.TblConcessionSerialNumberBlockDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblConcessionSerialNumberBlockDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CustomerSerialNumber, Me.SerialNumber, Me.DataGridViewTextBoxColumn3, Me.ProductCode, Me.DataGridViewTextBoxColumn4, Me.BlockStatus, Me.Remarks, Me.BlockedBy, Me.BlockedDate, Me.UnblockedBy, Me.UnblockedDate})
        Me.TblConcessionSerialNumberBlockDataGridView.DataSource = Me.TblConcessionSerialNumberBlockBindingSource
        Me.TblConcessionSerialNumberBlockDataGridView.Location = New System.Drawing.Point(12, 44)
        Me.TblConcessionSerialNumberBlockDataGridView.Name = "TblConcessionSerialNumberBlockDataGridView"
        Me.TblConcessionSerialNumberBlockDataGridView.Size = New System.Drawing.Size(1046, 541)
        Me.TblConcessionSerialNumberBlockDataGridView.TabIndex = 2
        '
        'CustomerSerialNumber
        '
        Me.CustomerSerialNumber.DataPropertyName = "CustomerSerialNumber"
        Me.CustomerSerialNumber.HeaderText = "Customer Serial Number"
        Me.CustomerSerialNumber.Name = "CustomerSerialNumber"
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Centum Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ConcessionNo"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Concession Number"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "ProductCode"
        Me.ProductCode.Name = "ProductCode"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'BlockStatus
        '
        Me.BlockStatus.DataPropertyName = "BlockStatus"
        Me.BlockStatus.HeaderText = "Block Status"
        Me.BlockStatus.Items.AddRange(New Object() {"BLOCK", "UNBLOCK"})
        Me.BlockStatus.Name = "BlockStatus"
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        '
        'BlockedBy
        '
        Me.BlockedBy.DataPropertyName = "BlockedBy"
        Me.BlockedBy.HeaderText = "BlockedBy"
        Me.BlockedBy.Name = "BlockedBy"
        Me.BlockedBy.ReadOnly = True
        '
        'BlockedDate
        '
        Me.BlockedDate.DataPropertyName = "BlockedDate"
        Me.BlockedDate.HeaderText = "BlockedDate"
        Me.BlockedDate.Name = "BlockedDate"
        Me.BlockedDate.ReadOnly = True
        '
        'UnblockedBy
        '
        Me.UnblockedBy.DataPropertyName = "UnblockedBy"
        Me.UnblockedBy.HeaderText = "UnblockedBy"
        Me.UnblockedBy.Name = "UnblockedBy"
        Me.UnblockedBy.ReadOnly = True
        '
        'UnblockedDate
        '
        Me.UnblockedDate.DataPropertyName = "UnblockedDate"
        Me.UnblockedDate.HeaderText = "UnblockedDate"
        Me.UnblockedDate.Name = "UnblockedDate"
        Me.UnblockedDate.ReadOnly = True
        '
        'FrmConcessionSerialNumberBlock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1081, 612)
        Me.Controls.Add(Me.TblConcessionSerialNumberBlockDataGridView)
        Me.Controls.Add(Me.TblConcessionSerialNumberBlockBindingNavigator)
        Me.Name = "FrmConcessionSerialNumberBlock"
        Me.Text = "Concession Serial Number Block"
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblConcessionSerialNumberBlockBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblConcessionSerialNumberBlockBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblConcessionSerialNumberBlockBindingNavigator.ResumeLayout(False)
        Me.TblConcessionSerialNumberBlockBindingNavigator.PerformLayout()
        CType(Me.TblConcessionSerialNumberBlockDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetMaster As DataSetMaster
    Friend WithEvents TblConcessionSerialNumberBlockBindingSource As BindingSource
    Friend WithEvents TblConcessionSerialNumberBlockTableAdapter As DataSetMasterTableAdapters.TblConcessionSerialNumberBlockTableAdapter
    Friend WithEvents TableAdapterManager As DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents TblConcessionSerialNumberBlockBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TblConcessionSerialNumberBlockBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblConcessionSerialNumberBlockDataGridView As DataGridView
    Friend WithEvents CustomerSerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents SerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents BlockStatus As DataGridViewComboBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
    Friend WithEvents BlockedBy As DataGridViewTextBoxColumn
    Friend WithEvents BlockedDate As DataGridViewTextBoxColumn
    Friend WithEvents UnblockedBy As DataGridViewTextBoxColumn
    Friend WithEvents UnblockedDate As DataGridViewTextBoxColumn
End Class
