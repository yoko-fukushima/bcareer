Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class AssessmentSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("AssessmentSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly corpSQL As CorpSQL

    Class ReviewAssessmentModel
        Public Property C As キャリアパス
        Public Property A As 年度評価個人設定
        Public Property P As 年度評価個人進捗
        Public Property I As 年度総合評価
    End Class

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        corpSQL = New CorpSQL(db)
    End Sub

    ' [get] 年度の評価を取得する
    Public Async Function GetPersonalProgressAsync(careerPathId As Integer, userSEQ As Integer) As Task(Of PersonalProgressViewModel)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(careerPathId, userSEQ)
        Dim p = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(a.Id)
        Dim d = Await careerPathSQL.GetAllCareerPathDeadlineDbAsync(careerPathId)

        Dim targetFirstDeadline = String.Empty
        Dim targetSecondDeadline = String.Empty
        Dim competencyEvaluateDeadline = String.Empty
        Dim targetFirstEvaluateDeadline = String.Empty
        Dim targetSecondEvaluateDeadline = String.Empty

        For Each detail In d
            If c.評価回数 <> detail.EvaluatingGoals Then Continue For

            If detail.Half = 1 Then
                targetFirstDeadline = String.Format("期限:{0}", If(detail.TargetDeadline.HasValue, detail.TargetDeadline.Value.ToString("yyyy/MM/dd"), String.Empty))
                targetFirstEvaluateDeadline = String.Format("期限:{0}", If(detail.TargetEvaluationDeadline.HasValue, detail.TargetEvaluationDeadline.Value.ToString("yyyy/MM/dd"), String.Empty))
                competencyEvaluateDeadline = String.Format("期限:{0}", If(detail.CmpCoreEvaluationDeadline.HasValue, detail.CmpCoreEvaluationDeadline.Value.ToString("yyyy/MM/dd"), String.Empty))
            ElseIf detail.Half = 2 Then
                targetSecondDeadline = String.Format("期限:{0}", If(detail.TargetDeadline.HasValue, detail.TargetDeadline.Value.ToString("yyyy/MM/dd"), String.Empty))
                targetSecondEvaluateDeadline = String.Format("期限:{0}", If(detail.TargetEvaluationDeadline.HasValue, detail.TargetEvaluationDeadline.Value.ToString("yyyy/MM/dd"), String.Empty))
            End If
        Next

        Dim ステージ名 = ""
        Dim stages = Await careerPathSQL.ListCareerPathStageOptionsAsync(careerPathId)
        Dim stage = stages.FirstOrDefault(Function(m) m.Value = a.期初ステージ)
        If stage IsNot Nothing Then
            ステージ名 = stage.Text
        End If

        '会社情報
        Dim corp = Await corpSQL.GetCorpDbAsync(c.事業所SEQ)

        Dim v = New PersonalProgressViewModel With {
            .AssessmentEmployeeId = a.Id,
            .CareerPathId = c.Id,
            .UserSEQ = userSEQ,
            .Year = c.年度,
            .キャリアパスタイトル = c.キャリアパス名,
            .コアバリュー進捗 = p.コアバリュー進捗,
            .コンピテンシー進捗 = p.コンピテンシー進捗,
            .目標管理_下期進捗 = p.目標管理_下期進捗,
            .目標管理_上期進捗 = p.目標管理_上期進捗,
            .目標管理_上期計画_1次差戻 = p.目標管理_上期計画_1次差戻,
            .目標管理_上期計画_2次差戻 = p.目標管理_上期計画_2次差戻,
            .目標管理_下期計画_1次差戻 = p.目標管理_下期計画_1次差戻,
            .目標管理_下期計画_2次差戻 = p.目標管理_下期計画_2次差戻,
            .目標管理_上期評価_1次差戻 = p.目標管理_上期評価_1次差戻,
            .目標管理_上期評価_2次差戻 = p.目標管理_上期評価_2次差戻,
            .目標管理_下期評価_1次差戻 = p.目標管理_下期評価_1次差戻,
            .目標管理_下期評価_2次差戻 = p.目標管理_下期評価_2次差戻,
            .コンピテンシー計画_1次差戻 = p.コンピテンシー計画_1次差戻,
            .コンピテンシー計画_2次差戻 = p.コンピテンシー計画_2次差戻,
            .コンピテンシー評価_1次差戻 = p.コンピテンシー評価_1次差戻,
            .コンピテンシー評価_2次差戻 = p.コンピテンシー評価_2次差戻,
            .コアバリュー_1次差戻 = p.コアバリュー評価_1次差戻,
            .コアバリュー_2次差戻 = p.コアバリュー評価_2次差戻,
            .ランク = a.期初ランク,
            .ステージ名 = ステージ名,
            .コアバリュー評価フラグ = c.コアバリュー評価フラグ,
            .コンピテンシー評価フラグ = c.コンピテンシー評価フラグ,
            .目標管理評価回数 = c.目標管理評価回数,
            .個人ランク表示フラグ = corp.個人ランク表示フラグ,
            .目標達成を評価フラグ = c.目標達成を評価フラグ,
            .TargetFirstDeadline = targetFirstDeadline,
            .TargetSecondDeadline = targetSecondDeadline,
            .CompetencyEvaluateDeadline = competencyEvaluateDeadline,
            .TargetFirstEvaluateDeadline = targetFirstEvaluateDeadline,
            .TargetSecondEvaluateDeadline = targetSecondEvaluateDeadline
        }

        Return v
    End Function

    ' [get] 年度の評価を取得する
    Public Async Function ListReviewAssessumentsAsync(corpSEQ As Integer, year As Integer, userSEQ As Integer) As Task(Of List(Of ReviewAssessmentModel))
        Dim query = From c In careerPathSQL.QueryListCareerPaths(corpSEQ, year)
                    Join a In db.年度評価個人設定 On a.キャリアパスId Equals c.Id
                    Join p In db.年度評価個人進捗 On p.年度評価個人設定Id Equals a.Id
                    Group Join
                        i In db.年度総合評価 On
                        c.年度 Equals i.年度 And
                        a.評価対象者SEQ Equals i.評価対象者SEQ Into
                        i = Group From iResult In i.DefaultIfEmpty()
                    Where c.年度 = year
                    Where a.一次評価者SEQ = userSEQ Or a.二次評価者SEQ = userSEQ
                    Select New ReviewAssessmentModel With {
                        .C = c,
                        .A = a,
                        .P = p,
                        .I = iResult
                    }
        Dim assessments = Await query.ToListAsync

        Return assessments
    End Function

    Public Async Function GetListProgressWithLatestYearAsync(corpSEQ As String, listEmployee As EmployeeViewModel, Optional year? As Integer = Nothing, Optional viewModels As PersonalProgressPageViewModel = Nothing) As Task(Of PersonalProgressPageViewModel)
        Dim listYear = Await careerPathSQL.ListCareerPathYearOptionsAsync(corpSEQ)
        Dim filterModel = New FilterColumnModel()
        Dim allProgress = New PersonalProgressPageViewModel With {
            .年度一覧 = listYear
        }
        If year Is Nothing OrElse year = 0 Then
            allProgress.Year = listYear.Max(Function(m) m.Value)
        Else
            allProgress.Year = year
        End If
        If Not listEmployee.社員一覧.Any() Then
            Return allProgress
        End If

        Dim listUserId = listEmployee.社員一覧.Select(Function(i) i.UserSEQ()).ToList()
        Dim query = From e In db.年度評価個人設定
                    Join c In db.キャリアパス On e.キャリアパスId Equals c.Id
                    Join p In db.年度評価個人進捗 On e.Id Equals p.年度評価個人設定Id
                    Where listUserId.Contains(e.評価対象者SEQ)
                    Select New With {
                        e.評価対象者SEQ,
                        e.二次評価者SEQ,
                        e.一次評価者SEQ,
                        e.キャリアパスId,
                        c.年度,
                        p.目標管理_上期進捗,
                        p.目標管理_下期進捗,
                        p.コンピテンシー進捗,
                        p.コアバリュー進捗,
                        p.目標管理_上期評価公開,
                        p.目標管理_下期評価公開,
                        p.コンピテンシー評価公開,
                        p.コアバリュー評価公開,
                        e.Id
                    }
        Dim listProgress = Await query.ToListAsync()
        Dim latestYear = year
        If year Is Nothing OrElse year = 0 Then
            latestYear = listProgress.Max(Function(x) x.年度)
        End If
        Dim currentUser = HttpContext.Current.User.Identity.GetUserId()
        Dim listProgressLatestYear = listProgress.Where(Function(x) x.年度 = latestYear).OrderByDescending(Function(x) x.キャリアパスId) _
        .Select(Function(x) New PersonalProgressViewModel With {
                    .AssessmentEmployeeId = x.Id,
                    .CareerPathId = x.キャリアパスId,
                    .Year = x.年度,
                    .目標管理_上期進捗 = x.目標管理_上期進捗,
                    .目標管理_下期進捗 = x.目標管理_下期進捗,
                    .コンピテンシー進捗 = x.コンピテンシー進捗,
                    .コアバリュー進捗 = x.コアバリュー進捗,
                    .目標管理_上期評価公開 = x.目標管理_上期評価公開,
                    .目標管理_下期評価公開 = x.目標管理_下期評価公開,
                    .コンピテンシー評価公開 = x.コンピテンシー評価公開,
                    .コアバリュー評価公開 = x.コアバリュー評価公開,
                    .UserSEQ = x.評価対象者SEQ,
                    .二次評価者SEQ = x.二次評価者SEQ,
                    .一次評価者SEQ = x.一次評価者SEQ
                    }).ToList()
        Dim isExits As Boolean
        If listProgressLatestYear.Count > 0 Then
            For Each item In listProgressLatestYear
                Dim userInList = listEmployee.社員一覧.Find(Function(u) u.UserSEQ = item.UserSEQ)
                If userInList IsNot Nothing Then
                    item.社員番号 = userInList.社員番号
                    item.役職 = userInList.役職
                    item.氏名 = userInList.氏名
                    item.所属部署 = userInList.所属部署
                    If item.一次評価者SEQ = currentUser Then
                        item.IsReviewer = True
                    ElseIf item.二次評価者SEQ = currentUser Then
                        item.IsReviewer = True
                    Else
                        item.IsReviewer = False
                    End If
                End If
            Next
            isExits = True
        End If

        If viewModels.FilterModel IsNot Nothing AndAlso viewModels.FilterModel.進捗 IsNot Nothing Then
            filterModel = viewModels.FilterModel
            For Each item In listProgressLatestYear
                If item.目標管理_上期進捗 <> viewModels.FilterModel.進捗 Then
                    item.目標管理_上期進捗 = -1
                End If
                If item.目標管理_下期進捗 <> viewModels.FilterModel.進捗 Then
                    item.目標管理_下期進捗 = -1
                End If
                If item.コンピテンシー進捗 <> viewModels.FilterModel.進捗 Then
                    item.コンピテンシー進捗 = -1
                End If
                If item.コアバリュー進捗 <> viewModels.FilterModel.進捗 Then
                    item.コアバリュー進捗 = -1
                End If
            Next
        End If

        If viewModels.FilterModel IsNot Nothing AndAlso viewModels.FilterModel.シート IsNot Nothing Then
            filterModel = viewModels.FilterModel
            Select Case viewModels.FilterModel.シート
                Case "MBOシート_上期"
                    For Each item In listProgressLatestYear
                        item.コンピテンシー進捗 = -1
                        item.目標管理_下期進捗 = -1
                        item.コアバリュー進捗 = -1
                    Next
                Case "MBOシート_下期"
                    For Each item In listProgressLatestYear
                        item.目標管理_上期進捗 = -1
                        item.コンピテンシー進捗 = -1
                        item.コアバリュー進捗 = -1
                    Next
                Case "コンピテンシーシート"
                    For Each item In listProgressLatestYear
                        item.目標管理_上期進捗 = -1
                        item.目標管理_下期進捗 = -1
                        item.コアバリュー進捗 = -1
                    Next
                Case "コアバリューシート"
                    For Each item In listProgressLatestYear
                        item.目標管理_上期進捗 = -1
                        item.目標管理_下期進捗 = -1
                        item.コンピテンシー進捗 = -1
                    Next
            End Select
        End If

        allProgress.Year = latestYear
        allProgress.ListProgress = listProgressLatestYear
        allProgress.Exists = isExits
        allProgress.FilterModel = filterModel

        Return allProgress
    End Function

End Class

