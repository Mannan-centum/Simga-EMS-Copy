<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormHitachiOrderDetails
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
        Me.AdvancedDataGridView1 = New Zuby.ADGV.AdvancedDataGridView()
        Me.LblOrder = New System.Windows.Forms.Label()
        Me.TxtOrder = New System.Windows.Forms.TextBox()
        Me.LblSerial = New System.Windows.Forms.Label()
        Me.TxtSerialNo = New System.Windows.Forms.TextBox()
        Me.LblIdent = New System.Windows.Forms.Label()
        Me.TxtAbbIdentNo = New System.Windows.Forms.TextBox()
        Me.BtnSave = New System.Windows.Forms.Button()
        Me.BtnBulkUpload = New System.Windows.Forms.Button()
        Me.BtnDownloadTemplate = New System.Windows.Forms.Button()
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AdvancedDataGridView1
        '
        Me.AdvancedDataGridView1.AllowUserToAddRows = False
        Me.AdvancedDataGridView1.AllowUserToDeleteRows = False
        Me.AdvancedDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AdvancedDataGridView1.FilterAndSortEnabled = True
        Me.AdvancedDataGridView1.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.Location = New System.Drawing.Point(21, 180)
        Me.AdvancedDataGridView1.MaxFilterButtonImageHeight = 23
        Me.AdvancedDataGridView1.Name = "AdvancedDataGridView1"
        Me.AdvancedDataGridView1.ReadOnly = True
        Me.AdvancedDataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.AdvancedDataGridView1.Size = New System.Drawing.Size(760, 300)
        Me.AdvancedDataGridView1.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.TabIndex = 7
        '
        'LblOrder
        '
        Me.LblOrder.AutoSize = True
        Me.LblOrder.Location = New System.Drawing.Point(21, 28)
        Me.LblOrder.Name = "LblOrder"
        Me.LblOrder.Size = New System.Drawing.Size(35, 13)
        Me.LblOrder.TabIndex = 0
        Me.LblOrder.Text = "Order"
        '
        'TxtOrder
        '
        Me.TxtOrder.Location = New System.Drawing.Point(140, 25)
        Me.TxtOrder.Name = "TxtOrder"
        Me.TxtOrder.Size = New System.Drawing.Size(220, 20)
        Me.TxtOrder.TabIndex = 1
        '
        'LblSerial
        '
        Me.LblSerial.AutoSize = True
        Me.LblSerial.Location = New System.Drawing.Point(21, 63)
        Me.LblSerial.Name = "LblSerial"
        Me.LblSerial.Size = New System.Drawing.Size(50, 13)
        Me.LblSerial.TabIndex = 2
        Me.LblSerial.Text = "Serial No"
        '
        'TxtSerialNo
        '
        Me.TxtSerialNo.Location = New System.Drawing.Point(140, 60)
        Me.TxtSerialNo.Name = "TxtSerialNo"
        Me.TxtSerialNo.Size = New System.Drawing.Size(220, 20)
        Me.TxtSerialNo.TabIndex = 3
        '
        'LblIdent
        '
        Me.LblIdent.AutoSize = True
        Me.LblIdent.Location = New System.Drawing.Point(21, 98)
        Me.LblIdent.Name = "LblIdent"
        Me.LblIdent.Size = New System.Drawing.Size(70, 13)
        Me.LblIdent.TabIndex = 4
        Me.LblIdent.Text = "ABB Ident No"
        '
        'TxtAbbIdentNo
        '
        Me.TxtAbbIdentNo.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TxtAbbIdentNo.Location = New System.Drawing.Point(140, 95)
        Me.TxtAbbIdentNo.Name = "TxtAbbIdentNo"
        Me.TxtAbbIdentNo.ReadOnly = True
        Me.TxtAbbIdentNo.Size = New System.Drawing.Size(220, 20)
        Me.TxtAbbIdentNo.TabIndex = 5
        '
        'BtnSave
        '
        Me.BtnSave.Location = New System.Drawing.Point(140, 130)
        Me.BtnSave.Name = "BtnSave"
        Me.BtnSave.Size = New System.Drawing.Size(100, 30)
        Me.BtnSave.TabIndex = 6
        Me.BtnSave.Text = "Save"
        Me.BtnSave.UseVisualStyleBackColor = True
        '
        'BtnBulkUpload
        '
        Me.BtnBulkUpload.Location = New System.Drawing.Point(260, 130)
        Me.BtnBulkUpload.Name = "BtnBulkUpload"
        Me.BtnBulkUpload.Size = New System.Drawing.Size(120, 30)
        Me.BtnBulkUpload.TabIndex = 8
        Me.BtnBulkUpload.Text = "Bulk Upload"
        Me.BtnBulkUpload.UseVisualStyleBackColor = True
        '
        'BtnDownloadTemplate
        '
        Me.BtnDownloadTemplate.Location = New System.Drawing.Point(390, 130)
        Me.BtnDownloadTemplate.Name = "BtnDownloadTemplate"
        Me.BtnDownloadTemplate.Size = New System.Drawing.Size(140, 30)
        Me.BtnDownloadTemplate.TabIndex = 9
        Me.BtnDownloadTemplate.Text = "Download Template"
        Me.BtnDownloadTemplate.UseVisualStyleBackColor = True
        '
        'FormHitachiOrderDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(821, 506)
        Me.Controls.Add(Me.BtnDownloadTemplate)
        Me.Controls.Add(Me.BtnBulkUpload)
        Me.Controls.Add(Me.BtnSave)
        Me.Controls.Add(Me.TxtAbbIdentNo)
        Me.Controls.Add(Me.LblIdent)
        Me.Controls.Add(Me.TxtSerialNo)
        Me.Controls.Add(Me.LblSerial)
        Me.Controls.Add(Me.TxtOrder)
        Me.Controls.Add(Me.LblOrder)
        Me.Controls.Add(Me.AdvancedDataGridView1)
        Me.Name = "FormHitachiOrderDetails"
        Me.Text = "FormHitachiOrderDetails"
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AdvancedDataGridView1 As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents LblOrder As System.Windows.Forms.Label
    Friend WithEvents TxtOrder As System.Windows.Forms.TextBox
    Friend WithEvents LblSerial As System.Windows.Forms.Label
    Friend WithEvents TxtSerialNo As System.Windows.Forms.TextBox
    Friend WithEvents LblIdent As System.Windows.Forms.Label
    Friend WithEvents TxtAbbIdentNo As System.Windows.Forms.TextBox
    Friend WithEvents BtnSave As System.Windows.Forms.Button
    Friend WithEvents BtnBulkUpload As System.Windows.Forms.Button
    Friend WithEvents BtnDownloadTemplate As System.Windows.Forms.Button
End Class
