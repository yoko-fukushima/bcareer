Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class MasterCompetencySQL

    Private ReadOnly logger As ILog = LogManager.GetLogger("MasterCompetency")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    ' [get] コンピテンシー DB
    Private Async Function GetCompetencyDbAsync(id As Integer) As Task(Of コンピテンシー)
        Dim competency = Await db.コンピテンシー.FirstOrDefaultAsync(Function(m) m.Id = id)

        If competency Is Nothing Then
            Throw New ResourceNotFoundException("コンピテンシーが存在しません。")
        End If

        Return competency
    End Function

    ' [list] コンピテンシー
    Public Async Function ListCompetenciesAsync() As Task(Of MasterCompetenciesViewModel)
        Dim competenciesView = Await (From competencies In db.コンピテンシー
                                      Select New MasterCompetencyViewModel With {
                                   .Id = competencies.Id,
                                   .Code = competencies.コンピテンシーコード,
                                   .コンピテンシー項目名 = competencies.コンピテンシー項目名,
                                   .コンピテンシー定義 = competencies.コンピテンシー定義,
                                   .理想的な行動1 = competencies.理想的な行動1,
                                   .理想的な行動2 = competencies.理想的な行動2,
                                   .理想的な行動3 = competencies.理想的な行動3,
                                   .理想的な行動4 = competencies.理想的な行動4,
                                   .理想的な行動5 = competencies.理想的な行動5
                               }).ToListAsync

        Dim viewModel = New MasterCompetenciesViewModel With {
            .コンピテンシー一覧 = competenciesView
        }

        Return viewModel
    End Function

    ' [get] コンピテンシー
    Public Async Function GetCompetencyAsync(id As Integer) As Task(Of MasterCompetencyViewModel)
        Dim competencyDb = Await GetCompetencyDbAsync(id)
        Dim competencyView = New MasterCompetencyViewModel With {
            .Id = competencyDb.Id,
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
    Public Async Function UpdateCompetencyDetailAsync(viewModel As MasterCompetencyViewModel) As Task(Of コンピテンシー)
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
    Public Async Function CreateCompetencyAsync(viewModel As MasterCompetencyViewModel) As Task(Of コンピテンシー)
        ' コンピテンシーを追加
        Dim competency = db.コンピテンシー.Add(New コンピテンシー With {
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
        db.コンピテンシー.Remove(competencyDb)

        Await db.SaveChangesAsync()
    End Function
End Class

