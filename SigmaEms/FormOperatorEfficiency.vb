Imports LiveCharts.WinForms
Imports System.Windows.Media
Imports System.Windows.Media.Effects


Public Class FormOperatorEfficiency
    Private WithEvents angularGauge As AngularGauge
    Public currentDate As DateTime
    Public formattedDate As String
    Dim oneSStartTime As DateTime
    Dim twoSStartTime As DateTime
    Dim threeSStartTime As DateTime
    Dim fourSStartTime As DateTime
    Dim fiveSStartTime As DateTime
    Dim oneSEndTime As DateTime
    Dim twoSEndTime As DateTime
    Dim threeSEndTime As DateTime
    Dim fourSEndTime As DateTime
    Dim fiveSEndTime As DateTime
    Dim gSStartTime As DateTime
    Dim gSEndTime As DateTime
    Dim availability As Integer
    Dim sigmadatahandler As New SigmaDataHandler
    Dim baanlivedbhandler As New baanLiveDbHandler
    Dim lead As String = "not found"
    Dim shiftStatTime As DateTime = Date.Now
    Dim leadsandemps As New Dictionary(Of String, String)

    Private Sub FormOperatorEfficiencyForNonSigmaStage_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Me.TblOperatorEfficiencyMasterProductsListTableAdapter.Fill(Me.DataSetOperatorEfficiency.TblOperatorEfficiencyMasterProductsList)
        Me.TblOperatorEfficiencyMasterListTableAdapter.Fill(Me.DataSetOperatorEfficiency.TblOperatorEfficiencyMasterList)
        angularGauge = New AngularGauge With {
            .Name = "angularGauge1",
            .Location = New Point(0, 0),
            .Size = New Size(300, 300),
            .Value = 0,
            .FromValue = 0,
            .ToValue = 100,
            .TickStep = 1,
            .AnimationsSpeed = TimeSpan.FromMilliseconds(700),
            .TicksForeground = Brushes.Black,
            .NeedleFill = Brushes.Red,
            .TicksStrokeThickness = 2,
            .LabelsStep = 5
        }
        angularGauge.LabelsEffect = New DropShadowEffect() With {
             .Color = Colors.Black,
             .Direction = 315,
             .ShadowDepth = 0,
             .BlurRadius = 0
        }
        Panel1.Controls.Add(angularGauge)
        sigmadatahandler.OpenConnection()
        Dim efficiency = sigmadatahandler.getOperatorEfficiencyForTheDay(shiftStatTime)
        sigmadatahandler.CloseConnection()
        sigmadatahandler.OpenConnection()
        leadsandemps = sigmadatahandler.getLeadsList()
        sigmadatahandler.CloseConnection()
        For Each kvp As KeyValuePair(Of String, String) In leadsandemps
            If currentUserName.Contains(kvp.Key) Then
                lead = kvp.Value
                Exit For
            End If
        Next
        updateGuage(efficiency)
    End Sub

    Private Sub updateGuage(value As Integer)
        Dim dispalyColor = Brushes.Black
        If value <= 20 Then
            dispalyColor = Brushes.Red
        ElseIf value <= 60 And value > 20 Then
            dispalyColor = Brushes.Yellow
        ElseIf value <= 90 And value > 60 Then
            dispalyColor = Brushes.Blue
        ElseIf value <= 100 And value > 90 Then
            dispalyColor = Brushes.Green
        End If
        angularGauge.Value = value
        Label6.Text = value & "%"
        angularGauge.NeedleFill = dispalyColor
        angularGauge.Refresh()
    End Sub

    Private Sub SubmitButton_Click(sender As Object, e As EventArgs) Handles SubmitButton.Click
        Dim ctInMinutes As Double = 0
        sigmadatahandler.OpenConnection()
        ctInMinutes = sigmadatahandler.getCTForOfflineStage(ProductCodeComboBox.SelectedValue, OperationNameComboBox.SelectedValue)
        sigmadatahandler.CloseConnection()

        If (Not ctInMinutes = 0) And (Not Quantitybox.Value <= 0) And (ShiftSelectComboBox.SelectedItem IsNot Nothing) Then
            sigmadatahandler.OpenConnection()
            sigmadatahandler.appendOpperatorEfficiencyOfflineEntries(ProductCodeComboBox.SelectedValue.ToString.Substring(0, 3), ProductCodeComboBox.SelectedValue, OperationNameComboBox.SelectedValue, ctInMinutes, Quantitybox.Value, (Quantitybox.Value * ctInMinutes), ShiftSelectComboBox.SelectedItem, lead, shiftStatTime)
            sigmadatahandler.CloseConnection()
            Dim message As String = "Submitted successfully"
            Dim caption As String = "success"
            Dim buttons As MessageBoxButtons = MessageBoxButtons.OK
            Dim icon As MessageBoxIcon = MessageBoxIcon.Information
            MessageBox.Show(message, caption, buttons, icon)
        End If
        calculateEfficiency()
    End Sub
    Private Sub updatetime()
        currentDate = DateTime.Now
        formattedDate = currentDate.ToString("yyyy-MM-dd")
        If ShiftSelectComboBox.SelectedItem.Contains("1") Or ShiftSelectComboBox.SelectedItem.Contains("2") Or ShiftSelectComboBox.SelectedItem.Contains("3") Then
            oneSEndTime = CDate(formattedDate + " 13:59:59")
            oneSStartTime = DateAdd(DateInterval.Hour, -8, oneSEndTime)
            twoSEndTime = CDate(formattedDate + " 21:59:59")
            twoSStartTime = DateAdd(DateInterval.Hour, -8, twoSEndTime)
            threeSEndTime = CDate(formattedDate + " 05:59:59")
            threeSStartTime = DateAdd(DateInterval.Hour, -8, threeSEndTime)
        ElseIf ShiftSelectComboBox.SelectedItem.contains("GS") Then
            gSEndTime = CDate(formattedDate + " 17:59:59")
            gSStartTime = DateAdd(DateInterval.Hour, -9, gSEndTime)
        Else
            fourSEndTime = CDate(formattedDate + " 05:59:59")
            fourSStartTime = DateAdd(DateInterval.Hour, -12, fourSEndTime)
            fiveSEndTime = CDate(formattedDate + " 17:59:59")
            fiveSStartTime = DateAdd(DateInterval.Hour, -12, fiveSEndTime)

        End If
        Dim selectedShift As String = ShiftSelectComboBox.SelectedItem
        Select Case selectedShift
            Case "1S"
                availability = 450
                shiftStatTime = oneSStartTime
            Case "2S"
                availability = 435
                shiftStatTime = twoSStartTime
            Case "3S"
                availability = 435
                shiftStatTime = threeSStartTime
            Case "4S"
                availability = 645
                shiftStatTime = fourSStartTime
            Case "5S"
                availability = 645
                shiftStatTime = fiveSStartTime
            Case "GS"
                availability = 480
                shiftStatTime = gSStartTime
        End Select
    End Sub

    Private Sub ShiftSelectComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ShiftSelectComboBox.SelectedIndexChanged
        updatetime()
        calculateEfficiency()
    End Sub
    Private Sub calculateEfficiency()
        Dim availedtimeOnline As Double
        Dim availedtimeOffline As Double
        Dim availedtime As Double
        Dim selectedShift As String = ShiftSelectComboBox.SelectedItem
        Select Case selectedShift
            Case "1S"
                sigmadatahandler.OpenConnection()
                availedtimeOnline = sigmadatahandler.getOnlineAvailedTime(oneSStartTime, oneSEndTime)
                sigmadatahandler.CloseConnection()
            Case "2S"
                sigmadatahandler.OpenConnection()
                availedtimeOnline = sigmadatahandler.getOnlineAvailedTime(twoSStartTime, twoSEndTime)
                sigmadatahandler.CloseConnection()
            Case "3S"
                sigmadatahandler.OpenConnection()
                availedtimeOnline = sigmadatahandler.getOnlineAvailedTime(threeSStartTime, threeSEndTime)
                sigmadatahandler.CloseConnection()
            Case "4S"
                sigmadatahandler.OpenConnection()
                availedtimeOnline = sigmadatahandler.getOnlineAvailedTime(fourSStartTime, fourSEndTime)
                sigmadatahandler.CloseConnection()
            Case "5S"
                sigmadatahandler.OpenConnection()
                availedtimeOnline = sigmadatahandler.getOnlineAvailedTime(fiveSStartTime, fiveSEndTime)
                sigmadatahandler.CloseConnection()
            Case "GS"
                sigmadatahandler.OpenConnection()
                availedtimeOnline = sigmadatahandler.getOnlineAvailedTime(gSStartTime, gSEndTime)
                sigmadatahandler.CloseConnection()

        End Select
        If (ShiftSelectComboBox.SelectedItem.contains("S")) Then
            sigmadatahandler.OpenConnection()
            availedtimeOffline = sigmadatahandler.getOfflineAvailedTime(shiftStatTime, ShiftSelectComboBox.SelectedItem)
            sigmadatahandler.CloseConnection()

        End If
        availedtime = availedtimeOnline + availedtimeOffline
        If (availedtime / availability) <= 1 Then

            sigmadatahandler.OpenConnection()
            sigmadatahandler.updateEfficiencyFortheday(lead, ShiftSelectComboBox.SelectedItem, Math.Min(((availedtimeOnline / availability) * 100), 100), Math.Min(((availedtimeOffline / availability) * 100), 100), Math.Min(((availedtime / availability) * 100), 100), shiftStatTime)
            sigmadatahandler.CloseConnection()
        Else
            Dim message As String = "Your efficiency is overshooting. Please contact your lead."
            Dim caption As String = "Efficiency Warning"
            Dim buttons As MessageBoxButtons = MessageBoxButtons.OK
            Dim icon As MessageBoxIcon = MessageBoxIcon.Warning
            MessageBox.Show(message, caption, buttons, icon)
        End If
        sigmadatahandler.OpenConnection()
        Dim efficiency = sigmadatahandler.getOperatorEfficiencyForTheDay(shiftStatTime)
        sigmadatahandler.CloseConnection()
        updateGuage(efficiency)

    End Sub

    Private Sub ProductCodeComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ProductCodeComboBox.SelectedIndexChanged
        Me.TblOperatorEfficiencyOfflineStageListTableAdapter.Fill(Me.DataSetOperatorEfficiency1.TblOperatorEfficiencyOfflineStageList, ProductCodeComboBox.SelectedValue)
    End Sub
End Class