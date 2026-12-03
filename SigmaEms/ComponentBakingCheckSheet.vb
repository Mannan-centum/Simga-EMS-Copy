Imports System.IO
Imports System.Data.SqlClient

Public Class ComponentBakingCheckSheet

    Dim mysig As New SigmaDataHandler

    Dim mailer As New Mailer

    Private Sub ComponentBakingCheckSheet_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'SigmaEmsDataSet.BakingComponentDetails' table. You can move, or remove it, as needed.
        'TODO: This line of code loads data into the 'SigmaEmsDataSet.BakingWorderdetails' table. You can move, or remove it, as needed.
        Me.BakingWorderdetailsTableAdapter.Fill(Me.SigmaEmsDataSet.BakingWorderdetails)

    End Sub

    Dim CPNID As Integer
    Dim bakingIndate As DateTime
    Dim currentDatetime As DateTime = DateTime.Now
    Dim bakingtime As Integer
    Public Sub textclear()


    End Sub

    'Private Sub btnbakein_Click(sender As Object, e As EventArgs)

    '    If txtworkorder.Text = "" Or txttemperature.Text = "" Or txtbakingtime.Text = "" Or txtpartnumber.Text = "" Then
    '        MessageBox.Show("Enter all the required fields", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Exit Sub
    '    End If

    '    If Not IsNumeric(txtbakingtime.Text) Then
    '        MessageBox.Show("The entered text is not a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        txtbakingtime.Clear()
    '        Exit Sub
    '    End If

    '    If mysig.IsValidWorkorder(txtworkorder.Text) = 0 Then
    '        MessageBox.Show("Entered Workorder is Not valid workorder.")
    '        Exit Sub
    '    End If

    '    If mysig.IsValidWorkorderPartNumber(txtworkorder.Text, txtpartnumber.Text) = 0 Then
    '        MessageBox.Show("Scanned Part Number Does not belong to selected Work Order")
    '        Exit Sub
    '    End If

    '    If ComponentBakingDetailsTableAdapter.ISPartexists(txtworkorder.Text, txtpartnumber.Text) > 0 Then
    '        MessageBox.Show("This Part Number " & txtpartnumber.Text & " is already sacnned for Bake In For workrorder " & txtworkorder.Text)
    '        Exit Sub
    '    End If

    '    Try
    '        Me.ComponentBakingDetailsTableAdapter.InsertQuery(txtworkorder.Text, txtmsl.Text, txtpartnumber.Text, txttemperature.Text, txtbakingtime.Text, currentUserName, txtremarks.Text)
    '        MessageBox.Show("Added Successfully")
    '    Catch ex As Exception
    '        MessageBox.Show("Error in Saving Data", ex.Message)
    '    End Try


    '    textclear()
    '    Me.ComponentBakingDetailsTableAdapter.Fill(Me.DataSetPPC.ComponentBakingDetails)

    'End Sub

    Private Sub BakingDGV_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    'Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
    '    mysig.GetBakingWorkorderdetails()
    '    Me.BakingWorderdetailsTableAdapter.Fill(Me.SigmaEmsDataSet.BakingWorderdetails)
    'End Sub


    Private Sub Workorderdetailsdgv_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles Workorderdetailsdgv.CellEnter

        Dim col As DataGridViewColumn = Workorderdetailsdgv.CurrentCell.OwningColumn

        Dim workorderid = Workorderdetailsdgv.CurrentRow.Cells("BakingWOIDDataGridViewTextBoxColumn").Value

        Me.BakingComponentDetailsTableAdapter.Fill(Me.SigmaEmsDataSet.BakingComponentDetails, workorderid)

        GroupBox1.Text = "Work Order No. " & Workorderdetailsdgv.CurrentRow.Cells("WorkorderNumberDataGridViewTextBoxColumn").Value

        If CPNdetaildgv.RowCount = 0 Then
            btnextractComponentPartNumber.Enabled = True
        Else
            btnextractComponentPartNumber.Enabled = False

        End If

    End Sub

    Private Sub btnextractComponentPartNumber_Click(sender As Object, e As EventArgs) Handles btnextractComponentPartNumber.Click

        Dim workorderid = Workorderdetailsdgv.CurrentRow.Cells("BakingWOIDDataGridViewTextBoxColumn").Value

        Dim WorkorderNumber As String = Workorderdetailsdgv.CurrentRow.Cells("WorkorderNumberDataGridViewTextBoxColumn").Value

        mysig.GetBakingPartNumberdetails(WorkorderNumber, workorderid)

        Me.BakingComponentDetailsTableAdapter.Fill(Me.SigmaEmsDataSet.BakingComponentDetails, workorderid)

        btnextractComponentPartNumber.Enabled = False

    End Sub

    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown
        If e.KeyCode = Keys.Enter Then
            'txtScanStr.Text = UCase(txtScanStr.Text)
            'markTraceability(txtScanStr.Text)

            'If Workorderdetailsdgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value Is Nothing Then
            '    MessageBox.Show("Baking Hours are not Updated", "", MessageBoxButtons.OK)
            '    Exit Sub
            '    txtScanStr.Text = ""
            'End If

            If btnbakein1.Checked Then
                markBakeIn(UCase(txtScanStr.Text))
                txtScanStr.Text = ""

                'saveBakeInBakeOut(txtScanStr.Text)
            ElseIf btnbakeout.Checked Then
                markBakeOut(UCase(txtScanStr.Text))
                txtScanStr.Text = ""
            Else
                saveBakeInBakeOut(UCase(txtScanStr.Text))
                txtScanStr.Text = ""
            End If
        End If
    End Sub

    Public Sub saveBakeInBakeOut(ByVal ScannedStr As String)
        'Datamatrix format =>
        '   0               1                   2           3                   4                   5                 6
        'PartNUmber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManfacturerPartNumber ! Qty
        Dim dmStrArr() As String 'Datamatrix scanning instead of individual bar code scanning --------
        'T1499222007!!!!!5!
        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
        If UBound(dmStrArr) > 5 Then
            Dim partNbLocated As Boolean = False
            Dim scannedPartNb As String = dmStrArr(0)

            'For Each row As DataGridViewRow In CPNdetaildgv.Rows
            Dim Componentpartnumber As String = CPNdetaildgv.CurrentRow.Cells("ComponentPartNbDataGridViewTextBoxColumn").Value

            If (Componentpartnumber = scannedPartNb) Then

                partNbLocated = True

                Dim currentValue As Double = 0

                Dim RequiredQty As Integer = CPNdetaildgv.CurrentRow.Cells("QuantityDataGridViewTextBoxColumn").Value

                If CPNdetaildgv.CurrentRow.Cells("DistributedQtyDataGridViewTextBoxColumn").Value IsNot DBNull.Value AndAlso CPNdetaildgv.CurrentRow.Cells("DistributedQtyDataGridViewTextBoxColumn").Value IsNot Nothing Then
                    currentValue = Convert.ToDouble(CPNdetaildgv.CurrentRow.Cells("DistributedQtyDataGridViewTextBoxColumn").Value)
                End If
                'currentValue += Math.Round(Convert.ToDouble(dmStrArr(6)), 1)

                CPNdetaildgv.CurrentRow.Cells("DistributedQtyDataGridViewTextBoxColumn").Value = Math.Round(Convert.ToDouble(dmStrArr(6)), 1)
                '
                'If RequiredQty >= row.Cells("DistributedQtyDataGridViewTextBoxColumn").Value Then
                '    Me.BakingComponentDetailsTableAdapter.Update(Me.SigmaEmsDataSet.BakingComponentDetails)
                'Else
                '    MessageBox.Show("Total Qty should not exceed Required Qty")

                Dim qty As Double = Math.Round(Convert.ToDouble(dmStrArr(6)), 1)

                If CPNdetaildgv.CurrentRow.Cells("IgaReceiptNumberDataGridViewTextBoxColumn").Value.ToString().Length > 0 And Not CPNdetaildgv.CurrentRow.Cells("IgaReceiptNumberDataGridViewTextBoxColumn").Value.ToString.Contains(dmStrArr(3) & "-" & qty) Then
                    'row.Cells("IgaReceiptNumberDataGridViewTextBoxColumn").Value = row.Cells("IgaReceiptNumberDataGridViewTextBoxColumn").Value & "," & dmStrArr(3) & "-" & qty
                ElseIf Not CPNdetaildgv.CurrentRow.Cells("IgaReceiptNumberDataGridViewTextBoxColumn").Value.ToString.Contains(dmStrArr(3) & "-" & qty) Then
                    CPNdetaildgv.CurrentRow.Cells("IgaReceiptNumberDataGridViewTextBoxColumn").Value = dmStrArr(3)
                Else
                    CPNdetaildgv.CurrentRow.Cells("IgaReceiptNumberDataGridViewTextBoxColumn").Value = dmStrArr(3)
                End If

                If CPNdetaildgv.CurrentRow.Cells("LotNumberDataGridViewTextBoxColumn").Value.ToString().Length > 0 And Not CPNdetaildgv.CurrentRow.Cells("LotNumberDataGridViewTextBoxColumn").Value.ToString.Contains(dmStrArr(2)) Then
                    'row.Cells("LotNumberDataGridViewTextBoxColumn").Value = row.Cells("LotNumberDataGridViewTextBoxColumn").Value & "," & dmStrArr(2)
                Else
                    CPNdetaildgv.CurrentRow.Cells("LotNumberDataGridViewTextBoxColumn").Value = dmStrArr(2)
                End If

                Dim Datecode As String = dmStrArr(4)

                If CPNdetaildgv.CurrentRow.Cells("Manufacturedatecode").Value.ToString().Length > 0 And Not CPNdetaildgv.CurrentRow.Cells("Manufacturedatecode").Value.ToString.Contains(Datecode) Then
                    'row.Cells("Manufacturedatecode").Value = row.Cells("Manufacturedatecode").Value & "," & dmStrArr(4)
                ElseIf Not CPNdetaildgv.CurrentRow.Cells("Manufacturedatecode").Value.ToString.Contains(Datecode) Then
                    CPNdetaildgv.CurrentRow.Cells("Manufacturedatecode").Value = dmStrArr(4)
                End If


                Me.Validate()
                Me.BakingComponentDetailsBindingSource.EndEdit()
                Me.BakingComponentDetailsTableAdapter.Update(Me.SigmaEmsDataSet.BakingComponentDetails)

                'Me.BakingComponentDetailsTableAdapter.Update(Me.SigmaEmsDataSet.BakingComponentDetails)
                'Exit For
            End If
            'Next
            If partNbLocated = False Then
                MessageBox.Show("Scanned Part Number is not found in the List")
            End If
        End If

    End Sub


    Public Sub markBakeIn(ByVal ScannedStr As String)
        Dim dmStrArr() As String 'Datamatrix scanning instead of individual bar code scanning --------
        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
        Dim partNbLocated As Boolean = False

        Dim scannedPartNb As String = dmStrArr(0)

        'For Each row As DataGridViewRow In CPNdetaildgv.Rows
        Dim Componentpartnumber As String = CPNdetaildgv.CurrentRow.Cells("ComponentPartNbDataGridViewTextBoxColumn").Value

        If (Componentpartnumber = scannedPartNb) Then
                partNbLocated = True

            If CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value Is DBNull.Value OrElse CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value Is Nothing Then
                MessageBox.Show("Baking Hours are not Updated", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
                txtScanStr.Text = ""
            ElseIf CPNdetaildgv.CurrentRow.Cells("BakingInOperator").Value IsNot DBNull.Value And CPNdetaildgv.CurrentRow.Cells("BakingInOperator").Value IsNot Nothing Then
                MessageBox.Show($"Baking In is Completed For {scannedPartNb}", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
                txtScanStr.Text = ""
            Else
                CPNdetaildgv.CurrentRow.Cells("BakingInOperator").Value = currentUserName
                CPNdetaildgv.CurrentRow.Cells("BakingIntimeDataGridViewTextBoxColumn").Value = DateAndTime.Now
                Me.Validate()
                    Me.BakingComponentDetailsBindingSource.EndEdit()
                    Me.BakingComponentDetailsTableAdapter.Update(Me.SigmaEmsDataSet.BakingComponentDetails)
                End If
                'Me.BakingComponentDetailsTableAdapter.Update(Me.SigmaEmsDataSet.BakingComponentDetails)
                saveBakeInBakeOut(ScannedStr)
            End If

            If partNbLocated = False Then
                MessageBox.Show("Scanned Part Number is not found in the List")
            End If

        'Next

    End Sub

    Public Sub markBakeOut(ByVal ScannedStr As String)
        Dim dmStrArr() As String 'Datamatrix scanning instead of individual bar code scanning --------
        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
        Dim partNbLocated As Boolean = False

        Dim scannedPartNb As String = dmStrArr(0)

        'For Each row As DataGridViewRow In CPNdetaildgv.Rows
        Dim Componentpartnumber As String = CPNdetaildgv.CurrentRow.Cells("ComponentPartNbDataGridViewTextBoxColumn").Value

        If (Componentpartnumber = scannedPartNb) Then
                partNbLocated = True

            If CPNdetaildgv.CurrentRow.Cells("BakingIntimeDataGridViewTextBoxColumn").Value Is DBNull.Value OrElse CPNdetaildgv.CurrentRow.Cells("BakingIntimeDataGridViewTextBoxColumn").Value Is Nothing Then
                MessageBox.Show($"Baking In Not Done For {scannedPartNb}", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
                txtScanStr.Text = ""

            ElseIf CPNdetaildgv.CurrentRow.Cells("BakingouttimeDataGridViewTextBoxColumn").Value IsNot DBNull.Value And CPNdetaildgv.CurrentRow.Cells("BakingouttimeDataGridViewTextBoxColumn").Value IsNot Nothing Then
                MessageBox.Show($"Baking out is Completed For {scannedPartNb}", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
                txtScanStr.Text = ""
            Else
                Dim startDate As DateTime = DateTime.Parse(CPNdetaildgv.CurrentRow.Cells("BakingIntimeDataGridViewTextBoxColumn").Value)
                Dim Endtime As DateTime = DateTime.Now

                    Dim timeDifference As TimeSpan = Endtime.Subtract(startDate)

                Dim Bakinghours As Integer = CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value

                Dim Pendinghours As Double = Bakinghours - timeDifference.TotalHours
                    Dim overCompletionHours As Double = timeDifference.TotalHours - Bakinghours


                    If timeDifference.TotalHours < Bakinghours Then
                        MessageBox.Show($"Baking hours are not completed.Hours Remaining {Math.Round(Pendinghours, 2)}", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtScanStr.Text = ""
                        Exit Sub
                    ElseIf OverCompletionHours > 2 Then
                        MessageBox.Show($"Stage out is not allowed after 2 hours of completing the baking process. Over Time: {Math.Round(OverCompletionHours - 2, 2)} hours", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        txtScanStr.Text = ""
                        Exit Sub
                    End If

                CPNdetaildgv.CurrentRow.Cells("BakingoutoperatorDataGridViewTextBoxColumn").Value = currentUserName
                CPNdetaildgv.CurrentRow.Cells("BakingouttimeDataGridViewTextBoxColumn").Value = DateAndTime.Now

                Try
                    Me.Validate()
                    Me.BakingComponentDetailsBindingSource.EndEdit()
                    Me.BakingComponentDetailsTableAdapter.Update(Me.SigmaEmsDataSet.BakingComponentDetails)
                    'MessageBox.Show("Update successful")
                Catch ex As Exception
                    MessageBox.Show("Update failed: " & ex.Message)
                    End Try

                mailer.BakingAlert(Workorderdetailsdgv.CurrentRow.Cells("WorkorderNumberDataGridViewTextBoxColumn").Value, scannedPartNb, currentUserName, CPNdetaildgv.CurrentRow.Cells("BakingouttimeDataGridViewTextBoxColumn").Value)

            End If
            End If
        'Next

        If partNbLocated = False Then
            MessageBox.Show("Scanned Part Number is not found in the List")
        End If
    End Sub


    Private Sub UpdateComponentDetails_Click(sender As Object, e As EventArgs) Handles UpdateComponentDetails.Click
        Me.BakingComponentDetailsTableAdapter.Update(Me.SigmaEmsDataSet.BakingComponentDetails)
    End Sub

    Private Sub CPNdetaildgv_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles CPNdetaildgv.CellEndEdit

        If CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value Is Nothing Then
            CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").ReadOnly = False
        End If

    End Sub

    Private Sub CPNdetaildgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles CPNdetaildgv.CellClick

        If CPNdetaildgv.CurrentRow IsNot Nothing AndAlso
           (CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value Is Nothing OrElse
            CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value Is DBNull.Value) Then

            CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").ReadOnly = False
        ElseIf currentUserDbRoles.Contains("sig_editBakingdetails") Then
            CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").ReadOnly = False
        Else
            CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").ReadOnly = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles refreshbtn.Click
        mysig.GetBakingWorkorderdetails()
        Me.BakingWorderdetailsTableAdapter.Fill(Me.SigmaEmsDataSet.BakingWorderdetails)
    End Sub

    Private Sub btnbakein_MouseClick(sender As Object, e As MouseEventArgs)
        If btnbakein1.Checked Then
            btnbakein1.Checked = False
        Else
            btnbakein1.Checked = True
        End If
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        AddNewrowCPn()
    End Sub

    Public Sub AddNewrowCPn()

        Dim workorderid = Workorderdetailsdgv.CurrentRow.Cells("BakingWOIDDataGridViewTextBoxColumn").Value

        Dim Componentpartnumber = CPNdetaildgv.CurrentRow.Cells("ComponentPartNbDataGridViewTextBoxColumn").Value

        Dim Componentdescription = CPNdetaildgv.CurrentRow.Cells("CompDescriptionDataGridViewTextBoxColumn").Value

        Dim RequiredQty As Integer = CDbl(CPNdetaildgv.CurrentRow.Cells("QuantityDataGridViewTextBoxColumn").Value)

        'Dim TotalQty As Integer = dmStrArr(6)

        'Dim Igareceiptnumber As String = dmStrArr(3)

        'Dim Lotnumber = dmStrArr(2)

        'Dim ManufacturerDatecode = dmStrArr(5)

        Dim thickness = CPNdetaildgv.CurrentRow.Cells("Thickness").Value

        Dim MSLLevel = CPNdetaildgv.CurrentRow.Cells("MSLLevelDataGridViewTextBoxColumn").Value

        Dim bakingtemperature = CPNdetaildgv.CurrentRow.Cells("BakingTemperatureDataGridViewTextBoxColumn").Value

        Dim bakinghours = CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").Value


        Me.BakingComponentDetailsTableAdapter.InsertQuery(workorderid, Componentpartnumber, Componentdescription, RequiredQty, thickness, MSLLevel, bakingtemperature, bakinghours)

        Me.BakingComponentDetailsTableAdapter.Fill(Me.SigmaEmsDataSet.BakingComponentDetails, workorderid)

    End Sub

    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        If currentUserDbRoles.Contains("sig_editBakingdetails") Then
            CPNdetaildgv.CurrentRow.Cells("BakingIntimeDataGridViewTextBoxColumn").ReadOnly = False
            CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").ReadOnly = False
            CPNdetaildgv.CurrentRow.Cells("BakingoutoperatorDataGridViewTextBoxColumn").ReadOnly = False
            CPNdetaildgv.CurrentRow.Cells("BakingouttimeDataGridViewTextBoxColumn").ReadOnly = False
            CPNdetaildgv.CurrentRow.Cells("BakingInOperator").ReadOnly = False
            CPNdetaildgv.CurrentRow.Cells("BakinghoursDataGridViewTextBoxColumn").ReadOnly = True
            CPNdetaildgv.AllowUserToDeleteRows = True
        End If
    End Sub
End Class