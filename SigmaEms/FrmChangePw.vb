Imports System.Data.SqlClient

Public Class FrmChangePw
    Dim mySig As New SigmaDataHandler
    Dim SigmaConnStr As String = My.Settings.SigmaEmsConnectionString.ToString
    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click



        'check the valid user name and pw
        Dim SigmaConn As New SqlConnection(SigmaConnStr)

        SigmaConn.Open()
        Dim AesPasswordstr = mySig.GetAESPassword

        Dim AesEncryption As New AesEncryption
        If Not txtOldPw.Text.Equals(AesEncryption.Decrypt(AesPasswordstr)) Then
            Me.txtOldPw.Text = ""
            Me.TxtNewPw.Text = ""
            Me.TxtRetypeNewPw.Text = ""
            MsgBox("Old password incorrect", MsgBoxStyle.Exclamation)
            Exit Sub
        End If





        If Me.TxtNewPw.Text = Me.TxtRetypeNewPw.Text Then
            mySig.UpdatePassword(AesEncryption.Encrypt(TxtRetypeNewPw.Text))
            MsgBox("Password Changed Successfully", MsgBoxStyle.Information)
            Me.Hide()
            FrmSigmaEmsMain.Close()

            FrmLoginForm.ShowDialog()

        Else
            MsgBox("Retyped password does not match with new password", MsgBoxStyle.Exclamation)
        End If
        SigmaConn.Close()
    End Sub

    Private Sub FrmChangePw_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Text = "Change Password (User : " & FrmLoginForm.UsernameTextBox.Text & ")"
    End Sub

    Private Sub Cancel_Click(sender As Object, e As EventArgs) Handles Cancel.Click
        Me.Close()
        FrmLoginForm.ShowDialog()

    End Sub


End Class