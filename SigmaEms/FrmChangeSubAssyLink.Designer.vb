<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmChangeSubAssyLink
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
        Me.txtParentSerialNb = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.LinkedSubAssySerialNbsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LinkedSubAssySerialNbsTableAdapter = New SigmaEms.DataSetPPCTableAdapters.LinkedSubAssySerialNbsTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.LinkedSubAssySerialNbsDataGridView = New System.Windows.Forms.DataGridView()
        Me.btnUpdateChanges = New System.Windows.Forms.Button()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.WoOpSlNbSubAssyID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SubAssemblyProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNewSlNb = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LinkedSubAssySerialNbsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LinkedSubAssySerialNbsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtParentSerialNb
        '
        Me.txtParentSerialNb.Location = New System.Drawing.Point(182, 31)
        Me.txtParentSerialNb.Name = "txtParentSerialNb"
        Me.txtParentSerialNb.Size = New System.Drawing.Size(211, 20)
        Me.txtParentSerialNb.TabIndex = 52
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(42, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(134, 13)
        Me.Label1.TabIndex = 53
        Me.Label1.Text = "Parent Assembly Serial No."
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
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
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
        'LinkedSubAssySerialNbsDataGridView
        '
        Me.LinkedSubAssySerialNbsDataGridView.AllowUserToAddRows = False
        Me.LinkedSubAssySerialNbsDataGridView.AllowUserToDeleteRows = False
        Me.LinkedSubAssySerialNbsDataGridView.AutoGenerateColumns = False
        Me.LinkedSubAssySerialNbsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LinkedSubAssySerialNbsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SerialNumber, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.WoOpSlNbSubAssyID, Me.SubAssemblyProductCode, Me.DataGridViewTextBoxColumn7, Me.colNewSlNb})
        Me.LinkedSubAssySerialNbsDataGridView.DataSource = Me.LinkedSubAssySerialNbsBindingSource
        Me.LinkedSubAssySerialNbsDataGridView.Location = New System.Drawing.Point(12, 75)
        Me.LinkedSubAssySerialNbsDataGridView.Name = "LinkedSubAssySerialNbsDataGridView"
        Me.LinkedSubAssySerialNbsDataGridView.Size = New System.Drawing.Size(869, 311)
        Me.LinkedSubAssySerialNbsDataGridView.TabIndex = 55
        '
        'btnUpdateChanges
        '
        Me.btnUpdateChanges.Location = New System.Drawing.Point(690, 29)
        Me.btnUpdateChanges.Name = "btnUpdateChanges"
        Me.btnUpdateChanges.Size = New System.Drawing.Size(166, 23)
        Me.btnUpdateChanges.TabIndex = 56
        Me.btnUpdateChanges.Text = "Update Serial Numbers"
        Me.btnUpdateChanges.UseVisualStyleBackColor = True
        '
        'SerialNumber
        '
        Me.SerialNumber.DataPropertyName = "SerialNumber"
        Me.SerialNumber.HeaderText = "Parent Serial Number"
        Me.SerialNumber.Name = "SerialNumber"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "OperationSequenceNumber"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Operation No."
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 60
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "OperationName"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Operation Name"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 150
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Stage"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Stage"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 70
        '
        'WoOpSlNbSubAssyID
        '
        Me.WoOpSlNbSubAssyID.DataPropertyName = "WoOpSlNbSubAssyID"
        Me.WoOpSlNbSubAssyID.HeaderText = "WoOpSlNbSubAssyID"
        Me.WoOpSlNbSubAssyID.Name = "WoOpSlNbSubAssyID"
        Me.WoOpSlNbSubAssyID.ReadOnly = True
        Me.WoOpSlNbSubAssyID.Visible = False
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
        'FrmChangeSubAssyLink
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(895, 401)
        Me.Controls.Add(Me.btnUpdateChanges)
        Me.Controls.Add(Me.LinkedSubAssySerialNbsDataGridView)
        Me.Controls.Add(Me.txtParentSerialNb)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FrmChangeSubAssyLink"
        Me.Text = "Change Sub Assembly Serial Number"
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LinkedSubAssySerialNbsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LinkedSubAssySerialNbsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtParentSerialNb As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataSetPPC As SigmaEms.DataSetPPC
    Friend WithEvents LinkedSubAssySerialNbsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LinkedSubAssySerialNbsTableAdapter As SigmaEms.DataSetPPCTableAdapters.LinkedSubAssySerialNbsTableAdapter
    Friend WithEvents TableAdapterManager As SigmaEms.DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents LinkedSubAssySerialNbsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents btnUpdateChanges As System.Windows.Forms.Button
    Friend WithEvents SerialNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents WoOpSlNbSubAssyID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SubAssemblyProductCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNewSlNb As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
