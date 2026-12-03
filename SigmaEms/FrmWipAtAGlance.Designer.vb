<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmWipAtAGlance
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
        Me.WorkOrderListDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ECNNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BinCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Project = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductRevision = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Line = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Miscellaneous = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PurchaseOrderNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FromSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ToSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TravellerNotes = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.WorkOrderWipQtyDataGridView = New System.Windows.Forms.DataGridView()
        Me.WipStage1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderWipQtyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.WorkOrderWipStageSerialNbsDataGridView = New System.Windows.Forms.DataGridView()
        Me.SerialNumber1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderWipStageSerialNbsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderOpSerialNbID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationSequenceNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderOpSerialNbsMoveHistoryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.WorkOrderOpSerialNbRejectionsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn30 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderOpSerialNbRejectionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnClearFilter = New System.Windows.Forms.Button()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.btnecnupdate = New System.Windows.Forms.Button()
        Me.WorkOrderListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderListTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetReportsTableAdapters.TableAdapterManager()
        Me.WorkOrderWipQtyTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderWipQtyTableAdapter()
        Me.WorkOrderWipStageSerialNbsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderWipStageSerialNbsTableAdapter()
        Me.WorkOrderOpSerialNbsMoveHistoryTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderOpSerialNbsMoveHistoryTableAdapter()
        Me.WorkOrderOpSerialNbRejectionsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter()
        Me.btnFQAUnblock = New System.Windows.Forms.Button()
        CType(Me.WorkOrderListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderWipQtyDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderWipQtyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderWipStageSerialNbsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderWipStageSerialNbsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbsMoveHistoryDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbsMoveHistoryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WorkOrderListDataGridView
        '
        Me.WorkOrderListDataGridView.AllowUserToAddRows = False
        Me.WorkOrderListDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderListDataGridView.AutoGenerateColumns = False
        Me.WorkOrderListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderID, Me.DataGridViewTextBoxColumn2, Me.ECNNumber, Me.BinCode, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.Project, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.ProductRevision, Me.Line, Me.Miscellaneous, Me.PurchaseOrderNo, Me.FromSerialNumber, Me.ToSerialNumber, Me.TravellerNotes})
        Me.WorkOrderListDataGridView.DataSource = Me.WorkOrderListBindingSource
        Me.WorkOrderListDataGridView.Location = New System.Drawing.Point(12, 45)
        Me.WorkOrderListDataGridView.Name = "WorkOrderListDataGridView"
        Me.WorkOrderListDataGridView.ReadOnly = True
        Me.WorkOrderListDataGridView.Size = New System.Drawing.Size(1183, 162)
        Me.WorkOrderListDataGridView.TabIndex = 1
        '
        'WorkOrderID
        '
        Me.WorkOrderID.DataPropertyName = "WorkOrderID"
        Me.WorkOrderID.HeaderText = "WorkOrderID"
        Me.WorkOrderID.Name = "WorkOrderID"
        Me.WorkOrderID.ReadOnly = True
        Me.WorkOrderID.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "WorkOrderNumber"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Work Order Number"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'ECNNumber
        '
        Me.ECNNumber.DataPropertyName = "ECNNumber"
        Me.ECNNumber.HeaderText = "ECN Number"
        Me.ECNNumber.Name = "ECNNumber"
        Me.ECNNumber.ReadOnly = True
        '
        'BinCode
        '
        Me.BinCode.DataPropertyName = "BinCode"
        Me.BinCode.HeaderText = "Bin Code"
        Me.BinCode.Name = "BinCode"
        Me.BinCode.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "WorkOrderDate"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Work Order Date"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "WorkOrderQty"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Work Order Qty."
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "ProductCode"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Product Code"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'Project
        '
        Me.Project.DataPropertyName = "Project"
        Me.Project.HeaderText = "Project"
        Me.Project.Name = "Project"
        Me.Project.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "BomRevNo"
        Me.DataGridViewTextBoxColumn7.HeaderText = "BOM Rev No."
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "AssemblyDrawingRevNo"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Assembly Drawing Rev No."
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "RoutingRevNo"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Routing Rev No."
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'ProductRevision
        '
        Me.ProductRevision.DataPropertyName = "ProductRevision"
        Me.ProductRevision.HeaderText = "ProductRevision"
        Me.ProductRevision.Name = "ProductRevision"
        Me.ProductRevision.ReadOnly = True
        '
        'Line
        '
        Me.Line.DataPropertyName = "Line"
        Me.Line.HeaderText = "Line"
        Me.Line.Name = "Line"
        Me.Line.ReadOnly = True
        '
        'Miscellaneous
        '
        Me.Miscellaneous.DataPropertyName = "Miscellaneous"
        Me.Miscellaneous.HeaderText = "Miscellaneous"
        Me.Miscellaneous.Name = "Miscellaneous"
        Me.Miscellaneous.ReadOnly = True
        '
        'PurchaseOrderNo
        '
        Me.PurchaseOrderNo.DataPropertyName = "PurchaseOrderNo"
        Me.PurchaseOrderNo.HeaderText = "PurchaseOrderNo"
        Me.PurchaseOrderNo.Name = "PurchaseOrderNo"
        Me.PurchaseOrderNo.ReadOnly = True
        '
        'FromSerialNumber
        '
        Me.FromSerialNumber.DataPropertyName = "FromSerialNumber"
        Me.FromSerialNumber.HeaderText = "FromSerialNumber"
        Me.FromSerialNumber.Name = "FromSerialNumber"
        Me.FromSerialNumber.ReadOnly = True
        '
        'ToSerialNumber
        '
        Me.ToSerialNumber.DataPropertyName = "ToSerialNumber"
        Me.ToSerialNumber.HeaderText = "ToSerialNumber"
        Me.ToSerialNumber.Name = "ToSerialNumber"
        Me.ToSerialNumber.ReadOnly = True
        '
        'TravellerNotes
        '
        Me.TravellerNotes.DataPropertyName = "TravellerNotes"
        Me.TravellerNotes.HeaderText = "TravellerNotes"
        Me.TravellerNotes.Name = "TravellerNotes"
        Me.TravellerNotes.ReadOnly = True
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
        'WorkOrderWipQtyDataGridView
        '
        Me.WorkOrderWipQtyDataGridView.AllowUserToAddRows = False
        Me.WorkOrderWipQtyDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderWipQtyDataGridView.AutoGenerateColumns = False
        Me.WorkOrderWipQtyDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderWipQtyDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WipStage1, Me.DataGridViewTextBoxColumn11})
        Me.WorkOrderWipQtyDataGridView.DataSource = Me.WorkOrderWipQtyBindingSource
        Me.WorkOrderWipQtyDataGridView.Location = New System.Drawing.Point(12, 236)
        Me.WorkOrderWipQtyDataGridView.Name = "WorkOrderWipQtyDataGridView"
        Me.WorkOrderWipQtyDataGridView.ReadOnly = True
        Me.WorkOrderWipQtyDataGridView.Size = New System.Drawing.Size(265, 377)
        Me.WorkOrderWipQtyDataGridView.TabIndex = 3
        '
        'WipStage1
        '
        Me.WipStage1.DataPropertyName = "WipStage"
        Me.WipStage1.HeaderText = "WIP Stage"
        Me.WipStage1.Name = "WipStage1"
        Me.WipStage1.ReadOnly = True
        Me.WipStage1.Width = 130
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "WipQty"
        Me.DataGridViewTextBoxColumn11.HeaderText = "WIP Qty"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Width = 70
        '
        'WorkOrderWipQtyBindingSource
        '
        Me.WorkOrderWipQtyBindingSource.DataMember = "WorkOrderWipQty"
        Me.WorkOrderWipQtyBindingSource.DataSource = Me.DataSetReports
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 220)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(28, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "WIP"
        '
        'WorkOrderWipStageSerialNbsDataGridView
        '
        Me.WorkOrderWipStageSerialNbsDataGridView.AllowUserToAddRows = False
        Me.WorkOrderWipStageSerialNbsDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderWipStageSerialNbsDataGridView.AutoGenerateColumns = False
        Me.WorkOrderWipStageSerialNbsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderWipStageSerialNbsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SerialNumber1, Me.DataGridViewTextBoxColumn12})
        Me.WorkOrderWipStageSerialNbsDataGridView.DataSource = Me.WorkOrderWipStageSerialNbsBindingSource
        Me.WorkOrderWipStageSerialNbsDataGridView.Location = New System.Drawing.Point(283, 236)
        Me.WorkOrderWipStageSerialNbsDataGridView.Name = "WorkOrderWipStageSerialNbsDataGridView"
        Me.WorkOrderWipStageSerialNbsDataGridView.ReadOnly = True
        Me.WorkOrderWipStageSerialNbsDataGridView.Size = New System.Drawing.Size(295, 377)
        Me.WorkOrderWipStageSerialNbsDataGridView.TabIndex = 5
        '
        'SerialNumber1
        '
        Me.SerialNumber1.DataPropertyName = "SerialNumber"
        Me.SerialNumber1.HeaderText = "Serial Number"
        Me.SerialNumber1.Name = "SerialNumber1"
        Me.SerialNumber1.ReadOnly = True
        Me.SerialNumber1.Width = 130
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "WipStage"
        Me.DataGridViewTextBoxColumn12.HeaderText = "WIP Stage"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'WorkOrderWipStageSerialNbsBindingSource
        '
        Me.WorkOrderWipStageSerialNbsBindingSource.DataMember = "WorkOrderWipStageSerialNbs"
        Me.WorkOrderWipStageSerialNbsBindingSource.DataSource = Me.DataSetReports
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(280, 220)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Serial Numbers"
        '
        'WorkOrderOpSerialNbsMoveHistoryDataGridView
        '
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.AllowUserToAddRows = False
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.AutoGenerateColumns = False
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderOpSerialNbID, Me.DataGridViewTextBoxColumn10, Me.OperationSequenceNumber, Me.Stage, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16})
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.DataSource = Me.WorkOrderOpSerialNbsMoveHistoryBindingSource
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.Location = New System.Drawing.Point(584, 236)
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.Name = "WorkOrderOpSerialNbsMoveHistoryDataGridView"
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.ReadOnly = True
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.Size = New System.Drawing.Size(611, 238)
        Me.WorkOrderOpSerialNbsMoveHistoryDataGridView.TabIndex = 7
        '
        'WorkOrderOpSerialNbID
        '
        Me.WorkOrderOpSerialNbID.DataPropertyName = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.HeaderText = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.Name = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.ReadOnly = True
        Me.WorkOrderOpSerialNbID.Visible = False
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "SerialNumber"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Serial Number"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'OperationSequenceNumber
        '
        Me.OperationSequenceNumber.DataPropertyName = "OperationSequenceNumber"
        Me.OperationSequenceNumber.HeaderText = "Op No."
        Me.OperationSequenceNumber.Name = "OperationSequenceNumber"
        Me.OperationSequenceNumber.ReadOnly = True
        Me.OperationSequenceNumber.Width = 50
        '
        'Stage
        '
        Me.Stage.DataPropertyName = "Stage"
        Me.Stage.HeaderText = "Stage"
        Me.Stage.Name = "Stage"
        Me.Stage.ReadOnly = True
        Me.Stage.Width = 80
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "Operator"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Operator"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.Width = 70
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "OutDateTime"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Out Date Time"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.Width = 130
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "PassFail"
        Me.DataGridViewTextBoxColumn15.HeaderText = "Pass / Fail"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        Me.DataGridViewTextBoxColumn15.Width = 60
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "RejectCount"
        Me.DataGridViewTextBoxColumn16.HeaderText = "Reject Count"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        Me.DataGridViewTextBoxColumn16.Width = 50
        '
        'WorkOrderOpSerialNbsMoveHistoryBindingSource
        '
        Me.WorkOrderOpSerialNbsMoveHistoryBindingSource.DataMember = "WorkOrderOpSerialNbsMoveHistory"
        Me.WorkOrderOpSerialNbsMoveHistoryBindingSource.DataSource = Me.DataSetReports
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(581, 220)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(69, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Move History"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(581, 477)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Rejection Details"
        '
        'WorkOrderOpSerialNbRejectionsDataGridView
        '
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToAddRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AutoGenerateColumns = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn29, Me.DataGridViewTextBoxColumn30})
        Me.WorkOrderOpSerialNbRejectionsDataGridView.DataSource = Me.WorkOrderOpSerialNbRejectionsBindingSource
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Location = New System.Drawing.Point(584, 493)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Name = "WorkOrderOpSerialNbRejectionsDataGridView"
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ReadOnly = True
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Size = New System.Drawing.Size(611, 120)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.TabIndex = 10
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "DefectCode"
        Me.DataGridViewTextBoxColumn17.HeaderText = "Defect Code"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "Quantity"
        Me.DataGridViewTextBoxColumn18.HeaderText = "Quantity"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "Technology"
        Me.DataGridViewTextBoxColumn19.HeaderText = "Technology"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "RejectedBy"
        Me.DataGridViewTextBoxColumn20.HeaderText = "Rejected By"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "RejectedDate"
        Me.DataGridViewTextBoxColumn21.HeaderText = "Rejected Date"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "RepairAction"
        Me.DataGridViewTextBoxColumn22.HeaderText = "Repair Action"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "RepairDescription"
        Me.DataGridViewTextBoxColumn23.HeaderText = "Repair Description"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "ComponentLocation"
        Me.DataGridViewTextBoxColumn24.HeaderText = "Component Location"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.ReadOnly = True
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "ComponentPartNumber"
        Me.DataGridViewTextBoxColumn25.HeaderText = "Component Part Number"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "ComponentDescription"
        Me.DataGridViewTextBoxColumn26.HeaderText = "Component Description"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.ReadOnly = True
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "ComponentPackage"
        Me.DataGridViewTextBoxColumn27.HeaderText = "Component Package"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "ReworkDescription"
        Me.DataGridViewTextBoxColumn28.HeaderText = "Rework Description"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        '
        'DataGridViewTextBoxColumn29
        '
        Me.DataGridViewTextBoxColumn29.DataPropertyName = "ReworkDoneBy"
        Me.DataGridViewTextBoxColumn29.HeaderText = "Rework Done By"
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.ReadOnly = True
        '
        'DataGridViewTextBoxColumn30
        '
        Me.DataGridViewTextBoxColumn30.DataPropertyName = "ReworkDoneDate"
        Me.DataGridViewTextBoxColumn30.HeaderText = "Rework Done Date"
        Me.DataGridViewTextBoxColumn30.Name = "DataGridViewTextBoxColumn30"
        Me.DataGridViewTextBoxColumn30.ReadOnly = True
        '
        'WorkOrderOpSerialNbRejectionsBindingSource
        '
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataMember = "WorkOrderOpSerialNbRejections"
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataSource = Me.DataSetReports
        '
        'btnClearFilter
        '
        Me.btnClearFilter.Location = New System.Drawing.Point(128, 10)
        Me.btnClearFilter.Name = "btnClearFilter"
        Me.btnClearFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnClearFilter.TabIndex = 46
        Me.btnClearFilter.Text = "Clear Filter"
        Me.btnClearFilter.UseVisualStyleBackColor = True
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.Location = New System.Drawing.Point(230, 10)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnApplyFilter.TabIndex = 45
        Me.btnApplyFilter.Text = "&Apply Filter"
        Me.btnApplyFilter.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(311, 12)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 44
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(540, 15)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 43
        Me.filterLabel.Text = "Filter"
        '
        'btnecnupdate
        '
        Me.btnecnupdate.Location = New System.Drawing.Point(1078, 10)
        Me.btnecnupdate.Name = "btnecnupdate"
        Me.btnecnupdate.Size = New System.Drawing.Size(117, 29)
        Me.btnecnupdate.TabIndex = 47
        Me.btnecnupdate.Text = "Update ECN Number"
        Me.btnecnupdate.UseVisualStyleBackColor = True
        Me.btnecnupdate.Visible = False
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
        'WorkOrderWipQtyTableAdapter
        '
        Me.WorkOrderWipQtyTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderWipStageSerialNbsTableAdapter
        '
        Me.WorkOrderWipStageSerialNbsTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderOpSerialNbsMoveHistoryTableAdapter
        '
        Me.WorkOrderOpSerialNbsMoveHistoryTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderOpSerialNbRejectionsTableAdapter
        '
        Me.WorkOrderOpSerialNbRejectionsTableAdapter.ClearBeforeFill = True
        '
        'btnFQAUnblock
        '
        Me.btnFQAUnblock.Location = New System.Drawing.Point(972, 12)
        Me.btnFQAUnblock.Name = "btnFQAUnblock"
        Me.btnFQAUnblock.Size = New System.Drawing.Size(100, 25)
        Me.btnFQAUnblock.TabIndex = 48
        Me.btnFQAUnblock.Text = "FQA Unblock"
        Me.btnFQAUnblock.UseVisualStyleBackColor = True
        Me.btnFQAUnblock.Visible = False
        '
        'FrmWipAtAGlance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1207, 626)
        Me.Controls.Add(Me.btnFQAUnblock)
        Me.Controls.Add(Me.btnecnupdate)
        Me.Controls.Add(Me.btnClearFilter)
        Me.Controls.Add(Me.btnApplyFilter)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.WorkOrderOpSerialNbRejectionsDataGridView)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.WorkOrderOpSerialNbsMoveHistoryDataGridView)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.WorkOrderWipStageSerialNbsDataGridView)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.WorkOrderWipQtyDataGridView)
        Me.Controls.Add(Me.WorkOrderListDataGridView)
        Me.Name = "FrmWipAtAGlance"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "WIP At-a-Glance"
        CType(Me.WorkOrderListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderWipQtyDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderWipQtyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderWipStageSerialNbsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderWipStageSerialNbsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbsMoveHistoryDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbsMoveHistoryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetReports As SigmaEms.DataSetReports
    Friend WithEvents WorkOrderListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderListTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderListTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetReportsTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderListDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents WorkOrderWipQtyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderWipQtyTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderWipQtyTableAdapter
    Friend WithEvents WorkOrderWipQtyDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents WorkOrderWipStageSerialNbsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderWipStageSerialNbsTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderWipStageSerialNbsTableAdapter
    Friend WithEvents WorkOrderWipStageSerialNbsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents WorkOrderOpSerialNbsMoveHistoryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderOpSerialNbsMoveHistoryTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderOpSerialNbsMoveHistoryTableAdapter
    Friend WithEvents WorkOrderOpSerialNbsMoveHistoryDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents WorkOrderOpSerialNbRejectionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderOpSerialNbRejectionsTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter
    Friend WithEvents WorkOrderOpSerialNbRejectionsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewTextBoxColumn17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn30 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderOpSerialNbID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OperationSequenceNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Stage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnClearFilter As System.Windows.Forms.Button
    Friend WithEvents btnApplyFilter As System.Windows.Forms.Button
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents WipStage1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SerialNumber1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnecnupdate As Button
    Friend WithEvents WorkOrderID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents ECNNumber As DataGridViewTextBoxColumn
    Friend WithEvents BinCode As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents Project As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents ProductRevision As DataGridViewTextBoxColumn
    Friend WithEvents Line As DataGridViewTextBoxColumn
    Friend WithEvents Miscellaneous As DataGridViewTextBoxColumn
    Friend WithEvents PurchaseOrderNo As DataGridViewTextBoxColumn
    Friend WithEvents FromSerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents ToSerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents TravellerNotes As DataGridViewTextBoxColumn
    Friend WithEvents btnFQAUnblock As Button
End Class
