<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProductBom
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
        Dim Label21 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProductBom))
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.ProductBomBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.ProductBomBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ProductBomBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.ProductBomDataGridView = New System.Windows.Forms.DataGridView()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CPNWithPrefix = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNb = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CompDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Package = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CompLocation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BodyMark = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentCategory = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.InsertedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtPrdId = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Backendtrace = New System.Windows.Forms.CheckBox()
        Me.ProductBomTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ProductBomTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Label21 = New System.Windows.Forms.Label()
        CType(Me.ProductBomBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ProductBomBindingNavigator.SuspendLayout()
        CType(Me.ProductBomBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductBomDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label21
        '
        Label21.AutoSize = True
        Label21.Location = New System.Drawing.Point(989, 34)
        Label21.Name = "Label21"
        Label21.Padding = New System.Windows.Forms.Padding(0, 0, 20, 0)
        Label21.Size = New System.Drawing.Size(141, 13)
        Label21.TabIndex = 317
        Label21.Text = "Use New backenTrace:"
        '
        'ProductBomBindingNavigator
        '
        Me.ProductBomBindingNavigator.AddNewItem = Nothing
        Me.ProductBomBindingNavigator.BindingSource = Me.ProductBomBindingSource
        Me.ProductBomBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ProductBomBindingNavigator.DeleteItem = Nothing
        Me.ProductBomBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ProductBomBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ProductBomBindingNavigatorSaveItem})
        Me.ProductBomBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ProductBomBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ProductBomBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ProductBomBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ProductBomBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ProductBomBindingNavigator.Name = "ProductBomBindingNavigator"
        Me.ProductBomBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.ProductBomBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ProductBomBindingNavigator.Size = New System.Drawing.Size(1252, 31)
        Me.ProductBomBindingNavigator.TabIndex = 0
        Me.ProductBomBindingNavigator.Text = "BindingNavigator1"
        '
        'ProductBomBindingSource
        '
        Me.ProductBomBindingSource.DataMember = "ProductBom"
        Me.ProductBomBindingSource.DataSource = Me.DataSetMaster
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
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
        'ProductBomBindingNavigatorSaveItem
        '
        Me.ProductBomBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ProductBomBindingNavigatorSaveItem.Image = CType(resources.GetObject("ProductBomBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ProductBomBindingNavigatorSaveItem.Name = "ProductBomBindingNavigatorSaveItem"
        Me.ProductBomBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.ProductBomBindingNavigatorSaveItem.Text = "Save Data"
        '
        'ProductBomDataGridView
        '
        Me.ProductBomDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProductBomDataGridView.AutoGenerateColumns = False
        Me.ProductBomDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProductBomDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductID, Me.CPNWithPrefix, Me.ComponentPartNb, Me.CompDescription, Me.Package, Me.CompLocation, Me.Quantity, Me.BodyMark, Me.OperationName, Me.ComponentCategory, Me.InsertedBy})
        Me.ProductBomDataGridView.DataSource = Me.ProductBomBindingSource
        Me.ProductBomDataGridView.Location = New System.Drawing.Point(9, 59)
        Me.ProductBomDataGridView.Name = "ProductBomDataGridView"
        Me.ProductBomDataGridView.RowHeadersWidth = 62
        Me.ProductBomDataGridView.Size = New System.Drawing.Size(1213, 523)
        Me.ProductBomDataGridView.TabIndex = 2
        '
        'ProductID
        '
        Me.ProductID.DataPropertyName = "ProductID"
        Me.ProductID.HeaderText = "ProductID"
        Me.ProductID.MinimumWidth = 8
        Me.ProductID.Name = "ProductID"
        Me.ProductID.Visible = False
        Me.ProductID.Width = 150
        '
        'CPNWithPrefix
        '
        Me.CPNWithPrefix.DataPropertyName = "CPNWithPrefix"
        Me.CPNWithPrefix.FillWeight = 130.0!
        Me.CPNWithPrefix.HeaderText = "CPN With Prefix"
        Me.CPNWithPrefix.MinimumWidth = 8
        Me.CPNWithPrefix.Name = "CPNWithPrefix"
        Me.CPNWithPrefix.Width = 143
        '
        'ComponentPartNb
        '
        Me.ComponentPartNb.DataPropertyName = "ComponentPartNb"
        Me.ComponentPartNb.FillWeight = 150.0!
        Me.ComponentPartNb.HeaderText = "Part No."
        Me.ComponentPartNb.MinimumWidth = 8
        Me.ComponentPartNb.Name = "ComponentPartNb"
        Me.ComponentPartNb.Width = 166
        '
        'CompDescription
        '
        Me.CompDescription.DataPropertyName = "CompDescription"
        Me.CompDescription.FillWeight = 300.0!
        Me.CompDescription.HeaderText = "Description"
        Me.CompDescription.MinimumWidth = 8
        Me.CompDescription.Name = "CompDescription"
        Me.CompDescription.Width = 331
        '
        'Package
        '
        Me.Package.DataPropertyName = "Package"
        Me.Package.FillWeight = 150.0!
        Me.Package.HeaderText = "Package"
        Me.Package.MinimumWidth = 8
        Me.Package.Name = "Package"
        Me.Package.Width = 166
        '
        'CompLocation
        '
        Me.CompLocation.DataPropertyName = "CompLocation"
        Me.CompLocation.FillWeight = 270.0!
        Me.CompLocation.HeaderText = "Location"
        Me.CompLocation.MinimumWidth = 8
        Me.CompLocation.Name = "CompLocation"
        Me.CompLocation.Width = 297
        '
        'Quantity
        '
        Me.Quantity.DataPropertyName = "Quantity"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle2
        Me.Quantity.FillWeight = 80.0!
        Me.Quantity.HeaderText = "Quantity"
        Me.Quantity.MinimumWidth = 8
        Me.Quantity.Name = "Quantity"
        Me.Quantity.Width = 89
        '
        'BodyMark
        '
        Me.BodyMark.DataPropertyName = "BodyMark"
        Me.BodyMark.FillWeight = 150.0!
        Me.BodyMark.HeaderText = "Body Mark"
        Me.BodyMark.MinimumWidth = 8
        Me.BodyMark.Name = "BodyMark"
        Me.BodyMark.Width = 165
        '
        'OperationName
        '
        Me.OperationName.DataPropertyName = "OperationName"
        Me.OperationName.FillWeight = 150.0!
        Me.OperationName.HeaderText = "OperationName"
        Me.OperationName.MinimumWidth = 8
        Me.OperationName.Name = "OperationName"
        Me.OperationName.Width = 166
        '
        'ComponentCategory
        '
        Me.ComponentCategory.DataPropertyName = "ComponentCategory"
        Me.ComponentCategory.FillWeight = 70.0!
        Me.ComponentCategory.HeaderText = "Component Category"
        Me.ComponentCategory.Items.AddRange(New Object() {"MT", "MB", "MT & MB", "PCB", "MFD", "Firmware", "SMT & PTH", "Sub Assembly", "NA"})
        Me.ComponentCategory.MinimumWidth = 8
        Me.ComponentCategory.Name = "ComponentCategory"
        Me.ComponentCategory.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ComponentCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ComponentCategory.Width = 77
        '
        'InsertedBy
        '
        Me.InsertedBy.DataPropertyName = "InsertedBy"
        Me.InsertedBy.HeaderText = "InsertedBy"
        Me.InsertedBy.MinimumWidth = 8
        Me.InsertedBy.Name = "InsertedBy"
        Me.InsertedBy.Visible = False
        Me.InsertedBy.Width = 150
        '
        'txtPrdId
        '
        Me.txtPrdId.Location = New System.Drawing.Point(360, 70)
        Me.txtPrdId.Name = "txtPrdId"
        Me.txtPrdId.Size = New System.Drawing.Size(81, 20)
        Me.txtPrdId.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(316, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(663, 39)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = resources.GetString("Label1.Text")
        Me.Label1.UseMnemonic = False
        '
        'Backendtrace
        '
        Me.Backendtrace.Location = New System.Drawing.Point(1115, 34)
        Me.Backendtrace.Name = "Backendtrace"
        Me.Backendtrace.Size = New System.Drawing.Size(15, 13)
        Me.Backendtrace.TabIndex = 318
        Me.Backendtrace.UseVisualStyleBackColor = True
        '
        'ProductBomTableAdapter
        '
        Me.ProductBomTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.FeedersTableAdapter = Nothing
        Me.TableAdapterManager.FGsTableAdapter = Nothing
        Me.TableAdapterManager.FQACheckListMasterTableAdapter = Nothing
        Me.TableAdapterManager.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager.LoginRolesMasterListTableAdapter = Nothing
        Me.TableAdapterManager.MachinesTableAdapter = Nothing
        Me.TableAdapterManager.MasterListTableAdapter = Nothing
        Me.TableAdapterManager.MeasureUnitsForCompMasterTableAdapter = Nothing
        Me.TableAdapterManager.OperationActivityTableAdapter = Nothing
        Me.TableAdapterManager.OperationCycleTimeTableAdapter = Nothing
        Me.TableAdapterManager.OperationMachinesTableAdapter = Nothing
        Me.TableAdapterManager.OperationMasterListTableAdapter = Nothing
        Me.TableAdapterManager.OperationPalletConfigTableAdapter = Nothing
        Me.TableAdapterManager.OperationSICTableAdapter = Nothing
        Me.TableAdapterManager.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherLinkItemsListTableAdapter = Nothing
        Me.TableAdapterManager.ParametersMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProductBomTableAdapter = Me.ProductBomTableAdapter
        Me.TableAdapterManager.ProductDateCodePatternsTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductLabelsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsTableAdapter = Nothing
        Me.TableAdapterManager.ProductTypeListTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsListTableAdapter = Nothing
        Me.TableAdapterManager.SkillLevelsTableAdapter = Nothing
        Me.TableAdapterManager.SkillMatrixProjectListTableAdapter = Nothing
        Me.TableAdapterManager.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager.StagesTableAdapter = Nothing
        Me.TableAdapterManager.Tbl_CTMasterPlanTableAdapter = Nothing
        Me.TableAdapterManager.Tbl_StageLabelVariablesTableAdapter = Nothing
        Me.TableAdapterManager.TblBlockedSerialnosForPreBakeTableAdapter = Nothing
        Me.TableAdapterManager.TblConcessionSerialNumberBlockTableAdapter = Nothing
        Me.TableAdapterManager.TblProductConsumablesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'FrmProductBom
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1252, 599)
        Me.Controls.Add(Me.Backendtrace)
        Me.Controls.Add(Label21)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ProductBomDataGridView)
        Me.Controls.Add(Me.ProductBomBindingNavigator)
        Me.Controls.Add(Me.txtPrdId)
        Me.Name = "FrmProductBom"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Product BOM"
        CType(Me.ProductBomBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ProductBomBindingNavigator.ResumeLayout(False)
        Me.ProductBomBindingNavigator.PerformLayout()
        CType(Me.ProductBomBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductBomDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents ProductBomBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductBomTableAdapter As SigmaEms.DataSetMasterTableAdapters.ProductBomTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents ProductBomBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ProductBomBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents ProductBomDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents txtPrdId As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Backendtrace As CheckBox
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents CPNWithPrefix As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNb As DataGridViewTextBoxColumn
    Friend WithEvents CompDescription As DataGridViewTextBoxColumn
    Friend WithEvents Package As DataGridViewTextBoxColumn
    Friend WithEvents CompLocation As DataGridViewTextBoxColumn
    Friend WithEvents Quantity As DataGridViewTextBoxColumn
    Friend WithEvents BodyMark As DataGridViewTextBoxColumn
    Friend WithEvents OperationName As DataGridViewTextBoxColumn
    Friend WithEvents ComponentCategory As DataGridViewComboBoxColumn
    Friend WithEvents InsertedBy As DataGridViewTextBoxColumn
End Class
