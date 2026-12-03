Public Class FormUpdateECNNumber


    Private _workordernumber As String

    Public Sub New(workrodernumber As String)
        ' This call is required by the designer.
        InitializeComponent()
        _workordernumber = workrodernumber

    End Sub


    Private Sub FormUpdateECNNumber_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetReports.WorkOrderList' table. You can move, or remove it, as needed.
        Me.WorkOrderListTableAdapter.Fill(Me.DataSetReports.WorkOrderList)

        Dim bs As BindingSource = Me.WorkOrderListBindingSource
        Dim filterText As String = "WorkorderNumber LIKE '%" + _workordernumber + "%'"
        bs.Filter = filterText

        Me.WorkOrderListTableAdapter.Fill(Me.DataSetReports.WorkOrderList)
        'bs.ResetBindings(False)



    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs)

        Dim updatedBy = System.Environment.UserName & "(" & DateTime.Now & ")"

        Try
            Me.Validate()
            Me.WorkOrderListBindingSource.EndEdit()
            Me.WorkOrderListTableAdapter.UpdateECNNumber(txtecnnumber.Text, updatedBy, txtworkordernumber.Text)
            MessageBox.Show("Updated SuccessFully", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub FillByToolStripButton_Click(sender As Object, e As EventArgs)
        Try
            Me.WorkOrderListTableAdapter.FillBy(Me.DataSetReports.WorkOrderList)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub
End Class