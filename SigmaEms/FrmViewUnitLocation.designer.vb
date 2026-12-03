<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmViewUnitLocation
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
        Dim WorkOrderDateLabel As System.Windows.Forms.Label
        Dim WorkOrderQtyLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim BomRevNoLabel As System.Windows.Forms.Label
        Dim AssemblyDrawingRevNoLabel As System.Windows.Forms.Label
        Dim RoutingRevNoLabel As System.Windows.Forms.Label
        Dim WipStageLabel As System.Windows.Forms.Label
        Dim SerialNumberLabel As System.Windows.Forms.Label
        Dim Label4 As System.Windows.Forms.Label
        Dim Label5 As System.Windows.Forms.Label
        Dim Label6 As System.Windows.Forms.Label
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.WorkOrderOpSerialNbRejectionsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DefectDetails = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReInspBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReInspDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReInspRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugAction = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectionResult = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectionRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScrapDeclared = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ViewUnitLocWoOperationsDataGridView = New System.Windows.Forms.DataGridView()
        Me.MarkElephant = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.btnClearLastOp = New System.Windows.Forms.Button()
        Me.ButtonClearLastOperationBulk = New System.Windows.Forms.Button()
        Me.txtbinCode = New System.Windows.Forms.TextBox()
        Me.btnMark = New System.Windows.Forms.Button()
        Me.txtslnbnospchar = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnShowQr = New System.Windows.Forms.Button()
        Me.txtraceabiltynumbers = New System.Windows.Forms.TextBox()
        Me.ComboBoxSlnb = New System.Windows.Forms.ComboBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.WorkOrderDetailsForSerialNbBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.WorkOrderOpSerialNbID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Emp = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OutDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ViewUnitLocWoOperationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.WorkOrderDetailsForSerialNbTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderDetailsForSerialNbTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetReportsTableAdapters.TableAdapterManager()
        Me.WorkOrderOpSerialNbRejectionsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter()
        Me.ViewUnitLocWoOperationsTableAdapter = New SigmaEms.DataSetReportsTableAdapters.ViewUnitLocWoOperationsTableAdapter()
        Me.MPNForBinCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MPNForBinCodeTableAdapter = New SigmaEms.DataSetReportsTableAdapters.MPNForBinCodeTableAdapter()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        WorkOrderDateLabel = New System.Windows.Forms.Label()
        WorkOrderQtyLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        BomRevNoLabel = New System.Windows.Forms.Label()
        AssemblyDrawingRevNoLabel = New System.Windows.Forms.Label()
        RoutingRevNoLabel = New System.Windows.Forms.Label()
        WipStageLabel = New System.Windows.Forms.Label()
        SerialNumberLabel = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        Label6 = New System.Windows.Forms.Label()
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderDetailsForSerialNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MPNForBinCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(22, 131)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 2
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(22, 157)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 4
        WorkOrderDateLabel.Text = "Work Order Date:"
        '
        'WorkOrderQtyLabel
        '
        WorkOrderQtyLabel.AutoSize = True
        WorkOrderQtyLabel.Location = New System.Drawing.Point(22, 183)
        WorkOrderQtyLabel.Name = "WorkOrderQtyLabel"
        WorkOrderQtyLabel.Size = New System.Drawing.Size(84, 13)
        WorkOrderQtyLabel.TabIndex = 6
        WorkOrderQtyLabel.Text = "Work Order Qty:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(22, 209)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 8
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(22, 235)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 10
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(22, 261)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 12
        ProjectLabel.Text = "Project:"
        '
        'BomRevNoLabel
        '
        BomRevNoLabel.AutoSize = True
        BomRevNoLabel.Location = New System.Drawing.Point(22, 287)
        BomRevNoLabel.Name = "BomRevNoLabel"
        BomRevNoLabel.Size = New System.Drawing.Size(112, 13)
        BomRevNoLabel.TabIndex = 14
        BomRevNoLabel.Text = "Internal Bom Rev No :"
        '
        'AssemblyDrawingRevNoLabel
        '
        AssemblyDrawingRevNoLabel.AutoSize = True
        AssemblyDrawingRevNoLabel.Location = New System.Drawing.Point(22, 313)
        AssemblyDrawingRevNoLabel.Name = "AssemblyDrawingRevNoLabel"
        AssemblyDrawingRevNoLabel.Size = New System.Drawing.Size(136, 13)
        AssemblyDrawingRevNoLabel.TabIndex = 16
        AssemblyDrawingRevNoLabel.Text = "Assembly Drawing Rev No:"
        '
        'RoutingRevNoLabel
        '
        RoutingRevNoLabel.AutoSize = True
        RoutingRevNoLabel.Location = New System.Drawing.Point(22, 339)
        RoutingRevNoLabel.Name = "RoutingRevNoLabel"
        RoutingRevNoLabel.Size = New System.Drawing.Size(124, 13)
        RoutingRevNoLabel.TabIndex = 18
        RoutingRevNoLabel.Text = "Customer BOM Rev No :" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'WipStageLabel
        '
        WipStageLabel.AutoSize = True
        WipStageLabel.Location = New System.Drawing.Point(22, 65)
        WipStageLabel.Name = "WipStageLabel"
        WipStageLabel.Size = New System.Drawing.Size(62, 13)
        WipStageLabel.TabIndex = 20
        WipStageLabel.Text = "WIP Stage:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(22, 104)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 22
        SerialNumberLabel.Text = "Serial Number:"
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(21, 398)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(84, 13)
        Label4.TabIndex = 34
        Label4.Text = "Bin Code Used :" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label5
        '
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(22, 430)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(196, 13)
        Label5.TabIndex = 38
        Label5.Text = "Serial Number Without Illigal Charecters:"
        '
        'Label6
        '
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(22, 373)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(98, 13)
        Label6.TabIndex = 42
        Label6.Text = "Purchase Order No"
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(164, 128)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(139, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 3
        '
        'WorkOrderDateTextBox
        '
        Me.WorkOrderDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderDate", True))
        Me.WorkOrderDateTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(164, 154)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(162, 20)
        Me.WorkOrderDateTextBox.TabIndex = 5
        '
        'WorkOrderQtyTextBox
        '
        Me.WorkOrderQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderQty", True))
        Me.WorkOrderQtyTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderQtyTextBox.Location = New System.Drawing.Point(164, 180)
        Me.WorkOrderQtyTextBox.Name = "WorkOrderQtyTextBox"
        Me.WorkOrderQtyTextBox.ReadOnly = True
        Me.WorkOrderQtyTextBox.Size = New System.Drawing.Size(68, 20)
        Me.WorkOrderQtyTextBox.TabIndex = 7
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(164, 206)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(195, 20)
        Me.ProductCodeTextBox.TabIndex = 9
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(164, 232)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(215, 20)
        Me.ProductDescriptionTextBox.TabIndex = 11
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "Project", True))
        Me.ProjectTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProjectTextBox.Location = New System.Drawing.Point(164, 258)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(195, 20)
        Me.ProjectTextBox.TabIndex = 13
        '
        'BomRevNoTextBox
        '
        Me.BomRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "BomRevNo", True))
        Me.BomRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BomRevNoTextBox.Location = New System.Drawing.Point(164, 284)
        Me.BomRevNoTextBox.Name = "BomRevNoTextBox"
        Me.BomRevNoTextBox.ReadOnly = True
        Me.BomRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.BomRevNoTextBox.TabIndex = 15
        '
        'AssemblyDrawingRevNoTextBox
        '
        Me.AssemblyDrawingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "AssemblyDrawingRevNo", True))
        Me.AssemblyDrawingRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AssemblyDrawingRevNoTextBox.Location = New System.Drawing.Point(164, 310)
        Me.AssemblyDrawingRevNoTextBox.Name = "AssemblyDrawingRevNoTextBox"
        Me.AssemblyDrawingRevNoTextBox.ReadOnly = True
        Me.AssemblyDrawingRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.AssemblyDrawingRevNoTextBox.TabIndex = 17
        '
        'RoutingRevNoTextBox
        '
        Me.RoutingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "RoutingRevNo", True))
        Me.RoutingRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoutingRevNoTextBox.Location = New System.Drawing.Point(164, 336)
        Me.RoutingRevNoTextBox.Name = "RoutingRevNoTextBox"
        Me.RoutingRevNoTextBox.ReadOnly = True
        Me.RoutingRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.RoutingRevNoTextBox.TabIndex = 19
        '
        'WipStageTextBox
        '
        Me.WipStageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WipStage", True))
        Me.WipStageTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WipStageTextBox.Location = New System.Drawing.Point(164, 62)
        Me.WipStageTextBox.Multiline = True
        Me.WipStageTextBox.Name = "WipStageTextBox"
        Me.WipStageTextBox.ReadOnly = True
        Me.WipStageTextBox.Size = New System.Drawing.Size(195, 33)
        Me.WipStageTextBox.TabIndex = 21
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(164, 101)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(195, 20)
        Me.SerialNumberTextBox.TabIndex = 23
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(163, 29)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(195, 20)
        Me.txtSerialNb.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(381, 65)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 13)
        Me.Label2.TabIndex = 27
        Me.Label2.Text = "Move History"
        '
        'WorkOrderOpSerialNbRejectionsDataGridView
        '
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToAddRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AutoGenerateColumns = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn10, Me.DefectDetails, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.ReInspBy, Me.ReInspDate, Me.ReInspRemarks, Me.DebugAction, Me.DebugDescription, Me.DebugBy, Me.DebugDate, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.AfterReworkInspectionResult, Me.AfterReworkInspectionRemarks, Me.AfterReworkInspectedBy, Me.AfterReworkInspectedDate, Me.ScrapDeclared})
        Me.WorkOrderOpSerialNbRejectionsDataGridView.DataSource = Me.WorkOrderOpSerialNbRejectionsBindingSource
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Location = New System.Drawing.Point(13, 464)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Name = "WorkOrderOpSerialNbRejectionsDataGridView"
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ReadOnly = True
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Size = New System.Drawing.Size(994, 220)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.TabIndex = 28
        '
        'DefectDetails
        '
        Me.DefectDetails.DataPropertyName = "DefectDetails"
        Me.DefectDetails.HeaderText = "Defect Details"
        Me.DefectDetails.Name = "DefectDetails"
        Me.DefectDetails.ReadOnly = True
        '
        'ReInspBy
        '
        Me.ReInspBy.DataPropertyName = "ReInspBy"
        Me.ReInspBy.HeaderText = "ReInspection Done By"
        Me.ReInspBy.Name = "ReInspBy"
        Me.ReInspBy.ReadOnly = True
        '
        'ReInspDate
        '
        Me.ReInspDate.DataPropertyName = "ReInspDate"
        Me.ReInspDate.HeaderText = "ReInspection Date"
        Me.ReInspDate.Name = "ReInspDate"
        Me.ReInspDate.ReadOnly = True
        '
        'ReInspRemarks
        '
        Me.ReInspRemarks.DataPropertyName = "ReInspRemarks"
        Me.ReInspRemarks.HeaderText = "ReInspection Remarks"
        Me.ReInspRemarks.Name = "ReInspRemarks"
        Me.ReInspRemarks.ReadOnly = True
        '
        'DebugAction
        '
        Me.DebugAction.DataPropertyName = "DebugAction"
        Me.DebugAction.HeaderText = "Debug Action"
        Me.DebugAction.Name = "DebugAction"
        Me.DebugAction.ReadOnly = True
        '
        'DebugDescription
        '
        Me.DebugDescription.DataPropertyName = "DebugDescription"
        Me.DebugDescription.HeaderText = "Debug Description"
        Me.DebugDescription.Name = "DebugDescription"
        Me.DebugDescription.ReadOnly = True
        '
        'DebugBy
        '
        Me.DebugBy.DataPropertyName = "DebugBy"
        Me.DebugBy.HeaderText = "Debug By"
        Me.DebugBy.Name = "DebugBy"
        Me.DebugBy.ReadOnly = True
        '
        'DebugDate
        '
        Me.DebugDate.DataPropertyName = "DebugDate"
        Me.DebugDate.HeaderText = "Debug Date"
        Me.DebugDate.Name = "DebugDate"
        Me.DebugDate.ReadOnly = True
        '
        'AfterReworkInspectionResult
        '
        Me.AfterReworkInspectionResult.DataPropertyName = "AfterReworkInspectionResult"
        Me.AfterReworkInspectionResult.HeaderText = "After Rework Inspection Result"
        Me.AfterReworkInspectionResult.Name = "AfterReworkInspectionResult"
        Me.AfterReworkInspectionResult.ReadOnly = True
        '
        'AfterReworkInspectionRemarks
        '
        Me.AfterReworkInspectionRemarks.DataPropertyName = "AfterReworkInspectionRemarks"
        Me.AfterReworkInspectionRemarks.HeaderText = "After Rework Inspection Remarks"
        Me.AfterReworkInspectionRemarks.Name = "AfterReworkInspectionRemarks"
        Me.AfterReworkInspectionRemarks.ReadOnly = True
        '
        'AfterReworkInspectedBy
        '
        Me.AfterReworkInspectedBy.DataPropertyName = "AfterReworkInspectedBy"
        Me.AfterReworkInspectedBy.HeaderText = "After Rework Inspected By"
        Me.AfterReworkInspectedBy.Name = "AfterReworkInspectedBy"
        Me.AfterReworkInspectedBy.ReadOnly = True
        '
        'AfterReworkInspectedDate
        '
        Me.AfterReworkInspectedDate.DataPropertyName = "AfterReworkInspectedDate"
        Me.AfterReworkInspectedDate.HeaderText = "After Rework Inspected Date"
        Me.AfterReworkInspectedDate.Name = "AfterReworkInspectedDate"
        Me.AfterReworkInspectedDate.ReadOnly = True
        '
        'ScrapDeclared
        '
        Me.ScrapDeclared.DataPropertyName = "ScrapDeclared"
        Me.ScrapDeclared.HeaderText = "ScrapDeclared"
        Me.ScrapDeclared.Name = "ScrapDeclared"
        Me.ScrapDeclared.ReadOnly = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.Red
        Me.Label3.Location = New System.Drawing.Point(13, 448)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 13)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "Rejection Details"
        '
        'ViewUnitLocWoOperationsDataGridView
        '
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToAddRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToDeleteRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AutoGenerateColumns = False
        Me.ViewUnitLocWoOperationsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ViewUnitLocWoOperationsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderOpSerialNbID, Me.DataGridViewTextBoxColumn23, Me.Stage, Me.Emp, Me.OutDateTime, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn29, Me.MarkElephant})
        Me.ViewUnitLocWoOperationsDataGridView.DataSource = Me.ViewUnitLocWoOperationsBindingSource
        Me.ViewUnitLocWoOperationsDataGridView.Location = New System.Drawing.Point(384, 81)
        Me.ViewUnitLocWoOperationsDataGridView.Name = "ViewUnitLocWoOperationsDataGridView"
        Me.ViewUnitLocWoOperationsDataGridView.ReadOnly = True
        Me.ViewUnitLocWoOperationsDataGridView.Size = New System.Drawing.Size(634, 281)
        Me.ViewUnitLocWoOperationsDataGridView.TabIndex = 27
        '
        'MarkElephant
        '
        Me.MarkElephant.HeaderText = "Mark Elephant"
        Me.MarkElephant.Name = "MarkElephant"
        Me.MarkElephant.ReadOnly = True
        Me.MarkElephant.Visible = False
        '
        'btnClearLastOp
        '
        Me.btnClearLastOp.Location = New System.Drawing.Point(892, 29)
        Me.btnClearLastOp.Name = "btnClearLastOp"
        Me.btnClearLastOp.Size = New System.Drawing.Size(126, 23)
        Me.btnClearLastOp.TabIndex = 30
        Me.btnClearLastOp.Text = "Clear Last Operation"
        Me.btnClearLastOp.UseVisualStyleBackColor = True
        '
        'ButtonClearLastOperationBulk
        '
        Me.ButtonClearLastOperationBulk.Location = New System.Drawing.Point(737, 29)
        Me.ButtonClearLastOperationBulk.Name = "ButtonClearLastOperationBulk"
        Me.ButtonClearLastOperationBulk.Size = New System.Drawing.Size(149, 23)
        Me.ButtonClearLastOperationBulk.TabIndex = 31
        Me.ButtonClearLastOperationBulk.Text = "Clear Last Operation Bulk"
        Me.ButtonClearLastOperationBulk.UseVisualStyleBackColor = True
        '
        'txtbinCode
        '
        Me.txtbinCode.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DataSetReports, "MPNForBincode.ManufacturerPartNo", True))
        Me.txtbinCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbinCode.Location = New System.Drawing.Point(163, 395)
        Me.txtbinCode.Name = "txtbinCode"
        Me.txtbinCode.ReadOnly = True
        Me.txtbinCode.Size = New System.Drawing.Size(300, 20)
        Me.txtbinCode.TabIndex = 35
        '
        'btnMark
        '
        Me.btnMark.Location = New System.Drawing.Point(943, 368)
        Me.btnMark.Name = "btnMark"
        Me.btnMark.Size = New System.Drawing.Size(75, 23)
        Me.btnMark.TabIndex = 37
        Me.btnMark.Text = "Save Marks"
        Me.btnMark.UseVisualStyleBackColor = True
        Me.btnMark.Visible = False
        '
        'txtslnbnospchar
        '
        Me.txtslnbnospchar.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "SerialNumber", True))
        Me.txtslnbnospchar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtslnbnospchar.Location = New System.Drawing.Point(236, 427)
        Me.txtslnbnospchar.Name = "txtslnbnospchar"
        Me.txtslnbnospchar.ReadOnly = True
        Me.txtslnbnospchar.Size = New System.Drawing.Size(195, 20)
        Me.txtslnbnospchar.TabIndex = 39
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(558, 373)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(76, 76)
        Me.PictureBox1.TabIndex = 40
        Me.PictureBox1.TabStop = False
        '
        'btnShowQr
        '
        Me.btnShowQr.Location = New System.Drawing.Point(437, 424)
        Me.btnShowQr.Name = "btnShowQr"
        Me.btnShowQr.Size = New System.Drawing.Size(76, 25)
        Me.btnShowQr.TabIndex = 41
        Me.btnShowQr.Text = "Show QR"
        Me.btnShowQr.UseVisualStyleBackColor = True
        '
        'txtraceabiltynumbers
        '
        Me.txtraceabiltynumbers.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "PurchaseOrderNo", True))
        Me.txtraceabiltynumbers.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtraceabiltynumbers.Location = New System.Drawing.Point(163, 370)
        Me.txtraceabiltynumbers.Name = "txtraceabiltynumbers"
        Me.txtraceabiltynumbers.ReadOnly = True
        Me.txtraceabiltynumbers.Size = New System.Drawing.Size(246, 20)
        Me.txtraceabiltynumbers.TabIndex = 43
        '
        'ComboBoxSlnb
        '
        Me.ComboBoxSlnb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxSlnb.FormattingEnabled = True
        Me.ComboBoxSlnb.Items.AddRange(New Object() {"Serial Number", "Sub Assembly"})
        Me.ComboBoxSlnb.Location = New System.Drawing.Point(24, 28)
        Me.ComboBoxSlnb.Name = "ComboBoxSlnb"
        Me.ComboBoxSlnb.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxSlnb.TabIndex = 44
        Me.ToolTip1.SetToolTip(Me.ComboBoxSlnb, "when you select 'Sub Assembly' in drop down " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "the unit location will return the l" &
        "ocation of parent serial number")
        '
        'WorkOrderDetailsForSerialNbBindingSource
        '
        Me.WorkOrderDetailsForSerialNbBindingSource.DataMember = "WorkOrderDetailsForSerialNb"
        Me.WorkOrderDetailsForSerialNbBindingSource.DataSource = Me.DataSetReports
        '
        'DataSetReports
        '
        Me.DataSetReports.DataSetName = "DataSetReports"
        Me.DataSetReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'Stage
        '
        Me.Stage.DataPropertyName = "Stage"
        Me.Stage.HeaderText = "Stage"
        Me.Stage.Name = "Stage"
        Me.Stage.ReadOnly = True
        Me.Stage.Width = 150
        '
        'Emp
        '
        Me.Emp.DataPropertyName = "Operator"
        Me.Emp.HeaderText = "Operator"
        Me.Emp.Name = "Emp"
        Me.Emp.ReadOnly = True
        Me.Emp.Width = 70
        '
        'OutDateTime
        '
        Me.OutDateTime.DataPropertyName = "OutDateTime"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.OutDateTime.DefaultCellStyle = DataGridViewCellStyle4
        Me.OutDateTime.HeaderText = "OutDateTime"
        Me.OutDateTime.Name = "OutDateTime"
        Me.OutDateTime.ReadOnly = True
        Me.OutDateTime.Width = 130
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "PassFail"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn28.DefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridViewTextBoxColumn28.HeaderText = "Pass / Fail"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        Me.DataGridViewTextBoxColumn28.Width = 50
        '
        'DataGridViewTextBoxColumn29
        '
        Me.DataGridViewTextBoxColumn29.DataPropertyName = "RejectCount"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn29.DefaultCellStyle = DataGridViewCellStyle6
        Me.DataGridViewTextBoxColumn29.HeaderText = "Reject Count"
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.ReadOnly = True
        Me.DataGridViewTextBoxColumn29.Width = 50
        '
        'ViewUnitLocWoOperationsBindingSource
        '
        Me.ViewUnitLocWoOperationsBindingSource.DataMember = "ViewUnitLocWoOperations"
        Me.ViewUnitLocWoOperationsBindingSource.DataSource = Me.DataSetReports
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
        'MPNForBinCodeBindingSource
        '
        Me.MPNForBinCodeBindingSource.DataMember = "MPNForBinCode"
        Me.MPNForBinCodeBindingSource.DataSource = Me.DataSetReports
        '
        'MPNForBinCodeTableAdapter
        '
        Me.MPNForBinCodeTableAdapter.ClearBeforeFill = True
        '
        'FrmViewUnitLocation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1030, 695)
        Me.Controls.Add(Me.ComboBoxSlnb)
        Me.Controls.Add(Me.txtraceabiltynumbers)
        Me.Controls.Add(Label6)
        Me.Controls.Add(Me.btnShowQr)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Label5)
        Me.Controls.Add(Me.txtslnbnospchar)
        Me.Controls.Add(Me.btnMark)
        Me.Controls.Add(Me.txtbinCode)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Me.ButtonClearLastOperationBulk)
        Me.Controls.Add(Me.btnClearLastOp)
        Me.Controls.Add(Me.ViewUnitLocWoOperationsDataGridView)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.WorkOrderOpSerialNbRejectionsDataGridView)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(WorkOrderNumberLabel)
        Me.Controls.Add(Me.WorkOrderNumberTextBox)
        Me.Controls.Add(WorkOrderDateLabel)
        Me.Controls.Add(Me.WorkOrderDateTextBox)
        Me.Controls.Add(WorkOrderQtyLabel)
        Me.Controls.Add(Me.WorkOrderQtyTextBox)
        Me.Controls.Add(ProductCodeLabel)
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
        Me.Controls.Add(WipStageLabel)
        Me.Controls.Add(Me.WipStageTextBox)
        Me.Controls.Add(SerialNumberLabel)
        Me.Controls.Add(Me.SerialNumberTextBox)
        Me.Name = "FrmViewUnitLocation"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "View Unit Location"
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderDetailsForSerialNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejectionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MPNForBinCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetReports As SigmaEms.DataSetReports
    Friend WithEvents WorkOrderDetailsForSerialNbBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderDetailsForSerialNbTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderDetailsForSerialNbTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetReportsTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderDateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderQtyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductDescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProjectTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BomRevNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AssemblyDrawingRevNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RoutingRevNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WipStageTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SerialNumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents txtSerialNb As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents WorkOrderOpSerialNbRejectionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderOpSerialNbRejectionsTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderOpSerialNbRejectionsTableAdapter
    Friend WithEvents WorkOrderOpSerialNbRejectionsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ViewUnitLocWoOperationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ViewUnitLocWoOperationsTableAdapter As SigmaEms.DataSetReportsTableAdapters.ViewUnitLocWoOperationsTableAdapter
    Friend WithEvents ViewUnitLocWoOperationsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnClearLastOp As Button
    Friend WithEvents ButtonClearLastOperationBulk As Button
    Friend WithEvents txtbinCode As TextBox
    Friend WithEvents MPNForBinCodeBindingSource As BindingSource
    Friend WithEvents MPNForBinCodeTableAdapter As DataSetReportsTableAdapters.MPNForBinCodeTableAdapter
    Friend WithEvents btnMark As Button
    Friend WithEvents WorkOrderOpSerialNbID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents Stage As DataGridViewTextBoxColumn
    Friend WithEvents Emp As DataGridViewTextBoxColumn
    Friend WithEvents OutDateTime As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As DataGridViewTextBoxColumn
    Friend WithEvents MarkElephant As DataGridViewCheckBoxColumn
    Friend WithEvents txtslnbnospchar As TextBox
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DefectDetails As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents ReInspBy As DataGridViewTextBoxColumn
    Friend WithEvents ReInspDate As DataGridViewTextBoxColumn
    Friend WithEvents ReInspRemarks As DataGridViewTextBoxColumn
    Friend WithEvents DebugAction As DataGridViewTextBoxColumn
    Friend WithEvents DebugDescription As DataGridViewTextBoxColumn
    Friend WithEvents DebugBy As DataGridViewTextBoxColumn
    Friend WithEvents DebugDate As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectionResult As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectionRemarks As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectedBy As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectedDate As DataGridViewTextBoxColumn
    Friend WithEvents ScrapDeclared As DataGridViewCheckBoxColumn
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnShowQr As Button
    Friend WithEvents txtraceabiltynumbers As TextBox
    Friend WithEvents ComboBoxSlnb As ComboBox
    Friend WithEvents ToolTip1 As ToolTip
End Class
