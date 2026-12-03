Public Class FrmLotVerification
    Dim baanLiveDBHandler As New baanLiveDbHandler
    Dim qtytovar As Integer = 0
    Private Sub btnStartVal_Click(sender As Object, e As EventArgs) Handles btnStartVal.Click
        If txtTransactionNumber.Text <> "" And txtWoRef.Text <> "" Then
            txtTransactionNumber.ReadOnly = True
            txtWoRef.ReadOnly = True
            qtytovar = 0
            baanLiveDBHandler.OpenConnection()
            qtytovar = baanLiveDBHandler.qtytovarifylotbyworef(txtWoRef.Text, txtTransactionNumber.Text)
            baanLiveDBHandler.CloseConnection()
            lblqtyvard.Text = VarifiedCPNdgv.Rows.Count & "/" & qtytovar & " Verified"
            Scnstr.ReadOnly = False
            Scnstr.Focus()
        Else
            MsgBox("Fill all fields", MsgBoxStyle.Exclamation)
        End If

    End Sub

    Private Sub Scnstr_KeyDown(sender As Object, e As KeyEventArgs) Handles Scnstr.KeyDown
        If e.KeyCode = Keys.Enter Then

            Dim varified As Integer = 0
            baanLiveDBHandler.OpenConnection()
            varified = baanLiveDBHandler.varifyLOTForACPN(txtWoRef.Text, Scnstr.Text.Split("!"c)(0), Scnstr.Text.Split("!"c)(2), txtTransactionNumber.Text)
            baanLiveDBHandler.CloseConnection()
            If varified > 0 Then

                VarifiedCPNdgv.Rows.Add(Scnstr.Text.Split("!"c)(0), Scnstr.Text.Split("!"c)(2))
                VarifiedCPNdgv.Update()

                Scnstr.Clear()
                Scnstr.Focus()
                lblqtyvard.Text = VarifiedCPNdgv.Rows.Count & "/" & qtytovar & " Verified"
                If VarifiedCPNdgv.Rows.Count = qtytovar Then
                    MsgBox("Verification Completed Successfully", MsgBoxStyle.Information)
                    txtTransactionNumber.ReadOnly = False
                    txtWoRef.ReadOnly = False
                    Scnstr.ReadOnly = True
                    lblqtyvard.Text = ""
                End If
            Else
                MsgBox("Verification failed for this component " & Scnstr.Text.Split("!"c)(0), MsgBoxStyle.Exclamation)
                Scnstr.Clear()
                Scnstr.Focus()
            End If
        End If
    End Sub

    Private Sub FrmLotVerification_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Cursor = Cursors.Arrow
    End Sub
End Class