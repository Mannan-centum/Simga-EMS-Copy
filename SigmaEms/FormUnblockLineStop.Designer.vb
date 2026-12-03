<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUnblockLineStop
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormUnblockLineStop))
        Me.AutoLineStopBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.AutoLineStopBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.AutoLineStopAdvancedDataGridView = New Zuby.ADGV.AdvancedDataGridView()
        Me.BtnUnblock = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.AutoLineStopBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetQa = New SigmaEms.DataSetQa()
        Me.AutoLineStopTableAdapter = New SigmaEms.DataSetQaTableAdapters.AutoLineStopTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetQaTableAdapters.TableAdapterManager()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnBlockedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnblockForTheDay = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.chkUnblockForTheDay = New System.Windows.Forms.CheckBox()
        CType(Me.AutoLineStopBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.AutoLineStopBindingNavigator.SuspendLayout()
        CType(Me.AutoLineStopAdvancedDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AutoLineStopBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AutoLineStopBindingNavigator
        '
        Me.AutoLineStopBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.AutoLineStopBindingNavigator.BindingSource = Me.AutoLineStopBindingSource
        Me.AutoLineStopBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.AutoLineStopBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.AutoLineStopBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.AutoLineStopBindingNavigatorSaveItem})
        Me.AutoLineStopBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.AutoLineStopBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.AutoLineStopBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.AutoLineStopBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.AutoLineStopBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.AutoLineStopBindingNavigator.Name = "AutoLineStopBindingNavigator"
        Me.AutoLineStopBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.AutoLineStopBindingNavigator.Size = New System.Drawing.Size(800, 25)
        Me.AutoLineStopBindingNavigator.TabIndex = 0
        Me.AutoLineStopBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        Me.BindingNavigatorAddNewItem.Visible = False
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
        Me.BindingNavigatorDeleteItem.Visible = False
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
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
        'AutoLineStopBindingNavigatorSaveItem
        '
        Me.AutoLineStopBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.AutoLineStopBindingNavigatorSaveItem.Image = CType(resources.GetObject("AutoLineStopBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.AutoLineStopBindingNavigatorSaveItem.Name = "AutoLineStopBindingNavigatorSaveItem"
        Me.AutoLineStopBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.AutoLineStopBindingNavigatorSaveItem.Text = "Save Data"
        '
        'AutoLineStopAdvancedDataGridView
        '
        Me.AutoLineStopAdvancedDataGridView.AllowUserToAddRows = False
        Me.AutoLineStopAdvancedDataGridView.AllowUserToDeleteRows = False
        Me.AutoLineStopAdvancedDataGridView.AutoGenerateColumns = False
        Me.AutoLineStopAdvancedDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.AutoLineStopAdvancedDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AutoLineStopAdvancedDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.WorkOrderNumber, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.UnBlockedBy, Me.Remarks, Me.UnblockForTheDay})
        Me.AutoLineStopAdvancedDataGridView.DataSource = Me.AutoLineStopBindingSource
        Me.AutoLineStopAdvancedDataGridView.FilterAndSortEnabled = True
        Me.AutoLineStopAdvancedDataGridView.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AutoLineStopAdvancedDataGridView.Location = New System.Drawing.Point(12, 59)
        Me.AutoLineStopAdvancedDataGridView.MaxFilterButtonImageHeight = 23
        Me.AutoLineStopAdvancedDataGridView.Name = "AutoLineStopAdvancedDataGridView"
        Me.AutoLineStopAdvancedDataGridView.ReadOnly = True
        Me.AutoLineStopAdvancedDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.AutoLineStopAdvancedDataGridView.Size = New System.Drawing.Size(776, 383)
        Me.AutoLineStopAdvancedDataGridView.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AutoLineStopAdvancedDataGridView.TabIndex = 1
        '
        'BtnUnblock
        '
        Me.BtnUnblock.Location = New System.Drawing.Point(619, 12)
        Me.BtnUnblock.Name = "BtnUnblock"
        Me.BtnUnblock.Size = New System.Drawing.Size(169, 23)
        Me.BtnUnblock.TabIndex = 2
        Me.BtnUnblock.Text = "Unblock"
        Me.BtnUnblock.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(295, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Action Taken: "
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(378, 14)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(235, 20)
        Me.TextBox1.TabIndex = 4
        '
        'AutoLineStopBindingSource
        '
        Me.AutoLineStopBindingSource.DataMember = "AutoLineStop"
        Me.AutoLineStopBindingSource.DataSource = Me.DataSetQa
        '
        'DataSetQa
        '
        Me.DataSetQa.DataSetName = "DataSetQa"
        Me.DataSetQa.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AutoLineStopTableAdapter
        '
        Me.AutoLineStopTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AutoLineStopTableAdapter = Me.AutoLineStopTableAdapter
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.DockAuditLotSerialNosDefectsTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotTableAdapter = Nothing
        Me.TableAdapterManager.FQACheckListTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ItemCategoriesListTableAdapter = Nothing
        Me.TableAdapterManager.IGI_Parameters_ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ParametersTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNbDefectsTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionTableAdapter = Nothing
        Me.TableAdapterManager.ProjectListForIgiMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProjectNamesForDockAuditTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetQaTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "LineStopID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "LineStopID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'WorkOrderNumber
        '
        Me.WorkOrderNumber.DataPropertyName = "WorkOrderNumber"
        Me.WorkOrderNumber.HeaderText = "Work Order Number"
        Me.WorkOrderNumber.MinimumWidth = 24
        Me.WorkOrderNumber.Name = "WorkOrderNumber"
        Me.WorkOrderNumber.ReadOnly = True
        Me.WorkOrderNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "BlockedDueTo"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Blocked Due To"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'UnBlockedBy
        '
        Me.UnBlockedBy.DataPropertyName = "UnBlockedBy"
        Me.UnBlockedBy.HeaderText = "Un Blocked By"
        Me.UnBlockedBy.MinimumWidth = 24
        Me.UnBlockedBy.Name = "UnBlockedBy"
        Me.UnBlockedBy.ReadOnly = True
        Me.UnBlockedBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Action Taken"
        Me.Remarks.MinimumWidth = 24
        Me.Remarks.Name = "Remarks"
        Me.Remarks.ReadOnly = True
        Me.Remarks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'UnblockForTheDay
        '
        Me.UnblockForTheDay.DataPropertyName = "UnblockForTheDay"
        Me.UnblockForTheDay.HeaderText = "Unblock For The Day"
        Me.UnblockForTheDay.MinimumWidth = 24
        Me.UnblockForTheDay.Name = "UnblockForTheDay"
        Me.UnblockForTheDay.ReadOnly = True
        Me.UnblockForTheDay.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'chkUnblockForTheDay
        '
        Me.chkUnblockForTheDay.AutoSize = True
        Me.chkUnblockForTheDay.Location = New System.Drawing.Point(378, 36)
        Me.chkUnblockForTheDay.Name = "chkUnblockForTheDay"
        Me.chkUnblockForTheDay.Size = New System.Drawing.Size(128, 17)
        Me.chkUnblockForTheDay.TabIndex = 5
        Me.chkUnblockForTheDay.Text = "Unblock For The Day"
        Me.chkUnblockForTheDay.UseVisualStyleBackColor = True
        '
        'FormUnblockLineStop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 454)
        Me.Controls.Add(Me.chkUnblockForTheDay)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnUnblock)
        Me.Controls.Add(Me.AutoLineStopAdvancedDataGridView)
        Me.Controls.Add(Me.AutoLineStopBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormUnblockLineStop"
        Me.Text = "Un Stop Line"
        CType(Me.AutoLineStopBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AutoLineStopBindingNavigator.ResumeLayout(False)
        Me.AutoLineStopBindingNavigator.PerformLayout()
        CType(Me.AutoLineStopAdvancedDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AutoLineStopBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetQa As DataSetQa
    Friend WithEvents AutoLineStopBindingSource As BindingSource
    Friend WithEvents AutoLineStopTableAdapter As DataSetQaTableAdapters.AutoLineStopTableAdapter
    Friend WithEvents TableAdapterManager As DataSetQaTableAdapters.TableAdapterManager
    Friend WithEvents AutoLineStopBindingNavigator As BindingNavigator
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
    Friend WithEvents AutoLineStopBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents AutoLineStopAdvancedDataGridView As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents BtnUnblock As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents UnBlockedBy As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
    Friend WithEvents UnblockForTheDay As DataGridViewCheckBoxColumn
    Friend WithEvents chkUnblockForTheDay As CheckBox
End Class
