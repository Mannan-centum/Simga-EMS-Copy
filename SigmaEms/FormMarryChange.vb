Public Class FormMarryChange
    Dim WoOpSlNbSubAssyID As Integer = 0
    Dim mysig As New SigmaDataHandler
    Private Sub txtParentsn_KeyDown(sender As Object, e As KeyEventArgs) Handles txtParentsn.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtParentsn.Text = txtParentsn.Text.ToUpper
            txtwrongsn.Select()
        End If
    End Sub

    Private Sub txtwrongsn_KeyDown(sender As Object, e As KeyEventArgs) Handles txtwrongsn.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtwrongsn.Text = txtwrongsn.Text.ToUpper
            WoOpSlNbSubAssyID = mysig.getsubassyID(txtParentsn.Text, txtwrongsn.Text)
            If WoOpSlNbSubAssyID > 0 Then
                txtParentsn.ReadOnly = True
                txtwrongsn.ReadOnly = True
                txtnewsn.Select()
            Else

                txtParentsn.ReadOnly = False
                txtwrongsn.ReadOnly = False
                txtParentsn.Clear()
                txtwrongsn.Clear()
                txtnewsn.Clear()
                txtParentsn.Select()
                WoOpSlNbSubAssyID = 0
                MsgBox("Data not found")
            End If
        End If
    End Sub

    Private Sub FormMarryChange_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysig.OpenConnection()
    End Sub

    Private Sub BtnDownloadTemplate_Click(sender As Object, e As EventArgs) Handles BtnDownloadTemplate.Click
        Dim templatePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\Marry Correction Template\MarryChangeTemplate.xlsx"
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files|*.xlsx"
            sfd.FileName = "MarryCorrectionTemplate.xlsx"
            sfd.Title = "Save Template As"
            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    System.IO.File.Copy(templatePath, sfd.FileName, True)
                    MsgBox("Template downloaded successfully.")
                Catch ex As Exception
                    MsgBox("Failed to download template: " & ex.Message)
                End Try
            End If
        End Using
    End Sub

    Private Sub BtnBrowse_Click(sender As Object, e As EventArgs) Handles BtnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Excel Files|*.xlsx;*.xls"
            ofd.Title = "Select Bulk Upload File"
            If ofd.ShowDialog() = DialogResult.OK Then
                txtBulkFile.Text = ofd.FileName
            End If
        End Using
    End Sub

    Private Sub BtnBulkUpload_Click(sender As Object, e As EventArgs) Handles BtnBulkUpload.Click
        If Not (currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Or currentUserDbRoles.Contains("Sig_Admin")) Then
            MsgBox("You are not authorised")
            Return
        End If

        If txtBulkFile.Text = "" Then
            MsgBox("Please select a file")
            Return
        End If

        Dim successCount As Integer = 0
        Dim failCount As Integer = 0
        Dim errors As New System.Text.StringBuilder()

        Try
            Using workbook As New ClosedXML.Excel.XLWorkbook(txtBulkFile.Text)
                Dim ws = workbook.Worksheet(1)
                Dim lastRow = ws.LastRowUsed().RowNumber()

                For row As Integer = 2 To lastRow
                    Dim parentSN As String = ws.Cell(row, 1).GetString().Trim().ToUpper()
                    Dim wrongSN As String = ws.Cell(row, 2).GetString().Trim().ToUpper()
                    Dim newSN As String = ws.Cell(row, 3).GetString().Trim().ToUpper()

                    If parentSN = "" AndAlso wrongSN = "" Then Continue For

                    Dim id As Integer = mysig.getsubassyID(parentSN, wrongSN)
                    If id > 0 AndAlso newSN <> "" Then
                        mysig.changemarry(newSN, id)
                        successCount += 1
                    Else
                        failCount += 1
                        errors.AppendLine("Row " & row & ": Not found — Parent: " & parentSN & ", Wrong SN: " & wrongSN)
                    End If
                Next
            End Using
        Catch ex As Exception
            MsgBox("Error reading file: " & ex.Message)
            Return
        End Try

        Dim msg As String = "Marry Correction Completed Successfully."

        If failCount > 0 Then
            msg &= vbCrLf & vbCrLf & "Failed rows:" & vbCrLf & errors.ToString()
        End If
        MsgBox(msg)
        txtBulkFile.Text = ""
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        If currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Or currentUserDbRoles.Contains("Sig_Admin") Then
            If txtnewsn.Text <> "" Then
                txtnewsn.Text = txtnewsn.Text.ToUpper.Trim
                mysig.changemarry(txtnewsn.Text, WoOpSlNbSubAssyID)
                MsgBox("Marry change successful")
                txtParentsn.ReadOnly = False
                txtwrongsn.ReadOnly = False
                txtParentsn.Clear()
                txtwrongsn.Clear()
                txtnewsn.Clear()
                txtParentsn.Select()
                WoOpSlNbSubAssyID = 0
            End If
        Else
            MsgBox("You are not authorised")
        End If



    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class