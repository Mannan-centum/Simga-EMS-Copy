Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Inito laser-etch planning (Quality / Line-lead). For a selected Inito FG product, lists its
''' work orders and lets the operator release exactly ONE work order for laser etching.
''' The selection is saved to InitoLaserEtchWoSelection; InitoLaserEtching then loads serials
''' only from the released work order (see getSerialnumbersForInitoLaser).
''' Code-only form (no designer) - controls built in InitUI(). Gated on Sig_LaserEtchPlanner.
''' </summary>
Public Class FrmInitoLaserEtchPlanning
    Inherits Form

    Private ReadOnly mySig As New SigmaDataHandler

    Private cmbProduct As ComboBox
    Private dgvWos As DataGridView
    Private btnSave As Button
    Private lblTitle As Label
    Private lblCurrent As Label

    ' Same product list as InitoLaserEtching (CODE | DESCRIPTION).
    Private ReadOnly ProductItems As String() = {
        "IN1NG000-001 | IWR DEVICE BOX ASSEMBLY",
        "IN1NG000-021_D | IWR BOX BUILD",
        "IN1NG000-020_A | KIT BOX - IWR (DUAL E3G-PDG)",
        "IN1NG000-031_A | KIT BOX - IWR (DUAL BETA LH)",
        "IN1NG000-037_A | IWR RETAIL KIT (DUAL E3G-PDG)",
        "IN1NG000-038_A | IWR RETAIL KIT (DUAL BETA-LH)"
    }

    Public Sub New()
        InitUI()
        mySig.OpenConnection()
    End Sub

    Private Sub InitUI()
        Me.Text = "Inito Laser Etch - Work Order Release"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(720, 520)
        Me.MinimumSize = New Size(620, 420)

        lblTitle = New Label() With {
            .Text = "Release a Work Order for Laser Etching",
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(16, 14)
        }

        Dim lblProd As New Label() With {
            .Text = "Product:",
            .AutoSize = True,
            .Location = New Point(16, 56)
        }

        cmbProduct = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(90, 52),
            .Size = New Size(320, 24)
        }
        cmbProduct.Items.AddRange(ProductItems)
        AddHandler cmbProduct.SelectedIndexChanged, AddressOf cmbProduct_SelectedIndexChanged

        lblCurrent = New Label() With {
            .Text = "",
            .AutoSize = True,
            .ForeColor = Color.DarkGreen,
            .Location = New Point(430, 56)
        }

        dgvWos = New DataGridView() With {
            .Location = New Point(16, 90),
            .Size = New Size(676, 350),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }

        Dim colEtch As New DataGridViewCheckBoxColumn() With {.HeaderText = "Release", .Name = "Etch", .FillWeight = 60}
        Dim colWo As New DataGridViewTextBoxColumn() With {.HeaderText = "Work Order", .Name = "WorkOrderNumber", .ReadOnly = True, .FillWeight = 120}
        Dim colDate As New DataGridViewTextBoxColumn() With {.HeaderText = "WO Date", .Name = "WorkOrderDate", .ReadOnly = True, .FillWeight = 90}
        Dim colQty As New DataGridViewTextBoxColumn() With {.HeaderText = "WO Qty", .Name = "WorkOrderQty", .ReadOnly = True, .FillWeight = 70}
        Dim colPend As New DataGridViewTextBoxColumn() With {.HeaderText = "Pending For Etch", .Name = "PendingForEtch", .ReadOnly = True, .FillWeight = 90}
        Dim colLot As New DataGridViewTextBoxColumn() With {.HeaderText = "Lot", .Name = "Lot", .ReadOnly = True, .FillWeight = 50}
        dgvWos.Columns.AddRange(New DataGridViewColumn() {colEtch, colWo, colDate, colQty, colPend, colLot})
        AddHandler dgvWos.CurrentCellDirtyStateChanged, AddressOf dgvWos_CurrentCellDirtyStateChanged
        AddHandler dgvWos.CellValueChanged, AddressOf dgvWos_CellValueChanged

        btnSave = New Button() With {
            .Text = "Save Release",
            .Size = New Size(140, 32),
            .Location = New Point(552, 448),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        }
        AddHandler btnSave.Click, AddressOf btnSave_Click

        Me.Controls.AddRange(New Control() {lblTitle, lblProd, cmbProduct, lblCurrent, dgvWos, btnSave})
    End Sub

    Private Function SelectedProductCode() As String
        If cmbProduct.SelectedIndex < 0 Then Return ""
        Return cmbProduct.SelectedItem.ToString().Split("|"c)(0).Trim()
    End Function

    ' Shows the single globally-active etch WO (product + WO + Lot), regardless of selected product.
    Private activeWo As String = ""
    Private Sub RefreshActiveBanner()
        activeWo = ""
        Dim dt As DataTable = mySig.GetActiveInitoLaserEtchWo()
        If dt.Rows.Count = 0 Then
            lblCurrent.Text = "No WO enabled for etching"
            Return
        End If
        activeWo = Convert.ToString(dt.Rows(0)("WorkOrderNumber"))
        Dim prod As String = Convert.ToString(dt.Rows(0)("ProductCode"))
        Dim lot As String = If(IsDBNull(dt.Rows(0)("Lot")), "", Convert.ToString(dt.Rows(0)("Lot")))
        lblCurrent.Text = "Enabled: " & prod & "  WO " & activeWo & If(lot = "", "", "  Lot " & lot)
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim productCode As String = SelectedProductCode()
        If productCode = "" Then Return

        dgvWos.Rows.Clear()
        RefreshActiveBanner()

        Dim dt As DataTable = mySig.GetWorkOrdersForInitoProduct(productCode)
        For Each row As DataRow In dt.Rows
            Dim woNb As String = Convert.ToString(row("WorkOrderNumber"))
            Dim woDate As String = ""
            If Not IsDBNull(row("WorkOrderDate")) Then woDate = Convert.ToDateTime(row("WorkOrderDate")).ToString("dd-MMM-yyyy")
            Dim lot As String = If(IsDBNull(row("Lot")), "", Convert.ToString(row("Lot")))
            dgvWos.Rows.Add(woNb.Equals(activeWo, StringComparison.OrdinalIgnoreCase),
                            woNb, woDate, Convert.ToString(row("WorkOrderQty")), Convert.ToString(row("PendingForEtch")), lot)
        Next
    End Sub

    ' Commit the checkbox edit immediately so CellValueChanged fires.
    Private Sub dgvWos_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If dgvWos.IsCurrentCellDirty AndAlso TypeOf dgvWos.CurrentCell Is DataGridViewCheckBoxCell Then
            dgvWos.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    ' Enforce single selection: checking one row unchecks the others.
    Private suppressCheckEvent As Boolean = False
    Private Sub dgvWos_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If suppressCheckEvent Then Return
        If e.RowIndex < 0 OrElse dgvWos.Columns(e.ColumnIndex).Name <> "Etch" Then Return
        If Not Convert.ToBoolean(dgvWos.Rows(e.RowIndex).Cells("Etch").Value) Then Return

        suppressCheckEvent = True
        For Each r As DataGridViewRow In dgvWos.Rows
            If r.Index <> e.RowIndex Then r.Cells("Etch").Value = False
        Next
        suppressCheckEvent = False
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        Dim productCode As String = SelectedProductCode()
        If productCode = "" Then
            MessageBox.Show("Select a product first.", "Laser Etch Planning", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim chosenWo As String = ""
        Dim chosenLot As String = ""
        For Each r As DataGridViewRow In dgvWos.Rows
            If Convert.ToBoolean(r.Cells("Etch").Value) Then
                chosenWo = Convert.ToString(r.Cells("WorkOrderNumber").Value)
                chosenLot = Convert.ToString(r.Cells("Lot").Value)
                Exit For
            End If
        Next

        If chosenWo = "" Then
            MessageBox.Show("Check exactly one work order to enable for laser etching.", "Laser Etch Planning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return
        End If

        ' Only one (product, WO) is ever enabled across the whole system - this replaces any prior one.
        mySig.SaveInitoLaserEtchWo(productCode, chosenWo, currentUserName)
        RefreshActiveBanner()
        MessageBox.Show("Work order " & chosenWo & If(chosenLot = "", "", " (Lot " & chosenLot & ")") &
                        " is now the ONLY work order enabled for laser etching (" & productCode & ")." & vbCrLf &
                        "Any previously enabled work order has been disabled.",
                        "Laser Etch Planning", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub FrmInitoLaserEtchPlanning_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub
End Class
