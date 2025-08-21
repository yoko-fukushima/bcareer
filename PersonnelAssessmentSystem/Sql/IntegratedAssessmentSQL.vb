Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.Exception
Imports log4net
Imports System.Data.Entity

Public Class IntegratedAssessmentSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("IntegratedAssessmentSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly request As HttpContext
    Private ReadOnly targetSQL As TargetSQL
    Private ReadOnly competencySQL As CompetencySQL
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly targetGradeLib As TargetGradeLib
    Private ReadOnly competencyGradeLib As CompetencyGradeLib
    Private ReadOnly coreValueGradeLib As CoreValueGradeLib
    Private ReadOnly assessmentGradeLib As AssessmentGradeLib
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly paymentSQL As PaymentSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly integratedAssessmentQuerySQL As IntegratedAssessmentQuerySQL
    Private ReadOnly corpSQL As CorpSQL

    Public Class AssessmentModel
        Public Property Year As Integer
        Public Property UserSEQ As Integer
        Public Property コアバリュー設定 As Integer
        Public Property CareerPathId As Integer
    End Class

    Sub New(db As ApplicationDbContext, Optional request As HttpContext = Nothing)
        Me.db = db
        If request Is Nothing Then
            Me.request = HttpContext.Current
        Else
            Me.request = request
        End If
        targetSQL = New TargetSQL(db)
        competencySQL = New CompetencySQL(db)
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        targetGradeLib = New TargetGradeLib(db)
        competencyGradeLib = New CompetencyGradeLib(db)
        coreValueGradeLib = New CoreValueGradeLib(db)
        assessmentGradeLib = New AssessmentGradeLib(db)
        careerPathSQL = New CareerPathSQL(db)
        corpSQL = New CorpSQL(db)
        paymentSQL = New PaymentSQL(db)
        userSQL = New UserSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        integratedAssessmentQuerySQL = New IntegratedAssessmentQuerySQL(db)
    End Sub

    Public Class AssessmentAggregateModel
        Property C As キャリアパス
        Property A As 年度評価個人設定
        Property P As 年度評価個人進捗
    End Class

    Public Class ListGradeModel
        Public Property キャリアパスId As Integer
        Public Property 下限点数 As Decimal
        Public Property 名前 As String
    End Class

    ' [update] 総合評価 評価決定
    Public Async Function GetAssessmentAggregateModelFromUserSEQAndYearAsync(userSEQ As Integer, year As Integer) As Task(Of List(Of AssessmentAggregateModel))
        Dim assessmentsQuery = From a In db.年度評価個人設定
                               Join c In db.キャリアパス On a.キャリアパスId Equals c.Id
                               Join p In db.年度評価個人進捗 On a.Id Equals p.年度評価個人設定Id
                               Where c.年度 = year
                               Where a.評価対象者SEQ = userSEQ
                               Select New AssessmentAggregateModel With {
                                   .A = a,
                                   .C = c,
                                   .P = p
                               }

        Dim assessments = Await assessmentsQuery.ToListAsync

        Return assessments
    End Function

    ' [update] 総合評価 評価決定
    Public Async Function DecisionAsync(assessmentEmployeeId As Integer) As Task(Of AssessmentModel)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim p = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)

        If c.目標達成を評価フラグ Then
            If c.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                If p.目標管理_上期進捗 = TargetStatus._08_CheckApprovalEnd02 Then
                    p.目標管理_上期進捗 = TargetStatus._09_AssessmentEnd
                End If
            End If

            If p.目標管理_下期進捗 = TargetStatus._08_CheckApprovalEnd02 Then
                p.目標管理_下期進捗 = TargetStatus._09_AssessmentEnd
            End If
        End If

        If c.コンピテンシー評価フラグ Then
            p.コンピテンシー進捗 = CompetencyStatus._09_AssessmentEnd
        End If

        If c.コアバリュー評価フラグ Then
            p.コアバリュー進捗 = CoreValueStatus._09_AssessmentEnd
        End If

        Await db.SaveChangesAsync

        Dim v = New AssessmentModel With {
            .Year = c.年度,
            .UserSEQ = a.評価対象者SEQ
        }
        Return v
    End Function

    ' [update] 総合評価 評価公開
    Public Async Function OpenAsync(assessmentEmployeeId As Integer) As Task(Of AssessmentModel)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim p = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)

        p.総合評価公開 = True
        Await db.SaveChangesAsync

        Dim v = New AssessmentModel With {
            .Year = c.年度,
            .UserSEQ = a.評価対象者SEQ
        }
        Return v
    End Function

    Public Async Function SaveAsync(year As Integer, userSEQ As Integer, v As AnnualIntegratedAssessmentEditViewModel) As Task(Of AssessmentModel)

        Dim ia = Await integratedAssessmentQuerySQL.GetAssessmentDbAsync(year, userSEQ)

        ia.来期ステージ = v.来期ステージ
        ia.来期ランク = v.来期ランク
        ia.総合評価コメント = v.評価決定者コメント
        ia.IsEdit = True
        ia.更新日時 = ModelUpdateUtil.GetNowTime
        ia.更新者Id = ModelUpdateUtil.GetUserID

        Await db.SaveChangesAsync()

        Dim r = New AssessmentModel With {
            .Year = year,
            .UserSEQ = userSEQ
        }

        Return r
    End Function

    ' [get] 総合評価
    Public Async Function GetAssessmentAsync(year As Integer, userSEQ As Integer, isEdit As Boolean) As Task(Of IntegratedAssessmentPageViewModel)
        Dim assessments = Await GetAssessmentAggregateModelFromUserSEQAndYearAsync(userSEQ, year)

        Dim 総合評価1回目 As IntegratedAssessmentViewModel = Nothing
        Dim 総合評価2回目 As IntegratedAssessmentViewModel = Nothing

        Dim 評価回数 = 0
        Dim is1Phase = True
        For Each a In assessments
            評価回数 = a.C.評価回数

            If 評価回数 = 1 Then
                総合評価1回目 = Await GetAssessmentAsync(a.C, a.A, a.P, isEdit)
                is1Phase = If(a.C.評価回数設定 = 1, True, False)
            End If

            If 評価回数 = 2 Then
                総合評価2回目 = Await GetAssessmentAsync(a.C, a.A, a.P, isEdit)
                is1Phase = If(a.C.評価回数設定 = 1, True, False)
            End If

        Next

        Dim 総合評価最終 = Await GetFinalAssessmentAsync(year, userSEQ, 総合評価1回目, 総合評価2回目, 評価回数)

        Dim user = Await userSQL.GetUserDbAsync(userSEQ)
        Dim 評価対象者名 = FormatUtil.UserName(user)

        Dim 年度一覧 = Await careerPathSQL.ListCareerPathYearOptionsByUserSEQAsync(user.事業所SEQ, userSEQ)

        '会社情報
        Dim corp = Await corpSQL.GetCorpDbAsync(user.事業所SEQ)
        If 総合評価1回目 IsNot Nothing Then
            総合評価1回目.個人ランク表示フラグ = corp.個人ランク表示フラグ
        End If
        If 総合評価2回目 IsNot Nothing Then
            総合評価2回目.個人ランク表示フラグ = corp.個人ランク表示フラグ
        End If
        総合評価最終.個人ランク表示フラグ = corp.個人ランク表示フラグ

        Dim v = New IntegratedAssessmentPageViewModel With {
            .E1 = 総合評価1回目,
            .E2 = 総合評価2回目,
            .F = 総合評価最終,
            .Year = year,
            .UserSEQ = userSEQ,
            .評価対象者名 = 評価対象者名,
            .年度一覧 = 年度一覧,
            .Is1Phase = is1Phase,
            .IsEdit = isEdit
        }

        Return v

    End Function

    Public Async Function GetAssessmentAsync(
        c As キャリアパス,
        a As 年度評価個人設定,
        p As 年度評価個人進捗,
        isEdit As Boolean
    ) As Task(Of IntegratedAssessmentViewModel)

        ' 目標上期
        Dim 目標管理_上期評価グレード As EvaluationScoreGradeViewModel = Nothing
        Dim 目標管理_上期点数 As Decimal = 0
        Dim 目標管理_上期最終評価 = "-"
        Dim 目標管理_上期最終評価_1次 = "-"
        Dim 目標管理_上期最終評価_自己 = "-"
        If c.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT AndAlso c.目標達成を評価フラグ Then
            Try
                Await targetGradeLib.Init(c.Id, G.HALF_FIRST)
                Dim targetFirstGrades = Await targetSQL.GetTargetGradesAsync(a.Id, G.HALF_FIRST)
                目標管理_上期評価グレード = targetGradeLib.GetEvaluationGrade(targetFirstGrades.SecondGrades)
                目標管理_上期点数 = targetGradeLib.GetGradeScore(targetFirstGrades.SecondGrades)
                目標管理_上期最終評価 = 目標管理_上期評価グレード.名前
                目標管理_上期最終評価_1次 = targetGradeLib.GetEvaluationGrade(targetFirstGrades.FirstGrades).名前
                目標管理_上期最終評価_自己 = targetGradeLib.GetEvaluationGrade(targetFirstGrades.SelfGrades).名前
            Catch ex As ResourceNotFoundException
                ' 評価をしていない場合
            End Try
        End If

        ' 目標下期
        Dim 目標管理_下期評価グレード As EvaluationScoreGradeViewModel = Nothing
        Dim 目標管理_下期点数 As Decimal = 0
        Dim 目標管理_下期最終評価 = "-"
        Dim 目標管理_下期最終評価_1次 = "-"
        Dim 目標管理_下期最終評価_自己 = "-"
        If c.目標達成を評価フラグ Then
            Try
                Await targetGradeLib.Init(c.Id, G.HALF_SECOND)
                Dim targetSecondGrades = Await targetSQL.GetTargetGradesAsync(a.Id, G.HALF_SECOND)
                目標管理_下期評価グレード = targetGradeLib.GetEvaluationGrade(targetSecondGrades.SecondGrades)
                目標管理_下期点数 = targetGradeLib.GetGradeScore(targetSecondGrades.SecondGrades)
                目標管理_下期最終評価 = 目標管理_下期評価グレード.名前
                目標管理_下期最終評価_1次 = targetGradeLib.GetEvaluationGrade(targetSecondGrades.FirstGrades).名前
                目標管理_下期最終評価_自己 = targetGradeLib.GetEvaluationGrade(targetSecondGrades.SelfGrades).名前
            Catch ex As ResourceNotFoundException
                ' 評価をしていない場合
            End Try
        End If

        ' コンピテンシー
        Dim コンピテンシー_評価グレード As EvaluationScoreGradeViewModel = Nothing
        Dim コンピテンシー_点数 As Decimal = 0
        Dim コンピテンシー_最終評価 = "-"
        Dim コンピテンシー_最終評価_1次 = "-"
        Dim コンピテンシー_最終評価_自己 = "-"
        If c.コンピテンシー評価フラグ Then
            Try
                Await competencyGradeLib.Init(c.Id)
                Dim competencyGrades = Await competencySQL.GetCompetencyGradesWithoutEmpty(a.Id)
                コンピテンシー_評価グレード = competencyGradeLib.GetEvaluationGrade(competencyGrades.SecondGrades)
                コンピテンシー_点数 = competencyGradeLib.GetGradeScore(competencyGrades.SecondGrades)
                コンピテンシー_最終評価 = competencyGradeLib.GetGradeName(competencyGrades.SecondGrades).Name
                コンピテンシー_最終評価_1次 = competencyGradeLib.GetGradeName(competencyGrades.FirstGrades).Name
                コンピテンシー_最終評価_自己 = competencyGradeLib.GetGradeName(competencyGrades.SelfGrades).Name
            Catch ex As ResourceNotFoundException
                ' 評価をしていない場合
            End Try
        End If

        ' コアバリュー
        Dim コアバリュー_評価グレード As EvaluationScoreGradeViewModel = Nothing
        Dim コアバリュー_点数 As Decimal = 0
        Dim コアバリュー_最終評価 = "-"
        Dim コアバリュー_最終評価_自己 = "-"
        If c.コアバリュー評価フラグ Then
            Await coreValueGradeLib.Init(c.Id)

            ' コアバリュー_最終評価
            If c.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
                ' コアバリューが固定評価の場合
                Try
                    Dim coreValueGrades = Await GetCoreValueGradesFixedWithoutEmptyAsync(a.Id)
                    コアバリュー_評価グレード = coreValueGradeLib.GetEvaluationGrade(coreValueGrades)
                    コアバリュー_点数 = coreValueGradeLib.GetGradeScore(coreValueGrades)
                    コアバリュー_最終評価 = コアバリュー_評価グレード.名前
                Catch ex As ResourceNotFoundException
                    ' 2次評価者の評価が完了していない
                End Try
            Else
                ' コアバリューが360度評価の場合
                Dim coreValueGrades = Await GetCoreValue360GradesWithoutEmptyAsync(a.Id, c)
                コアバリュー_評価グレード = coreValueGradeLib.GetEvaluationGrade(coreValueGrades)
                コアバリュー_点数 = coreValueGradeLib.GetGradeScore(coreValueGrades)
                コアバリュー_最終評価 = コアバリュー_評価グレード.名前
            End If

            ' コアバリュー_最終評価_自己
            Try
                Dim coreValueSelfGrades = Await GetCoreValueGrades360WithoutEmptyAsync(a.Id, a.評価対象者SEQ)
                コアバリュー_最終評価_自己 = coreValueGradeLib.GetEvaluationGrade(coreValueSelfGrades).名前
            Catch ex As ResourceNotFoundException
                ' 評価対象者の評価が完了していない
            End Try
        End If

        Dim stage = Await careerPathSQL.GetCareerPathStageDbAsync(c.Id, a.期初ステージ)

        Dim assessmentModel = New AssessmentGradeModel With {
            .RT1 = 目標管理_上期点数,
            .RT2 = 目標管理_下期点数,
            .RCP = コンピテンシー_点数,
            .RCV = コアバリュー_点数,
            .T1 = 目標管理_上期評価グレード,
            .T2 = 目標管理_下期評価グレード,
            .CP = コンピテンシー_評価グレード,
            .CV = コアバリュー_評価グレード,
            .WT1 = stage.個人目標_上期_ウェイト,
            .WT2 = stage.個人目標_下期_ウェイト,
            .WCP = stage.コンピテンシー_ウェイト,
            .WCV = stage.コアバリュー_ウェイト,
            .IsCompetency = c.コンピテンシー評価フラグ,
            .IsCoreValue = c.コアバリュー評価フラグ,
            .IsGoal = c.目標達成を評価フラグ,
            .TargetEvaluationCount = c.目標管理評価回数
        }

        Await assessmentGradeLib.Init(c.Id)
        Dim 総合点 = assessmentGradeLib.GetGradeScore(assessmentModel)
        Dim 総合評価 = assessmentGradeLib.GetGradeName(assessmentModel)

        ' 評価公開ボタン
        Dim 評価公開ボタン = IsShowOpenButton(c, p, isEdit)

        ' 評価確定ボタン表示
        Dim 評価確定ボタン表示 = IsShowEndAssessment(c, p, isEdit)

        Dim v = New IntegratedAssessmentViewModel With {
            .目標管理_上期ウエイト = stage.個人目標_上期_ウェイト,
            .目標管理_下期ウエイト = stage.個人目標_下期_ウェイト,
            .コンピテンシー_ウエイト = stage.コンピテンシー_ウェイト,
            .コアバリュー_ウエイト = stage.コアバリュー_ウェイト,
            .年度 = c.年度,
            .評価回数 = c.評価回数,
            .コンピテンシー評価フラグ = c.コンピテンシー評価フラグ,
            .コアバリュー評価フラグ = c.コアバリュー評価フラグ,
            .目標達成を評価フラグ = c.目標達成を評価フラグ,
            .目標管理評価回数 = c.目標管理評価回数,
            .目標管理_上期評価公開 = p.目標管理_上期評価公開,
            .目標管理_下期評価公開 = p.目標管理_下期評価公開,
            .コンピテンシー評価公開 = p.コンピテンシー評価公開,
            .コアバリュー評価公開 = p.コアバリュー評価公開,
            .総合評価公開 = p.総合評価公開,
            .期初ランク = a.期初ランク,
            .期初ステージ名 = stage.ステージタイトル,
            .目標管理_上期点数 = assessmentGradeLib.GetScore(assessmentModel.T1, assessmentModel.RT1),
            .目標管理_下期点数 = assessmentGradeLib.GetScore(assessmentModel.T2, assessmentModel.RT2),
            .コンピテンシー_点数 = assessmentGradeLib.GetScore(assessmentModel.CP, assessmentModel.RCP),
            .コアバリュー_点数 = assessmentGradeLib.GetScore(assessmentModel.CV, assessmentModel.RCV),
            .目標管理_上期ウエイト点数 = assessmentGradeLib.GetScoreWithWeight(assessmentModel.T1, assessmentModel.WT1, assessmentModel.RT1),
            .目標管理_下期ウエイト点数 = assessmentGradeLib.GetScoreWithWeight(assessmentModel.T2, assessmentModel.WT2, assessmentModel.RT2),
            .コンピテンシー_ウエイト点数 = assessmentGradeLib.GetScoreWithWeight(assessmentModel.CP, assessmentModel.WCP, assessmentModel.RCP),
            .コアバリュー_ウエイト点数 = assessmentGradeLib.GetScoreWithWeight(assessmentModel.CV, assessmentModel.WCV, assessmentModel.RCV),
            .目標管理_上期最終評価 = 目標管理_上期最終評価,
            .目標管理_下期最終評価 = 目標管理_下期最終評価,
            .コンピテンシー_最終評価 = コンピテンシー_最終評価,
            .コアバリュー_最終評価 = コアバリュー_最終評価,
            .目標管理_上期最終評価_1次 = 目標管理_上期最終評価_1次,
            .目標管理_下期最終評価_1次 = 目標管理_下期最終評価_1次,
            .コンピテンシー_最終評価_1次 = コンピテンシー_最終評価_1次,
            .目標管理_上期最終評価_自己 = 目標管理_上期最終評価_自己,
            .目標管理_下期最終評価_自己 = 目標管理_下期最終評価_自己,
            .コンピテンシー_最終評価_自己 = コンピテンシー_最終評価_自己,
            .コアバリュー_最終評価_自己 = コアバリュー_最終評価_自己,
            .総合点 = 総合点,
            .総合評価 = 総合評価,
            .AssessmentEmployeeId = a.Id,
            .CareerPathId = c.Id,
            .UserSEQ = a.評価対象者SEQ,
            .期初ステージ = a.期初ステージ,
            .評価公開 = p.総合評価公開,
            .評価公開ボタン = 評価公開ボタン,
            .評価確定ボタン表示 = 評価確定ボタン表示,
            .AssessmentGradeModel = assessmentModel,
            .評価回数設定 = c.評価回数設定,
            .コアバリュー設定 = c.コアバリュー設定,
            .役職Id = a.役職Id,
            .部署Id = a.部署Id
        }

        Return v
    End Function

    Private Function IsShowEndAssessment(c As キャリアパス, p As 年度評価個人進捗, isEdit As Boolean) As Boolean
        If c.評価回数設定 = 1 Then
            Return IsShowEndAssessment1(c, p, isEdit)
        End If

        Return IsShowEndAssessment2(c, p, isEdit)
    End Function

    Private Function IsShowEndAssessment1(c As キャリアパス, p As 年度評価個人進捗, isEdit As Boolean) As Boolean
        If c.目標達成を評価フラグ Then
            If p.目標管理_下期進捗 <= TargetStatus._07_CheckApprovalEnd01 Then
                Return False
            End If
        End If

        If c.コンピテンシー評価フラグ Then
            If p.コンピテンシー進捗 <= CompetencyStatus._07_CheckApprovalEnd01 Then
                Return False
            End If
        End If

        If c.コアバリュー評価フラグ Then
            If p.コアバリュー進捗 <= CoreValueStatus._07_CheckApprovalEnd01 Then
                Return False
            End If
        End If

        If p.総合評価公開 Then
            Return False
        End If

        If Not isEdit Then
            Return False
        End If

        Return True
    End Function

    Private Function IsShowEndAssessment2(c As キャリアパス, p As 年度評価個人進捗, isEdit As Boolean) As Boolean
        If c.目標達成を評価フラグ Then
            If p.目標管理_下期進捗 <> TargetStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If c.コンピテンシー評価フラグ Then
            If p.コンピテンシー進捗 <> CompetencyStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If c.コアバリュー評価フラグ Then
            If p.コアバリュー進捗 <> CoreValueStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If p.総合評価公開 Then
            Return False
        End If

        If Not isEdit Then
            Return False
        End If

        Return True
    End Function



    Private Function IsShowOpenButton(c As キャリアパス, p As 年度評価個人進捗, isEdit As Boolean) As Boolean
        If c.目標達成を評価フラグ Then
            If Not p.目標管理_下期評価公開 Then
                Return False
            End If

            If p.目標管理_下期進捗 <= TargetStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If c.コンピテンシー評価フラグ Then
            If Not p.コンピテンシー評価公開 Then
                Return False
            End If

            If p.コンピテンシー進捗 <= CompetencyStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If c.コアバリュー評価フラグ Then
            If Not p.コアバリュー評価公開 Then
                Return False
            End If

            If p.コアバリュー進捗 <= CoreValueStatus._08_CheckApprovalEnd02 Then
                Return False
            End If
        End If

        If p.総合評価公開 Then
            Return False
        End If

        If Not isEdit Then
            Return False
        End If

        Return True
    End Function

    Private Async Function CreateAssessment(year As Integer, userSEQ As Integer) As Task(Of 年度総合評価)
        Dim user = Await userSQL.GetUserDbAsync(userSEQ)
        Dim a = db.年度総合評価.Add(New 年度総合評価 With {
            .年度 = year,
            .評価対象者SEQ = userSEQ,
            .事業所SEQ = user.事業所SEQ,
            .総合評価コメント = "",
            .IsEdit = False,
            .更新日時 = ModelUpdateUtil.GetNowTime,
            .更新者Id = ModelUpdateUtil.GetUserID
        })

        Await db.SaveChangesAsync()

        Return a
    End Function

    Private Sub SetCommonAssessment(v As AnnualIntegratedAssessmentViewModel, e As IntegratedAssessmentViewModel)
        v.期初ランク = e.期初ランク
        v.期初ステージ名 = e.期初ステージ名
        v.評価公開 = e.評価公開
        v.目標管理_上期評価公開 = e.目標管理_上期評価公開
        v.目標管理_下期評価公開 = e.目標管理_下期評価公開
        v.コンピテンシー評価公開 = e.コンピテンシー評価公開
        v.コアバリュー評価公開 = e.コアバリュー評価公開
        v.目標管理評価回数 = e.目標管理評価回数
        v.コンピテンシー評価フラグ = e.コンピテンシー評価フラグ
        v.コアバリュー評価フラグ = e.コアバリュー評価フラグ
        v.目標達成を評価フラグ = e.目標達成を評価フラグ
    End Sub

    Private Async Function SetEditAssessmentAsync(v As AnnualIntegratedAssessmentViewModel, CareerPathId As Integer, totalScore As Decimal, stageNo As Integer?, rank As Integer?) As Task
        Dim キャリアパス = Await careerPathSQL.GetCareerPathDbAsync(CareerPathId)
        v.Edit.ステージ一覧 = Await careerPathSQL.ListCareerPathStageOptionsAsync(CareerPathId, キャリアパス.ステージ数)

        If stageNo IsNot Nothing And rank IsNot Nothing Then
            Await assessmentGradeLib.Init(CareerPathId)
            Dim stageRank = assessmentGradeLib.GetRecmmend(totalScore, stageNo, rank)
            v.Edit.推奨来期ステージ名 = v.Edit.ステージ一覧(stageRank.StageNo - 1).Text
            v.Edit.推奨来期ランク = stageRank.Rank
        End If
        If v.Edit.来期ステージ IsNot Nothing Then
            v.Edit.来期ステージ名 = v.Edit.ステージ一覧(v.Edit.来期ステージ - 1).Text
        End If
    End Function

    Private Async Function GetFinalAssessmentAsync(
        year As Integer,
        userSEQ As Integer,
        e1 As IntegratedAssessmentViewModel,
        e2 As IntegratedAssessmentViewModel,
        count As Integer
    ) As Task(Of AnnualIntegratedAssessmentViewModel)

        Dim ia As 年度総合評価 = Nothing
        Try
            ia = Await integratedAssessmentQuerySQL.GetAssessmentDbAsync(year, userSEQ)
        Catch ex As ResourceNotFoundException
            ' 存在しない場合作成する
        End Try

        If ia Is Nothing Then
            ia = Await CreateAssessment(year, userSEQ)
        End If

        Dim e = New AnnualIntegratedAssessmentEditViewModel With {
            .推奨来期ランク = 1,
            .推奨来期ステージ名 = "",
            .来期ステージ = ia.来期ステージ,
            .来期ランク = ia.来期ランク,
            .来期ステージ名 = "",
            .評価決定者コメント = ia.総合評価コメント,
            .ステージ一覧 = New List(Of SelectListItem),
            .ランク一覧 = paymentSQL.ListRankOptions
        }

        Dim v = New AnnualIntegratedAssessmentViewModel With {
            .コンピテンシー評価フラグ = True,
            .コアバリュー評価フラグ = True,
            .目標達成を評価フラグ = True,
            .目標管理評価回数 = 1,
            .目標管理_上期評価公開 = False,
            .目標管理_下期評価公開 = False,
            .コンピテンシー評価公開 = False,
            .コアバリュー評価公開 = False,
            .期初ランク = 0,
            .期初ステージ名 = "-",
            .目標管理_上期ウエイト点数 = 0,
            .目標管理_上期ウエイト点数1 = 0,
            .目標管理_上期ウエイト点数2 = 0,
            .目標管理_下期ウエイト点数 = 0,
            .目標管理_下期ウエイト点数1 = 0,
            .目標管理_下期ウエイト点数2 = 0,
            .コンピテンシー_ウエイト点数 = 0,
            .コンピテンシー_ウエイト点数1 = 0,
            .コンピテンシー_ウエイト点数2 = 0,
            .コアバリュー_ウエイト点数 = 0,
            .コアバリュー_ウエイト点数1 = 0,
            .コアバリュー_ウエイト点数2 = 0,
            .目標管理_上期最終評価 = "-",
            .目標管理_下期最終評価 = "-",
            .コンピテンシー_最終評価 = "-",
            .コアバリュー_最終評価 = "-",
            .総合点 = 0,
            .総合点1 = 0,
            .総合点2 = 0,
            .総合評価 = "",
            .評価公開 = False,
            .Edit = e
        }

        If e1 Is Nothing And e2 Is Nothing Then
            ' 評価がされていない
            Return Nothing

        ElseIf e1 IsNot Nothing And e2 Is Nothing Then
            ' e1 のみ評価されている。
            SetCommonAssessment(v, e1)
            Await SetEditAssessmentAsync(v, e1.CareerPathId, e1.総合点, e1.期初ステージ, e1.期初ランク)

        ElseIf e1 Is Nothing And e2 IsNot Nothing Then
            ' e2 のみ評価されている。
            SetCommonAssessment(v, e2)
            Await SetEditAssessmentAsync(v, e2.CareerPathId, e2.総合点, e2.期初ステージ, e2.期初ランク)

        ElseIf e2 IsNot Nothing And e2 IsNot Nothing And count >= 2 Then
            ' e1 と e2 の評価されている。
            SetCommonAssessment(v, e2)

            Dim t1 As Decimal = e1.目標管理_上期ウエイト点数 + e2.目標管理_上期ウエイト点数
            Dim t2 As Decimal = e1.目標管理_下期ウエイト点数 + e2.目標管理_下期ウエイト点数
            Dim cp As Decimal = e1.コンピテンシー_ウエイト点数 + e2.コンピテンシー_ウエイト点数
            Dim cv As Decimal = e1.コアバリュー_ウエイト点数 + e2.コアバリュー_ウエイト点数

            t1 /= 2
            t2 /= 2
            cp /= 2
            cv /= 2

            v.目標管理_上期ウエイト点数 = t1
            v.目標管理_下期ウエイト点数 = t2
            v.コンピテンシー_ウエイト点数 = cp
            v.コアバリュー_ウエイト点数 = cv

            v.目標管理_上期ウエイト点数1 = e1.目標管理_上期ウエイト点数
            v.目標管理_下期ウエイト点数1 = e1.目標管理_下期ウエイト点数
            v.コンピテンシー_ウエイト点数1 = e1.コンピテンシー_ウエイト点数
            v.コアバリュー_ウエイト点数1 = e1.コアバリュー_ウエイト点数
            v.総合点1 = v.目標管理_上期ウエイト点数1 +
                v.目標管理_下期ウエイト点数1 +
                v.コンピテンシー_ウエイト点数1 +
                v.コアバリュー_ウエイト点数1

            v.目標管理_上期ウエイト点数2 = e2.目標管理_上期ウエイト点数
            v.目標管理_下期ウエイト点数2 = e2.目標管理_下期ウエイト点数
            v.コンピテンシー_ウエイト点数2 = e2.コンピテンシー_ウエイト点数
            v.コアバリュー_ウエイト点数2 = e2.コアバリュー_ウエイト点数
            v.総合点2 = v.目標管理_上期ウエイト点数2 +
                v.目標管理_下期ウエイト点数2 +
                v.コンピテンシー_ウエイト点数2 +
                v.コアバリュー_ウエイト点数2

            Await assessmentGradeLib.Init(e2.CareerPathId)
            v.総合点 = assessmentGradeLib.GetGradeScore(
                t1, t2, cp, cv,
                e2.目標管理評価回数,
                e2.コンピテンシー評価フラグ,
                e2.コアバリュー評価フラグ,
                e2.目標達成を評価フラグ)
            v.総合評価 = assessmentGradeLib.Score2GradeName(v.総合点)

            Await SetEditAssessmentAsync(v, e2.CareerPathId, v.総合点, e2.期初ステージ, e2.期初ランク)
        End If

        Return v
    End Function

    Private Async Function GetCoreValueGradesFixedWithoutEmptyAsync(assessmentEmployeeId As Integer) As Task(Of List(Of CoreValueGradeModel))
        Dim coreValues = Await coreValueEvaluationSQL.ListCoreValueFinalDetailsWithoutEmptyAsync(assessmentEmployeeId)
        Dim coreValueGrades = New List(Of CoreValueGradeModel)
        For Each coreValue In coreValues
            coreValueGrades.Add(New CoreValueGradeModel With {
                .No = coreValue.二次評価者評価
            })
        Next

        Return coreValueGrades
    End Function

    Private Async Function GetCoreValueGrades360WithoutEmptyAsync(assessmentEmployeeId As Integer, userSEQ As Integer) As Task(Of List(Of CoreValueGradeModel))
        Dim coreValueDb = Await coreValueEvaluationSQL.GetCoreValueDbAsync(assessmentEmployeeId, userSEQ)
        Dim coreValues = Await coreValueEvaluationSQL.ListCoreValueDetailsWithoutEmptyAsync(coreValueDb.Id)
        Dim coreValueGrades = New List(Of CoreValueGradeModel)
        For Each coreValue In coreValues
            coreValueGrades.Add(New CoreValueGradeModel With {
                .No = coreValue.評価
            })
        Next

        Return coreValueGrades
    End Function

    Private Async Function GetCoreValue360GradesWithoutEmptyAsync(assessmentEmployeeId As Integer, c As キャリアパス) As Task(Of List(Of CoreValueGradeModel))
        Dim coreValues = Await coreValueEvaluationSQL.ListCoreValue360DetailsWithoutEmptyAsync(assessmentEmployeeId, c)
        Dim coreValueGrades = New List(Of CoreValueGradeModel)
        For Each coreValue In coreValues
            coreValueGrades.Add(New CoreValueGradeModel With {
                .No = coreValue.評価
            })
        Next

        Return coreValueGrades
    End Function

    Public Async Function GetAllAssessmentAggregateModelFromUserSEQAndYearAsync(userSEQ As Integer, corpSEQ As Integer, Optional year As Integer? = Nothing) As Task(Of List(Of AssessmentAggregateModel))
        Dim assessmentsQuery = From a In db.年度評価個人設定
                               Join c In db.キャリアパス On a.キャリアパスId Equals c.Id
                               Join p In db.年度評価個人進捗 On a.Id Equals p.年度評価個人設定Id
                               Where c.年度 = year And a.評価対象者SEQ <> userSEQ And a.事業所SEQ = corpSEQ
                               Select New AssessmentAggregateModel With {
                                   .A = a,
                                   .C = c,
                                   .P = p
                               }

        Dim assessments = Await assessmentsQuery.OrderBy(Function(i) i.A.評価対象者SEQ).ThenBy(Function(m) m.C.評価回数).ToListAsync()

        Return assessments
    End Function

    Public Async Function GetAllAssessmentAsync(userSEQ As Integer, corpSEQ As Integer, isEdit As Boolean, Optional year As Integer? = Nothing) As Task(Of AllIntegratedAssessmentPageViewModel)
        Dim 年度一覧 = Await careerPathSQL.ListCareerPathYearOptionsAsync(corpSEQ)

        If year Is Nothing AndAlso 年度一覧 IsNot Nothing AndAlso 年度一覧.Count > 0 Then
            year = 年度一覧.Last(Function(i) i.Value).Value
        End If

        Dim assessments = Await GetAllAssessmentAggregateModelFromUserSEQAndYearAsync(userSEQ, corpSEQ, year)
        Dim allAssessments = New List(Of IntegratedAssessmentViewModel)()
        Dim overallEvaluation As 年度総合評価 = Nothing
        For Each a In assessments
            Dim assessment = Await GetAssessmentAsync(a.C, a.A, a.P, isEdit)
            If assessment.評価回数 <> 0 AndAlso year.HasValue Then
                Try
                    overallEvaluation = Await integratedAssessmentQuerySQL.GetAssessmentDbAsync(year, assessment.UserSEQ)
                Catch ex As ResourceNotFoundException
                    ' 存在しない場合作成する
                End Try
                If overallEvaluation IsNot Nothing Then
                    assessment.来期ランク = overallEvaluation.来期ランク
                    assessment.来期ステージ = overallEvaluation.来期ステージ
                End If
                If assessment.評価回数 = 1 Then
                    assessment.Period = "上期"
                Else
                    assessment.Period = "下期"
                End If
                If a.A.一次評価者SEQ = userSEQ Then
                    assessment.IsReviewer = True
                ElseIf a.A.二次評価者SEQ = userSEQ Then
                    assessment.IsReviewer = True
                Else
                    assessment.IsReviewer = False
                End If
                allAssessments.Add(assessment)
            End If
        Next

        Dim listAssessments = New AllIntegratedAssessmentPageViewModel With {
            .AllAssessment = allAssessments,
            .年度一覧 = 年度一覧,
            .Year = year
        }

        Return listAssessments
    End Function

    Public Async Function GetAllAssessmentByUserSEQAsync(userSEQ As Integer) As Task(Of List(Of AssessmentModel))
        Dim assessmentsQuery = From a In db.年度評価個人設定
                               Join c In db.キャリアパス On a.キャリアパスId Equals c.Id
                               Join p In db.年度評価個人進捗 On a.Id Equals p.年度評価個人設定Id
                               Where a.評価対象者SEQ = userSEQ
                               Select New AssessmentModel With {
                                   .Year = c.年度,
                                   .コアバリュー設定 = c.コアバリュー設定,
                                   .UserSEQ = a.評価対象者SEQ,
                                   .CareerPathId = c.Id
                               }

        Dim listAssessment = Await assessmentsQuery.ToListAsync()

        Return listAssessment
    End Function

    Public Async Function GetAllGradeByCareerPathIdAsync(listCareerPathId As List(Of Integer)) As Task(Of List(Of ListGradeModel))
        Dim query = From g In db.評価グレード総合
                    Where listCareerPathId.Contains(g.キャリアパスId)

        Dim result = Await query.ToListAsync()
        Dim listGrade = New List(Of ListGradeModel)
        For Each item In result
            listGrade.Add(New ListGradeModel With {
                .キャリアパスId = item.キャリアパスId,
                .下限点数 = item.下限点数,
                .名前 = item.名前
            })
        Next

        Return listGrade
    End Function

    Public Function ScoreToGradeName(listGrade As List(Of ListGradeModel), score As Decimal) As String
        Dim evaluationGradesCount = listGrade.Count
        Dim saveI As Integer = 0
        For i = 1 To evaluationGradesCount - 1
            If score >= listGrade(i).下限点数 Then
                saveI = i
            Else
                Continue For
            End If
        Next

        Dim gradeName = listGrade(saveI).名前

        Return gradeName
    End Function
End Class

