<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPpRunMSLComponent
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPpRunMSLComponent))
        Me.PP_Run_MSL_TrackingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_Run_MSL_TrackingBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.PP_Run_MSL_TrackingBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PP_Run_MSL_TrackingDataGridView = New System.Windows.Forms.DataGridView()
        Me.PP_Run_MSL_TrackingBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPp1 = New SigmaEms.DataSetPp()
        Me.PP_Run_MSL_TrackingTableAdapter1 = New SigmaEms.DataSetPpTableAdapters.PP_Run_MSL_TrackingTableAdapter()
        Me.TableAdapterManager1 = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumberw = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TraceabilityNbw = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SetNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PartNbw = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyPerBoard = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShelfLifew = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TotalHoursw = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GRNNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LOTCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MPNw = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoadedQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OpenOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OpenDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ClosedOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ClosedDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.PP_Run_MSL_TrackingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_Run_MSL_TrackingBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PP_Run_MSL_TrackingBindingNavigator.SuspendLayout()
        CType(Me.PP_Run_MSL_TrackingDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_Run_MSL_TrackingBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPp1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PP_Run_MSL_TrackingBindingSource
        '
        Me.PP_Run_MSL_TrackingBindingSource.DataMember = "PP_Run_MSL_Tracking"
        '
        'PP_Run_MSL_TrackingBindingNavigator
        '
        Me.PP_Run_MSL_TrackingBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.PP_Run_MSL_TrackingBindingNavigator.BindingSource = Me.PP_Run_MSL_TrackingBindingSource
        Me.PP_Run_MSL_TrackingBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.PP_Run_MSL_TrackingBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.PP_Run_MSL_TrackingBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.PP_Run_MSL_TrackingBindingNavigatorSaveItem})
        Me.PP_Run_MSL_TrackingBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.PP_Run_MSL_TrackingBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.PP_Run_MSL_TrackingBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.PP_Run_MSL_TrackingBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.PP_Run_MSL_TrackingBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.PP_Run_MSL_TrackingBindingNavigator.Name = "PP_Run_MSL_TrackingBindingNavigator"
        Me.PP_Run_MSL_TrackingBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.PP_Run_MSL_TrackingBindingNavigator.Size = New System.Drawing.Size(1256, 25)
        Me.PP_Run_MSL_TrackingBindingNavigator.TabIndex = 0
        Me.PP_Run_MSL_TrackingBindingNavigator.Text = "BindingNavigator1"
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
        'PP_Run_MSL_TrackingBindingNavigatorSaveItem
        '
        Me.PP_Run_MSL_TrackingBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PP_Run_MSL_TrackingBindingNavigatorSaveItem.Image = CType(resources.GetObject("PP_Run_MSL_TrackingBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.PP_Run_MSL_TrackingBindingNavigatorSaveItem.Name = "PP_Run_MSL_TrackingBindingNavigatorSaveItem"
        Me.PP_Run_MSL_TrackingBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.PP_Run_MSL_TrackingBindingNavigatorSaveItem.Text = "Save Data"
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(251, 58)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.Size = New System.Drawing.Size(416, 20)
        Me.txtScanStr.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 59)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(232, 17)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Scan the Component Part Number :"
        '
        'PP_Run_MSL_TrackingDataGridView
        '
        Me.PP_Run_MSL_TrackingDataGridView.AllowUserToAddRows = False
        Me.PP_Run_MSL_TrackingDataGridView.AllowUserToDeleteRows = False
        Me.PP_Run_MSL_TrackingDataGridView.AutoGenerateColumns = False
        Me.PP_Run_MSL_TrackingDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_Run_MSL_TrackingDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.WorkOrderNumberw, Me.TraceabilityNbw, Me.SetNo, Me.PartNbw, Me.QtyPerBoard, Me.ShelfLifew, Me.TotalHoursw, Me.GRNNumber, Me.LOTCode, Me.MPNw, Me.LoadedQty, Me.OpenOperator, Me.OpenDateTime, Me.ClosedOperator, Me.ClosedDateTime, Me.Remarks})
        Me.PP_Run_MSL_TrackingDataGridView.DataSource = Me.PP_Run_MSL_TrackingBindingSource1
        Me.PP_Run_MSL_TrackingDataGridView.Location = New System.Drawing.Point(16, 102)
        Me.PP_Run_MSL_TrackingDataGridView.Name = "PP_Run_MSL_TrackingDataGridView"
        Me.PP_Run_MSL_TrackingDataGridView.Size = New System.Drawing.Size(1217, 161)
        Me.PP_Run_MSL_TrackingDataGridView.TabIndex = 5
        '
        'PP_Run_MSL_TrackingBindingSource1
        '
        Me.PP_Run_MSL_TrackingBindingSource1.DataMember = "PP_Run_MSL_Tracking"
        Me.PP_Run_MSL_TrackingBindingSource1.DataSource = Me.DataSetPp1
        '
        'DataSetPp1
        '
        Me.DataSetPp1.DataSetName = "DataSetPp"
        Me.DataSetPp1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PP_Run_MSL_TrackingTableAdapter1
        '
        Me.PP_Run_MSL_TrackingTableAdapter1.ClearBeforeFill = True
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.PP_BomItemsTableAdapter = Nothing
        Me.TableAdapterManager1.PP_BomTableAdapter = Nothing
        Me.TableAdapterManager1.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter = Nothing
        Me.TableAdapterManager1.PP_Run_MSL_TrackingTableAdapter = Me.PP_Run_MSL_TrackingTableAdapter1
        Me.TableAdapterManager1.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager1.PP_RunTableAdapter = Nothing
        Me.TableAdapterManager1.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "TrackingID"
        Me.DataGridViewTextBoxColumn2.HeaderText = "TrackingID"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Visible = False
        '
        'WorkOrderNumberw
        '
        Me.WorkOrderNumberw.DataPropertyName = "WorkOrderNumber"
        Me.WorkOrderNumberw.HeaderText = "WorkOrder Number"
        Me.WorkOrderNumberw.Name = "WorkOrderNumberw"
        Me.WorkOrderNumberw.ReadOnly = True
        '
        'TraceabilityNbw
        '
        Me.TraceabilityNbw.DataPropertyName = "TraceabilityNb"
        Me.TraceabilityNbw.HeaderText = "Traceability Number"
        Me.TraceabilityNbw.Name = "TraceabilityNbw"
        Me.TraceabilityNbw.ReadOnly = True
        '
        'SetNo
        '
        Me.SetNo.DataPropertyName = "SetNo"
        Me.SetNo.HeaderText = "SetNo"
        Me.SetNo.Name = "SetNo"
        Me.SetNo.ReadOnly = True
        Me.SetNo.Width = 50
        '
        'PartNbw
        '
        Me.PartNbw.DataPropertyName = "PartNb"
        Me.PartNbw.HeaderText = "Component Part Number"
        Me.PartNbw.Name = "PartNbw"
        Me.PartNbw.ReadOnly = True
        Me.PartNbw.Width = 120
        '
        'QtyPerBoard
        '
        Me.QtyPerBoard.DataPropertyName = "QtyPerBoard"
        Me.QtyPerBoard.HeaderText = "QtyPerBoard"
        Me.QtyPerBoard.Name = "QtyPerBoard"
        Me.QtyPerBoard.ReadOnly = True
        '
        'ShelfLifew
        '
        Me.ShelfLifew.DataPropertyName = "ShelfLife"
        Me.ShelfLifew.HeaderText = "MSL Ratings (Level)"
        Me.ShelfLifew.Name = "ShelfLifew"
        Me.ShelfLifew.ReadOnly = True
        '
        'TotalHoursw
        '
        Me.TotalHoursw.DataPropertyName = "TotalHours"
        Me.TotalHoursw.HeaderText = "MSL Duration (In Days)"
        Me.TotalHoursw.Name = "TotalHoursw"
        Me.TotalHoursw.ReadOnly = True
        '
        'GRNNumber
        '
        Me.GRNNumber.DataPropertyName = "GRNNumber"
        Me.GRNNumber.HeaderText = "GRN Number"
        Me.GRNNumber.Name = "GRNNumber"
        Me.GRNNumber.ReadOnly = True
        '
        'LOTCode
        '
        Me.LOTCode.DataPropertyName = "LOTCode"
        Me.LOTCode.HeaderText = "LOT Number"
        Me.LOTCode.Name = "LOTCode"
        Me.LOTCode.ReadOnly = True
        '
        'MPNw
        '
        Me.MPNw.DataPropertyName = "MPN"
        Me.MPNw.HeaderText = "MPN"
        Me.MPNw.Name = "MPNw"
        Me.MPNw.ReadOnly = True
        '
        'LoadedQty
        '
        Me.LoadedQty.DataPropertyName = "LoadedQty"
        Me.LoadedQty.HeaderText = "LoadedQty"
        Me.LoadedQty.Name = "LoadedQty"
        '
        'OpenOperator
        '
        Me.OpenOperator.DataPropertyName = "OpenOperator"
        Me.OpenOperator.HeaderText = "Opened Operator"
        Me.OpenOperator.Name = "OpenOperator"
        Me.OpenOperator.ReadOnly = True
        Me.OpenOperator.Width = 130
        '
        'OpenDateTime
        '
        Me.OpenDateTime.DataPropertyName = "OpenDateTime"
        Me.OpenDateTime.HeaderText = "Opened DateTime"
        Me.OpenDateTime.Name = "OpenDateTime"
        Me.OpenDateTime.ReadOnly = True
        Me.OpenDateTime.Width = 130
        '
        'ClosedOperator
        '
        Me.ClosedOperator.DataPropertyName = "ClosedOperator"
        Me.ClosedOperator.HeaderText = "ClosedOperator"
        Me.ClosedOperator.Name = "ClosedOperator"
        Me.ClosedOperator.Visible = False
        '
        'ClosedDateTime
        '
        Me.ClosedDateTime.DataPropertyName = "ClosedDateTime"
        Me.ClosedDateTime.HeaderText = "ClosedDateTime"
        Me.ClosedDateTime.Name = "ClosedDateTime"
        Me.ClosedDateTime.Visible = False
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        '
        'FrmPpRunMSLComponent
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1256, 276)
        Me.Controls.Add(Me.PP_Run_MSL_TrackingDataGridView)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Me.PP_Run_MSL_TrackingBindingNavigator)
        Me.Name = "FrmPpRunMSLComponent"
        Me.Text = "FrmPpRunMSLComponent"
        CType(Me.PP_Run_MSL_TrackingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_Run_MSL_TrackingBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PP_Run_MSL_TrackingBindingNavigator.ResumeLayout(False)
        Me.PP_Run_MSL_TrackingBindingNavigator.PerformLayout()
        CType(Me.PP_Run_MSL_TrackingDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_Run_MSL_TrackingBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPp1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPp As DataSetPp
    Friend WithEvents PP_Run_MSL_TrackingBindingSource As BindingSource
    Friend WithEvents PP_Run_MSL_TrackingTableAdapter As DataSetPpTableAdapters.PP_Run_MSL_TrackingTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents PP_Run_MSL_TrackingBindingNavigator As BindingNavigator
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
    Friend WithEvents PP_Run_MSL_TrackingBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents txtScanStr As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents ShelfLifer As DataGridViewTextBoxColumn
    Friend WithEvents PartNbr As DataGridViewTextBoxColumn
    Friend WithEvents TraceabilityNbr As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataSetPp1 As DataSetPp
    Friend WithEvents PP_Run_MSL_TrackingBindingSource1 As BindingSource
    Friend WithEvents PP_Run_MSL_TrackingTableAdapter1 As DataSetPpTableAdapters.PP_Run_MSL_TrackingTableAdapter
    Friend WithEvents TableAdapterManager1 As DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents PP_Run_MSL_TrackingDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumberw As DataGridViewTextBoxColumn
    Friend WithEvents TraceabilityNbw As DataGridViewTextBoxColumn
    Friend WithEvents SetNo As DataGridViewTextBoxColumn
    Friend WithEvents PartNbw As DataGridViewTextBoxColumn
    Friend WithEvents QtyPerBoard As DataGridViewTextBoxColumn
    Friend WithEvents ShelfLifew As DataGridViewTextBoxColumn
    Friend WithEvents TotalHoursw As DataGridViewTextBoxColumn
    Friend WithEvents GRNNumber As DataGridViewTextBoxColumn
    Friend WithEvents LOTCode As DataGridViewTextBoxColumn
    Friend WithEvents MPNw As DataGridViewTextBoxColumn
    Friend WithEvents LoadedQty As DataGridViewTextBoxColumn
    Friend WithEvents OpenOperator As DataGridViewTextBoxColumn
    Friend WithEvents OpenDateTime As DataGridViewTextBoxColumn
    Friend WithEvents ClosedOperator As DataGridViewTextBoxColumn
    Friend WithEvents ClosedDateTime As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
End Class
