Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception

Public Class PolicyUtil
    Public Shared Function IsMaster() As Boolean
        Return HttpContext.Current.User.IsInRole("Master")
    End Function

    Public Shared Function IsAdmin() As Boolean
        Return HttpContext.Current.User.IsInRole("Admin")
    End Function

    Public Shared Function IsGeneral() As Boolean
        Return HttpContext.Current.User.IsInRole("General")
    End Function

    Public Shared Function SetSessionPermission(val As Boolean)
        HttpContext.Current.Session("IsAdminPermission") = val
    End Function

    Public Shared Function SetCurrentSessionPermission(val As Boolean)
        HttpContext.Current.Session("CurrentPermission") = val
    End Function

    Public Shared Function IsSameUser(userSEQ) As Boolean
        If HttpContext.Current.User.Identity.GetUserId = userSEQ Then
            Return True
        End If

        Return False
    End Function

    Public Shared Function IsSameCorp(corpSEQ As Integer) As Boolean
        If HttpContext.Current.User.Identity.GetCorpId = corpSEQ Then
            Return True
        End If
        Return False
    End Function

    Public Shared Function CanSameUser(userSEQ As Integer) As Boolean
        If Not IsSameUser(userSEQ) Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If

        Return True
    End Function

    Public Shared Function CanSameCorp(corpSEQ As Integer) As Boolean
        If Not IsSameCorp(corpSEQ) Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If

        Return True
    End Function
    Public Shared Function CanShowAssessment(setting As 年度評価個人設定) As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId
        If Not (setting.評価対象者SEQ = userSEQ Or
            setting.一次評価者SEQ = userSEQ Or
            setting.二次評価者SEQ = userSEQ) Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If

        Return True
    End Function

    Public Shared Function IsManagementPermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetManagementPermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsStagePermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetStagePermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsEvaluationPermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetEvaluationPermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsOneOnOnePermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetOneOnOnePermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsCompetenciesPermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetCompetenciesPermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsGoalPermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetGoalPermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsFinalreviewPermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetFinalreviewPermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsViewcareerPermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetViewcareerPermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsAdminPermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetAdminPermission(New ApplicationDbContext)
        End If
        Return False
    End Function

    Public Shared Function IsCorevaluePermission() As Boolean
        If HttpContext.Current.User.IsInRole("General") Then
            Return HttpContext.Current.User.Identity.GetCorevaluePermission(New ApplicationDbContext)
        End If
        Return False
    End Function
End Class
