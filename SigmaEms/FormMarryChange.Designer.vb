<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMarryChange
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMarryChange))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtParentsn = New System.Windows.Forms.TextBox()
        Me.txtwrongsn = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtnewsn = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.BtnUpdate = New System.Windows.Forms.Button()
        Me.PnlBulkUpload = New System.Windows.Forms.Panel()
        Me.LblTemplate = New System.Windows.Forms.Label()
        Me.BtnDownloadTemplate = New System.Windows.Forms.Button()
        Me.BtnBulkUpload = New System.Windows.Forms.Button()
        Me.BtnBrowse = New System.Windows.Forms.Button()
        Me.txtBulkFile = New System.Windows.Forms.TextBox()
        Me.LblSelectedFile = New System.Windows.Forms.Label()
        Me.LblBulkSection = New System.Windows.Forms.Label()
        Me.PnlBulkUpload.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(107, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Parent Serial Number"
        '
        'txtParentsn
        '
        Me.txtParentsn.Location = New System.Drawing.Point(142, 16)
        Me.txtParentsn.Name = "txtParentsn"
        Me.txtParentsn.Size = New System.Drawing.Size(236, 20)
        Me.txtParentsn.TabIndex = 1
        '
        'txtwrongsn
        '
        Me.txtwrongsn.Location = New System.Drawing.Point(142, 42)
        Me.txtwrongsn.Name = "txtwrongsn"
        Me.txtwrongsn.Size = New System.Drawing.Size(236, 20)
        Me.txtwrongsn.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 45)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(124, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Serial Number to change"
        '
        'txtnewsn
        '
        Me.txtnewsn.Location = New System.Drawing.Point(142, 68)
        Me.txtnewsn.Name = "txtnewsn"
        Me.txtnewsn.Size = New System.Drawing.Size(236, 20)
        Me.txtnewsn.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 71)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "New Serial Number"
        '
        'BtnUpdate
        '
        Me.BtnUpdate.Location = New System.Drawing.Point(160, 101)
        Me.BtnUpdate.Name = "BtnUpdate"
        Me.BtnUpdate.Size = New System.Drawing.Size(75, 23)
        Me.BtnUpdate.TabIndex = 6
        Me.BtnUpdate.Text = "Update"
        Me.BtnUpdate.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.BtnUpdate.UseVisualStyleBackColor = True
        '
        'PnlBulkUpload
        '
        Me.PnlBulkUpload.BackColor = System.Drawing.Color.Transparent
        Me.PnlBulkUpload.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PnlBulkUpload.Controls.Add(Me.LblTemplate)
        Me.PnlBulkUpload.Controls.Add(Me.BtnDownloadTemplate)
        Me.PnlBulkUpload.Controls.Add(Me.BtnBulkUpload)
        Me.PnlBulkUpload.Controls.Add(Me.BtnBrowse)
        Me.PnlBulkUpload.Controls.Add(Me.txtBulkFile)
        Me.PnlBulkUpload.Controls.Add(Me.LblSelectedFile)
        Me.PnlBulkUpload.Controls.Add(Me.LblBulkSection)
        Me.PnlBulkUpload.Location = New System.Drawing.Point(0, 130)
        Me.PnlBulkUpload.Name = "PnlBulkUpload"
        Me.PnlBulkUpload.Size = New System.Drawing.Size(408, 160)
        Me.PnlBulkUpload.TabIndex = 7
        '
        'LblBulkSection
        '
        Me.LblBulkSection.AutoSize = True
        Me.LblBulkSection.BackColor = System.Drawing.Color.Transparent
        Me.LblBulkSection.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblBulkSection.Location = New System.Drawing.Point(10, 9)
        Me.LblBulkSection.Name = "LblBulkSection"
        Me.LblBulkSection.Size = New System.Drawing.Size(139, 25)
        Me.LblBulkSection.TabIndex = 0
        Me.LblBulkSection.Text = "Bulk Upload"
        '
        'LblTemplate
        '
        Me.LblTemplate.AutoSize = True
        Me.LblTemplate.BackColor = System.Drawing.Color.Transparent
        Me.LblTemplate.Location = New System.Drawing.Point(12, 43)
        Me.LblTemplate.Name = "LblTemplate"
        Me.LblTemplate.Size = New System.Drawing.Size(54, 13)
        Me.LblTemplate.TabIndex = 5
        Me.LblTemplate.Text = "Template"
        '
        'BtnDownloadTemplate
        '
        Me.BtnDownloadTemplate.Location = New System.Drawing.Point(83, 39)
        Me.BtnDownloadTemplate.Name = "BtnDownloadTemplate"
        Me.BtnDownloadTemplate.Size = New System.Drawing.Size(105, 23)
        Me.BtnDownloadTemplate.TabIndex = 6
        Me.BtnDownloadTemplate.Text = "Download"
        Me.BtnDownloadTemplate.UseVisualStyleBackColor = True
        '
        'LblSelectedFile
        '
        Me.LblSelectedFile.AutoSize = True
        Me.LblSelectedFile.BackColor = System.Drawing.Color.Transparent
        Me.LblSelectedFile.Location = New System.Drawing.Point(12, 78)
        Me.LblSelectedFile.Name = "LblSelectedFile"
        Me.LblSelectedFile.Size = New System.Drawing.Size(65, 13)
        Me.LblSelectedFile.TabIndex = 1
        Me.LblSelectedFile.Text = "Selected file"
        '
        'txtBulkFile
        '
        Me.txtBulkFile.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.txtBulkFile.ForeColor = System.Drawing.SystemColors.Menu
        Me.txtBulkFile.Location = New System.Drawing.Point(83, 75)
        Me.txtBulkFile.Name = "txtBulkFile"
        Me.txtBulkFile.ReadOnly = True
        Me.txtBulkFile.Size = New System.Drawing.Size(293, 20)
        Me.txtBulkFile.TabIndex = 2
        '
        'BtnBrowse
        '
        Me.BtnBrowse.BackColor = System.Drawing.Color.Khaki
        Me.BtnBrowse.Location = New System.Drawing.Point(83, 101)
        Me.BtnBrowse.Name = "BtnBrowse"
        Me.BtnBrowse.Size = New System.Drawing.Size(94, 23)
        Me.BtnBrowse.TabIndex = 3
        Me.BtnBrowse.Text = "Browse..."
        Me.BtnBrowse.UseVisualStyleBackColor = False
        '
        'BtnBulkUpload
        '
        Me.BtnBulkUpload.BackColor = System.Drawing.Color.LawnGreen
        Me.BtnBulkUpload.Location = New System.Drawing.Point(271, 101)
        Me.BtnBulkUpload.Name = "BtnBulkUpload"
        Me.BtnBulkUpload.Size = New System.Drawing.Size(105, 23)
        Me.BtnBulkUpload.TabIndex = 4
        Me.BtnBulkUpload.Text = "Upload"
        Me.BtnBulkUpload.UseVisualStyleBackColor = False
        '
        'FormMarryChange
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(408, 302)
        Me.Controls.Add(Me.PnlBulkUpload)
        Me.Controls.Add(Me.BtnUpdate)
        Me.Controls.Add(Me.txtnewsn)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtwrongsn)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtParentsn)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormMarryChange"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Marry Change"
        Me.PnlBulkUpload.ResumeLayout(False)
        Me.PnlBulkUpload.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtParentsn As TextBox
    Friend WithEvents txtwrongsn As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtnewsn As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnUpdate As Button
    Friend WithEvents PnlBulkUpload As Panel
    Friend WithEvents LblBulkSection As Label
    Friend WithEvents LblTemplate As Label
    Friend WithEvents BtnDownloadTemplate As Button
    Friend WithEvents LblSelectedFile As Label
    Friend WithEvents txtBulkFile As TextBox
    Friend WithEvents BtnBrowse As Button
    Friend WithEvents BtnBulkUpload As Button
End Class
