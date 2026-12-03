<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSqueegeeChemistryMasterList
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
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.TblSqueegeeChemistryListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsDataSet = New SigmaEms.SigmaEmsDataSet()
        Me.Labelfilterby = New System.Windows.Forms.Label()
        Me.LabelFilter = New System.Windows.Forms.Label()
        Me.TxtFilter = New System.Windows.Forms.TextBox()
        Me.Tbl_SqueegeeChemistryListTableAdapter = New SigmaEms.SigmaEmsDataSetTableAdapters.Tbl_SqueegeeChemistryListTableAdapter()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProcessChemistryDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BoardLengthDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PrimarySqueegeeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SecondarySqueegeeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblSqueegeeChemistryListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.ProcessChemistryDataGridViewTextBoxColumn, Me.BoardLengthDataGridViewTextBoxColumn, Me.PrimarySqueegeeDataGridViewTextBoxColumn, Me.SecondarySqueegeeDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.TblSqueegeeChemistryListBindingSource
        Me.DataGridView1.Location = New System.Drawing.Point(12, 59)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(756, 561)
        Me.DataGridView1.TabIndex = 0
        '
        'TblSqueegeeChemistryListBindingSource
        '
        Me.TblSqueegeeChemistryListBindingSource.DataMember = "Tbl_SqueegeeChemistryList"
        Me.TblSqueegeeChemistryListBindingSource.DataSource = Me.SigmaEmsDataSet
        '
        'SigmaEmsDataSet
        '
        Me.SigmaEmsDataSet.DataSetName = "SigmaEmsDataSet"
        Me.SigmaEmsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Labelfilterby
        '
        Me.Labelfilterby.AutoSize = True
        Me.Labelfilterby.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Labelfilterby.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelfilterby.Location = New System.Drawing.Point(306, 25)
        Me.Labelfilterby.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Labelfilterby.Name = "Labelfilterby"
        Me.Labelfilterby.Size = New System.Drawing.Size(30, 18)
        Me.Labelfilterby.TabIndex = 27
        Me.Labelfilterby.Text = "By :"
        '
        'LabelFilter
        '
        Me.LabelFilter.AutoSize = True
        Me.LabelFilter.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.LabelFilter.Font = New System.Drawing.Font("Book Antiqua", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelFilter.Location = New System.Drawing.Point(13, 25)
        Me.LabelFilter.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelFilter.Name = "LabelFilter"
        Me.LabelFilter.Size = New System.Drawing.Size(45, 18)
        Me.LabelFilter.TabIndex = 26
        Me.LabelFilter.Text = "Filter :"
        '
        'TxtFilter
        '
        Me.TxtFilter.Location = New System.Drawing.Point(72, 22)
        Me.TxtFilter.Margin = New System.Windows.Forms.Padding(4)
        Me.TxtFilter.Name = "TxtFilter"
        Me.TxtFilter.Size = New System.Drawing.Size(225, 20)
        Me.TxtFilter.TabIndex = 25
        '
        'Tbl_SqueegeeChemistryListTableAdapter
        '
        Me.Tbl_SqueegeeChemistryListTableAdapter.ClearBeforeFill = True
        '
        'IDDataGridViewTextBoxColumn
        '
        Me.IDDataGridViewTextBoxColumn.DataPropertyName = "ID"
        Me.IDDataGridViewTextBoxColumn.HeaderText = "Sl.No"
        Me.IDDataGridViewTextBoxColumn.Name = "IDDataGridViewTextBoxColumn"
        Me.IDDataGridViewTextBoxColumn.ReadOnly = True
        Me.IDDataGridViewTextBoxColumn.Width = 60
        '
        'ProcessChemistryDataGridViewTextBoxColumn
        '
        Me.ProcessChemistryDataGridViewTextBoxColumn.DataPropertyName = "ProcessChemistry"
        Me.ProcessChemistryDataGridViewTextBoxColumn.HeaderText = "ProcessChemistry"
        Me.ProcessChemistryDataGridViewTextBoxColumn.Name = "ProcessChemistryDataGridViewTextBoxColumn"
        Me.ProcessChemistryDataGridViewTextBoxColumn.Width = 130
        '
        'BoardLengthDataGridViewTextBoxColumn
        '
        Me.BoardLengthDataGridViewTextBoxColumn.DataPropertyName = "BoardLength"
        Me.BoardLengthDataGridViewTextBoxColumn.HeaderText = "BoardLength(mm)"
        Me.BoardLengthDataGridViewTextBoxColumn.Name = "BoardLengthDataGridViewTextBoxColumn"
        Me.BoardLengthDataGridViewTextBoxColumn.Width = 120
        '
        'PrimarySqueegeeDataGridViewTextBoxColumn
        '
        Me.PrimarySqueegeeDataGridViewTextBoxColumn.DataPropertyName = "PrimarySqueegee"
        Me.PrimarySqueegeeDataGridViewTextBoxColumn.HeaderText = "PrimarySqueegee"
        Me.PrimarySqueegeeDataGridViewTextBoxColumn.Name = "PrimarySqueegeeDataGridViewTextBoxColumn"
        Me.PrimarySqueegeeDataGridViewTextBoxColumn.Width = 200
        '
        'SecondarySqueegeeDataGridViewTextBoxColumn
        '
        Me.SecondarySqueegeeDataGridViewTextBoxColumn.DataPropertyName = "SecondarySqueegee"
        Me.SecondarySqueegeeDataGridViewTextBoxColumn.HeaderText = "SecondarySqueegee"
        Me.SecondarySqueegeeDataGridViewTextBoxColumn.Name = "SecondarySqueegeeDataGridViewTextBoxColumn"
        Me.SecondarySqueegeeDataGridViewTextBoxColumn.Width = 200
        '
        'FrmSqueegeeChemistryMasterList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(774, 632)
        Me.Controls.Add(Me.Labelfilterby)
        Me.Controls.Add(Me.LabelFilter)
        Me.Controls.Add(Me.TxtFilter)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "FrmSqueegeeChemistryMasterList"
        Me.Text = "FrmSqueegeeChemistryMasterList"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblSqueegeeChemistryListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    'Friend WithEvents Tbl_SqueegeeChemistryListTableAdapter As SigmaEmsDataSet1TableAdapters.Tbl_SqueegeeChemistryListTableAdapter
    Friend WithEvents Labelfilterby As Label
    Friend WithEvents LabelFilter As Label
    Friend WithEvents TxtFilter As TextBox
    Friend WithEvents SigmaEmsDataSet As SigmaEmsDataSet
    Friend WithEvents TblSqueegeeChemistryListBindingSource As BindingSource
    Friend WithEvents Tbl_SqueegeeChemistryListTableAdapter As SigmaEmsDataSetTableAdapters.Tbl_SqueegeeChemistryListTableAdapter
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProcessChemistryDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BoardLengthDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PrimarySqueegeeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SecondarySqueegeeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
