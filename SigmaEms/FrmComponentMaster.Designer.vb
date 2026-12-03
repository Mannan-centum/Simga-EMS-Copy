<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmComponentMaster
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmComponentMaster))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.ComponentMasterBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ComponentMasterBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.ComponentMasterDataGridView = New System.Windows.Forms.DataGridView()
        Me.btnExtractNomVals = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.ButtonExtendShelfLife = New System.Windows.Forms.Button()
        Me.BtnUpload = New System.Windows.Forms.Button()
        Me.BtnBrowse = New System.Windows.Forms.Button()
        Me.TextBoxFilePath = New System.Windows.Forms.TextBox()
        Me.DataGridViewUploadedParts = New System.Windows.Forms.DataGridView()
        Me.Part = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.btnDownloadTemplate = New System.Windows.Forms.Button()
        Me.ComponentMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.MeasureUnitsForCompMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComponentMasterTableAdapter = New SigmaEms.DataSetMasterTableAdapters.ComponentMasterTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.MeasureUnitsForCompMasterTableAdapter = New SigmaEms.DataSetMasterTableAdapters.MeasureUnitsForCompMasterTableAdapter()
        Me.ComponentID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LNPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LNComponentDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BodyMark = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MeasurementUnit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NominalValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PercentageTolerance = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShelfLifeConcessionExpiryDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShelfLifeConcessionApplicableDateCodes = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShelfLifeConcessionNoteNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShelfLifeConcessionUpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShelfLifeConcessionUpdatedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.ComponentMasterBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ComponentMasterBindingNavigator.SuspendLayout()
        CType(Me.ComponentMasterDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridViewUploadedParts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.ComponentMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MeasureUnitsForCompMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ComponentMasterBindingNavigator
        '
        Me.ComponentMasterBindingNavigator.AddNewItem = Nothing
        Me.ComponentMasterBindingNavigator.BindingSource = Me.ComponentMasterBindingSource
        Me.ComponentMasterBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ComponentMasterBindingNavigator.DeleteItem = Nothing
        Me.ComponentMasterBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.ComponentMasterBindingNavigatorSaveItem})
        Me.ComponentMasterBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ComponentMasterBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ComponentMasterBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ComponentMasterBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ComponentMasterBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ComponentMasterBindingNavigator.Name = "ComponentMasterBindingNavigator"
        Me.ComponentMasterBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ComponentMasterBindingNavigator.Size = New System.Drawing.Size(1386, 25)
        Me.ComponentMasterBindingNavigator.TabIndex = 0
        Me.ComponentMasterBindingNavigator.Text = "BindingNavigator1"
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
        'ComponentMasterBindingNavigatorSaveItem
        '
        Me.ComponentMasterBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ComponentMasterBindingNavigatorSaveItem.Image = CType(resources.GetObject("ComponentMasterBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ComponentMasterBindingNavigatorSaveItem.Name = "ComponentMasterBindingNavigatorSaveItem"
        Me.ComponentMasterBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.ComponentMasterBindingNavigatorSaveItem.Text = "Save Data"
        '
        'ComponentMasterDataGridView
        '
        Me.ComponentMasterDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComponentMasterDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ComponentMasterDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.ComponentMasterDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ComponentMasterDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ComponentID, Me.DataGridViewTextBoxColumn2, Me.ComponentDescription, Me.LNPartNumber, Me.LNComponentDescription, Me.BodyMark, Me.MeasurementUnit, Me.NominalValue, Me.PercentageTolerance, Me.UpdatedBy, Me.UpdatedDate, Me.ShelfLifeConcessionExpiryDate, Me.ShelfLifeConcessionApplicableDateCodes, Me.ShelfLifeConcessionNoteNo, Me.ShelfLifeConcessionUpdatedBy, Me.ShelfLifeConcessionUpdatedDate})
        Me.ComponentMasterDataGridView.DataSource = Me.ComponentMasterBindingSource
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ComponentMasterDataGridView.DefaultCellStyle = DataGridViewCellStyle7
        Me.ComponentMasterDataGridView.Location = New System.Drawing.Point(12, 38)
        Me.ComponentMasterDataGridView.MultiSelect = False
        Me.ComponentMasterDataGridView.Name = "ComponentMasterDataGridView"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ComponentMasterDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.ComponentMasterDataGridView.Size = New System.Drawing.Size(1362, 539)
        Me.ComponentMasterDataGridView.TabIndex = 1
        '
        'btnExtractNomVals
        '
        Me.btnExtractNomVals.Location = New System.Drawing.Point(912, 5)
        Me.btnExtractNomVals.Name = "btnExtractNomVals"
        Me.btnExtractNomVals.Size = New System.Drawing.Size(143, 23)
        Me.btnExtractNomVals.TabIndex = 2
        Me.btnExtractNomVals.Text = "Extract Nominal Values"
        Me.btnExtractNomVals.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(308, 5)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 48
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(537, 8)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 47
        Me.filterLabel.Text = "Filter"
        '
        'ButtonExtendShelfLife
        '
        Me.ButtonExtendShelfLife.Location = New System.Drawing.Point(718, 5)
        Me.ButtonExtendShelfLife.Name = "ButtonExtendShelfLife"
        Me.ButtonExtendShelfLife.Size = New System.Drawing.Size(143, 23)
        Me.ButtonExtendShelfLife.TabIndex = 49
        Me.ButtonExtendShelfLife.Text = "Extend Shelf Life"
        Me.ButtonExtendShelfLife.UseVisualStyleBackColor = True
        '
        'BtnUpload
        '
        Me.BtnUpload.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnUpload.Location = New System.Drawing.Point(661, 587)
        Me.BtnUpload.Name = "BtnUpload"
        Me.BtnUpload.Size = New System.Drawing.Size(75, 30)
        Me.BtnUpload.TabIndex = 55
        Me.BtnUpload.Text = "Upload >>"
        Me.BtnUpload.UseVisualStyleBackColor = False
        '
        'BtnBrowse
        '
        Me.BtnBrowse.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.BtnBrowse.Location = New System.Drawing.Point(555, 587)
        Me.BtnBrowse.Name = "BtnBrowse"
        Me.BtnBrowse.Size = New System.Drawing.Size(75, 30)
        Me.BtnBrowse.TabIndex = 54
        Me.BtnBrowse.Text = "Browse"
        Me.BtnBrowse.UseVisualStyleBackColor = False
        '
        'TextBoxFilePath
        '
        Me.TextBoxFilePath.BackColor = System.Drawing.SystemColors.Info
        Me.TextBoxFilePath.Location = New System.Drawing.Point(12, 593)
        Me.TextBoxFilePath.Name = "TextBoxFilePath"
        Me.TextBoxFilePath.ReadOnly = True
        Me.TextBoxFilePath.Size = New System.Drawing.Size(537, 20)
        Me.TextBoxFilePath.TabIndex = 53
        '
        'DataGridViewUploadedParts
        '
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewUploadedParts.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.DataGridViewUploadedParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewUploadedParts.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Part, Me.Status})
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewUploadedParts.DefaultCellStyle = DataGridViewCellStyle10
        Me.DataGridViewUploadedParts.Location = New System.Drawing.Point(1301, 590)
        Me.DataGridViewUploadedParts.Name = "DataGridViewUploadedParts"
        Me.DataGridViewUploadedParts.Size = New System.Drawing.Size(76, 23)
        Me.DataGridViewUploadedParts.TabIndex = 56
        Me.DataGridViewUploadedParts.Visible = False
        '
        'Part
        '
        Me.Part.HeaderText = "CPN"
        Me.Part.Name = "Part"
        Me.Part.Width = 120
        '
        'Status
        '
        Me.Status.HeaderText = "Status"
        Me.Status.Name = "Status"
        Me.Status.Width = 50
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 620)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1386, 22)
        Me.StatusStrip1.TabIndex = 57
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.ForeColor = System.Drawing.Color.RoyalBlue
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(0, 17)
        '
        'btnDownloadTemplate
        '
        Me.btnDownloadTemplate.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.btnDownloadTemplate.Location = New System.Drawing.Point(835, 587)
        Me.btnDownloadTemplate.Name = "btnDownloadTemplate"
        Me.btnDownloadTemplate.Size = New System.Drawing.Size(117, 30)
        Me.btnDownloadTemplate.TabIndex = 58
        Me.btnDownloadTemplate.Text = "Download Template"
        Me.btnDownloadTemplate.UseVisualStyleBackColor = False
        '
        'ComponentMasterBindingSource
        '
        Me.ComponentMasterBindingSource.DataMember = "ComponentMaster"
        Me.ComponentMasterBindingSource.DataSource = Me.DataSetMaster
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MeasureUnitsForCompMasterBindingSource
        '
        Me.MeasureUnitsForCompMasterBindingSource.DataMember = "MeasureUnitsForCompMaster"
        Me.MeasureUnitsForCompMasterBindingSource.DataSource = Me.DataSetMaster
        '
        'ComponentMasterTableAdapter
        '
        Me.ComponentMasterTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Me.ComponentMasterTableAdapter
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
        Me.TableAdapterManager.OperationSICTableAdapter = Nothing
        Me.TableAdapterManager.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherLinkItemsListTableAdapter = Nothing
        Me.TableAdapterManager.ParametersMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProductBomTableAdapter = Nothing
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
        'MeasureUnitsForCompMasterTableAdapter
        '
        Me.MeasureUnitsForCompMasterTableAdapter.ClearBeforeFill = True
        '
        'ComponentID
        '
        Me.ComponentID.DataPropertyName = "ComponentID"
        Me.ComponentID.HeaderText = "ComponentID"
        Me.ComponentID.Name = "ComponentID"
        Me.ComponentID.ReadOnly = True
        Me.ComponentID.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "ComponentPartNumber"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Component Part Number"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 150
        '
        'ComponentDescription
        '
        Me.ComponentDescription.DataPropertyName = "ComponentDescription"
        Me.ComponentDescription.HeaderText = "Component Description"
        Me.ComponentDescription.Name = "ComponentDescription"
        Me.ComponentDescription.ReadOnly = True
        Me.ComponentDescription.Width = 200
        '
        'LNPartNumber
        '
        Me.LNPartNumber.DataPropertyName = "LNPartNumber"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.LNPartNumber.DefaultCellStyle = DataGridViewCellStyle2
        Me.LNPartNumber.HeaderText = "LN Component PartNumber"
        Me.LNPartNumber.Name = "LNPartNumber"
        '
        'LNComponentDescription
        '
        Me.LNComponentDescription.DataPropertyName = "LNComponentDescription"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.LNComponentDescription.DefaultCellStyle = DataGridViewCellStyle3
        Me.LNComponentDescription.HeaderText = "LN Component Description"
        Me.LNComponentDescription.Name = "LNComponentDescription"
        '
        'BodyMark
        '
        Me.BodyMark.DataPropertyName = "BodyMark"
        Me.BodyMark.HeaderText = "Body Mark"
        Me.BodyMark.Name = "BodyMark"
        '
        'MeasurementUnit
        '
        Me.MeasurementUnit.DataPropertyName = "MeasurementUnit"
        Me.MeasurementUnit.HeaderText = "Measurement Unit"
        Me.MeasurementUnit.Name = "MeasurementUnit"
        Me.MeasurementUnit.ReadOnly = True
        Me.MeasurementUnit.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.MeasurementUnit.Width = 70
        '
        'NominalValue
        '
        Me.NominalValue.DataPropertyName = "NominalValue"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.NominalValue.DefaultCellStyle = DataGridViewCellStyle4
        Me.NominalValue.HeaderText = "Nominal Value"
        Me.NominalValue.Name = "NominalValue"
        Me.NominalValue.ReadOnly = True
        Me.NominalValue.Width = 60
        '
        'PercentageTolerance
        '
        Me.PercentageTolerance.DataPropertyName = "PercentageTolerance"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.PercentageTolerance.DefaultCellStyle = DataGridViewCellStyle5
        Me.PercentageTolerance.HeaderText = "Percentage Tolerance"
        Me.PercentageTolerance.Name = "PercentageTolerance"
        Me.PercentageTolerance.ReadOnly = True
        Me.PercentageTolerance.Width = 70
        '
        'UpdatedBy
        '
        Me.UpdatedBy.DataPropertyName = "UpdatedBy"
        Me.UpdatedBy.HeaderText = "Updated By"
        Me.UpdatedBy.Name = "UpdatedBy"
        Me.UpdatedBy.ReadOnly = True
        Me.UpdatedBy.Width = 70
        '
        'UpdatedDate
        '
        Me.UpdatedDate.DataPropertyName = "UpdatedDate"
        Me.UpdatedDate.HeaderText = "Updated Date"
        Me.UpdatedDate.Name = "UpdatedDate"
        Me.UpdatedDate.ReadOnly = True
        '
        'ShelfLifeConcessionExpiryDate
        '
        Me.ShelfLifeConcessionExpiryDate.DataPropertyName = "ShelfLifeConcessionExpiryDate"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle6.Format = "dd-MMM-yyyy"
        Me.ShelfLifeConcessionExpiryDate.DefaultCellStyle = DataGridViewCellStyle6
        Me.ShelfLifeConcessionExpiryDate.HeaderText = "Shelf Life Concession Expiry Date"
        Me.ShelfLifeConcessionExpiryDate.Name = "ShelfLifeConcessionExpiryDate"
        Me.ShelfLifeConcessionExpiryDate.ReadOnly = True
        '
        'ShelfLifeConcessionApplicableDateCodes
        '
        Me.ShelfLifeConcessionApplicableDateCodes.DataPropertyName = "ShelfLifeConcessionApplicableDateCodes"
        Me.ShelfLifeConcessionApplicableDateCodes.HeaderText = "Shelf Life Concession Applicable Date Codes"
        Me.ShelfLifeConcessionApplicableDateCodes.Name = "ShelfLifeConcessionApplicableDateCodes"
        Me.ShelfLifeConcessionApplicableDateCodes.ReadOnly = True
        '
        'ShelfLifeConcessionNoteNo
        '
        Me.ShelfLifeConcessionNoteNo.DataPropertyName = "ShelfLifeConcessionNoteNo"
        Me.ShelfLifeConcessionNoteNo.HeaderText = "Shelf Life Concession Note No."
        Me.ShelfLifeConcessionNoteNo.Name = "ShelfLifeConcessionNoteNo"
        Me.ShelfLifeConcessionNoteNo.ReadOnly = True
        '
        'ShelfLifeConcessionUpdatedBy
        '
        Me.ShelfLifeConcessionUpdatedBy.DataPropertyName = "ShelfLifeConcessionUpdatedBy"
        Me.ShelfLifeConcessionUpdatedBy.HeaderText = "Shelf Life Concession Updated By"
        Me.ShelfLifeConcessionUpdatedBy.Name = "ShelfLifeConcessionUpdatedBy"
        Me.ShelfLifeConcessionUpdatedBy.ReadOnly = True
        '
        'ShelfLifeConcessionUpdatedDate
        '
        Me.ShelfLifeConcessionUpdatedDate.DataPropertyName = "ShelfLifeConcessionUpdatedDate"
        Me.ShelfLifeConcessionUpdatedDate.HeaderText = "Shelf Life Concession Updated Date"
        Me.ShelfLifeConcessionUpdatedDate.Name = "ShelfLifeConcessionUpdatedDate"
        Me.ShelfLifeConcessionUpdatedDate.ReadOnly = True
        '
        'FrmComponentMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1386, 642)
        Me.Controls.Add(Me.btnDownloadTemplate)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.DataGridViewUploadedParts)
        Me.Controls.Add(Me.BtnUpload)
        Me.Controls.Add(Me.BtnBrowse)
        Me.Controls.Add(Me.TextBoxFilePath)
        Me.Controls.Add(Me.ButtonExtendShelfLife)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.btnExtractNomVals)
        Me.Controls.Add(Me.ComponentMasterDataGridView)
        Me.Controls.Add(Me.ComponentMasterBindingNavigator)
        Me.Name = "FrmComponentMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Component Master"
        CType(Me.ComponentMasterBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ComponentMasterBindingNavigator.ResumeLayout(False)
        Me.ComponentMasterBindingNavigator.PerformLayout()
        CType(Me.ComponentMasterDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridViewUploadedParts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.ComponentMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MeasureUnitsForCompMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents ComponentMasterBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ComponentMasterTableAdapter As SigmaEms.DataSetMasterTableAdapters.ComponentMasterTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents ComponentMasterBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ComponentMasterBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents ComponentMasterDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents MeasureUnitsForCompMasterBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MeasureUnitsForCompMasterTableAdapter As SigmaEms.DataSetMasterTableAdapters.MeasureUnitsForCompMasterTableAdapter
    Friend WithEvents btnExtractNomVals As System.Windows.Forms.Button
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents ButtonExtendShelfLife As Button
    Friend WithEvents BtnUpload As Button
    Friend WithEvents BtnBrowse As Button
    Friend WithEvents TextBoxFilePath As TextBox
    Friend WithEvents DataGridViewUploadedParts As DataGridView
    Friend WithEvents Part As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents StatusLabel As ToolStripStatusLabel
    Friend WithEvents btnDownloadTemplate As Button
    Friend WithEvents ComponentID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents ComponentDescription As DataGridViewTextBoxColumn
    Friend WithEvents LNPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents LNComponentDescription As DataGridViewTextBoxColumn
    Friend WithEvents BodyMark As DataGridViewTextBoxColumn
    Friend WithEvents MeasurementUnit As DataGridViewTextBoxColumn
    Friend WithEvents NominalValue As DataGridViewTextBoxColumn
    Friend WithEvents PercentageTolerance As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedBy As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDate As DataGridViewTextBoxColumn
    Friend WithEvents ShelfLifeConcessionExpiryDate As DataGridViewTextBoxColumn
    Friend WithEvents ShelfLifeConcessionApplicableDateCodes As DataGridViewTextBoxColumn
    Friend WithEvents ShelfLifeConcessionNoteNo As DataGridViewTextBoxColumn
    Friend WithEvents ShelfLifeConcessionUpdatedBy As DataGridViewTextBoxColumn
    Friend WithEvents ShelfLifeConcessionUpdatedDate As DataGridViewTextBoxColumn
End Class
