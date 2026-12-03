Public Class FrmStageOutReflowControlLimit
    Public Property workorderID As Long
    Public Property side As String
    Dim mySig As New SigmaDataHandler
    Private Sub TblReflowControlLimitBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblReflowControlLimitBindingNavigatorSaveItem.Click

        If isvalue() = False Then Exit Sub

        saveData()
        checkvalue()
        saveData()
    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.TblReflowControlLimitBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetPPC)
    End Sub

    Private Sub FrmStageOutReflowControlLimit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()
        Try
            Me.TblReflowControlLimitTableAdapter.Fill(Me.DataSetPPC.TblReflowControlLimit, workorderID, side)

            Dim dgv As DataGridView = Me.TblReflowControlLimitDataGridView

            For Each row As DataGridViewRow In dgv.Rows

                If (Not IsDBNull(row.Cells("TAL_IN_Actual").Value)) Or (Not IsDBNull(row.Cells("Peak_IN_Actual").Value)) Then
                    TblReflowControlLimitDataGridView.Columns("TAL_IN_Actual").Visible = False
                    TblReflowControlLimitDataGridView.Columns("Peak_IN_Actual").Visible = False
                    TblReflowControlLimitDataGridView.Columns("TAL_OUT_Actual").Visible = True
                    TblReflowControlLimitDataGridView.Columns("Peak_OUT_Actual").Visible = True
                Else
                    TblReflowControlLimitDataGridView.Columns("TAL_IN_Actual").Visible = True
                    TblReflowControlLimitDataGridView.Columns("Peak_IN_Actual").Visible = True
                    TblReflowControlLimitDataGridView.Columns("TAL_OUT_Actual").Visible = False
                    TblReflowControlLimitDataGridView.Columns("Peak_OUT_Actual").Visible = False
                End If

                If (Not IsDBNull(row.Cells("TAL_OUT_Actual").Value)) Or (Not IsDBNull(row.Cells("Peak_OUT_Actual").Value)) Then
                    'TblReflowControlLimitDataGridView.Columns("TAL_OUT_Actual").Visible = False
                    'TblReflowControlLimitDataGridView.Columns("Peak_OUT_Actual").Visible = False
                    'row.Cells("TAL_OUT_Actual").ReadOnly = True
                    'row.Cells("Peak_OUT_Actual").ReadOnly = True
                End If
            Next
            'checkvalue()

            If FrmStageOut.LabelBatchQty.Text = 0 Then

                'Me.TblReflowControlLimitDataGridView.ReadOnly = True
            End If
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub FrmStageOutReflowControlLimit_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        If isvalue() = False Then e.Cancel = True
        checkvalue()
        mySig.CloseConnection()
    End Sub

    Private Sub TblReflowControlLimitDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles TblReflowControlLimitDataGridView.CellEndEdit

        'checkvalue()
    End Sub

    Private Sub checkvalue()

        Dim dgv As DataGridView = Me.TblReflowControlLimitDataGridView

        For Each row As DataGridViewRow In dgv.Rows

            If TblReflowControlLimitDataGridView.Columns("TAL_OUT_Actual").Visible = True Then

                If Not IsDBNull(row.Cells("TAL_OUT_Actual").Value) And Not IsDBNull(row.Cells("Peak_OUT_Actual").Value) Then

                    If ((row.Cells("TAL_OUT_Actual").Value > row.Cells("TAL_LCL").Value) And (row.Cells("TAL_OUT_Actual").Value < row.Cells("TAL_UCL").Value)) And
                        ((row.Cells("Peak_OUT_Actual").Value > row.Cells("Peak_LCL").Value) And (row.Cells("Peak_OUT_Actual").Value < row.Cells("Peak_UCL").Value)) Then

                        row.Cells("IsBlocked").Value = 0
                    Else
                        row.Cells("IsBlocked").Value = 1
                    End If
                Else
                    FrmStageOut.LabelBatchQty.Text = 0
                    Exit For
                End If
            End If

            If TblReflowControlLimitDataGridView.Columns("TAL_IN_Actual").Visible = True Then
                If Not IsDBNull(row.Cells("TAL_IN_Actual").Value) And Not IsDBNull(row.Cells("Peak_IN_Actual").Value) Then

                    If ((row.Cells("TAL_IN_Actual").Value > row.Cells("TAL_LCL").Value) And (row.Cells("TAL_IN_Actual").Value < row.Cells("TAL_UCL").Value)) And
                        ((row.Cells("Peak_IN_Actual").Value > row.Cells("Peak_LCL").Value) And (row.Cells("Peak_IN_Actual").Value < row.Cells("Peak_UCL").Value)) Then
                        row.Cells("IsBlocked").Value = 0
                    Else
                        row.Cells("IsBlocked").Value = 1
                    End If
                Else
                    FrmStageOut.LabelBatchQty.Text = 0
                    Exit For
                End If
            End If
        Next

    End Sub

    Public Function isvalue() As Boolean

        Dim dgv As DataGridView = Me.TblReflowControlLimitDataGridView

        For Each row As DataGridViewRow In dgv.Rows

            If TblReflowControlLimitDataGridView.Columns("TAL_IN_Actual").Visible = True Then
                If IsDBNull(row.Cells("TAL_IN_Actual").Value) Or IsDBNull(row.Cells("Peak_IN_Actual").Value) Then

                    MsgBox("Please update actual values.")
                    isvalue = False
                    'e.Cancel = True
                    Exit For
                Else
                    isvalue = True
                End If
            End If

            If TblReflowControlLimitDataGridView.Columns("TAL_OUT_Actual").Visible = True Then

                If IsDBNull(row.Cells("TAL_OUT_Actual").Value) Or IsDBNull(row.Cells("Peak_OUT_Actual").Value) Then
                    MsgBox("Please update actual values.")
                    isvalue = False
                    Exit For
                Else
                    isvalue = True
                End If
            End If
        Next

    End Function

End Class