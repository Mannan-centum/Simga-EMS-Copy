<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPpRunVerify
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCompPartNb = New System.Windows.Forms.TextBox()
        Me.txtFeederPos = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LabelOkNotOk = New System.Windows.Forms.Label()
        Me.LabelQtyVerified = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(30, 54)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(126, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Component Part Number:"
        '
        'txtCompPartNb
        '
        Me.txtCompPartNb.Location = New System.Drawing.Point(162, 51)
        Me.txtCompPartNb.Name = "txtCompPartNb"
        Me.txtCompPartNb.Size = New System.Drawing.Size(321, 20)
        Me.txtCompPartNb.TabIndex = 1
        '
        'txtFeederPos
        '
        Me.txtFeederPos.Location = New System.Drawing.Point(162, 104)
        Me.txtFeederPos.Name = "txtFeederPos"
        Me.txtFeederPos.Size = New System.Drawing.Size(97, 20)
        Me.txtFeederPos.TabIndex = 3
        Me.txtFeederPos.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(70, 107)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Loaded Position:"
        Me.Label2.Visible = False
        '
        'LabelOkNotOk
        '
        Me.LabelOkNotOk.AutoSize = True
        Me.LabelOkNotOk.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelOkNotOk.Location = New System.Drawing.Point(440, 84)
        Me.LabelOkNotOk.Name = "LabelOkNotOk"
        Me.LabelOkNotOk.Size = New System.Drawing.Size(43, 13)
        Me.LabelOkNotOk.TabIndex = 4
        Me.LabelOkNotOk.Text = "Result"
        '
        'LabelQtyVerified
        '
        Me.LabelQtyVerified.AutoSize = True
        Me.LabelQtyVerified.Location = New System.Drawing.Point(296, 84)
        Me.LabelQtyVerified.Name = "LabelQtyVerified"
        Me.LabelQtyVerified.Size = New System.Drawing.Size(23, 13)
        Me.LabelQtyVerified.TabIndex = 5
        Me.LabelQtyVerified.Text = "Qty"
        '
        'FrmPpRunVerify
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(525, 136)
        Me.Controls.Add(Me.LabelQtyVerified)
        Me.Controls.Add(Me.LabelOkNotOk)
        Me.Controls.Add(Me.txtFeederPos)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtCompPartNb)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FrmPpRunVerify"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SMT Loading Verification"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCompPartNb As System.Windows.Forms.TextBox
    Friend WithEvents txtFeederPos As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents LabelOkNotOk As System.Windows.Forms.Label
    Friend WithEvents LabelQtyVerified As System.Windows.Forms.Label
End Class
