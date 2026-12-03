Public Class FormRejectionFlowRework

    ReadOnly sigmaDataHandler As New SigmaDataHandler
    Private Sub TblRejectionFlowRejectionsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblRejectionFlowRejectionsBindingNavigatorSaveItem.Click
        SaveData()
    End Sub


    Private Sub FormRejectionFlowRework_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        HideControles()

        FillDropDowns()

        sigmaDataHandler.OpenConnection()

        TextBoxSerialNumberScan.Focus()
    End Sub


    Private Sub TextBoxSerialNumberScan_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxSerialNumberScan.KeyDown

        If Not e.KeyCode = Keys.Enter Then
            Return
        End If

        Dim serialNumber = TextBoxSerialNumberScan.Text.Trim()

        TextBoxSerialNumberScan.Clear()

        If serialNumber.IsNullOrWhiteSpace() Then
            Return
        End If

        ClearSerialNumberData()

        'If Not sigmaDataHandler.isPendingForRework(serialNumber) Then
        '    MsgBox("This serial number is not available for debug", vbInformation)
        '    TextBoxSerialNumberScan.Focus()
        '    Return
        'End If

        FillSerialNumberData(serialNumber)
    End Sub

#Region "Clear Data"
    Private Sub ClearComboBoxIndex()
        FluxPartNumberComboBox.SelectedIndex = -1
    End Sub

    Private Sub ClearSerialNumberData()
        DataSetRejectionFlow.TblRejectionFlow.Clear()
        DataSetRejectionFlow.TblRejectionFlowRejections.Clear()
        DataSetRejectionFlow.DataTableWorkOrderDetails.Clear()
    End Sub
#End Region

#Region "Fill Data"
    Private Sub HideControles()
        ProductIDTextBox.Visible = False
        RejectionFlowIdTextBox.Visible = False
        RejectionIdTextBox.Visible = False
    End Sub

    Private Sub FillDropDowns()
        ClearComboBoxIndex()
    End Sub
    Private Sub FillSerialNumberData(serialNumber As String)
        TblRejectionFlowTableAdapter.Fill(Me.DataSetRejectionFlow.TblRejectionFlow, serialNumber)


        Dim rejectionFlowId = RejectionFlowIdTextBox.Text

        If Not rejectionFlowId.IsNullOrWhiteSpace() Then
            Me.TblRejectionFlowRejectionsTableAdapter.Fill(DataSetRejectionFlow.TblRejectionFlowRejections, rejectionFlowId)
            Me.DataTableWorkOrderDetailsTableAdapter.Fill(Me.DataSetRejectionFlow.DataTableWorkOrderDetails, serialNumber)
        End If
    End Sub
#End Region

#Region "Save Data"
    Private Sub SaveData()
        Try
            Validate()
            TblRejectionFlowRejectionsBindingSource.EndEdit()
            TblRejectionFlowRejectionsTableAdapter.Update(DataSetRejectionFlow.TblRejectionFlowRejections)

            ''change the status from debug to rework
            'If Me.WorkOrderOpSerialNbIDTextBox.TextLength > 0 Then
            '    If mySig.isDebugCompleted(CLng(Me.WorkOrderOpSerialNbIDTextBox.Text)) = True Then
            '        mySig.convertWipStageFromDebugToRework(Me.SerialNumberTextBox.Text)
            '    End If
            'End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub FormRejectionFlowRework_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If DataSetRejectionFlow.HasChanges() Then

            Dim dialogResult = MessageBox.Show("Would you like to save the changes?", "Sigma Ems",
                                               MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

            If dialogResult = DialogResult.Yes Then SaveData()
            If dialogResult = DialogResult.Cancel Then e.Cancel = True
        End If

        sigmaDataHandler.CloseConnection()
    End Sub

#End Region
End Class