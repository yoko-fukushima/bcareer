Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

<Authorize>
Public Class TargetController
    Inherits Controller

    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly targetLib As TargetLib
    Private ReadOnly targetService As TargetService
    Private ReadOnly notificationService As TargetNotificationService
    Private ReadOnly nService As NotificationService
    Private ReadOnly careerPathEvaluationService As CareerPathEvaluationService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("TargetController")
    Private ReadOnly userSQL As UserSQL

    Sub New()
        careerPathService = New CareerPathService(db)
        assessmentService = New AssessmentService(db)
        targetService = New TargetService(db)
        targetLib = New TargetLib(db)
        notificationService = New TargetNotificationService(db)
        nService = New NotificationService(db)
        careerPathEvaluationService = New CareerPathEvaluationService(db)
        userSQL = New UserSQL(db)
    End Sub

    ' [GET] 目標管理シート説明
    ' [GET] /Target/TargetSheetExplation
    '
    Public Async Function TargetSheetExplation(careerPathId As Integer, half As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetGradeForTarget(careerPathId, half)
        Return View(model)
    End Function

    ' [GET] 目標管理シート
    ' [GET] /Target/TargetSheet
    '
    Public Async Function TargetSheet(i As Integer, h As Integer, Optional s As Integer? = Nothing, Optional d As Boolean = False) As Task(Of ActionResult)
        Dim model = Await targetService.GetTargetManagementAsync(i, h, s, d)
        Return View(model)
    End Function

    ' [GET] 目標管理シート詳細
    ' [GET] /Target/Target
    '
    Public Async Function Target(i As Integer) As Task(Of ActionResult)
        Dim viewModel = Await targetService.GetTarget(i)

        Return View("TargetSheetDetail", viewModel)
    End Function

    ' [GET] 目標管理シート詳細
    ' [GET] /Target/AddTarget
    '
    Public Async Function AddTarget(i As Integer, h As Integer) As Task(Of ActionResult)
        ' DBモデルを作成する
        Dim viewModel = Await targetService.GetEmptyTarget(i, h)

        ' ビューを表示する
        Return View("TargetSheetDetail", viewModel)
    End Function

    ' [UPDATE] 目標管理シート詳細
    ' [POST] /Target/Target
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Target(v As TargetViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' 初期化
        Await targetService.UpdateOrCreateTargetAsync(v)

        ' ビューを表示する
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("TargetSheet", New With {.i = v.年度評価個人設定Id, .h = v.Half})
    End Function

    ' [DELETE] 目標管理シート詳細
    ' [POST] /Target/DeleteTarget
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteTarget(i As Integer) As Task(Of ActionResult)
        Dim t = Await targetService.GetTarget(i)

        Await targetService.DeleteTargetAsync(i)

        ' ビューを表示する
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("TargetSheet", New With {.i = t.年度評価個人設定Id, .h = t.Half})
    End Function

    ' [CREATE] 目標管理シート詳細
    ' [POST] /Target/CopyTarget
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CopyTarget(i As Integer, h As Integer) As Task(Of ActionResult)
        ' DBモデルをコピーする
        Dim userSEQ = User.Identity.GetUserId
        Await targetService.CopyTargetAsync(i, h)

        ' ビューを表示する
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("TargetSheet", New With {i, h})
    End Function

    ' [UPDATE] 目標設定を始めから実施
    ' [POST] /Target/RestartPlan
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function ResetPlan(i As Integer, h As Integer) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(i, h)

        ' DBを更新する
        Await targetLib.ResetPlanAsync()

        ' ビューを表示する
        Return RedirectToAction("TargetSheet", New With {i, h})
    End Function

    ' [UPDATE] 目標管理シート
    ' [POST] /Target/TransitionPlan
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function TransitionPlan(i As Integer, h As Integer) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(i, h)

        ' DBを更新する
        Await targetLib.StartPlanAsync()

        ' ビューを表示する
        Return RedirectToAction("TargetSheet", New With {i, h, .s = G.TARGET_STATUS_01_PLAN})
    End Function

    ' [UPDATE] 目標管理シート
    ' [POST] /Target/TransitionCheck
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function TransitionCheck(i As Integer, h As Integer) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(i, h)

        ' DBを更新する
        Await targetLib.StartCheckAsync()

        ' ビューを表示する
        Return RedirectToAction("TargetSheet", New With {i, h, .s = G.TARGET_STATUS_05_CHECK})
    End Function

    Private Function ReturnTargetSheet(v As TargetSheetViewModel, Optional isDisplay As Boolean = False) As ActionResult
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("TargetSheet", New With {.i = v.AssessmentEmployeeId, .h = v.Half, .d = isDisplay})
    End Function

    Private Async Function Process01Plan(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        ' 更新処理をする
        Try
            Await targetLib.SubmitPlanAsync()
        Catch ex As ErrorPageException
            TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
            Return RedirectToAction("TargetSheet", New With {.i = v.AssessmentEmployeeId, .h = v.Half, .s = G.TARGET_STATUS_01_PLAN})
        End Try

        ' 承認依頼メールを送信する
        Dim userSEQ = User.Identity.GetUserId
        Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

        ' 通知を削除
        Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_APPROVE, v.Half)
        Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_REMAND, v.Half)

        ' ビューを返す
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("TargetSheet", New With {.i = v.AssessmentEmployeeId, .h = v.Half, .s = G.TARGET_STATUS_01_PLAN, .d = True})
    End Function

    ' 評価対象者
    '   - オペ: submit
    '   - 保存: 目標
    ' 1次評価者
    '   - オペ: save-remand01
    '   - 保存: 上長コメント, 差戻コメント
    Private Async Function Process01PlanRemand(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "save-remand01" Then
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveRemandPlanOrIgnoreAsync(v)
            Return ReturnTargetSheet(v, False)

        ElseIf operation = "submit" Then
            Return Await Process01Plan(v, operation)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: save, approve
    '   - 保存: 上長コメント
    Private Async Function Process02PlanEnd(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "approve" Then
            ' DBを更新する
            Await targetLib.ApprovePlanAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_APPROVE, v.Half)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_REMAND, v.Half)

            Return ReturnTargetSheet(v, True)

        ElseIf operation = "save" Then
            ' DBを更新する
            Await targetLib.SavePlanByEvaluatorAsync(v)

            Return ReturnTargetSheet(v)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: approve, save-remand01
    '   - 保存: 上長コメント
    ' 2次評価者
    '   - オペ: save-remand02
    '   - 保存: 上長コメント
    '           差戻コメント
    Private Async Function Process02PlanEndRemand(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "approve" Then
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Return Await Process02PlanEnd(v, operation)

        ElseIf operation = "save-remand01" Then
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Return ReturnTargetSheet(v, False)

        ElseIf operation = "save-remand02" Then
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveRemandPlanOrIgnoreAsync(v)
            Return ReturnTargetSheet(v, False)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 2次評価者
    '   - オペ: save, approve
    '   - 保存: 上長コメント
    Private Async Function Process03PlanApprovalEnd01(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "approve" Then
            ' DBを更新する
            Await targetLib.ApprovePlanAsync(v)

            ' 自己評価開始メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestStartEvaluationtAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_APPROVE, v.Half)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_REMAND, v.Half)

            Return ReturnTargetSheet(v, True)

        ElseIf operation = "save" Then
            ' DBを更新する
            Await targetLib.SavePlanByEvaluatorAsync(v)

            ' ビューを返す
            Return ReturnTargetSheet(v)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 評価対象者
    '   - オペ: save, submit
    '   - 保存: 評価対象者グレード、評価対象者コメント
    Private Async Function Process05Check(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "save" Then
            Await targetLib.SaveEvaluationAsync(v)
            Return ReturnTargetSheet(v)

        ElseIf operation = "submit" Then
            ' DBを更新する
            Await targetLib.SubmitEvaluationAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_APPROVE, v.Half)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_REMAND, v.Half)

            Return ReturnTargetSheet(v, True)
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
    Private Async Function Process05CheckRemand(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "save" Then
            Return Await Process05Check(v, operation)

        ElseIf operation = "submit" Then
            Return Await Process05Check(v, operation)

        ElseIf operation = "save-remand01" Then
            Await targetLib.SaveEvaluationAsync(v)
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveRemandEvaluationOrIgnoreAsync(v)
            Return ReturnTargetSheet(v, False)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: save, approve
    '   - 保存: 2次評価者グレード、2次評価者コメント
    Private Async Function Process06CheckEnd(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "save" Then
            ' DBを更新する
            Await targetLib.SaveEvaluationByEvaluatorAsync(v)

            Return ReturnTargetSheet(v)

        ElseIf operation = "approve" Then
            ' DBを更新する
            Await targetLib.ApproveEvaluationAsync(v)

            ' 承認依頼メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.RequestApprovalAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_APPROVE, v.Half)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_REMAND, v.Half)

            Return ReturnTargetSheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 1次評価者
    '   - オペ: approve, save-remand01
    '   - 保存: 2次評価者グレード、2次評価者コメント
    '           評価対象者グレード、評価者評価コメント
    '           差戻コメント
    ' 2次評価者
    '   - オペ: save-remand02
    '   - 保存: 2次評価者グレード、2次評価者コメント
    '           評価対象者グレード、評価コメント
    '           差戻コメント
    Private Async Function Process06CheckEndRemand(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "approve" Then
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveEvaluationAsync(v)
            Await targetLib.SaveEvaluationByEvaluatorAsync(v)
            Return Await Process06CheckEnd(v, operation)

        ElseIf operation = "save-remand01" Then
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveEvaluationAsync(v)
            Await targetLib.SaveEvaluationByEvaluatorAsync(v)
            Return ReturnTargetSheet(v, False)

        ElseIf operation = "save-remand02" Then
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveRemandEvaluationOrIgnoreAsync(v)
            Await targetLib.SaveEvaluationAsync(v)
            Await targetLib.SaveEvaluationByEvaluatorAsync(v)
            Return ReturnTargetSheet(v, False)

        End If

        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    '  2次評価者
    '   - オペ: save, approve
    '   - 保存: 評価対象者グレード、評価対象者コメント、2次評価者グレード、2次評価者コメント
    Private Async Function Process07CheckApplovalEnd01(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "save" Then
            ' DBを更新する
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveEvaluationAsync(v)
            Await targetLib.SaveEvaluationByEvaluatorAsync(v)

            Return ReturnTargetSheet(v)

        ElseIf operation = "approve" Then
            ' DBを更新する
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveEvaluationAsync(v)
            Await targetLib.SaveEvaluationByEvaluatorAsync(v)
            Await targetLib.ApproveEvaluationAsync(v)

            ' 評価完了メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.EndEvaluationtAsync(Request, userSEQ, v)

            ' 通知を削除
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_APPROVE, v.Half)
            Await nService.UpdateConfiremdAllAsync(v.AssessmentEmployeeId, userSEQ, G.PROCEDURE_TYPE_TARGET_REMAND, v.Half)

            Return ReturnTargetSheet(v, False)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 2次評価者
    '   - オペ: save, open
    '   - 保存: 評価対象者グレード、評価対象者コメント、2次評価者グレード、2次評価者コメント
    Private Async Function Process08CheckApplovalEnd02(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "save" Then
            ' DBを更新する
            Await targetLib.SavePlanByEvaluatorAsync(v)
            Await targetLib.SaveEvaluationAsync(v)
            Await targetLib.SaveEvaluationByEvaluatorAsync(v)

            Return ReturnTargetSheet(v)

        ElseIf operation = "open" Then
            ' DBを更新する
            Await targetLib.OpenAsync(v)

            ' 公開メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.OpenEvaluationtAsync(Request, userSEQ, v)

            Return ReturnTargetSheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' 2次評価者
    '   - オペ: open
    Private Async Function Process09AssessmentEnd(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 初期化
        Await targetLib.Init(v.AssessmentEmployeeId, v.Half)

        If operation = "open" Then
            ' DBを更新する
            Await targetLib.OpenAsync(v)

            ' 公開メールを送信する
            Dim userSEQ = User.Identity.GetUserId
            Await notificationService.OpenEvaluationtAsync(Request, userSEQ, v)

            Return ReturnTargetSheet(v, True)
        End If

        ' ビューを返す
        ViewBag.ErrorMessage = "不正なオペレーションです。"
        Return View("ErrorMessage")
    End Function

    ' [UPDATE] 目標管理シート
    ' [POST] /Target/TargetSheet
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function TargetSheet(v As TargetSheetViewModel, operation As String) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Select Case v.Status
            Case G.TARGET_STATUS_01_PLAN
                Return Await Process01Plan(v, operation)

            Case G.TARGET_STATUS_01_PLAN_REMAND
                Return Await Process01PlanRemand(v, operation)

            Case G.TARGET_STATUS_02_PLAN_END
                Return Await Process02PlanEnd(v, operation)

            Case G.TARGET_STATUS_02_PLAN_END_REMAND
                Return Await Process02PlanEndRemand(v, operation)

            Case G.TARGET_STATUS_03_PLAN_APPROVAL_END01
                Return Await Process03PlanApprovalEnd01(v, operation)

            Case G.TARGET_STATUS_04_PLAN_APPROVAL_END02
                Throw New ErrorPageException("不正なオペレーションです。")

            Case G.TARGET_STATUS_05_CHECK
                Return Await Process05Check(v, operation)

            Case G.TARGET_STATUS_05_CHECK_REMAND
                Return Await Process05CheckRemand(v, operation)

            Case G.TARGET_STATUS_06_CHECK_END
                Return Await Process06CheckEnd(v, operation)

            Case G.TARGET_STATUS_06_CHECK_END_REMAND
                Return Await Process06CheckEndRemand(v, operation)

            Case G.TARGET_STATUS_07_CHECK_APPROVAL_END01
                Return Await Process07CheckApplovalEnd01(v, operation)

            Case G.TARGET_STATUS_08_CHECK_APPROVAL_END02
                Return Await Process08CheckApplovalEnd02(v, operation)

            Case G.TARGET_STATUS_09_ASSESSMENT_END
                Return Await Process09AssessmentEnd(v, operation)

            Case G.TARGET_STATUS_10_ASSESSMENT_OPEN
                Throw New ErrorPageException("不正なオペレーションです。")

        End Select

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    ' [GET] グレード最終評価 JSON
    ' [POST] /Target/CalculateGradesJson
    '
    <HttpPost>
    Public Async Function CalculateGradesJson(v As TargetGradeRequestModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            Return Json("-", JsonRequestBehavior.AllowGet)
        End If

        Try
            Dim targetGradeLib = New TargetGradeLib(db)
            Await targetGradeLib.Init(v.CareerPathId, v.Half)

            ' ランク取得
            Dim name = targetGradeLib.GetEvaluationGrade(v.Grades).名前

            Return Json(name, JsonRequestBehavior.AllowGet)
        Catch ex As ErrorPageException
            Return Json("-", JsonRequestBehavior.AllowGet)
        End Try

        Return Json("-", JsonRequestBehavior.AllowGet)
    End Function

    ' [GET] プリントアウト
    ' [GET] Target/TargetSheetPrints
    Public Async Function TargetSheetPrints(i As Integer, h As Integer) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId

        Dim model = Await targetService.GetTargetManagementAsync(i, h, Nothing, True)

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
