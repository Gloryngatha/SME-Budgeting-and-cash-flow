Module UserSession
    Public UserId As Integer
    Public Username As String
    Public FullName As String

    ' Second names used by frmLogin
    Public Property CurrentUserId As Integer
        Get
            Return UserId
        End Get
        Set(value As Integer)
            UserId = value
        End Set
    End Property

    Public Property CurrentUsername As String
        Get
            Return Username
        End Get
        Set(value As String)
            Username = value
        End Set
    End Property

    Public Property CurrentFullName As String
        Get
            Return FullName
        End Get
        Set(value As String)
            FullName = value
        End Set
    End Property
End Module