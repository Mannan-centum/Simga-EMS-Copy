''' <summary>
''' IPQA / Process form to review and clear Stage-In idle blocks (paste printing).
''' Only Sig_IPQA and Sig_Admin roles may unblock.
''' </summary>
Public Class FrmStageInIdleUnblock
    Inherits Form

    Private mySig As New SigmaDataHandler

    Private DgvBlocked As New DataGridView
    Private WithEvents BtnRefresh As New Button
    Private WithEvents BtnUnblock As New Button
    Private TxtReason As New TextBox
    Private LblReason As New Label
    Private LblTitle As New Label
    Private LblInfo As New Label
    Private WithEvents LnkReport As New LinkLabel

    Private isAuthorised As Boolean = False

    Public Sub New()
        Me.Text = "Stage-In Idle Block - Unblock (IPQA / Process)"
        Me.Size = New Size(900, 560)
        Me.StartPosition = FormStartPosition.CenterScreen

        InitUI()

        mySig.OpenConnection()
        currentUserDbRoles = mySig.GetCommaSeperatedDbRoles()
        isAuthorised = currentUserDbRoles.Contains("Sig_StageInIdleUnblock")

        If Not isAuthorised Then
            MessageBox.Show("You are not authorised to unblock Stage-In idle blocks. This action is restricted to IPQA / Admin (Sig_IPQA, Sig_Admin).", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            BtnUnblock.Enabled = False
            TxtReason.Enabled = False
        End If

        LoadBlockedList()
    End Sub

    Private Sub InitUI()
        LblTitle.Text = "Stage-In Idle Blocks - Paste Printing"
        LblTitle.Location = New Point(20, 15)
        LblTitle.AutoSize = True
        LblTitle.Font = New Font("Segoe UI", 13, FontStyle.Bold)

        LblInfo.Text = "Verify stencil manual cleaning is completed before unblocking. Select a row, enter a reason, then click Unblock Selected."
        LblInfo.Location = New Point(20, 48)
        LblInfo.AutoSize = True
        LblInfo.ForeColor = Color.DarkRed
        LblInfo.Font = New Font("Segoe UI", 9)

        DgvBlocked.Location = New Point(20, 80)
        DgvBlocked.Size = New Size(840, 280)
        DgvBlocked.ReadOnly = True
        DgvBlocked.AllowUserToAddRows = False
        DgvBlocked.AllowUserToDeleteRows = False
        DgvBlocked.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvBlocked.MultiSelect = False
        DgvBlocked.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        LblReason.Text = "Unblock Reason"
        LblReason.Location = New Point(20, 378)
        LblReason.AutoSize = True
        LblReason.Font = New Font("Segoe UI", 9, FontStyle.Bold)

        TxtReason.Location = New Point(140, 375)
        TxtReason.Size = New Size(500, 60)
        TxtReason.Multiline = True

        BtnRefresh.Text = "Refresh"
        BtnRefresh.Location = New Point(660, 375)
        BtnRefresh.Size = New Size(200, 28)
        BtnRefresh.BackColor = Color.SteelBlue
        BtnRefresh.ForeColor = Color.White
        BtnRefresh.FlatStyle = FlatStyle.Flat

        BtnUnblock.Text = "Unblock Selected"
        BtnUnblock.Location = New Point(660, 407)
        BtnUnblock.Size = New Size(200, 28)
        BtnUnblock.BackColor = Color.SeaGreen
        BtnUnblock.ForeColor = Color.White
        BtnUnblock.FlatStyle = FlatStyle.Flat

        LnkReport.Text = "Status & History Report"
        LnkReport.AutoSize = True
        LnkReport.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        LnkReport.LinkColor = Color.SteelBlue
        LnkReport.Location = New Point(Me.ClientSize.Width - 190, 20)
        LnkReport.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        Me.Controls.Add(LnkReport)
        Me.Controls.Add(LblTitle)
        Me.Controls.Add(LblInfo)
        Me.Controls.Add(DgvBlocked)
        Me.Controls.Add(LblReason)
        Me.Controls.Add(TxtReason)
        Me.Controls.Add(BtnRefresh)
        Me.Controls.Add(BtnUnblock)
    End Sub

    Private Sub LnkReport_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkReport.LinkClicked
        Try
            System.Diagnostics.Process.Start("http://ctmdb/reports/report/EMS/Process/Stage-In%20Idle%20Block%20Status%20and%20History")
        Catch ex As Exception
            MessageBox.Show("Could not open the report: " & ex.Message, "Report", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadBlockedList()
        Try
            Dim dt As DataTable = mySig.GetBlockedStageInList()
            DgvBlocked.DataSource = dt
            If DgvBlocked.Columns.Contains("MonitorID") Then DgvBlocked.Columns("MonitorID").Visible = False
            If DgvBlocked.Columns.Contains("WorkOrder") Then DgvBlocked.Columns("WorkOrder").HeaderText = "Work Order"
            If DgvBlocked.Columns.Contains("Stage") Then DgvBlocked.Columns("Stage").HeaderText = "Stage"
            If DgvBlocked.Columns.Contains("ProductCode") Then DgvBlocked.Columns("ProductCode").HeaderText = "Product"
            If DgvBlocked.Columns.Contains("BlockedAt") Then DgvBlocked.Columns("BlockedAt").HeaderText = "Blocked At"
            If DgvBlocked.Columns.Contains("IdleMinutes") Then DgvBlocked.Columns("IdleMinutes").HeaderText = "Idle (min)"
            If DgvBlocked.Columns.Contains("LastScanSerial") Then DgvBlocked.Columns("LastScanSerial").HeaderText = "Last Serial"
        Catch ex As Exception
            MessageBox.Show("Error loading blocked list: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles BtnRefresh.Click
        LoadBlockedList()
    End Sub

    Private Sub BtnUnblock_Click(sender As Object, e As EventArgs) Handles BtnUnblock.Click
        If Not isAuthorised Then
            MessageBox.Show("You are not authorised to unblock.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If DgvBlocked.CurrentRow Is Nothing OrElse DgvBlocked.CurrentRow.Index < 0 Then
            MessageBox.Show("Please select a blocked row to unblock.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If String.IsNullOrWhiteSpace(TxtReason.Text) Then
            MessageBox.Show("Please enter a reason for unblocking (e.g. stencil cleaned and verified).", "Reason Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TxtReason.Focus()
            Return
        End If

        Dim monitorId As Integer
        Try
            monitorId = Convert.ToInt32(DgvBlocked.CurrentRow.Cells("MonitorID").Value)
        Catch
            MessageBox.Show("Could not read the selected record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        Dim wo As String = ""
        If DgvBlocked.CurrentRow.Cells("WorkOrder").Value IsNot Nothing Then wo = DgvBlocked.CurrentRow.Cells("WorkOrder").Value.ToString()

        If MessageBox.Show("Confirm stencil manual cleaning is completed and unblock Work Order '" & wo & "'?", "Confirm Unblock", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            mySig.UnblockStageInIdle(monitorId, currentUserName, TxtReason.Text.Trim())
            MessageBox.Show("Unblocked successfully. Production can resume for this work order.", "Unblocked", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TxtReason.Clear()
            LoadBlockedList()
        Catch ex As Exception
            MessageBox.Show("Error while unblocking: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FrmStageInIdleUnblock_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        mySig.CloseConnection()
    End Sub
End Class
