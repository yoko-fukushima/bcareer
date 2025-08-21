Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception

<Authorize(Roles:="Master")>
Public Class MasterController
    Inherits System.Web.Mvc.Controller

    Private ReadOnly masterCompetencyService As MasterCompetencyService
    Private ReadOnly corpService As CorpService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("MasterController")

    Sub New()
        masterCompetencyService = New MasterCompetencyService(db)
        corpService = New CorpService(db)
    End Sub

    ' [GET] 会社一覧
    ' [GET] /Master/Companies
    '
    Public Async Function Companies() As Task(Of ActionResult)
        Dim model = Await corpService.ListCompaniesAsync()
        Return View(model)
    End Function

    ' [GET] 会社
    ' [GET] /Master/CompanyDetail
    '
    Public Async Function CompanyDetail(corpSEQ As Integer) As Task(Of ActionResult)
        ' モデルを更新する
        Dim model = Await corpService.GetCompanyAsync(corpSEQ)
        Return View(model)
    End Function

    ' [UPDATE] 会社
    ' [POST] /Master/CompanyDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CompanyDetail(viewModel As CompanyViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim company = Await corpService.UpdateCompanyPlanAndRankDispAsync(Request, viewModel)

        TempData(Message.INFO_MESSAGE_BOX) = "契約プランを変更してメールで通知しました。"
        Return RedirectToAction("CompanyDetail", New With {viewModel.corpSEQ})
    End Function

    ' [UPDATE] 会社
    ' [POST] /Master/UpdateCompanyNoteJson
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function UpdateCompanyNoteJson(corpSEQ As Integer, note1 As String, note2 As String) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            Response.StatusCode = 400
            Return Json("-", JsonRequestBehavior.AllowGet)
        End If

        Dim company = Await corpService.UpdateCompanyNoteAsync(corpSEQ, note1, note2)

        Return Json("-", JsonRequestBehavior.AllowGet)
    End Function

    ' [GET] コンピテンシー一覧
    ' [GET] /Master/Competencies
    '
    Public Async Function Competencies() As Task(Of ActionResult)
        Dim model = Await masterCompetencyService.ListCompetenciesAsync()
        Return View(model)
    End Function

    ' [GET] コンピテンシー
    ' [GET] /Master/CompetencyDetail
    '
    Public Async Function CompetencyDetail(id As Integer) As Task(Of ActionResult)
        Dim model = Await masterCompetencyService.GetCompetencyAsync(id)
        Return View(model)
    End Function

    ' [CREATE] コンピテンシー
    ' [POST] /Master/CompetencyDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CompetencyDetail(viewModel As MasterCompetencyViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await masterCompetencyService.UpdateCompetencyDetailAsync(viewModel)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Competencies")
    End Function

    ' [-] コンピテンシー
    ' [GET] /Master/CreateCompetencyDetail
    '
    Public Function CreateCompetencyDetail() As ActionResult
        Dim viewModel = masterCompetencyService.GetEmptyCompetency()
        Return View(viewModel)
    End Function

    ' [CREATE] コンピテンシー
    ' [POST] /Master/CreateCompetencyDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateCompetencyDetail(viewModel As MasterCompetencyViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim dbModel = Await masterCompetencyService.CreateCompetencyAsync(viewModel)
        ' ビューを表示する
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Competencies")
    End Function

    ' [DELETE] コンピテンシー
    ' [POST] /Master/DeleteCompetencyDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteCompetencyDetail(id As Integer) As Task(Of ActionResult)
        Await masterCompetencyService.DeleteCompetencyAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Competencies")
    End Function
End Class