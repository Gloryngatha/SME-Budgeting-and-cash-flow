<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        pnlname = New Panel()
        btnStart = New Button()
        lblSubHeading = New Label()
        lblHeading = New Label()
        pnlname.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlname
        ' 
        pnlname.BackColor = Color.FromArgb(CByte(204), CByte(11), CByte(37), CByte(69))
        pnlname.Controls.Add(btnStart)
        pnlname.Controls.Add(lblSubHeading)
        pnlname.Controls.Add(lblHeading)
        pnlname.Location = New Point(-3, -1)
        pnlname.Name = "pnlname"
        pnlname.Size = New Size(808, 459)
        pnlname.TabIndex = 0
        ' 
        ' btnStart
        ' 
        btnStart.BackColor = Color.FromArgb(CByte(46), CByte(204), CByte(113))
        btnStart.Cursor = Cursors.Hand
        btnStart.FlatAppearance.BorderSize = 0
        btnStart.FlatStyle = FlatStyle.Flat
        btnStart.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnStart.ForeColor = Color.FromArgb(CByte(11), CByte(37), CByte(69))
        btnStart.Location = New Point(290, 290)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(220, 55)
        btnStart.TabIndex = 2
        btnStart.Text = "GET STARTED"
        btnStart.UseVisualStyleBackColor = False
        ' 
        ' lblSubHeading
        ' 
        lblSubHeading.BackColor = Color.Transparent
        lblSubHeading.Font = New Font("Segoe UI Black", 14.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblSubHeading.ForeColor = Color.FromArgb(CByte(201), CByte(214), CByte(232))
        lblSubHeading.Location = New Point(30, 170)
        lblSubHeading.Name = "lblSubHeading"
        lblSubHeading.Size = New Size(740, 80)
        lblSubHeading.TabIndex = 1
        lblSubHeading.Text = "Helps Small Business track their spending,spot overspending," & vbCrLf & " avoid losses, and stay on budget        "
        lblSubHeading.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblHeading
        ' 
        lblHeading.BackColor = Color.Transparent
        lblHeading.Font = New Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeading.ForeColor = Color.White
        lblHeading.Location = New Point(30, 40)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(740, 120)
        lblHeading.TabIndex = 0
        lblHeading.Text = "TAKE CONTROL OF YOUR BUSINESS CASHFLOW AND DAILY BUDGET"
        lblHeading.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(pnlname)
        Name = "Form1"
        Text = "Form1"
        pnlname.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlname As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblSubHeading As Label
    Friend WithEvents btnStart As Button

End Class
