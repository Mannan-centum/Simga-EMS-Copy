Public Class FrmManualTest

    Dim mySig As New SigmaDataHandler
    Private Sub TblManualTestStageBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblManualTestStageBindingNavigatorSaveItem.Click

        saveData()
    End Sub

    Private Sub FrmManualTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()

        If currentUserDbRoles.Contains("Sig_MTTestingApprover") Then
            GetReadOnlyFeilds()
            TestingEnable()

        ElseIf currentUserDbRoles.Contains("Sig_MTQualityApprover") Then
            GetReadOnlyFeilds()
            QualityEnable()
        Else
            TestingEnable()
            QualityEnable()
        End If
    End Sub

    Private Sub FrmManualTest_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        mySig.CloseConnection()
    End Sub

    Private Sub saveData()
        If Not QualityDoneDateTimeTextBox.Text = "" Then
            OrginalOutDateTimeTextBox.Text = Now
        End If

        Me.Validate()
        Me.TblManualTestStageBindingSource.EndEdit()
        Me.TblManualTestStageTableAdapter.Update(Me.DataSetRejectionFlow.TblManualTestStage)

        If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
            If mySig.isPendingForMT(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) = False Then

                Dim Stage = mySig.getStageForWoOpSlNumId(Me.WorkOrderOpSerialNbIDTextBox.Text)

                mySig.UpdateWipStageToExitRejectionFlow(Me.SerialNumberTextBox.Text, Stage)

                Me.DataSetRejectionFlow.WorkOrderInfoForASerialNb.Clear()
                Me.DataSetRejectionFlow.TblManualTestStage.Clear()
                txtSerialNb.Clear()
                txtSerialNb.Focus()
            End If

        End If

    End Sub

    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtSerialNb.Text = UCase(txtSerialNb.Text)
            If txtSerialNb.TextLength = 0 Then Exit Sub
            Me.WorkOrderInfoForASerialNbTableAdapter.Fill(Me.DataSetRejectionFlow.WorkOrderInfoForASerialNb, txtSerialNb.Text)
            If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then

                Me.TblManualTestStageTableAdapter.Fill(Me.DataSetRejectionFlow.TblManualTestStage, CInt(Me.WorkOrderOpSerialNbIDTextBox.Text))

                Dim StageIn As DataTable = New DataTable()
                StageIn = mySig.GetMTINDetails(WorkOrderOpSerialNbIDTextBox.Text)

                If StageIn.Rows.Count = 0 Then
                    If MessageBox.Show("Do you want to do the Manual Testing STAGE IN.?", "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                        mySig.UpdateMTStageIn(WorkOrderOpSerialNbIDTextBox.Text)
                        txtSerialNb.Clear()
                    End If
                    Exit Sub
                End If

            Else
                Me.DataSetRejectionFlow.TblManualTestStage.Clear()
                MsgBox("This serial number is not available for Manual Test", vbInformation)
            End If
            txtSerialNb.Clear()
        End If

    End Sub


    Private Sub PassFailComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles PassFailComboBox.SelectedIndexChanged

        If PassFailComboBox.SelectedIndex <> -1 Then

            If PassFailComboBox.Text = "Pass" Then
                ProductionByTextBox.Text = currentUserName
                ProductionDoneDateTimeTextBox.Text = Now
            Else
                ProductionByTextBox.Text = currentUserName
                ProductionDoneDateTimeTextBox.Text = ""
            End If
        End If

    End Sub

    Private Sub TestingPassFailComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TestingPassFailComboBox.SelectedIndexChanged

        If TestingPassFailComboBox.SelectedIndex <> -1 Then

            If ProductionDoneDateTimeTextBox.TextLength = 0 Then
                TestingPassFailComboBox.SelectedIndex = -1
                Exit Sub
            End If
            If TestingPassFailComboBox.Text = "Pass" Then

                Me.TestingVerifiedByTextBox.Text = currentUserName
                Me.TestingDoneDateTimeTextBox.Text = Now
            Else
                Me.TestingVerifiedByTextBox.Text = currentUserName
                Me.TestingDoneDateTimeTextBox.Text = ""
            End If

        End If

    End Sub

    Private Sub QualityPassFailComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles QualityPassFailComboBox.SelectedIndexChanged
        If QualityPassFailComboBox.SelectedIndex <> -1 Then

            If TestingDoneDateTimeTextBox.TextLength = 0 Then
                QualityPassFailComboBox.SelectedIndex = -1
                Exit Sub
            End If
            If QualityPassFailComboBox.Text = "Pass" Then
                Me.QualityVerifiedByTextBox.Text = currentUserName
                Me.QualityDoneDateTimeTextBox.Text = Now
            Else
                Me.QualityVerifiedByTextBox.Text = currentUserName
                Me.QualityDoneDateTimeTextBox.Text = ""
            End If

        End If
    End Sub

    Public Sub GetReadOnlyFeilds()
        LocationTextBox.ReadOnly = True
        BOMValueTextBox.ReadOnly = True
        LimitTextBox.ReadOnly = True
        MeasuredValueTextBox.ReadOnly = True
        PassFailComboBox.Enabled = False
    End Sub

    Public Sub TestingEnable()
        QualityPassFailComboBox.Enabled = False
        QualityVerifiedByTextBox.ReadOnly = True
        QualityVerifiedRemarksTextBox.ReadOnly = True
    End Sub
    Public Sub QualityEnable()
        TestingPassFailComboBox.Enabled = False
        TestingVerifiedByTextBox.ReadOnly = True
        TestingVerifiedRemarksTextBox.ReadOnly = True
    End Sub


End Class