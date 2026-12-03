Public Class FrmReworkChecklist

    Dim mySig As New SigmaDataHandler
    Dim WoOpSlNbrejectid
    Private Sub FrmReworkChecklist_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        'Me.Validate()
        'Me.WoReworkChecklistBindingSource.EndEdit()
        'If Me.DataSetPPC.HasChanges() Then
        '    Dim res As VariantType
        '    res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
        '    If res = MsgBoxResult.Yes Then save()
        '    If res = MsgBoxResult.Cancel Then e.Cancel = True
        'End If
        mySig.CloseConnection()
    End Sub

    Private Sub FrmReworkChecklist_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        mySig.OpenConnection()
        WoOpSlNbrejectid = mySig.getRejectIdforLoc(FrmRework.WorkOrderOpSerialNbIDTextBox.Text, FrmRework.ComponentLocationTextBox.Text)

        'TODO: This line of code loads data into the 'DataSetPPC.WoReworkChecklist' table. You can move, or remove it, as needed.
        Me.WoReworkChecklistTableAdapter.Fill(Me.DataSetPPC.WoReworkChecklist, WoOpSlNbrejectid)
    End Sub

    Private Sub WoReworkChecklistBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles WoReworkChecklistBindingNavigatorSaveItem.Click
        save()
    End Sub

    Private Sub save()

        Me.Validate()
        Me.WoReworkChecklistBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetPPC)
        For Each row In WoReworkChecklistDataGridView.Rows
            If mySig.isreworkchecklistallfilled(WoOpSlNbrejectid).Rows.Count > 0 Then

                MsgBox("Please enter all  the fields!...")
                Exit Sub
            Else
                Me.Close()
            End If
            Exit For
        Next
    End Sub

    Private Sub WoReworkChecklistDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles WoReworkChecklistDataGridView.CellClick

        'If mySig.isreworkchecklistfilled(WoOpSlNbrejectid).Rows.Count > 0 Then
        '    Me.Validate()
        '    Me.WoReworkChecklistBindingSource.EndEdit()
        '    WoReworkChecklistDataGridView.AllowUserToAddRows = False
        '    'Exit Sub
        'Else
        '    WoReworkChecklistDataGridView.AllowUserToAddRows = True
        'End If

        WoReworkChecklistDataGridView.CurrentRow.Cells("WoOpSlNbRejectIDDataGridViewTextBoxColumn").Value = WoOpSlNbrejectid
        WoReworkChecklistDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbIDDataGridViewTextBoxColumn").Value = FrmRework.WorkOrderOpSerialNbIDTextBox.Text

        If WoReworkChecklistDataGridView.CurrentCell.OwningColumn.DataPropertyName = "VerifiedBy" Then
            WoReworkChecklistDataGridView.CurrentCell.Value = currentUserName
        End If
        'If WoReworkChecklistDataGridView.CurrentCell.OwningColumn.DataPropertyName = "ActualCompVal" Then
        '    WoReworkChecklistDataGridView.CurrentRow.Cells("NominalCompValDataGridViewTextBoxColumn").Value = WoReworkChecklistDataGridView.CurrentRow.Cells("NominalCompValDataGridViewTextBoxColumn").Value & "µ"
        'End If
    End Sub


    'Private Sub WoReworkChecklistDataGridView_CellLeave(sender As Object, e As DataGridViewCellEventArgs) Handles WoReworkChecklistDataGridView.CellLeave

    '    If Not System.Text.RegularExpressions.Regex.IsMatch(WoReworkChecklistDataGridView.CurrentRow.Cells("WoOpSlNbRejectIDDataGridViewTextBoxColumn").Value, "[^0-9]") Then
    '        MsgBox("Please enter numbers.")
    '        WoReworkChecklistDataGridView.CurrentRow.Cells("WoOpSlNbRejectIDDataGridViewTextBoxColumn").Value = WoReworkChecklistDataGridView.CurrentRow.Cells("WoOpSlNbRejectIDDataGridViewTextBoxColumn").Value - 1
    '        Exit Sub
    '    End If
    'End Sub
End Class