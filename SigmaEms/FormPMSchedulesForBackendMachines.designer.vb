<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PM_Schedules_For_Backend_Machines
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.PMSchedulesDatagridview = New System.Windows.Forms.DataGridView()
        Me.ScheduledYear = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MachineName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JanPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JanActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FebPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FebActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MarPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MarActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AprPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AprActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MayPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MayActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JunPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JunActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JulyPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JulyActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AugPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AugActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SepPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SepActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OctPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OctActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NovPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NovActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DecPlan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DecActual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Export_Excel = New System.Windows.Forms.Button()
        Me.btnExportToExcel = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnUploadData = New System.Windows.Forms.Button()
        Me.txtscheuledyear = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.PMSchedulesDatagridview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PMSchedulesDatagridview
        '
        Me.PMSchedulesDatagridview.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PMSchedulesDatagridview.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.PMSchedulesDatagridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PMSchedulesDatagridview.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ScheduledYear, Me.MachineName, Me.JanPlan, Me.JanActual, Me.FebPlan, Me.FebActual, Me.MarPlan, Me.MarActual, Me.AprPlan, Me.AprActual, Me.MayPlan, Me.MayActual, Me.JunPlan, Me.JunActual, Me.JulyPlan, Me.JulyActual, Me.AugPlan, Me.AugActual, Me.SepPlan, Me.SepActual, Me.OctPlan, Me.OctActual, Me.NovPlan, Me.NovActual, Me.DecPlan, Me.DecActual})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.PMSchedulesDatagridview.DefaultCellStyle = DataGridViewCellStyle2
        Me.PMSchedulesDatagridview.Location = New System.Drawing.Point(3, 116)
        Me.PMSchedulesDatagridview.Name = "PMSchedulesDatagridview"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PMSchedulesDatagridview.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.PMSchedulesDatagridview.Size = New System.Drawing.Size(1266, 563)
        Me.PMSchedulesDatagridview.TabIndex = 1
        '
        'ScheduledYear
        '
        Me.ScheduledYear.HeaderText = "ScheduledYear"
        Me.ScheduledYear.Name = "ScheduledYear"
        '
        'MachineName
        '
        Me.MachineName.HeaderText = "Machine Name"
        Me.MachineName.Name = "MachineName"
        Me.MachineName.ReadOnly = True
        Me.MachineName.Width = 220
        '
        'JanPlan
        '
        Me.JanPlan.HeaderText = "Jan-Plan"
        Me.JanPlan.Name = "JanPlan"
        Me.JanPlan.ReadOnly = True
        '
        'JanActual
        '
        Me.JanActual.HeaderText = "Jan-Actual"
        Me.JanActual.Name = "JanActual"
        '
        'FebPlan
        '
        Me.FebPlan.HeaderText = "Feb-Plan"
        Me.FebPlan.Name = "FebPlan"
        Me.FebPlan.ReadOnly = True
        '
        'FebActual
        '
        Me.FebActual.HeaderText = "Feb-Actual"
        Me.FebActual.Name = "FebActual"
        '
        'MarPlan
        '
        Me.MarPlan.HeaderText = "Mar-Plan"
        Me.MarPlan.Name = "MarPlan"
        Me.MarPlan.ReadOnly = True
        '
        'MarActual
        '
        Me.MarActual.HeaderText = "Mar-Actual"
        Me.MarActual.Name = "MarActual"
        '
        'AprPlan
        '
        Me.AprPlan.HeaderText = "Apr-Plan"
        Me.AprPlan.Name = "AprPlan"
        Me.AprPlan.ReadOnly = True
        '
        'AprActual
        '
        Me.AprActual.HeaderText = "Apr-Actual"
        Me.AprActual.Name = "AprActual"
        '
        'MayPlan
        '
        Me.MayPlan.HeaderText = "May-Plan"
        Me.MayPlan.Name = "MayPlan"
        Me.MayPlan.ReadOnly = True
        '
        'MayActual
        '
        Me.MayActual.HeaderText = "May-Actual"
        Me.MayActual.Name = "MayActual"
        '
        'JunPlan
        '
        Me.JunPlan.HeaderText = "Jun-Plan"
        Me.JunPlan.Name = "JunPlan"
        Me.JunPlan.ReadOnly = True
        '
        'JunActual
        '
        Me.JunActual.HeaderText = "Jun-Actual"
        Me.JunActual.Name = "JunActual"
        '
        'JulyPlan
        '
        Me.JulyPlan.HeaderText = "July-Plan"
        Me.JulyPlan.Name = "JulyPlan"
        Me.JulyPlan.ReadOnly = True
        '
        'JulyActual
        '
        Me.JulyActual.HeaderText = "July-Actual"
        Me.JulyActual.Name = "JulyActual"
        '
        'AugPlan
        '
        Me.AugPlan.HeaderText = "Aug-Plan"
        Me.AugPlan.Name = "AugPlan"
        Me.AugPlan.ReadOnly = True
        '
        'AugActual
        '
        Me.AugActual.HeaderText = "Aug-Actual"
        Me.AugActual.Name = "AugActual"
        '
        'SepPlan
        '
        Me.SepPlan.HeaderText = "Sep-Plan"
        Me.SepPlan.Name = "SepPlan"
        Me.SepPlan.ReadOnly = True
        '
        'SepActual
        '
        Me.SepActual.HeaderText = "Sep-Actual"
        Me.SepActual.Name = "SepActual"
        '
        'OctPlan
        '
        Me.OctPlan.HeaderText = "Oct-Plan"
        Me.OctPlan.Name = "OctPlan"
        Me.OctPlan.ReadOnly = True
        '
        'OctActual
        '
        Me.OctActual.HeaderText = "Oct-Actual"
        Me.OctActual.Name = "OctActual"
        '
        'NovPlan
        '
        Me.NovPlan.HeaderText = "Nov-Plan"
        Me.NovPlan.Name = "NovPlan"
        Me.NovPlan.ReadOnly = True
        '
        'NovActual
        '
        Me.NovActual.HeaderText = "Nov-Actual"
        Me.NovActual.Name = "NovActual"
        '
        'DecPlan
        '
        Me.DecPlan.HeaderText = "Dec-Plan"
        Me.DecPlan.Name = "DecPlan"
        Me.DecPlan.ReadOnly = True
        '
        'DecActual
        '
        Me.DecActual.HeaderText = "Dec-Actual"
        Me.DecActual.Name = "DecActual"
        '
        'Export_Excel
        '
        Me.Export_Excel.Location = New System.Drawing.Point(1012, 86)
        Me.Export_Excel.Name = "Export_Excel"
        Me.Export_Excel.Size = New System.Drawing.Size(120, 24)
        Me.Export_Excel.TabIndex = 2
        Me.Export_Excel.Text = "Export To Excel"
        Me.Export_Excel.UseVisualStyleBackColor = True
        '
        'btnExportToExcel
        '
        Me.btnExportToExcel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportToExcel.Location = New System.Drawing.Point(836, 86)
        Me.btnExportToExcel.Name = "btnExportToExcel"
        Me.btnExportToExcel.Size = New System.Drawing.Size(150, 24)
        Me.btnExportToExcel.TabIndex = 3
        Me.btnExportToExcel.Text = "Download Template"
        Me.btnExportToExcel.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label2.Location = New System.Drawing.Point(412, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(486, 25)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "PM Schedule Tracker For Backend Machines"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1138, 83)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(131, 27)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = "Release Machine."
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnUploadData
        '
        Me.btnUploadData.Location = New System.Drawing.Point(1106, 34)
        Me.btnUploadData.Name = "btnUploadData"
        Me.btnUploadData.Size = New System.Drawing.Size(166, 23)
        Me.btnUploadData.TabIndex = 9
        Me.btnUploadData.Text = "Upload New Planned Dates"
        Me.btnUploadData.UseVisualStyleBackColor = True
        '
        'txtscheuledyear
        '
        Me.txtscheuledyear.Location = New System.Drawing.Point(92, 89)
        Me.txtscheuledyear.Name = "txtscheuledyear"
        Me.txtscheuledyear.Size = New System.Drawing.Size(180, 20)
        Me.txtscheuledyear.TabIndex = 10
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(0, 93)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 13)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Scheduled Year:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(13, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(192, 21)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "DOC: 04-QMS-PRO-1599"
        '
        'PM_Schedules_For_Backend_Machines
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1284, 701)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtscheuledyear)
        Me.Controls.Add(Me.btnUploadData)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnExportToExcel)
        Me.Controls.Add(Me.Export_Excel)
        Me.Controls.Add(Me.PMSchedulesDatagridview)
        Me.Name = "PM_Schedules_For_Backend_Machines"
        Me.Text = "Planned Maintenance Schedules For Backend Machines"
        CType(Me.PMSchedulesDatagridview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PMSchedulesDatagridview As DataGridView
    Friend WithEvents Export_Excel As Button
    Friend WithEvents btnExportToExcel As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents btnUploadData As Button
    Friend WithEvents txtscheuledyear As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ScheduledYear As DataGridViewTextBoxColumn
    Friend WithEvents MachineName As DataGridViewTextBoxColumn
    Friend WithEvents JanPlan As DataGridViewTextBoxColumn
    Friend WithEvents JanActual As DataGridViewTextBoxColumn
    Friend WithEvents FebPlan As DataGridViewTextBoxColumn
    Friend WithEvents FebActual As DataGridViewTextBoxColumn
    Friend WithEvents MarPlan As DataGridViewTextBoxColumn
    Friend WithEvents MarActual As DataGridViewTextBoxColumn
    Friend WithEvents AprPlan As DataGridViewTextBoxColumn
    Friend WithEvents AprActual As DataGridViewTextBoxColumn
    Friend WithEvents MayPlan As DataGridViewTextBoxColumn
    Friend WithEvents MayActual As DataGridViewTextBoxColumn
    Friend WithEvents JunPlan As DataGridViewTextBoxColumn
    Friend WithEvents JunActual As DataGridViewTextBoxColumn
    Friend WithEvents JulyPlan As DataGridViewTextBoxColumn
    Friend WithEvents JulyActual As DataGridViewTextBoxColumn
    Friend WithEvents AugPlan As DataGridViewTextBoxColumn
    Friend WithEvents AugActual As DataGridViewTextBoxColumn
    Friend WithEvents SepPlan As DataGridViewTextBoxColumn
    Friend WithEvents SepActual As DataGridViewTextBoxColumn
    Friend WithEvents OctPlan As DataGridViewTextBoxColumn
    Friend WithEvents OctActual As DataGridViewTextBoxColumn
    Friend WithEvents NovPlan As DataGridViewTextBoxColumn
    Friend WithEvents NovActual As DataGridViewTextBoxColumn
    Friend WithEvents DecPlan As DataGridViewTextBoxColumn
    Friend WithEvents DecActual As DataGridViewTextBoxColumn
    Friend WithEvents Label3 As Label
End Class
