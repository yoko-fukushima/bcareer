Imports PersonnelAssessmentSystem.DictionaryExtensions
Imports System.Threading.Tasks
Imports System.Web.HttpSessionStateBase
Imports System.Web.HttpRequestBase
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception

Public Enum CoreValueStatus
    _05_Check = 5
    _06_CheckEnd = 6
    _07_CheckApprovalEnd01 = 7
    _08_CheckApprovalEnd02 = 8
    _09_AssessmentEnd = 9
End Enum

Public Class CoreValueGradeLib
    Private ReadOnly db As ApplicationDbContext
    Private evaluationGrades As List(Of EvaluationScoreGradeViewModel)
    Private grades As List(Of GradeViewModel)
    Private mapId2Grade As Dictionary(Of Integer, GradeViewModel)
    Private gradesCount As Integer
    Private evaluationGradesCount As Integer

    Sub New(db As ApplicationDbContext)
        Me.db = db
    End Sub

    Public Async Function Init(careerPathId As Integer) As Task
        Dim careerPathSQL = New CareerPathSQL(db)
        Dim gradeSQL = New GradeSQL(db)
        Dim evaluationGradeSQL = New EvaluationGradeSQL(db)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        evaluationGrades = (Await evaluationGradeSQL.ListCoreValueAsync(careerPathId, careerPath.コアバリュー評価グレード数)).Grades
        grades = (Await gradeSQL.ListCoreValueAsync(careerPathId, careerPath.コアバリューグレード数)).Grades
        gradesCount = careerPath.コアバリューグレード数
        evaluationGradesCount = careerPath.コアバリュー評価グレード数

        mapId2Grade = New Dictionary(Of Integer, GradeViewModel)

        For Each grade In grades
            mapId2Grade(grade.No) = grade
        Next
    End Function

    Private Function CalculateScore(grades As List(Of CoreValueGradeScoreModel)) As Decimal
        Dim sum As Decimal = 0
        For Each grade In grades
            Dim score = grade.S
            sum += score
        Next

        Dim avg As Decimal = If(grades.Count = 0, 0, sum / grades.Count)
        avg = CalcUtil.RoundScore(avg)

        Return avg
    End Function

    Public Function Score2EvaluationGrade(score As Decimal) As EvaluationScoreGradeViewModel
        If evaluationGrades.Count = 0 Then Return New EvaluationScoreGradeViewModel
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

    Public Function GetEvaluationGrade(grades As List(Of CoreValueGradeModel)) As EvaluationScoreGradeViewModel
        Dim score = GetGradeScore(grades)

        Return Score2EvaluationGrade(score)
    End Function

    Public Function GetGradeScore(grades As List(Of CoreValueGradeModel)) As Decimal
        Dim list = New List(Of CoreValueGradeScoreModel)
        For Each grade In grades
            Dim score As Decimal = 0
            If mapId2Grade.ContainsKeyNullable(grade.No) Then
                score = mapId2Grade(grade.No).点数
            End If
            list.Add(New CoreValueGradeScoreModel With {
                .S = score
            })
        Next

        Dim s As Decimal = CalculateScore(list)
        s = CalcUtil.RoundScore(s)

        Return s
    End Function
End Class

Public Class CoreValueLib
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly loginUserSEQ As Integer
    Private ReadOnly coreValueUpdateSQL As CoreValueUpdateSQL
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private setting As 年度評価個人設定
    Private progress As 年度評価個人進捗
    Private careerPath As キャリアパス

    Sub New(db As ApplicationDbContext)
        Me.db = db
        loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        coreValueUpdateSQL = New CoreValueUpdateSQL(db)
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    Public Async Function Init(assessmentEmployeeId As Integer) As Task
        setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)

        ' 権限チェック
        PolicyUtil.CanSameCorp(setting.事業所SEQ)

        progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)
    End Function

    Private Function GetStatus() As Integer
        Return progress.コアバリュー進捗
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
        If loginUserSEQ = setting.評価対象者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsFirstEvaluator() As Boolean
        If loginUserSEQ = setting.一次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsSecondEvaluator() As Boolean
        If loginUserSEQ = setting.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsOnlyFirstEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = setting.一次評価者SEQ And userSEQ <> setting.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsFirstAndSecondEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = setting.一次評価者SEQ And userSEQ = setting.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function ValidateStatus(status As List(Of CoreValueStatus)) As Boolean
        Dim exists = False
        exists = status.Exists(Function(m) m = progress.コアバリュー進捗)

        If Not exists Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Return True
    End Function

    Private Function ValidateGrades(viewModel As CoreValueEvaluationSheetViewModel) As Boolean
        Dim coreValues = viewModel.コアバリュー一覧

        For Each c In coreValues
            If c.評価 = 0 Then
                Throw New ErrorPageException("全ての達成度の評価が選択されていません。")
            End If
        Next

        Return True
    End Function

    ' 評価者: 05_CHECK, 06_CHECK_END, 07_CHECK_APPROVAL_END01
    Public Async Function SaveEvaluationAsync(v As CoreValueEvaluationSheetViewModel) As Task
        ' 権限チェック
        ' - コアバリュー評価ID
        Dim coreValue = Await coreValueEvaluationSQL.GetCoreValueDbAsync(v.コアバリュー評価Id)
        If coreValue.評価者SEQ <> loginUserSEQ Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        ' ステータスチェック
        Dim status = New List(Of CoreValueStatus) From {
            CoreValueStatus._05_Check,
            CoreValueStatus._06_CheckEnd,
            CoreValueStatus._07_CheckApprovalEnd01
        }
        ValidateStatus(status)

        Await coreValueUpdateSQL.Grades(v)

        ' コメント保存
        If IsSelf() Then
            coreValue.本人コメント = v.本人コメント
        End If

        Await db.SaveChangesAsync()
    End Function

    ' 評価者: 05_CHECK, 06_CHECK_END, 07_CHECK_APPROVAL_END01
    Public Async Function SubmitEvaluationAsync(v As CoreValueEvaluationSheetViewModel) As Task
        ' 権限チェック
        ' - コアバリュー評価ID
        Dim coreValue = Await coreValueEvaluationSQL.GetCoreValueDbAsync(v.コアバリュー評価Id)
        If coreValue.評価者SEQ <> loginUserSEQ Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        ' ステータスチェック
        Dim status = New List(Of CoreValueStatus) From {
            CoreValueStatus._05_Check,
            CoreValueStatus._06_CheckEnd,
            CoreValueStatus._07_CheckApprovalEnd01
        }
        ValidateStatus(status)

        ' [検証] 全ての評価が完了していること
        ValidateGrades(v)

        ' 保存する
        Await SaveEvaluationAsync(v)
        coreValue.評価済み = True

        If IsSelf() And progress.コアバリュー進捗 = CoreValueStatus._05_Check Then
            progress.コアバリュー進捗 = CoreValueStatus._06_CheckEnd
            progress.コアバリュー評価_1次差戻 = False
            progress.更新者Id = ModelUpdateUtil.GetUserID()
            progress.更新日時 = ModelUpdateUtil.GetNowTime()
        End If

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者: 06_CHECK_END, 
    ' 2次評価者: 06_CHECK_END, 07_CHECK_APPROVAL_END, 08_CheckApprovalEnd02
    Public Async Function ApproveAsync(v As CoreValueTotalSheetViewModel) As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' 権限チェック
        Dim check = False
        check = check Or (IsFirstEvaluator() And GetStatus() = CoreValueStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CoreValueStatus._06_CheckEnd)
        check = check Or (IsSecondEvaluator() And GetStatus() = CoreValueStatus._07_CheckApprovalEnd01)
        check = check Or (IsSecondEvaluator() And GetStatus() = CoreValueStatus._08_CheckApprovalEnd02)
        If Not check Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If


        If careerPath.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            If IsOnlyFirstEvaluator() Then
                Await coreValueEvaluationSQL.UpdateCoreValueFirstTotalFinalAsync(v.AssessmentEmployeeId, v.一次評価者評価.評価一覧)
                Await coreValueEvaluationSQL.UpdateCoreValueSecondTotalFinalAsync(v.AssessmentEmployeeId, v.一次評価者評価.評価一覧)
                Await coreValueEvaluationSQL.UpdateCoreValueFirstEvaluatorCommentAsync(v.AssessmentEmployeeId, v.二次評価者コメント)
                Await coreValueEvaluationSQL.UpdateCoreValueSecondEvaluatorCommentAsync(v.AssessmentEmployeeId, v.二次評価者コメント)
                progress.コアバリュー評価_2次差戻 = False
                progress.コアバリュー進捗 = CoreValueStatus._07_CheckApprovalEnd01
            ElseIf IsFirstAndSecondEvaluator() Then
                Await coreValueEvaluationSQL.UpdateCoreValueFirstTotalFinalAsync(v.AssessmentEmployeeId, v.二次評価者評価.評価一覧)
                Await coreValueEvaluationSQL.UpdateCoreValueSecondTotalFinalAsync(v.AssessmentEmployeeId, v.二次評価者評価.評価一覧)
                Await coreValueEvaluationSQL.UpdateCoreValueFirstEvaluatorCommentAsync(v.AssessmentEmployeeId, v.二次評価者コメント)
                Await coreValueEvaluationSQL.UpdateCoreValueSecondEvaluatorCommentAsync(v.AssessmentEmployeeId, v.二次評価者コメント)
                progress.コアバリュー評価_2次差戻 = False
                If GetStatus() = CoreValueStatus._06_CheckEnd Or GetStatus() = CoreValueStatus._07_CheckApprovalEnd01 Then
                    progress.コアバリュー進捗 = CoreValueStatus._08_CheckApprovalEnd02
                End If
            ElseIf IsSecondEvaluator() Then
                Await coreValueEvaluationSQL.UpdateCoreValueSecondTotalFinalAsync(v.AssessmentEmployeeId, v.二次評価者評価.評価一覧)
                Await coreValueEvaluationSQL.UpdateCoreValueSecondEvaluatorCommentAsync(v.AssessmentEmployeeId, v.二次評価者コメント)
                progress.コアバリュー評価_2次差戻 = False
                If GetStatus() = CoreValueStatus._06_CheckEnd Or GetStatus() = CoreValueStatus._07_CheckApprovalEnd01 Then
                    progress.コアバリュー進捗 = CoreValueStatus._08_CheckApprovalEnd02
                End If
            End If

        ElseIf careerPath.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            If IsSecondEvaluator() Then
                Await coreValueEvaluationSQL.UpdateCoreValueSecondEvaluatorCommentAsync(v.AssessmentEmployeeId, v.二次評価者コメント)
                If GetStatus() = CoreValueStatus._06_CheckEnd Or GetStatus() = CoreValueStatus._07_CheckApprovalEnd01 Then
                    progress.コアバリュー進捗 = CoreValueStatus._08_CheckApprovalEnd02
                End If
            End If
        End If

        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function

    ' 1次評価者, 2次評価者: 08_CHECK_APPROVAL_END02, 09_ASSESSMENT_END
    Public Async Function OpenAsync() As Task
        ' 権限チェック
        ValidateFirstOrSecondEvaluator()

        ' ステータスチェック
        Dim status = New List(Of CoreValueStatus) From {
            CoreValueStatus._08_CheckApprovalEnd02,
            CoreValueStatus._09_AssessmentEnd
        }
        ValidateStatus(status)

        progress.コアバリュー評価公開 = True
        progress.更新者Id = ModelUpdateUtil.GetUserID()
        progress.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()
    End Function
End Class

Public Class CoreValueUpdateSQL
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL

    Sub New(db As ApplicationDbContext)
        Me.db = db
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
    End Sub

    Private Async Function DictCoreValues(id As Integer) As Task(Of Dictionary(Of Integer, コアバリュー評価詳細))
        Dim mapId2CoreValue = New Dictionary(Of Integer, コアバリュー評価詳細)
        Dim evaluationDbs = Await coreValueEvaluationSQL.ListCoreValueDetailsDbAsync(id)
        For Each evaluationDb In evaluationDbs
            mapId2CoreValue(evaluationDb.コアバリューNo) = evaluationDb
        Next

        Return mapId2CoreValue
    End Function

    Public Async Function Grades(v As CoreValueEvaluationSheetViewModel) As Task
        Dim mapId2CoreValue = Await DictCoreValues(v.コアバリュー評価Id)
        For Each coreValue In v.コアバリュー一覧
            If mapId2CoreValue.ContainsKeyNullable(coreValue.No) Then
                Dim coreValueDb = mapId2CoreValue(coreValue.No)
                coreValueDb.評価 = coreValue.評価
            End If
        Next


        Await db.SaveChangesAsync()
    End Function
End Class
