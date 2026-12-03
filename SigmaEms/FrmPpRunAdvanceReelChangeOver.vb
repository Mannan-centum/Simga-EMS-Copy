Public Class FrmPpRunAdvanceReelChangeOver

    Dim mySig As New SigmaDataHandler
    Dim myBaan As New baanLiveDbHandler
    Public RunID As Integer = 0
    Public TraceabilityNumber As Integer = 0
    Public WorkOrderQty As Integer = 0
    Public PCBAPartNumber As String = ""
    Public BinCode As String = ""
    Public WorkOrderNumber As String = ""
    Dim infoForVarificationPanel As String = ""
    Private lastKeystrokeTime As DateTime
    Private isScannerInput As Boolean
    Private Sub PP_RunItems_AdvanceBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
        Me.Validate()
        Me.PP_RunItems_AdvanceBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetPp)

    End Sub

    Private Sub FrmPpRunAdvanceReelChangeOver_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPp.PP_RunItems_Advance' table. You can move, or remove it, as needed.
        Me.PP_RunItems_AdvanceTableAdapter.Fill(Me.DataSetPp.PP_RunItems_Advance, RunID)
        TraceabilityNumberTextBox.Text = TraceabilityNumber
        PcbaPartNumberTextBox.Text = PCBAPartNumber
        txtBinCode.Text = BinCode
        PanelVarifyReelChange.Visible = False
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

        Dim dgv As DataGridView = Me.PP_RunItems_AdvanceDataGridView
        Dim projectCode As String = Strings.Left(PcbaPartNumberTextBox.Text, 3)

        'Datamatrix scanning instead of individual bar code scanning -------------
        'Datamatrix format =>
        '   0               1                   2           3                   4                   5                 6
        'PartNUmber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManfacturerPartNumber ! Qty

        Dim dmStrArr() As String
        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
        If UBound(dmStrArr) = 6 Or UBound(dmStrArr) = 10 Then
            Dim partNbLocated As Boolean = False
            Dim scannedPartNb As String = trimProjectPrefix(dmStrArr(0))
            'Dim scannedPartNb As String = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 3) 'Remove first 3 characters project prefix in BAAN part number
            'If Strings.Left(dmStrArr(0), 4) = "AE01" Then 'Remove first 4 characters project prefix for specific projects
            '    scannedPartNb = Strings.Right(dmStrArr(0), dmStrArr(0).Length - 4)
            'End If


            Dim CPNCOunt As Integer
            Dim Datecounts As Integer

            Dim datecode = mySig.GetDateCodeForCPNMPN(dmStrArr(0), dmStrArr(5))
            CPNCOunt = mySig.GetMPNBlockDetails(dmStrArr(0), dmStrArr(5))
            Datecounts = mySig.GetMPNandDateCodeBlockDetails(dmStrArr(0), dmStrArr(5), dmStrArr(4))

            If txtBinCode.Text <> "" Then
                If scannedPartNb.ToLower.Contains("AD4AS300582".ToLower) OrElse scannedPartNb.ToLower.Contains("AD4AS300576".ToLower) Then
                    If Not scannedPartNb.ToLower.Contains(txtBinCode.Text.ToLower) Then
                        MsgBox(scannedPartNb & " Is not Having Same Bin Code")
                        Exit Sub
                    End If
                End If
            End If

            If Datecounts > 0 Then

                MsgBox(dmStrArr(5) & "MPN and DateCode " & dmStrArr(4) & " is blocked by Engineering")
                Exit Sub

            ElseIf CPNCOunt > 0 Then
                ' MsgBox(dmStrArr(5) & "MPN is blocked by Engineering")
                MsgBox(dmStrArr(5) & " MPN is blocked by Engineering " & mySig.GetMPNBlockReferenceDetails(dmStrArr(0), dmStrArr(5)))

                Exit Sub
            End If

            If (PcbaPartNumberTextBox.Text.Contains("ASOC170012000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170002000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170003000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170004000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170005000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170008000") Or
            PcbaPartNumberTextBox.Text.Contains("ASOC170009000") Or
            PcbaPartNumberTextBox.Text.Contains("ASOC170010000") Or PcbaPartNumberTextBox.Text.Contains("ASOC170011000")) Then
                Dim checkBincode = mySig.GetFirstScanedBinCodeforaTraceability(dmStrArr(0), RunID)
                If checkBincode IsNot DBNull.Value AndAlso checkBincode IsNot Nothing Then
                    If checkBincode <> dmStrArr(5) Then
                        MsgBox("Scanned Bin Code do not match")
                        Exit Sub
                    End If
                End If
            End If


            If Not (dmStrArr(4).Length = 4 And (IsNumeric(dmStrArr(4)) Or dmStrArr(4).ToUpper() = "CAPD" Or dmStrArr(4).ToUpper() = "MECH") Or dmStrArr(4).Length = 6) Then
                MsgBox("Date Code is not valid")
                Return
            End If
            If Not (Strings.Left(dmStrArr(3), 1) = "R" Or Strings.Left(dmStrArr(3), 3) = "EST") Then
                MsgBox("GRN Number is not valid")
                Exit Sub
            End If

            If PcbaPartNumberTextBox.Text.StartsWith("R01") Then
                If (dmStrArr(3) = "" Or dmStrArr(4) = "" Or dmStrArr(5) = "" Or dmStrArr(2) = "") Then
                    MsgBox("Required Details Is Not Enough To Proceed Please Scan The Proper Data Matrix")
                    Exit Sub
                End If
            End If
            Dim flag As Integer = 0

            For Each row As DataGridViewRow In dgv.Rows
                If (UCase(row.Cells("ComponentPartNumber").Value) = scannedPartNb) And (row.Cells("ReelChanged").Value <> True) Then
                    partNbLocated = True
                    dgv.CurrentCell = dgv("ComponentPartNumber", row.Index)

#Region "MSL Tracking"
                    Dim BaanMSLComponent As DataTable = New DataTable()
                    Dim ScannedPart = dmStrArr(0)
                    Dim MPN = Trim(dmStrArr(5)).ToUpper()
                    Dim QtyperBoard1 = row.Cells("QtyPerBoard").Value
                    Dim SetNo1 = row.Cells("SetNumber").Value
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
                                        MsgBox("The component '" & ScannedPart & "' is a MSL component, which is having the MSL Rating '" & MSLRatings & "' . To proceed with MSL Component TrackinG, Please enter the Opening time and Closing time.")
                                        Dim obj As New FrmPpRunMSLComponent
                                        obj.PartNb = ScannedPart
                                        obj.Shelflife = MSLRatings
                                        obj.TreaceabilityNb = TraceabilityNumberTextBox.Text
                                        obj.WorkOrder = WorkOrderNumber
                                        obj.MSLDuration = MSLDuratuion
                                        obj.MSLQtyPerBoard = QtyperBoard1
                                        obj.WorkOrderQty = WorkOrderQty
                                        obj.SetNum = SetNo1
                                        Dim MSL As DataTable = New DataTable()
                                        MSL = mySig.GetMSL(dmStrArr(0).ToString(), TraceabilityNumberTextBox.Text.ToString(), SetNo1.ToString())
                                        If MSL.Rows.Count = 0 Then
                                            obj.Show()
                                            MsgBox("Please sacn the part number in MSL Tracking", MsgBoxStyle.Information)
                                            Exit Sub
                                        End If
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
                    'Shelf life validation 03/03/2017 --------
                    'If projectCode = "T" Or projectCode = "R" Then
                    If Not dmStrArr(4).ToUpper = "CAPD" Then 'Shelf life not applicable for customer approved products (concession note no. ) - 30/05/2017
                        Dim LotExpirey As DataTable
                        Dim partNb As String = dmStrArr(0)
                        Dim mfrDc As String = dmStrArr(4)
                        Dim Lot As String = dmStrArr(2)
                        LotExpirey = myBaan.GetLotExpirey(partNb, Lot)
                        If LotExpirey.Rows.Count > 0 Then
                            'Dim cert = LotExpirey.Rows(0)("t_cert")
                            'If Not cert = "CAPD" Then
                            Dim shelfLifeDays As Double = myBaan.getShelfLifeDays(partNb)
                            Logger.WriteEntry("Shelf life days for part number '" & partNb & "': " & shelfLifeDays)
                            If shelfLifeDays = -999 Then
                                Logger.WriteEntry("Shelf life data not found in LN for part number '" & partNb & "'")
                                MsgBox("Shelf life data not found in LN for part number '" & partNb & "'", MsgBoxStyle.Information)
                                Exit Sub
                            Else
                                If shelfLifeDays = -888 Then
                                    Logger.WriteEntry("Shelf life defined in LN as 'Not Applicable' for part number '" & partNb & "'")
                                    MsgBox("Shelf life defined in LN as 'Not Applicable' for part number '" & partNb & "'", MsgBoxStyle.Information)
                                    Exit Sub
                                Else 'shelf life applicable
                                    LotExpirey = myBaan.GetLotExpirey(partNb, Lot)
                                    Dim shelfLifeExpiryDate As Date = Now
                                    If LotExpirey.Rows.Count > 0 Then
                                        shelfLifeExpiryDate = LotExpirey.Rows(0)("LotDate")
                                        If shelfLifeExpiryDate = "1970-01-01 00:00:00.000" Then
                                            MsgBox("The scanned LOT: " & Lot & " Expirey Date is not available for this part in LN")
                                            Exit Sub
                                        End If
                                    Else
                                        MsgBox("The scanned LOT: " & Lot & " number is not available in LN", MsgBoxStyle.Information)
                                        Logger.WriteEntry("The scanned LOT:" & Lot & " number is not available for this part in LN ")
                                        Exit Sub
                                    End If

                                    If Now > shelfLifeExpiryDate Then
                                        Logger.WriteEntry("Part Number: " & partNb & "| LOT: " & Lot & " | EXpirey Date :" & shelfLifeExpiryDate & "")
                                        ''MsgBox("The scanned LOT: " & Lot & " is Expired for this part", MsgBoxStyle.Information)
                                        flag = 1
                                        GoTo ABC
                                        Exit Sub
                                    End If

                                    'Dim mfrDate As Date = CDate("20" & Strings.Left(mfrDc, 2) & "-01-01").AddDays(CInt(Strings.Right(mfrDc, 2)) * 7)
                                    'Dim shelfLifeExpiryDate As Date = mfrDate.AddDays(shelfLifeDays)
                                    'Logger.WriteEntry("Manufacturer date code: " & mfrDc & " | Manufacturing Date: " & mfrDate & " | Shelf Life Days: " & shelfLifeDays & " | Shelf Life Expiry Date: " & shelfLifeExpiryDate)
                                    '                                    If Now > shelfLifeExpiryDate Then
                                    '                                        Logger.WriteEntry("Shelf life expired for this part. Checking Sigma component master for extended expiry date . . .")
ABC:
                                    If flag = 1 Then
                                        Dim extendedExpiryDate As Date = mySig.getShelfLifeConcessionExpiryDate(partNb, mfrDc)
                                        If extendedExpiryDate = Nothing Then
                                            Logger.WriteEntry("Extended expiry date not defined in Sigma for this part. Shelf life expired")
                                            flag = 1
                                            GoTo ED
                                            Logger.WriteEntry("Skipping My GOTO PartNo=" + partNb + "")
                                            MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                            Exit Sub
                                        Else
                                            Logger.WriteEntry("Extended expiry date in Sigma: " & Format(extendedExpiryDate, "dd-MMM-yyyy"))
                                            If Now > extendedExpiryDate Then
                                                Logger.WriteEntry("Extended shelf life expired for this part")
                                                flag = 1
                                                GoTo ED
                                                Logger.WriteEntry("Skipping My GOTO PartNo=" + partNb + "")
                                                MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                                Exit Sub
                                            End If
                                        End If
                                    End If 'N01 Validation to check the extended expiry date is valid or not 
ED:
                                    If flag = 1 Then
                                        Dim ExtendedDate As DataTable = New DataTable()
                                        ExtendedDate = mySig.eSig_ExtendedExpiryDateValidation(partNb, PcbaPartNumberTextBox.Text.Trim(), dmStrArr(4))
                                        Logger.WriteEntry("Flag=1 Before Execute Query PartNo=" + partNb.ToString() + " PcbaPartNo =" + PcbaPartNumberTextBox.Text.Trim() + " DateCode=" + dmStrArr(4) + " ")
                                        If ExtendedDate.Rows.Count > 0 Then
                                            Logger.WriteEntry("ExtendedDate count is greater then 0 but not entering if condition")
                                            For Each Erow In ExtendedDate.Rows
                                                If Not Erow("ConcessionExpiryDate") >= Now Then
                                                    Logger.WriteEntry("Extended shelf life expired for this part....Exteded Date=" + Erow("ConcessionExpiryDate").ToString() + " is less then Today Date=" + Now.ToString() + "")
                                                    MsgBox("Extended Date Code expired for this part", MsgBoxStyle.Information)
                                                    Exit Sub
                                                End If
                                            Next
                                        Else
                                            Logger.WriteEntry("Extended shelf life expired for this part")
                                            Logger.WriteEntry("Flag=1 No extended date is declared for this part no")
                                            MsgBox("Shelf life expired for this part", MsgBoxStyle.Information)
                                            Exit Sub
                                        End If
                                    End If
                                    'N01 Validation Ends Here 
                                    'End If
                                    'End If
                                End If
                            End If
                        Else
                            MsgBox("The scanned LOT: " & Lot & " number is not available in LN", MsgBoxStyle.Information)
                            Logger.WriteEntry("The scanned LOT:" & Lot & " number is not available for this part in LN ")
                            Exit Sub
                        End If
                    End If
                    '  End If
                    'End of shelf life validation --------


                    Dim igaNb As String = TryCast(row.Cells("IgaReceiptNumber").Value, String)
                    If igaNb Is Nothing Then igaNb = ""
                    If igaNb = "" Then

                        'If projectCode = "T" Then

                        '    Dim dateCodeCount = ValiadteDateCodesRepetition(scannedPartNb, dmStrArr(4))

                        '    If Not dateCodeCount = 1 Then
                        '        MsgBox($"You can't use more than {dateCodeCount} different datecodes in same build")
                        '        Return
                        '    End If
                        'End If

                        If Not dmStrArr(5).IsNullOrWhiteSpace() Then
                            Dim bodyMark = myBaan.GetBodyMark(dmStrArr(5), dmStrArr(0)).Trim()

                            If Not bodyMark.IsNullOrWhiteSpace() Then
                                row.Cells("BodyMark").Value = bodyMark
                            End If
                        End If


                        'Get Component Baking Data

                        'If mySig.IsComponentBaked(WorkOrderNumberMaskedTextBox.Text,) Then

                        'End If

                        row.Cells("LotNumber").Value = dmStrArr(2)
                        row.Cells("IgaReceiptNumber").Value = dmStrArr(3)
                        row.Cells("SupplierLotNumber").Value = dmStrArr(1)
                        row.Cells("ManufacturerPartNo").Value = dmStrArr(5)
                        row.Cells("ManufacturerDateCode").Value = dmStrArr(4)
                        row.Cells("ScannedByOperator").Value = currentUserName
                        row.Cells("ScanDateTime").Value = Now
                        dgv.CurrentCell = dgv("LoadedQty", dgv.CurrentRow.Index)

                    Else
                        dgv.CurrentRow.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray
                        MsgBox("Traceability already created for this part number", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                End If
            Next
            If partNbLocated = False Then
                MsgBox("Component part number " & scannedPartNb & " not found", MsgBoxStyle.Information)
                Exit Sub
            End If
            Me.PP_RunItems_AdvanceBindingSource.EndEdit()
            Me.PP_RunItems_AdvanceTableAdapter.Update(Me.DataSetPp.PP_RunItems_Advance)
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
                If (UCase(row.Cells("ComponentPartNumber").Value) = scannedPartNumber) And (row.Cells("ReelChanged").Value <> True) Then
                    partNbLocated = True
                    dgv.CurrentCell = dgv("IgaReceiptNumber", row.Index)
                End If
            Next
            If partNbLocated = False Then
                MsgBox("Component part number " & scannedPartNumber & " not found", MsgBoxStyle.Information)
                Exit Sub
            End If

        ElseIf (dgv.CurrentCell.OwningColumn.Name = "IgaReceiptNumber") And ((Strings.Left(ScannedStr, 1) = "R") Or (Strings.Left(ScannedStr, 3) = "EST")) Then
            If projectCode = "T" Or projectCode = "R" Then
                'Do not update GRN number for D&A projects. Should be scanned only through datamatrix to validate shelf life
            Else
                dgv.CurrentRow.Cells("IgaReceiptNumber").Value = ScannedStr
                dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
                dgv.CurrentRow.Cells("ScanDateTime").Value = Now
                dgv.CurrentCell = dgv("LotNumber", dgv.CurrentRow.Index)
            End If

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
            dgv.CurrentRow.Cells("ManufacturerPartNo").Value = ScannedStr
            dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
            dgv.CurrentRow.Cells("ScanDateTime").Value = Now
            dgv.CurrentCell = dgv("ManufacturerDateCode", dgv.CurrentRow.Index)

        ElseIf dgv.CurrentCell.OwningColumn.Name = "ManufacturerDateCode" Then
            If projectCode = "T" Or projectCode = "R" Then
                'Do not update manufacturer date code for D&A projects. Should be scanned only through datamatrix to validate shelf life
            Else
                If Not (ScannedStr.Length = 4 And
                            (IsNumeric(ScannedStr) Or ScannedStr.ToUpper() = "CAPD")) Then

                    MsgBox("Date Code is not valid")
                    Return
                End If

                dgv.CurrentRow.Cells("ManufacturerDateCode").Value = ScannedStr
                dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
                dgv.CurrentRow.Cells("ScanDateTime").Value = Now
                dgv.CurrentCell = dgv("LoadedQty", dgv.CurrentRow.Index)

                'End If
            End If

        ElseIf (dgv.CurrentCell.OwningColumn.Name = "LoadedQty") And (IsNumeric(ScannedStr)) Then
            Dim verifiedby = String.Empty

            If Not Object.Equals(dgv.CurrentRow.Cells("VerifiedBy").Value, DBNull.Value) Then
                verifiedby = Convert.ToString(dgv.CurrentRow.Cells("VerifiedBy").Value)
            End If

            If verifiedby.IsNullOrWhiteSpace() Then
                dgv.CurrentRow.Cells("LoadedQty").Value = CInt(ScannedStr)
                dgv.CurrentRow.Cells("BalanceQty").Value = CInt(ScannedStr)
                dgv.CurrentRow.Cells("ScannedByOperator").Value = currentUserName
                dgv.CurrentRow.Cells("ScanDateTime").Value = Now
                dgv.CurrentCell = dgv("ComponentPartNumber", dgv.CurrentRow.Index)

                CheckForReelQuantityAndUpdateForCommonFeederSetup(dgv.CurrentRow, Convert.ToInt32(ScannedStr))
            End If

        End If 'End of individual bar code scanning -------------------

        Me.PP_RunItems_AdvanceBindingSource.EndEdit()
        Me.PP_RunItems_AdvanceTableAdapter.Update(Me.DataSetPp.PP_RunItems_Advance)

    End Sub
    Private Sub CheckForReelQuantityAndUpdateForCommonFeederSetup(dataRow As DataGridViewRow, scannedQty As Integer)
        Dim cpn = Convert.ToString(dataRow.Cells("ComponentPartNumber").Value)
        If mySig.IsCommonFeederSetupAvailable(cpn, WorkOrderNumber) Then

            Dim anothertraceabilityNumber = mySig.GetAnotherTraceabilityNumber(WorkOrderNumber, TraceabilityNumberTextBox.Text)

            If Not anothertraceabilityNumber.IsNullOrWhiteSpace() Then

                Dim loadedQty = mySig.GetLoadedQtyForCommonFeederSetup(cpn, TraceabilityNumberTextBox.Text)

                Dim requiredQty = Convert.ToInt32(dataRow.Cells("QtyPerBoard").Value) * Convert.ToInt32(WorkOrderQty)

                Dim totalQty = loadedQty + scannedQty

                Dim balanceQty = totalQty - requiredQty

                Dim excessQty = Math.Truncate(balanceQty - (balanceQty * 3) / 100)

                If excessQty > 0 Then

                    Dim anotherCpnId = mySig.GetAnotherCpnAvailableForFillingDataForCommonFeederSetup(cpn, anothertraceabilityNumber)
                    If anotherCpnId <> 0 Then
                        mySig.UpdateComponentTraceabilityForCommonFeederSetup(anotherCpnId, dataRow.Cells("IgaReceiptNumber").Value, dataRow.Cells("LotNumber").Value, dataRow.Cells("SupplierLotNumber").Value,
                                                                              dataRow.Cells("ManufacturerPartNo").Value, dataRow.Cells("ManufacturerDateCode").Value, excessQty, excessQty)
                    End If
                End If
            End If
        End If
    End Sub
    Private holdforvarification As Boolean = False
    Private CurrentRowIndex As Integer = 0
    Dim selectedforreelchange As Boolean = False
    Private Sub btnLoadingVerify_Click(sender As Object, e As EventArgs) Handles btnLoadingVerify.Click
        selectedforreelchange = False
        For Each row In PP_RunItems_AdvanceDataGridView.Rows
            If Not isNull(row.Cells("VerifiedBy").Value) Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
            End If
        Next
        StartOrResumeLoop()


    End Sub
    Dim rowforverification
    Private Sub StartOrResumeLoop()
        For i As Integer = CurrentRowIndex To PP_RunItems_AdvanceDataGridView.Rows.Count - 1
            If holdforvarification Then
                ' Update the current row index and exit the loop
                CurrentRowIndex = i
                Exit For
            End If
            If isNull(PP_RunItems_AdvanceDataGridView.Rows(i).Cells("VerifiedBy").Value) Then
                PanelVarifyReelChange.Visible = True
                Dim crow As DataGridViewRow = PP_RunItems_AdvanceDataGridView.Rows(i)
                rowforverification = crow
                infoForVarificationPanel = crow.Cells("ComponentPartNumber").Value & "@" & crow.Cells("FeederPosition").Value
                txtCPNForVArification.Text = infoForVarificationPanel.Split("@"c)(0)
                txtFeederPosForVarification.Text = infoForVarificationPanel.Split("@"c)(1)
                txtFeederPosForVarification.Text = txtFeederPosForVarification.Text.Replace(" ", "")
                txtNewReelCPNforVarification.Focus()
                LabelQtyVerified.Text = getVerifiedReelsCount()
                StopLoop()

            End If

        Next

        ' Reset the flag and current row index if the loop completed
        If CurrentRowIndex >= PP_RunItems_AdvanceDataGridView.Rows.Count Then
            holdforvarification = False
            CurrentRowIndex = 0
            For Each row In PP_RunItems_AdvanceDataGridView.Rows
                If Not isNull(row.Cells("VerifiedBy").Value) Then
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
                End If
            Next
        End If
    End Sub
    Private Sub StopLoop()
        holdforvarification = True
    End Sub
    Public Function isNull(val As Object) As Boolean
        Try
            If val.ToString.Length() > 0 Then
                isNull = False
            Else
                isNull = True
            End If
        Catch ex As Exception
            isNull = True
        End Try
    End Function
    Private Function getVerifiedReelsCount() As String
        Dim verifiedReels As Long = 0
        For Each row As DataGridViewRow In Me.PP_RunItems_AdvanceDataGridView.Rows
            If Not isNull(row.Cells("VerifiedBy").Value) Then
                verifiedReels = verifiedReels + 1
            End If
        Next
        getVerifiedReelsCount = "Verified : " & CStr(verifiedReels) & " of " & Me.PP_RunItems_AdvanceDataGridView.RowCount
    End Function



    Private Sub txtNewReelCPNforVarification_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNewReelCPNforVarification.KeyDown
        Dim currentKeystrokeTime As DateTime = DateTime.Now
        If (currentKeystrokeTime - lastKeystrokeTime).TotalMilliseconds > 5000 Then
            lastKeystrokeTime = DateTime.Now
        End If
        Dim delay As TimeSpan = currentKeystrokeTime - lastKeystrokeTime
        lastKeystrokeTime = currentKeystrokeTime

        ' Check if the delay is below the scanner threshold (e.g., 20 ms)
        If delay.TotalMilliseconds < 20 Or currentUserDbRoles.Contains("Sig_Admin") Then
            isScannerInput = True
        Else
            isScannerInput = False
        End If
        If e.KeyCode = Keys.Enter Then
            If txtNewReelCPNforVarification.Text.ToUpper.Contains(txtCPNForVArification.Text.ToUpper) Then
                SplitterNewReel.BackColor = System.Drawing.Color.LimeGreen
                TxtFeederLocationForNewReel.ReadOnly = False
                TxtFeederLocationForNewReel.Focus()
            Else
                txtNewReelCPNforVarification.Clear()
                SplitterNewReel.BackColor = System.Drawing.Color.Tomato
            End If
        End If
    End Sub
    Private Sub TxtFeederLocationForNewReel_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFeederLocationForNewReel.KeyDown

        Dim currentKeystrokeTime As DateTime = DateTime.Now
        If (currentKeystrokeTime - lastKeystrokeTime).TotalMilliseconds > 5000 Then
            lastKeystrokeTime = DateTime.Now
        End If
        Dim delay As TimeSpan = currentKeystrokeTime - lastKeystrokeTime
        lastKeystrokeTime = currentKeystrokeTime
        If delay.TotalMilliseconds < 20 Or currentUserDbRoles.Contains("Sig_Admin") Then
            isScannerInput = True
        Else
            isScannerInput = False
        End If
        If e.KeyCode = Keys.Enter Then
            If txtFeederPosForVarification.Text.Replace(" ", "") = TxtFeederLocationForNewReel.Text.Replace(" ", "") Then
                If verifyLoading(txtNewReelCPNforVarification.Text.ToUpper) Then
                    SplitterPosition.BackColor = System.Drawing.Color.LimeGreen
                    txtCPNForVArification.Clear()
                    TxtFeederLocationForNewReel.Clear()
                    txtNewReelCPNforVarification.Clear()
                    SplitterNewReel.BackColor = DefaultBackColor
                    SplitterPosition.BackColor = DefaultBackColor
                    holdforvarification = False
                    TxtFeederLocationForNewReel.ReadOnly = True
                    PanelVarifyReelChange.Hide()
                    If Not selectedforreelchange Then
                        StartOrResumeLoop()
                    Else

                    End If
                Else
                    TxtFeederLocationForNewReel.Clear()
                    SplitterPosition.BackColor = System.Drawing.Color.Tomato
                End If


            Else
                TxtFeederLocationForNewReel.Clear()
                SplitterPosition.BackColor = System.Drawing.Color.Tomato
            End If
        End If
    End Sub
    Private Sub txtNewReelCPNforVarification_TextChanged(sender As Object, e As EventArgs) Handles txtNewReelCPNforVarification.TextChanged
        If Not isScannerInput Then
            txtNewReelCPNforVarification.Clear()
        End If
    End Sub

    Private Sub TxtFeederLocationForNewReel_TextChanged(sender As Object, e As EventArgs) Handles TxtFeederLocationForNewReel.TextChanged
        If Not isScannerInput Then
            TxtFeederLocationForNewReel.Clear()
        End If
    End Sub
    Private Function verifyLoading(compPartNb As String) As Boolean
        compPartNb = trimProjectPrefix(compPartNb)
        verifyLoading = False

        Dim row As DataGridViewRow = rowforverification
        If UCase(row.Cells("ComponentPartNumber").Value) = compPartNb Then
            If Not isNull(row.Cells("LoadedQty").Value) Then
                row.Cells("VerifiedBy").Value = currentUserName
                verifyLoading = True
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
                If Not row.Index = Me.PP_RunItems_AdvanceDataGridView.RowCount - 1 Then 'this is the last row
                    Me.PP_RunItems_AdvanceDataGridView.CurrentCell = Me.PP_RunItems_AdvanceDataGridView("FeederPosition", row.Index + 1)
                End If
            Else
                row.DefaultCellStyle.BackColor = System.Drawing.Color.Tomato
            End If
        Else
            row.DefaultCellStyle.BackColor = System.Drawing.Color.Tomato

        End If


        Me.PP_RunItems_AdvanceBindingSource.EndEdit()
        Me.PP_RunItems_AdvanceTableAdapter.Update(Me.DataSetPp.PP_RunItems_Advance)

        LabelQtyVerified.Text = getVerifiedReelsCount()

    End Function

End Class