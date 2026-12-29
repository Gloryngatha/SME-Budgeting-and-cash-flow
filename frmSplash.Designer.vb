<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSplash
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
        lblAppName = New Label()
        lblStatus = New Label()
        ProgressBar1 = New ProgressBar()
        btnRetry = New Button()
        SuspendLayout()
        ' 
        ' lblAppName
        ' 
        lblAppName.BackColor = Color.Transparent
        lblAppName.Font = New Font("Segoe UI Black", 26.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblAppName.ForeColor = Color.White
        lblAppName.Location = New Point(20, 140)
        lblAppName.Name = "lblAppName"
        lblAppName.Size = New Size(760, 70)
        lblAppName.TabIndex = 0
        lblAppName.Text = "SME BUDGETING & CASHFLOW"
        lblAppName.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblStatus
        ' 
        lblStatus.BackColor = Color.Transparent
        lblStatus.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblStatus.ForeColor = Color.FromArgb(CByte(201), CByte(214), CByte(232))
        lblStatus.Location = New Point(20, 220)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(760, 30)
        lblStatus.TabIndex = 1
        lblStatus.Text = "Loading . . ."
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(150, 280)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(500, 12)
        ProgressBar1.TabIndex = 2
        ' 
        ' btnRetry
        ' 
        btnRetry.BackColor = Color.FromArgb(CByte(46), CByte(204), CByte(113))
        btnRetry.FlatStyle = FlatStyle.Flat
        btnRetry.ForeColor = Color.FromArgb(CByte(11), CByte(37), CByte(69))
        btnRetry.Location = New Point(330, 330)
        btnRetry.Name = "btnRetry"
        btnRetry.Size = New Size(140, 40)
        btnRetry.TabIndex = 3
        btnRetry.Text = "RETRY"
        btnRetry.UseVisualStyleBackColor = False
        btnRetry.Visible = False
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(11), CByte(37), CByte(69))
        ClientSize = New Size(784, 411)
        Controls.Add(btnRetry)
        Controls.Add(ProgressBar1)
        Controls.Add(lblStatus)
        Controls.Add(lblAppName)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmSplash"
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblAppName As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents btnRetry As Button
End Class
