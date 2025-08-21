Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.Exception
Imports log4net
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class ReviewerService
    Private ReadOnly logger As ILog = LogManager.GetLogger("ReviewerService")
    Private ReadOnly assessmentSQL As AssessmentSQL
    Private ReadOnly targetService As TargetService
    Private ReadOnly competencyService As CompetencyService
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly coreValueService As CoreValueService
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly loginUserSEQ As Integer
    Private ReadOnly status As Dictionary(Of Integer, AbstractReviewStatus)
    Private mapId2User As Dictionary(Of Integer, ApplicationUser)

    Sub New(db)
        assessmentSQL = New AssessmentSQL(db)
        targetService = New TargetService(db)
        competencyService = New CompetencyService(db)
        careerPathSQL = New CareerPathSQL(db)
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        coreValueService = New CoreValueService(db)
        userSQL = New UserSQL(db)
        loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        status = New Dictionary(Of Integer, AbstractReviewStatus)
    End Sub

    Private Function IsSelf(a As 年度評価個人設定) As Boolean
        If loginUserSEQ = a.評価対象者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsFirstEvaluator(a As 年度評価個人設定) As Boolean
        If loginUserSEQ = a.一次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsSecondEvaluator(a As 年度評価個人設定) As Boolean
        If loginUserSEQ = a.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    ' [get] レビュー一覧
    Public Async Function GetReviewerPageAsync(
        corpSEQ As Integer,
        year As Integer?,
        userSEQ As Integer,
        type As String
    ) As Task(Of ReviewerPageViewModel)
        ' 権限チェック
        PolicyUtil.CanSameUser(userSEQ)
        PolicyUtil.CanSameCorp(corpSEQ)

        mapId2User = Await userSQL.DictId2UserWithDeletedAsync(corpSEQ)

        year = Await GetYear(year, userSEQ)

        Dim mapSettingId2CoreValue = Await DictCoreValue(corpSEQ, year, userSEQ)

        Dim assessments = Await assessmentSQL.ListReviewAssessumentsAsync(corpSEQ, year, userSEQ)

        Dim 評価一覧 = GetAssessments(type, assessments, mapSettingId2CoreValue)

        Dim 年度一覧 = Await careerPathSQL.ListCareerPathYearOptionsAsync(corpSEQ)

        Dim StatusCollection = New List(Of SelectListItem) From {
            New SelectListItem With {
                .Text = "評価開始",
                .Value = 1
            }, New SelectListItem With {
                .Text = "評価する",
                .Value = 2
            }, New SelectListItem With {
                .Text = "評価確認",
                .Value = 3
            }, New SelectListItem With {
                .Text = "印刷可能なもの全て",
                .Value = 4
            }
        }

        Dim v = New ReviewerPageViewModel With {
            .Title = "",
            .評価一覧 = 評価一覧,
            .Year = year,
            .Type = type,
            .年度一覧 = 年度一覧,
            .StatusCollection = StatusCollection
        }

        Return v
    End Function

    Public Async Function GetReviewerAllPageAsync(
        corpSEQ As Integer,
        year As Integer?,
        userSEQ As Integer
    ) As Task(Of ReviewerEmployeePageViewModel)
        ' 権限チェック
        PolicyUtil.CanSameUser(userSEQ)
        PolicyUtil.CanSameCorp(corpSEQ)

        mapId2User = Await userSQL.DictId2UserWithDeletedAsync(corpSEQ)

        year = Await GetYear(year, userSEQ)

        Dim mapSettingId2CoreValue = Await DictCoreValue(corpSEQ, year, userSEQ)

        Dim assessments = Await assessmentSQL.ListReviewAssessumentsAsync(corpSEQ, year, userSEQ)

        Dim a1 = GetAssessments(G.REVIEW_TYPE_TARGET, assessments, mapSettingId2CoreValue)
        Dim a2 = GetAssessments(G.REVIEW_TYPE_COMPETENCY, assessments, mapSettingId2CoreValue)
        Dim a3 = GetAssessments(G.REVIEW_TYPE_COREVALUE, assessments, mapSettingId2CoreValue)
        Dim a4 = GetAssessments(G.REVIEW_TYPE_TOTAL, assessments, mapSettingId2CoreValue)

        Dim list = New List(Of ReviewViewModel)
        list.AddRange(a1)
        list.AddRange(a2)
        list.AddRange(a3)
        list.AddRange(a4)

        Dim mapEvaluation2Employee = New Dictionary(Of String, ReviewerEmployeeEvaluationViewModel)
        For Each item In list
            Dim key = String.Format("{0}-{1}-{2}", item.UserSEQ, item.年度, item.評価回数)
            If Not mapEvaluation2Employee.ContainsKey(key) Then
                mapEvaluation2Employee(key) = New ReviewerEmployeeEvaluationViewModel With {
                    .社員名 = item.社員名,
                    .コアバリュー = Nothing,
                    .コンピテンシー = Nothing,
                    .目標上期 = Nothing,
                    .目標下期 = Nothing,
                    .総合評価 = Nothing,
                    .評価回数 = item.評価回数,
                    .キャリアパスId = item.キャリアパスId
                }
            End If

            If item.Type = G.REVIEW_TYPE_TARGET Then
                If item.期 = G.HALF_FIRST Then
                    mapEvaluation2Employee(key).目標上期 = item
                ElseIf item.期 = G.HALF_SECOND Then
                    mapEvaluation2Employee(key).目標下期 = item
                End If
            ElseIf item.Type = G.REVIEW_TYPE_COMPETENCY Then
                mapEvaluation2Employee(key).コンピテンシー = item
            ElseIf item.Type = G.REVIEW_TYPE_COREVALUE Then
                mapEvaluation2Employee(key).コアバリュー = item
            ElseIf item.Type = G.REVIEW_TYPE_TOTAL Then
                mapEvaluation2Employee(key).総合評価 = item
            End If
        Next

        Dim mapId2CareerPath = New Dictionary(Of Integer, キャリアパス)
        Dim careerPaths = Await careerPathSQL.ListCareerPathsDbAsync(corpSEQ, year)
        For Each careerPath In careerPaths
            mapId2CareerPath(careerPath.Id) = careerPath
        Next

        Dim mapUserId2Employee = New Dictionary(Of Integer, ReviewerEmployeeViewModel)
        For Each e In mapEvaluation2Employee
            Dim keys() As String = e.Key.Split("-")
            Dim kUserSEQ = keys(0)

            If Not mapUserId2Employee.ContainsKeyNullable(kUserSEQ) Then
                mapUserId2Employee(kUserSEQ) = New ReviewerEmployeeViewModel With {
                    .社員名 = e.Value.社員名,
                    .評価回数 = e.Value.評価回数,
                    .評価一覧 = New List(Of ReviewerEmployeeEvaluationViewModel)
                }
            End If

            ' キャリアパス情報を付与する
            Dim evaluationWithCompetency = e.Value
            If mapId2CareerPath.ContainsKeyNullable(e.Value.キャリアパスId) Then
                Dim c = mapId2CareerPath(e.Value.キャリアパスId)
                evaluationWithCompetency.キャリアパス名 = c.キャリアパス名
                evaluationWithCompetency.コンピテンシー評価フラグ = c.コンピテンシー評価フラグ
                evaluationWithCompetency.コアバリュー評価フラグ = c.コアバリュー評価フラグ
                evaluationWithCompetency.目標達成を評価フラグ = c.目標達成を評価フラグ
                evaluationWithCompetency.目標管理評価回数 = c.目標管理評価回数
            End If

            mapUserId2Employee(kUserSEQ).評価一覧.Add(evaluationWithCompetency)
        Next

        Dim 評価一覧 = mapUserId2Employee.Values.ToList

        Dim 年度一覧 = Await careerPathSQL.ListCareerPathYearOptionsAsync(corpSEQ)

        Dim v = New ReviewerEmployeePageViewModel With {
            .Title = "",
            .評価一覧 = 評価一覧,
            .Year = year,
            .年度一覧 = 年度一覧
        }

        Return v
    End Function

    Private Async Function GetYear(year As Integer?, userSEQ As Integer) As Task(Of Integer)
        If year Is Nothing Then
            Dim user = Await userSQL.GetUserDbAsync(userSEQ)
            Dim 評価キャリアパスId = user.評価キャリアパスId
            If 評価キャリアパスId Is Nothing Then
                year = Now.Year
            Else
                year = (Await careerPathSQL.GetCareerPathDbAsync(評価キャリアパスId)).年度
            End If
        End If

        Return year
    End Function
    Private Async Function DictCoreValue(corpSEQ As Integer, year As Integer, userSEQ As Integer) As Task(Of Dictionary(Of Integer, コアバリュー評価))

        Dim coreValues = Await coreValueEvaluationSQL.ListCoreValues(corpSEQ, year, userSEQ)
        Dim mapSettingId2CoreValue = New Dictionary(Of Integer, コアバリュー評価)
        For Each coreValue In coreValues
            mapSettingId2CoreValue(coreValue.年度評価個人設定Id) = coreValue
        Next

        Return mapSettingId2CoreValue
    End Function

    Private Function GetAssessments(
        type As String,
        assessments As List(Of AssessmentSQL.ReviewAssessmentModel),
        mapSettingId2CoreValue As Dictionary(Of Integer, コアバリュー評価)
    ) As List(Of ReviewViewModel)

        Dim 評価一覧 = New List(Of ReviewViewModel)
        For Each assessment In assessments
            AppendReview(assessment, type, 評価一覧, mapSettingId2CoreValue)
        Next

        Return 評価一覧
    End Function

    Private Function IsDeletedUser(userSEQ As Integer) As Boolean
        If mapId2User.ContainsKeyNullable(userSEQ) Then
            Dim user = mapId2User(userSEQ)
            Return user.削除フラグ
        End If

        Return False
    End Function

    Private Function GetTargetReview(
        a As AssessmentSQL.ReviewAssessmentModel,
        half As Integer
    ) As ReviewViewModel
        Dim t = targetService.GetStatus(a.P, half)
        Dim s = status(t).GetStatus()
        If s Is Nothing Then
            Return Nothing
        End If

        Dim p = a.P.目標管理_上期進捗
        Dim open = a.P.目標管理_上期評価公開
        Dim title = "上期"
        If half = G.HALF_SECOND Then
            p = a.P.目標管理_下期進捗
            open = a.P.目標管理_下期評価公開
            title = "下期"
        End If

        Return New ReviewViewModel With {
            .社員名 = FormatUtil.UserName(a.A.評価対象者SEQ, mapId2User),
            .評価シート名 = String.Format("({0}) {1}回目 {2}", title, a.C.評価回数, a.C.キャリアパス名),
            .進捗 = s.進捗,
            .ボタン表示 = s.ボタン表示,
            .ボタンクラス = s.ボタンクラス,
            .アクション = "TargetSheet",
            .コントローラ = "Target",
            .パラメータ = New With {.i = a.A.Id, .h = half},
            .年度 = a.C.年度,
            .期 = half,
            .評価回数 = a.C.評価回数,
            .UserSEQ = a.A.評価対象者SEQ,
            .Type = G.REVIEW_TYPE_TARGET,
            .キャリアパスId = a.C.Id
        }

    End Function

    Private Function GetCompetencyReview(a As AssessmentSQL.ReviewAssessmentModel) As ReviewViewModel
        Dim c = competencyService.GetStatus(a.P)
        Dim s = status(c).GetStatus()
        If s Is Nothing Then
            Return Nothing
        End If

        Return New ReviewViewModel With {
            .社員名 = FormatUtil.UserName(a.A.評価対象者SEQ, mapId2User),
            .評価シート名 = String.Format("{0}回目 {1}", a.C.評価回数, a.C.キャリアパス名),
            .進捗 = s.進捗,
            .ボタン表示 = s.ボタン表示,
            .ボタンクラス = s.ボタンクラス,
            .アクション = "CompetencySheet",
            .コントローラ = "Competency",
            .パラメータ = New With {.i = a.A.Id},
            .年度 = a.C.年度,
            .評価回数 = a.C.評価回数,
            .UserSEQ = a.A.評価対象者SEQ,
            .Type = G.REVIEW_TYPE_COMPETENCY,
            .キャリアパスId = a.C.Id
        }

    End Function

    Private Function GetCoreValueReview(a As AssessmentSQL.ReviewAssessmentModel, coreValue As コアバリュー評価) As ReviewViewModel

        If Not a.C.コアバリュー評価フラグ Then
            Return Nothing
        End If

        Dim c = coreValueService.GetStatus(a.P)
        Dim s = status(c).GetStatus()
        If s Is Nothing Then
            Return Nothing
        End If

        If a.C.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            Return New ReviewViewModel With {
                .社員名 = FormatUtil.UserName(a.A.評価対象者SEQ, mapId2User),
                .評価シート名 = String.Format("{0}回目 {1}", a.C.評価回数, a.C.キャリアパス名),
                .進捗 = s.進捗,
                .ボタン表示 = s.ボタン表示,
                .ボタンクラス = s.ボタンクラス,
                .アクション = "CoreValueTotal",
                .コントローラ = "CoreValue",
                .パラメータ = New With {.assessmentEmployeeId = a.A.Id},
                .年度 = a.C.年度,
                .評価回数 = a.C.評価回数,
                .UserSEQ = a.A.評価対象者SEQ,
                .Type = G.REVIEW_TYPE_COREVALUE,
                .キャリアパスId = a.C.Id
            }
        ElseIf a.C.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            Return New ReviewViewModel With {
                .社員名 = FormatUtil.UserName(a.A.評価対象者SEQ, mapId2User),
                .評価シート名 = String.Format("{0}回目 {1}", a.C.評価回数, a.C.キャリアパス名),
                .進捗 = s.進捗,
                .ボタン表示 = s.ボタン表示,
                .ボタンクラス = s.ボタンクラス,
                .アクション = "CoreValueTotal",
                .コントローラ = "CoreValue",
                .パラメータ = New With {.assessmentEmployeeId = a.A.Id},
                .年度 = a.C.年度,
                .評価回数 = a.C.評価回数,
                .UserSEQ = a.A.評価対象者SEQ,
                .Type = G.REVIEW_TYPE_COREVALUE,
                .キャリアパスId = a.C.Id
            }
        End If

        Return Nothing
    End Function

    Private Function CanOpenTotalReview(a As AssessmentSQL.ReviewAssessmentModel) As Boolean
        ' 評価確認ボタンを表示する条件
        ' - 下期進捗: 09以上 かつ 公開状態
        ' - コンピテンシー: 09以上 かつ 公開状態
        ' - コアバリュー: 09以上 かつ 公開状態
        ' - 総合評価が公開されていない

        If a.C.目標達成を評価フラグ Then
            If a.P.目標管理_下期進捗 < TargetStatus._09_AssessmentEnd Or Not a.P.目標管理_下期評価公開 Then
                Return False
            End If
        End If

        If a.C.コンピテンシー評価フラグ Then
            If a.P.コンピテンシー進捗 < CompetencyStatus._09_AssessmentEnd Or Not a.P.コンピテンシー評価公開 Then
                Return False
            End If
        End If

        If a.C.コアバリュー評価フラグ Then
            If a.P.コアバリュー進捗 < CoreValueStatus._09_AssessmentEnd Or Not a.P.コアバリュー評価公開 Then
                Return False
            End If
        End If

        If a.P.総合評価公開 Then
            Return False
        End If

        Return True
    End Function

    Private Function CanCheckTotalReview(a As AssessmentSQL.ReviewAssessmentModel) As Boolean
        ' 評価確認ボタンを表示する条件
        ' 総合評価を決定しているけど、他の評価が公開されていない状態
        ' - 下期進捗: 09以上
        ' - コンピテンシー: 09以上
        ' - コアバリュー: 09以上
        ' - 総合評価が公開されていない
        If a.C.目標達成を評価フラグ Then
            If a.P.目標管理_下期進捗 < TargetStatus._09_AssessmentEnd Then
                Return False
            End If
        End If

        If a.C.コンピテンシー評価フラグ Then
            If a.P.コンピテンシー進捗 < CompetencyStatus._09_AssessmentEnd Then
                Return False
            End If
        End If

        If a.C.コアバリュー評価フラグ Then
            If a.P.コアバリュー進捗 < CoreValueStatus._09_AssessmentEnd Then
                Return False
            End If
        End If

        If a.P.総合評価公開 Then
            Return False
        End If

        Return True
    End Function

    Private Function CanDecisionTotalReview(a As AssessmentSQL.ReviewAssessmentModel) As Boolean
        ' 評価決定ボタンを表示する条件
        ' - 下期進捗: 8以上
        ' - コンピテンシー: 8以上
        ' - コアバリュー: 08以上
        ' - 総合評価が公開されていない
        If a.C.目標達成を評価フラグ Then
            If a.P.目標管理_下期進捗 < TargetStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If a.C.コンピテンシー評価フラグ Then
            If a.P.コンピテンシー進捗 < CompetencyStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If a.C.コアバリュー評価フラグ Then
            If a.P.コアバリュー進捗 < CoreValueStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If a.P.総合評価公開 Then
            Return False
        End If

        Return True
    End Function

    Private Function GetTotalReview(a As AssessmentSQL.ReviewAssessmentModel) As ReviewViewModel
        If IsSecondEvaluator(a.A) Then
            If CanOpenTotalReview(a) Then
                Dim r = New ReviewViewModel With {
                    .社員名 = FormatUtil.UserName(a.A.評価対象者SEQ, mapId2User),
                    .評価シート名 = String.Format("{0}回目 {1}", a.C.評価回数, a.C.キャリアパス名),
                    .進捗 = "評価確認",
                    .ボタン表示 = True,
                    .ボタンクラス = "blue",
                    .アクション = "Assessment",
                    .コントローラ = "IntegratedAssessment",
                    .パラメータ = New With {.year = a.C.年度, .userSEQ = a.A.評価対象者SEQ, .isEdit = True},
                    .年度 = a.C.年度,
                    .評価回数 = a.C.評価回数,
                    .UserSEQ = a.A.評価対象者SEQ,
                    .Type = G.REVIEW_TYPE_TOTAL,
                    .キャリアパスId = a.C.Id
                }
                Return r

            ElseIf CanCheckTotalReview(a) Then
                Dim r = New ReviewViewModel With {
                    .社員名 = FormatUtil.UserName(a.A.評価対象者SEQ, mapId2User),
                    .評価シート名 = String.Format("{0}回目 {1}", a.C.評価回数, a.C.キャリアパス名),
                    .進捗 = "評価確認",
                    .ボタン表示 = True,
                    .ボタンクラス = "blue",
                    .アクション = "Assessment",
                    .コントローラ = "IntegratedAssessment",
                    .パラメータ = New With {.year = a.C.年度, .userSEQ = a.A.評価対象者SEQ, .isEdit = True},
                    .年度 = a.C.年度,
                    .評価回数 = a.C.評価回数,
                    .UserSEQ = a.A.評価対象者SEQ,
                    .Type = G.REVIEW_TYPE_TOTAL,
                    .キャリアパスId = a.C.Id
                }
                Return r


            ElseIf CanDecisionTotalReview(a) Then
                Dim r = New ReviewViewModel With {
                    .社員名 = FormatUtil.UserName(a.A.評価対象者SEQ, mapId2User),
                    .評価シート名 = String.Format("{0}回目 {1}", a.C.評価回数, a.C.キャリアパス名),
                    .進捗 = "評価決定",
                    .ボタン表示 = True,
                    .ボタンクラス = "red",
                    .アクション = "Assessment",
                    .コントローラ = "IntegratedAssessment",
                    .パラメータ = New With {.year = a.C.年度, .userSEQ = a.A.評価対象者SEQ, .isEdit = True},
                    .年度 = a.C.年度,
                    .評価回数 = a.C.評価回数,
                    .UserSEQ = a.A.評価対象者SEQ,
                    .Type = G.REVIEW_TYPE_TOTAL,
                    .キャリアパスId = a.C.Id
                }
                Return r

            End If
        End If

        Return Nothing
    End Function

    Private Sub InitReview(a As AssessmentSQL.ReviewAssessmentModel, type As String)
        status.Clear()

        If type = G.REVIEW_TYPE_TARGET Or type = G.REVIEW_TYPE_COMPETENCY Then
            status(G.TARGET_STATUS_00_INIT) = New ReviewStatus00Init(a)
            status(G.TARGET_STATUS_01_PLAN) = New ReviewStatus01Plan(a)
            status(G.TARGET_STATUS_01_PLAN_REMAND) = New ReviewStatus01PlanRemand(a)
            status(G.TARGET_STATUS_02_PLAN_END) = New ReviewStatus02PlanEnd(a)
            status(G.TARGET_STATUS_02_PLAN_END_REMAND) = New ReviewStatus02PlanEndRemand(a)
            status(G.TARGET_STATUS_03_PLAN_APPROVAL_END01) = New ReviewStatus03PlanApprovalEnd01(a)
            status(G.TARGET_STATUS_04_PLAN_APPROVAL_END02) = New ReviewStatus04PlanApprovalEnd02(a)
            status(G.TARGET_STATUS_05_CHECK) = New ReviewStatus05Check(a)
            status(G.TARGET_STATUS_05_CHECK_REMAND) = New ReviewStatus05CheckRemand(a)
            status(G.TARGET_STATUS_06_CHECK_END) = New ReviewStatus06CheckEnd(a)
            status(G.TARGET_STATUS_06_CHECK_END_REMAND) = New ReviewStatus06CheckEndRemand(a)
            status(G.TARGET_STATUS_07_CHECK_APPROVAL_END01) = New ReviewStatus07CheckApprovalEnd01(a)
            status(G.TARGET_STATUS_08_CHECK_APPROVAL_END02) = New ReviewStatus08CheckApprovalEnd02(a)
            status(G.TARGET_STATUS_09_ASSESSMENT_END) = New ReviewStatus09AssessmentEnd(a)
            status(G.TARGET_STATUS_10_ASSESSMENT_OPEN) = New ReviewStatus10AssessmentOpen(a)
        ElseIf type = G.REVIEW_TYPE_COREVALUE Then
            status(G.COREVALUE_STATUS_05_CHECK) = New ReviewCoreValueStatus05Check(a)
            status(G.COREVALUE_STATUS_05_CHECK_REMAND) = New ReviewCoreValueStatus05CheckRemand(a)
            status(G.COREVALUE_STATUS_06_CHECK_END) = New ReviewCoreValueStatus06CheckEnd(a)
            status(G.COREVALUE_STATUS_06_CHECK_END_REMAND) = New ReviewCoreValueStatus06CheckEndRemand(a)
            status(G.COREVALUE_STATUS_07_CHECK_APPROVAL_END01) = New ReviewCoreValueStatus07CheckApprovalEnd01(a)
            status(G.COREVALUE_STATUS_08_CHECK_APPROVAL_END02) = New ReviewCoreValueStatus08CheckApprovalEnd02(a)
            status(G.COREVALUE_STATUS_09_ASSESSMENT_END) = New ReviewCoreValueStatus09AssessmentEnd(a)
            status(G.COREVALUE_STATUS_10_ASSESSMENT_OPEN) = New ReviewCoreValueStatus10AssessmentOpen(a)
        End If
    End Sub

    Private Sub AppendReview(
        a As AssessmentSQL.ReviewAssessmentModel,
        type As String,
        評価一覧 As List(Of ReviewViewModel),
        mapSettingId2CoreValue As Dictionary(Of Integer, コアバリュー評価)
    )
        InitReview(a, type)

        ' 削除されているユーザは表示しない
        If IsDeletedUser(a.A.評価対象者SEQ) Then
            Return
        End If

        If type = G.REVIEW_TYPE_TARGET Then
            Dim r1 = GetTargetReview(a, G.HALF_FIRST)
            If r1 IsNot Nothing Then
                評価一覧.Add(r1)
            End If

            Dim r2 = GetTargetReview(a, G.HALF_SECOND)
            If r2 IsNot Nothing Then
                評価一覧.Add(r2)
            End If

        ElseIf type = G.REVIEW_TYPE_COMPETENCY Then
            Dim r = GetCompetencyReview(a)
            If r IsNot Nothing Then
                評価一覧.Add(r)
            End If

        ElseIf type = G.REVIEW_TYPE_COREVALUE Then
            Dim coreValue = Nothing
            If mapSettingId2CoreValue.ContainsKeyNullable(a.A.Id) Then
                coreValue = mapSettingId2CoreValue(a.A.Id)
            End If
            Dim r = GetCoreValueReview(a, coreValue)
            If r IsNot Nothing Then
                評価一覧.Add(r)
            End If

        ElseIf type = G.REVIEW_TYPE_TOTAL Then
            Dim r = GetTotalReview(a)
            If r IsNot Nothing Then
                評価一覧.Add(r)
            End If

        Else
            Throw New ErrorPageException(String.Format("不正なタイプが指定されました {0}", type))
        End If
    End Sub
End Class
