Public Class FrmDockAudit

    Dim mySig As New SigmaDataHandler

    Private Sub DockAuditLotBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles DockAuditLotBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.DockAuditLotBindingSource.EndEdit()
        Me.DockAuditLotTableAdapter.Update(Me.DataSetQa.DockAuditLot)
        Me.DockAuditLotSerialNosBindingSource.EndEdit()
        Me.DockAuditLotSerialNosTableAdapter.Update(Me.DataSetQa.DockAuditLotSerialNos)
        Me.DockAuditLotSerialNosDefectsBindingSource.EndEdit()
        Me.DockAuditLotSerialNosDefectsTableAdapter.Update(Me.DataSetQa.DockAuditLotSerialNosDefects)
    End Sub

    Private Sub FrmDockAudit_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetQa.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        mySig.CloseConnection()
    End Sub

    Private Sub FrmDockAudit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DockAuditDefectsMasterTableAdapter.Fill(Me.DataSetQa.DockAuditDefectsMaster)
        Me.ProjectNamesForDockAuditTableAdapter.Fill(Me.DataSetQa.ProjectNamesForDockAudit)
        Me.DockAuditLotTableAdapter.Fill(Me.DataSetQa.DockAuditLot)
        cmbProject.SelectedIndex = -1
        cmbPrd.SelectedIndex = -1
        mySig.OpenConnection()
    End Sub

    Private Sub cmbProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProject.SelectedIndexChanged
        If cmbProject.SelectedIndex = -1 Then Exit Sub
        Me.PrdListForDockAuditTableAdapter.Fill(Me.DataSetQa.PrdListForDockAudit, cmbProject.SelectedValue)
        cmbPrd.SelectedIndex = -1
    End Sub

    Private Sub btnCreateNew_Click(sender As Object, e As EventArgs) Handles btnCreateNew.Click
        If cmbProject.SelectedIndex = -1 Or
            cmbPrd.SelectedIndex = -1 Or
            txtQtyOffered.TextLength = 0 Then

            MsgBox("Select the project, product and qty offered", MsgBoxStyle.Information)
            Exit Sub

        Else
            btnCreateNew.Enabled = False
            Dim dgv As DataGridView = Me.DockAuditLotDataGridView
            dgv.CurrentCell = dgv("DockAuditDate", dgv.RowCount - 1) 'select the new row
            dgv.CurrentRow.Cells("DockAuditDate").Value = Now
            dgv.CurrentRow.Cells("Project").Value = cmbProject.SelectedValue
            Dim prdArr() As String = Split(cmbPrd.Text, " --- ")
            dgv.CurrentRow.Cells("ProductCode").Value = prdArr(0)
            dgv.CurrentRow.Cells("ProductDescription").Value = prdArr(1)
            dgv.CurrentRow.Cells("QtyOffered").Value = txtQtyOffered.Text
            dgv.CurrentRow.Cells("AuditedBy").Value = currentUserName

            Me.DockAuditLotBindingSource.EndEdit()
            saveData()
            dgv.CurrentCell = dgv("DockAuditDate", dgv.RowCount - 2) 'select the last record
            cmbProject.SelectedIndex = -1
            cmbPrd.SelectedIndex = -1
            txtQtyOffered.Clear()
            btnCreateNew.Enabled = True
        End If

    End Sub

    Private Sub DockAuditLotDataGridView_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) Handles DockAuditLotDataGridView.CellBeginEdit
        Dim dgv As DataGridView = Me.DockAuditLotDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "DockAuditResult" Then
            If IsDBNull(dgv.CurrentRow.Cells("QtyInspected").Value) Then
                dgv.CurrentCell = dgv("QtyInspected", dgv.CurrentRow.Index)
                Exit Sub
            End If
            If CInt(dgv.CurrentRow.Cells("QtyInspected").Value) <> DockAuditLotSerialNosDataGridView.RowCount - 1 Then
                MsgBox("Scanned serial numbers count does not match with inspected qty", MsgBoxStyle.Information)
                dgv.CurrentCell = dgv("QtyInspected", dgv.CurrentRow.Index)
                Exit Sub
            End If
        End If
    End Sub

    Private Sub DockAuditLotDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DockAuditLotDataGridView.CellEnter
        Me.DockAuditLotSerialNosTableAdapter.Fill(Me.DataSetQa.DockAuditLotSerialNos, CInt(DockAuditLotDataGridView.CurrentRow.Cells("DockAuditID").Value))
        showSlNbCount()
    End Sub

    Private Sub DockAuditLotSerialNosDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DockAuditLotSerialNosDataGridView.CellEnter
        Me.DockAuditLotSerialNosDefectsTableAdapter.Fill(Me.DataSetQa.DockAuditLotSerialNosDefects, CInt(DockAuditLotSerialNosDataGridView.CurrentRow.Cells("DockAuditLotSerialNbID").Value))
        LabelSerialNb.Text = "Defects for serial no. " & DockAuditLotSerialNosDataGridView.CurrentRow.Cells("SerialNumber").Value
    End Sub

    Private Sub txtScanSlNbToAdd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanSlNbToAdd.KeyDown
        If e.KeyCode = Keys.Enter Then
            If IsDBNull(DockAuditLotDataGridView.CurrentRow.Cells("QtyInspected").Value) Then
                MsgBox("Update inspected qty before scanning serial numbers", MsgBoxStyle.Information)
                Exit Sub
            End If

            If txtScanSlNbToAdd.TextLength = 0 Then Exit Sub
            txtScanSlNbToAdd.Text = UCase(txtScanSlNbToAdd.Text)

            Dim dgv As DataGridView = Me.DockAuditLotSerialNosDataGridView
            If CInt(DockAuditLotDataGridView.CurrentRow.Cells("QtyInspected").Value) = dgv.RowCount - 1 Then
                MsgBox("Scanned serial numbers quantity cannot exceed inspected quantity", MsgBoxStyle.Information)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            Dim woPrdCode As String = mySig.getProductCodeForASerialNb(txtScanSlNbToAdd.Text)
            If woPrdCode <> DockAuditLotDataGridView.CurrentRow.Cells("ProductCode").Value Then
                MsgBox("Serial number '" & txtScanSlNbToAdd.Text & "' belongs to '" & woPrdCode & "' product code", MsgBoxStyle.Information)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            Dim wipStage As String = mySig.getWipStageForASerialNb(txtScanSlNbToAdd.Text)
            If wipStage <> "Closed" Then
                MsgBox("Serial number '" & txtScanSlNbToAdd.Text & "' is pending at WIP stage '" & wipStage & "'", MsgBoxStyle.Information)
                txtScanSlNbToAdd.Clear()
                Exit Sub
            End If

            dgv.CurrentCell = dgv("SerialNumber", dgv.RowCount - 1)
            dgv.CurrentRow.Cells("SerialNumber").Value = txtScanSlNbToAdd.Text
            DockAuditLotSerialNosBindingSource.EndEdit()
            dgv.CurrentCell = dgv("SerialNumber", dgv.RowCount - 1)
            DockAuditLotSerialNosTableAdapter.Update(Me.DataSetQa.DockAuditLotSerialNos)
            txtScanSlNbToAdd.Clear()
            showSlNbCount()
        End If
    End Sub

    Private Sub showSlNbCount()
        LabelInspectedQty.Text = "Count of Serial Nos:" & DockAuditLotSerialNosDataGridView.RowCount - 1
    End Sub

    Private Sub DockAuditLotSerialNosDefectsDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DockAuditLotSerialNosDefectsDataGridView.CellEndEdit
        If DockAuditLotSerialNosDefectsDataGridView.CurrentCell.OwningColumn.Name = "DefectCode" Then
            DockAuditLotSerialNosDefectsDataGridView.CurrentRow.Cells("DefectCategory").Value = mySig.getDockAuditDefectCategory(DockAuditLotSerialNosDefectsDataGridView.CurrentRow.Cells("DefectCode").Value)
        End If
    End Sub

    Private Sub DockAuditLotSerialNosDefectsDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DockAuditLotSerialNosDefectsDataGridView.CellContentClick
        If DockAuditLotSerialNosDefectsDataGridView.CurrentCell.OwningColumn.Name = "colBrowseFile" Then
            OpenFileDialog1.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*"
            If OpenFileDialog1.ShowDialog = DialogResult.OK Then
                Dim filePath As String = OpenFileDialog1.FileName
                DockAuditLotSerialNosDefectsDataGridView.CurrentRow.Cells("DefectFileLink").Value = filePath
                DockAuditLotSerialNosDefectsBindingSource.EndEdit()
                saveData()
            End If
        End If

        If TypeOf DockAuditLotSerialNosDefectsDataGridView.Columns(e.ColumnIndex) Is DataGridViewLinkColumn Then
            Dim fileName As String = DockAuditLotSerialNosDefectsDataGridView.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString()
            Process.Start(String.Format("{0}", fileName))
        End If
    End Sub

    Private Sub txtFilterPrd_TextChanged(sender As Object, e As EventArgs) Handles txtFilterPrd.TextChanged
        If txtFilterPrd.TextLength = 0 Then
            PrdListForDockAuditBindingSource.RemoveFilter()
        Else
            PrdListForDockAuditBindingSource.Filter = "Prd LIKE '%" & txtFilterPrd.Text & "%'"
        End If

    End Sub

    Private Sub txtScanSlNbToAdd_Enter(sender As Object, e As EventArgs) Handles txtScanSlNbToAdd.Enter
        saveData()
    End Sub

    Private Sub DockAuditLotSerialNosDataGridView_Enter(sender As Object, e As EventArgs) Handles DockAuditLotSerialNosDataGridView.Enter
        saveData()
    End Sub

End Class