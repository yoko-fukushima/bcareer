Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class AssessmentEmployeeSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("AssessmentEmployeeSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly sectionSQL As CorpSectionSQL
    Private ReadOnly positionSQL As CorpPositionSQL
    Private ReadOnly coreValueSQL As CoreValueSQL
    Private ReadOnly integratedAssessmentQuerySQL As IntegratedAssessmentQuerySQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
        userSQL = New UserSQL(db)
        employeeSQL = New EmployeeSQL(db)
        sectionSQL = New CorpSectionSQL(db)
        positionSQL = New CorpPositionSQL(db)
        coreValueSQL = New CoreValueSQL(db)
        integratedAssessmentQuerySQL = New IntegratedAssessmentQuerySQL(db)
    End Sub

    ' [get] 年度個人評価設定
    Public Async Function GetAssessmentEmployeeDbFromCareerPathAsync(careerPathId As Integer, userSEQ As Integer) As Task(Of 年度評価個人設定)
        Dim query = From a In db.年度評価個人設定
                    Where a.キャリアパスId = careerPathId
                    Where a.評価対象者SEQ = userSEQ

        Dim assessment = Await query.FirstOrDefaultAsync

        If assessment Is Nothing Then
            Throw New ResourceNotFoundException("年度評価個人設定が存在しません。")
        End If

        Return assessment
    End Function

    ' [get] 年度個人評価設定
    Public Async Function GetAssessmentEmployeeDbAsync(assessmentEmployeeId As Integer) As Task(Of 年度評価個人設定)
        Dim a = Await db.年度評価個人設定.FindAsync(assessmentEmployeeId)
        If a Is Nothing Then
            Throw New ResourceNotFoundException("年度評価個人設定が存在しません。")
        End If

        Return a
    End Function

    ' [get] 年度個人評価設定
    Public Async Function GetPrevRecentAssessmentEmployeeDbAsync(assessmentEmployeeId As Integer) As Task(Of 年度評価個人設定)
        Dim nowA = Await db.年度評価個人設定.FindAsync(assessmentEmployeeId)
        If nowA Is Nothing Then
            Throw New ResourceNotFoundException("年度評価個人設定が存在しません。")
        End If

        Dim nowC = Await careerPathSQL.GetCareerPathDbAsync(nowA.キャリアパスId)
        Dim query = From a In db.キャリアパス
                    Join b In db.年度評価個人設定 On b.キャリアパスId Equals a.Id
                    Where (a.年度 = nowC.年度 And a.評価回数 < nowC.評価回数) Or (a.年度 < nowC.年度)
                    Order By a.年度, a.評価回数
                    Select b
        Dim ass = Await query.FirstOrDefaultAsync

        ' Allow Nothing
        Return ass
    End Function

    ' [get] 年度個人評価設定
    Public Async Function GetAssessmentEmployeeDbAsync(careerPathId As Integer, userSEQ As Integer) As Task(Of 年度評価個人設定)
        Dim q = From e In db.年度評価個人設定
                Where e.キャリアパスId = careerPathId
                Where e.評価対象者SEQ = userSEQ

        Dim a = Await q.FirstOrDefaultAsync()

        If a Is Nothing Then
            Throw New ResourceNotFoundException("年度評価個人設定が存在しません。")
        End If

        Return a
    End Function

    ' [query: list] 個人評価
    Public Function QueryListAssessmentEmployee(corpSEQ As Integer) As IQueryable(Of 年度評価個人設定)
        Dim query = From annualEvaluation In db.年度評価個人設定 Where annualEvaluation.事業所SEQ = corpSEQ
        Return query
    End Function

    ' [query: list] 年度評価個人設定 最新の評価
    Public Function QueryListAssessmentEmployeeLast(corpSEQ As Integer) As IQueryable(Of 年度評価個人設定)
        ' ユーザごとに年度が一番大きいレコードを取得する
        Dim query1 = From ae1 In db.年度評価個人設定
                     Where ae1.事業所SEQ = corpSEQ
                     Join c1 In db.キャリアパス On ae1.キャリアパスId Equals c1.Id
                     Group By ae1.評価対象者SEQ Into cGroup = Group
                     Select New With {
                        Key 評価対象者SEQ,
                        .年度回数値 = cGroup.Max(Function(m) m.c1.年度 * 100 + m.c1.評価回数)
                     }

        Dim query2 = From ae2 In db.年度評価個人設定
                     Where ae2.事業所SEQ = corpSEQ
                     Join c2 In db.キャリアパス On ae2.キャリアパスId Equals c2.Id
                     Join aeSub In query1 On aeSub.評価対象者SEQ Equals ae2.評価対象者SEQ And (c2.年度 * 100 + c2.評価回数) Equals aeSub.年度回数値
                     Select ae2

        Return query2
    End Function

    ' [list] 年度個人評価設定
    Public Async Function ListAssessmentEmployeeDbAsync(careerPathId As Integer) As Task(Of List(Of 年度評価個人設定))
        Dim list = Await db.年度評価個人設定.Where(Function(m) m.キャリアパスId = careerPathId).ToListAsync

        Return list
    End Function

    ' [list] 社員一覧
    Public Async Function ListAssessmentEmployeesAsync(careerPathId As Integer) As Task(Of List(Of AssessmentEmployeeTableViewModel))
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        ' ユーザを取得
        Dim employees = Await employeeSQL.ListEmployeesAsync(c.事業所SEQ, True)
        Dim mapId2User = Await employeeSQL.DictId2EmployeesWithDeletedAsync(c.事業所SEQ)

        ' 評価を取得
        Dim assessments = Await ListAssessmentEmployeeDbAsync(careerPathId)
        Dim mapEmployeeId2Assessment = New Dictionary(Of Integer, 年度評価個人設定)
        For Each assessment In assessments
            mapEmployeeId2Assessment(assessment.評価対象者SEQ) = assessment
        Next

        ' ステージ一覧を取得
        Dim stages = Await careerPathSQL.ListCareerPathStageOptionsAsync(careerPathId)

        ' ユーザと評価を結合
        Dim list = New List(Of AssessmentEmployeeTableViewModel)
        For Each employee In employees
            If mapEmployeeId2Assessment.ContainsKey(employee.UserSEQ) Then
                ' 評価が開始されている場合
                Dim a = mapEmployeeId2Assessment(employee.UserSEQ)

                Dim ステージ名 = ""
                If a.期初ステージ IsNot Nothing Then
                    Dim stage = stages.Find(Function(m) m.Value = a.期初ステージ)
                    If stage IsNot Nothing Then
                        ステージ名 = stage.Text
                    End If
                End If

                Dim 評価 = "-"
                If a.評価必要フラグ Then
                    評価 = "〇"
                End If

                list.Add(New AssessmentEmployeeTableViewModel With {
                    .AssessmentEmployeeId = a.Id,
                    .ユーザSEQ = employee.UserSEQ,
                    .期初ステージ = a.期初ステージ,
                    .期初ステージ名 = ステージ名,
                    .期初ランク = a.期初ランク,
                    .氏名 = FormatUtil.UserName(employee.UserSEQ, mapId2User),
                    .社員番号 = employee.社員番号,
                    .評価 = 評価,
                    .部署 = employee.部署,
                    .評価者1 = FormatUtil.UserName(a.一次評価者SEQ, mapId2User),
                    .評価者2 = FormatUtil.UserName(a.二次評価者SEQ, mapId2User),
                    .追加フラグ = False,
                    .給与Id = a.給与Id,
                    .賞与1Id = a.賞与1Id,
                    .連動手当Id = a.連動手当Id,
                    .連動手当適用 = a.連動手当適用,
                    .固定手当1Id = a.固定手当1Id,
                    .固定手当2Id = a.固定手当2Id,
                    .固定手当3Id = a.固定手当3Id,
                    .固定手当4Id = a.固定手当4Id,
                    .固定手当5Id = a.固定手当5Id
                })
            Else
                ' 評価が開始されていない場合
                ' - 現在設定されているキャリアパスコードが異なる場合は、表示しない
                If employee.キャリアパスコード <> c.コード Then
                    Continue For
                End If

                ' - 削除されている場合は、表示しない
                If employee.削除フラグ Then
                    Continue For
                End If

                list.Add(New AssessmentEmployeeTableViewModel With {
                    .ユーザSEQ = employee.UserSEQ,
                    .社員番号 = employee.社員番号,
                    .氏名 = FormatUtil.UserName(employee.UserSEQ, mapId2User),
                    .評価 = "-",
                    .追加フラグ = True
                })
            End If
        Next

        Return list
    End Function

    ' [get] 年度評価個人設定
    Public Async Function GetAssessmentEmployeeAsync(assessmentEmployeeId As Integer) As Task(Of AssessmentEmployeeViewModel)
        Dim a = Await GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)
        Dim u = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)
        Dim 氏名 = FormatUtil.UserName(u)

        Dim v = New AssessmentEmployeeViewModel With {
            .Id = a.Id,
            .評価対象者SEQ = a.評価対象者SEQ,
            .キャリアパスId = a.キャリアパスId,
            .キャリアパスタイトル = c.キャリアパス名,
            .コアバリュー設定 = c.コアバリュー設定,
            .一次評価者SEQ = a.一次評価者SEQ,
            .二次評価者SEQ = a.二次評価者SEQ,
            .役職Id = a.役職Id,
            .部署Id = a.部署Id,
            .期初ステージ = a.期初ステージ,
            .期初ランク = a.期初ランク,
            .調整給 = a.調整給利用フラグ,
            .調整給額 = a.調整給額,
            .調整賞与1 = a.調整賞与1,
            .調整賞与2 = a.調整賞与2,
            .給与Id = a.給与Id,
            .賞与1Id = a.賞与1Id,
            .賞与2Id = a.賞与2Id,
            .賞与3Id = a.賞与3Id,
            .賞与4Id = a.賞与4Id,
            .賞与5Id = a.賞与5Id,
            .連動手当Id = a.連動手当Id,
            .固定手当1Id = a.固定手当1Id,
            .固定手当2Id = a.固定手当2Id,
            .固定手当3Id = a.固定手当3Id,
            .固定手当4Id = a.固定手当4Id,
            .固定手当5Id = a.固定手当5Id,
            .連動手当適用 = a.連動手当適用,
            .氏名 = 氏名,
            .評価必要フラグ = a.評価必要フラグ
        }

        Return v
    End Function

    ' [update] 年度評価個人設定
    Public Async Function UpdateAssessmentEmployeeAsync(
        a As AssessmentEmployeeViewModel
    ) As Task
        Dim aDb = Await GetAssessmentEmployeeDbAsync(a.Id)

        ' ユーザ
        aDb.一次評価者SEQ = a.一次評価者SEQ
        aDb.二次評価者SEQ = a.二次評価者SEQ

        ' 会社
        aDb.部署Id = a.部署Id
        aDb.役職Id = a.役職Id

        ' 支払
        aDb.給与Id = a.給与Id
        aDb.調整給利用フラグ = a.調整給
        aDb.調整給額 = a.調整給額
        aDb.調整賞与1 = a.調整賞与1
        aDb.調整賞与2 = a.調整賞与2
        aDb.賞与1Id = a.賞与1Id
        aDb.賞与2Id = a.賞与2Id
        aDb.賞与3Id = a.賞与3Id
        aDb.賞与4Id = a.賞与4Id
        aDb.賞与5Id = a.賞与5Id
        aDb.固定手当1Id = a.固定手当1Id
        aDb.固定手当2Id = a.固定手当2Id
        aDb.固定手当3Id = a.固定手当3Id
        aDb.固定手当4Id = a.固定手当4Id
        aDb.固定手当5Id = a.固定手当5Id
        aDb.連動手当Id = a.連動手当Id
        aDb.連動手当適用 = a.連動手当適用

        ' その他
        aDb.評価必要フラグ = a.評価必要フラグ
        aDb.期初ステージ = a.期初ステージ
        aDb.期初ランク = a.期初ランク

        Await db.SaveChangesAsync()
    End Function

    ' [create] 年度評価個人設定
    Public Async Function CreateAssessmentEmployeesAsync(
        careerPathId As Integer
    ) As Task
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        ' ユーザ
        Dim mapId2User = New Dictionary(Of Integer, EmployeeSQL.EmployeeListTmpViewModel)
        Dim employees = Await employeeSQL.ListEmployeesAsync(c.事業所SEQ)
        For Each e In employees
            mapId2User(e.UserSEQ) = e
        Next

        ' 会社
        Dim mapId2Position = Await positionSQL.DictPositionAsync(c.事業所SEQ)
        Dim mapId2Section = Await sectionSQL.DictSectionAsync(c.事業所SEQ)

        ' 支払 キャリアパス
        Dim paymentTo = New PaymentLib(db)
        Await paymentTo.Init(careerPathId)

        Dim users = Await ListAssessmentEmployeesAsync(careerPathId)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            For Each user In users
                If user.追加フラグ Then
                    Await CreateAssessmentEmployeeAsync(careerPathId, user.ユーザSEQ, mapId2User, mapId2Position, mapId2Section, paymentTo)
                End If
            Next

            ' コミット
            transaction.Complete()
        End Using
    End Function

    ' [create] 年度評価個人設定
    Public Async Function CreateAssessmentEmployeeAsync(
        careerPathId As Integer,
        userSEQ As Integer
    ) As Task
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        ' ユーザ
        Dim mapId2User = New Dictionary(Of Integer, EmployeeSQL.EmployeeListTmpViewModel)
        Dim employees = Await employeeSQL.ListEmployeesAsync(c.事業所SEQ)
        For Each e In employees
            mapId2User(e.UserSEQ) = e
        Next

        ' 会社
        Dim mapId2Position = Await positionSQL.DictPositionAsync(c.事業所SEQ)
        Dim mapId2Section = Await sectionSQL.DictSectionAsync(c.事業所SEQ)

        ' 支払 キャリアパス
        Dim paymentTo = New PaymentLib(db)
        Await paymentTo.Init(careerPathId)

        Await CreateAssessmentEmployeeAsync(careerPathId, userSEQ, mapId2User, mapId2Position, mapId2Section, paymentTo)
    End Function

    Private Async Function CreateAssessmentEmployeeAsync(
        careerPathId As Integer,
        userSEQ As Integer,
        mapId2User As Dictionary(Of Integer, EmployeeSQL.EmployeeListTmpViewModel),
        mapId2Position As Dictionary(Of Integer, 会社役職),
        mapId2Section As Dictionary(Of Integer, 会社部署),
        paymentTo As PaymentLib
    ) As Task
        Dim 一次評価者SEQ As Integer? = Nothing
        Dim 二次評価者SEQ As Integer? = Nothing
        Dim 役職Id As Integer? = Nothing
        Dim 部署Id As Integer? = Nothing
        Dim 期初ステージ As Integer? = Nothing
        Dim 期初ランク As Integer? = Nothing
        Dim 給与Id As Integer? = Nothing
        Dim 賞与1Id As Integer? = Nothing
        Dim 連動手当Id As Integer? = Nothing
        Dim 固定手当1Id As Integer? = Nothing
        Dim 固定手当2Id As Integer? = Nothing
        Dim 固定手当3Id As Integer? = Nothing
        Dim 固定手当4Id As Integer? = Nothing
        Dim 固定手当5Id As Integer? = Nothing
        Dim 連動手当適用 = False
        Dim 評価必要フラグ = True
        Dim 調整給利用フラグ = False
        Dim 調整給額 = 0
        Dim 調整賞与1 = 0
        Dim 調整賞与2 = 0

        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim recent = Await GetRecentAssessmentEmployeeAsync(c.年度, c.評価回数, c.コード, userSEQ)
        If recent IsNot Nothing Then
            ' ユーザを取得
            Dim employees = Await employeeSQL.ListEmployeesAsync(c.事業所SEQ)
            For Each e In employees
                mapId2User(e.UserSEQ) = e
            Next
            If mapId2User.ContainsKeyNullable(recent.一次評価者SEQ) Then
                一次評価者SEQ = recent.一次評価者SEQ
            End If
            If mapId2User.ContainsKeyNullable(recent.二次評価者SEQ) Then
                二次評価者SEQ = recent.二次評価者SEQ
            End If
            If mapId2User.ContainsKeyNullable(recent.一次評価者SEQ) Then
                一次評価者SEQ = recent.一次評価者SEQ
            End If
            If mapId2User.ContainsKeyNullable(recent.二次評価者SEQ) Then
                二次評価者SEQ = recent.二次評価者SEQ
            End If

            ' 会社
            If mapId2Position.ContainsKeyNullable(recent.役職Id) Then
                役職Id = recent.役職Id
            End If
            If mapId2Section.ContainsKeyNullable(recent.部署Id) Then
                部署Id = recent.部署Id
            End If

            ' 支払 最近のキャリアパス
            Dim paymentRecent = New PaymentLib(db)
            Await paymentRecent.Init(recent.キャリアパスId)

            Dim 給与 = paymentRecent.GetSalary(recent.給与Id)
            Dim 賞与 = paymentRecent.GetBonus(recent.賞与1Id)
            Dim 連動手当 = paymentRecent.GetDynamicAllowance(recent.連動手当Id)
            Dim 固定手当1 = paymentRecent.GetStaticAllowance(recent.固定手当1Id)
            Dim 固定手当2 = paymentRecent.GetStaticAllowance(recent.固定手当2Id)
            Dim 固定手当3 = paymentRecent.GetStaticAllowance(recent.固定手当3Id)
            Dim 固定手当4 = paymentRecent.GetStaticAllowance(recent.固定手当4Id)
            Dim 固定手当5 = paymentRecent.GetStaticAllowance(recent.固定手当5Id)

            給与Id = paymentTo.GetSalaryIdFromCode(給与)
            賞与1Id = paymentTo.GetBonusIdFromCode(賞与)
            連動手当Id = paymentTo.GetDynamicAllowanceIdFromCode(連動手当)
            固定手当1Id = paymentTo.GetStaticAllowanceIdFromCode(固定手当1)
            固定手当2Id = paymentTo.GetStaticAllowanceIdFromCode(固定手当2)
            固定手当3Id = paymentTo.GetStaticAllowanceIdFromCode(固定手当3)
            固定手当4Id = paymentTo.GetStaticAllowanceIdFromCode(固定手当4)
            固定手当5Id = paymentTo.GetStaticAllowanceIdFromCode(固定手当5)
            連動手当適用 = recent.連動手当適用
            調整給利用フラグ = recent.調整給利用フラグ
            調整給額 = recent.調整給額
            調整賞与1 = recent.調整賞与1
            調整賞与2 = recent.調整賞与2

            ' その他
            期初ステージ = recent.期初ステージ
            期初ランク = recent.期初ランク
            評価必要フラグ = recent.評価必要フラグ
        End If

        ' これより前に来期ステージと来期ランクが決定していた場合、期初ステージと期初ランクを更新する
        Try
            Dim ia = Await integratedAssessmentQuerySQL.GetPrevRecentAssessmentDbAsync(c.年度, userSEQ)
            If ia.来期ステージ IsNot Nothing And ia.来期ランク IsNot Nothing Then
                期初ステージ = ia.来期ステージ
                期初ランク = ia.来期ランク
            End If
        Catch ex As ResourceNotFoundException
            ' do Nothing
        End Try

        Dim newSetting = db.年度評価個人設定.Add(New 年度評価個人設定 With {
            .評価対象者SEQ = userSEQ,
            .キャリアパスId = careerPathId,
            .事業所SEQ = c.事業所SEQ,
            .一次評価者SEQ = 一次評価者SEQ,
            .二次評価者SEQ = 二次評価者SEQ,
            .役職Id = 役職Id,
            .部署Id = 部署Id,
            .期初ステージ = 期初ステージ,
            .期初ランク = 期初ランク,
            .調整給利用フラグ = 調整給利用フラグ,
            .調整給額 = 調整給額,
            .調整賞与1 = 調整賞与1,
            .調整賞与2 = 調整賞与2,
            .給与Id = 給与Id,
            .賞与1Id = 賞与1Id,
            .連動手当Id = 連動手当Id,
            .固定手当1Id = 固定手当1Id,
            .固定手当2Id = 固定手当2Id,
            .固定手当3Id = 固定手当3Id,
            .固定手当4Id = 固定手当4Id,
            .固定手当5Id = 固定手当5Id,
            .連動手当適用 = 連動手当適用,
            .評価必要フラグ = 評価必要フラグ,
            .更新日時 = ModelUpdateUtil.GetNowTime,
            .更新者Id = ModelUpdateUtil.GetUserID
        })

        Await db.SaveChangesAsync

        ' 360度評価をコピーする
        If recent IsNot Nothing Then
            Await coreValueSQL.CopyCoreValue360(recent.Id, newSetting.Id)
            Await db.SaveChangesAsync
        End If

    End Function

    Private Async Function GetRecentAssessmentEmployeeAsync(
        year As Integer,
        evaluationCount As Integer,
        careerPathCode As Integer,
        userSEQ As Integer
    ) As Task(Of 年度評価個人設定)

        Dim query = From a In db.年度評価個人設定
                    Join c In db.キャリアパス On a.キャリアパスId Equals c.Id
                    Where a.評価対象者SEQ = userSEQ
                    Where (c.年度 < year) Or (c.年度 = year And c.評価回数 < evaluationCount)
                    Where c.コード = careerPathCode
                    Order By c.年度 Descending, c.評価回数 Descending
                    Select a

        Dim assessment = Await query.FirstOrDefaultAsync

        Return assessment
    End Function

    ' [get] コアバリュー360評価者
    Public Async Function ListAssessmentEmployeeCoreValuesAsync(assessmentEmployeeId As Integer) As Task(Of AssessmentEmployeeCoreValuesViewModel)
        Dim a = Await GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)
        Dim e = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)

        ' 評価者一覧を取得する
        Dim 評価者一覧 = New List(Of AssessmentEmployeeCoreValueViewModel)
        Dim employees = Await employeeSQL.ListEmployeesAsync(a.事業所SEQ, False)
        Dim evaluators = Await coreValueSQL.ListCoreValues360DbAsync(a.Id)
        employees = employees.OrderBy(Function(m) m.削除フラグ).ToList

        For Each employee In employees
            If a.評価対象者SEQ <> employee.UserSEQ Then
                ' 評価フラグ
                Dim 評価フラグ As Boolean = evaluators.Exists(Function(s) s.評価者SEQ = employee.UserSEQ)

                Dim 氏名 = FormatUtil.UserName(employee)

                評価者一覧.Add(New AssessmentEmployeeCoreValueViewModel With {
                        .氏名 = 氏名,
                        .部署 = employee.部署,
                        .評価者SEQ = employee.UserSEQ,
                        .評価フラグ = 評価フラグ
                    })
            End If
        Next

        ' - 部署順で並び替える
        評価者一覧 = 評価者一覧.OrderBy(Function(x) x.部署).ThenBy(Function(m) m.退職フラグ).ToList()

        Dim v = New AssessmentEmployeeCoreValuesViewModel With {
            .AssessmentEmployeeId = assessmentEmployeeId,
            .UserSEQ = a.評価対象者SEQ,
            .キャリアパスタイトル = c.キャリアパス名,
            .評価対象者名 = FormatUtil.UserName(e),
            .評価者一覧 = 評価者一覧
        }
        Return v
    End Function

    ' [update] コアバリュー360評価者
    Public Async Function UpdateAssessmentEmployeeCoreValuesAsync(viewModel As AssessmentEmployeeCoreValuesViewModel) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim evaluators = Await coreValueSQL.ListCoreValues360DbAsync(viewModel.AssessmentEmployeeId)

            ' コアバリュー360評価者を削除
            For Each evaluator In evaluators
                db.コアバリュー360評価者.Remove(evaluator)
            Next

            ' コアバリュー360評価者を追加
            If viewModel.評価者一覧 IsNot Nothing Then
                For Each evaluator In viewModel.評価者一覧
                    If evaluator.評価フラグ Then
                        db.コアバリュー360評価者.Add(New コアバリュー360評価者 With {
                        .年度評価個人設定Id = viewModel.AssessmentEmployeeId,
                        .評価者SEQ = evaluator.評価者SEQ,
                        .更新者Id = ModelUpdateUtil.GetUserID,
                        .更新日時 = ModelUpdateUtil.GetNowTime
                    })
                    End If
                Next
            End If

            Await db.SaveChangesAsync()

            ' コミット
            transaction.Complete()
        End Using
    End Function

    ' [delete] 年度評価個人設定
    Public Async Function DeleteAssessmentEmployeeAsync(id As Integer) As Task
        Dim c = Await GetAssessmentEmployeeDbAsync(id)

        db.年度評価個人設定.Remove(c)

        Await db.SaveChangesAsync()
    End Function

    Public Async Function ListAssessmentEmployeesByUserSeqAsync(userSEQ As Integer) As Task(Of List(Of 年度評価個人設定))
        Return Await (From a In db.年度評価個人設定
                      Where a.評価対象者SEQ = userSEQ).ToListAsync
    End Function
End Class

