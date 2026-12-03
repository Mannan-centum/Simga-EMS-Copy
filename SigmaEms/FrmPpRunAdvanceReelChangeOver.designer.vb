<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPpRunAdvanceReelChangeOver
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
        Dim Label2 As System.Windows.Forms.Label
        Dim TraceabilityNumberLabel As System.Windows.Forms.Label
        Dim PcbaPartNumberLabel As System.Windows.Forms.Label
        Dim Label13 As System.Windows.Forms.Label
        Me.DataSetPp = New SigmaEms.DataSetPp()
        Me.PP_RunItems_AdvanceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PP_RunItems_AdvanceTableAdapter = New SigmaEms.DataSetPpTableAdapters.PP_RunItems_AdvanceTableAdapter()
        Me.TableAdapterManager = New SigmaEms.DataSetPpTableAdapters.TableAdapterManager()
        Me.PP_RunItems_AdvanceDataGridView = New System.Windows.Forms.DataGridView()
        Me.txtScanStr = New System.Windows.Forms.TextBox()
        Me.btnLoadingVerify = New System.Windows.Forms.Button()
        Me.TraceabilityNumberTextBox = New System.Windows.Forms.TextBox()
        Me.PcbaPartNumberTextBox = New System.Windows.Forms.TextBox()
        Me.txtBinCode = New System.Windows.Forms.TextBox()
        Me.PanelVarifyReelChange = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.LabelQtyVerified = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TxtFeederLocationForNewReel = New System.Windows.Forms.TextBox()
        Me.Splitter3 = New System.Windows.Forms.Splitter()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtNewReelCPNforVarification = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtFeederPosForVarification = New System.Windows.Forms.TextBox()
        Me.txtCPNForVArification = New System.Windows.Forms.TextBox()
        Me.SplitterPosition = New System.Windows.Forms.Splitter()
        Me.SplitterNewReel = New System.Windows.Forms.Splitter()
        Me.SplitterOgData = New System.Windows.Forms.Splitter()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SelectForReelChange = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ReelChanged = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.SetNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FeederPosition = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentPartNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComponentDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyPerBoard = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MeasurementUnit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NominalValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PercentageTolerance = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MeasuredValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IgaReceiptNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SupplierLotNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ManufacturerPartNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ManufacturerDateCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BodyMark = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MSLHours = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LoadedQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BalanceQty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScannedByOperator = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ScanDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VerifiedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Remarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StorageLocation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FeederType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Feeder = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Type = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FeedPitch = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Ploarity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Label2 = New System.Windows.Forms.Label()
        TraceabilityNumberLabel = New System.Windows.Forms.Label()
        PcbaPartNumberLabel = New System.Windows.Forms.Label()
        Label13 = New System.Windows.Forms.Label()
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_RunItems_AdvanceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PP_RunItems_AdvanceDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelVarifyReelChange.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(12, 58)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(32, 13)
        Label2.TabIndex = 321
        Label2.Text = "Scan"
        '
        'TraceabilityNumberLabel
        '
        TraceabilityNumberLabel.AutoSize = True
        TraceabilityNumberLabel.Location = New System.Drawing.Point(10, 15)
        TraceabilityNumberLabel.Name = "TraceabilityNumberLabel"
        TraceabilityNumberLabel.Size = New System.Drawing.Size(104, 13)
        TraceabilityNumberLabel.TabIndex = 324
        TraceabilityNumberLabel.Text = "Traceability Number:"
        '
        'PcbaPartNumberLabel
        '
        PcbaPartNumberLabel.AutoSize = True
        PcbaPartNumberLabel.Location = New System.Drawing.Point(226, 14)
        PcbaPartNumberLabel.Name = "PcbaPartNumberLabel"
        PcbaPartNumberLabel.Size = New System.Drawing.Size(100, 13)
        PcbaPartNumberLabel.TabIndex = 326
        PcbaPartNumberLabel.Text = "PCBA Part Number:"
        '
        'Label13
        '
        Label13.AutoSize = True
        Label13.Location = New System.Drawing.Point(503, 15)
        Label13.Name = "Label13"
        Label13.Size = New System.Drawing.Size(53, 13)
        Label13.TabIndex = 328
        Label13.Text = "Bin Code:"
        '
        'DataSetPp
        '
        Me.DataSetPp.DataSetName = "DataSetPp"
        Me.DataSetPp.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PP_RunItems_AdvanceBindingSource
        '
        Me.PP_RunItems_AdvanceBindingSource.DataMember = "PP_RunItems_Advance"
        Me.PP_RunItems_AdvanceBindingSource.DataSource = Me.DataSetPp
        '
        'PP_RunItems_AdvanceTableAdapter
        '
        Me.PP_RunItems_AdvanceTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.PP_BomItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_BomTableAdapter = Nothing
        Me.TableAdapterManager.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PP_Run_MSL_TrackingTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunItems_AdvanceTableAdapter = Me.PP_RunItems_AdvanceTableAdapter
        Me.TableAdapterManager.PP_RunItemsTableAdapter = Nothing
        Me.TableAdapterManager.PP_RunTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkNewSerialNbsTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkNewTableAdapter = Nothing
        Me.TableAdapterManager.PP_TraceabilityLinkTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = SigmaEms.DataSetPpTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'PP_RunItems_AdvanceDataGridView
        '
        Me.PP_RunItems_AdvanceDataGridView.AllowUserToAddRows = False
        Me.PP_RunItems_AdvanceDataGridView.AllowUserToDeleteRows = False
        Me.PP_RunItems_AdvanceDataGridView.AutoGenerateColumns = False
        Me.PP_RunItems_AdvanceDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PP_RunItems_AdvanceDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn3, Me.SelectForReelChange, Me.ReelChanged, Me.SetNumber, Me.DataGridViewTextBoxColumn5, Me.FeederPosition, Me.ComponentPartNumber, Me.ComponentDescription, Me.QtyPerBoard, Me.MeasurementUnit, Me.NominalValue, Me.PercentageTolerance, Me.MeasuredValue, Me.IgaReceiptNumber, Me.LotNumber, Me.SupplierLotNumber, Me.ManufacturerPartNo, Me.ManufacturerDateCode, Me.BodyMark, Me.MSLHours, Me.LoadedQty, Me.BalanceQty, Me.ScannedByOperator, Me.ScanDateTime, Me.VerifiedBy, Me.Remarks, Me.StorageLocation, Me.FeederType, Me.Feeder, Me.Type, Me.FeedPitch, Me.Ploarity})
        Me.PP_RunItems_AdvanceDataGridView.DataSource = Me.PP_RunItems_AdvanceBindingSource
        Me.PP_RunItems_AdvanceDataGridView.Location = New System.Drawing.Point(12, 82)
        Me.PP_RunItems_AdvanceDataGridView.Name = "PP_RunItems_AdvanceDataGridView"
        Me.PP_RunItems_AdvanceDataGridView.Size = New System.Drawing.Size(1040, 357)
        Me.PP_RunItems_AdvanceDataGridView.TabIndex = 1
        '
        'txtScanStr
        '
        Me.txtScanStr.Location = New System.Drawing.Point(50, 55)
        Me.txtScanStr.Name = "txtScanStr"
        Me.txtScanStr.ShortcutsEnabled = False
        Me.txtScanStr.Size = New System.Drawing.Size(442, 20)
        Me.txtScanStr.TabIndex = 322
        '
        'btnLoadingVerify
        '
        Me.btnLoadingVerify.Location = New System.Drawing.Point(508, 53)
        Me.btnLoadingVerify.Name = "btnLoadingVerify"
        Me.btnLoadingVerify.Size = New System.Drawing.Size(125, 23)
        Me.btnLoadingVerify.TabIndex = 323
        Me.btnLoadingVerify.Text = "Loading Verification"
        Me.btnLoadingVerify.UseVisualStyleBackColor = True
        '
        'TraceabilityNumberTextBox
        '
        Me.TraceabilityNumberTextBox.Location = New System.Drawing.Point(120, 12)
        Me.TraceabilityNumberTextBox.Name = "TraceabilityNumberTextBox"
        Me.TraceabilityNumberTextBox.ReadOnly = True
        Me.TraceabilityNumberTextBox.Size = New System.Drawing.Size(95, 20)
        Me.TraceabilityNumberTextBox.TabIndex = 325
        '
        'PcbaPartNumberTextBox
        '
        Me.PcbaPartNumberTextBox.Location = New System.Drawing.Point(341, 12)
        Me.PcbaPartNumberTextBox.Name = "PcbaPartNumberTextBox"
        Me.PcbaPartNumberTextBox.ReadOnly = True
        Me.PcbaPartNumberTextBox.Size = New System.Drawing.Size(151, 20)
        Me.PcbaPartNumberTextBox.TabIndex = 327
        '
        'txtBinCode
        '
        Me.txtBinCode.Location = New System.Drawing.Point(571, 12)
        Me.txtBinCode.Name = "txtBinCode"
        Me.txtBinCode.ReadOnly = True
        Me.txtBinCode.Size = New System.Drawing.Size(109, 20)
        Me.txtBinCode.TabIndex = 329
        '
        'PanelVarifyReelChange
        '
        Me.PanelVarifyReelChange.Controls.Add(Me.Label7)
        Me.PanelVarifyReelChange.Controls.Add(Me.LabelQtyVerified)
        Me.PanelVarifyReelChange.Controls.Add(Me.Label12)
        Me.PanelVarifyReelChange.Controls.Add(Me.TxtFeederLocationForNewReel)
        Me.PanelVarifyReelChange.Controls.Add(Me.Splitter3)
        Me.PanelVarifyReelChange.Controls.Add(Me.Label11)
        Me.PanelVarifyReelChange.Controls.Add(Me.Label10)
        Me.PanelVarifyReelChange.Controls.Add(Me.Label9)
        Me.PanelVarifyReelChange.Controls.Add(Me.Label8)
        Me.PanelVarifyReelChange.Controls.Add(Me.txtNewReelCPNforVarification)
        Me.PanelVarifyReelChange.Controls.Add(Me.Label6)
        Me.PanelVarifyReelChange.Controls.Add(Me.txtFeederPosForVarification)
        Me.PanelVarifyReelChange.Controls.Add(Me.txtCPNForVArification)
        Me.PanelVarifyReelChange.Controls.Add(Me.SplitterPosition)
        Me.PanelVarifyReelChange.Controls.Add(Me.SplitterNewReel)
        Me.PanelVarifyReelChange.Controls.Add(Me.SplitterOgData)
        Me.PanelVarifyReelChange.Location = New System.Drawing.Point(57, 9)
        Me.PanelVarifyReelChange.Name = "PanelVarifyReelChange"
        Me.PanelVarifyReelChange.Size = New System.Drawing.Size(962, 433)
        Me.PanelVarifyReelChange.TabIndex = 330
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(426, 6)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(90, 20)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Scan CPN"
        '
        'LabelQtyVerified
        '
        Me.LabelQtyVerified.AutoSize = True
        Me.LabelQtyVerified.BackColor = System.Drawing.Color.Transparent
        Me.LabelQtyVerified.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelQtyVerified.Location = New System.Drawing.Point(333, 233)
        Me.LabelQtyVerified.Name = "LabelQtyVerified"
        Me.LabelQtyVerified.Size = New System.Drawing.Size(0, 24)
        Me.LabelQtyVerified.TabIndex = 16
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Location = New System.Drawing.Point(655, 171)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(80, 13)
        Me.Label12.TabIndex = 14
        Me.Label12.Text = "Feeder Position"
        '
        'TxtFeederLocationForNewReel
        '
        Me.TxtFeederLocationForNewReel.Location = New System.Drawing.Point(658, 188)
        Me.TxtFeederLocationForNewReel.Name = "TxtFeederLocationForNewReel"
        Me.TxtFeederLocationForNewReel.ReadOnly = True
        Me.TxtFeederLocationForNewReel.ShortcutsEnabled = False
        Me.TxtFeederLocationForNewReel.Size = New System.Drawing.Size(112, 20)
        Me.TxtFeederLocationForNewReel.TabIndex = 13
        '
        'Splitter3
        '
        Me.Splitter3.Location = New System.Drawing.Point(960, 0)
        Me.Splitter3.Name = "Splitter3"
        Me.Splitter3.Size = New System.Drawing.Size(320, 433)
        Me.Splitter3.TabIndex = 12
        Me.Splitter3.TabStop = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(711, 5)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(181, 20)
        Me.Label11.TabIndex = 11
        Me.Label11.Text = "Scan Feeder Position"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Location = New System.Drawing.Point(333, 172)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(29, 13)
        Me.Label10.TabIndex = 10
        Me.Label10.Text = "CPN"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Label9.Location = New System.Drawing.Point(14, 217)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(80, 13)
        Me.Label9.TabIndex = 9
        Me.Label9.Text = "Feeder Position"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Label8.Location = New System.Drawing.Point(14, 115)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(29, 13)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "CPN"
        '
        'txtNewReelCPNforVarification
        '
        Me.txtNewReelCPNforVarification.Location = New System.Drawing.Point(336, 188)
        Me.txtNewReelCPNforVarification.Name = "txtNewReelCPNforVarification"
        Me.txtNewReelCPNforVarification.ShortcutsEnabled = False
        Me.txtNewReelCPNforVarification.Size = New System.Drawing.Size(290, 20)
        Me.txtNewReelCPNforVarification.TabIndex = 7
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(97, 6)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(120, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "CPN To Verify"
        '
        'txtFeederPosForVarification
        '
        Me.txtFeederPosForVarification.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.txtFeederPosForVarification.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtFeederPosForVarification.Enabled = False
        Me.txtFeederPosForVarification.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFeederPosForVarification.Location = New System.Drawing.Point(16, 233)
        Me.txtFeederPosForVarification.Multiline = True
        Me.txtFeederPosForVarification.Name = "txtFeederPosForVarification"
        Me.txtFeederPosForVarification.ReadOnly = True
        Me.txtFeederPosForVarification.Size = New System.Drawing.Size(247, 133)
        Me.txtFeederPosForVarification.TabIndex = 4
        '
        'txtCPNForVArification
        '
        Me.txtCPNForVArification.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.txtCPNForVArification.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtCPNForVArification.Enabled = False
        Me.txtCPNForVArification.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCPNForVArification.Location = New System.Drawing.Point(16, 131)
        Me.txtCPNForVArification.Multiline = True
        Me.txtCPNForVArification.Name = "txtCPNForVArification"
        Me.txtCPNForVArification.ReadOnly = True
        Me.txtCPNForVArification.Size = New System.Drawing.Size(290, 77)
        Me.txtCPNForVArification.TabIndex = 3
        '
        'SplitterPosition
        '
        Me.SplitterPosition.BackColor = System.Drawing.SystemColors.Control
        Me.SplitterPosition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitterPosition.Location = New System.Drawing.Point(640, 0)
        Me.SplitterPosition.Name = "SplitterPosition"
        Me.SplitterPosition.Size = New System.Drawing.Size(320, 433)
        Me.SplitterPosition.TabIndex = 2
        Me.SplitterPosition.TabStop = False
        '
        'SplitterNewReel
        '
        Me.SplitterNewReel.BackColor = System.Drawing.SystemColors.Control
        Me.SplitterNewReel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitterNewReel.Location = New System.Drawing.Point(320, 0)
        Me.SplitterNewReel.Name = "SplitterNewReel"
        Me.SplitterNewReel.Size = New System.Drawing.Size(320, 433)
        Me.SplitterNewReel.TabIndex = 1
        Me.SplitterNewReel.TabStop = False
        '
        'SplitterOgData
        '
        Me.SplitterOgData.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.SplitterOgData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitterOgData.Location = New System.Drawing.Point(0, 0)
        Me.SplitterOgData.Name = "SplitterOgData"
        Me.SplitterOgData.Size = New System.Drawing.Size(320, 433)
        Me.SplitterOgData.TabIndex = 0
        Me.SplitterOgData.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "AdvanceRunItemID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "AdvanceRunItemID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "RunID"
        Me.DataGridViewTextBoxColumn3.HeaderText = "RunID"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Visible = False
        '
        'SelectForReelChange
        '
        Me.SelectForReelChange.DataPropertyName = "SelectForReelChange"
        Me.SelectForReelChange.HeaderText = "Select For Reel Change"
        Me.SelectForReelChange.Name = "SelectForReelChange"
        Me.SelectForReelChange.Visible = False
        '
        'ReelChanged
        '
        Me.ReelChanged.DataPropertyName = "ReelChanged"
        Me.ReelChanged.HeaderText = "ReelChanged"
        Me.ReelChanged.Name = "ReelChanged"
        Me.ReelChanged.Visible = False
        '
        'SetNumber
        '
        Me.SetNumber.DataPropertyName = "SetNumber"
        Me.SetNumber.HeaderText = "Set Number"
        Me.SetNumber.Name = "SetNumber"
        Me.SetNumber.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "ChangedSetNumber"
        Me.DataGridViewTextBoxColumn5.HeaderText = "ChangedSetNumber"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Visible = False
        '
        'FeederPosition
        '
        Me.FeederPosition.DataPropertyName = "FeederPosition"
        Me.FeederPosition.HeaderText = "Feeder Position"
        Me.FeederPosition.Name = "FeederPosition"
        Me.FeederPosition.ReadOnly = True
        '
        'ComponentPartNumber
        '
        Me.ComponentPartNumber.DataPropertyName = "ComponentPartNumber"
        Me.ComponentPartNumber.HeaderText = "Component Part Number"
        Me.ComponentPartNumber.Name = "ComponentPartNumber"
        Me.ComponentPartNumber.ReadOnly = True
        '
        'ComponentDescription
        '
        Me.ComponentDescription.DataPropertyName = "ComponentDescription"
        Me.ComponentDescription.HeaderText = "Component Description"
        Me.ComponentDescription.Name = "ComponentDescription"
        Me.ComponentDescription.ReadOnly = True
        '
        'QtyPerBoard
        '
        Me.QtyPerBoard.DataPropertyName = "QtyPerBoard"
        Me.QtyPerBoard.HeaderText = "Qty Per Board"
        Me.QtyPerBoard.Name = "QtyPerBoard"
        Me.QtyPerBoard.ReadOnly = True
        '
        'MeasurementUnit
        '
        Me.MeasurementUnit.DataPropertyName = "MeasurementUnit"
        Me.MeasurementUnit.HeaderText = "Measurement Unit"
        Me.MeasurementUnit.Name = "MeasurementUnit"
        Me.MeasurementUnit.ReadOnly = True
        '
        'NominalValue
        '
        Me.NominalValue.DataPropertyName = "NominalValue"
        Me.NominalValue.HeaderText = "Nominal Value"
        Me.NominalValue.Name = "NominalValue"
        Me.NominalValue.ReadOnly = True
        '
        'PercentageTolerance
        '
        Me.PercentageTolerance.DataPropertyName = "PercentageTolerance"
        Me.PercentageTolerance.HeaderText = "Percentage Tolerance"
        Me.PercentageTolerance.Name = "PercentageTolerance"
        Me.PercentageTolerance.ReadOnly = True
        '
        'MeasuredValue
        '
        Me.MeasuredValue.DataPropertyName = "MeasuredValue"
        Me.MeasuredValue.HeaderText = "Measured Value"
        Me.MeasuredValue.Name = "MeasuredValue"
        Me.MeasuredValue.ReadOnly = True
        '
        'IgaReceiptNumber
        '
        Me.IgaReceiptNumber.DataPropertyName = "IgaReceiptNumber"
        Me.IgaReceiptNumber.HeaderText = "Iga Receipt Number"
        Me.IgaReceiptNumber.Name = "IgaReceiptNumber"
        Me.IgaReceiptNumber.ReadOnly = True
        '
        'LotNumber
        '
        Me.LotNumber.DataPropertyName = "LotNumber"
        Me.LotNumber.HeaderText = "Lot Number"
        Me.LotNumber.Name = "LotNumber"
        Me.LotNumber.ReadOnly = True
        '
        'SupplierLotNumber
        '
        Me.SupplierLotNumber.DataPropertyName = "SupplierLotNumber"
        Me.SupplierLotNumber.HeaderText = "Supplier Lot Number"
        Me.SupplierLotNumber.Name = "SupplierLotNumber"
        Me.SupplierLotNumber.ReadOnly = True
        '
        'ManufacturerPartNo
        '
        Me.ManufacturerPartNo.DataPropertyName = "ManufacturerPartNo"
        Me.ManufacturerPartNo.HeaderText = "Manufacturer Part No"
        Me.ManufacturerPartNo.Name = "ManufacturerPartNo"
        Me.ManufacturerPartNo.ReadOnly = True
        '
        'ManufacturerDateCode
        '
        Me.ManufacturerDateCode.DataPropertyName = "ManufacturerDateCode"
        Me.ManufacturerDateCode.HeaderText = "Manufacturer Date Code"
        Me.ManufacturerDateCode.Name = "ManufacturerDateCode"
        Me.ManufacturerDateCode.ReadOnly = True
        '
        'BodyMark
        '
        Me.BodyMark.DataPropertyName = "BodyMark"
        Me.BodyMark.HeaderText = "Body Mark"
        Me.BodyMark.Name = "BodyMark"
        Me.BodyMark.ReadOnly = True
        '
        'MSLHours
        '
        Me.MSLHours.DataPropertyName = "MSLHours"
        Me.MSLHours.HeaderText = "MSL Hours"
        Me.MSLHours.Name = "MSLHours"
        Me.MSLHours.ReadOnly = True
        '
        'LoadedQty
        '
        Me.LoadedQty.DataPropertyName = "LoadedQty"
        Me.LoadedQty.HeaderText = "Loaded Qty"
        Me.LoadedQty.Name = "LoadedQty"
        Me.LoadedQty.ReadOnly = True
        '
        'BalanceQty
        '
        Me.BalanceQty.DataPropertyName = "BalanceQty"
        Me.BalanceQty.HeaderText = "Balance Qty"
        Me.BalanceQty.Name = "BalanceQty"
        Me.BalanceQty.ReadOnly = True
        '
        'ScannedByOperator
        '
        Me.ScannedByOperator.DataPropertyName = "Operator"
        Me.ScannedByOperator.HeaderText = "Operator"
        Me.ScannedByOperator.Name = "ScannedByOperator"
        Me.ScannedByOperator.ReadOnly = True
        '
        'ScanDateTime
        '
        Me.ScanDateTime.DataPropertyName = "ScanDateTime"
        Me.ScanDateTime.HeaderText = "Scan Date Time"
        Me.ScanDateTime.Name = "ScanDateTime"
        Me.ScanDateTime.ReadOnly = True
        '
        'VerifiedBy
        '
        Me.VerifiedBy.DataPropertyName = "VerifiedBy"
        Me.VerifiedBy.HeaderText = "Verified By"
        Me.VerifiedBy.Name = "VerifiedBy"
        Me.VerifiedBy.ReadOnly = True
        '
        'Remarks
        '
        Me.Remarks.DataPropertyName = "Remarks"
        Me.Remarks.HeaderText = "Remarks"
        Me.Remarks.Name = "Remarks"
        Me.Remarks.ReadOnly = True
        '
        'StorageLocation
        '
        Me.StorageLocation.DataPropertyName = "StorageLocation"
        Me.StorageLocation.HeaderText = "Storage Location"
        Me.StorageLocation.Name = "StorageLocation"
        Me.StorageLocation.ReadOnly = True
        '
        'FeederType
        '
        Me.FeederType.DataPropertyName = "FeederType"
        Me.FeederType.HeaderText = "Feeder Type"
        Me.FeederType.Name = "FeederType"
        Me.FeederType.ReadOnly = True
        Me.FeederType.Visible = False
        '
        'Feeder
        '
        Me.Feeder.DataPropertyName = "Feeder"
        Me.Feeder.HeaderText = "Feeder"
        Me.Feeder.Name = "Feeder"
        Me.Feeder.ReadOnly = True
        Me.Feeder.Visible = False
        '
        'Type
        '
        Me.Type.DataPropertyName = "Type"
        Me.Type.HeaderText = "Type"
        Me.Type.Name = "Type"
        Me.Type.ReadOnly = True
        Me.Type.Visible = False
        '
        'FeedPitch
        '
        Me.FeedPitch.DataPropertyName = "FeedPitch"
        Me.FeedPitch.HeaderText = "Feed Pitch"
        Me.FeedPitch.Name = "FeedPitch"
        Me.FeedPitch.ReadOnly = True
        Me.FeedPitch.Visible = False
        '
        'Ploarity
        '
        Me.Ploarity.DataPropertyName = "Ploarity"
        Me.Ploarity.HeaderText = "Ploarity"
        Me.Ploarity.Name = "Ploarity"
        Me.Ploarity.ReadOnly = True
        Me.Ploarity.Visible = False
        '
        'FrmPpRunAdvanceReelChangeOver
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1076, 451)
        Me.Controls.Add(Me.PanelVarifyReelChange)
        Me.Controls.Add(Me.txtBinCode)
        Me.Controls.Add(Label13)
        Me.Controls.Add(PcbaPartNumberLabel)
        Me.Controls.Add(Me.PcbaPartNumberTextBox)
        Me.Controls.Add(TraceabilityNumberLabel)
        Me.Controls.Add(Me.TraceabilityNumberTextBox)
        Me.Controls.Add(Me.btnLoadingVerify)
        Me.Controls.Add(Me.txtScanStr)
        Me.Controls.Add(Label2)
        Me.Controls.Add(Me.PP_RunItems_AdvanceDataGridView)
        Me.Name = "FrmPpRunAdvanceReelChangeOver"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Advance Reel Change Over"
        CType(Me.DataSetPp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_RunItems_AdvanceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PP_RunItems_AdvanceDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelVarifyReelChange.ResumeLayout(False)
        Me.PanelVarifyReelChange.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataSetPp As DataSetPp
    Friend WithEvents PP_RunItems_AdvanceBindingSource As BindingSource
    Friend WithEvents PP_RunItems_AdvanceTableAdapter As DataSetPpTableAdapters.PP_RunItems_AdvanceTableAdapter
    Friend WithEvents TableAdapterManager As DataSetPpTableAdapters.TableAdapterManager
    Friend WithEvents PP_RunItems_AdvanceDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents txtScanStr As TextBox
    Friend WithEvents btnLoadingVerify As Button
    Friend WithEvents TraceabilityNumberTextBox As TextBox
    Friend WithEvents PcbaPartNumberTextBox As TextBox
    Friend WithEvents txtBinCode As TextBox
    Friend WithEvents PanelVarifyReelChange As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents LabelQtyVerified As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents TxtFeederLocationForNewReel As TextBox
    Friend WithEvents Splitter3 As Splitter
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNewReelCPNforVarification As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtFeederPosForVarification As TextBox
    Friend WithEvents txtCPNForVArification As TextBox
    Friend WithEvents SplitterPosition As Splitter
    Friend WithEvents SplitterNewReel As Splitter
    Friend WithEvents SplitterOgData As Splitter
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents SelectForReelChange As DataGridViewCheckBoxColumn
    Friend WithEvents ReelChanged As DataGridViewCheckBoxColumn
    Friend WithEvents SetNumber As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents FeederPosition As DataGridViewTextBoxColumn
    Friend WithEvents ComponentPartNumber As DataGridViewTextBoxColumn
    Friend WithEvents ComponentDescription As DataGridViewTextBoxColumn
    Friend WithEvents QtyPerBoard As DataGridViewTextBoxColumn
    Friend WithEvents MeasurementUnit As DataGridViewTextBoxColumn
    Friend WithEvents NominalValue As DataGridViewTextBoxColumn
    Friend WithEvents PercentageTolerance As DataGridViewTextBoxColumn
    Friend WithEvents MeasuredValue As DataGridViewTextBoxColumn
    Friend WithEvents IgaReceiptNumber As DataGridViewTextBoxColumn
    Friend WithEvents LotNumber As DataGridViewTextBoxColumn
    Friend WithEvents SupplierLotNumber As DataGridViewTextBoxColumn
    Friend WithEvents ManufacturerPartNo As DataGridViewTextBoxColumn
    Friend WithEvents ManufacturerDateCode As DataGridViewTextBoxColumn
    Friend WithEvents BodyMark As DataGridViewTextBoxColumn
    Friend WithEvents MSLHours As DataGridViewTextBoxColumn
    Friend WithEvents LoadedQty As DataGridViewTextBoxColumn
    Friend WithEvents BalanceQty As DataGridViewTextBoxColumn
    Friend WithEvents ScannedByOperator As DataGridViewTextBoxColumn
    Friend WithEvents ScanDateTime As DataGridViewTextBoxColumn
    Friend WithEvents VerifiedBy As DataGridViewTextBoxColumn
    Friend WithEvents Remarks As DataGridViewTextBoxColumn
    Friend WithEvents StorageLocation As DataGridViewTextBoxColumn
    Friend WithEvents FeederType As DataGridViewTextBoxColumn
    Friend WithEvents Feeder As DataGridViewTextBoxColumn
    Friend WithEvents Type As DataGridViewTextBoxColumn
    Friend WithEvents FeedPitch As DataGridViewTextBoxColumn
    Friend WithEvents Ploarity As DataGridViewTextBoxColumn
End Class
