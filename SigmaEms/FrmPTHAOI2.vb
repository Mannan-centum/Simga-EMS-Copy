Public Class FrmPTHAOI2
    Dim processedFilesDic As New Dictionary(Of String, String)
    Dim myAutoStageOut As New clsAutoStageOut("Rework", "SMT : Surface Mount Technology")
    Dim mySig As New SigmaDataHandler

    Private Sub FrmPTHAOI2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
        processedFilesDic.Clear()
        myAutoStageOut.openConnection()
        Timer1.Interval = 10000 'Check for new files once every 10 seconds
        Timer1.Enabled = True
        addMessage("Auto stage-out will be done only for the products tested in the last 5 minutes")
        addMessage("and for the serial numbers which are in 'AOI PTH-TOP' or 'AOI PTH-BOTTOM' WIP stage")
        addMessage("-------------------------------------------------------------------------------------------------------------------------------------------------")
    End Sub

    Private Sub addMessage(ByVal messageTxt As String)
        messageTxt = Format(Now, "dd-MM-yyyy hh:mm:ss tt") & "  -  " & messageTxt
        ListBox1.Items.Add(messageTxt)
        ListBox1.SelectedIndex = (ListBox1.Items.Count) - 1 'show the last info in the list
    End Sub

    Private Sub FrmPTHAOI2_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        myAutoStageOut.closeConnection()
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
        Dim fileInfoArray As IO.FileInfo() = myDir.GetFiles("*.yaml")
        Dim myFile As IO.FileInfo

        Dim span As TimeSpan
        For Each myFile In fileInfoArray
            span = Now().Subtract(myFile.LastWriteTime)
            If (((span.Days * 24) + (span.Hours)) * 60) + span.Minutes < 5 Then 'auto stage out only the files which are created in the last 5 minutes

                Dim txtList As New List(Of String)

                Dim lines() As String = System.IO.File.ReadAllLines(myFile.FullName)

                Dim SNResult As String = ""
                Dim pcbName As String = ""
                Dim serialNb As String = ""

                For Each line As String In lines
                    Dim trimmedLine As String = line.Trim()
                    If trimmedLine.StartsWith("PCBName:") Then pcbName = trimmedLine.Substring(8).Trim()
                    If trimmedLine.StartsWith("SN:") Then serialNb = Strings.UCase(trimmedLine.Substring(3).Trim())
                    If trimmedLine.StartsWith("LastResult:") Then SNResult = trimmedLine.Replace("LastResult:", "").Trim()
                    If trimmedLine.StartsWith("Details:") Then Exit For
                Next

                Dim ToporBot As String = ""
                If pcbName.ToUpper().Contains("TOP") Then ToporBot = "TOP"
                If pcbName.ToUpper().Contains("BOT") Then ToporBot = "BOT"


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

                Dim aoiTopOrBot As String = ""
                Dim rsltFileName As String = myFile.Name
                If Strings.UCase(ToporBot).Contains("TOP") Then aoiTopOrBot = "AOI PTH-TOP"
                If Strings.UCase(ToporBot).Contains("BOT") Then aoiTopOrBot = "AOI PTH-BOTTOM"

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

                        If SNResult.ToUpper().Contains("PASS") Then testResult = "PASSED"

                        Dim alertMessage = myAutoStageOut.getCTQ(serialNb:=serialNb, AOI:=aoiTopOrBot)
                        If alertMessage <> "" Then
                            MessageBox.Show("CTQ:   " & alertMessage)
                        End If
                        If SNResult.ToUpper().Contains("FAIL") Then testResult = "FAILED"

                        'For i = 0 To txtList.Count - 1
                        '    Dim defectsArr() As String = Split(txtList(i), ";")
                        '    If defectsArr.Length >= 5 And (Not txtList(i).EndsWith("0")) And (Not UCase(txtList(i)).EndsWith("IN")) Then
                        '        defectsList.Add(txtList(i))
                        '    End If
                        'Next

                        'If (testResult = "PASSED") And (defectsList.Count > 0) Then
                        '    testResult = "FAILED"
                        'End If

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

                                Dim defectList As New List(Of String) From {
                                                            "OK",
                                                            "MISSING",
                                                            "DAMAGE",
                                                            "WRONG COMPONENT",
                                                            "MIS ALIGNMENT",
                                                            "X OFFSET",
                                                            "Y OFFSET",
                                                            "UPSIDE DOWN",
                                                            "THUMPSTONE",
                                                            "OCV/OCR",
                                                            "FOREIGN MATERIAL",
                                                            "LEAD SHIFT",
                                                            "LEAD BEND",
                                                            "LEAD MISSING",
                                                            "BRIDGING",
                                                            "LESS SOLDER",
                                                            "NO SOLDER",
                                                            "EXCESS SOLDER",
                                                            "BLOW HOLE",
                                                            "PIN BEND",
                                                            "PIN MISSING",
                                                            "REVERSE POLARITY",
                                                            "OTHERS"
                                                        }

                                Dim details As List(Of DetailEntry) = ParseYaml(myFile.FullName)

                                Dim totalRows As Integer = details.Count
                                Dim ngRows As Integer = 0
                                Dim ngCpnBuilder As New System.Text.StringBuilder()
                                Dim defectTypes As New Dictionary(Of String, Integer)

                                For Each entry As DetailEntry In details
                                    Console.WriteLine("CPName      = " & entry.CPName)
                                    Console.WriteLine("ModelName   = " & entry.ModelName)
                                    Console.WriteLine("SrcNGNumber = " & entry.SrcNGNumber)
                                    Console.WriteLine("SrcNGName   = " & entry.SrcNGName)
                                    Console.WriteLine("SrcResult   = " & entry.SrcResult)
                                    Console.WriteLine("NGNumber    = " & entry.NGNumber)
                                    Console.WriteLine("NGName      = " & entry.NGName)
                                    Console.WriteLine("Result      = " & entry.Result)
                                    Console.WriteLine("====================================")

                                    If entry.Result.ToUpper() <> "OK" Then
                                        Dim defectCode As String = Convert.ToString(entry.SrcNGName).ToUpper
                                        defectCodes.Add(defectCode)
                                        componentLocation.Add(entry.CPName)
                                        Dim compPrtNb = String.Empty
                                        Dim compDesc = String.Empty
                                        Dim compPackage = String.Empty

                                        myAutoStageOut.getCompDetailsForACompLocationRef(productId, entry.CPName, compPrtNb, compDesc, compPackage)
                                        compPrtNbList.Add(compPrtNb)
                                        compDescList.Add(compDesc)
                                        compPackageList.Add(compPackage)

                                        defectDetail.Add("")
                                        addMessage(defectCode & "; " & entry.CPName)

                                        Dim repairAction = String.Empty

                                        If defectCode.Contains("MISSING") Then
                                            repairAction = "Place"
                                        ElseIf defectCode = "COMPONENT KNOCK OFF" Or defectCode = "WRONG COMPONENT" Or
                                                     defectCode.Contains("DAMAGE") Or defectCode.Contains("MIS ALIGNMENT") Then
                                            repairAction = "Replace"
                                        Else
                                            repairAction = "Touch-Up"
                                        End If

                                    End If

                                Next
                                myAutoStageOut.updatePassFailForAutoAOI(serialNb, "F", defectCodes, componentLocation, defectDetail, compPrtNbList, compDescList, compPackageList)

                                'For i = 0 To defectsList.Count - 1
                                '    Dim failTxtArr() As String = Split(defectsList(i), ";")

                                '    Dim defectCode As String = Convert.ToString(failTxtArr(UBound(failTxtArr) - 1)).ToUpper

                                '    defectCodes.Add(defectCode)

                                '    componentLocation.Add(failTxtArr(0))

                                '    Dim compPrtNb = String.Empty
                                '    Dim compDesc = String.Empty
                                '    Dim compPackage = String.Empty

                                '    myAutoStageOut.getCompDetailsForACompLocationRef(productId, failTxtArr(0).Substring(0, failTxtArr(0).IndexOf("_")),
                                '                                                             compPrtNb, compDesc, compPackage)

                                '    compPrtNbList.Add(compPrtNb)
                                '    compDescList.Add(compDesc)
                                '    compPackageList.Add(compPackage)

                                '    defectDetail.Add("")
                                '    addMessage(defectCode & "; " & failTxtArr(0))

                                '    Dim repairAction = String.Empty


                                '    If defectCode = "COMPONENT MISSING" Then
                                '        repairAction = "Place"
                                '    ElseIf defectCode = "COMPONENT KNOCK OFF" Or defectCode = "WRONG COMPONENT" Or
                                '                 defectCode = "COMPONENT DAMAGE" Or defectCode = "BGA MISALIGN" Then
                                '        repairAction = "Replace"
                                '    Else
                                '        repairAction = "Touch-Up"
                                '    End If

                                '    'defectDetails.Rows.Add(defectCode, failTxtArr(0), String.Empty,
                                '    'compPrtNb, compDesc, compPackage, "SMT : Surface Mount Technology", repairAction

                                'Next

                                ''If wipStage.Contains("[") And wipStage.Contains("]") Then

                                ''    RejectionFlow(serialNb, aoiTopOrBot, wipStage, "F", defectDetails)
                                ''Else
                                'myAutoStageOut.updatePassFailForAutoAOI(serialNb, "F", defectCodes, componentLocation, defectDetail,
                                'compPrtNbList, compDescList, compPackageList)
                                ''End If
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


    Public Class DetailEntry
        Public Property CPName As String = ""
        Public Property ModelName As String = ""
        Public Property SrcNGNumber As String = ""
        Public Property SrcNGName As String = ""
        Public Property SrcResult As String = ""
        Public Property NGNumber As String = ""
        Public Property NGName As String = ""
        Public Property Result As String = ""
    End Class



    Public Function ParseYaml(filePath As String) As List(Of DetailEntry)

        Dim list As New List(Of DetailEntry)
        Dim lines As String() = System.IO.File.ReadAllLines(filePath)

        Dim inDetails As Boolean = False
        Dim current As DetailEntry = Nothing

        For Each rawLine As String In lines

            Dim line As String = rawLine.TrimEnd()
            Dim trimmed As String = line.Trim()

            ' Skip empty lines
            If trimmed.Length = 0 Then Continue For

            ' Detect start of Details section
            If trimmed.StartsWith("Details:") Then
                inDetails = True
                Continue For
            End If

            If Not inDetails Then Continue For

            ' A new record starts with a "-" line
            If trimmed = "-" Then
                If current IsNot Nothing Then list.Add(current)
                current = New DetailEntry()
                Continue For
            End If

            ' Parse "key: value" pair
            Dim colonIdx As Integer = trimmed.IndexOf(":"c)
            If colonIdx <= 0 Then Continue For

            Dim key As String = trimmed.Substring(0, colonIdx).Trim()
            Dim value As String = trimmed.Substring(colonIdx + 1).Trim()

            If current Is Nothing Then current = New DetailEntry()

            Select Case key
                Case "CPName" : current.CPName = value
                Case "ModelName" : current.ModelName = value
                Case "SrcNGNumber" : current.SrcNGNumber = value
                Case "SrcNGName" : current.SrcNGName = value
                Case "SrcResult" : current.SrcResult = value
                Case "NGNumber" : current.NGNumber = value
                Case "NGName" : current.NGName = value
                Case "Result" : current.Result = value
            End Select

        Next

        ' Don't forget to add the last record
        If current IsNot Nothing AndAlso Not String.IsNullOrEmpty(current.CPName) Then
            list.Add(current)
        End If

        Return list
    End Function




End Class