<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBackEndTrace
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
        Dim Label2 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmBackEndTrace))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.WorkOrderListForBackEndTraceBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.WorkOrderListForBackEndTraceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.WorkOrderListForBackEndTraceBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.WorkOrderListForBackEndTraceDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderBackEndTraceDataGridView = New System.Windows.Forms.DataGridView()
        Me.SetNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SetChanged = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IgaReceiptNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SupplierLotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ManufacturerPartNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ManufacturerDateCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MSLHours = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoadedQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScannedByOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScanDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MSLOpenDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MSLCloseOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MSLCloseDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderBackEndTraceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnCreateBackendTrace = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LnkBackendTraceReport = New System.Windows.Forms.LinkLabel()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.btnClearFilter = New System.Windows.Forms.Button()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.AddNew = New System.Windows.Forms.Button()
        Me.chkUpdateMSLClosingTime = New System.Windows.Forms.CheckBox()
        Me.WorkOrderListForBackEndTraceTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderListForBackEndTraceTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.WorkOrderBackEndTraceTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderBackEndTraceTableAdapter()
        Label2 = New System.Windows.Forms.Label()
        CType(Me.WorkOrderListForBackEndTraceBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.WorkOrderListForBackEndTraceBindingNavigator.SuspendLayout()
        CType(Me.WorkOrderListForBackEndTraceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderListForBackEndTraceDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderBackEndTraceDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderBackEndTraceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(158, 232)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(32, 13)
        Label2.TabIndex = 33
        Label2.Text = "Scan"
        '
        'WorkOrderListForBackEndTraceBindingNavigator
        '
        Me.WorkOrderListForBackEndTraceBindingNavigator.AddNewItem = Nothing
        Me.WorkOrderListForBackEndTraceBindingNavigator.BindingSource = Me.WorkOrderListForBackEndTraceBindingSource
        Me.WorkOrderListForBackEndTraceBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.DeleteItem = Nothing
        Me.WorkOrderListForBackEndTraceBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.WorkOrderListForBackEndTraceBindingNavigatorSaveItem})
        Me.WorkOrderListForBackEndTraceBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.WorkOrderListForBackEndTraceBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.Name = "WorkOrderListForBackEndTraceBindingNavigator"
        Me.WorkOrderListForBackEndTraceBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.Size = New System.Drawing.Size(1148, 25)
        Me.WorkOrderListForBackEndTraceBindingNavigator.TabIndex = 0
        Me.WorkOrderListForBackEndTraceBindingNavigator.Text = "BindingNavigator1"
        '
        'WorkOrderListForBackEndTraceBindingSource
        '
        Me.WorkOrderListForBackEndTraceBindingSource.DataMember = "WorkOrderListForBackEndTrace"
        Me.WorkOrderListForBackEndTraceBindingSource.DataSource = Me.DataSetPPC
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
        'WorkOrderListForBackEndTraceBindingNavigatorSaveItem
        '
        Me.WorkOrderListForBackEndTraceBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.WorkOrderListForBackEndTraceBindingNavigatorSaveItem.Image = CType(resources.GetObject("WorkOrderListForBackEndTraceBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.WorkOrderListForBackEndTraceBindingNavigatorSaveItem.Name = "WorkOrderListForBackEndTraceBindingNavigatorSaveItem"
        Me.WorkOrderListForBackEndTraceBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.WorkOrderListForBackEndTraceBindingNavigatorSaveItem.Text = "Save Data"
        '
        'WorkOrderListForBackEndTraceDataGridView
        '
        Me.WorkOrderListForBackEndTraceDataGridView.AllowUserToAddRows = False
        Me.WorkOrderListForBackEndTraceDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderListForBackEndTraceDataGridView.AutoGenerateColumns = False
        Me.WorkOrderListForBackEndTraceDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderListForBackEndTraceDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderID, Me.WorkOrderNumber, Me.DataGridViewTextBoxColumn3, Me.WorkOrderQty, Me.ProductID, Me.ProductCode, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8})
        Me.WorkOrderListForBackEndTraceDataGridView.DataSource = Me.WorkOrderListForBackEndTraceBindingSource
        Me.WorkOrderListForBackEndTraceDataGridView.Location = New System.Drawing.Point(12, 78)
        Me.WorkOrderListForBackEndTraceDataGridView.Name = "WorkOrderListForBackEndTraceDataGridView"
        Me.WorkOrderListForBackEndTraceDataGridView.ReadOnly = True
        Me.WorkOrderListForBackEndTraceDataGridView.Size = New System.Drawing.Size(715, 145)
        Me.WorkOrderListForBackEndTraceDataGridView.TabIndex = 1
        '
        'WorkOrderID
        '
        Me.WorkOrderID.DataPropertyName = "WorkOrderID"
        Me.WorkOrderID.HeaderText = "WorkOrderID"
        Me.WorkOrderID.Name = "WorkOrderID"
        Me.WorkOrderID.ReadOnly = True
        Me.WorkOrderID.Visible = False
        '
        'WorkOrderNumber
        '
        Me.WorkOrderNumber.DataPropertyName = "WorkOrderNumber"
        Me.WorkOrderNumber.HeaderText = "Work Order Number"
        Me.WorkOrderNumber.Name = "WorkOrderNumber"
        Me.WorkOrderNumber.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "WorkOrderDate"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Work Order Date"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'WorkOrderQty
        '
        Me.WorkOrderQty.DataPropertyName = "WorkOrderQty"
        Me.WorkOrderQty.HeaderText = "Work Order Qty."
        Me.WorkOrderQty.Name = "WorkOrderQty"
        Me.WorkOrderQty.ReadOnly = True
        '
        'ProductID
        '
        Me.ProductID.DataPropertyName = "ProductID"
        Me.ProductID.HeaderText = "ProductID"
        Me.ProductID.Name = "ProductID"
        Me.ProductID.ReadOnly = True
        Me.ProductID.Visible = False
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 150
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "Project"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'WorkOrderBackEndTraceDataGridView
        '
        Me.WorkOrderBackEndTraceDataGridView.AllowUserToAddRows = False
        Me.WorkOrderBackEndTraceDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderBackEndTraceDataGridView.AutoGenerateColumns = False
        Me.WorkOrderBackEndTraceDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderBackEndTraceDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SetNo, Me.SetChanged, Me.ComponentPartNumber, Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.Quantity, Me.IgaReceiptNumber, Me.LotNumber, Me.SupplierLotNumber, Me.ManufacturerPartNo, Me.ManufacturerDateCode, Me.MSLHours, Me.LoadedQty, Me.ScannedByOperator, Me.ScanDateTime, Me.MSLOpenDateTime, Me.MSLCloseOperator, Me.MSLCloseDateTime})
        Me.WorkOrderBackEndTraceDataGridView.DataSource = Me.WorkOrderBackEndTraceBindingSource
        Me.WorkOrderBackEndTraceDataGridView.Location = New System.Drawing.Point(12, 255)
        Me.WorkOrderBackEndTraceDataGridView.Name = "WorkOrderBackEndTraceDataGridView"
        Me.WorkOrderBackEndTraceDataGridView.Size = New System.Drawing.Size(1124, 340)
        Me.WorkOrderBackEndTraceDataGridView.TabIndex = 2
        '
        'SetNo
        '
        Me.SetNo.DataPropertyName = "SetNo"
        Me.SetNo.HeaderText = "SetNo"
        Me.SetNo.Name = "SetNo"
        Me.SetNo.Width = 50
        '
        'SetChanged
        '
        Me.SetChanged.DataPropertyName = "SetChanged"
        Me.SetChanged.HeaderText = "Set Changed"
        Me.SetChanged.Name = "SetChanged"
        Me.SetChanged.ReadOnly = True
        Me.SetChanged.Width = 55
        '
        'ComponentPartNumber
        '
        Me.ComponentPartNumber.DataPropertyName = "ComponentPartNb"
        Me.ComponentPartNumber.HeaderText = "Component Part No."
        Me.ComponentPartNumber.Name = "ComponentPartNumber"
        Me.ComponentPartNumber.ReadOnly = True
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "WorkOrderID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "WorkOrderID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "CompDescription"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Component Description"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        Me.DataGridViewTextBoxColumn12.Width = 150
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "Package"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Package"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.Width = 60
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "CompLocation"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Component Locations"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.Width = 80
        '
        'Quantity
        '
        Me.Quantity.DataPropertyName = "Quantity"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle1
        Me.Quantity.HeaderText = "Qty"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.ReadOnly = True
        Me.Quantity.Width = 40
        '
        'IgaReceiptNumber
        '
        Me.IgaReceiptNumber.DataPropertyName = "IgaReceiptNumber"
        Me.IgaReceiptNumber.HeaderText = "IGA Receipt No."
        Me.IgaReceiptNumber.Name = "IgaReceiptNumber"
        Me.IgaReceiptNumber.ReadOnly = True
        Me.IgaReceiptNumber.Width = 80
        '
        'LotNumber
        '
        Me.LotNumber.DataPropertyName = "LotNumber"
        Me.LotNumber.HeaderText = "Lot Number"
        Me.LotNumber.Name = "LotNumber"
        Me.LotNumber.ReadOnly = True
        Me.LotNumber.Width = 80
        '
        'SupplierLotNumber
        '
        Me.SupplierLotNumber.DataPropertyName = "SupplierLotNumber"
        Me.SupplierLotNumber.HeaderText = "Supplier Lot No."
        Me.SupplierLotNumber.Name = "SupplierLotNumber"
        Me.SupplierLotNumber.ReadOnly = True
        Me.SupplierLotNumber.Width = 90
        '
        'ManufacturerPartNo
        '
        Me.ManufacturerPartNo.DataPropertyName = "ManufacturerPartNo"
        Me.ManufacturerPartNo.HeaderText = "Manufacturer Part No."
        Me.ManufacturerPartNo.Name = "ManufacturerPartNo"
        Me.ManufacturerPartNo.ReadOnly = True
        '
        'ManufacturerDateCode
        '
        Me.ManufacturerDateCode.DataPropertyName = "ManufacturerDateCode"
        Me.ManufacturerDateCode.HeaderText = "Manufacturer Date Code"
        Me.ManufacturerDateCode.Name = "ManufacturerDateCode"
        Me.ManufacturerDateCode.ReadOnly = True
        Me.ManufacturerDateCode.Width = 80
        '
        'MSLHours
        '
        Me.MSLHours.DataPropertyName = "MSLHours"
        Me.MSLHours.HeaderText = "MSL Hours"
        Me.MSLHours.Name = "MSLHours"
        '
        'LoadedQty
        '
        Me.LoadedQty.DataPropertyName = "LoadedQty"
        Me.LoadedQty.HeaderText = "Loaded Qty"
        Me.LoadedQty.Name = "LoadedQty"
        Me.LoadedQty.Width = 60
        '
        'ScannedByOperator
        '
        Me.ScannedByOperator.DataPropertyName = "Operator"
        Me.ScannedByOperator.HeaderText = "Operator"
        Me.ScannedByOperator.Name = "ScannedByOperator"
        Me.ScannedByOperator.ReadOnly = True
        Me.ScannedByOperator.Width = 60
        '
        'ScanDateTime
        '
        Me.ScanDateTime.DataPropertyName = "ScanDateTime"
        Me.ScanDateTime.HeaderText = "Scan Date Time"
        Me.ScanDateTime.Name = "ScanDateTime"
        Me.ScanDateTime.ReadOnly = True
        Me.ScanDateTime.Width = 80
        '
        'MSLOpenDateTime
        '
        Me.MSLOpenDateTime.DataPropertyName = "MSLOpenDateTime"
        Me.MSLOpenDateTime.HeaderText = "MSL Open Date Time"
        Me.MSLOpenDateTime.Name = "MSLOpenDateTime"
        Me.MSLOpenDateTime.ReadOnly = True
        '
        'MSLCloseOperator
        '
        Me.MSLCloseOperator.DataPropertyName = "MSLCloseOperator"
        Me.MSLCloseOperator.HeaderText = "MSL Close Operator"
        Me.MSLCloseOperator.Name = "MSLCloseOperator"
        Me.MSLCloseOperator.ReadOnly = True
        '
        'MSLCloseDateTime
        '
        Me.MSLCloseDateTime.DataPropertyName = "MSLCloseDateTime"
        Me.MSLCloseDateTime.HeaderText = "MSL Close Date Time"
        Me.MSLCloseDateTime.Name = "MSLCloseDateTime"
        Me.MSLCloseDateTime.ReadOnly = True
        '
        'WorkOrderBackEndTraceBindingSource
        '
        Me.WorkOrderBackEndTraceBindingSource.DataMember = "WorkOrderBackEndTrace"
        Me.WorkOrderBackEndTraceBindingSource.DataSource = Me.DataSetPPC
        '
        'btnCreateBackendTrace
        '
        Me.btnCreateBackendTrace.Location = New System.Drawing.Point(7, 30)
        Me.btnCreateBackendTrace.Name = "btnCreateBackendTrace"
        Me.btnCreateBackendTrace.Size = New System.Drawing.Size(178, 23)
        Me.btnCreateBackendTrace.TabIndex = 3
        Me.btnCreateBackendTrace.Text = "Create Backend Traceability"
        Me.btnCreateBackendTrace.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LnkBackendTraceReport)
        Me.GroupBox1.Controls.Add(Me.btnCreateBackendTrace)
        Me.GroupBox1.Location = New System.Drawing.Point(733, 125)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(191, 98)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Work Order No."
        '
        'LnkBackendTraceReport
        '
        Me.LnkBackendTraceReport.AutoSize = True
        Me.LnkBackendTraceReport.Location = New System.Drawing.Point(6, 69)
        Me.LnkBackendTraceReport.Name = "LnkBackendTraceReport"
        Me.LnkBackendTraceReport.Size = New System.Drawing.Size(142, 13)
        Me.LnkBackendTraceReport.TabIndex = 51
        Me.LnkBackendTraceReport.TabStop = True
        Me.LnkBackendTraceReport.Text = "Backend Traceability Report"
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(196, 229)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.Size = New System.Drawing.Size(531, 20)
        Me.txtScanStr.TabIndex = 32
        '
        'btnClearFilter
        '
        Me.btnClearFilter.Location = New System.Drawing.Point(13, 39)
        Me.btnClearFilter.Name = "btnClearFilter"
        Me.btnClearFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnClearFilter.TabIndex = 50
        Me.btnClearFilter.Text = "Clear Filter"
        Me.btnClearFilter.UseVisualStyleBackColor = True
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.Location = New System.Drawing.Point(115, 39)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnApplyFilter.TabIndex = 49
        Me.btnApplyFilter.Text = "&Apply Filter"
        Me.btnApplyFilter.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(196, 41)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 48
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(425, 44)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 47
        Me.filterLabel.Text = "Filter"
        '
        'AddNew
        '
        Me.AddNew.Location = New System.Drawing.Point(733, 226)
        Me.AddNew.Name = "AddNew"
        Me.AddNew.Size = New System.Drawing.Size(75, 25)
        Me.AddNew.TabIndex = 51
        Me.AddNew.Text = "Add New"
        Me.AddNew.UseVisualStyleBackColor = True
        '
        'chkUpdateMSLClosingTime
        '
        Me.chkUpdateMSLClosingTime.AutoSize = True
        Me.chkUpdateMSLClosingTime.Location = New System.Drawing.Point(987, 234)
        Me.chkUpdateMSLClosingTime.Name = "chkUpdateMSLClosingTime"
        Me.chkUpdateMSLClosingTime.Size = New System.Drawing.Size(149, 17)
        Me.chkUpdateMSLClosingTime.TabIndex = 53
        Me.chkUpdateMSLClosingTime.Text = "Update MSL Closing Time"
        Me.chkUpdateMSLClosingTime.UseVisualStyleBackColor = True
        '
        'WorkOrderListForBackEndTraceTableAdapter
        '
        Me.WorkOrderListForBackEndTraceTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ApprovedProductsListTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentBakingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.InitostripdataTableAdapter = Nothing
        Me.TableAdapterManager.OperationParametersListTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
        Me.TableAdapterManager.PlanMasterTableAdapter = Nothing
        Me.TableAdapterManager.PlanProductQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductListTableAdapter = Nothing
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.ReworkTableAdapter = Nothing
        Me.TableAdapterManager.TblReflowControlLimit_MasterTableAdapter = Nothing
        Me.TableAdapterManager.TblReflowControlLimitTableAdapter = Nothing
        Me.TableAdapterManager.TechnologyListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPPCTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WoReworkChecklistTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderListForBackEndTraceTableAdapter = Me.WorkOrderListForBackEndTraceTableAdapter
        Me.TableAdapterManager.WorkOrderOpSerialNbReInspectionTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Nothing
        '
        'WorkOrderBackEndTraceTableAdapter
        '
        Me.WorkOrderBackEndTraceTableAdapter.ClearBeforeFill = True
        '
        'FrmBackEndTrace
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1148, 607)
        Me.Controls.Add(Me.chkUpdateMSLClosingTime)
        Me.Controls.Add(Me.AddNew)
        Me.Controls.Add(Me.btnClearFilter)
        Me.Controls.Add(Me.btnApplyFilter)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Label2)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.WorkOrderBackEndTraceDataGridView)
        Me.Controls.Add(Me.WorkOrderListForBackEndTraceDataGridView)
        Me.Controls.Add(Me.WorkOrderListForBackEndTraceBindingNavigator)
        Me.Name = "FrmBackEndTrace"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Back-End Traceability"
        CType(Me.WorkOrderListForBackEndTraceBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.WorkOrderListForBackEndTraceBindingNavigator.ResumeLayout(False)
        Me.WorkOrderListForBackEndTraceBindingNavigator.PerformLayout()
        CType(Me.WorkOrderListForBackEndTraceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderListForBackEndTraceDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderBackEndTraceDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderBackEndTraceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPPC As SigmaEms.DataSetPPC
    Friend WithEvents WorkOrderListForBackEndTraceBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderListForBackEndTraceTableAdapter As SigmaEms.DataSetPPCTableAdapters.WorkOrderListForBackEndTraceTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderListForBackEndTraceBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents WorkOrderListForBackEndTraceBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents WorkOrderListForBackEndTraceDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents WorkOrderBackEndTraceBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderBackEndTraceTableAdapter As SigmaEms.DataSetPPCTableAdapters.WorkOrderBackEndTraceTableAdapter
    Friend WithEvents WorkOrderBackEndTraceDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnCreateBackendTrace As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtScanStr As System.Windows.Forms.TextBox
    Friend WithEvents btnClearFilter As System.Windows.Forms.Button
    Friend WithEvents btnApplyFilter As System.Windows.Forms.Button
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents LnkBackendTraceReport As System.Windows.Forms.LinkLabel
    Friend WithEvents AddNew As Button
    Friend WithEvents chkUpdateMSLClosingTime As CheckBox
    Friend WithEvents SetNo As DataGridViewTextBoxColumn
    Friend WithEvents SetChanged As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents Quantity As DataGridViewTextBoxColumn
    Friend WithEvents IgaReceiptNumber As DataGridViewTextBoxColumn
    Friend WithEvents LotNumber As DataGridViewTextBoxColumn
    Friend WithEvents SupplierLotNumber As DataGridViewTextBoxColumn
    Friend WithEvents ManufacturerPartNo As DataGridViewTextBoxColumn
    Friend WithEvents ManufacturerDateCode As DataGridViewTextBoxColumn
    Friend WithEvents MSLHours As DataGridViewTextBoxColumn
    Friend WithEvents LoadedQty As DataGridViewTextBoxColumn
    Friend WithEvents ScannedByOperator As DataGridViewTextBoxColumn
    Friend WithEvents ScanDateTime As DataGridViewTextBoxColumn
    Friend WithEvents MSLOpenDateTime As DataGridViewTextBoxColumn
    Friend WithEvents MSLCloseOperator As DataGridViewTextBoxColumn
    Friend WithEvents MSLCloseDateTime As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderID As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderQty As DataGridViewTextBoxColumn
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
End Class
