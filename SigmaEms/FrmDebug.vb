Imports Microsoft.VisualStudio.TestTools.UnitTesting
Public Class FrmDebug

    Dim mySig As New SigmaDataHandler

    Private Sub ReworkBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ReworkBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.ReworkBindingSource.EndEdit()
        Dim ReworkStagInTime1 As DataTable = New DataTable()
        ReworkStagInTime1 = mySig.GetDebugINDate(WorkOrderOpSerialNbIDTextBox1.Text)
        Dim CountRework1 = ReworkStagInTime1.Rows.Count
        If CountRework1 > 0 Then
            Try
                Dim DebugStagIn As DateTime = ReworkStagInTime1.Rows(0)("DebugINDate")
            Catch ex As Exception
                MsgBox("Please do the DEBUG STAGE IN")
                txtSerialNb.Clear()
                Exit Sub
            End Try
        End If
        If cmbDept.SelectedItem Is Nothing Then
            MsgBox("Please Select Responsible Department.")
            Exit Sub
        End If
        ' Failure found at a rejection-flow retest stage: Rework is skipped, so for a fault the repair is recorded here.
        Dim rfStage As String = If(Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0, mySig.GetLatestRejectGroupFailedAtStage(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)), "")
        If rfStage <> "" AndAlso Not (RepairActionComboBox.SelectedValue = "NDF" Or DebugActionComboBox.SelectedValue = "NDF") AndAlso
           (Convert.ToString(RepairActionComboBox.SelectedValue).Trim() = "" OrElse RepairDescriptionTextBox.Text.Trim() = "") Then
            MsgBox("Select the Repair Action and enter the Repair Description." & vbCrLf &
                   "This failure was found at " & rfStage & " during retest - Rework is skipped, so the repair is recorded here.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        Dim noOfCheckes As Integer = 0
        For Each row As DataGridViewRow In ViewUnitLocWoOperationsDataGridView.Rows
            If row.Cells("MarkElephant").Value = True Then
                mySig.markElephantChart(row.Cells("Emp").Value, mySig.GetUserNameasstring(row.Cells("Emp").Value), row.Cells("Stage").Value, "", row.Cells("OutDateTime").Value, ProjectTextBox.Text, serialnumber:=txtSerialNb.Text)
                noOfCheckes += 1
            End If
        Next
        If noOfCheckes = 0 Then
            If MessageBox.Show("You did not mark elephant, would you like to mark?", "Elephant is not marked", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Exit Sub
            End If
        End If
        If RepairActionComboBox.SelectedValue = "NDF" Or DebugActionComboBox.SelectedValue = "NDF" Then
            Me.ReworkTableAdapter.Update(Me.DataSetPPC.Rework)
            If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
                If mySig.isDebugCompleted(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) = True And DebugDateTextBox.Text <> "" Then
                    mySig.updaterework(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text))
                    mySig.convertWipStageReworkFromWipstage(Me.SerialNumberTextBox.Text)
                    MsgBox("Debug Succefuully Completed.")
                    Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
                    Me.DataSetPPC.Rework.Clear()
                    'rejectionflowinsert(txtSerialNb.Text)
                    txtSerialNb.Clear()
                    Me.cmbDept.SelectedIndex = -1
                End If
            End If
        Else
            Me.ReworkTableAdapter.Update(Me.DataSetPPC.Rework)
            If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
                If mySig.isDebugCompleted(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) = True And DebugDateTextBox.Text <> "" Then
                    If rfStage <> "" Then
                        mySig.CompleteRejectionFlowDefects(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text), "Closed at Debug - returned to retest at " & rfStage)
                        mySig.convertWipStageReworkFromWipstage(Me.SerialNumberTextBox.Text)
                        MsgBox("Debug Succefuully Completed. Board returned to " & rfStage & " for retest.")
                    Else
                        mySig.convertWipStageFromDebugToRework(Me.SerialNumberTextBox.Text)
                        MsgBox("Debug Succefuully Completed. Please Moved to Rework Stage")
                    End If
                    Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
                    Me.DataSetPPC.Rework.Clear()
                    txtSerialNb.Clear()
                    Me.cmbDept.SelectedIndex = -1
                End If
            End If
        End If

        'Me.ReworkTableAdapter.Update(Me.DataSetPPC.Rework)
        'If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
        '    If mySig.isDebugCompleted(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) = True Then
        '        mySig.convertWipStageFromDebugToRework(Me.SerialNumberTextBox.Text)
        '        MsgBox("Debug Succefuully Completed. Please Moved to Rework Stage")
        '        Me.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
        '        Me.DataSetPPC.Rework.Clear()
        '        txtSerialNb.Clear()
        '    End If
        'End If
        FormCookBook.txtSerialNb.Clear()
        FormCookBook.Show()

        Me.Close()

    End Sub

    Public Sub rejectionflowinsert(serialnumber As String)
        Dim workorderopserialnumberid = mySig.GetWorkorderOpsrialnumid(serialnumber)
        Dim rejectionFlowSquenceNumbers = mySig.GetRejectionFlowSquenceNumberAndWorkOrderId(workorderopserialnumberid)

        Dim rejectioncount As Integer = 0
        For Each kvp As KeyValuePair(Of Long, String) In rejectionFlowSquenceNumbers
            For Each item As String In kvp.Value.Split(";"c)
                rejectioncount += 1
            Next
        Next

        Dim rejectionFlowStage = ""

        If rejectionFlowSquenceNumbers.Count > 0 Then
            For Each rejectionFlowSquenceNumber In rejectionFlowSquenceNumbers.ElementAt(0).Value.Split(";")

                If rejectionFlowSquenceNumber = "" Then
                    Continue For
                End If

                Dim stage = mySig.GetStageForRejectionFlow(rejectionFlowSquenceNumbers.ElementAt(0).Key, rejectionFlowSquenceNumber)

                If mySig.isRejectionflowCompletedforstage(txtSerialNb.Text, stage) >= 1 Then
                    Continue For
                End If

                mySig.InsertStageForRejectionFlow(workorderopserialnumberid, stage, txtSerialNb.Text)
            Next
            rejectionFlowStage = mySig.GetRejectionFlowStageForId(mySig.GetRejectionFlowId(txtSerialNb.Text))
            mySig.UpdateWipStageForRejectionFlow(txtSerialNb.Text, rejectionFlowStage)
        End If

    End Sub


    Private Sub FrmRework_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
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
        Me.DebugActionsListTableAdapter.Fill(Me.DataSetPPC.DebugActionsList)
        Me.RepairActionListTableAdapter.Fill(Me.DataSetPPC.RepairActionList)
        Me.AutoScroll = True
        Me.DebugActionComboBox.SelectedIndex = -1
        Me.RepairActionComboBox.SelectedIndex = -1
        Me.cmbDept.SelectedIndex = -1
        mySig.OpenConnection()
    End Sub

    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtSerialNb.Text = UCase(txtSerialNb.Text)

            loadData()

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
               "After Debug it returns to " & failedAt & " for retest.", MsgBoxStyle.Information)
    End Sub

    Private Sub loadData()
        If txtSerialNb.TextLength = 0 Then Exit Sub
        If mySig.isPendingForDebug(txtSerialNb.Text) = False Then
            MsgBox("This serial number is not available for debug", vbInformation)
            txtSerialNb.Text = ""
            Exit Sub
        End If
        If txtSerialNb.TextLength > 0 Then

            Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.DataSetReports.ViewUnitLocWoOperations, txtSerialNb.Text)


        End If
        Try
            Me.WorkOrderInfoForASerialNbTableAdapter.Fill(Me.DataSetPPC.WorkOrderInfoForASerialNb, txtSerialNb.Text)
        Catch ex As Exception

        End Try


        If Me.WorkOrderOpSerialNbIDTextBox1.TextLength > 0 Then
            Me.ReworkTableAdapter.Fill(Me.DataSetPPC.Rework, CInt(Me.WorkOrderOpSerialNbIDTextBox1.Text))
            ShowFailedAtNotice()
            'Me.DebugActionTextBox.Focus()


            Dim DebugIn As DataTable = New DataTable()
            DebugIn = mySig.GetDebugINDetails(WorkOrderOpSerialNbIDTextBox1.Text)
            Dim CountRework = DebugIn.Rows.Count

            If CountRework = 0 Then
                If MessageBox.Show("Do you want to do the DEBUG STAGE IN.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                    BackColor = Color.Yellow
                    mySig.UpdateDebugStageIn(WorkOrderOpSerialNbIDTextBox1.Text)
                    MsgBox("STAGE IN done for the serial number.
                            Please do the STAGE OUT.")
                    BackColor = SystemColors.Control
                    txtSerialNb.Clear()
                    Me.DebugDescriptionTextBox.Focus()
                End If
                Exit Sub
            End If

            Me.DebugDescriptionTextBox.Focus()
        Else
            Me.DataSetPPC.Rework.Clear()
            MsgBox("This serial number is not available for debug", vbInformation)
        End If
    End Sub

    Private Sub ComponentLocationTextBox_Validated(sender As Object, e As EventArgs) Handles ComponentLocationTextBox.Validated
        If ComponentLocationTextBox.TextLength = 0 Then Exit Sub

        ComponentLocationTextBox.Text = Strings.UCase(ComponentLocationTextBox.Text)
        Dim compPrtNb As String = ""
        Dim compDesc As String = ""
        Dim compPackage As String = ""

        If mySig.getCompDetailsForACompLocationRef(CLng(Me.ProductIDTextBox.Text), ComponentLocationTextBox.Text,
                                                   compPrtNb, compDesc, compPackage, WorkOrderNumberTextBox.Text) = True Then
            ComponentPartNumberTextBox.Text = compPrtNb
            ComponentDescriptionTextBox.Text = compDesc
            ComponentPackageTextBox.Text = compPackage
        Else
            MsgBox("Component details not found for location reference " & ComponentLocationTextBox.Text, MsgBoxStyle.Information)
            ComponentLocationTextBox.Text = ""
            ComponentPartNumberTextBox.Text = ""
            ComponentDescriptionTextBox.Text = ""
            ComponentPackageTextBox.Text = ""
            ComponentLocationTextBox.Focus()
        End If
    End Sub

    'Private Sub DebugActionTextBox_TextChanged(sender As Object, e As EventArgs)
    '    If DebugActionTextBox.TextLength > 0 Then
    '        Me.DebugByTextBox.Text = currentUserName
    '        Me.DebugDateTextBox.Text = Now
    '    Else
    '        Me.DebugByTextBox.Text = ""
    '        Me.DebugDateTextBox.Text = ""
    '    End If
    'End Sub

    Private Sub DebugActionComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DebugActionComboBox.SelectedIndexChanged
        updateDebugByAndDate()
    End Sub

    Private Sub ComponentLocationTextBox_TextChanged(sender As Object, e As EventArgs) Handles ComponentLocationTextBox.TextChanged
        updateDebugByAndDate()
    End Sub

    Private Sub RepairActionComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RepairActionComboBox.SelectedIndexChanged
        updateDebugByAndDate()
    End Sub

    Private Sub updateDebugByAndDate()
        If RepairActionComboBox.SelectedIndex >= 0 Then
            If DebugActionComboBox.SelectedIndex >= 0 Then
                If DebugActionComboBox.Text <> "NDF" And RepairActionComboBox.Text = "NDF" Then
                    'If Debug action is not NDF then repair action also should not be NDF
                    Me.DebugByTextBox.Text = ""
                    Me.DebugDateTextBox.Text = ""
                Else
                    If DebugActionComboBox.Text <> "NDF" And ComponentLocationTextBox.TextLength = 0 Then
                        'Do not allow empty component location if debug action is not NDF
                        Me.DebugByTextBox.Text = ""
                        Me.DebugDateTextBox.Text = ""
                    Else
                        Me.DebugByTextBox.Text = currentUserName
                        Me.DebugDateTextBox.Text = Now
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub ButtonAddLocation_Click(sender As Object, e As EventArgs) Handles ButtonAddLocation.Click
        If BindingNavigatorPositionItem.Text = "0" Then Return
        If MessageBox.Show("Do you want to do the DEBUG STAGE IN for New Location.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            BackColor = Color.Yellow
            mySig.AddLocationsInDebug(RejectedByTextBox.Text, WorkOrderOpSerialNbIDTextBox.Text,
                                  RejectGroupNumberTextBox.Text, DefectCodeTextBox.Text,
                                  TechnologyTextBox.Text, DefectDetailsTextBox.Text)

            loadData()
            MsgBox("STAGE IN done for the serial number.
                            Please do the STAGE OUT.")
            BackColor = SystemColors.Control
        End If
    End Sub


End Class

