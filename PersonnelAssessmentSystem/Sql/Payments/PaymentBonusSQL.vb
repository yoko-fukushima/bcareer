Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class PaymentBonusSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentBonusSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly evaluationGradesSQL As EvaluationGradeSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
        evaluationGradesSQL = New EvaluationGradeSQL(db)
    End Sub

    Public Async Function GetBonusDbAsync(paymentBonusId As Integer) As Task(Of 会計賞与)
        Dim bonus = Await db.会計賞与.FindAsync(paymentBonusId)
        If bonus Is Nothing Then
            Throw New ResourceNotFoundException("賞与は存在しません。")
        End If

        Return bonus
    End Function

    ' [list] 賞与 DB
    Public Async Function ListBonusDbAsync(careerPathId As Integer) As Task(Of List(Of 会計賞与))
        Dim items = Await (From bonuses In db.会計賞与
                           Where bonuses.キャリアパスId = careerPathId
                           Order By bonuses.コード).ToListAsync()

        Return items
    End Function

    ' [list] 賞与ステージ DB
    Public Async Function ListBonusStageDbAsync(paymentBonusId As Integer, stageCount As Integer) As Task(Of List(Of 会計賞与ステージ))
        Dim items = Await (From stages In db.会計賞与ステージ
                           Where stages.会計賞与Id = paymentBonusId
                           Where stages.ステージコード <= stageCount
                           Order By stages.ステージコード).ToListAsync()

        Return items
    End Function

    ' [list] 賞与ステージグレード DB
    Public Async Function ListBonusStageGradeDbAsync(paymentBonusId As Integer, stageCount As Integer, Optional maxGradeNo As Integer = G.MAX_GRADE_COUNT) As Task(Of List(Of 会計賞与ステージ係数))
        Dim items = Await (From stages In db.会計賞与ステージ係数
                           Where stages.会計賞与Id = paymentBonusId
                           Where stages.ステージコード <= stageCount
                           Where stages.グレードNo <= maxGradeNo
                           Order By stages.ステージコード, stages.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] 賞与 オプション
    Public Async Function ListBonusOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim bonuses = Await ListBonusDbAsync(careerPathId)

        Dim items = New List(Of SelectListItem)
        For Each bonues In bonuses
            items.Add(New SelectListItem With {
                .Text = bonues.賞与体系名,
                .Value = bonues.Id
            })
        Next

        Return items
    End Function

    ' [list] 賞与 オプション
    Public Async Function ListBonusOptionPaymentAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim bonuses = Await ListBonusDbAsync(careerPathId)

        Dim items = New List(Of SelectListItem)
        For Each bonues In bonuses
            items.Add(New SelectListItem With {
                .Text = bonues.賞与体系名,
                .Value = bonues.Id
            })
        Next

        Return items
    End Function

    ' [list] 賞与ステージ
    Public Async Function ListBonusStageAsync(paymentBonusId As Integer) As Task(Of List(Of BonusStageViewModel))
        ' ステージを取得する
        Dim b = Await GetBonusDbAsync(paymentBonusId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(b.キャリアパスId)
        Dim query1 = db.会計賞与ステージ.Where(Function(m) m.会計賞与Id = paymentBonusId)
        Dim query2 = db.キャリアパスステージ.Where(Function(m) m.キャリアパスId = b.キャリアパスId)
        Dim stages = Await (From s In query1
                            Join c In query2 On c.ステージコード Equals s.ステージコード
                            Where s.ステージコード <= careerPath.ステージ数
                            Order By s.ステージコード
                            Select New BonusStageViewModel With {
                               .ステージコード = s.ステージコード,
                               .ステージタイトル = c.ステージタイトル,
                               .賞与金額基準 = s.賞与金額基準
                           }).ToListAsync()

        ' グレードを取得する
        Dim gradesDb = Await ListBonusStageGradeDbAsync(paymentBonusId, careerPath.ステージ数, careerPath.目標評価グレード数)
        Dim stagesGradesDb = gradesDb.GroupBy(Function(s) s.ステージコード)

        For Each stage In stages
            ' グレード一覧
            Dim グレード一覧 = New List(Of BonusStageGradeViewModel)

            ' - ステージのグレード一覧を取得する
            Dim stageGradesDb = stagesGradesDb.FirstOrDefault(Function(s) s.Key = stage.ステージコード)
            If stageGradesDb IsNot Nothing Then
                For Each g In stageGradesDb
                    グレード一覧.Add(New BonusStageGradeViewModel With {
                        .グレードNo = g.グレードNo,
                        .係数 = g.係数
                     })
                Next
                グレード一覧.Reverse()
            End If

            ' - ステージ一覧に追加する
            stage.グレード一覧 = グレード一覧
        Next

        Return stages
    End Function

    ' [list] 賞与
    Public Async Function ListBonusAsync(careerPathId As Integer) As Task(Of List(Of BonusViewModel))
        Dim list = New List(Of BonusViewModel)
        Dim bonusDbs = Await ListBonusDbAsync(careerPathId)

        For Each bonusDb In bonusDbs
            Dim bonus = Await GetBonusAsync(bonusDb.Id)
            list.Add(bonus)
        Next

        Return list
    End Function

    ' [get] 賞与
    Public Async Function GetBonusAsync(paymentBonusId As Integer) As Task(Of BonusViewModel)
        Dim bonusDb = Await GetBonusDbAsync(paymentBonusId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(bonusDb.キャリアパスId)

        ' グレード一覧
        Dim gradeNames = Await ListGradeNames(c.Id, c.目標評価グレード数)

        ' ステージ一覧
        Dim stages = Await ListBonusStageAsync(bonusDb.Id)

        Dim v = New BonusViewModel With {
            .Id = bonusDb.Id,
            .CareerPathId = c.Id,
            .コード = bonusDb.コード,
            .賞与体系名 = bonusDb.賞与体系名,
            .年度 = c.年度,
            .ステージ数 = c.ステージ数,
            .ステージ一覧 = stages,
            .グレード一覧 = gradeNames
        }

        Return v
    End Function

    Private Async Function ListGradeNames(GetCareerPathId As Integer, maxGradeCount As Integer) As Task(Of List(Of String))
        Dim grades = Await evaluationGradesSQL.ListTargetSecondAsync(GetCareerPathId, maxGradeCount)
        Dim gradeName = New List(Of String)
        For Each grade In grades.Grades
            gradeName.Add(grade.名前)
        Next
        gradeName.Reverse()

        Return gradeName
    End Function

    ' [get] 賞与 空
    Public Async Function GetEmptyBonusAsync(careerPathId As Integer) As Task(Of BonusViewModel)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim stages = Await careerPathSQL.ListCareerPathStagesDbAsync(careerPathId)

        ' グレード一覧
        Dim gradeNames = Await ListGradeNames(c.Id, c.目標評価グレード数)

        ' ステージ一覧
        Dim ステージ一覧 = New List(Of BonusStageViewModel)
        Dim stageCode = 1
        For stageCode = 1 To c.ステージ数
            ' グレード一覧
            Dim グレード一覧 = New List(Of BonusStageGradeViewModel)

            ' - ステージのグレード一覧を取得する
            For gradeNo As Integer = 1 To c.目標評価グレード数
                グレード一覧.Add(New BonusStageGradeViewModel With {
                    .グレードNo = gradeNo,
                    .係数 = 1
                 })
            Next
            グレード一覧.Reverse()

            ' - ステージ一覧に追加する
            Dim stage = stages.Find(Function(m) m.ステージコード = stageCode)
            ステージ一覧.Add(New BonusStageViewModel With {
                .ステージタイトル = stage.ステージタイトル,
                .ステージコード = stageCode,
                .賞与金額基準 = 0,
                .グレード一覧 = グレード一覧
             })
        Next

        Dim v = New BonusViewModel With {
            .Id = 0,
            .CareerPathId = careerPathId,
            .コード = 0,
            .賞与体系名 = "",
            .年度 = c.年度,
            .ステージ数 = c.ステージ数,
            .ステージ一覧 = ステージ一覧,
            .グレード一覧 = gradeNames
        }

        Return v
    End Function

    ' [update/create] 賞与
    Public Async Function UpdateOrCreateBonusAsync(viewModel As BonusViewModel) As Task(Of 会計賞与)
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 作成する
            If viewModel.Id = 0 Then
                Dim bonus = Await CreateEmptyBonusAsync(viewModel)
                viewModel.Id = bonus.Id
            End If

            ' 更新する
            Await UpdateBonusAsync(viewModel)

            ' コミットする
            transaction.Complete()
        End Using

        ' 会計賞与を取得する
        Dim b = Await GetBonusDbAsync(viewModel.Id)
        Return b
    End Function

    ' [create] 賞与 Empty
    Public Async Function CreateEmptyBonusAsync(viewModel As BonusViewModel) As Task(Of 会計賞与)
        Dim bonuses = Await ListBonusDbAsync(viewModel.CareerPathId)

        ' コードは現在のコード+1を最大値とする
        Dim maxCode = 1
        If bonuses.Count <> 0 Then
            maxCode = bonuses.Max(Function(s) s.コード) + 1
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 会計賞与
            Dim bonus = db.会計賞与.Add(New 会計賞与 With {
                .キャリアパスId = viewModel.CareerPathId,
                .コード = maxCode,
                .賞与体系名 = "",
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })

            Await db.SaveChangesAsync()

            ' 会計賞与ステージ
            For stageCode As Integer = 1 To G.MAX_STAGE_COUNT
                db.会計賞与ステージ.Add(New 会計賞与ステージ With {
                    .会計賞与Id = bonus.Id,
                    .ステージコード = stageCode,
                    .賞与金額基準 = 0,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })

                ' 会計賞与ステージ係数
                For gradeNo As Integer = 1 To G.MAX_GRADE_COUNT
                    db.会計賞与ステージ係数.Add(New 会計賞与ステージ係数 With {
                        .会計賞与Id = bonus.Id,
                        .ステージコード = stageCode,
                        .グレードNo = gradeNo,
                        .係数 = 0,
                        .更新日時 = ModelUpdateUtil.GetNowTime,
                        .更新者Id = ModelUpdateUtil.GetUserID
                    })
                Next
            Next

            Await db.SaveChangesAsync()

            transaction.Complete()

            Return bonus
        End Using
    End Function

    ' [update] 賞与
    Public Async Function UpdateBonusAsync(viewModel As BonusViewModel) As Task
        ' 賞与
        Dim bonusDb = Await GetBonusDbAsync(viewModel.Id)
        bonusDb.賞与体系名 = viewModel.賞与体系名
        bonusDb.更新日時 = ModelUpdateUtil.GetNowTime
        bonusDb.更新者Id = ModelUpdateUtil.GetUserID

        ' 賞与ステージ
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(bonusDb.キャリアパスId)
        Dim stagesDb = Await ListBonusStageDbAsync(bonusDb.Id, c.ステージ数)

        ' 賞与ステージ
        For Each stageDb In stagesDb
            Dim stage = viewModel.ステージ一覧.FirstOrDefault(Function(s) s.ステージコード = stageDb.ステージコード)
            If stage Is Nothing Then
                Continue For
            End If
            stageDb.賞与金額基準 = stage.賞与金額基準
            stageDb.更新日時 = ModelUpdateUtil.GetNowTime
            stageDb.更新者Id = ModelUpdateUtil.GetUserID
        Next

        ' 賞与ステージグレード
        Dim gradesDb = Await ListBonusStageGradeDbAsync(bonusDb.Id, c.ステージ数, c.目標評価グレード数)
        For Each gradeDb In gradesDb
            Dim stage = viewModel.ステージ一覧.FirstOrDefault(Function(s) s.ステージコード = gradeDb.ステージコード)
            If stage Is Nothing Then
                Continue For
            End If

            Dim grade = stage.グレード一覧.FirstOrDefault(Function(g) g.グレードNo = gradeDb.グレードNo)
            If stage Is Nothing Then
                Continue For
            End If

            gradeDb.係数 = grade.係数
            gradeDb.更新日時 = ModelUpdateUtil.GetNowTime
            gradeDb.更新者Id = ModelUpdateUtil.GetUserID
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 賞与
    Public Async Function DeleteBonusAsync(paymentBonusId As Integer) As Task
        ' 賞与
        Dim bonusDb = Await GetBonusDbAsync(paymentBonusId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(bonusDb.キャリアパスId)
        Dim stagesDb = Await ListBonusStageDbAsync(bonusDb.Id, G.MAX_STAGE_COUNT)
        Dim gradesDb = Await ListBonusStageGradeDbAsync(bonusDb.Id, G.MAX_STAGE_COUNT)

        ' 賞与ステージグレード
        For Each gradeDb In gradesDb
            db.会計賞与ステージ係数.Remove(gradeDb)
        Next

        ' 賞与ステージ
        For Each stageDb In stagesDb
            db.会計賞与ステージ.Remove(stageDb)
        Next

        ' 賞与
        db.会計賞与.Remove(bonusDb)

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 賞与
    Public Async Function CopyBonusAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim bonuses = Await ListBonusDbAsync(careerPathIdCopyFrom)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)

            For Each bonusCopyFrom In bonuses
                ' 会計賞与
                Dim bonusCopyTo = db.会計賞与.Add(New 会計賞与 With {
                    .キャリアパスId = careerPathIdCopyTo,
                    .コード = bonusCopyFrom.コード,
                    .賞与体系名 = bonusCopyFrom.賞与体系名,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })

                Await db.SaveChangesAsync()

                ' 会計賞与ステージ
                Dim ss = Await ListBonusStageDbAsync(bonusCopyFrom.Id, G.MAX_STAGE_COUNT)
                For Each s In ss
                    db.会計賞与ステージ.Add(New 会計賞与ステージ With {
                        .会計賞与Id = bonusCopyTo.Id,
                        .ステージコード = s.ステージコード,
                        .賞与金額基準 = s.賞与金額基準,
                        .更新日時 = ModelUpdateUtil.GetNowTime,
                        .更新者Id = ModelUpdateUtil.GetUserID
                    })
                Next

                ' 会計賞与ステージ係数
                Dim gs = Await ListBonusStageGradeDbAsync(bonusCopyFrom.Id, G.MAX_STAGE_COUNT)
                For Each g In gs
                    db.会計賞与ステージ係数.Add(New 会計賞与ステージ係数 With {
                    .会計賞与Id = bonusCopyTo.Id,
                    .ステージコード = g.ステージコード,
                    .グレードNo = g.グレードNo,
                    .係数 = g.係数,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
                Next
            Next

            Await db.SaveChangesAsync()

            transaction.Complete()
        End Using
    End Function
End Class

