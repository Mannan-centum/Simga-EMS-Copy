Imports System.Data
Imports System.Data.SqlClient
Imports ClosedXML.Excel
Imports System.IO
Imports System.Net
Imports System.Net.Mail


Public Class FrmStockTransfer
    Dim mySig As New SigmaDataHandler
    Private Sub StockTrasferHeaderBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles StockTrasferHeaderBindingNavigatorSaveItem.Click
        saveData()
    End Sub

    Private Sub FrmStockTransfer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPurchase.FinalStatusList' table. You can move, or remove it, as needed.
        Me.FinalStatusListTableAdapter.Fill(Me.DataSetPurchase.FinalStatusList)
        'TODO: This line of code loads data into the 'DataSetPurchase.IGIApprover' table. You can move, or remove it, as needed.
        Me.IGIApproverTableAdapter.Fill(Me.DataSetPurchase.IGIApprover)
        'TODO: This line of code loads data into the 'DataSetPurchase.FinanceApprover' table. You can move, or remove it, as needed.
        Me.FinanceApproverTableAdapter.Fill(Me.DataSetPurchase.FinanceApprover)
        'TODO: This line of code loads data into the 'DataSetPurchase.CEApprover' table. You can move, or remove it, as needed.
        Me.CEApproverTableAdapter.Fill(Me.DataSetPurchase.CEApprover)
        'TODO: This line of code loads data into the 'DataSetPurchase.PEApprover' table. You can move, or remove it, as needed.
        Me.PEApproverTableAdapter.Fill(Me.DataSetPurchase.PEApprover)
        'TODO: This line of code loads data into the 'DataSetPurchase.PlanningApprover' table. You can move, or remove it, as needed.
        Me.PlanningApproverTableAdapter.Fill(Me.DataSetPurchase.PlanningApprover)
        'TODO: This line of code loads data into the 'DataSetPurchase.ProjectLeadApprover' table. You can move, or remove it, as needed.
        Me.ProjectLeadApproverTableAdapter.Fill(Me.DataSetPurchase.ProjectLeadApprover)
        'TODO: This line of code loads data into the 'DataSetPurchase.StoresApprover' table. You can move, or remove it, as needed.
        Me.StoresApproverTableAdapter.Fill(Me.DataSetPurchase.StoresApprover)
        'TODO: This line of code loads data into the 'DataSetPurchase.StatusList' table. You can move, or remove it, as needed.
        Me.StatusListTableAdapter.Fill(Me.DataSetPurchase.StatusList)
        'TODO: This line of code loads data into the 'DataSetPurchase.xxxx' table. You can move, or remove it, as needed.
        Me.StockTransferMasterListTableAdapter.Fill(Me.DataSetPurchase.StockTransferMasterList)
        'TODO: This line of code loads data into the 'DataSetPurchase.StockTransferDetaile' table. You can move, or remove it, as needed.
        Me.StockTransferDetaileTableAdapter.Fill(Me.DataSetPurchase.StockTransferDetaile)
        'TODO: This line of code loads data into the 'DataSetPurchase.StockTrasferHeader' table. You can move, or remove it, as needed.
        Me.StockTrasferHeaderTableAdapter.Fill(Me.DataSetPurchase.StockTrasferHeader)
        ReadOnlyGrig()
        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
        Permission()


    End Sub

    Private Sub Button_Import_Click(sender As Object, e As EventArgs) Handles Button_Import.Click
        Dim Insertcount, notInsertcount As Integer
        Dim Header As DataGridView = StockTrasferHeaderDataGridView
        If TryCast(Header.CurrentRow.Cells("PlanningApprover").Value, String) = "" Or
           TryCast(Header.CurrentRow.Cells("StoresApprover").Value, String) = "" Or
           TryCast(Header.CurrentRow.Cells("ProjectLeadApprover").Value, String) = "" Or
           TryCast(Header.CurrentRow.Cells("CEApprover").Value, String) = "" Or
           TryCast(Header.CurrentRow.Cells("PEApprover").Value, String) = "" Or
           TryCast(Header.CurrentRow.Cells("IGIApprover").Value, String) = "" Or
           TryCast(Header.CurrentRow.Cells("FinanceApprover").Value, String) = "" Then

            MsgBox("Please select the Approver list for the Stock Transfer", MsgBoxStyle.Information)
            Exit Sub

        End If

        Using OpenFileDialog1 As New OpenFileDialog()
            OpenFileDialog1.Filter = "Excel files(*.xlsx)|*.xlsx"

            If OpenFileDialog1.ShowDialog = DialogResult.OK Then
                Dim workBook = New XLWorkbook(OpenFileDialog1.FileName).Worksheet(1).Rows()

                Dim col As DataGridViewColumn = StockTrasferHeaderDataGridView.CurrentCell.OwningColumn
                Dim STID As Integer = CInt(StockTrasferHeaderDataGridView.CurrentRow.Cells("STId").Value)
                For Each row In workBook
                    Dim Item = Trim(row.Cell(1).Value.ToString())

                    Dim ItemCode As String = ""
                    Dim Flag = 0
                    Dim FromCPN As DataTable
                    FromCPN = mySig.GetFromCPN(Item)
                    If FromCPN.Rows.Count > 0 Then
                        Flag = 0
                        addMessage("CPN " & Item & " already available in Stock Transfer")
                    Else
                        Flag = 1
                    End If

                    If currentUserDbRoles.Contains("Sig_StockApprover") And currentUserDbRoles.Contains("Sig_StockTransfer") Then
                        'Details.Columns(16).ReadOnly = False
                        Flag = 1
                    End If

                    'If row.Cell(1).Value.ToString().Trim().Length <> 0 Then

                    'Dim tempDate As String = row.Cell(3).Value.ToString()
                    ''Dim correctedDate

                    'Try
                    '    Double.Parse(tempDate)
                    '    correctedDate = DateTime.FromOADate(tempDate)
                    'Catch ex As Exception
                    '    correctedDate = tempDate
                    'End Try
                    If Flag = 1 Then
                        Try
                            StockTransferDetaileTableAdapter.Insert(STId:=STID,
                                                        FromCPN:=row.Cell(1).Value.ToString(),
                                                        MFR:=row.Cell(2).Value.ToString(),
                                                        MPN:=row.Cell(3).Value.ToString(),
                                                        ToCPN:=row.Cell(4).Value.ToString(),
                                                        RequestedQty:=row.Cell(5).Value,
                                                        PhysicalMPN:=row.Cell(6).Value,
                                                        StoresConfirmedQty:=row.Cell(7).Value.ToString(),
                                                        StoresRemarks:=row.Cell(8).Value.ToString())
                            Insertcount += 1

                        Catch ex As Exception

                            notInsertcount += 1

                        End Try
                    End If

                    'End If
                Next

                Me.StockTransferDetaileTableAdapter.Fill(Me.DataSetPurchase.StockTransferDetaile)
            End If
        End Using


        'For Each row As DataGridViewRow In IGI_RegisterDataGridView.Rows
        '    If row.Cells(1).Value <> Nothing Then
        '        row.Cells(10).Value = SigmaDataHandle.GetComponentDescription(row.Cells(1).Value)
        '    End If

        'Next
        MessageBox.Show(String.Format("Inserted CPN : {0}   &&   Duplicate CPN : {1}", Insertcount, notInsertcount))
        'IGI_RegisterDataGridView.DataSource = d
    End Sub
    Private Sub addMessage(ByVal messageTxt As String)
        messageTxt = messageTxt
        ListBox1.Items.Add(messageTxt)
        ListBox1.SelectedIndex = (ListBox1.Items.Count) - 1 'show the last info in the list

    End Sub

    Private Sub ButtonAddNew_Click(sender As Object, e As EventArgs) Handles ButtonAddNew.Click
        Me.StockTrasferHeaderBindingSource.AddNew()
        Dim ass As Integer = CInt(StockTrasferHeaderDataGridView.CurrentRow.Cells("STId").Value)

        Dim EmpCode As String = Trim(currentUserName)
        Dim CurrenuserName1 As String = ""
        Dim UserName As DataTable
        UserName = mySig.GetUserName(EmpCode)
        If UserName.Rows.Count > 0 Then
            If UserName.Rows(0)("UserName").ToString() <> "" Then
                CurrenuserName1 = UserName.Rows(0)("UserName").ToString()
            End If
        Else
            MsgBox("Employee Name Not Found")
        End If
        StockTrasferHeaderDataGridView.CurrentRow.Cells("STNo").Value = GetNewSTNumber()
        StockTrasferHeaderDataGridView.CurrentRow.Cells("Initiator").Value = CurrenuserName1
        StockTrasferHeaderDataGridView.CurrentRow.Cells("STRequestedDate").Value = Now

    End Sub

    Private Sub saveData()
        Me.Validate()
        Me.StockTrasferHeaderBindingSource.EndEdit()
        Me.StockTrasferHeaderTableAdapter.Update(Me.DataSetPurchase.StockTrasferHeader)
        Me.StockTransferDetaileBindingSource.EndEdit()
        Me.StockTransferDetaileTableAdapter.Update(Me.DataSetPurchase.StockTransferDetaile)
    End Sub

    Private Function GetNewSTNumber() As String
        Dim lastTraceNb As DataTable = mySig.GetLastSTNumber()
        Dim currentWeekCode As String = "ST"
        Dim newTraceNb As String

        Dim STNumber As String = lastTraceNb.Rows(0)("LastNumber").ToString()
        newTraceNb = currentWeekCode & "-" & "01"
        newTraceNb = currentWeekCode & "-" & Format(CLng(Strings.Right(STNumber, 2)) + 1, "000")
        GetNewSTNumber = newTraceNb
    End Function



    Private Sub FrmStockTransfer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If DataSetPurchase.HasChanges() Then
            Dim msgRslt As MsgBoxResult = MsgBox("Would you like to save the changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)
            If msgRslt = MsgBoxResult.Yes Then saveData()
            If msgRslt = MsgBoxResult.Cancel Then e.Cancel = True
        End If
    End Sub
    Private Sub txtFilter_TextChanged(sender As Object, e As EventArgs) Handles txtFilter.TextChanged
        Try

            Dim dgv As DataGridView = Me.StockTrasferHeaderDataGridView
            Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
            StockTrasferHeaderBindingSource.RemoveFilter()
            If col.ValueType.ToString.Contains("String") Then
                Me.StockTrasferHeaderBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter.Text & "%'"
            Else
                Me.StockTrasferHeaderBindingSource.Filter = col.DataPropertyName.ToString & " = " & txtFilter.Text
            End If
            Me.Refresh()
            If dgv.RowCount > 0 Then
                dgv.CurrentCell = dgv(col.Index, 0)
            End If

        Catch ex As Exception
            StockTrasferHeaderBindingSource.RemoveFilter()
        End Try
    End Sub
    Private Sub StockTrasferHeaderDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles StockTrasferHeaderDataGridView.CellEnter
        Dim col As DataGridViewColumn = StockTrasferHeaderDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & col.HeaderText.ToString
    End Sub
    Private Sub txtFilter1_TextChanged(sender As Object, e As EventArgs) Handles txtFilter1.TextChanged
        Try
            Dim dgv As DataGridView = Me.StockTransferDetaileDataGridView
            Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn
            StockTransferDetaileBindingSource.RemoveFilter()

            If col.ValueType.ToString.Contains("String") Then
                Me.StockTransferDetaileBindingSource.Filter = col.DataPropertyName.ToString & " LIKE '%" & txtFilter1.Text & "%'"
            Else
                Me.StockTransferDetaileBindingSource.Filter = col.DataPropertyName.ToString & " = " & txtFilter1.Text
            End If
            Me.Refresh()
            If dgv.RowCount > 0 Then
                dgv.CurrentCell = dgv(col.Index, 0)
            End If

        Catch ex As Exception
            StockTransferDetaileBindingSource.RemoveFilter()
        End Try
    End Sub
    Private Sub StockTransferDetaileDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles StockTransferDetaileDataGridView.CellEnter
        Dim col As DataGridViewColumn = StockTransferDetaileDataGridView.CurrentCell.OwningColumn
        filterLabel1.Text = "Filter by " & col.HeaderText.ToString
    End Sub

    Private Sub StockTransferDetaileDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles StockTransferDetaileDataGridView.CellEndEdit

        Dim Header As DataGridView = StockTrasferHeaderDataGridView
        Dim Details As DataGridView = StockTransferDetaileDataGridView

        Dim col As DataGridViewColumn = StockTransferDetaileDataGridView.CurrentCell.OwningColumn
        Dim CurrentCoulumName = col.DataPropertyName
        Dim EmpCode As String = Trim(currentUserName)

        Dim CurrenuserName1 As String = ""
        Dim UserName As DataTable
        UserName = mySig.GetUserName(EmpCode)
        If UserName.Rows.Count > 0 Then
            If UserName.Rows(0)("UserName").ToString() <> "" Then
                CurrenuserName1 = UserName.Rows(0)("UserName").ToString()
            End If
        Else
            MsgBox("Employee Name Not Found")
        End If


        Dim aa = TryCast(Details.CurrentRow.Cells("StoresApproval").Value, String)
        ''If TryCast(Details.CurrentRow.Cells("StoresApproval").Value, String) <> "" Then
        If CurrentCoulumName = "StoresApproval" Then
                If TryCast(Header.CurrentRow.Cells("StoresApprover").Value, String) <> CurrenuserName1 Then
                    MsgBox("Access Denied", MsgBoxStyle.Information)
                    Details.CurrentRow.Cells("StoresApproval").Value = ""
                    Exit Sub
                End If
            End If
        ' End If
        ''If TryCast(Details.CurrentRow.Cells("PlannerApproval").Value, String) <> "" Then
        If CurrentCoulumName = "PlannerApproval" Then
                If TryCast(Header.CurrentRow.Cells("PlanningApprover").Value, String) <> CurrenuserName1 Then
                    MsgBox("Access Denied", MsgBoxStyle.Information)
                    Details.CurrentRow.Cells("PlannerApproval").Value = ""
                    Exit Sub
                End If
            End If
        ''End If
        ' If TryCast(Details.CurrentRow.Cells("ProjectLeadApproval").Value, String) <> "" Then
        If CurrentCoulumName = "ProjectLeadApproval" Then
                If TryCast(Header.CurrentRow.Cells("ProjectLeadApprover").Value, String) <> CurrenuserName1 Then
                    MsgBox("Access Denied", MsgBoxStyle.Information)
                    Details.CurrentRow.Cells("ProjectLeadApproval").Value = ""
                    Exit Sub
                End If
            End If
        '' End If
        '  If TryCast(Details.CurrentRow.Cells("CEApproval").Value, String) <> "" Then
        If CurrentCoulumName = "CEApproval" Then
                If TryCast(Header.CurrentRow.Cells("CEApprover").Value, String) <> CurrenuserName1 Then
                    MsgBox("Access Denied", MsgBoxStyle.Information)
                    Details.CurrentRow.Cells("CEApproval").Value = ""
                    Exit Sub
                End If
            End If
        'End If
        'If TryCast(Details.CurrentRow.Cells("PEApproval").Value, String) <> "" Then
        If CurrentCoulumName = "PEApproval" Then
                If TryCast(Header.CurrentRow.Cells("PEApprover").Value, String) <> CurrenuserName1 Then
                    MsgBox("Access Denied", MsgBoxStyle.Information)
                    Details.CurrentRow.Cells("PEApproval").Value = ""
                    Exit Sub
                End If
            End If
        ' End If
        'If TryCast(Details.CurrentRow.Cells("IGIApproval").Value, String) <> "" Then
        If CurrentCoulumName = "IGIApproval" Then
            If TryCast(Header.CurrentRow.Cells("IGIApprover").Value, String) <> CurrenuserName1 Then
                MsgBox("Access Denied", MsgBoxStyle.Information)
                Details.CurrentRow.Cells("IGIApproval").Value = ""
                Exit Sub
            End If
        End If
        ' End If
        ' If TryCast(Details.CurrentRow.Cells("FinanceApproval").Value, String) <> "" Then
        If CurrentCoulumName = "FinanceApproval" Then
            If TryCast(Header.CurrentRow.Cells("FinanceApprover").Value, String) <> CurrenuserName1 Then
                MsgBox("Access Denied", MsgBoxStyle.Information)
                Details.CurrentRow.Cells("FinanceApproval").Value = ""
                Exit Sub
            End If
        End If

        If CurrentCoulumName = "StoresUpdate" Then
            If TryCast(Details.CurrentRow.Cells("StoresApproval").Value, String) <> "APPROVED" Or
                TryCast(Details.CurrentRow.Cells("PlannerApproval").Value, String) <> "APPROVED" Or
                TryCast(Details.CurrentRow.Cells("ProjectLeadApproval").Value, String) <> "APPROVED" Or
                TryCast(Details.CurrentRow.Cells("CEApproval").Value, String) <> "APPROVED" Or
                TryCast(Details.CurrentRow.Cells("PEApproval").Value, String) <> "APPROVED" Or
                TryCast(Details.CurrentRow.Cells("IGIApproval").Value, String) <> "APPROVED" Then

                MsgBox("Approval Pending from Approvers", MsgBoxStyle.Information)
                Details.CurrentRow.Cells("StoresUpdate").Value = ""
                Exit Sub
            End If

            If TryCast(Header.CurrentRow.Cells("StoresApprover").Value, String) <> CurrenuserName1 Then
                MsgBox("Access Denied", MsgBoxStyle.Information)
                Details.CurrentRow.Cells("StoresUpdate").Value = ""
                Exit Sub
            End If
        End If

        ' End If

        'If a = "APPROVED" Then
        '    Details.CurrentRow.Cells("StoresApproval").ReadOnly = True
        'End If

    End Sub

    Function ReadOnlyGrig()
        For Each r As DataGridViewRow In StockTransferDetaileDataGridView.Rows
            Dim A = r.Cells(16).Value.ToString()
            If r.Cells(16).Value.ToString() <> "" Then
                If r.Cells(16).Value.ToString() = "APPROVED" Then
                    r.Cells(16).ReadOnly = True
                    r.Cells(16).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(16).ReadOnly = True = True
                    r.Cells(16).Style.BackColor = Color.Red
                End If
            End If
            If r.Cells(17).Value.ToString() <> "" Then
                If r.Cells(17).Value.ToString() = "COMPLETE" Then
                    r.Cells(17).ReadOnly = True
                    r.Cells(17).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(17).ReadOnly = True = True
                    r.Cells(17).Style.BackColor = Color.Red
                End If
            End If
            If r.Cells(10).Value.ToString() <> "" Then
                If r.Cells(10).Value.ToString() = "APPROVED" Then
                    r.Cells(10).ReadOnly = True
                    r.Cells(10).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(10).ReadOnly = True
                    r.Cells(10).Style.BackColor = Color.Red
                End If
            End If

            If r.Cells(11).Value.ToString() <> "" Then
                If r.Cells(11).Value.ToString() = "APPROVED" Then
                    r.Cells(11).ReadOnly = True
                    r.Cells(11).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(11).ReadOnly = True
                    r.Cells(11).Style.BackColor = Color.Red
                End If
            End If

            If r.Cells(12).Value.ToString() <> "" Then
                If r.Cells(12).Value.ToString() = "APPROVED" Then
                    r.Cells(12).ReadOnly = True
                    r.Cells(12).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(12).ReadOnly = True
                    r.Cells(12).Style.BackColor = Color.Red
                End If
            End If

            If r.Cells(13).Value.ToString() <> "" Then
                If r.Cells(13).Value.ToString() = "APPROVED" Then
                    r.Cells(13).ReadOnly = True
                    r.Cells(13).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(13).ReadOnly = True
                    r.Cells(13).Style.BackColor = Color.Red
                End If
            End If

            If r.Cells(14).Value.ToString() <> "" Then
                If r.Cells(14).Value.ToString() = "APPROVED" Then
                    r.Cells(14).ReadOnly = True
                    r.Cells(14).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(14).ReadOnly = True
                    r.Cells(14).Style.BackColor = Color.Red
                End If
            End If

            If r.Cells(15).Value.ToString() <> "" Then
                If r.Cells(15).Value.ToString() = "APPROVED" Then
                    r.Cells(15).ReadOnly = True
                    r.Cells(15).Style.BackColor = Color.PaleGreen
                Else
                    r.Cells(15).ReadOnly = True
                    r.Cells(15).Style.BackColor = Color.Red
                End If
            End If

        Next
    End Function

    Private Sub StockTrasferHeaderDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles StockTrasferHeaderDataGridView.CellEndEdit
        saveData()

    End Sub

    Function Permission()
        If Not currentUserName = "E9106" Then
            Dim flag = 0
            If currentUserDbRoles.Contains("Sig_StockApprover") And currentUserDbRoles.Contains("Sig_StockTransfer") Then
                StockTrasferHeaderDataGridView.ReadOnly = True
                ButtonAddNew.Enabled = False
                Button_Import.Enabled = True
                SendMail.Enabled = False
                Dim Details As DataGridView = StockTransferDetaileDataGridView
                Details.Columns(9).ReadOnly = False
                Details.Columns(10).ReadOnly = False
                Details.Columns(11).ReadOnly = False
                Details.Columns(12).ReadOnly = False
                Details.Columns(13).ReadOnly = False
                Details.Columns(14).ReadOnly = False
                Details.Columns(15).ReadOnly = False
                Details.Columns(16).ReadOnly = False
                flag = 1
            End If
            If flag = 0 Then
                If currentUserDbRoles.Contains("Sig_StockApprover") Then
                    StockTrasferHeaderDataGridView.ReadOnly = True
                    ButtonAddNew.Enabled = False
                    Button_Import.Enabled = False
                    SendMail.Enabled = False
                End If
                If currentUserDbRoles.Contains("Sig_StockTransfer") Then
                    Dim Details As DataGridView = StockTransferDetaileDataGridView
                    Details.Columns(9).ReadOnly = True
                    Details.Columns(10).ReadOnly = True
                    Details.Columns(11).ReadOnly = True
                    Details.Columns(12).ReadOnly = True
                    Details.Columns(13).ReadOnly = True
                    Details.Columns(14).ReadOnly = True
                    Details.Columns(15).ReadOnly = True
                    Details.Columns(16).ReadOnly = True
                End If
            End If
        End If
    End Function

    Private Sub StockTransferDetaileDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles StockTransferDetaileDataGridView.CellClick
        ReadOnlyGrig()
    End Sub

    Private Sub ListBox1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ListBox1.DrawItem
        Try
            e.DrawBackground()

            If ListBox1.Items(e.Index).ToString().StartsWith("CPN") Then
                e.Graphics.FillRectangle(Brushes.Tomato, e.Bounds)
            End If
            e.Graphics.DrawString(ListBox1.Items(e.Index).ToString(), e.Font, Brushes.Black, New System.Drawing.PointF(e.Bounds.X, e.Bounds.Y))
            e.DrawFocusRectangle()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub SendMail_Click(sender As Object, e As EventArgs) Handles SendMail.Click

        Dim Header As DataGridView = StockTrasferHeaderDataGridView
        Dim flag = 0
        Dim STNo = TryCast(Header.CurrentRow.Cells("STNo").Value, String)
        Dim SentMails As DataTable
        SentMails = mySig.GetSentMail(STNo.ToString())
        If SentMails.Rows.Count = 0 Then
            Dim SA = TryCast(Header.CurrentRow.Cells("StoresApprover").Value, String)
            Dim PA = TryCast(Header.CurrentRow.Cells("PlanningApprover").Value, String)
            Dim PL = TryCast(Header.CurrentRow.Cells("ProjectLeadApprover").Value, String)
            Dim CE = TryCast(Header.CurrentRow.Cells("CEApprover").Value, String)
            Dim PE = TryCast(Header.CurrentRow.Cells("PEApprover").Value, String)
            Dim IG = TryCast(Header.CurrentRow.Cells("IGIApprover").Value, String)
            Dim FA = TryCast(Header.CurrentRow.Cells("FinanceApprover").Value, String)
            Dim All = SA + ";" + PA + ";" + PL + ";" + CE + ";" + PE + ";" + IG + ";" + FA

            Dim email As String
            Dim stock As String

            Dim UserList = All.Split(";")
            For i = 0 To UserList.Length - 1
                Dim a As String = UserList(i).ToString()
                Dim EmaiID As DataTable
                EmaiID = mySig.GetEmailID(UserList(i).ToString())
                If EmaiID.Rows.Count > 0 Then
                    Dim EmailID As String = EmaiID.Rows(0)("EmailID").ToString()
                    Dim CC = "rakshithg@centumelectronics.com"

                    email = EmailID
                    Dim Subject = "Please review Stock Transfer " + STNo + "."
                    stock = "Dear " + UserList(i).ToString() + "," + vbCrLf + " " + Subject + vbCrLf + "Regards" + vbCrLf + "IT"
                    Try
                        Dim mm As New MailMessage
                        mm.From = New MailAddress("itadmin@centumelectronics.com")
                        mm.To.Add(email)
                        mm.Subject = Subject
                        mm.Body = stock
                        'mm.CC.Add(CC)
                        mm.IsBodyHtml = True
                        Dim smtp As New SmtpClient()
                        smtp.Host = "smtp.outlook.com"
                        smtp.EnableSsl = True
                        Dim NetworkCred As New NetworkCredential()
                        NetworkCred.UserName = "itadmin@centumelectronics.com"
                        NetworkCred.Password = "CHANGE_ME_SMTP_PASSWORD"
                        smtp.UseDefaultCredentials = True
                        smtp.Credentials = NetworkCred
                        smtp.Port = 25
                        smtp.Send(mm)
                        'MessageBox.Show("Email sent.", "Message")

                    Catch ex As Exception
                        MsgBox(ex.Message)
                        flag = 1
                    End Try
                Else
                    flag = 1
                    MsgBox("Email ID is not available in Master for User " + UserList(i).ToString(), MsgBoxStyle.Information)
                End If
            Next
            If flag = 0 Then
                MsgBox("Email Sent", MsgBoxStyle.Information)
                mySig.StockTransferEmail(STNo)
            End If
        Else
            MsgBox("Email already Sent", MsgBoxStyle.Information)
        End If



    End Sub
End Class