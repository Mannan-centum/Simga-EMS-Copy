<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmForecastAnalysis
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbCustomer = New System.Windows.Forms.ComboBox()
        Me.ForecastCustNameListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetDespatch = New SigmaEms.DataSetDespatch()
        Me.ForecastCustNameListTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.ForecastCustNameListTableAdapter()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtExcelFile = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.btnImport = New System.Windows.Forms.Button()
        Me.ForecastPeriodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ForecastPeriodTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.ForecastPeriodTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetDespatchTableAdapters.TableAdapterManager()
        Me.ForecastPeriodDataGridView = New System.Windows.Forms.DataGridView()
        Me.ForecastID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ForecastQtyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ForecastQtyTableAdapter = New SigmaEms.DataSetDespatchTableAdapters.ForecastQtyTableAdapter()
        Me.ForecastQtyDataGridView = New System.Windows.Forms.DataGridView()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.statusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.ForecastCustNameListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetDespatch, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ForecastPeriodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ForecastPeriodDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ForecastQtyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ForecastQtyDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(101, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Customer:"
        '
        'cmbCustomer
        '
        Me.cmbCustomer.DataSource = Me.ForecastCustNameListBindingSource
        Me.cmbCustomer.DisplayMember = "ForecastAnalysisCustomerNames"
        Me.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCustomer.FormattingEnabled = True
        Me.cmbCustomer.Location = New System.Drawing.Point(161, 29)
        Me.cmbCustomer.Name = "cmbCustomer"
        Me.cmbCustomer.Size = New System.Drawing.Size(210, 21)
        Me.cmbCustomer.TabIndex = 1
        Me.cmbCustomer.ValueMember = "ForecastAnalysisCustomerNames"
        '
        'ForecastCustNameListBindingSource
        '
        Me.ForecastCustNameListBindingSource.DataMember = "ForecastCustNameList"
        Me.ForecastCustNameListBindingSource.DataSource = Me.DataSetDespatch
        '
        'DataSetDespatch
        '
        Me.DataSetDespatch.DataSetName = "DataSetDespatch"
        Me.DataSetDespatch.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ForecastCustNameListTableAdapter
        '
        Me.ForecastCustNameListTableAdapter.ClearBeforeFill = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(377, 33)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Forecast Received Date:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(36, 65)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(119, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Forecast data excel file:"
        '
        'txtExcelFile
        '
        Me.txtExcelFile.Location = New System.Drawing.Point(161, 62)
        Me.txtExcelFile.Name = "txtExcelFile"
        Me.txtExcelFile.Size = New System.Drawing.Size(476, 20)
        Me.txtExcelFile.TabIndex = 5
        '
        'btnBrowse
        '
        Me.btnBrowse.Location = New System.Drawing.Point(652, 60)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(75, 23)
        Me.btnBrowse.TabIndex = 6
        Me.btnBrowse.Text = "&Browse..."
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'btnImport
        '
        Me.btnImport.Location = New System.Drawing.Point(783, 60)
        Me.btnImport.Name = "btnImport"
        Me.btnImport.Size = New System.Drawing.Size(75, 23)
        Me.btnImport.TabIndex = 7
        Me.btnImport.Text = "&Import Data"
        Me.btnImport.UseVisualStyleBackColor = True
        '
        'ForecastPeriodBindingSource
        '
        Me.ForecastPeriodBindingSource.DataMember = "ForecastPeriod"
        Me.ForecastPeriodBindingSource.DataSource = Me.DataSetDespatch
        '
        'ForecastPeriodTableAdapter
        '
        Me.ForecastPeriodTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.CustomersTableAdapter = Nothing
        Me.TableAdapterManager.DespatchSerialNumbersTableAdapter = Nothing
        Me.TableAdapterManager.DespatchTableAdapter = Nothing
        Me.TableAdapterManager.ForecastCustNameListTableAdapter = Me.ForecastCustNameListTableAdapter
        Me.TableAdapterManager.ForecastPeriodTableAdapter = Me.ForecastPeriodTableAdapter
        Me.TableAdapterManager.ForecastQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetDespatchTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ForecastPeriodDataGridView
        '
        Me.ForecastPeriodDataGridView.AllowUserToAddRows = False
        Me.ForecastPeriodDataGridView.AllowUserToDeleteRows = False
        Me.ForecastPeriodDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ForecastPeriodDataGridView.AutoGenerateColumns = False
        Me.ForecastPeriodDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ForecastPeriodDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ForecastID, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6})
        Me.ForecastPeriodDataGridView.DataSource = Me.ForecastPeriodBindingSource
        Me.ForecastPeriodDataGridView.Location = New System.Drawing.Point(12, 101)
        Me.ForecastPeriodDataGridView.Name = "ForecastPeriodDataGridView"
        Me.ForecastPeriodDataGridView.ReadOnly = True
        Me.ForecastPeriodDataGridView.Size = New System.Drawing.Size(343, 463)
        Me.ForecastPeriodDataGridView.TabIndex = 8
        '
        'ForecastID
        '
        Me.ForecastID.DataPropertyName = "ForecastID"
        Me.ForecastID.HeaderText = "ForecastID"
        Me.ForecastID.Name = "ForecastID"
        Me.ForecastID.ReadOnly = True
        Me.ForecastID.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Customer"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Customer"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 200
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ForecastReceivedDate"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Forecast Received Date"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ForecastReceivedMonth"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Forecast Received Month"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 70
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "UpdatedBy"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Updated By"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "UpdatedDate"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Updated Date"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'ForecastQtyBindingSource
        '
        Me.ForecastQtyBindingSource.DataMember = "FK_ForecastQty_ForecastPeriod"
        Me.ForecastQtyBindingSource.DataSource = Me.ForecastPeriodBindingSource
        '
        'ForecastQtyTableAdapter
        '
        Me.ForecastQtyTableAdapter.ClearBeforeFill = True
        '
        'ForecastQtyDataGridView
        '
        Me.ForecastQtyDataGridView.AllowUserToAddRows = False
        Me.ForecastQtyDataGridView.AllowUserToDeleteRows = False
        Me.ForecastQtyDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ForecastQtyDataGridView.AutoGenerateColumns = False
        Me.ForecastQtyDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ForecastQtyDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12})
        Me.ForecastQtyDataGridView.DataSource = Me.ForecastQtyBindingSource
        Me.ForecastQtyDataGridView.Location = New System.Drawing.Point(380, 101)
        Me.ForecastQtyDataGridView.Name = "ForecastQtyDataGridView"
        Me.ForecastQtyDataGridView.ReadOnly = True
        Me.ForecastQtyDataGridView.Size = New System.Drawing.Size(532, 463)
        Me.ForecastQtyDataGridView.TabIndex = 10
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Location = New System.Drawing.Point(509, 30)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(128, 20)
        Me.DateTimePicker1.TabIndex = 11
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.statusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 581)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(925, 22)
        Me.StatusStrip1.TabIndex = 12
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'statusLabel
        '
        Me.statusLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.statusLabel.ForeColor = System.Drawing.Color.Red
        Me.statusLabel.Name = "statusLabel"
        Me.statusLabel.Size = New System.Drawing.Size(10, 17)
        Me.statusLabel.Text = " "
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "ProductCode"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Product Code"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.Width = 150
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "ProductDescription"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Product Description"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Width = 170
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "ForecastMonth"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Forecast Month"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Width = 80
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "ForecastQty"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn12.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewTextBoxColumn12.HeaderText = "Forecast Qty"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        Me.DataGridViewTextBoxColumn12.Width = 70
        '
        'FrmForecastAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(925, 603)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.ForecastQtyDataGridView)
        Me.Controls.Add(Me.ForecastPeriodDataGridView)
        Me.Controls.Add(Me.btnImport)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.txtExcelFile)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cmbCustomer)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FrmForecastAnalysis"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Forecast Analysis"
        CType(Me.ForecastCustNameListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetDespatch, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ForecastPeriodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ForecastPeriodDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ForecastQtyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ForecastQtyDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents cmbCustomer As ComboBox
    Friend WithEvents DataSetDespatch As DataSetDespatch
    Friend WithEvents ForecastCustNameListBindingSource As BindingSource
    Friend WithEvents ForecastCustNameListTableAdapter As DataSetDespatchTableAdapters.ForecastCustNameListTableAdapter
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtExcelFile As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents btnImport As Button
    Friend WithEvents ForecastPeriodBindingSource As BindingSource
    Friend WithEvents ForecastPeriodTableAdapter As DataSetDespatchTableAdapters.ForecastPeriodTableAdapter
    Friend WithEvents TableAdapterManager As DataSetDespatchTableAdapters.TableAdapterManager
    Friend WithEvents ForecastPeriodDataGridView As DataGridView
    Friend WithEvents ForecastQtyBindingSource As BindingSource
    Friend WithEvents ForecastQtyTableAdapter As DataSetDespatchTableAdapters.ForecastQtyTableAdapter
    Friend WithEvents ForecastQtyDataGridView As DataGridView
    Friend WithEvents ForecastID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents statusLabel As ToolStripStatusLabel
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
End Class
