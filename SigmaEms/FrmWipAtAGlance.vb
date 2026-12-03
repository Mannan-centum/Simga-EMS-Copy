Public Class FrmWipAtAGlance

    Dim mySig As New SigmaDataHandler



    Dim filterTxt As String = ""

    Private Sub FrmWipAtAGlance_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If mySig.ECNUpdateAccess(System.Environment.UserName) Then
            btnecnupdate.Visible = True
        End If

        If mySig.FQAUnblockAccess(System.Environment.UserName) Then
            btnFQAUnblock.Visible = True
        End If


        Me.WorkOrderListTableAdapter.Fill(Me.DataSetReports.WorkOrderList)
        Me.AutoScroll = True
    End Sub

    Private Sub WorkOrderListDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderListDataGridView.CellEnter
        Dim col As DataGridViewColumn = WorkOrderListDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.DataPropertyName.ToString
        Me.DataSetReports.WorkOrderWipQty.Columns("WipStage").MaxLength = 32767
        Me.WorkOrderWipQtyTableAdapter.Fill(Me.DataSetReports.WorkOrderWipQty, WorkOrderListDataGridView.CurrentRow.Cells("WorkOrderID").Value)
    End Sub

    Private Sub WorkOrderWipQtyDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderWipQtyDataGridView.CellEnter
        Me.WorkOrderWipStageSerialNbsTableAdapter.Fill(Me.DataSetReports.WorkOrderWipStageSerialNbs,
                                                       WorkOrderListDataGridView.CurrentRow.Cells("WorkOrderID").Value,
                                                       WorkOrderWipQtyDataGridView.CurrentRow.Cells("WipStage1").Value)
    End Sub

    Private Sub WorkOrderWipStageSerialNbsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderWipStageSerialNbsDataGridView.CellEnter
        Me.WorkOrderOpSerialNbsMoveHistoryTableAdapter.Fill(Me.DataSetReports.WorkOrderOpSerialNbsMoveHistory,
                                                            WorkOrderWipStageSerialNbsDataGridView.CurrentRow.Cells("SerialNumber1").Value)
    End Sub

    Private Sub WorkOrderOpSerialNbsMoveHistoryDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderOpSerialNbsMoveHistoryDataGridView.CellEnter
        Me.WorkOrderOpSerialNbRejectionsTableAdapter.Fill(Me.DataSetReports.WorkOrderOpSerialNbRejections,
                                                          CInt(WorkOrderOpSerialNbsMoveHistoryDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value))
    End Sub

    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        Dim bs As New BindingSource
        bs = Me.WorkOrderListBindingSource
        Dim dgv As DataGridView = Me.WorkOrderListDataGridView
        If dgv.RowCount = 0 Then Exit Sub

        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

        If filterTxt.Length = 0 Then
            filterTxt = "("
        Else
            filterTxt = filterTxt & " AND ("
        End If

        Dim splitArr() As String = Split(txtFilter.Text, ";")
        For i = 0 To UBound(splitArr)
            If col.ValueType.ToString.Contains("String") Then
                filterTxt = filterTxt & col.DataPropertyName.ToString & " LIKE '%" & splitArr(i) & "%' OR "
            Else
                filterTxt = filterTxt & col.DataPropertyName.ToString & " = " & splitArr(i) & " OR "
            End If
        Next
        filterTxt = filterTxt.Remove(filterTxt.Length - 4) & ")"

        Logger.WriteEntry("Filter string => " & filterTxt)

        bs.Filter = filterTxt
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        Else
            Me.DataSetReports.WorkOrderWipQty.Clear()
            Me.DataSetReports.WorkOrderWipStageSerialNbs.Clear()
            Me.DataSetReports.WorkOrderOpSerialNbsMoveHistory.Clear()
            Me.DataSetReports.WorkOrderOpSerialNbRejections.Clear()
        End If

    End Sub

    Private Sub clearFilters()
        Dim bs As New BindingSource
        bs = Me.WorkOrderListBindingSource
        bs.RemoveFilter()
        filterTxt = ""
        txtFilter.Text = ""
        Me.Refresh()
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        clearFilters()
    End Sub

    Private Sub btnecnupdate_Click(sender As Object, e As EventArgs) Handles btnecnupdate.Click
        Dim f2 As New FormUpdateECNNumber(WorkOrderListDataGridView.CurrentRow.Cells("DataGridViewTextBoxColumn2").Value.ToString())
        f2.ShowDialog()

    End Sub

    Private Sub btnFQAUnblock_Click(sender As Object, e As EventArgs) Handles btnFQAUnblock.Click
        Dim productcode As String = WorkOrderListDataGridView.CurrentRow.Cells("DataGridViewTextBoxColumn5").Value.ToString()

        mySig.InsertProgramSpecific(productcode)
        MsgBox("Unblocked Successfully")

    End Sub


End Class

