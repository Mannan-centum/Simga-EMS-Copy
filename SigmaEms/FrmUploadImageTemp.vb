Imports System.IO
Imports System.Data
Imports System.Data.SqlClient


Public Class FrmUploadImageTemp

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim fileStream As New FileStream("C:\Users\Satishkumar.CENTUM\Desktop\123.jpg", FileMode.Open, FileAccess.Read)
        Dim binaryReader As New BinaryReader(fileStream)
        Dim arrayOfBytes() As Byte = binaryReader.ReadBytes(fileStream.Length)
        Dim dbConnection As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)

        Dim dbcommand As New SqlCommand("UPDATE WorkOrder " & _
                                        "SET TravellerImage = @TravellerImage " & _
                                        "WHERE (WorkOrderNumber = @WorkOrderNumber)", dbConnection)

        dbcommand.Parameters.AddWithValue("@TravellerImage", arrayOfBytes)
        dbcommand.Parameters.AddWithValue("@WorkOrderNumber", "EPB164205-01")
        dbConnection.Open()
        dbcommand.ExecuteNonQuery()
        dbConnection.Close()
    End Sub

End Class