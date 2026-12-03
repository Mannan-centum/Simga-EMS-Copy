Public Class FrmPpRunVerify
    Dim sigmaDataHandler As New SigmaDataHandler()
    Private Sub txtCompPartNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCompPartNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            'txtFeederPos.Text = ""
            If txtCompPartNb.TextLength > 0 Then
                txtCompPartNb.Text = UCase(txtCompPartNb.Text)
                'txtFeederPos.Focus()
                If verifyLoading() = True Then
                    txtCompPartNb.Text = ""
                    txtCompPartNb.Focus()
                End If
            End If
        End If
    End Sub

    'Private Sub txtFeederPos_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFeederPos.KeyDown
    '    If e.KeyCode = Keys.Enter Then
    '        If txtFeederPos.TextLength > 0 And txtCompPartNb.TextLength > 0 Then
    '            If verifyLoading() = True Then
    '                txtCompPartNb.Text = ""
    '                txtFeederPos.Text = ""
    '                txtCompPartNb.Focus()
    '            End If
    '        End If
    '    End If
    'End Sub

    Private Function verifyLoading() As Boolean
        verifyLoading = False
        Dim compPartNb As String = trimProjectPrefix(txtCompPartNb.Text)
        'Dim compPartNb As String = Strings.Right(txtCompPartNb.Text, txtCompPartNb.Text.Length - 3) 'Remove first 3 characters project prefix
        'If Strings.Left(txtCompPartNb.Text, 4) = "AE01" Then 'Remove first 4 characters project prefix for specific projects
        '    compPartNb = Strings.Right(txtCompPartNb.Text, txtCompPartNb.Text.Length - 4)
        'End If

        'old method
        'For Each row As DataGridViewRow In FrmPpRun.PP_RunItemsDataGridView.Rows
        '    If row.Cells("ComponentPartNumber").Value = compPartNb Then
        '        FrmPpRun.PP_RunItemsDataGridView.CurrentCell = row.Cells("ComponentPartNumber")
        '        If row.Cells("FeederPosition").Value = txtFeederPos.Text Then
        '            row.Cells("VerifiedBy").Value = currentUserName
        '            verifyLoading = True
        '            row.DefaultCellStyle.BackColor = Color.PaleGreen
        '            LabelOkNotOk.Text = "OK"
        '        Else
        '            row.DefaultCellStyle.BackColor = Color.Tomato
        '            LabelOkNotOk.Text = "Not OK"
        '        End If
        '    End If
        'Next

        'New method: No need to  scan position number. Verification will be done to check if the correct part number
        'is loaded in the selected position.
        Dim row As DataGridViewRow = FrmPpRun.PP_RunItemsDataGridView.CurrentRow
        If UCase(row.Cells("ComponentPartNumber").Value) = compPartNb Then
            If Not IsDBNull(row.Cells("LoadedQty").Value) Then
                row.Cells("VerifiedBy").Value = currentUserName
                '
                If sigmaDataHandler.IsCommonFeederSetupAvailable(Convert.ToString(row.Cells("ComponentPartNumber").Value),
                                                            FrmPpRun.WorkOrderNumberMaskedTextBox.Text) Then

                    Dim anothertraceabilityNumber = sigmaDataHandler.GetAnotherTraceabilityNumber(FrmPpRun.WorkOrderNumberMaskedTextBox.Text,
                                                                                                  FrmPpRun.TraceabilityNumberTextBox.Text)

                    If Not anothertraceabilityNumber.IsNullOrWhiteSpace() Then

                        Dim runItemId = sigmaDataHandler.GetAnotherCpnAvailableForFillingDataForCommonFeederSetup(
                            row.Cells("ComponentPartNumber").Value, Convert.ToInt64(anothertraceabilityNumber))

                        sigmaDataHandler.UpdateLoadingVeficationForCommonFeederSetup(runItemId)

                    End If
                End If
                '

                verifyLoading = True
                row.DefaultCellStyle.BackColor = Color.PaleGreen
                LabelOkNotOk.Text = "OK"
                If Not row.Index = FrmPpRun.PP_RunItemsDataGridView.RowCount - 1 Then 'this is the last row
                    FrmPpRun.PP_RunItemsDataGridView.CurrentCell = FrmPpRun.PP_RunItemsDataGridView("FeederPosition", row.Index + 1)
                End If
            Else
                row.DefaultCellStyle.BackColor = Color.Tomato
                LabelOkNotOk.Text = "Not OK"
            End If
        Else
            row.DefaultCellStyle.BackColor = Color.Tomato
            MsgBox("Please scan correct part number")
        End If


        FrmPpRun.PP_RunItemsBindingSource.EndEdit()
        FrmPpRun.PP_RunItemsTableAdapter.Update(FrmPpRun.DataSetPp.PP_RunItems)

        LabelQtyVerified.Text = getVerifiedReelsCount()

    End Function

    Private Function getVerifiedReelsCount() As String
        Dim verifiedReels As Long = 0
        For Each row As DataGridViewRow In FrmPpRun.PP_RunItemsDataGridView.Rows
            If Not IsDBNull(row.Cells("VerifiedBy").Value) Then
                verifiedReels = verifiedReels + 1
            End If
        Next
        getVerifiedReelsCount = CStr(verifiedReels) & " of " & FrmPpRun.PP_RunItemsDataGridView.RowCount & " verified"
    End Function

    Private Sub FrmPpRunVerify_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LabelQtyVerified.Text = getVerifiedReelsCount()
    End Sub

End Class