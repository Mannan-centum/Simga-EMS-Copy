<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLotInspection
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLotInspection))
        Me.LotInspectionBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.LotInspectionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetQa = New SigmaEms.DataSetQa()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.LotInspectionBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.LotInspectionDataGridView = New System.Windows.Forms.DataGridView()
        Me.LotID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotInspectionRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotInspectionResult = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.LotInspectedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotInspectedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotInspectionSerialNosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LotInspectionSerialNosDataGridView = New System.Windows.Forms.DataGridView()
        Me.LotSerialNumberID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InspectedSlNbYesNo = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.FreshOrScreened = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastReScreenRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastLotDefectCount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReScreenResult = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.InspectionRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReScreenRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReScreenDoneBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReScreenDoneDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LabelSerialNbInfo = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSlNb = New System.Windows.Forms.TextBox()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        Me.LotInspectionSerialNbDefectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LotInspectionSerialNbDefectsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DefectsListForLotInspectionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LabelDefectInfo = New System.Windows.Forms.Label()
        Me.chkScanInspSlNbs = New System.Windows.Forms.CheckBox()
        Me.DefectHistoryForSlNbDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DefectHistoryForSlNbBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LotInspectionTableAdapter = New SigmaEms.DataSetQaTableAdapters.LotInspectionTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetQaTableAdapters.TableAdapterManager()
        Me.LotInspectionSerialNosTableAdapter = New SigmaEms.DataSetQaTableAdapters.LotInspectionSerialNosTableAdapter()
        Me.DefectsListForLotInspectionTableAdapter = New SigmaEms.DataSetQaTableAdapters.DefectsListForLotInspectionTableAdapter()
        Me.LotInspectionSerialNbDefectsTableAdapter = New SigmaEms.DataSetQaTableAdapters.LotInspectionSerialNbDefectsTableAdapter()
        Me.DefectHistoryForSlNbTableAdapter = New SigmaEms.DataSetQaTableAdapters.DefectHistoryForSlNbTableAdapter()
        Me.BtnClearfilter = New System.Windows.Forms.Button()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.LabelFromDate = New System.Windows.Forms.Label()
        Me.LabelToDate = New System.Windows.Forms.Label()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.BtnFilterDate = New System.Windows.Forms.Button()
        CType(Me.LotInspectionBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LotInspectionBindingNavigator.SuspendLayout()
        CType(Me.LotInspectionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionSerialNosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionSerialNosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionSerialNbDefectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionSerialNbDefectsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DefectsListForLotInspectionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DefectHistoryForSlNbDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DefectHistoryForSlNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LotInspectionBindingNavigator
        '
        Me.LotInspectionBindingNavigator.AddNewItem = Nothing
        Me.LotInspectionBindingNavigator.BindingSource = Me.LotInspectionBindingSource
        Me.LotInspectionBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.LotInspectionBindingNavigator.DeleteItem = Nothing
        Me.LotInspectionBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.LotInspectionBindingNavigatorSaveItem})
        Me.LotInspectionBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.LotInspectionBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.LotInspectionBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.LotInspectionBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.LotInspectionBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.LotInspectionBindingNavigator.Name = "LotInspectionBindingNavigator"
        Me.LotInspectionBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.LotInspectionBindingNavigator.Size = New System.Drawing.Size(1232, 25)
        Me.LotInspectionBindingNavigator.TabIndex = 0
        Me.LotInspectionBindingNavigator.Text = "BindingNavigator1"
        '
        'LotInspectionBindingSource
        '
        Me.LotInspectionBindingSource.DataMember = "LotInspection"
        Me.LotInspectionBindingSource.DataSource = Me.DataSetQa
        '
        'DataSetQa
        '
        Me.DataSetQa.DataSetName = "DataSetQa"
        Me.DataSetQa.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'LotInspectionBindingNavigatorSaveItem
        '
        Me.LotInspectionBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.LotInspectionBindingNavigatorSaveItem.Image = CType(resources.GetObject("LotInspectionBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.LotInspectionBindingNavigatorSaveItem.Name = "LotInspectionBindingNavigatorSaveItem"
        Me.LotInspectionBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.LotInspectionBindingNavigatorSaveItem.Text = "Save Data"
        '
        'LotInspectionDataGridView
        '
        Me.LotInspectionDataGridView.AllowUserToAddRows = False
        Me.LotInspectionDataGridView.AllowUserToDeleteRows = False
        Me.LotInspectionDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LotInspectionDataGridView.AutoGenerateColumns = False
        Me.LotInspectionDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LotInspectionDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LotID, Me.LotNumber, Me.LotType, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.LotInspectionRemarks, Me.LotInspectionResult, Me.LotInspectedBy, Me.LotInspectedDate})
        Me.LotInspectionDataGridView.DataSource = Me.LotInspectionBindingSource
        Me.LotInspectionDataGridView.Location = New System.Drawing.Point(12, 41)
        Me.LotInspectionDataGridView.Name = "LotInspectionDataGridView"
        Me.LotInspectionDataGridView.Size = New System.Drawing.Size(1208, 194)
        Me.LotInspectionDataGridView.TabIndex = 1
        '
        'LotID
        '
        Me.LotID.DataPropertyName = "LotID"
        Me.LotID.HeaderText = "LotID"
        Me.LotID.Name = "LotID"
        Me.LotID.ReadOnly = True
        Me.LotID.Visible = False
        '
        'LotNumber
        '
        Me.LotNumber.DataPropertyName = "LotNumber"
        Me.LotNumber.HeaderText = "Lot Number"
        Me.LotNumber.Name = "LotNumber"
        Me.LotNumber.Width = 60
        '
        'LotType
        '
        Me.LotType.DataPropertyName = "LotType"
        Me.LotType.HeaderText = "Lot Type"
        Me.LotType.Name = "LotType"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ProductCode"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Product Code"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 140
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "Project"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "LotCreatedBy"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Lot Created By"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Width = 90
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "LotCreatedDate"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Lot Created Date"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Width = 130
        '
        'LotInspectionRemarks
        '
        Me.LotInspectionRemarks.DataPropertyName = "LotInspectionRemarks"
        Me.LotInspectionRemarks.HeaderText = "Lot Inspection Remarks"
        Me.LotInspectionRemarks.Name = "LotInspectionRemarks"
        Me.LotInspectionRemarks.Width = 150
        '
        'LotInspectionResult
        '
        Me.LotInspectionResult.DataPropertyName = "LotInspectionResult"
        Me.LotInspectionResult.HeaderText = "Lot Inspection Result"
        Me.LotInspectionResult.Items.AddRange(New Object() {"Pending", "Accepted", "Rejected"})
        Me.LotInspectionResult.Name = "LotInspectionResult"
        Me.LotInspectionResult.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.LotInspectionResult.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'LotInspectedBy
        '
        Me.LotInspectedBy.DataPropertyName = "LotInspectedBy"
        Me.LotInspectedBy.HeaderText = "Lot Inspected By"
        Me.LotInspectedBy.Name = "LotInspectedBy"
        '
        'LotInspectedDate
        '
        Me.LotInspectedDate.DataPropertyName = "LotInspectedDate"
        Me.LotInspectedDate.HeaderText = "Lot Inspected Date"
        Me.LotInspectedDate.Name = "LotInspectedDate"
        Me.LotInspectedDate.Width = 130
        '
        'LotInspectionSerialNosBindingSource
        '
        Me.LotInspectionSerialNosBindingSource.DataMember = "FK_LotInspectionSerialNos_LotInspection"
        Me.LotInspectionSerialNosBindingSource.DataSource = Me.LotInspectionBindingSource
        '
        'LotInspectionSerialNosDataGridView
        '
        Me.LotInspectionSerialNosDataGridView.AllowUserToAddRows = False
        Me.LotInspectionSerialNosDataGridView.AllowUserToDeleteRows = False
        Me.LotInspectionSerialNosDataGridView.AutoGenerateColumns = False
        Me.LotInspectionSerialNosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LotInspectionSerialNosDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LotSerialNumberID, Me.SerialNumber, Me.InspectedSlNbYesNo, Me.FreshOrScreened, Me.LastReScreenRemarks, Me.LastLotDefectCount, Me.ReScreenResult, Me.InspectionRemarks, Me.ReScreenRemarks, Me.ReScreenDoneBy, Me.ReScreenDoneDate})
        Me.LotInspectionSerialNosDataGridView.DataSource = Me.LotInspectionSerialNosBindingSource
        Me.LotInspectionSerialNosDataGridView.Location = New System.Drawing.Point(12, 278)
        Me.LotInspectionSerialNosDataGridView.Name = "LotInspectionSerialNosDataGridView"
        Me.LotInspectionSerialNosDataGridView.Size = New System.Drawing.Size(835, 291)
        Me.LotInspectionSerialNosDataGridView.TabIndex = 3
        '
        'LotSerialNumberID
        '
        Me.LotSerialNumberID.DataPropertyName = "LotSerialNumberID"
        Me.LotSerialNumberID.HeaderText = "LotSerialNumberID"
        Me.LotSerialNumberID.Name = "LotSerialNumberID"
        Me.LotSerialNumberID.ReadOnly = True
        Me.LotSerialNumberID.Visible = False
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.ReadOnly = True
        Me.SerialNumber.Width = 130
        '
        'InspectedSlNbYesNo
        '
        Me.InspectedSlNbYesNo.DataPropertyName = "InspectedSlNbYesNo"
        Me.InspectedSlNbYesNo.HeaderText = "Inspected"
        Me.InspectedSlNbYesNo.Name = "InspectedSlNbYesNo"
        Me.InspectedSlNbYesNo.Width = 60
        '
        'FreshOrScreened
        '
        Me.FreshOrScreened.DataPropertyName = "FreshOrScreened"
        Me.FreshOrScreened.HeaderText = "Fresh or Screened"
        Me.FreshOrScreened.Name = "FreshOrScreened"
        Me.FreshOrScreened.ReadOnly = True
        Me.FreshOrScreened.Width = 70
        '
        'LastReScreenRemarks
        '
        Me.LastReScreenRemarks.DataPropertyName = "LastReScreenRemarks"
        Me.LastReScreenRemarks.HeaderText = "Last Re-Screen Remarks"
        Me.LastReScreenRemarks.Name = "LastReScreenRemarks"
        Me.LastReScreenRemarks.Width = 130
        '
        'LastLotDefectCount
        '
        Me.LastLotDefectCount.DataPropertyName = "LastLotDefectCount"
        Me.LastLotDefectCount.HeaderText = "Last Lot Defect Count"
        Me.LastLotDefectCount.Name = "LastLotDefectCount"
        Me.LastLotDefectCount.Width = 70
        '
        'ReScreenResult
        '
        Me.ReScreenResult.DataPropertyName = "ReScreenResult"
        Me.ReScreenResult.HeaderText = "Re-screen Result"
        Me.ReScreenResult.Items.AddRange(New Object() {"OK", "Not OK"})
        Me.ReScreenResult.Name = "ReScreenResult"
        Me.ReScreenResult.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ReScreenResult.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ReScreenResult.Width = 60
        '
        'InspectionRemarks
        '
        Me.InspectionRemarks.DataPropertyName = "InspectionRemarks"
        Me.InspectionRemarks.HeaderText = "Inspection Remarks"
        Me.InspectionRemarks.Name = "InspectionRemarks"
        Me.InspectionRemarks.ReadOnly = True
        Me.InspectionRemarks.Width = 150
        '
        'ReScreenRemarks
        '
        Me.ReScreenRemarks.DataPropertyName = "ReScreenRemarks"
        Me.ReScreenRemarks.HeaderText = "Re-screen Remarks"
        Me.ReScreenRemarks.Name = "ReScreenRemarks"
        Me.ReScreenRemarks.ReadOnly = True
        Me.ReScreenRemarks.Width = 150
        '
        'ReScreenDoneBy
        '
        Me.ReScreenDoneBy.DataPropertyName = "ReScreenDoneBy"
        Me.ReScreenDoneBy.HeaderText = "Re-screen Done By"
        Me.ReScreenDoneBy.Name = "ReScreenDoneBy"
        Me.ReScreenDoneBy.ReadOnly = True
        Me.ReScreenDoneBy.Width = 130
        '
        'ReScreenDoneDate
        '
        Me.ReScreenDoneDate.DataPropertyName = "ReScreenDoneDate"
        Me.ReScreenDoneDate.HeaderText = "Re-screen Done Date"
        Me.ReScreenDoneDate.Name = "ReScreenDoneDate"
        Me.ReScreenDoneDate.ReadOnly = True
        Me.ReScreenDoneDate.Width = 130
        '
        'LabelSerialNbInfo
        '
        Me.LabelSerialNbInfo.AutoSize = True
        Me.LabelSerialNbInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelSerialNbInfo.ForeColor = System.Drawing.Color.Red
        Me.LabelSerialNbInfo.Location = New System.Drawing.Point(12, 250)
        Me.LabelSerialNbInfo.Name = "LabelSerialNbInfo"
        Me.LabelSerialNbInfo.Size = New System.Drawing.Size(11, 13)
        Me.LabelSerialNbInfo.TabIndex = 47
        Me.LabelSerialNbInfo.Text = " "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(309, 250)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 13)
        Me.Label1.TabIndex = 48
        Me.Label1.Text = "Scan Serial No."
        '
        'txtSlNb
        '
        Me.txtSlNb.Location = New System.Drawing.Point(396, 247)
        Me.txtSlNb.Name = "txtSlNb"
        Me.txtSlNb.Size = New System.Drawing.Size(192, 20)
        Me.txtSlNb.TabIndex = 49
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(255, 8)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 51
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(498, 14)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 50
        Me.filterLabel.Text = "Filter"
        '
        'LotInspectionSerialNbDefectsBindingSource
        '
        Me.LotInspectionSerialNbDefectsBindingSource.DataMember = "FK_LotInspectionSerialNbDefects_LotInspectionSerialNos"
        Me.LotInspectionSerialNbDefectsBindingSource.DataSource = Me.LotInspectionSerialNosBindingSource
        '
        'LotInspectionSerialNbDefectsDataGridView
        '
        Me.LotInspectionSerialNbDefectsDataGridView.AutoGenerateColumns = False
        Me.LotInspectionSerialNbDefectsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LotInspectionSerialNbDefectsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9})
        Me.LotInspectionSerialNbDefectsDataGridView.DataSource = Me.LotInspectionSerialNbDefectsBindingSource
        Me.LotInspectionSerialNbDefectsDataGridView.Location = New System.Drawing.Point(855, 278)
        Me.LotInspectionSerialNbDefectsDataGridView.Name = "LotInspectionSerialNbDefectsDataGridView"
        Me.LotInspectionSerialNbDefectsDataGridView.RowHeadersWidth = 25
        Me.LotInspectionSerialNbDefectsDataGridView.Size = New System.Drawing.Size(365, 167)
        Me.LotInspectionSerialNbDefectsDataGridView.TabIndex = 52
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "DefectCode"
        Me.DataGridViewTextBoxColumn8.DataSource = Me.DefectsListForLotInspectionBindingSource
        Me.DataGridViewTextBoxColumn8.DisplayMember = "DefectCode"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Defect Code"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn8.ValueMember = "DefectCode"
        Me.DataGridViewTextBoxColumn8.Width = 230
        '
        'DefectsListForLotInspectionBindingSource
        '
        Me.DefectsListForLotInspectionBindingSource.DataMember = "DefectsListForLotInspection"
        Me.DefectsListForLotInspectionBindingSource.DataSource = Me.DataSetQa
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "LocationReference"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Location"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.Width = 80
        '
        'LabelDefectInfo
        '
        Me.LabelDefectInfo.AutoSize = True
        Me.LabelDefectInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelDefectInfo.ForeColor = System.Drawing.Color.Red
        Me.LabelDefectInfo.Location = New System.Drawing.Point(852, 250)
        Me.LabelDefectInfo.Name = "LabelDefectInfo"
        Me.LabelDefectInfo.Size = New System.Drawing.Size(11, 13)
        Me.LabelDefectInfo.TabIndex = 53
        Me.LabelDefectInfo.Text = " "
        '
        'chkScanInspSlNbs
        '
        Me.chkScanInspSlNbs.AutoSize = True
        Me.chkScanInspSlNbs.Location = New System.Drawing.Point(633, 249)
        Me.chkScanInspSlNbs.Name = "chkScanInspSlNbs"
        Me.chkScanInspSlNbs.Size = New System.Drawing.Size(152, 17)
        Me.chkScanInspSlNbs.TabIndex = 54
        Me.chkScanInspSlNbs.Text = "Scan Inspected Serial Nos"
        Me.chkScanInspSlNbs.UseVisualStyleBackColor = True
        '
        'DefectHistoryForSlNbDataGridView
        '
        Me.DefectHistoryForSlNbDataGridView.AllowUserToAddRows = False
        Me.DefectHistoryForSlNbDataGridView.AllowUserToDeleteRows = False
        Me.DefectHistoryForSlNbDataGridView.AutoGenerateColumns = False
        Me.DefectHistoryForSlNbDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DefectHistoryForSlNbDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn10})
        Me.DefectHistoryForSlNbDataGridView.DataSource = Me.DefectHistoryForSlNbBindingSource
        Me.DefectHistoryForSlNbDataGridView.Location = New System.Drawing.Point(853, 471)
        Me.DefectHistoryForSlNbDataGridView.Name = "DefectHistoryForSlNbDataGridView"
        Me.DefectHistoryForSlNbDataGridView.ReadOnly = True
        Me.DefectHistoryForSlNbDataGridView.Size = New System.Drawing.Size(367, 98)
        Me.DefectHistoryForSlNbDataGridView.TabIndex = 55
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "LotNumber"
        Me.DataGridViewTextBoxColumn1.HeaderText = "Lot No."
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 70
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "DefectCode"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Defect Code"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 170
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "LocationReference"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Location"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Width = 70
        '
        'DefectHistoryForSlNbBindingSource
        '
        Me.DefectHistoryForSlNbBindingSource.DataMember = "DefectHistoryForSlNb"
        Me.DefectHistoryForSlNbBindingSource.DataSource = Me.DataSetQa
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(850, 455)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(124, 13)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = " Previous lot defects"
        '
        'LotInspectionTableAdapter
        '
        Me.LotInspectionTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.DockAuditLotSerialNosDefectsTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ItemCategoriesListTableAdapter = Nothing
        Me.TableAdapterManager.IGI_Parameters_ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ParametersTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNbDefectsTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNosTableAdapter = Me.LotInspectionSerialNosTableAdapter
        Me.TableAdapterManager.LotInspectionTableAdapter = Me.LotInspectionTableAdapter
        Me.TableAdapterManager.ProjectListForIgiMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProjectNamesForDockAuditTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetQaTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'LotInspectionSerialNosTableAdapter
        '
        Me.LotInspectionSerialNosTableAdapter.ClearBeforeFill = True
        '
        'DefectsListForLotInspectionTableAdapter
        '
        Me.DefectsListForLotInspectionTableAdapter.ClearBeforeFill = True
        '
        'LotInspectionSerialNbDefectsTableAdapter
        '
        Me.LotInspectionSerialNbDefectsTableAdapter.ClearBeforeFill = True
        '
        'DefectHistoryForSlNbTableAdapter
        '
        Me.DefectHistoryForSlNbTableAdapter.ClearBeforeFill = True
        '
        'BtnClearfilter
        '
        Me.BtnClearfilter.Location = New System.Drawing.Point(1091, 10)
        Me.BtnClearfilter.Name = "BtnClearfilter"
        Me.BtnClearfilter.Size = New System.Drawing.Size(90, 23)
        Me.BtnClearfilter.TabIndex = 72
        Me.BtnClearfilter.Text = "Clear Date Filter"
        Me.BtnClearfilter.UseVisualStyleBackColor = True
        '
        'dtpToDate
        '
        Me.dtpToDate.Location = New System.Drawing.Point(843, 12)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(118, 20)
        Me.dtpToDate.TabIndex = 69
        '
        'LabelFromDate
        '
        Me.LabelFromDate.AutoSize = True
        Me.LabelFromDate.Location = New System.Drawing.Point(602, 15)
        Me.LabelFromDate.Name = "LabelFromDate"
        Me.LabelFromDate.Size = New System.Drawing.Size(56, 13)
        Me.LabelFromDate.TabIndex = 70
        Me.LabelFromDate.Text = "From Date"
        '
        'LabelToDate
        '
        Me.LabelToDate.AutoSize = True
        Me.LabelToDate.Location = New System.Drawing.Point(791, 15)
        Me.LabelToDate.Name = "LabelToDate"
        Me.LabelToDate.Size = New System.Drawing.Size(46, 13)
        Me.LabelToDate.TabIndex = 71
        Me.LabelToDate.Text = "To Date"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Location = New System.Drawing.Point(664, 12)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(121, 20)
        Me.dtpFromDate.TabIndex = 68
        '
        'BtnFilterDate
        '
        Me.BtnFilterDate.Location = New System.Drawing.Point(978, 9)
        Me.BtnFilterDate.Name = "BtnFilterDate"
        Me.BtnFilterDate.Size = New System.Drawing.Size(107, 23)
        Me.BtnFilterDate.TabIndex = 67
        Me.BtnFilterDate.Text = "Filter By Date"
        Me.BtnFilterDate.UseVisualStyleBackColor = True
        '
        'FrmLotInspection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1232, 581)
        Me.Controls.Add(Me.BtnClearfilter)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.LabelFromDate)
        Me.Controls.Add(Me.LabelToDate)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.BtnFilterDate)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DefectHistoryForSlNbDataGridView)
        Me.Controls.Add(Me.chkScanInspSlNbs)
        Me.Controls.Add(Me.LabelDefectInfo)
        Me.Controls.Add(Me.LotInspectionSerialNbDefectsDataGridView)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.txtSlNb)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.LabelSerialNbInfo)
        Me.Controls.Add(Me.LotInspectionSerialNosDataGridView)
        Me.Controls.Add(Me.LotInspectionDataGridView)
        Me.Controls.Add(Me.LotInspectionBindingNavigator)
        Me.Name = "FrmLotInspection"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lot Inspection"
        CType(Me.LotInspectionBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LotInspectionBindingNavigator.ResumeLayout(False)
        Me.LotInspectionBindingNavigator.PerformLayout()
        CType(Me.LotInspectionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionSerialNosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionSerialNosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionSerialNbDefectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionSerialNbDefectsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DefectsListForLotInspectionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DefectHistoryForSlNbDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DefectHistoryForSlNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataSetQa As SigmaEms.DataSetQa
    Friend WithEvents LotInspectionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LotInspectionTableAdapter As SigmaEms.DataSetQaTableAdapters.LotInspectionTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetQaTableAdapters.TableAdapterManager
    Friend WithEvents LotInspectionBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents LotInspectionBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents LotInspectionDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LotInspectionSerialNosTableAdapter As SigmaEms.DataSetQaTableAdapters.LotInspectionSerialNosTableAdapter
    Friend WithEvents LotInspectionSerialNosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LotInspectionSerialNosDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LabelSerialNbInfo As System.Windows.Forms.Label
    Friend WithEvents DefectsListForLotInspectionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DefectsListForLotInspectionTableAdapter As SigmaEms.DataSetQaTableAdapters.DefectsListForLotInspectionTableAdapter
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSlNb As System.Windows.Forms.TextBox
    Friend WithEvents txtFilter As System.Windows.Forms.TextBox
    Friend WithEvents filterLabel As System.Windows.Forms.Label
    Friend WithEvents LotInspectionSerialNbDefectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LotInspectionSerialNbDefectsTableAdapter As SigmaEms.DataSetQaTableAdapters.LotInspectionSerialNbDefectsTableAdapter
    Friend WithEvents LotInspectionSerialNbDefectsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LabelDefectInfo As System.Windows.Forms.Label
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkScanInspSlNbs As System.Windows.Forms.CheckBox
    Friend WithEvents DefectHistoryForSlNbBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DefectHistoryForSlNbTableAdapter As SigmaEms.DataSetQaTableAdapters.DefectHistoryForSlNbTableAdapter
    Friend WithEvents DefectHistoryForSlNbDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LotSerialNumberID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InspectedSlNbYesNo As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents FreshOrScreened As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastReScreenRemarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastLotDefectCount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReScreenResult As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents InspectionRemarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReScreenRemarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReScreenDoneBy As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReScreenDoneDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BtnClearfilter As Button
    Friend WithEvents dtpToDate As DateTimePicker
    Friend WithEvents LabelFromDate As Label
    Friend WithEvents LabelToDate As Label
    Friend WithEvents dtpFromDate As DateTimePicker
    Friend WithEvents BtnFilterDate As Button
    Friend WithEvents LotID As DataGridViewTextBoxColumn
    Friend WithEvents LotNumber As DataGridViewTextBoxColumn
    Friend WithEvents LotType As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents LotInspectionRemarks As DataGridViewTextBoxColumn
    Friend WithEvents LotInspectionResult As DataGridViewComboBoxColumn
    Friend WithEvents LotInspectedBy As DataGridViewTextBoxColumn
    Friend WithEvents LotInspectedDate As DataGridViewTextBoxColumn
End Class
