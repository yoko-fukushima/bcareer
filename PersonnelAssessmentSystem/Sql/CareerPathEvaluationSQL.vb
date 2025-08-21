Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception

Public Class CareerPathEvaluationSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathEvaluationSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly evaluationGradeSQL As EvaluationGradeSQL
    Private ReadOnly evaluationGradeTotalSQL As EvaluationGradeTotalSQL
    Private ReadOnly gradeSQL As GradeSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
        evaluationGradeSQL = New EvaluationGradeSQL(db)
        evaluationGradeTotalSQL = New EvaluationGradeTotalSQL(db)
        gradeSQL = New GradeSQL(db)
    End Sub

    ' [update] 評価設定 評価対象
    Public Async Function UpdateEvaluationTargetAsync(careerPathId As Integer, viewModel As CareerPathEvaluationTargetViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        cpDb.コンピテンシー評価フラグ = viewModel.コンピテンシー評価フラグ
        cpDb.コアバリュー評価フラグ = viewModel.コアバリュー評価フラグ
        cpDb.目標管理評価回数 = viewModel.目標管理評価回数
        cpDb.目標達成を評価フラグ = viewModel.目標達成を評価フラグ

        Await db.SaveChangesAsync()
    End Function

    ' [update] 評価設定 コアバリュー
    Public Async Function UpdateEvaluationCoreValueAsync(careerPathId As Integer, viewModel As CareerPathEvaluationCoreValueViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        cpDb.コアバリュー設定 = viewModel.コアバリュー設定
        Await db.SaveChangesAsync()
    End Function

    ' [update] 期間設定
    Public Async Function UpdatePeriodAsync(careerPathId As Integer, viewModel As CareerPathDeadlineViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        cpDb.評価回数設定 = viewModel.EvaluatingGoals

        Await db.SaveChangesAsync()
    End Function

    ' [update] グレード設定
    Public Async Function UpdateGradeAsync(careerPathId As Integer, viewModel As CareerPathGradeViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        ' グレード
        If cpDb.目標達成を評価フラグ Then
            If cpDb.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                cpDb.目標上期グレード数 = viewModel.目標上期グレード数
            End If
            cpDb.目標下期グレード数 = viewModel.目標下期グレード数
            cpDb.目標評価グレード数 = viewModel.目標評価グレード数
        End If
        If cpDb.コンピテンシー評価フラグ Then
            cpDb.コンピテンシーグレード数 = viewModel.コンピテンシーグレード数
            cpDb.コンピテンシー評価グレード数 = viewModel.コンピテンシー評価グレード数
            cpDb.コンピテンシートータル評価グレード数 = viewModel.コンピテンシートータル評価グレード数
        End If
        If cpDb.コアバリュー評価フラグ Then
            cpDb.コアバリューグレード数 = viewModel.コアバリューグレード数
            cpDb.コアバリュー評価グレード数 = viewModel.コアバリュー評価グレード数
        End If

        ' グレード評価
        cpDb.総合評価グレード数 = viewModel.総合評価グレード数

        ' グレード数が変更になった場合7以上のグレードを作成する
        ' 仕様変更でグレード数の最大値が7から9に変更された為、最大が7個になっているデータを対応させる処理
        ' 評価グレード
        Dim gradesFirstTarget = Await evaluationGradeSQL.ListTargetFirstDbAsync(careerPathId)
        If gradesFirstTarget.Count < G.MAX_GRADE_COUNT Then
            Await evaluationGradeSQL.CreateTargetFirst_Extend9Async(careerPathId, gradesFirstTarget.Count)
        End If

        Dim gradesSecondTarget = Await evaluationGradeSQL.ListTargetSecondDbAsync(careerPathId)
        If gradesSecondTarget.Count < G.MAX_GRADE_COUNT Then
            Await evaluationGradeSQL.CreateTargetSecond_Extend9Async(careerPathId, gradesSecondTarget.Count)
        End If

        Dim gradesCompetency = Await evaluationGradeSQL.ListCompetencyDbAsync(careerPathId)
        If gradesCompetency.Count < G.MAX_GRADE_COUNT Then
            Await evaluationGradeSQL.CreateCompetency_Extend9Async(careerPathId, gradesCompetency.Count)
        End If

        Dim gradesCompetencyTotal = Await evaluationGradeSQL.ListCompetencyTotalDbAsync(careerPathId)
        If gradesCompetencyTotal.Count < G.MAX_GRADE_COUNT Then
            Await evaluationGradeSQL.CreateCompetencyTotal_Extend9Async(careerPathId, gradesCompetencyTotal.Count)
        End If

        Dim gradesCoreValue = Await evaluationGradeSQL.ListCoreValueDbAsync(careerPathId)
        If gradesCoreValue.Count < G.MAX_GRADE_COUNT Then
            Await evaluationGradeSQL.CreateCoreValue_Extend9Async(careerPathId, gradesCoreValue.Count)
        End If

        Dim gradesTotal = Await evaluationGradeSQL.ListTotalDbAsync(careerPathId)
        If gradesTotal.Count < G.MAX_GRADE_COUNT Then
            Await evaluationGradeSQL.CreateTotal_Extend9Async(careerPathId, gradesTotal.Count)
        End If

        If gradesTotal.Count < G.MAX_GRADE_COUNT Then
            Await evaluationGradeTotalSQL.CreateTotal_Extend9Async(careerPathId, gradesTotal.Count)
        End If


        ' グレード
        Dim gradesListFirst = Await gradeSQL.ListTargetFirstDbAsync(careerPathId)
        If gradesListFirst.Count < G.MAX_GRADE_COUNT Then
            Await gradeSQL.CreateTargetFirst_Extend9Async(careerPathId, gradesListFirst.Count)
        End If

        Dim gradesListSecond = Await gradeSQL.ListTargetSecondDbAsync(careerPathId)
        If gradesListSecond.Count < G.MAX_GRADE_COUNT Then
            Await gradeSQL.CreateTargetSecond_Extend9Async(careerPathId, gradesListSecond.Count)
        End If

        Dim gradesListCompetency = Await gradeSQL.ListCompetencyDbAsync(careerPathId)
        If gradesListCompetency.Count < G.MAX_GRADE_COUNT Then
            Await gradeSQL.CreateCompetency_Extend9Async(careerPathId, gradesListCompetency.Count)
        End If

        Dim gradesListCoreValue = Await gradeSQL.ListCoreValueDbAsync(careerPathId)
        If gradesListCoreValue.Count < G.MAX_GRADE_COUNT Then
            Await gradeSQL.CreateCoreValue_Extend9Async(careerPathId, gradesListCoreValue.Count)
        End If

        Await db.SaveChangesAsync()
    End Function

    ' [update] 会計設定 賞与テーブルを除く
    Public Async Function UpdatePaymentWithoutBonusTableAsync(careerPathId As Integer, viewModel As CareerPathPaymentViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        cpDb.賞与支払い方法 = viewModel.賞与支払い方法
        cpDb.賞与支払い月数 = viewModel.賞与支払い月数
        cpDb.賞与月数1回目支払 = viewModel.賞与月数1回目支払
        cpDb.賞与月数2回目支払 = viewModel.賞与月数2回目支払
        cpDb.賞与1支給メモ = viewModel.賞与1支給メモ
        cpDb.賞与2支給メモ = viewModel.賞与2支給メモ

        Await db.SaveChangesAsync()
    End Function

    ' [update] 会計設定 賞与テーブル
    Public Async Function UpdatePaymentBonusTableAsync(careerPathId As Integer, viewModel As CareerPathPaymentViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        cpDb.賞与上期支払 = viewModel.賞与上期支払
        cpDb.賞与下期支払 = viewModel.賞与下期支払

        Await db.SaveChangesAsync()
    End Function

    Public Async Function GetBonusCalDbAsync(careerPathId As Integer) As Task(Of キャリアパスボーナス計算)
        Dim bonusCal = Await db.キャリアパスボーナス計算.Where(Function(e) e.キャリアパスId = careerPathId).OrderByDescending(Function(e) e.賞与Id).FirstOrDefaultAsync()

        Return bonusCal
    End Function

    ' [create] CreateBonusCalAsync
    Public Async Function CreateBonusCalAsync(
        bounusViewModel As CareerPathPaymentPageViewModel,
        careerPathId As Integer
    ) As Task

        Dim careerPathDisplayOrder = db.キャリアパスボーナス計算.Add(New キャリアパスボーナス計算 With {
               .キャリアパスId = careerPathId,
               .賞与Id = bounusViewModel.賞与Id,
               .評価別で月数を設定 = bounusViewModel.評価別で月数を設定,
               .SS = bounusViewModel.SS,
               .S = bounusViewModel.S,
               .A = bounusViewModel.A,
               .B = bounusViewModel.B,
               .C = bounusViewModel.C,
               .連動手当を含める = bounusViewModel.連動手当を含める
            })

        Await db.SaveChangesAsync()
    End Function

    ' [update] UpdateBonusCalAsync
    Public Async Function UpdateBonusCalAsync(
        bounusViewModel As CareerPathPaymentPageViewModel,
        careerPathId As Integer
    ) As Task

        Dim cpDb = Await GetBonusCalDbAsync(careerPathId)

        cpDb.賞与Id = bounusViewModel.賞与Id
        cpDb.評価別で月数を設定 = bounusViewModel.評価別で月数を設定
        cpDb.SS = bounusViewModel.SS
        cpDb.S = bounusViewModel.S
        cpDb.A = bounusViewModel.A
        cpDb.B = bounusViewModel.B
        cpDb.C = bounusViewModel.C
        cpDb.連動手当を含める = bounusViewModel.連動手当を含める

        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateStaticAllowanceCheckboxAsync(itemId As Integer, fixedAllowanceChecked As Boolean) As Task
        Dim staticCheckbox = Await GetStaticAllowanceCheckboDbAsync(itemId)

        staticCheckbox.FixedAllowanceChecked = fixedAllowanceChecked

        Await db.SaveChangesAsync()
    End Function

    Public Async Function GetStaticAllowanceCheckboDbAsync(id As Integer) As Task(Of 会計固定手当)
        Dim staticAllowance = Await db.会計固定手当.FindAsync(id)

        Return staticAllowance
    End Function
End Class