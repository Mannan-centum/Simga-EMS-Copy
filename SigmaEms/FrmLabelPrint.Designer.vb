<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLabelPrint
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.WorkOrderDataGridView = New System.Windows.Forms.DataGridView()
        Me.WorkOrderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NoOfBoardsPerPanel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.WorkOrderSerialNosDataGridView = New System.Windows.Forms.DataGridView()
        Me.SelectForPrinting = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PanelNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkOrderSerialNosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LabelWoSlNbs = New System.Windows.Forms.Label()
        Me.txtSlNbInfo = New System.Windows.Forms.TextBox()
        Me.btnClearFilter = New System.Windows.Forms.Button()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtLabelPath = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnPreviewLabel = New System.Windows.Forms.Button()
        Me.btnPrintAllSerialNbs = New System.Windows.Forms.Button()
        Me.LabelPrinterName = New System.Windows.Forms.Label()
        Me.btnPrintDummy = New System.Windows.Forms.Button()
        Me.txtLabelCount = New System.Windows.Forms.TextBox()
        Me.WorkOrderTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.WorkOrderSerialNosTableAdapter = New SigmaEms.DataSetPPCTableAdapters.WorkOrderSerialNosTableAdapter()
        Me.LabelsListForAProductCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LabelsListForAProductCodeTableAdapter = New SigmaEms.DataSetPPCTableAdapters.LabelsListForAProductCodeTableAdapter()
        Me.LabelsListForAProductCodeDataGridView = New System.Windows.Forms.DataGridView()
        Me.LabelArtWorkName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LabelPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cmbPrinters = New System.Windows.Forms.ComboBox()
        Me.msgListBox = New System.Windows.Forms.ListBox()
        Me.btnPrintSelectedSlNbs = New System.Windows.Forms.Button()
        Me.btnUncheckAll = New System.Windows.Forms.Button()
        CType(Me.WorkOrderDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderSerialNosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderSerialNosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LabelsListForAProductCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LabelsListForAProductCodeDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WorkOrderDataGridView
        '
        Me.WorkOrderDataGridView.AllowUserToAddRows = False
        Me.WorkOrderDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.WorkOrderDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.WorkOrderDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.WorkOrderID, Me.WorkOrderNumber, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.ProductCode, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.ProductType, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.NoOfBoardsPerPanel})
        Me.WorkOrderDataGridView.DataSource = Me.WorkOrderBindingSource
        Me.WorkOrderDataGridView.Location = New System.Drawing.Point(12, 88)
        Me.WorkOrderDataGridView.Name = "WorkOrderDataGridView"
        Me.WorkOrderDataGridView.ReadOnly = True
        Me.WorkOrderDataGridView.Size = New System.Drawing.Size(843, 240)
        Me.WorkOrderDataGridView.TabIndex = 9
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
        Me.WorkOrderNumber.HeaderText = "Work Order No."
        Me.WorkOrderNumber.Name = "WorkOrderNumber"
        Me.WorkOrderNumber.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "WorkOrderDate"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn3.HeaderText = "Work Order Date"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "WorkOrderQty"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn4.HeaderText = "Work Order Qty."
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 80
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        Me.ProductCode.Width = 120
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "ProductionCell"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Production Cell"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 80
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "Project"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'ProductType
        '
        Me.ProductType.DataPropertyName = "ProductType"
        Me.ProductType.HeaderText = "Product Type"
        Me.ProductType.Name = "ProductType"
        Me.ProductType.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "BomRevNo"
        Me.DataGridViewTextBoxColumn10.HeaderText = "BOM Rev No."
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "AssemblyDrawingRevNo"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Assembly Drawing Rev No."
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "RoutingRevNo"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Routing Rev No."
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "SerialNoFormat"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Serial No. Format"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'NoOfBoardsPerPanel
        '
        Me.NoOfBoardsPerPanel.DataPropertyName = "NoOfBoardsPerPanel"
        Me.NoOfBoardsPerPanel.HeaderText = "No of Boards Per Panel"
        Me.NoOfBoardsPerPanel.Name = "NoOfBoardsPerPanel"
        Me.NoOfBoardsPerPanel.ReadOnly = True
        Me.NoOfBoardsPerPanel.Width = 80
        '
        'WorkOrderBindingSource
        '
        Me.WorkOrderBindingSource.DataMember = "WorkOrder"
        Me.WorkOrderBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'WorkOrderSerialNosDataGridView
        '
        Me.WorkOrderSerialNosDataGridView.AllowUserToAddRows = False
        Me.WorkOrderSerialNosDataGridView.AllowUserToDeleteRows = False
        Me.WorkOrderSerialNosDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.WorkOrderSerialNosDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.WorkOrderSerialNosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WorkOrderSerialNosDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SelectForPrinting, Me.SerialNumber, Me.PanelNumber})
        Me.WorkOrderSerialNosDataGridView.DataSource = Me.WorkOrderSerialNosBindingSource
        Me.WorkOrderSerialNosDataGridView.Location = New System.Drawing.Point(872, 176)
        Me.WorkOrderSerialNosDataGridView.Name = "WorkOrderSerialNosDataGridView"
        Me.WorkOrderSerialNosDataGridView.Size = New System.Drawing.Size(365, 378)
        Me.WorkOrderSerialNosDataGridView.TabIndex = 11
        '
        'SelectForPrinting
        '
        Me.SelectForPrinting.DataPropertyName = "SelectForPrinting"
        Me.SelectForPrinting.HeaderText = "Print Select"
        Me.SelectForPrinting.Name = "SelectForPrinting"
        Me.SelectForPrinting.Width = 50
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.ReadOnly = True
        Me.SerialNumber.Width = 180
        '
        'PanelNumber
        '
        Me.PanelNumber.DataPropertyName = "PanelNumber"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.PanelNumber.DefaultCellStyle = DataGridViewCellStyle5
        Me.PanelNumber.HeaderText = "Panel Number"
        Me.PanelNumber.Name = "PanelNumber"
        Me.PanelNumber.ReadOnly = True
        Me.PanelNumber.Width = 70
        '
        'WorkOrderSerialNosBindingSource
        '
        Me.WorkOrderSerialNosBindingSource.DataMember = "WorkOrderSerialNos"
        Me.WorkOrderSerialNosBindingSource.DataSource = Me.DataSetPPC
        '
        'LabelWoSlNbs
        '
        Me.LabelWoSlNbs.AutoSize = True
        Me.LabelWoSlNbs.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelWoSlNbs.ForeColor = System.Drawing.Color.Red
        Me.LabelWoSlNbs.Location = New System.Drawing.Point(869, 9)
        Me.LabelWoSlNbs.Name = "LabelWoSlNbs"
        Me.LabelWoSlNbs.Size = New System.Drawing.Size(92, 13)
        Me.LabelWoSlNbs.TabIndex = 12
        Me.LabelWoSlNbs.Text = "Serial Numbers"
        '
        'txtSlNbInfo
        '
        Me.txtSlNbInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSlNbInfo.Location = New System.Drawing.Point(872, 26)
        Me.txtSlNbInfo.Multiline = True
        Me.txtSlNbInfo.Name = "txtSlNbInfo"
        Me.txtSlNbInfo.Size = New System.Drawing.Size(365, 105)
        Me.txtSlNbInfo.TabIndex = 13
        '
        'btnClearFilter
        '
        Me.btnClearFilter.Location = New System.Drawing.Point(6, 30)
        Me.btnClearFilter.Name = "btnClearFilter"
        Me.btnClearFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnClearFilter.TabIndex = 50
        Me.btnClearFilter.TabStop = False
        Me.btnClearFilter.Text = "Clear Filter"
        Me.btnClearFilter.UseVisualStyleBackColor = True
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.Location = New System.Drawing.Point(87, 30)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(75, 23)
        Me.btnApplyFilter.TabIndex = 49
        Me.btnApplyFilter.TabStop = False
        Me.btnApplyFilter.Text = "&Apply Filter"
        Me.btnApplyFilter.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(168, 32)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(232, 20)
        Me.txtFilter.TabIndex = 48
        Me.txtFilter.TabStop = False
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(406, 35)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 47
        Me.filterLabel.Text = "Filter"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnClearFilter)
        Me.GroupBox1.Controls.Add(Me.filterLabel)
        Me.GroupBox1.Controls.Add(Me.txtFilter)
        Me.GroupBox1.Controls.Add(Me.btnApplyFilter)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(843, 73)
        Me.GroupBox1.TabIndex = 51
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filter Work Orders"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 337)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 52
        Me.Label1.Text = "Label Path"
        '
        'txtLabelPath
        '
        Me.txtLabelPath.Location = New System.Drawing.Point(73, 334)
        Me.txtLabelPath.Name = "txtLabelPath"
        Me.txtLabelPath.Size = New System.Drawing.Size(782, 20)
        Me.txtLabelPath.TabIndex = 53
        '
        'PictureBox1
        '
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(73, 373)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(326, 145)
        Me.PictureBox1.TabIndex = 54
        Me.PictureBox1.TabStop = False
        '
        'btnPreviewLabel
        '
        Me.btnPreviewLabel.Location = New System.Drawing.Point(405, 373)
        Me.btnPreviewLabel.Name = "btnPreviewLabel"
        Me.btnPreviewLabel.Size = New System.Drawing.Size(89, 23)
        Me.btnPreviewLabel.TabIndex = 55
        Me.btnPreviewLabel.Text = "&Preview Label"
        Me.btnPreviewLabel.UseVisualStyleBackColor = True
        '
        'btnPrintAllSerialNbs
        '
        Me.btnPrintAllSerialNbs.Location = New System.Drawing.Point(716, 373)
        Me.btnPrintAllSerialNbs.Name = "btnPrintAllSerialNbs"
        Me.btnPrintAllSerialNbs.Size = New System.Drawing.Size(139, 23)
        Me.btnPrintAllSerialNbs.TabIndex = 56
        Me.btnPrintAllSerialNbs.Text = "Print All Serial Numbers"
        Me.btnPrintAllSerialNbs.UseVisualStyleBackColor = True
        '
        'LabelPrinterName
        '
        Me.LabelPrinterName.AutoSize = True
        Me.LabelPrinterName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelPrinterName.Location = New System.Drawing.Point(402, 530)
        Me.LabelPrinterName.Name = "LabelPrinterName"
        Me.LabelPrinterName.Size = New System.Drawing.Size(48, 13)
        Me.LabelPrinterName.TabIndex = 57
        Me.LabelPrinterName.Text = "Printer:"
        '
        'btnPrintDummy
        '
        Me.btnPrintDummy.Location = New System.Drawing.Point(716, 467)
        Me.btnPrintDummy.Name = "btnPrintDummy"
        Me.btnPrintDummy.Size = New System.Drawing.Size(109, 23)
        Me.btnPrintDummy.TabIndex = 58
        Me.btnPrintDummy.Text = "Print Dummy Labels"
        Me.btnPrintDummy.UseVisualStyleBackColor = True
        '
        'txtLabelCount
        '
        Me.txtLabelCount.Location = New System.Drawing.Point(825, 469)
        Me.txtLabelCount.Name = "txtLabelCount"
        Me.txtLabelCount.Size = New System.Drawing.Size(30, 20)
        Me.txtLabelCount.TabIndex = 59
        Me.txtLabelCount.Text = "4"
        Me.txtLabelCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'WorkOrderTableAdapter
        '
        Me.WorkOrderTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.WorkOrderBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderListForBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Me.WorkOrderTableAdapter
        '
        'WorkOrderSerialNosTableAdapter
        '
        Me.WorkOrderSerialNosTableAdapter.ClearBeforeFill = True
        '
        'LabelsListForAProductCodeBindingSource
        '
        Me.LabelsListForAProductCodeBindingSource.DataMember = "LabelsListForAProductCode"
        Me.LabelsListForAProductCodeBindingSource.DataSource = Me.DataSetPPC
        '
        'LabelsListForAProductCodeTableAdapter
        '
        Me.LabelsListForAProductCodeTableAdapter.ClearBeforeFill = True
        '
        'LabelsListForAProductCodeDataGridView
        '
        Me.LabelsListForAProductCodeDataGridView.AllowUserToAddRows = False
        Me.LabelsListForAProductCodeDataGridView.AllowUserToDeleteRows = False
        Me.LabelsListForAProductCodeDataGridView.AutoGenerateColumns = False
        Me.LabelsListForAProductCodeDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LabelsListForAProductCodeDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LabelArtWorkName, Me.LabelPartNumber})
        Me.LabelsListForAProductCodeDataGridView.DataSource = Me.LabelsListForAProductCodeBindingSource
        Me.LabelsListForAProductCodeDataGridView.Location = New System.Drawing.Point(405, 402)
        Me.LabelsListForAProductCodeDataGridView.Name = "LabelsListForAProductCodeDataGridView"
        Me.LabelsListForAProductCodeDataGridView.ReadOnly = True
        Me.LabelsListForAProductCodeDataGridView.RowHeadersWidth = 25
        Me.LabelsListForAProductCodeDataGridView.Size = New System.Drawing.Size(297, 116)
        Me.LabelsListForAProductCodeDataGridView.TabIndex = 61
        '
        'LabelArtWorkName
        '
        Me.LabelArtWorkName.DataPropertyName = "LabelArtWorkName"
        Me.LabelArtWorkName.HeaderText = "Label Art Work Name"
        Me.LabelArtWorkName.Name = "LabelArtWorkName"
        Me.LabelArtWorkName.ReadOnly = True
        Me.LabelArtWorkName.Width = 150
        '
        'LabelPartNumber
        '
        Me.LabelPartNumber.DataPropertyName = "LabelPartNumber"
        Me.LabelPartNumber.HeaderText = "Label Part Number"
        Me.LabelPartNumber.Name = "LabelPartNumber"
        Me.LabelPartNumber.ReadOnly = True
        '
        'cmbPrinters
        '
        Me.cmbPrinters.FormattingEnabled = True
        Me.cmbPrinters.Location = New System.Drawing.Point(500, 375)
        Me.cmbPrinters.Name = "cmbPrinters"
        Me.cmbPrinters.Size = New System.Drawing.Size(202, 21)
        Me.cmbPrinters.TabIndex = 62
        '
        'msgListBox
        '
        Me.msgListBox.FormattingEnabled = True
        Me.msgListBox.Location = New System.Drawing.Point(12, 563)
        Me.msgListBox.Name = "msgListBox"
        Me.msgListBox.Size = New System.Drawing.Size(1225, 69)
        Me.msgListBox.TabIndex = 63
        '
        'btnPrintSelectedSlNbs
        '
        Me.btnPrintSelectedSlNbs.Location = New System.Drawing.Point(716, 412)
        Me.btnPrintSelectedSlNbs.Name = "btnPrintSelectedSlNbs"
        Me.btnPrintSelectedSlNbs.Size = New System.Drawing.Size(139, 23)
        Me.btnPrintSelectedSlNbs.TabIndex = 64
        Me.btnPrintSelectedSlNbs.Text = "Print Selected Serial Nos"
        Me.btnPrintSelectedSlNbs.UseVisualStyleBackColor = True
        '
        'btnUncheckAll
        '
        Me.btnUncheckAll.Location = New System.Drawing.Point(1149, 147)
        Me.btnUncheckAll.Name = "btnUncheckAll"
        Me.btnUncheckAll.Size = New System.Drawing.Size(88, 23)
        Me.btnUncheckAll.TabIndex = 66
        Me.btnUncheckAll.Text = "Un-check All"
        Me.btnUncheckAll.UseVisualStyleBackColor = True
        '
        'FrmLabelPrint
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1250, 642)
        Me.Controls.Add(Me.btnUncheckAll)
        Me.Controls.Add(Me.btnPrintSelectedSlNbs)
        Me.Controls.Add(Me.msgListBox)
        Me.Controls.Add(Me.cmbPrinters)
        Me.Controls.Add(Me.LabelsListForAProductCodeDataGridView)
        Me.Controls.Add(Me.txtLabelCount)
        Me.Controls.Add(Me.btnPrintDummy)
        Me.Controls.Add(Me.LabelPrinterName)
        Me.Controls.Add(Me.btnPrintAllSerialNbs)
        Me.Controls.Add(Me.btnPreviewLabel)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtLabelPath)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtSlNbInfo)
        Me.Controls.Add(Me.LabelWoSlNbs)
        Me.Controls.Add(Me.WorkOrderSerialNosDataGridView)
        Me.Controls.Add(Me.WorkOrderDataGridView)
        Me.Name = "FrmLabelPrint"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Label Print"
        CType(Me.WorkOrderDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderSerialNosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderSerialNosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LabelsListForAProductCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LabelsListForAProductCodeDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPPC As SigmaEms.DataSetPPC
    Friend WithEvents WorkOrderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderTableAdapter As SigmaEms.DataSetPPCTableAdapters.WorkOrderTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents WorkOrderSerialNosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderSerialNosTableAdapter As SigmaEms.DataSetPPCTableAdapters.WorkOrderSerialNosTableAdapter
    Friend WithEvents WorkOrderSerialNosDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LabelWoSlNbs As System.Windows.Forms.Label
    Friend WithEvents txtSlNbInfo As System.Windows.Forms.TextBox
    Friend WithEvents btnClearFilter As System.Windows.Forms.Button
    Friend WithEvents btnApplyFilter As System.Windows.Forms.Button
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtLabelPath As System.Windows.Forms.TextBox
    Friend WithEvents WorkOrderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NoOfBoardsPerPanel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents btnPreviewLabel As System.Windows.Forms.Button
    Friend WithEvents btnPrintAllSerialNbs As System.Windows.Forms.Button
    Friend WithEvents LabelPrinterName As System.Windows.Forms.Label
    Friend WithEvents btnPrintDummy As System.Windows.Forms.Button
    Friend WithEvents txtLabelCount As System.Windows.Forms.TextBox
    Friend WithEvents LabelsListForAProductCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LabelsListForAProductCodeTableAdapter As SigmaEms.DataSetPPCTableAdapters.LabelsListForAProductCodeTableAdapter
    Friend WithEvents LabelsListForAProductCodeDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LabelArtWorkName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LabelPartNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cmbPrinters As System.Windows.Forms.ComboBox
    Friend WithEvents msgListBox As System.Windows.Forms.ListBox
    Friend WithEvents SelectForPrinting As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents SerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PanelNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnPrintSelectedSlNbs As System.Windows.Forms.Button
    Friend WithEvents btnUncheckAll As System.Windows.Forms.Button
End Class
