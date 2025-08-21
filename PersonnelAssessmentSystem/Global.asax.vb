Imports System.ComponentModel.DataAnnotations
Imports System.Web.Optimization

Public Class MvcApplication
    Inherits System.Web.HttpApplication

    Protected Sub Application_Start()
        AreaRegistration.RegisterAllAreas()
        FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters)
        RouteConfig.RegisterRoutes(RouteTable.Routes)
        BundleConfig.RegisterBundles(BundleTable.Bundles)
        log4net.Config.XmlConfigurator.Configure()

        DefaultModelBinder.ResourceClassKey = "Messages"
        DataAnnotationsModelValidatorProvider.RegisterAdapter(GetType(RequiredAttribute), GetType(CustomRequiredAttributeAdapter))
        DataAnnotationsModelValidatorProvider.RegisterAdapter(GetType(StringLengthAttribute), GetType(CustomStringLengthAttributeAdapter))
        DataAnnotationsModelValidatorProvider.RegisterAdapter(GetType(RangeAttribute), GetType(CustomRangeAttributeAdapter))
    End Sub

    Protected Sub Application_PostAcquireRequestState(sender As Object, e As EventArgs)
        If HttpContext.Current.Handler IsNot Nothing AndAlso
           TypeOf HttpContext.Current.Handler Is System.Web.Mvc.MvcHandler Then

            Dim currentUrl As String = Request.Url.AbsolutePath
            Dim currentPnQUrl As String = Request.Url.PathAndQuery

            If currentUrl.Equals("/") Then
                If currentPnQUrl.Contains("?adminPermission") Then
                    Dim adminPermission As String = Request.QueryString("adminPermission")
                    If Not String.IsNullOrEmpty(adminPermission) Then
                        PolicyUtil.SetCurrentSessionPermission(adminPermission)
                    End If
                Else
                    Dim currentPermission = HttpContext.Current.Session("IsAdminPermission")
                    PolicyUtil.SetCurrentSessionPermission(currentPermission)
                End If
            End If

            PolicyUtil.SetSessionPermission(False)
        End If

    End Sub
End Class
