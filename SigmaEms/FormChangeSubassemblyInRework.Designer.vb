<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormChangeSubassemblyInRework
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
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.LinkedSubAssySerialNbsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LinkedSubAssySerialNbsTableAdapter = New SigmaEms.DataSetPPCTableAdapters.LinkedSubAssySerialNbsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.btnUpdateChanges = New System.Windows.Forms.Button()
        Me.LinkedSubAssySerialNbsDataGridView = New System.Windows.Forms.DataGridView()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationSequenceNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WoOpSlNbSubAssyID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SubAssemblyProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNewSlNb = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LinkedSubAssySerialNbsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LinkedSubAssySerialNbsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LinkedSubAssySerialNbsBindingSource
        '
        Me.LinkedSubAssySerialNbsBindingSource.DataMember = "LinkedSubAssySerialNbs"
        Me.LinkedSubAssySerialNbsBindingSource.DataSource = Me.DataSetPPC
        '
        'LinkedSubAssySerialNbsTableAdapter
        '
        Me.LinkedSubAssySerialNbsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ApprovedProductsListTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
        Me.TableAdapterManager.PlanMasterTableAdapter = Nothing
        Me.TableAdapterManager.PlanProductQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductListTableAdapter = Nothing
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.ReworkTableAdapter = Nothing
        Me.TableAdapterManager.TechnologyListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPPCTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WorkOrderBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderListForBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Nothing
        '
        'btnUpdateChanges
        '
        Me.btnUpdateChanges.Location = New System.Drawing.Point(13, 289)
        Me.btnUpdateChanges.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnUpdateChanges.Name = "btnUpdateChanges"
        Me.btnUpdateChanges.Size = New System.Drawing.Size(249, 35)
        Me.btnUpdateChanges.TabIndex = 60
        Me.btnUpdateChanges.Text = "Update Serial Numbers"
        Me.btnUpdateChanges.UseVisualStyleBackColor = True
        '
        'LinkedSubAssySerialNbsDataGridView
        '
        Me.LinkedSubAssySerialNbsDataGridView.AllowUserToAddRows = False
        Me.LinkedSubAssySerialNbsDataGridView.AllowUserToDeleteRows = False
        Me.LinkedSubAssySerialNbsDataGridView.AutoGenerateColumns = False
        Me.LinkedSubAssySerialNbsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LinkedSubAssySerialNbsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SerialNumber, Me.OperationSequenceNumber, Me.WoOpSlNbSubAssyID, Me.DataGridViewTextBoxColumn4, Me.OperationName, Me.SubAssemblyProductCode, Me.DataGridViewTextBoxColumn7, Me.colNewSlNb})
        Me.LinkedSubAssySerialNbsDataGridView.DataSource = Me.LinkedSubAssySerialNbsBindingSource
        Me.LinkedSubAssySerialNbsDataGridView.Location = New System.Drawing.Point(13, 34)
        Me.LinkedSubAssySerialNbsDataGridView.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.LinkedSubAssySerialNbsDataGridView.Name = "LinkedSubAssySerialNbsDataGridView"
        Me.LinkedSubAssySerialNbsDataGridView.Size = New System.Drawing.Size(835, 245)
        Me.LinkedSubAssySerialNbsDataGridView.TabIndex = 59
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Parent Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        '
        'OperationSequenceNumber
        '
        Me.OperationSequenceNumber.DataPropertyName = "OperationSequenceNumber"
        Me.OperationSequenceNumber.HeaderText = "OperationSequenceNumber"
        Me.OperationSequenceNumber.Name = "OperationSequenceNumber"
        Me.OperationSequenceNumber.Visible = False
        '
        'WoOpSlNbSubAssyID
        '
        Me.WoOpSlNbSubAssyID.DataPropertyName = "WoOpSlNbSubAssyID"
        Me.WoOpSlNbSubAssyID.HeaderText = "WoOpSlNbSubAssyID"
        Me.WoOpSlNbSubAssyID.Name = "WoOpSlNbSubAssyID"
        Me.WoOpSlNbSubAssyID.ReadOnly = True
        Me.WoOpSlNbSubAssyID.Visible = False
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 70
        '
        'OperationName
        '
        Me.OperationName.DataPropertyName = "OperationName"
        Me.OperationName.HeaderText = "OperationName"
        Me.OperationName.Name = "OperationName"
        Me.OperationName.Visible = False
        '
        'SubAssemblyProductCode
        '
        Me.SubAssemblyProductCode.DataPropertyName = "SubAssemblyProductCode"
        Me.SubAssemblyProductCode.HeaderText = "Sub Assembly Product Code"
        Me.SubAssemblyProductCode.Name = "SubAssemblyProductCode"
        Me.SubAssemblyProductCode.Width = 120
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "SubAssemblySerialNb"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Sub Assembly Serial No."
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Width = 150
        '
        'colNewSlNb
        '
        Me.colNewSlNb.HeaderText = "New Serial Number"
        Me.colNewSlNb.Name = "colNewSlNb"
        Me.colNewSlNb.Width = 150
        '
        'FormChangeSubassemblyInRework
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(882, 335)
        Me.Controls.Add(Me.LinkedSubAssySerialNbsDataGridView)
        Me.Controls.Add(Me.btnUpdateChanges)
        Me.Name = "FormChangeSubassemblyInRework"
        Me.Text = "FormChangeSubassemblyInRework"
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LinkedSubAssySerialNbsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LinkedSubAssySerialNbsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents LinkedSubAssySerialNbsBindingSource As BindingSource
    Friend WithEvents LinkedSubAssySerialNbsTableAdapter As DataSetPPCTableAdapters.LinkedSubAssySerialNbsTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents btnUpdateChanges As Button
    Friend WithEvents LinkedSubAssySerialNbsDataGridView As DataGridView
    Friend WithEvents SerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents OperationSequenceNumber As DataGridViewTextBoxColumn
    Friend WithEvents WoOpSlNbSubAssyID As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents OperationName As DataGridViewTextBoxColumn
    Friend WithEvents SubAssemblyProductCode As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents colNewSlNb As DataGridViewTextBoxColumn
End Class
