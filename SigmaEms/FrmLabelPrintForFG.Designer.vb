<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLabelPrintForFG
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.ComboBoxPrinters = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBoxSerialNumber = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBoxProductCode = New System.Windows.Forms.TextBox()
        Me.DataSetPPC = New SigmaEms.DataSetPPC()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LabelPrinterName = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.txtLabelPath = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.RadioButtonPrintingSetup = New System.Windows.Forms.RadioButton()
        Me.RadioButtonContinuesPrinting = New System.Windows.Forms.RadioButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ComboBoxLabelArtWorks = New System.Windows.Forms.ComboBox()
        Me.LabelsListForAProductCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label5 = New System.Windows.Forms.Label()
        Me.LabelsListForAProductCodeTableAdapter = New SigmaEms.DataSetPPCTableAdapters.LabelsListForAProductCodeTableAdapter()
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.LabelsListForAProductCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ComboBoxPrinters
        '
        Me.ComboBoxPrinters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxPrinters.FormattingEnabled = True
        Me.ComboBoxPrinters.Location = New System.Drawing.Point(98, 69)
        Me.ComboBoxPrinters.Name = "ComboBoxPrinters"
        Me.ComboBoxPrinters.Size = New System.Drawing.Size(178, 21)
        Me.ComboBoxPrinters.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(50, 72)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Printers"
        '
        'TextBoxSerialNumber
        '
        Me.TextBoxSerialNumber.Location = New System.Drawing.Point(118, 237)
        Me.TextBoxSerialNumber.Name = "TextBoxSerialNumber"
        Me.TextBoxSerialNumber.Size = New System.Drawing.Size(178, 20)
        Me.TextBoxSerialNumber.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(39, 240)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(73, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Serial Number"
        '
        'TextBoxProductCode
        '
        Me.TextBoxProductCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBoxProductCode.Location = New System.Drawing.Point(421, 14)
        Me.TextBoxProductCode.Name = "TextBoxProductCode"
        Me.TextBoxProductCode.ReadOnly = True
        Me.TextBoxProductCode.Size = New System.Drawing.Size(250, 20)
        Me.TextBoxProductCode.TabIndex = 7
        '
        'DataSetPPC
        '
        Me.DataSetPPC.DataSetName = "DataSetPPC"
        Me.DataSetPPC.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(343, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 13)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "Product Code"
        '
        'LabelPrinterName
        '
        Me.LabelPrinterName.AutoSize = True
        Me.LabelPrinterName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelPrinterName.Location = New System.Drawing.Point(334, 358)
        Me.LabelPrinterName.Name = "LabelPrinterName"
        Me.LabelPrinterName.Size = New System.Drawing.Size(48, 13)
        Me.LabelPrinterName.TabIndex = 60
        Me.LabelPrinterName.Text = "Printer:"
        '
        'PictureBox1
        '
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(345, 160)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(326, 185)
        Me.PictureBox1.TabIndex = 58
        Me.PictureBox1.TabStop = False
        '
        'txtLabelPath
        '
        Me.txtLabelPath.Location = New System.Drawing.Point(81, 115)
        Me.txtLabelPath.Name = "txtLabelPath"
        Me.txtLabelPath.ReadOnly = True
        Me.txtLabelPath.Size = New System.Drawing.Size(590, 20)
        Me.txtLabelPath.TabIndex = 62
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(17, 118)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 13)
        Me.Label4.TabIndex = 61
        Me.Label4.Text = "Label Path"
        '
        'RadioButtonPrintingSetup
        '
        Me.RadioButtonPrintingSetup.AutoSize = True
        Me.RadioButtonPrintingSetup.Location = New System.Drawing.Point(22, 15)
        Me.RadioButtonPrintingSetup.Name = "RadioButtonPrintingSetup"
        Me.RadioButtonPrintingSetup.Size = New System.Drawing.Size(91, 17)
        Me.RadioButtonPrintingSetup.TabIndex = 66
        Me.RadioButtonPrintingSetup.TabStop = True
        Me.RadioButtonPrintingSetup.Text = "Printing Setup"
        Me.RadioButtonPrintingSetup.UseVisualStyleBackColor = True
        '
        'RadioButtonContinuesPrinting
        '
        Me.RadioButtonContinuesPrinting.AutoSize = True
        Me.RadioButtonContinuesPrinting.Location = New System.Drawing.Point(166, 15)
        Me.RadioButtonContinuesPrinting.Name = "RadioButtonContinuesPrinting"
        Me.RadioButtonContinuesPrinting.Size = New System.Drawing.Size(110, 17)
        Me.RadioButtonContinuesPrinting.TabIndex = 67
        Me.RadioButtonContinuesPrinting.TabStop = True
        Me.RadioButtonContinuesPrinting.Text = "Continues Printing"
        Me.RadioButtonContinuesPrinting.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ComboBoxLabelArtWorks)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.ComboBoxPrinters)
        Me.Panel1.Controls.Add(Me.RadioButtonContinuesPrinting)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.RadioButtonPrintingSetup)
        Me.Panel1.Controls.Add(Me.TextBoxSerialNumber)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.TextBoxProductCode)
        Me.Panel1.Controls.Add(Me.txtLabelPath)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.LabelPrinterName)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(694, 380)
        Me.Panel1.TabIndex = 68
        '
        'ComboBoxLabelArtWorks
        '
        Me.ComboBoxLabelArtWorks.DataSource = Me.LabelsListForAProductCodeBindingSource
        Me.ComboBoxLabelArtWorks.DisplayMember = "LabelArtWorkName"
        Me.ComboBoxLabelArtWorks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxLabelArtWorks.FormattingEnabled = True
        Me.ComboBoxLabelArtWorks.Location = New System.Drawing.Point(435, 64)
        Me.ComboBoxLabelArtWorks.Name = "ComboBoxLabelArtWorks"
        Me.ComboBoxLabelArtWorks.Size = New System.Drawing.Size(236, 21)
        Me.ComboBoxLabelArtWorks.TabIndex = 69
        Me.ComboBoxLabelArtWorks.ValueMember = "LabelArtWorkName"
        '
        'LabelsListForAProductCodeBindingSource
        '
        Me.LabelsListForAProductCodeBindingSource.DataMember = "LabelsListForAProductCode"
        Me.LabelsListForAProductCodeBindingSource.DataSource = Me.DataSetPPC
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(351, 67)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(78, 13)
        Me.Label5.TabIndex = 70
        Me.Label5.Text = "Label Art Work"
        '
        'LabelsListForAProductCodeTableAdapter
        '
        Me.LabelsListForAProductCodeTableAdapter.ClearBeforeFill = True
        '
        'FrmLabelPrintForFG
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(718, 403)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FrmLabelPrintForFG"
        Me.Text = "FrmLabelPrintForFG"
        CType(Me.DataSetPPC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.LabelsListForAProductCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ComboBoxPrinters As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBoxSerialNumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBoxProductCode As TextBox
    Friend WithEvents DataSetPPC As DataSetPPC
    Friend WithEvents Label3 As Label
    Friend WithEvents LabelPrinterName As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtLabelPath As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents RadioButtonPrintingSetup As RadioButton
    Friend WithEvents RadioButtonContinuesPrinting As RadioButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents ComboBoxLabelArtWorks As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents LabelsListForAProductCodeBindingSource As BindingSource
    Friend WithEvents LabelsListForAProductCodeTableAdapter As DataSetPPCTableAdapters.LabelsListForAProductCodeTableAdapter
End Class
