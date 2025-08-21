Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension

<CustomAuthorizeAdmin>
Public Class CorpCompetencyController
    Inherits Controller

    Private ReadOnly corpCompetencyService As CorpCompetencyService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpCompetencyController")

    Sub New()
        corpCompetencyService = New CorpCompetencyService(db)
    End Sub

    ' [GET] コンピテンシー一覧
    ' [GET] /CorpCompetency/Competencies
    '
    Public Async Function Competencies(Optional YearEvaluationCount As String = "0-1") As Task(Of ActionResult)
        If String.IsNullOrWhiteSpace(YearEvaluationCount) Then
            YearEvaluationCount = "0-1"
        End If

        Dim args() As String = YearEvaluationCount.Split("-")
        Dim year As Integer = Integer.Parse(args(0))
        Dim evaluationCount As Integer = Integer.Parse(args(1))
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await corpCompetencyService.ListCompetenciesAsync(corpSEQ, year, evaluationCount)
        Return View(model)
    End Function

    ' [GET] コンピテンシー
    ' [GET] /CorpCompetency/CompetencyDetail
    '
    Public Async Function CompetencyDetail(id As Integer) As Task(Of ActionResult)
        Dim model = Await corpCompetencyService.GetCompetencyAsync(id)
        Return View(model)
    End Function

    ' [CREATE] コンピテンシー
    ' [POST] /CorpCompetency/CompetencyDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CompetencyDetail(viewModel As CorpCompetencyViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await corpCompetencyService.UpdateCompetencyDetailAsync(viewModel)

        TempData(Message.INFO_MESSAGE_BOX) = "保存しました。"
        Return RedirectToAction("Competencies", New With {viewModel.EvaluationCount})
    End Function

    ' [-] コンピテンシー
    ' [GET] /CorpCompetency/CreateCompetencyDetail
    '
    Public Function CreateCompetencyDetail(year As Integer, evaluationCount As Integer) As ActionResult
        Dim corpSEQ = User.Identity.GetCorpId
        Dim viewModel = corpCompetencyService.GetEmptyCompetency(corpSEQ, year, evaluationCount)
        Return View(viewModel)
    End Function

    ' [CREATE] コンピテンシー
    ' [POST] /CorpCompetency/CreateCompetencyDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateCompetencyDetail(viewModel As CorpCompetencyViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        If viewModel.code Is Nothing Then
            ViewBag.ErrorMessage = "コードが指定されていません。"
            Return View("ErrorMessage")
        End If

        Dim v = Await corpCompetencyService.CreateCompetencyAsync(viewModel)
        TempData(Message.INFO_MESSAGE_BOX) = "保存しました。"
        Return RedirectToAction("Competencies", New With {viewModel.EvaluationCount})
    End Function

    ' [DELETE] コンピテンシー
    ' [POST] /CorpCompetency/DeleteCompetencyDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteCompetencyDetail(id As Integer, year As Integer, evaluationCount As Integer) As Task(Of ActionResult)
        Await corpCompetencyService.DeleteCompetencyAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Competencies", New With {year, evaluationCount})
    End Function
End Class
