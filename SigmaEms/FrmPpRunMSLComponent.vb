Public Class FrmPpRunMSLComponent
    Public Property PartNb As String
    Public Property Shelflife As String
    Public Property TreaceabilityNb As String
    Public Property WorkOrder As String
    Public Property MSLDuration As String
    Public Property MSLQtyPerBoard As Integer
    Public Property WorkOrderQty As Integer
    Public Property SetNum As Integer

    Private Sub PP_Run_MSL_TrackingBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles PP_Run_MSL_TrackingBindingNavigatorSaveItem.Click
        save()
    End Sub

    Private Sub FillToolStripButton_Click(sender As Object, e As EventArgs)
        Try
            Me.PP_Run_MSL_TrackingTableAdapter1.Fill(Me.DataSetPp.PP_Run_MSL_Tracking, PartNb, TreaceabilityNb, SetNum)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub FrmPpRunMSLComponent_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.PP_Run_MSL_TrackingTableAdapter1.Fill(Me.DataSetPp1.PP_Run_MSL_Tracking, PartNb, TreaceabilityNb, SetNum)

        Me.PP_Run_MSL_TrackingBindingSource1.AddNew()
        PP_Run_MSL_TrackingDataGridView.CurrentRow.Cells("TraceabilityNbw").Value = TreaceabilityNb
        PP_Run_MSL_TrackingDataGridView.CurrentRow.Cells("PartNbw").Value = PartNb
        PP_Run_MSL_TrackingDataGridView.CurrentRow.Cells("ShelfLifew").Value = Shelflife
        PP_Run_MSL_TrackingDataGridView.CurrentRow.Cells("WorkOrderNumberw").Value = WorkOrder
        PP_Run_MSL_TrackingDataGridView.CurrentRow.Cells("TotalHoursw").Value = MSLDuration
        PP_Run_MSL_TrackingDataGridView.CurrentRow.Cells("QtyPerBoard").Value = MSLQtyPerBoard
        PP_Run_MSL_TrackingDataGridView.CurrentRow.Cells("SetNo").Value = SetNum
    End Sub

    Private Sub txtScanStr_KeyDown(sender As Object, e As KeyEventArgs) Handles txtScanStr.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim dmStrArr() As String
        Dim ScannedStr = txtScanStr.Text
        dmStrArr = Split(ScannedStr, "!", , vbTextCompare)
            Dim dgv As DataGridView = Me.PP_Run_MSL_TrackingDataGridView

            Dim scannedPartNb As String = dmStrArr(0)
            '   0               1                   2           3                   4                   5                 6
            'PartNUmber ! SupplierLotNumber ! BaanLotNumber ! GrnNumber ! ManufacturerDateCode ! ManfacturerPartNumber ! Qty
            If UBound(dmStrArr) = 6 Or UBound(dmStrArr) = 10 Then
                For Each row As DataGridViewRow In dgv.Rows
                    If (UCase(row.Cells("PartNbw").Value) = scannedPartNb) Then
                        row.Cells("GRNNumber").Value = dmStrArr(3)
                        row.Cells("LOTCode").Value = dmStrArr(2)
                        row.Cells("MPNw").Value = dmStrArr(5)

                        dgv.CurrentCell = dgv("LoadedQty", dgv.CurrentRow.Index)
                        save()
                    End If
                Next
            End If
            If (dgv.CurrentCell.OwningColumn.Name = "LoadedQty") And (IsNumeric(ScannedStr)) Then
                Dim verifiedby = String.Empty
                If Not Object.Equals(dgv.CurrentRow.Cells("GRNNumber").Value, DBNull.Value) Then
                    verifiedby = Convert.ToString(dgv.CurrentRow.Cells("GRNNumber").Value)
                End If
                If Not verifiedby.IsNullOrWhiteSpace() Then
                    dgv.CurrentRow.Cells("LoadedQty").Value = CInt(ScannedStr)
                    dgv.CurrentRow.Cells("OpenOperator").Value = currentUserName
                    dgv.CurrentRow.Cells("OpenDateTime").Value = Now

                    Dim RequiredQty = WorkOrderQty * MSLQtyPerBoard
                    Dim LoadQty = dgv.CurrentRow.Cells("LoadedQty").Value
                    Dim Total = LoadQty - RequiredQty

                    If Total = 0 Then
                        Dim AddHours As DateTime = Now.AddHours(5)
                        dgv.CurrentRow.Cells("ClosedDateTime").Value = AddHours
                        dgv.CurrentRow.Cells("OpenOperator").Value = currentUserName
                    ElseIf Total < 0 Then
                        Dim AddHours As DateTime = Now.AddHours(5)
                        dgv.CurrentRow.Cells("ClosedDateTime").Value = AddHours
                        dgv.CurrentRow.Cells("ClosedOperator").Value = currentUserName
                    End If

                End If
            End If
            txtScanStr.Text = ""
        End If
    End Sub
    Private Sub save()
        Me.Validate()
        Me.PP_Run_MSL_TrackingBindingSource1.EndEdit()
        'Me.TableAdapterManager1.UpdateAll(Me.DataSetPp1)
        Me.PP_Run_MSL_TrackingTableAdapter1.Update(Me.DataSetPp1.PP_Run_MSL_Tracking)
    End Sub
End Class