Imports System.Data
Imports System.Data.SqlClient

Public Class AddNewStage

    Private Sub AddNewStage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FixStageGroupData()
        LoadStageGroups()
    End Sub

    Private Sub FixStageGroupData()
        Try
            Using con As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
                con.Open()
                Dim cmd As New SqlCommand(
                    "UPDATE OperationMasterList SET StageGroup = '03-BACKEND' " &
                    "WHERE StageGroup IN ('03 - BACKEND', '03 BACKEND', '03-BACEKND')", con)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fixing stage group data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadStageGroups()
        Try
            Using con As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
                con.Open()
                Dim cmd As New SqlCommand("SELECT DISTINCT StageGroup FROM OperationMasterList WHERE StageGroup IS NOT NULL ORDER BY StageGroup", con)
                Dim reader As SqlDataReader = cmd.ExecuteReader()
                ComboBox1.Items.Clear()
                While reader.Read()
                    ComboBox1.Items.Add(reader("StageGroup").ToString())
                End While
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading stage groups: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            MessageBox.Show("Please enter Operation Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If ComboBox1.SelectedItem Is Nothing AndAlso String.IsNullOrWhiteSpace(ComboBox1.Text) Then
            MessageBox.Show("Please select or enter a Stage Group.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using con As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
                con.Open()
                Dim cmd As New SqlCommand(
                    "INSERT INTO OperationMasterList (OperationName, BookingStage, StageGroup, DontCreateStageForTraveller, YieldCalculationStage, Resources) " &
                    "VALUES (@OperationName, @BookingStage, @StageGroup, @DontCreateStageForTraveller, @YieldCalculationStage, @Resources)", con)
                Dim bookingStageValue As Object
                If TextBox2.Text.Trim().Equals("NULL", StringComparison.OrdinalIgnoreCase) OrElse String.IsNullOrWhiteSpace(TextBox2.Text) Then
                    bookingStageValue = DBNull.Value
                Else
                    bookingStageValue = TextBox2.Text.Trim()
                End If
                cmd.Parameters.AddWithValue("@OperationName", TextBox1.Text.Trim())
                cmd.Parameters.AddWithValue("@BookingStage", bookingStageValue)
                cmd.Parameters.AddWithValue("@StageGroup", ComboBox1.Text.Trim())
                cmd.Parameters.AddWithValue("@DontCreateStageForTraveller", 0)
                cmd.Parameters.AddWithValue("@YieldCalculationStage", DBNull.Value)
                cmd.Parameters.AddWithValue("@Resources", DBNull.Value)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Stage added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TextBox1.Clear()
            TextBox2.Clear()
            ComboBox1.SelectedIndex = -1
            LoadStageGroups()
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MessageBox.Show("Stage '" & TextBox1.Text.Trim() & "' already exists. Please enter a different Operation Name.", "Duplicate Stage", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error inserting record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class