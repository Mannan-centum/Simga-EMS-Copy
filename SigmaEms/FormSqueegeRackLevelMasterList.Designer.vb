<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSqueegeRackLevelMasterList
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
        Me.Labelfilterby = New System.Windows.Forms.Label()
        Me.LabelFilter = New System.Windows.Forms.Label()
        Me.TxtFilter = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmbType = New System.Windows.Forms.ComboBox()
        Me.TxtRemarks = New System.Windows.Forms.TextBox()
        Me.TxtRackNo = New System.Windows.Forms.TextBox()
        Me.TxtSqueegeName = New System.Windows.Forms.TextBox()
        Me.TblSqueegeRackLevelMasterListDataGridView = New System.Windows.Forms.DataGridView()
        Me.SqueegeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SqueegeNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RackNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TypeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RemarksDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedByDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TblSqueegeRackLevelMasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsDataSet1 = New SigmaEms.SigmaEmsDataSet1()
        Me.TblSqueegeRackLevelMasterListTableAdapter = New SigmaEms.SigmaEmsDataSet1TableAdapters.TblSqueegeRackLevelMasterListTableAdapter()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        CType(Me.TblSqueegeRackLevelMasterListDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblSqueegeRackLevelMasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Labelfilterby
        '
        Me.Labelfilterby.AutoSize = True
        Me.Labelfilterby.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Labelfilterby.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelfilterby.Location = New System.Drawing.Point(377, 151)
        Me.Labelfilterby.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Labelfilterby.Name = "Labelfilterby"
        Me.Labelfilterby.Size = New System.Drawing.Size(30, 18)
        Me.Labelfilterby.TabIndex = 24
        Me.Labelfilterby.Text = "By :"
        '
        'LabelFilter
        '
        Me.LabelFilter.AutoSize = True
        Me.LabelFilter.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.LabelFilter.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelFilter.Location = New System.Drawing.Point(84, 151)
        Me.LabelFilter.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelFilter.Name = "LabelFilter"
        Me.LabelFilter.Size = New System.Drawing.Size(45, 18)
        Me.LabelFilter.TabIndex = 23
        Me.LabelFilter.Text = "Filter :"
        '
        'TxtFilter
        '
        Me.TxtFilter.Location = New System.Drawing.Point(143, 148)
        Me.TxtFilter.Margin = New System.Windows.Forms.Padding(4)
        Me.TxtFilter.Name = "TxtFilter"
        Me.TxtFilter.Size = New System.Drawing.Size(225, 20)
        Me.TxtFilter.TabIndex = 22
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(58, 88)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(68, 18)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Remarks :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(716, 30)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 18)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Type :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(411, 33)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 18)
        Me.Label2.TabIndex = 19
        Me.Label2.Text = "Rack No :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 30)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(106, 18)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Squeege Name :"
        '
        'CmbType
        '
        Me.CmbType.FormattingEnabled = True
        Me.CmbType.Items.AddRange(New Object() {"ROHS", "NON-ROHS", "GLUE"})
        Me.CmbType.Location = New System.Drawing.Point(775, 26)
        Me.CmbType.Margin = New System.Windows.Forms.Padding(4)
        Me.CmbType.Name = "CmbType"
        Me.CmbType.Size = New System.Drawing.Size(140, 21)
        Me.CmbType.TabIndex = 17
        '
        'TxtRemarks
        '
        Me.TxtRemarks.Location = New System.Drawing.Point(143, 87)
        Me.TxtRemarks.Margin = New System.Windows.Forms.Padding(4)
        Me.TxtRemarks.Multiline = True
        Me.TxtRemarks.Name = "TxtRemarks"
        Me.TxtRemarks.Size = New System.Drawing.Size(539, 35)
        Me.TxtRemarks.TabIndex = 16
        '
        'TxtRackNo
        '
        Me.TxtRackNo.Location = New System.Drawing.Point(504, 30)
        Me.TxtRackNo.Margin = New System.Windows.Forms.Padding(4)
        Me.TxtRackNo.Name = "TxtRackNo"
        Me.TxtRackNo.Size = New System.Drawing.Size(178, 20)
        Me.TxtRackNo.TabIndex = 15
        '
        'TxtSqueegeName
        '
        Me.TxtSqueegeName.Location = New System.Drawing.Point(143, 30)
        Me.TxtSqueegeName.Margin = New System.Windows.Forms.Padding(4)
        Me.TxtSqueegeName.Name = "TxtSqueegeName"
        Me.TxtSqueegeName.Size = New System.Drawing.Size(225, 20)
        Me.TxtSqueegeName.TabIndex = 14
        '
        'TblSqueegeRackLevelMasterListDataGridView
        '
        Me.TblSqueegeRackLevelMasterListDataGridView.AllowUserToAddRows = False
        Me.TblSqueegeRackLevelMasterListDataGridView.AllowUserToDeleteRows = False
        Me.TblSqueegeRackLevelMasterListDataGridView.AutoGenerateColumns = False
        Me.TblSqueegeRackLevelMasterListDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Book Antiqua", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblSqueegeRackLevelMasterListDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblSqueegeRackLevelMasterListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblSqueegeRackLevelMasterListDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SqueegeID, Me.SqueegeNameDataGridViewTextBoxColumn, Me.RackNoDataGridViewTextBoxColumn, Me.TypeDataGridViewTextBoxColumn, Me.RemarksDataGridViewTextBoxColumn, Me.UpdatedByDataGridViewTextBoxColumn, Me.UpdatedDateDataGridViewTextBoxColumn})
        Me.TblSqueegeRackLevelMasterListDataGridView.DataSource = Me.TblSqueegeRackLevelMasterListBindingSource
        Me.TblSqueegeRackLevelMasterListDataGridView.Location = New System.Drawing.Point(12, 180)
        Me.TblSqueegeRackLevelMasterListDataGridView.Margin = New System.Windows.Forms.Padding(4)
        Me.TblSqueegeRackLevelMasterListDataGridView.Name = "TblSqueegeRackLevelMasterListDataGridView"
        Me.TblSqueegeRackLevelMasterListDataGridView.ReadOnly = True
        Me.TblSqueegeRackLevelMasterListDataGridView.Size = New System.Drawing.Size(937, 440)
        Me.TblSqueegeRackLevelMasterListDataGridView.TabIndex = 13
        '
        'SqueegeID
        '
        Me.SqueegeID.DataPropertyName = "SqueegeID"
        Me.SqueegeID.FillWeight = 35.53299!
        Me.SqueegeID.HeaderText = "S. No"
        Me.SqueegeID.Name = "SqueegeID"
        Me.SqueegeID.ReadOnly = True
        '
        'SqueegeNameDataGridViewTextBoxColumn
        '
        Me.SqueegeNameDataGridViewTextBoxColumn.DataPropertyName = "SqueegeName"
        Me.SqueegeNameDataGridViewTextBoxColumn.HeaderText = "SqueegeName"
        Me.SqueegeNameDataGridViewTextBoxColumn.Name = "SqueegeNameDataGridViewTextBoxColumn"
        Me.SqueegeNameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RackNoDataGridViewTextBoxColumn
        '
        Me.RackNoDataGridViewTextBoxColumn.DataPropertyName = "RackNo"
        Me.RackNoDataGridViewTextBoxColumn.HeaderText = "RackNo"
        Me.RackNoDataGridViewTextBoxColumn.Name = "RackNoDataGridViewTextBoxColumn"
        Me.RackNoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'TypeDataGridViewTextBoxColumn
        '
        Me.TypeDataGridViewTextBoxColumn.DataPropertyName = "Type"
        Me.TypeDataGridViewTextBoxColumn.HeaderText = "Type"
        Me.TypeDataGridViewTextBoxColumn.Name = "TypeDataGridViewTextBoxColumn"
        Me.TypeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RemarksDataGridViewTextBoxColumn
        '
        Me.RemarksDataGridViewTextBoxColumn.DataPropertyName = "Remarks"
        Me.RemarksDataGridViewTextBoxColumn.HeaderText = "Remarks"
        Me.RemarksDataGridViewTextBoxColumn.Name = "RemarksDataGridViewTextBoxColumn"
        Me.RemarksDataGridViewTextBoxColumn.ReadOnly = True
        '
        'UpdatedByDataGridViewTextBoxColumn
        '
        Me.UpdatedByDataGridViewTextBoxColumn.DataPropertyName = "UpdatedBy"
        Me.UpdatedByDataGridViewTextBoxColumn.HeaderText = "UpdatedBy"
        Me.UpdatedByDataGridViewTextBoxColumn.Name = "UpdatedByDataGridViewTextBoxColumn"
        Me.UpdatedByDataGridViewTextBoxColumn.ReadOnly = True
        '
        'UpdatedDateDataGridViewTextBoxColumn
        '
        Me.UpdatedDateDataGridViewTextBoxColumn.DataPropertyName = "UpdatedDate"
        Me.UpdatedDateDataGridViewTextBoxColumn.HeaderText = "UpdatedDate"
        Me.UpdatedDateDataGridViewTextBoxColumn.Name = "UpdatedDateDataGridViewTextBoxColumn"
        Me.UpdatedDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'TblSqueegeRackLevelMasterListBindingSource
        '
        Me.TblSqueegeRackLevelMasterListBindingSource.DataMember = "TblSqueegeRackLevelMasterList"
        Me.TblSqueegeRackLevelMasterListBindingSource.DataSource = Me.SigmaEmsDataSet1
        '
        'SigmaEmsDataSet1
        '
        Me.SigmaEmsDataSet1.DataSetName = "SigmaEmsDataSet1"
        Me.SigmaEmsDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblSqueegeRackLevelMasterListTableAdapter
        '
        Me.TblSqueegeRackLevelMasterListTableAdapter.ClearBeforeFill = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(434, 148)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(114, 26)
        Me.Button1.TabIndex = 25
        Me.Button1.Text = "Add New"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btndelete
        '
        Me.btndelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.Location = New System.Drawing.Point(650, 148)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(111, 24)
        Me.btndelete.TabIndex = 27
        Me.btndelete.Text = "Delete Rack"
        Me.btndelete.UseVisualStyleBackColor = True
        '
        'FormSqueegeRackLevelMasterList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(969, 640)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Labelfilterby)
        Me.Controls.Add(Me.LabelFilter)
        Me.Controls.Add(Me.TxtFilter)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CmbType)
        Me.Controls.Add(Me.TxtRemarks)
        Me.Controls.Add(Me.TxtRackNo)
        Me.Controls.Add(Me.TxtSqueegeName)
        Me.Controls.Add(Me.TblSqueegeRackLevelMasterListDataGridView)
        Me.Name = "FormSqueegeRackLevelMasterList"
        Me.Text = "FormSqueegeRackLevelMasterList"
        CType(Me.TblSqueegeRackLevelMasterListDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblSqueegeRackLevelMasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Labelfilterby As Label
    Friend WithEvents LabelFilter As Label
    Friend WithEvents TxtFilter As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents CmbType As ComboBox
    Friend WithEvents TxtRemarks As TextBox
    Friend WithEvents TxtRackNo As TextBox
    Friend WithEvents TxtSqueegeName As TextBox
    Friend WithEvents TblSqueegeRackLevelMasterListDataGridView As DataGridView
    Friend WithEvents SigmaEmsDataSet1 As SigmaEmsDataSet1
    Friend WithEvents TblSqueegeRackLevelMasterListBindingSource As BindingSource
    Friend WithEvents TblSqueegeRackLevelMasterListTableAdapter As SigmaEmsDataSet1TableAdapters.TblSqueegeRackLevelMasterListTableAdapter
    Friend WithEvents Button1 As Button
    Friend WithEvents SqueegeID As DataGridViewTextBoxColumn
    Friend WithEvents SqueegeNameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RackNoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TypeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents RemarksDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedByDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents btndelete As Button
End Class
