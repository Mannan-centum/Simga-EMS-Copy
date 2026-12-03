<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TOFTracker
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TOFTracker))
        Me.DataSetPlanning = New SigmaEms.DataSetPlanning()
        Me.TOFTrackerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TOFTrackerTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.TOFTrackerTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager()
        Me.TOFTrackerBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TOFTrackerBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TOFTrackerDataGridView = New System.Windows.Forms.DataGridView()
        Me.HScrollBar1 = New System.Windows.Forms.HScrollBar()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ABB_IdentNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ABBDeviceType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Qty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SigmaApproveddate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CentumSerial = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Productionstatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductionClosedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SigmaAutoeditifclosed = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CreatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Refresh = New System.Windows.Forms.DataGridViewButtonColumn()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TOFTrackerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TOFTrackerBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TOFTrackerBindingNavigator.SuspendLayout()
        CType(Me.TOFTrackerDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetPlanning
        '
        Me.DataSetPlanning.DataSetName = "DataSetPlanning"
        Me.DataSetPlanning.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TOFTrackerBindingSource
        '
        Me.TOFTrackerBindingSource.DataMember = "TOFTracker"
        Me.TOFTrackerBindingSource.DataSource = Me.DataSetPlanning
        '
        'TOFTrackerTableAdapter
        '
        Me.TOFTrackerTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.KittingTableAdapter = Nothing
        Me.TableAdapterManager.PackPlanTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsForPlanningTableAdapter = Nothing
        Me.TableAdapterManager.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseKPITableAdapter = Nothing
        Me.TableAdapterManager.TOFTrackerTableAdapter = Me.TOFTrackerTableAdapter
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TOFTrackerBindingNavigator
        '
        Me.TOFTrackerBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TOFTrackerBindingNavigator.BindingSource = Me.TOFTrackerBindingSource
        Me.TOFTrackerBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TOFTrackerBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TOFTrackerBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TOFTrackerBindingNavigatorSaveItem})
        Me.TOFTrackerBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TOFTrackerBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TOFTrackerBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TOFTrackerBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TOFTrackerBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TOFTrackerBindingNavigator.Name = "TOFTrackerBindingNavigator"
        Me.TOFTrackerBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TOFTrackerBindingNavigator.Size = New System.Drawing.Size(1370, 25)
        Me.TOFTrackerBindingNavigator.TabIndex = 0
        Me.TOFTrackerBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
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
        'TOFTrackerBindingNavigatorSaveItem
        '
        Me.TOFTrackerBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TOFTrackerBindingNavigatorSaveItem.Image = CType(resources.GetObject("TOFTrackerBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TOFTrackerBindingNavigatorSaveItem.Name = "TOFTrackerBindingNavigatorSaveItem"
        Me.TOFTrackerBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TOFTrackerBindingNavigatorSaveItem.Text = "Save Data"
        '
        'TOFTrackerDataGridView
        '
        Me.TOFTrackerDataGridView.AutoGenerateColumns = False
        Me.TOFTrackerDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.TOFTrackerDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TOFTrackerDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.ABB_IdentNo, Me.SerialNo, Me.ABBDeviceType, Me.DataGridViewTextBoxColumn10, Me.Qty, Me.DataGridViewTextBoxColumn12, Me.SigmaApproveddate, Me.CentumSerial, Me.Productionstatus, Me.ProductionClosedDate, Me.SigmaAutoeditifclosed, Me.DataGridViewTextBoxColumn18, Me.CreatedBy, Me.Refresh})
        Me.TOFTrackerDataGridView.DataSource = Me.TOFTrackerBindingSource
        Me.TOFTrackerDataGridView.Location = New System.Drawing.Point(12, 45)
        Me.TOFTrackerDataGridView.Name = "TOFTrackerDataGridView"
        Me.TOFTrackerDataGridView.Size = New System.Drawing.Size(1346, 607)
        Me.TOFTrackerDataGridView.TabIndex = 1
        '
        'HScrollBar1
        '
        Me.HScrollBar1.Location = New System.Drawing.Point(0, 649)
        Me.HScrollBar1.Name = "HScrollBar1"
        Me.HScrollBar1.Size = New System.Drawing.Size(1300, 19)
        Me.HScrollBar1.TabIndex = 2
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "TOFID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "TOFID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "HitachiPO"
        Me.DataGridViewTextBoxColumn2.HeaderText = "HitachiPO"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "PODate"
        Me.DataGridViewTextBoxColumn3.HeaderText = "PODate"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Deliverydate"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Deliverydate"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "Order"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Order"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "HitachiCustomerPO"
        Me.DataGridViewTextBoxColumn6.HeaderText = "HitachiCustomerPO"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'ABB_IdentNo
        '
        Me.ABB_IdentNo.DataPropertyName = "ABB_IdentNo"
        Me.ABB_IdentNo.HeaderText = "ABB_IdentNo"
        Me.ABB_IdentNo.Name = "ABB_IdentNo"
        '
        'SerialNo
        '
        Me.SerialNo.DataPropertyName = "SerialNo"
        Me.SerialNo.HeaderText = "SerialNo"
        Me.SerialNo.Name = "SerialNo"
        '
        'ABBDeviceType
        '
        Me.ABBDeviceType.DataPropertyName = "ABBDeviceType"
        Me.ABBDeviceType.HeaderText = "ABBDeviceType"
        Me.ABBDeviceType.Name = "ABBDeviceType"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "OrderPosition"
        Me.DataGridViewTextBoxColumn10.HeaderText = "OrderPosition"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'Qty
        '
        Me.Qty.DataPropertyName = "Qty"
        Me.Qty.HeaderText = "Qty"
        Me.Qty.Name = "Qty"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "BOMloaded"
        Me.DataGridViewTextBoxColumn12.HeaderText = "BOMloaded"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'SigmaApproveddate
        '
        Me.SigmaApproveddate.DataPropertyName = "SigmaApproveddate"
        Me.SigmaApproveddate.HeaderText = "SigmaApproveddate"
        Me.SigmaApproveddate.Name = "SigmaApproveddate"
        Me.SigmaApproveddate.ReadOnly = True
        '
        'CentumSerial
        '
        Me.CentumSerial.DataPropertyName = "CentumSerial"
        Me.CentumSerial.HeaderText = "CentumSerial"
        Me.CentumSerial.Name = "CentumSerial"
        Me.CentumSerial.ReadOnly = True
        '
        'Productionstatus
        '
        Me.Productionstatus.DataPropertyName = "Productionstatus"
        Me.Productionstatus.HeaderText = "Productionstatus"
        Me.Productionstatus.Name = "Productionstatus"
        Me.Productionstatus.ReadOnly = True
        '
        'ProductionClosedDate
        '
        Me.ProductionClosedDate.DataPropertyName = "ProductionClosedDate"
        Me.ProductionClosedDate.HeaderText = "ProductionClosedDate"
        Me.ProductionClosedDate.Name = "ProductionClosedDate"
        Me.ProductionClosedDate.ReadOnly = True
        '
        'SigmaAutoeditifclosed
        '
        Me.SigmaAutoeditifclosed.DataPropertyName = "SigmaAutoeditifclosed"
        Me.SigmaAutoeditifclosed.HeaderText = "SigmaAutoeditifclosed"
        Me.SigmaAutoeditifclosed.Name = "SigmaAutoeditifclosed"
        Me.SigmaAutoeditifclosed.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "Remarks"
        Me.DataGridViewTextBoxColumn18.HeaderText = "Remarks"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        '
        'CreatedBy
        '
        Me.CreatedBy.DataPropertyName = "CreatedBy"
        Me.CreatedBy.HeaderText = "CreatedBy"
        Me.CreatedBy.Name = "CreatedBy"
        Me.CreatedBy.ReadOnly = True
        '
        'Refresh
        '
        Me.Refresh.HeaderText = "Refresh"
        Me.Refresh.Name = "Refresh"
        Me.Refresh.ReadOnly = True
        Me.Refresh.Text = "Refresh"
        Me.Refresh.ToolTipText = "Refresh"
        Me.Refresh.UseColumnTextForButtonValue = True
        '
        'TOFTracker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1370, 664)
        Me.Controls.Add(Me.HScrollBar1)
        Me.Controls.Add(Me.TOFTrackerDataGridView)
        Me.Controls.Add(Me.TOFTrackerBindingNavigator)
        Me.Name = "TOFTracker"
        Me.Text = "TOFTracker"
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TOFTrackerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TOFTrackerBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TOFTrackerBindingNavigator.ResumeLayout(False)
        Me.TOFTrackerBindingNavigator.PerformLayout()
        CType(Me.TOFTrackerDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPlanning As DataSetPlanning
    Friend WithEvents TOFTrackerBindingSource As BindingSource
    Friend WithEvents TOFTrackerTableAdapter As DataSetPlanningTableAdapters.TOFTrackerTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPlanningTableAdapters.TableAdapterManager
    Friend WithEvents TOFTrackerBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TOFTrackerBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TOFTrackerDataGridView As DataGridView
    Friend WithEvents HScrollBar1 As HScrollBar
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents ABB_IdentNo As DataGridViewTextBoxColumn
    Friend WithEvents SerialNo As DataGridViewTextBoxColumn
    Friend WithEvents ABBDeviceType As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents Qty As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents SigmaApproveddate As DataGridViewTextBoxColumn
    Friend WithEvents CentumSerial As DataGridViewTextBoxColumn
    Friend WithEvents Productionstatus As DataGridViewTextBoxColumn
    Friend WithEvents ProductionClosedDate As DataGridViewTextBoxColumn
    Friend WithEvents SigmaAutoeditifclosed As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents CreatedBy As DataGridViewTextBoxColumn
    Friend Shadows Refresh As DataGridViewButtonColumn
End Class
