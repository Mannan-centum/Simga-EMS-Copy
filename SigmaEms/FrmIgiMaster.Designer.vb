<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIgiMaster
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIgiMaster))
        Me.IGI_ParametersBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.IGI_ParametersBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.IGI_ParametersDataGridView = New System.Windows.Forms.DataGridView()
        Me.IGI_Parameters_ProjectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.IGI_Parameters_ProjectsDataGridView = New System.Windows.Forms.DataGridView()
        Me.txtInspParameter = New System.Windows.Forms.TextBox()
        Me.IGI_ParametersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetQa = New SigmaEms.DataSetQa()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.IGIItemCategoriesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.IgiInspectionParameter = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IGI_ParametersTableAdapter = New SigmaEms.DataSetQaTableAdapters.IGI_ParametersTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetQaTableAdapters.TableAdapterManager()
        Me.IGI_Parameters_ProjectsTableAdapter = New SigmaEms.DataSetQaTableAdapters.IGI_Parameters_ProjectsTableAdapter()
        Me.IGI_ItemCategoriesListTableAdapter = New SigmaEms.DataSetQaTableAdapters.IGI_ItemCategoriesListTableAdapter()
        Me.ProjectListForIgiMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectListForIgiMasterTableAdapter = New SigmaEms.DataSetQaTableAdapters.ProjectListForIgiMasterTableAdapter()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        CType(Me.IGI_ParametersBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.IGI_ParametersBindingNavigator.SuspendLayout()
        CType(Me.IGI_ParametersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.IGI_Parameters_ProjectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.IGI_Parameters_ProjectsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.IGI_ParametersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.IGIItemCategoriesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectListForIgiMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IGI_ParametersBindingNavigator
        '
        Me.IGI_ParametersBindingNavigator.AddNewItem = Nothing
        Me.IGI_ParametersBindingNavigator.BindingSource = Me.IGI_ParametersBindingSource
        Me.IGI_ParametersBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.IGI_ParametersBindingNavigator.DeleteItem = Nothing
        Me.IGI_ParametersBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.IGI_ParametersBindingNavigatorSaveItem})
        Me.IGI_ParametersBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.IGI_ParametersBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.IGI_ParametersBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.IGI_ParametersBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.IGI_ParametersBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.IGI_ParametersBindingNavigator.Name = "IGI_ParametersBindingNavigator"
        Me.IGI_ParametersBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.IGI_ParametersBindingNavigator.Size = New System.Drawing.Size(1059, 25)
        Me.IGI_ParametersBindingNavigator.TabIndex = 0
        Me.IGI_ParametersBindingNavigator.Text = "BindingNavigator1"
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
        'IGI_ParametersBindingNavigatorSaveItem
        '
        Me.IGI_ParametersBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.IGI_ParametersBindingNavigatorSaveItem.Image = CType(resources.GetObject("IGI_ParametersBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.IGI_ParametersBindingNavigatorSaveItem.Name = "IGI_ParametersBindingNavigatorSaveItem"
        Me.IGI_ParametersBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.IGI_ParametersBindingNavigatorSaveItem.Text = "Save Data"
        '
        'IGI_ParametersDataGridView
        '
        Me.IGI_ParametersDataGridView.AutoGenerateColumns = False
        Me.IGI_ParametersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.IGI_ParametersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.IgiInspectionParameter})
        Me.IGI_ParametersDataGridView.DataSource = Me.IGI_ParametersBindingSource
        Me.IGI_ParametersDataGridView.Location = New System.Drawing.Point(12, 38)
        Me.IGI_ParametersDataGridView.Name = "IGI_ParametersDataGridView"
        Me.IGI_ParametersDataGridView.Size = New System.Drawing.Size(662, 506)
        Me.IGI_ParametersDataGridView.TabIndex = 1
        '
        'IGI_Parameters_ProjectsBindingSource
        '
        Me.IGI_Parameters_ProjectsBindingSource.DataMember = "FK_IGI_Parameters_Projects_IGI_Parameters"
        Me.IGI_Parameters_ProjectsBindingSource.DataSource = Me.IGI_ParametersBindingSource
        '
        'IGI_Parameters_ProjectsDataGridView
        '
        Me.IGI_Parameters_ProjectsDataGridView.AutoGenerateColumns = False
        Me.IGI_Parameters_ProjectsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.IGI_Parameters_ProjectsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6})
        Me.IGI_Parameters_ProjectsDataGridView.DataSource = Me.IGI_Parameters_ProjectsBindingSource
        Me.IGI_Parameters_ProjectsDataGridView.Location = New System.Drawing.Point(680, 124)
        Me.IGI_Parameters_ProjectsDataGridView.Name = "IGI_Parameters_ProjectsDataGridView"
        Me.IGI_Parameters_ProjectsDataGridView.Size = New System.Drawing.Size(367, 420)
        Me.IGI_Parameters_ProjectsDataGridView.TabIndex = 2
        '
        'txtInspParameter
        '
        Me.txtInspParameter.ForeColor = System.Drawing.Color.Red
        Me.txtInspParameter.Location = New System.Drawing.Point(680, 38)
        Me.txtInspParameter.Multiline = True
        Me.txtInspParameter.Name = "txtInspParameter"
        Me.txtInspParameter.ReadOnly = True
        Me.txtInspParameter.Size = New System.Drawing.Size(367, 80)
        Me.txtInspParameter.TabIndex = 3
        '
        'IGI_ParametersBindingSource
        '
        Me.IGI_ParametersBindingSource.DataMember = "IGI_Parameters"
        Me.IGI_ParametersBindingSource.DataSource = Me.DataSetQa
        '
        'DataSetQa
        '
        Me.DataSetQa.DataSetName = "DataSetQa"
        Me.DataSetQa.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "IgiItemCategory"
        Me.DataGridViewTextBoxColumn2.DataSource = Me.IGIItemCategoriesListBindingSource
        Me.DataGridViewTextBoxColumn2.DisplayMember = "IGI_ItemCategories"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Item Category"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn2.ValueMember = "IGI_ItemCategories"
        Me.DataGridViewTextBoxColumn2.Width = 200
        '
        'IGIItemCategoriesListBindingSource
        '
        Me.IGIItemCategoriesListBindingSource.DataMember = "IGI_ItemCategoriesList"
        Me.IGIItemCategoriesListBindingSource.DataSource = Me.DataSetQa
        '
        'IgiInspectionParameter
        '
        Me.IgiInspectionParameter.DataPropertyName = "IgiInspectionParameter"
        Me.IgiInspectionParameter.HeaderText = "Inspection Parameter"
        Me.IgiInspectionParameter.Name = "IgiInspectionParameter"
        Me.IgiInspectionParameter.Width = 400
        '
        'IGI_ParametersTableAdapter
        '
        Me.IGI_ParametersTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.IGI_ItemCategoriesListTableAdapter = Nothing
        Me.TableAdapterManager.IGI_Parameters_ProjectsTableAdapter = Me.IGI_Parameters_ProjectsTableAdapter
        Me.TableAdapterManager.IGI_ParametersTableAdapter = Me.IGI_ParametersTableAdapter
        Me.TableAdapterManager.LotInspectionSerialNbDefectsTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionTableAdapter = Nothing
        Me.TableAdapterManager.ProjectListForIgiMasterTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetQaTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'IGI_Parameters_ProjectsTableAdapter
        '
        Me.IGI_Parameters_ProjectsTableAdapter.ClearBeforeFill = True
        '
        'IGI_ItemCategoriesListTableAdapter
        '
        Me.IGI_ItemCategoriesListTableAdapter.ClearBeforeFill = True
        '
        'ProjectListForIgiMasterBindingSource
        '
        Me.ProjectListForIgiMasterBindingSource.DataMember = "ProjectListForIgiMaster"
        Me.ProjectListForIgiMasterBindingSource.DataSource = Me.DataSetQa
        '
        'ProjectListForIgiMasterTableAdapter
        '
        Me.ProjectListForIgiMasterTableAdapter.ClearBeforeFill = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "ApplicableProject"
        Me.DataGridViewTextBoxColumn5.DataSource = Me.ProjectListForIgiMasterBindingSource
        Me.DataGridViewTextBoxColumn5.DisplayMember = "ProjectNames"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Applicable Project"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn5.ValueMember = "ProjectNames"
        Me.DataGridViewTextBoxColumn5.Width = 150
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ApplicableForFaOrProduction"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Applicable for FA or Production"
        Me.DataGridViewTextBoxColumn6.Items.AddRange(New Object() {"FA", "Production", "FA & Production"})
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn6.Width = 150
        '
        'FrmIgiMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1059, 556)
        Me.Controls.Add(Me.txtInspParameter)
        Me.Controls.Add(Me.IGI_Parameters_ProjectsDataGridView)
        Me.Controls.Add(Me.IGI_ParametersDataGridView)
        Me.Controls.Add(Me.IGI_ParametersBindingNavigator)
        Me.Name = "FrmIgiMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "IGI Master"
        CType(Me.IGI_ParametersBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.IGI_ParametersBindingNavigator.ResumeLayout(False)
        Me.IGI_ParametersBindingNavigator.PerformLayout()
        CType(Me.IGI_ParametersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.IGI_Parameters_ProjectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.IGI_Parameters_ProjectsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.IGI_ParametersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.IGIItemCategoriesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectListForIgiMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetQa As SigmaEms.DataSetQa
    Friend WithEvents IGI_ParametersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents IGI_ParametersTableAdapter As SigmaEms.DataSetQaTableAdapters.IGI_ParametersTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetQaTableAdapters.TableAdapterManager
    Friend WithEvents IGI_ParametersBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents IGI_ParametersBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents IGI_ParametersDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents IGI_Parameters_ProjectsTableAdapter As SigmaEms.DataSetQaTableAdapters.IGI_Parameters_ProjectsTableAdapter
    Friend WithEvents IGI_Parameters_ProjectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents IGI_Parameters_ProjectsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents IGIItemCategoriesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents IGI_ItemCategoriesListTableAdapter As SigmaEms.DataSetQaTableAdapters.IGI_ItemCategoriesListTableAdapter
    Friend WithEvents txtInspParameter As TextBox
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewComboBoxColumn
    Friend WithEvents IgiInspectionParameter As DataGridViewTextBoxColumn
    Friend WithEvents ProjectListForIgiMasterBindingSource As BindingSource
    Friend WithEvents ProjectListForIgiMasterTableAdapter As DataSetQaTableAdapters.ProjectListForIgiMasterTableAdapter
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewComboBoxColumn
End Class
