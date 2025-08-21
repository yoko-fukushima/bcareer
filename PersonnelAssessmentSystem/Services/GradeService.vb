Imports System.Threading.Tasks
Imports log4net

Public Class GradeService
    Private ReadOnly logger As ILog = LogManager.GetLogger("GradeService")
    Private ReadOnly gradeSQL As GradeSQL
    Private ReadOnly careerPathService As CareerPathService

    Sub New(db)
        gradeSQL = New GradeSQL(db)
        careerPathService = New CareerPathService(db)
    End Sub

    ' [list] 目標上期 オプション
    Public Async Function ListTargetFirstOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim options = Await gradeSQL.ListTargetFirstOptionsAsync(careerPathId)
        Return options
    End Function

    ' [list] 目標下期 オプション
    Public Async Function ListTargetSecondOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim options = Await gradeSQL.ListTargetSecondOptionsAsync(careerPathId)
        Return options
    End Function

    ' [list] コンピテンシー オプション
    Public Async Function ListCompetencyOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim options = Await gradeSQL.ListCompetencyOptionsAsync(careerPathId)
        Return options
    End Function

    ' [list] コアバリュー オプション
    Public Async Function ListCoreValueOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim options = Await gradeSQL.ListCoreValueOptionsAsync(careerPathId)
        Return options
    End Function

    ' [update] グレード
    Public Async Function UpdateGradeAsync(viewModel As GradeAllViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)

        Await gradeSQL.UpdateGradeAsync(viewModel)
    End Function

    ' [create] グレード
    Public Async Function CreateGradeAsync(careerPathId As Integer) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await gradeSQL.CreateGradeAsync(careerPathId)
    End Function

    ' [list] グレード
    Public Async Function ListGradeAsync(careerPathId As Integer) As Task(Of GradeAllViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim viewModel = Await gradeSQL.ListGradeAsync(careerPathId)
        Return viewModel
    End Function
End Class
