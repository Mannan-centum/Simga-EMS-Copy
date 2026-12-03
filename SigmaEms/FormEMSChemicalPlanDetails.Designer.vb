<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormEMSChemicalPlanDetails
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.BtnLoad = New System.Windows.Forms.Button()
        Me.BtnBrows = New System.Windows.Forms.Button()
        Me.txtbulkpath = New System.Windows.Forms.TextBox()
        Me.AdvancedDataGridView1 = New Zuby.ADGV.AdvancedDataGridView()
        Me.SigmaEmsDataSet1 = New SigmaEms.SigmaEmsDataSet1()
        Me.EMSChemicalPlanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EMSChemicalPlanTableAdapter = New SigmaEms.SigmaEmsDataSet1TableAdapters.EMSChemicalPlanTableAdapter()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PartNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PlanQtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnitPriceDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PlanMonthDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EMSChemicalPlanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnLoad
        '
        Me.BtnLoad.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnLoad.Location = New System.Drawing.Point(638, 52)
        Me.BtnLoad.Name = "BtnLoad"
        Me.BtnLoad.Size = New System.Drawing.Size(69, 23)
        Me.BtnLoad.TabIndex = 74
        Me.BtnLoad.Text = "Load"
        Me.BtnLoad.UseVisualStyleBackColor = False
        '
        'BtnBrows
        '
        Me.BtnBrows.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnBrows.Location = New System.Drawing.Point(557, 52)
        Me.BtnBrows.Name = "BtnBrows"
        Me.BtnBrows.Size = New System.Drawing.Size(75, 22)
        Me.BtnBrows.TabIndex = 73
        Me.BtnBrows.Text = "Browse"
        Me.BtnBrows.UseVisualStyleBackColor = False
        '
        'txtbulkpath
        '
        Me.txtbulkpath.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.txtbulkpath.Location = New System.Drawing.Point(199, 54)
        Me.txtbulkpath.Name = "txtbulkpath"
        Me.txtbulkpath.ReadOnly = True
        Me.txtbulkpath.Size = New System.Drawing.Size(352, 20)
        Me.txtbulkpath.TabIndex = 72
        '
        'AdvancedDataGridView1
        '
        Me.AdvancedDataGridView1.AutoGenerateColumns = False
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AdvancedDataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.AdvancedDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AdvancedDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.PartNumberDataGridViewTextBoxColumn, Me.DescriptionDataGridViewTextBoxColumn, Me.PlanQtyDataGridViewTextBoxColumn, Me.UnitPriceDataGridViewTextBoxColumn, Me.PlanMonthDataGridViewTextBoxColumn})
        Me.AdvancedDataGridView1.DataSource = Me.EMSChemicalPlanBindingSource
        Me.AdvancedDataGridView1.FilterAndSortEnabled = True
        Me.AdvancedDataGridView1.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.Location = New System.Drawing.Point(12, 92)
        Me.AdvancedDataGridView1.MaxFilterButtonImageHeight = 23
        Me.AdvancedDataGridView1.Name = "AdvancedDataGridView1"
        Me.AdvancedDataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.AdvancedDataGridView1.Size = New System.Drawing.Size(694, 489)
        Me.AdvancedDataGridView1.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.TabIndex = 75
        '
        'SigmaEmsDataSet1
        '
        Me.SigmaEmsDataSet1.DataSetName = "SigmaEmsDataSet1"
        Me.SigmaEmsDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EMSChemicalPlanBindingSource
        '
        Me.EMSChemicalPlanBindingSource.DataMember = "EMSChemicalPlan"
        Me.EMSChemicalPlanBindingSource.DataSource = Me.SigmaEmsDataSet1
        '
        'EMSChemicalPlanTableAdapter
        '
        Me.EMSChemicalPlanTableAdapter.ClearBeforeFill = True
        '
        'IDDataGridViewTextBoxColumn
        '
        Me.IDDataGridViewTextBoxColumn.DataPropertyName = "ID"
        Me.IDDataGridViewTextBoxColumn.HeaderText = "ID"
        Me.IDDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.IDDataGridViewTextBoxColumn.Name = "IDDataGridViewTextBoxColumn"
        Me.IDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.IDDataGridViewTextBoxColumn.Visible = False
        '
        'PartNumberDataGridViewTextBoxColumn
        '
        Me.PartNumberDataGridViewTextBoxColumn.DataPropertyName = "PartNumber"
        Me.PartNumberDataGridViewTextBoxColumn.HeaderText = "Part Number"
        Me.PartNumberDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.PartNumberDataGridViewTextBoxColumn.Name = "PartNumberDataGridViewTextBoxColumn"
        Me.PartNumberDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.PartNumberDataGridViewTextBoxColumn.Width = 150
        '
        'DescriptionDataGridViewTextBoxColumn
        '
        Me.DescriptionDataGridViewTextBoxColumn.DataPropertyName = "Description"
        Me.DescriptionDataGridViewTextBoxColumn.HeaderText = "Description"
        Me.DescriptionDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.DescriptionDataGridViewTextBoxColumn.Name = "DescriptionDataGridViewTextBoxColumn"
        Me.DescriptionDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DescriptionDataGridViewTextBoxColumn.Width = 200
        '
        'PlanQtyDataGridViewTextBoxColumn
        '
        Me.PlanQtyDataGridViewTextBoxColumn.DataPropertyName = "PlanQty"
        Me.PlanQtyDataGridViewTextBoxColumn.HeaderText = "Plan Qty"
        Me.PlanQtyDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.PlanQtyDataGridViewTextBoxColumn.Name = "PlanQtyDataGridViewTextBoxColumn"
        Me.PlanQtyDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'UnitPriceDataGridViewTextBoxColumn
        '
        Me.UnitPriceDataGridViewTextBoxColumn.DataPropertyName = "UnitPrice"
        Me.UnitPriceDataGridViewTextBoxColumn.HeaderText = "Unit Price"
        Me.UnitPriceDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.UnitPriceDataGridViewTextBoxColumn.Name = "UnitPriceDataGridViewTextBoxColumn"
        Me.UnitPriceDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'PlanMonthDataGridViewTextBoxColumn
        '
        Me.PlanMonthDataGridViewTextBoxColumn.DataPropertyName = "PlanMonth"
        Me.PlanMonthDataGridViewTextBoxColumn.HeaderText = "Plan Month"
        Me.PlanMonthDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.PlanMonthDataGridViewTextBoxColumn.Name = "PlanMonthDataGridViewTextBoxColumn"
        Me.PlanMonthDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'FormEMSChemicalPlanDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(736, 593)
        Me.Controls.Add(Me.AdvancedDataGridView1)
        Me.Controls.Add(Me.BtnLoad)
        Me.Controls.Add(Me.BtnBrows)
        Me.Controls.Add(Me.txtbulkpath)
        Me.Name = "FormEMSChemicalPlanDetails"
        Me.Text = "EMS Chemical Plan Details"
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EMSChemicalPlanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnLoad As Button
    Friend WithEvents BtnBrows As Button
    Friend WithEvents txtbulkpath As TextBox
    Friend WithEvents AdvancedDataGridView1 As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents SigmaEmsDataSet1 As SigmaEmsDataSet1
    Friend WithEvents EMSChemicalPlanBindingSource As BindingSource
    Friend WithEvents EMSChemicalPlanTableAdapter As SigmaEmsDataSet1TableAdapters.EMSChemicalPlanTableAdapter
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PartNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PlanQtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UnitPriceDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PlanMonthDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
