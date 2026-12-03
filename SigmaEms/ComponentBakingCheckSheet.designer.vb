<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ComponentBakingCheckSheet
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ComponentBakingCheckSheet))
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.CPNdetaildgv = New Zuby.ADGV.AdvancedDataGridView()
        Me.BakingCPNIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingWOIDDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNbDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CompDescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuantityDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DistributedQtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IgaReceiptNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Manufacturedatecode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Thickness = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MSLLevelDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingTemperatureDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakinghoursDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingIntimeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingInOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingouttimeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingoutoperatorDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingComponentDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsDataSet = New SigmaEms.SigmaEmsDataSet()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnextractComponentPartNumber = New System.Windows.Forms.Button()
        Me.WorkOrderListForBackEndTraceBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.UpdateComponentDetails = New System.Windows.Forms.ToolStripButton()
        Me.Workorderdetailsdgv = New Zuby.ADGV.AdvancedDataGridView()
        Me.BakingWOIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WorkorderNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MainItemDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuantiyOrderedDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BakingWorderdetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.refreshbtn = New System.Windows.Forms.Button()
        Me.btnbakeout = New System.Windows.Forms.CheckBox()
        Me.btnbakein1 = New System.Windows.Forms.CheckBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.BakingWorderdetailsTableAdapter = New SigmaEms.SigmaEmsDataSetTableAdapters.BakingWorderdetailsTableAdapter()
        Me.BakingComponentDetailsTableAdapter = New SigmaEms.SigmaEmsDataSetTableAdapters.BakingComponentDetailsTableAdapter()
        Me.btnedit = New System.Windows.Forms.Button()
        Label3 = New System.Windows.Forms.Label()
        CType(Me.CPNdetaildgv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BakingComponentDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.WorkOrderListForBackEndTraceBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.WorkOrderListForBackEndTraceBindingNavigator.SuspendLayout()
        CType(Me.Workorderdetailsdgv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BakingWorderdetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(19, 518)
        Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(32, 13)
        Label3.TabIndex = 35
        Label3.Text = "Scan"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Purple
        Me.Label1.Location = New System.Drawing.Point(453, 31)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(366, 21)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PCB/PCBA COMPONENT BAKING CHECK SHEET"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(19, 72)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(170, 15)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Baking Workorder Details"
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(53, 342)
        Me.txtScanStr.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.Size = New System.Drawing.Size(851, 20)
        Me.txtScanStr.TabIndex = 34
        '
        'CPNdetaildgv
        '
        Me.CPNdetaildgv.AllowUserToAddRows = False
        Me.CPNdetaildgv.AllowUserToDeleteRows = False
        Me.CPNdetaildgv.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CPNdetaildgv.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.CPNdetaildgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.CPNdetaildgv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.BakingCPNIDDataGridViewTextBoxColumn, Me.BakingWOIDDataGridViewTextBoxColumn1, Me.ComponentPartNbDataGridViewTextBoxColumn, Me.CompDescriptionDataGridViewTextBoxColumn, Me.QuantityDataGridViewTextBoxColumn, Me.DistributedQtyDataGridViewTextBoxColumn, Me.IgaReceiptNumberDataGridViewTextBoxColumn, Me.LotNumberDataGridViewTextBoxColumn, Me.Manufacturedatecode, Me.Thickness, Me.MSLLevelDataGridViewTextBoxColumn, Me.BakingTemperatureDataGridViewTextBoxColumn, Me.BakinghoursDataGridViewTextBoxColumn, Me.BakingIntimeDataGridViewTextBoxColumn, Me.BakingInOperator, Me.BakingouttimeDataGridViewTextBoxColumn, Me.BakingoutoperatorDataGridViewTextBoxColumn})
        Me.CPNdetaildgv.DataSource = Me.BakingComponentDetailsBindingSource
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.CPNdetaildgv.DefaultCellStyle = DataGridViewCellStyle3
        Me.CPNdetaildgv.FilterAndSortEnabled = True
        Me.CPNdetaildgv.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.CPNdetaildgv.Location = New System.Drawing.Point(5, 372)
        Me.CPNdetaildgv.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CPNdetaildgv.MaxFilterButtonImageHeight = 23
        Me.CPNdetaildgv.Name = "CPNdetaildgv"
        Me.CPNdetaildgv.RightToLeft = System.Windows.Forms.RightToLeft.No
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CPNdetaildgv.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.CPNdetaildgv.RowHeadersWidth = 62
        Me.CPNdetaildgv.Size = New System.Drawing.Size(1193, 258)
        Me.CPNdetaildgv.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.CPNdetaildgv.TabIndex = 36
        '
        'BakingCPNIDDataGridViewTextBoxColumn
        '
        Me.BakingCPNIDDataGridViewTextBoxColumn.DataPropertyName = "BakingCPNID"
        Me.BakingCPNIDDataGridViewTextBoxColumn.HeaderText = "BakingCPNID"
        Me.BakingCPNIDDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.BakingCPNIDDataGridViewTextBoxColumn.Name = "BakingCPNIDDataGridViewTextBoxColumn"
        Me.BakingCPNIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.BakingCPNIDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingCPNIDDataGridViewTextBoxColumn.Visible = False
        Me.BakingCPNIDDataGridViewTextBoxColumn.Width = 150
        '
        'BakingWOIDDataGridViewTextBoxColumn1
        '
        Me.BakingWOIDDataGridViewTextBoxColumn1.DataPropertyName = "BakingWOID"
        Me.BakingWOIDDataGridViewTextBoxColumn1.HeaderText = "BakingWOID"
        Me.BakingWOIDDataGridViewTextBoxColumn1.MinimumWidth = 24
        Me.BakingWOIDDataGridViewTextBoxColumn1.Name = "BakingWOIDDataGridViewTextBoxColumn1"
        Me.BakingWOIDDataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingWOIDDataGridViewTextBoxColumn1.Visible = False
        Me.BakingWOIDDataGridViewTextBoxColumn1.Width = 150
        '
        'ComponentPartNbDataGridViewTextBoxColumn
        '
        Me.ComponentPartNbDataGridViewTextBoxColumn.DataPropertyName = "ComponentPartNb"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter
        Me.ComponentPartNbDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.ComponentPartNbDataGridViewTextBoxColumn.HeaderText = "Component Part Number"
        Me.ComponentPartNbDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.ComponentPartNbDataGridViewTextBoxColumn.Name = "ComponentPartNbDataGridViewTextBoxColumn"
        Me.ComponentPartNbDataGridViewTextBoxColumn.ReadOnly = True
        Me.ComponentPartNbDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.ComponentPartNbDataGridViewTextBoxColumn.Width = 150
        '
        'CompDescriptionDataGridViewTextBoxColumn
        '
        Me.CompDescriptionDataGridViewTextBoxColumn.DataPropertyName = "CompDescription"
        Me.CompDescriptionDataGridViewTextBoxColumn.HeaderText = "Compnent Description"
        Me.CompDescriptionDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.CompDescriptionDataGridViewTextBoxColumn.Name = "CompDescriptionDataGridViewTextBoxColumn"
        Me.CompDescriptionDataGridViewTextBoxColumn.ReadOnly = True
        Me.CompDescriptionDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.CompDescriptionDataGridViewTextBoxColumn.Width = 110
        '
        'QuantityDataGridViewTextBoxColumn
        '
        Me.QuantityDataGridViewTextBoxColumn.DataPropertyName = "Quantity"
        Me.QuantityDataGridViewTextBoxColumn.HeaderText = "Required Quantity"
        Me.QuantityDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.QuantityDataGridViewTextBoxColumn.Name = "QuantityDataGridViewTextBoxColumn"
        Me.QuantityDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.QuantityDataGridViewTextBoxColumn.Width = 60
        '
        'DistributedQtyDataGridViewTextBoxColumn
        '
        Me.DistributedQtyDataGridViewTextBoxColumn.DataPropertyName = "DistributedQty"
        Me.DistributedQtyDataGridViewTextBoxColumn.HeaderText = "Total Qty"
        Me.DistributedQtyDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.DistributedQtyDataGridViewTextBoxColumn.Name = "DistributedQtyDataGridViewTextBoxColumn"
        Me.DistributedQtyDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DistributedQtyDataGridViewTextBoxColumn.Width = 75
        '
        'IgaReceiptNumberDataGridViewTextBoxColumn
        '
        Me.IgaReceiptNumberDataGridViewTextBoxColumn.DataPropertyName = "IgaReceiptNumber"
        Me.IgaReceiptNumberDataGridViewTextBoxColumn.HeaderText = "IgaReceiptNumber"
        Me.IgaReceiptNumberDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.IgaReceiptNumberDataGridViewTextBoxColumn.Name = "IgaReceiptNumberDataGridViewTextBoxColumn"
        Me.IgaReceiptNumberDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.IgaReceiptNumberDataGridViewTextBoxColumn.Width = 150
        '
        'LotNumberDataGridViewTextBoxColumn
        '
        Me.LotNumberDataGridViewTextBoxColumn.DataPropertyName = "LotNumber"
        Me.LotNumberDataGridViewTextBoxColumn.HeaderText = "Lot Number"
        Me.LotNumberDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.LotNumberDataGridViewTextBoxColumn.Name = "LotNumberDataGridViewTextBoxColumn"
        Me.LotNumberDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.LotNumberDataGridViewTextBoxColumn.Width = 150
        '
        'Manufacturedatecode
        '
        Me.Manufacturedatecode.DataPropertyName = "Manufacturedatecode"
        Me.Manufacturedatecode.HeaderText = "Manufacture Date Code"
        Me.Manufacturedatecode.MinimumWidth = 24
        Me.Manufacturedatecode.Name = "Manufacturedatecode"
        Me.Manufacturedatecode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.Manufacturedatecode.Width = 150
        '
        'Thickness
        '
        Me.Thickness.DataPropertyName = "Thickness"
        Me.Thickness.HeaderText = "Thickness"
        Me.Thickness.MinimumWidth = 24
        Me.Thickness.Name = "Thickness"
        Me.Thickness.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.Thickness.Width = 60
        '
        'MSLLevelDataGridViewTextBoxColumn
        '
        Me.MSLLevelDataGridViewTextBoxColumn.DataPropertyName = "MSLLevel"
        Me.MSLLevelDataGridViewTextBoxColumn.HeaderText = "MSL Level"
        Me.MSLLevelDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.MSLLevelDataGridViewTextBoxColumn.Name = "MSLLevelDataGridViewTextBoxColumn"
        Me.MSLLevelDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.MSLLevelDataGridViewTextBoxColumn.Width = 50
        '
        'BakingTemperatureDataGridViewTextBoxColumn
        '
        Me.BakingTemperatureDataGridViewTextBoxColumn.DataPropertyName = "BakingTemperature"
        Me.BakingTemperatureDataGridViewTextBoxColumn.HeaderText = "Baking Temperature"
        Me.BakingTemperatureDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.BakingTemperatureDataGridViewTextBoxColumn.Name = "BakingTemperatureDataGridViewTextBoxColumn"
        Me.BakingTemperatureDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingTemperatureDataGridViewTextBoxColumn.Width = 80
        '
        'BakinghoursDataGridViewTextBoxColumn
        '
        Me.BakinghoursDataGridViewTextBoxColumn.DataPropertyName = "Bakinghours"
        Me.BakinghoursDataGridViewTextBoxColumn.HeaderText = "Baking hours"
        Me.BakinghoursDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.BakinghoursDataGridViewTextBoxColumn.Name = "BakinghoursDataGridViewTextBoxColumn"
        Me.BakinghoursDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakinghoursDataGridViewTextBoxColumn.Width = 60
        '
        'BakingIntimeDataGridViewTextBoxColumn
        '
        Me.BakingIntimeDataGridViewTextBoxColumn.DataPropertyName = "BakingIntime"
        Me.BakingIntimeDataGridViewTextBoxColumn.HeaderText = "Baking Intime"
        Me.BakingIntimeDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.BakingIntimeDataGridViewTextBoxColumn.Name = "BakingIntimeDataGridViewTextBoxColumn"
        Me.BakingIntimeDataGridViewTextBoxColumn.ReadOnly = True
        Me.BakingIntimeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingIntimeDataGridViewTextBoxColumn.Width = 150
        '
        'BakingInOperator
        '
        Me.BakingInOperator.DataPropertyName = "BakingInOperator"
        Me.BakingInOperator.HeaderText = "Baking In Operator"
        Me.BakingInOperator.MinimumWidth = 24
        Me.BakingInOperator.Name = "BakingInOperator"
        Me.BakingInOperator.ReadOnly = True
        Me.BakingInOperator.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingInOperator.Width = 80
        '
        'BakingouttimeDataGridViewTextBoxColumn
        '
        Me.BakingouttimeDataGridViewTextBoxColumn.DataPropertyName = "Bakingouttime"
        Me.BakingouttimeDataGridViewTextBoxColumn.HeaderText = "Baking Out Time"
        Me.BakingouttimeDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.BakingouttimeDataGridViewTextBoxColumn.Name = "BakingouttimeDataGridViewTextBoxColumn"
        Me.BakingouttimeDataGridViewTextBoxColumn.ReadOnly = True
        Me.BakingouttimeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingouttimeDataGridViewTextBoxColumn.Width = 150
        '
        'BakingoutoperatorDataGridViewTextBoxColumn
        '
        Me.BakingoutoperatorDataGridViewTextBoxColumn.DataPropertyName = "Bakingoutoperator"
        Me.BakingoutoperatorDataGridViewTextBoxColumn.HeaderText = "Baking Out Operator"
        Me.BakingoutoperatorDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.BakingoutoperatorDataGridViewTextBoxColumn.Name = "BakingoutoperatorDataGridViewTextBoxColumn"
        Me.BakingoutoperatorDataGridViewTextBoxColumn.ReadOnly = True
        Me.BakingoutoperatorDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingoutoperatorDataGridViewTextBoxColumn.Width = 80
        '
        'BakingComponentDetailsBindingSource
        '
        Me.BakingComponentDetailsBindingSource.DataMember = "BakingComponentDetails"
        Me.BakingComponentDetailsBindingSource.DataSource = Me.SigmaEmsDataSet
        '
        'SigmaEmsDataSet
        '
        Me.SigmaEmsDataSet.DataSetName = "SigmaEmsDataSet"
        Me.SigmaEmsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'btnrefresh
        '
        Me.btnrefresh.BackColor = System.Drawing.Color.AliceBlue
        Me.btnrefresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnrefresh.Location = New System.Drawing.Point(2727, -611)
        Me.btnrefresh.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(1146, 161)
        Me.btnrefresh.TabIndex = 37
        Me.btnrefresh.Text = "Refresh Baking Workorders"
        Me.btnrefresh.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnextractComponentPartNumber)
        Me.GroupBox1.Location = New System.Drawing.Point(690, 174)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(293, 112)
        Me.GroupBox1.TabIndex = 38
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Work Order No."
        '
        'btnextractComponentPartNumber
        '
        Me.btnextractComponentPartNumber.Location = New System.Drawing.Point(8, 43)
        Me.btnextractComponentPartNumber.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnextractComponentPartNumber.Name = "btnextractComponentPartNumber"
        Me.btnextractComponentPartNumber.Size = New System.Drawing.Size(267, 35)
        Me.btnextractComponentPartNumber.TabIndex = 3
        Me.btnextractComponentPartNumber.Text = "Extract Component Part Numbers"
        Me.btnextractComponentPartNumber.UseVisualStyleBackColor = True
        '
        'WorkOrderListForBackEndTraceBindingNavigator
        '
        Me.WorkOrderListForBackEndTraceBindingNavigator.AddNewItem = Nothing
        Me.WorkOrderListForBackEndTraceBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.DeleteItem = Nothing
        Me.WorkOrderListForBackEndTraceBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.WorkOrderListForBackEndTraceBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.UpdateComponentDetails})
        Me.WorkOrderListForBackEndTraceBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.WorkOrderListForBackEndTraceBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.Name = "WorkOrderListForBackEndTraceBindingNavigator"
        Me.WorkOrderListForBackEndTraceBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.WorkOrderListForBackEndTraceBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.WorkOrderListForBackEndTraceBindingNavigator.Size = New System.Drawing.Size(1207, 31)
        Me.WorkOrderListForBackEndTraceBindingNavigator.TabIndex = 41
        Me.WorkOrderListForBackEndTraceBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 28)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'UpdateComponentDetails
        '
        Me.UpdateComponentDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.UpdateComponentDetails.Image = CType(resources.GetObject("UpdateComponentDetails.Image"), System.Drawing.Image)
        Me.UpdateComponentDetails.Name = "UpdateComponentDetails"
        Me.UpdateComponentDetails.Size = New System.Drawing.Size(28, 28)
        Me.UpdateComponentDetails.Text = "Save Data"
        '
        'Workorderdetailsdgv
        '
        Me.Workorderdetailsdgv.AllowUserToAddRows = False
        Me.Workorderdetailsdgv.AllowUserToDeleteRows = False
        Me.Workorderdetailsdgv.AutoGenerateColumns = False
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Workorderdetailsdgv.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.Workorderdetailsdgv.ColumnHeadersHeight = 26
        Me.Workorderdetailsdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.Workorderdetailsdgv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.BakingWOIDDataGridViewTextBoxColumn, Me.WorkorderNumberDataGridViewTextBoxColumn, Me.MainItemDataGridViewTextBoxColumn, Me.DescriptionDataGridViewTextBoxColumn, Me.QuantiyOrderedDataGridViewTextBoxColumn})
        Me.Workorderdetailsdgv.DataSource = Me.BakingWorderdetailsBindingSource
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Workorderdetailsdgv.DefaultCellStyle = DataGridViewCellStyle11
        Me.Workorderdetailsdgv.FilterAndSortEnabled = True
        Me.Workorderdetailsdgv.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.Workorderdetailsdgv.Location = New System.Drawing.Point(9, 107)
        Me.Workorderdetailsdgv.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Workorderdetailsdgv.MaxFilterButtonImageHeight = 23
        Me.Workorderdetailsdgv.Name = "Workorderdetailsdgv"
        Me.Workorderdetailsdgv.ReadOnly = True
        Me.Workorderdetailsdgv.RightToLeft = System.Windows.Forms.RightToLeft.No
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Workorderdetailsdgv.RowHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.Workorderdetailsdgv.RowHeadersWidth = 62
        Me.Workorderdetailsdgv.Size = New System.Drawing.Size(649, 216)
        Me.Workorderdetailsdgv.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.Workorderdetailsdgv.TabIndex = 1
        '
        'BakingWOIDDataGridViewTextBoxColumn
        '
        Me.BakingWOIDDataGridViewTextBoxColumn.DataPropertyName = "BakingWOID"
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BakingWOIDDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle6
        Me.BakingWOIDDataGridViewTextBoxColumn.HeaderText = "BakingWOID"
        Me.BakingWOIDDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.BakingWOIDDataGridViewTextBoxColumn.Name = "BakingWOIDDataGridViewTextBoxColumn"
        Me.BakingWOIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.BakingWOIDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.BakingWOIDDataGridViewTextBoxColumn.Visible = False
        Me.BakingWOIDDataGridViewTextBoxColumn.Width = 150
        '
        'WorkorderNumberDataGridViewTextBoxColumn
        '
        Me.WorkorderNumberDataGridViewTextBoxColumn.DataPropertyName = "WorkorderNumber"
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WorkorderNumberDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle7
        Me.WorkorderNumberDataGridViewTextBoxColumn.HeaderText = "Work Order Number"
        Me.WorkorderNumberDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.WorkorderNumberDataGridViewTextBoxColumn.Name = "WorkorderNumberDataGridViewTextBoxColumn"
        Me.WorkorderNumberDataGridViewTextBoxColumn.ReadOnly = True
        Me.WorkorderNumberDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.WorkorderNumberDataGridViewTextBoxColumn.Width = 130
        '
        'MainItemDataGridViewTextBoxColumn
        '
        Me.MainItemDataGridViewTextBoxColumn.DataPropertyName = "MainItem"
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MainItemDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle8
        Me.MainItemDataGridViewTextBoxColumn.HeaderText = "Main Item"
        Me.MainItemDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.MainItemDataGridViewTextBoxColumn.Name = "MainItemDataGridViewTextBoxColumn"
        Me.MainItemDataGridViewTextBoxColumn.ReadOnly = True
        Me.MainItemDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.MainItemDataGridViewTextBoxColumn.Width = 160
        '
        'DescriptionDataGridViewTextBoxColumn
        '
        Me.DescriptionDataGridViewTextBoxColumn.DataPropertyName = "Description"
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DescriptionDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle9
        Me.DescriptionDataGridViewTextBoxColumn.HeaderText = "Description"
        Me.DescriptionDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.DescriptionDataGridViewTextBoxColumn.Name = "DescriptionDataGridViewTextBoxColumn"
        Me.DescriptionDataGridViewTextBoxColumn.ReadOnly = True
        Me.DescriptionDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DescriptionDataGridViewTextBoxColumn.Width = 160
        '
        'QuantiyOrderedDataGridViewTextBoxColumn
        '
        Me.QuantiyOrderedDataGridViewTextBoxColumn.DataPropertyName = "QuantiyOrdered"
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuantiyOrderedDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle10
        Me.QuantiyOrderedDataGridViewTextBoxColumn.HeaderText = "Quantiy Ordered"
        Me.QuantiyOrderedDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.QuantiyOrderedDataGridViewTextBoxColumn.Name = "QuantiyOrderedDataGridViewTextBoxColumn"
        Me.QuantiyOrderedDataGridViewTextBoxColumn.ReadOnly = True
        Me.QuantiyOrderedDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.QuantiyOrderedDataGridViewTextBoxColumn.Width = 130
        '
        'BakingWorderdetailsBindingSource
        '
        Me.BakingWorderdetailsBindingSource.DataMember = "BakingWorderdetails"
        Me.BakingWorderdetailsBindingSource.DataSource = Me.SigmaEmsDataSet
        '
        'refreshbtn
        '
        Me.refreshbtn.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.refreshbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.refreshbtn.Location = New System.Drawing.Point(525, 66)
        Me.refreshbtn.Name = "refreshbtn"
        Me.refreshbtn.Size = New System.Drawing.Size(107, 28)
        Me.refreshbtn.TabIndex = 42
        Me.refreshbtn.Text = "Refresh "
        Me.refreshbtn.UseVisualStyleBackColor = False
        '
        'btnbakeout
        '
        Me.btnbakeout.AutoSize = True
        Me.btnbakeout.Location = New System.Drawing.Point(806, 107)
        Me.btnbakeout.Name = "btnbakeout"
        Me.btnbakeout.Size = New System.Drawing.Size(71, 17)
        Me.btnbakeout.TabIndex = 46
        Me.btnbakeout.Text = "Bake Out"
        Me.btnbakeout.UseVisualStyleBackColor = True
        '
        'btnbakein1
        '
        Me.btnbakein1.AutoSize = True
        Me.btnbakein1.Location = New System.Drawing.Point(691, 107)
        Me.btnbakein1.Name = "btnbakein1"
        Me.btnbakein1.Size = New System.Drawing.Size(63, 17)
        Me.btnbakein1.TabIndex = 45
        Me.btnbakein1.Text = "Bake In"
        Me.btnbakein1.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1041, 341)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(138, 23)
        Me.Button1.TabIndex = 48
        Me.Button1.Text = "Add Again"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'BakingWorderdetailsTableAdapter
        '
        Me.BakingWorderdetailsTableAdapter.ClearBeforeFill = True
        '
        'BakingComponentDetailsTableAdapter
        '
        Me.BakingComponentDetailsTableAdapter.ClearBeforeFill = True
        '
        'btnedit
        '
        Me.btnedit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnedit.Location = New System.Drawing.Point(933, 342)
        Me.btnedit.Name = "btnedit"
        Me.btnedit.Size = New System.Drawing.Size(85, 23)
        Me.btnedit.TabIndex = 50
        Me.btnedit.Text = "Edit"
        Me.btnedit.UseVisualStyleBackColor = True
        '
        'ComponentBakingCheckSheet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1207, 644)
        Me.Controls.Add(Me.btnedit)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnbakeout)
        Me.Controls.Add(Me.btnbakein1)
        Me.Controls.Add(Me.refreshbtn)
        Me.Controls.Add(Me.WorkOrderListForBackEndTraceBindingNavigator)
        Me.Controls.Add(Me.CPNdetaildgv)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnrefresh)
        Me.Controls.Add(Label3)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Workorderdetailsdgv)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "ComponentBakingCheckSheet"
        Me.Text = "PCB Component Baking Check Sheet"
        CType(Me.CPNdetaildgv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BakingComponentDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.WorkOrderListForBackEndTraceBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.WorkOrderListForBackEndTraceBindingNavigator.ResumeLayout(False)
        Me.WorkOrderListForBackEndTraceBindingNavigator.PerformLayout()
        CType(Me.Workorderdetailsdgv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BakingWorderdetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtScanStr As TextBox
    Friend WithEvents CPNdetaildgv As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents SigmaEmsDataSet As SigmaEmsDataSet
    Friend WithEvents BakingWorderdetailsBindingSource As BindingSource
    Friend WithEvents BakingWorderdetailsTableAdapter As SigmaEmsDataSetTableAdapters.BakingWorderdetailsTableAdapter
    Friend WithEvents BakingComponentDetailsBindingSource As BindingSource
    Friend WithEvents BakingComponentDetailsTableAdapter As SigmaEmsDataSetTableAdapters.BakingComponentDetailsTableAdapter
    Friend WithEvents btnrefresh As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnextractComponentPartNumber As Button
    Friend WithEvents BakingInOperatorDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents WorkOrderListForBackEndTraceBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents UpdateComponentDetails As ToolStripButton
    Friend WithEvents QuantiyOrderedDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MainItemDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents WorkorderNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BakingWOIDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Workorderdetailsdgv As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents refreshbtn As Button
    Friend WithEvents btnbakeout As CheckBox
    Friend WithEvents btnbakein1 As CheckBox
    Friend WithEvents BakingCPNIDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BakingWOIDDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNbDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CompDescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents QuantityDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DistributedQtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents IgaReceiptNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LotNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Manufacturedatecode As DataGridViewTextBoxColumn
    Friend WithEvents Thickness As DataGridViewTextBoxColumn
    Friend WithEvents MSLLevelDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BakingTemperatureDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BakinghoursDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BakingIntimeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BakingInOperator As DataGridViewTextBoxColumn
    Friend WithEvents BakingouttimeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BakingoutoperatorDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Button1 As Button
    Friend WithEvents btnedit As Button
End Class
