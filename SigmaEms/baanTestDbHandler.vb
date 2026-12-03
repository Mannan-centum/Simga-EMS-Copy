Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.Office.Interop.Excel

Public Class baanTestDbHandler

    Dim baanTestDbConn As New SqlConnection(SigmaEms.My.Settings.baantestdbConnectionString)

    Public Sub OpenConnection()
        baanTestDbConn.Open()
    End Sub

    Public Sub CloseConnection()
        baanTestDbConn.Close()
    End Sub

    'Public Function getShelfLifeDays(ByVal partNb As String) As Double
    '    Dim sqlStr As String = "SELECT t_kpsl, t_npsl FROM dbo.twhwmd400120 WHERE (LTRIM(RTRIM(t_item)) = '" & partNb & "')"
    '    Dim cmd As New SqlCommand(sqlStr, baanTestDbConn)
    '    cmd.CommandType = CommandType.Text

    '    Dim shelfLifePeriod As Long = 0
    '    Dim shelfLifeDuration As Long = 0

    '    Dim myReader As SqlDataReader = cmd.ExecuteReader()
    '    If myReader.HasRows Then
    '        Do While myReader.Read()
    '            shelfLifePeriod = myReader.GetValue(0)
    '            shelfLifeDuration = myReader.GetValue(1)
    '        Loop
    '    Else
    '        getShelfLifeDays = -999
    '    End If
    '    myReader.Close()

    '    If getShelfLifeDays = -999 Then Exit Function

    '    Select Case shelfLifePeriod
    '        Case 1 'days
    '            getShelfLifeDays = shelfLifeDuration
    '        Case 2 'months
    '            getShelfLifeDays = shelfLifeDuration * 30
    '        Case 3 'years
    '            getShelfLifeDays = shelfLifeDuration * 365
    '        Case 4 'not applicable
    '            getShelfLifeDays = -888
    '        Case Else
    '            getShelfLifeDays = -999
    '    End Select

    'End Function


    'Public Function getStorageLocationForPartNb(ByVal partNb As String) As String
    '    Dim sqlStr As String = "SELECT t_loca FROM dbo.twhwmd302120 WHERE (LTRIM(RTRIM(t_item)) = '" & partNb & "')"
    '    Dim cmd As New SqlCommand(sqlStr, baanTestDbConn)
    '    cmd.CommandType = CommandType.Text
    '    Dim s As String = TryCast(cmd.ExecuteScalar, String)
    '    If s Is Nothing Then s = ""
    '    getStorageLocationForPartNb = s
    'End Function

    Public Sub OpenAndSaveExcelFile(filepath As String)
        Dim excelApp As New Application()
        Dim workbook As Workbook = Nothing

        Try
            ' Open the Excel file
            workbook = excelApp.Workbooks.Open(filepath)

            ' Save the file to fix formatting issues
            workbook.Save()

            ' Close the workbook
            workbook.Close()
        Catch ex As Exception
            ' Handle exceptions
            MessageBox.Show($"Error: {ex.Message}")
        Finally
            ' Quit the Excel application
            excelApp.Quit()

        End Try
    End Sub

End Class
