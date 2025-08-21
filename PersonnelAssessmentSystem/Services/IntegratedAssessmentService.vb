Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.Exception
Imports log4net
Imports Microsoft.AspNet.Identity
Imports System.Data.Entity
Imports PersonnelAssessmentSystem.CompetencySQL
Imports PersonnelAssessmentSystem.CoreValueEvaluationSQL
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.EmployeeSQL
Imports Microsoft.Ajax.Utilities
Imports PersonnelAssessmentSystem.IntegratedAssessmentSQL
Imports Org.BouncyCastle.Asn1

Public Class IntegratedAssessmentService
    Private ReadOnly logger As ILog = LogManager.GetLogger("IntegratedAssessmentService")
    Private ReadOnly integratedAssessmentSQL As IntegratedAssessmentSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly competencySQL As CompetencySQL
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly skillMapService As SkillMapService

    Sub New(db)
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        integratedAssessmentSQL = New IntegratedAssessmentSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        userSQL = New UserSQL(db)
        employeeSQL = New EmployeeSQL(db)
        competencySQL = New CompetencySQL(db)
        skillMapService = New SkillMapService(db)
    End Sub

    ' [get] 総合評価
    Public Async Function GetAssessmentAsync(year As Integer, userSEQ As Integer, isEdit As Boolean) As Task(Of IntegratedAssessmentPageViewModel)
        ' 権限チェック
        ' 下記の条件を満たした場合に取得可能
        ' - 本人
        ' - 一次評価者に指定されている場合(評価が2回ある場合があるその場合はどちらかに指定されていた場合)
        ' - 二次評価者に指定されている場合(評価が2回ある場合があるその場合はどちらかに指定されていた場合)

        Dim assessmentAggregateModelList = Await integratedAssessmentSQL.GetAssessmentAggregateModelFromUserSEQAndYearAsync(userSEQ, year)
        Dim secondEvaluatorIds = assessmentAggregateModelList.Select(Function(m) m.A.二次評価者SEQ).ToList
        Dim firstEvaluatorIds = assessmentAggregateModelList.Select(Function(m) m.A.一次評価者SEQ).ToList

        Dim loginUserId = HttpContext.Current.User.Identity.GetUserId
        Dim isSecondaryEvaluator = False
        If secondEvaluatorIds.Count <> 0 And secondEvaluatorIds.Contains(loginUserId) Then
            isSecondaryEvaluator = True
        End If

        Dim isFirstEvaluator = False
        If firstEvaluatorIds.Count <> 0 And firstEvaluatorIds.Contains(loginUserId) Then
            isFirstEvaluator = True
        End If

        If Not (PolicyUtil.IsSameUser(userSEQ) Or isSecondaryEvaluator Or isFirstEvaluator) Then
            Throw New ErrorPageException("権限がありません")
        End If

        Dim v = Await integratedAssessmentSQL.GetAssessmentAsync(year, userSEQ, isEdit)

        Return v
    End Function

    ' [update] 保存、決定
    Public Async Function DecisionAndSaveAsync(assessmentEmployeeId As Integer, viewModel As AnnualIntegratedAssessmentEditViewModel) As Task(Of IntegratedAssessmentSQL.AssessmentModel)
        ' 権限チェック
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanSameUser(a.二次評価者SEQ)

        Dim v1 = Await integratedAssessmentSQL.DecisionAsync(assessmentEmployeeId)
        Dim v2 = Await integratedAssessmentSQL.SaveAsync(v1.Year, v1.UserSEQ, viewModel)

        Return v2
    End Function

    ' [update] 保存
    Public Async Function SaveAsync(year As Integer, userSEQ As Integer, viewModel As AnnualIntegratedAssessmentEditViewModel) As Task(Of IntegratedAssessmentSQL.AssessmentModel)
        ' 権限チェック
        ' - 二次評価者に指定されている場合(評価が2回ある場合があるその場合はどちらかに指定されていた場合)
        Dim assessmentAggregateModelList = Await integratedAssessmentSQL.GetAssessmentAggregateModelFromUserSEQAndYearAsync(userSEQ, year)
        Dim secondEvaluatorIds = assessmentAggregateModelList.Select(Function(m) m.A.二次評価者SEQ).ToList

        If secondEvaluatorIds.Count = 0 Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If

        Dim loginUserId = HttpContext.Current.User.Identity.GetUserId
        If Not secondEvaluatorIds.Contains(loginUserId) Then
            Throw New ResourceNotFoundException("権限がありません。")
        End If

        Dim v = Await integratedAssessmentSQL.SaveAsync(year, userSEQ, viewModel)
        Return v
    End Function

    ' [update] 決定
    Public Async Function DecisionAsync(assessmentEmployeeId As Integer) As Task(Of IntegratedAssessmentSQL.AssessmentModel)
        ' 権限チェック
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanSameUser(a.二次評価者SEQ)

        Dim v = Await integratedAssessmentSQL.DecisionAsync(assessmentEmployeeId)
        Return v
    End Function

    ' [update] 公開
    Public Async Function OpenAsync(assessmentEmployeeId As Integer) As Task(Of IntegratedAssessmentSQL.AssessmentModel)
        ' 権限チェック
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanSameUser(a.二次評価者SEQ)

        Dim v = Await integratedAssessmentSQL.OpenAsync(assessmentEmployeeId)
        Return v
    End Function

    Public Async Function GetAllAssessmentAsync(userSEQ As Integer, corpSEQ As Integer, Optional year As Integer? = Nothing, Optional viewModels As AllIntegratedAssessmentPageViewModel = Nothing) As Task(Of AllIntegratedAssessmentPageViewModel)
        Dim v = Await integratedAssessmentSQL.GetAllAssessmentAsync(userSEQ, corpSEQ, False, year)
        Dim listEmployee = Await employeeSQL.ListEmployeesAsync(corpSEQ, True, withRetired:=True)

        If v.AllAssessment.Count > 0 Then
            For Each item In v.AllAssessment
                If listEmployee.Any() Then
                    Dim userInList = listEmployee.Find(Function(u) u.UserSEQ = item.UserSEQ)
                    If userInList IsNot Nothing Then
                        item.社員番号 = userInList.社員番号
                        item.役職 = userInList.役職
                        item.氏名 = FormatUtil.UserName(userInList)
                        item.所属部署 = userInList.部署
                    End If
                End If
            Next
        End If

        If viewModels IsNot Nothing Then
            If Not String.IsNullOrEmpty(viewModels.FilterName) Then
                v.FilterName = viewModels.FilterName
                v.AllAssessment = v.AllAssessment.Where(Function(m) m.氏名 IsNot Nothing AndAlso m.氏名.Contains(viewModels.FilterName)).ToList()
            End If
            If Not String.IsNullOrEmpty(viewModels.FilterDepart) Then
                v.FilterDepart = viewModels.FilterDepart
                v.AllAssessment = v.AllAssessment.Where(Function(m) m.所属部署 IsNot Nothing AndAlso m.所属部署.Contains(viewModels.FilterDepart)).ToList()
            End If
            If Not String.IsNullOrEmpty(viewModels.FilterPosition) Then
                v.FilterPosition = viewModels.FilterPosition
                v.AllAssessment = v.AllAssessment.Where(Function(m) m.役職 IsNot Nothing AndAlso m.役職.Contains(viewModels.FilterPosition)).ToList()
            End If
            If Not String.IsNullOrEmpty(viewModels.FilterPeriod) Then
                v.FilterPeriod = viewModels.FilterPeriod
                v.AllAssessment = v.AllAssessment.Where(Function(m) m.Period IsNot Nothing AndAlso m.Period.Contains(viewModels.FilterPeriod)).ToList()
            End If
            If Not String.IsNullOrEmpty(viewModels.FilterCurrentStage) Then
                v.FilterCurrentStage = viewModels.FilterCurrentStage
                v.AllAssessment = v.AllAssessment.Where(Function(m) m.期初ステージ IsNot Nothing AndAlso m.期初ステージ.Equals(CInt(viewModels.FilterCurrentStage))).ToList()
            End If
            If Not String.IsNullOrEmpty(viewModels.FilterNextStage) Then
                v.FilterNextStage = viewModels.FilterNextStage
                v.AllAssessment = v.AllAssessment.Where(Function(m) m.来期ステージ IsNot Nothing AndAlso m.来期ステージ.Equals(CInt(viewModels.FilterNextStage))).ToList()
            End If

            If viewModels.SortFields.Count > 0 Then
                v.SortFields = viewModels.SortFields
                For i As Integer = 0 To viewModels.SortFields.Count - 1
                    Select Case viewModels.SortFields(i)
                        Case "社員番号"
                            v.AllAssessment = If(viewModels.SortOrders(i).ToLower() = "desc",
                             v.AllAssessment.OrderByDescending(Function(m) m.社員番号).ToList(),
                             v.AllAssessment.OrderBy(Function(m) m.社員番号).ToList())
                        Case "氏名"
                            v.AllAssessment = If(viewModels.SortOrders(i).ToLower() = "desc",
                             v.AllAssessment.OrderByDescending(Function(m) m.氏名).ToList(),
                             v.AllAssessment.OrderBy(Function(m) m.氏名).ToList())
                        Case "所属部署"
                            v.AllAssessment = If(viewModels.SortOrders(i).ToLower() = "desc",
                             v.AllAssessment.OrderByDescending(Function(m) m.所属部署).ToList(),
                             v.AllAssessment.OrderBy(Function(m) m.所属部署).ToList())
                        Case "役職"
                            v.AllAssessment = If(viewModels.SortOrders(i).ToLower() = "desc",
                             v.AllAssessment.OrderByDescending(Function(m) m.役職).ToList(),
                             v.AllAssessment.OrderBy(Function(m) m.役職).ToList())
                        Case "期"
                            v.AllAssessment = If(viewModels.SortOrders(i).ToLower() = "desc",
                             v.AllAssessment.OrderByDescending(Function(m) m.Period).ToList(),
                             v.AllAssessment.OrderBy(Function(m) m.Period).ToList())
                        Case "ステージ（ランク）"
                            v.AllAssessment = If(viewModels.SortOrders(i).ToLower() = "desc",
                             v.AllAssessment.OrderByDescending(Function(m) m.期初ランク).ToList(),
                             v.AllAssessment.OrderBy(Function(m) m.期初ランク).ToList())
                        Case "次期ステージ（ランク）"
                            v.AllAssessment = If(viewModels.SortOrders(i).ToLower() = "desc",
                             v.AllAssessment.OrderByDescending(Function(m) m.来期ランク).ToList(),
                             v.AllAssessment.OrderBy(Function(m) m.来期ランク).ToList())
                    End Select
                Next
            End If
        End If

        Return v
    End Function

    ' [get] 総合評価
    Public Async Function GetAssessmentDetailAsync(year As Integer, userSEQ As Integer, isEdit As Boolean) As Task(Of IntegratedAssessmentPageViewModel)
        ' 権限チェック
        ' 下記の条件を満たした場合に取得可能
        ' - ステージ && 評価結果
        If Not PolicyUtil.IsEvaluationPermission() OrElse Not PolicyUtil.IsStagePermission() Then
            Throw New ErrorPageException("権限がありません")
        End If

        Dim v = Await integratedAssessmentSQL.GetAssessmentAsync(year, userSEQ, isEdit)

        Return v
    End Function

    Public Async Function GetAllAssessmentByUserAsync(userSEQ As Integer) As Task(Of List(Of IntegratedAssessmentPageViewModel))
        Dim listAssessments = Await integratedAssessmentSQL.GetAllAssessmentByUserSEQAsync(userSEQ)
        Dim corpId = HttpContext.Current.User.Identity.GetCorpId()
        Dim listYear = listAssessments.Select(Function(m) m.Year).Distinct().OrderByDescending(Function(m) m).ToList()
        Dim v = New List(Of IntegratedAssessmentPageViewModel)

        If listAssessments.Any() Then
            For Each iyear In listYear
                Dim result = Await integratedAssessmentSQL.GetAssessmentAsync(iyear, userSEQ, False)
                v.Add(result)
            Next
        End If

        Dim listCareerPathId As New List(Of Integer)
        Dim listAssessmentEmployeeId As New List(Of Integer)
        For Each item In v
            If item.E1 IsNot Nothing Then
                listAssessmentEmployeeId.Add(item.E1.AssessmentEmployeeId)
                listCareerPathId.Add(item.E1.CareerPathId)
            End If
            If item.E2 IsNot Nothing Then
                listAssessmentEmployeeId.Add(item.E2.AssessmentEmployeeId)
                listCareerPathId.Add(item.E2.CareerPathId)
            End If
        Next

        Dim skillMapEvaluate = Await skillMapService.GetListEvaluatedAsync(corpId, userSEQ, listCareerPathId)
        Dim competenciesDb = Await competencySQL.ListCompetencyWithListAssessmentIdDbAsync(listAssessmentEmployeeId)
        Dim listCoreValues = Await coreValueEvaluationSQL.ListCoreValueWithListAssessmentId(listAssessmentEmployeeId)
        Dim listGrade = Await integratedAssessmentSQL.GetAllGradeByCareerPathIdAsync(listCareerPathId)
        Dim sectionEmployee = New EmployeeListTmpViewModel()
        If v.FirstOrDefault() IsNot Nothing AndAlso v(0).E1 IsNot Nothing Then
            sectionEmployee = Await employeeSQL.GetPositionAndSectionByUserIdAsync(corpId, v(0).E1.役職Id, v(0).E1.部署Id)
        End If

        For Each item In v
            Dim grades = New List(Of ListGradeModel)
            Dim mbo1Percent = Nothing
            Dim mbo2Percent = Nothing
            Dim compPercent = Nothing
            Dim corePercent = Nothing
            Dim average = Nothing
            If item.E1 IsNot Nothing Then
                grades = listGrade.Where(Function(m) m.キャリアパスId = item.E1.CareerPathId).ToList()
                item.E1.所属部署 = If(sectionEmployee.部署.IsNullOrWhiteSpace(), "-", sectionEmployee.部署)
                item.E1.役職 = If(sectionEmployee.役職.IsNullOrWhiteSpace(), "-", sectionEmployee.役職)
                average = 1
                mbo1Percent = item.E1.目標管理_上期ウエイト
                mbo2Percent = item.E1.目標管理_下期ウエイト
                compPercent = item.E1.コンピテンシー_ウエイト
                corePercent = item.E1.コアバリュー_ウエイト
            Else
                grades = listGrade.Where(Function(m) m.キャリアパスId = item.E2.CareerPathId).ToList()
                item.E2.所属部署 = If(sectionEmployee.部署.IsNullOrWhiteSpace(), "-", sectionEmployee.部署)
                item.E2.役職 = If(sectionEmployee.役職.IsNullOrWhiteSpace(), "-", sectionEmployee.役職)
                average += 1
                mbo1Percent += item.E2.目標管理_上期ウエイト
                mbo2Percent += item.E2.目標管理_下期ウエイト
                compPercent += item.E2.コンピテンシー_ウエイト
                corePercent += item.E2.コアバリュー_ウエイト
            End If
            If skillMapEvaluate.Any() Then
                Await skillMapService.GetListSkillIdAsync(skillMapEvaluate, item)
            End If
            If mbo1Percent IsNot Nothing Then
                mbo1Percent = CalcUtil.RoundScore(mbo1Percent / average) / 100
            End If

            If mbo2Percent IsNot Nothing Then
                mbo2Percent = CalcUtil.RoundScore(mbo2Percent / average) / 100
            End If

            If compPercent IsNot Nothing Then
                compPercent = CalcUtil.RoundScore(compPercent / average) / 100
            End If

            If corePercent IsNot Nothing Then
                corePercent = CalcUtil.RoundScore(corePercent / average) / 100
            End If
            If grades.Any() Then
                item.F.目標管理_上期最終評価 = If(item.F.目標管理_上期ウエイト点数 = 0, "-", integratedAssessmentSQL.ScoreToGradeName(grades, item.F.目標管理_上期ウエイト点数 / mbo1Percent))
                item.F.目標管理_下期最終評価 = If(item.F.目標管理_下期ウエイト点数 = 0, "-", integratedAssessmentSQL.ScoreToGradeName(grades, item.F.目標管理_下期ウエイト点数 / mbo2Percent))
                item.F.コンピテンシー_最終評価 = If(item.F.コンピテンシー_ウエイト点数 = 0 OrElse Not item.F.コンピテンシー評価公開, "-", integratedAssessmentSQL.ScoreToGradeName(grades, item.F.コンピテンシー_ウエイト点数 / compPercent))
                item.F.コアバリュー_最終評価 = If(item.F.コアバリュー_ウエイト点数 = 0 OrElse Not item.F.コアバリュー評価公開, "-", integratedAssessmentSQL.ScoreToGradeName(grades, item.F.コアバリュー_ウエイト点数 / corePercent))
            End If
            item = CalcSummaryCompetencies(item, competenciesDb)
            item = CalcSummaryCoreValue(item, listCoreValues)
        Next

        Return v
    End Function

    Private Function CalcSummaryCompetencies(assessmentViewModel As IntegratedAssessmentPageViewModel, competencies As List(Of CompetencyListTmpViewModel)) As IntegratedAssessmentPageViewModel
        Dim average As New List(Of Decimal)
        Dim competencyName As New HashSet(Of String)
        Dim listName = competencies.Select(Function(m) m.コンピテンシー項目名).Distinct().OrderBy(Function(m) m).ToList()

        If assessmentViewModel.E1 IsNot Nothing Then
            Dim competencyE1 = competencies.Where(Function(m) m.年度評価個人設定Id = assessmentViewModel.E1.AssessmentEmployeeId AndAlso m.年度 = assessmentViewModel.Year).ToList()
            For Each name In listName
                Dim total = 0
                Dim countAverage = 0

                If competencyE1.Any() Then
                    Dim compE1 = competencyE1.Where(Function(m) m.コンピテンシー項目名 = name).ToList()

                    For Each item In compE1
                        total += item.一次評価者評価グレード01 + item.一次評価者評価グレード02 + item.一次評価者評価グレード03 + item.一次評価者評価グレード04 + item.一次評価者評価グレード05 +
                             item.二次評価者評価グレード01 + item.二次評価者評価グレード02 + item.二次評価者評価グレード03 + item.二次評価者評価グレード04 + item.二次評価者評価グレード05
                        competencyName.Add(item.コンピテンシー項目名)
                    Next
                    countAverage += 10
                End If
                If assessmentViewModel.E2 IsNot Nothing Then
                    Dim competencyE2 = competencies.Where(Function(m) m.年度評価個人設定Id = assessmentViewModel.E2.AssessmentEmployeeId AndAlso m.年度 = assessmentViewModel.Year).ToList()
                    If competencyE2.Any() Then
                        Dim compE2 = competencyE2.Where(Function(m) m.コンピテンシー項目名 = name).ToList()
                        For Each item In compE2
                            total += item.一次評価者評価グレード01 + item.一次評価者評価グレード02 + item.一次評価者評価グレード03 + item.一次評価者評価グレード04 + item.一次評価者評価グレード05 +
                                 item.二次評価者評価グレード01 + item.二次評価者評価グレード02 + item.二次評価者評価グレード03 + item.二次評価者評価グレード04 + item.二次評価者評価グレード05
                            competencyName.Add(item.コンピテンシー項目名)
                        Next
                        countAverage += 10
                    End If
                End If
                If total <> 0 Then
                    average.Add(CalcUtil.RoundScore(total / countAverage))
                End If
            Next
        End If

        assessmentViewModel.CompetenciesName = String.Join(",", competencyName.ToList())
        assessmentViewModel.CompetenciesRank = String.Join(",", average)

        Return assessmentViewModel
    End Function

    Private Function CalcSummaryCoreValue(assessmentViewModel As IntegratedAssessmentPageViewModel, coreValue As List(Of CoreValueListTmpViewModel)) As IntegratedAssessmentPageViewModel
        Dim average As New List(Of Decimal)
        Dim coreValueName As New HashSet(Of String)
        Dim listName = coreValue.Select(Function(m) m.タイトル).Distinct().OrderBy(Function(m) m).ToList()

        If assessmentViewModel.E1 IsNot Nothing Then
            Dim coreValueE1 = coreValue.Where(Function(m) m.AssessmentEmployeeId = assessmentViewModel.E1.AssessmentEmployeeId AndAlso assessmentViewModel.Year = m.年度).ToList()
            For Each name In listName
                Dim total = 0
                Dim countAverage = 0

                If coreValueE1.Any() Then
                    Dim coreE1 = coreValueE1.Where(Function(m) m.タイトル = name).ToList()
                    If coreE1.Any() Then
                        total += coreE1.Sum(Function(m) m.評価)
                        coreValueName.Add(coreE1.Find(Function(m) m.タイトル IsNot Nothing).タイトル)
                        countAverage += coreE1.Count()
                    End If
                End If

                If assessmentViewModel.E2 IsNot Nothing Then
                    Dim coreValueE2 = coreValue.Where(Function(m) m.AssessmentEmployeeId = assessmentViewModel.E2.AssessmentEmployeeId AndAlso assessmentViewModel.Year = m.年度).ToList()
                    If coreValueE2.Any() Then
                        Dim coreE2 = coreValueE2.Where(Function(m) m.タイトル = name).ToList()
                        If coreE2.Any() Then
                            total += coreE2.Sum(Function(m) m.評価)
                            coreValueName.Add(coreE2.Find(Function(m) m.タイトル IsNot Nothing).タイトル)
                            countAverage += coreE2.Count()
                        End If
                    End If
                End If

                If total <> 0 Then
                    average.Add(CalcUtil.RoundScore(total / countAverage))
                End If
            Next
        End If

        assessmentViewModel.CoreValueName = String.Join(",", coreValueName.ToList())
        assessmentViewModel.CoreValueRank = String.Join(",", average)

        Return assessmentViewModel
    End Function
End Class
