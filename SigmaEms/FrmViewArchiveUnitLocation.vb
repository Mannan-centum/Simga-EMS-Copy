Public Class FrmViewArchiveUnitLocation
    Private Sub WorkOrderOpSerialNbRejectionsDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderOpSerialNbRejectionsDataGridView.CellContentClick

    End Sub



    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtSerialNb.TextLength > 0 Then
                Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.SigmaEmsArchiveDataset1.WorkOrderDetailsForSerialNb, txtSerialNb.Text)
                Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.SigmaEmsArchiveDataset.ViewUnitLocWoOperations, txtSerialNb.Text)
                txtSerialNb.Text = ""
            End If
        End If
    End Sub

    Private Sub ViewUnitLocWoOperationsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ViewUnitLocWoOperationsDataGridView.CellEnter
        If Not IsDBNull(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value) Then
            Me.WorkOrderOpSerialNbRejections1TableAdapter.Fill(Me.SigmaEmsArchiveDataset.WorkOrderOpSerialNbRejections1,
                                          CInt(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value))
        Else
            Me.SigmaEmsArchiveDataset.WorkOrderOpSerialNbRejections.Clear()
        End If
    End Sub

    Private Sub btnClearLastOp_Click(sender As Object, e As EventArgs)
        'btnClearLastOp.Enabled = False
        If SerialNumberTextBox.TextLength > 0 Then
            Dim slNb As String = SerialNumberTextBox.Text
            Dim mySig As New SigmaDataHandler
            mySig.OpenConnection()
            mySig.clearLastOp(slNb)
            mySig.CloseConnection()
            Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.SigmaEmsArchiveDataset.WorkOrderDetailsForSerialNb, slNb)
            Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.SigmaEmsArchiveDataset.ViewUnitLocWoOperations, slNb)
            Application.DoEvents()
            MsgBox("Last operation cleared", MsgBoxStyle.Information)
        End If
        ' btnClearLastOp.Enabled = True
    End Sub

    Private Sub FrmViewUnitLocation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If System.Environment.UserName = "satishkumar" Or System.Environment.UserName = "nagashreedr" Or Environment.UserName = "raginik" Or Environment.UserName = "yeswanthg" Or Environment.UserName = "bhavanabm" Or Environment.UserName = "sujiths" Then
            'btnClearLastOp.Visible = True
            'ButtonClearLastOperationBulk.Visible = True
        Else
            'btnClearLastOp.Visible = False
            'ButtonClearLastOperationBulk.Visible = False
        End If
    End Sub

    Private Sub ButtonClearLastOperationBulk_Click(sender As Object, e As EventArgs)
        Using formRevertSerialNumber As New FormRevertSerialNumbers
            formRevertSerialNumber.ShowDialog()
        End Using
    End Sub

    Private Sub ViewUnitLocWoOperationsDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles ViewUnitLocWoOperationsDataGridView.CellContentClick

    End Sub

    Private Sub ViewUnitLocWoOperationsBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles ViewUnitLocWoOperationsBindingSource.CurrentChanged

    End Sub
End Class