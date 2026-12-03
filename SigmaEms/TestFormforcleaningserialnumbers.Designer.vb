<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TestFormforcleaningserialnumbers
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
        Me.txtserialnumber = New System.Windows.Forms.TextBox()
        Me.btngetdata = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtserialnumber
        '
        Me.txtserialnumber.Location = New System.Drawing.Point(12, 41)
        Me.txtserialnumber.Name = "txtserialnumber"
        Me.txtserialnumber.Size = New System.Drawing.Size(320, 20)
        Me.txtserialnumber.TabIndex = 0
        '
        'btngetdata
        '
        Me.btngetdata.Location = New System.Drawing.Point(609, 41)
        Me.btngetdata.Name = "btngetdata"
        Me.btngetdata.Size = New System.Drawing.Size(112, 23)
        Me.btngetdata.TabIndex = 1
        Me.btngetdata.Text = "Get Data"
        Me.btngetdata.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 91)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(864, 407)
        Me.DataGridView1.TabIndex = 2
        '
        'TestFormforcleaningserialnumbers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(994, 595)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btngetdata)
        Me.Controls.Add(Me.txtserialnumber)
        Me.Name = "TestFormforcleaningserialnumbers"
        Me.Text = "TestFormforcleaningserialnumbers"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtserialnumber As TextBox
    Friend WithEvents btngetdata As Button
    Friend WithEvents DataGridView1 As DataGridView
End Class
