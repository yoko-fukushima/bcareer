Imports System.Runtime.CompilerServices
Imports System.Security.Principal
Imports System.Security.Claims
Imports Microsoft.AspNet.Identity

Namespace IdentityExtension
    Public Module IdentityExtension
        Private ReadOnly userService As UserService
        Private ReadOnly db As New ApplicationDbContext
        Sub New()
            userService = New UserService(db)
        End Sub

        <Extension()>
        Public Function GetCorpId(identity As IIdentity) As Integer
            Dim claimsIdentity = DirectCast(identity, ClaimsIdentity)
            Dim claim = claimsIdentity.FindFirst("事業所SEQ")
            If claim Is Nothing Then
                Return 0
            End If

            Return Integer.Parse(claim.Value)
        End Function

        <Extension()>
        Public Function GetEmail(identity As IIdentity) As String
            Dim claimsIdentity = DirectCast(identity, ClaimsIdentity)
            Dim claim = claimsIdentity.FindFirst("Email")
            Return claim.Value
        End Function

        <Extension()>
        Public Function GetUserName(identity As IIdentity) As String
            Dim claimsIdentity = DirectCast(identity, ClaimsIdentity)
            Dim claim = claimsIdentity.FindFirst("UserName")
            Return claim.Value
        End Function

        <Extension()>
        Public Function GetName(identity As IIdentity) As String
            Dim claimsIdentity = DirectCast(identity, ClaimsIdentity)
            Dim claim = claimsIdentity.FindFirst("Name")
            Return claim.Value
        End Function

        <Extension()>
        Public Function GetFirstName(identity As IIdentity) As String
            Dim claimsIdentity = DirectCast(identity, ClaimsIdentity)
            Dim claim = claimsIdentity.FindFirst("FirstName")
            Return claim.Value
        End Function

        <Extension()>
        Public Function GetCareerPathId(identity As IIdentity) As String
            Dim claimsIdentity = DirectCast(identity, ClaimsIdentity)
            Dim claim = claimsIdentity.FindFirst("CareerPathId")
            Return claim.Value
        End Function

        <Extension()>
        Public Function GetAdminPermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isAdmin As Boolean = user.管理画面

            Return isAdmin
        End Function

        <Extension()>
        Public Function GetViewcareerPermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isViewcareerPermission As Boolean = user.キャリアパス閲覧

            Return isViewcareerPermission
        End Function

        <Extension()>
        Public Function GetFinalreviewPermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isFinalreviewPermission As Boolean = user.最終評価確認

            Return isFinalreviewPermission
        End Function

        <Extension()>
        Public Function GetGoalPermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isGoalPermission As Boolean = user.目標

            Return isGoalPermission
        End Function

        <Extension()>
        Public Function GetCompetenciesPermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isCompetenciesPermission As Boolean = user.コンピテンシー

            Return isCompetenciesPermission
        End Function

        <Extension()>
        Public Function GetOneOnOnePermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isOneOnOnePermission As Boolean = user.OneOnOne

            Return isOneOnOnePermission
        End Function

        <Extension()>
        Public Function GetEvaluationPermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isEvaluationPermission As Boolean = user.評価結果

            Return isEvaluationPermission
        End Function

        <Extension()>
        Public Function GetStagePermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isStagePermission As Boolean = user.ステージ

            Return isStagePermission
        End Function

        <Extension()>
        Public Function GetManagementPermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isManagementPermission As Boolean = user.進捗管理

            Return isManagementPermission
        End Function

        <Extension()>
        Public Function GetFurigana(identity As IIdentity) As String
            Dim claimsIdentity = DirectCast(identity, ClaimsIdentity)
            Dim claim = claimsIdentity.FindFirst("Furigana")
            Return claim.Value
        End Function

        <Extension()>
        Public Function GetCorevaluePermission(identity As IIdentity, db As ApplicationDbContext) As Boolean
            Dim user = userService.GetUserByUserId(db, identity.GetUserId())
            Dim isCorevaluePermission As Boolean = user.コアバリューシート

            Return isCorevaluePermission
        End Function
    End Module
End Namespace
