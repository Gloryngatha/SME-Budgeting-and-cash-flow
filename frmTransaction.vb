Imports MySql.Data.MySqlClient

Public Class frmTransaction

    Private ReadOnly transactionType As String
    Private cboCategory As ComboBox
    Private txtAmount, txtNote As TextBox
    Private dtpDate As DateTimePicker
    Private btnSave As Button
    Private lblMessage As Label

    Public Sub New(kind As String)
        InitializeComponent()
        transactionType = kind
    End Sub

    Private Sub frmTransaction_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Add " & transactionType
        ClientSize = New Size(400, 390)
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        BackColor = ColorTranslator.FromHtml("#0B2545")

        NewLabel("Category", 20)
        cboCategory = New ComboBox With {.Location = New Point(30, 45), .Width = 340, .DropDownStyle = ComboBoxStyle.DropDownList}
        If transactionType = "Income" Then
            cboCategory.Items.AddRange(New String() {"Sales", "Services", "Loan", "Other"})
        Else
            cboCategory.Items.AddRange(New String() {"Rent", "Stock", "Transport", "Salaries", "Utilities", "Other"})
        End If

        NewLabel("Amount", 85)
        txtAmount = New TextBox With {.Location = New Point(30, 110), .Width = 340}

        NewLabel("Date", 150)
        dtpDate = New DateTimePicker With {.Location = New Point(30, 175), .Width = 340, .MaxDate = Date.Today}

        NewLabel("Note (optional)", 215)
        txtNote = New TextBox With {.Location = New Point(30, 240), .Width = 340, .MaxLength = 200}

        btnSave = New Button With {.Text = "SAVE", .Location = New Point(30, 290), .Size = New Size(340, 45), .FlatStyle = FlatStyle.Flat, .BackColor = ColorTranslator.FromHtml("#2ECC71"), .ForeColor = BackColor}
        AddHandler btnSave.Click, AddressOf SaveTransaction
        AcceptButton = btnSave

        lblMessage = New Label With {.Location = New Point(30, 345), .Size = New Size(340, 30), .ForeColor = Color.Salmon, .TextAlign = ContentAlignment.MiddleCenter}

        Controls.AddRange(New Control() {cboCategory, txtAmount, dtpDate, txtNote, btnSave, lblMessage})
    End Sub

    Private Sub NewLabel(caption As String, y As Integer)
        Controls.Add(New Label With {.Text = caption, .Location = New Point(30, y), .AutoSize = True, .ForeColor = Color.White})
    End Sub

    Private Sub SaveTransaction(sender As Object, e As EventArgs)
        Dim amount As Decimal

        If cboCategory.SelectedIndex = -1 Then
            lblMessage.Text = "Choose a category."
            Return
        End If

        If Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0 OrElse amount > 9999999999D Then
            lblMessage.Text = "Enter an amount greater than 0."
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim sql As String = "INSERT INTO transactions (user_id, type, category, amount, transaction_date, note) VALUES (@id, @type, @category, @amount, @date, @note)"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", UserSession.UserId)
                    cmd.Parameters.AddWithValue("@type", transactionType)
                    cmd.Parameters.AddWithValue("@category", cboCategory.Text)
                    cmd.Parameters.AddWithValue("@amount", amount)
                    cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date)
                    cmd.Parameters.AddWithValue("@note", txtNote.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            DialogResult = DialogResult.OK
        Catch ex As MySqlException
            lblMessage.Text = "Could not save the entry."
        End Try
    End Sub

End Class