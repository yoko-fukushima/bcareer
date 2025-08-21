Imports System.Security.Claims
Imports System.Security.Principal
Imports System.IO
Imports System.Web
Imports System.Web.Mvc
Imports Moq

Public Class SetContextUtil
    Public Shared Function SetMockAdmin(corpSEQ As Integer, userSEQ As Integer) As Mock(Of ControllerContext)
        Dim username = "admin"
        Return SetUser(corpSEQ, userSEQ, username, "Admin")
    End Function

    Public Shared Function SetMockGeneral(corpSEQ As Integer, userSEQ As Integer) As Mock(Of ControllerContext)
        Dim username = "general"
        Return setUser(corpSEQ, userSEQ, username, "General")
    End Function

    Private Shared Function SetUser(corpSEQ, userSEQ, username, role) As Mock(Of ControllerContext)
        ' ControllerContextを生成
        Dim controllerContext = New Mock(Of ControllerContext)()
        Dim session = New Mock(Of HttpSessionStateBase)()
        controllerContext.Setup(Function(p) p.HttpContext.Session).Returns(session.Object)

        ' Identityを生成し、GetUserID()が出来る様にClaimをセットする。
        Dim identity = New GenericIdentity(username)
        Dim claims = New List(Of Claim)
        claims.Add(New Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", username))
        claims.Add(New Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", userSEQ))
        ' オリジナルのClaim
        claims.Add(New Claim("事業所SEQ", corpSEQ))
        claims.Add(New Claim("Email", "dummy@example.com"))
        claims.Add(New Claim("UserName", username))
        claims.Add(New Claim("Name", username))
        identity.AddClaims(claims)

        ' Principalを生成し、HttpContextのUserにセットする。
        Dim principal = New GenericPrincipal(identity, Nothing)
        controllerContext.Setup(Function(p) p.HttpContext.User).Returns(principal)
        controllerContext.Setup(Function(p) p.HttpContext.User.IsInRole(role)).Returns(True)

        ' HttpContext.Current.Userをセットする
        Dim request As HttpRequest = New HttpRequest("", "http://dummy.com", "")
        Dim response As HttpResponse = New HttpResponse(New StringWriter())
        Dim context = New HttpContext(request, response)
        HttpContext.Current = context
        HttpContext.Current.User = principal

        ' ControllerContextを返す
        Return controllerContext
    End Function
End Class
