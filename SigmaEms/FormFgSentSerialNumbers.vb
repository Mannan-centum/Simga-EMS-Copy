Public Class FormFgSentSerialNumbers
    Dim SigmaDataHandler As New SigmaDataHandler
    Private Sub TextBoxSerialNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxSerialNumber.KeyDown
        BackColor = DefaultBackColor
        LabelLastScannedSerialNumber.Text = "Last Scanned Serial Number :"

        If e.KeyCode = Keys.Enter Then
            If TextBoxSerialNumber.Text.Trim.Length = 0 Then
                PrintMessageAndClearData(String.Empty)
                Return
            End If

            If Not RadioButtonCentumSerialNumber.Checked And Not RadioButtonCustomerSerialNumber.Checked And Not RadioButtonBoxID.Checked Then
                PrintMessageAndClearData("Please Select Serial Number Type")
                Return
            End If

            TextBoxSerialNumber.Text = extractSerialNb(TextBoxSerialNumber.Text)

            If RadioButtonCustomerSerialNumber.Checked Then
                Dim centumSerialNumber = SigmaDataHandler.GetCentumSerialNumberForCustomerSerialNumber(TextBoxSerialNumber.Text)
                If centumSerialNumber = String.Empty Then
                    BackColor = Color.Yellow
                    addMessage("Centum serial number not found for Customer serial number " & TextBoxSerialNumber.Text & " in Sigma")
                    PrintMessageAndClearData(String.Format("Centum serial number not found for Customer serial number {0} in Sigma", TextBoxSerialNumber.Text))
                    Return
                End If
                TextBoxSerialNumber.Text = centumSerialNumber
            End If

            If RadioButtonBoxID.Checked Then
                Dim slnblist As List(Of String) = SigmaDataHandler.getSlnosforBoxId(TextBoxSerialNumber.Text)
                If slnblist.Count = 0 Then
                    BackColor = Color.Yellow
                    addMessage("No serial number found for Box ID " & TextBoxSerialNumber.Text & " in Sigma")
                    PrintMessageAndClearData(String.Format("No serial number found for Box ID {0} in Sigma", TextBoxSerialNumber.Text))
                    Return
                End If
                For Each slnb As String In slnblist
                    Dim serialToCheck As String = SigmaDataHandler.getParentSerialNumberForSubAssemblySerialNumber(slnb)

                    ' Despatch check
                    Dim despatchnoteNumber = SigmaDataHandler.getDespatchNb(serialToCheck)
                    If despatchnoteNumber > 0 Then
                        BackColor = Color.Red
                        SigmaDataHandler.InsertFgBlockedSerialNumbers(serialToCheck)
                        addMessage("Serial number " & serialToCheck & " is already scanned in despatch number " & despatchnoteNumber & ". Please hold this serial number and contact Quality")
                        PrintMessageAndClearData(String.Format("Serial number {0} is already scanned in despatch number {1}{2}Please hold this serial number and contact Quality", serialToCheck, despatchnoteNumber, vbLf))
                        Continue For
                    End If

                    ' WIP stage check
                    Dim in1wipStage = SigmaDataHandler.getWipStageForASerialNb(serialToCheck)
                    If String.IsNullOrWhiteSpace(in1wipStage) Then
                        BackColor = Color.Yellow
                        addMessage("Serial number " & serialToCheck & " data not available in Sigma")
                        PrintMessageAndClearData(String.Format("Serial number {0} data not available in Sigma", serialToCheck))
                        Continue For
                    End If
                    If Not (in1wipStage = "Closed" Or in1wipStage.Contains("PACK") Or in1wipStage = "DOCK AUDIT") Then
                        BackColor = Color.Yellow
                        addMessage("Serial number " & serialToCheck & " is pending in " & in1wipStage & " stage")
                        PrintMessageAndClearData(String.Format("Serial number {0} is pending in {1} stage", serialToCheck, in1wipStage))
                        Continue For
                    End If

                    ' Already sent to FG check
                    If SigmaDataHandler.IsSerialNumberSentToFg(serialToCheck) Then
                        Dim SentSerialDate As String = ""
                        SigmaDataHandler.GetSentSerialNumberDateTime(serialToCheck, SentSerialDate)
                        BackColor = Color.Red
                        SigmaDataHandler.InsertFgBlockedSerialNumbers(serialToCheck)
                        addMessage("Serial number " & serialToCheck & " already sent to FG. Please hold this serial number and contact Quality")
                        PrintMessageAndClearData(String.Format("Serial number {0} already sent to FG.{1}Please hold this serial number and contact Quality", serialToCheck, vbLf))
                        Continue For
                    End If

                    ' Passed all checks, insert as sent
                    SigmaDataHandler.InsertFgSentSerialNumbers(serialToCheck)
                    BackColor = Color.Green
                    addMessage("Serial number " & serialToCheck & " for Box ID " & TextBoxSerialNumber.Text & " is OK. Serial number moved to FG")
                Next
                PrintMessageAndClearData(String.Empty)
            End If

            Dim rmaSerialNumber = SigmaDataHandler.GetInternalSerialNumberForRMASerialNumber(TextBoxSerialNumber.Text)
            If Not rmaSerialNumber.IsNullOrWhiteSpace() Then
                TextBoxSerialNumber.Text = rmaSerialNumber
            End If

            Dim despatchNumber = SigmaDataHandler.getDespatchNb(TextBoxSerialNumber.Text)
            If despatchNumber > 0 Then
                BackColor = Color.Red
                SigmaDataHandler.InsertFgBlockedSerialNumbers(TextBoxSerialNumber.Text)
                'Threading.Thread.Sleep(2000)
                addMessage("Serial number " & TextBoxSerialNumber.Text & " is already scanned in despatch number" & despatchNumber & "Please hold this serial number and contact Quality")
                PrintMessageAndClearData(String.Format("Serial number {0} is already scanned in despatch number {1}{2}Please hold this serial number and contact Quality", TextBoxSerialNumber.Text, despatchNumber, vbLf))
                Return
            End If

            Dim wipStage = String.Empty
            wipStage = SigmaDataHandler.getWipStageForASerialNb(TextBoxSerialNumber.Text)
            If wipStage = String.Empty Then
                BackColor = Color.Yellow
                addMessage("Serial number " & TextBoxSerialNumber.Text & " data not available in Sigma")
                PrintMessageAndClearData(String.Format("Serial number {0} data not available in Sigma", TextBoxSerialNumber.Text))
                Return
            End If

            If Not (wipStage = "Closed" Or wipStage.Contains("PACK") Or wipStage = "DOCK AUDIT") Then
                BackColor = Color.Yellow
                addMessage("Serial number " & TextBoxSerialNumber.Text & " is pending in" & wipStage & "stage")
                PrintMessageAndClearData(String.Format("Serial number {0} is pending in {1} stage", TextBoxSerialNumber.Text, wipStage))
                Return
            End If

            If SigmaDataHandler.IsSerialNumberSentToFg(TextBoxSerialNumber.Text) Then
                Dim SentSerialDate As String = ""
                SigmaDataHandler.GetSentSerialNumberDateTime(TextBoxSerialNumber.Text, SentSerialDate)
                ' Dim Odate As DateTime = Convert.ToDateTime(SentSerialDate)
                ' If Now.Subtract(Odate).TotalMinutes > 10 Then
                BackColor = Color.Red
                    SigmaDataHandler.InsertFgBlockedSerialNumbers(TextBoxSerialNumber.Text)
                    'Threading.Thread.Sleep(2000)
                    addMessage("Serial number " & TextBoxSerialNumber.Text & " already sent to FG. Please hold this serial number and contact Quality")
                    PrintMessageAndClearData(String.Format("Serial number {0} already sent to FG.{1}Please hold this serial number and contact Quality", TextBoxSerialNumber.Text, vbLf))
                    Return
                'End If
            End If


            'If SigmaDataHandler.InsertFgSentSerialNumbers(TextBoxSerialNumber.Text) Then
            SigmaDataHandler.InsertFgSentSerialNumbers(TextBoxSerialNumber.Text)
            BackColor = Color.Green
            addMessage("Serial number " & TextBoxSerialNumber.Text & " is OK. Serial number moved to FG")
            LabelLastScannedSerialNumber.Text = String.Format("{0} {1}", LabelLastScannedSerialNumber.Text, TextBoxSerialNumber.Text)
            PrintMessageAndClearData(String.Empty)

            'PrintMessageAndClearData(String.Format("Serial number {0} move to FG", TextBoxSerialNumber.Text))
            'Else
            '    PrintMessageAndClearData(String.Format("Serial number {0} sent to FG", TextBoxSerialNumber.Text))
            'End If
            ''addMessage("-------------------------------------------------------------------------------------------------------------------------------------------------")

        End If
    End Sub


    Private Sub PrintMessageAndClearData(message As String)
        If Not message = String.Empty Then
            MsgBox(message)
        End If
        TextBoxSerialNumber.Clear()
        TextBoxSerialNumber.Focus()
    End Sub

    Private Sub FormFgSentSerialNumbers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'If Not Environment.MachineName.ToLower() = "shopfloorfinalg" Then
        '    Application.Exit()
        'End If
        SigmaDataHandler.OpenConnection()
        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
    End Sub

    Private Sub FormFgSentSerialNumbers_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        SigmaDataHandler.CloseConnection()
    End Sub

    Private Function extractSerialNb(ByVal barCodeStr As String) As String
        'Some products have additional information in serial number bar code, which needs to be trimmed - 2.0.0.55 - 09/05/2017
        extractSerialNb = barCodeStr
        If barCodeStr.StartsWith("933BSE") Then
            If barCodeStr.Length = 30 Then
                If barCodeStr.EndsWith("AC") Or barCodeStr.EndsWith("AD") Or barCodeStr.EndsWith("H2") Then '11/08/2017
                    extractSerialNb = barCodeStr.Substring(16, 10) '933BSE008516R191SY1730096592AD
                Else
                    extractSerialNb = barCodeStr.Substring(16, 11) '933BSE030220R191SY17130975992L
                End If
            Else
                extractSerialNb = barCodeStr.Substring(16, 10) '933BSE038415R191SY1716335392D
            End If
        End If
        If barCodeStr.Contains("2REA") Then
            Dim pos As Integer = InStr(barCodeStr, "2REA")
            extractSerialNb = barCodeStr.Substring(0, pos - 1)
        End If
    End Function

    Private Sub ListBox1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ListBox1.DrawItem
        Try
            e.DrawBackground()
            If ListBox1.Items(e.Index).ToString().EndsWith("FG") Then
                e.Graphics.FillRectangle(Brushes.PaleGreen, e.Bounds)
            End If
            If ListBox1.Items(e.Index).ToString().EndsWith("despatch") Or ListBox1.Items(e.Index).ToString().EndsWith("Quality") Then
                e.Graphics.FillRectangle(Brushes.Tomato, e.Bounds)
            End If
            If ListBox1.Items(e.Index).ToString().Contains("not available in") Then
                e.Graphics.FillRectangle(Brushes.LightGray, e.Bounds)
            End If
            If ListBox1.Items(e.Index).ToString().Contains("Customer") Or ListBox1.Items(e.Index).ToString().Contains("not available") Or ListBox1.Items(e.Index).ToString().EndsWith("stage") Then
                e.Graphics.FillRectangle(Brushes.Yellow, e.Bounds)
            End If
            e.Graphics.DrawString(ListBox1.Items(e.Index).ToString(), e.Font, Brushes.Black, New System.Drawing.PointF(e.Bounds.X, e.Bounds.Y))
            e.DrawFocusRectangle()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub addMessage(ByVal messageTxt As String)
        messageTxt = Format(Now, "dd-MM-yyyy hh:mm:ss tt") & "  -  " & messageTxt
        ListBox1.Items.Add(messageTxt)
        ListBox1.SelectedIndex = (ListBox1.Items.Count) - 1 'show the last info in the list

    End Sub
End Class