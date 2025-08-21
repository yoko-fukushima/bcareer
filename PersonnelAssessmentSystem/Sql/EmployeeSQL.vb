Imports System.Data.Entity
Imports System.Data.Entity.Migrations
Imports System.Globalization
Imports System.Threading.Tasks
Imports System.Transactions
Imports System.Web.UI.WebControls.Expressions
Imports log4net
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.Owin
Imports PersonnelAssessmentSystem.Exception

Public Class EmployeeSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("EmployeeSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpSQL As CorpSQL
    Private ReadOnly careerPathSQL As CareerPathSQL

    Public Sub New(db As ApplicationDbContext)
        Me.db = db
        userSQL = New UserSQL(db)
        corpSQL = New CorpSQL(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    Public Class EmployeeListTmpViewModel
        Public Property チェック As Boolean
        Public Property UserSEQ As Integer
        Public Property 社員番号 As String
        Public Property 姓 As String
        Public Property 名 As String
        Public Property 役職コード As Integer?
        Public Property 部署コード As Integer?
        Public Property 役職 As String
        Public Property 部署 As String
        Public Property 性別 As String
        Public Property 削除フラグ As Boolean
        Public Property 生年月日 As Date
        Public Property 年齢 As Integer
        Public Property 入社年月日 As Date
        Public Property 勤務年数 As Integer
        Public Property メール受信区分 As Integer
        Public Property ユーザ登録 As Boolean
        Public Property キャリアパス名 As String
        Public Property キャリアパスId As Integer?
        Public Property キャリアパスコード As Integer?
        Public Property 退職フラグ As Boolean
        Public Property 退職年月日 As Date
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

    ' [dict] 社員
    Public Async Function DictId2EmployeesWithDeletedAsync(corpSEQ As Integer) As Task(Of Dictionary(Of Integer, EmployeeListTmpViewModel))
        Dim employees = Await ListEmployeesAsync(corpSEQ, True)
        Dim mapId2Employee = New Dictionary(Of Integer, EmployeeListTmpViewModel)
        For Each e In employees
            mapId2Employee(e.UserSEQ) = e
        Next

        Return mapId2Employee
    End Function

    ' [list] 社員
    Public Async Function ListEmployeesAsync(corpSEQ As Integer, Optional withDeleted As Boolean = False, Optional 退職フラグ As Boolean = False, Optional viewModel As EmployeeViewModel = Nothing, Optional withRetired As Boolean = False, Optional sectionPositionUser As String = Nothing) As Task(Of List(Of EmployeeListTmpViewModel))
        Dim assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        Dim queryAnnualEvaluationLast = assessmentEmployeeSQL.QueryListAssessmentEmployeeLast(corpSEQ)

        ' 部署を取得する
        Dim sectionSQL = New CorpSectionSQL(db)
        Dim querySection = (From ae In queryAnnualEvaluationLast
                            Join sections In sectionSQL.QueryListSections(corpSEQ) On sections.Id Equals ae.部署Id
                            Select New With {
                            ae.評価対象者SEQ,
                            sections.部署コード,
                            sections.部署名称
                        })

        ' 役職を取得する
        Dim positionSQL = New CorpPositionSQL(db)
        Dim queryPosition = (From ae In queryAnnualEvaluationLast
                             Join positions In positionSQL.QueryListPositions(corpSEQ) On positions.Id Equals ae.役職Id
                             Select New With {
                             ae.評価対象者SEQ,
                             positions.役職コード,
                             positions.役職名称
                         })

        ' 部署・役職と結合する
        Dim queryUser = Await userSQL.QueryListUsersAsync(corpSEQ)
        If withDeleted Then
            queryUser = Await userSQL.QueryListUsersWithDeletedAsync(corpSEQ)
        End If

        If viewModel Is Nothing Then
            viewModel = New EmployeeViewModel()
        End If

        Dim employees = Await (From users In queryUser
                               Group Join sections In querySection On users.Id Equals sections.評価対象者SEQ Into sections = Group From sectionsResult In sections.DefaultIfEmpty()
                               Group Join positions In queryPosition On users.Id Equals positions.評価対象者SEQ Into positions = Group From positionsResult In positions.DefaultIfEmpty()
                               Group Join cp In db.キャリアパス On users.現在キャリアパスId Equals cp.Id Into cp = Group From cpResult In cp.DefaultIfEmpty()
                               Where (viewModel.FilterId Is Nothing OrElse users.会社社員番号.Contains(viewModel.FilterId)) AndAlso
                                 (viewModel.FilterPosition Is Nothing OrElse positionsResult.役職名称.Contains(viewModel.FilterPosition)) AndAlso
                                 (viewModel.FilterSection Is Nothing OrElse sectionsResult.部署名称.Contains(viewModel.FilterSection))
                               Select New EmployeeListTmpViewModel With {
                                    .UserSEQ = users.Id,
                                    .社員番号 = users.会社社員番号,
                                    .部署コード = sectionsResult.部署コード,
                                    .部署 = sectionsResult.部署名称,
                                    .役職コード = positionsResult.役職コード,
                                    .役職 = positionsResult.役職名称,
                                    .姓 = users.姓,
                                    .名 = users.名,
                                    .性別 = users.性別,
                                    .削除フラグ = users.削除フラグ,
                                    .生年月日 = users.生年月日,
                                    .入社年月日 = users.入社年月日,
                                    .メール受信区分 = users.メール受信区分,
                                    .ユーザ登録 = users.EmailConfirmed,
                                    .キャリアパス名 = cpResult.キャリアパス名,
                                    .キャリアパスId = cpResult.Id,
                                    .キャリアパスコード = cpResult.コード,
                                    .退職年月日 = If(users.退職年月日.HasValue, users.退職年月日, DateTime.MinValue),
                                    .退職フラグ = users.退職フラグ,
                                    .管理画面 = users.管理画面,
                                    .キャリアパス閲覧 = users.キャリアパス閲覧,
                                    .最終評価確認 = users.最終評価確認,
                                    .目標 = users.目標,
                                    .コンピテンシー = users.コンピテンシー,
                                    .OneOnOne = users.OneOnOne,
                                    .評価結果 = users.評価結果,
                                    .ステージ = users.ステージ,
                                    .進捗管理 = users.進捗管理,
                                    .所定労働時間 = users.所定労働時間,
                                    .労働日数 = users.労働日数,
                                    .コアバリューシート = users.コアバリューシート
                               }).ToListAsync()
        If sectionPositionUser IsNot Nothing Then
            employees = employees.Where(Function(m) m.UserSEQ = sectionPositionUser).ToList()
            Return employees
        End If

        ' 削除済みを最後にソート
        If Not withRetired Then
            If Not 退職フラグ Then
                employees = employees.Where(Function(m) Not m.退職フラグ).OrderBy(Function(m) m.削除フラグ).ThenBy(Function(m) m.退職フラグ).ToList()
            Else
                employees = employees.Where(Function(m) m.退職フラグ).OrderBy(Function(m) m.退職フラグ).ThenBy(Function(m) m.削除フラグ).ToList()
            End If
        End If

        If viewModel.SortFields.Count > 0 Then
            viewModel.Sort = String.Join(", ", viewModel.SortFields)
            For i As Integer = 0 To viewModel.SortFields.Count - 1
                Select Case viewModel.SortFields(i)
                    Case "社員番号"
                        employees = If(viewModel.SortOrders(i).ToLower() = "desc",
                             employees.OrderByDescending(Function(m) m.社員番号).ToList(),
                             employees.OrderBy(Function(m) m.社員番号).ToList())
                    Case "氏名"
                        employees = If(viewModel.SortOrders(i).ToLower() = "desc",
                             employees.OrderByDescending(Function(m) FormatUtil.UserName(m).Trim().ToLower()).ToList(),
                             employees.OrderBy(Function(m) FormatUtil.UserName(m).Trim().ToLower()).ToList())
                    Case "所属部署"
                        employees = If(viewModel.SortOrders(i).ToLower() = "desc",
                             employees.OrderByDescending(Function(m) m.部署).ToList(),
                             employees.OrderBy(Function(m) m.部署).ToList())
                    Case "役職"
                        employees = If(viewModel.SortOrders(i).ToLower() = "desc",
                             employees.OrderByDescending(Function(m) m.役職).ToList(),
                             employees.OrderBy(Function(m) m.役職).ToList())
                End Select
            Next
        End If
        Return employees
    End Function

    Public Async Function UpdateStatusEmployeeDetailAsync(userSEQ As Integer) As Task
        Dim user = Await userSQL.GetUserDbAsync(userSEQ)
        user.退職フラグ = False
        Await db.SaveChangesAsync()
    End Function

    ' [delete] 社員
    Public Async Function DeleteEmployeeDetailAsync(userSEQ As Integer) As Task
        Dim user = Await userSQL.GetUserDbAsync(userSEQ)
        user.削除フラグ = True
        user.削除者 = ModelUpdateUtil.GetUserID
        user.削除日時 = ModelUpdateUtil.GetNowTime
        user.Email = Nothing

        Await db.SaveChangesAsync()
    End Function

    ' [update/create] 社員
    Public Async Function UpdateOrCreateEmployeeAsync(
        corpSEQ As Integer,
        context As HttpContextBase,
        viewModel As EmployeeDetailViewModel
    ) As Task(Of EmployeeDetailViewModel)
        Dim loginUserSEQ As Integer = HttpContext.Current.User.Identity.GetUserId()

        If (viewModel.UserSEQ = 0) Then
            ' ユーザを作成する
            Dim createUserDb = Await CreateEmployeeDetailAsync(corpSEQ, loginUserSEQ, context, viewModel)
            viewModel.UserSEQ = createUserDb.Id
        Else
            ' ユーザを更新する
            Dim mailAddress = ""
            If viewModel.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
                mailAddress = viewModel.メールアドレス
            End If

            Dim user = Await userSQL.GetUserDbAsync(viewModel.UserSEQ)
            user.会社社員番号 = viewModel.社員番号
            user.姓 = viewModel.姓
            user.姓カナ = viewModel.姓カナ
            user.名 = viewModel.名
            user.名カナ = viewModel.名カナ
            user.性別 = viewModel.性別
            user.生年月日 = viewModel.生年月日
            user.入社年月日 = viewModel.入社年月日
            user.メール受信区分 = viewModel.メール受信区分
            user.現在キャリアパスId = viewModel.キャリアパスId
            user.Email = mailAddress
            user.更新者Id = ModelUpdateUtil.GetUserID()
            user.更新日時 = ModelUpdateUtil.GetNowTime()
            user.退職年月日 = viewModel.退職年月日
            user.退職理由 = viewModel.退職理由
            user.退職フラグ = viewModel.退職フラグ
            user.所定労働時間 = viewModel.所定労働時間
            user.労働日数 = viewModel.労働日数

            Await db.SaveChangesAsync()
        End If

        Return viewModel

    End Function

    ' [bulk create] 社員
    Async Function BulkInsertEmployeeAsync(
        corpSEQ As Integer,
        adminSEQ As Integer,
        context As HttpContextBase,
        viewModels As List(Of EmployeeDetailViewModel)
    ) As Task
        ' トランザクションを開始する
        Using transaction = New TransactionScope(System.Transactions.TransactionScopeAsyncFlowOption.Enabled)
            For Each viewModel In viewModels
                Try
                    Await CreateEmployeeDetailAsync(corpSEQ, adminSEQ, context, viewModel)
                Catch exception As ErrorPageException
                    ' ロールバックする
                    transaction.Dispose()
                    Throw exception
                Catch exception As System.Exception
                    ' ロールバックする
                    transaction.Dispose()
                    Throw New ErrorPageException("ユーザーの登録に失敗しました。")
                End Try
            Next

            ' コミットする
            transaction.Complete()
        End Using
    End Function

    ' [create] 社員
    Public Async Function CreateEmployeeDetailAsync(
        corpSEQ As Integer,
        adminSEQ As Integer,
        context As HttpContextBase,
        viewModel As EmployeeDetailViewModel
    ) As Task(Of ApplicationUser)

        ' キャリアパスの所有者チェック
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(viewModel.キャリアパスId)
        If careerPath.事業所SEQ <> corpSEQ Then
            Throw New ResourceNotFoundException("キャリアパスが存在しません。")
        End If

        Dim corpDb = Await corpSQL.GetCorpDbAsync(corpSEQ)

        ' トランザクションを開始する
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 本人メールを指定する
            Dim email = ""
            If viewModel.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
                email = viewModel.メールアドレス
            End If

            ' emailが空の場合ロールが登録できないため、空の場合ダミーの値を入力する
            ' ロール登録後に削除する
            Dim dummyEmail = CalcUtil.RandomStringOnlyAlphabet(10) + "dummy@example.com"
            If email Is Nothing Or email = "" Then
                email = dummyEmail
            End If

            ' ユーザーを登録する
            Dim password = CalcUtil.RandomString(8)
            Dim userDb = db.Users.Add(New ApplicationUser With {
                .UserName = CalcUtil.RandomString(8),
                .認証キー = password,
                .会社社員番号 = viewModel.社員番号,
                .姓 = viewModel.姓,
                .姓カナ = viewModel.姓カナ,
                .名 = viewModel.名,
                .名カナ = viewModel.名カナ,
                .性別 = viewModel.性別,
                .生年月日 = viewModel.生年月日,
                .入社年月日 = viewModel.入社年月日,
                .メール受信区分 = viewModel.メール受信区分,
                .Email = email,
                .事業所SEQ = corpSEQ,
                .管理者SEQ = adminSEQ,
                .現在キャリアパスId = viewModel.キャリアパスId,
                .仮登録日時 = ModelUpdateUtil.GetNowTime(),
                .更新者Id = ModelUpdateUtil.GetUserID(),
                .更新日時 = ModelUpdateUtil.GetNowTime(),
                .所定労働時間 = viewModel.所定労働時間,
                .労働日数 = viewModel.労働日数
            })

            ' ユーザーを登録する
            Try
                Await db.SaveChangesAsync()

                ' ロールを登録する
                Dim UserManager = context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
                Await UserManager.AddToRoleAsync(userDb.Id, "General")

                ' emailがdummyの場合削除する
                If email = dummyEmail Then
                    userDb.Email = ""
                End If

                ' UserNameを更新する
                userDb.UserName = corpDb.会社Id + userDb.Id.ToString("00000")
                Await db.SaveChangesAsync()
            Catch exception As System.Exception
                logger.Error(exception)
                ' ロールバックする
                transaction.Dispose()
                Throw New ErrorPageException("ユーザーの登録に失敗しました。")
            End Try

            ' コミットする
            transaction.Complete()

            Return userDb
        End Using
    End Function

    Public Async Function IsDuplicateEmployeeEmail(userSEQ As Integer, email As String, emailRecieveClass As Integer) As Task(Of Boolean)
        ' 自分に送信の場合のみチェックする 
        If emailRecieveClass <> G.EMAIL_CATEGORY_ENABLE Then
            Return False
        End If

        ' 新規の場合
        If userSEQ = 0 Then
            Try
                Dim userDb = Await userSQL.GetUserDbByEmailAsync(email)
                Return True
            Catch ex As ResourceNotFoundException
                Return False
            End Try
        End If

        ' 更新の場合
        Try
            Dim userDb = Await userSQL.GetUserDbByEmailAsync(email)
            If userDb.Id = userSEQ Then
                Return False
            Else
                Return True
            End If
        Catch ex As ResourceNotFoundException
            Return False
        End Try
        Return False
    End Function

    Public Async Function UpdateListPermissionAsync(corpSEQ As Integer, listUser As EmployeeViewModel, isDetailPermission As Boolean) As Task
        Dim queryUser = Await userSQL.QueryListUsersAsync(corpSEQ)
        Dim listEmployee = Await queryUser.ToListAsync()

        For Each item In listEmployee
            Dim userInList = listUser.社員一覧.Find(Function(u) u.UserSEQ = item.Id)

            If userInList IsNot Nothing Then
                If isDetailPermission Then
                    item.目標 = userInList.目標
                    item.コンピテンシー = userInList.コンピテンシー
                    item.OneOnOne = userInList.OneOnOne
                    item.評価結果 = userInList.評価結果
                    item.ステージ = userInList.ステージ
                    item.進捗管理 = userInList.進捗管理
                    item.コアバリューシート = userInList.コアバリューシート
                Else
                    item.管理画面 = userInList.管理画面
                    item.キャリアパス閲覧 = userInList.キャリアパス閲覧
                End If
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function CreateUpdateAssessmentEmployeesAllAsync(Model As SheetEvaluationManagementViewModel) As Task
        If Model Is Nothing Then Return
        If Model.Id = 0 Then
            Dim createSheetDb = db.SheetEvaluationManagements.Add(New SheetEvaluationManagement With {
        .対象期間From = Model.対象期間From,
        .対象期間To = Model.対象期間To,
        .実施予定日 = Model.実施予定日,
        .実施時間From = Model.実施時間From,
        .実施時間To = Model.実施時間To,
        .対象者 = Model.対象者,
        .メンタ一 = Model.メンタ一,
        .userSEQ = Model.userSEQ,
        .CreateDate = ModelUpdateUtil.GetNowTime(),
         .CreateBy = Model.userSEQ
        })
        Else
            Dim existSheetEvaluationManagement = db.SheetEvaluationManagements.Find(Model.Id)

            If existSheetEvaluationManagement IsNot Nothing Then
                existSheetEvaluationManagement.対象期間From = Model.対象期間From
                existSheetEvaluationManagement.対象期間To = Model.対象期間To
                existSheetEvaluationManagement.実施予定日 = Model.実施予定日
                existSheetEvaluationManagement.実施時間From = Model.実施時間From
                existSheetEvaluationManagement.実施時間To = Model.実施時間To
                existSheetEvaluationManagement.対象者 = Model.対象者
                existSheetEvaluationManagement.メンタ一 = Model.メンタ一
                existSheetEvaluationManagement.UpdateBy = Model.userSEQ
                existSheetEvaluationManagement.UpdateDate = ModelUpdateUtil.GetNowTime()

            End If
        End If
        Await db.SaveChangesAsync()
    End Function

    Public Async Function GetPositionAndSectionByUserIdAsync(corpSEQ As Integer, positionId As Integer?, sectionId As Integer?) As Task(Of EmployeeListTmpViewModel)
        Dim sectionSQL = New CorpSectionSQL(db)
        Dim positionSQL = New CorpPositionSQL(db)

        Dim query = Await (From sections In sectionSQL.QueryListSections(corpSEQ)
                           Join positions In positionSQL.QueryListPositions(corpSEQ) On positions.事業所SEQ Equals sections.事業所SEQ
                           Where sections.Id = sectionId AndAlso positions.Id = positionId
                           Select New With {
                             sections.部署名称,
                             positions.役職名称
                           }).FirstOrDefaultAsync()

        Dim result As New EmployeeListTmpViewModel()

        If query IsNot Nothing Then
            result.部署 = query.部署名称
            result.役職 = query.役職名称
        End If

        Return result
    End Function

    Public Async Function ListTargetPeriodAsync(dateFrom As String, dateTo As String) As Task(Of List(Of Integer))
        Dim result = Await (From setting In db.年度評価個人設定
                            Join career In db.キャリアパス On career.Id Equals setting.キャリアパスId
                            Select New With {
                                setting,
                                career
                            }).ToListAsync()
        Dim dateF As Date
        Dim dateT As Date
        DateTime.TryParseExact(dateFrom, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dateF)
        DateTime.TryParseExact(dateTo, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dateT)

        Return result.Where(Function(x) x.career.年度 > 0 AndAlso Between(dateF, dateT, x.career)).
                                Select(Function(x) x.setting.評価対象者SEQ).ToList()

    End Function

    Private Function Between(dateF As Date, dateTo As String, career As キャリアパス) As Boolean
        Dim startMonth As Integer
        Dim endMonth As Integer
        Dim year As Integer

        If career.評価回数 = 1 Then
            startMonth = career.上期開始月_1回目
            endMonth = career.下期開始月_1回目
        Else
            startMonth = career.上期開始月_2回目
            endMonth = career.下期開始月_2回目
        End If
        year = career.年度

        year = If(startMonth < endMonth, year, year + 1)
        Dim dtStart = New Date(year, startMonth, 1, 0, 0, 0, DateTimeKind.Local)
        Dim dtEnd = New Date(year, endMonth, 1, 0, 0, 0, DateTimeKind.Local)

        Return (dateF <= dtEnd AndAlso dtEnd <= dateTo) OrElse (dateF <= dtStart AndAlso dtStart <= dateTo)
    End Function
End Class