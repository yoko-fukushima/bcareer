Imports System.Globalization
Imports System.Security.Claims
Imports System.Security.Principal
Imports System.Web

Public Module HttpContextHelper
    Public Function CreateCurrentContextIdentity(currentPersonId As Integer, ParamArray roles As String()) As HttpContext
        Dim identity = New GenericIdentity(String.Empty)
        identity.AddClaim(New Claim(ClaimTypes.NameIdentifier, currentPersonId.ToString(CultureInfo.InvariantCulture)))

        If roles.Any() Then
            identity.AddClaims(roles.[Select](Function(x) New Claim(ClaimTypes.Role, x, ClaimValueTypes.String)))
        End If

        Dim context = New HttpContext(New HttpRequest("C:\", "http://tempuri.org", Nothing), New HttpResponse(Nothing)) With {
            .User = New GenericPrincipal(identity, New String() {})
        }

        Return context
    End Function
End Module

