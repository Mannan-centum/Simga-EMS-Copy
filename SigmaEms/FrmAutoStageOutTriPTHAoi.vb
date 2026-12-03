Public Class FrmAutoStageOutTriPTHAoi
    Dim processedFilesDic As New Dictionary(Of String, String)
    Dim myAutoStageOut As New clsAutoStageOut("Rework", "SMT : Surface Mount Technology")
    Dim mySig As New SigmaDataHandler
    Private Sub FrmAutoStageOutTriPTHAoi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
        processedFilesDic.Clear()
        myAutoStageOut.openConnection()
        Timer1.Interval = 10000 'Check for new files once every 10 seconds
        Timer1.Enabled = True
        addMessage("Auto stage-out will be done only for the products tested in the last 5 minutes")
        addMessage("and for the serial numbers which are in 'AOI PTH-TOP' or 'AOI PTH-BOTTOM' WIP stage")
        addMessage("-------------------------------------------------------------------------------------------------------------------------------------------------")
    End Sub

    Private Sub FrmAutoStageOutTriPTHAoi_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        myAutoStageOut.closeConnection()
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
                Dim projectname As String = myAutoStageOut.GetProjectName(serialNb)

                If projectname Is Nothing Or projectname = "" Then
                    Continue For
                End If

                If myAutoStageOut.GetProjectName(serialNb).Contains("Rafael") Then
                    If Not currentUserDbRoles.Contains("Sig_TRIAOIRafael") Then
                        MsgBox("You are not authorized to perform Rafael Project")
                        Exit Sub
                    End If
                End If
                Dim rsltFileName As String = myFile.Name
                Dim aoiTopOrBot As String = ""
                If Strings.UCase(txtList(0)).Contains("TOP") Then aoiTopOrBot = "AOI PTH-TOP"
                If Strings.UCase(txtList(0)).Contains("BOT") Then aoiTopOrBot = "AOI PTH-BOTTOM"

                If aoiTopOrBot = "" Then
                    addMessage("Skipped - could not determine AOI TOP/BOTTOM from first line of file: " & rsltFileName)
                    processedFilesDic.Add(rsltFileName, rsltFileName)
                    Continue For
                End If

                If myAutoStageOut.IsAoiBlockedForThisRafaelPartNumber(myAutoStageOut.getProductCodeForASerialNb(serialNb), aoiTopOrBot.Substring(4, 3)) Then
                    MsgBox(String.Format("Stage out blocked for this serial number {0} beacuse passive component body mark not teached", serialNb))
                    Timer1.Enabled = True
                    Return
                End If

                If Not processedFilesDic.ContainsKey(rsltFileName) Then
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
                            If defectsArr.Length >= 5 And (Not txtList(i).EndsWith("0")) And (Not UCase(txtList(i)).EndsWith("IN")) Then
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

End Class
