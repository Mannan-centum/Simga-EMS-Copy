Public Class FrmComponentMasterDateCodes

    Private ReadOnly _sigmaDataHandler As SigmaDataHandler
    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        _sigmaDataHandler = New SigmaDataHandler()
    End Sub

    Private Sub FrmComponentMasterDateCodes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetPPC.Products' table. You can move, or remove it, as needed.
        'Me.ProductsTableAdapter.Fill(Me.DataSetPPC.Products)
        ''TODO: This line of code loads data into the 'DataSetPPC.ProductList' table. You can move, or remove it, as needed.
        'Me.ProductListTableAdapter.Fill(Me.DataSetPPC.ProductList)
        _sigmaDataHandler.OpenConnection()
        FillData()
        BindProductList()
        Cmbproductlist.SelectedIndex = -1
        txtProject.Clear()
    End Sub

    Private Function BindProductList()
        Dim dt As DataTable = New DataTable()
        dt = _sigmaDataHandler.productlist()
        Dim dr As DataRow = dt.NewRow()
        dr("ProductID") = -1
        dr("Prd") = "ALL"
        dt.Rows.InsertAt(dr, 0)
        Cmbproductlist.DataSource = dt
        Cmbproductlist.DisplayMember = "Prd"
        Cmbproductlist.ValueMember = "ProductID"

    End Function
    Private Sub FillData()
        DataGridViewDateCodesAndExpiry.DataSource =
        _sigmaDataHandler.GetExtendedDateCodes(Convert.ToInt32(TextBoxCPN.Tag))
    End Sub

    Private Sub ButtonClear_Click(sender As Object, e As EventArgs) Handles ButtonClear.Click
        ClearData()
    End Sub

    Private Sub ClearData()
        TextBoxDateCode.Clear()
        TextBoxConcessionNumber.Clear()
        TextBoxRemarks.Clear()
        DateTimePickerExpiryDate.Checked = False
    End Sub

    Private Sub ButtonExtendShelfLife_Click(sender As Object, e As EventArgs) Handles ButtonExtendShelfLife.Click
        Dim validationResults = New List(Of Boolean)


        If Not TextBoxDateCode.IsValid() Then
            validationResults.Add(False)
        End If

        If Not DateTimePickerExpiryDate.IsValid() Then
            validationResults.Add(False)
        End If

        If Not TextBoxConcessionNumber.IsValid() Then
            validationResults.Add(False)
        End If

        If validationResults.Contains(False) Then
            Return
        End If

        If Not (TextBoxDateCode.Text.Length = 4 Or TextBoxDateCode.Text.Length = 6 And
                            (IsNumeric(TextBoxDateCode.Text) Or TextBoxDateCode.Text.ToUpper() = "CAPD")) Then

            MsgBox("Date Code is not valid")
            Return
        End If
        If CheckBox1.CheckState = CheckState.Unchecked Then
            If Not IsNullOrWhiteSpace(Cmbproductlist.Text) Then

                If _sigmaDataHandler.InsertExtendedShelfLife(Convert.ToInt32(TextBoxCPN.Tag),
                                                      TextBoxDateCode.Text, DateTimePickerExpiryDate.Text,
                                                      TextBoxConcessionNumber.Text, TextBoxRemarks.Text, Cmbproductlist.Text) Then

                    MsgBox("Shelf Life Extended")
                End If
            Else
                MsgBox("Please select the Product Code")
            End If
        Else
            If Not IsNullOrWhiteSpace(txtProject.Text) Then
                Dim products As New List(Of String)
                products = _sigmaDataHandler.getproductcodesforaproject(txtProject.Text)
                For Each product In products
                    _sigmaDataHandler.InsertExtendedShelfLife(Convert.ToInt32(TextBoxCPN.Tag),
                                                      TextBoxDateCode.Text, DateTimePickerExpiryDate.Text,
                                                      TextBoxConcessionNumber.Text, TextBoxRemarks.Text, product)
                Next
                MsgBox("Shelf Life Extended for all products for this project")
            Else
                MsgBox("Please select the Product Code")
            End If
        End If


        ClearData()
        FillData()

    End Sub

    Private Sub FrmComponentMasterDateCodes_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        _sigmaDataHandler.CloseConnection()
    End Sub

    Private Sub Cmbproductlist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmbproductlist.SelectedIndexChanged
        Try
            Dim temp = _sigmaDataHandler.GetDescriptionAndProjectForAProductCode(Cmbproductlist.Text)

            If txtProject.Text <> "" Then
                txtProject.Text = temp.Substring(temp.IndexOf("(")).Replace("(", "").Replace(")", "").Trim

            End If

        Catch ex As Exception
            txtProject.Clear()
        End Try

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged

        If Cmbproductlist.Text = "" Then
            MessageBox.Show("Please select the Product List", "Sigma Ems", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CheckBox1.CheckState = CheckState.Unchecked
            Exit Sub
        End If


        If CheckBox1.CheckState = CheckState.Checked And Cmbproductlist.Text.Contains("R01") Then
            MessageBox.Show("Extend for Project is not available For Rafel Products", "Sigma Ems", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CheckBox1.CheckState = CheckState.Unchecked
        End If


    End Sub





    'Private Sub FillByToolStripButton_Click(sender As Object, e As EventArgs)
    '    Try
    '        Me.ProductListTableAdapter.FillBy(Me.DataSetPPC.ProductList)
    '    Catch ex As System.Exception
    '        System.Windows.Forms.MessageBox.Show(ex.Message)
    '    End Try

    'End Sub




End Class