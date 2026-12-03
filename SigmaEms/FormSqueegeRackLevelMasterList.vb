Imports System.Data
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices

Public Class FormSqueegeRackLevelMasterList
    Dim mysig As New SigmaDataHandler

    Private Sub FormSqueegeRackLevelMasterList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'SigmaEmsDataSet1.TblSqueegeRackLevelMasterList' table. You can move, or remove it, as needed.
        Me.TblSqueegeRackLevelMasterListTableAdapter.Fill(Me.SigmaEmsDataSet1.TblSqueegeRackLevelMasterList)

    End Sub

    'Private Sub TblSqueegeRackLevelMasterListBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)

    '    TblSqueegeRackLevelMasterListDataGridView.CurrentRow.Cells("UpdatedDate").Value = Now.Date
    '    TblSqueegeRackLevelMasterListDataGridView.CurrentRow.Cells("UpdatedBy").Value = currentUserName
    '    Me.Validate()
    '    Me.TblSqueegeRackLevelMasterListBindingSource.EndEdit()
    '    Me.TblSqueegeRackLevelMasterListTableAdapter.Update(Me.SigmaEmsDataSet1)
    'End Sub

    Private Sub applyfilter()
        Try
            Dim dgv As DataGridView = Me.TblSqueegeRackLevelMasterListDataGridView
            Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

            Me.TblSqueegeRackLevelMasterListBindingSource.Filter = col.DataPropertyName.ToString & " Like '%" & TxtFilter.Text & "%'"
            Me.Refresh()

            If dgv.RowCount > 0 Then

                dgv.CurrentCell = dgv(col.Index, 0)


            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub TblSqueegeRackLevelMasterListDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles TblSqueegeRackLevelMasterListDataGridView.CellClick
        Dim col As DataGridViewColumn = TblSqueegeRackLevelMasterListDataGridView.CurrentCell.OwningColumn
        Labelfilterby.Text = "By " & col.DataPropertyName.ToString
    End Sub

    Private Sub TextBoxFilter_TextChanged(sender As Object, e As EventArgs) Handles TxtFilter.TextChanged
        applyfilter()
    End Sub


    Private Sub SaveData()
        Dim checkQuery As String = "SELECT COUNT(*) FROM TblSqueegeRackLevelMasterList WHERE SqueegeName = @SqueegeName AND RackNo = @RackNo AND Type = @Type"

        Dim insertQuery As String = "INSERT INTO TblSqueegeRackLevelMasterList (SqueegeName, RackNo, Type, Remarks, UpdatedBy, UpdatedDate) " &
                                "VALUES (@SqueegeName, @RackNo, @Type, @Remarks, @UpdatedBy, CONVERT(date, GETDATE()))"
        Using sqlConnection As New SqlConnection(My.Settings.SigmaEmsConnectionString)
            Try
                sqlConnection.Open()
                Using checkCommand As New SqlCommand(checkQuery, sqlConnection)
                    ' Add the parameters with values
                    checkCommand.Parameters.AddWithValue("@SqueegeName", TxtSqueegeName.Text.Trim())
                    checkCommand.Parameters.AddWithValue("@RackNo", TxtRackNo.Text.Trim())
                    checkCommand.Parameters.AddWithValue("@Type", CmbType.Text.Trim())

                    Dim recordCount As Integer = Convert.ToInt32(checkCommand.ExecuteScalar())

                    If recordCount > 0 Then

                        MessageBox.Show("A record with the same SqueegeName, RackNo, and Type already exists.", "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                Using sqlCommand As New SqlCommand(insertQuery, sqlConnection)
                    sqlCommand.Parameters.AddWithValue("@SqueegeName", TxtSqueegeName.Text.Trim())
                    sqlCommand.Parameters.AddWithValue("@RackNo", TxtRackNo.Text.Trim())
                    sqlCommand.Parameters.AddWithValue("@Type", CmbType.Text.Trim())
                    sqlCommand.Parameters.AddWithValue("@Remarks", TxtRemarks.Text.Trim())
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", currentUserName)
                    sqlCommand.ExecuteNonQuery()
                    MessageBox.Show("Data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub textboxclear()
        TxtSqueegeName.Text = ""
        TxtRackNo.Text = ""
        CmbType.Text = ""
        TxtRemarks.Text = ""
    End Sub

    Private Sub loaddata()
        Dim Query As String = "SELECT TblSqueegeRackLevelMasterList.* FROM TblSqueegeRackLevelMasterList"
        Using connection As New SqlConnection(My.Settings.SigmaEmsConnectionString)
            Using Command As New SqlCommand(Query, connection)
                Dim adapter As New SqlDataAdapter(Command)
                Dim datatable As New DataTable()
                adapter.Fill(datatable)
                TblSqueegeRackLevelMasterListDataGridView.DataSource = datatable
            End Using
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If currentUserDbRoles.Contains("Sig_SqueegeeEng") Then
            SaveData()
            textboxclear()
            loaddata()
        Else
            MsgBox("Access Denied")
        End If



    End Sub

    Private Sub FillByToolStripButton_Click(sender As Object, e As EventArgs)
        Try
            Me.TblSqueegeRackLevelMasterListTableAdapter.FillBy(Me.SigmaEmsDataSet1.TblSqueegeRackLevelMasterList)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If currentUserDbRoles.Contains("Sig_DeleteSqueegeRacklevel") Then
            If TblSqueegeRackLevelMasterListDataGridView.CurrentRow IsNot Nothing Then

                Dim currentrow As DataGridViewRow = TblSqueegeRackLevelMasterListDataGridView.CurrentRow

                Dim SqueegeeName As String = currentrow.Cells("SqueegeNameDataGridViewTextBoxColumn").Value

                Dim RackNo As String = currentrow.Cells("RackNoDataGridViewTextBoxColumn").Value

                Dim Type As String = currentrow.Cells("TypeDataGridViewTextBoxColumn").Value

                If MessageBox.Show("Are you sure you want to delete this Squeegee", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Try
                        mysig.DeleteSqueegeeRacklevellist(SqueegeeName, Type)
                        MessageBox.Show("Selected Squeegee Deleted Successfully", "Delete Squeegee", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.TblSqueegeRackLevelMasterListTableAdapter.FillBy(Me.SigmaEmsDataSet1.TblSqueegeRackLevelMasterList)
                        loaddata()

                    Catch ex As Exception
                        MessageBox.Show("An error occurred while deleting the record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try

                Else
                    MessageBox.Show("Please select a row to delete.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        Else
            MessageBox.Show("Access Denied")
        End If
    End Sub
End Class