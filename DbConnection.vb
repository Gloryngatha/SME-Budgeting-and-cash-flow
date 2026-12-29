Imports MySql.Data.MySqlClient
Imports dotenv.net

Module DbConnection

    Public Sub LoadSettings()
        dotenv.net.DotEnv.Fluent().WithProbeForEnv(6).Load()
    End Sub

    Private Function Env(key As String) As String
        Return Environment.GetEnvironmentVariable(key)
    End Function

    Public Function GetConnectionString() As String
        Return "Server=" & Env("DB_SERVER") &
               ";Port=" & Env("DB_PORT") &
               ";Database=" & Env("DB_NAME") &
               ";Uid=" & Env("DB_USER") &
               ";Pwd=" & Env("DB_PASSWORD") & ";"
    End Function

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(GetConnectionString())
    End Function

    Public Async Function TestConnectionAsync() As Task(Of Boolean)
        Try
            Using conn As MySqlConnection = GetConnection()
                Await conn.OpenAsync()
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

End Module