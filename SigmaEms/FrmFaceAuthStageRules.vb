Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Face Auth - Stage Rules management (admin screen).
'''
''' Lets an authorised user turn camera face-verification ON or OFF for a
''' Project + Stage combination WITHOUT hand-editing SQL. It manages exactly
''' the rows the stage-out gate already reads:
'''
'''     Tbl_ProgramSpecifics
'''       ProgramName        = 'FrmStageOut'
'''       MethodName         = 'EnableFaceAuth'
'''       SpecificValue      = &lt;project name&gt;
'''       SpecificConditions = &lt;stage name, WITHOUT the op-seq prefix&gt;
'''
''' The gate itself (FrmStageOut.vb ~line 728,
''' getProgramSpecifics("FrmStageOut","EnableFaceAuth", project, stage)) is
''' UNCHANGED - a row present here means face auth is ON, deleting it turns it
''' OFF instantly. Stage names are picked from the routing master
''' (OperationMasterList.OperationName) so they always match what the operator
''' actually has as their booking stage - no typos, no silent mismatches.
'''
''' Code-only form (no designer). Access is gated in FrmSigmaEmsMain
''' (treeSigma_AfterSelect, "NodeFaceAuthStageRules") on Sig_FaceAuthAdmin or
''' Sig_Admin.
''' </summary>
Public Class FrmFaceAuthStageRules
    Inherits Form

    Private ReadOnly mySig As New SigmaDataHandler

    Private lblTitle As Label
    Private lblInfo As Label

    Private cmbProject As ComboBox
    Private cmbStage As ComboBox
    Private btnAdd As Button

    Private dgvRules As DataGridView

    Private btnRemove As Button
    Private btnRefresh As Button

    Private cmbTestProject As ComboBox
    Private cmbTestStage As ComboBox
    Private btnTest As Button
    Private lblTestResult As Label

    Public Sub New()
        InitUI()
        mySig.OpenConnection()
        LoadPickers()
        LoadRules()
    End Sub

    Private Sub InitUI()
        Me.Text = "Face Auth - Stage Rules"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(840, 640)
        Me.MinimumSize = New Size(720, 560)

        lblTitle = New Label() With {
            .Text = "Face Verification - Enable per Project + Stage",
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(16, 14)
        }

        lblInfo = New Label() With {
            .Text = "A rule here means the camera must confirm the logged-in operator before a stage-out is allowed on that Project + Stage." & vbCrLf &
                    "Add a rule to turn face auth ON; remove it to turn it OFF instantly. Stages are the routing names (no op-seq number).",
            .AutoSize = True,
            .ForeColor = Color.DimGray,
            .Location = New Point(16, 44)
        }

        ' ---- Add section ----
        Dim lblProject As New Label() With {.Text = "Project:", .AutoSize = True, .Location = New Point(16, 96)}
        cmbProject = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(90, 92),
            .Size = New Size(330, 24)
        }

        Dim lblStage As New Label() With {.Text = "Stage:", .AutoSize = True, .Location = New Point(16, 130)}
        cmbStage = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(90, 126),
            .Size = New Size(330, 24)
        }

        btnAdd = New Button() With {
            .Text = "Add Rule (turn ON)",
            .Size = New Size(160, 30),
            .Location = New Point(440, 122)
        }
        AddHandler btnAdd.Click, AddressOf btnAdd_Click

        ' ---- Rules grid ----
        dgvRules = New DataGridView() With {
            .Location = New Point(16, 172),
            .Size = New Size(800, 292),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        Dim colProject As New DataGridViewTextBoxColumn() With {.HeaderText = "Project", .Name = "Project", .FillWeight = 55}
        Dim colStage As New DataGridViewTextBoxColumn() With {.HeaderText = "Stage (face auth ON)", .Name = "Stage", .FillWeight = 45}
        dgvRules.Columns.AddRange(New DataGridViewColumn() {colProject, colStage})

        ' ---- Grid action buttons ----
        btnRemove = New Button() With {
            .Text = "Remove Selected (turn OFF)",
            .Size = New Size(210, 30),
            .Location = New Point(16, 474),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }
        AddHandler btnRemove.Click, AddressOf btnRemove_Click

        btnRefresh = New Button() With {
            .Text = "Refresh",
            .Size = New Size(110, 30),
            .Location = New Point(236, 474),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }
        AddHandler btnRefresh.Click, AddressOf btnRefresh_Click

        ' ---- Test section ----
        Dim lblTestHdr As New Label() With {
            .Text = "Test a stage (does the gate require face auth?):",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(16, 520),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }
        cmbTestProject = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(16, 546),
            .Size = New Size(230, 24),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }
        cmbTestStage = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(256, 546),
            .Size = New Size(230, 24),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }
        btnTest = New Button() With {
            .Text = "Test",
            .Size = New Size(90, 26),
            .Location = New Point(496, 545),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }
        AddHandler btnTest.Click, AddressOf btnTest_Click
        lblTestResult = New Label() With {
            .Text = "",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(596, 550),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }

        Me.Controls.AddRange(New Control() {
            lblTitle, lblInfo,
            lblProject, cmbProject, lblStage, cmbStage, btnAdd,
            dgvRules,
            btnRemove, btnRefresh,
            lblTestHdr, cmbTestProject, cmbTestStage, btnTest, lblTestResult
        })
    End Sub

    Private Sub LoadPickers()
        Try
            Dim projects As List(Of String) = mySig.GetDistinctProjectsForFaceAuth()
            Dim stages As List(Of String) = mySig.GetDistinctStageNamesForFaceAuth()

            cmbProject.Items.Clear()
            cmbTestProject.Items.Clear()
            For Each p As String In projects
                cmbProject.Items.Add(p)
                cmbTestProject.Items.Add(p)
            Next

            cmbStage.Items.Clear()
            cmbTestStage.Items.Clear()
            For Each s As String In stages
                cmbStage.Items.Add(s)
                cmbTestStage.Items.Add(s)
            Next
        Catch ex As Exception
            MessageBox.Show("Could not load project/stage lists:" & vbCrLf & ex.Message,
                            "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub LoadRules()
        Try
            dgvRules.Rows.Clear()
            Dim dt As DataTable = mySig.GetFaceAuthStageRules()
            For Each row As DataRow In dt.Rows
                dgvRules.Rows.Add(Convert.ToString(row("Project")), Convert.ToString(row("Stage")))
            Next
        Catch ex As Exception
            MessageBox.Show("Could not load current rules:" & vbCrLf & ex.Message,
                            "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs)
        If cmbProject.SelectedIndex < 0 OrElse cmbStage.SelectedIndex < 0 Then
            MessageBox.Show("Pick both a Project and a Stage first.",
                            "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim proj As String = cmbProject.SelectedItem.ToString()
        Dim stg As String = cmbStage.SelectedItem.ToString()
        Try
            If mySig.AddFaceAuthStageRule(proj, stg) Then
                LoadRules()
                MessageBox.Show("Face auth is now ON for:" & vbCrLf & proj & "  /  " & stg,
                                "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("That rule already exists - face auth is already ON for:" & vbCrLf & proj & "  /  " & stg,
                                "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Could not add the rule:" & vbCrLf & ex.Message,
                            "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs)
        If dgvRules.CurrentRow Is Nothing Then
            MessageBox.Show("Select a rule in the list first.",
                            "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim proj As String = Convert.ToString(dgvRules.CurrentRow.Cells("Project").Value)
        Dim stg As String = Convert.ToString(dgvRules.CurrentRow.Cells("Stage").Value)
        If MessageBox.Show("Turn face auth OFF for:" & vbCrLf & proj & "  /  " & stg & "?" & vbCrLf & vbCrLf &
                           "Stage-out on this stage will no longer require the camera.",
                           "Face Auth - Stage Rules", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
            Return
        End If
        Try
            mySig.RemoveFaceAuthStageRule(proj, stg)
            LoadRules()
        Catch ex As Exception
            MessageBox.Show("Could not remove the rule:" & vbCrLf & ex.Message,
                            "Face Auth - Stage Rules", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
        LoadRules()
    End Sub

    ' Uses the SAME helper the real stage-out gate uses, so the answer here is
    ' exactly what the operator's station would do.
    Private Sub btnTest_Click(sender As Object, e As EventArgs)
        If cmbTestProject.SelectedIndex < 0 OrElse cmbTestStage.SelectedIndex < 0 Then
            lblTestResult.Text = "Pick a project and stage to test"
            lblTestResult.ForeColor = Color.DimGray
            Return
        End If
        Dim proj As String = cmbTestProject.SelectedItem.ToString()
        Dim stg As String = cmbTestStage.SelectedItem.ToString()
        Try
            Dim gated As Boolean = CBool(mySig.getProgramSpecifics("FrmStageOut", "EnableFaceAuth", proj, stg))
            If gated Then
                lblTestResult.Text = "GATED - face auth REQUIRED"
                lblTestResult.ForeColor = Color.DarkGreen
            Else
                lblTestResult.Text = "NOT gated - no face auth"
                lblTestResult.ForeColor = Color.DarkRed
            End If
        Catch ex As Exception
            lblTestResult.Text = "Test failed"
            lblTestResult.ForeColor = Color.DarkRed
        End Try
    End Sub

    Private Sub FrmFaceAuthStageRules_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub
End Class
