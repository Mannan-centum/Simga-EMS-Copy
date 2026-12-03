
Imports System.Drawing.Printing
Imports BarcodeLib.Barcode
Imports System.Data
Imports System.Data.SqlClient
Public Class FormLabelPrintT08
    Dim SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
    Private Sub FormLabelPrintT08_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click
        Dim textToEncode As String = TxtSerialnumber.Text
        Dim serialNo As String = TxtSerialnumber.Text
        Dim dataMatrix As DataMatrix = New DataMatrix()
        dataMatrix.Data = textToEncode
        dataMatrix.ImageWidth = 0.1
        dataMatrix.ImageHeight = 0.1
        'from here to...
        Dim barcodeImage As System.Drawing.Image = dataMatrix.drawBarcode()
        barcodeImage = New Bitmap(barcodeImage, 17, 16.5)
        PictureBox1.Image = barcodeImage
        Dim printallow As DataTable = IsprintAllowed(serialNo)
        If printallow.Rows.Count > 0 Then
            addMessage("The " + serialNo + " is already printed")
            ' MsgBox()
            Exit Sub
        Else
            If getWorkorderidForSerialNo(serialNo) <> Nothing Then
                Dim printDocument As New PrintDocument()
                AddHandler printDocument.PrintPage,
                Sub(printSender As Object, printEvent As PrintPageEventArgs)

                    printEvent.Graphics.DrawImage(barcodeImage, 4, 2) 'adjust font and font size here
                    printEvent.Graphics.DrawString(serialNo.Substring(serialNo.Length - 6), New Font("Arial", 4, FontStyle.Bold), Brushes.Black, 3, 18.5) 'adjust font and font size here
                End Sub

                AddHandler printDocument.EndPrint,
                Sub(printSender As Object, printEvent As PrintEventArgs)
                    If printEvent.PrintAction = PrintAction.PrintToPrinter AndAlso printEvent.Cancel = False Then


                        insert()
                        addMessage("Serial Number " & TxtSerialnumber.Text & " is printed successfully ")
                        BackColor = Color.Green
                    End If
                End Sub
                printDocument.Print()
            Else
                addMessage("Serial Number Do Not exist")
            End If
        End If
    End Sub
    Dim workorderid As Integer
    Private Sub addMessage(ByVal messageTxt As String)
        ListBox1.Items.Add(messageTxt)
        ListBox1.SelectedIndex = (ListBox1.Items.Count) - 1 'show the last info in the list
    End Sub
    Public Function getWorkorderidForSerialNo(ByVal SerialNo As String) As Long
        Dim sqlStr As String = "Select workorder.Workorderid  from workorder 
    inner join workorderserialnos on workorder.workorderid=workorderserialnos.workorderid
    where serialnumber = '" + SerialNo + "'"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getWorkorderidForSerialNo = CLng(cmd.ExecuteScalar)
            'workorderid = getWorkorderidForSerialNo
        Catch ex As Exception

        End Try
    End Function
    Public Function IsprintAllowed(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "Select Serialnumber from TblSerialNumberLabelPrint where Serialnumber = '" + SerialNo + "' "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Private Sub insert()

        Dim sqlStr As String

        sqlStr = "INSERT INTO TblSerialNumberLabelPrint (WorkOrderID, SerialNumber, PrintedBy, PrintedDate) " +
                            "VALUES (" & workorderid & ", '" & TxtSerialnumber.Text & "', '" & currentUserName & "', SYSDATETIME())"


        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()

    End Sub
    Private Sub btntestprint_Click(sender As Object, e As EventArgs) Handles btntestprint.Click
        Dim dataMatrix As DataMatrix = New DataMatrix()
        dataMatrix.Data = "12345678886633"
        dataMatrix.ImageWidth = 0.1
        dataMatrix.ImageHeight = 0.1
        'from here to...
        Dim barcodeImage As System.Drawing.Image = dataMatrix.drawBarcode()
        barcodeImage = New Bitmap(barcodeImage, 17, 16.5)
        Dim printDocument As New PrintDocument()
        AddHandler printDocument.PrintPage,
        Sub(printSender As Object, printEvent As PrintPageEventArgs)

            printEvent.Graphics.DrawImage(barcodeImage, 4, 2) 'adjust font and font size here
            printEvent.Graphics.DrawString("12345678886633".Substring("12345678886633".Length - 6), New Font("Arial", 4, FontStyle.Bold), Brushes.Black, 3, 18.5) 'adjust font and font size here
        End Sub

        AddHandler printDocument.EndPrint,
        Sub(printSender As Object, printEvent As PrintEventArgs)
            If printEvent.PrintAction = PrintAction.PrintToPrinter AndAlso printEvent.Cancel = False Then
                BackColor = Color.Green
            End If
        End Sub
        printDocument.Print()
    End Sub
End Class