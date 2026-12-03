<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<Global.System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726")> _
Partial Class FrmLoginForm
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
    Friend WithEvents LogoPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents UsernameLabel As System.Windows.Forms.Label
    Friend WithEvents PasswordLabel As System.Windows.Forms.Label
    Friend WithEvents UsernameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PasswordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OK As System.Windows.Forms.Button
    Friend WithEvents Cancel As System.Windows.Forms.Button

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLoginForm))
        Me.LogoPictureBox = New System.Windows.Forms.PictureBox()
        Me.UsernameLabel = New System.Windows.Forms.Label()
        Me.PasswordLabel = New System.Windows.Forms.Label()
        Me.UsernameTextBox = New System.Windows.Forms.TextBox()
        Me.PasswordTextBox = New System.Windows.Forms.TextBox()
        Me.OK = New System.Windows.Forms.Button()
        Me.Cancel = New System.Windows.Forms.Button()
        Me.LnkLabelReports = New System.Windows.Forms.LinkLabel()
        Me.LnkLabelWebReports = New System.Windows.Forms.LinkLabel()
        Me.chkSelectStage = New System.Windows.Forms.CheckBox()
        Me.cmbAuthorisedStages = New System.Windows.Forms.ComboBox()
        Me.AuthorisedStagesForAUserBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetMaster = New SigmaEms.DataSetMaster()
        Me.AuthorisedStagesForAUserTableAdapter = New SigmaEms.DataSetMasterTableAdapters.AuthorisedStagesForAUserTableAdapter()
        CType(Me.LogoPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuthorisedStagesForAUserBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LogoPictureBox
        '
        Me.LogoPictureBox.Image = CType(resources.GetObject("LogoPictureBox.Image"), System.Drawing.Image)
        Me.LogoPictureBox.Location = New System.Drawing.Point(0, 0)
        Me.LogoPictureBox.Name = "LogoPictureBox"
        Me.LogoPictureBox.Size = New System.Drawing.Size(453, 264)
        Me.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.LogoPictureBox.TabIndex = 0
        Me.LogoPictureBox.TabStop = False
        '
        'UsernameLabel
        '
        Me.UsernameLabel.Location = New System.Drawing.Point(174, 13)
        Me.UsernameLabel.Name = "UsernameLabel"
        Me.UsernameLabel.Size = New System.Drawing.Size(204, 23)
        Me.UsernameLabel.TabIndex = 0
        Me.UsernameLabel.Text = "&User name"
        Me.UsernameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PasswordLabel
        '
        Me.PasswordLabel.Location = New System.Drawing.Point(174, 66)
        Me.PasswordLabel.Name = "PasswordLabel"
        Me.PasswordLabel.Size = New System.Drawing.Size(203, 23)
        Me.PasswordLabel.TabIndex = 2
        Me.PasswordLabel.Text = "&Password"
        Me.PasswordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'UsernameTextBox
        '
        Me.UsernameTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.UsernameTextBox.Location = New System.Drawing.Point(175, 39)
        Me.UsernameTextBox.Name = "UsernameTextBox"
        Me.UsernameTextBox.Size = New System.Drawing.Size(252, 20)
        Me.UsernameTextBox.TabIndex = 1
        '
        'PasswordTextBox
        '
        Me.PasswordTextBox.Location = New System.Drawing.Point(175, 92)
        Me.PasswordTextBox.Name = "PasswordTextBox"
        Me.PasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox.Size = New System.Drawing.Size(251, 20)
        Me.PasswordTextBox.TabIndex = 2
        '
        'OK
        '
        Me.OK.Location = New System.Drawing.Point(175, 197)
        Me.OK.Name = "OK"
        Me.OK.Size = New System.Drawing.Size(81, 23)
        Me.OK.TabIndex = 5
        Me.OK.TabStop = False
        Me.OK.Text = "&OK"
        '
        'Cancel
        '
        Me.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel.Location = New System.Drawing.Point(344, 197)
        Me.Cancel.Name = "Cancel"
        Me.Cancel.Size = New System.Drawing.Size(83, 23)
        Me.Cancel.TabIndex = 6
        Me.Cancel.TabStop = False
        Me.Cancel.Text = "&Cancel"
        '
        'LnkLabelReports
        '
        Me.LnkLabelReports.AutoSize = True
        Me.LnkLabelReports.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LnkLabelReports.Location = New System.Drawing.Point(174, 234)
        Me.LnkLabelReports.Name = "LnkLabelReports"
        Me.LnkLabelReports.Size = New System.Drawing.Size(50, 15)
        Me.LnkLabelReports.TabIndex = 9
        Me.LnkLabelReports.TabStop = True
        Me.LnkLabelReports.Text = "Reports"
        '
        'LnkLabelWebReports
        '
        Me.LnkLabelWebReports.AutoSize = True
        Me.LnkLabelWebReports.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LnkLabelWebReports.Location = New System.Drawing.Point(349, 234)
        Me.LnkLabelWebReports.Name = "LnkLabelWebReports"
        Me.LnkLabelWebReports.Size = New System.Drawing.Size(78, 15)
        Me.LnkLabelWebReports.TabIndex = 10
        Me.LnkLabelWebReports.TabStop = True
        Me.LnkLabelWebReports.Text = "Web Reports"
        '
        'chkSelectStage
        '
        Me.chkSelectStage.AutoSize = True
        Me.chkSelectStage.Location = New System.Drawing.Point(177, 128)
        Me.chkSelectStage.Name = "chkSelectStage"
        Me.chkSelectStage.Size = New System.Drawing.Size(74, 17)
        Me.chkSelectStage.TabIndex = 3
        Me.chkSelectStage.Text = "Stage Out"
        Me.chkSelectStage.UseVisualStyleBackColor = True
        '
        'cmbAuthorisedStages
        '
        Me.cmbAuthorisedStages.DataSource = Me.AuthorisedStagesForAUserBindingSource
        Me.cmbAuthorisedStages.DisplayMember = "Stage"
        Me.cmbAuthorisedStages.DropDownHeight = 108
        Me.cmbAuthorisedStages.FormattingEnabled = True
        Me.cmbAuthorisedStages.IntegralHeight = False
        Me.cmbAuthorisedStages.Location = New System.Drawing.Point(177, 151)
        Me.cmbAuthorisedStages.Name = "cmbAuthorisedStages"
        Me.cmbAuthorisedStages.Size = New System.Drawing.Size(249, 21)
        Me.cmbAuthorisedStages.TabIndex = 4
        Me.cmbAuthorisedStages.ValueMember = "Stage"
        '
        'AuthorisedStagesForAUserBindingSource
        '
        Me.AuthorisedStagesForAUserBindingSource.DataMember = "AuthorisedStagesForAUser"
        Me.AuthorisedStagesForAUserBindingSource.DataSource = Me.DataSetMaster
        '
        'DataSetMaster
        '
        Me.DataSetMaster.DataSetName = "DataSetMaster"
        Me.DataSetMaster.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AuthorisedStagesForAUserTableAdapter
        '
        Me.AuthorisedStagesForAUserTableAdapter.ClearBeforeFill = True
        '
        'FrmLoginForm
        '
        Me.AcceptButton = Me.OK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.Cancel
        Me.ClientSize = New System.Drawing.Size(452, 263)
        Me.Controls.Add(Me.cmbAuthorisedStages)
        Me.Controls.Add(Me.chkSelectStage)
        Me.Controls.Add(Me.LnkLabelWebReports)
        Me.Controls.Add(Me.LnkLabelReports)
        Me.Controls.Add(Me.Cancel)
        Me.Controls.Add(Me.OK)
        Me.Controls.Add(Me.PasswordTextBox)
        Me.Controls.Add(Me.UsernameTextBox)
        Me.Controls.Add(Me.PasswordLabel)
        Me.Controls.Add(Me.UsernameLabel)
        Me.Controls.Add(Me.LogoPictureBox)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmLoginForm"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login"
        CType(Me.LogoPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuthorisedStagesForAUserBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LnkLabelReports As System.Windows.Forms.LinkLabel
    Friend WithEvents LnkLabelWebReports As System.Windows.Forms.LinkLabel
    Friend WithEvents chkSelectStage As System.Windows.Forms.CheckBox
    Friend WithEvents cmbAuthorisedStages As System.Windows.Forms.ComboBox
    Friend WithEvents AuthorisedStagesForAUserBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DataSetMaster As SigmaEms.DataSetMaster
    Friend WithEvents AuthorisedStagesForAUserTableAdapter As SigmaEms.DataSetMasterTableAdapters.AuthorisedStagesForAUserTableAdapter

End Class
