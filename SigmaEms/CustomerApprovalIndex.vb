Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Customer Approval index - lists every CustomerApprovalStage record.
''' Code-only form (no Designer); opened from FrmSigmaEmsMain "NodeCustomerApproval".
'''   New Customer Approval - opens CustomerApproval to enter a WO and submit documents.
'''   Details  (row button) - opens the record read-only.
'''   Approval (row button) - opens the record with the Approvals section; only for users holding
'''                           Sig_CustomerQualityApproval_Approval1 / Sig_CustomerHeadApproval_Approval2.
''' </summary>
Public Class CustomerApprovalIndex
    Inherits Form

    Private ReadOnly mySig As New SigmaDataHandler

    Private lblTitle As Label
    Private WithEvents btnNew As System.Windows.Forms.Button
    Private WithEvents btnRefresh As System.Windows.Forms.Button
    Private lblSearch As Label
    Private WithEvents txtSearch As TextBox
    Private WithEvents dgvApprovals As DataGridView

    Private approvals As New DataTable()

    Private Const ColDetails As String = "colDetails"
    Private Const ColApproval As String = "colApproval"

    Public Sub New()
        InitUI()
    End Sub

    Private Sub InitUI()
        Me.Text = "Customer Approval"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(1050, 600)
        Me.MinimumSize = New Size(800, 400)

        lblTitle = New Label()
        lblTitle.Text = "CUSTOMER APPROVAL"
        lblTitle.Dock = DockStyle.Top
        lblTitle.Height = 50
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.Font = New Font("Microsoft Sans Serif", 16.0!, FontStyle.Bold)

        Dim pnlTop As New Panel()
        pnlTop.Dock = DockStyle.Top
        pnlTop.Height = 40

        btnNew = New System.Windows.Forms.Button()
        btnNew.Text = "New Customer Approval"
        btnNew.Location = New Point(12, 7)
        btnNew.Size = New Size(170, 26)

        btnRefresh = New System.Windows.Forms.Button()
        btnRefresh.Text = "Refresh"
        btnRefresh.Location = New Point(190, 7)
        btnRefresh.Size = New Size(90, 26)

        lblSearch = New Label()
        lblSearch.Text = "Search Work Order:"
        lblSearch.AutoSize = True
        lblSearch.Location = New Point(310, 13)

        txtSearch = New TextBox()
        txtSearch.Location = New Point(420, 10)
        txtSearch.Size = New Size(200, 20)

        pnlTop.Controls.AddRange(New Control() {btnNew, btnRefresh, lblSearch, txtSearch})

        dgvApprovals = New DataGridView()
        dgvApprovals.Dock = DockStyle.Fill
        dgvApprovals.ReadOnly = True
        dgvApprovals.AllowUserToAddRows = False
        dgvApprovals.AllowUserToDeleteRows = False
        dgvApprovals.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvApprovals.MultiSelect = False
        dgvApprovals.RowHeadersVisible = False
        dgvApprovals.AutoGenerateColumns = False
        dgvApprovals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvApprovals.BackgroundColor = SystemColors.Window

        AddTextColumn("CustomerID", "ID", 50)
        AddTextColumn("WorkOrderNumber", "Work Order Number", 140)
        AddTextColumn("Project", "Project", 120)
        AddTextColumn("ProductCode", "Product", 150)
        AddTextColumn("TotalSerialnumber", "Total Serial Numbers", 110)
        AddTextColumn("Approver1Status", "Approval 1 Status", 110)
        AddTextColumn("Approver2Status", "Approval 2 Status", 110)

        Dim btnColDetails As New DataGridViewButtonColumn()
        btnColDetails.Name = ColDetails
        btnColDetails.HeaderText = "Action"
        btnColDetails.Text = "Details"
        btnColDetails.UseColumnTextForButtonValue = True
        btnColDetails.FillWeight = 70
        dgvApprovals.Columns.Add(btnColDetails)

        Dim btnColApproval As New DataGridViewButtonColumn()
        btnColApproval.Name = ColApproval
        btnColApproval.HeaderText = ""
        btnColApproval.Text = "Approval"
        btnColApproval.UseColumnTextForButtonValue = True
        btnColApproval.FillWeight = 70
        dgvApprovals.Columns.Add(btnColApproval)

        ' Fill first so Dock order is: title, toolbar, grid.
        Me.Controls.Add(dgvApprovals)
        Me.Controls.Add(pnlTop)
        Me.Controls.Add(lblTitle)
    End Sub

    Private Sub AddTextColumn(ByVal dataProperty As String, ByVal header As String, ByVal weight As Integer)
        Dim col As New DataGridViewTextBoxColumn()
        col.Name = dataProperty
        col.DataPropertyName = dataProperty
        col.HeaderText = header
        col.FillWeight = weight
        dgvApprovals.Columns.Add(col)
    End Sub

    Private Sub CustomerApprovalIndex_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadApprovals()
    End Sub

    Private Sub LoadApprovals()
        Try
            approvals = mySig.GetCustomerApprovalList()
            dgvApprovals.DataSource = approvals
            ApplySearch()
        Catch ex As Exception
            MessageBox.Show("Failed to load Customer Approvals: " & ex.Message, "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ApplySearch()
        Dim term As String = txtSearch.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
        approvals.DefaultView.RowFilter = If(term = "", "", "WorkOrderNumber LIKE '%" & term & "%'")
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplySearch()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadApprovals()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        OpenCustomerApproval(CustomerApproval.CustomerApprovalMode.NewEntry, -1)
    End Sub

    ' Both status columns: Approved = light green, Rejected = red with white text,
    ' blank = "Pending" on yellow. Selection keeps the same colours so a selected row stays readable.
    Private Sub dgvApprovals_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvApprovals.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim colName As String = dgvApprovals.Columns(e.ColumnIndex).Name
        If colName <> "Approver1Status" AndAlso colName <> "Approver2Status" Then Return

        Dim st As String = Convert.ToString(e.Value).Trim()
        Dim back As Color
        Dim fore As Color = Color.Black
        If String.Equals(st, CustomerApproval.StatusApproved, StringComparison.OrdinalIgnoreCase) Then
            back = Color.LightGreen
        ElseIf String.Equals(st, CustomerApproval.StatusRejected, StringComparison.OrdinalIgnoreCase) Then
            back = Color.Red
            fore = Color.White
        Else
            back = Color.Yellow
            If st = "" Then
                e.Value = "Pending"
                e.FormattingApplied = True
            End If
        End If
        e.CellStyle.BackColor = back
        e.CellStyle.ForeColor = fore
        e.CellStyle.SelectionBackColor = back
        e.CellStyle.SelectionForeColor = fore
    End Sub

    Private Sub dgvApprovals_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvApprovals.CellContentClick
        If e.RowIndex < 0 Then Return
        Dim colName As String = dgvApprovals.Columns(e.ColumnIndex).Name
        If colName <> ColDetails AndAlso colName <> ColApproval Then Return

        Dim customerId As Integer = CInt(dgvApprovals.Rows(e.RowIndex).Cells("CustomerID").Value)

        If colName = ColDetails Then
            OpenCustomerApproval(CustomerApproval.CustomerApprovalMode.Details, customerId)
        Else
            Dim a1 As Boolean, a2 As Boolean
            CustomerApproval.GetApproverRoles(mySig, a1, a2)
            If Not (a1 OrElse a2) Then
                MessageBox.Show("Access Denied - you do not have a Customer Approval role.", "Customer Approval", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return
            End If
            OpenCustomerApproval(CustomerApproval.CustomerApprovalMode.Approval, customerId)
        End If
    End Sub

    ' Fresh instance each time (not the default instance) so mode/ID never leak between opens.
    Private Sub OpenCustomerApproval(ByVal mode As CustomerApproval.CustomerApprovalMode, ByVal customerId As Integer)
        Using frm As New CustomerApproval()
            frm.OpenMode = mode
            frm.CustomerIdToLoad = customerId
            frm.ShowDialog(Me)
        End Using
        ' Pick up new submits / decisions.
        LoadApprovals()
    End Sub

End Class
