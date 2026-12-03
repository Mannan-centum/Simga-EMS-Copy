Imports System.Data
Imports System.Linq
Imports System.Windows.Forms.DataVisualization.Charting

Public Class FormCookBook
    Dim mySig As New SigmaDataHandler

    Private Sub FormCookBook_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()
    End Sub

    Private Sub txtSerialNb_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSerialNb.KeyDown
        If e.KeyCode = Keys.Enter Then

            Dim cbdatatable As DataTable = mySig.GetCookBookData(txtSerialNb.Text)

            If cbdatatable.Rows.Count > 0 Then

                Dim dr As DataRow = cbdatatable.Rows(0)
                lblDefectCode.Text = "Cook Book For " & dr("DefectCode").ToString()

                cbdatatable.Columns.Remove("DefectCode")

                suggestionsdgv.DataSource = cbdatatable

                FrmViewUnitLocation.WorkOrderDetailsForSerialNbTableAdapter.Fill(FrmViewUnitLocation.DataSetReports.WorkOrderDetailsForSerialNb, txtSerialNb.Text)
                Dim productCode As String = FrmViewUnitLocation.DataSetReports.WorkOrderDetailsForSerialNb.Rows(0)("ProductCode").ToString()
                Dim productDesc As String = FrmViewUnitLocation.DataSetReports.WorkOrderDetailsForSerialNb.Rows(0)("ProductDescription").ToString()

                lblproductcode.Text = productCode
                lbldesc.Text = productDesc

                Panelbarchart.Controls.Clear()
                Panelpyramidchart.Controls.Clear()

                Dim barChart As New Chart()
                barChart.Dock = DockStyle.Fill
                Dim chartArea As New ChartArea()
                barChart.ChartAreas.Add(chartArea)

                Dim series As New Series("Occurrences")
                series.ChartType = SeriesChartType.Column

                Dim colors As Color() = {Color.SteelBlue}
                Dim colorIndex As Integer = 0
                Dim totalOccurrences As Integer = cbdatatable.AsEnumerable().Sum(Function(row) Convert.ToInt32(row("Occurrence")))

                Dim cumulativePercentageData As New List(Of Tuple(Of String, Integer))

                Dim cumulativeTotal As Integer = 0
                For Each row As DataRow In cbdatatable.AsEnumerable().OrderByDescending(Function(r) Convert.ToInt32(r("Occurrence"))).Take(15).ToList()
                    Dim componentPartNumber As String = row("ComponentPartNumber").ToString()
                    Dim occurrences As Integer = Convert.ToInt32(row("Occurrence"))
                    Dim dataPoint As DataPoint = New DataPoint()
                    dataPoint.SetValueXY(componentPartNumber, occurrences)
                    dataPoint.Color = colors(colorIndex Mod colors.Length)
                    series.Points.Add(dataPoint)
                    colorIndex += 1

                    cumulativeTotal += occurrences
                    Dim cumulativePercentage As Integer = (cumulativeTotal / totalOccurrences) * 100
                    cumulativePercentageData.Add(Tuple.Create(componentPartNumber, cumulativePercentage))
                Next

                Dim paretoSeries As New Series("Pareto")
                paretoSeries.ChartType = SeriesChartType.Line
                paretoSeries.YAxisType = AxisType.Secondary
                paretoSeries.Color = Color.Purple
                For Each item In cumulativePercentageData
                    paretoSeries.Points.AddXY(item.Item1, item.Item2)
                Next

                series.IsValueShownAsLabel = True
                series.LabelAngle = 0
                series.LabelForeColor = System.Drawing.Color.Black
                chartArea.AxisX.LabelStyle.Angle = -90
                chartArea.AxisX.Interval = 1
                chartArea.AxisX.LabelStyle.Font = New Drawing.Font("Arial", 8)
                chartArea.AxisX.MajorGrid.Enabled = False
                chartArea.AxisY.MajorGrid.Enabled = False
                chartArea.AxisY.LabelStyle.Format = "0"
                chartArea.AxisY2.Enabled = AxisEnabled.True
                chartArea.AxisY2.Minimum = 0
                chartArea.AxisY2.Maximum = 100
                chartArea.AxisY2.Interval = 10
                chartArea.AxisY2.LabelStyle.Format = "0"
                chartArea.AxisY2.MajorGrid.Enabled = False
                barChart.BackColor = Color.Transparent
                chartArea.BackColor = Color.Transparent
                barChart.Series.Add(series)
                barChart.Series.Add(paretoSeries)
                Panelbarchart.Controls.Add(barChart)
                Dim doughnutChart As New Chart()
                doughnutChart.Dock = DockStyle.Fill
                Dim doughnutChartArea As New ChartArea()
                doughnutChart.ChartAreas.Add(doughnutChartArea)
                Dim doughnutSeries As New Series("RepairActions")
                doughnutSeries.ChartType = SeriesChartType.Doughnut
                Dim repairActionData = cbdatatable.AsEnumerable().
                    GroupBy(Function(row) row("RepairAction").ToString()).
                    Select(Function(group) New With {
                        .RepairAction = group.Key,
                        .TotalOccurrences = group.Sum(Function(row) Convert.ToInt32(row("Occurrence")))
                    }).Take(5).ToList()
                For Each item In repairActionData
                    Dim doughnutPoint As DataPoint = New DataPoint()
                    doughnutPoint.SetValueXY(item.RepairAction, item.TotalOccurrences)
                    doughnutSeries.Points.Add(doughnutPoint)
                Next

                doughnutSeries.IsValueShownAsLabel = True
                doughnutSeries.LabelForeColor = System.Drawing.Color.Black
                doughnutSeries.LabelAngle = 0

                For Each point In doughnutSeries.Points
                    point.Label = point.AxisLabel
                Next

                doughnutChartArea.Area3DStyle.Enable3D = True
                doughnutChartArea.Area3DStyle.Perspective = 10
                doughnutChartArea.Area3DStyle.Rotation = 60

                doughnutChart.BackColor = Color.Transparent
                doughnutChartArea.BackColor = Color.Transparent

                doughnutChart.Series.Add(doughnutSeries)
                Panelpyramidchart.Controls.Add(doughnutChart)

            Else
                MessageBox.Show("No data found for the provided serial number.")
            End If
            debughistorydgv.DataSource = mySig.GetCookBookDataHistory(txtSerialNb.Text)
            btncontinue.Enabled = True
        End If
    End Sub

    Private Sub btncontinue_Click(sender As Object, e As EventArgs) Handles btncontinue.Click
        FrmDebug.Close()
        FrmDebug.txtSerialNb.Text = txtSerialNb.Text
        Me.Hide()
        FrmDebug.ShowDialog()

    End Sub
End Class
