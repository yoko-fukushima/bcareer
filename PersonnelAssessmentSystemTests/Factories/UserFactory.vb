Imports Microsoft.AspNet.Identity.EntityFramework
Imports PersonnelAssessmentSystem

Public Class UserFactory
    Public Shared Async Function Create(db As ApplicationDbContext, corpSEQ As Integer, name As String) As Task(Of ApplicationUser)
        Dim code As String = Web.Security.Membership.GeneratePassword(8, 0)

        Dim user = New ApplicationUser With {
            .現在キャリアパスId = Nothing,
            .評価キャリアパスId = Nothing,
            .AccessFailedCount = 0,
            .Email = code + "@example.com",
            .EmailConfirmed = True,
            .LockoutEnabled = False,
            .LockoutEndDateUtc = Date.Now(),
            .PasswordHash = "",
            .PhoneNumber = "",
            .PhoneNumberConfirmed = True,
            .SecurityStamp = "",
            .TwoFactorEnabled = False,
            .UserName = code,
            .メール受信区分 = G.EMAIL_CATEGORY_DISABLE,
            .ログイン回数 = 0,
            .事業所SEQ = corpSEQ,
            .仮登録日時 = Date.Now(),
            .会社社員番号 = "",
            .入社年月日 = Date.Now(),
            .初回ログイン日時 = Date.Now(),
            .削除フラグ = False,
            .削除日時 = Nothing,
            .削除者 = Nothing,
            .名 = name,
            .姓 = "姓",
            .名カナ = "名カナ",
            .姓カナ = "姓カナ",
            .性別 = 1,
            .最終ログイン日時 = Date.Now(),
            .本登録日時 = Date.Now(),
            .生年月日 = Date.Now(),
            .認証キー = ""
        }

        db.Users.Add(user)
        db.SaveChanges()

        Dim userManager = New ApplicationUserManager(New UserStore(Of ApplicationUser, CustomeRole, Integer, CustomUserLogin, CustomUserRole, CustomUserClaim)(db))
        Await userManager.AddToRoleAsync(user.Id, "General")

        Return user

    End Function
End Class
