Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Net.Mail
Imports System.Text
Imports ClosedXML.Excel


Public Class SerialNumberShortClose

    Dim mysig As New SigmaDataHandler

    ' Sig_SLShortClose = short close any serial. Sig_PlanningShortClose alone = planning mode:
    ' only serials at an early stage (KITTING, KIT IDENTIFICATION, PCBA TRACKING LABEL PLACEMENT,
    ' PCBA LASER ETCHING, STAGE IN - see SigmaDataHandler.PlanningShortCloseAllowedFilter), and the
    ' whole file is rejected if any serial is past them.
    Private ReadOnly Property IsPlanningMode As Boolean
        Get
            Return Not currentUserDbRoles.Contains("Sig_SLShortClose")
        End Get
    End Property

    Private Sub SerialNumberShortClose_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If IsPlanningMode Then
            Me.Text = "Serial Number Short Close (Planning - early stages only)"
        Else
            Me.Text = "Serial Number Short Close"
        End If
    End Sub

    Private Sub BtnBrows_Click(sender As Object, e As EventArgs) Handles BtnBrows.Click

        Using openFileDialog As New System.Windows.Forms.OpenFileDialog()
            openFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
            openFileDialog.Title = "Select Excel File"
            openFileDialog.Multiselect = False

            If openFileDialog.ShowDialog() = DialogResult.OK Then
                txtbulkpath.Text = openFileDialog.FileName
            End If
        End Using

    End Sub

    Private Sub BtnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click

        If txtbulkpath.Text.Trim() = "" Then
            MessageBox.Show("Select file to upload")
            Return
        End If

        Dim dt As DataTable = readExceldata(txtbulkpath.Text)

        'Validate Header
        If dt.Columns.Count = 0 OrElse
       dt.Columns(0).ColumnName.Trim().ToLower() <> "serialnumber" Then

            MessageBox.Show(
            "Excel format invalid." & Environment.NewLine &
            "First column must be 'SerialNumber' and first row must be header.",
            "Invalid File",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )
            Return
        End If

        If IsPlanningMode Then
            PlanningShortClose(dt)
            Return
        End If

        Dim connStr As String = My.Settings.SigmaEmsConnectionString

        Dim successCount As Integer = 0
        Dim failCount As Integer = 0
        Dim updatedSerials As New List(Of String)

        Using con As New SqlConnection(connStr)
            con.Open()

            For Each row As DataRow In dt.Rows

                Dim serialNo As String = row(0).ToString().Trim()
                If serialNo = "" Then Continue For

                Try
                    mysig.UpdateShortClosed(serialNo)
                    updatedSerials.Add(serialNo)
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                    Continue For
                End Try

            Next
        End Using

        If updatedSerials.Count > 0 Then
            Mailer(updatedSerials)
        End If

        '    MessageBox.Show(
        '    $"Short Close Completed.{Environment.NewLine}",
        '    '&
        '    '$"Updated: {successCount}{Environment.NewLine}" &
        '    '$"Not Found / Not Updated: {failCount}",
        '    "Result",
        '    MessageBoxButtons.OK,
        '    MessageBoxIcon.Information
        ')

        MessageBox.Show("Short Close Completed", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Private Sub PlanningShortClose(dt As DataTable)
        Dim serials As New List(Of String)
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each row As DataRow In dt.Rows
            Dim serialNo As String = row(0).ToString().Trim()
            If serialNo <> "" AndAlso seen.Add(serialNo) Then serials.Add(serialNo)
        Next

        If serials.Count = 0 Then
            MessageBox.Show("No serial numbers found in the file.", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim blocked As DataTable
        Try
            blocked = mysig.GetPlanningShortCloseBlockers(serials)
        Catch ex As Exception
            MessageBox.Show("Could not validate serial numbers: " & ex.Message, "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        If blocked.Rows.Count > 0 Then
            ShowBlockedSerials(blocked, serials.Count)
            Return
        End If

        Dim errMsg As String = ""
        If Not mysig.ShortCloseUnstartedSerials(serials, currentUserName, errMsg) Then
            MessageBox.Show(errMsg, "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Mailer(serials)
        MessageBox.Show(serials.Count & " serial number(s) short closed.", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Lists every serial that stopped the file. Ctrl+C on the grid copies it with headers.
    Private Sub ShowBlockedSerials(blocked As DataTable, totalCount As Integer)
        Using dlg As New Form()
            dlg.Text = "Short Close Not Allowed"
            dlg.Size = New Size(700, 450)
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.MinimizeBox = False

            Dim grid As New DataGridView()
            grid.Dock = DockStyle.Fill
            grid.ReadOnly = True
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.RowHeadersVisible = False
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            grid.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithAutoHeaderText
            grid.DataSource = blocked

            Dim lbl As New Label()
            lbl.Dock = DockStyle.Top
            lbl.Height = 50
            lbl.Padding = New Padding(8)
            lbl.ForeColor = Color.DarkRed
            lbl.Text = blocked.Rows.Count & " of " & totalCount & " serial number(s) cannot be short closed by Planning. " &
                       "Nothing has been short closed. Remove these serials from the file and load it again."

            ' Fill control added first so the Top label docks above it.
            dlg.Controls.Add(grid)
            dlg.Controls.Add(lbl)
            dlg.ShowDialog(Me)
        End Using
    End Sub



    Public Function readExceldata(filepath As String) As DataTable

        Dim dt As New DataTable()

        Using workbook As New XLWorkbook(filepath)

            Dim worksheet = workbook.Worksheets.First()

            Dim firstRowused = worksheet.FirstRowUsed()
            Dim columnRow = firstRowused.RowUsed()
            Dim rows = worksheet.RowsUsed().ToList()

            ' Create columns from header row
            For Each cell In columnRow.Cells()
                dt.Columns.Add(cell.Value.ToString().Trim())
            Next

            ' Read data rows (skip header)
            For i = 1 To rows.Count - 1

                Dim dataRow = rows(i)
                Dim newRow = dt.NewRow()

                For j = 0 To dt.Columns.Count - 1
                    newRow(j) = dataRow.Cell(j + 1).Value.ToString().Trim()
                Next

                dt.Rows.Add(newRow)

            Next

        End Using

        Return dt

    End Function

    Private Sub DownloadBtn_Click(sender As Object, e As EventArgs) Handles DownloadBtn.Click
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files (*.xlsx)|*.xlsx"
            sfd.FileName = "SerialNumber_Template.xlsx"

            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Using wb As New ClosedXML.Excel.XLWorkbook()
                Dim ws = wb.Worksheets.Add("Template")

                ws.Cell(1, 1).Value = "SerialNumber"
                ws.Cell(1, 1).Style.Font.Bold = True

                ws.Columns().AdjustToContents()

                wb.SaveAs(sfd.FileName)
            End Using
        End Using

        MessageBox.Show("Template downloaded successfully")
    End Sub

    Public Sub Mailer(updatedSerials As List(Of String))
        Using mm As New MailMessage()
            Try
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                'Dim recipients As String() = {"devesh.t@centumelectronics.com", "yeswanthg@centumelectronics.com", "sujiths@centumelectronics.com", "harsha.av@centumelectronics.com"}

                Dim recipients As String() = mysig.GetSpecificReturnValue("FrmStageOut", "SerialNumberShortClose", "none", "none").Split(",")

                For Each mail In recipients
                    mm.To.Add(mail)
                Next
                mm.Bcc.Add("sigmasupport@centumelectronics.com")
                mm.Subject = "Serial Numbers Short Closed"

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<p>Short Closed By (" & currentUserName & "-" & Environment.UserName & ")</p>")
                tableContent.AppendLine("<p>Short Closed at- " & Date.Now & "</p>")
                If IsPlanningMode Then tableContent.AppendLine("<p>Mode- Planning (early stages only)</p>")
                tableContent.AppendLine("<table border='1'>")

                tableContent.AppendLine("<tr><th colspan='2'>SL Numbers</th></tr>")
                For Each key As String In updatedSerials
                    tableContent.AppendLine("<tr><td colspan='2'>" & key & "</td></tr>")
                Next

                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Dim smtp As New SmtpClient()
                smtp.Host = "automail.centum.in"
                smtp.UseDefaultCredentials = False
                smtp.Port = 25
                smtp.Send(mm)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Using
    End Sub
End Class