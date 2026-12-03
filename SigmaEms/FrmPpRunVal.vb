'Imports DocumentFormat.OpenXml.Spreadsheet

Imports System.IO
Imports System.Threading
Imports System.Windows.Controls
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class FrmPpRunVal

    Dim mySig As New SigmaDataHandler
    Dim mailer As New Mailer

    Dim WithEvents myScanner As New clsSymbolScanner
    Delegate Sub SetTextCallback(ByVal [text] As String)
    Dim ScannerComOpened As Boolean
    Dim infoForVarificationPanel As String = ""
    Dim myBaan As New baanLiveDbHandler
    Private lastKeystrokeTime As DateTime
    Private isScannerInput As Boolean
    Private WithEvents btnAddComponent As New System.Windows.Forms.Button
    Private WithEvents btnDeleteComponent As New System.Windows.Forms.Button

    Private Sub PP_RunBindingNavigatorSaveItem_Click_1(sender As Object, e As EventArgs) Handles PP_RunBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub btnAddComponent_Click(sender As Object, e As EventArgs) Handles btnAddComponent.Click
        If RunIDTextBox.Text.Trim() = "" Then
            MsgBox("Open a run first.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim cpn As String = InputBox("Component Part Number:", "Add Component")
        If cpn.Trim() = "" Then Return

        Dim description As String = InputBox("Component Description:", "Add Component")

        Dim qtyStr As String = InputBox("Qty Per Board:", "Add Component")
        Dim qty As Integer
        If Not Integer.TryParse(qtyStr, qty) Then
            MsgBox("Enter a valid whole number for Qty Per Board.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim feederPos As String = InputBox("Feeder Position:", "Add Component")

        mySig.AddPpRunItemManually(CInt(RunIDTextBox.Text), cpn.Trim(), description.Trim(), qty, feederPos.Trim())
        Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
        MsgBox("Component added.", MsgBoxStyle.Information)
    End Sub

    Private Sub btnDeleteComponent_Click(sender As Object, e As EventArgs) Handles btnDeleteComponent.Click
        Dim currentRowView As DataRowView = TryCast(PP_RunItemsBindingSource.Current, DataRowView)
        If currentRowView Is Nothing Then
            MsgBox("Select a row in the grid first.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim runItemId As Integer = CInt(currentRowView("RunItemID"))
        Dim cpn As String = Convert.ToString(currentRowView("ComponentPartNumber"))

        If MsgBox("Delete component '" & cpn & "' (RunItemID " & runItemId & ")? This only works if no reel has been scanned against it yet.",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question) <> MsgBoxResult.Yes Then Return

        If mySig.DeletePpRunItemIfUnscanned(runItemId) Then
            Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
            MsgBox("Component deleted.", MsgBoxStyle.Information)
        Else
            MsgBox("Could not delete - this row already has Lot Number / IGA Receipt Number data scanned against it.", MsgBoxStyle.Exclamation)
        End If
    End Sub

    Private Sub saveData()

        If txtstencil.Text <> "" Then
            If Not verifystencil() Then Exit Sub
        End If
        If txtsqueegee.Text <> "" Then
            If Not verifysqueegee() Then Exit Sub
        End If

        Me.Validate()
        Me.PP_RunBindingSource.EndEdit()
        Me.PP_RunTableAdapter.Update(Me.DataSetPp.PP_Run)

        Me.PP_RunItemsBindingSource.EndEdit()
        Me.PP_RunItemsTableAdapter.Update(Me.DataSetPp.PP_RunItems)

    End Sub

    Private Sub FrmPpRun_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        saveData()
        mySig.CloseConnection()
        myBaan.CloseConnection()
        If ScannerComOpened = True Then myScanner.ClosePort()
    End Sub

    Private Sub FrmPpRun_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If currentUserName = "E11995" Or currentUserName = "E11996" Then
            txtScanStr.ShortcutsEnabled = True
            txtstencil.ShortcutsEnabled = True
            txtsqueegee.ShortcutsEnabled = True
        Else
            txtstencil.ShortcutsEnabled = False
            txtsqueegee.ShortcutsEnabled = False
        End If

        If currentUserDbRoles.Contains("Sig_StencilEngineer") Then
            txtstencil.ShortcutsEnabled = True
            txtsqueegee.ShortcutsEnabled = True
        End If

        If currentUserDbRoles.Contains("Sig_TraceabilityMover") Then
            btnMoveTraceability.Enabled = True
            btnDeleteTrace.Enabled = True
        ElseIf currentUserDbRoles.Contains("Sig_ApproveTraceability") Then
            Qltycheck.Visible = True
            TextBox1.Visible = True
            btnapprove.Visible = True
        Else
            btnDeleteTrace.Enabled = False
            btnMoveTraceability.Enabled = False
            Qltycheck.Visible = True

        End If

        ' Admin-only: unlock manual part-number correction/addition on the run items grid.
        ' Added in code (not the Designer) - see btnAddComponent below.
        If currentUserDbRoles.Contains("Sig_Admin") Then
            ComponentPartNumber.ReadOnly = False
            ReelChanged.ReadOnly = False
            SetNumber.ReadOnly = False
            ChangedSetNumber.ReadOnly = False
            FeederPosition.ReadOnly = False
            ComponentDescription.ReadOnly = False
            QtyPerBoard.ReadOnly = False
            NominalValue.ReadOnly = False
            MeasurementUnit.ReadOnly = False
            PercentageTolerance.ReadOnly = False
            IgaReceiptNumber.ReadOnly = False
            LotNumber.ReadOnly = False
            SupplierLotNumber.ReadOnly = False
            ManufacturerPartNo.ReadOnly = False
            ManufacturerDateCode.ReadOnly = False
            BodyMark.ReadOnly = False
            BalanceQty.ReadOnly = False
            ScannedByOperator.ReadOnly = False
            ScanDateTime.ReadOnly = False
            VerifiedBy.ReadOnly = False
            StorageLocation.ReadOnly = False

            btnAddComponent.Text = "Add CPN"
            btnAddComponent.Location = New Point(btnapprove.Right + 10, LinkLabelKitIssueRpt.Bottom + 10)
            btnAddComponent.Size = New Size(100, 23)
            btnAddComponent.Visible = True
            Me.Controls.Add(btnAddComponent)
            btnAddComponent.BringToFront()

            btnDeleteComponent.Text = "Delete CPN"
            btnDeleteComponent.Location = New Point(btnAddComponent.Right + 10, btnAddComponent.Top)
            btnDeleteComponent.Size = New Size(100, 23)
            btnDeleteComponent.Visible = True
            Me.Controls.Add(btnDeleteComponent)
            btnDeleteComponent.BringToFront()
        End If


        Me.PP_RunTableAdapter.Fill(Me.DataSetPp.PP_Run)

        cmbPrdList.SelectedIndex = -1
        mySig.OpenConnection()
        myBaan.OpenConnection()
        Me.KeyPreview = True 'enable key preview to handle CTRL-C and CTRL-V
        Me.chkScanPcbaSlNb.Checked = False
        Me.AutoScroll = True

        If RunIDTextBox.TextLength > 0 Then
            Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
            Me.PP_TraceabilityLinkTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLink, CInt(TraceabilityNumberTextBox.Text))
            updateNumberOfBoards()
            UpdateColorForCommonFeederSetUp()
        End If

        For Each col As DataGridViewColumn In PP_RunItemsDataGridView.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
            'If currentUserName = "E7991" Then
            '    If col.Name = "IgaReceiptNumber" Or col.Name = "LotNumber" Or col.Name = "SupplierLotNumber" Or col.Name = "ManufacturerPartNo" Or col.Name = "ManufacturerDateCode" Then
            '        col.ReadOnly = False
            '    End If
            'End If
        Next
        'For Each col As DataGridViewColumn In dgvNbBoards.Columns
        '    col.SortMode = DataGridViewColumnSortMode.NotSortable
        'Next
        For Each col As DataGridViewColumn In PP_TraceabilityLinkDataGridView.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        'If currentUserDbRoles.Contains("Sig_LodingVerifier") Then
        '    btnLoadingVerify.Enabled = True
        '    VarifyReelChange.Enabled = True
        'Else
        '    btnLoadingVerify.Enabled = False
        '    VarifyReelChange.Enabled = False
        'End If

        'Try
        '    myScanner.OpenPort("COM" & CStr(ScannerComPortNb))
        '    ScannerComOpened = True
        'Catch ex As Exception
        '    ScannerComOpened = False
        '    Logger.WriteException(ex.Message, "Error in opening Scanner COM port no. " & ScannerComPortNb)
        '    MsgBox("Error in opening Scanner COM Port No. " & ScannerComPortNb & ". Please check if any application is kept open which use scanner.")
        'End Try
        PanelVarifyReelChange.Visible = False
    End Sub

    Private Sub PP_RunBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles PP_RunBindingSource.CurrentChanged
        If RunIDTextBox.TextLength > 0 Then
            Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
            Me.PP_TraceabilityLinkTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLink, CInt(TraceabilityNumberTextBox.Text))
            chkScanPcbaSlNb.Checked = False
            chkScanPanelNb.Checked = False
            Application.DoEvents()
            updateNumberOfBoards()
            LabelLinkedQty.Text = PP_TraceabilityLinkDataGridView.RowCount - 1
            UpdateColorForCommonFeederSetUp()
            stsqreadnlu()

        End If
    End Sub

    Private Sub UpdateColorForCommonFeederSetUp()

        'For Each dataRow As DataGridViewRow In PP_RunItemsDataGridView.Rows

        '    Dim cpnCell As DataGridViewCell = dataRow.Cells("ComponentPartNumber")

        '    If mySig.IsCommonFeederSetupAvailable(Convert.ToString(cpnCell.Value), WorkOrderNumberMaskedTextBox.Text) Then
        '        cpnCell.Style.BackColor = system.Drawing.Color.SkyBlue
        '    End If
        'Next
    End Sub
    Private Sub CheckForReelQuantityAndUpdateForCommonFeederSetup(dataRow As DataGridViewRow, scannedQty As Integer)
        Dim cpn = Convert.ToString(dataRow.Cells("ComponentPartNumber").Value)
        If mySig.IsCommonFeederSetupAvailable(cpn, WorkOrderNumberMaskedTextBox.Text) Then

            Dim anothertraceabilityNumber = mySig.GetAnotherTraceabilityNumber(WorkOrderNumberMaskedTextBox.Text, TraceabilityNumberTextBox.Text)

            If Not anothertraceabilityNumber.IsNullOrWhiteSpace() Then

                Dim loadedQty = mySig.GetLoadedQtyForCommonFeederSetup(cpn, TraceabilityNumberTextBox.Text)

                Dim requiredQty = Convert.ToInt32(dataRow.Cells("QtyPerBoard").Value) * Convert.ToInt32(WorkOrderQtyTextBox.Text)

                Dim totalQty = loadedQty + scannedQty

                Dim balanceQty = totalQty - requiredQty

                Dim excessQty = Math.Truncate(balanceQty - (balanceQty * 3) / 100)

                If excessQty > 0 Then

                    Dim anotherCpnId = mySig.GetAnotherCpnAvailableForFillingDataForCommonFeederSetup(cpn, anothertraceabilityNumber)
                    If anotherCpnId <> 0 Then
                        mySig.UpdateComponentTraceabilityForCommonFeederSetup(anotherCpnId, dataRow.Cells("IgaReceiptNumber").Value, dataRow.Cells("LotNumber").Value, dataRow.Cells("SupplierLotNumber").Value,
                                                                              dataRow.Cells("ManufacturerPartNo").Value, dataRow.Cells("ManufacturerDateCode").Value, excessQty, excessQty)
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub btnNewRun_Click(sender As Object, e As EventArgs) Handles btnNewRun.Click
        If cmbPrdList.SelectedIndex = -1 Then
            MsgBox("Select a product and click 'New Run'", MsgBoxStyle.Information)
            cmbPrdList.Focus()
            Exit Sub
        End If

        'If mySig.isLastRunIgaNoNulls = False Then
        '    MsgBox("IGA numbers not updated for the last run", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'Check if traceability record is already created for this work order --------

        Dim topOrBot As String = ""
        If cmbPrdList.Text.Contains("TOP") Then topOrBot = "TOP"
        If cmbPrdList.Text.Contains("BOT") Then topOrBot = "BOT"
        Dim traceNb As Long = mySig.getTraceabilityNbForWorkOrderNb(txtPrdFilter.Text, topOrBot)
        If traceNb > 0 Then 'Traceability already created
            MsgBox("Traceability already created for this work order." & vbCrLf & "Traceability number: " & traceNb, MsgBoxStyle.Information)
            Exit Sub
        End If
        '--------------

        If MsgBox("Selected Product: " & cmbPrdList.Text & vbCrLf & vbCr & "Please confirm.",
                  MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then Exit Sub

        toggleControls(True)
        Dim newTraceNb As Long = CLng(getNewTraceabilityNb())
        Try
            mySig.appendPpNewRun(newTraceNb, cmbPrdList.Text, txtPrdFilter.Text)
        Catch ex As Exception
            MsgBox("Failed to create new run: " & ex.Message & vbCrLf & vbCrLf & "No traceability number was created. Please try again.", MsgBoxStyle.Critical)
            Logger.WriteEntry("btnNewRun_Click - appendPpNewRun failed for product '" & cmbPrdList.Text & "', WO '" & txtPrdFilter.Text & "': " & ex.Message)
            toggleControls(False)
            Exit Sub
        End Try

        'Append manual placement components and PCB
        Dim prdCode As String = mySig.getProductCodeForAWorkOrder(txtPrdFilter.Text)
        Dim priStagesCount As Long = mySig.getNumberOfPriStagesForAPrdCode(prdCode)

        'Products on PCB batch LINKING do NOT get the single PCB pseudo-feeder row. Their PCB rows
        'are created per date-code batch at linking time from each board's own 'PCB BAKING IN'
        'record. Creating this row as well would hand the blanket fan-out a PCB to attach to every
        'serial of the run - the collapsed-date-code bug the feature exists to remove.
        'Note this is the narrower LINK gate, not the plant-wide capture gate: a product can be
        'capturing its PCB batches long before its linking is switched over.
        'Keyed on the WORK ORDER, not just the product: a work order released before the gate's
        'effective date keeps the old behaviour end to end - pseudo-row here AND blanket linking
        'at FrmPpRunSerialNbLinkNew - so nothing already in flight changes shape halfway through.
        Dim pcbBatchTrace As Boolean = mySig.IsPcbBatchLinkEnabledForWo(prdCode, txtPrdFilter.Text)

        Select Case priStagesCount
            Case 1 'one sided PCBA
                If Not pcbBatchTrace Then mySig.appendPpOtherComp(newTraceNb, "PCB", prdCode)
                mySig.appendPpOtherComp(newTraceNb, "MT", prdCode)
                mySig.appendPpOtherComp(newTraceNb, "MB", prdCode)
            Case 2 '2 sided PCBA
                Dim firstPriStage As String = mySig.getFirstPriStageForAPrdCode(prdCode)
                If cmbPrdList.Text.Contains("TOP") Then
                    mySig.appendPpOtherComp(newTraceNb, "MT", prdCode)
                    If firstPriStage = "PRI TOP" And Not pcbBatchTrace Then
                        mySig.appendPpOtherComp(newTraceNb, "PCB", prdCode)
                    End If
                End If
                If cmbPrdList.Text.Contains("BOT") Then
                    mySig.appendPpOtherComp(newTraceNb, "MB", prdCode)
                    If firstPriStage = "PRI BOT" And Not pcbBatchTrace Then
                        mySig.appendPpOtherComp(newTraceNb, "PCB", prdCode)
                    End If
                End If
        End Select

        Me.PP_RunTableAdapter.Fill(Me.DataSetPp.PP_Run)
        Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))

        'Get storage location from BAAN for each part number to print in Kit Issue Report - 08/03/2017 -------------
        addMessage("Updating storage location. Please wait . . .")
        Application.DoEvents()
        Dim partNbPrefix As String = ""
        If Strings.Left(PcbaPartNumberTextBox.Text, 4) = "AE01" Then
            partNbPrefix = "AE01"
        Else
            partNbPrefix = Strings.Left(PcbaPartNumberTextBox.Text, 3)
        End If
        For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
            row.Cells("StorageLocation").Value = myBaan.getStorageLocationForPartNb(partNbPrefix & row.Cells("ComponentPartNumber").Value)
        Next
        saveData()
        addMessage("Completed")
        'End of get storage location -------------------

        MsgBox("New run details created for product '" & cmbPrdList.Text & "'", MsgBoxStyle.Information)
        toggleControls(False)
    End Sub

    Private Function getNewTraceabilityNb() As String
        Dim lastTraceNb As Long = mySig.getLastPpTraceNb()
        Dim cult = System.Globalization.CultureInfo.CurrentCulture
        Dim wk As Integer = cult.Calendar.GetWeekOfYear(Now(), Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday)
        Dim currentWeekCode As String = ""
        If wk = 1 And Month(Now) = 12 Then 'Some years will have first week starting in the last few days of previous year => ISO week
            currentWeekCode = Strings.Right(Year(Now) + 1, 2) & Strings.Right("0" & CStr(wk), 2)
        Else
            currentWeekCode = Strings.Right(Year(Now), 2) & Strings.Right("0" & CStr(wk), 2)
        End If

        Dim newTraceNb As String
        If lastTraceNb = 0 Then
            newTraceNb = currentWeekCode & "0001"
        Else
            If Strings.Left(lastTraceNb, 4) = currentWeekCode Then
                newTraceNb = currentWeekCode & Format(CLng(Strings.Right(lastTraceNb, 4)) + 1, "0000")
            Else
                newTraceNb = currentWeekCode & "0001"
            End If
        End If
        getNewTraceabilityNb = newTraceNb
    End Function

    '    Private Sub myScanner_ScanCompleted(ByVal ScannedStr As String) Handles myScanner.ScanCompleted
    '        If Me.PP_RunItemsDataGridView.InvokeRequired = True Then
    '            Dim d As New SetTextCallback(AddressOf myScanner_ScanCompleted)
    '            Me.Invoke(d, New Object() {ScannedStr})
    '        Else

    '            ScannedStr = UCase(ScannedStr.Replace(vbCr, "").Replace(vbLf, ""))
    '            Logger.WriteEntry("ScannedStr => " & ScannedStr)

    '            If chkScanPanelNb.Checked = True Then
    '                Dim panelNb As Long = CLng(ScannedStr.Replace("-T", "").Replace("-B", ""))
    '                Dim slNbsList As List(Of String) = mySig.getSerialNbsForAPanelNb(panelNb, fromserialnumber:=mySig.getFromSerialNumberForAWorkOrder(WorkOrderNumberMaskedTextBox.Text),
    'toserialnumber:=mySig.getToSerialNumberForAWorkOrderNumber(WorkOrderNumberMaskedTextBox.Text))
    '                For i = 0 To slNbsList.Count - 1
    '                    markTraceability(slNbsList(i))
    '                Next
    '            Else
    '                markTraceability(ScannedStr)
    '            End If

    '        End If
    '    End Sub

    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown

        If e.KeyCode = Keys.Enter Then
            If checkEntries() = False Then
                txtScanStr.Text = ""
                Exit Sub
            End If

            If txtScanStr.TextLength > 0 Then
                txtScanStr.Text = UCase(txtScanStr.Text)

                markTraceability(txtScanStr.Text)

                txtScanStr.Text = ""
            End If
        End If
    End Sub

    Private Sub markTraceability(ByVal ScannedStr As String)
        If Me.chkScanPcbaSlNb.Checked = True Or Me.chkScanPanelNb.Checked = True Then 'if the scanned string is a PCBA serial number or panel number ----------
            If mySig.getProductCodeForASerialNb(ScannedStr) <> Me.PcbaPartNumberTextBox.Text Then
                'myScanner.beepScanner()
                'MsgBox("This serial number does not belong to the selected PCBA part number", MsgBoxStyle.Information)
                addMessage("Serial no. " & ScannedStr & " does not belong to " & Me.PcbaPartNumberTextBox.Text)
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If
            Dim dgvLink As DataGridView = Me.PP_TraceabilityLinkDataGridView
            dgvLink.Focus()
            Dim linkedSerialNbsCount As Integer = dgvLink.RowCount - 1
            'If dgvNbBoards.RowCount = 0 Then
            '    'myScanner.beepScanner()
            '    'MsgBox("Traceability numbers not available for linking", MsgBoxStyle.Information)
            '    addMessage("Traceability numbers not available for linking")
            '    txtScanStr.Text = ""
            '    txtScanStr.Focus()
            '    Exit Sub
            'End If
            Dim setNb As Long = -1
            Dim sumOfNbBoards As Long = 0
            'For Each row As DataGridViewRow In dgvNbBoards.Rows
            '    sumOfNbBoards = sumOfNbBoards + CLng(row.Cells("colNbBoards").Value)
            '    If linkedSerialNbsCount < sumOfNbBoards Then
            '        setNb = CLng(row.Cells("colSetNb").Value)
            '        Exit For
            '    End If
            'Next
            If setNb = -1 Then
                'myScanner.beepScanner()
                'MsgBox("No more traceability set numbers are available for linking", MsgBoxStyle.Information)
                addMessage("No more traceability set numbers are available for linking")
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If

            'Check if the serial number is already linked
            For Each row As DataGridViewRow In PP_TraceabilityLinkDataGridView.Rows
                If Not row.IsNewRow Then
                    If row.Cells("PcbaSerialNumber").Value = ScannedStr Then
                        addMessage("Serial no. " & ScannedStr & " is already linked to this traceability number")
                        txtScanStr.Text = ""
                        txtScanStr.Focus()
                        Exit Sub
                    End If
                End If
            Next

            dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount)
            dgvLink("LinkDgvTraceabilityNumber", linkedSerialNbsCount).Value = Me.TraceabilityNumberTextBox.Text
            dgvLink("LinkDgvSetNumber", linkedSerialNbsCount).Value = setNb
            dgvLink("PcbaSerialNumber", linkedSerialNbsCount).Value = ScannedStr
            Me.PP_TraceabilityLinkBindingSource.EndEdit()
            dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", dgvLink.RowCount - 1)
            Me.PP_TraceabilityLinkTableAdapter.Update(Me.DataSetPp.PP_TraceabilityLink)
            LabelLinkedQty.Text = PP_TraceabilityLinkDataGridView.RowCount - 1

            'Update balance qty for unchanged reels
            For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
                If row.Cells("ReelChanged").Value <> True Then
                    row.Cells("BalanceQty").Value = row.Cells("BalanceQty").Value - row.Cells("QtyPerBoard").Value
                End If
            Next
            saveData()
            txtScanStr.Focus()
            Exit Sub
        End If '------------------- PCBA serial number scanning

        Dim dgv As DataGridView = Me.PP_RunItemsDataGridView
        Dim projectCode As String = Strings.Left(PcbaPartNumberTextBox.Text, 1)

        'Datamatrix scanning instead of individual bar code scanning -------------
        'Datamatrix format =>
        '   0               1                   2           3                   4                   5                 6
        'PartNUmber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManfacturerPartNumber ! Qty


        Dim dmStrArr() As String


        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)

        'If dmStrArr.Length < 5 Then
        '    MessageBox.Show("Scan Valid data Matrix", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        '    Exit Sub
        'End If

        If UBound(dmStrArr) = 6 Or UBound(dmStrArr) = 10 Then
            Dim partNbLocated As Boolean = False
            Dim scannedPartNb As String = trimProjectPrefix(dmStrArr(0))
            'Dim scannedPartNb As String = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 3) 'Remove first 3 characters project prefix in BAAN part number
            'If Strings.Left(dmStrArr(0), 4) = "AE01" Then 'Remove first 4 characters project prefix for specific projects
            '    scannedPartNb = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 4)
            'End If


            Dim CPNCOunt As Integer
            Dim Datecounts As Integer

            Dim datecode = mySig.GetDateCodeForCPNMPN(dmStrArr(0), dmStrArr(5))
            CPNCOunt = mySig.GetMPNBlockDetails(dmStrArr(0), dmStrArr(5))
            Datecounts = mySig.GetMPNandDateCodeBlockDetails(dmStrArr(0), dmStrArr(5), dmStrArr(4))

            If txtBinCode.Text <> "" Then
                If scannedPartNb.ToLower.Contains("AD4AS300582".ToLower) OrElse scannedPartNb.ToLower.Contains("AD4AS300576".ToLower) Then
                    If Not scannedPartNb.ToLower.Contains(txtBinCode.Text.ToLower) Then
                        MsgBox(scannedPartNb & " Is not Having Same Bin Code")
                        Exit Sub
                    End If
                End If
            End If

            If Datecounts > 0 Then

                MsgBox(dmStrArr(5) & "MPN and DateCode " & dmStrArr(4) & " is blocked by Engineering")
                Exit Sub

            ElseIf CPNCOunt > 0 Then
                ' MsgBox(dmStrArr(5) & "MPN is blocked by Engineering")
                MsgBox(dmStrArr(5) & " MPN is blocked by Engineering " & mySig.GetMPNBlockReferenceDetails(dmStrArr(0), dmStrArr(5)))

                Exit Sub
            End If

            If (PcbaPartNumberTextBox.Text.Contains("ASOC170012000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170002000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170003000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170004000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170005000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170008000") Or
            PcbaPartNumberTextBox.Text.Contains("ASOC170009000") Or
            PcbaPartNumberTextBox.Text.Contains("ASOC170010000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170011000")) Then
                Dim checkBincode = mySig.GetFirstScanedBinCodeforaTraceability(dmStrArr(0), RunIDTextBox.Text)
                If checkBincode IsNot DBNull.Value AndAlso checkBincode IsNot Nothing Then
                    If checkBincode <> dmStrArr(5) Then
                        MsgBox("Scanned Bin Code do not match")
                        Exit Sub
                    End If
                End If
            End If


            If Not (dmStrArr(4).Length = 4 And (IsNumeric(dmStrArr(4)) Or dmStrArr(4).ToUpper() = "CAPD" Or dmStrArr(4).ToUpper() = "MECH") Or dmStrArr(4).Length = 6) Then
                MsgBox("Date Code is not valid")
                Return
            End If
            If Not (Strings.Left(dmStrArr(3), 1) = "R" Or Strings.Left(dmStrArr(3), 3) = "EST") Then
                MsgBox("GRN Number is not valid")
                Exit Sub
            End If

            If PcbaPartNumberTextBox.Text.StartsWith("R01") Then
                If (dmStrArr(3) = "" Or dmStrArr(4) = "" Or dmStrArr(5) = "" Or dmStrArr(2) = "") Then
                    MsgBox("Required Details Is Not Enough To Proceed Please Scan The Proper Data Matrix")
                    Exit Sub
                End If
            End If
            Dim flag As Integer = 0

            For Each row As DataGridViewRow In dgv.Rows
                If (UCase(row.Cells("ComponentPartNumber").Value) = scannedPartNb) And (row.Cells("ReelChanged").Value <> True) Then
                    partNbLocated = True
                    dgv.CurrentCell = dgv("ComponentPartNumber", row.Index)

#Region "MSL Tracking"
                    Dim BaanMSLComponent As DataTable = New DataTable()
                    Dim ScannedPart = dmStrArr(0)
                    Dim MPN = Trim(dmStrArr(5)).ToUpper()
                    Dim QtyperBoard1 = row.Cells("QtyPerBoard").Value
                    Dim SetNo1 = row.Cells("SetNumber").Value
                    Dim MSLRatings
                    BaanMSLComponent = myBaan.GetMSLComponents(ScannedPart.ToString())
                    If BaanMSLComponent.Rows.Count > 0 Then
                        Dim BaanMSLRating As DataTable = New DataTable()
                        BaanMSLRating = myBaan.GetMSLRatings(ScannedPart.ToString(), MPN.ToString())
                        If BaanMSLRating.Rows.Count > 0 Then
                            Try
                                MSLRatings = BaanMSLRating.Rows(0)("MSLRatings").ToString()
                                If MSLRatings <> "" Then
                                    ''Dim shelfLifePeriod = MSLRatings
                                    Dim MSLDuratuion As String

                                    If Not MSLRatings = "1" Then

                                        Select Case MSLRatings
                                            Case "1"
                                                MSLDuratuion = "3650"
                                            Case "2" 'months
                                                MSLDuratuion = "365"
                                            Case "2A" 'years
                                                MSLDuratuion = "28"
                                            Case "3" 'not applicable
                                                MSLDuratuion = "7"
                                            Case "4" 'years
                                                MSLDuratuion = "3"
                                            Case "5" 'not applicable
                                                MSLDuratuion = "2"
                                            Case "6" 'not applicable
                                                MSLDuratuion = "Must Bake"
                                            Case Else
                                                MSLDuratuion = "1"
                                        End Select
                                        MsgBox("The component '" & ScannedPart & "' is a MSL component, which is having the MSL Rating '" & MSLRatings & "' . To proceed with MSL Component TrackinG, Please enter the Opening time and Closing time.")
                                        Dim obj As New FrmPpRunMSLComponent
                                        obj.PartNb = ScannedPart
                                        obj.Shelflife = MSLRatings
                                        obj.TreaceabilityNb = TraceabilityNumberTextBox.Text
                                        obj.WorkOrder = WorkOrderNumberMaskedTextBox.Text
                                        obj.MSLDuration = MSLDuratuion
                                        obj.MSLQtyPerBoard = QtyperBoard1
                                        obj.WorkOrderQty = WorkOrderQtyTextBox.Text
                                        obj.SetNum = SetNo1
                                        Dim MSL As DataTable = New DataTable()
                                        MSL = mySig.GetMSL(dmStrArr(0).ToString(), TraceabilityNumberTextBox.Text.ToString(), SetNo1.ToString())
                                        If MSL.Rows.Count = 0 Then
                                            obj.Show()
                                            MsgBox("Please sacn the part number in MSL Tracking", MsgBoxStyle.Information)
                                            Exit Sub
                                        End If
                                    End If
                                Else
                                    MsgBox("MSL Rating is not defined in the LN, For scanned MPN '" & MPN & "'")
                                    Exit Sub
                                End If
                            Catch ex As Exception
                                MsgBox("MSL Rating is not defined in the LN, For scanned MPN '" & MPN & "'")
                                Exit Sub
                            End Try
                        Else
                            MsgBox("The scanned MPN '" & MPN & "' is not available in LN for MSL Component '" & ScannedPart & "'")
                            Exit Sub
                        End If
                    End If
#End Region
                    'Shelf life validation 03/03/2017 --------
                    'If projectCode = "T" Or projectCode = "R" Then
                    If Not dmStrArr(4).ToUpper = "CAPD" Then 'Shelf life not applicable for customer approved products (concession note no. ) - 30/05/2017
                        Dim LotExpirey As DataTable
                        Dim partNb As String = dmStrArr(0)
                        Dim mfrDc As String = dmStrArr(4)
                        Dim Lot As String = dmStrArr(2)
                        LotExpirey = myBaan.GetLotExpirey(partNb, Lot)
                        If LotExpirey.Rows.Count > 0 Then
                            'Dim cert = LotExpirey.Rows(0)("t_cert")
                            'If Not cert = "CAPD" Then
                            Dim shelfLifeDays As Double = myBaan.getShelfLifeDays(partNb)
                            Logger.WriteEntry("Shelf life days for part number '" & partNb & "': " & shelfLifeDays)
                            If shelfLifeDays = -999 Then
                                Logger.WriteEntry("Shelf life data not found in LN for part number '" & partNb & "'")
                                MsgBox("Shelf life data not found in LN for part number '" & partNb & "'", MsgBoxStyle.Information)
                                Exit Sub
                            Else
                                If shelfLifeDays = -888 Then
                                    Logger.WriteEntry("Shelf life defined in LN as 'Not Applicable' for part number '" & partNb & "'")
                                    MsgBox("Shelf life defined in LN as 'Not Applicable' for part number '" & partNb & "'", MsgBoxStyle.Information)
                                    Exit Sub
                                Else 'shelf life applicable
                                    LotExpirey = myBaan.GetLotExpirey(partNb, Lot)
                                    Dim shelfLifeExpiryDate As Date = Now
                                    If LotExpirey.Rows.Count > 0 Then
                                        shelfLifeExpiryDate = LotExpirey.Rows(0)("LotDate")
                                        If shelfLifeExpiryDate = "1970-01-01 00:00:00.000" Then
                                            MsgBox("The scanned LOT: " & Lot & " Expirey Date is not available for this part in LN")
                                            Exit Sub
                                        End If
                                    Else
                                        MsgBox("The scanned LOT: " & Lot & " number is not available in LN", MsgBoxStyle.Information)
                                        Logger.WriteEntry("The scanned LOT:" & Lot & " number is not available for this part in LN ")
                                        Exit Sub
                                    End If

                                    If Now > shelfLifeExpiryDate Then
                                        Logger.WriteEntry("Part Number: " & partNb & "| LOT: " & Lot & " | EXpirey Date :" & shelfLifeExpiryDate & "")
                                        ''MsgBox("The scanned LOT: " & Lot & " is Expired for this part", MsgBoxStyle.Information)
                                        flag = 1
                                        GoTo ABC
                                        Exit Sub
                                    End If

                                    'Dim mfrDate As Date = CDate("20" & Strings.Left(mfrDc, 2) & "-01-01").AddDays(CInt(Strings.Right(mfrDc, 2)) * 7)
                                    'Dim shelfLifeExpiryDate As Date = mfrDate.AddDays(shelfLifeDays)
                                    'Logger.WriteEntry("Manufacturer date code: " & mfrDc & " | Manufacturing Date: " & mfrDate & " | Shelf Life Days: " & shelfLifeDays & " | Shelf Life Expiry Date: " & shelfLifeExpiryDate)
                                    '                                    If Now > shelfLifeExpiryDate Then
                                    '                                        Logger.WriteEntry("Shelf life expired for this part. Checking Sigma component master for extended expiry date . . .")

ABC:
                                    If flag = 1 Then
                                        Dim extendedExpiryDate As Date = mySig.getShelfLifeConcessionExpiryDate(partNb, mfrDc)
                                        If extendedExpiryDate = Nothing Then
                                            Logger.WriteEntry("Extended expiry date not defined in Sigma for this part. Shelf life expired")
                                            flag = 1
                                            GoTo ED
                                            Logger.WriteEntry("Skipping My GOTO PartNo=" + partNb + "")
                                            MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                            Exit Sub
                                        Else
                                            Logger.WriteEntry("Extended expiry date in Sigma: " & Format(extendedExpiryDate, "dd-MMM-yyyy"))
                                            If Now > extendedExpiryDate Then
                                                Logger.WriteEntry("Extended shelf life expired for this part")
                                                flag = 1
                                                GoTo ED
                                                Logger.WriteEntry("Skipping My GOTO PartNo=" + partNb + "")
                                                MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                                Exit Sub
                                            End If
                                        End If
                                    End If 'N01 Validation to check the extended expiry date is valid or not 
ED:
                                    If flag = 1 Then
                                        Dim ExtendedDate As DataTable = New DataTable()
                                        ExtendedDate = mySig.eSig_ExtendedExpiryDateValidation(partNb, PcbaPartNumberTextBox.Text.Trim(), dmStrArr(4))
                                        Logger.WriteEntry("Flag=1 Before Execute Query PartNo=" + partNb.ToString() + " PcbaPartNo =" + PcbaPartNumberTextBox.Text.Trim() + " DateCode=" + dmStrArr(4) + " ")
                                        If ExtendedDate.Rows.Count > 0 Then
                                            Logger.WriteEntry("ExtendedDate count is greater then 0 but not entering if condition")
                                            For Each Erow In ExtendedDate.Rows
                                                If Not Erow("ConcessionExpiryDate") >= Now Then
                                                    Logger.WriteEntry("Extended shelf life expired for this part....Exteded Date=" + Erow("ConcessionExpiryDate").ToString() + " is less then Today Date=" + Now.ToString() + "")
                                                    MsgBox("Extended Date Code expired for this part", MsgBoxStyle.Information)
                                                    Exit Sub
                                                End If
                                            Next
                                        Else
                                            Logger.WriteEntry("Extended shelf life expired for this part")
                                            Logger.WriteEntry("Flag=1 No extended date is declared for this part no")
                                            MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                            Exit Sub
                                        End If
                                    End If
                                    'N01 Validation Ends Here 
                                    'End If
                                    'End If
                                End If
                            End If
                        Else
                            MsgBox("The scanned LOT: " & Lot & " number is not available in LN", MsgBoxStyle.Information)
                            Logger.WriteEntry("The scanned LOT:" & Lot & " number is not available for this part in LN ")
                            Exit Sub
                        End If
                    End If
                    '  End If
                    'End of shelf life validation --------


                    Dim igaNb As String = TryCast(row.Cells("IgaReceiptNumber").Value, String)
                    If igaNb Is Nothing Then igaNb = ""
                    If igaNb = "" Then

                        'If projectCode = "T" Then

                        '    Dim dateCodeCount = ValiadteDateCodesRepetition(scannedPartNb, dmStrArr(4))

                        '    If Not dateCodeCount = 1 Then
                        '        MsgBox($"You can't use more than {dateCodeCount} different datecodes in same build")
                        '        Return
                        '    End If
                        'End If

                        If Not dmStrArr(5).IsNullOrWhiteSpace() Then
                            Dim bodyMark = myBaan.GetBodyMark(dmStrArr(5), dmStrArr(0)).Trim()

                            If Not bodyMark.IsNullOrWhiteSpace() Then
                                row.Cells("BodyMark").Value = bodyMark
                            End If
                        End If


                        'Get Component Baking Data

                        'If mySig.IsComponentBaked(WorkOrderNumberMaskedTextBox.Text,) Then

                        'End If

                        row.Cells("LotNumber").Value = dmStrArr(2)
                        row.Cells("IgaReceiptNumber").Value = dmStrArr(3)
                        row.Cells("SupplierLotNumber").Value = dmStrArr(1)
                        row.Cells("ManufacturerPartNo").Value = dmStrArr(5)
                        row.Cells("ManufacturerDateCode").Value = dmStrArr(4)
                        row.Cells("ScannedByOperator").Value = currentUserName
                        row.Cells("ScanDateTime").Value = Now
                        dgv.CurrentCell = dgv("LoadedQty", dgv.CurrentRow.Index)

                    Else
                        dgv.CurrentRow.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray
                        MsgBox("Traceability already created for this part number", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                End If
            Next
            If partNbLocated = False Then
                MsgBox("Component part number " & scannedPartNb & " not found", MsgBoxStyle.Information)
                Exit Sub
            End If
            Me.PP_RunItemsBindingSource.EndEdit()
            Me.PP_RunItemsTableAdapter.Update(Me.DataSetPp.PP_RunItems)
            Exit Sub
        End If 'End of datamatrix scanning -------------------

        If dgv.CurrentCell.OwningColumn.Name = "ComponentPartNumber" Then 'Individual bar code scanning -------------------
            Dim partNbLocated As Boolean = False
            Dim scannedPartNumber As String = trimProjectPrefix(ScannedStr)
            'Dim scannedPartNumber As String = Strings.Right(ScannedStr, ScannedStr.Length - 3) 'Remove first 3 characters project prefix
            'If Strings.Left(ScannedStr, 4) = "AE01" Then 'Remove first 4 characters project prefix for specific projects
            '    scannedPartNumber = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 4)
            'End If
            For Each row As DataGridViewRow In dgv.Rows
                If (UCase(row.Cells("ComponentPartNumber").Value) = scannedPartNumber) And (row.Cells("ReelChanged").Value <> True) Then
                    partNbLocated = True
                    dgv.CurrentCell = dgv("IgaReceiptNumber", row.Index)
                End If
            Next
            If partNbLocated = False Then
                MsgBox("Component part number " & scannedPartNumber & " not found", MsgBoxStyle.Information)
                Exit Sub
            End If

        ElseIf (dgv.CurrentCell.OwningColumn.Name = "IgaReceiptNumber") And ((Strings.Left(ScannedStr, 1) = "R") Or (Strings.Left(ScannedStr, 3) = "EST")) Then
            If projectCode = "T" Or projectCode = "R" Then
                'Do not update GRN number for D&A projects. Should be scanned only through datamatrix to validate shelf life
            Else
                dgv.CurrentRow.Cells("IgaReceiptNumber").Value = ScannedStr
                dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
                dgv.CurrentRow.Cells("ScanDateTime").Value = Now
                dgv.CurrentCell = dgv("LotNumber", dgv.CurrentRow.Index)
            End If

        ElseIf (dgv.CurrentCell.OwningColumn.Name = "LotNumber") And (Strings.Left(ScannedStr, 1) = "P") Then
            dgv.CurrentRow.Cells("LotNumber").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("SupplierLotNumber", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "SupplierLotNumber" Then
            dgv.CurrentRow.Cells("SupplierLotNumber").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("ManufacturerPartNo", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "ManufacturerPartNo" Then
            dgv.CurrentRow.Cells("ManufacturerPartNo").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("ManufacturerDateCode", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "ManufacturerDateCode" Then
            If projectCode = "T" Or projectCode = "R" Then
                'Do not update manufacturer date code for D&A projects. Should be scanned only through datamatrix to validate shelf life
            Else
                If Not (ScannedStr.Length = 4 And
                            (IsNumeric(ScannedStr) Or ScannedStr.ToUpper() = "CAPD")) Then

                    MsgBox("Date Code is not valid")
                    Return
                End If

                dgv.CurrentRow.Cells("ManufacturerDateCode").Value = ScannedStr
                dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
                dgv.CurrentRow.Cells("ScanDateTime").Value = Now
                dgv.CurrentCell = dgv("LoadedQty", dgv.CurrentRow.Index)

                'End If
            End If

        ElseIf (dgv.CurrentCell.OwningColumn.Name = "LoadedQty") And (IsNumeric(ScannedStr)) Then
            Dim verifiedby = String.Empty

            If Not Object.Equals(dgv.CurrentRow.Cells("VerifiedBy").Value, DBNull.Value) Then
                verifiedby = Convert.ToString(dgv.CurrentRow.Cells("VerifiedBy").Value)
            End If

            If verifiedby.IsNullOrWhiteSpace() Then
                dgv.CurrentRow.Cells("LoadedQty").Value = CInt(ScannedStr)
                dgv.CurrentRow.Cells("BalanceQty").Value = CInt(ScannedStr)
                dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
                dgv.CurrentRow.Cells("ScanDateTime").Value = Now
                dgv.CurrentCell = dgv("ComponentPartNumber", dgv.CurrentRow.Index)

                CheckForReelQuantityAndUpdateForCommonFeederSetup(dgv.CurrentRow, Convert.ToInt32(ScannedStr))
            End If

        End If 'End of individual bar code scanning -------------------

        Me.PP_RunItemsBindingSource.EndEdit()
        Me.PP_RunItemsTableAdapter.Update(Me.DataSetPp.PP_RunItems)
        updateNumberOfBoards()
    End Sub

    Private Function ValiadteDateCodesRepetition(componentPartNumber As String, dateCode As String) As Integer
        Dim dateCodes As New List(Of String)
        dateCodes.Add(dateCode)

        For Each dataRow As DataGridViewRow In PP_RunItemsDataGridView.Rows
            If dataRow.Cells("ComponentPartNumber").Value = componentPartNumber Then
                Dim tempDateCode = Convert.ToString(dataRow.Cells("ManufacturerDateCode").Value)
                If Not String.IsNullOrEmpty(tempDateCode) Then
                    If Not dateCodes.Contains(tempDateCode) Then
                        dateCodes.Add(tempDateCode)
                    End If
                End If
            End If
        Next

        If PcbaPartNumberTextBox.Text.StartsWith("T05") Then
            If dateCodes.Count <= 2 Then
                Return 1
            Else
                Return 2
            End If
        Else
            If dateCodes.Count <= 3 Then
                Return 1
            Else
                Return 3
            End If
        End If

    End Function

    Private Sub toggleControls(ByVal disable As Boolean)
        If disable = True Then
            cmbPrdList.Enabled = False
            btnNewRun.Enabled = False
        Else
            cmbPrdList.Enabled = True
            btnNewRun.Enabled = True
        End If
    End Sub

    Private Sub FrmPpRun_MouseWheel(sender As Object, e As MouseEventArgs) Handles MyBase.MouseWheel
        If e.Delta > 0 Then
            Me.PP_RunBindingSource.MovePrevious()
        Else
            Me.PP_RunBindingSource.MoveNext()
        End If
    End Sub

    Private Sub PP_RunItemsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles PP_RunItemsDataGridView.CellEnter
        If PP_RunItemsDataGridView.CurrentCell.OwningColumn.Name = "SelectForReelChange" Then
            If PP_RunItemsDataGridView.CurrentRow.Cells("ReelChanged").Value = True Then
                PP_RunItemsDataGridView.CurrentCell.ReadOnly = True
            Else
                PP_RunItemsDataGridView.CurrentCell.ReadOnly = False
            End If
        End If

        'If PP_RunItemsDataGridView.CurrentCell.OwningColumn.Name = "LoadedQty" Then 'Control to block changing loaded qty after completion of loading verification or reel change - 01/02/2017
        '    Dim makeReadOnly As Boolean = False

        '    If Not isNull(PP_RunItemsDataGridView.CurrentRow.Cells("VerifiedBy").Value) Then
        '        makeReadOnly = True
        '    End If

        '    Dim lastSetNb As Integer = CInt(PP_RunItemsDataGridView("SetNumber", PP_RunItemsDataGridView.RowCount - 1).Value)

        '    If CInt(PP_RunItemsDataGridView.CurrentRow.Cells("SetNumber").Value) < lastSetNb Then
        '        makeReadOnly = True
        '    End If

        '    If makeReadOnly = True Then
        '        PP_RunItemsDataGridView.CurrentCell.ReadOnly = True
        '    Else
        '        PP_RunItemsDataGridView.CurrentCell.ReadOnly = False
        '    End If
        'End If

    End Sub

    Private Sub PP_RunItemsDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles PP_RunItemsDataGridView.KeyDown
        If PP_RunItemsDataGridView.Focused = False Then Exit Sub

        If e.KeyCode = Keys.F3 Then
            Dim dgv As DataGridView = Me.PP_RunItemsDataGridView
            If dgv.CurrentCell.OwningColumn.Name = "VerifiedBy" Then
                dgv.CurrentCell.Value = currentUserName
                If dgv.CurrentRow.Index = dgv.RowCount - 1 Then 'if this is a last row
                    dgv.CurrentCell = dgv("VerifiedBy", dgv.CurrentRow.Index - 1) 'select previous row
                Else
                    dgv.CurrentCell = dgv("VerifiedBy", dgv.CurrentRow.Index + 1) 'select next row
                End If
                Me.PP_RunItemsBindingSource.EndEdit()
                Me.PP_RunItemsTableAdapter.Update(Me.DataSetPp.PP_RunItems)
            End If
        End If

        'Copy paste option disabled because completed traceability data changed by users - 07/04/2017
        'If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
        '    Dim cli As String = ""
        '    Dim dgv As DataGridView = Me.PP_RunItemsDataGridView
        '    cli = My.Computer.Clipboard.GetText 'get the clip board contents
        '    Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters
        '    Dim CellsArray As String() = LinesArray(0).Split(vbTab) 'only one line of traceability detail can be copied from another traceability number

        '    If CellsArray(5) <> dgv.CurrentRow.Cells("ComponentPartNumber").Value Then 'Copied PN is not same as pasted PN
        '        MsgBox("Copied part number " & CellsArray(1) & " cannot be pasted to a different part number", MsgBoxStyle.Information)
        '        Exit Sub
        '    End If
        '    dgv.CurrentRow.Cells("IgaReceiptNumber").Value = CellsArray(11)
        '    dgv.CurrentRow.Cells("LotNumber").Value = CellsArray(12)
        '    dgv.CurrentRow.Cells("SupplierLotNumber").Value = CellsArray(13)
        '    dgv.CurrentRow.Cells("ManufacturerPartNo").Value = CellsArray(14)
        '    dgv.CurrentRow.Cells("ManufacturerDateCode").Value = CellsArray(15)
        '    dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
        '    dgv.CurrentRow.Cells("ScanDateTime").Value = Now
        '    Me.PP_RunItemsBindingSource.EndEdit()
        '    Me.PP_RunItemsTableAdapter.Update(Me.DataSetPp.PP_RunItems)
        'End If

    End Sub

    Private Sub PP_RunItemsDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles PP_RunItemsDataGridView.CellEndEdit
        Dim dgv As DataGridView = Me.PP_RunItemsDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "SelectForReelChange" Then Exit Sub
        ' Sig_Admin enters corrections on behalf of the actual line operator - do not overwrite
        ' whatever Operator/ScanDateTime they've typed in with the admin's own login/Now.
        If Not currentUserDbRoles.Contains("Sig_Admin") Then
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
        End If
        If dgv.CurrentCell.OwningColumn.Name = "LoadedQty" Then
            dgv.CurrentRow.Cells("BalanceQty").Value = dgv.CurrentRow.Cells("LoadedQty").Value
        End If
        saveData()
        updateNumberOfBoards()
    End Sub

    Private Sub btnChangeReels_Click(sender As Object, e As EventArgs) Handles btnChangeReels.Click
        saveData()
        Dim selectedReelChanges As String = ""


        For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
            If row.Cells("SelectForReelChange").Value = True And row.Cells("ReelChanged").Value = False Then
                selectedReelChanges = selectedReelChanges & "Feeder: " & row.Cells("FeederPosition").Value & "    " & "Part No. " & row.Cells("ComponentPartNumber").Value & vbCrLf
            End If
        Next


        If selectedReelChanges.Length = 0 Then
            MsgBox("No selection made", MsgBoxStyle.Information)
        Else
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' If Me.WorkOrderNumberMaskedTextBox.Text = "EPB230954-01" Then

            ' EVERY ticked reel must be exhausted, judged per FEEDER on its own balance. The old check
            ' (eSig_AllowReelChangeOver) looked only at the last ticked part number, and only at that
            ' part's newest row - so with one part on two feeders (A1, A2) an exhausted A2 let A1 be
            ' changed with balance still on it. The ticks were saved by saveData() above, so the
            ' check reads them from the DB with the live balance the link trigger maintains.
            ' A failed check blocks: a reel change can wait, a wrong one corrupts traceability.
            Dim notExhausted As DataTable = mySig.GetSelectedReelsNotExhausted(CLng(Me.RunIDTextBox.Text))
            Dim blockText As String = ""
            If notExhausted Is Nothing Then
                blockText = "Could not verify the reel balance. No reel was changed - please try again."
            ElseIf notExhausted.Rows.Count > 0 Then
                Dim lines As New System.Text.StringBuilder()
                For Each r As DataRow In notExhausted.Rows
                    lines.AppendLine("Feeder: " & Convert.ToString(r("FeederPosition")) &
                                     "    Part No. " & Convert.ToString(r("ComponentPartNumber")) &
                                     "    Balance " & Convert.ToString(r("BalanceQty")) &
                                     " (needs " & Convert.ToString(r("QtyPerBoard")) & " per board)")
                Next
                blockText = "The previous reel is not yet exhausted - balance quantity is still available in traceability:" &
                            vbCrLf & vbCrLf & lines.ToString() & vbCrLf &
                            "No reel was changed. To prepare the next reel early, use Advance Reel Change - " &
                            "it is swapped in automatically when this reel runs out."
            End If

            If blockText <> "" Then
                'You Cannot change reel until previous reel is exhausted
                MessageBox.Show(blockText, "Reel change not allowed", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
                    If row.Cells("SelectForReelChange").Value = True And row.Cells("ReelChanged").Value = False Then
                        row.Cells("SelectForReelChange").Value = False
                    End If
                Next
                ' The ticks were already saved by saveData() at the top of this handler. Save the
                ' cleared state too, or a stale SelectForReelChange = 1 stays in the DB for the next
                ' reel-change / advance-reel-change call to act on.
                saveData()

                Exit Sub

                'End If
            End If

            If MsgBox("Are you sure you want to change the below listed reels?" & vbCrLf & vbCrLf & selectedReelChanges,
                      MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
                'Disabled because reel change is being done without linking PCBA serial numbers, which leads to loaded qty becoming 0
                'For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows 'Modify loaded qty based on balance qty to apply component thrown off or reel qty mis-match cases
                '    If row.Cells("SelectForReelChange").Value = True And row.Cells("ReelChanged").Value = False Then
                '        row.Cells("LoadedQty").Value = row.Cells("LoadedQty").Value - row.Cells("BalanceQty").Value
                '        row.Cells("BalanceQty").Value = 0
                '    End If
                'Next

                saveData()
                updateNumberOfBoards()
                mySig.appendPpReelChange(CLng(Me.RunIDTextBox.Text))
                Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
                updateNumberOfBoards()


            Else 'clear selection
                For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
                    If row.Cells("SelectForReelChange").Value = True And row.Cells("ReelChanged").Value = False Then
                        row.Cells("SelectForReelChange").Value = False
                    End If
                Next
            End If


        End If
    End Sub

    Private Sub updateNumberOfBoards()
        'Dim isLoadedQtyUpdated As Boolean = True
        'For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
        '    If isNull(row.Cells("LoadedQty").Value) Then
        '        isLoadedQtyUpdated = False
        '        Exit For
        '    End If
        'Next
        'If isLoadedQtyUpdated = True Then
        '    dgvNbBoards.Rows.Clear()
        '    Dim setNbDic As New Dictionary(Of Long, Long)
        '    setNbDic.Clear()
        '    For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
        '        Dim setNb As Long = CLng(row.Cells("SetNumber").Value)
        '        If Not setNbDic.ContainsKey(setNb) Then
        '            setNbDic.Add(setNb, setNb)
        '        End If
        '    Next
        '    Dim sumOfNbOfBoardsLinkableToPreviousSetNb As Long = 0
        '    Dim runId As Long = CLng(Me.RunIDTextBox.Text)

        '    mySig.Stager_PP_RunItems_Delete(runId)
        '    mySig.Stager_PP_RunItems_Append(runId)

        '    For Each kvp As KeyValuePair(Of Long, Long) In setNbDic
        '        dgvNbBoards.Rows.Add()
        '        dgvNbBoards("colSetNb", dgvNbBoards.RowCount - 1).Value = kvp.Key
        '        Dim possibleNbBoards As Long = mySig.getPossibleNbBoardsForRunIdAndSetNb(runId, kvp.Key, sumOfNbOfBoardsLinkableToPreviousSetNb)
        '        dgvNbBoards("colNbBoards", dgvNbBoards.RowCount - 1).Value = possibleNbBoards
        '        'sumOfNbOfBoardsLinkableToPreviousSetNb = sumOfNbOfBoardsLinkableToPreviousSetNb + possibleNbBoards
        '        sumOfNbOfBoardsLinkableToPreviousSetNb = possibleNbBoards
        '    Next

        '    mySig.Stager_PP_RunItems_Delete(runId)
        '    'Else
        '    '    addMessage("Loaded quantity not updated for all components")
        'End If

    End Sub

    Private Sub chkScanPcbaSlNb_CheckedChanged(sender As Object, e As EventArgs) Handles chkScanPcbaSlNb.CheckedChanged
        updateNumberOfBoards()
        chkScanPanelNb.CheckState = CheckState.Unchecked
    End Sub

    Private Sub LinkLabelPreviewLoadingList_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelPreviewLoadingList.LinkClicked
        If checkTraceabilityCompletion() = False Then
            MsgBox("Traceability details not captured for all components", MsgBoxStyle.Information)
            Exit Sub
        End If

        saveData()

        If PcbPartNumberTextBox.Text.Contains("R01") Then
            mailer.LoadingListAlert(RunIDTextBox.Text, TraceabilityNumberTextBox.Text, PcbPartNumberTextBox.Text, WorkOrderNumberMaskedTextBox.Text)
        End If


        Dim RptPathStr As String
        RptPathStr = "http://ctmdb/reports/report/EMS/Production/SMT%20Loading%20List?RunID=" & RunIDTextBox.Text & ""
        System.Diagnostics.Process.Start(RptPathStr)

    End Sub

    Private Sub LinkLabelKitIssueRpt_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelKitIssueRpt.LinkClicked
        If checkEntries() = False Then Exit Sub
        saveData()
        Dim RptPathStr As String
        RptPathStr = "http://centumts2012/ReportServer/Pages/ReportViewer.aspx?/EMS/Kit+Issue+Report&RunID=" & RunIDTextBox.Text & "&rs:ParameterLanguage="
        System.Diagnostics.Process.Start(RptPathStr)
    End Sub


    Private Sub LinkLabelTraceabilityReport_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelTraceabilityReport.LinkClicked
        Dim RptPathStr As String
        RptPathStr = "http://centumts2012/ReportServer/Pages/ReportViewer.aspx?/EMS/SMT+Traceability&RunID=" & RunIDTextBox.Text & "&rs:ParameterLanguage="
        System.Diagnostics.Process.Start(RptPathStr)
    End Sub

    Private Function checkEntries() As Boolean
        checkEntries = True
        If WorkOrderNumberMaskedTextBox.MaskCompleted = False Then
            MsgBox("Enter the work order number", MsgBoxStyle.Information)
            checkEntries = False
            Exit Function
        End If
        If WorkOrderQtyTextBox.Text.Trim.Length = 0 Then
            MsgBox("Enter work order quantity", MsgBoxStyle.Information)
            checkEntries = False
            Exit Function
        End If
        If SmtLineTextBox.Text.Trim.Length = 0 Then
            MsgBox("Enter SMT Line", MsgBoxStyle.Information)
            checkEntries = False
            Exit Function
        End If
    End Function

    Private Function checkTraceabilityCompletion() As Boolean
        If PP_RunItemsDataGridView.Rows.Count = 0 Then
            checkTraceabilityCompletion = False
        Else
            checkTraceabilityCompletion = True
        End If

        For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
            Dim ProdName As String
            ProdName = PcbaPartNumberTextBox.Text

            If ProdName.StartsWith("R01") Then
                Dim grnLN As String = ""
                grnLN = TryCast(row.Cells("LotNumber").Value, String)
                If grnLN Is Nothing Then grnLN = ""

                Dim grnMNP As String = ""
                grnMNP = TryCast(row.Cells("ManufacturerPartNo").Value, String)
                If grnMNP Is Nothing Then grnMNP = ""

                If grnLN.Length = 0 Then
                    checkTraceabilityCompletion = False
                    PP_RunItemsDataGridView.CurrentCell = PP_RunItemsDataGridView("LotNumber", row.Index)
                    PP_RunItemsDataGridView.CurrentCell.Style.BackColor = System.Drawing.Color.Tomato
                End If

                If grnMNP.Length = 0 Then
                    checkTraceabilityCompletion = False
                    PP_RunItemsDataGridView.CurrentCell = PP_RunItemsDataGridView("ManufacturerPartNo", row.Index)
                    PP_RunItemsDataGridView.CurrentCell.Style.BackColor = System.Drawing.Color.Tomato
                End If
            End If

            Dim grnNb As String = ""
            grnNb = TryCast(row.Cells("IgaReceiptNumber").Value, String)
            If grnNb Is Nothing Then grnNb = ""

            If grnNb.Length = 0 Then
                checkTraceabilityCompletion = False
                PP_RunItemsDataGridView.CurrentCell = PP_RunItemsDataGridView("IgaReceiptNumber", row.Index)
                PP_RunItemsDataGridView.CurrentCell.Style.BackColor = System.Drawing.Color.Tomato
            End If

            If isNull(row.Cells("LoadedQty").Value) Then
                checkTraceabilityCompletion = False
                PP_RunItemsDataGridView.CurrentCell = PP_RunItemsDataGridView("LoadedQty", row.Index)
                PP_RunItemsDataGridView.CurrentCell.Style.BackColor = System.Drawing.Color.Tomato
            End If

            Dim projectCode As String = Strings.Left(PcbaPartNumberTextBox.Text, 1)

            If projectCode = "T" Or projectCode = "R" Then
                Dim mfrDc As String = ""
                mfrDc = TryCast(row.Cells("ManufacturerDateCode").Value, String)
                If mfrDc Is Nothing Then mfrDc = ""
                If mfrDc.Length = 0 Then
                    checkTraceabilityCompletion = False
                    PP_RunItemsDataGridView.CurrentCell = PP_RunItemsDataGridView("ManufacturerDateCode", row.Index)
                    PP_RunItemsDataGridView.CurrentCell.Style.BackColor = System.Drawing.Color.Tomato
                End If
            End If

            If mySig.IsCommonFeederSetupAvailable(row.Cells("ComponentPartNumber").Value, WorkOrderNumberMaskedTextBox.Text) Then
                checkTraceabilityCompletion = True
            End If
        Next
    End Function

    Private Sub chkScanPanelNb_CheckedChanged(sender As Object, e As EventArgs) Handles chkScanPanelNb.CheckedChanged
        updateNumberOfBoards()
        chkScanPcbaSlNb.CheckState = CheckState.Unchecked
    End Sub

    Private Sub addMessage(ByVal messageTxt As String)
        msgListBox.Items.Add(messageTxt)
        msgListBox.SelectedIndex = (msgListBox.Items.Count) - 1 'show the last info in the list
    End Sub

    Private Sub txtTraceNbFilter_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTraceNbFilter.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim bs As BindingSource = Me.PP_RunBindingSource
            If txtTraceNbFilter.TextLength = 0 Then
                bs.RemoveFilter()
            Else
                If IsNumeric(Me.txtTraceNbFilter.Text) Then
                    bs.Filter = "TraceabilityNumber = " & Me.txtTraceNbFilter.Text
                End If
            End If

            If RunIDTextBox.TextLength > 0 Then
                Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
                Me.PP_TraceabilityLinkTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLink, CInt(TraceabilityNumberTextBox.Text))
                chkScanPcbaSlNb.Checked = False
                chkScanPanelNb.Checked = False
                Application.DoEvents()
                updateNumberOfBoards()
                LabelLinkedQty.Text = PP_TraceabilityLinkDataGridView.RowCount - 1

                UpdateColorForCommonFeederSetUp()
                stsqreadnlu()

            End If
            For Each row In PP_RunItemsDataGridView.Rows
                If Not isNull(row.Cells("VerifiedBy").Value) Then
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
                End If
            Next
        End If
    End Sub
    Private holdforvarification As Boolean = False
    Private CurrentRowIndex As Integer = 0
    Private Sub btnLoadingVerify_Click(sender As Object, e As EventArgs) Handles btnLoadingVerify.Click

        If Not (txtstencil.Text.Length > 10 And txtsqueegee.Text.Length > 10) Then
            MessageBox.Show("Stencil Or Squeege Tooling Code is Missing", "Sigma Ems", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        selectedforreelchange = False
        For Each row In PP_RunItemsDataGridView.Rows
            If Not isNull(row.Cells("VerifiedBy").Value) Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
            End If
        Next
        StartOrResumeLoop()

    End Sub
    Dim rowforverification
    Private Sub StartOrResumeLoop()
        For i As Integer = CurrentRowIndex To PP_RunItemsDataGridView.Rows.Count - 1
            If holdforvarification Then
                ' Update the current row index and exit the loop
                CurrentRowIndex = i
                Exit For
            End If
            If isNull(PP_RunItemsDataGridView.Rows(i).Cells("VerifiedBy").Value) Then
                PanelVarifyReelChange.Visible = True
                Dim crow As DataGridViewRow = PP_RunItemsDataGridView.Rows(i)
                rowforverification = crow
                infoForVarificationPanel = crow.Cells("ComponentPartNumber").Value & "@" & crow.Cells("FeederPosition").Value
                txtCPNForVArification.Text = infoForVarificationPanel.Split("@"c)(0)
                txtFeederPosForVarification.Text = infoForVarificationPanel.Split("@"c)(1)
                txtFeederPosForVarification.Text = txtFeederPosForVarification.Text.Replace(" ", "")
                txtNewReelCPNforVarification.Focus()
                LabelQtyVerified.Text = getVerifiedReelsCount()
                StopLoop()

            End If

        Next

        ' Reset the flag and current row index if the loop completed
        If CurrentRowIndex >= PP_RunItemsDataGridView.Rows.Count Then
            holdforvarification = False
            CurrentRowIndex = 0
            For Each row In PP_RunItemsDataGridView.Rows
                If Not isNull(row.Cells("VerifiedBy").Value) Then
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
                End If
            Next
        End If
    End Sub
    Private Sub StopLoop()
        holdforvarification = True
    End Sub
    Private Sub btnChkNbBoards_Click(sender As Object, e As EventArgs)
        updateNumberOfBoards()
    End Sub

    Private Sub txtPrdFilter_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPrdFilter.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtPrdFilter.TextLength > 0 Then
                txtPrdFilter.Text = UCase(txtPrdFilter.Text)
                Dim woPrdCode As String = mySig.getProductCodeForAWorkOrder(txtPrdFilter.Text)
                If woPrdCode Is Nothing Then woPrdCode = ""
                If woPrdCode.Length = 0 Then
                    MsgBox("Product code not found for work order number " & txtPrdFilter.Text)
                    Exit Sub
                End If

                Me.BomPrdNameListTableAdapter.Fill(Me.DataSetPp.BomPrdNameList, woPrdCode)
                If BomPrdNameListBindingSource.Count = 0 Then
                    MsgBox("PCBA BOM not found for product code '" & woPrdCode & "'")
                    Exit Sub
                Else
                    txtPrdFilter.Enabled = False
                End If
            End If
        End If
    End Sub

    Private Sub btnDeleteTrace_Click(sender As Object, e As EventArgs) Handles btnDeleteTrace.Click
        If MsgBox("Traceability record will be deleted for traceability number " & TraceabilityNumberTextBox.Text & ". Are you sure?",
                   MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.No And Not currentUserDbRoles.Contains("Sig_ApproveTraceability") Then
            Exit Sub
        End If
        If mySig.isSlNbsLinkedToTraceNb(Me.TraceabilityNumberTextBox.Text) = True Then
            MsgBox("This traceability record can not be deleted because serial numbers already linked to this traceability number", MsgBoxStyle.Information)
            Exit Sub
        End If
        If checkTraceabilityCompletion() = True Then
            MsgBox("This traceability record can not be deleted because GRN details are already updated", MsgBoxStyle.Information)
            Exit Sub
        End If

        mySig.deletePpRun(CLng(TraceabilityNumberTextBox.Text))
        Me.DataSetPp.PP_RunItems.Clear()
        Me.DataSetPp.PP_Run.Clear()
        MsgBox("Deleted Successfully", MsgBoxStyle.Information)
    End Sub

    Private Sub SmtLineTextBox_Validated(sender As Object, e As EventArgs) Handles SmtLineTextBox.Validated
        If SmtLineTextBox.Text.Length > 0 Then
            If IsNumeric(SmtLineTextBox.Text) Then
                SmtLineTextBox.Text = CInt(SmtLineTextBox.Text)
            Else
                SmtLineTextBox.Text = ""
            End If
        End If
    End Sub

    Private Sub txtNewReelCPNforVarification_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNewReelCPNforVarification.KeyDown
        Dim currentKeystrokeTime As DateTime = DateTime.Now
        If (currentKeystrokeTime - lastKeystrokeTime).TotalMilliseconds > 5000 Then
            lastKeystrokeTime = DateTime.Now
        End If
        Dim delay As TimeSpan = currentKeystrokeTime - lastKeystrokeTime
        lastKeystrokeTime = currentKeystrokeTime

        ' Check if the delay is below the scanner threshold (e.g., 20 ms)
        If delay.TotalMilliseconds < 50 Then
            isScannerInput = True
        Else
            isScannerInput = False
        End If
        If e.KeyCode = Keys.Enter Then
            If txtNewReelCPNforVarification.Text.ToUpper.Contains(txtCPNForVArification.Text.ToUpper) Then
                SplitterNewReel.BackColor = System.Drawing.Color.LimeGreen
                TxtFeederLocationForNewReel.ReadOnly = False
                TxtFeederLocationForNewReel.Focus()
            Else
                txtNewReelCPNforVarification.Clear()
                SplitterNewReel.BackColor = System.Drawing.Color.Tomato
            End If
        End If
    End Sub

    Private Sub TxtFeederLocationForNewReel_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFeederLocationForNewReel.KeyDown

        Dim currentKeystrokeTime As DateTime = DateTime.Now
        If (currentKeystrokeTime - lastKeystrokeTime).TotalMilliseconds > 5000 Then
            lastKeystrokeTime = DateTime.Now
        End If
        Dim delay As TimeSpan = currentKeystrokeTime - lastKeystrokeTime
        lastKeystrokeTime = currentKeystrokeTime
        If delay.TotalMilliseconds < 50 Then
            isScannerInput = True
        Else
            isScannerInput = False
        End If
        If e.KeyCode = Keys.Enter Then

            If txtFeederPosForVarification.Text.Replace(" ", "") = TxtFeederLocationForNewReel.Text.Replace(" ", "").Replace(" ", "") Then
                If verifyLoading(txtNewReelCPNforVarification.Text.ToUpper) Then
                    SplitterPosition.BackColor = System.Drawing.Color.LimeGreen
                    txtCPNForVArification.Clear()
                    TxtFeederLocationForNewReel.Clear()
                    txtNewReelCPNforVarification.Clear()
                    SplitterNewReel.BackColor = DefaultBackColor
                    SplitterPosition.BackColor = DefaultBackColor
                    holdforvarification = False
                    TxtFeederLocationForNewReel.ReadOnly = True
                    PanelVarifyReelChange.Hide()
                    If Not selectedforreelchange Then
                        StartOrResumeLoop()
                    Else

                    End If
                End If


            Else
                TxtFeederLocationForNewReel.Clear()
                SplitterPosition.BackColor = System.Drawing.Color.Tomato
            End If
        End If
    End Sub
    Private Function verifyLoading(compPartNb As String) As Boolean
        compPartNb = trimProjectPrefix(compPartNb)
        verifyLoading = False

        Dim row As DataGridViewRow = rowforverification
        If UCase(row.Cells("ComponentPartNumber").Value) = compPartNb Then
            If Not isNull(row.Cells("LoadedQty").Value) Then
                row.Cells("VerifiedBy").Value = currentUserName
                verifyLoading = True
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
                If Not row.Index = Me.PP_RunItemsDataGridView.RowCount - 1 Then 'this is the last row
                    Me.PP_RunItemsDataGridView.CurrentCell = Me.PP_RunItemsDataGridView("FeederPosition", row.Index + 1)
                End If
            Else
                row.DefaultCellStyle.BackColor = System.Drawing.Color.Tomato
            End If
        Else
            row.DefaultCellStyle.BackColor = System.Drawing.Color.Tomato

        End If


        Me.PP_RunItemsBindingSource.EndEdit()
        Me.PP_RunItemsTableAdapter.Update(Me.DataSetPp.PP_RunItems)

        LabelQtyVerified.Text = getVerifiedReelsCount()

    End Function

    Private Function getVerifiedReelsCount() As String
        Dim verifiedReels As Long = 0
        For Each row As DataGridViewRow In Me.PP_RunItemsDataGridView.Rows
            If Not isNull(row.Cells("VerifiedBy").Value) Then
                verifiedReels = verifiedReels + 1
            End If
        Next
        getVerifiedReelsCount = "Verified : " & CStr(verifiedReels) & " of " & Me.PP_RunItemsDataGridView.RowCount
    End Function
    Dim selectedforreelchange As Boolean = False
    Private Sub VarifyReelChange_Click(sender As Object, e As EventArgs) Handles VarifyReelChange.Click
        For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
            If row.Cells("SelectForReelChange").Value = True And row.Cells("ReelChanged").Value = False Then
                PanelVarifyReelChange.Visible = True
                infoForVarificationPanel = row.Cells("ComponentPartNumber").Value & "$" & row.Cells("FeederPosition").Value
                txtCPNForVArification.Text = infoForVarificationPanel.Split("$"c)(0)
                txtFeederPosForVarification.Text = infoForVarificationPanel.Split("$"c)(1)
                txtFeederPosForVarification.Text = txtFeederPosForVarification.Text.Replace(" ", "")
                rowforverification = row
                txtNewReelCPNforVarification.Focus()
                LabelQtyVerified.Text = getVerifiedReelsCount()
                selectedforreelchange = True
                Exit For
            End If
            If Not isNull(row.Cells("VerifiedBy").Value) Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
            End If
        Next

    End Sub

    Private Sub Refresh_Click(sender As Object, e As EventArgs) Handles Refresh.Click
        Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
        For Each row In PP_RunItemsDataGridView.Rows
            If Not isNull(row.Cells("VerifiedBy").Value) Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
            End If
        Next
    End Sub

    Private Sub WorkOrderNumberMaskedTextBox_TextChanged(sender As Object, e As EventArgs) Handles WorkOrderNumberMaskedTextBox.TextChanged
        WorkOrderTableAdapter.Fill(DataSetPp.WorkOrder, WorkOrderNumberMaskedTextBox.Text)
    End Sub

    Private Sub btnMoveTraceability_Click(sender As Object, e As EventArgs) Handles btnMoveTraceability.Click
        mySig.TransferTraceabilityData(TraceabilityNumberTextBox.Text, txtTargetTrace.Text)
        MsgBox("Data Moved")
    End Sub

    Private Sub txtNewReelCPNforVarification_TextChanged(sender As Object, e As EventArgs) Handles txtNewReelCPNforVarification.TextChanged
        'If Not isScannerInput Then
        '    txtNewReelCPNforVarification.Clear()
        'End If
    End Sub

    Private Sub TxtFeederLocationForNewReel_TextChanged(sender As Object, e As EventArgs) Handles TxtFeederLocationForNewReel.TextChanged
        'If Not isScannerInput Then
        '    TxtFeederLocationForNewReel.Clear()
        'End If
    End Sub

    Private Sub BtnUnJack_Click(sender As Object, e As EventArgs) Handles BtnUnJack.Click
        Dim AesPasswordstr = mySig.GetAESPassword

        Dim AesEncryption As New AesEncryption
        If InputBox("Enter Your Password", "Please Enter Password", "").Equals(AesEncryption.Decrypt(AesPasswordstr)) Then
            If mySig.GetLinkSlnbCount(TraceabilityNumberTextBox.Text) < WorkOrderQtyTextBox.Text Then
                mySig.Unjack(TraceabilityNumberTextBox.Text)
                Me.PP_RunItemsBindingSource.EndEdit()
                Me.PP_RunItemsTableAdapter.Update(Me.DataSetPp.PP_RunItems)
                Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
                MsgBox("Un Jacked Successfully")
            Else
                MsgBox("Linking is Completed for this traceability number")
            End If
        Else
            MsgBox("Wrong Password")
        End If



    End Sub

    Public Function isNull(val As Object) As Boolean
        Try
            If val.ToString.Length() > 0 Then
                isNull = False
            Else
                isNull = True
            End If
        Catch ex As Exception
            isNull = True
        End Try
    End Function

    Private Sub BtnPrintFeederPos_Click(sender As Object, e As EventArgs) Handles BtnPrintFeederPos.Click
        SendSerialNumberToCLP(PP_RunItemsDataGridView.CurrentRow.Cells("FeederPosition").Value)
    End Sub
    Public Sub SendSerialNumberToCLP(serialNumber As String)
        Try
            ' Get the correct path to the "Documents" folder
            Dim documentsPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

            ' Combine the path with the file name
            Dim filePath As String = IO.Path.Combine(documentsPath, "serialNumber.txt")

            ' Write the serial number to the text file
            File.WriteAllText(filePath, serialNumber)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles BtnAdvanceRC.Click
        saveData()
        mySig.appendPpReelChangeAdvane(CLng(Me.RunIDTextBox.Text))
        Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
        Dim AdvanceReelChangeForm As New FrmPpRunAdvanceReelChangeOver
        AdvanceReelChangeForm.RunID = RunIDTextBox.Text
        AdvanceReelChangeForm.PCBAPartNumber = PcbaPartNumberTextBox.Text
        AdvanceReelChangeForm.BinCode = txtBinCode.Text
        AdvanceReelChangeForm.TraceabilityNumber = TraceabilityNumberTextBox.Text
        AdvanceReelChangeForm.Show()
    End Sub

    Private Sub btnapprove_Click(sender As Object, e As EventArgs) Handles btnapprove.Click

        If currentUserDbRoles.Contains("Sig_ApproveTraceability") Then

            Dim traceabilitynumber As Integer = TraceabilityNumberTextBox.Text

            Dim ApprovedBy As String = currentUserName & "(" & DateTime.Now & ")"

            If MessageBox.Show("Are you Sure you want to Approve?", "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                mySig.ApproveTraceability(ApprovedBy, traceabilitynumber)
                MessageBox.Show("Approved Successfully", "SigmaEms", MessageBoxButtons.OK)
                'filtertraceability(traceabilitynumber)
                TextBox1.Text = ApprovedBy
            End If
        Else
            MessageBox.Show("Access Denied", "SigmaEms", MessageBoxButtons.OK)
        End If

    End Sub

    Private Sub filtertraceability(traceabilitynumber As String)
        Dim bs As BindingSource = Me.PP_RunBindingSource
        If txtTraceNbFilter.TextLength = 0 Then
            bs.RemoveFilter()
        Else
            If IsNumeric(Me.txtTraceNbFilter.Text) Then
                bs.Filter = "TraceabilityNumber = " & traceabilitynumber
            End If
        End If

        If RunIDTextBox.TextLength > 0 Then
            Me.PP_RunItemsTableAdapter.Fill(Me.DataSetPp.PP_RunItems, CInt(RunIDTextBox.Text))
            Me.PP_TraceabilityLinkTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLink, CInt(TraceabilityNumberTextBox.Text))
            chkScanPcbaSlNb.Checked = False
            chkScanPanelNb.Checked = False
            Application.DoEvents()
            updateNumberOfBoards()
            LabelLinkedQty.Text = PP_TraceabilityLinkDataGridView.RowCount - 1

            UpdateColorForCommonFeederSetUp()

        End If
        For Each row In PP_RunItemsDataGridView.Rows
            If Not isNull(row.Cells("VerifiedBy").Value) Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
            End If
        Next
    End Sub

    Private Sub txtstencil_KeyDown(sender As Object, e As KeyEventArgs) Handles txtstencil.KeyDown
        Dim currentKeystrokeTime As DateTime = DateTime.Now
        If (currentKeystrokeTime - lastKeystrokeTime).TotalMilliseconds > 5000 Then
            lastKeystrokeTime = DateTime.Now
        End If
        Dim delay As TimeSpan = currentKeystrokeTime - lastKeystrokeTime
        lastKeystrokeTime = currentKeystrokeTime

        If delay.TotalMilliseconds < 50 Then
            isScannerInput = True
        Else
            isScannerInput = False
        End If

        If e.KeyCode = Keys.Enter Then

            If txtstencil.Text.Trim() = "" Then Exit Sub

            Dim side As String = ""
            If BomProductNameTextBox.Text.ToUpper().Contains("TOP") Then
                side = "TOP"
            ElseIf BomProductNameTextBox.Text.ToUpper().Contains("BOT") Then
                side = "BOT"
            End If

            If side <> "" Then
                Dim CorrectStencilCode As String = MatchStencilCode(side)
                If CorrectStencilCode = "" Then Exit Sub

                ' ReadOnly first, so txtstencil_TextChanged ignores the programmatic text change.
                txtstencil.ReadOnly = True
                ' Store the master list's spelling, not the scanned spacing.
                If txtstencil.Text <> CorrectStencilCode Then txtstencil.Text = CorrectStencilCode
                txtsqueegee.Focus()
            End If
        End If
    End Sub

    ' Matches txtstencil against the stencil master list for this PCBA part + side, ignoring case and
    ' all whitespace (SigmaDataHandler.NormalizeToolingCode). Returns the master code, or "" after
    ' telling the user and clearing the field. Does not move focus (see verifystencil).
    Private Function MatchStencilCode(side As String) As String
        Dim Productcode As String = PcbaPartNumberTextBox.Text.Trim()
        Dim CorrectStencilCode As String = mySig.GetStencilCode(Productcode, txtstencil.Text, side)
        If CorrectStencilCode <> "" Then Return CorrectStencilCode

        Dim masterCodes As List(Of String) = mySig.GetStencilCodesForProduct(Productcode, side)
        If masterCodes.Count = 0 Then
            MessageBox.Show("Stencil tooling code is not updated in master list for " & Productcode & " (" & side & ")", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            MessageBox.Show("Scanned stencil tooling code does not match the master list." & vbCrLf & vbCrLf &
                            "Scanned: " & SigmaDataHandler.CleanToolingCode(txtstencil.Text) & vbCrLf &
                            "Correct Stencil Tooling Code is - " & String.Join(" OR ", masterCodes),
                            "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        txtstencil.Text = ""
        Return ""
    End Function

    ' Matches txtsqueegee against the squeegee master list for this PCBA part, ignoring case and all
    ' whitespace. Returns the master code, or "" after telling the user and clearing the field.
    Private Function MatchSqueegeeCode() As String
        Dim Productcode As String = PcbaPartNumberTextBox.Text.Trim()
        Dim squeezeelist As List(Of String) = mySig.GetSqueegeeList(Productcode)

        If squeezeelist.Count <= 0 Then
            MessageBox.Show("Squeegee tooling code is not updated in master list for " & Productcode, "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtsqueegee.Text = ""
            Return ""
        End If

        Dim matched As String = SigmaDataHandler.FindToolingCode(txtsqueegee.Text, squeezeelist)
        If matched = "" Then
            MessageBox.Show("Scanned squeegee tooling code does not match the master list." & vbCrLf & vbCrLf &
                            "Scanned: " & SigmaDataHandler.CleanToolingCode(txtsqueegee.Text) & vbCrLf &
                            "Correct Squeegee tooling code is - " & String.Join(" OR ", squeezeelist),
                            "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtsqueegee.Text = ""
        End If
        Return matched
    End Function

    Private Function verifystencil() As Boolean
        Dim side As String = ""
        If BomProductNameTextBox.Text.ToUpper().Contains("TOP") Then
            side = "TOP"
        ElseIf BomProductNameTextBox.Text.ToUpper().Contains("BOT") Then
            side = "BOT"
        End If

        If side <> "" Then
            If MatchStencilCode(side) = "" Then Return False
            'PP_RunTableAdapter.UpdateQuery(txtstencil.Text, txtsqueegee.Text, TraceabilityNumberTextBox.Text)
            txtstencil.ReadOnly = True
        End If
        Return True
    End Function

    ' Called from saveData on every save, so it only validates: the master spelling is written into the
    ' field once, at scan time (txtsqueegee_KeyDown), not on every later save of the run.
    Private Function verifysqueegee() As Boolean
        If MatchSqueegeeCode() = "" Then Return False
        txtsqueegee.ReadOnly = True
        Return True
    End Function



    Private Sub txtsqueegee_KeyDown(sender As Object, e As KeyEventArgs) Handles txtsqueegee.KeyDown
        Dim currentKeystrokeTime As DateTime = DateTime.Now
        If (currentKeystrokeTime - lastKeystrokeTime).TotalMilliseconds > 5000 Then
            lastKeystrokeTime = DateTime.Now
        End If
        Dim delay As TimeSpan = currentKeystrokeTime - lastKeystrokeTime
        lastKeystrokeTime = currentKeystrokeTime

        If delay.TotalMilliseconds < 100 Then
            isScannerInput = True
        Else
            isScannerInput = False
        End If

        If e.KeyCode = Keys.Enter Then

            If txtsqueegee.Text.Trim() = "" Then Exit Sub

            Dim matched As String = MatchSqueegeeCode()
            If matched = "" Then Exit Sub

            ' ReadOnly first, so txtsqueegee_TextChanged ignores the programmatic text change.
            txtsqueegee.ReadOnly = True
            ' Store the master list's spelling, not the scanned spacing.
            If txtsqueegee.Text <> matched Then txtsqueegee.Text = matched
            saveData()

        End If

    End Sub

    'Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
    '    stsqreadnlu()
    'End Sub

    'Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
    '    stsqreadnlu()
    'End Sub

    'Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
    '    stsqreadnlu()
    'End Sub

    'Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
    '    stsqreadnlu()
    'End Sub

    Public Sub stsqreadnlu()
        Dim isEngineer As Boolean = currentUserDbRoles.Contains("Sig_Admin") OrElse currentUserDbRoles.Contains("Sig_StencilEngineer")

        If txtstencil.Text.Trim() <> "" Then
            txtstencil.ReadOnly = Not isEngineer
        Else
            txtstencil.Text = ""
            txtstencil.ReadOnly = False
        End If

        If txtsqueegee.Text.Trim() <> "" Then
            txtsqueegee.ReadOnly = Not isEngineer
        Else
            txtsqueegee.Text = ""
            txtsqueegee.ReadOnly = False
        End If

        ' SMT line is set from the work order for LM1/LM2 PCBA parts (from the cutoff date) - lock it here.
        ' Read PcbaPartNumber + RunDate from the bound row (not the textboxes) so it is correct
        ' regardless of binding-update order or display formatting.
        Dim pcba As String = ""
        Dim runDate As Date = Now
        Dim drv As System.Data.DataRowView = TryCast(PP_RunBindingSource.Current, System.Data.DataRowView)
        If drv IsNot Nothing Then
            If drv.Row.Table.Columns.Contains("PcbaPartNumber") AndAlso Not IsDBNull(drv("PcbaPartNumber")) Then
                pcba = drv("PcbaPartNumber").ToString().Trim().ToUpper()
            End If
            If drv.Row.Table.Columns.Contains("RunDate") AndAlso Not IsDBNull(drv("RunDate")) Then
                runDate = CDate(drv("RunDate"))
            End If
        End If
        Dim isLmPart As Boolean = pcba.StartsWith("LM1") OrElse pcba.StartsWith("LM2")
        Dim smtLineLockEffectiveDate As Date = New DateTime(2026, 6, 16, 0, 0, 0)  ' go-live date

        SmtLineTextBox.ReadOnly = isLmPart AndAlso runDate >= smtLineLockEffectiveDate
    End Sub

    Private Sub txtstencil_TextChanged(sender As Object, e As EventArgs) Handles txtstencil.TextChanged
        If txtstencil.ReadOnly Then Exit Sub
        If Not txtstencil.Focused Then Exit Sub
        If Not currentUserDbRoles.Contains("Sig_Admin") Then
            If Not currentUserDbRoles.Contains("Sig_StencilEngineer") Then
                If Not isScannerInput Then
                    txtstencil.Clear()
                End If
            End If
        End If
    End Sub

    Private Sub txtsqueegee_TextChanged(sender As Object, e As EventArgs) Handles txtsqueegee.TextChanged
        If txtsqueegee.ReadOnly Then Exit Sub
        If Not txtsqueegee.Focused Then Exit Sub
        If Not currentUserDbRoles.Contains("Sig_Admin") Then
            If Not currentUserDbRoles.Contains("Sig_StencilEngineer") Then
                If Not isScannerInput Then
                    txtsqueegee.Clear()
                End If
            End If
        End If
    End Sub
End Class