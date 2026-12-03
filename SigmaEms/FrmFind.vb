Public Class FrmFind

    Dim dgvCol As DataGridViewColumn

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        finder()
    End Sub

    Private Sub txtTextToFind_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTextToFind.KeyDown
        If e.KeyCode = Keys.Enter Then
            finder()
        End If
    End Sub

    Private Sub finder()
        Me.statusLabel.Text = "Searching. . ."
        Application.DoEvents()
        Dim findStr As String = Me.txtTextToFind.Text
        Dim found As Boolean = False
        Dim rowIndex As Integer = 0
        Dim colIndex As Integer = 0
        For Each row As DataGridViewRow In findInDgv.Rows
            Dim cellVal As String = TryCast(row.Cells(dgvCol.Index).FormattedValue, String)
            If cellVal Is Nothing Then cellVal = ""
            If cellVal.Contains(findStr) Then
                rowIndex = row.Index
                colIndex = dgvCol.Index
                row.DefaultCellStyle.BackColor = Color.PaleGreen
                found = True
                Exit For
            End If
            If found = True Then Exit For
        Next
        If found = True Then
            findInDgv.CurrentCell = findInDgv(colIndex, rowIndex)
            Me.statusLabel.Text = "Found"
        Else
            MsgBox("Search text not found", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub FrmFind_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        dgvCol = findInDgv.CurrentCell.OwningColumn
        Me.Text = "Search in column '" & dgvCol.HeaderText.ToString & "'"
    End Sub

    Private Sub FrmFind_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
    End Sub

    Private Sub FrmFind_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub btnExportToCsv_Click(sender As Object, e As EventArgs) Handles btnExportToCsv.Click
        Logger.WriteEntry("Exporting datagriview contents to csv. DGV name: '" & findInDgv.Name & "'...")
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & findInDgv.Name & ".csv"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In findInDgv.Columns
                titleStr = titleStr & _col.DataPropertyName.ToString & ","
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In findInDgv.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In findInDgv.Columns
                Dim cellTxt As String = TryCast(_row.Cells(_col.Index).FormattedValue, String)
                If cellTxt Is Nothing Then cellTxt = ""
                infoStr = infoStr & cellTxt.Replace(",", ";").Replace(vbCrLf, ";") & ","
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next
        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start(fileName)
        Logger.WriteEntry("Export completed. Rows exported = " & findInDgv.RowCount)
    End Sub

End Class