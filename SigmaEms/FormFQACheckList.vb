Imports System.Windows.Controls
Imports System.Drawing
Imports DomainLoginInAppication


Public Class FormFQACheckList
    Dim balloonDiagramUploadPath As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\BalloonDiagram\"
    Dim FQACheckListImages As String = "\\centumfileshare.file.core.windows.net\emsfs\Projects\Requirement document\FQACheckListImages\"
    Dim actual As New Dictionary(Of Integer, String)
    Dim currentSerialNumber As String = ""
    Dim mysig As New SigmaDataHandler
    Private Sub FormFQACheckList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetQa.FQACheckList' table. You can move, or remove it, as needed.

        mysig.OpenConnection()
    End Sub
    Private Sub cmbProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProducts.SelectedIndexChanged
        Me.OperationTableAdapter.Fill(Me.DataSetMaster.Operation, cmbProducts.SelectedValue)

    End Sub
    Private Sub BtnAddNew_Click(sender As Object, e As EventArgs) Handles BtnAddNew.Click
        Me.DataSetMaster.FQACheckListMaster.Clear()
        FQACheckListMasterBindingSource.AddNew()
        Dim currentRow As DataRowView = DirectCast(FQACheckListMasterBindingSource.Current, DataRowView)
        If currentRow IsNot Nothing Then
            currentRow("ProductCode") = cmbProducts.Text
            currentRow("ProductID") = cmbProducts.SelectedValue
            currentRow("OperationID") = cmbStage.SelectedValue
            currentRow("Stage") = cmbStage.Text
            currentRow("DocumentName") = txtDocumentName.Text
            currentRow("RevNo") = txtRevisionNumber.Text
            currentRow("ReasonForChange") = txtReasonForChange.Text
            currentRow("CreatedBy") = currentUserName & "(" & Now & ")"
        End If
        Try
            Me.Validate()
            FQACheckListMasterBindingSource.EndEdit()
            FQACheckListMasterTableAdapter.Update(Me.DataSetMaster.FQACheckListMaster)
            Me.FQACheckListMasterTableAdapter.Fill(Me.DataSetMaster.FQACheckListMaster)
            FQACheckListMasterAdvancedDataGridView.Rows(FQACheckListMasterAdvancedDataGridView.Rows.Count - 1).Selected = True
            MessageBox.Show("New record added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnChooseAndUpload_Click(sender As Object, e As EventArgs) Handles btnChooseAndUpload.Click
        Using dvImpersonator As New dvImpersonator()
            dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

            Using openFileDialog As New OpenFileDialog
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
                openFileDialog.Title = "Select an Image"
                If openFileDialog.ShowDialog() = DialogResult.OK Then
                    BallonDiagramImageBox.Image = Drawing.Image.FromFile(openFileDialog.FileName)
                    Dim fileName As String = FQACheckListMasterAdvancedDataGridView.CurrentRow.Cells("FQACheckListMasterID").Value
                    Dim destinationPath As String = IO.Path.Combine(balloonDiagramUploadPath, fileName)
                    Try
                        IO.File.Copy(openFileDialog.FileName, destinationPath, overwrite:=True)
                        MessageBox.Show($"Image uploaded successfully to {destinationPath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Catch ex As Exception
                        MessageBox.Show($"Error uploading the image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If
            End Using
        End Using
    End Sub

    Private Sub FQACheckListMasterAdvancedDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles FQACheckListMasterAdvancedDataGridView.CellEnter
        Using dvImpersonator As New dvImpersonator()
            dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)

            Try
                BallonDiagramImageBox.BackgroundImage = Drawing.Image.FromFile(IO.Path.Combine(balloonDiagramUploadPath, FQACheckListMasterAdvancedDataGridView.CurrentRow.Cells("FQACheckListMasterID").Value))
            Catch ex As Exception
                BallonDiagramImageBox.BackgroundImage = Drawing.Image.FromFile("\\centumfileshare.file.core.windows.net\emsfs\Projects\VS2015\Backup\sujithsk\Images\UploadImage.jpg")
            End Try
            Me.FQACheckListTableAdapter.Fill(Me.DataSetQa.FQACheckList, FQACheckListMasterAdvancedDataGridView.CurrentRow.Cells("FQACheckListMasterID").Value)
        End Using
    End Sub

    Private Sub btnSaveChekList_Click(sender As Object, e As EventArgs) Handles btnSaveChekList.Click
        Dim bs As BindingSource = FQACheckListBindingSource
        For i = 0 To bs.Count - 1
            bs.Position = i
            FQACheckListMasterIDTextBox.Text = FQACheckListMasterAdvancedDataGridView.CurrentRow.Cells("FQACheckListMasterID").Value
        Next
        Me.Validate()
        FQACheckListBindingSource.EndEdit()
        FQACheckListTableAdapter.Update(Me.DataSetQa.FQACheckList)
        Me.DataSetQa.FQACheckList.Clear()
        Me.FQACheckListTableAdapter.Fill(Me.DataSetQa.FQACheckList, FQACheckListMasterAdvancedDataGridView.CurrentRow.Cells("FQACheckListMasterID").Value)

    End Sub

    Private Sub btnChooseAndUploadRefrenceImage_Click(sender As Object, e As EventArgs) Handles btnChooseAndUploadRefrenceImage.Click
        If txtFQACheckListID.Text < 1 Then
            MsgBox("CheckList item is not selected")
            Exit Sub
        End If
        Using dvImpersonator As New dvImpersonator()
            dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
            Using openFileDialog As New OpenFileDialog
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
                openFileDialog.Title = "Select an Image"
                If openFileDialog.ShowDialog() = DialogResult.OK Then
                    BallonDiagramImageBox.Image = Drawing.Image.FromFile(openFileDialog.FileName)
                    Dim fileName As String = txtFQACheckListID.Text
                    Dim destinationPath As String = IO.Path.Combine(FQACheckListImages, fileName)
                    Try
                        IO.File.Copy(openFileDialog.FileName, destinationPath, overwrite:=True)
                        MessageBox.Show($"Image uploaded successfully to {destinationPath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Catch ex As Exception
                        MessageBox.Show($"Error uploading the image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If
            End Using
        End Using
    End Sub

    Private Sub txtFQACheckListID_TextChanged(sender As Object, e As EventArgs) Handles txtFQACheckListID.TextChanged
        Using dvImpersonator As New dvImpersonator()
            dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
            Try
                RefrenceImage.BackgroundImage = Drawing.Image.FromFile(IO.Path.Combine(FQACheckListImages, txtFQACheckListID.Text))
            Catch ex As Exception
                RefrenceImage.BackgroundImage = Drawing.Image.FromFile("\\centumfileshare.file.core.windows.net\emsfs\Projects\VS2015\Backup\sujithsk\Images\UploadImage.jpg")
            End Try
        End Using
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        If TabControl1.SelectedTab.Text = "PQE" Then
            If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
                MessageBox.Show("Access Denied")
                Exit Sub
            End If


            Me.FQACheckListMasterTableAdapter.Fill(Me.DataSetMaster.FQACheckListMaster)
            Me.ProductListTableAdapter.Fill(Me.DataSetPPC.ProductList)
        Else
            Me.DataSetQa.FQACheckList.Clear()
        End If
    End Sub

    Private Sub FQACheckListIDTextBox_TextChanged(sender As Object, e As EventArgs) Handles FQACheckListIDTextBox.TextChanged
        Try
            RefrenceImage.BackgroundImage = Drawing.Image.FromFile(IO.Path.Combine(FQACheckListImages, FQACheckListIDTextBox.Text))
        Catch ex As Exception
            Try
                RefrenceImage.BackgroundImage = Drawing.Image.FromFile(IO.Path.Combine(balloonDiagramUploadPath, FQACheckListMasterIDTextBox1.Text))
            Catch ex2 As Exception
            End Try

        End Try
    End Sub

    Private Sub btnSaveActual_Click(sender As Object, e As EventArgs) Handles btnSaveActual.Click
        If txtActual.Text = "" Then
            MsgBox("Actual Not Updated")
            Exit Sub
        End If
        If txtMeasurementTool.Text = "" Then
            MsgBox("Tool Not Updated")
            Exit Sub
        End If
        If SpecificationTextBox1.Text <> "" Then
            Dim actual As Double = 0
            Try
                actual = (txtActual.Text)
            Catch ex As Exception
                MsgBox("Invalid Actual Value")
                Exit Sub
            End Try
            If LSLTextBox1.Text = "" Then
                LSLTextBox1.Text = SpecificationTextBox1.Text
                USLTextBox1.Text = LSLTextBox1.Text
            End If
            If Not (actual >= LSLTextBox1.Text And actual <= USLTextBox1.Text) Then
                MsgBox("Invalid Actual Value")
                Exit Sub
            End If
        Else
            If txtActual.Text <> "OK" Then
                MsgBox("Invalid Actual Value")
                Exit Sub
            End If
        End If

        If actual.ContainsKey(woFQAChecklistId.Text) Then
            actual(woFQAChecklistId.Text) = txtActual.Text & "!" & txtMeasurementTool.Text
            MsgBox("Value Recorded")
        Else
            actual.Add(woFQAChecklistId.Text, txtActual.Text & "!" & txtMeasurementTool.Text)
            MsgBox("Value Recorded")
        End If
        markStageOut()


    End Sub

    Dim SNbdata As New List(Of String)()
    Private Sub txtSerialNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNumber.KeyDown
        If e.KeyCode = Keys.Enter Then
            currentSerialNumber = txtSerialNumber.Text

            SNbdata = mysig.getSNbdata(currentSerialNumber)

            Dim dt As DataTable = mysig.GetAuthorisedProjectsAndStagesForUser(currentUserName, SNbdata(4), SNbdata(5))

            If dt.Rows.Count = 0 Then
                MsgBox($"You are not authorised to perform operation {SNbdata(4)} for project {SNbdata(5)}",
                       MsgBoxStyle.Information)
                txtSerialNumber.Text = ""
                Return
            End If

            Me.FQACheckList1TableAdapter.Fill(Me.DataSetQa.FQACheckList1, currentSerialNumber)
        End If
    End Sub

    Private Sub woFQAChecklistId_TextChanged(sender As Object, e As EventArgs) Handles woFQAChecklistId.TextChanged
        Using dvImpersonator As New dvImpersonator()
            dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
            Try
                CheckListReferenceImage.BackgroundImage = Drawing.Image.FromFile(IO.Path.Combine(FQACheckListImages, woFQAChecklistId.Text))
            Catch ex As Exception
                Try
                    CheckListReferenceImage.BackgroundImage = Drawing.Image.FromFile(IO.Path.Combine(balloonDiagramUploadPath, woChecklistMasterID.Text))
                Catch ex2 As Exception
                End Try

            End Try
        End Using
        txtActual.Clear()
        txtMeasurementTool.Clear()
        If actual.ContainsKey(woFQAChecklistId.Text) Then
            Dim value = actual(woFQAChecklistId.Text)
            txtActual.Text = value.Split("!")(0)
            txtMeasurementTool.Text = value.Split("!")(1)
        End If

    End Sub

    Private Sub woChecklistMasterID_TextChanged(sender As Object, e As EventArgs) Handles woChecklistMasterID.TextChanged
        actual.Clear()
    End Sub

    Public Sub markStageOut()
        If actual.Count <> FQACheckList1BindingSource.Count Then
            Exit Sub
        End If

        Dim woid = mysig.getWorkOrderIdForASerialNb(currentSerialNumber)
        Dim currentStageGroup As String = ""
        Dim wipstage = mysig.getWipStageForASerialNb(currentSerialNumber)
        Dim stageconfigured = mysig.getStageForACheckList(woChecklistMasterID.Text)
        If Not wipstage.Contains(stageconfigured) Then
            MsgBox($"Seial Number Does Not Belong To {stageconfigured}")
            Exit Sub
        End If
        Dim WoOpID As Integer = mysig.getWoOpID(woid, wipstage.Substring(4))
        If Not WoOpID > 0 Then
            MsgBox("Error")
            Exit Sub
        End If

        Dim woOpSlNbId As Long = mysig.getWoOpSerialNbIdForASerialNb(WoOpID, currentSerialNumber)
        ' Dim woOpSlNbId_Temp As Long = mySig.getWoOpSerialNbIdForASerialNb_Temp(CLng(cmbStage.SelectedValue), currentSerialNumber)


        If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry

            woOpSlNbId = mysig.appendWoOpSerialNb(WoOpID, currentSerialNumber, "P", "")



        Else 'Declared as fail already. Update only the new declaration status

            If mysig.isPendingForDebug(currentSerialNumber) Then
                MsgBox("Serial number " & currentSerialNumber & " is pending for Debug", True)
                currentSerialNumber = ""
                Exit Sub
            End If
            If mysig.isPendingForRework(woOpSlNbId) = True Then
                MsgBox("Serial number " & currentSerialNumber & " is pending for rework", True)
                currentSerialNumber = ""
                Exit Sub
            End If
            If mysig.isScrapDeclared(woOpSlNbId) = True Then
                MsgBox("Serial number " & currentSerialNumber & " is declared as scrap", True)
                currentSerialNumber = ""
                Exit Sub
            End If


            Dim lastRejectGroupNb = mysig.getLastRejectGroupNb(woOpSlNbId)

            mysig.changeWoOpSerialNbStatus(woOpSlNbId, "P", lastRejectGroupNb, "")
            ' mySig.changeWoOpSerialNbStatus_Temp(woOpSlNbId_Temp, Strings.Left(cmbPassFail.Text, 1), lastRejectGroupNb, txtRemarks.Text)

        End If
        For Each item In actual
            mysig.InsertWorkOrderFQACheck(item.Key, woOpSlNbId, item.Value.Split("!")(0), item.Value.Split("!")(1))
        Next

        Dim currentStage = mysig.getCurrentStageForASerialNb(woid, currentSerialNumber, currentStageGroup)


        If currentStage = "" Then
            currentStage = "Closed"
            currentStageGroup = "Closed"
        End If
        mysig.updateWipStageForASerialNb(currentSerialNumber, currentStage, currentStageGroup)
        txtSerialNumber.Clear()
        actual.Clear()
        Me.DataSetQa.FQACheckList1.Clear()
    End Sub

    Private Sub chkOk_CheckedChanged(sender As Object, e As EventArgs) Handles chkOk.CheckedChanged
        If chkOk.CheckState = CheckState.Checked Then
            txtActual.Text = "OK"
        End If

    End Sub

    Private Sub txtActual_TextChanged(sender As Object, e As EventArgs) Handles txtActual.TextChanged
        chkOk.CheckState = CheckState.Unchecked
    End Sub

    Private Sub TabControl1_Selecting(sender As Object, e As TabControlCancelEventArgs) Handles TabControl1.Selecting
        If e.TabPage.Name = "TabPagePQE" Then
            If Not currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
                MessageBox.Show("Access Denied")
                e.Cancel = True
                Exit Sub
            End If

        End If
    End Sub
End Class