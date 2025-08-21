Imports System.IO
Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

<CustomAuthorizeAdmin>
Public Class CareerPathStageController
    Inherits Controller

    Private ReadOnly careerPathStageService As CareerPathStageService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathStageController")

    Sub New()
        careerPathStageService = New CareerPathStageService(db)
    End Sub

    ' [GET] ステージ設定 ステージ数
    ' [GET] /CareerPathStage/StageCount
    '
    Public Async Function StageCount(CareerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathStageService.GetStageCountAsync(CareerPathId)
        Return View(model)
    End Function

    ' [UPDATE] ステージ設定 ステージ数
    ' [POST] /CareerPathStage/StageCount
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function StageCount(viewModel As CareerPathStageCountPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await careerPathStageService.UpdateStageCountAsync(viewModel)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("StageCount", New With {.careerPathId = viewModel.CareerPathId})
    End Function

    ' [GET] ステージ設定 表示設定
    ' [GET] /CareerPathStage/StageDisplay
    '
    Public Async Function StageDisplay(CareerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathStageService.GetStageDisplayAsync(CareerPathId)
        Return View(model)
    End Function

    ' [UPDATE] ステージ設定 表示設定
    ' [POST] /CareerPathStage/StageDisplay
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function StageDisplay(viewModel As CareerPathDisplayPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await careerPathStageService.UpdateStageDisplayAsync(viewModel.CareerPathId, viewModel.表示設定)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("StageDisplay", New With {viewModel.CareerPathId})
    End Function

    ' [GET] ステージ設定 ステージ
    ' [GET] /CareerPathStage/Stage
    '
    Public Async Function Stage(CareerPathId As Integer, Optional StageCode As Integer = 1, Optional TabIndex As Integer = 1) As Task(Of ActionResult)
        Dim corpId = User.Identity.GetCorpId
        Dim model = Await careerPathStageService.GetStageAsync(CareerPathId, StageCode, corpId)
        model.TabIndex = TabIndex
        Return View(model)
    End Function

    ' [UPDATE] ステージ設定 ステージ
    ' [POST] /CareerPathStage/Stage
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Stage(viewModel As CareerPathStagePageViewModel, operation As String, optionTab4 As String) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        If operation = "PromoDownload" Then
            Dim correctFilePath As String
            If viewModel.EvalCountSetting = "1" Then
                correctFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data\notification-file-template\notification_salary_template_1.pdf")
            Else
                correctFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data\notification-file-template\notification_salary_template_2.pdf")
            End If

            Dim fileName As String = System.IO.Path.GetFileName(correctFilePath)
            Response.ContentType = "application/pdf"
            Response.AddHeader("content-disposition", "attachment; filename=" + fileName)
            PdfUtil.CreatePromoNoticePdf(Response.OutputStream, viewModel.RightListFirstText, viewModel.EvalCountSetting)

            Return New EmptyResult()

        ElseIf operation = "BonusDownload" Then
            Dim correctFilePath As String
            If viewModel.EvalCountSetting = "1" Then
                correctFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data\notification-file-template\notification_bonus_template_1.pdf")
            Else
                correctFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data\notification-file-template\notification_bonus_template_2.pdf")
            End If

            Dim fileName As String = System.IO.Path.GetFileName(correctFilePath)
            Response.ContentType = "application/pdf"
            Response.AddHeader("content-disposition", "attachment; filename=" + fileName)
            PdfUtil.CreateBonusPaymentPdf(Response.OutputStream, viewModel.RightListSecondText, viewModel.EvalCountSetting)

            Return New EmptyResult()
        Else
            If optionTab4 = "optionTab4" Then
                Dim corpId = User.Identity.GetCorpId
                Await careerPathStageService.CreateOrUpdateSettingNoticeAsync(viewModel.CareerPathId, viewModel.RightListFirst, viewModel.RightListSecond, corpId)
            Else
                Await careerPathStageService.UpdateStageAsync(viewModel.CareerPathId, viewModel.ステージ)
            End If
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("Stage", New With {viewModel.CareerPathId, .stageCode = viewModel.ステージ.ステージコード, viewModel.TabIndex})
        End If
    End Function
End Class

