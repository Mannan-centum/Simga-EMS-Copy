Public Class FrmLabelPrint

    'Dim NiceApp As New NiceLabel6WR.NiceApp
    'Dim NiceLabel As New NiceLabel6WR.NiceLabel
    Dim SigmaDataHandler As New SigmaDataHandler
    'Private ReadOnly _labelFolderPath As String = "\\centumdbs\Labels\"
    Private ReadOnly _labelFolderPath As String = "\\centumfileshare.file.core.windows.net\emsfs\Labels\"
    Dim filterText As String = String.Empty

    Private Sub FrmLabelPrint_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        CloseLabel()

        SigmaDataHandler.CloseConnection()

        'If Not (NiceApp Is Nothing) Then
        '    NiceApp.Quit()
        'End If

    End Sub

    Private Sub FrmLabelPrint_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        For Each printer In Printing.PrinterSettings.InstalledPrinters
            cmbPrinters.Items.Add(printer)
        Next

        SigmaDataHandler.OpenConnection()

        Me.WorkOrderTableAdapter.Fill(Me.DataSetPPC.WorkOrder)

        If currentUserDbRoles.Contains("Sig_LabelReprint") Then
            btnPrintSelectedSlNbs.Enabled = True
        Else
            btnPrintSelectedSlNbs.Enabled = False
        End If

    End Sub

    Private Sub WorkOrderDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderDataGridView.CellEnter

        Dim currentColumn As DataGridViewColumn = WorkOrderDataGridView.CurrentCell.OwningColumn
        filterLabel.Text = "Filter by " & currentColumn.DataPropertyName.ToString

        Me.WorkOrderSerialNosTableAdapter.Fill(Me.DataSetPPC.WorkOrderSerialNos, CInt(WorkOrderDataGridView.CurrentRow.Cells("WorkOrderID").Value))
        Me.LabelWoSlNbs.Text = WorkOrderDataGridView.CurrentRow.Cells("WorkOrderNumber").Value

        CloseLabel()

        Me.LabelsListForAProductCodeTableAdapter.Fill(Me.DataSetPPC.LabelsListForAProductCode,
                                                      WorkOrderDataGridView.CurrentRow.Cells("ProductCode").Value)
        If LabelsListForAProductCodeDataGridView.RowCount = 0 Then
            Me.txtLabelPath.Text = ""
            'Else
            '    Me.txtLabelPath.Text = labelFolder & LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value
        End If

        'Update serial number printing info
        Dim slNbInfo As String = ""
        Dim dgvSl As DataGridView = Me.WorkOrderSerialNosDataGridView

        slNbInfo = slNbInfo & "From : " & dgvSl.Rows(0).Cells("SerialNumber").Value & vbCrLf
        slNbInfo = slNbInfo & "To    : " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("SerialNumber").Value & vbCrLf & vbCrLf

        If IsDBNull(dgvSl.Rows(0).Cells("PanelNumber").Value) Then
            'dont show panel number info
        Else
            slNbInfo = slNbInfo & "Panel No." & vbCrLf
            Select Case WorkOrderDataGridView.CurrentRow.Cells("ProductType").Value
                Case "PCBA (1 Sided)"
                    slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value
                Case "PCBA (2 Sided)"
                    slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "-T  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value & "-T" & vbCrLf
                    slNbInfo = slNbInfo & "From: " & dgvSl.Rows(0).Cells("PanelNumber").Value & "-B  To: " & dgvSl.Rows(dgvSl.RowCount - 1).Cells("PanelNumber").Value & "-B" & vbCrLf
            End Select
        End If

        txtSlNbInfo.Text = slNbInfo
    End Sub


    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        Dim bs As New BindingSource
        bs = Me.WorkOrderBindingSource
        Dim dgv As DataGridView = Me.WorkOrderDataGridView
        If dgv.RowCount = 0 Then Exit Sub

        Dim col As DataGridViewColumn = dgv.CurrentCell.OwningColumn

        If filterText.Length = 0 Then
            filterText = "("
        Else
            filterText = filterText & " AND ("
        End If

        Dim splitArr() As String = Split(txtFilter.Text, ";")
        For i = 0 To UBound(splitArr)
            'For i = 0 To splitArr.Length-1
            If col.ValueType.ToString.Contains("String") Then
                filterText = filterText & col.DataPropertyName.ToString & " LIKE '%" & splitArr(i) & "%' OR "
            Else
                filterText = filterText & col.DataPropertyName.ToString & " = " & splitArr(i) & " OR "
            End If
        Next
        filterText = filterText.Remove(filterText.Length - 4) & ")"

        Logger.WriteEntry("Filter string => " & filterText)

        bs.Filter = filterText
        Me.Refresh()
        If dgv.RowCount > 0 Then
            dgv.CurrentCell = dgv(col.Index, 0)
        End If
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        Dim bs As New BindingSource
        bs = Me.WorkOrderBindingSource
        bs.RemoveFilter()
        filterText = ""
        txtFilter.Text = ""
        Me.Refresh()
    End Sub

    Private Sub btnPreviewLabel_Click(sender As Object, e As EventArgs) Handles btnPreviewLabel.Click
        CloseLabel() 'Close previously opened label

        If Not System.IO.File.Exists(txtLabelPath.Text) Then
            MsgBox("Label file not found" & vbCrLf & vbCrLf & txtLabelPath.Text, MsgBoxStyle.Information)
        Else
            Dim Successful As Boolean
            Dim ErrorM As String

            For Each row As DataGridViewRow In WorkOrderSerialNosDataGridView.Rows 'Select the first un-printed label to preview
                Dim slNb As String = row.Cells("SerialNumber").Value
                Dim artWork As String = LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value
                If SigmaDataHandler.isLabelPrinted(artWork, slNb) = True Then
                    addMessage("Serial number '" & slNb & "' already printed for art work '" & artWork & "'")
                Else
                    row.Cells("SelectForPrinting").Value = True
                    Exit For
                End If
            Next

            'WorkOrderSerialNosDataGridView.Rows(0).Cells("SelectForPrinting").Value = True 'Select the top label to preview
            saveWoSlNbs()

            'NiceLabel = NiceApp.LabelOpenEx(txtLabelPath.Text) 'Open label
            'Dim valVar As New NiceLabel6WR.WRVar
            'valVar = NiceLabel.Variables.FindByName("WorkOrderID")
            'valVar.SetValue(WorkOrderDataGridView.CurrentRow.Cells("WorkOrderID").Value)

            If Not PictureBox1.Image Is Nothing Then
                PictureBox1.Image.Dispose()
            End If
            'Dim PreviewFileName As String = Strings.Left(txtLabelPath.Text, Len(txtLabelPath.Text) - 4) & ".bmp"
            Dim filePathArr() As String = Split(txtLabelPath.Text, "\")
            Dim PreviewFileName As String = Replace(filePathArr(UBound(filePathArr)), ".lbl", ".bmp")
            PreviewFileName = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & PreviewFileName

            'ErrorM = NiceApp.ErrorMessage
            'Successful = NiceLabel.GetLabelPreview(PreviewFileName, PictureBox1.Width, PictureBox1.Height)
            If Successful Then
                PictureBox1.Image = System.Drawing.Image.FromFile(PreviewFileName)
                PictureBox1.Visible = True
            End If
        End If

    End Sub

    Private Sub CloseLabel()
        'If Not NiceLabel Is Nothing Then
        '    NiceLabel.Free()
        '    NiceLabel = Nothing
        'End If
        If Not PictureBox1.Image Is Nothing Then
            PictureBox1.Image.Dispose()
        End If
    End Sub

    Private Sub btnPrintAllSerialNbs_Click(sender As Object, e As EventArgs) Handles btnPrintAllSerialNbs.Click
        'If NiceLabel Is Nothing Then
        '    MsgBox("Preview the label before printing", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'Dim valVar As New NiceLabel6WR.WRVar
        'valVar = NiceLabel.Variables.FindByName("WorkOrderID")
        'valVar.SetValue(WorkOrderDataGridView.CurrentRow.Cells("WorkOrderID").Value)

        Dim labelPrintQty As Long = 0
        'Check if the serial number is printed already
        For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows
            row.Cells("SelectForPrinting").Value = False
            Dim slNb As String = row.Cells("SerialNumber").Value
            Dim artWork As String = LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value
            If SigmaDataHandler.isLabelPrinted(artWork, slNb) = True Then
                addMessage("Serial number '" & slNb & "' already printed for art work '" & artWork & "'")
            Else
                row.Cells("SelectForPrinting").Value = True
                labelPrintQty = labelPrintQty + 1
            End If
        Next

        If labelPrintQty = 0 Then
            Exit Sub
        End If

        ''myLabelIntf.PrinterName = myLabelIntf.PrinterName
        'NiceLabel.PrinterName = cmbPrinters.Text
        'LabelPrinterName.Text = "Printer: " & NiceLabel.PrinterName

        If MsgBox(labelPrintQty & " serial numbers will be printed. Are you sure?", vbYesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then
            saveWoSlNbs()
            For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows
                If row.Cells("SelectForPrinting").Value = True Then
                    SigmaDataHandler.appendPrintedLabel(CLng(WorkOrderDataGridView.CurrentRow.Cells("WorkOrderID").Value),
                                             LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value,
                                             row.Cells("SerialNumber").Value)
                End If
            Next
            'myLabelIntf.PrinterName = "CutePDF Writer"
            'NiceLabel.Print(Me.WorkOrderSerialNosDataGridView.Rows.Count)
        End If

        For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows
            row.Cells("SelectForPrinting").Value = False
        Next
        saveWoSlNbs()

    End Sub

    Private Sub saveWoSlNbs()
        Me.WorkOrderSerialNosBindingSource.EndEdit()
        Me.WorkOrderSerialNosTableAdapter.Update(Me.DataSetPPC.WorkOrderSerialNos)
    End Sub

    'Private Sub btnPrintTop_Click(sender As Object, e As EventArgs) Handles btnPrintTop.Click
    '    Dim dgvSl As DataGridView = Me.WorkOrderSerialNosDataGridView
    '    If dgvSl.RowCount < CLng(txtLabelCount.Text) Then
    '        txtLabelCount.Text = dgvSl.RowCount
    '    End If
    '    For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows
    '        row.Cells("SelectForPrinting").Value = False
    '    Next
    '    For i = 0 To CLng(txtLabelCount.Text) - 1
    '        dgvSl.Rows(i).Cells("SelectForPrinting").Value = True
    '    Next

    '    'myLabelIntf.PrinterName = myLabelIntf.PrinterName
    '    myLabelIntf.PrinterName = cmbPrinters.Text

    '    LabelPrinterName.Text = "Printer: " & myLabelIntf.PrinterName

    '    If MsgBox(txtLabelCount.Text & " serial numbers will be printed. Are you sure?", vbYesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then
    '        saveWoSlNbs()
    '        myLabelIntf.Print(CLng(txtLabelCount.Text))
    '    End If
    'End Sub

    Private Sub btnPrintDummy_Click(sender As Object, e As EventArgs) Handles btnPrintDummy.Click

        Dim actualSlNb As String = WorkOrderSerialNosDataGridView.Rows(0).Cells("SerialNumber").Value
        Dim actualSlNbChrs() As Char = actualSlNb.ToCharArray
        Dim dummySlNb As String = ""

        For i = 0 To UBound(actualSlNbChrs)
            'For i = 0 To actualSlNbChrs.Length - 1
            If IsNumeric(actualSlNbChrs(i)) Then
                dummySlNb = dummySlNb & actualSlNbChrs(i)
            Else
                dummySlNb = dummySlNb & "X"
            End If
        Next

        'Dim valVar As New NiceLabel6WR.WRVar
        'valVar = NiceLabel.Variables.FindByName("WorkOrderID")
        'valVar.SetValue("99")

        'NiceLabel.PrinterName = cmbPrinters.Text
        'LabelPrinterName.Text = "Printer: " & NiceLabel.PrinterName

        'If MsgBox(txtLabelCount.Text & " dummy labels will be printed. Are you sure?", vbYesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then
        '    SigmaDataHandler.updateDummyWoSlNb(dummySlNb)
        '    NiceLabel.Print(CLng(txtLabelCount.Text))
        '    SigmaDataHandler.resetDummyWoSlNb()
        'End If

    End Sub

    Private Sub addMessage(ByVal messageTxt As String)
        msgListBox.Items.Add(messageTxt)
        msgListBox.SelectedIndex = (msgListBox.Items.Count) - 1 'show the last info in the list
    End Sub

    Private Sub WorkOrderSerialNosDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles WorkOrderSerialNosDataGridView.CellEndEdit
        If Not currentUserDbRoles.Contains("Sig_LabelReprint") Then
            Dim dgv As DataGridView = Me.WorkOrderSerialNosDataGridView
            If dgv.CurrentCell.OwningColumn.Name = "SelectForPrinting" Then
                Dim slNb As String = dgv.CurrentRow.Cells("SerialNumber").Value
                If LabelsListForAProductCodeDataGridView.RowCount = 0 Then Exit Sub
                Dim artWork As String = TryCast(LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value, String)
                If artWork Is Nothing Then artWork = ""
                If artWork.Length > 0 Then
                    If SigmaDataHandler.isLabelPrinted(artWork, slNb) = True Then
                        addMessage("Serial number '" & slNb & "' already printed for art work '" & artWork & "'")
                        dgv.CurrentRow.Cells("SelectForPrinting").Value = False
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub btnPrintSelectedSlNbs_Click(sender As Object, e As EventArgs) Handles btnPrintSelectedSlNbs.Click
        'If NiceLabel Is Nothing Then
        '    MsgBox("Preview the label before printing", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'Dim valVar As New NiceLabel6WR.WRVar
        'valVar = NiceLabel.Variables.FindByName("WorkOrderID")
        'valVar.SetValue(WorkOrderDataGridView.CurrentRow.Cells("WorkOrderID").Value)

        Dim labelPrintQty As Long = 0
        For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows
            If row.Cells("SelectForPrinting").Value = True Then
                labelPrintQty = labelPrintQty + 1
            End If
        Next

        If labelPrintQty = 0 Then
            addMessage("No serial numbers selected for printing")
            Exit Sub
        End If

        'NiceLabel.PrinterName = cmbPrinters.Text
        'LabelPrinterName.Text = "Printer: " & NiceLabel.PrinterName

        If MsgBox(labelPrintQty & " serial numbers will be printed. Are you sure?", vbYesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then
            saveWoSlNbs()
            For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows

                ''''''''''''''''''
                Dim slNb As String = row.Cells("SerialNumber").Value
                Dim artWork As String = LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value

                If SigmaDataHandler.isLabelPrinted(artWork, slNb) = True Then
                    addMessage("Serial number '" & slNb & "' already printed for art work '" & artWork & "'")
                Else

                    If row.Cells("SelectForPrinting").Value = True Then
                        SigmaDataHandler.appendPrintedLabel(CLng(WorkOrderDataGridView.CurrentRow.Cells("WorkOrderID").Value),
                                                 LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value,
                                                 row.Cells("SerialNumber").Value)
                    End If

                End If

                ''''''''''''
            Next
            'myLabelIntf.PrinterName = "CutePDF Writer"
            'NiceLabel.Print(labelPrintQty)
        End If

        For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows
            row.Cells("SelectForPrinting").Value = False
        Next
        saveWoSlNbs()

    End Sub

    Private Sub btnUncheckAll_Click(sender As Object, e As EventArgs) Handles btnUncheckAll.Click
        For Each row As DataGridViewRow In Me.WorkOrderSerialNosDataGridView.Rows
            row.Cells("SelectForPrinting").Value = False
        Next
    End Sub

    Private Sub LabelsListForAProductCodeDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles LabelsListForAProductCodeDataGridView.CellEnter
        'Me.txtLabelPath.Text = _labelFolderPath & LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value
    End Sub

    Private Sub LabelsListForAProductCodeDataGridView_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles LabelsListForAProductCodeDataGridView.CellMouseClick
        If LabelsListForAProductCodeDataGridView.CurrentRow IsNot Nothing Then
            'txtLabelPath.Text = ""
            Dim ScannedPartno = InputBox("Scan the data Matrix", "Scan the data Matrix")

            'For Each row As DataGridViewRow In Me.LabelsListForAProductCodeDataGridView.Rows

            Dim lblpartno As String = LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelPartNumber").Value

            If Not ScannedPartno = lblpartno Then
                txtLabelPath.Text = ""
                MsgBox("Scanned label part number is not matching with product label.")
                Exit Sub
            End If
            'Next
            Me.txtLabelPath.Text = _labelFolderPath & LabelsListForAProductCodeDataGridView.CurrentRow.Cells("LabelArtWorkName").Value
        End If
    End Sub

End Class