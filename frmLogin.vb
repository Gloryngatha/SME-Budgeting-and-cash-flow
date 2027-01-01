Imports MySql.Data.MySqlClient

Public Class frmLogin

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblMessage.Text = ""
        txtPassword.UseSystemPasswordChar = True
        Me.AcceptButton = btnLogin   ' pressing Enter clicks Login
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblMessage.Text = ""
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If username = "" OrElse password = "" Then
            lblMessage.Text = "Please enter your username and password."
            Return
        End If

        btnLogin.Enabled = False
        Dim loggedIn As Boolean = False

        Try
            Using conn As MySqlConnection = GetConnection()
                Await conn.OpenAsync()
                Dim sql As String = "SELECT user_id, full_name, password_hash FROM users WHERE username = @u"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@u", username)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            Dim hash As String = reader.GetString("password_hash")
                            If BCrypt.Net.BCrypt.Verify(password, hash) Then
                                UserSession.CurrentUserId = reader.GetInt32("user_id")
                                UserSession.CurrentFullName = reader.GetString("full_name")
                                UserSession.CurrentUsername = username
                                loggedIn = True
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            lblMessage.Text = "Could not reach the database. Please try again."
            btnLogin.Enabled = True
            Return
        End Try

        btnLogin.Enabled = True

        If loggedIn Then
            Dim nextForm As New frmDashboard()
            nextForm.Show()
            Me.Hide()
        Else
            lblMessage.Text = "Incorrect username or password."
        End If
    End Sub

    Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
    Private Sub lnkRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkRegister.LinkClicked
        Dim reg As New frmRegister()
        reg.Show()
        Me.Hide()
    End Sub
End Class