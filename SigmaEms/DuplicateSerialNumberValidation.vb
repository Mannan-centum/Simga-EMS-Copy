Imports System.IO
Imports System.Data


Public Class DuplicateSerialNumberValidation
    Dim SigmaDataHandler As New SigmaDataHandler

    Private Sub txtscan_KeyDown(sender As Object, e As KeyEventArgs) Handles txtscan.KeyDown

        If e.KeyCode = Keys.Enter Then

            Dim SNbdata As List(Of String) = SigmaDataHandler.getSNbdata(txtscan.Text)

            If SNbdata.Count = 0 Then
                MessageBox.Show($"SerialNumber {txtscan.Text} does not belong to any workorder ", "", MessageBoxButtons.OK)
                Return
                txtscan.Clear()
            End If


            If SigmaDataHandler.ISDespatched(txtscan.Text) > 0 Then
                MessageBox.Show("Scanned Serial Number is " & txtscan.Text & " is already shipped to Customer")
                Return
                txtscan.Clear()
            End If

            If SigmaDataHandler.BlockedSerialNbWIP(txtscan.Text, SNbdata(4)).Rows.Count > 0 Then
                MessageBox.Show("Scanned Serial Number is blocked  please contact quality to unblock " & txtscan.Text)
                Return
                txtscan.Clear()
            End If

            Dim wipStage = String.Empty
            wipStage = SNbdata(4).Substring(SNbdata(4).IndexOf("-") + 1)

            'If SigmaDataHandler.getProgramSpecifics("FrmStageOut", "stageduplicateSNVerification", SNbdata(4), SNbdata(5)) Then


            If wipStage.Contains(SNbdata(4)) Then
                SigmaDataHandler.InsertintoSNverification(SNbdata(1), SNbdata(3), txtscan.Text, SNbdata(6), SNbdata(5))
                ListBox1.Items.Add(txtscan.Text & " - " & wipStage)
                txtscan.Clear()
            End If

            'Else
            '    MessageBox.Show($"Serial Number Verification is not available in {wipStage} or Serial Number verification is not enables for Product Code {SNbdata(1)}")
            'End If

        End If

    End Sub
End Class