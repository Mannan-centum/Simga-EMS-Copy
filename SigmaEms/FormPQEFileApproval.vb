Imports System.IO
Imports DomainLoginInAppication

Public Class FormPQEFileApproval
    Private Sub FormPQEFileApproval_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.PQEFileApprovalTableAdapter.Fill(Me.SigmaEmsDataSet1.PQEFileApproval)

    End Sub


    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Dim col = AdvancedDataGridView1.CurrentRow.Cells("DataGridViewTextBoxColumn1").Value

        If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
            MessageBox.Show("Access Denied", "Permission Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim folderName As String = AdvancedDataGridView1.CurrentRow.Cells("DataGridViewTextBoxColumn1").Value

        Dim Remarks As String = ""

        If Not IsDBNull(AdvancedDataGridView1.CurrentRow.Cells("RemarksDataGridViewTextBoxColumn").Value) Then
            Remarks = AdvancedDataGridView1.CurrentRow.Cells("RemarksDataGridViewTextBoxColumn").Value.ToString()
        End If

        'If Remarks = "" Or Remarks Is Nothing Then
        '    MessageBox.Show("Please Fill the remraks")
        '    Exit Sub
        'End If

        Dim basePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\ECN-FPI Report"

        Dim fullpath As String = Path.Combine(basePath, folderName)


        If Not Directory.Exists(fullpath) Then
            If MessageBox.Show("FPI Files are not uploaded for Workorder" & folderName & ". Are you sure you want to Approve without FPI Files?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes Then

                If Remarks = "" Or Remarks Is Nothing Then
                    MessageBox.Show("Please Fill the Remarks", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If
                AdvancedDataGridView1.CurrentRow.Cells("ISFPIFileRequired").Value = "NO"
                AdvancedDataGridView1.CurrentRow.Cells("ApprovedBy").Value = currentUserName
                AdvancedDataGridView1.CurrentRow.Cells("IsApprovedDataGridViewCheckBoxColumn").Value = True
                AdvancedDataGridView1.CurrentRow.Cells("ApprovedDate").Value = DateTime.Now

                Me.Validate()
                Me.PQEFileApprovalBindingSource.EndEdit()


                Me.PQEFileApprovalTableAdapter.Update(Me.SigmaEmsDataSet1.PQEFileApproval)

                Me.PQEFileApprovalTableAdapter.Fill(Me.SigmaEmsDataSet1.PQEFileApproval)

            Else
                Exit Sub
            End If
        Else
            AdvancedDataGridView1.CurrentRow.Cells("ISFPIFileRequired").Value = "YES"
        End If

        If Directory.Exists(fullpath) Then
            Dim rawValue = AdvancedDataGridView1.CurrentRow.Cells("IsApprovedDataGridViewCheckBoxColumn").Value
            Dim Approved As Boolean = If(rawValue Is DBNull.Value OrElse rawValue Is Nothing,
                             False,
                             Convert.ToBoolean(rawValue))
            If Not Approved Then

                If txtremarks.Text IsNot Nothing And txtremarks.Text <> "" Then
                    AdvancedDataGridView1.CurrentRow.Cells("RemarksDataGridViewTextBoxColumn").Value = txtremarks.Text
                End If

                AdvancedDataGridView1.CurrentRow.Cells("ApprovedBy").Value = currentUserName
                AdvancedDataGridView1.CurrentRow.Cells("IsApprovedDataGridViewCheckBoxColumn").Value = True
                AdvancedDataGridView1.CurrentRow.Cells("ApprovedDate").Value = DateTime.Now

                Me.Validate()
                Me.PQEFileApprovalBindingSource.EndEdit()
                Me.PQEFileApprovalTableAdapter.Update(Me.SigmaEmsDataSet1.PQEFileApproval)

                Me.PQEFileApprovalTableAdapter.Fill(Me.SigmaEmsDataSet1.PQEFileApproval)

                txtremarks.Text = ""

                MessageBox.Show("Approved Success Fully")
            Else
                MsgBox("Already Approved")
            End If
        End If



    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click

        If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
            MessageBox.Show("Access Denied", "Permission Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If txtremarks.Text IsNot Nothing Then
            AdvancedDataGridView1.CurrentRow.Cells("RemarksDataGridViewTextBoxColumn").Value = txtremarks.Text
        End If

        'AdvancedDataGridView1.CurrentRow.Cells("ApprovedBy").Value = currentUserName
        Me.Validate()
        Me.PQEFileApprovalBindingSource.EndEdit()

        Me.PQEFileApprovalTableAdapter.Update(Me.SigmaEmsDataSet1.PQEFileApproval)

        Me.PQEFileApprovalTableAdapter.Fill(Me.SigmaEmsDataSet1.PQEFileApproval)

        txtremarks.Text = ""
    End Sub

    Private Sub AdvancedDataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles AdvancedDataGridView1.CellClick
        If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then

            AdvancedDataGridView1.CurrentRow.Cells("IsApprovedDataGridViewCheckBoxColumn").ReadOnly = True
        End If

        Dim remarks As String = Convert.ToString(AdvancedDataGridView1.CurrentRow.Cells("RemarksDataGridViewTextBoxColumn").Value)
        txtremarks.Text = remarks
    End Sub

    Private Sub RefreshWorkOrderRow(rowIndex As Integer)
        Dim isApproved As Boolean = CBool(AdvancedDataGridView1.Rows(rowIndex).Cells("IsApprovedDataGridViewCheckBoxColumn").Value)

    End Sub

    Private Sub AdvancedDataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles AdvancedDataGridView1.CellContentClick

        Dim PQEIDRowIndex As Integer = e.RowIndex


        Dim PQEID As Integer = 0

        Dim workordernumber As String = ""

        Dim columnName As String = AdvancedDataGridView1.Columns(e.ColumnIndex).Name

        Dim rawValue = AdvancedDataGridView1.Rows(PQEIDRowIndex) _
                  .Cells("IsApprovedDataGridViewCheckBoxColumn").Value

        Dim Approved As Boolean = Not (rawValue Is Nothing OrElse rawValue Is DBNull.Value) _
                          AndAlso CBool(rawValue)



        If TypeOf AdvancedDataGridView1.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 And columnName = "UploadFile" Then

            If Approved Then
                MessageBox.Show("Cannot upload once Approved")
                Exit Sub
            End If

            PQEID = AdvancedDataGridView1.Rows(PQEIDRowIndex).Cells("PQEIDDataGridViewTextBoxColumn").Value
            Using dvImpersonator As New dvImpersonator()
                dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

                Dim folderName As String = AdvancedDataGridView1.Rows(PQEIDRowIndex).Cells("DataGridViewTextBoxColumn1").Value

                Dim basePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\ECN-FPI Report"

                Dim fullpath As String = Path.Combine(basePath, folderName)

                If Not Directory.Exists(fullpath) Then
                    Directory.CreateDirectory(fullpath)
                End If

                Dim openFileDialog As New OpenFileDialog()
                openFileDialog.Filter = "All Files|*.*"
                openFileDialog.Title = "Select a File to Upload"

                If openFileDialog.ShowDialog() = DialogResult.OK Then
                    Dim selectedFilePath As String = openFileDialog.FileName
                    Dim fileName As String = Path.GetFileName(selectedFilePath)

                    Dim destinationpath As String = Path.Combine(fullpath, fileName)
                    Try
                        File.Copy(selectedFilePath, destinationpath, True)
                        MessageBox.Show("File uploaded successfully!")
                    Catch ex As Exception
                        MessageBox.Show("Error uploading file: " & ex.Message)
                    End Try
                End If

            End Using
        End If



        If TypeOf AdvancedDataGridView1.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 And columnName = "Download" Then
            Using dvImpersonator As New dvImpersonator()
                dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

                Dim folderName As String = AdvancedDataGridView1.Rows(PQEIDRowIndex).Cells("DataGridViewTextBoxColumn1").Value

                Dim basePath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\ECN-FPI Report"

                Dim fullpath As String = Path.Combine(basePath, folderName)

                If Not Directory.Exists(fullpath) Then
                    MessageBox.Show("File Not found")
                    Exit Sub
                End If

                Dim files() As String = Directory.GetFiles(fullpath)
                Dim destinationFolderPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
                If files.Length > 0 Then
                    For Each sourceFile As String In files

                        Dim fileName As String = Path.GetFileName(sourceFile)
                        Dim destinationFile As String = Path.Combine(destinationFolderPath, fileName)
                        File.Copy(sourceFile, destinationFile, True)

                    Next
                    MessageBox.Show($"Download completed!")
                Else
                    MessageBox.Show("No files found in the source folder")
                End If


            End Using
        End If

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class


