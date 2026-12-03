Public Class FormUnblockLineStop
    Private Sub AutoLineStopBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles AutoLineStopBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.AutoLineStopBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetQa)

    End Sub

    Private Sub FormUnblockLineStop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetQa.AutoLineStop' table. You can move, or remove it, as needed.
        Me.AutoLineStopTableAdapter.Fill(Me.DataSetQa.AutoLineStop)

    End Sub

    Private Sub AutoLineStopAdvancedDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles AutoLineStopAdvancedDataGridView.CellEnter
        Dim wonb = AutoLineStopAdvancedDataGridView.CurrentRow.Cells("WorkOrderNumber").Value
        BtnUnblock.Text = "Unblock " & wonb
    End Sub

    Private Sub BtnUnblock_Click(sender As Object, e As EventArgs) Handles BtnUnblock.Click
        If TextBox1.Text = "" Then
            MsgBox("Action Taken Is Mandatory Field, Please Fill The Details")
            Exit Sub
        End If
        If MessageBox.Show("Are you sure you want to unblock?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) = DialogResult.OK Then
            If AutoLineStopAdvancedDataGridView.CurrentRow.Cells("UnBlockedBy").Value.Equals(DBNull.Value) Then
                AutoLineStopAdvancedDataGridView.CurrentRow.Cells("UnBlockedBy").Value = currentUserName & "(" & Now & ")"
                AutoLineStopAdvancedDataGridView.CurrentRow.Cells("Remarks").Value = TextBox1.Text
                AutoLineStopAdvancedDataGridView.CurrentRow.Cells("UnblockForTheDay").Value = chkUnblockForTheDay.Checked
                Me.Validate()
                Me.AutoLineStopBindingSource.EndEdit()
                Me.TableAdapterManager.UpdateAll(Me.DataSetQa)
            Else
                MsgBox("Already Unblocked")
            End If
        End If


    End Sub
End Class