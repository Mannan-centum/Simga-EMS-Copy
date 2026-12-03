Imports System.ComponentModel
Imports System.Windows.Controls

Public Class FormQualyphant
    Private rectangleColor As Color = Color.LightGray
    Dim mysig As New SigmaDataHandler

    Private Sub FormQualyphant_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetReports.Projectlistelephant' table. You can move, or remove it, as needed.

        mysig.OpenConnection()

        AddHandler PanelBG.Paint, AddressOf MainPanel_Paint
        TextBoxMonth.Text = Now.ToString("MM")
    End Sub
    Private Sub MainPanel_Paint(sender As Object, e As PaintEventArgs)
        Dim monthdefectdic As New Dictionary(Of Integer, Integer)
        Dim monthpresentdic As New Dictionary(Of Integer, Integer)
        If (TextBoxMonth.Text <> "" And txtempid.Text <> "") Then
            Try
                monthdefectdic = mysig.getElephantMarkers(TextBoxMonth.Text, ComboBoxprj.Text, cmbStage.Text, txtempid.Text)
                monthpresentdic = mysig.getElephantAttendenceMarkers(txtempid.Text, TextBoxMonth.Text)

            Catch ex As Exception
                monthdefectdic.Clear()
                monthpresentdic.Clear()
            End Try


        End If
        txtTotalDefects.Text = ""
        txtTotalDefects.Text = monthdefectdic.Values.Sum
        txtNoOfDaysPresent.Text = ""
        txtNoOfDaysPresent.Text = monthpresentdic.Values.Sum

        Dim g As Graphics = e.Graphics
        Dim rectWidth As Integer = 57
        Dim rectHeight As Integer = 320
        Dim spacing As Integer = 4
        Dim secondset = rectHeight + spacing + spacing
        For i As Integer = 0 To 15
            Dim x As Integer = (rectWidth + spacing) * i + spacing
            Dim y As Integer = spacing
            If monthdefectdic.ContainsKey(i + 1) Then
                g.FillRectangle(New SolidBrush(getcolor(monthdefectdic(i + 1))), New Rectangle(x, y, rectWidth, rectHeight))
            ElseIf monthpresentdic.ContainsKey(i + 1) Then
                g.FillRectangle(New SolidBrush(getcolor(0)), New Rectangle(x, y, rectWidth, rectHeight))
            Else
                g.FillRectangle(New SolidBrush(rectangleColor), New Rectangle(x, y, rectWidth, rectHeight))
            End If

        Next
        For i As Integer = 0 To 15
            Dim x As Integer = (rectWidth + spacing) * i + spacing
            Dim y As Integer = secondset
            If monthdefectdic.ContainsKey(i + 17) Then
                g.FillRectangle(New SolidBrush(getcolor(monthdefectdic(i + 17))), New Rectangle(x, y, rectWidth, rectHeight))
            ElseIf monthpresentdic.ContainsKey(i + 17) Then
                g.FillRectangle(New SolidBrush(getcolor(0)), New Rectangle(x, y, rectWidth, rectHeight))
            Else
                g.FillRectangle(New SolidBrush(rectangleColor), New Rectangle(x, y, rectWidth, rectHeight))
            End If
        Next

    End Sub

    Private Sub yearPicker_ValueChanged(sender As Object, e As EventArgs) Handles MonthPicker.ValueChanged
        TextBoxMonth.Text = MonthPicker.Value.ToString("MM")
    End Sub

    Private Sub cmbStage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStage.SelectedIndexChanged
        cmbStage.SelectionLength = 0
        PanelBG.Invalidate()
    End Sub

    Private Sub btnrefesh_Click(sender As Object, e As EventArgs) Handles btnrefesh.Click
        For Each kvp As KeyValuePair(Of String, String) In mysig.getLeadsList()
            If txtempid.Text.Contains(kvp.Key) Then
                txtSupervisor.Text = kvp.Value
                Exit For
            End If
        Next
        TextBox1.Text = mysig.GetUserNameasstring(txtempid.Text)
        PanelBG.Invalidate()
    End Sub

    Private Sub FormQualyphant_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        mysig.CloseConnection()
    End Sub

    Function getcolor(noOfDefects As Integer) As Color
        Select Case noOfDefects
            Case 0
                Return Panel1.BackColor
            Case 1
                Return Panel2.BackColor
            Case 2
                Return Panel3.BackColor
            Case 3
                Return Panel4.BackColor
            Case 4
                Return Panel5.BackColor
            Case >= 5
                Return Panel6.BackColor

        End Select
    End Function

    Private Sub txtempid_KeyDown(sender As Object, e As KeyEventArgs) Handles txtempid.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.ProjectlistelephantTableAdapter.Fill(Me.DataSetReports.Projectlistelephant, txtempid.Text)
            Me.Tbl_ElephantChartTableAdapter.Fill(Me.DataSetReports.Tbl_ElephantChart, txtempid.Text)
        End If
    End Sub
End Class