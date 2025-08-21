Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class UserService
    Private ReadOnly logger As ILog = LogManager.GetLogger("UserService")
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpSQL As CorpSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly careerPathService As CareerPathService

    Sub New(db)
        userSQL = New UserSQL(db)
        corpSQL = New CorpSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        careerPathService = New CareerPathService(db)
    End Sub

    ' 権限
    Public Async Function Can(userSEQ As Integer) As Task(Of Boolean)
        Dim user = Await userSQL.GetUserDbAsync(userSEQ)

        PolicyUtil.CanSameCorp(user.事業所SEQ)

        Return True
    End Function

    ' [list] ユーザ(削除含む) オプション
    Public Async Function ListUserWithDeletedOptionsAsync(corpSEQ As Integer) As Task(Of List(Of SelectListItem))
        Dim usersWithDeleted = Await userSQL.ListUsersWithDeletedAsync(corpSEQ)
        usersWithDeleted = usersWithDeleted.OrderBy(Function(m) m.削除フラグ).ToList

        Dim users = New List(Of SelectListItem)
        For Each user In usersWithDeleted
            Dim text = FormatUtil.UserName(user)
            users.Add(New SelectListItem With {.Text = text, .Value = user.Id})
        Next

        Return users
    End Function

    ' [list] ユーザ(削除含む) オプション
    Public Async Function ListUserOptionsAsync(corpSEQ As Integer, Optional withDeleted As Boolean = False) As Task(Of List(Of SelectListItem))
        Dim usersWithDeleted = Await userSQL.ListUsersWithDeletedAsync(corpSEQ)
        usersWithDeleted = usersWithDeleted.OrderBy(Function(m) m.削除フラグ).ThenBy(Function(m) m.退職フラグ).ToList

        Dim users = New List(Of SelectListItem)
        For Each user In usersWithDeleted
            Dim text = FormatUtil.UserName(user)
            users.Add(New SelectListItem With {.Text = text, .Value = user.Id})
        Next

        Return users
    End Function

    ' [get] ユーザ 空モデル
    Public Function GetEmptyUserModel() As RegistEmployeeViewModel
        Dim viewModel = New RegistEmployeeViewModel

        Return viewModel
    End Function

    ' [get] 管理者ユーザ
    Public Async Function GetAdmin(corpSEQ As Integer) As Task(Of ApplicationUser)
        Dim corp = Await corpSQL.GetCorpDbAsync(corpSEQ)
        Dim admin = Await userSQL.GetUserDbAsync(corp.管理者SEQ)

        Return admin
    End Function

    ' [get] 管理者ユーザモデル
    Public Function AdminUserModel(model As RegistAdminViewModel) As ApplicationUser
        Dim user = New ApplicationUser() With {
            .UserName = model.ユーザID,
            .Email = model.メールアドレス,
            .姓 = model.姓,
            .名 = model.名,
            .姓カナ = model.姓カナ,
            .名カナ = model.名カナ,
            .EmailConfirmed = True,
            .生年月日 = Date.Parse("9999/12/31"),
            .入社年月日 = Date.Parse("9999/12/31")
        }
        Return user
    End Function

    ' [get] ユーザ 
    Public Async Function GetUserNameAsync(userSEQ As Integer) As Task(Of UserNameViewModel)
        PolicyUtil.CanSameUser(userSEQ)

        Dim user = Await userSQL.GetUserDbAsync(userSEQ)
        Dim v = New UserNameViewModel With {
            .Username = user.UserName,
            .UserSEQ = user.Id
        }

        Return v
    End Function

    ' [get] ユーザ 
    Public Async Function GetEmailAddressAsync(userSEQ As Integer) As Task(Of EmailAddressViewModel)
        PolicyUtil.CanSameUser(userSEQ)

        Dim user = Await userSQL.GetUserDbAsync(userSEQ)
        Dim v = New EmailAddressViewModel With {
            .Email = user.Email,
            .UserSEQ = user.Id
        }

        Return v
    End Function


    ' [get] ユーザ 
    Public Async Function UpdateUserNameAsync(v As UserNameViewModel) As Task
        PolicyUtil.CanSameUser(v.UserSEQ)

        Await userSQL.UpdateUserNameAsync(v)
    End Function

    ' [get] ユーザ 
    Public Async Function UpdateEmailAddressAsync(v As EmailAddressViewModel) As Task
        PolicyUtil.CanSameUser(v.UserSEQ)

        Await userSQL.UpdateEmailAddressAsync(v)
    End Function

    ' [get] ユーザ 
    Public Async Function GetUserAsync(userSEQ As Integer) As Task(Of ApplicationUser)
        Return Await userSQL.GetUserDbAsync(userSEQ)
    End Function

    ' [get] ユーザ 認証キー
    Public Async Function GetUserByAuthKeyAsync(authKey As String) As Task(Of ApplicationUser)
        Return Await userSQL.GetUserDbByAuthKeyAsync(authKey)
    End Function

    ' [update] ユーザログイン情報
    Public Async Function UpdateLoginInfoAsync(userSEQ As Integer, password As String) As Task
        Await userSQL.UpdateLoginInfoAsync(userSEQ, password)
    End Function

    ' [update] アドミン更新
    Public Async Function UpdateAdminUserInfoAsync(userSEQ As Integer, careerPathId As Integer) As Task
        Await userSQL.UpdateAdminUserInfoAsync(userSEQ, careerPathId)
    End Function

    ' [update] ユーザログイン回数
    Public Async Function UpdateLoginAsync(userName As String) As Task
        Await userSQL.UpdateLoginAsync(userName)
    End Function

    ' [get] 評価キャリアパス
    Public Async Function GetEmployeeCurrentAssessmentAsync(corpSEQ As Integer, userSEQ As Integer) As Task(Of EmployeeCurrentAssessmentViewModel)
        ' 権限チェック
        Await Can(userSEQ)

        Dim careerPaths = Await AssessmentProgressSQL.ListCareerPathOptionByUserAsync(corpSEQ, userSEQ)

        Dim user = Await GetUserAsync(userSEQ)

        Dim v = New EmployeeCurrentAssessmentViewModel With {
            .キャリアパス一覧 = careerPaths,
            .CareerPathId = user.評価キャリアパスId,
            .UserSEQ = user.Id,
            .氏名 = FormatUtil.UserName(user)
        }

        Return v
    End Function

    ' [update] 社員 評価キャリアパス
    Public Async Function UpdateEmployeeCurrentAssessmentAsync(careerPathId As Integer?, userSEQ As Integer) As Task
        ' 権限チェック
        PolicyUtil.CanSameUser(userSEQ)
        If careerPathId IsNot Nothing Then
            Await careerPathService.Can(careerPathId)
        End If

        Await userSQL.UpdateCurrentAssessmentAsync(userSEQ, careerPathId)
    End Function

    ' [create] メール登録
    Public Async Function CreateEmailAsync(model As RegistEmailViewModel) As Task(Of RegistEmailAuthCodeViewModel)
        ' ページ識別子が重複した場合、再登録を試みる
        ' 5回ループしたら強制的に終了する
        Dim count As Integer = 0
        Dim isContinue = True
        Dim code = ""
        Dim authCode = ""
        Do While isContinue And count < 5
            code = CalcUtil.RandomString(32)
            authCode = CalcUtil.RandomString(10)
            Try
                Await userSQL.CreateValidationEmail(code, model.メールアドレス, authCode)
                count = count + 1
                isContinue = False
            Catch ex As Infrastructure.DbUpdateException
                ' ログに記録する
                logger.Warn(ex)
            End Try
        Loop

        ' アップデートに5回失敗した場合、エラーを返す
        If count >= 5 Then
            ' ログに記録する
            Throw New ErrorPageException("更新に失敗しました。もう一度お試しください。")
        End If

        Dim viewModel As RegistEmailAuthCodeViewModel = New RegistEmailAuthCodeViewModel With {
            .code = code,
            .authCode = authCode
        }

        Return viewModel
    End Function

    Public Async Function IsSameCorpAsync(userSEQ As Integer?) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()

        If userSEQ Is Nothing Then
            Return False
        End If

        Dim user = Await userSQL.GetUserWithDeletedDbAsync(userSEQ)

        If user.事業所SEQ = corpSEQ Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetUserByUserId(db As ApplicationDbContext, userSEQ As Integer) As ApplicationUser
        Return userSQL.GetUserDbByUserId(db, userSEQ)
    End Function
End Class