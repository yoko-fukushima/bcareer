Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.IO

<Authorize>
Public Class CompetencyController
    Inherits Controller

    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly competencyLib As CompetencyLib
    Private ReadOnly competencyService As CompetencyService
    Private ReadOnly notificationService As CompetencyNotificationService
    Private ReadOnly nService As NotificationService
    Private ReadOnly careerPathEvaluationService As CareerPathEvaluationService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CompetencyController")
    Private ReadOnly userSQL As UserSQL

    Sub New()
        careerPathService = New CareerPathService(db)
        assessmentService = New AssessmentService(db)
        competencyService = New CompetencyService(db)
        competencyLib = New CompetencyLib(db)
        notificationService = New CompetencyNotificationService(db)
        careerPathEvaluationService = New CareerPathEvaluationService(db)
        nService = New NotificationService(db)
        userSQL = New UserSQL(db)
    End Sub

    ' [GET] コンピテンシーシート
    ' [GET] /Competency/CompetencySheetExplation
    '
    Public Async Function CompetencySheetExplation(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetGradeForCompetency(careerPathId)
        Return View(model)
    End Function

    ' [GET] コンピテンシーシート
    ' [GET] /Competency/CompetencySheet
    '
    Public Async Function CompetencySheet(i As Integer, Optional s As Integer? = Nothing, Optional d As Boolean = False) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId
        Dim model = Await competencyService.GetCompetencyManagementAsync(userSEQ, i, s, d)
        Return View(model)
    End Function

    ' [UPDATE] 目標設定を始めから実施
    ' [POST] /Competency/RestartPlan
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function ResetPlan(i As Integer) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(i)

        ' DBを更新する
        Await competencyLib.ResetPlanAsync()

        ' ビューを表示する
        Return RedirectToAction("CompetencySheet", New With {i})
    End Function

    ' [UPDATE] コンピテンシーシート
    ' [POST] /Competency/TransitionPlan
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function TransitionPlan(i As Integer) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(i)

        ' DBを更新する
        Await competencyLib.StartPlanAsync()

        ' ビューを表示する
        Return RedirectToAction("CompetencySheet", New With {i})
    End Function

    ' [UPDATE] コンピテンシーシート
    ' [POST] /Competency/TransitionCheck
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function TransitionCheck(i As Integer) As Task(Of ActionResult)
        Await competencyLib.Init(i)

        ' DBを更新する
        Await competencyLib.StartCheckAsync()

        ' ビューを表示する
        Return RedirectToAction("CompetencySheet", New With {i})
    End Function

    Private Function ReturnCompetencySheet(v As CompetencySheetViewModel, Optional isDisplay As Boolean = False) As ActionResult
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("CompetencySheet", New With {.i = v.AssessmentEmployeeId, .d = isDisplay})
    End Function

    ' 評価対象者
    '   - オペ: save, submit
    '   - 保存: 目標
    Private Async Function Process01Plan(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "save" Then
            ' 更新処理をする
            Await competencyLib.SavePlanAsync(v)
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return ReturnCompetencySheet(v)

        ElseIf operation = "submit" Then
            ' 更新処理をする
            ' DBを更新する
            Await competencyLib.SubmitPlanAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await NotificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_REMAND)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_APPROVE)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return ReturnCompetencySheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 評価対象者
    '   - オペ: save, submit
    '   - 保存: 目標
    ' 1次評価者
    '   - オペ: save-remand01
    '   - 保存: 上長コメント、差戻コメント
    Private Async Function Process01PlanRemand(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "save" Then
            Return Await Process01Plan(v, operation)

        ElseIf operation = "submit" Then
            Return Await Process01Plan(v, operation)

        ElseIf operation = "save-remand01" Then
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveRemandPlanOrIgnoreAsync(v)
            Return ReturnCompetencySheet(v, False)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: save, approve
    '   - 保存: 上長コメント
    Private Async Function Process02PlanEnd(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "approve" Then
            ' DBを更新する
            Await competencyLib.ApprovePlanAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_REMAND)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_APPROVE)

            Return ReturnCompetencySheet(v, True)

        ElseIf operation = "save" Then
            ' DBを更新する
            Await competencyLib.SavePlanByEvaluatorAsync(v)

            Return ReturnCompetencySheet(v)
        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: save-remand01, approve
    '   - 保存: 上長コメント
    ' 2次評価者
    '   - オペ: save-remand02
    '   - 保存: 上長コメント
    '           差戻コメント
    Private Async Function Process02PlanEndRemand(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "approve" Then
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Return Await Process02PlanEnd(v, operation)

        ElseIf operation = "save-remand01" Then
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Return ReturnCompetencySheet(v)

        ElseIf operation = "save-remand02" Then
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveRemandPlanOrIgnoreAsync(v)
            Return ReturnCompetencySheet(v)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 2次評価者
    '   - オペ: save, approve
    '   - 保存: 上長コメント
    Private Async Function Process03PlanApprovalEnd01(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "approve" Then
            ' DBを更新する
            Await competencyLib.ApprovePlanAsync(v)

            ' 自己評価開始メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestStartEvaluationtAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_REMAND)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_APPROVE)

            Return ReturnCompetencySheet(v, True)

        ElseIf operation = "save" Then
            ' DBを更新する
            Await competencyLib.SavePlanByEvaluatorAsync(v)

            ' ビューを返す
            Return ReturnCompetencySheet(v)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 評価対象者
    '   - オペ: save, submit
    '   - 保存: 評価対象者グレード、評価対象者コメント
    Private Async Function Process05Check(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "save" Then
            Await competencyLib.SaveEvaluationAsync(v)

            Return ReturnCompetencySheet(v)

        ElseIf operation = "submit" Then
            ' DBを更新する
            Await competencyLib.SubmitEvaluationAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_REMAND)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_APPROVE)

            Return ReturnCompetencySheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 評価対象者
    '   - オペ: save, submit
    '   - 保存: 評価対象者グレード、評価対象者コメント
    ' 1次評価者
    '   - オペ: save-remand01
    '   - 保存: 評価対象者グレード、評価対象者コメント
    '           差戻コメント
    Private Async Function Process05CheckRemand(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "save" Then
            Return Await Process05Check(v, operation)

        ElseIf operation = "submit" Then
            Return Await Process05Check(v, operation)

        ElseIf operation = "save-remand01" Then
            Await competencyLib.SaveEvaluationAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveRemandEvaluationOrIgnoreAsync(v)
            Return ReturnCompetencySheet(v)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: save, submit
    '   - 保存: 2次評価者グレード、2次評価者コメント
    Private Async Function Process06CheckEnd(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "save" Then
            ' DBを更新する
            Await competencyLib.SaveEvaluationByEvaluatorAsync(v)

            Return ReturnCompetencySheet(v)

        ElseIf operation = "approve" Then
            ' DBを更新する
            Await competencyLib.ApproveEvaluationAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_REMAND)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_APPROVE)

            Return ReturnCompetencySheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: save, submit
    '   - 保存: 2次評価者グレード、2次評価者コメント
    '           評価対象者グレード、評価者評価コメント
    '           差戻コメント
    ' 2次評価者
    '   - オペ: save
    '   - 保存: 2次評価者グレード、2次評価者コメント
    '           評価対象者グレード、評価コメント
    '           差戻コメント
    Private Async Function Process06CheckEndRemand(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "approve" Then
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveEvaluationAsync(v)
            Await competencyLib.SaveEvaluationByEvaluatorAsync(v)
            Return Await Process06CheckEnd(v, operation)

        ElseIf operation = "save-remand01" Then
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveEvaluationAsync(v)
            Await competencyLib.SaveEvaluationByEvaluatorAsync(v)
            Return ReturnCompetencySheet(v)

        ElseIf operation = "save-remand02" Then
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveEvaluationAsync(v)
            Await competencyLib.SaveEvaluationByEvaluatorAsync(v)
            Await competencyLib.SaveRemandEvaluationOrIgnoreAsync(v)
            Return ReturnCompetencySheet(v)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    '  2次評価者
    '   - オペ: save, approve
    '   - 保存: 評価対象者グレード、評価対象者コメント、2次評価者グレード、2次評価者コメント
    Private Async Function Process07CheckApplovalEnd01(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "save" Then
            ' DBを更新する
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveEvaluationAsync(v)
            Await competencyLib.SaveEvaluationByEvaluatorAsync(v)

            Return ReturnCompetencySheet(v)

        ElseIf operation = "approve" Then
            ' DBを更新する
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveEvaluationAsync(v)
            Await competencyLib.SaveEvaluationByEvaluatorAsync(v)
            Await competencyLib.ApproveEvaluationAsync(v)

            ' 評価完了メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.EndEvaluationtAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_REMAND)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_COMPETENCY_APPROVE)

            Return ReturnCompetencySheet(v, False)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")

    End Function

    ' 2次評価者
    '   - オペ: open
    '   - オペ: save
    '   - 保存: 評価対象者グレード、評価対象者コメント、2次評価者グレード、2次評価者コメント
    Private Async Function Process08CheckApplovalEnd02(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)
        If operation = "save" Then
            ' DBを更新する
            Await competencyLib.SavePlanAsync(v)
            Await competencyLib.SavePlanByEvaluatorAsync(v)
            Await competencyLib.SaveEvaluationAsync(v)
            Await competencyLib.SaveEvaluationByEvaluatorAsync(v)

            Return ReturnCompetencySheet(v)

        ElseIf operation = "open" Then
            ' DBを更新する
            Await competencyLib.OpenAsync(v)

            ' 公開メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.OpenEvaluationtAsync(Request, userSEQ, v)

            Return ReturnCompetencySheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 2次評価者
    '   - オペ: open
    Private Async Function Process09AssessmentEnd(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await competencyLib.Init(v.AssessmentEmployeeId)

        If operation = "open" Then
            ' DBを更新する
            Await competencyLib.OpenAsync(v)

            ' 公開メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.OpenEvaluationtAsync(Request, userSEQ, v)

            Return ReturnCompetencySheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' [UPDATE] コンピテンシーシート
    ' [POST] /Competency/CompetencySheet
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CompetencySheet(v As CompetencySheetViewModel, operation As String) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Try
            Select Case v.Status
                Case G.COMPETENCY_STATUS_01_PLAN
                    Return Await Process01Plan(v, operation)

                Case G.COMPETENCY_STATUS_01_PLAN_REMAND
                    Return Await Process01PlanRemand(v, operation)

                Case G.COMPETENCY_STATUS_02_PLAN_END
                    Return Await Process02PlanEnd(v, operation)

                Case G.COMPETENCY_STATUS_02_PLAN_END_REMAND
                    Return Await Process02PlanEndRemand(v, operation)

                Case G.COMPETENCY_STATUS_03_PLAN_APPROVAL_END01
                    Return Await Process03PlanApprovalEnd01(v, operation)

                Case G.COMPETENCY_STATUS_04_PLAN_APPROVAL_END02
                    Throw New ErrorPageException("不正なオペレーションです。")

                Case G.COMPETENCY_STATUS_05_CHECK
                    Return Await Process05Check(v, operation)

                Case G.COMPETENCY_STATUS_05_CHECK_REMAND
                    Return Await Process05CheckRemand(v, operation)

                Case G.COMPETENCY_STATUS_06_CHECK_END
                    Return Await Process06CheckEnd(v, operation)

                Case G.COMPETENCY_STATUS_06_CHECK_END_REMAND
                    Return Await Process06CheckEndRemand(v, operation)

                Case G.COMPETENCY_STATUS_07_CHECK_APPROVAL_END01
                    Return Await Process07CheckApplovalEnd01(v, operation)

                Case G.COMPETENCY_STATUS_08_CHECK_APPROVAL_END02
                    Return Await Process08CheckApplovalEnd02(v, operation)

                Case G.COMPETENCY_STATUS_09_ASSESSMENT_END
                    Return Await Process09AssessmentEnd(v, operation)

                Case G.COMPETENCY_STATUS_10_ASSESSMENT_OPEN
                    Throw New ErrorPageException("不正なオペレーションです。")

            End Select

        Catch ex As ErrorPageException
            ViewBag.ErrorMessage = ex.Message
            Return View("ErrorMessage")
        End Try

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    ' [GET] グレード最終評価 JSON
    ' [POST] /Competency/CalculateGradesJson
    '
    <HttpPost>
    Public Async Function CalculateGradesJson(v As CompetencyGradeRequestModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            Return Json("-", JsonRequestBehavior.AllowGet)
        End If

        Try
            Dim competencyGradeLib = New CompetencyGradeLib(db)
            Await competencyGradeLib.Init(v.CareerPathId)
            Dim name = competencyGradeLib.GetGradeName(v.Grades)
            Return Json(name, JsonRequestBehavior.AllowGet)
        Catch ex As ErrorPageException
            Return Json("-", JsonRequestBehavior.AllowGet)
        End Try

        Return Json("-", JsonRequestBehavior.AllowGet)
    End Function

    ' [GET] プリントアウト
    ' [GET] Competency/CompetencySheetPrints
    Public Async Function CompetencySheetPrints(i As Integer, Optional s As Integer? = Nothing) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId

        Dim model = Await competencyService.GetCompetencyManagementAsync(userSEQ, i, s, True)

        Dim userInfo = Await userSQL.GetUserDbAsync(model.評価対象者SEQ)
        Dim staffName = userInfo.姓 & " " & userInfo.名
        model.ParamPrint0 = staffName
        model.ParamPrint1 = GetStatus(model.CurrentStatus)

        Return View(model)
    End Function

    Private Function GetStatus(s As Integer) As String
        If s < 40 Then
            Return "目標"
        Else
            Return "コンピテンシー"
        End If
    End Function

End Class
