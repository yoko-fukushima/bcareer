Imports System.Threading.Tasks
Imports log4net
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception

Public Class TargetService
    Private ReadOnly logger As ILog = LogManager.GetLogger("TargetService")
    Private ReadOnly targetSQL As TargetSQL
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly gradeService As GradeService
    Private ReadOnly targetGradeLib As TargetGradeLib
    Private ReadOnly notificationService As NotificationService
    Private ReadOnly evaluationGradeService As EvaluationGradeService

    Sub New(db)
        targetSQL = New TargetSQL(db)
        assessmentService = New AssessmentService(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        employeeService = New EmployeeService(db)
        gradeService = New GradeService(db)
        targetGradeLib = New TargetGradeLib(db)
        notificationService = New NotificationService(db)
        evaluationGradeService = New EvaluationGradeService(db)
    End Sub

    ' [権限チェック]
    Public Async Function Can(targetId As Integer) As Task(Of Boolean)
        Dim targetDb = Await targetSQL.GetTargetDbAsync(targetId)
        Await assessmentService.Can(targetDb.年度評価個人設定Id)
        Return True
    End Function

    ' [get] 目標評価管理
    Public Async Function GetTargetManagementAsync(
        assessmentEmployeeId As Integer,
        half As Integer,
        Optional Status As Integer? = Nothing,
        Optional onlyDisplay As Boolean = False,
        Optional ignoreAuth As Boolean = False
    ) As Task(Of TargetSheetViewModel)
        ' 権限チェック
        ' 評価対象者、1次評価者、2次評価者
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        If Not ignoreAuth Then
            PolicyUtil.CanShowAssessment(settingDb)
        End If

        Dim progressDb = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)
        Dim mDb = Await targetSQL.GetTargetManagementDbAsync(settingDb.Id, half)
        Dim targetsDb = Await targetSQL.ListTargetDbAsync(settingDb.Id, half)
        Dim targetIds = targetsDb.Select(Function(t) t.Id).ToList
        Dim グレード数 = careerPathDb.目標上期グレード数
        If mDb.期 = G.HALF_SECOND Then
            グレード数 = careerPathDb.目標下期グレード数
        End If
        Dim achievementsDb = Await targetSQL.ListTargetAchievementDbAsync(targetIds, グレード数)
        Dim mapId2Employee = Await employeeService.MapEmployeesWithDeletedAsync(settingDb.事業所SEQ)

        Dim targetReviewComment = targetsDb.Select(Function(t) t.評価対象者コメント).ToList
        Dim flagTargetComment As Boolean = False

        flagTargetComment = targetReviewComment.Any(Function(comment) Not String.IsNullOrEmpty(comment))

        Dim savedCommentsDb = New List(Of SavedCommentViewModel)
        savedCommentsDb = Await targetSQL.GetTargetSavedCommentDbAsync(settingDb.Id, half)

        ' グレード一覧
        Dim グレード一覧 As List(Of SelectListItem)
        If half = G.HALF_FIRST Then
            グレード一覧 = Await gradeService.ListTargetFirstOptionsAsync(settingDb.キャリアパスId)
        Else
            グレード一覧 = Await gradeService.ListTargetSecondOptionsAsync(settingDb.キャリアパスId)
        End If

        Dim 評価対象者名 = FormatUtil.UserName(settingDb.評価対象者SEQ, mapId2Employee)

        ' 目標一覧
        Dim 目標一覧 = New List(Of TargetViewModel)
        Dim 評価対象者グレード一覧 = New List(Of TargetGradeModel)
        Dim 一次評価者グレード一覧 = New List(Of TargetGradeModel)
        Dim 二次評価者グレード一覧 = New List(Of TargetGradeModel)
        Dim targetsAchievementsDb = achievementsDb.GroupBy(Function(a) a.目標評価Id).ToList
        For Each targetDb In targetsDb
            ' 達成度一覧
            Dim 達成度一覧 = New List(Of TargetAchievementViewModel)
            Dim targetAchievementsDb = targetsAchievementsDb.Find(Function(m) m.Key = targetDb.Id)
            If targetAchievementsDb Is Nothing Then
                Throw New ResourceNotFoundException("目標達成基準が存在しません。")
            End If

            For Each targetAchievementDb In targetAchievementsDb
                達成度一覧.Add(New TargetAchievementViewModel With {
                    .No = targetAchievementDb.達成基準No,
                    .名前 = targetSQL.GetAchievemenName(targetAchievementDb.達成基準No, グレード一覧),
                    .達成基準 = targetAchievementDb.目標達成基準
                })
            Next

            ' 達成度一覧を降順にする
            達成度一覧 = 達成度一覧.OrderByDescending(Function(m) m.No).ToList

            目標一覧.Add(New TargetViewModel With {
                .TargetId = targetDb.Id,
                .年度評価個人設定Id = settingDb.Id,
                .目標No = targetDb.目標No,
                .half = half,
                .ウエイト = targetDb.目標ウェイト,
                .一次評価者コメント = targetDb.一次評価者コメント,
                .一次評価者評価グレード = targetDb.一次評価者評価グレード,
                .二次評価者コメント = targetDb.二次評価者コメント,
                .二次評価者評価グレード = targetDb.二次評価者評価グレード,
                .共通コメント = targetDb.共通コメント,
                .具体的目標 = targetDb.目標設定具体的目標,
                .役割 = targetDb.役割,
                .手段_手法 = targetDb.目標達成手段_手法,
                .評価対象者SEQ = settingDb.評価対象者SEQ,
                .評価対象者コメント = targetDb.評価対象者コメント,
                .評価対象者名 = 評価対象者名,
                .評価対象者評価グレード = targetDb.評価対象者評価グレード,
                .達成度一覧 = 達成度一覧
            })

            評価対象者グレード一覧.Add(New TargetGradeModel With {
                .Id = targetDb.Id,
                .No = targetDb.評価対象者評価グレード,
                .W = targetDb.目標ウェイト
            })

            一次評価者グレード一覧.Add(New TargetGradeModel With {
                .Id = targetDb.Id,
                .No = targetDb.一次評価者評価グレード,
                .W = targetDb.目標ウェイト
            })

            二次評価者グレード一覧.Add(New TargetGradeModel With {
                .Id = targetDb.Id,
                .No = targetDb.二次評価者評価グレード,
                .W = targetDb.目標ウェイト
            })
        Next

        ' 進捗
        Dim 進捗 = progressDb.目標管理_上期進捗
        If half = G.HALF_SECOND Then
            進捗 = progressDb.目標管理_下期進捗
        End If

        ' 差戻
        Dim 計画_1次差戻 = progressDb.目標管理_上期計画_1次差戻
        Dim 計画_2次差戻 = progressDb.目標管理_上期計画_2次差戻
        Dim 評価_1次差戻 = progressDb.目標管理_上期評価_1次差戻
        Dim 評価_2次差戻 = progressDb.目標管理_上期評価_2次差戻
        Dim 計画_1次差戻コメント = progressDb.目標管理_上期計画_1次差戻コメント
        Dim 計画_2次差戻コメント = progressDb.目標管理_上期計画_2次差戻コメント
        Dim 評価_1次差戻コメント = progressDb.目標管理_上期評価_1次差戻コメント
        Dim 評価_2次差戻コメント = progressDb.目標管理_上期評価_2次差戻コメント
        If half = G.HALF_SECOND Then
            計画_1次差戻 = progressDb.目標管理_下期計画_1次差戻
            計画_2次差戻 = progressDb.目標管理_下期計画_2次差戻
            評価_1次差戻 = progressDb.目標管理_下期評価_1次差戻
            評価_2次差戻 = progressDb.目標管理_下期評価_2次差戻
            計画_1次差戻コメント = progressDb.目標管理_下期計画_1次差戻コメント
            計画_2次差戻コメント = progressDb.目標管理_下期計画_2次差戻コメント
            評価_1次差戻コメント = progressDb.目標管理_下期評価_1次差戻コメント
            評価_2次差戻コメント = progressDb.目標管理_下期評価_2次差戻コメント
        End If

        ' 評価公開
        Dim 評価公開 = progressDb.目標管理_上期評価公開
        If half = G.HALF_SECOND Then
            評価公開 = progressDb.目標管理_下期評価公開
        End If

        ' ステータス
        If Status Is Nothing Then
            Status = GetStatus(進捗, 計画_1次差戻, 計画_2次差戻, 評価_1次差戻, 評価_2次差戻, 評価公開)
        End If
        Dim CurrentStatus = GetStatus(進捗, 計画_1次差戻, 計画_2次差戻, 評価_1次差戻, 評価_2次差戻, 評価公開)

        Dim 差戻中 = False
        If Status = G.TARGET_STATUS_01_PLAN_REMAND Or
           Status = G.TARGET_STATUS_02_PLAN_END_REMAND Or
           Status = G.TARGET_STATUS_05_CHECK_REMAND Or
           Status = G.TARGET_STATUS_06_CHECK_END_REMAND Then
            差戻中 = True
        End If

        Dim mgr = New TargetStatusManager(settingDb, progressDb, half)

        Dim ウエイト合計 = 0
        For Each 目標 In 目標一覧
            ウエイト合計 += 目標.ウエイト
        Next

        ' グレードを求める
        Await targetGradeLib.Init(settingDb.キャリアパスId, half)
        Dim 自己最終評価 = targetGradeLib.GetEvaluationGrade(評価対象者グレード一覧).名前
        Dim 一次評価者最終評価 = targetGradeLib.GetEvaluationGrade(一次評価者グレード一覧).名前
        Dim 二次評価者最終評価 = targetGradeLib.GetEvaluationGrade(二次評価者グレード一覧).名前

        ' グレード一覧をソート
        グレード一覧 = グレード一覧.OrderByDescending(Function(m) m.Value).ToList()

        ' 差し戻し用の情報の取得
        Dim postBackModel As RemandViewModel = Await notificationService.GetEmptyRemandAsync(assessmentEmployeeId, G.PROCEDURE_TYPE_TARGET_REMAND, half)

        'ListGradeAsync
        Dim careerPathId = Await careerPathSQL.GetCareerPathId(assessmentEmployeeId)
        Dim ListGrades = Await evaluationGradeService.ListGradeAsync(careerPathId)

        Dim v = New TargetSheetViewModel With {
            .half = half,
            .Status = Status,
            .CurrentStatus = CurrentStatus,
            .assessmentEmployeeId = settingDb.Id,
            .CareerPathId = careerPathDb.Id,
            .一次評価者コメント = mDb.一次評価者コメント,
            .二次評価者コメント = mDb.二次評価者コメント,
            .一次評価者SEQ = settingDb.一次評価者SEQ,
            .二次評価者SEQ = settingDb.二次評価者SEQ,
            .自己成長コメント = mDb.自己成長コメント,
            .自己課題コメント = mDb.自己課題コメント,
            .計画_1次差戻 = 計画_1次差戻,
            .計画_2次差戻 = 計画_2次差戻,
            .評価_1次差戻 = 評価_1次差戻,
            .評価_2次差戻 = 評価_2次差戻,
            .差戻中 = 差戻中,
            .評価公開 = 評価公開,
            .計画_1次差戻コメント = 計画_1次差戻コメント,
            .計画_2次差戻コメント = 計画_2次差戻コメント,
            .評価_1次差戻コメント = 評価_1次差戻コメント,
            .評価_2次差戻コメント = 評価_2次差戻コメント,
            .目標一覧 = 目標一覧,
            .自己最終評価 = 自己最終評価,
            .一次評価者最終評価 = 一次評価者最終評価,
            .二次評価者最終評価 = 二次評価者最終評価,
            .評価対象者SEQ = settingDb.評価対象者SEQ,
            .評価対象者名 = 評価対象者名,
            .ウエイト合計 = ウエイト合計,
            .グレード一覧 = グレード一覧,
            .キャリアパスタイトル = careerPathDb.キャリアパス名,
            .IsSelf = PolicyUtil.IsSameUser(settingDb.評価対象者SEQ),
            .IsOnlyFirstEvaluator = IsOnlyFirstEvaluator(settingDb.一次評価者SEQ, settingDb.二次評価者SEQ),
            .IsSecondEvaluator = IsSecondaryEvaluator(settingDb.二次評価者SEQ),
            .D = mgr.GetStatus(Status),
            .onlyDisplay = onlyDisplay,
            .PostBackValue = postBackModel,
            .目標上期 = ListGrades.目標上期,
            .目標下期 = ListGrades.目標下期,
            .flagTargetComment = flagTargetComment,
            .SavedCommentList = savedCommentsDb
        }

        Return v
    End Function

    Private Function IsOnlyFirstEvaluator(firstEvaluatorSEQ As Integer, secondEvaluatorSEQ As Integer) As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = firstEvaluatorSEQ And userSEQ <> secondEvaluatorSEQ Then
            Return True
        End If

        Return False
    End Function

    Private Function IsSecondaryEvaluator(secondEvaluatorSEQ As Integer) As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = secondEvaluatorSEQ Then
            Return True
        End If

        Return False
    End Function

    ' [get] 目標評価
    Public Async Function GetTarget(targetId As Integer) As Task(Of TargetViewModel)
        Dim v = Await targetSQL.GetTargetAsync(targetId)

        ' 権限チェック
        ' 評価対象者、1次評価者、2次評価者
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.年度評価個人設定Id)
        PolicyUtil.CanShowAssessment(settingDb)

        Return v
    End Function

    ' [get] 目標評価 空
    Public Async Function GetEmptyTarget(assessmentEmployeeId As Integer, half As Integer, Optional ignoreAuth As Boolean = False) As Task(Of TargetViewModel)
        ' 権限チェック
        ' 評価対象者、1次評価者、2次評価者
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)

        If Not ignoreAuth Then
            PolicyUtil.CanShowAssessment(settingDb)
        End If

        Dim mapId2Employee = Await employeeService.MapEmployeesWithDeletedAsync(settingDb.事業所SEQ)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)

        Dim グレード数 = careerPath.目標上期グレード数
        If half = G.HALF_SECOND Then
            グレード数 = careerPath.目標下期グレード数
        End If

        Dim 評価対象者名 = FormatUtil.UserName(settingDb.評価対象者SEQ, mapId2Employee)

        ' グレード一覧
        Dim グレード一覧 As List(Of SelectListItem)
        If half = G.HALF_FIRST Then
            グレード一覧 = Await gradeService.ListTargetFirstOptionsAsync(settingDb.キャリアパスId)
        Else
            グレード一覧 = Await gradeService.ListTargetSecondOptionsAsync(settingDb.キャリアパスId)
        End If

        ' 目標評価達成基準
        Dim 達成度一覧 = New List(Of TargetAchievementViewModel)
        For no As Integer = 1 To グレード数
            達成度一覧.Add(New TargetAchievementViewModel With {
                .no = no,
                .名前 = targetSQL.GetAchievemenName(no, グレード一覧),
                .達成基準 = ""
            })
        Next

        ' 達成度一覧を降順にする
        達成度一覧 = 達成度一覧.OrderByDescending(Function(m) m.No).ToList

        Dim target = New TargetViewModel With {
            .TargetId = 0,
            .half = half,
            .年度評価個人設定Id = assessmentEmployeeId,
            .目標No = 0,
            .一次評価者評価グレード = 1,
            .二次評価者評価グレード = 1,
            .評価対象者評価グレード = 1,
            .評価対象者コメント = "",
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .共通コメント = "",
            .役割 = "",
            .ウエイト = 0,
            .具体的目標 = "",
            .手段_手法 = "",
            .評価対象者SEQ = settingDb.評価対象者SEQ,
            .評価対象者名 = 評価対象者名,
            .達成度一覧 = 達成度一覧
        }

        Return target
    End Function

    ' [update/create] 目標評価
    Public Async Function UpdateOrCreateTargetAsync(v As TargetViewModel) As Task
        ' 権限チェック
        If v.TargetId = 0 Then
            ' 新規作成の場合
            Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.年度評価個人設定Id)
            PolicyUtil.CanShowAssessment(settingDb)
        Else
            ' 変更の場合
            Dim t = Await targetSQL.GetTargetAsync(v.TargetId)
            Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(t.年度評価個人設定Id)
            PolicyUtil.CanShowAssessment(settingDb)
        End If

        Await targetSQL.UpdateOrCreateTargetAsync(v)
    End Function

    ' [delete] 目標評価
    Public Async Function DeleteTargetAsync(targetId As Integer) As Task
        ' 権限チェック
        Dim t = Await targetSQL.GetTargetAsync(targetId)
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(t.年度評価個人設定Id)
        PolicyUtil.CanShowAssessment(settingDb)

        Await targetSQL.DeleteTargeAsync(targetId)
    End Function

    ' [copy] 目標評価
    Public Async Function CopyTargetAsync(assessmentEmployeeId As Integer, half As Integer) As Task
        ' 権限チェック
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanShowAssessment(settingDb)

        ' 過去の最も近い目標
        Dim recentTarget = Await targetSQL.GetRecentTargeManagerAsync(assessmentEmployeeId, half)

        If recentTarget IsNot Nothing Then
            Dim t = Await GetTargetManagementAsync(recentTarget.年度評価個人設定Id, recentTarget.期)
            For Each target In t.目標一覧
                ' 作成対象のIDを変更する
                target.TargetId = 0
                target.年度評価個人設定Id = assessmentEmployeeId
                target.Half = half
                Await targetSQL.UpdateOrCreateTargetAsync(target)
            Next
        End If
    End Function

    Public Function GetStatus(progressDb As 年度評価個人進捗, half As Integer) As Integer
        ' 進捗
        Dim 進捗 = progressDb.目標管理_上期進捗
        If half = G.HALF_SECOND Then
            進捗 = progressDb.目標管理_下期進捗
        End If

        ' 差戻
        Dim 計画_1次差戻 = progressDb.目標管理_上期計画_1次差戻
        Dim 計画_2次差戻 = progressDb.目標管理_上期計画_2次差戻
        Dim 評価_1次差戻 = progressDb.目標管理_上期評価_1次差戻
        Dim 評価_2次差戻 = progressDb.目標管理_上期評価_2次差戻
        If half = G.HALF_SECOND Then
            計画_1次差戻 = progressDb.目標管理_下期計画_1次差戻
            計画_2次差戻 = progressDb.目標管理_下期計画_2次差戻
            評価_1次差戻 = progressDb.目標管理_下期評価_1次差戻
            評価_2次差戻 = progressDb.目標管理_下期評価_2次差戻
        End If

        ' 評価公開
        Dim 評価公開 = progressDb.目標管理_上期評価公開
        If half = G.HALF_SECOND Then
            評価公開 = progressDb.目標管理_下期評価公開
        End If

        Dim status = GetStatus(進捗, 計画_1次差戻, 計画_2次差戻, 評価_1次差戻, 評価_2次差戻, 評価公開)

        Return status
    End Function

    Private Function GetStatus(
        progress As Integer,
        isPlanRemand1 As Boolean,
        isPlanRemand2 As Boolean,
        isCheckRemand1 As Boolean,
        isCheckRemand2 As Boolean,
        isOpen As Boolean
    ) As Integer

        Dim status = G.TARGET_STATUS_01_PLAN

        If isOpen Then
            status = G.TARGET_STATUS_10_ASSESSMENT_OPEN

        ElseIf progress = TargetStatus._00_Init Then
            status = G.TARGET_STATUS_00_INIT

        ElseIf progress = TargetStatus._01_Plan Then
            status = G.TARGET_STATUS_01_PLAN
            If isPlanRemand1 Then
                status = G.TARGET_STATUS_01_PLAN_REMAND
            End If

        ElseIf progress = TargetStatus._02_PlanEnd Then
            status = G.TARGET_STATUS_02_PLAN_END
            If isPlanRemand2 Then
                status = G.TARGET_STATUS_02_PLAN_END_REMAND
            End If

        ElseIf progress = TargetStatus._03_PlanApprovalEnd01 Then
            status = G.TARGET_STATUS_03_PLAN_APPROVAL_END01

        ElseIf progress = TargetStatus._04_PlanApprovalEnd02 Then
            status = G.TARGET_STATUS_04_PLAN_APPROVAL_END02

        ElseIf progress = TargetStatus._05_Check Then
            status = G.TARGET_STATUS_05_CHECK
            If isCheckRemand1 Then
                status = G.TARGET_STATUS_05_CHECK_REMAND
            End If

        ElseIf progress = TargetStatus._06_CheckEnd Then
            status = G.TARGET_STATUS_06_CHECK_END
            If isCheckRemand2 Then
                status = G.TARGET_STATUS_06_CHECK_END_REMAND
            End If

        ElseIf progress = TargetStatus._07_CheckApprovalEnd01 Then
            status = G.TARGET_STATUS_07_CHECK_APPROVAL_END01

        ElseIf progress = TargetStatus._08_CheckApprovalEnd02 Then
            status = G.TARGET_STATUS_08_CHECK_APPROVAL_END02

        ElseIf progress = TargetStatus._09_AssessmentEnd Then
            status = G.TARGET_STATUS_09_ASSESSMENT_END

        End If

        Return status
    End Function
End Class