Imports System.Data
Imports System.Data.SqlClient

Public Class FrmMigrateUsers

    Dim SigmaEmsNewServerConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString.Replace("CENTUMDBS", "CENTUMTS2012"))
    Dim orphanedUsers As New Dictionary(Of String, Byte())

    Private Sub btnGetOrphanedUsers_Click(sender As Object, e As EventArgs) Handles btnGetOrphanedUsers.Click
        SigmaEmsNewServerConn.Open()
        Dim sqlStr As String = "SELECT dp.type_desc, dp.SID, dp.name AS user_name " &
                                "FROM sys.database_principals AS dp " &
                                "LEFT JOIN sys.server_principals AS sp ON dp.SID = sp.SID " &
                                "WHERE sp.SID Is NULL and dp.type_desc = 'SQL_USER' and dp.default_schema_name = 'dbo' " &
                                "order by dp.name;"
        'AND authentication_type_desc = 'INSTANCE'
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsNewServerConn)
        cmd.CommandType = CommandType.Text

        orphanedUsers.Clear()
        Dim MyReader As SqlDataReader = cmd.ExecuteReader()
        If MyReader.HasRows Then
            Do While MyReader.Read()
                dgvUsers.Rows.Add()
                orphanedUsers.Add(MyReader.GetValue(2), MyReader.GetValue(1))
                dgvUsers.Rows(dgvUsers.RowCount - 1).Cells("UserName").Value = MyReader.GetValue(2)
                dgvUsers.Rows(dgvUsers.RowCount - 1).Cells("SID").Value = ByteArrayToHex(MyReader.GetValue(1))
            Loop
        End If
        MyReader.Close()
        SigmaEmsNewServerConn.Close()
    End Sub

    Private Function ByteArrayToHex(ByRef ByteArray() As Byte) As String
        Dim l As Long
        Dim strRet As String = ""
        For l = LBound(ByteArray) To UBound(ByteArray)
            strRet = strRet & Strings.Right("0" & Hex$(ByteArray(l)), 2)
        Next l
        ByteArrayToHex = strRet
    End Function


    Private Sub btnCreateLogins_Click(sender As Object, e As EventArgs) Handles btnCreateLogins.Click
        If orphanedUsers.Count = 0 Then Exit Sub
        SigmaEmsNewServerConn.Open()
        For Each kvp As KeyValuePair(Of String, Byte()) In orphanedUsers
            If kvp.Key = "E8871" Then
                Dim sqlStr As String = "CREATE LOGIN " & kvp.Key & " WITH PASSWORD = 'CHANGE_ME_LOGIN_PASSWORD', SID = 0x" & ByteArrayToHex(kvp.Value) & ";"
                Dim cmd As New SqlCommand(sqlStr, SigmaEmsNewServerConn)
                cmd.CommandType = CommandType.Text
                cmd.ExecuteNonQuery()
            End If
        Next
        SigmaEmsNewServerConn.Close()
    End Sub


End Class