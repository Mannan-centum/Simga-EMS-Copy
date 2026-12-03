<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmViewArchiveUnitLocation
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
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderDetailsForSerialNbBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsArchiveDataset1 = New SigmaEms.SigmaEmsArchiveDataset()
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
        Me.WorkOrderOpSerialNbRejectionsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DefectCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuantityDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DefectDetails = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TechnologyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RejectedByDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RejectedDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugAction = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RepairActionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RepairDescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentLocationDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentDescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPackageDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReworkDescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReworkDoneByDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectionResult = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectionRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReworkDoneDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DefectDetailsDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugActionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugDescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugByDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DebugDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectionResultDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectionRemarksDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectedByDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AfterReworkInspectedDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderOpSerialNbRejections1BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsArchiveDataset = New SigmaEms.SigmaEmsArchiveDataset()
        Me.ViewUnitLocWoOperationsDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderOpSerialNbID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationSequenceNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StageDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperatorDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OutDateTimeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PassFailDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RejectCountDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ViewUnitLocWoOperationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsArchiveDatasetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderDetailsForSerialNbTableAdapter = New SigmaEms.SigmaEmsArchiveDatasetTableAdapters.WorkOrderDetailsForSerialNbTableAdapter()
        Me.WorkOrderOpSerialNbRejections1TableAdapter = New SigmaEms.SigmaEmsArchiveDatasetTableAdapters.WorkOrderOpSerialNbRejections1TableAdapter()
        Me.ViewUnitLocWoOperationsTableAdapter = New SigmaEms.SigmaEmsArchiveDatasetTableAdapters.ViewUnitLocWoOperationsTableAdapter()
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
        CType(Me.WorkOrderDetailsForSerialNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsArchiveDataset1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderOpSerialNbRejections1BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsArchiveDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsArchiveDatasetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(29, 134)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 26
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderDateLabel
        '
        WorkOrderDateLabel.AutoSize = True
        WorkOrderDateLabel.Location = New System.Drawing.Point(29, 160)
        WorkOrderDateLabel.Name = "WorkOrderDateLabel"
        WorkOrderDateLabel.Size = New System.Drawing.Size(91, 13)
        WorkOrderDateLabel.TabIndex = 28
        WorkOrderDateLabel.Text = "Work Order Date:"
        '
        'WorkOrderQtyLabel
        '
        WorkOrderQtyLabel.AutoSize = True
        WorkOrderQtyLabel.Location = New System.Drawing.Point(29, 186)
        WorkOrderQtyLabel.Name = "WorkOrderQtyLabel"
        WorkOrderQtyLabel.Size = New System.Drawing.Size(84, 13)
        WorkOrderQtyLabel.TabIndex = 30
        WorkOrderQtyLabel.Text = "Work Order Qty:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(29, 212)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(75, 13)
        ProductCodeLabel.TabIndex = 32
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(29, 238)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(103, 13)
        ProductDescriptionLabel.TabIndex = 34
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(29, 264)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(43, 13)
        ProjectLabel.TabIndex = 36
        ProjectLabel.Text = "Project:"
        '
        'BomRevNoLabel
        '
        BomRevNoLabel.AutoSize = True
        BomRevNoLabel.Location = New System.Drawing.Point(29, 290)
        BomRevNoLabel.Name = "BomRevNoLabel"
        BomRevNoLabel.Size = New System.Drawing.Size(112, 13)
        BomRevNoLabel.TabIndex = 38
        BomRevNoLabel.Text = "Internal Bom Rev No :"
        '
        'AssemblyDrawingRevNoLabel
        '
        AssemblyDrawingRevNoLabel.AutoSize = True
        AssemblyDrawingRevNoLabel.Location = New System.Drawing.Point(29, 316)
        AssemblyDrawingRevNoLabel.Name = "AssemblyDrawingRevNoLabel"
        AssemblyDrawingRevNoLabel.Size = New System.Drawing.Size(136, 13)
        AssemblyDrawingRevNoLabel.TabIndex = 40
        AssemblyDrawingRevNoLabel.Text = "Assembly Drawing Rev No:"
        '
        'RoutingRevNoLabel
        '
        RoutingRevNoLabel.AutoSize = True
        RoutingRevNoLabel.Location = New System.Drawing.Point(29, 342)
        RoutingRevNoLabel.Name = "RoutingRevNoLabel"
        RoutingRevNoLabel.Size = New System.Drawing.Size(124, 13)
        RoutingRevNoLabel.TabIndex = 42
        RoutingRevNoLabel.Text = "Customer BOM Rev No :" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'WipStageLabel
        '
        WipStageLabel.AutoSize = True
        WipStageLabel.Location = New System.Drawing.Point(29, 81)
        WipStageLabel.Name = "WipStageLabel"
        WipStageLabel.Size = New System.Drawing.Size(62, 13)
        WipStageLabel.TabIndex = 44
        WipStageLabel.Text = "WIP Stage:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(29, 107)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(76, 13)
        SerialNumberLabel.TabIndex = 46
        SerialNumberLabel.Text = "Serial Number:"
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(171, 26)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(195, 20)
        Me.txtSerialNb.TabIndex = 25
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 13)
        Me.Label1.TabIndex = 48
        Me.Label1.Text = "Serial Number:"
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(171, 131)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(139, 20)
        Me.WorkOrderNumberTextBox.TabIndex = 27
        '
        'WorkOrderDetailsForSerialNbBindingSource
        '
        Me.WorkOrderDetailsForSerialNbBindingSource.DataMember = "WorkOrderDetailsForSerialNb"
        Me.WorkOrderDetailsForSerialNbBindingSource.DataSource = Me.SigmaEmsArchiveDataset1
        '
        'SigmaEmsArchiveDataset1
        '
        Me.SigmaEmsArchiveDataset1.DataSetName = "SigmaEmsArchiveDataset"
        Me.SigmaEmsArchiveDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'WorkOrderDateTextBox
        '
        Me.WorkOrderDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderDate", True))
        Me.WorkOrderDateTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderDateTextBox.Location = New System.Drawing.Point(171, 157)
        Me.WorkOrderDateTextBox.Name = "WorkOrderDateTextBox"
        Me.WorkOrderDateTextBox.ReadOnly = True
        Me.WorkOrderDateTextBox.Size = New System.Drawing.Size(162, 20)
        Me.WorkOrderDateTextBox.TabIndex = 29
        '
        'WorkOrderQtyTextBox
        '
        Me.WorkOrderQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WorkOrderQty", True))
        Me.WorkOrderQtyTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkOrderQtyTextBox.Location = New System.Drawing.Point(171, 183)
        Me.WorkOrderQtyTextBox.Name = "WorkOrderQtyTextBox"
        Me.WorkOrderQtyTextBox.ReadOnly = True
        Me.WorkOrderQtyTextBox.Size = New System.Drawing.Size(68, 20)
        Me.WorkOrderQtyTextBox.TabIndex = 31
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(171, 209)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(195, 20)
        Me.ProductCodeTextBox.TabIndex = 33
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(171, 235)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(215, 20)
        Me.ProductDescriptionTextBox.TabIndex = 35
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "Project", True))
        Me.ProjectTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProjectTextBox.Location = New System.Drawing.Point(171, 261)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(195, 20)
        Me.ProjectTextBox.TabIndex = 37
        '
        'BomRevNoTextBox
        '
        Me.BomRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "BomRevNo", True))
        Me.BomRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BomRevNoTextBox.Location = New System.Drawing.Point(171, 287)
        Me.BomRevNoTextBox.Name = "BomRevNoTextBox"
        Me.BomRevNoTextBox.ReadOnly = True
        Me.BomRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.BomRevNoTextBox.TabIndex = 39
        '
        'AssemblyDrawingRevNoTextBox
        '
        Me.AssemblyDrawingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "AssemblyDrawingRevNo", True))
        Me.AssemblyDrawingRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AssemblyDrawingRevNoTextBox.Location = New System.Drawing.Point(171, 313)
        Me.AssemblyDrawingRevNoTextBox.Name = "AssemblyDrawingRevNoTextBox"
        Me.AssemblyDrawingRevNoTextBox.ReadOnly = True
        Me.AssemblyDrawingRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.AssemblyDrawingRevNoTextBox.TabIndex = 41
        '
        'RoutingRevNoTextBox
        '
        Me.RoutingRevNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "RoutingRevNo", True))
        Me.RoutingRevNoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoutingRevNoTextBox.Location = New System.Drawing.Point(171, 339)
        Me.RoutingRevNoTextBox.Name = "RoutingRevNoTextBox"
        Me.RoutingRevNoTextBox.ReadOnly = True
        Me.RoutingRevNoTextBox.Size = New System.Drawing.Size(68, 20)
        Me.RoutingRevNoTextBox.TabIndex = 43
        '
        'WipStageTextBox
        '
        Me.WipStageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "WipStage", True))
        Me.WipStageTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WipStageTextBox.Location = New System.Drawing.Point(171, 78)
        Me.WipStageTextBox.Name = "WipStageTextBox"
        Me.WipStageTextBox.ReadOnly = True
        Me.WipStageTextBox.Size = New System.Drawing.Size(195, 20)
        Me.WipStageTextBox.TabIndex = 45
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderDetailsForSerialNbBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(171, 104)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(195, 20)
        Me.SerialNumberTextBox.TabIndex = 47
        '
        'WorkOrderOpSerialNbRejectionsDataGridView
        '
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToAddRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.AutoGenerateColumns = False
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DefectCodeDataGridViewTextBoxColumn, Me.QuantityDataGridViewTextBoxColumn, Me.DefectDetails, Me.TechnologyDataGridViewTextBoxColumn, Me.RejectedByDataGridViewTextBoxColumn, Me.RejectedDateDataGridViewTextBoxColumn, Me.DebugAction, Me.DebugDescription, Me.DebugBy, Me.DebugDate, Me.RepairActionDataGridViewTextBoxColumn, Me.RepairDescriptionDataGridViewTextBoxColumn, Me.ComponentLocationDataGridViewTextBoxColumn, Me.ComponentPartNumberDataGridViewTextBoxColumn, Me.ComponentDescriptionDataGridViewTextBoxColumn, Me.ComponentPackageDataGridViewTextBoxColumn, Me.ReworkDescriptionDataGridViewTextBoxColumn, Me.ReworkDoneByDataGridViewTextBoxColumn, Me.AfterReworkInspectionResult, Me.AfterReworkInspectionRemarks, Me.AfterReworkInspectedBy, Me.AfterReworkInspectedDate, Me.ReworkDoneDateDataGridViewTextBoxColumn, Me.DefectDetailsDataGridViewTextBoxColumn, Me.DebugActionDataGridViewTextBoxColumn, Me.DebugDescriptionDataGridViewTextBoxColumn, Me.DebugByDataGridViewTextBoxColumn, Me.DebugDateDataGridViewTextBoxColumn, Me.AfterReworkInspectionResultDataGridViewTextBoxColumn, Me.AfterReworkInspectionRemarksDataGridViewTextBoxColumn, Me.AfterReworkInspectedByDataGridViewTextBoxColumn, Me.AfterReworkInspectedDateDataGridViewTextBoxColumn})
        Me.WorkOrderOpSerialNbRejectionsDataGridView.DataSource = Me.WorkOrderOpSerialNbRejections1BindingSource
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Location = New System.Drawing.Point(12, 380)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Name = "WorkOrderOpSerialNbRejectionsDataGridView"
        Me.WorkOrderOpSerialNbRejectionsDataGridView.ReadOnly = True
        Me.WorkOrderOpSerialNbRejectionsDataGridView.Size = New System.Drawing.Size(1099, 251)
        Me.WorkOrderOpSerialNbRejectionsDataGridView.TabIndex = 51
        '
        'DefectCodeDataGridViewTextBoxColumn
        '
        Me.DefectCodeDataGridViewTextBoxColumn.DataPropertyName = "DefectCode"
        Me.DefectCodeDataGridViewTextBoxColumn.HeaderText = "DefectCode"
        Me.DefectCodeDataGridViewTextBoxColumn.Name = "DefectCodeDataGridViewTextBoxColumn"
        Me.DefectCodeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'QuantityDataGridViewTextBoxColumn
        '
        Me.QuantityDataGridViewTextBoxColumn.DataPropertyName = "Quantity"
        Me.QuantityDataGridViewTextBoxColumn.HeaderText = "Quantity"
        Me.QuantityDataGridViewTextBoxColumn.Name = "QuantityDataGridViewTextBoxColumn"
        Me.QuantityDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DefectDetails
        '
        Me.DefectDetails.DataPropertyName = "DefectDetails"
        Me.DefectDetails.HeaderText = "Defect Details"
        Me.DefectDetails.Name = "DefectDetails"
        Me.DefectDetails.ReadOnly = True
        '
        'TechnologyDataGridViewTextBoxColumn
        '
        Me.TechnologyDataGridViewTextBoxColumn.DataPropertyName = "Technology"
        Me.TechnologyDataGridViewTextBoxColumn.HeaderText = "Technology"
        Me.TechnologyDataGridViewTextBoxColumn.Name = "TechnologyDataGridViewTextBoxColumn"
        Me.TechnologyDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RejectedByDataGridViewTextBoxColumn
        '
        Me.RejectedByDataGridViewTextBoxColumn.DataPropertyName = "RejectedBy"
        Me.RejectedByDataGridViewTextBoxColumn.HeaderText = "RejectedBy"
        Me.RejectedByDataGridViewTextBoxColumn.Name = "RejectedByDataGridViewTextBoxColumn"
        Me.RejectedByDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RejectedDateDataGridViewTextBoxColumn
        '
        Me.RejectedDateDataGridViewTextBoxColumn.DataPropertyName = "RejectedDate"
        Me.RejectedDateDataGridViewTextBoxColumn.HeaderText = "RejectedDate"
        Me.RejectedDateDataGridViewTextBoxColumn.Name = "RejectedDateDataGridViewTextBoxColumn"
        Me.RejectedDateDataGridViewTextBoxColumn.ReadOnly = True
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
        'RepairActionDataGridViewTextBoxColumn
        '
        Me.RepairActionDataGridViewTextBoxColumn.DataPropertyName = "RepairAction"
        Me.RepairActionDataGridViewTextBoxColumn.HeaderText = "RepairAction"
        Me.RepairActionDataGridViewTextBoxColumn.Name = "RepairActionDataGridViewTextBoxColumn"
        Me.RepairActionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RepairDescriptionDataGridViewTextBoxColumn
        '
        Me.RepairDescriptionDataGridViewTextBoxColumn.DataPropertyName = "RepairDescription"
        Me.RepairDescriptionDataGridViewTextBoxColumn.HeaderText = "RepairDescription"
        Me.RepairDescriptionDataGridViewTextBoxColumn.Name = "RepairDescriptionDataGridViewTextBoxColumn"
        Me.RepairDescriptionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ComponentLocationDataGridViewTextBoxColumn
        '
        Me.ComponentLocationDataGridViewTextBoxColumn.DataPropertyName = "ComponentLocation"
        Me.ComponentLocationDataGridViewTextBoxColumn.HeaderText = "ComponentLocation"
        Me.ComponentLocationDataGridViewTextBoxColumn.Name = "ComponentLocationDataGridViewTextBoxColumn"
        Me.ComponentLocationDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ComponentPartNumberDataGridViewTextBoxColumn
        '
        Me.ComponentPartNumberDataGridViewTextBoxColumn.DataPropertyName = "ComponentPartNumber"
        Me.ComponentPartNumberDataGridViewTextBoxColumn.HeaderText = "ComponentPartNumber"
        Me.ComponentPartNumberDataGridViewTextBoxColumn.Name = "ComponentPartNumberDataGridViewTextBoxColumn"
        Me.ComponentPartNumberDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ComponentDescriptionDataGridViewTextBoxColumn
        '
        Me.ComponentDescriptionDataGridViewTextBoxColumn.DataPropertyName = "ComponentDescription"
        Me.ComponentDescriptionDataGridViewTextBoxColumn.HeaderText = "ComponentDescription"
        Me.ComponentDescriptionDataGridViewTextBoxColumn.Name = "ComponentDescriptionDataGridViewTextBoxColumn"
        Me.ComponentDescriptionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ComponentPackageDataGridViewTextBoxColumn
        '
        Me.ComponentPackageDataGridViewTextBoxColumn.DataPropertyName = "ComponentPackage"
        Me.ComponentPackageDataGridViewTextBoxColumn.HeaderText = "ComponentPackage"
        Me.ComponentPackageDataGridViewTextBoxColumn.Name = "ComponentPackageDataGridViewTextBoxColumn"
        Me.ComponentPackageDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ReworkDescriptionDataGridViewTextBoxColumn
        '
        Me.ReworkDescriptionDataGridViewTextBoxColumn.DataPropertyName = "ReworkDescription"
        Me.ReworkDescriptionDataGridViewTextBoxColumn.HeaderText = "ReworkDescription"
        Me.ReworkDescriptionDataGridViewTextBoxColumn.Name = "ReworkDescriptionDataGridViewTextBoxColumn"
        Me.ReworkDescriptionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ReworkDoneByDataGridViewTextBoxColumn
        '
        Me.ReworkDoneByDataGridViewTextBoxColumn.DataPropertyName = "ReworkDoneBy"
        Me.ReworkDoneByDataGridViewTextBoxColumn.HeaderText = "ReworkDoneBy"
        Me.ReworkDoneByDataGridViewTextBoxColumn.Name = "ReworkDoneByDataGridViewTextBoxColumn"
        Me.ReworkDoneByDataGridViewTextBoxColumn.ReadOnly = True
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
        'ReworkDoneDateDataGridViewTextBoxColumn
        '
        Me.ReworkDoneDateDataGridViewTextBoxColumn.DataPropertyName = "ReworkDoneDate"
        Me.ReworkDoneDateDataGridViewTextBoxColumn.HeaderText = "ReworkDoneDate"
        Me.ReworkDoneDateDataGridViewTextBoxColumn.Name = "ReworkDoneDateDataGridViewTextBoxColumn"
        Me.ReworkDoneDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DefectDetailsDataGridViewTextBoxColumn
        '
        Me.DefectDetailsDataGridViewTextBoxColumn.DataPropertyName = "DefectDetails"
        Me.DefectDetailsDataGridViewTextBoxColumn.HeaderText = "DefectDetails"
        Me.DefectDetailsDataGridViewTextBoxColumn.Name = "DefectDetailsDataGridViewTextBoxColumn"
        Me.DefectDetailsDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DebugActionDataGridViewTextBoxColumn
        '
        Me.DebugActionDataGridViewTextBoxColumn.DataPropertyName = "DebugAction"
        Me.DebugActionDataGridViewTextBoxColumn.HeaderText = "DebugAction"
        Me.DebugActionDataGridViewTextBoxColumn.Name = "DebugActionDataGridViewTextBoxColumn"
        Me.DebugActionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DebugDescriptionDataGridViewTextBoxColumn
        '
        Me.DebugDescriptionDataGridViewTextBoxColumn.DataPropertyName = "DebugDescription"
        Me.DebugDescriptionDataGridViewTextBoxColumn.HeaderText = "DebugDescription"
        Me.DebugDescriptionDataGridViewTextBoxColumn.Name = "DebugDescriptionDataGridViewTextBoxColumn"
        Me.DebugDescriptionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DebugByDataGridViewTextBoxColumn
        '
        Me.DebugByDataGridViewTextBoxColumn.DataPropertyName = "DebugBy"
        Me.DebugByDataGridViewTextBoxColumn.HeaderText = "DebugBy"
        Me.DebugByDataGridViewTextBoxColumn.Name = "DebugByDataGridViewTextBoxColumn"
        Me.DebugByDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DebugDateDataGridViewTextBoxColumn
        '
        Me.DebugDateDataGridViewTextBoxColumn.DataPropertyName = "DebugDate"
        Me.DebugDateDataGridViewTextBoxColumn.HeaderText = "DebugDate"
        Me.DebugDateDataGridViewTextBoxColumn.Name = "DebugDateDataGridViewTextBoxColumn"
        Me.DebugDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AfterReworkInspectionResultDataGridViewTextBoxColumn
        '
        Me.AfterReworkInspectionResultDataGridViewTextBoxColumn.DataPropertyName = "AfterReworkInspectionResult"
        Me.AfterReworkInspectionResultDataGridViewTextBoxColumn.HeaderText = "AfterReworkInspectionResult"
        Me.AfterReworkInspectionResultDataGridViewTextBoxColumn.Name = "AfterReworkInspectionResultDataGridViewTextBoxColumn"
        Me.AfterReworkInspectionResultDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AfterReworkInspectionRemarksDataGridViewTextBoxColumn
        '
        Me.AfterReworkInspectionRemarksDataGridViewTextBoxColumn.DataPropertyName = "AfterReworkInspectionRemarks"
        Me.AfterReworkInspectionRemarksDataGridViewTextBoxColumn.HeaderText = "AfterReworkInspectionRemarks"
        Me.AfterReworkInspectionRemarksDataGridViewTextBoxColumn.Name = "AfterReworkInspectionRemarksDataGridViewTextBoxColumn"
        Me.AfterReworkInspectionRemarksDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AfterReworkInspectedByDataGridViewTextBoxColumn
        '
        Me.AfterReworkInspectedByDataGridViewTextBoxColumn.DataPropertyName = "AfterReworkInspectedBy"
        Me.AfterReworkInspectedByDataGridViewTextBoxColumn.HeaderText = "AfterReworkInspectedBy"
        Me.AfterReworkInspectedByDataGridViewTextBoxColumn.Name = "AfterReworkInspectedByDataGridViewTextBoxColumn"
        Me.AfterReworkInspectedByDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AfterReworkInspectedDateDataGridViewTextBoxColumn
        '
        Me.AfterReworkInspectedDateDataGridViewTextBoxColumn.DataPropertyName = "AfterReworkInspectedDate"
        Me.AfterReworkInspectedDateDataGridViewTextBoxColumn.HeaderText = "AfterReworkInspectedDate"
        Me.AfterReworkInspectedDateDataGridViewTextBoxColumn.Name = "AfterReworkInspectedDateDataGridViewTextBoxColumn"
        Me.AfterReworkInspectedDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'WorkOrderOpSerialNbRejections1BindingSource
        '
        Me.WorkOrderOpSerialNbRejections1BindingSource.DataMember = "WorkOrderOpSerialNbRejections1"
        Me.WorkOrderOpSerialNbRejections1BindingSource.DataSource = Me.SigmaEmsArchiveDataset
        '
        'SigmaEmsArchiveDataset
        '
        Me.SigmaEmsArchiveDataset.DataSetName = "SigmaEmsArchiveDataset"
        Me.SigmaEmsArchiveDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ViewUnitLocWoOperationsDataGridView
        '
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToAddRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AllowUserToDeleteRows = False
        Me.ViewUnitLocWoOperationsDataGridView.AutoGenerateColumns = False
        Me.ViewUnitLocWoOperationsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ViewUnitLocWoOperationsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderOpSerialNbID, Me.OperationSequenceNumberDataGridViewTextBoxColumn, Me.StageDataGridViewTextBoxColumn, Me.OperatorDataGridViewTextBoxColumn, Me.OutDateTimeDataGridViewTextBoxColumn, Me.PassFailDataGridViewTextBoxColumn, Me.RejectCountDataGridViewTextBoxColumn})
        Me.ViewUnitLocWoOperationsDataGridView.DataSource = Me.ViewUnitLocWoOperationsBindingSource
        Me.ViewUnitLocWoOperationsDataGridView.Location = New System.Drawing.Point(427, 74)
        Me.ViewUnitLocWoOperationsDataGridView.Name = "ViewUnitLocWoOperationsDataGridView"
        Me.ViewUnitLocWoOperationsDataGridView.ReadOnly = True
        Me.ViewUnitLocWoOperationsDataGridView.Size = New System.Drawing.Size(658, 281)
        Me.ViewUnitLocWoOperationsDataGridView.TabIndex = 52
        '
        'WorkOrderOpSerialNbID
        '
        Me.WorkOrderOpSerialNbID.DataPropertyName = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.HeaderText = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.Name = "WorkOrderOpSerialNbID"
        Me.WorkOrderOpSerialNbID.ReadOnly = True
        '
        'OperationSequenceNumberDataGridViewTextBoxColumn
        '
        Me.OperationSequenceNumberDataGridViewTextBoxColumn.DataPropertyName = "OperationSequenceNumber"
        Me.OperationSequenceNumberDataGridViewTextBoxColumn.HeaderText = "Op. No"
        Me.OperationSequenceNumberDataGridViewTextBoxColumn.Name = "OperationSequenceNumberDataGridViewTextBoxColumn"
        Me.OperationSequenceNumberDataGridViewTextBoxColumn.ReadOnly = True
        '
        'StageDataGridViewTextBoxColumn
        '
        Me.StageDataGridViewTextBoxColumn.DataPropertyName = "Stage"
        Me.StageDataGridViewTextBoxColumn.HeaderText = "Stage"
        Me.StageDataGridViewTextBoxColumn.Name = "StageDataGridViewTextBoxColumn"
        Me.StageDataGridViewTextBoxColumn.ReadOnly = True
        '
        'OperatorDataGridViewTextBoxColumn
        '
        Me.OperatorDataGridViewTextBoxColumn.DataPropertyName = "Operator"
        Me.OperatorDataGridViewTextBoxColumn.HeaderText = "Operator"
        Me.OperatorDataGridViewTextBoxColumn.Name = "OperatorDataGridViewTextBoxColumn"
        Me.OperatorDataGridViewTextBoxColumn.ReadOnly = True
        '
        'OutDateTimeDataGridViewTextBoxColumn
        '
        Me.OutDateTimeDataGridViewTextBoxColumn.DataPropertyName = "OutDateTime"
        Me.OutDateTimeDataGridViewTextBoxColumn.HeaderText = "OutDateTime"
        Me.OutDateTimeDataGridViewTextBoxColumn.Name = "OutDateTimeDataGridViewTextBoxColumn"
        Me.OutDateTimeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'PassFailDataGridViewTextBoxColumn
        '
        Me.PassFailDataGridViewTextBoxColumn.DataPropertyName = "PassFail"
        Me.PassFailDataGridViewTextBoxColumn.HeaderText = "Pass Fail"
        Me.PassFailDataGridViewTextBoxColumn.Name = "PassFailDataGridViewTextBoxColumn"
        Me.PassFailDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RejectCountDataGridViewTextBoxColumn
        '
        Me.RejectCountDataGridViewTextBoxColumn.DataPropertyName = "RejectCount"
        Me.RejectCountDataGridViewTextBoxColumn.HeaderText = "Reject Count"
        Me.RejectCountDataGridViewTextBoxColumn.Name = "RejectCountDataGridViewTextBoxColumn"
        Me.RejectCountDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ViewUnitLocWoOperationsBindingSource
        '
        Me.ViewUnitLocWoOperationsBindingSource.DataMember = "ViewUnitLocWoOperations"
        Me.ViewUnitLocWoOperationsBindingSource.DataSource = Me.SigmaEmsArchiveDataset
        '
        'SigmaEmsArchiveDatasetBindingSource
        '
        Me.SigmaEmsArchiveDatasetBindingSource.DataSource = Me.SigmaEmsArchiveDataset
        Me.SigmaEmsArchiveDatasetBindingSource.Position = 0
        '
        'WorkOrderDetailsForSerialNbTableAdapter
        '
        Me.WorkOrderDetailsForSerialNbTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderOpSerialNbRejections1TableAdapter
        '
        Me.WorkOrderOpSerialNbRejections1TableAdapter.ClearBeforeFill = True
        '
        'ViewUnitLocWoOperationsTableAdapter
        '
        Me.ViewUnitLocWoOperationsTableAdapter.ClearBeforeFill = True
        '
        'FrmViewArchiveUnitLocation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1126, 643)
        Me.Controls.Add(Me.ViewUnitLocWoOperationsDataGridView)
        Me.Controls.Add(Me.WorkOrderOpSerialNbRejectionsDataGridView)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Label1)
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
        Me.Name = "FrmViewArchiveUnitLocation"
        Me.Text = "View Archive Unit Location"
        CType(Me.WorkOrderDetailsForSerialNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsArchiveDataset1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejectionsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderOpSerialNbRejections1BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsArchiveDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ViewUnitLocWoOperationsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ViewUnitLocWoOperationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsArchiveDatasetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtSerialNb As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents WorkOrderNumberTextBox As TextBox
    Friend WithEvents WorkOrderDateTextBox As TextBox
    Friend WithEvents WorkOrderQtyTextBox As TextBox
    Friend WithEvents ProductCodeTextBox As TextBox
    Friend WithEvents ProductDescriptionTextBox As TextBox
    Friend WithEvents ProjectTextBox As TextBox
    Friend WithEvents BomRevNoTextBox As TextBox
    Friend WithEvents AssemblyDrawingRevNoTextBox As TextBox
    Friend WithEvents RoutingRevNoTextBox As TextBox
    Friend WithEvents WipStageTextBox As TextBox
    Friend WithEvents SerialNumberTextBox As TextBox
    Friend WithEvents WorkOrderOpSerialNbRejectionsDataGridView As DataGridView
    Friend WithEvents SigmaEmsArchiveDatasetBindingSource As BindingSource
    Friend WithEvents SigmaEmsArchiveDataset As SigmaEmsArchiveDataset
    Friend WithEvents WorkOrderDetailsForSerialNbBindingSource As BindingSource
    Friend WithEvents SigmaEmsArchiveDataset1 As SigmaEmsArchiveDataset
    Friend WithEvents WorkOrderDetailsForSerialNbTableAdapter As SigmaEmsArchiveDatasetTableAdapters.WorkOrderDetailsForSerialNbTableAdapter
    Friend WithEvents WorkOrderOpSerialNbRejections1BindingSource As BindingSource
    Friend WithEvents WorkOrderOpSerialNbRejections1TableAdapter As SigmaEmsArchiveDatasetTableAdapters.WorkOrderOpSerialNbRejections1TableAdapter
    Friend WithEvents DefectCodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents QuantityDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DefectDetails As DataGridViewTextBoxColumn
    Friend WithEvents TechnologyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RejectedByDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RejectedDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DebugAction As DataGridViewTextBoxColumn
    Friend WithEvents DebugDescription As DataGridViewTextBoxColumn
    Friend WithEvents DebugBy As DataGridViewTextBoxColumn
    Friend WithEvents DebugDate As DataGridViewTextBoxColumn
    Friend WithEvents RepairActionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RepairDescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ComponentLocationDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ComponentDescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPackageDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ReworkDescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ReworkDoneByDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectionResult As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectionRemarks As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectedBy As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectedDate As DataGridViewTextBoxColumn
    Friend WithEvents ReworkDoneDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DefectDetailsDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DebugActionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DebugDescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DebugByDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DebugDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectionResultDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectionRemarksDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectedByDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents AfterReworkInspectedDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ViewUnitLocWoOperationsDataGridView As DataGridView
    Friend WithEvents ViewUnitLocWoOperationsBindingSource As BindingSource
    Friend WithEvents ViewUnitLocWoOperationsTableAdapter As SigmaEmsArchiveDatasetTableAdapters.ViewUnitLocWoOperationsTableAdapter
    Friend WithEvents WorkOrderOpSerialNbID As DataGridViewTextBoxColumn
    Friend WithEvents OperationSequenceNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents StageDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OperatorDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OutDateTimeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PassFailDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RejectCountDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
