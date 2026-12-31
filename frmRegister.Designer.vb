<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRegister
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlRegister = New Panel()
        Label1 = New Label()
        txtPassword = New TextBox()
        lblPassword = New Label()
        txtUsername = New TextBox()
        lblUsername = New Label()
        txtFullName = New TextBox()
        lblFullName = New Label()
        lblTitle = New Label()
        lblConfirm = New Label()
        txtConfirm = New TextBox()
        btnRegister = New Button()
        lblMessage = New Label()
        lnkBackToLogin = New LinkLabel()
        pnlRegister.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlRegister
        ' 
        pnlRegister.BackColor = Color.FromArgb(CByte(170), CByte(11), CByte(37), CByte(69))
        pnlRegister.Controls.Add(lnkBackToLogin)
        pnlRegister.Controls.Add(lblMessage)
        pnlRegister.Controls.Add(btnRegister)
        pnlRegister.Controls.Add(txtConfirm)
        pnlRegister.Controls.Add(lblConfirm)
        pnlRegister.Controls.Add(Label1)
        pnlRegister.Controls.Add(txtPassword)
        pnlRegister.Controls.Add(lblPassword)
        pnlRegister.Controls.Add(txtUsername)
        pnlRegister.Controls.Add(lblUsername)
        pnlRegister.Controls.Add(txtFullName)
        pnlRegister.Controls.Add(lblFullName)
        pnlRegister.Controls.Add(lblTitle)
        pnlRegister.Location = New Point(280, 40)
        pnlRegister.Name = "pnlRegister"
        pnlRegister.Size = New Size(440, 520)
        pnlRegister.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(686, 383)
        Label1.Name = "Label1"
        Label1.Size = New Size(41, 15)
        Label1.TabIndex = 7
        Label1.Text = "Label1"
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(40, 230)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(360, 29)
        txtPassword.TabIndex = 6
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.BackColor = Color.Transparent
        lblPassword.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPassword.ForeColor = Color.White
        lblPassword.Location = New Point(40, 205)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(91, 25)
        lblPassword.TabIndex = 5
        lblPassword.Text = "Password"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.Location = New Point(40, 165)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(360, 29)
        txtUsername.TabIndex = 4
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.BackColor = Color.Transparent
        lblUsername.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUsername.ForeColor = Color.White
        lblUsername.Location = New Point(40, 140)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(98, 25)
        lblUsername.TabIndex = 3
        lblUsername.Text = "Username"
        ' 
        ' txtFullName
        ' 
        txtFullName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFullName.Location = New Point(40, 100)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(360, 29)
        txtFullName.TabIndex = 2
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.BackColor = Color.Transparent
        lblFullName.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFullName.ForeColor = Color.White
        lblFullName.Location = New Point(40, 75)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(100, 25)
        lblFullName.TabIndex = 1
        lblFullName.Text = "Full Name"
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI Black", 21.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(20, 15)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(400, 50)
        lblTitle.TabIndex = 0
        lblTitle.Text = "CREATE ACCOUNT"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblConfirm
        ' 
        lblConfirm.AutoSize = True
        lblConfirm.BackColor = Color.Transparent
        lblConfirm.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblConfirm.ForeColor = Color.White
        lblConfirm.Location = New Point(40, 270)
        lblConfirm.Name = "lblConfirm"
        lblConfirm.Size = New Size(166, 25)
        lblConfirm.TabIndex = 8
        lblConfirm.Text = "Confirm Password"
        ' 
        ' txtConfirm
        ' 
        txtConfirm.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtConfirm.Location = New Point(40, 295)
        txtConfirm.Name = "txtConfirm"
        txtConfirm.Size = New Size(360, 29)
        txtConfirm.TabIndex = 9
        txtConfirm.UseSystemPasswordChar = True
        ' 
        ' btnRegister
        ' 
        btnRegister.BackColor = Color.FromArgb(CByte(46), CByte(204), CByte(113))
        btnRegister.Cursor = Cursors.Hand
        btnRegister.FlatAppearance.BorderSize = 0
        btnRegister.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRegister.ForeColor = Color.FromArgb(CByte(11), CByte(37), CByte(69))
        btnRegister.Location = New Point(40, 350)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(360, 50)
        btnRegister.TabIndex = 10
        btnRegister.Text = "CREATE ACCOUNT"
        btnRegister.UseVisualStyleBackColor = False
        ' 
        ' lblMessage
        ' 
        lblMessage.BackColor = Color.Transparent
        lblMessage.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMessage.ForeColor = Color.FromArgb(CByte(255), CByte(138), CByte(128))
        lblMessage.Location = New Point(40, 410)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(360, 40)
        lblMessage.TabIndex = 11
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lnkBackToLogin
        ' 
        lnkBackToLogin.ActiveLinkColor = Color.FromArgb(CByte(46), CByte(204), CByte(113))
        lnkBackToLogin.BackColor = Color.Transparent
        lnkBackToLogin.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lnkBackToLogin.LinkColor = Color.FromArgb(CByte(201), CByte(214), CByte(232))
        lnkBackToLogin.Location = New Point(40, 460)
        lnkBackToLogin.Name = "lnkBackToLogin"
        lnkBackToLogin.Size = New Size(360, 25)
        lnkBackToLogin.TabIndex = 12
        lnkBackToLogin.TabStop = True
        lnkBackToLogin.Text = "ALready have an account? Login here."
        lnkBackToLogin.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmRegister
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.land_o_lakes_inc_BlXa_riHlp4_unsplash
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(984, 611)
        Controls.Add(pnlRegister)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MinimizeBox = False
        Name = "frmRegister"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Create Account"
        pnlRegister.ResumeLayout(False)
        pnlRegister.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlRegister As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblConfirm As Label
    Friend WithEvents txtConfirm As TextBox
    Friend WithEvents btnRegister As Button
    Friend WithEvents lblMessage As Label
    Friend WithEvents lnkBackToLogin As LinkLabel
End Class
