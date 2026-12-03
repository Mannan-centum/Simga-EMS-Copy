Imports QRCoder
Imports System.Drawing
Public Class FormQRCoder
    Public Sub New(inputText As String)
        InitializeComponent()
        GenerateQRCode(inputText)
    End Sub
    Private Sub GenerateQRCode(inputText As String)
        Try
            Dim qrGenerator As New QRCodeGenerator()
            Dim qrData As QRCodeData = qrGenerator.CreateQrCode(inputText, QRCodeGenerator.ECCLevel.Q)
            Dim qrCode As New QRCode(qrData)
            Dim qrCodeImage As Bitmap = qrCode.GetGraphic(20)

            picQRCode.BackgroundImage = qrCodeImage
        Catch ex As Exception
            MessageBox.Show("An error occurred while generating the QR code: " & ex.Message)
        End Try
    End Sub
End Class