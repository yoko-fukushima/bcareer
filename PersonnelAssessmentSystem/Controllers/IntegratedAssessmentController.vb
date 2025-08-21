Imports Microsoft.AspNet.Identity

Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

<Authorize>
Public Class IntegratedAssessmentController
    Inherits Controller

    Private ReadOnly integratedAssessmentService As IntegratedAssessmentService
    Private ReadOnly userService As UserService
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly notificationService As IntegratedAssessmentNotificationService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("IntegratedAssessmentController")

    Sub New()
        integratedAssessmentService = New IntegratedAssessmentService(db)
        notificationService = New IntegratedAssessmentNotificationService(db)
        userService = New UserService(db)
        careerPathService = New CareerPathService(db)
    End Sub

    ' [GET] 個人評価総合評価
    ' [GET] /IntegratedAssessment/Assessment
    '
    Public Async Function Assessment(year As Integer, userSEQ As Integer, Optional isEdit As Boolean = False) As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim model = Await integratedAssessmentService.GetAssessmentAsync(year, userSEQ, isEdit)
        Return View(model)
    End Function

    ' [GET] 個人評価総合評価
    ' [GET] /IntegratedAssessment/AssessmentDefault
    '
    Public Async Function AssessmentDefault() As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim userSEQ = User.Identity.GetUserId
        Dim loginUser = Await userService.GetUserAsync(userSEQ)
        Dim c = Await careerPathService.GetCareerPathTableAsync(loginUser.事業所SEQ, loginUser.評価キャリアパスId)

        Return RedirectToAction("Assessment", New With {.year = c.キャリアパス.年度, userSEQ})
    End Function

    ' [UPDATE] 個人評価総合評価
    ' [POST] /IntegratedAssessment/DecisionAndSave
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DecisionAndSave(i As Integer, viewModel As IntegratedAssessmentPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ビューモデルを更新する
        Await integratedAssessmentService.DecisionAndSaveAsync(i, viewModel.F.Edit)

        ' ビューを表示する
        TempData(Message.INFO_MESSAGE_BOX) = "評価決定しました。"
        Return RedirectToAction("Assessment", New With {viewModel.Year, viewModel.UserSEQ, .isEdit = True})
    End Function

    ' [UPDATE] 個人評価総合評価
    ' [POST] /IntegratedAssessment/Decision
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Decision(i As Integer) As Task(Of ActionResult)
        Dim v = Await integratedAssessmentService.DecisionAsync(i)

        TempData(Message.INFO_MESSAGE_BOX) = "評価決定しました。"
        Return RedirectToAction("Assessment", New With {v.Year, v.UserSEQ, .isEdit = True})
    End Function

    ' [UPDATE] 個人評価総合評価
    ' [POST] /IntegratedAssessment/Save
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Save(viewModel As IntegratedAssessmentPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ビューモデルを更新する
        Await integratedAssessmentService.SaveAsync(viewModel.Year, viewModel.UserSEQ, viewModel.F.Edit)
        TempData(Message.INFO_MESSAGE_BOX) = "評価を保存しました。"
        Return RedirectToAction("Assessment", New With {viewModel.Year, viewModel.UserSEQ, .isEdit = True})
    End Function

    ' [UPDATE] 個人評価総合評価
    ' [POST] /IntegratedAssessment/Open
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Open(i As Integer) As Task(Of ActionResult)
        Dim v = Await integratedAssessmentService.OpenAsync(i)

        ' 公開メールを送る
        Dim userSEQ = HttpContext.User.Identity.GetUserId
        Await notificationService.OpenEvaluationtAsync(Request, userSEQ, i)

        TempData(Message.INFO_MESSAGE_BOX) = "評価公開しました。"
        Return RedirectToAction("Assessment", New With {v.Year, v.UserSEQ})
    End Function

    ' [GET] 社員の評価
    ' [GET] /IntegratedAssessment/AllAssessment
    '
    Public Async Function AllAssessment(Optional year As Integer? = Nothing,
                                        Optional filterName As String = Nothing,
                                        Optional filterPosition As String = Nothing,
                                        Optional filterDepart As String = Nothing,
                                        Optional filterPeriod As String = Nothing,
                                        Optional filterCurrentStage As String = Nothing,
                                        Optional filterNextStage As String = Nothing
                                        ) As Task(Of ActionResult)
        Dim viewModels = New AllIntegratedAssessmentPageViewModel()
        Dim userSEQ = User.Identity.GetUserId
        Dim corpSEQ = User.Identity.GetCorpId

        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 7
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    viewModels.SortFields.Add(field)
                    viewModels.SortOrders.Add(order)
                End If
            Next
        End If
        If Not String.IsNullOrEmpty(filterName) Then
            viewModels.FilterName = filterName
        End If
        If Not String.IsNullOrEmpty(filterPosition) Then
            viewModels.FilterPosition = filterPosition
        End If
        If Not String.IsNullOrEmpty(filterDepart) Then
            viewModels.FilterDepart = filterDepart
        End If
        If Not String.IsNullOrEmpty(filterPeriod) Then
            viewModels.FilterPeriod = filterPeriod
        End If
        If Not String.IsNullOrEmpty(filterCurrentStage) Then
            viewModels.FilterCurrentStage = filterCurrentStage
        End If
        If Not String.IsNullOrEmpty(filterNextStage) Then
            viewModels.FilterNextStage = filterNextStage
        End If

        ' ビューモデルを取得する
        Dim model = Await integratedAssessmentService.GetAllAssessmentAsync(userSEQ, corpSEQ, year, viewModels)
        If Not String.IsNullOrEmpty(filterName) Then
            model.FilterName = filterName
        End If
        If Not String.IsNullOrEmpty(filterPosition) Then
            model.FilterPosition = filterPosition
        End If
        If Not String.IsNullOrEmpty(filterDepart) Then
            model.FilterDepart = filterDepart
        End If
        If Not String.IsNullOrEmpty(filterPeriod) Then
            model.FilterPeriod = filterPeriod
        End If
        If Not String.IsNullOrEmpty(filterCurrentStage) Then
            model.FilterCurrentStage = filterCurrentStage
        End If
        If Not String.IsNullOrEmpty(filterNextStage) Then
            model.FilterNextStage = filterNextStage
        End If
        For i As Integer = 0 To model.SortFields.Count - 1
            If model.SortFields(i) = "所属部署" Then
                model.SortFields(i) = "部門"
            End If
        Next
        Return View(model)
    End Function

    ' [GET] 個人評価総合評価
    ' [GET] /IntegratedAssessment/AssessmentDetail
    '
    Public Async Function AssessmentDetail(year As Integer, userSEQ As Integer, Optional isEdit As Boolean = False) As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim model = Await integratedAssessmentService.GetAssessmentDetailAsync(year, userSEQ, isEdit)
        Return View("Assessment", model)
    End Function

    ' [GET] 個人評価総合評価
    ' [GET] /IntegratedAssessment/SummaryAssessment
    '
    Public Async Function SummaryAssessment() As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim userSEQ = User.Identity.GetUserId
        Dim model = Await integratedAssessmentService.GetAllAssessmentByUserAsync(userSEQ)

        Return View(model)
    End Function
End Class
