Imports System.Data.SqlClient

Public Class FrmTofTracker
    Inherits Form

    Private mySig As New SigmaDataHandler

    Private lblOrder As New Label
    Private txtOrder As New TextBox
    Private lblSerial As New Label
    Private WithEvents txtSerialNo As New TextBox
    Private lblIdent As New Label
    Private txtAbbIdentNo As New TextBox
    Private WithEvents btnSave As New Button
    Private dgvExisting As New Zuby.ADGV.AdvancedDataGridView

    Public Sub New()
        Me.Text = "TOF Tracker - Order Entry"
        Me.Size = New Size(640, 460)
        Me.StartPosition = FormStartPosition.CenterScreen
        InitUI()
        mySig.OpenConnection()
    End Sub

    Private Sub InitUI()
        lblOrder.Text = "Order"
        lblOrder.Location = New Point(20, 25)
        lblOrder.AutoSize = True

        txtOrder.Location = New Point(140, 22)
        txtOrder.Size = New Size(220, 23)

        lblSerial.Text = "Serial No"
        lblSerial.Location = New Point(20, 65)
        lblSerial.AutoSize = True

        txtSerialNo.Location = New Point(140, 62)
        txtSerialNo.Size = New Size(220, 23)

        lblIdent.Text = "ABB Ident No"
        lblIdent.Location = New Point(20, 105)
        lblIdent.AutoSize = True

        txtAbbIdentNo.Location = New Point(140, 102)
        txtAbbIdentNo.Size = New Size(220, 23)
        txtAbbIdentNo.ReadOnly = True
        txtAbbIdentNo.BackColor = Color.WhiteSmoke

        btnSave.Text = "Save"
        btnSave.Location = New Point(140, 140)
        btnSave.Size = New Size(100, 30)

        dgvExisting.Location = New Point(20, 190)
        dgvExisting.Size = New Size(580, 210)
        dgvExisting.AllowUserToAddRows = False
        dgvExisting.AllowUserToDeleteRows = False
        dgvExisting.ReadOnly = True
        dgvExisting.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvExisting.FilterAndSortEnabled = True
        dgvExisting.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        Me.Controls.Add(lblOrder)
        Me.Controls.Add(txtOrder)
        Me.Controls.Add(lblSerial)
        Me.Controls.Add(txtSerialNo)
        Me.Controls.Add(lblIdent)
        Me.Controls.Add(txtAbbIdentNo)
        Me.Controls.Add(btnSave)
        Me.Controls.Add(dgvExisting)
    End Sub

    'Auto-fetch ABB_IdentNo when Serial No is entered
    Private Sub txtSerialNo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNo.KeyDown
        If e.KeyCode = Keys.Enter Then FetchIdentNo()
    End Sub

    Private Sub FetchIdentNo()
        txtSerialNo.Text = txtSerialNo.Text.Trim()
        If txtSerialNo.Text = "" Then Exit Sub
        txtAbbIdentNo.Text = mySig.GetAbbIdentNoForSerialNb(txtSerialNo.Text)
        If txtAbbIdentNo.Text = "" Then
            MsgBox("ABB Ident No not found for serial number " & txtSerialNo.Text, MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim orderNo As String = txtOrder.Text.Trim()
        Dim serialNo As String = txtSerialNo.Text.Trim()

        If txtAbbIdentNo.Text.Trim() = "" Then FetchIdentNo()
        Dim abbIdentNo As String = txtAbbIdentNo.Text.Trim()

        'Do not allow NULL/empty values for any of the three columns
        If orderNo = "" Then
            MsgBox("Please enter Order.", MsgBoxStyle.Information)
            txtOrder.Focus()
            Exit Sub
        End If
        If serialNo = "" Then
            MsgBox("Please enter Serial No.", MsgBoxStyle.Information)
            txtSerialNo.Focus()
            Exit Sub
        End If
        If abbIdentNo = "" Then
            MsgBox("ABB Ident No could not be fetched for the entered Serial No.", MsgBoxStyle.Information)
            Exit Sub
        End If

        'Check if serial number already exists in TOFTracker
        Dim existing As DataTable = mySig.GetTofTrackerRecord(serialNo)
        If existing.Rows.Count > 0 Then
            MsgBox("Serial number already available for OrderNo and ABB_IdentNo.", MsgBoxStyle.Information)
            dgvExisting.DataSource = existing
            Exit Sub
        End If

        'Insert new record
        Try
            mySig.InsertTofTracker(orderNo, abbIdentNo, serialNo)
            MsgBox("Record saved successfully.", MsgBoxStyle.Information)
            dgvExisting.DataSource = mySig.GetTofTrackerRecord(serialNo)
            txtSerialNo.Clear()
            txtAbbIdentNo.Clear()
            txtSerialNo.Focus()
        Catch ex As Exception
            MsgBox("Error saving record: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub FrmTofTracker_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub
End Class
