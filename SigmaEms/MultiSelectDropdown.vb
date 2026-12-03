Public Class MultiSelectDropdown

    Public Property SelectedValues As List(Of String)
    Public Property AvailableOptions As List(Of String)

    Private WithEvents chkListBox As New CheckedListBox()
    Private WithEvents btnOK As New Button()
    Private WithEvents btnCancel As New Button()
    Private WithEvents btnSelectAll As New Button()
    Private WithEvents btnClearAll As New Button()
    Private WithEvents txtSearch As New TextBox()
    Private pnlButtons As New Panel()

    Public Sub New()
        InitializeLayout()
    End Sub

    Private Sub InitializeLayout()
        Me.Text = "Select Operations"
        Me.Size = New Size(260, 380)
        Me.FormBorderStyle = FormBorderStyle.FixedToolWindow
        Me.TopMost = True

        txtSearch.Dock = DockStyle.Top
        txtSearch.Text = "Search operations..."
        txtSearch.Height = 28

        chkListBox.Dock = DockStyle.Fill
        chkListBox.CheckOnClick = True

        pnlButtons.Dock = DockStyle.Bottom
        pnlButtons.Height = 75

        btnSelectAll.Text = "Select All"
        btnSelectAll.Size = New Size(110, 28)
        btnSelectAll.Location = New Point(5, 5)

        btnClearAll.Text = "Clear All"
        btnClearAll.Size = New Size(110, 28)
        btnClearAll.Location = New Point(125, 5)

        btnOK.Text = "✔ OK"
        btnOK.Size = New Size(110, 28)
        btnOK.Location = New Point(5, 40)
        btnOK.BackColor = Color.SteelBlue
        btnOK.ForeColor = Color.White
        btnOK.FlatStyle = FlatStyle.Flat

        btnCancel.Text = "✖ Cancel"
        btnCancel.Size = New Size(110, 28)
        btnCancel.Location = New Point(125, 40)

        pnlButtons.Controls.AddRange({btnSelectAll, btnClearAll, btnOK, btnCancel})

        Me.Controls.Add(chkListBox)
        Me.Controls.Add(txtSearch)
        Me.Controls.Add(pnlButtons)
    End Sub

    Public Sub LoadOptions(currentValue As String)
        chkListBox.Items.Clear()

        ' Parse currently saved comma-separated values
        Dim savedValues As New List(Of String)
        If Not String.IsNullOrEmpty(currentValue) Then
            savedValues = currentValue.Split(","c) _
                         .Select(Function(s) s.Trim()) _
                         .Where(Function(s) s <> "") _
                         .ToList()
        End If

        For Each opt In AvailableOptions
            Dim idx = chkListBox.Items.Add(opt)
            If savedValues.Contains(opt.Trim()) Then
                chkListBox.SetItemChecked(idx, True)
            End If
        Next
    End Sub

    ' Live search — preserves already checked items
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ' Guard against null AvailableOptions
        If AvailableOptions Is Nothing OrElse AvailableOptions.Count = 0 Then Exit Sub

        Dim searchText = txtSearch.Text.Trim().ToLower()
        Dim checkedItems = chkListBox.CheckedItems.Cast(Of String)().ToList()

        chkListBox.Items.Clear()

        Dim filtered As List(Of String)

        If String.IsNullOrEmpty(searchText) Then
            filtered = AvailableOptions
        Else
            filtered = AvailableOptions.Where(Function(o) o IsNot Nothing AndAlso
                                          o.ToLower().Contains(searchText)).ToList()
        End If

        For Each opt In filtered
            Dim idx = chkListBox.Items.Add(opt)
            If checkedItems.Contains(opt) Then
                chkListBox.SetItemChecked(idx, True)
            End If
        Next
    End Sub

    Private Sub btnSelectAll_Click(sender As Object, e As EventArgs) Handles btnSelectAll.Click
        For i As Integer = 0 To chkListBox.Items.Count - 1
            chkListBox.SetItemChecked(i, True)
        Next
    End Sub

    Private Sub btnClearAll_Click(sender As Object, e As EventArgs) Handles btnClearAll.Click
        For i As Integer = 0 To chkListBox.Items.Count - 1
            chkListBox.SetItemChecked(i, False)
        Next
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        SelectedValues = chkListBox.CheckedItems.Cast(Of String)().ToList()
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
