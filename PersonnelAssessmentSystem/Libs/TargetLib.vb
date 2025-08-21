Imports PersonnelAssessmentSystem.DictionaryExtensions
Imports System.Threading.Tasks
Imports System.Web.HttpSessionStateBase
Imports System.Web.HttpRequestBase
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

Public Enum TargetStatus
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

Public Class TargetGradeLib
    Private ReadOnly db As ApplicationDbContext
    Private evaluationGrades As List(Of EvaluationScoreGradeViewModel)
    Private grades As List(Of GradeViewModel)
    Private mapId2Grade As Dictionary(Of Integer, GradeViewModel)
    Private gradesCount As Integer

    Sub New(db As ApplicationDbContext)
        Me.db = db
    End Sub

    Public Async Function Init(careerPathId As Integer, half As Integer) As Task
        Dim careerPathSQL = New CareerPathSQL(db)
        Dim gradeSQL = New GradeSQL(db)
        Dim evaluationGradeSQL = New EvaluationGradeSQL(db)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        evaluationGrades = New List(Of EvaluationScoreGradeViewModel)
        grades = New List(Of GradeViewModel)
        mapId2Grade = New Dictionary(Of Integer, GradeViewModel)
        If half = G.HALF_FIRST Then
            grades = (Await gradeSQL.ListTargetFirstAsync(careerPathId, careerPath.目標上期グレード数)).Grades
            evaluationGrades = (Await evaluationGradeSQL.ListTargetFirstAsync(careerPathId, careerPath.目標評価グレード数)).Grades
            gradesCount = careerPath.目標上期グレード数
        Else
            grades = (Await gradeSQL.ListTargetSecondAsync(careerPathId, careerPath.目標下期グレード数)).Grades
            evaluationGrades = (Await evaluationGradeSQL.ListTargetSecondAsync(careerPathId, careerPath.目標評価グレード数)).Grades
            gradesCount = careerPath.目標下期グレード数
        End If

        For Each grade In grades
            Debug.WriteLine("名前：" & grade.名前 & " 点数：" & grade.点数)
            mapId2Grade(grade.No) = grade
        Next
    End Function

    ''' <summary>
    ''' スコア集計を行う
    ''' </summary>
    ''' <param name="grades"></param>
    ''' <returns></returns>
    Private Function CalculateScore(grades As List(Of TargetGradeScoreModel)) As Decimal
        If gradesCount = 0 Then
            Return 0
        End If

        Dim sum As Decimal = 0
        For Each grade In grades
            Dim score = grade.S
            Dim weight = grade.W
            sum += score / gradesCount * weight
        Next

        sum = CalcUtil.RoundScore(sum)

        Return sum
    End Function

    Public Function Score2EvaluationGrade(score As Decimal) As EvaluationScoreGradeViewModel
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

    Public Function GetEvaluationGrade(grades As List(Of TargetGradeModel)) As EvaluationScoreGradeViewModel

        ' スコア計算を行う
        Dim score = GetGradeScore(grades)

        ' スコアからランクを出す
        Return Score2EvaluationGrade(score)

    End Function

    Public Function GetGradeScore(grades As List(Of TargetGradeModel)) As Decimal
        Dim list = New List(Of TargetGradeScoreModel)
        For Each grade In grades
            Dim score As Decimal = 0
            If mapId2Grade.ContainsKeyNullable(grade.No) Then
                score = mapId2Grade(grade.No).点数
            End If

            ' ウェイトとスコアをリストへ保持
            list.Add(New TargetGradeScoreModel With {
                .W = grade.W,
                .S = score
            })
        Next

        ' 作成したリストから総合点を算出
        Dim s As Decimal = CalculateScore(list)
        s = CalcUtil.RoundScore(s)

        Return s
    End Function
End Class

Public Class TargetLib
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly targetService As TargetService
    Private ReadOnly targetUpdateSQL As TargetUpdateSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private progress As 年度評価個人進捗
    Private targetDb As TargetSheetViewModel

    Sub New(db As ApplicationDbContext)
        Me.db = db
        targetService = New TargetService(db)
        targetUpdateSQL = New TargetUpdateSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
    End Sub

    Public Async Function Init(assessmentEmployeeId As Integer, half As Integer) As Task
        progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        targetDb = Await targetService.GetTargetManagementAsync(assessmentEmployeeId, half)
    End Function
    Public Async Function InitForImport(assessmentEmployeeId As Integer, half As Integer) As Task
        progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        targetDb = Await targetService.GetTargetManagementAsync(assessmentEmployeeId, half, Nothing, False, True)
    End Function

    Private Function GetStatus() As Integer
        If targetDb.Half = G.HALF_FIRST Then
            Return progress.目標管理_上期進捗
        Else
            Return progress.目標管理_下期進捗
        End If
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
        If userSEQ = targetDb.評価対象者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsFirstEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = targetDb.一次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsSecondEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = targetDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsOnlyFirstEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = targetDb.一次評価者SEQ And userSEQ <> targetDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsSameEvaluator() As Boolean
        If targetDb.一次評価者SEQ = targetDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function


    Private Function IsFirstAndSecondEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = targetDb.一次評価者SEQ And userSEQ = targetDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function ValidateAttainmentCriterion() As Boolean
        For Each t In targetDb.目標一覧
            For Each a In t.達成度一覧
                If String.IsNullOrEmpty(a.達成基準) Then
                    Throw New ErrorPageException("全ての達成基準を入力してください。")
                End If
            Next
        Next

        Return True
    End Function

    Private Function ValidateWeight() As Boolean
        Dim sum = 0
        For Each t In targetDb.目標一覧
            sum += t.ウエイト
        Next

        If sum <> 100 Then

            Throw New ErrorPageException("ウエイトの合計が100になるように入力してください。")
        End If

        Return True
    End Function

    Private Function ValidateStatus(status As List(Of TargetStatus)) As Boolean
        Dim exists = False
        If targetDb.Half = G.HALF_FIRST Then
            exists = status.Exists(Function(m) m = progress.目標管理_上期進捗)
        ElseIf targetDb.Half = G.HALF_SECOND Then
            exists = status.Exists(Function(m) m = progress.目標管理_下期進捗)
        End If

        If Not exists Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Return True
    End Function

    Private Function ValidateSelfGrades(viewModel As TargetSheetViewModel) As Boolean
        Dim targets = viewModel.目標一覧

        For Each target In targets
            If target.評価対象者評価グレード = 0 Then
                Throw New ErrorPageException("全ての達成度の評価が選択されていません。")
            End If
        Next

        Return True
    End Function

    Private Function ValidateSecondGrades(viewModel As TargetSheetViewModel) As Boolean
        Dim targets = viewModel.目標一覧

        For Each target In targets
            If target.二次評価者評価グレード = 0 Then
                Throw New ErrorPageException("全ての達成度の評価が選択されていません。")
            End If
        Next

        Return True
    End Function

    Private Async Function SaveFirstRemandPlanAsync(comment As String, half As Integer) As Task
        If half = G.HALF_FIRST Then
            progress.目標管理_上期計画_1次差戻コメント = comment
        Else
            progress.目標管理_下期計画_1次差戻コメント = comment
        End If
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Private Async Function SaveSecondRemandPlanAsync(comment As String, half As Integer) As Task
        If half = G.HALF_FIRST Then
            progress.目標管理_上期計画_2次差戻コメント = comment
        Else
            progress.目標管理_下期計画_2次差戻コメント = comment
        End If
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Private Async Function SaveFirstRemandEvaluationAsync(comment As String, half As Integer) As Task
        If half = G.HALF_FIRST Then
            progress.目標管理_上期評価_1次差戻コメント = comment
        Else
            progress.目標管理_下期評価_1次差戻コメント = comment
        End If
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Private Async Function SaveSecondRemandEvaluationAsync(comment As String, half As Integer) As Task
        If half = G.HALF_FIRST Then
            progress.目標管理_上期評価_2次差戻コメント = comment
        Else
            progress.目標管理_下期評価_2次差戻コメント = comment
        End If
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SaveRemandPlanOrIgnoreAsync(v As TargetSheetViewModel) As Task
        If IsOnlyFirstEvaluator() And GetStatus() = TargetStatus._01_Plan Then
            Await SaveFirstRemandPlanAsync(v.計画_1次差戻コメント, v.Half)

        ElseIf IsFirstAndSecondEvaluator() And GetStatus() = TargetStatus._01_Plan Then
            Await SaveFirstRemandPlanAsync(v.計画_1次差戻コメント, v.Half)

        ElseIf IsSecondEvaluator() And GetStatus() = TargetStatus._02_PlanEnd Then
            Await SaveSecondRemandPlanAsync(v.計画_2次差戻コメント, v.Half)

        End If
    End Function

    Public Async Function SaveRemandEvaluationOrIgnoreAsync(v As TargetSheetViewModel) As Task
        If IsOnlyFirstEvaluator() And GetStatus() = TargetStatus._05_Check Then
            Await SaveFirstRemandEvaluationAsync(v.評価_1次差戻コメント, v.Half)

        ElseIf IsFirstAndSecondEvaluator() And GetStatus() = TargetStatus._05_Check Then
            Await SaveFirstRemandEvaluationAsync(v.評価_1次差戻コメント, v.Half)

        ElseIf IsSecondEvaluator() And GetStatus() = TargetStatus._06_CheckEnd Then
            Await SaveSecondRemandEvaluationAsync(v.評価_2次差戻コメント, v.Half)

        End If
    End Function

    ' 評価対象者: 02_PLAN_END
    Public Async Function ResetPlanAsync(Optional ignoreAuth As Boolean = False) As Task
        ' 権限チェック
        If Not ignoreAuth Then
            ValidateSelf()
        End If

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {
            TargetStatus._02_PlanEnd,
            TargetStatus._03_PlanApprovalEnd01,
            TargetStatus._04_PlanApprovalEnd02,
            TargetStatus._05_Check,
            TargetStatus._06_CheckEnd,
            TargetStatus._07_CheckApprovalEnd01
        }

        If Not ignoreAuth Then
            ValidateStatus(status)
        End If

        ' 期が1の場合
        If targetDb.Half = G.HALF_FIRST Then
            progress.目標管理_上期進捗 = TargetStatus._01_Plan
        End If

        ' 期が2の場合
        If targetDb.Half = G.HALF_SECOND Then
            progress.目標管理_下期進捗 = TargetStatus._01_Plan
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 00_Init
    Public Async Function StartPlanAsync() As Task
        ' 権限チェック
        ValidateSelf()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {TargetStatus._00_Init}
        ValidateStatus(status)

        ' 期が1の場合
        If targetDb.Half = G.HALF_FIRST Then
            progress.目標管理_上期進捗 = TargetStatus._01_Plan
        End If

        ' 期が2の場合
        If targetDb.Half = G.HALF_SECOND Then
            progress.目標管理_下期進捗 = TargetStatus._01_Plan
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 01_PLAN
    Public Async Function SubmitPlanAsync() As Task
        ' 権限チェック
        ValidateSelf()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {TargetStatus._01_Plan}
        ValidateStatus(status)

        ' [検証] ウェイトが100であること
        ValidateWeight()

        ' [検証] すべての達成基準が入力されていること
        ValidateAttainmentCriterion()

        ' 期が1の場合
        If targetDb.Half = G.HALF_FIRST Then
            progress.目標管理_上期計画_1次差戻 = False
            progress.目標管理_上期進捗 = TargetStatus._02_PlanEnd
            If IsSameEvaluator() Then
                progress.目標管理_上期進捗 = TargetStatus._03_PlanApprovalEnd01
                progress.目標管理_上期計画_2次差戻 = False
            End If
        End If

        ' 期が2の場合
        If targetDb.Half = G.HALF_SECOND Then
            progress.目標管理_下期計画_1次差戻 = False
            progress.目標管理_下期進捗 = TargetStatus._02_PlanEnd
            If IsSameEvaluator() Then
                progress.目標管理_下期進捗 = TargetStatus._03_PlanApprovalEnd01
                progress.目標管理_下期計画_2次差戻 = False
            End If
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 02_PLAN_END, 03_PLAN_PPROVAL_END01
    Public Async Function ApprovePlanAsync(v As TargetSheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {
            TargetStatus._02_PlanEnd,
            TargetStatus._03_PlanApprovalEnd01
        }
        ValidateStatus(status)

        Await targetUpdateSQL.CommonComment(v)

        ' 1次評価の場合
        ' 1次評価者 & 2次評価者ではない
        If IsOnlyFirstEvaluator() Then
            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期計画_1次差戻 = False
                progress.目標管理_上期進捗 = TargetStatus._03_PlanApprovalEnd01
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期計画_1次差戻 = False
                progress.目標管理_下期進捗 = TargetStatus._03_PlanApprovalEnd01
            End If
        End If

        ' 2次評価の場合
        ' 1次評価者ではない & 2次評価者
        ' 1次評価者 & 2次評価者
        If IsSecondEvaluator() Then
            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期計画_2次差戻 = False
                progress.目標管理_上期進捗 = TargetStatus._04_PlanApprovalEnd02
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期計画_2次差戻 = False
                progress.目標管理_下期進捗 = TargetStatus._04_PlanApprovalEnd02
            End If
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 01_PLAN, 02_PLAN_END, 03_PLAN_PPROVAL_END01, 05_CHECK, 06_CHECK_END, 07_CHECK_APPROVAL_END
    ' 2次評価者, 08_CheckApprovalEnd02
    Public Async Function SavePlanByEvaluatorAsync(v As TargetSheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' 権限チェック
        Dim check = False
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._01_Plan)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._02_PlanEnd)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._03_PlanApprovalEnd01)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._04_PlanApprovalEnd02)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._05_Check)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._06_CheckEnd)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._01_Plan)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._02_PlanEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._03_PlanApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._04_PlanApprovalEnd02)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._05_Check)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Await targetUpdateSQL.CommonComment(v)
    End Function

    ' 1次評価者, 2次評価者: 02_PLAN_END, 03_PLAN_PPROVAL_END01
    Public Async Function RemandPlanAsync(comment As String, half As Integer) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {
            TargetStatus._02_PlanEnd,
            TargetStatus._03_PlanApprovalEnd01
        }
        ValidateStatus(status)

        If IsOnlyFirstEvaluator() Then
            ' 1次評価者 & 2次評価者ではない場合

            Await SaveFirstRemandPlanAsync(comment, half)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期計画_1次差戻 = True
                progress.目標管理_上期進捗 = TargetStatus._01_Plan
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期計画_1次差戻 = True
                progress.目標管理_下期進捗 = TargetStatus._01_Plan
            End If

        ElseIf IsFirstAndSecondEvaluator() Then
            ' 1次評価者＆2次評価の場合

            Await SaveFirstRemandPlanAsync(comment, half)
            Await SaveSecondRemandPlanAsync(comment, half)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期計画_1次差戻 = True
                progress.目標管理_上期計画_2次差戻 = True
                progress.目標管理_上期進捗 = TargetStatus._01_Plan
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期計画_1次差戻 = True
                progress.目標管理_下期計画_2次差戻 = True
                progress.目標管理_下期進捗 = TargetStatus._01_Plan
            End If

        ElseIf IsSecondEvaluator() Then
            ' 1次評価者ではない & 2次評価者の場合

            Await SaveSecondRemandPlanAsync(comment, half)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期計画_2次差戻 = True
                progress.目標管理_上期進捗 = TargetStatus._02_PlanEnd
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期計画_2次差戻 = True
                progress.目標管理_下期進捗 = TargetStatus._02_PlanEnd
            End If
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 04_PLAN_APPROVAL_END02
    Public Async Function StartCheckAsync() As Task
        ' 権限チェック
        ValidateSelf()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {TargetStatus._04_PlanApprovalEnd02}
        ValidateStatus(status)

        ' 期が1の場合
        If targetDb.Half = G.HALF_FIRST Then
            progress.目標管理_上期進捗 = TargetStatus._05_Check
        End If

        ' 期が2の場合
        If targetDb.Half = G.HALF_SECOND Then
            progress.目標管理_下期進捗 = TargetStatus._05_Check
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: 05_CHECK
    ' 1次評価者: 05_CHECK, 06_CHECK_END
    ' 2次評価者: 06_CHECK_END, 07_CHECK_APPROVAL_END
    Public Async Function SaveEvaluationAsync(v As TargetSheetViewModel) As Task
        ' 権限チェック
        Dim check = (IsSelf() And GetStatus() = TargetStatus._05_Check)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._05_Check)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Await targetUpdateSQL.SelfGrades(v)

        Await db.SaveChangesAsync()
    End Function

    ' 評価対象者: _05_CHECK
    Public Async Function SubmitEvaluationAsync(v As TargetSheetViewModel) As Task
        ' 保存する
        Await SaveEvaluationAsync(v)

        ' [検証] 全ての評価が完了していること
        ValidateSelfGrades(v)

        ' 期が1の場合
        If targetDb.Half = G.HALF_FIRST Then
            progress.目標管理_上期評価_1次差戻 = False
            progress.目標管理_上期進捗 = TargetStatus._06_CheckEnd
            If IsSameEvaluator() Then
                progress.目標管理_上期進捗 = TargetStatus._07_CheckApprovalEnd01
                progress.目標管理_上期評価_2次差戻 = False
            End If
        End If

        ' 期が2の場合
        If targetDb.Half = G.HALF_SECOND Then
            progress.目標管理_下期評価_1次差戻 = False
            progress.目標管理_下期進捗 = TargetStatus._06_CheckEnd
            If IsSameEvaluator() Then
                progress.目標管理_下期進捗 = TargetStatus._07_CheckApprovalEnd01
                progress.目標管理_下期評価_2次差戻 = False
            End If
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 06_CHECK_END, 07_CHECK_PPROVAL_END01
    ' 2次評価者: 08_CheckApprovalEnd02
    Public Async Function SaveEvaluationByEvaluatorAsync(v As TargetSheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        Dim check = (IsFirstEvaluator() And GetStatus() = TargetStatus._06_CheckEnd)
        check = check Or (IsFirstEvaluator() And GetStatus() = TargetStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = TargetStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        ' 1次評価の場合
        ' 1次評価者 & 2次評価者ではない
        If IsOnlyFirstEvaluator() Then
            ' 上長評価を保存
            Await targetUpdateSQL.FirstEvaluatorGrades(v)
        End If

        ' 2次評価の場合
        ' 1次評価者ではない & 2次評価者
        ' 1次評価者 & 2次評価者
        If IsSecondEvaluator() Then
            ' 上長評価を保存
            Await targetUpdateSQL.SecondEvaluatorGrades(v)
        End If

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 06_CHECK_END, 07_CHECK_PPROVAL_END01
    Public Async Function ApproveEvaluationAsync(v As TargetSheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {
            TargetStatus._06_CheckEnd,
            TargetStatus._07_CheckApprovalEnd01
        }
        ValidateStatus(status)

        ' 1次評価の場合
        ' 1次評価者 & 2次評価者ではない
        If IsOnlyFirstEvaluator() Then
            ' [検証] 全ての評価が完了していること
            ValidateSecondGrades(v)

            Await targetUpdateSQL.FirstEvaluatorGrades(v)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期評価_1次差戻 = False
                progress.目標管理_上期進捗 = TargetStatus._07_CheckApprovalEnd01
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期評価_1次差戻 = False
                progress.目標管理_下期進捗 = TargetStatus._07_CheckApprovalEnd01
            End If
        End If

        ' 2次評価の場合
        ' 1次評価者ではない & 2次評価者
        ' 1次評価者 & 2次評価者
        If IsSecondEvaluator() Then
            ' [検証] 全ての評価が完了していること
            ValidateSecondGrades(v)

            Await targetUpdateSQL.SecondEvaluatorGrades(v)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期評価_2次差戻 = False
                progress.目標管理_上期進捗 = TargetStatus._08_CheckApprovalEnd02
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期評価_2次差戻 = False
                progress.目標管理_下期進捗 = TargetStatus._08_CheckApprovalEnd02
            End If
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 06_CHECK_END, 07_CHECK_PPROVAL_END01
    Public Async Function RemandEvaluationAsync(comment As String, half As Integer) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {
            TargetStatus._06_CheckEnd,
            TargetStatus._07_CheckApprovalEnd01
        }
        ValidateStatus(status)

        If IsOnlyFirstEvaluator() Then
            ' 1次評価者 & 2次評価者ではない場合
            Await SaveFirstRemandEvaluationAsync(comment, half)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期評価_1次差戻 = True
                progress.目標管理_上期進捗 = TargetStatus._05_Check
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期評価_1次差戻 = True
                progress.目標管理_下期進捗 = TargetStatus._05_Check
            End If

        ElseIf IsFirstAndSecondEvaluator() Then
            ' 1次評価者＆2次評価の場合
            Await SaveFirstRemandEvaluationAsync(comment, half)
            Await SaveSecondRemandEvaluationAsync(comment, half)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期評価_1次差戻 = True
                progress.目標管理_上期評価_2次差戻 = True
                progress.目標管理_上期進捗 = TargetStatus._05_Check
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期評価_1次差戻 = True
                progress.目標管理_下期評価_2次差戻 = True
                progress.目標管理_下期進捗 = TargetStatus._05_Check
            End If

        ElseIf IsSecondEvaluator() Then
            ' 1次評価者ではない & 2次評価者の場合
            Await SaveSecondRemandEvaluationAsync(comment, half)

            ' 期が1の場合
            If targetDb.Half = G.HALF_FIRST Then
                progress.目標管理_上期評価_2次差戻 = True
                progress.目標管理_上期進捗 = TargetStatus._06_CheckEnd
            End If

            ' 期が2の場合
            If targetDb.Half = G.HALF_SECOND Then
                progress.目標管理_下期評価_2次差戻 = True
                progress.目標管理_下期進捗 = TargetStatus._06_CheckEnd
            End If
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 08_CHECK_APPROVAL_END02, 09_ASSESSMENT_END
    Public Async Function OpenAsync(v As TargetSheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of TargetStatus) From {
            TargetStatus._08_CheckApprovalEnd02,
            TargetStatus._09_AssessmentEnd
        }
        ValidateStatus(status)

        ' 期が1の場合
        If targetDb.Half = G.HALF_FIRST Then
            progress.目標管理_上期評価公開 = True
        End If

        ' 期が2の場合
        If targetDb.Half = G.HALF_SECOND Then
            progress.目標管理_下期評価公開 = True
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function
End Class

Public Class TargetUpdateSQL
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly targetSQL As TargetSQL

    Sub New(db As ApplicationDbContext)
        Me.db = db
        targetSQL = New TargetSQL(db)
    End Sub

    Private Async Function DictTarges(id As Integer, half As Integer) As Task(Of Dictionary(Of Integer, 目標評価))
        Dim tDbs = Await targetSQL.ListTargetDbAsync(id, half)

        Dim mapId2Target = New Dictionary(Of Integer, 目標評価)
        For Each tDb In tDbs
            mapId2Target(tDb.目標No) = tDb
        Next

        Return mapId2Target
    End Function

    Public Async Function CommonComment(v As TargetSheetViewModel) As Task
        Dim mapId2Target = Await DictTarges(v.AssessmentEmployeeId, v.Half)
        For Each t In v.目標一覧
            If Not mapId2Target.ContainsKeyNullable(t.目標No) Then
                Continue For
            End If
            Dim tDb = mapId2Target(t.目標No)
            tDb.共通コメント = t.共通コメント
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SelfGrades(v As TargetSheetViewModel) As Task
        Dim mDb = Await targetSQL.GetTargetManagementDbAsync(v.AssessmentEmployeeId, v.Half)
        mDb.自己成長コメント = v.自己成長コメント
        mDb.自己課題コメント = v.自己課題コメント

        Await db.SaveChangesAsync()

        Dim mapId2Target = Await DictTarges(v.AssessmentEmployeeId, v.Half)
        For Each t In v.目標一覧
            If Not mapId2Target.ContainsKeyNullable(t.目標No) Then
                Continue For
            End If
            Dim tDb = mapId2Target(t.目標No)
            tDb.評価対象者評価グレード = t.評価対象者評価グレード
            tDb.評価対象者コメント = t.評価対象者コメント
        Next

        Await db.SaveChangesAsync()
    End Function

    ' 2次評価者が評価を実施した後でも、1次評価者が実施した評価が分かるようにしている。
    ' - 画面には2次評価者の評価とコメントのみ表示される。
    ' - 1次評価者が実施した評価は1次評価者の評価と2次評価者の評価の両方に保存する。
    ' - 2次評価者が評価を実施した場合、2次評価者の評価が更新される。
    Public Async Function FirstEvaluatorGrades(v As TargetSheetViewModel) As Task
        Dim vDb = Await targetSQL.GetTargetManagementDbAsync(v.AssessmentEmployeeId, v.Half)
        vDb.一次評価者コメント = v.二次評価者コメント
        vDb.二次評価者コメント = v.二次評価者コメント

        Dim mapId2Target = Await DictTarges(v.AssessmentEmployeeId, v.Half)
        For Each t In v.目標一覧
            If Not mapId2Target.ContainsKeyNullable(t.目標No) Then
                Continue For
            End If
            Dim tDb = mapId2Target(t.目標No)
            tDb.一次評価者評価グレード = t.二次評価者評価グレード
            tDb.二次評価者評価グレード = t.二次評価者評価グレード
            tDb.一次評価者コメント = t.二次評価者コメント
            tDb.二次評価者コメント = t.二次評価者コメント
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function SecondEvaluatorGrades(v As TargetSheetViewModel) As Task
        Dim vDb = Await targetSQL.GetTargetManagementDbAsync(v.AssessmentEmployeeId, v.Half)
        vDb.二次評価者コメント = v.二次評価者コメント

        Dim mapId2Target = Await DictTarges(v.AssessmentEmployeeId, v.Half)
        For Each t In v.目標一覧
            If Not mapId2Target.ContainsKeyNullable(t.目標No) Then
                Continue For
            End If
            Dim tDb = mapId2Target(t.目標No)
            tDb.二次評価者評価グレード = t.二次評価者評価グレード
            tDb.二次評価者コメント = t.二次評価者コメント
        Next

        Await db.SaveChangesAsync()
    End Function
End Class
