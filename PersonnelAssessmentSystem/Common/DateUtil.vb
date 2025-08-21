Imports System.Threading.Tasks
Imports System.Data.Entity
Imports PersonnelAssessmentSystem.IdentityExtension

Public Class DateUtil
    Public Shared Function GetNowYear() As Integer
        Dim db = New ApplicationDbContext
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()

        Dim nowYear = Now.Year
        Dim nowMonth = Now.Month

        Return nowYear
    End Function
End Class
