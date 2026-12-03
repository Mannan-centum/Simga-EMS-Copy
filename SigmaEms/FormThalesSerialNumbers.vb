Public Class FormThalesSerialNumbers
    Dim ln As New baanLiveDbHandler_New
    Dim mysig As New SigmaDataHandler
    Dim serialNumberBuddy As New FrmWorkOrder
    Private Sub ThalesSerialNumbers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPlanning.ThalesSerialNumberMaster1' table. You can move, or remove it, as needed.
        Me.ThalesSerialNumberMaster1TableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumberMaster1)
        'TODO: This line of code loads data into the 'DataSetPlanning.ThalesSerialNumberMaster' table. You can move, or remove it, as needed.
        Me.ThalesSerialNumberMasterTableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumberMaster)

        'TODO: This line of code loads data into the 'DataSetPlanning.ThalesSerialNumbersMain' table. You can move, or remove it, as needed.
        Me.ThalesSerialNumbersMainTableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumbersMain)
        ln.OpenConnection()
        mysig.OpenConnection()
        If currentUserDbRoles.Contains("Sig_WorkOrder") Then
            BtnAddToQueue.Visible = True
        Else
            BtnAddToQueue.Visible = False
        End If
        If currentUserDbRoles.Contains("Sig_LabelPrint") Then
            btnAppendSerialNumbers.Visible = True
        Else
            btnAppendSerialNumbers.Visible = False
        End If
        If Not mysig.getProgramSpecifics("FormThalesSerialNumbers", "ThalesSerialNumbers_Load", currentUserName, "none") Then

            TabControl1.TabPages.RemoveAt(1)
        End If
    End Sub

    Private Sub WorkOrderNumberTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles WorkOrderNumberTextBox.KeyDown
        If e.KeyCode = Keys.Enter Then
            If WorkOrderNumberTextBox.Text.Contains("-") Then
                MsgBox("Invalid Work Order Number")
                Exit Sub
            End If
            Dim wodata = ln.GetWOdetails(WorkOrderNumberTextBox.Text)
            ProductCodeTextBox.Text = wodata.Split("!")(0)
            Quantity.Text = wodata.Split("!")(1)
            OrderByTextBox.Text = currentUserName & "(" & Now & ")"
        End If
    End Sub

    Private Sub ThalesSerialNumbersMainAdvancedDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ThalesSerialNumbersMainAdvancedDataGridView.CellEnter
        'TODO: This line of code loads data into the 'DataSetPlanning.ThalesSerialNumbers' table. You can move, or remove it, as needed.
        Dim row As DataGridViewRow
        row = ThalesSerialNumbersMainAdvancedDataGridView.CurrentRow
        Me.ThalesSerialNumbersTableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumbers, row.Cells("TOrderID").Value)
        btnAppendSerialNumbers.Text = "Generate Serial Numbers for " & row.Cells("WorkOrderNumber").Value
        If row.Cells("IsGenerated").Value Then
            btnAppendSerialNumbers.Enabled = False
        Else
            btnAppendSerialNumbers.Enabled = True
        End If
    End Sub

    Private Sub BtnAddToQueue_Click(sender As Object, e As EventArgs) Handles BtnAddToQueue.Click
        If WorkOrderNumberTextBox.Text.Contains("-") Then
            MsgBox("Invalid Work Order Number")
            Exit Sub
        End If
        If ProductCodeTextBox.Text = "" Then
            MsgBox("Enter Work Order Number And Press Enter To Fetch Data From LN")
            Exit Sub
        End If
        If (mysig.ThalesWorkOrderPartsSum(WorkOrderNumberTextBox.Text) > ln.GetWOdetails(WorkOrderNumberTextBox.Text).Split("!")(1)) Or ((mysig.ThalesWorkOrderPartsSum(WorkOrderNumberTextBox.Text) + Quantity.Value) > ln.GetWOdetails(WorkOrderNumberTextBox.Text).Split("!")(1)) Then
            MsgBox("Quantity Entered Is Incorrect it should be " & (ln.GetWOdetails(WorkOrderNumberTextBox.Text).Split("!")(1) - mysig.ThalesWorkOrderPartsSum(WorkOrderNumberTextBox.Text)) & " or  " & (ln.GetWOdetails(WorkOrderNumberTextBox.Text).Split("!")(1) - mysig.ThalesWorkOrderPartsSum(WorkOrderNumberTextBox.Text)))
            Exit Sub
        End If
        If Not mysig.IsThalesSerialNumberPendingforGeneration(WorkOrderNumberTextBox.Text) Then
            mysig.AppendThalesSerialNumberMain(WorkOrderNumberTextBox.Text, ProductCodeTextBox.Text, Quantity.Text, OrderByTextBox.Text, txtParentWo.Text)
            Me.ThalesSerialNumbersMainTableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumbersMain)
        Else
            MsgBox("There is One Or more Items Pending For Serial Number Generation Of Same Work Order")
        End If

    End Sub

    Private Sub AppendSerialNumbers()
        Dim row As DataGridViewRow
        row = ThalesSerialNumbersMainAdvancedDataGridView.CurrentRow
        Dim thalesserialnumberdata As New DataTable
        Dim serialNbPattern As String
        Dim thalesothers As Boolean = False
        Dim doNotResetSlNb As Boolean = False
        If row.Cells("ProductCode").Value.ToString.StartsWith("T19") Or row.Cells("ProductCode").Value.ToString.StartsWith("T11") Then
            serialNbPattern = "%H%$YYWW$!NNNN!"
        Else
            thalesserialnumberdata = mysig.GetThalesSerialNumberData(row.Cells("ProductCode").Value, cmbFG.Text)
            If thalesserialnumberdata.Rows.Count = 0 Then
                MsgBox("no data found for this product")
                Exit Sub
            End If
            serialNbPattern = thalesserialnumberdata.Rows(0).Item("SlNbPattern")
            thalesothers = True
            doNotResetSlNb = True
        End If


        Dim masterFormatList As List(Of String) = serialNumberBuddy.getStrGroups(serialNbPattern)
        Dim lastFormattedSerialNb As String = ""
        If row.Cells("ProductCode").Value.StartsWith("T19") Or row.Cells("ProductCode").Value.StartsWith("T11") Then
            lastFormattedSerialNb = mysig.getLastFormattedSerialNbForThalesProducts(row.Cells("ProductCode").Value)
        End If
        If thalesothers And lastFormattedSerialNb = "" And mysig.getProgramSpecifics("FormThalesSerialNumbers", "AppendSerialNumbers", row.Cells("ProductCode").Value, "Common Format") Then
            lastFormattedSerialNb = mysig.getLastFormattedSerialNbForThalesProductsWithCommonFormat(serialNbPattern)
        End If

        If lastFormattedSerialNb = "" And thalesothers Then
            lastFormattedSerialNb = mysig.getLastFormattedSerialNbForThalesProducts(row.Cells("ProductCode").Value)
            If lastFormattedSerialNb = "" Then
                lastFormattedSerialNb = thalesserialnumberdata.Rows(0).Item("LastFormattedSlNb").ToString
            End If
        End If


        Dim lastSlNbFormatList As List(Of String) = serialNumberBuddy.getStrGroups(lastFormattedSerialNb)
        Dim slNbStrLength As Integer

        For i = 0 To masterFormatList.Count - 1
            If masterFormatList(i).Contains("$") Then 'date code
                Dim dtStr As String = masterFormatList(i)
                Dim currYear As String = Year(Now)
                Dim currMonth As String = Month(Now)
                Dim currDate As String = Now.Day
                Dim JD As String = Now.DayOfYear 'Julian date(GetDayOfYear )
                Dim cult = System.Globalization.CultureInfo.CurrentCulture
                Dim currWeek As String = cult.Calendar.GetWeekOfYear(Now(), Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday)

                If dtStr.Contains("YYYY") Then 'year code
                    dtStr = dtStr.Replace("YYYY", currYear)
                ElseIf dtStr.Contains("YY") Then

                    dtStr = dtStr.Replace("YY", Strings.Right(currYear, 2))

                ElseIf dtStr.Contains("Y") Then

                    dtStr = dtStr.Replace("Y", Strings.Right(currYear, 1))


                End If


                If dtStr.Contains("MM") Then 'month code

                    dtStr = dtStr.Replace("MM", Strings.Right("0" & currMonth, 2))

                End If

                If dtStr.Contains("WW") Then 'week code

                    dtStr = dtStr.Replace("WW", Strings.Right("0" & currWeek, 2))

                End If

                If dtStr.Contains("DD") Then 'DAY code

                    dtStr = dtStr.Replace("DD", Strings.Right("0" & currDate, 2))

                End If


                If dtStr.Contains("JD") Then 'Julian Date code

                    dtStr = dtStr.Replace("JD", Strings.Right("0" & JD, 3))


                End If

                masterFormatList(i) = dtStr
            End If

            If masterFormatList(i).Contains("!") Then 'serial number
                slNbStrLength = masterFormatList(i).Replace("!", "").Length
            End If
        Next

        Dim lastSlNb As Long = -1
        Dim considerlimit As Boolean = False
        If lastSlNbFormatList.Count = 0 And thalesothers = False Then 'serial numbers not created for this pattern
            lastSlNb = 0
        ElseIf thalesothers Then
            If (lastSlNbFormatList.Count = 0 Or CheckBoxForceRange.CheckState = CheckState.Checked) And thalesserialnumberdata.Rows(0).Item("Category").ToString.ToLower.StartsWith("ex") Then

                Dim str As String = thalesserialnumberdata.Rows(0).Item("Range").ToString()
                Dim letterCount As Integer = thalesserialnumberdata.Rows(0).Item("Range").ToString().Count(Function(c) c = "-"c)

                If letterCount > 1 Then
                    lastSlNb = thalesserialnumberdata.Rows(0).Item("Range").ToString.Split("-")(1)
                Else
                    lastSlNb = thalesserialnumberdata.Rows(0).Item("Range").ToString.Split("-")(0)
                End If

                lastSlNb = lastSlNb - 1
            End If
            If lastSlNbFormatList.Count = 0 And thalesserialnumberdata.Rows(0).Item("Category").ToString.ToLower.StartsWith("in") Then
                lastSlNb = 0
            End If


        End If
        If lastSlNb = -1 Then 'do not reset serial number for some products
            If doNotResetSlNb = True Then
                For i = 0 To lastSlNbFormatList.Count - 1
                    If lastSlNbFormatList(i).Contains("!") Then
                        lastSlNb = CLng(lastSlNbFormatList(i).Replace("!", ""))
                    End If
                Next
            End If
        End If
        If lastSlNb = -1 Then
            If masterFormatList.Count <> lastSlNbFormatList.Count Then lastSlNb = 0 'current master serial number format is different from last serial number format
        End If
        If lastSlNb = -1 Then
            Dim currDatCodeIsSameAsLastSlNbDateCode As Boolean = True
            For i = 0 To masterFormatList.Count - 1
                If masterFormatList(i).Contains("$") Then 'date code
                    If masterFormatList(i) <> lastSlNbFormatList(i) Then
                        currDatCodeIsSameAsLastSlNbDateCode = False
                        Exit For
                    End If
                End If
            Next
            If currDatCodeIsSameAsLastSlNbDateCode = True Then 'take the last serial number
                For i = 0 To lastSlNbFormatList.Count - 1
                    If lastSlNbFormatList(i).Contains("!") Then
                        lastSlNb = CLng(lastSlNbFormatList(i).Replace("!", ""))
                    End If
                Next
            Else 'reset the serial number
                lastSlNb = 0
            End If
        End If
        Dim woQty As Long = CLng(row.Cells("WoQuantity").Value)
        Dim slnblimit As Integer = 0
        If thalesothers Then
            If thalesserialnumberdata.Rows(0).Item("Category").ToString.ToLower.StartsWith("ex") Then

                Dim letterCount As Integer = thalesserialnumberdata.Rows(0).Item("Range").ToString().Count(Function(c) c = "-"c)


                Dim splits() As String = thalesserialnumberdata.Rows(0).Item("Range").ToString().Split("-"c)
                Dim lastSplit As String = splits(splits.Length - 1)

                Try
                    If letterCount > 1 Then
                        slnblimit = lastSplit
                    Else
                        slnblimit = thalesserialnumberdata.Rows(0).Item("Range").ToString.Split("-")(1)

                    End If
                Catch ex As Exception
                    MsgBox("Please Provide Range for this model")
                    Exit Sub
                End Try
            ElseIf thalesserialnumberdata.Rows(0).Item("Category").ToString.ToLower.StartsWith("in") Then
                slnblimit = lastSlNb + woQty
            End If
        Else
            slnblimit = 125
        End If
        If lastSlNb + woQty > slnblimit Then
            MsgBox("Cant generate more than  " & slnblimit)
            Exit Sub
        End If

        Dim slNbsDic As New Dictionary(Of String, String)
        Dim currentSerialNb As Long = lastSlNb + 1
        Dim generatedCount As Integer = 0

        While generatedCount < woQty
            If Not mysig.getProgramSpecificsExactValue("FormThalesSerialNumbers", "AppendSerialNumbersSkipSlNb", currentSerialNb, row.Cells("ProductCode").Value.ToString.Substring(0, 3)) Then
                Dim formattedSlNb As String = ""
                For i = 0 To masterFormatList.Count - 1
                    If masterFormatList(i).Contains("!") Then ' Serial number
                        formattedSlNb = formattedSlNb & "!" & Format(currentSerialNb, StrDup(masterFormatList(i).Length - 2, "0")) & "!"
                    Else
                        formattedSlNb = formattedSlNb & masterFormatList(i)
                    End If
                Next
                slNbsDic.Add(formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", ""), formattedSlNb)
                generatedCount += 1
            End If
            currentSerialNb += 1
        End While
        For Each kvp As KeyValuePair(Of String, String) In slNbsDic
            mysig.InsertThalesSerialNumber(row.Cells("TOrderID").Value, kvp.Key, kvp.Value)
        Next
        mysig.MarkThalesSerialNumberGeneration(row.Cells("TOrderID").Value)
        Me.ThalesSerialNumbersTableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumbers, row.Cells("TOrderID").Value)

    End Sub

    Private Sub btnAppendSerialNumbers_Click(sender As Object, e As EventArgs) Handles btnAppendSerialNumbers.Click
        AppendSerialNumbers()
        Me.ThalesSerialNumbersMainTableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumbersMain)
    End Sub



    Private Sub ThalesSerialNumbersMainAdvancedDataGridView_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles ThalesSerialNumbersMainAdvancedDataGridView.CellPainting
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                Dim isGeneratedColumnIndex As Integer = ThalesSerialNumbersMainAdvancedDataGridView.Columns("IsGenerated").Index
                If ThalesSerialNumbersMainAdvancedDataGridView.Rows(e.RowIndex).Cells(isGeneratedColumnIndex).Value = True Then
                    e.CellStyle.BackColor = Color.LightGreen
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        ThalesSerialNumberMaster1TableAdapter.Update(Me.DataSetPlanning.ThalesSerialNumberMaster1)
        ThalesSerialNumberMaster1BindingSource.EndEdit()
        ThalesSerialNumberMaster1TableAdapter.Fill(Me.DataSetPlanning.ThalesSerialNumberMaster1)
    End Sub
End Class