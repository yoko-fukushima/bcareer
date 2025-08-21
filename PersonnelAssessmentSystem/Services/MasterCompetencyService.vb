Imports System.Threading.Tasks
Imports log4net

Public Class MasterCompetencyService
    Private ReadOnly logger As ILog = LogManager.GetLogger("MasterCompetencyService")
    Private ReadOnly masterCompetencySQL As MasterCompetencySQL

    Sub New(db)
        masterCompetencySQL = New MasterCompetencySQL(db)
    End Sub

    ' [get] コンピテンシー
    Public Async Function GetCompetencyAsync(id As Integer) As Task(Of MasterCompetencyViewModel)
        Dim competency = Await masterCompetencySQL.GetCompetencyAsync(id)
        Return competency
    End Function

    ' [list] コンピテンシー
    Public Async Function ListCompetenciesAsync() As Task(Of MasterCompetenciesViewModel)
        Dim competencies = masterCompetencySQL.ListCompetenciesAsync()
        Return Await competencies
    End Function

    ' [get] コンピテンシー empty
    Public Function GetEmptyCompetency() As MasterCompetencyViewModel
        Dim viewModel = New MasterCompetencyViewModel With {
            .Id = 0,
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
    Public Async Function UpdateCompetencyDetailAsync(viewModel As MasterCompetencyViewModel) As Task(Of コンピテンシー)
        Dim competencies = Await masterCompetencySQL.UpdateCompetencyDetailAsync(viewModel)
        Return competencies
    End Function

    ' [create] コンピテンシー
    Public Async Function CreateCompetencyAsync(viewModel As MasterCompetencyViewModel) As Task(Of コンピテンシー)
        Dim competency = Await masterCompetencySQL.CreateCompetencyAsync(viewModel)
        Return competency
    End Function

    ' [delete] コンピテンシー
    Public Async Function DeleteCompetencyAsync(id As Integer) As Task
        Await masterCompetencySQL.DeleteCompetencyAsync(id)
    End Function
End Class
