Imports System.IO
Imports System.Data
Imports System.Data.SqlClient

Public Class LinkeCleaningSerialNumbers

    Dim SNbdata As New List(Of String)()

    Dim mysig As New SigmaDataHandler

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown

        If e.KeyCode = Keys.Enter Then

            If TextBox1.Text.Length > 0 Then
                Dim serialnumber As String = TextBox1.Text

                If cmbstage.Text = "" Then
                    MessageBox.Show("Please select the Stage name")
                    TextBox1.Text = ""
                    Exit Sub
                End If

                SNbdata = mysig.getSNbdata(TextBox1.Text)


                If SNbdata.Count <= 0 Then
                    MessageBox.Show("Scan Valid Serial Number")
                    txtserialnumber.Text = ""
                    Exit Sub
                End If

                If Not SNbdata(4).Contains(cmbstage.Text) Then
                    MessageBox.Show("Scanned Serial Number is not available " & cmbstage.Text)
                    TextBox1.Text = ""
                    Exit Sub
                End If


                Dim duplicatefound As Boolean = DataGridView1.Rows.Cast(Of DataGridViewRow)().
                                               Any(Function(row) row.Cells(0).Value IsNot Nothing AndAlso row.Cells(0).Value.ToString() = serialnumber)

                If duplicatefound Then
                    MessageBox.Show("You have already Scanned the Serial Number " & TextBox1.Text)
                    TextBox1.Text = ""
                    Exit Sub
                End If

                DataGridView1.Rows.Add(serialnumber, cmbstage.Text)
                TextBox1.Text = ""
            End If
        End If


    End Sub

    Private Sub btnmove_Click(sender As Object, e As EventArgs) Handles btnmove.Click

        Dim groupid As Integer = mysig.GetMaxUniqueGroupID()

        If DataGridView1.Rows.Count() <= 0 Then
            MessageBox.Show("Scan the Serial Numbers")
            txtserialnumber.Text = ""
            Exit Sub
        End If

        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                Dim SerialNumber As String = If(row.Cells("SerialNumber").Value IsNot Nothing, row.Cells("SerialNumber").Value.ToString(), "")
                Dim Stage As String = If(row.Cells("Stage").Value IsNot Nothing, row.Cells("Stage").Value.ToString(), "")


                'If mysig.iscleaningserailnumberavailable(SerialNumber.ToUpper(), Stage.ToUpper()) = 0 Then
                mysig.SaveCleaningSerialNumber(SerialNumber.ToUpper(), Stage, currentUserName, groupid + 1)
                'End If

            End If
        Next

        MessageBox.Show("Data Saved Successfuly")
        DataGridView1.Rows.Clear()

    End Sub

End Class