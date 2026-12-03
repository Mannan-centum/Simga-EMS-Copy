<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FailureAnalysisG09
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
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Me.cmbWorkOrder = New System.Windows.Forms.ComboBox()
        Me.WorkOrderDatasourceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.G09analysis = New SigmaEms.DataSetG09FailureAnalysis()
        Me.cmbStage = New System.Windows.Forms.ComboBox()
        Me.StageDatasourceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.ProductListDatasourceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.cmbProjects = New System.Windows.Forms.ComboBox()
        Me.ProjectListDatasourceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DateTimePickerToDate = New System.Windows.Forms.DateTimePicker()
        Me.txtToDate = New System.Windows.Forms.MaskedTextBox()
        Me.DateTimePickerFromDate = New System.Windows.Forms.DateTimePicker()
        Me.txtFromDate = New System.Windows.Forms.MaskedTextBox()
        Me.txtTimeTo = New System.Windows.Forms.TextBox()
        Me.txtTimeFrom = New System.Windows.Forms.TextBox()
        Me.cmbShift = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkShowDetails = New System.Windows.Forms.CheckBox()
        Me.rb3 = New System.Windows.Forms.RadioButton()
        Me.rb2 = New System.Windows.Forms.RadioButton()
        Me.rb1 = New System.Windows.Forms.RadioButton()
        Me.dgvYield = New System.Windows.Forms.DataGridView()
        Me.ParameterValue = New System.Windows.Forms.ComboBox()
        Me.btnQuery = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.dgvQuery = New System.Windows.Forms.DataGridView()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.ProjectListDatasourceTableAdapter = New SigmaEms.DataSetG09FailureAnalysisTableAdapters.ProjectListDataSourceTableAdapter()
        Me.WorkOrderDatasourceTableAdapter = New SigmaEms.DataSetG09FailureAnalysisTableAdapters.WorkOrderDatasourceTableAdapter()
        Me.ProductListDatasourceTableAdapter = New SigmaEms.DataSetG09FailureAnalysisTableAdapters.ProductListDatasourceTableAdapter()
        Me.StageDatasourceTableAdapter = New SigmaEms.DataSetG09FailureAnalysisTableAdapters.StageDatasourceTableAdapter()
        Me.chkViewSerialNbDetails = New System.Windows.Forms.CheckBox()
        Me.LblTester = New System.Windows.Forms.Label()
        Me.Defectcode = New System.Windows.Forms.TextBox()
        CType(Me.WorkOrderDatasourceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.G09analysis, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StageDatasourceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductListDatasourceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectListDatasourceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbWorkOrder
        '
        Me.cmbWorkOrder.DataSource = Me.WorkOrderDatasourceBindingSource
        Me.cmbWorkOrder.DisplayMember = "Tex"
        Me.cmbWorkOrder.FormattingEnabled = True
        Me.cmbWorkOrder.Location = New System.Drawing.Point(345, 15)
        Me.cmbWorkOrder.Name = "cmbWorkOrder"
        Me.cmbWorkOrder.Size = New System.Drawing.Size(186, 21)
        Me.cmbWorkOrder.TabIndex = 45
        Me.cmbWorkOrder.ValueMember = "Val"
        '
        'WorkOrderDatasourceBindingSource
        '
        Me.WorkOrderDatasourceBindingSource.DataMember = "WorkOrderDatasource"
        Me.WorkOrderDatasourceBindingSource.DataSource = Me.G09analysis
        '
        'G09analysis
        '
        Me.G09analysis.DataSetName = "G09analysis"
        Me.G09analysis.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'cmbStage
        '
        Me.cmbStage.DataSource = Me.StageDatasourceBindingSource
        Me.cmbStage.DisplayMember = "Tex"
        Me.cmbStage.FormattingEnabled = True
        Me.cmbStage.Location = New System.Drawing.Point(345, 58)
        Me.cmbStage.Name = "cmbStage"
        Me.cmbStage.Size = New System.Drawing.Size(189, 21)
        Me.cmbStage.TabIndex = 44
        Me.cmbStage.ValueMember = "Val"
        '
        'StageDatasourceBindingSource
        '
        Me.StageDatasourceBindingSource.DataMember = "StageDatasource"
        Me.StageDatasourceBindingSource.DataSource = Me.G09analysis
        '
        'cmbProducts
        '
        Me.cmbProducts.DataSource = Me.ProductListDatasourceBindingSource
        Me.cmbProducts.DisplayMember = "Tex"
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(63, 56)
        Me.cmbProducts.Name = "cmbProducts"
        Me.cmbProducts.Size = New System.Drawing.Size(209, 21)
        Me.cmbProducts.TabIndex = 43
        Me.cmbProducts.ValueMember = "Val"
        '
        'ProductListDatasourceBindingSource
        '
        Me.ProductListDatasourceBindingSource.DataMember = "ProductListDatasource"
        Me.ProductListDatasourceBindingSource.DataSource = Me.G09analysis
        '
        'cmbProjects
        '
        Me.cmbProjects.DataSource = Me.ProjectListDatasourceBindingSource
        Me.cmbProjects.DisplayMember = "Tex"
        Me.cmbProjects.FormattingEnabled = True
        Me.cmbProjects.Location = New System.Drawing.Point(63, 15)
        Me.cmbProjects.Name = "cmbProjects"
        Me.cmbProjects.Size = New System.Drawing.Size(209, 21)
        Me.cmbProjects.TabIndex = 42
        Me.cmbProjects.ValueMember = "Val"
        '
        'ProjectListDatasourceBindingSource
        '
        Me.ProjectListDatasourceBindingSource.DataMember = "ProjectListDatasource"
        Me.ProjectListDatasourceBindingSource.DataSource = Me.G09analysis
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(289, 58)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 41
        Me.Label4.Text = "Stage"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(280, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 40
        Me.Label3.Text = "Work Order"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(1, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 13)
        Me.Label2.TabIndex = 39
        Me.Label2.Text = "Assembly"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(14, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 38
        Me.Label1.Text = "Project"
        '
        'DateTimePickerToDate
        '
        Me.DateTimePickerToDate.Location = New System.Drawing.Point(828, 15)
        Me.DateTimePickerToDate.Name = "DateTimePickerToDate"
        Me.DateTimePickerToDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerToDate.TabIndex = 60
        '
        'txtToDate
        '
        Me.txtToDate.Location = New System.Drawing.Point(756, 15)
        Me.txtToDate.Mask = "00->LLL-0000"
        Me.txtToDate.Name = "txtToDate"
        Me.txtToDate.Size = New System.Drawing.Size(92, 20)
        Me.txtToDate.TabIndex = 59
        '
        'DateTimePickerFromDate
        '
        Me.DateTimePickerFromDate.Location = New System.Drawing.Point(665, 14)
        Me.DateTimePickerFromDate.Name = "DateTimePickerFromDate"
        Me.DateTimePickerFromDate.Size = New System.Drawing.Size(19, 20)
        Me.DateTimePickerFromDate.TabIndex = 58
        '
        'txtFromDate
        '
        Me.txtFromDate.Location = New System.Drawing.Point(593, 15)
        Me.txtFromDate.Mask = "00->LLL-0000"
        Me.txtFromDate.Name = "txtFromDate"
        Me.txtFromDate.Size = New System.Drawing.Size(92, 20)
        Me.txtFromDate.TabIndex = 57
        '
        'txtTimeTo
        '
        Me.txtTimeTo.Location = New System.Drawing.Point(763, 91)
        Me.txtTimeTo.Name = "txtTimeTo"
        Me.txtTimeTo.Size = New System.Drawing.Size(59, 20)
        Me.txtTimeTo.TabIndex = 56
        '
        'txtTimeFrom
        '
        Me.txtTimeFrom.Location = New System.Drawing.Point(621, 91)
        Me.txtTimeFrom.Name = "txtTimeFrom"
        Me.txtTimeFrom.Size = New System.Drawing.Size(64, 20)
        Me.txtTimeFrom.TabIndex = 55
        '
        'cmbShift
        '
        Me.cmbShift.FormattingEnabled = True
        Me.cmbShift.Items.AddRange(New Object() {"(All)", "First", "Second", "Night"})
        Me.cmbShift.Location = New System.Drawing.Point(599, 51)
        Me.cmbShift.Name = "cmbShift"
        Me.cmbShift.Size = New System.Drawing.Size(90, 21)
        Me.cmbShift.TabIndex = 54
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(693, 91)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 13)
        Me.Label9.TabIndex = 53
        Me.Label9.Text = "End TIme:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(562, 91)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 13)
        Me.Label8.TabIndex = 52
        Me.Label8.Text = "Start Time:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(557, 55)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(31, 13)
        Me.Label7.TabIndex = 51
        Me.Label7.Text = "Shift:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(719, 15)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 13)
        Me.Label6.TabIndex = 50
        Me.Label6.Text = "To:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(554, 17)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(33, 13)
        Me.Label5.TabIndex = 49
        Me.Label5.Text = "From:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkShowDetails)
        Me.GroupBox1.Controls.Add(Me.rb3)
        Me.GroupBox1.Controls.Add(Me.rb2)
        Me.GroupBox1.Controls.Add(Me.rb1)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 91)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(526, 49)
        Me.GroupBox1.TabIndex = 61
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Query Type"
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
        'dgvYield
        '
        Me.dgvYield.AllowUserToAddRows = False
        Me.dgvYield.AllowUserToDeleteRows = False
        Me.dgvYield.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvYield.Location = New System.Drawing.Point(4, 146)
        Me.dgvYield.Name = "dgvYield"
        Me.dgvYield.ReadOnly = True
        Me.dgvYield.RowHeadersWidth = 25
        Me.dgvYield.Size = New System.Drawing.Size(526, 107)
        Me.dgvYield.TabIndex = 62
        '
        'ParameterValue
        '
        Me.ParameterValue.FormattingEnabled = True
        Me.ParameterValue.Items.AddRange(New Object() {"2A", "2B"})
        Me.ParameterValue.Location = New System.Drawing.Point(696, 202)
        Me.ParameterValue.Margin = New System.Windows.Forms.Padding(2)
        Me.ParameterValue.Name = "ParameterValue"
        Me.ParameterValue.Size = New System.Drawing.Size(82, 21)
        Me.ParameterValue.TabIndex = 65
        '
        'btnQuery
        '
        Me.btnQuery.Location = New System.Drawing.Point(545, 146)
        Me.btnQuery.Name = "btnQuery"
        Me.btnQuery.Size = New System.Drawing.Size(75, 23)
        Me.btnQuery.TabIndex = 64
        Me.btnQuery.Text = "&Query"
        Me.btnQuery.UseVisualStyleBackColor = True
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(545, 221)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(93, 23)
        Me.btnExport.TabIndex = 63
        Me.btnExport.Text = "&Export to Excel"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'dgvQuery
        '
        Me.dgvQuery.AllowUserToAddRows = False
        Me.dgvQuery.AllowUserToDeleteRows = False
        Me.dgvQuery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvQuery.Location = New System.Drawing.Point(4, 260)
        Me.dgvQuery.Name = "dgvQuery"
        Me.dgvQuery.ReadOnly = True
        Me.dgvQuery.RowHeadersWidth = 62
        Me.dgvQuery.Size = New System.Drawing.Size(382, 312)
        Me.dgvQuery.TabIndex = 66
        '
        'Chart1
        '
        ChartArea1.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend1)
        Me.Chart1.Location = New System.Drawing.Point(392, 260)
        Me.Chart1.Name = "Chart1"
        Me.Chart1.Size = New System.Drawing.Size(472, 312)
        Me.Chart1.TabIndex = 67
        Me.Chart1.Text = "Chart1"
        '
        'ProjectListDatasourceTableAdapter
        '
        Me.ProjectListDatasourceTableAdapter.ClearBeforeFill = True
        '
        'WorkOrderDatasourceTableAdapter
        '
        Me.WorkOrderDatasourceTableAdapter.ClearBeforeFill = True
        '
        'ProductListDatasourceTableAdapter
        '
        Me.ProductListDatasourceTableAdapter.ClearBeforeFill = True
        '
        'StageDatasourceTableAdapter
        '
        Me.StageDatasourceTableAdapter.ClearBeforeFill = True
        '
        'chkViewSerialNbDetails
        '
        Me.chkViewSerialNbDetails.AutoSize = True
        Me.chkViewSerialNbDetails.Location = New System.Drawing.Point(337, 586)
        Me.chkViewSerialNbDetails.Name = "chkViewSerialNbDetails"
        Me.chkViewSerialNbDetails.Size = New System.Drawing.Size(153, 17)
        Me.chkViewSerialNbDetails.TabIndex = 68
        Me.chkViewSerialNbDetails.Text = "View Serial Number Details"
        Me.chkViewSerialNbDetails.UseVisualStyleBackColor = True
        '
        'LblTester
        '
        Me.LblTester.AutoSize = True
        Me.LblTester.Location = New System.Drawing.Point(647, 154)
        Me.LblTester.Name = "LblTester"
        Me.LblTester.Size = New System.Drawing.Size(37, 13)
        Me.LblTester.TabIndex = 69
        Me.LblTester.Text = "Tester"
        '
        'Defectcode
        '
        Me.Defectcode.Location = New System.Drawing.Point(690, 154)
        Me.Defectcode.Name = "Defectcode"
        Me.Defectcode.Size = New System.Drawing.Size(100, 20)
        Me.Defectcode.TabIndex = 70
        '
        'FailureAnalysisG09
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(873, 623)
        Me.Controls.Add(Me.Defectcode)
        Me.Controls.Add(Me.LblTester)
        Me.Controls.Add(Me.chkViewSerialNbDetails)
        Me.Controls.Add(Me.Chart1)
        Me.Controls.Add(Me.dgvQuery)
        Me.Controls.Add(Me.ParameterValue)
        Me.Controls.Add(Me.btnQuery)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.dgvYield)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.DateTimePickerToDate)
        Me.Controls.Add(Me.txtToDate)
        Me.Controls.Add(Me.DateTimePickerFromDate)
        Me.Controls.Add(Me.txtFromDate)
        Me.Controls.Add(Me.txtTimeTo)
        Me.Controls.Add(Me.txtTimeFrom)
        Me.Controls.Add(Me.cmbShift)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cmbWorkOrder)
        Me.Controls.Add(Me.cmbStage)
        Me.Controls.Add(Me.cmbProducts)
        Me.Controls.Add(Me.cmbProjects)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FailureAnalysisG09"
        Me.Text = "Failure Analysis G09"
        CType(Me.WorkOrderDatasourceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.G09analysis, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StageDatasourceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductListDatasourceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectListDatasourceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbWorkOrder As ComboBox
    Friend WithEvents cmbStage As ComboBox
    Friend WithEvents cmbProducts As ComboBox
    Friend WithEvents cmbProjects As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DateTimePickerToDate As DateTimePicker
    Friend WithEvents txtToDate As MaskedTextBox
    Friend WithEvents DateTimePickerFromDate As DateTimePicker
    Friend WithEvents txtFromDate As MaskedTextBox
    Friend WithEvents txtTimeTo As TextBox
    Friend WithEvents txtTimeFrom As TextBox
    Friend WithEvents cmbShift As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents chkShowDetails As CheckBox
    Friend WithEvents rb3 As RadioButton
    Friend WithEvents rb2 As RadioButton
    Friend WithEvents rb1 As RadioButton
    Friend WithEvents dgvYield As DataGridView
    Friend WithEvents ParameterValue As ComboBox
    Friend WithEvents btnQuery As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents dgvQuery As DataGridView
    Friend WithEvents Chart1 As DataVisualization.Charting.Chart
    Friend WithEvents G09analysis As DataSetG09FailureAnalysis
    Friend WithEvents ProjectListDatasourceBindingSource As BindingSource
    Friend WithEvents ProjectListDatasourceTableAdapter As DataSetG09FailureAnalysisTableAdapters.ProjectListDataSourceTableAdapter
    Friend WithEvents WorkOrderDatasourceBindingSource As BindingSource
    Friend WithEvents WorkOrderDatasourceTableAdapter As DataSetG09FailureAnalysisTableAdapters.WorkOrderDatasourceTableAdapter
    Friend WithEvents StageDatasourceBindingSource As BindingSource
    Friend WithEvents ProductListDatasourceBindingSource As BindingSource
    Friend WithEvents ProductListDatasourceTableAdapter As DataSetG09FailureAnalysisTableAdapters.ProductListDatasourceTableAdapter
    Friend WithEvents StageDatasourceTableAdapter As DataSetG09FailureAnalysisTableAdapters.StageDatasourceTableAdapter
    Friend WithEvents chkViewSerialNbDetails As CheckBox
    Friend WithEvents LblTester As Label
    Friend WithEvents Defectcode As TextBox
End Class
