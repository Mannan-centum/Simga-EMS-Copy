Public Class FrmConcessionSerialNumberBlock
    Dim mySig As New SigmaDataHandler
    Private Sub FrmConcessionSerialNumberBlock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetMaster.TblConcessionSerialNumberBlock' table. You can move, or remove it, as needed.
        Me.TblConcessionSerialNumberBlockTableAdapter.Fill(Me.DataSetMaster.TblConcessionSerialNumberBlock)

    End Sub

    Private Sub TblConcessionSerialNumberBlockBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblConcessionSerialNumberBlockBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblConcessionSerialNumberBlockBindingSource.EndEdit()
        TblConcessionSerialNumberBlockTableAdapter.Update(Me.DataSetMaster.TblConcessionSerialNumberBlock)

        Me.TableAdapterManager.UpdateAll(Me.DataSetMaster)
    End Sub
    Private Sub TblConcessionSerialNumberBlockDataGridView_RowLeave(sender As Object, e As DataGridViewCellEventArgs)
        Me.Validate()
        Me.TblConcessionSerialNumberBlockBindingSource.EndEdit()
        TblConcessionSerialNumberBlockTableAdapter.Update(Me.DataSetMaster.TblConcessionSerialNumberBlock)
    End Sub
    'Private Sub TblConcessionSerialNumberBlockDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs)
    '    ' Check if the edited cell is in the "BlockStatus" column
    '    If e.ColumnIndex = TblConcessionSerialNumberBlockDataGridView.Columns("BlockStatus").Index Then
    '        Dim dgv As DataGridView = TblConcessionSerialNumberBlockDataGridView

    '        ' Check if the "BlockStatus" value is not DBNull and not an empty string
    '        If dgv.CurrentRow.Cells("BlockStatus").Value IsNot DBNull.Value AndAlso dgv.CurrentRow.Cells("BlockStatus").Value.ToString() <> "" Then
    '            ' Check the selected value in the "BlockStatus" ComboBox
    '            Select Case dgv.CurrentRow.Cells("BlockStatus").Value.ToString().ToUpper()
    '                Case "BLOCK"
    '                    ' Update "BlockedBy" and "BlockedDate"
    '                    dgv.CurrentRow.Cells("BlockedBy").Value = currentUserName
    '                    dgv.CurrentRow.Cells("BlockedDate").Value = Now
    '                Case "UNBLOCK"
    '                    ' Update "UnblockedBy" and "UnblockedDate"
    '                    dgv.CurrentRow.Cells("UnblockedBy").Value = currentUserName
    '                    dgv.CurrentRow.Cells("UnblockedDate").Value = Now
    '            End Select
    '        End If
    '    End If
    ' End Sub
    Private Sub TblConcessionSerialNumberBlockDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles TblConcessionSerialNumberBlockDataGridView.CellEndEdit
        Dim dgv As DataGridView = TblConcessionSerialNumberBlockDataGridView
        If e.ColumnIndex = TblConcessionSerialNumberBlockDataGridView.Columns("CustomerSerialNumber").Index Then
            dgv.CurrentRow.Cells("SerialNumber").Value = mySig.GetCentumSerialNb(dgv.CurrentRow.Cells("CustomerSerialNumber").Value)
        End If

        ' Check if the edited cell is in the "BlockStatus" column
        If e.ColumnIndex = TblConcessionSerialNumberBlockDataGridView.Columns("BlockStatus").Index Then


            ' Check if the "BlockStatus" value is not DBNull and not an empty string
            If dgv.CurrentRow.Cells("BlockStatus").Value IsNot DBNull.Value AndAlso dgv.CurrentRow.Cells("BlockStatus").Value.ToString() <> "" Then
                ' Check the selected value in the "BlockStatus" ComboBox
                Select Case dgv.CurrentRow.Cells("BlockStatus").Value.ToString().ToUpper()
                    Case "BLOCK"
                        ' Update "BlockedBy" and "BlockedDate"
                        dgv.CurrentRow.Cells("BlockedBy").Value = currentUserName
                        dgv.CurrentRow.Cells("BlockedDate").Value = Now
                    Case "UNBLOCK"
                        ' Update "UnblockedBy" and "UnblockedDate"
                        dgv.CurrentRow.Cells("UnblockedBy").Value = currentUserName
                        dgv.CurrentRow.Cells("UnblockedDate").Value = Now
                End Select
            End If
        End If
    End Sub


End Class