Imports System.Data

''' <summary>
''' Humidity Chamber tracker — logs boards IN/OUT of the humidity chamber against a work order.
''' Backed by Tbl_HumidityChamberLog. Layout lives in FrmHumidityChamberLog.Designer.vb.
''' </summary>
Public Class FrmHumidityChamberLog

    Private mySig As New SigmaDataHandler
    Private woView As DataView

    Public Sub New()
        InitializeComponent()
        mySig.OpenConnection()
        LoadWorkOrders()
    End Sub

    Private Sub LoadWorkOrders()
        Dim dt As DataTable = mySig.GetWorkOrderList()
        woView = dt.DefaultView
        dgvWorkOrders.DataSource = woView
    End Sub

    Private Sub txtSearchWo_TextChanged(sender As Object, e As EventArgs) Handles txtSearchWo.TextChanged
        If woView Is Nothing Then Return
        Dim f As String = txtSearchWo.Text.Trim().Replace("'", "''")
        woView.RowFilter = If(f = "", "", "WorkOrderNumber LIKE '%" & f & "%'")
        RefreshLog()
    End Sub

    Private Sub dgvWorkOrders_SelectionChanged(sender As Object, e As EventArgs) Handles dgvWorkOrders.SelectionChanged
        RefreshLog()
    End Sub

    Private Function SelectedWorkOrder() As String
        If dgvWorkOrders.CurrentRow Is Nothing Then Return ""
        Dim cell As DataGridViewCell = dgvWorkOrders.CurrentRow.Cells("WorkOrderNumber")
        If cell Is Nothing OrElse cell.Value Is Nothing Then Return ""
        Return cell.Value.ToString()
    End Function

    Private Sub RefreshLog()
        Dim wo As String = SelectedWorkOrder()
        If wo = "" Then
            dgvChamberLog.DataSource = Nothing
            Return
        End If
        dgvChamberLog.DataSource = mySig.GetHumidityChamberLog(wo)
    End Sub

    Private Sub SetStatus(text As String, ok As Boolean)
        lblStatus.Text = text
        lblStatus.ForeColor = If(ok, Color.Green, Color.Red)
    End Sub

    Private Sub txtScanIn_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanIn.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True

        Dim serial As String = txtScanIn.Text.Trim()
        If serial = "" Then Return

        Dim wo As String = SelectedWorkOrder()
        If wo = "" Then
            SetStatus("Select a work order first.", False)
            txtScanIn.Clear()
            Return
        End If
        If txtSlNo.Text.Trim() = "" Then
            SetStatus("Enter SL No before scanning.", False)
            txtSlNo.Focus()
            Return
        End If

        Dim snb As List(Of String) = mySig.getSNbdata(serial)
        If snb Is Nothing OrElse snb.Count = 0 Then
            SetStatus("Serial '" & serial & "' not found.", False)
            txtScanIn.Clear()
            Return
        End If

        Dim serialWo As String = snb(3)
        If Not String.Equals(serialWo, wo, StringComparison.OrdinalIgnoreCase) Then
            SetStatus("Serial belongs to WO '" & serialWo & "', not the selected WO '" & wo & "'.", False)
            txtScanIn.Clear()
            Return
        End If

        Dim productCode As String = snb(1)
        Dim project As String = snb(5)
        Dim wipStage As String = snb(4)

        Dim saved As Boolean = mySig.InsertHumidityChamberIn(wo, productCode, project, serial,
                                                             txtSlNo.Text.Trim(), wipStage, txtRemarks.Text.Trim(), currentUserName)
        If saved Then
            SetStatus("IN: " & serial & "  |  " & wipStage & "  logged.", True)
        Else
            SetStatus("DUPLICATE: " & serial & " already logged at stage '" & wipStage & "'.", False)
        End If

        txtScanIn.Clear()
        RefreshLog()
        txtScanIn.Focus()
    End Sub

    Private Sub txtScanOut_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanOut.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True

        Dim serial As String = txtScanOut.Text.Trim()
        If serial = "" Then Return

        Dim rows As Integer = mySig.UpdateHumidityChamberOut(serial, currentUserName)
        If rows > 0 Then
            SetStatus("OUT: " & serial & " removed from chamber.", True)
        Else
            SetStatus("No open chamber entry for '" & serial & "' (not logged in, or already out).", False)
        End If

        txtScanOut.Clear()
        RefreshLog()
        txtScanOut.Focus()
    End Sub

End Class
