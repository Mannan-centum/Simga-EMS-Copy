<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormSigStencilMasterList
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtrackno = New System.Windows.Forms.TextBox()
        Me.txtproductcode = New System.Windows.Forms.TextBox()
        Me.txtthickness = New System.Windows.Forms.TextBox()
        Me.txtrefno = New System.Windows.Forms.TextBox()
        Me.txtchanges = New System.Windows.Forms.TextBox()
        Me.txtremarks = New System.Windows.Forms.TextBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.SCID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RackNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SideDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ChemistryDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StencilToolingCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ThicknessDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RefNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ManufacturerDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MFGDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ChangesDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdationDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RemarksDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TblSigStencilMasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsDataSet = New SigmaEms.SigmaEmsDataSet()
        Me.exprtexcel = New System.Windows.Forms.Button()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.TextBoxTotalSlotsAvailable = New System.Windows.Forms.TextBox()
        Me.TextBoxAllocatedSlots = New System.Windows.Forms.TextBox()
        Me.TextBoxAvailableSlots = New System.Windows.Forms.TextBox()
        Me.txtfilter = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Tbl_SigStencilMasterListTableAdapter = New SigmaEms.SigmaEmsDataSetTableAdapters.Tbl_SigStencilMasterListTableAdapter()
        Me.txtstencilcode = New System.Windows.Forms.RichTextBox()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.txtmfgdate = New System.Windows.Forms.DateTimePicker()
        Me.txtupdationdate = New System.Windows.Forms.TextBox()
        Me.txtside = New System.Windows.Forms.ComboBox()
        Me.txtchemistry = New System.Windows.Forms.ComboBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.Availableslotscheck = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.LabelFilter = New System.Windows.Forms.Label()
        Me.btnPendinglist = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblSigStencilMasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 113)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(51, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Rack No"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 151)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 15)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Product Code"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 183)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(30, 15)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Side"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(12, 213)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(60, 15)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Chemistry"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(12, 240)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(116, 15)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Stencil Toolind Code"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(12, 286)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(92, 15)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Thickness (Mils)"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(12, 312)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(43, 15)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "Ref No"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(13, 394)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(60, 15)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "MFG Date"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(13, 428)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(52, 15)
        Me.Label11.TabIndex = 10
        Me.Label11.Text = "Changes"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(13, 454)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(84, 15)
        Me.Label12.TabIndex = 11
        Me.Label12.Text = "Updation Date"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(12, 485)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(52, 15)
        Me.Label13.TabIndex = 12
        Me.Label13.Text = "Remarks"
        '
        'txtrackno
        '
        Me.txtrackno.Location = New System.Drawing.Point(144, 108)
        Me.txtrackno.Name = "txtrackno"
        Me.txtrackno.Size = New System.Drawing.Size(172, 20)
        Me.txtrackno.TabIndex = 13
        '
        'txtproductcode
        '
        Me.txtproductcode.Location = New System.Drawing.Point(144, 146)
        Me.txtproductcode.Name = "txtproductcode"
        Me.txtproductcode.Size = New System.Drawing.Size(172, 20)
        Me.txtproductcode.TabIndex = 15
        '
        'txtthickness
        '
        Me.txtthickness.Location = New System.Drawing.Point(144, 281)
        Me.txtthickness.Name = "txtthickness"
        Me.txtthickness.Size = New System.Drawing.Size(172, 20)
        Me.txtthickness.TabIndex = 19
        '
        'txtrefno
        '
        Me.txtrefno.Location = New System.Drawing.Point(144, 307)
        Me.txtrefno.Name = "txtrefno"
        Me.txtrefno.Size = New System.Drawing.Size(172, 20)
        Me.txtrefno.TabIndex = 20
        '
        'txtchanges
        '
        Me.txtchanges.Location = New System.Drawing.Point(146, 423)
        Me.txtchanges.Name = "txtchanges"
        Me.txtchanges.Size = New System.Drawing.Size(172, 20)
        Me.txtchanges.TabIndex = 23
        '
        'txtremarks
        '
        Me.txtremarks.Location = New System.Drawing.Point(145, 480)
        Me.txtremarks.Name = "txtremarks"
        Me.txtremarks.Size = New System.Drawing.Size(173, 20)
        Me.txtremarks.TabIndex = 25
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SCID, Me.DataGridViewTextBoxColumn1, Me.RackNoDataGridViewTextBoxColumn, Me.ProductCodeDataGridViewTextBoxColumn, Me.SideDataGridViewTextBoxColumn, Me.ChemistryDataGridViewTextBoxColumn, Me.StencilToolingCodeDataGridViewTextBoxColumn, Me.ThicknessDataGridViewTextBoxColumn, Me.RefNoDataGridViewTextBoxColumn, Me.ManufacturerDataGridViewTextBoxColumn, Me.MFGDateDataGridViewTextBoxColumn, Me.ChangesDataGridViewTextBoxColumn, Me.UpdationDateDataGridViewTextBoxColumn, Me.RemarksDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.TblSigStencilMasterListBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.Location = New System.Drawing.Point(374, 142)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.Size = New System.Drawing.Size(812, 446)
        Me.DataGridView1.TabIndex = 26
        '
        'SCID
        '
        Me.SCID.DataPropertyName = "SCID"
        Me.SCID.HeaderText = "Sl.No"
        Me.SCID.Name = "SCID"
        Me.SCID.ReadOnly = True
        Me.SCID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "SCID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "SCID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'RackNoDataGridViewTextBoxColumn
        '
        Me.RackNoDataGridViewTextBoxColumn.DataPropertyName = "RackNo"
        Me.RackNoDataGridViewTextBoxColumn.HeaderText = "RackNo"
        Me.RackNoDataGridViewTextBoxColumn.Name = "RackNoDataGridViewTextBoxColumn"
        Me.RackNoDataGridViewTextBoxColumn.ReadOnly = True
        Me.RackNoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ProductCodeDataGridViewTextBoxColumn
        '
        Me.ProductCodeDataGridViewTextBoxColumn.DataPropertyName = "ProductCode"
        Me.ProductCodeDataGridViewTextBoxColumn.HeaderText = "ProductCode"
        Me.ProductCodeDataGridViewTextBoxColumn.Name = "ProductCodeDataGridViewTextBoxColumn"
        Me.ProductCodeDataGridViewTextBoxColumn.ReadOnly = True
        Me.ProductCodeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'SideDataGridViewTextBoxColumn
        '
        Me.SideDataGridViewTextBoxColumn.DataPropertyName = "Side"
        Me.SideDataGridViewTextBoxColumn.HeaderText = "Side"
        Me.SideDataGridViewTextBoxColumn.Name = "SideDataGridViewTextBoxColumn"
        Me.SideDataGridViewTextBoxColumn.ReadOnly = True
        Me.SideDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ChemistryDataGridViewTextBoxColumn
        '
        Me.ChemistryDataGridViewTextBoxColumn.DataPropertyName = "Chemistry"
        Me.ChemistryDataGridViewTextBoxColumn.HeaderText = "Chemistry"
        Me.ChemistryDataGridViewTextBoxColumn.Name = "ChemistryDataGridViewTextBoxColumn"
        Me.ChemistryDataGridViewTextBoxColumn.ReadOnly = True
        Me.ChemistryDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'StencilToolingCodeDataGridViewTextBoxColumn
        '
        Me.StencilToolingCodeDataGridViewTextBoxColumn.DataPropertyName = "StencilToolingCode"
        Me.StencilToolingCodeDataGridViewTextBoxColumn.HeaderText = "StencilToolingCode"
        Me.StencilToolingCodeDataGridViewTextBoxColumn.Name = "StencilToolingCodeDataGridViewTextBoxColumn"
        Me.StencilToolingCodeDataGridViewTextBoxColumn.ReadOnly = True
        Me.StencilToolingCodeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ThicknessDataGridViewTextBoxColumn
        '
        Me.ThicknessDataGridViewTextBoxColumn.DataPropertyName = "Thickness"
        Me.ThicknessDataGridViewTextBoxColumn.HeaderText = "Thickness"
        Me.ThicknessDataGridViewTextBoxColumn.Name = "ThicknessDataGridViewTextBoxColumn"
        Me.ThicknessDataGridViewTextBoxColumn.ReadOnly = True
        Me.ThicknessDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'RefNoDataGridViewTextBoxColumn
        '
        Me.RefNoDataGridViewTextBoxColumn.DataPropertyName = "RefNo"
        Me.RefNoDataGridViewTextBoxColumn.HeaderText = "RefNo"
        Me.RefNoDataGridViewTextBoxColumn.Name = "RefNoDataGridViewTextBoxColumn"
        Me.RefNoDataGridViewTextBoxColumn.ReadOnly = True
        Me.RefNoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ManufacturerDataGridViewTextBoxColumn
        '
        Me.ManufacturerDataGridViewTextBoxColumn.DataPropertyName = "Manufacturer"
        Me.ManufacturerDataGridViewTextBoxColumn.HeaderText = "Manufacturer"
        Me.ManufacturerDataGridViewTextBoxColumn.Name = "ManufacturerDataGridViewTextBoxColumn"
        Me.ManufacturerDataGridViewTextBoxColumn.ReadOnly = True
        Me.ManufacturerDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'MFGDateDataGridViewTextBoxColumn
        '
        Me.MFGDateDataGridViewTextBoxColumn.DataPropertyName = "MFGDate"
        Me.MFGDateDataGridViewTextBoxColumn.HeaderText = "MFGDate"
        Me.MFGDateDataGridViewTextBoxColumn.Name = "MFGDateDataGridViewTextBoxColumn"
        Me.MFGDateDataGridViewTextBoxColumn.ReadOnly = True
        Me.MFGDateDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ChangesDataGridViewTextBoxColumn
        '
        Me.ChangesDataGridViewTextBoxColumn.DataPropertyName = "Changes"
        Me.ChangesDataGridViewTextBoxColumn.HeaderText = "Changes"
        Me.ChangesDataGridViewTextBoxColumn.Name = "ChangesDataGridViewTextBoxColumn"
        Me.ChangesDataGridViewTextBoxColumn.ReadOnly = True
        Me.ChangesDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'UpdationDateDataGridViewTextBoxColumn
        '
        Me.UpdationDateDataGridViewTextBoxColumn.DataPropertyName = "UpdationDate"
        Me.UpdationDateDataGridViewTextBoxColumn.HeaderText = "UpdationDate"
        Me.UpdationDateDataGridViewTextBoxColumn.Name = "UpdationDateDataGridViewTextBoxColumn"
        Me.UpdationDateDataGridViewTextBoxColumn.ReadOnly = True
        Me.UpdationDateDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'RemarksDataGridViewTextBoxColumn
        '
        Me.RemarksDataGridViewTextBoxColumn.DataPropertyName = "Remarks"
        Me.RemarksDataGridViewTextBoxColumn.HeaderText = "Remarks"
        Me.RemarksDataGridViewTextBoxColumn.Name = "RemarksDataGridViewTextBoxColumn"
        Me.RemarksDataGridViewTextBoxColumn.ReadOnly = True
        Me.RemarksDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'TblSigStencilMasterListBindingSource
        '
        Me.TblSigStencilMasterListBindingSource.DataMember = "Tbl_SigStencilMasterList"
        Me.TblSigStencilMasterListBindingSource.DataSource = Me.SigmaEmsDataSet
        '
        'SigmaEmsDataSet
        '
        Me.SigmaEmsDataSet.DataSetName = "SigmaEmsDataSet"
        Me.SigmaEmsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'exprtexcel
        '
        Me.exprtexcel.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.exprtexcel.Location = New System.Drawing.Point(1071, 113)
        Me.exprtexcel.Name = "exprtexcel"
        Me.exprtexcel.Size = New System.Drawing.Size(108, 23)
        Me.exprtexcel.TabIndex = 27
        Me.exprtexcel.Text = "Export Excel"
        Me.exprtexcel.UseVisualStyleBackColor = True
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(913, 20)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(62, 15)
        Me.Label14.TabIndex = 29
        Me.Label14.Text = "Total Slots"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(913, 45)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(86, 15)
        Me.Label15.TabIndex = 30
        Me.Label15.Text = "Allocated Slots"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(913, 73)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(70, 15)
        Me.Label16.TabIndex = 31
        Me.Label16.Text = "Empty Slots"
        '
        'TextBoxTotalSlotsAvailable
        '
        Me.TextBoxTotalSlotsAvailable.Location = New System.Drawing.Point(1003, 15)
        Me.TextBoxTotalSlotsAvailable.Name = "TextBoxTotalSlotsAvailable"
        Me.TextBoxTotalSlotsAvailable.ReadOnly = True
        Me.TextBoxTotalSlotsAvailable.Size = New System.Drawing.Size(137, 20)
        Me.TextBoxTotalSlotsAvailable.TabIndex = 32
        '
        'TextBoxAllocatedSlots
        '
        Me.TextBoxAllocatedSlots.Location = New System.Drawing.Point(1003, 43)
        Me.TextBoxAllocatedSlots.Name = "TextBoxAllocatedSlots"
        Me.TextBoxAllocatedSlots.ReadOnly = True
        Me.TextBoxAllocatedSlots.Size = New System.Drawing.Size(137, 20)
        Me.TextBoxAllocatedSlots.TabIndex = 33
        '
        'TextBoxAvailableSlots
        '
        Me.TextBoxAvailableSlots.Location = New System.Drawing.Point(1003, 71)
        Me.TextBoxAvailableSlots.Name = "TextBoxAvailableSlots"
        Me.TextBoxAvailableSlots.ReadOnly = True
        Me.TextBoxAvailableSlots.Size = New System.Drawing.Size(137, 20)
        Me.TextBoxAvailableSlots.TabIndex = 34
        '
        'txtfilter
        '
        Me.txtfilter.Location = New System.Drawing.Point(433, 120)
        Me.txtfilter.Name = "txtfilter"
        Me.txtfilter.Size = New System.Drawing.Size(205, 20)
        Me.txtfilter.TabIndex = 35
        '
        'Button2
        '
        Me.Button2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(644, 118)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(108, 23)
        Me.Button2.TabIndex = 37
        Me.Button2.Text = "Clear Filter"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Tbl_SigStencilMasterListTableAdapter
        '
        Me.Tbl_SigStencilMasterListTableAdapter.ClearBeforeFill = True
        '
        'txtstencilcode
        '
        Me.txtstencilcode.Location = New System.Drawing.Point(143, 234)
        Me.txtstencilcode.Name = "txtstencilcode"
        Me.txtstencilcode.Size = New System.Drawing.Size(203, 41)
        Me.txtstencilcode.TabIndex = 38
        Me.txtstencilcode.Text = ""
        '
        'btnupdate
        '
        Me.btnupdate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.Location = New System.Drawing.Point(21, 528)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(108, 31)
        Me.btnupdate.TabIndex = 40
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(165, 527)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(123, 31)
        Me.btnSave.TabIndex = 41
        Me.btnSave.Text = "Add New"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'txtmfgdate
        '
        Me.txtmfgdate.Location = New System.Drawing.Point(145, 394)
        Me.txtmfgdate.Name = "txtmfgdate"
        Me.txtmfgdate.Size = New System.Drawing.Size(173, 20)
        Me.txtmfgdate.TabIndex = 42
        '
        'txtupdationdate
        '
        Me.txtupdationdate.Location = New System.Drawing.Point(145, 453)
        Me.txtupdationdate.Name = "txtupdationdate"
        Me.txtupdationdate.ReadOnly = True
        Me.txtupdationdate.Size = New System.Drawing.Size(173, 20)
        Me.txtupdationdate.TabIndex = 43
        '
        'txtside
        '
        Me.txtside.FormattingEnabled = True
        Me.txtside.Items.AddRange(New Object() {"", "TOP", "BOT"})
        Me.txtside.Location = New System.Drawing.Point(143, 173)
        Me.txtside.Name = "txtside"
        Me.txtside.Size = New System.Drawing.Size(173, 21)
        Me.txtside.TabIndex = 44
        '
        'txtchemistry
        '
        Me.txtchemistry.FormattingEnabled = True
        Me.txtchemistry.Items.AddRange(New Object() {"", "ROHS", "NON-ROHS"})
        Me.txtchemistry.Location = New System.Drawing.Point(143, 207)
        Me.txtchemistry.Name = "txtchemistry"
        Me.txtchemistry.Size = New System.Drawing.Size(173, 21)
        Me.txtchemistry.TabIndex = 45
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"", "Asahitec", "Maxim", "Satchidanand", "Apertronics", "Kristeel Precision"})
        Me.ComboBox1.Location = New System.Drawing.Point(142, 345)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(205, 21)
        Me.ComboBox1.TabIndex = 48
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(12, 351)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(79, 15)
        Me.Label17.TabIndex = 49
        Me.Label17.Text = "Manufacturer"
        '
        'btndelete
        '
        Me.btndelete.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.Location = New System.Drawing.Point(758, 118)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(113, 23)
        Me.btndelete.TabIndex = 50
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = True
        '
        'Availableslotscheck
        '
        Me.Availableslotscheck.AutoSize = True
        Me.Availableslotscheck.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Availableslotscheck.Location = New System.Drawing.Point(1146, 77)
        Me.Availableslotscheck.Name = "Availableslotscheck"
        Me.Availableslotscheck.Size = New System.Drawing.Size(15, 14)
        Me.Availableslotscheck.TabIndex = 51
        Me.Availableslotscheck.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(414, 31)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(222, 32)
        Me.Label9.TabIndex = 90
        Me.Label9.Text = "Stencil Master List"
        '
        'LabelFilter
        '
        Me.LabelFilter.AutoSize = True
        Me.LabelFilter.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.LabelFilter.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelFilter.Location = New System.Drawing.Point(381, 121)
        Me.LabelFilter.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelFilter.Name = "LabelFilter"
        Me.LabelFilter.Size = New System.Drawing.Size(45, 18)
        Me.LabelFilter.TabIndex = 92
        Me.LabelFilter.Text = "Filter :"
        '
        'btnPendinglist
        '
        Me.btnPendinglist.BackColor = System.Drawing.Color.MintCream
        Me.btnPendinglist.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPendinglist.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnPendinglist.Location = New System.Drawing.Point(890, 104)
        Me.btnPendinglist.Name = "btnPendinglist"
        Me.btnPendinglist.Size = New System.Drawing.Size(147, 32)
        Me.btnPendinglist.TabIndex = 100
        Me.btnPendinglist.Text = "Pending For Update"
        Me.btnPendinglist.UseVisualStyleBackColor = False
        '
        'FormSigStencilMasterList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(1211, 650)
        Me.Controls.Add(Me.btnPendinglist)
        Me.Controls.Add(Me.LabelFilter)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Availableslotscheck)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.txtchemistry)
        Me.Controls.Add(Me.txtside)
        Me.Controls.Add(Me.txtupdationdate)
        Me.Controls.Add(Me.txtmfgdate)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.txtstencilcode)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtfilter)
        Me.Controls.Add(Me.TextBoxAvailableSlots)
        Me.Controls.Add(Me.TextBoxAllocatedSlots)
        Me.Controls.Add(Me.TextBoxTotalSlotsAvailable)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.exprtexcel)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.txtremarks)
        Me.Controls.Add(Me.txtchanges)
        Me.Controls.Add(Me.txtrefno)
        Me.Controls.Add(Me.txtthickness)
        Me.Controls.Add(Me.txtproductcode)
        Me.Controls.Add(Me.txtrackno)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormSigStencilMasterList"
        Me.Text = "Form Stencil MasterList"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblSigStencilMasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtrackno As TextBox
    Friend WithEvents txtproductcode As TextBox
    Friend WithEvents txtthickness As TextBox
    Friend WithEvents txtrefno As TextBox
    Friend WithEvents txtchanges As TextBox
    Friend WithEvents txtremarks As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents exprtexcel As Button
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents TextBoxTotalSlotsAvailable As TextBox
    Friend WithEvents TextBoxAllocatedSlots As TextBox
    Friend WithEvents TextBoxAvailableSlots As TextBox
    Friend WithEvents txtfilter As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents SigmaEmsDataSet As SigmaEmsDataSet
    Friend WithEvents TblSigStencilMasterListBindingSource As BindingSource
    Friend WithEvents Tbl_SigStencilMasterListTableAdapter As SigmaEmsDataSetTableAdapters.Tbl_SigStencilMasterListTableAdapter
    Friend WithEvents txtstencilcode As RichTextBox
    Friend WithEvents btnupdate As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents txtmfgdate As DateTimePicker
    Friend WithEvents txtupdationdate As TextBox
    Friend WithEvents txtside As ComboBox
    Friend WithEvents txtchemistry As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label17 As Label
    Friend WithEvents btndelete As Button
    Friend WithEvents Availableslotscheck As CheckBox
    Friend WithEvents Label9 As Label
    Friend WithEvents LabelFilter As Label
    Friend WithEvents btnPendinglist As Button
    Friend WithEvents SCID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents RackNoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProductCodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SideDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ChemistryDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents StencilToolingCodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ThicknessDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RefNoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ManufacturerDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MFGDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ChangesDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UpdationDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RemarksDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
