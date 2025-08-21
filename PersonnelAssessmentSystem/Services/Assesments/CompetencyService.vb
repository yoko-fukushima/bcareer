Imports System.Threading.Tasks
Imports log4net
Imports Microsoft.AspNet.Identity
Imports Microsoft.VisualBasic.ApplicationServices
Imports PersonnelAssessmentSystem.Exception

Public Class CompetencyService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CompetencyService")
    Private ReadOnly competencySQL As CompetencySQL
    Private ReadOnly corpCompetencySQL As CorpCompetencySQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly gradeService As GradeService
    Private ReadOnly competencyGradeLib As CompetencyGradeLib
    Private ReadOnly evaluationGradeService As EvaluationGradeService

    Sub New(db)
        competencySQL = New CompetencySQL(db)
        corpCompetencySQL = New CorpCompetencySQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        employeeService = New EmployeeService(db)
        gradeService = New GradeService(db)
        competencyGradeLib = New CompetencyGradeLib(db)
        evaluationGradeService = New EvaluationGradeService(db)
    End Sub

    ' [get] コンピテンシー管理
    Public Async Function GetCompetencyManagementAsync(
        userSEQ As Integer,
        assessmentEmployeeId As Integer,
        Optional Status As Integer? = Nothing,
        Optional onlyDisplay As Boolean = False
    ) As Task(Of CompetencySheetViewModel)
        ' 権限チェック
        ' 評価対象者、1次評価者、2次評価者
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        PolicyUtil.CanShowAssessment(settingDb)

        Dim progressDb = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(settingDb.Id)
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)
        Dim mDb = Await competencySQL.GetCompetencyManagementDbAsync(settingDb.Id)
        Dim competenciesDb = Await competencySQL.ListCompetencyDbAsync(settingDb.Id)
        Dim corpCompetenciesDb = Await competencySQL.ListCompetencyDbAsync(settingDb.Id)
        Dim mapId2Employee = Await employeeService.MapEmployeesWithDeletedAsync(settingDb.事業所SEQ)
        Dim ids = New List(Of Integer)
        For Each corpCompetencyDb In corpCompetenciesDb
            If corpCompetencyDb.コンピテンシー会社Id IsNot Nothing Then
                ids.Add(corpCompetencyDb.コンピテンシー会社Id)
            End If
        Next

        ' 評価対象者名
        Dim 評価対象者名 = ""
        If mapId2Employee.ContainsKey(settingDb.評価対象者SEQ) Then
            Dim user = mapId2Employee(settingDb.評価対象者SEQ)
            評価対象者名 = FormatUtil.UserName(user)
        End If

        ' 進捗
        Dim 進捗 = progressDb.コンピテンシー進捗

        ' 差戻
        Dim 計画_1次差戻 = progressDb.コンピテンシー計画_1次差戻
        Dim 計画_2次差戻 = progressDb.コンピテンシー計画_2次差戻
        Dim 評価_1次差戻 = progressDb.コンピテンシー評価_1次差戻
        Dim 評価_2次差戻 = progressDb.コンピテンシー評価_2次差戻
        Dim 計画_1次差戻コメント = progressDb.コンピテンシー計画_1次差戻コメント
        Dim 計画_2次差戻コメント = progressDb.コンピテンシー計画_2次差戻コメント
        Dim 評価_1次差戻コメント = progressDb.コンピテンシー評価_1次差戻コメント
        Dim 評価_2次差戻コメント = progressDb.コンピテンシー評価_2次差戻コメント

        ' idとコンピテンシー会社の辞書を作成
        Dim mapId2CorpCompetency = New Dictionary(Of Integer, コンピテンシー会社)
        Dim corpCompetencies = Await corpCompetencySQL.ListCompetenciesAsync(ids)
        For Each corpCompetency In corpCompetencies
            mapId2CorpCompetency(corpCompetency.Id) = corpCompetency
        Next

        ' コンピテンシー一覧
        Dim コンピテンシー一覧 = New List(Of CompetencyViewModel)
        Dim 評価対象者グレード一覧 = New List(Of CompetencyGradeModel)
        Dim 一次評価者グレード一覧 = New List(Of CompetencyGradeModel)
        Dim 二次評価者グレード一覧 = New List(Of CompetencyGradeModel)
        For Each competencyDb In competenciesDb

            If Not mapId2CorpCompetency.ContainsKeyNullable(competencyDb.コンピテンシー会社Id) Then
                Continue For
            End If

            Dim c = mapId2CorpCompetency(competencyDb.コンピテンシー会社Id)

            Dim 達成目標一覧 = GetAchievements(competencyDb, c)

            Dim 評価対象者グレードNo一覧 = New List(Of Integer)
            Dim 一次評価者グレードNo一覧 = New List(Of Integer)
            Dim 二次評価者グレードNo一覧 = New List(Of Integer)
            For Each a In 達成目標一覧
                評価対象者グレードNo一覧.Add(a.評価対象者評価グレード)
                一次評価者グレードNo一覧.Add(a.一次評価者評価グレード)
                二次評価者グレードNo一覧.Add(a.二次評価者評価グレード)
            Next
            評価対象者グレード一覧.Add(New CompetencyGradeModel With {
                .Nos = 評価対象者グレードNo一覧
            })
            一次評価者グレード一覧.Add(New CompetencyGradeModel With {
                .Nos = 一次評価者グレードNo一覧
            })
            二次評価者グレード一覧.Add(New CompetencyGradeModel With {
                .Nos = 二次評価者グレードNo一覧
            })

            コンピテンシー一覧.Add(New CompetencyViewModel With {
                .AssessmentEmployeeId = settingDb.Id,
                .No = competencyDb.No,
                .一次評価者コメント = competencyDb.一次評価者コメント,
                .二次評価者コメント = competencyDb.二次評価者コメント,
                .評価対象者SEQ = settingDb.評価対象者SEQ,
                .評価対象者コメント = competencyDb.評価対象者コメント,
                .評価対象者名 = 評価対象者名,
                .目標 = competencyDb.目標,
                .目標コメント = competencyDb.目標コメント,
                .コンピテンシーコード = c.コンピテンシーコード,
                .コンピテンシー会社Id = c.Id,
                .コンピテンシー定義 = c.コンピテンシー定義,
                .コンピテンシー項目名 = c.コンピテンシー項目名,
                .達成目標一覧 = 達成目標一覧
            })
        Next

        ' グレード一覧
        Dim グレード一覧 = Await gradeService.ListCompetencyOptionsAsync(settingDb.キャリアパスId)
        グレード一覧 = グレード一覧.OrderByDescending(Function(m) m.Value).ToList()

        ' 評価公開
        Dim 評価公開 = progressDb.コンピテンシー評価公開

        ' ステータス
        If Status Is Nothing Then
            Status = GetStatus(進捗, 計画_1次差戻, 計画_2次差戻, 評価_1次差戻, 評価_2次差戻, 評価公開)
        End If
        Dim CurrentStatus = GetStatus(進捗, 計画_1次差戻, 計画_2次差戻, 評価_1次差戻, 評価_2次差戻, 評価公開)

        Dim 差戻中 = False
        If Status = G.COMPETENCY_STATUS_01_PLAN_REMAND Or
           Status = G.COMPETENCY_STATUS_02_PLAN_END_REMAND Or
           Status = G.COMPETENCY_STATUS_05_CHECK_REMAND Or
           Status = G.COMPETENCY_STATUS_06_CHECK_END_REMAND Then
            差戻中 = True
        End If

        Dim mgr = New CompetencyStatusManager(settingDb, progressDb)

        ' グレードを求める
        Await competencyGradeLib.Init(settingDb.キャリアパスId)
        Dim 自己最終評価 = competencyGradeLib.GetGradeName(評価対象者グレード一覧)
        Dim 一次評価者最終評価 = competencyGradeLib.GetGradeName(一次評価者グレード一覧)
        Dim 二次評価者最終評価 = competencyGradeLib.GetGradeName(二次評価者グレード一覧)

        For i As Integer = 0 To コンピテンシー一覧.Count - 1
            コンピテンシー一覧(i).自己評価 = 自己最終評価.SubNames(i)
            コンピテンシー一覧(i).二次評価者評価 = 二次評価者最終評価.SubNames(i)
        Next

        'ListGrade
        Dim careerPathId = Await careerPathSQL.GetCareerPathId(assessmentEmployeeId)
        Dim ListGrades = Await evaluationGradeService.ListGradeAsync(careerPathId)

        Dim v = New CompetencySheetViewModel With {
            .Status = Status,
            .CurrentStatus = CurrentStatus,
            .一次評価者コメント = mDb.一次評価者コメント,
            .二次評価者コメント = mDb.二次評価者コメント,
            .自己成長コメント = mDb.自己成長コメント,
            .自己課題コメント = mDb.自己課題コメント,
            .計画_1次差戻 = 計画_1次差戻,
            .計画_2次差戻 = 計画_2次差戻,
            .評価_1次差戻 = 評価_1次差戻,
            .評価_2次差戻 = 評価_2次差戻,
            .計画_1次差戻コメント = 計画_1次差戻コメント,
            .計画_2次差戻コメント = 計画_2次差戻コメント,
            .評価_1次差戻コメント = 評価_1次差戻コメント,
            .評価_2次差戻コメント = 評価_2次差戻コメント,
            .差戻中 = 差戻中,
            .評価公開 = progressDb.コンピテンシー評価公開,
            .コンピテンシー一覧 = コンピテンシー一覧,
            .自己最終評価 = 自己最終評価.Name,
            .一次評価者最終評価 = 一次評価者最終評価.Name,
            .二次評価者最終評価 = 二次評価者最終評価.Name,
            .評価対象者SEQ = settingDb.評価対象者SEQ,
            .評価対象者名 = 評価対象者名,
            .グレード一覧 = グレード一覧,
            .AssessmentEmployeeId = settingDb.Id,
            .CareerPathId = careerPathDb.Id,
            .一次評価者SEQ = settingDb.一次評価者SEQ,
            .二次評価者SEQ = settingDb.二次評価者SEQ,
            .キャリアパスタイトル = careerPathDb.キャリアパス名,
            .OnlyDisplay = onlyDisplay,
            .IsSelf = PolicyUtil.IsSameUser(settingDb.評価対象者SEQ),
            .IsOnlyFirstEvaluator = IsOnlyFirstEvaluator(settingDb.一次評価者SEQ, settingDb.二次評価者SEQ),
            .IsSecondEvaluator = IsSecondaryEvaluator(settingDb.二次評価者SEQ),
            .D = mgr.GetStatus(Status),
            .コンピテンシー = ListGrades.コンピテンシー
        }

        Return v
    End Function

    Private Function GetAchievements(eDb As コンピテンシー目標評価, cDb As コンピテンシー会社) As List(Of CompetencyAchievementViewModel)

        Dim list = New List(Of CompetencyAchievementViewModel)

        Dim n = New List(Of Integer)
        Dim a = New List(Of String)
        Dim e = New List(Of String)
        Dim f = New List(Of String)
        Dim s = New List(Of String)

        If Not String.IsNullOrWhiteSpace(cDb.理想的な行動1) Then
            n.Add(1)
            a.Add(cDb.理想的な行動1)
            e.Add(eDb.評価対象者評価グレード01)
            f.Add(eDb.一次評価者評価グレード01)
            s.Add(eDb.二次評価者評価グレード01)
        End If

        If Not String.IsNullOrWhiteSpace(cDb.理想的な行動2) Then
            n.Add(2)
            a.Add(cDb.理想的な行動2)
            e.Add(eDb.評価対象者評価グレード02)
            f.Add(eDb.一次評価者評価グレード02)
            s.Add(eDb.二次評価者評価グレード02)
        End If

        If Not String.IsNullOrWhiteSpace(cDb.理想的な行動3) Then
            n.Add(3)
            a.Add(cDb.理想的な行動3)
            e.Add(eDb.評価対象者評価グレード03)
            f.Add(eDb.一次評価者評価グレード03)
            s.Add(eDb.二次評価者評価グレード03)
        End If

        If Not String.IsNullOrWhiteSpace(cDb.理想的な行動4) Then
            n.Add(4)
            a.Add(cDb.理想的な行動4)
            e.Add(eDb.評価対象者評価グレード04)
            f.Add(eDb.一次評価者評価グレード04)
            s.Add(eDb.二次評価者評価グレード04)
        End If

        If Not String.IsNullOrWhiteSpace(cDb.理想的な行動5) Then
            n.Add(5)
            a.Add(cDb.理想的な行動5)
            e.Add(eDb.評価対象者評価グレード05)
            f.Add(eDb.一次評価者評価グレード05)
            s.Add(eDb.二次評価者評価グレード05)
        End If

        For i = 0 To a.Count - 1
            list.Add(New CompetencyAchievementViewModel With {
                .No = i + 1,
                .Index = n(i),
                .理想的な行動 = a(i),
                .評価対象者評価グレード = e(i),
                .一次評価者評価グレード = f(i),
                .二次評価者評価グレード = s(i)
            })
        Next

        Return list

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

    Public Function GetStatus(progressDb As 年度評価個人進捗) As Integer
        ' 進捗
        Dim 進捗 = progressDb.コンピテンシー進捗

        ' 差戻
        Dim 計画_1次差戻 = progressDb.コンピテンシー計画_1次差戻
        Dim 計画_2次差戻 = progressDb.コンピテンシー計画_2次差戻
        Dim 評価_1次差戻 = progressDb.コンピテンシー評価_1次差戻
        Dim 評価_2次差戻 = progressDb.コンピテンシー評価_2次差戻

        ' 評価公開
        Dim 評価公開 = progressDb.コンピテンシー評価公開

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

        Dim status = G.COMPETENCY_STATUS_01_PLAN

        If isOpen Then
            status = G.COMPETENCY_STATUS_10_ASSESSMENT_OPEN

        ElseIf progress = CompetencyStatus._00_Init Then
            status = G.COMPETENCY_STATUS_00_INIT

        ElseIf progress = CompetencyStatus._01_Plan Then
            status = G.COMPETENCY_STATUS_01_PLAN
            If isPlanRemand1 Then
                status = G.COMPETENCY_STATUS_01_PLAN_REMAND
            End If

        ElseIf progress = CompetencyStatus._02_PlanEnd Then
            status = G.COMPETENCY_STATUS_02_PLAN_END
            If isPlanRemand2 Then
                status = G.COMPETENCY_STATUS_02_PLAN_END_REMAND
            End If

        ElseIf progress = CompetencyStatus._03_PlanApprovalEnd01 Then
            status = G.COMPETENCY_STATUS_03_PLAN_APPROVAL_END01

        ElseIf progress = CompetencyStatus._04_PlanApprovalEnd02 Then
            status = G.COMPETENCY_STATUS_04_PLAN_APPROVAL_END02

        ElseIf progress = CompetencyStatus._05_Check Then
            status = G.COMPETENCY_STATUS_05_CHECK
            If isCheckRemand1 Then
                status = G.COMPETENCY_STATUS_05_CHECK_REMAND
            End If

        ElseIf progress = CompetencyStatus._06_CheckEnd Then
            status = G.COMPETENCY_STATUS_06_CHECK_END
            If isCheckRemand2 Then
                status = G.COMPETENCY_STATUS_06_CHECK_END_REMAND
            End If

        ElseIf progress = CompetencyStatus._07_CheckApprovalEnd01 Then
            status = G.COMPETENCY_STATUS_07_CHECK_APPROVAL_END01

        ElseIf progress = CompetencyStatus._08_CheckApprovalEnd02 Then
            status = G.COMPETENCY_STATUS_08_CHECK_APPROVAL_END02

        ElseIf progress = CompetencyStatus._09_AssessmentEnd Then
            status = G.COMPETENCY_STATUS_09_ASSESSMENT_END

        End If

        Return status
    End Function
End Class