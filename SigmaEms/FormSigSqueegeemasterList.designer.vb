<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSigSqueegeemasterList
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.txtupdationdate = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.txtfilter = New System.Windows.Forms.TextBox()
        Me.exprtexcel = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.RackNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProjectDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LengthDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PCBThicknessDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProcessChemistryDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Squeegee1DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Squeegee2DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ChangesDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdationDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TblSqueegeeMasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsDataSet1 = New SigmaEms.SigmaEmsDataSet1()
        Me.txtremarks = New System.Windows.Forms.TextBox()
        Me.txtchanges = New System.Windows.Forms.TextBox()
        Me.txtthickness = New System.Windows.Forms.TextBox()
        Me.txtproductcode = New System.Windows.Forms.TextBox()
        Me.txtproject = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtlength = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtsqueegee1 = New System.Windows.Forms.TextBox()
        Me.txtsqueegee2 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtdescription = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtchemistry = New System.Windows.Forms.ComboBox()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Tbl_SqueegeeMasterListTableAdapter1 = New SigmaEms.SigmaEmsDataSet1TableAdapters.Tbl_SqueegeeMasterListTableAdapter()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtrackno = New System.Windows.Forms.TextBox()
        Me.LabelFilter = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.btnPendinglist = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblSqueegeeMasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtupdationdate
        '
        Me.txtupdationdate.Location = New System.Drawing.Point(143, 439)
        Me.txtupdationdate.Name = "txtupdationdate"
        Me.txtupdationdate.ReadOnly = True
        Me.txtupdationdate.Size = New System.Drawing.Size(173, 20)
        Me.txtupdationdate.TabIndex = 76
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(160, 515)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(123, 31)
        Me.btnSave.TabIndex = 74
        Me.btnSave.Text = "Add New"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnupdate
        '
        Me.btnupdate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.Location = New System.Drawing.Point(8, 515)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(108, 31)
        Me.btnupdate.TabIndex = 73
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(639, 91)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(108, 23)
        Me.Button2.TabIndex = 71
        Me.Button2.Text = "Clear Filter"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'txtfilter
        '
        Me.txtfilter.Location = New System.Drawing.Point(420, 92)
        Me.txtfilter.Name = "txtfilter"
        Me.txtfilter.Size = New System.Drawing.Size(205, 20)
        Me.txtfilter.TabIndex = 69
        '
        'exprtexcel
        '
        Me.exprtexcel.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.exprtexcel.Location = New System.Drawing.Point(1071, 85)
        Me.exprtexcel.Name = "exprtexcel"
        Me.exprtexcel.Size = New System.Drawing.Size(108, 23)
        Me.exprtexcel.TabIndex = 67
        Me.exprtexcel.Text = "Export Excel"
        Me.exprtexcel.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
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
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RackNo, Me.ProjectDataGridViewTextBoxColumn, Me.ProductCodeDataGridViewTextBoxColumn, Me.DescriptionDataGridViewTextBoxColumn, Me.LengthDataGridViewTextBoxColumn, Me.PCBThicknessDataGridViewTextBoxColumn, Me.ProcessChemistryDataGridViewTextBoxColumn, Me.Squeegee1DataGridViewTextBoxColumn, Me.Squeegee2DataGridViewTextBoxColumn, Me.ChangesDataGridViewTextBoxColumn, Me.UpdationDate, Me.Remarks})
        Me.DataGridView1.DataSource = Me.TblSqueegeeMasterListBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.Location = New System.Drawing.Point(371, 119)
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
        Me.DataGridView1.TabIndex = 66
        '
        'RackNo
        '
        Me.RackNo.DataPropertyName = "RackNo"
        Me.RackNo.HeaderText = "RackNo"
        Me.RackNo.Name = "RackNo"
        Me.RackNo.ReadOnly = True
        '
        'ProjectDataGridViewTextBoxColumn
        '
        Me.ProjectDataGridViewTextBoxColumn.DataPropertyName = "Project"
        Me.ProjectDataGridViewTextBoxColumn.HeaderText = "Project"
        Me.ProjectDataGridViewTextBoxColumn.Name = "ProjectDataGridViewTextBoxColumn"
        Me.ProjectDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ProductCodeDataGridViewTextBoxColumn
        '
        Me.ProductCodeDataGridViewTextBoxColumn.DataPropertyName = "ProductCode"
        Me.ProductCodeDataGridViewTextBoxColumn.HeaderText = "ProductCode"
        Me.ProductCodeDataGridViewTextBoxColumn.Name = "ProductCodeDataGridViewTextBoxColumn"
        Me.ProductCodeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DescriptionDataGridViewTextBoxColumn
        '
        Me.DescriptionDataGridViewTextBoxColumn.DataPropertyName = "Description"
        Me.DescriptionDataGridViewTextBoxColumn.HeaderText = "Description"
        Me.DescriptionDataGridViewTextBoxColumn.Name = "DescriptionDataGridViewTextBoxColumn"
        Me.DescriptionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LengthDataGridViewTextBoxColumn
        '
        Me.LengthDataGridViewTextBoxColumn.DataPropertyName = "Length"
        Me.LengthDataGridViewTextBoxColumn.HeaderText = "Length"
        Me.LengthDataGridViewTextBoxColumn.Name = "LengthDataGridViewTextBoxColumn"
        Me.LengthDataGridViewTextBoxColumn.ReadOnly = True
        '
        'PCBThicknessDataGridViewTextBoxColumn
        '
        Me.PCBThicknessDataGridViewTextBoxColumn.DataPropertyName = "PCBThickness"
        Me.PCBThicknessDataGridViewTextBoxColumn.HeaderText = "PCBThickness"
        Me.PCBThicknessDataGridViewTextBoxColumn.Name = "PCBThicknessDataGridViewTextBoxColumn"
        Me.PCBThicknessDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ProcessChemistryDataGridViewTextBoxColumn
        '
        Me.ProcessChemistryDataGridViewTextBoxColumn.DataPropertyName = "ProcessChemistry"
        Me.ProcessChemistryDataGridViewTextBoxColumn.HeaderText = "ProcessChemistry"
        Me.ProcessChemistryDataGridViewTextBoxColumn.Name = "ProcessChemistryDataGridViewTextBoxColumn"
        Me.ProcessChemistryDataGridViewTextBoxColumn.ReadOnly = True
        '
        'Squeegee1DataGridViewTextBoxColumn
        '
        Me.Squeegee1DataGridViewTextBoxColumn.DataPropertyName = "Squeegee1"
        Me.Squeegee1DataGridViewTextBoxColumn.HeaderText = "Squeegee1"
        Me.Squeegee1DataGridViewTextBoxColumn.Name = "Squeegee1DataGridViewTextBoxColumn"
        Me.Squeegee1DataGridViewTextBoxColumn.ReadOnly = True
        '
        'Squeegee2DataGridViewTextBoxColumn
        '
        Me.Squeegee2DataGridViewTextBoxColumn.DataPropertyName = "Squeegee2"
        Me.Squeegee2DataGridViewTextBoxColumn.HeaderText = "Squeegee2"
        Me.Squeegee2DataGridViewTextBoxColumn.Name = "Squeegee2DataGridViewTextBoxColumn"
        Me.Squeegee2DataGridViewTextBoxColumn.ReadOnly = True
        '
        'ChangesDataGridViewTextBoxColumn
        '
        Me.ChangesDataGridViewTextBoxColumn.DataPropertyName = "Changes"
        Me.ChangesDataGridViewTextBoxColumn.HeaderText = "Changes"
        Me.ChangesDataGridViewTextBoxColumn.Name = "ChangesDataGridViewTextBoxColumn"
        Me.ChangesDataGridViewTextBoxColumn.ReadOnly = True
        '
        'UpdationDate
        '
        Me.UpdationDate.DataPropertyName = "UpdationDate"
        Me.UpdationDate.HeaderText = "Updation Date"
        Me.UpdationDate.Name = "UpdationDate"
        Me.UpdationDate.ReadOnly = True
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        Me.Remarks.ReadOnly = True
        '
        'TblSqueegeeMasterListBindingSource
        '
        Me.TblSqueegeeMasterListBindingSource.DataMember = "Tbl_SqueegeeMasterList"
        Me.TblSqueegeeMasterListBindingSource.DataSource = Me.SigmaEmsDataSet1
        '
        'SigmaEmsDataSet1
        '
        Me.SigmaEmsDataSet1.DataSetName = "SigmaEmsDataSet1"
        Me.SigmaEmsDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'txtremarks
        '
        Me.txtremarks.Location = New System.Drawing.Point(143, 466)
        Me.txtremarks.Name = "txtremarks"
        Me.txtremarks.Size = New System.Drawing.Size(173, 20)
        Me.txtremarks.TabIndex = 65
        '
        'txtchanges
        '
        Me.txtchanges.Location = New System.Drawing.Point(144, 409)
        Me.txtchanges.Name = "txtchanges"
        Me.txtchanges.Size = New System.Drawing.Size(172, 20)
        Me.txtchanges.TabIndex = 64
        '
        'txtthickness
        '
        Me.txtthickness.Location = New System.Drawing.Point(144, 376)
        Me.txtthickness.Name = "txtthickness"
        Me.txtthickness.Size = New System.Drawing.Size(172, 20)
        Me.txtthickness.TabIndex = 61
        '
        'txtproductcode
        '
        Me.txtproductcode.Location = New System.Drawing.Point(144, 114)
        Me.txtproductcode.Name = "txtproductcode"
        Me.txtproductcode.Size = New System.Drawing.Size(172, 20)
        Me.txtproductcode.TabIndex = 58
        '
        'txtproject
        '
        Me.txtproject.Location = New System.Drawing.Point(144, 79)
        Me.txtproject.Name = "txtproject"
        Me.txtproject.Size = New System.Drawing.Size(172, 20)
        Me.txtproject.TabIndex = 57
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(7, 471)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(52, 15)
        Me.Label13.TabIndex = 55
        Me.Label13.Text = "Remarks"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(7, 444)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(84, 15)
        Me.Label12.TabIndex = 54
        Me.Label12.Text = "Updation Date"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(7, 414)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(52, 15)
        Me.Label11.TabIndex = 53
        Me.Label11.Text = "Changes"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(7, 381)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(116, 15)
        Me.Label7.TabIndex = 49
        Me.Label7.Text = "PCB Thickness (MM)"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(10, 276)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(63, 15)
        Me.Label6.TabIndex = 48
        Me.Label6.Text = "Squeege-1"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(12, 231)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(60, 15)
        Me.Label5.TabIndex = 47
        Me.Label5.Text = "Chemistry"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 119)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 15)
        Me.Label3.TabIndex = 46
        Me.Label3.Text = "Product Code"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 84)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 15)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Project"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 195)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(51, 15)
        Me.Label1.TabIndex = 44
        Me.Label1.Text = "Rack No"
        '
        'txtlength
        '
        Me.txtlength.Location = New System.Drawing.Point(142, 336)
        Me.txtlength.Name = "txtlength"
        Me.txtlength.Size = New System.Drawing.Size(172, 20)
        Me.txtlength.TabIndex = 78
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(10, 341)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(44, 15)
        Me.Label4.TabIndex = 77
        Me.Label4.Text = "Length"
        '
        'txtsqueegee1
        '
        Me.txtsqueegee1.Location = New System.Drawing.Point(144, 276)
        Me.txtsqueegee1.Name = "txtsqueegee1"
        Me.txtsqueegee1.Size = New System.Drawing.Size(169, 20)
        Me.txtsqueegee1.TabIndex = 81
        '
        'txtsqueegee2
        '
        Me.txtsqueegee2.Location = New System.Drawing.Point(144, 308)
        Me.txtsqueegee2.Name = "txtsqueegee2"
        Me.txtsqueegee2.Size = New System.Drawing.Size(169, 20)
        Me.txtsqueegee2.TabIndex = 83
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(10, 308)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(65, 15)
        Me.Label10.TabIndex = 82
        Me.Label10.Text = "Squeege-2"
        '
        'txtdescription
        '
        Me.txtdescription.Location = New System.Drawing.Point(147, 154)
        Me.txtdescription.Name = "txtdescription"
        Me.txtdescription.Size = New System.Drawing.Size(172, 20)
        Me.txtdescription.TabIndex = 85
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(15, 159)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(68, 15)
        Me.Label15.TabIndex = 84
        Me.Label15.Text = "Description"
        '
        'txtchemistry
        '
        Me.txtchemistry.FormattingEnabled = True
        Me.txtchemistry.Items.AddRange(New Object() {"", "ROHS", "NON-ROHS", "GLUE"})
        Me.txtchemistry.Location = New System.Drawing.Point(143, 225)
        Me.txtchemistry.Name = "txtchemistry"
        Me.txtchemistry.Size = New System.Drawing.Size(176, 21)
        Me.txtchemistry.TabIndex = 86
        '
        'btndelete
        '
        Me.btndelete.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.Location = New System.Drawing.Point(753, 92)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(113, 23)
        Me.btndelete.TabIndex = 88
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = True
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(390, 21)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(257, 32)
        Me.Label16.TabIndex = 89
        Me.Label16.Text = "Squeegee Master List"
        '
        'Tbl_SqueegeeMasterListTableAdapter1
        '
        Me.Tbl_SqueegeeMasterListTableAdapter1.ClearBeforeFill = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(1059, 21)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(143, 32)
        Me.Button1.TabIndex = 90
        Me.Button1.Text = "RackLevel >>"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'txtrackno
        '
        Me.txtrackno.Location = New System.Drawing.Point(143, 190)
        Me.txtrackno.Name = "txtrackno"
        Me.txtrackno.Size = New System.Drawing.Size(169, 20)
        Me.txtrackno.TabIndex = 91
        '
        'LabelFilter
        '
        Me.LabelFilter.AutoSize = True
        Me.LabelFilter.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.LabelFilter.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelFilter.Location = New System.Drawing.Point(368, 93)
        Me.LabelFilter.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelFilter.Name = "LabelFilter"
        Me.LabelFilter.Size = New System.Drawing.Size(45, 18)
        Me.LabelFilter.TabIndex = 94
        Me.LabelFilter.Text = "Filter :"
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(834, 16)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(171, 43)
        Me.Button3.TabIndex = 95
        Me.Button3.Text = "Sqeegee selection matrix"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'btnPendinglist
        '
        Me.btnPendinglist.BackColor = System.Drawing.Color.MintCream
        Me.btnPendinglist.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPendinglist.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnPendinglist.Location = New System.Drawing.Point(872, 84)
        Me.btnPendinglist.Name = "btnPendinglist"
        Me.btnPendinglist.Size = New System.Drawing.Size(147, 32)
        Me.btnPendinglist.TabIndex = 98
        Me.btnPendinglist.Text = "Pending For Update"
        Me.btnPendinglist.UseVisualStyleBackColor = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(144, 249)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(39, 13)
        Me.Label8.TabIndex = 99
        Me.Label8.Text = "Label8"
        Me.Label8.Visible = False
        '
        'FormSigSqueegeemasterList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(1239, 585)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.btnPendinglist)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.LabelFilter)
        Me.Controls.Add(Me.txtrackno)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.txtchemistry)
        Me.Controls.Add(Me.txtdescription)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtsqueegee2)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtsqueegee1)
        Me.Controls.Add(Me.txtlength)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtupdationdate)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtfilter)
        Me.Controls.Add(Me.exprtexcel)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.txtremarks)
        Me.Controls.Add(Me.txtchanges)
        Me.Controls.Add(Me.txtthickness)
        Me.Controls.Add(Me.txtproductcode)
        Me.Controls.Add(Me.txtproject)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormSigSqueegeemasterList"
        Me.Text = "Squeegee Master List"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblSqueegeeMasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtupdationdate As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnupdate As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents txtfilter As TextBox
    Friend WithEvents exprtexcel As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtremarks As TextBox
    Friend WithEvents txtchanges As TextBox
    Friend WithEvents txtthickness As TextBox
    Friend WithEvents txtproductcode As TextBox
    Friend WithEvents txtproject As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtlength As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents SqueezzeeMasterlist As SigmaEmsDataSet1
    Friend WithEvents Tbl_SqueegeeMasterListTableAdapter As SigmaEmsDataSet1TableAdapters.Tbl_SqueegeeMasterListTableAdapter
    Friend WithEvents txtsqueegee1 As TextBox
    Friend WithEvents txtsqueegee2 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtdescription As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtchemistry As ComboBox
    Friend WithEvents btndelete As Button
    Friend WithEvents Label16 As Label
    Friend WithEvents SigmaEmsDataSet1 As SigmaEmsDataSet1
    Friend WithEvents TblSqueegeeMasterListBindingSource As BindingSource
    Friend WithEvents Tbl_SqueegeeMasterListTableAdapter1 As SigmaEmsDataSet1TableAdapters.Tbl_SqueegeeMasterListTableAdapter
    Friend WithEvents Button1 As Button
    Friend WithEvents txtrackno As TextBox
    Friend WithEvents LabelFilter As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents btnPendinglist As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents RackNo As DataGridViewTextBoxColumn
    Friend WithEvents ProjectDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProductCodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LengthDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PCBThicknessDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProcessChemistryDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Squeegee1DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Squeegee2DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ChangesDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UpdationDate As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
End Class
