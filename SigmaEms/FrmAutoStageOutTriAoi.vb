Public Class FrmAutoStageOutTriAoi

    Dim processedFilesDic As New Dictionary(Of String, String)
    Dim blockedAlertedFiles As New Dictionary(Of String, String) 'line-blocked files: alerted once, re-checked every tick
    Dim emailedBlockedWOs As New Dictionary(Of String, String)   'WOs already emailed: one email per WO

    'Traceability gate caches - see the identical block in FrmAutoStageAOINew. A PASS is permanent
    'so the serial is never re-queried; a FAIL is never cached, so quality completing the records
    'clears the block on the next tick without anyone retrying.
    Dim traceGatePassedSerials As New HashSet(Of String)
    Dim traceGateEnabledByProduct As New Dictionary(Of String, Boolean)
    Dim traceGatePcbLinkByProduct As New Dictionary(Of String, Boolean)
    Dim traceGateAlertedFiles As New Dictionary(Of String, String)
    'Cooldown for FAILING serials. A fail is never cached permanently (quality's fix must clear
    'the block unaided), but re-asking every 10s tick would put an unlinked board on the gate's
    'fallback path - a scan of PP_TraceabilityLinkNewSerialNbs - six times a minute. Re-checking
    'at most once a minute keeps that bounded while still self-clearing promptly.
    Dim traceGateLastChecked As New Dictionary(Of String, DateTime)
    'Effective date per product, from the AoiTraceabilityGate row's SpecificReturnValue. The gate
    'applies only to work orders released on or after it, so boards already in flight under the
    'old rules are never blocked. Blank = applies to every work order.
    Dim traceGateMinWoDateByProduct As New Dictionary(Of String, String)
    ' Negative-balance check at AOI - on for products carrying a 'PpLinkBalanceGate' row.
    Dim traceGateNegCheckByProduct As New Dictionary(Of String, Boolean)
    Dim traceGateNegFromDateByProduct As New Dictionary(Of String, String)
    Const TRACE_GATE_RECHECK_SECONDS As Integer = 60

    Dim myMailer As New Mailer
    Dim myAutoStageOut As New clsAutoStageOut("Rework", "SMT : Surface Mount Technology")
    Dim mySig As New SigmaDataHandler

    Private Sub FrmAutoStageOutTriAoi_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Timer1.Enabled = False
        myAutoStageOut.closeConnection()
        blockedAlertedFiles.Clear()
        emailedBlockedWOs.Clear()
        traceGatePassedSerials.Clear()
        traceGateEnabledByProduct.Clear()
        traceGatePcbLinkByProduct.Clear()
        traceGateAlertedFiles.Clear()
        traceGateLastChecked.Clear()
        traceGateMinWoDateByProduct.Clear()
        traceGateNegCheckByProduct.Clear()
        traceGateNegFromDateByProduct.Clear()
    End Sub

    Private Sub FrmAutoStageOutTriAoi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
        processedFilesDic.Clear()
        blockedAlertedFiles.Clear()
        emailedBlockedWOs.Clear()
        myAutoStageOut.openConnection()
        Timer1.Interval = 10000 'Check for new files once every 10 seconds
        Timer1.Enabled = True
        addMessage("Auto stage-out will be done only for the products tested in the last 5 minutes")
        addMessage("and for the serial numbers which are in 'AOI TOP' or 'AOI BOTTOM' WIP stage")
        addMessage("-------------------------------------------------------------------------------------------------------------------------------------------------")
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        Me.StatusLabel.Text = "Checking new test result files . . ."
        Application.DoEvents()

        If Not System.IO.Directory.Exists(txtResultFilesPath.Text) Then
            addMessage("Directory not found - " & txtResultFilesPath.Text)
            Timer1.Enabled = True
            Exit Sub
        End If

        Dim myDir As New System.IO.DirectoryInfo(txtResultFilesPath.Text)
        Dim fileInfoArray As IO.FileInfo() = myDir.GetFiles("*.txt")
        Dim myFile As IO.FileInfo

        Dim span As TimeSpan
        For Each myFile In fileInfoArray
            span = Now().Subtract(myFile.LastWriteTime)
            If (((span.Days * 24) + (span.Hours)) * 60) + span.Minutes < 5 Then 'auto stage out only the files which are created in the last 5 minutes

                Dim txtFilePath = myFile.FullName
                Dim txtList As New List(Of String)
                txtList.Clear()
                Dim sr As New System.IO.StreamReader(txtFilePath)
                Do While sr.Peek <> -1 ' Is -1 when no data exists on the next line of the CSV file
                    txtList.Add(sr.ReadLine)
                Loop
                sr.Close()

                Dim serialNb As String = Strings.UCase(txtList(1)) 'Serial number is in 2nd line of result file
                ' Dim serialNb As String = Strings.UCase("CNT2315-0092")
                If myAutoStageOut.GetProjectName(serialNb).Contains("Rafael") Then
                    If Not currentUserDbRoles.Contains("Sig_TRIAOIRafael") Then
                        MsgBox("You are not authorized to perform Rafael Project")
                        Exit Sub
                    End If
                End If
                ''
                Dim rsltFileName As String = myFile.Name
                Dim aoiTopOrBot As String = ""
                If Strings.UCase(txtList(0)).Contains("TOP") Then aoiTopOrBot = "AOI TOP"
                If Strings.UCase(txtList(0)).Contains("BOT") Then aoiTopOrBot = "AOI BOTTOM"

                If myAutoStageOut.IsAoiBlockedForThisRafaelPartNumber(myAutoStageOut.getProductCodeForASerialNb(serialNb), aoiTopOrBot.Substring(4, 3)) Then
                    MsgBox(String.Format("Stage out blocked for this serial number {0} beacuse passive component body mark not teached", serialNb))
                    Timer1.Enabled = True
                    Return
                End If

                If Not processedFilesDic.ContainsKey(rsltFileName) Then

                    ' --- SMT line qualification: the line the board ran on is in line 3 of the log (e.g. "LINE 03") ---
                    Dim configuredSmtLines As String = mySig.GetWorkOrderSmtLine(serialNb)
                    If Not String.IsNullOrWhiteSpace(configuredSmtLines) Then        ' no lines configured -> no restriction
                        Dim loggedLine As String = ""
                        If txtList.Count > 2 Then loggedLine = txtList(2)            ' 3rd line of the file
                        Dim loggedLineNorm As String = NormalizeSmtLine(loggedLine)
                        If loggedLineNorm = "" Then                                  ' line not in log -> allow + warn
                            addMessage("WARNING: Line not found in test log for serial " & serialNb & ". Stage-out allowed.")
                        Else
                            Dim lineMatched As Boolean = False
                            For Each ln As String In configuredSmtLines.Split(";"c)
                                If NormalizeSmtLine(ln) = loggedLineNorm Then
                                    lineMatched = True
                                    Exit For
                                End If
                            Next
                            If Not lineMatched Then                                  ' line not qualified -> block + skip
                                If Not blockedAlertedFiles.ContainsKey(rsltFileName) Then
                                    addMessage("Stage-out BLOCKED: serial " & serialNb & " ran on " & loggedLine.Trim() & ", but product is qualified only for " & configuredSmtLines)
                                    blockedAlertedFiles.Add(rsltFileName, rsltFileName)
                                    Dim blockedWoNb As String = mySig.getWorkOrderNbForASerialNb(serialNb)
                                    If Not String.IsNullOrWhiteSpace(blockedWoNb) AndAlso Not emailedBlockedWOs.ContainsKey(blockedWoNb) Then
                                        'emailedBlockedWOs.Add(blockedWoNb, blockedWoNb)
                                        'myMailer.SendAoiLineBlockAlert(serialNb, rsltFileName, loggedLine.Trim(), configuredSmtLines)
                                    End If
                                End If
                                ShowBlockAlert("Serial " & serialNb & " ran on " & loggedLine.Trim() & vbCrLf & vbCrLf &
                                               "This work order is qualified only for: " & configuredSmtLines & vbCrLf & vbCrLf &
                                               "Stage-out NOT done. Contact Quality to verify and unblock.")
                                Continue For                                         ' re-checked on the next tick
                            End If
                            If blockedAlertedFiles.ContainsKey(rsltFileName) Then     ' block cleared by quality
                                blockedAlertedFiles.Remove(rsltFileName)
                                addMessage("Block cleared: work order now qualified for " & loggedLine.Trim() & ". Processing serial " & serialNb)
                            End If
                        End If
                    End If
                    ' --- end SMT line check ---

                    ' --- Traceability gate: no traceability records, no stage-out ---------------
                    ' Same gate as FrmAutoStageAOINew. Zero cost per tick for an already-passed
                    ' serial or a disabled product; otherwise one proc call = two index seeks.
                    ' SMT only: gate a board only while it is at an SMT AOI stage (AOI TOP / AOI BOTTOM, or a
                    ' rework stage carrying one in [..]). A PTH AOI board, or one not at AOI at all, is not
                    ' staged out by this form anyway - holding it here would only raise a false alert. Not
                    ' added to the passed set, so it is still checked if it later reaches SMT AOI.
                    Dim gateWipStage As String = UCase(Convert.ToString(myAutoStageOut.getWipStage(serialNb)))
                    If Not traceGatePassedSerials.Contains(serialNb) AndAlso
                       gateWipStage.Contains("AOI") AndAlso Not gateWipStage.Contains("PTH") Then
                        Dim tracePrdCode As String = myAutoStageOut.getProductCodeForASerialNb(serialNb)

                        If Not traceGateEnabledByProduct.ContainsKey(tracePrdCode) Then
                            ' Gate + effective date in ONE lookup, matched on the stored value as a
                            ' PREFIX of the product code - so a Rafael product released tomorrow is
                            ' covered by the same 'R01' row, with nothing to remember.
                            Dim gateCutoff As String = ""
                            traceGateEnabledByProduct(tracePrdCode) =
                                mySig.TryGetAoiTraceabilityGate(tracePrdCode, gateCutoff)
                            traceGateMinWoDateByProduct(tracePrdCode) = gateCutoff
                            traceGatePcbLinkByProduct(tracePrdCode) = mySig.IsPcbBatchLinkEnabled(tracePrdCode)
                            Dim negFromDate As String = ""
                            traceGateNegCheckByProduct(tracePrdCode) = mySig.TryGetPcbGate("PpLinkBalanceGate", tracePrdCode, negFromDate)
                            traceGateNegFromDateByProduct(tracePrdCode) = negFromDate
                        End If

                        If traceGateEnabledByProduct(tracePrdCode) Then
                            ' Cooldown: a serial that just failed is not re-queried for 60s. Without
                            ' this an unlinked board takes the gate's fallback path six times a
                            ' minute, forever. The block still clears on its own, just a tick later.
                            If traceGateLastChecked.ContainsKey(serialNb) AndAlso
                               Now.Subtract(traceGateLastChecked(serialNb)).TotalSeconds < TRACE_GATE_RECHECK_SECONDS Then
                                Continue For
                            End If
                            traceGateLastChecked(serialNb) = Now

                            Dim gateApplies As Boolean = False
                            Dim hasSmtLink As Boolean = False
                            Dim hasPcbBatch As Boolean = False
                            Dim hasNegativeBalance As Boolean = False

                            ' A DB error must not stop the line - only a definite "no records" blocks.
                            If mySig.GetSerialTraceabilityStatus(serialNb, traceGateMinWoDateByProduct(tracePrdCode),
                                                                 gateApplies, hasSmtLink, hasPcbBatch, hasNegativeBalance,
                                                                 traceGateNegCheckByProduct(tracePrdCode),
                                                                 traceGatePcbLinkByProduct(tracePrdCode),
                                                                 traceGateNegFromDateByProduct(tracePrdCode)) Then
                                ' Work order released before the cutoff - built under the old rules,
                                ' so it is passed through and never asked about again.
                                If Not gateApplies Then
                                    traceGatePassedSerials.Add(serialNb)
                                    traceGateLastChecked.Remove(serialNb)
                                    GoTo TraceGateDone
                                End If

                                Dim missing As String = ""
                                If Not hasSmtLink Then missing = "SMT component traceability"
                                If traceGatePcbLinkByProduct(tracePrdCode) AndAlso Not hasPcbBatch Then
                                    If missing <> "" Then missing &= " and "
                                    missing &= "PCB batch record (PCB BAKING IN)"
                                End If
                                ' Linked, but to a reel that went negative - more boards were linked
                                ' to it than it held, so this board's component record is not true.
                                If hasNegativeBalance Then
                                    If missing <> "" Then missing &= " and "
                                    missing &= "valid component balance (it is linked to a reel with NEGATIVE balance in traceability)"
                                End If

                                If missing <> "" Then
                                    If Not traceGateAlertedFiles.ContainsKey(rsltFileName) Then 'log once per file
                                        addMessage("Stage-out BLOCKED: serial " & serialNb & " has no " & missing & ".")
                                        traceGateAlertedFiles.Add(rsltFileName, rsltFileName)
                                    End If
                                    ShowBlockAlert("Serial " & serialNb & " has no " & missing & "." & vbCrLf & vbCrLf &
                                                   "Stage-out NOT done. Contact Quality to complete the traceability records.")
                                    Continue For                                   ' re-checked on the next tick
                                End If

                                traceGatePassedSerials.Add(serialNb)               ' never ask again
                                traceGateLastChecked.Remove(serialNb)
                                If traceGateAlertedFiles.ContainsKey(rsltFileName) Then
                                    traceGateAlertedFiles.Remove(rsltFileName)
                                    addMessage("Traceability records now present. Processing serial " & serialNb)
                                End If
                            End If
                        Else
                            traceGatePassedSerials.Add(serialNb)                    ' gate off for this product
                        End If
                    End If
TraceGateDone:
                    ' --- end traceability gate ---

                    Dim wipStage As String = myAutoStageOut.getWipStage(serialNb)
                    addMessage("Test Result File: " & myFile.FullName)
                    addMessage("Serial No. " & serialNb & "  |  WIP Stage: " & wipStage)



                    Dim WipStage1 = String.Empty
                    Dim rejectionFlowWipStage = String.Empty
                    If wipStage.Contains("[") And wipStage.Contains("]") Then
                        WipStage1 = wipStage.Substring(wipStage.IndexOf("[") + 1, wipStage.Substring(wipStage.IndexOf("[")).Length - 2)
                        If WipStage1.Contains("TOP") Then
                            rejectionFlowWipStage = WipStage1.Substring(WipStage1.IndexOf("-") + 1, 7)
                        Else
                            rejectionFlowWipStage = WipStage1.Substring(WipStage1.IndexOf("-") + 1, 10)
                        End If

                    End If

                    If wipStage = aoiTopOrBot Or aoiTopOrBot = rejectionFlowWipStage Then

                        Dim defectsList As New List(Of String)
                        defectsList.Clear()
                        Dim testResult As String = ""

                        If txtList(8).Contains("PASS") Then testResult = "PASSED"


                        Dim alertMessage = myAutoStageOut.getCTQ(serialNb:=serialNb, AOI:=aoiTopOrBot)
                        If alertMessage <> "" Then
                            MessageBox.Show("CTQ:   " & alertMessage)
                        End If
                        If txtList(8).Contains("FAIL") Then testResult = "FAILED"

                        For i = 0 To txtList.Count - 1
                            Dim defectsArr() As String = Split(txtList(i), ";")
                            If defectsArr.Length >= 5 And (Not txtList(i).EndsWith("0")) And (Not txtList(i).EndsWith("IN")) Then
                                defectsList.Add(txtList(i))
                            End If
                        Next

                        If (testResult = "PASSED") And (defectsList.Count > 0) Then
                            testResult = "FAILED"
                        End If

                        Select Case testResult
                            Case "PASSED"
                                addMessage("Serial No. " & serialNb & "  -  PASS")
                                If wipStage.Contains("[") And wipStage.Contains("]") Then
                                    Dim rejectionFlowId As Long = mySig.GetRejectionFlowId(serialNb)
                                    Dim rejectCount = mySig.GetRejectionFlowRejectCount(rejectionFlowId)

                                    mySig.DoPassStageOutForRejectionFlow(rejectionFlowId, rejectCount)

                                    Dim nextIdForRejectionFlow = mySig.GetRejectionFlowId(serialNb)

                                    If nextIdForRejectionFlow = -1 Then
                                        Dim newStage = mySig.getStageForWoOpSlNumId(mySig.GetRejectionFlowWorkOrderOpSlNumIdForId(rejectionFlowId))
                                        mySig.UpdateWipStageToExitRejectionFlow(serialNb, newStage)

                                    ElseIf nextIdForRejectionFlow <> 0 Then
                                        Dim newStage = mySig.GetRejectionFlowStageForId(nextIdForRejectionFlow)
                                        mySig.UpdateWipStageForRejectionFlow(serialNb, newStage)

                                    End If

                                Else
                                    myAutoStageOut.updatePassFailForAutoAOI(serialNb, "P")
                                End If

                            Case "FAILED"
                                addMessage("Serial No. " & serialNb & "  -  FAIL")
                                Dim defectCodes As New List(Of String)
                                Dim componentLocation As New List(Of String)
                                Dim defectDetail As New List(Of String)
                                Dim failureText As String = ""

                                Dim compPrtNbList, compDescList, compPackageList As New List(Of String)

                                Dim productId = myAutoStageOut.GetProductIdForASerialNumber(serialNb)

                                'Dim defectDetails = CreateDefectsDetailsDataTable()

                                For i = 0 To defectsList.Count - 1
                                    Dim failTxtArr() As String = Split(defectsList(i), ";")

                                    Dim defectCode As String = Convert.ToString(failTxtArr(UBound(failTxtArr) - 1)).ToUpper

                                    defectCodes.Add(defectCode)

                                    componentLocation.Add(failTxtArr(0))

                                    Dim compPrtNb = String.Empty
                                    Dim compDesc = String.Empty
                                    Dim compPackage = String.Empty

                                    myAutoStageOut.getCompDetailsForACompLocationRef(productId, failTxtArr(0).Substring(0, failTxtArr(0).IndexOf("_")),
                                                                                     compPrtNb, compDesc, compPackage)

                                    compPrtNbList.Add(compPrtNb)
                                    compDescList.Add(compDesc)
                                    compPackageList.Add(compPackage)

                                    defectDetail.Add("")
                                    addMessage(defectCode & "; " & failTxtArr(0))

                                    Dim repairAction = String.Empty


                                    If defectCode = "COMPONENT MISSING" Then
                                        repairAction = "Place"
                                    ElseIf defectCode = "COMPONENT KNOCK OFF" Or defectCode = "WRONG COMPONENT" Or
                                         defectCode = "COMPONENT DAMAGE" Or defectCode = "BGA MISALIGN" Then
                                        repairAction = "Replace"
                                    Else
                                        repairAction = "Touch-Up"
                                    End If

                                    'defectDetails.Rows.Add(defectCode, failTxtArr(0), String.Empty,
                                    'compPrtNb, compDesc, compPackage, "SMT : Surface Mount Technology", repairAction)

                                Next

                                'If wipStage.Contains("[") And wipStage.Contains("]") Then

                                '    RejectionFlow(serialNb, aoiTopOrBot, wipStage, "F", defectDetails)
                                'Else
                                myAutoStageOut.updatePassFailForAutoAOI(serialNb, "F", defectCodes, componentLocation, defectDetail,
                                compPrtNbList, compDescList, compPackageList)
                                'End If
                        End Select
                    Else
                        addMessage("Serial No. " & serialNb & " not available in '" & aoiTopOrBot & "' WIP stage")
                        mySig.InsertWithoutAOITestingDone(serialNb)
                    End If
                    addMessage("-------------------------------------------------------------------------------------------------------------------------------------------------")
                    processedFilesDic.Add(rsltFileName, rsltFileName)
                End If

            End If
        Next

        Me.StatusLabel.Text = ""
        Application.DoEvents()
        Timer1.Enabled = True

    End Sub



    Private Sub addMessage(ByVal messageTxt As String)
        messageTxt = Format(Now, "dd-MM-yyyy hh:mm:ss tt") & "  -  " & messageTxt
        ListBox1.Items.Add(messageTxt)
        ListBox1.SelectedIndex = (ListBox1.Items.Count) - 1 'show the last info in the list
    End Sub

    Private Sub ListBox1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ListBox1.DrawItem
        Try
            e.DrawBackground()
            If ListBox1.Items(e.Index).ToString().EndsWith("PASS") Then
                e.Graphics.FillRectangle(Brushes.PaleGreen, e.Bounds)
            End If
            If ListBox1.Items(e.Index).ToString().EndsWith("FAIL") Then
                e.Graphics.FillRectangle(Brushes.Tomato, e.Bounds)
            End If
            If ListBox1.Items(e.Index).ToString().Contains("not available in") Then
                e.Graphics.FillRectangle(Brushes.LightGray, e.Bounds)
            End If
            e.Graphics.DrawString(ListBox1.Items(e.Index).ToString(), e.Font, Brushes.Black, New System.Drawing.PointF(e.Bounds.X, e.Bounds.Y))
            e.DrawFocusRectangle()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnSelectRsltFolder_Click(sender As Object, e As EventArgs) Handles btnSelectRsltFolder.Click
        If FolderBrowserDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtResultFilesPath.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub

    ' Extracts the line number (digits, no leading zeros) so "LINE 03", "Line-3", "3" all compare equal.
    Private Function NormalizeSmtLine(ByVal value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""
        Dim digits As String = System.Text.RegularExpressions.Regex.Replace(value, "\D", "")
        Return digits.TrimStart("0"c)
    End Function

    ' Big red TopMost alert so the operator cannot miss a blocked board.
    Private Sub ShowBlockAlert(ByVal alertText As String)
        Using alertForm As New Form()
            alertForm.Text = "STAGE-OUT BLOCKED"
            alertForm.Size = New Size(820, 420)
            alertForm.StartPosition = FormStartPosition.CenterScreen
            alertForm.TopMost = True
            alertForm.FormBorderStyle = FormBorderStyle.FixedDialog
            alertForm.MinimizeBox = False
            alertForm.MaximizeBox = False
            alertForm.ControlBox = False
            alertForm.BackColor = Color.Red

            Dim lblTitle As New Label With {
                .Text = "STAGE-OUT BLOCKED",
                .Font = New Font("Segoe UI", 28, FontStyle.Bold),
                .ForeColor = Color.White,
                .BackColor = Color.Red,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Dock = DockStyle.Top,
                .Height = 80
            }

            Dim lblMsg As New Label With {
                .Text = alertText,
                .Font = New Font("Segoe UI", 14, FontStyle.Bold),
                .ForeColor = Color.White,
                .BackColor = Color.Red,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Dock = DockStyle.Fill
            }

            Dim btnAck As New Button With {
                .Text = "ACKNOWLEDGE",
                .Font = New Font("Segoe UI", 16, FontStyle.Bold),
                .BackColor = Color.White,
                .ForeColor = Color.Red,
                .Dock = DockStyle.Bottom,
                .Height = 60,
                .DialogResult = DialogResult.OK
            }

            alertForm.Controls.Add(lblMsg)
            alertForm.Controls.Add(lblTitle)
            alertForm.Controls.Add(btnAck)
            alertForm.AcceptButton = btnAck

            System.Media.SystemSounds.Hand.Play()
            alertForm.ShowDialog(Me)
        End Using
    End Sub

End Class