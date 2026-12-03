<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFailureAnalysisforEmpID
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
        Dim EmployeeLabel As System.Windows.Forms.Label
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Me.chkShowDetails = New System.Windows.Forms.CheckBox()
        Me.DateTimePickerToDate = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerFromDate = New System.Windows.Forms.DateTimePicker()
        Me.chkViewSerialNbDetails = New System.Windows.Forms.CheckBox()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.dgvYield = New System.Windows.Forms.DataGridView()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtTimeTo = New System.Windows.Forms.TextBox()
        Me.txtTimeFrom = New System.Windows.Forms.TextBox()
        Me.cmbShift = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtToDate = New System.Windows.Forms.MaskedTextBox()
        Me.txtFromDate = New System.Windows.Forms.MaskedTextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.dgvQuery = New System.Windows.Forms.DataGridView()
        Me.btnQuery = New System.Windows.Forms.Button()
        Me.rb3 = New System.Windows.Forms.RadioButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ProjectsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.cmbStage = New System.Windows.Forms.ComboBox()
        Me.WorkOrderStagesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ProjectsListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.ProjectsListTableAdapter()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rb2 = New System.Windows.Forms.RadioButton()
        Me.rb1 = New System.Windows.Forms.RadioButton()
        Me.cmbWorkOrder = New System.Windows.Forms.ComboBox()
        Me.WorkOrderNosListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.ProductsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ProductsListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.ProductsListTableAdapter()
        Me.WorkOrderNosListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderNosListTableAdapter()
        Me.WorkOrderStagesListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderStagesListTableAdapter()
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.EmployeeListForSkillMatrixBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeListForSkillMatrixTableAdapter = New SigmaEms.DataSetMasterTableAdapters.EmployeeListForSkillMatrixTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.EmployeelistComboBox = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbProjects = New System.Windows.Forms.ComboBox()
        EmployeeLabel = New System.Windows.Forms.Label()
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderStagesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.WorkOrderNosListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeListForSkillMatrixBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EmployeeLabel
        '
        EmployeeLabel.AutoSize = True
        EmployeeLabel.Location = New System.Drawing.Point(15, 21)
        EmployeeLabel.Name = "EmployeeLabel"
        EmployeeLabel.Size = New System.Drawing.Size(53, 13)
        EmployeeLabel.TabIndex = 60
        EmployeeLabel.Text = "Employee"
        '
        'chkShowDetails
        '
        Me.chkShowDetails.AutoSize = True
        Me.chkShowDetails.Location = New System.Drawing.Point(388, 19)
        Me.chkShowDetails.Name = "chkShowDetails"
        Me.chkShowDetails.Size = New System.Drawing.Size(88, 17)
        Me.chkShowDetails.TabIndex = 3
        Me.chkShowDetails.Text = "Show Details"
        Me.chkShowDetails.UseVisualStyleBackColor = True
        '
        'DateTimePickerToDate
        '
        Me.DateTimePickerToDate.Location = New System.Drawing.Point(856, 18)
        Me.DateTimePickerToDate.Name = "DateTimePickerToDate"
        Me.DateTimePickerToDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerToDate.TabIndex = 60
        '
        'DateTimePickerFromDate
        '
        Me.DateTimePickerFromDate.Location = New System.Drawing.Point(729, 18)
        Me.DateTimePickerFromDate.Name = "DateTimePickerFromDate"
        Me.DateTimePickerFromDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerFromDate.TabIndex = 59
        '
        'chkViewSerialNbDetails
        '
        Me.chkViewSerialNbDetails.AutoSize = True
        Me.chkViewSerialNbDetails.Location = New System.Drawing.Point(247, 566)
        Me.chkViewSerialNbDetails.Name = "chkViewSerialNbDetails"
        Me.chkViewSerialNbDetails.Size = New System.Drawing.Size(153, 17)
        Me.chkViewSerialNbDetails.TabIndex = 58
        Me.chkViewSerialNbDetails.Text = "View Serial Number Details"
        Me.chkViewSerialNbDetails.UseVisualStyleBackColor = True
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(550, 214)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(93, 23)
        Me.btnExport.TabIndex = 57
        Me.btnExport.Text = "&Export to Excel"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'dgvYield
        '
        Me.dgvYield.AllowUserToAddRows = False
        Me.dgvYield.AllowUserToDeleteRows = False
        Me.dgvYield.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvYield.Location = New System.Drawing.Point(18, 130)
        Me.dgvYield.Name = "dgvYield"
        Me.dgvYield.ReadOnly = True
        Me.dgvYield.RowHeadersWidth = 25
        Me.dgvYield.Size = New System.Drawing.Size(526, 107)
        Me.dgvYield.TabIndex = 56
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(755, 75)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 13)
        Me.Label9.TabIndex = 55
        Me.Label9.Text = "End TIme:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(618, 75)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 13)
        Me.Label8.TabIndex = 54
        Me.Label8.Text = "Start Time:"
        '
        'txtTimeTo
        '
        Me.txtTimeTo.Location = New System.Drawing.Point(817, 72)
        Me.txtTimeTo.Name = "txtTimeTo"
        Me.txtTimeTo.Size = New System.Drawing.Size(59, 20)
        Me.txtTimeTo.TabIndex = 53
        '
        'txtTimeFrom
        '
        Me.txtTimeFrom.Location = New System.Drawing.Point(685, 72)
        Me.txtTimeFrom.Name = "txtTimeFrom"
        Me.txtTimeFrom.Size = New System.Drawing.Size(64, 20)
        Me.txtTimeFrom.TabIndex = 52
        '
        'cmbShift
        '
        Me.cmbShift.FormattingEnabled = True
        Me.cmbShift.Items.AddRange(New Object() {"(All)", "First", "Second", "Night"})
        Me.cmbShift.Location = New System.Drawing.Point(685, 45)
        Me.cmbShift.Name = "cmbShift"
        Me.cmbShift.Size = New System.Drawing.Size(64, 21)
        Me.cmbShift.TabIndex = 51
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(618, 48)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(31, 13)
        Me.Label7.TabIndex = 50
        Me.Label7.Text = "Shift:"
        '
        'txtToDate
        '
        Me.txtToDate.Location = New System.Drawing.Point(784, 18)
        Me.txtToDate.Mask = "00->LLL-0000"
        Me.txtToDate.Name = "txtToDate"
        Me.txtToDate.Size = New System.Drawing.Size(92, 20)
        Me.txtToDate.TabIndex = 49
        '
        'txtFromDate
        '
        Me.txtFromDate.Location = New System.Drawing.Point(657, 18)
        Me.txtFromDate.Mask = "00->LLL-0000"
        Me.txtFromDate.Name = "txtFromDate"
        Me.txtFromDate.Size = New System.Drawing.Size(92, 20)
        Me.txtFromDate.TabIndex = 48
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(755, 21)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 13)
        Me.Label6.TabIndex = 47
        Me.Label6.Text = "To:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(618, 21)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(33, 13)
        Me.Label5.TabIndex = 46
        Me.Label5.Text = "From:"
        '
        'Chart1
        '
        ChartArea1.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend1)
        Me.Chart1.Location = New System.Drawing.Point(419, 248)
        Me.Chart1.Name = "Chart1"
        Me.Chart1.Size = New System.Drawing.Size(507, 312)
        Me.Chart1.TabIndex = 45
        Me.Chart1.Text = "Chart1"
        '
        'dgvQuery
        '
        Me.dgvQuery.AllowUserToAddRows = False
        Me.dgvQuery.AllowUserToDeleteRows = False
        Me.dgvQuery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvQuery.Location = New System.Drawing.Point(18, 248)
        Me.dgvQuery.Name = "dgvQuery"
        Me.dgvQuery.ReadOnly = True
        Me.dgvQuery.Size = New System.Drawing.Size(382, 312)
        Me.dgvQuery.TabIndex = 44
        '
        'btnQuery
        '
        Me.btnQuery.Location = New System.Drawing.Point(550, 130)
        Me.btnQuery.Name = "btnQuery"
        Me.btnQuery.Size = New System.Drawing.Size(75, 23)
        Me.btnQuery.TabIndex = 43
        Me.btnQuery.Text = "&Query"
        Me.btnQuery.UseVisualStyleBackColor = True
        '
        'rb3
        '
        Me.rb3.AutoSize = True
        Me.rb3.Location = New System.Drawing.Point(206, 19)
        Me.rb3.Name = "rb3"
        Me.rb3.Size = New System.Drawing.Size(158, 17)
        Me.rb3.TabIndex = 2
        Me.rb3.TabStop = True
        Me.rb3.Text = "By Location and Description"
        Me.rb3.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(338, 21)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Work Order"
        '
        'ProjectsListBindingSource
        '
        Me.ProjectsListBindingSource.DataMember = "ProjectsList"
        Me.ProjectsListBindingSource.DataSource = Me.DataSetReports
        '
        'DataSetReports
        '
        Me.DataSetReports.DataSetName = "DataSetReports"
        Me.DataSetReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'cmbStage
        '
        Me.cmbStage.DataSource = Me.WorkOrderStagesListBindingSource
        Me.cmbStage.DisplayMember = "Tex"
        Me.cmbStage.FormattingEnabled = True
        Me.cmbStage.Location = New System.Drawing.Point(406, 45)
        Me.cmbStage.Name = "cmbStage"
        Me.cmbStage.Size = New System.Drawing.Size(197, 21)
        Me.cmbStage.TabIndex = 41
        Me.cmbStage.ValueMember = "Val"
        '
        'WorkOrderStagesListBindingSource
        '
        Me.WorkOrderStagesListBindingSource.DataMember = "WorkOrderStagesList"
        Me.WorkOrderStagesListBindingSource.DataSource = Me.DataSetReports
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(338, 48)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 40
        Me.Label4.Text = "Stage"
        '
        'ProjectsListTableAdapter
        '
        Me.ProjectsListTableAdapter.ClearBeforeFill = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkShowDetails)
        Me.GroupBox1.Controls.Add(Me.rb3)
        Me.GroupBox1.Controls.Add(Me.rb2)
        Me.GroupBox1.Controls.Add(Me.rb1)
        Me.GroupBox1.Location = New System.Drawing.Point(18, 75)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(526, 49)
        Me.GroupBox1.TabIndex = 42
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Query Type"
        '
        'rb2
        '
        Me.rb2.AutoSize = True
        Me.rb2.Location = New System.Drawing.Point(15, 19)
        Me.rb2.Name = "rb2"
        Me.rb2.Size = New System.Drawing.Size(93, 17)
        Me.rb2.TabIndex = 1
        Me.rb2.TabStop = True
        Me.rb2.Text = "By Description"
        Me.rb2.UseVisualStyleBackColor = True
        '
        'rb1
        '
        Me.rb1.AutoSize = True
        Me.rb1.Location = New System.Drawing.Point(117, 19)
        Me.rb1.Name = "rb1"
        Me.rb1.Size = New System.Drawing.Size(81, 17)
        Me.rb1.TabIndex = 0
        Me.rb1.TabStop = True
        Me.rb1.Text = "By Location"
        Me.rb1.UseVisualStyleBackColor = True
        '
        'cmbWorkOrder
        '
        Me.cmbWorkOrder.DataSource = Me.WorkOrderNosListBindingSource
        Me.cmbWorkOrder.DisplayMember = "Tex"
        Me.cmbWorkOrder.FormattingEnabled = True
        Me.cmbWorkOrder.Location = New System.Drawing.Point(406, 18)
        Me.cmbWorkOrder.Name = "cmbWorkOrder"
        Me.cmbWorkOrder.Size = New System.Drawing.Size(197, 21)
        Me.cmbWorkOrder.TabIndex = 39
        Me.cmbWorkOrder.ValueMember = "Val"
        '
        'WorkOrderNosListBindingSource
        '
        Me.WorkOrderNosListBindingSource.DataMember = "WorkOrderNosList"
        Me.WorkOrderNosListBindingSource.DataSource = Me.DataSetReports
        '
        'cmbProducts
        '
        Me.cmbProducts.DataSource = Me.ProductsListBindingSource
        Me.cmbProducts.DisplayMember = "Tex"
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(78, 45)
        Me.cmbProducts.Name = "cmbProducts"
        Me.cmbProducts.Size = New System.Drawing.Size(229, 21)
        Me.cmbProducts.TabIndex = 3
        Me.cmbProducts.ValueMember = "Val"
        '
        'ProductsListBindingSource
        '
        Me.ProductsListBindingSource.DataMember = "ProductsList"
        Me.ProductsListBindingSource.DataSource = Me.DataSetReports
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 48)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 13)
        Me.Label2.TabIndex = 36
        Me.Label2.Text = "Assembly"
        '
        'ProductsListTableAdapter
        '
        Me.ProductsListTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderNosListTableAdapter
        '
        Me.WorkOrderNosListTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderStagesListTableAdapter
        '
        Me.WorkOrderStagesListTableAdapter.ClearBeforeFill = True
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeListForSkillMatrixBindingSource
        '
        Me.EmployeeListForSkillMatrixBindingSource.DataMember = "EmployeeListForSkillMatrix"
        Me.EmployeeListForSkillMatrixBindingSource.DataSource = Me.DataSetMaster
        '
        'EmployeeListForSkillMatrixTableAdapter
        '
        Me.EmployeeListForSkillMatrixTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager.FeedersTableAdapter = Nothing
        Me.TableAdapterManager.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager.MachinesTableAdapter = Nothing
        Me.TableAdapterManager.MasterListTableAdapter = Nothing
        Me.TableAdapterManager.MeasureUnitsForCompMasterTableAdapter = Nothing
        Me.TableAdapterManager.OperationActivityTableAdapter = Nothing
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
        Me.TableAdapterManager.TblProductConsumablesTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'EmployeelistComboBox
        '
        Me.EmployeelistComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeListForSkillMatrixBindingSource, "DisplayText", True))
        Me.EmployeelistComboBox.DataSource = Me.EmployeeListForSkillMatrixBindingSource
        Me.EmployeelistComboBox.DisplayMember = "DisplayText"
        Me.EmployeelistComboBox.FormattingEnabled = True
        Me.EmployeelistComboBox.Location = New System.Drawing.Point(78, 17)
        Me.EmployeelistComboBox.Name = "EmployeelistComboBox"
        Me.EmployeelistComboBox.Size = New System.Drawing.Size(200, 21)
        Me.EmployeelistComboBox.TabIndex = 0
        Me.EmployeelistComboBox.ValueMember = "UserLoginName"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(584, 175)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 63
        Me.Label1.Text = "Project"
        Me.Label1.Visible = False
        '
        'cmbProjects
        '
        Me.cmbProjects.DataSource = Me.ProjectsListBindingSource
        Me.cmbProjects.DisplayMember = "Tex"
        Me.cmbProjects.FormattingEnabled = True
        Me.cmbProjects.Location = New System.Drawing.Point(647, 172)
        Me.cmbProjects.Name = "cmbProjects"
        Me.cmbProjects.Size = New System.Drawing.Size(229, 21)
        Me.cmbProjects.TabIndex = 62
        Me.cmbProjects.ValueMember = "Val"
        Me.cmbProjects.Visible = False
        '
        'FrmFailureAnalysisforEmpID
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(946, 603)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbProjects)
        Me.Controls.Add(EmployeeLabel)
        Me.Controls.Add(Me.EmployeelistComboBox)
        Me.Controls.Add(Me.DateTimePickerToDate)
        Me.Controls.Add(Me.DateTimePickerFromDate)
        Me.Controls.Add(Me.chkViewSerialNbDetails)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.dgvYield)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtTimeTo)
        Me.Controls.Add(Me.txtTimeFrom)
        Me.Controls.Add(Me.cmbShift)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtToDate)
        Me.Controls.Add(Me.txtFromDate)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Chart1)
        Me.Controls.Add(Me.dgvQuery)
        Me.Controls.Add(Me.btnQuery)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cmbStage)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmbWorkOrder)
        Me.Controls.Add(Me.cmbProducts)
        Me.Controls.Add(Me.Label2)
        Me.Name = "FrmFailureAnalysisforEmpID"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Failure Analysis for Employee"
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderStagesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.WorkOrderNosListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeListForSkillMatrixBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents chkShowDetails As CheckBox
    Friend WithEvents DateTimePickerToDate As DateTimePicker
    Friend WithEvents DateTimePickerFromDate As DateTimePicker
    Friend WithEvents chkViewSerialNbDetails As CheckBox
    Friend WithEvents btnExport As Button
    Friend WithEvents dgvYield As DataGridView
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtTimeTo As TextBox
    Friend WithEvents txtTimeFrom As TextBox
    Friend WithEvents cmbShift As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtToDate As MaskedTextBox
    Friend WithEvents txtFromDate As MaskedTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Chart1 As DataVisualization.Charting.Chart
    Friend WithEvents dgvQuery As DataGridView
    Friend WithEvents btnQuery As Button
    Friend WithEvents rb3 As RadioButton
    Friend WithEvents Label3 As Label
    Friend WithEvents ProjectsListBindingSource As BindingSource
    Friend WithEvents DataSetReports As DataSetReports
    Friend WithEvents cmbStage As ComboBox
    Friend WithEvents WorkOrderStagesListBindingSource As BindingSource
    Friend WithEvents Label4 As Label
    Friend WithEvents ProjectsListTableAdapter As DataSetReportsTableAdapters.ProjectsListTableAdapter
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rb2 As RadioButton
    Friend WithEvents rb1 As RadioButton
    Friend WithEvents cmbWorkOrder As ComboBox
    Friend WithEvents WorkOrderNosListBindingSource As BindingSource
    Friend WithEvents cmbProducts As ComboBox
    Friend WithEvents ProductsListBindingSource As BindingSource
    Friend WithEvents Label2 As Label
    Friend WithEvents ProductsListTableAdapter As DataSetReportsTableAdapters.ProductsListTableAdapter
    Friend WithEvents WorkOrderNosListTableAdapter As DataSetReportsTableAdapters.WorkOrderNosListTableAdapter
    Friend WithEvents WorkOrderStagesListTableAdapter As DataSetReportsTableAdapters.WorkOrderStagesListTableAdapter
    Friend WithEvents DataSetMaster As DataSetMaster
    Friend WithEvents EmployeeListForSkillMatrixBindingSource As BindingSource
    Friend WithEvents EmployeeListForSkillMatrixTableAdapter As DataSetMasterTableAdapters.EmployeeListForSkillMatrixTableAdapter
    Friend WithEvents TableAdapterManager As DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents EmployeelistComboBox As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbProjects As ComboBox
End Class
