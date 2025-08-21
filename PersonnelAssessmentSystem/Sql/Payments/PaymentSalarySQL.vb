Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Transactions

Public Class PaymentSalarySQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentSalarySQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    Public Async Function GetSalaryDbAsync(paymentSalaryId As Integer) As Task(Of 会計給与)
        Dim salary = Await db.会計給与.FindAsync(paymentSalaryId)
        If salary Is Nothing Then
            Throw New ResourceNotFoundException("給料は存在しません。")
        End If

        Return salary
    End Function

    Public Async Function GetSalaryFormatDbAsync(paymentSalaryId As Integer) As Task(Of 会計給与)
        Dim salary = Await db.会計給与.FindAsync(paymentSalaryId)
        Return salary
    End Function

    ' [list] 給与 DB
    Public Async Function ListSalaryDbAsync(careerPathId As Integer) As Task(Of List(Of 会計給与))
        Dim items = Await (From salaries In db.会計給与
                           Where salaries.キャリアパスId = careerPathId
                           Order By salaries.コード).ToListAsync()

        Return items
    End Function

    ' [list] 給与ステージ DB
    Public Async Function ListSalaryStageDbAsync(paymentSalaryId As Integer, stageCount As Integer) As Task(Of List(Of 会計給与ステージ))
        Dim items = Await (From stages In db.会計給与ステージ
                           Where stages.会計給与Id = paymentSalaryId
                           Where stages.ステージコード <= stageCount
                           Order By stages.ステージコード).ToListAsync()

        Return items
    End Function

    ' [list] 給与 オプション
    Public Async Function ListSalaryOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim salaries = Await ListSalaryDbAsync(careerPathId)

        Dim items = New List(Of SelectListItem)
        For Each salary In salaries
            items.Add(New SelectListItem With {
                .Text = salary.給与体系名,
                .Value = salary.Id
            })
        Next

        Return items
    End Function

    ' [list] 給与
    Public Async Function ListSalaryAsync(careerPathId As Integer) As Task(Of List(Of SalaryViewModel))
        Dim list = New List(Of SalaryViewModel)
        Dim salaryDbs = Await ListSalaryDbAsync(careerPathId)

        For Each salaryDb In salaryDbs
            Dim salary = Await GetSalaryAsync(salaryDb.Id)
            list.Add(salary)
        Next

        Return list
    End Function

    ' [list] 給与ステージ
    Public Async Function ListSalaryStageAsync(paymentSalaryId As Integer, stageCount As Integer) As Task(Of List(Of SalaryStageViewModel))
        Dim salary = Await GetSalaryDbAsync(paymentSalaryId)
        Dim query1 = db.会計給与ステージ.Where(Function(m) m.会計給与Id = paymentSalaryId)
        Dim query2 = db.キャリアパスステージ.Where(Function(m) m.キャリアパスId = salary.キャリアパスId)
        Dim items = Await (From s In query1
                           Join c In query2 On c.ステージコード Equals s.ステージコード
                           Where s.会計給与Id = paymentSalaryId
                           Where s.ステージコード <= stageCount
                           Order By s.ステージコード
                           Select New SalaryStageViewModel With {
                               .ステージコード = s.ステージコード,
                               .ステージタイトル = c.ステージタイトル,
                               .ピッチ = s.ピッチ,
                               .ランク = s.ランク
                           }).ToListAsync()

        Return items
    End Function

    ' [get] 給与
    Public Async Function GetSalaryAsync(paymentSalaryId As Integer) As Task(Of SalaryViewModel)
        Dim salaryDb = Await GetSalaryDbAsync(paymentSalaryId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(salaryDb.キャリアパスId)
        Dim stages = Await ListSalaryStageAsync(salaryDb.Id, c.ステージ数)

        Dim maxRankNullable As Integer
        Dim salaryMaxRank As Integer
        If salaryDb IsNot Nothing Then
            maxRankNullable = salaryDb.MaxRank
            salaryMaxRank = If(maxRankNullable = 0, 1, maxRankNullable)
        Else
            salaryMaxRank = 1
        End If

        Dim v = New SalaryViewModel With {
            .Id = salaryDb.Id,
            .CareerPathId = salaryDb.キャリアパスId,
            .コード = salaryDb.コード,
            .給与体系名 = salaryDb.給与体系名,
            .年度 = c.年度,
            .ステージ数 = c.ステージ数,
            .ステージ一覧 = stages,
            .給与の形式 = salaryDb.給与の形式,
            .rankMaxCount = If(salaryDb.給与の形式 = 0, G.MONTHLY_RANK_COUNT, salaryMaxRank),
            .上がり幅 = salaryDb.上がり幅
        }
        Return v
    End Function

    ' [get] 給与 Empty
    Public Async Function GetEmptySalaryAsync(careerPathId As Integer) As Task(Of SalaryViewModel)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim stageDb = db.キャリアパスステージ.Where(Function(m) m.キャリアパスId = c.Id)

        Dim stage = New List(Of SalaryStageViewModel)
        For stageCode As Integer = 1 To c.ステージ数
            Dim title = ""
            Dim code = stageCode
            Dim s = stageDb.FirstOrDefault(Function(m) m.ステージコード = code)
            If s IsNot Nothing Then
                title = s.ステージタイトル
            End If
            stage.Add(New SalaryStageViewModel With {
                .ステージコード = stageCode,
                .ピッチ = 0,
                .ランク = 0,
                .ステージタイトル = title
            })
        Next

        Dim v = New SalaryViewModel With {
            .Id = 0,
            .コード = 0,
            .CareerPathId = careerPathId,
            .給与体系名 = "",
            .年度 = c.年度,
            .ステージ数 = c.ステージ数,
            .ステージ一覧 = stage
        }

        Return v
    End Function

    ' [update/create] 給与
    Public Async Function UpdateOrCreateSalaryAsync(viewModel As SalaryViewModel) As Task(Of 会計給与)
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 作成する
            If viewModel.Id = 0 Then
                Dim salary = Await CreateEmptySalaryAsync(viewModel)
                viewModel.Id = salary.Id
            End If

            ' 更新する
            Await UpdateSalaryAsync(viewModel)

            ' コミットする
            transaction.Complete()
        End Using

        ' 更新後の会計給与を取得する
        Dim s = Await GetSalaryDbAsync(viewModel.Id)
        Return s
    End Function

    ' [create] 給与
    Private Async Function CreateEmptySalaryAsync(viewModel As SalaryViewModel) As Task(Of 会計給与)
        Dim salaries = Await ListSalaryDbAsync(viewModel.CareerPathId)

        ' コードは現在のコード+1を最大値とする
        Dim maxCode = 1
        If salaries.Count <> 0 Then
            maxCode = salaries.Max(Function(s) s.コード) + 1
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)

            Dim salary = db.会計給与.Add(New 会計給与 With {
                .キャリアパスId = viewModel.CareerPathId,
                .コード = maxCode,
                .給与体系名 = "",
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID,
                .給与の形式 = viewModel.給与の形式,
                .上がり幅 = viewModel.上がり幅,
                .MaxRank = If(viewModel.rankMaxCount Is Nothing, 0, viewModel.rankMaxCount)
            })

            For stageCode As Integer = 1 To G.MAX_STAGE_COUNT
                db.会計給与ステージ.Add(New 会計給与ステージ With {
                    .会計給与Id = salary.Id,
                    .ステージコード = stageCode,
                    .ピッチ = 0,
                    .ランク = 0
                })
            Next

            Await db.SaveChangesAsync()

            ' コミット
            transaction.Complete()

            Return salary
        End Using
    End Function

    ' [update] 給与
    Public Async Function UpdateSalaryAsync(viewModel As SalaryViewModel) As Task
        ' 給与
        Dim salaryDb = Await GetSalaryDbAsync(viewModel.Id)
        salaryDb.給与体系名 = viewModel.給与体系名
        salaryDb.更新日時 = ModelUpdateUtil.GetNowTime
        salaryDb.更新者Id = ModelUpdateUtil.GetUserID
        salaryDb.給与の形式 = viewModel.給与の形式
        salaryDb.上がり幅 = viewModel.上がり幅
        salaryDb.MaxRank = If(viewModel.rankMaxCount Is Nothing, 0, viewModel.rankMaxCount)

        ' 給与ステージ
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(salaryDb.キャリアパスId)
        Dim stagesDb = Await ListSalaryStageDbAsync(salaryDb.Id, c.ステージ数)

        ' - ステージコードとステージの辞書を作成
        Dim mapCode2Stage = New Dictionary(Of Integer, SalaryStageViewModel)
        For Each stage In viewModel.ステージ一覧
            mapCode2Stage(stage.ステージコード) = stage
        Next

        ' - ステージ更新
        For Each stageDb In stagesDb
            If mapCode2Stage.ContainsKey(stageDb.ステージコード) Then
                Dim s = mapCode2Stage(stageDb.ステージコード)
                stageDb.ピッチ = s.ピッチ
                stageDb.ランク = s.ランク
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 給与
    Public Async Function DeleteSalaryAsync(paymentSalaryId As Integer) As Task
        ' 給与
        Dim salaryDb = Await GetSalaryDbAsync(paymentSalaryId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(salaryDb.キャリアパスId)
        Dim stagesDb = Await ListSalaryStageDbAsync(salaryDb.Id, G.MAX_STAGE_COUNT)

        ' 給与ステージ
        For Each stageDb In stagesDb
            db.会計給与ステージ.Remove(stageDb)
        Next

        ' 給与
        db.会計給与.Remove(salaryDb)

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 給与
    Public Async Function CopySalaryAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim salaries = Await ListSalaryDbAsync(careerPathIdCopyFrom)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            For Each salaryCopyFrom In salaries
                Dim salaryCopyTo = db.会計給与.Add(New 会計給与 With {
                    .キャリアパスId = careerPathIdCopyTo,
                    .コード = salaryCopyFrom.コード,
                    .給与体系名 = salaryCopyFrom.給与体系名,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })

                Await db.SaveChangesAsync()

                Dim stages = Await ListSalaryStageDbAsync(salaryCopyFrom.Id, G.MAX_STAGE_COUNT)
                For Each stage In stages
                    db.会計給与ステージ.Add(New 会計給与ステージ With {
                    .会計給与Id = salaryCopyTo.Id,
                    .ステージコード = stage.ステージコード,
                    .ピッチ = stage.ピッチ,
                    .ランク = stage.ランク
                })
                Next
            Next

            Await db.SaveChangesAsync()

            ' コミット
            transaction.Complete()

        End Using
    End Function

    Public Async Function ListNumberOfRankAsync() As Task(Of List(Of SelectListItem))

        Dim items = New List(Of SelectListItem)
        For i As Integer = 1 To G.MAX_RANK_COUNT
            items.Add(New SelectListItem With {
                .Text = i,
                .Value = i
            })
        Next i

        Return items
    End Function

    Public Async Function ListBasicSalaryOptionAsync(careerPathId As Integer) As Task(Of List(Of BasicSalaryViewModel))
        Dim salaries = Await ListSalaryDbAsync(careerPathId)

        Dim items = New List(Of BasicSalaryViewModel)
        For Each salary In salaries
            items.Add(New BasicSalaryViewModel With {
                .Text = salary.給与体系名,
                .Value = salary.Id,
                .IsSalaryFormatHourly = salary.給与の形式
            })
        Next

        Return items
    End Function
End Class

