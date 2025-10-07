Imports MySql.Data.MySqlClient

Public Class RegisterForm
    Private conn As MySqlConnection

    Private Sub RegisterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize MySQL connection
        Dim connString As String = "server=localhost;userid=root;password=;database=shop_db"
        conn = New MySqlConnection(connString)

        ' Set up role options
        cmbRole.Items.Clear()
        cmbRole.Items.Add("User")
        cmbRole.Items.Add("Admin")
        cmbRole.SelectedIndex = -1
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' Validate empty fields
        If txtUsername.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Or txtConfirm.Text.Trim() = "" Then
            MessageBox.Show("Please fill all fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate password match
        If txtPassword.Text <> txtConfirm.Text Then
            MessageBox.Show("Passwords do not match!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate role selection
        If cmbRole.SelectedIndex = -1 Then
            MessageBox.Show("Please select a role!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            conn.Open()

            ' Check if username already exists
            Dim checkSql As String = "SELECT COUNT(*) FROM users WHERE username=@username"
            Using checkCmd As New MySqlCommand(checkSql, conn)
                checkCmd.Parameters.AddWithValue("@username", txtUsername.Text)
                Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If exists > 0 Then
                    MessageBox.Show("Username already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
            End Using

            ' Insert user data into database
            Dim insertSql As String = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)"
            Using insertCmd As New MySqlCommand(insertSql, conn)
                insertCmd.Parameters.AddWithValue("@username", txtUsername.Text)
                insertCmd.Parameters.AddWithValue("@password", txtPassword.Text)
                insertCmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString())
                insertCmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Go back to LoginForm
            LoginForm.Show()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub linkBack_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkBack.LinkClicked
        LoginForm.Show()
        Me.Close()
    End Sub
End Class
