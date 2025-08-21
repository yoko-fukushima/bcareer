Imports System.Threading.Tasks
Imports System.Security.Claims
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports Microsoft.AspNet.Identity.Owin
Imports Microsoft.Owin
Imports Microsoft.Owin.Security

Public Class EmailService
    Implements IIdentityMessageService

    Public Function SendAsync(message As IdentityMessage) As Task Implements IIdentityMessageService.SendAsync
        Dim smtp = MailUtil.GetSmtpClient()
        Dim mail = MailUtil.GetMailTemplate(message.Subject, message.Body, {message.Destination})
        Return smtp.SendMailAsync(mail)
    End Function
End Class

Public Class SmsService
    Implements IIdentityMessageService

    Public Function SendAsync(message As IdentityMessage) As Task Implements IIdentityMessageService.SendAsync
        ' テキスト メッセージを送信するための SMS サービスをここにプラグインします。
        Return Task.FromResult(0)
    End Function
End Class

' このアプリケーションで使用されるアプリケーション ユーザー マネージャーを設定します。UserManager は ASP.NET Identity の中で定義されており、このアプリケーションで使用されます。
Public Class ApplicationUserManager
    Inherits UserManager(Of ApplicationUser, Integer)

    Public Sub New(store As IUserStore(Of ApplicationUser, Integer))
        MyBase.New(store)
    End Sub

    Public Shared Function Create(options As IdentityFactoryOptions(Of ApplicationUserManager), context As IOwinContext) As ApplicationUserManager
        Dim manager = New ApplicationUserManager(New UserStore(Of ApplicationUser, CustomeRole, Integer, CustomUserLogin, CustomUserRole, CustomUserClaim)(context.Get(Of ApplicationDbContext)()))

        ' ユーザー名の検証ロジックを設定します
        manager.UserValidator = New UserValidator(Of ApplicationUser, Integer)(manager) With {
            .AllowOnlyAlphanumericUserNames = False,
            .RequireUniqueEmail = False
        }

        ' パスワードの検証ロジックを設定します
        manager.PasswordValidator = New PasswordValidator With {
            .RequiredLength = 8,
            .RequireNonLetterOrDigit = False,
            .RequireDigit = False,
            .RequireLowercase = False,
            .RequireUppercase = False
        }

        ' ユーザー ロックアウトの既定値を設定します。
        manager.UserLockoutEnabledByDefault = True
        manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5)
        manager.MaxFailedAccessAttemptsBeforeLockout = 5

        manager.EmailService = New EmailService()
        manager.SmsService = New SmsService()
        Dim dataProtectionProvider = options.DataProtectionProvider
        If (dataProtectionProvider IsNot Nothing) Then
            manager.UserTokenProvider = New DataProtectorTokenProvider(Of ApplicationUser, Integer)(dataProtectionProvider.Create("ASP.NET Identity"))
        End If

        Return manager
    End Function

End Class

' このアプリケーションで使用されるアプリケーション サインイン マネージャーを構成します。
Public Class ApplicationSignInManager
    Inherits SignInManager(Of ApplicationUser, Integer)
    Public Sub New(userManager As ApplicationUserManager, authenticationManager As IAuthenticationManager)
        MyBase.New(userManager, authenticationManager)
    End Sub

    Public Overrides Function CreateUserIdentityAsync(user As ApplicationUser) As Task(Of ClaimsIdentity)
        Return user.GenerateUserIdentityAsync(DirectCast(UserManager, ApplicationUserManager))
    End Function

    Public Shared Function Create(options As IdentityFactoryOptions(Of ApplicationSignInManager), context As IOwinContext) As ApplicationSignInManager
        Return New ApplicationSignInManager(context.GetUserManager(Of ApplicationUserManager)(), context.Authentication)
    End Function
End Class

Public Class ApplicationRoleManager
    Inherits RoleManager(Of CustomeRole, Integer)

    Public Sub New(store As IRoleStore(Of CustomeRole, Integer))
        MyBase.New(store)
    End Sub

    Public Shared Function Create(options As IdentityFactoryOptions(Of ApplicationRoleManager), context As IOwinContext) As ApplicationRoleManager
        Dim manager = New ApplicationRoleManager(New RoleStore(Of CustomeRole, Integer, CustomUserRole)(context.Get(Of ApplicationDbContext)()))
        If manager.Roles.Count() = 0 Then
            manager.Create(New CustomeRole() With {.Name = "General"})
            manager.Create(New CustomeRole() With {.Name = "Admin"})
            manager.Create(New CustomeRole() With {.Name = "Master"})
        End If
        Return manager
    End Function
End Class