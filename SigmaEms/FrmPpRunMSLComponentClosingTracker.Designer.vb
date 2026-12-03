<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPpRunMSLComponentClosingTracker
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
        Dim Label3 As System.Windows.Forms.Label
        Dim TraceabilityNumberLabel As System.Windows.Forms.Label
        Dim RunDateLabel As System.Windows.Forms.Label
        Dim BomProductNameLabel As System.Windows.Forms.Label
        Dim PcbaPartNumberLabel As System.Windows.Forms.Label
        Dim PcbPartNumberLabel As System.Windows.Forms.Label
        Dim SmtLineLabel As System.Windows.Forms.Label
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim WorkOrderQtyLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPpRunMSLComponentClosingTracker))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPp = New SigmaEms.DataSetPp()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtTraceNbFilter = New System.Windows.Forms.TextBox()
        Me.TraceabilityNumberTextBox = New System.Windows.Forms.TextBox()
        Me.PP_RunBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RunDateTextBox = New System.Windows.Forms.TextBox()
        Me.BomProductNameTextBox = New System.Windows.Forms.TextBox()
        Me.PcbaPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.PcbPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.SmtLineTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderNumberMaskedTextBox = New System.Windows.Forms.MaskedTextBox()
        Me.WorkOrderQtyTextBox = New System.Windows.Forms.TextBox()
        Me.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.PP_RunTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_RunTableAdapter()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SetNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PartNbw = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyPerBoard = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GRNNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LOTCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MPN = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoadedQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ClosedOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ClosedDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Label3 = New System.Windows.Forms.Label()
        TraceabilityNumberLabel = New System.Windows.Forms.Label()
        RunDateLabel = New System.Windows.Forms.Label()
        BomProductNameLabel = New System.Windows.Forms.Label()
        PcbaPartNumberLabel = New System.Windows.Forms.Label()
        PcbPartNumberLabel = New System.Windows.Forms.Label()
        SmtLineLabel = New System.Windows.Forms.Label()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        WorkOrderQtyLabel = New System.Windows.Forms.Label()
        CType(Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.SuspendLayout()
        CType(Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label3.Location = New System.Drawing.Point(3, 53)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(127, 15)
        Label3.TabIndex = 314
        Label3.Text = "Filter Traceability No. :"
        '
        'TraceabilityNumberLabel
        '
        TraceabilityNumberLabel.AutoSize = True
        TraceabilityNumberLabel.Location = New System.Drawing.Point(22, 86)
        TraceabilityNumberLabel.Name = "TraceabilityNumberLabel"
        TraceabilityNumberLabel.Size = New System.Drawing.Size(104, 13)
        TraceabilityNumberLabel.TabIndex = 316
        TraceabilityNumberLabel.Text = "Traceability Number:"
        '
        'RunDateLabel
        '
        RunDateLabel.AutoSize = True
        RunDateLabel.Location = New System.Drawing.Point(435, 83)
        RunDateLabel.Name = "RunDateLabel"
        RunDateLabel.Size = New System.Drawing.Size(56, 13)
        RunDateLabel.TabIndex = 318
        RunDateLabel.Text = "Run Date:"
        '
        'BomProductNameLabel
        '
        BomProductNameLabel.AutoSize = True
        BomProductNameLabel.Location = New System.Drawing.Point(22, 112)
        BomProductNameLabel.Name = "BomProductNameLabel"
        BomProductNameLabel.Size = New System.Drawing.Size(102, 13)
        BomProductNameLabel.TabIndex = 320
        BomProductNameLabel.Text = "Bom Product Name:"
        '
        'PcbaPartNumberLabel
        '
        PcbaPartNumberLabel.AutoSize = True
        PcbaPartNumberLabel.Location = New System.Drawing.Point(22, 138)
        PcbaPartNumberLabel.Name = "PcbaPartNumberLabel"
        PcbaPartNumberLabel.Size = New System.Drawing.Size(97, 13)
        PcbaPartNumberLabel.TabIndex = 322
        PcbaPartNumberLabel.Text = "Pcba Part Number:"
        '
        'PcbPartNumberLabel
        '
        PcbPartNumberLabel.AutoSize = True
        PcbPartNumberLabel.Location = New System.Drawing.Point(22, 164)
        PcbPartNumberLabel.Name = "PcbPartNumberLabel"
        PcbPartNumberLabel.Size = New System.Drawing.Size(91, 13)
        PcbPartNumberLabel.TabIndex = 324
        PcbPartNumberLabel.Text = "Pcb Part Number:"
        '
        'SmtLineLabel
        '
        SmtLineLabel.AutoSize = True
        SmtLineLabel.Location = New System.Drawing.Point(435, 109)
        SmtLineLabel.Name = "SmtLineLabel"
        SmtLineLabel.Size = New System.Drawing.Size(51, 13)
        SmtLineLabel.TabIndex = 330
        SmtLineLabel.Text = "Smt Line:"
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(435, 135)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(105, 13)
        WorkOrderNumberLabel.TabIndex = 332
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'WorkOrderQtyLabel
        '
        WorkOrderQtyLabel.AutoSize = True
        WorkOrderQtyLabel.Location = New System.Drawing.Point(435, 161)
        WorkOrderQtyLabel.Name = "WorkOrderQtyLabel"
        WorkOrderQtyLabel.Size = New System.Drawing.Size(84, 13)
        WorkOrderQtyLabel.TabIndex = 334
        WorkOrderQtyLabel.Text = "Work Order Qty:"
        '
        'PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator
        '
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.AddNewItem = Nothing
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.BindingSource = Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.DeleteItem = Nothing
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem})
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.Name = "PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator"
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.Size = New System.Drawing.Size(1351, 25)
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.TabIndex = 0
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.Text = "BindingNavigator1"
        '
        'PP_Run_MSL_Tracking_ClosingDetailsBindingSource
        '
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource.DataMember = "PP_Run_MSL_Tracking_ClosingDetails"
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource.DataSource = Me.DataSetPp
        '
        'DataSetPp
        '
        Me.DataSetPp.DataSetName = "DataSetPp"
        Me.DataSetPp.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem
        '
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem.Image = CType(resources.GetObject("PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem.Name = "PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem"
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem.Text = "Save Data"
        '
        'PP_Run_MSL_Tracking_ClosingDetailsDataGridView
        '
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.AllowUserToAddRows = False
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.AllowUserToDeleteRows = False
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.SetNo, Me.PartNbw, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn11, Me.QtyPerBoard, Me.GRNNumber, Me.LOTCode, Me.MPN, Me.LoadedQty, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.ClosedOperator, Me.ClosedDateTime, Me.DataGridViewTextBoxColumn13})
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.DataSource = Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.Location = New System.Drawing.Point(12, 243)
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.Name = "PP_Run_MSL_Tracking_ClosingDetailsDataGridView"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.Size = New System.Drawing.Size(1331, 427)
        Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 203)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(232, 17)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Scan the Component Part Number :"
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(260, 203)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.Size = New System.Drawing.Size(461, 20)
        Me.txtScanStr.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(444, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(350, 31)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "MSL Component Tracking"
        '
        'txtTraceNbFilter
        '
        Me.txtTraceNbFilter.BackColor = System.Drawing.SystemColors.Window
        Me.txtTraceNbFilter.Location = New System.Drawing.Point(138, 52)
        Me.txtTraceNbFilter.Name = "txtTraceNbFilter"
        Me.txtTraceNbFilter.Size = New System.Drawing.Size(109, 20)
        Me.txtTraceNbFilter.TabIndex = 313
        Me.txtTraceNbFilter.TabStop = False
        '
        'TraceabilityNumberTextBox
        '
        Me.TraceabilityNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "TraceabilityNumber", True))
        Me.TraceabilityNumberTextBox.Location = New System.Drawing.Point(138, 83)
        Me.TraceabilityNumberTextBox.Name = "TraceabilityNumberTextBox"
        Me.TraceabilityNumberTextBox.ReadOnly = True
        Me.TraceabilityNumberTextBox.Size = New System.Drawing.Size(121, 20)
        Me.TraceabilityNumberTextBox.TabIndex = 317
        '
        'PP_RunBindingSource
        '
        Me.PP_RunBindingSource.DataMember = "PP_Run"
        Me.PP_RunBindingSource.DataSource = Me.DataSetPp
        '
        'RunDateTextBox
        '
        Me.RunDateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "RunDate", True))
        Me.RunDateTextBox.Location = New System.Drawing.Point(546, 80)
        Me.RunDateTextBox.Name = "RunDateTextBox"
        Me.RunDateTextBox.ReadOnly = True
        Me.RunDateTextBox.Size = New System.Drawing.Size(195, 20)
        Me.RunDateTextBox.TabIndex = 319
        '
        'BomProductNameTextBox
        '
        Me.BomProductNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "BomProductName", True))
        Me.BomProductNameTextBox.Location = New System.Drawing.Point(138, 109)
        Me.BomProductNameTextBox.Name = "BomProductNameTextBox"
        Me.BomProductNameTextBox.ReadOnly = True
        Me.BomProductNameTextBox.Size = New System.Drawing.Size(235, 20)
        Me.BomProductNameTextBox.TabIndex = 321
        '
        'PcbaPartNumberTextBox
        '
        Me.PcbaPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "PcbaPartNumber", True))
        Me.PcbaPartNumberTextBox.Location = New System.Drawing.Point(138, 135)
        Me.PcbaPartNumberTextBox.Name = "PcbaPartNumberTextBox"
        Me.PcbaPartNumberTextBox.ReadOnly = True
        Me.PcbaPartNumberTextBox.Size = New System.Drawing.Size(235, 20)
        Me.PcbaPartNumberTextBox.TabIndex = 323
        '
        'PcbPartNumberTextBox
        '
        Me.PcbPartNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "PcbPartNumber", True))
        Me.PcbPartNumberTextBox.Location = New System.Drawing.Point(138, 161)
        Me.PcbPartNumberTextBox.Name = "PcbPartNumberTextBox"
        Me.PcbPartNumberTextBox.ReadOnly = True
        Me.PcbPartNumberTextBox.Size = New System.Drawing.Size(235, 20)
        Me.PcbPartNumberTextBox.TabIndex = 325
        '
        'SmtLineTextBox
        '
        Me.SmtLineTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "SmtLine", True))
        Me.SmtLineTextBox.Location = New System.Drawing.Point(546, 106)
        Me.SmtLineTextBox.Name = "SmtLineTextBox"
        Me.SmtLineTextBox.ReadOnly = True
        Me.SmtLineTextBox.Size = New System.Drawing.Size(63, 20)
        Me.SmtLineTextBox.TabIndex = 331
        '
        'WorkOrderNumberMaskedTextBox
        '
        Me.WorkOrderNumberMaskedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberMaskedTextBox.Location = New System.Drawing.Point(546, 132)
        Me.WorkOrderNumberMaskedTextBox.Name = "WorkOrderNumberMaskedTextBox"
        Me.WorkOrderNumberMaskedTextBox.ReadOnly = True
        Me.WorkOrderNumberMaskedTextBox.Size = New System.Drawing.Size(125, 20)
        Me.WorkOrderNumberMaskedTextBox.TabIndex = 333
        '
        'WorkOrderQtyTextBox
        '
        Me.WorkOrderQtyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PP_RunBindingSource, "WorkOrderQty", True))
        Me.WorkOrderQtyTextBox.Location = New System.Drawing.Point(546, 158)
        Me.WorkOrderQtyTextBox.Name = "WorkOrderQtyTextBox"
        Me.WorkOrderQtyTextBox.ReadOnly = True
        Me.WorkOrderQtyTextBox.Size = New System.Drawing.Size(125, 20)
        Me.WorkOrderQtyTextBox.TabIndex = 335
        '
        'PP_Run_MSL_Tracking_ClosingDetailsTableAdapter
        '
        Me.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.PP_BomItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_BomTableAdapter = Nothing
        Me.TableAdapterManager.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PP_Run_MSL_TrackingTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PP_RunTableAdapter
        '
        Me.PP_RunTableAdapter.ClearBeforeFill = True
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "TrackingID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "TrackingID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "WorkOrderNumber"
        Me.DataGridViewTextBoxColumn2.HeaderText = "WorkOrder Number"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Visible = False
        Me.DataGridViewTextBoxColumn2.Width = 110
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "TraceabilityNb"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Traceability Number"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Visible = False
        Me.DataGridViewTextBoxColumn3.Width = 110
        '
        'SetNo
        '
        Me.SetNo.DataPropertyName = "SetNo"
        Me.SetNo.HeaderText = "SetNo"
        Me.SetNo.Name = "SetNo"
        Me.SetNo.ReadOnly = True
        Me.SetNo.Width = 40
        '
        'PartNbw
        '
        Me.PartNbw.DataPropertyName = "PartNb"
        Me.PartNbw.HeaderText = "Component Part Number"
        Me.PartNbw.Name = "PartNbw"
        Me.PartNbw.ReadOnly = True
        Me.PartNbw.Width = 130
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "ShelfLife"
        Me.DataGridViewTextBoxColumn5.HeaderText = "MSL Ratings (Level)"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 91
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "TotalHours"
        Me.DataGridViewTextBoxColumn11.HeaderText = "MSL Duration (In Days)"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Width = 98
        '
        'QtyPerBoard
        '
        Me.QtyPerBoard.DataPropertyName = "QtyPerBoard"
        Me.QtyPerBoard.HeaderText = "Qty Per Board"
        Me.QtyPerBoard.Name = "QtyPerBoard"
        Me.QtyPerBoard.ReadOnly = True
        Me.QtyPerBoard.Width = 70
        '
        'GRNNumber
        '
        Me.GRNNumber.DataPropertyName = "GRNNumber"
        Me.GRNNumber.HeaderText = "GRN Number"
        Me.GRNNumber.Name = "GRNNumber"
        Me.GRNNumber.ReadOnly = True
        '
        'LOTCode
        '
        Me.LOTCode.DataPropertyName = "LOTCode"
        Me.LOTCode.HeaderText = "LOT Number"
        Me.LOTCode.Name = "LOTCode"
        Me.LOTCode.ReadOnly = True
        '
        'MPN
        '
        Me.MPN.DataPropertyName = "MPN"
        Me.MPN.HeaderText = "MPN"
        Me.MPN.Name = "MPN"
        Me.MPN.ReadOnly = True
        Me.MPN.Width = 130
        '
        'LoadedQty
        '
        Me.LoadedQty.DataPropertyName = "LoadedQty"
        Me.LoadedQty.HeaderText = "Loaded Qty"
        Me.LoadedQty.Name = "LoadedQty"
        Me.LoadedQty.ReadOnly = True
        Me.LoadedQty.Width = 50
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "OpenOperator"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Opened Operator"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Width = 60
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "OpenDateTime"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Opened DateTime"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.Width = 120
        '
        'ClosedOperator
        '
        Me.ClosedOperator.DataPropertyName = "ClosedOperator"
        Me.ClosedOperator.HeaderText = "Closed Operator"
        Me.ClosedOperator.Name = "ClosedOperator"
        Me.ClosedOperator.ReadOnly = True
        Me.ClosedOperator.Width = 60
        '
        'ClosedDateTime
        '
        Me.ClosedDateTime.DataPropertyName = "ClosedDateTime"
        Me.ClosedDateTime.HeaderText = "Closed DateTime"
        Me.ClosedDateTime.Name = "ClosedDateTime"
        Me.ClosedDateTime.ReadOnly = True
        Me.ClosedDateTime.Width = 120
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "Remarks"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Remarks"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.Width = 118
        '
        'FrmPpRunMSLComponentClosingTracker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1351, 686)
        Me.Controls.Add(TraceabilityNumberLabel)
        Me.Controls.Add(Me.TraceabilityNumberTextBox)
        Me.Controls.Add(RunDateLabel)
        Me.Controls.Add(Me.RunDateTextBox)
        Me.Controls.Add(BomProductNameLabel)
        Me.Controls.Add(Me.BomProductNameTextBox)
        Me.Controls.Add(PcbaPartNumberLabel)
        Me.Controls.Add(Me.PcbaPartNumberTextBox)
        Me.Controls.Add(PcbPartNumberLabel)
        Me.Controls.Add(Me.PcbPartNumberTextBox)
        Me.Controls.Add(SmtLineLabel)
        Me.Controls.Add(Me.SmtLineTextBox)
        Me.Controls.Add(WorkOrderNumberLabel)
        Me.Controls.Add(Me.WorkOrderNumberMaskedTextBox)
        Me.Controls.Add(WorkOrderQtyLabel)
        Me.Controls.Add(Me.WorkOrderQtyTextBox)
        Me.Controls.Add(Label3)
        Me.Controls.Add(Me.txtTraceNbFilter)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView)
        Me.Controls.Add(Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator)
        Me.Name = "FrmPpRunMSLComponentClosingTracker"
        Me.Text = "FrmPpRunMSLComponentClosingTracker"
        CType(Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.ResumeLayout(False)
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator.PerformLayout()
        CType(Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_RunBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPp As DataSetPp
    Friend WithEvents PP_Run_MSL_Tracking_ClosingDetailsBindingSource As BindingSource
    Friend WithEvents PP_Run_MSL_Tracking_ClosingDetailsTableAdapter As DataSetPpTableAdapters.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents PP_Run_MSL_Tracking_ClosingDetailsBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents PP_Run_MSL_Tracking_ClosingDetailsDataGridView As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents txtScanStr As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTraceNbFilter As TextBox
    Friend WithEvents PP_RunBindingSource As BindingSource
    Friend WithEvents PP_RunTableAdapter As DataSetPpTableAdapters.PP_RunTableAdapter
    Friend WithEvents TraceabilityNumberTextBox As TextBox
    Friend WithEvents RunDateTextBox As TextBox
    Friend WithEvents BomProductNameTextBox As TextBox
    Friend WithEvents PcbaPartNumberTextBox As TextBox
    Friend WithEvents PcbPartNumberTextBox As TextBox
    Friend WithEvents SmtLineTextBox As TextBox
    Friend WithEvents WorkOrderNumberMaskedTextBox As MaskedTextBox
    Friend WithEvents WorkOrderQtyTextBox As TextBox
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents SetNo As DataGridViewTextBoxColumn
    Friend WithEvents PartNbw As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents QtyPerBoard As DataGridViewTextBoxColumn
    Friend WithEvents GRNNumber As DataGridViewTextBoxColumn
    Friend WithEvents LOTCode As DataGridViewTextBoxColumn
    Friend WithEvents MPN As DataGridViewTextBoxColumn
    Friend WithEvents LoadedQty As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents ClosedOperator As DataGridViewTextBoxColumn
    Friend WithEvents ClosedDateTime As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
End Class
