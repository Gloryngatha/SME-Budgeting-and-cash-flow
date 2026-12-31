Imports MySql.Data.MySqlClient

Public Class frmRegister

    Private Sub frmRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblMessage.Text = ""
        Me.AcceptButton = btnRegister
    End Sub

    Private Async Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        lblMessage.Text = ""
        Dim fullName As String = txtFullName.Text.Trim()
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If fullName = "" OrElse username = "" OrElse password = "" Then
            lblMessage.Text = "Please fill in all the fields."
            Return
        End If
        If username.Length < 3 Then
            lblMessage.Text = "Username must be at least 3 characters."
            Return
        End If
        If password.Length < 6 Then
            lblMessage.Text = "Password must be at least 6 characters."
            Return
        End If
        If password <> txtConfirm.Text Then
            lblMessage.Text = "Passwords do not match."
            Return
        End If

        btnRegister.Enabled = False
        Try
            Using conn As MySqlConnection = GetConnection()
                Await conn.OpenAsync()

                ' 1. Is the username already taken?
                Using check As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username = @u", conn)
                    check.Parameters.AddWithValue("@u", username)
                    Dim count As Long = Convert.ToInt64(Await check.ExecuteScalarAsync())
                    If count > 0 Then
                        lblMessage.Text = "That username is already taken."
                        btnRegister.Enabled = True
                        Return
                    End If
                End Using

                ' 2. Save the user with a hashed password
                Dim hash As String = BCrypt.Net.BCrypt.HashPassword(password)
                Dim sql As String = "INSERT INTO users (full_name, username, password_hash) VALUES (@n, @u, @p)"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@n", fullName)
                    cmd.Parameters.AddWithValue("@u", username)
                    cmd.Parameters.AddWithValue("@p", hash)
                    Await cmd.ExecuteNonQueryAsync()
                End Using
            End Using
        Catch ex As Exception
            lblMessage.Text = "Could not create the account. Please try again."
            btnRegister.Enabled = True
            Return
        End Try

        MessageBox.Show("Account created. Please log in.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.Close()   ' returns to the login form
    End Sub

    Private Sub lnkBackToLogin_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkBackToLogin.LinkClicked
        Me.Close()
    End Sub

    ' Whenever this form closes, bring the hidden login form back
    Private Sub frmRegister_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmLogin Then
                f.Show()
                Exit For
            End If
        Next
    End Sub

End Class