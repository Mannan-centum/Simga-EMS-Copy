<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomerApproval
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
        Me.lblHeading = New System.Windows.Forms.Label()
        Me.pnlWorkOrderNumber = New System.Windows.Forms.Panel()
        Me.lblWorkOrderNumber = New System.Windows.Forms.Label()
        Me.txtWorkOrderNumber = New System.Windows.Forms.TextBox()
        Me.lblProject = New System.Windows.Forms.Label()
        Me.txtProject = New System.Windows.Forms.TextBox()
        Me.lblProduct = New System.Windows.Forms.Label()
        Me.txtProduct = New System.Windows.Forms.TextBox()
        Me.lblTotalSerialNumbers = New System.Windows.Forms.Label()
        Me.txtTotalSerialNumbers = New System.Windows.Forms.TextBox()
        Me.lblProductDescription = New System.Windows.Forms.Label()
        Me.txtProductDescription = New System.Windows.Forms.TextBox()
        Me.lblDoc1 = New System.Windows.Forms.Label()
        Me.txtDoc1 = New System.Windows.Forms.TextBox()
        Me.btnUpload1 = New System.Windows.Forms.Button()
        Me.btnDownload1 = New System.Windows.Forms.Button()
        Me.lblDoc2 = New System.Windows.Forms.Label()
        Me.txtDoc2 = New System.Windows.Forms.TextBox()
        Me.btnUpload2 = New System.Windows.Forms.Button()
        Me.btnDownload2 = New System.Windows.Forms.Button()
        Me.lblDoc3 = New System.Windows.Forms.Label()
        Me.txtDoc3 = New System.Windows.Forms.TextBox()
        Me.btnUpload3 = New System.Windows.Forms.Button()
        Me.btnDownload3 = New System.Windows.Forms.Button()
        Me.lblDoc4 = New System.Windows.Forms.Label()
        Me.txtDoc4 = New System.Windows.Forms.TextBox()
        Me.btnUpload4 = New System.Windows.Forms.Button()
        Me.btnDownload4 = New System.Windows.Forms.Button()
        Me.chkNaDoc2 = New System.Windows.Forms.CheckBox()
        Me.chkNaDoc3 = New System.Windows.Forms.CheckBox()
        Me.chkNaDoc4 = New System.Windows.Forms.CheckBox()
        Me.lblOverallRemarks = New System.Windows.Forms.Label()
        Me.txtOverallRemarks = New System.Windows.Forms.TextBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.grpApprovals = New System.Windows.Forms.GroupBox()
        Me.lblApproval1 = New System.Windows.Forms.Label()
        Me.lblEmployeeID1 = New System.Windows.Forms.Label()
        Me.txtEmployeeID1 = New System.Windows.Forms.TextBox()
        Me.lblStatus1 = New System.Windows.Forms.Label()
        Me.lblStatus2 = New System.Windows.Forms.Label()
        Me.lblRemarks1 = New System.Windows.Forms.Label()
        Me.txtRemarks1 = New System.Windows.Forms.TextBox()
        Me.btnApprove1 = New System.Windows.Forms.Button()
        Me.btnReject1 = New System.Windows.Forms.Button()
        Me.lblApproval2 = New System.Windows.Forms.Label()
        Me.lblEmployeeID2 = New System.Windows.Forms.Label()
        Me.txtEmployeeID2 = New System.Windows.Forms.TextBox()
        Me.lblRemarks2 = New System.Windows.Forms.Label()
        Me.txtRemarks2 = New System.Windows.Forms.TextBox()
        Me.btnApprove2 = New System.Windows.Forms.Button()
        Me.btnReject2 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlWorkOrderNumber.SuspendLayout()
        Me.grpApprovals.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHeading
        '
        Me.lblHeading.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblHeading.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeading.Location = New System.Drawing.Point(0, 0)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(950, 50)
        Me.lblHeading.TabIndex = 0
        Me.lblHeading.Text = "CUSTOMER APPROVAL"
        Me.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlWorkOrderNumber
        '
        Me.pnlWorkOrderNumber.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlWorkOrderNumber.Controls.Add(Me.lblWorkOrderNumber)
        Me.pnlWorkOrderNumber.Controls.Add(Me.txtWorkOrderNumber)
        Me.pnlWorkOrderNumber.Controls.Add(Me.lblProject)
        Me.pnlWorkOrderNumber.Controls.Add(Me.txtProject)
        Me.pnlWorkOrderNumber.Controls.Add(Me.lblProduct)
        Me.pnlWorkOrderNumber.Controls.Add(Me.txtProduct)
        Me.pnlWorkOrderNumber.Controls.Add(Me.lblTotalSerialNumbers)
        Me.pnlWorkOrderNumber.Controls.Add(Me.txtTotalSerialNumbers)
        Me.pnlWorkOrderNumber.Controls.Add(Me.lblProductDescription)
        Me.pnlWorkOrderNumber.Controls.Add(Me.txtProductDescription)
        Me.pnlWorkOrderNumber.Location = New System.Drawing.Point(30, 68)
        Me.pnlWorkOrderNumber.Name = "pnlWorkOrderNumber"
        Me.pnlWorkOrderNumber.Size = New System.Drawing.Size(885, 108)
        Me.pnlWorkOrderNumber.TabIndex = 1
        '
        'lblWorkOrderNumber
        '
        Me.lblWorkOrderNumber.AutoSize = True
        Me.lblWorkOrderNumber.Location = New System.Drawing.Point(9, 14)
        Me.lblWorkOrderNumber.Name = "lblWorkOrderNumber"
        Me.lblWorkOrderNumber.Size = New System.Drawing.Size(99, 13)
        Me.lblWorkOrderNumber.TabIndex = 0
        Me.lblWorkOrderNumber.Text = "WorkOrderNumber:"
        '
        'txtWorkOrderNumber
        '
        Me.txtWorkOrderNumber.Location = New System.Drawing.Point(139, 11)
        Me.txtWorkOrderNumber.Name = "txtWorkOrderNumber"
        Me.txtWorkOrderNumber.Size = New System.Drawing.Size(220, 20)
        Me.txtWorkOrderNumber.TabIndex = 1
        '
        'lblProject
        '
        Me.lblProject.AutoSize = True
        Me.lblProject.Location = New System.Drawing.Point(380, 14)
        Me.lblProject.Name = "lblProject"
        Me.lblProject.Size = New System.Drawing.Size(43, 13)
        Me.lblProject.TabIndex = 2
        Me.lblProject.Text = "Project:"
        '
        'txtProject
        '
        Me.txtProject.Location = New System.Drawing.Point(510, 11)
        Me.txtProject.Name = "txtProject"
        Me.txtProject.ReadOnly = True
        Me.txtProject.Size = New System.Drawing.Size(215, 20)
        Me.txtProject.TabIndex = 3
        Me.txtProject.TabStop = False
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(9, 46)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(47, 13)
        Me.lblProduct.TabIndex = 4
        Me.lblProduct.Text = "Product:"
        '
        'txtProduct
        '
        Me.txtProduct.Location = New System.Drawing.Point(139, 43)
        Me.txtProduct.Name = "txtProduct"
        Me.txtProduct.ReadOnly = True
        Me.txtProduct.Size = New System.Drawing.Size(220, 20)
        Me.txtProduct.TabIndex = 5
        Me.txtProduct.TabStop = False
        '
        'lblTotalSerialNumbers
        '
        Me.lblTotalSerialNumbers.AutoSize = True
        Me.lblTotalSerialNumbers.Location = New System.Drawing.Point(380, 46)
        Me.lblTotalSerialNumbers.Name = "lblTotalSerialNumbers"
        Me.lblTotalSerialNumbers.Size = New System.Drawing.Size(108, 13)
        Me.lblTotalSerialNumbers.TabIndex = 6
        Me.lblTotalSerialNumbers.Text = "Total Serial Numbers:"
        '
        'txtTotalSerialNumbers
        '
        Me.txtTotalSerialNumbers.Location = New System.Drawing.Point(510, 43)
        Me.txtTotalSerialNumbers.Name = "txtTotalSerialNumbers"
        Me.txtTotalSerialNumbers.ReadOnly = True
        Me.txtTotalSerialNumbers.Size = New System.Drawing.Size(215, 20)
        Me.txtTotalSerialNumbers.TabIndex = 7
        Me.txtTotalSerialNumbers.TabStop = False
        '
        'lblProductDescription
        '
        Me.lblProductDescription.AutoSize = True
        Me.lblProductDescription.Location = New System.Drawing.Point(9, 78)
        Me.lblProductDescription.Name = "lblProductDescription"
        Me.lblProductDescription.Size = New System.Drawing.Size(103, 13)
        Me.lblProductDescription.TabIndex = 8
        Me.lblProductDescription.Text = "Product Description:"
        '
        'txtProductDescription
        '
        Me.txtProductDescription.Location = New System.Drawing.Point(139, 75)
        Me.txtProductDescription.Name = "txtProductDescription"
        Me.txtProductDescription.ReadOnly = True
        Me.txtProductDescription.Size = New System.Drawing.Size(586, 20)
        Me.txtProductDescription.TabIndex = 9
        Me.txtProductDescription.TabStop = False
        '
        'lblDoc1
        '
        Me.lblDoc1.AutoSize = True
        Me.lblDoc1.Location = New System.Drawing.Point(40, 203)
        Me.lblDoc1.Name = "lblDoc1"
        Me.lblDoc1.Size = New System.Drawing.Size(125, 13)
        Me.lblDoc1.TabIndex = 3
        Me.lblDoc1.Text = "Product Audit Checklists:"
        '
        'txtDoc1
        '
        Me.txtDoc1.Location = New System.Drawing.Point(320, 200)
        Me.txtDoc1.Name = "txtDoc1"
        Me.txtDoc1.Size = New System.Drawing.Size(400, 20)
        Me.txtDoc1.TabIndex = 4
        '
        'btnUpload1
        '
        Me.btnUpload1.Location = New System.Drawing.Point(735, 198)
        Me.btnUpload1.Name = "btnUpload1"
        Me.btnUpload1.Size = New System.Drawing.Size(80, 24)
        Me.btnUpload1.TabIndex = 5
        Me.btnUpload1.Text = "Upload"
        Me.btnUpload1.UseVisualStyleBackColor = True
        '
        'btnDownload1
        '
        Me.btnDownload1.Location = New System.Drawing.Point(825, 198)
        Me.btnDownload1.Name = "btnDownload1"
        Me.btnDownload1.Size = New System.Drawing.Size(80, 24)
        Me.btnDownload1.TabIndex = 6
        Me.btnDownload1.Text = "Download"
        Me.btnDownload1.UseVisualStyleBackColor = True
        '
        'lblDoc2
        '
        Me.lblDoc2.AutoSize = True
        Me.lblDoc2.Location = New System.Drawing.Point(40, 253)
        Me.lblDoc2.Name = "lblDoc2"
        Me.lblDoc2.Size = New System.Drawing.Size(238, 13)
        Me.lblDoc2.TabIndex = 7
        Me.lblDoc2.Text = "FAIR (First Article Inspection Report) Documents:"
        '
        'txtDoc2
        '
        Me.txtDoc2.Location = New System.Drawing.Point(320, 250)
        Me.txtDoc2.Name = "txtDoc2"
        Me.txtDoc2.Size = New System.Drawing.Size(400, 20)
        Me.txtDoc2.TabIndex = 8
        '
        'btnUpload2
        '
        Me.btnUpload2.Location = New System.Drawing.Point(735, 248)
        Me.btnUpload2.Name = "btnUpload2"
        Me.btnUpload2.Size = New System.Drawing.Size(80, 24)
        Me.btnUpload2.TabIndex = 9
        Me.btnUpload2.Text = "Upload"
        Me.btnUpload2.UseVisualStyleBackColor = True
        '
        'btnDownload2
        '
        Me.btnDownload2.Location = New System.Drawing.Point(825, 248)
        Me.btnDownload2.Name = "btnDownload2"
        Me.btnDownload2.Size = New System.Drawing.Size(80, 24)
        Me.btnDownload2.TabIndex = 10
        Me.btnDownload2.Text = "Download"
        Me.btnDownload2.UseVisualStyleBackColor = True
        '
        'lblDoc3
        '
        Me.lblDoc3.AutoSize = True
        Me.lblDoc3.Location = New System.Drawing.Point(40, 303)
        Me.lblDoc3.Name = "lblDoc3"
        Me.lblDoc3.Size = New System.Drawing.Size(172, 13)
        Me.lblDoc3.TabIndex = 11
        Me.lblDoc3.Text = "Customer Concessions/Deviations:"
        '
        'txtDoc3
        '
        Me.txtDoc3.Location = New System.Drawing.Point(320, 300)
        Me.txtDoc3.Name = "txtDoc3"
        Me.txtDoc3.Size = New System.Drawing.Size(400, 20)
        Me.txtDoc3.TabIndex = 12
        '
        'btnUpload3
        '
        Me.btnUpload3.Location = New System.Drawing.Point(735, 298)
        Me.btnUpload3.Name = "btnUpload3"
        Me.btnUpload3.Size = New System.Drawing.Size(80, 24)
        Me.btnUpload3.TabIndex = 13
        Me.btnUpload3.Text = "Upload"
        Me.btnUpload3.UseVisualStyleBackColor = True
        '
        'btnDownload3
        '
        Me.btnDownload3.Location = New System.Drawing.Point(825, 298)
        Me.btnDownload3.Name = "btnDownload3"
        Me.btnDownload3.Size = New System.Drawing.Size(80, 24)
        Me.btnDownload3.TabIndex = 14
        Me.btnDownload3.Text = "Download"
        Me.btnDownload3.UseVisualStyleBackColor = True
        '
        'lblDoc4
        '
        Me.lblDoc4.AutoSize = True
        Me.lblDoc4.Location = New System.Drawing.Point(40, 353)
        Me.lblDoc4.Name = "lblDoc4"
        Me.lblDoc4.Size = New System.Drawing.Size(192, 13)
        Me.lblDoc4.TabIndex = 15
        Me.lblDoc4.Text = "Customer Observations and Comments:"
        '
        'txtDoc4
        '
        Me.txtDoc4.Location = New System.Drawing.Point(320, 350)
        Me.txtDoc4.Name = "txtDoc4"
        Me.txtDoc4.Size = New System.Drawing.Size(400, 20)
        Me.txtDoc4.TabIndex = 16
        '
        'btnUpload4
        '
        Me.btnUpload4.Location = New System.Drawing.Point(735, 348)
        Me.btnUpload4.Name = "btnUpload4"
        Me.btnUpload4.Size = New System.Drawing.Size(80, 24)
        Me.btnUpload4.TabIndex = 17
        Me.btnUpload4.Text = "Upload"
        Me.btnUpload4.UseVisualStyleBackColor = True
        '
        'btnDownload4
        '
        Me.btnDownload4.Location = New System.Drawing.Point(825, 348)
        Me.btnDownload4.Name = "btnDownload4"
        Me.btnDownload4.Size = New System.Drawing.Size(80, 24)
        Me.btnDownload4.TabIndex = 18
        Me.btnDownload4.Text = "Download"
        Me.btnDownload4.UseVisualStyleBackColor = True
        '
        'chkNaDoc2
        '
        Me.chkNaDoc2.AutoSize = True
        Me.chkNaDoc2.Location = New System.Drawing.Point(43, 272)
        Me.chkNaDoc2.Name = "chkNaDoc2"
        Me.chkNaDoc2.Size = New System.Drawing.Size(120, 17)
        Me.chkNaDoc2.TabIndex = 21
        Me.chkNaDoc2.Text = "Not Applicable (NA)"
        Me.chkNaDoc2.UseVisualStyleBackColor = True
        '
        'chkNaDoc3
        '
        Me.chkNaDoc3.AutoSize = True
        Me.chkNaDoc3.Location = New System.Drawing.Point(43, 322)
        Me.chkNaDoc3.Name = "chkNaDoc3"
        Me.chkNaDoc3.Size = New System.Drawing.Size(120, 17)
        Me.chkNaDoc3.TabIndex = 22
        Me.chkNaDoc3.Text = "Not Applicable (NA)"
        Me.chkNaDoc3.UseVisualStyleBackColor = True
        '
        'chkNaDoc4
        '
        Me.chkNaDoc4.AutoSize = True
        Me.chkNaDoc4.Location = New System.Drawing.Point(43, 372)
        Me.chkNaDoc4.Name = "chkNaDoc4"
        Me.chkNaDoc4.Size = New System.Drawing.Size(120, 17)
        Me.chkNaDoc4.TabIndex = 23
        Me.chkNaDoc4.Text = "Not Applicable (NA)"
        Me.chkNaDoc4.UseVisualStyleBackColor = True
        '
        'lblOverallRemarks
        '
        Me.lblOverallRemarks.AutoSize = True
        Me.lblOverallRemarks.Location = New System.Drawing.Point(40, 408)
        Me.lblOverallRemarks.Name = "lblOverallRemarks"
        Me.lblOverallRemarks.Size = New System.Drawing.Size(88, 13)
        Me.lblOverallRemarks.TabIndex = 24
        Me.lblOverallRemarks.Text = "Overall Remarks:"
        '
        'txtOverallRemarks
        '
        Me.txtOverallRemarks.AcceptsReturn = True
        Me.txtOverallRemarks.Location = New System.Drawing.Point(320, 405)
        Me.txtOverallRemarks.MaxLength = 1000
        Me.txtOverallRemarks.Multiline = True
        Me.txtOverallRemarks.Name = "txtOverallRemarks"
        Me.txtOverallRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtOverallRemarks.Size = New System.Drawing.Size(585, 80)
        Me.txtOverallRemarks.TabIndex = 25
        '
        'btnSubmit
        '
        Me.btnSubmit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSubmit.Location = New System.Drawing.Point(349, 500)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(170, 30)
        Me.btnSubmit.TabIndex = 19
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'grpApprovals
        '
        Me.grpApprovals.Controls.Add(Me.lblApproval1)
        Me.grpApprovals.Controls.Add(Me.lblEmployeeID1)
        Me.grpApprovals.Controls.Add(Me.txtEmployeeID1)
        Me.grpApprovals.Controls.Add(Me.lblStatus1)
        Me.grpApprovals.Controls.Add(Me.lblStatus2)
        Me.grpApprovals.Controls.Add(Me.lblRemarks1)
        Me.grpApprovals.Controls.Add(Me.txtRemarks1)
        Me.grpApprovals.Controls.Add(Me.btnApprove1)
        Me.grpApprovals.Controls.Add(Me.btnReject1)
        Me.grpApprovals.Controls.Add(Me.lblApproval2)
        Me.grpApprovals.Controls.Add(Me.lblEmployeeID2)
        Me.grpApprovals.Controls.Add(Me.txtEmployeeID2)
        Me.grpApprovals.Controls.Add(Me.lblRemarks2)
        Me.grpApprovals.Controls.Add(Me.txtRemarks2)
        Me.grpApprovals.Controls.Add(Me.btnApprove2)
        Me.grpApprovals.Controls.Add(Me.btnReject2)
        Me.grpApprovals.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpApprovals.Location = New System.Drawing.Point(30, 552)
        Me.grpApprovals.Name = "grpApprovals"
        Me.grpApprovals.Size = New System.Drawing.Size(885, 235)
        Me.grpApprovals.TabIndex = 20
        Me.grpApprovals.TabStop = False
        Me.grpApprovals.Text = "Approvals"
        '
        'lblApproval1
        '
        Me.lblApproval1.AutoSize = True
        Me.lblApproval1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblApproval1.Location = New System.Drawing.Point(15, 33)
        Me.lblApproval1.Name = "lblApproval1"
        Me.lblApproval1.Size = New System.Drawing.Size(68, 13)
        Me.lblApproval1.TabIndex = 0
        Me.lblApproval1.Text = "Approval 1"
        '
        'lblEmployeeID1
        '
        Me.lblEmployeeID1.AutoSize = True
        Me.lblEmployeeID1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployeeID1.Location = New System.Drawing.Point(100, 33)
        Me.lblEmployeeID1.Name = "lblEmployeeID1"
        Me.lblEmployeeID1.Size = New System.Drawing.Size(70, 13)
        Me.lblEmployeeID1.TabIndex = 1
        Me.lblEmployeeID1.Text = "Employee ID:"
        '
        'txtEmployeeID1
        '
        Me.txtEmployeeID1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmployeeID1.Location = New System.Drawing.Point(180, 30)
        Me.txtEmployeeID1.Name = "txtEmployeeID1"
        Me.txtEmployeeID1.Size = New System.Drawing.Size(150, 20)
        Me.txtEmployeeID1.TabIndex = 2
        '
        'lblStatus1
        '
        Me.lblStatus1.AutoSize = True
        Me.lblStatus1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus1.Location = New System.Drawing.Point(345, 33)
        Me.lblStatus1.Name = "lblStatus1"
        Me.lblStatus1.TabIndex = 41
        Me.lblStatus1.Text = ""
        '
        'lblStatus2
        '
        Me.lblStatus2.AutoSize = True
        Me.lblStatus2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus2.Location = New System.Drawing.Point(345, 138)
        Me.lblStatus2.Name = "lblStatus2"
        Me.lblStatus2.TabIndex = 42
        Me.lblStatus2.Text = ""
        '
        'lblRemarks1
        '
        Me.lblRemarks1.AutoSize = True
        Me.lblRemarks1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemarks1.Location = New System.Drawing.Point(100, 63)
        Me.lblRemarks1.Name = "lblRemarks1"
        Me.lblRemarks1.Size = New System.Drawing.Size(52, 13)
        Me.lblRemarks1.TabIndex = 3
        Me.lblRemarks1.Text = "Remarks:"
        '
        'txtRemarks1
        '
        Me.txtRemarks1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemarks1.Location = New System.Drawing.Point(180, 60)
        Me.txtRemarks1.Multiline = True
        Me.txtRemarks1.Name = "txtRemarks1"
        Me.txtRemarks1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks1.Size = New System.Drawing.Size(500, 55)
        Me.txtRemarks1.TabIndex = 4
        '
        'btnApprove1
        '
        Me.btnApprove1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnApprove1.Location = New System.Drawing.Point(700, 28)
        Me.btnApprove1.Name = "btnApprove1"
        Me.btnApprove1.Size = New System.Drawing.Size(80, 24)
        Me.btnApprove1.TabIndex = 5
        Me.btnApprove1.Text = "Approve"
        Me.btnApprove1.UseVisualStyleBackColor = True
        '
        'btnReject1
        '
        Me.btnReject1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject1.Location = New System.Drawing.Point(790, 28)
        Me.btnReject1.Name = "btnReject1"
        Me.btnReject1.Size = New System.Drawing.Size(80, 24)
        Me.btnReject1.TabIndex = 6
        Me.btnReject1.Text = "Reject"
        Me.btnReject1.UseVisualStyleBackColor = True
        '
        'lblApproval2
        '
        Me.lblApproval2.AutoSize = True
        Me.lblApproval2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblApproval2.Location = New System.Drawing.Point(15, 138)
        Me.lblApproval2.Name = "lblApproval2"
        Me.lblApproval2.Size = New System.Drawing.Size(68, 13)
        Me.lblApproval2.TabIndex = 7
        Me.lblApproval2.Text = "Approval 2"
        '
        'lblEmployeeID2
        '
        Me.lblEmployeeID2.AutoSize = True
        Me.lblEmployeeID2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployeeID2.Location = New System.Drawing.Point(100, 138)
        Me.lblEmployeeID2.Name = "lblEmployeeID2"
        Me.lblEmployeeID2.Size = New System.Drawing.Size(70, 13)
        Me.lblEmployeeID2.TabIndex = 8
        Me.lblEmployeeID2.Text = "Employee ID:"
        '
        'txtEmployeeID2
        '
        Me.txtEmployeeID2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmployeeID2.Location = New System.Drawing.Point(180, 135)
        Me.txtEmployeeID2.Name = "txtEmployeeID2"
        Me.txtEmployeeID2.Size = New System.Drawing.Size(150, 20)
        Me.txtEmployeeID2.TabIndex = 9
        '
        'lblRemarks2
        '
        Me.lblRemarks2.AutoSize = True
        Me.lblRemarks2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemarks2.Location = New System.Drawing.Point(100, 168)
        Me.lblRemarks2.Name = "lblRemarks2"
        Me.lblRemarks2.Size = New System.Drawing.Size(52, 13)
        Me.lblRemarks2.TabIndex = 10
        Me.lblRemarks2.Text = "Remarks:"
        '
        'txtRemarks2
        '
        Me.txtRemarks2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemarks2.Location = New System.Drawing.Point(180, 165)
        Me.txtRemarks2.Multiline = True
        Me.txtRemarks2.Name = "txtRemarks2"
        Me.txtRemarks2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks2.Size = New System.Drawing.Size(500, 55)
        Me.txtRemarks2.TabIndex = 11
        '
        'btnApprove2
        '
        Me.btnApprove2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnApprove2.Location = New System.Drawing.Point(700, 133)
        Me.btnApprove2.Name = "btnApprove2"
        Me.btnApprove2.Size = New System.Drawing.Size(80, 24)
        Me.btnApprove2.TabIndex = 12
        Me.btnApprove2.Text = "Approve"
        Me.btnApprove2.UseVisualStyleBackColor = True
        '
        'btnReject2
        '
        Me.btnReject2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject2.Location = New System.Drawing.Point(790, 133)
        Me.btnReject2.Name = "btnReject2"
        Me.btnReject2.Size = New System.Drawing.Size(80, 24)
        Me.btnReject2.TabIndex = 13
        Me.btnReject2.Text = "Reject"
        Me.btnReject2.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Location = New System.Drawing.Point(30, 187)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(885, 355)
        Me.Panel1.TabIndex = 10
        '
        'CustomerApproval
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(950, 807)
        Me.Controls.Add(Me.grpApprovals)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.txtOverallRemarks)
        Me.Controls.Add(Me.lblOverallRemarks)
        Me.Controls.Add(Me.chkNaDoc4)
        Me.Controls.Add(Me.chkNaDoc3)
        Me.Controls.Add(Me.chkNaDoc2)
        Me.Controls.Add(Me.btnDownload4)
        Me.Controls.Add(Me.btnUpload4)
        Me.Controls.Add(Me.txtDoc4)
        Me.Controls.Add(Me.lblDoc4)
        Me.Controls.Add(Me.btnDownload3)
        Me.Controls.Add(Me.btnUpload3)
        Me.Controls.Add(Me.txtDoc3)
        Me.Controls.Add(Me.lblDoc3)
        Me.Controls.Add(Me.btnDownload2)
        Me.Controls.Add(Me.btnUpload2)
        Me.Controls.Add(Me.txtDoc2)
        Me.Controls.Add(Me.lblDoc2)
        Me.Controls.Add(Me.btnDownload1)
        Me.Controls.Add(Me.btnUpload1)
        Me.Controls.Add(Me.txtDoc1)
        Me.Controls.Add(Me.lblDoc1)
        Me.Controls.Add(Me.pnlWorkOrderNumber)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "CustomerApproval"
        Me.Text = "Customer Approval"
        Me.pnlWorkOrderNumber.ResumeLayout(False)
        Me.pnlWorkOrderNumber.PerformLayout()
        Me.grpApprovals.ResumeLayout(False)
        Me.grpApprovals.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents pnlWorkOrderNumber As System.Windows.Forms.Panel
    Friend WithEvents lblWorkOrderNumber As System.Windows.Forms.Label
    Friend WithEvents txtWorkOrderNumber As System.Windows.Forms.TextBox
    Friend WithEvents lblProject As System.Windows.Forms.Label
    Friend WithEvents txtProject As System.Windows.Forms.TextBox
    Friend WithEvents lblProduct As System.Windows.Forms.Label
    Friend WithEvents txtProduct As System.Windows.Forms.TextBox
    Friend WithEvents lblTotalSerialNumbers As System.Windows.Forms.Label
    Friend WithEvents txtTotalSerialNumbers As System.Windows.Forms.TextBox
    Friend WithEvents lblProductDescription As System.Windows.Forms.Label
    Friend WithEvents txtProductDescription As System.Windows.Forms.TextBox
    Friend WithEvents lblDoc1 As System.Windows.Forms.Label
    Friend WithEvents txtDoc1 As System.Windows.Forms.TextBox
    Friend WithEvents btnUpload1 As System.Windows.Forms.Button
    Friend WithEvents btnDownload1 As System.Windows.Forms.Button
    Friend WithEvents lblDoc2 As System.Windows.Forms.Label
    Friend WithEvents txtDoc2 As System.Windows.Forms.TextBox
    Friend WithEvents btnUpload2 As System.Windows.Forms.Button
    Friend WithEvents btnDownload2 As System.Windows.Forms.Button
    Friend WithEvents lblDoc3 As System.Windows.Forms.Label
    Friend WithEvents txtDoc3 As System.Windows.Forms.TextBox
    Friend WithEvents btnUpload3 As System.Windows.Forms.Button
    Friend WithEvents btnDownload3 As System.Windows.Forms.Button
    Friend WithEvents lblDoc4 As System.Windows.Forms.Label
    Friend WithEvents txtDoc4 As System.Windows.Forms.TextBox
    Friend WithEvents btnUpload4 As System.Windows.Forms.Button
    Friend WithEvents btnDownload4 As System.Windows.Forms.Button
    Friend WithEvents chkNaDoc2 As System.Windows.Forms.CheckBox
    Friend WithEvents chkNaDoc3 As System.Windows.Forms.CheckBox
    Friend WithEvents chkNaDoc4 As System.Windows.Forms.CheckBox
    Friend WithEvents lblOverallRemarks As System.Windows.Forms.Label
    Friend WithEvents txtOverallRemarks As System.Windows.Forms.TextBox
    Friend WithEvents btnSubmit As System.Windows.Forms.Button
    Friend WithEvents grpApprovals As System.Windows.Forms.GroupBox
    Friend WithEvents lblApproval1 As System.Windows.Forms.Label
    Friend WithEvents lblEmployeeID1 As System.Windows.Forms.Label
    Friend WithEvents txtEmployeeID1 As System.Windows.Forms.TextBox
    Friend WithEvents lblStatus1 As System.Windows.Forms.Label
    Friend WithEvents lblStatus2 As System.Windows.Forms.Label
    Friend WithEvents lblRemarks1 As System.Windows.Forms.Label
    Friend WithEvents txtRemarks1 As System.Windows.Forms.TextBox
    Friend WithEvents btnApprove1 As System.Windows.Forms.Button
    Friend WithEvents btnReject1 As System.Windows.Forms.Button
    Friend WithEvents lblApproval2 As System.Windows.Forms.Label
    Friend WithEvents lblEmployeeID2 As System.Windows.Forms.Label
    Friend WithEvents txtEmployeeID2 As System.Windows.Forms.TextBox
    Friend WithEvents lblRemarks2 As System.Windows.Forms.Label
    Friend WithEvents txtRemarks2 As System.Windows.Forms.TextBox
    Friend WithEvents btnApprove2 As System.Windows.Forms.Button
    Friend WithEvents btnReject2 As System.Windows.Forms.Button
    Friend WithEvents Panel1 As Panel
End Class
