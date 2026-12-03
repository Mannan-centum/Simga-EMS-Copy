Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Text

Public Class TOFTracker

    Dim SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
    Dim mySig As New SigmaDataHandler
    Private Sub TOFTracker_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPlanning.TOFTracker' table. You can move, or remove it, as needed.
        Me.TOFTrackerTableAdapter.Fill(Me.DataSetPlanning.TOFTracker)

    End Sub

    Private Sub TOFTrackerBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TOFTrackerBindingNavigatorSaveItem.Click
        Dim dgv As DataGridView = Me.TOFTrackerDataGridView
        dgv.CurrentRow.Cells("CreatedBy").Value = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
        TOFTrackerBindingSource.EndEdit()
        TOFTrackerTableAdapter.Update(Me.DataSetPlanning.TOFTracker)
    End Sub

    'Private Sub TOFTrackerDataGridView_RowLeave(sender As Object, e As DataGridViewCellEventArgs) Handles TOFTrackerDataGridView.RowLeave
    '    TOFTrackerBindingSource.EndEdit()
    '    TOFTrackerTableAdapter.Update(Me.DataSetPlanning.TOFTracker)
    'End Sub

    Private Sub TOFTrackerDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles TOFTrackerDataGridView.CellEndEdit
        Dim dgv As DataGridView = Me.TOFTrackerDataGridView
        Dim pattern As String = "[^a-zA-Z0-9\s]"
        If dgv.CurrentCell.OwningColumn.Name = "ABB_IdentNo" Then
            If mySig.CountofproductTof(dgv.CurrentRow.Cells("ABB_IdentNo").Value) > 0 Then
                MsgBox("ProductCode already exist in TOF Tracker")
                Exit Sub
            End If
            Dim stageArr() As String = mySig.GetProductDetails(dgv.CurrentRow.Cells("ABB_IdentNo").Value)

            If stageArr(0) = "" Then
                dgv.CurrentRow.Cells("SigmaApproveddate").Value = "YES"
            Else
                dgv.CurrentRow.Cells("SigmaApproveddate").Value = "NO"
            End If

            dgv.CurrentRow.Cells("SigmaAutoeditifclosed").Value = stageArr(1)
        End If
        'rentRow.Cells("CentumSerial").Value)


        ' to increment the serial numbers
        If dgv.CurrentCell.OwningColumn.Name = "Qty" Then
            If dgv.CurrentRow.Cells("SerialNo").Value.ToString.Contains("HE") Then
                Dim serialNumbers As String() = dgv.CurrentRow.Cells("SerialNo").Value.ToString.Split(","c)
                If serialNumbers.Length = Convert.ToInt32(dgv.CurrentRow.Cells("Qty").Value) Then
                    ' Assign the SerialNo values to the CentumSerial column
                    dgv.CurrentRow.Cells("CentumSerial").Value = dgv.CurrentRow.Cells("SerialNo").Value
                Else
                    MessageBox.Show("The quantity does not match the number of serial numbers.")
                    Exit Sub
                End If

            Else

                Dim format As String = mySig.SerialNumberFormatForProduct(dgv.CurrentRow.Cells("ABB_IdentNo").Value)
                Dim startIndex As Integer = format.IndexOf("!")
                Dim endIndex As Integer = format.LastIndexOf("!")

                ' Check if both '!' characters are found
                If startIndex <> -1 AndAlso endIndex <> -1 Then
                    Dim result As String = format.Substring(startIndex + 1, endIndex - startIndex - 1)

                    Dim getMaxSerial = mySig.Maxserial()
                    If getMaxSerial Is Nothing Or getMaxSerial = "" Then
                        Dim getMaxSerial1 = Regex.Replace(format, pattern, "")
                        getMaxSerial = getMaxSerial1.Replace("NN", "00")
                    End If
                    Dim baseSerial As Integer
                    Dim qty As Integer = Convert.ToInt32(dgv.CurrentRow.Cells("Qty").Value)
                    If result = "NN" Then




                        If getMaxSerial IsNot Nothing AndAlso qty > 0 Then
                            Dim lastTwoChars As String = getMaxSerial.Substring(getMaxSerial.Length - 2)

                            ' Variable to hold the base serial number
                            Dim newCentumSerials As New List(Of String)

                            If lastTwoChars IsNot Nothing AndAlso Integer.TryParse(lastTwoChars, baseSerial) Then
                                baseSerial = lastTwoChars
                            Else
                                ' If getMaxSerial is Nothing, start base serial from 0
                                baseSerial = 0
                            End If
                            ' Increment the base serial number by 1 for each quantity
                            For i As Integer = 1 To qty
                                baseSerial = baseSerial
                                baseSerial = baseSerial + 1


                                Dim Splchar = Regex.Replace(format, pattern, "")

                                If baseSerial <= 99 Then
                                    Dim formattedSerial As String = $"{baseSerial:00}"

                                    ' Replace "NN" in the format with the formatted serial number
                                    Dim newsl As String = Regex.Replace(Splchar, "NN", formattedSerial)
                                    If mySig.CheckDuplicateSerialTOF(newsl) > 0 Then
                                        MsgBox("Duplicate Serialnumber Found")
                                        Exit Sub
                                    End If


                                    ' Add the incremented serial number to the list
                                    newCentumSerials.Add(newsl)
                                    ' lastTwoChars = (baseSerial + 1).ToString("00")
                                Else
                                    ' Handle the case where the maximum value is exceeded
                                    MessageBox.Show("The maximum serial number value has been reached.")
                                    Exit Sub
                                End If
                            Next

                            ' Combine the new serial numbers with commas
                            Dim newCentumSerial As String = String.Join(",", newCentumSerials)

                            ' Set the new CentumSerial
                            dgv.CurrentRow.Cells("CentumSerial").Value = newCentumSerial
                            getprodstatus()
                        Else
                            MessageBox.Show("Failed to parse the base serial number.")
                            Exit Sub
                        End If





                    ElseIf result = "NNN" Then

                        If getMaxSerial IsNot Nothing AndAlso qty > 0 Then
                            Dim last3Chars As String = getMaxSerial.Substring(getMaxSerial.Length - 3)

                            ' Variable to hold the base serial number
                            Dim newCentumSerials As New List(Of String)

                            If last3Chars IsNot Nothing AndAlso Integer.TryParse(last3Chars, baseSerial) Then
                                baseSerial = last3Chars
                            Else
                                ' If getMaxSerial is Nothing, start base serial from 0
                                baseSerial = 0
                            End If
                            ' Increment the base serial number by 1 for each quantity
                            For i As Integer = 1 To qty
                                baseSerial = baseSerial
                                baseSerial = baseSerial + 1


                                Dim Splchar = Regex.Replace(format, pattern, "")

                                If baseSerial <= 999 Then
                                    Dim formattedSerial As String = $"{baseSerial:000}"

                                    ' Replace "NN" in the format with the formatted serial number
                                    Dim newsl As String = Regex.Replace(Splchar, "NNN", formattedSerial)
                                    If mySig.CheckDuplicateSerialTOF(newsl) > 0 Then
                                        MsgBox("Duplicate Serialnumber Found")
                                        Exit Sub
                                    End If


                                    ' Add the incremented serial number to the list
                                    newCentumSerials.Add(newsl)
                                    ' lastTwoChars = (baseSerial + 1).ToString("00")
                                Else
                                    ' Handle the case where the maximum value is exceeded
                                    MessageBox.Show("The maximum serial number value has been reached.")
                                    Exit Sub
                                End If
                            Next

                            ' Combine the new serial numbers with commas
                            Dim newCentumSerial As String = String.Join(",", newCentumSerials)

                            ' Set the new CentumSerial
                            dgv.CurrentRow.Cells("CentumSerial").Value = newCentumSerial
                            getprodstatus()
                        Else
                            MessageBox.Show("Failed to parse the base serial number.")
                            Exit Sub
                        End If

                    ElseIf result = "NNNN" Then


                        If getMaxSerial IsNot Nothing AndAlso qty > 0 Then
                            Dim last4Chars As String = getMaxSerial.Substring(getMaxSerial.Length - 4)

                            ' Variable to hold the base serial number
                            Dim newCentumSerials As New List(Of String)

                            If last4Chars IsNot Nothing AndAlso Integer.TryParse(last4Chars, baseSerial) Then
                                baseSerial = last4Chars
                            Else
                                ' If getMaxSerial is Nothing, start base serial from 0
                                baseSerial = 0
                            End If
                            ' Increment the base serial number by 1 for each quantity
                            For i As Integer = 1 To qty
                                baseSerial = baseSerial
                                baseSerial = baseSerial + 1


                                Dim Splchar = Regex.Replace(format, pattern, "")

                                If baseSerial <= 9999 Then
                                    Dim formattedSerial As String = $"{baseSerial:0000}"

                                    ' Replace "NN" in the format with the formatted serial number
                                    Dim newsl As String = Regex.Replace(Splchar, "NNNN", formattedSerial)
                                    If mySig.CheckDuplicateSerialTOF(newsl) > 0 Then
                                        MsgBox("Duplicate Serialnumber Found")
                                        Exit Sub
                                    End If


                                    ' Add the incremented serial number to the list
                                    newCentumSerials.Add(newsl)
                                    ' lastTwoChars = (baseSerial + 1).ToString("00")
                                Else
                                    ' Handle the case where the maximum value is exceeded
                                    MessageBox.Show("The maximum serial number value has been reached.")
                                    Exit Sub
                                End If
                            Next

                            ' Combine the new serial numbers with commas
                            Dim newCentumSerial As String = String.Join(",", newCentumSerials)

                            ' Set the new CentumSerial
                            dgv.CurrentRow.Cells("CentumSerial").Value = newCentumSerial
                            getprodstatus()
                        Else
                            MessageBox.Show("Failed to parse the base serial number.")
                            Exit Sub
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub TOFTrackerDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles TOFTrackerDataGridView.CellContentClick
        Dim dgv As DataGridView = Me.TOFTrackerDataGridView
        If dgv.CurrentCell.OwningColumn.Name = "Refresh" Then
            Dim stageArr() As String = mySig.GetProductDetails(dgv.CurrentRow.Cells("ABB_IdentNo").Value)
            dgv.CurrentRow.Cells("SigmaApproveddate").Value = stageArr(0)
            dgv.CurrentRow.Cells("SigmaAutoeditifclosed").Value = stageArr(1)
            getprodstatus()
            If dgv.CurrentRow.Cells("ABBDeviceType").Value.ToString.Contains("SET OF MAT") Then
                GetSerialNumberForSetOfMATTOF(Trim(dgv.CurrentRow.Cells("ABB_IdentNo").Value))
            End If
            Dim centumSerial As String = dgv.CurrentRow.Cells("CentumSerial").Value.ToString()
            ' Split the CentumSerial value by comma
            Dim serialNumbers As String() = centumSerial.Split(","c)
            Dim lastslNo = serialNumbers.Last()
            If dgv.CurrentRow.Cells("Productionstatus").Value.ToString.StartsWith("Closed") Then
                mySig.UpdateApporvaLforProduct(dgv.CurrentRow.Cells("ABB_IdentNo").Value)
                dgv.CurrentRow.Cells("ProductionClosedDate").Value = mySig.GetProductclosedDate(lastslNo)
            End If
            TOFTrackerBindingSource.EndEdit()
            TOFTrackerTableAdapter.Update(Me.DataSetPlanning.TOFTracker)
            MsgBox("Data Refreshed Successfully!!")
        End If
    End Sub
    Public Function getprodstatus()
        Dim dgv As DataGridView = Me.TOFTrackerDataGridView
        ' Get the CentumSerial value
        Dim centumSerial As String = dgv.CurrentRow.Cells("CentumSerial").Value.ToString()

        ' Split the CentumSerial value by comma
        Dim serialNumbers As String() = centumSerial.Split(","c)

        ' Variable to hold the production statuses
        Dim productionStatuses As New List(Of String)()

        ' Iterate over each serial number
        For Each serialNumber As String In serialNumbers
            ' Retrieve the production status for the current serial number
            Dim productionStatus As String = mySig.getWipStageForASerialNb(serialNumber.Trim())
            ' Add the production status to the list
            productionStatuses.Add(productionStatus)
        Next

        ' Combine the production statuses with commas
        Dim combinedProductionStatus As String = String.Join(",", productionStatuses)

        ' Set the combined production status to the Productionstatus cell
        dgv.CurrentRow.Cells("Productionstatus").Value = combinedProductionStatus

    End Function
    Public Function GetSerialNumberForSetOfMATTOF(ByVal Productcode As String) As DataTable
        Dim dgv As DataGridView = Me.TOFTrackerDataGridView
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "Select Distinct Serialnumber from Workorder " &
                               "inner join WorkOrderSerialNos on Workorder.WorkOrderID=WorkOrderSerialNos.WorkOrderID " &
                               "where ProductCode= @ProductCode"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@ProductCode", Productcode)

        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)

        ' Create a StringBuilder to efficiently concatenate strings
        Dim sb As New StringBuilder()

        ' Iterate over each serial number in the query result
        For Each row As DataRow In dt.Rows
            ' Append the serial number to the StringBuilder, followed by a comma
            sb.Append(row("Serialnumber").ToString()).Append(",")
        Next

        ' Remove the trailing comma, if there are any serial numbers
        If sb.Length > 0 Then
            sb.Length -= 1 ' Remove the last comma
        End If

        ' Set the concatenated serial numbers to the CentumSerial cell in the current row of your DataGridView
        dgv.CurrentRow.Cells("CentumSerial").Value = sb.ToString()

        Return dt
    End Function
    Private Sub TOFTrackerDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TOFTrackerDataGridView.DataError

        Dim rowcount = Me.TOFTrackerDataGridView.Rows.Count
        Try

            Me.TOFTrackerDataGridView.Rows(rowcount - 1).Cells(0).Value = System.Guid.NewGuid
        Catch ex As Exception

        End Try
    End Sub

End Class