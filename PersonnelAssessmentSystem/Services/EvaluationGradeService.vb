Imports System.Threading.Tasks
Imports log4net

Public Class EvaluationGradeService
    Private ReadOnly logger As ILog = LogManager.GetLogger("EvaluationGradeService")
    Private ReadOnly evaluationGradeSQL As EvaluationGradeSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        evaluationGradeSQL = New EvaluationGradeSQL(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [list] 総合 オプション
    Public Async Function ListTotalOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim grades = Await evaluationGradeSQL.ListTotalAsync(careerPathId, careerPath.総合評価グレード数)

        Dim options = New List(Of SelectListItem)
        For Each grade In grades.Grades
            options.Add(New SelectListItem With {
                .Text = grade.名前,
                .Value = grade.No
            })
        Next

        Return options
    End Function

    ' [update] グレード カウント
    Public Async Function UpdateGradeCountAsync(viewModel As EvaluationGradeAllViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)

        Await evaluationGradeSQL.UpdateGradeAsync(viewModel)
    End Function

    ' [update] グレード
    Public Async Function UpdateGradeAsync(viewModel As EvaluationGradeAllViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)

        Await evaluationGradeSQL.UpdateGradeAsync(viewModel)
    End Function

    ' [create] グレード
    Public Async Function CreateGradeAsync(careerPathId As Integer) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await evaluationGradeSQL.CreateGradeAsync(careerPathId)
    End Function

    ' [list] グレード
    Public Async Function ListGradeAsync(careerPathId As Integer) As Task(Of EvaluationGradeAllViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim viewModel = Await evaluationGradeSQL.ListGradeAsync(careerPathId)
        Return viewModel
    End Function
End Class
