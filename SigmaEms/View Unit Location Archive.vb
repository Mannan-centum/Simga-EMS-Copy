Public Class View_Unit_Location_Archive
    Private Sub View_Unit_Location_Archive_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If System.Environment.UserName = "satishkumar" Or System.Environment.UserName = "nagashreedr" Or Environment.UserName = "raginik" Or Environment.UserName = "yeswanthg" Or Environment.UserName = "bhavanabm" Or Environment.UserName = "sujiths" Then
            btnClearLastOp.Visible = True
            ButtonClearLastOperationBulk.Visible = True
        Else
            btnClearLastOp.Visible = False
            ButtonClearLastOperationBulk.Visible = False
        End If
    End Sub


    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
            If e.KeyCode = Keys.Enter Then
                If txtSerialNb.TextLength > 0 Then
                    Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.DataSetReports.WorkOrderDetailsForSerialNb, txtSerialNb.Text)
                    Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.DataSetReports.ViewUnitLocWoOperations, txtSerialNb.Text)
                    Me.MPNForBinCodeTableAdapter.Fill(Me.DataSetReports.MPNForBinCode, txtSerialNb.Text)
                    txtSerialNb.Text = ""
                End If
            End If
        End Sub

        Private Sub ViewUnitLocWoOperationsDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ViewUnitLocWoOperationsDataGridView.CellEnter
            If Not IsDBNull(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value) Then
                Me.WorkOrderOpSerialNbRejectionsTableAdapter.Fill(Me.DataSetReports.WorkOrderOpSerialNbRejections,
                                              CInt(ViewUnitLocWoOperationsDataGridView.CurrentRow.Cells("WorkOrderOpSerialNbID").Value))
            Else
                Me.DataSetReports.WorkOrderOpSerialNbRejections.Clear()
            End If
        End Sub

        Private Sub btnClearLastOp_Click(sender As Object, e As EventArgs) Handles btnClearLastOp.Click
            btnClearLastOp.Enabled = False
            If SerialNumberTextBox.TextLength > 0 Then
                Dim slNb As String = SerialNumberTextBox.Text
                Dim mySig As New SigmaDataHandler
                mySig.OpenConnection()
                mySig.clearLastOp(slNb)
                mySig.CloseConnection()
                Me.WorkOrderDetailsForSerialNbTableAdapter.Fill(Me.DataSetReports.WorkOrderDetailsForSerialNb, slNb)
                Me.ViewUnitLocWoOperationsTableAdapter.Fill(Me.DataSetReports.ViewUnitLocWoOperations, slNb)
                Application.DoEvents()
                MsgBox("Last operation cleared", MsgBoxStyle.Information)
            End If
            btnClearLastOp.Enabled = True
        End Sub



        Private Sub ButtonClearLastOperationBulk_Click(sender As Object, e As EventArgs) Handles ButtonClearLastOperationBulk.Click
            Using formRevertSerialNumber As New FormRevertSerialNumbers
                formRevertSerialNumber.ShowDialog()
            End Using
        End Sub

    End Class