Imports System.Runtime.InteropServices
Imports ClosedXML.Excel
Imports System.IO
Public Class FrmMaterialPlanning

    Dim myBaan As New baanLiveDbHandler
    Dim myLocalDb As New clsSigmaLocalDbHandler

    'Dim DataTableFgPartNumberAndDateAsPerLT As New DataTable()


    Private Sub MP_FG_Plan_QtyBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles MP_FG_Plan_QtyBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.MP_FG_Plan_QtyBindingSource.EndEdit()
        Me.MP_FG_Plan_QtyTableAdapter.Update(Me.DataSetSigmaLocalDb.MP_FG_Plan_Qty)
    End Sub

    Private Sub FrmMaterialPlanning_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetSigmaLocalDb.HasChanges() Then
            Dim msgRslt As MsgBoxResult = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If msgRslt = MsgBoxResult.Yes Then saveData()
            If msgRslt = MsgBoxResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        myBaan.CloseConnection()
        myLocalDb.CloseConnection()

    End Sub

    Private Sub FrmMaterialPlanning_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            Dim myDocPath As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments

            'Dim file = System.IO.Directory.GetFiles(myDocPath & "\SigmaLocalDb")
            If System.IO.Directory.Exists(myDocPath & "\SigmaLocalDb") Then
                For Each deletefile In Directory.GetFiles(myDocPath & "\SigmaLocalDb")
                    'File.Delete(deletefile)
                    My.Computer.FileSystem.DeleteFile(deletefile)
                    My.Computer.FileSystem.CopyDirectory("\\centumfileshare.file.core.windows.net\emsfs\Software\Sigma EMS\SigmaLocalDb", myDocPath & "\SigmaLocalDb")
                Next
            End If


            'Dim myDocPath As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments
            'If Not System.IO.Directory.Exists(myDocPath & "\SigmaLocalDb") Then
            '    My.Computer.FileSystem.CopyDirectory("\\centumdbs\Software\EMS Software\Sigma EMS\SigmaLocalDb", myDocPath & "\SigmaLocalDb")
            'End If

            'Dim sigLocalDbConnStr As String = Replace(SigmaEms.My.Settings.SigmaLocalDbConnectionString.ToString, "C:\Users\satishkumar\Documents", myDocPath)
            'My.Settings.Item("SigmaLocalDbConnectionString") = sigLocalDbConnStr
            'My.Settings.Save()

            'System.Threading.Thread.Sleep(5000)

            For Each col As DataGridViewColumn In MP_FG_Plan_QtyDataGridView.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

            Me.MP_FG_Plan_QtyTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_FG_Plan_Qty)
            myBaan.OpenConnection()
            myLocalDb.OpenConnection()
            Me.MP_BOMTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_BOM)
            Me.MP_ShortagesTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_Shortages)
            chkExcludeEwpAllocatedStock.CheckState = CheckState.Checked

            'Cursor = Cursors.WaitCursor
            'UpdatePedDates()
            'Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message)
            'Cursor = Cursors.Default
        End Try
    End Sub

    'Private Sub UpdatePedDates()
    '    'DataTableFgPartNumberAndDateAsPerLT.Columns.Add("FgPartNumber", GetType(String))
    '    'DataTableFgPartNumberAndDateAsPerLT.Columns.Add("DateAsPerLT", GetType(DateTime))
    '    'DataTableFgPartNumberAndDateAsPerLT.Columns.Add("DateAsPerLTWithComment", GetType(String))

    '    Dim excel = New Microsoft.Office.Interop.Excel.Application()
    '    Try
    '        Dim workbook As Microsoft.Office.Interop.Excel.Workbook = excel.Workbooks.Open("C:\TPP\PED.xlsx", ReadOnly:=False, Editable:=True)
    '        Dim worksheet As Microsoft.Office.Interop.Excel.Worksheet = workbook.Worksheets.Item(1)
    '        excel.Visible = False

    '        For row = 2 To worksheet.Rows.Count

    '            If String.IsNullOrEmpty(Convert.ToString(worksheet.Cells(row, 2).Value).Trim()) Then
    '                Exit For
    '            End If
    '            If Convert.ToString(worksheet.Cells(row, 14).Value) = "1/1/1970 12:00:00 AM" Then
    '                worksheet.Cells(row, 14).value = ""
    '            End If
    '            'If String.IsNullOrEmpty(Convert.ToString(worksheet.Cells(row, 17).Value).Trim()) Then
    '            'worksheet.Cells(row, 17).Value = worksheet.Cells(row, 25).Value
    '            'DataTableFgPartNumberAndDateAsPerLT.Rows.Add({worksheet.Cells(row, 2).Value, Convert.ToDateTime(worksheet.Cells(row, 25).Value).AddDays(12), String.Format("**{0}**", worksheet.Cells(row, 25).Value)})
    '            'End If
    '        Next
    '        'workbook.Save()
    '        workbook.Close(1)
    '        Marshal.ReleaseComObject(workbook)
    '    Catch ex As Exception

    '    Finally
    '        excel.Application.Quit()
    '        excel.Quit()
    '        Marshal.ReleaseComObject(excel)
    '        Cursor = Cursors.Default
    '    End Try
    'End Sub

    Private Sub btnExtractBom_Click(sender As Object, e As EventArgs) Handles btnExtractBom.Click
        If MsgBox("Existing BOMs will be deleted before extracting latest BOM from LN. Are you sure you want to extract?",
                  MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then
            Exit Sub
        End If

        enableBtns(False)
        Me.Cursor = Cursors.WaitCursor
        saveData()
        myLocalDb.deleteBom()
        Me.DataSetSigmaLocalDb.MP_BOM.Clear()
        StatusLabel.Text = "Extracting BOM. Please wait . . ."
        Application.DoEvents()
        System.Threading.Thread.Sleep(10000)

        Dim extractedBoms As New Dictionary(Of String, String)
        extractedBoms.Clear()
        Dim bomNotFoundCount As Long = 0

        For Each row As DataGridViewRow In MP_FG_Plan_QtyDataGridView.Rows
            If Not row.IsNewRow Then
                Dim fgPartNb As String = row.Cells("FG_Part_Number").Value
                If Not extractedBoms.ContainsKey(fgPartNb) Then
                    StatusLabel.Text = "Extracting BOM for " & fgPartNb
                    Application.DoEvents()
                    Logger.WriteEntry("BOM extract from LN - START (FG Part: " & fgPartNb & ")")
                    Dim bomDic As New Dictionary(Of String, Double)
                    bomDic.Clear()
                    bomDic = myBaan.getBom(fgPartNb)
                    Logger.WriteEntry("BOM extract from LN - END")
                    Logger.WriteEntry("Append BOM to local DB - START")
                    For Each kvp As KeyValuePair(Of String, Double) In bomDic
                        myLocalDb.appendBom(fgPartNb, kvp.Key, kvp.Value)
                    Next
                    Logger.WriteEntry("Append BOM to local DB - END")
                    If bomDic.Count = 0 Then
                        bomNotFoundCount = bomNotFoundCount + 1
                        row.DefaultCellStyle.BackColor = Color.Tomato
                    Else
                        extractedBoms.Add(fgPartNb, fgPartNb)
                    End If
                End If
            End If
        Next

        System.Threading.Thread.Sleep(20000)
        Me.MP_BOMTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_BOM)
        If bomNotFoundCount > 0 Then
            StatusLabel.Text = "BOM Extracted from LN for " & extractedBoms.Count & " FG part number(s)   |   BOM not found for " & bomNotFoundCount & " FG part number(s)"
        Else
            StatusLabel.Text = "BOM Extracted from LN for " & extractedBoms.Count & " FG part number(s)"
        End If

        enableBtns(True)
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub btnExtractStock_Click(sender As Object, e As EventArgs) Handles btnExtractStock.Click
        enableBtns(False)
        Me.Cursor = Cursors.WaitCursor
        saveData()
        Me.DataSetSigmaLocalDb.MP_Shortages.Clear()
        For i = (MP_ShortagesDataGridView.ColumnCount - 1) To 0 Step -1
            If i = 7 Then Exit For
            MP_ShortagesDataGridView.Columns.RemoveAt(i)
        Next
        StatusLabel.Text = "Extracting stock from LN. Please wait . . ."
        Logger.WriteEntry("Stock extract from LN and append to local DB - START")
        Application.DoEvents()
        If chkExcludeEwpAllocatedStock.CheckState = CheckState.Checked Then
            myBaan.getStockAndAppendToLocalDb(True)
        Else
            myBaan.getStockAndAppendToLocalDb(False)
        End If
        myBaan.getErmOnHoldAndUpdateToLocalDb()

        myBaan.getEdcOnHoldAndUpdateToLocalDb() 'edc warwhouse

        myBaan.getECMOnHoldAndUpdateToLocalDb()

        Logger.WriteEntry("Stock extract from LN and append to local DB - STOP")
        StatusLabel.Text = "Stock extraction completed."

        'StatusLabel.Text = "Stock extraction completed. PED extraction started . . ."
        'Application.DoEvents()
        'myBaan.getExpectedDeliveriesAndAppendToLocalDb()
        'StatusLabel.Text = "PED Extraction completed"

        enableBtns(True)
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub MP_FG_Plan_QtyDataGridView_KeyDown(sender As Object, e As KeyEventArgs) Handles MP_FG_Plan_QtyDataGridView.KeyDown
        If MP_FG_Plan_QtyDataGridView.Focused = False Then Exit Sub
        If (e.KeyCode = Keys.V And e.Control) Then 'if the pressed key is CTRL-V
            Dim cli As String = ""
            Dim dgv As DataGridView = Me.MP_FG_Plan_QtyDataGridView

            cli = My.Computer.Clipboard.GetText 'get the clip board contents
            Dim LinesArray As String() = cli.Split(vbCrLf) 'split into lines based on CR / LF characters

            For i As Integer = 0 To UBound(LinesArray) - 1
                Dim CellsArray As String() = LinesArray(i).Split(vbTab)
                For j As Integer = 0 To 3
                    Dim cellTxt As String = replaceControlChars(CellsArray(j))
                    If cellTxt.Length = 0 Then
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = DBNull.Value
                    Else
                        dgv.Rows(dgv.RowCount - 1).Cells(j).Value = replaceControlChars(cellTxt)
                    End If
                Next
                MP_FG_Plan_QtyBindingSource.EndEdit()
                dgv.CurrentCell = dgv("FG_Part_Number", dgv.RowCount - 1) 'goto last record to commit the changes
            Next
            saveData()
        End If
    End Sub

    Private Function replaceControlChars(ByVal s As String) As String
        replaceControlChars = Trim(s.Replace(ControlChars.Lf, "").Replace(ControlChars.Cr, "").Replace(ControlChars.CrLf, ""))
    End Function

    Private Sub btnCalcShortages_Click(sender As Object, e As EventArgs) Handles btnCalcShortages.Click
        enableBtns(False)
        saveData()
        Me.DataSetSigmaLocalDb.MP_Shortages.Clear()
        For i = (MP_ShortagesDataGridView.ColumnCount - 1) To 0 Step -1
            If i = 7 Then Exit For
            MP_ShortagesDataGridView.Columns.RemoveAt(i)
        Next
        StatusLabel.Text = "Calculating shortages. Please wait . . ."
        Application.DoEvents()

        myLocalDb.deleteShortages()
        System.Threading.Thread.Sleep(10000)
        myLocalDb.appendShortages()
        System.Threading.Thread.Sleep(10000)
        myLocalDb.updateStockInShortages()
        System.Threading.Thread.Sleep(20000)
        Application.DoEvents()
        Me.MP_ShortagesTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_Shortages)
        Application.DoEvents()

        Dim prioritiesDic As New Dictionary(Of Integer, Integer)
        prioritiesDic.Clear()
        For Each row As DataGridViewRow In MP_FG_Plan_QtyDataGridView.Rows
            If Not row.IsNewRow Then
                If Not prioritiesDic.ContainsKey(row.Cells("Priority").Value) Then
                    prioritiesDic.Add(row.Cells("Priority").Value, row.Cells("Priority").Value)
                End If
            End If
        Next

        Me.MP_ShortagesDataGridView.Columns.Add("CalculatedStock", "Calculated Stock")
        For Each kvp As KeyValuePair(Of Integer, Integer) In prioritiesDic
            Dim colName As String = kvp.Key
            If Not MP_ShortagesDataGridView.Columns.Contains("p" & colName) Then
                Me.MP_ShortagesDataGridView.Columns.Add("p" & colName, "Priority " & colName & " shortage")
            End If
            Application.DoEvents()
        Next

        For Each row As DataGridViewRow In MP_ShortagesDataGridView.Rows
            row.Cells("CalculatedStock").Value = row.Cells("TotalStock").Value
        Next

        'Calculate shortages
        For Each kvp As KeyValuePair(Of Integer, Integer) In prioritiesDic
            Dim priorityDemand As New Dictionary(Of String, Double)
            priorityDemand.Clear()
            priorityDemand = myLocalDb.getPriorityDemand(kvp.Key)
            StatusLabel.Text = "Calculating shortage priority " & kvp.Key

            For Each row As DataGridViewRow In MP_ShortagesDataGridView.Rows
                Dim partNb As String = row.Cells("PartNb").Value
                If priorityDemand.ContainsKey(partNb) Then
                    Dim demandQty As Double = priorityDemand.Item(partNb)
                    Dim stock As Double = row.Cells("CalculatedStock").Value
                    If demandQty <= stock Then
                        row.Cells("p" & kvp.Key).Value = 0
                    Else
                        row.Cells("p" & kvp.Key).Value = demandQty - stock
                    End If
                    row.Cells("CalculatedStock").Value = stock - demandQty
                    Application.DoEvents()
                End If
            Next
        Next
        enableBtns(True)
        StatusLabel.Text = "Shortage calculation completed"
    End Sub

    Private Sub btnCtb_Click(sender As Object, e As EventArgs) Handles btnCtb.Click
        enableBtns(False)
        Me.Cursor = Cursors.WaitCursor
        saveData()

        StatusLabel.Text = "Calculating CTB. Please wait . . ."
        Application.DoEvents()

        Me.DataSetSigmaLocalDb.MP_FG_Plan_Qty.Clear()
        Application.DoEvents()
        Me.MP_FG_Plan_QtyTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_FG_Plan_Qty)
        System.Threading.Thread.Sleep(3000)
        Application.DoEvents()

        myLocalDb.updateManufacturedItemsInBom()
        System.Threading.Thread.Sleep(15000)
        Application.DoEvents()
        If CheckBoxExcludeGENParts.CheckState = CheckState.Checked Then
            myLocalDb.pruneBom()
        End If
        myLocalDb.pruneBomManufact()
        System.Threading.Thread.Sleep(15000)
        Application.DoEvents()
        Me.MP_BOMTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_BOM)
        Application.DoEvents()


        Dim expDeliveries As New Dictionary(Of String, SortedDictionary(Of Date, Double))
        expDeliveries.Clear()
        expDeliveries = myLocalDb.getExpectedDeliveries()

        myLocalDb.deleteCtbDates()
        System.Threading.Thread.Sleep(5000)
        myLocalDb.deleteCtbCanDoSummary()
        System.Threading.Thread.Sleep(5000)
        Application.DoEvents()

        'Get CTB dates from stock and expected deliveries
        For Each row As DataGridViewRow In MP_FG_Plan_QtyDataGridView.Rows
            Dim fgDemandID As Long = row.Cells("FG_Part_ID").Value
            Dim fgPart As String = row.Cells("FG_Part_Number").Value
            Dim fgDemandQty As Long = row.Cells("Plan_Qty").Value
            StatusLabel.Text = "Getting CTB dates for demand " & fgPart & ": " & fgDemandQty & " nos."
            Application.DoEvents()

            Dim bomDic As New Dictionary(Of String, Double)
            bomDic.Clear()
            bomDic = myLocalDb.getBom(fgPart, fgDemandQty)

            For Each kvp As KeyValuePair(Of String, Double) In bomDic
                Dim cpn As String = kvp.Key
                Dim cpnDemandQty As Double = kvp.Value
                Dim allocatedQty As Double = 0

                Dim cpnAllocated As Boolean = False
                If expDeliveries.ContainsKey(cpn) Then
                    Dim expDelTemp As New SortedDictionary(Of Date, Double)
                    expDelTemp.Clear()
                    expDelTemp = expDeliveries(cpn)
                    For i = 0 To expDelTemp.Count - 1
                        If expDelTemp.Values(i) > 0 Then
                            If expDelTemp.Values(i) >= cpnDemandQty Then
                                allocatedQty = cpnDemandQty
                                expDeliveries.Item(cpn).Item(expDelTemp.Keys(i)) = expDeliveries.Item(cpn).Item(expDelTemp.Keys(i)) - allocatedQty
                                cpnAllocated = True
                                myLocalDb.appendCtbDates(fgDemandID, cpn, allocatedQty, expDelTemp.Keys(i))
                            Else
                                allocatedQty = expDelTemp.Values(i)
                                expDeliveries.Item(cpn).Item(expDelTemp.Keys(i)) = 0
                                cpnAllocated = True
                                myLocalDb.appendCtbDates(fgDemandID, cpn, allocatedQty, expDelTemp.Keys(i))
                            End If
                            cpnDemandQty = cpnDemandQty - allocatedQty
                            If cpnDemandQty = 0 Then Exit For
                        End If
                    Next
                End If
                If cpnAllocated = False Then
                    myLocalDb.appendCtbDates(fgDemandID, cpn, allocatedQty, CDate("1991-01-01"))
                End If
            Next
        Next

        'Calculate Can-Do quantities for each demand
        For Each row As DataGridViewRow In MP_FG_Plan_QtyDataGridView.Rows
            If Not row.IsNewRow Then
                Dim fgDemandID As Long = row.Cells("FG_Part_ID").Value
                Dim fgpartnumber As String = row.cells("FG_Part_Number").Value
                Dim canDoDic As New Dictionary(Of Date, Dictionary(Of String, Double))
                canDoDic.Clear()
                canDoDic = myLocalDb.getCanDo(fgDemandID)
                StatusLabel.Text = "Calculating can do quantities for priority " & row.Cells("Priority").Value
                Application.DoEvents()

                'Create a temp dic to add quantities
                Dim canDoTemp As New Dictionary(Of String, Double)
                canDoTemp.Clear()
                'canDoTemp = canDoDic.Item(canDoDic.Keys(0))
                'For k = 0 To canDoTemp.Count - 1
                '    canDoTemp.Item(canDoTemp.Keys(k)) = 0
                'Next
                For k = 0 To canDoDic.Item(canDoDic.Keys(0)).Count - 1
                    canDoTemp.Add(canDoDic.Item(canDoDic.Keys(0)).Keys(k), 0)
                Next

                'Calculate can do for each expected delivery date
                For i = 0 To canDoDic.Count - 1
                    Dim canDoDate As Date = canDoDic.Keys(i)
                    Dim canDoForADate As New Dictionary(Of String, Double)
                    canDoForADate.Clear()
                    canDoForADate = canDoDic.Values(i)

                    For j = 0 To canDoTemp.Count - 1
                        canDoTemp.Item(canDoTemp.Keys(j)) = canDoTemp.Item(canDoTemp.Keys(j)) + canDoForADate.Item(canDoTemp.Keys(j))
                    Next
                    Dim minOfCanDoForADate As Double = canDoTemp.Values.Min
                    myLocalDb.appendCtbCanDoSummary(fgDemandID, canDoDate, minOfCanDoForADate)
                    For m = 0 To canDoTemp.Count - 1
                        canDoTemp.Item(canDoTemp.Keys(m)) = canDoTemp.Item(canDoTemp.Keys(m)) - minOfCanDoForADate
                    Next
                Next
            End If
        Next
        StatusLabel.Text = "Finishing CTB calculations. Please wait . . ."
        Application.DoEvents()
        Threading.Thread.Sleep(10000)
        StatusLabel.Text = "CTB calculation completed"

        'Export to excel
        Dim sigLocalConn As New System.Data.OleDb.OleDbConnection(SigmaEms.My.Settings.SigmaLocalDbConnectionString)

        Dim cmd As New System.Data.OleDb.OleDbCommand("SELECT CTB_Summary2.* FROM CTB_Summary2;", sigLocalConn)
        cmd.CommandType = CommandType.Text
        Dim da As New System.Data.OleDb.OleDbDataAdapter(cmd)
        Dim dt As New System.Data.DataTable
        da.Fill(dt)
        dgvReports.DataSource = dt
        Application.DoEvents()
        exportRptDgv("CTB_Summary")
        Application.DoEvents()

        Dim cmd2 As New System.Data.OleDb.OleDbCommand("SELECT CTB_Summary1.* FROM CTB_Summary1;", sigLocalConn)
        cmd2.CommandType = CommandType.Text
        Dim da2 As New System.Data.OleDb.OleDbDataAdapter(cmd2)
        Dim dt2 As New System.Data.DataTable
        da2.Fill(dt2)
        dgvReports.DataSource = dt2
        Application.DoEvents()
        exportRptDgv("CTB_Summary_Lines")
        Application.DoEvents()

        Dim cmd1 As New System.Data.OleDb.OleDbCommand("SELECT CTB_By_CPN.* FROM CTB_By_CPN;", sigLocalConn)
        cmd1.CommandType = CommandType.Text
        Dim da1 As New System.Data.OleDb.OleDbDataAdapter(cmd1)
        Dim dt1 As New System.Data.DataTable
        da1.Fill(dt1)
        dgvReports.DataSource = dt1
        Application.DoEvents()
        exportRptDgv("CTB_By_CPN")
        Application.DoEvents()

        Dim cmd3 As New System.Data.OleDb.OleDbCommand("SELECT Constrain_Parts.* FROM Constrain_Parts;", sigLocalConn)
        cmd3.CommandType = CommandType.Text
        Dim da3 As New System.Data.OleDb.OleDbDataAdapter(cmd3)
        Dim dt3 As New System.Data.DataTable

        da3.Fill(dt3)
        dgvReports.DataSource = dt3
        Application.DoEvents()
        exportRptDgv("Constrain_Parts")
        Application.DoEvents()

        'Dim cmd4 As New System.Data.OleDb.OleDbCommand("SELECT Constrain_Parts_PED_Remarks.* FROM Constrain_Parts_PED_Remarks;", sigLocalConn)
        'cmd4.CommandType = CommandType.Text
        'Dim da4 As New System.Data.OleDb.OleDbDataAdapter(cmd4)
        'Dim dt4 As New System.Data.DataTable
        'da4.Fill(dt4)
        'dgvReports.DataSource = dt4
        'Application.DoEvents()
        'exportRptDgv("Constrain_Parts_PED_Remarks'")
        'Application.DoEvents()


        'Dim dataTableContrainParts As New DataTable
        'dataTableContrainParts.Columns.Add("FG_Part_ID", GetType(String))
        'dataTableContrainParts.Columns.Add("FG_Part_Number", GetType(String))
        'dataTableContrainParts.Columns.Add("Plan_Qty", GetType(Single))
        'dataTableContrainParts.Columns.Add("CTB_Date", GetType(DateTime))
        'dataTableContrainParts.Columns.Add("CPN", GetType(String))
        'dataTableContrainParts.Columns.Add("QtyPerUnit", GetType(String))
        'dataTableContrainParts.Columns.Add("RequiredQty", GetType(String))
        'dataTableContrainParts.Columns.Add("No_PED", GetType(String))
        'dataTableContrainParts.Columns.Add("BeyondCRDQty", GetType(String))
        'dataTableContrainParts.Columns.Add("Beyond_CRD_Date", GetType(String))
        'dataTableContrainParts.Columns.Add("PastPED_Qty", GetType(String))
        'dataTableContrainParts.Columns.Add("PastPEDDate", GetType(String))
        'dataTableContrainParts.Columns.Add("Backlog_Qty", GetType(String))
        'dataTableContrainParts.Columns.Add("BacklogDate", GetType(String))
        'dataTableContrainParts.Columns.Add("DateAsPerLT", GetType(String))

        'For Each dataRow As DataRow In dt3.Rows
        '    Dim dateAsPerLT = String.Empty

        '    If Not String.IsNullOrEmpty(Convert.ToString(dataRow(9)).Trim()) Then
        '        dateAsPerLT = GetLeastDateForFgWhereNoPed(Convert.ToString(dataRow(4)), Convert.ToDateTime(dataRow(9)))
        '    End If

        '    dataTableContrainParts.Rows.Add(dataRow(0), dataRow(1), dataRow(2), dataRow(3), dataRow(4), dataRow(5), dataRow(6), dataRow(7),
        '                                    dataRow(8), dataRow(9), dataRow(10), dataRow(11), dataRow(12), dataRow(13), dateAsPerLT)
        'Next

        'dgvReports.DataSource = dataTableContrainParts
        'exportRptDgv("Constrain_Parts_New")


        enableBtns(True)
        btnCtbConsolidatedReport.Enabled = True
        Me.Cursor = Cursors.Default

    End Sub

    'Private Function GetLeastDateForFgWhereNoPed(fgPartNumber As String, dateAsPerLT As DateTime) As String
    '    'dateAsPerLT = dateAsPerLT.AddDays(2)
    '    Dim result = (From datarows In DataTableFgPartNumberAndDateAsPerLT
    '                  Select New With {
    '        .FgPartNumber = datarows.Field(Of String)("FgPartNumber"),
    '        .DateAsPerLT = datarows.Field(Of DateTime)("DateAsPerLT"),
    '        .DateAsPerLTWithComment = datarows.Field(Of String)("DateAsPerLTWithComment")
    '        })

    '    Dim leastDate = result.Where(Function(x) x.FgPartNumber = fgPartNumber And x.DateAsPerLT.Date = dateAsPerLT.Date).
    '               OrderBy(Function(x) x.DateAsPerLT).Select(Function(x) x.DateAsPerLTWithComment).FirstOrDefault()


    '    If leastDate Is Nothing Then
    '        leastDate = String.Empty
    '    End If
    '    Return leastDate
    'End Function

    Private Sub btnCtbConsolidatedReport_Click(sender As Object, e As EventArgs) Handles btnCtbConsolidatedReport.Click

        Me.Cursor = Cursors.WaitCursor
        btnCtbConsolidatedReport.Enabled = False

        'CTB Consolidated reports export to excel
        Dim sigLocalConn As New System.Data.OleDb.OleDbConnection(SigmaEms.My.Settings.SigmaLocalDbConnectionString)

        Dim cmd As New System.Data.OleDb.OleDbCommand("SELECT PlanVsActualValue1.* FROM PlanVsActualValue1;", sigLocalConn)
        cmd.CommandType = CommandType.Text
        Dim da As New System.Data.OleDb.OleDbDataAdapter(cmd)
        Dim dt As New System.Data.DataTable
        da.Fill(dt)
        dgvReports.DataSource = dt
        Application.DoEvents()
        exportRptDgv("CTB_Plan_Value")
        Application.DoEvents()

        Dim cmd1 As New System.Data.OleDb.OleDbCommand("SELECT PlanVsActualValue2.* FROM PlanVsActualValue2;", sigLocalConn)
        cmd1.CommandType = CommandType.Text
        Dim da1 As New System.Data.OleDb.OleDbDataAdapter(cmd1)
        Dim dt1 As New System.Data.DataTable
        da1.Fill(dt1)
        dgvReports.DataSource = dt1
        Application.DoEvents()
        exportRptDgv("CTB_CanDo_Value")
        Application.DoEvents()

        Dim cmd2 As New System.Data.OleDb.OleDbCommand("SELECT PlanVsActualValue4.* FROM PlanVsActualValue4;", sigLocalConn)
        cmd2.CommandType = CommandType.Text
        Dim da2 As New System.Data.OleDb.OleDbDataAdapter(cmd2)
        Dim dt2 As New System.Data.DataTable
        da2.Fill(dt2)
        dgvReports.DataSource = dt2
        Application.DoEvents()
        exportRptDgv("CTB_Plan_Vs_CanDo_Value")
        Application.DoEvents()

        btnCtbConsolidatedReport.Enabled = True
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub exportRptDgv(ByVal exportFileName As String)
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & exportFileName & ".txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In dgvReports.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.HeaderText & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In dgvReports.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In dgvReports.Columns
                'If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).FormattedValue & vbTab
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).FormattedValue.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_").Replace("""", "") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next
        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
    End Sub


    Private Sub enableBtns(ByVal enable As Boolean)
        If enable = True Then
            btnExtractBom.Enabled = True
            btnExtractStock.Enabled = True
            btnCalcShortages.Enabled = True
            btnExport.Enabled = True
            btnCtb.Enabled = True
        Else
            btnExtractBom.Enabled = False
            btnExtractStock.Enabled = False
            btnCalcShortages.Enabled = False
            btnExport.Enabled = False
            btnCtb.Enabled = False
        End If
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\Shortages.txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In MP_ShortagesDataGridView.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.HeaderText & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In MP_ShortagesDataGridView.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In MP_ShortagesDataGridView.Columns
                'If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).FormattedValue & vbTab
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).FormattedValue.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_").Replace("""", "") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next
        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
    End Sub

    Private Sub BtnCanDo_Click(sender As Object, e As EventArgs) Handles BtnCanDo.Click
        enableBtns(False)
        Me.Cursor = Cursors.WaitCursor
        saveData()
        StatusLabel.Text = "Calculating CanDo  Please wait . . ."
        Application.DoEvents()

        Me.DataSetSigmaLocalDb.MP_FG_Plan_Qty.Clear()
        Application.DoEvents()
        Me.MP_FG_Plan_QtyTableAdapter.Fill(Me.DataSetSigmaLocalDb.MP_FG_Plan_Qty)
        System.Threading.Thread.Sleep(3000)
        Application.DoEvents()


        Dim sigLocalConn As New System.Data.OleDb.OleDbConnection(SigmaEms.My.Settings.SigmaLocalDbConnectionString)

        'Export to excel

        Dim cmd1 As New System.Data.OleDb.OleDbCommand("Select CanDo.* from CanDo where CanDo.ComponentPartNumber <> 'MCBOX' and CanDo.ComponentPartNumber not like  '%GEN%' ;", sigLocalConn)
        cmd1.CommandType = CommandType.Text
        Dim da1 As New System.Data.OleDb.OleDbDataAdapter(cmd1)
        Dim dt1 As New System.Data.DataTable
        da1.Fill(dt1)
        dgvReports.DataSource = dt1
        Application.DoEvents()
        exportRptDgv("CanDo")
        Application.DoEvents()

        Dim cmd As New System.Data.OleDb.OleDbCommand("SELECT CanDo.FG_Part_Number, iif(min(CanDo.CanDONos)<0,0,min(CanDo.CanDONos)) AS CanDo FROM CanDo where CanDo.ComponentPartNumber <> 'MCBOX' and CanDo.ComponentPartNumber not like  '%GEN%'  GROUP BY CanDo.FG_Part_Number ;", sigLocalConn)
        cmd.CommandType = CommandType.Text
        Dim da As New System.Data.OleDb.OleDbDataAdapter(cmd)
        Dim dt As New System.Data.DataTable
        da.Fill(dt)
        dgvReports.DataSource = dt
        Application.DoEvents()
        exportRptDgv("CanDoSummary")
        Application.DoEvents()

        StatusLabel.Text = "CanDo calculation completed"
        enableBtns(True)
        btnCtbConsolidatedReport.Enabled = True
        Me.Cursor = Cursors.Default
    End Sub
End Class