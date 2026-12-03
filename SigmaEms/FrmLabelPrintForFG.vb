Public Class FrmLabelPrintForFG

    Dim SigmaDataHandler As New SigmaDataHandler
    'Dim NiceApp As New NiceLabel6WR.NiceApp
    'Dim NiceLabel As New NiceLabel6WR.NiceLabel
    'Private ReadOnly _labelFolder As String = "\\centumdbs\Labels\"
    Private ReadOnly _labelFolder As String = "\\centumfileshare.file.core.windows.net\emsfs\Labels\"

    Private Sub FrmLabelPrintForFG_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        SigmaDataHandler.OpenConnection()

        For Each printer In Printing.PrinterSettings.InstalledPrinters
            ComboBoxPrinters.Items.Add(printer)
        Next

    End Sub

    Private Sub TextBoxProductCode_TextChanged(sender As Object, e As EventArgs) Handles TextBoxProductCode.TextChanged
        Me.LabelsListForAProductCodeTableAdapter.Fill(Me.DataSetPPC.LabelsListForAProductCode, TextBoxProductCode.Text)
        ComboBoxLabelArtWorks.SelectedIndex = -1
    End Sub

    Private Sub TextBoxSerialNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxSerialNumber.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBoxSerialNumber.Text = TextBoxSerialNumber.Text.Trim

            If RadioButtonContinuesPrinting.Checked = False And RadioButtonPrintingSetup.Checked = False Then
                MsgBox("Select the prinring option")
                TextBoxSerialNumber.Clear()
                Return
            End If

            If ComboBoxPrinters.SelectedIndex = -1 Then
                MsgBox("Select the printer")
                TextBoxSerialNumber.Clear()
                Return
            End If

            Dim wipStage = SigmaDataHandler.getWipStageForASerialNb(TextBoxSerialNumber.Text)

            If wipStage Is Nothing Then
                MsgBox("Serial Number Not Found")
                TextBoxSerialNumber.Clear()
                Return
            End If

            Dim productCode = SigmaDataHandler.getProductCodeForASerialNb(TextBoxSerialNumber.Text)

            If (productCode.StartsWith("A13") And wipStage.Substring(4) = "CUSTOMER LABEL PLACEMENT") Or (productCode.StartsWith("A13") And wipStage.Substring(4) = "FUNCTIONAL TEST") Or wipStage.Substring(4) = "PACK" Or currentUserDbRoles.Contains("Sig_LabelReprint") Then

                If TextBoxProductCode.Text.Trim.Length = 0 Then
                    TextBoxProductCode.Text = productCode
                ElseIf Not TextBoxProductCode.Text = productCode Then
                    If DialogResult.Yes = MessageBox.Show(String.Format("Current serial number Product Code does not match with the existing Product Code.{0}Do you want to change the product code?{0}Note : Label file will get reseted and you need to validate the label file before.", vbLf), "Sigma EMS", MessageBoxButtons.YesNo) Then
                        TextBoxProductCode.Text = productCode
                        RadioButtonPrintingSetup.Checked = True
                    Else
                        TextBoxSerialNumber.Clear()
                        Return
                    End If
                End If

                If ComboBoxLabelArtWorks.SelectedIndex = -1 Then
                    MsgBox("Select the proper art work")
                    TextBoxSerialNumber.Clear()
                    Return
                End If

                If RadioButtonPrintingSetup.Checked Then
                    GetLabelPreview()
                End If
                If RadioButtonContinuesPrinting.Checked Then
                    PrintLabel()
                End If

            ElseIf wipStage = "CLOSED" Then

                MsgBox(String.Format("Serial Number is Closed in Sigma"))
            Else
                MsgBox(String.Format("Serial Number is belongs to {0} wip stage", wipStage))
            End If

            TextBoxSerialNumber.Clear()
        End If

    End Sub

    Private Sub FrmLabelPrintForFG_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        SigmaDataHandler.CloseConnection()
        'NiceApp.Quit()
    End Sub

    Private Sub GetLabelPreview()
        'Dim NiceApp As New NiceLabel6WR.NiceApp
        'Dim NiceLabel As New NiceLabel6WR.NiceLabel
        Try

            If Not System.IO.File.Exists(txtLabelPath.Text) Then
                MsgBox("Label file not found" & vbCrLf & vbCrLf & txtLabelPath.Text, MsgBoxStyle.Information)
            Else
                'Dim ErrorM As String

                Dim labelArtWork As String = ComboBoxLabelArtWorks.SelectedValue
                Dim serialNumber As String = TextBoxSerialNumber.Text

                If currentUserDbRoles.Contains("Sig_LabelReprint") Then

                    'NiceLabel = NiceApp.LabelOpenEx(txtLabelPath.Text)
                    'NiceLabel.Variables.FindByName("SerialNumber").SetValue(serialNumber)

                    If Not PictureBox1.Image Is Nothing Then
                        PictureBox1.Image.Dispose()
                    End If

                    Dim fileName = Replace(txtLabelPath.Text.Substring(txtLabelPath.Text.LastIndexOf("\") + 1), ".lbl", ".bmp")

                    Dim PreviewFileName = String.Concat(My.Computer.FileSystem.SpecialDirectories.MyDocuments, "\", fileName)

                    'ErrorM = myNice.ErrorMessage

                    Try
                        'NiceLabel.GetLabelPreview(PreviewFileName, PictureBox1.Width, PictureBox1.Height)
                        'PictureBox1.Image = Image.FromFile(PreviewFileName)
                        'PictureBox1.Visible = True
                    Catch ex As Exception

                    End Try

                    Return
                End If

                If SigmaDataHandler.isLabelPrinted(labelArtWork, serialNumber) = True Or currentUserDbRoles.Contains("Sig_LabelReprint") Then
                    MsgBox(String.Format("Serial number {0} already printed for art work {1}", serialNumber, labelArtWork))
                Else

                    'NiceLabel = NiceApp.LabelOpenEx(txtLabelPath.Text)
                    'NiceLabel.Variables.FindByName("SerialNumber").SetValue(serialNumber)

                    If Not PictureBox1.Image Is Nothing Then
                        PictureBox1.Image.Dispose()
                    End If

                    Dim fileName = Replace(txtLabelPath.Text.Substring(txtLabelPath.Text.LastIndexOf("\") + 1), ".lbl", ".bmp")

                    Dim PreviewFileName = String.Concat(My.Computer.FileSystem.SpecialDirectories.MyDocuments, "\", fileName)

                    'ErrorM = myNice.ErrorMessage

                    Try
                        'NiceLabel.GetLabelPreview(PreviewFileName, PictureBox1.Width, PictureBox1.Height)
                        'PictureBox1.Image = Image.FromFile(PreviewFileName)
                        'PictureBox1.Visible = True
                    Catch ex As Exception

                    End Try

                End If
            End If
        Catch ex As Exception

        Finally
            'NiceLabel.Free()
            'NiceApp.Quit()
        End Try
        TextBoxSerialNumber.Clear()
    End Sub

    Private Sub ComboBoxPrinters_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxPrinters.SelectedIndexChanged
        LabelPrinterName.Text = String.Format("Printer: {0}", ComboBoxPrinters.Text)
    End Sub

    Private Sub PrintLabel()

        'Dim NiceApp As New NiceLabel6WR.NiceApp
        'Dim NiceLabel As New NiceLabel6WR.NiceLabel

        Try


            Dim serialNumber As String = TextBoxSerialNumber.Text
            Dim labelArtWork As String = ComboBoxLabelArtWorks.SelectedValue

            If currentUserDbRoles.Contains("Sig_LabelReprint") Then

                'NiceLabel = NiceApp.LabelOpenEx(txtLabelPath.Text)
                'NiceLabel.Variables.FindByName("SerialNumber").SetValue(serialNumber)

                'NiceLabel.PrinterName = ComboBoxPrinters.Text

                ''If TextBoxProductCode.Text.StartsWith("T05") Then
                ''myLabelIntf.Print(1)
                ''myLabelIntf.Print(1)
                ''Else
                'NiceLabel.Print(1)
                ''End If

                SigmaDataHandler.appendPrintedLabel(-1, labelArtWork, serialNumber)
                Return
            End If


            If SigmaDataHandler.isLabelPrinted(labelArtWork, serialNumber) = True Then
                MsgBox(String.Format("Serial number {0} already printed for art work {1}", serialNumber, labelArtWork))
            Else

                'NiceLabel = NiceApp.LabelOpenEx(txtLabelPath.Text)
                'NiceLabel.Variables.FindByName("SerialNumber").SetValue(serialNumber)

                'NiceLabel.PrinterName = ComboBoxPrinters.Text

                ''If TextBoxProductCode.Text.StartsWith("T05") Then
                ''myLabelIntf.Print(1)
                ''myLabelIntf.Print(1)
                ''Else
                'NiceLabel.Print(1)
                ''End If



                SigmaDataHandler.appendPrintedLabel(-1, labelArtWork, serialNumber)
            End If
        Catch ex As Exception

        Finally
            'NiceLabel.Free()
            'NiceApp.Quit()
        End Try
        TextBoxSerialNumber.Clear()
    End Sub


    Private Sub ComboBoxLabelArtWorks_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxLabelArtWorks.SelectedIndexChanged
        If Not ComboBoxLabelArtWorks.SelectedIndex = -1 Then
            txtLabelPath.Text = String.Concat(_labelFolder, ComboBoxLabelArtWorks.SelectedValue)
        End If
    End Sub

    Private Sub TextBoxSerialNumber_TextChanged(sender As Object, e As EventArgs) Handles TextBoxSerialNumber.TextChanged

    End Sub
End Class