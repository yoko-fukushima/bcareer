Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports Microsoft.AspNet.Identity

Public Class HistoryService

    Private ReadOnly logger As ILog = LogManager.GetLogger("HistoryService")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly historySQL As HistorySQL
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly targetService As TargetService
    Private ReadOnly competencyService As CompetencyService
    Private ReadOnly CoreValueService As CoreValueService
    Private ReadOnly userSQL As UserSQL

    Sub New(db)
        Me.db = db
        historySQL = New HistorySQL(db)
        employeeSQL = New EmployeeSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        targetService = New TargetService(db)
        competencyService = New CompetencyService(db)
        CoreValueService = New CoreValueService(db)
        userSQL = New UserSQL(db)
    End Sub

    Private Async Function GetYear(year As Integer?, userSEQ As Integer) As Task(Of Integer)
        If year Is Nothing Then
            Dim user = Await userSQL.GetUserDbAsync(userSEQ)
            Dim 評価キャリアパスId = user.評価キャリアパスId
            If 評価キャリアパスId Is Nothing Then
                year = Now.Year
            Else
                year = (Await careerPathSQL.GetCareerPathDbAsync(評価キャリアパスId)).年度
            End If
        End If

        Return year
    End Function
    Public Async Function GetPastHistoryAsync(corpSEQ As Integer, year As Integer?, userSEQ As Integer) As Task(Of PastEvaluationViewModel)
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()

        year = Await GetYear(year, userSEQ)

        Dim assessments = Await historySQL.GetAssessmentsAsync(corpSEQ, year, userSEQ)

        Dim mapId2Employee = Await employeeSQL.DictId2EmployeesWithDeletedAsync(corpSEQ)

        Dim mapUserId2Evaluation = New Dictionary(Of Integer, List(Of HistoryEvaluationViewModel))

        For Each a In assessments
            If Not mapId2Employee.ContainsKeyNullable(a.A.評価対象者SEQ) Then
                Continue For
            End If

            Dim user = mapId2Employee(a.A.評価対象者SEQ)

            Dim 目標管理_上期進捗名 = GetStatusName(targetService.GetStatus(a.P, G.HALF_FIRST))
            Dim 目標管理_下期進捗名 = GetStatusName(targetService.GetStatus(a.P, G.HALF_SECOND))
            Dim コンピテンシー進捗名 = GetStatusName(competencyService.GetStatus(a.P))
            Dim コアバリュー進捗名 = GetStatusName(CoreValueService.GetStatus(a.P))

            Dim 総合評価進捗名 = "評価中"
            If a.I IsNot Nothing Then
                If (Not a.C.目標達成を評価フラグ Or a.P.目標管理_下期進捗 >= TargetStatus._09_AssessmentEnd) And
                (Not a.C.コンピテンシー評価フラグ Or a.P.コンピテンシー進捗 >= CompetencyStatus._09_AssessmentEnd) And
                (Not a.C.コアバリュー評価フラグ Or a.P.コアバリュー進捗 >= CoreValueStatus._09_AssessmentEnd) And
                a.I.IsEdit Then
                    総合評価進捗名 = "査定完了"
                End If
            End If

            If Not mapUserId2Evaluation.ContainsKeyNullable(a.A.評価対象者SEQ) Then
                mapUserId2Evaluation(a.A.評価対象者SEQ) = New List(Of HistoryEvaluationViewModel)
            End If

            Dim name = FormatUtil.UserName(user)

            Dim isSecondEvaluator = False
            If loginUserSEQ = a.A.二次評価者SEQ Then
                isSecondEvaluator = True
            End If

            mapUserId2Evaluation(a.A.評価対象者SEQ).Add(New HistoryEvaluationViewModel With {
                .UserSEQ = a.A.評価対象者SEQ,
                .キャリアパス名 = a.C.キャリアパス名,
                .年度 = a.C.年度,
                .評価回数 = a.C.評価回数,
                .評価回数設定 = a.C.評価回数設定,
                .氏名 = name,
                .コンピテンシー評価フラグ = a.C.コンピテンシー評価フラグ,
                .コアバリュー評価フラグ = a.C.コアバリュー評価フラグ,
                .目標達成を評価フラグ = a.C.目標達成を評価フラグ,
                .目標管理評価回数 = a.C.目標管理評価回数,
                .目標管理_上期進捗名 = 目標管理_上期進捗名,
                .目標管理_下期進捗名 = 目標管理_下期進捗名,
                .コンピテンシー進捗名 = コンピテンシー進捗名,
                .コアバリュー進捗名 = コアバリュー進捗名,
                .総合評価進捗名 = 総合評価進捗名,
                .AssessmentEmployeeId = a.A.Id,
                .目標管理_下期進捗 = a.P.目標管理_下期進捗,
                .目標管理_上期進捗 = a.P.目標管理_上期進捗,
                .二次次評価者 = isSecondEvaluator
            })
        Next

        Dim list = New List(Of HistoryViewModel)
        For Each user In mapUserId2Evaluation
            list.Add(New HistoryViewModel With {
                .UserSEQ = user.Key,
                .氏名 = user.Value(0).氏名,
                .評価一覧 = user.Value.ToList
            })
        Next

        Dim 年度一覧 = Await careerPathSQL.ListCareerPathYearOptionsAsync(corpSEQ)

        Dim viewModel = New PastEvaluationViewModel With {
            .Year = year,
            .年度一覧 = 年度一覧,
            .List = list
        }

        Return viewModel
    End Function

    Private Function GetStatusName(status As Integer) As String
        Select Case status
            Case G.TARGET_STATUS_00_INIT
                Return "評価準備"
            Case G.TARGET_STATUS_01_PLAN
                Return "本人作成中"
            Case G.TARGET_STATUS_01_PLAN_REMAND
                Return "本人作成中(差戻)"
            Case G.TARGET_STATUS_02_PLAN_END
                Return "目標承認(上長)"
            Case G.TARGET_STATUS_02_PLAN_END_REMAND
                Return "目標承認(上長: 差戻)"
            Case G.TARGET_STATUS_03_PLAN_APPROVAL_END01
                Return "目標承認(二次)"
            Case G.TARGET_STATUS_04_PLAN_APPROVAL_END02
                Return "評価開始"
            Case G.TARGET_STATUS_05_CHECK
                Return "自己評価中"
            Case G.TARGET_STATUS_05_CHECK_REMAND
                Return "自己評価中(差戻)"
            Case G.TARGET_STATUS_06_CHECK_END
                Return "評価承認(上長)"
            Case G.TARGET_STATUS_06_CHECK_END_REMAND
                Return "評価承認(上長: 差戻)"
            Case G.TARGET_STATUS_07_CHECK_APPROVAL_END01
                Return "評価承認(二次)"
            Case G.TARGET_STATUS_08_CHECK_APPROVAL_END02
                Return "評価完了"
            Case G.TARGET_STATUS_09_ASSESSMENT_END
                Return "査定完了"
            Case G.TARGET_STATUS_10_ASSESSMENT_OPEN
                Return "評価公開"
            Case Else
                Return "-"
        End Select
    End Function
End Class
