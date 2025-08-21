Imports PersonnelAssessmentSystem.DictionaryExtensions
Imports System.Threading.Tasks
Imports System.Web.HttpSessionStateBase
Imports System.Web.HttpRequestBase
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception

Public Enum CompetencyStatus
    _00_Init = 0
    _01_Plan = 1
    _02_PlanEnd = 2
    _03_PlanApprovalEnd01 = 3
    _04_PlanApprovalEnd02 = 4
    _05_Check = 5
    _06_CheckEnd = 6
    _07_CheckApprovalEnd01 = 7
    _08_CheckApprovalEnd02 = 8
    _09_AssessmentEnd = 9
End Enum

Public Class CompetencyGradeLib
    Private ReadOnly db As ApplicationDbContext
    Private grades As List(Of GradeViewModel)
    Private evaluationGrades As List(Of EvaluationScoreGradeViewModel)
    Private evaluationTotalGrades As List(Of EvaluationScoreGradeViewModel)
    Private mapId2Grade As Dictionary(Of Integer, GradeViewModel)

    Sub New(db As ApplicationDbContext)
        Me.db = db
    End Sub

    Public Async Function Init(careerPathId As Integer) As Task
        Dim careerPathSQL = New CareerPathSQL(db)
        Dim competencySQL = New CompetencySQL(db)
        Dim gradeSQL = New GradeSQL(db)
        Dim evaluationGradeSQL = New EvaluationGradeSQL(db)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        grades = New List(Of GradeViewModel)
        evaluationGrades = New List(Of EvaluationScoreGradeViewModel)
        mapId2Grade = New Dictionary(Of Integer, GradeViewModel)

        grades = (Await gradeSQL.ListCompetencyAsync(careerPathId, careerPath.コンピテンシーグレード数)).Grades
        evaluationGrades = (Await evaluationGradeSQL.ListCompetencyAsync(careerPathId, careerPath.コンピテンシー評価グレード数)).Grades
        evaluationTotalGrades = (Await evaluationGradeSQL.ListCompetencyTotalAsync(careerPathId, careerPath.コンピテンシートータル評価グレード数)).Grades

        For Each grade In grades
            mapId2Grade(grade.No) = grade
        Next
    End Function

    Private Function CalculateSubGrades(grades As List(Of CompetencyGradeScoreModel)) As List(Of EvaluationScoreGradeViewModel)
        Dim list = New List(Of EvaluationScoreGradeViewModel)
        For Each grade In grades
            Dim subScore As Decimal = 0
            For Each score In grade.Scores
                subScore += score
            Next
            Dim aveScore = 1
            If grade.Scores.Count > 0 Then
                aveScore = subScore / grade.Scores.Count
            End If
            'Dim aveScore = subScore / grade.Scores.Count
            aveScore = CalcUtil.RoundScore(aveScore)
            list.Add(SubScore2EvaluationGrade(aveScore))
        Next

        Return list
    End Function

    Private Function CalculateScore(grades As List(Of CompetencyGradeScoreModel)) As Decimal
        Dim sum As Decimal = 0
        Dim count As Integer = 0
        For Each grade In grades
            Dim scores = grade.Scores
            For Each score In scores
                sum += score
                count += 1
            Next
        Next

        Dim ave As Decimal = If(count = 0, 0, sum / count)
        ave = CalcUtil.RoundScore(ave)

        Return ave
    End Function

    Public Function Score2EvaluationGrade(score As Decimal) As EvaluationScoreGradeViewModel
        Dim saveI As Integer = 0
        For i = 1 To evaluationTotalGrades.Count - 1
            If score >= evaluationTotalGrades(i).下限点数 Then
                saveI = i
            Else
                Exit For
            End If
        Next

        Return evaluationTotalGrades(saveI)
    End Function

    Private Function SubScore2EvaluationGrade(score As Decimal) As EvaluationScoreGradeViewModel
        Dim saveI As Integer = 0
        For i = 1 To evaluationGrades.Count - 1
            If score >= evaluationGrades(i).下限点数 Then
                saveI = i
            Else
                Exit For
            End If
        Next

        Return evaluationGrades(saveI)
    End Function

    Private Function GetGrades(grades As List(Of CompetencyGradeModel)) As List(Of CompetencyGradeScoreModel)
        Dim list = New List(Of CompetencyGradeScoreModel)
        For Each grade In grades
            Dim scores = New List(Of Decimal)
            For Each no In grade.Nos
                If mapId2Grade.ContainsKeyNullable(no) Then
                    scores.Add(mapId2Grade(no).点数)
                End If
            Next

            list.Add(New CompetencyGradeScoreModel With {
                .Scores = scores.ToList
            })
        Next

        Return list
    End Function

    Public Function GetGradeScore(grades As List(Of CompetencyGradeModel)) As Decimal
        Dim list = GetGrades(grades)
        Dim subGrades = CalculateSubGrades(list)
        Dim score As Decimal = CalculateScore(list)

        Return score
    End Function

    Public Function GetEvaluationGrade(grades As List(Of CompetencyGradeModel)) As EvaluationScoreGradeViewModel
        Dim list = GetGrades(grades)
        Dim subGrades = CalculateSubGrades(list)
        Dim score As Decimal = CalculateScore(list)
        Dim grade = Score2EvaluationGrade(score)

        Return grade
    End Function

    Public Function GetGradeName(grades As List(Of CompetencyGradeModel)) As CompetencyGradeResponseModel
        Dim list = GetGrades(grades)
        Dim subGrades = CalculateSubGrades(list)
        Dim score As Decimal = CalculateScore(list)
        Dim gradeName = Score2EvaluationGrade(score).名前

        Dim subGradeNames = subGrades.Select(Function(m) m.名前).ToList

        Dim v = New CompetencyGradeResponseModel With {
            .Name = gradeName,
            .SubNames = subGradeNames
        }

        Return v
    End Function
End Class

Public Class CompetencyLib
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly competencyService As CompetencyService
    Private ReadOnly competencyUpdateSQL As CompetencyUpdateSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private progress As 年度評価個人進捗
    Private competencyDb As CompetencySheetViewModel

    Sub New(db As ApplicationDbContext)
        Me.db = db
        competencyService = New CompetencyService(db)
        competencyUpdateSQL = New CompetencyUpdateSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
    End Sub

    Public Async Function Init(assessmentEmployeeId As Integer) As Task
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        competencyDb = Await competencyService.GetCompetencyManagementAsync(userSEQ, assessmentEmployeeId)
    End Function

    Private Function GetStatus() As Integer
        Return progress.コンピテンシー進捗
    End Function

    Private Function ValidateSelf() As Boolean
        If Not IsSelf() Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If
        Return True
    End Function

    Private Function ValidateFirstOrSecondEvaluator() As Boolean
        If Not (IsFirstEvaluator() Or IsSecondEvaluator()) Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If
        Return True
    End Function

    Private Function ValidateSelfOrFirstOrSecondEvaluator() As Boolean
        If Not (IsSelf() Or IsFirstEvaluator() Or IsSecondEvaluator()) Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If
        Return True
    End Function

    Private Function ValidateFirstEvaluator() As Boolean
        If Not IsFirstEvaluator() Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If
        Return True
    End Function

    Private Function ValidateSecondEvaluator() As Boolean
        If Not IsSecondEvaluator() Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If
        Return True
    End Function

    Private Function IsSelf() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = competencyDb.評価対象者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsFirstEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = competencyDb.一次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsSecondEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = competencyDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsOnlyFirstEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = competencyDb.一次評価者SEQ And userSEQ <> competencyDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsSameEvaluator() As Boolean
        If competencyDb.一次評価者SEQ = competencyDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsFirstAndSecondEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = competencyDb.一次評価者SEQ And userSEQ = competencyDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function ValidateStatus(status As List(Of CompetencyStatus)) As Boolean
        Dim exists = False
        exists = status.Exists(Function(m) m = progress.コンピテンシー進捗)

        If Not exists Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Return True
    End Function

    Private Function ValidateSelfGrades(viewModel As CompetencySheetViewModel) As Boolean
        Dim competencies = viewModel.コンピテンシー一覧

        For Each c In competencies
            For Each a In c.達成目標一覧
                If a.評価対象者評価グレード = 0 Then
                    Throw New ErrorPageException("全ての達成度の評価が選択されていません。")
                End If
            Next
        Next

        Return True
    End Function

    Private Function ValidateSecondGrades(viewModel As CompetencySheetViewModel) As Boolean
        Dim competencies = viewModel.コンピテンシー一覧

        For Each c In competencies
            For Each a In c.達成目標一覧
                If a.二次評価者評価グレード = 0 Then
                    Throw New ErrorPageException("全ての達成度の評価が選択されていません。")
                End If
            Next
        Next

        Return True
    End Function

    Public Async Function SaveFirstRemandPlanAsync(comment As String) As Task
        progress.コンピテンシー計画_1次差戻コメント = comment
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SaveSecondRemandPlanAsync(comment As String) As Task
        progress.コンピテンシー計画_2次差戻コメント = comment
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SaveFirstRemandEvaluationAsync(comment As String) As Task
        progress.コンピテンシー評価_1次差戻コメント = comment
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SaveSecondRemandEvaluationAsync(comment As String) As Task
        progress.コンピテンシー評価_2次差戻コメント = comment
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SaveRemandPlanOrIgnoreAsync(v As CompetencySheetViewModel) As Task
        If IsOnlyFirstEvaluator() And GetStatus() = CompetencyStatus._01_Plan Then
            Await SaveFirstRemandPlanAsync(v.計画_1次差戻コメント)

        ElseIf IsFirstAndSecondEvaluator() And GetStatus() = CompetencyStatus._01_Plan Then
            Await SaveFirstRemandPlanAsync(v.計画_1次差戻コメント)

        ElseIf IsSecondEvaluator() And GetStatus() = CompetencyStatus._02_PlanEnd Then
            Await SaveSecondRemandPlanAsync(v.計画_2次差戻コメント)

        End If
    End Function

    Public Async Function SaveRemandEvaluationOrIgnoreAsync(v As CompetencySheetViewModel) As Task
        If IsOnlyFirstEvaluator() And GetStatus() = CompetencyStatus._05_Check Then
            Await SaveFirstRemandEvaluationAsync(v.評価_1次差戻コメント)

        ElseIf IsFirstAndSecondEvaluator() And GetStatus() = CompetencyStatus._05_Check Then
            Await SaveFirstRemandEvaluationAsync(v.評価_1次差戻コメント)

        ElseIf IsSecondEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd Then
            Await SaveSecondRemandEvaluationAsync(v.評価_2次差戻コメント)

        End If
    End Function

    ' 評価対象者: 02_PLAN_END
    Public Async Function ResetPlanAsync() As Task
        ' 権限チェック
        ValidateSelf()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {
            CompetencyStatus._02_PlanEnd,
            CompetencyStatus._03_PlanApprovalEnd01,
            CompetencyStatus._04_PlanApprovalEnd02,
            CompetencyStatus._05_Check,
            CompetencyStatus._06_CheckEnd,
            CompetencyStatus._07_CheckApprovalEnd01
        }
        ValidateStatus(status)

        progress.コンピテンシー進捗 = CompetencyStatus._01_Plan
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 00_Init
    Public Async Function StartPlanAsync() As Task
        ' 権限チェック
        ValidateSelf()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {CompetencyStatus._00_Init}
        ValidateStatus(status)

        progress.コンピテンシー進捗 = CompetencyStatus._01_Plan
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 01_PLAN,
    ' 1次評価者: 01_PLAN, 02_PLAN_END, 06_CHECK_END
    ' 2次評価者: 01_PLAN, 02_PLAN_END, 06_CHECK_END, 07_CHECK_APPROVAL_END, 08_CheckApprovalEnd02
    Public Async Function SavePlanAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        ValidateSelfOrFirstOrSecondEvaluator()

        Dim check = False
        check = check Or (IsSelf() And GetStatus() = CompetencyStatus._01_Plan)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._01_Plan)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._02_PlanEnd)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._01_Plan)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._02_PlanEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Await competencyUpdateSQL.SelfPlan(v)
    End Function

    ' 評価対象者: 01_PLAN
    Public Async Function SubmitPlanAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        ValidateSelf()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {CompetencyStatus._01_Plan}
        ValidateStatus(status)

        Await SavePlanAsync(v)

        progress.コンピテンシー計画_1次差戻 = False
        progress.コンピテンシー進捗 = CompetencyStatus._02_PlanEnd
        If IsSameEvaluator() Then
            progress.コンピテンシー進捗 = CompetencyStatus._03_PlanApprovalEnd01
            progress.コンピテンシー計画_2次差戻 = False
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 02_PLAN_END, 03_PLAN_PPROVAL_END01
    Public Async Function ApprovePlanAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {
            CompetencyStatus._02_PlanEnd,
            CompetencyStatus._03_PlanApprovalEnd01
        }
        ValidateStatus(status)

        ' コメント保存
        Await competencyUpdateSQL.CommonComment(v)

        ' 1次評価の場合
        ' 1次評価者 & 2次評価者ではない
        If IsOnlyFirstEvaluator() Then
            ' 期が1の場合
            progress.コンピテンシー計画_1次差戻 = False
            progress.コンピテンシー進捗 = CompetencyStatus._03_PlanApprovalEnd01
        End If

        ' 2次評価の場合
        ' 1次評価者ではない & 2次評価者
        ' 1次評価者 & 2次評価者
        If IsSecondEvaluator() Then
            progress.コンピテンシー計画_2次差戻 = False
            progress.コンピテンシー進捗 = CompetencyStatus._04_PlanApprovalEnd02
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者: 01_PLAN, 02_PLAN_END, 03_PLAN_PPROVAL_END01, 05_CHECK, 06_CHECK_END
    ' 2次評価者: 01_PLAN, 02_PLAN_END, 03_PLAN_PPROVAL_END01, 05_CHECK, 06_CHECK_END, 07_CHECK_APPROVAL_END, 08_CheckApprovalEnd02
    Public Async Function SavePlanByEvaluatorAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        Dim check = False
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._01_Plan)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._02_PlanEnd)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._03_PlanApprovalEnd01)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._05_Check)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._01_Plan)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._02_PlanEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._03_PlanApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._05_Check)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Await competencyUpdateSQL.CommonComment(v)
    End Function

    ' 1次評価者, 2次評価者: 02_PLAN_END, 03_PLAN_PPROVAL_END01
    Public Async Function RemandPlanAsync(comment As String) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {
            CompetencyStatus._02_PlanEnd,
            CompetencyStatus._03_PlanApprovalEnd01
        }
        ValidateStatus(status)

        If IsOnlyFirstEvaluator() Then
            ' 1次評価者 & 2次評価者ではない場合
            Await SaveFirstRemandPlanAsync(comment)
            progress.コンピテンシー計画_1次差戻 = True
            progress.コンピテンシー進捗 = CompetencyStatus._01_Plan

        ElseIf IsFirstAndSecondEvaluator() Then
            ' 1次評価者＆2次評価の場合
            Await SaveFirstRemandPlanAsync(comment)
            Await SaveSecondRemandPlanAsync(comment)
            progress.コンピテンシー計画_1次差戻 = True
            progress.コンピテンシー計画_2次差戻 = True
            progress.コンピテンシー進捗 = CompetencyStatus._01_Plan

        ElseIf IsSecondEvaluator() Then
            ' 1次評価者ではない & 2次評価者の場合
            Await SaveSecondRemandPlanAsync(comment)
            progress.コンピテンシー計画_2次差戻 = True
            progress.コンピテンシー進捗 = CompetencyStatus._02_PlanEnd
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 2次評価者: 04_PLAN_APPROVAL_END02
    Public Async Function StartCheckAsync() As Task
        ' 権限チェック
        ValidateSelf()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {CompetencyStatus._04_PlanApprovalEnd02}
        ValidateStatus(status)

        progress.コンピテンシー進捗 = CompetencyStatus._05_Check
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 05_CHECK
    ' 1次評価者: 05_CHECK, 06_CHECK_END
    ' 2次評価者: 05_CHECK, 06_CHECK_END, 07_CHECK_APPROVAL_END, 08_CheckApprovalEnd02
    Public Async Function SaveEvaluationAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        Dim check = (IsSelf() And GetStatus() = CompetencyStatus._05_Check)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._05_Check)
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._05_Check)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Await competencyUpdateSQL.SelfGrades(v)

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 05_CHECK
    Public Async Function SubmitEvaluationAsync(v As CompetencySheetViewModel) As Task
        ' 保存する
        Await SaveEvaluationAsync(v)

        ' [検証] 全ての評価が完了していること
        ValidateSelfGrades(v)

        progress.コンピテンシー評価_1次差戻 = False
        progress.コンピテンシー進捗 = CompetencyStatus._06_CheckEnd
        If IsSameEvaluator() Then
            progress.コンピテンシー進捗 = CompetencyStatus._07_CheckApprovalEnd01
            progress.コンピテンシー評価_2次差戻 = False
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者: 06_CHECK_END
    ' 2次評価者: 06_CHECK_END, 07_CHECK_PPROVAL_END01, 08_CheckApprovalEnd02
    Public Async Function SaveEvaluationByEvaluatorAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' 権限チェック
        Dim check = False
        check = check Or (IsFirstEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = CompetencyStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        ' 1次評価の場合
        ' 1次評価者 & 2次評価者ではない
        If IsOnlyFirstEvaluator() Then
            ' 上長評価を保存
            Await competencyUpdateSQL.FirstEvaluatorGrades(v)
        End If

        ' 2次評価の場合
        ' 1次評価者ではない & 2次評価者
        ' 1次評価者 & 2次評価者
        If IsSecondEvaluator() Then
            ' 上長評価を保存
            Await competencyUpdateSQL.SecondEvaluatorGrades(v)
        End If

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 06_CHECK_END, 07_CHECK_PPROVAL_END01
    Public Async Function ApproveEvaluationAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {
            CompetencyStatus._06_CheckEnd,
            CompetencyStatus._07_CheckApprovalEnd01
        }
        ValidateStatus(status)

        ' 1次評価の場合
        ' 1次評価者 & 2次評価者ではない
        If IsOnlyFirstEvaluator() Then
            ' [検証] 全ての評価が完了していること
            ValidateSecondGrades(v)

            Await competencyUpdateSQL.FirstEvaluatorGrades(v)

            progress.コンピテンシー評価_1次差戻 = False
            progress.コンピテンシー進捗 = CompetencyStatus._07_CheckApprovalEnd01
        End If

        ' 2次評価の場合
        ' 1次評価者ではない & 2次評価者
        ' 1次評価者 & 2次評価者
        If IsSecondEvaluator() Then
            ' [検証] 全ての評価が完了していること
            ValidateSecondGrades(v)

            Await competencyUpdateSQL.SecondEvaluatorGrades(v)

            progress.コンピテンシー評価_2次差戻 = False
            progress.コンピテンシー進捗 = CompetencyStatus._08_CheckApprovalEnd02
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 06_CHECK_END, 07_CHECK_PPROVAL_END01
    Public Async Function RemandEvaluationAsync(comment As String) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {
            CompetencyStatus._06_CheckEnd,
            CompetencyStatus._07_CheckApprovalEnd01
        }
        ValidateStatus(status)

        If IsOnlyFirstEvaluator() Then
            ' 1次評価者 & 2次評価者ではない場合
            Await SaveFirstRemandEvaluationAsync(comment)
            progress.コンピテンシー評価_1次差戻 = True
            progress.コンピテンシー進捗 = CompetencyStatus._05_Check

        ElseIf IsFirstAndSecondEvaluator() Then
            ' 1次評価者＆2次評価の場合
            Await SaveFirstRemandEvaluationAsync(comment)
            Await SaveSecondRemandEvaluationAsync(comment)
            progress.コンピテンシー評価_1次差戻 = True
            progress.コンピテンシー評価_2次差戻 = True
            progress.コンピテンシー進捗 = CompetencyStatus._05_Check

        ElseIf IsSecondEvaluator() Then
            ' 1次評価者ではない & 2次評価者の場合
            Await SaveSecondRemandEvaluationAsync(comment)
            progress.コンピテンシー評価_2次差戻 = True
            progress.コンピテンシー進捗 = CompetencyStatus._06_CheckEnd
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 08_CHECK_APPROVAL_END02, 09_ASSESSMENT_END
    Public Async Function OpenAsync(v As CompetencySheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of CompetencyStatus) From {
            CompetencyStatus._08_CheckApprovalEnd02,
            CompetencyStatus._09_AssessmentEnd
        }
        ValidateStatus(status)

        progress.コンピテンシー評価公開 = True
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function
End Class

Public Class CompetencyUpdateSQL
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly competencySQL As CompetencySQL

    Sub New(db As ApplicationDbContext)
        Me.db = db
        competencySQL = New CompetencySQL(db)
    End Sub

    Private Async Function DictCompetencies(id As Integer) As Task(Of Dictionary(Of Integer, コンピテンシー目標評価))
        Dim tDbs = Await competencySQL.ListCompetencyDbAsync(id)

        Dim mapId2Competency = New Dictionary(Of Integer, コンピテンシー目標評価)
        For Each tDb In tDbs
            mapId2Competency(tDb.No) = tDb
        Next

        Return mapId2Competency
    End Function

    Public Async Function CommonComment(v As CompetencySheetViewModel) As Task
        Dim mapId2Competency = Await DictCompetencies(v.AssessmentEmployeeId)
        For Each c In v.コンピテンシー一覧
            If Not mapId2Competency.ContainsKeyNullable(c.No) Then
                Continue For
            End If
            Dim cDb = mapId2Competency(c.No)
            cDb.目標コメント = c.目標コメント
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SelfPlan(v As CompetencySheetViewModel) As Task
        Dim mapId2Competency = Await DictCompetencies(v.AssessmentEmployeeId)
        For Each c In v.コンピテンシー一覧
            If Not mapId2Competency.ContainsKeyNullable(c.No) Then
                Continue For
            End If
            Dim cDb = mapId2Competency(c.No)
            cDb.目標 = c.目標
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SelfGrades(v As CompetencySheetViewModel) As Task
        Await SelfFinalComment(v)

        Dim mapId2Competency = Await DictCompetencies(v.AssessmentEmployeeId)
        For Each c In v.コンピテンシー一覧
            If Not mapId2Competency.ContainsKeyNullable(c.No) Then
                Continue For
            End If

            Dim cDb = mapId2Competency(c.No)
            cDb.評価対象者コメント = c.評価対象者コメント

            For Each 達成目標 In c.達成目標一覧
                If 達成目標.Index = 1 Then
                    cDb.評価対象者評価グレード01 = 達成目標.評価対象者評価グレード
                ElseIf 達成目標.Index = 2 Then
                    cDb.評価対象者評価グレード02 = 達成目標.評価対象者評価グレード
                ElseIf 達成目標.Index = 3 Then
                    cDb.評価対象者評価グレード03 = 達成目標.評価対象者評価グレード
                ElseIf 達成目標.Index = 4 Then
                    cDb.評価対象者評価グレード04 = 達成目標.評価対象者評価グレード
                ElseIf 達成目標.Index = 5 Then
                    cDb.評価対象者評価グレード05 = 達成目標.評価対象者評価グレード
                End If
            Next
        Next

        Await db.SaveChangesAsync()
    End Function

    Private Async Function SelfFinalComment(v As CompetencySheetViewModel) As Task
        Dim mDb = Await competencySQL.GetCompetencyManagementDbAsync(v.AssessmentEmployeeId)

        mDb.自己成長コメント = v.自己成長コメント
        mDb.自己課題コメント = v.自己課題コメント

        Await db.SaveChangesAsync()
    End Function

    ' 2次評価者が評価を実施した後でも、1次評価者が実施した評価が分かるようにしている。
    ' - 画面には2次評価者の評価とコメントのみ表示される。
    ' - 1次評価者が実施した評価は1次評価者の評価と2次評価者の評価の両方に保存する。
    ' - 2次評価者が評価を実施した場合、2次評価者の評価が更新される。
    Public Async Function FirstEvaluatorGrades(v As CompetencySheetViewModel) As Task
        Dim vDb = Await competencySQL.GetCompetencyManagementDbAsync(v.AssessmentEmployeeId)
        vDb.一次評価者コメント = v.二次評価者コメント
        vDb.二次評価者コメント = v.二次評価者コメント

        Dim mapId2Competency = Await DictCompetencies(v.AssessmentEmployeeId)
        For Each c In v.コンピテンシー一覧
            If Not mapId2Competency.ContainsKeyNullable(c.No) Then
                Continue For
            End If
            Dim cDb = mapId2Competency(c.No)
            cDb.一次評価者コメント = c.二次評価者コメント
            cDb.二次評価者コメント = c.二次評価者コメント

            For Each 達成目標 In c.達成目標一覧
                If 達成目標.Index = 1 Then
                    cDb.一次評価者評価グレード01 = 達成目標.二次評価者評価グレード
                    cDb.二次評価者評価グレード01 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 2 Then
                    cDb.一次評価者評価グレード02 = 達成目標.二次評価者評価グレード
                    cDb.二次評価者評価グレード02 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 3 Then
                    cDb.一次評価者評価グレード03 = 達成目標.二次評価者評価グレード
                    cDb.二次評価者評価グレード03 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 4 Then
                    cDb.一次評価者評価グレード04 = 達成目標.二次評価者評価グレード
                    cDb.二次評価者評価グレード04 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 5 Then
                    cDb.一次評価者評価グレード05 = 達成目標.二次評価者評価グレード
                    cDb.二次評価者評価グレード05 = 達成目標.二次評価者評価グレード
                End If
            Next
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SecondEvaluatorGrades(v As CompetencySheetViewModel) As Task
        Dim vDb = Await competencySQL.GetCompetencyManagementDbAsync(v.AssessmentEmployeeId)
        vDb.二次評価者コメント = v.二次評価者コメント

        Dim mapId2Competency = Await DictCompetencies(v.AssessmentEmployeeId)
        For Each c In v.コンピテンシー一覧
            If Not mapId2Competency.ContainsKeyNullable(c.No) Then
                Continue For
            End If
            Dim cDb = mapId2Competency(c.No)
            cDb.二次評価者コメント = c.二次評価者コメント

            For Each 達成目標 In c.達成目標一覧
                If 達成目標.Index = 1 Then
                    cDb.二次評価者評価グレード01 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 2 Then
                    cDb.二次評価者評価グレード02 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 3 Then
                    cDb.二次評価者評価グレード03 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 4 Then
                    cDb.二次評価者評価グレード04 = 達成目標.二次評価者評価グレード
                ElseIf 達成目標.Index = 5 Then
                    cDb.二次評価者評価グレード05 = 達成目標.二次評価者評価グレード
                End If
            Next
        Next

        Await db.SaveChangesAsync()
    End Function
End Class
