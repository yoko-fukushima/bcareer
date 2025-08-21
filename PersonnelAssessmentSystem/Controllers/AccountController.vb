Imports System.Transactions
Imports System.Globalization
Imports System.Security.Claims
Imports System.Threading.Tasks
Imports System.Data.Entity
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.Owin
Imports PersonnelAssessmentSystem.IdentityExtension
Imports Microsoft.Owin.Security
Imports Owin
Imports log4net
Imports PersonnelAssessmentSystem.Exception

<Authorize>
Public Class AccountController
    Inherits Controller
    Private _signInManager As ApplicationSignInManager
    Private _userManager As ApplicationUserManager
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("AccountController")
    Private ReadOnly corpService As CorpService = New CorpService(db)
    Private ReadOnly userService As UserService = New UserService(db)
    Private ReadOnly careerPathService As CareerPathService = New CareerPathService(db)
    Private ReadOnly planService As ChargingPlanService = New ChargingPlanService()

    Public Sub New()
    End Sub

    Public Sub New(appUserMan As ApplicationUserManager, signInMan As ApplicationSignInManager)
        UserManager = appUserMan
        SignInManager = signInMan
    End Sub

    Public Property SignInManager() As ApplicationSignInManager
        Get
            Return If(_signInManager, HttpContext.GetOwinContext().[Get](Of ApplicationSignInManager)())
        End Get
        Private Set(value As ApplicationSignInManager)
            _signInManager = value
        End Set
    End Property

    Public Property UserManager() As ApplicationUserManager
        Get
            Return If(_userManager, HttpContext.GetOwinContext().GetUserManager(Of ApplicationUserManager)())
        End Get
        Private Set(value As ApplicationUserManager)
            _userManager = value
        End Set
    End Property

    ' [GET] アカウント アカウント名変更
    ' [GET] /Account/UpdateUserName
    '
    <Authorize()>
    Public Async Function UpdateUserName() As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId

        Dim isAdmin = HttpContext.Session("CurrentPermission")
        PolicyUtil.SetSessionPermission(isAdmin)

        Dim viewModel = Await userService.GetUserNameAsync(userSEQ)
        Return View(viewModel)
    End Function

    ' [UPDATE] アカウント アカウント名変更
    ' [POST] /Account/UpdateUserName
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    <Authorize()>
    Public Async Function UpdateUserName(model As UserNameViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        Try
            Await userService.UpdateUserNameAsync(model)
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return Redirect("/")
        Catch ex As ErrorPageException
            ViewBag.ErrorMessage = ex.Message
            Return View(model)
        End Try
    End Function

    ' [GET] アカウント メールアドレス変更
    ' [GET] /Account/UpdateEmailAddress
    '
    <CustomAuthorizeAdmin>
    Public Async Function UpdateEmailAddress() As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId
        Dim viewModel = Await userService.GetEmailAddressAsync(userSEQ)
        Return View(viewModel)
    End Function

    ' [UPDATE] アカウント メールアドレス変更
    ' [POST] /Account/UpdateEmailAddress
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    <Authorize()>
    Public Async Function UpdateEmailAddress(model As EmailAddressViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        Try
            Await userService.UpdateEmailAddressAsync(model)
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return Redirect("/")
        Catch ex As ErrorPageException
            ViewBag.ErrorMessage = ex.Message
            Return View(model)
        End Try
    End Function

    ' [GET] アカウント プラン変更
    ' [GET] /Account/UpdatePlan
    '
    <Authorize()>
    Public Async Function UpdatePlan() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim viewModel = Await corpService.GeCompanyPlanAcync(corpSEQ)

        Return View(viewModel)
    End Function

    ' [UPDATE] アカウント プラン変更
    ' [POST] /Account/UpdatePlan
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    <Authorize()>
    Public Async Function UpdatePlan(model As PlanViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        ' メールを登録する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId
        Dim fromEmail = (Await userService.GetUserAsync(userSEQ)).Email
        Dim corpName = (Await corpService.GetCorpAsync(corpSEQ)).事業所名称
        Dim 契約プラン一覧 = planService.GetChargingPlanSelectList()
        Dim planName = 契約プラン一覧.Find(Function(m) m.Value = model.契約プラン).Text

        ' メールを送信する
        Await MailUtil.SendRequestForChangePlanEmailAsync(Request, corpSEQ, fromEmail, planName, corpName)

        ' ビューを返す
        TempData(Message.INFO_MESSAGE_BOX) = "変更依頼ののメールを送信しました。"
        Return RedirectToAction("UpdatePlan")
    End Function

    ' [GET] アカウント メール登録
    ' [GET] /Account/RegistEmail
    '
    <Authorize(Roles:="Master")>
    Public Function RegistEmail() As ActionResult
        Return View()
    End Function

    ' [CREATE] アカウント メール登録
    ' [POST] /Account/RegistEmail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    <Authorize(Roles:="Master")>
    Public Async Function RegistEmail(model As RegistEmailViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        ' メールを登録する
        Dim authViewModel = Await userService.CreateEmailAsync(model)
        ' メールを送信する
        Await MailUtil.SendUserRegistrationEmailAsync(Request, authViewModel.code, authViewModel.authCode, model.メールアドレス)

        ' ビューを返す
        Return View("RegistEmailConfirmation")
    End Function


    ' [GET] アカウント 管理者登録
    ' [GET] /Account/RegistAdmin
    '
    <AllowAnonymous>
    Public Async Function RegistAdmin(code As String) As Task(Of ActionResult)
        ' ページ識別子がDBに登録されていない場合、エラーページを返す
        Dim registedMail = Await db.メール登録管理.SingleOrDefaultAsync(Function(a) a.ページ識別子 = code)
        If registedMail Is Nothing Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ビューを返す
        Dim model = New RegistAdminViewModel With {
            .メールアドレス = registedMail.メールアドレス,
            .ページ識別子 = registedMail.ページ識別子,
            .契約プラン = G.CHARGING_PLAN_CODE_01,
            .契約プラン一覧 = planService.GetChargingPlanSelectList()
        }
        Return View(model)
    End Function

    ' [CREATE] アカウント 管理者登録
    ' [POST] /Account/RegistAdmin
    '
    <HttpPost>
    <AllowAnonymous>
    <ValidateAntiForgeryToken>
    Public Async Function RegistAdmin(model As RegistAdminViewModel) As Task(Of ActionResult)
        model.契約プラン一覧 = planService.GetChargingPlanSelectList()
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        ' ページ識別子がDBに登録されていない場合、エラーページを返す
        Dim registedMail = Await db.メール登録管理.SingleOrDefaultAsync(Function(a) a.ページ識別子 = model.ページ識別子)
        If registedMail Is Nothing Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' 利用規約のチェックの確認をする
        If model.利用規約 = False Then
            ViewBag.ErrorMessage = "利用規約の同意がされていません。"
            Return View(model)
        End If

        ' 認証キーの一致を確認する
        If model.認証キー <> registedMail.認証キー Then
            ViewBag.ErrorMessage = "認証キーが異なります。"
            Return View(model)
        End If

        ' トランザクションを開始する
        Dim createdUser As ApplicationUser
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Try
                ' ユーザを登録する
                Dim user = userService.AdminUserModel(model)
                Dim result = Await UserManager.CreateAsync(user, model.パスワード)
                If result.Succeeded Then
                    createdUser = Await UserManager.FindByNameAsync(model.ユーザID)
                    Await UserManager.AddToRoleAsync(createdUser.Id, "Admin")
                Else
                    ' ログに記録する
                    logger.Error(result.Errors)
                    ' ロールバックする
                    transaction.Dispose()
                    For Each [error] In result.Errors
                        ViewBag.ErrorMessage += [error]
                    Next
                    Return View(model)
                End If

                ' 会社を作成する
                Dim createdCorp = Await corpService.CreateCorpAsync(createdUser.Id, model.契約プラン)

                ' 会社の初期キャリアパスを作成する
                Dim createdCarrerPath = Await careerPathService.CreateCareerPathAsync(createdCorp.事業所SEQ, 0, "キャリアパス", True)

                ' ユーザ情報を更新
                ' 管理者の事業所SEQを更新する
                createdUser.事業所SEQ = createdCorp.事業所SEQ
                Await UserManager.UpdateAsync(createdUser)
                Await userService.UpdateLoginAsync(model.ユーザID)
                Await userService.UpdateAdminUserInfoAsync(createdUser.Id, createdCarrerPath.Id)

                ' ログインする
                Await SignInManager.SignInAsync(createdUser, isPersistent:=False, rememberBrowser:=False)
            Catch ex As ErrorPageException
                ' ログに記録する
                logger.Error(ex)
                ' ロールバックする
                transaction.Dispose()
                ViewBag.ErrorMessage = Message.ERROR_NG
                Return View(model)
            End Try

            ' コミットする
            transaction.Complete()
        End Using
        ' ビューを返す
        Return RedirectToAction("RegistCompany", New With {.toHome = True})
    End Function

    ' [GET] アカウント 会社登録
    ' [GET] /Account/RegistCompany
    '
    <CustomAuthorizeAdmin>
    Public Async Function RegistCompany(Optional toHome As Boolean = False) As Task(Of ActionResult)
        ' ビューモデルを取得する
        ViewData!ToHome = toHome
        Dim userSEQ = User.Identity.GetUserId()
        Dim model = Await corpService.GetCorpByAdminIdAsync(userSEQ)

        ' ビューを返す
        Return View(model)
    End Function

    ' [UPDATE] アカウント 会社登録
    ' [POST] /Account/RegistCompany
    '
    <HttpPost>
    <CustomAuthorizeAdmin>
    <ValidateAntiForgeryToken>
    Public Async Function RegistCompany(model As RegistCompanyViewModel, Optional toHome As Boolean = False) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        ' 会社を更新する
        Dim userSEQ = User.Identity.GetUserId()
        Await corpService.UpdateCorpByUserIdAsync(userSEQ, model)

        If toHome Then
            Return RedirectToAction("Index", "Home")
        Else
            ' ビューを返す
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("RegistCompany")
        End If
    End Function

    ' [GET] アカウント 一般社員登録
    ' [GET] /Account/RegistEmployee
    '
    <AllowAnonymous>
    Public Function RegistEmployee() As ActionResult
        Dim viewModel = userService.GetEmptyUserModel()
        Return View(viewModel)
    End Function

    ' [CREATE] アカウント 一般社員登録
    ' [POST] /Account/RegistEmployee
    '
    <HttpPost>
    <AllowAnonymous>
    <ValidateAntiForgeryToken>
    Public Async Function RegistEmployee(model As RegistEmployeeViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        ' トランザクションを開始する
        Dim user As ApplicationUser
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' ユーザを登録する
            Try
                user = Await userService.GetUserByAuthKeyAsync(model.認証キー)
            Catch ex As ErrorPageException
                logger.Error(ex)
                TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
                Return RedirectToAction("RegistEmployee")
            End Try

            If user IsNot Nothing Then
                Await userService.UpdateLoginInfoAsync(user.Id, model.パスワード)
                ' 社員のユーザロールは社員情報管理からユーザ登録した際に作成済みのため作成しない。
                Await SignInManager.SignInAsync(user, isPersistent:=False, rememberBrowser:=False)
                Await userService.UpdateLoginAsync(user.UserName)
            End If

            ' コミットする
            transaction.Complete()
        End Using

        ' ビューを返す
        Return RedirectToAction("Index", "Home")
    End Function

    ' [GET] アカウント 一般社員パスワード変更
    ' [GET] /Account/ForgotPasswordEmployee
    '
    <AllowAnonymous>
    Public Function ForgotPasswordEmployee() As ActionResult
        Dim viewModel = userService.GetEmptyUserModel()
        Return View(viewModel)
    End Function

    ' [CREATE] アカウント 一般社員パスワード変更
    ' [POST] /Account/ForgotPasswordEmployee
    '
    <HttpPost>
    <AllowAnonymous>
    <ValidateAntiForgeryToken>
    Public Async Function ForgotPasswordEmployee(model As RegistEmployeeViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View(model)
        End If

        ' パスワードを変更する
        Dim user As ApplicationUser
        Try
            user = Await userService.GetUserByAuthKeyAsync(model.認証キー)
        Catch ex As System.Exception
            TempData(Message.ERROR_MESSAGE_BOX) = Message.ERROR_NG
            Return RedirectToAction("ForgotPasswordEmployee")
        End Try

        If user IsNot Nothing Then
            Await userService.UpdateLoginInfoAsync(user.Id, model.パスワード)
            TempData(Message.INFO_MESSAGE_BOX) = "パスワードを変更しました。"
            Return RedirectToAction("ForgotPasswordEmployee")
        End If

        ' ビューを返す
        Return RedirectToAction("Index", "Home")
    End Function

    ' [GET] アカウント ログイン
    ' [GET] /Account/Login
    '
    <AllowAnonymous>
    Public Function Login(returnUrl As String) As ActionResult
        ViewData!ReturnUrl = returnUrl
        Return View()
    End Function

    ' [-] アカウント ログイン
    ' [POST] /Account/Login
    '
    <HttpPost>
    <AllowAnonymous>
    <ValidateAntiForgeryToken>
    Public Async Function Login(model As LoginViewModel, returnUrl As String) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            Return View(model)
        End If

        ' これは、アカウント ロックアウトの基準となるログイン失敗回数を数えません。
        ' パスワード入力失敗回数に基づいてアカウントをロックアウトするように設定するには、shouldLockout := True に変更してください。
        Dim result = Await SignInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, shouldLockout:=False)
        Select Case result
            Case SignInStatus.Success
                Await userService.UpdateLoginAsync(model.UserName)
                Return RedirectToLocal(returnUrl)
            Case SignInStatus.LockedOut
                Return View("Lockout")
            Case SignInStatus.RequiresVerification
                Return RedirectToAction("SendCode", New With {returnUrl, model.RememberMe})
            Case Else
                ModelState.AddModelError("", "無効なログイン試行です。")
                Return View(model)
        End Select
    End Function

    ' [GET] アカウント パスワード忘れ
    ' [GET] /Account/ForgotPassword
    '
    <AllowAnonymous>
    Public Function ForgotPassword() As ActionResult
        Return View()
    End Function

    ' [-] アカウント パスワード忘れ
    ' [POST] /Account/ForgotPassword
    '
    <HttpPost>
    <AllowAnonymous>
    <ValidateAntiForgeryToken>
    Public Async Function ForgotPassword(model As ForgotPasswordViewModel) As Task(Of ActionResult)
        If ModelState.IsValid Then
            Dim user = Await UserManager.FindByNameAsync(model.Id)
            If user Is Nothing OrElse Not (Await UserManager.IsEmailConfirmedAsync(user.Id)) Then
                ' ユーザーが存在しないことや未確認であることを公開しません。
                Return View("ForgotPasswordConfirmation")
            End If
            If user.Email <> model.Email Then
                'アカウントと紐づいているメールアドレスと異なる場合、公開しません。
                Return View("ForgotPasswordConfirmation")
            End If
            ' アカウント確認とパスワード リセットを有効にする方法の詳細については、http://go.microsoft.com/fwlink/?LinkID=320771 を参照してください
            ' このリンクを含む電子メールを送信します
            Dim code = Await UserManager.GeneratePasswordResetTokenAsync(user.Id)
            Dim callbackUrl = Url.Action("ResetPassword", "Account", New With {.userId = user.Id, code}, protocol:=Request.Url.Scheme)
            Await UserManager.SendEmailAsync(user.Id, "パスワードのリセット", "パスワードをリセットするには、<a href=""" & callbackUrl & """>ここ をクリックしてください。</a>")
            Return RedirectToAction("ForgotPasswordConfirmation", "Account")
        End If

        ' ここで問題が発生した場合はフォームを再表示します
        Return View(model)
    End Function

    ' [GET] アカウント パスワード忘れ確認
    ' [GET] /Account/ForgotPasswordConfirmation
    '
    <AllowAnonymous>
    Public Function ForgotPasswordConfirmation() As ActionResult
        Return View()
    End Function


    ' [GET] アカウント パスワード再設定
    ' [GET] /Account/ResetPassword
    '
    <AllowAnonymous>
    Public Function ResetPassword(code As String) As ActionResult
        Return If(code Is Nothing, View("Error"), View())
    End Function

    ' [-] アカウント パスワード再設定
    ' [POST] /Account/ResetPassword
    '
    <HttpPost>
    <AllowAnonymous>
    <ValidateAntiForgeryToken>
    Public Async Function ResetPassword(model As ResetPasswordViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            Return View(model)
        End If
        Dim user = Await UserManager.FindByNameAsync(model.Id)
        If user Is Nothing Then
            ' ユーザーが存在しないことを公開しません。
            Return RedirectToAction("ResetPasswordConfirmation", "Account")
        End If
        If user.Email <> model.Email Then
            Return RedirectToAction("ResetPasswordConfirmation", "Account")
        End If

        Dim result = Await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password)
        If result.Succeeded Then
            Return RedirectToAction("ResetPasswordConfirmation", "Account")
        End If
        AddErrors(result)
        Return View()
    End Function

    ' [GET] アカウント パスワード再設定確認
    ' [GET] /Account/ResetPasswordConfirmation
    '
    <AllowAnonymous>
    Public Function ResetPasswordConfirmation() As ActionResult
        Return View()
    End Function

    ' [-] アカウント ログオフ
    ' [POST] /Account/LogOff
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Function LogOff() As ActionResult
        AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie)
        Return RedirectToAction("Index", "Home")
    End Function

#Region "ヘルパー"
    ' 外部ログインの追加時に XSRF の防止に使用します
    Private Const XsrfKey As String = "XsrfId"

    Private ReadOnly Property AuthenticationManager() As IAuthenticationManager
        Get
            Return HttpContext.GetOwinContext().Authentication
        End Get
    End Property

    Private Sub AddErrors(result As IdentityResult)
        For Each [error] In result.Errors
            ModelState.AddModelError("", [error])
        Next
    End Sub

    Private Function RedirectToLocal(returnUrl As String) As ActionResult
        If Url.IsLocalUrl(returnUrl) Then
            Return Redirect(returnUrl)
        End If
        Return RedirectToAction("Index", "Home")
    End Function

    Friend Class ChallengeResult
        Inherits HttpUnauthorizedResult
        Public Sub New(provider As String, redirectUri As String)
            Me.New(provider, redirectUri, Nothing)
        End Sub

        Public Sub New(provider As String, redirect As String, user As String)
            LoginProvider = provider
            RedirectUri = redirect
            UserId = user
        End Sub

        Public Property LoginProvider As String
        Public Property RedirectUri As String
        Public Property UserId As String

        Public Overrides Sub ExecuteResult(context As ControllerContext)
            Dim properties = New AuthenticationProperties() With {
                .RedirectUri = RedirectUri
            }
            If UserId IsNot Nothing Then
                properties.Dictionary(XsrfKey) = UserId
            End If
            context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider)
        End Sub
    End Class
#End Region
End Class
