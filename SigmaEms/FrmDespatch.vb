Imports ClosedXML.Excel
Imports System.IO
Imports DomainLoginInAppication
Public Class FrmDespatch

    Dim mySig As New SigmaDataHandler
    Dim prdRequiresCustSlNbLinking As Boolean
    Dim currentDespatchWoSeries As String = ""

    'LAM Research COCs are filed here as COC\<year>\LAM\<month>\<dd-MM-yyyy>, all by approval date
    Private Const LamCocRootPath As String = "\\Centumfs\ems\FUNCTIONS\QUALITY\ALL PQE'S 2023 & 2024 & 2025 & 2026\LAM Reasearch\COC"
    'Names used when a month folder has to be created - same as the existing 2026 folders
    Private ReadOnly LamCocMonthFolders() As String = {"Jan", "Feb", "March", "April", "May", "June", "July", "Aug", "Sept", "Oct", "Nov", "Dec"}

    Private Sub DespatchBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles DespatchBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.DespatchBindingSource.EndEdit()
        Me.DespatchTableAdapter.Update(Me.DataSetDespatch.Despatch)
        Me.DespatchSerialNumbersBindingSource.EndEdit()
        Dim serialsChanged As Boolean = Me.DataSetDespatch.DespatchSerialNumbers.GetChanges() IsNot Nothing
        Me.DespatchSerialNumbersTableAdapter.Update(Me.DataSetDespatch.DespatchSerialNumbers)
        If serialsChanged Then RefreshWoSeries() ' e.g. serial rows deleted from the grid
    End Sub

    Private Sub FrmDespatch_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetDespatch.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        mySig.CloseConnection()
    End Sub

    Private Sub FrmDespatch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProductsListTableAdapter.Fill(Me.DataSetDespatch.ProductsList)
        Me.CustomersTableAdapter.Fill(Me.DataSetDespatch.Customers)
        mySig.OpenConnection()
        Me.DespatchTableAdapter.Fill(Me.DataSetDespatch.Despatch)
        DespatchBindingSource.MoveLast()
        cmbCustName.SelectedIndex = -1
        cmbProducts.SelectedIndex = -1
        txtScanSlNbToAdd.Clear()
        isrmverified.Visible = False
        btnDeleteDespatch.Visible = currentUserDbRoles.Contains("Sig_Despatch_Reviewer") OrElse currentUserDbRoles.Contains("Sig_Admin") OrElse currentUserDbRoles.Contains("Sig_Despatch_Approver")
    End Sub

    Private Sub btnAddNewDesp_Click(sender As Object, e As EventArgs) Handles btnAddNewDesp.Click
        currentDespatchWoSeries = ""
        DespatchBindingSource.RemoveFilter()
        txtFilterDespatchNote.Text = ""
        txtFilterDespatchNote.Enabled = False
        DespatchBindingSource.AddNew()
        Panel2.Visible = True
        txtScanSlNbToAdd.Clear()
        txtScanSlNbToAdd.Enabled = False
        txtSerialNb.Focus()
    End Sub

    Private Sub DespatchIDTextBox_TextChanged(sender As Object, e As EventArgs) Handles DespatchIDTextBox.TextChanged
        _LoadSerialNbs()
    End Sub

    Private Sub _LoadSerialNbs()
        Application.DoEvents()
        If IsNumeric(DespatchIDTextBox.Text) Then
            Me.DespatchSerialNumbersTableAdapter.Fill(Me.DataSetDespatch.DespatchSerialNumbers, CInt(DespatchIDTextBox.Text))
        End If
        If DespatchNumberTextBox.TextLength > 0 Then
            Panel2.Visible = False
        End If
        disableControls()
        showSlNbCount()
        txtFilterDespatchNote.Focus()
        ShowUlReportLink()
    End Sub

    Private Sub txtPurchaseOrderNb_TextChanged(sender As Object, e As EventArgs) Handles txtPurchaseOrderNb.TextChanged
        If DespatchNumberTextBox.TextLength = 0 Then 'new record. update purchase order number
            PurchaseOrderNumberTextBox.Text = txtPurchaseOrderNb.Text
        End If
    End Sub

    Private Sub txtInvoiceNb_TextChanged(sender As Object, e As EventArgs) Handles txtInvoiceNb.TextChanged
        If DespatchNumberTextBox.TextLength = 0 Then 'new record. update invoice number
            InvoiceNumberTextBox.Text = txtInvoiceNb.Text
        End If
    End Sub

    ' On a NEW despatch note, once the invoice number is entered, pull the Purchase Order Number from
    ' LN (cenmis) for that invoice + selected product and fill it in automatically. Product must be
    ' selected first (it's the second key in the lookup). Best-effort: if LN is unreachable or no match
    ' is found, the PO field is left as-is so the operator can still type it manually.
    Private Sub txtInvoiceNb_Leave(sender As Object, e As EventArgs) Handles txtInvoiceNb.Leave
        FetchAndFillPurchaseOrder()
    End Sub

    Private Sub txtInvoiceNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtInvoiceNb.KeyDown
        If e.KeyCode = Keys.Enter Then FetchAndFillPurchaseOrder()
    End Sub

    Private Sub FetchAndFillPurchaseOrder()
        If DespatchNumberTextBox.TextLength > 0 Then Exit Sub          'existing note - don't overwrite
        If txtInvoiceNb.Text.Trim().Length = 0 Then Exit Sub
        If cmbProducts.Text.Trim().Length = 0 Then Exit Sub            'need the product code to look up

        ' Product code is the text before the first "(" in the Select Product combo, e.g.
        ' "A161KHL015545R0005 (O4LEb AF INTERFACE...) - A16-Hitac" -> "A161KHL015545R0005"
        Dim prodText As String = cmbProducts.Text
        Dim parenIdx As Integer = prodText.IndexOf("("c)
        Dim productCode As String = If(parenIdx > 0, prodText.Substring(0, parenIdx), prodText).Trim()
        If productCode.Length = 0 Then Exit Sub

        Dim po As String = getPurchaseOrderNumberForInvoice(txtInvoiceNb.Text.Trim(), productCode)
        If po <> "" Then
            txtPurchaseOrderNb.Text = po
        End If
    End Sub

    ' Looks up the customer PO number for an invoice + product in LN, via the cenmis connection.
    Private Function getPurchaseOrderNumberForInvoice(ByVal invoiceNumber As String, ByVal productCode As String) As String
        Dim po As String = ""
        Dim sqlStr As String =
            "select distinct top 1 SaleOrders.t_corn as PurchaseOrderNumber " &
            "from lnproddb.[dbo].tcisli305101 as InvHeader " &
            "inner join lnproddb.[dbo].tcisli310101 as InvLines on InvHeader.t_tran = InvLines.t_tran and InvHeader.t_idoc = InvLines.t_idoc " &
            "inner join lnproddb.[dbo].ttccom100101 BP on InvHeader.t_itbp = BP.t_bpid " &
            "inner join lnproddb.[dbo].ttcibd001101 as Items on InvLines.t_item = Items.t_item " &
            "inner join lnproddb.[dbo].ttdsls400101 as SaleOrders on InvLines.t_orno = SaleOrders.t_orno " &
            "inner join lnproddb.[dbo].ttcmcs023101 as itmGrp on Items.t_citg = itmGrp.t_citg " &
            "where (Concat('101 ', InvHeader.t_tran, InvHeader.t_idoc) = @InvoiceNumber or CONVERT(varchar(50), InvHeader.t_idoc) = @InvoiceNumber) " &
            "and LTRIM(RTRIM(InvLines.t_item)) = @ProductCode"

        Try
            Using conn As New System.Data.SqlClient.SqlConnection(My.Settings.cenmisConnectionString)
                Using cmd As New System.Data.SqlClient.SqlCommand(sqlStr, conn)
                    cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber)
                    cmd.Parameters.AddWithValue("@ProductCode", productCode)
                    conn.Open()
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then po = Convert.ToString(result).Trim()
                End Using
            End Using
        Catch ex As Exception
            'Auto-fetch is best-effort - never block manual entry if LN is down or slow.
            Logger.WriteEntry("getPurchaseOrderNumberForInvoice failed for invoice '" & invoiceNumber & "', product '" & productCode & "': " & ex.Message)
        End Try

        Return po
    End Function

    Private Sub txtDespQty_TextChanged(sender As Object, e As EventArgs) Handles txtDespQty.TextChanged
        If DespatchNumberTextBox.TextLength = 0 Then 'new record. update despatch qty
            DespatchQtyTextBox.Text = txtDespQty.Text
        End If
    End Sub

    Private Sub cmbCustName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCustName.SelectedIndexChanged
        If cmbProducts.SelectedIndex = -1 Then
            MessageBox.Show("Please Select ProductCode")
            cmbCustName.Text = Nothing
            Exit Sub
        Else
            If cmbCustName.SelectedIndex = -1 Then Exit Sub
            If DespatchNumberTextBox.TextLength = 0 Then 'new record. update customer details
                Me.CustomerNameTextBox.Text = cmbCustName.Text
                Me.CustomerAddressTextBox.Text = mySig.getCustomerAddress(Me.cmbCustName.Text)
                Me.CocFormatNumberTextBox.Text = mySig.getCoCFormatName(Me.cmbCustName.Text)
                If mySig.getProgramSpecifics("FrmDespatch", "cmbCustName_SelectedIndexChanged", cmbProducts.Text.Substring(0, 6).Trim(), "none") Then
                    Me.CocFormatNumberTextBox.Text = mySig.GetSpecificReturnValue("FrmDespatch", "cmbCustName_SelectedIndexChanged", cmbProducts.Text.Substring(0, 6).Trim(), "none")
                End If
            End If
        End If
    End Sub

    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtSerialNb.TextLength = 0 Then Exit Sub
            If cmbProducts.SelectedIndex = -1 Then
                MsgBox("Select a product and scan the serial number", MsgBoxStyle.Information)
                txtSerialNb.Text = ""
                Exit Sub
            End If

            txtSerialNb.Text = extractSerialNb(txtSerialNb.Text)
            If txtSerialNb.TextLength = 0 Then Exit Sub


            Dim internalSlNb As String = ""
            If mySig.isCustomerSlNbLinkingRequired(cmbProducts.SelectedValue) = True Then

                Dim customersn As String = ""

                If CustomerNameTextBox.Text.Contains("AD4") Or CustomerNameTextBox.Text.Contains("AD7") Then

                    customersn = mySig.GetAd4LogCustomerSN(txtSerialNb.Text, ProductCodeTextBox.Text)
                    If customersn <> "" Then
                        txtSerialNb.Text = mySig.GetAd4LogCustomerSN(txtSerialNb.Text, ProductCodeTextBox.Text)
                    End If

                    internalSlNb = mySig.getInternalSlNbForCutomerSlNb(txtSerialNb.Text, cmbProducts.SelectedValue)
                Else
                    internalSlNb = mySig.getInternalSlNbForCutomerSlNb(txtSerialNb.Text, cmbProducts.SelectedValue)
                End If


                If internalSlNb.Length = 0 Then
                    MsgBox("Internal serial number not found for customer serial number " & txtSerialNb.Text, MsgBoxStyle.Information)
                    txtSerialNb.Text = ""
                    Exit Sub
                Else
                    txtSerialNb.Text = internalSlNb
                End If
            End If

            Dim rmaSerialNumber = mySig.GetInternalSerialNumberForRMASerialNumber(txtSerialNb.Text)
            If Not rmaSerialNumber.IsNullOrWhiteSpace() Then
                txtSerialNb.Text = rmaSerialNumber
            End If


            Dim prdDetailsArr() As String = Split(mySig.getPrdDetailsForASerialNb(txtSerialNb.Text), "!!")
            If prdDetailsArr.Length < 5 Then
                MsgBox("Product details not found for serial number " & txtSerialNb.Text, MsgBoxStyle.Information)
                txtSerialNb.Text = ""
                Exit Sub
            End If

            If DespatchNumberTextBox.TextLength = 0 Then
                cmbProducts.SelectedValue = prdDetailsArr(0)
                ProductCodeTextBox.Text = prdDetailsArr(0)
                ProductDescriptionTextBox.Text = prdDetailsArr(1)
                CustomerBomRevTextBox.Text = prdDetailsArr(2)
                CustomerBomAmendmentTextBox.Text = prdDetailsArr(3)
                DataPackRevTextBox.Text = prdDetailsArr(4)
                AssemblyDrawingRevNoTextBox.Text = prdDetailsArr(5)
                AssemblyDrawingNoTextBox.Text = prdDetailsArr(6)
            End If
        End If
    End Sub

    Private Function extractSerialNb(ByVal barCodeStr As String) As String
        'Some products have additional information in serial number bar code, which needs to be trimmed - 2.0.0.55 - 09/05/2017


        If ProductCodeTextBox.Text.StartsWith("A13") And barCodeStr.Length = 12 Then
            If Not (ProductCodeTextBox.Text.Contains("A131MRS050095") Or ProductCodeTextBox.Text.Contains("A13SPTW44")) Then
                MsgBox("Scan the customer serial number")
                Return String.Empty
            End If
        End If

        extractSerialNb = barCodeStr
        If barCodeStr.StartsWith("933BSE") Then

            If barCodeStr.Length = 30 Then
                'If barCodeStr.EndsWith("AC") Or barCodeStr.EndsWith("AD") Or barCodeStr.EndsWith("H2") Then '11/08/2017

                If barCodeStr.EndsWith("2L") Then '29/08/2018

                    'extractSerialNb = barCodeStr.Substring(16, 11) '933BSE030220R191SY17130975992L

                    Dim partNumber = barCodeStr.Substring(2, 12)
                    Dim serailNumber = barCodeStr.Substring(16, 11)
                    Dim rev = barCodeStr.Substring(29)

                    extractSerialNb = $"240{partNumber}92{rev}21{serailNumber}"

                Else
                    'extractSerialNb = barCodeStr.Substring(16, 10) '933BSE008516R191SY1730096592AD

                    Dim partNumber = barCodeStr.Substring(2, 12)
                    Dim serailNumber = barCodeStr.Substring(16, 10)
                    Dim rev = barCodeStr.Substring(28)

                    extractSerialNb = $"240{partNumber}92{rev}21{serailNumber}"

                End If
            Else
                'extractSerialNb = barCodeStr.Substring(16, 10) '933BSE038415R191SY1716335392D

                Dim partNumber = barCodeStr.Substring(2, 12)
                Dim serailNumber = barCodeStr.Substring(16, 10)
                Dim rev = barCodeStr.Substring(28)

                extractSerialNb = $"240{partNumber}92{rev}21{serailNumber}"
            End If

            'Dim serailNumberTemp = mySig.GetSerialNumberForLikeCase(extractSerialNb)

            'If Not serailNumberTemp.IsNullOrWhiteSpace() Then
            '    extractSerialNb = serailNumberTemp
            'End If

        End If
        If barCodeStr.Contains("2REA") Then

            Dim pos As Integer = InStr(barCodeStr, "2REA") - 1
            Dim slNum = barCodeStr.Substring(0, pos)

            Dim prdCode = mySig.getProductCodeForASerialNb(slNum)

            Dim tempPrdCode = String.Format("A13{0}", barCodeStr.Substring(pos, barCodeStr.Substring(pos).Length - 1))

            If Not (prdCode.ToUpper().Replace("_VAL", "") = tempPrdCode.ToUpper()) Then
                MsgBox("Product Code present on the  label not matching with sigma product code")
                Return String.Empty
            End If
            extractSerialNb = slNum
        ElseIf barCodeStr.ToUpper().Contains("2RCA") Then
            Dim pos As Integer = InStr(barCodeStr, "2RCA") - 1
            Dim slNum = barCodeStr.Substring(0, pos)

            Dim prdCode = mySig.getProductCodeForASerialNb(slNum)

            Dim tempPrdCode = String.Format("A13{0}", barCodeStr.Substring(pos, barCodeStr.Substring(pos).Length - 1))
            If Not (prdCode.ToUpper() = tempPrdCode.ToUpper()) Then
                MsgBox("Product Code present on the  label not matching with sigma product code")
                Return String.Empty
            End If
            extractSerialNb = slNum
        End If



    End Function

    Private Sub btnCreateDespNote_Click(sender As Object, e As EventArgs) Handles btnCreateDespNote.Click
        If ProductCodeTextBox.Text = "" Then
            MsgBox("Scan a serial number to update product details", MsgBoxStyle.Information)
            Exit Sub
        End If
        If CustomerNameTextBox.Text = "" Then
            MsgBox("Select a customer name to  update customer details", MsgBoxStyle.Information)
            Exit Sub
        End If
        If PurchaseOrderNumberTextBox.Text = "" Then
            MsgBox("Update purchase order number", MsgBoxStyle.Information)
            Exit Sub
        End If
        If InvoiceNumberTextBox.Text = "" Then
            MsgBox("Update invoice number", MsgBoxStyle.Information)
            Exit Sub
        End If
        If DespatchQtyTextBox.Text = "" Then
            MsgBox("Update despatch quantity", MsgBoxStyle.Information)
            Exit Sub
        End If

        If (ProductCodeTextBox.Text.StartsWith("G06")) And WorkOrderTextBox.Text = "" Then
            MsgBox("Update the WorkOrder number", MsgBoxStyle.Information)
            Exit Sub
        End If
        If (cmbProducts.Text.Contains("T08955682246903") Or cmbProducts.Text.Contains("T08955682249003") Or cmbProducts.Text.Contains("T08955682249902") Or cmbProducts.Text.Contains("T08955682257902") Or cmbProducts.Text.Contains("T08955682261902") Or cmbProducts.Text.Contains("T08955682146102") Or cmbProducts.Text.Contains("T08955682148309") Or cmbProducts.Text.Contains("T08955682161102") Or cmbProducts.Text.Contains("T08955682261952") Or cmbProducts.Text.Contains("T08955682279351") Or cmbProducts.Text.Contains("T08955682148309") Or cmbProducts.Text.Contains("T08955682246903") Or cmbProducts.Text.Contains("T08955682246953_LF") Or cmbProducts.Text.Contains("T08955682249003") Or cmbProducts.Text.Contains("T08955682249053_LF") Or cmbProducts.Text.Contains("T08955682249902") Or cmbProducts.Text.Contains("T08955682249952_LF") Or cmbProducts.Text.Contains("T08955682257902") Or cmbProducts.Text.Contains("T08955682257952_LF")) Then
            If Subassemblytextbox.Text = "" Or subassemblyQtytxtbox.Text = "" Then
                MsgBox("Please enter Subassembly Part Number")
                Exit Sub
            End If
        End If
        If MsgBox("Are you sure to create despatch note for the selected details?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
            Exit Sub
        End If

        DespatchNumberTextBox.Text = mySig.getLastDespatchNb + 1
        ShipmentDateTextBox.Text = Now
        DespatchBindingSource.EndEdit()
        DespatchTableAdapter.Update(Me.DataSetDespatch.Despatch)
        txtSerialNb.Clear()
        cmbCustName.SelectedIndex = -1
        txtPurchaseOrderNb.Clear()
        Panel2.Visible = False
        txtScanSlNbToAdd.Enabled = True
        txtFilterDespatchNote.Enabled = True
        disableControls()
    End Sub

    Private Sub txtScanSlNbToAdd_GotFocus(sender As Object, e As EventArgs) Handles txtScanSlNbToAdd.GotFocus
        If ProductCodeTextBox.TextLength > 0 Then
            If mySig.isCustomerSlNbLinkingRequired(ProductCodeTextBox.Text) = True Then
                prdRequiresCustSlNbLinking = True
            Else
                prdRequiresCustSlNbLinking = False
            End If
            Logger.WriteEntry("txtScanSlNbToAdd_GotFocus: prdRequiresCustSlNbLinking = " & prdRequiresCustSlNbLinking)
        End If
    End Sub


    Private Sub txtScanSlNbToAdd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanSlNbToAdd.KeyDown
        If e.KeyCode = Keys.Enter Then

            If txtScanSlNbToAdd.TextLength = 0 Then Exit Sub
            txtScanSlNbToAdd.Text = UCase(txtScanSlNbToAdd.Text)

            Dim Scannedslnb = txtScanSlNbToAdd.Text

            Dim BoxIdData = mySig.GetSlnbData(Scannedslnb)

#Region "Serial Number Blocking Control"

            Dim BlockedSerialNb As DataTable
            BlockedSerialNb = mySig.BlockedSerialNb(txtScanSlNbToAdd.Text)
            If BlockedSerialNb.Rows.Count > 0 Then
                MsgBox("The Serial Number " & txtScanSlNbToAdd.Text & "is blocked.Please contact Quality team.")
                ''addStatus("Serial number '" & txtScanSlNbToAdd.Text & "' is blocked. Please contact Quality team", True)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            Dim blockedSubAssySerials As String = mySig.Subassemblyserialnumberblockcheck(txtScanSlNbToAdd.Text)
            If blockedSubAssySerials <> "" Then
                MsgBox("The following sub-assembly serial number(s) are blocked: " & blockedSubAssySerials & "." & vbLf & "Please contact Quality team.")
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If
#End Region

            txtScanSlNbToAdd.Text = extractSerialNb(txtScanSlNbToAdd.Text)
            If txtScanSlNbToAdd.TextLength = 0 Then Exit Sub

            If CInt(DespatchQtyTextBox.Text) = DespatchSerialNumbersDataGridView.RowCount - 1 Then
                MsgBox("Scanned serial numbers quantity cannot exceed despatch quantity", MsgBoxStyle.Information)
                Exit Sub
            End If

            Dim internalSlNb As String = ""
            Dim custSlNb As String = ""
            If prdRequiresCustSlNbLinking = True Then
                If ProductCodeTextBox.Text.Substring(0, 3).ToUpper() = "AD4" Or ProductCodeTextBox.Text.Substring(0, 3).ToUpper() = "AD7" Then

                    txtScanSlNbToAdd.Text = mySig.GetAd4LogCustomerSN(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)

                    internalSlNb = mySig.getInternalSlNbForCutomerSlNb(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)
                Else
                    internalSlNb = mySig.getInternalSlNbForCutomerSlNb(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)
                End If

                custSlNb = txtScanSlNbToAdd.Text
                If internalSlNb.Length = 0 Then
                    MsgBox("Internal serial number not found for customer serial number " & txtScanSlNbToAdd.Text, MsgBoxStyle.Information)
                    txtScanSlNbToAdd.Text = ""
                    Exit Sub
                End If
            Else
                internalSlNb = txtScanSlNbToAdd.Text
                custSlNb = txtScanSlNbToAdd.Text
            End If


            If Not (ProductCodeTextBox.Text.StartsWith("T05") Or ProductDescriptionTextBox.Text.Contains("NeoElit")) Then
                If mySig.GetLastBoardOutDatetime(internalSlNb) > New DateTime(2018, 4, 1, 0, 0, 0) Then

                    If Not mySig.IsSerialNumberSentToFg(internalSlNb) Then
                        MessageBox.Show(String.Format("Serial number {0} is not scanned shopfloor gate entry.", internalSlNb), "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtScanSlNbToAdd.Clear()
                        Exit Sub
                    End If
                End If
            End If


            If mySig.IsSerialNumberBlockedInShopfloor(internalSlNb) Then
                MessageBox.Show(String.Format("Serial number {0} is blocked by shopfloor gate entry.{1}This May be a duplicate serial number. Please contact Quality.", internalSlNb, vbLf), "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            Dim rmaSerialNumber = mySig.GetInternalSerialNumberForRMASerialNumber(txtScanSlNbToAdd.Text)
            If Not rmaSerialNumber.IsNullOrWhiteSpace() Then
                txtScanSlNbToAdd.Text = rmaSerialNumber
            End If


            If ProductCodeTextBox.Text IsNot Nothing Then
                If ProductCodeTextBox.Text.StartsWith("IN1") Then
                    internalSlNb = mySig.getInternalSlNbForCutomerSlNb(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)
                End If
            End If

            'WO series consistency check — ESC, ECN and regular WOs are never mixed in one despatch.
            'WoSeries itself is set only after the serial is saved (RefreshWoSeries), so a rejected scan can't label it.
            Dim seriesMismatch As String = WoSeriesMismatchMessage(internalSlNb)
            If seriesMismatch <> "" Then
                MessageBox.Show(seriesMismatch, "WO Series Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            Dim despPrd As String = ProductCodeTextBox.Text & "!!" & ProductDescriptionTextBox.Text & "!!" &
                                    CustomerBomRevTextBox.Text & "!!" & CustomerBomAmendmentTextBox.Text & "!!" &
                                    DataPackRevTextBox.Text & "!!" & AssemblyDrawingRevNoTextBox.Text & "!!" &
                                    AssemblyDrawingNoTextBox.Text
            Dim slNbPrd As String = mySig.getPrdDetailsForASerialNb(internalSlNb)
            If slNbPrd <> despPrd Then
                Logger.WriteEntry("Despatch product: " & despPrd)
                Logger.WriteEntry("Scanned serial number product: " & slNbPrd)
                MsgBox("Serial number '" & internalSlNb & "' has different product details as compared to selected despatch note", MsgBoxStyle.Information)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            Dim wipStage As String = mySig.getWipStageForASerialNb(internalSlNb)
            If wipStage <> "Closed" Then
                MsgBox("Serial number '" & internalSlNb & "' is pending at WIP stage '" & wipStage & "'", MsgBoxStyle.Information)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If


            'Dim custSlNb As String = mySig.getCustomerSlNbForInternalSlNb(txtScanSlNbToAdd.Text)
            'If custSlNb = "" Then
            '    MsgBox("Customer serial number not found for internal serial number '" & txtScanSlNbToAdd.Text & "'", MsgBoxStyle.Information)
            '    txtScanSlNbToAdd.Clea r()
            '    Exit Sub
            'End If

            'customer Serial number validation before lounching Sigma
            If ProductCodeTextBox.Text.StartsWith("T05") Then
                Dim CustSerialNb As DataTable = New DataTable()
                Dim CustomerSerialNb = txtScanSlNbToAdd.Text
                CustSerialNb = mySig.GetCustomerSerilNB(CustomerSerialNb, ProductCodeTextBox.Text)
                Dim CountofSerilNb = CustSerialNb.Rows.Count
                If CountofSerilNb > 0 Then
                    MsgBox("Customer serial '" & CustomerSerialNb & "' already shipped to Customer")
                    txtScanSlNbToAdd.Clear()
                    Exit Sub
                End If
            End If


            Dim despNb As Long = mySig.getDespatchNb(internalSlNb)
            If despNb > 0 Then
                MsgBox("Serial number '" & internalSlNb & "' is already scanned in despatch no. " & despNb, MsgBoxStyle.Information)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            If BoxIdData IsNot Nothing Then
                If BoxIdData.StartsWith("IN1") Then
                    internalSlNb = BoxIdData.Split("!")(1)
                    custSlNb = internalSlNb
                End If
            End If


            Dim dgv As DataGridView = Me.DespatchSerialNumbersDataGridView
            dgv.CurrentCell = dgv("SerialNumber", dgv.RowCount - 1)
            dgv.CurrentRow.Cells("DespatchID").Value = DespatchIDTextBox.Text
            dgv.CurrentRow.Cells("SerialNumber").Value = internalSlNb
            dgv.CurrentRow.Cells("CustomerSerialNumber").Value = custSlNb
            dgv.CurrentRow.Cells("ConcessionNumber").Value = mySig.GetConcessionNO(internalSlNb)
            DespatchSerialNumbersBindingSource.EndEdit()
            dgv.CurrentCell = dgv("SerialNumber", dgv.RowCount - 1)
            DespatchSerialNumbersTableAdapter.Update(Me.DataSetDespatch.DespatchSerialNumbers)
            RefreshWoSeries()
            txtScanSlNbToAdd.Clear()
            showSlNbCount()

        End If
    End Sub

    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        If Not currentUserDbRoles.Contains("Sig_Despatch_Approver") Then
            MsgBox("You are not authorised to approve", MsgBoxStyle.Information)
            Exit Sub
        End If

        If ApprovedByTextBox.TextLength > 0 Then Exit Sub
        If ReviewedOrCertifiedByTextBox.TextLength = 0 Then
            MsgBox("This despatch note is not reviewed", MsgBoxStyle.Information)
            Exit Sub
        End If




        If ProductCodeTextBox.Text.Contains("LM1810-212899-006") Then
            If MsgBox("For Avalon shipment need to share mail for CoC & Test report  Soft Copy to Customer. Approved despatch notes can not be modifed. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
                Exit Sub
            End If
        Else
            If MsgBox("Approved despatch notes can not be modifed. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
                Exit Sub
            End If
        End If

        ApprovedByTextBox.Text = currentUserName
        ApprovedDateTextBox.Text = Now
        saveData()
        disableControls()
    End Sub

    Private Sub btnApproval2_Click(sender As Object, e As EventArgs) Handles btnApproval2.Click
        'If Not currentUserDbRoles.Contains("Sig_Despatch_Approval2") Then
        '    MsgBox("You are not authorised for Approval 2", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'If SecondApprovalByTextBox.TextLength > 0 Then Exit Sub
        'If ApprovedByTextBox.TextLength = 0 Then
        '    MsgBox("First approval not done for this despatch note", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'If MsgBox("Approved despatch notes can not be modifed. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
        '    Exit Sub
        'End If

        'SecondApprovalByTextBox.Text = currentUserName
        'SecondApprovalDateTextBox.Text = Now
        'saveData()
        'disableControls()
    End Sub

    Private Sub btnReviewed_Click(sender As Object, e As EventArgs) Handles btnReviewed.Click

        If Not currentUserDbRoles.Contains("Sig_Despatch_Reviewer") Then
            MsgBox("You are not authorised to review", MsgBoxStyle.Information)
            Exit Sub
        End If

        If ReviewedOrCertifiedByTextBox.TextLength > 0 Then Exit Sub

        If DespatchNumberTextBox.TextLength = 0 Then
            MsgBox("This despatch note is not submitted for reviewing", MsgBoxStyle.Information)
            Exit Sub
        End If

        'If Not (ProductCodeTextBox.Text.StartsWith("G06")) Then
        '    If CInt(DespatchQtyTextBox.Text) <> DespatchSerialNumbersDataGridView.RowCount - 1 Then
        '        MsgBox("Scanned serial numbers quantity is less than despatch quantity", MsgBoxStyle.Information)
        '        Exit Sub
        '    End If
        'End If

        If ProductCodeTextBox.Text.Contains("LM1810-212899-006") Then
            If MsgBox("For Avalon shipment need to share mail for CoC & Test report Soft Copy to Customer. Reviewed despatch notes can not be modifed. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
                Exit Sub
            End If
        Else
            If MsgBox("Reviewed despatch notes can not be modifed. Are you sure?", MsgBoxStyle.YesNo + MsgBoxStyle.Question + vbDefaultButton2) = MsgBoxResult.No Then
                Exit Sub
            End If
        End If


        If ProductCodeTextBox.Text.Substring(0, 3).Contains("T06") And (ProductCodeTextBox.Text.ToUpper().Contains("_R") Or ProductCodeTextBox.Text.ToUpper().Contains("-R")) Then

            If MsgBox("IS RMA Serial Number and RMA PO number verified?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then
                MessageBox.Show("Review can be proceed once RMA PO number is verified")
                isrmverified.Text = "NO"
                saveData()
                Exit Sub
            Else
                isrmverified.Text = "YES"
                RemarksTextBox.Text = "RMA Serial number and RMA PO number should be match with customer PO"
            End If
        End If



        ReviewedOrCertifiedByTextBox.Text = currentUserName
        ReviewedOrCertifiedDateTextBox.Text = Now
        saveData()
        disableControls()
    End Sub

    Private Sub disableControls()
        If ReviewedOrCertifiedByTextBox.TextLength > 0 Then 'if reviewed
            DespatchSerialNumbersDataGridView.Columns("ConcessionNumber").ReadOnly = True
            txtScanSlNbToAdd.Enabled = False
        Else
            DespatchSerialNumbersDataGridView.Columns("ConcessionNumber").ReadOnly = False
            txtScanSlNbToAdd.Enabled = True
        End If

        If currentUserDbRoles.Contains("Sig_Despatch_Reviewer") Or currentUserDbRoles.Contains("Sig_Despatch_Approver") Then
            txtScanSlNbToAdd.Enabled = False
            btnAddNewDesp.Enabled = False
        End If

        If currentUserDbRoles.Contains("Sig_Despatch_Edit") Then
            EnableDispacthEdit(False)
        Else
            EnableDispacthEdit(True)
        End If
        If currentUserDbRoles.Contains("Sig_EditDespathQty") And SubmittedDateTextBox.Text = "" Then
            EnableDispacthQtyEdit(False)
        Else
            EnableDispacthQtyEdit(True)
        End If

        If SubmittedByTextBox.TextLength = 0 Then
            DespatchNumberTextBox.Visible = False
        Else
            DespatchNumberTextBox.Visible = True
        End If

        UpdateCocGateButtons()
    End Sub

    Private Sub UpdateCocGateButtons()
        Dim isApproved As Boolean = ApprovedByTextBox.TextLength > 0
        Dim isEscEcn As Boolean = (currentDespatchWoSeries = "ESC" OrElse currentDespatchWoSeries = "ECN")
        Dim faiUploaded As Boolean = IsNumeric(DespatchIDTextBox.Text) AndAlso
                                     mySig.getDespatchFaiUploadedAt(CInt(DespatchIDTextBox.Text)) <> ""
        Dim faiApproved As Boolean = IsNumeric(DespatchIDTextBox.Text) AndAlso
                                     mySig.getDespatchFaiApprovedAt(CInt(DespatchIDTextBox.Text)) <> ""
        Dim cocGenerated As Boolean = IsNumeric(DespatchIDTextBox.Text) AndAlso
                                      mySig.getDespatchCocGeneratedAt(CInt(DespatchIDTextBox.Text)) <> ""
        Dim isUploader As Boolean = currentUserDbRoles.Contains("Sig_DespatchBrowser")
        Dim isReviewer As Boolean = currentUserDbRoles.Contains("Sig_Despatch_Reviewer")
        Dim isApprover As Boolean = currentUserDbRoles.Contains("Sig_Despatch_Approver")
        Dim canBypassFaiGate As Boolean = (isReviewer OrElse isApprover) AndAlso Not isUploader

        btnUploadFai.Visible = isApproved AndAlso isEscEcn
        btnUploadFai.Enabled = isApproved AndAlso isEscEcn AndAlso Not faiUploaded AndAlso isUploader

        btnDownloadFai.Visible = isApproved AndAlso isEscEcn
        btnDownloadFai.Enabled = faiUploaded AndAlso isReviewer AndAlso Not isUploader

        btnApproveFai.Visible = isApproved AndAlso isEscEcn
        btnApproveFai.Enabled = faiUploaded AndAlso Not faiApproved AndAlso
                                isReviewer AndAlso Not isUploader

        Dim cocCanGenerate As Boolean = isApproved AndAlso
                                        (Not isEscEcn OrElse faiApproved OrElse canBypassFaiGate) AndAlso
                                        Not cocGenerated AndAlso
                                        Not isUploader
        btnGenerateCoc.Visible = isApproved OrElse isReviewer
        btnGenerateCoc.Enabled = cocCanGenerate

        btnSaveCoc.Visible = isApproved AndAlso cocGenerated AndAlso IsLamDespatch()

        LinkLabelPreviewCoC.Visible = Not (isEscEcn AndAlso Not faiApproved)
    End Sub

    Private Sub EnableDispacthEdit(flag As Boolean)
        PurchaseOrderNumberTextBox.ReadOnly = flag
        DespatchQtyTextBox.ReadOnly = flag
        InvoiceNumberTextBox.ReadOnly = flag
    End Sub


    Private Sub EnableDispacthQtyEdit(flag As Boolean)
        DespatchQtyTextBox.ReadOnly = flag
    End Sub

    Private Sub showSlNbCount()
        LabelDespQty.Text = "Despatch Qty:" & DespatchSerialNumbersDataGridView.RowCount - 1
    End Sub

    Private Sub txtFilterPrd_TextChanged(sender As Object, e As EventArgs) Handles txtFilterPrd.TextChanged
        If txtFilterPrd.TextLength = 0 Then
            ProductsListBindingSource.RemoveFilter()
        Else
            ProductsListBindingSource.Filter = "Prd LIKE '%" & txtFilterPrd.Text & "%'"
        End If
    End Sub

    Private Sub txtFilterDespatchNote_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFilterDespatchNote.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.DataSetDespatch.DespatchSerialNumbers.Clear()
            If txtFilterDespatchNote.TextLength = 0 Then
                DespatchBindingSource.RemoveFilter()
            Else
                DespatchBindingSource.Filter = "DespatchNumber = " & txtFilterDespatchNote.Text
            End If
            disableControls()
        End If
        WorkOrderTextBox.Visible = False
        If CustomerNameTextBox.Text = "GE DRUCK" Then
            WorkOrderTextBox.Visible = True

        End If
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If SubmittedByTextBox.TextLength > 0 Then Exit Sub

        If Not ((ProductCodeTextBox.Text.StartsWith("G06")) Or (ProductCodeTextBox.Text.StartsWith("G10022-255-790")) Or (ProductCodeTextBox.Text.StartsWith("G1022-260995"))) Then

            If CInt(DespatchQtyTextBox.Text) <> DespatchSerialNumbersDataGridView.RowCount - 1 Then
                MsgBox("Scanned serial numbers count does not match despatch quantity", MsgBoxStyle.Information)
                Exit Sub
            End If
        End If


        If ProductCodeTextBox.Text.StartsWith("A10") Or ProductCodeTextBox.Text.StartsWith("A11") Or ProductCodeTextBox.Text.StartsWith("A14") Or ProductCodeTextBox.Text.StartsWith("A16") Then
            If MsgBox("Alert!! " + vbCrLf + "" + vbCrLf + "COC is requried for this model before despatch.", MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.Ok Then
                'Dim RptPathStr As String 'Open report
                'RptPathStr = "http://centumts2012/ReportServer/Pages/ReportViewer.aspx?/EMS/Quality/" & Replace(CocFormatNumberTextBox.Text, " ", "+") & "&DespatchNumber=" & DespatchNumberTextBox.Text & "&rs:ParameterLanguage="
                'System.Diagnostics.Process.Start(RptPathStr)
                'My.Computer.Network.DownloadFile(RptPathStr, "C:\" + System.Environment.UserName + "\Downloads\" + CocFormatNumberTextBox.Text + "")
            Else
                Exit Sub
            End If
        End If

        If MsgBox("Ensure serial numbers are scanned as per box quantity before despatch", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.Yes Then

        Else
            Exit Sub
        End If

        If MsgBox("Are you sure you want to submit the despatch note for approval?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
            SubmittedByTextBox.Text = currentUserName
            SubmittedDateTextBox.Text = Now
            saveData()
            disableControls()
        End If
    End Sub

    Private Sub LinkLabelPreviewCoC_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelPreviewCoC.LinkClicked
        If ApprovedByTextBox.TextLength = 0 Then
            MsgBox("This despatch note is not approved", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim RptPathStr As String 'Open report
        RptPathStr = "http://ctmdb/reports/report/EMS/Quality/" & Replace(CocFormatNumberTextBox.Text, " ", "%20") & "?DespatchNumber=" & DespatchNumberTextBox.Text & ""
        System.Diagnostics.Process.Start(RptPathStr)
    End Sub

    Private Sub DespatchSerialNumbersDataGridView_Enter(sender As Object, e As EventArgs) Handles DespatchSerialNumbersDataGridView.Enter
        If SubmittedByTextBox.TextLength > 0 Then
            DespatchSerialNumbersDataGridView.AllowUserToDeleteRows = False
        Else
            DespatchSerialNumbersDataGridView.AllowUserToDeleteRows = True
        End If
    End Sub

    Private Sub LinkLabelUlReport_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabelUlReport.LinkClicked
        If ApprovedByTextBox.TextLength = 0 Then
            MsgBox("This despatch note is not approved", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim reprotPath As String = String.Format("http://ctmdb/reports/report/EMS/Quality/UL%20Specification?DespatchNumber={0}&rs:ParameterLanguage=", DespatchNumberTextBox.Text) 'Open report
        Process.Start(reprotPath)
    End Sub

    Private Sub ShowUlReportLink()
        If CocFormatNumberTextBox.Text = "Trixell COC" Then
            LinkLabelUlReport.Visible = True
        Else
            LinkLabelUlReport.Visible = False
        End If
    End Sub

    Private Sub cmbProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProducts.SelectedIndexChanged
        If (cmbProducts.Text.StartsWith("G06")) Then
            WorkOrderTextBox.Enabled = True
        Else
            WorkOrderTextBox.Enabled = False

        End If
    End Sub

    Private Sub BtnBrows_Click(sender As Object, e As EventArgs) Handles BtnBrows.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            openFileDialog.ShowDialog()
            txtbulkpath.Text = openFileDialog.FileName
        End Using
    End Sub

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        If txtbulkpath.Text.IsNullOrWhiteSpace() Then
            MsgBox("Select file to upload")
            Return
        End If
        txtScanSlNbToAdd.ReadOnly = True
        Dim serialNumber = String.Empty
        Try
            Cursor = Cursors.WaitCursor
            'mySig.OpenConnection()

            Using xLRows = New XLWorkbook(txtbulkpath.Text).Worksheet(1).Rows()
                For Each xLRow In xLRows

                    serialNumber = Convert.ToString(xLRow.Cell(1).Value)

                    If Not serialNumber.IsNullOrWhiteSpace() Then

                        txtScanSlNbToAdd.Text = serialNumber

                        If txtScanSlNbToAdd.TextLength = 0 Then Continue For
                        txtScanSlNbToAdd.Text = UCase(txtScanSlNbToAdd.Text)

#Region "Serial Number Blocking Control"

                        Dim BlockedSerialNb As DataTable
                        BlockedSerialNb = mySig.BlockedSerialNb(txtScanSlNbToAdd.Text)
                        If BlockedSerialNb.Rows.Count > 0 Then
                            MsgBox("The Serial Number " & txtScanSlNbToAdd.Text & "is blocked.Please contact Quality team.")
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If


                        Dim blockedSubAssySerials As String = mySig.Subassemblyserialnumberblockcheck(txtScanSlNbToAdd.Text)
                        If blockedSubAssySerials <> "" Then
                            MsgBox("The following sub-assembly serial number(s) are blocked: " & blockedSubAssySerials & "." & vbLf & "Please contact Quality team.")
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If

#End Region
                        txtScanSlNbToAdd.Text = extractSerialNb(txtScanSlNbToAdd.Text)
                        If txtScanSlNbToAdd.TextLength = 0 Then Continue For

                        If CInt(DespatchQtyTextBox.Text) = DespatchSerialNumbersDataGridView.RowCount - 1 Then
                            MsgBox("Scanned serial numbers quantity cannot exceed despatch quantity", MsgBoxStyle.Information)
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If

                        If ProductCodeTextBox.TextLength > 0 Then
                            If mySig.isCustomerSlNbLinkingRequired(ProductCodeTextBox.Text) = True Then
                                prdRequiresCustSlNbLinking = True
                            Else
                                prdRequiresCustSlNbLinking = False
                            End If
                            Logger.WriteEntry("txtScanSlNbToAdd_GotFocus: prdRequiresCustSlNbLinking = " & prdRequiresCustSlNbLinking)
                        End If


                        Dim internalSlNb As String = ""
                        Dim custSlNb As String = ""
                        If prdRequiresCustSlNbLinking = True Then
                            If CustomerNameTextBox.Text.Contains("AD4") Or CustomerNameTextBox.Text.Contains("AD7") Then
                                custSlNb = mySig.GetAd4LogCustomerSN(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)
                                txtScanSlNbToAdd.Text = mySig.GetAd4LogCustomerSN(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)
                                internalSlNb = mySig.getInternalSlNbForCutomerSlNb(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)
                            Else
                                internalSlNb = mySig.getInternalSlNbForCutomerSlNb(txtScanSlNbToAdd.Text, ProductCodeTextBox.Text)
                                custSlNb = txtScanSlNbToAdd.Text
                            End If
                            If internalSlNb.Length = 0 Then
                                MsgBox("Internal serial number not found for customer serial number " & txtScanSlNbToAdd.Text, MsgBoxStyle.Information)
                                txtScanSlNbToAdd.Text = ""
                                Continue For
                            End If
                        Else
                            internalSlNb = txtScanSlNbToAdd.Text
                            custSlNb = txtScanSlNbToAdd.Text
                        End If

                        If Not (ProductCodeTextBox.Text.StartsWith("T05") Or ProductDescriptionTextBox.Text.Contains("NeoElit")) Then

                            If mySig.GetLastBoardOutDatetime(internalSlNb) > New DateTime(2018, 4, 1, 0, 0, 0) Then

                                If Not mySig.IsSerialNumberSentToFg(internalSlNb) Then
                                    MessageBox.Show(String.Format("Serial number {0} is not scanned shopfloor gate entry.", internalSlNb), "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    txtScanSlNbToAdd.Clear()
                                    Continue For
                                End If
                            End If
                        End If


                        If mySig.IsSerialNumberBlockedInShopfloor(internalSlNb) Then
                            MessageBox.Show(String.Format("Serial number {0} is blocked by shopfloor gate entry.{1}This May be a duplicate serial number. Please contact Quality.", internalSlNb, vbLf), "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If

                        Dim rmaSerialNumber = mySig.GetInternalSerialNumberForRMASerialNumber(txtScanSlNbToAdd.Text)
                        If Not rmaSerialNumber.IsNullOrWhiteSpace() Then
                            txtScanSlNbToAdd.Text = rmaSerialNumber
                        End If

                        Dim seriesMismatch As String = WoSeriesMismatchMessage(internalSlNb)
                        If seriesMismatch <> "" Then
                            MessageBox.Show(seriesMismatch, "WO Series Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If

                        Dim despPrd As String = ProductCodeTextBox.Text & "!!" & ProductDescriptionTextBox.Text & "!!" &
                                                CustomerBomRevTextBox.Text & "!!" & CustomerBomAmendmentTextBox.Text & "!!" &
                                                DataPackRevTextBox.Text & "!!" & AssemblyDrawingRevNoTextBox.Text & "!!" &
                                                AssemblyDrawingNoTextBox.Text
                        Dim slNbPrd As String = mySig.getPrdDetailsForASerialNb(internalSlNb)
                        If slNbPrd <> despPrd Then
                            Logger.WriteEntry("Despatch product: " & despPrd)
                            Logger.WriteEntry("Scanned serial number product: " & slNbPrd)
                            MsgBox("Serial number '" & internalSlNb & "' has different product details as compared to selected despatch note", MsgBoxStyle.Information)
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If

                        Dim wipStage As String = mySig.getWipStageForASerialNb(internalSlNb)
                        If wipStage <> "Closed" Then
                            MsgBox("Serial number '" & internalSlNb & "' is pending at WIP stage '" & wipStage & "'", MsgBoxStyle.Information)
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If


                        'Dim custSlNb As String = mySig.getCustomerSlNbForInternalSlNb(txtScanSlNbToAdd.Text)
                        'If custSlNb = "" Then
                        '    MsgBox("Customer serial number not found for internal serial number '" & txtScanSlNbToAdd.Text & "'", MsgBoxStyle.Information)
                        '    txtScanSlNbToAdd.Clea r()
                        '    Exit Sub
                        'End If

                        'customer Serial number validation before lounching Sigma
                        If ProductCodeTextBox.Text.StartsWith("T05") Then
                            Dim CustSerialNb As DataTable = New DataTable()
                            Dim CustomerSerialNb = txtScanSlNbToAdd.Text
                            CustSerialNb = mySig.GetCustomerSerilNB(CustomerSerialNb, ProductCodeTextBox.Text)
                            Dim CountofSerilNb = CustSerialNb.Rows.Count
                            If CountofSerilNb > 0 Then
                                MsgBox("Customer serial '" & CustomerSerialNb & "' already shipped to Customer")
                                txtScanSlNbToAdd.Clear()
                                Continue For
                            End If
                        End If


                        Dim despNb As Long = mySig.getDespatchNb(internalSlNb)
                        If despNb > 0 Then
                            MsgBox("Serial number '" & internalSlNb & "' is already scanned in despatch no. " & despNb, MsgBoxStyle.Information)
                            txtScanSlNbToAdd.Clear()
                            Continue For
                        End If

                        Dim dgv As DataGridView = Me.DespatchSerialNumbersDataGridView
                        dgv.CurrentCell = dgv("SerialNumber", dgv.RowCount - 1)
                        dgv.CurrentRow.Cells("DespatchID").Value = DespatchIDTextBox.Text
                        dgv.CurrentRow.Cells("SerialNumber").Value = internalSlNb
                        dgv.CurrentRow.Cells("CustomerSerialNumber").Value = custSlNb
                        dgv.CurrentRow.Cells("ConcessionNumber").Value = mySig.GetConcessionNO(txtScanSlNbToAdd.Text)
                        DespatchSerialNumbersBindingSource.EndEdit()
                        dgv.CurrentCell = dgv("SerialNumber", dgv.RowCount - 1)
                        DespatchSerialNumbersTableAdapter.Update(Me.DataSetDespatch.DespatchSerialNumbers)
                        RefreshWoSeries()
                        txtScanSlNbToAdd.Clear()
                        showSlNbCount()




                    End If
                Next
            End Using

        Catch ex As Exception
            MsgBox($"SL No{serialNumber}{vbLf}{ex.Message}")
        Finally
            ' mySig.CloseConnection()
            txtbulkpath.Clear()
            Cursor = Cursors.Default

            txtScanSlNbToAdd.ReadOnly = False

            MsgBox("Done")
        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtScanBoxID_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanBoxID.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim listofslnos As New List(Of String)
            listofslnos = mySig.getSlnosforBoxId(txtScanBoxID.Text)
            Cursor = Cursors.WaitCursor
            For Each slno In listofslnos
                txtScanSlNbToAdd.Text = slno
                txtScanSlNbToAdd_KeyDown(txtScanSlNbToAdd, e)
            Next
            Cursor = Cursors.Default
        End If
        txtScanBoxID.Clear()
    End Sub

    Private Sub BtnBulkLoadBoxIds_Click(sender As Object, e As EventArgs) Handles BtnBulkLoadBoxIds.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            If openFileDialog.ShowDialog() <> DialogResult.OK Then Exit Sub

            Try
                Cursor = Cursors.WaitCursor
                Using xLRows = New XLWorkbook(openFileDialog.FileName).Worksheet(1).Rows()
                    For Each xLRow In xLRows
                        Dim boxId = Convert.ToString(xLRow.Cell(1).Value)
                        If boxId.IsNullOrWhiteSpace() Then Continue For

                        Dim listofslnos As List(Of String) = mySig.getSlnosforBoxId(boxId.Trim())
                        For Each slno In listofslnos
                            txtScanSlNbToAdd.Text = slno
                            txtScanSlNbToAdd_KeyDown(txtScanSlNbToAdd, New KeyEventArgs(Keys.Enter))
                        Next
                    Next
                End Using
            Catch ex As Exception
                MsgBox("Error loading Box IDs: " & ex.Message)
            Finally
                Cursor = Cursors.Default
                MsgBox("Done")
            End Try
        End Using
    End Sub

    Private Sub DespatchBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles DespatchBindingSource.CurrentChanged
        currentDespatchWoSeries = ""
        If DespatchBindingSource.Current IsNot Nothing Then
            Dim row As DataRowView = TryCast(DespatchBindingSource.Current, DataRowView)
            If row IsNot Nothing AndAlso Not IsDBNull(row("DespatchID")) Then
                currentDespatchWoSeries = mySig.getWoSeriesForDespatch(CInt(row("DespatchID")))
            End If
        End If
    End Sub

    ' "" when the serial may be added; otherwise the message to show. Compares the serial's WO series with the series of
    ' the serials already saved in this despatch, so it works the same whichever kind of serial was scanned first.
    Private Function WoSeriesMismatchMessage(serialNb As String) As String
        If Not IsNumeric(DespatchIDTextBox.Text) Then Return ""
        Dim scanned As String = mySig.getWoSeriesForSerialNb(serialNb)
        If scanned = "" Then Return "" ' unknown serial - the product / WIP checks reject it
        Dim existing As List(Of String) = mySig.getSerialWoSeriesInDespatch(CInt(DespatchIDTextBox.Text))
        If existing.Count = 0 OrElse existing.Contains(scanned) Then Return ""
        Dim existingNames As New List(Of String)
        For Each s In existing
            existingNames.Add(WoSeriesName(s))
        Next
        Return "Serial '" & serialNb & "' is from a " & WoSeriesName(scanned) & " work order, but this despatch already has " &
               String.Join(" / ", existingNames) & " serial numbers." & vbLf &
               "ESC, ECN and regular work orders cannot be mixed in one despatch."
    End Function

    Private Function WoSeriesName(series As String) As String
        If series = "STD" Then Return "regular (non ESC/ECN)"
        Return series
    End Function

    Private Sub RefreshWoSeries()
        If Not IsNumeric(DespatchIDTextBox.Text) Then Exit Sub
        currentDespatchWoSeries = mySig.refreshDespatchWoSeries(CInt(DespatchIDTextBox.Text))
    End Sub

    Private Sub btnUploadFai_Click(sender As Object, e As EventArgs) Handles btnUploadFai.Click
        If Not IsNumeric(DespatchIDTextBox.Text) Then Exit Sub
        Dim basePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\Delta FAI Documents"
        Dim folderPath As String = Path.Combine(basePath, DespatchIDTextBox.Text)
        Using impersonator As New dvImpersonator()
            impersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If
            Using dlg As New OpenFileDialog()
                dlg.Title = "Select Delta FAI Report"
                dlg.Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*"
                If dlg.ShowDialog() <> DialogResult.OK Then Exit Sub
                Dim destPath As String = Path.Combine(folderPath, Path.GetFileName(dlg.FileName))
                Try
                    File.Copy(dlg.FileName, destPath, True)
                Catch ex As Exception
                    MessageBox.Show("Error uploading file: " & ex.Message, "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End Try
                mySig.updateDespatchFaiUploaded(CInt(DespatchIDTextBox.Text), destPath, currentUserName)
            End Using
        End Using
        Try
            Dim mailer As New Mailer()
            mailer.sendFaiUploadedToReviewer(DespatchNumberTextBox.Text, currentUserName)
        Catch ex As Exception
            ' email failure should not block upload
        End Try
        UpdateCocGateButtons()
        MessageBox.Show("FAI report uploaded successfully.", "Upload FAI", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnDownloadFai_Click(sender As Object, e As EventArgs) Handles btnDownloadFai.Click
        If Not IsNumeric(DespatchIDTextBox.Text) Then Exit Sub
        Dim sourcePath As String = mySig.getDespatchFaiFilePath(CInt(DespatchIDTextBox.Text))
        If sourcePath = "" Then
            MessageBox.Show("FAI file path not found in database.", "Download FAI", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim fileBytes As Byte() = Nothing
        Dim fileName As String = Path.GetFileName(sourcePath)

        Using impersonator As New dvImpersonator()
            impersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
            If Not File.Exists(sourcePath) Then
                MessageBox.Show("FAI file not found at: " & sourcePath, "Download FAI", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            Try
                fileBytes = File.ReadAllBytes(sourcePath)
            Catch ex As Exception
                MessageBox.Show("Could not read FAI from server: " & ex.Message, "Download FAI", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End Using

        Dim destFolder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
        Dim destPath As String = Path.Combine(destFolder, fileName)
        Try
            File.WriteAllBytes(destPath, fileBytes)
            MessageBox.Show("FAI downloaded to: " & destPath, "Download FAI", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Download error: " & ex.Message, "Download FAI", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnApproveFai_Click(sender As Object, e As EventArgs) Handles btnApproveFai.Click
        If Not IsNumeric(DespatchIDTextBox.Text) Then Exit Sub
        If MsgBox("Approve the Delta FAI report for this despatch?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) <> MsgBoxResult.Yes Then Exit Sub
        mySig.updateDespatchFaiApproved(CInt(DespatchIDTextBox.Text), currentUserName)
        Try
            Dim mailer As New Mailer()
            mailer.sendFaiApprovedMail(DespatchNumberTextBox.Text, currentUserName)
        Catch ex As Exception
            ' email failure should not block approval
        End Try
        UpdateCocGateButtons()
        MessageBox.Show("FAI report approved.", "Approve FAI", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnGenerateCoc_Click(sender As Object, e As EventArgs) Handles btnGenerateCoc.Click
        If Not IsNumeric(DespatchIDTextBox.Text) Then Exit Sub
        mySig.updateDespatchCocGenerated(CInt(DespatchIDTextBox.Text), currentUserName)
        UpdateCocGateButtons()
        'Dim rptPath As String = "http://ctmdb/reports/report/EMS/Quality/" &
        '                        Replace(CocFormatNumberTextBox.Text, " ", "%20") &
        '                        "?DespatchNumber=" & DespatchNumberTextBox.Text
        'System.Diagnostics.Process.Start(rptPath)
        Try
            Dim pdfBytes As Byte() = DownloadCocPdf()
            Dim mailer As New Mailer()
            mailer.sendCocGeneratedMail(DespatchNumberTextBox.Text, pdfBytes)
        Catch ex As Exception
            MessageBox.Show("COC email could not be sent: " & ex.Message, "Email Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnSaveCoc_Click(sender As Object, e As EventArgs) Handles btnSaveCoc.Click
        If Not IsNumeric(DespatchIDTextBox.Text) Then Exit Sub
        'Button state isn't refreshed by the navigator arrows, so re-check the record actually shown
        If mySig.getDespatchCocGeneratedAt(CInt(DespatchIDTextBox.Text)) = "" Then
            MessageBox.Show("Generate the COC first.", "Save COC", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If Not IsLamDespatch() Then
            MessageBox.Show("Save COC is only for LAM Research despatches.", "Save COC", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        SaveLamCocToShare()
    End Sub

    Private Function IsLamDespatch() As Boolean
        Return mySig.GetProjectForProductCode(ProductCodeTextBox.Text).ToUpper().Contains("LAM RESEARCH")
    End Function

    Private Function DownloadCocPdf() As Byte()
        Dim exportUrl As String = "http://ctmdb/ReportServer?/EMS/Quality/" &
                                  Replace(CocFormatNumberTextBox.Text, " ", "%20") &
                                  "&rs:Format=PDF&DespatchNumber=" & DespatchNumberTextBox.Text &
                                  "&ShowSignatures=True"
        Using wc As New System.Net.WebClient()
            wc.UseDefaultCredentials = True
            Return wc.DownloadData(exportUrl)
        End Using
    End Function

    'Renders the COC and files it on the Quality share by approval date.
    'An existing file is never overwritten.
    Private Sub SaveLamCocToShare()
        Dim filePath As String = ""
        Try
            Dim row As DataRowView = TryCast(DespatchBindingSource.Current, DataRowView)
            If row Is Nothing OrElse IsDBNull(row("ApprovedDate")) Then
                MessageBox.Show("This despatch note is not approved", "Save COC", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            Dim approvedAt As DateTime = CDate(row("ApprovedDate"))
            'File name is the COC reference number, which the report builds from the shipment date
            Dim shippedAt As DateTime = If(IsDBNull(row("ShipmentDate")), approvedAt, CDate(row("ShipmentDate")))

            Dim lamYearPath As String = Path.Combine(LamCocRootPath, approvedAt.ToString("yyyy"), "LAM")
            Dim dayPath As String = Path.Combine(GetLamCocMonthFolder(lamYearPath, approvedAt), approvedAt.ToString("dd-MM-yyyy"))
            filePath = Path.Combine(dayPath, "LM1-" & shippedAt.ToString("yyMM") & "-" & row("DespatchNumber").ToString() & ".pdf")
            If File.Exists(filePath) Then
                MessageBox.Show("COC is already saved:" & vbCrLf & filePath, "Save COC", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim pdfBytes As Byte() = DownloadCocPdf()
            Directory.CreateDirectory(dayPath)
            File.WriteAllBytes(filePath, pdfBytes)
            MessageBox.Show("COC saved to:" & vbCrLf & filePath, "Save COC", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("The COC could not be saved." & vbCrLf & vbCrLf &
                            filePath & vbCrLf & vbCrLf & ex.Message, "Save COC", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    'Reuses the month folder if one exists under any of its usual names (Sep, Sept, September, Aug'25 ...),
    'otherwise returns the path for a new one named like the existing folders
    Private Function GetLamCocMonthFolder(lamYearPath As String, approvedAt As DateTime) As String
        Dim monthName As String = approvedAt.ToString("MMMM", Globalization.CultureInfo.InvariantCulture)
        If Directory.Exists(lamYearPath) Then
            For Each dirPath As String In Directory.GetDirectories(lamYearPath)
                Dim dirName As String = Path.GetFileName(dirPath)
                If dirName.Contains("'") Then dirName = dirName.Substring(0, dirName.IndexOf("'"))
                dirName = dirName.Trim()
                If dirName.Length >= 3 AndAlso monthName.StartsWith(dirName, StringComparison.OrdinalIgnoreCase) Then
                    Return dirPath
                End If
            Next
        End If
        Return Path.Combine(lamYearPath, LamCocMonthFolders(approvedAt.Month - 1))
    End Function

    Private Sub btnDeleteDespatch_Click(sender As Object, e As EventArgs) Handles btnDeleteDespatch.Click
        Dim isReviewer As Boolean = currentUserDbRoles.Contains("Sig_Despatch_Reviewer")
        Dim isAdmin As Boolean = currentUserDbRoles.Contains("Sig_Admin")

        If Not isReviewer AndAlso Not isAdmin Then
            MsgBox("Access Denied.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If DespatchNumberTextBox.TextLength = 0 Then
            MsgBox("No despatch note is selected.", MsgBoxStyle.Information)
            Exit Sub
        End If

        'Approved despatches: only Admin can delete
        'If ApprovedByTextBox.TextLength > 0 AndAlso Not isAdmin Then
        '    MsgBox("This despatch note is already approved and cannot be deleted." & vbLf & "Only an Admin can delete an approved despatch note.", MsgBoxStyle.Exclamation)
        '    Exit Sub
        'End If

        'Require a reason
        Dim reason As String = InputBox("Enter reason for deleting Despatch No. " & DespatchNumberTextBox.Text & ":", "Reason for Deletion")
        If reason.Trim() = "" Then
            MsgBox("Deletion reason is required.", MsgBoxStyle.Information)
            Exit Sub
        End If

        'Final confirmation
        If MsgBox("Permanently delete Despatch No. " & DespatchNumberTextBox.Text & "?" & vbLf & "This cannot be undone.", MsgBoxStyle.YesNo + MsgBoxStyle.Critical + vbDefaultButton2) = MsgBoxResult.No Then
            Exit Sub
        End If

        Dim despatchNumber As String = DespatchNumberTextBox.Text
        Dim despatchId As Integer = CInt(DespatchIDTextBox.Text)

        'Fetch data for Excel attachment
        Dim headerDt As DataTable = mySig.GetDespatchHeaderForDelete(CInt(despatchNumber))
        Dim serialsDt As DataTable = mySig.GetDespatchSerialsForDelete(despatchId)

        'Build Excel in memory (2 sheets: header + serials)
        Dim excelBytes As Byte() = Nothing
        Try
            Using wb As New ClosedXML.Excel.XLWorkbook()
                Dim wsHeader As ClosedXML.Excel.IXLWorksheet = wb.Worksheets.Add("Despatch Header")
                For colIndex As Integer = 0 To headerDt.Columns.Count - 1
                    wsHeader.Cell(1, colIndex + 1).Value = headerDt.Columns(colIndex).ColumnName
                    wsHeader.Cell(1, colIndex + 1).Style.Font.Bold = True
                Next
                If headerDt.Rows.Count > 0 Then
                    For colIndex As Integer = 0 To headerDt.Columns.Count - 1
                        wsHeader.Cell(2, colIndex + 1).Value = Convert.ToString(headerDt.Rows(0)(colIndex))
                    Next
                End If
                wsHeader.Columns().AdjustToContents()

                Dim wsSerials As ClosedXML.Excel.IXLWorksheet = wb.Worksheets.Add("Serial Numbers")
                For colIndex As Integer = 0 To serialsDt.Columns.Count - 1
                    wsSerials.Cell(1, colIndex + 1).Value = serialsDt.Columns(colIndex).ColumnName
                    wsSerials.Cell(1, colIndex + 1).Style.Font.Bold = True
                Next
                For rowIndex As Integer = 0 To serialsDt.Rows.Count - 1
                    For colIndex As Integer = 0 To serialsDt.Columns.Count - 1
                        wsSerials.Cell(rowIndex + 2, colIndex + 1).Value = Convert.ToString(serialsDt.Rows(rowIndex)(colIndex))
                    Next
                Next
                wsSerials.Columns().AdjustToContents()

                Using ms As New System.IO.MemoryStream()
                    wb.SaveAs(ms)
                    excelBytes = ms.ToArray()
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Warning: Could not build Excel attachment: " & ex.Message & vbLf & "Proceeding with deletion.", MsgBoxStyle.Exclamation)
        End Try

        'Send notification email — failure must not block deletion
        Try
            If excelBytes IsNot Nothing Then
                Dim mailer As New Mailer()
                mailer.sendDespatchDeletedMail(despatchNumber, currentUserName, reason.Trim(), excelBytes)
            End If
        Catch ex As Exception
            ' email failure should not block deletion
        End Try

        'Delete in transaction
        Try
            mySig.DeleteDespatchWithTransaction(despatchId)
        Catch ex As Exception
            MsgBox("Error deleting despatch: " & ex.Message, MsgBoxStyle.Critical)
            Exit Sub
        End Try

        'Reload and move to last record
        Me.DespatchTableAdapter.Fill(Me.DataSetDespatch.Despatch)
        DespatchBindingSource.MoveLast()
        MsgBox("Despatch No. " & despatchNumber & " deleted successfully.", MsgBoxStyle.Information)
    End Sub

End Class