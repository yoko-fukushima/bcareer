Imports System.Data.Entity
Imports System.Data.Entity.Migrations
Imports System.Globalization
Imports System.Net
Imports System.Threading.Tasks
Imports System.Transactions
Imports Antlr.Runtime.Misc
Imports iTextSharp.text.pdf.AcroFields
Imports log4net
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Migrations
Imports PersonnelAssessmentSystem.SkillMapSQL

Public Class SkillMapService
    Private ReadOnly logger As ILog = LogManager.GetLogger("SkillMapService")
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly skillMapSQL As SkillMapSQL
    Private ReadOnly userService As UserService
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpService As CorpService
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly planService As ChargingPlanService
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL

    Public Enum Relation
        Self = 0
        Other
        Others
    End Enum

    Public Enum ActionType
        Confirm = 0
        Evaluate
        SubmitEvaluator
        SubmitEvaluated
    End Enum
    Public Enum EvaluateStatus
        Init = 0
        TempSave
        Submit
        Approve
        Remand
    End Enum

    'ステージ詳細設定
    Public Class ExpansionTitle
        Public Const StageName = "ステージ名称"
        Public Const StepName = "スキル向上ステップ"
        Public Const Score = "平均点"
        Public Const TotalPeople = "合計人数"
        Public Const Status = "状態・役割"
    End Class

    Sub New(db)
        employeeSQL = New EmployeeSQL(db)
        userService = New UserService(db)
        userSQL = New UserSQL(db)
        corpService = New CorpService(db)
        employeeService = New EmployeeService(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        skillMapSQL = New SkillMapSQL(db)
        planService = New ChargingPlanService()
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
    End Sub
    Public Async Function CanSetting(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim s = Await skillMapSQL.FindSettingSkillMap(id)

        If (corpSEQ <> s.CorpId) Then
            Throw New ResourceNotFoundException("スキルマップが存在しません。")
        End If

        Return True
    End Function

    Private Async Function CanEvaluate(evaluateIdList As List(Of Integer)) As Task
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim entites = Await skillMapSQL.ListSkillMapEvaluateAsync(evaluateIdList)

        If entites.Any(Function(x) x.CorpId <> corpSEQ) Then
            Throw New ResourceNotFoundException("スキルマップが存在しません。")
        End If
    End Function

    Private Async Function CanSettingBasic(id As Integer) As Task
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim entity = Await skillMapSQL.FindBasicSettingAsync(id)

        If entity.CorpId <> corpSEQ Then
            Throw New ResourceNotFoundException("俯瞰表名が存在しません。")
        End If
    End Function

    ' 権限チェック
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim user = Await userService.GetUserAsync(id)

        If (corpSEQ <> user.事業所SEQ) Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If

        Return True
    End Function

    Public Async Function ListAssesseesAsync(corpSEQ As Integer) As Task(Of List(Of SettingAssesseeViewModel))
        Dim assessees = Await skillMapSQL.ListAssesseesAsync(corpSEQ)
        Dim employees = (Await employeeService.ListEmployeesAsync(corpSEQ)).社員一覧

        Dim result As New List(Of SettingAssesseeViewModel)

        For Each employee In employees
            result.Add(New SettingAssesseeViewModel With {
                .Evaluator = employee,
                .Evaluateds = employees.Select(Function(f) New SettingAssessee With {
                    .Employee = f,
                    .IsPermission = employee.UserSEQ = f.UserSEQ OrElse assessees.Any(Function(x) x.EvaluatedId = f.UserSEQ AndAlso x.EvaluatorId = employee.UserSEQ)
                }).ToList()
            })
        Next

        Return result
    End Function

    Public Async Function UpdateOrCreateAssesseeAsync(corpSEQ As Integer, v As List(Of SettingAssesseeViewModel)) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            'delete
            Await skillMapSQL.DeleteAssesseesAsync(corpSEQ)

            Dim listEvaluator = New List(Of Integer)
            Dim listEvaluated = New List(Of Integer)

            'create
            For Each evaluator As SettingAssesseeViewModel In v
                For Each evaluated As SettingAssessee In evaluator.Evaluateds
                    If Not evaluated.IsPermission Then
                        listEvaluator.Add(evaluator.Evaluator.UserSEQ)
                        listEvaluated.Add(evaluated.Employee.UserSEQ)

                        If evaluator.Evaluator.UserSEQ <> evaluated.Employee.UserSEQ Then
                            Continue For
                        End If
                    End If
                    Await skillMapSQL.CreateAssesseeAsync(corpSEQ, evaluated.Employee.UserSEQ, evaluator.Evaluator.UserSEQ)
                Next
            Next

            'Delete evaluation
            Await skillMapSQL.DeleteEvaluationAsync(corpSEQ, listEvaluated, listEvaluator)

            transaction.Complete()
        End Using
    End Function

    Public Async Function ListEvaluationCriteriaAsync(id As Integer) As Task(Of EvaluationCriteriaViewModel)
        Dim criteria = Await skillMapSQL.FindEvaluationCriteria(id)

        If criteria Is Nothing Then
            Return New EvaluationCriteriaViewModel
        End If

        Dim result As New EvaluationCriteriaViewModel With {
            .CriteriaId = id,
            .CriteriaName = criteria.Name
        }

        Dim details = Await skillMapSQL.ListEvaluationCriteriaDetailsAsync(id)
        For Each detail As SkillMapEvaluationCriteriaDetail In details
            result.EvaluationCriterias.Add(New EvaluationCriteriaDetailViewModel With {
                .SkillMapEvaluationCriteriaDetailId = detail.Id,
                .Content = detail.Content,
                .Level = detail.Level,
                .Order = detail.Order,
                .Score = detail.Score
            })
        Next

        Return result
    End Function

    ''' <summary>
    ''' Get all evaluation criteria by corpId
    ''' </summary>
    ''' <param name="corpSEQ"></param>
    ''' <returns></returns>
    Public Async Function SelectListEvaluationCriteriaAsync(corpSEQ As Integer) As Task(Of List(Of SelectListItem))
        Dim criterias = Await skillMapSQL.ListEvaluationCriteriaAsync(corpSEQ)
        Dim result = New List(Of SelectListItem)

        For Each criteria As SkillMapEvaluationCriteria In criterias
            result.Add(New SelectListItem With {
                .Text = criteria.Name,
                .Value = criteria.Id
            })
        Next

        Return result
    End Function

    ''' <summary>
    ''' Create or update evaluation criteria
    ''' </summary>
    ''' <param name="corpSEQ"></param>
    ''' <param name="v"></param>
    ''' <returns></returns>
    Public Async Function UpdateOrCreateEvaluationCriteriaAsync(corpSEQ As Integer, v As EvaluationCriteriaViewModel) As Task(Of Integer)
        Dim criteria As SkillMapEvaluationCriteria
        If v.CriteriaId.HasValue Then
            criteria = Await skillMapSQL.FindEvaluationCriteria(v.CriteriaId)
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            If criteria Is Nothing Then
                'create

                criteria = Await skillMapSQL.CreateEvaluationCriteriaAsync(corpSEQ, v)
            ElseIf v.CriteriaName IsNot Nothing Then
                'update
                Await skillMapSQL.UpdateEvaluationCriteriaAsync(v)
            ElseIf v.EvaluationCriterias.Count > 0 Then
                'update details
                Await skillMapSQL.UpdateEvaluationCriteriaDetailAsync(v)
            End If

            transaction.Complete()
        End Using

        Return criteria.Id
    End Function

    ''' <summary>
    ''' Delete Evaluation Criteria and details
    ''' </summary>
    ''' <param name="id"></param>
    ''' <returns></returns>
    Public Async Function DeleteEvaluationCriteriaAsync(id As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await skillMapSQL.DeleteEvaluationCriteriaDetailAsync(id)
            Await skillMapSQL.DeleteEvaluationCriteriaAsync(id)

            transaction.Complete()
        End Using
    End Function

    Public Sub IsPermissionView(self As Integer, type As Integer)
        If Not [Enum].IsDefined(GetType(Relation), self) OrElse Not [Enum].IsDefined(GetType(ActionType), type) Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If

        If type = CInt(ActionType.Confirm) AndAlso
            (self = Relation.Other OrElse self = Relation.Others) AndAlso
            Not PolicyUtil.IsEvaluationPermission() Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If

        If (type = CInt(ActionType.SubmitEvaluated) OrElse type = CInt(ActionType.SubmitEvaluator)) AndAlso
            Not PolicyUtil.IsAdminPermission() Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If
    End Sub

    Public Async Function IsPermissionEvaluate(self As Integer, type As Integer, evaluatorId As Integer, evaluatedIdList As List(Of Integer)) As Task
        If self <> Relation.Others OrElse type <> ActionType.Evaluate Then Return

        If Not (Await skillMapSQL.AllExist(evaluatedIdList, evaluatorId)) Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If
    End Function

    Private Sub IsPermissionPublic()
        If Not PolicyUtil.IsEvaluationPermission() Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If
    End Sub

    Public Function GetTitle(self As Integer, type As Integer) As String
        If self = Relation.Self AndAlso type = ActionType.Confirm Then
            Return "表示するスキルマップの選択"
        ElseIf self = Relation.Other AndAlso type = ActionType.Confirm Then
            Return "他者のスキルマップ（個別）"
        ElseIf self = Relation.Others AndAlso type = ActionType.Confirm Then
            Return "他者のスキルマップ（一覧）"
        ElseIf self = Relation.Self AndAlso type = ActionType.Evaluate Then
            Return "自分を評価する"
        ElseIf self = Relation.Others AndAlso type = ActionType.Evaluate Then
            Return "他者を評価する"
        ElseIf type = ActionType.SubmitEvaluated Then
            Return "評価者を選んで確認する"
        ElseIf type = ActionType.SubmitEvaluator Then
            Return "被評価者を選んで確認する"
        End If
        Return String.Empty
    End Function

    Public Async Function InitEvaluationAsync(self As Integer, type As Integer, Optional skillMapId As Integer = 0, Optional careerPathId As Integer = 0, Optional userSEQ As Integer = 0, Optional sort As String = "", Optional filter As String = "") As Task(Of EvaluateSkillMapViewModel)
        IsPermissionView(self, type)

        Select Case True
            Case self = Relation.Self AndAlso type = ActionType.Confirm,
                 self = Relation.Self AndAlso type = ActionType.Evaluate,
                 self = Relation.Others
                userSEQ = HttpContext.Current.User.Identity.GetUserId
        End Select

        Dim corpId = HttpContext.Current.User.Identity.GetCorpId

        Dim viewModel As New EvaluateSkillMapViewModel(self, type) With {
            .SkillMapId = skillMapId,
            .CareerPathId = careerPathId,
            .EmployeeId = userSEQ
        }

        If skillMapId <> 0 Then
            Await CanSetting(skillMapId)
            viewModel.SkillMapSettingInfo = Await skillMapSQL.FindSkillMapSettingInfoAsync(skillMapId)

            If careerPathId <> 0 Then
                viewModel.SkillMapEvaluationInfo = Await FindSkillMapEvaluationInfoAsync(corpId, userSEQ, self, type, skillMapId, careerPathId, sort, filter)
            End If
        End If

        viewModel.SkillMapSettingInfo.Stage.StageRatio = StageRatio(viewModel.SkillMapSettingInfo)
        SetCurrentStage(viewModel.SkillMapSettingInfo, viewModel.SkillMapEvaluationInfo.AverageScore)

        Return viewModel
    End Function

    Private Async Function FindSkillMapEvaluationInfoAsync(corpId As Integer, userSEQ As Integer, self As Integer, type As Integer, skillMapId As Integer, careerPathId As Integer, Optional sort As String = "", Optional filter As String = "") As Task(Of SkillMapEvaluateInfo)
        Dim result = Await skillMapSQL.FindSkillMapEvaluationInfo(corpId, careerPathId, skillMapId)
        result.SetProperty(self, type)

        Dim permissionEvaluate = Await skillMapSQL.ListPermissionViewEvaluateAsync(corpId)
        Dim permissionView = permissionEvaluate.Where(Function(x) x.EvaluateByOther).ToList()
        Dim assesseeEvaluatorList = Await skillMapSQL.ListAssesseesEvaluatorAsync(corpId, userSEQ, careerPathId)
        result.ShowTotalAverageScore = permissionEvaluate.Exists(Function(x) x.EmployeeId = userSEQ AndAlso x.OverallAverageScore)

        'update evaluation details
        Await UpdateEvaluationDetails(result.EvaluationList, skillMapId)

        Select Case True
            Case type = ActionType.Confirm
                result.EvaluationList = result.EvaluationList.Where(Function(x) (x.Evaluation.EvaluatorId = userSEQ OrElse
                                                                            permissionView.Exists(Function(y) y.EmployeeId = userSEQ)) AndAlso
                                                                        x.Evaluation.Status = EvaluateStatus.Approve).ToList()

            Case self = Relation.Self AndAlso type = ActionType.Evaluate
                result.EvaluationList = result.EvaluationList.Where(Function(x) x.Evaluation.EvaluatedId = userSEQ AndAlso x.Evaluation.EvaluatorId = userSEQ).ToList()
                If result.EvaluationList.Count = 0 Then
                    Dim evaluateInfo = Await skillMapSQL.CreateEvaluateAsync(corpId, careerPathId, skillMapId, userSEQ, userSEQ)
                    result.EvaluationList.Add(evaluateInfo)
                End If

                result.EvaluationList = result.EvaluationList.Where(Function(x) x.Evaluation.Status <> EvaluateStatus.Approve).ToList()
            Case self = Relation.Others AndAlso type = ActionType.Evaluate
                result.EvaluationList = result.EvaluationList.Where(Function(x) x.Evaluation.EvaluatorId = userSEQ AndAlso x.Evaluation.EvaluatedId <> userSEQ).ToList()
                'add unrated 
                For Each evaluator In assesseeEvaluatorList
                    If result.EvaluationList.Exists(Function(x) x.Evaluation.EvaluatedId = evaluator.Assessee.EvaluatedId) Then Continue For
                    If userSEQ = evaluator.Assessee.EvaluatedId Then Continue For

                    Dim evaluateInfo = Await skillMapSQL.CreateEvaluateAsync(corpId, careerPathId, skillMapId, userSEQ, evaluator.Assessee.EvaluatedId)
                    result.EvaluationList.Add(evaluateInfo)
                Next

                result.EvaluationList = result.EvaluationList.Where(Function(x) x.Evaluation.Status <> EvaluateStatus.Approve).ToList()

            Case type = ActionType.SubmitEvaluated
                result.EvaluationList = result.EvaluationList.Where(Function(x) x.Evaluation.EvaluatedId = userSEQ _
                                                                        AndAlso x.Evaluation.Status <> EvaluateStatus.Init AndAlso x.Evaluation.Status <> EvaluateStatus.TempSave).ToList()
            Case type = ActionType.SubmitEvaluator
                result.EvaluationList = result.EvaluationList.Where(Function(x) x.Evaluation.EvaluatorId = userSEQ _
                                                                        AndAlso x.Evaluation.Status <> EvaluateStatus.Init AndAlso x.Evaluation.Status <> EvaluateStatus.TempSave).ToList()
        End Select

        result.EvaluationList.ForEach(Sub(x)
                                          x.SetColor(self, type)
                                      End Sub
            )

        'sort
        If sort = "asc" Then
            result.EvaluationList = result.EvaluationList.OrderBy(Function(x) If(result.IsUsedEvaluatorList, FormatUtil.UserName(x.EvaluatorInfo), FormatUtil.UserName(x.EvaluatedInfo))).ToList()
        Else
            result.EvaluationList = result.EvaluationList.OrderByDescending(Function(x) If(result.IsUsedEvaluatorList, FormatUtil.UserName(x.EvaluatorInfo), FormatUtil.UserName(x.EvaluatedInfo))).ToList()
        End If

        'self-evaluation is pushed to the front
        If type = ActionType.Confirm OrElse type = ActionType.Evaluate Then
            result.EvaluationList = result.EvaluationList.OrderBy(Function(x) If(x.Evaluation.EvaluatorId = x.Evaluation.EvaluatedId, 0, 1)).ToList()
        End If

        'filter
        If filter <> "" Then
            If result.IsUsedEvaluatorList Then
                result.EvaluationList = result.EvaluationList.Where(Function(x) FormatUtil.UserName(x.EvaluatorInfo).Trim().ToLower().Contains(filter.Trim().ToLower())).ToList()
            Else
                result.EvaluationList = result.EvaluationList.Where(Function(x) FormatUtil.UserName(x.EvaluatedInfo).Trim().ToLower().Contains(filter.Trim().ToLower())).ToList()
            End If
        End If

        result.SortCondition = If(sort = "asc", "昇順", "減順")
        result.FilterCondition = filter
        Return result
    End Function

    Private Async Function UpdateEvaluationDetails(evaluationList As List(Of SkillMapEvaluateAgg), skillMapId As Integer) As Task
        Dim corpId = HttpContext.Current.User.Identity.GetCorpId
        Dim settingSkills = Await skillMapSQL.ListSkillAsync(corpId, skillMapId)
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            For Each evaluation In evaluationList
                Dim removeList = New List(Of SkillMapEvaluateDetail)
                Dim addList = New List(Of SkillMapEvaluateDetail)

                For Each detail In evaluation.EvaluationDetails
                    If Not settingSkills.Any(Function(x) x.Id = detail.SkillMapSkillId) Then
                        removeList.Add(detail)
                    End If
                Next

                For Each settingSkill In settingSkills
                    If Not evaluation.EvaluationDetails.Any(Function(x) x.SkillMapSkillId = settingSkill.Id) Then
                        addList.Add(New SkillMapEvaluateDetail With {
                            .SkillMapSkillId = settingSkill.Id,
                            .SkillMapEvaluateId = evaluation.Evaluation.Id,
                            .Score = Await skillMapSQL.FindMinScoreSetting(corpId, skillMapId),
                            .更新日時 = ModelUpdateUtil.GetNowTime,
                            .更新者Id = ModelUpdateUtil.GetUserID
                        })
                    End If
                Next

                Await skillMapSQL.BulkInsertEvaluateDetailsAsync(addList)
                Await skillMapSQL.DeleteEvaluateDetails(removeList)

                evaluation.EvaluationDetails.AddRange(addList)
                evaluation.EvaluationDetails = evaluation.EvaluationDetails.Where(Function(x) Not removeList.Any(Function(y) y.SkillMapSkillId = x.SkillMapSkillId)).ToList()
            Next

            transaction.Complete()
        End Using
    End Function

    Public Async Function GetEvaluationPeriodListAsync(self As Integer, type As Integer, employeeId As Integer) As Task(Of List(Of SelectListItem))
        Dim corpId = HttpContext.Current.User.Identity.GetCorpId

        Dim careerpaths = (Await careerPathSQL.ListCareerPathsDbAsync(corpId)).Where(Function(f) f.年度 > 0).ToList()
        Dim result As New List(Of SkillMapDropdown)
        Dim skillMapEvaluation = Await skillMapSQL.ListSkillMapAsync(corpId)

        If self = Relation.Self AndAlso type = ActionType.Confirm Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Exists(Function(x) x.EvaluatedId = employeeId)).ToList()
        ElseIf self = Relation.Other AndAlso employeeId <> 0 Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Exists(Function(x) x.EvaluatedId = employeeId)).ToList()
        ElseIf self = Relation.Others AndAlso type = ActionType.Confirm Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Exists(Function(x) x.EvaluatorId = employeeId)).ToList()
        ElseIf type = ActionType.Evaluate AndAlso self = Relation.Self Then
            Dim annualSetting = Await assessmentEmployeeSQL.ListAssessmentEmployeesByUserSeqAsync(employeeId)

            Return careerpaths.Where(Function(x) annualSetting.Exists(Function(y) y.キャリアパスId = x.Id)).Select(Function(f) New SelectListItem With {
                    .Value = f.Id,
                    .Text = $"{f.年度}{f.目標管理評価回数}{f.評価回数}{f.キャリアパス名}"
                }).ToList()
        ElseIf type = ActionType.Evaluate AndAlso self = Relation.Others Then
            Dim settingAssee = (Await skillMapSQL.ListAssesseesAsync(HttpContext.Current.User.Identity.GetCorpId)).Where(Function(x) x.EvaluatorId = employeeId AndAlso x.EvaluatedId <> employeeId).ToList()
            Dim annualSetting = (Await assessmentEmployeeSQL.QueryListAssessmentEmployee(HttpContext.Current.User.Identity.GetCorpId).ToListAsync()).
                                Where(Function(x) settingAssee.Exists(Function(y) y.EvaluatedId = x.評価対象者SEQ)).ToList

            Return careerpaths.Where(Function(x) annualSetting.Exists(Function(y) y.キャリアパスId = x.Id)).Select(Function(f) New SelectListItem With {
                        .Value = f.Id,
                        .Text = $"{f.年度}{f.目標管理評価回数}{f.評価回数}{f.キャリアパス名}"
                    }).ToList()
        ElseIf type = ActionType.SubmitEvaluated AndAlso employeeId <> 0 Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Exists(Function(x) x.EvaluatedId = employeeId)).ToList()
        ElseIf type = ActionType.SubmitEvaluator AndAlso employeeId <> 0 Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Exists(Function(x) x.EvaluatorId = employeeId)).ToList()
        End If

        careerpaths = careerpaths.Where(Function(x) result.Exists(Function(y) y.Evaluations.Exists(Function(z) z.CareerPathId = x.Id))).ToList

        Return careerpaths.Select(Function(f) New SelectListItem With {
            .Value = f.Id,
            .Text = $"{f.年度}{f.目標管理評価回数}{f.評価回数}{f.キャリアパス名}"
        }).ToList()
    End Function

    Public Async Function GetDropDownSkillMapEvaluation(self As Integer, type As Integer, Optional userSEQ As Integer = 0, Optional careerPathId As Integer = Nothing) As Task(Of List(Of SelectListItem))
        Dim corpId = HttpContext.Current.User.Identity.GetCorpId

        Dim result As New List(Of SkillMapDropdown)
        Dim skillMapEvaluation = Await skillMapSQL.ListSkillMapAsync(corpId)

        If self = Relation.Self AndAlso type = ActionType.Confirm Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Any(Function(x) x.EvaluatedId = userSEQ)).ToList()
        ElseIf type = ActionType.Evaluate Then
            Return skillMapEvaluation.Select(Function(f) New SelectListItem With {
                .Value = f.Skillmap.Id,
                .Text = f.Skillmap.Name
            }).ToList()
        ElseIf self = Relation.Other AndAlso userSEQ <> 0 Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Any(Function(x) x.EvaluatedId = userSEQ)).ToList()
        ElseIf self = Relation.Others Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Any(Function(x) x.EvaluatorId = userSEQ)).ToList()
        ElseIf type = ActionType.SubmitEvaluated AndAlso userSEQ <> 0 Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Any(Function(x) x.EvaluatedId = userSEQ)).ToList()
        ElseIf type = ActionType.SubmitEvaluator AndAlso userSEQ <> 0 Then
            result = skillMapEvaluation.Where(Function(f) f.Evaluations.Any(Function(x) x.EvaluatorId = userSEQ)).ToList()
        End If

        result = result.Where(Function(x) x.Evaluations.Any(Function(y) y.CareerPathId = careerPathId)).ToList

        Return result.Select(Function(f) New SelectListItem With {
            .Value = f.Skillmap.Id,
            .Text = f.Skillmap.Name
        }).ToList()

    End Function

    Public Async Function ListEmployeeAsync(type As Integer) As Task(Of List(Of EmployeeListViewModel))
        Dim corpId = HttpContext.Current.User.Identity.GetCorpId
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId
        Dim assessees = Await skillMapSQL.ListAssesseesAsync(corpId)

        Dim employees = (Await employeeService.ListEmployeesAsync(corpId)).社員一覧.
            Where(Function(f) (type <> ActionType.Confirm OrElse f.UserSEQ <> userSEQ) AndAlso
                    (PolicyUtil.IsAdminPermission() OrElse assessees.Any(Function(x) x.EvaluatedId = f.UserSEQ AndAlso x.EvaluatorId = userSEQ))
            ).ToList()

        Return employees
    End Function

    Public Sub SetCurrentStage(skillMapSetting As SkillMapSettingInfo, averageScore As Single)
        Dim dict As New Dictionary(Of Integer, String)
        For Each detail As SkillMapBasicSettingDetailAgg In skillMapSetting.Stage.Details
            Dim score = detail.Expansions.FirstOrDefault(Function(x) ExpansionTitle.Score.Equals(x.ExpansionTitle))?.Content
            dict.Add(detail.Detail.Id, score)
        Next

        dict = dict.OrderByDescending(Function(x) x.Value).ToDictionary(Function(x) x.Key, Function(x) x.Value)
        For Each key In dict.Keys
            Dim score As Single
            If Not Single.TryParse(dict(key), score) Then Continue For
            If score > averageScore Then Continue For

            skillMapSetting.Stage.Details.FirstOrDefault(Function(x) x.Detail.Id = key).IsCurrentStage = True
            Exit For
        Next
    End Sub

    Public Function StageRatio(skillMapSetting As SkillMapSettingInfo) As Dictionary(Of Integer, Single)
        Dim dict As New Dictionary(Of Integer, Single)
        Dim maxValue = skillMapSetting.Stage.Details.Max(Function(x) x.Expansions.Where(Function(y) ExpansionTitle.Score.Equals(y.ExpansionTitle)).Max(Function(y) y.Content))

        For Each detail As SkillMapBasicSettingDetailAgg In skillMapSetting.Stage.Details
            Dim score = detail.Expansions.FirstOrDefault(Function(x) ExpansionTitle.Score.Equals(x.ExpansionTitle))?.Content
            Dim detailOrder = detail.Detail.Order

            Dim scoreNum As Single
            If Not Single.TryParse(score, scoreNum) Then Continue For

            dict.Add(detailOrder, scoreNum / maxValue)
        Next

        Return dict.OrderByDescending(Function(x) x.Key).ToDictionary(Function(x) x.Key, Function(x) x.Value)
    End Function

    Public Async Function TempSave(v As EvaluateSkillMapViewModel) As Task
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId
        Dim evaluatedList = v.SkillMapEvaluationInfo.EvaluationList.Where(Function(x) x.IsChecked OrElse x.Evaluation.EvaluatedId = x.Evaluation.EvaluatorId).ToList()

        Await IsPermissionEvaluate(v._self, v._type, userSEQ, evaluatedList.Select(Function(x) x.Evaluation.EvaluatedId).ToList)
        Await CanEvaluate(evaluatedList.Select(Function(x) x.Evaluation.Id).ToList)

        Await skillMapSQL.UpdateEvaluateAsync(evaluatedList, EvaluateStatus.TempSave)
    End Function

    Public Async Function Submit(v As EvaluateSkillMapViewModel) As Task
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId
        Dim evaluatedList = v.SkillMapEvaluationInfo.EvaluationList.Where(Function(x) x.IsChecked OrElse x.Evaluation.EvaluatedId = x.Evaluation.EvaluatorId).ToList()

        Await IsPermissionEvaluate(v._self, v._type, userSEQ, evaluatedList.Select(Function(x) x.Evaluation.EvaluatedId).ToList)
        Await CanEvaluate(evaluatedList.Select(Function(x) x.Evaluation.Id).ToList)

        Await skillMapSQL.UpdateEvaluateAsync(evaluatedList, EvaluateStatus.Submit)
    End Function

    Public Async Function Remand(v As EvaluateSkillMapViewModel) As Task
        Dim evaluatedList = v.SkillMapEvaluationInfo.EvaluationList.Where(Function(x) x.IsChecked).ToList()

        IsPermissionPublic()
        Await CanEvaluate(evaluatedList.Select(Function(x) x.Evaluation.Id).ToList)

        Await skillMapSQL.UpdateEvaluateAsync(evaluatedList, EvaluateStatus.Remand)
    End Function

    Public Async Function PublicEvaluate(v As EvaluateSkillMapViewModel) As Task
        Dim evaluatedList = v.SkillMapEvaluationInfo.EvaluationList.Where(Function(x) x.IsChecked).ToList()

        IsPermissionPublic()
        Await CanEvaluate(evaluatedList.Select(Function(x) x.Evaluation.Id).ToList)

        Await skillMapSQL.UpdateEvaluateAsync(evaluatedList, EvaluateStatus.Approve)
    End Function

    Public Async Function ListPermissionViewEvaluateAsync() As Task(Of PermissionViewEvaluateViewModel)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId
        Dim listUser = (Await userSQL.QueryListUsersAsync(corpSEQ)).ToList()
        Dim result = New PermissionViewEvaluateViewModel

        Dim permissionViewEvaluateList = Await skillMapSQL.ListPermissionViewEvaluateAsync(corpSEQ)
        For Each item In permissionViewEvaluateList
            Dim user = listUser.FirstOrDefault(Function(x) x.Id = item.EmployeeId)
            If user Is Nothing Then Continue For

            result.PermissionViewEvaluateListViewModel.Add(New PermissionViewEvaluateListViewModel With {
                .EmployeeId = item.EmployeeId,
                .会社社員番号 = user.会社社員番号,
                .氏名 = FormatUtil.UserName(user),
                .EvaluateByOther = item.EvaluateByOther,
                .OverallAverageScore = item.OverallAverageScore,
                .CorpId = item.CorpId,
                .更新日時 = item.更新日時
            })
        Next

        For Each user In listUser.Where(Function(x) Not permissionViewEvaluateList.Any(Function(y) y.EmployeeId = x.Id))
            result.PermissionViewEvaluateListViewModel.Add(New PermissionViewEvaluateListViewModel With {
                                                             .EmployeeId = user.Id,
                                                             .会社社員番号 = user.会社社員番号,
                                                             .氏名 = FormatUtil.UserName(user),
                                                             .EvaluateByOther = False,
                                                             .OverallAverageScore = False,
                                                             .CorpId = corpSEQ,
                                                             .更新日時 = DateTime.Now
                                                             })
        Next

        Return result
    End Function

    Public Async Function ListSkillMapBasicSettingAsync(corpSEQ As Integer, skillMapBasicId As Integer?) As Task(Of SettingSkillMapBasicOverviewViewModel)
        Dim result = New SettingSkillMapBasicOverviewViewModel()
        Dim skillMaps = Await skillMapSQL.ListSkillMapBasicSettingAsync(corpSEQ)
        result.BasicOverviewListSelection = Await SelectListBasicSettingOverview()
        result.並べ替え = New List(Of 並べ替え)

        If skillMapBasicId Is Nothing OrElse skillMapBasicId = 0 Then
            Dim listBasicSetting = New List(Of 俯瞰表名)
            For Each skillMap In skillMaps
                listBasicSetting.Add(New 俯瞰表名 With {
                .Id = skillMap.Id,
                .Name = skillMap.Name
                })
            Next
            result.俯瞰表名 = listBasicSetting

        Else
            Dim skillMap = Await skillMapSQL.GetSkillMapBasicSettingAsync(corpSEQ, skillMapBasicId)
            Dim listBasicSettingDetailModel = New List(Of 並べ替え)
            Dim listBasicSettingExpansion = Await skillMapSQL.ListSkillMapBasicSettingExpansionAsync(skillMapBasicId)
            result.SkillMapBasicSetting = New SkillMapBasicSettingViewModel With {
                .Id = skillMap.Id,
                .Name = skillMap.Name,
                .CorpId = skillMap.CorpId,
                .削除フラグ = skillMap.削除フラグ,
                .更新日時 = skillMap.更新日時,
                .更新者Id = skillMap.更新者Id
            }

            Dim listcolumn = listBasicSettingExpansion.GroupBy(Function(x) x.ExpansionTitle).Select(Function(x) x.First()).ToList()

            For Each column As SkillMapBasicSettingExpansion In listcolumn
                listBasicSettingDetailModel.Add(New 並べ替え With {
                    .Id = column.Id,
                    .Name = column.ExpansionTitle,
                    .Order = column.Order,
                    .SkillMapBasicSettingDetailId = column.SkillMapBasicSettingDetailId,
                    .Display = column.Display
                })
            Next
            result.並べ替え = listBasicSettingDetailModel

            Dim headerList = {"ステージ名称", "スキル向上ステップ", "平均点", "合計人数", "状態・役割"}
            Dim listDetailDisplay = Await skillMapSQL.ListSkillMapBasicSettingDetailAsync(skillMapBasicId)
            Dim listData As New List(Of SkillMapBasicSettingDetailResult)
            If listDetailDisplay IsNot Nothing Then
                For j As Integer = 0 To listDetailDisplay.Count() - 1
                    Dim listColumnExpansionDisplay = New List(Of SkillMapBasicSettingExpansion)

                    For Each header In headerList
                        Dim expansion = If(listBasicSettingExpansion.FirstOrDefault(Function(x) x.ExpansionTitle = header AndAlso x.SkillMapBasicSettingDetailId = listDetailDisplay(j).Id), New SkillMapBasicSettingExpansion With {
                                .Content = "",
                                .ExpansionTitle = header
                            })

                        listColumnExpansionDisplay.Add(expansion)
                    Next


                    Dim tuples As New List(Of Tuple(Of String, String))
                    For i As Integer = 0 To listColumnExpansionDisplay.Count - 1
                        tuples.Add(New Tuple(Of String, String)(listColumnExpansionDisplay(i).ExpansionTitle, listColumnExpansionDisplay(i).Content))
                    Next
                    listData.Add(New SkillMapBasicSettingDetailResult With {
                        .DetailId = listDetailDisplay(j).Id,
                        .DetailOrder = listDetailDisplay(j).Order,
                        .SkillMapBasicSettingId = listDetailDisplay(j).SkillMapBasicSettingId,
                        .ExpansionDetails = tuples
                    })
                Next

                If listDetailDisplay.Count() > 0 Then
                    result.RowCount = listDetailDisplay.Count()
                    result.ステージ一覧 = listData
                End If
            End If
        End If

        Return result
    End Function

    Public Async Function SelectListBasicSettingOverview() As Task(Of List(Of SelectListItem))
        Dim result = New List(Of SelectListItem)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim skillMaps = Await skillMapSQL.ListSkillMapBasicSettingAsync(corpSEQ)

        For Each skillMap As SkillMapBasicSetting In skillMaps
            result.Add(New SelectListItem With {
                .Text = skillMap.Name,
                .Value = skillMap.Id
            })
        Next

        Return result
    End Function

    ''' <summary>
    ''' Get list or detail stage detail setting
    ''' </summary>
    ''' <param name="corpSEQ"></param>
    ''' <param name="stageBasicSettingId"></param>
    ''' <param name="stageNameId"></param>
    ''' <returns></returns>

    Public Async Function ListStageDetailSettingAsync(corpSEQ As Integer, stageBasicSettingId As Integer?, stageNameId As Integer?) As Task(Of StageDetailSettingViewModel)
        Dim result = New StageDetailSettingViewModel With {
            .OtherSettingExpansions = New List(Of SettingExpansion),
            .ステージ名称List = New List(Of SelectListItem),
            .BasicOverviewListSelection = Await SelectListBasicSettingOverview()
        }
        Dim listColumnName = New List(Of String) From {
            ExpansionTitle.StageName,
            ExpansionTitle.StepName,
            ExpansionTitle.Score,
            ExpansionTitle.TotalPeople,
            ExpansionTitle.Status
        }

        If stageBasicSettingId IsNot Nothing Then
            Dim listBasicSettingExpansion = Await skillMapSQL.ListSkillMapBasicSettingExpansionAsync(stageBasicSettingId)
            result.ステージ名称List = SelectListStageName(listBasicSettingExpansion)

            If stageNameId IsNot Nothing Then
                Dim detailSettingId = listBasicSettingExpansion.FirstOrDefault(Function(f) f.Id = stageNameId)?.SkillMapBasicSettingDetailId
                Dim detailSettingList = listBasicSettingExpansion.Where(Function(f) f.SkillMapBasicSettingDetailId = detailSettingId)
                result.Id = detailSettingId

                result.ステージ名称 = detailSettingList.FirstOrDefault(Function(f) f.ExpansionTitle.Equals(ExpansionTitle.StageName))?.Content
                result.スキル向上ステップ = detailSettingList.FirstOrDefault(Function(f) f.ExpansionTitle.Equals(ExpansionTitle.StepName))?.Content
                result.平均点 = detailSettingList.FirstOrDefault(Function(f) f.ExpansionTitle.Equals(ExpansionTitle.Score))?.Content.ToNullableDouble()
                result.合計人数 = detailSettingList.FirstOrDefault(Function(f) f.ExpansionTitle.Equals(ExpansionTitle.TotalPeople))?.Content.ToNullableInteger()
                result.状態_役割 = detailSettingList.FirstOrDefault(Function(f) f.ExpansionTitle.Equals(ExpansionTitle.Status))?.Content

            End If

            For Each item In listBasicSettingExpansion.Where(Function(x) x.SkillMapBasicSettingDetailId = result.Id AndAlso Not listColumnName.Contains(x.ExpansionTitle)).ToList()
                result.OtherSettingExpansions.Add(New SettingExpansion With {
                    .ColumnName = item.ExpansionTitle,
                    .Content = item.Content
                })
            Next
        End If

        Return result
    End Function


    ''' <summary>
    ''' Create or update basic setting overview
    ''' </summary>
    ''' <param name="corpSEQ"></param>
    ''' <param name="model"></param>
    ''' <returns></returns>
    Public Async Function UpdateOrCreateBasicSettingOverviewAsync(corpSEQ As Integer, model As SettingSkillMapBasicOverviewViewModel) As Task(Of Integer)
        Dim skillMapBasicSetting As SkillMapBasicSetting
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)

            If model.Id = 0 Then
                'create
                skillMapBasicSetting = Await skillMapSQL.CreateBasicSettingOverviewAsync(corpSEQ, model)
            Else
                'update
                skillMapBasicSetting = Await skillMapSQL.GetSkillMapBasicSettingAsync(corpSEQ, model.Id)
                If skillMapBasicSetting Is Nothing Then
                    Throw New ResourceNotFoundException("概要名を入力してください。")
                Else
                    Await skillMapSQL.UpdateBasicSettingOverviewAsync(model, skillMapBasicSetting)
                End If
            End If

            transaction.Complete()
        End Using

        Return skillMapBasicSetting.Id
    End Function

    ''' <summary>
    '''  Update Order SkillMapBasicSettingExpansion
    ''' </summary>
    ''' <param name="corpSEQ"></param>
    ''' <param name="model"></param>
    ''' <returns></returns>
    Public Async Function UpdateOrderBasicSettingOverviewAsync(corpSEQ As Integer, model As SettingSkillMapBasicOverviewViewModel) As Task(Of Integer)
        Dim skillMapBasicSetting As SkillMapBasicSetting
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)

            If model.並べ替え IsNot Nothing Then
                'update
                skillMapBasicSetting = Await skillMapSQL.GetSkillMapBasicSettingAsync(corpSEQ, model.Id)
                If skillMapBasicSetting Is Nothing Then
                    Throw New ResourceNotFoundException("概要名を入力してください。")
                End If

                For Each item In model.並べ替え
                    Dim expansionItem = Await skillMapSQL.GetSkillMapBasicSettingExpansionAsync(item.Name)
                    For Each itemExpan In expansionItem
                        Await skillMapSQL.UpdateBasicSettingOverviewExpansionAsync(itemExpan, item)
                    Next
                Next

                For Each stage In model.ステージ一覧
                    Dim stageItem = Await skillMapSQL.GetSkillMapBasicSettingDetailsAsync(stage.DetailId)
                    Await skillMapSQL.UpdateBasicSettingOverviewDetailAsync(stageItem, stage)
                Next
            End If
            transaction.Complete()
        End Using
        Return model.Id
    End Function

    Private Function SelectListStageName(skillMapExpansions As List(Of SkillMapBasicSettingExpansion)) As List(Of SelectListItem)
        Dim result = New List(Of SelectListItem)

        For Each skillMapExpansion As SkillMapBasicSettingExpansion In skillMapExpansions
            If skillMapExpansion.ExpansionTitle = ExpansionTitle.StageName Then
                result.Add(New SelectListItem With {
                       .Text = skillMapExpansion.Content,
                       .Value = skillMapExpansion.Id})
            End If
        Next

        Return result
    End Function

    ''' <summary>
    ''' Create or update stage detail setting
    ''' </summary>
    ''' <param name="v"></param>
    ''' <returns></returns>
    Public Async Function UpdateStageDetailSettingAsync(v As StageDetailSettingViewModel) As Task
        Await CanSettingBasic(v.SkillMapBasicSettingId)

        Await skillMapSQL.UpdateBasicSettingExpansionAsync(v)
    End Function

    Private Function CheckExpansionValue(model As ExpansionTitle_1) As Boolean
        Dim result = True

        If String.IsNullOrWhiteSpace(model.ステージ名称) Then result = False
        If String.IsNullOrWhiteSpace(model.スキル向上ステップ) Then result = False
        If String.IsNullOrWhiteSpace(model.平均点) Then result = False
        If String.IsNullOrWhiteSpace(model.合計人数) Then result = False
        If String.IsNullOrWhiteSpace(model.状態役割) Then result = False

        Return result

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

    Public Async Function GetSkillMapByReferenceIdAsync(Optional reference As Integer = 0) As Task(Of List(Of SkillMapMajorViewModel))
        Dim result = New List(Of SkillMapMajorViewModel)

        If reference <> 0 Then
            Dim listMajor = Await skillMapSQL.ListMajorAsync({reference}.ToList())
            For Each majorModel In listMajor
                If majorModel IsNot Nothing Then
                    Dim majorVM As New SkillMapMajorViewModel() With {
                        .Id = majorModel.Major.Id,
                        .Name = majorModel.Major.Name,
                        .Order = majorModel.Major.Order
                    }

                    If majorModel.ListMiddle.Any() Then
                        For Each middleModel In majorModel.ListMiddle
                            If middleModel.Middle IsNot Nothing Then
                                Dim middleVM As New SkillMapMiddleViewModel() With {
                                    .Id = middleModel.Middle.Id,
                                    .Name = middleModel.Middle.Name,
                                    .Order = middleModel.Middle.Order
                                }

                                If middleModel.ListSmall.Any() Then
                                    For Each smallModel In middleModel.ListSmall
                                        If smallModel.Small IsNot Nothing Then
                                            Dim smallVM As New SkillMapSmallViewModel() With {
                                                .Id = smallModel.Small.Id,
                                                .Name = smallModel.Small.Name,
                                                .Order = smallModel.Small.Order
                                            }

                                            If smallModel.ListSkill.Any() Then
                                                For Each skillModel In smallModel.ListSkill
                                                    If skillModel IsNot Nothing Then
                                                        Dim skillVM As New SkillMapViewModel() With {
                                                            .Id = skillModel.Id,
                                                            .Content = skillModel.Content,
                                                            .Order = skillModel.Order
                                                        }

                                                        smallVM.ListSkill.Add(skillVM)
                                                    End If
                                                Next
                                            End If

                                            middleVM.ListSmall.Add(smallVM)
                                        End If
                                    Next
                                End If

                                majorVM.ListMiddle.Add(middleVM)
                            End If
                        Next
                    End If
                    result.Add(majorVM)
                End If
            Next


            result = result.OrderBy(Function(m) m.Order).ToList()
            For Each item In result
                item.ListMiddle = item.ListMiddle.OrderBy(Function(x) x.Order).ToList()
                For Each middle In item.ListMiddle
                    middle.ListSmall = middle.ListSmall.OrderBy(Function(x) x.Order).ToList()
                    For Each small In middle.ListSmall
                        small.ListSkill = small.ListSkill.OrderBy(Function(x) x.Order).ToList()
                    Next
                Next
            Next
        End If

        Return result
    End Function

    Public Async Function GetListReferenceAsync(corpSEQ As Integer) As Task(Of List(Of SelectListItem))
        Dim listReference = Await skillMapSQL.ListReferenceAsync(corpSEQ)

        Dim result = New List(Of SelectListItem)
        For Each reference In listReference
            result.Add(New SelectListItem With {
                .Text = reference.Name,
                .Value = reference.Id
            })
        Next
        Return result
    End Function

    Public Async Function GetSettingSkillMapDetailAsync(corpSEQ As Integer, Optional reference As Integer? = 0) As Task(Of SettingSkillMapDetailViewModel)
        Dim listReference = Await GetListReferenceAsync(corpSEQ)
        Dim listMajor = Await GetSkillMapByReferenceIdAsync(reference)

        Dim result = New SettingSkillMapDetailViewModel With {
                .ListReferences = listReference,
                .CurrentReference = reference,
                .ListMajor = listMajor
            }
        Return result
    End Function

    Public Async Function ListMajorAndMiddle(reference As Integer, Optional majorId As Integer = 0, Optional middleId As Integer = 0) As Task(Of SkillMapMajorViewModel)
        Dim listMajor = Await skillMapSQL.GetMajorAsync(reference)
        Dim middle As New SkillMapMiddleViewModel
        Dim v As New SkillMapMajorViewModel With {
            .CurrentMajor = majorId
        }
        If middleId <> 0 Then
            Dim middleAsync = (Await skillMapSQL.GetMiddleAsync(middleId)).FirstOrDefault()
            If middleAsync IsNot Nothing Then
                middle.Id = middleAsync.Id
                middle.Name = middleAsync.Name
                middle.Order = middleAsync.Order
                v.CurrentMajor = middleAsync.SkillMapMajorCategoryId
            End If
        End If

        Dim listMajorSelect As New List(Of SelectListItem)
        For Each major In listMajor
            listMajorSelect.Add(New SelectListItem With {
                .Text = major.Name,
                .Value = major.Id
            })
        Next

        v.ListMajorSelect = listMajorSelect
        v.CurrentReference = reference
        v.ListMiddle.Add(middle)
        Return v
    End Function

    Public Async Function ListMajorMiddleSmall(reference As Integer, Optional middleId As Integer = 0, Optional smallId As Integer = 0) As Task(Of SkillMapMiddleViewModel)
        Dim small As New SkillMapSmallViewModel
        Dim listMiddleSelect As New List(Of SelectListItem)
        Dim v As New SkillMapMiddleViewModel With {
            .CurrentMiddle = middleId
        }
        If smallId <> 0 Then
            Dim smallAsync = (Await skillMapSQL.GetSmallAsync(smallId)).FirstOrDefault()
            If smallAsync IsNot Nothing Then
                small.Id = smallAsync.Id
                small.Name = smallAsync.Name
                small.Order = smallAsync.Order
                v.CurrentMiddle = smallAsync.SkillMapMiddleCategoryId
            End If
        End If

        If middleId <> 0 OrElse smallId <> 0 Then
            Dim listMiddle = Await skillMapSQL.GetMiddleAsync()
            For Each major In listMiddle
                listMiddleSelect.Add(New SelectListItem With {
                    .Text = major.Name,
                    .Value = major.Id
                })
            Next
        End If

        Dim listMajor = Await ListMajorAndMiddle(reference, middleId:=v.CurrentMiddle)

        v.ListMiddleSelect = listMiddleSelect
        v.ListMajorSelect = listMajor.ListMajorSelect
        v.ListMajorSelect = listMajor.ListMajorSelect
        v.CurrentMajor = listMajor.CurrentMajor
        v.CurrentReference = reference
        v.ListSmall.Add(small)
        Return v
    End Function

    Public Async Function ListMajorMiddleSmallSkill(reference As Integer, Optional smallId As Integer = 0, Optional skillId As Integer = 0) As Task(Of SkillMapSmallViewModel)
        Dim skill As New SkillMapViewModel
        Dim listSmallSelect As New List(Of SelectListItem)

        Dim v As New SkillMapSmallViewModel With {
            .CurrentSmall = smallId
        }
        If skillId <> 0 Then
            Dim skillAsync = (Await skillMapSQL.GetSkillAsync(skillId)).FirstOrDefault()
            If skillAsync IsNot Nothing Then
                skill.Id = skillAsync.Id
                skill.Content = skillAsync.Content
                skill.Order = skillAsync.Order
                v.CurrentSmall = skillAsync.SkillMapSmallCategoryId
            End If
        End If

        If smallId <> 0 OrElse skillId <> 0 Then
            Dim listSmall = Await skillMapSQL.GetSmallAsync()
            For Each major In listSmall
                listSmallSelect.Add(New SelectListItem With {
                    .Text = major.Name,
                    .Value = major.Id
                })
            Next
        End If

        Dim listMajor = Await ListMajorMiddleSmall(reference, smallId:=v.CurrentSmall)

        v.ListMajorSelect = listMajor.ListMajorSelect
        v.ListMiddleSelect = listMajor.ListMiddleSelect
        v.CurrentMiddle = listMajor.CurrentMiddle
        v.CurrentMajor = listMajor.CurrentMajor
        v.CurrentReference = reference
        v.ListSmallSelect = listSmallSelect
        v.ListSkill.Add(skill)
        Return v
    End Function

    Public Async Function GetDropDownList(reference As Integer, Optional majorId As Integer = 0, Optional middleId As Integer = 0, Optional smallId As Integer = 0) As Task(Of List(Of SelectListItem))
        Dim listMajorSelect As New List(Of SelectListItem)
        Dim listMiddleSelect As New List(Of SelectListItem)
        Dim listSmallSelect As New List(Of SelectListItem)
        Dim listEmptySelect As New List(Of SelectListItem)
        If majorId = 0 Then
            Dim listMajor = Await skillMapSQL.GetMajorAsync(reference, majorId)
            For Each major In listMajor
                listMajorSelect.Add(New SelectListItem With {
                .Text = major.Name,
                .Value = major.Id
            })
            Next
            Return listMajorSelect
        End If

        If majorId <> 0 AndAlso middleId = 0 Then
            Dim listMiddle = Await skillMapSQL.GetListMiddleAsync(majorId, middleId)
            For Each middle In listMiddle
                listMiddleSelect.Add(New SelectListItem With {
                    .Text = middle.Name,
                    .Value = middle.Id
                })
            Next
            Return listMiddleSelect
        End If

        If majorId <> 0 AndAlso middleId <> 0 AndAlso smallId = 0 Then
            Dim listSmall = Await skillMapSQL.GetListSmallAsync(middleId, smallId)
            For Each small In listSmall
                listSmallSelect.Add(New SelectListItem With {
                    .Text = small.Name,
                    .Value = small.Id
                })
            Next
            Return listSmallSelect
        End If

        listEmptySelect.Add(New SelectListItem With {
            .Text = "-",
            .Value = 0
        })
        Return listEmptySelect
    End Function

    Public Async Function UpdateSkillMapDetailAsync(skillMapOrderList As SettingSkillMapDetailViewModel) As Task
        Await skillMapSQL.UpdateListCategoryAsync(skillMapOrderList)
    End Function

    Public Async Function UpdateOrCreateSkillMapMajorDetailAsync(majorViewModel As SkillMapMajorViewModel) As Task(Of SkillMapMajorViewModel)
        If majorViewModel.Id = 0 Then
            Dim result = Await skillMapSQL.CreateMajorAsync(majorViewModel)
            Dim model = New SkillMapMajorViewModel With {
                .CurrentReference = majorViewModel.CurrentReference,
                .CurrentMajor = result.Id,
                .Id = result.Id,
                .Name = result.Name,
                .Order = result.Order
            }
            Return model
        Else
            Dim majorAsync = (Await skillMapSQL.GetMajorAsync(majorViewModel.CurrentReference, majorViewModel.Id)).FirstOrDefault()
            If majorAsync IsNot Nothing Then
                Await skillMapSQL.UpdateMajorAsync(majorViewModel, majorAsync)
                majorViewModel.CurrentMajor = majorAsync.Id
            End If

            Return majorViewModel
        End If
    End Function

    Public Async Function UpdateOrCreateSkillMapMiddleDetailAsync(middleViewModel As SkillMapMiddleViewModel) As Task(Of SkillMapMiddleViewModel)
        If middleViewModel.Id = 0 Then
            Dim result = Await skillMapSQL.CreateMiddleAsync(middleViewModel)
            middleViewModel.Id = result.Id
            middleViewModel.Name = result.Name
            middleViewModel.Order = result.Order
            middleViewModel.CurrentMiddle = result.Id

            Return middleViewModel
        Else
            Dim middleAsync = (Await skillMapSQL.GetMiddleAsync(middleViewModel.Id)).FirstOrDefault()
            If middleAsync IsNot Nothing Then
                Await skillMapSQL.UpdateMiddleAsync(middleViewModel, middleAsync)
                middleViewModel.CurrentMiddle = middleAsync.Id
            End If
            Return middleViewModel
        End If
    End Function

    Public Async Function UpdateOrCreateSkillMapSmallDetailAsync(smallViewModel As SkillMapSmallViewModel) As Task(Of SkillMapSmallViewModel)
        If smallViewModel.Id = 0 Then
            Dim result = Await skillMapSQL.CreateSmallAsync(smallViewModel)
            smallViewModel.Id = result.Id
            smallViewModel.Name = result.Name
            smallViewModel.Order = result.Order
            smallViewModel.CurrentSmall = result.Id

            Return smallViewModel
        Else
            Dim smallAsync = (Await skillMapSQL.GetSmallAsync(smallViewModel.Id)).FirstOrDefault()
            If smallAsync IsNot Nothing Then
                Await skillMapSQL.UpdateSmallAsync(smallViewModel, smallAsync)
                smallViewModel.CurrentSmall = smallAsync.Id
            End If

            Return smallViewModel
        End If
    End Function

    Public Async Function UpdateOrCreateSkillMapSkillDetailAsync(skillViewModel As SkillMapViewModel, Optional smallId As Integer = 0) As Task(Of SkillMapViewModel)
        If skillViewModel.Id = 0 Then
            Dim result = Await skillMapSQL.CreateSkillAsync(skillViewModel, smallId)
            skillViewModel.Id = result.Id
            skillViewModel.Content = result.Content
            skillViewModel.Order = result.Order
            Return skillViewModel
        Else
            Dim skillAsync = (Await skillMapSQL.GetSkillAsync(skillViewModel.Id)).FirstOrDefault()
            Await skillMapSQL.UpdateSkillAsync(skillViewModel, skillAsync)

            Return skillViewModel
        End If
    End Function

    Friend Async Function DeleteSkillMapCategoryAsync(reference As Integer, Optional majorId As Integer = 0, Optional middleId As Integer = 0, Optional smallId As Integer = 0, Optional skillId As Integer = 0) As Task
        Dim listCategory = Await skillMapSQL.GetAllCategoryAsync(reference)
        Dim middles = New List(Of SkillMapMiddleCategory)
        Dim smalls = New List(Of SkillMapSmallCategory)
        Dim skills = New List(Of SkillMapSkill)

        If majorId <> 0 Then
            middles = listCategory.Where(Function(m) m.Middle IsNot Nothing AndAlso m.Middle.SkillMapMajorCategoryId = majorId).
                                   Select(Function(x) x.Middle).
                                   ToList()
        End If

        If middleId <> 0 OrElse middles.Count > 0 Then
            Dim middle = listCategory.Find(Function(x) x.Middle IsNot Nothing AndAlso x.Middle.Id = middleId)?.Middle
            If middle IsNot Nothing Then
                middles.Add(middle)
            End If

            smalls = listCategory.Where(Function(m) m.Small IsNot Nothing AndAlso middles.Exists(Function(x) x.Id = m.Small.SkillMapMiddleCategoryId)).
                                  Select(Function(m) m.Small).
                                  ToList()
        End If

        If smallId <> 0 OrElse smalls.Count > 0 Then
            Dim small = listCategory.Find(Function(x) x.Small IsNot Nothing AndAlso x.Small.Id = smallId)?.Small
            If small IsNot Nothing Then
                smalls.Add(small)
            End If

            skills = listCategory.Where(Function(m) m.Skill IsNot Nothing AndAlso smalls.Exists(Function(x) x.Id = m.Skill.SkillMapSmallCategoryId)).
                                  Select(Function(m) m.Skill).
                                  ToList()
        End If

        If skillId <> 0 Then
            Dim skill = listCategory.Find(Function(x) x.Skill IsNot Nothing AndAlso x.Skill.Id = skillId)?.Skill
            If skill IsNot Nothing Then
                skills.Add(skill)
            End If
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Try
                If skills.Count > 0 Then
                    Await skillMapSQL.DeleteSkillsAsync(skills)
                End If

                If smalls.Count > 0 Then
                    Await skillMapSQL.DeleteSmallsAsync(smalls)
                End If

                If middles.Count > 0 Then
                    Await skillMapSQL.DeleteMiddlesAsync(middles)
                End If

                If majorId <> 0 Then
                    Await skillMapSQL.DeleteMajorsAsync(listCategory.Where(Function(m) m.Major.Id = majorId).Select(Function(x) x.Major).ToList())
                End If

                transaction.Complete()
            Catch ex As SystemException
                Throw ex
            End Try
        End Using
    End Function
    Public Async Function ListSkillMap(corpSEQ As Integer) As Task(Of ListSkillMapViewModel)
        Dim listOfSkillMap = New List(Of SkillMapPreferences)
        listOfSkillMap = Await skillMapSQL.ListReferenceAsync(corpSEQ)

        If listOfSkillMap Is Nothing Then
            Return New ListSkillMapViewModel
        End If

        Dim result As New ListSkillMapViewModel With {
            .ListOfSkillMap = listOfSkillMap
        }
        Return result
    End Function

    Public Async Function CreateListEvaluationCriteria() As Task(Of List(Of SelectListItem))
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId
        Dim listSelectEvaluationCriteria = New List(Of SelectListItem)

        Dim listEvaluationCriteria = Await skillMapSQL.ListEvaluationCriteriaAsync(corpSEQ)
        If listEvaluationCriteria IsNot Nothing Then
            For Each item In listEvaluationCriteria
                listSelectEvaluationCriteria.Add(New SelectListItem With {
                    .Text = item.Name,
                    .Value = item.Id
                })
            Next
        End If

        Return listSelectEvaluationCriteria
    End Function

    Public Async Function ListSkillMapBasicSetting() As Task(Of List(Of SelectListItem))
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId
        Dim listBasicSetting = Await skillMapSQL.ListSkillMapBasicSettingAsync(corpSEQ)
        Dim listSelectBasicSetting = New List(Of SelectListItem)

        If listBasicSetting IsNot Nothing Then
            For Each item In listBasicSetting
                listSelectBasicSetting.Add(New SelectListItem With {
                    .Text = item.Name,
                    .Value = item.Id
                })
            Next
        End If

        Return listSelectBasicSetting
    End Function

    Public Async Function BasicSetting(corpSEQ As Integer, Optional referenceId As Integer = 0, Optional evaluationCriteriaId As Integer? = Nothing) As Task(Of SkillBasicSettingViewModel)
        Dim reference = New SkillMapPreferences
        If referenceId <> 0 Then
            reference = (Await skillMapSQL.GetReferenceAsync(corpSEQ, referenceId)).FirstOrDefault()
        End If

        Dim basicSettingId As Integer?
        If reference.Id <> 0 Then
            basicSettingId = reference.SkillMapBasicSettingId
            If evaluationCriteriaId = 0 Then
                evaluationCriteriaId = reference.SkillMapEvaluationCriteriaId
            End If
        End If

        Dim listEvaluationCriteriaDetails = Await skillMapSQL.ListEvaluationCriteriaDetailsAsync(evaluationCriteriaId)

        Dim result As New SkillBasicSettingViewModel With {
            .Id = reference.Id,
            .Name = reference.Name,
            .Explanation = reference.Explanation,
            .Example = reference.Example,
            .SelectedEvaluationCriteria = evaluationCriteriaId.GetValueOrDefault(0),
            .SelectedBasicSetting = basicSettingId.GetValueOrDefault(0),
            .ListSkillMapEvaluationCriteria = Await CreateListEvaluationCriteria(),
            .ListSkillMapBasicSetting = Await ListSkillMapBasicSetting(),
            .ListEvaluationCriteriaDetail = listEvaluationCriteriaDetails
        }
        Return result
    End Function
    Public Async Function UpdatePermissionViewEvaluateAsync(v As PermissionViewEvaluateViewModel) As Task
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId
        Await CanPermissionViewEvaluate(v.PermissionViewEvaluateListViewModel.Where(Function(x) x.Id <> 0).Select(Function(x) x.Id).ToList())
        Await skillMapSQL.UpdatePermissionViewEvaluateAsync(v, corpSEQ)
    End Function

    Public Async Function CanPermissionViewEvaluate(ids As List(Of Integer)) As Task
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId
        Dim listPermissionView = Await skillMapSQL.ListPermissionViewEvaluateAsync(corpSEQ)

        For Each id In ids
            If Not listPermissionView.Any(Function(x) x.Id = id) Then
                Throw New ResourceNotFoundException("権限がありません。")
            End If
        Next
    End Function
    Public Async Function UpdateOrCreateReferenceAsync(corpSEQ As Integer, userSEQ As Integer, v As SkillBasicSettingViewModel) As Task(Of Integer)
        Dim reference = (Await skillMapSQL.GetReferenceAsync(corpSEQ, v.Id)).FirstOrDefault()
        If reference Is Nothing Then
            'createReference
            Dim ent = Await skillMapSQL.CreateBasicSettingReference(corpSEQ, userSEQ, v)

            Return ent.Id
        End If

        'updateReference
        Await skillMapSQL.UpdateBasicSettingReference(corpSEQ, v)
        Return v.Id
    End Function
    Public Async Function DeleteReferenceAsync(corpSEQ As Integer, userSEQ As Integer, referId As Integer) As Task
        Dim reference = (Await skillMapSQL.GetReferenceAsync(corpSEQ, referId)).FirstOrDefault()
        If reference IsNot Nothing Then
            'deleteReference
            Dim corpSEQofReference = reference.CorpId
            If corpSEQofReference = corpSEQ Then
                Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
                    Await skillMapSQL.DeleteBasicSettingReference(corpSEQ, userSEQ, referId)
                    Await skillMapSQL.DeleteEvaluate(corpSEQ, referId)

                    transaction.Complete()
                End Using
            Else
                Throw New ResourceNotFoundException("処理は異常終了しました。")
            End If
        End If
        Return
    End Function

    Public Async Function DeleteStageDetailSettingAsync(id As Integer, skillMapBasicSettingId As Integer) As Task
        Await CanSettingBasic(skillMapBasicSettingId)
        Await skillMapSQL.DeleteStageDetailSettingAsync(id)
    End Function

    Public Async Function InitBasicSettingStageNameModal(basicSettingId As Integer, StageNameId As Integer) As Task(Of SkillBasicSettingStageNameViewModel)
        Dim detail = Await skillMapSQL.FindBasicSettingDetailAsync(basicSettingId, StageNameId)

        Dim result = New SkillBasicSettingStageNameViewModel With {
            .Id = detail.Detail.Id,
            .SkillMapBasicSettingId = basicSettingId,
            .StageNameId = detail.Expansions.Where(Function(x) x.ExpansionTitle = ExpansionTitle.StageName).FirstOrDefault()?.Id,
            .StageName = detail.Expansions.Where(Function(x) x.ExpansionTitle = ExpansionTitle.StageName).FirstOrDefault()?.Content
        }

        Return result
    End Function
    ''' <summary>
    ''' Delete basic setting overview
    ''' </summary>
    ''' <param name="id"></param>
    ''' <returns></returns>
    Public Async Function DeleteBasicSettingOverviewAsync(corpSEQ As Integer, id As Integer) As Task
        Dim skillMapBasicSetting As SkillMapBasicSetting
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            skillMapBasicSetting = Await skillMapSQL.GetSkillMapBasicSettingAsync(corpSEQ, id)
            If skillMapBasicSetting Is Nothing Then
                Throw New ResourceNotFoundException("俯瞰表が存在しません。")
            Else
                Await skillMapSQL.DeleteBasicSettingOverviewAsync(skillMapBasicSetting)
            End If
            transaction.Complete()
        End Using
    End Function

    Public Async Function CreateSkillMapBasicSettingStageNameAsync(model As SkillBasicSettingStageNameViewModel) As Task(Of Integer)
        Await CanSettingBasic(model.SkillMapBasicSettingId)

        Return Await skillMapSQL.CreateSkillMapBasicSettingStageNameAsync(model)
    End Function

    Public Async Function UpdateSkillMapBasicSettingStageNameAsync(model As SkillBasicSettingStageNameViewModel) As Task
        Await CanSettingBasic(model.SkillMapBasicSettingId)

        Await skillMapSQL.UpdateSkillMapBasicSettingStageNameAsync(New StageDetailSettingViewModel With {
            .Id = model.Id,
            .SkillMapBasicSettingId = model.SkillMapBasicSettingId,
            .StageNameId = model.StageNameId,
            .ステージ名称 = model.StageName
        })
    End Function

    Public Async Function GetStageNameDropdownAsync(stageBasicSettingId As Integer) As Task(Of List(Of SelectListItem))
        Await CanSettingBasic(stageBasicSettingId)

        Dim listBasicSettingExpansion = Await skillMapSQL.ListSkillMapBasicSettingExpansionAsync(stageBasicSettingId)
        Return SelectListStageName(listBasicSettingExpansion)
    End Function

    Public Async Function GetListEvaluationDetails(evaluationCriteriaId As Integer) As Task(Of List(Of SkillMapEvaluationCriteriaDetail))
        Dim listEvaluationCriteriaDetails = Await skillMapSQL.ListEvaluationCriteriaDetailsAsync(evaluationCriteriaId)
        Return listEvaluationCriteriaDetails
    End Function

    Public Async Function GetListSkillIdAsync(listEvaluateDetail As List(Of EvaluateDetailModel), viewModel As IntegratedAssessmentPageViewModel) As Task(Of IntegratedAssessmentPageViewModel)
        Dim listScore As New List(Of Decimal)
        Dim listScoreE1 As New List(Of Integer)
        Dim listScoreE2 As New List(Of Integer)
        Dim listFinalScoreE1 As New List(Of Decimal)
        Dim listFinalScoreE2 As New List(Of Decimal)
        Dim listScoreF As New List(Of Decimal)
        Dim listMajorName As New List(Of String)
        Dim result As New List(Of EvaluateDetailModel)
        Dim listValue As New List(Of EvaluateDetailModel)
        Dim numOfEvaluate = 0

        If viewModel.E1 IsNot Nothing Then
            listValue.AddRange(listEvaluateDetail.Where(Function(m) m.CareerPathId = viewModel.E1.CareerPathId).ToList())
            numOfEvaluate = viewModel.E1.評価回数設定
        End If
        If viewModel.E2 IsNot Nothing Then
            listValue.AddRange(listEvaluateDetail.Where(Function(m) m.CareerPathId = viewModel.E2.CareerPathId).ToList())
            numOfEvaluate = viewModel.E2.評価回数設定
        End If

        Dim careerPathId As New List(Of Integer)
        Dim evaluatedId = 0
        Dim listEvaluated As New List(Of EvaluateDetailModel)
        For Each item In listValue.OrderBy(Function(x) x.CareerPathId).ThenBy(Function(x) x.EvaluatedId).ToList()
            If careerPathId.Contains(item.CareerPathId) AndAlso item.EvaluatedId = evaluatedId Then Continue For
            If Not Await IsCompletedAssessmentSkillMap(item.CareerPathId, item.RefenrenceId, viewModel.UserSEQ) Then
                careerPathId.Add(item.CareerPathId)
                evaluatedId = item.EvaluatedId
                Continue For
            End If
            listEvaluated.Add(item)
        Next
        Dim majorId = 0
        If listEvaluated.Any() Then
            Dim listMajor = Await skillMapSQL.ListMajorAsync(listEvaluated.Select(Function(m) m.RefenrenceId).ToList())
            For Each majorModel In listMajor.OrderBy(Function(x) x.Major.SkillMapPreferencesId)
                If majorId <> 0 AndAlso majorId <> majorModel.Major.SkillMapPreferencesId Then
                    If listScoreE1.Any() Then
                        listFinalScoreE1.Add(Math.Round(listScoreE1.Average(), 2))
                        listScoreE1.Clear()
                    End If
                    If listScoreE2.Any() Then
                        listFinalScoreE2.Add(Math.Round(listScoreE2.Average(), 2))
                        listScoreE2.Clear()
                    End If
                End If

                For Each middleModel In majorModel.ListMiddle
                    For Each smallModel In middleModel.ListSmall
                        For Each skillModel In smallModel.ListSkill
                            If viewModel.E1 IsNot Nothing Then
                                Dim listValuateE1 = listEvaluated.Where(Function(m) m.SkillMapSkillId = skillModel.Id AndAlso m.CareerPathId = viewModel.E1.CareerPathId AndAlso Not careerPathId.Contains(m.CareerPathId)).ToList()
                                If listValuateE1.Any() Then
                                    listValuateE1.ForEach(Sub(m) m.MajorName = majorModel.Major.Name)
                                    result.AddRange(listValuateE1)
                                    listScoreE1.AddRange(listValuateE1.Select(Function(m) m.Score).ToList())
                                End If
                            End If

                            If viewModel.E2 IsNot Nothing Then
                                Dim listValuateE2 = listEvaluated.Where(Function(m) m.SkillMapSkillId = skillModel.Id AndAlso m.CareerPathId = viewModel.E2.CareerPathId AndAlso Not careerPathId.Contains(m.CareerPathId)).ToList()
                                If listValuateE2.Any() Then
                                    listValuateE2.ForEach(Sub(m) m.MajorName = majorModel.Major.Name)
                                    result.AddRange(listValuateE2)
                                    listScoreE2.AddRange(listValuateE2.Select(Function(m) m.Score).ToList())
                                End If
                            End If
                        Next
                    Next
                Next
                majorId = majorModel.Major.SkillMapPreferencesId
            Next
            If listScoreE1.Any Then
                listFinalScoreE1.Add(Math.Round(listScoreE1.Average(), 2))
            End If
            If listScoreE2.Any Then
                listFinalScoreE2.Add(Math.Round(listScoreE2.Average(), 2))
            End If
        End If

        If result.Any() Then
            Dim resultScore = From evaluate In result
                              Group evaluate By evaluate.MajorName Into Group
                              Select New With {
                                            Group.First().MajorName,
                                            .AverageScore = Math.Round(Group.Average(Function(x) x.Score), 2)
                                          }

            For Each item In resultScore
                listScore.Add(item.AverageScore)
                listMajorName.Add(item.MajorName)
            Next
        End If

        If listFinalScoreE1.Any() Then
            viewModel.E1.スキルマップ_ウエイト点数 = Math.Round(listFinalScoreE1.Average(), 2)
            listScoreF.Add(viewModel.E1.スキルマップ_ウエイト点数)
        End If

        If numOfEvaluate = 2 Then
            If listFinalScoreE2.Any() Then
                If listMajorName.Any() AndAlso listScore.Any() Then
                    viewModel.SkillMapName = String.Join(",", listMajorName)
                    viewModel.SkillMapRank = String.Join(",", listScore)
                End If

                viewModel.E2.スキルマップ_ウエイト点数 = Math.Round(listFinalScoreE2.Average(), 2)
                listScoreF.Add(viewModel.E2.スキルマップ_ウエイト点数)

                If listScoreF.Any() Then
                    viewModel.F.スキルマップ_ウエイト点数 = Math.Round(listScoreF.Average(), 2)
                End If
            End If

            Return viewModel
        End If

        If listMajorName.Any() AndAlso listScore.Any() Then
            viewModel.SkillMapName = String.Join(",", listMajorName)
            viewModel.SkillMapRank = String.Join(",", listScore)
        End If

        If listFinalScoreE2.Any() Then
            viewModel.E2.スキルマップ_ウエイト点数 = Math.Round(listFinalScoreE2.Average(), 2)
            listScoreF.Add(viewModel.E2.スキルマップ_ウエイト点数)
        End If

        If listScoreF.Any() Then
            viewModel.F.スキルマップ_ウエイト点数 = Math.Round(listScoreF.Average(), 2)
        End If

        Return viewModel
    End Function

    Public Async Function GetListEvaluatedAsync(corpSEQ As Integer, evaluatedId As Integer, listCareerPathId As List(Of Integer)) As Task(Of List(Of EvaluateDetailModel))
        Dim listEvaluateDetail = Await skillMapSQL.ListEvaluateDetailAsync(corpSEQ, evaluatedId, listCareerPathId)
        Return listEvaluateDetail
    End Function

    Public Async Function IsCompletedAssessmentSkillMap(careerPathId As Integer, skillMapId As Integer, userSEQ As Integer) As Task(Of Boolean)
        Dim corpId = HttpContext.Current.User.Identity.GetCorpId
        Dim evaluates = Await skillMapSQL.ListEvaluateAsync(corpId, userSEQ, skillMapId, careerPathId)
        For Each evaluate In evaluates
            If evaluate Is Nothing Then Continue For
            If evaluate.Status <> EvaluateStatus.Approve Then
                Return False
            End If
        Next
        Return True
    End Function
End Class