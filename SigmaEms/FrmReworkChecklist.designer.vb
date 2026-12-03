<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReworkChecklist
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmReworkChecklist))
        Me.WoReworkChecklistBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.WoReworkChecklistBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.WoReworkChecklistBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.WoReworkChecklistDataGridView = New System.Windows.Forms.DataGridView()
        Me.WoOpSlNbRejectIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderOpSerialNbIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NominalCompValDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ActualCompValDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VerifiedByDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NbofReworkLocPCBADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NbofFailLocDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ValMeasuredinGldBrdDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ActValAftrReworkDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NonRLCCompDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReworkLocperAssdraw = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WoReworkChecklistTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WoReworkChecklistTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        CType(Me.WoReworkChecklistBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.WoReworkChecklistBindingNavigator.SuspendLayout()
        CType(Me.WoReworkChecklistBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WoReworkChecklistDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WoReworkChecklistBindingNavigator
        '
        Me.WoReworkChecklistBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.WoReworkChecklistBindingNavigator.BindingSource = Me.WoReworkChecklistBindingSource
        Me.WoReworkChecklistBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.WoReworkChecklistBindingNavigator.DeleteItem = Nothing
        Me.WoReworkChecklistBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.WoReworkChecklistBindingNavigatorSaveItem})
        Me.WoReworkChecklistBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.WoReworkChecklistBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.WoReworkChecklistBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.WoReworkChecklistBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.WoReworkChecklistBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.WoReworkChecklistBindingNavigator.Name = "WoReworkChecklistBindingNavigator"
        Me.WoReworkChecklistBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.WoReworkChecklistBindingNavigator.Size = New System.Drawing.Size(1065, 25)
        Me.WoReworkChecklistBindingNavigator.TabIndex = 0
        Me.WoReworkChecklistBindingNavigator.Text = "BindingNavigator1"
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
        'WoReworkChecklistBindingSource
        '
        Me.WoReworkChecklistBindingSource.DataMember = "WoReworkChecklist"
        Me.WoReworkChecklistBindingSource.DataSource = Me.DataSetPPC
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
        'WoReworkChecklistBindingNavigatorSaveItem
        '
        Me.WoReworkChecklistBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.WoReworkChecklistBindingNavigatorSaveItem.Image = CType(resources.GetObject("WoReworkChecklistBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.WoReworkChecklistBindingNavigatorSaveItem.Name = "WoReworkChecklistBindingNavigatorSaveItem"
        Me.WoReworkChecklistBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.WoReworkChecklistBindingNavigatorSaveItem.Text = "Save Data"
        '
        'WoReworkChecklistDataGridView
        '
        Me.WoReworkChecklistDataGridView.AllowUserToAddRows = False
        Me.WoReworkChecklistDataGridView.AllowUserToDeleteRows = False
        Me.WoReworkChecklistDataGridView.AutoGenerateColumns = False
        Me.WoReworkChecklistDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.WoReworkChecklistDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WoReworkChecklistDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WoOpSlNbRejectIDDataGridViewTextBoxColumn, Me.WorkOrderOpSerialNbIDDataGridViewTextBoxColumn, Me.NominalCompValDataGridViewTextBoxColumn, Me.ActualCompValDataGridViewTextBoxColumn, Me.VerifiedByDataGridViewTextBoxColumn, Me.NbofReworkLocPCBADataGridViewTextBoxColumn, Me.NbofFailLocDataGridViewTextBoxColumn, Me.ValMeasuredinGldBrdDataGridViewTextBoxColumn, Me.ActValAftrReworkDataGridViewTextBoxColumn, Me.NonRLCCompDataGridViewTextBoxColumn, Me.ReworkLocperAssdraw})
        Me.WoReworkChecklistDataGridView.DataSource = Me.WoReworkChecklistBindingSource
        Me.WoReworkChecklistDataGridView.Location = New System.Drawing.Point(12, 62)
        Me.WoReworkChecklistDataGridView.Name = "WoReworkChecklistDataGridView"
        Me.WoReworkChecklistDataGridView.Size = New System.Drawing.Size(1041, 283)
        Me.WoReworkChecklistDataGridView.TabIndex = 1
        '
        'WoOpSlNbRejectIDDataGridViewTextBoxColumn
        '
        Me.WoOpSlNbRejectIDDataGridViewTextBoxColumn.DataPropertyName = "WoOpSlNbRejectID"
        Me.WoOpSlNbRejectIDDataGridViewTextBoxColumn.HeaderText = "WoOpSlNbRejectID"
        Me.WoOpSlNbRejectIDDataGridViewTextBoxColumn.Name = "WoOpSlNbRejectIDDataGridViewTextBoxColumn"
        Me.WoOpSlNbRejectIDDataGridViewTextBoxColumn.Visible = False
        Me.WoOpSlNbRejectIDDataGridViewTextBoxColumn.Width = 128
        '
        'WorkOrderOpSerialNbIDDataGridViewTextBoxColumn
        '
        Me.WorkOrderOpSerialNbIDDataGridViewTextBoxColumn.DataPropertyName = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbIDDataGridViewTextBoxColumn.HeaderText = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbIDDataGridViewTextBoxColumn.Name = "WorkOrderOpSerialNbIDDataGridViewTextBoxColumn"
        Me.WorkOrderOpSerialNbIDDataGridViewTextBoxColumn.Visible = False
        Me.WorkOrderOpSerialNbIDDataGridViewTextBoxColumn.Width = 149
        '
        'NominalCompValDataGridViewTextBoxColumn
        '
        Me.NominalCompValDataGridViewTextBoxColumn.DataPropertyName = "NominalCompVal"
        Me.NominalCompValDataGridViewTextBoxColumn.HeaderText = "Nominal component value"
        Me.NominalCompValDataGridViewTextBoxColumn.Name = "NominalCompValDataGridViewTextBoxColumn"
        Me.NominalCompValDataGridViewTextBoxColumn.Width = 105
        '
        'ActualCompValDataGridViewTextBoxColumn
        '
        Me.ActualCompValDataGridViewTextBoxColumn.DataPropertyName = "ActualCompVal"
        Me.ActualCompValDataGridViewTextBoxColumn.HeaderText = "Actual component value"
        Me.ActualCompValDataGridViewTextBoxColumn.Name = "ActualCompValDataGridViewTextBoxColumn"
        Me.ActualCompValDataGridViewTextBoxColumn.Width = 111
        '
        'VerifiedByDataGridViewTextBoxColumn
        '
        Me.VerifiedByDataGridViewTextBoxColumn.DataPropertyName = "VerifiedBy"
        Me.VerifiedByDataGridViewTextBoxColumn.HeaderText = "Verified by"
        Me.VerifiedByDataGridViewTextBoxColumn.Name = "VerifiedByDataGridViewTextBoxColumn"
        Me.VerifiedByDataGridViewTextBoxColumn.ReadOnly = True
        Me.VerifiedByDataGridViewTextBoxColumn.Width = 75
        '
        'NbofReworkLocPCBADataGridViewTextBoxColumn
        '
        Me.NbofReworkLocPCBADataGridViewTextBoxColumn.DataPropertyName = "NbofReworkLocPCBA"
        Me.NbofReworkLocPCBADataGridViewTextBoxColumn.HeaderText = "No. of rework location on PCBA"
        Me.NbofReworkLocPCBADataGridViewTextBoxColumn.Name = "NbofReworkLocPCBADataGridViewTextBoxColumn"
        Me.NbofReworkLocPCBADataGridViewTextBoxColumn.Width = 80
        '
        'NbofFailLocDataGridViewTextBoxColumn
        '
        Me.NbofFailLocDataGridViewTextBoxColumn.DataPropertyName = "NbofFailLoc"
        Me.NbofFailLocDataGridViewTextBoxColumn.HeaderText = "No. of failure location in SIGMA"
        Me.NbofFailLocDataGridViewTextBoxColumn.Name = "NbofFailLocDataGridViewTextBoxColumn"
        Me.NbofFailLocDataGridViewTextBoxColumn.Width = 77
        '
        'ValMeasuredinGldBrdDataGridViewTextBoxColumn
        '
        Me.ValMeasuredinGldBrdDataGridViewTextBoxColumn.DataPropertyName = "ValMeasuredinGldBrd"
        Me.ValMeasuredinGldBrdDataGridViewTextBoxColumn.HeaderText = "Value measured at location in golden board/ ICT pass board without R/W"
        Me.ValMeasuredinGldBrdDataGridViewTextBoxColumn.Name = "ValMeasuredinGldBrdDataGridViewTextBoxColumn"
        Me.ValMeasuredinGldBrdDataGridViewTextBoxColumn.Width = 130
        '
        'ActValAftrReworkDataGridViewTextBoxColumn
        '
        Me.ActValAftrReworkDataGridViewTextBoxColumn.DataPropertyName = "ActValAftrRework"
        Me.ActValAftrReworkDataGridViewTextBoxColumn.HeaderText = "After rework, actual value measured at rework location in failed board"
        Me.ActValAftrReworkDataGridViewTextBoxColumn.Name = "ActValAftrReworkDataGridViewTextBoxColumn"
        Me.ActValAftrReworkDataGridViewTextBoxColumn.Width = 142
        '
        'NonRLCCompDataGridViewTextBoxColumn
        '
        Me.NonRLCCompDataGridViewTextBoxColumn.DataPropertyName = "NonRLCComp"
        Me.NonRLCCompDataGridViewTextBoxColumn.HeaderText = "Other than RLC components - Ensure body mark & polarity w.r.t assembly diagram/ I" &
    "CT pass board without R/W and with respect to VI template"
        Me.NonRLCCompDataGridViewTextBoxColumn.Name = "NonRLCCompDataGridViewTextBoxColumn"
        Me.NonRLCCompDataGridViewTextBoxColumn.Width = 222
        '
        'ReworkLocperAssdraw
        '
        Me.ReworkLocperAssdraw.DataPropertyName = "ReworkLocperAssdraw"
        Me.ReworkLocperAssdraw.HeaderText = "Rework Location as per Assembly drawing"
        Me.ReworkLocperAssdraw.Name = "ReworkLocperAssdraw"
        Me.ReworkLocperAssdraw.Width = 96
        '
        'WoReworkChecklistTableAdapter
        '
        Me.WoReworkChecklistTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.TechnologyListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPPCTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WoReworkChecklistTableAdapter = Me.WoReworkChecklistTableAdapter
        Me.TableAdapterManager.WorkOrderBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderListForBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Nothing
        '
        'FrmReworkChecklist
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1065, 357)
        Me.Controls.Add(Me.WoReworkChecklistDataGridView)
        Me.Controls.Add(Me.WoReworkChecklistBindingNavigator)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FrmReworkChecklist"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Rework Checklist"
        CType(Me.WoReworkChecklistBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.WoReworkChecklistBindingNavigator.ResumeLayout(False)
        Me.WoReworkChecklistBindingNavigator.PerformLayout()
        CType(Me.WoReworkChecklistBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WoReworkChecklistDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents WoReworkChecklistBindingSource As BindingSource
    Friend WithEvents WoReworkChecklistTableAdapter As DataSetPPCTableAdapters.WoReworkChecklistTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents WoReworkChecklistBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents WoReworkChecklistBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents WoReworkChecklistDataGridView As DataGridView
    Friend WithEvents WoOpSlNbRejectIDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderOpSerialNbIDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NominalCompValDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ActualCompValDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents VerifiedByDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NbofReworkLocPCBADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NbofFailLocDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ValMeasuredinGldBrdDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ActValAftrReworkDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NonRLCCompDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ReworkLocperAssdraw As DataGridViewTextBoxColumn
End Class
