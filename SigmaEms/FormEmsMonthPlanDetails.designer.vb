<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormEmsMonthPlanDetails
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormEmsMonthPlanDetails))
        Me.Dgvmonthplandetails = New Zuby.ADGV.AdvancedDataGridView()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PartNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PlanQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnitPrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PlannedMonthYearDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedbyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyOrdered = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EMSPackPlanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsDataSet1 = New SigmaEms.SigmaEmsDataSet1()
        Me.BtnLoad = New System.Windows.Forms.Button()
        Me.BtnBrows = New System.Windows.Forms.Button()
        Me.txtbulkpath = New System.Windows.Forms.TextBox()
        Me.BindingNavigator1 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ProductsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.EMSPackPlanTableAdapter = New SigmaEms.SigmaEmsDataSet1TableAdapters.EMSPackPlanTableAdapter()
        CType(Me.Dgvmonthplandetails, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EMSPackPlanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Dgvmonthplandetails
        '
        Me.Dgvmonthplandetails.AutoGenerateColumns = False
        Me.Dgvmonthplandetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dgvmonthplandetails.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.PartNumberDataGridViewTextBoxColumn, Me.DescriptionDataGridViewTextBoxColumn, Me.PlanQty, Me.UnitPrice, Me.PlannedMonthYearDataGridViewTextBoxColumn, Me.UpdatedbyDataGridViewTextBoxColumn, Me.QtyOrdered})
        Me.Dgvmonthplandetails.DataSource = Me.EMSPackPlanBindingSource
        Me.Dgvmonthplandetails.FilterAndSortEnabled = True
        Me.Dgvmonthplandetails.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.Dgvmonthplandetails.Location = New System.Drawing.Point(15, 89)
        Me.Dgvmonthplandetails.MaxFilterButtonImageHeight = 23
        Me.Dgvmonthplandetails.Name = "Dgvmonthplandetails"
        Me.Dgvmonthplandetails.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Dgvmonthplandetails.Size = New System.Drawing.Size(745, 461)
        Me.Dgvmonthplandetails.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.Dgvmonthplandetails.TabIndex = 0
        '
        'IDDataGridViewTextBoxColumn
        '
        Me.IDDataGridViewTextBoxColumn.DataPropertyName = "ID"
        Me.IDDataGridViewTextBoxColumn.HeaderText = "ID"
        Me.IDDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.IDDataGridViewTextBoxColumn.Name = "IDDataGridViewTextBoxColumn"
        Me.IDDataGridViewTextBoxColumn.ReadOnly = True
        Me.IDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.IDDataGridViewTextBoxColumn.Visible = False
        '
        'PartNumberDataGridViewTextBoxColumn
        '
        Me.PartNumberDataGridViewTextBoxColumn.DataPropertyName = "PartNumber"
        Me.PartNumberDataGridViewTextBoxColumn.HeaderText = "PartNumber"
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
        '
        'PlanQty
        '
        Me.PlanQty.DataPropertyName = "PlanQty"
        Me.PlanQty.HeaderText = "PlanQty"
        Me.PlanQty.MinimumWidth = 24
        Me.PlanQty.Name = "PlanQty"
        Me.PlanQty.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'UnitPrice
        '
        Me.UnitPrice.DataPropertyName = "UnitPrice"
        Me.UnitPrice.HeaderText = "UnitPrice"
        Me.UnitPrice.MinimumWidth = 24
        Me.UnitPrice.Name = "UnitPrice"
        Me.UnitPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'PlannedMonthYearDataGridViewTextBoxColumn
        '
        Me.PlannedMonthYearDataGridViewTextBoxColumn.DataPropertyName = "PlannedMonthYear"
        Me.PlannedMonthYearDataGridViewTextBoxColumn.HeaderText = "Planned Month Year"
        Me.PlannedMonthYearDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.PlannedMonthYearDataGridViewTextBoxColumn.Name = "PlannedMonthYearDataGridViewTextBoxColumn"
        Me.PlannedMonthYearDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.PlannedMonthYearDataGridViewTextBoxColumn.Width = 150
        '
        'UpdatedbyDataGridViewTextBoxColumn
        '
        Me.UpdatedbyDataGridViewTextBoxColumn.DataPropertyName = "Updatedby"
        Me.UpdatedbyDataGridViewTextBoxColumn.HeaderText = "Updated By"
        Me.UpdatedbyDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.UpdatedbyDataGridViewTextBoxColumn.Name = "UpdatedbyDataGridViewTextBoxColumn"
        Me.UpdatedbyDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.UpdatedbyDataGridViewTextBoxColumn.Visible = False
        '
        'QtyOrdered
        '
        Me.QtyOrdered.DataPropertyName = "QtyOrdered"
        Me.QtyOrdered.HeaderText = "QtyOrdered"
        Me.QtyOrdered.MinimumWidth = 24
        Me.QtyOrdered.Name = "QtyOrdered"
        Me.QtyOrdered.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'EMSPackPlanBindingSource
        '
        Me.EMSPackPlanBindingSource.DataMember = "EMSPackPlan"
        Me.EMSPackPlanBindingSource.DataSource = Me.SigmaEmsDataSet1
        '
        'SigmaEmsDataSet1
        '
        Me.SigmaEmsDataSet1.DataSetName = "SigmaEmsDataSet1"
        Me.SigmaEmsDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BtnLoad
        '
        Me.BtnLoad.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnLoad.Location = New System.Drawing.Point(659, 47)
        Me.BtnLoad.Name = "BtnLoad"
        Me.BtnLoad.Size = New System.Drawing.Size(69, 23)
        Me.BtnLoad.TabIndex = 71
        Me.BtnLoad.Text = "Load"
        Me.BtnLoad.UseVisualStyleBackColor = False
        '
        'BtnBrows
        '
        Me.BtnBrows.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnBrows.Location = New System.Drawing.Point(578, 47)
        Me.BtnBrows.Name = "BtnBrows"
        Me.BtnBrows.Size = New System.Drawing.Size(75, 22)
        Me.BtnBrows.TabIndex = 70
        Me.BtnBrows.Text = "Browse"
        Me.BtnBrows.UseVisualStyleBackColor = False
        '
        'txtbulkpath
        '
        Me.txtbulkpath.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.txtbulkpath.Location = New System.Drawing.Point(244, 49)
        Me.txtbulkpath.Name = "txtbulkpath"
        Me.txtbulkpath.ReadOnly = True
        Me.txtbulkpath.Size = New System.Drawing.Size(328, 20)
        Me.txtbulkpath.TabIndex = 69
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Nothing
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.ProductsBindingNavigatorSaveItem})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 0)
        Me.BindingNavigator1.MoveFirstItem = Nothing
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Nothing
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(776, 25)
        Me.BindingNavigator1.TabIndex = 72
        Me.BindingNavigator1.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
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
        'ProductsBindingNavigatorSaveItem
        '
        Me.ProductsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ProductsBindingNavigatorSaveItem.Image = CType(resources.GetObject("ProductsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ProductsBindingNavigatorSaveItem.Name = "ProductsBindingNavigatorSaveItem"
        Me.ProductsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.ProductsBindingNavigatorSaveItem.Text = "Save Data"
        '
        'EMSPackPlanTableAdapter
        '
        Me.EMSPackPlanTableAdapter.ClearBeforeFill = True
        '
        'FormEmsMonthPlanDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.MenuBar
        Me.ClientSize = New System.Drawing.Size(776, 569)
        Me.Controls.Add(Me.BindingNavigator1)
        Me.Controls.Add(Me.BtnLoad)
        Me.Controls.Add(Me.BtnBrows)
        Me.Controls.Add(Me.txtbulkpath)
        Me.Controls.Add(Me.Dgvmonthplandetails)
        Me.Name = "FormEmsMonthPlanDetails"
        Me.Text = "EMS Month Plan Details"
        CType(Me.Dgvmonthplandetails, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EMSPackPlanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Dgvmonthplandetails As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents SigmaEmsDataSet1 As SigmaEmsDataSet1
    Friend WithEvents EMSPackPlanBindingSource As BindingSource
    Friend WithEvents EMSPackPlanTableAdapter As SigmaEmsDataSet1TableAdapters.EMSPackPlanTableAdapter
    Friend WithEvents BtnLoad As Button
    Friend WithEvents BtnBrows As Button
    Friend WithEvents txtbulkpath As TextBox
    Friend WithEvents PlannedQtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UnitPriceDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BindingNavigator1 As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents ProductsBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PartNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PlanQty As DataGridViewTextBoxColumn
    Friend WithEvents UnitPrice As DataGridViewTextBoxColumn
    Friend WithEvents PlannedMonthYearDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedbyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents QtyOrdered As DataGridViewTextBoxColumn
End Class
