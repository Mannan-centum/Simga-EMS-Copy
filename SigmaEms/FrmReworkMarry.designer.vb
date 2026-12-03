<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmReworkMarry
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtDefectslno = New System.Windows.Forms.TextBox()
        Me.txtNewslno = New System.Windows.Forms.TextBox()
        Me.btnSaveRemarry = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 36)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(162, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Defective Board Serial Number : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 79)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "New Board Serial Number : "
        '
        'txtDefectslno
        '
        Me.txtDefectslno.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtDefectslno.Location = New System.Drawing.Point(192, 33)
        Me.txtDefectslno.Name = "txtDefectslno"
        Me.txtDefectslno.Size = New System.Drawing.Size(192, 20)
        Me.txtDefectslno.TabIndex = 2
        '
        'txtNewslno
        '
        Me.txtNewslno.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtNewslno.Location = New System.Drawing.Point(192, 76)
        Me.txtNewslno.Name = "txtNewslno"
        Me.txtNewslno.Size = New System.Drawing.Size(192, 20)
        Me.txtNewslno.TabIndex = 3
        '
        'btnSaveRemarry
        '
        Me.btnSaveRemarry.Location = New System.Drawing.Point(408, 74)
        Me.btnSaveRemarry.Name = "btnSaveRemarry"
        Me.btnSaveRemarry.Size = New System.Drawing.Size(75, 23)
        Me.btnSaveRemarry.TabIndex = 4
        Me.btnSaveRemarry.Text = "Save"
        Me.btnSaveRemarry.UseVisualStyleBackColor = True
        '
        'FrmReworkMarry
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(507, 134)
        Me.Controls.Add(Me.btnSaveRemarry)
        Me.Controls.Add(Me.txtNewslno)
        Me.Controls.Add(Me.txtDefectslno)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FrmReworkMarry"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Rework Marry"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtDefectslno As TextBox
    Friend WithEvents txtNewslno As TextBox
    Friend WithEvents btnSaveRemarry As Button
End Class
