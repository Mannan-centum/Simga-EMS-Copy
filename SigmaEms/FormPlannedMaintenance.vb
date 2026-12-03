Imports System.IO
Imports System.Data
Imports System.Data.SqlClient


Public Class FormPlannedMaintenance
    Dim mySig As New SigmaDataHandler

    Private Sub FormPlannedMaintenance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPPC.PMMachineSchedule' table. You can move, or remove it, as needed.
        Me.PMMachineScheduleTableAdapter.Fill(Me.DataSetPPC.PMMachineSchedule)
    End Sub


    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMachinename.SelectedIndexChanged
        Me.PMMachineScheduleDetailsTableAdapter.Fill(Me.DataSetPPC.PMMachineScheduleDetails, cmbMachinename.SelectedValue)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If txtremarks.Text = "" Then
            MessageBox.Show("Please Fill the Remarks")
            Exit Sub
        End If

        Dim currentPlannedDate As Object = DataGridView1.CurrentRow.Cells("PlannedDateDataGridViewTextBoxColumn").Value
        Dim plannedDate As DateTime = Convert.ToDateTime(currentPlannedDate)

        Dim machineid = DataGridView1.CurrentRow.Cells("MachineID").Value

        Dim release As Integer = 0

        If chckrelease.Checked Then
            release = 1
        End If

        mySig.ExtendPMPlannedDate(machineid, txtremarks.Text, release)
        Me.PMMachineScheduleDetailsTableAdapter.Fill(Me.DataSetPPC.PMMachineScheduleDetails, cmbMachinename.Text)
    End Sub
End Class