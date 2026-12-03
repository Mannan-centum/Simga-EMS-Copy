Imports ClosedXML.Excel

Public Class FormStageOutBulk

    Dim mysig As New SigmaDataHandler

    Dim SigmaDataHandler As New SigmaDataHandler
    Dim myAutoStageOut As New clsAutoStageOut("Debug", "ST : System Assembly")
    Private Sub FormStageOutBulk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
        myAutoStageOut.openConnection()

        Dim stages As List(Of String) = mysig.Bulkstageoutstages()

        For Each stage As String In stages
            ComboBoxStageName.Items.Add(stage)
        Next

    End Sub

    Private Sub ButtonBrowse_Click(sender As Object, e As EventArgs) Handles ButtonBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            TextBoxFilePath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub ButtonStageOut_Click(sender As Object, e As EventArgs) Handles ButtonStageOut.Click
        If TextBoxFilePath.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If
        Dim dt As DataTable = SigmaDataHandler.GetAuthorisedProjectsAndStagesForBulkStageOut(currentUserName, ComboBoxStageName.Text)
        If dt.Rows.Count = 0 Then
            MsgBox($"You are not authorised to perform operation {ComboBoxStageName.Text}", MsgBoxStyle.Information)
            Return
        End If
        Dim SnbData As New List(Of String)

        Dim serialNumber = String.Empty
        Try
            Cursor = Cursors.WaitCursor
            SigmaDataHandler.OpenConnection()

            Using xLRows = New XLWorkbook(TextBoxFilePath.Text).Worksheet(1).Rows()

                For Each xLRow In xLRows
                    serialNumber = Convert.ToString(xLRow.Cell(1).Value)
                    If serialNumber <> "" Then

                        SnbData.Clear()
                        SnbData = mysig.getSNbdata(serialNumber)

                        Dim wipStage As String = myAutoStageOut.getWipStage(serialNumber)
                        Dim BlockedSerialNb As DataTable
                        BlockedSerialNb = mysig.BlockedSerialNbWIP(serialNumber, wipStage)
                        If BlockedSerialNb.Rows.Count > 0 Then
                            MsgBox("The Serial Number " & serialNumber & "is blocked.Please contact Quality team.")
                            Continue For
                        End If

                        If SnbData(5).ToUpper.Contains("LAM") And ComboBoxStageName.Text.Contains("FINAL VISUAL INSPECTION") Then
                            If SnbData(3) = mysig.GetFirstProductionWorkOrderNumber(SnbData(1)) Then
                                If mysig.getProgramSpecifics("FrmStageOut", "BlockProjectinStage", SnbData(1), "none") = False Then
                                    addMessage("1st HVM boards need to be offered to the customer for Source Inspection")
                                    Continue For
                                End If
                            End If
                        End If

                        If wipStage = ComboBoxStageName.Text Then
                            If Not serialNumber.IsNullOrWhiteSpace() Then
                                addMessage("Serial No. " & serialNumber & "  -  PASS")
                                myAutoStageOut.updatePassFail(serialNumber, "P")
                            End If
                        Else
                            addMessage("Serial No. " & serialNumber & " not available in '" & ComboBoxStageName.Text & "' WIP stage")
                        End If

                    End If
                Next
                addMessage("-------------------------------------------------------------------------------------------------------------------------------------------------")
            End Using

        Catch ex As Exception
            MsgBox($"SL No{serialNumber}{vbLf}{ex.Message}")
        Finally
            SigmaDataHandler.CloseConnection()
            TextBoxFilePath.Clear()
            Cursor = Cursors.Default
            MsgBox("Done")
        End Try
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


End Class