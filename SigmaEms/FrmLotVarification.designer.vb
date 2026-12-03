<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLotVerification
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLotVerification))
        Me.txtWoRef = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtTransactionNumber = New System.Windows.Forms.TextBox()
        Me.btnStartVal = New System.Windows.Forms.Button()
        Me.VarifiedCPNdgv = New System.Windows.Forms.DataGridView()
        Me.CPN = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LotCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Scnstr = New System.Windows.Forms.TextBox()
        Me.lblqtyvard = New System.Windows.Forms.Label()
        CType(Me.VarifiedCPNdgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtWoRef
        '
        Me.txtWoRef.Location = New System.Drawing.Point(133, 12)
        Me.txtWoRef.Name = "txtWoRef"
        Me.txtWoRef.Size = New System.Drawing.Size(115, 20)
        Me.txtWoRef.TabIndex = 0
        Me.txtWoRef.UseWaitCursor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Work Order Reference"
        Me.Label1.UseWaitCursor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(273, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Transaction Number"
        Me.Label2.UseWaitCursor = True
        '
        'txtTransactionNumber
        '
        Me.txtTransactionNumber.Location = New System.Drawing.Point(382, 12)
        Me.txtTransactionNumber.Name = "txtTransactionNumber"
        Me.txtTransactionNumber.Size = New System.Drawing.Size(115, 20)
        Me.txtTransactionNumber.TabIndex = 2
        Me.txtTransactionNumber.UseWaitCursor = True
        '
        'btnStartVal
        '
        Me.btnStartVal.Location = New System.Drawing.Point(546, 10)
        Me.btnStartVal.Name = "btnStartVal"
        Me.btnStartVal.Size = New System.Drawing.Size(142, 23)
        Me.btnStartVal.TabIndex = 4
        Me.btnStartVal.Text = "Start Validation"
        Me.btnStartVal.UseVisualStyleBackColor = True
        Me.btnStartVal.UseWaitCursor = True
        '
        'VarifiedCPNdgv
        '
        Me.VarifiedCPNdgv.AllowUserToAddRows = False
        Me.VarifiedCPNdgv.AllowUserToDeleteRows = False
        Me.VarifiedCPNdgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.VarifiedCPNdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.VarifiedCPNdgv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CPN, Me.LotCode})
        Me.VarifiedCPNdgv.Location = New System.Drawing.Point(15, 87)
        Me.VarifiedCPNdgv.Name = "VarifiedCPNdgv"
        Me.VarifiedCPNdgv.ReadOnly = True
        Me.VarifiedCPNdgv.Size = New System.Drawing.Size(773, 351)
        Me.VarifiedCPNdgv.TabIndex = 5
        Me.VarifiedCPNdgv.UseWaitCursor = True
        '
        'CPN
        '
        Me.CPN.HeaderText = "CPN"
        Me.CPN.Name = "CPN"
        Me.CPN.ReadOnly = True
        '
        'LotCode
        '
        Me.LotCode.HeaderText = "Lot Code"
        Me.LotCode.Name = "LotCode"
        Me.LotCode.ReadOnly = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 71)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(104, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Verified Components"
        Me.Label3.UseWaitCursor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(95, 41)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(32, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Scan"
        Me.Label4.UseWaitCursor = True
        '
        'Scnstr
        '
        Me.Scnstr.Location = New System.Drawing.Point(133, 38)
        Me.Scnstr.Name = "Scnstr"
        Me.Scnstr.ReadOnly = True
        Me.Scnstr.Size = New System.Drawing.Size(364, 20)
        Me.Scnstr.TabIndex = 7
        Me.Scnstr.UseWaitCursor = True
        '
        'lblqtyvard
        '
        Me.lblqtyvard.AutoSize = True
        Me.lblqtyvard.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.25!)
        Me.lblqtyvard.ForeColor = System.Drawing.Color.ForestGreen
        Me.lblqtyvard.Location = New System.Drawing.Point(12, 444)
        Me.lblqtyvard.Name = "lblqtyvard"
        Me.lblqtyvard.Size = New System.Drawing.Size(0, 29)
        Me.lblqtyvard.TabIndex = 9
        Me.lblqtyvard.UseWaitCursor = True
        '
        'FrmLotVerification
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 482)
        Me.Controls.Add(Me.lblqtyvard)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Scnstr)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.VarifiedCPNdgv)
        Me.Controls.Add(Me.btnStartVal)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtTransactionNumber)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtWoRef)
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmLotVerification"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lot Verification"
        Me.UseWaitCursor = True
        CType(Me.VarifiedCPNdgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtWoRef As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTransactionNumber As TextBox
    Friend WithEvents btnStartVal As Button
    Friend WithEvents VarifiedCPNdgv As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Scnstr As TextBox
    Friend WithEvents CPN As DataGridViewTextBoxColumn
    Friend WithEvents LotCode As DataGridViewTextBoxColumn
    Friend WithEvents lblqtyvard As Label
End Class
