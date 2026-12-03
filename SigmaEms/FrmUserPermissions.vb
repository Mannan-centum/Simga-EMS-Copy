Public Class FrmUserPermissions

    Dim mySig As New SigmaDataHandler

    Private Sub LoginNamesBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles LoginNamesBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.LoginNamesBindingSource.EndEdit()
        Me.LoginNamesTableAdapter.Update(Me.DataSetMaster.LoginNames)
        Me.LoginPermissionsBindingSource.EndEdit()
        Me.LoginPermissionsTableAdapter.Update(Me.DataSetMaster.LoginPermissions)
    End Sub

    Private Sub FrmUserPermissions_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DataSetMaster.HasChanges() Then
            Dim res As VariantType
            res = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If res = MsgBoxResult.Yes Then saveData()
            If res = MsgBoxResult.Cancel Then e.Cancel = True
        End If
        mySig.CloseConnection()
    End Sub

    Private Sub FrmUserPermissions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ProjectAndStageListTableAdapter.Fill(Me.DataSetMaster.ProjectAndStageList)
        Me.LoginNamesTableAdapter.Fill(Me.DataSetMaster.LoginNames)
        Me.LoginRolesMasterListTableAdapter.Fill(Me.DataSetMaster.LoginRolesMasterList)
        mySig.OpenConnection()
    End Sub

    Private Sub txtFilterProject_TextChanged(sender As Object, e As EventArgs) Handles txtFilterProject.TextChanged
        Dim bs As BindingSource = Me.ProjectAndStageListBindingSource
        If txtFilterProject.Text.Contains(","c) Then
            ' Handle comma-separated values case
            Dim projects As String() = txtFilterProject.Text.Split(","c)
            Dim filterBuilder As New System.Text.StringBuilder()

            For Each project As String In projects
                If filterBuilder.Length > 0 Then
                    filterBuilder.Append(" OR ")
                End If
                filterBuilder.AppendFormat("Project LIKE '%{0}%'", project.Trim())
            Next

            Dim stageFilter As String = String.Format("Stage LIKE '%{0}%'", Me.txtFilterStage.Text)

            bs.Filter = String.Format("({0}) AND {1}", filterBuilder.ToString(), stageFilter)
        Else
            ' Single project filter
            bs.Filter = String.Format("Project LIKE '%{0}%' AND Stage LIKE '%{1}%'", Me.txtFilterProject.Text, Me.txtFilterStage.Text)
        End If


    End Sub

    Private Sub txtFilterStage_TextChanged(sender As Object, e As EventArgs) Handles txtFilterStage.TextChanged
        Dim bs As BindingSource = Me.ProjectAndStageListBindingSource
        If txtFilterProject.Text.Contains(","c) Then
            ' Handle comma-separated values case
            Dim projects As String() = txtFilterProject.Text.Split(","c)
            Dim filterBuilder As New System.Text.StringBuilder()

            For Each project As String In projects
                If filterBuilder.Length > 0 Then
                    filterBuilder.Append(" OR ")
                End If
                filterBuilder.AppendFormat("Project LIKE '%{0}%'", project.Trim())
            Next

            Dim stageFilter As String = String.Format("Stage LIKE '%{0}%'", Me.txtFilterStage.Text)

            bs.Filter = String.Format("({0}) AND {1}", filterBuilder.ToString(), stageFilter)
        Else
            ' Single project filter
            bs.Filter = String.Format("Project LIKE '%{0}%' AND Stage LIKE '%{1}%'", Me.txtFilterProject.Text, Me.txtFilterStage.Text)
        End If


    End Sub

    Private Sub LoginNamesDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles LoginNamesDataGridView.CellEnter
        If Not LoginNamesDataGridView.CurrentRow.IsNewRow Then
            Dim loginName As String = LoginNamesDataGridView.CurrentRow.Cells("UserLoginName").Value
            Me.LoginPermissionsTableAdapter.Fill(Me.DataSetMaster.LoginPermissions, loginName)
            LabelUserName.Text = "Login Name: " & loginName
            btnCreateAuthorisation.Enabled = True
            btnClearPw.Visible = True
            btnClearPw.Text = "Clear Password for '" & loginName & "'"
        Else
            Me.LoginPermissionsTableAdapter.Fill(Me.DataSetMaster.LoginPermissions, "%")
            LabelUserName.Text = ""
            btnCreateAuthorisation.Enabled = False
            btnClearPw.Visible = False
        End If
    End Sub

    Private Sub txtFilterPermissions_TextChanged(sender As Object, e As EventArgs) Handles txtFilterPermissionProject.TextChanged, txtFilterPermissionStage.TextChanged
        Dim bs As BindingSource = Me.LoginPermissionsBindingSource
        ' Comma-separated projects are OR'ed, same as the Project filter above the stage list
        Dim projectFilterBuilder As New System.Text.StringBuilder()
        For Each project As String In txtFilterPermissionProject.Text.Split(","c)
            If projectFilterBuilder.Length > 0 Then
                projectFilterBuilder.Append(" OR ")
            End If
            projectFilterBuilder.AppendFormat("Project LIKE '%{0}%'", project.Trim().Replace("'", "''"))
        Next

        bs.Filter = String.Format("({0}) AND Stage LIKE '%{1}%'",
                                  projectFilterBuilder.ToString(),
                                  Me.txtFilterPermissionStage.Text.Replace("'", "''"))
    End Sub

    Private Sub btnCreateAuthorisation_Click(sender As Object, e As EventArgs) Handles btnCreateAuthorisation.Click
        saveData()
        btnCreateAuthorisation.Enabled = False

        Dim usrLoginName As String = ""
        For Each usrRow As DataGridViewRow In LoginNamesDataGridView.Rows
            If usrRow.Cells("colUserSelect").Value = True Then
                usrLoginName = usrRow.Cells("UserLoginName").Value
                Try
                    If mySig.CheckUserExists(usrLoginName) = 0 And usrLoginName.StartsWith("E") Then
                        mySig.CreateUser(usrLoginName, "Sig_User")
                    End If

                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
                For Each row As DataGridViewRow In ProjectAndStageListDataGridView.Rows
                    If row.Cells("colSelect").Value = True Then
                        Try
                            mySig.appendLoginPermission(usrLoginName, row.Cells("Project").Value, row.Cells("Stage").Value)
                        Catch ex As Exception
                            Logger.WriteException(ex.Message)
                        End Try
                    End If
                Next
            End If
        Next

        Me.LoginPermissionsTableAdapter.Fill(Me.DataSetMaster.LoginPermissions, LoginNamesDataGridView.CurrentRow.Cells("UserLoginName").Value)
        MsgBox("Authorisations created", MsgBoxStyle.Information)
        btnCreateAuthorisation.Enabled = True
    End Sub

    Private Sub ProjectAndStageListDataGridView_Enter(sender As Object, e As EventArgs) Handles ProjectAndStageListDataGridView.Enter
        saveData()
    End Sub

    Private Sub txtLoginName_TextChanged(sender As Object, e As EventArgs) Handles txtLoginName.TextChanged
        Dim bs As BindingSource = Me.LoginNamesBindingSource
        bs.Filter = "UserLoginName LIKE '%" & Me.txtLoginName.Text & "%' AND UserName LIKE '%" & Me.txtUserName.Text & "%'"
        unrUserNametxtbox.Text = txtLoginName.Text
    End Sub

    Private Sub txtUserName_TextChanged(sender As Object, e As EventArgs) Handles txtUserName.TextChanged
        Dim bs As BindingSource = Me.LoginNamesBindingSource
        bs.Filter = "UserLoginName LIKE '%" & Me.txtLoginName.Text & "%' AND UserName LIKE '%" & Me.txtUserName.Text & "%'"
    End Sub

    Private Sub btnDeselectAll_Click(sender As Object, e As EventArgs) Handles btnDeselectAll.Click
        For Each row As DataGridViewRow In ProjectAndStageListDataGridView.Rows
            row.Cells("colSelect").Value = False
        Next
    End Sub

    Private Sub btnCheckSelectedRows_Click(sender As Object, e As EventArgs) Handles btnCheckSelectedRows.Click
        For Each row As DataGridViewRow In ProjectAndStageListDataGridView.Rows
            If row.Selected = True Then row.Cells("colSelect").Value = True
        Next
    End Sub

    Private Sub btnClearPw_Click(sender As Object, e As EventArgs) Handles btnClearPw.Click
        mySig.ClearPassword(LoginNamesDataGridView.CurrentRow.Cells("UserLoginName").Value)
        MsgBox("Password cleared", MsgBoxStyle.Information)
    End Sub


    Private Sub unrUserNametxtbox_TextChanged(sender As Object, e As EventArgs) Handles unrUserNametxtbox.TextChanged
        updateroles()
    End Sub
    Private Sub updateroles()

        If mySig.CheckUserExists(unrUserNametxtbox.Text) > 0 Then
            Try
                Dim dbroles As String = mySig.GetCommaSeperatedDbRoles(unrUserNametxtbox.Text)
                Dim dbRolesList As List(Of String) = dbroles.Split(","c).ToList()

                For Each row As DataGridViewRow In LoginRolesMasterListDataGridView.Rows
                    If row.Cells(1).Value IsNot Nothing AndAlso dbRolesList.Contains(row.Cells(1).Value.ToString()) Then
                        row.Cells(0).Value = True
                    End If
                Next
                Dim data As New Dictionary(Of String, Double)

                data.Add("Accessible " & dbRolesList.Count, dbRolesList.Count)
                data.Add("Not provided " & LoginRolesMasterListDataGridView.Rows.Count - dbRolesList.Count, LoginRolesMasterListDataGridView.Rows.Count - dbRolesList.Count)
                Userstat.Text = "User found"
                ' Clear existing data points
                Chart1.Series("Series1").Points.Clear()

                ' Add new data points
                For Each kvp As KeyValuePair(Of String, Double) In data
                    Chart1.Series("Series1").Points.AddXY(kvp.Key, kvp.Value)
                Next
                Chart1.ChartAreas(0).Area3DStyle.Enable3D = True
                Chart1.ChartAreas(0).Area3DStyle.Inclination = 45
                Chart1.ChartAreas(0).Area3DStyle.Rotation = 45
                Chart1.ChartAreas(0).Area3DStyle.Perspective = 10
                Chart1.ChartAreas(0).Area3DStyle.PointDepth = 100
                Chart1.ChartAreas(0).Area3DStyle.PointGapDepth = 100
                ' Make background transparent
                Chart1.BackColor = Color.Transparent
                Chart1.ChartAreas(0).BackColor = Color.Transparent
                Chart1.ChartAreas(0).BackSecondaryColor = Color.Transparent
                Chart1.ChartAreas(0).ShadowColor = Color.Transparent
                Chart1.Series("Series1").BackSecondaryColor = Color.Transparent
                Chart1.Series("Series1")("PieDrawingStyle") = "SoftEdge"

                ' If you want to make the legend background transparent as well
                Chart1.Legends(0).BackColor = Color.Transparent
            Catch ex As Exception

            End Try

        Else
            For Each row As DataGridViewRow In LoginRolesMasterListDataGridView.Rows
                row.Cells(0).Value = False
            Next
            Chart1.Series("Series1").Points.Clear()
            Userstat.Text = "User not found press enter to create"
        End If



    End Sub
    Private Sub updateroles(searchfornewuser As Boolean)

        If mySig.CheckUserExists(unrUserNametxtbox.Text) > 0 Then
            Try
                Dim dbroles As String = mySig.GetCommaSeperatedDbRoles(unrUserNametxtbox.Text)
                Dim dbRolesList As List(Of String) = dbroles.Split(","c).ToList()

                For Each row As DataGridViewRow In LoginRolesMasterListDataGridView.Rows
                    If row.Cells(1).Value IsNot Nothing AndAlso dbRolesList.Contains(row.Cells(1).Value.ToString()) Then
                        row.Cells(0).Value = True
                    End If
                Next
                Dim data As New Dictionary(Of String, Double)

                data.Add("Accessible " & dbRolesList.Count, dbRolesList.Count)
                data.Add("Not provided " & LoginRolesMasterListDataGridView.Rows.Count - dbRolesList.Count, LoginRolesMasterListDataGridView.Rows.Count - dbRolesList.Count)

                ' Clear existing data points
                Chart1.Series("Series1").Points.Clear()

                ' Add new data points
                For Each kvp As KeyValuePair(Of String, Double) In data
                    Chart1.Series("Series1").Points.AddXY(kvp.Key, kvp.Value)
                Next
                Chart1.ChartAreas(0).Area3DStyle.Enable3D = True
                Chart1.ChartAreas(0).Area3DStyle.Inclination = 45
                Chart1.ChartAreas(0).Area3DStyle.Rotation = 45
                Chart1.ChartAreas(0).Area3DStyle.Perspective = 10
                Chart1.ChartAreas(0).Area3DStyle.PointDepth = 100
                Chart1.ChartAreas(0).Area3DStyle.PointGapDepth = 100
                ' Make background transparent
                Chart1.BackColor = Color.Transparent
                Chart1.ChartAreas(0).BackColor = Color.Transparent
                Chart1.ChartAreas(0).BackSecondaryColor = Color.Transparent
                Chart1.ChartAreas(0).ShadowColor = Color.Transparent
                Chart1.Series("Series1").BackSecondaryColor = Color.Transparent
                Chart1.Series("Series1")("PieDrawingStyle") = "SoftEdge"

                ' If you want to make the legend background transparent as well
                Chart1.Legends(0).BackColor = Color.Transparent
            Catch ex As Exception

            End Try

        Else
            Dim result = MessageBox.Show("User not found, Would you like to create?", "Not found", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                mySig.CreateUser(unrUserNametxtbox.Text, "Sig_User")
                updateroles()
            End If

        End If



    End Sub





    Private Sub unrUserNametxtbox_KeyDown(sender As Object, e As KeyEventArgs) Handles unrUserNametxtbox.KeyDown
        If e.KeyCode = Keys.Enter Then
            updateroles(True)
        End If

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        mySig.UpdateAccessibleRoles(newRoleList(), unrUserNametxtbox.Text)
        MsgBox("Update Successful")
        updateroles()
    End Sub

    Private Function newRoleList() As String
        Dim updateddbroles As String = "Sig_User"
        For Each row As DataGridViewRow In LoginRolesMasterListDataGridView.Rows
            If row.Cells(1).Value IsNot Nothing AndAlso row.Cells(0).Value = True Then
                If row.Cells(1).Value.ToString.Trim() <> "Sig_User" Then
                    updateddbroles = updateddbroles & "," & row.Cells(1).Value.ToString.Trim()
                End If

            End If
        Next
        newRoleList = updateddbroles
    End Function

    Private Sub btnRemoveUser_Click(sender As Object, e As EventArgs) Handles btnRemoveUser.Click
        mySig.Removeuser(unrUserNametxtbox.Text)
    End Sub

    Private Sub txtSearchRole_TextChanged(sender As Object, e As EventArgs) Handles txtSearchRole.TextChanged
        LoginRolesMasterListDataGridView.Invalidate()
        ' Scroll the first matching role into view; rows are only highlighted, never hidden
        For Each row As DataGridViewRow In LoginRolesMasterListDataGridView.Rows
            If IsRoleSearchMatch(row) Then
                LoginRolesMasterListDataGridView.FirstDisplayedScrollingRowIndex = row.Index
                Exit For
            End If
        Next
    End Sub

    ' Highlighting is applied while painting, so it survives sorting and re-filling the grid
    Private Sub LoginRolesMasterListDataGridView_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles LoginRolesMasterListDataGridView.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If IsRoleSearchMatch(LoginRolesMasterListDataGridView.Rows(e.RowIndex)) Then
            e.CellStyle.BackColor = Color.Yellow
        End If
    End Sub

    Private Function IsRoleSearchMatch(row As DataGridViewRow) As Boolean
        Dim searchText As String = txtSearchRole.Text.Trim()
        If searchText = "" OrElse row.Cells(1).Value Is Nothing Then Return False
        Return row.Cells(1).Value.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
    End Function

End Class