<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormOperatorEfficiency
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormOperatorEfficiency))
        Me.ProductCodeComboBox = New System.Windows.Forms.ComboBox()
        Me.TblOperatorEfficiencyMasterProductsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetOperatorEfficiency = New SigmaEms.DataSetOperatorEfficiency()
        Me.TblOperatorEfficiencyMasterListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ShiftSelectComboBox = New System.Windows.Forms.ComboBox()
        Me.Quantitybox = New System.Windows.Forms.NumericUpDown()
        Me.SubmitButton = New System.Windows.Forms.Button()
        Me.OperationNameComboBox = New System.Windows.Forms.ComboBox()
        Me.TblOperatorEfficiencyOfflineStageListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetOperatorEfficiency1 = New SigmaEms.DataSetOperatorEfficiency()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TblOperatorEfficiencyMasterListTableAdapter = New SigmaEms.DataSetOperatorEfficiencyTableAdapters.TblOperatorEfficiencyMasterListTableAdapter()
        Me.TblOperatorEfficiencyMasterProductsListTableAdapter = New SigmaEms.DataSetOperatorEfficiencyTableAdapters.TblOperatorEfficiencyMasterProductsListTableAdapter()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TblOperatorEfficiencyOfflineStageListTableAdapter = New SigmaEms.DataSetOperatorEfficiencyTableAdapters.TblOperatorEfficiencyOfflineStageListTableAdapter()
        CType(Me.TblOperatorEfficiencyMasterProductsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetOperatorEfficiency, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblOperatorEfficiencyMasterListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Quantitybox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblOperatorEfficiencyOfflineStageListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetOperatorEfficiency1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ProductCodeComboBox
        '
        Me.ProductCodeComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.ProductCodeComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ProductCodeComboBox.DataSource = Me.TblOperatorEfficiencyMasterProductsListBindingSource
        Me.ProductCodeComboBox.DisplayMember = "ProductCode"
        Me.ProductCodeComboBox.FormattingEnabled = True
        Me.ProductCodeComboBox.Location = New System.Drawing.Point(123, 106)
        Me.ProductCodeComboBox.Name = "ProductCodeComboBox"
        Me.ProductCodeComboBox.Size = New System.Drawing.Size(226, 21)
        Me.ProductCodeComboBox.TabIndex = 0
        Me.ProductCodeComboBox.ValueMember = "ProductCode"
        '
        'TblOperatorEfficiencyMasterProductsListBindingSource
        '
        Me.TblOperatorEfficiencyMasterProductsListBindingSource.DataMember = "TblOperatorEfficiencyMasterProductsList"
        Me.TblOperatorEfficiencyMasterProductsListBindingSource.DataSource = Me.DataSetOperatorEfficiency
        '
        'DataSetOperatorEfficiency
        '
        Me.DataSetOperatorEfficiency.DataSetName = "DataSetOperatorEfficiency"
        Me.DataSetOperatorEfficiency.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblOperatorEfficiencyMasterListBindingSource
        '
        Me.TblOperatorEfficiencyMasterListBindingSource.DataMember = "TblOperatorEfficiencyMasterList"
        Me.TblOperatorEfficiencyMasterListBindingSource.DataSource = Me.DataSetOperatorEfficiency
        '
        'ShiftSelectComboBox
        '
        Me.ShiftSelectComboBox.FormattingEnabled = True
        Me.ShiftSelectComboBox.Items.AddRange(New Object() {"1S", "2S", "3S", "GS", "4S", "5S"})
        Me.ShiftSelectComboBox.Location = New System.Drawing.Point(123, 79)
        Me.ShiftSelectComboBox.Name = "ShiftSelectComboBox"
        Me.ShiftSelectComboBox.Size = New System.Drawing.Size(226, 21)
        Me.ShiftSelectComboBox.TabIndex = 1
        '
        'Quantitybox
        '
        Me.Quantitybox.Location = New System.Drawing.Point(123, 160)
        Me.Quantitybox.Name = "Quantitybox"
        Me.Quantitybox.Size = New System.Drawing.Size(120, 20)
        Me.Quantitybox.TabIndex = 2
        '
        'SubmitButton
        '
        Me.SubmitButton.BackColor = System.Drawing.Color.PaleTurquoise
        Me.SubmitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SubmitButton.Location = New System.Drawing.Point(123, 186)
        Me.SubmitButton.Name = "SubmitButton"
        Me.SubmitButton.Size = New System.Drawing.Size(75, 23)
        Me.SubmitButton.TabIndex = 3
        Me.SubmitButton.Text = "Submit"
        Me.SubmitButton.UseVisualStyleBackColor = False
        '
        'OperationNameComboBox
        '
        Me.OperationNameComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.OperationNameComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.OperationNameComboBox.DataSource = Me.TblOperatorEfficiencyOfflineStageListBindingSource
        Me.OperationNameComboBox.DisplayMember = "OperationName"
        Me.OperationNameComboBox.FormattingEnabled = True
        Me.OperationNameComboBox.Location = New System.Drawing.Point(123, 133)
        Me.OperationNameComboBox.Name = "OperationNameComboBox"
        Me.OperationNameComboBox.Size = New System.Drawing.Size(226, 21)
        Me.OperationNameComboBox.TabIndex = 5
        Me.OperationNameComboBox.ValueMember = "OperationName"
        '
        'TblOperatorEfficiencyOfflineStageListBindingSource
        '
        Me.TblOperatorEfficiencyOfflineStageListBindingSource.DataMember = "TblOperatorEfficiencyOfflineStageList"
        Me.TblOperatorEfficiencyOfflineStageListBindingSource.DataSource = Me.DataSetOperatorEfficiency1
        '
        'DataSetOperatorEfficiency1
        '
        Me.DataSetOperatorEfficiency1.DataSetName = "ew"
        Me.DataSetOperatorEfficiency1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(87, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(28, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Shift"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(43, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Product Code"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(31, 136)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(84, 13)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Operation Name"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(69, 162)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 13)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Quantity"
        '
        'TblOperatorEfficiencyMasterListTableAdapter
        '
        Me.TblOperatorEfficiencyMasterListTableAdapter.ClearBeforeFill = True
        '
        'TblOperatorEfficiencyMasterProductsListTableAdapter
        '
        Me.TblOperatorEfficiencyMasterProductsListTableAdapter.ClearBeforeFill = True
        '
        'Panel1
        '
        Me.Panel1.Location = New System.Drawing.Point(427, 64)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(350, 280)
        Me.Panel1.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Turquoise
        Me.Label1.Location = New System.Drawing.Point(526, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 26)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Efficiency"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Microsoft YaHei UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Turquoise
        Me.Label6.Location = New System.Drawing.Point(550, 317)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 26)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "%"
        '
        'TblOperatorEfficiencyOfflineStageListTableAdapter
        '
        Me.TblOperatorEfficiencyOfflineStageListTableAdapter.ClearBeforeFill = True
        '
        'FormOperatorEfficiency
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.OperationNameComboBox)
        Me.Controls.Add(Me.SubmitButton)
        Me.Controls.Add(Me.Quantitybox)
        Me.Controls.Add(Me.ShiftSelectComboBox)
        Me.Controls.Add(Me.ProductCodeComboBox)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormOperatorEfficiency"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Operator Efficiency"
        CType(Me.TblOperatorEfficiencyMasterProductsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetOperatorEfficiency, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblOperatorEfficiencyMasterListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Quantitybox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblOperatorEfficiencyOfflineStageListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetOperatorEfficiency1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ProductCodeComboBox As ComboBox
    Friend WithEvents ShiftSelectComboBox As ComboBox
    Friend WithEvents Quantitybox As NumericUpDown
    Friend WithEvents SubmitButton As Button
    Friend WithEvents OperationNameComboBox As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents DataSetOperatorEfficiency As DataSetOperatorEfficiency
    Friend WithEvents TblOperatorEfficiencyMasterListBindingSource As BindingSource
    Friend WithEvents TblOperatorEfficiencyMasterListTableAdapter As DataSetOperatorEfficiencyTableAdapters.TblOperatorEfficiencyMasterListTableAdapter
    Friend WithEvents TblOperatorEfficiencyMasterProductsListBindingSource As BindingSource
    Friend WithEvents TblOperatorEfficiencyMasterProductsListTableAdapter As DataSetOperatorEfficiencyTableAdapters.TblOperatorEfficiencyMasterProductsListTableAdapter
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents DataSetOperatorEfficiency1 As DataSetOperatorEfficiency
    Friend WithEvents TblOperatorEfficiencyOfflineStageListBindingSource As BindingSource
    Friend WithEvents TblOperatorEfficiencyOfflineStageListTableAdapter As DataSetOperatorEfficiencyTableAdapters.TblOperatorEfficiencyOfflineStageListTableAdapter
End Class
