<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPurchaseKPI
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPurchaseKPI))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataSetPlanning = New SigmaEms.DataSetPlanning()
        Me.PurchaseKPIBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PurchaseKPITableAdapter = New SigmaEms.DataSetPlanningTableAdapters.PurchaseKPITableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager()
        Me.PurchaseKPIBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.PurchaseKPIBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.PurchaseKPIDataGridView = New System.Windows.Forms.DataGridView()
        Me.StatusDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UpdatedDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LeadBuyer = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PurchaseKPIBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PurchaseKPIBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PurchaseKPIBindingNavigator.SuspendLayout()
        CType(Me.PurchaseKPIDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetPlanning
        '
        Me.DataSetPlanning.DataSetName = "DataSetPlanning"
        Me.DataSetPlanning.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PurchaseKPIBindingSource
        '
        Me.PurchaseKPIBindingSource.DataMember = "PurchaseKPI"
        Me.PurchaseKPIBindingSource.DataSource = Me.DataSetPlanning
        '
        'PurchaseKPITableAdapter
        '
        Me.PurchaseKPITableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.KittingTableAdapter = Nothing
        Me.TableAdapterManager.PackPlanTableAdapter = Nothing
        Me.TableAdapterManager.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager.ProductsForPlanningTableAdapter = Nothing
        Me.TableAdapterManager.ProductsListTableAdapter = Nothing
        Me.TableAdapterManager.PurchaseKPITableAdapter = Me.PurchaseKPITableAdapter
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPlanningTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PurchaseKPIBindingNavigator
        '
        Me.PurchaseKPIBindingNavigator.AddNewItem = Nothing
        Me.PurchaseKPIBindingNavigator.BindingSource = Me.PurchaseKPIBindingSource
        Me.PurchaseKPIBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.PurchaseKPIBindingNavigator.DeleteItem = Nothing
        Me.PurchaseKPIBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.PurchaseKPIBindingNavigatorSaveItem})
        Me.PurchaseKPIBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.PurchaseKPIBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.PurchaseKPIBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.PurchaseKPIBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.PurchaseKPIBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.PurchaseKPIBindingNavigator.Name = "PurchaseKPIBindingNavigator"
        Me.PurchaseKPIBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.PurchaseKPIBindingNavigator.Size = New System.Drawing.Size(1180, 25)
        Me.PurchaseKPIBindingNavigator.TabIndex = 0
        Me.PurchaseKPIBindingNavigator.Text = "BindingNavigator1"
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
        'PurchaseKPIBindingNavigatorSaveItem
        '
        Me.PurchaseKPIBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PurchaseKPIBindingNavigatorSaveItem.Image = CType(resources.GetObject("PurchaseKPIBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.PurchaseKPIBindingNavigatorSaveItem.Name = "PurchaseKPIBindingNavigatorSaveItem"
        Me.PurchaseKPIBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.PurchaseKPIBindingNavigatorSaveItem.Text = "Save Data"
        '
        'PurchaseKPIDataGridView
        '
        Me.PurchaseKPIDataGridView.AllowUserToDeleteRows = False
        Me.PurchaseKPIDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PurchaseKPIDataGridView.AutoGenerateColumns = False
        Me.PurchaseKPIDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PurchaseKPIDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.StatusDate, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.UpdatedBy, Me.UpdatedDateTime, Me.LeadBuyer})
        Me.PurchaseKPIDataGridView.DataSource = Me.PurchaseKPIBindingSource
        Me.PurchaseKPIDataGridView.Location = New System.Drawing.Point(12, 47)
        Me.PurchaseKPIDataGridView.Name = "PurchaseKPIDataGridView"
        Me.PurchaseKPIDataGridView.Size = New System.Drawing.Size(1156, 519)
        Me.PurchaseKPIDataGridView.TabIndex = 2
        '
        'StatusDate
        '
        Me.StatusDate.DataPropertyName = "StatusDate"
        DataGridViewCellStyle1.Format = "dd-MMM-yyyy"
        Me.StatusDate.DefaultCellStyle = DataGridViewCellStyle1
        Me.StatusDate.HeaderText = "Status Date"
        Me.StatusDate.Name = "StatusDate"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Past_PED_Transit"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Past PED - Transit"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 80
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Past_PED_Awaiting_Invoice"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Past PED - Awaiting Invoice"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 80
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "Past_PED_Credit_Hold"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Past PED - Credit Hold"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Width = 80
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "DateAvailable_PlusMinus7days"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Date Available +/- 7 days"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Width = 80
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "DateAvailable_NeedToPushOut"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Date Available - Need to PushOut"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "DateAvailable_NotMeetingReqdDate"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Date Available - Not Meeting Reqd Date"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "DateAvailable_NeedToCancel"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Date Available - Need to Cancel"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "DateNotAvailable_EnggIssue"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Date Not Available - Engg Issue"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "DateNotAvailable_SourcingIssue"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Date Not Available - Sourcing Issue"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "DateNotAvailable_BuyerIssue"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Date Not Available - Buyer Issue"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "DateNotAvailable_SupplierIssue"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Date Not Available - Supplier Issue"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "NbPartsAtERT_LessThan7Days"
        Me.DataGridViewTextBoxColumn14.HeaderText = "No. of Parts @ ERT <7 Days"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "NbPartsAtERT_GreaterThan7DaysLessThan14Days"
        Me.DataGridViewTextBoxColumn15.HeaderText = "No. of Parts @ ERT >7 Days <14 Days"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "NbPartsAtERT_GreaterThan14Days"
        Me.DataGridViewTextBoxColumn16.HeaderText = "No. of Parts @ ERT >14 Days"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "NbPartsAtERP_LessThan7Days"
        Me.DataGridViewTextBoxColumn17.HeaderText = "No. of Parts @ ERP <7 Days"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "NbPartsAtERP_GreaterThan7DaysLessThan14Days"
        Me.DataGridViewTextBoxColumn18.HeaderText = "No. of Parts @ ERP >7 Days <14 Days"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "NbPartsAtERP_GreaterThan14Days"
        Me.DataGridViewTextBoxColumn19.HeaderText = "No. of Parts @ ERP >14 Days"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "PartsAtQuarantine_LessThan7Days"
        Me.DataGridViewTextBoxColumn20.HeaderText = "Parts at Quarantine <7 Days"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "PartsAtQuarantine_GreaterThan7DaysLessThan14Days"
        Me.DataGridViewTextBoxColumn21.HeaderText = "Parts at Quarantine >7 Days <14 Days"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "PartsAtQuarantine_GreaterThan14Days"
        Me.DataGridViewTextBoxColumn22.HeaderText = "Parts at Quarantine >14 Days"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "NbPartsAtMRB_LessThan7Days"
        Me.DataGridViewTextBoxColumn23.HeaderText = "No. of Parts @ MRB <7 Days"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "NbPartsAtMRB_GreaterThan7DaysLessThan14Days"
        Me.DataGridViewTextBoxColumn24.HeaderText = "No. of Parts @ MRB >7 Days <14 Days"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "NbPartsAtMRB_GreaterThan14Days"
        Me.DataGridViewTextBoxColumn25.HeaderText = "No. of Parts @ MRB >14 Days"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "ReschedulesToSuppliers"
        Me.DataGridViewTextBoxColumn26.HeaderText = "Reschedules To Suppliers"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "QuarterlyLeadtimeUpdation"
        Me.DataGridViewTextBoxColumn27.HeaderText = "Quarterly Lead time Updation"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "SupplierCreditStatementReconciliation"
        Me.DataGridViewTextBoxColumn28.HeaderText = "Supplier Credit Statement Reconciliation"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        '
        'UpdatedBy
        '
        Me.UpdatedBy.DataPropertyName = "UpdatedBy"
        Me.UpdatedBy.HeaderText = "Updated By"
        Me.UpdatedBy.Name = "UpdatedBy"
        Me.UpdatedBy.ReadOnly = True
        '
        'UpdatedDateTime
        '
        Me.UpdatedDateTime.DataPropertyName = "UpdatedDateTime"
        Me.UpdatedDateTime.HeaderText = "Updated Date Time"
        Me.UpdatedDateTime.Name = "UpdatedDateTime"
        Me.UpdatedDateTime.ReadOnly = True
        '
        'LeadBuyer
        '
        Me.LeadBuyer.DataPropertyName = "LeadBuyer"
        Me.LeadBuyer.HeaderText = "Lead Buyer"
        Me.LeadBuyer.Name = "LeadBuyer"
        Me.LeadBuyer.ReadOnly = True
        '
        'FrmPurchaseKPI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 578)
        Me.Controls.Add(Me.PurchaseKPIDataGridView)
        Me.Controls.Add(Me.PurchaseKPIBindingNavigator)
        Me.Name = "FrmPurchaseKPI"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Purchase KPI"
        CType(Me.DataSetPlanning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PurchaseKPIBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PurchaseKPIBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PurchaseKPIBindingNavigator.ResumeLayout(False)
        Me.PurchaseKPIBindingNavigator.PerformLayout()
        CType(Me.PurchaseKPIDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPlanning As DataSetPlanning
    Friend WithEvents PurchaseKPIBindingSource As BindingSource
    Friend WithEvents PurchaseKPITableAdapter As DataSetPlanningTableAdapters.PurchaseKPITableAdapter
    Friend WithEvents TableAdapterManager As DataSetPlanningTableAdapters.TableAdapterManager
    Friend WithEvents PurchaseKPIBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents PurchaseKPIBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents PurchaseKPIDataGridView As DataGridView
    Friend WithEvents StatusDate As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedBy As DataGridViewTextBoxColumn
    Friend WithEvents UpdatedDateTime As DataGridViewTextBoxColumn
    Friend WithEvents LeadBuyer As DataGridViewTextBoxColumn
End Class
