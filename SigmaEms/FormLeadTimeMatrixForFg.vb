Imports ClosedXML.Excel

Public Class FormLeadTimeMatrixForFg
    Dim baanLiveDbHandler As New baanLiveDbHandler
    Private Sub ButtonBrowse_Click(sender As Object, e As EventArgs) Handles ButtonBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            TextBoxFilePath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub ButtonProcessData_Click(sender As Object, e As EventArgs) Handles ButtonProcessData.Click
        If TextBoxFilePath.Text.Trim.Length = 0 Then
            MsgBox("Select the excel file")
            Return
        End If

        Cursor = Cursors.WaitCursor
        'Try


        Dim Fgs = New XLWorkbook(TextBoxFilePath.Text).Worksheet(1).Rows()

        Dim dataTableLeadTimeMatrixForFg As New DataTable()
        dataTableLeadTimeMatrixForFg.Columns.Add("Project", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("FG", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("FG Desc", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("Sub Item", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("Desc", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("BP Code", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("BP Name", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("Item Type", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("Qty", GetType(Double))
        dataTableLeadTimeMatrixForFg.Columns.Add("UOM", GetType(String))
        dataTableLeadTimeMatrixForFg.Columns.Add("CLT", GetType(Integer))
        dataTableLeadTimeMatrixForFg.Columns.Add("MLT", GetType(Integer))
        dataTableLeadTimeMatrixForFg.Columns.Add("Total days", GetType(Integer))
        dataTableLeadTimeMatrixForFg.Columns.Add("Total Weeks", GetType(Integer))

        Dim dataTableLeadTimeWeeklyMatrixForFg As New DataTable()
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Project", GetType(String))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("FG", GetType(String))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week1_5", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week6_10", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week11_15", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week16_20", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week21_25", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week25_30", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week31_40", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 35", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 40", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week41_50", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 45", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 50", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add(">51weeks", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 55", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 60", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 65", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 70", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 75", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 80", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 85", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 90", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 95", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 100", GetType(Integer))
        dataTableLeadTimeWeeklyMatrixForFg.Columns.Add("Week 100+", GetType(Integer))


        Dim dataTableMaxLeadTimeMatrixForFg As New DataTable()
        dataTableMaxLeadTimeMatrixForFg.Columns.Add("FG", GetType(String))
        dataTableMaxLeadTimeMatrixForFg.Columns.Add("Sub Item", GetType(String))
        dataTableMaxLeadTimeMatrixForFg.Columns.Add("Total Weeks", GetType(Integer))

        Dim dataTableWeeklySumLeadTimeMatrixForFg As New DataTable()
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Project", GetType(String))
        'dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("FG", GetType(String))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Sum of Wk 1-5", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Sum of Wk 6-10", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Sum of Wk 11-15", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Sum of Wk 16-20", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Sum of Wk 21-25", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Sum of Wk 25-30", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Sum of Wk 31-40", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Count of Wk 41-50", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Count of >51 Weeks", GetType(Integer))
        dataTableWeeklySumLeadTimeMatrixForFg.Columns.Add("Grand Total", GetType(Integer))

        For Each fg In Fgs
            Dim dataTable = New DataTable()
            If CheckBoxIncludeMfrParts.Checked Then
                dataTable = baanLiveDbHandler.GetLeadTimeMatrixForFg(fg.Cell(1).Value.ToString(), "1", "2")
            Else
                dataTable = baanLiveDbHandler.GetLeadTimeMatrixForFg(fg.Cell(1).Value.ToString(), "1", "")
            End If

            Dim project = ""
            If Not fg.Cell(1).Value.ToString() = "FG" Then
                project = fg.Cell(1).Value.ToString().Substring(0, 3)
            End If

            Dim five = 0, ten = 0, fifteen = 0, twenty = 0, twentyfive = 0, thirty = 0, thirtyfive = 0, forty = 0, fortyFive = 0,
                fifty = 0, fiftyFive = 0, sixty = 0, sixtyFive = 0, seventy = 0, seventyFive = 0, eighty = 0, eightyFive = 0, ninety = 0, ninetyFive = 0, hundred = 0, hundredPlus = 0

            For Each dataRow As DataRow In dataTable.Rows
                dataTableLeadTimeMatrixForFg.Rows.Add(dataRow.ItemArray)

                Dim totalWeeks = String.Empty

                If String.IsNullOrEmpty(dataRow("TotalWeeks").ToString()) Then
                    totalWeeks = 0
                Else
                    totalWeeks = dataRow("TotalWeeks")
                End If

                Dim temp = Convert.ToInt32(totalWeeks)
                If temp > 0 And temp <= 5 Then
                    five += 1
                ElseIf temp > 5 And temp <= 10 Then
                    ten += 1
                ElseIf temp > 10 And temp <= 15 Then
                    fifteen += 1
                ElseIf temp > 15 And temp <= 20 Then
                    twenty += 1
                ElseIf temp > 20 And temp <= 25 Then
                    twentyfive += 1
                ElseIf temp > 25 And temp <= 30 Then
                    thirty += 1
                ElseIf temp > 30 And temp <= 35 Then
                    thirtyfive += 1
                ElseIf temp > 35 And temp <= 40 Then
                    forty += 1
                ElseIf temp > 40 And temp <= 45 Then
                    fortyFive += 1
                ElseIf temp > 45 And temp <= 50 Then
                    fifty += 1
                ElseIf temp > 50 And temp <= 55 Then
                    fiftyFive += 1
                ElseIf temp > 55 And temp <= 60 Then
                    sixty += 1
                ElseIf temp > 60 And temp <= 65 Then
                    sixtyFive += 1
                ElseIf temp > 65 And temp <= 70 Then
                    seventy += 1
                ElseIf temp > 70 And temp <= 75 Then
                    seventyFive += 1
                ElseIf temp > 75 And temp <= 80 Then
                    eighty += 1
                ElseIf temp > 80 And temp <= 85 Then
                    eightyFive += 1
                ElseIf temp > 85 And temp <= 90 Then
                    ninety += 1
                ElseIf temp > 90 And temp <= 95 Then
                    ninetyFive += 1
                ElseIf temp > 95 And temp <= 100 Then
                    hundred += 1
                ElseIf temp > 100 Then
                    hundredPlus += 1
                End If
            Next

            dataTableLeadTimeWeeklyMatrixForFg.Rows.Add({project, fg.Cell(1).Value.ToString(), five, ten, fifteen, twenty, twentyfive, thirty,
                                                        thirtyfive + forty, thirtyfive, forty, fortyFive + fifty, fortyFive, fifty,
                                                        fiftyFive + sixty + sixtyFive + seventy + seventyFive + eighty + eightyFive + ninety + ninetyFive +
                                                        hundred + hundredPlus, fiftyFive, sixty, sixtyFive, seventy, seventyFive, eighty, eightyFive, ninety, ninetyFive,
                                                        hundred, hundredPlus})

            Dim result = (From datarows In dataTable'.AsEnumerable()
                          Select New With {
            .FG = datarows.Field(Of String)("FG"),
            .SubItem = datarows.Field(Of String)("SubItem"),
            .TotalWeeks = datarows.Field(Of Double)("TotalWeeks")
            })

            Dim maxWeekItem = result.Where(Function(x) x.TotalWeeks = result.Max(Function(y) y.TotalWeeks)) ').FirstOrDefault()
            For Each item In maxWeekItem
                dataTableMaxLeadTimeMatrixForFg.Rows.Add({item.FG, item.SubItem, item.TotalWeeks})
            Next
        Next

        Dim result1 = (From datarows In dataTableLeadTimeWeeklyMatrixForFg
                       Select New With {
                                   .Project = datarows.Field(Of String)("Project"),
                                   .FG = datarows.Field(Of String)("FG"),
                                   .Week1_5 = datarows.Field(Of Integer)("Week1_5"),
                                   .Week6_10 = datarows.Field(Of Integer)("Week6_10"),
                                   .Week11_15 = datarows.Field(Of Integer)("Week11_15"),
                                   .Week16_20 = datarows.Field(Of Integer)("Week16_20"),
                                   .Week21_25 = datarows.Field(Of Integer)("Week21_25"),
                                   .Week25_30 = datarows.Field(Of Integer)("Week25_30"),
                                   .Week31_40 = datarows.Field(Of Integer)("Week31_40"),
                                   .Week41_50 = datarows.Field(Of Integer)("Week41_50"),
                                   .g51weeks = datarows.Field(Of Integer)(">51weeks")
                                       })

        Dim sumweek = result1.AsEnumerable().GroupBy(Function(a) a.Project)  '.Select(Function(b) b.Sum(Function(x) x.Week6_10)) '.Where(Function(x) x.Week6_10 = result1.Sum(Function(y) y.Week6_10))

        For Each item In sumweek
            dataTableWeeklySumLeadTimeMatrixForFg.Rows.Add({item.Key, item.Sum(Function(x) x.Week1_5), item.Sum(Function(x) x.Week6_10),
                                                           item.Sum(Function(x) x.Week11_15), item.Sum(Function(x) x.Week16_20),
                                                           item.Sum(Function(x) x.Week21_25), item.Sum(Function(x) x.Week25_30),
                                                           item.Sum(Function(x) x.Week31_40), item.Count(Function(x) x.Week41_50),
                                                           item.Count(Function(x) x.g51weeks), item.Sum(Function(x) x.Week1_5 + x.Week6_10 +
                                                           x.Week11_15 + x.Week16_20 + x.Week21_25 + x.Week25_30 + x.Week31_40 +
                                                           x.Week41_50 + x.g51weeks)})

        Next


        Using SaveFileDialog As New SaveFileDialog() With {.DefaultExt = ".xlsx"}
            If Not (DialogResult.Cancel = SaveFileDialog.ShowDialog()) Then
                Using xlWorkBookLeadTimeMatrixForFg As New XLWorkbook()
                    xlWorkBookLeadTimeMatrixForFg.Worksheets.Add(dataTableLeadTimeMatrixForFg, " LeadTimeDaysMatrix")
                    xlWorkBookLeadTimeMatrixForFg.Worksheets.Add(dataTableLeadTimeWeeklyMatrixForFg, "LeadTimeWeeklyMatrix")
                    xlWorkBookLeadTimeMatrixForFg.Worksheets.Add(dataTableMaxLeadTimeMatrixForFg, "MaxLeadTimeMatrix")
                    xlWorkBookLeadTimeMatrixForFg.Worksheets.Add(dataTableWeeklySumLeadTimeMatrixForFg, "LeadTimeWeeklyMatrixSummary")
                    xlWorkBookLeadTimeMatrixForFg.SaveAs(SaveFileDialog.FileName)
                End Using
            End If
        End Using

        Cursor = Cursors.Default
        MsgBox("Completed")

        'Catch ex As Exception
        '    Cursor = Cursors.Default
        '    MsgBox(ex.Message)
        'End Try
    End Sub

    Private Sub FormLeadTimeMatrixForFg_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class