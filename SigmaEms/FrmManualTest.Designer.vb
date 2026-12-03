<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmManualTest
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
        Dim WorkOrderNumberLabel As System.Windows.Forms.Label
        Dim ProductCodeLabel As System.Windows.Forms.Label
        Dim ProductDescriptionLabel As System.Windows.Forms.Label
        Dim ProjectLabel As System.Windows.Forms.Label
        Dim OperationNameLabel As System.Windows.Forms.Label
        Dim StageLabel As System.Windows.Forms.Label
        Dim SerialNumberLabel As System.Windows.Forms.Label
        Dim TestingVerifiedRemarksLabel As System.Windows.Forms.Label
        Dim TestingVerifiedByLabel As System.Windows.Forms.Label
        Dim TestingDoneDateTimeLabel As System.Windows.Forms.Label
        Dim QualityVerifiedRemarksLabel As System.Windows.Forms.Label
        Dim QualityVerifiedByLabel As System.Windows.Forms.Label
        Dim QualityDoneDateTimeLabel As System.Windows.Forms.Label
        Dim TestingPassFailLabel As System.Windows.Forms.Label
        Dim QualityPassFailLabel As System.Windows.Forms.Label
        Dim LocationLabel As System.Windows.Forms.Label
        Dim BOMValueLabel As System.Windows.Forms.Label
        Dim LimitLabel As System.Windows.Forms.Label
        Dim MeasuredValueLabel As System.Windows.Forms.Label
        Dim PassFailLabel As System.Windows.Forms.Label
        Dim ProductionByLabel As System.Windows.Forms.Label
        Dim ProductionDoneDateTimeLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmManualTest))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.WorkOrderNumberTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderInfoForASerialNbBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetRejectionFlow = New SigmaEms.DataSetRejectionFlow()
        Me.SerialNumberTextBox = New System.Windows.Forms.TextBox()
        Me.ProductCodeTextBox = New System.Windows.Forms.TextBox()
        Me.StageTextBox = New System.Windows.Forms.TextBox()
        Me.ProductDescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.OperationNameTextBox = New System.Windows.Forms.TextBox()
        Me.ProjectTextBox = New System.Windows.Forms.TextBox()
        Me.WorkOrderOpSerialNbIDTextBox = New System.Windows.Forms.TextBox()
        Me.ProductIDTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.WorkOrderInfoForASerialNbTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.WorkOrderInfoForASerialNbTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetRejectionFlowTableAdapters.TableAdapterManager()
        Me.txtSerialNb = New System.Windows.Forms.TextBox()
        Me.TblManualTestStageBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblManualTestStageTableAdapter = New SigmaEms.DataSetRejectionFlowTableAdapters.TblManualTestStageTableAdapter()
        Me.TestingVerifiedRemarksTextBox = New System.Windows.Forms.TextBox()
        Me.TestingVerifiedByTextBox = New System.Windows.Forms.TextBox()
        Me.TestingDoneDateTimeTextBox = New System.Windows.Forms.TextBox()
        Me.QualityVerifiedRemarksTextBox = New System.Windows.Forms.TextBox()
        Me.QualityVerifiedByTextBox = New System.Windows.Forms.TextBox()
        Me.QualityDoneDateTimeTextBox = New System.Windows.Forms.TextBox()
        Me.OrginalOutDateTimeTextBox = New System.Windows.Forms.TextBox()
        Me.TestingPassFailComboBox = New System.Windows.Forms.ComboBox()
        Me.QualityPassFailComboBox = New System.Windows.Forms.ComboBox()
        Me.TblManualTestStageBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TblManualTestStageBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.LocationTextBox = New System.Windows.Forms.TextBox()
        Me.BOMValueTextBox = New System.Windows.Forms.TextBox()
        Me.LimitTextBox = New System.Windows.Forms.TextBox()
        Me.MeasuredValueTextBox = New System.Windows.Forms.TextBox()
        Me.PassFailComboBox = New System.Windows.Forms.ComboBox()
        Me.ProductionByTextBox = New System.Windows.Forms.TextBox()
        Me.ProductionDoneDateTimeTextBox = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        WorkOrderNumberLabel = New System.Windows.Forms.Label()
        ProductCodeLabel = New System.Windows.Forms.Label()
        ProductDescriptionLabel = New System.Windows.Forms.Label()
        ProjectLabel = New System.Windows.Forms.Label()
        OperationNameLabel = New System.Windows.Forms.Label()
        StageLabel = New System.Windows.Forms.Label()
        SerialNumberLabel = New System.Windows.Forms.Label()
        TestingVerifiedRemarksLabel = New System.Windows.Forms.Label()
        TestingVerifiedByLabel = New System.Windows.Forms.Label()
        TestingDoneDateTimeLabel = New System.Windows.Forms.Label()
        QualityVerifiedRemarksLabel = New System.Windows.Forms.Label()
        QualityVerifiedByLabel = New System.Windows.Forms.Label()
        QualityDoneDateTimeLabel = New System.Windows.Forms.Label()
        TestingPassFailLabel = New System.Windows.Forms.Label()
        QualityPassFailLabel = New System.Windows.Forms.Label()
        LocationLabel = New System.Windows.Forms.Label()
        BOMValueLabel = New System.Windows.Forms.Label()
        LimitLabel = New System.Windows.Forms.Label()
        MeasuredValueLabel = New System.Windows.Forms.Label()
        PassFailLabel = New System.Windows.Forms.Label()
        ProductionByLabel = New System.Windows.Forms.Label()
        ProductionDoneDateTimeLabel = New System.Windows.Forms.Label()
        Me.Panel2.SuspendLayout()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetRejectionFlow, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblManualTestStageBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblManualTestStageBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblManualTestStageBindingNavigator.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'WorkOrderNumberLabel
        '
        WorkOrderNumberLabel.AutoSize = True
        WorkOrderNumberLabel.Location = New System.Drawing.Point(18, 30)
        WorkOrderNumberLabel.Name = "WorkOrderNumberLabel"
        WorkOrderNumberLabel.Size = New System.Drawing.Size(154, 20)
        WorkOrderNumberLabel.TabIndex = 57
        WorkOrderNumberLabel.Text = "Work Order Number:"
        '
        'ProductCodeLabel
        '
        ProductCodeLabel.AutoSize = True
        ProductCodeLabel.Location = New System.Drawing.Point(62, 72)
        ProductCodeLabel.Name = "ProductCodeLabel"
        ProductCodeLabel.Size = New System.Drawing.Size(110, 20)
        ProductCodeLabel.TabIndex = 61
        ProductCodeLabel.Text = "Product Code:"
        '
        'ProductDescriptionLabel
        '
        ProductDescriptionLabel.AutoSize = True
        ProductDescriptionLabel.Location = New System.Drawing.Point(20, 114)
        ProductDescriptionLabel.Name = "ProductDescriptionLabel"
        ProductDescriptionLabel.Size = New System.Drawing.Size(152, 20)
        ProductDescriptionLabel.TabIndex = 63
        ProductDescriptionLabel.Text = "Product Description:"
        '
        'ProjectLabel
        '
        ProjectLabel.AutoSize = True
        ProjectLabel.Location = New System.Drawing.Point(110, 156)
        ProjectLabel.Name = "ProjectLabel"
        ProjectLabel.Size = New System.Drawing.Size(62, 20)
        ProjectLabel.TabIndex = 65
        ProjectLabel.Text = "Project:"
        '
        'OperationNameLabel
        '
        OperationNameLabel.AutoSize = True
        OperationNameLabel.Location = New System.Drawing.Point(43, 198)
        OperationNameLabel.Name = "OperationNameLabel"
        OperationNameLabel.Size = New System.Drawing.Size(129, 20)
        OperationNameLabel.TabIndex = 69
        OperationNameLabel.Text = "Operation Name:"
        '
        'StageLabel
        '
        StageLabel.AutoSize = True
        StageLabel.Location = New System.Drawing.Point(116, 240)
        StageLabel.Name = "StageLabel"
        StageLabel.Size = New System.Drawing.Size(56, 20)
        StageLabel.TabIndex = 71
        StageLabel.Text = "Stage:"
        '
        'SerialNumberLabel
        '
        SerialNumberLabel.AutoSize = True
        SerialNumberLabel.Location = New System.Drawing.Point(59, 282)
        SerialNumberLabel.Name = "SerialNumberLabel"
        SerialNumberLabel.Size = New System.Drawing.Size(113, 20)
        SerialNumberLabel.TabIndex = 73
        SerialNumberLabel.Text = "Serial Number:"
        '
        'TestingVerifiedRemarksLabel
        '
        TestingVerifiedRemarksLabel.AutoSize = True
        TestingVerifiedRemarksLabel.Location = New System.Drawing.Point(13, 50)
        TestingVerifiedRemarksLabel.Name = "TestingVerifiedRemarksLabel"
        TestingVerifiedRemarksLabel.Size = New System.Drawing.Size(191, 20)
        TestingVerifiedRemarksLabel.TabIndex = 79
        TestingVerifiedRemarksLabel.Text = "Testing Verified Remarks:"
        '
        'TestingVerifiedByLabel
        '
        TestingVerifiedByLabel.AutoSize = True
        TestingVerifiedByLabel.Location = New System.Drawing.Point(59, 89)
        TestingVerifiedByLabel.Name = "TestingVerifiedByLabel"
        TestingVerifiedByLabel.Size = New System.Drawing.Size(145, 20)
        TestingVerifiedByLabel.TabIndex = 81
        TestingVerifiedByLabel.Text = "Testing Verified By:"
        '
        'TestingDoneDateTimeLabel
        '
        TestingDoneDateTimeLabel.AutoSize = True
        TestingDoneDateTimeLabel.Location = New System.Drawing.Point(19, 128)
        TestingDoneDateTimeLabel.Name = "TestingDoneDateTimeLabel"
        TestingDoneDateTimeLabel.Size = New System.Drawing.Size(185, 20)
        TestingDoneDateTimeLabel.TabIndex = 83
        TestingDoneDateTimeLabel.Text = "Testing Done Date Time:"
        '
        'QualityVerifiedRemarksLabel
        '
        QualityVerifiedRemarksLabel.AutoSize = True
        QualityVerifiedRemarksLabel.Location = New System.Drawing.Point(17, 224)
        QualityVerifiedRemarksLabel.Name = "QualityVerifiedRemarksLabel"
        QualityVerifiedRemarksLabel.Size = New System.Drawing.Size(187, 20)
        QualityVerifiedRemarksLabel.TabIndex = 85
        QualityVerifiedRemarksLabel.Text = "Quality Verified Remarks:"
        '
        'QualityVerifiedByLabel
        '
        QualityVerifiedByLabel.AutoSize = True
        QualityVerifiedByLabel.Location = New System.Drawing.Point(63, 263)
        QualityVerifiedByLabel.Name = "QualityVerifiedByLabel"
        QualityVerifiedByLabel.Size = New System.Drawing.Size(141, 20)
        QualityVerifiedByLabel.TabIndex = 87
        QualityVerifiedByLabel.Text = "Quality Verified By:"
        '
        'QualityDoneDateTimeLabel
        '
        QualityDoneDateTimeLabel.AutoSize = True
        QualityDoneDateTimeLabel.Location = New System.Drawing.Point(23, 302)
        QualityDoneDateTimeLabel.Name = "QualityDoneDateTimeLabel"
        QualityDoneDateTimeLabel.Size = New System.Drawing.Size(181, 20)
        QualityDoneDateTimeLabel.TabIndex = 89
        QualityDoneDateTimeLabel.Text = "Quality Done Date Time:"
        '
        'TestingPassFailLabel
        '
        TestingPassFailLabel.AutoSize = True
        TestingPassFailLabel.Location = New System.Drawing.Point(71, 11)
        TestingPassFailLabel.Name = "TestingPassFailLabel"
        TestingPassFailLabel.Size = New System.Drawing.Size(133, 20)
        TestingPassFailLabel.TabIndex = 93
        TestingPassFailLabel.Text = "Testing Pass Fail:"
        '
        'QualityPassFailLabel
        '
        QualityPassFailLabel.AutoSize = True
        QualityPassFailLabel.Location = New System.Drawing.Point(75, 185)
        QualityPassFailLabel.Name = "QualityPassFailLabel"
        QualityPassFailLabel.Size = New System.Drawing.Size(129, 20)
        QualityPassFailLabel.TabIndex = 95
        QualityPassFailLabel.Text = "Quality Pass Fail:"
        '
        'LocationLabel
        '
        LocationLabel.AutoSize = True
        LocationLabel.Location = New System.Drawing.Point(142, 28)
        LocationLabel.Name = "LocationLabel"
        LocationLabel.Size = New System.Drawing.Size(74, 20)
        LocationLabel.TabIndex = 79
        LocationLabel.Text = "Location:"
        '
        'BOMValueLabel
        '
        BOMValueLabel.AutoSize = True
        BOMValueLabel.Location = New System.Drawing.Point(126, 73)
        BOMValueLabel.Name = "BOMValueLabel"
        BOMValueLabel.Size = New System.Drawing.Size(90, 20)
        BOMValueLabel.TabIndex = 81
        BOMValueLabel.Text = "BOMValue:"
        '
        'LimitLabel
        '
        LimitLabel.AutoSize = True
        LimitLabel.Location = New System.Drawing.Point(170, 118)
        LimitLabel.Name = "LimitLabel"
        LimitLabel.Size = New System.Drawing.Size(46, 20)
        LimitLabel.TabIndex = 83
        LimitLabel.Text = "Limit:"
        '
        'MeasuredValueLabel
        '
        MeasuredValueLabel.AutoSize = True
        MeasuredValueLabel.Location = New System.Drawing.Point(87, 163)
        MeasuredValueLabel.Name = "MeasuredValueLabel"
        MeasuredValueLabel.Size = New System.Drawing.Size(129, 20)
        MeasuredValueLabel.TabIndex = 85
        MeasuredValueLabel.Text = "Measured Value:"
        '
        'PassFailLabel
        '
        PassFailLabel.AutoSize = True
        PassFailLabel.Location = New System.Drawing.Point(139, 208)
        PassFailLabel.Name = "PassFailLabel"
        PassFailLabel.Size = New System.Drawing.Size(77, 20)
        PassFailLabel.TabIndex = 87
        PassFailLabel.Text = "Pass Fail:"
        '
        'ProductionByLabel
        '
        ProductionByLabel.AutoSize = True
        ProductionByLabel.Location = New System.Drawing.Point(105, 253)
        ProductionByLabel.Name = "ProductionByLabel"
        ProductionByLabel.Size = New System.Drawing.Size(111, 20)
        ProductionByLabel.TabIndex = 93
        ProductionByLabel.Text = "Production By:"
        '
        'ProductionDoneDateTimeLabel
        '
        ProductionDoneDateTimeLabel.AutoSize = True
        ProductionDoneDateTimeLabel.Location = New System.Drawing.Point(7, 298)
        ProductionDoneDateTimeLabel.Name = "ProductionDoneDateTimeLabel"
        ProductionDoneDateTimeLabel.Size = New System.Drawing.Size(209, 20)
        ProductionDoneDateTimeLabel.TabIndex = 95
        ProductionDoneDateTimeLabel.Text = "Production Done Date Time:"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(WorkOrderNumberLabel)
        Me.Panel2.Controls.Add(Me.WorkOrderNumberTextBox)
        Me.Panel2.Controls.Add(Me.SerialNumberTextBox)
        Me.Panel2.Controls.Add(ProductCodeLabel)
        Me.Panel2.Controls.Add(SerialNumberLabel)
        Me.Panel2.Controls.Add(Me.ProductCodeTextBox)
        Me.Panel2.Controls.Add(Me.StageTextBox)
        Me.Panel2.Controls.Add(ProductDescriptionLabel)
        Me.Panel2.Controls.Add(StageLabel)
        Me.Panel2.Controls.Add(Me.ProductDescriptionTextBox)
        Me.Panel2.Controls.Add(Me.OperationNameTextBox)
        Me.Panel2.Controls.Add(ProjectLabel)
        Me.Panel2.Controls.Add(OperationNameLabel)
        Me.Panel2.Controls.Add(Me.ProjectTextBox)
        Me.Panel2.Controls.Add(Me.WorkOrderOpSerialNbIDTextBox)
        Me.Panel2.Controls.Add(Me.ProductIDTextBox)
        Me.Panel2.Location = New System.Drawing.Point(26, 91)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(497, 341)
        Me.Panel2.TabIndex = 55
        '
        'WorkOrderNumberTextBox
        '
        Me.WorkOrderNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "WorkOrderNumber", True))
        Me.WorkOrderNumberTextBox.Location = New System.Drawing.Point(178, 27)
        Me.WorkOrderNumberTextBox.Name = "WorkOrderNumberTextBox"
        Me.WorkOrderNumberTextBox.ReadOnly = True
        Me.WorkOrderNumberTextBox.Size = New System.Drawing.Size(182, 26)
        Me.WorkOrderNumberTextBox.TabIndex = 58
        '
        'WorkOrderInfoForASerialNbBindingSource
        '
        Me.WorkOrderInfoForASerialNbBindingSource.DataMember = "WorkOrderInfoForASerialNb"
        Me.WorkOrderInfoForASerialNbBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'DataSetRejectionFlow
        '
        Me.DataSetRejectionFlow.DataSetName = "DataSetRejectionFlow"
        Me.DataSetRejectionFlow.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SerialNumberTextBox
        '
        Me.SerialNumberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "SerialNumber", True))
        Me.SerialNumberTextBox.Location = New System.Drawing.Point(178, 279)
        Me.SerialNumberTextBox.Name = "SerialNumberTextBox"
        Me.SerialNumberTextBox.ReadOnly = True
        Me.SerialNumberTextBox.Size = New System.Drawing.Size(225, 26)
        Me.SerialNumberTextBox.TabIndex = 74
        '
        'ProductCodeTextBox
        '
        Me.ProductCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductCode", True))
        Me.ProductCodeTextBox.Location = New System.Drawing.Point(178, 69)
        Me.ProductCodeTextBox.Name = "ProductCodeTextBox"
        Me.ProductCodeTextBox.ReadOnly = True
        Me.ProductCodeTextBox.Size = New System.Drawing.Size(225, 26)
        Me.ProductCodeTextBox.TabIndex = 62
        '
        'StageTextBox
        '
        Me.StageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Stage", True))
        Me.StageTextBox.Location = New System.Drawing.Point(178, 237)
        Me.StageTextBox.Name = "StageTextBox"
        Me.StageTextBox.ReadOnly = True
        Me.StageTextBox.Size = New System.Drawing.Size(291, 26)
        Me.StageTextBox.TabIndex = 72
        '
        'ProductDescriptionTextBox
        '
        Me.ProductDescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductDescription", True))
        Me.ProductDescriptionTextBox.Location = New System.Drawing.Point(178, 111)
        Me.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox"
        Me.ProductDescriptionTextBox.ReadOnly = True
        Me.ProductDescriptionTextBox.Size = New System.Drawing.Size(291, 26)
        Me.ProductDescriptionTextBox.TabIndex = 64
        '
        'OperationNameTextBox
        '
        Me.OperationNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "OperationName", True))
        Me.OperationNameTextBox.Location = New System.Drawing.Point(178, 195)
        Me.OperationNameTextBox.Name = "OperationNameTextBox"
        Me.OperationNameTextBox.ReadOnly = True
        Me.OperationNameTextBox.Size = New System.Drawing.Size(261, 26)
        Me.OperationNameTextBox.TabIndex = 70
        '
        'ProjectTextBox
        '
        Me.ProjectTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "Project", True))
        Me.ProjectTextBox.Location = New System.Drawing.Point(178, 153)
        Me.ProjectTextBox.Name = "ProjectTextBox"
        Me.ProjectTextBox.ReadOnly = True
        Me.ProjectTextBox.Size = New System.Drawing.Size(210, 26)
        Me.ProjectTextBox.TabIndex = 66
        '
        'WorkOrderOpSerialNbIDTextBox
        '
        Me.WorkOrderOpSerialNbIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "WorkOrderOpSerialNbID", True))
        Me.WorkOrderOpSerialNbIDTextBox.Location = New System.Drawing.Point(303, 279)
        Me.WorkOrderOpSerialNbIDTextBox.Name = "WorkOrderOpSerialNbIDTextBox"
        Me.WorkOrderOpSerialNbIDTextBox.ReadOnly = True
        Me.WorkOrderOpSerialNbIDTextBox.Size = New System.Drawing.Size(100, 26)
        Me.WorkOrderOpSerialNbIDTextBox.TabIndex = 80
        '
        'ProductIDTextBox
        '
        Me.ProductIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderInfoForASerialNbBindingSource, "ProductID", True))
        Me.ProductIDTextBox.Location = New System.Drawing.Point(197, 279)
        Me.ProductIDTextBox.Name = "ProductIDTextBox"
        Me.ProductIDTextBox.ReadOnly = True
        Me.ProductIDTextBox.Size = New System.Drawing.Size(100, 26)
        Me.ProductIDTextBox.TabIndex = 82
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(47, 57)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 20)
        Me.Label1.TabIndex = 57
        Me.Label1.Text = "Serial No."
        '
        'WorkOrderInfoForASerialNbTableAdapter
        '
        Me.WorkOrderInfoForASerialNbTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.DebugActionsListTableAdapter = Nothing
        Me.TableAdapterManager.RepairActionListTableAdapter = Nothing
        Me.TableAdapterManager.TblManualTestStageTableAdapter = Nothing
        Me.TableAdapterManager.TblRejectionFlowRejectionsTableAdapter = Nothing
        Me.TableAdapterManager.TblRejectionFlowTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetRejectionFlowTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'txtSerialNb
        '
        Me.txtSerialNb.Location = New System.Drawing.Point(150, 52)
        Me.txtSerialNb.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtSerialNb.Name = "txtSerialNb"
        Me.txtSerialNb.Size = New System.Drawing.Size(340, 26)
        Me.txtSerialNb.TabIndex = 56
        '
        'TblManualTestStageBindingSource
        '
        Me.TblManualTestStageBindingSource.DataMember = "TblManualTestStage"
        Me.TblManualTestStageBindingSource.DataSource = Me.DataSetRejectionFlow
        '
        'TblManualTestStageTableAdapter
        '
        Me.TblManualTestStageTableAdapter.ClearBeforeFill = True
        '
        'TestingVerifiedRemarksTextBox
        '
        Me.TestingVerifiedRemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "TestingVerifiedRemarks", True))
        Me.TestingVerifiedRemarksTextBox.Location = New System.Drawing.Point(210, 49)
        Me.TestingVerifiedRemarksTextBox.Name = "TestingVerifiedRemarksTextBox"
        Me.TestingVerifiedRemarksTextBox.Size = New System.Drawing.Size(223, 26)
        Me.TestingVerifiedRemarksTextBox.TabIndex = 80
        '
        'TestingVerifiedByTextBox
        '
        Me.TestingVerifiedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "TestingVerifiedBy", True))
        Me.TestingVerifiedByTextBox.Location = New System.Drawing.Point(210, 88)
        Me.TestingVerifiedByTextBox.Name = "TestingVerifiedByTextBox"
        Me.TestingVerifiedByTextBox.ReadOnly = True
        Me.TestingVerifiedByTextBox.Size = New System.Drawing.Size(175, 26)
        Me.TestingVerifiedByTextBox.TabIndex = 82
        '
        'TestingDoneDateTimeTextBox
        '
        Me.TestingDoneDateTimeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "TestingDoneDateTime", True))
        Me.TestingDoneDateTimeTextBox.Location = New System.Drawing.Point(210, 127)
        Me.TestingDoneDateTimeTextBox.Name = "TestingDoneDateTimeTextBox"
        Me.TestingDoneDateTimeTextBox.ReadOnly = True
        Me.TestingDoneDateTimeTextBox.Size = New System.Drawing.Size(223, 26)
        Me.TestingDoneDateTimeTextBox.TabIndex = 84
        '
        'QualityVerifiedRemarksTextBox
        '
        Me.QualityVerifiedRemarksTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "QualityVerifiedRemarks", True))
        Me.QualityVerifiedRemarksTextBox.Location = New System.Drawing.Point(210, 225)
        Me.QualityVerifiedRemarksTextBox.Name = "QualityVerifiedRemarksTextBox"
        Me.QualityVerifiedRemarksTextBox.Size = New System.Drawing.Size(223, 26)
        Me.QualityVerifiedRemarksTextBox.TabIndex = 86
        '
        'QualityVerifiedByTextBox
        '
        Me.QualityVerifiedByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "QualityVerifiedBy", True))
        Me.QualityVerifiedByTextBox.Location = New System.Drawing.Point(210, 264)
        Me.QualityVerifiedByTextBox.Name = "QualityVerifiedByTextBox"
        Me.QualityVerifiedByTextBox.ReadOnly = True
        Me.QualityVerifiedByTextBox.Size = New System.Drawing.Size(121, 26)
        Me.QualityVerifiedByTextBox.TabIndex = 88
        '
        'QualityDoneDateTimeTextBox
        '
        Me.QualityDoneDateTimeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "QualityDoneDateTime", True))
        Me.QualityDoneDateTimeTextBox.Location = New System.Drawing.Point(210, 303)
        Me.QualityDoneDateTimeTextBox.Name = "QualityDoneDateTimeTextBox"
        Me.QualityDoneDateTimeTextBox.ReadOnly = True
        Me.QualityDoneDateTimeTextBox.Size = New System.Drawing.Size(223, 26)
        Me.QualityDoneDateTimeTextBox.TabIndex = 90
        '
        'OrginalOutDateTimeTextBox
        '
        Me.OrginalOutDateTimeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "OrginalOutDateTime", True))
        Me.OrginalOutDateTimeTextBox.Location = New System.Drawing.Point(902, 401)
        Me.OrginalOutDateTimeTextBox.Name = "OrginalOutDateTimeTextBox"
        Me.OrginalOutDateTimeTextBox.Size = New System.Drawing.Size(121, 26)
        Me.OrginalOutDateTimeTextBox.TabIndex = 92
        '
        'TestingPassFailComboBox
        '
        Me.TestingPassFailComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "TestingPassFail", True))
        Me.TestingPassFailComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TestingPassFailComboBox.FormattingEnabled = True
        Me.TestingPassFailComboBox.Items.AddRange(New Object() {"Pass", "Fail"})
        Me.TestingPassFailComboBox.Location = New System.Drawing.Point(210, 8)
        Me.TestingPassFailComboBox.Name = "TestingPassFailComboBox"
        Me.TestingPassFailComboBox.Size = New System.Drawing.Size(108, 28)
        Me.TestingPassFailComboBox.TabIndex = 94
        '
        'QualityPassFailComboBox
        '
        Me.QualityPassFailComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "QualityPassFail", True))
        Me.QualityPassFailComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.QualityPassFailComboBox.FormattingEnabled = True
        Me.QualityPassFailComboBox.Items.AddRange(New Object() {"Pass", "Fail"})
        Me.QualityPassFailComboBox.Location = New System.Drawing.Point(210, 184)
        Me.QualityPassFailComboBox.Name = "QualityPassFailComboBox"
        Me.QualityPassFailComboBox.Size = New System.Drawing.Size(108, 28)
        Me.QualityPassFailComboBox.TabIndex = 96
        '
        'TblManualTestStageBindingNavigator
        '
        Me.TblManualTestStageBindingNavigator.AddNewItem = Nothing
        Me.TblManualTestStageBindingNavigator.BindingSource = Me.TblManualTestStageBindingSource
        Me.TblManualTestStageBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblManualTestStageBindingNavigator.DeleteItem = Nothing
        Me.TblManualTestStageBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblManualTestStageBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.TblManualTestStageBindingNavigatorSaveItem})
        Me.TblManualTestStageBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblManualTestStageBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblManualTestStageBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblManualTestStageBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblManualTestStageBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblManualTestStageBindingNavigator.Name = "TblManualTestStageBindingNavigator"
        Me.TblManualTestStageBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.TblManualTestStageBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblManualTestStageBindingNavigator.Size = New System.Drawing.Size(1052, 31)
        Me.TblManualTestStageBindingNavigator.TabIndex = 97
        Me.TblManualTestStageBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(54, 28)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 31)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'TblManualTestStageBindingNavigatorSaveItem
        '
        Me.TblManualTestStageBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblManualTestStageBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblManualTestStageBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblManualTestStageBindingNavigatorSaveItem.Name = "TblManualTestStageBindingNavigatorSaveItem"
        Me.TblManualTestStageBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.TblManualTestStageBindingNavigatorSaveItem.Text = "Save Data"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(LocationLabel)
        Me.Panel1.Controls.Add(Me.LocationTextBox)
        Me.Panel1.Controls.Add(BOMValueLabel)
        Me.Panel1.Controls.Add(Me.BOMValueTextBox)
        Me.Panel1.Controls.Add(LimitLabel)
        Me.Panel1.Controls.Add(Me.LimitTextBox)
        Me.Panel1.Controls.Add(MeasuredValueLabel)
        Me.Panel1.Controls.Add(Me.MeasuredValueTextBox)
        Me.Panel1.Controls.Add(PassFailLabel)
        Me.Panel1.Controls.Add(Me.PassFailComboBox)
        Me.Panel1.Controls.Add(ProductionByLabel)
        Me.Panel1.Controls.Add(Me.ProductionByTextBox)
        Me.Panel1.Controls.Add(ProductionDoneDateTimeLabel)
        Me.Panel1.Controls.Add(Me.ProductionDoneDateTimeTextBox)
        Me.Panel1.Location = New System.Drawing.Point(26, 445)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(497, 366)
        Me.Panel1.TabIndex = 98
        '
        'LocationTextBox
        '
        Me.LocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "Location", True))
        Me.LocationTextBox.Location = New System.Drawing.Point(222, 28)
        Me.LocationTextBox.Name = "LocationTextBox"
        Me.LocationTextBox.Size = New System.Drawing.Size(217, 26)
        Me.LocationTextBox.TabIndex = 80
        '
        'BOMValueTextBox
        '
        Me.BOMValueTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "BOMValue", True))
        Me.BOMValueTextBox.Location = New System.Drawing.Point(222, 72)
        Me.BOMValueTextBox.Name = "BOMValueTextBox"
        Me.BOMValueTextBox.Size = New System.Drawing.Size(150, 26)
        Me.BOMValueTextBox.TabIndex = 82
        '
        'LimitTextBox
        '
        Me.LimitTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "Limit", True))
        Me.LimitTextBox.Location = New System.Drawing.Point(222, 116)
        Me.LimitTextBox.Name = "LimitTextBox"
        Me.LimitTextBox.Size = New System.Drawing.Size(121, 26)
        Me.LimitTextBox.TabIndex = 84
        '
        'MeasuredValueTextBox
        '
        Me.MeasuredValueTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "MeasuredValue", True))
        Me.MeasuredValueTextBox.Location = New System.Drawing.Point(222, 160)
        Me.MeasuredValueTextBox.Name = "MeasuredValueTextBox"
        Me.MeasuredValueTextBox.Size = New System.Drawing.Size(166, 26)
        Me.MeasuredValueTextBox.TabIndex = 86
        '
        'PassFailComboBox
        '
        Me.PassFailComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "PassFail", True))
        Me.PassFailComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.PassFailComboBox.FormattingEnabled = True
        Me.PassFailComboBox.Items.AddRange(New Object() {"Pass", "Fail"})
        Me.PassFailComboBox.Location = New System.Drawing.Point(222, 204)
        Me.PassFailComboBox.Name = "PassFailComboBox"
        Me.PassFailComboBox.Size = New System.Drawing.Size(121, 28)
        Me.PassFailComboBox.TabIndex = 88
        '
        'ProductionByTextBox
        '
        Me.ProductionByTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "ProductionBy", True))
        Me.ProductionByTextBox.Location = New System.Drawing.Point(222, 250)
        Me.ProductionByTextBox.Name = "ProductionByTextBox"
        Me.ProductionByTextBox.ReadOnly = True
        Me.ProductionByTextBox.Size = New System.Drawing.Size(191, 26)
        Me.ProductionByTextBox.TabIndex = 94
        '
        'ProductionDoneDateTimeTextBox
        '
        Me.ProductionDoneDateTimeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblManualTestStageBindingSource, "ProductionDoneDateTime", True))
        Me.ProductionDoneDateTimeTextBox.Location = New System.Drawing.Point(222, 294)
        Me.ProductionDoneDateTimeTextBox.Name = "ProductionDoneDateTimeTextBox"
        Me.ProductionDoneDateTimeTextBox.ReadOnly = True
        Me.ProductionDoneDateTimeTextBox.Size = New System.Drawing.Size(247, 26)
        Me.ProductionDoneDateTimeTextBox.TabIndex = 96
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.TestingPassFailComboBox)
        Me.Panel3.Controls.Add(TestingPassFailLabel)
        Me.Panel3.Controls.Add(Me.TestingDoneDateTimeTextBox)
        Me.Panel3.Controls.Add(Me.QualityVerifiedRemarksTextBox)
        Me.Panel3.Controls.Add(QualityVerifiedRemarksLabel)
        Me.Panel3.Controls.Add(Me.QualityVerifiedByTextBox)
        Me.Panel3.Controls.Add(TestingVerifiedRemarksLabel)
        Me.Panel3.Controls.Add(Me.QualityDoneDateTimeTextBox)
        Me.Panel3.Controls.Add(TestingDoneDateTimeLabel)
        Me.Panel3.Controls.Add(QualityVerifiedByLabel)
        Me.Panel3.Controls.Add(Me.TestingVerifiedRemarksTextBox)
        Me.Panel3.Controls.Add(Me.QualityPassFailComboBox)
        Me.Panel3.Controls.Add(Me.TestingVerifiedByTextBox)
        Me.Panel3.Controls.Add(QualityDoneDateTimeLabel)
        Me.Panel3.Controls.Add(TestingVerifiedByLabel)
        Me.Panel3.Controls.Add(QualityPassFailLabel)
        Me.Panel3.Location = New System.Drawing.Point(531, 91)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(497, 341)
        Me.Panel3.TabIndex = 99
        '
        'FrmManualTest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1052, 832)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.TblManualTestStageBindingNavigator)
        Me.Controls.Add(Me.OrginalOutDateTimeTextBox)
        Me.Controls.Add(Me.txtSerialNb)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel2)
        Me.Name = "FrmManualTest"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmManualTest"
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.WorkOrderInfoForASerialNbBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetRejectionFlow, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblManualTestStageBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblManualTestStageBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblManualTestStageBindingNavigator.ResumeLayout(False)
        Me.TblManualTestStageBindingNavigator.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents DataSetRejectionFlow As DataSetRejectionFlow
    Friend WithEvents WorkOrderInfoForASerialNbBindingSource As BindingSource
    Friend WithEvents WorkOrderInfoForASerialNbTableAdapter As DataSetRejectionFlowTableAdapters.WorkOrderInfoForASerialNbTableAdapter
    Friend WithEvents TableAdapterManager As DataSetRejectionFlowTableAdapters.TableAdapterManager
    Friend WithEvents WorkOrderNumberTextBox As TextBox
    Friend WithEvents ProductCodeTextBox As TextBox
    Friend WithEvents ProductDescriptionTextBox As TextBox
    Friend WithEvents ProjectTextBox As TextBox
    Friend WithEvents OperationNameTextBox As TextBox
    Friend WithEvents StageTextBox As TextBox
    Friend WithEvents SerialNumberTextBox As TextBox
    Friend WithEvents WorkOrderOpSerialNbIDTextBox As TextBox
    Friend WithEvents ProductIDTextBox As TextBox
    Friend WithEvents txtSerialNb As TextBox
    Friend WithEvents TblManualTestStageBindingSource As BindingSource
    Friend WithEvents TblManualTestStageTableAdapter As DataSetRejectionFlowTableAdapters.TblManualTestStageTableAdapter
    Friend WithEvents TestingVerifiedRemarksTextBox As TextBox
    Friend WithEvents TestingVerifiedByTextBox As TextBox
    Friend WithEvents TestingDoneDateTimeTextBox As TextBox
    Friend WithEvents QualityVerifiedRemarksTextBox As TextBox
    Friend WithEvents QualityVerifiedByTextBox As TextBox
    Friend WithEvents QualityDoneDateTimeTextBox As TextBox
    Friend WithEvents OrginalOutDateTimeTextBox As TextBox
    Friend WithEvents TestingPassFailComboBox As ComboBox
    Friend WithEvents QualityPassFailComboBox As ComboBox
    Friend WithEvents TblManualTestStageBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TblManualTestStageBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents LocationTextBox As TextBox
    Friend WithEvents BOMValueTextBox As TextBox
    Friend WithEvents LimitTextBox As TextBox
    Friend WithEvents MeasuredValueTextBox As TextBox
    Friend WithEvents PassFailComboBox As ComboBox
    Friend WithEvents ProductionByTextBox As TextBox
    Friend WithEvents ProductionDoneDateTimeTextBox As TextBox
    Friend WithEvents Panel3 As Panel
End Class
