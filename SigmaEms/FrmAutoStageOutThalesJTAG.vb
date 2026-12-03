Public Class FrmAutoStageOutThalesJTAG

    Dim processedFilesDic As New Dictionary(Of String, String)
    Dim myAutoStageOut As New clsAutoStageOut("Debug", "ST : System Assembly")

    Private Sub FrmAutoStageOutThalesJTAG_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        myAutoStageOut.closeConnection()
    End Sub

    Private Sub FrmAutoStageOutThalesJTAG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
        processedFilesDic.Clear()
        myAutoStageOut.openConnection()
        Timer1.Interval = 10000 'Check for new files once every 10 seconds
        Timer1.Enabled = True
        addMessage("Auto stage-out will be done only for the products tested in the last 24 hours")
        addMessage("and for the serial numbers which are in 'JTAG' WIP stage")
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
        Dim fileInfoArray As IO.FileInfo() = myDir.GetFiles("*.pvt")
        Dim myFile As IO.FileInfo

        Dim span As TimeSpan
        For Each myFile In fileInfoArray
            span = Now().Subtract(myFile.LastWriteTime)
            If ((span.Days * 24) + (span.Hours)) < 24 Then 'auto stage out only the files which are modified in the last 24 hours

                Dim rsltFileName As String = myFile.Name
                rsltFileName = Strings.Left(rsltFileName, rsltFileName.Length - 4) 'remove the file extension
                Dim fileDetailsArr() As String = Split(rsltFileName, "_")
                Dim serialNb As String = fileDetailsArr(3).ToUpper

                If Not processedFilesDic.ContainsKey(rsltFileName) Then
                    Dim wipStage As String = myAutoStageOut.getWipStage(serialNb)
                    addMessage("Test Result File: " & myFile.FullName)
                    addMessage("Serial No. " & serialNb & "  |  WIP Stage: " & wipStage)

                    If wipStage = "JTAG" Then
                        Dim txtFilePath = myFile.FullName
                        Dim txtList As New List(Of String)
                        txtList.Clear()

                        'FileStream used instead of StreamReader to enable opening the result file while the file is being written by the tester software
                        Dim fs As New System.IO.FileStream(txtFilePath, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite)
                        Dim sr As New System.IO.StreamReader(fs)
                        Do While sr.Peek <> -1 ' Is -1 when no data exists on the next line of the CSV file
                            txtList.Add(sr.ReadLine)
                        Loop
                        sr.Close()
                        fs.Close()

                        Dim failedTests As New List(Of String)
                        Dim testResult As String = ""
                        failedTests.Clear()
                        For i = 0 To txtList.Count - 1
                            If txtList(i).Contains("Test result") And txtList(i).Contains("PASS") Then testResult = "PASSED"
                            If txtList(i).Contains("Test result") And txtList(i).Contains("*****FAIL*****") Then testResult = "FAILED"
                            If txtList(i).Contains("[ *****FAIL***** ]") Then
                                failedTests.Add(Strings.Trim(Strings.Left(txtList(i), InStr(txtList(i), "_", CompareMethod.Text) - 1)))
                            End If
                        Next

                        Select Case testResult
                            Case "PASSED"
                                addMessage("Serial No. " & serialNb & "  -  PASS")
                                myAutoStageOut.updatePassFail(serialNb, "P")
                            Case "ABORTED"
                                addMessage("Serial No. " & serialNb & "  -  ABORTED")
                            Case "FAILED"
                                Dim failureText As String = ""
                                For i = 0 To failedTests.Count - 1
                                    failureText = failureText & failedTests(i) & "; "
                                Next
                                Dim defectCode As New List(Of String)
                                Dim componentLocation As New List(Of String)
                                Dim defectDetail As New List(Of String)
                                defectCode.Add("THALES JTAG TEST FAILURE")
                                componentLocation.Add("")
                                defectDetail.Add(failureText)
                                myAutoStageOut.updatePassFail(serialNb, "F", defectCode, componentLocation, defectDetail)

                                addMessage("Serial No. " & serialNb & "  -  FAIL")
                                addMessage(defectCode(0))
                                addMessage(defectDetail(0))
                        End Select

                    Else
                        addMessage("Serial No. " & serialNb & " not available in 'JTAG' WIP stage")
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
            If ListBox1.Items(e.Index).ToString().EndsWith("ABORTED") Then
                e.Graphics.FillRectangle(Brushes.Yellow, e.Bounds)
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