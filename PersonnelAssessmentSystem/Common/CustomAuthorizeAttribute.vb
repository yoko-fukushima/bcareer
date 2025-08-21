Public Class CustomAuthorizeAdminAttribute
    Inherits AuthorizeAttribute
    Protected Overrides Function AuthorizeCore(httpContext As HttpContextBase) As Boolean
        If PolicyUtil.IsAdmin() OrElse PolicyUtil.IsAdminPermission() Then
            PolicyUtil.SetSessionPermission(True)
            Return True
        End If
        PolicyUtil.SetSessionPermission(False)
        Return False
    End Function

End Class
