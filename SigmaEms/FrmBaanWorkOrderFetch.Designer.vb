<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBaanWorkOrderFetch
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmBaanWorkOrderFetch))
        Me.BaanReleasedPrdOrdersBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BaanReleasedPrdOrdersDataGridView = New System.Windows.Forms.DataGridView()
        Me.SelectWo = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.btnListBaanWo = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtLastEpbInSigma = New System.Windows.Forms.TextBox()
        Me.btnCreateWo = New System.Windows.Forms.Button()
        Me.OrderNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Qty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BaanReleasedPrdOrdersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetLiveBaan = New SigmaEms.DataSetLiveBaan()
        Me.BaanReleasedPrdOrdersTableAdapter = New SigmaEms.DataSetLiveBaanTableAdapters.BaanReleasedPrdOrdersTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetLiveBaanTableAdapters.TableAdapterManager()
        Me.txtFilter = New System.Windows.Forms.TextBox()
        Me.filterLabel = New System.Windows.Forms.Label()
        CType(Me.BaanReleasedPrdOrdersBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BaanReleasedPrdOrdersBindingNavigator.SuspendLayout()
        CType(Me.BaanReleasedPrdOrdersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BaanReleasedPrdOrdersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetLiveBaan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BaanReleasedPrdOrdersBindingNavigator
        '
        Me.BaanReleasedPrdOrdersBindingNavigator.AddNewItem = Nothing
        Me.BaanReleasedPrdOrdersBindingNavigator.BindingSource = Me.BaanReleasedPrdOrdersBindingSource
        Me.BaanReleasedPrdOrdersBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.BaanReleasedPrdOrdersBindingNavigator.DeleteItem = Nothing
        Me.BaanReleasedPrdOrdersBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.BaanReleasedPrdOrdersBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.BaanReleasedPrdOrdersBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BaanReleasedPrdOrdersBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BaanReleasedPrdOrdersBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BaanReleasedPrdOrdersBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BaanReleasedPrdOrdersBindingNavigator.Name = "BaanReleasedPrdOrdersBindingNavigator"
        Me.BaanReleasedPrdOrdersBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.BaanReleasedPrdOrdersBindingNavigator.Size = New System.Drawing.Size(709, 25)
        Me.BaanReleasedPrdOrdersBindingNavigator.TabIndex = 0
        Me.BaanReleasedPrdOrdersBindingNavigator.Text = "BindingNavigator1"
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
        'BaanReleasedPrdOrdersDataGridView
        '
        Me.BaanReleasedPrdOrdersDataGridView.AllowUserToAddRows = False
        Me.BaanReleasedPrdOrdersDataGridView.AllowUserToDeleteRows = False
        Me.BaanReleasedPrdOrdersDataGridView.AutoGenerateColumns = False
        Me.BaanReleasedPrdOrdersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.BaanReleasedPrdOrdersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SelectWo, Me.OrderNo, Me.Qty, Me.ProductCode, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn5})
        Me.BaanReleasedPrdOrdersDataGridView.DataSource = Me.BaanReleasedPrdOrdersBindingSource
        Me.BaanReleasedPrdOrdersDataGridView.Location = New System.Drawing.Point(12, 116)
        Me.BaanReleasedPrdOrdersDataGridView.Name = "BaanReleasedPrdOrdersDataGridView"
        Me.BaanReleasedPrdOrdersDataGridView.Size = New System.Drawing.Size(686, 305)
        Me.BaanReleasedPrdOrdersDataGridView.TabIndex = 2
        '
        'SelectWo
        '
        Me.SelectWo.HeaderText = "Select"
        Me.SelectWo.Name = "SelectWo"
        Me.SelectWo.Width = 70
        '
        'btnListBaanWo
        '
        Me.btnListBaanWo.Location = New System.Drawing.Point(12, 35)
        Me.btnListBaanWo.Name = "btnListBaanWo"
        Me.btnListBaanWo.Size = New System.Drawing.Size(114, 23)
        Me.btnListBaanWo.TabIndex = 3
        Me.btnListBaanWo.Text = "List Work Orders"
        Me.btnListBaanWo.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(238, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(189, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Last EPB work order created in Sigma:"
        '
        'txtLastEpbInSigma
        '
        Me.txtLastEpbInSigma.Location = New System.Drawing.Point(433, 37)
        Me.txtLastEpbInSigma.Name = "txtLastEpbInSigma"
        Me.txtLastEpbInSigma.Size = New System.Drawing.Size(111, 20)
        Me.txtLastEpbInSigma.TabIndex = 5
        '
        'btnCreateWo
        '
        Me.btnCreateWo.Location = New System.Drawing.Point(12, 437)
        Me.btnCreateWo.Name = "btnCreateWo"
        Me.btnCreateWo.Size = New System.Drawing.Size(213, 23)
        Me.btnCreateWo.TabIndex = 6
        Me.btnCreateWo.Text = "Create Selected Work Orders in Sigma"
        Me.btnCreateWo.UseVisualStyleBackColor = True
        '
        'OrderNo
        '
        Me.OrderNo.DataPropertyName = "OrderNo"
        Me.OrderNo.HeaderText = "Order No."
        Me.OrderNo.Name = "OrderNo"
        Me.OrderNo.ReadOnly = True
        '
        'Qty
        '
        Me.Qty.DataPropertyName = "Qty"
        Me.Qty.HeaderText = "Qty"
        Me.Qty.Name = "Qty"
        Me.Qty.ReadOnly = True
        Me.Qty.Width = 60
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        Me.ProductCode.Width = 150
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "WareHouse"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Ware House"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "PlanStartDate"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Plan Start Date"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 140
        '
        'BaanReleasedPrdOrdersBindingSource
        '
        Me.BaanReleasedPrdOrdersBindingSource.DataMember = "BaanReleasedPrdOrders"
        Me.BaanReleasedPrdOrdersBindingSource.DataSource = Me.DataSetLiveBaan
        '
        'DataSetLiveBaan
        '
        Me.DataSetLiveBaan.DataSetName = "DataSetLiveBaan"
        Me.DataSetLiveBaan.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BaanReleasedPrdOrdersTableAdapter
        '
        Me.BaanReleasedPrdOrdersTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BaanReleasedPrdOrdersTableAdapter = Me.BaanReleasedPrdOrdersTableAdapter
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetLiveBaanTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'txtFilter
        '
        Me.txtFilter.Location = New System.Drawing.Point(12, 75)
        Me.txtFilter.Name = "txtFilter"
        Me.txtFilter.Size = New System.Drawing.Size(223, 20)
        Me.txtFilter.TabIndex = 50
        '
        'filterLabel
        '
        Me.filterLabel.AutoSize = True
        Me.filterLabel.BackColor = System.Drawing.SystemColors.Info
        Me.filterLabel.Location = New System.Drawing.Point(241, 78)
        Me.filterLabel.Name = "filterLabel"
        Me.filterLabel.Size = New System.Drawing.Size(29, 13)
        Me.filterLabel.TabIndex = 49
        Me.filterLabel.Text = "Filter"
        '
        'FrmBaanWorkOrderFetch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(709, 479)
        Me.Controls.Add(Me.txtFilter)
        Me.Controls.Add(Me.filterLabel)
        Me.Controls.Add(Me.btnCreateWo)
        Me.Controls.Add(Me.txtLastEpbInSigma)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnListBaanWo)
        Me.Controls.Add(Me.BaanReleasedPrdOrdersDataGridView)
        Me.Controls.Add(Me.BaanReleasedPrdOrdersBindingNavigator)
        Me.Name = "FrmBaanWorkOrderFetch"
        Me.Text = "BAAN Work Orders"
        CType(Me.BaanReleasedPrdOrdersBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BaanReleasedPrdOrdersBindingNavigator.ResumeLayout(False)
        Me.BaanReleasedPrdOrdersBindingNavigator.PerformLayout()
        CType(Me.BaanReleasedPrdOrdersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BaanReleasedPrdOrdersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetLiveBaan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetLiveBaan As DataSetLiveBaan
    Friend WithEvents BaanReleasedPrdOrdersBindingSource As BindingSource
    Friend WithEvents BaanReleasedPrdOrdersTableAdapter As DataSetLiveBaanTableAdapters.BaanReleasedPrdOrdersTableAdapter
    Friend WithEvents TableAdapterManager As DataSetLiveBaanTableAdapters.TableAdapterManager
    Friend WithEvents BaanReleasedPrdOrdersBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents BaanReleasedPrdOrdersDataGridView As DataGridView
    Friend WithEvents btnListBaanWo As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtLastEpbInSigma As TextBox
    Friend WithEvents btnCreateWo As Button
    Friend WithEvents SelectWo As DataGridViewCheckBoxColumn
    Friend WithEvents OrderNo As DataGridViewTextBoxColumn
    Friend WithEvents Qty As DataGridViewTextBoxColumn
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents txtFilter As TextBox
    Friend WithEvents filterLabel As Label
End Class
