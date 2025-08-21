Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension

<CustomAuthorizeAdmin>
Public Class CorpCoreValueController
    Inherits Controller

    Private ReadOnly coreValueGoalService As CoreValueGoalService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueGoalService")

    Sub New()
        coreValueGoalService = New CoreValueGoalService(db)
    End Sub

    ' [GET] コアバリュー設定
    ' [GET] /CorpCoreValue/CoreValue
    '
    Public Async Function CoreValue(Optional YearEvaluationCount As String = "0-1") As Task(Of ActionResult)
        If String.IsNullOrWhiteSpace(YearEvaluationCount) Then
            YearEvaluationCount = "0-1"
        End If
        Dim args() As String = YearEvaluationCount.Split("-")
        Dim year As Integer = Integer.Parse(args(0))
        Dim evaluationCount As Integer = Integer.Parse(args(1))
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await coreValueGoalService.GetCoreValueAsync(corpSEQ, year, evaluationCount)

        Return View(model)
    End Function

    ' [CREATE] コアバリュー設定
    ' [POST] /CorpCoreValue/CoreValue
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CoreValue(viewModel As CoreValueGoalSheetViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await coreValueGoalService.UpdateCoreValueAsync(viewModel)
        TempData(Message.INFO_MESSAGE_BOX) = "保存しました。"
        Return RedirectToAction("CoreValue", New With {viewModel.YearEvaluationCount})
    End Function
End Class
