<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInitoLogData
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.AdvancedDataGridView1 = New Zuby.ADGV.AdvancedDataGridView()
        Me.DateCol = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Time = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DUTNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DeviceID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SerialNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FLASHING = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NORMALMODEMAXCURRENT = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NORMALMODEMINCURRENT = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TESTMODEMAXIMUMCURRENT = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TESTMODEMINIMUMCURRENT = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LEDWHITETP8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Peak1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Base1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RTP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Peak2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Base2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RESULT = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TESTEDBY = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BtnLoad = New System.Windows.Forms.Button()
        Me.BtnBrows = New System.Windows.Forms.Button()
        Me.txtbulkpath = New System.Windows.Forms.TextBox()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AdvancedDataGridView1
        '
        Me.AdvancedDataGridView1.AllowUserToAddRows = False
        Me.AdvancedDataGridView1.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AdvancedDataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.AdvancedDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AdvancedDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DateCol, Me.Time, Me.DUTNumber, Me.DeviceID, Me.SerialNumber, Me.FLASHING, Me.NORMALMODEMAXCURRENT, Me.NORMALMODEMINCURRENT, Me.TESTMODEMAXIMUMCURRENT, Me.TESTMODEMINIMUMCURRENT, Me.LEDWHITETP8, Me.Peak1, Me.Base1, Me.RTP, Me.Peak2, Me.Base2, Me.RESULT, Me.TESTEDBY})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.AdvancedDataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.AdvancedDataGridView1.FilterAndSortEnabled = True
        Me.AdvancedDataGridView1.FilterStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.Location = New System.Drawing.Point(12, 107)
        Me.AdvancedDataGridView1.MaxFilterButtonImageHeight = 23
        Me.AdvancedDataGridView1.Name = "AdvancedDataGridView1"
        Me.AdvancedDataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AdvancedDataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.AdvancedDataGridView1.Size = New System.Drawing.Size(1056, 583)
        Me.AdvancedDataGridView1.SortStringChangedInvokeBeforeDatasourceUpdate = True
        Me.AdvancedDataGridView1.TabIndex = 0
        '
        'DateCol
        '
        Me.DateCol.HeaderText = "Date "
        Me.DateCol.MinimumWidth = 24
        Me.DateCol.Name = "DateCol"
        Me.DateCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Time
        '
        Me.Time.HeaderText = "Time"
        Me.Time.MinimumWidth = 24
        Me.Time.Name = "Time"
        Me.Time.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DUTNumber
        '
        Me.DUTNumber.HeaderText = "DUTNumber"
        Me.DUTNumber.MinimumWidth = 24
        Me.DUTNumber.Name = "DUTNumber"
        Me.DUTNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'DeviceID
        '
        Me.DeviceID.HeaderText = "Device ID"
        Me.DeviceID.MinimumWidth = 24
        Me.DeviceID.Name = "DeviceID"
        Me.DeviceID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'SerialNumber
        '
        Me.SerialNumber.HeaderText = "SerialNumber"
        Me.SerialNumber.MinimumWidth = 24
        Me.SerialNumber.Name = "SerialNumber"
        Me.SerialNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'FLASHING
        '
        Me.FLASHING.HeaderText = "FLASHING"
        Me.FLASHING.MinimumWidth = 24
        Me.FLASHING.Name = "FLASHING"
        Me.FLASHING.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'NORMALMODEMAXCURRENT
        '
        Me.NORMALMODEMAXCURRENT.HeaderText = "NORMAL MODE MAX CURRENT"
        Me.NORMALMODEMAXCURRENT.MinimumWidth = 24
        Me.NORMALMODEMAXCURRENT.Name = "NORMALMODEMAXCURRENT"
        Me.NORMALMODEMAXCURRENT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'NORMALMODEMINCURRENT
        '
        Me.NORMALMODEMINCURRENT.HeaderText = "NORMAL MODE MIN CURRENT"
        Me.NORMALMODEMINCURRENT.MinimumWidth = 24
        Me.NORMALMODEMINCURRENT.Name = "NORMALMODEMINCURRENT"
        Me.NORMALMODEMINCURRENT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'TESTMODEMAXIMUMCURRENT
        '
        Me.TESTMODEMAXIMUMCURRENT.HeaderText = "TEST MODE MAXIMUM CURRENT"
        Me.TESTMODEMAXIMUMCURRENT.MinimumWidth = 24
        Me.TESTMODEMAXIMUMCURRENT.Name = "TESTMODEMAXIMUMCURRENT"
        Me.TESTMODEMAXIMUMCURRENT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'TESTMODEMINIMUMCURRENT
        '
        Me.TESTMODEMINIMUMCURRENT.HeaderText = "TEST MODE MINIMUM CURRENT"
        Me.TESTMODEMINIMUMCURRENT.MinimumWidth = 24
        Me.TESTMODEMINIMUMCURRENT.Name = "TESTMODEMINIMUMCURRENT"
        Me.TESTMODEMINIMUMCURRENT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'LEDWHITETP8
        '
        Me.LEDWHITETP8.HeaderText = "LED WHITE TP8"
        Me.LEDWHITETP8.MinimumWidth = 24
        Me.LEDWHITETP8.Name = "LEDWHITETP8"
        Me.LEDWHITETP8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Peak1
        '
        Me.Peak1.HeaderText = "G TP(TP6)_PEAK"
        Me.Peak1.MinimumWidth = 24
        Me.Peak1.Name = "Peak1"
        Me.Peak1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Base1
        '
        Me.Base1.HeaderText = "G TP(TP6)_BASE"
        Me.Base1.MinimumWidth = 24
        Me.Base1.Name = "Base1"
        Me.Base1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'RTP
        '
        Me.RTP.HeaderText = "R TP(TP7)"
        Me.RTP.MinimumWidth = 24
        Me.RTP.Name = "RTP"
        Me.RTP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Peak2
        '
        Me.Peak2.HeaderText = "R TP(TP7)_PEAK"
        Me.Peak2.MinimumWidth = 24
        Me.Peak2.Name = "Peak2"
        Me.Peak2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'Base2
        '
        Me.Base2.HeaderText = "R TP(TP7)BASE"
        Me.Base2.MinimumWidth = 24
        Me.Base2.Name = "Base2"
        Me.Base2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'RESULT
        '
        Me.RESULT.HeaderText = "RESULT"
        Me.RESULT.MinimumWidth = 24
        Me.RESULT.Name = "RESULT"
        Me.RESULT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'TESTEDBY
        '
        Me.TESTEDBY.HeaderText = "TESTEDBY"
        Me.TESTEDBY.MinimumWidth = 24
        Me.TESTEDBY.Name = "TESTEDBY"
        Me.TESTEDBY.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'BtnLoad
        '
        Me.BtnLoad.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnLoad.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnLoad.Location = New System.Drawing.Point(882, 70)
        Me.BtnLoad.Name = "BtnLoad"
        Me.BtnLoad.Size = New System.Drawing.Size(69, 31)
        Me.BtnLoad.TabIndex = 74
        Me.BtnLoad.Text = "Load"
        Me.BtnLoad.UseVisualStyleBackColor = False
        '
        'BtnBrows
        '
        Me.BtnBrows.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.BtnBrows.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnBrows.Location = New System.Drawing.Point(801, 70)
        Me.BtnBrows.Name = "BtnBrows"
        Me.BtnBrows.Size = New System.Drawing.Size(75, 30)
        Me.BtnBrows.TabIndex = 73
        Me.BtnBrows.Text = "Browse"
        Me.BtnBrows.UseVisualStyleBackColor = False
        '
        'txtbulkpath
        '
        Me.txtbulkpath.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.txtbulkpath.Location = New System.Drawing.Point(457, 78)
        Me.txtbulkpath.Name = "txtbulkpath"
        Me.txtbulkpath.ReadOnly = True
        Me.txtbulkpath.Size = New System.Drawing.Size(328, 20)
        Me.txtbulkpath.TabIndex = 72
        '
        'btnExport
        '
        Me.btnExport.AutoEllipsis = True
        Me.btnExport.Location = New System.Drawing.Point(957, 70)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(111, 31)
        Me.btnExport.TabIndex = 75
        Me.btnExport.Text = "Export To Excel"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(421, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(233, 16)
        Me.Label1.TabIndex = 76
        Me.Label1.Text = "Inito Log Data For Device Codes"
        '
        'FrmInitoLogData
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1096, 737)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.BtnLoad)
        Me.Controls.Add(Me.BtnBrows)
        Me.Controls.Add(Me.txtbulkpath)
        Me.Controls.Add(Me.AdvancedDataGridView1)
        Me.Name = "FrmInitoLogData"
        Me.Text = "Inito Serial Number Info for Device Code"
        CType(Me.AdvancedDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AdvancedDataGridView1 As Zuby.ADGV.AdvancedDataGridView
    Friend WithEvents BtnLoad As Button
    Friend WithEvents BtnBrows As Button
    Friend WithEvents txtbulkpath As TextBox
    Friend WithEvents DateCol As DataGridViewTextBoxColumn
    Friend WithEvents Time As DataGridViewTextBoxColumn
    Friend WithEvents DUTNumber As DataGridViewTextBoxColumn
    Friend WithEvents DeviceID As DataGridViewTextBoxColumn
    Friend WithEvents SerialNumber As DataGridViewTextBoxColumn
    Friend WithEvents FLASHING As DataGridViewTextBoxColumn
    Friend WithEvents NORMALMODEMAXCURRENT As DataGridViewTextBoxColumn
    Friend WithEvents NORMALMODEMINCURRENT As DataGridViewTextBoxColumn
    Friend WithEvents TESTMODEMAXIMUMCURRENT As DataGridViewTextBoxColumn
    Friend WithEvents TESTMODEMINIMUMCURRENT As DataGridViewTextBoxColumn
    Friend WithEvents LEDWHITETP8 As DataGridViewTextBoxColumn
    Friend WithEvents Peak1 As DataGridViewTextBoxColumn
    Friend WithEvents Base1 As DataGridViewTextBoxColumn
    Friend WithEvents RTP As DataGridViewTextBoxColumn
    Friend WithEvents Peak2 As DataGridViewTextBoxColumn
    Friend WithEvents Base2 As DataGridViewTextBoxColumn
    Friend WithEvents RESULT As DataGridViewTextBoxColumn
    Friend WithEvents TESTEDBY As DataGridViewTextBoxColumn
    Friend WithEvents btnExport As Button
    Friend WithEvents Label1 As Label
End Class
