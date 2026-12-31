Public Class Form1

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click

        Dim login As New frmLogin()
        login.Show()
        Me.Hide()

    End Sub

End Class
