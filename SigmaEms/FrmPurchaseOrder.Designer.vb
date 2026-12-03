<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPurchaseOrder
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseOrder))
        Me.PurchaseOrderBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.PurchaseOrderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetQa = New SigmaEms.DataSetQa()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.PurchaseOrderBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.PurchaseOrderDataGridView = New System.Windows.Forms.DataGridView()
        Me.ProductsListForPurchaseOrderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PurchaseOrderTableAdapter = New SigmaEms.DataSetQaTableAdapters.PurchaseOrderTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetQaTableAdapters.TableAdapterManager()
        Me.ProductsListForPurchaseOrderTableAdapter = New SigmaEms.DataSetQaTableAdapters.ProductsListForPurchaseOrderTableAdapter()
        Me.PurchaseOrderSerialNosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PurchaseOrderSerialNosTableAdapter = New SigmaEms.DataSetQaTableAdapters.PurchaseOrderSerialNosTableAdapter()
        Me.PurchaseOrderSerialNosDataGridView = New System.Windows.Forms.DataGridView()
        Me.CustomerSerialNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNoIssuedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtPrdFilter = New System.Windows.Forms.TextBox()
        Me.cmbProductsList = New System.Windows.Forms.ComboBox()
        Me.ProductsListForPurchaseOrderBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnSelectProduct = New System.Windows.Forms.Button()
        Me.btnUpdateIssuedBy = New System.Windows.Forms.Button()
        Me.txtSlNbFrom = New System.Windows.Forms.TextBox()
        Me.txtSlNbTo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnUpdateSlNbs = New System.Windows.Forms.Button()
        Me.LabelSlNbs = New System.Windows.Forms.Label()
        Me.ProductCode = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PurchaseOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.PurchaseOrderBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PurchaseOrderBindingNavigator.SuspendLayout()
        CType(Me.PurchaseOrderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PurchaseOrderDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsListForPurchaseOrderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PurchaseOrderSerialNosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PurchaseOrderSerialNosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsListForPurchaseOrderBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PurchaseOrderBindingNavigator
        '
        Me.PurchaseOrderBindingNavigator.AddNewItem = Nothing
        Me.PurchaseOrderBindingNavigator.BindingSource = Me.PurchaseOrderBindingSource
        Me.PurchaseOrderBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.PurchaseOrderBindingNavigator.DeleteItem = Nothing
        Me.PurchaseOrderBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.PurchaseOrderBindingNavigatorSaveItem})
        Me.PurchaseOrderBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.PurchaseOrderBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.PurchaseOrderBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.PurchaseOrderBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.PurchaseOrderBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.PurchaseOrderBindingNavigator.Name = "PurchaseOrderBindingNavigator"
        Me.PurchaseOrderBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.PurchaseOrderBindingNavigator.Size = New System.Drawing.Size(1299, 25)
        Me.PurchaseOrderBindingNavigator.TabIndex = 0
        Me.PurchaseOrderBindingNavigator.Text = "BindingNavigator1"
        '
        'PurchaseOrderBindingSource
        '
        Me.PurchaseOrderBindingSource.DataMember = "PurchaseOrder"
        Me.PurchaseOrderBindingSource.DataSource = Me.DataSetQa
        '
        'DataSetQa
        '
        Me.DataSetQa.DataSetName = "DataSetQa"
        Me.DataSetQa.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'PurchaseOrderBindingNavigatorSaveItem
        '
        Me.PurchaseOrderBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PurchaseOrderBindingNavigatorSaveItem.Image = CType(resources.GetObject("PurchaseOrderBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.PurchaseOrderBindingNavigatorSaveItem.Name = "PurchaseOrderBindingNavigatorSaveItem"
        Me.PurchaseOrderBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.PurchaseOrderBindingNavigatorSaveItem.Text = "Save Data"
        '
        'PurchaseOrderDataGridView
        '
        Me.PurchaseOrderDataGridView.AutoGenerateColumns = False
        Me.PurchaseOrderDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.PurchaseOrderDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PurchaseOrderDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductCode, Me.DataGridViewTextBoxColumn3, Me.PurchaseOrderNumber, Me.DataGridViewTextBoxColumn5, Me.WorkOrderNumber})
        Me.PurchaseOrderDataGridView.DataSource = Me.PurchaseOrderBindingSource
        Me.PurchaseOrderDataGridView.Location = New System.Drawing.Point(12, 42)
        Me.PurchaseOrderDataGridView.Name = "PurchaseOrderDataGridView"
        Me.PurchaseOrderDataGridView.Size = New System.Drawing.Size(854, 493)
        Me.PurchaseOrderDataGridView.TabIndex = 1
        '
        'ProductsListForPurchaseOrderBindingSource
        '
        Me.ProductsListForPurchaseOrderBindingSource.DataMember = "ProductsListForPurchaseOrder"
        Me.ProductsListForPurchaseOrderBindingSource.DataSource = Me.DataSetQa
        '
        'PurchaseOrderTableAdapter
        '
        Me.PurchaseOrderTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.DockAuditLotSerialNosDefectsTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ItemCategoriesListTableAdapter = Nothing
        Me.TableAdapterManager.IGI_Parameters_ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ParametersTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNbDefectsTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionTableAdapter = Nothing
        Me.TableAdapterManager.ProjectListForIgiMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProjectNamesForDockAuditTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderTableAdapter = Me.PurchaseOrderTableAdapter
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetQaTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ProductsListForPurchaseOrderTableAdapter
        '
        Me.ProductsListForPurchaseOrderTableAdapter.ClearBeforeFill = True
        '
        'PurchaseOrderSerialNosBindingSource
        '
        Me.PurchaseOrderSerialNosBindingSource.DataMember = "FK_PurchaseOrderSerialNos_PurchaseOrder"
        Me.PurchaseOrderSerialNosBindingSource.DataSource = Me.PurchaseOrderBindingSource
        '
        'PurchaseOrderSerialNosTableAdapter
        '
        Me.PurchaseOrderSerialNosTableAdapter.ClearBeforeFill = True
        '
        'PurchaseOrderSerialNosDataGridView
        '
        Me.PurchaseOrderSerialNosDataGridView.AutoGenerateColumns = False
        Me.PurchaseOrderSerialNosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PurchaseOrderSerialNosDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CustomerSerialNo, Me.SerialNoIssuedBy, Me.DataGridViewTextBoxColumn8})
        Me.PurchaseOrderSerialNosDataGridView.DataSource = Me.PurchaseOrderSerialNosBindingSource
        Me.PurchaseOrderSerialNosDataGridView.Location = New System.Drawing.Point(883, 108)
        Me.PurchaseOrderSerialNosDataGridView.Name = "PurchaseOrderSerialNosDataGridView"
        Me.PurchaseOrderSerialNosDataGridView.Size = New System.Drawing.Size(404, 398)
        Me.PurchaseOrderSerialNosDataGridView.TabIndex = 2
        '
        'CustomerSerialNo
        '
        Me.CustomerSerialNo.DataPropertyName = "CustomerSerialNo"
        Me.CustomerSerialNo.HeaderText = "Customer Serial No."
        Me.CustomerSerialNo.Name = "CustomerSerialNo"
        Me.CustomerSerialNo.Width = 130
        '
        'SerialNoIssuedBy
        '
        Me.SerialNoIssuedBy.DataPropertyName = "SerialNoIssuedBy"
        Me.SerialNoIssuedBy.HeaderText = "Serial No Issued By"
        Me.SerialNoIssuedBy.Name = "SerialNoIssuedBy"
        Me.SerialNoIssuedBy.ReadOnly = True
        Me.SerialNoIssuedBy.Width = 140
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "ConcessionNo"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Concession No."
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.Width = 70
        '
        'txtPrdFilter
        '
        Me.txtPrdFilter.Location = New System.Drawing.Point(702, 4)
        Me.txtPrdFilter.Name = "txtPrdFilter"
        Me.txtPrdFilter.Size = New System.Drawing.Size(164, 20)
        Me.txtPrdFilter.TabIndex = 3
        '
        'cmbProductsList
        '
        Me.cmbProductsList.DataSource = Me.ProductsListForPurchaseOrderBindingSource1
        Me.cmbProductsList.DisplayMember = "Prd"
        Me.cmbProductsList.FormattingEnabled = True
        Me.cmbProductsList.Location = New System.Drawing.Point(361, 4)
        Me.cmbProductsList.Name = "cmbProductsList"
        Me.cmbProductsList.Size = New System.Drawing.Size(335, 21)
        Me.cmbProductsList.TabIndex = 4
        Me.cmbProductsList.ValueMember = "ProductCode"
        '
        'ProductsListForPurchaseOrderBindingSource1
        '
        Me.ProductsListForPurchaseOrderBindingSource1.DataMember = "ProductsListForPurchaseOrder"
        Me.ProductsListForPurchaseOrderBindingSource1.DataSource = Me.DataSetQa
        '
        'btnSelectProduct
        '
        Me.btnSelectProduct.Location = New System.Drawing.Point(269, 4)
        Me.btnSelectProduct.Name = "btnSelectProduct"
        Me.btnSelectProduct.Size = New System.Drawing.Size(86, 23)
        Me.btnSelectProduct.TabIndex = 5
        Me.btnSelectProduct.Text = "Select Product"
        Me.btnSelectProduct.UseVisualStyleBackColor = True
        '
        'btnUpdateIssuedBy
        '
        Me.btnUpdateIssuedBy.Location = New System.Drawing.Point(883, 512)
        Me.btnUpdateIssuedBy.Name = "btnUpdateIssuedBy"
        Me.btnUpdateIssuedBy.Size = New System.Drawing.Size(218, 23)
        Me.btnUpdateIssuedBy.TabIndex = 6
        Me.btnUpdateIssuedBy.Text = "Update selected labels as issued"
        Me.btnUpdateIssuedBy.UseVisualStyleBackColor = True
        '
        'txtSlNbFrom
        '
        Me.txtSlNbFrom.Location = New System.Drawing.Point(916, 42)
        Me.txtSlNbFrom.Name = "txtSlNbFrom"
        Me.txtSlNbFrom.Size = New System.Drawing.Size(100, 20)
        Me.txtSlNbFrom.TabIndex = 7
        '
        'txtSlNbTo
        '
        Me.txtSlNbTo.Location = New System.Drawing.Point(1048, 42)
        Me.txtSlNbTo.Name = "txtSlNbTo"
        Me.txtSlNbTo.Size = New System.Drawing.Size(100, 20)
        Me.txtSlNbTo.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(880, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(30, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "From"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(1022, 45)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(20, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "To"
        '
        'btnUpdateSlNbs
        '
        Me.btnUpdateSlNbs.Location = New System.Drawing.Point(1154, 40)
        Me.btnUpdateSlNbs.Name = "btnUpdateSlNbs"
        Me.btnUpdateSlNbs.Size = New System.Drawing.Size(133, 23)
        Me.btnUpdateSlNbs.TabIndex = 11
        Me.btnUpdateSlNbs.Text = "Update Serial Nos."
        Me.btnUpdateSlNbs.UseVisualStyleBackColor = True
        '
        'LabelSlNbs
        '
        Me.LabelSlNbs.AutoSize = True
        Me.LabelSlNbs.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelSlNbs.ForeColor = System.Drawing.Color.Red
        Me.LabelSlNbs.Location = New System.Drawing.Point(880, 79)
        Me.LabelSlNbs.Name = "LabelSlNbs"
        Me.LabelSlNbs.Size = New System.Drawing.Size(92, 13)
        Me.LabelSlNbs.TabIndex = 12
        Me.LabelSlNbs.Text = "Serial Numbers"
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.DataSource = Me.ProductsListForPurchaseOrderBindingSource
        Me.ProductCode.DisplayMember = "Prd"
        Me.ProductCode.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProductCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ProductCode.ValueMember = "ProductCode"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Customer"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Customer"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'PurchaseOrderNumber
        '
        Me.PurchaseOrderNumber.DataPropertyName = "PurchaseOrderNumber"
        Me.PurchaseOrderNumber.HeaderText = "Purchase Order No."
        Me.PurchaseOrderNumber.Name = "PurchaseOrderNumber"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "PurchaseOrderDate"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Purchase Order Date"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'WorkOrderNumber
        '
        Me.WorkOrderNumber.DataPropertyName = "WorkOrderNumber"
        Me.WorkOrderNumber.HeaderText = "WorkOrderNumber"
        Me.WorkOrderNumber.Name = "WorkOrderNumber"
        '
        'FrmPurchaseOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1299, 548)
        Me.Controls.Add(Me.LabelSlNbs)
        Me.Controls.Add(Me.btnUpdateSlNbs)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtSlNbTo)
        Me.Controls.Add(Me.txtSlNbFrom)
        Me.Controls.Add(Me.btnUpdateIssuedBy)
        Me.Controls.Add(Me.btnSelectProduct)
        Me.Controls.Add(Me.cmbProductsList)
        Me.Controls.Add(Me.txtPrdFilter)
        Me.Controls.Add(Me.PurchaseOrderSerialNosDataGridView)
        Me.Controls.Add(Me.PurchaseOrderDataGridView)
        Me.Controls.Add(Me.PurchaseOrderBindingNavigator)
        Me.Name = "FrmPurchaseOrder"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Purchase Order"
        CType(Me.PurchaseOrderBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PurchaseOrderBindingNavigator.ResumeLayout(False)
        Me.PurchaseOrderBindingNavigator.PerformLayout()
        CType(Me.PurchaseOrderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PurchaseOrderDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsListForPurchaseOrderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PurchaseOrderSerialNosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PurchaseOrderSerialNosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsListForPurchaseOrderBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetQa As SigmaEms.DataSetQa
    Friend WithEvents PurchaseOrderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PurchaseOrderTableAdapter As SigmaEms.DataSetQaTableAdapters.PurchaseOrderTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetQaTableAdapters.TableAdapterManager
    Friend WithEvents PurchaseOrderBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents PurchaseOrderBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents PurchaseOrderDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ProductsListForPurchaseOrderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsListForPurchaseOrderTableAdapter As SigmaEms.DataSetQaTableAdapters.ProductsListForPurchaseOrderTableAdapter
    Friend WithEvents PurchaseOrderSerialNosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PurchaseOrderSerialNosTableAdapter As SigmaEms.DataSetQaTableAdapters.PurchaseOrderSerialNosTableAdapter
    Friend WithEvents PurchaseOrderSerialNosDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents txtPrdFilter As System.Windows.Forms.TextBox
    Friend WithEvents cmbProductsList As System.Windows.Forms.ComboBox
    Friend WithEvents btnSelectProduct As System.Windows.Forms.Button
    Friend WithEvents ProductsListForPurchaseOrderBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerSerialNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SerialNoIssuedBy As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnUpdateIssuedBy As System.Windows.Forms.Button
    Friend WithEvents txtSlNbFrom As TextBox
    Friend WithEvents txtSlNbTo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnUpdateSlNbs As Button
    Friend WithEvents LabelSlNbs As Label
    Friend WithEvents ProductCode As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents PurchaseOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumber As DataGridViewTextBoxColumn
End Class
