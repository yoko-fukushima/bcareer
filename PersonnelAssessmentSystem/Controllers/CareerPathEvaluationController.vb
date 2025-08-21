Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception

<CustomAuthorizeAdmin>
Public Class CareerPathEvaluationController
    Inherits Controller

    Private ReadOnly careerPathEvaluationService As CareerPathEvaluationService
    Private ReadOnly gradeService As GradeService
    Private ReadOnly evaluationGradeService As EvaluationGradeService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathEvaluationController")

    Sub New()
        careerPathEvaluationService = New CareerPathEvaluationService(db)
        gradeService = New GradeService(db)
        evaluationGradeService = New EvaluationGradeService(db)
    End Sub

    ' [GET] キャリアパス 評価期間
    ' [GET] /CareerPathEvaluation/Period
    '
    Public Async Function Period(careerPathId As Integer) As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim model = Await careerPathEvaluationService.GetPeriodAsync(careerPathId)
        Return View(model)
    End Function

    ' [UPDATE] キャリアパス 評価期間
    ' [POST] /CareerPathEvaluation/Period
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Period(viewModel As CareerPathPeriodPageViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await careerPathEvaluationService.UpdatePeriodAsync(viewModel.CareerPathId, viewModel.CareerPathDeadline, viewModel.評価回数設定)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Period", New With {viewModel.CareerPathId})
    End Function

    ' [GET] キャリアパス 評価期間 テーブル
    ' [GET] /CareerPathEvaluation/ShowPeriodTable
    Public Async Function ShowPeriodTable(careerPathId As Integer, Optional 総合評価回数 As Integer = 0) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetPeriodAsync(careerPathId, 総合評価回数)
        Return PartialView("_PeriodTable", model)
    End Function

    ' [GET] キャリアパス 評価 対象
    ' [GET] /CareerPathEvaluation/EvaluationTarget
    '
    Public Async Function EvaluationTarget(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetEvaluationAsync(careerPathId)
        Return View(model)
    End Function

    ' [UPDATE] キャリアパス 評価 対象
    ' [POST] /CareerPathEvaluation/EvaluationTarget
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function EvaluationTarget(viewModel As CareerPathEvaluationPageViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim isInprogressCareerPath = Await careerPathEvaluationService.CheckCareerPathCanUpdate(viewModel.CareerPathId)
        If Not isInprogressCareerPath AndAlso
           Not viewModel.評価設定.評価対象.コンピテンシー評価フラグ AndAlso
           Not viewModel.評価設定.評価対象.コアバリュー評価フラグ AndAlso
           Not viewModel.評価設定.評価対象.目標達成を評価フラグ Then
            TempData(Message.ERROR_MESSAGE_BOX) = "評価対象の変更により、ウエイトの合計が100未満になる可能性があります。その場合、評価結果に影響を与える可能性があります。各評価対象のウエイトの合計が100になるように、再設定してください。" & vbCrLf &
                                                  "※評価対象を変更しても、ウエイトの合計値は自動で調整されません。必ずウエイトの数値を確認し、必要に応じて修正してください。"
            Return RedirectToAction("EvaluationTarget", New With {viewModel.CareerPathId})
        End If

        Await careerPathEvaluationService.UpdateEvaluationTargetAsync(viewModel.CareerPathId, viewModel.評価設定.評価対象)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("EvaluationTarget", New With {viewModel.CareerPathId})
    End Function

    ' [GET] キャリアパス 評価 コアバリュー
    ' [GET] /CareerPathEvaluation/EvaluationCoreValue
    '
    Public Async Function EvaluationCoreValue(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetEvaluationAsync(careerPathId)
        Return View(model)
    End Function

    ' [UPDATE] キャリアパス 評価 コアバリュー
    ' [POST] /CareerPathEvaluation/EvaluationCoreValue
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function EvaluationCoreValue(viewModel As CareerPathEvaluationPageViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await careerPathEvaluationService.UpdateEvaluationCoreValueAsync(viewModel.CareerPathId, viewModel.評価設定.コアバリュー)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("EvaluationCoreValue", New With {viewModel.CareerPathId})
    End Function

    ' [GET] キャリアパス グレード 数
    ' [GET] /CareerPathEvaluation/GradeCount
    '
    Public Async Function GradeCount(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetGradeAsync(careerPathId)
        Return View(model)
    End Function

    ' [UPDATE] キャリアパス グレード 数
    ' [POST] /CareerPathEvaluation/GradeCount
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function GradeCount(viewModel As CareerPathGradePageViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await careerPathEvaluationService.UpdateGradeCountAsync(viewModel.CareerPathId, viewModel)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("GradeCount", New With {viewModel.CareerPathId})
    End Function

    ' [GET] キャリアパス グレード 値
    ' [GET] /CareerPathEvaluation/GradeValue
    '
    Public Async Function GradeValue(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetGradeAsync(careerPathId)
        Return View(model)
    End Function


    ' [UPDATE] キャリアパス グレード 値
    ' [POST] /CareerPathEvaluation/GradeValue
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function GradeValue(viewModel As CareerPathGradePageViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await gradeService.UpdateGradeAsync(viewModel.グレード一覧)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("GradeValue", New With {viewModel.グレード一覧.CareerPathId})
    End Function

    ' [GET] キャリアパス グレード 評価
    ' [GET] /CareerPathEvaluation/GradeEvaluation
    '
    Public Async Function GradeEvaluation(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetGradeAsync(careerPathId)
        Return View(model)
    End Function

    ' [UPDATE] キャリアパス グレード 評価
    ' [POST] /CareerPathEvaluation/GradeEvaluation
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function GradeEvaluation(viewModel As CareerPathGradePageViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await evaluationGradeService.UpdateGradeAsync(viewModel.評価グレード一覧)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("GradeEvaluation", New With {viewModel.評価グレード一覧.CareerPathId})
    End Function
End Class

