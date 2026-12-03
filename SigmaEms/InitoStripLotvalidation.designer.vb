<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InitoStripLotvalidation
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
        Me.InitostripdataBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.InitostripdataTableAdapter = New SigmaEms.DataSetPPCTableAdapters.InitostripdataTableAdapter()
        Me.AdvancedDataGridView1 = New Zuby.ADGV.AdvancedDataGridView()
        Me.txtfilepath = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnselect = New System.Windows.Forms.Button()
        Me.StripupcDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DcupcDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SpfsupcDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.InitostripdataBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'InitostripdataBindingSource
        '
        Me.InitostripdataBindingSource.DataMember = "Initostripdata"
        Me.InitostripdataBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'InitostripdataTableAdapter
        '
        Me.InitostripdataTableAdapter.ClearBeforeFill = True
        '
        'AdvancedDataGridView1
        '
        Me.AdvancedDataGridView1.AutoGenerateColumns = False
        Me.AdvancedDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AdvancedDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.StripupcDataGridViewTextBoxColumn, Me.DcupcDataGridViewTextBoxColumn, Me.SpfsupcDataGridViewTextBoxColumn})
        Me.AdvancedDataGridView1.DataSource = Me.InitostripdataBindingSource
        Me.AdvancedDataGridView1.FilterAndSortEnabled = True
        Me.AdvancedDataGridView1.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.Location = New System.Drawing.Point(16, 93)
        Me.AdvancedDataGridView1.MaxFilterButtonImageHeight = 23
        Me.AdvancedDataGridView1.Name = "AdvancedDataGridView1"
        Me.AdvancedDataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.AdvancedDataGridView1.Size = New System.Drawing.Size(494, 458)
        Me.AdvancedDataGridView1.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.TabIndex = 13
        '
        'txtfilepath
        '
        Me.txtfilepath.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfilepath.Location = New System.Drawing.Point(16, 46)
        Me.txtfilepath.Name = "txtfilepath"
        Me.txtfilepath.ReadOnly = True
        Me.txtfilepath.Size = New System.Drawing.Size(648, 21)
        Me.txtfilepath.TabIndex = 9
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(775, 46)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(92, 26)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "Upload"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnselect
        '
        Me.btnselect.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnselect.Location = New System.Drawing.Point(680, 45)
        Me.btnselect.Name = "btnselect"
        Me.btnselect.Size = New System.Drawing.Size(92, 26)
        Me.btnselect.TabIndex = 10
        Me.btnselect.Text = "Select File"
        Me.btnselect.UseVisualStyleBackColor = True
        '
        'StripupcDataGridViewTextBoxColumn
        '
        Me.StripupcDataGridViewTextBoxColumn.DataPropertyName = "Stripupc"
        Me.StripupcDataGridViewTextBoxColumn.HeaderText = "STRIP UPC"
        Me.StripupcDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.StripupcDataGridViewTextBoxColumn.Name = "StripupcDataGridViewTextBoxColumn"
        Me.StripupcDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.StripupcDataGridViewTextBoxColumn.Width = 150
        '
        'DcupcDataGridViewTextBoxColumn
        '
        Me.DcupcDataGridViewTextBoxColumn.DataPropertyName = "Dcupc"
        Me.DcupcDataGridViewTextBoxColumn.HeaderText = "DC UPC"
        Me.DcupcDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.DcupcDataGridViewTextBoxColumn.Name = "DcupcDataGridViewTextBoxColumn"
        Me.DcupcDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DcupcDataGridViewTextBoxColumn.Width = 150
        '
        'SpfsupcDataGridViewTextBoxColumn
        '
        Me.SpfsupcDataGridViewTextBoxColumn.DataPropertyName = "Spfsupc"
        Me.SpfsupcDataGridViewTextBoxColumn.HeaderText = "SPFS UPC"
        Me.SpfsupcDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.SpfsupcDataGridViewTextBoxColumn.Name = "SpfsupcDataGridViewTextBoxColumn"
        Me.SpfsupcDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.SpfsupcDataGridViewTextBoxColumn.Width = 150
        '
        'InitoStripLotvalidation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ClientSize = New System.Drawing.Size(878, 575)
        Me.Controls.Add(Me.AdvancedDataGridView1)
        Me.Controls.Add(Me.txtfilepath)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnselect)
        Me.Name = "InitoStripLotvalidation"
        Me.Text = "Inito Strip Validation"
        CType(Me.InitostripdataBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents InitostripdataBindingSource As BindingSource
    Friend WithEvents InitostripdataTableAdapter As DataSetPPCTableAdapters.InitostripdataTableAdapter
    Friend WithEvents AdvancedDataGridView1 As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents txtfilepath As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents btnselect As Button
    Friend WithEvents StripupcDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DcupcDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SpfsupcDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
