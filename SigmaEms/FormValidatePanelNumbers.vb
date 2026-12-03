Imports System.IO
Imports System.Data
Imports System.Data.SqlClient

Public Class FormValidatePanelNumbers

    Dim SNbdata As New List(Of String)()

    Dim mysig As New SigmaDataHandler


    Private lastKeystrokeTime As DateTime
    Private isScannerInput As Boolean
    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown

        Dim currentKeystrokeTime As DateTime = DateTime.Now
        If (currentKeystrokeTime - lastKeystrokeTime).TotalMilliseconds > 5000 Then
            lastKeystrokeTime = DateTime.Now
        End If
        Dim delay As TimeSpan = currentKeystrokeTime - lastKeystrokeTime
        lastKeystrokeTime = currentKeystrokeTime

        If delay.TotalMilliseconds < 100 Then
            isScannerInput = True
        Else
            isScannerInput = False
        End If


        If e.KeyCode = Keys.Enter Then

            If txtpanelnumber.Text.Length < 2 Then
                MessageBox.Show("Scan Valid Workorder Number")
                txtSerialNb.Text = ""
                txtworkorder.Text = ""
                Exit Sub
            End If

            If txtSerialNb.TextLength > 0 Then
                SNbdata = mysig.getSNbdata(txtSerialNb.Text)

                If SNbdata.Count <= 0 Then
                    MessageBox.Show("Scan Valid Serial Number")
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                Dim serialnumberpanel = mysig.GetpanelnumberforsSN(txtSerialNb.Text)

                If txtpanelnumber.Text <> serialnumberpanel Then
                    MessageBox.Show("Scanned Serialnumber " & serialnumberpanel & " panelnumber is not matching with the " & txtpanelnumber.Text)
                    mysig.clearBuyoffpanels(txtworkorder.Text)
                    refreshData(txtworkorder.Text)
                    txtSerialNb.Text = ""
                    Exit Sub
                End If

                Dim serialnumber As String = txtSerialNb.Text.Trim()

                Dim duplicatefound As Boolean = DataGridView1.Rows.Cast(Of DataGridViewRow)().
                                               Any(Function(row) row.Cells(0).Value IsNot Nothing AndAlso row.Cells(0).Value.ToString() = serialnumber)

                Dim panelcount As Integer = Convert.ToInt32(boardperpanel.Text)


                If DataGridView1.Rows.Count = panelcount - 1 Then
                    MessageBox.Show("Validation for PanelNumber is Completed Scan New Panel Number")

                    mysig.updateBuyoffPanelnumbers(txtworkorder.Text, txtpanelnumber.Text)

                    DataGridView1.Rows.Clear()

                    txtSerialNb.Text = ""
                    Dim keyEventArgs As New KeyEventArgs(Keys.Enter)
                    txtworkorder_KeyDown(txtworkorder, keyEventArgs)
                    Exit Sub
                End If

                If Not duplicatefound Then
                    DataGridView1.Rows.Add(serialnumber)
                Else
                    MessageBox.Show("You have already scanned this Serial Number!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                End If


                'Dim rowIndex As Integer = DataGridView1.Rows.Add()

                'DataGridView1.Rows(rowIndex).Cells(0).Value = txtSerialNb.Text

                txtSerialNb.Text = ""

        End If

    End Sub

    Private Sub txtworkorder_KeyDown(sender As Object, e As KeyEventArgs) Handles txtworkorder.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtworkorder.TextLength > 0 Then
                'SNbdata.Clear()
                'SNbdata = mysig.getSNbdata(txtworkorder.Text)

                'If SNbdata.Count <= 0 Then
                '    MessageBox.Show("Scan Valid Serial Number")
                '    txtSerialNb.Text = ""
                '    Exit Sub
                'End If

                'txtworkorder.Text = SNbdata(3)


                refreshData(txtworkorder.Text)
                txtpanelnumber.Text = mysig.getRandomPanelNumber(txtworkorder.Text)

                boardperpanel.Text = mysig.getNbBoardsallocatedPerPanel(txtpanelnumber.Text)

            End If
        End If
    End Sub

    Public Sub refreshData(workordernumber As String)


        'Select Case workordernumber,WorkOrderQty,ProductCode,ProductDescription from workorder where WorkOrderNumber = @workordernumber
        Dim woData As List(Of String) = mysig.getworkorderdata(workordernumber)

        If woData.Count <= 0 Then
            MessageBox.Show("Scan Valid Workorder Number")
            txtworkorder.Text = ""
            Exit Sub
        End If

        lblproductcode.Text = woData(2)
        lbldescription.Text = woData(3)
        lblQty.Text = woData(1)

        Dim panelcount As Integer = mysig.getBuyoffPanelCount(workordernumber)
        Dim woQty As Integer = Convert.ToInt32(woData(1))
        Dim requiredPanels As Integer

        Select Case woQty
            Case < 20
                requiredPanels = 2
            Case 20 To 99
                requiredPanels = 5
            Case 100 To 500
                requiredPanels = 10
            Case Else
                requiredPanels = 25
        End Select

        lblminpanels.Text = requiredPanels

        LblValidatedpanel.Text = panelcount

    End Sub


    Private Sub FormValidatePanelNumbers_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub txtpanelnumber_Click(sender As Object, e As EventArgs) Handles txtpanelnumber.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub txtSerialNb_TextChanged(sender As Object, e As EventArgs) Handles txtSerialNb.TextChanged
        If Not isScannerInput Then
            txtSerialNb.Clear()
        End If
    End Sub
End Class