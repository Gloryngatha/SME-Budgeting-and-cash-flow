<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProfile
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
        pnlProfile = New Panel()
        lblOwnerName = New Label()
        Me.txtMonthlyBudget = New System.Windows.Forms.TextBox()
        lblMonthlyBudget = New Label()
        txtStartBalance = New TextBox()
        lblStartBalance = New Label()
        cboCurrency = New ComboBox()
        lblCurrency = New Label()
        cboBusinessType = New ComboBox()
        lblBusinessType = New Label()
        txtLocation = New TextBox()
        lblLocation = New Label()
        txtPhone = New TextBox()
        lblPhone = New Label()
        txtOwnerName = New TextBox()
        txtBusinessName = New TextBox()
        lblBusinessName = New Label()
        lblTitle = New Label()
        btnSave = New Button()
        lblMessage = New Label()
        pnlProfile.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlProfile
        ' 
        pnlProfile.BackColor = Color.FromArgb(CByte(170), CByte(11), CByte(37), CByte(69))
        pnlProfile.Controls.Add(lblMessage)
        pnlProfile.Controls.Add(btnSave)
        pnlProfile.Controls.Add(lblOwnerName)
        pnlProfile.Controls.Add(Me.txtMonthlyBudget)
        pnlProfile.Controls.Add(lblMonthlyBudget)
        pnlProfile.Controls.Add(txtStartBalance)
        pnlProfile.Controls.Add(lblStartBalance)
        pnlProfile.Controls.Add(cboCurrency)
        pnlProfile.Controls.Add(lblCurrency)
        pnlProfile.Controls.Add(cboBusinessType)
        pnlProfile.Controls.Add(lblBusinessType)
        pnlProfile.Controls.Add(txtLocation)
        pnlProfile.Controls.Add(lblLocation)
        pnlProfile.Controls.Add(txtPhone)
        pnlProfile.Controls.Add(lblPhone)
        pnlProfile.Controls.Add(txtOwnerName)
        pnlProfile.Controls.Add(txtBusinessName)
        pnlProfile.Controls.Add(lblBusinessName)
        pnlProfile.Controls.Add(lblTitle)
        pnlProfile.Location = New Point(150, 55)
        pnlProfile.Name = "pnlProfile"
        pnlProfile.Size = New Size(700, 540)
        pnlProfile.TabIndex = 0
        ' 
        ' lblOwnerName
        ' 
        lblOwnerName.AutoSize = True
        lblOwnerName.BackColor = Color.Transparent
        lblOwnerName.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblOwnerName.ForeColor = Color.White
        lblOwnerName.Location = New Point(40, 116)
        lblOwnerName.Name = "lblOwnerName"
        lblOwnerName.Size = New Size(125, 25)
        lblOwnerName.TabIndex = 17
        lblOwnerName.Text = "Owner Name"
        ' 
        ' txtMonthlyBudget
        ' 
        Me.txtMonthlyBudget.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Me.txtMonthlyBudget.Location = New Point(205, 364)
        Me.txtMonthlyBudget.Name = "txtMonthlyBudget"
        Me.txtMonthlyBudget.Size = New Size(360, 29)
        Me.txtMonthlyBudget.TabIndex = 16
        ' 
        ' lblMonthlyBudget
        ' 
        lblMonthlyBudget.AutoSize = True
        lblMonthlyBudget.BackColor = Color.Transparent
        lblMonthlyBudget.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMonthlyBudget.ForeColor = Color.White
        lblMonthlyBudget.Location = New Point(0, 364)
        lblMonthlyBudget.Name = "lblMonthlyBudget"
        lblMonthlyBudget.Size = New Size(199, 25)
        lblMonthlyBudget.TabIndex = 15
        lblMonthlyBudget.Text = "Monthly Budget Limit"
        ' 
        ' txtStartBalance
        ' 
        txtStartBalance.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtStartBalance.Location = New Point(188, 312)
        txtStartBalance.Name = "txtStartBalance"
        txtStartBalance.Size = New Size(360, 29)
        txtStartBalance.TabIndex = 14
        ' 
        ' lblStartBalance
        ' 
        lblStartBalance.AutoSize = True
        lblStartBalance.BackColor = Color.Transparent
        lblStartBalance.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStartBalance.ForeColor = Color.White
        lblStartBalance.Location = New Point(31, 312)
        lblStartBalance.Name = "lblStartBalance"
        lblStartBalance.Size = New Size(151, 25)
        lblStartBalance.TabIndex = 13
        lblStartBalance.Text = "Starting Balance"
        ' 
        ' cboCurrency
        ' 
        cboCurrency.DropDownStyle = ComboBoxStyle.DropDownList
        cboCurrency.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboCurrency.FormattingEnabled = True
        cboCurrency.Location = New Point(160, 270)
        cboCurrency.Name = "cboCurrency"
        cboCurrency.Size = New Size(121, 23)
        cboCurrency.TabIndex = 12
        ' 
        ' lblCurrency
        ' 
        lblCurrency.AutoSize = True
        lblCurrency.BackColor = Color.Transparent
        lblCurrency.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCurrency.ForeColor = Color.White
        lblCurrency.Location = New Point(52, 265)
        lblCurrency.Name = "lblCurrency"
        lblCurrency.Size = New Size(89, 25)
        lblCurrency.TabIndex = 11
        lblCurrency.Text = "Currency"
        ' 
        ' cboBusinessType
        ' 
        cboBusinessType.DropDownStyle = ComboBoxStyle.DropDownList
        cboBusinessType.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboBusinessType.FormattingEnabled = True
        cboBusinessType.Location = New Point(188, 231)
        cboBusinessType.Name = "cboBusinessType"
        cboBusinessType.Size = New Size(121, 23)
        cboBusinessType.TabIndex = 10
        ' 
        ' lblBusinessType
        ' 
        lblBusinessType.AutoSize = True
        lblBusinessType.BackColor = Color.Transparent
        lblBusinessType.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBusinessType.ForeColor = Color.White
        lblBusinessType.Location = New Point(41, 229)
        lblBusinessType.Name = "lblBusinessType"
        lblBusinessType.Size = New Size(129, 25)
        lblBusinessType.TabIndex = 9
        lblBusinessType.Text = "Business Type"
        ' 
        ' txtLocation
        ' 
        txtLocation.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLocation.Location = New Point(188, 189)
        txtLocation.Name = "txtLocation"
        txtLocation.Size = New Size(360, 29)
        txtLocation.TabIndex = 8
        ' 
        ' lblLocation
        ' 
        lblLocation.AutoSize = True
        lblLocation.BackColor = Color.Transparent
        lblLocation.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLocation.ForeColor = Color.White
        lblLocation.Location = New Point(29, 186)
        lblLocation.Name = "lblLocation"
        lblLocation.Size = New Size(162, 25)
        lblLocation.TabIndex = 7
        lblLocation.Text = "Business Location"
        ' 
        ' txtPhone
        ' 
        txtPhone.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPhone.Location = New Point(188, 154)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(230, 29)
        txtPhone.TabIndex = 6
        ' 
        ' lblPhone
        ' 
        lblPhone.AutoSize = True
        lblPhone.BackColor = Color.Transparent
        lblPhone.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPhone.ForeColor = Color.White
        lblPhone.Location = New Point(40, 154)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(142, 25)
        lblPhone.TabIndex = 5
        lblPhone.Text = "Phone Number"
        ' 
        ' txtOwnerName
        ' 
        txtOwnerName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtOwnerName.Location = New Point(188, 116)
        txtOwnerName.Name = "txtOwnerName"
        txtOwnerName.Size = New Size(360, 29)
        txtOwnerName.TabIndex = 4
        ' 
        ' txtBusinessName
        ' 
        txtBusinessName.Location = New Point(188, 77)
        txtBusinessName.Name = "txtBusinessName"
        txtBusinessName.Size = New Size(360, 23)
        txtBusinessName.TabIndex = 2
        ' 
        ' lblBusinessName
        ' 
        lblBusinessName.AutoSize = True
        lblBusinessName.BackColor = Color.Transparent
        lblBusinessName.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBusinessName.ForeColor = Color.White
        lblBusinessName.Location = New Point(41, 77)
        lblBusinessName.Name = "lblBusinessName"
        lblBusinessName.Size = New Size(141, 25)
        lblBusinessName.TabIndex = 1
        lblBusinessName.Text = "Business Name"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(40, 14)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(273, 40)
        lblTitle.TabIndex = 0
        lblTitle.Text = "BUSINESS PROFILE"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(46), CByte(204), CByte(113))
        btnSave.Cursor = Cursors.Hand
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSave.ForeColor = Color.FromArgb(CByte(11), CByte(37), CByte(69))
        btnSave.Location = New Point(85, 411)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(300, 50)
        btnSave.TabIndex = 18
        btnSave.Text = "SAVE PROFILE"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' lblMessage
        ' 
        lblMessage.BackColor = Color.Transparent
        lblMessage.ForeColor = Color.FromArgb(CByte(255), CByte(138), CByte(128))
        lblMessage.Location = New Point(18, 481)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(620, 30)
        lblMessage.TabIndex = 19
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmProfile
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CadetBlue
        BackgroundImage = My.Resources.Resources.land_o_lakes_inc_BlXa_riHlp4_unsplash
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(984, 611)
        Controls.Add(pnlProfile)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmProfile"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Business Profile"
        pnlProfile.ResumeLayout(False)
        pnlProfile.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlProfile As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblBusinessName As Label
    Friend WithEvents txtBusinessName As TextBox
    Friend WithEvents txtOwnerName As TextBox
    Friend WithEvents lblPhone As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents lblLocation As Label
    Friend WithEvents lblBusinessType As Label
    Friend WithEvents txtLocation As TextBox
    Friend WithEvents cboBusinessType As ComboBox
    Friend WithEvents lblCurrency As Label
    Friend WithEvents cboCurrency As ComboBox
    Friend WithEvents lblStartBalance As Label
    Friend WithEvents txtStartBalance As TextBox
    Friend WithEvents txtMonthlyBudget As System.Windows.Forms.TextBox
    Friend WithEvents lblMonthlyBudget As Label
    Friend WithEvents lblOwnerName As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents lblMessage As Label
End Class
