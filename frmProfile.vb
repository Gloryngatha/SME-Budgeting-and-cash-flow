Imports MySql.Data.MySqlClient

Public Class frmProfile

    Private Sub frmProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboBusinessType.Items.Clear()
        cboBusinessType.Items.AddRange(New String() {"Retail", "Food and Beverage", "Services", "Agriculture", "Manufacturing", "Other"})
        cboCurrency.Items.Clear()
        cboCurrency.Items.AddRange(New String() {"KES", "UGX", "TZS", "USD"})

        txtBusinessName.MaxLength = 100
        txtOwnerName.MaxLength = 100
        txtPhone.MaxLength = 20
        txtLocation.MaxLength = 100

        lblMessage.Text = ""
        txtOwnerName.Text = UserSession.FullName

        LoadProfile()
    End Sub

    Private Sub LoadProfile()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand("SELECT * FROM business_profile WHERE user_id=@id", conn)
                    cmd.Parameters.AddWithValue("@id", UserSession.UserId)
                    Using r = cmd.ExecuteReader()
                        If r.Read() Then
                            txtBusinessName.Text = r("business_name").ToString()
                            txtOwnerName.Text = r("owner_name").ToString()
                            txtPhone.Text = r("phone").ToString()
                            txtLocation.Text = r("location").ToString()
                            cboBusinessType.SelectedItem = r("business_type").ToString()
                            cboCurrency.SelectedItem = r("currency").ToString()
                            txtStartBalance.Text = r("start_balance").ToString()
                            txtMonthlyBudget.Text = r("monthly_budget").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            ShowMessage("Could not load profile: " & ex.Message, False)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim startBalance As Decimal
        Dim budget As Decimal

        If String.IsNullOrWhiteSpace(txtBusinessName.Text) OrElse
           cboBusinessType.SelectedIndex = -1 OrElse
           cboCurrency.SelectedIndex = -1 Then
            ShowMessage("Enter the business name, type and currency.", False)
            Return
        End If

        If Not Decimal.TryParse(txtStartBalance.Text, startBalance) OrElse
           Not Decimal.TryParse(txtMonthlyBudget.Text, budget) OrElse
           startBalance < 0 OrElse budget < 0 OrElse
           startBalance > 9999999999D OrElse budget > 9999999999D Then
            ShowMessage("Enter valid amounts (0 or more).", False)
            Return
        End If

        Dim sql As String =
            "INSERT INTO business_profile (user_id, business_name, owner_name, phone, business_type, location, currency, start_balance, monthly_budget) " &
            "VALUES (@id, @name, @owner, @phone, @type, @location, @currency, @start, @budget) " &
            "ON DUPLICATE KEY UPDATE business_name=@name, owner_name=@owner, phone=@phone, business_type=@type, " &
            "location=@location, currency=@currency, start_balance=@start, monthly_budget=@budget"

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", UserSession.UserId)
                    cmd.Parameters.AddWithValue("@name", txtBusinessName.Text.Trim())
                    cmd.Parameters.AddWithValue("@owner", txtOwnerName.Text.Trim())
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim())
                    cmd.Parameters.AddWithValue("@type", cboBusinessType.Text)
                    cmd.Parameters.AddWithValue("@location", txtLocation.Text.Trim())
                    cmd.Parameters.AddWithValue("@currency", cboCurrency.Text)
                    cmd.Parameters.AddWithValue("@start", startBalance)
                    cmd.Parameters.AddWithValue("@budget", budget)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            ShowMessage("Profile saved.", True)
        Catch ex As MySqlException
            ShowMessage("Could not save: " & ex.Message, False)
        End Try
    End Sub

    Private Sub ShowMessage(message As String, success As Boolean)
        lblMessage.ForeColor = If(success, Color.LightGreen, Color.Salmon)
        lblMessage.Text = message
    End Sub

    Private Sub frmProfile_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

End Class