Public Class frmSplash

    Private Async Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSettings()
        Await TryConnectAsync()
    End Sub

    Private Async Function TryConnectAsync() As Task
        btnRetry.Visible = False
        ProgressBar1.Style = ProgressBarStyle.Marquee
        lblStatus.Text = "Connecting to database..."

        Dim connectTask As Task(Of Boolean) = TestConnectionAsync()
        Await Task.Delay(1500)   ' keeps the splash visible for at least 1.5 seconds
        Dim ok As Boolean = Await connectTask

        If ok Then
            lblStatus.Text = "Connected!"
            Await Task.Delay(500)
            Dim welcome As New Form1()
            welcome.Show()
            Me.Hide()
        Else
            ProgressBar1.Style = ProgressBarStyle.Blocks
            ProgressBar1.Value = 0
            lblStatus.Text = "Could not reach the database. Start MySQL, then click Retry."
            btnRetry.Visible = True
        End If
    End Function

    Private Async Sub btnRetry_Click(sender As Object, e As EventArgs) Handles btnRetry.Click
        Await TryConnectAsync()
    End Sub

End Class