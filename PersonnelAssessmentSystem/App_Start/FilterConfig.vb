Imports System.Web
Imports System.Web.Mvc
Imports PersonnelAssessmentSystem.AttributeExtension

Public Module FilterConfig
    Public Sub RegisterGlobalFilters(ByVal filters As GlobalFilterCollection)
        filters.Add(New HandleErrorAttribute())
        filters.Add(New SaveGetRequestAttribute())
        filters.Add(New ErrorLogAttribute())
    End Sub
End Module