Imports System.Data
Imports System.Linq
Imports ClosedXML.Excel

Public Class FrmCTBInput

    Private ReadOnly mySig As New SigmaDataHandler
    Private uploadedData As DataTable = Nothing

    Private Sub FrmCTBInput_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mySig.OpenConnection()
        uploadedData = mySig.GetCreditPlanData()
        dgvPreview.DataSource = uploadedData
        lblStatus.Text = uploadedData.Rows.Count & " row(s) currently stored."
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using openFileDialog As New OpenFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx"}
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                txtFilePath.Text = openFileDialog.FileName
                lblStatus.Text = ""
                Try
                    uploadedData = ReadCreditPlanExcel(openFileDialog.FileName)
                    dgvPreview.DataSource = uploadedData
                    lblStatus.Text = uploadedData.Rows.Count & " row(s) loaded from file. Review, then click Upload."
                Catch ex As Exception
                    uploadedData = Nothing
                    dgvPreview.DataSource = Nothing
                    MsgBox("Could not read file: " & ex.Message, MsgBoxStyle.Critical)
                End Try
            End If
        End Using
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        If uploadedData Is Nothing OrElse uploadedData.Rows.Count = 0 Then
            MsgBox("Browse and load an Excel file first.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim errMsg As String = ""
        Dim skipped As List(Of String) = Nothing
        If mySig.SaveCreditPlanData(uploadedData, currentUserName, errMsg, skipped) Then
            uploadedData = mySig.GetCreditPlanData()
            dgvPreview.DataSource = uploadedData
            Dim rowCount As Integer = uploadedData.Rows.Count
            lblStatus.Text = "Last upload: " & rowCount & " row(s) by " & currentUserName & " at " & DateTime.Now
            For Each s As String In skipped
                Logger.WriteEntry("Credit plan upload skipped: " & s)
            Next
            MsgBox("Data updated successfully.", MsgBoxStyle.Information)
        Else
            MsgBox("Upload failed: " & errMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    ' Maps by header text (case/space/punctuation-insensitive), not column position,
    ' so extra columns in the sheet (S.No, a Duplicate/lookup column, etc.) are
    ' ignored instead of shifting every field over.
    Private Function ReadCreditPlanExcel(filepath As String) As DataTable
        Dim dt As New DataTable()
        For Each colName In New String() {"Project", "FGItemNo", "FGItemDescription", "UnitPrice", "PlanQty", "PlanRevenue"}
            dt.Columns.Add(colName)
        Next

        Dim aliases As New Dictionary(Of String, String) From {
            {"PROJECT", "Project"},
            {"FGITEMNO", "FGItemNo"},
            {"FGITEMNUMBER", "FGItemNo"},
            {"FGITEMDESCRIPTION", "FGItemDescription"},
            {"UNITPRICE", "UnitPrice"},
            {"UP", "UnitPrice"},
            {"PLANQTY", "PlanQty"},
            {"PLANREVENUE", "PlanRevenue"},
            {"PLANREVENUE$", "PlanRevenue"}
        }

        Using workbook As New XLWorkbook(filepath)
            Dim worksheet = workbook.Worksheets.First()
            Dim headerRow = worksheet.FirstRowUsed()
            Dim rows = worksheet.RowsUsed().ToList()

            Dim colMap As New Dictionary(Of Integer, String)
            For Each cell In headerRow.Cells()
                Dim key As String = NormalizeHeader(cell.Value.ToString())
                If aliases.ContainsKey(key) Then
                    colMap(cell.Address.ColumnNumber) = aliases(key)
                End If
            Next

            For i = 1 To rows.Count - 1
                Dim dataRow = rows(i)
                Dim newRow = dt.NewRow()
                For Each kvp In colMap
                    newRow(kvp.Value) = dataRow.Cell(kvp.Key).Value.ToString()
                Next
                dt.Rows.Add(newRow)
            Next
        End Using

        Return dt
    End Function

    Private Function NormalizeHeader(text As String) As String
        Return New String(text.ToUpperInvariant().Where(AddressOf Char.IsLetterOrDigit).ToArray())
    End Function

    Private Sub btnDownloadTemplate_Click(sender As Object, e As EventArgs) Handles btnDownloadTemplate.Click
        Using saveFileDialog As New SaveFileDialog With {.Filter = "Excel Files (*.xlsx)|*.xlsx", .FileName = "CreditPlanTemplate.xlsx"}
            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                Try
                    Using workbook As New XLWorkbook()
                        Dim worksheet = workbook.Worksheets.Add("Credit Plan")
                        Dim headers As String() = {"Project", "FG Item No", "FG Item Description", "UP", "Plan Qty", "Plan Revenue $"}
                        For i = 0 To headers.Length - 1
                            worksheet.Cell(1, i + 1).Value = headers(i)
                        Next
                        worksheet.Row(1).Style.Font.Bold = True
                        worksheet.Columns().AdjustToContents()
                        workbook.SaveAs(saveFileDialog.FileName)
                    End Using
                    MsgBox("Template saved to " & saveFileDialog.FileName, MsgBoxStyle.Information)
                Catch ex As Exception
                    MsgBox("Could not save template: " & ex.Message, MsgBoxStyle.Critical)
                End Try
            End If
        End Using
    End Sub

End Class