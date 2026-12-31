<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        pnlLogin = New Panel()
        lblTitle = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lblMessage = New Label()
        lnkRegister = New LinkLabel()
        pnlLogin.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackColor = Color.FromArgb(CByte(170), CByte(11), CByte(37), CByte(69))
        pnlLogin.Controls.Add(lnkRegister)
        pnlLogin.Controls.Add(lblMessage)
        pnlLogin.Controls.Add(btnLogin)
        pnlLogin.Controls.Add(txtPassword)
        pnlLogin.Controls.Add(lblPassword)
        pnlLogin.Controls.Add(txtUsername)
        pnlLogin.Controls.Add(lblUsername)
        pnlLogin.Controls.Add(lblTitle)
        pnlLogin.Location = New Point(280, 90)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(440, 470)
        pnlLogin.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI Black", 21.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(20, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(400, 50)
        lblTitle.TabIndex = 1
        lblTitle.Text = "WELCOME BACK"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.BackColor = Color.Transparent
        lblUsername.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUsername.ForeColor = Color.FromArgb(CByte(201), CByte(214), CByte(232))
        lblUsername.Location = New Point(40, 100)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(75, 20)
        lblUsername.TabIndex = 2
        lblUsername.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.Location = New Point(40, 128)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(360, 29)
        txtUsername.TabIndex = 3
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.BackColor = Color.Transparent
        lblPassword.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPassword.ForeColor = Color.FromArgb(CByte(201), CByte(214), CByte(232))
        lblPassword.Location = New Point(40, 185)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(70, 20)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(40, 213)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(360, 29)
        txtPassword.TabIndex = 5
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(46), CByte(204), CByte(113))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.FromArgb(CByte(11), CByte(37), CByte(69))
        btnLogin.Location = New Point(40, 270)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(360, 50)
        btnLogin.TabIndex = 6
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblMessage
        ' 
        lblMessage.BackColor = Color.Transparent
        lblMessage.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMessage.ForeColor = Color.FromArgb(CByte(255), CByte(138), CByte(128))
        lblMessage.Location = New Point(40, 330)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(360, 40)
        lblMessage.TabIndex = 7
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lnkRegister
        ' 
        lnkRegister.ActiveLinkColor = Color.FromArgb(CByte(46), CByte(204), CByte(113))
        lnkRegister.BackColor = Color.Transparent
        lnkRegister.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lnkRegister.LinkColor = Color.FromArgb(CByte(201), CByte(214), CByte(232))
        lnkRegister.Location = New Point(40, 395)
        lnkRegister.Name = "lnkRegister"
        lnkRegister.Size = New Size(360, 25)
        lnkRegister.TabIndex = 8
        lnkRegister.TabStop = True
        lnkRegister.Text = "Don't have an account? Register here"
        lnkRegister.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.land_o_lakes_inc_BlXa_riHlp4_unsplash
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(984, 611)
        Controls.Add(pnlLogin)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblMessage As Label
    Friend WithEvents lnkRegister As LinkLabel
End Class
