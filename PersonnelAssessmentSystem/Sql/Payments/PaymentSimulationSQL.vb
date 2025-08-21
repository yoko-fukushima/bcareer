Imports System.Transactions
Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class PaymentSimulationSQL

    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentSimulationSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly paymentLib As PaymentLib
    Private ReadOnly paymentSQL As PaymentSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly salarySQL As PaymentSalarySQL

    Sub New(db)
        Me.db = db
        paymentLib = New PaymentLib(db)
        paymentSQL = New PaymentSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        salarySQL = New PaymentSalarySQL(db)
    End Sub

    ' [list] 会計シミュレーション DB
    Public Async Function ListSimulationDbAsync(careerPathId As Integer) As Task(Of List(Of 会計シミュレーション))
        Dim sims = Await db.会計シミュレーション.Where(Function(m) m.キャリアパスId = careerPathId).ToListAsync

        Return sims
    End Function

    ' [get] 会計シミュレーション DB
    Public Async Function GetSimulationDbAsync(id As Integer) As Task(Of 会計シミュレーション)
        Dim sim = Await db.会計シミュレーション.FirstOrDefaultAsync(Function(m) m.Id = id)

        If sim Is Nothing Then
            Throw New ResourceNotFoundException("会計シミュレーションが存在しません。")
        End If

        Return sim
    End Function

    ' [list] 会計シミュレーションステージ DB
    Private Async Function ListSimulationStagesDbAsync(id As Integer, Optional max As Integer = G.MAX_STAGE_COUNT) As Task(Of List(Of 会計シミュレーションステージ))
        Dim simStages = Await (From stages In db.会計シミュレーションステージ
                               Where stages.会計シミュレーションId = id
                               Where stages.ステージコード <= max
                               Order By stages.ステージコード
                              ).ToListAsync
        Return simStages
    End Function

    ' [list] 会計シミュレーション オプション
    Public Async Function ListSimulationsOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim sims = Await ListSimulationDbAsync(careerPathId)

        Dim items = New List(Of SelectListItem)
        For Each sim In sims
            items.Add(New SelectListItem With {
                .Text = sim.シミュレーション名,
                .Value = sim.Id
            })
        Next

        Return items
    End Function

    ' [list] ランクステージ一覧
    Private Function ListRankStage(
        stages As List(Of SimulationStageViewModel),
        bonusType As Integer,
        firstGrade As Integer,
        secondGrade As Integer,
        paymentMonths As Decimal
    ) As List(Of SimulationRankViewModel)
        Dim list = New List(Of SimulationRankViewModel)

        For rank As Integer = G.MAX_RANK_COUNT To 1 Step rank - 1
            Dim incomeStages = New List(Of SimulationRankStageViewModel)
            For Each stage In stages
                Dim v = paymentSQL.GetEmployeePaymentAsync(
                paymentLib,
                False,
                0,
                0,
                0,
                stage.SalaryId,
                stage.Bonus1Id,
                stage.StaticId1,
                stage.StaticId2,
                stage.StaticId3,
                stage.StaticId4,
                stage.StaticId5,
                stage.DynamicId,
                bonusType,
                paymentMonths,
                stage.StageCode,
                rank,
                firstGrade,
                secondGrade,
                stage.ApplyDynamic,
                True,
                True,
                True,
                True
            )
                If (stage.SalaryFormatHourly = False AndAlso rank > G.MONTHLY_RANK_COUNT) OrElse
                   (stage.SalaryFormatHourly = True AndAlso rank > stage.RankMaxCount) Then
                    incomeStages.Add(New SimulationRankStageViewModel With {
                        .BonusHalf = -1,
                        .BonusYear = -1,
                        .DynamicAllowanceMonth = -1,
                        .DynamicAllowanceYear = -1,
                        .IncomeMonth = -1,
                        .IncomeYear = -1,
                        .SalaryMonth = -1,
                        .SalaryYear = -1,
                        .Total = -1
                    })
                Else
                    Dim totalIncome As Integer
                    If stage.SalaryFormatHourly = False Then
                        totalIncome = paymentLib.CalculateYearWithAjusted(
                        v.基本給,
                        v.調整賞与含まない賞与_上期,
                        v.調整賞与含まない賞与_下期,
                        v.固定,
                        v.連動,
                        v.調整給額,
                        v.調整賞与1,
                        v.調整賞与2
                    )
                    Else
                        If stage.WorkingDays IsNot Nothing AndAlso stage.SalaryPerHour IsNot Nothing Then
                            totalIncome = v.基本給 * stage.WorkingDays * stage.SalaryPerHour
                        End If
                    End If

                    incomeStages.Add(New SimulationRankStageViewModel With {
                    .BonusHalf = (v.調整賞与含まない賞与_上期 + v.調整賞与含まない賞与_下期) / 2,
                    .BonusYear = v.調整賞与含まない賞与_上期 + v.調整賞与含まない賞与_下期,
                    .DynamicAllowanceMonth = v.連動,
                    .DynamicAllowanceYear = v.連動 * 12,
                    .IncomeMonth = v.調整給を含まない給与,
                    .IncomeYear = v.調整給を含まない給与 * 12,
                    .SalaryMonth = v.基本給,
                    .SalaryYear = v.基本給 * 12,
                    .Total = totalIncome
                })
                End If
            Next

            list.Add(New SimulationRankViewModel With {
                .ランク = rank,
                .ステージ = incomeStages
            })
        Next

        Return list
    End Function

    ' [get] 賞与 係数
    Private Function GetBonusFactor(bonusId As Integer?, stageCode As Integer, grade As Integer) As Double
        Dim factor = 0

        Dim bonus = paymentLib.GetBonus(bonusId)
        If bonus Is Nothing Then
            Return factor
        End If
        Dim bonusStage = bonus.ステージ一覧.Find(Function(s) s.ステージコード = stageCode)
        If bonusStage IsNot Nothing Then
            Dim stageGrade = bonusStage.グレード一覧.Find(Function(g) g.グレードNo = grade)
            If stageGrade IsNot Nothing Then
                factor = stageGrade.係数
            End If
        End If

        Return factor
    End Function

    ' [list] 賞与ステージ一覧
    Private Function ListBonusStage(
        stages As List(Of SimulationStageViewModel),
        bonusType As Integer,
        firstGrade As Integer,
        secondGrade As Integer,
        paymentMonths As Decimal
    ) As List(Of SimulationBonusViewModel)
        Dim list = New List(Of SimulationBonusViewModel)

        For rank As Integer = G.MAX_RANK_COUNT To 1 Step rank - 1
            Dim incomeStages = New List(Of SimulationBonusStageViewModel)
            For Each stage In stages
                Dim salaryMonth = paymentLib.CalculateMonthFromIdsWithAjusted(
                    stage.SalaryId,
                    stage.StaticId1,
                    stage.StaticId2,
                    stage.StaticId3,
                    stage.StaticId4,
                    stage.StaticId5,
                    stage.DynamicId,
                    stage.ApplyDynamic,
                    0,
                    stage.StageCode,
                    rank
                )
                Dim v1 = paymentLib.CalculateBonus(stage.Bonus1Id, stage.StageCode, bonusType, firstGrade, salaryMonth, paymentMonths)
                Dim v2 = paymentLib.CalculateBonus(stage.Bonus1Id, stage.StageCode, bonusType, secondGrade, salaryMonth, paymentMonths)
                Dim factor = GetBonusFactor(stage.Bonus1Id, stage.StageCode, firstGrade)
                If (stage.SalaryFormatHourly = False AndAlso rank > G.MONTHLY_RANK_COUNT) Then
                    incomeStages.Add(New SimulationBonusStageViewModel With {
                        .BonusFactor = -1,
                        .BonusHalf = -1,
                        .BonusYear = -1
                    })
                ElseIf (stage.SalaryFormatHourly = True AndAlso rank > stage.RankMaxCount) Then
                    incomeStages.Add(New SimulationBonusStageViewModel With {
                        .BonusFactor = -1,
                        .BonusHalf = -1,
                        .BonusYear = -1
                    })
                Else
                    incomeStages.Add(New SimulationBonusStageViewModel With {
                   .BonusFactor = factor,
                   .BonusHalf = (v1 + v2) / 2,
                   .BonusYear = v1 + v2
                })
                End If
            Next

            list.Add(New SimulationBonusViewModel With {
                .ランク = rank,
                .ステージ = incomeStages
            })
        Next

        Return list
    End Function

    ' [get] 固定手当
    Private Function GetStaticAllowance(id As Integer?) As SimulationSaticAllowanceStageViewModel
        Dim a = paymentLib.GetStaticAllowance(id)
        If a Is Nothing Then
            Dim v = New SimulationSaticAllowanceStageViewModel With {
                .Name = "-",
                .SaticAllowanceMonth = 0,
                .SaticAllowanceYear = 0
            }
            Return v
        Else
            Dim value = paymentLib.GetStaticAllowanceValue(id)
            Dim v = New SimulationSaticAllowanceStageViewModel With {
                .Name = a.固定手当名,
                .SaticAllowanceMonth = value,
                .SaticAllowanceYear = value * 12
            }
            Return v
        End If
    End Function

    ' [list] 固定手当ステージ一覧
    Private Function ListStaticAllowanceStage(stages As List(Of SimulationStageViewModel)) As List(Of SimulationSaticAllowanceViewModel)
        Dim list = New List(Of SimulationSaticAllowanceViewModel)

        Dim s1 = New List(Of SimulationSaticAllowanceStageViewModel)
        Dim s2 = New List(Of SimulationSaticAllowanceStageViewModel)
        Dim s3 = New List(Of SimulationSaticAllowanceStageViewModel)
        Dim s4 = New List(Of SimulationSaticAllowanceStageViewModel)
        Dim s5 = New List(Of SimulationSaticAllowanceStageViewModel)
        For Each stage In stages
            s1.Add(GetStaticAllowance(stage.StaticId1))
            s2.Add(GetStaticAllowance(stage.StaticId2))
            s3.Add(GetStaticAllowance(stage.StaticId3))
            s4.Add(GetStaticAllowance(stage.StaticId4))
            s5.Add(GetStaticAllowance(stage.StaticId5))
        Next
        list.Add(New SimulationSaticAllowanceViewModel With {.ステージ = s1})
        list.Add(New SimulationSaticAllowanceViewModel With {.ステージ = s2})
        list.Add(New SimulationSaticAllowanceViewModel With {.ステージ = s3})
        list.Add(New SimulationSaticAllowanceViewModel With {.ステージ = s4})
        list.Add(New SimulationSaticAllowanceViewModel With {.ステージ = s5})

        Return list
    End Function

    ' [list] ステージ一覧
    Private Async Function ListStage(id As Integer, careerPathId As Integer) As Task(Of List(Of SimulationStageViewModel))
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim stageDbs = Await ListSimulationStagesDbAsync(id, careerPathDb.ステージ数)
        Dim careerPathStagesDbs = Await careerPathSQL.ListCareerPathStagesDbAsync(careerPathId, careerPathDb.ステージ数)

        Dim stages = New List(Of SimulationStageViewModel)
        For Each stageDb In stageDbs
            ' ステージタイトル
            Dim title = ""
            Dim salaryFormat As Boolean = False
            Dim rankMaxCount As Integer = 0
            Dim careerPathStage = careerPathStagesDbs.Find(Function(m) m.ステージコード = stageDb.ステージコード)

            If careerPathStage IsNot Nothing Then
                title = careerPathStage.ステージタイトル
            End If

            If stageDb.給与Id IsNot Nothing Then
                Dim salary = Await salarySQL.GetSalaryAsync(stageDb.給与Id)
                salaryFormat = If(salary.給与の形式 = 1, True, False)
                rankMaxCount = salary.rankMaxCount
            End If

            stages.Add(New SimulationStageViewModel With {
                .StageTitle = title,
                .ApplyDynamic = stageDb.連動手当適用,
                .DynamicId = stageDb.連動手当Id,
                .StaticId1 = stageDb.固定手当1Id,
                .StaticId2 = stageDb.固定手当2Id,
                .StaticId3 = stageDb.固定手当3Id,
                .StaticId4 = stageDb.固定手当4Id,
                .StaticId5 = stageDb.固定手当5Id,
                .SalaryId = stageDb.給与Id,
                .Bonus1Id = stageDb.賞与1Id,
                .Bonus2Id = stageDb.賞与2Id,
                .Bonus3Id = stageDb.賞与3Id,
                .Bonus4Id = stageDb.賞与4Id,
                .Bonus5Id = stageDb.賞与5Id,
                .StageCode = stageDb.ステージコード,
                .SalaryFormatHourly = salaryFormat,
                .SalaryPerHour = stageDb.所定労働時間,
                .WorkingDays = stageDb.労働日数,
                .RankMaxCount = rankMaxCount
            })
        Next

        Return stages
    End Function

    ' [get] 会計シミュレーション
    Public Async Function GetSimulationAsync(id As Integer) As Task(Of SimulationViewModel)
        Dim sim = Await GetSimulationDbAsync(id)

        Await paymentLib.Init(sim.キャリアパスId)

        Dim ステージ一覧 = Await ListStage(id, sim.キャリアパスId)
        Dim 固定手当ステージ一覧 = ListStaticAllowanceStage(ステージ一覧)
        Dim ランクステージ一覧 = ListRankStage(
            ステージ一覧,
            sim.賞与支払い方法,
            sim.上期評価,
            sim.下期評価,
            sim.賞与支払い月数
        )
        Dim 賞与ステージ一覧 = ListBonusStage(
            ステージ一覧,
            sim.賞与支払い方法,
            sim.上期評価,
            sim.下期評価,
            sim.賞与支払い月数
        )

        Dim s = New SimulationViewModel With {
            .Id = sim.Id,
            .CareerPathId = sim.キャリアパスId,
            .BonusPaymentMonth = sim.賞与支払い月数,
            .BonusPaymentType = sim.賞与支払い方法,
            .FirstRankCode = sim.上期評価,
            .SecondRankCode = sim.下期評価,
            .ステージ一覧 = ステージ一覧,
            .ランクステージ一覧 = ランクステージ一覧,
            .固定手当ステージ一覧 = 固定手当ステージ一覧,
            .賞与ステージ一覧 = 賞与ステージ一覧,
            .シミュレーション名 = sim.シミュレーション名
        }

        Return s
    End Function

    ' [create] 会計シミュレーション
    Public Async Function CreateSimulationAsync(careerPathId As Integer) As Task(Of 会計シミュレーション)
        Dim simDbs = Await ListSimulationDbAsync(careerPathId)

        ' シミュレーションNo は シミュレーションNo + 1 とする
        Dim maxCode = 1
        If simDbs.Count <> 0 Then
            maxCode = simDbs.Max(Function(s) s.シミュレーションNo) + 1
        End If

        Dim sim = db.会計シミュレーション.Add(New 会計シミュレーション With {
            .キャリアパスId = careerPathId,
            .シミュレーションNo = maxCode,
            .上期評価 = 1,
            .下期評価 = 1,
            .賞与支払い方法 = G.BONUS_TYPE_TABLE,
            .賞与支払い月数 = 6,
            .更新者Id = ModelUpdateUtil.GetUserID(),
            .更新日時 = ModelUpdateUtil.GetNowTime()
        })

        For stageCode As Integer = 1 To G.MAX_STAGE_COUNT
            db.会計シミュレーションステージ.Add(New 会計シミュレーションステージ With {
                .会計シミュレーションId = sim.Id,
                .ステージコード = stageCode,
                .連動手当適用 = False
            })
        Next

        Await db.SaveChangesAsync()

        Return sim
    End Function

    ' [update] 会計シミュレーション
    Public Async Function UpdateSimulationAsync(viewModel As SimulationViewModel) As Task(Of 会計シミュレーション)
        ' 会計シミュレーション更新
        Dim sim = Await GetSimulationDbAsync(viewModel.Id)
        sim.上期評価 = viewModel.FirstRankCode
        sim.下期評価 = viewModel.SecondRankCode
        sim.賞与支払い月数 = viewModel.BonusPaymentMonth
        sim.賞与支払い方法 = viewModel.BonusPaymentType
        sim.更新者Id = ModelUpdateUtil.GetUserID()
        sim.更新日時 = ModelUpdateUtil.GetNowTime()
        sim.シミュレーション名 = viewModel.シミュレーション名

        ' マップ作成
        Dim mapNo2SimStage = New Dictionary(Of Integer, SimulationStageViewModel)
        For Each stage In viewModel.ステージ一覧
            mapNo2SimStage(stage.StageCode) = stage
        Next

        ' 会計シミュレーションステージ更新
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(viewModel.CareerPathId)
        Dim simStages = Await ListSimulationStagesDbAsync(viewModel.Id, careerPath.ステージ数)
        For Each stage In simStages
            If mapNo2SimStage.ContainsKey(stage.ステージコード) Then
                Dim s = mapNo2SimStage(stage.ステージコード)
                stage.給与Id = s.SalaryId
                stage.賞与1Id = s.Bonus1Id
                stage.賞与2Id = s.Bonus2Id
                stage.賞与3Id = s.Bonus3Id
                stage.賞与4Id = s.Bonus4Id
                stage.賞与5Id = s.Bonus5Id
                stage.連動手当Id = s.DynamicId
                stage.連動手当適用 = s.ApplyDynamic
                stage.固定手当1Id = s.StaticId1
                stage.固定手当2Id = s.StaticId2
                stage.固定手当3Id = s.StaticId3
                stage.固定手当4Id = s.StaticId4
                stage.固定手当5Id = s.StaticId5
                stage.所定労働時間 = s.SalaryPerHour
                stage.労働日数 = s.WorkingDays
            End If
        Next

        Await db.SaveChangesAsync()

        Return sim
    End Function

    ' [delete] 会計シミュレーション
    Public Async Function DeleteSimulationAsync(simulationId As Integer) As Task
        ' 会計シミュレーションステージを削除
        Dim simStages = Await ListSimulationStagesDbAsync(simulationId)
        For Each stage In simStages
            db.会計シミュレーションステージ.Remove(stage)
        Next

        ' 会計シミュレーションを削除
        Dim sim = Await GetSimulationDbAsync(simulationId)
        db.会計シミュレーション.Remove(sim)

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 会計シミュレーション
    Public Async Function CopySimulationAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim simDbs = Await ListSimulationDbAsync(careerPathIdCopyFrom)

        Dim paymentLibCopyFrom = New PaymentLib(db)
        Dim paymentLibCopyTo = New PaymentLib(db)
        Await paymentLibCopyFrom.Init(careerPathIdCopyFrom)
        Await paymentLibCopyTo.Init(careerPathIdCopyTo)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)

            For Each simCopyFrom In simDbs
                Dim simCopyTo = db.会計シミュレーション.Add(New 会計シミュレーション With {
                    .キャリアパスId = careerPathIdCopyTo,
                    .シミュレーションNo = simCopyFrom.シミュレーションNo,
                    .上期評価 = simCopyFrom.上期評価,
                    .下期評価 = simCopyFrom.下期評価,
                    .賞与支払い方法 = simCopyFrom.賞与支払い方法,
                    .賞与支払い月数 = simCopyFrom.賞与支払い月数,
                    .更新者Id = ModelUpdateUtil.GetUserID(),
                    .更新日時 = ModelUpdateUtil.GetNowTime()
                })
                Await db.SaveChangesAsync()

                Dim stages = Await ListSimulationStagesDbAsync(simCopyFrom.Id)

                For Each stage In stages
                    Dim 給与 = paymentLibCopyFrom.GetSalary(stage.賞与1Id)
                    Dim 賞与 = paymentLibCopyFrom.GetBonus(stage.賞与1Id)
                    Dim 固定手当1 = paymentLibCopyFrom.GetStaticAllowance(stage.固定手当1Id)
                    Dim 固定手当2 = paymentLibCopyFrom.GetStaticAllowance(stage.固定手当2Id)
                    Dim 固定手当3 = paymentLibCopyFrom.GetStaticAllowance(stage.固定手当3Id)
                    Dim 固定手当4 = paymentLibCopyFrom.GetStaticAllowance(stage.固定手当4Id)
                    Dim 固定手当5 = paymentLibCopyFrom.GetStaticAllowance(stage.固定手当5Id)
                    Dim 連動手当 = paymentLibCopyFrom.GetDynamicAllowance(stage.連動手当Id)

                    Dim 給与Id = paymentLibCopyTo.GetSalaryIdFromCode(給与)
                    Dim 賞与1Id = paymentLibCopyTo.GetBonusIdFromCode(賞与)
                    Dim 固定手当1Id = paymentLibCopyTo.GetStaticAllowanceIdFromCode(固定手当1)
                    Dim 固定手当2Id = paymentLibCopyTo.GetStaticAllowanceIdFromCode(固定手当2)
                    Dim 固定手当3Id = paymentLibCopyTo.GetStaticAllowanceIdFromCode(固定手当3)
                    Dim 固定手当4Id = paymentLibCopyTo.GetStaticAllowanceIdFromCode(固定手当4)
                    Dim 固定手当5Id = paymentLibCopyTo.GetStaticAllowanceIdFromCode(固定手当5)
                    Dim 連動手当Id = paymentLibCopyTo.GetDynamicAllowanceIdFromCode(連動手当)

                    db.会計シミュレーションステージ.Add(New 会計シミュレーションステージ With {
                        .会計シミュレーションId = simCopyTo.Id,
                        .ステージコード = stage.ステージコード,
                        .固定手当1Id = 固定手当1Id,
                        .固定手当2Id = 固定手当2Id,
                        .固定手当3Id = 固定手当3Id,
                        .固定手当4Id = 固定手当4Id,
                        .固定手当5Id = 固定手当5Id,
                        .給与Id = 給与Id,
                        .賞与1Id = 賞与1Id,
                        .連動手当Id = 連動手当Id,
                        .連動手当適用 = stage.連動手当適用
                    })
                Next
            Next

            Await db.SaveChangesAsync()

            transaction.Complete()

        End Using
    End Function
End Class

