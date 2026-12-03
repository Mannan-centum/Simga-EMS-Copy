Public Class FrmRework

    Dim mySig As New SigmaDataHandler
    Dim Flux_not_match As Integer
    Dim flag = 0
    Dim WoOpSlNbrejectid
    Dim myBaan As New baanLiveDbHandler
    Private WithEvents btnClearReworkStage As New System.Windows.Forms.Button

    ' Only holders of Sig_DeclareScrap may declare a board as scrap.
    Private Function canDeclareScrap() As Boolean
        Return currentUserDbRoles.Contains("Sig_DeclareScrap")
    End Function

    Private Sub ScrapDeclaredCheckBox_Click(sender As Object, e As EventArgs) Handles ScrapDeclaredCheckBox.Click
        ' Confirm immediately when the user ticks "Declare as scrap".
        ' Uses the Click event (not CheckedChanged) so it only fires on genuine user
        ' interaction and never during data binding/record load.
        If ScrapDeclaredCheckBox.Checked Then
            If Not canDeclareScrap() Then
                MsgBox("You do not have access to declare boards as scrap (role Sig_DeclareScrap required).", MsgBoxStyle.Exclamation)
                ScrapDeclaredCheckBox.CheckState = CheckState.Unchecked
                Exit Sub
            End If
            If MsgBox("Are you sure you want to declare this serial number as scrap?",
                      MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) <> MsgBoxResult.Yes Then
                ScrapDeclaredCheckBox.CheckState = CheckState.Unchecked
            End If
        End If
    End Sub

    Private Sub ReworkBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ReworkBindingNavigatorSaveItem.Click
        'If ProjectTextBox.Text.Contains("A05") Then
        '    Dim ReworkStagInTime As DataTable = New DataTable()
        '    ReworkStagInTime = mySig.GetReworkINDate(WorkOrderOpSerialNbIDTextBox1.Text)
        '    Dim CountRework = ReworkStagInTime.Rows.Count
        '    If CountRework > 0 Then
        '        Try
        '            Dim ReworkStagIn As DateTime = ReworkStagInTime.Rows(0)("ReworkInDate")
        '            Dim ReworkExpiryDate As DateTime = ReworkStagIn.AddMinutes(30)
        '            If Not ReworkExpiryDate.Subtract(Now).TotalMinutes > 0 Then
        '                BackColor = Color.Red
        '                MsgBox("The Serial Number " & SerialNumberTextBox.Text & " 30 minutes time has being expired. Please contact Quality")
        '                BackColor = SystemColors.Control
        '                txtSerialNb.Clear()
        '                Exit Sub
        '            End If
        '        Catch ex As Exception
        '            MsgBox("Please do the REWORK STAGE IN")
        '            txtSerialNb.Clear()
        '            Exit Sub
        '        End Try
        '    End If
        'End If
        saveData()
    End Sub

    Private Sub saveData()
        MsgBox("Ensure the location to be reworked is identified with an arrow sticker before staging in the board. Refer assembly drawing during rework and after rework")
#Region "30 min Lock"

        Dim ReworkStagInTime1 As DataTable = New DataTable()
        ReworkStagInTime1 = mySig.GetReworkINDate(WorkOrderOpSerialNbIDTextBox1.Text)
        Dim CountRework1 = ReworkStagInTime1.Rows.Count
        If CountRework1 > 0 Then
            Try
                Dim ReworkStagIn As DateTime = ReworkStagInTime1.Rows(0)("ReworkInDate")
                Dim ReworkExpiryDate As DateTime = ReworkStagIn.AddMinutes(30)
                If ProjectTextBox.Text.Contains("ABB") Then
                    If Not ReworkExpiryDate.Subtract(Now).TotalMinutes > 0 Then
                        'BackColor = Color.Red
                        'MsgBox("The Serial Number " & SerialNumberTextBox.Text & " 30 minutes time has being expired. Please contact Quality")
                        'BackColor = SystemColors.Control
                        'txtSerialNb.Clear()
                        'Exit Sub
                    End If
                End If
            Catch ex As Exception
                MsgBox("Please do the REWORK STAGE IN")
                txtSerialNb.Clear()
                Exit Sub
            End Try
        End If

        If ProjectTextBox.Text.Contains("ABB") Then
            Dim Chemistry As DataTable = New DataTable()
            Chemistry = mySig.GetProductCodeChem(ProductCodeTextBox.Text)
            Dim CountChemestry = Chemistry.Rows.Count
            If CountChemestry > 0 Then
                Try
                    Dim Chem As String = Chemistry.Rows(0)("Chemestry")
                    If (Chem = "Leaded Clean" Or Chem = "Lead Free Clean") Then
                        Dim ReworkStagInTime As DataTable = New DataTable()
                        ReworkStagInTime = mySig.GetReworkINDate(WorkOrderOpSerialNbIDTextBox1.Text)
                        Dim CountRework = ReworkStagInTime.Rows.Count
                        If CountRework > 0 Then
                            Try
                                Dim ReworkStagIn As DateTime = ReworkStagInTime.Rows(0)("ReworkInDate")
                                Dim ReworkExpiryDate As DateTime = ReworkStagIn.AddMinutes(45)
                                If Not ReworkExpiryDate.Subtract(Now).TotalMinutes > 0 Then
                                    BackColor = Color.Red
                                    MsgBox("The Serial Number " & SerialNumberTextBox.Text & " 45 minutes time has being expired. Please contact Quality")
                                    BackColor = SystemColors.Control
                                    txtSerialNb.Clear()
                                    Exit Sub
                                End If
                            Catch ex As Exception
                                MsgBox("Please do the REWORK STAGE IN")
                                txtSerialNb.Clear()
                                Exit Sub
                            End Try
                        End If
                    End If
                Catch ex As Exception
                    MsgBox("Please contact Product Engineer to maintain chemistry Clean/No Clean")
                    Exit Sub
                End Try
            End If
        End If
#End Region
        If (WorkOrderNumberTextBox.Text.StartsWith("ENB") And (mySig.getProgramSpecifics("FrmRework", "SaveData", WorkOrderNumberTextBox.Text, "none") <> True) And (mySig.getProgramSpecifics("FrmRework", "SaveData", ProductCodeTextBox.Text, "none") <> True)) Then '
            If RepairActionTextBox.Text = "Remove" Or RepairActionTextBox.Text = "Replace" Then
                Dim a = EngineeringInspectionResultComboBox.Text
                Dim b = QualityInspectionResultComboBox.Text
                If Not (EngineeringInspectionResultComboBox.Text = "Approved" And QualityInspectionResultComboBox.Text = "Approved") Then
                    MsgBox("Approval pending from Quality and Engineering team")
                    Exit Sub
                End If
            End If
        End If
        If ProjectTextBox.Text.StartsWith("R") Then
            If RepairActionTextBox.Text = "Remove" Or RepairActionTextBox.Text = "Replace" Then
                If ManufacturerDateCodeTextBox.Text = "" Or IgaReceiptNumberTextBox.Text = "" Or ManufacturerPartNumberTextBox.Text = "" Then
                    MsgBox("Plese Enter Date Code for New Modified Component")
                    Exit Sub
                End If
            End If
        End If

#Region "Rework Marry"
        If ProductCodeTextBox.Text.StartsWith("R01C30G0600A19.") Then
            If RepairActionTextBox.Text = "Replace" And (ComponentLocationTextBox.Text = "1000B;" Or ComponentLocationTextBox.Text = "5000G;" Or
                    ComponentLocationTextBox.Text = "7000G;" Or ComponentLocationTextBox.Text = "1300C;") Then
                WoOpSlNbrejectid = mySig.getRejectId(Me.WorkOrderOpSerialNbIDTextBox.Text)
                Dim ReMarryId = mySig.getReMarryId(WoOpSlNbrejectid)
                If ReMarryId = 0 Then
                    mySig.RejectionMarryEntry(WoOpSlNbrejectid)
                End If
                Dim reworkmarry As DataTable = New DataTable
                reworkmarry = mySig.isreworkmarrydone(WoOpSlNbrejectid)

                If ReworkDescriptionTextBox.TextLength > 0 Then
                    If Not reworkmarry.Rows.Count = 0 Then
                        Dim obj As New FrmReworkMarry
                        obj.ReMarryId = mySig.getReMarryId(WoOpSlNbrejectid)
                        obj.Show()
                        Exit Sub
                    End If
                End If
                'Exit Sub
            End If
        End If
#End Region

        If (Not WorkOrderNumberTextBox.Text.StartsWith("ENB")) Or (mySig.getProgramSpecifics("FrmRework", "SaveData", WorkOrderNumberTextBox.Text, "none")) Or (mySig.getProgramSpecifics("FrmRework", "SaveData", ProductCodeTextBox.Text, "none")) Then
            If RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place" Then
                WoOpSlNbrejectid = mySig.getRejectIdforLoc(Me.WorkOrderOpSerialNbIDTextBox.Text, Me.ComponentLocationTextBox.Text)
                Dim checklist As DataTable = mySig.isreworkchecklistfilled(WoOpSlNbrejectid)
                If checklist.Rows.Count = 0 Then
                    mySig.RejectionchecklistEntry(WoOpSlNbrejectid)
                End If
                If mySig.isreworkchecklistallfilled(WoOpSlNbrejectid).Rows.Count > 0 Then
                    MsgBox("Rework check list not completed. Please fill all the fields and do stage out.")
                    ReworkDescriptionTextBox.Text = ""
                    ReworkDoneByTextBox.Text = ""
                    ReworkDoneDateTextBox.Text = ""
                    Exit Sub
                End If
            End If
        End If
        If (ProductCodeTextBox.Text.Contains("ASOC170012000") Or ProductCodeTextBox.Text.Contains("ASOC170002000") Or ProductCodeTextBox.Text.Contains("ASOC170003000") Or ProductCodeTextBox.Text.Contains("ASOC170004000") Or ProductCodeTextBox.Text.Contains("ASOC170005000") Or ProductCodeTextBox.Text.Contains("ASOC170008000") Or
            ProductCodeTextBox.Text.Contains("ASOC170009000") Or
            ProductCodeTextBox.Text.Contains("ASOC170010000") Or ProductCodeTextBox.Text.Contains("ASOC170011000")) And ManufacturerPartNumberTextBox.Text = "" And (RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place") Then
            MsgBox("Manufacturer Part is mandantory.Please fill requrired Details!!", MsgBoxStyle.Information)
            Exit Sub
        End If

        If (RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place") And (ProductCodeTextBox.Text.Contains("ASOC170012000") Or ProductCodeTextBox.Text.Contains("ASOC170002000") Or ProductCodeTextBox.Text.Contains("ASOC170003000") Or ProductCodeTextBox.Text.Contains("ASOC170004000") Or ProductCodeTextBox.Text.Contains("ASOC170005000") Or ProductCodeTextBox.Text.Contains("ASOC170008000") Or
            ProductCodeTextBox.Text.Contains("ASOC170009000") Or
            ProductCodeTextBox.Text.Contains("ASOC170010000") Or ProductCodeTextBox.Text.Contains("ASOC170011000")) Then
            If ManufacturerPartNumberTextBox.ToString.Trim.Length <> 0 Then
                Dim bincode = mySig.GetreworkscanedBinCode(ComponentPartNumberTextBox.Text, WorkOrderNumberTextBox.Text, SerialNumberTextBox.Text)
                If bincode IsNot Nothing AndAlso bincode.ToString().Trim.Length <> 0 Then
                    If bincode <> ManufacturerPartNumberTextBox.Text Then
                        MsgBox("Scanned BinCode do not match", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                End If
            End If
        End If


        If (RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place") And (ComponentPartNumberTextBox.Text <> "") Then
            If (Not ProductCodeTextBox.Text.Contains(ComponentPartNumberTextBox.Text)) Then
                If ManufacturerPartNumberTextBox.Text = "" And ManufacturerDateCodeTextBox.Text = "" Then
                    MsgBox("Scan the Data Matrix to get MPN and Date code")
                    Exit Sub
                End If
            End If


        End If



        If Not MSLCompOtimTextBox.Text = "" Then
            MSLCompCtimTextBox.Text = Now
            MsgBox("Closing time updated for the MSL component.")
        End If

        commitReworkRowAndClearWipStage()

    End Sub

    ' Commits the current Rework row and, once no rejection row remains pending for this
    ' WorkOrderOpSerialNbID, clears the ' (Rework)' WipStage marker and routes the board onward.
    ' Factored out of saveData() so the Eng/Quality approval combos (below) can persist their own
    ' approval immediately, without being blocked by saveData()'s completion-only gates (30-min lock,
    ' checklist, ENB dual-approval requirement, etc.) - those gates must never stop an approver's own
    ' decision from being saved, or Engineering and Quality can deadlock waiting on each other.
    Private Sub commitReworkRowAndClearWipStage()
        Me.Validate()
        Me.ReworkBindingSource.EndEdit()
        Me.ReworkTableAdapter.Update(Me.DataSetPPC.Rework)

        If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
            If mySig.isPendingForRework(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) = False Then
                If mySig.getProductCodeForASerialNb(SerialNumberTextBox.Text).StartsWith("LM") Then
                    Dim rejectcout = mySig.GetFTRejectCountForLAM(mySig.getWorkOrderIdForASerialNb(SerialNumberTextBox.Text), SerialNumberTextBox.Text)
                    If rejectcout > 2 Then
                        mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, True)
                    End If
                End If

                If Me.ScrapDeclaredCheckBox.CheckState = CheckState.Checked Then
                    ' Scrap already confirmed when the user ticked the checkbox.
                    mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, True)
                Else
                    If mySig.GetLatestRejectGroupFailedAtStage(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) <> "" Then
                        ' Failure found at a rejection-flow retest stage: only clear the (Rework) marker. The board returns to
                        ' that retest stage - no new retest loop, no Lam test routing.
                        mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, False)
                    ElseIf mySig.getProductCodeForASerialNb(SerialNumberTextBox.Text).StartsWith("LM") Then
                        Dim wipstage = mySig.getWipStageForASerialNb(SerialNumberTextBox.Text)
                        If wipstage.Contains("FUNCTIONAL") Then
                            Dim workorderid = mySig.getWorkOrderIdForASerialNb(SerialNumberTextBox.Text)
                            Dim targetstage = mySig.DecideRouteForLAMTest(workorderid, wipstage.Substring(0, 3))
                            If targetstage <> "" Then
                                mySig.clearReworkWipStageForLAM(SerialNumberTextBox.Text, targetstage)
                            Else
                                mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, False)
                                RejectionFlowEntry()
                            End If
                        Else
                            mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, False)
                            RejectionFlowEntry()
                        End If
                    Else
                        mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, False)
                        RejectionFlowEntry()
                    End If

                End If
                Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
                Me.DataSetPPC.Rework.Clear()
                txtSerialNb.Clear()
                txtfluxPartNo.Clear()
            End If
        End If
    End Sub

    Private Sub FrmRework_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.ReworkBindingSource.EndEdit()
        If Me.DataSetPPC.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
        mySig.CloseConnection()
    End Sub

    Private Sub FrmRework_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()
        Me.AutoScroll = True

        If currentUserDbRoles.Contains("Sig_InspectionAfterRework") Then
            Panel3.Enabled = True
        Else
            Panel3.Enabled = False
        End If

        ChangeSubAssembly.Visible = False

        ' Scrap declaration is restricted to Sig_DeclareScrap (also re-applied in loadData).
        ScrapDeclaredCheckBox.Enabled = canDeclareScrap()

        If currentUserDbRoles.Contains("Sig_ReworkEngApprover") Then
            GetReadOnlyFeilds()
            PanelDefectiveComponent.Visible = True
            QualityEnable()
        ElseIf currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
            GetReadOnlyFeilds()
            PanelDefectiveComponent.Visible = True
            EnggEnable()
        Else
            PanelDefectiveComponent.Visible = False
        End If

        ' Manual override for boards whose rework is finished but WipStage still carries
        ' '(Rework)'. Added in code (not the Designer), positioned relative to the scan box.
        If currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Or currentUserDbRoles.Contains("Sig_Admin") Then
            btnClearReworkStage.Text = "Clear (Rework) Stage"
            btnClearReworkStage.Location = New Point(txtSerialNb.Left, txtSerialNb.Bottom + 8)
            btnClearReworkStage.Size = New Size(txtSerialNb.Width, 23)
            Me.Controls.Add(btnClearReworkStage)
            btnClearReworkStage.BringToFront()
        End If

    End Sub


    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtSerialNb.Text = UCase(txtSerialNb.Text)
            Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)

            If wipstage.ToLower.Contains("reinsp") Then
                MsgBox("This serial number is pending for Re Inspection", vbInformation)
                txtSerialNb.Clear()
                Exit Sub
            End If

            If mySig.isPendingForDebug(txtSerialNb.Text) Then
                Me.DataSetPPC.Rework.Clear()
                MsgBox("This serial number is pending for Debug", vbInformation)
                txtSerialNb.Clear()
                Exit Sub
            End If
            Dim ReworkLockCount As Integer = 0
            Dim ReworkLockRelease As DataTable = mySig.ReworkLockRelease()
            If ReworkLockRelease.Rows.Count > 0 Then
                ReworkLockCount = Convert.ToInt32(ReworkLockRelease.Rows(0)("Rework_Lock_Release"))
            Else
                ReworkLockCount = 3
            End If
            Dim Location As DataTable
            Dim WorkOrderOpSerialNbID As DataTable
            WorkOrderOpSerialNbID = mySig.Get_WorkOrderOpSerialNbID_new(txtSerialNb.Text)
            If (WorkOrderOpSerialNbID.Rows.Count > 0) Then
                Location = mySig.Get_ReworkLocation(WorkOrderOpSerialNbID.Rows(0)("WorkOrderOpSerialNbID"))
            Else
                Location = mySig.Get_ReworkLocation("123")
            End If
            Dim Reworkcount As DataTable
            If Location.Rows.Count > 0 Then
                If Location.Rows(0)("ComponentLocation").ToString() <> "" Then
                    Reworkcount = mySig.Get_ReworkLocationCount(txtSerialNb.Text, Location.Rows(0)("ComponentLocation"))
                    If Reworkcount.Rows.Count > 0 Then
                        If Reworkcount.Rows(0)("Counts") < ReworkLockCount Then
                            Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
                            Dim Product_type As String
                            Product_type = mySig.getProductTypeForWoNb(woNb)
                            If Product_type.ToString = "Full PTH" Or Product_type.ToString = "Box Build" Then
                                Panel4.Visible = True
                            Else
                                Panel4.Visible = False
                            End If
                            loadData()
                        Else
                            MsgBox("The scanned serial has did the rework for same location more than 3 times", MsgBoxStyle.Information)
                            Exit Sub
                        End If
                    Else
                        Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
                        Dim Product_type As String
                        Product_type = mySig.getProductTypeForWoNb(woNb)
                        If Product_type.ToString = "Full PTH" Or Product_type.ToString = "Box Build" Then
                            Panel4.Visible = True
                        Else
                            Panel4.Visible = False
                        End If
                        loadData()
                    End If
                Else
                    Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
                    Dim Product_type As String
                    Product_type = mySig.getProductTypeForWoNb(woNb)
                    If Product_type.ToString = "Full PTH" Or Product_type.ToString = "Box Build" Then
                        Panel4.Visible = True
                    Else
                        Panel4.Visible = False
                    End If
                    loadData()
                End If
            Else
                Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
                Dim Product_type As String
                Product_type = mySig.getProductTypeForWoNb(woNb)
                If Product_type.ToString = "Full PTH" Or Product_type.ToString = "Box Build" Then
                    Panel4.Visible = True
                Else
                    Panel4.Visible = False
                End If
                loadData()
            End If
        End If
 End Sub

    Private baseTitle As String = Nothing

    ' Shows where a retest-failure board failed, so the user knows it returns there afterwards.
    Private Sub ShowFailedAtNotice()
        If baseTitle Is Nothing Then baseTitle = Me.Text
        Dim failedAt As String = mySig.GetFailedAtStageForSerial(txtSerialNb.Text)
        If failedAt = "" Then
            Me.Text = baseTitle
            Return
        End If
        Me.Text = baseTitle & " - Failed at " & failedAt & " (retest)"
        MsgBox("Serial number " & txtSerialNb.Text & " failed at " & failedAt & " during retest (rejection flow)." & vbCrLf &
               "After rework it returns to " & failedAt & " for retest.", MsgBoxStyle.Information)
    End Sub

    Private Sub loadData()

        If txtSerialNb.TextLength = 0 Then Exit Sub

        Try
            Me.WorkOrderInfoForASerialNbTableAdapter.Fill(Me.DataSetPPC.WorkOrderInfoForASerialNb, txtSerialNb.Text)
        Catch ex As Exception

        End Try
        If Me.WorkOrderOpSerialNbIDTextBox1.TextLength > 0 Then
                Me.ReworkTableAdapter.Fill(Me.DataSetPPC.Rework, CInt(Me.WorkOrderOpSerialNbIDTextBox1.Text))
                ShowFailedAtNotice()
                If ScrapDeclaredCheckBox.Checked = True Then
                    ScrapDeclaredCheckBox.Enabled = False
                Else
                    ScrapDeclaredCheckBox.CheckState = CheckState.Unchecked
                    ScrapDeclaredCheckBox.Enabled = canDeclareScrap()
                End If

                Me.ReworkDescriptionTextBox.Focus()

                SetFluxPartNumberComboBoxData()
                'If ProjectTextBox.Text.Contains("A05") Then
                '    ReworkOut.Visible = True
                '    ReworkStageIn.Visible = True
                'End If
                '' If Not ProjectTextBox.Text.Contains("A05") Then
                Dim ReworkIn As DataTable = New DataTable()
                ReworkIn = mySig.GetReworkINDetails(WorkOrderOpSerialNbIDTextBox1.Text)
                Dim CountRework = ReworkIn.Rows.Count

                If ProductCodeTextBox.Text = "AD4ASOP230009000-A02" And OperationNameTextBox.Text.Contains("FUNCTIONAL") Then
                    ChangeSubAssembly.Visible = True
                End If


            If CountRework = 0 Then
                    If MessageBox.Show("Do you want to do the REWORK STAGE IN.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                        MsgBox("Ensure the location to be reworked is identified with an arrow sticker before staging in the board. Refer assembly drawing during rework and after rework")
                        BackColor = Color.Yellow
                        mySig.UpdateReworkStageIn(WorkOrderOpSerialNbIDTextBox1.Text)
                        MsgBox("STAGE IN done for the serial number.
                            Please do the STAGE OUT within 30 minutes")
                        MsgBox("Please perform localised cleaning before staging out and perform self inspection")
                        BackColor = SystemColors.Control
                        txtSerialNb.Clear()
                    End If
                    Exit Sub
                End If
                ''End If
            Else
                Me.DataSetPPC.Rework.Clear()
                MsgBox("This serial number is not available for rework", vbInformation)
            End If

            If mySig.isPendingForDebug(txtSerialNb.Text) Then
                Me.DataSetPPC.Rework.Clear()
                MsgBox("This serial number is pending for Debug", vbInformation)
            End If

    End Sub

    Private Sub ReworkDescriptionTextBox_TextChanged(sender As Object, e As EventArgs) Handles ReworkDescriptionTextBox.TextChanged
        'Disabled on 16/08/2016, because components received by rework team does not have BAAN label. Need to implement this system before
        'implementing validation

        If (RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place") And ComponentLocationTextBox.Text <> "PCB" Then
            If IgaReceiptNumberTextBox.Text.Trim.Length = 0 Then
                MsgBox("Enter the component traceability details for the replaced component", MsgBoxStyle.Information)
                ReworkDescriptionTextBox.Text = ""
                Exit Sub
            End If
        End If

        If (RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place" Or
                 RepairActionTextBox.Text = "Touch-Up" Or RepairActionTextBox.Text = "Remove" Or RepairActionTextBox.Text = "Reflow") And ComponentLocationTextBox.Text <> "PCB" Then

            If SolderWirePartNumberTextBox.Text.Trim.Length = 0 Then
                MsgBox("Enter the solder wire part number", MsgBoxStyle.Information)
                Exit Sub
            End If

            'If Flux_not_match = -1 Then
            '    MsgBox(String.Format("Select the Flux part number{0}Note: If list is empty please contact Prodcut Engineer", vbLf), MsgBoxStyle.Information)
            '    Exit Sub
            'End If

            If txtfluxPartNo.Text.Trim.Length = 0 Then
                MsgBox("Enter the Flux part Number", MsgBoxStyle.Information)
                Exit Sub
            End If
        End If

        If ReworkDescriptionTextBox.TextLength > 0 Then
            If DebugDateTextBox.TextLength > 0 Then 'If it is a testing failure then do not update rework date. Rework date will be updated only when inspection after rework is completed.
                Me.ReworkDoneByTextBox.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
            Else
                Me.ReworkDoneByTextBox.Text = currentUserName
                Me.ReworkDoneDateTextBox.Text = Now
            End If
        Else
            Me.ReworkDoneByTextBox.Text = ""
            Me.ReworkDoneDateTextBox.Text = ""
        End If
    End Sub

    Private Sub txtScanReplacementComp_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanReplacementComp.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtScanReplacementComp.TextLength > 0 Then
                txtScanReplacementComp.Text = UCase(txtScanReplacementComp.Text)
                markTraceability(txtScanReplacementComp.Text)
                txtScanReplacementComp.Text = ""
            End If
        End If
    End Sub

    Private Sub markTraceability(ByVal ScannedStr As String)
        'Datamatrix format =>
        '   0               1                   2           3                   4                   5                 6
        'PartNUmber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManfacturerPartNumber ! Qty
        Dim dmStrArr() As String 'Datamatrix scanning instead of individual bar code scanning -------------
        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)

        If UBound(dmStrArr) = 0 And dmStrArr(0).Count = 9 And
            (dmStrArr(0).StartsWith("R") Or dmStrArr(0).StartsWith("E")) Then
            IgaReceiptNumberTextBox.Text = dmStrArr(0)
            Return
        End If

        If UBound(dmStrArr) >= 6 Then
            Dim partNbLocated As Boolean = False
            Dim scannedPartNb As String = trimProjectPrefix(dmStrArr(0))
            'Dim scannedPartNb As String = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 3) 'Remove first 3 characters project prefix in BAAN part number
            'If Strings.Left(dmStrArr(0), 4) = "AE01" Then 'Remove first 4 characters project prefix for specific projects
            '    scannedPartNb = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 4)
            'End If
            If ComponentPartNumberTextBox.Text <> "" Then
                If scannedPartNb <> ComponentPartNumberTextBox.Text Then
                    MsgBox("Scanned component part number " & scannedPartNb & " does not match with the required component part number", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If


#Region "MSL Tracking for Rework"
            Dim BaanMSLComponent As DataTable = New DataTable()
                Dim ScannedPart = dmStrArr(0)
                Dim MPN = Trim(dmStrArr(5)).ToUpper()
                'Dim QtyperBoard1 = row.Cells("QtyPerBoard").Value
                'Dim SetNo1 = row.Cells("SetNumber").Value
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

                                    MSLHoursTextBox.Text = MSLDuratuion
                                    MSLCompOtimTextBox.Text = Now
                                    MSLOidTextBox.Text = currentUserName
                                    MsgBox("The component '" & ScannedPart & "' is a MSL component, which is having the MSL Rating '" & MSLRatings & "'. Component opening time has saved.")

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


                IgaReceiptNumberTextBox.Text = dmStrArr(3)
                SupplierLotNumberTextBox.Text = dmStrArr(1)
                ManufacturerPartNumberTextBox.Text = dmStrArr(5)
                ManufacturerDateCodeTextBox.Text = dmStrArr(4)
                Exit Sub
            End If
            If UBound(dmStrArr) = 10 And dmStrArr(0).StartsWith("AD4") Then
            IgaReceiptNumberTextBox.Text = dmStrArr(0)
            IgaReceiptNumberTextBox.Text = dmStrArr(3)
            SupplierLotNumberTextBox.Text = dmStrArr(1)
            ManufacturerPartNumberTextBox.Text = dmStrArr(5)
            ManufacturerDateCodeTextBox.Text = dmStrArr(4)
            Exit Sub
        End If

        'End of datamatrix scanning -------------------
    End Sub

    Private Sub AfterReworkInspectionResultComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles AfterReworkInspectionResultComboBox.SelectedIndexChanged
        If AfterReworkInspectionResultComboBox.SelectedIndex <> -1 Then
            If ReworkDoneByTextBox.TextLength = 0 Then
                MsgBox("Rework not completed", MsgBoxStyle.Information)
                AfterReworkInspectionResultComboBox.SelectedIndex = -1
                Exit Sub
            End If
            AfterReworkInspectedByTextBox.Text = currentUserName
            AfterReworkInspectedDateTextBox.Text = Now
            ReworkBindingSource.EndEdit()
            If AfterReworkInspectionResultComboBox.Text = "Pass" Then
                ReworkDoneDateTextBox.Text = Now
            Else
                ReworkDoneDateTextBox.Text = ""
            End If
        End If
    End Sub

    Private Sub SolderWirePartNumberTextBox_Leave(sender As Object, e As EventArgs) Handles SolderWirePartNumberTextBox.Leave

        If Not SolderWirePartNumberTextBox.Text.Trim.Length = 0 Then

            SolderWirePartNumberTextBox.Text = SolderWirePartNumberTextBox.Text.ToUpper()

            Dim solderWirePartNumber = mySig.GetOptionsForAParameterFromProductMaster(ProductCodeTextBox.Text, "Solder wire Part No.")

            If Not String.IsNullOrEmpty(solderWirePartNumber) Then
                Dim partNumberList = solderWirePartNumber.Split(";")

                For i = 0 To partNumberList.Length - 1

                    Dim a = partNumberList(i)
                    If SolderWirePartNumberTextBox.Text.ToUpper() = partNumberList(i).ToUpper() Then
                        Return
                    End If
                Next
            End If

            SolderWirePartNumberTextBox.Clear()
            MsgBox(String.Format("Solder wire part Number not macthing with the Product Master Data.{0}Please Contact Product Engineer", vbLf))

        End If
    End Sub

    Private Sub ReworkBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles ReworkBindingSource.CurrentChanged
        SetFluxPartNumberComboBoxData()
        If currentUserDbRoles.Contains("Sig_ReworkEngApprover") Then
            If Me.EngineeringInspectionApprovedByTextBox.Text.Length = 0 Then
                Me.EngineeringInspectionResultComboBox.SelectedIndex = -1
            End If
        End If
        If currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
            If Me.QualityInspectionApprovedByTextBox.Text.Length = 0 Then
                Me.QualityInspectionResultComboBox.SelectedIndex = -1
            End If
        End If
        If currentUserDbRoles.Contains("Sig_InspectionAfterRework") Then
            If Me.AfterReworkInspectedByTextBox.Text.Length = 0 Then
                Me.AfterReworkInspectionResultComboBox.SelectedIndex = -1
            End If
        End If
    End Sub

    Private Sub SetFluxPartNumberComboBoxData()

        If RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place" Or
                RepairActionTextBox.Text = "Touch-Up" Or RepairActionTextBox.Text = "Remove" Or RepairActionTextBox.Text = "Reflow" Then

            Dim fluxPartNumberDesc As DataTable = mySig.GetOptionsForAParameterFromProductMaster_Flux(ProductCodeTextBox.Text, "Flux part No.")

            If Not fluxPartNumberDesc.Rows.Count <= 0 Then
                For Each num As DataRow In fluxPartNumberDesc.Rows
                    Dim solderPartNumberDescList = num("AvailableValues").Split(";")
                    For Each Fluxname In solderPartNumberDescList
                        If Not Fluxname = txtfluxPartNo.Text Then
                            Flux_not_match = -1
                        End If
                    Next
                Next
                'FluxPartNumberComboBox.DataSource = solderPartNumberDescList
                'FluxPartNumberComboBox.SelectedIndex = -1
            End If
        End If
    End Sub

    Sub RejectionFlowEntry()

        mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, False)

        ' A failure found at a retest stage returns the board to that stage - no new retest loop.
        If mySig.GetLatestRejectGroupFailedAtStage(CLng(WorkOrderOpSerialNbIDTextBox.Text)) <> "" Then Return

        Dim rejectionFlowSquenceNumbers As Dictionary(Of Long, String) = mySig.GetRejectionFlowSquenceNumberAndWorkOrderId(WorkOrderOpSerialNbIDTextBox.Text)
        Dim rejectionsequencecount As Integer = 0
        Dim rejectionflowstages As New List(Of String)
        For Each kvp As KeyValuePair(Of Long, String) In rejectionFlowSquenceNumbers
            For Each item As String In kvp.Value.Split(";"c)
                If item <> "" Then
                    Dim a = rejectionFlowSquenceNumbers.ElementAt(0).Key
                    Dim b = kvp.Value
                    Dim stage As String = mySig.GetStageForRejectionFlow(rejectionFlowSquenceNumbers.ElementAt(0).Key, item)

                    If Not String.IsNullOrWhiteSpace(stage) Then
                        rejectionflowstages.Add(stage)
                    End If

                    rejectionsequencecount += 1
                End If

            Next
        Next

        Dim allowRejectionflow As Boolean = True

        If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", ProjectTextBox.Text) Then
            For Each stage In rejectionflowstages
                If stage.ToUpper().Contains("CLEANING") Then
                    allowRejectionflow = False
                    Exit For
                End If
            Next
        End If

        If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", ProjectTextBox.Text) And (ProjectTextBox.Text.Contains("Lam Research") And rejectionsequencecount >= 1 And RepairActionTextBox.Text = "SOLDER TOUCHUP") Then
            allowRejectionflow = True
        ElseIf mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", ProjectTextBox.Text) And rejectionsequencecount >= 1 And RepairActionTextBox.Text <> "SOLDER TOUCHUP" And (StageTextBox.Text.Contains("DOCK AUDIT") Or StageTextBox.Text.Contains("FINAL VISUAL INSPECTION")) Then
            allowRejectionflow = False
        End If


        If allowRejectionflow Then
            Dim listRepairActions = mySig.GetRepairActions(WorkOrderOpSerialNbIDTextBox.Text)
            'Dim rejectionFlowSquenceNumbers = mySig.GetRejectionFlowSquenceNumberAndWorkOrderId(WorkOrderOpSerialNbIDTextBox.Text)
            If rejectionFlowSquenceNumbers.Count = 1 Then
                If Not String.IsNullOrEmpty(rejectionFlowSquenceNumbers.ElementAt(0).Value) Then
                    If rejectionFlowSquenceNumbers.ElementAt(0).Value = "MT" Then

                        If listRepairActions.Contains("Remove") Or listRepairActions.Contains("Replace") Or
                            listRepairActions.Contains("Place") Or listRepairActions.Contains("REPROGRAMMING") Or
                            listRepairActions.Contains("TRACK OPEN") Or listRepairActions.Contains("CAPACITOR DISCAHRGE") Or listRepairActions.Contains("ECN Component Rework") Then
                            RejectionflowEntryDetails()
                        End If

                    Else
                        If ProductCodeTextBox.Text.Contains("T06") Then
                            If listRepairActions.Contains("Remove") Or listRepairActions.Contains("Replace") Or
                            listRepairActions.Contains("Place") Or listRepairActions.Contains("Re flow") Or listRepairActions.Contains("REPROGRAMMING") Or listRepairActions.Contains("TRACK OPEN") Then
                                RejectionflowEntryDetails()
                            End If
                        ElseIf ProductCodeTextBox.Text.Contains("IN1NGR_MB_B.4.1") Then
                            RejectionflowEntryDetails()
                        Else
                            If listRepairActions.Contains("Remove") Or listRepairActions.Contains("Replace") Or listRepairActions.Contains("Touch-Up") Or
                           listRepairActions.Contains("Place") Or listRepairActions.Contains("Re flow") Or listRepairActions.Contains("REPROGRAMMING") Or listRepairActions.Contains("TRACK OPEN") Or listRepairActions.Contains("SOLDER TOUCHUP") Then
                                RejectionflowEntryDetails()
                            End If
                        End If
                    End If
                End If
            End If
        End If

    End Sub
    Sub RejectionflowEntryDetails()

        Dim rejectionFlowSquenceNumbers = mySig.GetRejectionFlowSquenceNumberAndWorkOrderId(WorkOrderOpSerialNbIDTextBox.Text)
        Dim rejectionFlowStage
        If rejectionFlowSquenceNumbers.Count = 1 Then

            If Not String.IsNullOrEmpty(rejectionFlowSquenceNumbers.ElementAt(0).Value) Then

                If rejectionFlowSquenceNumbers.ElementAt(0).Value = "MT" Then

                    mySig.InsertStageForMT(WorkOrderOpSerialNbIDTextBox.Text, SerialNumberTextBox.Text)
                    rejectionFlowStage = "MT"
                Else
                    For Each rejectionFlowSquenceNumber In rejectionFlowSquenceNumbers.ElementAt(0).Value.Split(";")

                        Dim stage = mySig.GetStageForRejectionFlow(rejectionFlowSquenceNumbers.ElementAt(0).Key, rejectionFlowSquenceNumber)

                        If Not String.IsNullOrWhiteSpace(stage) Then
                            mySig.InsertStageForRejectionFlow(WorkOrderOpSerialNbIDTextBox.Text, stage, SerialNumberTextBox.Text)
                        End If

                    Next
                    rejectionFlowStage = mySig.GetRejectionFlowStageForId(mySig.GetRejectionFlowId(SerialNumberTextBox.Text))

                End If

                mySig.UpdateWipStageForRejectionFlow(SerialNumberTextBox.Text, rejectionFlowStage)

            End If
        End If
    End Sub
    Private Sub txtfluxPartNo_Leave(sender As Object, e As EventArgs) Handles txtfluxPartNo.Leave
        If RepairActionTextBox.Text = "Replace" Or RepairActionTextBox.Text = "Place" Or
                 RepairActionTextBox.Text = "Touch-Up" Or RepairActionTextBox.Text = "Remove" Or RepairActionTextBox.Text = "Reflow" Then
            Dim flag = 0
            Dim fluxPartNumberDesc As DataTable = mySig.GetOptionsForAParameterFromProductMaster_Flux(ProductCodeTextBox.Text, "Flux part No.")
            txtfluxPartNo.Text = txtfluxPartNo.Text.ToUpper()
            If Not fluxPartNumberDesc.Rows.Count <= 0 Then
                For Each num As DataRow In fluxPartNumberDesc.Rows
                    Dim solderPartNumberDescList = num("AvailableValues").Split(";")
                    For Each Fluxname In solderPartNumberDescList
                        If Fluxname.ToString().ToUpper() = txtfluxPartNo.Text.ToUpper() Then
                            GoTo jump
                        End If
                        flag = 1
                    Next
                Next
                If flag = 1 Then
                    MsgBox("Flux part Number not macthing with the Product Master Data", MsgBoxStyle.Information)
                    txtfluxPartNo.Clear()
                    Exit Sub
                End If
jump:
                'FluxPartNumberComboBox.DataSource = solderPartNumberDescList
                'FluxPartNumberComboBox.SelectedIndex = -1
            End If '
        End If
    End Sub


    Private Sub ReworkOut_Click(sender As Object, e As EventArgs) Handles ReworkOut.Click
        If ProjectTextBox.Text.Contains("A05") Then
            If Environment.MachineName.ToUpper() = "SHREYASJ-L91MY17" Then
                If ReworkDescriptionTextBox.Text = "" Then
                    MsgBox("Please Enter Rework Description to stage out Parameters")
                    Exit Sub
                End If
                Dim Chemistry As DataTable = New DataTable()
                Chemistry = mySig.GetProductCodeChem(ProductCodeTextBox.Text)
                Dim CountChemestry = Chemistry.Rows.Count
                If CountChemestry > 0 Then
                    Try
                        Dim Chem As String = Chemistry.Rows(0)("Chemestry")
                        If Chem = "Clean" And ProjectTextBox.Text.Contains("A05") Then
                            Dim ReworkStagInTime As DataTable = New DataTable()
                            ReworkStagInTime = mySig.GetReworkINDate(WorkOrderOpSerialNbIDTextBox1.Text)
                            Dim CountRework = ReworkStagInTime.Rows.Count
                            If CountRework > 0 Then
                                Try
                                    Dim ReworkStagIn As DateTime = ReworkStagInTime.Rows(0)("ReworkInDate")
                                    Dim ReworkExpiryDate As DateTime = ReworkStagIn.AddMinutes(45)
                                    If Not ReworkExpiryDate.Subtract(Now).TotalMinutes > 0 Then
                                        BackColor = Color.Red
                                        MsgBox("The Serial Number " & SerialNumberTextBox.Text & " 45 minutes time has being expired. Please contact Quality")
                                        BackColor = SystemColors.Control
                                        txtSerialNb.Clear()
                                        Exit Sub
                                    End If
                                Catch ex As Exception
                                    MsgBox("Please do the REWORK STAGE IN")
                                    txtSerialNb.Clear()
                                    Exit Sub
                                End Try
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox("Please contact Product Enginer to maintain Clean or No Clean")
                        Exit Sub
                    End Try
                End If
            Else
                MsgBox("Please use Rework Stage Out System To Stage Out The serial No ")
                Exit Sub
            End If
        End If
        saveData()
    End Sub

    Private Sub ReworkStageIn_Click_1(sender As Object, e As EventArgs) Handles ReworkStageIn.Click
        If ProjectTextBox.Text.Contains("A05") And Environment.MachineName.ToUpper() = "CENDTP815" Then
            If SolderWirePartNumberTextBox.Text = "" And SolderWireGRNTextBox.Text = "" And txtfluxPartNo.Text = "" Then
                MsgBox("Please Enter The Required Parameters")
                Exit Sub
            End If


            If Not ReworkDescriptionTextBox.Text = "" Then
                MsgBox("Rework Description Need to add after Stage In")
                Exit Sub
            End If


            If ProjectTextBox.Text.StartsWith("R") Then
                If RepairActionTextBox.Text = "Remove" Or RepairActionTextBox.Text = "Replace" Then
                    If ManufacturerDateCodeTextBox.Text = "" Or IgaReceiptNumberTextBox.Text = "" Or ManufacturerPartNumberTextBox.Text = "" Then
                        MsgBox("Please Enter Date Code for New Modified Component")
                        Exit Sub
                    End If
                End If
            End If
            Me.Validate()
            Me.ReworkBindingSource.EndEdit()
            Me.ReworkTableAdapter.Update(Me.DataSetPPC.Rework)
            If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
                If mySig.isPendingForRework(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) = False Then
                    If Me.ScrapDeclaredCheckBox.CheckState = CheckState.Checked Then
                        ' Scrap already confirmed when the user ticked the checkbox.
                        mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, True)
                    Else
                        mySig.clearReworkWipStage(Me.SerialNumberTextBox.Text, False)
                        RejectionFlowEntry()
                    End If
                    Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
                    Me.DataSetPPC.Rework.Clear()
                    txtSerialNb.Clear()
                    txtfluxPartNo.Clear()
                End If
            End If

            Dim ReworkIn As DataTable = New DataTable()
            ReworkIn = mySig.GetReworkINDetails(WorkOrderOpSerialNbIDTextBox1.Text)
            Dim CountRework = ReworkIn.Rows.Count
            If CountRework = 0 Then
                If MessageBox.Show("Do you want to do the REWORK STAGE IN.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                    ReworkDescriptionTextBox.Enabled = True
                    BackColor = Color.Yellow
                    mySig.UpdateReworkStageIn(WorkOrderOpSerialNbIDTextBox1.Text)
                    MsgBox("STAGE IN done for the serial number.
                            Please do the STAGE OUT within 30 minutes")
                    MsgBox("Please perform localised cleaning before staging out and perform self inspection")
                    BackColor = SystemColors.Control
                    txtSerialNb.Clear()
                    Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
                    Me.DataSetPPC.Rework.Clear()
                    txtfluxPartNo.Clear()
                End If
                Exit Sub
            End If
        Else
            MsgBox("Please use Rework Stage In System To Stage In The serial No ")
            Exit Sub
        End If
    End Sub

    Private Sub ChangeSubAssembly_Click(sender As Object, e As EventArgs) Handles ChangeSubAssembly.Click
        Dim obj As New FormChangeSubassemblyInRework
        obj.StringPass = SerialNumberTextBox.Text
        obj.Show()
    End Sub

    Private Sub QualityInspectionRemarksLabel_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub EngineeringInspectionResultComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles EngineeringInspectionResultComboBox.SelectedIndexChanged


        If EngineeringInspectionResultComboBox.SelectedIndex <> -1 Then
            If currentUserDbRoles.Contains("Sig_ReworkEngApprover") Then
                Me.EngineeringInspectionApprovedByTextBox.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                commitReworkRowAndClearWipStage()
            Else
                EnggEnable()
            End If
        End If

    End Sub

    Private Sub QualityInspectionResultComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles QualityInspectionResultComboBox.SelectedIndexChanged

        If QualityInspectionResultComboBox.SelectedIndex <> -1 Then
            If currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
                Me.QualityInspectionApprovedByTextBox.Text = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
                commitReworkRowAndClearWipStage()
            Else
                QualityEnable()
            End If
        End If
    End Sub
    Public Sub GetReadOnlyFeilds()
        SolderWirePartNumberTextBox.ReadOnly = True
        SolderWireGRNTextBox.ReadOnly = True
        txtfluxPartNo.ReadOnly = True
        FluxGRNTextBox.ReadOnly = True
        IgaReceiptNumberTextBox.ReadOnly = True
        SupplierLotNumberTextBox.ReadOnly = True
        ManufacturerPartNumberTextBox.ReadOnly = True
        ManufacturerDateCodeTextBox.ReadOnly = True
        'ReworkDescriptionTextBox.ReadOnly = True
    End Sub
    Public Sub EnggEnable()
        EngineeringInspectionResultComboBox.Enabled = False
        EngineeringInspectionRemarksTextBox.Enabled = False
        EngineeringInspectionApprovedByTextBox.Enabled = False
    End Sub
    Public Sub QualityEnable()
        QualityInspectionApprovedByTextBox.Enabled = False
        QualityInspectionRemarksTextBox.Enabled = False
        QualityInspectionResultComboBox.Enabled = False
    End Sub

    Private Sub lnkChecklist_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkChecklist.LinkClicked
        Dim obj As New FrmReworkChecklist

        obj.Show()
    End Sub

    Private Sub btnClearReworkStage_Click(sender As Object, e As EventArgs) Handles btnClearReworkStage.Click
        Dim serial As String = txtSerialNb.Text.Trim().ToUpper()
        If serial = "" Then serial = SerialNumberTextBox.Text.Trim()
        If serial = "" Then
            MsgBox("Scan the serial number first.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim wipStage As String = Convert.ToString(mySig.getWipStageForASerialNb(serial))
        If Not wipStage.Contains("(Rework)") Then
            MsgBox("Serial " & serial & " is not in Rework (current stage: '" & wipStage & "').", MsgBoxStyle.Information)
            Return
        End If

        If mySig.HasOpenReworkRejection(serial) Then
            MsgBox("Rework is still pending for " & serial & " - at least one defect has no rework completion recorded." & vbCrLf &
                   "Complete it through the normal rework flow instead.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim reason As String = InputBox("Reason for manually clearing (Rework) from " & serial & ":", "Clear (Rework) Stage").Trim()
        If reason = "" Then
            MsgBox("A reason is required.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim newStage As String = wipStage.Replace(" (Rework)", "").Replace("(Rework)", "")
        If MsgBox("Change WipStage for " & serial & vbCrLf & vbCrLf &
                  "From: " & wipStage & vbCrLf & "To:   " & newStage & vbCrLf & vbCrLf & "Continue?",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question) <> MsgBoxResult.Yes Then Return

        ' BlockedUnblockedSerialNumbers.Remarks is varchar(250) - overrunning it throws. Use
        ' Substring, not Left(): inside a Form, Left resolves to Control.Left.
        Dim remark As String = "From '" & wipStage & "' - " & reason
        If remark.Length > 250 Then remark = remark.Substring(0, 250)

        Try
            mySig.clearReworkWipStage(serial, False)
            mySig.InsertBlockedUnblockedSN(New List(Of String) From {serial}, "REWORK STAGE CLEAR", currentUserName, remark)
        Catch ex As Exception
            MsgBox("Failed to clear (Rework) for " & serial & ": " & ex.Message, MsgBoxStyle.Critical)
            Return
        End Try

        MsgBox("Stage updated for " & serial & ": " & Convert.ToString(mySig.getWipStageForASerialNb(serial)), MsgBoxStyle.Information)
        Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
        Me.DataSetPPC.Rework.Clear()
        txtSerialNb.Clear()
    End Sub


End Class