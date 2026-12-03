Imports System.ComponentModel

Public Class FrmReworkMarry

    Public Property ReMarryId As Long

    Dim mySig As New SigmaDataHandler
    Dim newslnb
    Dim defectsubassslnb
    Private Sub FrmReworkMarry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()

    End Sub

    Private Sub FrmReworkMarry_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub txtDefectslno_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDefectslno.KeyDown
        defectsubassslnb = txtDefectslno.Text
        If e.KeyCode = Keys.Enter Then
            If Not mySig.isSubAssySlNbAlreadyExist(defectsubassslnb) Then
                txtNewslno.ReadOnly = True
                MsgBox("Scanned subassembly Serial number " + defectsubassslnb + " has not married with parent serial number " + FrmRework.txtSerialNb.Text + "")
                txtDefectslno.Clear()
                Exit Sub
            Else
                txtNewslno.ReadOnly = False
            End If
        End If
    End Sub

    Private Sub txtNewslno_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNewslno.KeyDown
        newslnb = txtNewslno.Text
        Dim wipStage As String = mySig.getWipStageForASerialNb(newslnb)
        Dim prdctcode = mySig.getProductCodefrmSubAss(txtDefectslno.Text)
        If e.KeyCode = Keys.Enter Then
            If mySig.isSubAssySlNbAlreadyExist(newslnb) Then
                MsgBox("Scanned SubAssembly Serial number " + newslnb + " has already married")
                txtNewslno.Clear()
                Exit Sub
            End If
            If mySig.getProductCodeForASerialNb(newslnb) <> prdctcode Then
                MsgBox("Serial number '" & newslnb & "' does not belong to product code '" & prdctcode & "'")
                txtNewslno.Clear()
                Exit Sub
            End If
            If wipStage <> "Closed" Then
                MsgBox("Serial number '" & newslnb & "' is pending for " & wipStage)
                txtNewslno.Clear()
                Exit Sub
            End If
        End If
    End Sub

    Private Sub btnSaveRemarry_Click(sender As Object, e As EventArgs) Handles btnSaveRemarry.Click
        newslnb = txtNewslno.Text
        Dim wipStage As String = mySig.getWipStageForASerialNb(newslnb)
        Dim prdctcode = mySig.getProductCodefrmSubAss(txtDefectslno.Text)

        If mySig.getProductCodeForASerialNb(newslnb) <> prdctcode Then
            MsgBox("Serial number '" & newslnb & "' does not belong to product code '" & prdctcode & "'")
            txtNewslno.Clear()
            Exit Sub
        End If
        If mySig.isSubAssySlNbAlreadyExist(newslnb) Then
            MsgBox("Scanned SubAssembly Serial number " + newslnb + " has already married")
            txtNewslno.Clear()
            Exit Sub
        End If
        If wipStage <> "Closed" Then
            MsgBox("Serial number '" & newslnb & "' is pending for " & wipStage)
            txtNewslno.Clear()
            Exit Sub
        End If
        If MsgBox("Please confirm the subassembly serial number " + newslnb + " to re-mmary with parent serial number " + FrmRework.txtSerialNb.Text + "",
                                  MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then
            txtDefectslno.Clear()
            txtNewslno.Clear()
            Exit Sub
        End If

        mySig.changeSubAssySlNbinRework(txtDefectslno.Text, newslnb)

        mySig.UpdateRejectionMarrySlNb(FrmRework.WorkOrderOpSerialNbIDTextBox.Text, txtDefectslno.Text, newslnb, ReMarryId)

        If Not FrmRework.MSLCompOtimTextBox.Text = "" Then
            FrmRework.MSLCompCtimTextBox.Text = Now
            MsgBox("Closing time updated for the MSL component.")
        End If

        FrmRework.Validate()
        FrmRework.ReworkBindingSource.EndEdit()
        FrmRework.ReworkTableAdapter.Update(FrmRework.DataSetPPC.Rework)
        If FrmRework.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
            If mySig.isPendingForRework(CLng(FrmRework.WorkOrderOpSerialNbIDTextBox.Text)) = False Then
                If FrmRework.ScrapDeclaredCheckBox.CheckState = CheckState.Checked Then
                    ' Scrap already confirmed when the user ticked the checkbox on FrmRework.
                    mySig.clearReworkWipStage(FrmRework.SerialNumberTextBox.Text, True)
                Else
                    mySig.clearReworkWipStage(FrmRework.SerialNumberTextBox.Text, False)
                    FrmRework.RejectionFlowEntry()
                End If
                FrmRework.DataSetPPC.WorkOrderInfoForASerialNb.Clear()
                FrmRework.DataSetPPC.Rework.Clear()
                FrmRework.txtSerialNb.Clear()
                FrmRework.txtfluxPartNo.Clear()
            End If
        End If
        txtDefectslno.Clear()
        txtNewslno.Clear()
        Me.Close()

    End Sub
End Class