Imports QRCoder

Public Class FrmViewUnitLocation
    Dim mysig As New SigmaDataHandler
    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown

        If e.KeyCode = Keys.Enter Then
            If txtSerialNb.TextLength > 0 Then

                If ComboBoxSlnb.SelectedIndex = 1 Then
                    txtSerialNb.Text = mysig.getParentSerialNumberForSubAssemblySerialNumber(txtSerialNb.Text)
                End If

                'Dim result As Tuple(Of String, String) = mysig.GetSerialNumberforSubassembleySdevicecode(txtSerialNb.Text)
                'If result IsNot Nothing AndAlso result.Item1 IsNot Nothing AndAlso result.Item1 <> "" Then
                '    txtSerialNb.Text = result.Item1
                'End If

                If txtSerialNb.Text.Contains("/") Then
                    Dim Serialnumber As String = txtSerialNb.Text
                    Dim idx As Integer = Serialnumber.IndexOf("/"c)
                    Serialnumber = If(idx > -1, Serialnumber.Substring(0, idx), Serialnumber)

                    Dim SNbdata = mysig.getSNbdata(Serialnumber)

                    If SNbdata.Count > 0 Then
                        If SNbdata(5).Contains("G10- GE SENSING EMEA") Then
                            txtSerialNb.Text = Serialnumber
                        End If
                    End If

                End If

                Try
                    Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.DataSetReports.WorkOrderDetailsForSerialNb, txtSerialNb.Text)
                Catch ex As Exception

                End Try
                Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.DataSetReports.ViewUnitLocWoOperations, txtSerialNb.Text)
                Me.MPNForBinCodeTableAdapter.Fill(Me.DataSetReports.MPNForBinCode, txtSerialNb.Text)
                txtslnbnospchar.Text = RemoveIllegalDirectoryCharacters(txtSerialNb.Text)
                If WipStageTextBox.Text.Contains("[]") Then
                    mysig.StripEmptyBracketsFromWipStage(txtSerialNb.Text)
                    Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.DataSetReports.WorkOrderDetailsForSerialNb, txtSerialNb.Text)
                End If
                If Not (WipStageTextBox.Text.Contains("["c) Or WipStageTextBox.Text.Contains("("c)) And WipStageTextBox.Text <> "001-KITTING" And Not WipStageTextBox.Text.Contains("Short Closed") Then
                    Dim currentStageGroup As String = ""
                    Dim currentStage As String = mysig.getCurrentStageForASerialNb(mysig.getWorkOrderIdForASerialNb(txtSerialNb.Text), txtSerialNb.Text, currentStageGroup)
                    If currentStage = "" Then
                        currentStageGroup = "Closed"
                        currentStage = "Closed"
                    End If
                    mysig.updateWipStageForASerialNb(txtSerialNb.Text, currentStage, currentStageGroup)
                End If
                Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.DataSetReports.WorkOrderDetailsForSerialNb, txtSerialNb.Text)
                Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.DataSetReports.ViewUnitLocWoOperations, txtSerialNb.Text)
                Me.MPNForBinCodeTableAdapter.Fill(Me.DataSetReports.MPNForBinCode, txtSerialNb.Text)
                txtslnbnospchar.Text = RemoveIllegalDirectoryCharacters(txtSerialNb.Text)
                'Try
                '    Dim traceabilitynumbers = mysig.TraceabilityApprovalrecrds(txtSerialNb.Text)

                '    If traceabilitynumbers.Count > 0 Then
                '        txtraceabiltynumbers.Text = traceabilitynumbers(0)
                '    End If
                'Catch ex As Exception

                'End Try



                Try
                    Dim prdid As Integer
                    Dim woid As Integer
                    mysig.getPrdIdAndWoIdForASerialNb(txtSerialNb.Text, prdid, woid)
                    Dim productchemistry = mysig.getproductchemistry(prdid)
                    If productchemistry <> "" Then
                        If productchemistry.Contains("Leaded") Then
                            PictureBox1.BackgroundImage = My.Resources.Leaded_removebg
                        Else
                            PictureBox1.BackgroundImage = My.Resources.LeadFree_removebg
                        End If
                    End If
                Catch ex As Exception

                End Try


                txtSerialNb.Text = ""

            End If

        End If
    End Sub

    ' "Failed At" column (added in code - the typed dataset has no FailedAtStage): the stage where each defect was found.
    ' Normal failures show the booking's own stage; a failure found at a rejection-flow retest stage shows
    ' "Rejection flow: 390-FUNCTIONAL TEST" (highlighted) although it is recorded on the original booking.
    Private Sub ShowFailedAtStages(woOpSlNbId As Long, bookingStage As String)
        Dim grid As DataGridView = WorkOrderOpSerialNbRejectionsDataGridView
        If Not grid.Columns.Contains("FailedAtStage") Then Return
        Dim retestStages As DataTable = mysig.GetFailedAtStagesForBooking(woOpSlNbId)
        For Each row As DataGridViewRow In grid.Rows
            If row.IsNewRow Then Continue For
            Dim drv As DataRowView = TryCast(row.DataBoundItem, DataRowView)
            If drv Is Nothing Then Continue For
            Dim defectCode As String = Convert.ToString(drv("DefectCode"))
            Dim location As String = If(IsDBNull(drv("ComponentLocation")), "", Convert.ToString(drv("ComponentLocation")))
            Dim failedAt As String = ""
            For Each m As DataRow In retestStages.Rows
                If Convert.ToString(m("DefectCode")) = defectCode AndAlso Convert.ToString(m("ComponentLocation")) = location AndAlso
                   Not IsDBNull(drv("RejectedDate")) AndAlso Convert.ToDateTime(m("RejectedDate")) = Convert.ToDateTime(drv("RejectedDate")) Then
                    failedAt = Convert.ToString(m("FailedAtStage"))
                    Exit For
                End If
            Next
            Dim cell As DataGridViewCell = row.Cells("FailedAtStage")
            If failedAt <> "" Then
                cell.Value = "Rejection flow: " & failedAt
                cell.Style.BackColor = Color.Orange
            Else
                cell.Value = bookingStage
                cell.Style.BackColor = Color.LightYellow
            End If
        Next
    End Sub

    Private Sub ViewUnitLocWoOperationsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ViewUnitLocWoOperationsDataGridView.CellEnter
        If Not IsDBNull(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value) Then
            Me.WorkOrderOpSerialNbRejectionsTableAdapter.Fill(Me.DataSetReports.WorkOrderOpSerialNbRejections,
                                          CInt(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value))
            ShowFailedAtStages(CLng(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value),
                               Convert.ToString(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("Stage").Value))
        Else
            Me.DataSetReports.WorkOrderOpSerialNbRejections.Clear()
        End If
    End Sub

    Private Sub btnClearLastOp_Click(sender As Object, e As EventArgs) Handles btnClearLastOp.Click
        btnClearLastOp.Enabled = False
        If SerialNumberTextBox.TextLength > 0 Then
            Dim slNb As String = SerialNumberTextBox.Text
            Dim mySig As New SigmaDataHandler
            mySig.clearLastOp(slNb)
            Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.DataSetReports.WorkOrderDetailsForSerialNb, slNb)
            Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.DataSetReports.ViewUnitLocWoOperations, slNb)
            Application.DoEvents()
            MsgBox("Last operation cleared", MsgBoxStyle.Information)
        End If
        btnClearLastOp.Enabled = True
    End Sub

    Private Sub FrmViewUnitLocation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If System.Environment.UserName = "satishkumar" Or System.Environment.UserName = "devesh.t" Or Environment.UserName = "harsha.av" Or Environment.UserName = "yeswanthg" Or Environment.UserName = "sujiths" Then
            btnClearLastOp.Visible = True
            ButtonClearLastOperationBulk.Visible = True
        Else
            btnClearLastOp.Visible = False
            ButtonClearLastOperationBulk.Visible = False
        End If
        'Try
        '    If currentUserDbRoles.Contains("Sig_ElephantMarker") Then
        '        btnMark.Enabled = True
        '        Me.Text = "Mark Elephant Chart"
        '    Else
        '        btnMark.Enabled = False

        '    End If
        'Catch ex As Exception
        '    btnMark.Enabled = False
        'End Try
        ComboBoxSlnb.SelectedIndex = 0
        mysig.OpenConnection()

        Dim failedAtCol As New DataGridViewTextBoxColumn With {.Name = "FailedAtStage", .HeaderText = "Failed At", .ReadOnly = True, .Width = 240}
        Dim insertAt As Integer = WorkOrderOpSerialNbRejectionsDataGridView.Columns.Count
        For Each c As DataGridViewColumn In WorkOrderOpSerialNbRejectionsDataGridView.Columns
            If c.DataPropertyName = "DefectCode" Then
                insertAt = c.Index + 1
                Exit For
            End If
        Next
        WorkOrderOpSerialNbRejectionsDataGridView.Columns.Insert(insertAt, failedAtCol)
    End Sub

    Private Sub ButtonClearLastOperationBulk_Click(sender As Object, e As EventArgs) Handles ButtonClearLastOperationBulk.Click
        Using formRevertSerialNumber As New FormRevertSerialNumbers
            formRevertSerialNumber.ShowDialog()
        End Using
    End Sub

    'Private Sub btnMark_Click(sender As Object, e As EventArgs) Handles btnMark.Click
    '    mysig.OpenConnection()
    '    Dim noOfCheckes As Integer = 0
    '    For Each row As DataGridViewRow In ViewUnitLocWoOperationsDataGridView.Rows
    '        If row.Cells("MarkElephant").Value = True Then
    '            mysig.markElephantChart(row.Cells("Emp").Value, mysig.GetUserNameasstring(row.Cells("Emp").Value), row.Cells("Stage").Value, "", row.Cells("OutDateTime").Value, ProjectTextBox.Text)
    '            noOfCheckes += 1
    '        End If
    '    Next
    '    If noOfCheckes > 0 Then
    '        mysig.insertElephantMarkedslnbs(SerialNumberTextBox.Text)
    '        MsgBox("Marked Successfully")
    '    End If

    '    mysig.CloseConnection()

    'End Sub
    Public Function RemoveIllegalDirectoryCharacters(input As String) As String
        Dim invalidChars As Char() = System.IO.Path.GetInvalidFileNameChars()
        Dim cleanName As String = New String(input.Where(Function(c) Not invalidChars.Contains(c)).ToArray())
        Return cleanName
    End Function

    Private Sub btnShowQr_Click(sender As Object, e As EventArgs) Handles btnShowQr.Click
        Try
            Dim qrGenerator As New QRCodeGenerator()
            Dim qrData As QRCodeData = qrGenerator.CreateQrCode(txtslnbnospchar.Text, QRCodeGenerator.ECCLevel.Q)
            Dim qrCode As New QRCode(qrData)
            Dim qrCodeImage As Bitmap = qrCode.GetGraphic(20)

            PictureBox1.BackgroundImage = qrCodeImage
        Catch ex As Exception
            MessageBox.Show("An error occurred while generating the QR code: " & ex.Message)
        End Try
    End Sub
End Class