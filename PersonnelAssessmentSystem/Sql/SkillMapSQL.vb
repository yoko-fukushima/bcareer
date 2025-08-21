Imports System.Data.Entity
Imports System.Reflection
Imports System.Security.Cryptography.Xml
Imports System.Threading.Tasks
Imports System.Transactions
Imports System.Web.UI.WebControls.Expressions
Imports Antlr.Runtime.Misc
Imports iTextSharp.text.pdf.AcroFields
Imports log4net
Imports Microsoft.Ajax.Utilities
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.Owin
Imports Org.BouncyCastle.Utilities
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.SkillMapService

Public Class SkillMapSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("SkillMapSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpSQL As CorpSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private Const ステージ名称 = "ステージ名称"
    Private Const スキル向上ステップ = "スキル向上ステップ"
    Private Const 平均点 = "平均点"
    Private Const 合計人数 = "合計人数"
    Private Const 状態_役割 = "状態役割"

#Region "evaluate"
    Public Class SkillMapEvaluateAgg
        Private _self As Integer
        Private _type As Integer
        Public Property Evaluation As New SkillMapEvaluate
        Public Property IsChecked As Boolean
        Public Property EvaluatorInfo As New ApplicationUser
        Public Property EvaluatedInfo As New ApplicationUser
        Public Property EvaluationDetails As New List(Of SkillMapEvaluateDetail)
        Public ReadOnly Property AverageScore As Single
            Get
                Return If(EvaluationDetails.Count = 0 OrElse Evaluation.Status = EvaluateStatus.Init, 0, EvaluationDetails.Average(Function(x) x.Score))
            End Get
        End Property

        Public ReadOnly Property BackgroundColor As String
            Get
                Select Case True
                    Case _type = ActionType.Confirm
                        Return "red-bg"
                    Case _type = ActionType.Evaluate
                        Select Case Evaluation.Status
                            Case EvaluateStatus.Approve, EvaluateStatus.Submit
                                Return "red-bg"
                            Case EvaluateStatus.TempSave,
                                 EvaluateStatus.Init
                                Return "white-bg"
                        End Select
                    Case _type = ActionType.SubmitEvaluator, _type = ActionType.SubmitEvaluated
                        Select Case Evaluation.Status
                            Case EvaluateStatus.Approve
                                Return "red-bg"
                            Case EvaluateStatus.Submit
                                Return "white-bg"
                            Case EvaluateStatus.TempSave, EvaluateStatus.Init
                                Return If(IsNothing(Evaluation.RejectDate), "white-bg", "gray-bg")
                        End Select
                End Select

                Return String.Empty
            End Get
        End Property
        Public ReadOnly Property TextColor As String
            Get
                Select Case True
                    Case _type = ActionType.Confirm
                        Return "white-text"
                    Case _type = ActionType.Evaluate
                        Select Case Evaluation.Status
                            Case EvaluateStatus.Approve, EvaluateStatus.Submit
                                Return "white-text"
                            Case EvaluateStatus.TempSave
                                Return "black-text"
                            Case EvaluateStatus.Init
                                Return "white-text"
                        End Select
                    Case _type = ActionType.SubmitEvaluator, _type = ActionType.SubmitEvaluated
                        Select Case Evaluation.Status
                            Case EvaluateStatus.Approve, EvaluateStatus.Init
                                Return "white-text"
                            Case EvaluateStatus.Submit, EvaluateStatus.TempSave
                                Return "black-text"
                        End Select
                End Select

                Return String.Empty
            End Get
        End Property

        Public Sub SetColor(self As Integer, type As Integer)
            _self = self
            _type = type
        End Sub
    End Class
#End Region

#Region "Setting"
    Public Class SkillMapBasicSettingAgg
        Public Property Stage As SkillMapBasicSetting
        Public Property Details As New List(Of SkillMapBasicSettingDetailAgg)
        Public Property StageRatio As New Dictionary(Of Integer, Single)

        Friend Sub OrderStage()
            Details = Details.OrderBy(Function(x) x.Detail.Order).ToList()
            Details.ForEach(Sub(x)
                                x.Expansions = x.Expansions.OrderBy(Function(y) y.Order).ToList()
                            End Sub)


        End Sub
    End Class

    Public Class SkillMapBasicSettingDetailAgg
        Public Property Detail As New SkillMapBasicSettingDetail
        Public Property Expansions As New List(Of SkillMapBasicSettingExpansion)
        Public Property IsCurrentStage As Boolean
    End Class

    Public Class SkillMapEvaluationCriteriaAgg
        Public Property SkillMapEvaluationCriteria As SkillMapEvaluationCriteria
        Public Property Details As New List(Of SkillMapEvaluationCriteriaDetail)
    End Class

    Public Class SkillMapMajorCategoryAgg
        Public Property Major As SkillMapMajorCategory
        Public Property Middles As New List(Of SkillMapMiddleCategoryAgg)
    End Class

    Public Class SkillMapMiddleCategoryAgg
        Public Property Middle As SkillMapMiddleCategory
        Public Property Smalls As New List(Of SkillMapSmallCategoryAgg)
    End Class

    Public Class SkillMapSmallCategoryAgg
        Public Property Small As SkillMapSmallCategory
        Public Property Skills As New List(Of SkillMapSkill)
    End Class
#End Region

#Region "Assessee"
    Public Class SkillMapSettingTheAssesseeAgg
        Public Property Assessee As SkillMapSettingTheAssessee
        Public Property User As ApplicationUser
    End Class

    Public Class SkillMapDropdown
        Public Property Skillmap As SkillMapPreferences
        Public Property Evaluations As New List(Of SkillMapEvaluate)
    End Class
#End Region

    Public Sub New(db As ApplicationDbContext)
        Me.db = db
        userSQL = New UserSQL(db)
        corpSQL = New CorpSQL(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    Public Class SkillMapData
        Property Major As SkillMapMajorCategory
        Property Middle As SkillMapMiddleCategory
        Property Small As SkillMapSmallCategory
        Property Skill As SkillMapSkill
    End Class

    Public Class MajorModel
        Public Property Major As New SkillMapMajorCategory
        Public Property ListMiddle As New List(Of MiddleModel)
    End Class

    Public Class MiddleModel
        Public Property Middle As New SkillMapMiddleCategory
        Public Property ListSmall As New List(Of SmallModel)
    End Class

    Public Class SmallModel
        Public Property Small As New SkillMapSmallCategory
        Public Property ListSkill As New List(Of SkillMapSkill)
    End Class

    Public Class EvaluateDetailModel
        Public Property RefenrenceId As Integer
        Public Property CareerPathId As Integer
        Public Property EvaluatedId As Integer
        Public Property SkillMapEvaluateId As Integer
        Public Property SkillMapSkillId As Integer
        Public Property Score As Integer
        Public Property MajorName As String
    End Class

    Public Async Function DeleteAssesseesAsync(corpSEQ As Integer) As Task
        db.SkillMapSettingTheAssessees.RemoveRange(Await ListAssesseesAsync(corpSEQ))
        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' Create single Assessee
    ''' </summary>
    ''' <param name="corpSEQ"></param>
    ''' <param name="evaluatedId"></param>
    ''' <param name="evaluatorId"></param>
    ''' <returns></returns>
    Public Async Function CreateAssesseeAsync(corpSEQ As Integer, evaluatedId As Integer, evaluatorId As Integer) As Task
        Try
            db.SkillMapSettingTheAssessees.Add(New SkillMapSettingTheAssessee With {
                        .CorpId = corpSEQ,
                        .EvaluatedId = evaluatedId,
                        .EvaluatorId = evaluatorId,
                        .更新日時 = ModelUpdateUtil.GetNowTime(),
                        .更新者Id = ModelUpdateUtil.GetUserID()
                    })
            Await db.SaveChangesAsync()
        Catch ex As System.Exception
            Throw ex
        End Try

    End Function

    Friend Async Function ListAssesseesAsync(corpSEQ As Integer) As Task(Of List(Of SkillMapSettingTheAssessee))
        Return Await (From a In db.SkillMapSettingTheAssessees Where a.CorpId = corpSEQ
                      Order By a.EvaluatorId
                                                                   ).ToListAsync()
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

    Public Async Function ListEvaluationCriteriaDetailsAsync(evaluationCriteriaId As Integer) As Task(Of List(Of SkillMapEvaluationCriteriaDetail))
        Return Await db.SkillMapEvaluationCriteriaDetails.Where(Function(f) f.EvaluationCriteriaId = evaluationCriteriaId) _
                                                        .OrderBy(Function(f) f.Order) _
                                                        .ToListAsync()
    End Function

    Public Async Function FindEvaluationCriteria(id As Integer) As Task(Of SkillMapEvaluationCriteria)
        Return Await db.SkillMapEvaluationCriterias.FirstOrDefaultAsync(Function(x) x.Id = id)
    End Function

    Public Async Function ListEvaluationCriteriaAsync(corpSEQ As Integer) As Task(Of List(Of SkillMapEvaluationCriteria))
        Return Await db.SkillMapEvaluationCriterias.Where(Function(x) x.CorpId = corpSEQ).ToListAsync()
    End Function

    Public Async Function CreateEvaluationCriteriaAsync(corpSEQ As Integer, v As EvaluationCriteriaViewModel) As Task(Of SkillMapEvaluationCriteria)
        Dim ent = db.SkillMapEvaluationCriterias.Add(New SkillMapEvaluationCriteria With {
            .CorpId = corpSEQ,
            .Name = v.CriteriaName,
            .更新日時 = ModelUpdateUtil.GetNowTime(),
            .更新者Id = ModelUpdateUtil.GetUserID()
        })

        Await db.SaveChangesAsync()
        Return ent
    End Function

    Public Async Function CreateEvaluationCriteriaDetailAsync(v As EvaluationCriteriaViewModel, id As Integer) As Task
        If Not v.EvaluationCriterias.Any() Then Return

        Dim entities As New List(Of SkillMapEvaluationCriteriaDetail)
        For Each item As EvaluationCriteriaDetailViewModel In v.EvaluationCriterias.Where(Function(x) Not x.IsDeleted)
            entities.Add(New SkillMapEvaluationCriteriaDetail With {
                .Content = item.Content,
                .EvaluationCriteriaId = id,
                .Level = item.Level,
                .Order = If(item.Order = 0, 999, item.Order),
                .Score = item.Score,
                .更新日時 = ModelUpdateUtil.GetNowTime(),
                .更新者Id = ModelUpdateUtil.GetUserID()
            })
        Next

        entities = entities.OrderBy(Function(x) x.Order).ThenBy(Function(x) x.Id).ToList()
        entities.ForEach(Sub(x) x.Order = entities.IndexOf(x) + 1)

        db.SkillMapEvaluationCriteriaDetails.AddRange(entities)
        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateEvaluationCriteriaAsync(v As EvaluationCriteriaViewModel) As Task
        Dim entity = Await FindEvaluationCriteria(v.CriteriaId)
        If entity Is Nothing Then Return

        entity.Name = v.CriteriaName
        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateEvaluationCriteriaDetailAsync(v As EvaluationCriteriaViewModel) As Task
        'delete
        Await DeleteEvaluationCriteriaDetailAsync(v.CriteriaId)

        'insert
        Await CreateEvaluationCriteriaDetailAsync(v, v.CriteriaId)
    End Function

    Public Async Function DeleteEvaluationCriteriaAsync(id As Integer) As Task
        Dim entity = Await FindEvaluationCriteria(id)
        If entity Is Nothing Then Return

        db.SkillMapEvaluationCriterias.Remove(entity)
        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteEvaluationCriteriaDetailAsync(id As Integer) As Task
        Dim details = Await ListEvaluationCriteriaDetailsAsync(id)
        db.SkillMapEvaluationCriteriaDetails.RemoveRange(details)
        Await db.SaveChangesAsync()
    End Function

    Public Async Function GetSkillMapBasicSettingAsync(corpSEQ As Integer, id As Integer) As Task(Of SkillMapBasicSetting)
        Return Await db.SkillMapBasicSettings.Where(Function(x) x.CorpId = corpSEQ AndAlso x.Id = id AndAlso x.削除フラグ = 0).FirstOrDefaultAsync()
    End Function

    Public Async Function GetSkillMapBasicSettingExpansionAsync(expansionTitle As String) As Task(Of List(Of SkillMapBasicSettingExpansion))
        Return Await db.SkillMapBasicSettingExpansions.Where(Function(x) x.ExpansionTitle = expansionTitle).ToListAsync()
    End Function

    Public Async Function GetSkillMapBasicSettingDetailsAsync(detailId As Integer) As Task(Of SkillMapBasicSettingDetail)
        Return Await db.SkillMapBasicSettingDetails.Where(Function(x) x.Id = detailId).FirstOrDefaultAsync()
    End Function

    Public Async Function ListSkillMapBasicSettingAsync(corpSEQ As Integer) As Task(Of List(Of SkillMapBasicSetting))
        Return Await db.SkillMapBasicSettings.Where(Function(x) x.CorpId = corpSEQ AndAlso x.削除フラグ = 0).ToListAsync()
    End Function

    Public Async Function ListSkillMapBasicSettingDetailAsync(skillMapBasicSettingId As Integer) As Task(Of List(Of SkillMapBasicSettingDetail))
        Dim entities = Await db.SkillMapBasicSettingDetails.Where(Function(x) x.SkillMapBasicSettingId = skillMapBasicSettingId).OrderBy(Function(x) x.Order).ThenBy(Function(x) x.Id).ToListAsync()
        Return entities
    End Function

    Friend Async Function ListSkillMapBasicSettingDetailAsync(corpSEQ As Integer, skillMapBasicSettingId As Integer) As Task(Of List(Of SkillMapBasicSettingDetail))
        Return Await (From settingDetail In db.SkillMapBasicSettingDetails
                      Join basicSetting In db.SkillMapBasicSettings
                        On settingDetail.SkillMapBasicSettingId Equals basicSetting.Id
                      Where basicSetting.CorpId = corpSEQ AndAlso basicSetting.Id = skillMapBasicSettingId
                      Order By settingDetail.Order
                      Select New SkillMapBasicSettingDetail With {
                        .Id = settingDetail.Id,
                        .SkillMapBasicSettingId = settingDetail.SkillMapBasicSettingId,
                        .Order = settingDetail.Order,
                        .更新日時 = settingDetail.更新日時,
                        .更新者Id = settingDetail.更新者Id
                     }).ToListAsync()
    End Function

    Private Function GetPropertyValueIfMatch(obj As Object, fieldName As String) As String
        Dim objType As Type = obj.GetType()

        For Each prop As PropertyInfo In objType.GetProperties()
            If prop.Name = fieldName Then
                Return prop.GetValue(obj)?.ToString()
            End If
        Next

        Return Nothing
    End Function

    Public Async Function UpdateBasicSettingAsync(inputModel As StageDetailSettingViewModel) As Task
        Dim listExpansion = New List(Of SkillMapBasicSettingExpansion)
    End Function

    Public Async Function ListSkillMapBasicSettingExpansionAsync(skillMapBasicSettingId As Integer) As Task(Of List(Of SkillMapBasicSettingExpansion))
        Dim listSkillMapBasicSettingDetail = Await db.SkillMapBasicSettingDetails.Where(Function(x) x.SkillMapBasicSettingId = skillMapBasicSettingId).ToListAsync()
        Dim listSkillMapBasicSettingExpansion = New List(Of SkillMapBasicSettingExpansion)

        If listSkillMapBasicSettingDetail.Count > 0 Then
            Dim detailIds = listSkillMapBasicSettingDetail.Select(Function(x) x.Id).ToList()
            listSkillMapBasicSettingExpansion = Await db.SkillMapBasicSettingExpansions.Where(Function(x) detailIds.Contains(x.SkillMapBasicSettingDetailId)).OrderBy(Function(x) x.Order).ToListAsync()
        End If

        Return listSkillMapBasicSettingExpansion
    End Function

    Public Async Function CreateBasicSettingOverviewAsync(corpSEQ As Integer, model As SettingSkillMapBasicOverviewViewModel) As Task(Of SkillMapBasicSetting)
        Dim entity = db.SkillMapBasicSettings.Add(New SkillMapBasicSetting With {
            .CorpId = corpSEQ,
            .Name = model.Name,
            .更新日時 = ModelUpdateUtil.GetNowTime(),
            .更新者Id = ModelUpdateUtil.GetUserID()
        })

        Await db.SaveChangesAsync()
        Return entity
    End Function

    Public Async Function UpdateBasicSettingOverviewAsync(model As SettingSkillMapBasicOverviewViewModel, entity As SkillMapBasicSetting) As Task
        If entity Is Nothing Then Return

        entity.Name = model.Name
        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateBasicSettingOverviewExpansionAsync(expansionItem As SkillMapBasicSettingExpansion, entity As 並べ替え) As Task
        expansionItem.Order = entity.Order
        expansionItem.Display = entity.Display
        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateBasicSettingOverviewDetailAsync(stageItem As SkillMapBasicSettingDetail, entity As SkillMapBasicSettingDetailResult) As Task
        stageItem.Order = entity.DetailOrder
        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteBasicSettingOverviewAsync(entity As SkillMapBasicSetting) As Task
        If entity Is Nothing Then Return
        Dim details = db.SkillMapBasicSettingDetails.Where(Function(x) x.SkillMapBasicSettingId = entity.Id).ToList()
        Dim expansions = db.SkillMapBasicSettingExpansions.ToList().Where(Function(x) details.Any(Function(y) x.SkillMapBasicSettingDetailId = y.Id)).ToList()

        db.SkillMapBasicSettingExpansions.RemoveRange(expansions)
        db.SkillMapBasicSettingDetails.RemoveRange(details)
        db.SkillMapBasicSettings.Remove(entity)

        Await db.SaveChangesAsync()
    End Function

    Public Async Function ListMajorAsync(reference As List(Of Integer)) As Task(Of List(Of MajorModel))
        Dim query = From a In db.SkillMapMajorCategorys
                    Group Join b In db.SkillMapMiddleCategorys On a.Id Equals b.SkillMapMajorCategoryId Into bGroup = Group
                    From b In bGroup.DefaultIfEmpty()
                    Group Join c In db.SkillMapSmallCategorys On b.Id Equals c.SkillMapMiddleCategoryId Into cGroup = Group
                    From c In cGroup.DefaultIfEmpty()
                    Group Join d In db.SkillMapSkills On c.Id Equals d.SkillMapSmallCategoryId Into dGroup = Group
                    From d In dGroup.DefaultIfEmpty()
                    Where reference.Contains(a.SkillMapPreferencesId)
                    Select New SkillMapData With {
                        .Major = a,
                        .Middle = b,
                        .Small = c,
                        .Skill = d
                    }
        Dim skillData = Await query.ToListAsync()
        Dim majorList As New List(Of MajorModel)

        For Each item In skillData
            Dim majorModel = majorList.Find(Function(m) m.Major.Id = item.Major.Id)
            If majorModel Is Nothing Then
                majorModel = New MajorModel() With {.Major = item.Major}
                majorList.Add(majorModel)
            End If

            Dim middleModel = majorModel.ListMiddle.Find(Function(m) m.Middle.Id = item.Middle.Id)
            If middleModel Is Nothing Then
                middleModel = New MiddleModel() With {.Middle = item.Middle}
                majorModel.ListMiddle.Add(middleModel)
            End If

            Dim smallModel = middleModel.ListSmall.Find(Function(s) s.Small.Id = item.Small.Id)
            If smallModel Is Nothing Then
                smallModel = New SmallModel() With {.Small = item.Small}
                middleModel.ListSmall.Add(smallModel)
            End If

            Dim skill = smallModel.ListSkill.Find(Function(s) s.Id = item.Skill.Id)
            If skill Is Nothing Then
                skill = item.Skill
                If skill IsNot Nothing Then
                    smallModel.ListSkill.Add(skill)
                End If
            End If
        Next

        Return majorList
    End Function

    Friend Async Function ListAssesseesEvaluatorAsync(corpSEQ As Integer, evaluatorId As Integer, careerPathId As Integer) As Task(Of List(Of SkillMapSettingTheAssesseeAgg))
        Return Await (From Assessees In db.SkillMapSettingTheAssessees
                      Join user In db.Users On Assessees.EvaluatedId Equals user.Id
                      Join setting In db.年度評価個人設定 On New With {.condition1 = setting.評価対象者SEQ, .condition2 = setting.キャリアパスId} Equals New With {.condition1 = Assessees.EvaluatedId, .condition2 = careerPathId}
                      Where Assessees.CorpId = corpSEQ AndAlso Assessees.EvaluatorId = evaluatorId
                      Order By Assessees.EvaluatorId
                      Select New SkillMapSettingTheAssesseeAgg With {
                            .Assessee = Assessees,
                            .User = user
                      }).ToListAsync()
    End Function

    Friend Async Function ListAssesseesEvaluatedAsync(corpId As Integer, evaluatedId As Integer) As Task(Of List(Of SkillMapSettingTheAssesseeAgg))
        Return Await (From Assessees In db.SkillMapSettingTheAssessees
                      Join user In db.Users On Assessees.EvaluatedId Equals user.Id
                      Where Assessees.CorpId = corpId AndAlso Assessees.EvaluatedId = evaluatedId
                      Order By Assessees.EvaluatedId
                      Select New SkillMapSettingTheAssesseeAgg With {
                            .Assessee = Assessees,
                            .User = user
                      }).ToListAsync()
    End Function

    Friend Async Function FindSettingSkillMap(id As Integer) As Task(Of SkillMapPreferences)
        Dim entity = Await db.SkillMapPreferences.FirstOrDefaultAsync(Function(f) f.Id = id)
        Return If(entity, New SkillMapPreferences())
    End Function

    Public Async Function FindSkillMapEvaluationInfo(corpId As Integer, careerpathId As Integer, skillMapId As Integer) As Task(Of SkillMapEvaluateInfo)
        Dim records = Await (From skillMap In db.SkillMapPreferences
                             Group Join e In db.SkillMapEvaluates On skillMap.Id Equals e.SkillMapId Into g = Group
                             From evaluation In g.DefaultIfEmpty
                             Group Join d In db.SkillMapEvaluateDetails On d.SkillMapEvaluateId Equals evaluation.Id Into g2 = Group
                             From evaluationDetail In g2.DefaultIfEmpty
                             Join evaluator In db.Users On evaluator.Id Equals evaluation.EvaluatorId
                             Join evaluated In db.Users On evaluated.Id Equals evaluation.EvaluatedId
                             Where evaluation.CorpId = corpId AndAlso evaluation.CareerPathId = careerpathId AndAlso skillMap.Id = skillMapId
                             Select New With {
                                skillMap,
                                evaluation,
                                evaluationDetail,
                                evaluator,
                                evaluated
                            }).ToListAsync()

        Dim result = New SkillMapEvaluateInfo
        If records.Count = 0 Then Return result

        result.SkillMap = records(0).skillMap
        For Each record In records
            Dim evaluation = result.EvaluationList.Find(Function(x) x.Evaluation.SkillMapId = record.skillMap.Id _
                                                            AndAlso x.Evaluation.EvaluatedId = record.evaluation.EvaluatedId _
                                                            AndAlso x.Evaluation.EvaluatorId = record.evaluation.EvaluatorId)
            If evaluation Is Nothing Then
                evaluation = New SkillMapEvaluateAgg With {.Evaluation = record.evaluation, .EvaluatedInfo = record.evaluated, .EvaluatorInfo = record.evaluator}
                result.EvaluationList.Add(evaluation)
            End If

            If record.evaluationDetail IsNot Nothing Then
                evaluation.EvaluationDetails.Add(record.evaluationDetail)
            End If

        Next

        Return result
    End Function

    Friend Async Function FindSkillMapSettingInfoAsync(skillMapId As Integer) As Task(Of SkillMapSettingInfo)
        Dim query = From skillMap In db.SkillMapPreferences
                    Join criteria In db.SkillMapEvaluationCriterias On criteria.Id Equals skillMap.SkillMapEvaluationCriteriaId
                    Group Join cd In db.SkillMapEvaluationCriteriaDetails On criteria.Id Equals cd.EvaluationCriteriaId Into cd = Group
                    From criteriaDetail In cd.DefaultIfEmpty()
                    Join stages In db.SkillMapBasicSettings On skillMap.SkillMapBasicSettingId Equals stages.Id
                    Group Join sd In db.SkillMapBasicSettingDetails On stages.Id Equals sd.SkillMapBasicSettingId Into sd = Group
                    From stageDetail In sd.DefaultIfEmpty()
                    Group Join e In db.SkillMapBasicSettingExpansions On New With {stageDetail.Id, .Display = True} Equals New With {.Id = e.SkillMapBasicSettingDetailId, e.Display} Into e = Group
                    From expansion In e.DefaultIfEmpty()
                    Join major In db.SkillMapMajorCategorys On major.SkillMapPreferencesId Equals skillMap.Id
                    Join middle In db.SkillMapMiddleCategorys On middle.SkillMapMajorCategoryId Equals major.Id
                    Join small In db.SkillMapSmallCategorys On small.SkillMapMiddleCategoryId Equals middle.Id
                    Join skill In db.SkillMapSkills On skill.SkillMapSmallCategoryId Equals small.Id
                    Where skillMap.Id = skillMapId
                    Select New With {
                                    skillMap,
                                    criteria,
                                    criteriaDetail,
                                    stages,
                                    stageDetail,
                                    expansion,
                                    major,
                                    middle,
                                    small,
                                    skill
                                }

        Dim records = Await query.ToListAsync()

        Dim result = New SkillMapSettingInfo
        If records.Count = 0 Then Return result

        result.SkillMap = records(0).skillMap
        result.Criteria = New SkillMapEvaluationCriteriaAgg With {.SkillMapEvaluationCriteria = records(0).criteria}
        result.Stage = New SkillMapBasicSettingAgg With {.Stage = records(0).stages}

        For Each record In records
            Dim criteriaDetail = result.Criteria.Details.Find(Function(x) x.Id = record.criteriaDetail?.Id)
            If criteriaDetail Is Nothing AndAlso record.criteriaDetail IsNot Nothing Then
                result.Criteria.Details.Add(record.criteriaDetail)
            End If

            Dim stageDetail = result.Stage.Details.Find(Function(x) x.Detail.Id = record.stageDetail?.Id)
            If stageDetail Is Nothing AndAlso record.stageDetail IsNot Nothing Then
                stageDetail = New SkillMapBasicSettingDetailAgg With {.Detail = record.stageDetail}
                result.Stage.Details.Add(stageDetail)
            End If

            If stageDetail IsNot Nothing AndAlso record.expansion IsNot Nothing Then
                Dim expansion = stageDetail.Expansions.Where(Function(x) x.Id = record.expansion?.Id).FirstOrDefault()
                If expansion Is Nothing Then
                    stageDetail.Expansions.Add(record.expansion)
                End If
            End If

            Dim major = result.Majors.Find(Function(x) x.Major.Id = record.major.Id)
            If major Is Nothing Then
                major = New SkillMapMajorCategoryAgg With {.Major = record.major}
                result.Majors.Add(major)
            End If

            Dim middle = major.Middles.Find(Function(x) x.Middle.Id = record.middle.Id)
            If middle Is Nothing Then
                middle = New SkillMapMiddleCategoryAgg With {.Middle = record.middle}
                major.Middles.Add(middle)
            End If

            Dim small = middle.Smalls.Find(Function(x) x.Small.Id = record.small.Id)
            If small Is Nothing Then
                small = New SkillMapSmallCategoryAgg With {.Small = record.small}
                middle.Smalls.Add(small)
            End If

            Dim skill = small.Skills.Find(Function(x) x.Id = record.skill.Id)
            If skill Is Nothing Then
                small.Skills.Add(record.skill)
            End If
        Next

        result.Stage.OrderStage()

        Return result
    End Function

    Public Async Function ListEvaluateAsync(corpId As Integer, userSEQ As Integer, skillMapId As Integer, careerPathId As Integer) As Task(Of List(Of SkillMapEvaluate))
        Return Await (From setting In db.年度評価個人設定
                      Join assess In db.SkillMapSettingTheAssessees On setting.評価対象者SEQ Equals assess.EvaluatedId
                      Group Join e In db.SkillMapEvaluates On assess.EvaluatorId Equals e.EvaluatorId Into e = Group
                      From evaluate In e.DefaultIfEmpty()
                      Where evaluate Is Nothing OrElse
                      (evaluate.CareerPathId = careerPathId AndAlso
                      evaluate.CorpId = corpId AndAlso
                      evaluate.EvaluatedId = userSEQ AndAlso
                      evaluate.SkillMapId = skillMapId)
                      Select evaluate).ToListAsync()
    End Function

    Public Async Function ListSkillMapAsync(corpId As Integer) As Task(Of List(Of SkillMapDropdown))
        Dim records = Await (From skillmap In db.SkillMapPreferences
                             Group Join evaluation In db.SkillMapEvaluates On skillmap.Id Equals evaluation.SkillMapId Into gj = Group
                             From x In gj.DefaultIfEmpty
                             Where skillmap.CorpId = corpId
                             Select New With {
                                   .Skillmap = skillmap,
                                   .Evaluation = x
                              }
        ).ToListAsync()

        Dim result = New List(Of SkillMapDropdown)
        If records.Count = 0 Then Return result

        For Each record In records
            Dim skillMap = result.Find(Function(x) x.Skillmap.Id = record.Skillmap.Id)
            If skillMap Is Nothing Then
                skillMap = New SkillMapDropdown With {.Skillmap = record.Skillmap}
                result.Add(skillMap)
            End If

            Dim evaluation = skillMap.Evaluations.Find(Function(x) x.Id = record.Evaluation.Id)
            If evaluation Is Nothing AndAlso record.Evaluation IsNot Nothing Then
                skillMap.Evaluations.Add(record.Evaluation)
            End If


        Next

        Return result
    End Function

    Public Async Function CreateEvaluateAsync(corpId As Integer, careerPathId As Integer, skillMapId As Integer, evaluatorSEQ As String, evaluatedSEQ As String) As Task(Of SkillMapEvaluateAgg)
        Dim result As New SkillMapEvaluateAgg

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Try
                Dim evaluate = db.SkillMapEvaluates.Add(New SkillMapEvaluate With {
                    .CareerPathId = careerPathId,
                    .CorpId = corpId,
                    .EvaluatedId = evaluatedSEQ,
                    .EvaluatorId = evaluatorSEQ,
                    .SkillMapId = skillMapId,
                    .Status = EvaluateStatus.Init,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })

                Await db.SaveChangesAsync
                result.Evaluation = evaluate
                result.EvaluatedInfo = Await userSQL.GetUserDbAsync(evaluatedSEQ)
                result.EvaluatorInfo = Await userSQL.GetUserDbAsync(evaluatorSEQ)

                Dim skillList = Await ListSkillAsync(corpId, skillMapId)
                Dim minScore = Await FindMinScoreSetting(corpId, skillMapId)

                For Each skill As SkillMapSkill In skillList
                    Dim detail = db.SkillMapEvaluateDetails.Add(New SkillMapEvaluateDetail With {
                        .Score = minScore,
                        .SkillMapEvaluateId = evaluate.Id,
                        .SkillMapSkillId = skill.Id,
                        .更新日時 = ModelUpdateUtil.GetNowTime,
                        .更新者Id = ModelUpdateUtil.GetUserID
                    })
                    Await db.SaveChangesAsync

                    result.EvaluationDetails.Add(detail)
                Next

                transaction.Complete()
            Catch ex As SystemException
                transaction.Dispose()
            End Try
        End Using

        Return result
    End Function

    Public Async Function FindMinScoreSetting(corpId As Integer, skillMapId As Integer) As Task(Of Integer)
        Dim listScore = Await (From skillmap In db.SkillMapPreferences
                               Join criteria In db.SkillMapEvaluationCriterias On criteria.Id Equals skillmap.SkillMapEvaluationCriteriaId
                               Group Join cd In db.SkillMapEvaluationCriteriaDetails On cd.EvaluationCriteriaId Equals criteria.Id Into cd = Group
                               From criteriaDetail In cd.DefaultIfEmpty()
                               Where skillmap.Id = skillMapId AndAlso skillmap.CorpId = corpId
                               Select criteriaDetail.Score).ToListAsync()

        Return If(listScore.Count = 0, 0, listScore.Min(Function(x) x.GetValueOrDefault(0)))
    End Function

    Public Async Function ListSkillAsync(corpId As Integer, skillMapId As Integer) As Task(Of List(Of SkillMapSkill))
        Return Await (From skillmap In db.SkillMapPreferences
                      Join major In db.SkillMapMajorCategorys On major.SkillMapPreferencesId Equals skillmap.Id
                      Join middle In db.SkillMapMiddleCategorys On middle.SkillMapMajorCategoryId Equals major.Id
                      Join small In db.SkillMapSmallCategorys On small.SkillMapMiddleCategoryId Equals middle.Id
                      Join skill In db.SkillMapSkills On skill.SkillMapSmallCategoryId Equals small.Id
                      Where skillmap.CorpId = corpId AndAlso skillmap.Id = skillMapId
                      Order By major.Order, middle.Order, small.Order, skill.Order
                      Select skill).ToListAsync

    End Function

    Public Async Function AllExist(evaluatedIdList As List(Of Integer), evaluatorId As String) As Task(Of Boolean)
        Dim q = From a In db.SkillMapSettingTheAssessees
                Where a.EvaluatorId = evaluatorId AndAlso evaluatedIdList.Contains(a.EvaluatedId)

        Return (Await q.CountAsync()) = evaluatedIdList.Count
    End Function

    Public Async Function UpdateEvaluateAsync(evaluatedList As List(Of SkillMapEvaluateAgg), status As EvaluateStatus) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Try
                For Each evaluation In evaluatedList
                    Dim evaEntity = Await FindEvaluateAsync(evaluation.Evaluation.Id)
                    If evaEntity Is Nothing Then Continue For

                    evaEntity.Status = status
                    evaEntity.RejectDate = Nothing
                    evaEntity.更新日時 = ModelUpdateUtil.GetNowTime
                    evaEntity.更新者Id = ModelUpdateUtil.GetUserID

                    If status = EvaluateStatus.Remand Then
                        evaEntity.Status = EvaluateStatus.TempSave
                        evaEntity.RejectDate = ModelUpdateUtil.GetNowTime
                    End If
                    Await db.SaveChangesAsync()

                    If status = EvaluateStatus.Remand OrElse status = EvaluateStatus.Approve Then
                        Continue For
                    End If

                    For Each detail In evaluation.EvaluationDetails
                        Dim entity = Await FindEvaluationDetailAsync(detail.Id)
                        If entity Is Nothing Then Continue For

                        entity.Score = detail.Score
                        entity.更新日時 = ModelUpdateUtil.GetNowTime
                        entity.更新者Id = ModelUpdateUtil.GetUserID

                        Await db.SaveChangesAsync()
                    Next
                Next

            Catch ex As SystemException
                transaction.Dispose()
            End Try
            transaction.Complete()
        End Using
    End Function

    Public Async Function FindEvaluateAsync(id As Integer) As Task(Of SkillMapEvaluate)
        Return Await (From e In db.SkillMapEvaluates
                      Where e.Id = id).FirstOrDefaultAsync
    End Function

    Public Async Function ListSkillMapEvaluateAsync(evaluateIdList As List(Of Integer)) As Task(Of List(Of SkillMapEvaluate))
        Return Await (From e In db.SkillMapEvaluates
                      Where evaluateIdList.Contains(e.Id)).ToListAsync
    End Function

    Public Async Function FindEvaluationDetailAsync(id As Integer) As Task(Of SkillMapEvaluateDetail)
        Return Await (From a In db.SkillMapEvaluateDetails
                      Where a.Id = id).FirstOrDefaultAsync
    End Function

    Public Async Function ListPermissionViewEvaluateAsync(corpSEQ As Integer) As Task(Of List(Of SkillMapSettingPermissionViewEvaluate))
        Return Await db.SkillMapSettingPermissionViewEvaluates.Where(Function(x) x.CorpId = corpSEQ).ToListAsync()
    End Function

    Public Async Function FindPermissionViewEvaluate(employeeId As Integer, corpSEQ As Integer) As Task(Of SkillMapSettingPermissionViewEvaluate)
        Return Await db.SkillMapSettingPermissionViewEvaluates.FirstOrDefaultAsync(Function(x) x.EmployeeId = employeeId AndAlso x.CorpId = corpSEQ)
    End Function

    Public Async Function UpdatePermissionViewEvaluateAsync(v As PermissionViewEvaluateViewModel, corpSEQ As Integer) As Task
        Using transaction = New TransactionScope(System.Transactions.TransactionScopeAsyncFlowOption.Enabled)
            Try
                For Each item In v.PermissionViewEvaluateListViewModel
                    Dim entity = Await FindPermissionViewEvaluate(item.EmployeeId, corpSEQ)

                    If entity Is Nothing Then
                        entity = db.SkillMapSettingPermissionViewEvaluates.Add(New SkillMapSettingPermissionViewEvaluate With {
                            .CorpId = corpSEQ,
                            .EmployeeId = item.EmployeeId,
                            .EvaluateByOther = item.EvaluateByOther,
                            .OverallAverageScore = item.OverallAverageScore,
                            .更新日時 = ModelUpdateUtil.GetNowTime,
                            .更新者Id = ModelUpdateUtil.GetUserID
                        })
                    Else

                        entity.EvaluateByOther = item.EvaluateByOther
                        entity.OverallAverageScore = item.OverallAverageScore
                        entity.更新日時 = ModelUpdateUtil.GetNowTime
                        entity.更新者Id = ModelUpdateUtil.GetUserID
                    End If

                    Await db.SaveChangesAsync()
                Next

                transaction.Complete()
            Catch ex As SystemException
                transaction.Dispose()
            End Try
        End Using
    End Function

    Public Async Function ListReferenceAsync(corpSEQ As Integer) As Task(Of List(Of SkillMapPreferences))
        Dim query = From a In db.SkillMapPreferences
                    Where a.CorpId = corpSEQ AndAlso a.削除フラグ = 0
                    Select a
        Return Await query.ToListAsync()
    End Function

    Friend Async Function GetMajorAsync(reference As Integer, Optional majorId As Integer = 0) As Task(Of List(Of SkillMapMajorCategory))
        If majorId = 0 Then
            Dim listMajor = Await (From m In db.SkillMapMajorCategorys
                                   Where m.SkillMapPreferencesId = reference
                                   Select m).ToListAsync()
            Return listMajor
        Else
            Dim listMajor = Await (From m In db.SkillMapMajorCategorys
                                   Where m.Id = majorId AndAlso m.SkillMapPreferencesId = reference
                                   Select m).ToListAsync()
            Return listMajor
        End If
    End Function

    Friend Async Function GetMiddleAsync(Optional middleId As Integer = 0) As Task(Of List(Of SkillMapMiddleCategory))
        If middleId = 0 Then
            Dim listMiddle = Await (From m In db.SkillMapMiddleCategorys
                                    Select m).ToListAsync()
            Return listMiddle
        Else
            Dim listMiddle = Await (From m In db.SkillMapMiddleCategorys
                                    Where m.Id = middleId
                                    Select m).ToListAsync()
            Return listMiddle
        End If
    End Function

    Public Async Function GetListMiddleAsync(majorId As Integer, middleId As Integer) As Task(Of List(Of SkillMapMiddleCategory))
        If middleId = 0 Then
            Dim listMiddle = Await (From m In db.SkillMapMiddleCategorys
                                    Where m.SkillMapMajorCategoryId = majorId
                                    Select m).ToListAsync()
            Return listMiddle
        Else
            Dim listMiddle = Await (From m In db.SkillMapMiddleCategorys
                                    Where m.Id = middleId AndAlso m.SkillMapMajorCategoryId = majorId
                                    Select m).ToListAsync()
            Return listMiddle
        End If
    End Function

    Friend Async Function GetSmallAsync(Optional smallId As Integer = 0) As Task(Of List(Of SkillMapSmallCategory))
        If smallId = 0 Then
            Dim listSmall = Await (From m In db.SkillMapSmallCategorys
                                   Select m).ToListAsync()
            Return listSmall
        Else
            Dim listSmall = Await (From m In db.SkillMapSmallCategorys
                                   Where m.Id = smallId
                                   Select m).ToListAsync()
            Return listSmall
        End If
    End Function

    Public Async Function UpdateListCategoryAsync(skillMapOrderList As SettingSkillMapDetailViewModel) As Task
        For Each majorModel In skillMapOrderList.ListMajor
            Dim majorEntity = Await db.SkillMapMajorCategorys.FindAsync(majorModel.Id)
            If majorEntity IsNot Nothing Then
                majorEntity.Order = majorModel.Order
            End If

            For Each middleModel In majorModel.ListMiddle
                Dim middleEntity = Await db.SkillMapMiddleCategorys.FindAsync(middleModel.Id)
                If middleEntity IsNot Nothing Then
                    middleEntity.Order = middleModel.Order
                End If

                For Each smallModel In middleModel.ListSmall
                    Dim smallEntity = Await db.SkillMapSmallCategorys.FindAsync(smallModel.Id)
                    If smallEntity IsNot Nothing Then
                        smallEntity.Order = smallModel.Order
                    End If

                    For Each skill In smallModel.ListSkill
                        Dim skillEntity = Await db.SkillMapSkills.FindAsync(skill.Id)
                        If skillEntity IsNot Nothing Then
                            skillEntity.Order = skill.Order
                        End If
                    Next
                Next
            Next
        Next

        Await db.SaveChangesAsync()
    End Function

    Friend Async Function GetListSmallAsync(middleId As Integer, smallId As Integer) As Task(Of List(Of SkillMapSmallCategory))
        If smallId = 0 Then
            Dim listSmall = Await (From m In db.SkillMapSmallCategorys
                                   Where m.SkillMapMiddleCategoryId = middleId
                                   Select m).ToListAsync()
            Return listSmall
        Else
            Dim listSmall = Await (From m In db.SkillMapSmallCategorys
                                   Where m.Id = smallId AndAlso m.SkillMapMiddleCategoryId = middleId
                                   Select m).ToListAsync()
            Return listSmall
        End If
    End Function

    Public Async Function GetSkillAsync(Optional skillId As Integer = 0) As Task(Of List(Of SkillMapSkill))
        If skillId = 0 Then
            Dim listSmall = Await (From m In db.SkillMapSkills
                                   Select m).ToListAsync()
            Return listSmall
        Else
            Dim listSmall = Await (From m In db.SkillMapSkills
                                   Where m.Id = skillId
                                   Select m).ToListAsync()
            Return listSmall
        End If
    End Function

    Public Async Function UpdateMajorAsync(majorModel As SkillMapMajorViewModel, entity As SkillMapMajorCategory) As Task
        If entity Is Nothing Then Return

        entity.Name = majorModel.Name
        entity.更新日時 = ModelUpdateUtil.GetNowTime()
        entity.更新者Id = ModelUpdateUtil.GetUserID()
        Await db.SaveChangesAsync()
    End Function

    Public Async Function CreateMajorAsync(majorViewModel As SkillMapMajorViewModel) As Task(Of SkillMapMajorCategory)
        Dim entity = db.SkillMapMajorCategorys.Add(New SkillMapMajorCategory With {
            .Name = majorViewModel.Name,
            .Order = 999,
            .SkillMapPreferencesId = majorViewModel.CurrentReference,
            .更新日時 = ModelUpdateUtil.GetNowTime(),
            .更新者Id = ModelUpdateUtil.GetUserID()
        })

        Await db.SaveChangesAsync()
        Return entity
    End Function

    Public Async Function UpdateMiddleAsync(middleModel As SkillMapMiddleViewModel, entity As SkillMapMiddleCategory) As Task
        If entity Is Nothing Then Return

        entity.Name = middleModel.Name
        entity.更新日時 = ModelUpdateUtil.GetNowTime()
        entity.更新者Id = ModelUpdateUtil.GetUserID()
        Await db.SaveChangesAsync()
    End Function

    Public Async Function CreateMiddleAsync(middleModel As SkillMapMiddleViewModel) As Task(Of SkillMapMiddleCategory)
        Dim entity = db.SkillMapMiddleCategorys.Add(New SkillMapMiddleCategory With {
            .Name = middleModel.Name,
            .Order = 999,
            .SkillMapMajorCategoryId = middleModel.CurrentMajor,
            .更新日時 = ModelUpdateUtil.GetNowTime(),
            .更新者Id = ModelUpdateUtil.GetUserID()
        })

        Await db.SaveChangesAsync()
        Return entity
    End Function

    Public Async Function UpdateSmallAsync(smallModel As SkillMapSmallViewModel, entity As SkillMapSmallCategory) As Task
        If entity Is Nothing Then Return

        entity.Name = smallModel.Name
        entity.更新日時 = ModelUpdateUtil.GetNowTime()
        entity.更新者Id = ModelUpdateUtil.GetUserID()
        Await db.SaveChangesAsync()
    End Function

    Public Async Function CreateSmallAsync(smallModel As SkillMapSmallViewModel) As Task(Of SkillMapSmallCategory)
        Dim entity = db.SkillMapSmallCategorys.Add(New SkillMapSmallCategory With {
            .Name = smallModel.Name,
            .Order = 999,
            .SkillMapMiddleCategoryId = smallModel.CurrentMiddle,
            .更新日時 = ModelUpdateUtil.GetNowTime(),
            .更新者Id = ModelUpdateUtil.GetUserID()
        })

        Await db.SaveChangesAsync()
        Return entity
    End Function

    Public Async Function UpdateSkillAsync(smallModel As SkillMapViewModel, entity As SkillMapSkill) As Task
        If entity Is Nothing Then Return

        entity.Content = smallModel.Content
        entity.更新日時 = ModelUpdateUtil.GetNowTime()
        entity.更新者Id = ModelUpdateUtil.GetUserID()
        Await db.SaveChangesAsync()
    End Function

    Public Async Function CreateSkillAsync(smallModel As SkillMapViewModel, smallId As Integer) As Task(Of SkillMapSkill)
        Dim entity = db.SkillMapSkills.Add(New SkillMapSkill With {
            .Content = smallModel.Content,
            .Order = 999,
            .SkillMapSmallCategoryId = smallId,
            .更新日時 = ModelUpdateUtil.GetNowTime(),
            .更新者Id = ModelUpdateUtil.GetUserID()
        })

        Await db.SaveChangesAsync()
        Return entity
    End Function

    Public Async Function GetAllCategoryAsync(reference As Integer?) As Task(Of List(Of SkillMapData))
        Dim query = From a In db.SkillMapMajorCategorys
                    Group Join b In db.SkillMapMiddleCategorys On a.Id Equals b.SkillMapMajorCategoryId Into bGroup = Group
                    From b In bGroup.DefaultIfEmpty()
                    Group Join c In db.SkillMapSmallCategorys On b.Id Equals c.SkillMapMiddleCategoryId Into cGroup = Group
                    From c In cGroup.DefaultIfEmpty()
                    Group Join d In db.SkillMapSkills On c.Id Equals d.SkillMapSmallCategoryId Into dGroup = Group
                    From d In dGroup.DefaultIfEmpty()
                    Where a.SkillMapPreferencesId = reference
                    Select New SkillMapData With {
                        .Major = a,
                        .Middle = b,
                        .Small = c,
                        .Skill = d
                    }
        Dim skillCategory = Await query.ToListAsync()

        Return skillCategory
    End Function

    Public Async Function DeleteMiddlesAsync(middles As List(Of SkillMapMiddleCategory)) As Task
        db.SkillMapMiddleCategorys.RemoveRange(middles)
        Await db.SaveChangesAsync()
    End Function

    Friend Async Function DeleteMajorsAsync(skillMapMajorCategories As List(Of SkillMapMajorCategory)) As Task
        db.SkillMapMajorCategorys.RemoveRange(skillMapMajorCategories)
        Await db.SaveChangesAsync()
    End Function

    Friend Async Function DeleteSmallsAsync(smalls As List(Of SkillMapSmallCategory)) As Task
        db.SkillMapSmallCategorys.RemoveRange(smalls)
        Await db.SaveChangesAsync()
    End Function

    Friend Async Function DeleteSkillsAsync(skills As List(Of SkillMapSkill)) As Task
        db.SkillMapSkills.RemoveRange(skills)
        Await db.SaveChangesAsync()
    End Function
    Public Async Function GetReferenceAsync(corpSEQ As Integer, Optional referenceId As Integer = 0) As Task(Of List(Of SkillMapPreferences))
        Dim query = From a In db.SkillMapPreferences
                    Where a.Id = referenceId AndAlso a.削除フラグ = 0
                    Select a
        Return Await query.ToListAsync()
    End Function
    Public Async Function CreateBasicSettingReference(corpSEQ As Integer, userSEQ As Integer, v As SkillBasicSettingViewModel) As Task(Of SkillMapPreferences)
        Dim ent = db.SkillMapPreferences.Add(New SkillMapPreferences With {
                    .CorpId = corpSEQ,
                    .Name = v.Name,
                    .Explanation = v.Explanation,
                    .Example = v.Example,
                    .SkillMapEvaluationCriteriaId = v.SelectedEvaluationCriteria,
                    .SkillMapBasicSettingId = v.SelectedBasicSetting,
                    .削除フラグ = 0,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = userSEQ
                })
        Await db.SaveChangesAsync()

        Return ent
    End Function
    Public Async Function UpdateBasicSettingReference(corpSEQ As Integer, v As SkillBasicSettingViewModel) As Task
        Dim reference = (Await GetReferenceAsync(corpSEQ, v.Id)).FirstOrDefault()
        If reference Is Nothing Then Return
        reference.Name = v.Name
        reference.Explanation = v.Explanation
        reference.Example = v.Example
        reference.SkillMapEvaluationCriteriaId = v.SelectedEvaluationCriteria
        reference.SkillMapBasicSettingId = v.SelectedBasicSetting
        Await db.SaveChangesAsync()
    End Function
    Public Async Function DeleteBasicSettingReference(corpSEQ As Integer, userSEQ As Integer, referId As Integer) As Task
        Dim reference = (Await GetReferenceAsync(corpSEQ, referId)).FirstOrDefault()
        If reference Is Nothing Then Return
        db.SkillMapPreferences.Remove(reference)
        Await db.SaveChangesAsync()
    End Function

    Public Async Function FindBasicSettingAsync(id As Integer) As Task(Of SkillMapBasicSetting)
        Return Await (From a In db.SkillMapBasicSettings
                      Where a.Id = id
                      Select a).FirstOrDefaultAsync()
    End Function

    Public Async Function UpdateBasicSettingExpansionAsync(v As StageDetailSettingViewModel) As Task
        Dim expansions = (Await ListSkillMapBasicSettingExpansionAsync(v.SkillMapBasicSettingId)).Where(Function(x) x.SkillMapBasicSettingDetailId = v.Id).ToList()
        If expansions.Count = 0 Then Return

        Dim otherSettingExpansions = v.OtherSettingExpansions.Where(Function(x) Not x.IsDeleted).ToList()
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await CreateOrUpdateExpansionAsync(v.Id, v.スキル向上ステップ, expansions, ExpansionTitle.StepName)
            Await CreateOrUpdateExpansionAsync(v.Id, v.平均点, expansions, ExpansionTitle.Score)
            Await CreateOrUpdateExpansionAsync(v.Id, v.合計人数, expansions, ExpansionTitle.TotalPeople)
            Await CreateOrUpdateExpansionAsync(v.Id, v.状態_役割, expansions, ExpansionTitle.Status)

            For Each expansion In expansions.Where(Function(x) Not {
                                                       ExpansionTitle.Status,
                                                       ExpansionTitle.StageName,
                                                       ExpansionTitle.StepName,
                                                       ExpansionTitle.Score,
                                                       ExpansionTitle.TotalPeople}.Contains(x.ExpansionTitle))

                Dim model = otherSettingExpansions.Find(Function(x) x.ColumnName = expansion.ExpansionTitle)
                If model IsNot Nothing Then
                    expansion.Content = model.Content
                    expansion.ExpansionTitle = model.ColumnName
                    expansion.更新日時 = ModelUpdateUtil.GetNowTime
                    expansion.更新者Id = ModelUpdateUtil.GetUserID
                Else
                    db.SkillMapBasicSettingExpansions.Remove(expansion)
                End If

                Await db.SaveChangesAsync()
            Next

            otherSettingExpansions.Where(Function(x) x.ColumnName IsNot Nothing).ToList().ForEach(
                 Sub(x)
                     If expansions.Any(Function(y) y.ExpansionTitle = x.ColumnName) Then Return

                     db.SkillMapBasicSettingExpansions.Add(New SkillMapBasicSettingExpansion With {
                        .Content = x.Content,
                        .Display = True,
                        .Order = 999,
                        .SkillMapBasicSettingDetailId = v.Id,
                        .ExpansionTitle = x.ColumnName,
                        .更新日時 = ModelUpdateUtil.GetNowTime,
                        .更新者Id = ModelUpdateUtil.GetUserID
                    })
                     db.SaveChanges()
                 End Sub)

            're-order
            Await ReOrderStageDetailAsync(v.Id, v.SkillMapBasicSettingId)
            Await ReOrderStageExpansionAsync(v.Id, v.SkillMapBasicSettingId)

            transaction.Complete()
        End Using
    End Function

    Private Async Function ReOrderStageExpansionAsync(skillMapBasicSettingDetailId As Integer, skillMapBasicSettingId As Integer) As Task
        Dim details = Await ListSkillMapBasicSettingDetailAsync(skillMapBasicSettingId)
        If details.Count = 0 Then Return

        For i = 0 To details.Count - 1
            details(i).Order = i + 1
        Next

        Await db.SaveChangesAsync()
    End Function

    Private Async Function ReOrderStageDetailAsync(skillMapBasicSettingDetailId As Integer, skillMapBasicSettingId As Integer) As Task
        Dim expansions = (Await ListSkillMapBasicSettingExpansionAsync(skillMapBasicSettingId)).Where(Function(x) x.SkillMapBasicSettingDetailId = skillMapBasicSettingDetailId).ToList()
        If expansions.Count = 0 Then Return

        expansions = expansions.OrderBy(Function(x) x.Order).ThenBy(Function(x) x.Id).ToList()
        For i = 0 To expansions.Count - 1
            expansions(i).Order = i + 1
        Next

        Await db.SaveChangesAsync()
    End Function

    Private Async Function CreateOrUpdateExpansionAsync(id As Integer, content As String, expansions As List(Of SkillMapBasicSettingExpansion), title As String) As Task
        Dim ent = expansions.FirstOrDefault(Function(x) x.ExpansionTitle = title)
        If ent Is Nothing Then
            db.SkillMapBasicSettingExpansions.Add(New SkillMapBasicSettingExpansion With {
                    .ExpansionTitle = title,
                    .Content = content,
                    .SkillMapBasicSettingDetailId = id,
                    .Display = True,
                    .Order = 999,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
})
        Else
            ent.Content = content
            ent.更新日時 = ModelUpdateUtil.GetNowTime
            ent.更新者Id = ModelUpdateUtil.GetUserID
        End If

        Await db.SaveChangesAsync
    End Function

    Public Async Function DeleteStageDetailSettingAsync(id As Integer) As Task
        Dim entity = Await db.SkillMapBasicSettingDetails.FindAsync(id)
        If entity Is Nothing Then Return
        db.SkillMapBasicSettingDetails.Remove(entity)
        Await db.SaveChangesAsync()
    End Function

    Public Async Function FindBasicSettingDetailAsync(basicSettingId As Integer, expansionId As Integer) As Task(Of SkillMapBasicSettingDetailAgg)
        Dim records = Await (From detail In db.SkillMapBasicSettingDetails
                             Join expansion In db.SkillMapBasicSettingExpansions On detail.Id Equals expansion.SkillMapBasicSettingDetailId
                             Where detail.SkillMapBasicSettingId = basicSettingId AndAlso expansion.Id = expansionId
                             Select New With {
                                  detail,
                                  expansion
                              }).ToListAsync()

        Dim result = New SkillMapBasicSettingDetailAgg With {
            .Detail = records(0).detail
        }

        For Each record In records

            Dim expansion = result.Expansions.Find(Function(x) x.Id = record.expansion.Id)
            If expansion Is Nothing Then
                result.Expansions.Add(record.expansion)
            End If
        Next

        Return result
    End Function

    Public Async Function CreateSkillMapBasicSettingStageNameAsync(model As SkillBasicSettingStageNameViewModel) As Task(Of Integer)
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim entity = db.SkillMapBasicSettingDetails.Add(New SkillMapBasicSettingDetail With {
                .SkillMapBasicSettingId = model.SkillMapBasicSettingId,
                .Order = 999,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
            Await db.SaveChangesAsync()

            Dim expansionEnt = db.SkillMapBasicSettingExpansions.Add(New SkillMapBasicSettingExpansion With {
                .SkillMapBasicSettingDetailId = entity.Id,
                .ExpansionTitle = ExpansionTitle.StageName,
                .Content = model.StageName,
                .Display = True,
                .Order = 1,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
            Await db.SaveChangesAsync()

            transaction.Complete()
            Return expansionEnt.Id
        End Using
    End Function

    Async Function BulkInsertSkillMapAsync(
    context As HttpContextBase,
    viewModels As List(Of SkillMapImportCSVViewModel)) As Task

        For Each item In viewModels
            Dim major As New SkillMapMajorCategory
            Dim middle As New SkillMapMiddleCategory
            Dim small As New SkillMapSmallCategory
            Dim skill As New SkillMapSkill


            major = Await FindSkillByNameAsync(item.CurrentReferenceId, item.CurrentMajorName)
            If major Is Nothing Then
                Dim majorModel As New SkillMapMajorViewModel With {
                    .Name = item.CurrentMajorName,
                    .CurrentReference = item.CurrentReferenceId
                }
                major = Await CreateMajorAsync(majorModel)
            End If

            If String.IsNullOrEmpty(item.CurrentMiddleName) Then Continue For

            middle = Await FindMiddleByNameAsync(major.Id, item.CurrentMiddleName)
            If middle Is Nothing Then
                Dim middleModel As New SkillMapMiddleViewModel With {
                    .Name = item.CurrentMiddleName,
                    .CurrentMajor = major.Id
                }
                middle = Await CreateMiddleAsync(middleModel)
            End If

            If String.IsNullOrEmpty(item.CurrentSmallName) Then Continue For
            small = Await FindSmallByNameAsync(middle.Id, item.CurrentSmallName)
            If small Is Nothing Then
                Dim smallModel As New SkillMapSmallViewModel With {
                        .Name = item.CurrentSmallName,
                        .CurrentMiddle = middle.Id
                    }
                small = Await CreateSmallAsync(smallModel)
            End If

            If String.IsNullOrEmpty(item.CurrentSkillName) Then Continue For
            skill = Await GetSkillByNameAsync(small.Id, item.CurrentSkillName)
            If skill Is Nothing Then
                Dim skillModel As New SkillMapViewModel With {
                        .Content = item.CurrentSkillName
                    }
                Await CreateSkillAsync(skillModel, small.Id)
            End If
        Next

    End Function
    Friend Async Function GetSkillByNameAsync(smallId As Integer, skillName As String) As Task(Of SkillMapSkill)
        Dim listSmall = Await (From m In db.SkillMapSkills
                               Where m.Content = skillName AndAlso m.SkillMapSmallCategoryId = smallId
                               Select m).FirstOrDefaultAsync()
        Return listSmall
    End Function
    Friend Async Function FindSmallByNameAsync(middlerId As Integer, smallName As String) As Task(Of SkillMapSmallCategory)
        Dim listSmall = Await (From m In db.SkillMapSmallCategorys
                               Where m.Name = smallName AndAlso m.SkillMapMiddleCategoryId = middlerId
                               Select m).FirstOrDefaultAsync()
        Return listSmall
    End Function
    Friend Async Function FindMiddleByNameAsync(majorId As Integer, middleName As String) As Task(Of SkillMapMiddleCategory)
        Dim listMiddle = Await (From m In db.SkillMapMiddleCategorys
                                Where m.Name = middleName AndAlso m.SkillMapMajorCategoryId = majorId
                                Select m).FirstOrDefaultAsync()
        Return listMiddle
    End Function

    Friend Async Function FindSkillByNameAsync(referenceId As Integer, majorName As String) As Task(Of SkillMapMajorCategory)
        Dim listMajor = Await (From m In db.SkillMapMajorCategorys
                               Where m.Name = majorName AndAlso m.SkillMapPreferencesId = referenceId
                               Select m).FirstOrDefaultAsync()
        Return listMajor
    End Function

    Public Async Function ListEvaluateDetailAsync(corpSEQ As Integer, evaluatedId As Integer, listCareerPathId As List(Of Integer)) As Task(Of List(Of EvaluateDetailModel))
        Dim result = Await (From evaluateDetail In db.SkillMapEvaluateDetails
                            Join evaluate In db.SkillMapEvaluates On evaluate.Id Equals evaluateDetail.SkillMapEvaluateId
                            Where evaluate.CorpId = corpSEQ AndAlso
                                  evaluate.EvaluatedId = evaluatedId AndAlso
                                  listCareerPathId.Contains(evaluate.CareerPathId)
                            Select New EvaluateDetailModel With {
                                .RefenrenceId = evaluate.SkillMapId,
                                .SkillMapEvaluateId = evaluate.Id,
                                .EvaluatedId = evaluate.EvaluatedId,
                                .Score = evaluateDetail.Score,
                                .CareerPathId = evaluate.CareerPathId,
                                .SkillMapSkillId = evaluateDetail.SkillMapSkillId
                            }).ToListAsync()
        Return result
    End Function

    Public Async Function DeleteEvaluationAsync(corpSEQ As Integer, listEvaluated As List(Of Integer), listEvaluator As List(Of Integer)) As Task
        Dim deleteEntities = New List(Of SkillMapEvaluate)
        For i As Integer = 0 To listEvaluated.Count - 1
            Dim evaluated = listEvaluated(i)
            Dim evaluator = listEvaluator(i)

            Dim entities = Await db.SkillMapEvaluates.Where(Function(x) x.CorpId = corpSEQ AndAlso x.EvaluatedId = evaluated AndAlso x.EvaluatorId = evaluator).ToListAsync
            deleteEntities.AddRange(entities)
        Next

        db.SkillMapEvaluates.RemoveRange(deleteEntities)
        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateSkillMapBasicSettingStageNameAsync(v As StageDetailSettingViewModel) As Task
        Dim entity = (Await ListSkillMapBasicSettingExpansionAsync(v.SkillMapBasicSettingId)).Where(Function(x) x.SkillMapBasicSettingDetailId = v.Id AndAlso x.Id = v.StageNameId).FirstOrDefault()
        If entity Is Nothing Then Return

        entity.Content = v.ステージ名称
        entity.更新日時 = ModelUpdateUtil.GetNowTime
        entity.更新者Id = ModelUpdateUtil.GetUserID
        Await db.SaveChangesAsync()
    End Function

    Public Async Function BulkInsertEvaluateDetailsAsync(entities As List(Of SkillMapEvaluateDetail)) As Task
        db.SkillMapEvaluateDetails.AddRange(entities)

        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteEvaluateDetails(entities As List(Of SkillMapEvaluateDetail)) As Task
        db.SkillMapEvaluateDetails.RemoveRange(entities)

        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteEvaluate(corpSEQ As Integer, referId As Integer) As Task
        Dim evaluates = db.SkillMapEvaluates.Where(Function(x) x.CorpId = corpSEQ AndAlso x.SkillMapId = referId).ToList()
        Dim details = New List(Of SkillMapEvaluateDetail)
        For Each evaluate In evaluates
            details.AddRange(db.SkillMapEvaluateDetails.Where(Function(x) x.SkillMapEvaluateId = evaluate.Id).ToList())
        Next

        db.SkillMapEvaluateDetails.RemoveRange(details)
        db.SkillMapEvaluates.RemoveRange(evaluates)

        Await db.SaveChangesAsync()
    End Function
End Class