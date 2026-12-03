<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormUpdateECNNumber
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim btnupdate As System.Windows.Forms.Button
        Me.txtworkordernumber = New System.Windows.Forms.TextBox()
        Me.WorkOrderListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetReports = New SigmaEms.DataSetReports()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtproductcode = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtdescription = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtproject = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtecnnumber = New System.Windows.Forms.RichTextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.WorkOrderListTableAdapter = New SigmaEms.DataSetReportsTableAdapters.WorkOrderListTableAdapter()
        btnupdate = New System.Windows.Forms.Button()
        CType(Me.WorkOrderListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnupdate
        '
        btnupdate.BackColor = System.Drawing.Color.DarkSeaGreen
        btnupdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        btnupdate.Location = New System.Drawing.Point(141, 374)
        btnupdate.Name = "btnupdate"
        btnupdate.Size = New System.Drawing.Size(150, 33)
        btnupdate.TabIndex = 13
        btnupdate.Text = "Update"
        btnupdate.UseVisualStyleBackColor = False
        AddHandler btnupdate.Click, AddressOf Me.btnupdate_Click
        '
        'txtworkordernumber
        '
        Me.txtworkordernumber.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderListBindingSource, "WorkOrderNumber", True))
        Me.txtworkordernumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtworkordernumber.Location = New System.Drawing.Point(172, 77)
        Me.txtworkordernumber.Name = "txtworkordernumber"
        Me.txtworkordernumber.ReadOnly = True
        Me.txtworkordernumber.Size = New System.Drawing.Size(190, 21)
        Me.txtworkordernumber.TabIndex = 2
        '
        'WorkOrderListBindingSource
        '
        Me.WorkOrderListBindingSource.DataMember = "WorkOrderList"
        Me.WorkOrderListBindingSource.DataSource = Me.DataSetReports
        '
        'DataSetReports
        '
        Me.DataSetReports.DataSetName = "DataSetReports"
        Me.DataSetReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(43, 78)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Workorder Number:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(43, 120)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(90, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Product Code"
        '
        'txtproductcode
        '
        Me.txtproductcode.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderListBindingSource, "ProductCode", True))
        Me.txtproductcode.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtproductcode.Location = New System.Drawing.Point(172, 119)
        Me.txtproductcode.Name = "txtproductcode"
        Me.txtproductcode.ReadOnly = True
        Me.txtproductcode.Size = New System.Drawing.Size(190, 21)
        Me.txtproductcode.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(43, 162)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 16)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Description"
        '
        'txtdescription
        '
        Me.txtdescription.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderListBindingSource, "ProductDescription", True))
        Me.txtdescription.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdescription.Location = New System.Drawing.Point(172, 162)
        Me.txtdescription.Name = "txtdescription"
        Me.txtdescription.ReadOnly = True
        Me.txtdescription.Size = New System.Drawing.Size(190, 21)
        Me.txtdescription.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(43, 207)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Project"
        '
        'txtproject
        '
        Me.txtproject.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderListBindingSource, "Project", True))
        Me.txtproject.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtproject.Location = New System.Drawing.Point(172, 204)
        Me.txtproject.Name = "txtproject"
        Me.txtproject.ReadOnly = True
        Me.txtproject.Size = New System.Drawing.Size(190, 21)
        Me.txtproject.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(43, 252)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 16)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "ECN Number"
        '
        'txtecnnumber
        '
        Me.txtecnnumber.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderListBindingSource, "ECNNumber", True))
        Me.txtecnnumber.Location = New System.Drawing.Point(172, 252)
        Me.txtecnnumber.Name = "txtecnnumber"
        Me.txtecnnumber.Size = New System.Drawing.Size(288, 55)
        Me.txtecnnumber.TabIndex = 12
        Me.txtecnnumber.Text = ""
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(43, 321)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 16)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Last Update By:"
        '
        'TextBox1
        '
        Me.TextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.WorkOrderListBindingSource, "ECNUpdatedBy", True))
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(172, 321)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.Size = New System.Drawing.Size(190, 21)
        Me.TextBox1.TabIndex = 15
        '
        'WorkOrderListTableAdapter
        '
        Me.WorkOrderListTableAdapter.ClearBeforeFill = True
        '
        'FormUpdateECNNumber
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightCyan
        Me.ClientSize = New System.Drawing.Size(541, 447)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(btnupdate)
        Me.Controls.Add(Me.txtecnnumber)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtproject)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtdescription)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtproductcode)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtworkordernumber)
        Me.Name = "FormUpdateECNNumber"
        Me.Text = "ECN  Number For Workrorder"
        CType(Me.WorkOrderListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetReports, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtworkordernumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtproductcode As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtdescription As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtproject As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtecnnumber As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents DataSetReports As DataSetReports
    Friend WithEvents WorkOrderListBindingSource As BindingSource
    Friend WithEvents WorkOrderListTableAdapter As DataSetReportsTableAdapters.WorkOrderListTableAdapter
End Class
