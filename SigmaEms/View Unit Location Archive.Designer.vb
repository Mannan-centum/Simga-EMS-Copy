<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class View_Unit_Location_Archive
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
        Dim Label4 As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim WorkOrderDateLabel As System.Windows.Forms.Label
        Dim WorkOrderQtyLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim BomRevNoLabel As System.Windows.Forms.Label
        Dim AssemblyDrawingRevNoLabel As System.Windows.Forms.Label
        Dim RoutingRevNoLabel As System.Windows.Forms.Label
        Dim SerialNumberLabel As System.Windows.Forms.Label
        Dim WipStageLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.AfterReworkInspectedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ViewUnitLocWoOperationsDataGridView = New System.Windows.Forms.DataGridView()
        Me.AfterReworkInspectionRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectionResult = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtbinCode = New System.Windows.Forms.TextBox()
        Me.ButtonClearLastOperationBulk = New System.Windows.Forms.Button()
        Me.btnClearLastOp = New System.Windows.Forms.Button()
        Me.DebugDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DebugBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugAction = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderOpSerialNbRejectionsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DefectDetails = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderDateTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderQtyTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.ProjectTextBox = New System.Windows.Forms.TextBox()
        Me.BomRevNoTextBox = New System.Windows.Forms.TextBox()
        Me.AssemblyDrawingRevNoTextBox = New System.Windows.Forms.TextBox()
        Me.RoutingRevNoTextBox = New System.Windows.Forms.TextBox()
        Me.WipStageTextBox = New System.Windows.Forms.TextBox()
        Me.SerialNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ViewUnitLocWoOperationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderOpSerialNbRejectionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderDetailsForSerialNbBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderDetailsForSerialNbTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderDetailsForSerialNbTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetReportsTableAdapters.TableAdapterManager()
        Me.WorkOrderOpSerialNbRejectionsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter()
        Me.ViewUnitLocWoOperationsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.ViewUnitLocWoOperationsTableAdapter()
        Me.MPNForBinCodeTableAdapter = New SigmaEms.DataSetReportsTableAdapters.MPNForBinCodeTableAdapter()
        Me.MPNForBinCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderOpSerialNbID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Label4 = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        WorkOrderDateLabel = New System.Windows.Forms.Label()
        WorkOrderQtyLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        BomRevNoLabel = New System.Windows.Forms.Label()
        AssemblyDrawingRevNoLabel = New System.Windows.Forms.Label()
        RoutingRevNoLabel = New System.Windows.Forms.Label()
        SerialNumberLabel = New System.Windows.Forms.Label()
        WipStageLabel = New System.Windows.Forms.Label()
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderDetailsForSerialNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MPNForBinCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(27, 373)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(84, 13)
        Label4.TabIndex = 66
        Label4.Text = "Bin Code Used :" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(27, 125)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 37
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(27, 151)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 39
        WorkOrderDateLabel.Text = "Work Order Date:"
        '
        'WorkOrderQtyLabel
        '
        WorkOrderQtyLabel.AutoSize = True
        WorkOrderQtyLabel.Location = New System.Drawing.Point(27, 177)
        WorkOrderQtyLabel.Name = "WorkOrderQtyLabel"
        WorkOrderQtyLabel.Size = New System.Drawing.Size(84, 13)
        WorkOrderQtyLabel.TabIndex = 41
        WorkOrderQtyLabel.Text = "Work Order Qty:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(27, 203)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 43
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(27, 229)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 45
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(27, 255)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 47
        ProjectLabel.Text = "Project:"
        '
        'BomRevNoLabel
        '
        BomRevNoLabel.AutoSize = True
        BomRevNoLabel.Location = New System.Drawing.Point(27, 281)
        BomRevNoLabel.Name = "BomRevNoLabel"
        BomRevNoLabel.Size = New System.Drawing.Size(112, 13)
        BomRevNoLabel.TabIndex = 49
        BomRevNoLabel.Text = "Internal Bom Rev No :"
        '
        'AssemblyDrawingRevNoLabel
        '
        AssemblyDrawingRevNoLabel.AutoSize = True
        AssemblyDrawingRevNoLabel.Location = New System.Drawing.Point(27, 307)
        AssemblyDrawingRevNoLabel.Name = "AssemblyDrawingRevNoLabel"
        AssemblyDrawingRevNoLabel.Size = New System.Drawing.Size(136, 13)
        AssemblyDrawingRevNoLabel.TabIndex = 51
        AssemblyDrawingRevNoLabel.Text = "Assembly Drawing Rev No:"
        '
        'RoutingRevNoLabel
        '
        RoutingRevNoLabel.AutoSize = True
        RoutingRevNoLabel.Location = New System.Drawing.Point(27, 333)
        RoutingRevNoLabel.Name = "RoutingRevNoLabel"
        RoutingRevNoLabel.Size = New System.Drawing.Size(124, 13)
        RoutingRevNoLabel.TabIndex = 53
        RoutingRevNoLabel.Text = "Customer BOM Rev No :" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(27, 98)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 57
        SerialNumberLabel.Text = "Serial Number:"
        '
        'WipStageLabel
        '
        WipStageLabel.AutoSize = True
        WipStageLabel.Location = New System.Drawing.Point(27, 72)
        WipStageLabel.Name = "WipStageLabel"
        WipStageLabel.Size = New System.Drawing.Size(62, 13)
        WipStageLabel.TabIndex = 55
        WipStageLabel.Text = "WIP Stage:"
        '
        'AfterReworkInspectedDate
        '
        Me.AfterReworkInspectedDate.DataPropertyName = "AfterReworkInspectedDate"
        Me.AfterReworkInspectedDate.HeaderText = "After Rework Inspected Date"
        Me.AfterReworkInspectedDate.Name = "AfterReworkInspectedDate"
        Me.AfterReworkInspectedDate.ReadOnly = True
        '
        'ViewUnitLocWoOperationsDataGridView
        '
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToAddRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToDeleteRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AutoGenerateColumns = False
        Me.ViewUnitLocWoOperationsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ViewUnitLocWoOperationsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderOpSerialNbID, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn29, Me.Remarks})
        Me.ViewUnitLocWoOperationsDataGridView.DataSource = Me.ViewUnitLocWoOperationsBindingSource
        Me.ViewUnitLocWoOperationsDataGridView.Location = New System.Drawing.Point(390, 69)
        Me.ViewUnitLocWoOperationsDataGridView.Name = "ViewUnitLocWoOperationsDataGridView"
        Me.ViewUnitLocWoOperationsDataGridView.ReadOnly = True
        Me.ViewUnitLocWoOperationsDataGridView.Size = New System.Drawing.Size(664, 281)
        Me.ViewUnitLocWoOperationsDataGridView.TabIndex = 61
        '
        'AfterReworkInspectionRemarks
        '
        Me.AfterReworkInspectionRemarks.DataPropertyName = "AfterReworkInspectionRemarks"
        Me.AfterReworkInspectionRemarks.HeaderText = "After Rework Inspection Remarks"
        Me.AfterReworkInspectionRemarks.Name = "AfterReworkInspectionRemarks"
        Me.AfterReworkInspectionRemarks.ReadOnly = True
        '
        'AfterReworkInspectionResult
        '
        Me.AfterReworkInspectionResult.DataPropertyName = "AfterReworkInspectionResult"
        Me.AfterReworkInspectionResult.HeaderText = "After Rework Inspection Result"
        Me.AfterReworkInspectionResult.Name = "AfterReworkInspectionResult"
        Me.AfterReworkInspectionResult.ReadOnly = True
        '
        'AfterReworkInspectedBy
        '
        Me.AfterReworkInspectedBy.DataPropertyName = "AfterReworkInspectedBy"
        Me.AfterReworkInspectedBy.HeaderText = "After Rework Inspected By"
        Me.AfterReworkInspectedBy.Name = "AfterReworkInspectedBy"
        Me.AfterReworkInspectedBy.ReadOnly = True
        '
        'txtbinCode
        '
        Me.txtbinCode.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataSetReports, "MPNForBincode.ManufacturerPartNo", True))
        Me.txtbinCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbinCode.Location = New System.Drawing.Point(169, 370)
        Me.txtbinCode.Name = "txtbinCode"
        Me.txtbinCode.ReadOnly = True
        Me.txtbinCode.Size = New System.Drawing.Size(300, 20)
        Me.txtbinCode.TabIndex = 67
        '
        'ButtonClearLastOperationBulk
        '
        Me.ButtonClearLastOperationBulk.Location = New System.Drawing.Point(672, 17)
        Me.ButtonClearLastOperationBulk.Name = "ButtonClearLastOperationBulk"
        Me.ButtonClearLastOperationBulk.Size = New System.Drawing.Size(149, 23)
        Me.ButtonClearLastOperationBulk.TabIndex = 65
        Me.ButtonClearLastOperationBulk.Text = "Clear Last Operation Bulk"
        Me.ButtonClearLastOperationBulk.UseVisualStyleBackColor = True
        '
        'btnClearLastOp
        '
        Me.btnClearLastOp.Location = New System.Drawing.Point(827, 17)
        Me.btnClearLastOp.Name = "btnClearLastOp"
        Me.btnClearLastOp.Size = New System.Drawing.Size(126, 23)
        Me.btnClearLastOp.TabIndex = 64
        Me.btnClearLastOp.Text = "Clear Last Operation"
        Me.btnClearLastOp.UseVisualStyleBackColor = True
        '
        'DebugDate
        '
        Me.DebugDate.DataPropertyName = "DebugDate"
        Me.DebugDate.HeaderText = "Debug Date"
        Me.DebugDate.Name = "DebugDate"
        Me.DebugDate.ReadOnly = True
        '
        'DebugDescription
        '
        Me.DebugDescription.DataPropertyName = "DebugDescription"
        Me.DebugDescription.HeaderText = "Debug Description"
        Me.DebugDescription.Name = "DebugDescription"
        Me.DebugDescription.ReadOnly = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.Red
        Me.Label3.Location = New System.Drawing.Point(27, 409)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 13)
        Me.Label3.TabIndex = 63
        Me.Label3.Text = "Rejection Details"
        '
        'DebugBy
        '
        Me.DebugBy.DataPropertyName = "DebugBy"
        Me.DebugBy.HeaderText = "Debug By"
        Me.DebugBy.Name = "DebugBy"
        Me.DebugBy.ReadOnly = True
        '
        'DebugAction
        '
        Me.DebugAction.DataPropertyName = "DebugAction"
        Me.DebugAction.HeaderText = "Debug Action"
        Me.DebugAction.Name = "DebugAction"
        Me.DebugAction.ReadOnly = True
        '
        'WorkOrderOpSerialNbRejectionsDataGridView
        '
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToAddRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AutoGenerateColumns = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn10, Me.DefectDetails, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DebugAction, Me.DebugDescription, Me.DebugBy, Me.DebugDate, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.AfterReworkInspectionResult, Me.AfterReworkInspectionRemarks, Me.AfterReworkInspectedBy, Me.AfterReworkInspectedDate})
        Me.WorkOrderOpSerialNbRejectionsDataGridView.DataSource = Me.WorkOrderOpSerialNbRejectionsBindingSource
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Location = New System.Drawing.Point(30, 425)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Name = "WorkOrderOpSerialNbRejectionsDataGridView"
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ReadOnly = True
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Size = New System.Drawing.Size(923, 220)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.TabIndex = 62
        '
        'DefectDetails
        '
        Me.DefectDetails.DataPropertyName = "DefectDetails"
        Me.DefectDetails.HeaderText = "Defect Details"
        Me.DefectDetails.Name = "DefectDetails"
        Me.DefectDetails.ReadOnly = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(387, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 13)
        Me.Label2.TabIndex = 60
        Me.Label2.Text = "Move History"
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(169, 17)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(195, 20)
        Me.txtSerialNb.TabIndex = 36
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(27, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 13)
        Me.Label1.TabIndex = 59
        Me.Label1.Text = "Serial Number:"
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(169, 122)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(139, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 38
        '
        'WorkOrderDateTextBox
        '
        Me.WorkOrderDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderDate", True))
        Me.WorkOrderDateTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(169, 148)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(162, 20)
        Me.WorkOrderDateTextBox.TabIndex = 40
        '
        'WorkOrderQtyTextBox
        '
        Me.WorkOrderQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderQty", True))
        Me.WorkOrderQtyTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderQtyTextBox.Location = New System.Drawing.Point(169, 174)
        Me.WorkOrderQtyTextBox.Name = "WorkOrderQtyTextBox"
        Me.WorkOrderQtyTextBox.ReadOnly = True
        Me.WorkOrderQtyTextBox.Size = New System.Drawing.Size(68, 20)
        Me.WorkOrderQtyTextBox.TabIndex = 42
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(169, 200)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(195, 20)
        Me.ProductCodeTextBox.TabIndex = 44
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(169, 226)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(215, 20)
        Me.ProductDescriptionTextBox.TabIndex = 46
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "Project", True))
        Me.ProjectTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProjectTextBox.Location = New System.Drawing.Point(169, 252)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(195, 20)
        Me.ProjectTextBox.TabIndex = 48
        '
        'BomRevNoTextBox
        '
        Me.BomRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "BomRevNo", True))
        Me.BomRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BomRevNoTextBox.Location = New System.Drawing.Point(169, 278)
        Me.BomRevNoTextBox.Name = "BomRevNoTextBox"
        Me.BomRevNoTextBox.ReadOnly = True
        Me.BomRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.BomRevNoTextBox.TabIndex = 50
        '
        'AssemblyDrawingRevNoTextBox
        '
        Me.AssemblyDrawingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "AssemblyDrawingRevNo", True))
        Me.AssemblyDrawingRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AssemblyDrawingRevNoTextBox.Location = New System.Drawing.Point(169, 304)
        Me.AssemblyDrawingRevNoTextBox.Name = "AssemblyDrawingRevNoTextBox"
        Me.AssemblyDrawingRevNoTextBox.ReadOnly = True
        Me.AssemblyDrawingRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.AssemblyDrawingRevNoTextBox.TabIndex = 52
        '
        'RoutingRevNoTextBox
        '
        Me.RoutingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "RoutingRevNo", True))
        Me.RoutingRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoutingRevNoTextBox.Location = New System.Drawing.Point(169, 330)
        Me.RoutingRevNoTextBox.Name = "RoutingRevNoTextBox"
        Me.RoutingRevNoTextBox.ReadOnly = True
        Me.RoutingRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.RoutingRevNoTextBox.TabIndex = 54
        '
        'WipStageTextBox
        '
        Me.WipStageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WipStage", True))
        Me.WipStageTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WipStageTextBox.Location = New System.Drawing.Point(169, 69)
        Me.WipStageTextBox.Name = "WipStageTextBox"
        Me.WipStageTextBox.ReadOnly = True
        Me.WipStageTextBox.Size = New System.Drawing.Size(195, 20)
        Me.WipStageTextBox.TabIndex = 56
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(169, 95)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(195, 20)
        Me.SerialNumberTextBox.TabIndex = 58
        '
        'ViewUnitLocWoOperationsBindingSource
        '
        Me.ViewUnitLocWoOperationsBindingSource.DataMember = "ViewUnitLocWoOperations"
        Me.ViewUnitLocWoOperationsBindingSource.DataSource = Me.DataSetReports
        '
        'DataSetReports
        '
        Me.DataSetReports.DataSetName = "DataSetReports"
        Me.DataSetReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "DefectCode"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Defect Code"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "Quantity"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Quantity"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Width = 70
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Technology"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Technology"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "RejectedBy"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Rejected By"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "RejectedDate"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Rejected Date"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "RepairAction"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Repair Action"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "RepairDescription"
        Me.DataGridViewTextBoxColumn15.HeaderText = "Repair Description"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "ComponentLocation"
        Me.DataGridViewTextBoxColumn16.HeaderText = "Component Location"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "ComponentPartNumber"
        Me.DataGridViewTextBoxColumn17.HeaderText = "Component Part Number"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "ComponentDescription"
        Me.DataGridViewTextBoxColumn18.HeaderText = "Component Description"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "ComponentPackage"
        Me.DataGridViewTextBoxColumn19.HeaderText = "Component Package"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "ReworkDescription"
        Me.DataGridViewTextBoxColumn20.HeaderText = "Rework Description"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "ReworkDoneBy"
        Me.DataGridViewTextBoxColumn21.HeaderText = "Rework Done By"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "ReworkDoneDate"
        Me.DataGridViewTextBoxColumn22.HeaderText = "Rework Done Date"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        '
        'WorkOrderOpSerialNbRejectionsBindingSource
        '
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataMember = "WorkOrderOpSerialNbRejections"
        Me.WorkOrderOpSerialNbRejectionsBindingSource.DataSource = Me.DataSetReports
        '
        'WorkOrderDetailsForSerialNbBindingSource
        '
        Me.WorkOrderDetailsForSerialNbBindingSource.DataMember = "WorkOrderDetailsForSerialNb"
        Me.WorkOrderDetailsForSerialNbBindingSource.DataSource = Me.DataSetReports
        '
        'WorkOrderDetailsForSerialNbTableAdapter
        '
        Me.WorkOrderDetailsForSerialNbTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetReportsTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WorkOrderOperationsTableAdapter = Nothing
        '
        'WorkOrderOpSerialNbRejectionsTableAdapter
        '
        Me.WorkOrderOpSerialNbRejectionsTableAdapter.ClearBeforeFill = True
        '
        'ViewUnitLocWoOperationsTableAdapter
        '
        Me.ViewUnitLocWoOperationsTableAdapter.ClearBeforeFill = True
        '
        'MPNForBinCodeTableAdapter
        '
        Me.MPNForBinCodeTableAdapter.ClearBeforeFill = True
        '
        'MPNForBinCodeBindingSource
        '
        Me.MPNForBinCodeBindingSource.DataMember = "MPNForBinCode"
        Me.MPNForBinCodeBindingSource.DataSource = Me.DataSetReports
        '
        'WorkOrderOpSerialNbID
        '
        Me.WorkOrderOpSerialNbID.DataPropertyName = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.HeaderText = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.Name = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.ReadOnly = True
        Me.WorkOrderOpSerialNbID.Visible = False
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "OperationSequenceNumber"
        Me.DataGridViewTextBoxColumn23.HeaderText = "Op. No."
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        Me.DataGridViewTextBoxColumn23.Width = 50
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn25.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        Me.DataGridViewTextBoxColumn25.Width = 150
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "Operator"
        Me.DataGridViewTextBoxColumn26.HeaderText = "Operator"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.ReadOnly = True
        Me.DataGridViewTextBoxColumn26.Width = 70
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "OutDateTime"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn27.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewTextBoxColumn27.HeaderText = "OutDateTime"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        Me.DataGridViewTextBoxColumn27.Width = 130
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "PassFail"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn28.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn28.HeaderText = "Pass / Fail"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        Me.DataGridViewTextBoxColumn28.Width = 50
        '
        'DataGridViewTextBoxColumn29
        '
        Me.DataGridViewTextBoxColumn29.DataPropertyName = "RejectCount"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn29.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn29.HeaderText = "Reject Count"
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.ReadOnly = True
        Me.DataGridViewTextBoxColumn29.Width = 50
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        Me.Remarks.ReadOnly = True
        Me.Remarks.Width = 120
        '
        'View_Unit_Location_Archive
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1108, 665)
        Me.Controls.Add(Me.ViewUnitLocWoOperationsDataGridView)
        Me.Controls.Add(Me.txtbinCode)
        Me.Controls.Add(Me.ButtonClearLastOperationBulk)
        Me.Controls.Add(Me.btnClearLastOp)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Me.WorkOrderOpSerialNbRejectionsDataGridView)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(WorkOrderNumberLabel)
        Me.Controls.Add(Me.WorkOrderNumberTextBox)
        Me.Controls.Add(WorkOrderDateLabel)
        Me.Controls.Add(WorkOrderQtyLabel)
        Me.Controls.Add(ProductCodeLabel)
        Me.Controls.Add(Me.WorkOrderDateTextBox)
        Me.Controls.Add(Me.WorkOrderQtyTextBox)
        Me.Controls.Add(Me.ProductCodeTextBox)
        Me.Controls.Add(ProductDescriptionLabel)
        Me.Controls.Add(Me.ProductDescriptionTextBox)
        Me.Controls.Add(ProjectLabel)
        Me.Controls.Add(Me.ProjectTextBox)
        Me.Controls.Add(BomRevNoLabel)
        Me.Controls.Add(Me.BomRevNoTextBox)
        Me.Controls.Add(AssemblyDrawingRevNoLabel)
        Me.Controls.Add(Me.AssemblyDrawingRevNoTextBox)
        Me.Controls.Add(RoutingRevNoLabel)
        Me.Controls.Add(Me.RoutingRevNoTextBox)
        Me.Controls.Add(Me.WipStageTextBox)
        Me.Controls.Add(SerialNumberLabel)
        Me.Controls.Add(Me.SerialNumberTextBox)
        Me.Controls.Add(WipStageLabel)
        Me.Name = "View_Unit_Location_Archive"
        Me.Text = "View Unit Location Archive"
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderDetailsForSerialNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MPNForBinCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AfterReworkInspectedDate As DataGridViewTextBoxColumn
    Friend WithEvents ViewUnitLocWoOperationsDataGridView As DataGridView
    Friend WithEvents ViewUnitLocWoOperationsBindingSource As BindingSource
    Friend WithEvents DataSetReports As DataSetReports
    Friend WithEvents AfterReworkInspectionRemarks As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectionResult As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectedBy As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents txtbinCode As TextBox
    Friend WithEvents ButtonClearLastOperationBulk As Button
    Friend WithEvents btnClearLastOp As Button
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DebugDate As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DebugDescription As DataGridViewTextBoxColumn
    Friend WithEvents Label3 As Label
    Friend WithEvents DebugBy As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderDetailsForSerialNbTableAdapter As DataSetReportsTableAdapters.WorkOrderDetailsForSerialNbTableAdapter
    Friend WithEvents TableAdapterManager As DataSetReportsTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderOpSerialNbRejectionsTableAdapter As DataSetReportsTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter
    Friend WithEvents ViewUnitLocWoOperationsTableAdapter As DataSetReportsTableAdapters.ViewUnitLocWoOperationsTableAdapter
    Friend WithEvents WorkOrderOpSerialNbRejectionsBindingSource As BindingSource
    Friend WithEvents MPNForBinCodeTableAdapter As DataSetReportsTableAdapters.MPNForBinCodeTableAdapter
    Friend WithEvents DebugAction As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderOpSerialNbRejectionsDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DefectDetails As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSerialNb As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents WorkOrderNumberTextBox As TextBox
    Friend WithEvents WorkOrderDetailsForSerialNbBindingSource As BindingSource
    Friend WithEvents WorkOrderDateTextBox As TextBox
    Friend WithEvents WorkOrderQtyTextBox As TextBox
    Friend WithEvents MPNForBinCodeBindingSource As BindingSource
    Friend WithEvents ProductCodeTextBox As TextBox
    Friend WithEvents ProductDescriptionTextBox As TextBox
    Friend WithEvents ProjectTextBox As TextBox
    Friend WithEvents BomRevNoTextBox As TextBox
    Friend WithEvents AssemblyDrawingRevNoTextBox As TextBox
    Friend WithEvents RoutingRevNoTextBox As TextBox
    Friend WithEvents WipStageTextBox As TextBox
    Friend WithEvents SerialNumberTextBox As TextBox
    Friend WithEvents WorkOrderOpSerialNbID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
End Class
