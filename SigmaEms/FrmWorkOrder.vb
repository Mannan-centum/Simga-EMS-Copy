Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Net.Mail
Imports System.Text
Imports System.Text.RegularExpressions
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.parser

Public Class FrmWorkOrder

    Dim mySig As New SigmaDataHandler
    Dim filterTxt As String = ""
    Dim doNotResetSlNb As Boolean
    Dim alphaNumericSlNb As Boolean
    Dim flagformail As Boolean
    Dim ln As New baanLiveDbHandler_New
    Dim sendmail As New Mailer

    Dim Concessionnumber As String = ""

    ' Inito serial-format overrides resolved at release time (see ResolveInitoSerialOverrides):
    ' pendingVendorPrefix - Flow A PCB Make (CEN -> HSX/WON/SUN) for PCBA boards.
    ' pendingBatchCode    - Flow B PO Lot code injected into the GS1 (10) group for the FG.
    Dim pendingVendorPrefix As String = ""
    Dim pendingBatchCode As String = ""
    Private Sub FrmWorkOrder_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
        ln.CloseConnection()
    End Sub

    Private Sub FrmWorkOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPPC.WorkOrder' table. You can move, or remove it, as needed.
        Me.WorkOrderTableAdapter.Fill(Me.DataSetPPC.WorkOrder)
        'TODO: This line of code loads data into the 'DataSetPPC.twolvlApprovedProductsList' table. You can move, or remove it, as needed.
        Me.TwolvlApprovedProductsListTableAdapter.Fill(Me.DataSetPPC.twolvlApprovedProductsList)
        'TODO: This line of code loads data into the 'DataSetDespatch.Despatch' table. You can move, or remove it, as needed.
        'Me.DespatchTableAdapter.Fill(Me.DataSetDespatch.Despatch)
        Me.ApprovedProductsListTableAdapter.Fill(Me.DataSetPPC.ApprovedProductsList)


        Me.ProductListTableAdapter.Fill(Me.DataSetPPC.ProductList)
        cmbProducts.SelectedIndex = -1
        mySig.OpenConnection()
        ln.OpenConnection()

        If Not (currentUserDbRoles.Contains("Sig_WorkOrderPromtSerialNb")) Then
            PanelPromptSerialNb.Visible = False
        End If
        If currentUserDbRoles.Contains("Sig_WorkOrderDelete") Then
            btnDeleteWo.Enabled = True
        Else
            btnDeleteWo.Enabled = False
        End If
        DateTimePickerWoDate.Value = Now.Date
        If mySig.getProgramSpecifics("FrmStageOut", "stageSelectionTrigger", currentUserName, "AllowDummyWorkOrderStageOut") Then
            Dim dummywocount = mySig.GetWoCountByPrefix("DUM")
            txtWoNb.Text = "DUM" & Now.ToString("yy") & dummywocount.ToString("0000") & "-01"
        End If
    End Sub

    Private Sub btnCreateWo_Click(sender As Object, e As EventArgs) Handles btnCreateWo.Click
        CreateWorkOrder()
    End Sub

    Public Sub clearfields()
        txtWoNb.Text = ""
        'txtWoDate.Text = ""
        txtWoQty.Text = ""
        txtMiscellaneous.Text = ""
        cmbProducts.SelectedIndex = -1
        btnCreateWo.Enabled = True
    End Sub

    Public Sub CreateWorkOrder()

        ' Customer rule (Rafael / Lam Research): one work order per PO - work orders must never be
        ' clubbed, nor their quantities summed. Checked here as well as in
        ' UpdateWoClubbingAvailability because the product filter box can change the selection
        ' without raising SelectedIndexChanged.
        If IsWoClubbingProhibited() AndAlso Trim(txtMiscellaneous.Text) <> "" Then
            MsgBox("Work order clubbing is not allowed for " & cmbProducts.Text.Trim() & "." & vbCrLf &
                   "The customer requires one work order per PO, so quantities of multiple work orders cannot be combined." & vbCrLf &
                   "Clear the Miscellaneous field and release this work order on its own." & vbCrLf &
                   "(The Sig_SumWorkorders or Sig_Admin role is required to club these projects.)",
                   MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If mySig.IsProductUnderVAlidation(cmbProducts.SelectedValue) Then
            If txtWoNb.Text.StartsWith("DUM") Then
                If CInt(txtWoQty.Text) > 5 Then
                    MsgBox("Quantity must be under 15 for products marked under validation")
                    Exit Sub
                End If
            Else
                MsgBox("Product is marked under validaton only 'DUM' prefix is allowed for the work order")
                Exit Sub
            End If
        Else
            If txtWoNb.Text.StartsWith("DUM") Then
                MsgBox("Product is not marked under validaton, 'DUM' prefix is not allowed for the work order")
                Exit Sub
            End If
        End If

        If mySig.getProgramSpecifics("FrmStageOut", "stageSelectionTrigger", currentUserName, "AllowDummyWorkOrderStageOut") Then
            If Not txtWoNb.Text.StartsWith("DUM") Then
                MsgBox($"You are not authorised to release production work order",
                       MsgBoxStyle.Exclamation)
                Exit Sub
            End If
        End If

        Dim ECNQualityApproval = mySig.CheckProductQualityApprovedECN(CLng(cmbProducts.SelectedValue))
        Dim parsedDate As DateTime
        If ECNQualityApproval = "" And txtWoNb.Text.StartsWith("ECN") Then
            MsgBox("Quality approval missing for this ECN Product")
            Exit Sub
        ElseIf txtWoNb.Text.StartsWith("ECN") And ECNQualityApproval <> "" Then

            Dim ecnvarialble =
            ECNQualityApproval.Substring(
            ECNQualityApproval.IndexOf("("c) + 1,
            ECNQualityApproval.IndexOf(")"c) -
            ECNQualityApproval.IndexOf("("c) - 1).Trim()

            If Not (DateTime.TryParseExact(
        ECNQualityApproval.Substring(
            ECNQualityApproval.IndexOf("("c) + 1,
            ECNQualityApproval.IndexOf(")"c) -
            ECNQualityApproval.IndexOf("("c) - 1).Trim(),
        "dd-MMM-yyyy hh:mm tt",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        parsedDate) And (parsedDate.Date = Date.Today)) Then
                MsgBox("Recent Quality approval missing for this ECN Product")
                Exit Sub
            End If
        End If

        Dim ESCQualityAPproval = mySig.CheckProductQualityApprovedESC(CLng(cmbProducts.SelectedValue))
        Dim parsedDate1 As DateTime
        If ESCQualityAPproval = "" And txtWoNb.Text.StartsWith("ESC") Then
            MsgBox("Quality approval missing for this ESC Product")
            Exit Sub
        ElseIf txtWoNb.Text.StartsWith("ESC") And ESCQualityAPproval <> "" Then

            Dim ecnvarialble =
            ESCQualityAPproval.Substring(
            ESCQualityAPproval.IndexOf("("c) + 1,
            ESCQualityAPproval.IndexOf(")"c) -
            ESCQualityAPproval.IndexOf("("c) - 1).Trim()

            If Not (DateTime.TryParseExact(
        ESCQualityAPproval.Substring(
            ESCQualityAPproval.IndexOf("("c) + 1,
            ESCQualityAPproval.IndexOf(")"c) -
            ESCQualityAPproval.IndexOf("("c) - 1).Trim(),
        "dd-MMM-yyyy hh:mm tt",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        parsedDate) And (parsedDate.Date = Date.Today)) Then
                MsgBox("Recent Quality approval missing for this ECN Product")
                Exit Sub
            End If
        End If


        If cmbProducts.Text.StartsWith("IN1") Then
            If txtCustPoNb.TextLength = 0 Then
                MsgBox("Customer purchase order number should be updated for INITO products")
                Exit Sub
            End If
        End If


        If cmbProducts.Text.Contains("IN1") OrElse cmbProducts.Text.Contains("Rafael") Then
            If txtCustPoNb.TextLength = 0 Then
                MsgBox("Customer purchase order number should be updated")
                Exit Sub
            End If
        End If


        If cmbProducts.Text.Contains("Rafael") Then

            If txtCustPoNb.TextLength = 0 Then
                MsgBox("Customer purchase order number should be updated for Rafael products")
                Exit Sub
            End If

            Dim Rafelqualityapproval = mySig.CheckProductQualityApprovedRafel(CLng(cmbProducts.SelectedValue))
            If Rafelqualityapproval = "" Then
                MsgBox("Quality approval missing for this Rafel Product")
                Exit Sub
            Else
                Dim RafelQualityvariable =
           Rafelqualityapproval.Substring(
           Rafelqualityapproval.IndexOf("("c) + 1,
           Rafelqualityapproval.IndexOf(")"c) -
           Rafelqualityapproval.IndexOf("("c) - 1).Trim()

                If Not (DateTime.TryParseExact(
            Rafelqualityapproval.Substring(
                Rafelqualityapproval.IndexOf("("c) + 1,
                Rafelqualityapproval.IndexOf(")"c) -
                Rafelqualityapproval.IndexOf("("c) - 1).Trim(),
            "dd-MMM-yyyy hh:mm tt",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            parsedDate) And (parsedDate.Date = Date.Today)) Then
                    MsgBox("Recent Quality approval missing for this Product")
                    Exit Sub
                End If
            End If

        End If
        If cmbProducts.Text.Contains("AD4-ADETEL SNCF") Then
            If txtbincode.TextLength = 0 Then
                MsgBox("Bin Code is Mandatory for this product")
                Exit Sub
            End If
        End If
        Dim ProductID = cmbProducts.SelectedValue
        If cmbProducts.Text.Contains("Thales") Then
            Dim SIC As DataTable
            SIC = mySig.GetSICDocumentforWO(ProductID.ToString())
            If SIC.Rows.Count > 0 Then
                MsgBox("SIC's Document numbers are not there in the Product Master. Please contact Product Engg.")
                Exit Sub
            End If
        End If
        If mySig.QualityOpenActionsCountForAProduct(cmbProducts.Text) > 0 Then

            Dim wonob As String = txtWoNb.Text
            If mySig.QualityReleasedworkorder(cmbProducts.Text, wonob.Substring(0, wonob.IndexOf("-"))) <= 0 Then
                MsgBox("This product is blocked due to open quality actions,Please contact quality Engg.")
                Exit Sub
            End If

        End If

        If cmbProducts.Text.Contains("LM") Then

            Dim Productcode As String = ""
            If cmbProducts.Text.Length > 0 Then
                Productcode = cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf(" "))
            End If

            If Not mySig.getProgramSpecifics("FrmStageOut", "AllowWorkorderrelease", Productcode, "none") Then
                Dim dt As DataTable = mySig.Getworkordercountforproductcode(Productcode)

                Dim yeilddata As New DataTable
                Dim workordernumber = ""
                If dt.Rows.Count > 0 Then
                    Dim lastrow As DataRow = dt.Rows(dt.Rows.Count - 1)
                    Dim workorderdate = lastrow("WorkOrderDate")
                    workordernumber = lastrow("WorkOrderNumber")
                    yeilddata = mySig.Getyeilddetailsforworkorder(workorderdate, workordernumber)
                End If


                Dim isyeildachieved As Boolean = True

                Dim isFqAavailable As Boolean = False

                For Each row As DataRow In yeilddata.Rows
                    Dim yeild As Integer = Convert.ToInt32(row("FirstPassYield"))
                    If yeild < 0.95 Then
                        isyeildachieved = False
                    End If
                    If row("Stage").ToString().Contains("FINAL VISUAL INSPECTION") Then
                        isFqAavailable = True
                    End If
                Next
                Dim rowscount = dt.Rows.Count

                Dim WOqty As Integer = Convert.ToInt32(txtWoQty.Text)

                Concessionnumber = mySig.CheckConcessionforworkorder(txtWoNb.Text.Split("-")(0))
                If Concessionnumber Is Nothing Or Concessionnumber = "" Then
                    If rowscount = 0 Then
                        If WOqty > 15 Then
                            WOqty = 15
                            MessageBox.Show("Workorder Qty Cannot be More than " & WOqty)
                            clearfields()
                            Exit Sub
                        End If
                    ElseIf rowscount = 1 Then
                        If WOqty > 20 Then
                            WOqty = 20
                            MessageBox.Show("Workorder Qty Cannot be More than " & WOqty)
                            clearfields()
                            Exit Sub
                        End If
                    ElseIf rowscount = 2 Then
                        If WOqty > 30 Then
                            WOqty = 30
                            MessageBox.Show("Workorder Qty Cannot be More than " & WOqty)
                            clearfields()
                            Exit Sub
                        End If
                    ElseIf rowscount >= 3 Then

                        If Not isyeildachieved And WOqty > 30 And Not isFqAavailable Then
                            MessageBox.Show("Work order quantity must be 30 or less because yield target has not been achieved for previous work order. Requesting you to Raise the Concession for Workroder " & workordernumber, "Sigma EMS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
                            clearfields()
                            Exit Sub
                        End If
                    End If
                End If
            End If
        End If


        If txtWoNb.MaskCompleted = True And
            txtWoDate.MaskCompleted = True And
            txtWoQty.TextLength > 0 And
            IsNumeric(txtWoQty.Text) And
            cmbProducts.SelectedIndex >= 0 Then

            btnCreateWo.Enabled = False

            Dim productandwocount As New Dictionary(Of Integer, Integer)
            productandwocount = mySig.FAI()
            Dim productandwocountbyline As New Dictionary(Of Integer, Integer)
            productandwocountbyline = mySig.FAI(cmbLine.Text)

            Dim productsran2yrsago As New List(Of Integer)
            productsran2yrsago = mySig.FAITwoYears()
            If Not productandwocount.ContainsKey(CLng(cmbProducts.SelectedValue)) Then ' running for first time
                If mySig.CheckProductQualityApproved(CLng(cmbProducts.SelectedValue)) <> CLng(cmbProducts.SelectedValue) And txtWoNb.Text.StartsWith("ENB") Then
                    MsgBox("1st Workorder must have quality approval")
                    Exit Sub
                End If
                mySig.disApproveProduct(CLng(cmbProducts.SelectedValue))
            End If
            If productandwocountbyline.ContainsKey(cmbProducts.SelectedValue) <> True And mySig.getProgramSpecifics("WorkOrder", "CreateWorkOrder-Line5QualifiedModels", cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf("(")).Trim(), "none") Then
                If cmbLine.Text = "" Then
                    MsgBox("Select Line")
                    Exit Sub
                End If
                If cmbLine.Text = "5" Then
                    Dim allowance = 10 * Math.Min(2.5, mySig.getNbBoardsPerPanelForProduct(cmbProducts.SelectedValue))
                    If (Not txtWoNb.Text.StartsWith("ENB")) And txtWoQty.Text > allowance Then
                        MsgBox("FAI WorkOrders must be ENB and max allowed quantity for this product is " & allowance)
                        Exit Sub
                    End If
                    flagformail = True
                End If
            End If

            If Not cmbProducts.Text.Contains("_R") AndAlso Not cmbProducts.Text.Contains("-R") Then
                If productsran2yrsago.Exists(Function(x) x = CLng(cmbProducts.SelectedValue)) And Not (mySig.isfaiapproved(CLng(cmbProducts.SelectedValue))) And Not (mySig.getProgramSpecifics("WorkOrder", "CreateWorkOrder-FAINotRequired", cmbProducts.SelectedValue, "none")) Then
                    MsgBox("last work order was relesed more than two years ago FAI is requierd", MsgBoxStyle.Information)
                    mySig.disApproveProduct(CLng(cmbProducts.SelectedValue))
                    Exit Sub
                End If
            End If


            If mySig.getProgramSpecifics("WorkOrder", "CreateWorkOrder", cmbProducts.Text.Substring(0, 3), "none") Then
                mySig.disApproveProduct(CLng(cmbProducts.SelectedValue))
            End If
            If mySig.getProgramSpecificsExactValue("WorkOrder", "CreateWorkOrderCompareBom", mySig.GetproductcodeForAProductID(cmbProducts.SelectedValue), "none") Then
                If Not compareBOM() Then
                    MsgBox("Bom Mismatch Observed Contact Eqipment and Product Engineer", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If
            Dim Productcode As String = cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf(" "))

            If Productcode.StartsWith("LM1") OrElse Productcode.StartsWith("LM2") Then
                Dim lmSmtLines As String = mySig.GetSmtLineForProductCode(Productcode)
                If String.IsNullOrWhiteSpace(lmSmtLines) Then
                    If String.IsNullOrWhiteSpace(cmbLine.Text) Then
                        MsgBox("No SMT lines configured for " & Productcode & ". Select NA to proceed or configure lines in Product Master.", MsgBoxStyle.Exclamation)
                        btnCreateWo.Enabled = True
                        Exit Sub
                    End If
                Else
                    If String.IsNullOrWhiteSpace(cmbLine.Text) Then
                        MsgBox("Please select a production line for " & Productcode & ".", MsgBoxStyle.Exclamation)
                        btnCreateWo.Enabled = True
                        Exit Sub
                    End If
                End If
            End If

            txtecnnumber.Text = mySig.GetECNNumberForWO(txtWoNb.Text.Substring(0, txtWoNb.Text.IndexOf("-")))
            If txtecnnumber.Text = "" And txtWoNb.Text.Contains("ECN") Then
                MessageBox.Show("ECN number is not available for workroder " & txtWoNb.Text & ".Please Contact Material Planner.")
                Exit Sub
                sendmail.ECNNumberIsavailable(txtWoNb.Text, Productcode)
            End If

            ' A work order number can only be released once. eSig_CreateWorkOrder has no duplicate
            ' check: a second release inserts another WorkOrder row, then fails on its WorkOrderID
            ' subquery with "Subquery returned more than 1 value ... Error occured while creating work
            ' order operations" (E26007597-01, 12-Nov-2026 - already released on 05-Nov). Refuse it here
            ' with a message the user can act on.
            If mySig.getWorkOrderIdForWoNb(txtWoNb.Text) > 0 Then
                MsgBox("Work order " & txtWoNb.Text & " has already been created." & vbCrLf &
                       "A work order number can only be released once. Use the next batch number (e.g. -02) for a new release.",
                       MsgBoxStyle.Exclamation)
                btnCreateWo.Enabled = True
                Exit Sub
            End If

            ' Inito: resolve PCB-Make (Flow A) or PO batch Lot (Flow B) before the WO row is created.
            If Not ResolveInitoSerialOverrides(GetSelectedProductCode()) Then
                btnCreateWo.Enabled = True
                Exit Sub
            End If

            mySig.appendNewWorkOrder(CLng(cmbProducts.SelectedValue), txtWoNb.Text, CDate(txtWoDate.Text),
                                         CLng(txtWoQty.Text), txtCustPoNb.Text, CLng(txtWoPriority.Text),
                                         Trim(txtbincode.Text),
                                         txtMiscellaneous.Text,
                                         cmbLine.Text, txtecnnumber.Text, Concessionnumber)

            Dim workOrderId As Long = mySig.getWorkOrderIdForWoNb(txtWoNb.Text) 'Append backend BOM

            Dim isBackendEnabled As Boolean = mySig.IsuseNewbackendtraceenabled(CLng(cmbProducts.SelectedValue))
            mySig.SetWorkOrderBackendTraceEnabled(workOrderId, isBackendEnabled)
            If isBackendEnabled Then
                mySig.appendNewBackEndBom(CLng(cmbProducts.SelectedValue), workOrderId)
            End If



            doNotResetSlNb = mySig.doNotResetSlNb(CLng(cmbProducts.SelectedValue))
            alphaNumericSlNb = mySig.IsAlphaNumericSerialNbs(CLng(cmbProducts.SelectedValue))
            appendWoSerialNbs()

            mySig.appendWorkOrderLabelVariables(workOrderId, CLng(cmbProducts.SelectedValue))

            Dim snblist As String = mySig.getserailnumberforwoid(workOrderId)

            Dim snbdata As List(Of String) = mySig.getSNbdata(snblist)


            If (mySig.getProgramSpecifics("FrmStageout", "AutoLinkPanelNumber", snbdata(5), "none")) Or mySig.getProgramSpecifics("FrmStageout", "AutoLinkPanelNumber", snbdata(1), "none") Then
                mySig.AutoPanellinkforSN(workOrderId)
            End If

            Dim workordernumber = mySig.getworkorderdata("", workOrderId)

            If workordernumber(0).ToString().Contains("ECN") Or workordernumber(0).ToString().Contains("ESC") Then
                mySig.insertintoPQE(workordernumber(0), txtecnnumber.Text)
            End If

            If Not cmbProducts.Text.StartsWith("IN1") Then
                mySig.AutoPanelNumberLink(workOrderId)
            End If

            mySig.UpdateMinMaxSerialNumberForAWorkOrder(workOrderId)
            Me.WorkOrderTableAdapter.Fill(Me.DataSetPPC.WorkOrder)
            Me.WorkOrderBindingSource.MoveFirst()

            txtWoNb.Text = ""
            'txtWoDate.Text = ""
            txtWoQty.Text = ""
            txtMiscellaneous.Text = ""
            cmbProducts.SelectedIndex = -1
            btnCreateWo.Enabled = True
        Else
            MsgBox("Fill all the required details and click 'Create Work Order'", MsgBoxStyle.Information)
            Exit Sub
        End If
    End Sub

    Private Sub appendWoSerialNbs()
        Dim skipfort20 As Boolean = True
        Dim serialNbPattern As String = (mySig.getSerialNbFormatForWoNb(txtWoNb.Text))

        ' Inito: apply the resolved PCB-Make vendor prefix (Flow A) / PO batch Lot (Flow B) to the
        ' serial-number format BEFORE generation. Generation then produces serials carrying the override,
        ' and the per-pattern continuity counter tracks each vendor / lot independently (no duplicates).
        If pendingVendorPrefix <> "" OrElse pendingBatchCode <> "" Then
            serialNbPattern = mySig.ApplyInitoSerialFormatOverride(serialNbPattern, pendingVendorPrefix, pendingBatchCode)
            mySig.UpdateWoSerialFormat(txtWoNb.Text, serialNbPattern)
        End If

        Dim masterFormatList As List(Of String) = getStrGroups(serialNbPattern)
        Dim lastFormattedSerialNb As String = mySig.getLastFormattedSerialNbForASerialNbPattern(serialNbPattern)
        If doNotResetSlNb = True Then
            lastFormattedSerialNb = mySig.getLastFormattedSerialNbForAProductId(CLng(cmbProducts.SelectedValue))
        End If
        Dim productdescription = mySig.GetDescriptionForAProductID(CLng(cmbProducts.SelectedValue))
        If mySig.getProgramSpecifics("WorkOrder", "appendWoSerialNbs-maxbydescription", productdescription, "none") Then
            lastFormattedSerialNb = mySig.getLastFormattedSerialNbForProductDescription(productdescription)
        End If
        Dim productcode = mySig.GetproductcodeForAProductID(cmbProducts.SelectedValue)
        If mySig.getProgramSpecifics("WorkOrder", "appendWoSerialNbs-T20", productcode, "none") Then
            lastFormattedSerialNb = mySig.getLastFormattedSerialNbForT20LRU()
        End If
        If mySig.getProgramSpecifics("WorkOrder", "appendWoSerialNbs-IN1", productcode, "none") Then
            lastFormattedSerialNb = mySig.getLastFormattedSerialNbForIN1IWR()
        End If
        Dim lastSlNbFormatList As List(Of String) = getStrGroups(lastFormattedSerialNb)
        Dim workOrderId As Long = mySig.getWorkOrderIdForWoNb(txtWoNb.Text)

        Dim dateCodePatternConvList As New Dictionary(Of String, String)
        dateCodePatternConvList.Clear()
        dateCodePatternConvList = mySig.getDateCodeConversionList(CLng(cmbProducts.SelectedValue))
        Dim productrevision As String = mySig.GetProductRevisionForAProductID(cmbProducts.SelectedValue)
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
                    If dateCodePatternConvList.ContainsKey("YYYY;" & currYear) Then
                        dtStr = dtStr.Replace("YYYY", dateCodePatternConvList.Item("YYYY;" & currYear))
                    Else
                        dtStr = dtStr.Replace("YYYY", currYear)
                    End If
                ElseIf dtStr.Contains("YY") Then
                    If dateCodePatternConvList.ContainsKey("YY;" & Strings.Right(currYear, 2)) Then
                        dtStr = dtStr.Replace("YY", dateCodePatternConvList.Item("YY;" & Strings.Right(currYear, 2)))
                    Else
                        dtStr = dtStr.Replace("YY", Strings.Right(currYear, 2))
                    End If

                ElseIf dtStr.Contains("Y") Then
                    Dim yCount As Integer = dtStr.Split("Y"c).Length - 1

                    If yCount >= 2 Then
                        'Two non-adjacent Y's (e.g. "YMMY") - first Y = tens digit of year, second Y = units digit
                        Dim yearDigits As String = Strings.Right(currYear, 2)
                        Dim tensDigit As String = yearDigits.Substring(0, 1)
                        Dim unitsDigit As String = yearDigits.Substring(1, 1)

                        Dim firstIdx As Integer = dtStr.IndexOf("Y")
                        dtStr = dtStr.Remove(firstIdx, 1).Insert(firstIdx, tensDigit)
                        Dim secondIdx As Integer = dtStr.IndexOf("Y")
                        dtStr = dtStr.Remove(secondIdx, 1).Insert(secondIdx, unitsDigit)
                    Else
                        If dateCodePatternConvList.ContainsKey("Y;" & Strings.Right(currYear, 1)) Then
                            dtStr = dtStr.Replace("Y", dateCodePatternConvList.Item("Y;" & Strings.Right(currYear, 1)))
                        Else
                            dtStr = dtStr.Replace("Y", Strings.Right(currYear, 1))
                        End If
                    End If
                End If


                If dtStr.Contains("MM") Then 'month code
                    If dateCodePatternConvList.ContainsKey("MM;" & Strings.Right("0" & currMonth, 2)) Then
                        dtStr = dtStr.Replace("MM", dateCodePatternConvList.Item("MM;" & Strings.Right("0" & currMonth, 2)))
                    Else
                        dtStr = dtStr.Replace("MM", Strings.Right("0" & currMonth, 2))
                    End If
                End If

                If dtStr.Contains("WW") Then 'week code
                    If dateCodePatternConvList.ContainsKey("WW;" & Strings.Right("0" & currWeek, 2)) Then
                        dtStr = dtStr.Replace("WW", dateCodePatternConvList.Item("WW;" & Strings.Right("0" & currWeek, 2)))
                    Else
                        dtStr = dtStr.Replace("WW", Strings.Right("0" & currWeek, 2))
                    End If
                End If

                If dtStr.Contains("DD") Then 'DAY code
                    If dateCodePatternConvList.ContainsKey("DD;" & Strings.Right("0" & currDate, 2)) Then
                        dtStr = dtStr.Replace("DD", dateCodePatternConvList.Item("DD;" & Strings.Right("0" & currDate, 2)))
                    Else
                        dtStr = dtStr.Replace("DD", Strings.Right("0" & currDate, 2))
                    End If
                End If


                If dtStr.Contains("JD") Then 'Julian Date code

                    If dateCodePatternConvList.ContainsKey("JD;" & Strings.Right("0" & JD, 3)) Then

                        dtStr = dtStr.Replace("JD", dateCodePatternConvList.Item("JD;" & Strings.Right("0" & JD, 3)))
                    Else
                        dtStr = dtStr.Replace("JD", Strings.Right("0" & JD, 3))
                    End If

                End If

                masterFormatList(i) = dtStr
            End If

            If masterFormatList(i).Contains("!") Then 'serial number
                slNbStrLength = masterFormatList(i).Replace("!", "").Length
            End If
        Next
        If cmbProducts.Text.StartsWith("A16") Or currentUserDbRoles.Contains("Sig_Admin") Then
            If chkPromptSlNb.CheckState = CheckState.Checked Then
                lastSlNbFormatList.Clear() 'Some products require continuous serial numbers across models. Users will be prompted to enter the starting serial number if this check box is ticked
            End If
        End If

        Dim woQty As Long = CLng(txtWoQty.Text)
        Dim slNbsDic As New Dictionary(Of String, String)
        Dim lastSlNb As Long = -1
        Try
            If lastSlNbFormatList.Count = 0 Then 'serial numbers not created for this pattern
                lastSlNb = CLng(InputBox("Enter the starting serial number for this product")) - 1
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
                        Exit For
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
        Catch ex As Exception

        End Try

        If alphaNumericSlNb Then
#Region "Alpha Numeric Serial Number Generation"
            Dim lastSlNbAlphaNumeric As String = ""
            Dim resetValue As String = ""
            For i = 0 To masterFormatList.Count - 1
                If masterFormatList(i).Contains("!") Then
                    Dim temp = masterFormatList(i).Replace("!", "")
                    For j = 0 To temp.Length - 1
                        resetValue &= "0"
                    Next
                End If
            Next
            If lastSlNb > 0 Then
                lastSlNbAlphaNumeric = lastSlNb
                Dim lengthdiff = resetValue.Length - lastSlNbAlphaNumeric.Length
                For i = 0 To lengthdiff - 1
                    lastSlNbAlphaNumeric = "0" & lastSlNbAlphaNumeric
                Next
            End If
            If lastSlNbFormatList.Count = 0 Then 'serial numbers not created for this pattern
                lastSlNbAlphaNumeric = resetValue
            End If
            If lastSlNbAlphaNumeric = "" Then
                If doNotResetSlNb = True Then
                    For i = 0 To lastSlNbFormatList.Count - 1
                        If lastSlNbFormatList(i).Contains("!") Then
                            lastSlNbAlphaNumeric = lastSlNbFormatList(i).Replace("!", "")
                        End If
                    Next
                End If
            End If
            If lastSlNbAlphaNumeric = "" Then
                If masterFormatList.Count <> lastSlNbFormatList.Count Then lastSlNbAlphaNumeric = resetValue
            End If
            If lastSlNbAlphaNumeric = "" Then
                Dim currDatCodeIsSameAsLastSlNbDateCode As Boolean = True
                For i = 0 To masterFormatList.Count - 1
                    If masterFormatList(i).Contains("$") Then 'date code
                        If masterFormatList(i) <> lastSlNbFormatList(i) Then
                            currDatCodeIsSameAsLastSlNbDateCode = False
                            Exit For
                        End If
                        Exit For
                    End If
                Next
                If currDatCodeIsSameAsLastSlNbDateCode = True Then 'take the last serial number
                    For i = 0 To lastSlNbFormatList.Count - 1
                        If lastSlNbFormatList(i).Contains("!") Then
                            lastSlNbAlphaNumeric = lastSlNbFormatList(i).Replace("!", "")
                        End If
                    Next
                Else 'reset the serial number
                    lastSlNbAlphaNumeric = resetValue
                End If
            End If
            For Each newAlphaNumericNumbers In GenerateSeriesV2(lastSlNbAlphaNumeric, woQty)
                Dim formattedSlNb As String = ""
                For i = 0 To masterFormatList.Count - 1
                    If masterFormatList(i).Contains("!") Then 'serial number
                        formattedSlNb &= "!" & newAlphaNumericNumbers & "!"
                    Else
                        formattedSlNb = formattedSlNb & masterFormatList(i)
                    End If
                Next
                Dim cleanSerialNumber = formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", "")
                cleanSerialNumber = replacevriables(cleanSerialNumber, productrevision)
                slNbsDic.Add(cleanSerialNumber, formattedSlNb)
            Next
#End Region
        Else
#Region "Numeric Serial Number Generation"
            For j = 1 To woQty
                Dim formattedSlNb As String = ""
                For i = 0 To masterFormatList.Count - 1
                    If masterFormatList(i).Contains("!") Then 'serial number
                        formattedSlNb = formattedSlNb & "!" & Format(j + lastSlNb, StrDup(masterFormatList(i).Length - 2, "0")) & "!"
                    Else
                        formattedSlNb = formattedSlNb & masterFormatList(i)
                    End If
                Next
                Dim cleanSerialNumber = formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", "")
                cleanSerialNumber = replacevriables(cleanSerialNumber, productrevision)
                slNbsDic.Add(cleanSerialNumber, formattedSlNb)
            Next
#End Region
        End If


        'Check if the generated serial number already exist and retry with higher series ---------------
        Dim maxRetries As Integer = 100
        Dim retryCount As Integer = 0
        Dim duplicateFound As Boolean = True

        While duplicateFound AndAlso retryCount < maxRetries
            duplicateFound = False
            For Each kvp As KeyValuePair(Of String, String) In slNbsDic
                If mySig.isSerialNbAlreadyExist(kvp.Key) Then
                    duplicateFound = True
                    Exit For
                End If
            Next

            If duplicateFound Then
                retryCount += 1
                lastSlNb += woQty
                slNbsDic.Clear()

                If alphaNumericSlNb Then
                    Dim resetValue As String = ""
                    For i = 0 To masterFormatList.Count - 1
                        If masterFormatList(i).Contains("!") Then
                            Dim temp = masterFormatList(i).Replace("!", "")
                            For j = 0 To temp.Length - 1
                                resetValue &= "0"
                            Next
                        End If
                    Next
                    Dim lastSlNbAlphaNumeric As String = lastSlNb.ToString()
                    Dim lengthdiff = resetValue.Length - lastSlNbAlphaNumeric.Length
                    For i = 0 To lengthdiff - 1
                        lastSlNbAlphaNumeric = "0" & lastSlNbAlphaNumeric
                    Next
                    For Each newAlphaNumericNumbers In GenerateSeriesV2(lastSlNbAlphaNumeric, woQty)
                        Dim formattedSlNb As String = ""
                        For i = 0 To masterFormatList.Count - 1
                            If masterFormatList(i).Contains("!") Then
                                formattedSlNb &= "!" & newAlphaNumericNumbers & "!"
                            Else
                                formattedSlNb = formattedSlNb & masterFormatList(i)
                            End If
                        Next
                        Dim cleanSerialNumber = formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", "")
                        cleanSerialNumber = replacevriables(cleanSerialNumber, productrevision)
                        slNbsDic.Add(cleanSerialNumber, formattedSlNb)
                    Next
                Else
                    For j = 1 To woQty
                        Dim formattedSlNb As String = ""
                        For i = 0 To masterFormatList.Count - 1
                            If masterFormatList(i).Contains("!") Then
                                formattedSlNb = formattedSlNb & "!" & Format(j + lastSlNb, StrDup(masterFormatList(i).Length - 2, "0")) & "!"
                            Else
                                formattedSlNb = formattedSlNb & masterFormatList(i)
                            End If
                        Next
                        Dim cleanSerialNumber = formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", "")
                        cleanSerialNumber = replacevriables(cleanSerialNumber, productrevision)
                        slNbsDic.Add(cleanSerialNumber, formattedSlNb)
                    Next
                End If

                If slNbsDic.Keys(0).Length <> slNbsDic.Keys(slNbsDic.Count - 1).Length Then
                    MsgBox("Serial Number Exceeded The Fixed Format while retrying. Click Ok and Wait To Delete Work Order")
                    Dim woid As Integer = mySig.getWorkOrderIdForWoNb(txtWoNb.Text)
                    If woid > 0 Then
                        mySig.deleteWorkOrder(woid)
                    End If
                    MsgBox("Work Order Deleted")
                    Exit Sub
                End If
            End If
        End While

        If retryCount >= maxRetries Then
            MsgBox("Failed to find available serial numbers after " & maxRetries & " retries. Work order will be deleted.", MsgBoxStyle.Critical)
            mySig.deleteWorkOrder(mySig.getWorkOrderIdForWoNb(txtWoNb.Text))
            Exit Sub
        End If
        'End of serial number duplicate check ------------------------------



        'Update panel ID
        Dim lastPanelNb As Long = mySig.getLastPanelNb()
        Dim nbBoardsPerPanel As Long = mySig.getNbBoardsPerPanelForWoNb(txtWoNb.Text)
        If nbBoardsPerPanel <= 0 Then nbBoardsPerPanel = 1
        Dim prdType As String = mySig.getProductTypeForWoNb(txtWoNb.Text)
        Dim panelNb As Long = 0
        Dim panelNbCounter As Long = 0

        Dim createPanelNbs As Boolean = False
        If prdType = "PCBA (2 Sided)" Then
            createPanelNbs = True
        ElseIf prdType = "PCBA (1 Sided)" And nbBoardsPerPanel > 1 Then
            createPanelNbs = True
        ElseIf prdType = "Full PTH" And nbBoardsPerPanel > 1 Then
            createPanelNbs = True
        ElseIf mySig.getProgramSpecifics("WorkOrder", "appendWoSerialNbs", CLng(cmbProducts.SelectedValue), "none") Then
            createPanelNbs = True
        Else
            createPanelNbs = False
        End If

        If slNbsDic.Keys(0).Length <> slNbsDic.Keys(slNbsDic.Count - 1).Length Then
            MsgBox("Serial Number Exceeded The Fixed Format, Click Ok and Wait To Delete Work Order")
            Dim woid As Integer = mySig.getWorkOrderIdForWoNb(txtWoNb.Text)
            If woid > 0 Then
                mySig.deleteWorkOrder(woid)
            End If
            MsgBox("Work Order Deleted")
            Exit Sub
        End If

        For Each kvp As KeyValuePair(Of String, String) In slNbsDic
            If createPanelNbs = False Then
                mySig.appendWorkOrderSerialNb(workOrderId, kvp.Key, kvp.Value)
            Else
                panelNb = lastPanelNb + 1
                mySig.appendWorkOrderSerialNb(workOrderId, kvp.Key, kvp.Value, panelNb)
                panelNbCounter = panelNbCounter + 1

                If panelNbCounter = nbBoardsPerPanel Then
                    lastPanelNb = panelNb
                    panelNbCounter = 0
                End If
            End If
        Next

        If flagformail Then
            Mailer(slNbsDic)
        End If
        chkPromptSlNb.CheckState = CheckState.Unchecked
    End Sub
    'Public Function getLastSlnbForADescription(description As String) As Integer
    '    Dim lastFormattedSerialNb =
    '    Dim lastSlNbFormatList As List(Of String) = getStrGroups(lastFormattedSerialNb)
    '    For i = 0 To lastSlNbFormatList.Count - 1
    '        If lastSlNbFormatList(i).Contains("!") Then
    '            getLastSlnbForADescription = CLng(lastSlNbFormatList(i).Replace("!", ""))
    '        End If
    '    Next
    'End Function

    Public Function getStrGroups(ByVal strFormat As String) As List(Of String)
        Dim grpStrList As New List(Of String)
        Dim grpStr As String = ""
        Dim currSpChr As String = ""
        For i = 0 To strFormat.Length - 1
            Dim s As String = strFormat.Substring(i, 1)
            If s = "%" Or s = "$" Or s = "!" Then
                If currSpChr <> s Then 'starting tag
                    grpStr = grpStr & s
                    currSpChr = s
                Else 'ending tag
                    grpStr = grpStr & s
                    grpStrList.Add(grpStr)
                    grpStr = ""
                    currSpChr = ""
                End If
            Else
                grpStr = grpStr & s
            End If
        Next
        getStrGroups = grpStrList
    End Function

    Private Sub WorkOrderDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderDataGridView.CellEnter
        Dim col As DataGridViewColumn = WorkOrderDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.DataPropertyName.ToString

        Me.WorkOrderSerialNosTableAdapter.Fill(Me.DataSetPPC.WorkOrderSerialNos, CInt(WorkOrderDataGridView.CurrentRow.Cells("WorkorderID").Value))
        Me.LabelWoSlNbs.Text = WorkOrderDataGridView.CurrentRow.Cells("WorkOrderNumber").Value
        btnDeleteWo.Text = "Delete " & WorkOrderDataGridView.CurrentRow.Cells("WorkOrderNumber").Value

        'Update serial number printing info
        Dim slNbInfo As String = ""
        Dim dgvSl As DataGridView = Me.WorkOrderSerialNosDataGridView
        If dgvSl.RowCount = 0 Then
            txtSlNbInfo.Text = slNbInfo
        Else
            slNbInfo = slNbInfo & "From : " & dgvSl.Rows(0).Cells("SerialNumber").Value & vbCrLf
            slNbInfo = slNbInfo & "To    : " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("SerialNumber").Value & vbCrLf & vbCrLf

            If IsDBNull(dgvSl.Rows(0).Cells("PanelNumber").Value) Then
                'dont show panel number info
            Else
                slNbInfo = slNbInfo & "Panel No." & vbCrLf
                Select Case WorkOrderDataGridView.CurrentRow.Cells("ProductType").Value
                    Case "PCBA (1 Sided)"
                        slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value
                    Case "PCBA (2 Sided)"
                        slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "-T  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value & "-T" & vbCrLf
                        slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "-B  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value & "-B" & vbCrLf
                    Case "Full PTH"
                        slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "-T  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value & "-T" & vbCrLf
                        slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "-B  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value & "-B" & vbCrLf

                End Select
            End If
            txtSlNbInfo.Text = slNbInfo
        End If
    End Sub

    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        Dim bs As New BindingSource
        bs = Me.WorkOrderBindingSource
        Dim dgv As DataGridView = Me.WorkOrderDataGridView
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

    Private Sub clearFilters()
        Dim bs As New BindingSource
        bs = Me.WorkOrderBindingSource
        bs.RemoveFilter()
        filterTxt = ""
        txtFilter.Text = ""
        Me.Refresh()
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        clearFilters()
    End Sub

    Private Sub btnDeleteWo_Click(sender As Object, e As EventArgs) Handles btnDeleteWo.Click
        Dim row As DataGridViewRow = WorkOrderDataGridView.CurrentRow
        Dim movedSlNbCount As Long = mySig.getMovedSlNbsCount(CLng(row.Cells("WorkOrderID").Value))
        If movedSlNbCount <> 0 Then
            MsgBox("Stage booking done for this work order." & vbCrLf & "Work order cannot be deleted.", MsgBoxStyle.Information)
            Exit Sub
        End If
        If MsgBox("Are you sure you want to delete work order " & row.Cells("WorkOrderNumber").Value & "?",
                  MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then
            mySig.deleteWorkOrder(CLng(row.Cells("WorkOrderID").Value))
            Me.WorkOrderTableAdapter.Fill(Me.DataSetPPC.WorkOrder)
        End If
    End Sub

    Private Sub txtFilterPrdList_TextChanged(sender As Object, e As EventArgs) Handles txtFilterPrdList.TextChanged
        If txtFilterPrdList.TextLength = 0 Then
            TwolvlApprovedProductsListBindingSource.RemoveFilter()
        Else
            TwolvlApprovedProductsListBindingSource.Filter = "Prd LIKE '%" & txtFilterPrdList.Text & "%'"
        End If
    End Sub

    Private Sub DateTimePickerWoDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerWoDate.ValueChanged
        txtWoDate.Text = Format(DateTimePickerWoDate.Value, "dd-MMM-yyyy")
    End Sub

    Private Sub btnBaanWo_Click(sender As Object, e As EventArgs) Handles btnBaanWo.Click
        lastEpbWoNb = mySig.getLastEpbWo()
        FrmBaanWorkOrderFetch.Close()
        FrmBaanWorkOrderFetch.ShowDialog()
    End Sub
    Public Sub Mailer(slNbsDic)
        Using mm As New MailMessage()
            Try

                mm.From = New MailAddress("itadmin@centumelectronics.com")
                Dim recipients As String() = mySig.GetSpecificReturnValue("WorkOrder", "Mailer", "none", "none").Split(",")
                For Each mail In recipients
                    mm.To.Add(mail)
                Next
                mm.Bcc.Add("sujiths@centumelectronics.com")
                mm.Subject = "FAI Work order released for " & cmbProducts.Text

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<p>Reason for FAI: new qualification Line-5</p>")
                tableContent.AppendLine("<table border='1'>")

                tableContent.AppendLine("<tr><th colspan='2'>SL Numbers</th></tr>")
                For Each key As String In slNbsDic.Keys
                    tableContent.AppendLine("<tr><td colspan='2'>" & key & "</td></tr>")
                Next

                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Dim smtp As New SmtpClient()
                smtp.Host = "automail.centum.in"
                smtp.UseDefaultCredentials = False
                smtp.Port = 25

                smtp.Send(mm)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub txtMiscellaneous_TextChanged(sender As Object, e As EventArgs) Handles txtMiscellaneous.TextChanged, txtWoNb.TextChanged

        If currentUserDbRoles.Contains("Sig_Admin") Or mySig.IsProductUnderVAlidation(cmbProducts.SelectedValue) Then
            txtWoQty.ReadOnly = False
            Exit Sub
        End If

        If cmbProducts.Text <> "" Then
            If mySig.getProgramSpecifics("WorkOrder", "ManualQuantityEnable", cmbProducts.Text, "none") Or cmbProducts.Text.Contains("_R") Or cmbProducts.Text.Contains("_RMA") Then
                txtWoQty.ReadOnly = False
            Else
                txtWoQty.ReadOnly = True
                Try
                    Dim quantity As Integer
                    ' Clubbing-prohibited products take the qty of the single work order in txtWoNb.
                    ' Miscellaneous is locked empty for them, so this is belt-and-braces.
                    If txtMiscellaneous.Text = "" OrElse IsWoClubbingProhibited() Then
                        quantity = ln.GetWOdetails(txtWoNb.Text.Substring(0, txtWoNb.Text.IndexOf("-"))).Split("!")(1)
                        txtWoQty.Text = quantity
                    Else
                        For Each wo In txtMiscellaneous.Text.Split(Environment.NewLine)
                            quantity += CInt(ln.GetWOdetails(wo.Replace(vbCrLf, "").Replace(vbLf, "")).Split("!")(1))
                            txtWoQty.Text = quantity
                        Next
                    End If
                Catch ex As Exception

                End Try

                If currentUserDbRoles.Contains("Sig_Admin") Then
                    txtWoQty.ReadOnly = False
                    'Exit Sub
                End If
            End If

            'If cmbProducts.Text.Contains("Rafael") Or cmbProducts.Text.Contains("Lam") Or cmbProducts.Text.Contains("IN1") Then
            '    txtCustPoNb.ReadOnly = True
            '    txtCustPoNb.Clear()

            '    Try
            '        Dim ponumber As String = ""
            '        If txtMiscellaneous.Text = "" Then
            '            ponumber = ln.GetCustPONumberForAWorkOrder(txtWoNb.Text.Substring(0, txtWoNb.Text.IndexOf("-")))
            '            If ponumber.StartsWith(",") Then
            '                ponumber = ponumber.Substring(1)
            '            End If

            '            Dim result = ponumber.Split(","c).Where(Function(s) Not String.IsNullOrEmpty(s)).Distinct().ToArray()

            '            txtCustPoNb.Text = String.Join(",", result)
            '        Else
            '            For Each wo In txtMiscellaneous.Text.Split(Environment.NewLine)
            '                Dim str = ""
            '                Try
            '                    str = ln.GetCustPONumberForAWorkOrder(wo.Replace(vbCrLf, "").Replace(vbLf, ""))
            '                Catch ex As Exception
            '                    MessageBox.Show("One of the work order is not having PO Number")
            '                    Me.Close()
            '                End Try
            '                ponumber = ponumber + "," + str

            '                If ponumber.StartsWith(",") Then
            '                    ponumber = ponumber.Substring(1)
            '                End If

            '                Dim result = ponumber.Split(","c).Where(Function(s) Not String.IsNullOrEmpty(s)).Distinct().ToArray()

            '                txtCustPoNb.Text = String.Join(",", result)
            '            Next
            '        End If
            '    Catch ex As Exception

            '    End Try

            'Else
            '    txtCustPoNb.ReadOnly = False
            'End If
        End If

        txtecnnumber.Text = mySig.GetECNNumberForWO(txtWoNb.Text.Substring(0, txtWoNb.Text.IndexOf("-")))

    End Sub

    Function replacevriables(cleanserialnumber As String, productrevision As String, Optional productcode As String = "") As String
        Try
            ' Handle WorkOrderNumberCut
            If cleanserialnumber.Contains("WorkOrderNumberCut") Then
                Dim match As Match = Regex.Match(cleanserialnumber, "WorkOrderNumberCut\[(\d+),(-?\d+)\]")
                If match.Success Then
                    Dim startIndex As Integer = Integer.Parse(match.Groups(1).Value)
                    Dim length As Integer = Integer.Parse(match.Groups(2).Value)
                    If length = -1 Then
                        Dim serialnumber As String = txtWoNb.Text.Substring(startIndex)
                        cleanserialnumber = cleanserialnumber.Replace($"WorkOrderNumberCut[{startIndex},{length}]", serialnumber)
                    Else
                        If startIndex >= 0 AndAlso length >= 0 AndAlso startIndex + length <= txtWoNb.Text.Length Then
                            Dim serialnumber As String = txtWoNb.Text.Substring(startIndex, length)
                            cleanserialnumber = cleanserialnumber.Replace($"WorkOrderNumberCut[{startIndex},{length}]", serialnumber)
                        Else
                            MessageBox.Show("Invalid range specified for WorkOrderNumberCut.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End If
                End If
            End If

            ' Handle ProductRevisionCut
            If cleanserialnumber.Contains("ProductRevisionCut") Then
                Dim match As Match = Regex.Match(cleanserialnumber, "ProductRevisionCut\[(\d+),(-?\d+)\]")
                If match.Success Then

                    Dim startIndex As Integer = Integer.Parse(match.Groups(1).Value)
                    Dim length As Integer = Integer.Parse(match.Groups(2).Value)
                    If length = -1 Then
                        Dim revision As String = productrevision.Substring(startIndex)
                        cleanserialnumber = cleanserialnumber.Replace($"ProductRevisionCut[{startIndex},{length}]", revision)
                    Else
                        If startIndex >= 0 AndAlso length >= 0 AndAlso startIndex + length <= productrevision.Length Then
                            Dim revision As String = productrevision.Substring(startIndex, length)
                            cleanserialnumber = cleanserialnumber.Replace($"ProductRevisionCut[{startIndex},{length}]", revision)
                        Else
                            MessageBox.Show("Invalid range specified for ProductRevisionCut.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End If
                End If
            End If

            ' Handle ProductCodeCut
            If cleanserialnumber.Contains("ProductCodeCut") Then
                Dim match As Match = Regex.Match(cleanserialnumber, "ProductCodeCut\[(\d+),(-?\d+)\]")
                If match.Success Then
                    If productcode = "" Then
                        productcode = cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf("(")).Trim()
                    End If
                    Dim startIndex As Integer = Integer.Parse(match.Groups(1).Value)
                    Dim length As Integer = Integer.Parse(match.Groups(2).Value)
                    If length = -1 Then
                        Dim code As String = productcode.Substring(startIndex)
                        cleanserialnumber = cleanserialnumber.Replace($"ProductCodeCut[{startIndex},{length}]", code)
                    Else
                        If startIndex >= 0 AndAlso length >= 0 AndAlso startIndex + length <= productcode.Length Then
                            Dim code As String = productcode.Substring(startIndex, length)
                            cleanserialnumber = cleanserialnumber.Replace($"ProductCodeCut[{startIndex},{length}]", code)
                        Else
                            MessageBox.Show("Invalid range specified for ProductCodeCut.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Serial Number Format Is Incorrect", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
        Return cleanserialnumber
    End Function
    Public Function compareBOM() As Boolean
        Dim wonb = txtWoNb.Text.Substring(0, txtWoNb.Text.IndexOf("-"))
        Dim woQtyAsPerLN As Integer = 0
        Try
            woQtyAsPerLN = ln.GetWOdetails(wonb).Split("!")(1)
        Catch ex As Exception
            woQtyAsPerLN = 0
        End Try
        If woQtyAsPerLN = 0 Then
            Return True
        End If
        Dim mySMTPrograms = mySig.getProgramsAvailableForAProduct(cmbProducts.SelectedValue, False)
        Dim CpnAndNetQuantityasperLN = ln.getCPNAndNetQuantity(wonb)
        Dim CpnAndNetQuantityasPerProductBom = mySig.getCPNAndNetQuantityForAProduct(cmbProducts.SelectedValue, woQtyAsPerLN)
        Dim CpnAndNetQuantityForPrograms As New Dictionary(Of String, Dictionary(Of String, Double))
        For Each program In mySMTPrograms
            CpnAndNetQuantityForPrograms.Add(program, mySig.getCPNAndNetQuantityForASMTProgram(program, woQtyAsPerLN))
        Next
        Dim mismatchSummary As New StringBuilder()
        For Each kvp In CpnAndNetQuantityasperLN
            Dim key = kvp.Key
            Dim value = kvp.Value
            If Not CpnAndNetQuantityasPerProductBom.ContainsKey(key) Then
                mismatchSummary.AppendLine($"CPN '{key}' is missing in Product BOM.")
            ElseIf CpnAndNetQuantityasPerProductBom(key) <> value Then
                mismatchSummary.AppendLine($"Mismatch for CPN '{key}': LN={value}, Product BOM={CpnAndNetQuantityasPerProductBom(key)}")
            End If
        Next
        For Each key In CpnAndNetQuantityasPerProductBom.Keys
            If Not CpnAndNetQuantityasperLN.ContainsKey(key) Then
                mismatchSummary.AppendLine($"CPN '{key}' is present in Product BOM but missing in LN.")
            End If
        Next
        For Each program In CpnAndNetQuantityForPrograms.Keys
            Dim programDict = CpnAndNetQuantityForPrograms(program)
            For Each kvp In CpnAndNetQuantityasperLN
                Dim key = kvp.Key
                Dim value = kvp.Value
                If Not programDict.ContainsKey(key) Then
                    mismatchSummary.AppendLine($"CPN '{key}' is missing in SMT Program '{program}'.")
                ElseIf programDict(key) <> value Then
                    mismatchSummary.AppendLine($"Mismatch for CPN '{key}' in SMT Program '{program}': LN={value}, Program={programDict(key)}")
                End If
            Next
            For Each key In programDict.Keys
                If Not CpnAndNetQuantityasperLN.ContainsKey(key) Then
                    mismatchSummary.AppendLine($"CPN '{key}' is present in SMT Program '{program}' but missing in LN.")
                End If
            Next
        Next
        If mismatchSummary.Length > 0 Then
            MailerBomComparision(mismatchSummary.ToString())
            Return False
        End If
        Return True
    End Function
    Public Sub MailerBomComparision(observationList As String)
        Using mm As New MailMessage()
            Try
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                Dim recipients As String() = {"sujiths@centumelectronics.com", "nithinsr@centumelectronics.com"}
                For Each mail In recipients
                    mm.To.Add(mail)
                Next
                mm.Bcc.Add("sujiths@centumelectronics.com")
                mm.Subject = "Bom Mismatch Observed For " & cmbProducts.Text

                ' Format observationList as an HTML table
                Dim emailBody As New StringBuilder()
                emailBody.Append("<html><body>")
                emailBody.Append("<h3>BOM Mismatch Observations</h3>")
                emailBody.Append("<table border='1' style='border-collapse:collapse; width:100%;'>")
                emailBody.Append("<tr><th style='padding:8px; background-color:#f2f2f2;'>Observation</th></tr>")

                ' Split observationList into lines and add each as a table row
                Dim observations = observationList.Split(New String() {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
                For Each observation In observations
                    emailBody.Append($"<tr><td style='padding:8px;'>{observation}</td></tr>")
                Next

                emailBody.Append("</table>")
                emailBody.Append("</body></html>")

                mm.IsBodyHtml = True
                mm.Body = emailBody.ToString()

                Dim smtp As New SmtpClient()
                smtp.Host = "automail.centum.in"
                smtp.UseDefaultCredentials = False
                smtp.Port = 25

                smtp.Send(mm)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub

    Dim validChars As String = "0123456789BCDFGHJKLMNPQRSTVWXYZ"

    Function GenerateSeriesV2(start As String, count As Integer) As List(Of String)
        Dim result As New List(Of String)
        Dim current As String = start

        For i As Integer = 1 To count
            current = GetNextSerial(current)
            result.Add(current)
        Next

        Return result
    End Function

    Function GetNextSerial(value As String) As String
        Dim chars() As Char = value.ToCharArray()
        Dim baseN As Integer = validChars.Length
        Dim carry As Boolean = True

        ' Increment from right to left (like a base-N number)
        For i As Integer = chars.Length - 1 To 0 Step -1
            If Not carry Then Exit For

            Dim index As Integer = validChars.IndexOf(chars(i))
            If index = -1 Then
                Throw New Exception("Invalid character in serial: " & chars(i))
            End If

            If index < baseN - 1 Then
                chars(i) = validChars(index + 1)
                carry = False
            Else
                chars(i) = validChars(0)
                carry = True
            End If
        Next

        If carry Then
            Throw New Exception("Serial overflow")
        End If

        Return New String(chars)
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim list = GenerateSeriesV2("0001", 100000)
    End Sub

    Private Sub cmbProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProducts.SelectedIndexChanged
        PopulateLineOptions()
        UpdatePcbMakeVisibility()
        UpdateWoClubbingAvailability()
    End Sub

#Region "Inito serial-format flows (PCB Make + PO batch Lot)"

    ' Resolved-product code for the current selection (empty if none).
    Private Function GetSelectedProductCode() As String
        If cmbProducts.SelectedIndex >= 0 AndAlso cmbProducts.SelectedValue IsNot Nothing AndAlso IsNumeric(cmbProducts.SelectedValue) Then
            Return mySig.GetproductcodeForAProductID(cmbProducts.SelectedValue)
        End If
        Return ""
    End Function

    ''' <summary>
    ''' Sig_SumWorkorders (or Sig_Admin) lifts the Rafael / Lam Research clubbing ban for this
    ''' user, letting them club work orders and sum their quantities as on every other project.
    ''' currentUserDbRoles is the raw comma list from Login.AccessibleRoles, so this is a substring
    ''' test as elsewhere.
    ''' </summary>
    Private Function HasSumWorkordersRole() As Boolean
        If currentUserDbRoles = "" Then Return False
        Return currentUserDbRoles.Contains("Sig_SumWorkorders") OrElse currentUserDbRoles.Contains("Sig_Admin")
    End Function

    ''' <summary>
    ''' True for projects the customer forbids work order clubbing on: R01 (Rafael) and LM
    ''' (Lam Research). One work order per PO - the Miscellaneous list must stay empty and its
    ''' quantities must never be summed into txtWoQty.
    ''' Sig_SumWorkorders / Sig_Admin is the deliberate override: a holder clubs as usual.
    ''' cmbProducts.Text starts with the product code, so a prefix test on it avoids a DB round
    ''' trip - this runs on every keystroke in txtWoNb / txtMiscellaneous.
    ''' </summary>
    Private Function IsWoClubbingProhibited() As Boolean
        If HasSumWorkordersRole() Then Return False
        Dim code As String = cmbProducts.Text.Trim().ToUpper()
        If code = "" Then Return False
        Return code.StartsWith("R01") OrElse code.StartsWith("LM")
    End Function

    ''' <summary>
    ''' Locks the Miscellaneous (work order clubbing) field empty for the projects that forbid
    ''' clubbing, and restores it for every other product.
    ''' </summary>
    Private Sub UpdateWoClubbingAvailability()
        If IsWoClubbingProhibited() Then
            If Trim(txtMiscellaneous.Text) <> "" Then
                MsgBox("Work order clubbing is not allowed for " & cmbProducts.Text.Trim() & "." & vbCrLf &
                       "The customer requires one work order per PO. The Miscellaneous entry has been cleared.",
                       MsgBoxStyle.Information)
            End If
            txtMiscellaneous.Text = ""
            txtMiscellaneous.ReadOnly = True
        Else
            txtMiscellaneous.ReadOnly = False
        End If
    End Sub

    ' The 4 Inito PCBA boards (MB/PB/SIB/SSB) - identified by their product-code segment.
    Private Function IsInitoPcbaBoardProduct(productCode As String) As Boolean
        If String.IsNullOrEmpty(productCode) Then Return False
        Return productCode.Contains("_MB_") OrElse productCode.Contains("_PB_") OrElse
               productCode.Contains("_SIB_") OrElse productCode.Contains("_SSB_")
    End Function

    ' Maps the PCB Make combo selection to the 3-char serial vendor prefix.
    Private Function PcbMakeToPrefix(make As String) As String
        Select Case make.Trim().ToUpper()
            Case "HSX" : Return "HSX"
            Case "WONTECH" : Return "WON"
            Case "SUNSHINE" : Return "SUN"
            Case Else : Return ""
        End Select
    End Function

    ' Show the PCB Make combo only for the 4 PCBA board products.
    Private Sub UpdatePcbMakeVisibility()
        Dim show As Boolean = IsInitoPcbaBoardProduct(GetSelectedProductCode())
        cmbPcbMake.Visible = show
        lblPcbMake.Visible = show
        If Not show Then cmbPcbMake.SelectedIndex = -1
    End Sub

    ''' <summary>
    ''' Resolves Inito-specific serial-format overrides for the product being released and
    ''' stores them in pendingVendorPrefix / pendingBatchCode. Returns False to abort the release.
    ''' Flow B: Inito FG (GS1 with (10) batch group) - validate qty against the uploaded PO and pick the Lot.
    ''' Flow A: Inito PCBA board - require a PCB Make and override the CEN vendor prefix.
    ''' Non-Inito products: no-op, returns True.
    ''' </summary>
    Private Function ResolveInitoSerialOverrides(productCode As String) As Boolean
        pendingVendorPrefix = ""
        pendingBatchCode = ""
        If String.IsNullOrEmpty(productCode) Then Return True

        ' Gate: only Inito products participate in either flow. This prevents a non-Inito product
        ' code that happens to contain "_PB_"/"_MB_" etc. (Flow A) or a "(10)"/"(21)CEN" format
        ' (Flow B) from being treated as Inito. All Inito product codes start with "IN1".
        If Not productCode.StartsWith("IN1") Then Return True

        Dim fmt As String = mySig.SerialNumberFormatForProduct(productCode)
        If String.IsNullOrEmpty(fmt) Then Return True

        ' Flow B - Inito finished good carrying a GS1 (10) batch group.
        If fmt.Contains("(10)") AndAlso fmt.Contains("(21)CEN") Then
            Return ResolveFgBatchFromPo(productCode)
        End If

        ' Flow A - Inito PCBA board: PCB Make overrides the CEN vendor prefix.
        If IsInitoPcbaBoardProduct(productCode) Then
            Dim prefix As String = PcbMakeToPrefix(cmbPcbMake.Text)
            If prefix = "" Then
                MsgBox("Select the PCB Make (HSX / Wontech / Sunshine) for this PCBA board.", MsgBoxStyle.Exclamation)
                Return False
            End If
            pendingVendorPrefix = prefix
        End If

        Return True
    End Function

    ' Flow B: prompt for the PO, match the entered qty to a batch, and pick its Lot code.
    Private Function ResolveFgBatchFromPo(productCode As String) As Boolean
        Dim poNumber As String = txtCustPoNb.Text.Trim()
        If poNumber = "" Then
            MsgBox("Customer PO number is required to release this finished-good work order.", MsgBoxStyle.Exclamation)
            Return False
        End If
        If Not IsNumeric(txtWoQty.Text) Then
            MsgBox("Enter a valid work order quantity.", MsgBoxStyle.Exclamation)
            Return False
        End If
        Dim woQty As Long = CLng(txtWoQty.Text)

        Dim batches As List(Of PoBatch) = Nothing
        Using ofd As New OpenFileDialog()
            ofd.Title = "Upload the customer PO (PDF) for " & productCode
            ofd.Filter = "PDF files (*.pdf)|*.pdf"
            If ofd.ShowDialog() <> DialogResult.OK Then
                MsgBox("PO upload is required to release this finished-good work order.", MsgBoxStyle.Information)
                Return False
            End If
            Try
                batches = ParseInitoPo(ofd.FileName, productCode)
            Catch ex As Exception
                MsgBox("Could not read the PO file: " & ex.Message, MsgBoxStyle.Critical)
                Return False
            End Try
        End Using

        If batches Is Nothing OrElse batches.Count = 0 Then
            ' FG present in the PO but with no "Batch" breakdown (e.g. kit boxes): release with the
            ' product-master default (10) lot - no override, no block.
            Return True
        End If

        Dim match As PoBatch = Nothing
        For Each b As PoBatch In batches
            If b.Qty = woQty Then match = b : Exit For
        Next
        If match Is Nothing Then
            Dim avail As New StringBuilder()
            For Each b As PoBatch In batches
                If avail.Length > 0 Then avail.Append(", ")
                avail.Append(b.BatchCode & "=" & b.Qty)
            Next
            MsgBox("Entered quantity " & woQty & " does not match any batch in PO " & poNumber & "." & vbCrLf &
                   "Available batches: " & avail.ToString(), MsgBoxStyle.Exclamation)
            Return False
        End If

        If mySig.IsPoLotAlreadyReleased(productCode, poNumber, match.BatchCode) Then
            MsgBox("Lot " & match.BatchCode & " for PO " & poNumber & " has already been released.", MsgBoxStyle.Exclamation)
            Return False
        End If

        pendingBatchCode = match.BatchCode
        Return True
    End Function

    ' Extracts "<XX> Batch - <n,nnn> U" lines from the PO PDF. The filtered FG's core code
    ' (product code minus the IN1 prefix and trailing _revision) must appear in the PO.
    Private Function ParseInitoPo(filePath As String, productCode As String) As List(Of PoBatch)
        Dim sb As New StringBuilder()
        Using reader As New PdfReader(filePath)
            For page As Integer = 1 To reader.NumberOfPages
                sb.AppendLine(PdfTextExtractor.GetTextFromPage(reader, page))
            Next
        End Using
        Dim text As String = sb.ToString()

        Dim fgCore As String = productCode
        If fgCore.StartsWith("IN1") Then fgCore = fgCore.Substring(3)
        Dim usIdx As Integer = fgCore.IndexOf("_"c)
        If usIdx > 0 Then fgCore = fgCore.Substring(0, usIdx)
        If text.IndexOf(fgCore, StringComparison.OrdinalIgnoreCase) < 0 Then
            Throw New Exception("Finished good " & fgCore & " was not found in the uploaded PO.")
        End If

        Dim batches As New List(Of PoBatch)
        For Each mm As Match In Regex.Matches(text, "([A-Za-z]{2})\s*Batch\s*-\s*([\d,]+)\s*U", RegexOptions.IgnoreCase)
            Dim code As String = mm.Groups(1).Value.ToUpper()
            Dim qty As Long = CLng(mm.Groups(2).Value.Replace(",", ""))
            Dim exists As Boolean = False
            For Each b As PoBatch In batches
                If b.BatchCode = code Then exists = True : Exit For
            Next
            If Not exists Then batches.Add(New PoBatch With {.FgCode = fgCore, .BatchCode = code, .Qty = qty})
        Next
        Return batches
    End Function

    Private Class PoBatch
        Public Property FgCode As String
        Public Property BatchCode As String
        Public Property Qty As Long
    End Class

#End Region

    Private Sub cmbLine_DropDown(sender As Object, e As EventArgs) Handles cmbLine.DropDown
        PopulateLineOptions() 'rebuild at the moment of use - covers filter-box flows where SelectedIndexChanged does not fire
    End Sub

    'Line options from Product Master SMTLine — enforced for LM1/LM2 only.
    Private Sub PopulateLineOptions()
        Dim currentValue As String = cmbLine.Text
        cmbLine.Items.Clear()
        cmbLine.Items.Add("")

        Dim prdCode As String = ""
        If cmbProducts.Text.Contains("(") Then
            prdCode = cmbProducts.Text.Substring(0, cmbProducts.Text.IndexOf("(")).Trim()
        End If
        Dim isLmProduct As Boolean = prdCode.StartsWith("LM1") OrElse prdCode.StartsWith("LM2")

        If isLmProduct Then
            Dim productSmtLines As String = ""
            If cmbProducts.SelectedIndex >= 0 AndAlso cmbProducts.SelectedValue IsNot Nothing AndAlso IsNumeric(cmbProducts.SelectedValue) Then
                productSmtLines = mySig.GetSmtLineForProductId(CLng(cmbProducts.SelectedValue))
            ElseIf prdCode <> "" Then
                productSmtLines = mySig.GetSmtLineForProductCode(prdCode)
            End If

            If Not String.IsNullOrWhiteSpace(productSmtLines) Then
                Dim lineNbs As New List(Of String)
                For Each ln As String In productSmtLines.Split(";"c)
                    Dim lineNb As String = ln.ToUpper().Replace("LINE", "").Replace("-", "").Trim()
                    If lineNb <> "" AndAlso Not lineNbs.Contains(lineNb) Then lineNbs.Add(lineNb)
                Next
                lineNbs.Sort()
                For Each lineNb As String In lineNbs
                    cmbLine.Items.Add(lineNb)
                Next
                cmbLine.Text = If(cmbLine.Items.Contains(currentValue), currentValue, "")
                Exit Sub
            End If
            ' LM1/LM2 with no lines configured -> allow NA selection
            cmbLine.Items.Add("NA")
            cmbLine.Text = If(cmbLine.Items.Contains(currentValue), currentValue, "")
            Exit Sub
        End If

        ' Non-LM product -> original full list
        cmbLine.Items.AddRange(New Object() {"3", "4", "5", "3/5", "4/5"})
        cmbLine.Text = If(cmbLine.Items.Contains(currentValue), currentValue, "")
    End Sub
End Class


#Region "dump"
'Dim fixedAndDateCodePartOfMasterString As String = ""
'For i = 0 To masterFormatList.Count - 1
'If masterFormatList(i).Contains("!") Then
'Exit For
'Else
'fixedAndDateCodePartOfMasterString = fixedAndDateCodePartOfMasterString & masterFormatList(i)
'End If
'Next
'fixedAndDateCodePartOfMasterString = fixedAndDateCodePartOfMasterString.Replace("%", "").Replace("$", "").Replace("!", "")

'lastSlNbFormatList.Clear()
'lastSlNbFormatList = getStrGroups(mySig.getLastSerialNbForAPattern(fixedAndDateCodePartOfMasterString))
'For i = 0 To lastSlNbFormatList.Count - 1
'If lastSlNbFormatList(i).Contains("!") Then
'lastSlNb = CLng(lastSlNbFormatList(i).Replace("!", ""))
'End If
'Next
'slNbsDic.Clear()


'For j = 1 To woQty
'Dim formattedSlNb As String = ""
'For i = 0 To masterFormatList.Count - 1
'If masterFormatList(i).Contains("!") Then 'serial number
'formattedSlNb = formattedSlNb & "!" & Format(j + lastSlNb, StrDup(masterFormatList(i).Length - 2, "0")) & "!"
'Else
'formattedSlNb = formattedSlNb & masterFormatList(i)
'End If
'Next
'Dim cleanSerialNumber = formattedSlNb.Replace("%", "").Replace("$", "").Replace("!", "")
'cleanSerialNumber = replacevriables(cleanSerialNumber, productrevision)


'slNbsDic.Add(cleanSerialNumber, formattedSlNb)
'Next
#End Region