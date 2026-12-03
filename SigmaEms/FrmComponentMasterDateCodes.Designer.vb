<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmComponentMasterDateCodes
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
        Me.DataGridViewDateCodesAndExpiry = New System.Windows.Forms.DataGridView()
        Me.TextBoxDateCode = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBoxConcessionNumber = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TextBoxRemarks = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.DateTimePickerExpiryDate = New System.Windows.Forms.DateTimePicker()
        Me.TextBoxCPN = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.ButtonExtendShelfLife = New System.Windows.Forms.Button()
        Me.Cmbproductlist = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtProject = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        CType(Me.DataGridViewDateCodesAndExpiry, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridViewDateCodesAndExpiry
        '
        Me.DataGridViewDateCodesAndExpiry.AllowUserToAddRows = False
        Me.DataGridViewDateCodesAndExpiry.AllowUserToDeleteRows = False
        Me.DataGridViewDateCodesAndExpiry.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridViewDateCodesAndExpiry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewDateCodesAndExpiry.Location = New System.Drawing.Point(12, 129)
        Me.DataGridViewDateCodesAndExpiry.Name = "DataGridViewDateCodesAndExpiry"
        Me.DataGridViewDateCodesAndExpiry.ReadOnly = True
        Me.DataGridViewDateCodesAndExpiry.Size = New System.Drawing.Size(792, 429)
        Me.DataGridViewDateCodesAndExpiry.TabIndex = 0
        '
        'TextBoxDateCode
        '
        Me.TextBoxDateCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxDateCode.Location = New System.Drawing.Point(411, 27)
        Me.TextBoxDateCode.Name = "TextBoxDateCode"
        Me.TextBoxDateCode.Size = New System.Drawing.Size(145, 20)
        Me.TextBoxDateCode.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(347, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Date Code"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 59)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Expiry Date"
        '
        'TextBoxConcessionNumber
        '
        Me.TextBoxConcessionNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxConcessionNumber.Location = New System.Drawing.Point(411, 56)
        Me.TextBoxConcessionNumber.Name = "TextBoxConcessionNumber"
        Me.TextBoxConcessionNumber.Size = New System.Drawing.Size(145, 20)
        Me.TextBoxConcessionNumber.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(277, 59)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(128, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Concession Note Number"
        '
        'TextBoxRemarks
        '
        Me.TextBoxRemarks.Location = New System.Drawing.Point(86, 82)
        Me.TextBoxRemarks.Name = "TextBoxRemarks"
        Me.TextBoxRemarks.Size = New System.Drawing.Size(470, 20)
        Me.TextBoxRemarks.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(31, 85)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Remarks"
        '
        'DateTimePickerExpiryDate
        '
        Me.DateTimePickerExpiryDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText
        Me.DateTimePickerExpiryDate.CalendarTitleForeColor = System.Drawing.Color.DarkRed
        Me.DateTimePickerExpiryDate.CalendarTrailingForeColor = System.Drawing.SystemColors.Desktop
        Me.DateTimePickerExpiryDate.Checked = False
        Me.DateTimePickerExpiryDate.CustomFormat = "dd MMM yyyy"
        Me.DateTimePickerExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePickerExpiryDate.Location = New System.Drawing.Point(86, 56)
        Me.DateTimePickerExpiryDate.Name = "DateTimePickerExpiryDate"
        Me.DateTimePickerExpiryDate.ShowCheckBox = True
        Me.DateTimePickerExpiryDate.Size = New System.Drawing.Size(145, 20)
        Me.DateTimePickerExpiryDate.TabIndex = 11
        '
        'TextBoxCPN
        '
        Me.TextBoxCPN.Location = New System.Drawing.Point(86, 27)
        Me.TextBoxCPN.Name = "TextBoxCPN"
        Me.TextBoxCPN.ReadOnly = True
        Me.TextBoxCPN.Size = New System.Drawing.Size(145, 20)
        Me.TextBoxCPN.TabIndex = 13
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(51, 30)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(29, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "CPN"
        '
        'ButtonClear
        '
        Me.ButtonClear.Location = New System.Drawing.Point(698, 99)
        Me.ButtonClear.Name = "ButtonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(104, 23)
        Me.ButtonClear.TabIndex = 14
        Me.ButtonClear.Text = "Clear"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        'ButtonExtendShelfLife
        '
        Me.ButtonExtendShelfLife.Location = New System.Drawing.Point(588, 100)
        Me.ButtonExtendShelfLife.Name = "ButtonExtendShelfLife"
        Me.ButtonExtendShelfLife.Size = New System.Drawing.Size(104, 23)
        Me.ButtonExtendShelfLife.TabIndex = 15
        Me.ButtonExtendShelfLife.Text = "Extend Shelf Life"
        Me.ButtonExtendShelfLife.UseVisualStyleBackColor = True
        '
        'Cmbproductlist
        '
        Me.Cmbproductlist.FormattingEnabled = True
        Me.Cmbproductlist.Location = New System.Drawing.Point(642, 27)
        Me.Cmbproductlist.Name = "Cmbproductlist"
        Me.Cmbproductlist.Size = New System.Drawing.Size(160, 21)
        Me.Cmbproductlist.TabIndex = 20
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(562, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 13)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "Product List"
        '
        'txtProject
        '
        Me.txtProject.Location = New System.Drawing.Point(642, 54)
        Me.txtProject.Name = "txtProject"
        Me.txtProject.ReadOnly = True
        Me.txtProject.Size = New System.Drawing.Size(115, 20)
        Me.txtProject.TabIndex = 22
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(585, 59)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(40, 13)
        Me.Label7.TabIndex = 21
        Me.Label7.Text = "Project"
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(642, 80)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(113, 17)
        Me.CheckBox1.TabIndex = 23
        Me.CheckBox1.Text = "Extend For Project"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'FrmComponentMasterDateCodes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(816, 570)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.txtProject)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Cmbproductlist)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonExtendShelfLife)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.TextBoxCPN)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.DateTimePickerExpiryDate)
        Me.Controls.Add(Me.TextBoxRemarks)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.TextBoxConcessionNumber)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TextBoxDateCode)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DataGridViewDateCodesAndExpiry)
        Me.Name = "FrmComponentMasterDateCodes"
        Me.Text = "FrmComponentMasterDateCodes"
        CType(Me.DataGridViewDateCodesAndExpiry, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridViewDateCodesAndExpiry As DataGridView
    Friend WithEvents TextBoxDateCode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBoxConcessionNumber As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBoxRemarks As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents DateTimePickerExpiryDate As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents ButtonClear As Button
    Friend WithEvents ButtonExtendShelfLife As Button
    Public WithEvents TextBoxCPN As TextBox
    Friend WithEvents Cmbproductlist As ComboBox
    Friend WithEvents Label1 As Label
    Public WithEvents txtProject As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents CheckBox1 As CheckBox
End Class
