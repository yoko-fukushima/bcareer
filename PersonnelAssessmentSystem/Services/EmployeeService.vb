Imports System.Data.Entity
Imports System.Globalization
Imports System.Threading.Tasks
Imports System.Transactions
Imports iTextSharp.text.pdf.AcroFields
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

Public Class EmployeeService
    Private ReadOnly logger As ILog = LogManager.GetLogger("EmployeeService")
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly userService As UserService
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpService As CorpService
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly settingSheetQuestionSQL As SettingSheetQuestionSQL
    Private ReadOnly planService As ChargingPlanService
    Private ReadOnly evaluation1on1SQL As Evaluation1on1SQL

    Sub New(db)
        employeeSQL = New EmployeeSQL(db)
        userService = New UserService(db)
        userSQL = New UserSQL(db)
        corpService = New CorpService(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        settingSheetQuestionSQL = New SettingSheetQuestionSQL(db)
        planService = New ChargingPlanService()
        evaluation1on1SQL = New Evaluation1on1SQL(db)
    End Sub

    ' 権限チェック
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim user = Await userService.GetUserAsync(id)

        If (corpSEQ <> user.事業所SEQ) Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If

        Return True
    End Function

    ' [map] IDと従業員の辞書
    Public Async Function MapEmployeesWithDeletedAsync(corpSEQ As Integer) As Task(Of Dictionary(Of Integer, ApplicationUser))
        Dim mapId2Employee = New Dictionary(Of Integer, ApplicationUser)
        Dim employees = Await userSQL.ListUsersWithDeletedAsync(corpSEQ)

        For Each employee In employees
            mapId2Employee(employee.Id) = employee
        Next

        Return mapId2Employee
    End Function

    ' [list] 社員
    Public Async Function ListEmployeesAsync(corpSEQ As Integer, Optional sort As String = "id", Optional 退職フラグ As Boolean = False, Optional year As Integer? = Nothing) As Task(Of EmployeeViewModel)
        Dim employees = Await employeeSQL.ListEmployeesAsync(corpSEQ, False, 退職フラグ)

        ' ID・部署・役職でソート
        If sort = "id" Then
            employees = employees.OrderBy(Function(m) m.社員番号).ToList()
        ElseIf sort = "position" Then
            employees = employees.OrderBy(Function(m) m.役職コード).ToList()
        ElseIf sort = "section" Then
            employees = employees.OrderBy(Function(m) m.部署コード).ToList()
        End If

        Dim tempDate As DateTime
        Dim yearsRetiredList = employees _
            .Where(Function(e) Not String.IsNullOrEmpty(e.退職年月日) AndAlso DateTime.TryParseExact(e.退職年月日, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, tempDate)) _
            .Select(Function(e)
                        Dim dateValue As DateTime
                        DateTime.TryParseExact(e.退職年月日, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, dateValue)
                        Dim yearRetired = dateValue.Year
                        Return yearRetired
                    End Function) _
        .Distinct() _
        .OrderBy(Function(y) y) _
        .ToList()

        If year.HasValue AndAlso Not yearsRetiredList.Contains(year.Value) Then
            yearsRetiredList.Add(year.Value)
            yearsRetiredList = yearsRetiredList.OrderBy(Function(y) y).ToList()
        End If

        Dim selectListItems As New List(Of SelectListItem)
        For Each yearRetired In yearsRetiredList
            selectListItems.Add(New SelectListItem With {
                .Text = yearRetired.ToString() & "年",
                .Value = yearRetired.ToString()
        })
        Next

        If year.HasValue Then
            For Each item In selectListItems
                If item.Value = year.Value.ToString() Then
                    item.Selected = True
                End If
            Next
        End If

        If year.HasValue Then
            employees = employees.Where(Function(m) m.退職年月日.Year = year.Value).ToList()
        End If

        Dim employeeList = New List(Of EmployeeListViewModel)
        For Each employee In employees
            Dim 年齢 = -1
            Dim 生年月日 = ""
            If employee.生年月日.Year <> 9999 Then
                年齢 = GetAge(employee.生年月日)
                生年月日 = employee.生年月日
            End If
            Dim 勤務年数 As String = ""
            Dim 入社年月日 = ""
            If employee.入社年月日.Year <> 9999 Then
                入社年月日 = employee.入社年月日
                If Not 退職フラグ Then
                    勤務年数 = GetLengthOfService(employee.入社年月日)
                Else
                    勤務年数 = GetRetirementLengthOfService(employee.入社年月日, employee.退職年月日)
                End If
            End If

            If Not 退職フラグ Then
                employeeList.Add(New EmployeeListViewModel With {
                    .UserSEQ = employee.UserSEQ,
                    .社員番号 = employee.社員番号,
                    .氏名 = FormatUtil.UserName(employee),
                    .役職 = employee.役職,
                    .所属部署 = employee.部署,
                    .性別 = GetSex(employee.性別),
                    .生年月日 = 生年月日,
                    .年齢 = 年齢,
                    .入社年月日 = 入社年月日,
                    .勤務年数 = 勤務年数,
                    .メール受信区分 = employee.メール受信区分,
                    .キャリアパス名 = employee.キャリアパス名,
                    .ユーザ登録 = employee.ユーザ登録,
                    .管理画面 = employee.管理画面,
                    .キャリアパス閲覧 = employee.キャリアパス閲覧,
                    .目標 = employee.目標,
                    .コンピテンシー = employee.コンピテンシー,
                    .OneOnOne = employee.OneOnOne,
                    .評価結果 = employee.評価結果,
                    .ステージ = employee.ステージ,
                    .進捗管理 = employee.進捗管理
                })
            Else
                employeeList.Add(New EmployeeListViewModel With {
                    .UserSEQ = employee.UserSEQ,
                    .社員番号 = employee.社員番号,
                    .氏名 = FormatUtil.UserName(employee),
                    .役職 = employee.役職,
                    .所属部署 = employee.部署,
                    .性別 = GetSex(employee.性別),
                    .生年月日 = 生年月日,
                    .年齢 = 年齢,
                    .入社年月日 = 入社年月日,
                    .退職年月日 = employee.退職年月日.ToString("yyyy/MM/dd"),
                    .勤務年数 = 勤務年数,
                    .メール受信区分 = employee.メール受信区分,
                    .キャリアパス名 = employee.キャリアパス名,
                    .ユーザ登録 = employee.ユーザ登録,
                    .退職フラグ = True
                })
            End If
        Next

        Dim viewModel = New EmployeeViewModel With {
                .社員一覧 = employeeList,
                .Sort = sort,
                .Year = year,
                .年度一覧 = selectListItems,
                .ソート一覧 = GetSortList()
        }

        Return viewModel
    End Function

    ' [list] 社員
    Public Async Function ListEvaluation1on1Async(corpSEQ As Integer, Optional 退職フラグ As Boolean = False, Optional vModel As EmployeeViewModel = Nothing, Optional sectionPositionUser As String = Nothing) As Task(Of EmployeeViewModel)

        Dim employees = Await employeeSQL.ListEmployeesAsync(corpSEQ, False, False, vModel)
        If sectionPositionUser IsNot Nothing Then
            employees = Await employeeSQL.ListEmployeesAsync(corpSEQ, False, False, vModel, False, sectionPositionUser)
            Dim user = New List(Of EmployeeListViewModel)
            For Each employee In employees
                user.Add(New EmployeeListViewModel With {
                    .社員番号 = employee.社員番号,
                    .氏名 = FormatUtil.UserName(employee),
                    .役職 = employee.役職,
                    .所属部署 = employee.部署,
                    .管理画面 = employee.管理画面,
                    .キャリアパス閲覧 = employee.キャリアパス閲覧,
                    .目標 = employee.目標,
                    .コンピテンシー = employee.コンピテンシー,
                    .OneOnOne = employee.OneOnOne,
                    .評価結果 = employee.評価結果,
                    .ステージ = employee.ステージ,
                    .進捗管理 = employee.進捗管理,
                    .UserSEQ = employee.UserSEQ
                })
            Next
            Dim v = New EmployeeViewModel With {
               .社員一覧 = user
                 }
            Return v
        End If
        Dim targetPeriods = Await evaluation1on1SQL.ListTargetPeriodAsync(vModel.DateFrom, vModel.DateTo)
        employees = employees.Where(Function(x) x.OneOnOne AndAlso targetPeriods.Any(Function(y) y = x.UserSEQ)).ToList()

        Dim employeeList = New List(Of EmployeeListViewModel)
        For Each employee In employees
            employeeList.Add(New EmployeeListViewModel With {
                .社員番号 = employee.社員番号,
                .氏名 = FormatUtil.UserName(employee),
                .役職 = employee.役職,
                .所属部署 = employee.部署,
                .管理画面 = employee.管理画面,
                .キャリアパス閲覧 = employee.キャリアパス閲覧,
                .目標 = employee.目標,
                .コンピテンシー = employee.コンピテンシー,
                .OneOnOne = employee.OneOnOne,
                .評価結果 = employee.評価結果,
                .ステージ = employee.ステージ,
                .進捗管理 = employee.進捗管理,
                .UserSEQ = employee.UserSEQ
            })
        Next

        Dim List氏名 = Await userSQL.ListUserOptionsAsync(corpSEQ)
        Dim employeeListFilter = New List(Of EmployeeListViewModel)
        If vModel.FilterName IsNot Nothing Then
            For Each employee In employeeList
                If employee.氏名.Contains(vModel.FilterName) Then
                    employeeListFilter.Add(employee)
                End If
            Next
        Else
            employeeListFilter = employeeList
        End If

        Dim viewModel = New EmployeeViewModel With {
                .社員一覧 = employeeListFilter,
                .FilterId = vModel.FilterId,
                .FilterName = vModel.FilterName,
                .FilterPosition = vModel.FilterPosition,
                .FilterSection = vModel.FilterSection,
                .List氏名1 = List氏名,
                .List氏名2 = List氏名
        }

        Return viewModel
    End Function

    ' [get] 社員
    Public Async Function GetEmployeeAsync(corpSEQ As Integer, userSEQ As Integer) As Task(Of EmployeeDetailViewModel)
        ' 権限チェック
        Await Can(userSEQ)

        Dim user = Await userService.GetUserAsync(userSEQ)
        Dim viewModel = New EmployeeDetailViewModel With {
            .UserSEQ = user.Id,
            .社員番号 = user.会社社員番号,
            .姓 = user.姓,
            .姓カナ = user.姓カナ,
            .名 = user.名,
            .名カナ = user.名カナ,
            .性別 = user.性別,
            .生年月日 = user.生年月日,
            .入社年月日 = user.入社年月日,
            .メール受信区分 = user.メール受信区分,
            .メールアドレス = user.Email,
            .キャリアパスId = user.現在キャリアパスId,
            .評価キャリアパスId = user.評価キャリアパスId,
            .性別一覧 = GetSexList(),
            .キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(corpSEQ, 0),
            .退職年月日 = user.退職年月日,
            .退職理由 = user.退職理由,
            .所定労働時間 = user.所定労働時間,
            .労働日数 = user.労働日数
        }

        Return viewModel
    End Function

    ' [get] 社員 空
    Public Async Function GeEmptyEmployeeDetailAsync(corpSEQ As Integer) As Task(Of EmployeeDetailViewModel)
        Dim defaultCareerPath = Await careerPathSQL.GetDefaultCareerPathAsync(corpSEQ)

        Dim viewModel = New EmployeeDetailViewModel With {
            .性別 = 99999999,
            .性別一覧 = GetSexList(),
            .キャリアパスId = defaultCareerPath.Id,
            .キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(corpSEQ, 0)
        }

        Return viewModel
    End Function

    ' [update/create] 社員
    Public Async Function UpdateOrCreateEmployeeAsync(
        corpSEQ As Integer,
        context As HttpContextBase,
        viewModel As EmployeeDetailViewModel
    ) As Task(Of EmployeeDetailViewModel)

        ' 新規場合にプランの上限チェック
        If viewModel.UserSEQ = 0 Then
            Await CanAddEmployee(corpSEQ, 1)
        End If

        ' 権限チェック
        ' 新規作成以外の場合に、ログインユーザの事業所SEQを確認
        If viewModel.UserSEQ <> 0 Then
            Await Can(viewModel.UserSEQ)
        End If

        If viewModel.退職年月日 IsNot Nothing Then
            viewModel.退職フラグ = True
        Else
            viewModel.退職フラグ = False
        End If

        viewModel = Await employeeSQL.UpdateOrCreateEmployeeAsync(corpSEQ, context, viewModel)

        Return viewModel
    End Function

    ' [mail] 社員
    Public Async Function SendEmployeeAsync(corpSEQ As Integer, Request As HttpRequestBase, userSEQ As Integer) As Task
        ' 権限チェック
        Await Can(userSEQ)

        ' 管理者ユーザ取得する
        Dim admin = Await userService.GetAdmin(corpSEQ)

        ' 社員を取得する
        Dim e = Await userService.GetUserAsync(userSEQ)

        ' Emailを送信する
        If e.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Await MailUtil.SendCommonUserRegistrationEmailAsync(Request, FormatUtil.UserName(e), e.UserName, e.認証キー, e.Email)
        End If

    End Function

    ' [mail] 社員
    Public Async Function SendEmployeesAsync(corpSEQ As Integer, Request As HttpRequestBase) As Task
        ' 管理者ユーザ取得する
        Dim admin = Await userService.GetAdmin(corpSEQ)

        ' 社員を取得する
        Dim query = Await userSQL.QueryListUsersAsync(corpSEQ)
        Dim employees = Await (From a In query Where a.EmailConfirmed = False).ToListAsync

        ' メールを送信する
        For Each e In employees
            If e.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
                Await MailUtil.SendCommonUserRegistrationEmailAsync(Request, FormatUtil.UserName(e), e.UserName, e.認証キー, e.Email)
            End If
        Next
    End Function

    ' [get] PDF 社員
    Public Async Function GetEmployeePDFDetailAsync(corpSEQ As Integer, userSEQ As Integer) As Task(Of EmployeePDFDetailViewModel)
        ' 権限チェック
        Await Can(userSEQ)

        Dim employeeDb = Await userSQL.GetUserDbAsync(userSEQ)
        Dim viewModel = New EmployeePDFDetailViewModel With {
            .FullName = FormatUtil.UserName(employeeDb),
            .UserName = employeeDb.UserName,
            .AuthKey = employeeDb.認証キー
        }

        Return viewModel
    End Function

    ' [list] PDF 社員
    Public Async Function ListEmployeePDFAsync(corpSEQ As Integer) As Task(Of List(Of EmployeePDFDetailViewModel))
        Dim employeeDbs = Await userSQL.ListUsersAsync(corpSEQ)

        Dim employees = New List(Of EmployeePDFDetailViewModel)

        For Each employeeDb In employeeDbs
            If employeeDb.メール受信区分 = G.EMAIL_CATEGORY_DISABLE And employeeDb.EmailConfirmed = False Then
                employees.Add(New EmployeePDFDetailViewModel With {
                    .FullName = FormatUtil.UserName(employeeDb),
                    .UserName = employeeDb.UserName,
                    .AuthKey = employeeDb.認証キー
                })
            End If
        Next

        Return employees
    End Function

    ' [list] Export 社員
    Async Function GetExportEmployeeAsync(corpSEQ As Integer, viewModel As EmployeeViewModel) As Task(Of List(Of EmployeeDetailViewModel))
        ' チェック済みのユーザSEQの一覧を作成する
        Dim userSEQs = New List(Of Integer)
        For Each model In viewModel.社員一覧
            If model.チェック Then
                userSEQs.Add(model.UserSEQ)
            End If
        Next

        ' DBモデルを取得する
        Dim employees = Await userSQL.QueryListUsersAsync(corpSEQ)
        Dim viewModels = Await (From users In employees
                                Join careerPath In careerPathSQL.QueryListCareerPaths(corpSEQ, 0) On users.現在キャリアパスId Equals careerPath.Id
                                Where users.事業所SEQ = corpSEQ And userSEQs.Contains(users.Id)
                                Select New EmployeeDetailViewModel With {
                                  .UserSEQ = users.Id,
                                  .社員番号 = users.会社社員番号,
                                  .姓 = users.姓,
                                  .姓カナ = users.姓カナ,
                                  .名 = users.名,
                                  .名カナ = users.名カナ,
                                  .性別 = users.性別,
                                  .生年月日 = users.生年月日,
                                  .入社年月日 = users.入社年月日,
                                  .メール受信区分 = users.メール受信区分,
                                  .メールアドレス = users.Email,
                                  .キャリアパスId = users.現在キャリアパスId,
                                  .キャリアパスコード = careerPath.コード
                              }).ToListAsync()
        Return viewModels
    End Function

    ' [delete] 社員
    Public Async Function DeleteEmployeeDetailAsync(userSEQ As Integer) As Task
        ' 権限チェック
        Await Can(userSEQ)

        Await employeeSQL.DeleteEmployeeDetailAsync(userSEQ)
    End Function

    Public Async Function CanAddEmployee(corpSEQ As Integer, addCount As Integer) As Task(Of Boolean)
        ' プランの上限人数を取得
        Dim planCode = (Await corpService.GetCorpAsync(corpSEQ)).契約プラン
        Dim maxNumberPlan = planService.GetChargingPlanMaximum(planCode)

        ' 現在の人数を取得
        Dim currNumber = Await userSQL.CountUsersAsync(corpSEQ)

        ' 追加後の人数を取得
        Dim nextNumber = currNumber + addCount

        ' 上限に達していないか確認
        If (nextNumber > maxNumberPlan) Then
            Throw New ErrorPageException(String.Format("プランの上限({0}人)です。現在の登録者数({1}人)", maxNumberPlan, currNumber))
        End If

        Return True
    End Function


    Private Function GetSortList() As List(Of SelectListItem)
        Dim itemList = New List(Of SelectListItem)
        itemList.Add(New SelectListItem With {.Text = "社員番号", .Value = "id"})
        itemList.Add(New SelectListItem With {.Text = "部署", .Value = "section"})
        itemList.Add(New SelectListItem With {.Text = "役職", .Value = "position"})

        ' リストを返す
        Return itemList
    End Function

    Public Function GetAge(birthDay As Date) As Integer
        Dim today = Now
        Dim age = today.Year - birthDay.Year

        If birthDay > today.AddYears(-age) Then
            age -= 1
        End If

        Return age
    End Function

    Private Function GetLengthOfService(joinedDay As Date) As String

        ' 入社日が未来の場合は全角ハイフンを表示
        If Now < joinedDay Then
            Return "―"
        End If

        ' 入社日を設定します
        Dim hireDate As Date = New Date(joinedDay.Year, joinedDay.Month, 1)

        ' 現在の日付を取得します
        Dim currentDate As Date = New Date(Now.Year, Now.Month, 1)

        ' 入社日から現在日までの年月を計算します
        Dim years As Integer = DateDiff(DateInterval.Year, hireDate, currentDate)
        Dim months As Integer = DateDiff(DateInterval.Month, hireDate.AddYears(years), currentDate)

        ' 入社月が現在の月よりも後ろにある場合、1ヶ月を引きます
        If months < 0 Then
            years -= 1
            months = 12 + months
        End If
        Dim retStr As String = years & "年 " & months & "ヶ月"
        Return retStr
    End Function

    Private Function GetRetirementLengthOfService(joinedDay As Date, retiredDay As Date) As String
        If retiredDay < joinedDay Then
            Return "―"
        End If

        Dim hireDate As Date = New Date(joinedDay.Year, joinedDay.Month, 1)
        Dim retireDate As Date = New Date(retiredDay.Year, retiredDay.Month, 1)

        Dim years As Integer = DateDiff(DateInterval.Year, hireDate, retireDate)
        Dim months As Integer = DateDiff(DateInterval.Month, hireDate.AddYears(years), retireDate)

        If months < 0 Then
            years -= 1
            months = 12 + months
        End If

        Dim retStr As String = $"{years}年 {months}ヶ月"
        Return retStr
    End Function


    Private Function GetSex(val As Integer) As String
        If val = 0 Then
            Return "男"
        Else
            Return "女"
        End If
    End Function

    Private Function GetSexList() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem) From {
            New SelectListItem With {.Text = "男", .Value = 0},
            New SelectListItem With {.Text = "女", .Value = 1}
        }

        Return list
    End Function

    Public Shared Function GetMailReceiveCategory(cateogryCode As Integer) As String
        If cateogryCode = G.EMAIL_CATEGORY_ENABLE Then
            Return "社員自身に送信"
        ElseIf cateogryCode = G.EMAIL_CATEGORY_DISABLE Then
            Return "無効"
        Else
            Return "管理者に送信"
        End If
    End Function

    ' [update] 通知
    Public Async Function UpdatePermissionAsync(corpSEQ As Integer, viewModel As EmployeeViewModel, isDetailPermission As Boolean, Optional sort As String = "id") As Task
        For Each item In viewModel.社員一覧
            Await Can(item.UserSEQ)
        Next

        Await employeeSQL.UpdateListPermissionAsync(corpSEQ, viewModel, isDetailPermission)
    End Function
    ' [list] 社員
    Public Async Function ListSettingSheetQuestion1on1Async(Optional id As Integer? = Nothing, Optional corpSEQ As Integer? = Nothing) As Task(Of List(Of SettingSheetQuestionViewModel))

        Dim settingSheetQuestions = Await settingSheetQuestionSQL.ListSettingSheetQuestion(corpSEQ)
        Dim settingSheetQuestionList = New List(Of SettingSheetQuestionViewModel)
        If id Is Nothing Then
            For Each settingSheetQuestion In settingSheetQuestions
                settingSheetQuestionList.Add(New SettingSheetQuestionViewModel With {
                   .Id = settingSheetQuestion.Id,
                   .メンタ一 = settingSheetQuestion.メンタ一,
                   .質問内容 = settingSheetQuestion.質問内容,
                   .No = settingSheetQuestion.No,
                   .CorpSEQ = settingSheetQuestion.CorpSEQ,
                   .DateFrom = DateTime.Now.ToString("yyyy/MM"),
                   .DateTo = DateTime.Now.ToString("yyyy/MM")
                })
            Next
        End If

        Return settingSheetQuestionList
    End Function

    ''' <summary>
    ''' Create or update question
    ''' </summary>
    ''' <param name="model"></param>
    ''' <returns></returns>
    Public Async Function UpdateOrCreateSettingSheetQuestionAsync(model As List(Of SettingSheetQuestionViewModel), corpSEQ As Integer) As Task(Of Boolean)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Try
                Await settingSheetQuestionSQL.ResetSettingSheetQuestion(corpSEQ)
                For Each item As SettingSheetQuestionViewModel In model
                    If item.質問内容 IsNot Nothing Then
                        Dim question = Await settingSheetQuestionSQL.FindSettingSheetQuestion(item.Id, corpSEQ)
                        Dim listQuestion = Await settingSheetQuestionSQL.ListSettingSheetQuestion(corpSEQ)

                        If listQuestion.Count() > 0 Then

                        End If
                        If question Is Nothing Then
                            Await settingSheetQuestionSQL.CreateSettingSheetQuestionAsync(item, corpSEQ)
                        Else
                            Await settingSheetQuestionSQL.UpdateSettingSheetQuestionAsync(item, corpSEQ)
                        End If
                    End If

                Next
                transaction.Complete()
            Catch ex As System.Exception
                Throw New System.Exception(ex.ToString())
            End Try

        End Using

        Return True
    End Function

    ''' <summary>
    ''' Delete setting sheet question
    ''' </summary>
    ''' <param name="id"></param>
    ''' <returns></returns>
    Public Async Function DeleteSettingSheetQuestionAsync(id As Integer, corpSEQ As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await settingSheetQuestionSQL.DeleteSettingSheetQuestionAsync(id, corpSEQ)
            'update & sort order no
            Await settingSheetQuestionSQL.UpdateOrderNoQuestionAsync(corpSEQ)
            transaction.Complete()
        End Using
    End Function
    '[create] 社員
    Public Async Function CreateUpdateAssessmentEmployeesAllAsync(viewmodel As SheetEvaluationManagementViewModel) As Task
        Await employeeSQL.CreateUpdateAssessmentEmployeesAllAsync(viewmodel)
    End Function

    Public Async Function ListEmployeesPermissionAsync(corpSEQ As Integer, Optional viewModels As EmployeeViewModel = Nothing) As Task(Of EmployeeViewModel)
        Dim employees = Await employeeSQL.ListEmployeesAsync(corpSEQ, viewModel:=viewModels)

        Dim employeeList = New List(Of EmployeeListViewModel)
        For Each employee In employees
            Dim 年齢 = -1
            Dim 生年月日 = ""
            If employee.生年月日.Year <> 9999 Then
                年齢 = GetAge(employee.生年月日)
                生年月日 = employee.生年月日
            End If
            Dim 勤務年数 As String = ""
            Dim 入社年月日 = ""
            If employee.入社年月日.Year <> 9999 Then
                入社年月日 = employee.入社年月日
            End If

            employeeList.Add(New EmployeeListViewModel With {
                .UserSEQ = employee.UserSEQ,
                .社員番号 = employee.社員番号,
                .氏名 = FormatUtil.UserName(employee),
                .役職 = employee.役職,
                .所属部署 = employee.部署,
                .性別 = GetSex(employee.性別),
                .生年月日 = 生年月日,
                .年齢 = 年齢,
                .入社年月日 = 入社年月日,
                .勤務年数 = 勤務年数,
                .メール受信区分 = employee.メール受信区分,
                .キャリアパス名 = employee.キャリアパス名,
                .ユーザ登録 = employee.ユーザ登録,
                .管理画面 = employee.管理画面,
                .キャリアパス閲覧 = employee.キャリアパス閲覧,
                .目標 = employee.目標,
                .コンピテンシー = employee.コンピテンシー,
                .OneOnOne = employee.OneOnOne,
                .評価結果 = employee.評価結果,
                .ステージ = employee.ステージ,
                .進捗管理 = employee.進捗管理,
                .コアバリューシート = employee.コアバリューシート
            })
        Next
        Dim sort As String = ""
        If viewModels.SortFields.Count > 0 Then
            sort = String.Join(", ", viewModels.SortFields)
        End If

        Dim viewModel = New EmployeeViewModel With {
                .社員一覧 = employeeList,
                .Sort = sort
        }

        If Not String.IsNullOrEmpty(viewModels.FilterAllColumn) Then
            viewModel.社員一覧 = viewModel.社員一覧.Where(Function(m) m.社員番号.Trim().Contains(viewModels.FilterAllColumn.Trim()) _
                                                     OrElse (m.氏名 IsNot Nothing AndAlso m.氏名.Trim().Contains(viewModels.FilterAllColumn.Trim())) _
                                                     OrElse (m.役職 IsNot Nothing AndAlso m.役職.Trim().Contains(viewModels.FilterAllColumn.Trim())) _
                                                     OrElse (m.所属部署 IsNot Nothing AndAlso m.所属部署.Trim().Contains(viewModels.FilterAllColumn.Trim()))).ToList()

            viewModel.FilterAllColumn = viewModels.FilterAllColumn
        End If

        Return viewModel
    End Function
End Class