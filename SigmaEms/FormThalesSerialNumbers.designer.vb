<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormThalesSerialNumbers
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
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim QuantityLabel As System.Windows.Forms.Label
        Dim OrderByLabel As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormThalesSerialNumbers))
        Me.ThalesSerialNumbersMainAdvancedDataGridView = New Zuby.ADGV.AdvancedDataGridView()
        Me.TOrderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WoQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ParentWorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IsGenerated = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ThalesSerialNumbersMainBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPlanning = New SigmaEms.DataSetPlanning()
        Me.ThalesSerialNumbersDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ThalesSerialNumbersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.OrderByTextBox = New System.Windows.Forms.TextBox()
        Me.Quantity = New System.Windows.Forms.NumericUpDown()
        Me.BtnAddToQueue = New System.Windows.Forms.Button()
        Me.btnAppendSerialNumbers = New System.Windows.Forms.Button()
        Me.txtParentWo = New System.Windows.Forms.TextBox()
        Me.cmbFG = New System.Windows.Forms.ComboBox()
        Me.ThalesSerialNumberMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ThalesSerialNumbersMainTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ThalesSerialNumbersMainTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager()
        Me.ThalesSerialNumbersTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ThalesSerialNumbersTableAdapter()
        Me.ThalesSerialNumberMasterTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ThalesSerialNumberMasterTableAdapter()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tbSlNbs = New System.Windows.Forms.TabPage()
        Me.CheckBoxForceRange = New System.Windows.Forms.CheckBox()
        Me.tbMasterData = New System.Windows.Forms.TabPage()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.ThalesSerialNumberMaster1AdvancedDataGridView = New Zuby.ADGV.AdvancedDataGridView()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ThalesSerialNumberMaster1BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ThalesSerialNumberMaster1TableAdapter = New SigmaEms.DataSetPlanningTableAdapters.ThalesSerialNumberMaster1TableAdapter()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        QuantityLabel = New System.Windows.Forms.Label()
        OrderByLabel = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        CType(Me.ThalesSerialNumbersMainAdvancedDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ThalesSerialNumbersMainBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ThalesSerialNumbersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ThalesSerialNumbersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Quantity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ThalesSerialNumberMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.tbSlNbs.SuspendLayout()
        Me.tbMasterData.SuspendLayout()
        CType(Me.ThalesSerialNumberMaster1AdvancedDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ThalesSerialNumberMaster1BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(28, 27)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 5
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(28, 53)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 7
        ProductCodeLabel.Text = "Product Code:"
        '
        'QuantityLabel
        '
        QuantityLabel.AutoSize = True
        QuantityLabel.Location = New System.Drawing.Point(28, 79)
        QuantityLabel.Name = "QuantityLabel"
        QuantityLabel.Size = New System.Drawing.Size(49, 13)
        QuantityLabel.TabIndex = 9
        QuantityLabel.Text = "Quantity:"
        '
        'OrderByLabel
        '
        OrderByLabel.AutoSize = True
        OrderByLabel.Location = New System.Drawing.Point(28, 128)
        OrderByLabel.Name = "OrderByLabel"
        OrderByLabel.Size = New System.Drawing.Size(51, 13)
        OrderByLabel.TabIndex = 11
        OrderByLabel.Text = "Order By:"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(28, 105)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(63, 13)
        Label1.TabIndex = 16
        Label1.Text = "Parent WO:"
        '
        'ThalesSerialNumbersMainAdvancedDataGridView
        '
        Me.ThalesSerialNumbersMainAdvancedDataGridView.AllowUserToAddRows = False
        Me.ThalesSerialNumbersMainAdvancedDataGridView.AllowUserToDeleteRows = False
        Me.ThalesSerialNumbersMainAdvancedDataGridView.AutoGenerateColumns = False
        Me.ThalesSerialNumbersMainAdvancedDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.ThalesSerialNumbersMainAdvancedDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ThalesSerialNumbersMainAdvancedDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.TOrderID, Me.WorkOrderNumber, Me.ProductCode, Me.WoQuantity, Me.ParentWorkOrderNumber, Me.DataGridViewTextBoxColumn5, Me.IsGenerated})
        Me.ThalesSerialNumbersMainAdvancedDataGridView.DataSource = Me.ThalesSerialNumbersMainBindingSource
        Me.ThalesSerialNumbersMainAdvancedDataGridView.FilterAndSortEnabled = True
        Me.ThalesSerialNumbersMainAdvancedDataGridView.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.ThalesSerialNumbersMainAdvancedDataGridView.Location = New System.Drawing.Point(24, 199)
        Me.ThalesSerialNumbersMainAdvancedDataGridView.MaxFilterButtonImageHeight = 23
        Me.ThalesSerialNumbersMainAdvancedDataGridView.Name = "ThalesSerialNumbersMainAdvancedDataGridView"
        Me.ThalesSerialNumbersMainAdvancedDataGridView.ReadOnly = True
        Me.ThalesSerialNumbersMainAdvancedDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ThalesSerialNumbersMainAdvancedDataGridView.Size = New System.Drawing.Size(662, 440)
        Me.ThalesSerialNumbersMainAdvancedDataGridView.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.ThalesSerialNumbersMainAdvancedDataGridView.TabIndex = 1
        '
        'TOrderID
        '
        Me.TOrderID.DataPropertyName = "TOrderID"
        Me.TOrderID.HeaderText = "TOrderID"
        Me.TOrderID.MinimumWidth = 24
        Me.TOrderID.Name = "TOrderID"
        Me.TOrderID.ReadOnly = True
        Me.TOrderID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.TOrderID.Visible = False
        '
        'WorkOrderNumber
        '
        Me.WorkOrderNumber.DataPropertyName = "WorkOrderNumber"
        Me.WorkOrderNumber.HeaderText = "WorkOrderNumber"
        Me.WorkOrderNumber.MinimumWidth = 24
        Me.WorkOrderNumber.Name = "WorkOrderNumber"
        Me.WorkOrderNumber.ReadOnly = True
        Me.WorkOrderNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "ProductCode"
        Me.ProductCode.MinimumWidth = 24
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        Me.ProductCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'WoQuantity
        '
        Me.WoQuantity.DataPropertyName = "Quantity"
        Me.WoQuantity.HeaderText = "Quantity"
        Me.WoQuantity.MinimumWidth = 24
        Me.WoQuantity.Name = "WoQuantity"
        Me.WoQuantity.ReadOnly = True
        Me.WoQuantity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ParentWorkOrderNumber
        '
        Me.ParentWorkOrderNumber.DataPropertyName = "ParentWorkOrderNumber"
        Me.ParentWorkOrderNumber.HeaderText = "ParentWorkOrderNumber"
        Me.ParentWorkOrderNumber.MinimumWidth = 24
        Me.ParentWorkOrderNumber.Name = "ParentWorkOrderNumber"
        Me.ParentWorkOrderNumber.ReadOnly = True
        Me.ParentWorkOrderNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "OrderBy"
        Me.DataGridViewTextBoxColumn5.HeaderText = "OrderBy"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'IsGenerated
        '
        Me.IsGenerated.DataPropertyName = "IsGenerated"
        Me.IsGenerated.HeaderText = "IsGenerated"
        Me.IsGenerated.MinimumWidth = 24
        Me.IsGenerated.Name = "IsGenerated"
        Me.IsGenerated.ReadOnly = True
        Me.IsGenerated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.IsGenerated.Visible = False
        '
        'ThalesSerialNumbersMainBindingSource
        '
        Me.ThalesSerialNumbersMainBindingSource.DataMember = "ThalesSerialNumbersMain"
        Me.ThalesSerialNumbersMainBindingSource.DataSource = Me.DataSetPlanning
        '
        'DataSetPlanning
        '
        Me.DataSetPlanning.DataSetName = "DataSetPlanning"
        Me.DataSetPlanning.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ThalesSerialNumbersDataGridView
        '
        Me.ThalesSerialNumbersDataGridView.AllowUserToAddRows = False
        Me.ThalesSerialNumbersDataGridView.AllowUserToDeleteRows = False
        Me.ThalesSerialNumbersDataGridView.AutoGenerateColumns = False
        Me.ThalesSerialNumbersDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.ThalesSerialNumbersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ThalesSerialNumbersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9})
        Me.ThalesSerialNumbersDataGridView.DataSource = Me.ThalesSerialNumbersBindingSource
        Me.ThalesSerialNumbersDataGridView.Location = New System.Drawing.Point(692, 79)
        Me.ThalesSerialNumbersDataGridView.Name = "ThalesSerialNumbersDataGridView"
        Me.ThalesSerialNumbersDataGridView.ReadOnly = True
        Me.ThalesSerialNumbersDataGridView.Size = New System.Drawing.Size(360, 560)
        Me.ThalesSerialNumbersDataGridView.TabIndex = 2
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "SerialNumber"
        Me.DataGridViewTextBoxColumn8.HeaderText = "SerialNumber"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "GeneratedBy"
        Me.DataGridViewTextBoxColumn9.HeaderText = "GeneratedBy"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'ThalesSerialNumbersBindingSource
        '
        Me.ThalesSerialNumbersBindingSource.DataMember = "ThalesSerialNumbers"
        Me.ThalesSerialNumbersBindingSource.DataSource = Me.DataSetPlanning
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(139, 24)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(100, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 6
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(139, 50)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(157, 20)
        Me.ProductCodeTextBox.TabIndex = 8
        '
        'OrderByTextBox
        '
        Me.OrderByTextBox.Location = New System.Drawing.Point(139, 125)
        Me.OrderByTextBox.Name = "OrderByTextBox"
        Me.OrderByTextBox.ReadOnly = True
        Me.OrderByTextBox.Size = New System.Drawing.Size(157, 20)
        Me.OrderByTextBox.TabIndex = 12
        '
        'Quantity
        '
        Me.Quantity.Location = New System.Drawing.Point(139, 77)
        Me.Quantity.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.Quantity.Name = "Quantity"
        Me.Quantity.Size = New System.Drawing.Size(120, 20)
        Me.Quantity.TabIndex = 13
        '
        'BtnAddToQueue
        '
        Me.BtnAddToQueue.Location = New System.Drawing.Point(139, 161)
        Me.BtnAddToQueue.Name = "BtnAddToQueue"
        Me.BtnAddToQueue.Size = New System.Drawing.Size(120, 23)
        Me.BtnAddToQueue.TabIndex = 14
        Me.BtnAddToQueue.Text = "Add To Queue"
        Me.BtnAddToQueue.UseVisualStyleBackColor = True
        '
        'btnAppendSerialNumbers
        '
        Me.btnAppendSerialNumbers.Location = New System.Drawing.Point(692, 48)
        Me.btnAppendSerialNumbers.Name = "btnAppendSerialNumbers"
        Me.btnAppendSerialNumbers.Size = New System.Drawing.Size(239, 23)
        Me.btnAppendSerialNumbers.TabIndex = 15
        Me.btnAppendSerialNumbers.Text = "Generate Serial Numbers"
        Me.btnAppendSerialNumbers.UseMnemonic = False
        Me.btnAppendSerialNumbers.UseVisualStyleBackColor = True
        '
        'txtParentWo
        '
        Me.txtParentWo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtParentWo.Location = New System.Drawing.Point(139, 102)
        Me.txtParentWo.Name = "txtParentWo"
        Me.txtParentWo.Size = New System.Drawing.Size(100, 20)
        Me.txtParentWo.TabIndex = 17
        '
        'cmbFG
        '
        Me.cmbFG.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ThalesSerialNumberMasterBindingSource, "FG", True))
        Me.cmbFG.DataSource = Me.ThalesSerialNumberMasterBindingSource
        Me.cmbFG.DisplayMember = "FG"
        Me.cmbFG.FormattingEnabled = True
        Me.cmbFG.Location = New System.Drawing.Point(719, 23)
        Me.cmbFG.Name = "cmbFG"
        Me.cmbFG.Size = New System.Drawing.Size(121, 21)
        Me.cmbFG.TabIndex = 18
        '
        'ThalesSerialNumberMasterBindingSource
        '
        Me.ThalesSerialNumberMasterBindingSource.DataMember = "ThalesSerialNumberMaster"
        Me.ThalesSerialNumberMasterBindingSource.DataSource = Me.DataSetPlanning
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(692, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(24, 13)
        Me.Label2.TabIndex = 19
        Me.Label2.Text = "FG:"
        '
        'ThalesSerialNumbersMainTableAdapter
        '
        Me.ThalesSerialNumbersMainTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.ThalesSerialNumberMaster1TableAdapter = Nothing
        Me.TableAdapterManager.ThalesSerialNumbersMainTableAdapter = Me.ThalesSerialNumbersMainTableAdapter
        Me.TableAdapterManager.ThalesSerialNumbersTableAdapter = Me.ThalesSerialNumbersTableAdapter
        Me.TableAdapterManager.TOFTrackerTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WorkOrderKittingStatusTableAdapter = Nothing
        '
        'ThalesSerialNumbersTableAdapter
        '
        Me.ThalesSerialNumbersTableAdapter.ClearBeforeFill = True
        '
        'ThalesSerialNumberMasterTableAdapter
        '
        Me.ThalesSerialNumberMasterTableAdapter.ClearBeforeFill = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tbSlNbs)
        Me.TabControl1.Controls.Add(Me.tbMasterData)
        Me.TabControl1.Location = New System.Drawing.Point(12, 12)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1070, 672)
        Me.TabControl1.TabIndex = 20
        '
        'tbSlNbs
        '
        Me.tbSlNbs.Controls.Add(Me.CheckBoxForceRange)
        Me.tbSlNbs.Controls.Add(Me.ThalesSerialNumbersMainAdvancedDataGridView)
        Me.tbSlNbs.Controls.Add(Me.Label2)
        Me.tbSlNbs.Controls.Add(Me.OrderByTextBox)
        Me.tbSlNbs.Controls.Add(Me.cmbFG)
        Me.tbSlNbs.Controls.Add(OrderByLabel)
        Me.tbSlNbs.Controls.Add(Me.btnAppendSerialNumbers)
        Me.tbSlNbs.Controls.Add(Label1)
        Me.tbSlNbs.Controls.Add(Me.ThalesSerialNumbersDataGridView)
        Me.tbSlNbs.Controls.Add(QuantityLabel)
        Me.tbSlNbs.Controls.Add(Me.txtParentWo)
        Me.tbSlNbs.Controls.Add(Me.ProductCodeTextBox)
        Me.tbSlNbs.Controls.Add(ProductCodeLabel)
        Me.tbSlNbs.Controls.Add(Me.BtnAddToQueue)
        Me.tbSlNbs.Controls.Add(Me.WorkOrderNumberTextBox)
        Me.tbSlNbs.Controls.Add(Me.Quantity)
        Me.tbSlNbs.Controls.Add(WorkOrderNumberLabel)
        Me.tbSlNbs.Location = New System.Drawing.Point(4, 22)
        Me.tbSlNbs.Name = "tbSlNbs"
        Me.tbSlNbs.Padding = New System.Windows.Forms.Padding(3)
        Me.tbSlNbs.Size = New System.Drawing.Size(1062, 646)
        Me.tbSlNbs.TabIndex = 0
        Me.tbSlNbs.Text = "Serial Numbers"
        Me.tbSlNbs.UseVisualStyleBackColor = True
        '
        'CheckBoxForceRange
        '
        Me.CheckBoxForceRange.AutoSize = True
        Me.CheckBoxForceRange.Location = New System.Drawing.Point(850, 27)
        Me.CheckBoxForceRange.Name = "CheckBoxForceRange"
        Me.CheckBoxForceRange.Size = New System.Drawing.Size(88, 17)
        Me.CheckBoxForceRange.TabIndex = 20
        Me.CheckBoxForceRange.Text = "Force Range"
        Me.CheckBoxForceRange.UseVisualStyleBackColor = True
        '
        'tbMasterData
        '
        Me.tbMasterData.Controls.Add(Me.btnsave)
        Me.tbMasterData.Controls.Add(Me.ThalesSerialNumberMaster1AdvancedDataGridView)
        Me.tbMasterData.Location = New System.Drawing.Point(4, 22)
        Me.tbMasterData.Name = "tbMasterData"
        Me.tbMasterData.Padding = New System.Windows.Forms.Padding(3)
        Me.tbMasterData.Size = New System.Drawing.Size(1062, 646)
        Me.tbMasterData.TabIndex = 1
        Me.tbMasterData.Text = "Master Data"
        Me.tbMasterData.UseVisualStyleBackColor = True
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.PaleGreen
        Me.btnsave.Location = New System.Drawing.Point(936, 617)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(120, 23)
        Me.btnsave.TabIndex = 15
        Me.btnsave.Text = "Save"
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'ThalesSerialNumberMaster1AdvancedDataGridView
        '
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.AutoGenerateColumns = False
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12})
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.DataSource = Me.ThalesSerialNumberMaster1BindingSource
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.FilterAndSortEnabled = True
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.Location = New System.Drawing.Point(6, 6)
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.MaxFilterButtonImageHeight = 23
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.Name = "ThalesSerialNumberMaster1AdvancedDataGridView"
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.Size = New System.Drawing.Size(1050, 606)
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.ThalesSerialNumberMaster1AdvancedDataGridView.TabIndex = 0
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "PartNumber"
        Me.DataGridViewTextBoxColumn2.HeaderText = "PartNumber"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "FG"
        Me.DataGridViewTextBoxColumn4.HeaderText = "FG"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "SlNbPattern"
        Me.DataGridViewTextBoxColumn6.HeaderText = "SlNbPattern"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "LastUsedSlNb"
        Me.DataGridViewTextBoxColumn7.HeaderText = "LastUsedSlNb"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "LastFormattedSlNb"
        Me.DataGridViewTextBoxColumn10.HeaderText = "LastFormattedSlNb"
        Me.DataGridViewTextBoxColumn10.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Category"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Category"
        Me.DataGridViewTextBoxColumn11.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "Range"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Range"
        Me.DataGridViewTextBoxColumn12.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ThalesSerialNumberMaster1BindingSource
        '
        Me.ThalesSerialNumberMaster1BindingSource.DataMember = "ThalesSerialNumberMaster1"
        Me.ThalesSerialNumberMaster1BindingSource.DataSource = Me.DataSetPlanning
        '
        'ThalesSerialNumberMaster1TableAdapter
        '
        Me.ThalesSerialNumberMaster1TableAdapter.ClearBeforeFill = True
        '
        'FormThalesSerialNumbers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1090, 689)
        Me.Controls.Add(Me.TabControl1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormThalesSerialNumbers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Thales Serial Number Generation"
        CType(Me.ThalesSerialNumbersMainAdvancedDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ThalesSerialNumbersMainBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ThalesSerialNumbersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ThalesSerialNumbersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Quantity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ThalesSerialNumberMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.tbSlNbs.ResumeLayout(False)
        Me.tbSlNbs.PerformLayout()
        Me.tbMasterData.ResumeLayout(False)
        CType(Me.ThalesSerialNumberMaster1AdvancedDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ThalesSerialNumberMaster1BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DataSetPlanning As DataSetPlanning
    Friend WithEvents ThalesSerialNumbersMainBindingSource As BindingSource
    Friend WithEvents ThalesSerialNumbersMainTableAdapter As DataSetPlanningTableAdapters.ThalesSerialNumbersMainTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPlanningTableAdapters.TableAdapterManager
    Friend WithEvents ThalesSerialNumbersTableAdapter As DataSetPlanningTableAdapters.ThalesSerialNumbersTableAdapter
    Friend WithEvents ThalesSerialNumbersMainAdvancedDataGridView As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents ThalesSerialNumbersBindingSource As BindingSource
    Friend WithEvents ThalesSerialNumbersDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumberTextBox As TextBox
    Friend WithEvents ProductCodeTextBox As TextBox
    Friend WithEvents OrderByTextBox As TextBox
    Friend WithEvents Quantity As NumericUpDown
    Friend WithEvents BtnAddToQueue As Button
    Friend WithEvents btnAppendSerialNumbers As Button
    Friend WithEvents TOrderID As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents WoQuantity As DataGridViewTextBoxColumn
    Friend WithEvents ParentWorkOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents IsGenerated As DataGridViewCheckBoxColumn
    Friend WithEvents txtParentWo As TextBox
    Friend WithEvents cmbFG As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ThalesSerialNumberMasterBindingSource As BindingSource
    Friend WithEvents ThalesSerialNumberMasterTableAdapter As DataSetPlanningTableAdapters.ThalesSerialNumberMasterTableAdapter
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents tbSlNbs As TabPage
    Friend WithEvents tbMasterData As TabPage
    Friend WithEvents ThalesSerialNumberMaster1BindingSource As BindingSource
    Friend WithEvents ThalesSerialNumberMaster1TableAdapter As DataSetPlanningTableAdapters.ThalesSerialNumberMaster1TableAdapter
    Friend WithEvents ThalesSerialNumberMaster1AdvancedDataGridView As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents btnsave As Button
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents CheckBoxForceRange As CheckBox
End Class
