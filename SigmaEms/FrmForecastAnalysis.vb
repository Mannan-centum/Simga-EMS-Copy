Public Class FrmForecastAnalysis

    Dim mySig As New SigmaDataHandler

    Private Sub FrmForecastAnalysis_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ForecastPeriodTableAdapter.Fill(Me.DataSetDespatch.ForecastPeriod)
        Me.ForecastCustNameListTableAdapter.Fill(Me.DataSetDespatch.ForecastCustNameList)
        cmbCustomer.SelectedIndex = -1
        mySig.OpenConnection()

        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = "dd-MMM-yyyy"

    End Sub

    Private Sub FrmForecastAnalysis_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        mySig.CloseConnection()
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        OpenFileDialog1.Filter = "Excel File|*.xlsx"
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            txtExcelFile.Text = OpenFileDialog1.FileName
        End If
    End Sub

    Private Sub ForecastPeriodDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ForecastPeriodDataGridView.CellEnter
        Me.ForecastQtyTableAdapter.Fill(Me.DataSetDespatch.ForecastQty, CInt(ForecastPeriodDataGridView.CurrentRow.Cells("ForecastID").Value))
    End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        If cmbCustomer.SelectedIndex = -1 Then
            MsgBox("Select customer", vbInformation)
            Exit Sub
        End If

        If txtExcelFile.TextLength = 0 Then
            MsgBox("Select the forecast quantity excel file", vbInformation)
            Exit Sub
        End If

        btnBrowse.Enabled = False
        btnImport.Enabled = False
        Me.Cursor = Cursors.WaitCursor

        Me.DataSetDespatch.ForecastPeriod.Clear()
        Dim forecastId As Long = mySig.appendForecastPeriod(cmbCustomer.Text, CDate(DateTimePicker1.Value))
        Me.ForecastPeriodTableAdapter.Fill(Me.DataSetDespatch.ForecastPeriod)

        statusLabel.Text = "Importing from excel. Please wait . . ."
        Application.DoEvents()

        Dim sheetName As String = "Sheet1"
        Dim xlApp As New Microsoft.Office.Interop.Excel.Application
        Dim xlWorkBook As Microsoft.Office.Interop.Excel.Workbook = xlApp.Workbooks.Open(txtExcelFile.Text)
        Dim xlWorkSheet As Microsoft.Office.Interop.Excel.Worksheet = xlWorkBook.Sheets(sheetName)

        Dim rng As Microsoft.Office.Interop.Excel.Range = xlWorkSheet.UsedRange
        Dim nbRows As Integer = rng.Rows.Count

        Dim headerList As New List(Of String)
        For cCnt = 1 To rng.Columns.Count
            headerList.Add(CType(rng.Cells(1, cCnt), Microsoft.Office.Interop.Excel.Range).Value)
        Next

        Dim valList As New List(Of String)
        For rCnt = 2 To rng.Rows.Count
            valList.Clear()
            For cCnt = 1 To rng.Columns.Count
                valList.Add(CType(rng.Cells(rCnt, cCnt), Microsoft.Office.Interop.Excel.Range).Value)
            Next
            For i = 2 To valList.Count - 1
                Dim qty As Long = 0
                If valList(i) = Nothing Then
                    qty = 0
                Else
                    qty = valList(i)
                End If
                mySig.appendForecastQty(forecastId, valList(0), valList(1), headerList(i), qty)
            Next
        Next

        Me.ForecastQtyTableAdapter.Fill(Me.DataSetDespatch.ForecastQty, forecastId)
        xlWorkBook.Close()

        btnBrowse.Enabled = True
        btnImport.Enabled = True
        Me.Cursor = Cursors.Default
        statusLabel.Text = "Import completed"
        Application.DoEvents()

    End Sub

End Class