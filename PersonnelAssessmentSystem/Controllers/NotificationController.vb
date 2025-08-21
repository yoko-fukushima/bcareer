Imports System.Threading.Tasks
Imports log4net
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.IdentityExtension

<Authorize>
Public Class NotificationController
    Inherits Controller

    Private ReadOnly notificationService As NotificationService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("NotificationController")

    Sub New()
        notificationService = New NotificationService(db)
    End Sub

    ' [GET] お知らせ 詳細
    ' [GET] /Notification/NotificationDetail
    '
    Public Async Function NotificationDetail(i As Integer) As Task(Of ActionResult)
        Await notificationService.ReadNotificationAsync(New List(Of Integer) From {i})
        Dim model = Await notificationService.GetNotificationAsync(i)
        Return View(model)
    End Function

    ' [GET] お知らせ 差戻
    ' [GET] /Notification/Remand
    '
    Public Async Function Remand(i As Integer, sheet As String, Optional h As Integer = G.HALF_FIRST) As Task(Of ActionResult)
        Dim model = Await notificationService.GetEmptyRemandAsync(i, sheet, h)
        Return View(model)
    End Function

    ' [CREATE] お知らせ 差戻
    ' [POST] /Notification/Remand
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Remand(viewModel As RemandViewModel, TableViewComment As List(Of 目標評価)) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' DBモデルを作成する
        Dim dbModel = Await notificationService.UpdateRemandAsync(viewModel)

        ' メールを送信する
        Dim service = New NotificationService(db)
        Await service.EmailRemandAsync(Request, dbModel)

        ' 通知を削除、手続き種別を求める
        Dim userSEQ = User.Identity.GetUserId
        Dim processType = G.REVIEW_TYPE_TARGET
        If viewModel.手続き種別 = G.PROCEDURE_TYPE_TARGET_REMAND Then
            processType = G.REVIEW_TYPE_TARGET

            ' 通知を削除
            Await notificationService.UpdateConfiremdAllAsync(dbModel.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_APPROVE, dbModel.Half)
            Await notificationService.UpdateConfiremdAllAsync(dbModel.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_REMAND, dbModel.Half)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("Reviewer", "Reviewer", New With {.year = dbModel.年度, .type = processType})
        ElseIf viewModel.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_REMAND Then
            processType = G.REVIEW_TYPE_COMPETENCY

            ' 通知を削除
            Await notificationService.UpdateConfiremdAllAsync(dbModel.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_APPROVE)
            Await notificationService.UpdateConfiremdAllAsync(dbModel.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_REMAND)

            Return RedirectToAction("Reviewer", "Reviewer", New With {.year = dbModel.年度, .type = processType})
        Else
            Return RedirectToAction("Reviewer", "Reviewer", New With {.year = dbModel.年度, .type = processType})
        End If
    End Function

    ' [GET] お知らせ 差戻 コアバリュー
    ' [GET] /Notification/RemandCoreValue
    '
    Public Async Function RemandCoreValue(i As Integer, notificationUserSEQ As Integer) As Task(Of ActionResult)
        Dim model = Await notificationService.GetEmptyRemandCoreValueAsync(i, notificationUserSEQ)
        Return View(model)
    End Function

    ' [CREATE] お知らせ 差戻 コアバリュー
    ' [POST] /Notification/RemandCoreValue
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function RemandCoreValue(viewModel As RemandViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' DBモデルを作成する
        Dim dbModel = Await notificationService.UpdateRemandCoreValueAsync(viewModel)

        ' メールを送信する
        Dim service = New NotificationService(db)
        Await service.EmailRemandCoreValueAsync(Request, dbModel)

        Return RedirectToAction("CoreValueTotal", "CoreValue", New With {viewModel.AssessmentEmployeeId, .d = False})
    End Function


    ' [UPDATE] お知らせ 確認済み
    ' [POST] /Notification/Confirmed
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Confirmed(v As NotificationPageViewModel, operation As String) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        If operation = "delete" Then
            Dim id = v.通知一覧.Where(Function(n) n.StatusChecked = True).Select(Function(n) n.Id).ToList()
            Await notificationService.UpdateConfiremdAsync(id)
        ElseIf operation = "read" Then
            Dim id = v.通知一覧.Where(Function(n) n.StatusChecked = True).Select(Function(n) n.Id).ToList()
            Await notificationService.ReadNotificationAsync(id)
        ElseIf operation = "unRead" Then
            Dim id = v.通知一覧.Where(Function(n) n.StatusChecked = True).Select(Function(n) n.Id).ToList()
            Await notificationService.UnReadNotificationAsync(id)
        End If

        Return RedirectToAction("News", "Home")
    End Function

    ' [GET] 通知のカウント
    ' [GET] /Notification/Notifications
    Public Async Function Notifications() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId()
        Dim userSEQ = User.Identity.GetUserId()
        Dim v = Await notificationService.ListNewsAsync(corpSEQ, userSEQ, 0)

        Dim unreadCount = If(v.通知一覧.Count() > 99, "99+", v.通知一覧.Count().ToString())
        ' Jsonを返す
        Return Json(unreadCount, JsonRequestBehavior.AllowGet)
    End Function
End Class
