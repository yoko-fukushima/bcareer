Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.IdentityExtension

<Authorize>
Public Class CoreValueController
    Inherits Controller

    Private ReadOnly coreValueService As CoreValueService
    Private ReadOnly coreValueLib As CoreValueLib
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly notificationService As CoreValueNotificationService
    Private ReadOnly nService As NotificationService
    Private ReadOnly careerPathEvaluationService As CareerPathEvaluationService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueController")
    Private ReadOnly assessmentGradeLib As AssessmentGradeLib

    Sub New()
        coreValueService = New CoreValueService(db)
        coreValueLib = New CoreValueLib(db)
        assessmentService = New AssessmentService(db)
        notificationService = New CoreValueNotificationService(db)
        careerPathEvaluationService = New CareerPathEvaluationService(db)
        nService = New NotificationService(db)
        assessmentGradeLib = New AssessmentGradeLib(db)
    End Sub

    ' [GET] コアバリューシート
    ' [GET] /CoreValue/CoreValueSheetExplation
    '
    Public Async Function CoreValueSheetExplation(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetGradeForCoreValue(careerPathId)
        Return View(model)
    End Function

    ' [GET] コアバリューシート
    ' [GET] /CoreValue/CoreValueSheet
    '
    Public Async Function CoreValueSheet(
        assessmentEmployeeId As Integer,
        reviewerId As Integer,
        Optional i As Integer = 0,
        Optional d As Boolean = False
    ) As Task(Of ActionResult)
        Dim model = Await coreValueService.GetAndCreateCoreValueAsync(i, assessmentEmployeeId, reviewerId, d)
        If i = 0 And d = True Then
            ' 保存・提出時
            Dim userSEQ = User.Identity.GetUserId
            If model.評価対象者SEQ = userSEQ Then
                ' 進捗に併せて遷移先を選択
                If model.Status = G.COREVALUE_STATUS_00_INIT Then
                    ' 本人が保存等
                    Return Redirect("/")
                Else
                    ' 本人提出後
                    Return View(model)
                End If
            Else
                Return RedirectToAction("CoreValueList")
            End If
        Else
            Return View(model)
        End If
    End Function

    Private Function ReturnCoreValueSheet(v As CoreValueEvaluationSheetViewModel, Optional isDisplay As Boolean = False) As ActionResult
        Dim userSEQ = HttpContext.User.Identity.GetUserId
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("CoreValueSheet", New With {.assessmentEmployeeId = v.年度評価個人設定Id, .reviewerId = userSEQ, .d = isDisplay})
    End Function

    Private Async Function SaveCoreValueSheet(v As CoreValueEvaluationSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await coreValueLib.Init(v.年度評価個人設定Id)

        If operation = "save" Then
            Await coreValueLib.SaveEvaluationAsync(v)
            Return ReturnCoreValueSheet(v, True)

        ElseIf operation = "submit" Then
            Await coreValueLib.SubmitEvaluationAsync(v)

            ' メール送信チェック
            Dim loginedUserSEQ = User.Identity.GetUserId
            Dim IsSendMail = Await coreValueService.IsLastEvaluatorAsync(loginedUserSEQ, v.年度評価個人設定Id)
            If IsSendMail Then
                ' 承認依頼メールを送信する
                Await notificationService.RequestFirstApprovalAsync(Request, v)
            End If

            Return ReturnCoreValueSheet(v, True)

        End If

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    ' [UPDATE] コアバリューシート
    ' [POST] /CoreValue/CoreValueSheet
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CoreValueSheet(v As CoreValueEvaluationSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Select Case v.Status
            Case G.COREVALUE_STATUS_05_CHECK,
                 G.COREVALUE_STATUS_05_CHECK_REMAND,
                 G.COREVALUE_STATUS_06_CHECK_END,
                 G.COREVALUE_STATUS_06_CHECK_END_REMAND,
                 G.COREVALUE_STATUS_07_CHECK_APPROVAL_END01
                Return Await SaveCoreValueSheet(v, operation)


            Case G.COREVALUE_STATUS_08_CHECK_APPROVAL_END02,
                     G.COREVALUE_STATUS_09_ASSESSMENT_END,
                     G.COREVALUE_STATUS_10_ASSESSMENT_OPEN
                Throw New ErrorPageException("不正なオペレーションです。")

        End Select

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    ' [UPDATE] コアバリューシート
    ' [POST] /CoreValue/CoreValueList
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CoreValueList(v As CoreValueEvaluatorSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        For i As Integer = 0 To v.ListCoreValueSheet.Count - 1
            If v.評価者一覧(i).IsChecked Then
                Select Case v.ListCoreValueSheet(i).Status
                    Case G.COREVALUE_STATUS_05_CHECK,
                         G.COREVALUE_STATUS_05_CHECK_REMAND,
                         G.COREVALUE_STATUS_06_CHECK_END,
                         G.COREVALUE_STATUS_06_CHECK_END_REMAND,
                         G.COREVALUE_STATUS_07_CHECK_APPROVAL_END01
                        Await SaveCoreValueSheet(v.ListCoreValueSheet(i), operation)


                    Case G.COREVALUE_STATUS_08_CHECK_APPROVAL_END02,
                         G.COREVALUE_STATUS_09_ASSESSMENT_END,
                         G.COREVALUE_STATUS_10_ASSESSMENT_OPEN
                        Throw New ErrorPageException("不正なオペレーションです。")
                End Select
            End If
        Next

        Return RedirectToAction("CoreValueList", New With {v.Year, v.CareerPathId, v.Status})

        '' エラーを表示する
        'ViewBag.ErrorMessage = Message.ERROR_NG
        'Return View("ErrorMessage")
    End Function


    ' [GET] コアバリューシート ほかの人を評価する
    ' [GET] /CoreValue/CoreValueList
    '
    Public Async Function CoreValueList(year As Integer?, careerPathId As Integer?, status As Integer?) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId
        Dim model = Await coreValueService.GetCoreValueListAsync(corpSEQ, year, userSEQ, careerPathId, status)
        Return View(model)
    End Function

    ' [GET] コアバリューシート集計
    ' [GET] /CoreValue/CoreValueTotal
    '
    Public Async Function CoreValueTotal(assessmentEmployeeId As Integer, Optional d As Boolean = False) As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim userSEQ = User.Identity.GetUserId
        Dim model = Await coreValueService.GetCoreValueTotalAsync(assessmentEmployeeId, userSEQ, d)
        Return View(model)
    End Function

    Private Async Function ApproveCoreValue(v As CoreValueTotalSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await coreValueLib.Init(v.AssessmentEmployeeId)

        If operation = "approve1" Then
            ' DBを更新する
            Await coreValueLib.ApproveAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COREVALUE_APPROVE)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COREVALUE_REMAND1)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COREVALUE_REMAND2)

            ' ビューを返す
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("CoreValueTotal", New With {v.AssessmentEmployeeId, .d = True})

        ElseIf operation = "approve2" Then
            ' DBを更新する
            Await coreValueLib.ApproveAsync(v)

            ' 評価完了メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.EndEvaluationtAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COREVALUE_APPROVE)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COREVALUE_REMAND1)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COREVALUE_REMAND2)

            ' ビューを返す
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("CoreValueTotal", New With {v.AssessmentEmployeeId, .d = False})
        End If

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    Private Async Function OpenCoreValue(v As CoreValueTotalSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await coreValueLib.Init(v.AssessmentEmployeeId)

        If operation = "save" Then
            ' DBを更新する
            Await coreValueLib.ApproveAsync(v)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("CoreValueTotal", New With {v.AssessmentEmployeeId})

        ElseIf operation = "open" Then
            Await coreValueLib.OpenAsync()

            ' 公開メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.OpenEvaluationtAsync(Request, userSEQ, v)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("CoreValueTotal", New With {v.AssessmentEmployeeId, .d = True})
        End If

        If operation = "reject" Then
            If v.評価対象者評価.評価済み = False Then
                Await coreValueService.RevertedReviewedlAsync(v.評価対象者SEQ, v.AssessmentEmployeeId)
            End If
        End If


        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    ' [UPDATE] コアバリューシート集計
    ' [POST] /CoreValue/CoreValueTotal
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CoreValueTotal(v As CoreValueTotalSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Select Case v.Status
            Case G.COREVALUE_STATUS_05_CHECK,
                 G.COREVALUE_STATUS_05_CHECK_REMAND
                Throw New ErrorPageException("不正なオペレーションです。")

            Case G.COREVALUE_STATUS_06_CHECK_END,
                 G.COREVALUE_STATUS_06_CHECK_END_REMAND,
                 G.COREVALUE_STATUS_07_CHECK_APPROVAL_END01
                Return Await ApproveCoreValue(v, operation)

            Case G.COREVALUE_STATUS_08_CHECK_APPROVAL_END02,
                 G.COREVALUE_STATUS_09_ASSESSMENT_END
                Return Await OpenCoreValue(v, operation)

            Case G.COREVALUE_STATUS_10_ASSESSMENT_OPEN
                Throw New ErrorPageException("不正なオペレーションです。")

        End Select

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    ' [GET] グレード最終評価 JSON
    ' [POST] /CoreValue/CalculateGradesJson
    '
    <HttpPost>
    Public Async Function CalculateGradesJson(v As CoreValueGradeRequestModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            Return Json("-", JsonRequestBehavior.AllowGet)
        End If

        Try
            Dim coreValueGradeLib = New CoreValueGradeLib(db)
            Await coreValueGradeLib.Init(v.CareerPathId)
            Dim name = coreValueGradeLib.GetEvaluationGrade(v.Grades).名前
            Return Json(name, JsonRequestBehavior.AllowGet)
        Catch ex As ErrorPageException
            Return Json("-", JsonRequestBehavior.AllowGet)
        End Try

        Return Json("-", JsonRequestBehavior.AllowGet)
    End Function

    ' [UPDATE] コアバリューシート集計
    ' [POST] /CoreValue/CoreValueRevert
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CoreValueRevert(assessmentEmployeeId As Integer, reviewedEmployeeId As Integer) As Task(Of ActionResult)
        Await coreValueService.RevertedReviewedlAsync(assessmentEmployeeId, reviewedEmployeeId)
        If Request.UrlReferrer IsNot Nothing Then
            Return Redirect(Request.UrlReferrer.ToString())
        End If
        Return RedirectToAction("CoreValueTotal", "CoreValue", assessmentEmployeeId)
    End Function

End Class
