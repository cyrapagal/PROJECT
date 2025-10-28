Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize ComboBox values
        ComboBox1.Items.AddRange(New String() {"Male", "Female", "Other"})
        ComboBox2.Items.AddRange(New String() {"Single", "Married", "Divorced", "Widowed"})
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Validate required fields
        If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse
           String.IsNullOrWhiteSpace(TextBox2.Text) OrElse
           ComboBox1.SelectedItem Is Nothing OrElse
           ComboBox2.SelectedItem Is Nothing OrElse
           Not Integer.TryParse(TextBox7.Text, Nothing) Then

            MessageBox.Show("Please fill out all required fields correctly.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' ✅ Use correct database name and table (person2)
        Dim connString As String = "server=127.0.0.1;username=root;password=;database=project"
        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()
                Dim query As String = "INSERT INTO person2 (Firstname, Lastname, Middlename, Course, Year, Address, Gender, Civilstatus, Age)
                                       VALUES (@Firstname, @Lastname, @Middlename, @Course, @Year, @Address, @Gender, @Civilstatus, @Age)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Firstname", TextBox1.Text.Trim())
                    cmd.Parameters.AddWithValue("@Lastname", TextBox2.Text.Trim())
                    cmd.Parameters.AddWithValue("@Middlename", TextBox3.Text.Trim())
                    cmd.Parameters.AddWithValue("@Course", TextBox4.Text.Trim())
                    cmd.Parameters.AddWithValue("@Year", TextBox5.Text.Trim())
                    cmd.Parameters.AddWithValue("@Address", TextBox6.Text.Trim())
                    cmd.Parameters.AddWithValue("@Gender", ComboBox1.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Civilstatus", ComboBox2.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Age", Integer.Parse(TextBox7.Text.Trim()))

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record successfully saved to person2.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearForm()
                End Using
            Catch ex As Exception
                MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub ClearForm()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
    End Sub

End Class
