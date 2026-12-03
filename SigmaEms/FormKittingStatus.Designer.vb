<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKittingStatus
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormKittingStatus))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtUpdatedBy = New System.Windows.Forms.TextBox()
        Me.WorkOrderKittingStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPlanning = New SigmaEms.DataSetPlanning()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbLine = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbKittingStatus = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.btnUpdateStatus = New System.Windows.Forms.Button()
        Me.WOAdgv = New Zuby.ADGV.AdvancedDataGridView()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.GrpPlanning = New System.Windows.Forms.GroupBox()
        Me.GrpActual = New System.Windows.Forms.GroupBox()
        Me.GrpGraph = New System.Windows.Forms.GroupBox()
        Me.warehousecmb = New System.Windows.Forms.ComboBox()
        Me.ToDP = New System.Windows.Forms.DateTimePicker()
        Me.FromDP = New System.Windows.Forms.DateTimePicker()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.KittingStatus = New System.Windows.Forms.TabPage()
        Me.PlanTrend = New System.Windows.Forms.TabPage()
        Me.Plnvsact = New System.Windows.Forms.TabPage()
        Me.PlanAging = New System.Windows.Forms.TabPage()
        Me.KitAging = New System.Windows.Forms.TabPage()
        Me.KPI = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.BtnRefesh = New System.Windows.Forms.Button()
        Me.WorkOrderKittingStatusTableAdapter = New SigmaEms.DataSetPlanningTableAdapters.WorkOrderKittingStatusTableAdapter()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label12 = New System.Windows.Forms.Label()
        CType(Me.WorkOrderKittingStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WOAdgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrpPlanning.SuspendLayout()
        Me.GrpActual.SuspendLayout()
        Me.GrpGraph.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(114, 13)
        Me.Label1.TabIndex = 47
        Me.Label1.Text = "Kitting Start Date ERM"
        '
        'txtUpdatedBy
        '
        Me.txtUpdatedBy.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderKittingStatusBindingSource, "DateUpdatedBy", True))
        Me.txtUpdatedBy.Location = New System.Drawing.Point(130, 73)
        Me.txtUpdatedBy.Name = "txtUpdatedBy"
        Me.txtUpdatedBy.ReadOnly = True
        Me.txtUpdatedBy.Size = New System.Drawing.Size(165, 20)
        Me.txtUpdatedBy.TabIndex = 48
        '
        'WorkOrderKittingStatusBindingSource
        '
        Me.WorkOrderKittingStatusBindingSource.DataMember = "WorkOrderKittingStatus"
        Me.WorkOrderKittingStatusBindingSource.DataSource = Me.DataSetPlanning
        '
        'DataSetPlanning
        '
        Me.DataSetPlanning.DataSetName = "DataSetPlanning"
        Me.DataSetPlanning.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderKittingStatusBindingSource, "KitStartDateERM", True))
        Me.DateTimePicker1.Location = New System.Drawing.Point(130, 19)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(165, 20)
        Me.DateTimePicker1.TabIndex = 49
        Me.DateTimePicker1.Value = New Date(2024, 9, 28, 10, 52, 28, 0)
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(97, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(27, 13)
        Me.Label2.TabIndex = 50
        Me.Label2.Text = "Line"
        '
        'cmbLine
        '
        Me.cmbLine.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderKittingStatusBindingSource, "Line", True))
        Me.cmbLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLine.FormattingEnabled = True
        Me.cmbLine.Items.AddRange(New Object() {"Line-2", "Line-3", "Line-4", "Line-5", "PTH", "Backend", "MSD", "PROG", "Not Required"})
        Me.cmbLine.Location = New System.Drawing.Point(130, 46)
        Me.cmbLine.Name = "cmbLine"
        Me.cmbLine.Size = New System.Drawing.Size(121, 21)
        Me.cmbLine.TabIndex = 51
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(34, 76)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 13)
        Me.Label3.TabIndex = 52
        Me.Label3.Text = "Date Updated By"
        '
        'cmbKittingStatus
        '
        Me.cmbKittingStatus.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderKittingStatusBindingSource, "KittingStatus", True))
        Me.cmbKittingStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKittingStatus.FormattingEnabled = True
        Me.cmbKittingStatus.Items.AddRange(New Object() {"Moved", "Under Progress", "Need To Start", "Ready With Official Shortage", "Ready-Yet To Pick From Production"})
        Me.cmbKittingStatus.Location = New System.Drawing.Point(118, 19)
        Me.cmbKittingStatus.Name = "cmbKittingStatus"
        Me.cmbKittingStatus.Size = New System.Drawing.Size(165, 21)
        Me.cmbKittingStatus.TabIndex = 54
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(43, 22)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 13)
        Me.Label4.TabIndex = 53
        Me.Label4.Text = "Kitting Status"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(15, 49)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 13)
        Me.Label5.TabIndex = 56
        Me.Label5.Text = "Status Updated By"
        '
        'txtStatus
        '
        Me.txtStatus.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderKittingStatusBindingSource, "StatusUpdatedBy", True))
        Me.txtStatus.Location = New System.Drawing.Point(118, 46)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.ReadOnly = True
        Me.txtStatus.Size = New System.Drawing.Size(165, 20)
        Me.txtStatus.TabIndex = 55
        '
        'btnUpdateStatus
        '
        Me.btnUpdateStatus.Location = New System.Drawing.Point(15, 580)
        Me.btnUpdateStatus.Name = "btnUpdateStatus"
        Me.btnUpdateStatus.Size = New System.Drawing.Size(188, 23)
        Me.btnUpdateStatus.TabIndex = 57
        Me.btnUpdateStatus.Text = "Update Status For"
        Me.btnUpdateStatus.UseVisualStyleBackColor = True
        '
        'WOAdgv
        '
        Me.WOAdgv.AllowUserToAddRows = False
        Me.WOAdgv.AllowUserToDeleteRows = False
        Me.WOAdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.WOAdgv.FilterAndSortEnabled = True
        Me.WOAdgv.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.WOAdgv.Location = New System.Drawing.Point(12, 12)
        Me.WOAdgv.MaxFilterButtonImageHeight = 23
        Me.WOAdgv.Name = "WOAdgv"
        Me.WOAdgv.ReadOnly = True
        Me.WOAdgv.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.WOAdgv.Size = New System.Drawing.Size(1184, 316)
        Me.WOAdgv.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.WOAdgv.TabIndex = 58
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(209, 580)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(107, 23)
        Me.btnExport.TabIndex = 59
        Me.btnExport.Text = "Export To Excel"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'GrpPlanning
        '
        Me.GrpPlanning.Controls.Add(Me.DateTimePicker1)
        Me.GrpPlanning.Controls.Add(Me.Label1)
        Me.GrpPlanning.Controls.Add(Me.txtUpdatedBy)
        Me.GrpPlanning.Controls.Add(Me.Label2)
        Me.GrpPlanning.Controls.Add(Me.cmbLine)
        Me.GrpPlanning.Controls.Add(Me.Label3)
        Me.GrpPlanning.Location = New System.Drawing.Point(12, 394)
        Me.GrpPlanning.Name = "GrpPlanning"
        Me.GrpPlanning.Size = New System.Drawing.Size(307, 101)
        Me.GrpPlanning.TabIndex = 60
        Me.GrpPlanning.TabStop = False
        Me.GrpPlanning.Text = "Plan"
        '
        'GrpActual
        '
        Me.GrpActual.Controls.Add(Me.cmbKittingStatus)
        Me.GrpActual.Controls.Add(Me.Label4)
        Me.GrpActual.Controls.Add(Me.txtStatus)
        Me.GrpActual.Controls.Add(Me.Label5)
        Me.GrpActual.Location = New System.Drawing.Point(15, 501)
        Me.GrpActual.Name = "GrpActual"
        Me.GrpActual.Size = New System.Drawing.Size(304, 73)
        Me.GrpActual.TabIndex = 61
        Me.GrpActual.TabStop = False
        Me.GrpActual.Text = "Actual"
        '
        'GrpGraph
        '
        Me.GrpGraph.Controls.Add(Me.warehousecmb)
        Me.GrpGraph.Controls.Add(Me.ToDP)
        Me.GrpGraph.Controls.Add(Me.FromDP)
        Me.GrpGraph.Controls.Add(Me.TabControl1)
        Me.GrpGraph.Location = New System.Drawing.Point(325, 339)
        Me.GrpGraph.Name = "GrpGraph"
        Me.GrpGraph.Size = New System.Drawing.Size(642, 338)
        Me.GrpGraph.TabIndex = 62
        Me.GrpGraph.TabStop = False
        Me.GrpGraph.Text = "Summary For Above Table"
        '
        'warehousecmb
        '
        Me.warehousecmb.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderKittingStatusBindingSource, "Line", True))
        Me.warehousecmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.warehousecmb.FormattingEnabled = True
        Me.warehousecmb.Items.AddRange(New Object() {"", "EWP", "EFG"})
        Me.warehousecmb.Location = New System.Drawing.Point(454, -1)
        Me.warehousecmb.Name = "warehousecmb"
        Me.warehousecmb.Size = New System.Drawing.Size(121, 21)
        Me.warehousecmb.TabIndex = 53
        '
        'ToDP
        '
        Me.ToDP.Location = New System.Drawing.Point(312, 0)
        Me.ToDP.Name = "ToDP"
        Me.ToDP.Size = New System.Drawing.Size(136, 20)
        Me.ToDP.TabIndex = 2
        '
        'FromDP
        '
        Me.FromDP.Location = New System.Drawing.Point(161, 0)
        Me.FromDP.Name = "FromDP"
        Me.FromDP.Size = New System.Drawing.Size(136, 20)
        Me.FromDP.TabIndex = 1
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.KittingStatus)
        Me.TabControl1.Controls.Add(Me.PlanTrend)
        Me.TabControl1.Controls.Add(Me.Plnvsact)
        Me.TabControl1.Controls.Add(Me.PlanAging)
        Me.TabControl1.Controls.Add(Me.KitAging)
        Me.TabControl1.Controls.Add(Me.KPI)
        Me.TabControl1.Location = New System.Drawing.Point(6, 19)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(630, 313)
        Me.TabControl1.TabIndex = 0
        '
        'KittingStatus
        '
        Me.KittingStatus.Location = New System.Drawing.Point(4, 22)
        Me.KittingStatus.Name = "KittingStatus"
        Me.KittingStatus.Padding = New System.Windows.Forms.Padding(3)
        Me.KittingStatus.Size = New System.Drawing.Size(622, 287)
        Me.KittingStatus.TabIndex = 0
        Me.KittingStatus.Text = "Kitting Status"
        Me.KittingStatus.UseVisualStyleBackColor = True
        '
        'PlanTrend
        '
        Me.PlanTrend.Location = New System.Drawing.Point(4, 22)
        Me.PlanTrend.Name = "PlanTrend"
        Me.PlanTrend.Padding = New System.Windows.Forms.Padding(3)
        Me.PlanTrend.Size = New System.Drawing.Size(622, 287)
        Me.PlanTrend.TabIndex = 1
        Me.PlanTrend.Text = "Plan Trend"
        Me.PlanTrend.UseVisualStyleBackColor = True
        '
        'Plnvsact
        '
        Me.Plnvsact.Location = New System.Drawing.Point(4, 22)
        Me.Plnvsact.Name = "Plnvsact"
        Me.Plnvsact.Size = New System.Drawing.Size(622, 287)
        Me.Plnvsact.TabIndex = 2
        Me.Plnvsact.Text = "Plan vs actual"
        Me.Plnvsact.UseVisualStyleBackColor = True
        '
        'PlanAging
        '
        Me.PlanAging.Location = New System.Drawing.Point(4, 22)
        Me.PlanAging.Name = "PlanAging"
        Me.PlanAging.Size = New System.Drawing.Size(622, 287)
        Me.PlanAging.TabIndex = 3
        Me.PlanAging.Text = "Plan-Not Sceduled Aging"
        Me.PlanAging.UseVisualStyleBackColor = True
        '
        'KitAging
        '
        Me.KitAging.Location = New System.Drawing.Point(4, 22)
        Me.KitAging.Name = "KitAging"
        Me.KitAging.Size = New System.Drawing.Size(622, 287)
        Me.KitAging.TabIndex = 4
        Me.KitAging.Text = "Kit Aging"
        Me.KitAging.UseVisualStyleBackColor = True
        '
        'KPI
        '
        Me.KPI.Location = New System.Drawing.Point(4, 22)
        Me.KPI.Name = "KPI"
        Me.KPI.Size = New System.Drawing.Size(622, 287)
        Me.KPI.TabIndex = 5
        Me.KPI.Text = "KPI"
        Me.KPI.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Location = New System.Drawing.Point(973, 384)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(175, 190)
        Me.GroupBox1.TabIndex = 63
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Plan Date Not Updated For"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(3, 147)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(125, 33)
        Me.Label10.TabIndex = 55
        Me.Label10.Text = "Label10"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(9, 134)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(28, 13)
        Me.Label11.TabIndex = 56
        Me.Label11.Text = "EFG"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(3, 95)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(108, 33)
        Me.Label9.TabIndex = 1
        Me.Label9.Text = "Label9"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(6, 79)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(32, 13)
        Me.Label8.TabIndex = 54
        Me.Label8.Text = "EWP"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(6, 56)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(66, 13)
        Me.Label7.TabIndex = 53
        Me.Label7.Text = "WorkOrder's"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(3, 16)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(108, 33)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Label6"
        '
        'BtnRefesh
        '
        Me.BtnRefesh.Location = New System.Drawing.Point(1120, 339)
        Me.BtnRefesh.Name = "BtnRefesh"
        Me.BtnRefesh.Size = New System.Drawing.Size(75, 23)
        Me.BtnRefesh.TabIndex = 64
        Me.BtnRefesh.Text = "Refresh Data"
        Me.BtnRefesh.UseVisualStyleBackColor = True
        '
        'WorkOrderKittingStatusTableAdapter
        '
        Me.WorkOrderKittingStatusTableAdapter.ClearBeforeFill = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(973, 339)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(128, 23)
        Me.Button1.TabIndex = 66
        Me.Button1.Text = "Check Shortages"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(12, 339)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(32, 13)
        Me.Label12.TabIndex = 57
        Me.Label12.Text = "EWP"
        '
        'FormKittingStatus
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1208, 681)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.BtnRefesh)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GrpGraph)
        Me.Controls.Add(Me.GrpPlanning)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.WOAdgv)
        Me.Controls.Add(Me.btnUpdateStatus)
        Me.Controls.Add(Me.GrpActual)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormKittingStatus"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Kitting Status Tracker"
        CType(Me.WorkOrderKittingStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WOAdgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrpPlanning.ResumeLayout(False)
        Me.GrpPlanning.PerformLayout()
        Me.GrpActual.ResumeLayout(False)
        Me.GrpActual.PerformLayout()
        Me.GrpGraph.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents txtUpdatedBy As TextBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents WorkOrderKittingStatusBindingSource As BindingSource
    Friend WithEvents DataSetPlanning As DataSetPlanning
    Friend WithEvents WorkOrderKittingStatusTableAdapter As DataSetPlanningTableAdapters.WorkOrderKittingStatusTableAdapter
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbLine As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbKittingStatus As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents btnUpdateStatus As Button
    Friend WithEvents WOAdgv As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents btnExport As Button
    Friend WithEvents GrpPlanning As GroupBox
    Friend WithEvents GrpActual As GroupBox
    Friend WithEvents GrpGraph As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents BtnRefesh As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents KittingStatus As TabPage
    Friend WithEvents PlanTrend As TabPage
    Friend WithEvents Plnvsact As TabPage
    Friend WithEvents PlanAging As TabPage
    Friend WithEvents KitAging As TabPage
    Friend WithEvents Button1 As Button
    Friend WithEvents FromDP As DateTimePicker
    Friend WithEvents ToDP As DateTimePicker
    Friend WithEvents Label12 As Label
    Friend WithEvents warehousecmb As ComboBox
    Friend WithEvents KPI As TabPage
End Class
