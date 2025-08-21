Imports System.Security.Claims
Imports System.Threading.Tasks
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class ApplicationUser
    Inherits IdentityUser(Of Integer, CustomUserLogin, CustomUserRole, CustomUserClaim)

    Public Async Function GenerateUserIdentityAsync(applicationUserManager As ApplicationUserManager) As Task(Of ClaimsIdentity)
        ' authenticationType が CookieAuthenticationOptions.AuthenticationType で定義されているものと一致している必要があります
        Dim email = If(Me.Email IsNot Nothing, Me.Email, "")
        Dim userIdentity = Await applicationUserManager.CreateIdentityAsync(Me, DefaultAuthenticationTypes.ApplicationCookie)
        userIdentity.AddClaim(New Claim("事業所SEQ", 事業所SEQ))
        userIdentity.AddClaim(New Claim("Email", email))
        userIdentity.AddClaim(New Claim("UserName", UserName))
        userIdentity.AddClaim(New Claim("Name", 姓 + " " + 名))
        userIdentity.AddClaim(New Claim("Furigana", 姓カナ + " " + 名カナ))
        userIdentity.AddClaim(New Claim("FirstName", 名))

        Dim careerPathId = ""
        If 現在キャリアパスId IsNot Nothing Then
            careerPathId = 現在キャリアパスId
        End If
        userIdentity.AddClaim(New Claim("CareerPathId", careerPathId))

        Return userIdentity
    End Function

    Public Property 事業所SEQ As Integer
    Public Property 認証キー As String
    <StringLength(10)>
    Public Property 会社社員番号 As String
    <StringLength(20)>
    Public Property 姓 As String
    <StringLength(20)>
    Public Property 名 As String
    <StringLength(20)>
    Public Property 姓カナ As String
    <StringLength(20)>
    Public Property 名カナ As String
    Public Property 性別 As Integer
    Public Property 生年月日 As Date
    Public Property 入社年月日 As Date
    Public Property 現在キャリアパスId As Integer?
    Public Property 評価キャリアパスId As Integer?
    Public Property メール受信区分 As Integer
    Public Property 管理者SEQ As Integer?
    Public Property 仮登録日時 As Date?
    Public Property 本登録日時 As Date?
    Public Property 初回ログイン日時 As Date?
    Public Property 最終ログイン日時 As Date?
    Public Property ログイン回数 As Integer
    Public Property 削除フラグ As Boolean
    <StringLength(20)>
    Public Property 削除者 As String
    Public Property 削除日時 As Date?
    Public Property 更新者Id As Integer?
    Public Property 更新日時 As Date?

    <ForeignKey("現在キャリアパスId")>
    Public Property 外部キー_現在キャリアパスId As キャリアパス

    <ForeignKey("評価キャリアパスId")>
    Public Property 外部キー評価示キャリアパスId As キャリアパス
    Public Property 退職年月日 As Date?
    <StringLength(800)>
    Public Property 退職理由 As String
    Public Property 退職フラグ As Boolean

    Public Property 管理画面 As Boolean

    Public Property キャリアパス閲覧 As Boolean

    Public Property 最終評価確認 As Boolean

    Public Property 目標 As Boolean

    Public Property コンピテンシー As Boolean

    Public Property OneOnOne As Boolean

    Public Property 評価結果 As Boolean

    Public Property ステージ As Boolean

    Public Property 進捗管理 As Boolean

    Public Property 所定労働時間 As Integer?

    Public Property 労働日数 As Integer?
    Public Property コアバリューシート As Boolean
End Class

Public Class CustomeRole
    Inherits IdentityRole(Of Integer, CustomUserRole)
End Class


Public Class CustomUserRole
    Inherits IdentityUserRole(Of Integer)
End Class
Public Class CustomUserClaim
    Inherits IdentityUserClaim(Of Integer)
End Class
Public Class CustomUserLogin
    Inherits IdentityUserLogin(Of Integer)
End Class
