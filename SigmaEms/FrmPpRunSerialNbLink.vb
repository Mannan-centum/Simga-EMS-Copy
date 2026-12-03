Public Class FrmPpRunSerialNbLink

    Dim mySig As New SigmaDataHandler

    Private Sub FrmPpRun_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub FrmPpRun_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        mySig.OpenConnection()
        Me.KeyPreview = True 'enable key preview to handle CTRL-C and CTRL-V
        Me.chkScanPcbaSlNb.Checked = False
        Me.AutoScroll = True

        If RunIDTextBox.TextLength > 0 Then
            Me.PP_TraceabilityLinkTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLink, CInt(TraceabilityNumberTextBox.Text))
            updateNumberOfBoards()
        End If

        For Each col As DataGridViewColumn In dgvNbBoards.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        'For Each col As DataGridViewColumn In PP_TraceabilityLinkDataGridView.Columns
        '    col.SortMode = DataGridViewColumnSortMode.NotSortable
        'Next
    End Sub

    'Private Sub PP_RunBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles PP_RunBindingSource.CurrentChanged
    '    If RunIDTextBox.TextLength > 0 Then
    '        Me.PP_TraceabilityLinkTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLink, CInt(TraceabilityNumberTextBox.Text))
    '        chkScanPcbaSlNb.Checked = False
    '        chkScanPanelNb.Checked = False
    '        Application.DoEvents()
    '        updateNumberOfBoards()
    '        LabelLinkedQty.Text = PP_TraceabilityLinkDataGridView.RowCount - 1
    '    End If
    'End Sub

    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown
        If e.KeyCode = Keys.Enter Then

            If txtScanStr.TextLength > 0 Then
                txtScanStr.Text = UCase(txtScanStr.Text)
                If chkScanPanelNb.Checked = True Then
                    If Not IsNumeric(txtScanStr.Text.Replace("-T", "").Replace("-B", "")) Then
                        addMessage(txtScanStr.Text & " is not a valid panel number")
                        txtScanStr.Text = ""
                        Exit Sub
                    End If
                    Dim panelNb As Long = CLng(txtScanStr.Text.Replace("-T", "").Replace("-B", ""))
                    Dim slNbsList As List(Of String) = mySig.getSerialNbsForAPanelNb(panelNb)
                    For i = 0 To slNbsList.Count - 1
                        markTraceability(slNbsList(i))
                    Next
                Else
                    markTraceability(txtScanStr.Text)
                End If
                txtScanStr.Text = ""
            End If
        End If
    End Sub

    Private Sub markTraceability(ByVal ScannedStr As String)
        If Me.chkScanPcbaSlNb.Checked = True Or Me.chkScanPanelNb.Checked = True Then
            updateNumberOfBoards()

            If mySig.isLoadingVerificationCompleted(CLng(TraceabilityNumberTextBox.Text)) = False Then
                addMessage("Loading verification not completed for this traceability number")
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If

            If mySig.getProductCodeForASerialNb(ScannedStr) <> Me.PcbaPartNumberTextBox.Text Then
                addMessage("Serial no. " & ScannedStr & " does not belong to " & Me.PcbaPartNumberTextBox.Text)
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If

            Dim dgvLink As DataGridView = Me.PP_TraceabilityLinkDataGridView
            dgvLink.Focus()
            Dim linkedSerialNbsCount As Integer = dgvLink.RowCount - 1
            If dgvNbBoards.RowCount = 0 Then
                addMessage("Traceability numbers not available for linking serial number " & ScannedStr)
                txtScanStr.Text = ""
                txtScanStr.Focus()
                Exit Sub
            End If
            Dim setNb As Long = -1
            Dim sumOfNbBoards As Long = 0

            For Each row As DataGridViewRow In dgvNbBoards.Rows
                sumOfNbBoards = sumOfNbBoards + CLng(row.Cells("colNbBoards").Value)
                If linkedSerialNbsCount < sumOfNbBoards Then
                    setNb = CLng(row.Cells("colSetNb").Value)
                    Exit For
                End If
            Next

            If setNb = -1 Then
                addMessage("No more traceability set numbers are available for linking serial number " & ScannedStr)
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
            dgvLink("LinkedDate", linkedSerialNbsCount).Value = Now
            Me.PP_TraceabilityLinkBindingSource.EndEdit()
            dgvLink.CurrentCell = dgvLink("LinkDgvTraceabilityNumber", dgvLink.RowCount - 1)
            Me.PP_TraceabilityLinkTableAdapter.Update(Me.DataSetPp.PP_TraceabilityLink)
            LabelLinkedQty.Text = PP_TraceabilityLinkDataGridView.RowCount - 1


            'Auto stage-out for 'COMPONENT ASSEMBLY AND SOLDERING' stage for Rafael products - 28/12/2016
            If mySig.getWipStageForASerialNb(ScannedStr).Contains("COMPONENT ASSEMBLY AND SOLDERING") Then
                Dim woOpSlNbId As Long = mySig.autoStageOutgetWoOpSerialNbIdForASerialNb(ScannedStr)
                If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
                    mySig.appendWoOpSerialNb(mySig.autoStageOutgetWoOpIdForASerialNb(ScannedStr), ScannedStr, "P", "")
                    Dim currentStageGroup As String = ""
                    Dim currentStage As String = mySig.getCurrentStageForASerialNb(mySig.getWorkOrderIdForASerialNb(ScannedStr), ScannedStr, currentStageGroup)
                    If currentStage = "" Then
                        currentStage = "Closed"
                        currentStageGroup = "Closed"
                    End If
                    mySig.updateWipStageForASerialNb(ScannedStr, currentStage, currentStageGroup)
                    Logger.WriteEntry("Auto stage-out done for stage 'COMPONENT ASSEMBLY AND SOLDERING'. Serial No. " & ScannedStr)
                End If
            End If
            '--------End of  auto stage-out

            ''Update balance qty for unchanged reels
            'For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
            '    If row.Cells("ReelChanged").Value <> True Then
            '        row.Cells("BalanceQty").Value = row.Cells("BalanceQty").Value - row.Cells("QtyPerBoard").Value
            '    End If
            'Next

            txtScanStr.Focus()
            Exit Sub
        End If

        updateNumberOfBoards()
    End Sub

    Private Sub FrmPpRun_MouseWheel(sender As Object, e As MouseEventArgs) Handles Me.MouseWheel
        If e.Delta > 0 Then
            Me.PP_RunBindingSource.MovePrevious()
        Else
            Me.PP_RunBindingSource.MoveNext()
        End If
    End Sub

    Private Sub updateNumberOfBoards()
        Dim setNbsList As New List(Of String)
        setNbsList.Clear()
        setNbsList = mySig.getSetNumbersForRunId(CLng(Me.RunIDTextBox.Text))

        dgvNbBoards.Rows.Clear()
        Dim setNbDic As New Dictionary(Of Long, Long)
        setNbDic.Clear()

        For i = 0 To setNbsList.Count - 1
            Dim setNb As Long = CLng(setNbsList(i))
            If Not setNbDic.ContainsKey(setNb) Then
                setNbDic.Add(setNb, setNb)
            End If
        Next

        'For Each row As DataGridViewRow In PP_RunItemsDataGridView.Rows
        '    Dim setNb As Long = CLng(row.Cells("SetNumber").Value)
        '    If Not setNbDic.ContainsKey(setNb) Then
        '        setNbDic.Add(setNb, setNb)
        '    End If
        'Next

        Dim sumOfNbOfBoardsLinkableToPreviousSetNb As Long = 0
        Dim runId As Long = CLng(Me.RunIDTextBox.Text)


        mySig.Stager_PP_RunItems_Delete(runId)
        mySig.Stager_PP_RunItems_Append(runId)

        For Each kvp As KeyValuePair(Of Long, Long) In setNbDic
            Dim possibleNbBoards As Long = mySig.getPossibleNbBoardsForRunIdAndSetNb(runId, kvp.Key, sumOfNbOfBoardsLinkableToPreviousSetNb)
            If possibleNbBoards <> -1 Then
                dgvNbBoards.Rows.Add()
                dgvNbBoards("colSetNb", dgvNbBoards.RowCount - 1).Value = kvp.Key
                dgvNbBoards("colNbBoards", dgvNbBoards.RowCount - 1).Value = possibleNbBoards
                'sumOfNbOfBoardsLinkableToPreviousSetNb = sumOfNbOfBoardsLinkableToPreviousSetNb + possibleNbBoards
                sumOfNbOfBoardsLinkableToPreviousSetNb = possibleNbBoards
            End If
        Next
        mySig.Stager_PP_RunItems_Delete(runId)

    End Sub

    Private Sub chkScanPcbaSlNb_CheckedChanged(sender As Object, e As EventArgs) Handles chkScanPcbaSlNb.CheckedChanged
        updateNumberOfBoards()
        chkScanPanelNb.CheckState = CheckState.Unchecked
    End Sub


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

            Me.DataSetPp.PP_Run.Clear()
            Me.DataSetPp.PP_TraceabilityLink.Clear()
            dgvNbBoards.Rows.Clear()

            If txtTraceNbFilter.TextLength = 0 Then Exit Sub
            Dim PCBAPartnumber = mySig.getPCBPartnumberforTrsacebility(CLng(txtTraceNbFilter.Text))

            If PCBAPartnumber.Contains("R01") Then
                If mySig.isr01TraceabilityCompleted((txtTraceNbFilter.Text).ToString()) = False Then 'Control implemented to block serial number linking if traceability is not completed - 2.0.0.59 - 12/05/2017
                    MsgBox("Traceability not completed for this traceability number", MsgBoxStyle.Information)
                    txtTraceNbFilter.Text = ""
                    Exit Sub
                End If
            End If

            If mySig.isTraceabilityCompleted(CLng(txtTraceNbFilter.Text)) = False Then 'Control implemented to block serial number linking if traceability is not completed - 2.0.0.59 - 12/05/2017
                MsgBox("Traceability not completed for this traceability number", MsgBoxStyle.Information)
                txtTraceNbFilter.Text = ""
                Exit Sub
            End If

            Me.PP_RunTableAdapter.Fill(Me.DataSetPp.PP_Run)
            Application.DoEvents()
            Dim bs As BindingSource = Me.PP_RunBindingSource
            If txtTraceNbFilter.TextLength = 0 Then
                bs.RemoveFilter()
            Else
                If IsNumeric(Me.txtTraceNbFilter.Text) Then
                    bs.Filter = "TraceabilityNumber = " & Me.txtTraceNbFilter.Text
                End If
            End If
            Application.DoEvents()

            If RunIDTextBox.TextLength > 0 Then
                Me.PP_TraceabilityLinkTableAdapter.Fill(Me.DataSetPp.PP_TraceabilityLink, CInt(TraceabilityNumberTextBox.Text))
                chkScanPcbaSlNb.Checked = False
                chkScanPanelNb.Checked = False
                Application.DoEvents()
                updateNumberOfBoards()
                LabelLinkedQty.Text = PP_TraceabilityLinkDataGridView.RowCount - 1
            End If
        End If
    End Sub


End Class