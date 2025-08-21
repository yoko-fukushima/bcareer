Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class CorpCompetencySQL

    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpCompetencySQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly masterCompetencySQL As MasterCompetencySQL
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db As ApplicationDbContext)
        Me.db = db
        masterCompetencySQL = New MasterCompetencySQL(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [get] コンピテンシー DB
    Private Async Function GetCompetencyDbAsync(id As Integer) As Task(Of コンピテンシー会社)
        Dim competency = Await db.コンピテンシー会社.FirstOrDefaultAsync(Function(m) m.Id = id)

        If competency Is Nothing Then
            Throw New ResourceNotFoundException("コンピテンシーが存在しません。")
        End If

        Return competency
    End Function

    ' [query: list] コンピテンシー
    Public Function QueryListCompetencies(corpSEQ As Integer, year As Integer, evaluationCount As Integer) As IQueryable(Of コンピテンシー会社)
        Dim query = From competencies In db.コンピテンシー会社
                    Where competencies.事業所SEQ = corpSEQ And
                        competencies.評価回数 = evaluationCount And
                        competencies.年度 = year

        Return query
    End Function

    ' [list] コンピテンシー
    Public Async Function ListCompetenciesAsync(ids As List(Of Integer)) As Task(Of List(Of コンピテンシー会社))
        Dim competenciesDb = Await (From competencies In db.コンピテンシー会社
                                    Where ids.Contains(competencies.Id)).ToListAsync

        Return competenciesDb
    End Function

    ' [list] コンピテンシー
    Public Async Function ListCompetenciesAsync(corpSEQ As Integer, year As Integer, evaluationCount As Integer) As Task(Of CorpCompetenciesViewModel)
        Dim competenciesView = Await (From competencies In QueryListCompetencies(corpSEQ, year, evaluationCount)
                                      Select New CorpCompetencyViewModel With {
                                          .Id = competencies.Id,
                                          .Year = competencies.年度,
                                          .EvaluationCount = competencies.評価回数,
                                          .Code = competencies.コンピテンシーコード,
                                          .コンピテンシー項目名 = competencies.コンピテンシー項目名,
                                          .コンピテンシー定義 = competencies.コンピテンシー定義,
                                          .理想的な行動1 = competencies.理想的な行動1,
                                          .理想的な行動2 = competencies.理想的な行動2,
                                          .理想的な行動3 = competencies.理想的な行動3,
                                          .理想的な行動4 = competencies.理想的な行動4,
                                          .理想的な行動5 = competencies.理想的な行動5
                                      }).ToListAsync

        Dim viewModel = New CorpCompetenciesViewModel With {
            .コンピテンシー一覧 = competenciesView,
            .Year = year,
            .EvaluationCount = evaluationCount,
            .年度回数一覧 = Await careerPathSQL.ListYearCountOptionsAsync(corpSEQ),
            .YearEvaluationCount = careerPathSQL.GetYearCount(year, evaluationCount)
        }

        Return viewModel
    End Function

    ' [get] コンピテンシー
    Public Async Function GetCompetencyAsync(id As Integer) As Task(Of CorpCompetencyViewModel)
        Dim competencyDb = Await GetCompetencyDbAsync(id)
        Dim competencyView = New CorpCompetencyViewModel With {
            .Id = competencyDb.Id,
            .Year = competencyDb.年度,
            .EvaluationCount = competencyDb.評価回数,
            .CorpSEQ = competencyDb.事業所SEQ,
            .Code = competencyDb.コンピテンシーコード,
            .コンピテンシー項目名 = competencyDb.コンピテンシー項目名,
            .コンピテンシー定義 = competencyDb.コンピテンシー定義,
            .理想的な行動1 = competencyDb.理想的な行動1,
            .理想的な行動2 = competencyDb.理想的な行動2,
            .理想的な行動3 = competencyDb.理想的な行動3,
            .理想的な行動4 = competencyDb.理想的な行動4,
            .理想的な行動5 = competencyDb.理想的な行動5
         }

        Return competencyView
    End Function

    ' [update] コンピテンシー
    Public Async Function UpdateCompetencyDetailAsync(viewModel As CorpCompetencyViewModel) As Task(Of コンピテンシー会社)
        ' コンピテンシーを更新
        Dim competency = Await GetCompetencyDbAsync(viewModel.Id)
        competency.コンピテンシー項目名 = viewModel.コンピテンシー項目名
        competency.コンピテンシー定義 = viewModel.コンピテンシー定義
        competency.理想的な行動1 = viewModel.理想的な行動1
        competency.理想的な行動2 = viewModel.理想的な行動2
        competency.理想的な行動3 = viewModel.理想的な行動3
        competency.理想的な行動4 = viewModel.理想的な行動4
        competency.理想的な行動5 = viewModel.理想的な行動5
        competency.更新者Id = ModelUpdateUtil.GetUserID()
        competency.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()

        Return competency
    End Function

    ' [create] コンピテンシー
    Public Async Function CreateCompetencyAsync(viewModel As CorpCompetencyViewModel) As Task(Of コンピテンシー会社)
        ' コンピテンシーを追加
        Dim competency = db.コンピテンシー会社.Add(New コンピテンシー会社 With {
            .年度 = viewModel.Year,
            .評価回数 = viewModel.EvaluationCount,
            .事業所SEQ = viewModel.CorpSEQ,
            .コンピテンシーコード = viewModel.Code,
            .コンピテンシー項目名 = viewModel.コンピテンシー項目名,
            .コンピテンシー定義 = viewModel.コンピテンシー定義,
            .理想的な行動1 = viewModel.理想的な行動1,
            .理想的な行動2 = viewModel.理想的な行動2,
            .理想的な行動3 = viewModel.理想的な行動3,
            .理想的な行動4 = viewModel.理想的な行動4,
            .理想的な行動5 = viewModel.理想的な行動5,
            .更新者Id = ModelUpdateUtil.GetUserID(),
            .更新日時 = ModelUpdateUtil.GetNowTime()
        })

        Await db.SaveChangesAsync()

        Return competency
    End Function

    ' [delete] コンピテンシー
    Public Async Function DeleteCompetencyAsync(id As Integer) As Task
        ' コンピテンシーを削除
        Dim competencyDb = Await GetCompetencyDbAsync(id)
        db.コンピテンシー会社.Remove(competencyDb)

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コンピテンシー
    Public Async Function CopyCompetencyAsync(
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task
        ' 存在する場合、作成しない
        Dim exists = Await ListCompetenciesAsync(corpSEQ, year, evaluationCount)
        If exists.コンピテンシー一覧.Count <> 0 Then
            Return
        End If

        Dim competencies = Await ListCompetenciesAsync(corpSEQ, 0, 1)
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            For Each competency In competencies.コンピテンシー一覧
                Dim c = New CorpCompetencyViewModel With {
                    .Year = year,
                    .EvaluationCount = evaluationCount,
                    .CorpSEQ = corpSEQ,
                    .Code = competency.Code,
                    .コンピテンシー定義 = competency.コンピテンシー定義,
                    .コンピテンシー項目名 = competency.コンピテンシー項目名,
                    .理想的な行動1 = competency.理想的な行動1,
                    .理想的な行動2 = competency.理想的な行動2,
                    .理想的な行動3 = competency.理想的な行動3,
                    .理想的な行動4 = competency.理想的な行動4,
                    .理想的な行動5 = competency.理想的な行動5
                }
                Await CreateCompetencyAsync(c)
            Next

            ' コミット
            transaction.Complete()
        End Using
    End Function

    ' [copy] コンピテンシー
    Public Async Function CopyFromMasterCompetencyAsync(corpSEQ As Integer) As Task
        Dim competencies = Await masterCompetencySQL.ListCompetenciesAsync()

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            For Each competency In competencies.コンピテンシー一覧
                Dim c = New CorpCompetencyViewModel With {
                    .Year = 0,
                    .EvaluationCount = 1,
                    .CorpSEQ = corpSEQ,
                    .Code = competency.Code,
                    .コンピテンシー定義 = competency.コンピテンシー定義,
                    .コンピテンシー項目名 = competency.コンピテンシー項目名,
                    .理想的な行動1 = competency.理想的な行動1,
                    .理想的な行動2 = competency.理想的な行動2,
                    .理想的な行動3 = competency.理想的な行動3,
                    .理想的な行動4 = competency.理想的な行動4,
                    .理想的な行動5 = competency.理想的な行動5
                }
                Await CreateCompetencyAsync(c)
            Next

            ' コミット
            transaction.Complete()
        End Using
    End Function
End Class

