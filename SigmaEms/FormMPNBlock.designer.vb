<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMPNBlock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMPNBlock))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TblMPNBlockBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TblMPNBlockDataGridView = New System.Windows.Forms.DataGridView()
        Me.LblCPN = New System.Windows.Forms.Label()
        Me.LblMPN = New System.Windows.Forms.Label()
        Me.LblMFR = New System.Windows.Forms.Label()
        Me.LblBlockedType = New System.Windows.Forms.Label()
        Me.LblReference = New System.Windows.Forms.Label()
        Me.LblBlockedBy = New System.Windows.Forms.Label()
        Me.Txtcpn = New System.Windows.Forms.TextBox()
        Me.TxtMPN = New System.Windows.Forms.TextBox()
        Me.TxtMFR = New System.Windows.Forms.TextBox()
        Me.TxtBlockType = New System.Windows.Forms.TextBox()
        Me.TxtBlockref = New System.Windows.Forms.TextBox()
        Me.TxtBlockedBy = New System.Windows.Forms.TextBox()
        Me.TxtBlockedDate = New System.Windows.Forms.TextBox()
        Me.LblBlockedDate = New System.Windows.Forms.Label()
        Me.BtnAddNew = New System.Windows.Forms.Button()
        Me.BtnSave = New System.Windows.Forms.Button()
        Me.TxtBulk = New System.Windows.Forms.TextBox()
        Me.BtnBrowse = New System.Windows.Forms.Button()
        Me.BtnLoad = New System.Windows.Forms.Button()
        Me.txtfilter = New System.Windows.Forms.TextBox()
        Me.LblFilter = New System.Windows.Forms.Label()
        Me.TblMPNBlockBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetMPNBlock = New SigmaEms.DataSetMPNBlock()
        Me.TblMPNBlockTableAdapter = New SigmaEms.DataSetMPNBlockTableAdapters.TblMPNBlockTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetMPNBlockTableAdapters.TableAdapterManager()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CPN = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MPN = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DateCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MFR = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlockedType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlockReference = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlockedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlockedDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.TblMPNBlockBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblMPNBlockBindingNavigator.SuspendLayout()
        CType(Me.TblMPNBlockDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblMPNBlockBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMPNBlock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblMPNBlockBindingNavigator
        '
        Me.TblMPNBlockBindingNavigator.AddNewItem = Nothing
        Me.TblMPNBlockBindingNavigator.BindingSource = Me.TblMPNBlockBindingSource
        Me.TblMPNBlockBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblMPNBlockBindingNavigator.DeleteItem = Nothing
        Me.TblMPNBlockBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2})
        Me.TblMPNBlockBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblMPNBlockBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblMPNBlockBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblMPNBlockBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblMPNBlockBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblMPNBlockBindingNavigator.Name = "TblMPNBlockBindingNavigator"
        Me.TblMPNBlockBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblMPNBlockBindingNavigator.Size = New System.Drawing.Size(996, 25)
        Me.TblMPNBlockBindingNavigator.TabIndex = 0
        Me.TblMPNBlockBindingNavigator.Text = "BindingNavigator1"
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
        'TblMPNBlockDataGridView
        '
        Me.TblMPNBlockDataGridView.AllowUserToAddRows = False
        Me.TblMPNBlockDataGridView.AllowUserToDeleteRows = False
        Me.TblMPNBlockDataGridView.AutoGenerateColumns = False
        Me.TblMPNBlockDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblMPNBlockDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblMPNBlockDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblMPNBlockDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.CPN, Me.MPN, Me.DateCode, Me.MFR, Me.BlockedType, Me.BlockReference, Me.BlockedBy, Me.BlockedDate})
        Me.TblMPNBlockDataGridView.DataSource = Me.TblMPNBlockBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblMPNBlockDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblMPNBlockDataGridView.Location = New System.Drawing.Point(335, 46)
        Me.TblMPNBlockDataGridView.Name = "TblMPNBlockDataGridView"
        Me.TblMPNBlockDataGridView.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblMPNBlockDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.TblMPNBlockDataGridView.Size = New System.Drawing.Size(649, 429)
        Me.TblMPNBlockDataGridView.TabIndex = 1
        '
        'LblCPN
        '
        Me.LblCPN.AutoSize = True
        Me.LblCPN.Location = New System.Drawing.Point(16, 65)
        Me.LblCPN.Name = "LblCPN"
        Me.LblCPN.Size = New System.Drawing.Size(29, 13)
        Me.LblCPN.TabIndex = 2
        Me.LblCPN.Text = "CPN"
        '
        'LblMPN
        '
        Me.LblMPN.AutoSize = True
        Me.LblMPN.Location = New System.Drawing.Point(16, 101)
        Me.LblMPN.Name = "LblMPN"
        Me.LblMPN.Size = New System.Drawing.Size(31, 13)
        Me.LblMPN.TabIndex = 3
        Me.LblMPN.Text = "MPN"
        '
        'LblMFR
        '
        Me.LblMFR.AutoSize = True
        Me.LblMFR.Location = New System.Drawing.Point(16, 137)
        Me.LblMFR.Name = "LblMFR"
        Me.LblMFR.Size = New System.Drawing.Size(30, 13)
        Me.LblMFR.TabIndex = 4
        Me.LblMFR.Text = "MFR"
        '
        'LblBlockedType
        '
        Me.LblBlockedType.AutoSize = True
        Me.LblBlockedType.Location = New System.Drawing.Point(16, 174)
        Me.LblBlockedType.Name = "LblBlockedType"
        Me.LblBlockedType.Size = New System.Drawing.Size(73, 13)
        Me.LblBlockedType.TabIndex = 5
        Me.LblBlockedType.Text = "Blocked Type"
        '
        'LblReference
        '
        Me.LblReference.AutoSize = True
        Me.LblReference.Location = New System.Drawing.Point(16, 210)
        Me.LblReference.Name = "LblReference"
        Me.LblReference.Size = New System.Drawing.Size(87, 13)
        Me.LblReference.TabIndex = 6
        Me.LblReference.Text = "Block Reference"
        '
        'LblBlockedBy
        '
        Me.LblBlockedBy.AutoSize = True
        Me.LblBlockedBy.Location = New System.Drawing.Point(16, 246)
        Me.LblBlockedBy.Name = "LblBlockedBy"
        Me.LblBlockedBy.Size = New System.Drawing.Size(61, 13)
        Me.LblBlockedBy.TabIndex = 7
        Me.LblBlockedBy.Text = "Blocked By"
        '
        'Txtcpn
        '
        Me.Txtcpn.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMPNBlockBindingSource, "CPN", True))
        Me.Txtcpn.Location = New System.Drawing.Point(113, 65)
        Me.Txtcpn.Name = "Txtcpn"
        Me.Txtcpn.Size = New System.Drawing.Size(192, 20)
        Me.Txtcpn.TabIndex = 8
        '
        'TxtMPN
        '
        Me.TxtMPN.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMPNBlockBindingSource, "MPN", True))
        Me.TxtMPN.Location = New System.Drawing.Point(113, 101)
        Me.TxtMPN.Name = "TxtMPN"
        Me.TxtMPN.Size = New System.Drawing.Size(192, 20)
        Me.TxtMPN.TabIndex = 9
        '
        'TxtMFR
        '
        Me.TxtMFR.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMPNBlockBindingSource, "MFR", True))
        Me.TxtMFR.Location = New System.Drawing.Point(113, 134)
        Me.TxtMFR.Name = "TxtMFR"
        Me.TxtMFR.Size = New System.Drawing.Size(192, 20)
        Me.TxtMFR.TabIndex = 10
        '
        'TxtBlockType
        '
        Me.TxtBlockType.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMPNBlockBindingSource, "BlockedType", True))
        Me.TxtBlockType.Location = New System.Drawing.Point(113, 171)
        Me.TxtBlockType.Name = "TxtBlockType"
        Me.TxtBlockType.Size = New System.Drawing.Size(192, 20)
        Me.TxtBlockType.TabIndex = 11
        '
        'TxtBlockref
        '
        Me.TxtBlockref.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMPNBlockBindingSource, "BlockReference", True))
        Me.TxtBlockref.Location = New System.Drawing.Point(113, 207)
        Me.TxtBlockref.Name = "TxtBlockref"
        Me.TxtBlockref.Size = New System.Drawing.Size(192, 20)
        Me.TxtBlockref.TabIndex = 12
        '
        'TxtBlockedBy
        '
        Me.TxtBlockedBy.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMPNBlockBindingSource, "BlockedBy", True))
        Me.TxtBlockedBy.Location = New System.Drawing.Point(113, 246)
        Me.TxtBlockedBy.Name = "TxtBlockedBy"
        Me.TxtBlockedBy.ReadOnly = True
        Me.TxtBlockedBy.Size = New System.Drawing.Size(192, 20)
        Me.TxtBlockedBy.TabIndex = 13
        '
        'TxtBlockedDate
        '
        Me.TxtBlockedDate.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMPNBlockBindingSource, "BlockedDate", True))
        Me.TxtBlockedDate.Location = New System.Drawing.Point(113, 281)
        Me.TxtBlockedDate.Name = "TxtBlockedDate"
        Me.TxtBlockedDate.ReadOnly = True
        Me.TxtBlockedDate.Size = New System.Drawing.Size(192, 20)
        Me.TxtBlockedDate.TabIndex = 14
        '
        'LblBlockedDate
        '
        Me.LblBlockedDate.AutoSize = True
        Me.LblBlockedDate.Location = New System.Drawing.Point(16, 281)
        Me.LblBlockedDate.Name = "LblBlockedDate"
        Me.LblBlockedDate.Size = New System.Drawing.Size(72, 13)
        Me.LblBlockedDate.TabIndex = 15
        Me.LblBlockedDate.Text = "Blocked Date"
        '
        'BtnAddNew
        '
        Me.BtnAddNew.Location = New System.Drawing.Point(230, 2)
        Me.BtnAddNew.Name = "BtnAddNew"
        Me.BtnAddNew.Size = New System.Drawing.Size(75, 23)
        Me.BtnAddNew.TabIndex = 16
        Me.BtnAddNew.Text = "Add New"
        Me.BtnAddNew.UseVisualStyleBackColor = True
        '
        'BtnSave
        '
        Me.BtnSave.Location = New System.Drawing.Point(135, 343)
        Me.BtnSave.Name = "BtnSave"
        Me.BtnSave.Size = New System.Drawing.Size(75, 23)
        Me.BtnSave.TabIndex = 17
        Me.BtnSave.Text = "Save"
        Me.BtnSave.UseVisualStyleBackColor = True
        '
        'TxtBulk
        '
        Me.TxtBulk.Location = New System.Drawing.Point(335, 481)
        Me.TxtBulk.Name = "TxtBulk"
        Me.TxtBulk.Size = New System.Drawing.Size(355, 20)
        Me.TxtBulk.TabIndex = 18
        '
        'BtnBrowse
        '
        Me.BtnBrowse.Location = New System.Drawing.Point(724, 481)
        Me.BtnBrowse.Name = "BtnBrowse"
        Me.BtnBrowse.Size = New System.Drawing.Size(75, 23)
        Me.BtnBrowse.TabIndex = 19
        Me.BtnBrowse.Text = "Browse"
        Me.BtnBrowse.UseVisualStyleBackColor = True
        '
        'BtnLoad
        '
        Me.BtnLoad.Location = New System.Drawing.Point(827, 481)
        Me.BtnLoad.Name = "BtnLoad"
        Me.BtnLoad.Size = New System.Drawing.Size(75, 23)
        Me.BtnLoad.TabIndex = 20
        Me.BtnLoad.Text = "Load"
        Me.BtnLoad.UseVisualStyleBackColor = True
        '
        'txtfilter
        '
        Me.txtfilter.Location = New System.Drawing.Point(422, 12)
        Me.txtfilter.Name = "txtfilter"
        Me.txtfilter.Size = New System.Drawing.Size(207, 20)
        Me.txtfilter.TabIndex = 21
        '
        'LblFilter
        '
        Me.LblFilter.AutoSize = True
        Me.LblFilter.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.LblFilter.Location = New System.Drawing.Point(650, 18)
        Me.LblFilter.Name = "LblFilter"
        Me.LblFilter.Size = New System.Drawing.Size(29, 13)
        Me.LblFilter.TabIndex = 22
        Me.LblFilter.Text = "Filter"
        '
        'TblMPNBlockBindingSource
        '
        Me.TblMPNBlockBindingSource.DataMember = "TblMPNBlock"
        Me.TblMPNBlockBindingSource.DataSource = Me.DataSetMPNBlock
        '
        'DataSetMPNBlock
        '
        Me.DataSetMPNBlock.DataSetName = "DataSetMPNBlock"
        Me.DataSetMPNBlock.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblMPNBlockTableAdapter
        '
        Me.TblMPNBlockTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.TblMPNBlockTableAdapter = Me.TblMPNBlockTableAdapter
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetMPNBlockTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'CPN
        '
        Me.CPN.DataPropertyName = "CPN"
        Me.CPN.HeaderText = "CPN"
        Me.CPN.Name = "CPN"
        Me.CPN.ReadOnly = True
        '
        'MPN
        '
        Me.MPN.DataPropertyName = "MPN"
        Me.MPN.HeaderText = "MPN"
        Me.MPN.Name = "MPN"
        Me.MPN.ReadOnly = True
        '
        'DateCode
        '
        Me.DateCode.DataPropertyName = "DateCode"
        Me.DateCode.HeaderText = "DateCode"
        Me.DateCode.Name = "DateCode"
        Me.DateCode.ReadOnly = True
        '
        'MFR
        '
        Me.MFR.DataPropertyName = "MFR"
        Me.MFR.HeaderText = "MFR"
        Me.MFR.Name = "MFR"
        Me.MFR.ReadOnly = True
        '
        'BlockedType
        '
        Me.BlockedType.DataPropertyName = "BlockedType"
        Me.BlockedType.HeaderText = "BlockedType"
        Me.BlockedType.Name = "BlockedType"
        Me.BlockedType.ReadOnly = True
        '
        'BlockReference
        '
        Me.BlockReference.DataPropertyName = "BlockReference"
        Me.BlockReference.HeaderText = "BlockReference"
        Me.BlockReference.Name = "BlockReference"
        Me.BlockReference.ReadOnly = True
        '
        'BlockedBy
        '
        Me.BlockedBy.DataPropertyName = "BlockedBy"
        Me.BlockedBy.HeaderText = "BlockedBy"
        Me.BlockedBy.Name = "BlockedBy"
        Me.BlockedBy.ReadOnly = True
        '
        'BlockedDate
        '
        Me.BlockedDate.DataPropertyName = "BlockedDate"
        Me.BlockedDate.HeaderText = "BlockedDate"
        Me.BlockedDate.Name = "BlockedDate"
        Me.BlockedDate.ReadOnly = True
        '
        'FormMPNBlock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(996, 517)
        Me.Controls.Add(Me.LblFilter)
        Me.Controls.Add(Me.txtfilter)
        Me.Controls.Add(Me.BtnLoad)
        Me.Controls.Add(Me.BtnBrowse)
        Me.Controls.Add(Me.TxtBulk)
        Me.Controls.Add(Me.BtnSave)
        Me.Controls.Add(Me.BtnAddNew)
        Me.Controls.Add(Me.LblBlockedDate)
        Me.Controls.Add(Me.TxtBlockedDate)
        Me.Controls.Add(Me.TxtBlockedBy)
        Me.Controls.Add(Me.TxtBlockref)
        Me.Controls.Add(Me.TxtBlockType)
        Me.Controls.Add(Me.TxtMFR)
        Me.Controls.Add(Me.TxtMPN)
        Me.Controls.Add(Me.Txtcpn)
        Me.Controls.Add(Me.LblBlockedBy)
        Me.Controls.Add(Me.LblReference)
        Me.Controls.Add(Me.LblBlockedType)
        Me.Controls.Add(Me.LblMFR)
        Me.Controls.Add(Me.LblMPN)
        Me.Controls.Add(Me.LblCPN)
        Me.Controls.Add(Me.TblMPNBlockDataGridView)
        Me.Controls.Add(Me.TblMPNBlockBindingNavigator)
        Me.Name = "FormMPNBlock"
        Me.Text = "FormMPNBloack"
        CType(Me.TblMPNBlockBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblMPNBlockBindingNavigator.ResumeLayout(False)
        Me.TblMPNBlockBindingNavigator.PerformLayout()
        CType(Me.TblMPNBlockDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblMPNBlockBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMPNBlock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetMPNBlock As DataSetMPNBlock
    Friend WithEvents TblMPNBlockBindingSource As BindingSource
    Friend WithEvents TblMPNBlockTableAdapter As DataSetMPNBlockTableAdapters.TblMPNBlockTableAdapter
    Friend WithEvents TableAdapterManager As DataSetMPNBlockTableAdapters.TableAdapterManager
    Friend WithEvents TblMPNBlockBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TblMPNBlockDataGridView As DataGridView
    Friend WithEvents LblCPN As Label
    Friend WithEvents LblMPN As Label
    Friend WithEvents LblMFR As Label
    Friend WithEvents LblBlockedType As Label
    Friend WithEvents LblReference As Label
    Friend WithEvents LblBlockedBy As Label
    Friend WithEvents Txtcpn As TextBox
    Friend WithEvents TxtMPN As TextBox
    Friend WithEvents TxtMFR As TextBox
    Friend WithEvents TxtBlockType As TextBox
    Friend WithEvents TxtBlockref As TextBox
    Friend WithEvents TxtBlockedBy As TextBox
    Friend WithEvents TxtBlockedDate As TextBox
    Friend WithEvents LblBlockedDate As Label
    Friend WithEvents BtnAddNew As Button
    Friend WithEvents BtnSave As Button
    Friend WithEvents TxtBulk As TextBox
    Friend WithEvents BtnBrowse As Button
    Friend WithEvents BtnLoad As Button
    Friend WithEvents txtfilter As TextBox
    Friend WithEvents LblFilter As Label
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents CPN As DataGridViewTextBoxColumn
    Friend WithEvents MPN As DataGridViewTextBoxColumn
    Friend WithEvents DateCode As DataGridViewTextBoxColumn
    Friend WithEvents MFR As DataGridViewTextBoxColumn
    Friend WithEvents BlockedType As DataGridViewTextBoxColumn
    Friend WithEvents BlockReference As DataGridViewTextBoxColumn
    Friend WithEvents BlockedBy As DataGridViewTextBoxColumn
    Friend WithEvents BlockedDate As DataGridViewTextBoxColumn
End Class
