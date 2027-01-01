Imports MySql.Data.MySqlClient

Public Class frmDashboard

    Private lblBalance, lblIncome, lblExpenses, lblBudget, lblWarning As Label
    Private pnlBarFill As Panel
    Private dgvRecent, dgvCategories As DataGridView
    Private btnAddIncome, btnAddExpense, btnEditProfile As Button

    Private ReadOnly Navy As Color = ColorTranslator.FromHtml("#0B2545")
    Private ReadOnly CardColor As Color = ColorTranslator.FromHtml("#16365F")
    Private ReadOnly Green As Color = ColorTranslator.FromHtml("#2ECC71")
    Private ReadOnly LightBlue As Color = ColorTranslator.FromHtml("#C9D6E8")

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Dashboard"
        ClientSize = New Size(1000, 640)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        BackColor = Navy

        NewLabel("DASHBOARD", 20, 15, 18, Color.White, Me)

        lblBalance = NewCard("Current balance", 20, Color.White)
        lblIncome = NewCard("Income this month", 348, Green)
        lblExpenses = NewCard("Expenses this month", 676, Color.Salmon)

        lblBudget = NewLabel("Monthly budget", 20, 165, 11, Color.White, Me)
        Dim pnlBarBack As New Panel With {.Location = New Point(20, 192), .Size = New Size(960, 16), .BackColor = CardColor}
        pnlBarFill = New Panel With {.Size = New Size(0, 16), .BackColor = Green}
        pnlBarBack.Controls.Add(pnlBarFill)
        Controls.Add(pnlBarBack)
        lblWarning = NewLabel("", 20, 220, 11, Color.Orange, Me)

        NewLabel("Recent transactions", 20, 260, 12, LightBlue, Me)
        dgvRecent = NewGrid(20, 290, 600, "Date", "Type", "Category", "Amount")

        NewLabel("Spending this month", 636, 260, 12, LightBlue, Me)
        dgvCategories = NewGrid(636, 290, 344, "Category", "Total")

        btnAddIncome = NewButton("+ Add Income", 20, Green)
        btnAddExpense = NewButton("+ Add Expense", 200, Green)
        btnEditProfile = NewButton("Edit Profile", 380, LightBlue)

        AddHandler btnAddIncome.Click, Sub() AddEntry("Income")
        AddHandler btnAddExpense.Click, Sub() AddEntry("Expense")
        AddHandler btnEditProfile.Click, Sub() EditProfile()

        LoadData()
    End Sub

    Private Sub LoadData()
        Dim currency As String = ""
        Dim startBalance, budget As Decimal
        Dim totalIncome, totalExpenses As Decimal
        Dim monthIncome, monthExpenses As Decimal
        Dim monthStart As New Date(Date.Today.Year, Date.Today.Month, 1)

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Using cmd = NewCommand("SELECT currency, start_balance, monthly_budget FROM business_profile WHERE user_id=@id", conn, monthStart)
                    Using r = cmd.ExecuteReader()
                        If r.Read() Then
                            currency = r("currency").ToString()
                            startBalance = Convert.ToDecimal(r("start_balance"))
                            budget = Convert.ToDecimal(r("monthly_budget"))
                        End If
                    End Using
                End Using

                Dim totalsSql As String =
                    "SELECT COALESCE(SUM(CASE WHEN type='Income' THEN amount END),0) AS all_in, " &
                    "COALESCE(SUM(CASE WHEN type='Expense' THEN amount END),0) AS all_out, " &
                    "COALESCE(SUM(CASE WHEN type='Income' AND transaction_date>=@from AND transaction_date<@to THEN amount END),0) AS month_in, " &
                    "COALESCE(SUM(CASE WHEN type='Expense' AND transaction_date>=@from AND transaction_date<@to THEN amount END),0) AS month_out " &
                    "FROM transactions WHERE user_id=@id"

                Using cmd = NewCommand(totalsSql, conn, monthStart)
                    Using r = cmd.ExecuteReader()
                        If r.Read() Then
                            totalIncome = Convert.ToDecimal(r("all_in"))
                            totalExpenses = Convert.ToDecimal(r("all_out"))
                            monthIncome = Convert.ToDecimal(r("month_in"))
                            monthExpenses = Convert.ToDecimal(r("month_out"))
                        End If
                    End Using
                End Using

                dgvRecent.Rows.Clear()
                Using cmd = NewCommand("SELECT transaction_date, type, category, amount FROM transactions WHERE user_id=@id ORDER BY transaction_date DESC, transaction_id DESC LIMIT 10", conn, monthStart)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            dgvRecent.Rows.Add(Convert.ToDateTime(r("transaction_date")).ToString("dd MMM yyyy"), r("type"), r("category"), Convert.ToDecimal(r("amount")).ToString("N2"))
                        End While
                    End Using
                End Using

                dgvCategories.Rows.Clear()
                Using cmd = NewCommand("SELECT category, SUM(amount) AS total FROM transactions WHERE user_id=@id AND type='Expense' AND transaction_date>=@from AND transaction_date<@to GROUP BY category ORDER BY total DESC", conn, monthStart)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            dgvCategories.Rows.Add(r("category"), Convert.ToDecimal(r("total")).ToString("N2"))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Could not load the dashboard: " & ex.Message)
            Return
        End Try

        Dim currentBalance As Decimal = startBalance + totalIncome - totalExpenses
        Dim percentUsed As Decimal = 0
        If budget > 0 Then percentUsed = monthExpenses / budget * 100

        lblBalance.Text = currency & " " & currentBalance.ToString("N2")
        lblIncome.Text = currency & " " & monthIncome.ToString("N2")
        lblExpenses.Text = currency & " " & monthExpenses.ToString("N2")
        lblBudget.Text = $"Monthly budget: {monthExpenses:N2} of {budget:N2} ({percentUsed:N0}% used)"
        pnlBarFill.Width = CInt(Math.Min(percentUsed, 100D) * 9.6D)

        If budget = 0 Then
            pnlBarFill.BackColor = Green
            lblWarning.Text = "Set a monthly budget in your profile."
        ElseIf percentUsed > 100 Then
            pnlBarFill.BackColor = Color.Red
            lblWarning.Text = "Warning: you are over your budget."
        ElseIf percentUsed >= 80 Then
            pnlBarFill.BackColor = Color.Orange
            lblWarning.Text = "Careful: you have used at least 80% of your budget."
        Else
            pnlBarFill.BackColor = Green
            lblWarning.Text = ""
        End If
    End Sub

    Private Function NewCommand(sql As String, conn As MySqlConnection, monthStart As Date) As MySqlCommand
        Dim cmd As New MySqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@id", UserSession.UserId)
        cmd.Parameters.AddWithValue("@from", monthStart)
        cmd.Parameters.AddWithValue("@to", monthStart.AddMonths(1))
        Return cmd
    End Function

    Private Sub AddEntry(kind As String)
        Using entryForm As New frmTransaction(kind)
            If entryForm.ShowDialog(Me) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub EditProfile()
        Using profileForm As New frmProfile()
            profileForm.ShowDialog(Me)
        End Using
        LoadData()
    End Sub

    Private Sub frmDashboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Private Function NewLabel(caption As String, x As Integer, y As Integer, fontSize As Integer, colour As Color, holder As Control) As Label
        Dim lbl As New Label With {.Text = caption, .Location = New Point(x, y), .AutoSize = True, .ForeColor = colour, .BackColor = Color.Transparent, .Font = New Font("Segoe UI", fontSize, FontStyle.Bold)}
        holder.Controls.Add(lbl)
        Return lbl
    End Function

    Private Function NewCard(caption As String, x As Integer, colour As Color) As Label
        Dim card As New Panel With {.Location = New Point(x, 65), .Size = New Size(304, 85), .BackColor = CardColor}
        Controls.Add(card)
        NewLabel(caption, 12, 8, 10, LightBlue, card)
        Return NewLabel("0.00", 12, 35, 18, colour, card)
    End Function

    Private Function NewGrid(x As Integer, y As Integer, width As Integer, ParamArray headings() As String) As DataGridView
        Dim grid As New DataGridView With {.Location = New Point(x, y), .Size = New Size(width, 260), .ReadOnly = True, .AllowUserToAddRows = False, .RowHeadersVisible = False, .BackgroundColor = Color.White, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}
        For Each heading As String In headings
            grid.Columns.Add(heading, heading)
        Next
        Controls.Add(grid)
        Return grid
    End Function

    Private Function NewButton(caption As String, x As Integer, colour As Color) As Button
        Dim btn As New Button With {.Text = caption, .Location = New Point(x, 575), .Size = New Size(165, 45), .BackColor = colour, .ForeColor = Navy, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 11, FontStyle.Bold)}
        Controls.Add(btn)
        Return btn
    End Function
    Private Sub frmDashboard_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM business_profile WHERE user_id=@id", conn)
                    cmd.Parameters.AddWithValue("@id", UserSession.UserId)
                    If Convert.ToInt32(cmd.ExecuteScalar()) = 0 Then EditProfile()
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Could not check your profile: " & ex.Message)
        End Try
    End Sub
End Class