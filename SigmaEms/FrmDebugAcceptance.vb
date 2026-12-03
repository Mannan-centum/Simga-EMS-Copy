Public Class FrmDebugAcceptance

    Dim mySig As New SigmaDataHandler

    Private Sub saveData()
        mySig.OpenConnection()
        For Each row As DataGridViewRow In DebugAcceptanceDataGridView.Rows
            If Not IsDBNull(row.Cells("DebugAcceptedDate").Value) Then
                mySig.updateDebugAcceptance(row.Cells("WoOpSlNbRejectID").Value)
            End If
        Next
        mySig.CloseConnection()
    End Sub

    Private Sub FrmDebugAcceptance_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetPPC.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub

    Private Sub FrmDebugAcceptance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DebugAcceptanceTableAdapter.Fill(Me.DataSetPPC.DebugAcceptance)
    End Sub

    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtSerialNb.TextLength = 0 Then Exit Sub
            For Each row As DataGridViewRow In DebugAcceptanceDataGridView.Rows
                If row.Cells("SerialNumber").Value = txtSerialNb.Text Then
                    row.Cells("DebugAcceptedBy").Value = currentUserName
                    row.Cells("DebugAcceptedDate").Value = Now
                    DebugAcceptanceDataGridView.CurrentCell = DebugAcceptanceDataGridView("SerialNumber", row.Index)
                End If
            Next
            txtSerialNb.Text = ""
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        saveData()
        Me.DebugAcceptanceTableAdapter.Fill(Me.DataSetPPC.DebugAcceptance)
    End Sub

End Class