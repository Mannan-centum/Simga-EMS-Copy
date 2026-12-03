Imports System.IO
Imports System
Imports System.Text
Imports DomainLoginInAppication
Imports System.Text.RegularExpressions
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.parser
Imports System.Configuration
Imports System.Data.OleDb
Imports OfficeOpenXml
Imports PdfiumViewer
Imports Path = System.IO.Path

Public Class FrmStageOut

    Dim mySig As New SigmaDataHandler

    Dim myBaan As New baanLiveDbHandler

    Dim mailer As New Mailer

    Dim bandb As New baanTestDbHandler

    Dim selectedPDFpath As String = ""
    ' Cached per-page text for the serviceability-tag PDFs, built once per selected folder so each
    ' print is an in-memory lookup instead of re-parsing every page of every PDF (see btnPrint_Click).
    Dim servicableTagIndex As New List(Of ServicableTagPdf)
    Dim servicableTagIndexedPath As String = ""
    Dim servicableTagIndexSignature As String = ""
    Dim OutputPath As String = ""

    Dim WithEvents myScanner As New clsSymbolScanner
    Delegate Sub SetTextCallback(ByVal [text] As String)
    Dim ScannerComOpened As Boolean
    Dim productId_d As String
    Dim nbBoardsPerPanel As Long = -1
    Dim SerialNb As String = "0"
    Dim nbPriStages As Long
    Dim stgGroup As String = ""
    Dim Sn As String
    Shared SL As String
    Dim isFirstScan As Boolean = True
    Dim workorder As String
    Dim firstScanedSerailNumber As String = String.Empty
    Dim AllPartNumberDateCodesValidated As ValidationStatus = ValidationStatus.NotChecked
    Dim IonicTestResult As BatchProcess = BatchProcess.NA
    Dim autolinestop As New List(Of String)
    Dim lastdefect As String = ""
    Dim continuesdefectcount As Integer = 0
    Dim customerSerialNumber As String = ""
    Dim panelNumbersForCurrentWorkOrder As New HashSet(Of Integer)
    Public serialnumbersforapanelnumber As New Dictionary(Of Long, List(Of String))
    Dim defectDetailsfrozen As New List(Of DefectDetails)
    Dim lpmparamsBuffer As New Dictionary(Of String, String)
    Dim idleMonitorEnabledForScan As Boolean = False
    Dim idleMonitorProduct As String = ""

    'PCB batch traceability — the batch currently being baked at 'PCB BAKING IN'. Held only as a
    'convenience; the authoritative count always comes from Tbl_PcbBakingSerial, so a mid-batch
    'restart or shift change resumes correctly instead of silently restarting the qty ceiling.
    Dim pcbBatchId As Long = 0

    'Face authentication — required per project+stage via Tbl_ProgramSpecifics
    '("FrmStageOut" / "EnableFaceAuth"). Presence comes from the local face-app
    'beacon file; clsFaceAuth turns it into Green/Amber/Red.
    Private faceAuth As New clsFaceAuth
    Private faceAuthRequired As Boolean = False
    Private lastFaceState As clsFaceAuth.FaceState = clsFaceAuth.FaceState.Amber
    Private WithEvents FaceAuthTimer As New System.Windows.Forms.Timer
    Private faceIndicator As New FaceAuthIndicator
    Private Sub FrmStageOut_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        mySig.CloseConnection()
        If ScannerComOpened = True Then myScanner.ClosePort()
        faceAuth.StopScan() 'form closing -> beacon idles + releases the camera
    End Sub

    Private Sub resetIdleTimer()
        Timer1.Enabled = False
        Timer1.Enabled = True
    End Sub

    Private Sub FrmStageOut_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Interval = 600000 '10 Min
        Timer1.Enabled = True
        ESig_TopPriorityWorkOrdersDataGridView.Visible = False
        Label10.Visible = False
        'SerialNb = txtSerialNb.Text
        Sn = txtSerialNb.Text
        'Me.ESig_TopPriorityWorkOrdersTableAdapter.Fill(Me.DataSetPlanning.eSig_TopPriorityWorkOrders)
        Me.DefectCodesListTableAdapter.Fill(Me.DataSetPPC.DefectCodesList)
        Me.RepairActionListTableAdapter.Fill(Me.DataSetPPC.RepairActionList)
        Me.TechnologyListTableAdapter.Fill(Me.DataSetPPC.TechnologyList)
        Me.DefectTypesListTableAdapter.Fill(Me.DataSetPPC.DefectTypesList)
        'Me.WorkOrderOpSerialNbRejectionsTableAdapter.Fill(Me.DataSetPPC.WorkOrderOpSerialNbRejections)

        Me.ProductListTableAdapter.Fill(Me.DataSetPPC.ProductList)
        Me.Text = "Stage Out - " & bookingStage & " (User: " & currentUserName & ")"

        Me.cmbProducts.SelectedIndex = -1
        Me.cmbDefectType.SelectedIndex = -1
        Me.TechnologyComboBox.SelectedIndex = -1
        Me.RepairActionComboBox.SelectedIndex = -1

        mySig.OpenConnection()

        currentUserDbRoles = mySig.GetCommaSeperatedDbRoles()

        If Not (bookingStage.ToLower.Contains("inspection") Or bookingStage.ToLower.Contains("pri")) Then
            cmbNotSerialNumber.Visible = True
            TxtPanelID.Visible = True
        Else
            cmbNotSerialNumber.Visible = False
            TxtPanelID.Visible = False

        End If

        statusListBox.DrawMode = DrawMode.OwnerDrawFixed
        Me.AutoScroll = True

        Try
            myScanner.OpenPort("COM" & CStr(ScannerComPortNb))
            ScannerComOpened = True
        Catch ex As Exception
            ScannerComOpened = False
            Logger.WriteException(ex.Message, "Error in opening Scanner COM port no. " & ScannerComPortNb)
            'MsgBox("Error in opening Scanner COM Port No. " & ScannerComPortNb & ". Please check if any application is kept open which use scanner.")
        End Try

        MACIDlSpecificControlsVisible(False)
        TextBox1.ReadOnly = True


        If currentUserDbRoles.Contains("Sig_Copypasteenable") Then
            txtSerialNb.ShortcutsEnabled = True
        End If

        cleaningtext.Visible = False

        boarcount.Visible = False

        txtfileupload.Visible = False

        btnchooseFile.Visible = False

        btnPrint.Visible = False

        txtprintserialnumber.Visible = False

        'Face auth status pill — sits in the free strip right of the serial
        'number box (x 390-670, y 105-150 is empty on every stage variant),
        'next to where the operator scans. Hidden until a face-auth stage is
        'selected in stageSelectionTrigger.
        faceIndicator.Location = New Point(330, 108)
        Me.Controls.Add(faceIndicator)
        faceIndicator.BringToFront()
        faceIndicator.Visible = False
        FaceAuthTimer.Interval = 2000 'read the beacon file every 2 seconds so
                                      'controls unlock quickly when the operator
                                      'looks back at the camera

    End Sub

    Private Sub cmbProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProducts.SelectedIndexChanged
        If cmbProducts.SelectedIndex >= 0 Then
            Me.DataSetPPC.StagesForAWorkOrder.Clear()
            Me.WoNumbersForPrdIDTableAdapter.Fill(Me.DataSetPPC.WoNumbersForPrdID, CInt(cmbProducts.SelectedValue))
            Me.cmbWoNb.SelectedIndex = -1
            'Me.cmbWoNb.DroppedDown = True
            'Me.cmbWoNb.Focus()

            ' FINAL VISUAL INSPECTION 3 is hidden as an "inspection" stage at form load, but for the
            ' Inito NG products it is IWR-only, so the operator needs the IWR Number / Panel controls.
            ' Gate on the selected product (unknown at form load) so other products with FVI-3 are not affected.
            If bookingStage.ToUpper().Contains("FINAL VISUAL INSPECTION 3") Then
                Dim ngSel As String = cmbProducts.Text.ToUpper()
                If ngSel.Contains("IN1NG000-020_A") OrElse ngSel.Contains("IN1NG000-031_A") OrElse
                   ngSel.Contains("IN1NG000-021_D") OrElse ngSel.Contains("IN1NG000-037_A") OrElse
                   ngSel.Contains("IN1NG000-038_A") Then
                    cmbNotSerialNumber.Visible = True
                    TxtPanelID.Visible = True
                End If
            End If
        End If
    End Sub

    Private Sub cmbWoNb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbWoNb.SelectedIndexChanged
        If cmbWoNb.SelectedIndex >= 0 Then
            Me.StagesForAWorkOrderTableAdapter.Fill(Me.DataSetPPC.StagesForAWorkOrder, cmbWoNb.Text, bookingStage.ToString().Trim())
            If Me.StagesForAWorkOrderBindingSource.Count >= 1 Then
                Me.cmbStage.SelectedIndex = 0
                stageSelectionTrigger()
            Else
                addStatus("Stage '" & bookingStage & "' not available for product '" & cmbProducts.Text & "'", True)
                cmbStage.SelectedIndex = -1
                cmbWoNb.SelectedIndex = -1
                cmbProducts.SelectedIndex = -1
                txtSerialNb.Text = ""
                txtSerialNb.Focus()
            End If
            'Me.cmbStage.SelectedIndex = -1
            'Me.cmbStage.DroppedDown = True
            'Me.cmbStage.Focus()
            If txtPanelNb.Visible = True Then
                panelNumbersForCurrentWorkOrder = mySig.GetPanelNumbesForWoID(cmbWoNb.SelectedValue)
            End If
            CheckBoxFreze.CheckState = CheckState.Unchecked
            defectDetailsfrozen.Clear()
        End If
    End Sub

    Private Sub cmbStage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStage.SelectedIndexChanged
        'Drop the cached PCB batch on any stage change. ResolvePcbBakingBatch re-reads the work
        'order's open batch from the DB on the next scan anyway, so this is only to make sure a
        'batch can never be carried across into a different stage's booking.
        pcbBatchId = 0

#Region "Old"


        'If cmbStage.SelectedIndex >= 0 Then
        '    Dim selectedStageList As New List(Of String)
        '    selectedStageList = Split(cmbStage.Text, "-").ToList
        '    Dim selectedOpSeqNb As String = selectedStageList(0)
        '    Dim selectedStage As String = cmbStage.Text.Replace(selectedOpSeqNb & "-", "")

        '    Dim selectedProjectArr() As String = Split(cmbProducts.Text, "  --  ")
        '    Dim selectedProject As String = selectedProjectArr(1)

        '    Me.OperationSubAssembliesListTableAdapter.Fill(Me.DataSetPPC.OperationSubAssembliesList,
        '                                                   CInt(Me.cmbProducts.SelectedValue), CInt(selectedOpSeqNb))
        '    If OperationSubAssembliesListBindingSource.Count > 0 Then
        '        OperationSubAssembliesListDataGridView.Visible = True
        '        OperationSubAssembliesListDataGridView.Columns("SubAssemblyPattern").Visible = False
        '    Else
        '        OperationSubAssembliesListDataGridView.Visible = False
        '    End If


        '    'Dim authorisedStagesList As New List(Of String)
        '    'authorisedStagesList = Split(currentUserDbRoles, ";").ToList

        '    'Dim authorised As Boolean = False
        '    'For i = 0 To authorisedStagesList.Count - 1
        '    '    If authorisedStagesList(i).Contains("Sig_Stage") Then
        '    '        If selectedStage = authorisedStagesList(i).Replace("Sig_Stage_", "") Then
        '    '            authorised = True
        '    '            Exit For
        '    '        End If
        '    '    End If
        '    'Next

        '    Dim authorised As Boolean = False
        '    For i = 0 To authorisedProjects.Count - 1
        '        If selectedProject = authorisedProjects(i) Then
        '            authorised = True
        '        End If
        '    Next
        '    If authorised = False Then
        '        MsgBox("You are not authorised for project '" & selectedProject & "'", MsgBoxStyle.Information)
        '        Me.cmbStage.SelectedIndex = -1
        '        Exit Sub
        '    End If

        '    authorised = False
        '    For i = 0 To authorisedStages.Count - 1
        '        If selectedStage = authorisedStages(i) Then
        '            authorised = True
        '        End If
        '    Next
        '    If authorised = False Then
        '        MsgBox("You are not authorised for stage '" & selectedStage & "'", MsgBoxStyle.Information)
        '        Me.cmbStage.SelectedIndex = -1
        '        Exit Sub
        '    End If

        '    'Prompt for panel number if it is a 'STAGE IN' operation and if panel numbers are created
        '    If cmbStage.Text.Contains("STAGE IN") Then
        '        If mySig.isPanelNbsCreated(cmbWoNb.SelectedValue) Then
        '            LabelPanelNb.Visible = True
        '            txtPanelNb.Visible = True
        '            txtPanelNb.Text = ""
        '            nbBoardsPerPanel = mySig.getNbBoardsPerPanelForWoNb(cmbWoNb.Text)
        '        End If
        '    Else
        '        LabelPanelNb.Visible = False
        '        txtPanelNb.Text = ""
        '        txtPanelNb.Visible = False
        '        nbBoardsPerPanel = -1
        '    End If

        '    'Check if PRI top and bottom is available for this product to validate traceability linking
        '    If cmbStage.Text.Contains("PRI TOP") Or cmbStage.Text.Contains("PRI BOT") Then
        '        nbPriStages = mySig.getNumberOfPriStagesForAPrdId(CLng(Me.cmbProducts.SelectedValue))
        '    End If

        '    'Get the stage group to check if it is a TEST group. Rejection from TEST stages will move to 'Debug' instead of 'Rework'
        '    stgGroup = mySig.getStageGroupForWoOpId(CLng(cmbStage.SelectedValue))
        '    If Panel1.Visible = True Then
        '        If stgGroup.Contains("TEST") Then
        '            PanelRepairAction.Visible = False
        '        Else
        '            PanelRepairAction.Visible = True
        '        End If
        '    End If

        '    updateWipQty()
        'End If
#End Region
        stageSelectionTrigger()
    End Sub

    Private Sub stageSelectionTrigger()

        stageOhmConfig = Nothing ' re-read for the newly selected stage in AddStageOhmMeasurementRows

        If cmbStage.SelectedIndex >= 0 Then
            Dim selectedStageList As New List(Of String)
            selectedStageList = Split(cmbStage.Text, "-").ToList
            Dim selectedOpSeqNb As String = selectedStageList(0)
            Dim selectedStage As String = cmbStage.Text.Replace(selectedOpSeqNb & "-", "")
            SL = txtSerialNb.Text
            Dim selectedProjectArr() As String = Split(cmbProducts.Text, "  --  ")
            Dim selectedProject As String = selectedProjectArr(1)

            Me.OperationSubAssembliesListTableAdapter.Fill(Me.DataSetPPC.OperationSubAssembliesList,
                                                           CInt(Me.cmbProducts.SelectedValue), CInt(selectedOpSeqNb))
            If OperationSubAssembliesListBindingSource.Count > 0 Then
                OperationSubAssembliesListDataGridView.Visible = True
                OperationSubAssembliesListDataGridView.Columns("SubAssemblyPattern").Visible = False
            Else
                OperationSubAssembliesListDataGridView.Visible = False
            End If

            'Load SICs for the stage - 28/06/2017
            Me.OperationSIC_ListTableAdapter.Fill(Me.DataSetPPC.OperationSIC_List,
                                                  CInt(Me.cmbProducts.SelectedValue), CInt(selectedOpSeqNb))
            If OperationSIC_ListBindingSource.Count > 0 Then
                OperationSIC_ListDataGridView.Visible = True
                OperationSIC_ListDataGridView.Columns("SIC_Link").Visible = False
            Else
                OperationSIC_ListDataGridView.Visible = False
            End If

            CheckBoxFreze.CheckState = CheckState.Unchecked
            defectDetailsfrozen.Clear()

            'Fill process parameters grid view
            'Me.OperationParametersListTableAdapter.Fill(Me.DataSetPPC.OperationParametersList,
            '                                   CInt(Me.cmbProducts.SelectedValue), CInt(selectedOpSeqNb))

            '2.0.0.56 - 09/05/2017
            'Process parameters for an operation is selected from ParametersMaster table instead of product master.
            'This is done to ensure that process parameters are prompted while stage booking even if it is not 
            'configured by mistake in product master. It also avoids the need to configure process parameters for 
            'each product in product master.

            Me.OperationParametersListTableAdapter.Fill(Me.DataSetPPC.OperationParametersList, selectedStage)

            ' Chemical cleaning - append the chemical checklist + approval details (CentumEMS) for any product.
            If cmbStage.Text.Contains("CHEMICAL CLEANING") Then
                Dim chemModel As String = cmbProducts.Text
                If chemModel.Contains("(") Then chemModel = chemModel.Substring(0, chemModel.IndexOf("(")).Trim()

                Dim chkParams As List(Of KeyValuePair(Of String, String)) = mySig.GetChemicalChecklistParams(chemModel)
                If chkParams.Count > 0 Then
                    Dim dtChk As DataTable = Me.DataSetPPC.OperationParametersList.Copy()
                    If Not dtChk.Columns.Contains("ParameterName") Then dtChk.Columns.Add("ParameterName", GetType(String))
                    If Not dtChk.Columns.Contains("ParameterValue") Then dtChk.Columns.Add("ParameterValue", GetType(String))
                    For Each kvp As KeyValuePair(Of String, String) In chkParams
                        Dim newRow As DataRow = dtChk.NewRow()
                        newRow("ParameterName") = kvp.Key
                        dtChk.Rows.Add(newRow)
                    Next
                    Me.OperationParametersListDataGridView.DataSource = dtChk
                    Me.DataSetPPC.OperationParametersList.Merge(dtChk)
                    ' Values are filled at serial-scan time (the grid is rebound after this point).
                End If
            End If

            If mySig.getProgramSpecifics("FrmStageout", "ServicetagEnabled", SNbdata(5), bookingStage) And bookingStage.Contains("SERVICABILITY TAG") Then
                btnPrint.Visible = True
                btnchooseFile.Visible = True
                txtfileupload.Visible = True
                txtprintserialnumber.Visible = True

                txtprintserialnumber.Text = txtSerialNb.Text
            End If


            If SNbdata.Count > 0 Then
                If mySig.getProgramSpecifics("FrmStageOut", "EnablePanelforProjectandStage", bookingStage, SNbdata(5)) Then
                    cmbNotSerialNumber.Visible = True
                    TxtPanelID.Visible = True
                End If
            End If
            'If mySig.getProgramSpecifics("FrmStageout", "EnableStencil", SNbdata(1), "none") And bookingStage = "STAGE IN" Then
            '    Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()

            '    Dim newRow1 As DataRow = dt.NewRow()
            '    newRow1("ParameterName") = "Stencil Tooling code"
            '    dt.Rows.Add(newRow1)

            '    Dim newRow2 As DataRow = dt.NewRow()
            '    newRow2("ParameterName") = "Squeegee Tooling code"
            '    dt.Rows.Add(newRow2)

            '    Me.OperationParametersListDataGridView.DataSource = dt
            '    Me.DataSetPPC.OperationParametersList.Merge(dt)
            'ElseIf mySig.getProgramSpecifics("FrmStageout", "Enablecheksum", SNbdata(1), "PROGRAMMING LABEL PLACEMENT") And bookingStage = "PROGRAMMING LABEL PLACEMENT" Then
            '    Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()

            '    Dim newRow1 As DataRow = dt.NewRow()
            '    newRow1("ParameterName") = "Checksum"
            '    dt.Rows.Add(newRow1)

            '    Me.OperationParametersListDataGridView.DataSource = dt
            '    Me.DataSetPPC.OperationParametersList.Merge(dt)
            'End If

            If currentUserDbRoles.Contains("Sig_Copypasteenable") Or mySig.getProgramSpecifics("FrmStageout", "EnableCopyPaste", SNbdata(1), "none") Then
                txtSerialNb.ShortcutsEnabled = True
            Else
                txtSerialNb.ShortcutsEnabled = False
            End If
            If mySig.getProgramSpecifics("FrmStageOut", "stageSelectionTrigger", currentUserName, "AllowDummyWorkOrderStageOut") Then
                If Not cmbWoNb.Text.StartsWith("DUM") Then
                    MsgBox($"You are not authorised to perform operation on production work order",
                       MsgBoxStyle.Exclamation)
                    cmbStage.SelectedIndex = -1
                    Return
                End If
            End If

            If bookingStage.Contains("FINAL VISUAL INSPECTION 1") And SNbdata(1).Contains("IN1NGR_MB") Then
                cmbNotSerialNumber.Visible = True
                TxtPanelID.Visible = True
            End If
            'If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedProject) And (SNbdata(4).Contains("MACHINE D1 WATER CLEANING 1") Or SNbdata(4).Contains("MACHINE D1 WATER CLEANING 2") Or SNbdata(4).Contains("MACHINE D1 WATER CLEANING 3")) Then

            '    If mySig.IsCleaningSerialNumberLinked(txtSerialNb.Text, SNbdata(4)) = 0 Then
            '        MessageBox.Show("Scanned Serial Number " & txtSerialNb.Text & " is not linked Kindly check")
            '        Exit Sub
            '    End If
            'End If
            'to Load cleaning machine paramterlist
            If (mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(1), bookingStage)) Then
                If (mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(1), bookingStage)) Then

                    Using dvImpersonator As New dvImpersonator()
                        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
                        Dim panelnumber = mySig.GetpanelnumberforsSN(txtSerialNb.Text)

                        serialnumbersforapanelnumber = mySig.getserialNumbersAndLinkedPanelNumbers(cmbWoNb.SelectedValue)

                        Dim slNbsList As List(Of String) = mySig.GetCleaningSerialNumbers(txtSerialNb.Text, SNbdata(4))
                        'serialnumbersforapanelnumber(panelnumber)

                        Dim folderpath As String = mySig.GetSpecificReturnValue("FrmStageOut", "CleaningMachinepath", "LM1", "none")

                        Dim Days = mySig.GetSpecificReturnValue("FrmStageOut", "CleaningMachineDays", "LM1", "none")


                        If Not Environment.MachineName.ToUpper() = "CENG1MPC23" Then
                            folderpath = "C:\Users\yeswanthg\OneDrive - centum electronics\Desktop\New folder"
                            '"\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"
                        End If

                        ''"\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"

                        Dim filefound As Boolean = False
                        Dim directoryInfo As New IO.DirectoryInfo(folderpath)
                        Dim filepath As String = ""


                        If IO.Directory.Exists(folderpath) Then

                            Dim allTxtFiles = directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories).
                                            Where(Function(f) (Now - f.LastWriteTime).TotalHours <= (Convert.ToInt32(Days) * 24))

                            For Each item As String In slNbsList
                                Dim match = allTxtFiles.
                        FirstOrDefault(Function(f) f.Name.ToUpper().Contains(item.ToUpper()))

                                If match IsNot Nothing Then
                                    filepath = match.FullName
                                    filefound = True
                                    Exit For  ' exit outer loop immediately
                                End If
                            Next

                        End If


                        'For Each item As String In slNbsList
                        '    For Each file In directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories)
                        '        If Now.Subtract(file.LastWriteTime).Hours < 48 Then
                        '            If file.Name.ToString.ToUpper().Contains(item.ToString()) Then
                        '                filepath = file.FullName
                        '                filefound = True
                        '                Exit For
                        '            End If
                        '        End If
                        '    Next
                        'Next


                        'Dim allTxtFiles As IEnumerable(Of FileInfo) =
                        'directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories).
                        '    Where(Function(f) f.LastWriteTime >= DateAdd(DateInterval.Day, -2, Now))


                        'For Each item As String In slNbsList
                        '    Dim match =
                        '        allTxtFiles.
                        '            Where(Function(f) f.Name.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0).
                        '            OrderByDescending(Function(f) f.LastWriteTime).
                        '            FirstOrDefault()

                        '    If match IsNot Nothing Then
                        '        ' Update the global latest file
                        '        If overallLatestFile Is Nothing OrElse match.LastWriteTime > overallLatestFile.LastWriteTime Then
                        '            overallLatestFile = match
                        '        End If
                        '        filefound = True
                        '    End If
                        'Next



                        'If Not filefound Then
                        '    Dim latestFile = directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories) _
                        '  .OrderByDescending(Function(f) f.LastWriteTime) _
                        '  .FirstOrDefault()

                        '    If latestFile IsNot Nothing Then
                        '        filepath = latestFile.FullName
                        '        filefound = True
                        '    End If
                        'End If

                        Dim dataDictionary As New Dictionary(Of String, String)
                        If filefound Then
                            Dim lines() As String = File.ReadAllLines(filepath)
                            Dim headers() As String = lines(0).Split(","c)
                            Dim values() As String = lines(1).Split(","c)

                            For i As Integer = 0 To headers.Length - 1
                                dataDictionary(headers(i).Trim()) = values(i).Trim()
                            Next
                        End If


                        Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()


                        If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
                        If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))


                        For Each kvp As KeyValuePair(Of String, String) In dataDictionary
                            Dim newRow As DataRow = dt.NewRow()
                            newRow("ParameterName") = kvp.Key
                            'newRow("ParameterValue") = kvp.Value
                            dt.Rows.Add(newRow)
                        Next


                        Me.OperationParametersListDataGridView.DataSource = dt
                        Me.DataSetPPC.OperationParametersList.Merge(dt)



                        'If Not filefound And cmbWoNb.Text <> "" Then
                        '    addStatus("Cleaning machine data is not found for Serial Number " & txtSerialNb.Text, True)
                        '    txtSerialNb.Text = ""
                        '    Exit Sub
                        'End If

                        'For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                        '    Dim paramName As String = row.Cells("ParameterName").Value.ToString()
                        '    If dataDictionary.ContainsKey(paramName) Then
                        '        row.Cells("ParameterValue").Value = dataDictionary(paramName)
                        '    End If
                        'Next

                    End Using

                End If
            End If


            'If mySig.getProgramSpecifics("FrmStageout", "SelectiveSolderingData", SNbdata(5), bookingStage) Then
            '    Dim dataDictionary As New Dictionary(Of String, String)
            '    Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()
            '    Using dvImpersonator As New dvImpersonator()
            '        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

            '        Dim folderPath As String = mySig.GetSpecificReturnValue("FrmStageOut", "SelectiveSolderingPath", "LM1", "none")

            '        If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
            '        If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))

            '        ' Dim requiredKey As String = "Solder temperature Soldering module 1 - Solder pot 1"

            '        ' Dim allFiles = Directory.EnumerateFiles(folderPath, "*.xml").
            '        'OrderByDescending(Function(f) File.GetLastWriteTimeUtc(f))

            '        ' Dim chosenFile As String = Nothing
            '        ' Dim dict As Dictionary(Of String, String) = Nothing

            '        ' For Each file In allFiles
            '        '     Dim doc As XDocument = XDocument.Load(file)

            '        '     Dim tempDict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

            '        '     For Each el In doc...<LoetProtElement>
            '        '         Dim name As String = CStr(el.@LoetProtElementName)
            '        '         Dim value As String = CStr(el.@LoetProtElementIstwert)

            '        '         If Not String.IsNullOrWhiteSpace(name) Then
            '        '             tempDict(name) = value
            '        '         End If
            '        '     Next

            '        '     ' Check if this file has the required parameter
            '        '     If tempDict.ContainsKey(requiredKey) Then
            '        '         dict = tempDict
            '        '         chosenFile = file
            '        '         Exit For
            '        '     End If
            '        ' Next

            '        'For Each file As String In Directory.EnumerateFiles(folderPath, "*.xml")
            '        '    Dim writeTime = System.IO.File.GetLastWriteTimeUtc(file)
            '        '    If writeTime > latestTime Then
            '        '        latestTime = writeTime
            '        '        latestFile = file
            '        '    End If
            '        'Next

            '        'Dim doc As XDocument = XDocument.Load(latestFile)

            '        'Dim dict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

            '        'For Each el In doc...<LoetProtElement>
            '        '    Dim name As String = CStr(el.@LoetProtElementName)
            '        '    Dim value As String = CStr(el.@LoetProtElementIstwert)

            '        '    'Skip empty names
            '        '    If Not String.IsNullOrWhiteSpace(name) Then
            '        '        dict(name) = value
            '        '    End If
            '        'Next

            '        'If Not dict.ContainsKey("SOLDER TEMPERATURE - SOLDERING UNIT 1 - SOLDER POT 1") Then
            '        '    MessageBox.Show("Key 1 exists")
            '        'End If

            '        Dim parameterdatable = mySig.GetSelectiveSolderingparameters()


            '        For Each row As DataRow In parameterdatable.Rows
            '            Dim param As String = row("SelectiveSolderingParameters").ToString()
            '            Dim newrow As DataRow = dt.NewRow()
            '            newrow("ParameterName") = param
            '            dt.Rows.Add(newrow)
            '        Next

            '        'For Each kvp As KeyValuePair(Of String, String) In dict
            '        '    Dim newRow As DataRow = dt.NewRow()
            '        '    newRow("ParameterName") = kvp.Key
            '        '    'newRow("ParameterValue") = kvp.Value
            '        '    dt.Rows.Add(newRow)
            '        'Next

            '        Me.OperationParametersListDataGridView.DataSource = dt
            '        Me.DataSetPPC.OperationParametersList.Merge(dt)

            '    End Using

            'End If




            ' Instrument asset number + resistance readings configured for this product/stage
            ' (Tbl_ProgramSpecifics 'StageOhmMeasurement', e.g. R01H83931B at ELECTRICAL TEST).
            ' Added before the visibility check below so the grid shows even when ParametersMaster has no rows.
            AddStageOhmMeasurementRows(selectedStage)

            If OperationParametersListBindingSource.Count > 0 Then
                OperationParametersListDataGridView.Visible = True
                OperationParametersListDataGridView.Columns("OpParameterID").Visible = False
                Me.statusListBox.Height = 366
                Me.statusListBox.Location = New Point(688, 245)
            Else
                OperationParametersListDataGridView.Visible = False
                Me.statusListBox.Height = 511
                Me.statusListBox.Location = New Point(688, 78)
            End If




            If mySig.getProgramSpecifics("FrmStageOut", "Setparametersforspecificstage", "MANUAL SOLDERING 1", selectedProject) Then

                If bookingStage = "MANUAL SOLDERING 1" Then
                    Dim newRow1 As DataRow = Me.DataSetPPC.OperationParametersList.NewRow()

                    newRow1("ParameterName") = "C2 Capacitor Min Value(0.8 To 3)"
                    Me.DataSetPPC.OperationParametersList.Rows.Add(newRow1)

                    Dim newRow2 As DataRow = Me.DataSetPPC.OperationParametersList.NewRow()
                    newRow2("ParameterName") = "C2 Capacitor Max Value(20 To 30)"
                    Me.DataSetPPC.OperationParametersList.Rows.Add(newRow2)

                    OperationParametersListDataGridView.Refresh()

                    If Not (OperotorHasAccess(selectedStage, selectedProject)) Then
                        cmbStage.SelectedIndex = -1
                        Return
                    End If
                End If
            End If



            serialnumbersforapanelnumber = mySig.getserialNumbersAndLinkedPanelNumbers(cmbWoNb.SelectedValue)
            lpmparamsBuffer.Clear()
            'User stage access validation
            If Not (OperotorHasAccess(selectedStage, selectedProject)) Then
                cmbStage.SelectedIndex = -1
                Return
            End If

            'Face authentication requirement for this project + stage
            faceAuthRequired = mySig.getProgramSpecifics("FrmStageOut", "EnableFaceAuth", selectedProject, bookingStage)
            If faceAuthRequired Then
                faceIndicator.Visible = True
                faceAuth.RequestScan(currentUserName) 'wake the beacon (opens camera)
                FaceAuthTimer.Start()
                updateFaceAuthIndicator()
            Else
                FaceAuthTimer.Stop()
                faceAuth.StopScan() 'let the beacon idle + release the camera
                faceIndicator.Visible = False
                applyFaceAuthLock(True) 'never leave controls locked from a previous stage
            End If

            'Prompt for panel number if it is a 'STAGE IN' operation and if panel numbers are created
            If selectedStage = "PCBA TRACKING LABEL PLACEMENT" Then
                If mySig.isPanelNbsCreated(cmbWoNb.SelectedValue) Then
                    LabelPanelNb.Visible = True
                    txtPanelNb.Visible = True
                    txtPanelNb.Text = ""
                    nbBoardsPerPanel = mySig.getNbBoardsPerPanelForWoNb(cmbWoNb.Text)
                End If
            Else
                LabelPanelNb.Visible = False
                txtPanelNb.Text = ""
                txtPanelNb.Visible = False
                nbBoardsPerPanel = -1
            End If

            'Check if PRI top and bottom is available for this product to validate traceability linking
            If cmbStage.Text.Contains("PRI TOP") Or cmbStage.Text.Contains("PRI BOT") Then
                nbPriStages = mySig.getNumberOfPriStagesForAPrdId(CLng(Me.cmbProducts.SelectedValue))
            End If

            'Get the stage group to check if it is a TEST group. Rejection from TEST stages will move to 'Debug' instead of 'Rework'
            stgGroup = mySig.getStageGroupForWoOpId(CLng(cmbStage.SelectedValue))
            If Panel1.Visible = True Then
                If stgGroup.Contains("TEST") Then
                    PanelRepairAction.Visible = False
                Else
                    PanelRepairAction.Visible = True
                End If
            End If

            'Option provided to  clear all serial numbers in a work order for some stages
            Dim CurrentWip As String = Nothing
            If cmbStage.Text IsNot Nothing Then
                CurrentWip = cmbStage.Text.ToString().ToUpper().Substring(cmbStage.Text.IndexOf("-") + 1)

            End If
            '(cmbProducts.Text.ToUpper().Contains("S09") And cmbStage.Text.Contains("X-RAY PTH") And mySig.Xraycompleteforstan(cmbWoNb.Text) > 30)
            If (mySig.getProgramSpecifics("FrmStageOut", "stageSelectionTriggerWOstageout", CurrentWip, "none")) Or (mySig.getProgramSpecifics("FrmStageOut", "stageSelectionTriggerWOstageout", CurrentWip, selectedProject)) Or bookingStage = "PCBA TRACKING LABEL PLACEMENT" Then


                btnWoStageOut.Visible = True

                If mySig.getProgramSpecifics("FrmStageOut", "stageSelectionTriggerWOstageIn", CurrentWip, "none") Then
                    ButtonWorkOrderStageIn.Visible = True
                End If
                If (mySig.getProgramSpecifics("FrmStageOut", "stageSelectionTriggerWOstageIn", CurrentWip, selectedProject)) Then
                    ButtonWorkOrderStageIn.Visible = False
                End If



                'If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") And (cmbProducts.Text.Contains("A07AB02721AB25668(802A010B-1)") Or cmbProducts.Text.Contains("SE01-SEBU NETHRA") Or
                '   cmbProducts.Text.Contains("TR1-Trixell") Or cmbProducts.Text.Contains("T02-Thales - Medical") Or cmbProducts.Text.Contains("T05-Thales TOSA (SOPHIE)") Or cmbProducts.Text.Contains("A126645160L3")) Then

                '    btnWoStageOut.Visible = False
                '    ButtonWorkOrderStageIn.Visible = False
                'End If

            Else
                btnWoStageOut.Visible = False
                ButtonWorkOrderStageIn.Visible = False
            End If
            If currentUserName.StartsWith("ET") And cmbWoNb.Text.StartsWith("ENB") Then
                MsgBox("ET users are blocked from working on ENB work orders, please check with quality team for more info.")
                Me.Close()
            End If
            ' A product/stage that requires resistance readings (stageOhmConfig, set above) is booked here in
            ' manual Stage Out with those readings, so its "Auto Sigma only" block does not apply. Old builds
            ' don't know the readings config and stay blocked until this build is published.
            If (mySig.getProgramSpecifics("FrmStageOut", "BlockManualStageOut", CurrentWip, selectedProject.Trim) Or mySig.getProgramSpecifics("FrmStageOut", "BlockManualStageOut", CurrentWip, SNbdata(1))) And Not mySig.getProgramSpecifics("FrmStageOut", "BlockManualStageOut", currentUserName, SNbdata(1)) And stageOhmConfig Is Nothing Then
                MsgBox("Manual Stage Out Is Blocked For This Stage, Use Auto Sigma Only")
                Me.Close()
            End If
            'Alert for specific stages (Thales audit NC closure) 2.0.1.3 - 14/06/2017
            If cmbProducts.Text.Contains("Thales") Then
                If cmbStage.Text.Contains("PCB BAKING OUT") Then
                    addStatus("Ensure after PCB Baking SMT should start within 4 hours, else it should be preserved in Desiccator.", True)
                End If
                If cmbStage.Text.Contains("CHEMICAL CLEANING") Or
                    cmbStage.Text.Contains("WATER CLEANING") Then
                    addStatus("Machine Cleaning to be done within 24 hours after the soldering process.", True)
                End If
            End If

            If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("MECHANICAL ASSEMBLY") Then
                MsgBox("To check and validate torque tool, torque value from SIC(03-RAF-QMS-PRO-29102) and update torque checklist", MsgBoxStyle.Information)
            End If

#Region "Customer Specific Controls"
            If cmbStage.Text.Contains("PCBA LINKING WITH BOX") Or (cmbProducts.Text.Contains("TR1-Trixell") And cmbStage.Text.Contains("PACK")) Then
                LabelSerialNumberDataMatrix.Visible = True
                TextBoxSerialNumberDataMatrix.Visible = True
            Else
                LabelSerialNumberDataMatrix.Visible = False
                TextBoxSerialNumberDataMatrix.Visible = False
            End If
            'If cmbProducts.Text.Contains("T08") Or cmbProducts.Text.Contains("T09") Then
            '    CheckBoxFreze.Enabled = True
            'Else
            '    CheckBoxFreze.Enabled = False
            'End If

            If mySig.getProgramSpecifics("FrmStageOut", "EnableFreezefeature", cmbProducts.Text.Substring(0, 3), "none") Then
                CheckBoxFreze.Enabled = True
            End If


            If (cmbProducts.Text.Contains("TR163118178") Or cmbProducts.Text.Contains("TR163125386")) Then
                ''Or cmbProducts.Text.Contains("TR163124781")
                If selectedStage = "PRI BOT" Or selectedStage = "STAGE IN" Then
                    IsMimoSpecificControls(True)
                    'Else
                    '    IsMimoSpecificControls(False)
                End If
            End If

            If (cmbProducts.Text.Contains("TR162480176") Or cmbProducts.Text.Contains("TR163102832") Or
                cmbProducts.Text.Contains("TR163118178") Or cmbProducts.Text.Contains("TR163125386")) Then
                ''Or cmbProducts.Text.Contains("TR163124781") 
                If selectedStage = "FINAL VISUAL INSPECTION" Or selectedStage = "PACK" Then
                    IsMimoSpecificControls2(True)
                    'Else
                    '    IsMimoSpecificControls2(False)
                End If
            End If

            If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                IsRafealSpecificControlsVisible(True)
                'Else
                '    IsRafealSpecificControlsVisible(False)
            End If


            If ((cmbProducts.Text.Contains("T08955682257806") Or cmbProducts.Text.Contains("T08955682276701") Or cmbProducts.Text.Contains("T08955682276751") Or cmbProducts.Text.Contains("T08955682257858")) And
                    cmbStage.Text.Contains("FINAL VISUAL INSPECTION")) Or ((cmbProducts.Text.Contains("T17ADEC106520000") And cmbStage.Text.Contains("FUNCTIONAL TEST")) Or
                     (cmbProducts.Text.Contains("T17ADEC106520000") And cmbStage.Text.Contains("FINAL VISUAL INSPECTION"))) Then
                MACIDlSpecificControlsVisible(True)
                'Else
                '    IsRafealSpecificControlsVisible(False)
            End If
#End Region

            If selectedStage = "AXI SMT" Or selectedStage = "AXI PTH" Then
                If (Not Environment.MachineName.ToUpper() = "CENDTP1733") And (Not currentUserDbRoles.Contains("Sig_Admin")) Then
                    cmbStage.SelectedIndex = -1
                    MsgBox("X-Ray should be done in TRI Machine Only")
                    Return
                End If
            End If

        End If

        ' Box-ID scan applies only at the FINAL pack stage. Exclude the intermediate Inito
        ' packing stages ("ACCESSORIES PACKING", "KIT BOX - IWR PACKING") which also contain
        ' the substring "PACK" and were falsely triggering the Box-ID prompt.
        If mySig.getSPQ(cmbProducts.SelectedValue) > 1 And cmbStage.Text.Contains("PACK") _
           And Not cmbStage.Text.Contains("ACCESSORIES PACKING") _
           And Not cmbStage.Text.Contains("KIT BOX - IWR PACKING") Then
            txtSerialNb.ReadOnly = True
            MsgBox("Scan BOX-ID instead of Serial Number")
        Else
            txtSerialNb.ReadOnly = False
        End If
        If cmbStage.Text.Contains("LOW PRESSURE MOULDING") And cmbProducts.Text.Contains("S09-Stanley Black & Decker") Then
            Dim lpmparameters As New Dictionary(Of String, String)
            If lpmparamsBuffer.Count < 14 Then
                lpmparameters = mySig.getLPMParametersForStanley()
            Else
                lpmparameters = lpmparamsBuffer
            End If

            If lpmparameters.Count >= 14 Then
                Dim i = 0
                For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                    Dim parameterName As String = row.Cells("ParameterName").Value.ToString()
                    'row.Cells("ParameterValue").Value = lpmparameters.Values(i)
                    'i += 1

                    If lpmparameters.ContainsKey(parameterName) Then
                        row.Cells("ParameterValue").Value = lpmparameters(parameterName)
                    End If

                    If parameterName = "Mold Cavity type" Then
                        row.Cells("ParameterValue").Value = ""
                    End If

                Next
                lpmparamsBuffer = lpmparameters
            End If


        End If

        If mySig.getProgramSpecifics("FrmStageOut", "setparametersavailablevalues", SNbdata(4).Substring(SNbdata(4).IndexOf("-") + 1), SNbdata(5)) And OperationParametersListDataGridView.Visible = True Then
            Dim bondingparameters = mySig.getstandardValuesForParameters(SNbdata(5), SNbdata(4).Substring(SNbdata(4).IndexOf("-") + 1))
            If bondingparameters IsNot Nothing Then
                For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                    If row IsNot Nothing AndAlso row.Cells("ParameterName") IsNot Nothing AndAlso row.Cells("ParameterValue") IsNot Nothing Then
                        Dim parameterName As String = row.Cells("ParameterName").Value.ToString()

                        Dim SLNB As String = txtSerialNb.Text

                        If parameterName = "COATING COUPON NUMBER" Then
                            row.Cells("ParameterValue").Value = $"{SLNB.Substring(0, SLNB.IndexOf("-"))}-{SNbdata(1)}-CC-{cmbStage.Text.Substring(cmbStage.Text.IndexOf(" "))}-"
                        End If

                        If parameterName = "HARDNESS TEST COUPON Number" Then
                            row.Cells("ParameterValue").Value = $"{SLNB.Substring(0, SLNB.IndexOf("-"))}-{SNbdata(1)}-"
                        End If

                        If bondingparameters.ContainsKey(parameterName) Then
                            row.Cells("ParameterValue").Value = bondingparameters(parameterName)
                            If bondingparameters(parameterName) <> "" Then
                                row.ReadOnly = True
                            End If
                        End If
                    End If
                Next
            End If
        End If




        'If (mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(1), bookingStage)) Then
        '    Using dvImpersonator As New dvImpersonator()
        '        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
        '        Dim panelnumber = mySig.GetpanelnumberforsSN(txtSerialNb.Text)

        '        serialnumbersforapanelnumber = mySig.getserialNumbersAndLinkedPanelNumbers(cmbWoNb.SelectedValue)

        '        Dim slNbsList As List(Of String) = mySig.GetCleaningSerialNumbers(txtSerialNb.Text, SNbdata(4))
        '        'serialnumbersforapanelnumber(panelnumber)

        '        Dim folderpath As String = "\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"

        '        Dim filepath As String = ""

        '        Dim filefound As Boolean = False

        '        Dim directoryInfo As New IO.DirectoryInfo(folderpath)

        '        For Each item As String In slNbsList

        '            For Each file In directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories)
        '                If Now.Subtract(file.LastWriteTime).Hours < 15 Then
        '                    If file.Name.ToString.Contains(item) Then
        '                        filepath = file.FullName
        '                        filefound = True
        '                        Exit For
        '                    End If
        '                End If
        '            Next


        '        Next

        '        Dim dataDictionary As New Dictionary(Of String, String)
        '        If filefound Then
        '            Dim lines() As String = File.ReadAllLines(filepath)
        '            Dim headers() As String = lines(0).Split(","c)
        '            Dim values() As String = lines(1).Split(","c)


        '            For i As Integer = 0 To headers.Length - 1
        '                dataDictionary(headers(i).Trim()) = values(i).Trim()
        '            Next
        '        End If




        '        Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()


        '        If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
        '        If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))


        '        For Each kvp As KeyValuePair(Of String, String) In dataDictionary
        '            Dim newRow As DataRow = dt.NewRow()
        '            newRow("ParameterName") = kvp.Key
        '            'newRow("ParameterValue") = kvp.Value
        '            dt.Rows.Add(newRow)
        '        Next

        '        Me.OperationParametersListDataGridView.DataSource = dt
        '        Me.DataSetPPC.OperationParametersList.Merge(dt)
        '    End Using

        'End If

        Dim productchemistry As String = ""
        productchemistry = mySig.getproductchemistry(cmbProducts.SelectedValue)
        If productchemistry <> "" Then
            If productchemistry.Contains("Leaded") Then
                LeadLeadFreeImg.BackgroundImage = My.Resources.Leaded_removebg
            Else
                LeadLeadFreeImg.BackgroundImage = My.Resources.LeadFree_removebg
            End If
        End If


        If cmbStage.Text.Contains("STAGE IN") And Not cmbStage.Text.Contains("RMA") Then
            'Dim stencillist = mySig.Getpreviousparameterdata(cmbWoNb.Text)

            'If stencillist.Count = 0 Then
            '    MessageBox.Show("Stencil/Squeegee Data is Not found")
            '    Exit Sub
            'End If

            'If stencillist(0) = String.Empty Then
            '    MessageBox.Show("No Stencil Tooling Code found Please scan Stencil Tooling Code again")
            '    Exit Sub
            'End If
            'For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
            '    If row.Cells("ParameterName").Value IsNot Nothing Then
            '        Dim paramName As String = row.Cells("ParameterName").Value.ToString()
            '        If paramName = "Stencil Tooling code" Then
            '            row.Cells("ParameterValue").Value = stencillist(0)
            '        ElseIf paramName = "Squeegee Tooling code" Then
            '            row.Cells("ParameterValue").Value = stencillist(1)
            '        End If
            '    End If
            'Next
            'End If

        End If


        If cmbStage.Text.ToUpper.Contains("SOLDER PASTE PRINTING BOTTOM") Or cmbStage.Text.ToUpper.Contains("SOLDER PASTE PRINTING TOP") Then
            Dim stencillist = mySig.Getpreviousparameterdata(cmbWoNb.Text, SNbdata(4))

            'If stencillist.Count = 0 Then
            '    MessageBox.Show("Stencil/Squeegee Data is Not found")
            '    Exit Sub
            'End If

            'If stencillist(0) = String.Empty Then
            '    MessageBox.Show("No Stencil Tooling Code found Please scan Stencil Tooling Code again")
            '    Exit Sub
            'End If
            For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                If row.Cells("ParameterName").Value IsNot Nothing Then
                    Dim paramName As String = row.Cells("ParameterName").Value.ToString()
                    If paramName = "Stencil Tooling code" Then
                        row.Cells("ParameterValue").Value = stencillist(0)
                    ElseIf paramName = "Squeegee Tooling code" Then
                        row.Cells("ParameterValue").Value = stencillist(1)
                    End If
                End If
            Next

        End If



        updateWipQty()
    End Sub

    Private Function OperotorHasAccess(stage As String, project As String) As Boolean

        Using authorisedProjectsAndStages =
            mySig.GetAuthorisedProjectsAndStagesForUser(currentUserName, stage, project)

            If authorisedProjectsAndStages.Rows.Count = 0 Then
                MsgBox($"You are not authorised to perform operation {stage} for project {project}",
                       MsgBoxStyle.Information)
                Return False
            End If

            If project = "R01-Rafael" Then

                Dim dataRow = authorisedProjectsAndStages.Rows(0)

                If Not (Equals(dataRow(0), DBNull.Value)) Then

                    Dim trainingExpiry = Convert.ToDateTime(dataRow(0)).AddDays(Convert.ToInt32(dataRow(1))).
                                        Date.Subtract(Now.Date)

                    If trainingExpiry.Days <= 0 Then

                        MsgBox($"You are not authorised to perform operation {stage} for project {project}{vbLf}Your IPC training has expired",
                                MsgBoxStyle.Information)

                        Return False
                    ElseIf trainingExpiry.Days < 5 Then
                        MsgBox($"Your training will expire in {trainingExpiry.Days} day(s) to perform operation {stage} for project {project}",
                                MsgBoxStyle.Information)
                    End If
                End If

                If Not (Equals(dataRow(2), DBNull.Value)) Then
                    Dim str As String = dataRow(2)
                    Dim str1 As String = Convert.ToDateTime(dataRow(2)).AddMonths(6)
                    Dim str2 = Convert.ToDateTime(dataRow(2)).AddMonths(6).Date.Subtract(Now.Date)

                    Dim trainingExpiry = Convert.ToDateTime(dataRow(2)).AddMonths(6).
                                        Date.Subtract(Now.Date)

                    If trainingExpiry.Days <= 0 Then

                        MsgBox($"You are not authorised to perform operation {stage} for project {project}{vbLf}Your PS 20022 Document training has expired",
                                MsgBoxStyle.Information)

                        Return False
                    ElseIf trainingExpiry.Days < 5 Then
                        MsgBox($"Your training will expire in {trainingExpiry.Days} day(s) to perform operation {stage} for project {project}",
                                MsgBoxStyle.Information)
                    End If
                End If

            End If

            Return True
        End Using
    End Function

    Private Sub IsMimoSpecificControls(flag As Boolean)
        LabelTopSerialNumber.Visible = flag
        LabelBotSerialNumber.Visible = flag
        TextBoxTopSerialNumber.Visible = flag
        TextBoxBotSerialNumber.Visible = flag
        TextBoxPartNumber.Visible = flag
        LabelPartNumber.Visible = flag
    End Sub

    Private Sub IsMimoSpecificControls2(flag As Boolean)
        TextBoxPartNumber.Visible = flag
        LabelPartNumber.Visible = flag
    End Sub

    Private Sub updateWipQty()
        If cmbWoNb.SelectedIndex = -1 Or cmbStage.SelectedIndex = -1 Then
            LabelWipQty.Text = ""
            Exit Sub
        End If
        Dim woId As Long = CLng(cmbWoNb.SelectedValue)
        Dim stageName As String = ""

        'If cmbStage.SelectedIndex = 0 Then 'if this is the first operation then consider stage name as 001-KITTING
        '    stageName = "001-KITTING"
        'Else
        '    stageName = cmbStage.Text
        'End If

        If cmbStage.Text.Contains("STAGE IN") Then 'if this is the first operation then consider stage name as 001-KITTING
            stageName = "001-KITTING"
        Else
            stageName = cmbStage.Text
        End If

        LabelWipQty.Text = mySig.getWipQtyForAStage(woId, stageName)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        'If Not TxtPanelID.Text.Length <> 0 And cmbStage.Text.Contains("WAVE SOLDERING") And cmbProducts.Text.Contains("S09") Then
        '    Exit Sub
        'End If
        SerialNb = txtSerialNb.Text
        Sn = txtSerialNb.Text
        If cmbProducts.Text.Contains("TR1-Trixell") And TextBoxSerialNumberDataMatrix.Visible Then
            txtSerialNb.Text = TextBoxSerialNumberDataMatrix.Text
            TextBoxSerialNumberDataMatrix.Clear()
        End If

        SNbdata = mySig.getSNbdata(txtSerialNb.Text)

        If SNbdata.Count > 0 And txtSerialNb.Text.Contains("/") Then

            If SNbdata(5).ToString() = "G10- GE SENSING EMEA" Then
                Dim Serialnumber As String = txtSerialNb.Text
                Dim idx As Integer = Serialnumber.IndexOf("/"c)
                txtSerialNb.Text = If(idx > -1, Serialnumber.Substring(0, idx), Serialnumber)
            End If

        End If


        Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
        If woNb Is Nothing Then
            addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
            txtSerialNb.Text = ""
            Exit Sub
        End If



        If cmbWoNb.Text <> "" Then
            If (mySig.IsProjectBlocked(SNbdata(5), SNbdata(4))) Then
                MessageBox.Show($"Auto Sigma is Blocked for Stage {cmbStage.Text} due to continuous Failures.Please Contact Testing Engineer")
                txtSerialNb.Clear()
                Exit Sub
            End If

        End If



        If cmbStage.Text.Contains("TOUCH UP") And cmbProducts.Text.Contains("ABB") Then
            Dim touchup As DataTable
            touchup = mySig.TouchUpLock(Sn.ToString())
            If touchup.Rows.Count > 0 Then
                If touchup.Rows(0)("InDateTime").ToString() <> "" Then
                    Dim TouchUpStagIn As DateTime = touchup.Rows(0)("InDateTime")
                    Dim TouchUpExpiryDate As DateTime = TouchUpStagIn.AddMinutes(30)
                    If Not TouchUpExpiryDate.Subtract(Now).TotalMinutes > 0 Then
                        BackColor = Color.Red
                        MsgBox("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality")
                        addStatus("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality", False)
                        BackColor = SystemColors.Control
                        txtSerialNb.Clear()
                        Exit Sub
                    End If
                End If
            End If
        End If
        Dim BlockedSerialNbs As DataTable
        BlockedSerialNbs = mySig.BlockedSerialNbsForPreBakking(Sn.ToString())
        If BlockedSerialNbs.Rows.Count > 0 Then

            MsgBox("The Serial Number " & Sn.ToString() & "is blocked for PreBakking.Please contact Quality team.")
            addStatus("Serial number '" & Sn.ToString() & "' is blocked for PreBakking. Please contact Quality team", True)
            txtSerialNb.Clear()


            Exit Sub

        End If

        'Dim Lockoutdatetime = mySig.getLockedOutdateTime(productId_d, SerialNb, bookingStage)
        'If DateDiff(DateInterval.Hour, Lockoutdatetime, Now) >= mySig.getlockedHours(productId_d, bookingStage) Then
        '    MsgBox("The Serial Number " & Sn.ToString() & "is blocked for Exceed Time.Please contact Quality team.")
        '    addStatus("Serial number '" & Sn.ToString() & "' is blocked for Exceed Time. Please contact Quality team", True)
        '    txtSerialNb.Clear()

        '    Exit Sub
        'End If
        Dim Lockoutdatetime = mySig.getLockedOutdateTime(productId_d, SerialNb, bookingStage)
        Dim lockhour = mySig.getlockedHours(productId_d, bookingStage)
        Dim diffhours = DateDiff(DateInterval.Hour, Lockoutdatetime, Now)
        If Lockoutdatetime <> DateTime.MinValue Then

            If DateDiff(DateInterval.Hour, Lockoutdatetime, Now) >= lockhour Then
                MsgBox("The Serial Number " & Sn.ToString() & "is blocked for Exceed Time.Please contact Quality team.")
                addStatus("Serial number '" & Sn.ToString() & "' is blocked for Exceed Time. Please contact Quality team", True)
                txtSerialNb.Clear()

                Exit Sub
            End If
        End If

        If mySig.getProgramSpecifics("FrmStageOut", "EnableSmatTorque", SNbdata(1), SNbdata(4).Substring(SNbdata(4).IndexOf("-") + 1)) Then
            'If cmbStage.Text.Contains("MECHANICAL ASSEMBLY 1") And cmbProducts.Text.Contains("T20") Then

            Dim removespecialcharacters As String = SerialNb.Replace("/", "")
            Dim folderpath As String = "\\prod-fs\EMS-BACKEND\2025\INTELLIGENT SERVO TIGHTENING\Logs"

            Dim files() As String = Directory.GetFiles(folderpath)

            Dim fileExists As Boolean = files.Any(Function(f) System.IO.Path.GetFileName(f).Contains(removespecialcharacters))
            Dim matchingFilePath As String = files.FirstOrDefault(Function(f) System.IO.Path.GetFileName(f).Contains(removespecialcharacters))

            If fileExists Then
                If matchingFilePath <> "" Then
                    Dim a As String = ""
                    bandb.OpenAndSaveExcelFile(matchingFilePath)
                    Dim dt As DataTable = readTorqueData(matchingFilePath, "Sheet1")
                    SaveSmartTorqueData(dt)
                End If
            Else
                MessageBox.Show("Smart Torque Data not found for serial number " & SerialNb)
                Exit Sub
            End If

            'End If
        End If

        If cmbStage.Text.Contains("MANUAL SOLDERING") And cmbProducts.Text.Contains("TR163641949") Then

            Dim UnblockedSerialNos As DataTable = New DataTable()
            UnblockedSerialNos = mySig.UnBlockedSerialNbsForPreBakking(Sn.ToString())
            If UnblockedSerialNos.Rows.Count > 0 Then
                Dim UnBlockedate As DateTime = UnblockedSerialNos.Rows(0)("Unblockeddate")
                Dim UnBlockedDateTime As DateTime = UnBlockedate.AddDays(30)
                If Not UnBlockedDateTime.Subtract(Now).TotalMinutes > 0 Then
                    mySig.InsertFgBlockedSerialNumbersForPreBakking(Sn.ToString(), cmbStage.Text.ToString())
                    BackColor = Color.Red
                    MsgBox("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering. Please contact Quality")
                    addStatus("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering . Please contact Quality.", False)
                    BackColor = SystemColors.Control
                    txtSerialNb.Clear()
                    Exit Sub
                End If
            Else
                Dim AOIStageINtable As DataTable = New DataTable()
                AOIStageINtable = mySig.GetAOIINDate(Sn.ToString())
                If AOIStageINtable.Rows.Count > 0 Then
                    Dim AOIstageidate As DateTime = AOIStageINtable.Rows(0)("OutDateTime")
                    Dim AOIinExpiryDatetime As DateTime = AOIstageidate.AddDays(30)
                    If Not AOIinExpiryDatetime.Subtract(Now).TotalMinutes > 0 Then
                        mySig.InsertFgBlockedSerialNumbersForPreBakking(Sn.ToString(), cmbStage.Text.ToString())
                        BackColor = Color.Red
                        MsgBox("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering. Please contact Quality")
                        addStatus("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering . Please contact Quality.", False)
                        BackColor = SystemColors.Control
                        txtSerialNb.Clear()
                        Exit Sub
                    End If
                End If
            End If

        End If






#Region "Touchup Lock"
        'If cmbStage.Text.Contains("TOUCH UP") And cmbProducts.Text.Contains("ABB") Then
        '    Dim Pid As New DataTable
        '    Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
        '    Dim ProductCode As String = Pid.Rows(0)("ProductCode")
        '    Dim Chemistry As DataTable = New DataTable()
        '    Chemistry = mySig.GetProductCodeChem(ProductCode)
        '    Dim CountChemestry = Chemistry.Rows.Count
        '    If CountChemestry > 0 Then
        '        Try
        '            Dim Chem As String = Chemistry.Rows(0)("Chemestry")
        '            If (Chem = "Leaded Clean" Or Chem = "Lead Free Clean") Then
        '                Dim touchup As DataTable
        '                touchup = mySig.TouchUpLock(Sn.ToString())
        '                If touchup.Rows.Count > 0 Then
        '                    If touchup.Rows(0)("InDateTime").ToString() <> "" Then
        '                        Dim TouchUpStagIn As DateTime = touchup.Rows(0)("InDateTime")
        '                        Dim TouchUpExpiryDate As DateTime = TouchUpStagIn.AddMinutes(30)
        '                        If Not TouchUpExpiryDate.Subtract(Now).TotalMinutes > 0 Then
        '                            BackColor = Color.Red
        '                            MsgBox("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality")
        '                            addStatus("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality", False)
        '                            BackColor = SystemColors.Control
        '                            txtSerialNb.Clear()
        '                            Exit Sub
        '                        End If
        '                    End If
        '                End If
        '            End If
        '        Catch ex As Exception
        '            MsgBox("Please contact Product Enginer to maintain Clean/No Clean")
        '            txtSerialNb.Clear()
        '            Exit Sub
        '        End Try
        '    End If
        'End If
#End Region

        'Start of The Locking Stage In Sigma
        Dim datalockrelease As DataTable
        datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
        If datalockrelease.Rows.Count = 0 Then

#Region "Operation Locking"
            If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then


                Dim ProdID As String = 0
                Dim WorkOID As String = 0
                Dim LockedOperation As String = 0
                Dim Flag As Integer = 0
                Dim ExpDateTime As DataTable = New DataTable()
                mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                Dim LockedDB As DataTable = New DataTable()
                LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                If LockedDB.Rows.Count > 0 Then
                    If LockedDB.Rows.Count > 0 Then
                        For j As Integer = 0 To LockedDB.Rows.Count - 1
                            If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                Flag = 1
                                LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                            End If
                        Next
                    End If
                    If Flag = 1 Then
                        Dim Pid As New DataTable
                        Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                        ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                        If ExpDateTime.Rows.Count = 0 Then
                            MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                            addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                            txtSerialNb.Clear()
                            Exit Sub
                        End If

                        Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                        If wipstage.Contains("[") And wipstage.Contains("]") Then
                            Dim ReworkLock As New DataTable
                            ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                            If ReworkLock.Rows.Count > 0 Then
                                Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                If RDatediff > RLockedHours Then
                                    mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                    MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                    addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                    txtSerialNb.Clear()
                                    Exit Sub
                                End If
                                GoTo Jump1
                            End If
                        End If

                        Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                        Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                        If Datediff > LockedHours Then
                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                            MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                            addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                            txtSerialNb.Clear()
                            Exit Sub
                        End If
                    End If
Jump1:
                    markStageOut()
                Else
                    markStageOut()
                End If
            End If
#End Region
        Else
            If datalockrelease.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
            Else
#Region "Operation Locking"
                If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                    Dim ProdID As String = 0
                    Dim WorkOID As String = 0
                    Dim LockedOperation As String = 0
                    Dim Flag As Integer = 0
                    Dim ExpDateTime As DataTable = New DataTable()
                    mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                    Dim LockedDB As DataTable = New DataTable()
                    LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                    If LockedDB.Rows.Count > 0 Then
                        If LockedDB.Rows.Count > 0 Then
                            For j As Integer = 0 To LockedDB.Rows.Count - 1
                                If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                    Flag = 1
                                    LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                End If
                            Next
                        End If
                        If Flag = 1 Then
                            Dim Pid As New DataTable
                            Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                            ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                            If ExpDateTime.Rows.Count = 0 Then
                                MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                txtSerialNb.Clear()
                                Exit Sub
                            End If

                            Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                            If wipstage.Contains("[") And wipstage.Contains("]") Then
                                Dim ReworkLock As New DataTable
                                ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                If ReworkLock.Rows.Count > 0 Then
                                    Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                    Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                    If RDatediff > RLockedHours Then
                                        mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                        MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                        addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                        txtSerialNb.Clear()
                                        Exit Sub
                                    End If
                                    GoTo jump
                                End If
                            End If

                            Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                            Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                            If Datediff > LockedHours Then
                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                txtSerialNb.Clear()
                                Exit Sub
                            End If
                        End If
jump:
                        markStageOut()
                    Else
                        markStageOut()
                    End If
                End If
#End Region
            End If
        End If
        'End of The Locking Stage In Sigma
        If TxtPanelID.Text.Length <> 0 And cmbStage.Text.Contains("WAVE SOLDERING") And cmbProducts.Text.Contains("S09") Then
            If PanelStageOut() Then
                Exit Sub
            End If
        End If


    End Sub

    Private Sub myScanner_ScanCompleted(ByVal ScannedStr As String) Handles myScanner.ScanCompleted
        SerialNb = txtSerialNb.Text
        Sn = txtSerialNb.Text
        If Me.txtSerialNb.InvokeRequired = True Or Me.OperationSubAssembliesListDataGridView.InvokeRequired = True Then
            Dim d As New SetTextCallback(AddressOf myScanner_ScanCompleted)
            Me.Invoke(d, New Object() {ScannedStr})
        Else
            Dim saDgv As DataGridView = Me.OperationSubAssembliesListDataGridView
            If saDgv.Focused = True Then
                If mySig.getProductCodeForASerialNb(ScannedStr) <> saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value Then
                    addStatus("Serial number '" & ScannedStr & "' does not belong to product code '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    Exit Sub
                End If
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ScannedStr
                If saDgv.CurrentRow.Index = saDgv.RowCount - 1 Then 'if this is the last row
                    saDgv.CurrentCell = saDgv(1, 0)
                Else
                    saDgv.CurrentCell = saDgv(1, saDgv.CurrentRow.Index + 1)
                End If
                Exit Sub
            End If

            ScannedStr = ScannedStr.Replace(vbCr, "").Replace(vbLf, "")
            txtSerialNb.Text = ScannedStr

            Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
            If woNb Is Nothing Then
                addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
                txtSerialNb.Text = ""
                Exit Sub
            End If
            'Start of The Locking Stage In Sigma
            Dim datalockrelease As DataTable
            datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
            If datalockrelease.Rows.Count = 0 Then
#Region "Operation Locking"
                If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                    Dim ProdID As String = 0
                    Dim WorkOID As String = 0
                    Dim LockedOperation As String = 0
                    Dim Flag As Integer = 0
                    Dim ExpDateTime As DataTable = New DataTable()
                    mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                    Dim LockedDB As DataTable = New DataTable()
                    LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                    If LockedDB.Rows.Count > 0 Then
                        If LockedDB.Rows.Count > 0 Then
                            For j As Integer = 0 To LockedDB.Rows.Count - 1
                                If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                    Flag = 1
                                    LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                End If
                            Next
                        End If
                        If Flag = 1 Then
                            Dim Pid As New DataTable
                            Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                            ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                            If ExpDateTime.Rows.Count = 0 Then
                                MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                txtSerialNb.Clear()
                                Exit Sub
                            End If


                            Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                            If wipstage.Contains("[") And wipstage.Contains("]") Then
                                Dim ReworkLock As New DataTable
                                ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                If ReworkLock.Rows.Count > 0 Then
                                    Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                    Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                    If RDatediff > RLockedHours Then
                                        mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                        MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                        addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                        txtSerialNb.Clear()
                                        Exit Sub
                                    End If
                                    GoTo Jump1
                                End If
                            End If

                            Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                            Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                            If Datediff > LockedHours Then
                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                txtSerialNb.Clear()
                                Exit Sub
                            End If
Jump1:
                        End If
                    Else
                        markStageOut()
                    End If
                End If
#End Region
            Else
                If datalockrelease.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
                Else
#Region "Operation Locking"
                    If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                        Dim ProdID As String = 0
                        Dim WorkOID As String = 0
                        Dim LockedOperation As String = 0
                        Dim Flag As Integer = 0
                        Dim ExpDateTime As DataTable = New DataTable()
                        mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                        Dim LockedDB As DataTable = New DataTable()
                        LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                        If LockedDB.Rows.Count > 0 Then
                            If LockedDB.Rows.Count > 0 Then
                                For j As Integer = 0 To LockedDB.Rows.Count - 1
                                    If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                        Flag = 1
                                        LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                    End If
                                Next
                            End If
                            If Flag = 1 Then
                                Dim Pid As New DataTable
                                Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                If ExpDateTime.Rows.Count = 0 Then
                                    MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                    addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                    Exit Sub
                                End If


                                Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                                If wipstage.Contains("[") And wipstage.Contains("]") Then
                                    Dim ReworkLock As New DataTable
                                    ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ReworkLock.Rows.Count > 0 Then
                                        Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                        Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                        If RDatediff > RLockedHours Then
                                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                            MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                            addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                            txtSerialNb.Clear()
                                            Exit Sub
                                        End If
                                        GoTo Jump
                                    End If
                                End If

                                Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                If Datediff > LockedHours Then
                                    mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                    MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                    addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                    Exit Sub
                                End If
Jump:
                            End If
                        Else
                            markStageOut()
                        End If
                    End If
#End Region
                End If
            End If
            'End of The Locking Stage In Sigma
        End If
    End Sub

    Private Sub OperationParametersListDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles OperationParametersListDataGridView.CellEndEdit
        Dim prmDgv As DataGridView = OperationParametersListDataGridView 'dfgdfgdfg

        Dim prmVal As String = TryCast(prmDgv.CurrentRow.Cells("ParameterValue").Value, String)
        If prmVal Is Nothing Then prmVal = ""

        ' Resistance reading (StageOhmMeasurement, e.g. R01H83931B ELECTRICAL TEST): must be a number in ohm.
        ' A reading at/above the limit is kept (the board may be booked as Fail with it) but warned about;
        ' markStageOut blocks a Pass with it.
        If stageOhmConfig IsNot Nothing AndAlso stageOhmConfig.IsReadingParameter(Convert.ToString(prmDgv.CurrentRow.Cells("ParameterName").Value)) Then
            If prmVal.Trim() = "" Then Exit Sub
            Dim readingName As String = Convert.ToString(prmDgv.CurrentRow.Cells("ParameterName").Value)
            Dim ohms As Double
            If Not SigmaDataHandler.TryParseOhmReading(prmVal, ohms) Then
                addStatus(readingName & ": enter the measured resistance as a number in Ohm (e.g. 0.25)", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                Exit Sub
            End If
            prmDgv.CurrentRow.Cells("ParameterValue").Value = ohms.ToString(System.Globalization.CultureInfo.InvariantCulture)
            If ohms >= stageOhmConfig.LimitOhm AndAlso Not cmbPassFail.Text.ToUpper() = "FAIL" Then
                addStatus(readingName & " = " & ohms.ToString(System.Globalization.CultureInfo.InvariantCulture) & " Ohm is not below " & stageOhmConfig.LimitText() & " Ohm. This board cannot be staged out as Pass - select Fail.", True)
            End If
            Exit Sub
        End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "SMT Line" Then
            If Not IsNumeric(prmVal) Then
                addStatus("Enter a numeric value for SMT line number", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                Exit Sub
            Else
                prmDgv.CurrentRow.Cells("ParameterValue").Value = CStr(CInt(prmVal)) 'remove leading zeros if any
            End If
            If CInt(prmVal) < 1 Or CInt(prmVal) > 5 Then
                addStatus("Enter a value between 1 to 5 for SMT line number", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                Exit Sub
            End If
        End If

        'If prmDgv.CurrentRow.Cells("ParameterName").Value = "License Keys" Then
        '    Dim datakeys = mySig.getdata(productId_d)
        '    Dim keyvalue = Split(datakeys, ";")
        '    Dim keycolor = keyvalue(1)
        '    Dim Parametervaluekeycolor = prmDgv.CurrentRow.Cells("ParameterValue").Value
        '    If Not Parametervaluekeycolor = keycolor Then
        '        addStatus("Data Key color do not match with given Color in Product Master", True)
        '        prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
        '        Exit Sub
        '    End If

        'End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Tested Serial No / Panel ID" Then 'To remove -T and -B from Panel ID in IONIC CONTAMINATION stage
            If prmVal.ToUpper().Contains("-B") Or prmVal.ToUpper().Contains("-T") Then
                prmDgv.CurrentRow.Cells("ParameterValue").Value = prmVal.Substring(0, prmVal.IndexOf("-"))
            End If

            Dim parameterValue = Convert.ToString(prmDgv.CurrentRow.Cells("ParameterValue").Value)

            If MessageBox.Show($"Please confirm the entered value {parameterValue} is correct", "SigmaEms", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                If Environment.MachineName.ToLower() = "cendtp1415" Then
                    CreateFolderWithProdcutDetails(Machines.IonicContamination, parameterValue)
                End If
            Else
                prmDgv.CurrentRow.Cells("ParameterValue").Value = String.Empty
            End If
        End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Stencil Tooling code" Then
            '``And Not (cmbStage.Text.ToUpper.Contains("SOLDER PASTE PRINTING BOTTOM") Or cmbStage.Text.ToUpper.Contains("SOLDER PASTE PRINTING TOP")) 

            Dim side As String = ""

            If cmbStage.Text.ToUpper.Contains("SOLDER PASTE PRINTING BOTTOM") Then
                side = "BOT"
            ElseIf cmbStage.Text.ToUpper.Contains("SOLDER PASTE PRINTING TOP") Then
                side = "TOP"
            End If

            Dim Productcode As String = cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf(" "))
            Dim Stencilcode As String = Convert.ToString(prmDgv.CurrentRow.Cells("ParameterValue").Value)
            If Stencilcode.Trim() = "" Then Exit Sub

            ' Match ignoring case and all whitespace (SigmaDataHandler.NormalizeToolingCode). The old call
            ' passed the side as the stencil code, so it never found a match and rejected every entry.
            Dim matchedStencil As String = mySig.GetStencilCode(Productcode.Trim(), Stencilcode, side)
            If matchedStencil = "" Then
                addStatus("Enter the correct Stencil Tooling Code", True)
                Dim masterCodes As List(Of String) = mySig.GetStencilCodesForProduct(Productcode.Trim(), side)
                If masterCodes.Count = 0 Then
                    MessageBox.Show("Stencil tooling code is not updated in master list for " & Productcode.Trim())
                Else
                    MessageBox.Show("The Correct Stencil Tooling Code is - " & String.Join(" OR ", masterCodes))
                End If
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                Exit Sub
            End If
            prmDgv.CurrentRow.Cells("ParameterValue").Value = matchedStencil
            Exit Sub
        End If


        'If cmbStage.Text.ToUpper.Contains("SOLDER PASTE PRINTING TOP") And prmDgv.CurrentRow.Cells("ParameterName").Value = "Stencil Tooling code" Then
        '    Dim Productcode As String = cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf(" "))
        '    Dim stencililst As List(Of String) = mySig.GetStencilCodeToporBOT("Productcode", "TOP")
        '    Dim Stencilcode As String = prmDgv.CurrentRow.Cells("ParameterValue").Value

        '    If Not stencililst.Contains(Stencilcode) Then
        '        addStatus("Enter the correct Stencil Tooling Code", True)
        '        MessageBox.Show("The Correct Stencil Tooling Code is - " & mySig.GetStencilCode(Productcode.Trim()))
        '        prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
        '        Exit Sub
        '    End If
        'End If



        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Squeegee Tooling code" Then

            Dim Productcode As String = cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf(" "))

            Dim squeegeetoollingcode As String = Convert.ToString(prmDgv.CurrentRow.Cells("ParameterValue").Value)
            If squeegeetoollingcode.Trim() = "" Then Exit Sub

            Dim squeezeelist As List(Of String) = mySig.GetSqueegeeList(Productcode.Trim())

            ' Match ignoring case and all whitespace; store the master list's spelling.
            Dim matchedSqueegee As String = SigmaDataHandler.FindToolingCode(squeegeetoollingcode, squeezeelist)
            If matchedSqueegee <> "" Then
                prmDgv.CurrentRow.Cells("ParameterValue").Value = matchedSqueegee
            Else
                addStatus("Enter correct Squeegee tooling code", True)
                MessageBox.Show("Correct Squeegee tooling code is - " & String.Join(" OR ", squeezeelist))
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
            End If
            Exit Sub
        End If




        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Test Result Value" Then
            If Not IsNumeric(prmVal) Then
                addStatus("Enter the correct tested value", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                prmDgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
                Exit Sub
            End If
        End If


        If SNbdata(4) = "CAPACITANCE MEASUREMENT" And prmDgv.CurrentRow.Cells("ParameterName").Value = "Capacitance" And Not cmbPassFail.Text.ToUpper = "FAIL" Then

            Dim parametervalue As String = prmDgv.CurrentRow.Cells("ParameterValue").Value
            Dim prmint As Double
            Dim result As String


            If parametervalue = "" Then
                addStatus("Update Parameter Values", True)
                Exit Sub
            End If

            If parametervalue.ToUpper.Contains("UF") Then
                parametervalue = parametervalue.ToUpper.Replace("UF", "")
                If parametervalue = "" Then
                    addStatus("Update correct Parameter Values", True)
                    Exit Sub
                End If

                prmint = Convert.ToDouble(parametervalue)
                If prmint < 4.9316 Or prmint > 7.3974 Then
                    addStatus("Comsumption value should be between 4.9316 µF to 7.3974 µF", True)
                    prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                    Exit Sub
                End If
            Else
                If parametervalue = "" Then
                    addStatus("Update correct Parameter Values", True)
                    Exit Sub
                End If
                prmint = Convert.ToDouble(parametervalue)
                If prmint < 4.9316 Or prmint > 7.3974 Then
                    addStatus("Consumption value should be between 4.9316 µF to 7.3974 µF", True)
                    prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                    Exit Sub
                End If
            End If
        End If

        If SNbdata(4) = "CAPACITANCE MEASUREMENT-01" And prmDgv.CurrentRow.Cells("ParameterName").Value = "Capacitance" And Not cmbPassFail.Text.ToUpper = "FAIL" Then
            Dim parametervalue As String = prmDgv.CurrentRow.Cells("ParameterValue").Value
            Dim prmint As Double
            Dim result As String

            If parametervalue = "" Then
                addStatus("Update Parameter Values", True)
                Exit Sub
            End If

            If parametervalue.ToUpper.Contains("UF") Then
                parametervalue = parametervalue.ToUpper.Replace("UF", "")
                If parametervalue = "" Then
                    addStatus("Update correct Parameter Values", True)
                    Exit Sub
                End If

                prmint = Convert.ToDouble(parametervalue)
                If prmint < 0.10616 Or prmint > 0.15924 Then
                    addStatus("Comsumption value should be between 0.10616µF to  0.15924µF ", True)
                    prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                    Exit Sub
                End If
            Else
                If parametervalue = "" Then
                    addStatus("Update correct Parameter Values", True)
                    Exit Sub
                End If
                prmint = Convert.ToDouble(parametervalue)
                If prmint < 0.10616 Or prmint > 0.15924 Then
                    addStatus("Consumption value should be between 0.10616µF to  0.15924µF ", True)
                    prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                    Exit Sub
                End If
            End If
        End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Test Result Value" Then
            If Not IsNumeric(prmVal) Then
                addStatus("Enter the correct tested value", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                prmDgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
                Exit Sub
            End If
        End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Starting Resistivity" Then
            If prmDgv.CurrentRow.Cells("ParameterValue").Value > 550 Then
                addStatus("Enter the correct  value", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                prmDgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            ElseIf prmDgv.CurrentRow.Cells("ParameterValue").Value < 400 Then
                addStatus("Enter the correct  value", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                prmDgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            End If
            Exit Sub
        End If
        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Sensitivity" Then
            If Not prmDgv.CurrentRow.Cells("ParameterValue").Value = 3 Then
                addStatus("Enter the correct tested value", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                prmDgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
                Exit Sub
            End If
        End If
        If prmDgv.CurrentRow.Cells("ParameterName").Value = "% IPA" Then
            If prmDgv.CurrentRow.Cells("ParameterValue").Value > 77 Then
                addStatus("Enter the correct  value", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                prmDgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            ElseIf prmDgv.CurrentRow.Cells("ParameterValue").Value < 73 Then
                addStatus("Enter the correct  value", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
                prmDgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            End If
            Exit Sub
        End If

        'If cmbProducts.Text.Contains("ABB Stonehouse") Then
        If prmDgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Part No." Then
            Dim grnNumber As String = mySig.GetOptionsForAParameterFromProductMaster(cmbProducts.SelectedValue, prmDgv.CurrentRow.Cells("ParameterName").Value)
            Dim solderPartNumberDesc As String = mySig.GetOptionsForAParameterFromProductMaster(cmbProducts.SelectedValue, "Solder wire Description")

            Dim partNumberList = grnNumber.Split(";")

            Dim solderPartNumberDescList = solderPartNumberDesc.Split(";")


            If partNumberList.Length = solderPartNumberDescList.Length Then

                For i = 0 To partNumberList.Length - 1

                    If Not String.IsNullOrEmpty(prmDgv.CurrentRow.Cells("ParameterValue").Value) Then
                        If prmDgv.CurrentRow.Cells("ParameterValue").Value.ToString().ToUpper() = partNumberList(i).ToUpper() Then
                            For Each dataRow As DataGridViewRow In prmDgv.Rows
                                If dataRow.Cells(1).Value = "Solder wire Description" Then
                                    dataRow.Cells(2).Value = solderPartNumberDescList(i)
                                    Return
                                    'Else
                                    'dataRow.Cells(2).Value = String.Empty
                                End If
                            Next
                        End If
                    End If
                Next

            End If
            For Each dataRow As DataGridViewRow In prmDgv.Rows
                If dataRow.Cells(1).Value = "Solder wire Description" Then
                    dataRow.Cells(2).Value = String.Empty
                End If
            Next
            prmDgv.CurrentRow.Cells("ParameterValue").Value = String.Empty
            MsgBox(String.Format("Solder wire Part No. not macthing with the Product Master Data.{0}Please Contact Product Engineer", vbLf))


        End If
        'End If
        Dim average As Double = 0
        Dim count As Integer = 0

        For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
            If prmRow.IsNewRow Then Continue For ' Skip the new row

            Dim prmName As String = Convert.ToString(prmRow.Cells("ParameterName").Value)
            prmVal = Convert.ToString(prmRow.Cells("ParameterValue").Value)


            If prmName = "COATING THICKNESS A" Or
               prmName = "COATING THICKNESS B" Or
               prmName = "COATING THICKNESS C" Or
               prmName = "COATING THICKNESS D" Or
               prmName = "COATING THICKNESS E" Then

                If Not String.IsNullOrEmpty(prmVal) AndAlso IsNumeric(prmVal) Then
                    average += Double.Parse(prmVal)
                    count += 1
                Else
                    prmRow.Cells("ParameterValue").Value = "" ' Clear invalid value
                End If
            End If

            If prmName = "COATING THICKNESS AVERAGE" And count > 0 Then
                prmRow.Cells("ParameterValue").Value = average / count
                prmRow.ReadOnly = True ' Makes the entire row read-only
            End If
        Next

        Dim Coatingthicknesslist As New List(Of String) From {"COATING THICKNESS A", "COATING THICKNESS B", "COATING THICKNESS C", "COATING THICKNESS D", "COATING THICKNESS E"}

        If Coatingthicknesslist.Contains(prmDgv.CurrentRow.Cells("ParameterName").Value) Then
            Dim thickness As Integer = Convert.ToInt32(prmDgv.CurrentRow.Cells("ParameterValue").Value)
            If thickness < 27 OrElse thickness > 125 Then
                addStatus("Coating thickness values should be between 27-125", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
            End If
        End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "ACHIVED VISCOSITY" Then
            Dim Viscosity As Integer = Convert.ToInt32(prmDgv.CurrentRow.Cells("ParameterValue").Value)
            If Viscosity < 16 OrElse Viscosity > 22 Then
                addStatus("Viscosity values should be between 16-22", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
            End If
        End If


        If prmDgv.CurrentRow.Cells("ParameterName").Value = "ACHIVED TEMPRATURE" Then
            Dim AchievedTemperature As Integer = Convert.ToInt32(prmDgv.CurrentRow.Cells("ParameterValue").Value)
            If AchievedTemperature < 18 OrElse AchievedTemperature > 30 Then
                addStatus("Viscosity values should be between 18-30", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
            End If
        End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "ACHIVED HUMIDITY" Then
            Dim Viscosity As Integer = Convert.ToInt32(prmDgv.CurrentRow.Cells("ParameterValue").Value)
            If Viscosity < 30 OrElse Viscosity > 60 Then
                addStatus("Viscosity values should be between 30-60", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
            End If
        End If

        If prmDgv.CurrentRow.Cells("ParameterName").Value = "ACTUAL HARDNESS VALUE" Then
            Dim Viscosity As Integer = Convert.ToInt32(prmDgv.CurrentRow.Cells("ParameterValue").Value)
            If Viscosity < 70 OrElse Viscosity > 84 Then
                addStatus("Viscosity values should be between 78-84", True)
                prmDgv.CurrentRow.Cells("ParameterValue").Value = ""
            End If
        End If

    End Sub

    Private Sub OperationSubAssembliesListDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles OperationSubAssembliesListDataGridView.CellEnter
        'Lookup the next customer serial number to be linked
        If cmbProducts.Text.Contains("Thales") Then
            If OperationSubAssembliesListDataGridView.CurrentRow.Cells("SubAssemblyProductCode").Value = "Customer Serial No." Then
                Dim nextCustSlNb As String = mySig.getNextCustomerSlNbForPrdId(CLng(cmbProducts.SelectedValue), cmbWoNb.Text)
                If MsgBox("Customer serial number to be used: " & nextCustSlNb & ". Are you sure to use this serial number?", MsgBoxStyle.YesNo) = MsgBoxResult.No Then
                    Exit Sub
                End If
                If nextCustSlNb.Length > 0 Then
                    OperationSubAssembliesListDataGridView.CurrentRow.Cells("SubAssemblySlNb").Value = nextCustSlNb
                    OperationSubAssembliesListDataGridView.CurrentRow.Cells("SubAssemblySlNb").ReadOnly = True
                Else
                    OperationSubAssembliesListDataGridView.CurrentRow.Cells("SubAssemblySlNb").ReadOnly = False
                End If
            End If
        End If
    End Sub

    Private Sub OperationSubAssembliesListDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles OperationSubAssembliesListDataGridView.CellEndEdit
        Dim ProductName = mySig.getPrdNameAndWoIdForASerialNb(Sn.ToString())

        Dim saDgv As DataGridView = OperationSubAssembliesListDataGridView
        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Customer Serial No." Then 'Same customer serial number can't be linked to same product twice
            If Not ((cmbStage.Text.Contains("BOX BUILD") And cmbProducts.Text.Contains("-RMA") And cmbProducts.Text.StartsWith("A05") And cmbProducts.Text.StartsWith("T09")) Or cmbProducts.Text.Contains("ABT-LVP_BOX BUILD")) Then
                If mySig.getProductIdForACustomerSerialNb(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value, CLng(cmbProducts.SelectedValue)) = CLng(cmbProducts.SelectedValue) Then
                    addStatus("Customer serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is already linked to this product", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub


                End If
            End If
        End If
        If cmbProducts.Text.StartsWith("T09") Then
            Dim prodcutkey As String = cmbProducts.Text.ToString.Substring(0, cmbProducts.Text.ToString.IndexOf("-"))
            If mySig.checksubassemblies(prodcutkey, UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value))(prodcutkey) > 0 Then
                addStatus("Customer serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is already linked to this product", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
        End If


#Region "Serial Number Blocking Control"

        Dim SerialNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

        Dim BlockedSerialNb As DataTable
        BlockedSerialNb = mySig.BlockedSerialNbWIP(SerialNb, cmbStage.Text)
        If BlockedSerialNb.Rows.Count > 0 Then
            MsgBox("The Serial Number " & Sn.ToString() & "is blocked.Please contact Quality team.")
            addStatus("Serial number '" & Sn.ToString() & "' is blocked. Please contact Quality team", True)
            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
            Exit Sub
        End If


#End Region

        'customer Serial number validation before lounching Sigma
        If cmbProducts.Text.Contains("T05-Thales TOSA (SOPHIE)") And saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Customer Serial No." Then
            Dim CustSerialNb As DataTable = New DataTable()
            'Dim ProductName = mySig.getPrdNameAndWoIdForASerialNb(Sn.ToString())
            Dim CustomerSerialNb = saDgv.CurrentRow.Cells("SubAssemblySlNb").Value
            CustSerialNb = mySig.GetCustomerSerilNB(CustomerSerialNb, ProductName.Rows(0)("ProductCode").ToString())
            Dim CountofSerilNb = CustSerialNb.Rows.Count
            If CountofSerilNb > 0 Then
                Dim sl As String = CustSerialNb.Rows(0)("CustomerSerialNb").ToString
                MsgBox("Customer serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is already shipped to Customer")
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
        End If

        If cmbProducts.Text.StartsWith("T06") And cmbStage.Text.Contains("CUSTOMER LABEL PLACEMENT") Then
            Dim CustSNPattern As DataTable = New DataTable()
            CustSNPattern = mySig.GetCustomerSerialNbPattern(ProductName.Rows(0)("ProductCode").ToString())
            Dim CountPattern = CustSNPattern.Rows.Count
            If CountPattern > 0 Then
                Dim Pattern = CustSNPattern.Rows(0)("SubAssemblyPattern").ToString
                If Pattern.StartsWith("E") Or Pattern.StartsWith("F") Then
                    Dim CustomerSerialNb = saDgv.CurrentRow.Cells("SubAssemblySlNb").Value.ToString
                    Dim Ptn = Pattern.Substring(0, 6)
                    Dim CustmSN = CustomerSerialNb.Substring(0, 6)
                    If Ptn <> CustmSN Then
                        addStatus("'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is not in required format", True)
                        addStatus("Required format: " & Pattern, True)
                        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                        Exit Sub
                    End If
                End If
            End If
        End If

        'Product part number validation
        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Product Part Number" Then
            Dim SubassmblVlue As DataTable = New DataTable()
            SubassmblVlue = mySig.GetProductNameFromSubbassembly(ProductName.Rows(0)("ProductCode").ToString())
            Dim CountPattern = SubassmblVlue.Rows.Count
            If CountPattern > 0 Then
                Dim SubProductPattern = SubassmblVlue.Rows(0)("SubAssemblyPattern").ToString
                Dim SubProducvalue = saDgv.CurrentRow.Cells("SubAssemblySlNb").Value.ToString
                If SubProductPattern <> SubProducvalue Then
                    MsgBox("PartNumber " & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & " is not Matching")
                    Exit Sub
                End If
            End If
        End If

        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Neuron ID" Then 'Neuron ID Should be Unique in Both the S08 Part Numbers
            If mySig.GetUniqueSubAssemblies(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value, "Neuron ID") Then
                addStatus("Neuron ID is already linked", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
        End If

        ''T122 Project SIM card placement validation
        If cmbStage.Text.Contains("SIM CARD PLACEMENT") And (saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "IMSI No." Or saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "ICC-ID No.") Then
            If mySig.GetUniqueSubAssemblies(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value, "IMSI No.") Then
                addStatus("IMSI No. is already linked", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            If mySig.GetUniqueSubAssemblies(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value, "ICC-ID No.") Then
                addStatus("ICC-ID No. is already linked", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
        End If

        If cmbStage.Text.Contains("POST LOAD INSPECTION 1") And (saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "IMSI No.") Then
            Dim IMSI As DataTable = New DataTable()
            IMSI = mySig.GetIMSINo(SerialNb)
            If saDgv.CurrentRow.Cells("SubAssemblySlNb").Value <> IMSI.Rows(0)("SubAssemblySerialNb").ToString() Then
                MsgBox("IMSI No. is not matching")
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
        End If


        'MAC ID and Sotas project
        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "MAC ID" And cmbProducts.Text.Contains("CBC LITE") Then

            If mySig.GetUniqueSubAssemblies(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value, "MAC ID") Then
                addStatus("MAC ID is already linked", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            If Not mySig.IsValidMacId(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value) Then
                addStatus("MAC ID is not valid", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
            Dim pattern As String = "^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$"
            Dim regex As New Regex(pattern)

            If regex.IsMatch(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value) Then

            Else
                MessageBox.Show("Invalid MAC ID format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

        End If

        'A16 Hitachi Energy - MAC ID scanned at ONLINE PROGRAMMING must be in MasterList.MACIDforHitachiA16
        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "MAC ID" And cmbProducts.Text.StartsWith("A16") And cmbStage.Text.Contains("ONLINE PROGRAMMING") Then
            Dim hitachiMacId As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value.ToString().Trim())
            If Not mySig.IsValidHitachiA16MacId(hitachiMacId) Then
                MessageBox.Show("This MAC ID '" & hitachiMacId & "' is Incorrect", "MAC ID Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                addStatus("This MAC ID '" & hitachiMacId & "' is Incorrect", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            'Same MAC ID must not be married to a different serial number
            Dim linkedSerialNb As String = mySig.GetSerialNbForLinkedMacId(hitachiMacId, txtSerialNb.Text)
            If linkedSerialNb <> "" Then
                MessageBox.Show("This MAC ID '" & hitachiMacId & "' is already present in Serial Number '" & linkedSerialNb & "'", "MAC ID Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                addStatus("MAC ID '" & hitachiMacId & "' is already present in Serial Number '" & linkedSerialNb & "'", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            addStatus("MAC ID '" & hitachiMacId & "' verified", False)
        End If
        'Licence key verification

        'Dim datakeys = mySig.getdata(productId_d)
        'Dim keyvalue = Split(datakeys, ";")
        'Dim productdesc = keyvalue(0)
        'Dim color = keyvalue(1)

        'If cmbStage.Text.Contains("LICENSE KEY ASSEMBLY") And saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "DataKey Product Code" Then

        '    If color.ToString().ToUpper().Contains("RED") Then
        '        If Not UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value) = "A161KHW001480R0006" Then
        '            addStatus("Product Code'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not Match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
        '            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
        '            Exit Sub
        '        End If
        '    ElseIf color.ToString().ToUpper().Contains("GREEN") Then
        '        If Not UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value) = "A161KHW001480R0003" Then
        '            addStatus("Product Code'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not Match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
        '            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
        '            Exit Sub
        '        End If
        '    ElseIf color.ToString().ToUpper().Contains("WHITE") Then
        '        If Not UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value) = "A161KHW001480R0008" Then
        '            addStatus("Product Code'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not Match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
        '            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
        '            Exit Sub
        '        End If
        '    End If
        'End If

        'If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "DataKeys" Then

        '    'Dim keycolor = keyvalue(1)
        '    Dim productCode = mySig.getProductCodeForASerialNb(UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value))
        '    If productdesc.Contains("P4LV") Then
        '        If Not productCode = "A161KHW002390R0001_L" And Not productCode = "A161KHW002390R0001_G" Then
        '            addStatus("Serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not belong to product code '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
        '            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
        '            Exit Sub
        '        End If
        '    ElseIf productdesc.Contains("P4LX") Then
        '        If Not productCode = "A161KHW002391R0001_L" Or productCode = "A161KHW002391R0001_G" Then
        '            addStatus("Serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not belong to product code '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
        '            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
        '            Exit Sub
        '        End If
        '    ElseIf productdesc.Contains("P4LTB") Then
        '        If Not productCode = "A161KHW001223R0003_L" Or productCode = "A161KHW001223R0003_G" Then
        '            addStatus("Serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not belong to product code '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
        '            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
        '            Exit Sub
        '        End If
        '    ElseIf productdesc.Contains("O4CVA") Then
        '        If Not productCode = "A161KHW001763R0005_L" Or productCode = "A161KHW001763R0005_G" Then
        '            addStatus("Serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not belong to product code '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
        '            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
        '            Exit Sub
        '        End If
        '    End If
        'End If

        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Accessories Packing" Then
            If cmbProducts.Text.Contains("A161KHW000615R0002") Or cmbProducts.Text.Contains("A161KHW000623R0101") Or cmbProducts.Text.Contains("A161KHW001853R0001") Or cmbProducts.Text.Contains("A161KHW000601R0002") Or cmbProducts.Text.Contains("A161KHW000621R0001") Or cmbProducts.Text.Contains("A161KHW000628R0102") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACC" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A161KHW002304R0001_L") Or cmbProducts.Text.Contains("A161KHW002304R0001_G") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACCE5TH1-" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A161KHW002310R0001_L") Or cmbProducts.Text.Contains("A161KHW002310R0001_G") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACCE5TC1-" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A161KHW001356R0004_L") Or cmbProducts.Text.Contains("A161KHW001356R0004_G") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACCP4RXA1-" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A16HENF472310R0004_L") Or cmbProducts.Text.Contains("A16HENF472310R0004_G") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACCR1BC-" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A1631760181") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACCE5TH2-" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If

            ElseIf cmbProducts.Text.Contains("A1631760180") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACCP4RXA2-" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A16HENF209652R0002") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> "ACCI9BJ-" & SL Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If

            ElseIf cmbProducts.Text.Contains("A161KHW001566R0005") Then
                If (UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)) <> ("ACCHF-" & SL Or "ACCV9PC-" & SL Or "ACCV9MW-" & SL Or "ACCKERA-" & SL Or "ACCRM8-" & SL) Then
                    addStatus("Accessories '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' Do not match'" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A161KHW000911R0001") Then
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

                If Not (subAssemblySlNb = "ACC01911" & SL Or subAssemblySlNb = "ACC02911" & SL Or
        subAssemblySlNb = "ACC" & mySig.getSubassemblyforG3LC(SL) Or subAssemblySlNb = "ACC" & mySig.getSubassemblyforG1LB(SL)) Then
                    addStatus("Accessories '" & subAssemblySlNb & "' Do not match '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            ElseIf cmbProducts.Text.Contains("A161KHW000600R0001") Then
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                Dim sl1 = "ACC" & mySig.getSubassemblyforG1LB(SL)
                Dim sl2 = "ACC" & mySig.getSubassemblyforG3LC(SL)
                If Not (subAssemblySlNb = sl1 Or subAssemblySlNb = sl2) Then
                    addStatus("Accessories '" & subAssemblySlNb & "' Do not match '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                End If
            End If
        End If
#Region "InitoMarry"
        Dim clipQrLabelValue As String = String.Empty
        Dim kituanvalue As String = String.Empty
        Dim ExternalDeviceCode As String = String.Empty
        Dim STRIPUPCLABEL As String = String.Empty

        Dim stripupc As String = String.Empty
        Dim dcupc As String = String.Empty
        Dim spfsUpc As String = String.Empty

        For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows

            Dim productCodeCell = row.Cells("SubAssemblyProductCode").Value
            Dim SubassemblyproductCode As String = If(productCodeCell IsNot Nothing AndAlso Not IsDBNull(productCodeCell), productCodeCell.ToString().ToUpper(), String.Empty)

            Dim serialNumberCell = row.Cells("SubAssemblySlNb").Value
            Dim serialNumber As String = If(serialNumberCell IsNot Nothing AndAlso Not IsDBNull(serialNumberCell), serialNumberCell.ToString(), String.Empty)

            ' Check and assign values based on the product code
            Select Case SubassemblyproductCode
                Case "CLIP QR LABEL"
                    clipQrLabelValue = serialNumber
                Case "KIT UAN"
                    kituanvalue = serialNumber
                Case "EXTERNAL DEVICE CODE"
                    ExternalDeviceCode = serialNumber
                Case "STRIP UPC LABEL"
                    STRIPUPCLABEL = serialNumber
                Case "SPFS UPC"
                    spfsUpc = serialNumber
            End Select
        Next

        If cmbStage.Text.Contains("MECHANICAL ASSEMBLY 2") Then
            If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Customer Serial No." And cmbProducts.Text.Contains("IN1") Then
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                If subAssemblySlNb.Length <> 8 Or Not subAssemblySlNb.All(Function(c) Char.IsLetterOrDigit(c)) Then
                    addStatus("Scan the Valid Device Code", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                    Exit Sub
                End If
            End If
        End If


        If cmbStage.Text.Contains("ACCESSORIES PACKING") And cmbWoNb.Text <> "EPB251894-01" Then
            If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "DC UPC Label" And cmbProducts.Text.Contains("IN1") Then
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

                If clipQrLabelValue = "" Then
                    addStatus("First Scan the CLIP QR Lable", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                    Exit Sub
                End If

                Dim isdcupcexists As String = mySig.CheckDCUPCExists(subAssemblySlNb).Replace("DC", "")

                If isdcupcexists = "" Then
                    addStatus("Scan Valid DC UPC", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                    Exit Sub
                End If

                If Not clipQrLabelValue.Contains(isdcupcexists) Then
                    addStatus(subAssemblySlNb & " DC UPC Is Not a valid entry", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                    Exit Sub
                End If
                If (Not String.IsNullOrEmpty(clipQrLabelValue) And subAssemblySlNb = clipQrLabelValue) Or subAssemblySlNb.ToString().Length < 10 Then
                    If subAssemblySlNb = clipQrLabelValue Then
                        addStatus(subAssemblySlNb & "' not a Valid Entry", True)
                        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                        Exit Sub
                    End If
                End If
                Exit Sub
            End If

            Dim result As Tuple(Of String, String) = mySig.GetSerialNumberforSubassembleySdevicecode(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

            If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Customer Serial No." And cmbProducts.Text.Contains("IN1") Then
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                Dim SerialNumber As String = result.Item1

                If SerialNumber Is Nothing Or SerialNumber = "" Then
                    addStatus("Scan Correct Customer Serial Number " & subAssemblySlNb, True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If


                If result.Item2 <> "Closed" Then
                    addStatus("Scanned Device Code not completed DFT" & subAssemblySlNb, True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If

                Dim rowCount As Integer = mySig.checkdevicecode(cmbWoNb.Text, subAssemblySlNb)

                If rowCount >= 1 Then
                    addStatus("This DeviceCode " & subAssemblySlNb & " is already scanned ", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If
                'If mySig.GetSubassforInito(UCase(saDgv.Rows(0).Cells("SubAssemblySlNb").Value.ToString())) <> subAssemblySlNb Then
                '    addStatus("Code '" & subAssemblySlNb & "' Do not match '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                '    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                'End If

                'For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows

                '    If row.Cells("SubAssemblyProductCode").Value.ToString().Contains("IN1A-D") Then
                '        row.Cells("SubAssemblySlNb").Value = SerialNumber
                '    End If
                'Next

            End If

            If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "CLIP QR Label" Then
                If UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value).ToString().Length < 4 Or Not UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value).ToString().Contains("CLIP") Then
                    addStatus("Scan Valid Clip Qr", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                Dim isclipavailable As String = ""


                If subAssemblySlNb.Contains("_") Then
                    isclipavailable = subAssemblySlNb.Substring(0, subAssemblySlNb.IndexOf("_"))
                    If Not cmbProducts.Text.Contains(isclipavailable) Then
                        addStatus("Scanned CLip No is Not Matching", True)
                        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                        Exit Sub
                    End If
                Else
                    addStatus("Scan Valid Clip Qr", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If
            End If

            If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value.ToString().Contains("IN1A-D") Then
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                Dim CustomerSerilNb As String = String.Empty

                For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows
                    If row.Cells("SubAssemblyProductCode").Value.ToString().Contains("Customer Serial No.") Then
                        CustomerSerilNb = row.Cells("SubAssemblySlNb").Value
                    End If
                Next

                If CustomerSerilNb Is Nothing Or CustomerSerilNb = "" Then
                    addStatus("First Scan the Customer Serial Number ", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                Else

                    Dim SNtuple As Tuple(Of String, String) = mySig.GetSerialNumberforSubassembleySdevicecode(CustomerSerilNb)
                    If saDgv.CurrentRow.Cells("SubAssemblySlNb").Value <> SNtuple.Item1 Then
                        addStatus("Scanned Parent Serial Number is not Matching with the Customer Serial No.", True)
                        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                        Exit Sub
                    End If
                End If
            End If

        End If

        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "External Device Code" And cmbProducts.Text.Contains("IN1") Then
            Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

            Dim rowCount As Integer = mySig.checkdevicecode(cmbWoNb.Text, subAssemblySlNb)

            If mySig.getdcupcdatafordevicecode(ExternalDeviceCode, cmbWoNb.Text)(0) Is Nothing Then
                addStatus("DC UPC Not found for Device Code " & ExternalDeviceCode, True)
                Exit Sub
            Else
                dcupc = mySig.getdcupcdatafordevicecode(ExternalDeviceCode, cmbWoNb.Text)(0)
            End If

            'Dim stripdata As List(Of String) = mySig.getstripandspfsupc(dcupc)

            'If stripdata.Count < 2 Then
            '    addStatus("STRIP UPC Or SPFS data is not found for Scanned Device DCUPC", True)
            '    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
            '    Exit Sub
            'End If

            'stripupc = stripdata(0)
            'dcupc = stripdata(1)
            'spfsUpc = stripdata(2)

            If rowCount < 1 Then
                addStatus("Scan Correct External Device Code", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(kituanvalue) And kituanvalue <> subAssemblySlNb Then
                addStatus("ExternalDeviceCode " & subAssemblySlNb & " Do not match with KIT UAN subAssemblySlNb ", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

        End If

        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "KIT UAN" And cmbProducts.Text.Contains("IN1") Then
            Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

            Dim rowCount As Integer = mySig.checkdevicecode(cmbWoNb.Text, subAssemblySlNb)

            If rowCount < 1 Then
                addStatus("Scan Correct kIT UAN Device Code", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(ExternalDeviceCode) And ExternalDeviceCode <> subAssemblySlNb Then
                addStatus("Kit UAN " & subAssemblySlNb & " Do not match with External Device Code subAssemblySlNb ", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

        End If

        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value.ToString().ToUpper() = "STRIP UPC LABEL" And cmbProducts.Text.Contains("IN1") Then

            If ExternalDeviceCode = "" Then
                addStatus("First Scan the External Device Code", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

            If mySig.getdcupcdatafordevicecode(ExternalDeviceCode, cmbWoNb.Text)(0) Is Nothing Then
                addStatus("DC UPC Not found for Device Code " & ExternalDeviceCode, True)
                Exit Sub
            Else
                dcupc = mySig.getdcupcdatafordevicecode(ExternalDeviceCode, cmbWoNb.Text)(0)
            End If
            Dim stripdata As List(Of String) = mySig.getstripupc(dcupc)

            If stripdata.Count < 2 Then
                addStatus("STRIP UPC Or SPFS data is not found for Scanned Device DCUPC", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            stripupc = stripdata(0)
            dcupc = stripdata(1)
            'spfsUpc = stripdata(2)

            Dim number As Long
            If Not Long.TryParse(subAssemblySlNb, number) Or subAssemblySlNb.ToString().Length < 10 Then
                addStatus(saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & " is not an valid entry", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
            'If String.Concat(spfsUpc, STRIPUPCLABEL).Length > 0 Then
            '    If spfsUpc = STRIPUPCLABEL Then
            '        addStatus("SPFSUPC and SRIPUPC should not be same", True)
            '        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
            '        Exit Sub
            '    End If
            'End If

            If Not stripdata.Contains(subAssemblySlNb) Then
                addStatus("Scanned Strip UPC Not Matching with DCUPC Strip label", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

        End If

        If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "SPFS UPC" And cmbProducts.Text.Contains("IN1") Then
            Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
            If ExternalDeviceCode = "" Then
                addStatus("First Scan the External Device Code", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
            Dim number As Long
            If Not Long.TryParse(subAssemblySlNb, number) Or subAssemblySlNb.ToString().Length < 10 Then
                addStatus(saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & " is not an valid entry", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If

            If mySig.getdcupcdatafordevicecode(ExternalDeviceCode, cmbWoNb.Text)(0) Is Nothing Then
                addStatus("DC UPC Not found for Device Code " & ExternalDeviceCode, True)
                Exit Sub
            Else
                dcupc = mySig.getdcupcdatafordevicecode(ExternalDeviceCode, cmbWoNb.Text)(0)
            End If

            Dim stripdata As List(Of String) = mySig.getspfsupc(dcupc)

            If stripdata.Count < 2 Then
                addStatus("STRIP UPC Or SPFS data is not found for Scanned Device DCUPC", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
            stripupc = stripdata(0)
            dcupc = stripdata(1)
            'spfsUpc = stripdata(2)

            If Not stripdata.Contains(subAssemblySlNb) Then
                addStatus("Scanned SPFS UPC Not Matching with Device DCUPC", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                Exit Sub
            End If
        End If

        If saDgv.CurrentRow.Index = saDgv.RowCount - 1 Then 'if it is last row move focus to serial number
            txtSerialNb.Focus()
        End If
#End Region
        Dim ProductDict As New Dictionary(Of String, List(Of String)) From {
            {"ASOP170018000", New List(Of String) From {"ASOC170002000", "ASOC170003000"}},
            {"ASOP170021000", New List(Of String) From {"ASOC170008000", "ASOC170009000"}},
            {"ASOP170022000", New List(Of String) From {"ASOC170010000", "ASOC170011000"}},
            {"ASOP170019000", New List(Of String) From {"ASOC170004000", "ASOC170005000"}}
        }


        Dim Productcode = cmbProducts.Text

        Dim Productkey = Productcode.Substring(3, Productcode.IndexOf("-") - 3)

        Dim productkeylist As List(Of String) = ProductDict.Keys.ToList()


        If cmbStage.Text.Contains("MECHANICAL ASSEMBLY") And productkeylist.Any(Function(P) Productkey.StartsWith(P)) Then
            If saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Customer Serial No." Then
                Dim values As List(Of String) = ProductDict(Productkey)
                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                If values.Any(Function(P) subAssemblySlNb.StartsWith(P)) And subAssemblySlNb.Length = 28 Then
                    subAssemblySlNb = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                Else
                    'MessageBox.Show("Marrying SerialNumbers should start with" & " " & String.Join(",", values))
                    'addStatus("'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is not a valid entry", True)
                    If subAssemblySlNb.ToString().Length < 28 Or subAssemblySlNb.Length > 28 Then
                        addStatus("Customer SNO is not in correct format", True)
                        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                        Exit Sub
                    End If
                    addStatus("For Making " & Productkey & " FG" & " Should be only marry with ", True)
                    addStatus(values(1) & " PCBA and " & values(0), True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                    Exit Sub
                End If

                Dim CustomerserialNumber1 As String = String.Empty
                Dim CustomerserialNumber2 As String = String.Empty

                If OperationSubAssembliesListDataGridView.Rows.Count > 0 Then
                    CustomerserialNumber1 = If(OperationSubAssembliesListDataGridView.Rows(0).Cells("SubAssemblySlNb").Value IsNot Nothing, OperationSubAssembliesListDataGridView.Rows(0).Cells("SubAssemblySlNb").Value.ToString(), String.Empty)
                    CustomerserialNumber2 = If(OperationSubAssembliesListDataGridView.Rows(1).Cells("SubAssemblySlNb").Value IsNot Nothing, OperationSubAssembliesListDataGridView.Rows(1).Cells("SubAssemblySlNb").Value.ToString(), String.Empty)
                End If

                If (Productkey.Contains("ASOP170019000") Or Productkey.Contains("ASOP170022000")) And CustomerserialNumber1.Trim() = CustomerserialNumber2.Trim() Then
                    addStatus("Both Customer Serial No. Should not be same", True)
                    If OperationSubAssembliesListDataGridView.Rows.Count > 0 Then
                        OperationSubAssembliesListDataGridView.Rows(0).Cells("SubAssemblySlNb").Value = ""
                        OperationSubAssembliesListDataGridView.Rows(1).Cells("SubAssemblySlNb").Value = ""
                    End If
                End If
                Exit Sub
            End If
        End If

        'Box Build Marry validation
        If cmbStage.Text.Contains("BOX BUILD") And cmbProducts.Text.Contains("-RMA") And cmbProducts.Text.StartsWith("A05") Then

            Dim isValidSubassembly = ValidationStatus.NotChecked
            For Each serialnumber In mySig.getSubAssemblySerialNumbersForParentSerialNumber(txtSerialNb.Text)
                If saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = serialnumber Then
                    isValidSubassembly = ValidationStatus.Success
                End If
            Next

            If Not isValidSubassembly = ValidationStatus.Success Then
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                MsgBox(String.Format("This sub assembly is not married with the parent serial number {0}", txtSerialNb.Text))
            End If
            Return
        End If

        Dim saPattern As String = saDgv.CurrentRow.Cells("SubAssemblyPattern").Value 'Validate fixed content for sub-assembly serial number 2.0.0.90 - 07/06/2017
        If saPattern.StartsWith("[") And saPattern.EndsWith("]") Then
            saPattern = saPattern.Replace("[", "").Replace("]", "")
            If saDgv.CurrentRow.Cells("SubAssemblySlNb").Value <> saPattern Then
                addStatus("'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is not a valid entry", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
            End If
            Exit Sub
        End If


        If saPattern.Contains("{") And saPattern.Contains("}") Then
            Dim prodcutMasterPrefix = RegularExpressions.Regex.Split(saPattern, "{.*}")
            Dim scannedPrefix = Convert.ToString((saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)).Substring(0, prodcutMasterPrefix(0).Length)
            If scannedPrefix <> prodcutMasterPrefix(0) Then
                addStatus("'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is not a valid entry", True)
                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
            End If
            Exit Sub
        End If


        If saDgv.CurrentRow.Cells("SubAssemblyPattern").Value = "Sub Assembly" Then
            If cmbProducts.Text.Contains("zzzzzzzzzzzzzzzzzzzz") Then
                'do not validate for some products because sub assemblies were launched in Stars but box build is launched in Sigma
            Else
                If mySig.getProductCodeForASerialNb(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value) <> saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value Then
                    addStatus("Serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' does not belong to product code '" & saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value & "'", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If

                If mySig.isSubAssySlNbAlreadyExist(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value) = True Then
                    addStatus("Serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' already linked", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If

                Dim wipStage As String = mySig.getWipStageForASerialNb(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)

                If Not SNbdata(1).StartsWith("AD5") Then
                    If wipStage <> "Closed" Then
                        addStatus("Serial number '" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is pending for " & wipStage, True)
                        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                        Exit Sub
                    End If
                End If
            End If

        Else
            If saDgv.CurrentRow.Cells("SubAssemblyPattern").Value = "NA" Then
                'do not validate if pattern defined as NA
                ' ElseIf Not saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "DataKeys" Or Not saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "DataKey Product Code" Then

            ElseIf saDgv.CurrentRow.Cells("SubAssemblyProductCode").Value = "Accessories Packing" Then

            Else
                'check for pattern matching for other kind of serial number linking (eg. MAC ID, customer serial number etc.)
                Dim requiredPattern() As Char = saDgv.CurrentRow.Cells("SubAssemblyPattern").Value.ToString.ToCharArray
                Dim enteredPattern() As Char = saDgv.CurrentRow.Cells("SubAssemblySlNb").Value.ToString.ToCharArray

                Dim failCount As Long = 0
                If requiredPattern.Length <> enteredPattern.Length Then
                    failCount = failCount + 1
                End If

                For i = 0 To requiredPattern.Length - 1
                    If requiredPattern(i) = "A" Then
                        If Not (Asc(enteredPattern(i)) >= 65 And Asc(enteredPattern(i)) <= 90) Then
                            failCount = failCount + 1
                        End If
                    End If
                    If requiredPattern(i) = "9" Then
                        If Not IsNumeric(enteredPattern(i)) Then
                            failCount = failCount + 1
                        End If
                    End If
                Next

                If failCount > 0 Then
                    addStatus("'" & saDgv.CurrentRow.Cells("SubAssemblySlNb").Value & "' is not in required format", True)
                    addStatus("Required format: " & saDgv.CurrentRow.Cells("SubAssemblyPattern").Value, True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If
            End If

        End If

        If saDgv.CurrentRow.Index = saDgv.RowCount - 1 Then 'if it is last row move focus to serial number
            txtSerialNb.Focus()
        End If
        Dim selectedProjectArr() As String = Split(cmbProducts.Text, "  --  ")
        Dim PartNumber As String = selectedProjectArr(0).Substring(0, selectedProjectArr(0).IndexOf(" "))

        If Not mySig.getProgramSpecifics("FrmStageOut", "RemovePCBAAssemblyMarryControl", SNbdata(1), "none") Then

            If cmbProducts.Text.Contains("AD4") And cmbStage.Text.Contains("PCBA ASSEMBLY") Then

                Dim subAssemblySlNb As String = UCase(saDgv.CurrentRow.Cells("SubAssemblySlNb").Value)
                'If subAssemblySlNb.Length <> 8 Or Not subAssemblySlNb.All(Function(c) Char.IsLetterOrDigit(c)) Then
                '    addStatus("Scan the Valid Device Code", True)
                '    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = String.Empty
                '    Exit Sub
                'End If

                'Dim rowCount As Integer = mySig.checkdevicecode(cmbWoNb.Text, subAssemblySlNb)

                'If rowCount >= 1 Then
                '    addStatus("This DeviceCode " & subAssemblySlNb & " is already scanned ", True)
                '    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                '    Exit Sub
                'End If


                Dim Validationdetails As List(Of String) = mySig.GetAdetalMarryValidationDetails(subAssemblySlNb, "PCBA (2 Sided)")

                If Validationdetails.Count > 0 Then
                    Dim string1 As String = Validationdetails(0).Split("-")(0)
                    If Not subAssemblySlNb.Contains(string1.Substring(4)) Then
                        addStatus("Scan Valid SubassemblySlnb ", True)
                        saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                        Exit Sub
                    End If
                Else
                    addStatus("Scan Valid SubassemblySlnb", True)
                    saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                    Exit Sub
                End If
            End If
        End If

        If (cmbProducts.Text.Contains("AD4") Or cmbProducts.Text.Contains("AD7")) And cmbStage.Text.Contains("CUSTOMER LABEL PLACEMENT") Then

            For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows

                Dim parameterName As String = row.Cells("SubAssemblyProductCode").Value.ToString()
                Dim paramtervalue As String = row.Cells("SubAssemblySlNb").Value

                If parameterName IsNot Nothing And parameterName.ToString().Contains("Customer Serial No.") Then


                    If paramtervalue IsNot Nothing Then

                        Dim productcoderevision As String = SNbdata(1)
                        If productcoderevision <> "" Then
                            Dim string1 As String = productcoderevision.Split("-")(0)
                            If Not paramtervalue.Contains(string1.Substring(4)) Then
                                addStatus("Scan Valid Customer Serial No. ", True)
                                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                                Exit Sub
                            End If

                            If Not paramtervalue.EndsWith(productcoderevision.Split("-")(1)) Then
                                addStatus("Scan Valid Customer Serial No. ", True)
                                saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                                Exit Sub
                            End If
                        Else
                            addStatus("Scan Valid SubassemblySlnb", True)
                            saDgv.CurrentRow.Cells("SubAssemblySlNb").Value = ""
                            Exit Sub
                        End If
                    End If

                End If
            Next

        End If


        If Not mySig.getProgramSpecifics("Frmstageout", "DonotcheckmarryControl", PartNumber, "none") Then

            If (cmbProducts.Text.Contains("AD4") Or cmbProducts.Text.Contains("AD7")) And cmbStage.Text.Contains("CUSTOMER LABEL PLACEMENT") Then
                'mySig.getProgramSApecifics("FrmStageOut", "MarryValidation", PartNumber, bookingStage) Then

                If OperationSubAssembliesListDataGridView.Rows.Count > 1 Then

                    Dim firstrow As DataGridViewRow
                    Dim secondrow As DataGridViewRow

                    firstrow = saDgv.Rows(0)
                    secondrow = saDgv.Rows(1)


                    Dim firstrowsubassemblyvalue As String
                    Dim secondrowsubassemblyvalue As String

                    Dim productrevision As String = mySig.GetwonbProductRevNo(cmbWoNb.Text)

                    If SNbdata(1).StartsWith("AD4ASOP") Then
                        productrevision = SNbdata(1).Substring(3)
                    End If


                    If firstrow.Cells("SubAssemblySlNb").Value IsNot Nothing AndAlso Not IsDBNull(firstrow.Cells("SubAssemblySlNb").Value) And firstrow.Cells("SubAssemblyProductCode").Value = "Logo Customer SN" Then
                        firstrowsubassemblyvalue = firstrow.Cells("SubAssemblySlNb").Value
                        Dim checkrevision As String = productrevision.Substring(productrevision.IndexOf("-") + 1)

                        If Not firstrowsubassemblyvalue.Contains(productrevision.Substring(0, productrevision.IndexOf("-"))) Or Not firstrowsubassemblyvalue.Contains(checkrevision) Then
                            addStatus("Product revision is not matching for sacnned Subassembly Serial Number", False)
                            firstrow.Cells("SubAssemblySlNb").Value = ""
                            secondrow.Cells("SubAssemblySlNb").Value = ""
                            Exit Sub
                        End If
                    Else
                        firstrowsubassemblyvalue = String.Empty
                    End If

                    If secondrow.Cells("SubAssemblySlNb").Value IsNot Nothing AndAlso Not IsDBNull(secondrow.Cells("SubAssemblySlNb").Value) Then
                        secondrowsubassemblyvalue = secondrow.Cells("SubAssemblySlNb").Value
                    Else
                        secondrowsubassemblyvalue = String.Empty
                    End If


                    If Not mySig.getProgramSpecifics("Frmstageout", "Check2dCustomerSn", PartNumber, "none") Then

                        If secondrowsubassemblyvalue.Length > 1 And secondrow.Cells("SubAssemblyProductCode").Value = "2D Customer SN" Then
                            Dim stringdata As String() = secondrowsubassemblyvalue.Split("-")
                            Try
                                If PartNumber.Substring(3) = stringdata(0) And firstrowsubassemblyvalue.Contains(stringdata(2)) Then
                                    If Not productrevision.Contains(stringdata(4)) Then
                                        addStatus("Product Revision is not matching or SerialNumber is not in correct Format", False)
                                        secondrow.Cells("SubAssemblySlNb").Value = ""
                                    End If
                                Else
                                    addStatus("Product Code Revision or Date Code is Not Matching for SubAssesmbly Serial Number/n", False)
                                    secondrow.Cells("SubAssemblySlNb").Value = ""
                                End If
                            Catch ex As Exception
                                If Not secondrowsubassemblyvalue.Contains(PartNumber.Substring(3).Split("-")(0)) Then
                                    addStatus("Product Revision is not matching or SerialNumber is not in correct Format", False)
                                    secondrow.Cells("SubAssemblySlNb").Value = ""
                                    Exit Sub
                                End If
                            End Try
                        End If
                    Else
                        If secondrowsubassemblyvalue.Length > 1 And secondrow.Cells("SubAssemblyProductCode").Value = "2D Customer SN" Then
                            Dim stringdata As String() = secondrowsubassemblyvalue.Split("-")
                            If firstrowsubassemblyvalue.Contains(stringdata(2)) Then
                                If Not productrevision.Contains(stringdata(4)) Then
                                    addStatus("Product Revision is not matching or SerialNumber is not in correct Format", False)
                                    secondrow.Cells("SubAssemblySlNb").Value = ""
                                End If
                            Else
                                addStatus("Product Code Revision or Date Code is Not Matching for SubAssesmbly Serial Number/n", False)
                                secondrow.Cells("SubAssemblySlNb").Value = ""
                            End If
                        End If
                    End If

                    Exit Sub
                End If
            End If

        End If

    End Sub

    Protected Function Val()
        DefectCodeComboBox.SelectedIndex = -1
        QuantityTextBox.Text = ""
        RepairActionComboBox.SelectedIndex = -1
        RepairDescriptionTextBox.Text = ""
        ComponentLocationTextBox.Text = ""
        ComponentSerialNbTextBox.Text = ""
        cmbPassFail.SelectedIndex = -1
        Panel1.Visible = False
    End Function

    ''' <summary>
    ''' Returns the GS1 (21) value of a scanned string (e.g. "...(21)CEN2626IW31780(11)..." -> "CEN2626IW31780").
    ''' If there is no (21) group, returns the trimmed input (bare device-serial scans).
    ''' </summary>
    Private Function InitoExtract21(value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""
        Dim m As Match = Regex.Match(value, "\(21\)([^\(]+)")
        If m.Success Then Return m.Groups(1).Value.Trim()
        Return value.Trim()
    End Function

#Region "PCB batch traceability helpers"

    ' True while the operator is booking boards at 'PCB BAKING IN' for a product enabled for PCB
    ' batch capture (Tbl_ProgramSpecifics: FrmStageout / PcbBatchTrace / <ProductCode> / none).
    Private Function IsPcbBatchStageActive() As Boolean
        Try
            If cmbProducts.SelectedIndex < 0 OrElse cmbStage.SelectedIndex < 0 Then Return False
            If Not cmbStage.Text.ToUpper().Contains("PCB BAKING IN") Then Return False
            Dim prdCode As String = cmbProducts.Text.ToUpper()
            If prdCode.Contains(" (") Then prdCode = prdCode.Substring(0, prdCode.IndexOf(" ("))
            Return mySig.IsPcbBatchCaptureEnabled(prdCode)
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Ensures there is an open PCB batch with capacity left before this board is booked.
    ' Resumes the work order's open batch (surviving restarts / shift changes), and when it is
    ' full - or none exists - prompts for the next batch data matrix and records it.
    ' The count is always read from Tbl_PcbBakingSerial, never from a form variable.
    Private Function ResolvePcbBakingBatch() As Boolean
        ' Whatever goes wrong in here must not take the station down with an unhandled-exception
        ' dialog mid-shift. Fail closed - the board is not staged out - but log the full exception
        ' so the cause is diagnosable instead of just a message the operator dismisses.
        Try
            Return ResolvePcbBakingBatchCore()
        Catch ex As Exception
            Logger.WriteEntry("ResolvePcbBakingBatch failed: " & ex.ToString())
            addStatus("PCB batch could not be resolved: " & ex.Message & ". Stage out aborted.", True)
            MsgBox("PCB batch could not be resolved:" & vbCrLf & ex.Message & vbCrLf & vbCrLf &
                   "Stage out not done. Contact IT.", MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    ' Temporary off-switch for the Rafael FVI shelf-life / lot-expiry check (scan + save gates). A
    ' Tbl_ProgramSpecifics row FrmStageOut / DisableRafaelFviShelfLife / SpecificConditions 'none' /
    ' SpecificValue 'R01' turns it off; delete the row to turn it back on - no release needed either way.
    Private Function IsRafaelFviShelfLifeDisabled() As Boolean
        Try
            Return mySig.getProgramSpecifics("FrmStageOut", "DisableRafaelFviShelfLife", "R01", "none")
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Function ResolvePcbBakingBatchCore() As Boolean
        Dim woNb As String = cmbWoNb.Text.Trim()

        Dim needNewBatch As Boolean = True
        Dim openBatch As DataTable = mySig.GetOpenPcbBakingBatch(woNb)
        If openBatch IsNot Nothing AndAlso openBatch.Rows.Count > 0 Then
            Dim row As DataRow = openBatch.Rows(0)
            Dim batchQty As Integer = CInt(row("BatchQty"))
            Dim linkedQty As Integer = CInt(row("LinkedQty"))
            If linkedQty < batchQty Then
                pcbBatchId = CLng(row("BatchID"))
                needNewBatch = False
                addStatus("PCB batch " & pcbBatchId & " - date code " & Convert.ToString(row("DateCode")) &
                          " - " & linkedQty & "/" & batchQty & " boards recorded", False)
            Else
                ' Ceiling reached: this batch is physically finished. Close it so the next
                ' scan cannot keep piling boards onto an exhausted date code.
                mySig.ClosePcbBakingBatch(CLng(row("BatchID")))
                addStatus("PCB batch " & Convert.ToString(row("BatchID")) & " (date code " &
                          Convert.ToString(row("DateCode")) & ") complete at " & batchQty &
                          " boards. Scan the next PCB batch.", True)
            End If
        End If

        If Not needNewBatch Then Return True

        Dim scanned As String = InputBox("Scan the PCB batch data matrix" & vbCrLf &
                                         "(Part!SupplierLot!BaanLot!GRN!DateCode!MfrPart!Qty)",
                                         "PCB Batch - " & woNb, "")
        If String.IsNullOrEmpty(scanned) Then
            addStatus("PCB batch scan cancelled. Stage out aborted.", True)
            Return False
        End If

        ' Datamatrix format => fields 0-6 as documented at FrmPpRunVal.vb:416-418. Real PCB labels
        ' are the ELEVEN-field variant (the same one the consumable path accepts as UBound = 10),
        ' which carries four more fields:
        '   0            1                  2               3           4                      5                       6
        ' PartNumber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManufacturerPartNumber ! Qty
        '   7              8             9          10
        ' ! SupplierName ! Description ! Location ! ExpiryDate
        '
        ' Field 7 is why 'PCB Supplier' no longer has to be typed - it is a full company name
        ' ("Hi-Q Electronics Private Limited"), re-keyed on every batch, and it is right there in
        ' the scan. Absent on a 7-field label, in which case the field stays hand-entered.
        Dim dm() As String = Split(scanned.Trim(), "!", , vbTextCompare)
        ' Upper-case the identifier fields (part, lots, GRN, date code, mfr part). LN's database is
        ' case-sensitive, so a label scanned with Caps Lock on ('r01h32314b_c') was saved as-is and
        ' Rafael's FVI shelf-life / lot-expiry lookup then found nothing (E26005395-01, Oct-2026).
        ' Supplier name / description (7+) keep their case.
        For i As Integer = 0 To Math.Min(5, UBound(dm))
            dm(i) = dm(i).ToUpperInvariant()
        Next
        If UBound(dm) < 6 Then
            addStatus("PCB batch data matrix is incomplete - expected 7 fields, got " & (UBound(dm) + 1), True)
            MsgBox("The scanned PCB batch data matrix is not valid." & vbCrLf &
                   "Expected: Part!SupplierLot!BaanLot!GRN!DateCode!MfrPart!Qty", MsgBoxStyle.Exclamation)
            Return False
        End If

        ' Known variants are 7 fields (UBound 6) and 11 (UBound 10) - the same two the consumable
        ' scan path accepts. An empty field between delimiters ('!!', e.g. no supplier lot) is
        ' normal and keeps the positions aligned; a field OMITTED entirely would shift everything
        ' left, and that is caught by the GRN and date-code shape checks below rather than here.
        ' Anything else parses on a best-effort basis but is logged, so an unexpected label style
        ' is discoverable instead of silently accepted.
        If UBound(dm) <> 6 AndAlso UBound(dm) <> 10 Then
            Logger.WriteEntry("PCB batch label has an unusual field count (" & (UBound(dm) + 1) &
                              "). Scanned: " & scanned)
        End If

        ' The validations below are lifted from the reel-scan path in FrmPpRunVal (lines ~481-491)
        ' - same label, same rules, already proven in production. They matter more here than there:
        ' one bad batch scan is inherited by every board in the batch, so a malformed date code
        ' would silently mis-stamp 50 boards rather than one.

        ' Mandatory fields: Baan lot, GRN, date code, manufacturer part number.
        If dm(2).Trim() = "" Or dm(3).Trim() = "" Or dm(4).Trim() = "" Or dm(5).Trim() = "" Then
            addStatus("PCB batch data matrix is missing Lot / GRN / Date Code / Mfr Part Number", True)
            MsgBox("The scanned PCB batch data matrix is incomplete." & vbCrLf &
                   "Lot, GRN, Date Code and Mfr Part Number are all required.", MsgBoxStyle.Exclamation)
            Return False
        End If

        ' Date code: 4 numeric characters, or the CAPD / MECH exceptions, or 6 characters.
        If Not ((dm(4).Length = 4 And (IsNumeric(dm(4)) Or dm(4).ToUpper() = "CAPD" Or dm(4).ToUpper() = "MECH")) Or dm(4).Length = 6) Then
            addStatus("PCB batch date code '" & dm(4) & "' is not a valid date code", True)
            MsgBox("Date code '" & dm(4) & "' is not valid.", MsgBoxStyle.Exclamation)
            Return False
        End If

        ' GRN / receipt number: 'R...' or 'EST...'.
        If Not (Strings.Left(dm(3), 1).ToUpper() = "R" Or Strings.Left(dm(3), 3).ToUpper() = "EST") Then
            addStatus("PCB batch GRN number '" & dm(3) & "' is not a valid receipt number", True)
            MsgBox("GRN number '" & dm(3) & "' is not valid.", MsgBoxStyle.Exclamation)
            Return False
        End If

        ' !! DO NOT USE Val() IN THIS FORM !!
        ' FrmStageOut declares its own 'Protected Function Val()' (line ~3019) - parameterless and
        ' returning Nothing - which SHADOWS Microsoft.VisualBasic.Conversion.Val. Writing
        ' Val(dm(6)) therefore does not convert anything: it calls the form's Val(), then
        ' late-index-gets the Nothing it returns, throwing NullReferenceException at runtime with
        ' no compile error. Parse explicitly instead.
        Dim batchQtyValue As Double
        If Not Double.TryParse(dm(6).Trim(), Globalization.NumberStyles.Any,
                               Globalization.CultureInfo.InvariantCulture, batchQtyValue) OrElse
           CInt(Math.Floor(batchQtyValue)) <= 0 Then
            addStatus("PCB batch quantity '" & dm(6) & "' is not a valid quantity", True)
            MsgBox("The PCB batch quantity is not valid: '" & dm(6) & "'", MsgBoxStyle.Exclamation)
            Return False
        End If
        Dim newBatchQty As Integer = CInt(Math.Floor(batchQtyValue))

        'Supplier name only exists on the 11-field label; blank on the short form.
        Dim supplierName As String = ""
        If UBound(dm) >= 7 Then supplierName = dm(7).Trim()

        Try
            pcbBatchId = mySig.AppendPcbBakingBatch(woNb, dm(0).Trim(), dm(1).Trim(), dm(2).Trim(),
                                                    dm(3).Trim(), dm(4).Trim(), dm(5).Trim(),
                                                    newBatchQty, currentUserName, supplierName)
        Catch ex As Exception
            addStatus("Could not record the PCB batch: " & ex.Message, True)
            MsgBox("Could not record the PCB batch: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try

        addStatus("PCB batch " & pcbBatchId & " opened - part " & dm(0).Trim() & ", date code " &
                  dm(4).Trim() & ", qty " & newBatchQty, False)
        Return True
    End Function

    ' Writes the batch's seven data-matrix fields into the process-parameter grid so they are
    ' persisted PER SERIAL by the existing appendProcessParameters loop. Previously the whole
    ' matrix was scanned, the date code used only to validate, and everything except the part
    ' number thrown away.
    Private Sub FillPcbBatchParameters()
        If Not OperationParametersListDataGridView.Visible Then Exit Sub
        If pcbBatchId <= 0 Then Exit Sub

        Dim dt As DataTable = mySig.GetPcbBakingBatchDetails(pcbBatchId)
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Exit Sub
        Dim b As DataRow = dt.Rows(0)

        For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
            If prmRow.Cells("ParameterName").Value Is Nothing Then Continue For

            ' These values come from the batch data matrix, never from the keyboard. Locking the
            ' cell is what makes "mandatory" mean anything - an operator cannot blank one out or
            ' hand-type a date code that was not scanned.
            Select Case Convert.ToString(prmRow.Cells("ParameterName").Value).Trim().ToUpper()
                Case "PCB PART NUMBER", "PCB GRN NUMBER", "PCB LOT CODE",
                     "PCB BATCH NO.", "PCB SUPPLIER LOT", "PCB BAAN LOT"
                    prmRow.Cells("ParameterValue").ReadOnly = True
                Case "PCB SUPPLIER"
                    ' Only lock it when the label actually carried a supplier name (11-field
                    ' variant). On a short label it stays hand-entered, as before.
                    If Convert.ToString(b("SupplierName")).Trim().Length > 0 Then
                        prmRow.Cells("ParameterValue").ReadOnly = True
                    End If
            End Select

            ' Names below are the EXISTING ParametersMaster names for 'PCB BAKING IN' - do not
            ' invent parallel ones, or the stage ends up with two fields meaning the same thing.
            Select Case Convert.ToString(prmRow.Cells("ParameterName").Value).Trim().ToUpper()
                Case "PCB PART NUMBER"
                    prmRow.Cells("ParameterValue").Value = Convert.ToString(b("PcbPartNb"))
                Case "PCB GRN NUMBER"
                    prmRow.Cells("ParameterValue").Value = Convert.ToString(b("GrnNumber"))
                Case "PCB LOT CODE"
                    ' The DATE CODE, not the lot number. This field has always been used for the
                    ' date code in practice (observed values like '072026'), so it keeps that
                    ' meaning and existing reports/history stay consistent. The genuine Baan lot
                    ' now has its own 'PCB Baan Lot' parameter instead of being conflated here.
                    prmRow.Cells("ParameterValue").Value = Convert.ToString(b("DateCode"))
                Case "PCB BAAN LOT"
                    prmRow.Cells("ParameterValue").Value = Convert.ToString(b("BaanLot"))
                Case "PCB SUPPLIER LOT"
                    prmRow.Cells("ParameterValue").Value = Convert.ToString(b("SupplierLot"))
                Case "PCB BATCH NO."
                    prmRow.Cells("ParameterValue").Value = Convert.ToString(b("BatchID"))
                Case "PCB SUPPLIER"
                    ' Don't wipe a hand-entered supplier when the label had no name field.
                    If Convert.ToString(b("SupplierName")).Trim().Length > 0 Then
                        prmRow.Cells("ParameterValue").Value = Convert.ToString(b("SupplierName"))
                    End If
            End Select
        Next
    End Sub

#End Region

    ' Customer Approval PACK gate applies to work orders released on/after 01-Oct-2026
    ' (compared against WorkOrder.WorkOrderDate).
    Private Shared ReadOnly CustomerApprovalPackGateFrom As New Date(2026, 10, 1)

    ''' <summary>
    ''' Buyoff gate: Quality lists product + stage pairs on the Buyoff Process portal
    ''' (centumweb/apps/Buyoff, CentumEMS.dbo.TblBuyoffRequirement). A listed product cannot be staged
    ''' out at a listed stage until a buyoff for that product + stage exists in the current shift.
    ''' A DB error (e.g. the CentumEMS tables not created yet) does not block - never halt the line
    ''' over a check that couldn't run.
    ''' </summary>
#Region "Stage resistance readings (StageOhmMeasurement)"
    ' Product/stage pairs configured in Tbl_ProgramSpecifics 'StageOhmMeasurement' (see SigmaDataHandler,
    ' e.g. R01H83931B at ELECTRICAL TEST) must record an instrument asset number and every listed
    ' resistance reading at stage-out; a Pass needs every reading below the limit (default 1 Ohm).
    ' Set at stage selection; markStageOut re-reads it for the scanned serial's own product.
    Private stageOhmConfig As SigmaDataHandler.StageOhmMeasurementConfig = Nothing

    Private Sub AddStageOhmMeasurementRows(ByVal stageName As String)
        stageOhmConfig = Nothing
        Try
            Dim productCode As String = mySig.GetproductcodeForAProductID(Convert.ToString(cmbProducts.SelectedValue))
            stageOhmConfig = mySig.GetStageOhmMeasurementConfig(productCode, stageName)
        Catch ex As Exception
            addStatus("Could not read the resistance-reading settings for this stage: " & ex.Message, True)
            Exit Sub ' markStageOut re-reads the settings and blocks if it still can't
        End Try
        If stageOhmConfig Is Nothing Then Exit Sub

        Dim existing As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each r As DataRow In Me.DataSetPPC.OperationParametersList.Rows
            If r.RowState <> DataRowState.Deleted AndAlso Not IsDBNull(r("ParameterName")) Then existing.Add(r("ParameterName").ToString().Trim())
        Next
        For Each name As String In stageOhmConfig.RequiredParameterNames()
            If existing.Contains(name) Then Continue For
            Dim newRow As DataRow = Me.DataSetPPC.OperationParametersList.NewRow()
            newRow("ParameterName") = name
            Me.DataSetPPC.OperationParametersList.Rows.Add(newRow)
        Next
        OperationParametersListDataGridView.Refresh()
        addStatus("Enter the instrument asset number and all " & stageOhmConfig.Points.Count & " resistance readings for every board. " &
                  "Each reading must be below " & stageOhmConfig.LimitText() & " Ohm to Pass.", False)
    End Sub

    ' Called from markStageOut after the generic "all parameters filled" check. False = do not stage out
    ' (the user has been told why).
    Private Function StageOhmReadingsOk() As Boolean
        Dim cfg As SigmaDataHandler.StageOhmMeasurementConfig
        Try
            cfg = mySig.GetStageOhmMeasurementConfig(SNbdata(1), bookingStage)
        Catch ex As Exception
            MessageBox.Show("Could not check the resistance-reading settings, so this stage-out is blocked:" & vbCrLf & ex.Message,
                            "Stage Out", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
        If cfg Is Nothing Then Return True

        Dim values As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        If OperationParametersListDataGridView.Visible Then
            For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                Dim n As String = Convert.ToString(row.Cells("ParameterName").Value).Trim()
                If n <> "" Then values(n) = Convert.ToString(row.Cells("ParameterValue").Value).Trim()
            Next
        End If

        Dim missing As List(Of String) = cfg.RequiredParameterNames().Where(Function(n) Not values.ContainsKey(n)).ToList()
        If missing.Count > 0 Then
            MessageBox.Show("The resistance-reading fields are not on screen:" & vbCrLf & String.Join(vbCrLf, missing) & vbCrLf & vbCrLf &
                            "Select the stage again, then scan the board.", "Stage Out", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim blank As List(Of String) = cfg.RequiredParameterNames().Where(Function(n) values(n) = "").ToList()
        If blank.Count > 0 Then
            addStatus("Enter " & String.Join(", ", blank), True)
            Return False
        End If

        Dim overLimit As New List(Of String)
        For Each point As String In cfg.Points
            Dim n As String = SigmaDataHandler.StageOhmMeasurementConfig.ParameterNameFor(point)
            Dim ohms As Double
            If Not SigmaDataHandler.TryParseOhmReading(values(n), ohms) Then
                MessageBox.Show(n & ": '" & values(n) & "' is not a valid reading. Enter the resistance as a number in Ohm (e.g. 0.25).",
                                "Stage Out", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            If ohms >= cfg.LimitOhm Then overLimit.Add(point & " = " & ohms.ToString(System.Globalization.CultureInfo.InvariantCulture) & " Ohm")
        Next

        If overLimit.Count > 0 AndAlso Not cmbPassFail.Text.ToUpper() = "FAIL" Then
            MessageBox.Show("Every reading must be below " & cfg.LimitText() & " Ohm to stage out as Pass. Out of limit:" & vbCrLf & vbCrLf &
                            String.Join(vbCrLf, overLimit) & vbCrLf & vbCrLf & "Select Fail to send the board to rework.",
                            bookingStage, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    ' After a board is saved: blank its readings (keep the asset number) so the next board needs its own.
    Private Sub ClearStageOhmReadings()
        If stageOhmConfig Is Nothing OrElse Not OperationParametersListDataGridView.Visible Then Exit Sub
        For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
            If stageOhmConfig.IsReadingParameter(Convert.ToString(row.Cells("ParameterName").Value)) Then row.Cells("ParameterValue").Value = ""
        Next
    End Sub
#End Region

    Private Function IsBlockedByBuyoff(ByVal serialNb As String) As Boolean
        If String.IsNullOrWhiteSpace(bookingStage) OrElse String.IsNullOrWhiteSpace(serialNb) Then Return False

        Dim snData As List(Of String) = mySig.getSNbdata(serialNb)
        If snData.Count <= 0 Then Return False   ' invalid serial is reported by the existing checks

        Return IsBlockedByBuyoffForProduct(Convert.ToString(snData(1)), "Serial number '" & serialNb & "'")
    End Function

    ''' <summary>
    ''' Serial-suffix gate (Tbl_ProgramSpecifics FrmBackEndTrace / SerialSuffixByMpn), first routing
    ''' stage only: a serial of a suffix product must already carry its MPN letter, which Backend
    ''' Traceability appends once the suffix part's reel is fully scanned. A DB error does not block.
    ''' </summary>
    Private Function IsBlockedBySerialSuffix(ByVal serialNb As String) As Boolean
        If String.IsNullOrWhiteSpace(bookingStage) OrElse String.IsNullOrWhiteSpace(serialNb) Then Return False

        Dim reason As String
        Try
            reason = mySig.GetSerialSuffixBlockReason(serialNb, bookingStage)
        Catch ex As Exception
            addStatus("Serial suffix check could not run for serial number '" & serialNb & "': " & ex.Message, True)
            Return False
        End Try
        If reason = "" Then Return False

        MessageBox.Show(reason & vbCrLf & vbCrLf & "Complete it in Backend Traceability, then scan the serial number with its MPN letter.",
                        "Backend Traceability Pending", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        addStatus("Serial number '" & serialNb & "' blocked - " & reason, True)
        Return True
    End Function

    ' Product-level form of the buyoff gate - btnWoStageOut_Click checks once per work order
    ' instead of popping the same warning for every serial in its loop.
    Private Function IsBlockedByBuyoffForProduct(ByVal productCode As String, ByVal what As String) As Boolean
        If String.IsNullOrWhiteSpace(bookingStage) OrElse String.IsNullOrWhiteSpace(productCode) Then Return False

        Dim shiftNumber As Integer
        Try
            If Not mySig.IsBuyoffPendingForStage(productCode, bookingStage, shiftNumber) Then Return False
        Catch ex As Exception
            addStatus("Buyoff check could not run for " & what & ": " & ex.Message, True)
            Return False
        End Try

        MessageBox.Show("Buyoff is not done for " & productCode & " at " & bookingStage & " in Shift " & shiftNumber & "." & vbCrLf & vbCrLf &
                        "Please contact Quality team to complete the buyoff on the Buyoff Process portal.",
                        "Buyoff Pending", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        addStatus(what & " blocked - buyoff pending for " & productCode & " at " & bookingStage & " (Shift " & shiftNumber & ")", True)
        Return True
    End Function

    ''' <summary>
    ''' Customer Approval gate at PACK for Thales and TR1-Trixell (a Thales joint venture whose
    ''' project name has no "Thales" in it). The serial's work order must have a
    ''' CustomerApprovalStage row with Approver1Status and Approver2Status both "Approved".
    ''' Exact "PACK" only, so ACCESSORIES PACKING / FINAL PACKING etc. are untouched.
    ''' Applies only to work orders with WorkOrderDate on/after CustomerApprovalPackGateFrom.
    ''' Shows the warning and returns True when the stage-out must be blocked.
    ''' </summary>
    Private Function IsPackBlockedByCustomerApproval(ByVal serialNb As String) As Boolean
        If bookingStage Is Nothing OrElse bookingStage.Trim().ToUpper() <> "PACK" Then Return False
        If String.IsNullOrWhiteSpace(serialNb) Then Return False

        Dim snData As List(Of String) = mySig.getSNbdata(serialNb)
        If snData.Count <= 0 Then Return False   ' invalid serial is reported by the existing checks

        Dim project As String = Convert.ToString(snData(5)).ToUpper()
        If Not (project.Contains("THALES") OrElse project.Contains("TRIXELL")) Then Return False

        Dim woNb As String = Convert.ToString(snData(3))

        ' Only work orders dated on/after the go-live date are gated - older WOs were released
        ' before this control existed and must not jam at PACK. A WO whose date can't be
        ' resolved is treated as pre-cutoff (never block a board that can't be classified).
        Dim woDate As Date? = mySig.GetWorkOrderDateForWoNb(woNb)
        If Not woDate.HasValue OrElse woDate.Value < CustomerApprovalPackGateFrom Then Return False

        Dim approvalDt As DataTable = mySig.GetCustomerApprovalStageForWo(woNb)
        If approvalDt.Rows.Count = 0 Then
            MessageBox.Show("Work Order " & woNb & " is not added in Customer Approval Stage. Please contact Quality Team to add this Work Order to Customer Approval Stage", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            addStatus("Serial number '" & serialNb & "' blocked at PACK - WO " & woNb & " not in Customer Approval Stage", True)
            Return True
        End If

        Dim approval1 As String = Convert.ToString(approvalDt.Rows(0)("Approver1Status")).Trim()
        Dim approval2 As String = Convert.ToString(approvalDt.Rows(0)("Approver2Status")).Trim()
        If Not (String.Equals(approval1, "Approved", StringComparison.OrdinalIgnoreCase) AndAlso
                String.Equals(approval2, "Approved", StringComparison.OrdinalIgnoreCase)) Then
            MessageBox.Show("Please contact Quality Team to Get Approval from the Customer Approval", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            addStatus("Serial number '" & serialNb & "' blocked at PACK - Customer Approval pending for WO " & woNb, True)
            Return True
        End If

        Return False
    End Function

    ''' <summary>
    ''' Failure-analysis gate for the Lam Research project at every FINAL VISUAL INSPECTION stage.
    ''' FrmFailureAnalysisBySerialNb opens on the serial with its Validate button, and the stage-out goes
    ''' ahead only if the serial is validated in FailureAnalysisApproval by the time that window closes.
    ''' showAlways (the scan): open the window even for an already-validated serial, so the operator
    ''' sees its failures on every scan. markStageOut passes False - the scan already showed it.
    ''' Shows the warning and returns True when the stage-out must be blocked.
    ''' </summary>
    Private Function IsBlockedByFailureAnalysisValidation(ByVal serialNb As String, ByVal showAlways As Boolean) As Boolean
        If bookingStage Is Nothing OrElse Not bookingStage.ToUpper().Contains("FINAL VISUAL INSPECTION") Then Return False
        If String.IsNullOrWhiteSpace(serialNb) Then Return False

        Dim snData As List(Of String) = mySig.getSNbdata(serialNb)
        If snData.Count <= 0 Then Return False   ' invalid serial is reported by the existing checks
        If Not Convert.ToString(snData(5)).ToUpper().Contains("LAM") Then Return False

        ' The serial as stored in WorkOrderSerialNos - the same value the failure analysis window saves.
        Dim storedSerial As String = Convert.ToString(snData(2))
        Try
            If Not showAlways AndAlso mySig.GetFailureAnalysisApproval(storedSerial) IsNot Nothing Then Return False

            Using frm As New FailureAnalysisGateWindow(storedSerial)
                frm.ShowDialog(Me)
            End Using

            If mySig.GetFailureAnalysisApproval(storedSerial) IsNot Nothing Then Return False
        Catch ex As Exception
            ' e.g. sql/FailureAnalysisApproval.sql not run yet - the validation can't be confirmed, so block.
            MessageBox.Show("Could not check the failure analysis validation for " & storedSerial & ":" & vbCrLf & ex.Message, "Failure Analysis", MessageBoxButtons.OK, MessageBoxIcon.Error)
            addStatus("Serial number '" & storedSerial & "' blocked - failure analysis validation could not be checked", True)
            Return True
        End Try

        MessageBox.Show("Serial number " & storedSerial & " is not validated in Failure Analysis." & vbCrLf &
                        "Validate it before staging out at " & bookingStage & ".", "Failure Analysis", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        addStatus("Serial number '" & storedSerial & "' blocked - failure analysis not validated", True)
        Return True
    End Function

    ''' <summary>
    ''' FrmFailureAnalysisBySerialNb ("Failure Analysis Based on Serial Number" - the serial's own
    ''' failures plus the Validate button) used as the stage-out gate window. It is inherited, not
    ''' changed: on Shown this class loads the scanned serial, locks the serial box so only that serial
    ''' can be validated, and closes once it is validated. The form's serial box and Show / Validate
    ''' buttons are private, so they are found by type and text. If they can't be found the window
    ''' still opens - the gate itself is the FailureAnalysisApproval re-check in the caller.
    ''' </summary>
    Private Class FailureAnalysisGateWindow
        Inherits FrmFailureAnalysisBySerialNb

        Private ReadOnly serialNb As String
        Private ReadOnly approvalCheck As New SigmaDataHandler

        Public Sub New(ByVal serialNb As String)
            MyBase.New()
            Me.serialNb = serialNb
            Me.Text &= " - " & serialNb & " (stage-out)"
        End Sub

        Protected Overrides Sub OnShown(ByVal e As EventArgs)
            MyBase.OnShown(e)
            Dim all As List(Of System.Windows.Forms.Control) = AllControls(Me)
            Dim serialBox As System.Windows.Forms.TextBox = all.OfType(Of System.Windows.Forms.TextBox)().FirstOrDefault()
            Dim showButton As System.Windows.Forms.Button = all.OfType(Of System.Windows.Forms.Button)().FirstOrDefault(Function(b) b.Text = "Show")
            Dim validateButton As System.Windows.Forms.Button = all.OfType(Of System.Windows.Forms.Button)().FirstOrDefault(Function(b) b.Text = "Validate")

            If serialBox IsNot Nothing AndAlso showButton IsNot Nothing Then
                serialBox.Text = serialNb
                serialBox.ReadOnly = True
                showButton.PerformClick()   ' must run while the button is still visible
                showButton.Visible = False
            End If
            ' Added after the base form's own Validate handler, so it runs once the row is saved.
            If validateButton IsNot Nothing Then AddHandler validateButton.Click, AddressOf CloseIfValidated
        End Sub

        Private Sub CloseIfValidated(ByVal sender As Object, ByVal e As EventArgs)
            Try
                If approvalCheck.GetFailureAnalysisApproval(serialNb) IsNot Nothing Then Close()
            Catch
                ' Leave it open - the caller re-checks after the window closes.
            End Try
        End Sub

        Protected Overrides Sub OnFormClosed(ByVal e As FormClosedEventArgs)
            approvalCheck.CloseConnection()
            MyBase.OnFormClosed(e)
        End Sub

        Private Shared Function AllControls(ByVal parent As System.Windows.Forms.Control) As List(Of System.Windows.Forms.Control)
            Dim found As New List(Of System.Windows.Forms.Control)
            For Each child As System.Windows.Forms.Control In parent.Controls
                found.Add(child)
                found.AddRange(AllControls(child))
            Next
            Return found
        End Function
    End Class

    Private Sub markStageOut()
        'Face authentication gate — single chokepoint that covers keyboard
        'scans, the hardware scanner callback and the Save button. Only GREEN
        '(operator positively verified within the grace window) permits a save.
        If faceAuthRequired Then
            Dim faceState As clsFaceAuth.FaceState = faceAuth.Evaluate(currentUserName)
            If faceState <> clsFaceAuth.FaceState.Green Then
                updateFaceAuthIndicator()
                If faceState = clsFaceAuth.FaceState.Red Then
                    'A different / unrecognized person — this is the real warning
                    addStatus("Face auth blocked — " & faceAuth.StatusText, True)
                    MsgBox("Stage out blocked — " & faceAuth.StatusText & "." & vbCrLf &
                           "Log in with your own user ID.", MsgBoxStyle.Critical)
                Else
                    'Amber = camera still warming up / momentarily not seeing you.
                    'Non-modal nudge, no scary dialog — just scan again in a moment.
                    addStatus("Face check starting — look at the camera and scan again", True)
                End If
                txtSerialNb.SelectAll()
                Exit Sub
            End If
        End If

        If cmbProducts.SelectedIndex >= 0 And
            cmbWoNb.SelectedIndex >= 0 And
            cmbStage.SelectedIndex >= 0 Then
            'cmbPassFail.SelectedIndex >= 0 And
            'txtSerialNb.TextLength > 0 Then

            'txtSerialNb.Text = UCase(txtSerialNb.Text)
            Dim ProductCode = cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (") - 0)
#Region "Serial Number Blocking Control"

            Dim BlockedSerialNb As DataTable
            BlockedSerialNb = mySig.BlockedSerialNbWIP(Sn.ToString(), cmbStage.Text)
            If BlockedSerialNb.Rows.Count > 0 Then
                MsgBox("The Serial Number " & Sn.ToString() & "is blocked.Please contact Quality team.")
                addStatus("Serial number '" & Sn.ToString() & "' is blocked. Please contact Quality team", True)
                txtSerialNb.Clear()
                Exit Sub
            End If

            If cmbStage.Text.ToUpper() = "PACK" Then
                If mySig.isserialnbblocked(txtSerialNb.Text) > 0 Then
                    MsgBox("The Serial Number " & Sn.ToString() & "is blocked.Please contact Quality team.")
                    addStatus("Serial number '" & Sn.ToString() & "' is blocked. Please contact Quality team", True)
                    txtSerialNb.Clear()
                    Exit Sub
                End If
            End If

            ' Buyoff gate - re-checked here for the Save-button / WO stage-out paths that reach
            ' markStageOut without a scan.
            If IsBlockedByBuyoff(txtSerialNb.Text) Then
                txtSerialNb.Clear()
                Exit Sub
            End If

            ' Serial-suffix gate - re-checked here for the same Save-button / WO stage-out paths.
            If IsBlockedBySerialSuffix(txtSerialNb.Text) Then
                txtSerialNb.Clear()
                Exit Sub
            End If

            ' Customer Approval gate - here as well as in txtSerialNb_KeyDown because the
            ' Save button (TR1-Trixell data-matrix scan at PACK) reaches markStageOut directly.
            If IsPackBlockedByCustomerApproval(txtSerialNb.Text) Then
                txtSerialNb.Clear()
                Exit Sub
            End If

            ' Failure-analysis gate (Lam Research, FINAL VISUAL INSPECTION) - re-checked here for the
            ' paths that reach markStageOut without a scan; the window opens only if not yet validated.
            If IsBlockedByFailureAnalysisValidation(txtSerialNb.Text, False) Then
                txtSerialNb.Clear()
                Exit Sub
            End If

#End Region

            Dim ConcessionSLBlock As DataTable
            ConcessionSLBlock = mySig.ConcessionSLBlock(Sn.ToString(), bookingStage)
            If ConcessionSLBlock.Rows.Count > 0 Then
                MsgBox("The Serial Number " & Sn.ToString() & " is blocked for Concession signed copy not received from customer. Please Contact Quality team.")
                addStatus("Serial number '" & Sn.ToString() & "' is blocked for Concession signed copy not received from customer. Please Contact Quality team.", True)
                txtSerialNb.Clear()
                Exit Sub
            End If


            Dim BlockedSerialNbs As DataTable
            BlockedSerialNbs = mySig.BlockedSerialNbsForPreBakking(Sn.ToString())
            If BlockedSerialNbs.Rows.Count > 0 Then

                MsgBox("The Serial Number " & Sn.ToString() & "is blocked for PreBakking.Please contact Quality team.")
                addStatus("Serial number '" & Sn.ToString() & "' is blocked for PreBakking. Please contact Quality team", True)
                txtSerialNb.Clear()

                Exit Sub

            End If

            ' --- Stage-In idle time monitoring (paste printing) ---
            ' Enabled only where configured in Tbl_ProgramSpecifics (by ProductCode or Project).
            idleMonitorEnabledForScan = False
            idleMonitorProduct = ""

            If SNbdata(1).ToUpper() = "STAGE IN" _
               AndAlso SNbdata IsNot Nothing AndAlso SNbdata.Count > 5 Then
                idleMonitorProduct = SNbdata(1)
                Dim idleProject As String = SNbdata(5)
                idleMonitorEnabledForScan = True
                ''mySig.getProgramSpecifics("FrmStageOut", "StageInIdleMonitor", idleMonitorProduct, "none") _OrElse mySig.getProgramSpecifics("FrmStageOut", "StageInIdleMonitor", idleProject, "none")
            End If

            If idleMonitorEnabledForScan Then
                Const IDLE_MIN_MINUTES As Integer = 30
                Const IDLE_MAX_MINUTES As Integer = 480 ' 8 hours

                ' 1) Already blocked? Only IPQA/Admin can clear it (a long gap never auto-clears).
                If mySig.IsStageInBlocked(cmbWoNb.Text, cmbStage.Text) Then
                    MessageBox.Show("Stage-in blocked! Paste printing machine idle for more than 30 minutes. Stencil manual cleaning required.", "Stage-In Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    addStatus("Stage In blocked for serial number " & txtSerialNb.Text & " - machine idle, stencil cleaning required. Contact IPQA / Process team.", True)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                ' 2) Measure idle gap since the last STAGE IN scan (server time).
                Dim idleGap As Integer = mySig.GetMinutesSinceLastStageInScan(cmbWoNb.Text, cmbStage.Text)
                If idleGap >= IDLE_MIN_MINUTES AndAlso idleGap <= IDLE_MAX_MINUTES Then
                    mySig.BlockStageInForIdle(cmbWoNb.Text, cmbStage.Text, idleMonitorProduct, txtSerialNb.Text, idleGap)
                    MessageBox.Show("Stage-in blocked! Paste printing machine idle for more than 30 minutes. Stencil manual cleaning required.", "Stage-In Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    addStatus("Stage In blocked for serial number " & txtSerialNb.Text & " - machine idle for " & idleGap & " minutes. Stencil cleaning required, contact IPQA / Process team.", True)
                    txtSerialNb.Clear()
                    Exit Sub
                End If
                ' gap < 30 = normal; gap > 8 hr or -1 (no prior scan) = fresh start (1st serial) - both allowed.
            End If
            ' --- end idle monitoring ---

            If cmbStage.Text.Contains("MANUAL SOLDERING") And cmbProducts.Text.Contains("TR163641949") Then

                Dim UnblockedSerialNos As DataTable = New DataTable()
                UnblockedSerialNos = mySig.UnBlockedSerialNbsForPreBakking(Sn.ToString())
                If UnblockedSerialNos.Rows.Count > 0 Then
                    Dim UnBlockedate As DateTime = UnblockedSerialNos.Rows(0)("Unblockeddate")
                    Dim UnBlockedDateTime As DateTime = UnBlockedate.AddDays(30)
                    If Not UnBlockedDateTime.Subtract(Now).TotalMinutes > 0 Then
                        mySig.InsertFgBlockedSerialNumbersForPreBakking(Sn.ToString(), cmbStage.Text.ToString())
                        BackColor = Color.Red
                        MsgBox("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering. Please contact Quality")
                        addStatus("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering . Please contact Quality.", False)
                        BackColor = SystemColors.Control
                        txtSerialNb.Clear()
                        Exit Sub
                    End If
                Else
                    Dim AOIStageINtable As DataTable = New DataTable()
                    AOIStageINtable = mySig.GetAOIINDate(Sn.ToString())
                    If AOIStageINtable.Rows.Count > 0 Then
                        Dim AOIstageidate As DateTime = AOIStageINtable.Rows(0)("OutDateTime")
                        Dim AOIinExpiryDatetime As DateTime = AOIstageidate.AddDays(30)
                        If Not AOIinExpiryDatetime.Subtract(Now).TotalMinutes > 0 Then
                            mySig.InsertFgBlockedSerialNumbersForPreBakking(Sn.ToString(), cmbStage.Text.ToString())
                            BackColor = Color.Red
                            MsgBox("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering. Please contact Quality")
                            addStatus("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering . Please contact Quality.", False)
                            BackColor = SystemColors.Control
                            txtSerialNb.Clear()
                            Exit Sub
                        End If
                    End If
                End If

            End If
            For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows
                If row.Cells("SubAssemblyProductCode").Value = "Customer Serial No." Then
                    If row.Cells("SubAssemblySlNb").Value = Sn Then
                        addStatus("Customer serial number '" & row.Cells("SubAssemblySlNb").Value & "' is same as centum serial number", True)
                        Exit Sub
                    End If
                End If

            Next


#Region "Elephant Chart"
            Try
                If Not mySig.getProgramSpecifics("FrmStageOut", "markStageOutElephantChart", cmbWoNb.Text, "none") Then
                    If MarkElephantchartdgv.Rows.Count > 0 Then
                        If cmbPassFail.Text = "Fail" Then
                            Dim noOfCheckes As Integer = 0
                            For Each row As DataGridViewRow In MarkElephantchartdgv.Rows
                                If row.Cells(4).Value = True Then
                                    Dim userid = row.Cells(2).Value
                                    Dim username = mySig.GetUserNameasstring(row.Cells(2).Value)
                                    If mySig.getResourcesForAnOperation(row.Cells(1).Value) = "Machine" Then
                                        userid = row.Cells(1).Value
                                        username = row.Cells(1).Value
                                    End If
                                    mySig.markElephantChart(userid, username, row.Cells(1).Value, DefectCodeComboBox.Text, TechnologyComboBox.Text, row.Cells(3).Value, cmbProducts.Text.Substring(cmbProducts.Text.IndexOf("--") + 2).Trim(), txtSerialNb.Text)
                                    noOfCheckes += 1
                                End If
                            Next
                            If cmbWoNb.Text.StartsWith("R") Or CmbDFM.Text.Length > 0 Or DefectCodeComboBox.Text = "ECN rework" Then
                                noOfCheckes = 1
                            End If
                            If noOfCheckes = 0 Then
                                MsgBox("Elephant Chart must be marked")
                                addStatus("No checks found for Elephant Chart", False)
                                txtSerialNb.Clear()
                                Exit Sub

                            End If
                        End If
                    End If
                End If

            Catch ex As Exception

            End Try

#End Region

#Region "Auto Line Stop"

            Dim stopline As Boolean = False
            Dim blockReason As String = String.Empty

            Dim currentDate As DateTime = DateTime.Now
            Dim shift As String = ""
            If currentDate.Hour >= 6 And currentDate.Hour <= 14 Then
                shift = "ShiftA"
            ElseIf currentDate.Hour > 14 And currentDate.Hour <= 22 Then
                shift = "ShiftB"
            Else
                shift = "ShiftC"
            End If

            If cmbPassFail.Text = "Fail" And (DefectCodeComboBox.Text.ToUpper <> "CONCESSION" And DefectCodeComboBox.Text.ToUpper <> "DFM ISSUE") And (cmbStage.Text.ToUpper.Contains("INSPECTION")) Then
                autolinestop.Add(DefectCodeComboBox.Text)
                Dim consecutiveDefects As Integer = 1
                For i As Integer = 1 To autolinestop.Count - 1
                    If autolinestop(i) = autolinestop(i - 1) Then
                        consecutiveDefects += 1
                    Else
                        consecutiveDefects = 1
                    End If
                    If consecutiveDefects >= 3 Then Exit For
                Next
                If consecutiveDefects >= 3 Then
                    stopline = True
                    blockReason = $"Blocked due to consecutive defects of 3 '{autolinestop.Last()}' in a row."
                ElseIf autolinestop.Count >= 3 Then
                    stopline = True
                    blockReason = $"Blocked due to 3 or more unique defects."
                ElseIf mySig.checkdefectrate(cmbWoNb.Text, bookingStage) Then
                    stopline = True
                    blockReason = $"Blocked due to high defect rate in the last hour."
                Else
                    stopline = False
                End If

                Dim yeild As Integer = mySig.GetCurrentShiftYeildforStgeandWO(cmbWoNb.Text, bookingStage, shift)

                If yeild > 0 And yeild <= 90 Then
                    stopline = True
                    blockReason = $"Blocked due to Yeild Dropped to {yeild} for current shift"
                End If

                If stopline Then
                    Dim sendmail = mySig.InsertLineStop(cmbWoNb.Text, cmbStage.Text, blockReason)
                    Try
                        Dim mymailer As New Mailer
                        If sendmail Then
                            mymailer.sendlinestopmail(cmbProducts.Text, cmbWoNb.Text, blockReason, cmbStage.Text)
                        End If

                    Catch ex As Exception

                    End Try

                    autolinestop.Clear()
                End If
            End If
            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutAutoLineStop", "all", "none") Then
                If mySig.StopLine(cmbWoNb.Text, cmbStage.Text) Then
                    MessageBox.Show("This Line Is Stopped Due To High Defect Rate", "Line Stopped By Sigma", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If


#End Region






#Region "SIC Document"
            If cmbProducts.Text.Contains("Thales") Then
                Dim WOID As Integer
                Dim OperationId = (Me.cmbStage.SelectedValue).ToString()
                workorder = Trim(cmbWoNb.Text)
                Dim SICDocNo As DataTable
                Dim WODate As DataTable
                Dim Doc As String
                WODate = mySig.GetWorkOrderDate(workorder.ToString())
                WOID = WODate.Rows(0)("WorkOrderID")
                If WOID > 19785 Then
                    SICDocNo = mySig.GetSICDocumentNo(OperationId.ToString())
                    If SICDocNo.Rows.Count > 0 Then
                        Doc = SICDocNo.Rows(0)("SICDocumentNo").ToString()
                        TextBox1.Text = Doc
                    Else
                        MsgBox("SIC Document number is not Available  " & ProductCode.ToString() & " in the Product Master. Please Contact Product Engg.")
                        txtSerialNb.Clear()
                        Exit Sub
                    End If
                End If
            End If
#End Region

#Region "Quality Alert"
            If cmbProducts.Text.StartsWith("T") Or cmbProducts.Text.StartsWith("LM1") Or cmbProducts.Text.StartsWith("LM2") Then
                If Not lnkQualityAlert.Text = "" Then
                    If lnkQualityAlert.LinkVisited = False Then
                        MsgBox("Please refer the quality alert document before stage out.")
                        Exit Sub
                    End If
                End If
                'Dim defalultpath As String = "\\centumfs\ems\FUNCTIONS\QUALITY\Quality alerts\"

                Dim Project As String = ""

                If cmbProducts.Text.StartsWith("T") Then
                    Project = "Thales"
                Else
                    Project = "Lam Research"
                End If

                'Dim model As String = cmbProducts.Text.ToUpper().Substring(0, 2)
                Dim product As String = cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (") - 0)
                Dim filepath As String = String.Format("\\centumfs\ems\FUNCTIONS\QUALITY\Quality alerts\{0}\{1}", Project, cmbProducts.Text.ToUpper().Substring(0, 3))

                Dim directoryInfo As New IO.DirectoryInfo(filepath)
                If lnkQualityAlert.Text = "" Then
                    If directoryInfo.Exists Then
                        For Each file In directoryInfo.GetFiles()
                            If file.Name.Substring(0, file.Name.IndexOf(".")).Contains(product) Then
                                lnkQualityAlert.Text = file.Name + "," + lnkQualityAlert.Text
                            End If
                        Next
                    End If
                End If
            End If
#End Region

            Dim Prdcode As DataTable
            Prdcode = mySig.GetProductCodeExp(ProductCode.ToString())
            Dim Expdate As Date
            Dim Expdate1 As Date

            If Prdcode.Rows.Count > 0 Then
                Expdate = Prdcode.Rows(0)("ExpireyDate").ToString()


                'Dim Expired As Date = Format(Expdate, "dd-MM-yyyy hh:mm:ss tt")

                Dim Expired As Date = Format(Expdate, "g")

                'Dim CurrentDate As Date = Format(Now, "dd-MM-yyyy hh:mm:ss tt")

                Dim CurrnDate As Date = Format(Now, "g")


                If Expired <= CurrnDate Then
                    MsgBox("The Product Code " & ProductCode.ToString() & " has been Expired. Please contact Quality team.")
                    Exit Sub
                End If
            End If

            If PanelRepairAction.Visible Then
                If cmbPassFail.Text = "Fail" And ComponentLocationTextBox.Text.Trim.Length = 0 Then
                    MsgBox("Please Update Location")
                    Return
                End If
            End If



            Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
            If woNb Is Nothing Then
                addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
                txtSerialNb.Text = ""
                Exit Sub
            End If

            If woNb <> cmbWoNb.Text Then
                Dim stgName As String = cmbStage.Text 'select the work order number and stage automatically
                cmbWoNb.SelectedIndex = -1
                cmbWoNb.Text = woNb
                If cmbWoNb.SelectedIndex = -1 Then 'work order doesn't belong to this product
                    cmbWoNb.Text = ""
                    cmbProducts.SelectedIndex = -1
                    cmbStage.SelectedIndex = -1
                    TextBox1.Text = ""
                    addStatus("Serial number '" & txtSerialNb.Text & "' belongs to work order number '" & woNb & "'", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                Else 'Work order belongs to this product. Select stage
                    cmbStage.SelectedIndex = -1
                    cmbStage.Text = stgName
                    If cmbStage.SelectedIndex = -1 Then 'Stage not available in this work order
                        cmbStage.Text = ""
                        TextBox1.Text = ""
                        addStatus("Stage '" & stgName & "' not available in this work order", True)
                        txtSerialNb.Text = ""
                        Exit Sub
                    End If
                End If
                'Old method. User is alerted that the serial number does not belong to selected work order. Users will select work order and stage manually.
                'addStatus("Serial number '" & txtSerialNb.Text & "' belongs to work order number '" & woNb & "'", True)
                'txtSerialNb.Text = ""
                'Exit Sub
            End If
            'CODE TO BLOCK THE X-RAY BOARDS STARTS
            Dim partNumber1 = String.Empty
            If cmbStage.Text.Contains("X-RAY PTH") Or cmbStage.Text.Contains("X-RAY SMT") Then
                Dim XrayBock As DataTable = New DataTable()
                partNumber1 = cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (") - 0)
                XrayBock = mySig.XrayBlock(partNumber1.ToString())
                If XrayBock.Rows.Count > 0 Then
                    Dim DBProdName As String
                    DBProdName = XrayBock.Rows(0)("XrayBlockProdName").ToString()
                    If DBProdName.ToString() = partNumber1.ToString() Then
                        addStatus("Please Contact NPI Team This " + DBProdName.ToString() + " Product Is Blocked For X-RAY Stage", True)
                        MsgBox("Please Contact NPI Team This " + DBProdName.ToString() + " Product Is Blocked For X-RAY Stage")
                        Exit Sub
                    End If
                End If
            End If
            'ENDS HERE  
            If cmbProducts.Text.Contains("R01BB0A0100C") Or cmbProducts.Text.Contains("R01BB0A0100D") Or cmbProducts.Text.Contains("R01BB1S1000B") Or cmbProducts.Text.Contains("R01BB1S5000D") Or cmbProducts.Text.Contains("R01BB2F1300C") Or cmbProducts.Text.Contains("R01BM1L02100B") Or cmbProducts.Text.Contains("R01FMCPP1000D") Then
                If cmbStage.Text.Contains("HAND LOADING") Then
                    addStatus("Contact Product Engineer for updation of Hand-loading SIC with Physical and Assembled board pictures ", True)
                    MsgBox("Contact Product Engineer for updation of Hand-loading SIC with Physical and Assembled board pictures")
                    Exit Sub
                End If
            End If


            'Serial no blocked for Final Visual Inspection and X-RAY PTH


            'Ends Here
            'Location
            If cmbProducts.Text.Contains("A05-ABB Sweden") Then
                Dim Location As DataTable = New DataTable()
                Dim LOC = mySig.GetLocation(Sn.ToString(), ComponentLocationTextBox.Text)
                If LOC.Rows.Count > 0 Then
                    MsgBox("The component Location " + ComponentLocationTextBox.Text.ToString() + "already completed in Rework. Please contact Quality")
                    txtSerialNb.Text = ""
                    Exit Sub
                End If
            End If

            Dim ProductID As String = cmbProducts.SelectedValue
            If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                If cmbProducts.Text.Contains("R01-Rafael") Then
                    Dim producytype As New DataTable
                    producytype = mySig.ProductTypeByProductID(woNb)
                    'If producytype.Rows(0)("ProductType") = "Full PTH" Or producytype.Rows(0)("ProductType") = "Box Build" Then
                    Dim backendtrace As DataTable
                    backendtrace = mySig.BackEndTraceByWorkorderid(cmbWoNb.SelectedValue)
                    If backendtrace.Rows.Count > 0 Then
                        For i = 0 To backendtrace.Rows.Count - 1
                            If backendtrace.Rows(i)("IgaReceiptNumber").ToString() = "" Or backendtrace.Rows(i)("LotNumber").ToString() = "" Or backendtrace.Rows(i)("ManufacturerPartNo").ToString() = "" Or backendtrace.Rows(i)("ManufacturerDateCode").ToString() = "" Then
                                MsgBox("Some of the Component mandatory Fiels Are Empty like (DateCode,GRN,MPN,MFR) In Backend traceability For WorkOrder " + woNb.ToString() + " ")
                                addStatus("Some of the Component mandatory Fiels Are Empty like (DateCode,GRN,MPN,MFR) In Backend traceability For WorkOrder " + woNb.ToString() + "", True)
                                Exit Sub
                            End If
                        Next
                    Else
                        MsgBox("Backend traceability not created yet for WorkOrder " + woNb.ToString() + " ")
                        addStatus("Backend traceability not created yet for WorkOrder " + woNb.ToString() + "", True)
                        Exit Sub
                    End If
                    'End If
                End If
            End If


            If (cmbProducts.Text.Contains("AD4") Or cmbProducts.Text.Contains("AD7") Or cmbProducts.Text.Contains("BL1") Or cmbProducts.Text.Contains("AM1")) And SNbdata(4).Contains("001-KITTING") Then

                If mySig.isbackendcompleted(cmbWoNb.Text) > 0 Then
                    MsgBox("Some of the Component mandatory Fiels Are Empty like (DateCode,GRN,MPN,MFR) In Backend traceability For WorkOrder " + woNb.ToString() + " ")
                    addStatus("Some of the Component mandatory Fiels Are Empty like (DateCode,GRN,MPN,MFR) In Backend traceability For WorkOrder " + woNb.ToString() + "", True)
                    Exit Sub
                End If

            End If


            If mySig.IsBackendTraceEnabledForWoId(CLng(cmbWoNb.SelectedValue)) And SNbdata(7) = "03-BACKEND" And cmbPassFail.Text.Contains("Pass") Then

                If mySig.isbackendtraceenabledforstage(CLng(cmbProducts.SelectedValue), SNbdata(4)) Then

                    Dim backendtrace As DataTable
                    backendtrace = mySig.BackEndTraceByWorkorderid(cmbWoNb.SelectedValue)
                    Dim stage() As String = cmbStage.Text.Split(New Char() {"-"c}, 2)
                    Dim result As String = cmbStage.Text
                    If stage.Length = 2 Then
                        result = stage(1)
                    End If

                    If Not mySig.isBackendtraceAvailable(cmbWoNb.SelectedValue, result) Then
                        MsgBox("Backend Traceability Not Completed For WorkOrder " + woNb.ToString() + " ")
                        addStatus("Some of the Component mandatory Fields Are Empty like (DateCode,GRN,MPN,MFR) In Backend traceability For WorkOrder " + woNb.ToString() + "", True)
                        Exit Sub
                    Else

                        Dim exhaustedCpns As New List(Of String)

                        If backendtrace.Rows.Count > 0 Then
                            For i = 0 To backendtrace.Rows.Count - 1
                                If backendtrace.Rows(i)("IgaReceiptNumber").ToString() <> "" Then
                                    Dim cpn As String = backendtrace.Rows(i)("ComponentPartNb").ToString()

                                    If mySig.islinkingrequired(CLng(cmbProducts.SelectedValue), cpn, SNbdata(4)) Then
                                        Dim checkconsumedqty = mySig.CheckConsumedQty(cpn, CLng(cmbWoNb.SelectedValue))
                                        If checkconsumedqty = 0 AndAlso Not exhaustedCpns.Contains(cpn) Then
                                            exhaustedCpns.Add(cpn)
                                        End If
                                    End If
                                End If

                            Next

                            If exhaustedCpns.Count = 0 Then
                                mySig.LinkBackendTraceforSlnb(txtSerialNb.Text, result, CLng(cmbWoNb.SelectedValue))
                            Else
                                MsgBox("Stage-out blocked: reel exhausted for CPN(s): " & String.Join(", ", exhaustedCpns) & ". Contact your Backend Traceability user to load a new reel.")
                                addStatus("Backend Traceability reel exhausted for CPN(s): " & String.Join(", ", exhaustedCpns) & " For WorkOrder " + woNb.ToString(), True)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If

                        End If
                    End If
                End If
            End If

            'If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
            '    If cmbProducts.Text.Contains("Thales") Then
            '        Dim producytype As New DataTable
            '        producytype = mySig.ProductTypeByProductID(woNb)
            '        'If producytype.Rows(0)("ProductType") = "Full PTH" Or producytype.Rows(0)("ProductType") = "Box Build" Then
            '        Dim backendtrace As DataTable
            '        backendtrace = mySig.BackEndTraceByWorkorderid(cmbWoNb.SelectedValue)
            '        If backendtrace.Rows.Count > 0 Then
            '            For i = 0 To backendtrace.Rows.Count - 1
            '                If backendtrace.Rows(i)("IgaReceiptNumber").ToString() = "" Or backendtrace.Rows(i)("LotNumber").ToString() = "" Or backendtrace.Rows(i)("ManufacturerPartNo").ToString() = "" Or backendtrace.Rows(i)("ManufacturerDateCode").ToString() = "" Then
            '                    MsgBox("Some of the Component mandatory Fields Are Empty like (DateCode,GRN,MPN,MFR) In Backend traceability For WorkOrder " + woNb.ToString() + " ")
            '                    addStatus("Some of the Component mandatory Fiels Are Empty like (DateCode,GRN,MPN,MFR) In Backend traceability For WorkOrder " + woNb.ToString() + "", True)
            '                    Exit Sub
            '                End If
            '            Next
            '        End If
            '    End If
            'End If

#Region "Inito FVI1 Battery and NG Serial Validation"
            If bookingStage.Contains("FINAL VISUAL INSPECTION 1") And SNbdata(1).Contains("IN1NGR_MB") And cmbPassFail.Text = "Pass" Then
                Dim scannedBatteryQR As String = InputBox("Scan the Battery QR code", "Battery QR Verification", "")
                If String.IsNullOrEmpty(scannedBatteryQR) Then
                    addStatus("Battery QR scan cancelled. Stage out aborted.", True)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                Dim batteryParent As String = mySig.getParentSerialNumberForSubAssemblySerialNumber(scannedBatteryQR.Trim())
                If String.IsNullOrEmpty(batteryParent) Then
                    addStatus("Scanned Battery QR '" & scannedBatteryQR & "' is not married to any board", True)
                    MsgBox("Battery QR not found in sub-assembly records", MsgBoxStyle.Exclamation)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                If Not batteryParent.Equals(txtSerialNb.Text.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    addStatus("Battery QR '" & scannedBatteryQR & "' is married to '" & batteryParent & "', not to '" & txtSerialNb.Text & "'", True)
                    MsgBox("Battery QR mismatch. Expected parent: " & txtSerialNb.Text & ", Actual parent: " & batteryParent, MsgBoxStyle.Exclamation)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                Dim scannedGS1Barcode As String = InputBox("Scan the NG Serial Number barcode", "NG Serial Verification", "")
                If String.IsNullOrEmpty(scannedGS1Barcode) Then
                    addStatus("NG Serial scan cancelled. Stage out aborted.", True)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                Dim ngSerial As String = ""
                Dim gs1Match As Match = Regex.Match(scannedGS1Barcode, "\(21\)([^\(]+)")
                If gs1Match.Success Then
                    ngSerial = gs1Match.Groups(1).Value.Trim()
                Else
                    ngSerial = scannedGS1Barcode.Trim()
                End If

                If String.IsNullOrEmpty(ngSerial) Then
                    addStatus("Could not extract NG serial from scanned barcode", True)
                    MsgBox("Invalid NG barcode format", MsgBoxStyle.Exclamation)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                Dim ngParent As String = mySig.getParentSerialNumberForSubAssemblySerialNumber(ngSerial)
                If String.IsNullOrEmpty(ngParent) Then
                    addStatus("NG Serial '" & ngSerial & "' is not married to any board", True)
                    MsgBox("NG Serial Number not found in sub-assembly records", MsgBoxStyle.Exclamation)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                If Not ngParent.Equals(txtSerialNb.Text.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    addStatus("NG Serial '" & ngSerial & "' is married to '" & ngParent & "', not to '" & txtSerialNb.Text & "'", True)
                    MsgBox("NG Serial mismatch. Expected parent: " & txtSerialNb.Text & ", Actual parent: " & ngParent, MsgBoxStyle.Exclamation)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                addStatus("Battery QR and NG Serial '" & ngSerial & "' verified for " & txtSerialNb.Text, False)
            End If
#End Region

#Region "Inito FG Packaging Validation (IN1NG000-001)"
            ' Scan-and-validate controls for the Inito FG box-assembly routing. The unit (txtSerialNb) is the
            ' full FG GS1 serial; its device id is the (21) value. No new marriages here - validations only.
            ' EXACT product match (ProductCode is the code up to " (", uppercased) so no other product -
            ' including a variant like IN1NG000-001_D - is ever affected.
            If cmbPassFail.Text = "Pass" AndAlso ProductCode = "IN1NG000-001" Then
                Dim fgUnit As String = txtSerialNb.Text.Trim()
                Dim unit21 As String = InitoExtract21(fgUnit)

                ' 155 LABEL PLACEMENT: scan the printed label and confirm it is this unit's label.
                If bookingStage.Contains("LABEL PLACEMENT") Then
                    Dim scannedLabel As String = InputBox("Scan the printed label", "Label Placement Verification", "")
                    If String.IsNullOrEmpty(scannedLabel) Then
                        addStatus("Label scan cancelled. Stage out aborted.", True) : txtSerialNb.Clear() : Exit Sub
                    End If
                    If unit21 = "" OrElse Not unit21.Equals(InitoExtract21(scannedLabel), StringComparison.OrdinalIgnoreCase) Then
                        addStatus("Printed label '" & scannedLabel & "' does not match unit " & fgUnit, True)
                        MsgBox("Printed label does not match this unit. Expected (21): " & unit21, MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If
                    addStatus("Label verified for " & fgUnit, False)
                End If

                ' 170 FINAL VISUAL INSPECTION & 190 DOCK AUDIT: scan QR Matrix + IWR + White Box, all must
                ' belong to this unit.
                If bookingStage.Contains("FINAL VISUAL INSPECTION") OrElse bookingStage.Contains("DOCK AUDIT") Then
                    ' QR Matrix = the FG GS1 (its (21) must equal the unit's (21))
                    Dim qr As String = InputBox("Scan the QR Matrix", "QR Matrix Verification", "")
                    If String.IsNullOrEmpty(qr) Then
                        addStatus("QR Matrix scan cancelled. Stage out aborted.", True) : txtSerialNb.Clear() : Exit Sub
                    End If
                    If unit21 = "" OrElse Not unit21.Equals(InitoExtract21(qr), StringComparison.OrdinalIgnoreCase) Then
                        addStatus("QR Matrix '" & qr & "' does not match unit " & fgUnit, True)
                        MsgBox("QR Matrix does not match this unit. Expected (21): " & unit21, MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If

                    ' IWR Number = the unit's (21)
                    Dim iwr As String = InputBox("Scan the IWR Number", "IWR Verification", "")
                    If String.IsNullOrEmpty(iwr) Then
                        addStatus("IWR scan cancelled. Stage out aborted.", True) : txtSerialNb.Clear() : Exit Sub
                    End If
                    If unit21 = "" OrElse Not unit21.Equals(iwr, StringComparison.OrdinalIgnoreCase) Then
                        addStatus("IWR '" & iwr & "' does not match unit " & fgUnit, True)
                        MsgBox("IWR Number does not match this unit. Expected: " & unit21, MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If

                    ' White Box Serial: if it is a married sub-assembly it must resolve to THIS unit.
                    Dim whiteBox As String = InputBox("Scan the White Box Serial Number", "White Box Verification", "")
                    If String.IsNullOrEmpty(whiteBox) Then
                        addStatus("White Box scan cancelled. Stage out aborted.", True) : txtSerialNb.Clear() : Exit Sub
                    End If
                    If Not String.IsNullOrEmpty(whiteBox) AndAlso Not whiteBox.Equals(InitoExtract21(fgUnit), StringComparison.OrdinalIgnoreCase) Then
                        addStatus("White Box '" & whiteBox & "' is linked to '" & whiteBox & "', not to '" & fgUnit & "'", True)
                        MsgBox("White Box Serial mismatch. Expected unit: " & fgUnit & ", actual: " & whiteBox, MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If

                    addStatus("QR Matrix / IWR / White Box verified for " & fgUnit, False)
                End If
            End If
#End Region

#Region "PCB Batch Traceability (bare-PCB identity per serial)"
            ' Captures WHICH bare-PCB batch this board was baked in, while the batch is still
            ' physically segregated. After baking the boards are shuffled, so this is the only
            ' point at which the association is physically knowable - PP linking replays it.
            ' Opt-in per product (FrmStageout / PcbBatchTrace / <ProductCode> / none). Rafael only
            ' for now - every R01 product currently in production routes through 'PCB BAKING IN'
            ' (the four on the plain 'PCB BAKING' stage were last built in March 2025).
            ' NOT gated on Pass. Which PCB batch a board came from is a fact whether it passes or
            ' fails at bake-in, and pass/fail is not even validated until much later in this method
            ' (see "Select Pass / Fail to do Stage Out"), so requiring it here meant the batch
            ' prompt silently did not appear when the operator scanned before choosing Pass.
            If bookingStage.ToUpper().Contains("PCB BAKING IN") AndAlso
               mySig.IsPcbBatchCaptureEnabled(ProductCode) Then

                ' Quantity control: a batch of 50 accepts at most 50 boards. The 51st scan forces
                ' the next batch data matrix instead of silently over-recording a date code.
                If Not ResolvePcbBakingBatch() Then
                    txtSerialNb.Clear() : Exit Sub
                End If

                ' Fan the batch out into the process-parameter grid; the existing save loop then
                ' persists all of it per serial into WorkOrderOpSerialNbParameters.
                FillPcbBatchParameters()
            End If
#End Region

#Region "Inito NG FVI-2 IWR/GS1 Validation"
            ' At FINAL VISUAL INSPECTION 2 the NG unit is staged out by its full QR datamatrix
            ' (txtSerialNb). Pop-ups validate the IWR Number and GS1 Number scanned now against what
            ' was married to this same unit at ACCESSORIES PACKING.
            If cmbPassFail.Text = "Pass" AndAlso cmbStage.Text.Contains("FINAL VISUAL INSPECTION 2") Then
                Dim ngFviCode As String = cmbProducts.Text.ToUpper()
                If ngFviCode.Contains("IN1NG000-020_A") OrElse ngFviCode.Contains("IN1NG000-031_A") OrElse
                   ngFviCode.Contains("IN1NG000-021_D") OrElse ngFviCode.Contains("IN1NG000-037_A") OrElse
                   ngFviCode.Contains("IN1NG000-038_A") Then
                    Dim fgUnit As String = txtSerialNb.Text.Trim()
                    Dim iwrMarried As String = mySig.GetMarriedSubAssemblyValue(fgUnit, "IWR Number")
                    Dim gs1Married As String = mySig.GetMarriedSubAssemblyValue(fgUnit, "GS1 Number")

                    If String.IsNullOrEmpty(iwrMarried) Then
                        addStatus("No IWR Number was married at Accessories Packing for this unit. Stage out blocked.", True)
                        MsgBox("No Accessories Packing IWR record found for this unit.", MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If

                    Dim scannedIwr As String = InputBox("Scan the IWR Number", "IWR Verification", "")
                    If String.IsNullOrEmpty(scannedIwr) Then
                        addStatus("IWR scan cancelled. Stage out aborted.", True)
                        txtSerialNb.Clear() : Exit Sub
                    End If
                    If Not InitoExtract21(scannedIwr).Equals(iwrMarried, StringComparison.OrdinalIgnoreCase) Then
                        addStatus("Scanned IWR '" & scannedIwr & "' does not match the married IWR '" & iwrMarried & "'. Stage out blocked.", True)
                        MsgBox("IWR mismatch. Expected: " & iwrMarried, MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If

                    Dim scannedGs1 As String = InputBox("Scan the GS1 Number", "GS1 Verification", "")
                    If String.IsNullOrEmpty(scannedGs1) Then
                        addStatus("GS1 scan cancelled. Stage out aborted.", True)
                        txtSerialNb.Clear() : Exit Sub
                    End If
                    If String.IsNullOrEmpty(gs1Married) OrElse Not scannedGs1.Contains(gs1Married) Then
                        addStatus("Scanned GS1 '" & scannedGs1 & "' does not match the married GS1 '" & gs1Married & "'. Stage out blocked.", True)
                        MsgBox("GS1 mismatch. Expected: " & gs1Married, MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If

                    addStatus("FVI-2 Verified: IWR " & iwrMarried & " / GS1 " & gs1Married & " for " & fgUnit, False)
                End If
            End If
#End Region

#Region "Inito NG FVI-3 Kit-Box Validation"
            ' At FINAL VISUAL INSPECTION 3, validate the three fields married at KIT BOX - IWR PACKING
            ' for this unit: GS1 - KIT BOX, Sl. No. - KIT BOX and Strip Supplier GS1. Each scanned value
            ' must contain / match what was married. Unit arrives via the IWR path (IWR-only stage).
            If cmbPassFail.Text = "Pass" AndAlso cmbStage.Text.Contains("FINAL VISUAL INSPECTION 3") Then
                Dim ngFvi3Code As String = cmbProducts.Text.ToUpper()
                If ngFvi3Code.Contains("IN1NG000-020_A") OrElse ngFvi3Code.Contains("IN1NG000-031_A") OrElse
                   ngFvi3Code.Contains("IN1NG000-021_D") OrElse ngFvi3Code.Contains("IN1NG000-037_A") OrElse
                   ngFvi3Code.Contains("IN1NG000-038_A") Then
                    Dim fgUnit3 As String = txtSerialNb.Text.Trim()
                    Dim gs1KitBox As String = mySig.GetMarriedSubAssemblyValue(fgUnit3, "Gs1 - KIT BOX")
                    Dim slNoKitBox As String = mySig.GetMarriedSubAssemblyValue(fgUnit3, "Sl. No. - KIT BOX")
                    Dim stripGs1 As String = mySig.GetMarriedSubAssemblyValue(fgUnit3, "Strip Supplier GS1")

                    If String.IsNullOrEmpty(gs1KitBox) AndAlso String.IsNullOrEmpty(slNoKitBox) AndAlso String.IsNullOrEmpty(stripGs1) Then
                        addStatus("No Kit Box - IWR Packing marriage found for this unit. Stage out blocked.", True)
                        MsgBox("No Kit Box packing records found for this unit. Complete Kit Box - IWR Packing first.", MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear() : Exit Sub
                    End If

                    ' GS1 - KIT BOX
                    Dim scGs1Box As String = InputBox("Scan the GS1 - KIT BOX", "GS1 - KIT BOX Verification", "")
                    If String.IsNullOrEmpty(scGs1Box) Then
                        addStatus("GS1 - KIT BOX scan cancelled. Stage out aborted.", True) : txtSerialNb.Clear() : Exit Sub
                    End If
                    If gs1KitBox = "" OrElse Not scGs1Box.Contains(gs1KitBox) Then
                        addStatus("Scanned GS1 - KIT BOX '" & scGs1Box & "' does not match the married value '" & gs1KitBox & "'. Stage out blocked.", True)
                        MsgBox("GS1 - KIT BOX mismatch. Expected: " & gs1KitBox, MsgBoxStyle.Exclamation) : txtSerialNb.Clear() : Exit Sub
                    End If

                    ' Sl. No. - KIT BOX
                    Dim scSlBox As String = InputBox("Scan the Sl. No. - KIT BOX", "Sl. No. - KIT BOX Verification", "")
                    If String.IsNullOrEmpty(scSlBox) Then
                        addStatus("Sl. No. - KIT BOX scan cancelled. Stage out aborted.", True) : txtSerialNb.Clear() : Exit Sub
                    End If
                    If slNoKitBox = "" OrElse Not (scSlBox.Contains(slNoKitBox) OrElse InitoExtract21(scSlBox).Equals(slNoKitBox, StringComparison.OrdinalIgnoreCase)) Then
                        addStatus("Scanned Sl. No. - KIT BOX '" & scSlBox & "' does not match the married value '" & slNoKitBox & "'. Stage out blocked.", True)
                        MsgBox("Sl. No. - KIT BOX mismatch. Expected: " & slNoKitBox, MsgBoxStyle.Exclamation) : txtSerialNb.Clear() : Exit Sub
                    End If

                    ' Strip Supplier GS1
                    Dim scStrip As String = InputBox("Scan the Strip Supplier GS1", "Strip Supplier GS1 Verification", "")
                    If String.IsNullOrEmpty(scStrip) Then
                        addStatus("Strip Supplier GS1 scan cancelled. Stage out aborted.", True) : txtSerialNb.Clear() : Exit Sub
                    End If
                    If stripGs1 = "" OrElse Not scStrip.Contains(stripGs1) Then
                        addStatus("Scanned Strip Supplier GS1 '" & scStrip & "' does not match the married value '" & stripGs1 & "'. Stage out blocked.", True)
                        MsgBox("Strip Supplier GS1 mismatch. Expected: " & stripGs1, MsgBoxStyle.Exclamation) : txtSerialNb.Clear() : Exit Sub
                    End If

                    addStatus("FVI-3 Verified: Kit Box GS1 / Sl.No / Strip Supplier for " & fgUnit3, False)
                End If
            End If
#End Region

#Region "Rejection Flow"

            Dim selectedstage = cmbStage.Text.Substring(cmbStage.Text.IndexOf("-") + 1)
            Dim selectedproject = cmbProducts.Text.Substring(cmbProducts.Text.IndexOf("--") + 2).Trim()

            Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
            If wipstage.Contains("[") And wipstage.Contains("]") Then
                OperationSubAssembliesListDataGridView.Visible = False
                OperationSIC_ListDataGridView.Visible = False


                If cmbProducts.Text.Contains("IN1") And (cmbStage.Text.Contains("MECHANICAL ASSEMBLY 1") Or (cmbStage.Text.Contains("MECHANICAL ASSEMBLY 2"))) Then
                    OperationSubAssembliesListDataGridView.Visible = True
                End If

                If OperationSubAssembliesListDataGridView.Visible = True Then
                    For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows

                        Dim a As String = row.Cells("SubAssemblySlNb").Value().ToString()
                        Dim i As Integer = a.Length()
                        If row.Cells("SubAssemblySlNb").Value = "" OrElse row.Cells("SubAssemblySlNb").Value().ToString().Length <= 1 OrElse row.Cells("SubAssemblySlNb").Value.ToString().Trim() = "" Then
                            addStatus("Enter Marry Details", True)
                            txtSerialNb.Text = ""

                            Exit Sub
                        End If
                    Next
                End If


                If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Then
                    OperationParametersListDataGridView.Visible = True
                End If


                Dim tempStage = wipstage.Substring(wipstage.IndexOf("[") + 1, wipstage.Substring(wipstage.IndexOf("[")).Length - 2)


                If tempStage <> cmbStage.Text Then
                    Dim pendingMarker As String = If(tempStage.EndsWith(" (ReInspection)"), "ReInspection", If(tempStage.EndsWith(" (Debug)"), "Debug", If(tempStage.EndsWith(" (Rework)"), "Rework", "")))
                    If pendingMarker <> "" Then
                        addStatus("Serial number " & txtSerialNb.Text & " failed at '" & tempStage.Substring(0, tempStage.LastIndexOf(" (")) & "' and is pending " & pendingMarker & ".", True)
                        MsgBox("Serial number " & txtSerialNb.Text & " failed at '" & tempStage.Substring(0, tempStage.LastIndexOf(" (")) & "' and is pending " & pendingMarker & "." & vbCrLf &
                               "Complete ReInspection / Debug / Rework first.", MsgBoxStyle.Exclamation)
                        txtSerialNb.Clear()
                        Return
                    End If
                    addStatus("Serial number " & txtSerialNb.Text & " belongs to stage '" & tempStage & "'. Check if this is a duplicate serial number.", True)
                    MsgBox("Serial number " & txtSerialNb.Text & " belongs to stage '" & tempStage & "'. Check if this is a duplicate serial number.", MsgBoxStyle.Exclamation)
                    txtSerialNb.Clear()
                    Return
                End If

                Dim rejectionFlowId As Long = mySig.GetRejectionFlowId(txtSerialNb.Text)

                If rejectionFlowId = 0 Or rejectionFlowId = -1 Then
                    MsgBox("Network related error occured in getting data. please try again later")
                    txtSerialNb.Clear()
                    Return
                End If

                Dim tempStage2 = mySig.GetRejectionFlowStageForId(rejectionFlowId)
                If tempStage2 <> cmbStage.Text Then
                    addStatus("Serial number " & txtSerialNb.Text & " belongs to stage '" & tempStage2 & "'. Check if this is a duplicate serial number.", True)
                    MsgBox("Serial number " & txtSerialNb.Text & " belongs to stage '" & tempStage2 & "'. Check if this is a duplicate serial number.", MsgBoxStyle.Exclamation)
                    txtSerialNb.Clear()
                    Return
                End If

                If Not mySig.IsStageInDoneForRejectionFlow(rejectionFlowId) Then
#Region "PalletScanStageInRejectionFlow"
                    Dim operationID As Integer = mySig.getoperationIdForAOperation(cmbProducts.SelectedValue, cmbStage.Text.Substring(cmbStage.Text.IndexOf("[") + 1).Replace("]", ""))
                    Dim PalletConfig As New Dictionary(Of Integer, List(Of String))
                    PalletConfig = mySig.getPalletConfigForAStage(operationID)
                    If PalletConfig.Count = 0 Then GoTo skippalletscanrf
                    Dim scannedQRCodes As New Dictionary(Of Integer, String)
Rescanrf:           Dim workorderopsnbid As Long = mySig.GetRejectionFlowOpslnbId(txtSerialNb.Text, "MIN", SNbdata(4))
                    For Each order In PalletConfig.Keys.OrderBy(Function(k) k)
                        Dim validQRCodes As List(Of String) = PalletConfig(order)
                        Dim scanSuccessful As Boolean = False
                        While Not scanSuccessful
                            Dim scanResult As String = InputBox($"Please scan QR code for order {order}", "Scan Required", "")

                            If String.IsNullOrEmpty(scanResult) Then
                                If MessageBox.Show("Do you want to cancel the scanning process?", "Cancel Scanning", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                    Return
                                Else
                                    Continue While
                                End If
                            End If
                            If validQRCodes.Contains(scanResult) Then
                                scannedQRCodes.Add(order, scanResult)
                                scanSuccessful = True
                                mySig.appendRejectionflowProcessParameters(workorderopsnbid, "PalletQR" & order, scanResult)
                            Else
                                MessageBox.Show($"Wrong\Blocked code for order {order}. Please try again or contact product engineer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                scannedQRCodes.Clear()
                                GoTo Rescanrf
                            End If
                        End While
                    Next
skippalletscanrf:
#End Region
                    cmbPassFail.SelectedIndex = -1

                    If MessageBox.Show("Do you want to do the STAGE IN.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then



                        'If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) And (wipstage.Contains("MACHINE D1 WATER CLEANING 1") Or wipstage.Contains("MACHINE D1 WATER CLEANING 2") Or wipstage.Contains("MACHINE D1 WATER CLEANING 3")) Then

                        '    If mySig.IsCleaningSerialNumberLinked(txtSerialNb.Text, SNbdata(4)) = 0 Then
                        '        MessageBox.Show("Scanned Serial Number " & txtSerialNb.Text & " is not linked Kindly check")
                        '        Exit Sub
                        '    End If
                        'End If

                        mySig.DoStageInForRejectionFlow(rejectionFlowId)
                        addStatus(String.Format("Stage In done for the serial number {0}", txtSerialNb.Text), False)

                        Dim woOpSlNbIdStageIn = mySig.GetWorkorderOpsrialnumid(txtSerialNb.Text)
                        If woOpSlNbIdStageIn > 0 And scannedQRCodes IsNot Nothing Then
                            For Each pallets In scannedQRCodes
                                mySig.appendProcessParameters(woOpSlNbIdStageIn, "PalletQR" & pallets.Key, pallets.Value)
                            Next
                            mySig.UpdateCycleCountForAPallet(operationID)
                        End If
                        txtSerialNb.Clear()
                        Return
                    End If

                    addStatus(String.Format("Stage In not done for the serial number {0}", txtSerialNb.Text), False)
                    txtSerialNb.Clear()
                    Return

                End If


                If cmbPassFail.SelectedIndex = -1 Then
                    MsgBox("Select Pass / Fail to do Stage Out")
                    cmbPassFail.Focus()
                    txtSerialNb.Clear()
                    Return
                End If

                Dim rejectCount = mySig.GetRejectionFlowRejectCount(rejectionFlowId)

                If cmbPassFail.Text = "Pass" Then
#Region "PalletScanStageOutRejectionFlow"
                    Dim woOpSlNbIdAfterStageInrf As Long = mySig.GetRejectionFlowOpslnbId(txtSerialNb.Text, "MIN", SNbdata(4))
                    Dim PalletConfigOUTrf As New Dictionary(Of Integer, String)
                    PalletConfigOUTrf = mySig.getPalletConfigForAStageAfterStageIn(woOpSlNbIdAfterStageInrf)
                    If PalletConfigOUTrf.Count = 0 Then GoTo skippalletscanOutrfp
RescanOutrfp:
                    For Each order In PalletConfigOUTrf.Keys.OrderBy(Function(k) k)
                        Dim validQRCodes As String = PalletConfigOUTrf(order)
                        Dim scanSuccessful As Boolean = False
                        While Not scanSuccessful
                            Dim scanResult As String = InputBox($"Please scan QR code for order {order}", "Scan Required", "")

                            If scanResult <> "" And scanResult.Trim().Contains(validQRCodes.Trim()) Then
                                mySig.appendRejectionflowProcessParameters(woOpSlNbIdAfterStageInrf, "PalletQR" & order, scanResult)
                            End If

                            If String.IsNullOrEmpty(scanResult) Then
                                If MessageBox.Show("Do you want to cancel the scanning process?", "Cancel Scanning", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                    Return
                                Else
                                    Continue While
                                End If
                            End If
                            If validQRCodes.Equals(scanResult) Then
                                scanSuccessful = True
                            Else
                                MessageBox.Show($"Wrong\Blocked code for order {order}. Please try again or contact product engineer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                GoTo RescanOutrfp
                            End If
                        End While
                    Next
skippalletscanOutrfp:
#End Region
                    mySig.DoPassStageOutForRejectionFlow(rejectionFlowId, rejectCount)

                    Dim nextIdForRejectionFlow = mySig.GetRejectionFlowId(txtSerialNb.Text)
                    Dim Rejectionflowwoopsnbid = mySig.GetWorkorderOpsrialnumid(txtSerialNb.Text)

                    Dim reworkavailable = mySig.Reworkavailable(txtSerialNb.Text)

                    If nextIdForRejectionFlow = -1 Then
                        Dim newStage = mySig.getStageForWoOpSlNumId(mySig.GetRejectionFlowWorkOrderOpSlNumIdForId(rejectionFlowId))

                        If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) Then
                            Dim returnvalue As String = mySig.GetSpecificReturnValue("FrmStageOut", "Rejectionflowsequence", "none", selectedproject)

                            If newStage.Contains("FINAL VISUAL INSPECTION") Then
                                returnvalue = ""
                                mySig.UpdateWipStageToExitRejectionFlow(txtSerialNb.Text, newStage)
                            Else
                                If reworkavailable > 0 Then
                                    mySig.UpdateWipStageToExitRejectionFlow(txtSerialNb.Text, newStage & " (" & returnvalue & ")")
                                Else
                                    mySig.UpdateWipStageToExitRejectionFlow(txtSerialNb.Text, newStage)
                                End If
                            End If

                            If OperationParametersListDataGridView.Visible = True Then
                                For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                                    'mySig.appendProcessParameters_temp(woOpSlNbId_Temp, prmRow.Cells("ParameterName").Value, prmRow.Cells("ParameterValue").Value)
                                    mySig.appendRejectionflowProcessParameters(Rejectionflowwoopsnbid, prmRow.Cells("ParameterName").Value, prmRow.Cells("ParameterValue").Value)
                                Next
                            End If

                        Else
                            mySig.UpdateWipStageToExitRejectionFlow(txtSerialNb.Text, newStage)
                        End If

                        addStatus("Saved - " & txtSerialNb.Text & " - " & cmbPassFail.Text & "  (Next Stage: " & newStage & ")", False)

                    ElseIf nextIdForRejectionFlow <> 0 Then
                        Dim newStage = mySig.GetRejectionFlowStageForId(nextIdForRejectionFlow)
                        If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) And newStage = "" Then

                            Dim returnvalue As String = mySig.GetSpecificReturnValue("FrmStageOut", "Rejectionflowsequence", "none", selectedproject)

                            mySig.UpdateWipStageForRejectionFlow(txtSerialNb.Text, newStage & " (" & returnvalue & ")")


                            If OperationParametersListDataGridView.Visible = True Then
                                For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                                    ' mySig.appendProcessParameters_temp(woOpSlNbId_Temp, prmRow.Cells("ParameterName").Value, prmRow.Cells("ParameterValue").Value)
                                    mySig.appendRejectionflowProcessParameters(Rejectionflowwoopsnbid, prmRow.Cells("ParameterName").Value, prmRow.Cells("ParameterValue").Value)
                                Next
                            End If

                        Else
                            mySig.UpdateWipStageForRejectionFlow(txtSerialNb.Text, newStage)
                        End If
                        addStatus("Saved - " & txtSerialNb.Text & " - " & cmbPassFail.Text & "  (Next Stage: " & newStage & ")", False)
                    End If

                    Dim woOpSlNbId1 As Integer = mySig.getworderopserialNumberforstage(txtSerialNb.Text, cmbStage.Text)

                    If cmbProducts.Text.Contains("IN1") And (cmbStage.Text.Contains("MECHANICAL ASSEMBLY 1") Or (cmbStage.Text.Contains("MECHANICAL ASSEMBLY 2"))) Then
                        mySig.deletesubassemblysnb(woOpSlNbId1)
                        For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows
                            mySig.appendSubAssemblySerialNbs(woOpSlNbId1, row.Cells("SubAssemblyProductCode").Value, row.Cells("SubAssemblySlNb").Value)
                            row.Cells("SubAssemblySlNb").Value = DBNull.Value
                        Next
                        'OperationSubAssembliesListDataGridView.Focus()
                        'OperationSubAssembliesListDataGridView.CurrentCell = OperationSubAssembliesListDataGridView("SubAssemblySlNb", 0)
                    End If

                    txtSerialNb.Clear()
                    Return

                ElseIf cmbPassFail.Text = "Fail" Then

                    Try
                        WorkOrderOpSerialNbRejectionsBindingSource.EndEdit()
                    Catch ex As Exception
                        MsgBox("Error in rejection entry", MsgBoxStyle.Information)
                        Return
                    End Try
                    If Me.DataSetPPC.WorkOrderOpSerialNbRejections.Rows.Count = 0 Then
                        MsgBox("Update the rejection details to save", MsgBoxStyle.Information)
                        txtSerialNb.Clear()
                        Return
                    End If

                    'Dim bindingSource As BindingSource = WorkOrderOpSerialNbRejectionsBindingSource

                    'Try
                    '    bindingSource.EndEdit()
                    '    bindingSource.MoveFirst()
                    'Catch ex As Exception
                    '    MsgBox("Error in rejection entry", MsgBoxStyle.Information)
                    '    Return
                    'End Try

                    'If bindingSource.Count = 0 Then
                    '    MsgBox("Update the rejection details to save", MsgBoxStyle.Information)
                    '    txtSerialNb.Clear()
                    '    Return
                    'End If

                    'For i = 0 To bindingSource.Count - 1
                    '    bindingSource.Position = i

                    '    'Me.WorkOrderOpSerialNbIDTextBox.Text = woOpSlNbId
                    '    'Me.RejectGroupNumberTextBox.Text = lastRejectGroupNb + 1
                    'Next

                    'mySig.UpdateRejectionDetailsForRejectionFlow()

                    'bindingSource.EndEdit()
#Region "PalletScanStageOutRejectionFlow"
                    Dim woOpSlNbIdAfterStageInrf As Long = mySig.GetRejectionFlowOpslnbId(txtSerialNb.Text, "MIN", SNbdata(4))
                    Dim PalletConfigOUTrf As New Dictionary(Of Integer, String)
                    PalletConfigOUTrf = mySig.getPalletConfigForAStageAfterStageIn(woOpSlNbIdAfterStageInrf)
                    If PalletConfigOUTrf.Count = 0 Then GoTo skippalletscanOutrff
RescanOutrff:
                    For Each order In PalletConfigOUTrf.Keys.OrderBy(Function(k) k)
                        Dim validQRCodes As String = PalletConfigOUTrf(order)
                        Dim scanSuccessful As Boolean = False
                        While Not scanSuccessful
                            Dim scanResult As String = InputBox($"Please scan QR code for order {order}", "Scan Required", "")
                            If String.IsNullOrEmpty(scanResult) Then
                                If MessageBox.Show("Do you want to cancel the scanning process?", "Cancel Scanning", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                    Return
                                Else
                                    Continue While
                                End If
                            End If
                            If validQRCodes.Equals(scanResult) Then
                                scanSuccessful = True
                            Else
                                MessageBox.Show($"Wrong\Blocked code for order {order}. Please try again or contact product engineer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                GoTo RescanOutrff
                            End If
                        End While
                    Next
skippalletscanOutrff:
#End Region
                    ' TblRejectionFlow.Stage carries the op-seq prefix ("390-FUNCTIONAL TEST"); OperationMasterList.BookingStage does not.
                    Dim bareStage2 As String = System.Text.RegularExpressions.Regex.Replace(tempStage2, "^\d+-", "")
                    Dim reworkOrDebug As String = If(mySig.GetStageGroupForStage(bareStage2) = "04-TEST", "ReInspection", "Rework")
                    Dim originalStagePart As String = wipstage.Substring(0, wipstage.IndexOf("[")).Replace(" (Rework)", "").Replace(" (ReInspection)", "").Trim()
                    Dim failStage As String = originalStagePart & "[" & tempStage2 & " (" & reworkOrDebug & ")]"

                    Dim rfErr As String = ""
                    If mySig.FailRejectionFlowToOriginalBooking(rejectionFlowId, txtSerialNb.Text, Me.DataSetPPC.WorkOrderOpSerialNbRejections, failStage, rfErr) Then
                        Me.DataSetPPC.WorkOrderOpSerialNbRejections.Clear()
                        addStatus("Saved - " & txtSerialNb.Text & " - " & cmbPassFail.Text & " at " & tempStage2 & "  (Next Stage: " & failStage & ")", False)
                    Else
                        addStatus("Fail not saved for " & txtSerialNb.Text & ": " & rfErr, True)
                        MsgBox("The fail could not be saved. Nothing was changed." & vbCrLf & vbCrLf & rfErr, MsgBoxStyle.Critical)
                    End If

                    txtSerialNb.Clear()
                    cmbPassFail.SelectedIndex = -1
                    Return
                End If

            End If

#End Region

            Dim currentStageGroup As String = ""
            Dim currentStage As String = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), txtSerialNb.Text, currentStageGroup)

            Dim exist As DataTable = New DataTable()
            exist = mySig.PassTestBoardDetails_Exist(Sn.ToString())

            Dim Serialnumberslist As New List(Of String)
            Serialnumberslist.Add(SNbdata(2))

            If exist.Rows.Count > 0 Then
                If Not exist.Rows(0)("SerialNo") = Sn.ToString Then
                    If currentStage <> cmbStage.Text Then
                        '        'If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                        '        'mySig.SetSerialNumberStatusToBlocked(txtSerialNb.Text, cmbStage.Text)

                        '        '    addStatus("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. serial number blocked. contact Quality Engineer.", True)
                        '        '    MsgBox("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. serial number blocked. contact Quality Engineer.", MsgBoxStyle.Exclamation)
                        '        'Elses
                        addStatus("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. Check if this is a duplicate serial number.", True)
                        MsgBox("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. Check if this is a duplicate serial number.", MsgBoxStyle.Exclamation)

                        If mySig.getProgramSpecifics("FrmStageOut", "stageduplicateSNVerification", SNbdata(4), SNbdata(5)) And SNbdata.Count > 0 Then
                            Dim Recipentlist As String() = mySig.GetSpecificReturnValue("FrmStageOut", "stageduplicateSNVerification", "none", SNbdata(5)).Split(";")
                            mailer.sendmailForSNVerification(cmbProducts.Text.Substring(cmbProducts.Text.IndexOf("--") + 2).Trim(), cmbWoNb.Text, txtSerialNb.Text, SNbdata(4), cmbStage.Text, Recipentlist)
                            ''mySig.AppendBlockedSerialNb(Serialnumberslist, SNbdata(6), "Duplicate Serial Number Found")
                        End If

                        ''End If

                        txtSerialNb.Text = ""
                        Exit Sub
                    End If
                End If
            Else
                If currentStage <> cmbStage.Text Then

                    '        'If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                    '        'mySig.SetSerialNumberStatusToBlocked(txtSerialNb.Text, cmbStage.Text)

                    '        '    addStatus("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. serial number blocked. contact Quality Engineer.", True)
                    '        '    MsgBox("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. serial number blocked. contact Quality Engineer.", MsgBoxStyle.Exclamation)
                    '        'Else

                    addStatus("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. Check if this is a duplicate serial number.", True)
                    MsgBox("Serial number " & txtSerialNb.Text & " belongs to stage '" & currentStage & "'. Check if this is a duplicate serial number.", MsgBoxStyle.Exclamation)


                    If mySig.getProgramSpecifics("FrmStageOut", "stageduplicateSNVerification", "none", SNbdata(5)) And SNbdata.Count > 0 Then
                        Dim Recipentlist As String() = mySig.GetSpecificReturnValue("FrmStageOut", "stageduplicateSNVerification", "none", SNbdata(5)).Split(";")
                        mailer.sendmailForSNVerification(cmbProducts.Text.Substring(cmbProducts.Text.IndexOf("--") + 2).Trim(), cmbWoNb.Text, txtSerialNb.Text, SNbdata(4), cmbStage.Text, Recipentlist)
                        mySig.AppendBlockedSerialNb(Serialnumberslist, SNbdata(6), "Duplicate Serial Number Found")
                    End If

                    ''End If

                    txtSerialNb.Text = ""
                    Exit Sub
                End If
            End If

            'Block scanning if stage booking is done in less than the minimum operation timing specified in the operation activity
            'table. This is implemented to block clearing all the operation together at the same time. - 03/07/2017

            If currentUserDbRoles.Contains("Sig_Supervisor") Then
                'blocking will not be done for users those who belong to supervisor role
            Else
                Dim selectedStageList As New List(Of String)
                selectedStageList = Split(cmbStage.Text, "-").ToList
                Dim selectedOpSeqNb As String = selectedStageList(0)
                Dim currentwipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)

                Dim checkstagebooking As Boolean = True

                If currentwipstage.Contains("[") Then
                    Dim stage = currentwipstage.Substring(0, currentwipstage.IndexOf("[")).Trim()
                    stage = stage.Split("-")(1)
                    Dim lockedhours = mySig.getlockedHours(productId_d, stage)
                    If lockedhours = 0 Then
                        checkstagebooking = False
                    End If

                End If
                If checkstagebooking Then
                    If mySig.isStageBookingAllowed(txtSerialNb.Text, CLng(Me.cmbProducts.SelectedValue), CLng(selectedOpSeqNb)) = False Then
                        addStatus("Stage booking not allowed for serial number " & txtSerialNb.Text & " because stage out is being done in less than the minimum operation timing specified for this operation", True)
                        txtSerialNb.Text = ""
                        Exit Sub
                    End If
                    If mySig.isStageBookingAllowedMaxTime(txtSerialNb.Text, CLng(Me.cmbProducts.SelectedValue), CLng(selectedOpSeqNb)) = False Then
                        Dim datalockrelease As DataTable
                        datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
                        If datalockrelease.Rows.Count = 0 And Not cmbProducts.Text.Contains("LM1") Then
                            addStatus("Stage booking not allowed for serial number " & txtSerialNb.Text & " because stage out is being done in more than the maximum operation timing specified for this operation", True)
                            txtSerialNb.Text = ""
                            Exit Sub
                        End If
                    End If
                End If

            End If


            If TextBoxTopSerialNumber.Visible = True And TextBoxBotSerialNumber.Visible = True Then
                If TextBoxTopSerialNumber.Text.Trim.Length = 0 Or TextBoxBotSerialNumber.Text.Trim.Length = 0 Then
                    MsgBox("Please scan Top and Bottom serial numbers")
                    Return
                End If

                If Not TextBoxTopSerialNumber.Text = TextBoxBotSerialNumber.Text Then
                    ClearTopBotSerialNumbers()
                    TextBoxTopSerialNumber.Focus()
                    MsgBox("Top and Bottom serial numbers are not matching")
                    Return
                End If
            End If


            If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                If TextBoxPartNumber.Text.Trim.Length = 0 Then
                    MsgBox("Please scan part number")
                    TextBoxPartNumber.Focus()
                    Return
                End If
            End If


#Region "Solder Wire Control (ROHS)"
            ' If cmbProducts.Text.Contains("ABB Stonehouse") Then
            'If cmbStage.Text.Contains("MANUAL SOLDERING") Or cmbStage.Text.Contains("TOUCH UP") Then

            '    If String.IsNullOrEmpty(firstScanedSerailNumber) Then
            '        firstScanedSerailNumber = txtSerialNb.Text
            '        'isFirstScan = False
            '        For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
            '            If dataGridViewRow.Cells(1).Value = "Solder wire Part No." Then
            '                dataGridViewRow.Cells(2).Value = String.Empty
            '            End If
            '        Next
            '    Else
            '        If Not firstScanedSerailNumber = txtSerialNb.Text Then
            '            addStatus("Current Serail number not matched with the In Serail Number", False)
            '            txtSerialNb.Clear()
            '            Return
            '        End If
            '    End If
            'End If
            'End If
#End Region

            ShowCTQs()

            ShowReworkHistory()

#Region "Rafeal FQA date code validation"
            Dim flag As Integer = 0
            If cmbProducts.Text.Contains("R01-Rafael") Then

                If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") AndAlso Not IsRafaelFviShelfLifeDisabled() Then

                    If String.IsNullOrEmpty(firstScanedSerailNumber) Then

                        Try
                            firstScanedSerailNumber = txtSerialNb.Text
                            'isFirstScan = False

                            'IsRafealSpecificControlsVisible(True)

                            AllPartNumberDateCodesValidated = ValidationStatus.Success
                            Dim ProductName As DataTable = New DataTable()
                            For Each dataRow As DataRow In mySig.GetSerialNumberComponentDateCodes(txtSerialNb.Text).Rows
                                Dim partNumber = String.Empty

                                If dataRow(1) = "GENMIDM00629" Then
                                    partNumber = dataRow(1)
                                Else
                                    partNumber = String.Format("R01{0}", dataRow(1))
                                End If


                                If Not dataRow(7).ToUpper = "CAPD" Then 'Shelf life not applicable for customer approved products (concession note no. ) - 30/05/2017
                                    'Dim partNb As String = partNumber 'part number

                                    Dim shelfLifeDays As Double = myBaan.getShelfLifeDays(partNumber)

                                    If Not shelfLifeDays = -999 Then
                                        shelfLifeDays = shelfLifeDays - 30
                                    End If

                                    'Logger.WriteEntry("Shelf life days for part number '" & partNb & "': " & shelfLifeDays)
                                    If shelfLifeDays = -999 Then
                                        'Logger.WriteEntry("Shelf life data not found in BAAN for part number '" & partNb & "'")
                                        'MsgBox("Shelf life data not found in BAAN for part number '" & partNb & "'", MsgBoxStyle.Information)
                                        addStatus(String.Format("Shelf life data not found in BAAN for part number {0}", partNumber), False)
                                        flag = 1
                                        AllPartNumberDateCodesValidated = ValidationStatus.Failed

                                    Else
                                        If shelfLifeDays = -888 Then
                                            'Logger.WriteEntry("Shelf life defined in BAAN as 'Not Applicable' for part number '" & partNb & "'")
                                            'MsgBox("Shelf life defined in BAAN as 'Not Applicable' for part number '" & partNb & "'", MsgBoxStyle.Information)
                                            addStatus(String.Format("Shelf life defined in BAAN as 'Not Applicable' for part number {0}", partNumber), False)
                                            flag = 1
                                            AllPartNumberDateCodesValidated = ValidationStatus.Failed

                                        Else 'shelf life applicable
                                            Dim mfrDc As String = dataRow(7) 'date code
                                            Dim Lot As String = dataRow(4)


                                            Dim LotExpirey As DataTable
                                            LotExpirey = myBaan.GetLotExpirey(partNumber, Lot)
                                            Dim shelfLifeExpiryDate As Date = Now
                                            If LotExpirey.Rows.Count > 0 Then
                                                shelfLifeExpiryDate = LotExpirey.Rows(0)("LotDate")
                                                If shelfLifeExpiryDate = "1970-01-01 00:00:00.000" Then
                                                    'MsgBox("The scanned LOT: " & Lot & " Expirey Date is not available for this part in LN")
                                                    addStatus(String.Format("LOT Expirey Date is not available fot part number {0} ({1})", partNumber, Lot), False)
                                                    flag = 1
                                                    AllPartNumberDateCodesValidated = ValidationStatus.Failed
                                                Else
                                                    If Now > shelfLifeExpiryDate Then
                                                        Logger.WriteEntry("Part Number: " & partNumber & "| LOT: " & Lot & " | EXpirey Date :" & shelfLifeExpiryDate & "")
                                                        flag = 2
                                                        GoTo ABC
                                                        'MsgBox("The scanned LOT: " & Lot & " is Expired for this part", MsgBoxStyle.Information)
                                                        addStatus(String.Format("LOT expired for part number {0} ({1})", partNumber, Lot), False)

                                                        AllPartNumberDateCodesValidated = ValidationStatus.Failed
                                                    End If
                                                End If
                                            Else
                                                'MsgBox("The scanned LOT: " & Lot & " number is not available in LN", MsgBoxStyle.Information)
                                                addStatus(String.Format("LOT is not available fot part number {0} ({1})", partNumber, Lot), False)
                                                Logger.WriteEntry("The scanned LOT:" & Lot & " number is not available for this part in LN ")

                                                flag = 1
                                                AllPartNumberDateCodesValidated = ValidationStatus.Failed
                                            End If
ABC:
                                            If flag = 2 Then
                                                Dim extendedExpiryDate As Date = mySig.getShelfLifeConcessionExpiryDate(partNumber, mfrDc)
                                                If extendedExpiryDate = Nothing Then
                                                    flag = 1
                                                    GoTo ED
                                                    'Logger.WriteEntry("Extended expiry date not defined in Sigma for this part. Shelf life expired")
                                                    'MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                                    addStatus(String.Format("Shelf life expired for part number {0} ({1})", partNumber, mfrDc), False)
                                                    AllPartNumberDateCodesValidated = ValidationStatus.Failed

                                                Else
                                                    'Logger.WriteEntry("Extended expiry date in Sigma:  " & Format(extendedExpiryDate, "dd-MMM-yyyy"))
                                                    If Now > extendedExpiryDate Then
                                                        'Logger.WriteEntry("Extended shelf life expired for this part")
                                                        flag = 1
                                                        GoTo ED
                                                        addStatus(String.Format("Shelf life expired for part number {0} ({1})", partNumber, mfrDc), False)
                                                        'MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)

                                                        AllPartNumberDateCodesValidated = ValidationStatus.Failed
                                                    End If
                                                End If
ED:

                                                Dim ExtendedDate As DataTable = New DataTable()
                                                ProductName = mySig.getPrdNameAndWoIdForASerialNb(SerialNb.ToString())
                                                ExtendedDate = mySig.eSig_ExtendedExpiryDateValidation(partNumber, ProductName.Rows(0)("ProductCode").Trim().ToString(), dataRow(7))
                                                If ExtendedDate.Rows.Count > 0 Then
                                                    For Each Erow In ExtendedDate.Rows
                                                        If Not Erow("ConcessionExpiryDate") >= Now Then
                                                            Logger.WriteEntry("Extended shelf life expired for this part")
                                                            addStatus(String.Format("Shelf life expired for part number {0} ({1})", partNumber, mfrDc), False)
                                                        End If
                                                    Next
                                                Else
                                                    Logger.WriteEntry("Extended shelf life expired for this part")
                                                    addStatus(String.Format("Shelf life expired for part number {0} ({1})", partNumber, mfrDc), False)

                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            Next
                            If flag = 1 Then
                                Dim failedSerial As String = txtSerialNb.Text
                                ' Release the failed serial, as the Catch below does. Without this the form stayed
                                ' locked to it and every other board got "not matched with the In Serial Number".
                                firstScanedSerailNumber = String.Empty
                                isFirstScan = True
                                AllPartNumberDateCodesValidated = ValidationStatus.NotChecked
                                txtSerialNb.Clear()
                                OfferShelfLifeReport("Shelf life check failed for serial number " & failedSerial & ". The part numbers are listed in the status list.")
                                Exit Sub
                            End If
                            'End of Rafeal Date Codes validation
                        Catch ex As Exception
                            MsgBox("Error Occured In Date Code Validation")
                            firstScanedSerailNumber = String.Empty
                            isFirstScan = True
                            AllPartNumberDateCodesValidated = ValidationStatus.NotChecked
                            'DataGridViewReworkHistory.DataSource = Nothing
                            Return
                        End Try
                    Else
                        If Not firstScanedSerailNumber = txtSerialNb.Text Then
                            addStatus("Current Serail number not matched with the In Serail Number", False)
                            txtSerialNb.Clear()
                            Return
                        End If

                        If TextBoxPartNumber.Text.Trim.Length = 0 Then
                            TextBoxRevNo.Clear()
                            TextBoxPartNumber.Focus()
                            Return
                        End If

                        If TextBoxRevNo.Text.Trim.Length = 0 Then
                            TextBoxRevNo.Focus()
                            Return
                        End If
                    End If
                End If

                'Else
                '    IsRafealSpecificControlsVisible(False)
            End If
#End Region

#Region "Stage In"

            If mySig.getStageInRequired(productId_d, bookingStage) = "True" Then
                'And (cmbWoNb.Text.Contains("EPB237134-01") Or cmbProducts.Text.Contains("S09N734695") Or cmbProducts.Text.Contains("T08955682249003") Or cmbProducts.Text.Contains("PP1142585C") Or cmbProducts.Text.Contains("A161KHW000628R0102") Or cmbProducts.Text.Contains("A132REA017070A0001") Or cmbProducts.Text.Contains("A132REA022893A0001") Or cmbProducts.Text.Contains("DN11202-036") Or cmbProducts.Text.Contains("T09DM562VER004") Or cmbProducts.Text.Contains("T09DJ988VER008") Or cmbProducts.Text.Contains("T09DL047VER008") Or cmbProducts.Text.Contains("DN1CE-0109") Or cmbProducts.Text.Contains("DN110278649") Or cmbProducts.Text.Contains("DN1CE-0078") Or cmbProducts.Text.Contains("DN110437346")) 
                'Then

                Dim woOpSlNbIdStageIn As Long = mySig.getWoOpSerialNbIdForASerialNb(CLng(cmbStage.SelectedValue), txtSerialNb.Text)
                '  Dim woOpSlNbIdStageIn_Temp As Long = mySig.getWoOpSerialNbIdForASerialNb_Temp(CLng(cmbStage.SelectedValue), txtSerialNb.Text)


                'If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) And (wipstage.Contains("MACHINE D1 WATER CLEANING 1") Or wipstage.Contains("MACHINE D1 WATER CLEANING 2") Or wipstage.Contains("MACHINE D1 WATER CLEANING 3")) Then

                '    If mySig.IsCleaningSerialNumberLinked(txtSerialNb.Text, SNbdata(4)) = 0 Then
                '        MessageBox.Show("Scanned Serial Number " & txtSerialNb.Text & " is not linked Kindly check")
                '        Exit Sub
                '    End If
                'End If

                'If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) And Not cmbStage.Text.ToUpper().Contains("STAGE IN") Then
                '    Dim InDatetime1 As DateTime = mySig.GetInDateTimeForwoOpSlNbIdStageIn(woOpSlNbIdStageIn)

                '    Dim currentDateTime As DateTime = DateTime.Now

                '    Dim DiffereneceInMinutes As Double = (currentDateTime - InDatetime1).TotalMinutes

                '    DiffereneceInMinutes = Math.Round(DiffereneceInMinutes, 1)

                '    If DiffereneceInMinutes < 10 Then
                '        MessageBox.Show("Stage out for SerialNumber" & SerialNb & " is allowed after " & 10 - DiffereneceInMinutes & "Mins")
                '        txtSerialNb.Text = ""
                '        Exit Sub
                '    End If
                'End If
#Region "PalletScanStageIn"
                Dim operationID As Integer = mySig.getoperationIdForAOperation(cmbProducts.SelectedValue, cmbStage.Text)
                Dim PalletConfig As New Dictionary(Of Integer, List(Of String))
                PalletConfig = mySig.getPalletConfigForAStage(operationID)
                If PalletConfig.Count = 0 Or woOpSlNbIdStageIn > 0 Then GoTo skippalletscan
                Dim scannedQRCodes As New Dictionary(Of Integer, String)
Rescan:
                For Each order In PalletConfig.Keys.OrderBy(Function(k) k)
                    Dim validQRCodes As List(Of String) = PalletConfig(order)
                    Dim scanSuccessful As Boolean = False
                    While Not scanSuccessful
                        Dim scanResult As String = InputBox($"Please scan QR code for order {order}", "Scan Required", "")
                        If String.IsNullOrEmpty(scanResult) Then
                            If MessageBox.Show("Do you want to cancel the scanning process?", "Cancel Scanning", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                Return
                            Else
                                Continue While
                            End If
                        End If
                        If validQRCodes.Contains(scanResult) Then
                            scannedQRCodes.Add(order, scanResult)
                            scanSuccessful = True
                        Else
                            MessageBox.Show($"Wrong\Blocked code for order {order}. Please try again or contact product engineer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            scannedQRCodes.Clear()
                            GoTo Rescan
                        End If
                    End While
                Next
skippalletscan:
#End Region
                If woOpSlNbIdStageIn = -1 Then
                    If btnWoStageOut.Visible Then
                        Return
                    End If

                    cmbPassFail.SelectedIndex = -1

                    If ButtonWorkOrderStageIn.Visible Then
                        'mySig.appendWoOpSerialNbStageIn_Temp(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text)
                        mySig.appendWoOpSerialNbStageIn(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text)
                        addStatus(String.Format("Stage In done for the serial number {0}", txtSerialNb.Text), False)
                        txtSerialNb.Clear()
                        isFirstScan = False
                        Return
                    End If

                    Dim Lockoutdatetime As DateTime = mySig.getLockedOutdateTime(productId_d, SerialNb, bookingStage)
                    Dim lockhour = mySig.getlockedHours(productId_d, bookingStage)
                    Dim diffhours = DateDiff(DateInterval.Hour, Lockoutdatetime, Now)

                    If Lockoutdatetime <> DateTime.MinValue Then

                        If DateDiff(DateInterval.Hour, Lockoutdatetime, Now) >= lockhour Then
                            Dim lockrelease As DataTable
                            lockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
                            If lockrelease.Rows.Count = 0 Then
                                addStatus("Stage IN not allowed for serial number " & txtSerialNb.Text & " because stage In is being done in more than the maximum operation timing specified for this operation", True)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        End If
                    End If

                    If MessageBox.Show("Do you want to do the STAGE IN.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then


                        'This Control ensure to link cleaning serailnumberd before stage in 
                        'If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) And (wipstage.Contains("MACHINE D1 WATER CLEANING 1") Or wipstage.Contains("MACHINE D1 WATER CLEANING 2") Or wipstage.Contains("MACHINE D1 WATER CLEANING 3")) Then

                        '    If mySig.IsCleaningSerialNumberLinked(txtSerialNb.Text, SNbdata(4)) = 0 Then
                        '        MessageBox.Show("Scanned Serial Number " & txtSerialNb.Text & " is not linked Kindly check")
                        '        Exit Sub
                        '    End If
                        'End If

                        '  mySig.appendWoOpSerialNbStageIn_Temp(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text)
                        woOpSlNbIdStageIn = mySig.appendWoOpSerialNbStageIn(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text)

                        If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("X-RAY") Then
                            If Environment.MachineName.ToLower() = "cendtp375" Then
                                CreateFolderWithProdcutDetails(Machines.XRay)
                            End If
                        End If

                        If scannedQRCodes IsNot Nothing Then
                            For Each pallets In scannedQRCodes
                                mySig.appendProcessParameters(woOpSlNbIdStageIn, "PalletQR" & pallets.Key, pallets.Value)
                            Next
                        End If

                        mySig.UpdateCycleCountForAPallet(operationID)
                        addStatus(String.Format("Stage In done for the serial number {0}", txtSerialNb.Text), False)


                        If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                            TextBoxPartNumber.Clear()
                        End If
                        txtSerialNb.Clear()
                        isFirstScan = False

                        If cmbStage.Text.Contains("MANUAL SOLDERING") Then ' Or cmbStage.Text.Contains("TOUCH UP")


                            If Not ((cmbProducts.Text.ToUpper().Contains("PP1") And cmbStage.Text.Contains("MANUAL SOLDERING")) Or (cmbProducts.Text.ToUpper().Contains("G10111M3268") And cmbStage.Text.Contains("MANUAL SOLDERING"))) Then
                                For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                                    'If dataGridViewRow.Cells(1).Value = "Solder wire Part No." Then
                                    dataGridViewRow.Cells(2).Value = String.Empty
                                    'End If
                                Next
                            End If

                        End If

                        Return

                    End If

                    isFirstScan = True
                    firstScanedSerailNumber = String.Empty
                    addStatus(String.Format("Stage In not done for the serial number {0}", txtSerialNb.Text), False)
                    If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                        TextBoxPartNumber.Clear()
                    End If
                    txtSerialNb.Clear()
                    Return

                ElseIf woOpSlNbIdStageIn <> -1 Then
                    If ButtonWorkOrderStageIn.Visible Then
                        addStatus(String.Format("Stage In is already done for this serial number {0}", txtSerialNb.Text), False)
                        txtSerialNb.Clear()
                        Return
                    End If

                    Dim outDateTime = mySig.GetOutDateTimeForwoOpSlNbIdStageIn(woOpSlNbIdStageIn).ToString()
                    ' Dim OutdateTime_Temp = mySig.GetOutDateTimeForwoOpSlNbIdStageIn_Temp(woOpSlNbIdStageIn_Temp).ToString()

                    ' If cmbProducts.Text.Contains("ABB Stonehouse") Then
                    'If cmbStage.Text.Contains("MANUAL SOLDERING") Or cmbStage.Text.Contains("TOUCH UP") Then
                    '    If isFirstScan Then
                    '        addStatus(String.Format("Stage In is already done for this serial number {0}", txtSerialNb.Text), False)
                    '        isFirstScan = False
                    '        txtSerialNb.Clear()
                    '        Return
                    '    End If
                    'End If
                    ' End If


                    If (cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("FINAL VISUAL INSPECTION")) Then
                        If isFirstScan Then
                            addStatus(String.Format("Stage In is already done for this serial number {0}", txtSerialNb.Text), False)
                            isFirstScan = False
                            txtSerialNb.Clear()
                            Return
                        End If
                    End If

                    If Not outDateTime = String.Empty Then
                        Dim outDateTimetemp As DateTime = DateTime.Parse(outDateTime)
                        '  Dim outdateTimeTemps As DateTime = DateTime.Parse(OutdateTime_Temp)
                        Dim inDateTime = mySig.GetInDateTimeForwoOpSlNbIdStageIn(woOpSlNbIdStageIn).ToString()
                        '  Dim IndateTime_Temp = mySig.GetInDateTimeForwoOpSlNbIdStageIn_Temp(woOpSlNbIdStageIn_Temp).ToString()

                        Dim inDateTimeTemp As DateTime
                        Dim IndatetimeTemps As DateTime

                        If Not inDateTime = String.Empty Then
                            inDateTimeTemp = DateTime.Parse(inDateTime)
                            ' IndatetimeTemps = DateTime.Parse(IndateTime_Temp)
                        End If

                        If outDateTimetemp > inDateTimeTemp Then
                            cmbPassFail.SelectedIndex = -1
                            If MessageBox.Show(String.Format("This Borad is coming from Rework{0}Do you want to do the STAGE IN.?", vbLf), "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                'display rework
                                mySig.changeWoOpSerialNbStatusStageIn(woOpSlNbIdStageIn) 'update the In Time
                                'mySig.changeWoOpSerialNbStatusStageIn_Temp(woOpSlNbIdStageIn_Temp)
                                addStatus(String.Format("Stage In done for the serial number {0}", txtSerialNb.Text), False)
                                If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                                    TextBoxPartNumber.Clear()
                                End If
                                txtSerialNb.Clear()
                                Return
                            End If
                            addStatus(String.Format("Stage In not done for the serial number {0}", txtSerialNb.Text), False)
                            If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                                TextBoxPartNumber.Clear()
                            End If
                            txtSerialNb.Clear()
                            Return
                        End If
                    End If
                End If
                ' End of stage in new implement
                '            ElseIf Not (cmbStage.Text.Contains("STAGE IN") Or cmbStage.Text.Contains("PACK") Or cmbStage.Text.Contains("COMPONENT ASSEMBLY AND SOLDERING") Or
                '            cmbStage.Text.Contains("PCB BAKING IN") Or cmbStage.Text.Contains("PCB BAKING OUT") Or cmbStage.Text.Contains("SOURCE INSPECTION") Or
                '            cmbStage.Text.Contains("MANUAL PLACEMENT TOP") Or cmbStage.Text.Contains("MANUAL PLACEMENT BOTTOM") Or cmbStage.Text.Contains("PCBA TRACKING LABEL PLACEMENT") Or (cmbStage.Text.Contains("HAND LOADING") And cmbProducts.Text.ToUpper().Contains("S09")) Or (cmbStage.Text.Contains("WAVE SOLDERING") And cmbProducts.Text.ToUpper().Contains("S09")) Or (cmbStage.Text.Contains("STAGE IN") And cmbProducts.Text.ToUpper().Contains("S09")) Or (cmbStage.Text.Contains("PRI TOP") And cmbProducts.Text.ToUpper().Contains("S09")) Or (cmbStage.Text.Contains("PRI BOT") And cmbProducts.Text.ToUpper().Contains("S09")) Or (cmbStage.Text.Contains("WAVE INSPECTION") And cmbProducts.Text.ToUpper().Contains("S09")) Or (cmbStage.Text.Contains("MANUAL CLEANING") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("SHIELD SOLDERING-TOP") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("SHIELD SOLDERING-BOT") And cmbProducts.Text.Contains("HL9A1001-10175_04")) Or (cmbStage.Text.Contains("X-RAY PTH") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("DEPANELING") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("MECHANICAL ASSEMBLY") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("GLUING") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("GLUE CURING") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("POST LOAD INSPECTION") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("MASKING") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("UV LIGHT INSPECTION") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("CUSTOMER LABEL PLACEMENT") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("FINAL VISUAL INSPECTION") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("FINAL VISUAL INSPECTION") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("SAMPLE INSPECTION") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("SOURCE INSPECTION") And cmbProducts.Text.Contains("HL9")) Or (cmbStage.Text.Contains("PACK") And cmbProducts.Text.Contains("HL9")) Or cmbWoNb.Text.Contains("EPB237134-01") Or cmbProducts.Text.Contains("S09N734695") Or cmbProducts.Text.Contains("T08955682249003") Or cmbProducts.Text.Contains("PP1142585C") Or cmbProducts.Text.Contains("A161KHW000628R0102") Or cmbProducts.Text.Contains("A132REA017070A0001") Or cmbProducts.Text.Contains("A132REA022893A0001") Or cmbProducts.Text.Contains("DN11202-036") Or cmbProducts.Text.Contains("T09DM562VER004") Or cmbProducts.Text.Contains("T09DJ988VER008") Or cmbProducts.Text.Contains("T09DL047VER008") Or cmbProducts.Text.Contains("DN1CE-0109") Or cmbProducts.Text.Contains("DN110278649") Or cmbProducts.Text.Contains("DN1CE-0078") Or cmbProducts.Text.Contains("DN110437346")) Then '

                '                Dim woOpSlNbIdStageIn As Long = mySig.getWoOpSerialNbIdForASerialNb(CLng(cmbStage.SelectedValue), txtSerialNb.Text)

                '                If woOpSlNbIdStageIn = -1 Then


                '                    If btnWoStageOut.Visible Then
                '                        Return
                '                    End If

                '                    cmbPassFail.SelectedIndex = -1

                '                    If ButtonWorkOrderStageIn.Visible Then

                '                        mySig.appendWoOpSerialNbStageIn(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text)
                '                        addStatus(String.Format("Stage In done for the serial number {0}", txtSerialNb.Text), False)
                '                        txtSerialNb.Clear()
                '                        isFirstScan = False
                '                        Return
                '                    End If


                '#Region "PRI Re-flow control"

                '                    'If cmbStage.Text.Contains("PRI TOP") Or cmbStage.Text.Contains("PRI BOT") Then
                '                    '    Dim Product_Name As DataTable = New DataTable()
                '                    '    Dim side = String.Empty
                '                    '    Dim GetWOtoCheck As DataTable = New DataTable
                '                    '    Dim WOQty = mySig.getWOQty(cmbWoNb.SelectedValue)
                '                    '    Dim SerialNoWIP As DataTable = New DataTable

                '                    '    SerialNoWIP = mySig.GetWOSerialNoandWIP(cmbWoNb.SelectedValue)

                '                    '    If cmbStage.Text.Contains("PRI TOP") Then
                '                    '        GetWOtoCheck = mySig.GetWOtoCheck(cmbWoNb.SelectedValue, "PRI TOP")
                '                    '        side = "TOP"
                '                    '    End If
                '                    '    If cmbStage.Text.Contains("PRI BOT") Then
                '                    '        GetWOtoCheck = mySig.GetWOtoCheck(cmbWoNb.SelectedValue, "PRI BOT")
                '                    '        side = "BOT"
                '                    '    End If

                '                    '    Product_Name = mySig.getPrdNameAndWoIdForASerialNb(txtSerialNb.Text)

                '                    '    Dim reflowvalue As DataTable = New DataTable()
                '                    '    reflowvalue = mySig.getreflowvalues(Product_Name.Rows(0)("ProductCode"), side)

                '                    '    Dim IsPrev As DataTable = New DataTable
                '                    '    IsPrev = mySig.IsPrevDone(cmbWoNb.SelectedValue, side)

                '                    '    Dim status As Integer
                '                    '    status = mySig.GetBlockStatus(cmbWoNb.SelectedValue, side)

                '                    '    If (GetWOtoCheck.Rows.Count = 0) Or (GetWOtoCheck.Rows.Count = WOQty - 1) Then     'check first and last board of the workorder
                '                    '        If reflowvalue.Rows.Count > 0 Then

                '                    '            If status = -1 Then              'check if any board has staged in for PRI
                '                    '                For Each row In reflowvalue.Rows
                '                    '                    mySig.insertintoreflowlimit(cmbWoNb.SelectedValue, Product_Name.Rows(0)("ProductCode"), side, row("TCLocation"), row("TAL_LCL"), row("TAL_UCL"), row("Peak_LCL"), row("Peak_UCL"))
                '                    '                Next

                '                    '                FrmStageOutReflowControlLimit.workorderID = cmbWoNb.SelectedValue
                '                    '                FrmStageOutReflowControlLimit.side = side 'cmbStage.Text
                '                    '                FrmStageOutReflowControlLimit.ShowDialog()
                '                    '            End If

                '                    '            If status = 0 Then                             'check last board of the workorder
                '                    '                FrmStageOutReflowControlLimit.workorderID = cmbWoNb.SelectedValue
                '                    '                FrmStageOutReflowControlLimit.side = side 'cmbStage.Text
                '                    '                FrmStageOutReflowControlLimit.ShowDialog()
                '                    '            End If

                '                    '            status = mySig.GetBlockStatus(cmbWoNb.SelectedValue, side)

                '                    '            If status = 0 Then

                '                    '            Else
                '                    '                mySig.BlockallSerialnoofWorkorder(SerialNoWIP)
                '                    '                addStatus("Work-order blocked, Actual values doesn't fall within the TAL or Peak limit. Please contact Quality.", True)
                '                    '                Exit Sub
                '                    '            End If
                '                    '        End If
                '                    '    End If
                '                    'End If


                '#End Region


                '                    If MessageBox.Show("Do you want to do the STAGE IN.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                '                        mySig.appendWoOpSerialNbStageIn(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text)

                '                        If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("X-RAY") Then
                '                            If Environment.MachineName.ToLower() = "cendtp375" Then
                '                                CreateFolderWithProdcutDetails(Machines.XRay)
                '                            End If
                '                        End If

                '                        addStatus(String.Format("Stage In done for the serial number {0}", txtSerialNb.Text), False)

                '                        If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                '                            TextBoxPartNumber.Clear()
                '                        End If
                '                        txtSerialNb.Clear()
                '                        isFirstScan = False

                '                        If cmbStage.Text.Contains("MANUAL SOLDERING") Then ' Or cmbStage.Text.Contains("TOUCH UP")


                '                            If Not ((cmbProducts.Text.ToUpper().Contains("PP1") And cmbStage.Text.Contains("MANUAL SOLDERING")) Or (cmbProducts.Text.ToUpper().Contains("G10111M3268") And cmbStage.Text.Contains("MANUAL SOLDERING"))) Then
                '                                For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                '                                    'If dataGridViewRow.Cells(1).Value = "Solder wire Part No." Then
                '                                    dataGridViewRow.Cells(2).Value = String.Empty
                '                                    'End If
                '                                Next
                '                            End If

                '                        End If

                '                        Return

                '                    End If

                '                    isFirstScan = True
                '                    firstScanedSerailNumber = String.Empty
                '                    addStatus(String.Format("Stage In not done for the serial number {0}", txtSerialNb.Text), False)
                '                    If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                '                        TextBoxPartNumber.Clear()
                '                    End If
                '                    txtSerialNb.Clear()
                '                    Return

                '                ElseIf woOpSlNbIdStageIn <> -1 Then
                '                    If ButtonWorkOrderStageIn.Visible Then
                '                        addStatus(String.Format("Stage In is already done for this serial number {0}", txtSerialNb.Text), False)
                '                        txtSerialNb.Clear()
                '                        Return
                '                    End If

                '                    Dim outDateTime = mySig.GetOutDateTimeForwoOpSlNbIdStageIn(woOpSlNbIdStageIn).ToString()


                '                    ' If cmbProducts.Text.Contains("ABB Stonehouse") Then
                '                    'If cmbStage.Text.Contains("MANUAL SOLDERING") Or cmbStage.Text.Contains("TOUCH UP") Then
                '                    '    If isFirstScan Then
                '                    '        addStatus(String.Format("Stage In is already done for this serial number {0}", txtSerialNb.Text), False)
                '                    '        isFirstScan = False
                '                    '        txtSerialNb.Clear()
                '                    '        Return
                '                    '    End If
                '                    'End If
                '                    ' End If


                '                    If (cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("FINAL VISUAL INSPECTION")) Then
                '                        If isFirstScan Then
                '                            addStatus(String.Format("Stage In is already done for this serial number {0}", txtSerialNb.Text), False)
                '                            isFirstScan = False
                '                            txtSerialNb.Clear()
                '                            Return
                '                        End If
                '                    End If

                '                    If Not outDateTime = String.Empty Then
                '                        Dim outDateTimetemp As DateTime = DateTime.Parse(outDateTime)

                '                        Dim inDateTime = mySig.GetInDateTimeForwoOpSlNbIdStageIn(woOpSlNbIdStageIn).ToString()

                '                        Dim inDateTimeTemp As DateTime

                '                        If Not inDateTime = String.Empty Then
                '                            inDateTimeTemp = DateTime.Parse(inDateTime)
                '                        End If

                '                        If outDateTimetemp > inDateTimeTemp Then
                '                            cmbPassFail.SelectedIndex = -1
                '                            If MessageBox.Show(String.Format("This Borad is coming from Rework{0}Do you want to do the STAGE IN.?", vbLf), "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                '                                'display rework
                '                                mySig.changeWoOpSerialNbStatusStageIn(woOpSlNbIdStageIn) 'update the In Time
                '                                addStatus(String.Format("Stage In done for the serial number {0}", txtSerialNb.Text), False)
                '                                If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                '                                    TextBoxPartNumber.Clear()
                '                                End If
                '                                txtSerialNb.Clear()
                '                                Return
                '                            End If
                '                            addStatus(String.Format("Stage In not done for the serial number {0}", txtSerialNb.Text), False)
                '                            If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                '                                TextBoxPartNumber.Clear()
                '                            End If
                '                            txtSerialNb.Clear()
                '                            Return
                '                        End If
                '                    End If
                '                End If
            End If
#End Region




            'If cmbStage.Text.Contains("ETL TOF FUNCTIONAL TEST") Then

            '    Dim ID As Long = mySig.getWoOpSerialNbIdForASerialNb(CLng(cmbStage.SelectedValue), txtSerialNb.Text)

            '    Dim inDateTimeTemp As DateTime

            '    Dim inDateTime = mySig.GetInDateTimeForwoOpSlNbIdStageIn(ID).ToString()

            '    If Not inDateTime = String.Empty Then
            '        inDateTimeTemp = DateTime.Parse(inDateTime)
            '    End If

            '    Dim IntervalMinutes As Double = (Now.Subtract(inDateTimeTemp).TotalMinutes)

            '    If (IntervalMinutes < 120) Then

            '        MsgBox("The Serial Number " & txtSerialNb.Text & " - Test time not completed , ensure all test steps completed before stage out")

            '        txtSerialNb.Clear()
            '        Exit Sub
            '    End If


            '    If (IntervalMinutes > 210) Then

            '        MsgBox("The Serial Number " & txtSerialNb.Text & " - Test time exceeded, serial number blocked check with Quality to unblock")

            '        txtSerialNb.Clear()
            '        Exit Sub
            '    End If


            'End If




            'Validate panel number scanning
            If txtPanelNb.Visible = True Then
                If txtPanelNb.TextLength = 0 Then
                    addStatus("Scan the panel number to link to this serial number", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                Else
                    'get the count of serial numbers linked to this panel number
                    txtPanelNb.Text = UCase(txtPanelNb.Text)
                    Dim panelNb As Long = CLng(txtPanelNb.Text.Replace("-T", "").Replace("-B", ""))
                    If Not panelNumbersForCurrentWorkOrder.Contains(panelNb) Then 'check if the panel number belongs to selected work order
                        addStatus("Panel no. " & txtPanelNb.Text & " does not belong to selected work order", True)
                        txtSerialNb.Text = ""
                        txtPanelNb.Text = ""
                        Exit Sub
                    End If
                    If mySig.getNbSerialNbsLinkedToPanelNb(panelNb) >= nbBoardsPerPanel Then
                        addStatus("No more serial numbers can be linked to this panel number", True)
                        txtSerialNb.Text = ""
                        Exit Sub
                    End If
                End If
            End If


            'If SNbdata(4) = "STAGE IN" Then
            '    Dim traceabilitycount = mySig.gettraceabilitydataforWONb(cmbWoNb.Text).Rows.Count()

            '    If traceabilitycount > 0 Then

            '        Dim stencilsqueegeecount = mySig.isstencilorsqueegeavailable(cmbWoNb.Text)

            '        If traceabilitycount = 1 Then
            '            If stencilsqueegeecount <> 2 Then
            '                MessageBox.Show("Stencil Or Squeege Tooling Code is Missing For WorkorderNumber " & cmbWoNb.Text)
            '                txtSerialNb.Text = ""
            '                Exit Sub
            '            End If
            '        Else
            '            If stencilsqueegeecount <> 4 Then
            '                MessageBox.Show("Stencil Or Squeege Tooling Code is Missing For WorkorderNumber " & cmbWoNb.Text)
            '                txtSerialNb.Text = ""
            '                Exit Sub
            '            End If
            '        End If

            '    End If
            'End If

            Dim traceablityrecords = mySig.getTraceabilityPrdNamesForAWorkOrder(cmbWoNb.Text)

            Dim wodata = mySig.getworkorderdata(SNbdata(3))

            If wodata IsNot Nothing Then
                If DateTime.Parse(wodata(6)) > DateTime.Parse("2025-12-17") And (mySig.getProgramSpecifics("FrmStageOut", "Traceabilityqualitycheck", SNbdata(5), "none") Or mySig.getProgramSpecifics("FrmStageOut", "Traceabilityqualitycheck", SNbdata(1), "none")) And Not mySig.getProgramSpecifics("FrmStageOut", "RemoveTraceabilityqualitycheck", SNbdata(1), "none") And cmbStage.Text.Contains("AOI") Then
                    If traceablityrecords.Count > 0 Then
                        Dim TraceabilityApprovalrecords = mySig.TraceabilityApprovalrecrds(cmbWoNb.Text)

                        If TraceabilityApprovalrecords.Count <= 1 Then
                            MessageBox.Show("SMT Traceability is not verified. Please Contact Product Quality Engineer", "Sigma Ems", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            txtSerialNb.Text = ""
                            Exit Sub
                        End If

                        If TraceabilityApprovalrecords.Count > 1 Then
                            Dim traceabilitynumbers = TraceabilityApprovalrecords(0).Split(",")

                            Dim IsApproved = TraceabilityApprovalrecords(1).Split(",")

                            If traceabilitynumbers.Length <> IsApproved.Length Then
                                MessageBox.Show("SMT Traceability is not verified. Please Contact Product Quality Engineer", "Sigma Ems", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        End If
                    End If
                End If
            End If


            If Not (currentUserName.ToUpper() = "YOGESHNAIK" Or currentUserName.ToUpper() = "E9106" Or cmbWoNb.Text = "EPB181317-01" Or cmbWoNb.Text = "ENB230706-01") Then

                'Validate SMT traceability linking for PRI top and bottom stages -----------------------
                If cmbStage.Text.Contains("PRI TOP") Or cmbStage.Text.Contains("PRI BOT") Then
                    If cmbProducts.Text.Contains("zzzzzzzzzzzzzzzz") Then 'cmbProducts.Text.Contains("A053BSE040869R1") Or cmbProducts.Text.Contains("A053BSE040870R1")
                        'do not validate PRI - temporary
                    Else
                        Dim traceabilityPrdNamesList As New List(Of String)
                        traceabilityPrdNamesList.Clear()
                        traceabilityPrdNamesList = mySig.getTraceabilityPrdNamesForAWorkOrder(cmbWoNb.Text)
                        Select Case nbPriStages
                            Case 1 '1 PRI stage. Check if the serial number is linked to atleast one traceability
                                If traceabilityPrdNamesList.Count < 1 Then
                                    addStatus("Serial number " & txtSerialNb.Text & " is not linked to any traceability number", True)
                                    txtSerialNb.Text = ""
                                    Exit Sub
                                End If
                            Case 2 '2 PRI stages. Look for matching top bottom product names 
                                If cmbStage.Text.Contains("PRI TOP") Then
                                    Dim topExists As Boolean = False
                                    For i = 0 To traceabilityPrdNamesList.Count - 1
                                        If traceabilityPrdNamesList(i).Contains("TOP") Then
                                            topExists = True
                                        End If
                                    Next
                                    If topExists = False Then
                                        addStatus("Serial number " & txtSerialNb.Text & " is not linked to PCBA TOP traceability number", True)
                                        txtSerialNb.Text = ""
                                        Exit Sub
                                    End If
                                End If

                                If cmbStage.Text.Contains("PRI BOT") Then
                                    Dim botExists As Boolean = False
                                    For i = 0 To traceabilityPrdNamesList.Count - 1
                                        If traceabilityPrdNamesList(i).Contains("BOT") Then
                                            botExists = True
                                        End If
                                    Next
                                    If botExists = False Then
                                        addStatus("Serial number " & txtSerialNb.Text & " is not linked to PCBA BOT traceability number", True)
                                        txtSerialNb.Text = ""
                                        Exit Sub
                                    End If
                                End If

                        End Select
                    End If
                End If
                '-------------- End of SMT traceability linking validation 
            End If


            'Disable Marry option for Fail case.
            If cmbPassFail.Text = "Fail" Or OperationSubAssembliesListDataGridView.Rows.Count = 0 Then
                OperationSubAssembliesListDataGridView.Visible = False
            ElseIf cmbPassFail.Text = "Pass" Then
                OperationSubAssembliesListDataGridView.Visible = True
            End If


            'checking macid linking

            If (cmbProducts.Text.Contains("T17ADEC106520000")) And
               cmbStage.Text.Contains("FUNCTIONAL TEST") Then
                Dim CheckDuplictMachId As DataTable = New DataTable()
                CheckDuplictMachId = mySig.valdlinkedserno(SerialNb.ToString())
                If CheckDuplictMachId.Rows.Count = 0 Then
                    addStatus("Please Link the MacID", True)
                    Exit Sub
                End If

            End If


            'MAC ID check at FINAL VISUAL INSPECTION can be bypassed per work order:
            'Tbl_ProgramSpecifics row ProgramName = 'FrmStageOut', MethodName = 'BypassMacIdFviCheck',
            'SpecificConditions = 'none', SpecificValue = <work order number> (exact match, one row per WO).
            Dim bypassMacIdFvi As Boolean = False
            If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") AndAlso cmbWoNb.Text.Trim() <> "" Then
                bypassMacIdFvi = mySig.getProgramSpecificsExactValue("FrmStageOut", "BypassMacIdFviCheck", cmbWoNb.Text.Trim(), "none")
                If bypassMacIdFvi Then
                    addStatus("MAC ID check bypassed for work order " & cmbWoNb.Text.Trim() & " (Program Specifics)", False)
                End If
            End If

            'checking macid validation in FINAL VISUAL INSPECTION

            If (cmbProducts.Text.Contains("T17ADEC106520000")) And Not bypassMacIdFvi And
               cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                Dim MACId As String
                MACId = TextBoxMacId.Text
                If TextBoxMacId.Text = "" Then
                    MsgBox("Please scan the MAC ID")
                    txtSerialNb.Text = ""
                    Exit Sub
                End If
                Dim linkedMachId As String = mySig.getlinkedserialno(SerialNb.ToString())

                If linkedMachId <> MACId Then
                    MsgBox("MAC Id is not matching with Linked MAC Id")
                    txtSerialNb.Text = ""
                    TextBoxMacId.Text = ""
                    Exit Sub

                Else
                    addStatus("Serial number- " & txtSerialNb.Text & " && Mac id -" + MACId + "- is Verified", True)

                End If
                Dim pattern As String = "^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$"
                Dim regex As New Regex(pattern)

                If regex.IsMatch(TextBoxMacId.Text) Then

                Else
                    MessageBox.Show("Invalid MAC ID format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

            End If


#Region "MAC ID Validation"
            If (cmbProducts.Text.Contains("T08955682257806") Or cmbProducts.Text.Contains("T08955682276701") Or cmbProducts.Text.Contains("T08955682276751") Or cmbProducts.Text.Contains("T08955682257858")) And Not cmbWoNb.Text.Contains("RPB230225-01") And Not bypassMacIdFvi And
                cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                Dim MACId As String
                MACId = TextBoxMacId.Text
                If TextBoxMacId.Text = "" Then
                    MsgBox("Please scan the MAC ID")
                    Exit Sub
                End If
                Dim MACIdLabel As DataTable = New DataTable()
                Dim MACIdICTStage As DataTable = New DataTable()
                Dim CustomerMacIDLAbel As String
                Dim ICTMacId As String
                MACIdLabel = mySig.GetMacIDLabel(SerialNb.ToString())
                MACIdICTStage = mySig.GetMacIDICTLabel(SerialNb.ToString())
                If MACIdLabel.Rows.Count > 0 Then
                    CustomerMacIDLAbel = MACIdLabel.Rows(0)("SubAssemblySerialNb").ToString()
                    If CustomerMacIDLAbel <> MACId Then
                        MsgBox("The Scanned MAC Id Is Not matching With Customer Label Placement Satge Linked MAC Id")
                        txtSerialNb.Text = ""
                        TextBoxMacId.Text = ""
                        Exit Sub
                    End If
                Else
                    MsgBox("Scanned MAC Id Is Not available In Customer Label Placement stage")
                    txtSerialNb.Text = ""
                    TextBoxMacId.Text = ""
                    Exit Sub
                End If
                If MACIdICTStage.Rows.Count > 0 Then
                    ICTMacId = MACIdICTStage.Rows(0)("MacID").ToString()
                    If ICTMacId <> MACId Then
                        MsgBox("The Scanned MAC Id Is Not matching With ICT Stage Linked MAC Id")
                        txtSerialNb.Text = ""
                        TextBoxMacId.Text = ""
                        Exit Sub
                    End If
                Else
                    MsgBox("Scanned MAC Id Is Not available In ICT Stage ")
                    txtSerialNb.Text = ""
                    TextBoxMacId.Text = ""
                    Exit Sub
                End If
                If CustomerMacIDLAbel <> ICTMacId Then
                    MsgBox("ICT Stage Linked MAC Id Is Not matching With Customer Label Placement Satge Linked MAC Id")
                    txtSerialNb.Text = ""
                    TextBoxMacId.Text = ""
                    Exit Sub
                End If
                Dim pattern As String = "^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$"
                Dim regex As New Regex(pattern)

                If regex.IsMatch(TextBoxMacId.Text) Then

                Else
                    MessageBox.Show("Invalid MAC ID format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                TextBoxMacId.Text = ""
            End If
#End Region
            If OperationSubAssembliesListDataGridView.Visible = True Then 'Check if sub-assembly serial numbers are updated
                Dim mappedQR As New Dictionary(Of String, String)

                ' The QR log is only read by the two Inito auto-marry stages below. Looking it up for every
                ' other product/stage cost a ~3 s full scan of Tbl_InitoIWRTestLogs per stage-out (an FG GS1
                ' serial never matches), so only query when it can actually be used.
                If cmbProducts.Text.Contains("IN1") AndAlso
                   (bookingStage = "PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN" OrElse bookingStage = "PRE EOL+QR SCANNING") Then
                    Dim latestQr As String = mySig.GetLatestQrByToken(txtSerialNb.Text)
                    If latestQr IsNot Nothing Then mappedQR = InitoTestLogCapture.GetFullQrMap(latestQr)
                End If

                For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows

                    'Validate ABB Vadodra serial number ------------
                    If row.Cells("SubAssemblyProductCode").Value = "ABB Vadodra Serial No." Then
                        Dim abbSlNb As String = TryCast(row.Cells("SubAssemblySlNb").Value, String)
                        If abbSlNb Is Nothing Then abbSlNb = ""
                        If abbSlNb.Contains(txtSerialNb.Text) Then
                            Dim abbPartNb As String = abbSlNb.Replace(txtSerialNb.Text, "")
                            If cmbProducts.Text.Contains(abbPartNb) Then
                                'serial number and part number OK
                            Else
                                row.Cells("SubAssemblySlNb").Value = DBNull.Value
                            End If
                        Else
                            row.Cells("SubAssemblySlNb").Value = DBNull.Value
                        End If
                    End If
                    'end of ABB Vadodra serial number vaidation ----------

                    Dim saPrdCode As String = row.Cells("SubAssemblyProductCode").Value
                    Dim subAssySlNb As String = TryCast(row.Cells("SubAssemblySlNb").Value, String)
                    If subAssySlNb Is Nothing Then subAssySlNb = ""
                    ' Inito NG Auto Marry
                    If bookingStage = "PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN" Then

                        If mappedQR("status").ToUpper.Contains("PASS") Then
                            If row.Cells("SubAssemblyProductCode").Value.ToString.Contains("_PB") Then
                                row.Cells("SubAssemblySlNb").Value = mappedQR("power_board")
                            ElseIf row.Cells("SubAssemblyProductCode").Value.ToString.Contains("_SIB") Then
                                row.Cells("SubAssemblySlNb").Value = mappedQR("strip_illumination_board")
                            ElseIf row.Cells("SubAssemblyProductCode").Value.ToString.Contains("_SSB") Then
                                row.Cells("SubAssemblySlNb").Value = mappedQR("strip_side_board")
                            ElseIf row.Cells("SubAssemblyProductCode").Value.ToString.Contains("CAM") Then
                                row.Cells("SubAssemblySlNb").Value = mappedQR("qc_camera")
                            End If
                            Continue For
                        Else
                            addStatus("Main board is failed in assembly", True)
                            row.Cells("SubAssemblySlNb").Value = ""
                            txtSerialNb.Text = ""
                            Exit Sub
                        End If
                    ElseIf bookingStage = "PRE EOL+QR SCANNING" Then
                        If mappedQR("status").ToUpper.Contains("PASS") Then
                            If row.Cells("SubAssemblyProductCode").Value.ToString.Contains("005") Then
                                row.Cells("SubAssemblySlNb").Value = mappedQR("osa")
                            ElseIf row.Cells("SubAssemblyProductCode").Value.ToString.Contains("BASE -SENSOR TRACKER") Then
                                row.Cells("SubAssemblySlNb").Value = mappedQR("base_cover")

                            End If
                            Continue For
                        Else
                            addStatus("Main board is failed in PRE EOL", True)
                            row.Cells("SubAssemblySlNb").Value = ""
                            txtSerialNb.Text = ""
                            Exit Sub
                        End If
                    End If




                    If subAssySlNb.Length = 0 Then
                        addStatus("Scan the Sub-assembly serial numbers", True)
                        txtSerialNb.Text = ""
                        Exit Sub
                    Else
                        If saPrdCode = "ESD Cover Label" Or saPrdCode = "Packing Box Label" Then 'Validation implemented to check if same serial number is scanned for ESD cover and packing box - 28-07-2017
                            If subAssySlNb <> txtSerialNb.Text Then
                                addStatus("ESD cover Or packing box serial number does Not match With product serial number", True)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        End If

                        If cmbProducts.Text.Contains("TR162149536") Or cmbProducts.Text.Contains("TR162478917") Then
                            Dim saPattern As String = row.Cells("SubAssemblyPattern").Value
                            If saPattern.Contains("{") And saPattern.Contains("}") Then

                                Dim prodcutMasterPrefix = RegularExpressions.Regex.Split(saPattern, "{.*}")

                                Dim scannedPrefix = $"{prodcutMasterPrefix(0)}{txtSerialNb.Text}"


                                If scannedPrefix <> Convert.ToString((row.Cells("SubAssemblySlNb").Value)) Then
                                    addStatus("'" & row.Cells("SubAssemblySlNb").Value & "' is not a valid entry", True)
                                    row.Cells("SubAssemblySlNb").Value = ""
                                    Exit Sub
                                End If

                            End If
                        End If
                    End If

                    If saPrdCode = "External Device Code" Or saPrdCode = "KIT UAN" And subAssySlNb IsNot Nothing Then
                        Dim subassemblyserialnumber = mySig.getSubAssemblySerialNumbersForParentSerialNumber(SerialNb)

                        Dim isavailable As Boolean = False
                        For Each serialnumber In mySig.getSubAssemblySerialNumbersForParentSerialNumber(txtSerialNb.Text)
                            If subAssySlNb = serialnumber Then
                                isavailable = True
                            End If
                        Next

                        If Not isavailable Then
                            addStatus("Scan Correct Parent Serial Number For Device Code", True)
                            Exit Sub
                        End If

                    End If

                    If bookingStage = "CUSTOMER LABEL PLACEMENT" And cmbProducts.Text.ToUpper().Contains("ID1") Then
                        Dim CustoemerSn As String = mySig.GetID1CustomerSN(SerialNb)

                        If saPrdCode = "Customer Serial No." Then
                            If subAssySlNb.ToUpper() <> CustoemerSn.ToUpper() Then
                                addStatus("Scan Correct Customer Serial Number", True)
                                row.Cells("SubAssemblySlNb").Value = ""
                                Exit Sub
                            End If

                        End If

                    End If

                Next
            End If

            'Check if process parameters are updated ----

            If OperationParametersListDataGridView.Visible = True Then
                For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                    Dim prmVal As String = Convert.ToString(prmRow.Cells("ParameterValue").Value)
                    Dim PrmName As String = Convert.ToString(prmRow.Cells("ParameterName").Value)
                    Dim machinenamelist As List(Of String) = mySig.pmschedulesmachinenames()

                    If machinenamelist.Contains(prmVal.ToUpper()) And (prmVal <> "" And prmVal.Length > 0) Then
                        If mySig.isMachineavailable(prmVal) > 0 Then

                            Dim machinedata = mySig.IsMachineMaintenanceDone(prmVal)

                            Dim currndate As String = DateTime.Now.ToString("yyyy-MM-dd")

                            If machinedata.Count > 0 Then

                                Dim plannedDate As DateTime
                                If DateTime.TryParse(machinedata(2).ToString(), plannedDate) Then

                                    Dim actulapmdate = plannedDate.AddDays(7).ToString("yyyy-MM-dd")

                                    If currndate > actulapmdate And machinedata.Count < 5 Then
                                        If machinedata(3) = "" Then
                                            MessageBox.Show("SIGMA blocked - Monthly Preventive Maintenance Due", "Block", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                            txtSerialNb.Text = ""
                                            prmRow.Cells("ParameterValue").Value = ""
                                            Exit Sub
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If


                    If prmVal Is Nothing Then prmVal = ""
                    If prmVal.Length = 0 Then
                        addStatus("Update process parameter values", True)
                        If TxtPanelID.Text.Length = 0 Then
                            txtSerialNb.Text = ""
                        End If
                        'txtSerialNb.Text = ""
                        Exit Sub
                    End If
                Next
            End If

#Region "Stage resistance readings (StageOhmMeasurement, e.g. R01H83931B ELECTRICAL TEST)"
            If Not StageOhmReadingsOk() Then
                If TxtPanelID.Text.Length = 0 Then txtSerialNb.Text = ""
                Exit Sub
            End If
#End Region

            If mySig.getProgramSpecifics("FrmStageOut", "setparametersavailablevalues", SNbdata(4).Substring(SNbdata(4).IndexOf("-") + 1), SNbdata(5)) And OperationParametersListDataGridView.Visible = True Then
                For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                    Dim prmVal As String = Convert.ToString(prmRow.Cells("ParameterValue").Value)

                    Dim prmName As String = Convert.ToString(prmRow.Cells("ParameterName").Value)

                    If prmVal Is Nothing Then prmVal = ""

                    If prmVal.Trim().ToString().StartsWith("-") Or prmVal.Trim().ToString().StartsWith("--") Or prmVal.Trim().ToString().StartsWith("_") Or prmVal.Trim().ToString().StartsWith("__") Or prmVal.Length <= 0 Then
                        addStatus("Update correct parameter values", True)
                        prmRow.Cells("ParameterValue").Value = ""
                        txtSerialNb.Text = ""
                        Exit Sub
                    End If

                    'Dim requiredtemp As String()

                    'If prmName = "REQUIRED TEMPRATURE" Or prmName = "REQUIRED HUMIDITY" Or prmName = "HARDNESS VALUE" Then
                    '    requiredtemp = Nothing
                    '    requiredtemp = prmVal.Split("-"c)
                    'End If

                    'If prmName = "ACHIVED TEMPRATURE" Or prmName = "ACHIVED HUMIDITY" Or prmName = "ACTUAL HARDNESS VALUE" Then

                    '    Dim Lowerbound As Integer = Convert.ToInt32(requiredtemp(0))

                    '    Dim upperbound As Integer = Convert.ToInt32(requiredtemp(1))

                    '    Dim currentvalue As Integer = Convert.ToInt32(prmVal)

                    '    If currentvalue < Lowerbound OrElse currentvalue > upperbound Then
                    '        prmRow.Cells("ParameterValue").Value = ""
                    '        addStatus("Update Parameter values within the given range", True)
                    '        txtSerialNb.Text = ""
                    '        Exit Sub
                    '    End If
                    'End If


                    'If prmVal.Length = 0 Then
                    '    'addStatus("Update process parameter values", True)
                    '    If TxtPanelID.Text.Length = 0 Then
                    '        txtSerialNb.Text = ""
                    '    End If
                    '    txtSerialNb.Text = ""
                    '    'Exit Sub
                    'End If

                    'If prmName = "COATING THICKNESS A" Or prmName = "COATING THICKNESS B" Or prmName = "COATING THICKNESS C" Or prmName = "COATING THICKNESS D" Or prmName = "COATING THICKNESS E" Then
                    '    Try
                    '        average = average + Double.Parse(prmVal)

                    '    Catch ex As Exception
                    '        prmRow.Cells("ParameterValue").Value = ""
                    '        'MessageBox.Show("Error in saving parameter value")
                    '    End Try
                    'End If

                    'If prmName = "COATING THICKNESS AVERAGE" Then
                    '    prmRow.Cells("ParameterValue").Value = average / 5
                    '    prmRow.Cells("ParameterValue").ReadOnly = True
                    'End If

                Next
            End If

            If mySig.getProgramSpecifics("FrmStageout", "Enablecheksum", SNbdata(1), "PROGRAMMING LABEL PLACEMENT") And bookingStage = "PROGRAMMING LABEL PLACEMENT" Then
                For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                    If row IsNot Nothing AndAlso row.Cells("ParameterName") IsNot Nothing Then
                        Dim parameterName As String = row.Cells("ParameterName").Value.ToString()
                        Dim paramtervalue As String = row.Cells("ParameterValue").Value

                        If parameterName = "Checksum" And paramtervalue IsNot Nothing Then
                            Dim returnvalue As String = mySig.GetSpecificReturnValue("FrmStageOut", "Enablecheksum", SNbdata(1), "PROGRAMMING LABEL PLACEMENT")
                            If paramtervalue <> returnvalue Then
                                MessageBox.Show("Enter Correct Check Sum", "Check Sum", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                row.Cells("ParameterValue").Value = ""
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        End If
                    End If
                Next
            End If

            If (mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(1), bookingStage)) Then
                For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                    If row IsNot Nothing AndAlso row.Cells("ParameterName") IsNot Nothing Then
                        Dim parameterName As String = row.Cells("ParameterName").Value.ToString()
                        Dim paramtervalue As String = row.Cells("ParameterValue").Value

                        If parameterName.ToUpper().Contains("CONVEYOR SPEED") Then
                            If Not Convert.ToDouble(paramtervalue) >= 0.3 And Not Convert.ToDouble(paramtervalue) <= 1 Then
                                addStatus("CONVEYOR SPEED Should be between 0.3 and 1", False)
                                row.Cells("ParameterValue").Value = ""

                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        End If

                        If parameterName.ToUpper().Contains("CONVEYOR SPEED") Then
                            If Not Convert.ToDouble(paramtervalue) >= 0.3 And Convert.ToDouble(paramtervalue) <= 1 Then
                                addStatus("CONVEYOR SPEED Should be between 0.3 and 1", False)

                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("PRE-WASH UPPER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 15 And Convert.ToDouble(paramtervalue) <= 20 Then
                                addStatus("PRE-WASH UPPER PRESSURE Should be between 15 and 20", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If

                        ElseIf parameterName.ToUpper().Contains("PRE-WASH LOWER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 15 And Convert.ToDouble(paramtervalue) <= 20 Then
                                addStatus("PRE-WASH LOWER PRESSURE Should be between 15 and 20", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("WASH TEMPERATURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 50 And Convert.ToDouble(paramtervalue) <= 65 Then
                                addStatus("WASH TEMPERATURE Should be between 50 and 65", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("WASH UPPER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 35 And Convert.ToDouble(paramtervalue) <= 70 Then
                                addStatus("WASH UPPER PRESSURE Should be between 35 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("WASH LOWER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 35 And Convert.ToDouble(paramtervalue) <= 70 Then
                                addStatus("WASH LOWER PRESSURE Should be between 35 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("WASH UPPER HURRICANE PRESSURE") Then
                            If Not Convert.ToInt32(paramtervalue) >= 30 And Convert.ToInt32(paramtervalue) <= 70 Then
                                addStatus("WASH UPPER HURRICANE PRESSURE Should be between 30 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("WASH LOWER HURRICANE PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 30 And Convert.ToDouble(paramtervalue) <= 70 Then
                                addStatus("WASH LOWER HURRICANE PRESSURE Should be between  30 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper() = "RINSE TEMPERATURE" Then
                            If Not Convert.ToDouble(paramtervalue) >= 50 And Convert.ToDouble(paramtervalue) <= 65 Then
                                addStatus("RINSE TEMPERATURE Should be between 50 and 65", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper() = "RINSE UPPER PRESSURE" Then
                            If Not Convert.ToDouble(paramtervalue) >= 35 And Convert.ToDouble(paramtervalue) <= 70 Then
                                addStatus("RINSE UPPER PRESSURE Should be between 35 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper() = "RINSE LOWER PRESSURE" Then
                            If Not Convert.ToDouble(paramtervalue) >= 35 And Convert.ToDouble(paramtervalue) <= 70 Then
                                addStatus("RINSE LOWER PRESSURE Should be between 35 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("RINSE HURRICANE UPPER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 30 And Convert.ToDouble(paramtervalue) <= 70 Then
                                addStatus("RINSE HURRICANE UPPER PRESSURE Should be between 30 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("RINSE HURRICANE LOWER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 30 And Convert.ToDouble(paramtervalue) <= 70 Then
                                addStatus("RINSE HURRICANE LOWER PRESSURE Should be between 30 and 70", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("FINAL RINSE UPPER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 15 And Convert.ToDouble(paramtervalue) <= 20 Then
                                addStatus("FINAL RINSE UPPER PRESSURE Should be between 15 and 20", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("FINAL RINSE LOWER PRESSURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 15 And Convert.ToDouble(paramtervalue) <= 20 Then
                                addStatus("FINAL RINSE LOWER PRESSURE Should be between 15 and 20", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("FINAL RINSE RESISTIVITY") Then
                            If Not Convert.ToDouble(paramtervalue) >= 6 Then
                                addStatus("FINAL RINSE RESISTIVITY Should be greater than 6", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("DRYER 1 TEMPERATURE") Then
                            'If Not Convert.ToDouble(paramtervalue) >= 60 And Convert.ToDouble(paramtervalue) <= 85 Then
                            '    addStatus("DRYER 1 TEMPERATURE Should be between 60 and 85", False)
                            '    txtSerialNb.Text = ""
                            '    Exit Sub
                            'End If
                        ElseIf parameterName.ToUpper().Contains("DRYER 3 TEMPERATURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 65 And Convert.ToDouble(paramtervalue) <= 85 Then
                                addStatus("DRYER 3 TEMPERATURE Should be between 65 and 85", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        ElseIf parameterName.ToUpper().Contains("DRYER 3 TEMPERATURE") Then
                            If Not Convert.ToDouble(paramtervalue) >= 65 And Convert.ToDouble(paramtervalue) <= 85 Then
                                addStatus("DRYER 3 TEMPERATURE Should be between 65 and 85", False)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        End If

                    End If
                Next
            End If

            If mySig.getProgramSpecifics("FrmStageout", "SelectiveSolderingData", SNbdata(5), bookingStage) Then

                Dim parameterexists As Boolean = False

                For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                    If row IsNot Nothing AndAlso row.Cells("ParameterName") IsNot Nothing Then
                        Dim parameterName As String = row.Cells("ParameterName").Value.ToString()
                        Dim paramtervalue As String = row.Cells("ParameterValue").Value

                        Dim chemistry As String = mySig.getproductchemistry(ProductID)

                        If chemistry = "" Then
                            MessageBox.Show("Product Chemistry is not updated Please Contact Product Engineer")
                            txtSerialNb.Text = ""
                            Exit Sub
                        End If


                        Dim Temperaturerange As String = mySig.GetTemperaturedetails(SNbdata(1))

                        Dim rangevalue As String() = Nothing

                        If chemistry.ToUpper.Contains("LEADED") Then
                            If Temperaturerange <> "" Then
                                rangevalue = Temperaturerange.Split("-")
                            Else
                                rangevalue = "235-255".Split("-")
                            End If
                        ElseIf chemistry.ToUpper.Contains("LEAD FREE") Then
                            If Temperaturerange <> "" Then
                                rangevalue = Temperaturerange.Split("-")
                            Else
                                rangevalue = "256-275".Split("-")
                            End If

                        End If

                        Dim rangeA As Integer
                        Dim rangeB As Integer

                        If rangevalue IsNot Nothing And rangevalue.Length = 2 Then
                            rangeA = Convert.ToInt32(rangevalue(0))
                            rangeB = Convert.ToInt32(rangevalue(1))
                        Else
                            rangeA = 0
                            rangeB = 0
                        End If

                        If OperationParametersListDataGridView.Visible = True And OperationParametersListDataGridView.Rows.Count > 5 Then

                            If parameterName.ToUpper().Contains("SOLDER TEMPERATURE") Or parameterName.ToUpper().Contains("SD1-SOLDER1TEMPPV") Then
                                Dim val As Integer = Convert.ToDouble(paramtervalue)

                                parameterexists = True

                                'Dim rnd As New Random()
                                'val = rnd.Next(235, 255)
                                'row.Cells("ParameterValue").Value = val

                                If val < rangeA OrElse val > rangeB Then
                                    addStatus("Solder Temperature is not with in the range.Required Range is " & rangeA & "-" & rangeB, False)
                                    txtSerialNb.Text = ""
                                    Exit Sub
                                End If
                            End If
                        End If
                    End If

                Next

                If Not parameterexists Then
                    'MessageBox.Show("SOLDER TEMPERATURE is not available", "Sigm EMS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    addStatus("SOLDER TEMPERATURE is not available", False)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

            End If
            'End of process parameter check ------------
            If cmbStage.Text.Contains("TOUCH UP") Then
                MsgBox("Please perform localised cleaning before staging out and do self inspections")
            End If

            If cmbPassFail.SelectedIndex = -1 Then
                If TextBoxPartNumber.Visible = True And cmbProducts.Text.Contains("TR1-Trixell") Then
                    TextBoxPartNumber.Clear()
                End If
                MsgBox("Select Pass / Fail to do Stage Out")

                cmbPassFail.Focus()
                txtSerialNb.Clear()
                Return
            End If
#Region "PalletScanStageOut"
            Dim woOpSlNbIdAfterStageIn As Long = mySig.getWoOpSerialNbIdForASerialNb(CLng(cmbStage.SelectedValue), txtSerialNb.Text)
            Dim PalletConfigOUT As New Dictionary(Of Integer, String)
            PalletConfigOUT = mySig.getPalletConfigForAStageAfterStageIn(woOpSlNbIdAfterStageIn)

            If PalletConfigOUT.Count = 0 Or mySig.GetRejectionFlowOpslnbId(txtSerialNb.Text, "MAX", SNbdata(4)) = woOpSlNbIdAfterStageIn Then GoTo skippalletscanOut
RescanOut:
            If mySig.getStageInRequired(productId_d, bookingStage) = "True" Then

                For Each order In PalletConfigOUT.Keys.OrderBy(Function(k) k)
                    Dim validQRCodes As String = PalletConfigOUT(order)
                    Dim scanSuccessful As Boolean = False
                    While Not scanSuccessful
                        Dim scanResult As String = InputBox($"Please scan QR code for order {order}", "Scan Required", "")
                        If String.IsNullOrEmpty(scanResult) Then
                            If MessageBox.Show("Do you want to cancel the scanning process?", "Cancel Scanning", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                Return
                            Else
                                Continue While
                            End If
                        End If
                        If validQRCodes.Equals(scanResult) Then
                            scanSuccessful = True
                        Else
                            MessageBox.Show($"Wrong\Blocked code for order {order}. Please try again or contact product engineer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            GoTo RescanOut
                        End If
                    End While
                Next
            End If
skippalletscanOut:
#End Region
#Region "X-RAY Image validation"

            'If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("X-RAY") Then  ' old cpu- cendtp1364
            '    If Environment.MachineName.ToLower() = "cendtp375" And Not cmbProducts.Text.Contains("R01BB2K2100B") Then
            '        Try
            '            Using dvImpersonator As New dvImpersonator()
            '                'Dim xRayImagePath = String.Format("\\172.16.4.15\x-ray\DAGE\DEFENCE&AEROSPACE\RAFAEL\{0}\{1}\{2}\{3}",    --Old Path
            '                Dim xRayImagePath = String.Format("\\Prod-fs\ems-backend\2024\X-RAY\DEFENCE AND AREOSPACE\R01-RAFAEL\{0}\{1}\{2}\{3}",
            '                                          cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (")),
            '                                          cmbWoNb.Text, txtSerialNb.Text, cmbStage.Text.Substring(10)).ToUpper()
            '                dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

            '                If Directory.Exists(xRayImagePath) Then
            '                    Dim xRayLocations = mySig.GetXRayLocationsForProductId(cmbProducts.SelectedValue, cmbStage.Text.Substring(10)).Split(";")

            '                    Dim files As New List(Of String)

            '                    If cmbPassFail.Text = "Pass" Then
            '                        files = Directory.GetFiles(String.Format("{0}\PASS", xRayImagePath)).ToList()

            '                    ElseIf cmbPassFail.Text = "Fail" Then
            '                        For Each folder In Directory.GetDirectories(xRayImagePath)
            '                            Dim tempFiles = Directory.GetFiles(folder)

            '                            For Each file In tempFiles
            '                                files.Add(file)
            '                            Next
            '                        Next
            '                    End If




            '                    Dim LocationDataPresentList As New List(Of Boolean)

            '                    For Each xRayLocation In xRayLocations
            '                        'If Not String.IsNullOrEmpty(xRayLocation.Trim()) Then

            '                        Dim isLocationDataPresent = False

            '                        For Each file In files
            '                            Dim imageFile = file.Substring(file.LastIndexOf("\") + 1, file.Substring(file.LastIndexOf("\")).Length - 5)

            '                            Dim imageFlieLocation = imageFile.Split("-")

            '                            If imageFlieLocation(0).ToUpper() = xRayLocation.Trim().ToUpper() Then
            '                                isLocationDataPresent = True

            '                                Exit For
            '                            End If
            '                        Next

            '                        LocationDataPresentList.Add(isLocationDataPresent)

            '                        'End If
            '                    Next

            '                    If LocationDataPresentList.Contains(False) Then
            '                        MsgBox(String.Format("All location X-Ray Data Not found for serial number {0} in stage {1}", txtSerialNb.Text, cmbStage.Text))
            '                        txtSerialNb.Clear()
            '                        Return
            '                    End If

            '                Else
            '                    MsgBox(String.Format("X-Ray Data Not found for serial number {0} in stage {1}", txtSerialNb.Text, cmbStage.Text))
            '                    txtSerialNb.Clear()
            '                    Return
            '                End If
            '            End Using

            '        Catch ex As Exception
            '            MsgBox(ex.Message)
            '        End Try

            '    End If
            'End If


            'If Environment.MachineName.ToLower() = "cendtp375" And cmbStage.Text.Contains("X-RAY") Then
            '    Using dvImpersonator As New dvImpersonator()
            '        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

            '        Dim projectforxraypath = cmbProducts.Text.ToUpper().Substring(cmbProducts.Text.IndexOf("-- ") + 2).Trim()
            '        Dim productcodeforxraypath = cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" ("))
            '        Dim workorderforxraypath = cmbWoNb.Text
            '        Dim slnbforxraypath = txtSerialNb.Text
            '        Dim passorfailforxraypath = cmbPassFail.Text
            '        Dim networkpath As String = "\\prod-fs\EMS-BACKEND\2024\X-RAY\X-RAY_AUTO"


            '        If Not Directory.Exists(System.IO.Path.Combine(networkpath, projectforxraypath)) Then
            '            Directory.CreateDirectory(System.IO.Path.Combine(networkpath, projectforxraypath))
            '        End If

            '        networkpath = System.IO.Path.Combine(networkpath, projectforxraypath)

            '        If Not Directory.Exists(System.IO.Path.Combine(networkpath, productcodeforxraypath)) Then
            '            Directory.CreateDirectory(System.IO.Path.Combine(networkpath, productcodeforxraypath))
            '        End If

            '        networkpath = System.IO.Path.Combine(networkpath, productcodeforxraypath)

            '        If Not Directory.Exists(System.IO.Path.Combine(networkpath, workorderforxraypath)) Then
            '            Directory.CreateDirectory(System.IO.Path.Combine(networkpath, workorderforxraypath))
            '        End If

            '        networkpath = System.IO.Path.Combine(networkpath, workorderforxraypath)

            '        If Not Directory.Exists(System.IO.Path.Combine(networkpath, passorfailforxraypath)) Then
            '            Directory.CreateDirectory(System.IO.Path.Combine(networkpath, passorfailforxraypath))
            '        End If

            '        networkpath = System.IO.Path.Combine(networkpath, passorfailforxraypath)


            '        Dim sourceDirectoryParent As String = "C:\X-RAY"
            '        Dim targetDirectory As String = networkpath
            '        Dim directoryNameToFind As String = slnbforxraypath

            '        Dim directories As String() = Directory.GetDirectories(sourceDirectoryParent, directoryNameToFind, SearchOption.AllDirectories)

            '        If directories.Length > 0 Then
            '            Dim sourceDirectory As String = directories(0)
            '            Dim targetPath As String = System.IO.Path.Combine(targetDirectory, System.IO.Path.GetFileName(sourceDirectory))


            '            Directory.CreateDirectory(targetPath)


            '            For Each file As String In Directory.GetFiles(sourceDirectory)
            '                Dim targetFilePath As String = System.IO.Path.Combine(targetPath, System.IO.Path.GetFileName(file))
            '                System.IO.File.Copy(file, targetFilePath, True)
            '            Next

            '            For Each subDir As String In Directory.GetDirectories(sourceDirectory)
            '                Dim targetSubDir As String = System.IO.Path.Combine(targetPath, System.IO.Path.GetFileName(subDir))

            '                Directory.CreateDirectory(targetSubDir)


            '                For Each file In Directory.GetFiles(subDir)
            '                    Dim targetSubFilePath As String = System.IO.Path.Combine(targetSubDir, System.IO.Path.GetFileName(file))
            '                    System.IO.File.Copy(file, targetSubFilePath, True)
            '                Next
            '            Next


            '        Else
            '            MsgBox("no file found for this serial number")
            '        End If
            '    End Using
            'End If


#End Region
            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutFAIDCMApproval", cmbWoNb.Text, "none") = False And cmbStage.Text.Contains("SOURCE") Then
                If mySig.FAI("5").ContainsKey(cmbProducts.SelectedValue) Then
                    If mySig.FAI("5")(cmbProducts.SelectedValue) > 1 And mySig.getProgramSpecifics("WorkOrder", "CreateWorkOrder-Line5QualifiedModels", cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf("(")).Trim(), "none") Then
                        MsgBox("This Work Order needs DCM Approval to move further")
                        Exit Sub
                    End If
                End If
            End If


            If cmbPassFail.Text <> "" AndAlso cmbProducts.Text.ToUpper.Contains("LAM") AndAlso SNbdata(4) = "FINAL VISUAL INSPECTION" Then

                If cmbWoNb.Text = mySig.GetFirstProductionWorkOrderNumber(SNbdata(1)) Then
                    If mySig.getProgramSpecifics("FrmStageOut", "BlockProjectinStage", SNbdata(1), "none") = False Then
                        MsgBox("1st HVM boards need to be offered to the customer for Source Inspection")
                        txtSerialNb.Clear()
                        mailer.FQAUnblockalert(SNbdata(1), cmbWoNb.Text)
                        Exit Sub
                    End If
                End If

            End If


#Region "Xray-New" ' Sujith S Khapare
            Dim xraymaster As New DataTable
            xraymaster = mySig.GetXrayMaster()
            Dim idAndHost As New Dictionary(Of String, Integer)
            idAndHost = xraymaster.AsEnumerable().
            ToDictionary(Function(row) row.Field(Of String)("Host"),
                         Function(row) row.Field(Of Integer)("XRayMachineID"))
            Dim hostandpath As New Dictionary(Of String, String)
            hostandpath = xraymaster.AsEnumerable().
            ToDictionary(Function(row) row.Field(Of String)("Host"),
                         Function(row) row.Field(Of String)("FilePath"))
            Dim hostandname As New Dictionary(Of String, String)
            hostandname = xraymaster.AsEnumerable().
            ToDictionary(Function(row) row.Field(Of String)("Host"),
                         Function(row) row.Field(Of String)("Name"))
            Dim idandreqid As New Dictionary(Of Integer, Integer)
            idandreqid = xraymaster.AsEnumerable().
            ToDictionary(Function(row) row.Field(Of Integer)("XRayMachineID"),
                         Function(row) row.Field(Of Integer)("ReXRayMachineID"))
            Dim idandname As New Dictionary(Of Integer, String)
            idandname = xraymaster.AsEnumerable().
            ToDictionary(Function(row) row.Field(Of Integer)("XRayMachineID"),
                         Function(row) row.Field(Of String)("Name"))
            Dim xraylocs As New List(Of String)
            Try
                xraylocs = mySig.GetXRayLocationsForProductId(cmbProducts.SelectedValue, cmbStage.Text.Substring(10)).Split(";"c).ToList
            Catch ex As Exception

            End Try
            Dim mandatexray As Boolean
            If cmbWoNb.Text.StartsWith("ENB") Then
                mandatexray = True
            End If
            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutRemoveXrayMandate", cmbWoNb.Text, "none") Or cmbProducts.Text.StartsWith("LM") Then
                mandatexray = False
            End If
            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutRemoveXrayMandate", bookingStage, "none") Then
                mandatexray = False
            End If
            If ((cmbStage.Text.Contains("X-RAY") Or cmbStage.Text.Contains("X- RAY") Or cmbStage.Text.Contains("AXI")) And Not (cmbStage.Text.Contains("VERIFICATION"))) Then
                If idAndHost.ContainsKey(Environment.MachineName.ToUpper()) Then
                    Using dvImpersonator As New dvImpersonator()
                        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

                        Dim projectforxraypath = cmbProducts.Text.ToUpper().Substring(cmbProducts.Text.IndexOf("-- ") + 2).Trim()
                        Dim productcodeforxraypath = cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" ("))
                        Dim workorderforxraypath = cmbWoNb.Text
                        Dim slnbforxraypath = txtSerialNb.Text
                        slnbforxraypath = RemoveIllegalDirectoryCharacters(slnbforxraypath)
                        Dim passorfailforxraypath = cmbPassFail.Text
                        Dim networkpath As String = "\\prod-fs\EMS-BACKEND\" & Now.Year & "\X-RAY\X-RAY_AUTO"
                        Dim sourceDirectoryParentcheck As String = hostandpath(Environment.MachineName.ToUpper())
                        Dim directoriescheck As String() = Directory.GetDirectories(sourceDirectoryParentcheck, slnbforxraypath, SearchOption.AllDirectories)

                        ' Only proceed if serial number (directoryNameToFind) is found
                        If directoriescheck.Length > 0 Then
                            ' Directory creation logic
                            If Not Directory.Exists(System.IO.Path.Combine(networkpath, projectforxraypath)) Then
                                Directory.CreateDirectory(System.IO.Path.Combine(networkpath, projectforxraypath))
                            End If

                            networkpath = System.IO.Path.Combine(networkpath, projectforxraypath)

                            If Not Directory.Exists(System.IO.Path.Combine(networkpath, productcodeforxraypath)) Then
                                Directory.CreateDirectory(System.IO.Path.Combine(networkpath, productcodeforxraypath))
                            End If

                            networkpath = System.IO.Path.Combine(networkpath, productcodeforxraypath)

                            If Not Directory.Exists(System.IO.Path.Combine(networkpath, workorderforxraypath)) Then
                                Directory.CreateDirectory(System.IO.Path.Combine(networkpath, workorderforxraypath))
                            End If

                            networkpath = System.IO.Path.Combine(networkpath, workorderforxraypath)

                            Dim directoryNameToFind As String = slnbforxraypath
                            slnbforxraypath = RemoveIllegalDirectoryCharacters(slnbforxraypath)

                            If Not Directory.Exists(System.IO.Path.Combine(networkpath, slnbforxraypath)) Then
                                Directory.CreateDirectory(System.IO.Path.Combine(networkpath, slnbforxraypath))
                            End If

                            networkpath = System.IO.Path.Combine(networkpath, slnbforxraypath)
                            Dim uploadedfilepath As String = networkpath
                            If cmbStage.Text.ToLower.Contains("smt") Then
                                If Not Directory.Exists(System.IO.Path.Combine(networkpath, "SMT")) Then
                                    Directory.CreateDirectory(System.IO.Path.Combine(networkpath, "SMT"))
                                End If

                                networkpath = System.IO.Path.Combine(networkpath, "SMT")
                            ElseIf cmbStage.Text.ToLower.Contains("pth") Then
                                If Not Directory.Exists(System.IO.Path.Combine(networkpath, "PTH")) Then
                                    Directory.CreateDirectory(System.IO.Path.Combine(networkpath, "PTH"))
                                End If

                                networkpath = System.IO.Path.Combine(networkpath, "PTH")
                            End If



                            If Not Directory.Exists(System.IO.Path.Combine(networkpath, hostandname(Environment.MachineName.ToUpper()))) Then
                                Directory.CreateDirectory(System.IO.Path.Combine(networkpath, hostandname(Environment.MachineName.ToUpper())))
                            End If

                            networkpath = System.IO.Path.Combine(networkpath, hostandname(Environment.MachineName.ToUpper()))

                            If Not Directory.Exists(System.IO.Path.Combine(networkpath, passorfailforxraypath)) Then
                                Directory.CreateDirectory(System.IO.Path.Combine(networkpath, passorfailforxraypath))
                            End If

                            Dim passDirectoryPath As String = System.IO.Path.Combine(networkpath, "Pass")
                            Dim failDirectoryPath As String = System.IO.Path.Combine(networkpath, "Fail")

                            If Not Directory.Exists(passDirectoryPath) Then
                                Directory.CreateDirectory(passDirectoryPath)
                            End If

                            If Not Directory.Exists(failDirectoryPath) Then
                                Directory.CreateDirectory(failDirectoryPath)
                            End If

                            Dim sourceDirectoryParent As String = hostandpath(Environment.MachineName.ToUpper())
                            Dim targetDirectory As String = networkpath

                            Dim directories As String() = Directory.GetDirectories(sourceDirectoryParent, directoryNameToFind, SearchOption.AllDirectories)

                            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutXrayLocations", ProductID, "none") Then


                                Dim requiredFilesBaseNames As New HashSet(Of String)(xraylocs.Select(Function(f) System.IO.Path.GetFileNameWithoutExtension(f)), StringComparer.OrdinalIgnoreCase)


                                'missing locations check
                                Dim missingFiles As New List(Of String)


                                Dim sourceFilesBaseNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                                For Each Dire In directories
                                    For Each file In Directory.GetFiles(Dire)
                                        sourceFilesBaseNames.Add(System.IO.Path.GetFileNameWithoutExtension(file).Trim().Replace("fail", ""))
                                    Next
                                Next


                                Dim destinationFilesBaseNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                                For Each file In Directory.GetFiles(targetDirectory, "*", SearchOption.AllDirectories)
                                    destinationFilesBaseNames.Add(System.IO.Path.GetFileNameWithoutExtension(file).Trim().Replace("fail", ""))
                                Next


                                For Each requiredFileBaseName In requiredFilesBaseNames

                                    If Not sourceFilesBaseNames.Contains(requiredFileBaseName.Trim()) AndAlso Not destinationFilesBaseNames.Contains(requiredFileBaseName.Trim()) Then
                                        missingFiles.Add(requiredFileBaseName)
                                    End If
                                Next


                                If missingFiles.Count > 0 Then

                                    MsgBox("The following required files are missing: " & String.Join(", ", missingFiles))
                                    Exit Sub


                                End If
                            End If
                            If directories.Length > 0 Then
                                Dim sourceDirectory As String = directories(0)
                                'poke yoke check
                                Dim files = Directory.GetFiles(sourceDirectory)
                                If passorfailforxraypath.ToLower() = "pass" AndAlso files.Any(Function(f) System.IO.Path.GetFileName(f).ToLower().Contains("fail")) Then
                                    MsgBox("Cannot proceed because one or more files are marked as fail but the selection is Pass.")
                                    Exit Sub
                                End If

                                If passorfailforxraypath.ToLower() = "fail" AndAlso files.All(Function(f) Not System.IO.Path.GetFileName(f).ToLower().Contains("fail")) Then
                                    MsgBox("Cannot proceed because all files are marked as pass but the selection is Fail.")
                                    Exit Sub
                                End If
                                For Each file As String In files
                                    Dim validExtensions As String() = {".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".html"}
                                    Dim fileExtensionforvalidation As String = System.IO.Path.GetExtension(file).ToLower()
                                    Dim targetSubDir As String
                                    If Not validExtensions.Contains(fileExtensionforvalidation) Then
                                        Continue For
                                    End If
                                    If file.ToLower().Contains("fail") Then
                                        targetSubDir = failDirectoryPath
                                    Else
                                        targetSubDir = passDirectoryPath
                                    End If

                                    Dim targetFilePath As String = System.IO.Path.Combine(targetSubDir, System.IO.Path.GetFileName(file))

                                    If System.IO.File.Exists(targetFilePath) Then
                                        Dim fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(targetFilePath)
                                        Dim fileExtension = System.IO.Path.GetExtension(targetFilePath)
                                        Dim timestamp = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")
                                        targetFilePath = System.IO.Path.Combine(targetSubDir, $"{fileNameWithoutExtension}_{timestamp}{fileExtension}")
                                    End If
                                    Try
                                        AddWatermarkToImage(file, targetFilePath, slnbforxraypath)
                                    Catch ex As Exception
                                        System.IO.File.Copy(file, targetFilePath)
                                    End Try
                                    If System.IO.File.Exists(file) Then
                                        System.IO.File.SetAttributes(file, FileAttributes.Normal) ' Ensure it's not read-only
                                        System.IO.File.Delete(file)
                                    End If
                                    Dim parentDir As String = System.IO.Path.GetDirectoryName(file)
                                    If Directory.Exists(parentDir) AndAlso Directory.GetFiles(parentDir).Length = 0 AndAlso Directory.GetDirectories(parentDir).Length = 0 Then
                                        Directory.Delete(parentDir)
                                    End If
                                Next
                                If Not idandreqid(idAndHost(Environment.MachineName.ToUpper())) = idAndHost(Environment.MachineName.ToUpper()) Then
                                    MsgBox("Perform Xray again In " & idandname(idandreqid(idAndHost(Environment.MachineName.ToUpper()))))
                                    Exit Sub
                                End If

                            End If



                        Else
                            MsgBox("No file found for this serial number")
                            If mandatexray Then
                                MsgBox("X-Ray Image Is Mandatory For This Serial Number")
                                Exit Sub
                            End If
                        End If
                    End Using
                Else
                    If MessageBox.Show("Are you sure you want to stage out without auto storing X-Ray Image", "Confirm", MessageBoxButtons.OKCancel) = DialogResult.Cancel Then
                        Exit Sub
                    End If
                    If mandatexray Then
                        MsgBox("X-Ray Image Is Mandatory For This Serial Number")
                        Exit Sub
                    End If
                End If

            End If


#End Region
            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutCustomerSerialNumberValidation", cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (")), cmbStage.Text.Substring(4)) And cmbPassFail.Text IsNot Nothing Then

                Dim subassemblyserialnumber As List(Of String) = mySig.getAD4CustomerSerialNb(txtSerialNb.Text)

                If Not subassemblyserialnumber.Contains(customerSerialNumber.ToUpper()) Then
                    addStatus("Scan the correct SerialNumber", False)

                    customerSerialNumber = InputBox("Customer Serial Number", "Please Scan Customer Serial Number", "")

                    txtSerialNb.Clear()

                    Exit Sub
                End If

            End If
            If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("CONFORMAL COATING") Then
                Dim Productname As DataTable = New DataTable()
                Dim blockedProduct As DataTable = New DataTable()
                Productname = mySig.getPrdNameAndWoIdForASerialNb(SerialNb.ToString())
                blockedProduct = mySig.GetRafaelCCBlockedProductcode(Productname.Rows(0)("ProductCode").ToString())
                If blockedProduct.Rows.Count > 0 Then
                    MsgBox("The " + Productname.Rows(0)("ProductCode").ToString + " product has been blocked since the reference image is not updated in the SIC’s. Please contact product engineer to unblock")
                    txtSerialNb.Text = ""
                    Exit Sub

                End If
            End If

            Dim bs As BindingSource = WorkOrderOpSerialNbRejectionsBindingSource



            'Check if rejection details are updated for 'Fail' declaration
            If cmbPassFail.Text = "Fail" Then
                Try
                    bs.EndEdit()
                    bs.MoveFirst()
                Catch ex As Exception
                    MsgBox("Error in rejection entry", MsgBoxStyle.Information)
                    Exit Sub
                End Try

                If bs.Count = 0 Then
                    MsgBox("Update the rejection details to save", MsgBoxStyle.Information)
                    txtSerialNb.Clear()
                    Exit Sub
                End If
            End If

            Dim lastRejectGroupNb As Long = 0

            'Check if the serial number is already available in the selected operation (occurs for pieces declared as fail)
            Dim woOpSlNbId As Long = mySig.getWoOpSerialNbIdForASerialNb(CLng(cmbStage.SelectedValue), txtSerialNb.Text)
            ' Dim woOpSlNbId_Temp As Long = mySig.getWoOpSerialNbIdForASerialNb_Temp(CLng(cmbStage.SelectedValue), txtSerialNb.Text)

            If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
                If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("FINAL VISUAL INSPECTION") And cmbPassFail.Text = "Pass" AndAlso Not IsRafaelFviShelfLifeDisabled() Then ' to validate reafel fqa
                    isFirstScan = False
                    If AllPartNumberDateCodesValidated = ValidationStatus.Success And Not isFirstScan Then
                        isFirstScan = True
                        AllPartNumberDateCodesValidated = ValidationStatus.NotChecked
                        ClearPartNumberAndRevNo()
                        'DataGridViewReworkHistory.DataSource = Nothing
                        'woOpSlNbId = mySig.appendWoOpSerialNb_Temp(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text, Strings.Left(cmbPassFail.Text, 1), txtRemarks.Text)
                        woOpSlNbId = mySig.appendWoOpSerialNb(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text, Strings.Left(cmbPassFail.Text, 1), txtRemarks.Text)
                    Else
                        addStatus(String.Format("Shelf life expired parts are there in serial number {0}", txtSerialNb.Text), False)
                        OfferShelfLifeReport("Shelf life expired parts are there in serial number " & txtSerialNb.Text & ".")
                        Return
                    End If
                Else
                    ' woOpSlNbId = mySig.appendWoOpSerialNb_Temp(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text, Strings.Left(cmbPassFail.Text, 1), txtRemarks.Text)
                    woOpSlNbId = mySig.appendWoOpSerialNb(CLng(Me.cmbStage.SelectedValue), txtSerialNb.Text, Strings.Left(cmbPassFail.Text, 1), txtRemarks.Text)
                End If
                If txtPanelNb.Visible = True Then
                    mySig.updatePanelNb(txtSerialNb.Text, CLng(txtPanelNb.Text.Replace("-T", "").Replace("-B", "")))
                End If

            Else 'Declared as fail already. Update only the new declaration status
                isFirstScan = False
                If mySig.isPendingForDebug(txtSerialNb.Text) Then
                    addStatus("Serial number " & txtSerialNb.Text & " is pending for Debug", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If
                If mySig.isPendingForRework(woOpSlNbId) = True Then
                    addStatus("Serial number " & txtSerialNb.Text & " is pending for rework", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If
                If mySig.isScrapDeclared(woOpSlNbId) = True Then
                    addStatus("Serial number " & txtSerialNb.Text & " is declared as scrap", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If


                lastRejectGroupNb = mySig.getLastRejectGroupNb(woOpSlNbId)
                If cmbPassFail.Text = "Fail" Then
                    mySig.changeWoOpSerialNbStatus(woOpSlNbId, Strings.Left(cmbPassFail.Text, 1), lastRejectGroupNb + 1, txtRemarks.Text)
                    ' mySig.changeWoOpSerialNbStatus_Temp(woOpSlNbId_Temp, Strings.Left(cmbPassFail.Text, 1), lastRejectGroupNb + 1, txtRemarks.Text)

                    ' changeWoOpSerialNbStatus_Temp
                    ClearPartNumberAndRevNo()
                Else
                    If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("FINAL VISUAL INSPECTION") AndAlso Not IsRafaelFviShelfLifeDisabled() Then ' to validate reafel fqa
                        If AllPartNumberDateCodesValidated = ValidationStatus.Success And Not isFirstScan Then
                            isFirstScan = True
                            AllPartNumberDateCodesValidated = ValidationStatus.NotChecked
                            ClearPartNumberAndRevNo()
                            'DataGridViewReworkHistory.DataSource = Nothing
                            mySig.changeWoOpSerialNbStatus(woOpSlNbId, Strings.Left(cmbPassFail.Text, 1), lastRejectGroupNb, txtRemarks.Text)
                            ' mySig.changeWoOpSerialNbStatus_Temp(woOpSlNbId_Temp, Strings.Left(cmbPassFail.Text, 1), lastRejectGroupNb, txtRemarks.Text)
                        Else
                            addStatus(String.Format("Shelf life expired parts are there in serial number {0}", txtSerialNb.Text), False)
                            OfferShelfLifeReport("Shelf life expired parts are there in serial number " & txtSerialNb.Text & ".")
                            Return
                        End If
                    Else
                        mySig.changeWoOpSerialNbStatus(woOpSlNbId, Strings.Left(cmbPassFail.Text, 1), lastRejectGroupNb, txtRemarks.Text)
                        ' mySig.changeWoOpSerialNbStatus_Temp(woOpSlNbId_Temp, Strings.Left(cmbPassFail.Text, 1), lastRejectGroupNb, txtRemarks.Text)
                    End If

                End If
            End If

            '--- Inito NG: married IWR Number must be contained in the stage-out QR datamatrix ---
            ' Ensures the accessory/IWR married in the grid actually belongs to the unit being
            ' staged out (the (21) inside the scanned QR). Gated to the NG kit/FG products.
            If OperationSubAssembliesListDataGridView.Visible = True Then
                Dim ngIwrCode As String = cmbProducts.Text.ToUpper()
                If ngIwrCode.Contains("IN1NG000-020_A") OrElse ngIwrCode.Contains("IN1NG000-031_A") OrElse
                   ngIwrCode.Contains("IN1NG000-021_D") OrElse ngIwrCode.Contains("IN1NG000-037_A") OrElse
                   ngIwrCode.Contains("IN1NG000-038_A") Then
                    Dim scannedIwr21 As String = InitoExtract21(txtSerialNb.Text)
                    For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows
                        Dim subCode As String = Convert.ToString(row.Cells("SubAssemblyProductCode").Value)
                        Dim subVal As String = Convert.ToString(row.Cells("SubAssemblySlNb").Value).Trim()
                        ' ACCESSORIES PACKING: the married IWR must be contained in the stage-out QR datamatrix.
                        If subCode = "IWR Number" Then
                            If subVal <> "" AndAlso Not txtSerialNb.Text.Contains(subVal) Then
                                addStatus("IWR Number '" & subVal & "' is not contained in the scanned QR datamatrix. Stage out blocked.", True)
                                MsgBox("The sub-assembly IWR Number " & subVal & " does not match the unit QR datamatrix.", MsgBoxStyle.Exclamation)
                                Return
                            End If
                        End If
                        ' KIT BOX - IWR PACKING: the Kit Box Sl. No. must equal the scanned IWR (the (21)).
                        If subCode = "Sl. No. - KIT BOX" Then
                            If subVal <> "" AndAlso Not subVal.Equals(scannedIwr21, StringComparison.OrdinalIgnoreCase) Then
                                addStatus("Sl. No. - KIT BOX '" & subVal & "' does not match the scanned IWR '" & scannedIwr21 & "'. Stage out blocked.", True)
                                MsgBox("Kit Box Sl. No. " & subVal & " does not match the scanned IWR " & scannedIwr21 & ".", MsgBoxStyle.Exclamation)
                                Return
                            End If
                        End If
                    Next
                End If
            End If

            If OperationSubAssembliesListDataGridView.Visible = True Then 'Save sub-assembly serial numbers
                If Not (cmbStage.Text.Contains("BOX BUILD") And cmbProducts.Text.Contains("-RMA") And cmbProducts.Text.StartsWith("A05")) Then 'RMA Marry Validation. Do not save sub assemblies. just for verifictaion marry is done at first stage.

                    For Each row As DataGridViewRow In OperationSubAssembliesListDataGridView.Rows
                        mySig.appendSubAssemblySerialNbs(woOpSlNbId, row.Cells("SubAssemblyProductCode").Value, row.Cells("SubAssemblySlNb").Value)
                        row.Cells("SubAssemblySlNb").Value = DBNull.Value
                    Next
                    OperationSubAssembliesListDataGridView.Focus()
                    OperationSubAssembliesListDataGridView.CurrentCell = OperationSubAssembliesListDataGridView("SubAssemblySlNb", 0)

                End If
            End If

            'Save process parameter values ------
            If OperationParametersListDataGridView.Visible = True Then
                For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                    ' mySig.appendProcessParameters_temp(woOpSlNbId_Temp, prmRow.Cells("ParameterName").Value, prmRow.Cells("ParameterValue").Value)
                    mySig.appendProcessParameters(woOpSlNbId, prmRow.Cells("ParameterName").Value, prmRow.Cells("ParameterValue").Value)
                Next
            End If
            'End of process parameter saving ----

            ' Resistance readings belong to this board only: clear them so the next board can't be booked
            ' on these values. The instrument asset number stays for the next board.
            ClearStageOhmReadings()

            'PCB batch traceability: bind this board to the batch it was baked in. Written here,
            'next to the parameter save, because woOpSlNbId is resolved by this point. The insert
            'supersedes any earlier record for the serial, so a cleared-and-re-recorded bake-in
            'after a PCB replacement wins.
            If pcbBatchId > 0 AndAlso bookingStage.ToUpper().Contains("PCB BAKING IN") Then
                Try
                    mySig.AppendPcbBakingSerial(pcbBatchId, txtSerialNb.Text.Trim(), woOpSlNbId, currentUserName)
                Catch ex As Exception
                    addStatus("Could not record the PCB batch link for " & txtSerialNb.Text & ": " & ex.Message, True)
                End Try
            End If

            If cmbPassFail.Text = "Fail" Then 'Save rejection details
                If CheckBoxFreze.CheckState = CheckState.Checked Then
                    Dim defectDetails = New List(Of DefectDetails)
                    For i = 0 To bs.Count - 1
                        bs.Position = i
                        defectDetails.Add(
                        New DefectDetails() With
                        {
                            .DefectCode = DefectCodeComboBox.Text,
                            .Quantity = QuantityTextBox.Text,
                            .Technology = TechnologyComboBox.Text,
                            .RepairAction = RepairActionComboBox.Text,
                            .ComponentLocation = ComponentLocationTextBox.Text,
                            .ComponentPartNumber = ComponentPartNumberTextBox.Text,
                            .ComponentDescription = ComponentDescriptionTextBox.Text,
                            .ComponentPackage = ComponentPackageTextBox.Text,
                            .RepairDescription = RepairDescriptionTextBox.Text
                        })

                    Next
                    defectDetailsfrozen = defectDetails
                End If
                For i = 0 To bs.Count - 1
                    bs.Position = i
                    Me.WorkOrderOpSerialNbIDTextBox.Text = woOpSlNbId
                    Me.RejectGroupNumberTextBox.Text = lastRejectGroupNb + 1
                Next
                bs.EndEdit()
                WorkOrderOpSerialNbRejectionsTableAdapter.Update(Me.DataSetPPC.WorkOrderOpSerialNbRejections)

            End If

            currentStage = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), txtSerialNb.Text, currentStageGroup)
            If currentStage = "" Then
                currentStage = "Closed"
                currentStageGroup = "Closed"
            End If

            If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) And cmbPassFail.Text = "Pass" Then
                If mySig.isRejectionflowCompletedforstage(txtSerialNb.Text, currentStage) >= 1 Then
                    Dim Workorderopid As Integer

                    Workorderopid = mySig.GetWorkorderoperationid(cmbWoNb.Text, currentStage.Substring(currentStage.IndexOf("-") + 1))

                    Dim Operatorid As New List(Of String)

                    Operatorid = mySig.GetRejectionflowOperator(txtSerialNb.Text, currentStage)

                    Dim rejectionstage = currentStage

                    woOpSlNbId = mySig.appendRejectionflowSerialNb(Workorderopid, txtSerialNb.Text, Operatorid(0), Strings.Left(cmbPassFail.Text, 1), txtRemarks.Text, Operatorid(1))

                    'Me.cmbStage.SelectedValue = mySig.maxWorkorderoperationid(txtSerialNb.Text)

                    currentStage = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), txtSerialNb.Text, currentStageGroup)

                    Dim woOpSlNbIdStageIn = mySig.GetWorkorderOpsrialnumid(txtSerialNb.Text)
                    mySig.UpdateRejectionparameter(woOpSlNbIdStageIn, rejectionstage, txtSerialNb.Text)

                End If
            End If

            If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", selectedproject) And cmbPassFail.Text = "Fail" Then
                Dim workorderopserialnumberid = mySig.GetWorkorderOpsrialnumid(txtSerialNb.Text)
                Dim rejectionFlowSquenceNumbers = mySig.GetRejectionFlowSquenceNumberAndWorkOrderId(workorderopserialnumberid)

                Dim rejectioncount As Integer = 0
                For Each kvp As KeyValuePair(Of Long, String) In rejectionFlowSquenceNumbers
                    For Each item As String In kvp.Value.Split(";"c)
                        rejectioncount += 1
                    Next
                Next

                If rejectioncount > 1 Then
                    GoTo cmbPassFail
                End If

                Dim rejectionFlowStage = ""

                If rejectionFlowSquenceNumbers.Count = 1 Then
                    For Each rejectionFlowSquenceNumber In rejectionFlowSquenceNumbers.ElementAt(0).Value.Split(";")

                        If rejectionFlowSquenceNumber = "" Or stgGroup.Contains("TEST") Or cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                            GoTo cmbPassFail
                        End If

                        Dim stage = mySig.GetStageForRejectionFlow(rejectionFlowSquenceNumbers.ElementAt(0).Key, rejectionFlowSquenceNumber)

                        If mySig.isRejectionflowCompletedforstage(txtSerialNb.Text, stage) >= 1 Then
                            GoTo cmbPassFail
                        End If

                        mySig.InsertStageForRejectionFlow(workorderopserialnumberid, stage, txtSerialNb.Text)
                    Next
                    rejectionFlowStage = mySig.GetRejectionFlowStageForId(mySig.GetRejectionFlowId(txtSerialNb.Text))
                    mySig.UpdateWipStageForRejectionFlow(txtSerialNb.Text, rejectionFlowStage)
                End If
            Else
cmbPassFail:
                If cmbPassFail.Text = "Fail" And currentStage <> "Closed" Then
                    If stgGroup.Contains("TEST") Then
                        currentStage = currentStage & " (ReInspection)"
                    Else
                        currentStage = currentStage & " (Rework)"
                    End If
                End If
                mySig.updateWipStageForASerialNb(txtSerialNb.Text, currentStage, currentStageGroup)
            End If



            If woOpSlNbId > 0 Then
                addStatus("Saved - " & txtSerialNb.Text & " - " & cmbPassFail.Text & "  (Next Stage: " & currentStage & ")", False)
                ' Generic label print-control: clear the printed-label hold for this serial+stage so the next
                ' label may print (CentumLabelprint's HasUnstagedPrint gate). No-op when no label was printed.
                mySig.MarkLabelStagedOut(txtSerialNb.Text, bookingStage)
                If idleMonitorEnabledForScan Then mySig.RecordStageInScan(cmbWoNb.Text, cmbStage.Text, idleMonitorProduct, txtSerialNb.Text)


                txtSerialNb.Text = ""
                If Not (cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Or
                    cmbStage.Text.Contains("KIT IDENTIFICATION") Or
                    cmbStage.Text.Contains("PCB BAKING OUT") Or
                    cmbStage.Text.Contains("OFF LINE LOADING VERIFICATION")) Then

                    txtRemarks.Text = ""
                    Me.DataSetPPC.WorkOrderOpSerialNbRejections.Clear()

                End If


            Else
                addStatus("Error in saving result for serial number " & txtSerialNb.Text, True)
                txtSerialNb.Text = ""
            End If


            'Update status list and clear screen for next entry


            'Move the focus back to panel number text box if all serial numbers are linked for the panel number
            If txtPanelNb.Visible = True Then
                Dim panelNb As Long = CLng(txtPanelNb.Text.Replace("-T", "").Replace("-B", ""))
                If mySig.getNbSerialNbsLinkedToPanelNb(panelNb) = nbBoardsPerPanel Then
                    txtPanelNb.Text = ""
                    txtPanelNb.Focus()
                End If
            End If

            'Pass/fail selection for 'FINAL VISUAL INSPECTION' stage is cleared after each scan to force pass/fail selection.
            'This control is to avoid declaring fail boards as pass by mistake. Request raised by Bhaskar
            'If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
            If Not (cmbStage.Text.Contains("STAGE IN") Or cmbStage.Text.Contains("PCBA TRACKING LABEL PLACEMENT") Or cmbStage.Text.Contains("PACK") Or cmbStage.Text.Contains("COMPONENT ASSEMBLY AND SOLDERING") Or
            cmbStage.Text.Contains("PCB BAKING IN") Or cmbStage.Text.Contains("PCB BAKING OUT") Or btnWoStageOut.Visible Or cmbStage.Text.Contains("SOURCE INSPECTION") Or cmbStage.Text.Contains("TRACK CUTTING") Or cmbStage.Text.Contains("PCB MASKING") Or cmbStage.Text.Contains("PCB BAKING") Or CheckBoxFreze.CheckState = CheckState.Checked) Then '
                'cmbPassFail.SelectedIndex = -1
            End If
            If CheckBoxFreze.CheckState = CheckState.Checked And cmbPassFail.Text = "Fail" Then
                Me.DataSetPPC.WorkOrderOpSerialNbRejections.Clear()
                For Each defectdetails In defectDetailsfrozen
                    WorkOrderOpSerialNbRejectionsBindingSource.AddNew()
                Next
                For i = 0 To defectDetailsfrozen.Count - 1
                    WorkOrderOpSerialNbRejectionsBindingSource.Position = i
                    DefectCodeComboBox.Text = defectDetailsfrozen(i).DefectCode
                    QuantityTextBox.Text = defectDetailsfrozen(i).Quantity
                    TechnologyComboBox.Text = defectDetailsfrozen(i).Technology
                    RepairActionComboBox.Text = defectDetailsfrozen(i).RepairAction
                    ComponentLocationTextBox.Text = defectDetailsfrozen(i).ComponentLocation
                    ComponentPartNumberTextBox.Text = defectDetailsfrozen(i).ComponentPartNumber
                    ComponentDescriptionTextBox.Text = defectDetailsfrozen(i).ComponentDescription
                    ComponentPackageTextBox.Text = defectDetailsfrozen(i).ComponentPackage
                    RepairDescriptionTextBox.Text = defectDetailsfrozen(i).RepairDescription
                Next
            End If
            firstScanedSerailNumber = String.Empty
            isFirstScan = True
            'End If

            'If cmbProducts.Text.ToUpper().Contains("A13-ABB VADODARA") Then
            '    If Not cmbStage.Text.Contains("MANUAL SOLDERING") Or Not cmbStage.Text.Contains("MANUAL SOLDERING 1") Or Not cmbStage.Text.Contains("TOUCH UP") Or Not cmbStage.Text.Contains("WAVE SOLDERING") Then
            '        For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
            '            dataGridViewRow.Cells(2).Value = String.Empty
            '        Next
            '    End If
            'Else

            If Not ((mySig.getProgramSpecifics("FrmStageOut", "markStageOutClearParameters", selectedstage, selectedproject))) Then
                If cmbStage.Text.Contains("MANUAL SOLDERING") Then
                    For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                        dataGridViewRow.Cells(2).Value = String.Empty
                    Next
                End If

            End If


            ClearTopBotSerialNumbers()
            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutCustomerSerialNumberValidation", cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (")), cmbStage.Text.Substring(4)) And cmbPassFail.Text IsNot Nothing Then
                customerSerialNumber = InputBox("Customer Serial Number", "Please Scan Customer Serial Number", "")
            End If
        Else
            MsgBox("Enter all the required details and save", MsgBoxStyle.Information)
        End If

    End Sub


    Private Sub ShowReworkHistory()
        If (cmbProducts.Text.Contains("Thales") Or cmbProducts.Text.Contains("R01-Rafael") Or cmbProducts.Text.Contains("T06-Thales - A400M") Or cmbProducts.Text.Contains("T08-Thales SOTAS") Or cmbProducts.Text.Contains("T05-Thales TOSA (SOPHIE)") Or cmbProducts.Text.Contains("T02-Thales - Medical") Or cmbProducts.Text.Contains("T11- Thales DVOR") Or cmbProducts.Text.Contains("T12-Thales UK ACGC") Or cmbProducts.Text.Contains("T14-36RTF") Or cmbProducts.Text.Contains("T17-TXRC RACK") Or cmbProducts.Text.Contains("T19-Thales DME") Or cmbProducts.Text.Contains("TR1-Trixell")) And cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Or cmbStage.Text.Contains("SAMPLE INSPECTION") Or cmbStage.Text.Contains("PRI BOT") Or cmbStage.Text.Contains("PRI BOT") Or cmbStage.Text.Contains("POST LOAD INSPECTION") Or cmbStage.Text.Contains("SOURCE INSPECTION") Then
            PanelReworkHistory.Visible = True
            'DataGridViewReworkHistory.DataSource=Nothing
            DataGridViewReworkHistory.DataSource = mySig.GetSerialNumberReworkHistory(txtSerialNb.Text)
        End If
    End Sub

    Private Sub ShowCTQs()
        Dim alertMessage = mySig.GetProgramAndRevisonForWorkOrderOperationID(cmbStage.SelectedValue)
        If Not alertMessage.IsNullOrWhiteSpace() Then

            Dim alertLocationsList = alertMessage.Split("|")

            Dim stringBuilder As New StringBuilder

            For Each alert In alertLocationsList
                stringBuilder.Append(String.Format("{0}{1}", alert, vbLf))
            Next

            MessageBox.Show(String.Format("Please check for Product CTQs{0}{0}{1}", vbLf, stringBuilder.ToString()), "Sigma Ems", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2, MessageBoxOptions.DefaultDesktopOnly)
        End If
    End Sub

    Private Sub CreateFolderWithProdcutDetails(machine As Machines, Optional serialOrPanelNumber As String = Nothing)

        Dim path As String = Nothing
        Dim prodcutDetails As String = cmbProducts.Text

        If machine = Machines.XRay Then
            'path = String.Format("\\172.16.4.15\x-ray\DAGE\DEFENCE&AEROSPACE\RAFAEL\{0}\{1}\{2}\{3}",
            path = String.Format("\\Prod-fs\ems-backend\2024\X-RAY\DEFENCE AND AREOSPACE\R01-RAFAEL\{0}\{1}\{2}\{3}",
            prodcutDetails.ToUpper().Substring(0, prodcutDetails.IndexOf(" (")),
                    cmbWoNb.Text, txtSerialNb.Text, cmbStage.Text.Substring(10)).ToUpper()

        ElseIf machine = Machines.IonicContamination Then

            'path = String.Format("\\Centumfs\ems\FUNCTIONS\IONIC CONTAMINATION REPORTS\{0}\{1}\{2}\{3}",
            path = String.Format("\\prod-fs\EMS-BACKEND\2021\IONIC\IONIC CONTAMINATION REPORTS\{0}\{1}\{2}\{3}",
                                prodcutDetails.ToUpper().Substring(prodcutDetails.IndexOf("-- ") + 4),
                            prodcutDetails.ToUpper().Substring(0, prodcutDetails.IndexOf("--") - 2),
                            cmbWoNb.Text, serialOrPanelNumber).ToUpper()
        End If

        If path.IsNullOrWhiteSpace() Then Return

        If path.Contains(":") Then path = path.Replace(":", "_")

        Try
            Using dvImpersonator As New dvImpersonator()
                dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

                Directory.CreateDirectory(String.Format("{0}\PASS", path))
                Directory.CreateDirectory(String.Format("{0}\FAIL", path))
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub ClearTopBotSerialNumbers()
        TextBoxTopSerialNumber.Clear()
        TextBoxBotSerialNumber.Clear()
        TextBoxPartNumber.Clear()
    End Sub

    Private Sub IsRafealSpecificControlsVisible(flag As Boolean)
        TextBoxPartNumber.Visible = flag
        TextBoxRevNo.Visible = flag
        LabelPartNumber.Visible = flag
        LabelRevNo.Visible = flag
    End Sub

    Private Sub MACIDlSpecificControlsVisible(flag As Boolean)
        TextBoxMacId.Visible = flag
        LabelMacID.Visible = flag
    End Sub

    Private Sub btnClearList_Click(sender As Object, e As EventArgs) Handles btnClearList.Click
        Me.statusListBox.Items.Clear()
        cmbStage.SelectedIndex = -1
        cmbWoNb.SelectedIndex = -1
        cmbProducts.SelectedIndex = -1
        cmbPassFail.SelectedIndex = -1
    End Sub

    Private Sub addStatus(ByVal statusTxt As String, ByVal beepScanner As Boolean)
        'If beepScanner = True Then
        '    If ScannerComOpened = True Then myScanner.beepScanner()
        'End If
        statusListBox.Items.Add(statusTxt)
        statusListBox.SelectedIndex = (statusListBox.Items.Count) - 1 'show the last info in the list
    End Sub

    Private Sub statusListBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles statusListBox.SelectedIndexChanged
        Me.StatusLabel.Text = statusListBox.SelectedItem.ToString
    End Sub

    Private Sub DefectCodeComboBox_Validated(sender As Object, e As EventArgs) Handles DefectCodeComboBox.Validated
        If DefectCodeComboBox.Text.Length > 0 Then
            If BindingNavigatorPositionItem.Text = "0" Then
                MsgBox("Click 'Add Defect' to add new record and update the defect details", MsgBoxStyle.Information)
                DefectCodeComboBox.SelectedIndex = -1
                TechnologyComboBox.SelectedIndex = -1
                Exit Sub
            End If

            If DefectCodeComboBox.SelectedIndex = -1 Then
                MsgBox("Enter a valid defect code", MsgBoxStyle.Information)
                DefectCodeComboBox.SelectedIndex = -1
                QuantityTextBox.Clear()
                TechnologyComboBox.SelectedIndex = -1
            End If
        End If
    End Sub

    Private Sub TechnologyComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TechnologyComboBox.SelectedIndexChanged
        If TechnologyComboBox.SelectedIndex <> -1 Then
            If DefectCodeComboBox.SelectedIndex < 0 Then
                MsgBox("Enter a valid defect code", MsgBoxStyle.Information)
                TechnologyComboBox.SelectedIndex = -1
                QuantityTextBox.Clear()
                Exit Sub
            End If
        End If
    End Sub

    Private Sub QuantityTextBox_TextChanged(sender As Object, e As EventArgs) Handles QuantityTextBox.TextChanged
        If Me.WorkOrderOpSerialNbIDTextBox.TextLength = 0 Then Me.WorkOrderOpSerialNbIDTextBox.Text = "0"
        If Me.RejectGroupNumberTextBox.TextLength = 0 Then Me.RejectGroupNumberTextBox.Text = "0"
        If Me.RejectedByTextBox.TextLength = 0 Then Me.RejectedByTextBox.Text = currentUserName
        If Me.RejectedDateTextBox.TextLength = 0 Then Me.RejectedDateTextBox.Text = Now
    End Sub

    Private Sub QuantityTextBox_Validated(sender As Object, e As EventArgs) Handles QuantityTextBox.Validated
        If DefectCodeComboBox.Text.Length > 0 Then
            If DefectCodeComboBox.Text.Contains("Component Missing") Or DefectCodeComboBox.Text.Contains("Component knock off") Then
                RepairActionComboBox.SelectedValue = "Place"
            End If
            If DefectCodeComboBox.Text.Contains("Component Damage") Then
                RepairActionComboBox.SelectedValue = "Replace"
            End If
            If BindingNavigatorPositionItem.Text = "0" Then
                MsgBox("Click 'Add Defect' to add new record and update the defect details", MsgBoxStyle.Information)
                DefectCodeComboBox.SelectedIndex = -1
                TechnologyComboBox.SelectedIndex = -1
                Exit Sub
            End If

            If DefectCodeComboBox.SelectedIndex = -1 Then
                MsgBox("Enter a valid defect code", MsgBoxStyle.Information)
                DefectCodeComboBox.SelectedIndex = -1
                QuantityTextBox.Clear()
                TechnologyComboBox.SelectedIndex = -1
            End If
        End If
    End Sub

    Private Sub cmbPassFail_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPassFail.SelectedIndexChanged
        If cmbPassFail.SelectedIndex >= 0 Then

            If cmbProducts.SelectedIndex = -1 Or
            cmbWoNb.SelectedIndex = -1 Or
            cmbStage.SelectedIndex = -1 Then
                cmbPassFail.SelectedIndex = -1
                MsgBox("Scan serial number to fill product, work order and stage data automatically")
                Return
            End If
            CheckBoxFreze.CheckState = CheckState.Unchecked
            defectDetailsfrozen.Clear()
            If Not cmbProducts.Text.Contains("S09") Then
                txtSerialNb.Text = ""
            End If
            If cmbPassFail.Text = "Pass" Then
                Me.DataSetPPC.WorkOrderOpSerialNbRejections.Clear()
                Me.Panel1.Visible = False

                'If cmbProducts.Text.Contains("R01-Rafael") And cmbStage.Text.Contains("FINAL VISUAL INSPECTION") Then
                '    PanelReworkHistory.Visible = True
                '    firstScanedSerailNumber = String.Empty
                '    isFirstScan = True
                'End If

                If OperationSubAssembliesListDataGridView.Rows.Count > 0 Then
                    OperationSubAssembliesListDataGridView.Visible = True
                End If

            ElseIf cmbPassFail.Text = "Fail" And cmbStage.Text.Contains("WAVE INSPECTION") And cmbProducts.Text.Contains("S09-Stanley Black & Decker") Then
                CmbDFM.Visible = True
                OperationSubAssembliesListDataGridView.Visible = False
                PanelReworkHistory.Visible = False
                Me.Panel1.Visible = True
                Me.DataSetPPC.WorkOrderOpSerialNbRejections.Clear()
                txtFilterDefects.Clear()
                DefectCodeComboBox.SelectedIndex = -1
                If stgGroup.Contains("TEST") Then
                    PanelRepairAction.Visible = False
                Else
                    PanelRepairAction.Visible = True
                End If
                MarkElephantchartdgv.DataSource = mySig.previousStagesForElephantChart(cmbStage.Text, SerialNb)
            Else
                If cmbPassFail.Text = "Fail" And cmbStage.Text.Contains("IONIC CONTAMINATION TEST") And cmbProducts.Text.Contains("T19-Thales DME") Then   'Requirement given by Chandrashekar 

                    MsgBox("You cannot fail the board in IONIC CONTAMINATION TEST for T19-Thales DME model. Please contact Product Engineer.")              'No fail for T19 in ionic IONIC CONTAMINATION TEST
                    cmbPassFail.SelectedIndex = -1

                    Exit Sub
                Else
                    OperationSubAssembliesListDataGridView.Visible = False
                    PanelReworkHistory.Visible = False
                    Me.Panel1.Visible = True
                    Me.DataSetPPC.WorkOrderOpSerialNbRejections.Clear()
                    txtFilterDefects.Clear()
                    DefectCodeComboBox.SelectedIndex = -1
                    If stgGroup.Contains("TEST") Then
                        PanelRepairAction.Visible = False
                    Else
                        PanelRepairAction.Visible = True

                        If PanelRepairAction.Visible = True Then

                            If cmbStage.Text.Contains("FINAL VISUAL INSPECTION") And cmbProducts.Text.Contains("LM") Then
                                ' Remove any existing DataSource binding
                                RepairActionComboBox.DataSource = Nothing

                                Dim repairactionlist As New List(Of String) From {"", "SOLDER TOUCHUP", "NON-SOLDER TOUCHUP"}
                                RepairActionComboBox.DataSource = repairactionlist

                                'RepairActionComboBox.Items.Clear()
                                'RepairActionComboBox.Items.Add("SOLDER TOUCHUP")
                                'RepairActionComboBox.Items.Add("NON-SOLDER TOUCHUP")
                            End If

                        End If

                    End If
                    MarkElephantchartdgv.DataSource = mySig.previousStagesForElephantChart(cmbStage.Text, SerialNb)
                End If

            End If
            If mySig.getProgramSpecifics("FrmStageOut", "markStageOutCustomerSerialNumberValidation", cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (")), cmbStage.Text.Substring(4)) And cmbPassFail.Text IsNot Nothing Then
                customerSerialNumber = InputBox("Customer Serial Number", "Please Scan Customer Serial Number", "")
            End If
        Else
            Panel1.Visible = False
        End If
    End Sub

    ' SSRS "Shelf Life Expiry By Work Order" (EMS/Production): every part of the work order with its expiry, so the user can
    ' see which part numbers are expired / missing shelf-life data and contact the respective team.
    Private Sub OfferShelfLifeReport(headline As String)
        Dim woNb As String = cmbWoNb.Text.Trim()
        If woNb = "" Then Return
        If MessageBox.Show(headline & vbCrLf & vbCrLf &
                           "Open the Shelf Life Expiry report for work order " & woNb & " to see which part numbers are expired, and contact the respective team?",
                           "Shelf life", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
        Dim url As String = "http://ctmdb/reports/report/EMS/Production/Shelf%20Life%20Expiry%20By%20Work%20Order?WorkOrderNumber=" & Uri.EscapeDataString(woNb)
        Try
            System.Diagnostics.Process.Start(url)
        Catch ex As Exception
            Logger.WriteEntry("Could not open the shelf life report: " & ex.Message)
            MsgBox("Could not open the report. Please open it manually:" & vbCrLf & url, MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub cmbDefectType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDefectType.SelectedIndexChanged
        If cmbDefectType.SelectedIndex = -1 Then Exit Sub
        defectsList.Items.Clear()
        Dim defList As New List(Of String)
        defList.Clear()
        defList = mySig.getDefectCodesForADefectType(Me.cmbDefectType.Text)
        For i = 0 To defList.Count - 1
            defectsList.Items.Add(defList(i))
        Next
    End Sub

    Private Sub defectsList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles defectsList.SelectedIndexChanged
        'DefectCodeTextBox.Text = defectsList.SelectedItem.ToString
        If BindingNavigatorPositionItem.Text = "0" Then
            MsgBox("Click 'Add Defect' to add new record and update the defect details", MsgBoxStyle.Information)
            DefectCodeComboBox.SelectedIndex = -1
            TechnologyComboBox.SelectedIndex = -1
            Exit Sub
        End If
        DefectCodeComboBox.Text = defectsList.SelectedItem.ToString
    End Sub

    Private Sub ComponentLocationTextBox_Validated(sender As Object, e As EventArgs) Handles ComponentLocationTextBox.Validated
        If ComponentLocationTextBox.TextLength = 0 Then
            ComponentPartNumberTextBox.Text = ""
            ComponentDescriptionTextBox.Text = ""
            ComponentPackageTextBox.Text = ""
            Exit Sub
        End If

        ComponentLocationTextBox.Text = Strings.UCase(ComponentLocationTextBox.Text)
        Dim compPrtNb As String = ""
        Dim compDesc As String = ""
        Dim compPackage As String = ""

        If ComponentLocationTextBox.Text = "PCB" Then
            Return
        End If
        'Location
        If cmbProducts.Text.Contains("A05-ABB Sweden") Then
            Dim Location As DataTable = New DataTable()
            Dim LOC = mySig.GetLocation(Sn.ToString(), ComponentLocationTextBox.Text)
            If LOC.Rows.Count > 0 Then
                MsgBox("The Component Location -" + ComponentLocationTextBox.Text.ToString() + " already completed in Rework. Please contact Quality")
                ComponentLocationTextBox.Clear()
                Exit Sub
            End If
        End If

        If mySig.getCompDetailsForACompLocationRef(CLng(Me.cmbProducts.SelectedValue), ComponentLocationTextBox.Text,
                                                   compPrtNb, compDesc, compPackage, cmbWoNb.Text) = True Then
            ComponentPartNumberTextBox.Text = compPrtNb
            ComponentDescriptionTextBox.Text = compDesc
            ComponentPackageTextBox.Text = compPackage
        Else
            MsgBox("Component details not found for location reference " & ComponentLocationTextBox.Text)
            ComponentLocationTextBox.Text = ""
            ComponentPartNumberTextBox.Text = ""
            ComponentDescriptionTextBox.Text = ""
            ComponentPackageTextBox.Text = ""
        End If
    End Sub

    Private Sub statusListBox_DrawItem(sender As Object, e As DrawItemEventArgs) Handles statusListBox.DrawItem
        Try
            e.DrawBackground()
            If statusListBox.Items(e.Index).ToString().Contains("Saved") Then
                e.Graphics.FillRectangle(Brushes.PaleGreen, e.Bounds)
                'e.Graphics.DrawString(statusListBox.Items(e.Index).ToString(), e.Font, Brushes.Green, New System.Drawing.PointF(e.Bounds.X, e.Bounds.Y))
            Else
                e.Graphics.FillRectangle(Brushes.Tomato, e.Bounds)
            End If
            If statusListBox.Items(e.Index).ToString().Contains("Fail") Then
                e.Graphics.FillRectangle(Brushes.LightGray, e.Bounds)
            End If

            If statusListBox.Items(e.Index).ToString().Contains("Stage In done for the serial number") Then
                e.Graphics.FillRectangle(Brushes.Yellow, e.Bounds)
            End If

            If statusListBox.Items(e.Index).ToString().Contains("Stage In not done for the serial number") Then
                e.Graphics.FillRectangle(Brushes.Chocolate, e.Bounds)
            End If
            If statusListBox.Items(e.Index).ToString().Contains("successfully") Or statusListBox.Items(e.Index).ToString().Contains("Verified") Then
                e.Graphics.FillRectangle(Brushes.LightBlue, e.Bounds)
            End If
            e.Graphics.DrawString(statusListBox.Items(e.Index).ToString(), e.Font, Brushes.Black, New System.Drawing.PointF(e.Bounds.X, e.Bounds.Y))
            e.DrawFocusRectangle()
        Catch ex As Exception
        End Try
    End Sub


    Dim SNbdata As New List(Of String)()
    ' Set True by the "IWR Number" path (TxtPanelID) just before it re-fires txtSerialNb_KeyDown with
    ' the resolved full datamatrix, so the "IWR-only stage" guard can tell a legitimate IWR-resolved
    ' entry apart from an operator scanning the full QR directly. Consumed & reset in txtSerialNb_KeyDown.
    Private ngIwrResolvedEntry As Boolean = False
    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        SerialNb = txtSerialNb.Text
        SL = txtSerialNb.Text
        Sn = txtSerialNb.Text
        If e.KeyCode = Keys.Enter Then
            ' Capture & clear the IWR-resolved-entry flag up front so a failed re-fire can never
            ' leave it set for the next scan (which would bypass the IWR-only stage guard).
            Dim ngIwrEntryThisScan As Boolean = ngIwrResolvedEntry
            ngIwrResolvedEntry = False
            If txtSerialNb.TextLength > 0 Then

                SNbdata = mySig.getSNbdata(txtSerialNb.Text)

                If SNbdata.Count = 0 Then
                    Dim snbtuple As Tuple(Of String, String) = mySig.GetInitoSubassemblyforstageout(txtSerialNb.Text)

                    If snbtuple IsNot Nothing AndAlso snbtuple.Item1 IsNot Nothing AndAlso snbtuple.Item1 <> "" Then
                        txtSerialNb.Text = snbtuple.Item1
                    End If

                End If

                If txtSerialNb.Text.Contains("/") Then
                    Dim Serialnumber As String = txtSerialNb.Text
                    Dim idx As Integer = Serialnumber.IndexOf("/"c)
                    Serialnumber = If(idx > -1, Serialnumber.Substring(0, idx), Serialnumber)

                    SNbdata = mySig.getSNbdata(Serialnumber)

                    If SNbdata.Count > 0 Then
                        If SNbdata(5).Contains("G10- GE SENSING EMEA") Then
                            txtSerialNb.Text = Serialnumber
                        End If
                    End If

                End If

                SNbdata = mySig.getSNbdata(txtSerialNb.Text)


                If mySig.getProgramSpecifics("FrmStageOut", "txtSerialNb_KeyDown", bookingStage, "none") Then
                    Dim traceid = mySig.getTraceIDForSlnb(txtSerialNb.Text)
                    If traceid > 0 Then
                        Dim msg = mySig.getPPLinkRemarks(traceid)
                        If msg <> "" Then
                            MessageBox.Show(msg & " These locations manually aligned , need to check with assembly diagram/Reference board", "Message from Pick And place", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End If
                End If

                If txtSerialNb.Text.Contains("/") Then
                    Dim Serialnumber As String = txtSerialNb.Text
                    Dim idx As Integer = Serialnumber.IndexOf("/"c)
                    Serialnumber = If(idx > -1, Serialnumber.Substring(0, idx), Serialnumber)

                    SNbdata = mySig.getSNbdata(Serialnumber)
                    If SNbdata.Count > 0 Then
                        If SNbdata(5).Contains("G10- GE SENSING EMEA") Then
                            txtSerialNb.Text = Serialnumber
                        End If
                    End If
                End If

                SNbdata = mySig.getSNbdata(txtSerialNb.Text)

                If SNbdata.Count <= 0 Then
                    MessageBox.Show("Scan Valid Serial Number")
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                ' --- Humidity Chamber gate: block stage-out while the board is still logged
                ' IN the chamber (no OUT scan yet in Tbl_HumidityChamberLog) ---
                If mySig.IsSerialInHumidityChamber(txtSerialNb.Text) Then
                    MessageBox.Show("Serial '" & txtSerialNb.Text & "' is currently IN the Humidity Chamber. Scan it OUT of the chamber before staging out.", "Humidity Chamber", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                ' --- Buyoff gate: product + stage listed on the Buyoff Process portal need this
                ' shift's buyoff first. markStageOut() re-checks it for the Save-button paths. ---
                If IsBlockedByBuyoff(txtSerialNb.Text) Then
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                ' --- Serial-suffix gate: at the first stage a suffix product's serial must already
                ' carry its MPN letter (backend traceability of the suffix part complete). ---
                If IsBlockedBySerialSuffix(txtSerialNb.Text) Then
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                ' --- Customer Approval gate (Thales / Trixell, PACK only) - early check on scan;
                ' markStageOut() re-checks it for the Save-button / data-matrix path. ---
                If IsPackBlockedByCustomerApproval(txtSerialNb.Text) Then
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                ' --- Failure-analysis gate (Lam Research, any FINAL VISUAL INSPECTION stage): every scan
                ' opens FrmFailureAnalysisBySerialNb; stage-out continues only once the serial is validated. ---
                If IsBlockedByFailureAnalysisValidation(txtSerialNb.Text, True) Then
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                'If mySig.getProgramSpecifics("FrmStageOut", "stageduplicateSNVerification", SNbdata(4), SNbdata(5)) And SNbdata.Count > 0 Then

                If SNbdata.Count > 0 Then
                    If cmbProducts.Text.StartsWith("T") And SNbdata(4).Contains("FINAL VISUAL INSPECTION") Then
                        If mySig.IsSNVerified(txtSerialNb.Text) <= 0 Then
                            MessageBox.Show("Serial Number Duplication verification is not completed")
                            txtSerialNb.Text = ""
                            Return
                        End If
                    End If
                End If


                'End If

                If mySig.getProgramSpecifics("FrmStageOut", "Rejectionflowsequence", "none", SNbdata(5)) And (SNbdata(4).Contains("MACHINE D1 WATER CLEANING 1") Or SNbdata(4).Contains("MACHINE D1 WATER CLEANING 2") Or SNbdata(4).Contains("MACHINE D1 WATER CLEANING 3")) Then

                    If mySig.IsCleaningSerialNumberLinked(txtSerialNb.Text, SNbdata(4)) = 0 Then
                        MessageBox.Show("Scanned Serial Number " & txtSerialNb.Text & " is not linked Kindly check")
                        Exit Sub
                    End If
                End If

                If cmbStage.Text.Contains("CHEMICAL CLEANING") Then
                    Dim chemModel2 As String = cmbProducts.Text
                    If chemModel2.Contains("(") Then chemModel2 = chemModel2.Substring(0, chemModel2.IndexOf("(")).Trim()
                    Dim chkDict As New Dictionary(Of String, String)
                    For Each kvp As KeyValuePair(Of String, String) In mySig.GetChemicalChecklistParams(chemModel2)
                        chkDict(kvp.Key) = kvp.Value
                    Next

                    ' --- Chemical checklist lock: no stage-out at chemical cleaning without an approved
                    ' checklist for this model in the last 8 hours (same rule GetChemicalChecklistParams applies) ---
                    If chkDict.Count = 0 Then
                        MessageBox.Show("No approved Chemical Checklist found for model '" & chemModel2 & "' in the last 8 hours." & vbCrLf &
                                        "Stage-out is not allowed until the checklist is approved.", "Chemical Checklist", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtSerialNb.Text = ""
                        Exit Sub
                    End If

                    For Each chkRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                        If chkRow.Cells("ParameterName").Value IsNot Nothing Then
                            Dim chkName As String = chkRow.Cells("ParameterName").Value.ToString()
                            If chkDict.ContainsKey(chkName) Then
                                chkRow.Cells("ParameterValue").Value = chkDict(chkName)
                            End If
                        End If
                    Next
                End If

                If (mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "Cleaningstageout", SNbdata(1), bookingStage)) Then
                    cleaningtext.Visible = True

                    boarcount.Visible = True

                    Using dvImpersonator As New dvImpersonator()
                        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
                        Dim panelnumber = mySig.GetpanelnumberforsSN(txtSerialNb.Text)

                        serialnumbersforapanelnumber = mySig.getserialNumbersAndLinkedPanelNumbers(cmbWoNb.SelectedValue)

                        Dim slNbsList As List(Of String) = mySig.GetCleaningSerialNumbers(txtSerialNb.Text, SNbdata(4))
                        'serialnumbersforapanelnumber(panelnumber)

                        Dim folderpath As String = mySig.GetSpecificReturnValue("FrmStageOut", "CleaningMachinepath", "LM1", "none")

                        If Not Environment.MachineName.ToUpper.Contains("CENG1MPC23") Then
                            folderpath = "C:\Users\yeswanthg\OneDrive - centum electronics\Desktop\New folder"
                            '"\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"
                        End If

                        Dim Days = mySig.GetSpecificReturnValue("FrmStageOut", "CleaningMachineDays", "LM1", "none")

                        ''= "\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"

                        'folderpath = "\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"

                        Dim filepath As String = ""
                        Dim overallLatestFile As FileInfo = Nothing
                        Dim filefound As Boolean = False

                        If IO.Directory.Exists(folderpath) Then
                            Dim directoryInfo As New IO.DirectoryInfo(folderpath)

                            'For Each item As String In slNbsList
                            '    For Each file In directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories)
                            '        If Now.Subtract(file.LastWriteTime).Hours < 900 Then
                            '            If file.Name.ToString.ToUpper().Contains(item.ToUpper()) Then
                            '                If overallLatestFile Is Nothing OrElse file.LastWriteTime > overallLatestFile.LastWriteTime Then
                            '                    overallLatestFile = file
                            '                    filefound = True
                            '                End If
                            '            End If
                            '        End If
                            '    Next
                            'Next

                            Dim allTxtFiles As IEnumerable(Of FileInfo) =
                            directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories).
                                Where(Function(f) f.LastWriteTime >= DateAdd(DateInterval.Day, -Convert.ToInt32(Days), Now))


                            Dim todayFileCount As Integer = allTxtFiles.Count(Function(f) f.LastWriteTime.Date = Today)

                            Dim slnbgroupedcount As Integer = mySig.getcleaningboardcleaningcount()

                            boarcount.Text = Convert.ToString(slnbgroupedcount) & "-" & Convert.ToString(todayFileCount)


                            For Each item As String In slNbsList
                                Dim match =
                                    allTxtFiles.
                                        Where(Function(f) f.Name.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0).
                                        OrderByDescending(Function(f) f.LastWriteTime).
                                        FirstOrDefault()

                                If match IsNot Nothing Then
                                    ' Update the global latest file
                                    If overallLatestFile Is Nothing OrElse match.LastWriteTime > overallLatestFile.LastWriteTime Then
                                        overallLatestFile = match
                                    End If
                                    filefound = True
                                End If
                            Next

                            If filefound Then
                                filepath = overallLatestFile.FullName
                                filefound = True
                            End If
                            Dim islatestfile As Boolean = False

                            'If Not filefound Then
                            '    Dim latestFile = directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories) _
                            '  .OrderByDescending(Function(f) f.LastWriteTime) _
                            '  .FirstOrDefault()

                            '    If latestFile IsNot Nothing Then
                            '        filepath = latestFile.FullName
                            '        filefound = True
                            '        islatestfile = True
                            '    End If
                            'End If

                            Dim datetimelist As List(Of String) = mySig.getdatetimeforcleaningserialnumber(txtSerialNb.Text, SNbdata(4))

                            Dim dataDictionary As New Dictionary(Of String, String)
                            If filefound Then
                                Dim lines() As String = File.ReadAllLines(filepath)
                                Dim headers() As String = lines(0).Split(","c)
                                Dim values() As String = lines(1).Split(","c)

                                For i As Integer = 0 To headers.Length - 1
                                    Dim snbdatetime As String = ""
                                    Dim parametertime As String = ""
                                    If datetimelist.Count > 0 Then
                                        snbdatetime = datetimelist(0)
                                        parametertime = datetimelist(1)
                                    End If

                                    If islatestfile Then
                                        If headers(i).Trim().Equals("Date", StringComparison.OrdinalIgnoreCase) Then
                                            values(i) = snbdatetime.Trim()
                                        ElseIf headers(i).Trim().Equals("Time", StringComparison.OrdinalIgnoreCase) Then
                                            values(i) = parametertime.Trim()
                                        End If
                                    End If

                                    dataDictionary(headers(i).Trim()) = values(i).Trim()
                                Next
                            End If



                            'Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()

                            'If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
                            'If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))


                            'For Each kvp As KeyValuePair(Of String, String) In dataDictionary
                            '    Dim newRow As DataRow = dt.NewRow()
                            '    newRow("ParameterName") = kvp.Key
                            '    'newRow("ParameterValue") = kvp.Value
                            '    dt.Rows.Add(newRow)
                            'Next

                            'Me.OperationParametersListDataGridView.DataSource = dt
                            'Me.DataSetPPC.OperationParametersList.Merge(dt)

                            For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                                Dim paramName As String = row.Cells("ParameterName").Value.ToString()

                                If paramName.Contains("Barcode") Then
                                    row.Cells("ParameterValue").Value = txtSerialNb.Text
                                    Continue For
                                ElseIf paramName.Contains("User Name") Then
                                    row.Cells("ParameterValue").Value = "--"
                                    Continue For
                                End If

                                If dataDictionary.ContainsKey(paramName) Then
                                    row.Cells("ParameterValue").Value = dataDictionary(paramName)
                                End If
                            Next

                            ' Thales chemical checklist + approvals (CentumEMS) - separate value mapping block.


                        End If
                        Dim woOpSlNbIdStageIn As Long = mySig.getWoOpSerialNbIdForASerialNb(CLng(cmbStage.SelectedValue), txtSerialNb.Text)


                        'Dim rejectionFlowId As Long = mySig.GetRejectionFlowId(txtSerialNb.Text)

                        Dim rejectionFlowId As Long = 0
                        If SNbdata(6).Contains("[") Then
                            rejectionFlowId = mySig.GetRejectionFlowId(txtSerialNb.Text)
                        End If

                        mySig.IsStageInDoneForRejectionFlow(rejectionFlowId)
                        If SNbdata(6).Contains("[") Then
                            If rejectionFlowId > 0 And mySig.IsStageInDoneForRejectionFlow(rejectionFlowId) Then
                                If Not (filefound And cmbWoNb.Text <> "") And (OperationParametersListDataGridView.Rows.Count > 2) Then
                                    MessageBox.Show("Cleaning machine data is not found for Serial Number " & txtSerialNb.Text, "Warnng", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    addStatus("Cleaning machine data is not found for Serial Number " & txtSerialNb.Text, True)
                                    addStatus(folderpath, True)
                                    txtSerialNb.Text = ""
                                    Exit Sub
                                End If
                            End If
                        ElseIf Not SNbdata(6).Contains("[") Then
                            If (cmbPassFail.Text = "Pass" And OperationParametersListDataGridView.Visible = True) Or (woOpSlNbIdStageIn > 0 And OperationParametersListDataGridView.Visible = True) Then
                                If Not filefound AndAlso cmbWoNb.Text <> "" Then
                                    If OperationParametersListDataGridView.Rows.Count <= 2 Then
                                        MessageBox.Show("Cleaning machine data is not found for Serial Number " & txtSerialNb.Text, "Warnng", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        addStatus("Cleaning machine data is not found for Serial Number " & txtSerialNb.Text, True)
                                        addStatus(folderpath, True)
                                        txtSerialNb.Text = ""
                                        Exit Sub
                                    End If
                                End If
                            End If
                        End If
                    End Using

                End If

                If mySig.getProgramSpecifics("FrmStageout", "SelectiveSolderingData", SNbdata(5), bookingStage) Then
                    If OperationParametersListDataGridView.Visible = True Then

                        Dim line As String = ""
                        Dim selectedSelectiveLine As String = ""
                        For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows

                            Dim paramName As String = row.Cells("ParameterName").Value.ToString()
                            Dim cellValue = If(row.Cells("ParameterValue").Value, "").ToString()
                            Dim paramValue As String = If(cellValue = "", " ", cellValue)

                            If paramValue.ToUpper().Contains("LINE") And paramValue <> "" Then
                                If paramValue = "Selective Line 4" Then
                                    selectedSelectiveLine = paramValue
                                    Exit For
                                ElseIf paramValue = "Selective Line 5" Then
                                    selectedSelectiveLine = paramValue
                                    Exit For
                                End If
                            End If
                        Next

                        ' --- Selective Line qualification: block BEFORE fetching parameter details if the board's line is not approved for this product ---
                        If selectedSelectiveLine <> "" AndAlso Not String.IsNullOrWhiteSpace(cmbWoNb.Text) Then
                            Dim allowedSelectiveLines As String = mySig.GetSelectiveLineForWoNb(cmbWoNb.Text)
                            If Not String.IsNullOrWhiteSpace(allowedSelectiveLines) Then
                                Dim selNorm As String = selectedSelectiveLine.ToUpper().Replace("SELECTIVE", "").Replace("LINE", "").Replace("-", "").Replace(" ", "").Trim()
                                Dim matched As Boolean = False
                                For Each ln As String In allowedSelectiveLines.Split(";"c)
                                    If ln.ToUpper().Replace("SELECTIVE", "").Replace("LINE", "").Replace("-", "").Replace(" ", "").Trim() = selNorm Then
                                        matched = True
                                        Exit For
                                    End If
                                Next
                                If Not matched Then
                                    MessageBox.Show("This product is qualified only for: " & allowedSelectiveLines & "." & vbCrLf & vbCrLf &
                                                    "The board was processed on '" & selectedSelectiveLine & "'." & vbCrLf & vbCrLf &
                                                    "Stage-out NOT done. Contact Quality to verify.", "Selective Line", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    addStatus("Stage-out blocked: " & selectedSelectiveLine & " not qualified for this product (allowed: " & allowedSelectiveLines & ")", True)
                                    txtSerialNb.Text = ""
                                    Exit Sub
                                End If
                            End If
                        End If
                        ' --- end Selective Line check ---

                        ' Qualified (or unrestricted) -> now fetch the parameter details for the detected line
                        If selectedSelectiveLine = "Selective Line 4" Then
                            Getseletiveline4parameters()
                        ElseIf selectedSelectiveLine = "Selective Line 5" Then
                            Getselectivesolderingline5parameters()
                        End If
                    End If
                End If


                If txtprintserialnumber.Visible = True Then
                    txtprintserialnumber.Text = txtSerialNb.Text
                End If

                If cmbPassFail.Text = "Pass" Then
                    If mySig.getProgramSpecifics("FrmStageout", "ServicetagEnabled", SNbdata(5), bookingStage) And bookingStage.Contains("SERVICABILITY TAG") Then
                        btnchooseFile.Visible = True
                        txtfileupload.Visible = True
                        btnPrint.Visible = True
                        txtprintserialnumber.Visible = True

                        If mySig.CheckServiceTagExists(txtSerialNb.Text) <> "" Then
                            If OperationParametersListDataGridView.Visible = True Then
                                For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                                    Dim paramName As String = row.Cells("ParameterName").Value.ToString()
                                    Dim cellValue = If(row.Cells("ParameterValue").Value, "").ToString()
                                    If paramName.Contains("TAG Number") Then
                                        row.Cells("ParameterValue").Value = mySig.CheckServiceTagExists(txtSerialNb.Text)
                                    End If
                                Next
                            End If
                        Else
                            MessageBox.Show("Servicability Tag is Missing", "Sigma Ems", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            txtSerialNb.Text = ""
                            Exit Sub
                        End If
                    End If
                End If

                If cmbWoNb.Text <> "" Then
                    If (mySig.IsProjectBlocked(SNbdata(5), SNbdata(4))) Then
                        MessageBox.Show($"Auto Sigma is Blocked for Stage {cmbStage.Text} due to continuous Failures.Please Contact Testing Engineer")
                        txtSerialNb.Clear()
                        Exit Sub
                    End If

                End If



                'If mySig.getProgramSpecifics("FrmStageout", "SelectiveSolderingData", SNbdata(5), bookingStage) Then

                '    Dim dataDictionary As New Dictionary(Of String, String)

                '    Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()

                '    Using dvImpersonator As New dvImpersonator()
                '        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)


                '        Dim folderPath As String = mySig.GetSpecificReturnValue("FrmStageOut", "SelectiveSolderingPath", "LM1", "none")

                '        If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
                '        If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))

                '        Dim requiredKey As String = "Solder temperature Soldering module 1 - Solder pot 1"

                '        Dim chosenFile As String = Nothing
                '        Dim dict As Dictionary(Of String, String) = Nothing

                '        If OperationParametersListDataGridView.Visible = True AndAlso OperationParametersListDataGridView.Rows.Count > 5 Then
                '            Dim allFiles = Directory.EnumerateFiles(folderPath, "*.xml").
                '            OrderByDescending(Function(f) File.GetLastWriteTimeUtc(f))

                '            For Each file In allFiles
                '                Dim doc As XDocument = XDocument.Load(file)

                '                Dim tempDict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

                '                For Each el In doc...<LoetProtElement>
                '                    Dim name As String = CStr(el.@LoetProtElementName)
                '                    Dim value As String = CStr(el.@LoetProtElementIstwert)

                '                    If Not String.IsNullOrWhiteSpace(name) Then
                '                        tempDict(name) = value
                '                    End If
                '                Next

                '                ' Check if this file has the required parameter
                '                If tempDict.ContainsKey(requiredKey) Then
                '                    dict = tempDict
                '                    chosenFile = file
                '                    Exit For
                '                End If
                '            Next
                '        End If





                '        'Dim result As New Dictionary(Of String, String)


                '        'Dim latestFile As String = Nothing
                '        'Dim latestTime As DateTime = DateTime.MinValue

                '        'For Each file As String In Directory.EnumerateFiles(folderPath, "*.xml")
                '        '    Dim writeTime = System.IO.File.GetLastWriteTimeUtc(file)
                '        '    If writeTime > latestTime Then
                '        '        latestTime = writeTime
                '        '        latestFile = file
                '        '    End If
                '        'Next

                '        'Dim doc As XDocument = XDocument.Load(latestFile)

                '        'Dim dict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

                '        'For Each el In doc...<LoetProtElement>
                '        '    Dim name As String = CStr(el.@LoetProtElementName)
                '        '    Dim value As String = CStr(el.@LoetProtElementIstwert)

                '        '    If Not String.IsNullOrWhiteSpace(name) Then
                '        '        dict(name) = value
                '        '    End If
                '        'Next

                '        For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                '            Dim paramName As String = row.Cells("ParameterName").Value.ToString()

                '            If dict.ContainsKey(paramName) Then

                '                row.Cells("ParameterValue").Value = dict(paramName)

                '                If row.Cells("ParameterValue").Value = "" Then
                '                    row.Cells("ParameterValue").Value = "-"
                '                End If

                '            End If
                '        Next

                '    End Using

                'End If



                If mySig.ISFQAEnabled(SNbdata(0), SNbdata(4)) > 0 And bookingStage = "FINAL VISUAL INSPECTION" And SNbdata.Count > 0 Then
                    MessageBox.Show("Please use FQA Check List Window To stage out Final Visual Inspection")
                    txtSerialNb.Text = ""
                    Return
                End If

                If cmbStage.Text.Contains("RFID PROGRAMMING") And mySig.getProgramSpecifics("FrmStageOut", "Enable QR RFID PROGRAMMING", "yes", "none") Then
rescanqr:
                    Dim scannedSn As String = txtSerialNb.Text
                    Dim pnoMatch = System.Text.RegularExpressions.Regex.Match(scannedSn, "PNO\s+([\w\-]+)")
                    Dim pnoValue As String = If(pnoMatch.Success, pnoMatch.Groups(1).Value, "")

                    Dim fixedPart As String
                    Select Case pnoValue
                        Case "188256-201" ' ESU
                            fixedPart = "UIC 1/ICC 851762/PDT EDGE_SWITCH_UNIT,ODC/CNT IN"
                        Case "188256-301" ' ESU
                            fixedPart = "UIC 1/ICC 851762/PDT EDGE_SWITCH_UNIT,ODC/CNT IN"
                        Case "188258-201" ' LAIC
                            fixedPart = "UIC 1/ICC 851762/PDT LAIC,ODC/CNT IN"
                        Case "188254-201" ' ARINC_RACK
                            fixedPart = "UIC 1/ICC 851779/PDT RACK,ODC/CNT IN"
                        Case "188254-301" ' ARINC_RACK
                            fixedPart = "UIC 1/ICC 851779/PDT RACK,ODC/CNT IN"
                        Case Else ' DC_POWER_SUPPLY_BOX (default)
                            fixedPart = "UIC 1/ICC 901490/PDT DC_POWER_SUPPLY_BOX,DCPS3"
                    End Select

                    Dim qrcodestring As String = scannedSn.Substring(0, scannedSn.IndexOf("REV")) & fixedPart & "/" & scannedSn.Split("/")(0).Replace("PNO", "PNR")
                    Dim qrcoder As New FormQRCoder(qrcodestring)
                    qrcoder.ShowDialog()
                    Dim result = MessageBox.Show("Was The Programming Successfull", "conformation", MessageBoxButtons.YesNoCancel)
                    If result = DialogResult.No Then
                        cmbPassFail.SelectedIndex = 1
                    ElseIf result = DialogResult.Yes Then
                        cmbPassFail.SelectedIndex = 0
                    ElseIf result = DialogResult.Cancel Then
                        GoTo rescanqr
                    End If
                End If

                'txtSerialNb.Text = UCase(txtSerialNb.Text)
                If txtSerialNb.Text = "PASS" Then 'Option provided to scan a bar code to select Pass instead of manual selection for each serial number in FVI stage
                    cmbPassFail.SelectedIndex = 0
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                'Dim BlockedSerialNb As DataTable
                'BlockedSerialNb = mySig.BlockedSerialNbWIP(SerialNb, cmbStage.Text)
                'If BlockedSerialNb.Rows.Count > 0 Then
                '    MsgBox("The Serial Number " & Sn.ToString() & "is blocked.Please contact Quality team.")
                '    addStatus("Serial number '" & Sn.ToString() & "' is blocked. Please contact Quality team", True)
                '    txtSerialNb.Text = ""
                '    Exit Sub
                'End If

                'Stage Skipping Opererition for ionic START
                'Dim ProductName As New DataTable
                ' ProductName = mySig.ProductNameFromSerailNo(Sn.ToString())
                'If ProductName.Rows.Count > 0 Then
                '    If ProductName.Rows(0)("ProductCode").ToString().Contains("A05") Then
                '        Dim ind As Integer
                ' '        Dim StagesList As DataTable = New DataTable()
                'StagesList = mySig.GetOperationStageForSerialNo(Sn.ToString())
                '        For i As Integer = 0 To StagesList.Rows.Count - 1
                '            Dim StagesListArray() As String = Split(StagesList.Rows(i)("OperationName").ToString(), "-")
                '            If StagesListArray(1) = "IONIC CONTAMINATION TEST" Then
                '                ind = i - 1
                '            End If
                '        Next
                '        Dim PrevStage As String = StagesList.Rows(ind)("OperationName").ToString()
                '        Dim exist As DataTable = New DataTable()
                '        exist = mySig.PassTestBoardDetails_Exist(Sn.ToString())
                '        If exist.Rows.Count > 0 Then
                '            Dim stagename() As String = Split(exist.Rows(0)("PrevStage"), "-")
                '            If (exist.Rows(0)("SerialNo") = Sn.ToString And exist.Rows(0)("Status") = 0) Then
                '                If Not stagename(1) = bookingStage Then
                '                    MsgBox("This Board Needs To go through Cleaning stage-(Prior IONIC CONTAMINATION TEST) Then Before Proceeding")
                '                    addStatus("This " + Sn.ToString() + " Board Needs To go through Cleaning stage-(Prior IONIC CONTAMINATION TEST) Before Proceeding", False)
                '                    Exit Sub
                '                End If
                '            End If
                '            If exist.Rows(0)("PrevStage") = PrevStage.ToString() Then
                '                If exist.Rows(0)("SerialNo") = Sn.ToString Then
                '                    mySig.UpdateWipStage(Sn.ToString(), PrevStage.ToString())
                '                    mySig.PasstestboardStatusChange(Sn.ToString())
                '                End If
                '            End If
                '        End If
                '    End If
                'End If
                'Stage Skipping Opererition for ionic END 

                'Locking Stage In Sigmal

                'Dim TouchExpDate As DataTable = New DataTable()
                'If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                '    If cmbStage.Text.Contains("TOUCH UP") Then
                '        TouchExpDate = mySig.ExpDatefortouchup(txtSerialNb.Text)
                '        If TouchExpDate.Rows(0)("Expdatetime") < Now Then
                '            MsgBox("30 Min Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                '            addStatus("30 Min Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                '            Exit Sub
                '        End If
                '        Exit Sub
                '    End If
                '    Exit Sub
                'End If


                ' This is a control to check the operator is doing multiple inspection stages .
                Dim isinspectiondone As Integer = mySig.IsInspectiondonebyuser(txtSerialNb.Text, currentUserName)

                Dim CaninspectionStages As New List(Of String)({"POST LOAD INSPECTION", "POST LOAD INSPECTION 1", "POST LOAD INSPECTION 2", "POST LOAD INSPECTION 3", "POST LOAD INSPECTION 4", "POST LOAD INSPECTION 5", "POST LOAD INSPECTION 6"})


                'If Not CaninspectionStages.Contains(SNbdata(4)) And isinspectiondone > 0 Then
                '    MessageBox.Show("The current Operator " & currentUserName & " has already inspected the board. Please proceed with the stage-out process using a different Operator.")
                '    txtSerialNb.Text = " "
                '    Exit Sub
                'End If

                If cmbWoNb.Text <> "" And ((cmbWoNb.Text.Contains("ECN") Or cmbWoNb.Text.Contains("ESC"))) And SNbdata(4).Contains("FINAL VISUAL INSPECTION") And Not mySig.getProgramSpecifics("FrmStageOut", "RemovePQEFileRequired", cmbWoNb.Text, "none") Then
                    'Dim directoryInfo As New IO.DirectoryInfo(txtResultFilesPath.Text)

                    Dim wodata = mySig.getworkorderdata(cmbWoNb.Text)

                    Dim ta As New SigmaEmsDataSet1TableAdapters.PQEFileApprovalTableAdapter()

                    Dim count As Integer = CInt(ta.workordercount(cmbWoNb.Text))


                    If (wodata(5).ToUpper().Contains("EXT")) And count > 0 Then

                        If mySig.isFPIApprovedforECNworkroder(cmbWoNb.Text) = 0 Then
                            MessageBox.Show("ECN workorder-" & cmbWoNb.Text & " Product Quality Approval is Pending")
                            txtSerialNb.Text = ""
                            Exit Sub
                        End If

                        'If mySig.CheckWorkorderStatus(cmbWoNb.Text) <> 0 And mySig.CheckWorkorderStatus(cmbWoNb.Text) = 1 Then

                        '    MessageBox.Show("ECN workorder-" & cmbWoNb.Text & " Product Quality Approval is Pending")
                        '    txtSerialNb.Text = ""
                        '    Exit Sub

                        'ElseIf mySig.CheckWorkorderStatus(cmbWoNb.Text) = 2 Then
                        '    Dim basePath As String = "\\centumfs\EMS\FUNCTIONS\QUALITY\ALL PQE'S 2023 & 2024\ECN - FPI Report"
                        '    Dim folderToCheck As String = cmbWoNb.Text
                        '    Dim fullPath As String = System.IO.Path.Combine(basePath, folderToCheck)

                        '    If Not Directory.Exists(fullPath) Then
                        '        MessageBox.Show("PQE Files are not Found for workorder " & cmbWoNb.Text, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        '        txtSerialNb.Text = ""
                        '        Exit Sub
                        '    Else
                        '        Dim files = Directory.GetFiles(fullPath)
                        '        If Not files.Length > 0 Then
                        '            MessageBox.Show("PQE Files are not Found for workorder " & cmbWoNb.Text, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        '            txtSerialNb.Text = ""
                        '            Exit Sub
                        '        End If
                        '    End If
                        'End If

                    End If

                    If cmbWoNb.Text.Contains("ESC") And count > 0 Then
                        If mySig.isFPIApprovedforECNworkroder(cmbWoNb.Text) = 0 Then
                            MessageBox.Show("ESC workorder- " & cmbWoNb.Text & " Product Quality Approval is Pending")
                            Exit Sub
                        End If
                    End If

                End If

                Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
                If woNb Is Nothing Then
                    addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If



                Dim currentwipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)

                Dim checkstagebooking As Boolean = True

                If currentwipstage.Contains("[") Then
                    Dim stage = currentwipstage.Substring(0, currentwipstage.IndexOf("[")).Trim()

                    stage = stage.Split("-")(1)
                    Dim lockedhours = mySig.getlockedHours(productId_d, stage)
                    If lockedhours = 0 Then
                        checkstagebooking = False
                    End If

                End If

                Dim Lockoutdatetime = mySig.getLockedOutdateTime(productId_d, SerialNb, bookingStage)
                Dim lockhour = mySig.getlockedHours(productId_d, bookingStage)
                Dim diffhours = DateDiff(DateInterval.Hour, Lockoutdatetime, Now)

                If checkstagebooking Then
                    If Lockoutdatetime <> DateTime.MinValue Then
                        If DateDiff(DateInterval.Hour, Lockoutdatetime, Now) >= lockhour Then
                            Dim lockrelease As DataTable
                            lockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
                            If lockrelease.Rows.Count = 0 Then
                                addStatus("Stage booking not allowed for serial number " & txtSerialNb.Text & " because stage out is being done in more than the maximum operation timing specified for this operation", True)
                                txtSerialNb.Text = ""
                                Exit Sub
                            End If
                        End If
                    End If
                End If



                Dim BlockedSerialNbs As DataTable
                BlockedSerialNbs = mySig.BlockedSerialNbsForPreBakking(Sn.ToString())
                If BlockedSerialNbs.Rows.Count > 0 Then

                    MsgBox("The Serial Number " & Sn.ToString() & "is blocked for PreBakking.Please contact Quality team.")
                    addStatus("Serial number '" & Sn.ToString() & "' is blocked for PreBakking. Please contact Quality team", True)
                    txtSerialNb.Clear()
                    Exit Sub
                End If

                If cmbStage.Text.Contains("MANUAL SOLDERING") And cmbProducts.Text.Contains("TR163641949") Then
                    Dim UnblockedSerialNos As DataTable = New DataTable()
                    UnblockedSerialNos = mySig.UnBlockedSerialNbsForPreBakking(Sn.ToString())
                    If UnblockedSerialNos.Rows.Count > 0 Then
                        Dim UnBlockedate As DateTime = UnblockedSerialNos.Rows(0)("Unblockeddate")
                        Dim UnBlockedDateTime As DateTime = UnBlockedate.AddDays(30)
                        If Not UnBlockedDateTime.Subtract(Now).TotalMinutes > 0 Then
                            mySig.InsertFgBlockedSerialNumbersForPreBakking(Sn.ToString(), cmbStage.Text.ToString())
                            BackColor = Color.Red
                            MsgBox("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering. Please contact Quality")
                            addStatus("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering . Please contact Quality.", False)
                            BackColor = SystemColors.Control
                            txtSerialNb.Clear()
                            Exit Sub
                        End If
                    Else
                        Dim AOIStageINtable As DataTable = New DataTable()
                        AOIStageINtable = mySig.GetAOIINDate(Sn.ToString())
                        If AOIStageINtable.Rows.Count > 0 Then
                            Dim AOIstageidate As DateTime = AOIStageINtable.Rows(0)("OutDateTime")
                            Dim AOIinExpiryDatetime As DateTime = AOIstageidate.AddDays(30)
                            If Not AOIinExpiryDatetime.Subtract(Now).TotalMinutes > 0 Then
                                mySig.InsertFgBlockedSerialNumbersForPreBakking(Sn.ToString(), cmbStage.Text.ToString())
                                BackColor = Color.Red
                                MsgBox("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering. Please contact Quality")
                                addStatus("The Serial Number " & Sn.ToString() & " 30 Days has being expired.So,Must complete Pre Baking to do Soldering . Please contact Quality.", False)
                                BackColor = SystemColors.Control
                                txtSerialNb.Clear()
                                Exit Sub
                            End If
                        End If
                    End If

                End If


                'If cmbStage.Text.Contains("TOUCH UP") And cmbProducts.Text.Contains("ABB") Then
                '        Dim touchup As DataTable
                '        touchup = mySig.TouchUpLock(Sn.ToString())
                '        If touchup.Rows.Count > 0 Then
                '            If touchup.Rows(0)("InDateTime").ToString() <> "" Then
                '                Dim TouchUpStagIn As DateTime = touchup.Rows(0)("InDateTime")
                '                Dim TouchUpExpiryDate As DateTime = TouchUpStagIn.AddMinutes(30)
                '                If Not TouchUpExpiryDate.Subtract(Now).TotalMinutes > 0 Then
                '                    BackColor = Color.Red
                '                    MsgBox("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality")
                '                    addStatus("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality", False)
                '                    BackColor = SystemColors.Control
                '                    txtSerialNb.Clear()
                '                    Exit Sub
                '                End If
                '            End If
                '        End If
                '    End If

#Region "Touchup Lock"

                If cmbStage.Text.Contains("TOUCH UP") And cmbProducts.Text.Contains("ABB") Then
                    Dim Pid As New DataTable
                    Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                    Dim ProductCode As String = Pid.Rows(0)("ProductCode")
                    Dim Chemistry As DataTable = New DataTable()
                    Chemistry = mySig.GetProductCodeChem(ProductCode)
                    Dim CountChemestry = Chemistry.Rows.Count
                    If CountChemestry > 0 Then
                        Try
                            Dim Chem As String = Chemistry.Rows(0)("Chemestry")
                            If (Chem = "Leaded Clean" Or Chem = "Lead Free Clean") Then
                                Dim touchup As DataTable
                                touchup = mySig.TouchUpLock(Sn.ToString())
                                If touchup.Rows.Count > 0 Then
                                    If touchup.Rows(0)("InDateTime").ToString() <> "" Then
                                        Dim TouchUpStagIn As DateTime = touchup.Rows(0)("InDateTime")
                                        Dim TouchUpExpiryDate As DateTime = TouchUpStagIn.AddMinutes(30)
                                        If Not TouchUpExpiryDate.Subtract(Now).TotalMinutes > 0 Then
                                            BackColor = Color.Red
                                            MsgBox("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality")
                                            addStatus("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality", False)
                                            BackColor = SystemColors.Control
                                            txtSerialNb.Clear()
                                            Exit Sub
                                        End If
                                    End If
                                End If
                            End If
                        Catch ex As Exception
                            MsgBox("Please contact Product Engineer to maintain chemistry Clean/No Clean")
                            txtSerialNb.Clear()
                            Exit Sub
                        End Try
                    End If
                End If
#End Region
                'If cmbStage.Text.Contains("MANUAL SOLDERING") And cmbProducts.Text.Contains("ABB") And Not cmbProducts.Text.Contains("_NC") Then
                '    Dim touchup As DataTable
                '    touchup = mySig.Lockmanualsoldering(Sn.ToString())
                '    If touchup.Rows.Count > 0 Then
                '        If touchup.Rows(0)("InDateTime").ToString() <> "" Then
                '            Dim TouchUpStagIn As DateTime = touchup.Rows(0)("InDateTime")
                '            Dim TouchUpExpiryDate As DateTime = TouchUpStagIn.AddMinutes(30)
                '            If Not TouchUpExpiryDate.Subtract(Now).TotalMinutes > 0 Then
                '                BackColor = Color.Red
                '                MsgBox("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality")
                '                addStatus("The Serial Number " & Sn.ToString() & " 30 minutes time has being expired. Please contact Quality", False)
                '                BackColor = SystemColors.Control
                '                txtSerialNb.Clear()
                '                Exit Sub
                '            End If
                '        End If
                '    End If
                'End If


                'Start of The Locking Stage In Sigma
                Dim datalockrelease As DataTable
                datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
                If datalockrelease.Rows.Count = 0 Then

#Region "Operation Locking"
                    If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then

                        Dim ProdID As String = 0
                        Dim WorkOID As String = 0
                        Dim LockedOperation As String = 0
                        Dim Flag As Integer = 0
                        Dim ExpDateTime As DataTable = New DataTable()
                        mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                        Dim LockedDB As DataTable = New DataTable()
                        LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                        If LockedDB.Rows.Count > 0 Then
                            If LockedDB.Rows.Count > 0 Then
                                For j As Integer = 0 To LockedDB.Rows.Count - 1
                                    If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                        Flag = 1
                                        LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                    End If
                                Next
                            End If

                            If Flag = 1 Then
                                Dim Pid As New DataTable
                                Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                If ExpDateTime.Rows.Count = 0 Then
                                    MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                    addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                    txtSerialNb.Clear()
                                    Exit Sub
                                End If

                                Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                                If wipstage.Contains("[") And wipstage.Contains("]") Then
                                    Dim ReworkLock As New DataTable
                                    ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ReworkLock.Rows.Count > 0 Then
                                        Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                        Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                        If RDatediff > RLockedHours Then
                                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                            MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                            addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                            txtSerialNb.Clear()
                                            Exit Sub
                                        End If
                                        GoTo Jump
                                    End If
                                End If

                                Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                If Datediff > LockedHours Then
                                    mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                    MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                    addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                    txtSerialNb.Clear()
                                    Exit Sub
                                End If
                            End If

                        End If
Jump:
                    End If
#End Region
                Else
                    If datalockrelease.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
                    Else
#Region "Operation Locking"
                        If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                            Dim ProdID As String = 0
                            Dim WorkOID As String = 0
                            Dim LockedOperation As String = 0
                            Dim Flag As Integer = 0
                            Dim ExpDateTime As DataTable = New DataTable()
                            mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                            Dim LockedDB As DataTable = New DataTable()
                            LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                            If LockedDB.Rows.Count > 0 Then
                                If LockedDB.Rows.Count > 0 Then
                                    For j As Integer = 0 To LockedDB.Rows.Count - 1
                                        If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                            Flag = 1
                                            LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                        End If
                                    Next
                                End If
                                If Flag = 1 Then
                                    Dim Pid As New DataTable
                                    Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                    ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ExpDateTime.Rows.Count = 0 Then
                                        MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                        addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                        txtSerialNb.Clear()
                                        Exit Sub
                                    End If


                                    Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                                    If wipstage.Contains("[") And wipstage.Contains("]") Then
                                        Dim ReworkLock As New DataTable
                                        ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                        If ReworkLock.Rows.Count > 0 Then
                                            Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                            Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                            If RDatediff > RLockedHours Then
                                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                                MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                                addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                                txtSerialNb.Clear()
                                                Exit Sub
                                            End If
                                            GoTo Jump1
                                        End If
                                    End If

                                    Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                    Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                    If Datediff > LockedHours Then
                                        mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                        MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                        addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                        txtSerialNb.Clear()
                                        Exit Sub
                                    End If
                                End If
                            End If
Jump1:
                        End If
#End Region
                    End If
                End If
                'End of The Locking Stage In Sigma
                If cmbProducts.Text.Contains("IN1") Then
                    If txtSerialNb.Text.Contains("(") And cmbStage.Text.Contains("LABEL PLACEMENT") Then
                        Dim matches As MatchCollection = Regex.Matches(txtSerialNb.Text, "\((\d+)\)([^\(]+)")
                        Dim iWRNumber As String = matches(1).Groups(2).Value
                        If mySig.getWipStageForASerialNb(mySig.getParentSerialNumberForSubAssemblySerialNumber(iWRNumber)) <> "Closed" Then
                            addStatus("The Main board serial number has not completed FQA", True)
                            Return
                        End If
                    End If
                End If

                '--- Inito NG kit: main-board-Closed gate at KIT IDENTIFICATION -------------------
                ' When the full FG datamatrix is scanned at kitting, pull its IWR (the (21) value),
                ' resolve the main board married to that IWR, and only allow stage-out if the MB is
                ' Closed. Gated to the NG kit/FG products so no other IN1 product is affected.
                If cmbStage.Text.Contains("KIT IDENTIFICATION") Then
                    Dim ngKitCode As String = cmbProducts.Text.ToUpper()
                    If ngKitCode.Contains("IN1NG000-020_A") OrElse ngKitCode.Contains("IN1NG000-031_A") OrElse
                       ngKitCode.Contains("IN1NG000-021_D") OrElse ngKitCode.Contains("IN1NG000-037_A") OrElse
                       ngKitCode.Contains("IN1NG000-038_A") Then
                        Dim iwrNb As String = InitoExtract21(txtSerialNb.Text)
                        Dim mbSerial As String = mySig.getParentSerialNumberForSubAssemblySerialNumber(iwrNb)
                        If String.IsNullOrEmpty(mbSerial) Then
                            addStatus("No main board is linked to IWR '" & iwrNb & "'. Stage out blocked.", True)
                            MsgBox("No main board is linked to IWR " & iwrNb & ".", MsgBoxStyle.Exclamation)
                            txtSerialNb.Clear()
                            Return
                        End If
                        If mySig.getWipStageForASerialNb(mbSerial) <> "Closed" Then
                            addStatus("Main board '" & mbSerial & "' (IWR " & iwrNb & ") is not Closed. Stage out blocked.", True)
                            MsgBox("Main board " & mbSerial & " has not completed FQA (not in Closed state).", MsgBoxStyle.Exclamation)
                            txtSerialNb.Clear()
                            Return
                        End If
                        addStatus("Main board " & mbSerial & " (IWR " & iwrNb & ") Verified Closed.", False)
                    End If
                End If

                '--- Inito NG: IWR-only stages (LABEL PLACEMENT 1 onwards) ------------------------
                ' From LABEL PLACEMENT 1 the unit is boxed, so the FG QR is not reachable - stage-out
                ' must be done via the "IWR Number" option (which resolves the datamatrix internally,
                ' setting ngIwrResolvedEntry). A full QR scanned directly into the serial field here is
                ' rejected. (ngIwrEntryThisScan was captured & the flag reset at the top of this handler.)
                If Not ngIwrEntryThisScan AndAlso txtSerialNb.Text.Contains("(21)") Then
                    Dim ngIwrOnlyCode As String = cmbProducts.Text.ToUpper()
                    If ngIwrOnlyCode.Contains("IN1NG000-020_A") OrElse ngIwrOnlyCode.Contains("IN1NG000-031_A") OrElse
                       ngIwrOnlyCode.Contains("IN1NG000-021_D") OrElse ngIwrOnlyCode.Contains("IN1NG000-037_A") OrElse
                       ngIwrOnlyCode.Contains("IN1NG000-038_A") Then
                        If cmbStage.Text.Contains("LABEL PLACEMENT 1") OrElse cmbStage.Text.Contains("KIT BOX - IWR PACKING") OrElse
                           cmbStage.Text.Contains("FINAL VISUAL INSPECTION 3") OrElse cmbStage.Text.Contains("DOCK AUDIT") OrElse
                           cmbStage.Text.Contains("FINAL PACKING") OrElse cmbStage.Text.ToUpper().EndsWith("PACK") Then
                            addStatus("Full QR scanning is not allowed at this stage. Scan via the IWR Number option only.", True)
                            MsgBox("At this stage please stage out using the IWR Number option, not the full QR datamatrix.", MsgBoxStyle.Exclamation)
                            txtSerialNb.Clear()
                            Return
                        End If
                    End If
                End If


                If cmbProducts.SelectedIndex = -1 Then
                    Dim productId, workOrderId As Long
                    If mySig.getPrdIdAndWoIdForASerialNb(txtSerialNb.Text, productId, workOrderId) = True Then
                        cmbProducts.SelectedValue = productId
                        productId_d = productId.ToString()
                        cmbWoNb.SelectedValue = workOrderId
                        'cmbStage.DroppedDown = True
                        Dim aa = CLng(Me.cmbProducts.SelectedValue)
                    Else
                        addStatus("Work order detail not found for serial number '" & txtSerialNb.Text & "'", False)
                    End If
                    markStageOut()
                Else
                    markStageOut()
                End If
            End If
        End If

    End Sub
    ''Smart torque data


    Public Function readTorqueData(filepath As String, sheetName As String) As System.Data.DataTable
        Dim dt As New System.Data.DataTable()

        Try
            Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & filepath & ";Extended Properties=Excel 12.0;"

            Using connection As New OleDbConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT * FROM [Sheet1$]"

                Using adapter As New OleDbDataAdapter(query, connection)
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception

            MessageBox.Show($"Error: {ex.Message}")
        End Try

        Return dt
    End Function

    Public Sub SaveSmartTorqueData(dt As DataTable)

        For Each row As DataRow In dt.Rows
            Dim SerialNumber As String = row("Assembly SN").ToString()
            Dim HousingPN As String = row("Housing PN").ToString()
            Dim creatTime As DateTime = row("CreateTime")
            Dim State As String = row("State")
            Dim Alarm As String = row("Alarm")
            Dim Group As Integer = row("Group")
            Dim Position As Integer = row("Position")
            Dim LockingAngle As Integer = row("LockingAngle")
            Dim ScrewINAngleUp As Integer = row("ScrewINAngleUp")
            Dim ScrewInAngle As Integer = row("ScrewInAngle")
            Dim ScrewINAngleLow As Integer = row("ScrewINAngleLo")
            Dim TorqueUp As Double = row("TorqueUp")
            Dim Torque As Double = row("Torque")
            Dim TorqueLow As Double = row("TorqueLo")
            Dim Unit As String = row("Unit")
            Dim TightenAngleUp As Integer = row("TightenAngleUp")
            Dim TightenAngle As Integer = row("TightenAngle")
            Dim TightenAngleLow As Integer = row("TightenAngleLo")
            Dim Station As Integer = row("Station")
            Dim LockTime As Integer = row("LockTime(ms)")
            Dim EmployeeID As String = row("Employee ID")
            Dim ScrewBitNumber As String = row("Screw Bit Number")
            Dim ScrewPartNumber As String = row("Screw Part Number")

            If mySig.issmarttorqueexists(SerialNumber, HousingPN, LockingAngle, Position) > 0 Then
                Exit For
            End If

            mySig.SaveSmartorqueData(SerialNumber, HousingPN, creatTime, State, Alarm, Group, Position, LockingAngle, ScrewINAngleUp,
                                      ScrewInAngle, ScrewINAngleLow, TorqueUp, Torque, TorqueLow, Unit, TightenAngleUp,
                                      TightenAngle, TightenAngleLow, Station, LockTime, EmployeeID, ScrewBitNumber, ScrewPartNumber)

        Next

    End Sub


    Private Sub BindingNavigatorDeleteItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorDeleteItem.Click
        Me.WorkOrderOpSerialNbRejectionsBindingSource.RemoveCurrent()
    End Sub

    Private Sub btnViewPrdBom_Click(sender As Object, e As EventArgs) Handles btnViewPrdBom.Click
        Dim RptPathStr As String
        RptPathStr = "http://centumts2012/ReportServer/Pages/ReportViewer.aspx?/EMS/Product+BOM&ProductID=" & cmbProducts.SelectedValue & "&rs:ParameterLanguage="
        System.Diagnostics.Process.Start(RptPathStr)
    End Sub

    Private Sub txtPanelNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPanelNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtPanelNb.TextLength > 0 Then
                txtSerialNb.Focus()
            End If
        End If
    End Sub

    Private Sub txtFilterDefects_TextChanged(sender As Object, e As EventArgs) Handles txtFilterDefects.TextChanged
        If BindingNavigatorPositionItem.Text = "0" Then
            txtFilterDefects.Clear()
            MsgBox("Click 'Add Defect' to add new record and update the defect details", MsgBoxStyle.Information)
            DefectCodeComboBox.SelectedIndex = -1
            TechnologyComboBox.SelectedIndex = -1
            Exit Sub
        End If

        If txtFilterDefects.TextLength = 0 Then
            DefectCodesListBindingSource.RemoveFilter()
        Else
            DefectCodesListBindingSource.Filter = "DefectCode LIKE '%" & txtFilterDefects.Text & "%'"
        End If
    End Sub


    Dim isAutolinkedEnabled As Boolean
    Private Sub btnWoStageOut_Click(sender As Object, e As EventArgs) Handles btnWoStageOut.Click


        ''Auto stage out pcb tracking lable Placement Serial Number after Panel Number Validation.
        'If (mySig.getProgramSpecifics("FrmStageout", "BULKStageoutPanel", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "BULKStageoutPanel", SNbdata(1), bookingStage)) Then

        Dim woData As New List(Of String)
        woData = mySig.getworkorderdata(cmbWoNb.Text)

        isAutolinkedEnabled = mySig.isAutoLinkenabled(Convert.ToInt32(woData(4)))

        ' Buyoff gate, once for the whole work order (woData(2) = ProductCode) - markStageOut would
        ' otherwise repeat the same warning for every serial in the loops below.
        If IsBlockedByBuyoffForProduct(woData(2), "Work order " & cmbWoNb.Text) Then Exit Sub

        ' Resistance readings are per board - a whole work order can't be staged out in one go.
        If stageOhmConfig IsNot Nothing Then
            MessageBox.Show("Work order stage-out is not allowed at " & bookingStage & " for this product." & vbCrLf &
                            "Scan each board and enter its resistance readings.", "Stage Out", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If isAutolinkedEnabled And bookingStage = "PCBA TRACKING LABEL PLACEMENT" Then
            txtPanelNb.Visible = False

            Dim woQty As Integer = Convert.ToInt32(woData(1))

            'If woQty <= 50 Then

            Dim panelcount As Integer = mySig.getBuyoffPanelCount(cmbWoNb.Text)

            Dim requiredPanels As Integer

            Select Case woQty
                Case < 20
                    requiredPanels = 2
                Case 20 To 99
                    requiredPanels = 5
                Case 100 To 500
                    requiredPanels = 10
                Case Else
                    requiredPanels = 25
            End Select

            If panelcount < requiredPanels Then
                MessageBox.Show("Panel Number Validation is not Completed from Workorder " & cmbWoNb.Text, "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        End If


        ButtonWorkOrderStageIn.Visible = False

        If cmbProducts.SelectedIndex >= 0 And
            cmbWoNb.SelectedIndex >= 0 And
            cmbStage.SelectedIndex >= 0 Then

            'Check If process parameters are updated ----
            If OperationParametersListDataGridView.Visible = True Then
                For Each prmRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                    Dim prmVal As String = Convert.ToString(prmRow.Cells("ParameterValue").Value)
                    Dim PrmName As String = Convert.ToString(prmRow.Cells("ParameterName").Value)

                    Dim machinenamelist As List(Of String) = mySig.pmschedulesmachinenames()

                    If machinenamelist.Contains(prmVal) And (prmVal <> "" And prmVal.Length > 0) Then
                        If mySig.isMachineavailable(prmVal) > 0 Then

                            Dim machinedata = mySig.IsMachineMaintenanceDone(prmVal)
                            Dim currndate As String = DateTime.Now.ToString("yyyy-MM-dd")
                            Dim plannedDate As DateTime
                            If DateTime.TryParse(machinedata(2).ToString(), plannedDate) Then

                                Dim actualpmdate = plannedDate.AddDays(7).ToString("yyyy-MM-dd")

                                If currndate > actualpmdate Then
                                    If machinedata(3) = "" Then
                                        MessageBox.Show("SIGMA blocked - Monthly Preventive Maintenance Due", "Block", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                        txtSerialNb.Text = ""
                                        prmRow.Cells("ParameterValue").Value = ""
                                        Exit Sub
                                    End If
                                End If
                            End If

                        End If
                    End If

                    If prmVal Is Nothing Then prmVal = ""
                    If prmVal.Length = 0 Then
                        addStatus("Update process parameter values", True)
                        Exit Sub
                    End If
                Next
            End If




            'End Of process parameter check ------------

            If cmbPassFail.SelectedIndex = -1 Then

                MsgBox("Select Pass / Fail to do Stage Out")

                cmbPassFail.Focus()
                txtSerialNb.Clear()
                Return
            End If

            'Start of The Locking Stage In Sigma
            Dim datalockrelease As DataTable
            datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
            If datalockrelease.Rows.Count = 0 Then

#Region "Operation Locking"
                If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                    Dim ProdID As String = 0
                    Dim WorkOID As String = 0
                    Dim LockedOperation As String = 0
                    Dim Flag As Integer = 0
                    Dim ExpDateTime As DataTable = New DataTable()
                    mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                    Dim LockedDB As DataTable = New DataTable()
                    LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                    If LockedDB.Rows.Count > 0 Then
                        If LockedDB.Rows.Count > 0 Then
                            For j As Integer = 0 To LockedDB.Rows.Count - 1
                                If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                    Flag = 1
                                    LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                End If
                            Next
                        End If
                        If Flag = 1 Then
                            Dim Pid As New DataTable
                            Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                            ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                            If ExpDateTime.Rows.Count = 0 Then
                                MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                Exit Sub
                            End If
                            Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                            Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                            If Datediff > LockedHours Then
                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                Exit Sub
                            End If
                        End If
                    End If
                End If
#End Region
            Else
                If datalockrelease.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
                Else
#Region "Operation Locking"
                    If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                        Dim ProdID As String = 0
                        Dim WorkOID As String = 0
                        Dim LockedOperation As String = 0
                        Dim Flag As Integer = 0
                        Dim ExpDateTime As DataTable = New DataTable()
                        mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                        Dim LockedDB As DataTable = New DataTable()
                        LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                        If LockedDB.Rows.Count > 0 Then
                            If LockedDB.Rows.Count > 0 Then
                                For j As Integer = 0 To LockedDB.Rows.Count - 1
                                    If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                        Flag = 1
                                        LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                    End If
                                Next
                            End If
                            If Flag = 1 Then
                                Dim Pid As New DataTable
                                Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                If ExpDateTime.Rows.Count = 0 Then
                                    MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                    addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                    Exit Sub
                                End If
                                Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                If Datediff > LockedHours Then
                                    mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                    MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                    addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                    Exit Sub
                                End If
                            End If
                        End If
                    End If
#End Region
                End If
            End If
            'End of The Locking Stage In Sigma


            'N02 Validation for non clean board 
            If cmbPassFail.Text = "Fail" And cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Then
                Dim NoCleanData As DataTable = New DataTable()
                Dim selectdata As DataTable = New DataTable()
                Dim ProductName As DataTable = New DataTable()
                NoCleanData = mySig.NonCleanBoardViladition(Sn.ToString)
                If NoCleanData.Rows.Count > 0 Then
                    Dim serialNo As String = NoCleanData.Rows(0)("SerialNo").ToString()
                    Dim flag As Integer = Convert.ToInt32(NoCleanData.Rows(0)("Flag"))
                    If serialNo = Sn.ToString And flag = 0 Then
                        mySig.NonCleanBoardViladition_Update(Sn.ToString)
                        ProductName = mySig.getPrdNameAndWoIdForASerialNb(Sn.ToString())
                        selectdata = mySig.NonCleanBoardViladition_Selectdata(ProductName.Rows(0)("ProductCode").ToString(), ProductName.Rows(0)("WorkOrderID").ToString())
                        If Not selectdata.Rows.Count = 2 Then
                            mySig.NonCleanBoardViladition_Update(Sn.ToString)
                            addStatus("Please Test Second Sample", True)
                            MsgBox("Please Test Second Sample")
                            Val()
                            Exit Sub
                        Else
                            mySig.NonCleanBoardViladition_Update(cmbWoNb.Text)
                        End If
                    ElseIf flag = 1 Then
                        addStatus("Dont Scan The Tested Serail No Once Again. Please Try Different Serail No", True)
                        MsgBox("Dont Scan The Tested Serail No Once Again. Please Try Different Serail No")
                        Val()
                        Exit Sub
                    End If
                End If
            End If
            'End here

            If cmbPassFail.Text = "Fail" Then
                Dim bs As BindingSource = WorkOrderOpSerialNbRejectionsBindingSource
                Try
                    bs.EndEdit()
                    bs.MoveFirst()
                Catch ex As Exception
                    MsgBox("Error in rejection entry", MsgBoxStyle.Information)
                    Exit Sub
                End Try
                If bs.Count = 0 Then
                    MsgBox("Update the rejection details to save", MsgBoxStyle.Information)
                    txtSerialNb.Clear()
                    Exit Sub
                End If
                IonicTestResult = BatchProcess.Fail
            End If
            If MsgBox(cmbStage.Text & " - Stage booking will be done for all serial numbers in this work order. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
                Exit Sub
            End If


            'Stage Skipping Opererition for ionic START
            'If cmbProducts.Text.StartsWith("A05") Then
            '    If cmbPassFail.Text = "Pass" Then
            '        Dim next_stage As String
            '        Dim ind As Integer
            '        Dim currentStageGroup As String = ""
            '        Dim OpStage As DataTable = New DataTable()
            '        OpStage = mySig.GetOperationStageForSerialNo(Sn.ToString())
            '        Dim currentStage As String = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), Sn.ToString(), currentStageGroup)
            '        If OpStage.Rows.Count > 0 Then
            '            For i As Integer = 0 To OpStage.Rows.Count - 1
            '                If OpStage.Rows(i)("OperationName") = currentStage.ToString() Then
            '                    ind = i + 1
            '                End If
            '            Next
            '            next_stage = OpStage.Rows(ind)("OperationName").ToString()
            '            Dim PrevStage As String = OpStage.Rows(ind - 2)("OperationName").ToString()
            '            mySig.PassTestBoardDetails_Ins(CLng(Me.cmbStage.SelectedValue), Sn.ToString(), next_stage.ToString(), PrevStage.ToString())
            '        End If
            '    End If
            'End If
            'Stage Skipping Opererition for ionic END


            Dim woId As Long = CLng(cmbWoNb.SelectedValue)
            Dim woSlNbsList As New List(Of String)
            woSlNbsList.Clear()
            Dim stagedOutQty As Long = 0
            Dim Product_Name As DataTable = New DataTable()
            Dim Batchqtydb As DataTable = New DataTable()
            If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Or cmbStage.Text.Contains("DYNE TEST") Then
                If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Then
                    woSlNbsList = mySig.getAllSerialNumbersForAWorkOrderId_BatchSplit(woId)
                End If
                If cmbStage.Text.Contains("DYNE TEST") Then
                    woSlNbsList = mySig.getAllSerialNumbersForAWorkOrderId_BatchSplit_DynTest(woId)
                End If
                Dim currentStageGroup As String = ""
                Product_Name = mySig.getPrdNameAndWoIdForASerialNb(txtSerialNb.Text)
                Batchqtydb = mySig.ProductBatchQty(Product_Name.Rows(0)("ProductID"))
                Dim Batchqty As Integer

                If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Then
                    If IsDBNull(Batchqtydb.Rows(0)("BatchQty")) Then
                        Batchqty = -1
                    Else
                        Batchqty = Batchqtydb.Rows(0)("BatchQty")
                    End If
                    If Batchqty = -1 Then
                        GoTo jump
                    End If
                End If

                If cmbStage.Text.Contains("DYNE TEST") Then
                    If IsDBNull(Batchqtydb.Rows(0)("DynTestBatchQty")) Then
                        Batchqty = -1
                    Else
                        Batchqty = Batchqtydb.Rows(0)("DynTestBatchQty")
                    End If
                    If Batchqty = -1 Then
                        GoTo jump
                    End If
                End If

                Dim Coounts As Integer
                If woSlNbsList.Count > Batchqty Then
                    MsgBox("We Have Found That The Batch Quantity For This Product is " & Batchqty.ToString() & "")
                    Coounts = Batchqty
                Else
                    MsgBox("We Have Found That The Batch Quantity For This Product is  '" & Batchqty.ToString() & "'  But Only '" & woSlNbsList.Count & "' Board Present In This Stage")
                    Coounts = woSlNbsList.Count
                End If


                '-----------

                Dim count As Long = Coounts
                Dim i As Long = 0

                Dim _locked As Boolean = False
                Do While i < count
                    'Dim currentStage As String = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), woSlNbsList.Item(i), currentStageGroup)
                    'If currentStage = cmbStage.Text Then
                    Application.DoEvents()
                    Me.txtSerialNb.Text = woSlNbsList.Item(i)
                    Dim exitt As Integer = 0
                    'Start of The Locking Stage In Sigma
                    Dim datalockrelease_Ion As DataTable
                    datalockrelease_Ion = mySig.OperationLockRelease(txtSerialNb.Text, bookingStage.ToString())
                    If datalockrelease_Ion.Rows.Count = 0 Then

#Region "Operation Locking"
                        If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                            Dim ProdID As String = 0
                            Dim WorkOID As String = 0
                            Dim LockedOperation As String = 0
                            Dim Flag As Integer = 0
                            Dim ExpDateTime As DataTable = New DataTable()
                            mySig.getPrdIdAndWoIdForASerialNb(txtSerialNb.Text, ProdID, WorkOID)
                            Dim LockedDB As DataTable = New DataTable()
                            LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), txtSerialNb.Text)
                            If LockedDB.Rows.Count > 0 Then
                                If LockedDB.Rows.Count > 0 Then
                                    For j As Integer = 0 To LockedDB.Rows.Count - 1
                                        If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                            Flag = 1
                                            LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                        End If
                                    Next
                                End If
                                If Flag = 1 Then
                                    Dim Pid As New DataTable
                                    Pid = mySig.ProductNameFromSerailNo(txtSerialNb.Text)
                                    ExpDateTime = mySig.ExpDate(txtSerialNb.Text, LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ExpDateTime.Rows.Count = 0 Then
                                        MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                        addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                        Exit Sub
                                    End If
                                    Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                    Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                    If Datediff > LockedHours Then
                                        mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                        'MsgBox("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                        'addStatus("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                        exitt = 1
                                    End If
                                End If
                            End If
                        End If
#End Region
                    Else
                        If datalockrelease_Ion.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
                        Else
#Region "Operation Locking"
                            If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                                Dim ProdID As String = 0
                                Dim WorkOID As String = 0
                                Dim LockedOperation As String = 0
                                Dim Flag As Integer = 0
                                Dim ExpDateTime As DataTable = New DataTable()
                                mySig.getPrdIdAndWoIdForASerialNb(txtSerialNb.Text, ProdID, WorkOID)
                                Dim LockedDB As DataTable = New DataTable()
                                LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), txtSerialNb.Text)
                                If LockedDB.Rows.Count > 0 Then
                                    If LockedDB.Rows.Count > 0 Then
                                        For j As Integer = 0 To LockedDB.Rows.Count - 1
                                            If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                                Flag = 1
                                                LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                            End If
                                        Next
                                    End If
                                    If Flag = 1 Then
                                        Dim Pid As New DataTable
                                        Pid = mySig.ProductNameFromSerailNo(txtSerialNb.Text)
                                        ExpDateTime = mySig.ExpDate(txtSerialNb.Text, LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                        If ExpDateTime.Rows.Count = 0 Then
                                            MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                            addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                            Exit Sub
                                        End If
                                        Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                        Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                        If Datediff > LockedHours Then
                                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                            'MsgBox("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                            'addStatus("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                            exitt = 1
                                        End If
                                    End If
                                End If
                            End If
#End Region
                        End If
                    End If
                    If exitt = 1 Then
                        count = count + 1
                        addStatus("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                    Else
                        markStageOut()
                    End If
                    i = i + 1
                Loop
                addStatus("The Batch Quantity For This Product " & Product_Name.ToString() & " Is " & Batchqty.ToString() & "", True)
            Else
jump:


                'If (mySig.getProgramSpecifics("FrmStageout", "BULKStageoutPanel", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "BULKStageoutPanel", SNbdata(1), bookingStage)) Then
                woSlNbsList = mySig.getallserialnumbesforwipstage(woId, cmbStage.Text)
                ' Else
                'woSlNbsList = mySig.getAllSerialNumbersForAWorkOrderId(woId)
                'End If


                Dim currentStageGroup As String = ""
                For i = 0 To woSlNbsList.Count - 1

                    'If (mySig.getProgramSpecifics("FrmStageout", "BULKStageoutPanel", SNbdata(5), bookingStage) Or mySig.getProgramSpecifics("FrmStageout", "BULKStageoutPanel", SNbdata(1), bookingStage)) Then
                    '    System.Threading.Thread.Sleep(1000)
                    'End If
                    If isAutolinkedEnabled And bookingStage = "PCBA TRACKING LABEL PLACEMENT" Then
                        System.Threading.Thread.Sleep(1000)
                    End If

                    Dim currentStage As String = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), woSlNbsList.Item(i), currentStageGroup)
                    If currentStage = cmbStage.Text Then
                        Application.DoEvents()
                        Me.txtSerialNb.Text = woSlNbsList.Item(i)

                        Dim exitt As Integer = 0
                        'Start of The Locking Stage In Sigma
                        Dim datalockrelease_Ion As DataTable
                        datalockrelease_Ion = mySig.OperationLockRelease(txtSerialNb.Text, bookingStage.ToString())
                        If datalockrelease_Ion.Rows.Count = 0 Then

#Region "Operation Locking"
                            If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                                Dim ProdID As String = 0
                                Dim WorkOID As String = 0
                                Dim LockedOperation As String = 0
                                Dim Flag As Integer = 0
                                Dim ExpDateTime As DataTable = New DataTable()
                                mySig.getPrdIdAndWoIdForASerialNb(txtSerialNb.Text, ProdID, WorkOID)
                                Dim LockedDB As DataTable = New DataTable()
                                LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), txtSerialNb.Text)
                                If LockedDB.Rows.Count > 0 Then
                                    If LockedDB.Rows.Count > 0 Then
                                        For j As Integer = 0 To LockedDB.Rows.Count - 1
                                            If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                                Flag = 1
                                                LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                            End If
                                        Next
                                    End If
                                    If Flag = 1 Then
                                        Dim Pid As New DataTable
                                        Pid = mySig.ProductNameFromSerailNo(txtSerialNb.Text)
                                        ExpDateTime = mySig.ExpDate(txtSerialNb.Text, LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                        If ExpDateTime.Rows.Count = 0 Then
                                            MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                            addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                            Exit Sub
                                        End If
                                        Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                        Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                        If Datediff > LockedHours Then
                                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                            'MsgBox("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                            'addStatus("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                            exitt = 1
                                        End If
                                    End If
                                End If
                            End If
#End Region
                        Else
                            If datalockrelease_Ion.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
                            Else
#Region "Operation Locking"
                                If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                                    Dim ProdID As String = 0
                                    Dim WorkOID As String = 0
                                    Dim LockedOperation As String = 0
                                    Dim Flag As Integer = 0
                                    Dim ExpDateTime As DataTable = New DataTable()
                                    mySig.getPrdIdAndWoIdForASerialNb(txtSerialNb.Text, ProdID, WorkOID)
                                    Dim LockedDB As DataTable = New DataTable()
                                    LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), txtSerialNb.Text)
                                    If LockedDB.Rows.Count > 0 Then
                                        If LockedDB.Rows.Count > 0 Then
                                            For j As Integer = 0 To LockedDB.Rows.Count - 1
                                                If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                                    Flag = 1
                                                    LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                                End If
                                            Next
                                        End If
                                        If Flag = 1 Then
                                            Dim Pid As New DataTable
                                            Pid = mySig.ProductNameFromSerailNo(txtSerialNb.Text)
                                            ExpDateTime = mySig.ExpDate(txtSerialNb.Text, LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                            If ExpDateTime.Rows.Count = 0 Then
                                                MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                                addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                                Exit Sub
                                            End If
                                            Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                            Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                            If Datediff > LockedHours Then
                                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                                'MsgBox("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                                'addStatus("Operation-Time For This Serial No '" & txtSerialNb.Text & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                                exitt = 1
                                            End If
                                        End If
                                    End If
                                End If
#End Region
                            End If
                        End If
                        'End of The Locking Stage In Sigma

                        markStageOut()
                        stagedOutQty = stagedOutQty + 1
                    End If
                Next
            End If
            txtSerialNb.Text = ""
            IonicTestResult = BatchProcess.NA
            txtRemarks.Text = ""
            Me.DataSetPPC.WorkOrderOpSerialNbRejections.Clear()
            If stagedOutQty = 0 Then
                addStatus("No serial numbers available in WIP stage " & cmbStage.Text & " in this work order", True)
            Else
                addStatus("Stage booking done", True)
                txtSerialNb.Clear()
            End If
        Else
            MsgBox("Update all the required details", MsgBoxStyle.Information)
        End If
        ButtonWorkOrderStageIn.Visible = True

        For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
            dataGridViewRow.Cells(2).Value = String.Empty
        Next

        'new
        'MsgBox("Move the boards to machine cleaning stage", MsgBoxStyle.Information)
        updateWipQty()

    End Sub

    Private Sub OperationParametersListDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles OperationParametersListDataGridView.CellEnter
        If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Then
            For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                dataGridViewRow.Cells(1).ReadOnly = True
                dataGridViewRow.Cells(2).ReadOnly = True
            Next
        End If
        Dim dgv As DataGridView = Me.OperationParametersListDataGridView
        Dim opPrmId As Long = dgv.CurrentRow.Cells("OpParameterID").Value 'ggdfgdfg

        Dim prmOptions As String = mySig.GetOptionsForAParameterFromProductMaster(cmbProducts.SelectedValue, dgv.CurrentRow.Cells("ParameterName").Value)

        If IsNothing(prmOptions) Then
            prmOptions = mySig.getOptionsForAParameter(opPrmId)
        End If


        cmbPrmOptions.Items.Clear()

        If String.IsNullOrEmpty(prmOptions) Then
            prmOptions = String.Empty
        End If


        If dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Part No." Or dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Description" Or (prmOptions = "" And Not dgv.CurrentRow.Cells("ParameterName").Value = "License Keys") Then
            dgv.CurrentRow.Cells("ParameterValue").ReadOnly = False
            cmbPrmOptions.Visible = False
            LabelPrmOptions.Visible = False
            If dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Description" Then
                dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            End If
        Else
            dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            cmbPrmOptions.Visible = True
            LabelPrmOptions.Visible = True
        End If

        Dim Partname1 As String = dgv.CurrentRow.Cells("ParameterName").Value
        Dim Partname = Partname1.ToUpper()
#Region "Consumable"
        'If cmbWoNb.Text = "DUM020000-01" Then
        ' Not IsPcbBatchStageActive(): at 'PCB BAKING IN' the parameter values are filled
        ' programmatically from the batch data matrix scanned once per batch. Without this guard
        ' the parameter names 'PCB Part No.' and 'Mfr Part No.' would both match .Contains("PART")
        ' and drag the operator into the consumable data-matrix / LN shelf-life flow below on
        ' every cell click - which would also Exit Sub outright for a PCB part number that has no
        ' shelf life defined in LN.
        If Partname.Contains("PART") AndAlso Not IsPcbBatchStageActive() Then
            If prmOptions = "" Or Partname.Contains("SOLDER WIRE PART") Then
                Dim dmStrArr() As String
                Dim ScannedStr = InputBox("Scan the data Matrix", "Scan the data Matrix")
                dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
                Dim name As String = dgv.CurrentRow.Cells("ParameterName").Value
                dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True

                dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
                Dim partNb = dmStrArr(0)
                Dim flag = 0
                If cmbStage.Text.Contains("GLUING") Then
                    For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
                        If dataGridViewRow.Cells("ParameterName").Value = "GRN No." Then
                            Dim receiptNo = dmStrArr(3)
                            dataGridViewRow.Cells("ParameterValue").Value = receiptNo
                            Exit For
                        End If
                    Next
                End If
                If UBound(dmStrArr) = 6 Or UBound(dmStrArr) = 10 Then
                    If Not dmStrArr(4).ToUpper = "CAPD" Then 'Shelf life not applicable for customer approved products (concession note no. ) - 30/05/2017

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
                                Dim mfrDc As String = dmStrArr(4)
                                Dim Lot As String = dmStrArr(2)
                                Dim LotExpirey As DataTable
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
                                    flag = 1
                                    GoTo ABC
                                    MsgBox("The scanned LOT: " & Lot & " is Expired for this part", MsgBoxStyle.Information)
                                    Exit Sub
                                End If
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
                                    Dim ProductName As DataTable = New DataTable()
                                    ProductName = mySig.getPrdNameAndWoIdForASerialNb(SerialNb.ToString())
                                    ExtendedDate = mySig.eSig_ExtendedExpiryDateValidation(partNb, ProductName.Rows(0)("ProductCode").Trim().ToString(), dmStrArr(4))
                                    Logger.WriteEntry("Flag=1 Before Execute Query PartNo=" + partNb.ToString() + " PcbaPartNo =" + ProductName.Rows(0)("ProductCode").Trim().ToString() + " DateCode=" + dmStrArr(4) + " ")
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
                            End If
                        End If
                    End If
                Else
                    MsgBox(" Scan the Data Matrix for '" & name & "'", MsgBoxStyle.Information)
                    If dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Part No." Then

                    End If
                    Exit Sub
                End If
                dgv.CurrentRow.Cells("ParameterValue").Value = dmStrArr(0)
                If dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Part No." Then
                    Dim grnNumber As String = mySig.GetOptionsForAParameterFromProductMaster(cmbProducts.SelectedValue, dgv.CurrentRow.Cells("ParameterName").Value)
                    Dim solderPartNumberDesc As String = mySig.GetOptionsForAParameterFromProductMaster(cmbProducts.SelectedValue, "Solder wire Description")

                    Dim partNumberList = grnNumber.Split(";")

                    Dim solderPartNumberDescList = solderPartNumberDesc.Split(";")


                    If partNumberList.Length = solderPartNumberDescList.Length Then

                        For i = 0 To partNumberList.Length - 1

                            If Not String.IsNullOrEmpty(dgv.CurrentRow.Cells("ParameterValue").Value) Then
                                If dgv.CurrentRow.Cells("ParameterValue").Value.ToString().ToUpper() = partNumberList(i).ToUpper() Then
                                    For Each dataRow As DataGridViewRow In dgv.Rows
                                        If dataRow.Cells(1).Value = "Solder wire Description" Then
                                            dataRow.Cells(2).Value = solderPartNumberDescList(i)
                                            Return
                                            'Else
                                            'dataRow.Cells(2).Value = String.Empty
                                        End If
                                    Next
                                End If
                            End If
                        Next

                    End If
                    For Each dataRow As DataGridViewRow In dgv.Rows
                        If dataRow.Cells(1).Value = "Solder wire Description" Then
                            dataRow.Cells(2).Value = String.Empty
                        End If
                    Next
                    dgv.CurrentRow.Cells("ParameterValue").Value = String.Empty
                    MsgBox(String.Format("Solder wire Part No. not macthing with the Product Master Data.{0}Please Contact Product Engineer", vbLf))


                End If
            End If
        End If


        'End If
#End Region

        If dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Part No." Or dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Description" Or prmOptions = "" Then
            dgv.CurrentRow.Cells("ParameterValue").ReadOnly = False
            cmbPrmOptions.Visible = False
            LabelPrmOptions.Visible = False
            If dgv.CurrentRow.Cells("ParameterName").Value = "Solder wire Description" Then
                dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            End If
        ElseIf Not dgv.CurrentRow.Cells("ParameterName").Value = "License Keys" Then
            dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            cmbPrmOptions.Visible = True
            LabelPrmOptions.Visible = True
            Dim prmOptionsArr() As String = Split(prmOptions, ";")

            For i = 0 To UBound(prmOptionsArr)
                cmbPrmOptions.Items.Add(prmOptionsArr(i))
            Next
        Else
            dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
            cmbPrmOptions.Visible = True
            LabelPrmOptions.Visible = True
            Dim prmOptionsArr() As String = Split(prmOptions, ";")

            For i = 0 To UBound(prmOptionsArr)
                cmbPrmOptions.Items.Add(prmOptionsArr(i))
            Next

        End If

        'If dgv.CurrentRow.Cells("ParameterName").Value = "License Keys" Then
        '    dgv.CurrentRow.Cells("ParameterValue").ReadOnly = True
        '    cmbPrmOptions.Visible = True
        '    LabelPrmOptions.Visible = True
        '    Dim datakeys = mySig.getdata(productId_d)
        '    Dim keyvalue = Split(datakeys, ";")1
        '    Dim keycolor = keyvalue(1)
        '    cmbPrmOptions.Items.Add(keycolor)
        'End If

    End Sub

    Private Sub cmbPrmOptions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPrmOptions.SelectedIndexChanged
        If cmbPrmOptions.SelectedIndex <> -1 Then

            Dim aa = OperationParametersListDataGridView.CurrentRow.Cells("ParameterValue").Value

#Region "Consumable"
            'If cmbWoNb.Text = "DUM020000-01" Then
            Dim ParameterName1 As String = OperationParametersListDataGridView.CurrentRow.Cells("ParameterName").Value
            Dim ParameterName = ParameterName1.ToUpper()
            ' See the matching guard in the CellEnter handler: PCB batch parameters are filled
            ' programmatically, never through the consumable data-matrix flow.
            If ParameterName.Contains("PART") AndAlso Not IsPcbBatchStageActive() Then
                Dim dmStrArr() As String
                Dim ScannedStr = InputBox("Scan the data Matrix", "Scan the data Matrix")
                Dim name As String = OperationParametersListDataGridView.CurrentRow.Cells("ParameterName").Value

                dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
                Dim partNb = dmStrArr(0)
                If partNb <> cmbPrmOptions.Text Then
                    MsgBox("The Scanned Part number is not matching with Selected Part number ")
                    Exit Sub
                End If
                Dim flag = 0
                If UBound(dmStrArr) = 6 Or UBound(dmStrArr) = 10 Then
                    If Not dmStrArr(4).ToUpper = "CAPD" Then 'Shelf life not applicable for customer approved products (concession note no. ) - 30/05/2017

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
                                Dim mfrDc As String = dmStrArr(4)
                                Dim Lot As String = dmStrArr(2)
                                Dim LotExpirey As DataTable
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
                                    flag = 1
                                    GoTo ABC
                                    MsgBox("The scanned LOT: " & Lot & " is Expired for this part", MsgBoxStyle.Information)
                                    Exit Sub
                                End If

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
                                    Dim ProductName As DataTable = New DataTable()
                                    ProductName = mySig.getPrdNameAndWoIdForASerialNb(SerialNb.ToString())
                                    ExtendedDate = mySig.eSig_ExtendedExpiryDateValidation(partNb, ProductName.Rows(0)("ProductCode").Trim().ToString(), dmStrArr(4))
                                    Logger.WriteEntry("Flag=1 Before Execute Query PartNo=" + partNb.ToString() + " PcbaPartNo =" + ProductName.Rows(0)("ProductCode").Trim().ToString() + " DateCode=" + dmStrArr(4) + " ")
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

                            End If
                        End If
                    End If
                Else
                    MsgBox(" Scan the Data Matrix for '" & name & "'", MsgBoxStyle.Information)
                    If OperationParametersListDataGridView.CurrentRow.Cells("ParameterName").Value = "Solder wire Part No." Then

                    End If
                    Exit Sub
                End If
                'OperationParametersListDataGridView.CurrentRow.Cells("ParameterValue").Value = dmStrArr(0)
                OperationParametersListDataGridView.CurrentRow.Cells("ParameterValue").Value = cmbPrmOptions.Text
            End If
            'End If
#End Region
            OperationParametersListDataGridView.CurrentRow.Cells("ParameterValue").Value = cmbPrmOptions.Text
            'If OperationParametersListDataGridView.CurrentRow.Cells("ParameterName").Value = "License Keys" Then

            '    Dim datakeys = mySig.getdata(productId_d)
            '    Dim keyvalue = Split(datakeys, ";")
            '    Dim keycolor = keyvalue(1)
            '    Dim Parametervaluekeycolor = OperationParametersListDataGridView.CurrentRow.Cells("ParameterValue").Value
            '    If Not Parametervaluekeycolor = keycolor Then
            '        addStatus("Data Key color do not match with given Color in Product Master", True)
            '        OperationParametersListDataGridView.CurrentRow.Cells("ParameterValue").Value = ""
            '        Exit Sub
            '    End If

            'End If
        End If
    End Sub

    Private Sub OperationSIC_ListDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles OperationSIC_ListDataGridView.CellContentClick
        If TypeOf OperationSIC_ListDataGridView.Columns(e.ColumnIndex) Is DataGridViewLinkColumn Then
            Dim fileName As String = OperationSIC_ListDataGridView.Rows(e.RowIndex).Cells("SIC_Link").Value.ToString()
            Process.Start(String.Format("{0}", fileName))
        End If
    End Sub

    Private Sub TextBoxPartNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxPartNumber.KeyDown
        If e.KeyCode = Keys.Enter Then

            If cmbProducts.Text.Contains("R01-Rafael") Then
                If txtSerialNb.Text.Trim.Length = 0 Then
                    TextBoxPartNumber.Clear()
                    txtSerialNb.Focus()
                    Return
                End If
            End If

            If cmbProducts.Text.Contains("TR1-Trixell") Then

            End If


            ValidatePartNumber()

        End If
    End Sub

    Private Sub TextBoxRevNo_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxRevNo.KeyDown
        SerialNb = txtSerialNb.Text
        Sn = txtSerialNb.Text
        If e.KeyCode = Keys.Enter Then
            If txtSerialNb.Text.Trim.Length = 0 Then
                TextBoxRevNo.Clear()
                TextBoxPartNumber.Clear()
                txtSerialNb.Focus()
                Return
            End If

            If TextBoxPartNumber.Text.Trim.Length = 0 Then
                TextBoxRevNo.Clear()
                TextBoxPartNumber.Focus()
                Return
            End If

            If ValidateRevNo() Then

                Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
                If woNb Is Nothing Then
                    addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If
                'Start of The Locking Stage In Sigma
                Dim datalockrelease As DataTable
                datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
                If datalockrelease.Rows.Count = 0 Then

#Region "Operation Locking"
                    If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                        Dim ProdID As String = 0
                        Dim WorkOID As String = 0
                        Dim LockedOperation As String = 0
                        Dim Flag As Integer = 0
                        Dim ExpDateTime As DataTable = New DataTable()
                        mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                        Dim LockedDB As DataTable = New DataTable()
                        LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                        If LockedDB.Rows.Count > 0 Then
                            If LockedDB.Rows.Count > 0 Then
                                For j As Integer = 0 To LockedDB.Rows.Count - 1
                                    If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                        Flag = 1
                                        LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                    End If
                                Next
                            End If
                            If Flag = 1 Then
                                Dim Pid As New DataTable
                                Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                If ExpDateTime.Rows.Count = 0 Then
                                    MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                    addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                    Exit Sub
                                End If

                                Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                                If wipstage.Contains("[") And wipstage.Contains("]") Then
                                    Dim ReworkLock As New DataTable
                                    ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ReworkLock.Rows.Count > 0 Then
                                        Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                        Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                        If RDatediff > RLockedHours Then
                                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                            MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                            addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                            txtSerialNb.Clear()
                                            Exit Sub
                                        End If
                                        GoTo Jump1
                                    End If
                                End If

                                Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                If Datediff > LockedHours Then
                                    mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                    MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                    addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                    Exit Sub
                                End If
Jump1:
                            End If
                        Else
                            markStageOut()
                        End If
                    End If
#End Region
                Else
                    If datalockrelease.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
                    Else
#Region "Operation Locking"
                        If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                            Dim ProdID As String = 0
                            Dim WorkOID As String = 0
                            Dim LockedOperation As String = 0
                            Dim Flag As Integer = 0
                            Dim ExpDateTime As DataTable = New DataTable()
                            mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                            Dim LockedDB As DataTable = New DataTable()
                            LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                            If LockedDB.Rows.Count > 0 Then
                                If LockedDB.Rows.Count > 0 Then
                                    For j As Integer = 0 To LockedDB.Rows.Count - 1
                                        If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                            Flag = 1
                                            LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                        End If
                                    Next
                                End If
                                If Flag = 1 Then
                                    Dim Pid As New DataTable
                                    Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                    ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ExpDateTime.Rows.Count = 0 Then
                                        MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                        addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                        Exit Sub
                                    End If

                                    Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                                    If wipstage.Contains("[") And wipstage.Contains("]") Then
                                        Dim ReworkLock As New DataTable
                                        ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                        If ReworkLock.Rows.Count > 0 Then
                                            Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                            Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                            If RDatediff > RLockedHours Then
                                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                                MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                                addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                                txtSerialNb.Clear()
                                                Exit Sub
                                            End If
                                            GoTo Jump
                                        End If
                                    End If

                                    Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                    Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                    If Datediff > LockedHours Then
                                        mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                        MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                        addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                        Exit Sub
                                    End If
Jump:
                                End If
                            Else
                                markStageOut()
                            End If
                        End If
#End Region
                    End If
                End If
                'End of The Locking Stage In Sigma

            End If


        End If
    End Sub

    Private Sub TextBoxCatPcbaDataMatrix_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxSerialNumberDataMatrix.KeyDown
        SerialNb = txtSerialNb.Text
        Sn = txtSerialNb.Text
        If e.KeyCode = Keys.Enter Then
            Dim dataMatrix = TextBoxSerialNumberDataMatrix.Text.Split(";")

            If cmbProducts.Text.Contains("T09-Corvid") Then
                txtSerialNb.Text = mySig.GetCentumSerialNumberForCustomerSerialNumber(dataMatrix(0))
                'Start of The Locking Stage In Sigma
                Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
                If woNb Is Nothing Then
                    addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If
                Dim datalockrelease As DataTable
                datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
                If datalockrelease.Rows.Count = 0 Then

#Region "Operation Locking"
                    If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                        Dim ProdID As String = 0
                        Dim WorkOID As String = 0
                        Dim LockedOperation As String = 0
                        Dim Flag As Integer = 0
                        Dim ExpDateTime As DataTable = New DataTable()
                        mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                        Dim LockedDB As DataTable = New DataTable()
                        LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                        If LockedDB.Rows.Count > 0 Then
                            If LockedDB.Rows.Count > 0 Then
                                For j As Integer = 0 To LockedDB.Rows.Count - 1
                                    If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                        Flag = 1
                                        LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                    End If
                                Next
                            End If
                            If Flag = 1 Then
                                Dim Pid As New DataTable
                                Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                If ExpDateTime.Rows.Count = 0 Then
                                    MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                    addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                    txtSerialNb.Clear()
                                    Exit Sub
                                End If

                                Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                                If wipstage.Contains("[") And wipstage.Contains("]") Then
                                    Dim ReworkLock As New DataTable
                                    ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ReworkLock.Rows.Count > 0 Then
                                        Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                        Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                        If RDatediff > RLockedHours Then
                                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                            MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                            addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                            txtSerialNb.Clear()
                                            Exit Sub
                                        End If
                                        GoTo Jump1
                                    End If
                                End If

                                Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                If Datediff > LockedHours Then
                                    mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                    MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                    addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                    txtSerialNb.Clear()
                                    Exit Sub
                                End If
Jump1:
                            End If
                        Else
                            markStageOut()
                        End If
                    End If
#End Region
                Else
                    If datalockrelease.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
                    Else
#Region "Operation Locking"
                        If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                            Dim ProdID As String = 0
                            Dim WorkOID As String = 0
                            Dim LockedOperation As String = 0
                            Dim Flag As Integer = 0
                            Dim ExpDateTime As DataTable = New DataTable()
                            mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                            Dim LockedDB As DataTable = New DataTable()
                            LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                            If LockedDB.Rows.Count > 0 Then
                                If LockedDB.Rows.Count > 0 Then
                                    For j As Integer = 0 To LockedDB.Rows.Count - 1
                                        If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                            Flag = 1
                                            LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                        End If
                                    Next
                                End If
                                If Flag = 1 Then
                                    Dim Pid As New DataTable
                                    Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                                    ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                    If ExpDateTime.Rows.Count = 0 Then
                                        MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                        addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                        Exit Sub
                                    End If


                                    Dim wipstage = mySig.getWipStageForASerialNb(txtSerialNb.Text)
                                    If wipstage.Contains("[") And wipstage.Contains("]") Then
                                        Dim ReworkLock As New DataTable
                                        ReworkLock = mySig.ReworkExpLock(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                                        If ReworkLock.Rows.Count > 0 Then
                                            Dim RDatediff As Integer = ReworkLock.Rows(0)("DateDiff")
                                            Dim RLockedHours As Integer = Convert.ToInt32(ReworkLock.Rows(0)("Exphours") * 3600)
                                            If RDatediff > RLockedHours Then
                                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                                MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                                addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                                txtSerialNb.Clear()
                                                Exit Sub
                                            End If
                                            GoTo Jump
                                        End If
                                    End If

                                    Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                                    Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                                    If Datediff > LockedHours Then
                                        mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                        MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                        addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                        Exit Sub
                                    End If
Jump:
                                End If
                            Else
                                markStageOut()
                            End If
                        End If
#End Region
                    End If
                End If
                'End of The Locking Stage In Sigma
            End If

            If cmbStage.Text.Contains("PCBA LINKING WITH BOX") Then
                SetCatPcbaSerailNumberParameters(dataMatrix)
            End If

            If Not cmbProducts.Text.Contains("TR1-Trixell") Then
                TextBoxSerialNumberDataMatrix.Clear()
            End If

        End If
    End Sub

    Private Sub SetCatPcbaSerailNumberParameters(dataMatrix As String())
        For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
            If dataGridViewRow.Cells(1).Value = "PCBA Serial Number" Then
                dataGridViewRow.Cells(2).Value = dataMatrix(4)
            End If

            If dataGridViewRow.Cells(1).Value = "PCBA Part Number" Then
                dataGridViewRow.Cells(2).Value = dataMatrix(0)
            End If

        Next
    End Sub

    Private Sub TextBoxRevNo_Leave(sender As Object, e As EventArgs) Handles TextBoxRevNo.Leave
        ValidateRevNo()
    End Sub

    Function ValidateRevNo() As Boolean
        If Not TextBoxRevNo.Text.Trim.Length = 0 Then

            Dim productRevisoin = mySig.GetwonbProductRevNo(cmbWoNb.Text).ToUpper()

            If productRevisoin.Length = 1 Then
                productRevisoin = String.Format("0{0}", productRevisoin)
            End If

            If Not TextBoxRevNo.Text.ToUpper() = productRevisoin Then
                addStatus(String.Format("Invalid Product Revision {0}", TextBoxRevNo.Text), False)
                TextBoxRevNo.Clear()
                Return False
            Else
                Return True
            End If
        End If
        Return False
    End Function

    Sub ValidatePartNumber()
        If Not TextBoxPartNumber.Text.Trim.Length = 0 Then
            Try


                Dim partNumber = String.Empty
                Dim PartNumberRMA = String.Empty

                If cmbProducts.Text.Contains("R01-Rafael") Then

                    If cmbProducts.Text.ToUpper.Contains("_NEW") Then
                        partNumber = cmbProducts.Text.ToUpper().Substring(3, cmbProducts.Text.ToUpper().IndexOf("_NEW") - 3)
                    Else
                        partNumber = cmbProducts.Text.ToUpper().Substring(3, cmbProducts.Text.IndexOf(" (") - 3)
                    End If

                    If TextBoxPartNumber.Text.ToUpper() = partNumber Then
                        TextBoxRevNo.Focus()
                        Return
                    End If

                End If

                If cmbProducts.Text.Contains("TR1-Trixell") Then
                    Dim ProductName As DataTable = New DataTable()
                    ProductName = mySig.GetProductPartNo(productId_d)
                    If ProductName.Rows.Count > 0 Then
                        If cmbProducts.Text.Contains("_RMA") Then
                            PartNumberRMA = ProductName.Rows(0)("ProductCode").ToString() 'cmbProducts.Text.ToUpper().Substring(3, cmbProducts.Text.IndexOf("_RMA") - 3)
                        End If
                    End If
                    If ProductName.Rows.Count > 0 Then
                        partNumber = ProductName.Rows(0)("ProductCode").ToString() 'cmbProducts.Text.ToUpper().Substring(3, cmbProducts.Text.IndexOf(" (") - 5) 'I made it 5 prev it was 3 to avoid the stage out problem'
                    End If
                    If partNumber = TextBoxPartNumber.Text.ToUpper().Substring(0, TextBoxPartNumber.Text.IndexOf("-")) Or PartNumberRMA = TextBoxPartNumber.Text.ToUpper().Substring(0, TextBoxPartNumber.Text.IndexOf("-")) Then
                        txtSerialNb.Clear()
                        txtSerialNb.Focus()
                        Return
                    End If

                End If
            Catch ex As Exception

            End Try

            addStatus(String.Format("Invalid Product Part Number {0}", TextBoxPartNumber.Text), False)
            TextBoxPartNumber.Clear()
        End If
    End Sub
    Private Sub TextBoxPartNumber_Leave(sender As Object, e As EventArgs) Handles TextBoxPartNumber.Leave
        ValidatePartNumber()
    End Sub

    Sub ClearPartNumberAndRevNo()
        TextBoxPartNumber.Clear()
        TextBoxRevNo.Clear()
    End Sub

    Private Sub DefectCodeComboBox_Leave(sender As Object, e As EventArgs) Handles DefectCodeComboBox.Leave
        If DefectCodeComboBox.SelectedIndex = -1 Then
            MsgBox("Enter a valid defect code")
            DefectCodeComboBox.Text = String.Empty
        End If
    End Sub

    Private Sub ButtonWorkOrderStageIn_Click(sender As Object, e As EventArgs) Handles ButtonWorkOrderStageIn.Click
        SerialNb = txtSerialNb.Text
        Sn = txtSerialNb.Text
        btnWoStageOut.Visible = False

        'Start of The Locking Stage In Sigma
        If (cmbStage.Text.Contains("IONIC CONTAMINATION TEST")) Then

        Else
            Dim woNb As String = mySig.getWorkOrderNbForASerialNb(txtSerialNb.Text)
            If woNb Is Nothing Then
                addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
                txtSerialNb.Text = ""
                Exit Sub
            End If
        End If
        Dim datalockrelease As DataTable
        datalockrelease = mySig.OperationLockRelease(Sn.ToString(), bookingStage.ToString())
        If datalockrelease.Rows.Count = 0 Then

#Region "Operation Locking"
            If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                Dim ProdID As String = 0
                Dim WorkOID As String = 0
                Dim LockedOperation As String = 0
                Dim Flag As Integer = 0
                Dim ExpDateTime As DataTable = New DataTable()
                mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                Dim LockedDB As DataTable = New DataTable()
                LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                If LockedDB.Rows.Count > 0 Then
                    If LockedDB.Rows.Count > 0 Then
                        For j As Integer = 0 To LockedDB.Rows.Count - 1
                            If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                Flag = 1
                                LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                            End If
                        Next
                    End If
                    If Flag = 1 Then
                        Dim Pid As New DataTable
                        Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                        ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                        If ExpDateTime.Rows.Count = 0 Then
                            MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                            addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                            Exit Sub
                        End If
                        Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                        Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                        If Datediff > LockedHours Then
                            mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                            MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                            addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                            Exit Sub
                        End If
                    End If
                End If
            End If
#End Region
        Else
            If datalockrelease.Rows(0)("Stage").ToString().Contains(bookingStage.ToString().Trim()) Then
            Else
#Region "Operation Locking"
                If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
                    Dim ProdID As String = 0
                    Dim WorkOID As String = 0
                    Dim LockedOperation As String = 0
                    Dim Flag As Integer = 0
                    Dim ExpDateTime As DataTable = New DataTable()
                    mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
                    Dim LockedDB As DataTable = New DataTable()
                    LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
                    If LockedDB.Rows.Count > 0 Then
                        If LockedDB.Rows.Count > 0 Then
                            For j As Integer = 0 To LockedDB.Rows.Count - 1
                                If bookingStage = LockedDB.Rows(j)("OperationName") Then
                                    Flag = 1
                                    LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                                End If
                            Next
                        End If
                        If Flag = 1 Then
                            Dim Pid As New DataTable
                            Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                            ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                            If ExpDateTime.Rows.Count = 0 Then
                                MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                                addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                                Exit Sub
                            End If
                            Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                            Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                            If Datediff > LockedHours Then
                                mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                                MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                                addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                                Exit Sub
                            End If
                        End If
                    End If
                End If
#End Region
            End If
        End If
        'End of The Locking Stage In Sigma


        Dim woNb1 As String = mySig.getWorkOrderNbForASerialNb(Sn.ToString())
        If woNb1 Is Nothing Then
            addStatus("Serial number '" & txtSerialNb.Text & "' does not belong to any work order", True)
            txtSerialNb.Text = ""
            Exit Sub
        End If

        If MsgBox(cmbStage.Text & " - Stage booking will be done for all serial numbers in this work order. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
            Exit Sub
        End If

        Dim woId As Long = CLng(cmbWoNb.SelectedValue)
        Dim woSlNbsList As New List(Of String)
        woSlNbsList.Clear()
        Dim stagedOutQty As Long = 0
        Dim Product_Name As DataTable = New DataTable()
        Dim Batchqtydb As DataTable = New DataTable()
        If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Or cmbStage.Text.Contains("DYNE TEST") Then
            'woSlNbsList = mySig.getAllSerialNumbersForAWorkOrderId_BatchSplit(woId)
            If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Then
                woSlNbsList = mySig.getAllSerialNumbersForAWorkOrderId_BatchSplit_temp(woId)
            End If
            If cmbStage.Text.Contains("DYNE TEST") Then
                woSlNbsList = mySig.getAllSerialNumbersForAWorkOrderId_BatchSplit_DynTest(woId)
            End If
            Dim currentStageGroup As String = ""
            Product_Name = mySig.getPrdNameAndWoIdForASerialNb(Sn.ToString())
            Batchqtydb = mySig.ProductBatchQty(Product_Name.Rows(0)("ProductID"))
            Dim Batchqty As Integer

            If cmbStage.Text.Contains("IONIC CONTAMINATION TEST") Then
                If IsDBNull(Batchqtydb.Rows(0)("BatchQty")) Then
                    Batchqty = -1
                Else
                    Batchqty = Batchqtydb.Rows(0)("BatchQty")
                End If
                If Batchqty = -1 Then
                    GoTo jump
                End If
            End If

            If cmbStage.Text.Contains("DYNE TEST") Then
                If IsDBNull(Batchqtydb.Rows(0)("DynTestBatchQty")) Then
                    Batchqty = -1
                Else
                    Batchqty = Batchqtydb.Rows(0)("DynTestBatchQty")
                End If
                If Batchqty = -1 Then
                    GoTo jump
                End If
            End If

            Dim Coounts As Integer
            If woSlNbsList.Count > Batchqty Then
                MsgBox("We Have Found That The Batch Quantity For This Product is " & Batchqty.ToString() & "")
                Coounts = Batchqty
            Else
                MsgBox("We Have Found That The Batch Quantity For This Product is  '" & Batchqty.ToString() & "'  But Only '" & woSlNbsList.Count & "' Board Present In This Stage")
                Coounts = woSlNbsList.Count
            End If
            For i = 0 To Coounts - 1
                'Dim currentStage As String = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), woSlNbsList.Item(i), currentStageGroup)
                'If currentStage = cmbStage.Text Then
                Application.DoEvents()
                Me.txtSerialNb.Text = woSlNbsList.Item(i)
                markStageOut()
                stagedOutQty = stagedOutQty + 1
                'End If
            Next
            addStatus("The Batch Quantity For This Product " & Product_Name.ToString() & " Is " & Batchqty.ToString() & "", True)
        Else
jump:

            woSlNbsList = mySig.getAllSerialNumbersForAWorkOrderId(woId)
            Dim currentStageGroup As String = ""
            For i = 0 To woSlNbsList.Count - 1
                Dim currentStage As String = mySig.getCurrentStageForASerialNb(CLng(cmbWoNb.SelectedValue), woSlNbsList.Item(i), currentStageGroup)
                If currentStage = cmbStage.Text Then
                    Application.DoEvents()
                    Me.txtSerialNb.Text = woSlNbsList.Item(i)
                    markStageOut()
                    stagedOutQty = stagedOutQty + 1
                End If
            Next
        End If
        If stagedOutQty = 0 Then
            addStatus("No serial numbers available in WIP stage " & cmbStage.Text & " in this work order", True)
        Else
            addStatus("Stage booking done", True)
            txtSerialNb.Clear()
        End If
        'markStageOut()
        btnWoStageOut.Visible = True

    End Sub

    Private Sub ButtonAddDefect_Click(sender As Object, e As EventArgs) Handles ButtonAddDefect.Click
        If Not (BindingNavigatorPositionItem.Text = "0") And PanelRepairAction.Visible Then
            If ComponentLocationTextBox.Text.Trim.Length = 0 Then
                MsgBox("Please Update Location")
                Return
            End If
        End If

        WorkOrderOpSerialNbRejectionsBindingSource.AddNew()
        If cmbDefectType.SelectedIndex = -1 Then cmbDefectType.SelectedIndex = 0
        Me.DefectCodeComboBox.Focus()
    End Sub

    Private Sub TextBoxTopSerialNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxTopSerialNumber.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBoxBotSerialNumber.Focus()
        End If
    End Sub

    Private Sub TextBoxBotSerialNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxBotSerialNumber.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtSerialNb.Clear()
            txtSerialNb.Focus()
        End If
    End Sub

    'Private Sub BtnFetchResult_Click(sender As Object, e As EventArgs) Handles BtnFetchResult.Click

    '    Dim LocationPath = ConfigurationManager.AppSettings("LocPath").ToString()
    '    Dim text As StringBuilder = New StringBuilder()
    '    Dim files() As String = IO.Directory.GetFiles(LocationPath)
    '    For Each file As String In files
    '        Dim fi As New IO.FileInfo(file)
    '        Dim justFileName As String = fi.Name
    '        Dim Split1 As String() = justFileName.Split(" ")
    '        If Split1(0).ToString().ToUpper().Contains("PDF") Then
    '            Split1 = justFileName.Split(".")
    '        End If
    '        If SerialNb.ToString() <> "0" Then
    '            Dim Mod_SerialNO As String = Regex.Replace(SerialNb.ToString().Trim().ToUpper(), "[^A-Za-z0-9\-/]", "")
    '            If Mod_SerialNO.ToString().Trim().ToUpper() = Split1(0).ToString().ToUpper() Then
    '                Using reader As PdfReader = New PdfReader("" + LocationPath + "" + justFileName + "")
    '                    For i As Integer = 1 To reader.NumberOfPages
    '                        text.Append(PdfTextExtractor.GetTextFromPage(reader, i))
    '                    Next
    '                End Using
    '                Dim s As String
    '                s = text.ToString()
    '                Dim r As Match = Regex.Match(s, "\bResult\b\:\s*(\d+(\.\d{1,6})+)", RegexOptions.IgnoreCase)
    '                Dim FailerPoint_Split1 As String() = New String() {"Failpoint: "}
    '                Dim FailerPoint_Split As String() = s.Split(FailerPoint_Split1, StringSplitOptions.RemoveEmptyEntries)
    '                Dim FailerPoint_Split2 As String() = New String() {" "}
    '                Dim FailPoint As String() = FailerPoint_Split(1).Split(FailerPoint_Split2, StringSplitOptions.RemoveEmptyEntries)
    '                If r.Success = True Then 'Match found.
    '                    Dim Ref As Decimal = Decimal.Parse(r.Groups(1).Value)
    '                    For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
    '                        If dataGridViewRow.Cells(1).Value = "Test Result Value" Then
    '                            dataGridViewRow.Cells(2).Value = Convert.ToDecimal(Ref)
    '                            If Convert.ToDecimal(Ref) > Convert.ToDecimal(FailPoint(0)) Then
    '                                dataGridViewRow.Cells(2).Style.BackColor = Color.Red
    '                                cmbPassFail.SelectedIndex = 1
    '                                cmbPassFail.Enabled = True
    '                            Else
    '                                dataGridViewRow.Cells(2).Style.BackColor = Color.LightGreen
    '                                cmbPassFail.SelectedIndex = 0
    '                                cmbPassFail.Enabled = True
    '                            End If
    '                        End If
    '                    Next
    '                    Dim PartNo As String() = New String() {"Lot / Part No: "}
    '                    Dim PartNo_Split1 As String() = s.Split(PartNo, StringSplitOptions.RemoveEmptyEntries)
    '                    Dim PartNo_Split2 As String() = New String() {" %"}
    '                    Dim SerialNo As String() = PartNo_Split1(1).Split(PartNo_Split2, StringSplitOptions.RemoveEmptyEntries)
    '                    If SerialNo.ToString() <> "" Then
    '                        For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
    '                            If dataGridViewRow.Cells(1).Value = "Tested Serial No / Panel ID" Then
    '                                dataGridViewRow.Cells(2).Value = SerialNo(0).ToString().Trim()
    '                            End If
    '                        Next
    '                    End If
    '                    System.IO.File.Delete(file)
    '                    Exit Sub
    '                End If
    '            End If
    '            If file Is files.Last Then
    '                If SerialNb.ToString().Trim().ToUpper() = Split1(0).ToString().ToUpper() Then
    '                    Using reader As PdfReader = New PdfReader("" + LocationPath + "" + justFileName + "")
    '                        For i As Integer = 1 To reader.NumberOfPages
    '                            text.Append(PdfTextExtractor.GetTextFromPage(reader, i))
    '                        Next
    '                    End Using
    '                    Dim s As String
    '                    s = text.ToString()
    '                    Dim r As Match = Regex.Match(s, "\bResult\b\:\s*(\d+(\.\d{1,6})+)", RegexOptions.IgnoreCase)
    '                    Dim FailerPoint_Split1 As String() = New String() {"Failpoint: "}
    '                    Dim FailerPoint_Split As String() = s.Split(FailerPoint_Split1, StringSplitOptions.RemoveEmptyEntries)
    '                    Dim FailerPoint_Split2 As String() = New String() {" "}
    '                    Dim FailPoint As String() = FailerPoint_Split(1).Split(FailerPoint_Split2, StringSplitOptions.RemoveEmptyEntries)
    '                    If r.Success = True Then 'Match found.
    '                        Dim Ref As Decimal = Decimal.Parse(r.Groups(1).Value)
    '                        For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
    '                            If dataGridViewRow.Cells(1).Value = "Test Result Value" Then
    '                                dataGridViewRow.Cells(2).Value = Convert.ToDecimal(Ref)
    '                                dataGridViewRow.Cells(2).ReadOnly = True
    '                                If Convert.ToDecimal(Ref) > Convert.ToDecimal(FailPoint(0)) Then
    '                                    dataGridViewRow.Cells(2).Style.BackColor = Color.Red
    '                                    cmbPassFail.SelectedIndex = 1
    '                                    cmbPassFail.Enabled = True
    '                                Else
    '                                    dataGridViewRow.Cells(2).Style.BackColor = Color.LightGreen
    '                                    cmbPassFail.SelectedIndex = 0
    '                                    cmbPassFail.Enabled = True
    '                                End If
    '                            End If
    '                        Next
    '                        Dim word As String() = New String() {"Lot / Part No: "}
    '                        Dim wordArr As String() = s.Split(word, StringSplitOptions.RemoveEmptyEntries)
    '                        Dim word1 As String() = New String() {" %"}
    '                        Dim test As String() = wordArr(1).Split(word1, StringSplitOptions.RemoveEmptyEntries)
    '                        If test.ToString() <> "" Then
    '                            For Each dataGridViewRow As DataGridViewRow In OperationParametersListDataGridView.Rows
    '                                If dataGridViewRow.Cells(1).Value = "Tested Serial No / Panel ID" Then
    '                                    dataGridViewRow.Cells(2).Value = test(0).ToString().Trim()
    '                                    dataGridViewRow.Cells(2).ReadOnly = True
    '                                End If
    '                            Next
    '                        End If
    '                        System.IO.File.Delete(file)
    '                        Exit Sub
    '                    End If
    '                Else
    '                    MsgBox("File not found for the scanned serial no in the specified folder")
    '                End If
    '            End If
    '        Else
    '            MsgBox("File not found for the scanned serial no in the specified folder")
    '        End If
    '    Next
    'End Sub

    Protected Sub Locking()
        If cmbPassFail.Text = "Fail" Or cmbPassFail.Text = "Pass" Then
            Dim ProdID As String = 0
            Dim WorkOID As String = 0
            Dim LockedOperation As String = 0
            Dim Flag As Integer = 0
            Dim ExpDateTime As DataTable = New DataTable()
            mySig.getPrdIdAndWoIdForASerialNb(Sn.ToString(), ProdID, WorkOID)
            Dim LockedDB As DataTable = New DataTable()
            LockedDB = mySig.GetLockDetails(ProdID.ToString(), WorkOID.ToString(), Sn.ToString())
            If LockedDB.Rows.Count > 0 Then
                If LockedDB.Rows.Count > 0 Then
                    For j As Integer = 0 To LockedDB.Rows.Count - 1
                        If bookingStage = LockedDB.Rows(j)("OperationName") Then
                            Flag = 1
                            LockedOperation = LockedDB.Rows(j)("OperationName_Locked").ToString()
                        End If
                    Next
                End If
                If Flag = 1 Then
                    Dim Pid As New DataTable
                    Pid = mySig.ProductNameFromSerailNo(Sn.ToString())
                    ExpDateTime = mySig.ExpDate(Sn.ToString(), LockedOperation.ToString(), Pid.Rows(0)("ProductID").ToString())
                    If ExpDateTime.Rows.Count = 0 Then
                        MsgBox("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product engineer")
                        addStatus("locked operation '" + LockedOperation.ToString() + "' is not found in workorder please contact product enginee", False)
                        Exit Sub
                    End If
                    Dim Datediff As Integer = ExpDateTime.Rows(0)("DateDiff")
                    Dim LockedHours As Integer = Convert.ToInt32(ExpDateTime.Rows(0)("Exphours") * 3600)
                    If Datediff > LockedHours Then
                        mySig.Insert_ExpOpeTimeBoards(Sn.ToString(), Convert.ToDateTime(ExpDateTime.Rows(0)("Expdatetime")), Convert.ToDateTime(ExpDateTime.Rows(0)("OutDateTime")), WorkOID.ToString())
                        MsgBox("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team")
                        addStatus("Operation-Time For This Serial No '" & Sn.ToString() & "' Has Exceeded To Perform This Operation Please Contact Quality Team", False)
                        Exit Sub
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Application.Exit()
    End Sub

    Private Sub FaceAuthTimer_Tick(sender As Object, e As EventArgs) Handles FaceAuthTimer.Tick
        If faceAuthRequired Then faceAuth.RequestScan(currentUserName) 'heartbeat keeps beacon scanning
        updateFaceAuthIndicator()
    End Sub

    ''' <summary>Re-evaluate the face auth state, update the indicator light
    ''' and lock/unlock the booking controls. Status list gets one entry per
    ''' state CHANGE only (no spam every 5 seconds).</summary>
    Private Sub updateFaceAuthIndicator()
        If Not faceAuthRequired Then Exit Sub

        Dim state As clsFaceAuth.FaceState = faceAuth.Evaluate(currentUserName)

        Select Case state
            Case clsFaceAuth.FaceState.Green
                Dim label As String = "Verified · " & currentUserName
                If faceAuth.LastSimilarity > 0 Then
                    label &= " · " & faceAuth.LastSimilarity.ToString("0.00")
                End If
                faceIndicator.SetState(state, label)
                applyFaceAuthLock(True)
            Case Else
                'Amber and Red both lock booking; they differ in color/message
                faceIndicator.SetState(state, faceAuth.StatusText)
                applyFaceAuthLock(False)
        End Select

        If state <> lastFaceState Then
            addStatus("Face auth: " & faceAuth.StatusText, False)
            lastFaceState = state
        End If
    End Sub

    ''' <summary>Visual layer of the face auth lock — the enforcing check is
    ''' at the top of markStageOut(). Only ever toggled when the selected
    ''' stage requires face auth.</summary>
    Private Sub applyFaceAuthLock(ByVal unlocked As Boolean)
        txtSerialNb.Enabled = unlocked
        cmbPassFail.Enabled = unlocked
        btnSave.Enabled = unlocked
    End Sub

    Private Sub FrmStageOut_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove
        resetIdleTimer()
    End Sub

    Private Sub txtSerialNb_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSerialNb.KeyPress
        resetIdleTimer()
    End Sub
    Private Sub lnkQualityAlert_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkQualityAlert.LinkClicked
        Dim Project As String = "Thales"

        If cmbProducts.Text.StartsWith("LM1") Or cmbProducts.Text.StartsWith("LM2") Then
            Project = "Lam Research"
        End If

        For Each link In lnkQualityAlert.Text.Split(",")
            If Not link = "" Then
                Dim filepath As String = String.Format("\\centumfs\ems\FUNCTIONS\QUALITY\Quality alerts\{0}\{1}", Project, cmbProducts.Text.ToUpper().Substring(0, 3))
                Process.Start(filepath & "\" & link)
            End If
        Next
        'Dim filepath As String = String.Format("\\centumfs\ems\FUNCTIONS\QUALITY\Quality alerts\{0}\{1}", Project, cmbProducts.Text.ToUpper().Substring(0, 3))
        'Process.Start(filepath & "\" & lnkQualityAlert.Text)
        lnkQualityAlert.LinkVisited = True
    End Sub

    Private Sub TextBoxMacId_KeyUp(sender As Object, e As KeyEventArgs) Handles TextBoxMacId.KeyUp

    End Sub

    Private Sub TextBoxMacId_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxMacId.KeyDown

#Region "Functional Test MAC ID link "

        If e.KeyCode = Keys.Enter Then

            Dim ProductCode = cmbProducts.Text.ToUpper().Substring(0, cmbProducts.Text.IndexOf(" (") - 0)

            Dim woOpSlNbId As Long = mySig.GetWorkorderOpsrialnumid(SerialNb.ToString())

            If (cmbProducts.Text.Contains("T17ADEC106520000")) And cmbStage.Text.Contains("FUNCTIONAL TEST") Then

                Dim MACId As String
                MACId = TextBoxMacId.Text
                If TextBoxMacId.Text = "" Then
                    MsgBox("Please scan the MAC ID")
                    Exit Sub
                End If
                If SerialNb = "" Then
                    MsgBox("Please Enter serial number")
                    Exit Sub
                End If

                Dim CheckmacId As DataTable = New DataTable()
                Dim AppendMachId As DataTable = New DataTable()
                Dim CheckDuplictMachId As DataTable = New DataTable()


                CheckmacId = mySig.CheckMacIDAvl(ProductCode.ToString(), MACId.ToString())

                CheckDuplictMachId = mySig.CheckDuplictMachId(MACId.ToString())

                Dim pattern As String = "^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$"
                Dim regex As New Regex(pattern)

                If regex.IsMatch(TextBoxMacId.Text) Then

                Else
                    MessageBox.Show("Invalid MAC ID format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                If CheckmacId.Rows.Count > 0 Then

                    If CheckDuplictMachId.Rows.Count > 0 Then
                        MsgBox("The Scanned MAC Id is alredy linked")
                        txtSerialNb.Text = ""
                        TextBoxMacId.Text = ""
                        Exit Sub
                    Else
                        If MessageBox.Show("Do you want to link Mac Id .?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                            mySig.appendMachID(woOpSlNbId, SerialNb.ToString(), MACId.ToString())
                            'MsgBox("MAC Id is linked successfully with serial no:" + SerialNb)
                            addStatus("MAC Id -" + MACId + "- is linked successfully with serial no -" + SerialNb, False)
                            txtSerialNb.Text = ""
                            TextBoxMacId.Text = ""
                        End If
                    End If

                Else

                    MsgBox("Scanned MAC Id is not available")
                    txtSerialNb.Text = ""
                    TextBoxMacId.Text = ""
                    Exit Sub

                End If
                TextBoxMacId.Text = ""
            End If
        End If

#End Region
    End Sub


    Private Sub OperationParametersListDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles OperationParametersListDataGridView.CellContentClick

    End Sub

    Private Sub CmbDFM_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbDFM.SelectedIndexChanged
        If CmbDFM.SelectedItem = "P1" Then
            DefectCodeComboBox.Text = "Solder bridging"
            RepairActionComboBox.Text = "DFM"
            ComponentLocationTextBox.Text = "P1"
            QuantityTextBox.Text = 1
            TechnologyComboBox.Text = "Typical solder & Non solder"
            ComponentLocationTextBox.Focus()
            RepairDescriptionTextBox.Focus()
        ElseIf CmbDFM.SelectedItem = "P2" Then
            DefectCodeComboBox.Text = "Open Solder"
            RepairActionComboBox.Text = "DFM"
            ComponentLocationTextBox.Text = "P2"
            QuantityTextBox.Text = 1
            TechnologyComboBox.Text = "Typical solder & Non solder"
            ComponentLocationTextBox.Focus()
            RepairDescriptionTextBox.Focus()

        End If
    End Sub

    Private Function PanelStageOut() As Boolean
        Try
            If TxtPanelID.Text.Length > 0 Then
                Dim panelNb As Long = CLng(TxtPanelID.Text.Replace("-T", "").Replace("-B", ""))
                If Not serialnumbersforapanelnumber.ContainsKey(panelNb) Then
                    Return False
                End If
                Dim slNbsList As List(Of String) = serialnumbersforapanelnumber(panelNb)
                For i = 0 To slNbsList.Count - 1
                    If i = 0 And Panelserials = False Then
                        txtSerialNb.Text = slNbsList(i)
                        txtSerialNb.Focus()
                        Dim keyEventArgs As New KeyEventArgs(Keys.Enter)
                        txtSerialNb_KeyDown(txtSerialNb, keyEventArgs)
                        Panelserials = True
                    ElseIf i > 0 Then
                        Dim sl = slNbsList(0)
                        If mySig.maxWorkopid(sl) = True Then
                            'isExited = True
                            'Exit For
                            If i > runcount Then
                                txtSerialNb.Text = slNbsList(i)
                                cmbPassFail.Text = "Pass"
                                runcount = i

                                btnSave.PerformClick()
                                If Not TxtPanelID.Text.Length > 0 Then
                                    Exit For
                                End If

                            End If

                        End If
                    End If
                    myslno = txtSerialNb.Text
                Next
                If runcount = slNbsList.Count - 1 Then
                    runcount = 0
                    TxtPanelID.Clear()
                    btnSave.PerformClick()
                    Panelserials = False
                    Return True
                End If
            Else
                'Return False

            End If
        Catch ex As Exception

        End Try
        'Return False
    End Function

    Private Function BoxIDStageOut() As Boolean
        Try
            If TxtPanelID.Text.Length > 0 Then
                Dim panelNb As String = TxtPanelID.Text
                Dim slNbsList As List(Of String) = mySig.getSlnosforBoxId(panelNb)
                For i = 0 To slNbsList.Count - 1
                    If i = 0 And Panelserials = False Then
                        txtSerialNb.Text = slNbsList(i)
                        txtSerialNb.Focus()
                        Dim keyEventArgs As New KeyEventArgs(Keys.Enter)
                        txtSerialNb_KeyDown(txtSerialNb, keyEventArgs)
                        Panelserials = True
                    ElseIf i > 0 Then
                        Dim sl = slNbsList(0)
                        If mySig.maxWorkopid(sl) = True Then
                            'isExited = True
                            'Exit For
                            If i > runcount Then
                                txtSerialNb.Text = slNbsList(i)
                                cmbPassFail.Text = "Pass"
                                runcount = i
                                btnSave.PerformClick()
                                If Not TxtPanelID.Text.Length > 0 Then
                                    Exit For
                                End If

                            End If

                        End If
                    End If
                    myslno = txtSerialNb.Text
                Next
                If runcount = slNbsList.Count - 1 Then
                    runcount = 0
                    TxtPanelID.Clear()
                    btnSave.PerformClick()
                    Panelserials = False
                    Return True
                End If
            Else
                'Return False

            End If
        Catch ex As Exception

        End Try
        'Return False
    End Function

    Dim Panelserials As Boolean = False
    Dim isExited As Boolean = False
    Dim myslno As String
    Dim runcount As Integer


    Private Sub TxtPanelID_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtPanelID.KeyDown
        If e.KeyCode = Keys.Enter Then
            If TxtPanelID.Text.Length <> 0 Then 'And cmbStage.Text.Contains("WAVE SOLDERING") And cmbProducts.Text.Contains("S09") Then
                If cmbNotSerialNumber.Text = "Panel ID" And cmbPassFail.Text = "Pass" Then
                    If TxtPanelID.Text.EndsWith("-T") Or TxtPanelID.Text.EndsWith("-B") Then
                        PanelStageOut()
                    End If
                ElseIf cmbNotSerialNumber.Text = "BOX ID" Then
                    BoxIDStageOut()
                ElseIf cmbNotSerialNumber.Text = "NG Base Code" Then
                    If bookingStage = "PRE EOL+QR SCANNING" Then
                        Dim latestQr As String = mySig.GetLatestQrByToken(TxtPanelID.Text)
                        Dim mappedQR = InitoTestLogCapture.GetFullQrMap(latestQr)

                        txtSerialNb.Text = mappedQR("pcba")
                        TxtPanelID.Clear()
                        txtSerialNb_KeyDown(txtSerialNb, New KeyEventArgs(Keys.Enter))

                    ElseIf bookingStage = "EOL + QR SCANNING" Then
                        Dim latestQr As String = mySig.GetLatestQrByTokenAndStation(TxtPanelID.Text, "preeol")
                        Dim mappedQR = InitoTestLogCapture.GetFullQrMap(latestQr)
                        If (mappedQR("component_id") <> TxtPanelID.Text) Or (InitoTestLogCapture.GetFullQrMap(mySig.GetLatestQrByToken(TxtPanelID.Text))("status").ToUpper <> "PASS") Then
                            addStatus("The scanned base code is either wrong or it is failed in EOL", True)
                            TxtPanelID.Clear()
                            Exit Sub
                        End If
                        txtSerialNb.Text = mappedQR("pcba")
                        TxtPanelID.Clear()
                        txtSerialNb_KeyDown(txtSerialNb, New KeyEventArgs(Keys.Enter))

                    End If
                ElseIf cmbNotSerialNumber.Text = "IWR Number" And cmbProducts.Text.Contains("IN1") Then
                    ' NG kit/FG products must be staged out by scanning the full QR datamatrix at
                    ' ACCESSORIES PACKING and FINAL VISUAL INSPECTION 2 (so the IWR/GS1 marriage checks
                    ' are meaningful). The plain-IWR path auto-derives the datamatrix from the IWR, which
                    ' would trivially satisfy those checks - block it at these stages.
                    Dim ngPlainIwr As String = cmbProducts.Text.ToUpper()
                    If (cmbStage.Text.Contains("ACCESSORIES PACKING") OrElse cmbStage.Text.Contains("FINAL VISUAL INSPECTION 2")) AndAlso
                       (ngPlainIwr.Contains("IN1NG000-020_A") OrElse ngPlainIwr.Contains("IN1NG000-031_A") OrElse
                        ngPlainIwr.Contains("IN1NG000-021_D") OrElse ngPlainIwr.Contains("IN1NG000-037_A") OrElse
                        ngPlainIwr.Contains("IN1NG000-038_A")) Then
                        addStatus("Scan the full QR datamatrix as the serial number - plain IWR entry is not allowed for this product.", True)
                        MsgBox("Please scan the full QR datamatrix (not the plain IWR Number) to stage out this product.", MsgBoxStyle.Exclamation)
                        TxtPanelID.Clear()
                        Return
                    End If
                    If mySig.getWipStageForASerialNb(mySig.getParentSerialNumberForSubAssemblySerialNumber(TxtPanelID.Text)) <> "Closed" Then
                        addStatus("The Main board serial number has not completed FQA", True)
                        Return
                    End If
                    Dim IWRDatamatrix As String = mySig.getIWRDatamatrix(TxtPanelID.Text, cmbWoNb.SelectedValue)
                    txtSerialNb.Text = IWRDatamatrix
                    TxtPanelID.Clear()
                    ' Legitimate IWR-resolved entry - let the IWR-only stage guard pass this through.
                    ngIwrResolvedEntry = True
                    txtSerialNb_KeyDown(txtSerialNb, New KeyEventArgs(Keys.Enter))
                ElseIf cmbNotSerialNumber.Text = "IWR QR" And cmbProducts.Text.Contains("IN1") Then
                    Dim matches As MatchCollection = Regex.Matches(TxtPanelID.Text, "\((\d+)\)([^\(]+)")
                    Dim iWRNumber As String = matches(1).Groups(2).Value
                    Dim mainboardSerial As String = mySig.getParentSerialNumberForSubAssemblySerialNumber(iWRNumber)
                    txtSerialNb.Text = mainboardSerial
                    TxtPanelID.Clear()
                    txtSerialNb_KeyDown(txtSerialNb, New KeyEventArgs(Keys.Enter))
                End If

            End If

        End If

    End Sub
    Public Function RemoveIllegalDirectoryCharacters(input As String) As String
        Dim invalidChars As Char() = System.IO.Path.GetInvalidFileNameChars()
        Dim cleanName As String = New String(input.Where(Function(c) Not invalidChars.Contains(c)).ToArray())
        Return cleanName
    End Function

    Private Sub AddWatermarkToImage(sourceImagePath As String, targetImagePath As String, watermarkText As String)
        ' Read image into memory
        Dim imgBytes As Byte() = File.ReadAllBytes(sourceImagePath)
        Using ms As New MemoryStream(imgBytes)
            Using originalImage As Drawing.Image = Drawing.Image.FromStream(ms)
                ' Clone the image to avoid GDI+ issues
                Using image As New Bitmap(originalImage)
                    Using graphics As Graphics = Graphics.FromImage(image)
                        ' Set font size and measure text
                        Dim initialFontSize As Integer = 15
                        Dim font As New Drawing.Font("Arial", initialFontSize, FontStyle.Bold, GraphicsUnit.Pixel)

                        ' Ensure text size fits within image
                        Dim textSize As SizeF = graphics.MeasureString(watermarkText, font)
                        While textSize.Width > image.Width OrElse textSize.Height > image.Height
                            initialFontSize -= 1
                            font = New Drawing.Font("Arial", initialFontSize, FontStyle.Bold, GraphicsUnit.Pixel)
                            textSize = graphics.MeasureString(watermarkText, font)
                        End While

                        ' Position watermark at bottom-right
                        Dim x As Integer = image.Width - CInt(textSize.Width) - 10
                        Dim y As Integer = image.Height - CInt(textSize.Height) - 10

                        ' Draw watermark with black brush
                        Using brush As New SolidBrush(Color.Black)
                            graphics.DrawString(watermarkText, font, brush, New PointF(x, y))
                        End Using
                    End Using

                    ' Ensure the target file is not in use before saving
                    If File.Exists(targetImagePath) Then
                        File.SetAttributes(targetImagePath, FileAttributes.Normal) ' Remove Read-Only attribute
                        File.Delete(targetImagePath)
                    End If

                    ' Save image as JPEG to avoid format issues
                    image.Save(targetImagePath, Imaging.ImageFormat.Jpeg)
                End Using
            End Using
        End Using
    End Sub


    Private Sub Getselectivesolderingline5parameters()
        Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()

        If OperationParametersListDataGridView.Rows.Count < 10 Then

            If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
            If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))
            Dim parameterdatable = mySig.GetSelectiveSolderingparameters("line-5")

            For Each row As DataRow In parameterdatable.Rows
                Dim param As String = row("Selectiveline5parameters").ToString()
                Dim newrow As DataRow = dt.NewRow()
                newrow("ParameterName") = param
                dt.Rows.Add(newrow)
            Next

            Dim selectedIndex As Integer = OperationParametersListDataGridView.CurrentRow.Index
            If selectedIndex >= 0 AndAlso selectedIndex < OperationParametersListDataGridView.Rows.Count Then
                OperationParametersListDataGridView.Rows(selectedIndex).Cells("ParameterValue").Value = cmbPrmOptions.Text
            End If

            'For Each kvp As KeyValuePair(Of String, String) In dict
            '    Dim newRow As DataRow = dt.NewRow()
            '    newRow("ParameterName") = kvp.Key
            '    'newRow("ParameterValue") = kvp.Value
            '    dt.Rows.Add(newRow)
            'Next

            Me.OperationParametersListDataGridView.DataSource = dt
            Me.DataSetPPC.OperationParametersList.Merge(dt)
        End If

        If OperationParametersListDataGridView.Rows.Count > 10 Then

            Dim chosenFile As String = Nothing
            Dim dict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

            Using dvImpersonator As New dvImpersonator()
                dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

                Dim folderPath As String = mySig.GetSpecificReturnValue("FrmStageOut", "SelectiveSolderingPathline5", "LM1", "none")

                If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
                If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))

                Dim targetParameter As String = "Solder1DownPartTempPV"
                Dim targetSection As String = "SD1"

                Dim latestFile As String = Nothing
                Dim latestTime As DateTime = DateTime.MinValue

                Try

                    Dim cutoffDate As DateTime = DateTime.UtcNow.AddDays(-1)

                    For Each file In Directory.EnumerateFiles(folderPath, "*.txt")

                        Dim writeTime = System.IO.File.GetLastWriteTimeUtc(file)

                        If writeTime < cutoffDate Then
                            Continue For
                        End If

                        Try
                            Dim doc As XDocument = XDocument.Load(file)

                            Dim exists =
                            doc.<PCBData>.Elements(targetSection) _
                               .Elements(targetParameter) _
                               .Any()

                            If exists AndAlso writeTime > latestTime Then
                                latestTime = writeTime
                                latestFile = file
                            End If

                        Catch
                            ' Ignore corrupted XML files
                        End Try

                    Next
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                    Exit Sub
                End Try


                If latestFile Is Nothing Then
                    MessageBox.Show("No matching file found.")
                    Exit Sub
                End If

                Dim doc1 As XDocument = XDocument.Load(latestFile)

                Dim root As XElement = doc1.Root

                If root IsNot Nothing Then

                    For Each section In root.Elements()

                        Dim sectionName As String = section.Name.LocalName

                        'Attributes (example: BasicInfo-number)
                        For Each attr As XAttribute In section.Attributes()
                            dict(sectionName & "-" & attr.Name.LocalName) = attr.Value
                        Next

                        'Child elements (example: SD1-Solder1DownPartTempPV)
                        For Each child As XElement In section.Elements()
                            dict(sectionName & "-" & child.Name.LocalName) = child.Value
                        Next

                    Next

                    For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                        Dim paramName As String = row.Cells("ParameterName").Value.ToString()
                        If paramName = "Line" Then
                            row.Cells("ParameterValue").Value = "Selective Line 5"
                        End If
                        If dict.ContainsKey(paramName) Then
                            row.Cells("ParameterValue").Value = dict(paramName)
                            If row.Cells("ParameterValue").Value = "" Then
                                row.Cells("ParameterValue").Value = "-"
                            End If
                        End If

                        Dim mylist As New List(Of String) From {"Line", "Solder bar Part No.", "Solder bar GRN", "Flux part No.", "Flux GRN"}

                        If Not mylist.Contains(paramName) Then
                            If row.Cells("ParameterValue").Value = "" Then
                                row.Cells("ParameterValue").Value = "-"
                            End If
                        End If

                    Next
                End If
            End Using

        End If
    End Sub


    Private Sub Getseletiveline4parameters()
        Dim dt As DataTable = Me.DataSetPPC.OperationParametersList.Copy()

        If OperationParametersListDataGridView.Rows.Count < 10 Then

            If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
            If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))
            Dim parameterdatable = mySig.GetSelectiveSolderingparameters("line-4")

            For Each row As DataRow In parameterdatable.Rows
                Dim param As String = row("SelectiveSolderingParameters").ToString()
                Dim newrow As DataRow = dt.NewRow()
                newrow("ParameterName") = param
                dt.Rows.Add(newrow)
            Next
            Dim selectedIndex As Integer = OperationParametersListDataGridView.CurrentRow.Index
            If selectedIndex >= 0 AndAlso selectedIndex < OperationParametersListDataGridView.Rows.Count Then
                OperationParametersListDataGridView.Rows(selectedIndex).Cells("ParameterValue").Value = cmbPrmOptions.Text
            End If

            Me.OperationParametersListDataGridView.DataSource = dt
            Me.DataSetPPC.OperationParametersList.Merge(dt)

            If OperationParametersListDataGridView.Rows.Count > 10 Then

                Using dvImpersonator As New dvImpersonator()
                    dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)


                    Dim folderPath As String = mySig.GetSpecificReturnValue("FrmStageOut", "SelectiveSolderingPath", "LM1", "none")

                    If Not dt.Columns.Contains("ParameterName") Then dt.Columns.Add("ParameterName", GetType(String))
                    If Not dt.Columns.Contains("ParameterValue") Then dt.Columns.Add("ParameterValue", GetType(String))

                    Dim requiredKey As String = "Solder temperature Soldering module 1 - Solder pot 1"

                    Dim chosenFile As String = Nothing
                    Dim dict As Dictionary(Of String, String) = Nothing

                    If OperationParametersListDataGridView.Visible = True AndAlso OperationParametersListDataGridView.Rows.Count > 5 Then
                        Dim allFiles = Directory.EnumerateFiles(folderPath, "*.xml").
                    OrderByDescending(Function(f) File.GetLastWriteTimeUtc(f))

                        For Each file In allFiles
                            Dim doc As XDocument = XDocument.Load(file)

                            Dim tempDict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

                            For Each el In doc...<LoetProtElement>
                                Dim name As String = CStr(el.@LoetProtElementName)
                                Dim value As String = CStr(el.@LoetProtElementIstwert)

                                If Not String.IsNullOrWhiteSpace(name) Then
                                    tempDict(name) = value
                                End If
                            Next

                            ' Check if this file has the required parameter
                            If tempDict.ContainsKey(requiredKey) Then
                                dict = tempDict
                                chosenFile = file
                                Exit For
                            End If
                        Next
                    End If

                    'Dim result As New Dictionary(Of String, String)


                    'Dim latestFile As String = Nothing
                    'Dim latestTime As DateTime = DateTime.MinValue

                    'For Each file As String In Directory.EnumerateFiles(folderPath, "*.xml")
                    '    Dim writeTime = System.IO.File.GetLastWriteTimeUtc(file)
                    '    If writeTime > latestTime Then
                    '        latestTime = writeTime
                    '        latestFile = file
                    '    End If
                    'Next

                    'Dim doc As XDocument = XDocument.Load(latestFile)

                    'Dim dict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

                    'For Each el In doc...<LoetProtElement>
                    '    Dim name As String = CStr(el.@LoetProtElementName)
                    '    Dim value As String = CStr(el.@LoetProtElementIstwert)

                    '    If Not String.IsNullOrWhiteSpace(name) Then
                    '        dict(name) = value
                    '    End If
                    'Next

                    For Each row As DataGridViewRow In OperationParametersListDataGridView.Rows
                        Dim paramName As String = row.Cells("ParameterName").Value.ToString()
                        If paramName.Contains("Line") Then
                            row.Cells("ParameterValue").Value = "Selective Line 4"
                        End If
                        Dim mylist As New List(Of String) From {"Line", "Solder bar Part No.", "Solder bar GRN", "Flux part No.", "Flux GRN"}

                        If dict.ContainsKey(paramName) Then
                            row.Cells("ParameterValue").Value = dict(paramName)
                            If row.Cells("ParameterValue").Value.ToString.Length <= 1 Then
                                row.Cells("ParameterValue").Value = "-"
                            End If
                        End If

                        If Not mylist.Contains(paramName) Then
                            If row.Cells("ParameterValue").Value.ToString.Length <= 1 Then
                                row.Cells("ParameterValue").Value = "-"
                            End If
                        End If

                    Next
                End Using
            End If
        End If
    End Sub


    Private Sub lblGetWipQty_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblGetWipQty.LinkClicked
        updateWipQty()
    End Sub

    Private Sub btnchooseFile_Click(sender As Object, e As EventArgs) Handles btnchooseFile.Click
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "Select Folder containing PDF files"
            fbd.ShowNewFolderButton = False
            If fbd.ShowDialog() = DialogResult.OK Then
                selectedPDFpath = fbd.SelectedPath
                txtfileupload.Text = fbd.SelectedPath
            End If
        End Using
    End Sub

    ' Parses the text of every page of every PDF in folderPath ONCE and caches it. Re-runs only when
    ' the selected folder changes. This is what makes bulk tag printing fast: the ~1-minute-per-serial
    ' cost was re-extracting text from every page on every print; now it is paid a single time.
    Private Sub BuildServicableTagIndexIfNeeded(ByVal folderPath As String)
        Dim allPdfFiles As String() = IO.Directory.GetFiles(folderPath, "*.pdf", IO.SearchOption.TopDirectoryOnly)

        ' Signature of the folder's contents (name + size + last write). A PDF dropped into the same
        ' folder mid-session - or one replaced - changes it, so the index is rebuilt instead of
        ' answering "no matches" from a stale cache. Listing the folder is cheap; parsing is not.
        Dim sigBuilder As New StringBuilder()
        For Each f As String In allPdfFiles
            Try
                Dim fi As New IO.FileInfo(f)
                sigBuilder.Append(fi.Name).Append("|").Append(fi.Length).Append("|").Append(fi.LastWriteTimeUtc.Ticks).Append(";")
            Catch
                sigBuilder.Append(f).Append(";")
            End Try
        Next
        Dim folderSignature As String = sigBuilder.ToString()

        If servicableTagIndexedPath = folderPath AndAlso servicableTagIndexSignature = folderSignature AndAlso servicableTagIndex.Count > 0 Then Return

        servicableTagIndex.Clear()
        servicableTagIndexedPath = folderPath
        servicableTagIndexSignature = folderSignature

        Dim prevCursor As Cursor = Me.Cursor
        Me.Cursor = Cursors.WaitCursor
        Try
            For Each pdfFile As String In allPdfFiles
                If Not IO.File.Exists(pdfFile) Then Continue For
                Dim entry As New ServicableTagPdf With {.Path = pdfFile}
                Try
                    Using reader As New PdfReader(pdfFile)
                        For i As Integer = 1 To reader.NumberOfPages
                            Dim strategy As New ServicableTagLineExtractor(reader.GetPageSize(i), reader.GetPageRotation(i))
                            iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, i, strategy)
                            entry.Pages.Add(New ServicableTagPage With {
                                .PageNumber = i,
                                .DisplayHeight = strategy.DisplayHeight,
                                .Lines = strategy.GetLines(),
                                .PlainText = strategy.PlainText})
                        Next
                    End Using
                    servicableTagIndex.Add(entry)
                Catch ex As Exception
                    ' Unreadable PDF - skip it, exactly as the original per-file Catch did.
                End Try
            Next
        Finally
            Me.Cursor = prevCursor
        End Try
    End Sub

    ' Finds a serial in extracted text and returns its relative position (0..1), or -1 if absent.
    ' Three levels, tried strictest first across ALL pages by the caller:
    '   1 - as extracted, whole token: no letter/digit/'-'/'_' either side.
    '   2 - as extracted, only a DIGIT either side refuses the hit. Covers a label or the next field
    '       touching the serial with no gap ("SlNoCNT2636-0624"), which level 1 rejects.
    '   3 - whitespace removed, digit rule. Covers a serial split by a stray space.
    ' The digit rule is what still stops "...-002" matching the tag of "...-0021" at every level.
    Private Function FindSerial(ByVal text As String, ByVal serial As String, ByVal level As Integer) As Double
        If String.IsNullOrEmpty(text) OrElse String.IsNullOrEmpty(serial) Then Return -1
        Dim haystack As String = text
        Dim needle As String = serial.Trim()
        If level >= 3 Then
            haystack = Regex.Replace(haystack, "\s+", "")
            needle = Regex.Replace(needle, "\s+", "")
        End If
        If needle.Length = 0 OrElse haystack.Length < needle.Length Then Return -1

        Dim strict As Boolean = (level = 1)
        Dim startAt As Integer = 0
        Do While startAt <= haystack.Length - needle.Length
            Dim idx As Integer = haystack.IndexOf(needle, startAt, StringComparison.OrdinalIgnoreCase)
            If idx < 0 Then Return -1

            Dim afterIdx As Integer = idx + needle.Length
            Dim beforeOk As Boolean = (idx = 0) OrElse Not IsSerialNeighbour(haystack(idx - 1), strict)
            Dim afterOk As Boolean = (afterIdx >= haystack.Length) OrElse Not IsSerialNeighbour(haystack(afterIdx), strict)
            If beforeOk AndAlso afterOk Then Return idx / CDbl(haystack.Length)

            startAt = idx + 1
        Loop
        Return -1
    End Function

    Private Function IsSerialNeighbour(ByVal c As Char, ByVal strict As Boolean) As Boolean
        If strict Then Return Char.IsLetterOrDigit(c) OrElse c = "-"c OrElse c = "_"c
        Return Char.IsDigit(c)
    End Function

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If txtprintserialnumber.Text = "" Then
            MessageBox.Show("Select the Serial Number", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If mySig.getProgramSpecifics("FrmStageout", "ServicetagEnabled", SNbdata(5), bookingStage) And bookingStage.Contains("SERVICABILITY TAG") Then
            btnchooseFile.Visible = True
            txtfileupload.Visible = True
            txtprintserialnumber.Visible = True

            If btnchooseFile.Visible And txtfileupload.Text = "" Then
                MessageBox.Show("Please select the File", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            Else
                Dim folderPath As String = selectedPDFpath
                If Not IO.Directory.Exists(folderPath) Then
                    MessageBox.Show("Folder not found: " & folderPath)
                    Exit Sub
                End If

                ' Build (or reuse) the cached page-text index for this folder, then search it in memory.
                BuildServicableTagIndexIfNeeded(folderPath)
                If servicableTagIndex.Count = 0 Then
                    MessageBox.Show("No readable PDF files found in folder: " & folderPath)
                    Exit Sub
                End If

                Dim searchstring As String = If(txtprintserialnumber?.Text, String.Empty).Trim()
                Dim matchedPDFPath As String = ""
                Dim matchedPage As ServicableTagPage = Nothing
                Dim isTopHalf As Boolean = True
                Dim extractedTagNumber As String = ""

                ' ===== STEP 1: Find the page holding this serial =====
                ' Levels 1-3 search the positioned lines (strictest first across every page, so a loose
                ' hit on page 2 can never beat an exact hit on page 5). Level 4 searches the plain page
                ' text exactly as the original code did - a guaranteed fallback, so anything the old
                ' logic found is still found. First matching page wins and EVERY later step reads it.
                For level As Integer = 1 To 4
                    For Each pdfEntry As ServicableTagPdf In servicableTagIndex
                        For Each pg As ServicableTagPage In pdfEntry.Pages
                            If level <= 3 Then
                                For Each ln As ServicableTagLine In pg.Lines
                                    If FindSerial(ln.Text, searchstring, level) >= 0 Then
                                        matchedPage = pg
                                        isTopHalf = (ln.TopDist < pg.DisplayHeight / 2.0F)
                                        Exit For
                                    End If
                                Next
                            Else
                                Dim ratio As Double = FindSerial(pg.PlainText, searchstring, 3)
                                If ratio >= 0 Then
                                    matchedPage = pg
                                    ' No position for this hit - same rule the original code used:
                                    ' first half of the page text = top tag.
                                    isTopHalf = (ratio < 0.5)
                                End If
                            End If
                            If matchedPage IsNot Nothing Then Exit For
                        Next
                        If matchedPage IsNot Nothing Then
                            matchedPDFPath = pdfEntry.Path
                            Exit For
                        End If
                    Next
                    If matchedPage IsNot Nothing Then Exit For
                Next

                If matchedPage Is Nothing Then
                    MessageBox.Show("No matches found for " & searchstring & " in any PDF file in folder:" & vbCrLf & folderPath)
                    Exit Sub
                End If

                ' ===== STEP 2: How many tags are on that page, and which one is this serial's? =====
                ' Sheets come both ways - one tag per page and two per page. The number of DISTINCT SUP_
                ' numbers decides (a tag that prints its number twice, e.g. text + barcode caption, is
                ' still one tag): a single-tag page is printed whole, a two-up page is cropped to the
                ' serial's own half.
                Dim tagNumbers As New List(Of String)
                Dim tagIsTop As New List(Of Boolean)
                Dim tagRegex As New System.Text.RegularExpressions.Regex("SUP_\s*\d+")
                For Each ln As ServicableTagLine In matchedPage.Lines
                    For Each m As System.Text.RegularExpressions.Match In tagRegex.Matches(ln.Text)
                        tagNumbers.Add(Regex.Replace(m.Value, "\s+", ""))
                        tagIsTop.Add(ln.TopDist < matchedPage.DisplayHeight / 2.0F)
                    Next
                Next
                If tagNumbers.Count = 0 AndAlso Not String.IsNullOrEmpty(matchedPage.PlainText) Then
                    For Each m As System.Text.RegularExpressions.Match In tagRegex.Matches(matchedPage.PlainText)
                        tagNumbers.Add(Regex.Replace(m.Value, "\s+", ""))
                        tagIsTop.Add(m.Index < matchedPage.PlainText.Length / 2.0)
                    Next
                End If

                If tagNumbers.Count = 0 Then
                    MessageBox.Show("Tag Number (SUP_) not found on the page holding " & searchstring & ".")
                    Exit Sub
                End If

                Dim distinctTags As New List(Of String)
                For Each t As String In tagNumbers
                    If Not distinctTags.Contains(t) Then distinctTags.Add(t)
                Next
                Dim singleTagPage As Boolean = (distinctTags.Count = 1)

                If singleTagPage Then
                    extractedTagNumber = distinctTags(0)
                Else
                    ' Take the SUP_ in the SAME half as the serial. The old code always took the first
                    ' SUP_ on the page, so a bottom-half serial printed the bottom tag while recording
                    ' the TOP tag's number against the board.
                    For i As Integer = 0 To tagNumbers.Count - 1
                        If tagIsTop(i) = isTopHalf Then
                            extractedTagNumber = tagNumbers(i)
                            Exit For
                        End If
                    Next
                    If extractedTagNumber = "" Then
                        MessageBox.Show("No SUP_ tag found in the same half of the page as " & searchstring & ".")
                        Exit Sub
                    End If
                End If

                ' ===== STEP 3: Build the PDF to print =====
                OutputPath = IO.Path.Combine(IO.Path.GetTempPath(), "FilteredPages.pdf")
                Using reader As New PdfReader(matchedPDFPath)
                    Dim pageNum As Integer = matchedPage.PageNumber

                    If singleTagPage Then
                        ' One tag on the sheet - print it whole, at the page's own size AS DISPLAYED.
                        ' An imported page carries no /Rotate, so a rotated source is turned here;
                        ' otherwise a landscape sheet would print sideways.
                        Dim shown As iTextSharp.text.Rectangle = reader.GetPageSizeWithRotation(pageNum)
                        Dim rot As Integer = ((reader.GetPageRotation(pageNum) Mod 360) + 360) Mod 360
                        Dim doc As New iTextSharp.text.Document(New iTextSharp.text.Rectangle(shown.Width, shown.Height), 0, 0, 0, 0)
                        Dim writer As iTextSharp.text.pdf.PdfWriter = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, New IO.FileStream(OutputPath, IO.FileMode.Create))
                        doc.Open()
                        Dim tagPage As iTextSharp.text.pdf.PdfImportedPage = writer.GetImportedPage(reader, pageNum)
                        Select Case rot
                            Case 90
                                writer.DirectContent.AddTemplate(tagPage, 0, -1.0F, 1.0F, 0, 0, shown.Height)
                            Case 180
                                writer.DirectContent.AddTemplate(tagPage, -1.0F, 0, 0, -1.0F, shown.Width, shown.Height)
                            Case 270
                                writer.DirectContent.AddTemplate(tagPage, 0, 1.0F, -1.0F, 0, shown.Width, 0)
                            Case Else
                                writer.DirectContent.AddTemplate(tagPage, 0, 0)
                        End Select
                        doc.Close()
                    Else
                        Dim pageSize As iTextSharp.text.Rectangle = reader.GetPageSizeWithRotation(pageNum)
                        Dim halfH As Single = pageSize.Height / 2.0F

                        Dim a4 As iTextSharp.text.Rectangle = iTextSharp.text.PageSize.A4
                        Dim doc As New iTextSharp.text.Document(a4, 0, 0, 0, 0)
                        Dim writer As iTextSharp.text.pdf.PdfWriter = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, New IO.FileStream(OutputPath, IO.FileMode.Create))
                        doc.Open()
                        Dim cb As iTextSharp.text.pdf.PdfContentByte = writer.DirectContent
                        Dim importedPage As iTextSharp.text.pdf.PdfImportedPage = writer.GetImportedPage(reader, pageNum)
                        ' Source pages are A4 landscape, so the band is anchored to the A4 portrait top, not reused from source coordinates.
                        Dim bandBottom As Single = a4.Height - halfH
                        cb.SaveState()
                        cb.Rectangle(0, bandBottom, a4.Width, halfH)
                        cb.Clip()
                        cb.NewPath()
                        If isTopHalf Then
                            cb.AddTemplate(importedPage, 0, bandBottom - halfH)
                        Else
                            cb.AddTemplate(importedPage, 0, bandBottom)
                        End If
                        cb.RestoreState()
                        doc.Close()
                    End If
                End Using

                '===== STEP 4: Insert ONLY this matched PDF tag into DB =====
                mySig.InsertServicableTagDetail(
                    serialNumber:=searchstring,
                    servicableTag:=extractedTagNumber,
                    operatorId:=currentUserName
                )

                'MessageBox.Show("Tag Number: " & extractedTagNumber & vbCrLf &
                '                "Inserted successfully for Serial: " & searchstring)
            End If



        End If

        If bookingStage.Contains("SERVICABILITY TAG") Then

            If selectedPDFpath <> "" Then

                Try
                    Using dvImpersonator As New dvImpersonator()
                        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

                        Dim defaultPrinter As String = New System.Drawing.Printing.PrinterSettings().PrinterName
                        'Dim sumatraPath As String = "C:\Users\yeswanthg\Downloads\SumatraPDF-3.5.2-64.exe"

                        'MessageBox.Show("Looking at: " & sumatraPath & vbCrLf & "Exists: " & IO.File.Exists(sumatraPath).ToString())

                        'Dim networkBasePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Software"

                        Dim networkBasePath As String = mySig.GetSpecificReturnValue("FrmStageOut", "ServicabilityTagpath", "R01", "none")

                        Dim sumatraPath As String = ""

                        If IO.Directory.Exists(networkBasePath) Then
                            Dim allFiles As String() = IO.Directory.GetFiles(networkBasePath, "SumatraPDF*.exe", IO.SearchOption.TopDirectoryOnly)

                            If allFiles.Length > 0 Then
                                sumatraPath = allFiles(0) ' Take first match
                                'MessageBox.Show("Found SumatraPDF at: " & sumatraPath)
                            Else
                                'MessageBox.Show("SumatraPDF not found in: " & networkBasePath)
                                Exit Sub
                            End If
                        Else
                            MessageBox.Show("Network path not accessible: " & networkBasePath)
                            Exit Sub
                        End If

                        If Not IO.File.Exists(sumatraPath) Then
                            MessageBox.Show("SumatraPDF.exe not found in: " & Application.StartupPath)
                            Exit Sub
                        End If

                        Dim args As String = "-print-to """ & defaultPrinter & """ """ & OutputPath & """"
                        Dim printProcess As New System.Diagnostics.Process()
                        printProcess.StartInfo.FileName = sumatraPath
                        printProcess.StartInfo.Arguments = args
                        printProcess.StartInfo.CreateNoWindow = True
                        printProcess.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
                        printProcess.StartInfo.UseShellExecute = False
                        printProcess.Start()
                        printProcess.WaitForExit(15000)

                        txtprintserialnumber.Text = ""

                    End Using

                    'MessageBox.Show("Printed successfully to: " & defaultPrinter)

                Catch ex As Exception
                    MessageBox.Show("Print failed: " & ex.Message)
                End Try

            End If
        End If




    End Sub

    Private Sub cleaningtext_Click(sender As Object, e As EventArgs) Handles cleaningtext.Click

    End Sub
End Class


Enum ValidationStatus
    NotChecked
    Failed
    Success
End Enum

Enum BatchProcess
    NA
    Pass
    Fail
End Enum

Friend Class ServicableTagLine
    ' Distance from the TOP of the page as displayed (after /Rotate), in points.
    Public TopDist As Single
    Public Text As String
End Class

Friend Class ServicableTagPage
    Public PageNumber As Integer
    ' Page height as displayed (after /Rotate) - same frame as ServicableTagLine.TopDist.
    Public DisplayHeight As Single
    Public Lines As New List(Of ServicableTagLine)
    ' The page text exactly as the original code extracted it (LocationTextExtractionStrategy),
    ' kept as a last-resort search so nothing the old logic found can be missed.
    Public PlainText As String = ""
End Class

Friend Class ServicableTagPdf
    Public Path As String
    Public Pages As New List(Of ServicableTagPage)
End Class

' Captures each text chunk with its position, so the caller can tell WHERE on the page a serial or a
' SUP_ tag sits. The serviceability sheets come both ways - one tag per page and two per page - and
' with two, only the geometry says which half a serial is in and therefore which SUP_ is its own.
'
' Lines are built the way iTextSharp's own LocationTextExtractionStrategy builds them: chunks are
' grouped by baseline ORIENTATION and perpendicular distance, ordered along the baseline, and a space
' is inserted where the gap between chunks is wider than half a space. Grouping only by Y (the first
' version) broke on rotated/landscape sheets - text drawn along a vertical baseline became one
' "line" per character - and joining without spaces glued labels onto the serial. Both gave
' "No matches found".
Friend Class ServicableTagLineExtractor
    Implements ITextExtractionStrategy

    Private Class TextChunk
        Public Text As String
        Public OrientKey As Integer
        Public DistPerp As Single
        Public ParStart As Single
        Public ParEnd As Single
        Public SpaceWidth As Single
        Public TopDist As Single
    End Class

    Private Const LineTolerance As Single = 2.0F
    Private ReadOnly chunks As New List(Of TextChunk)
    Private ReadOnly plain As New LocationTextExtractionStrategy()

    Private ReadOnly boxLeft As Single
    Private ReadOnly boxBottom As Single
    Private ReadOnly boxWidth As Single
    Private ReadOnly boxHeight As Single
    Private ReadOnly rotation As Integer

    ' pageBox = reader.GetPageSize(n) (unrotated media box), pageRotation = reader.GetPageRotation(n).
    Public Sub New(ByVal pageBox As iTextSharp.text.Rectangle, ByVal pageRotation As Integer)
        boxLeft = pageBox.Left
        boxBottom = pageBox.Bottom
        boxWidth = pageBox.Width
        boxHeight = pageBox.Height
        rotation = ((pageRotation Mod 360) + 360) Mod 360
    End Sub

    Public ReadOnly Property DisplayHeight As Single
        Get
            If rotation = 90 OrElse rotation = 270 Then Return boxWidth
            Return boxHeight
        End Get
    End Property

    Public ReadOnly Property PlainText As String
        Get
            Return plain.GetResultantText()
        End Get
    End Property

    ' Distance from the top edge of the page as a viewer shows it. /Rotate turns the page clockwise.
    Private Function TopDistance(ByVal x As Single, ByVal y As Single) As Single
        Dim rx As Single = x - boxLeft
        Dim ry As Single = y - boxBottom
        Select Case rotation
            Case 90
                Return rx
            Case 180
                Return ry
            Case 270
                Return boxWidth - rx
            Case Else
                Return boxHeight - ry
        End Select
    End Function

    Public Sub RenderText(renderInfo As TextRenderInfo) Implements IRenderListener.RenderText
        plain.RenderText(renderInfo)

        Dim t As String = renderInfo.GetText()
        If String.IsNullOrEmpty(t) Then Exit Sub

        Dim baseline As LineSegment = renderInfo.GetBaseline()
        Dim s As Vector = baseline.GetStartPoint()
        Dim e As Vector = baseline.GetEndPoint()
        Dim sx As Single = s(Vector.I1), sy As Single = s(Vector.I2)
        Dim ex As Single = e(Vector.I1), ey As Single = e(Vector.I2)

        Dim dx As Single = ex - sx, dy As Single = ey - sy
        Dim len As Double = Math.Sqrt(CDbl(dx) * dx + CDbl(dy) * dy)
        Dim ox As Single = 1.0F, oy As Single = 0.0F
        If len > 0.0001 Then
            ox = CSng(dx / len)
            oy = CSng(dy / len)
        End If

        chunks.Add(New TextChunk With {
            .Text = t,
            .OrientKey = CInt(Math.Round(Math.Atan2(oy, ox) * 1000.0)),
            .DistPerp = sx * oy - sy * ox,
            .ParStart = sx * ox + sy * oy,
            .ParEnd = ex * ox + ey * oy,
            .SpaceWidth = renderInfo.GetSingleSpaceWidth(),
            .TopDist = TopDistance((sx + ex) / 2.0F, (sy + ey) / 2.0F)})
    End Sub

    Public Sub BeginTextBlock() Implements IRenderListener.BeginTextBlock
        plain.BeginTextBlock()
    End Sub

    Public Sub EndTextBlock() Implements IRenderListener.EndTextBlock
        plain.EndTextBlock()
    End Sub

    Public Sub RenderImage(renderInfo As ImageRenderInfo) Implements IRenderListener.RenderImage
        plain.RenderImage(renderInfo)
    End Sub

    Public Function GetResultantText() As String Implements ITextExtractionStrategy.GetResultantText
        Dim sb As New StringBuilder()
        For Each ln As ServicableTagLine In GetLines()
            sb.AppendLine(ln.Text)
        Next
        Return sb.ToString()
    End Function

    ' Lines ordered top of the displayed page first.
    Public Function GetLines() As List(Of ServicableTagLine)
        Dim result As New List(Of ServicableTagLine)
        If chunks.Count = 0 Then Return result

        Dim ordered As New List(Of TextChunk)(chunks)
        ordered.Sort(Function(a As TextChunk, b As TextChunk) As Integer
                         Dim c As Integer = a.OrientKey.CompareTo(b.OrientKey)
                         If c <> 0 Then Return c
                         c = a.DistPerp.CompareTo(b.DistPerp)
                         If c <> 0 Then Return c
                         Return a.ParStart.CompareTo(b.ParStart)
                     End Function)

        Dim current As New List(Of TextChunk)
        current.Add(ordered(0))
        For i As Integer = 1 To ordered.Count - 1
            Dim c As TextChunk = ordered(i)
            Dim anchor As TextChunk = current(0)
            If c.OrientKey = anchor.OrientKey AndAlso Math.Abs(c.DistPerp - anchor.DistPerp) <= LineTolerance Then
                current.Add(c)
            Else
                result.Add(BuildLine(current))
                current = New List(Of TextChunk)
                current.Add(c)
            End If
        Next
        result.Add(BuildLine(current))

        result.Sort(Function(a As ServicableTagLine, b As ServicableTagLine) a.TopDist.CompareTo(b.TopDist))
        Return result
    End Function

    Private Function BuildLine(ByVal lineChunks As List(Of TextChunk)) As ServicableTagLine
        lineChunks.Sort(Function(a As TextChunk, b As TextChunk) a.ParStart.CompareTo(b.ParStart))
        Dim sb As New StringBuilder()
        Dim topSum As Double = 0
        Dim prev As TextChunk = Nothing
        For Each c As TextChunk In lineChunks
            If prev IsNot Nothing Then
                Dim gap As Single = c.ParStart - prev.ParEnd
                Dim sw As Single = Math.Max(prev.SpaceWidth, c.SpaceWidth)
                If sw <= 0 Then sw = 1.0F
                If gap > sw / 2.0F AndAlso Not prev.Text.EndsWith(" ") AndAlso Not c.Text.StartsWith(" ") Then
                    sb.Append(" ")
                End If
            End If
            sb.Append(c.Text)
            topSum += c.TopDist
            prev = c
        Next
        Return New ServicableTagLine With {.TopDist = CSng(topSum / lineChunks.Count), .Text = sb.ToString()}
    End Function
End Class