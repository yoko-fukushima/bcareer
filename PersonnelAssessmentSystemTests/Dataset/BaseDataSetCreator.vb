' ■ 評価設定
' ■ キャリアパス1
' ・評価設定
'   - 評価対象: 目標評価, コアバリュー, コンピテンシー
' ・目標評価
'   - 5段階評価→7段階評価
' ・コンピテンシー
'   - 7段階評価→7段階評価
' ・コアバリュー評価
'   - 7段階評価→7段階評価
' ・最終

Imports PersonnelAssessmentSystem
Imports PersonnelAssessmentSystem.Exception

Public Class UserDataSet
    Public Property 評価対象者 As ApplicationUser
    Public Property _1次評価者 As ApplicationUser
    Public Property _2次評価者 As ApplicationUser

End Class

Public Class CompanyDataSet
    Public Property ユーザデータセット As UserDataSet
    Public Property 評価1回目 As EvaluationDataSet
    Public Property 評価2回目 As EvaluationDataSet
    Public Property 会社 As 会社
End Class

Public Class EvaluationDataSet
    Public Property コアバリューデータセット As CompanyCoreValueDataSet
    Public Property コンピテンシーデータセット As CompanyCompetencyDataSet
    Public Property キャリアパスデータセット As CareerPathDataSet
    Public Property アセスメントデータセット As AssessmentDataSet
End Class
Public Class CompanyCoreValueDataSet
    Public Property コアバリュー目標 As コアバリュー目標
    Public Property コアバリュー目標詳細リスト As List(Of コアバリュー目標詳細)

End Class

Public Class CompanyCompetencyDataSet
    Public Property コンピテンシーリスト As List(Of コンピテンシー会社)
End Class

Public Class CareerPathDataSet
    Public Property キャリアパス As キャリアパス
    Public Property キャリアパスステージリスト As List(Of キャリアパスステージ)
    Public Property キャリアパスステージコンピテンシーリスト As List(Of キャリアパスステージコンピテンシー)
    Public Property 支払データセット As PaymentDataSet
    Public Property グレードデータセット As GradeDataSet
End Class

Public Class PaymentDataSet

    Public Property 会計給与 As 会計給与
    Public Property 会計給与ステージリスト As List(Of 会計給与ステージ)
    Public Property 会計賞与 As 会計賞与
    Public Property 会計賞与ステージリスト As List(Of 会計賞与ステージ)
    Public Property 会計賞与ステージ係数リスト As List(Of 会計賞与ステージ係数)
    Public Property 会計固定手当リスト As List(Of 会計固定手当)
    Public Property 会計連動手当リスト As List(Of 会計連動手当)
End Class


Public Class GradeDataSet
    Public Property グレードコアバリューリスト As List(Of グレードコアバリュー)
    Public Property グレードコンピテンシーリスト As List(Of グレードコンピテンシー)
    Public Property グレード目標下期リスト As List(Of グレード目標下期)
    Public Property グレード目標上期リスト As List(Of グレード目標上期)
End Class

Public Class AssessmentDataSet
    Public Property 年度総合評価 As 年度総合評価
    Public Property 年度評価個人進捗 As 年度評価個人進捗
    Public Property 年度評価個人設定 As 年度評価個人設定

    Public Property グレード評価データセット As EvaluationGradeDataSet
    Public Property コアバリューデータセット As CoreValueDataSet
    Public Property コンピテンシーデータセット As CompetencyDataSet
    Public Property 上期目標データセット As TargetDataSet
    Public Property 下期目標データセット As TargetDataSet
End Class

Public Class EvaluationGradeDataSet
    Public Property 評価グレードコアバリューリスト As List(Of 評価グレードコアバリュー)
    Public Property 評価グレードコンピテンシーリスト As List(Of 評価グレードコンピテンシー)
    Public Property 評価グレードコンピテンシートータルリスト As List(Of 評価グレードコンピテンシートータル)
    Public Property 評価グレード総合リスト As List(Of 評価グレード総合)
    Public Property 評価グレード総合ステージリスト As List(Of 評価グレード総合ステージ)
    Public Property 評価グレード目標下期リスト As List(Of 評価グレード目標下期)
    Public Property 評価グレード目標上期リスト As List(Of 評価グレード目標上期)
End Class

Public Class CoreValueDataSet
    Public Property コアバリュー360評価者リスト As List(Of コアバリュー360評価者)
    Public Property コアバリュー評価リスト As List(Of コアバリュー評価)
    Public Property コアバリュー評価詳細リスト As List(Of コアバリュー評価詳細)
    Public Property コアバリュー最終評価詳細リスト As List(Of コアバリュー最終評価詳細)

End Class

Public Class CompetencyDataSet
    Public Property コンピテンシー目標評価管理 As コンピテンシー目標評価管理
    Public Property コンピテンシー目標評価リスト As List(Of コンピテンシー目標評価)
End Class

Public Class TargetDataSet
    Public Property 目標評価管理 As 目標評価管理
    Public Property 目標評価リスト As List(Of 目標評価)
    Public Property 目標評価達成基準リスト As List(Of 目標評価達成基準)
End Class

Public Class BaseDataSetCreator
    ReadOnly db As ApplicationDbContext

    Public Shared Async Function CreateUserDataSet(db As ApplicationDbContext, corpSEQ As Integer) As Task(Of UserDataSet)
        Dim dataSet = New UserDataSet With {
            ._1次評価者 = Await UserFactory.Create(db, corpSEQ, "1次評価者"),
            ._2次評価者 = Await UserFactory.Create(db, corpSEQ, "2次評価者"),
            .評価対象者 = Await UserFactory.Create(db, corpSEQ, "評価対象者")
        }
        Return dataSet
    End Function

    Public Shared Function CreateCareerPathDataSet(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        評価回数 As Integer,
        評価回数設定 As Integer,
        目標管理評価回数 As Integer,
        competencyDataSet As CompanyCompetencyDataSet
    ) As CareerPathDataSet
        Dim careerPath = CareerPathFactory.Create(db, corpSEQ, 評価回数, 評価回数設定, 目標管理評価回数)

        Dim キャリアパスステージリスト = New List(Of キャリアパスステージ)
        Dim キャリアパスステージコンピテンシーリスト = New List(Of キャリアパスステージコンピテンシー)
        For stageNo As Integer = 1 To G.MAX_STAGE_COUNT
            Dim stage = CareerPathStageFactory.Create(db, careerPath, stageNo)
            キャリアパスステージリスト.Add(stage)

            For compNo As Integer = 1 To G.MAX_COMPETENCY_COUNT
                Dim c = CareerPathStageCompetencyFactory.Create(
                    db,
                    careerPath,
                    stageNo,
                    compNo,
                    competencyDataSet.コンピテンシーリスト(compNo - 1).Id
                )
                キャリアパスステージコンピテンシーリスト.Add(c)
            Next
        Next

        Dim グレードデータセット = CreateGradeDataSet(db, careerPath.Id)

        Dim 支払データセット = CreatePaymentDataSet(db, careerPath.Id)

        Dim dataSet = New CareerPathDataSet With {
            .キャリアパス = careerPath,
            .キャリアパスステージリスト = キャリアパスステージリスト,
            .キャリアパスステージコンピテンシーリスト = キャリアパスステージコンピテンシーリスト,
            .グレードデータセット = グレードデータセット,
            .支払データセット = 支払データセット
        }
        Return dataSet
    End Function

    Public Shared Function CreatePaymentDataSet(db As ApplicationDbContext, careerPathId As Integer) As PaymentDataSet
        Dim 会計給与 = SalaryFactory.Create(db, careerPathId)
        Dim 会計給与ステージリスト = New List(Of 会計給与ステージ)
        Dim 会計賞与 = BonusFactory.Create(db, careerPathId)
        Dim 会計賞与ステージリスト = New List(Of 会計賞与ステージ)
        Dim 会計賞与ステージ係数リスト = New List(Of 会計賞与ステージ係数)
        Dim 会計固定手当リスト = New List(Of 会計固定手当)
        Dim 会計連動手当リスト = New List(Of 会計連動手当)


        For stageNo As Integer = 1 To G.MAX_STAGE_COUNT
            会計賞与ステージリスト.Add(BonusStageFactory.Create(db, 会計賞与.Id, stageNo, 1000000 * stageNo))
            会計給与ステージリスト.Add(SalaryStageFactory.Create(db, 会計給与.Id, stageNo, 100000 * stageNo))

            For gradeNo As Integer = 1 To G.MAX_GRADE_COUNT
                会計賞与ステージ係数リスト.Add(BonusStageFactorFactory.Create(db, 会計給与.Id, stageNo, gradeNo, gradeNo))
            Next
        Next

        会計固定手当リスト.Add(StaticAllowanceFactory.Create(db, careerPathId, 10000))
        会計連動手当リスト.Add(DynamicAllowanceFactory.Create(db, careerPathId))

        Dim dataSet = New PaymentDataSet With {
            .会計給与 = 会計給与,
            .会計給与ステージリスト = 会計給与ステージリスト,
            .会計賞与 = 会計賞与,
            .会計賞与ステージリスト = 会計賞与ステージリスト,
            .会計賞与ステージ係数リスト = 会計賞与ステージ係数リスト,
            .会計固定手当リスト = 会計固定手当リスト,
            .会計連動手当リスト = 会計連動手当リスト
        }
        Return dataSet
    End Function

    Public Shared Function CreateGradeDataSet(db As ApplicationDbContext, careerPathId As Integer) As GradeDataSet
        Dim グレード目標上期リスト = New List(Of グレード目標上期)
        Dim グレード目標下期リスト = New List(Of グレード目標下期)
        Dim グレードコンピテンシーリスト = New List(Of グレードコンピテンシー)
        Dim グレードコアバリューリスト = New List(Of グレードコアバリュー)

        For gradeNo As Integer = 1 To G.MAX_GRADE_COUNT
            グレード目標上期リスト.Add(GradeTargetFirstFactory.Create(db, careerPathId, gradeNo, 1))
            グレード目標下期リスト.Add(GradeTargetSecondFactory.Create(db, careerPathId, gradeNo, 1))
            グレードコンピテンシーリスト.Add(GradeCompetencyFactory.Create(db, careerPathId, gradeNo, 1))
            グレードコアバリューリスト.Add(GradeCoreValueFactory.Create(db, careerPathId, gradeNo, 1))
        Next

        Dim dataSet = New GradeDataSet With {
            .グレード目標上期リスト = グレード目標上期リスト,
            .グレード目標下期リスト = グレード目標下期リスト,
            .グレードコンピテンシーリスト = グレードコンピテンシーリスト,
            .グレードコアバリューリスト = グレードコアバリューリスト
        }
        Return dataSet
    End Function

    Public Shared Function CreateEvaluationGradeDataSet(db As ApplicationDbContext, CareerpathId As Integer) As EvaluationGradeDataSet
        Dim 評価グレード目標上期リスト = New List(Of 評価グレード目標上期)
        Dim 評価グレード目標下期リスト = New List(Of 評価グレード目標下期)
        Dim 評価グレードコアバリューリスト = New List(Of 評価グレードコアバリュー)
        Dim 評価グレードコンピテンシーリスト = New List(Of 評価グレードコンピテンシー)
        Dim 評価グレードコンピテンシートータルリスト = New List(Of 評価グレードコンピテンシートータル)
        Dim 評価グレード総合リスト = New List(Of 評価グレード総合)
        Dim 評価グレード総合ステージリスト = New List(Of 評価グレード総合ステージ)

        For gradeNo As Integer = 1 To G.MAX_GRADE_COUNT
            評価グレード目標上期リスト.Add(EvaluationGradeTargetFirstFactory.Create(db, CareerpathId, gradeNo, 1, 1))
            評価グレード目標下期リスト.Add(EvaluationGradeTargetSecondFactory.Create(db, CareerpathId, gradeNo, 1, 1))
            評価グレードコアバリューリスト.Add(EvaluationGradeCoreValueFactory.Create(db, CareerpathId, gradeNo, 1, 1))
            評価グレードコンピテンシーリスト.Add(EvaluationGradeCompetencyFactory.Create(db, CareerpathId, gradeNo, 1, 1))
            評価グレードコンピテンシートータルリスト.Add(EvaluationGradeCompetencyTotalFactory.Create(db, CareerpathId, gradeNo, 1, 1))
            評価グレード総合リスト.Add(EvaluationGradeTotalFactory.Create(db, CareerpathId, gradeNo, 1))

            For stageNo As Integer = 1 To G.MAX_STAGE_COUNT
                評価グレード総合ステージリスト.Add(EvaluationGradeTotalStageFactory.Create(db, CareerpathId, gradeNo, stageNo, 1))
            Next
        Next

        Dim dataSet = New EvaluationGradeDataSet With {
            .評価グレード目標上期リスト = 評価グレード目標上期リスト,
            .評価グレード目標下期リスト = 評価グレード目標下期リスト,
            .評価グレードコアバリューリスト = 評価グレードコアバリューリスト,
            .評価グレードコンピテンシーリスト = 評価グレードコンピテンシーリスト,
            .評価グレードコンピテンシートータルリスト = 評価グレードコンピテンシートータルリスト,
            .評価グレード総合リスト = 評価グレード総合リスト,
            .評価グレード総合ステージリスト = 評価グレード総合ステージリスト
        }
        Return dataSet
    End Function

    Public Shared Function CreateTargetDataSet(db As ApplicationDbContext, 年度評価個人設定Id As Integer, 期 As Integer) As TargetDataSet
        Dim 目標評価管理 = TargetFactory.Create(db, 年度評価個人設定Id, 期)
        Dim 目標評価リスト = New List(Of 目標評価)
        Dim 目標評価達成基準リスト = New List(Of 目標評価達成基準)

        目標評価リスト.add(TargetDetailFactory.Create(db, 年度評価個人設定Id, 期, 1, 25, 1, 1, 1))
        目標評価リスト.add(TargetDetailFactory.Create(db, 年度評価個人設定Id, 期, 2, 25, 1, 1, 1))
        目標評価リスト.Add(TargetDetailFactory.Create(db, 年度評価個人設定Id, 期, 3, 50, 1, 1, 1))

        For Each target In 目標評価リスト
            For aNo As Integer = 1 To G.MAX_TARGET_ACHIEVEMENT
                Dim ach = TargetAchievementFactory.Create(db, target.Id, aNo)
                目標評価達成基準リスト.Add(ach)
            Next
        Next

        Dim dataSet = New TargetDataSet With {
            .目標評価管理 = 目標評価管理,
            .目標評価リスト = 目標評価リスト,
            .目標評価達成基準リスト = 目標評価達成基準リスト
        }
        Return dataSet
    End Function

    Public Shared Function CreateCompetencyDataSet(db As ApplicationDbContext, 年度個人設定管理Id As Integer, careerPathDataSet As CareerPathDataSet) As CompetencyDataSet
        Dim コンピテンシー目標評価管理 = CompetencyFactory.Create(db, 年度個人設定管理Id)
        Dim コンピテンシー目標評価リスト = New List(Of コンピテンシー目標評価)

        Dim キャリアパスステージコンピテンシーリストステージ1 = careerPathDataSet.キャリアパスステージコンピテンシーリスト.FindAll(Function(m) m.ステージコード = 1)

        For Each comp In キャリアパスステージコンピテンシーリストステージ1
            コンピテンシー目標評価リスト.Add(CompetencyDetailFactory.Create(
                db,
                年度個人設定管理Id,
                comp.コンピテンシーNo,
                comp.コンピテンシー項目Id,
                New List(Of Integer)(New Integer() {1, 2, 3, 4, 5}),
                New List(Of Integer)(New Integer() {1, 2, 3, 4, 5}),
                New List(Of Integer)(New Integer() {1, 2, 3, 4, 5})
            ))
        Next

        Dim dataSet = New CompetencyDataSet With {
            .コンピテンシー目標評価管理 = コンピテンシー目標評価管理,
            .コンピテンシー目標評価リスト = コンピテンシー目標評価リスト
        }
        Return dataSet
    End Function

    Public Shared Function CreateCoreValueDataSet(
        db As ApplicationDbContext,
        年度評価個人評価Id As Integer,
        userDataSet As UserDataSet
    ) As CoreValueDataSet
        Dim コアバリュー360評価者リスト = New List(Of コアバリュー360評価者)
        Dim コアバリュー最終評価詳細リスト = New List(Of コアバリュー最終評価詳細)
        Dim コアバリュー評価リスト = New List(Of コアバリュー評価)
        Dim コアバリュー評価詳細リスト = New List(Of コアバリュー評価詳細)

        コアバリュー360評価者リスト.Add(CoreValue360Factory.Create(db, 年度評価個人評価Id, userDataSet._1次評価者.Id))
        コアバリュー360評価者リスト.Add(CoreValue360Factory.Create(db, 年度評価個人評価Id, userDataSet._2次評価者.Id))

        コアバリュー評価リスト.Add(CoreValueFactory.Create(db, 年度評価個人評価Id, userDataSet.評価対象者.Id))
        コアバリュー評価リスト.Add(CoreValueFactory.Create(db, 年度評価個人評価Id, userDataSet._1次評価者.Id))
        コアバリュー評価リスト.Add(CoreValueFactory.Create(db, 年度評価個人評価Id, userDataSet._2次評価者.Id))

        For Each coreValue In コアバリュー評価リスト
            For coNo As Integer = 1 To G.MAX_COREVALUE_COUNT
                コアバリュー評価詳細リスト.Add(CoreValueDetailFactory.Create(db, coreValue.Id, coNo, 1))
            Next
        Next

        For coNo As Integer = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー最終評価詳細リスト.Add(CoreValueDetailFinalFactory.Create(db, 年度評価個人評価Id, coNo, 1, 1))
        Next

        Dim dataSet = New CoreValueDataSet With {
            .コアバリュー360評価者リスト = コアバリュー360評価者リスト,
            .コアバリュー最終評価詳細リスト = コアバリュー最終評価詳細リスト,
            .コアバリュー評価リスト = コアバリュー評価リスト,
            .コアバリュー評価詳細リスト = コアバリュー評価詳細リスト
        }
        Return dataSet
    End Function

    Public Shared Async Function CreateAssessmentDataSet(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        careerPathDataSet As CareerPathDataSet,
        userDataSet As UserDataSet
    ) As Task(Of AssessmentDataSet)
        Dim integratedAssessmentQuerySQL = New IntegratedAssessmentQuerySQL(db)
        Dim 年度総合評価 = Nothing
        Try
            年度総合評価 = Await integratedAssessmentQuerySQL.GetAssessmentDbAsync(2020, userDataSet.評価対象者.Id)
        Catch ex As ResourceNotFoundException
        End Try

        If 年度総合評価 Is Nothing Then
            年度総合評価 = AnnualAssessmentFactory.Create(db, corpSEQ, userDataSet.評価対象者.Id)
        End If

        Dim 年度評価個人設定 = AnnualAssessmentSettingFactory.Create(
            db,
            corpSEQ,
            careerPathDataSet.キャリアパス.Id,
            userDataSet.評価対象者.Id,
            userDataSet._1次評価者.Id,
            userDataSet._2次評価者.Id,
            careerPathDataSet.支払データセット.会計給与.Id,
            careerPathDataSet.支払データセット.会計賞与.Id,
            True,
            careerPathDataSet.支払データセット.会計固定手当リスト(0).Id,
            careerPathDataSet.支払データセット.会計連動手当リスト(0).Id
        )
        Dim 年度評価個人進捗 = AnnualAssessmentProgressFactory.Create(db, 年度評価個人設定.Id)

        Dim グレード評価データセット = CreateEvaluationGradeDataSet(db, careerPathDataSet.キャリアパス.Id)

        Dim 上期目標データセット = CreateTargetDataSet(db, 年度評価個人設定.Id, G.HALF_FIRST)
        Dim 下期目標データセット = CreateTargetDataSet(db, 年度評価個人設定.Id, G.HALF_SECOND)
        Dim コアバリューデータセット = CreateCoreValueDataSet(db, 年度評価個人設定.Id, userDataSet)
        Dim コンピテンシーデータセット = CreateCompetencyDataSet(db, 年度評価個人設定.Id, careerPathDataSet)

        Dim dataSet = New AssessmentDataSet With {
            .年度総合評価 = 年度総合評価,
            .年度評価個人設定 = 年度評価個人設定,
            .年度評価個人進捗 = 年度評価個人進捗,
            .グレード評価データセット = グレード評価データセット,
            .上期目標データセット = 上期目標データセット,
            .下期目標データセット = 下期目標データセット,
            .コアバリューデータセット = コアバリューデータセット,
            .コンピテンシーデータセット = コンピテンシーデータセット
        }
        Return dataSet
    End Function

    Public Shared Function CreateCompanyCompetencyDataSet(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        評価回数 As Integer
    ) As CompanyCompetencyDataSet
        Dim コンピテンシーリスト = New List(Of コンピテンシー会社)
        For i As Integer = 1 To G.MAX_COMPETENCY_COUNT
            Dim detail = CompanyCompetencyFactory.Create(db, corpSEQ, 評価回数)
            コンピテンシーリスト.Add(detail)
        Next

        Dim dataSet = New CompanyCompetencyDataSet With {
            .コンピテンシーリスト = コンピテンシーリスト
        }

        Return dataSet
    End Function

    Public Shared Function CreateCompanyCoreValueDataSet(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        評価回数 As Integer
    ) As CompanyCoreValueDataSet

        Dim コアバリュー目標 = CompanyCoreValueFactory.Create(db, corpSEQ, 評価回数)

        Dim コアバリュー目標詳細リスト = New List(Of コアバリュー目標詳細)
        For i As Integer = 1 To G.MAX_COREVALUE_COUNT
            Dim detail = CompanyCoreValueDetailFactory.Create(db, コアバリュー目標.Id, i)
            コアバリュー目標詳細リスト.Add(detail)
        Next

        Dim dataSet = New CompanyCoreValueDataSet With {
            .コアバリュー目標 = コアバリュー目標,
            .コアバリュー目標詳細リスト = コアバリュー目標詳細リスト
        }

        Return dataSet
    End Function

    Public Shared Async Function CreateEvaluationDataSet(
        db As ApplicationDbContext,
        事業所SEQ As Integer,
        評価回数 As Integer,
        評価回数設定 As Integer,
        ユーザデータセット As UserDataSet
    ) As Task(Of EvaluationDataSet)
        Dim 目標管理評価回数 As Integer = 2

        Dim コアバリューデータセット = CreateCompanyCoreValueDataSet(db, 事業所SEQ, 評価回数)
        Dim コンピテンシーデータセット = CreateCompanyCompetencyDataSet(db, 事業所SEQ, 評価回数)

        Dim キャリアパスデータセット = CreateCareerPathDataSet(
            db,
            事業所SEQ,
            評価回数,
            評価回数設定,
            目標管理評価回数,
            コンピテンシーデータセット
        )

        Dim アセスメントデータセット = Await CreateAssessmentDataSet(
            db,
            事業所SEQ,
            キャリアパスデータセット,
            ユーザデータセット
        )

        Dim dataSet = New EvaluationDataSet With {
            .コンピテンシーデータセット = コンピテンシーデータセット,
            .コアバリューデータセット = コアバリューデータセット,
            .キャリアパスデータセット = キャリアパスデータセット,
            .アセスメントデータセット = アセスメントデータセット
        }
        Return dataSet
    End Function

    Public Shared Async Function CreateCompanyDataSet(
        db As ApplicationDbContext
    ) As Task(Of CompanyDataSet)
        Dim company = CompanyFactory.Create(db)
        Dim ユーザデータセット = Await CreateUserDataSet(db, company.事業所SEQ)

        Dim 評価回数 As Integer = 1
        Dim 評価回数設定 As Integer = 2
        Dim 評価1回目 = Await CreateEvaluationDataSet(
            db,
            company.事業所SEQ,
            評価回数,
            評価回数設定,
            ユーザデータセット
        )

        評価回数 = 2
        Dim 評価2回目 = Await CreateEvaluationDataSet(
            db,
            company.事業所SEQ,
            評価回数,
            評価回数設定,
            ユーザデータセット
)

        Dim dataSet = New CompanyDataSet With {
            .会社 = company,
            .ユーザデータセット = ユーザデータセット,
            .評価1回目 = 評価1回目,
            .評価2回目 = 評価2回目
        }
        Return dataSet
    End Function
End Class
