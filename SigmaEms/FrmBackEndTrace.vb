Public Class FrmBackEndTrace

    Dim filterTxt As String = ""
    Dim mySig As New SigmaDataHandler
    Dim WorkOrderNo As String
    Dim WithEvents myScanner As New clsSymbolScanner
    Delegate Sub SetTextCallback(ByVal [text] As String)
    Dim ScannerComOpened As Boolean
    Dim myBaan As New baanLiveDbHandler
    Dim Prdcode As String
    Dim CurrentWorkOrderID As Long
    Private WithEvents btnAddNewCpn As New System.Windows.Forms.Button
    Private WithEvents btnDeleteSelectedCpn As New System.Windows.Forms.Button

    Private Sub WorkOrderListForBackEndTraceBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles WorkOrderListForBackEndTraceBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.WorkOrderBackEndTraceBindingSource.EndEdit()
        Me.WorkOrderBackEndTraceTableAdapter.Update(Me.DataSetPPC.WorkOrderBackEndTrace)
        ApplySerialSuffixIfReady()
    End Sub

    ' Products with a serial-suffix rule (Tbl_ProgramSpecifics FrmBackEndTrace / SerialSuffixByMpn):
    ' once the suffix part's traceability is complete, the MPN letter is appended to the work
    ' order's serial numbers. Called after every save; a product without a rule costs nothing
    ' after its first lookup.
    Private serialSuffixProducts As New Dictionary(Of String, Boolean)

    Private Function HasSerialSuffixRule(ByVal productCode As String) As Boolean
        If String.IsNullOrEmpty(productCode) Then Return False
        If Not serialSuffixProducts.ContainsKey(productCode) Then
            serialSuffixProducts(productCode) = mySig.GetSerialSuffixRules(productCode).Rows.Count > 0
        End If
        Return serialSuffixProducts(productCode)
    End Function

    Private Sub ApplySerialSuffixIfReady()
        If CurrentWorkOrderID = 0 Then Exit Sub
        Try
            If Not HasSerialSuffixRule(Prdcode) Then Exit Sub
            Dim message As String = ""
            Dim changed As Integer = mySig.ApplySerialSuffixForWo(CurrentWorkOrderID, message)
            If changed > 0 Then
                MsgBox(changed & " serial numbers of work order " & WorkOrderNo & " updated with " & message & ".", MsgBoxStyle.Information)
            ElseIf message <> "" Then
                MsgBox(message, MsgBoxStyle.Exclamation)
            End If
        Catch ex As Exception
            Logger.WriteException(ex.Message, "Serial number suffix could not be applied for work order " & WorkOrderNo)
            MsgBox("Serial number suffix could not be applied for work order " & WorkOrderNo & ": " & ex.Message, MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub FrmBackEndTrace_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        saveData()
        If ScannerComOpened = True Then myScanner.ClosePort()
        mySig.CloseConnection()
    End Sub

    Private Sub FrmBackEndTrace_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()

        If Not WorkOrderBackEndTraceDataGridView.Columns.Contains("MountStage") Then
            Dim stageCol As New DataGridViewTextBoxColumn()
            stageCol.Name = "MountStage"
            stageCol.HeaderText = "Mount Stage"
            stageCol.ReadOnly = True
            stageCol.DefaultCellStyle.BackColor = Color.LightYellow
            WorkOrderBackEndTraceDataGridView.Columns.Insert(WorkOrderBackEndTraceDataGridView.Columns("ComponentPartNumber").Index + 1, stageCol)
        End If

        Dim loadedQtyIndex As Integer = WorkOrderBackEndTraceDataGridView.Columns("LoadedQty").Index

        If Not WorkOrderBackEndTraceDataGridView.Columns.Contains("ConsumedQty") Then
            Dim consumedCol As New DataGridViewTextBoxColumn()
            consumedCol.Name = "ConsumedQty"
            consumedCol.HeaderText = "Consumed Qty"
            consumedCol.ReadOnly = True
            WorkOrderBackEndTraceDataGridView.Columns.Insert(loadedQtyIndex + 1, consumedCol)
        End If
        If Not WorkOrderBackEndTraceDataGridView.Columns.Contains("RemainingQty") Then
            Dim remainingCol As New DataGridViewTextBoxColumn()
            remainingCol.Name = "RemainingQty"
            remainingCol.HeaderText = "Remaining Qty"
            remainingCol.ReadOnly = True
            WorkOrderBackEndTraceDataGridView.Columns.Insert(loadedQtyIndex + 2, remainingCol)
        End If

        Me.WorkOrderListForBackEndTraceTableAdapter.Fill(Me.DataSetPPC.WorkOrderListForBackEndTrace)
        Me.AutoScroll = True

        Try
            myScanner.OpenPort("COM" & CStr(ScannerComPortNb))
            ScannerComOpened = True
        Catch ex As Exception
            ScannerComOpened = False
            Logger.WriteException(ex.Message, "Error in opening Scanner COM port no. " & ScannerComPortNb)
            'MsgBox("Error in opening Scanner COM Port No. " & ScannerComPortNb & ". Please check if any application is kept open which use scanner.")
        End Try

        If currentUserDbRoles.Contains("Sig_Admin") Then
            ComponentPartNumber.ReadOnly = False
            DataGridViewTextBoxColumn12.ReadOnly = False
            DataGridViewTextBoxColumn13.ReadOnly = False
            DataGridViewTextBoxColumn14.ReadOnly = False
            Quantity.ReadOnly = False
            IgaReceiptNumber.ReadOnly = False
            LotNumber.ReadOnly = False
            SupplierLotNumber.ReadOnly = False
            ManufacturerPartNo.ReadOnly = False
            ManufacturerDateCode.ReadOnly = False
            ScannedByOperator.ReadOnly = False
            ScanDateTime.ReadOnly = False
            MSLOpenDateTime.ReadOnly = False
            MSLCloseOperator.ReadOnly = False
            MSLCloseDateTime.ReadOnly = False
            SetChanged.ReadOnly = False

            WorkOrderBackEndTraceDataGridView.MultiSelect = True
            WorkOrderBackEndTraceDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            btnAddNewCpn.Text = "Add New CPN"
            btnAddNewCpn.Location = New Point(AddNew.Right + 10, AddNew.Top)
            btnAddNewCpn.Size = New Size(100, 25)
            btnAddNewCpn.Visible = True
            Me.Controls.Add(btnAddNewCpn)
            btnAddNewCpn.BringToFront()

            btnDeleteSelectedCpn.Text = "Delete Selected"
            btnDeleteSelectedCpn.Location = New Point(btnAddNewCpn.Right + 10, AddNew.Top)
            btnDeleteSelectedCpn.Size = New Size(100, 25)
            btnDeleteSelectedCpn.Visible = True
            Me.Controls.Add(btnDeleteSelectedCpn)
            btnDeleteSelectedCpn.BringToFront()
        End If
    End Sub

    Private Sub WorkOrderListForBackEndTraceDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderListForBackEndTraceDataGridView.CellEnter
        saveData()
        Dim col As DataGridViewColumn = WorkOrderListForBackEndTraceDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.DataPropertyName.ToString

        Me.WorkOrderBackEndTraceTableAdapter.Fill(Me.DataSetPPC.WorkOrderBackEndTrace,
                                                  WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value)
        GroupBox1.Text = "Work Order No. " & WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderNumber").Value
        WorkOrderNo = WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderNumber").Value
        Prdcode = WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("ProductCode").Value
        CurrentWorkOrderID = CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value)
        If WorkOrderBackEndTraceDataGridView.RowCount = 0 Then
            btnCreateBackendTrace.Enabled = True
        Else
            btnCreateBackendTrace.Enabled = False
        End If
        RefreshReelConsumption()
    End Sub

    Private Sub RefreshReelConsumption()
        If CurrentWorkOrderID = 0 Then Exit Sub

        Dim consumption As DataTable = mySig.GetReelConsumptionForWorkOrder(CInt(CurrentWorkOrderID))
        Dim mountStages As Dictionary(Of String, String) = mySig.GetBackendMountStagesForWorkOrder(CInt(CurrentWorkOrderID))

        For Each row As DataGridViewRow In WorkOrderBackEndTraceDataGridView.Rows
            Dim cpn As String = TryCast(row.Cells("ComponentPartNumber").Value, String)
            If String.IsNullOrEmpty(cpn) Then Continue For
            row.Cells("MountStage").Value = If(mountStages.ContainsKey(cpn.Trim()), mountStages(cpn.Trim()), "")

            Dim matches() As DataRow = consumption.Select("ComponentPartNb = '" & cpn.Replace("'", "''") & "'")
            If matches.Length > 0 Then
                Dim consumedQty As Double = Convert.ToDouble(matches(0)("ConsumedQty"))
                Dim remainingQty As Double = Convert.ToDouble(matches(0)("RemainingQty"))
                row.Cells("ConsumedQty").Value = consumedQty
                row.Cells("RemainingQty").Value = remainingQty
                row.DefaultCellStyle.BackColor = If(remainingQty <= 0, Color.LightSalmon, WorkOrderBackEndTraceDataGridView.DefaultCellStyle.BackColor)
            Else
                row.Cells("ConsumedQty").Value = Nothing
                row.Cells("RemainingQty").Value = Nothing
            End If
        Next
    End Sub

    Private Sub btnCreateBackendTrace_Click(sender As Object, e As EventArgs) Handles btnCreateBackendTrace.Click

        Dim woId As Long = CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value)
        Dim woNb As String = WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderNumber").Value.ToString()

        Dim Productcode As String = WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("ProductCode").Value.ToString()
        ' If this work order has an SMT stage (02-SMT), the SMT traceability number must be created first.

        If Productcode.StartsWith("R01") Then
            If mySig.workOrderHasSmtStage(woId) AndAlso Not mySig.smtTraceabilityNumberExistsForWorkOrder(woNb) Then
                MsgBox("Still SMT traceability number is not created.", MsgBoxStyle.Information)
                Exit Sub
            End If
        End If

        If mySig.IsBackendTraceEnabledForWoId(CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value)) Then
            mySig.appendNewBackEndBom(CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("ProductID").Value), CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value))
        Else
            mySig.appendBackEndBom(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("ProductID").Value,
                                   CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value))
        End If


        ' Suffix products: the part that decides the serial suffix must have a row to scan, even
        ' though its BOM category keeps it out of the normal backend list.
        Try
            mySig.EnsureSerialSuffixTraceRows(woId, CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("ProductID").Value))
        Catch ex As Exception
            Logger.WriteException(ex.Message, "Could not add the serial-suffix part to backend trace of " & woNb)
            MsgBox("Could not add the serial-suffix part to backend trace of " & woNb & ": " & ex.Message, MsgBoxStyle.Exclamation)
        End Try

        Me.WorkOrderBackEndTraceTableAdapter.Fill(Me.DataSetPPC.WorkOrderBackEndTrace,
                                          WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value)
        btnCreateBackendTrace.Enabled = False
    End Sub

    Private Sub myScanner_ScanCompleted(ByVal ScannedStr As String) Handles myScanner.ScanCompleted
        If Me.WorkOrderBackEndTraceDataGridView.InvokeRequired = True Then
            Dim d As New SetTextCallback(AddressOf myScanner_ScanCompleted)
            Me.Invoke(d, New Object() {ScannedStr})
        Else
            ScannedStr = ScannedStr.Replace(vbCr, "").Replace(vbLf, "")
            markTraceability(ScannedStr)
        End If
    End Sub

    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtScanStr.TextLength > 0 Then
                txtScanStr.Text = UCase(txtScanStr.Text)
                markTraceability(txtScanStr.Text)
                txtScanStr.Text = ""
            End If
        End If
    End Sub

    Private Sub markTraceability(ByVal ScannedStr As String)

        Dim prdCode As String = mySig.getProductCodeForAWorkOrder(WorkOrderNo.ToString())

        Dim dgv As DataGridView = Me.WorkOrderBackEndTraceDataGridView
        'Datamatrix format =>
        '   0               1                   2           3                   4                   5                 6
        'PartNUmber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManfacturerPartNumber ! Qty
        Dim dmStrArr() As String 'Datamatrix scanning instead of individual bar code scanning -------------
        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
        If (dmStrArr(3) = "" Or dmStrArr(4) = "" Or dmStrArr(5) = "" Or dmStrArr(2) = "") Then
            MsgBox("Required Details Is Not Enough To Proceed Please Scan The Proper Data Matrix")
            Exit Sub
        End If

        Dim CPNCOunt As Integer
        Dim Datecounts As Integer

        Dim datecode = mySig.GetDateCodeForCPNMPN(dmStrArr(0), dmStrArr(5))
        CPNCOunt = mySig.GetMPNBlockDetails(dmStrArr(0), dmStrArr(5))
        Datecounts = mySig.GetMPNandDateCodeBlockDetails(dmStrArr(0), dmStrArr(5), dmStrArr(4))

        If Not String.IsNullOrEmpty(datecode) And Datecounts > 0 Then

            MsgBox(dmStrArr(5) & "MPN and DateCode " & dmStrArr(4) & " is blocked by Engineering")
            Exit Sub

        ElseIf CPNCOunt > 0 Then
            ' MsgBox(dmStrArr(5) & "MPN is blocked by Engineering")
            MsgBox(dmStrArr(5) & " MPN is blocked by Engineering " & mySig.GetMPNBlockReferenceDetails(dmStrArr(0), dmStrArr(5)))

            Exit Sub
        End If


        If UBound(dmStrArr) = 6 Or UBound(dmStrArr) = 10 Then
            Dim partNbLocated As Boolean = False
            Dim scannedPartNb As String = trimProjectPrefix(dmStrArr(0))
            'Dim scannedPartNb As String = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 3) 'Remove first 3 characters project prefix in BAAN part number
            'If Strings.Left(dmStrArr(0), 4) = "AE01" Then 'Remove first 4 characters project prefix for specific projects
            '    scannedPartNb = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 4)
            'End If
            If Not ((dmStrArr(4).Length = 4 Or dmStrArr(4).Length = 2 Or dmStrArr(4).Length = 6) And (IsNumeric(dmStrArr(4)) Or dmStrArr(4).ToUpper() = "CAPD" Or dmStrArr(4).ToUpper() = "MECH" Or dmStrArr(4).ToUpper() = "NA")) Then
                MsgBox("Date Code is not valid")
                Return
            End If
            If Not (Strings.Left(dmStrArr(3), 1) = "R" Or Strings.Left(dmStrArr(3), 3) = "EST") Then
                MsgBox("GRN Number is not valid")
                Exit Sub
            End If


            Dim flag As Integer = 0
            Dim projectCode As String = Strings.Left(prdCode.ToString(), 1)
            If projectCode.ToString() = "T" Or projectCode.ToString() = "R" Then
                If Not dmStrArr(4).ToUpper = "CAPD" Or dmStrArr(4).ToUpper() = "NA" Then 'Shelf life not applicable for customer approved products (concession note no. ) - 30/05/2017
                    If Not dmStrArr(4).ToUpper() = "MECH" Then
                        If Not dmStrArr(4).ToUpper() = "NA" Then
                            Dim partNb As String = dmStrArr(0)
                            Dim shelfLifeDays As Double = myBaan.getShelfLifeDays(partNb)
                            Logger.WriteEntry("Shelf life days for part number '" & partNb & "': " & shelfLifeDays)
                            If shelfLifeDays = -999 Then
                                Logger.WriteEntry("Shelf life data not found in LN for part number '" & partNb & "'")
                                MsgBox("Shelf life data not found in LN for part number '" & partNb & "'", MsgBoxStyle.Information)
                                Exit Sub
                            Else
                                If shelfLifeDays = -888 Then
                                    Logger.WriteEntry("Shelf life defined in BAAN as 'Not Applicable' for part number '" & partNb & "'")
                                    MsgBox("Shelf life defined in LN as 'Not Applicable' for part number '" & partNb & "'", MsgBoxStyle.Information)
                                    Exit Sub
                                Else 'shelf life applicable


                                    Dim mfrDc As String = dmStrArr(4)
                                    Dim Lot As String = dmStrArr(2)


                                    Dim LotExpirey As DataTable
                                    LotExpirey = myBaan.GetLotExpirey(partNb, Lot)
                                    Dim shelfLifeExpiryDate As Date = Now
                                    If LotExpirey.Rows.Count > 0 Then
                                        shelfLifeExpiryDate = LotExpirey.Rows(0)("LotDate")
                                        If shelfLifeExpiryDate = "1970-01-01 00:00:00.000" Then
                                            MsgBox("The scanned LOT: " & Lot & " Expiry Date is not available for this part in LN")
                                            Exit Sub
                                        End If
                                    Else
                                        MsgBox("The scanned LOT: " & Lot & " number is not available in LN", MsgBoxStyle.Information)
                                        Logger.WriteEntry("The scanned LOT:" & Lot & " number is not available for this part in LN ")
                                        Exit Sub
                                    End If

                                    If Now > shelfLifeExpiryDate Then
                                        Logger.WriteEntry("Part Number: " & partNb & "| LOT: " & Lot & " | EXpirey Date :" & shelfLifeExpiryDate & "")
                                        MsgBox("The scanned LOT: " & Lot & " is Expired for this part", MsgBoxStyle.Information)
                                        flag = 1
                                        GoTo ABC
                                        Exit Sub
                                    End If
ABC:
                                    If flag = 1 Then
                                        Dim extendedExpiryDate As Date = mySig.getShelfLifeConcessionExpiryDate(partNb, mfrDc)
                                        If extendedExpiryDate = Nothing Then
                                            Logger.WriteEntry("Extended expiry date not defined in Sigma for this part. Shelf life expired")
                                            flag = 1
                                            GoTo ED
                                            MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                            Exit Sub
                                        Else
                                            Logger.WriteEntry("Extended expiry date in Sigma: " & Format(extendedExpiryDate, "dd-MMM-yyyy"))
                                            If Now > extendedExpiryDate Then
                                                Logger.WriteEntry("Extended shelf life expired for this part")
                                                flag = 1
                                                GoTo ED
                                                MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                                Exit Sub
                                            End If
                                        End If
                                        'N01 Validation to check the extended expiry date is valid or not 
ED:
                                        If flag = 1 Then
                                            Dim ExtendedDate As DataTable = New DataTable()
                                            ExtendedDate = mySig.eSig_ExtendedExpiryDateValidation(partNb, prdCode.ToString(), mfrDc)
                                            If ExtendedDate.Rows.Count > 0 Then
                                                For Each Erow In ExtendedDate.Rows
                                                    If Not Erow("ConcessionExpiryDate") >= Now Then
                                                        Logger.WriteEntry("Extended shelf life expired for this part")
                                                        MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                                        Exit Sub
                                                    End If
                                                Next
                                            Else
                                                Logger.WriteEntry("Extended shelf life expired for this part")
                                                MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                                Exit Sub
                                            End If
                                        End If
                                    End If

                                    '                                        'N01 Validation Ends Here 
                                    '                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
                '' End If
                'End of shelf life validation --------

            End If
            'End of shelf life validation --------


            ' Rafael (R01) with new backend trace: a new reel may not be scanned in while an
            ' earlier reel of the same component still has stock. Elsewhere this is only a
            ' soft rule - esig_LinkNewBackendTraceForSerialNumber consumes reels FIFO and
            ' simply ignores a reel loaded early - but for R01 the reel on the bench and the
            ' reel in the system must not be allowed to diverge at all.
            ' Exempt when only updating an MSL closing time, which re-scans a loaded row.
            If Not chkUpdateMSLClosingTime.Checked AndAlso
               Prdcode IsNot Nothing AndAlso Prdcode.StartsWith("R01") AndAlso
               mySig.IsuseNewbackendtraceenabled(CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("ProductID").Value)) Then

                Dim reelState As DataTable = mySig.GetAllReelsWithConsumptionForWo(CInt(CurrentWorkOrderID))
                For Each dr As DataRow In reelState.Rows
                    If dr("ComponentPartNb").ToString() <> scannedPartNb Then Continue For
                    If IsDBNull(dr("LoadedQty")) Then Continue For        ' blank slot, not stock
                    ' Unknown ceiling (QtyPerBoard 0/NULL, common for consumables) - do not
                    ' lock on a figure that cannot be computed, or the reel could never be
                    ' replaced and the line would stop with no way forward.
                    If IsDBNull(dr("BoardCapacity")) Then Continue For

                    If Convert.ToInt32(dr("BoardsLinked")) < Convert.ToInt32(dr("BoardCapacity")) Then
                        MsgBox("Reel " & dr("GRN").ToString() & " (date code " & dr("DateCode").ToString() &
                               ") for component " & scannedPartNb & " has supplied " &
                               dr("BoardsLinked").ToString() & " of " & dr("BoardCapacity").ToString() &
                               " boards." & vbCrLf & vbCrLf &
                               "Consume it before scanning a new reel for this component.",
                               MsgBoxStyle.Exclamation, "Reel not yet consumed")
                        Exit Sub
                    End If
                Next
            End If

            ' Serial-suffix products: only the MPNs that have a suffix, and one MPN per work order.
            If Not chkUpdateMSLClosingTime.Checked AndAlso HasSerialSuffixRule(Prdcode) Then
                Dim suffixMpnError As String = mySig.ValidateSerialSuffixMpn(CurrentWorkOrderID, scannedPartNb, dmStrArr(5))
                If suffixMpnError <> "" Then
                    MsgBox(suffixMpnError, MsgBoxStyle.Exclamation, "MPN not allowed")
                    Exit Sub
                End If
            End If

            Logger.WriteEntry("Datamatrix scannedPartNb => " & scannedPartNb)
            For Each row As DataGridViewRow In dgv.Rows
                If (row.Cells("ComponentPartNumber").Value = scannedPartNb) And (TryCast(row.Cells("IgaReceiptNumber").Value, String) Is Nothing) Or
                  (chkUpdateMSLClosingTime.Checked = True And (row.Cells("ComponentPartNumber").Value = scannedPartNb) And (TryCast(row.Cells("IgaReceiptNumber").Value, String) IsNot Nothing)) Then
                    partNbLocated = True

                    Dim igaNb As String = TryCast(row.Cells("IgaReceiptNumber").Value, String)
                    If igaNb Is Nothing Then igaNb = ""
                    If igaNb = "" Then
#Region "MSL Tracking for Backend"
                        Dim BaanMSLComponent As DataTable = New DataTable()
                        Dim ScannedPart = dmStrArr(0)
                        Dim MPN = Trim(dmStrArr(5)).ToUpper()
                        'Dim QtyperBoard1 = row.Cells("QtyPerBoard").Value
                        'Dim SetNo1 = row.Cells("SetNumber").Value
                        Dim MSLRatings
                        BaanMSLComponent = myBaan.GetMSLComponents(ScannedPart.ToString())
                        If BaanMSLComponent.Rows.Count > 0 Then
                            Dim BaanMSLRating As DataTable = New DataTable()
                            BaanMSLRating = myBaan.GetMSLRatings(ScannedPart.ToString(), MPN.ToString())
                            If BaanMSLRating.Rows.Count > 0 Then
                                Try
                                    MSLRatings = BaanMSLRating.Rows(0)("MSLRatings").ToString()
                                    If MSLRatings <> "" Then
                                        ''Dim shelfLifePeriod = MSLRatings
                                        Dim MSLDuratuion As String
                                        If Not MSLRatings = "1" Then

                                            Select Case MSLRatings
                                                Case "1"
                                                    MSLDuratuion = "3650"
                                                Case "2" 'months
                                                    MSLDuratuion = "365"
                                                Case "2A" 'years
                                                    MSLDuratuion = "28"
                                                Case "3" 'not applicable
                                                    MSLDuratuion = "7"
                                                Case "4" 'years
                                                    MSLDuratuion = "3"
                                                Case "5" 'not applicable
                                                    MSLDuratuion = "2"
                                                Case "6" 'not applicable
                                                    MSLDuratuion = "Must Bake"
                                                Case Else
                                                    MSLDuratuion = "1"
                                            End Select

                                            row.Cells("MSLOpenDateTime").Value = Now
                                            row.Cells("MSLHours").Value = MSLDuratuion
                                            MsgBox("The component '" & ScannedPart & "' is a MSL component, which is having the MSL Rating '" & MSLRatings & "'. Component opening time has saved successfully.")

                                        End If
                                    Else
                                        MsgBox("MSL Rating is not defined in the LN, For scanned MPN '" & MPN & "'")
                                        Exit Sub
                                    End If
                                Catch ex As Exception
                                    MsgBox("MSL Rating is not defined in the LN, For scanned MPN '" & MPN & "'")
                                    Exit Sub
                                End Try
                            Else
                                MsgBox("The scanned MPN '" & MPN & "' is not available in LN for MSL Component '" & ScannedPart & "'")
                                Exit Sub
                            End If
                        End If
#End Region
                        dgv.CurrentCell = dgv("ComponentPartNumber", row.Index)
                        row.Cells("LotNumber").Value = dmStrArr(2)
                        row.Cells("IgaReceiptNumber").Value = dmStrArr(3)
                        row.Cells("SupplierLotNumber").Value = dmStrArr(1)
                        row.Cells("ManufacturerPartNo").Value = dmStrArr(5)
                        row.Cells("ManufacturerDateCode").Value = dmStrArr(4)
                        row.Cells("LoadedQty").Value = dmStrArr(6)
                        row.Cells("ScannedByOperator").Value = currentUserName
                        row.Cells("ScanDateTime").Value = Now

                        If Not IsDBNull(row.Cells("MSLOpenDateTime").Value) Then
                            Dim verifiedby = String.Empty
                            If Not Object.Equals(dgv.CurrentRow.Cells("IgaReceiptNumber").Value, DBNull.Value) Then
                                verifiedby = Convert.ToString(dgv.CurrentRow.Cells("IgaReceiptNumber").Value)
                            End If
                            If Not verifiedby.IsNullOrWhiteSpace() Then
                                'dgv.CurrentRow.Cells("LoadedQty").Value = CInt(ScannedStr)
                                'dgv.CurrentRow.Cells("OpenOperator").Value = currentUserName
                                'dgv.CurrentRow.Cells("OpenDateTime").Value = Now
                                Dim RequiredQty = WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderQty").Value * row.Cells("Quantity").Value
                                Dim LoadQty = dgv.CurrentRow.Cells("LoadedQty").Value
                                Dim Total = LoadQty - RequiredQty

                                If Total = 0 Then
                                    Dim AddHours As DateTime = Now.AddHours(5)
                                    dgv.CurrentRow.Cells("MSLCloseOperator").Value = currentUserName
                                    dgv.CurrentRow.Cells("MSLCloseDateTime").Value = AddHours
                                ElseIf Total < 0 Then
                                    Dim AddHours As DateTime = Now.AddHours(5)
                                    dgv.CurrentRow.Cells("MSLCloseOperator").Value = currentUserName
                                    dgv.CurrentRow.Cells("MSLCloseDateTime").Value = AddHours
                                End If
                            End If
                        End If
                    Else
                        If chkUpdateMSLClosingTime.Checked = True Then
                            If Not IsDBNull(row.Cells("MSLOpenDateTime").Value) Then
                                row.Cells("MSLCloseOperator").Value = currentUserName
                                row.Cells("MSLCloseDateTime").Value = Now
                                MsgBox("Closing time has updated for the MSL component.")
                                chkUpdateMSLClosingTime.Checked = False
                            Else
                                MsgBox("There is no opening time for the MSL Component")
                                chkUpdateMSLClosingTime.Checked = False
                                Exit Sub
                            End If
                        Else
                            row.DefaultCellStyle.BackColor = Color.LightGray
                            MsgBox("Backend traceability already done for this part number", MsgBoxStyle.Information)
                            Exit Sub
                        End If
                    End If

                End If
            Next
            If partNbLocated = False Then
                MsgBox("Component part number " & scannedPartNb & " not found or Traceability has already done for this part", MsgBoxStyle.Information)
                Exit Sub
            End If
            Me.WorkOrderBackEndTraceBindingSource.EndEdit()
            Me.WorkOrderBackEndTraceTableAdapter.Update(Me.DataSetPPC.WorkOrderBackEndTrace)
            ApplySerialSuffixIfReady()
            RefreshReelConsumption()
            Exit Sub
        End If 'End of datamatrix scanning -------------------

        If dgv.CurrentCell.OwningColumn.Name = "ComponentPartNumber" Then 'Individual bar code scanning -------------------
            Dim partNbLocated As Boolean = False
            Dim scannedPartNumber As String = trimProjectPrefix(ScannedStr)
            'Dim scannedPartNumber As String = Strings.Right(ScannedStr, ScannedStr.Length - 3) 'Remove first 3 characters project prefix
            'If Strings.Left(ScannedStr, 4) = "AE01" Then 'Remove first 4 characters project prefix for specific projects
            '    scannedPartNumber = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 4)
            'End If

            For Each row As DataGridViewRow In dgv.Rows
                If row.Cells("ComponentPartNumber").Value = scannedPartNumber Then
                    partNbLocated = True
                    dgv.CurrentCell = dgv("IgaReceiptNumber", row.Index)
                End If
            Next

            If partNbLocated = False Then
                MsgBox("Component part number " & scannedPartNumber & " not found", MsgBoxStyle.Information)
                Exit Sub
            End If

        ElseIf (dgv.CurrentCell.OwningColumn.Name = "IgaReceiptNumber") And (Strings.Left(ScannedStr, 1) = "R") Then
            dgv.CurrentRow.Cells("IgaReceiptNumber").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("LotNumber", dgv.CurrentRow.Index)

        ElseIf (dgv.CurrentCell.OwningColumn.Name = "LotNumber") And (Strings.Left(ScannedStr, 1) = "P") Then
            dgv.CurrentRow.Cells("LotNumber").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("SupplierLotNumber", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "SupplierLotNumber" Then
            dgv.CurrentRow.Cells("SupplierLotNumber").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("ManufacturerPartNo", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "ManufacturerPartNo" Then
            If HasSerialSuffixRule(Prdcode) Then
                Dim currentRowView As DataRowView = TryCast(dgv.CurrentRow.DataBoundItem, DataRowView)
                Dim currentPartId As Long = 0
                If currentRowView IsNot Nothing AndAlso Not IsDBNull(currentRowView("WorkOrderBackEndPartID")) Then
                    currentPartId = CLng(currentRowView("WorkOrderBackEndPartID"))
                End If
                Dim suffixMpnError As String = mySig.ValidateSerialSuffixMpn(CurrentWorkOrderID,
                                                   TryCast(dgv.CurrentRow.Cells("ComponentPartNumber").Value, String), ScannedStr, currentPartId)
                If suffixMpnError <> "" Then
                    MsgBox(suffixMpnError, MsgBoxStyle.Exclamation, "MPN not allowed")
                    Exit Sub
                End If
            End If
            dgv.CurrentRow.Cells("ManufacturerPartNo").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("ManufacturerDateCode", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "ManufacturerDateCode" Then
            dgv.CurrentRow.Cells("ManufacturerDateCode").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("LoadedQty", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "LoadedQty" Then

            If Not IsDBNull(dgv.CurrentRow.Cells("MSLOpenDateTime").Value) Then
                Dim verifiedby = String.Empty
                If Not Object.Equals(dgv.CurrentRow.Cells("IgaReceiptNumber").Value, DBNull.Value) Then
                    verifiedby = Convert.ToString(dgv.CurrentRow.Cells("IgaReceiptNumber").Value)
                End If
                If Not verifiedby.IsNullOrWhiteSpace() Then
                    'dgv.CurrentRow.Cells("LoadedQty").Value = CInt(ScannedStr)
                    'dgv.CurrentRow.Cells("OpenOperator").Value = currentUserName
                    'dgv.CurrentRow.Cells("OpenDateTime").Value = Now
                    Dim RequiredQty = WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderQty").Value * dgv.CurrentRow.Cells("Quantity").Value
                    Dim LoadQty = dgv.CurrentRow.Cells("LoadedQty").Value
                    Dim Total = LoadQty - RequiredQty

                    If Total = 0 Then
                        Dim AddHours As DateTime = Now.AddHours(5)
                        dgv.CurrentRow.Cells("MSLCloseOperator").Value = currentUserName
                        dgv.CurrentRow.Cells("MSLCloseDateTime").Value = AddHours
                    ElseIf Total < 0 Then
                        Dim AddHours As DateTime = Now.AddHours(5)
                        dgv.CurrentRow.Cells("MSLCloseOperator").Value = currentUserName
                        dgv.CurrentRow.Cells("MSLCloseDateTime").Value = AddHours
                    End If
                End If
            End If

            dgv.CurrentRow.Cells("LoadedQty").Value = CInt(ScannedStr)
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("ComponentPartNumber", dgv.CurrentRow.Index)

        End If 'End of individual bar code scanning -------------------

        Me.WorkOrderBackEndTraceBindingSource.EndEdit()
        Me.WorkOrderBackEndTraceTableAdapter.Update(Me.DataSetPPC.WorkOrderBackEndTrace)
        ApplySerialSuffixIfReady()
        RefreshReelConsumption()

    End Sub

    Private Sub WorkOrderBackEndTraceDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderBackEndTraceDataGridView.CellEndEdit
        ' Sig_Admin enters corrections on behalf of the actual line operator - do not overwrite
        ' whatever Operator/ScanDateTime they've typed in with the admin's own login/Now.
        If Not currentUserDbRoles.Contains("Sig_Admin") Then
            WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("ScanDateTime").Value = Now
        End If

        If WorkOrderBackEndTraceDataGridView.CurrentCell.OwningColumn.Name = "LoadedQty" Then

            If Not IsDBNull(WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("MSLOpenDateTime").Value) Then
                Dim verifiedby = String.Empty
                If Not Object.Equals(WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("IgaReceiptNumber").Value, DBNull.Value) Then
                    verifiedby = Convert.ToString(WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("IgaReceiptNumber").Value)
                End If
                If Not verifiedby.IsNullOrWhiteSpace() Then
                    'dgv.CurrentRow.Cells("LoadedQty").Value = CInt(ScannedStr)
                    'dgv.CurrentRow.Cells("OpenOperator").Value = currentUserName
                    'dgv.CurrentRow.Cells("OpenDateTime").Value = Now
                    Dim RequiredQty = WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderQty").Value * WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("Quantity").Value
                    Dim LoadQty = WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("LoadedQty").Value
                    Dim Total = LoadQty - RequiredQty

                    If Total = 0 Then
                        Dim AddHours As DateTime = Now.AddHours(5)
                        WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("MSLCloseOperator").Value = currentUserName
                        WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("MSLCloseDateTime").Value = AddHours
                    ElseIf Total < 0 Then
                        Dim AddHours As DateTime = Now.AddHours(5)
                        WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("MSLCloseOperator").Value = currentUserName
                        WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("MSLCloseDateTime").Value = AddHours
                    End If
                End If
            End If

        End If

    End Sub

    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        Dim bs As New BindingSource
        bs = Me.WorkOrderListForBackEndTraceBindingSource
        Dim dgv As DataGridView = Me.WorkOrderListForBackEndTraceDataGridView
        If dgv.RowCount = 0 Then Exit Sub

        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

        If filterTxt.Length = 0 Then
            filterTxt = "("
        Else
            filterTxt = filterTxt & " AND ("
        End If

        Dim splitArr() As String = Split(txtFilter.Text, ";")
        For i = 0 To UBound(splitArr)
            If col.ValueType.ToString.Contains("String") Then
                filterTxt = filterTxt & col.DataPropertyName.ToString & " LIKE '%" & splitArr(i) & "%' OR "
            Else
                filterTxt = filterTxt & col.DataPropertyName.ToString & " = " & splitArr(i) & " OR "
            End If
        Next
        filterTxt = filterTxt.Remove(filterTxt.Length - 4) & ")"

        Logger.WriteEntry("Filter string => " & filterTxt)

        bs.Filter = filterTxt
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        Dim bs As New BindingSource
        bs = Me.WorkOrderListForBackEndTraceBindingSource
        bs.RemoveFilter()
        filterTxt = ""
        txtFilter.Text = ""
        Me.Refresh()
    End Sub

    Private Sub LnkBackendTraceReport_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkBackendTraceReport.LinkClicked
        Dim RptPathStr As String
        RptPathStr = "http://centumts2012/ReportServer/Pages/ReportViewer.aspx?/EMS/Backend Traceability&WorkOrderNumber=" & WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderNumber").Value & "&rs:ParameterLanguage="
        System.Diagnostics.Process.Start(RptPathStr)
    End Sub

    Private Sub btnAddNewCpn_Click(sender As Object, e As EventArgs) Handles btnAddNewCpn.Click
        If CurrentWorkOrderID = 0 Then
            MsgBox("Select a work order first.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim cpn As String = InputBox("Component Part Number:", "Add New Component")
        If cpn.Trim() = "" Then Return

        Dim description As String = InputBox("Component Description:", "Add New Component")
        Dim package As String = InputBox("Package:", "Add New Component")
        Dim location As String = InputBox("Component Location:", "Add New Component")

        Dim qtyStr As String = InputBox("Quantity:", "Add New Component")
        Dim qty As Double
        If Not Double.TryParse(qtyStr, qty) Then
            MsgBox("Enter a valid quantity.", MsgBoxStyle.Exclamation)
            Return
        End If

        mySig.AddWorkOrderBackEndTraceItemManually(CInt(CurrentWorkOrderID), cpn.Trim(), description.Trim(), package.Trim(), location.Trim(), qty)
        Me.WorkOrderBackEndTraceTableAdapter.Fill(Me.DataSetPPC.WorkOrderBackEndTrace, CInt(CurrentWorkOrderID))
        RefreshReelConsumption()
        MsgBox("Component added.", MsgBoxStyle.Information)
    End Sub

    Private Sub btnDeleteSelectedCpn_Click(sender As Object, e As EventArgs) Handles btnDeleteSelectedCpn.Click
        If WorkOrderBackEndTraceDataGridView.SelectedRows.Count = 0 Then
            MsgBox("Select one or more rows first.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim ids As New List(Of Integer)
        Dim cpns As New List(Of String)
        For Each row As DataGridViewRow In WorkOrderBackEndTraceDataGridView.SelectedRows
            Dim rowView As DataRowView = TryCast(row.DataBoundItem, DataRowView)
            If rowView Is Nothing Then Continue For
            ids.Add(CInt(rowView("WorkOrderBackEndPartID")))
            cpns.Add(Convert.ToString(rowView("ComponentPartNb")))
        Next

        If ids.Count = 0 Then Return

        If MsgBox("Delete " & ids.Count & " selected component(s) (" & String.Join(", ", cpns) & ")? This only works for rows with no reel scanned yet.",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question) <> MsgBoxResult.Yes Then Return

        Dim errMsg As String = ""
        Dim deleted As Integer = mySig.DeleteWorkOrderBackEndTraceItemsIfUnscanned(ids, errMsg)
        If errMsg <> "" Then
            MsgBox("Delete failed: " & errMsg, MsgBoxStyle.Critical)
        Else
            Me.WorkOrderBackEndTraceTableAdapter.Fill(Me.DataSetPPC.WorkOrderBackEndTrace, CInt(CurrentWorkOrderID))
            RefreshReelConsumption()
            MsgBox(deleted & " of " & ids.Count & " component(s) deleted. " & (ids.Count - deleted) & " were skipped because they already have Lot/IGA Receipt data scanned.", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub AddNew_Click(sender As Object, e As EventArgs) Handles AddNew.Click
        Dim Header As DataGridView = WorkOrderBackEndTraceDataGridView
        Dim CPN As String = TryCast(Header.CurrentRow.Cells("ComponentPartNumber").Value, String)
        Dim Desc As String = TryCast(Header.CurrentRow.Cells("DataGridViewTextBoxColumn12").Value, String)
        Dim Package As String = TryCast(Header.CurrentRow.Cells("DataGridViewTextBoxColumn13").Value, String)
        Dim Loc As String = TryCast(Header.CurrentRow.Cells("DataGridViewTextBoxColumn14").Value, String)
        Dim Qty As String = CLng(Header.CurrentRow.Cells("Quantity").Value)
        Dim WorKorderID = CLng(WorkOrderListForBackEndTraceDataGridView.CurrentRow.Cells("WorkOrderID").Value)

        If mySig.HasUnscannedReelSlot(CInt(WorKorderID), CPN) Then
            MsgBox("An unscanned reel slot already exists for component " & CPN &
                   ". Scan that reel before adding another.", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim SetNo As DataTable
        SetNo = mySig.GetSetNo(WorKorderID)
        Dim SetNumber = SetNo.Rows(0)("SetNo") + 1

        'If touchup.Rows.Count > 0 Then
        '    If touchup.Rows(0)("InDateTime").ToString() <> "" Then
        '        Dim TouchUpStagIn As DateTime = touchup.Rows(0)("InDateTime")
        '        Dim TouchUpExpiryDate As DateTime = TouchUpStagIn.AddMinutes(30)
        '        If Not TouchUpExpiryDate.Subtract(Now).TotalMinutes > 0 Then
        '            BackColor = Color.Red

        '            BackColor = SystemColors.Control
        '            txtSerialNb.Clear()
        '            Exit Sub
        '        End If
        '    End If
        'End If
        'End If

        Me.WorkOrderBackEndTraceBindingSource.AddNew()
        Header.CurrentRow.Cells("SetNo").Value = SetNumber
        Header.CurrentRow.Cells("DataGridViewTextBoxColumn1").Value = WorKorderID
        Header.CurrentRow.Cells("ComponentPartNumber").Value = CPN
        Header.CurrentRow.Cells("DataGridViewTextBoxColumn12").Value = Desc
        Header.CurrentRow.Cells("DataGridViewTextBoxColumn13").Value = Package
        Header.CurrentRow.Cells("DataGridViewTextBoxColumn14").Value = Loc
        Header.CurrentRow.Cells("Quantity").Value = Qty
        'ComponentPartNb
        'WorkOrderBackEndTraceDataGridView.CurrentRow.Cells("STNo").Value = GetNewSTNumber()
        'StockTrasferHeaderDataGridView.CurrentRow.Cells("Initiator").Value = CurrenuserName1
        'StockTrasferHeaderDataGridView.CurrentRow.Cells("STRequestedDate").Value = Now
        saveData()
        RefreshReelConsumption()
    End Sub


End Class