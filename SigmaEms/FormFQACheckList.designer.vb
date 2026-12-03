<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormFQACheckList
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
        Dim USLLabel As System.Windows.Forms.Label
        Dim LSLLabel As System.Windows.Forms.Label
        Dim UnitLabel As System.Windows.Forms.Label
        Dim SpecificationLabel As System.Windows.Forms.Label
        Dim LocationOrRequirmentLabel As System.Windows.Forms.Label
        Dim CheckPointsLabel As System.Windows.Forms.Label
        Dim BalloonNumberLabel As System.Windows.Forms.Label
        Dim Label7 As System.Windows.Forms.Label
        Dim BalloonNumberLabel1 As System.Windows.Forms.Label
        Dim CheckPointsLabel1 As System.Windows.Forms.Label
        Dim LocationOrRequirmentLabel1 As System.Windows.Forms.Label
        Dim SpecificationLabel1 As System.Windows.Forms.Label
        Dim UnitLabel1 As System.Windows.Forms.Label
        Dim LSLLabel1 As System.Windows.Forms.Label
        Dim USLLabel1 As System.Windows.Forms.Label
        Dim Label9 As System.Windows.Forms.Label
        Dim Label10 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormFQACheckList))
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPageOperator = New System.Windows.Forms.TabPage()
        Me.CheckListReferenceImage = New System.Windows.Forms.PictureBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LocationOrRequirmentTextBox1 = New System.Windows.Forms.TextBox()
        Me.FQACheckList1BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetQa = New SigmaEms.DataSetQa()
        Me.woChecklistMasterID = New System.Windows.Forms.TextBox()
        Me.woFQAChecklistId = New System.Windows.Forms.TextBox()
        Me.btnSaveActual = New System.Windows.Forms.Button()
        Me.txtMeasurementTool = New System.Windows.Forms.TextBox()
        Me.chkOk = New System.Windows.Forms.CheckBox()
        Me.txtActual = New System.Windows.Forms.TextBox()
        Me.BindingNavigator2 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem1 = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem1 = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem1 = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.FQACheckListIDTextBox = New System.Windows.Forms.TextBox()
        Me.FQACheckListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.USLTextBox1 = New System.Windows.Forms.TextBox()
        Me.LSLTextBox1 = New System.Windows.Forms.TextBox()
        Me.FQACheckListMasterIDTextBox1 = New System.Windows.Forms.TextBox()
        Me.UnitTextBox1 = New System.Windows.Forms.TextBox()
        Me.BalloonNumberTextBox1 = New System.Windows.Forms.TextBox()
        Me.SpecificationTextBox1 = New System.Windows.Forms.TextBox()
        Me.CheckPointsTextBox1 = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtSerialNumber = New System.Windows.Forms.TextBox()
        Me.TabPagePQE = New System.Windows.Forms.TabPage()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnChooseAndUploadRefrenceImage = New System.Windows.Forms.Button()
        Me.RefrenceImage = New System.Windows.Forms.PictureBox()
        Me.btnSaveChekList = New System.Windows.Forms.Button()
        Me.txtFQACheckListID = New System.Windows.Forms.TextBox()
        Me.FQACheckListMasterIDTextBox = New System.Windows.Forms.TextBox()
        Me.BindingNavigator1 = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BalloonNumberTextBox = New System.Windows.Forms.TextBox()
        Me.CheckPointsTextBox = New System.Windows.Forms.TextBox()
        Me.LocationOrRequirmentTextBox = New System.Windows.Forms.TextBox()
        Me.SpecificationTextBox = New System.Windows.Forms.TextBox()
        Me.UnitTextBox = New System.Windows.Forms.TextBox()
        Me.LSLTextBox = New System.Windows.Forms.TextBox()
        Me.USLTextBox = New System.Windows.Forms.TextBox()
        Me.btnChooseAndUpload = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.BallonDiagramImageBox = New System.Windows.Forms.PictureBox()
        Me.BtnAddNew = New System.Windows.Forms.Button()
        Me.txtReasonForChange = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtRevisionNumber = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDocumentName = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.FQACheckListMasterAdvancedDataGridView = New Zuby.ADGV.AdvancedDataGridView()
        Me.ProductCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DocumentName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RevNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReasonForChange = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CreatedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FQACheckListMasterID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OperationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FQACheckListMasterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbStage = New System.Windows.Forms.ComboBox()
        Me.OperationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbProducts = New System.Windows.Forms.ComboBox()
        Me.ProductListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.ProductListTableAdapter = New SigmaEms.DataSetPPCTableAdapters.ProductListTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPPCTableAdapters.TableAdapterManager()
        Me.OperationTableAdapter = New SigmaEms.DataSetMasterTableAdapters.OperationTableAdapter()
        Me.FQACheckListMasterTableAdapter = New SigmaEms.DataSetMasterTableAdapters.FQACheckListMasterTableAdapter()
        Me.TableAdapterManager1 = New SigmaEms.DataSetMasterTableAdapters.TableAdapterManager()
        Me.FQACheckListTableAdapter = New SigmaEms.DataSetQaTableAdapters.FQACheckListTableAdapter()
        Me.TableAdapterManager2 = New SigmaEms.DataSetQaTableAdapters.TableAdapterManager()
        Me.FQACheckList1TableAdapter = New SigmaEms.DataSetQaTableAdapters.FQACheckList1TableAdapter()
        USLLabel = New System.Windows.Forms.Label()
        LSLLabel = New System.Windows.Forms.Label()
        UnitLabel = New System.Windows.Forms.Label()
        SpecificationLabel = New System.Windows.Forms.Label()
        LocationOrRequirmentLabel = New System.Windows.Forms.Label()
        CheckPointsLabel = New System.Windows.Forms.Label()
        BalloonNumberLabel = New System.Windows.Forms.Label()
        Label7 = New System.Windows.Forms.Label()
        BalloonNumberLabel1 = New System.Windows.Forms.Label()
        CheckPointsLabel1 = New System.Windows.Forms.Label()
        LocationOrRequirmentLabel1 = New System.Windows.Forms.Label()
        SpecificationLabel1 = New System.Windows.Forms.Label()
        UnitLabel1 = New System.Windows.Forms.Label()
        LSLLabel1 = New System.Windows.Forms.Label()
        USLLabel1 = New System.Windows.Forms.Label()
        Label9 = New System.Windows.Forms.Label()
        Label10 = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.TabPageOperator.SuspendLayout()
        CType(Me.CheckListReferenceImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.FQACheckList1BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator2.SuspendLayout()
        CType(Me.FQACheckListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPagePQE.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.RefrenceImage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BindingNavigator1.SuspendLayout()
        CType(Me.BallonDiagramImageBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FQACheckListMasterAdvancedDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FQACheckListMasterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'USLLabel
        '
        USLLabel.AutoSize = True
        USLLabel.Location = New System.Drawing.Point(5, 297)
        USLLabel.Name = "USLLabel"
        USLLabel.Size = New System.Drawing.Size(31, 13)
        USLLabel.TabIndex = 16
        USLLabel.Text = "USL:"
        '
        'LSLLabel
        '
        LSLLabel.AutoSize = True
        LSLLabel.Location = New System.Drawing.Point(5, 271)
        LSLLabel.Name = "LSLLabel"
        LSLLabel.Size = New System.Drawing.Size(29, 13)
        LSLLabel.TabIndex = 14
        LSLLabel.Text = "LSL:"
        '
        'UnitLabel
        '
        UnitLabel.AutoSize = True
        UnitLabel.Location = New System.Drawing.Point(5, 245)
        UnitLabel.Name = "UnitLabel"
        UnitLabel.Size = New System.Drawing.Size(29, 13)
        UnitLabel.TabIndex = 12
        UnitLabel.Text = "Unit:"
        '
        'SpecificationLabel
        '
        SpecificationLabel.AutoSize = True
        SpecificationLabel.Location = New System.Drawing.Point(5, 219)
        SpecificationLabel.Name = "SpecificationLabel"
        SpecificationLabel.Size = New System.Drawing.Size(71, 13)
        SpecificationLabel.TabIndex = 10
        SpecificationLabel.Text = "Specification:"
        '
        'LocationOrRequirmentLabel
        '
        LocationOrRequirmentLabel.AutoSize = True
        LocationOrRequirmentLabel.Location = New System.Drawing.Point(5, 137)
        LocationOrRequirmentLabel.Name = "LocationOrRequirmentLabel"
        LocationOrRequirmentLabel.Size = New System.Drawing.Size(122, 13)
        LocationOrRequirmentLabel.TabIndex = 8
        LocationOrRequirmentLabel.Text = "Location Or Requirment:"
        '
        'CheckPointsLabel
        '
        CheckPointsLabel.AutoSize = True
        CheckPointsLabel.Location = New System.Drawing.Point(5, 61)
        CheckPointsLabel.Name = "CheckPointsLabel"
        CheckPointsLabel.Size = New System.Drawing.Size(73, 13)
        CheckPointsLabel.TabIndex = 6
        CheckPointsLabel.Text = "Check Points:"
        '
        'BalloonNumberLabel
        '
        BalloonNumberLabel.AutoSize = True
        BalloonNumberLabel.Location = New System.Drawing.Point(5, 41)
        BalloonNumberLabel.Name = "BalloonNumberLabel"
        BalloonNumberLabel.Size = New System.Drawing.Size(85, 13)
        BalloonNumberLabel.TabIndex = 4
        BalloonNumberLabel.Text = "Balloon Number:"
        '
        'Label7
        '
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(215, 38)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(89, 13)
        Label7.TabIndex = 21
        Label7.Text = "Refrence Image :"
        '
        'BalloonNumberLabel1
        '
        BalloonNumberLabel1.AutoSize = True
        BalloonNumberLabel1.Location = New System.Drawing.Point(4, 48)
        BalloonNumberLabel1.Name = "BalloonNumberLabel1"
        BalloonNumberLabel1.Size = New System.Drawing.Size(85, 13)
        BalloonNumberLabel1.TabIndex = 6
        BalloonNumberLabel1.Text = "Balloon Number:"
        '
        'CheckPointsLabel1
        '
        CheckPointsLabel1.AutoSize = True
        CheckPointsLabel1.Location = New System.Drawing.Point(4, 74)
        CheckPointsLabel1.Name = "CheckPointsLabel1"
        CheckPointsLabel1.Size = New System.Drawing.Size(73, 13)
        CheckPointsLabel1.TabIndex = 8
        CheckPointsLabel1.Text = "Check Points:"
        '
        'LocationOrRequirmentLabel1
        '
        LocationOrRequirmentLabel1.AutoSize = True
        LocationOrRequirmentLabel1.Location = New System.Drawing.Point(4, 157)
        LocationOrRequirmentLabel1.Name = "LocationOrRequirmentLabel1"
        LocationOrRequirmentLabel1.Size = New System.Drawing.Size(122, 13)
        LocationOrRequirmentLabel1.TabIndex = 10
        LocationOrRequirmentLabel1.Text = "Location Or Requirment:"
        '
        'SpecificationLabel1
        '
        SpecificationLabel1.AutoSize = True
        SpecificationLabel1.Location = New System.Drawing.Point(4, 295)
        SpecificationLabel1.Name = "SpecificationLabel1"
        SpecificationLabel1.Size = New System.Drawing.Size(71, 13)
        SpecificationLabel1.TabIndex = 12
        SpecificationLabel1.Text = "Specification:"
        '
        'UnitLabel1
        '
        UnitLabel1.AutoSize = True
        UnitLabel1.Location = New System.Drawing.Point(4, 321)
        UnitLabel1.Name = "UnitLabel1"
        UnitLabel1.Size = New System.Drawing.Size(29, 13)
        UnitLabel1.TabIndex = 14
        UnitLabel1.Text = "Unit:"
        '
        'LSLLabel1
        '
        LSLLabel1.AutoSize = True
        LSLLabel1.Location = New System.Drawing.Point(4, 347)
        LSLLabel1.Name = "LSLLabel1"
        LSLLabel1.Size = New System.Drawing.Size(29, 13)
        LSLLabel1.TabIndex = 16
        LSLLabel1.Text = "LSL:"
        '
        'USLLabel1
        '
        USLLabel1.AutoSize = True
        USLLabel1.Location = New System.Drawing.Point(4, 373)
        USLLabel1.Name = "USLLabel1"
        USLLabel1.Size = New System.Drawing.Size(31, 13)
        USLLabel1.TabIndex = 18
        USLLabel1.Text = "USL:"
        '
        'Label9
        '
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(6, 418)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(37, 13)
        Label9.TabIndex = 22
        Label9.Text = "Actual"
        '
        'Label10
        '
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(6, 454)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(89, 13)
        Label10.TabIndex = 25
        Label10.Text = "Measurment Tool"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPageOperator)
        Me.TabControl1.Controls.Add(Me.TabPagePQE)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1245, 677)
        Me.TabControl1.TabIndex = 0
        '
        'TabPageOperator
        '
        Me.TabPageOperator.BackColor = System.Drawing.Color.MintCream
        Me.TabPageOperator.Controls.Add(Me.CheckListReferenceImage)
        Me.TabPageOperator.Controls.Add(Me.GroupBox1)
        Me.TabPageOperator.Controls.Add(Me.Label8)
        Me.TabPageOperator.Controls.Add(Me.txtSerialNumber)
        Me.TabPageOperator.Location = New System.Drawing.Point(4, 22)
        Me.TabPageOperator.Name = "TabPageOperator"
        Me.TabPageOperator.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageOperator.Size = New System.Drawing.Size(1237, 651)
        Me.TabPageOperator.TabIndex = 0
        Me.TabPageOperator.Text = "Operator"
        '
        'CheckListReferenceImage
        '
        Me.CheckListReferenceImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.CheckListReferenceImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CheckListReferenceImage.Location = New System.Drawing.Point(528, 32)
        Me.CheckListReferenceImage.Name = "CheckListReferenceImage"
        Me.CheckListReferenceImage.Size = New System.Drawing.Size(701, 593)
        Me.CheckListReferenceImage.TabIndex = 21
        Me.CheckListReferenceImage.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LocationOrRequirmentTextBox1)
        Me.GroupBox1.Controls.Add(Me.woChecklistMasterID)
        Me.GroupBox1.Controls.Add(Me.woFQAChecklistId)
        Me.GroupBox1.Controls.Add(Me.btnSaveActual)
        Me.GroupBox1.Controls.Add(Label10)
        Me.GroupBox1.Controls.Add(Me.txtMeasurementTool)
        Me.GroupBox1.Controls.Add(Me.chkOk)
        Me.GroupBox1.Controls.Add(Label9)
        Me.GroupBox1.Controls.Add(Me.txtActual)
        Me.GroupBox1.Controls.Add(Me.BindingNavigator2)
        Me.GroupBox1.Controls.Add(Me.FQACheckListIDTextBox)
        Me.GroupBox1.Controls.Add(Me.USLTextBox1)
        Me.GroupBox1.Controls.Add(USLLabel1)
        Me.GroupBox1.Controls.Add(Me.LSLTextBox1)
        Me.GroupBox1.Controls.Add(Me.FQACheckListMasterIDTextBox1)
        Me.GroupBox1.Controls.Add(LSLLabel1)
        Me.GroupBox1.Controls.Add(BalloonNumberLabel1)
        Me.GroupBox1.Controls.Add(Me.UnitTextBox1)
        Me.GroupBox1.Controls.Add(Me.BalloonNumberTextBox1)
        Me.GroupBox1.Controls.Add(UnitLabel1)
        Me.GroupBox1.Controls.Add(CheckPointsLabel1)
        Me.GroupBox1.Controls.Add(Me.SpecificationTextBox1)
        Me.GroupBox1.Controls.Add(Me.CheckPointsTextBox1)
        Me.GroupBox1.Controls.Add(SpecificationLabel1)
        Me.GroupBox1.Controls.Add(LocationOrRequirmentLabel1)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 32)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(511, 593)
        Me.GroupBox1.TabIndex = 20
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Check List"
        '
        'LocationOrRequirmentTextBox1
        '
        Me.LocationOrRequirmentTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "LocationOrRequirment", True))
        Me.LocationOrRequirmentTextBox1.Location = New System.Drawing.Point(140, 154)
        Me.LocationOrRequirmentTextBox1.Multiline = True
        Me.LocationOrRequirmentTextBox1.Name = "LocationOrRequirmentTextBox1"
        Me.LocationOrRequirmentTextBox1.ReadOnly = True
        Me.LocationOrRequirmentTextBox1.Size = New System.Drawing.Size(365, 132)
        Me.LocationOrRequirmentTextBox1.TabIndex = 11
        '
        'FQACheckList1BindingSource
        '
        Me.FQACheckList1BindingSource.DataMember = "FQACheckList1"
        Me.FQACheckList1BindingSource.DataSource = Me.DataSetQa
        '
        'DataSetQa
        '
        Me.DataSetQa.DataSetName = "DataSetQa"
        Me.DataSetQa.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'woChecklistMasterID
        '
        Me.woChecklistMasterID.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "FQACheckListMasterID", True))
        Me.woChecklistMasterID.Location = New System.Drawing.Point(249, 216)
        Me.woChecklistMasterID.Name = "woChecklistMasterID"
        Me.woChecklistMasterID.Size = New System.Drawing.Size(100, 20)
        Me.woChecklistMasterID.TabIndex = 28
        '
        'woFQAChecklistId
        '
        Me.woFQAChecklistId.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "FQACheckListID", True))
        Me.woFQAChecklistId.Location = New System.Drawing.Point(140, 216)
        Me.woFQAChecklistId.Name = "woFQAChecklistId"
        Me.woFQAChecklistId.Size = New System.Drawing.Size(100, 20)
        Me.woFQAChecklistId.TabIndex = 27
        '
        'btnSaveActual
        '
        Me.btnSaveActual.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnSaveActual.Location = New System.Drawing.Point(140, 492)
        Me.btnSaveActual.Name = "btnSaveActual"
        Me.btnSaveActual.Size = New System.Drawing.Size(75, 23)
        Me.btnSaveActual.TabIndex = 26
        Me.btnSaveActual.Text = "Save"
        Me.btnSaveActual.UseVisualStyleBackColor = False
        '
        'txtMeasurementTool
        '
        Me.txtMeasurementTool.Location = New System.Drawing.Point(140, 451)
        Me.txtMeasurementTool.Name = "txtMeasurementTool"
        Me.txtMeasurementTool.Size = New System.Drawing.Size(209, 20)
        Me.txtMeasurementTool.TabIndex = 24
        '
        'chkOk
        '
        Me.chkOk.AutoSize = True
        Me.chkOk.Location = New System.Drawing.Point(255, 418)
        Me.chkOk.Name = "chkOk"
        Me.chkOk.Size = New System.Drawing.Size(40, 17)
        Me.chkOk.TabIndex = 23
        Me.chkOk.Text = "Ok"
        Me.chkOk.UseVisualStyleBackColor = True
        '
        'txtActual
        '
        Me.txtActual.Location = New System.Drawing.Point(140, 415)
        Me.txtActual.Name = "txtActual"
        Me.txtActual.Size = New System.Drawing.Size(100, 20)
        Me.txtActual.TabIndex = 21
        '
        'BindingNavigator2
        '
        Me.BindingNavigator2.AddNewItem = Me.BindingNavigatorAddNewItem1
        Me.BindingNavigator2.BindingSource = Me.FQACheckList1BindingSource
        Me.BindingNavigator2.CountItem = Me.BindingNavigatorCountItem1
        Me.BindingNavigator2.DeleteItem = Me.BindingNavigatorDeleteItem1
        Me.BindingNavigator2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem1, Me.BindingNavigatorMovePreviousItem1, Me.BindingNavigatorSeparator3, Me.BindingNavigatorPositionItem1, Me.BindingNavigatorCountItem1, Me.BindingNavigatorSeparator4, Me.BindingNavigatorMoveNextItem1, Me.BindingNavigatorMoveLastItem1, Me.BindingNavigatorSeparator5, Me.BindingNavigatorAddNewItem1, Me.BindingNavigatorDeleteItem1})
        Me.BindingNavigator2.Location = New System.Drawing.Point(3, 16)
        Me.BindingNavigator2.MoveFirstItem = Me.BindingNavigatorMoveFirstItem1
        Me.BindingNavigator2.MoveLastItem = Me.BindingNavigatorMoveLastItem1
        Me.BindingNavigator2.MoveNextItem = Me.BindingNavigatorMoveNextItem1
        Me.BindingNavigator2.MovePreviousItem = Me.BindingNavigatorMovePreviousItem1
        Me.BindingNavigator2.Name = "BindingNavigator2"
        Me.BindingNavigator2.PositionItem = Me.BindingNavigatorPositionItem1
        Me.BindingNavigator2.Size = New System.Drawing.Size(505, 25)
        Me.BindingNavigator2.TabIndex = 20
        Me.BindingNavigator2.Text = "BindingNavigator2"
        '
        'BindingNavigatorAddNewItem1
        '
        Me.BindingNavigatorAddNewItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem1.Image = CType(resources.GetObject("BindingNavigatorAddNewItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem1.Name = "BindingNavigatorAddNewItem1"
        Me.BindingNavigatorAddNewItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem1.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem1.Text = "Add new"
        Me.BindingNavigatorAddNewItem1.Visible = False
        '
        'BindingNavigatorCountItem1
        '
        Me.BindingNavigatorCountItem1.Name = "BindingNavigatorCountItem1"
        Me.BindingNavigatorCountItem1.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem1.Text = "of {0}"
        Me.BindingNavigatorCountItem1.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem1
        '
        Me.BindingNavigatorDeleteItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem1.Image = CType(resources.GetObject("BindingNavigatorDeleteItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem1.Name = "BindingNavigatorDeleteItem1"
        Me.BindingNavigatorDeleteItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem1.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem1.Text = "Delete"
        Me.BindingNavigatorDeleteItem1.Visible = False
        '
        'BindingNavigatorMoveFirstItem1
        '
        Me.BindingNavigatorMoveFirstItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem1.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem1.Name = "BindingNavigatorMoveFirstItem1"
        Me.BindingNavigatorMoveFirstItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem1.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem1.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem1
        '
        Me.BindingNavigatorMovePreviousItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem1.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem1.Name = "BindingNavigatorMovePreviousItem1"
        Me.BindingNavigatorMovePreviousItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem1.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem1.Text = "Move previous"
        '
        'BindingNavigatorSeparator3
        '
        Me.BindingNavigatorSeparator3.Name = "BindingNavigatorSeparator3"
        Me.BindingNavigatorSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem1
        '
        Me.BindingNavigatorPositionItem1.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem1.AutoSize = False
        Me.BindingNavigatorPositionItem1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem1.Name = "BindingNavigatorPositionItem1"
        Me.BindingNavigatorPositionItem1.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem1.Text = "0"
        Me.BindingNavigatorPositionItem1.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator4
        '
        Me.BindingNavigatorSeparator4.Name = "BindingNavigatorSeparator4"
        Me.BindingNavigatorSeparator4.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem1
        '
        Me.BindingNavigatorMoveNextItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem1.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem1.Name = "BindingNavigatorMoveNextItem1"
        Me.BindingNavigatorMoveNextItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem1.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem1.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem1
        '
        Me.BindingNavigatorMoveLastItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem1.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem1.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem1.Name = "BindingNavigatorMoveLastItem1"
        Me.BindingNavigatorMoveLastItem1.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem1.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem1.Text = "Move last"
        '
        'BindingNavigatorSeparator5
        '
        Me.BindingNavigatorSeparator5.Name = "BindingNavigatorSeparator5"
        Me.BindingNavigatorSeparator5.Size = New System.Drawing.Size(6, 25)
        '
        'FQACheckListIDTextBox
        '
        Me.FQACheckListIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "FQACheckListID", True))
        Me.FQACheckListIDTextBox.Location = New System.Drawing.Point(5, 19)
        Me.FQACheckListIDTextBox.Name = "FQACheckListIDTextBox"
        Me.FQACheckListIDTextBox.Size = New System.Drawing.Size(100, 20)
        Me.FQACheckListIDTextBox.TabIndex = 3
        '
        'FQACheckListBindingSource
        '
        Me.FQACheckListBindingSource.DataMember = "FQACheckList"
        Me.FQACheckListBindingSource.DataSource = Me.DataSetQa
        '
        'USLTextBox1
        '
        Me.USLTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "USL", True))
        Me.USLTextBox1.Location = New System.Drawing.Point(140, 370)
        Me.USLTextBox1.Name = "USLTextBox1"
        Me.USLTextBox1.ReadOnly = True
        Me.USLTextBox1.Size = New System.Drawing.Size(100, 20)
        Me.USLTextBox1.TabIndex = 19
        '
        'LSLTextBox1
        '
        Me.LSLTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "LSL", True))
        Me.LSLTextBox1.Location = New System.Drawing.Point(140, 344)
        Me.LSLTextBox1.Name = "LSLTextBox1"
        Me.LSLTextBox1.ReadOnly = True
        Me.LSLTextBox1.Size = New System.Drawing.Size(100, 20)
        Me.LSLTextBox1.TabIndex = 17
        '
        'FQACheckListMasterIDTextBox1
        '
        Me.FQACheckListMasterIDTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "FQACheckListMasterID", True))
        Me.FQACheckListMasterIDTextBox1.Location = New System.Drawing.Point(111, 19)
        Me.FQACheckListMasterIDTextBox1.Name = "FQACheckListMasterIDTextBox1"
        Me.FQACheckListMasterIDTextBox1.Size = New System.Drawing.Size(100, 20)
        Me.FQACheckListMasterIDTextBox1.TabIndex = 5
        '
        'UnitTextBox1
        '
        Me.UnitTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "Unit", True))
        Me.UnitTextBox1.Location = New System.Drawing.Point(140, 318)
        Me.UnitTextBox1.Name = "UnitTextBox1"
        Me.UnitTextBox1.ReadOnly = True
        Me.UnitTextBox1.Size = New System.Drawing.Size(100, 20)
        Me.UnitTextBox1.TabIndex = 15
        '
        'BalloonNumberTextBox1
        '
        Me.BalloonNumberTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "BalloonNumber", True))
        Me.BalloonNumberTextBox1.Location = New System.Drawing.Point(140, 45)
        Me.BalloonNumberTextBox1.Name = "BalloonNumberTextBox1"
        Me.BalloonNumberTextBox1.ReadOnly = True
        Me.BalloonNumberTextBox1.Size = New System.Drawing.Size(100, 20)
        Me.BalloonNumberTextBox1.TabIndex = 7
        '
        'SpecificationTextBox1
        '
        Me.SpecificationTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "Specification", True))
        Me.SpecificationTextBox1.Location = New System.Drawing.Point(140, 292)
        Me.SpecificationTextBox1.Name = "SpecificationTextBox1"
        Me.SpecificationTextBox1.ReadOnly = True
        Me.SpecificationTextBox1.Size = New System.Drawing.Size(100, 20)
        Me.SpecificationTextBox1.TabIndex = 13
        '
        'CheckPointsTextBox1
        '
        Me.CheckPointsTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckList1BindingSource, "CheckPoints", True))
        Me.CheckPointsTextBox1.Location = New System.Drawing.Point(140, 71)
        Me.CheckPointsTextBox1.Multiline = True
        Me.CheckPointsTextBox1.Name = "CheckPointsTextBox1"
        Me.CheckPointsTextBox1.ReadOnly = True
        Me.CheckPointsTextBox1.Size = New System.Drawing.Size(365, 77)
        Me.CheckPointsTextBox1.TabIndex = 9
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(8, 9)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 13)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "Serial Number"
        '
        'txtSerialNumber
        '
        Me.txtSerialNumber.Location = New System.Drawing.Point(88, 6)
        Me.txtSerialNumber.Name = "txtSerialNumber"
        Me.txtSerialNumber.Size = New System.Drawing.Size(209, 20)
        Me.txtSerialNumber.TabIndex = 0
        '
        'TabPagePQE
        '
        Me.TabPagePQE.AutoScroll = True
        Me.TabPagePQE.BackColor = System.Drawing.Color.MintCream
        Me.TabPagePQE.Controls.Add(Me.Panel1)
        Me.TabPagePQE.Controls.Add(Me.btnChooseAndUpload)
        Me.TabPagePQE.Controls.Add(Me.Label6)
        Me.TabPagePQE.Controls.Add(Me.BallonDiagramImageBox)
        Me.TabPagePQE.Controls.Add(Me.BtnAddNew)
        Me.TabPagePQE.Controls.Add(Me.txtReasonForChange)
        Me.TabPagePQE.Controls.Add(Me.Label5)
        Me.TabPagePQE.Controls.Add(Me.txtRevisionNumber)
        Me.TabPagePQE.Controls.Add(Me.Label4)
        Me.TabPagePQE.Controls.Add(Me.txtDocumentName)
        Me.TabPagePQE.Controls.Add(Me.Label3)
        Me.TabPagePQE.Controls.Add(Me.FQACheckListMasterAdvancedDataGridView)
        Me.TabPagePQE.Controls.Add(Me.Label2)
        Me.TabPagePQE.Controls.Add(Me.cmbStage)
        Me.TabPagePQE.Controls.Add(Me.Label1)
        Me.TabPagePQE.Controls.Add(Me.cmbProducts)
        Me.TabPagePQE.Location = New System.Drawing.Point(4, 22)
        Me.TabPagePQE.Name = "TabPagePQE"
        Me.TabPagePQE.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPagePQE.Size = New System.Drawing.Size(1237, 651)
        Me.TabPagePQE.TabIndex = 1
        Me.TabPagePQE.Text = "PQE"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.btnChooseAndUploadRefrenceImage)
        Me.Panel1.Controls.Add(Label7)
        Me.Panel1.Controls.Add(Me.RefrenceImage)
        Me.Panel1.Controls.Add(Me.btnSaveChekList)
        Me.Panel1.Controls.Add(Me.txtFQACheckListID)
        Me.Panel1.Controls.Add(Me.FQACheckListMasterIDTextBox)
        Me.Panel1.Controls.Add(Me.BindingNavigator1)
        Me.Panel1.Controls.Add(BalloonNumberLabel)
        Me.Panel1.Controls.Add(Me.BalloonNumberTextBox)
        Me.Panel1.Controls.Add(CheckPointsLabel)
        Me.Panel1.Controls.Add(Me.CheckPointsTextBox)
        Me.Panel1.Controls.Add(LocationOrRequirmentLabel)
        Me.Panel1.Controls.Add(Me.LocationOrRequirmentTextBox)
        Me.Panel1.Controls.Add(SpecificationLabel)
        Me.Panel1.Controls.Add(Me.SpecificationTextBox)
        Me.Panel1.Controls.Add(UnitLabel)
        Me.Panel1.Controls.Add(Me.UnitTextBox)
        Me.Panel1.Controls.Add(LSLLabel)
        Me.Panel1.Controls.Add(Me.LSLTextBox)
        Me.Panel1.Controls.Add(USLLabel)
        Me.Panel1.Controls.Add(Me.USLTextBox)
        Me.Panel1.Location = New System.Drawing.Point(627, 228)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(602, 386)
        Me.Panel1.TabIndex = 16
        '
        'btnChooseAndUploadRefrenceImage
        '
        Me.btnChooseAndUploadRefrenceImage.BackColor = System.Drawing.Color.PaleTurquoise
        Me.btnChooseAndUploadRefrenceImage.Location = New System.Drawing.Point(218, 320)
        Me.btnChooseAndUploadRefrenceImage.Name = "btnChooseAndUploadRefrenceImage"
        Me.btnChooseAndUploadRefrenceImage.Size = New System.Drawing.Size(128, 23)
        Me.btnChooseAndUploadRefrenceImage.TabIndex = 17
        Me.btnChooseAndUploadRefrenceImage.Text = "Choose And Upload"
        Me.btnChooseAndUploadRefrenceImage.UseVisualStyleBackColor = False
        '
        'RefrenceImage
        '
        Me.RefrenceImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.RefrenceImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RefrenceImage.Location = New System.Drawing.Point(218, 54)
        Me.RefrenceImage.Name = "RefrenceImage"
        Me.RefrenceImage.Size = New System.Drawing.Size(375, 260)
        Me.RefrenceImage.TabIndex = 17
        Me.RefrenceImage.TabStop = False
        '
        'btnSaveChekList
        '
        Me.btnSaveChekList.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnSaveChekList.Location = New System.Drawing.Point(10, 335)
        Me.btnSaveChekList.Name = "btnSaveChekList"
        Me.btnSaveChekList.Size = New System.Drawing.Size(75, 23)
        Me.btnSaveChekList.TabIndex = 17
        Me.btnSaveChekList.Text = "Save"
        Me.btnSaveChekList.UseVisualStyleBackColor = False
        '
        'txtFQACheckListID
        '
        Me.txtFQACheckListID.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "FQACheckListID", True))
        Me.txtFQACheckListID.Location = New System.Drawing.Point(26, 335)
        Me.txtFQACheckListID.Name = "txtFQACheckListID"
        Me.txtFQACheckListID.Size = New System.Drawing.Size(8, 20)
        Me.txtFQACheckListID.TabIndex = 20
        '
        'FQACheckListMasterIDTextBox
        '
        Me.FQACheckListMasterIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "FQACheckListMasterID", True))
        Me.FQACheckListMasterIDTextBox.Location = New System.Drawing.Point(10, 335)
        Me.FQACheckListMasterIDTextBox.Name = "FQACheckListMasterIDTextBox"
        Me.FQACheckListMasterIDTextBox.Size = New System.Drawing.Size(10, 20)
        Me.FQACheckListMasterIDTextBox.TabIndex = 19
        '
        'BindingNavigator1
        '
        Me.BindingNavigator1.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.BindingNavigator1.BindingSource = Me.FQACheckListBindingSource
        Me.BindingNavigator1.CountItem = Me.BindingNavigatorCountItem
        Me.BindingNavigator1.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.BindingNavigator1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem})
        Me.BindingNavigator1.Location = New System.Drawing.Point(0, 0)
        Me.BindingNavigator1.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BindingNavigator1.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BindingNavigator1.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BindingNavigator1.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BindingNavigator1.Name = "BindingNavigator1"
        Me.BindingNavigator1.PositionItem = Me.BindingNavigatorPositionItem
        Me.BindingNavigator1.Size = New System.Drawing.Size(600, 25)
        Me.BindingNavigator1.TabIndex = 18
        Me.BindingNavigator1.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        Me.BindingNavigatorDeleteItem.Visible = False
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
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
        'BalloonNumberTextBox
        '
        Me.BalloonNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "BalloonNumber", True))
        Me.BalloonNumberTextBox.Location = New System.Drawing.Point(96, 38)
        Me.BalloonNumberTextBox.Name = "BalloonNumberTextBox"
        Me.BalloonNumberTextBox.Size = New System.Drawing.Size(108, 20)
        Me.BalloonNumberTextBox.TabIndex = 5
        '
        'CheckPointsTextBox
        '
        Me.CheckPointsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "CheckPoints", True))
        Me.CheckPointsTextBox.Location = New System.Drawing.Point(8, 77)
        Me.CheckPointsTextBox.Multiline = True
        Me.CheckPointsTextBox.Name = "CheckPointsTextBox"
        Me.CheckPointsTextBox.Size = New System.Drawing.Size(196, 57)
        Me.CheckPointsTextBox.TabIndex = 7
        '
        'LocationOrRequirmentTextBox
        '
        Me.LocationOrRequirmentTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "LocationOrRequirment", True))
        Me.LocationOrRequirmentTextBox.Location = New System.Drawing.Point(10, 153)
        Me.LocationOrRequirmentTextBox.Multiline = True
        Me.LocationOrRequirmentTextBox.Name = "LocationOrRequirmentTextBox"
        Me.LocationOrRequirmentTextBox.Size = New System.Drawing.Size(194, 57)
        Me.LocationOrRequirmentTextBox.TabIndex = 9
        '
        'SpecificationTextBox
        '
        Me.SpecificationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "Specification", True))
        Me.SpecificationTextBox.Location = New System.Drawing.Point(104, 216)
        Me.SpecificationTextBox.Name = "SpecificationTextBox"
        Me.SpecificationTextBox.Size = New System.Drawing.Size(100, 20)
        Me.SpecificationTextBox.TabIndex = 11
        '
        'UnitTextBox
        '
        Me.UnitTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "Unit", True))
        Me.UnitTextBox.Location = New System.Drawing.Point(104, 242)
        Me.UnitTextBox.Name = "UnitTextBox"
        Me.UnitTextBox.Size = New System.Drawing.Size(100, 20)
        Me.UnitTextBox.TabIndex = 13
        '
        'LSLTextBox
        '
        Me.LSLTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "LSL", True))
        Me.LSLTextBox.Location = New System.Drawing.Point(104, 268)
        Me.LSLTextBox.Name = "LSLTextBox"
        Me.LSLTextBox.Size = New System.Drawing.Size(100, 20)
        Me.LSLTextBox.TabIndex = 15
        '
        'USLTextBox
        '
        Me.USLTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.FQACheckListBindingSource, "USL", True))
        Me.USLTextBox.Location = New System.Drawing.Point(104, 294)
        Me.USLTextBox.Name = "USLTextBox"
        Me.USLTextBox.Size = New System.Drawing.Size(100, 20)
        Me.USLTextBox.TabIndex = 17
        '
        'btnChooseAndUpload
        '
        Me.btnChooseAndUpload.BackColor = System.Drawing.Color.PaleTurquoise
        Me.btnChooseAndUpload.Location = New System.Drawing.Point(6, 620)
        Me.btnChooseAndUpload.Name = "btnChooseAndUpload"
        Me.btnChooseAndUpload.Size = New System.Drawing.Size(128, 23)
        Me.btnChooseAndUpload.TabIndex = 15
        Me.btnChooseAndUpload.Text = "Choose And Upload"
        Me.btnChooseAndUpload.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(3, 212)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 13)
        Me.Label6.TabIndex = 14
        Me.Label6.Text = "Balloon Diagram:"
        '
        'BallonDiagramImageBox
        '
        Me.BallonDiagramImageBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BallonDiagramImageBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.BallonDiagramImageBox.Location = New System.Drawing.Point(6, 228)
        Me.BallonDiagramImageBox.Name = "BallonDiagramImageBox"
        Me.BallonDiagramImageBox.Size = New System.Drawing.Size(615, 386)
        Me.BallonDiagramImageBox.TabIndex = 13
        Me.BallonDiagramImageBox.TabStop = False
        '
        'BtnAddNew
        '
        Me.BtnAddNew.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.BtnAddNew.Location = New System.Drawing.Point(1146, 16)
        Me.BtnAddNew.Name = "BtnAddNew"
        Me.BtnAddNew.Size = New System.Drawing.Size(75, 23)
        Me.BtnAddNew.TabIndex = 12
        Me.BtnAddNew.Text = "Add"
        Me.BtnAddNew.UseVisualStyleBackColor = False
        '
        'txtReasonForChange
        '
        Me.txtReasonForChange.Location = New System.Drawing.Point(917, 19)
        Me.txtReasonForChange.Name = "txtReasonForChange"
        Me.txtReasonForChange.Size = New System.Drawing.Size(223, 20)
        Me.txtReasonForChange.TabIndex = 11
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(914, 4)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(102, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Reason For Change"
        '
        'txtRevisionNumber
        '
        Me.txtRevisionNumber.Location = New System.Drawing.Point(841, 19)
        Me.txtRevisionNumber.Name = "txtRevisionNumber"
        Me.txtRevisionNumber.Size = New System.Drawing.Size(66, 20)
        Me.txtRevisionNumber.TabIndex = 9
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(838, 4)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(44, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Rev No"
        '
        'txtDocumentName
        '
        Me.txtDocumentName.Location = New System.Drawing.Point(627, 19)
        Me.txtDocumentName.Name = "txtDocumentName"
        Me.txtDocumentName.Size = New System.Drawing.Size(205, 20)
        Me.txtDocumentName.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(624, 4)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Document Name"
        '
        'FQACheckListMasterAdvancedDataGridView
        '
        Me.FQACheckListMasterAdvancedDataGridView.AllowUserToAddRows = False
        Me.FQACheckListMasterAdvancedDataGridView.AllowUserToDeleteRows = False
        Me.FQACheckListMasterAdvancedDataGridView.AutoGenerateColumns = False
        Me.FQACheckListMasterAdvancedDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.FQACheckListMasterAdvancedDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.FQACheckListMasterAdvancedDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductCode, Me.Stage, Me.DocumentName, Me.RevNo, Me.ReasonForChange, Me.CreatedBy, Me.FQACheckListMasterID, Me.OperationID, Me.ProductID})
        Me.FQACheckListMasterAdvancedDataGridView.DataSource = Me.FQACheckListMasterBindingSource
        Me.FQACheckListMasterAdvancedDataGridView.FilterAndSortEnabled = True
        Me.FQACheckListMasterAdvancedDataGridView.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.FQACheckListMasterAdvancedDataGridView.Location = New System.Drawing.Point(6, 47)
        Me.FQACheckListMasterAdvancedDataGridView.MaxFilterButtonImageHeight = 23
        Me.FQACheckListMasterAdvancedDataGridView.Name = "FQACheckListMasterAdvancedDataGridView"
        Me.FQACheckListMasterAdvancedDataGridView.ReadOnly = True
        Me.FQACheckListMasterAdvancedDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.FQACheckListMasterAdvancedDataGridView.Size = New System.Drawing.Size(1223, 162)
        Me.FQACheckListMasterAdvancedDataGridView.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.FQACheckListMasterAdvancedDataGridView.TabIndex = 5
        '
        'ProductCode
        '
        Me.ProductCode.DataPropertyName = "ProductCode"
        Me.ProductCode.HeaderText = "Product Code"
        Me.ProductCode.MinimumWidth = 24
        Me.ProductCode.Name = "ProductCode"
        Me.ProductCode.ReadOnly = True
        Me.ProductCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Stage
        '
        Me.Stage.DataPropertyName = "Stage"
        Me.Stage.HeaderText = "Stage"
        Me.Stage.MinimumWidth = 24
        Me.Stage.Name = "Stage"
        Me.Stage.ReadOnly = True
        Me.Stage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DocumentName
        '
        Me.DocumentName.DataPropertyName = "DocumentName"
        Me.DocumentName.HeaderText = "Document Name"
        Me.DocumentName.MinimumWidth = 24
        Me.DocumentName.Name = "DocumentName"
        Me.DocumentName.ReadOnly = True
        Me.DocumentName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'RevNo
        '
        Me.RevNo.DataPropertyName = "RevNo"
        Me.RevNo.HeaderText = "Rev No"
        Me.RevNo.MinimumWidth = 24
        Me.RevNo.Name = "RevNo"
        Me.RevNo.ReadOnly = True
        Me.RevNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'ReasonForChange
        '
        Me.ReasonForChange.DataPropertyName = "ReasonForChange"
        Me.ReasonForChange.HeaderText = "Reason For Change"
        Me.ReasonForChange.MinimumWidth = 24
        Me.ReasonForChange.Name = "ReasonForChange"
        Me.ReasonForChange.ReadOnly = True
        Me.ReasonForChange.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'CreatedBy
        '
        Me.CreatedBy.DataPropertyName = "CreatedBy"
        Me.CreatedBy.HeaderText = "Created By"
        Me.CreatedBy.MinimumWidth = 24
        Me.CreatedBy.Name = "CreatedBy"
        Me.CreatedBy.ReadOnly = True
        Me.CreatedBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'FQACheckListMasterID
        '
        Me.FQACheckListMasterID.DataPropertyName = "FQACheckListMasterID"
        Me.FQACheckListMasterID.HeaderText = "FQACheckListMasterID"
        Me.FQACheckListMasterID.MinimumWidth = 24
        Me.FQACheckListMasterID.Name = "FQACheckListMasterID"
        Me.FQACheckListMasterID.ReadOnly = True
        Me.FQACheckListMasterID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.FQACheckListMasterID.Visible = False
        '
        'OperationID
        '
        Me.OperationID.DataPropertyName = "OperationID"
        Me.OperationID.HeaderText = "OperationID"
        Me.OperationID.MinimumWidth = 24
        Me.OperationID.Name = "OperationID"
        Me.OperationID.ReadOnly = True
        Me.OperationID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.OperationID.Visible = False
        '
        'ProductID
        '
        Me.ProductID.DataPropertyName = "ProductID"
        Me.ProductID.HeaderText = "ProductID"
        Me.ProductID.MinimumWidth = 24
        Me.ProductID.Name = "ProductID"
        Me.ProductID.ReadOnly = True
        Me.ProductID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.ProductID.Visible = False
        '
        'FQACheckListMasterBindingSource
        '
        Me.FQACheckListMasterBindingSource.DataMember = "FQACheckListMaster"
        Me.FQACheckListMasterBindingSource.DataSource = Me.DataSetMaster
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(420, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Stage:"
        '
        'cmbStage
        '
        Me.cmbStage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbStage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbStage.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.cmbStage.DataSource = Me.OperationBindingSource
        Me.cmbStage.DisplayMember = "OperationName"
        Me.cmbStage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbStage.FormattingEnabled = True
        Me.cmbStage.Location = New System.Drawing.Point(423, 19)
        Me.cmbStage.Name = "cmbStage"
        Me.cmbStage.Size = New System.Drawing.Size(198, 21)
        Me.cmbStage.TabIndex = 4
        Me.cmbStage.ValueMember = "OperationID"
        '
        'OperationBindingSource
        '
        Me.OperationBindingSource.DataMember = "Operation"
        Me.OperationBindingSource.DataSource = Me.DataSetMaster
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Product:"
        '
        'cmbProducts
        '
        Me.cmbProducts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbProducts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbProducts.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.cmbProducts.DataSource = Me.ProductListBindingSource
        Me.cmbProducts.DisplayMember = "Prd"
        Me.cmbProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbProducts.FormattingEnabled = True
        Me.cmbProducts.Location = New System.Drawing.Point(6, 20)
        Me.cmbProducts.Name = "cmbProducts"
        Me.cmbProducts.Size = New System.Drawing.Size(410, 21)
        Me.cmbProducts.TabIndex = 2
        Me.cmbProducts.ValueMember = "ProductID"
        '
        'ProductListBindingSource
        '
        Me.ProductListBindingSource.DataMember = "ProductList"
        Me.ProductListBindingSource.DataSource = Me.DataSetPPC
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ProductListTableAdapter
        '
        Me.ProductListTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.ApprovedProductsListTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ComponentBakingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.DebugTableAdapter = Nothing
        Me.TableAdapterManager.InitostripdataTableAdapter = Nothing
        Me.TableAdapterManager.PlanDurationTableAdapter = Nothing
        Me.TableAdapterManager.PlanMasterTableAdapter = Nothing
        Me.TableAdapterManager.PlanProductQtyTableAdapter = Nothing
        Me.TableAdapterManager.ProductListTableAdapter = Me.ProductListTableAdapter
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.ReworkTableAdapter = Nothing
        Me.TableAdapterManager.TblReflowControlLimit_MasterTableAdapter = Nothing
        Me.TableAdapterManager.TblReflowControlLimitTableAdapter = Nothing
        Me.TableAdapterManager.TechnologyListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPPCTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.WoReworkChecklistTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderListForBackEndTraceTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbReInspectionTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderOpSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager.WorkOrderTableAdapter = Nothing
        '
        'OperationTableAdapter
        '
        Me.OperationTableAdapter.ClearBeforeFill = True
        '
        'FQACheckListMasterTableAdapter
        '
        Me.FQACheckListMasterTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.ComponentMasterTableAdapter = Nothing
        Me.TableAdapterManager1.DefectsMasterTableAdapter = Nothing
        Me.TableAdapterManager1.FeedersTableAdapter = Nothing
        Me.TableAdapterManager1.FGsTableAdapter = Nothing
        Me.TableAdapterManager1.FQACheckListMasterTableAdapter = Me.FQACheckListMasterTableAdapter
        Me.TableAdapterManager1.LoginNamesTableAdapter = Nothing
        Me.TableAdapterManager1.LoginPermissionsTableAdapter = Nothing
        Me.TableAdapterManager1.LoginRolesMasterListTableAdapter = Nothing
        Me.TableAdapterManager1.MachinesTableAdapter = Nothing
        Me.TableAdapterManager1.MasterListTableAdapter = Nothing
        Me.TableAdapterManager1.MeasureUnitsForCompMasterTableAdapter = Nothing
        Me.TableAdapterManager1.OperationActivityTableAdapter = Nothing
        Me.TableAdapterManager1.OperationCycleTimeTableAdapter = Nothing
        Me.TableAdapterManager1.OperationMachinesTableAdapter = Nothing
        Me.TableAdapterManager1.OperationMasterListTableAdapter = Nothing
        Me.TableAdapterManager1.OperationSICTableAdapter = Nothing
        Me.TableAdapterManager1.OperationSubAssembliesTableAdapter = Nothing
        Me.TableAdapterManager1.OperationTableAdapter = Me.OperationTableAdapter
        Me.TableAdapterManager1.OtherLinkItemsListTableAdapter = Nothing
        Me.TableAdapterManager1.ParametersMasterTableAdapter = Nothing
        Me.TableAdapterManager1.ProductBomTableAdapter = Nothing
        Me.TableAdapterManager1.ProductDateCodePatternsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductionCellsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductLabelsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductsTableAdapter = Nothing
        Me.TableAdapterManager1.ProductTypeListTableAdapter = Nothing
        Me.TableAdapterManager1.ProjectsListTableAdapter = Nothing
        Me.TableAdapterManager1.SkillLevelsTableAdapter = Nothing
        Me.TableAdapterManager1.SkillMatrixProjectListTableAdapter = Nothing
        Me.TableAdapterManager1.StageGroupListTableAdapter = Nothing
        Me.TableAdapterManager1.StagesTableAdapter = Nothing
        Me.TableAdapterManager1.Tbl_CTMasterPlanTableAdapter = Nothing
        Me.TableAdapterManager1.Tbl_StageLabelVariablesTableAdapter = Nothing
        Me.TableAdapterManager1.TblBlockedSerialnosForPreBakeTableAdapter = Nothing
        Me.TableAdapterManager1.TblConcessionSerialNumberBlockTableAdapter = Nothing
        Me.TableAdapterManager1.TblProductConsumablesTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = SigmaEms.DataSetMasterTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'FQACheckListTableAdapter
        '
        Me.FQACheckListTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager2
        '
        Me.TableAdapterManager2.AutoLineStopTableAdapter = Nothing
        Me.TableAdapterManager2.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager2.DockAuditLotSerialNosDefectsTableAdapter = Nothing
        Me.TableAdapterManager2.DockAuditLotSerialNosTableAdapter = Nothing
        Me.TableAdapterManager2.DockAuditLotTableAdapter = Nothing
        Me.TableAdapterManager2.FQACheckList1TableAdapter = Nothing
        Me.TableAdapterManager2.FQACheckListTableAdapter = Me.FQACheckListTableAdapter
        Me.TableAdapterManager2.IGI_ItemCategoriesListTableAdapter = Nothing
        Me.TableAdapterManager2.IGI_Parameters_ProjectsTableAdapter = Nothing
        Me.TableAdapterManager2.IGI_ParametersTableAdapter = Nothing
        Me.TableAdapterManager2.LotInspectionSerialNbDefectsTableAdapter = Nothing
        Me.TableAdapterManager2.LotInspectionSerialNosTableAdapter = Nothing
        Me.TableAdapterManager2.LotInspectionTableAdapter = Nothing
        Me.TableAdapterManager2.ProjectListForIgiMasterTableAdapter = Nothing
        Me.TableAdapterManager2.ProjectNamesForDockAuditTableAdapter = Nothing
        Me.TableAdapterManager2.PurchaseOrderSerialNosTableAdapter = Nothing
        Me.TableAdapterManager2.PurchaseOrderTableAdapter = Nothing
        Me.TableAdapterManager2.UpdateOrder = SigmaEms.DataSetQaTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'FQACheckList1TableAdapter
        '
        Me.FQACheckList1TableAdapter.ClearBeforeFill = True
        '
        'FormFQACheckList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Honeydew
        Me.ClientSize = New System.Drawing.Size(1245, 677)
        Me.Controls.Add(Me.TabControl1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormFQACheckList"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FQA CheckList"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPageOperator.ResumeLayout(False)
        Me.TabPageOperator.PerformLayout()
        CType(Me.CheckListReferenceImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.FQACheckList1BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetQa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator2.ResumeLayout(False)
        Me.BindingNavigator2.PerformLayout()
        CType(Me.FQACheckListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPagePQE.ResumeLayout(False)
        Me.TabPagePQE.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.RefrenceImage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BindingNavigator1.ResumeLayout(False)
        Me.BindingNavigator1.PerformLayout()
        CType(Me.BallonDiagramImageBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FQACheckListMasterAdvancedDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FQACheckListMasterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPagePQE As TabPage
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbProducts As ComboBox
    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents ProductListBindingSource As BindingSource
    Friend WithEvents ProductListTableAdapter As DataSetPPCTableAdapters.ProductListTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPPCTableAdapters.TableAdapterManager
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbStage As ComboBox
    Friend WithEvents OperationBindingSource As BindingSource
    Friend WithEvents DataSetMaster As DataSetMaster
    Friend WithEvents OperationTableAdapter As DataSetMasterTableAdapters.OperationTableAdapter
    Friend WithEvents FQACheckListMasterBindingSource As BindingSource
    Friend WithEvents FQACheckListMasterTableAdapter As DataSetMasterTableAdapters.FQACheckListMasterTableAdapter
    Friend WithEvents TableAdapterManager1 As DataSetMasterTableAdapters.TableAdapterManager
    Friend WithEvents FQACheckListMasterAdvancedDataGridView As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents BtnAddNew As Button
    Friend WithEvents txtReasonForChange As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtRevisionNumber As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDocumentName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ProductCode As DataGridViewTextBoxColumn
    Friend WithEvents Stage As DataGridViewTextBoxColumn
    Friend WithEvents DocumentName As DataGridViewTextBoxColumn
    Friend WithEvents RevNo As DataGridViewTextBoxColumn
    Friend WithEvents ReasonForChange As DataGridViewTextBoxColumn
    Friend WithEvents CreatedBy As DataGridViewTextBoxColumn
    Friend WithEvents FQACheckListMasterID As DataGridViewTextBoxColumn
    Friend WithEvents OperationID As DataGridViewTextBoxColumn
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents Label6 As Label
    Friend WithEvents BallonDiagramImageBox As PictureBox
    Friend WithEvents btnChooseAndUpload As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents DataSetQa As DataSetQa
    Friend WithEvents FQACheckListBindingSource As BindingSource
    Friend WithEvents FQACheckListTableAdapter As DataSetQaTableAdapters.FQACheckListTableAdapter
    Friend WithEvents TableAdapterManager2 As DataSetQaTableAdapters.TableAdapterManager
    Friend WithEvents BindingNavigator1 As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents btnSaveChekList As Button
    Friend WithEvents BalloonNumberTextBox As TextBox
    Friend WithEvents CheckPointsTextBox As TextBox
    Friend WithEvents LocationOrRequirmentTextBox As TextBox
    Friend WithEvents SpecificationTextBox As TextBox
    Friend WithEvents UnitTextBox As TextBox
    Friend WithEvents LSLTextBox As TextBox
    Friend WithEvents USLTextBox As TextBox
    Friend WithEvents FQACheckListMasterIDTextBox As TextBox
    Friend WithEvents btnChooseAndUploadRefrenceImage As Button
    Friend WithEvents RefrenceImage As PictureBox
    Friend WithEvents txtFQACheckListID As TextBox
    Friend WithEvents TabPageOperator As TabPage
    Friend WithEvents FQACheckListIDTextBox As TextBox
    Friend WithEvents FQACheckListMasterIDTextBox1 As TextBox
    Friend WithEvents BalloonNumberTextBox1 As TextBox
    Friend WithEvents CheckPointsTextBox1 As TextBox
    Friend WithEvents LocationOrRequirmentTextBox1 As TextBox
    Friend WithEvents SpecificationTextBox1 As TextBox
    Friend WithEvents UnitTextBox1 As TextBox
    Friend WithEvents LSLTextBox1 As TextBox
    Friend WithEvents USLTextBox1 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtSerialNumber As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents BindingNavigator2 As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem1 As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator3 As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem1 As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator4 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem1 As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator5 As ToolStripSeparator
    Friend WithEvents CheckListReferenceImage As PictureBox
    Friend WithEvents chkOk As CheckBox
    Friend WithEvents txtActual As TextBox
    Friend WithEvents btnSaveActual As Button
    Friend WithEvents txtMeasurementTool As TextBox
    Friend WithEvents FQACheckList1BindingSource As BindingSource
    Friend WithEvents FQACheckList1TableAdapter As DataSetQaTableAdapters.FQACheckList1TableAdapter
    Friend WithEvents woFQAChecklistId As TextBox
    Friend WithEvents woChecklistMasterID As TextBox
End Class
