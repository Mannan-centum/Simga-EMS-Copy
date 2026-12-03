' DANA auto label printing.
'
' The DANA label printer does not talk to SigmaEms - it reads one fixed view, dbo.DANA_Serial_Numer_EWP,
' whose WHERE clause pins it to a single work order. This form is how the line moves it to the next
' work order: type the number, click Update, and the old work order number in that WHERE condition is
' replaced with the entered one by SigmaDataHandler.UpdateDanaEwpViewWorkOrder (an ALTER VIEW - see the
' comments there for why the work order number is whitelisted rather than parameterized).
Public Class FrmDANA_Auto_Lable_Printing

    Private mySig As New SigmaDataHandler

    Private Sub FrmDANA_Auto_Lable_Printing_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Label3.Text = ""
        Try
            mySig.OpenConnection()
            showCurrentWorkOrder()
        Catch ex As Exception
            setStatus("Cannot reach SigmaEms: " & ex.Message, Color.Red)
        End Try
        TextBox1.Focus()
    End Sub

    Private Sub FrmDANA_Auto_Lable_Printing_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            mySig.CloseConnection()
        Catch ex As Exception
            ' Nothing useful to do on the way out.
        End Try
    End Sub

    ' The form's AcceptButton is BtnUpdate, so Enter in the textbox comes through here too - one path,
    ' and no separate KeyDown handler to keep in step with this one.
    Private Sub BtnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnUpdate.Click
        Dim woNb As String = TextBox1.Text.Trim()
        Dim errMsg As String = ""

        Me.Cursor = Cursors.WaitCursor
        BtnUpdate.Enabled = False
        Try
            If mySig.UpdateDanaEwpViewWorkOrder(woNb, errMsg) Then
                setStatus("Workorder is updated", Color.Green)
            Else
                setStatus(errMsg, Color.Red)
            End If
        Finally
            BtnUpdate.Enabled = True
            Me.Cursor = Cursors.Default
        End Try

        showCurrentWorkOrder()
        TextBox1.SelectAll()
        TextBox1.Focus()
    End Sub

    ' Label2 shows what the printer will actually see right now, so a failed update cannot be mistaken
    ' for a successful one. A valid work order with 0 serials prints nothing, so the count is shown too.
    Private Sub showCurrentWorkOrder()
        Dim currentWo As String = mySig.GetDanaEwpViewWorkOrder()
        If currentWo = "" Then
            Label2.Text = "Currently in view: (could not be read)"
        Else
            Label2.Text = "Currently in view: " & currentWo & "    (" & mySig.GetDanaEwpSerialCount(currentWo).ToString() & " serial numbers)"
        End If
    End Sub

    Private Sub setStatus(ByVal message As String, ByVal colour As Color)
        Label3.ForeColor = colour
        Label3.Text = message
    End Sub

End Class
