Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports System.Data
Imports System.Data.SqlClient
Public Class FormReInspection
    Dim mySig As New SigmaDataHandler
    Dim SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtSerialNb.Text = UCase(txtSerialNb.Text)
            loadData()
        End If
    End Sub
    Private baseTitle As String = Nothing

    ' Shows where a retest-failure board failed.
    Private Sub ShowFailedAtNotice()
        If baseTitle Is Nothing Then baseTitle = Me.Text
        Dim failedAt As String = mySig.GetFailedAtStageForSerial(txtSerialNb.Text)
        If failedAt = "" Then
            Me.Text = baseTitle
            Return
        End If
        Me.Text = baseTitle & " - Failed at " & failedAt & " (retest)"
        MsgBox("Serial number " & txtSerialNb.Text & " failed at " & failedAt & " during retest (rejection flow).", MsgBoxStyle.Information)
    End Sub

    Private Sub loadData()
        If txtSerialNb.TextLength = 0 Then Exit Sub
        If mySig.isPendingForReInsp(txtSerialNb.Text) = False Then
            MsgBox("This serial number is not available for Re-Inspection", vbInformation)
            Exit Sub
        End If
        Try
            Me.WorkorderInfoForReInspectionTableAdapter.Fill(Me.DataSetPPC.WorkorderInfoForReInspection, txtSerialNb.Text)
            Me.ReworkTableAdapter.Fill(Me.DataSetPPC.Rework, CInt(Me.WorkOrderOpSerialNbIDTextBox1.Text))
            Me.DefectCodesListTableAdapter.Fill(Me.DataSetPPC.DefectCodesList)
            Me.RepairActionListTableAdapter.Fill(Me.DataSetPPC.RepairActionList)
            Me.DebugActionsListTableAdapter.Fill(Me.DataSetPPC.DebugActionsList)
            Me.TechnologyListTableAdapter.Fill(Me.DataSetPPC.TechnologyList)
            Me.DefectTypesListTableAdapter.Fill(Me.DataSetPPC.DefectTypesList)
            Me.RepairActionComboBox.SelectedIndex = -1
        Catch ex As Exception
            mySig.HandleReinspectionError(txtSerialNb.Text)
        Finally
            Me.WorkorderInfoForReInspectionTableAdapter.Fill(Me.DataSetPPC.WorkorderInfoForReInspection, txtSerialNb.Text)
            Me.ReworkTableAdapter.Fill(Me.DataSetPPC.Rework, CInt(Me.WorkOrderOpSerialNbIDTextBox1.Text))
            Me.DefectCodesListTableAdapter.Fill(Me.DataSetPPC.DefectCodesList)
            Me.RepairActionListTableAdapter.Fill(Me.DataSetPPC.RepairActionList)
            Me.DebugActionsListTableAdapter.Fill(Me.DataSetPPC.DebugActionsList)
            Me.TechnologyListTableAdapter.Fill(Me.DataSetPPC.TechnologyList)
            Me.DefectTypesListTableAdapter.Fill(Me.DataSetPPC.DefectTypesList)
            Me.RepairActionComboBox.SelectedIndex = -1
        End Try

        ShowFailedAtNotice()
    End Sub


    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click

        If ReInspStatusComboBox.SelectedIndex = -1 Then
            MsgBox("Please select the result!!")
            Exit Sub
        End If
        If ReInspStatusComboBox.SelectedItem = "Pass" Then
            Dim bs As BindingSource = WorkOrderOpSerialNbRejectionsBindingSource
            Try
                bs.EndEdit()
                bs.MoveFirst()
            Catch ex As Exception
                MsgBox("Error in rejection entry", MsgBoxStyle.Information)
                Exit Sub
            End Try
        End If

        If Me.WorkOrderOpSerialNbIDTextBox1.Text = 0 Then
            MsgBox("Error in Data saving!!")
            Exit Sub
        Else
            mySig.Updatereinsp(Me.WorkOrderOpSerialNbIDTextBox1.Text, ReinspremarksTextBox.Text, ReInspStatusComboBox.Text)
            If ReInspStatusComboBox.Text = "Pass" Then

                If ProductCodeTextBox.Text.ToUpper.Contains("IN1") And OperationNameTextBox.Text = "DEVICE FERTILITY TEST" Then
                    mySig.updateWipStageForASerialNb(SerialNumberTextBox.Text, "350-DEVICE FERTILITY TEST ", "O3-BACKEND")
                Else
                    mySig.convertWipStageFromReInspToDebug(txtSerialNb.Text)
                End If

            ElseIf ReInspStatusComboBox.Text = "Fail" Then
                If ProductCodeTextBox.Text.ToUpper.Contains("IN1") And OperationNameTextBox.Text = "DEVICE FERTILITY TEST" Then
                    Dim workorderopserialnumberid = mySig.GetWorkorderOpsrialnumid(txtSerialNb.Text)
                    Dim rejectionFlowSquenceNumbers = mySig.GetRejectionFlowSquenceNumberAndWorkOrderId(workorderopserialnumberid)

                    Dim rejectionFlowStage = ""
                    If rejectionFlowSquenceNumbers.Count = 1 Then

                        For Each rejectionFlowSquenceNumber In rejectionFlowSquenceNumbers.ElementAt(0).Value.Split(";")
                            Dim stage = mySig.GetStageForRejectionFlow(rejectionFlowSquenceNumbers.ElementAt(0).Key, rejectionFlowSquenceNumber)
                            mySig.InsertStageForRejectionFlow(WorkOrderOpSerialNbIDTextBox.Text, stage, SerialNumberTextBox.Text)
                        Next
                        rejectionFlowStage = mySig.GetRejectionFlowStageForId(mySig.GetRejectionFlowId(SerialNumberTextBox.Text))
                    End If

                    'Dim wipStage = getWipStageForASerialNb(serialNumber)
                    If rejectionFlowStage.Contains("(ReInspection)") Then
                        rejectionFlowStage.Replace("(ReInspection)", "")
                    End If

                    mySig.UpdateWipStageForRejectionFlow(txtSerialNb.Text, rejectionFlowStage)

                Else
                    mySig.convertWipStageFromReInspToRework(txtSerialNb.Text)
                End If
            End If

            Me.Validate()
            Me.WorkOrderOpSerialNbRejectionsBindingSource.EndEdit()
            Me.ReworkTableAdapter.Update(Me.DataSetPPC)
            WorkOrderOpSerialNbRejectionsTableAdapter.Update(Me.DataSetPPC.WorkOrderOpSerialNbRejections)
        End If
        MsgBox("ReInspection successfully done and moved to next stage!!")
        ReInspStatusComboBox.SelectedIndex = -1
        Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
        Me.DataSetPPC.WorkOrderOpSerialNbReInspection.Clear()
        Me.ReInspStatusComboBox.ResetText()
        Me.DataSetPPC.Rework.Clear()
        Me.txtSerialNb.Text = ""
    End Sub
    Private Sub BindingNavigatorDeleteItem_Click(sender As Object, e As EventArgs)
        Me.WorkOrderOpSerialNbRejectionsBindingSource.RemoveCurrent()
    End Sub

    Private Sub ReInspStatusComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ReInspStatusComboBox.SelectedIndexChanged
        If ReInspStatusComboBox.Text = "Pass" Then
            Panel3.Visible = False
            ReInspByTextBox.Text = currentUserName
            ReInspDate.Text = Now
        ElseIf ReInspStatusComboBox.Text = "Fail" Then
            Panel3.Visible = True
            ReInspByTextBox.Text = currentUserName
            ReInspDate.Text = Now

        End If
    End Sub
    Private Sub btnViewPrdBom_Click(sender As Object, e As EventArgs)
        Dim RptPathStr As String
        RptPathStr = "http://centumts2012/ReportServer/Pages/ReportViewer.aspx?/EMS/Product+BOM&ProductID=" & ProductIDTextBox.Text & "&rs:ParameterLanguage="
        System.Diagnostics.Process.Start(RptPathStr)
    End Sub





    Private Sub FormReInspection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Panel3.Visible = False
    End Sub
    'Private Sub ButtonAddLocation_Click(sender As Object, e As EventArgs)
    '    ' If BindingNavigatorPositionItem.Text = "0" Then Return
    '    mySig.AddLocationsInDebug(RejectedByTextBox.Text, WorkOrderOpSerialNbIDTextBox.Text,
    '                                  RejectGroupNumberTextBox.Text, DefectCodeTextBox.Text,
    '                                  TechnologyTextBox.Text, DefectDetailsTextBox.Text)
    '    loadData()
    'End Sub

    Private Sub ComponentLocationTextBox_Validated_1(sender As Object, e As EventArgs) Handles ComponentLocationTextBox.Validated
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
        If ProjectTextBox.Text.Contains("A05-ABB Sweden") Then
            Dim Location As DataTable = New DataTable()
            Dim LOC = mySig.GetLocation(SerialNumberTextBox.Text, ComponentLocationTextBox.Text)
            If LOC.Rows.Count > 0 Then
                MsgBox("The Component Location -" + ComponentLocationTextBox.Text.ToString() + " already completed in Rework. Please contact Quality")
                ComponentLocationTextBox.Clear()
                Exit Sub
            End If
        End If

        If mySig.getCompDetailsForACompLocationRef(CLng(ProductIDTextBox.Text), ComponentLocationTextBox.Text,
                                                   compPrtNb, compDesc, compPackage, WorkOrderNumberTextBox.Text) = True Then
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

    Private Sub ButtonAddLocation_Click(sender As Object, e As EventArgs) Handles ButtonAddLocation.Click
        If BindingNavigatorPositionItem.Text = "0" Then Return
        mySig.AddLocationsInDebug(RejectedByTextBox.Text, WorkOrderOpSerialNbIDTextBox.Text,
                                      RejectGroupNumberTextBox.Text, DefectCodeTextBox.Text,
                                      TechnologyTextBox.Text, DefectDetailsTextBox.Text)
        loadData()
    End Sub

    Private Sub ReworkBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ReworkBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.ReworkBindingSource.EndEdit()
        Me.ReworkTableAdapter.Update(Me.DataSetPPC.Rework)
    End Sub


End Class