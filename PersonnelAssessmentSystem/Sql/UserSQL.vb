Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.IdentityExtension
Imports System.Data.Entity.Infrastructure


Public Class UserSQL

    Private ReadOnly logger As ILog = LogManager.GetLogger("UserSQL")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    ' [query: list] 一般ユーザ取得
    Public Async Function QueryListUsersAsync() As Task(Of IQueryable(Of ApplicationUser))
        Dim generalRole = Await (From roles In db.Roles Where roles.Name = "General").FirstAsync()
        Dim query = From users In db.Users
                    Where users.Roles.Select(Function(role) role.RoleId).Contains(generalRole.Id)
                    Where users.削除フラグ = False

        Return query
    End Function

    '[query: list] 一般ユーザ取得(削除、管理者含む)
    Public Function QueryListUsersWithDeletedAndAdmin(corpSEQ As Integer) As IQueryable(Of ApplicationUser)
        Dim query = From users In db.Users Where users.事業所SEQ = corpSEQ

        Return query
    End Function

    '[query: list] 一般ユーザ取得(削除含む)
    Public Async Function QueryListUsersWithDeletedAsync(corpSEQ As Integer) As Task(Of IQueryable(Of ApplicationUser))
        Dim generalRole = Await (From roles In db.Roles Where roles.Name = "General").FirstAsync()
        Dim query = From users In db.Users
                    Where users.事業所SEQ = corpSEQ And
                          users.Roles.Select(Function(role) role.RoleId).Contains(generalRole.Id)

        Return query
    End Function

    ' [query: list] 一般ユーザ取得
    Public Async Function QueryListUsersAsync(corpSEQ As Integer) As Task(Of IQueryable(Of ApplicationUser))
        Dim query = Await QueryListUsersWithDeletedAsync(corpSEQ)
        query = From a In query Where a.削除フラグ = False

        Return query
    End Function

    ' [list] 一般ユーザ取得
    Public Async Function ListUserOptionsAsync(corpSEQ As Integer, Optional withDeleted As Boolean = False) As Task(Of List(Of SelectListItem))
        Dim users = New List(Of ApplicationUser)
        If withDeleted Then
            users = Await ListUsersWithDeletedAsync(corpSEQ)
        Else
            users = Await ListUsersAsync(corpSEQ)
        End If
        users = users.Where(Function(m) m.削除フラグ = False And m.退職フラグ = False).OrderBy(Function(m) m.削除フラグ).ThenBy(Function(m) m.退職フラグ).ToList()

        Dim options = New List(Of SelectListItem)
        For Each user In users
            Dim text = FormatUtil.UserName(user)

            options.Add(New SelectListItem With {
                .Text = text,
                .Value = user.Id
            })
        Next

        Return options
    End Function

    ' [list] 一般ユーザ取得(削除含む)
    Public Async Function ListUsersWithDeletedAsync(corpSEQ As Integer) As Task(Of List(Of ApplicationUser))
        Dim users = Await (Await QueryListUsersWithDeletedAsync(corpSEQ)).Where(Function(m) m.削除フラグ = False And m.退職フラグ = False).OrderBy(Function(m) m.削除フラグ).ToListAsync()

        Return users
    End Function

    ' [dict] 一般ユーザ取得(削除含む)
    Public Async Function DictId2UserWithDeletedAsync(corpSEQ As Integer) As Task(Of Dictionary(Of Integer, ApplicationUser))
        Dim users = Await ListUsersWithDeletedAsync(corpSEQ)

        Dim mapId2User = New Dictionary(Of Integer, ApplicationUser)

        For Each user In users
            mapId2User(user.Id) = user
        Next

        Return mapId2User
    End Function


    ' [list] 一般ユーザ取得
    Public Async Function ListUsersAsync(corpSEQ As Integer) As Task(Of List(Of ApplicationUser))
        Dim users = Await (Await QueryListUsersAsync(corpSEQ)).ToListAsync()

        Return users
    End Function

    ' [count] 一般ユーザ取得
    Public Async Function CountUsersAsync(corpSEQ As Integer) As Task(Of Integer)
        Dim count = Await (Await QueryListUsersAsync(corpSEQ)).CountAsync()

        Return count
    End Function


    ' [get] ユーザ取得(削除含む)
    Public Async Function GetUserWithDeletedDbAsync(userSEQ As Integer) As Task(Of ApplicationUser)
        Dim user = Await (From a In db.Users Where a.Id = userSEQ).FirstOrDefaultAsync()
        If user Is Nothing Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If

        Return user
    End Function

    ' [query: get] ユーザ取得
    Private Function QueryGetUserAsync() As IQueryable(Of ApplicationUser)
        Dim query = From a In db.Users Where a.削除フラグ = False

        Return query
    End Function

    ' [get] ユーザ取得
    Public Async Function GetUserDbAsync(userSEQ As Integer) As Task(Of ApplicationUser)
        Dim user = Await QueryGetUserAsync().Where(Function(u) u.Id = userSEQ).FirstOrDefaultAsync()
        If user Is Nothing Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If

        Return user
    End Function

    ' [get] ユーザ取得 認証キー
    Public Async Function GetUserDbByAuthKeyAsync(authKey As String) As Task(Of ApplicationUser)
        Dim user = Await QueryGetUserAsync().Where(Function(m) m.認証キー = authKey).FirstOrDefaultAsync()
        If user Is Nothing Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If
        Return user
    End Function

    ' [get] ユーザ取得 username
    Public Async Function GetUserDbByUserNameAsync(userName As String) As Task(Of ApplicationUser)
        Dim user = Await QueryGetUserAsync().Where(Function(m) m.UserName = userName).FirstOrDefaultAsync()
        If user Is Nothing Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If
        Return user
    End Function

    ' [get] ユーザ取得 email
    Public Async Function GetUserDbByEmailAsync(email As String) As Task(Of ApplicationUser)
        Dim user = Await QueryGetUserAsync().Where(Function(m) m.Email = email).FirstOrDefaultAsync()
        If user Is Nothing Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If
        Return user
    End Function

    ' [update] ユーザログイン回数
    Public Async Function UpdateLoginAsync(userName As String) As Task
        Dim user = Await GetUserDbByUserNameAsync(userName)
        If user Is Nothing Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If

        user.最終ログイン日時 = ModelUpdateUtil.GetNowTime()
        user.ログイン回数 += 1
        Await db.SaveChangesAsync()
    End Function

    ' [update] ユーザログイン
    Public Async Function UpdateLoginInfoAsync(userSEQ As Integer, password As String) As Task
        Dim hasher = New PasswordHasher()
        Dim user = Await GetUserDbAsync(userSEQ)
        user.EmailConfirmed = True
        user.SecurityStamp = Guid.NewGuid().ToString()
        user.PasswordHash = hasher.HashPassword(password)
        user.本登録日時 = ModelUpdateUtil.GetNowTime()
        user.初回ログイン日時 = ModelUpdateUtil.GetNowTime()
        user.更新日時 = ModelUpdateUtil.GetNowTime()
        user.更新者Id = ModelUpdateUtil.GetUserID()

        Await db.SaveChangesAsync()
    End Function

    ' [update] 管理者ログイン
    Public Async Function UpdateAdminUserInfoAsync(userSEQ As Integer, careerPathId As Integer) As Task
        Dim user = Await GetUserDbAsync(userSEQ)
        user.現在キャリアパスId = careerPathId
        user.仮登録日時 = ModelUpdateUtil.GetNowTime()
        user.本登録日時 = ModelUpdateUtil.GetNowTime()
        user.初回ログイン日時 = ModelUpdateUtil.GetNowTime()
        user.更新日時 = ModelUpdateUtil.GetNowTime()
        user.更新者Id = ModelUpdateUtil.GetUserID()

        Await db.SaveChangesAsync()
    End Function

    ' [update] 評価キャリアパス
    Public Async Function UpdateCurrentAssessmentAsync(userSEQ As Integer, careerPathId As Integer?) As Task
        Dim user = Await GetUserDbAsync(userSEQ)
        user.評価キャリアパスId = careerPathId
        Await db.SaveChangesAsync()
    End Function

    ' [create] バリデーション email
    Public Async Function CreateValidationEmail(code As String, email As String, authKey As String) As Task
        Dim mail = New メール登録管理 With {
                .ページ識別子 = code,
                .メールアドレス = email,
                .認証キー = authKey
            }

        db.メール登録管理.Add(mail)
        Await db.SaveChangesAsync()
    End Function

    ' [update] ユーザネーム
    Public Async Function UpdateUserNameAsync(v As UserNameViewModel) As Task
        Try
            Dim user = Await GetUserDbAsync(v.UserSEQ)
            user.UserName = v.UserName
            Await db.SaveChangesAsync()
        Catch ex As DbUpdateException
            If SQLUtil.IsUniquekeyViolaion(ex) Then
                Throw New ErrorPageException(String.Format("{0}は既に利用されています。別のユーザ名を指定ください。", v.UserName))
            End If
            Throw ex
        End Try
    End Function

    ' [update] メールアドレス
    Public Async Function UpdateEmailAddressAsync(v As EmailAddressViewModel) As Task
        Dim user = Await GetUserDbAsync(v.UserSEQ)
        user.Email = v.Email
        Await db.SaveChangesAsync()
    End Function

    Public Function GetUserDbByUserId(db As ApplicationDbContext, userId As Integer) As ApplicationUser
        Dim user = (From a In db.Users Where a.Id = userId).FirstOrDefault()
        If user Is Nothing Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If

        Return user
    End Function
End Class

