Imports Microsoft.AspNet.Identity

Public Class CustomAuthorizeAttribute1On1
    Inherits AuthorizeAttribute
    Protected Overrides Function AuthorizeCore(httpContext As HttpContextBase) As Boolean
        If PolicyUtil.IsOneOnOnePermission() Then
            Return True
        End If
        Return False

    End Function

End Class
