Imports System.Data.SqlClient

Public Class FrmLoginForm
    Dim mySig As New SigmaDataHandler
    Dim SigmaConnStr As String = My.Settings.SigmaEmsConnectionString.ToString

    Private Sub FrmLoginForm_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F4 Then
            If validateUser() = 2 Then
                FrmUserPermissions.Close()
                FrmUserPermissions.Show()
            Else
                MsgBox("Admin authentication failed", MsgBoxStyle.Critical)
            End If

        End If



    End Sub

    Private Sub FrmLoginForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Logger.ConstructLogger()
        Logger.WriteEntry("--------------------------------------------------------")
        Logger.WriteEntry("Application Path : " & My.Application.Info.DirectoryPath)

        If My.Application.IsNetworkDeployed Then
            Logger.WriteEntry("Version : " & My.Application.Deployment.CurrentVersion.ToString)
            Me.Text = "Sigma (Version: " & My.Application.Deployment.CurrentVersion.ToString & ")"
        End If

        Me.UsernameTextBox.Text = SigmaEms.My.Settings.LastLoginName.ToString
        LnkLabelReports.TabStop = False
        LnkLabelWebReports.TabStop = False
        Me.KeyPreview = True
        Me.PasswordTextBox.Select()

    End Sub

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click


        If Not (System.Environment.UserDomainName.ToUpper.Contains("CENTUM") Or Environment.MachineName.ToLower() = "nxtsolectron01" Or System.Environment.MachineName.ToLower() = "fuji-aimex") Then
            MsgBox("Sigma can be used only in Centum domain login")
            Exit Sub
        End If

        If validateUser() > 0 Then
            If Me.PasswordTextBox.Text = "" Then
                FrmChangePw.Close()
                FrmChangePw.ShowDialog()
            Else
                If chkSelectStage.CheckState = CheckState.Checked Then
                    bookingStage = cmbAuthorisedStages.Text
                    FrmStageOut.Close()
                    FrmStageOut.ShowDialog()
                Else
                    FrmSigmaEmsMain.ShowDialog()
                End If
            End If

        End If
        Me.Close()

    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Me.Close()
    End Sub

    Private Sub LnkLabelReports_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkLabelReports.LinkClicked
        FrmReports.Close()
        FrmReports.Show()
    End Sub

    Private Sub LnkLabelWebReports_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkLabelWebReports.LinkClicked
        System.Diagnostics.Process.Start("http://ctmdb/reports/browse/EMS")
    End Sub

    Private Sub UsernameTextBox_Validated(sender As Object, e As EventArgs) Handles UsernameTextBox.Validated
        If Strings.Left(UsernameTextBox.Text, 1) = "e" Then
            If IsNumeric(UsernameTextBox.Text.Replace("e", "")) Then
                UsernameTextBox.Text = UCase(UsernameTextBox.Text)
            End If
        End If
        If Strings.Left(UCase(UsernameTextBox.Text), 2) = "CL" Then
            If IsNumeric(UCase(UsernameTextBox.Text).Replace("CL", "")) Then
                UsernameTextBox.Text = UCase(UsernameTextBox.Text)
            End If
        End If
    End Sub

    Private Sub chkSelectStage_CheckedChanged(sender As Object, e As EventArgs) Handles chkSelectStage.CheckedChanged
        If chkSelectStage.CheckState = CheckState.Checked Then
            If UsernameTextBox.Text.Length = 0 Then
                MsgBox("Enter the user name to select the stage", MsgBoxStyle.Information)
                Exit Sub
            End If
            If Not mySig.checkOperatorPresence(UsernameTextBox.Text) Then
                MsgBox("Enter the user name " & UsernameTextBox.Text & " is marked as absent in biometrics", MsgBoxStyle.Exclamation)
                'Dim mailer As New Mailer
                'mailer.senduseridsharingalert(UsernameTextBox.Text)
            End If


            Me.UsernameTextBox.Text = Replace(Me.UsernameTextBox.Text, " ", "")
                Me.AuthorisedStagesForAUserTableAdapter.Fill(Me.DataSetMaster.AuthorisedStagesForAUser, Me.UsernameTextBox.Text)
                cmbAuthorisedStages.SelectedIndex = -1
                cmbAuthorisedStages.Focus()
                cmbAuthorisedStages.DroppedDown = True
                UsernameTextBox.Enabled = False
                PasswordTextBox.Enabled = False

            Else
            Me.DataSetMaster.AuthorisedStagesForAUser.Clear()
        End If
    End Sub

    Private Sub UsernameTextBox_TextChanged(sender As Object, e As EventArgs) Handles UsernameTextBox.TextChanged
        Me.chkSelectStage.CheckState = CheckState.Unchecked

    End Sub

    Private Sub LogoPictureBox_Click(sender As Object, e As EventArgs) Handles LogoPictureBox.Click

    End Sub

    Private Function validateUser() As Integer

        Me.UsernameTextBox.Text = Replace(Me.UsernameTextBox.Text, " ", "")

        currentUserName = Me.UsernameTextBox.Text

        If Len(UsernameTextBox.Text) < 5 Then
            MsgBox("Invalid User Name")
            Return 0
        End If


        'check the valid user name and pw
        Dim SigmaConn As New SqlConnection(SigmaConnStr)
        Try
            SigmaConn.Open()
        Catch ex As Exception
            'MsgBox("Contact Software Team")
            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            Me.PasswordTextBox.Text = ""
            Return 0
        End Try





        Dim TrainimgExpDate As DataTable = New DataTable()
        TrainimgExpDate = mySig.GetTrainingExpDate(UsernameTextBox.Text)
        Dim ExpDate = TrainimgExpDate.Rows.Count
        If ExpDate > 0 Then
            Dim TrainingExpDate As DateTime = TrainimgExpDate.Rows(0)("TrainingExpDate")
            Dim aa = TrainingExpDate.Subtract(Now).TotalDays
            If TrainingExpDate.Subtract(Now).TotalDays < 0 Then
                MsgBox("Your Training Certification Is Expired. Please Contact Training Team", MsgBoxStyle.Critical)
                Return 0
            End If
        End If


        Dim TrainimgExpDays As DataTable = New DataTable()
        TrainimgExpDays = mySig.GetTrainingExpDays(UsernameTextBox.Text)

        If TrainimgExpDays.Rows.Count > 0 Then

            Dim days As String = TrainimgExpDays.Rows(0)("Days")

            If days < 11 Then

                MsgBox("Your Training Certification Is going to Expired within " + days + " Days.Kindly contact Training Department & Complete the Re-certifications Immediately", MsgBoxStyle.Critical)

            End If

        End If









        If chkSelectStage.CheckState = CheckState.Checked Then
            If cmbAuthorisedStages.SelectedIndex = -1 Then
                MsgBox("Select the stage and click 'OK'", MsgBoxStyle.Information)
                Return 0
            End If
        End If
        My.Settings.Item("LastLoginName") = currentUserName
        My.Settings.Save()
        Me.Hide()

        Dim AesPasswordstr = mySig.GetAESPassword

        Dim AesEncryption As New AesEncryption
        If mySig.CheckUserExists() > 0 Then
            If (Not PasswordTextBox.Text.Equals(AesEncryption.Decrypt(AesPasswordstr))) And PasswordTextBox.Text <> "" Then
                MsgBox("Wrong Password")
                PasswordTextBox.Text = ""
            ElseIf mySig.GetCommaSeperatedDbRoles.Contains("Sig_Admin") And PasswordTextBox.Text.Equals(AesEncryption.Decrypt(AesPasswordstr)) Then
                Return 2

            End If
        Else
            MsgBox("User Not Found")
            Return 0
        End If




        SigmaConn.Close()
        Return 1
    End Function

End Class
