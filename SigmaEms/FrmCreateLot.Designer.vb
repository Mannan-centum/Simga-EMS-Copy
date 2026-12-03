<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCreateLot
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
        Me.cmbProduct = New System.Windows.Forms.ComboBox()
        Me.ProductsListForLotInspectionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetQa = New SigmaEms.DataSetQa()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProductsListForLotInspectionTableAdapter = New SigmaEms.DataSetQaTableAdapters.ProductsListForLotInspectionTableAdapter()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbStage = New System.Windows.Forms.ComboBox()
        Me.FQAStagesForAProductBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FQAStagesForAProductTableAdapter = New SigmaEms.DataSetQaTableAdapters.FQAStagesForAProductTableAdapter()
        Me.DateTimePickerToDate = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerFromDate = New System.Windows.Forms.DateTimePicker()
        Me.txtToDate = New System.Windows.Forms.MaskedTextBox()
        Me.txtFromDate = New System.Windows.Forms.MaskedTextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ESig_SerialNumbersForLotCreationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ESig_SerialNumbersForLotCreationTableAdapter = New SigmaEms.DataSetQaTableAdapters.eSig_SerialNumbersForLotCreationTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetQaTableAdapters.TableAdapterManager()
        Me.ESig_SerialNumbersForLotCreationDataGridView = New System.Windows.Forms.DataGridView()
        Me.colSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OutDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnLoadSlNbs = New System.Windows.Forms.Button()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.btnCheckSelectedRows = New System.Windows.Forms.Button()
        Me.btnUncheckAll = New System.Windows.Forms.Button()
        Me.LotInspectionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LotInspectionTableAdapter = New SigmaEms.DataSetQaTableAdapters.LotInspectionTableAdapter()
        Me.LotInspectionDataGridView = New System.Windows.Forms.DataGridView()
        Me.LotID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotInspectionSerialNosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LotInspectionSerialNosTableAdapter = New SigmaEms.DataSetQaTableAdapters.LotInspectionSerialNosTableAdapter()
        Me.LotInspectionSerialNosDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FreshOrScreened = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DefectCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReScreenRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReScreenDoneBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReScreenDoneDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnCreateLot = New System.Windows.Forms.Button()
        Me.LabelSerialNbInfo = New System.Windows.Forms.Label()
        Me.ESig_SerialNumbersForLotCreationRejectedLotBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ESig_SerialNumbersForLotCreationRejectedLotTableAdapter = New SigmaEms.DataSetQaTableAdapters.eSig_SerialNumbersForLotCreationRejectedLotTableAdapter()
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView = New System.Windows.Forms.DataGridView()
        Me.rejColSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.rejSerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OldReScreenRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastLotDefectCount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.ProductsListForLotInspectionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FQAStagesForAProductBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_SerialNumbersForLotCreationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_SerialNumbersForLotCreationDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.LotInspectionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionSerialNosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LotInspectionSerialNosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_SerialNumbersForLotCreationRejectedLotBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbProduct
        '
        Me.cmbProduct.DataSource = Me.ProductsListForLotInspectionBindingSource
        Me.cmbProduct.DisplayMember = "Prd"
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(65, 20)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(316, 21)
        Me.cmbProduct.TabIndex = 0
        Me.cmbProduct.ValueMember = "ProductCode"
        '
        'ProductsListForLotInspectionBindingSource
        '
        Me.ProductsListForLotInspectionBindingSource.DataMember = "ProductsListForLotInspection"
        Me.ProductsListForLotInspectionBindingSource.DataSource = Me.DataSetQa
        '
        'DataSetQa
        '
        Me.DataSetQa.DataSetName = "DataSetQa"
        Me.DataSetQa.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Product:"
        '
        'ProductsListForLotInspectionTableAdapter
        '
        Me.ProductsListForLotInspectionTableAdapter.ClearBeforeFill = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Stage:"
        '
        'cmbStage
        '
        Me.cmbStage.DataSource = Me.FQAStagesForAProductBindingSource
        Me.cmbStage.DisplayMember = "Stage"
        Me.cmbStage.FormattingEnabled = True
        Me.cmbStage.Location = New System.Drawing.Point(65, 50)
        Me.cmbStage.Name = "cmbStage"
        Me.cmbStage.Size = New System.Drawing.Size(242, 21)
        Me.cmbStage.TabIndex = 4
        Me.cmbStage.ValueMember = "Stage"
        '
        'FQAStagesForAProductBindingSource
        '
        Me.FQAStagesForAProductBindingSource.DataMember = "FQAStagesForAProduct"
        Me.FQAStagesForAProductBindingSource.DataSource = Me.DataSetQa
        '
        'FQAStagesForAProductTableAdapter
        '
        Me.FQAStagesForAProductTableAdapter.ClearBeforeFill = True
        '
        'DateTimePickerToDate
        '
        Me.DateTimePickerToDate.Location = New System.Drawing.Point(361, 77)
        Me.DateTimePickerToDate.Name = "DateTimePickerToDate"
        Me.DateTimePickerToDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerToDate.TabIndex = 39
        '
        'DateTimePickerFromDate
        '
        Me.DateTimePickerFromDate.Location = New System.Drawing.Point(178, 77)
        Me.DateTimePickerFromDate.Name = "DateTimePickerFromDate"
        Me.DateTimePickerFromDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerFromDate.TabIndex = 38
        '
        'txtToDate
        '
        Me.txtToDate.Location = New System.Drawing.Point(245, 77)
        Me.txtToDate.Name = "txtToDate"
        Me.txtToDate.Size = New System.Drawing.Size(136, 20)
        Me.txtToDate.TabIndex = 37
        '
        'txtFromDate
        '
        Me.txtFromDate.Location = New System.Drawing.Point(64, 77)
        Me.txtFromDate.Name = "txtFromDate"
        Me.txtFromDate.Size = New System.Drawing.Size(134, 20)
        Me.txtFromDate.TabIndex = 36
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(216, 80)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 13)
        Me.Label6.TabIndex = 35
        Me.Label6.Text = "To:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 80)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(33, 13)
        Me.Label5.TabIndex = 34
        Me.Label5.Text = "From:"
        '
        'ESig_SerialNumbersForLotCreationBindingSource
        '
        Me.ESig_SerialNumbersForLotCreationBindingSource.DataMember = "eSig_SerialNumbersForLotCreation"
        Me.ESig_SerialNumbersForLotCreationBindingSource.DataSource = Me.DataSetQa
        '
        'ESig_SerialNumbersForLotCreationTableAdapter
        '
        Me.ESig_SerialNumbersForLotCreationTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.DockAuditLotSerialNosDefectsTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.DockAuditLotTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ItemCategoriesListTableAdapter = Nothing
        Me.TableAdapterManager.IGI_Parameters_ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.IGI_ParametersTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNbDefectsTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.LotInspectionTableAdapter = Nothing
        Me.TableAdapterManager.ProjectListForIgiMasterTableAdapter = Nothing
        Me.TableAdapterManager.ProjectNamesForDockAuditTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseOrderTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetQaTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ESig_SerialNumbersForLotCreationDataGridView
        '
        Me.ESig_SerialNumbersForLotCreationDataGridView.AllowUserToAddRows = False
        Me.ESig_SerialNumbersForLotCreationDataGridView.AllowUserToDeleteRows = False
        Me.ESig_SerialNumbersForLotCreationDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ESig_SerialNumbersForLotCreationDataGridView.AutoGenerateColumns = False
        Me.ESig_SerialNumbersForLotCreationDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ESig_SerialNumbersForLotCreationDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colSelect, Me.SerialNumber, Me.DataGridViewTextBoxColumn2, Me.OutDateTime})
        Me.ESig_SerialNumbersForLotCreationDataGridView.DataSource = Me.ESig_SerialNumbersForLotCreationBindingSource
        Me.ESig_SerialNumbersForLotCreationDataGridView.Location = New System.Drawing.Point(12, 149)
        Me.ESig_SerialNumbersForLotCreationDataGridView.Name = "ESig_SerialNumbersForLotCreationDataGridView"
        Me.ESig_SerialNumbersForLotCreationDataGridView.Size = New System.Drawing.Size(467, 312)
        Me.ESig_SerialNumbersForLotCreationDataGridView.TabIndex = 40
        '
        'colSelect
        '
        Me.colSelect.HeaderText = "Select"
        Me.colSelect.Name = "colSelect"
        Me.colSelect.Width = 50
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.ReadOnly = True
        Me.SerialNumber.Width = 150
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Operator"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Operator"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 70
        '
        'OutDateTime
        '
        Me.OutDateTime.DataPropertyName = "OutDateTime"
        Me.OutDateTime.HeaderText = "Out Date"
        Me.OutDateTime.Name = "OutDateTime"
        Me.OutDateTime.ReadOnly = True
        Me.OutDateTime.Width = 130
        '
        'btnLoadSlNbs
        '
        Me.btnLoadSlNbs.Location = New System.Drawing.Point(12, 120)
        Me.btnLoadSlNbs.Name = "btnLoadSlNbs"
        Me.btnLoadSlNbs.Size = New System.Drawing.Size(103, 23)
        Me.btnLoadSlNbs.TabIndex = 41
        Me.btnLoadSlNbs.Text = "Load Serial Nos."
        Me.btnLoadSlNbs.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 670)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1131, 22)
        Me.StatusStrip1.TabIndex = 42
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.StatusLabel.ForeColor = System.Drawing.Color.Red
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(10, 17)
        Me.StatusLabel.Text = " "
        '
        'btnCheckSelectedRows
        '
        Me.btnCheckSelectedRows.Location = New System.Drawing.Point(178, 120)
        Me.btnCheckSelectedRows.Name = "btnCheckSelectedRows"
        Me.btnCheckSelectedRows.Size = New System.Drawing.Size(129, 23)
        Me.btnCheckSelectedRows.TabIndex = 43
        Me.btnCheckSelectedRows.Text = "Check Selected Rows"
        Me.btnCheckSelectedRows.UseVisualStyleBackColor = True
        '
        'btnUncheckAll
        '
        Me.btnUncheckAll.Location = New System.Drawing.Point(349, 120)
        Me.btnUncheckAll.Name = "btnUncheckAll"
        Me.btnUncheckAll.Size = New System.Drawing.Size(88, 23)
        Me.btnUncheckAll.TabIndex = 44
        Me.btnUncheckAll.Text = "Un-check All"
        Me.btnUncheckAll.UseVisualStyleBackColor = True
        '
        'LotInspectionBindingSource
        '
        Me.LotInspectionBindingSource.DataMember = "LotInspection"
        Me.LotInspectionBindingSource.DataSource = Me.DataSetQa
        '
        'LotInspectionTableAdapter
        '
        Me.LotInspectionTableAdapter.ClearBeforeFill = True
        '
        'LotInspectionDataGridView
        '
        Me.LotInspectionDataGridView.AllowUserToAddRows = False
        Me.LotInspectionDataGridView.AllowUserToDeleteRows = False
        Me.LotInspectionDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LotInspectionDataGridView.AutoGenerateColumns = False
        Me.LotInspectionDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LotInspectionDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LotID, Me.LotNumber, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.LotType, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13})
        Me.LotInspectionDataGridView.DataSource = Me.LotInspectionBindingSource
        Me.LotInspectionDataGridView.Location = New System.Drawing.Point(502, 50)
        Me.LotInspectionDataGridView.Name = "LotInspectionDataGridView"
        Me.LotInspectionDataGridView.ReadOnly = True
        Me.LotInspectionDataGridView.Size = New System.Drawing.Size(609, 183)
        Me.LotInspectionDataGridView.TabIndex = 44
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
        Me.LotNumber.ReadOnly = True
        Me.LotNumber.Width = 70
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "ProductCode"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Product Code"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "Project"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Project"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'LotType
        '
        Me.LotType.DataPropertyName = "LotType"
        Me.LotType.HeaderText = "Lot Type"
        Me.LotType.Name = "LotType"
        Me.LotType.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "LotCreatedBy"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Lot Created By"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "LotCreatedDate"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Lot Created Date"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "LotInspectedBy"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Lot Inspected By"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "LotInspectedDate"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Lot Inspected Date"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "LotInspectionResult"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Lot Inspection Result"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "LotInspectionRemarks"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Lot Inspection Remarks"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'LotInspectionSerialNosBindingSource
        '
        Me.LotInspectionSerialNosBindingSource.DataMember = "FK_LotInspectionSerialNos_LotInspection"
        Me.LotInspectionSerialNosBindingSource.DataSource = Me.LotInspectionBindingSource
        '
        'LotInspectionSerialNosTableAdapter
        '
        Me.LotInspectionSerialNosTableAdapter.ClearBeforeFill = True
        '
        'LotInspectionSerialNosDataGridView
        '
        Me.LotInspectionSerialNosDataGridView.AllowUserToAddRows = False
        Me.LotInspectionSerialNosDataGridView.AllowUserToDeleteRows = False
        Me.LotInspectionSerialNosDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LotInspectionSerialNosDataGridView.AutoGenerateColumns = False
        Me.LotInspectionSerialNosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LotInspectionSerialNosDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn16, Me.FreshOrScreened, Me.DefectCode, Me.DataGridViewTextBoxColumn17, Me.ReScreenRemarks, Me.ReScreenDoneBy, Me.ReScreenDoneDate})
        Me.LotInspectionSerialNosDataGridView.DataSource = Me.LotInspectionSerialNosBindingSource
        Me.LotInspectionSerialNosDataGridView.Location = New System.Drawing.Point(502, 265)
        Me.LotInspectionSerialNosDataGridView.Name = "LotInspectionSerialNosDataGridView"
        Me.LotInspectionSerialNosDataGridView.ReadOnly = True
        Me.LotInspectionSerialNosDataGridView.Size = New System.Drawing.Size(609, 385)
        Me.LotInspectionSerialNosDataGridView.TabIndex = 44
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "SerialNumber"
        Me.DataGridViewTextBoxColumn16.HeaderText = "Serial Number"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        Me.DataGridViewTextBoxColumn16.Width = 150
        '
        'FreshOrScreened
        '
        Me.FreshOrScreened.DataPropertyName = "FreshOrScreened"
        Me.FreshOrScreened.HeaderText = "Fresh or Screened"
        Me.FreshOrScreened.Name = "FreshOrScreened"
        Me.FreshOrScreened.ReadOnly = True
        Me.FreshOrScreened.Width = 70
        '
        'DefectCode
        '
        Me.DefectCode.DataPropertyName = "DefectCode"
        Me.DefectCode.HeaderText = "Defect Code"
        Me.DefectCode.Name = "DefectCode"
        Me.DefectCode.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "InspectionRemarks"
        Me.DataGridViewTextBoxColumn17.HeaderText = "Inspection Remarks"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        Me.DataGridViewTextBoxColumn17.Width = 200
        '
        'ReScreenRemarks
        '
        Me.ReScreenRemarks.DataPropertyName = "ReScreenRemarks"
        Me.ReScreenRemarks.HeaderText = "Re-screen Remarks"
        Me.ReScreenRemarks.Name = "ReScreenRemarks"
        Me.ReScreenRemarks.ReadOnly = True
        '
        'ReScreenDoneBy
        '
        Me.ReScreenDoneBy.DataPropertyName = "ReScreenDoneBy"
        Me.ReScreenDoneBy.HeaderText = "Re-screen Done By"
        Me.ReScreenDoneBy.Name = "ReScreenDoneBy"
        Me.ReScreenDoneBy.ReadOnly = True
        '
        'ReScreenDoneDate
        '
        Me.ReScreenDoneDate.DataPropertyName = "ReScreenDoneDate"
        Me.ReScreenDoneDate.HeaderText = "Re-screen Done Date"
        Me.ReScreenDoneDate.Name = "ReScreenDoneDate"
        Me.ReScreenDoneDate.ReadOnly = True
        '
        'btnCreateLot
        '
        Me.btnCreateLot.Location = New System.Drawing.Point(502, 20)
        Me.btnCreateLot.Name = "btnCreateLot"
        Me.btnCreateLot.Size = New System.Drawing.Size(75, 23)
        Me.btnCreateLot.TabIndex = 45
        Me.btnCreateLot.Text = "Create Lot"
        Me.btnCreateLot.UseVisualStyleBackColor = True
        '
        'LabelSerialNbInfo
        '
        Me.LabelSerialNbInfo.AutoSize = True
        Me.LabelSerialNbInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelSerialNbInfo.ForeColor = System.Drawing.Color.Red
        Me.LabelSerialNbInfo.Location = New System.Drawing.Point(499, 249)
        Me.LabelSerialNbInfo.Name = "LabelSerialNbInfo"
        Me.LabelSerialNbInfo.Size = New System.Drawing.Size(11, 13)
        Me.LabelSerialNbInfo.TabIndex = 46
        Me.LabelSerialNbInfo.Text = " "
        '
        'ESig_SerialNumbersForLotCreationRejectedLotBindingSource
        '
        Me.ESig_SerialNumbersForLotCreationRejectedLotBindingSource.DataMember = "eSig_SerialNumbersForLotCreationRejectedLot"
        Me.ESig_SerialNumbersForLotCreationRejectedLotBindingSource.DataSource = Me.DataSetQa
        '
        'ESig_SerialNumbersForLotCreationRejectedLotTableAdapter
        '
        Me.ESig_SerialNumbersForLotCreationRejectedLotTableAdapter.ClearBeforeFill = True
        '
        'ESig_SerialNumbersForLotCreationRejectedLotDataGridView
        '
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.AllowUserToAddRows = False
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.AllowUserToDeleteRows = False
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.AutoGenerateColumns = False
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.rejColSelect, Me.DataGridViewTextBoxColumn1, Me.rejSerialNumber, Me.DataGridViewTextBoxColumn14, Me.OldReScreenRemarks, Me.LastLotDefectCount})
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.DataSource = Me.ESig_SerialNumbersForLotCreationRejectedLotBindingSource
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Location = New System.Drawing.Point(12, 492)
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Name = "ESig_SerialNumbersForLotCreationRejectedLotDataGridView"
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Size = New System.Drawing.Size(467, 158)
        Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView.TabIndex = 47
        '
        'rejColSelect
        '
        Me.rejColSelect.HeaderText = "Select"
        Me.rejColSelect.Name = "rejColSelect"
        Me.rejColSelect.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.rejColSelect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.rejColSelect.Width = 50
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "LotNumber"
        Me.DataGridViewTextBoxColumn1.HeaderText = "Lot Number"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 60
        '
        'rejSerialNumber
        '
        Me.rejSerialNumber.DataPropertyName = "SerialNumber"
        Me.rejSerialNumber.HeaderText = "Serial Number"
        Me.rejSerialNumber.Name = "rejSerialNumber"
        Me.rejSerialNumber.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "InspectionRemarks"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Inspection Remarks"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.Width = 150
        '
        'OldReScreenRemarks
        '
        Me.OldReScreenRemarks.DataPropertyName = "ReScreenRemarks"
        Me.OldReScreenRemarks.HeaderText = "Re-screen Remarks"
        Me.OldReScreenRemarks.Name = "OldReScreenRemarks"
        Me.OldReScreenRemarks.ReadOnly = True
        Me.OldReScreenRemarks.Width = 150
        '
        'LastLotDefectCount
        '
        Me.LastLotDefectCount.DataPropertyName = "LastLotDefectCount"
        Me.LastLotDefectCount.HeaderText = "Last Lot Defect Count"
        Me.LastLotDefectCount.Name = "LastLotDefectCount"
        Me.LastLotDefectCount.ReadOnly = True
        Me.LastLotDefectCount.Width = 70
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(11, 476)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(159, 13)
        Me.Label3.TabIndex = 48
        Me.Label3.Text = "Serial numbers from rejected lots"
        '
        'FrmCreateLot
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1131, 692)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView)
        Me.Controls.Add(Me.LabelSerialNbInfo)
        Me.Controls.Add(Me.btnCreateLot)
        Me.Controls.Add(Me.LotInspectionSerialNosDataGridView)
        Me.Controls.Add(Me.LotInspectionDataGridView)
        Me.Controls.Add(Me.btnUncheckAll)
        Me.Controls.Add(Me.btnCheckSelectedRows)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.btnLoadSlNbs)
        Me.Controls.Add(Me.ESig_SerialNumbersForLotCreationDataGridView)
        Me.Controls.Add(Me.DateTimePickerToDate)
        Me.Controls.Add(Me.DateTimePickerFromDate)
        Me.Controls.Add(Me.txtToDate)
        Me.Controls.Add(Me.txtFromDate)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cmbStage)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbProduct)
        Me.Name = "FrmCreateLot"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create Lot"
        CType(Me.ProductsListForLotInspectionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FQAStagesForAProductBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_SerialNumbersForLotCreationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_SerialNumbersForLotCreationDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.LotInspectionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionSerialNosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LotInspectionSerialNosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_SerialNumbersForLotCreationRejectedLotBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ESig_SerialNumbersForLotCreationRejectedLotDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbProduct As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataSetQa As SigmaEms.DataSetQa
    Friend WithEvents ProductsListForLotInspectionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsListForLotInspectionTableAdapter As SigmaEms.DataSetQaTableAdapters.ProductsListForLotInspectionTableAdapter
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbStage As System.Windows.Forms.ComboBox
    Friend WithEvents FQAStagesForAProductBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FQAStagesForAProductTableAdapter As SigmaEms.DataSetQaTableAdapters.FQAStagesForAProductTableAdapter
    Friend WithEvents DateTimePickerToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePickerFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtToDate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtFromDate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ESig_SerialNumbersForLotCreationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ESig_SerialNumbersForLotCreationTableAdapter As SigmaEms.DataSetQaTableAdapters.eSig_SerialNumbersForLotCreationTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetQaTableAdapters.TableAdapterManager
    Friend WithEvents ESig_SerialNumbersForLotCreationDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnLoadSlNbs As System.Windows.Forms.Button
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents btnCheckSelectedRows As System.Windows.Forms.Button
    Friend WithEvents btnUncheckAll As System.Windows.Forms.Button
    Friend WithEvents LotInspectionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LotInspectionTableAdapter As SigmaEms.DataSetQaTableAdapters.LotInspectionTableAdapter
    Friend WithEvents LotInspectionDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LotInspectionSerialNosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LotInspectionSerialNosTableAdapter As SigmaEms.DataSetQaTableAdapters.LotInspectionSerialNosTableAdapter
    Friend WithEvents LotInspectionSerialNosDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnCreateLot As System.Windows.Forms.Button
    Friend WithEvents colSelect As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents SerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OutDateTime As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LabelSerialNbInfo As System.Windows.Forms.Label
    Friend WithEvents ESig_SerialNumbersForLotCreationRejectedLotBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ESig_SerialNumbersForLotCreationRejectedLotTableAdapter As SigmaEms.DataSetQaTableAdapters.eSig_SerialNumbersForLotCreationRejectedLotTableAdapter
    Friend WithEvents ESig_SerialNumbersForLotCreationRejectedLotDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents LotID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LotNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LotType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FreshOrScreened As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DefectCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReScreenRemarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReScreenDoneBy As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReScreenDoneDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents rejColSelect As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents rejSerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OldReScreenRemarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastLotDefectCount As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
