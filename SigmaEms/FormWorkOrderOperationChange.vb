Imports System.Net.Mail
Imports System.Text

Public Class FormWorkOrderOperationChange
    Dim mysig As New SigmaDataHandler
    Dim concessionRequired As Boolean = True
    Dim needRevert As Boolean = False
    Dim productOperationIndexWhereChangeObserved As Integer = -1
    Dim newoperationsequecenumber As Integer = 0
    Dim insertFromoperationsequecenumber As Integer = 0
    Dim newstage As String = ""
    Dim newstagegroup As String = ""
    Dim mydummyWorkOrderID = 26146
    Dim _WOOpIDAndSequenceNumberWhereChangesFound As New Dictionary(Of Integer, Integer)()
    Dim _WOOpIDAndStageWhereChangesFound As New Dictionary(Of Integer, String)()
    Dim _productIDToChange = 0
    Dim _WorkOrderIDToChange = 0
    Dim _changeWipStageAlsoForWOOpID = 0
    Dim firstChangeRowIndex As Integer = -1
    Private Sub FormWorkOrderOperationChange_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysig.OpenConnection()
        Me.WorkOrderListTableAdapter.Fill(Me.DataSetReports.WorkOrderList)
        WorkOrderListBindingSource.Filter = "WorkOrderClosureDate is null"

        If currentUserDbRoles.Contains("Sig_Admin") Then
            revert.Visible = True
        Else
            revert.Visible = False
        End If
    End Sub
    Private Sub FormWorkOrderOperationChange_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        mysig.CloseConnection()
    End Sub
    Private Sub clearoldvalues()
        concessionRequired = True
        needRevert = False
        productOperationIndexWhereChangeObserved = -1
        newoperationsequecenumber = 0
        newstage = ""
        newstagegroup = ""
        _WorkOrderIDToChange = 0
        _productIDToChange = 0
        _changeWipStageAlsoForWOOpID = 0
        _WOOpIDAndSequenceNumberWhereChangesFound.Clear()
        _WOOpIDAndStageWhereChangesFound.Clear()
        insertFromoperationsequecenumber = 0
        firstChangeRowIndex = -1
    End Sub
    Sub recompare()
        clearoldvalues()
        Dim currentrow As DataGridViewRow = WorkOrderListAdvancedDataGridView.CurrentRow
        Dim workorderid = currentrow.Cells("WorkOrderID").Value
        _WorkOrderIDToChange = workorderid
        Me.WorkOrderOperationsTableAdapter.Fill(Me.DataSetReports.WorkOrderOperations, CType(workorderid, Integer))
        Dim productID = mysig.GetProductIdForProductCode(currentrow.Cells("ProductCode").Value)
        _productIDToChange = productID
        Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, CType(productID, Integer))
        GroupBox2.Text = "Current Operations For Work Order " & currentrow.Cells("WorkOrderNumber").Value
        GroupBox3.Text = "Current Operations In Product Master For " & currentrow.Cells("ProductCode").Value
        CompareGridViews()
    End Sub
    Private Sub WorkOrderListAdvancedDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderListAdvancedDataGridView.CellEnter
        recompare()
    End Sub
    Private Sub CompareGridViews()
        ChangesObserved.Items.Clear()
        StepsInvolved.Items.Clear()
        _WOOpIDAndSequenceNumberWhereChangesFound.Clear()
        _WOOpIDAndStageWhereChangesFound.Clear()
        Dim rowCount1 As Integer = WorkOrderOperationsDataGridView.Rows.Count
        Dim rowCount2 As Integer = OperationDataGridView.Rows.Count
        Dim maxRows As Integer = Math.Max(rowCount1, rowCount2)

        For rowIndex As Integer = 0 To maxRows - 1
            If rowIndex >= rowCount1 Then
                ChangesObserved.Items.Add($"Row {rowIndex + 1} is missing in Work Order Operations.")
                If firstChangeRowIndex = -1 Then firstChangeRowIndex = rowIndex
                Continue For
            ElseIf rowIndex >= rowCount2 Then
                ChangesObserved.Items.Add($"Row {rowIndex + 1} is missing in Product Operation.")
                If firstChangeRowIndex = -1 Then firstChangeRowIndex = rowIndex
                Continue For
            End If
            Dim operationSequenceNumber1 As Object = WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("OperationSequenceNumber").Value
            Dim operationSequenceNumber2 As Object = OperationDataGridView.Rows(rowIndex).Cells("P_OperationSequenceNumber").Value
            If Not Equals(operationSequenceNumber1, operationSequenceNumber2) Then
                If firstChangeRowIndex = -1 Then firstChangeRowIndex = rowIndex
                _WOOpIDAndSequenceNumberWhereChangesFound.Add(WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("WorkOrderOperationID").Value, Convert.ToInt32(operationSequenceNumber1))
                ChangesObserved.Items.Add($"Row {rowIndex + 1}: OperationSequenceNumber mismatch: WorkOrder='{operationSequenceNumber1}' vs Operation='{operationSequenceNumber2}'")
            End If
            Dim stage1 As String
            Try
                stage1 = WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("OperationName").Value
            Catch ex As Exception
                stage1 = ""
            End Try

            Dim stage2 As String = OperationDataGridView.Rows(rowIndex).Cells("P_OperationName").Value
            If Not Equals(stage1, stage2) Then
                If firstChangeRowIndex = -1 Then firstChangeRowIndex = rowIndex
                _WOOpIDAndStageWhereChangesFound.Add(WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("WorkOrderOperationID").Value, stage1.ToString())
                If _WOOpIDAndSequenceNumberWhereChangesFound.ContainsKey(WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("WorkOrderOperationID").Value) = False Then
                    _WOOpIDAndSequenceNumberWhereChangesFound.Add(WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("WorkOrderOperationID").Value, Convert.ToInt32(operationSequenceNumber1))
                End If

                ChangesObserved.Items.Add($"Row {rowIndex + 1}: Stage mismatch: WorkOrder='{stage1}' vs Operation='{stage2}'")
            End If
            If (_WOOpIDAndSequenceNumberWhereChangesFound.Count > 0 Or _WOOpIDAndStageWhereChangesFound.Count > 0) And insertFromoperationsequecenumber = 0 Then
                insertFromoperationsequecenumber = OperationDataGridView.Rows(rowIndex).Cells("P_OperationSequenceNumber").Value
            End If

            If (_WOOpIDAndSequenceNumberWhereChangesFound.Count > 0 Or _WOOpIDAndStageWhereChangesFound.Count > 0) And newoperationsequecenumber = 0 And OperationDataGridView.Rows(rowIndex).Cells("P_Stage").Value <> "" Then
                newoperationsequecenumber = OperationDataGridView.Rows(rowIndex).Cells("P_OperationSequenceNumber").Value
                newstage = OperationDataGridView.Rows(rowIndex).Cells("P_Stage").Value
                newstagegroup = OperationDataGridView.Rows(rowIndex).Cells("P_StageGroup").Value
            End If
        Next
        If _WOOpIDAndSequenceNumberWhereChangesFound.Count = 0 AndAlso _WOOpIDAndStageWhereChangesFound.Count = 0 Then
            ChangesObserved.Items.Add("No differences found.")
        End If
        If firstChangeRowIndex <> -1 Then
            For rowIndex As Integer = firstChangeRowIndex To rowCount1 - 1
                Dim workOrderOperationID As Integer = WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("WorkOrderOperationID").Value
                If Not _WOOpIDAndSequenceNumberWhereChangesFound.ContainsKey(workOrderOperationID) Then
                    _WOOpIDAndSequenceNumberWhereChangesFound.Add(
                workOrderOperationID,
                Convert.ToInt32(WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("OperationSequenceNumber").Value)
            )
                End If
            Next
        End If
        If _WOOpIDAndSequenceNumberWhereChangesFound.Count > 0 Or _WOOpIDAndStageWhereChangesFound.Count > 0 Then
            Dim movedSlNbCount As Long = mysig.getMovedSlNbsCount(CLng(WorkOrderListAdvancedDataGridView.CurrentRow.Cells("WorkOrderID").Value))
            If movedSlNbCount <> 0 Then
                StepsInvolved.Items.Add(StepsInvolved.Items.Count + 1 & ". Please Raise A Concession To Perform This Change")
                If mysig.getMovedSlNbsCountWichHaveMovedPastChange(_WOOpIDAndSequenceNumberWhereChangesFound.Keys.First) <> 0 Then
                    StepsInvolved.Items.Add(StepsInvolved.Items.Count + 1 & ". Serial Numbers Need To Be Reverted to WIP " & _WOOpIDAndSequenceNumberWhereChangesFound(_WOOpIDAndStageWhereChangesFound.Keys.First) & "-" & _WOOpIDAndStageWhereChangesFound(_WOOpIDAndStageWhereChangesFound.Keys.First))
                    For Each operations In _WOOpIDAndStageWhereChangesFound
                        StepsInvolved.Items.Add(StepsInvolved.Items.Count + 1 & ". " & _WOOpIDAndSequenceNumberWhereChangesFound(operations.Key) & "-" & operations.Value & " Will be removed from Work Order")
                    Next
                    StepsInvolved.Items.Add(StepsInvolved.Items.Count + 1 & ". " & "WIP Stage Of Serial Numbers Will Be Changed To " & newoperationsequecenumber & "-" & newstage)
                    StepsInvolved.Items.Add(StepsInvolved.Items.Count + 1 & ". " & "WIP Stage Group Of Serial Numbers Will Be Changed To " & newstagegroup)
                    needRevert = True
                End If
                If mysig.getMovedSlNbsCountWichHaveMovedPastChange((_WOOpIDAndSequenceNumberWhereChangesFound.Keys.First) - 1) > 0 Then
                    _changeWipStageAlsoForWOOpID = (_WOOpIDAndSequenceNumberWhereChangesFound.Keys.First) - 1

                End If
            Else
                concessionRequired = False
            End If
        End If
    End Sub
    Private Sub BtnConfirm_Click(sender As Object, e As EventArgs) Handles BtnConfirm.Click
        Dim isapproved As Boolean = False
        Dim currentrow As DataGridViewRow = WorkOrderListAdvancedDataGridView.CurrentRow
        If currentUserDbRoles.Contains("Sig_Admin") Or currentrow.Cells("WorkOrderNumber").Value.ToString.StartsWith("DUM") Then
            GoTo skip
        End If

        Try
            isapproved = mysig.IsWorkOrderApprovedOnTime(_WorkOrderIDToChange)
        Catch ex As Exception
            MessageBox.Show("Make Sure Quality Is Approved After Product Manager Approval", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End Try

        If Not isapproved Then
            MessageBox.Show("Make Sure Quality Is Approved After Product Manager Approval", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

skip:
        If _WOOpIDAndSequenceNumberWhereChangesFound.Count = 0 Then Exit Sub
        Me.Cursor = Cursors.WaitCursor
        If MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) = DialogResult.OK Then
            ProgressBar1.Maximum = _WOOpIDAndSequenceNumberWhereChangesFound.Count + 1

            ' Journal the before-state first. The unlink proc overwrites WorkOrderOperationID
            ' with -1 and WipStage with the new value and records neither, so without this
            ' snapshot a revert can only guess at the original links.
            Dim undoBatchID As Integer = mysig.BeginOperationChangeUndo(_WorkOrderIDToChange)
            Dim maxOpIdBefore As Integer = mysig.GetMaxWorkOrderOperationID(_WorkOrderIDToChange)

            For Each woopid In _WOOpIDAndSequenceNumberWhereChangesFound.Keys
                mysig.CaptureOperationChangeUndo(undoBatchID, woopid, _changeWipStageAlsoForWOOpID)
                mysig.MoveOperationsToDummyWorkOrder(mydummyWorkOrderID, woopid)
                mysig.UnLinkOperationFromStageBooking(WorkOrderOperationID:=woopid, newoperationsequecenumber:=newoperationsequecenumber, newstage:=newstage, newstagegroup:=newstagegroup, _changeWipStageAlsoForWOOpID)
                If Not _WOOpIDAndSequenceNumberWhereChangesFound.Keys.Last = woopid Then
                    ProgressBar1.Value += 1
                End If

            Next
            If insertFromoperationsequecenumber > 0 Then
                mysig.ChangeWorkOrderOperations(WorkOrderID:=_WorkOrderIDToChange, ProductID:=_productIDToChange, newoperationsequecenumber:=insertFromoperationsequecenumber)
            End If

            ' Record the rows the re-insert created, so the revert knows what to remove.
            mysig.CaptureAddedOperations(undoBatchID, _WorkOrderIDToChange, maxOpIdBefore)

        End If
        Me.WorkOrderOperationsTableAdapter.Fill(Me.DataSetReports.WorkOrderOperations, _WorkOrderIDToChange)
        Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, _productIDToChange)
        clearoldvalues()
        CompareGridViews()
        ProgressBar1.PerformStep()
        MessageBox.Show("Completed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ProgressBar1.Value = 0
        Me.Cursor = Cursors.Default
    End Sub


    Private Sub BtnApprove_Click(sender As Object, e As EventArgs) Handles BtnApprove.Click
        recompare()
        If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
            MessageBox.Show("Your Not Authorized to Approve")
            Exit Sub
        End If

        If Not mysig.IsProductApproved(_productIDToChange) Then
            MessageBox.Show("Product is not approved for changes. Please get the Product Master approved first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        mysig.ApproveWorkOrderOperationChange(_WorkOrderIDToChange)

        ' Prepare email content
        Dim workOrderNumber As String = WorkOrderListAdvancedDataGridView.CurrentRow.Cells("WorkOrderNumber").Value.ToString()
        Dim productCode As String = WorkOrderListAdvancedDataGridView.CurrentRow.Cells("ProductCode").Value.ToString()

        Dim emailBody As New StringBuilder()
        emailBody.AppendLine($"<h2>Work Order: {workOrderNumber}</h2>")
        emailBody.AppendLine($"<h3>Product Code: {productCode}</h3>")
        emailBody.AppendLine("<h4>Change Summary</h4>")

        ' Create the table for comparison
        emailBody.AppendLine("<table border='1' style='border-collapse: collapse; width: 100%;'>")
        emailBody.AppendLine("<thead>")
        emailBody.AppendLine("<tr style='background-color: #f2f2f2;'>")
        emailBody.AppendLine("<th>Row</th>")
        emailBody.AppendLine("<th>Current Operation Sequence No</th>")
        emailBody.AppendLine("<th>New Operation Sequence No</th>")
        emailBody.AppendLine("<th>Current Stage</th>")
        emailBody.AppendLine("<th>New Stage</th>")
        emailBody.AppendLine("</tr>")
        emailBody.AppendLine("</thead>")
        emailBody.AppendLine("<tbody>")

        Dim rowCount1 As Integer = WorkOrderOperationsDataGridView.Rows.Count
        Dim rowCount2 As Integer = OperationDataGridView.Rows.Count
        Dim maxRows As Integer = Math.Max(rowCount1, rowCount2)

        For rowIndex As Integer = 0 To maxRows - 1
            Dim woSequence As String = If(rowIndex < rowCount1, WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("OperationSequenceNumber").Value.ToString(), "N/A")
            Dim poSequence As String = If(rowIndex < rowCount2, OperationDataGridView.Rows(rowIndex).Cells("P_OperationSequenceNumber").Value.ToString(), "N/A")
            Dim woStage As String = If(rowIndex < rowCount1, WorkOrderOperationsDataGridView.Rows(rowIndex).Cells("OperationName").Value.ToString(), "N/A")
            Dim poStage As String = If(rowIndex < rowCount2, OperationDataGridView.Rows(rowIndex).Cells("P_OperationName").Value.ToString(), "N/A")

            ' Check for mismatches to apply color
            Dim rowColor As String = If(woSequence <> poSequence Or woStage <> poStage, "background-color: #ffcccc;", "")

            emailBody.AppendLine($"<tr style='{rowColor}'>")
            emailBody.AppendLine($"<td>{rowIndex + 1}</td>")
            emailBody.AppendLine($"<td>{woSequence}</td>")
            emailBody.AppendLine($"<td>{poSequence}</td>")
            emailBody.AppendLine($"<td>{woStage}</td>")
            emailBody.AppendLine($"<td>{poStage}</td>")
            emailBody.AppendLine("</tr>")
        Next

        emailBody.AppendLine("</tbody>")
        emailBody.AppendLine("</table>")

        ' Configure and send the email
        Try

            ' Configure email
            Dim smtp As New SmtpClient("automail.centum.in") With {
                .UseDefaultCredentials = False,
                .Port = 25
            }
            Dim mm As New MailMessage() With {
                .From = New MailAddress("itadmin@centumelectronics.com"),
                .Subject = $"Work Order Operation Change Is Approved By Quality({Environment.UserName}) - Work Order {workOrderNumber}",
                .Body = emailBody.ToString(),
                .IsBodyHtml = True
            }
            mm.To.Add("EMS-NPI@centumelectronics.com")
            mm.To.Add("EMS-Quality@centumelectronics.com")
            mm.CC.Add("sigmasupport@centumelectronics.com")
            ' Send the email
            smtp.Send(mm)
            MessageBox.Show("Approved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error sending email: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Brings back the last operation change on the selected work order, from the values
    ' journalled at Confirm time (Tbl_WoOperationChangeUndo). Everything is restored by
    ' recorded ID — the operations come back off the dummy WO, the '(ULK)' stage-outs are
    ' relinked to the exact operations they were taken from, and WipStage is put back.
    Private Sub revert_Click(sender As Object, e As EventArgs) Handles revert.Click
        If WorkOrderListAdvancedDataGridView.CurrentRow Is Nothing Then Exit Sub

        Dim currentrow As DataGridViewRow = WorkOrderListAdvancedDataGridView.CurrentRow
        Dim woid As Integer = CInt(currentrow.Cells("WorkOrderID").Value)
        Dim woNumber As String = currentrow.Cells("WorkOrderNumber").Value.ToString()

        Dim changedBy As String = ""
        Dim changedAt As String = ""
        Dim batchID As Integer = mysig.GetLastUnrevertedOperationChangeBatch(woid, changedBy, changedAt)

        If batchID = 0 Then
            MessageBox.Show("No operation change is recorded against " & woNumber & " to bring back." & vbCrLf & vbCrLf &
                            "Changes made before the undo journal was introduced cannot be reverted from here.",
                            "Nothing To Revert", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim opsToRestore, opsToRemove, bookingsToRelink, serialsToRestore As Integer
        mysig.GetOperationChangeBatchSummary(batchID, opsToRestore, opsToRemove, bookingsToRelink, serialsToRestore)

        Dim prompt As String = "Bring back the operation change on " & woNumber & "?" & vbCrLf & vbCrLf &
                               "Changed by " & changedBy & " on " & changedAt & vbCrLf & vbCrLf &
                               opsToRestore & " operation(s) will be restored to the work order" & vbCrLf &
                               opsToRemove & " operation(s) added by the change will be removed" & vbCrLf &
                               bookingsToRelink & " stage-out record(s) will be relinked" & vbCrLf &
                               serialsToRestore & " serial number(s) will get their WIP stage back"

        If MessageBox.Show(prompt, "Confirm Revert", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) <> DialogResult.OK Then
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Try
            Dim reMapped As Integer = 0
            Dim parked As Integer = 0
            mysig.RevertOperationChange(batchID, mydummyWorkOrderID, reMapped, parked)

            Dim result As String = "Revert completed."
            If reMapped > 0 Then
                result &= vbCrLf & vbCrLf & reMapped & " stage-out record(s) booked after the change were carried " &
                          "across to the restored operations."
            End If
            If parked > 0 Then
                result &= vbCrLf & vbCrLf & parked & " operation(s) added by the change could not be removed because " &
                          "boards were already staged out on them and the stage does not exist in the restored " &
                          "routing. They have been moved to the dummy work order so the records are kept — please " &
                          "review these with Quality."
            End If
            MessageBox.Show(result, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Revert failed, nothing was changed:" & vbCrLf & vbCrLf & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try

        Me.WorkOrderOperationsTableAdapter.Fill(Me.DataSetReports.WorkOrderOperations, woid)
        Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, CType(mysig.GetProductIdForProductCode(currentrow.Cells("ProductCode").Value), Integer))
        clearoldvalues()
        _WorkOrderIDToChange = woid
        CompareGridViews()
    End Sub
End Class

#Region "Dumpster"
'Private Sub BtnLoadData_Click(sender As Object, e As EventArgs)
'    If txtConsessionReference.Text <> "" Then
'        Dim ConID As Integer = 0
'        Dim isRefeferenceID As Boolean = Integer.TryParse(txtConsessionReference.Text, ConID)
'        Dim commaSeparatedWos As String = ""
'        If isRefeferenceID Then
'            commaSeparatedWos = mysig.GetWorkOrderNumbersForAConcession(ConID)
'        Else
'            commaSeparatedWos = mysig.GetWorkOrderNumbersForAConcession(txtConsessionReference.Text)
'        End If
'        Dim WoDt As New DataTable
'        Dim woPattern As String = "^[A-Z]{3}\d{6}$"
'        Dim regex As New System.Text.RegularExpressions.Regex(woPattern)
'        WoDt.Columns.Add("Work Order Number")
'        For Each wo In commaSeparatedWos.Split(",")
'            Dim sanitizedWo As String = wo.Trim()
'            Dim letters As String = New String(sanitizedWo.Where(Function(c) Char.IsLetter(c)).ToArray()).ToUpper()
'            Dim digits As String = New String(sanitizedWo.Where(Function(c) Char.IsDigit(c)).ToArray())
'            If digits.Length > 6 Then
'                digits = digits.Substring(0, 6)
'            End If
'            If letters.Length = 3 AndAlso digits.Length = 6 Then
'                Dim finalWo As String = letters & digits
'                If regex.IsMatch(finalWo) Then
'                    WoDt.Rows.Add(finalWo)
'                End If
'            End If
'        Next
'        AffectedWODgv.DataSource = WoDt
'    End If
'End Sub
#End Region