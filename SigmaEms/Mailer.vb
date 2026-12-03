Imports System.Net.Mail
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient


Public Class Mailer
    'Dim mySig As New SigmaDataHandler

    Function sendlinestopmail(productcode As String, workorder As String, blockReason As String, stage As String) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                ' To List
                Dim tolist = "emsequiptech@centumelectronics.com;emsipqa@centumelectronics.com;emsprocesstech@centumelectronics.com;EMS-Quality@centumelectronics.com;EMS-NPI@centumelectronics.com;emsequipment@centumelectronics.com;smtproduction@centumelectronics.com;ems-process@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next

                ' CC List (Fixed Incorrect Variable)
                Dim cclist = "aruns@centumelectronics.com;gnanaprakasam@centumelectronics.com;madhukumar@centumelectronics.com;veenasr@centumelectronics.com;sanjaynk@centumelectronics.com;manojgr@centumelectronics.com;sasitharanp@centumelectronics.com"
                For Each ma In cclist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.CC.Add(ma.Trim())
                    End If
                Next

                ' BCC List
                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                ' Subject
                mm.Subject = "Line Stop By Sigma"

                ' HTML Table Content
                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Product Code</th><td style='padding: 5px;'>" & productcode & "</td></tr>")
                tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Work Order Number</th><td style='padding: 5px;'>" & workorder & "</td></tr>")
                tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Reason For Block</th><td style='padding: 5px;'>" & blockReason & "</td></tr>")
                tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Stage</th><td style='padding: 5px;'>" & stage & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                ' SMTP Configuration
                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using

            Return True
        Catch ex As Exception
            ' Log the error instead of just swallowing it
            Console.WriteLine("Error sending email: " & ex.Message)
            Return False
        End Try
    End Function

    Function senduseridsharingalert(username As String)
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                ' To List
                Dim tolist = "emsipqa@centumelectronics.com;EMS-Quality@centumelectronics.com;"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next
                'mm.To.Add("sujiths@centumelectronics.com")
                ' BCC List
                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                ' Subject
                mm.Subject = "Possible ID sharing detected"

                ' HTML Table Content
                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Employee ID</th><td style='padding: 5px;'>" & username & "</td></tr>")
                tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Time</th><td style='padding: 5px;'>" & Date.Now & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                ' SMTP Configuration
                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using

            Return True
        Catch ex As Exception
            ' Log the error instead of just swallowing it
            Console.WriteLine("Error sending email: " & ex.Message)
            Return False
        End Try
    End Function
    Function sendmailForSNVerification(productcode As String, workorder As String, SerialNumber As String, stage As String, Optional currentwipstage As String = "", Optional Recipentlist As String() = Nothing)
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                ' To List
                'Dim tolist = ""
                '= "manojgr@centumelectronics.com; anushahs@centumelectronics.com; veenasr@centumelectronics.com; sanjaynk@centumelectronics.com; 
                '              sasitharanp@centumelectronics.com; sramesh@centumelectronics.com; avinash.s@centumelectronics.com; thriveniyv@centumelectronics.com; 
                '              iyyappans@centumelectronics.com; karthik.b@centumelectronics.com; kirankumarbh@centumelectronics.com; mohammedh@centumelectronics.com; 
                '              gnanaprakasam@centumelectronics.com; mohansr@centumelectronics.com; mohanrajup@centumelectronics.com; namithab@centumelectronics.com; 
                '            prajwalvn@centumelectronics.com; prakashm@centumelectronics.com; rakshithamr@centumelectronics.com; sadhanab@centumelectronics.com;
                '            saikrishnak@centumelectronics.com; sudhir.b@centumelectronics.com; veereshhaveri@centumelectronics.com; vijay.k@centumelectronics.com; 
                '            vinaynn@centumelectronics.com; ponnarasuc@centumelectronics.com; madhukumar@centumelectronics.com; rahuld@centumelectronics.com; 
                '            karthika@centumelectronics.com; sathish.yb@centumelectronics.com"
                'For Each ma In tolist.Split(";"c)
                '    If Not String.IsNullOrWhiteSpace(ma) Then
                '        mm.To.Add(ma.Trim())
                '    End If
                'Next

                Dim tolist As String() = Recipentlist
                For Each ma In Recipentlist
                    mm.To.Add(ma.Trim())
                Next


                ' CC List (Fixed Incorrect Variable)
                'Dim cclist = " "
                'For Each ma In cclist.Split(";"c)
                '    If Not String.IsNullOrWhiteSpace(ma) Then
                '        mm.CC.Add(ma.Trim())
                '    End If
                'Next

                ' BCC List
                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                ' Subject
                mm.Subject = "Serial Number Duplication ALert"

                Dim tableContent As New StringBuilder()

                If currentwipstage = "" And tolist IsNot Nothing Then
                    tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Product Code</th><td style='padding: 5px;'>" & productcode & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Work Order Number</th><td style='padding: 5px;'>" & workorder & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>SerialNumber</th><td style='padding: 5px;'>" & SerialNumber & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Stage</th><td style='padding: 5px;'>" & stage & "</td></tr>")
                    tableContent.AppendLine("</table>")
                ElseIf tolist IsNot Nothing Then
                    tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Product Code</th><td style='padding: 5px;'>" & productcode & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Work Order Number</th><td style='padding: 5px;'>" & workorder & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>SerialNumber</th><td style='padding: 5px;'>" & SerialNumber & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Current Wipstage</th><td style='padding: 5px;'>" & stage & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='padding: 5px; background-color: #f2f2f2;'>Scanned Wip Stage</th><td style='padding: 5px;'>" & currentwipstage & "</td></tr>")
                    tableContent.AppendLine("</table>")
                End If

                ' HTML Table Content


                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                ' SMTP Configuration
                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using

            Return True
        Catch ex As Exception
            ' Log the error instead of just swallowing it
            Console.WriteLine("Error sending email: " & ex.Message)
            Return False
        End Try
    End Function


    Function BakingAlert(Workordernumber As String, PartNumber As String, Currentusername As String, bakeouttime As String)
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                ' To List
                Dim tolist = "lohith@centumelectronics.com;nitishk@centumelectronics.com;issac.sp@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next

                ' CC List (Fixed Incorrect Variable)
                'Dim cclist = " "
                'For Each ma In cclist.Split(";"c)
                '    If Not String.IsNullOrWhiteSpace(ma) Then
                '        mm.CC.Add(ma.Trim())
                '    End If
                'Next

                'BCC List

                'Dim CClist As String = "subramanis@centumelectronics.com"

                'mm.CC.Add(CClist)

                mm.Bcc.Add("yeswanthg@centumelectronics.com")

                ' Subject
                mm.Subject = "Baking Completed for Part Number " & PartNumber

                Dim tableContent As New StringBuilder()

                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>WorkOrder Number</th><td style='padding: 5px;'>" & Workordernumber & "</td></tr>")

                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Part Number</th><td style='padding: 5px;'>" & PartNumber & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Baking Out Operator</th><td style='padding: 5px;'>" & Currentusername & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Baking Out Time</th><td style='padding: 5px;'>" & bakeouttime & "</td></tr>")
                tableContent.AppendLine("</table>")

                ' HTML Table Content
                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                ' SMTP Configuration
                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using

            Return True
        Catch ex As Exception
            ' Log the error instead of just swallowing it
            Console.WriteLine("Error sending email: " & ex.Message)
            Return False
        End Try
    End Function

    Function ECNNumberIsavailable(Workordernumber As String, Productcode As String)
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                ' To List
                Dim tolist = "MPS@centumelectronics.com;ecnteam@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next


                ' CC List (Fixed Incorrect Variable)
                'Dim cclist = " "
                'For Each ma In cclist.Split(";"c)
                '    If Not String.IsNullOrWhiteSpace(ma) Then
                '        mm.CC.Add(ma.Trim())
                '    End If
                'Next

                'BCC List

                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                ' Subject
                mm.Subject = "ECN Number Missing During Work Order Creation"

                Dim tableContent As New StringBuilder()

                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>WorkOrder Number</th><td style='padding: 5px;'>" & Workordernumber & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Product Code</th><td style='padding: 5px;'>" & Productcode & "</td></tr>")
                tableContent.AppendLine("</table>")

                ' HTML Table Content
                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                ' SMTP Configuration
                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using

            Return True
        Catch ex As Exception
            ' Log the error instead of just swallowing it
            Console.WriteLine("Error sending email: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function FQAUnblockalert(ProductCode As String, workordernumber As String)
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                Dim tolist = "prasanth.g@centumelectronics.com;mohansr@centumelectronics.com"

                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next

                mm.Subject = "FQA Unblock Request"
                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")

                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Product Code</th><td style='padding: 5px;'>" & ProductCode & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Workorder Number</th><td style='padding: 5px;'>" & workordernumber & "</td></tr>")

                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()
                mm.Bcc.Add("yeswanthg@centumelectronics.com")

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using

                Return True

            End Using
        Catch ex As Exception
            Console.WriteLine("Error sending email: " & ex.Message)
            Return False
        End Try

    End Function




    Function LoadingListAlert(Runid As String, TraceabilityNumber As String, PcbaPartNumber As String, workordernumber As String)
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                Dim reportLink = "http://ctmdb/reports/report/EMS/Production/SMT%20Loading%20List?RunID=" & Runid
                ' To List
                Dim tolist = "emsipqa@centumelectronics.com;EMS-Quality@centumelectronics.com;emsewp@centumelectronics.com;madhukumar@centumelectronics.com;smtproduction@centumelectronics.com"

                'Dim tolist = "yeswanthg@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next
                mm.Bcc.Add("yeswanthg@centumelectronics.com")

                mm.Subject = "Loading List Generated For Traceability Number-" & TraceabilityNumber

                Dim tableContent As New StringBuilder()

                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>TraceabilityNumber</th><td style='padding: 5px;'>" & TraceabilityNumber & "</td></tr>")

                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Pcba PartNumber</th><td style='padding: 5px;'>" & PcbaPartNumber & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Workorder Number</th><td style='padding: 5px;'>" & workordernumber & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align: left;padding: 5px; background-color: #f2f2f2;'>Report Link</th><td style='padding: 5px;'>" & reportLink & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
                Return True
            End Using
        Catch ex As Exception
            Console.WriteLine("Error sending email: " & ex.Message)
            Return False
        End Try

    End Function

    Function sendCocGeneratedMail(despatchNumber As String, pdfBytes As Byte()) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                Dim tolist = "sabari.krn@centumelectronics.com;jayanth.kumar@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next

                'mm.Bcc.Add("sigmasupport@centumelectronics.com")

                mm.Subject = "COC Generated - Despatch No. " & despatchNumber

                mm.IsBodyHtml = True
                mm.Body = "Please find the COC attached for Despatch No. <b>" & despatchNumber & "</b>."

                Dim pdfStream As New System.IO.MemoryStream(pdfBytes)
                mm.Attachments.Add(New Attachment(pdfStream, "COC-" & despatchNumber & ".pdf", "application/pdf"))

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending COC email: " & ex.Message)
            Return False
        End Try
    End Function

    Function sendFaiApprovedMail(despatchNumber As String, approver As String) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                Dim tolist = "sabari.krn@centumelectronics.com;jayanth.kumar@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next

                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                mm.Subject = "Delta FAI Approved - Despatch No. " & despatchNumber

                mm.IsBodyHtml = True
                mm.Body = "Delta FAI has been approved for Despatch No. <b>" & despatchNumber & "</b>.<br/>" &
                          "Approved by: <b>" & approver & "</b><br/>" &
                          "Approved at: " & Now.ToString("dd-MMM-yyyy hh:mm tt")

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending FAI approved email: " & ex.Message)
            Return False
        End Try
    End Function

    Function sendFaiUploadedToReviewer(despatchNumber As String, uploader As String) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                Dim tolist = "prasanth.g@centumelectronics.com;mohansr@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next

                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                mm.Subject = "Delta FAI Uploaded - Despatch No. " & despatchNumber & " (Review Required)"

                mm.IsBodyHtml = True
                mm.Body = "Delta FAI file has been uploaded for Despatch No. <b>" & despatchNumber & "</b>.<br/>" &
                          "Uploaded by: <b>" & uploader & "</b><br/>" &
                          "Uploaded at: " & Now.ToString("dd-MMM-yyyy hh:mm tt") & "<br/><br/>" &
                          "Please download and review the FAI document, then approve it in the Despatch form."

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending FAI-uploaded email: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function sendDespatchDeletedMail(ByVal despatchNumber As String, ByVal deletedBy As String, ByVal reason As String, ByVal excelBytes As Byte()) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                Dim tolist As String = "EMS-Quality@centumelectronics.com;productionplanning@centumelectronics.com;ProgramManagement@centumelectronics.com;shakehussen@centumelectronics.com;FG@centumelectronics.com"
                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next
                mm.Bcc.Add("sigmasupport@centumelectronics.com")
                mm.Subject = "Despatch Note Deleted - Despatch No. " & despatchNumber
                mm.IsBodyHtml = True
                mm.Body = "The following despatch note has been deleted.<br/><br/>" &
                           "<b>Despatch No.:</b> " & despatchNumber & "<br/>" &
                           "<b>Deleted By:</b> " & deletedBy & "<br/>" &
                           "<b>Reason:</b> " & reason & "<br/><br/>" &
                           "Please find the despatch details in the attached Excel file."
                Dim xlStream As New System.IO.MemoryStream(excelBytes)
                mm.Attachments.Add(New Attachment(xlStream, "Despatch_" & despatchNumber & "_Deleted.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending despatch deleted email: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function SendAoiLineBlockAlert(ByVal serialNb As String, ByVal machineId As String, ByVal machineLine As String, ByVal qualifiedLines As String) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")

                Dim tolist As String = "EMS-Quality@centumelectronics.com;EMS-NPI@centumelectronics.com;sudhir.b@centumelectronics.com;Sathish.yb@centumelectronics.com;Gnanaprakasam@centumelectronics.com;smtproduction@centumelectronics.com;Productionplanning@centumelectronics.com;Sathiyak@centumelectronics.com;Prasannakumarg@centumelectronics.com;Manojkumarp@centumelectronics.com;Abani.kp@centumelectronics.com;Vikaschakre@centumelectronics.com"

                'Dim tolist As String = "yeswanthg@centumelectronics.com"

                For Each ma In tolist.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(ma) Then
                        mm.To.Add(ma.Trim())
                    End If
                Next

                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                mm.Subject = "AOI Stage-Out BLOCKED — Serial " & serialNb

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<p style='color:red;font-size:14px;font-weight:bold;'>AOI stage-out has been blocked due to SMT line mismatch.</p>")
                tableContent.AppendLine("<table border='1' style='border-collapse:collapse;font-family:Segoe UI,Arial;font-size:13px;'>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding:6px;background-color:#f2f2f2;'>Serial Number</th><td style='padding:6px;'>" & serialNb & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding:6px;background-color:#f2f2f2;'>Machine ID</th><td style='padding:6px;'>" & machineId & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding:6px;background-color:#f2f2f2;'>Machine Line</th><td style='padding:6px;'>" & machineLine & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding:6px;background-color:#f2f2f2;'>Qualified Lines (WO)</th><td style='padding:6px;'>" & qualifiedLines & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding:6px;background-color:#f2f2f2;'>Blocked At</th><td style='padding:6px;'>" & Format(Now, "dd-MMM-yyyy hh:mm:ss tt") & "</td></tr>")
                tableContent.AppendLine("</table>")
                tableContent.AppendLine("<br/><p>Please contact Quality to verify and update the SMT line configuration to unblock.</p>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending AOI block alert email: " & ex.Message)
            Return False
        End Try
    End Function

    ' Notifies the assigned approver that a new Stage Revert Request is waiting on
    ' them, instead of requiring them to keep checking the Pending Approvals tab.
    ' approverEmail may be "" (email unknown) - caller should skip calling this then;
    ' this function does not look anything up itself.
    Public Function sendStageRevertRequestSubmittedMail(ByVal approverEmail As String, ByVal requestId As Integer,
                                                          ByVal requestedByDisplay As String, ByVal rowCount As Integer) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                mm.To.Add(approverEmail)
                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                mm.Subject = "Stage Revert Request #" & requestId & " awaiting your review"

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<p>A new stage revert request needs your review in Sigma EMS (Operation &gt; Stage Revert Request &gt; Pending Approvals).</p>")
                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Request #</th><td style='padding: 5px;'>" & requestId & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Requested By</th><td style='padding: 5px;'>" & requestedByDisplay & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Serial Count</th><td style='padding: 5px;'>" & rowCount & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Submitted At</th><td style='padding: 5px;'>" & Now.ToString("dd-MMM-yyyy hh:mm tt") & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending stage revert request submitted email: " & ex.Message)
            Return False
        End Try
    End Function

    ' Notifies the requester once their request is Completed or Rejected, instead of
    ' requiring them to keep checking the My Requests tab. status is "Completed" or
    ' "Rejected"; rejectReason is only shown when status = "Rejected".
    Public Function sendStageRevertRequestClosedMail(ByVal requesterEmail As String, ByVal requestId As Integer, ByVal status As String,
                                                       ByVal closedByDisplay As String, ByVal revertedCount As Integer, ByVal rejectedCount As Integer,
                                                       ByVal failedCount As Integer, ByVal rejectReason As String) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                mm.To.Add(requesterEmail)
                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                mm.Subject = "Stage Revert Request #" & requestId & " - " & status

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Request #</th><td style='padding: 5px;'>" & requestId & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Status</th><td style='padding: 5px;'>" & status & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>" & If(status = "Rejected", "Rejected By", "Closed By") & "</th><td style='padding: 5px;'>" & closedByDisplay & "</td></tr>")
                If status = "Rejected" Then
                    tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Reason</th><td style='padding: 5px;'>" & rejectReason & "</td></tr>")
                Else
                    tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Reverted</th><td style='padding: 5px;'>" & revertedCount & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Rejected (rows)</th><td style='padding: 5px;'>" & rejectedCount & "</td></tr>")
                    tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Failed</th><td style='padding: 5px;'>" & failedCount & "</td></tr>")
                End If
                tableContent.AppendLine("</table>")
                tableContent.AppendLine("<p>See Sigma EMS &gt; Operation &gt; Stage Revert Request &gt; My Requests for per-serial detail.</p>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending stage revert request closed email: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function sendStageRevertRequestReassignedMail(ByVal newApproverEmail As String, ByVal requestId As Integer,
                                                           ByVal requestedByDisplay As String, ByVal reassignedByDisplay As String) As Boolean
        Try
            Using mm As New MailMessage()
                mm.From = New MailAddress("itadmin@centumelectronics.com")
                mm.To.Add(newApproverEmail)
                mm.Bcc.Add("sigmasupport@centumelectronics.com")

                mm.Subject = "Stage Revert Request #" & requestId & " reassigned to you"

                Dim tableContent As New StringBuilder()
                tableContent.AppendLine("<p>A stage revert request has been reassigned to you in Sigma EMS (Operation &gt; Stage Revert Request &gt; Pending Approvals).</p>")
                tableContent.AppendLine("<table border='1' style='border-collapse: collapse;'>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Request #</th><td style='padding: 5px;'>" & requestId & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Requested By</th><td style='padding: 5px;'>" & requestedByDisplay & "</td></tr>")
                tableContent.AppendLine("<tr><th style='text-align:left;padding: 5px; background-color: #f2f2f2;'>Reassigned By</th><td style='padding: 5px;'>" & reassignedByDisplay & "</td></tr>")
                tableContent.AppendLine("</table>")

                mm.IsBodyHtml = True
                mm.Body = tableContent.ToString()

                Using smtp As New SmtpClient("automail.centum.in", 25)
                    smtp.UseDefaultCredentials = False
                    smtp.Send(mm)
                End Using
            End Using
            Return True
        Catch ex As Exception
            Console.WriteLine("Error sending stage revert request reassigned email: " & ex.Message)
            Return False
        End Try
    End Function

End Class
