<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmKitting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmKitting))
        Me.DataSetPlanning = New SigmaEms.DataSetPlanning()
        Me.KittingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KittingTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.KittingTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager()
        Me.KittingBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.KittingBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.KittingDataGridView = New System.Windows.Forms.DataGridView()
        Me.ProductListForKittingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductListForKittingTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ProductListForKittingTableAdapter()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.KitQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KittingStartTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KittingDoneBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KitStatus = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.KittingEndTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KitReceivedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KitReceivedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KitReceived = New System.Windows.Forms.DataGridViewButtonColumn()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KittingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KittingBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KittingBindingNavigator.SuspendLayout()
        CType(Me.KittingDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductListForKittingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetPlanning
        '
        Me.DataSetPlanning.DataSetName = "DataSetPlanning"
        Me.DataSetPlanning.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'KittingBindingSource
        '
        Me.KittingBindingSource.DataMember = "Kitting"
        Me.KittingBindingSource.DataSource = Me.DataSetPlanning
        '
        'KittingTableAdapter
        '
        Me.KittingTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.KittingTableAdapter = Me.KittingTableAdapter
        Me.TableAdapterManager.PackPlanTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsForPlanningTableAdapter = Nothing
        Me.TableAdapterManager.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'KittingBindingNavigator
        '
        Me.KittingBindingNavigator.AddNewItem = Nothing
        Me.KittingBindingNavigator.BindingSource = Me.KittingBindingSource
        Me.KittingBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.KittingBindingNavigator.DeleteItem = Nothing
        Me.KittingBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.KittingBindingNavigatorSaveItem})
        Me.KittingBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.KittingBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.KittingBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.KittingBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.KittingBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.KittingBindingNavigator.Name = "KittingBindingNavigator"
        Me.KittingBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.KittingBindingNavigator.Size = New System.Drawing.Size(1285, 25)
        Me.KittingBindingNavigator.TabIndex = 0
        Me.KittingBindingNavigator.Text = "BindingNavigator1"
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
        'KittingBindingNavigatorSaveItem
        '
        Me.KittingBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.KittingBindingNavigatorSaveItem.Image = CType(resources.GetObject("KittingBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.KittingBindingNavigatorSaveItem.Name = "KittingBindingNavigatorSaveItem"
        Me.KittingBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.KittingBindingNavigatorSaveItem.Text = "Save Data"
        '
        'KittingDataGridView
        '
        Me.KittingDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KittingDataGridView.AutoGenerateColumns = False
        Me.KittingDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KittingDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.KitQty, Me.KittingStartTime, Me.KittingDoneBy, Me.KitStatus, Me.KittingEndTime, Me.KitReceivedBy, Me.KitReceivedDate, Me.KitReceived})
        Me.KittingDataGridView.DataSource = Me.KittingBindingSource
        Me.KittingDataGridView.Location = New System.Drawing.Point(12, 37)
        Me.KittingDataGridView.Name = "KittingDataGridView"
        Me.KittingDataGridView.Size = New System.Drawing.Size(1261, 559)
        Me.KittingDataGridView.TabIndex = 1
        '
        'ProductListForKittingBindingSource
        '
        Me.ProductListForKittingBindingSource.DataMember = "ProductListForKitting"
        Me.ProductListForKittingBindingSource.DataSource = Me.DataSetPlanning
        '
        'ProductListForKittingTableAdapter
        '
        Me.ProductListForKittingTableAdapter.ClearBeforeFill = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "SmtLine"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Line"
        Me.DataGridViewTextBoxColumn2.Items.AddRange(New Object() {"LINE 1", "LINE 2", "LINE 3", "LINE 4", "LINE 5", "LINE 6"})
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn2.Width = 60
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Shift"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Shift"
        Me.DataGridViewTextBoxColumn3.Items.AddRange(New Object() {"FIRST SHIFT", "SECOND SHIFT", "THIRD SHIFT"})
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn3.Width = 70
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ProductCode"
        Me.DataGridViewTextBoxColumn4.DataSource = Me.ProductListForKittingBindingSource
        Me.DataGridViewTextBoxColumn4.DisplayMember = "Prd"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Product"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn4.ValueMember = "ProductCode"
        Me.DataGridViewTextBoxColumn4.Width = 300
        '
        'KitQty
        '
        Me.KitQty.DataPropertyName = "KitQty"
        Me.KitQty.HeaderText = "Kit Qty"
        Me.KitQty.Name = "KitQty"
        Me.KitQty.Width = 50
        '
        'KittingStartTime
        '
        Me.KittingStartTime.DataPropertyName = "KittingStartTime"
        Me.KittingStartTime.HeaderText = "Kitting Start Time"
        Me.KittingStartTime.Name = "KittingStartTime"
        Me.KittingStartTime.ReadOnly = True
        Me.KittingStartTime.Width = 120
        '
        'KittingDoneBy
        '
        Me.KittingDoneBy.DataPropertyName = "KittingDoneBy"
        Me.KittingDoneBy.HeaderText = "Kitting Done By"
        Me.KittingDoneBy.Name = "KittingDoneBy"
        Me.KittingDoneBy.ReadOnly = True
        '
        'KitStatus
        '
        Me.KitStatus.DataPropertyName = "KitStatus"
        Me.KitStatus.HeaderText = "Kit Status"
        Me.KitStatus.Items.AddRange(New Object() {"READY", "IN-PROGRESS", "DELAYED"})
        Me.KitStatus.Name = "KitStatus"
        Me.KitStatus.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.KitStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'KittingEndTime
        '
        Me.KittingEndTime.DataPropertyName = "KittingEndTime"
        Me.KittingEndTime.HeaderText = "Kitting End Time"
        Me.KittingEndTime.Name = "KittingEndTime"
        Me.KittingEndTime.ReadOnly = True
        Me.KittingEndTime.Width = 120
        '
        'KitReceivedBy
        '
        Me.KitReceivedBy.DataPropertyName = "KitReceivedBy"
        Me.KitReceivedBy.HeaderText = "Kit Received By"
        Me.KitReceivedBy.Name = "KitReceivedBy"
        Me.KitReceivedBy.ReadOnly = True
        '
        'KitReceivedDate
        '
        Me.KitReceivedDate.DataPropertyName = "KitReceivedDate"
        Me.KitReceivedDate.HeaderText = "Kit Received Date"
        Me.KitReceivedDate.Name = "KitReceivedDate"
        Me.KitReceivedDate.ReadOnly = True
        Me.KitReceivedDate.Width = 120
        '
        'KitReceived
        '
        Me.KitReceived.HeaderText = "Kit Received"
        Me.KitReceived.Name = "KitReceived"
        Me.KitReceived.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.KitReceived.Text = ">>>"
        Me.KitReceived.UseColumnTextForButtonValue = True
        Me.KitReceived.Width = 60
        '
        'FrmKitting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1285, 608)
        Me.Controls.Add(Me.KittingDataGridView)
        Me.Controls.Add(Me.KittingBindingNavigator)
        Me.Name = "FrmKitting"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Kitting"
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KittingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KittingBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KittingBindingNavigator.ResumeLayout(False)
        Me.KittingBindingNavigator.PerformLayout()
        CType(Me.KittingDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductListForKittingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPlanning As SigmaEms.DataSetPlanning
    Friend WithEvents KittingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents KittingTableAdapter As SigmaEms.DataSetPlanningTableAdapters.KittingTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager
    Friend WithEvents KittingBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents KittingBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents KittingDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ProductListForKittingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductListForKittingTableAdapter As SigmaEms.DataSetPlanningTableAdapters.ProductListForKittingTableAdapter
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents KitQty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KittingStartTime As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KittingDoneBy As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KitStatus As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents KittingEndTime As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KitReceivedBy As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KitReceivedDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents KitReceived As System.Windows.Forms.DataGridViewButtonColumn
End Class
