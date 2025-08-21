Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Transactions

Public Class AssessmentResultService
    Private ReadOnly logger As ILog = LogManager.GetLogger("AssessmentResultService")
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpSQL As CorpSQL
    Private ReadOnly integratedAssessmentSQL As IntegratedAssessmentSQL
    Private ReadOnly integratedAssessmentQuerySQL As IntegratedAssessmentQuerySQL
    Private ReadOnly paymentSQL As PaymentSQL
    Private ReadOnly paymentLib As PaymentLib

    Sub New(db)
        careerPathSQL = New CareerPathSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        userSQL = New UserSQL(db)
        corpSQL = New CorpSQL(db)
        integratedAssessmentSQL = New IntegratedAssessmentSQL(db)
        integratedAssessmentQuerySQL = New IntegratedAssessmentQuerySQL(db)
        paymentSQL = New PaymentSQL(db)
        paymentLib = New PaymentLib(db)
    End Sub

    Public Async Function GetBonusPDFAsync(assessmentEmployeeId As Integer) As Task(Of EvaluationResultBonusPDFViewModel)
        ' 総合評価回数が1回の場合

        ' 権限チェック
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanSameUser(setting.二次評価者SEQ)

        Dim corp = Await corpSQL.GetCorpDbAsync(setting.事業所SEQ)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)
        Dim stages = Await careerPathSQL.ListCareerPathStagesDbAsync(setting.キャリアパスId)
        Dim stage = stages.Find(Function(c) c.ステージコード = setting.期初ステージ)

        Dim ia = Await integratedAssessmentSQL.GetAssessmentAsync(careerPath, setting, progress, False)
        Dim user = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

        Dim 目標管理_上期_自己評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.目標管理_上期最終評価_自己, "-")
        Dim 目標管理_上期_上長評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.目標管理_上期最終評価_1次, "-")
        If setting.一次評価者SEQ = setting.二次評価者SEQ Then
            目標管理_上期_上長評価 = "-"
        End If
        Dim 目標管理_上期_最終評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.目標管理_上期最終評価, "-")

        Await paymentLib.Init(careerPath.Id)
        Dim 上半期賞与 = Await paymentSQL.GetFirstBonusAsync(careerPath.Id, setting.評価対象者SEQ)

        Dim viewModel = New EvaluationResultBonusPDFViewModel With {
            .年度 = careerPath.年度,
            .ステージタイトル = stage.ステージタイトル,
            .代表者職名 = corp.代表者職名,
            .代表者氏名 = corp.代表者氏名,
            .会社名 = corp.事業所名称,
            .ユーザ名 = FormatUtil.UserName(user),
            .目標管理_上期_自己評価 = 目標管理_上期_自己評価,
            .目標管理_上期_上長評価 = 目標管理_上期_上長評価,
            .目標管理_上期_最終評価 = 目標管理_上期_最終評価,
            .賞与 = 上半期賞与,
            .賞与_備考 = careerPath.賞与1支給メモ
        }

        Return viewModel
    End Function

    Public Async Function GetBonus2TimesPDFAsync(assessmentEmployeeId As Integer) As Task(Of EvaluationResultBonus2TimesPDFViewModel)
        ' 総合評価回数が2回の場合

        ' 権限チェック
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanSameUser(setting.二次評価者SEQ)

        Dim corp = Await corpSQL.GetCorpDbAsync(setting.事業所SEQ)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)
        Dim stages = Await careerPathSQL.ListCareerPathStagesDbAsync(setting.キャリアパスId)
        Dim stage = stages.Find(Function(c) c.ステージコード = setting.期初ステージ)

        Dim ia = Await integratedAssessmentSQL.GetAssessmentAsync(careerPath, setting, progress, False)
        Dim user = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

        Dim bonusComment = String.Format("{0}", careerPath.賞与1支給メモ)

        Dim 目標管理_上期_自己評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.目標管理_上期最終評価_自己, "-")
        Dim 目標管理_上期_上長評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.目標管理_上期最終評価_1次, "-")
        Dim 目標管理_上期_最終評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.目標管理_上期最終評価, "-")
        Dim 目標管理_下期_自己評価 = ia.目標管理_下期最終評価_自己
        Dim 目標管理_下期_上長評価 = ia.目標管理_下期最終評価_1次
        Dim 目標管理_下期_最終評価 = ia.目標管理_下期最終評価
        If setting.一次評価者SEQ = setting.二次評価者SEQ Then
            目標管理_上期_上長評価 = "-"
            目標管理_下期_上長評価 = "-"
        End If

        Await paymentLib.Init(careerPath.Id)
        Dim 上半期賞与 = Await paymentSQL.GetFirstBonusAsync(careerPath.Id, setting.評価対象者SEQ)

        Dim viewModel = New EvaluationResultBonus2TimesPDFViewModel With {
            .年度 = careerPath.年度,
            .ステージタイトル = stage.ステージタイトル,
            .代表者職名 = corp.代表者職名,
            .代表者氏名 = corp.代表者氏名,
            .会社名 = corp.事業所名称,
            .ユーザ名 = FormatUtil.UserName(user),
            .目標管理_上期_自己評価 = 目標管理_上期_自己評価,
            .目標管理_上期_上長評価 = 目標管理_上期_上長評価,
            .目標管理_上期_最終評価 = 目標管理_上期_最終評価,
            .目標管理_下期_自己評価 = 目標管理_下期_自己評価,
            .目標管理_下期_上長評価 = 目標管理_下期_上長評価,
            .目標管理_下期_最終評価 = 目標管理_下期_最終評価,
            .賞与 = 上半期賞与,
            .賞与_備考 = careerPath.賞与1支給メモ
        }

        Return viewModel
    End Function

    Public Async Function GetSalaryPDFAsync(assessmentEmployeeId As Integer) As Task(Of EvaluationResultSalaryPDFViewModel)
        ' 総合評価回数が1回の場合
        '
        ' 基本給
        ' - 基本給: 1回目の総合評価の基本給
        ' - 評価後基本給: 1回目の総合評価で決定したステージ・ランクに基づく基本給
        '
        ' 賞与
        ' - 賞与: 下期

        ' 権限チェック
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanSameUser(setting.二次評価者SEQ)

        Dim corp = Await corpSQL.GetCorpDbAsync(setting.事業所SEQ)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)
        Dim stages = Await careerPathSQL.ListCareerPathStagesDbAsync(setting.キャリアパスId)

        Dim ia = Await integratedAssessmentSQL.GetAssessmentAsync(careerPath, setting, progress, False)
        Dim nextAssessment = Await integratedAssessmentQuerySQL.GetAssessmentDbAsync(careerPath.年度, setting.評価対象者SEQ)

        Dim user = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

        Dim prevStage = stages.Find(Function(c) c.ステージコード = setting.期初ステージ)
        Dim nextStage = stages.Find(Function(c) c.ステージコード = nextAssessment.来期ステージ)
        If nextAssessment.来期ステージ Is Nothing Then
            Throw New ErrorPageException("評価が確定していません。")
        End If

        Dim stageComment = ""
        If prevStage.ステージコード < nextStage.ステージコード Then
            stageComment = "(昇格あり)"
        End If

        Dim 目標管理_上期_自己評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT AndAlso careerPath.目標達成を評価フラグ, ia.目標管理_上期最終評価_自己, "-")
        Dim 目標管理_上期_上長評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT AndAlso careerPath.目標達成を評価フラグ, ia.目標管理_上期最終評価_1次, "-")
        Dim 目標管理_上期_最終評価 = If(careerPath.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT AndAlso careerPath.目標達成を評価フラグ, ia.目標管理_上期最終評価, "-")
        Dim 目標管理_下期_自己評価 = If(careerPath.目標達成を評価フラグ, ia.目標管理_下期最終評価_自己, "-")
        Dim 目標管理_下期_上長評価 = If(careerPath.目標達成を評価フラグ, ia.目標管理_下期最終評価_1次, "-")
        Dim 目標管理_下期_最終評価 = If(careerPath.目標達成を評価フラグ, ia.目標管理_下期最終評価, "-")

        Dim competencySelfEvaluation = If(careerPath.コンピテンシー評価フラグ, ia.コンピテンシー_最終評価_自己, "-")
        Dim competencyBossEvaluation = If(careerPath.コンピテンシー評価フラグ, ia.コンピテンシー_最終評価_1次, "-")
        Dim competencyFinalEvaluation = If(careerPath.コンピテンシー評価フラグ, ia.コンピテンシー_最終評価, "-")
        Dim corevalueSelfEvaluation = If(careerPath.コアバリュー評価フラグ, ia.コアバリュー_最終評価_自己, "-")
        Dim corevalueFinalEvaluation = If(careerPath.コアバリュー評価フラグ, ia.コアバリュー_最終評価, "-")

        If setting.一次評価者SEQ = setting.二次評価者SEQ Then
            目標管理_上期_上長評価 = "-"
            目標管理_下期_上長評価 = "-"
            competencyBossEvaluation = "-"
        End If

        Await paymentLib.Init(careerPath.Id)
        Dim 基本給 = paymentLib.CalculateSalary(setting.給与Id, setting.期初ステージ, setting.期初ランク)
        Dim 評価後基本給 = paymentLib.CalculateSalary(setting.給与Id, nextAssessment.来期ステージ, nextAssessment.来期ランク)
        Dim 下半期賞与 = Await paymentSQL.GetSecondBonusAsync(careerPath.Id, setting.評価対象者SEQ)

        Dim viewModel = New EvaluationResultSalaryPDFViewModel With {
            .年度 = careerPath.年度,
            .ステージタイトル = nextStage.ステージタイトル,
            .代表者職名 = corp.代表者職名,
            .代表者氏名 = corp.代表者氏名,
            .会社名 = corp.事業所名称,
            .ユーザ名 = FormatUtil.UserName(user),
            .総合評価 = ia.総合評価,
            .目標管理_上期_自己評価 = 目標管理_上期_自己評価,
            .目標管理_上期_上長評価 = 目標管理_上期_上長評価,
            .目標管理_上期_最終評価 = 目標管理_上期_最終評価,
            .目標管理_下期_自己評価 = 目標管理_下期_自己評価,
            .目標管理_下期_上長評価 = 目標管理_下期_上長評価,
            .目標管理_下期_最終評価 = 目標管理_下期_最終評価,
            .コンピテンシー_自己評価 = competencySelfEvaluation,
            .コンピテンシー_上長評価 = competencyBossEvaluation,
            .コンピテンシー_最終評価 = competencyFinalEvaluation,
            .コアバリュー_自己評価 = corevalueSelfEvaluation,
            .コアバリュー_最終評価 = corevalueFinalEvaluation,
            .コアバリュー評価フラグ = careerPath.コアバリュー評価フラグ,
            .コンピテンシー評価フラグ = careerPath.コンピテンシー評価フラグ,
            .目標達成を評価フラグ = careerPath.目標達成を評価フラグ,
            .目標管理評価回数 = careerPath.目標管理評価回数,
            .基本給 = 基本給,
            .評価後基本給 = 評価後基本給,
            .賞与 = 下半期賞与,
            .基本給_備考 = prevStage.年収備考,
            .評価後基本給_備考 = nextStage.年収備考,
            .賞与_備考 = careerPath.賞与2支給メモ,
            .ステージタイトル_備考 = stageComment
        }

        Return viewModel
    End Function

    Public Async Function GetSalary2TimesPDFAsync(assessmentEmployeeId As Integer) As Task(Of EvaluationResultSalary2TimesPDFViewModel)
        ' 総合評価回数が2回の場合
        '
        ' 支払は以下とする
        ' - 基本給: 2回目の総合評価の基本給
        ' - 評価後基本給: 2回目の総合評価で決定したステージ・ランクに基づく基本給
        '
        ' 賞与は以下とする
        ' - 賞与: 上期と下期の合計

        ' 権限チェック
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanSameUser(setting.二次評価者SEQ)

        Dim corp = Await corpSQL.GetCorpDbAsync(setting.事業所SEQ)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)
        Dim stages = Await careerPathSQL.ListCareerPathStagesDbAsync(setting.キャリアパスId)

        Dim ia = Await integratedAssessmentSQL.GetAssessmentAsync(careerPath.年度, setting.評価対象者SEQ, False)
        Dim nextAssessment = Await integratedAssessmentQuerySQL.GetAssessmentDbAsync(careerPath.年度, setting.評価対象者SEQ)
        If nextAssessment.来期ステージ Is Nothing Then
            Throw New ErrorPageException("評価が確定していません。")
        End If

        Dim user = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

        Dim prevStage = stages.Find(Function(c) c.ステージコード = setting.期初ステージ)
        Dim nextStage = stages.Find(Function(c) c.ステージコード = nextAssessment.来期ステージ)

        Dim stageComment = ""
        If prevStage.ステージコード < nextStage.ステージコード Then
            stageComment = "(昇格あり)"
        End If

        ' 評価 1回目
        Dim 目標管理_上期_自己評価1 = If(ia.E1.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.E1.目標管理_上期最終評価_自己, "-")
        Dim 目標管理_上期_上長評価1 = If(ia.E1.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.E1.目標管理_上期最終評価_1次, "-")
        Dim 目標管理_上期_最終評価1 = If(ia.E1.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.E1.目標管理_上期最終評価, "-")
        Dim 目標管理_下期_自己評価1 = ia.E1.目標管理_下期最終評価_自己
        Dim 目標管理_下期_上長評価1 = ia.E1.目標管理_下期最終評価_1次
        Dim 目標管理_下期_最終評価1 = ia.E1.目標管理_下期最終評価
        Dim competencySelfEvaluation1 = If(ia.E1.コンピテンシー評価フラグ, ia.E1.コンピテンシー_最終評価_自己, "-")
        Dim competencyBossEvaluation1 = If(ia.E1.コンピテンシー評価フラグ, ia.E1.コンピテンシー_最終評価_1次, "-")
        Dim competencyFinalEvaluation1 = If(ia.E1.コンピテンシー評価フラグ, ia.E1.コンピテンシー_最終評価, "-")
        Dim corevalueSelfEvaluation1 = If(ia.E1.コアバリュー評価フラグ, ia.E1.コアバリュー_最終評価_自己, "-")
        Dim corevalueFinalEvaluation1 = If(ia.E1.コアバリュー評価フラグ, ia.E1.コアバリュー_最終評価, "-")

        Dim assessmentEmployee1 = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(ia.E1.AssessmentEmployeeId)
        If assessmentEmployee1.一次評価者SEQ = assessmentEmployee1.二次評価者SEQ Then
            目標管理_上期_上長評価1 = "-"
            目標管理_下期_上長評価1 = "-"
            competencyBossEvaluation1 = "-"
        End If

        ' 評価 2回目
        Dim 目標管理_上期_自己評価2 = If(ia.E2.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.E2.目標管理_上期最終評価_自己, "-")
        Dim 目標管理_上期_上長評価2 = If(ia.E2.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.E2.目標管理_上期最終評価_1次, "-")
        Dim 目標管理_上期_最終評価2 = If(ia.E2.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT, ia.E2.目標管理_上期最終評価, "-")
        Dim 目標管理_下期_自己評価2 = ia.E2.目標管理_下期最終評価_自己
        Dim 目標管理_下期_上長評価2 = ia.E2.目標管理_下期最終評価_1次
        Dim 目標管理_下期_最終評価2 = ia.E2.目標管理_下期最終評価
        Dim competencySelfEvaluation2 = If(ia.E2.コンピテンシー評価フラグ, ia.E2.コンピテンシー_最終評価_自己, "-")
        Dim competencyBossEvaluation2 = If(ia.E2.コンピテンシー評価フラグ, ia.E2.コンピテンシー_最終評価_1次, "-")
        Dim competencyFinalEvaluation2 = If(ia.E2.コンピテンシー評価フラグ, ia.E2.コンピテンシー_最終評価, "-")
        Dim corevalueSelfEvaluation2 = If(ia.E2.コアバリュー評価フラグ, ia.E2.コアバリュー_最終評価_自己, "-")
        Dim corevalueFinalEvaluation2 = If(ia.E2.コアバリュー評価フラグ, ia.E2.コアバリュー_最終評価, "-")

        Dim assessmentEmployee2 = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(ia.E2.AssessmentEmployeeId)
        If assessmentEmployee2.一次評価者SEQ = assessmentEmployee2.二次評価者SEQ Then
            目標管理_上期_上長評価2 = "-"
            目標管理_下期_上長評価2 = "-"
            competencyBossEvaluation2 = "-"
        End If

        ' 支払
        Await paymentLib.Init(careerPath.Id)
        Dim 基本給 = paymentLib.CalculateSalary(setting.給与Id, setting.期初ステージ, setting.期初ランク)
        Dim 評価後基本給 = paymentLib.CalculateSalary(setting.給与Id, nextAssessment.来期ステージ, nextAssessment.来期ランク)
        Dim 下半期賞与 = Await paymentSQL.GetSecondBonusAsync(careerPath.Id, setting.評価対象者SEQ)

        Dim viewModel = New EvaluationResultSalary2TimesPDFViewModel With {
            .年度 = careerPath.年度,
            .ステージタイトル = nextStage.ステージタイトル,
            .代表者職名 = corp.代表者職名,
            .代表者氏名 = corp.代表者氏名,
            .会社名 = corp.事業所名称,
            .ユーザ名 = FormatUtil.UserName(user),
            .総合評価 = ia.F.総合評価,
            .目標管理_上期_自己評価1 = 目標管理_上期_自己評価1,
            .目標管理_上期_上長評価1 = 目標管理_上期_上長評価1,
            .目標管理_上期_最終評価1 = 目標管理_上期_最終評価1,
            .目標管理_下期_自己評価1 = 目標管理_下期_自己評価1,
            .目標管理_下期_上長評価1 = 目標管理_下期_上長評価1,
            .目標管理_下期_最終評価1 = 目標管理_下期_最終評価1,
            .コンピテンシー_自己評価1 = competencySelfEvaluation1,
            .コンピテンシー_上長評価1 = competencyBossEvaluation1,
            .コンピテンシー_最終評価1 = competencyFinalEvaluation1,
            .コアバリュー_自己評価1 = corevalueSelfEvaluation1,
            .コアバリュー_最終評価1 = corevalueFinalEvaluation1,
            .目標管理_上期_自己評価2 = 目標管理_上期_自己評価2,
            .目標管理_上期_上長評価2 = 目標管理_上期_上長評価2,
            .目標管理_上期_最終評価2 = 目標管理_上期_最終評価2,
            .目標管理_下期_自己評価2 = 目標管理_下期_自己評価2,
            .目標管理_下期_上長評価2 = 目標管理_下期_上長評価2,
            .目標管理_下期_最終評価2 = 目標管理_下期_最終評価2,
            .コンピテンシー_自己評価2 = competencySelfEvaluation2,
            .コンピテンシー_上長評価2 = competencyBossEvaluation2,
            .コンピテンシー_最終評価2 = competencyFinalEvaluation2,
            .コアバリュー_自己評価2 = corevalueSelfEvaluation2,
            .コアバリュー_最終評価2 = corevalueFinalEvaluation2,
            .コアバリュー評価フラグ = careerPath.コアバリュー評価フラグ,
            .コンピテンシー評価フラグ = careerPath.コンピテンシー評価フラグ,
            .目標達成を評価フラグ = careerPath.目標達成を評価フラグ,
            .目標管理評価回数 = careerPath.目標管理評価回数,
            .基本給 = 基本給,
            .評価後基本給 = 評価後基本給,
            .賞与 = 下半期賞与,
            .基本給_備考 = prevStage.年収備考,
            .評価後基本給_備考 = nextStage.年収備考,
            .賞与_備考 = careerPath.賞与2支給メモ,
            .ステージタイトル_備考 = stageComment
        }

        Return viewModel
    End Function
End Class