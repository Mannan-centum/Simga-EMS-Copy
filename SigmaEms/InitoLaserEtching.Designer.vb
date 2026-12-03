<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InitoLaserEtching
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InitoLaserEtching))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtValidate = New System.Windows.Forms.TextBox()
        Me.lblPending = New System.Windows.Forms.Label()
        Me.TxtBaseCoverScan = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblBaseCoverInfo = New System.Windows.Forms.Label()
        Me.lblSelectedProduct = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(232, 203)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(329, 20)
        Me.Label2.TabIndex = 43
        Me.Label2.Text = "Scan Etched Code Below For Validation"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TxtValidate
        '
        Me.TxtValidate.Location = New System.Drawing.Point(228, 238)
        Me.TxtValidate.Name = "TxtValidate"
        Me.TxtValidate.Size = New System.Drawing.Size(337, 20)
        Me.TxtValidate.TabIndex = 44
        '
        'lblPending
        '
        Me.lblPending.AutoSize = True
        Me.lblPending.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPending.Location = New System.Drawing.Point(12, 421)
        Me.lblPending.Name = "lblPending"
        Me.lblPending.Size = New System.Drawing.Size(84, 20)
        Me.lblPending.TabIndex = 45
        Me.lblPending.Text = "Pending :"
        Me.lblPending.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.lblBaseCoverInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBaseCoverInfo.Location = New System.Drawing.Point(12, 390)
        Me.lblBaseCoverInfo.Name = "lblBaseCoverInfo"
        Me.lblBaseCoverInfo.Size = New System.Drawing.Size(84, 20)
        Me.lblBaseCoverInfo.TabIndex = 48
        Me.lblBaseCoverInfo.Text = "Pending :"
        Me.lblBaseCoverInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSelectedProduct
        '
        Me.lblSelectedProduct.BackColor = System.Drawing.Color.DarkOrange
        Me.lblSelectedProduct.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSelectedProduct.ForeColor = System.Drawing.Color.White
        Me.lblSelectedProduct.Location = New System.Drawing.Point(12, 75)
        Me.lblSelectedProduct.Name = "lblSelectedProduct"
        Me.lblSelectedProduct.Size = New System.Drawing.Size(776, 42)
        Me.lblSelectedProduct.TabIndex = 51
        Me.lblSelectedProduct.Text = "⚠  No product selected — please choose from the dropdown above"
        Me.lblSelectedProduct.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'InitoLaserEtching
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblSelectedProduct)
        Me.Controls.Add(Me.lblBaseCoverInfo)
        Me.Controls.Add(Me.TxtBaseCoverScan)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblPending)
        Me.Controls.Add(Me.TxtValidate)
        Me.Controls.Add(Me.Label2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "InitoLaserEtching"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inito Laser Etching"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtValidate As TextBox
    Friend WithEvents lblPending As Label
    Friend WithEvents TxtBaseCoverScan As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblBaseCoverInfo As Label
    Friend WithEvents lblSelectedProduct As Label
End Class
