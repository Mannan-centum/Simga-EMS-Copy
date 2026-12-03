<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFailureAnalysis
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
        Me.cmbProjects = New System.Windows.Forms.ComboBox()
        Me.ProjectsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProjectsListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.ProjectsListTableAdapter()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.ProductsListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductsListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.ProductsListTableAdapter()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbWorkOrder = New System.Windows.Forms.ComboBox()
        Me.WorkOrderNosListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderNosListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderNosListTableAdapter()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbStage = New System.Windows.Forms.ComboBox()
        Me.WorkOrderStagesListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.WorkOrderStagesListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderStagesListTableAdapter()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkShowDetails = New System.Windows.Forms.CheckBox()
        Me.rb3 = New System.Windows.Forms.RadioButton()
        Me.rb2 = New System.Windows.Forms.RadioButton()
        Me.rb1 = New System.Windows.Forms.RadioButton()
        Me.btnQuery = New System.Windows.Forms.Button()
        Me.dgvQuery = New System.Windows.Forms.DataGridView()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtFromDate = New System.Windows.Forms.MaskedTextBox()
        Me.txtToDate = New System.Windows.Forms.MaskedTextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbShift = New System.Windows.Forms.ComboBox()
        Me.txtTimeFrom = New System.Windows.Forms.TextBox()
        Me.txtTimeTo = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.dgvYield = New System.Windows.Forms.DataGridView()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.chkViewSerialNbDetails = New System.Windows.Forms.CheckBox()
        Me.DateTimePickerFromDate = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerToDate = New System.Windows.Forms.DateTimePicker()
        CType(Me.ProjectsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderNosListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WorkOrderStagesListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbProjects
        '
        Me.cmbProjects.DataSource = Me.ProjectsListBindingSource
        Me.cmbProjects.DisplayMember = "Tex"
        Me.cmbProjects.FormattingEnabled = True
        Me.cmbProjects.Location = New System.Drawing.Point(81, 26)
        Me.cmbProjects.Name = "cmbProjects"
        Me.cmbProjects.Size = New System.Drawing.Size(229, 21)
        Me.cmbProjects.TabIndex = 0
        Me.cmbProjects.ValueMember = "Val"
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
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(18, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Project"
        '
        'ProjectsListTableAdapter
        '
        Me.ProjectsListTableAdapter.ClearBeforeFill = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Assembly"
        '
        'cmbProducts
        '
        Me.cmbProducts.DataSource = Me.ProductsListBindingSource
        Me.cmbProducts.DisplayMember = "Tex"
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(81, 53)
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
        'ProductsListTableAdapter
        '
        Me.ProductsListTableAdapter.ClearBeforeFill = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(341, 29)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Work Order"
        '
        'cmbWorkOrder
        '
        Me.cmbWorkOrder.DataSource = Me.WorkOrderNosListBindingSource
        Me.cmbWorkOrder.DisplayMember = "Tex"
        Me.cmbWorkOrder.FormattingEnabled = True
        Me.cmbWorkOrder.Location = New System.Drawing.Point(409, 26)
        Me.cmbWorkOrder.Name = "cmbWorkOrder"
        Me.cmbWorkOrder.Size = New System.Drawing.Size(197, 21)
        Me.cmbWorkOrder.TabIndex = 5
        Me.cmbWorkOrder.ValueMember = "Val"
        '
        'WorkOrderNosListBindingSource
        '
        Me.WorkOrderNosListBindingSource.DataMember = "WorkOrderNosList"
        Me.WorkOrderNosListBindingSource.DataSource = Me.DataSetReports
        '
        'WorkOrderNosListTableAdapter
        '
        Me.WorkOrderNosListTableAdapter.ClearBeforeFill = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(341, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Stage"
        '
        'cmbStage
        '
        Me.cmbStage.DataSource = Me.WorkOrderStagesListBindingSource
        Me.cmbStage.DisplayMember = "Tex"
        Me.cmbStage.FormattingEnabled = True
        Me.cmbStage.Location = New System.Drawing.Point(409, 53)
        Me.cmbStage.Name = "cmbStage"
        Me.cmbStage.Size = New System.Drawing.Size(197, 21)
        Me.cmbStage.TabIndex = 7
        Me.cmbStage.ValueMember = "Val"
        '
        'WorkOrderStagesListBindingSource
        '
        Me.WorkOrderStagesListBindingSource.DataMember = "WorkOrderStagesList"
        Me.WorkOrderStagesListBindingSource.DataSource = Me.DataSetReports
        '
        'WorkOrderStagesListTableAdapter
        '
        Me.WorkOrderStagesListTableAdapter.ClearBeforeFill = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkShowDetails)
        Me.GroupBox1.Controls.Add(Me.rb3)
        Me.GroupBox1.Controls.Add(Me.rb2)
        Me.GroupBox1.Controls.Add(Me.rb1)
        Me.GroupBox1.Location = New System.Drawing.Point(21, 83)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(526, 49)
        Me.GroupBox1.TabIndex = 8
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
        'btnQuery
        '
        Me.btnQuery.Location = New System.Drawing.Point(553, 138)
        Me.btnQuery.Name = "btnQuery"
        Me.btnQuery.Size = New System.Drawing.Size(75, 23)
        Me.btnQuery.TabIndex = 9
        Me.btnQuery.Text = "&Query"
        Me.btnQuery.UseVisualStyleBackColor = True
        '
        'dgvQuery
        '
        Me.dgvQuery.AllowUserToAddRows = False
        Me.dgvQuery.AllowUserToDeleteRows = False
        Me.dgvQuery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvQuery.Location = New System.Drawing.Point(21, 256)
        Me.dgvQuery.Name = "dgvQuery"
        Me.dgvQuery.ReadOnly = True
        Me.dgvQuery.Size = New System.Drawing.Size(382, 312)
        Me.dgvQuery.TabIndex = 10
        '
        'Chart1
        '
        ChartArea1.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend1)
        Me.Chart1.Location = New System.Drawing.Point(422, 256)
        Me.Chart1.Name = "Chart1"
        Me.Chart1.Size = New System.Drawing.Size(507, 312)
        Me.Chart1.TabIndex = 11
        Me.Chart1.Text = "Chart1"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(621, 29)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(33, 13)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "From:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(758, 29)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 13)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "To:"
        '
        'txtFromDate
        '
        Me.txtFromDate.Location = New System.Drawing.Point(660, 26)
        Me.txtFromDate.Mask = "00->LLL-0000"
        Me.txtFromDate.Name = "txtFromDate"
        Me.txtFromDate.Size = New System.Drawing.Size(92, 20)
        Me.txtFromDate.TabIndex = 14
        '
        'txtToDate
        '
        Me.txtToDate.Location = New System.Drawing.Point(787, 26)
        Me.txtToDate.Mask = "00->LLL-0000"
        Me.txtToDate.Name = "txtToDate"
        Me.txtToDate.Size = New System.Drawing.Size(92, 20)
        Me.txtToDate.TabIndex = 15
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(621, 56)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(31, 13)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "Shift:"
        '
        'cmbShift
        '
        Me.cmbShift.FormattingEnabled = True
        Me.cmbShift.Items.AddRange(New Object() {"(All)", "First", "Second", "Night"})
        Me.cmbShift.Location = New System.Drawing.Point(688, 53)
        Me.cmbShift.Name = "cmbShift"
        Me.cmbShift.Size = New System.Drawing.Size(64, 21)
        Me.cmbShift.TabIndex = 17
        '
        'txtTimeFrom
        '
        Me.txtTimeFrom.Location = New System.Drawing.Point(688, 80)
        Me.txtTimeFrom.Name = "txtTimeFrom"
        Me.txtTimeFrom.Size = New System.Drawing.Size(64, 20)
        Me.txtTimeFrom.TabIndex = 18
        '
        'txtTimeTo
        '
        Me.txtTimeTo.Location = New System.Drawing.Point(820, 80)
        Me.txtTimeTo.Name = "txtTimeTo"
        Me.txtTimeTo.Size = New System.Drawing.Size(59, 20)
        Me.txtTimeTo.TabIndex = 19
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(621, 83)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 13)
        Me.Label8.TabIndex = 20
        Me.Label8.Text = "Start Time:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(758, 83)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 13)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "End TIme:"
        '
        'dgvYield
        '
        Me.dgvYield.AllowUserToAddRows = False
        Me.dgvYield.AllowUserToDeleteRows = False
        Me.dgvYield.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvYield.Location = New System.Drawing.Point(21, 138)
        Me.dgvYield.Name = "dgvYield"
        Me.dgvYield.ReadOnly = True
        Me.dgvYield.RowHeadersWidth = 25
        Me.dgvYield.Size = New System.Drawing.Size(526, 107)
        Me.dgvYield.TabIndex = 22
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(553, 222)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(93, 23)
        Me.btnExport.TabIndex = 30
        Me.btnExport.Text = "&Export to Excel"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'chkViewSerialNbDetails
        '
        Me.chkViewSerialNbDetails.AutoSize = True
        Me.chkViewSerialNbDetails.Location = New System.Drawing.Point(250, 574)
        Me.chkViewSerialNbDetails.Name = "chkViewSerialNbDetails"
        Me.chkViewSerialNbDetails.Size = New System.Drawing.Size(153, 17)
        Me.chkViewSerialNbDetails.TabIndex = 31
        Me.chkViewSerialNbDetails.Text = "View Serial Number Details"
        Me.chkViewSerialNbDetails.UseVisualStyleBackColor = True
        '
        'DateTimePickerFromDate
        '
        Me.DateTimePickerFromDate.Location = New System.Drawing.Point(732, 26)
        Me.DateTimePickerFromDate.Name = "DateTimePickerFromDate"
        Me.DateTimePickerFromDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerFromDate.TabIndex = 32
        '
        'DateTimePickerToDate
        '
        Me.DateTimePickerToDate.Location = New System.Drawing.Point(859, 26)
        Me.DateTimePickerToDate.Name = "DateTimePickerToDate"
        Me.DateTimePickerToDate.Size = New System.Drawing.Size(20, 20)
        Me.DateTimePickerToDate.TabIndex = 33
        '
        'FrmFailureAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(941, 600)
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
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmbStage)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbWorkOrder)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cmbProducts)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbProjects)
        Me.Name = "FrmFailureAnalysis"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Failure Analysis"
        CType(Me.ProjectsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderNosListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WorkOrderStagesListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbProjects As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataSetReports As SigmaEms.DataSetReports
    Friend WithEvents ProjectsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectsListTableAdapter As SigmaEms.DataSetReportsTableAdapters.ProjectsListTableAdapter
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbProducts As System.Windows.Forms.ComboBox
    Friend WithEvents ProductsListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsListTableAdapter As SigmaEms.DataSetReportsTableAdapters.ProductsListTableAdapter
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbWorkOrder As System.Windows.Forms.ComboBox
    Friend WithEvents WorkOrderNosListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderNosListTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderNosListTableAdapter
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents cmbStage As System.Windows.Forms.ComboBox
    Friend WithEvents WorkOrderStagesListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents WorkOrderStagesListTableAdapter As SigmaEms.DataSetReportsTableAdapters.WorkOrderStagesListTableAdapter
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rb2 As System.Windows.Forms.RadioButton
    Friend WithEvents rb1 As System.Windows.Forms.RadioButton
    Friend WithEvents btnQuery As System.Windows.Forms.Button
    Friend WithEvents dgvQuery As System.Windows.Forms.DataGridView
    Friend WithEvents rb3 As System.Windows.Forms.RadioButton
    Friend WithEvents Chart1 As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtFromDate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtToDate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbShift As System.Windows.Forms.ComboBox
    Friend WithEvents txtTimeFrom As System.Windows.Forms.TextBox
    Friend WithEvents txtTimeTo As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents dgvYield As System.Windows.Forms.DataGridView
    Friend WithEvents chkShowDetails As System.Windows.Forms.CheckBox
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents chkViewSerialNbDetails As System.Windows.Forms.CheckBox
    Friend WithEvents DateTimePickerFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePickerToDate As System.Windows.Forms.DateTimePicker
End Class
