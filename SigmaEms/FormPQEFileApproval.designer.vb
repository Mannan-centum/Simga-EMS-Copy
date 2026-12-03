<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPQEFileApproval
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.AdvancedDataGridView1 = New Zuby.ADGV.AdvancedDataGridView()
        Me.PQEFileApprovalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SigmaEmsDataSet1 = New SigmaEms.SigmaEmsDataSet1()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnApprove = New System.Windows.Forms.Button()
        Me.txtremarks = New System.Windows.Forms.TextBox()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.PQEFileApprovalTableAdapter = New SigmaEms.SigmaEmsDataSet1TableAdapters.PQEFileApprovalTableAdapter()
        Me.PQEIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ECNNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ISFPIFileRequired = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RemarksDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UploadFile = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.IsApprovedDataGridViewCheckBoxColumn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ApprovedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ApprovedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Download = New System.Windows.Forms.DataGridViewButtonColumn()
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PQEFileApprovalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(437, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(247, 21)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ECN/ESC Workorder - Approval"
        '
        'AdvancedDataGridView1
        '
        Me.AdvancedDataGridView1.AllowUserToAddRows = False
        Me.AdvancedDataGridView1.AllowUserToDeleteRows = False
        Me.AdvancedDataGridView1.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AdvancedDataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.AdvancedDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AdvancedDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PQEIDDataGridViewTextBoxColumn, Me.DataGridViewTextBoxColumn1, Me.ECNNumber, Me.ISFPIFileRequired, Me.RemarksDataGridViewTextBoxColumn, Me.UploadFile, Me.IsApprovedDataGridViewCheckBoxColumn, Me.ApprovedBy, Me.ApprovedDate, Me.Download})
        Me.AdvancedDataGridView1.DataSource = Me.PQEFileApprovalBindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.AdvancedDataGridView1.DefaultCellStyle = DataGridViewCellStyle4
        Me.AdvancedDataGridView1.FilterAndSortEnabled = True
        Me.AdvancedDataGridView1.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.Location = New System.Drawing.Point(17, 163)
        Me.AdvancedDataGridView1.MaxFilterButtonImageHeight = 23
        Me.AdvancedDataGridView1.Name = "AdvancedDataGridView1"
        Me.AdvancedDataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AdvancedDataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.AdvancedDataGridView1.Size = New System.Drawing.Size(1065, 400)
        Me.AdvancedDataGridView1.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.TabIndex = 1
        '
        'PQEFileApprovalBindingSource
        '
        Me.PQEFileApprovalBindingSource.DataMember = "PQEFileApproval"
        Me.PQEFileApprovalBindingSource.DataSource = Me.SigmaEmsDataSet1
        '
        'SigmaEmsDataSet1
        '
        Me.SigmaEmsDataSet1.DataSetName = "SigmaEmsDataSet1"
        Me.SigmaEmsDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(23, 100)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Remarks"
        '
        'btnApprove
        '
        Me.btnApprove.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnApprove.Location = New System.Drawing.Point(832, 104)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(115, 28)
        Me.btnApprove.TabIndex = 5
        Me.btnApprove.Text = "Approve"
        Me.btnApprove.UseVisualStyleBackColor = True
        '
        'txtremarks
        '
        Me.txtremarks.Location = New System.Drawing.Point(92, 100)
        Me.txtremarks.Name = "txtremarks"
        Me.txtremarks.Size = New System.Drawing.Size(311, 20)
        Me.txtremarks.TabIndex = 6
        '
        'btnsave
        '
        Me.btnsave.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.Location = New System.Drawing.Point(975, 104)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(96, 28)
        Me.btnsave.TabIndex = 8
        Me.btnsave.Text = "Save"
        Me.btnsave.UseVisualStyleBackColor = True
        '
        'PQEFileApprovalTableAdapter
        '
        Me.PQEFileApprovalTableAdapter.ClearBeforeFill = True
        '
        'PQEIDDataGridViewTextBoxColumn
        '
        Me.PQEIDDataGridViewTextBoxColumn.DataPropertyName = "PQEID"
        Me.PQEIDDataGridViewTextBoxColumn.HeaderText = "PQEID"
        Me.PQEIDDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.PQEIDDataGridViewTextBoxColumn.Name = "PQEIDDataGridViewTextBoxColumn"
        Me.PQEIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.PQEIDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.PQEIDDataGridViewTextBoxColumn.Visible = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "WorkorderNumber"
        Me.DataGridViewTextBoxColumn1.HeaderText = "Work Order Number"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 24
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DataGridViewTextBoxColumn1.Width = 160
        '
        'ECNNumber
        '
        Me.ECNNumber.DataPropertyName = "ECNNumber"
        Me.ECNNumber.HeaderText = "ECN Number"
        Me.ECNNumber.MinimumWidth = 24
        Me.ECNNumber.Name = "ECNNumber"
        Me.ECNNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.ECNNumber.Width = 130
        '
        'ISFPIFileRequired
        '
        Me.ISFPIFileRequired.DataPropertyName = "ISFPIFileRequired"
        Me.ISFPIFileRequired.HeaderText = "FPI File Required."
        Me.ISFPIFileRequired.MinimumWidth = 24
        Me.ISFPIFileRequired.Name = "ISFPIFileRequired"
        Me.ISFPIFileRequired.ReadOnly = True
        Me.ISFPIFileRequired.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.ISFPIFileRequired.Width = 150
        '
        'RemarksDataGridViewTextBoxColumn
        '
        Me.RemarksDataGridViewTextBoxColumn.DataPropertyName = "Remarks"
        Me.RemarksDataGridViewTextBoxColumn.HeaderText = "Remarks"
        Me.RemarksDataGridViewTextBoxColumn.MinimumWidth = 24
        Me.RemarksDataGridViewTextBoxColumn.Name = "RemarksDataGridViewTextBoxColumn"
        Me.RemarksDataGridViewTextBoxColumn.ReadOnly = True
        Me.RemarksDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.RemarksDataGridViewTextBoxColumn.Width = 160
        '
        'UploadFile
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.CornflowerBlue
        DataGridViewCellStyle2.NullValue = "Upload"
        Me.UploadFile.DefaultCellStyle = DataGridViewCellStyle2
        Me.UploadFile.HeaderText = "File Upload"
        Me.UploadFile.MinimumWidth = 24
        Me.UploadFile.Name = "UploadFile"
        Me.UploadFile.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.UploadFile.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.UploadFile.Text = "Upload"
        '
        'IsApprovedDataGridViewCheckBoxColumn
        '
        Me.IsApprovedDataGridViewCheckBoxColumn.DataPropertyName = "IsApproved"
        Me.IsApprovedDataGridViewCheckBoxColumn.HeaderText = "Approve"
        Me.IsApprovedDataGridViewCheckBoxColumn.MinimumWidth = 24
        Me.IsApprovedDataGridViewCheckBoxColumn.Name = "IsApprovedDataGridViewCheckBoxColumn"
        Me.IsApprovedDataGridViewCheckBoxColumn.ReadOnly = True
        Me.IsApprovedDataGridViewCheckBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ApprovedBy
        '
        Me.ApprovedBy.DataPropertyName = "ApprovedBy"
        Me.ApprovedBy.HeaderText = "Updated By"
        Me.ApprovedBy.MinimumWidth = 24
        Me.ApprovedBy.Name = "ApprovedBy"
        Me.ApprovedBy.ReadOnly = True
        Me.ApprovedBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.ApprovedBy.Width = 120
        '
        'ApprovedDate
        '
        Me.ApprovedDate.DataPropertyName = "ApprovedDate"
        Me.ApprovedDate.HeaderText = "ApprovedDate"
        Me.ApprovedDate.MinimumWidth = 24
        Me.ApprovedDate.Name = "ApprovedDate"
        Me.ApprovedDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.ApprovedDate.Visible = False
        '
        'Download
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.CornflowerBlue
        DataGridViewCellStyle3.NullValue = "Download"
        Me.Download.DefaultCellStyle = DataGridViewCellStyle3
        Me.Download.HeaderText = "Download File"
        Me.Download.MinimumWidth = 24
        Me.Download.Name = "Download"
        Me.Download.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Download.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'FormPQEFileApproval
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(1099, 575)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.txtremarks)
        Me.Controls.Add(Me.btnApprove)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.AdvancedDataGridView1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormPQEFileApproval"
        Me.Text = "PQE File Approval"
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PQEFileApprovalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SigmaEmsDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents AdvancedDataGridView1 As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents WorkorderNumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SigmaEmsDataSet1 As SigmaEmsDataSet1
    Friend WithEvents PQEFileApprovalBindingSource As BindingSource
    Friend WithEvents PQEFileApprovalTableAdapter As SigmaEmsDataSet1TableAdapters.PQEFileApprovalTableAdapter
    Friend WithEvents btnApprove As Button
    Friend WithEvents txtremarks As TextBox
    Friend WithEvents btnsave As Button
    Friend WithEvents PQEIDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents ECNNumber As DataGridViewTextBoxColumn
    Friend WithEvents ISFPIFileRequired As DataGridViewTextBoxColumn
    Friend WithEvents RemarksDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UploadFile As DataGridViewButtonColumn
    Friend WithEvents IsApprovedDataGridViewCheckBoxColumn As DataGridViewCheckBoxColumn
    Friend WithEvents ApprovedBy As DataGridViewTextBoxColumn
    Friend WithEvents ApprovedDate As DataGridViewTextBoxColumn
    Friend WithEvents Download As DataGridViewButtonColumn
End Class
