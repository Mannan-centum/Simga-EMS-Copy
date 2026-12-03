Public Class FrmLotInspection

    Private Sub LotInspectionBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles LotInspectionBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.LotInspectionBindingSource.EndEdit()
        Me.LotInspectionTableAdapter.Update(Me.DataSetQa.LotInspection)
        Me.LotInspectionSerialNosBindingSource.EndEdit()
        Me.LotInspectionSerialNosTableAdapter.Update(Me.DataSetQa.LotInspectionSerialNos)
        Me.LotInspectionSerialNbDefectsBindingSource.EndEdit()
        Me.LotInspectionSerialNbDefectsTableAdapter.Update(Me.DataSetQa.LotInspectionSerialNbDefects)
    End Sub

    Private Sub FrmLotInspection_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetQa.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmLotInspection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DefectsListForLotInspectionTableAdapter.Fill(Me.DataSetQa.DefectsListForLotInspection)
        Me.LotInspectionTableAdapter.Fill(Me.DataSetQa.LotInspection)
        chkScanInspSlNbs.CheckState = CheckState.Unchecked
    End Sub

    Private Sub LotInspectionDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles LotInspectionDataGridView.CellEndEdit
        Dim dgv As DataGridView = Me.LotInspectionDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "LotInspectionResult" Then
            If MsgBox("Inspection result can't be modified after declaration. Are you sure you want to declare this lot as " & dgv.CurrentCell.Value & "?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.No Then
                dgv.CurrentCell.Value = "Pending"
                Exit Sub
            End If
            dgv.CurrentRow.Cells("LotInspectedBy").Value = currentUserName
            dgv.CurrentRow.Cells("LotInspectedDate").Value = Now
        End If
        'If dgv.CurrentCell.OwningColumn.Name = "LotInspectionResult" Then
        '    If String.IsNullOrEmpty(Convert.ToString(dgv.CurrentCell.Value)) Then
        '        dgv.CurrentCell.Value = "Pending"
        '    Else
        '        If MsgBox("Inspection result can't be modified after declaration. Are you sure you want to declare this lot as " & dgv.CurrentCell.Value & "?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question) = MsgBoxResult.No Then
        '            dgv.CurrentCell.Value = DBNull.Value
        '            Exit Sub
        '        End If
        '        dgv.CurrentRow.Cells("LotInspectedBy").Value = currentUserName
        '        dgv.CurrentRow.Cells("LotInspectedDate").Value = Now
        '    End If
        'End If
    End Sub

    Private Sub LotInspectionDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles LotInspectionDataGridView.CellEnter
        saveData()
        filterLabel.Text = "Filter by " & LotInspectionDataGridView.CurrentCell.OwningColumn.HeaderText.ToString
        Me.LotInspectionSerialNosTableAdapter.Fill(Me.DataSetQa.LotInspectionSerialNos, CInt(LotInspectionDataGridView.CurrentRow.Cells("LotID").Value))
        Me.LabelSerialNbInfo.Text = "Serial numbers for lot no. " & LotInspectionDataGridView.CurrentRow.Cells("LotNumber").Value & " (Lot Qty: " & LotInspectionSerialNosDataGridView.RowCount & ")"

        Dim inspResult As String = TryCast(LotInspectionDataGridView.CurrentRow.Cells("LotInspectionResult").Value, String)
        If inspResult Is Nothing Then inspResult = ""

        If Not currentUserDbRoles.Contains("Sig_LotInspection") Then
            makeReadOnly()
            If inspResult.Length > 0 Then
                If inspResult = "Rejected" Then
                    LotInspectionSerialNosDataGridView.Columns("ReScreenResult").ReadOnly = False
                    LotInspectionSerialNosDataGridView.Columns("ReScreenRemarks").ReadOnly = False
                    LotInspectionSerialNosDataGridView.Columns("InspectedSlNbYesNo").Visible = False
                End If
            End If
            Exit Sub
        End If

        If inspResult.Length = 0 Or inspResult = "Pending" Then
            makeReadOnly()
            LotInspectionDataGridView.CurrentRow.Cells("LotInspectionResult").ReadOnly = False
            LotInspectionDataGridView.CurrentRow.Cells("LotInspectionRemarks").ReadOnly = False
            LotInspectionSerialNbDefectsDataGridView.ReadOnly = False
            LotInspectionSerialNbDefectsDataGridView.AllowUserToDeleteRows = True
            'LotInspectionSerialNosDataGridView.Columns("InspectedSlNbYesNo").ReadOnly = False
            chkScanInspSlNbs.Visible = True
            LotInspectionSerialNosDataGridView.Columns("InspectionRemarks").ReadOnly = False
        Else
            If inspResult = "Accepted" Then
                makeReadOnly()
            End If
            If inspResult = "Rejected" Then
                makeReadOnly()
            End If
        End If
    End Sub

    Private Sub txtSlNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSlNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtSlNb.TextLength > 0 Then
                txtSlNb.Text = UCase(txtSlNb.Text)
                Dim slNbFound As Boolean = False
                For Each row As DataGridViewRow In LotInspectionSerialNosDataGridView.Rows
                    If row.Cells("SerialNumber").Value = txtSlNb.Text Then
                        slNbFound = True
                        LotInspectionSerialNosDataGridView.CurrentCell = LotInspectionSerialNosDataGridView("SerialNumber", row.Index)
                        If LotInspectionSerialNosDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.LightBlue Or
                            LotInspectionSerialNosDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.Tomato Then
                            row.DefaultCellStyle.BackColor = Color.Tomato
                            MsgBox("This serial number is already scanned. Check for duplicate if any.", MsgBoxStyle.Information)
                        Else
                            row.DefaultCellStyle.BackColor = Color.LightBlue
                            If chkScanInspSlNbs.CheckState = CheckState.Checked Then
                                row.Cells("InspectedSlNbYesNo").Value = True
                                saveData()
                            End If
                        End If
                    End If
                Next

                If slNbFound = False Then
                    MsgBox("Serial number '" & txtSlNb.Text & "' not found", MsgBoxStyle.Information)
                End If

                txtSlNb.Text = ""
                txtSlNb.Select()
            End If
        End If
    End Sub

    Private Sub makeReadOnly()
        For Each col As DataGridViewColumn In LotInspectionDataGridView.Columns
            col.ReadOnly = True
        Next
        For Each col As DataGridViewColumn In LotInspectionSerialNosDataGridView.Columns
            col.ReadOnly = True
        Next
        LotInspectionSerialNbDefectsDataGridView.ReadOnly = True
        LotInspectionSerialNbDefectsDataGridView.AllowUserToDeleteRows = False
        chkScanInspSlNbs.CheckState = CheckState.Unchecked
        chkScanInspSlNbs.Visible = False
    End Sub

    Private Sub LotInspectionSerialNosDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles LotInspectionSerialNosDataGridView.CellEndEdit
        Dim dgv As DataGridView = Me.LotInspectionSerialNosDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "ReScreenRemarks" Or dgv.CurrentCell.OwningColumn.Name = "ReScreenResult" Then
            dgv.CurrentRow.Cells("ReScreenDoneBy").Value = currentUserName
            dgv.CurrentRow.Cells("ReScreenDoneDate").Value = Now
        End If
    End Sub

    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Dim dgv As DataGridView = Me.LotInspectionDataGridView
        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
        If col.ValueType.ToString.Contains("String") Then
            Me.LotInspectionBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
        Else
            If IsNumeric(txtFilter.Text) Then
                Me.LotInspectionBindingSource.Filter = col.DataPropertyName.ToString & " = " & txtFilter.Text
            End If
        End If
        If txtFilter.TextLength = 0 Then Me.LotInspectionBindingSource.RemoveFilter()
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub LotInspectionSerialNosDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles LotInspectionSerialNosDataGridView.CellEnter
        Try
            Me.LotInspectionSerialNbDefectsTableAdapter.Fill(Me.DataSetQa.LotInspectionSerialNbDefects, CInt(LotInspectionSerialNosDataGridView.CurrentRow.Cells("LotSerialNumberID").Value))
            Me.DefectHistoryForSlNbTableAdapter.Fill(Me.DataSetQa.DefectHistoryForSlNb, LotInspectionSerialNosDataGridView.CurrentRow.Cells("SerialNumber").Value)
        Catch ex As Exception
        End Try
        Me.LabelDefectInfo.Text = "Defects for serial no. " & LotInspectionSerialNosDataGridView.CurrentRow.Cells("SerialNumber").Value
    End Sub

    Private Sub LotInspectionSerialNbDefectsDataGridView_RowValidated(sender As Object, e As DataGridViewCellEventArgs) Handles LotInspectionSerialNbDefectsDataGridView.RowValidated
        If LotInspectionSerialNbDefectsDataGridView.RowCount > 1 Then
            LotInspectionSerialNosDataGridView.CurrentRow.Cells("InspectionRemarks").Value = "Rejected"
        End If
        saveData()
    End Sub

    Private Sub LotInspectionSerialNbDefectsDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles LotInspectionSerialNbDefectsDataGridView.DataError

    End Sub
    Private Sub BtnFilterDate_Click(sender As Object, e As EventArgs) Handles BtnFilterDate.Click
        filterLabel.Text = "Filter by " & LotInspectionDataGridView.CurrentCell.OwningColumn.HeaderText.ToString
        Dim dgv As DataGridView = Me.LotInspectionDataGridView

        If dtpFromDate.Checked AndAlso dtpToDate.Checked Then
            Dim fromDate As Date = dtpFromDate.Value.Date
            Dim toDate As Date = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1) ' Set end of day for toDate

            If dgv.CurrentCell.OwningColumn.Name = "DataGridViewTextBoxColumn7" Then
                ' Assuming that LotCreatedDate is the name of the column you want to filter
                LotInspectionBindingSource.Filter = $"LotCreatedDate >= #{fromDate.ToString("yyyy-MM-dd HH:mm:ss")}# AND LotCreatedDate <= #{toDate.ToString("yyyy-MM-dd HH:mm:ss")}#"
            ElseIf dgv.CurrentCell.OwningColumn.Name = "LotInspectedDate" Then
                LotInspectionBindingSource.Filter = $"LotInspectedDate >= #{fromDate.ToString("yyyy-MM-dd HH:mm:ss")}# AND LotInspectedDate <= #{toDate.ToString("yyyy-MM-dd HH:mm:ss")}#"
            End If
        Else
            ' No date range selected, remove the filter
            LotInspectionBindingSource.RemoveFilter()
        End If
    End Sub



    Private Sub BtnClearfilter_Click(sender As Object, e As EventArgs) Handles BtnClearfilter.Click
        dtpFromDate.Checked = False
        dtpToDate.Checked = False
        LotInspectionBindingSource.RemoveFilter()
    End Sub


End Class