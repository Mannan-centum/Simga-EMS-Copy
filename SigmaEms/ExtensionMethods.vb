Imports System.Runtime.CompilerServices
Module ExtensionMethods
    <Extension()>
    Public Function IsNullOrWhiteSpace(ByVal text As String) As Boolean
        Return String.IsNullOrWhiteSpace(text)
    End Function

    <Extension()>
    Public Function IsValid(ByVal textbox As TextBox) As Boolean

        textbox.Text = textbox.Text.Trim()

        If textbox.Text.IsNullOrWhiteSpace() Then
            textbox.BackColor = Color.Tomato
            textbox.Focus()
            Return False
        End If

        Return True
    End Function

    <Extension()>
    Public Function IsValid(ByVal dateTimePicker As DateTimePicker) As Boolean

        If Not dateTimePicker.Checked Then
            'dateTimePicker.CalendarTitleBackColor = Color.Tomato
            dateTimePicker.Focus()
            Return False
        End If

        Return True
    End Function

End Module
