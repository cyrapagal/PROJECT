Imports MySql.Data.MySqlClient

Public Class Form2
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand
    Dim dr As MySqlDataReader

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Mask the password input
        TextBox2.PasswordChar = "*"c
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Connection string to MySQL
        conn = New MySqlConnection("server=127.0.0.1;userid=root;password=;database=project")

        Try
            conn.Open()
            ' Query to check username and password in person1 table
            Dim query As String = "SELECT * FROM person1 WHERE username=@username AND password=@password"
            COMMAND = New MySqlCommand(query, conn)
            COMMAND.Parameters.AddWithValue("@username", TextBox1.Text)
            COMMAND.Parameters.AddWithValue("@password", TextBox2.Text)

            dr = COMMAND.ExecuteReader()

            If dr.HasRows Then
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ' Show Form1 after successful login
                Dim f1 As New Form1()
                f1.Show()
                Me.Hide()
            Else
                MessageBox.Show("Login failed. Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As MySqlException
            MessageBox.Show("Error connecting to database: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub
End Class
