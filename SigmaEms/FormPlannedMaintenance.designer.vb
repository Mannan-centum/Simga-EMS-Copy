<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPlannedMaintenance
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbMachinename = New System.Windows.Forms.ComboBox()
        Me.PMMachineScheduleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.PMMachineScheduleDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PMMachineScheduleTableAdapter = New SigmaEms.DataSetPPCTableAdapters.PMMachineScheduleTableAdapter()
        Me.PMMachineScheduleDetailsTableAdapter = New SigmaEms.DataSetPPCTableAdapters.PMMachineScheduleDetailsTableAdapter()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtremarks = New System.Windows.Forms.TextBox()
        Me.chckrelease = New System.Windows.Forms.CheckBox()
        Me.MachineID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MachineNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MonthNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PlannedDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ActualPMDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.PMMachineScheduleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PMMachineScheduleDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Select Machine Name:"
        '
        'cmbMachinename
        '
        Me.cmbMachinename.DataSource = Me.PMMachineScheduleBindingSource
        Me.cmbMachinename.DisplayMember = "MachineName"
        Me.cmbMachinename.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMachinename.FormattingEnabled = True
        Me.cmbMachinename.Location = New System.Drawing.Point(128, 51)
        Me.cmbMachinename.Name = "cmbMachinename"
        Me.cmbMachinename.Size = New System.Drawing.Size(233, 21)
        Me.cmbMachinename.TabIndex = 2
        Me.cmbMachinename.ValueMember = "MachineName"
        '
        'PMMachineScheduleBindingSource
        '
        Me.PMMachineScheduleBindingSource.DataMember = "PMMachineSchedule"
        Me.PMMachineScheduleBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(569, 46)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(89, 23)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Update"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'PMMachineScheduleDetailsBindingSource
        '
        Me.PMMachineScheduleDetailsBindingSource.DataMember = "PMMachineScheduleDetails"
        Me.PMMachineScheduleDetailsBindingSource.DataSource = Me.DataSetPPC
        '
        'PMMachineScheduleTableAdapter
        '
        Me.PMMachineScheduleTableAdapter.ClearBeforeFill = True
        '
        'PMMachineScheduleDetailsTableAdapter
        '
        Me.PMMachineScheduleDetailsTableAdapter.ClearBeforeFill = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.MachineID, Me.MachineNameDataGridViewTextBoxColumn, Me.MonthNameDataGridViewTextBoxColumn, Me.PlannedDateDataGridViewTextBoxColumn, Me.ActualPMDateDataGridViewTextBoxColumn, Me.Remarks})
        Me.DataGridView1.DataSource = Me.PMMachineScheduleDetailsBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.Location = New System.Drawing.Point(10, 132)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.Size = New System.Drawing.Size(815, 358)
        Me.DataGridView1.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(70, 95)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Remarks:"
        '
        'txtremarks
        '
        Me.txtremarks.Location = New System.Drawing.Point(128, 88)
        Me.txtremarks.Name = "txtremarks"
        Me.txtremarks.Size = New System.Drawing.Size(452, 20)
        Me.txtremarks.TabIndex = 8
        '
        'chckrelease
        '
        Me.chckrelease.AutoSize = True
        Me.chckrelease.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chckrelease.Location = New System.Drawing.Point(586, 89)
        Me.chckrelease.Name = "chckrelease"
        Me.chckrelease.Size = New System.Drawing.Size(72, 19)
        Me.chckrelease.TabIndex = 9
        Me.chckrelease.Text = "Release"
        Me.chckrelease.UseVisualStyleBackColor = True
        '
        'MachineID
        '
        Me.MachineID.DataPropertyName = "MachineID"
        Me.MachineID.HeaderText = "MachineID"
        Me.MachineID.Name = "MachineID"
        Me.MachineID.ReadOnly = True
        Me.MachineID.Visible = False
        '
        'MachineNameDataGridViewTextBoxColumn
        '
        Me.MachineNameDataGridViewTextBoxColumn.DataPropertyName = "MachineName"
        Me.MachineNameDataGridViewTextBoxColumn.HeaderText = "MachineName"
        Me.MachineNameDataGridViewTextBoxColumn.Name = "MachineNameDataGridViewTextBoxColumn"
        Me.MachineNameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'MonthNameDataGridViewTextBoxColumn
        '
        Me.MonthNameDataGridViewTextBoxColumn.DataPropertyName = "MonthName"
        Me.MonthNameDataGridViewTextBoxColumn.HeaderText = "MonthName"
        Me.MonthNameDataGridViewTextBoxColumn.Name = "MonthNameDataGridViewTextBoxColumn"
        Me.MonthNameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'PlannedDateDataGridViewTextBoxColumn
        '
        Me.PlannedDateDataGridViewTextBoxColumn.DataPropertyName = "PlannedDate"
        Me.PlannedDateDataGridViewTextBoxColumn.HeaderText = "PlannedDate"
        Me.PlannedDateDataGridViewTextBoxColumn.Name = "PlannedDateDataGridViewTextBoxColumn"
        Me.PlannedDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ActualPMDateDataGridViewTextBoxColumn
        '
        Me.ActualPMDateDataGridViewTextBoxColumn.DataPropertyName = "ActualPMDate"
        Me.ActualPMDateDataGridViewTextBoxColumn.HeaderText = "ActualPMDate"
        Me.ActualPMDateDataGridViewTextBoxColumn.Name = "ActualPMDateDataGridViewTextBoxColumn"
        Me.ActualPMDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        Me.Remarks.ReadOnly = True
        '
        'FormPlannedMaintenance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(830, 588)
        Me.Controls.Add(Me.chckrelease)
        Me.Controls.Add(Me.txtremarks)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.cmbMachinename)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormPlannedMaintenance"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Planned Maintenance Schedule Tracker"
        CType(Me.PMMachineScheduleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PMMachineScheduleDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbMachinename As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents PMMachineScheduleBindingSource As BindingSource
    Friend WithEvents PMMachineScheduleTableAdapter As DataSetPPCTableAdapters.PMMachineScheduleTableAdapter
    Friend WithEvents PMMachineScheduleDetailsBindingSource As BindingSource
    Friend WithEvents PMMachineScheduleDetailsTableAdapter As DataSetPPCTableAdapters.PMMachineScheduleDetailsTableAdapter
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents txtremarks As TextBox
    Friend WithEvents chckrelease As CheckBox
    Friend WithEvents MachineID As DataGridViewTextBoxColumn
    Friend WithEvents MachineNameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MonthNameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PlannedDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ActualPMDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
End Class
