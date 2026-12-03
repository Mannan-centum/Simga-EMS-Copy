<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmFGAgeingTracker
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFGAgeingTracker))
        Me.FG_Ageing_TrackerBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.FG_Ageing_TrackerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetFGAgeingTracker = New SigmaEms.DataSetFGAgeingTracker()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.FG_Ageing_TrackerBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.cbxDateList = New System.Windows.Forms.ComboBox()
        Me.InventoryDateListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FG_Ageing_TrackerDataGridView = New System.Windows.Forms.DataGridView()
        Me.FG_Ageing_TrackerTableAdapter = New SigmaEms.DataSetFGAgeingTrackerTableAdapters.FG_Ageing_TrackerTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetFGAgeingTrackerTableAdapters.TableAdapterManager()
        Me.InventoryDateListTableAdapter = New SigmaEms.DataSetFGAgeingTrackerTableAdapters.InventoryDateListTableAdapter()
        Me.lblInventoryList = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblTextFilter = New System.Windows.Forms.Label()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.FG_Ageing_TrackerBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FG_Ageing_TrackerBindingNavigator.SuspendLayout()
        CType(Me.FG_Ageing_TrackerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetFGAgeingTracker, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.InventoryDateListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FG_Ageing_TrackerDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FG_Ageing_TrackerBindingNavigator
        '
        Me.FG_Ageing_TrackerBindingNavigator.AddNewItem = Nothing
        Me.FG_Ageing_TrackerBindingNavigator.BindingSource = Me.FG_Ageing_TrackerBindingSource
        Me.FG_Ageing_TrackerBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.FG_Ageing_TrackerBindingNavigator.DeleteItem = Nothing
        Me.FG_Ageing_TrackerBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.FG_Ageing_TrackerBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.FG_Ageing_TrackerBindingNavigatorSaveItem})
        Me.FG_Ageing_TrackerBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.FG_Ageing_TrackerBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.FG_Ageing_TrackerBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.FG_Ageing_TrackerBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.FG_Ageing_TrackerBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.FG_Ageing_TrackerBindingNavigator.Name = "FG_Ageing_TrackerBindingNavigator"
        Me.FG_Ageing_TrackerBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.FG_Ageing_TrackerBindingNavigator.Size = New System.Drawing.Size(1633, 31)
        Me.FG_Ageing_TrackerBindingNavigator.TabIndex = 0
        Me.FG_Ageing_TrackerBindingNavigator.Text = "BindingNavigator1"
        '
        'FG_Ageing_TrackerBindingSource
        '
        Me.FG_Ageing_TrackerBindingSource.DataMember = "FG_Ageing_Tracker"
        Me.FG_Ageing_TrackerBindingSource.DataSource = Me.DataSetFGAgeingTracker
        '
        'DataSetFGAgeingTracker
        '
        Me.DataSetFGAgeingTracker.DataSetName = "DataSetFGAgeingTracker"
        Me.DataSetFGAgeingTracker.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(54, 28)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 31)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'FG_Ageing_TrackerBindingNavigatorSaveItem
        '
        Me.FG_Ageing_TrackerBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.FG_Ageing_TrackerBindingNavigatorSaveItem.Image = CType(resources.GetObject("FG_Ageing_TrackerBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.FG_Ageing_TrackerBindingNavigatorSaveItem.Name = "FG_Ageing_TrackerBindingNavigatorSaveItem"
        Me.FG_Ageing_TrackerBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.FG_Ageing_TrackerBindingNavigatorSaveItem.Text = "Save Data"
        '
        'cbxDateList
        '
        Me.cbxDateList.DataSource = Me.InventoryDateListBindingSource
        Me.cbxDateList.DisplayMember = "InventoryDate"
        Me.cbxDateList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxDateList.FormattingEnabled = True
        Me.cbxDateList.Location = New System.Drawing.Point(202, 57)
        Me.cbxDateList.Name = "cbxDateList"
        Me.cbxDateList.Size = New System.Drawing.Size(174, 28)
        Me.cbxDateList.TabIndex = 2
        Me.cbxDateList.ValueMember = "InventoryDate"
        '
        'InventoryDateListBindingSource
        '
        Me.InventoryDateListBindingSource.DataMember = "InventoryDateList"
        Me.InventoryDateListBindingSource.DataSource = Me.DataSetFGAgeingTracker
        '
        'FG_Ageing_TrackerDataGridView
        '
        Me.FG_Ageing_TrackerDataGridView.AllowUserToAddRows = False
        Me.FG_Ageing_TrackerDataGridView.AllowUserToDeleteRows = False
        Me.FG_Ageing_TrackerDataGridView.AutoGenerateColumns = False
        Me.FG_Ageing_TrackerDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.FG_Ageing_TrackerDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.UpdatedBy, Me.UpdatedDate})
        Me.FG_Ageing_TrackerDataGridView.DataSource = Me.FG_Ageing_TrackerBindingSource
        Me.FG_Ageing_TrackerDataGridView.Location = New System.Drawing.Point(12, 108)
        Me.FG_Ageing_TrackerDataGridView.Name = "FG_Ageing_TrackerDataGridView"
        Me.FG_Ageing_TrackerDataGridView.RowTemplate.Height = 28
        Me.FG_Ageing_TrackerDataGridView.Size = New System.Drawing.Size(1601, 723)
        Me.FG_Ageing_TrackerDataGridView.TabIndex = 1
        '
        'FG_Ageing_TrackerTableAdapter
        '
        Me.FG_Ageing_TrackerTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.FG_Ageing_TrackerTableAdapter = Me.FG_Ageing_TrackerTableAdapter
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetFGAgeingTrackerTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'InventoryDateListTableAdapter
        '
        Me.InventoryDateListTableAdapter.ClearBeforeFill = True
        '
        'lblInventoryList
        '
        Me.lblInventoryList.AutoSize = True
        Me.lblInventoryList.Location = New System.Drawing.Point(12, 60)
        Me.lblInventoryList.Name = "lblInventoryList"
        Me.lblInventoryList.Size = New System.Drawing.Size(184, 20)
        Me.lblInventoryList.TabIndex = 3
        Me.lblInventoryList.Text = "Filter by Inventory Date : "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(402, 60)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 20)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "And"
        '
        'lblTextFilter
        '
        Me.lblTextFilter.AutoSize = True
        Me.lblTextFilter.ForeColor = System.Drawing.Color.Red
        Me.lblTextFilter.Location = New System.Drawing.Point(446, 60)
        Me.lblTextFilter.Name = "lblTextFilter"
        Me.lblTextFilter.Size = New System.Drawing.Size(0, 20)
        Me.lblTextFilter.TabIndex = 5
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(601, 54)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(238, 26)
        Me.txtFilter.TabIndex = 6
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "InventoryDate"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Inventory Date"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ItemCode"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Item Code"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ItemDescription"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Item Description"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "LotNumber"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Lot Number"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ReceiptDate"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Receipt Date"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "AgeingDays"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Ageing Days"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "InventoryQty"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Inventory Qty"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "MAUCValue"
        Me.DataGridViewTextBoxColumn9.HeaderText = "MAUC Value"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "InventoryValueINR"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Inventory Value INR"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Remarks"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Remarks"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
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
        '
        'FrmFGAgeingTracker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1633, 891)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.lblTextFilter)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblInventoryList)
        Me.Controls.Add(Me.cbxDateList)
        Me.Controls.Add(Me.FG_Ageing_TrackerDataGridView)
        Me.Controls.Add(Me.FG_Ageing_TrackerBindingNavigator)
        Me.Name = "FrmFGAgeingTracker"
        Me.Text = "FrmFGAgeingTracker"
        CType(Me.FG_Ageing_TrackerBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FG_Ageing_TrackerBindingNavigator.ResumeLayout(False)
        Me.FG_Ageing_TrackerBindingNavigator.PerformLayout()
        CType(Me.FG_Ageing_TrackerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetFGAgeingTracker, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.InventoryDateListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FG_Ageing_TrackerDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetFGAgeingTracker As DataSetFGAgeingTracker
    Friend WithEvents FG_Ageing_TrackerBindingSource As BindingSource
    Friend WithEvents FG_Ageing_TrackerTableAdapter As DataSetFGAgeingTrackerTableAdapters.FG_Ageing_TrackerTableAdapter
    Friend WithEvents TableAdapterManager As DataSetFGAgeingTrackerTableAdapters.TableAdapterManager
    Friend WithEvents FG_Ageing_TrackerBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents FG_Ageing_TrackerBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents cbxDateList As ComboBox
    Friend WithEvents FG_Ageing_TrackerDataGridView As DataGridView
    Friend WithEvents InventoryDateListBindingSource As BindingSource
    Friend WithEvents InventoryDateListTableAdapter As DataSetFGAgeingTrackerTableAdapters.InventoryDateListTableAdapter
    Friend WithEvents lblInventoryList As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTextFilter As Label
    Friend WithEvents txtFilter As TextBox
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedBy As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDate As DataGridViewTextBoxColumn
End Class
