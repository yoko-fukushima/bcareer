Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Data.Entity
Imports PersonnelAssessmentSystem.IdentityExtension
Imports Microsoft.AspNet.Identity
Imports System.Data.Entity.Infrastructure

Public Class CorpCompetencyService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpCompetencyService")
    Private ReadOnly corpCompetencySQL As CorpCompetencySQL

    Sub New(db)
        corpCompetencySQL = New CorpCompetencySQL(db)
    End Sub

    ' [get] コンピテンシー
    Public Async Function GetCompetencyAsync(id As Integer) As Task(Of CorpCompetencyViewModel)
        ' 権限チェック
        Await Can(id)

        Dim competency = Await corpCompetencySQL.GetCompetencyAsync(id)
        Return competency
    End Function

    ' [list] コンピテンシー
    Public Async Function ListCompetencyOptionsAsync(corpSEQ As Integer, year As Integer, evaluationCount As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim competencies = Await corpCompetencySQL.ListCompetenciesAsync(corpSEQ, year, evaluationCount)

        Dim options = New List(Of SelectListItem)
        For Each c In competencies.コンピテンシー一覧
            options.Add(New SelectListItem With {.Text = c.コンピテンシー項目名, .Value = c.Id})
        Next

        Return options
    End Function

    ' [list] コンピテンシー
    Public Async Function ListCompetenciesAsync(corpSEQ As Integer, year As Integer, evaluationCount As Integer) As Task(Of CorpCompetenciesViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim competencies = Await corpCompetencySQL.ListCompetenciesAsync(corpSEQ, year, evaluationCount)
        Return competencies
    End Function

    ' [get] コンピテンシー empty
    Public Function GetEmptyCompetency(corpSEQ As Integer, year As Integer, evaluationCount As Integer) As CorpCompetencyViewModel
        Dim viewModel = New CorpCompetencyViewModel With {
            .Id = 0,
            .Year = year,
            .EvaluationCount = evaluationCount,
            .CorpSEQ = corpSEQ,
            .Code = Nothing,
            .コンピテンシー項目名 = "",
            .理想的な行動1 = "",
            .理想的な行動2 = "",
            .理想的な行動3 = "",
            .理想的な行動4 = "",
            .理想的な行動5 = ""
        }

        Return viewModel
    End Function

    ' [update] コンピテンシー
    Public Async Function UpdateCompetencyDetailAsync(viewModel As CorpCompetencyViewModel) As Task(Of コンピテンシー会社)
        ' 権限チェック
        Await Can(viewModel.Id)

        Dim competencies = Await corpCompetencySQL.UpdateCompetencyDetailAsync(viewModel)
        Return competencies
    End Function

    ' [create] コンピテンシー
    Public Async Function CreateCompetencyAsync(viewModel As CorpCompetencyViewModel) As Task(Of コンピテンシー会社)
        ' 権限チェック
        PolicyUtil.CanSameCorp(viewModel.CorpSEQ)

        Dim competency = Await corpCompetencySQL.CreateCompetencyAsync(viewModel)
        Return competency
    End Function

    ' [delete] コンピテンシー
    Public Async Function DeleteCompetencyAsync(id As Integer) As Task
        ' 権限チェック
        Await Can(id)

        Await corpCompetencySQL.DeleteCompetencyAsync(id)
    End Function

    ' [copy] コンピテンシー
    Public Async Function CopyFromMasterCompetencyAsync(corpSEQ As Integer) As Task
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Await corpCompetencySQL.CopyFromMasterCompetencyAsync(corpSEQ)
    End Function

    ' [権限チェック]
    Private Async Function Can(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim competency = Await corpCompetencySQL.GetCompetencyAsync(id)
        If competency.CorpSEQ <> corpSEQ Then
            Throw New ResourceNotFoundException("コンピテンシーが存在しません。")
        End If

        Return True
    End Function
End Class
