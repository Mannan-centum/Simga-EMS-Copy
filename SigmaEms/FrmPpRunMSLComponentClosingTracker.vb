Public Class FrmPpRunMSLComponentClosingTracker
    Dim mySig As New SigmaDataHandler
    Private Sub PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles PP_Run_MSL_Tracking_ClosingDetailsBindingNavigatorSaveItem.Click

        save()
    End Sub

    Private Sub FrmPpRunMSLComponentClosingTracker_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPp.PP_Run' table. You can move, or remove it, as needed.

        'TODO: This line of code loads data into the 'DataSetPp.PP_Run' table. You can move, or remove it, as needed.

        'TODO: This line of code loads data into the 'DataSetPp.PP_Run_MSL_Tracking_ClosingDetails' table. You can move, or remove it, as needed.
        'Me.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter.Fill(Me.DataSetPp.PP_Run_MSL_Tracking_ClosingDetails)

    End Sub

    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim dmStrArr() As String
            Dim ScannedStr = txtScanStr.Text
            dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
            Dim dgv As DataGridView = Me.PP_Run_MSL_Tracking_ClosingDetailsDataGridView
            Dim scannedPartNb As String = dmStrArr(0)
            '   0               1                   2           3                   4                   5                 6
            'PartNUmber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManfacturerPartNumber ! Qty
            If UBound(dmStrArr) = 6 Or UBound(dmStrArr) = 10 Then
                For Each row As DataGridViewRow In dgv.Rows
                    If (UCase(row.Cells("PartNbw").Value) = scannedPartNb) Then
                        dgv.CurrentCell = dgv("PartNbw", row.Index)
                        Dim GRR = row.Cells("GRNNumber").Value
                        Dim Lot = row.Cells("LOTCode").Value
                        Dim MPN = row.Cells("MPN").Value
                        If GRR = UCase(dmStrArr(3)) And Lot = UCase(dmStrArr(2)) And MPN = UCase(dmStrArr(5)) Then
                            row.Cells("ClosedOperator").Value = currentUserName
                            row.Cells("ClosedDateTime").Value = Now
                            save()
                            dgv.CurrentRow.DefaultCellStyle.BackColor = Color.LawnGreen
                        End If
                    End If
                Next

            End If
            txtScanStr.Text = ""
        End If
    End Sub
    Private Sub save()
        Me.Validate()
        Me.PP_Run_MSL_Tracking_ClosingDetailsBindingSource.EndEdit()
        ' Me.TableAdapterManager.UpdateAll(Me.DataSetPp)
        Me.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter.Update(Me.DataSetPp.PP_Run_MSL_Tracking_ClosingDetails)
    End Sub

    Private Sub txtTraceNbFilter_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTraceNbFilter.KeyDown
        If e.KeyCode = Keys.Enter Then

            Me.DataSetPp.PP_Run.Clear()
            Me.DataSetPp.PP_TraceabilityLink.Clear()


            If txtTraceNbFilter.TextLength = 0 Then Exit Sub
            Dim PCBAPartnumber = mySig.getPCBPartnumberforTrsacebility(CLng(txtTraceNbFilter.Text))

            'If mySig.isTraceabilityCompleted(CLng(txtTraceNbFilter.Text)) = False Then 'Control implemented to block serial number linking if traceability is not completed - 2.0.0.59 - 12/05/2017
            '    MsgBox("Traceability not completed for this traceability number", MsgBoxStyle.Information)
            '    txtTraceNbFilter.Text = ""
            '    Exit Sub
            'End If
            Me.PP_RunTableAdapter.Fill(Me.DataSetPp.PP_Run)
            Application.DoEvents()
            Dim bs As BindingSource = Me.PP_RunBindingSource
            If txtTraceNbFilter.TextLength = 0 Then
                bs.RemoveFilter()
            Else
                If IsNumeric(Me.txtTraceNbFilter.Text) Then
                    bs.Filter = "TraceabilityNumber = " & Me.txtTraceNbFilter.Text
                    Me.PP_Run_MSL_Tracking_ClosingDetailsTableAdapter.Fill(Me.DataSetPp.PP_Run_MSL_Tracking_ClosingDetails, txtTraceNbFilter.Text)
                End If
            End If
            Application.DoEvents()

        End If
    End Sub


End Class