Imports System
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Public Class AesEncryption

    Private ReadOnly Key As Byte()
    Private ReadOnly IV As Byte()

    Public Sub New()
        Key = Encoding.UTF8.GetBytes("A3B2C1D4E5F6G7H8")
        IV = Encoding.UTF8.GetBytes("H7G6F5E4D3C2B1A0")
    End Sub

    Public Function Encrypt(plainText As String) As String
        Using aes As Aes = Aes.Create()
            aes.Key = Key
            aes.IV = IV
            Dim encryptor As ICryptoTransform = aes.CreateEncryptor(aes.Key, aes.IV)
            Using ms As New MemoryStream()
                Using cs As New CryptoStream(ms, encryptor, CryptoStreamMode.Write)
                    Using sw As New StreamWriter(cs)
                        sw.Write(plainText)
                    End Using
                End Using
                Return Convert.ToBase64String(ms.ToArray())
            End Using
        End Using
    End Function
    Public Function Decrypt(cipherText As String) As String
        Using aes As Aes = Aes.Create()
            aes.Key = Key
            aes.IV = IV
            Dim decryptor As ICryptoTransform = aes.CreateDecryptor(aes.Key, aes.IV)
            Using ms As New MemoryStream(Convert.FromBase64String(cipherText))
                Using cs As New CryptoStream(ms, decryptor, CryptoStreamMode.Read)
                    Using sr As New StreamReader(cs)
                        Return sr.ReadToEnd()
                    End Using
                End Using
            End Using
        End Using
    End Function

End Class

