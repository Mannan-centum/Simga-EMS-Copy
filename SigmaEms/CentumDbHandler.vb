Imports System.Data
Imports System.Data.SqlClient
Public Class CentumDbHandler

    Dim CentumConn As New SqlConnection(SigmaEms.My.Settings.CentumConnectionString)

    Public Sub OpenConnection()
        CentumConn.Open()
    End Sub

    Public Sub CloseConnection()
        CentumConn.Close()
    End Sub

    Public Sub deletectbbycpn()
        OpenConnection()
        Dim cmd As New SqlCommand("TRUNCATE TABLE CTB_By_CPN", CentumConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
        CloseConnection()
    End Sub

    Public Sub deletectbsummary()
        OpenConnection()
        Dim cmd As New SqlCommand("TRUNCATE TABLE CTB_Summary", CentumConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
        CloseConnection()
    End Sub

End Class