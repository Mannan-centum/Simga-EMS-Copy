<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPpBom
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPpBom))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.PP_BomBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.PP_BomBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPp = New SigmaEms.DataSetPp()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.PP_BomBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.PP_BomDataGridView = New System.Windows.Forms.DataGridView()
        Me.BomProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BomProductName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PCBAPartNbListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PcbPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SMTLine = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProgrammeRev = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EditedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ApprovedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoadingListApprovedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PP_BomItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_BomItemsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Feeder = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Type = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FeederType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FeedPitch = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BodyMark = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Ploarity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MeasurementUnit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NominalValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PercentageTolerance = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.prdNameLabel = New System.Windows.Forms.Label()
        Me.btnExtractNomVal = New System.Windows.Forms.Button()
        Me.btnClearNomVals = New System.Windows.Forms.Button()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.PcbaPrdsCreatedInMasterDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PcbaPrdsCreatedInMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnApprove = New System.Windows.Forms.Button()
        Me.btnEditBom = New System.Windows.Forms.Button()
        Me.FKPPBomItemsPPBomBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_BomTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_BomTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.PP_BomItemsTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_BomItemsTableAdapter()
        Me.PCBAPartNbListTableAdapter = New SigmaEms.DataSetPpTableAdapters.PCBAPartNbListTableAdapter()
        Me.PcbaPrdsCreatedInMasterTableAdapter = New SigmaEms.DataSetPpTableAdapters.PcbaPrdsCreatedInMasterTableAdapter()
        Me.UploadListLine1 = New System.Windows.Forms.Button()
        Me.UploadListLine2 = New System.Windows.Forms.Button()
        Me.UploadListLine3 = New System.Windows.Forms.Button()
        CType(Me.PP_BomBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PP_BomBindingNavigator.SuspendLayout()
        CType(Me.PP_BomBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_BomDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PCBAPartNbListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_BomItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_BomItemsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PcbaPrdsCreatedInMasterDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PcbaPrdsCreatedInMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FKPPBomItemsPPBomBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PP_BomBindingNavigator
        '
        Me.PP_BomBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.PP_BomBindingNavigator.BindingSource = Me.PP_BomBindingSource
        Me.PP_BomBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.PP_BomBindingNavigator.DeleteItem = Nothing
        Me.PP_BomBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.PP_BomBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.PP_BomBindingNavigatorSaveItem})
        Me.PP_BomBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.PP_BomBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.PP_BomBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.PP_BomBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.PP_BomBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.PP_BomBindingNavigator.Name = "PP_BomBindingNavigator"
        Me.PP_BomBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.PP_BomBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.PP_BomBindingNavigator.Size = New System.Drawing.Size(1854, 38)
        Me.PP_BomBindingNavigator.TabIndex = 0
        Me.PP_BomBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(34, 33)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'PP_BomBindingSource
        '
        Me.PP_BomBindingSource.DataMember = "PP_Bom"
        Me.PP_BomBindingSource.DataSource = Me.DataSetPp
        '
        'DataSetPp
        '
        Me.DataSetPp.DataSetName = "DataSetPp"
        Me.DataSetPp.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(54, 33)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(34, 33)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(34, 33)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 38)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 31)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 38)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(34, 33)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(34, 33)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 38)
        '
        'PP_BomBindingNavigatorSaveItem
        '
        Me.PP_BomBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PP_BomBindingNavigatorSaveItem.Image = CType(resources.GetObject("PP_BomBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.PP_BomBindingNavigatorSaveItem.Name = "PP_BomBindingNavigatorSaveItem"
        Me.PP_BomBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 33)
        Me.PP_BomBindingNavigatorSaveItem.Text = "Save Data"
        '
        'PP_BomDataGridView
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PP_BomDataGridView.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.PP_BomDataGridView.AutoGenerateColumns = False
        Me.PP_BomDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PP_BomDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_BomDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.BomProductID, Me.BomProductName, Me.DataGridViewTextBoxColumn3, Me.PcbPartNumber, Me.SMTLine, Me.DataGridViewTextBoxColumn5, Me.ProgrammeRev, Me.EditedBy, Me.ApprovedBy, Me.Remarks, Me.LoadingListApprovedBy})
        Me.PP_BomDataGridView.DataSource = Me.PP_BomBindingSource
        Me.PP_BomDataGridView.Location = New System.Drawing.Point(18, 63)
        Me.PP_BomDataGridView.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PP_BomDataGridView.Name = "PP_BomDataGridView"
        Me.PP_BomDataGridView.RowHeadersWidth = 62
        Me.PP_BomDataGridView.Size = New System.Drawing.Size(1422, 328)
        Me.PP_BomDataGridView.TabIndex = 1
        '
        'BomProductID
        '
        Me.BomProductID.DataPropertyName = "BomProductID"
        Me.BomProductID.HeaderText = "BomProductID"
        Me.BomProductID.MinimumWidth = 8
        Me.BomProductID.Name = "BomProductID"
        Me.BomProductID.ReadOnly = True
        Me.BomProductID.Visible = False
        Me.BomProductID.Width = 150
        '
        'BomProductName
        '
        Me.BomProductName.DataPropertyName = "BomProductName"
        Me.BomProductName.HeaderText = "Product Name"
        Me.BomProductName.MinimumWidth = 8
        Me.BomProductName.Name = "BomProductName"
        Me.BomProductName.Width = 200
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "PcbaPartNumber"
        Me.DataGridViewTextBoxColumn3.DataSource = Me.PCBAPartNbListBindingSource
        Me.DataGridViewTextBoxColumn3.DisplayMember = "ProductCode"
        Me.DataGridViewTextBoxColumn3.HeaderText = "PCBA Part Number"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn3.ValueMember = "ProductCode"
        Me.DataGridViewTextBoxColumn3.Width = 200
        '
        'PCBAPartNbListBindingSource
        '
        Me.PCBAPartNbListBindingSource.DataMember = "PCBAPartNbList"
        Me.PCBAPartNbListBindingSource.DataSource = Me.DataSetPp
        '
        'PcbPartNumber
        '
        Me.PcbPartNumber.DataPropertyName = "PcbPartNumber"
        Me.PcbPartNumber.HeaderText = "PCB Part Number"
        Me.PcbPartNumber.MinimumWidth = 8
        Me.PcbPartNumber.Name = "PcbPartNumber"
        Me.PcbPartNumber.Width = 130
        '
        'SMTLine
        '
        Me.SMTLine.DataPropertyName = "SMTLine"
        Me.SMTLine.HeaderText = "SMTLine"
        Me.SMTLine.Items.AddRange(New Object() {"LINE-1", "LINE-2", "LINE-3", "LINE-3_ASMPT", "LINE-4", "LINE-5"})
        Me.SMTLine.MinimumWidth = 8
        Me.SMTLine.Name = "SMTLine"
        Me.SMTLine.Width = 150
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "RevisionNumber"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Rev No"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Width = 35
        '
        'ProgrammeRev
        '
        Me.ProgrammeRev.DataPropertyName = "ProgrammeRev"
        Me.ProgrammeRev.HeaderText = "Prog. Rev"
        Me.ProgrammeRev.MinimumWidth = 8
        Me.ProgrammeRev.Name = "ProgrammeRev"
        Me.ProgrammeRev.Width = 45
        '
        'EditedBy
        '
        Me.EditedBy.DataPropertyName = "EditedBy"
        Me.EditedBy.HeaderText = "Edited By"
        Me.EditedBy.MinimumWidth = 8
        Me.EditedBy.Name = "EditedBy"
        Me.EditedBy.Width = 80
        '
        'ApprovedBy
        '
        Me.ApprovedBy.DataPropertyName = "ApprovedBy"
        Me.ApprovedBy.HeaderText = "Approved By"
        Me.ApprovedBy.MinimumWidth = 8
        Me.ApprovedBy.Name = "ApprovedBy"
        Me.ApprovedBy.Width = 80
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.MinimumWidth = 8
        Me.Remarks.Name = "Remarks"
        Me.Remarks.Width = 150
        '
        'LoadingListApprovedBy
        '
        Me.LoadingListApprovedBy.DataPropertyName = "LoadingListApprovedBy"
        Me.LoadingListApprovedBy.HeaderText = "Quality Approved By"
        Me.LoadingListApprovedBy.MinimumWidth = 8
        Me.LoadingListApprovedBy.Name = "LoadingListApprovedBy"
        Me.LoadingListApprovedBy.Width = 150
        '
        'PP_BomItemsBindingSource
        '
        Me.PP_BomItemsBindingSource.DataMember = "FK_PP_BomItems_PP_Bom"
        Me.PP_BomItemsBindingSource.DataSource = Me.PP_BomBindingSource
        '
        'PP_BomItemsDataGridView
        '
        Me.PP_BomItemsDataGridView.AutoGenerateColumns = False
        Me.PP_BomItemsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PP_BomItemsDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.PP_BomItemsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_BomItemsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn7, Me.ComponentPartNumber, Me.ComponentDescription, Me.Feeder, Me.Type, Me.FeederType, Me.FeedPitch, Me.BodyMark, Me.Ploarity, Me.DataGridViewTextBoxColumn10, Me.MeasurementUnit, Me.NominalValue, Me.PercentageTolerance, Me.UpdatedBy, Me.UpdatedDate})
        Me.PP_BomItemsDataGridView.DataSource = Me.PP_BomItemsBindingSource
        Me.PP_BomItemsDataGridView.Location = New System.Drawing.Point(18, 445)
        Me.PP_BomItemsDataGridView.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PP_BomItemsDataGridView.Name = "PP_BomItemsDataGridView"
        Me.PP_BomItemsDataGridView.RowHeadersWidth = 62
        Me.PP_BomItemsDataGridView.Size = New System.Drawing.Size(1818, 449)
        Me.PP_BomItemsDataGridView.TabIndex = 2
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "FeederPosition"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Feeder Position"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Width = 70
        '
        'ComponentPartNumber
        '
        Me.ComponentPartNumber.DataPropertyName = "ComponentPartNumber"
        Me.ComponentPartNumber.HeaderText = "Component Part Number"
        Me.ComponentPartNumber.MinimumWidth = 8
        Me.ComponentPartNumber.Name = "ComponentPartNumber"
        Me.ComponentPartNumber.Width = 140
        '
        'ComponentDescription
        '
        Me.ComponentDescription.DataPropertyName = "ComponentDescription"
        Me.ComponentDescription.HeaderText = "Component Description"
        Me.ComponentDescription.MinimumWidth = 8
        Me.ComponentDescription.Name = "ComponentDescription"
        Me.ComponentDescription.Width = 300
        '
        'Feeder
        '
        Me.Feeder.DataPropertyName = "Feeder"
        Me.Feeder.HeaderText = "Feeder"
        Me.Feeder.MinimumWidth = 8
        Me.Feeder.Name = "Feeder"
        Me.Feeder.Width = 150
        '
        'Type
        '
        Me.Type.DataPropertyName = "Type"
        Me.Type.HeaderText = "Type"
        Me.Type.MinimumWidth = 8
        Me.Type.Name = "Type"
        Me.Type.Width = 150
        '
        'FeederType
        '
        Me.FeederType.DataPropertyName = "FeederType"
        Me.FeederType.HeaderText = "Width"
        Me.FeederType.MinimumWidth = 8
        Me.FeederType.Name = "FeederType"
        Me.FeederType.Width = 70
        '
        'FeedPitch
        '
        Me.FeedPitch.DataPropertyName = "FeedPitch"
        Me.FeedPitch.HeaderText = "Feed Pitch"
        Me.FeedPitch.MinimumWidth = 8
        Me.FeedPitch.Name = "FeedPitch"
        Me.FeedPitch.Width = 150
        '
        'BodyMark
        '
        Me.BodyMark.DataPropertyName = "BodyMark"
        Me.BodyMark.HeaderText = "Body Mark"
        Me.BodyMark.MinimumWidth = 8
        Me.BodyMark.Name = "BodyMark"
        Me.BodyMark.Width = 150
        '
        'Ploarity
        '
        Me.Ploarity.DataPropertyName = "Ploarity"
        Me.Ploarity.HeaderText = "Ploarity"
        Me.Ploarity.MinimumWidth = 8
        Me.Ploarity.Name = "Ploarity"
        Me.Ploarity.Width = 150
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "QtyPerBoard"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn10.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn10.HeaderText = "Qty Per Board"
        Me.DataGridViewTextBoxColumn10.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.Width = 70
        '
        'MeasurementUnit
        '
        Me.MeasurementUnit.DataPropertyName = "MeasurementUnit"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.MeasurementUnit.DefaultCellStyle = DataGridViewCellStyle4
        Me.MeasurementUnit.HeaderText = "Measurement Unit"
        Me.MeasurementUnit.MinimumWidth = 8
        Me.MeasurementUnit.Name = "MeasurementUnit"
        Me.MeasurementUnit.Width = 80
        '
        'NominalValue
        '
        Me.NominalValue.DataPropertyName = "NominalValue"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.NominalValue.DefaultCellStyle = DataGridViewCellStyle5
        Me.NominalValue.HeaderText = "Nominal Value"
        Me.NominalValue.MinimumWidth = 8
        Me.NominalValue.Name = "NominalValue"
        Me.NominalValue.Width = 70
        '
        'PercentageTolerance
        '
        Me.PercentageTolerance.DataPropertyName = "PercentageTolerance"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.PercentageTolerance.DefaultCellStyle = DataGridViewCellStyle6
        Me.PercentageTolerance.HeaderText = "Percentage Tolerance"
        Me.PercentageTolerance.MinimumWidth = 8
        Me.PercentageTolerance.Name = "PercentageTolerance"
        Me.PercentageTolerance.Width = 70
        '
        'UpdatedBy
        '
        Me.UpdatedBy.DataPropertyName = "UpdatedBy"
        Me.UpdatedBy.HeaderText = "Updated By"
        Me.UpdatedBy.MinimumWidth = 8
        Me.UpdatedBy.Name = "UpdatedBy"
        Me.UpdatedBy.ReadOnly = True
        Me.UpdatedBy.Width = 70
        '
        'UpdatedDate
        '
        Me.UpdatedDate.DataPropertyName = "UpdatedDate"
        Me.UpdatedDate.HeaderText = "Updated Date"
        Me.UpdatedDate.MinimumWidth = 8
        Me.UpdatedDate.Name = "UpdatedDate"
        Me.UpdatedDate.ReadOnly = True
        Me.UpdatedDate.Width = 130
        '
        'prdNameLabel
        '
        Me.prdNameLabel.AutoSize = True
        Me.prdNameLabel.BackColor = System.Drawing.SystemColors.Info
        Me.prdNameLabel.ForeColor = System.Drawing.Color.Blue
        Me.prdNameLabel.Location = New System.Drawing.Point(14, 412)
        Me.prdNameLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.prdNameLabel.Name = "prdNameLabel"
        Me.prdNameLabel.Size = New System.Drawing.Size(89, 20)
        Me.prdNameLabel.TabIndex = 3
        Me.prdNameLabel.Text = "BOM Items"
        '
        'btnExtractNomVal
        '
        Me.btnExtractNomVal.Location = New System.Drawing.Point(1622, 400)
        Me.btnExtractNomVal.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnExtractNomVal.Name = "btnExtractNomVal"
        Me.btnExtractNomVal.Size = New System.Drawing.Size(201, 35)
        Me.btnExtractNomVal.TabIndex = 4
        Me.btnExtractNomVal.Text = "&Extract Nominal Values"
        Me.btnExtractNomVal.UseVisualStyleBackColor = True
        '
        'btnClearNomVals
        '
        Me.btnClearNomVals.Location = New System.Drawing.Point(1396, 400)
        Me.btnClearNomVals.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnClearNomVals.Name = "btnClearNomVals"
        Me.btnClearNomVals.Size = New System.Drawing.Size(201, 35)
        Me.btnClearNomVals.TabIndex = 5
        Me.btnClearNomVals.Text = "&Clear Nominal Values"
        Me.btnClearNomVals.UseVisualStyleBackColor = True
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(477, 8)
        Me.txtFilter.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(332, 26)
        Me.txtFilter.TabIndex = 46
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(820, 12)
        Me.filterLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(44, 20)
        Me.filterLabel.TabIndex = 45
        Me.filterLabel.Text = "Filter"
        '
        'PcbaPrdsCreatedInMasterDataGridView
        '
        Me.PcbaPrdsCreatedInMasterDataGridView.AllowUserToAddRows = False
        Me.PcbaPrdsCreatedInMasterDataGridView.AllowUserToDeleteRows = False
        Me.PcbaPrdsCreatedInMasterDataGridView.AutoGenerateColumns = False
        Me.PcbaPrdsCreatedInMasterDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PcbaPrdsCreatedInMasterDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1})
        Me.PcbaPrdsCreatedInMasterDataGridView.DataSource = Me.PcbaPrdsCreatedInMasterBindingSource
        Me.PcbaPrdsCreatedInMasterDataGridView.Location = New System.Drawing.Point(1449, 63)
        Me.PcbaPrdsCreatedInMasterDataGridView.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PcbaPrdsCreatedInMasterDataGridView.Name = "PcbaPrdsCreatedInMasterDataGridView"
        Me.PcbaPrdsCreatedInMasterDataGridView.ReadOnly = True
        Me.PcbaPrdsCreatedInMasterDataGridView.RowHeadersWidth = 62
        Me.PcbaPrdsCreatedInMasterDataGridView.Size = New System.Drawing.Size(387, 328)
        Me.PcbaPrdsCreatedInMasterDataGridView.TabIndex = 46
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "Prd"
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.DataGridViewTextBoxColumn1.DefaultCellStyle = DataGridViewCellStyle7
        Me.DataGridViewTextBoxColumn1.HeaderText = "Products Created In Master"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 220
        '
        'PcbaPrdsCreatedInMasterBindingSource
        '
        Me.PcbaPrdsCreatedInMasterBindingSource.DataMember = "PcbaPrdsCreatedInMaster"
        Me.PcbaPrdsCreatedInMasterBindingSource.DataSource = Me.DataSetPp
        '
        'btnApprove
        '
        Me.btnApprove.Location = New System.Drawing.Point(1244, 400)
        Me.btnApprove.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(144, 35)
        Me.btnApprove.TabIndex = 47
        Me.btnApprove.Text = "Approve BOM"
        Me.btnApprove.UseVisualStyleBackColor = True
        '
        'btnEditBom
        '
        Me.btnEditBom.Location = New System.Drawing.Point(1084, 400)
        Me.btnEditBom.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnEditBom.Name = "btnEditBom"
        Me.btnEditBom.Size = New System.Drawing.Size(150, 35)
        Me.btnEditBom.TabIndex = 48
        Me.btnEditBom.Text = "Edit BOM"
        Me.btnEditBom.UseVisualStyleBackColor = True
        '
        'FKPPBomItemsPPBomBindingSource
        '
        Me.FKPPBomItemsPPBomBindingSource.DataMember = "FK_PP_BomItems_PP_Bom"
        Me.FKPPBomItemsPPBomBindingSource.DataSource = Me.PP_BomBindingSource
        '
        'PP_BomTableAdapter
        '
        Me.PP_BomTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.PP_BomItemsTableAdapter = Me.PP_BomItemsTableAdapter
        Me.TableAdapterManager.PP_BomTableAdapter = Me.PP_BomTableAdapter
        Me.TableAdapterManager.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PP_Run_MSL_TrackingTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunItems_AdvanceTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkNewSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkNewTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PP_BomItemsTableAdapter
        '
        Me.PP_BomItemsTableAdapter.ClearBeforeFill = True
        '
        'PCBAPartNbListTableAdapter
        '
        Me.PCBAPartNbListTableAdapter.ClearBeforeFill = True
        '
        'PcbaPrdsCreatedInMasterTableAdapter
        '
        Me.PcbaPrdsCreatedInMasterTableAdapter.ClearBeforeFill = True
        '
        'UploadListLine1
        '
        Me.UploadListLine1.Location = New System.Drawing.Point(502, 400)
        Me.UploadListLine1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.UploadListLine1.Name = "UploadListLine1"
        Me.UploadListLine1.Size = New System.Drawing.Size(170, 35)
        Me.UploadListLine1.TabIndex = 50
        Me.UploadListLine1.Text = "Upload List Line-1"
        Me.UploadListLine1.UseVisualStyleBackColor = True
        '
        'UploadListLine2
        '
        Me.UploadListLine2.Location = New System.Drawing.Point(681, 400)
        Me.UploadListLine2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.UploadListLine2.Name = "UploadListLine2"
        Me.UploadListLine2.Size = New System.Drawing.Size(170, 35)
        Me.UploadListLine2.TabIndex = 49
        Me.UploadListLine2.Text = "Upload List Line-2"
        Me.UploadListLine2.UseVisualStyleBackColor = True
        '
        'UploadListLine3
        '
        Me.UploadListLine3.Location = New System.Drawing.Point(860, 400)
        Me.UploadListLine3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.UploadListLine3.Name = "UploadListLine3"
        Me.UploadListLine3.Size = New System.Drawing.Size(170, 35)
        Me.UploadListLine3.TabIndex = 51
        Me.UploadListLine3.Text = "Upload List Line-3"
        Me.UploadListLine3.UseVisualStyleBackColor = True
        '
        'FrmPpBom
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1854, 912)
        Me.Controls.Add(Me.UploadListLine3)
        Me.Controls.Add(Me.UploadListLine2)
        Me.Controls.Add(Me.UploadListLine1)
        Me.Controls.Add(Me.btnEditBom)
        Me.Controls.Add(Me.btnApprove)
        Me.Controls.Add(Me.PcbaPrdsCreatedInMasterDataGridView)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.btnClearNomVals)
        Me.Controls.Add(Me.btnExtractNomVal)
        Me.Controls.Add(Me.prdNameLabel)
        Me.Controls.Add(Me.PP_BomItemsDataGridView)
        Me.Controls.Add(Me.PP_BomDataGridView)
        Me.Controls.Add(Me.PP_BomBindingNavigator)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FrmPpBom"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PCBA BOM"
        CType(Me.PP_BomBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PP_BomBindingNavigator.ResumeLayout(False)
        Me.PP_BomBindingNavigator.PerformLayout()
        CType(Me.PP_BomBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_BomDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PCBAPartNbListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_BomItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_BomItemsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PcbaPrdsCreatedInMasterDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PcbaPrdsCreatedInMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FKPPBomItemsPPBomBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetPp As SigmaEms.DataSetPp
    Friend WithEvents PP_BomBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PP_BomTableAdapter As SigmaEms.DataSetPpTableAdapters.PP_BomTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents PP_BomBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents PP_BomBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents PP_BomDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents PP_BomItemsTableAdapter As SigmaEms.DataSetPpTableAdapters.PP_BomItemsTableAdapter
    Friend WithEvents PP_BomItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PP_BomItemsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents prdNameLabel As System.Windows.Forms.Label
    Friend WithEvents PCBAPartNbListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PCBAPartNbListTableAdapter As SigmaEms.DataSetPpTableAdapters.PCBAPartNbListTableAdapter
    Friend WithEvents btnExtractNomVal As System.Windows.Forms.Button
    Friend WithEvents btnClearNomVals As System.Windows.Forms.Button
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents PcbaPrdsCreatedInMasterBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PcbaPrdsCreatedInMasterTableAdapter As SigmaEms.DataSetPpTableAdapters.PcbaPrdsCreatedInMasterTableAdapter
    Friend WithEvents PcbaPrdsCreatedInMasterDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnApprove As System.Windows.Forms.Button
    Friend WithEvents btnEditBom As System.Windows.Forms.Button
    Friend WithEvents FKPPBomItemsPPBomBindingSource As BindingSource
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents ComponentDescription As DataGridViewTextBoxColumn
    Friend WithEvents Feeder As DataGridViewTextBoxColumn
    Friend WithEvents Type As DataGridViewTextBoxColumn
    Friend WithEvents FeederType As DataGridViewTextBoxColumn
    Friend WithEvents FeedPitch As DataGridViewTextBoxColumn
    Friend WithEvents BodyMark As DataGridViewTextBoxColumn
    Friend WithEvents Ploarity As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents MeasurementUnit As DataGridViewTextBoxColumn
    Friend WithEvents NominalValue As DataGridViewTextBoxColumn
    Friend WithEvents PercentageTolerance As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedBy As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDate As DataGridViewTextBoxColumn
    Friend WithEvents UploadListLine1 As Button
    Friend WithEvents UploadListLine2 As Button
    Friend WithEvents UploadListLine3 As Button
    Friend WithEvents BomProductID As DataGridViewTextBoxColumn
    Friend WithEvents BomProductName As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewComboBoxColumn
    Friend WithEvents PcbPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents SMTLine As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents ProgrammeRev As DataGridViewTextBoxColumn
    Friend WithEvents EditedBy As DataGridViewTextBoxColumn
    Friend WithEvents ApprovedBy As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
    Friend WithEvents LoadingListApprovedBy As DataGridViewTextBoxColumn
End Class
