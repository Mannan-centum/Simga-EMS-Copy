Imports System.IO

Public Class FrmCocSignatureUpload

    Dim mySig As New SigmaDataHandler
    Dim selectedImagePath As String = ""

    Private Sub FrmCocSignatureUpload_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not currentUserDbRoles.Contains("Sig_Admin") Then
            MessageBox.Show("Access Denied. Only Sig_Admin can manage COC signatures.",
                            "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Exit Sub
        End If
        mySig.OpenConnection()
        chkActive.Checked = True
        LoadSignatures()
    End Sub

    Private Sub FrmCocSignatureUpload_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub LoadSignatures()
        Try
            dgvSignatures.DataSource = mySig.getAllCocSignatures()
        Catch ex As Exception
            MessageBox.Show("Error loading signatures: " & ex.Message,
                            "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvSignatures_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSignatures.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvSignatures.Rows(e.RowIndex)
        txtSignatureId.Text = row.Cells("SignatureID").Value.ToString()
        txtEmployeeId.Text = If(IsDBNull(row.Cells("EmployeeId").Value), "", row.Cells("EmployeeId").Value.ToString())
        txtPersonName.Text = row.Cells("PersonName").Value.ToString()
        txtDesignation.Text = row.Cells("Designation").Value.ToString()
        chkActive.Checked = Convert.ToBoolean(row.Cells("IsActive").Value)
        txtImagePath.Text = ""
        selectedImagePath = ""
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "Select Signature Image"
            dlg.Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All Files (*.*)|*.*"
            If dlg.ShowDialog() = DialogResult.OK Then
                selectedImagePath = dlg.FileName
                txtImagePath.Text = dlg.FileName
            End If
        End Using
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtSignatureId.Text.Trim() <> "" AndAlso Not IsNumeric(txtSignatureId.Text) Then
            MessageBox.Show("Signature ID must be a number (or leave blank for new entries).",
                            "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If txtEmployeeId.Text.Trim() = "" Then
            MessageBox.Show("Employee ID is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If txtPersonName.Text.Trim() = "" Then
            MessageBox.Show("Person Name is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim imageBytes As Byte() = Nothing
        If selectedImagePath <> "" AndAlso File.Exists(selectedImagePath) Then
            Try
                imageBytes = File.ReadAllBytes(selectedImagePath)
            Catch ex As Exception
                MessageBox.Show("Could not read image: " & ex.Message,
                                "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End If

        ' If updating existing row without new image, preserve old image
        If imageBytes Is Nothing Then
            If MessageBox.Show("No image selected. Save text-only changes for this signature?",
                               "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Exit Sub
            End If
        End If

        Dim sigId As Integer = 0
        If IsNumeric(txtSignatureId.Text) Then sigId = CInt(txtSignatureId.Text)
        Try
            mySig.upsertCocSignature(sigId, txtEmployeeId.Text.Trim(),
                                     txtPersonName.Text.Trim(), txtDesignation.Text.Trim(),
                                     imageBytes, chkActive.Checked)
            MessageBox.Show("Signature saved successfully.", "Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSignatures()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show("Save error: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub ClearForm()
        txtSignatureId.Text = ""
        txtEmployeeId.Text = ""
        txtPersonName.Text = ""
        txtDesignation.Text = ""
        txtImagePath.Text = ""
        selectedImagePath = ""
        chkActive.Checked = True
    End Sub

End Class
