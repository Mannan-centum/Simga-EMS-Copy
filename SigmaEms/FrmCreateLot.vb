Public Class FrmCreateLot

    Dim mySig As New SigmaDataHandler

    Private Sub FrmCreateLot_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub FrmCreateLot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.LotInspectionTableAdapter.Fill(Me.DataSetQa.LotInspection)
        Me.ProductsListForLotInspectionTableAdapter.Fill(Me.DataSetQa.ProductsListForLotInspection)
        cmbProduct.SelectedIndex = -1
        txtFromDate.Text = Format(Now(), "dd-MMM-yyyy") & " 12:00 AM"
        txtToDate.Text = Format(Now(), "dd-MMM-yyyy") & " 11:59 PM"
        mySig.OpenConnection()
        For Each col As DataGridViewColumn In ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProduct.SelectedIndexChanged
        If cmbProduct.SelectedIndex >= 0 Then
            Me.DataSetQa.eSig_SerialNumbersForLotCreation.Clear()
            Me.DataSetQa.eSig_SerialNumbersForLotCreationRejectedLot.Clear()
            Me.FQAStagesForAProductTableAdapter.Fill(Me.DataSetQa.FQAStagesForAProduct, cmbProduct.SelectedValue)
            cmbStage.SelectedIndex = -1
        End If
    End Sub

    Private Sub cmbStage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStage.SelectedIndexChanged
        If cmbStage.SelectedIndex >= 0 Then
            Me.DataSetQa.eSig_SerialNumbersForLotCreation.Clear()
            Me.DataSetQa.eSig_SerialNumbersForLotCreationRejectedLot.Clear()
        End If
    End Sub

    Private Sub DateTimePickerFromDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerFromDate.ValueChanged
        txtFromDate.Text = Format(DateTimePickerFromDate.Value, "dd-MMM-yyyy") & " 12:00 AM"
    End Sub

    Private Sub DateTimePickerToDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerToDate.ValueChanged
        txtToDate.Text = Format(DateTimePickerToDate.Value, "dd-MMM-yyyy") & " 11:59 PM"
    End Sub

    Private Sub btnLoadSlNbs_Click(sender As Object, e As EventArgs) Handles btnLoadSlNbs.Click
        Me.DataSetQa.eSig_SerialNumbersForLotCreation.Clear()
        Me.DataSetQa.eSig_SerialNumbersForLotCreationRejectedLot.Clear()
        Me.StatusLabel.Text = "Loading . . ."
        Application.DoEvents()
        If cmbProduct.SelectedIndex >= 0 And cmbStage.SelectedIndex >= 0 Then
            Me.ESig_SerialNumbersForLotCreationTableAdapter.Fill(Me.DataSetQa.eSig_SerialNumbersForLotCreation,
                                                                 cmbProduct.SelectedValue,
                                                                 cmbStage.Text,
                                                                 CDate(txtFromDate.Text),
                                                                 CDate(txtToDate.Text))
        End If
        Me.ESig_SerialNumbersForLotCreationRejectedLotTableAdapter.Fill(Me.DataSetQa.eSig_SerialNumbersForLotCreationRejectedLot, cmbProduct.SelectedValue)

        'Remove duplicate serial numbers if it is rejected from different lots-----------
        Dim slNbsDic As New Dictionary(Of String, String)
        slNbsDic.Clear()
        For Each row As DataGridViewRow In ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Rows
            If slNbsDic.ContainsKey(row.Cells("rejSerialNumber").Value) Then
                'ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Rows.Remove(row)
                row.Visible = False
            Else
                slNbsDic.Add(row.Cells("rejSerialNumber").Value, row.Cells("rejSerialNumber").Value)
            End If
        Next
        'End of remove duplicates----------

        Me.StatusLabel.Text = "Fresh: " & Me.ESig_SerialNumbersForLotCreationDataGridView.RowCount & "  Re-screen: " &
                                slNbsDic.Count & " serial numbers found"
    End Sub

    Private Sub btnCheckSelectedRows_Click(sender As Object, e As EventArgs) Handles btnCheckSelectedRows.Click
        For Each row As DataGridViewRow In ESig_SerialNumbersForLotCreationDataGridView.Rows
            If row.Selected = True Then row.Cells("colSelect").Value = True
        Next
        For Each row As DataGridViewRow In ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Rows
            If row.Selected = True And row.Visible = True Then row.Cells("rejColSelect").Value = True
        Next
    End Sub

    Private Sub btnUncheckAll_Click(sender As Object, e As EventArgs) Handles btnUncheckAll.Click
        For Each row As DataGridViewRow In ESig_SerialNumbersForLotCreationDataGridView.Rows
            row.Cells("colSelect").Value = False
        Next
        For Each row As DataGridViewRow In ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Rows
            row.Cells("rejColSelect").Value = False
        Next
    End Sub

    Private Sub LotInspectionDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles LotInspectionDataGridView.CellEnter
        Me.LotInspectionSerialNosTableAdapter.Fill(Me.DataSetQa.LotInspectionSerialNos, CInt(LotInspectionDataGridView.CurrentRow.Cells("LotID").Value))
        Me.LabelSerialNbInfo.Text = "Serial numbers for lot no. " & LotInspectionDataGridView.CurrentRow.Cells("LotNumber").Value
    End Sub

    Private Sub btnCreateLot_Click(sender As Object, e As EventArgs) Handles btnCreateLot.Click
        Dim selectedRowCount As Long = 0
        For Each row As DataGridViewRow In ESig_SerialNumbersForLotCreationDataGridView.Rows
            If row.Cells("colSelect").Value = True Then
                selectedRowCount = selectedRowCount + 1
            End If
        Next

        Dim rejectedSlNbsSelectedRowCount As Long = 0
        For Each rejSlNbsRow As DataGridViewRow In ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Rows
            If rejSlNbsRow.Cells("rejColSelect").Value = True Then
                rejectedSlNbsSelectedRowCount = rejectedSlNbsSelectedRowCount + 1
            End If
        Next

        If selectedRowCount + rejectedSlNbsSelectedRowCount = 0 Then
            MsgBox("No serial numbers selected for creating lot", MsgBoxStyle.Information)
            Exit Sub
        End If
        If MsgBox("Lot will be created for " & selectedRowCount + rejectedSlNbsSelectedRowCount & " serial numbers. Are you sure?", MsgBoxStyle.YesNo) = MsgBoxResult.No Then
            Exit Sub
        End If

        Dim lotType As String = ""
        If selectedRowCount > 0 And rejectedSlNbsSelectedRowCount = 0 Then
            lotType = "Fresh"
        End If
        If selectedRowCount = 0 And rejectedSlNbsSelectedRowCount > 0 Then
            lotType = "Screened"
        End If
        If selectedRowCount > 0 And rejectedSlNbsSelectedRowCount > 0 Then
            lotType = "Fresh & Screened"
        End If

        Dim lotId As Long = mySig.createLot(cmbProduct.SelectedValue, currentUserName, lotType)
        For Each row As DataGridViewRow In ESig_SerialNumbersForLotCreationDataGridView.Rows
            If row.Cells("colSelect").Value = True Then
                mySig.appendLotSerialNbs(lotId, row.Cells("SerialNumber").Value, "Fresh", "", 0)
            End If
        Next

        For Each rejRow As DataGridViewRow In ESig_SerialNumbersForLotCreationRejectedLotDataGridView.Rows
            If rejRow.Cells("rejColSelect").Value = True Then
                Dim reScreenRemarks As String = TryCast(rejRow.Cells("OldReScreenRemarks").Value, String)
                If reScreenRemarks Is Nothing Then reScreenRemarks = ""
                mySig.appendLotSerialNbs(lotId, rejRow.Cells("rejSerialNumber").Value, "Screened",
                                         reScreenRemarks, rejRow.Cells("LastLotDefectCount").Value)
            End If
        Next

        Me.LotInspectionTableAdapter.Fill(Me.DataSetQa.LotInspection)
        Me.DataSetQa.eSig_SerialNumbersForLotCreation.Clear()
        Me.DataSetQa.eSig_SerialNumbersForLotCreationRejectedLot.Clear()
        StatusLabel.Text = "Lot Created"
        Application.DoEvents()
    End Sub

End Class