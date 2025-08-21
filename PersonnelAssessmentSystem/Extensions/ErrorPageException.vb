Imports System.Web.Optimization

Namespace Exception
    Public Class ErrorPageException
        Inherits System.Exception
        Public Sub New(ByVal msg As String)
            MyBase.New(msg)
        End Sub
    End Class
    Public Class ResourceNotFoundException
        Inherits ErrorPageException
        Public Sub New(ByVal msg As String)
            MyBase.New(msg)
        End Sub
    End Class
    Public Class UnauthorizedException
        Inherits ErrorPageException
        Public Sub New(ByVal msg As String)
            MyBase.New(msg)
        End Sub
    End Class
End Namespace
