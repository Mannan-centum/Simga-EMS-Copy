<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormWorkOrderOperationChange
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormWorkOrderOperationChange))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.WorkOrderListAdvancedDataGridView = New Zuby.ADGV.AdvancedDataGridView()
        Me.WorkOrderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.WorkOrderOperationsDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderOperationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OP_WorkOrderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationSequenceNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StageGroup = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StageInRequired = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RejectionFlowSequenceNumbers = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderOperationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.OperationDataGridView = New System.Windows.Forms.DataGridView()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.P_OperationSequenceNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.P_OperationName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.P_Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.P_StageGroup = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.P_StageInRequired = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.P_RejectionFlowSequenceNumbers = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn30 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn31 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn32 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn34 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn35 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn36 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn37 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn38 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.StepsInvolved = New System.Windows.Forms.ListBox()
        Me.BtnConfirm = New System.Windows.Forms.Button()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.WorkOrderListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderListTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetReportsTableAdapters.TableAdapterManager()
        Me.WorkOrderOperationsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderOperationsTableAdapter()
        Me.OperationTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationTableAdapter()
        Me.TableAdapterManager1 = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.BtnApprove = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.ChangesObserved = New System.Windows.Forms.ListBox()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.revert = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.WorkOrderListAdvancedDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.WorkOrderOperationsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOperationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.OperationDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.WorkOrderListAdvancedDataGridView)
        Me.GroupBox1.Location = New System.Drawing.Point(15, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1148, 175)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Work Orders"
        '
        'WorkOrderListAdvancedDataGridView
        '
        Me.WorkOrderListAdvancedDataGridView.AllowUserToAddRows = False
        Me.WorkOrderListAdvancedDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderListAdvancedDataGridView.AutoGenerateColumns = False
        Me.WorkOrderListAdvancedDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderListAdvancedDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderID, Me.WorkOrderNumber, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.ProductCode, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15})
        Me.WorkOrderListAdvancedDataGridView.DataSource = Me.WorkOrderListBindingSource
        Me.WorkOrderListAdvancedDataGridView.FilterAndSortEnabled = True
        Me.WorkOrderListAdvancedDataGridView.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.WorkOrderListAdvancedDataGridView.Location = New System.Drawing.Point(6, 19)
        Me.WorkOrderListAdvancedDataGridView.MaxFilterButtonImageHeight = 23
        Me.WorkOrderListAdvancedDataGridView.Name = "WorkOrderListAdvancedDataGridView"
        Me.WorkOrderListAdvancedDataGridView.ReadOnly = True
        Me.WorkOrderListAdvancedDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.WorkOrderListAdvancedDataGridView.Size = New System.Drawing.Size(1136, 150)
        Me.WorkOrderListAdvancedDataGridView.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.WorkOrderListAdvancedDataGridView.TabIndex = 0
        '
        'WorkOrderID
        '
        Me.WorkOrderID.DataPropertyName = "WorkOrderID"
        Me.WorkOrderID.HeaderText = "WorkOrderID"
        Me.WorkOrderID.MinimumWidth = 24
        Me.WorkOrderID.Name = "WorkOrderID"
        Me.WorkOrderID.ReadOnly = True
        Me.WorkOrderID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.WorkOrderID.Visible = False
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
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "WorkOrderDate"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Work Order Date"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "WorkOrderQty"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Work Order Qty"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.MinimumWidth = 24
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        Me.ProductCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "BomRevNo"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Bom Rev No"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "AssemblyDrawingRevNo"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Assembly Drawing Rev No"
        Me.DataGridViewTextBoxColumn8.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "RoutingRevNo"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Routing Rev No"
        Me.DataGridViewTextBoxColumn9.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "Project"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn10.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "BinCode"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Bin Code"
        Me.DataGridViewTextBoxColumn11.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "Miscellaneous"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Miscellaneous"
        Me.DataGridViewTextBoxColumn12.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        Me.DataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "WorkOrderClosureDate"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Work Order Closure Date"
        Me.DataGridViewTextBoxColumn13.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "ProductRevision"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Product Revision"
        Me.DataGridViewTextBoxColumn14.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "Line"
        Me.DataGridViewTextBoxColumn15.HeaderText = "Line"
        Me.DataGridViewTextBoxColumn15.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        Me.DataGridViewTextBoxColumn15.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'WorkOrderListBindingSource
        '
        Me.WorkOrderListBindingSource.DataMember = "WorkOrderList"
        Me.WorkOrderListBindingSource.DataSource = Me.DataSetReports
        '
        'DataSetReports
        '
        Me.DataSetReports.DataSetName = "DataSetReports"
        Me.DataSetReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.WorkOrderOperationsDataGridView)
        Me.GroupBox2.Location = New System.Drawing.Point(15, 193)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(563, 246)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Current Operations For Work Order"
        '
        'WorkOrderOperationsDataGridView
        '
        Me.WorkOrderOperationsDataGridView.AllowUserToAddRows = False
        Me.WorkOrderOperationsDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderOperationsDataGridView.AutoGenerateColumns = False
        Me.WorkOrderOperationsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderOperationsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderOperationID, Me.OP_WorkOrderID, Me.OperationSequenceNumber, Me.OperationName, Me.Stage, Me.StageGroup, Me.StageInRequired, Me.RejectionFlowSequenceNumbers, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn25})
        Me.WorkOrderOperationsDataGridView.DataSource = Me.WorkOrderOperationsBindingSource
        Me.WorkOrderOperationsDataGridView.Location = New System.Drawing.Point(6, 19)
        Me.WorkOrderOperationsDataGridView.Name = "WorkOrderOperationsDataGridView"
        Me.WorkOrderOperationsDataGridView.ReadOnly = True
        Me.WorkOrderOperationsDataGridView.Size = New System.Drawing.Size(551, 220)
        Me.WorkOrderOperationsDataGridView.TabIndex = 0
        '
        'WorkOrderOperationID
        '
        Me.WorkOrderOperationID.DataPropertyName = "WorkOrderOperationID"
        Me.WorkOrderOperationID.HeaderText = "WorkOrderOperationID"
        Me.WorkOrderOperationID.Name = "WorkOrderOperationID"
        Me.WorkOrderOperationID.ReadOnly = True
        Me.WorkOrderOperationID.Visible = False
        '
        'OP_WorkOrderID
        '
        Me.OP_WorkOrderID.DataPropertyName = "WorkOrderID"
        Me.OP_WorkOrderID.HeaderText = "WorkOrderID"
        Me.OP_WorkOrderID.Name = "OP_WorkOrderID"
        Me.OP_WorkOrderID.ReadOnly = True
        Me.OP_WorkOrderID.Visible = False
        '
        'OperationSequenceNumber
        '
        Me.OperationSequenceNumber.DataPropertyName = "OperationSequenceNumber"
        Me.OperationSequenceNumber.HeaderText = "Operation Sequence Number"
        Me.OperationSequenceNumber.Name = "OperationSequenceNumber"
        Me.OperationSequenceNumber.ReadOnly = True
        '
        'OperationName
        '
        Me.OperationName.DataPropertyName = "OperationName"
        Me.OperationName.HeaderText = "Operation Name"
        Me.OperationName.Name = "OperationName"
        Me.OperationName.ReadOnly = True
        '
        'Stage
        '
        Me.Stage.DataPropertyName = "Stage"
        Me.Stage.HeaderText = "Stage"
        Me.Stage.Name = "Stage"
        Me.Stage.ReadOnly = True
        '
        'StageGroup
        '
        Me.StageGroup.DataPropertyName = "StageGroup"
        Me.StageGroup.HeaderText = "Stage Group"
        Me.StageGroup.Name = "StageGroup"
        Me.StageGroup.ReadOnly = True
        '
        'StageInRequired
        '
        Me.StageInRequired.DataPropertyName = "StageInRequired"
        Me.StageInRequired.HeaderText = "Stage In Required"
        Me.StageInRequired.Name = "StageInRequired"
        Me.StageInRequired.ReadOnly = True
        '
        'RejectionFlowSequenceNumbers
        '
        Me.RejectionFlowSequenceNumbers.DataPropertyName = "RejectionFlowSequenceNumbers"
        Me.RejectionFlowSequenceNumbers.HeaderText = "Rejection FlowSequence Numbers"
        Me.RejectionFlowSequenceNumbers.Name = "RejectionFlowSequenceNumbers"
        Me.RejectionFlowSequenceNumbers.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "YieldLossPercentage"
        Me.DataGridViewTextBoxColumn17.HeaderText = "Yield Loss Percentage"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "TravellerRemark"
        Me.DataGridViewTextBoxColumn20.HeaderText = "Traveller Remark"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "TravellerDescription"
        Me.DataGridViewTextBoxColumn21.HeaderText = "Traveller Description"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "CTQs"
        Me.DataGridViewTextBoxColumn22.HeaderText = "CTQs"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "SICDocumentNo"
        Me.DataGridViewTextBoxColumn23.HeaderText = "SIC Document No"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "UPH"
        Me.DataGridViewTextBoxColumn25.HeaderText = "UPH"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        '
        'WorkOrderOperationsBindingSource
        '
        Me.WorkOrderOperationsBindingSource.DataMember = "WorkOrderOperations"
        Me.WorkOrderOperationsBindingSource.DataSource = Me.DataSetReports
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.OperationDataGridView)
        Me.GroupBox3.Location = New System.Drawing.Point(596, 193)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(567, 246)
        Me.GroupBox3.TabIndex = 6
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Current Operations In Product Master"
        '
        'OperationDataGridView
        '
        Me.OperationDataGridView.AllowUserToAddRows = False
        Me.OperationDataGridView.AllowUserToDeleteRows = False
        Me.OperationDataGridView.AutoGenerateColumns = False
        Me.OperationDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OperationDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductID, Me.OperationID, Me.P_OperationSequenceNumber, Me.P_OperationName, Me.P_Stage, Me.P_StageGroup, Me.P_StageInRequired, Me.P_RejectionFlowSequenceNumbers, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn30, Me.DataGridViewTextBoxColumn31, Me.DataGridViewTextBoxColumn32, Me.DataGridViewTextBoxColumn34, Me.DataGridViewTextBoxColumn35, Me.DataGridViewTextBoxColumn36, Me.DataGridViewTextBoxColumn37, Me.DataGridViewTextBoxColumn38})
        Me.OperationDataGridView.DataSource = Me.OperationBindingSource
        Me.OperationDataGridView.Location = New System.Drawing.Point(6, 19)
        Me.OperationDataGridView.Name = "OperationDataGridView"
        Me.OperationDataGridView.ReadOnly = True
        Me.OperationDataGridView.Size = New System.Drawing.Size(555, 220)
        Me.OperationDataGridView.TabIndex = 0
        '
        'ProductID
        '
        Me.ProductID.DataPropertyName = "ProductID"
        Me.ProductID.HeaderText = "ProductID"
        Me.ProductID.Name = "ProductID"
        Me.ProductID.ReadOnly = True
        Me.ProductID.Visible = False
        '
        'OperationID
        '
        Me.OperationID.DataPropertyName = "OperationID"
        Me.OperationID.HeaderText = "OperationID"
        Me.OperationID.Name = "OperationID"
        Me.OperationID.ReadOnly = True
        Me.OperationID.Visible = False
        '
        'P_OperationSequenceNumber
        '
        Me.P_OperationSequenceNumber.DataPropertyName = "OperationSequenceNumber"
        Me.P_OperationSequenceNumber.HeaderText = "Operation Sequence Number"
        Me.P_OperationSequenceNumber.Name = "P_OperationSequenceNumber"
        Me.P_OperationSequenceNumber.ReadOnly = True
        '
        'P_OperationName
        '
        Me.P_OperationName.DataPropertyName = "OperationName"
        Me.P_OperationName.HeaderText = "Operation Name"
        Me.P_OperationName.Name = "P_OperationName"
        Me.P_OperationName.ReadOnly = True
        '
        'P_Stage
        '
        Me.P_Stage.DataPropertyName = "Stage"
        Me.P_Stage.HeaderText = "Stage"
        Me.P_Stage.Name = "P_Stage"
        Me.P_Stage.ReadOnly = True
        '
        'P_StageGroup
        '
        Me.P_StageGroup.DataPropertyName = "StageGroup"
        Me.P_StageGroup.HeaderText = "Stage Group"
        Me.P_StageGroup.Name = "P_StageGroup"
        Me.P_StageGroup.ReadOnly = True
        '
        'P_StageInRequired
        '
        Me.P_StageInRequired.DataPropertyName = "StageInRequired"
        Me.P_StageInRequired.HeaderText = "StageInRequired"
        Me.P_StageInRequired.Name = "P_StageInRequired"
        Me.P_StageInRequired.ReadOnly = True
        '
        'P_RejectionFlowSequenceNumbers
        '
        Me.P_RejectionFlowSequenceNumbers.DataPropertyName = "RejectionFlowSequenceNumbers"
        Me.P_RejectionFlowSequenceNumbers.HeaderText = "Rejection Flow Sequence Numbers"
        Me.P_RejectionFlowSequenceNumbers.Name = "P_RejectionFlowSequenceNumbers"
        Me.P_RejectionFlowSequenceNumbers.ReadOnly = True
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "YieldLossPercentage"
        Me.DataGridViewTextBoxColumn24.HeaderText = "Yield Loss Percentage"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.ReadOnly = True
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "UpdatedBy"
        Me.DataGridViewTextBoxColumn27.HeaderText = "Updated By"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "UpdatedDate"
        Me.DataGridViewTextBoxColumn28.HeaderText = "Updated Date"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        '
        'DataGridViewTextBoxColumn30
        '
        Me.DataGridViewTextBoxColumn30.DataPropertyName = "TravellerRemark"
        Me.DataGridViewTextBoxColumn30.HeaderText = "Traveller Remark"
        Me.DataGridViewTextBoxColumn30.Name = "DataGridViewTextBoxColumn30"
        Me.DataGridViewTextBoxColumn30.ReadOnly = True
        '
        'DataGridViewTextBoxColumn31
        '
        Me.DataGridViewTextBoxColumn31.DataPropertyName = "TravellerDescription"
        Me.DataGridViewTextBoxColumn31.HeaderText = "Traveller Description"
        Me.DataGridViewTextBoxColumn31.Name = "DataGridViewTextBoxColumn31"
        Me.DataGridViewTextBoxColumn31.ReadOnly = True
        '
        'DataGridViewTextBoxColumn32
        '
        Me.DataGridViewTextBoxColumn32.DataPropertyName = "CTQs"
        Me.DataGridViewTextBoxColumn32.HeaderText = "CTQs"
        Me.DataGridViewTextBoxColumn32.Name = "DataGridViewTextBoxColumn32"
        Me.DataGridViewTextBoxColumn32.ReadOnly = True
        '
        'DataGridViewTextBoxColumn34
        '
        Me.DataGridViewTextBoxColumn34.DataPropertyName = "OperationName_Locked"
        Me.DataGridViewTextBoxColumn34.HeaderText = "OperationName_Locked"
        Me.DataGridViewTextBoxColumn34.Name = "DataGridViewTextBoxColumn34"
        Me.DataGridViewTextBoxColumn34.ReadOnly = True
        '
        'DataGridViewTextBoxColumn35
        '
        Me.DataGridViewTextBoxColumn35.DataPropertyName = "LockedHours"
        Me.DataGridViewTextBoxColumn35.HeaderText = "Locked Hours"
        Me.DataGridViewTextBoxColumn35.Name = "DataGridViewTextBoxColumn35"
        Me.DataGridViewTextBoxColumn35.ReadOnly = True
        '
        'DataGridViewTextBoxColumn36
        '
        Me.DataGridViewTextBoxColumn36.DataPropertyName = "SICDocumentNo"
        Me.DataGridViewTextBoxColumn36.HeaderText = "SIC Document No"
        Me.DataGridViewTextBoxColumn36.Name = "DataGridViewTextBoxColumn36"
        Me.DataGridViewTextBoxColumn36.ReadOnly = True
        '
        'DataGridViewTextBoxColumn37
        '
        Me.DataGridViewTextBoxColumn37.DataPropertyName = "LockedOperations"
        Me.DataGridViewTextBoxColumn37.HeaderText = "Locked Operations"
        Me.DataGridViewTextBoxColumn37.Name = "DataGridViewTextBoxColumn37"
        Me.DataGridViewTextBoxColumn37.ReadOnly = True
        '
        'DataGridViewTextBoxColumn38
        '
        Me.DataGridViewTextBoxColumn38.DataPropertyName = "HoursLocked"
        Me.DataGridViewTextBoxColumn38.HeaderText = "Hours Locked"
        Me.DataGridViewTextBoxColumn38.Name = "DataGridViewTextBoxColumn38"
        Me.DataGridViewTextBoxColumn38.ReadOnly = True
        '
        'OperationBindingSource
        '
        Me.OperationBindingSource.DataMember = "Operation"
        Me.OperationBindingSource.DataSource = Me.DataSetMaster
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'StepsInvolved
        '
        Me.StepsInvolved.FormattingEnabled = True
        Me.StepsInvolved.HorizontalScrollbar = True
        Me.StepsInvolved.Location = New System.Drawing.Point(6, 22)
        Me.StepsInvolved.Name = "StepsInvolved"
        Me.StepsInvolved.Size = New System.Drawing.Size(426, 199)
        Me.StepsInvolved.TabIndex = 7
        '
        'BtnConfirm
        '
        Me.BtnConfirm.BackColor = System.Drawing.Color.LightYellow
        Me.BtnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnConfirm.Location = New System.Drawing.Point(967, 613)
        Me.BtnConfirm.Name = "BtnConfirm"
        Me.BtnConfirm.Size = New System.Drawing.Size(196, 47)
        Me.BtnConfirm.TabIndex = 10
        Me.BtnConfirm.Text = "Confirm And Apply"
        Me.ToolTip1.SetToolTip(Me.BtnConfirm, resources.GetString("BtnConfirm.ToolTip"))
        Me.BtnConfirm.UseVisualStyleBackColor = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.StepsInvolved)
        Me.GroupBox5.Location = New System.Drawing.Point(523, 442)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(438, 225)
        Me.GroupBox5.TabIndex = 9
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Steps To Be Performed"
        '
        'WorkOrderListTableAdapter
        '
        Me.WorkOrderListTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetReportsTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WorkOrderOperationsTableAdapter = Nothing
        '
        'WorkOrderOperationsTableAdapter
        '
        Me.WorkOrderOperationsTableAdapter.ClearBeforeFill = True
        '
        'OperationTableAdapter
        '
        Me.OperationTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager1.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager1.FeedersTableAdapter = Nothing
        Me.TableAdapterManager1.FGsTableAdapter = Nothing
        Me.TableAdapterManager1.FQACheckListMasterTableAdapter = Nothing
        Me.TableAdapterManager1.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager1.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager1.LoginRolesMasterListTableAdapter = Nothing
        Me.TableAdapterManager1.MachinesTableAdapter = Nothing
        Me.TableAdapterManager1.MasterListTableAdapter = Nothing
        Me.TableAdapterManager1.MeasureUnitsForCompMasterTableAdapter = Nothing
        Me.TableAdapterManager1.OperationActivityTableAdapter = Nothing
        Me.TableAdapterManager1.OperationCycleTimeTableAdapter = Nothing
        Me.TableAdapterManager1.OperationMachinesTableAdapter = Nothing
        Me.TableAdapterManager1.OperationMasterListTableAdapter = Nothing
        Me.TableAdapterManager1.OperationPalletConfigTableAdapter = Nothing
        Me.TableAdapterManager1.OperationSICTableAdapter = Nothing
        Me.TableAdapterManager1.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager1.OperationTableAdapter = Me.OperationTableAdapter
        Me.TableAdapterManager1.OtherLinkItemsListTableAdapter = Nothing
        Me.TableAdapterManager1.ParametersMasterTableAdapter = Nothing
        Me.TableAdapterManager1.ProductBomTableAdapter = Nothing
        Me.TableAdapterManager1.ProductDateCodePatternsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductLabelsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductTypeListTableAdapter = Nothing
        Me.TableAdapterManager1.ProjectsListTableAdapter = Nothing
        Me.TableAdapterManager1.SkillLevelsTableAdapter = Nothing
        Me.TableAdapterManager1.SkillMatrixProjectListTableAdapter = Nothing
        Me.TableAdapterManager1.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager1.StagesTableAdapter = Nothing
        Me.TableAdapterManager1.Tbl_CTMasterPlanTableAdapter = Nothing
        Me.TableAdapterManager1.Tbl_StageLabelVariablesTableAdapter = Nothing
        Me.TableAdapterManager1.TblBlockedSerialnosForPreBakeTableAdapter = Nothing
        Me.TableAdapterManager1.TblConcessionSerialNumberBlockTableAdapter = Nothing
        Me.TableAdapterManager1.TblProductConsumablesTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'BtnApprove
        '
        Me.BtnApprove.BackColor = System.Drawing.Color.PaleGreen
        Me.BtnApprove.Location = New System.Drawing.Point(5, 19)
        Me.BtnApprove.Name = "BtnApprove"
        Me.BtnApprove.Size = New System.Drawing.Size(184, 51)
        Me.BtnApprove.TabIndex = 0
        Me.BtnApprove.Text = "Approve"
        Me.ToolTip1.SetToolTip(Me.BtnApprove, resources.GetString("BtnApprove.ToolTip"))
        Me.BtnApprove.UseVisualStyleBackColor = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.ChangesObserved)
        Me.GroupBox4.Location = New System.Drawing.Point(15, 445)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(502, 222)
        Me.GroupBox4.TabIndex = 10
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Changes Observed"
        '
        'ChangesObserved
        '
        Me.ChangesObserved.FormattingEnabled = True
        Me.ChangesObserved.HorizontalScrollbar = True
        Me.ChangesObserved.Location = New System.Drawing.Point(6, 19)
        Me.ChangesObserved.Name = "ChangesObserved"
        Me.ChangesObserved.Size = New System.Drawing.Size(490, 199)
        Me.ChangesObserved.TabIndex = 7
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(15, 669)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(1148, 20)
        Me.ProgressBar1.TabIndex = 11
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.BtnApprove)
        Me.GroupBox6.Location = New System.Drawing.Point(967, 484)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(196, 79)
        Me.GroupBox6.TabIndex = 12
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Quality Approval"
        '
        'revert
        '
        Me.revert.Location = New System.Drawing.Point(1081, 455)
        Me.revert.Name = "revert"
        Me.revert.Size = New System.Drawing.Size(75, 23)
        Me.revert.TabIndex = 13
        Me.revert.Text = "revert"
        Me.revert.UseVisualStyleBackColor = True
        '
        'FormWorkOrderOperationChange
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1175, 695)
        Me.Controls.Add(Me.revert)
        Me.Controls.Add(Me.GroupBox6)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.BtnConfirm)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormWorkOrderOperationChange"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Work Order Operation Change"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.WorkOrderListAdvancedDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.WorkOrderOperationsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOperationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.OperationDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox6.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents StepsInvolved As ListBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents BtnConfirm As Button
    Friend WithEvents DataSetReports As DataSetReports
    Friend WithEvents WorkOrderListBindingSource As BindingSource
    Friend WithEvents WorkOrderListTableAdapter As DataSetReportsTableAdapters.WorkOrderListTableAdapter
    Friend WithEvents TableAdapterManager As DataSetReportsTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderListAdvancedDataGridView As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents WorkOrderID As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderOperationsBindingSource As BindingSource
    Friend WithEvents WorkOrderOperationsTableAdapter As DataSetReportsTableAdapters.WorkOrderOperationsTableAdapter
    Friend WithEvents WorkOrderOperationsDataGridView As DataGridView
    Friend WithEvents DataSetMaster As DataSetMaster
    Friend WithEvents OperationBindingSource As BindingSource
    Friend WithEvents OperationTableAdapter As DataSetMasterTableAdapters.OperationTableAdapter
    Friend WithEvents TableAdapterManager1 As DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents OperationDataGridView As DataGridView
    Friend WithEvents WorkOrderOperationID As DataGridViewTextBoxColumn
    Friend WithEvents OP_WorkOrderID As DataGridViewTextBoxColumn
    Friend WithEvents OperationSequenceNumber As DataGridViewTextBoxColumn
    Friend WithEvents OperationName As DataGridViewTextBoxColumn
    Friend WithEvents Stage As DataGridViewTextBoxColumn
    Friend WithEvents StageGroup As DataGridViewTextBoxColumn
    Friend WithEvents StageInRequired As DataGridViewTextBoxColumn
    Friend WithEvents RejectionFlowSequenceNumbers As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents OperationID As DataGridViewTextBoxColumn
    Friend WithEvents P_OperationSequenceNumber As DataGridViewTextBoxColumn
    Friend WithEvents P_OperationName As DataGridViewTextBoxColumn
    Friend WithEvents P_Stage As DataGridViewTextBoxColumn
    Friend WithEvents P_StageGroup As DataGridViewTextBoxColumn
    Friend WithEvents P_StageInRequired As DataGridViewTextBoxColumn
    Friend WithEvents P_RejectionFlowSequenceNumbers As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn30 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn31 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn32 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn34 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn35 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn36 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn37 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn38 As DataGridViewTextBoxColumn
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents ChangesObserved As ListBox
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents BtnApprove As Button
    Friend WithEvents revert As Button
End Class
