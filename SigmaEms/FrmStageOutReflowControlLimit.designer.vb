<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmStageOutReflowControlLimit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStageOutReflowControlLimit))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TblReflowControlLimitBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.TblReflowControlLimitBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TblReflowControlLimitBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblReflowControlLimitDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TAL_LCL = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TAL_UCL = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TAL_IN_Actual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TAL_OUT_Actual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Peak_LCL = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Peak_UCL = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Peak_IN_Actual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Peak_OUT_Actual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IsBlocked = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.TblReflowControlLimitTableAdapter = New SigmaEms.DataSetPPCTableAdapters.TblReflowControlLimitTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        CType(Me.TblReflowControlLimitBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblReflowControlLimitBindingNavigator.SuspendLayout()
        CType(Me.TblReflowControlLimitBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblReflowControlLimitDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblReflowControlLimitBindingNavigator
        '
        Me.TblReflowControlLimitBindingNavigator.AddNewItem = Nothing
        Me.TblReflowControlLimitBindingNavigator.BindingSource = Me.TblReflowControlLimitBindingSource
        Me.TblReflowControlLimitBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblReflowControlLimitBindingNavigator.DeleteItem = Nothing
        Me.TblReflowControlLimitBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.TblReflowControlLimitBindingNavigatorSaveItem})
        Me.TblReflowControlLimitBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblReflowControlLimitBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblReflowControlLimitBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblReflowControlLimitBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblReflowControlLimitBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblReflowControlLimitBindingNavigator.Name = "TblReflowControlLimitBindingNavigator"
        Me.TblReflowControlLimitBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblReflowControlLimitBindingNavigator.Size = New System.Drawing.Size(601, 25)
        Me.TblReflowControlLimitBindingNavigator.TabIndex = 0
        Me.TblReflowControlLimitBindingNavigator.Text = "BindingNavigator1"
        '
        'TblReflowControlLimitBindingSource
        '
        Me.TblReflowControlLimitBindingSource.DataMember = "TblReflowControlLimit"
        Me.TblReflowControlLimitBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'TblReflowControlLimitBindingNavigatorSaveItem
        '
        Me.TblReflowControlLimitBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblReflowControlLimitBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblReflowControlLimitBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblReflowControlLimitBindingNavigatorSaveItem.Name = "TblReflowControlLimitBindingNavigatorSaveItem"
        Me.TblReflowControlLimitBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TblReflowControlLimitBindingNavigatorSaveItem.Text = "Save Data"
        '
        'TblReflowControlLimitDataGridView
        '
        Me.TblReflowControlLimitDataGridView.AllowUserToDeleteRows = False
        Me.TblReflowControlLimitDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblReflowControlLimitDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblReflowControlLimitDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblReflowControlLimitDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.TAL_LCL, Me.TAL_UCL, Me.TAL_IN_Actual, Me.TAL_OUT_Actual, Me.Peak_LCL, Me.Peak_UCL, Me.Peak_IN_Actual, Me.Peak_OUT_Actual, Me.IsBlocked})
        Me.TblReflowControlLimitDataGridView.DataSource = Me.TblReflowControlLimitBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblReflowControlLimitDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblReflowControlLimitDataGridView.Location = New System.Drawing.Point(12, 71)
        Me.TblReflowControlLimitDataGridView.Name = "TblReflowControlLimitDataGridView"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblReflowControlLimitDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.TblReflowControlLimitDataGridView.Size = New System.Drawing.Size(577, 272)
        Me.TblReflowControlLimitDataGridView.TabIndex = 2
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "LimitId"
        Me.DataGridViewTextBoxColumn1.HeaderText = "LimitId"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "WorkOrderID"
        Me.DataGridViewTextBoxColumn13.HeaderText = "WorkOrderID"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "PcbaPartNumber"
        Me.DataGridViewTextBoxColumn2.HeaderText = "PCBA Part Number"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Side"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Side"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "TCLocation"
        Me.DataGridViewTextBoxColumn4.HeaderText = "TC Location"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'TAL_LCL
        '
        Me.TAL_LCL.DataPropertyName = "TAL_LCL"
        Me.TAL_LCL.HeaderText = "TAL_LCL"
        Me.TAL_LCL.Name = "TAL_LCL"
        Me.TAL_LCL.Visible = False
        '
        'TAL_UCL
        '
        Me.TAL_UCL.DataPropertyName = "TAL_UCL"
        Me.TAL_UCL.HeaderText = "TAL_UCL"
        Me.TAL_UCL.Name = "TAL_UCL"
        Me.TAL_UCL.Visible = False
        '
        'TAL_IN_Actual
        '
        Me.TAL_IN_Actual.DataPropertyName = "TAL_IN_Actual"
        Me.TAL_IN_Actual.HeaderText = "TAL_IN_Actual"
        Me.TAL_IN_Actual.Name = "TAL_IN_Actual"
        '
        'TAL_OUT_Actual
        '
        Me.TAL_OUT_Actual.DataPropertyName = "TAL_OUT_Actual"
        Me.TAL_OUT_Actual.HeaderText = "TAL_OUT_Actual"
        Me.TAL_OUT_Actual.Name = "TAL_OUT_Actual"
        '
        'Peak_LCL
        '
        Me.Peak_LCL.DataPropertyName = "Peak_LCL"
        Me.Peak_LCL.HeaderText = "Peak_LCL"
        Me.Peak_LCL.Name = "Peak_LCL"
        Me.Peak_LCL.Visible = False
        '
        'Peak_UCL
        '
        Me.Peak_UCL.DataPropertyName = "Peak_UCL"
        Me.Peak_UCL.HeaderText = "Peak_UCL"
        Me.Peak_UCL.Name = "Peak_UCL"
        Me.Peak_UCL.Visible = False
        '
        'Peak_IN_Actual
        '
        Me.Peak_IN_Actual.DataPropertyName = "Peak_IN_Actual"
        Me.Peak_IN_Actual.HeaderText = "Peak_IN_Actual"
        Me.Peak_IN_Actual.Name = "Peak_IN_Actual"
        '
        'Peak_OUT_Actual
        '
        Me.Peak_OUT_Actual.DataPropertyName = "Peak_OUT_Actual"
        Me.Peak_OUT_Actual.HeaderText = "Peak_OUT_Actual"
        Me.Peak_OUT_Actual.Name = "Peak_OUT_Actual"
        '
        'IsBlocked
        '
        Me.IsBlocked.DataPropertyName = "IsBlocked"
        Me.IsBlocked.HeaderText = "IsBlocked"
        Me.IsBlocked.Name = "IsBlocked"
        Me.IsBlocked.Visible = False
        '
        'TblReflowControlLimitTableAdapter
        '
        Me.TblReflowControlLimitTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ApprovedProductsListTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
        Me.TableAdapterManager.PlanMasterTableAdapter = Nothing
        Me.TableAdapterManager.PlanProductQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductListTableAdapter = Nothing
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.ReworkTableAdapter = Nothing
        Me.TableAdapterManager.TblReflowControlLimit_MasterTableAdapter = Nothing
        Me.TableAdapterManager.TblReflowControlLimitTableAdapter = Me.TblReflowControlLimitTableAdapter
        Me.TableAdapterManager.TechnologyListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPPCTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WoReworkChecklistTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderListForBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Nothing
        '
        'FrmStageOutReflowControlLimit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(601, 388)
        Me.Controls.Add(Me.TblReflowControlLimitDataGridView)
        Me.Controls.Add(Me.TblReflowControlLimitBindingNavigator)
        Me.Name = "FrmStageOutReflowControlLimit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmStageOutReflowControlLimit"
        CType(Me.TblReflowControlLimitBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblReflowControlLimitBindingNavigator.ResumeLayout(False)
        Me.TblReflowControlLimitBindingNavigator.PerformLayout()
        CType(Me.TblReflowControlLimitBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblReflowControlLimitDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents TblReflowControlLimitBindingSource As BindingSource
    Friend WithEvents TblReflowControlLimitTableAdapter As DataSetPPCTableAdapters.TblReflowControlLimitTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents TblReflowControlLimitBindingNavigator As BindingNavigator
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
    Friend WithEvents TblReflowControlLimitBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblReflowControlLimitDataGridView As DataGridView
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents TAL_LCL As DataGridViewTextBoxColumn
    Friend WithEvents TAL_UCL As DataGridViewTextBoxColumn
    Friend WithEvents TAL_IN_Actual As DataGridViewTextBoxColumn
    Friend WithEvents TAL_OUT_Actual As DataGridViewTextBoxColumn
    Friend WithEvents Peak_LCL As DataGridViewTextBoxColumn
    Friend WithEvents Peak_UCL As DataGridViewTextBoxColumn
    Friend WithEvents Peak_IN_Actual As DataGridViewTextBoxColumn
    Friend WithEvents Peak_OUT_Actual As DataGridViewTextBoxColumn
    Friend WithEvents IsBlocked As DataGridViewCheckBoxColumn
End Class
