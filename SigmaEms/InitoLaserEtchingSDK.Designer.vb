<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InitoLaserEtchingSDK
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtValidate = New System.Windows.Forms.TextBox()
        Me.lblPending = New System.Windows.Forms.Label()
        Me.TxtBaseCoverScan = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblBaseCoverInfo = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.lblSelectedProduct = New System.Windows.Forms.Label()
        Me.lblSdkStatus = New System.Windows.Forms.Label()
        Me.btnMark = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(232, 268)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(329, 20)
        Me.Label2.TabIndex = 43
        Me.Label2.Text = "Scan Etched Code Below For Validation"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TxtValidate
        '
        Me.TxtValidate.Location = New System.Drawing.Point(228, 303)
        Me.TxtValidate.Name = "TxtValidate"
        Me.TxtValidate.Size = New System.Drawing.Size(337, 20)
        Me.TxtValidate.TabIndex = 44
        '
        'lblPending
        '
        Me.lblPending.AutoSize = True
        Me.lblPending.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPending.Location = New System.Drawing.Point(12, 421)
        Me.lblPending.Name = "lblPending"
        Me.lblPending.Size = New System.Drawing.Size(84, 20)
        Me.lblPending.TabIndex = 45
        Me.lblPending.Text = "Pending :"
        '
        'TxtBaseCoverScan
        '
        Me.TxtBaseCoverScan.Location = New System.Drawing.Point(228, 170)
        Me.TxtBaseCoverScan.Name = "TxtBaseCoverScan"
        Me.TxtBaseCoverScan.Size = New System.Drawing.Size(337, 20)
        Me.TxtBaseCoverScan.TabIndex = 47
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(232, 135)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(332, 20)
        Me.Label1.TabIndex = 46
        Me.Label1.Text = "Scan A Valid Base Cover Serial Number."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblBaseCoverInfo
        '
        Me.lblBaseCoverInfo.AutoSize = True
        Me.lblBaseCoverInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblBaseCoverInfo.Location = New System.Drawing.Point(12, 390)
        Me.lblBaseCoverInfo.Name = "lblBaseCoverInfo"
        Me.lblBaseCoverInfo.Size = New System.Drawing.Size(84, 20)
        Me.lblBaseCoverInfo.TabIndex = 48
        Me.lblBaseCoverInfo.Text = "Pending :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.Location = New System.Drawing.Point(191, 41)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(127, 20)
        Me.Label3.TabIndex = 49
        Me.Label3.Text = "Select Product"
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"IN1NG000-001 | IWR DEVICE BOX ASSEMBLY", "IN1NG000-021_D | IWR BOX BUILD", "IN1NG000-020_A | KIT BOX - IWR (DUAL E3G-PDG)", "IN1NG000-031_A | KIT BOX - IWR (DUAL BETA LH)", "IN1NG000-037_A | IWR RETAIL KIT (DUAL E3G-PDG)", "IN1NG000-038_A | IWR RETAIL KIT (DUAL BETA-LH)"})
        Me.ComboBox1.Location = New System.Drawing.Point(324, 40)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(273, 21)
        Me.ComboBox1.TabIndex = 50
        '
        'lblSelectedProduct
        '
        Me.lblSelectedProduct.AutoSize = False
        Me.lblSelectedProduct.BackColor = System.Drawing.Color.DarkOrange
        Me.lblSelectedProduct.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelectedProduct.ForeColor = System.Drawing.Color.White
        Me.lblSelectedProduct.Location = New System.Drawing.Point(12, 75)
        Me.lblSelectedProduct.Name = "lblSelectedProduct"
        Me.lblSelectedProduct.Size = New System.Drawing.Size(776, 42)
        Me.lblSelectedProduct.TabIndex = 51
        Me.lblSelectedProduct.Text = "No product selected — please choose from the dropdown above"
        Me.lblSelectedProduct.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSdkStatus
        '
        Me.lblSdkStatus.AutoSize = False
        Me.lblSdkStatus.BackColor = System.Drawing.Color.Gainsboro
        Me.lblSdkStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblSdkStatus.Location = New System.Drawing.Point(12, 200)
        Me.lblSdkStatus.Name = "lblSdkStatus"
        Me.lblSdkStatus.Size = New System.Drawing.Size(200, 60)
        Me.lblSdkStatus.TabIndex = 52
        Me.lblSdkStatus.Text = "SDK: not initialised"
        Me.lblSdkStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnMark
        '
        Me.btnMark.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnMark.Location = New System.Drawing.Point(595, 195)
        Me.btnMark.Name = "btnMark"
        Me.btnMark.Size = New System.Drawing.Size(193, 65)
        Me.btnMark.TabIndex = 53
        Me.btnMark.Text = "Re-Mark Current"
        Me.btnMark.UseVisualStyleBackColor = True
        Me.btnMark.Enabled = False
        '
        'InitoLaserEtchingSDK
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnMark)
        Me.Controls.Add(Me.lblSdkStatus)
        Me.Controls.Add(Me.lblSelectedProduct)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblBaseCoverInfo)
        Me.Controls.Add(Me.TxtBaseCoverScan)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblPending)
        Me.Controls.Add(Me.TxtValidate)
        Me.Controls.Add(Me.Label2)
        Me.Name = "InitoLaserEtchingSDK"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inito Laser Etching (SDK)"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents TxtValidate As TextBox
    Friend WithEvents lblPending As Label
    Friend WithEvents TxtBaseCoverScan As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblBaseCoverInfo As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents lblSelectedProduct As Label
    Friend WithEvents lblSdkStatus As Label
    Friend WithEvents btnMark As Button
End Class
