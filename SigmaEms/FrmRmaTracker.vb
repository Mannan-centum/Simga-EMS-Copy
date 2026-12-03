Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' RMA Tracker - landing screen for RMA inwarding.
''' Shows a "Create New Inwarding" button and, below it, one button per inwarding record
''' already saved to RMA_TrackerDetails - each labelled with that record's
''' RecivedateCategory. The create button opens FrmRmaInwardingEntry, which captures
''' Receive Date / Project / Qty / ERO No / BOE and writes the row.
''' A "Tracker" button at the right of the same row opens RMATrackerDetails, the separate
''' Thales / Industrial tracker screen that reads the same RMA_TrackerDetails header rows.
''' Code-only form (no designer) - controls built in InitUI().
''' </summary>
Public Class FrmRmaTracker
    Inherits Form

    Private ReadOnly mySig As New SigmaDataHandler

    ''' <summary>Width of the Delete button sitting at the right-hand end of each record row.</summary>
    Private Const DeleteButtonWidth As Integer = 74
    ''' <summary>Gap between the record button and its Delete button.</summary>
    Private Const DeleteButtonGap As Integer = 6

    Private lblTitle As Label
    Private btnCreate As Button
    Private btnTracker As Button
    Private lblCount As Label
    Private pnlRecords As FlowLayoutPanel

    Public Sub New()
        InitUI()
        mySig.OpenConnection()
    End Sub

    Private Sub InitUI()
        Me.Text = "Inwarding Serial Number"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(900, 560)
        Me.MinimumSize = New Size(700, 420)

        lblTitle = New Label() With {
            .Text = "Inwarding Serial Number",
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(16, 14)
        }

        btnCreate = New Button() With {
            .Text = "Create New Inwarding",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Location = New Point(16, 48),
            .Size = New Size(190, 32)
        }
        AddHandler btnCreate.Click, AddressOf btnCreate_Click

        ' Right-aligned with the record panel below it, and anchored so it stays there on resize.
        btnTracker = New Button() With {
            .Text = "Tracker",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Location = New Point(742, 48),
            .Size = New Size(130, 32),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }
        AddHandler btnTracker.Click, AddressOf btnTracker_Click

        lblCount = New Label() With {
            .Text = "",
            .AutoSize = True,
            .ForeColor = Color.DimGray,
            .Location = New Point(220, 57)
        }

        pnlRecords = New FlowLayoutPanel() With {
            .Location = New Point(16, 94),
            .Size = New Size(856, 410),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .AutoScroll = True,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = Color.White,
            .Padding = New Padding(6)
        }
        AddHandler pnlRecords.Resize, AddressOf pnlRecords_Resize

        Me.Controls.AddRange(New Control() {lblTitle, btnCreate, btnTracker, lblCount, pnlRecords})
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        LoadIndex()
    End Sub

    ''' <summary>
    ''' Rebuilds the index: one button per row in RMA_TrackerDetails, newest first, each
    ''' labelled with that record's RecivedateCategory. Called on open and after every save.
    ''' </summary>
    Private Sub LoadIndex()
        Try
            Dim dt As DataTable = mySig.GetRmaTrackerDetails()

            pnlRecords.SuspendLayout()
            ClearRecordButtons()

            For Each row As DataRow In dt.Rows
                pnlRecords.Controls.Add(BuildRecordRow(row))
            Next

            pnlRecords.ResumeLayout()

            If dt.Rows.Count = 0 Then
                lblCount.Text = "No inwarding records yet - click Create New Inwarding to add the first one."
            ElseIf dt.Rows.Count = 1 Then
                lblCount.Text = "1 inwarding record"
            Else
                lblCount.Text = dt.Rows.Count & " inwarding records"
            End If
        Catch ex As Exception
            MsgBox("Could not load the RMA inwarding records: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ''' <summary>
    ''' One row of the index: the record button, plus a Delete button pinned to its right.
    ''' Both carry the record's DataRow, so neither needs to look the record up again.
    ''' Sized rather than docked - the buttons are anchored, so widening the row panel on
    ''' resize moves them without any further layout code.
    ''' </summary>
    Private Function BuildRecordRow(row As DataRow) As Panel
        Dim rowWidth As Integer = RecordButtonWidth()

        Dim pnlRow As New Panel() With {
            .Width = rowWidth,
            .Height = 34,
            .Margin = New Padding(0, 0, 0, 6)
        }

        Dim btnOpen As New Button() With {
            .Text = RecordLabel(row),
            .Tag = row,
            .Location = New Point(0, 0),
            .Size = New Size(rowWidth - DeleteButtonWidth - DeleteButtonGap, 34),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(10, 0, 0, 0),
            .Font = New Font("Segoe UI", 9.0F),
            .UseMnemonic = False
        }
        AddHandler btnOpen.Click, AddressOf RecordButton_Click

        Dim btnDelete As New Button() With {
            .Text = "Delete",
            .Tag = row,
            .Location = New Point(rowWidth - DeleteButtonWidth, 0),
            .Size = New Size(DeleteButtonWidth, 34),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .ForeColor = Color.Firebrick,
            .Font = New Font("Segoe UI", 9.0F),
            .UseMnemonic = False
        }
        AddHandler btnDelete.Click, AddressOf DeleteButton_Click

        pnlRow.Controls.AddRange(New Control() {btnOpen, btnDelete})
        Return pnlRow
    End Function

    ''' <summary>
    ''' Removes and disposes the current record rows, detaching their Click handlers first.
    ''' RemoveHandler for a delegate that was never attached is a no-op, so both handlers can be
    ''' detached from every button without having to work out which one it is.
    ''' </summary>
    Private Sub ClearRecordButtons()
        While pnlRecords.Controls.Count > 0
            Dim c As Control = pnlRecords.Controls(0)
            For Each child As Control In c.Controls
                Dim btn As Button = TryCast(child, Button)
                If btn IsNot Nothing Then
                    RemoveHandler btn.Click, AddressOf RecordButton_Click
                    RemoveHandler btn.Click, AddressOf DeleteButton_Click
                End If
            Next
            pnlRecords.Controls.Remove(c)
            c.Dispose()
        End While
    End Sub

    ''' <summary>
    ''' The button caption for a record: its RecivedateCategory. Rows saved before that
    ''' column was populated fall back to "RMA &lt;id&gt;" so they are still reachable.
    ''' </summary>
    Private Function RecordLabel(row As DataRow) As String
        Dim category As String = ""
        If Not IsDBNull(row("RecivedateCategory")) Then
            category = Convert.ToString(row("RecivedateCategory")).Trim()
        End If
        If category.Length > 0 Then Return category
        Return "RMA " & Convert.ToString(row("RMAID"))
    End Function

    ''' <summary>
    ''' Record rows span the panel, less the vertical scrollbar so a scrolling list
    ''' never clips the caption or pushes Delete out of view.
    ''' </summary>
    Private Function RecordButtonWidth() As Integer
        Dim w As Integer = pnlRecords.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 16
        If w < 200 Then w = 200
        Return w
    End Function

    Private Sub pnlRecords_Resize(sender As Object, e As EventArgs)
        Dim w As Integer = RecordButtonWidth()
        For Each c As Control In pnlRecords.Controls
            c.Width = w
        Next
    End Sub

    ''' <summary>
    ''' Opens the inwarding detail page for the clicked record, then refreshes the index so a
    ''' newly allocated batch id is picked up.
    ''' </summary>
    Private Sub RecordButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing Then Exit Sub
        Dim row As DataRow = TryCast(btn.Tag, DataRow)
        If row Is Nothing Then Exit Sub

        Using frm As New FrmRmaInwardingDetail(mySig, Convert.ToInt32(row("RMAID")))
            frm.ShowDialog(Me)
        End Using
        LoadIndex()
    End Sub

    ''' <summary>
    ''' Deletes the clicked record and every unit filed under it. The confirmation names the
    ''' record, the unit count and the batch id, because none of that is visible from the index -
    ''' a one-line "are you sure?" would be agreed to without knowing what is being destroyed.
    ''' A record that already carries scanned units is confirmed twice: the first prompt is
    ''' about the record, the second about the traceability that goes with it.
    ''' </summary>
    Private Sub DeleteButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing Then Exit Sub
        Dim row As DataRow = TryCast(btn.Tag, DataRow)
        If row Is Nothing Then Exit Sub

        Dim id As Integer = Convert.ToInt32(row("RMAID"))
        Dim label As String = RecordLabel(row)

        Dim unitCount As Integer = 0
        Dim batchId As String = ""
        Try
            unitCount = mySig.GetRmaTrackerItems(id).Rows.Count
            batchId = mySig.GetRmaBatchId(id)
        Catch ex As Exception
            MsgBox("Could not check what is filed under this record: " & ex.Message & vbCrLf & vbCrLf &
                   "Nothing has been deleted.", MsgBoxStyle.Critical)
            Exit Sub
        End Try

        Dim detail As String = "RMA ID    : " & id & vbCrLf &
                               "Record    : " & label & vbCrLf &
                               "Units     : " & unitCount
        If batchId.Length > 0 Then detail = detail & vbCrLf & "Batch ID  : " & batchId

        If MsgBox("Delete this inwarding record?" & vbCrLf & vbCrLf & detail & vbCrLf & vbCrLf &
                  "This cannot be undone.",
                  MsgBoxStyle.OkCancel Or MsgBoxStyle.Exclamation, "Delete Inwarding") <> MsgBoxResult.Ok Then
            Exit Sub
        End If

        If unitCount > 0 Then
            If MsgBox(unitCount & " scanned unit(s) will be deleted with it" &
                      If(batchId.Length > 0, " under batch " & batchId, "") & "." & vbCrLf &
                      "The record of which serial numbers were received will be lost." & vbCrLf & vbCrLf &
                      "Delete anyway?",
                      MsgBoxStyle.OkCancel Or MsgBoxStyle.Critical, "Delete Scanned Units") <> MsgBoxResult.Ok Then
                Exit Sub
            End If
        End If

        Try
            btn.Enabled = False
            Dim itemsDeleted As Integer = mySig.DeleteRmaTrackerDetail(id)
            MsgBox("Inwarding record deleted." & vbCrLf &
                   "Units removed: " & itemsDeleted, MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox("Could not delete the inwarding record: " & ex.Message, MsgBoxStyle.Critical)
        End Try

        ' Rebuilds the list either way - on failure it re-enables the button by recreating it,
        ' and on success it drops the row that is now gone.
        LoadIndex()
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs)
        Using frm As New FrmRmaInwardingEntry(mySig)
            If frm.ShowDialog(Me) = DialogResult.OK Then LoadIndex()
        End Using
    End Sub

    ''' <summary>
    ''' Opens RMA Tracker Details - the Thales / Industrial tracker tables. That form owns its
    ''' own SigmaDataHandler, opened in its constructor and closed in OnFormClosing, so a fresh
    ''' instance is built per click rather than reusing the VB default instance, whose connection
    ''' would already be closed the second time it was shown.
    ''' </summary>
    Private Sub btnTracker_Click(sender As Object, e As EventArgs)
        Using frm As New RMATrackerDetails()
            frm.ShowDialog(Me)
        End Using
    End Sub

End Class

''' <summary>
''' Modal entry dialog for a single RMA inwarding record: Receive Date, Project, Qty and
''' ERO No. Validates the entry and writes one row to RMA_TrackerDetails on Submit.
''' Always constructed with the caller's SigmaDataHandler, so it shares the open connection.
''' </summary>
Friend Class FrmRmaInwardingEntry
    Inherits Form

    Private ReadOnly mySig As SigmaDataHandler

    Private dtpReceiveDate As DateTimePicker
    Private cmbProject As ComboBox
    Private txtEroNo As TextBox
    Private txtBoe As TextBox
    Private btnSubmit As Button
    Private btnCancel As Button

    Public Sub New(handler As SigmaDataHandler)
        mySig = handler
        InitUI()
        LoadProjects()
    End Sub

    ''' <summary>
    ''' Fills the Project picker from the MasterList project master. The combo is a
    ''' DropDownList, so an operator can only pick an existing project - free text is what
    ''' produced the near-duplicate project names already sitting in WorkOrder.Project.
    ''' </summary>
    Private Sub LoadProjects()
        Try
            Dim projects As List(Of String) = mySig.GetProjectList()
            cmbProject.Items.Clear()
            For Each projectName As String In projects
                cmbProject.Items.Add(projectName)
            Next
            cmbProject.SelectedIndex = -1
        Catch ex As Exception
            MsgBox("Could not load the project list: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub InitUI()
        Me.Text = "Create New Inwarding"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ClientSize = New Size(470, 250)

        Dim lblHeading As New Label() With {
            .Text = "New RMA Inwarding",
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(18, 16)
        }

        Dim lblReceiveDate As New Label() With {
            .Text = "Receive Date:", .AutoSize = True, .Location = New Point(18, 62)}
        dtpReceiveDate = New DateTimePicker() With {
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd-MMM-yyyy",
            .Location = New Point(130, 58),
            .Size = New Size(180, 24),
            .Value = Date.Today,
            .MaxDate = Date.Today
        }

        Dim lblProject As New Label() With {
            .Text = "Project:", .AutoSize = True, .Location = New Point(18, 96)}
        cmbProject = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(130, 92),
            .Size = New Size(310, 24),
            .MaxDropDownItems = 15
        }

        Dim lblEroNo As New Label() With {
            .Text = "ERO No:", .AutoSize = True, .Location = New Point(18, 130)}
        txtEroNo = New TextBox() With {
            .Location = New Point(130, 126), .Size = New Size(310, 24), .MaxLength = 100}

        Dim lblBoe As New Label() With {
            .Text = "BOE:", .AutoSize = True, .Location = New Point(18, 164)}
        txtBoe = New TextBox() With {
            .Location = New Point(130, 160), .Size = New Size(310, 24), .MaxLength = 100}

        btnSubmit = New Button() With {
            .Text = "Submit",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Location = New Point(262, 202),
            .Size = New Size(84, 30)
        }
        AddHandler btnSubmit.Click, AddressOf btnSubmit_Click

        btnCancel = New Button() With {
            .Text = "Cancel",
            .Location = New Point(356, 202),
            .Size = New Size(84, 30),
            .DialogResult = DialogResult.Cancel
        }

        Me.AcceptButton = btnSubmit
        Me.CancelButton = btnCancel

        Me.Controls.AddRange(New Control() {lblHeading, lblReceiveDate, dtpReceiveDate,
                                            lblProject, cmbProject,
                                            lblEroNo, txtEroNo, lblBoe, txtBoe,
                                            btnSubmit, btnCancel})
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs)
        Dim eroNo As String = txtEroNo.Text.Trim()
        Dim boe As String = txtBoe.Text.Trim()

        If cmbProject.SelectedIndex < 0 Then
            MsgBox("Please select the Project.", MsgBoxStyle.Exclamation)
            cmbProject.Focus()
            Exit Sub
        End If
        Dim project As String = Convert.ToString(cmbProject.SelectedItem)

        If eroNo.Length = 0 Then
            MsgBox("Please enter the ERO No.", MsgBoxStyle.Exclamation)
            txtEroNo.Focus()
            Exit Sub
        End If

        Try
            btnSubmit.Enabled = False
            Dim newId As Integer = mySig.InsertRmaTrackerDetail(dtpReceiveDate.Value.Date, project,
                                                                eroNo, boe)
            MsgBox("Inwarding saved. RMA ID: " & newId, MsgBoxStyle.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MsgBox("Could not save the inwarding record: " & ex.Message, MsgBoxStyle.Critical)
            btnSubmit.Enabled = True
        End Try
    End Sub

End Class
