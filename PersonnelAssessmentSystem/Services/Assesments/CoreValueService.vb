Imports System.Data.Entity.Migrations
Imports System.Threading.Tasks
Imports iTextSharp.text
Imports log4net
Imports Microsoft.AspNet.Identity
Imports Org.BouncyCastle.Asn1.Utilities
Imports PersonnelAssessmentSystem.Exception


Public Class CoreValueService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueService")
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly coreValueGoalSQL As CoreValueGoalSQL
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly gradeService As GradeService
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly coreValueGradeLib As CoreValueGradeLib
    Private ReadOnly evaluationGradeService As EvaluationGradeService
    Private ReadOnly coreValueSQL As CoreValueSQL
    Private ReadOnly assessmentGradeLib As AssessmentGradeLib
    Private ReadOnly notificationService As NotificationService
    Private ReadOnly db As New ApplicationDbContext

    Sub New(db)
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        coreValueGoalSQL = New CoreValueGoalSQL(db)
        assessmentService = New AssessmentService(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        userSQL = New UserSQL(db)
        gradeService = New GradeService(db)
        employeeService = New EmployeeService(db)
        coreValueGradeLib = New CoreValueGradeLib(db)
        evaluationGradeService = New EvaluationGradeService(db)
        coreValueSQL = New CoreValueSQL(db)
        assessmentGradeLib = New AssessmentGradeLib(db)
        notificationService = New NotificationService(db)
    End Sub

    ' [権限チェック]
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim coreValueDb = Await coreValueEvaluationSQL.GetCoreValueDbAsync(id)
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(coreValueDb.年度評価個人設定Id)
        PolicyUtil.CanSameCorp(settingDb.事業所SEQ)
        Return True
    End Function

    ' [get] コアバリュー評価
    Public Async Function GetAndCreateCoreValueAsync(
        id As Integer,
        assessmentEmployeeId As Integer,
        reviewerId As Integer,
        Optional onlyDisplay As Boolean = False
    ) As Task(Of CoreValueEvaluationSheetViewModel)

        ' reviewerIdが自分以外の場合は表示できない
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        If loginUserSEQ <> reviewerId Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        ' コアバリュー評価が作成されていない場合
        ' コアバリュー評価を作成してから処理を進める
        If id <> 0 Then
            ' 権限チェック
            Await Can(id)
        Else
            ' 権限チェック
            Await assessmentService.Can(assessmentEmployeeId)
            Await employeeService.Can(reviewerId)

            ' コアバリューを作成
            Dim c = Await coreValueEvaluationSQL.CreateCoreValueIfNotExistsAsync(assessmentEmployeeId, reviewerId)
            id = c.Id
        End If

        Dim coreValue = Await coreValueEvaluationSQL.GetCoreValueDbAsync(id)
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(coreValue.年度評価個人設定Id)
        Dim progressDb = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(coreValue.年度評価個人設定Id)
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)
        Dim mapId2Employee = Await employeeService.MapEmployeesWithDeletedAsync(settingDb.事業所SEQ)

        Dim Status = GetStatus(
            progressDb.コアバリュー進捗,
            progressDb.コアバリュー評価公開,
            progressDb.コアバリュー評価_1次差戻,
            progressDb.コアバリュー評価_2次差戻
        )
        Dim グレード一覧 = Await gradeService.ListCoreValueOptionsAsync(settingDb.キャリアパスId)
        グレード一覧 = グレード一覧.OrderByDescending(Function(m) m.Value).ToList


        Dim 評価対象者名 = FormatUtil.UserName(settingDb.評価対象者SEQ, mapId2Employee)

        Dim コアバリュー一覧 = Await coreValueEvaluationSQL.ListCoreValueDetailsWithoutEmptyAsync(id)

        ' コアバリュー評価 初期化
        Await coreValueGradeLib.Init(careerPathDb.Id)

        ' コアバリュー最終評価を求める
        Dim コアバリュー最終評価一覧 = New List(Of CoreValueEvaluationFinalViewModel)
        Dim 最終評価 = ""
        If careerPathDb.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            ' コアバリュー最終評価一覧
            コアバリュー最終評価一覧 = Await coreValueEvaluationSQL.ListCoreValueFinalDetailsWithoutEmptyAsync(
                coreValue.年度評価個人設定Id,
                グレード一覧
            )

            ' 最終評価
            Dim finalGrades = New List(Of CoreValueGradeModel)
            For Each finalGrade In コアバリュー最終評価一覧
                finalGrades.Add(New CoreValueGradeModel With {
                    .No = finalGrade.評価No
                })
            Next
            最終評価 = coreValueGradeLib.GetEvaluationGrade(finalGrades).名前

        Else
            ' コアバリュー最終評価一覧
            Dim _360coreValues = Await coreValueEvaluationSQL.ListCoreValue360DetailsWithoutEmptyAsync(assessmentEmployeeId, careerPathDb)
            _360coreValues = _360coreValues
            Dim _360coreValuesGroupByNos = _360coreValues.GroupBy(Function(m) m.コアバリューNo).OrderBy(Function(m) m.Key)

            For Each _360coreValuesGroupByNo In _360coreValuesGroupByNos
                Dim sum = 0
                For Each _360coreValue In _360coreValuesGroupByNo
                    sum += _360coreValue.評価
                Next

                Dim gradeStr = ""
                Dim avgScore As Decimal = 0
                If _360coreValuesGroupByNo.Count <> 0 Then
                    avgScore = sum / _360coreValuesGroupByNo.Count
                    Dim evaluation = coreValueGradeLib.Score2EvaluationGrade(avgScore)
                    gradeStr = evaluation.名前
                End If

                コアバリュー最終評価一覧.Add(New CoreValueEvaluationFinalViewModel With {
                    .コアバリューNo = _360coreValuesGroupByNo.Key,
                    .評価ランク = gradeStr
                 })
            Next

            ' 最終評価
            Dim finalGrades = New List(Of CoreValueGradeModel)
            For Each _360coreValue In _360coreValues
                finalGrades.Add(New CoreValueGradeModel With {
                    .No = _360coreValue.評価
                })
            Next
            最終評価 = coreValueGradeLib.GetEvaluationGrade(finalGrades).名前

        End If

        ' 評価
        Await coreValueGradeLib.Init(careerPathDb.Id)
        Dim grades = New List(Of CoreValueGradeModel)
        For Each c In コアバリュー一覧
            grades.Add(New CoreValueGradeModel With {
                .No = c.評価
            })
        Next
        Dim 評価 = coreValueGradeLib.GetEvaluationGrade(grades).名前

        ' 二次評価者評価完了
        Dim 二次評価者評価完了 = False
        If progressDb.コアバリュー進捗 = CoreValueStatus._08_CheckApprovalEnd02 Then
            二次評価者評価完了 = True
        End If

        Dim coreValuetotals = Await ListCoreValueTotalsAsyncForCoreValueView(
            グレード一覧,
            settingDb,
            careerPathDb,
            mapId2Employee
        )

        'ListGrades
        Dim careerPathId = Await careerPathSQL.GetCareerPathId(assessmentEmployeeId)
        Dim ListGrades = Await evaluationGradeService.ListGradeAsync(careerPathId)

        Dim v = New CoreValueEvaluationSheetViewModel With {
            .コアバリュー評価Id = coreValue.Id,
            .Status = Status,
            .年度 = careerPathDb.年度,
            .年度評価個人設定Id = coreValue.年度評価個人設定Id,
            .CareerPathId = careerPathDb.Id,
            .一次評価者SEQ = settingDb.一次評価者SEQ,
            .二次評価者SEQ = settingDb.二次評価者SEQ,
            .評価対象者SEQ = settingDb.評価対象者SEQ,
            .評価済み = coreValue.評価済み,
            .グレード一覧 = グレード一覧,
            .評価対象者名 = 評価対象者名,
            .コアバリュー一覧 = コアバリュー一覧,
            .コアバリュー他者評価一覧 = coreValuetotals,
            .コアバリュー最終評価一覧 = コアバリュー最終評価一覧,
            .OnlyDisplay = onlyDisplay,
            .評価 = 評価,
            .最終評価 = 最終評価,
            .評価公開 = progressDb.コアバリュー評価公開,
            .差戻中 = progressDb.コアバリュー評価_1次差戻,
            .二次評価者コメント = coreValue.二次評価者コメント,
            .本人コメント = coreValue.本人コメント,
            .差戻コメント = coreValue.一次評価者差戻コメント,
            .二次評価者評価完了 = 二次評価者評価完了,
            .コアバリュー設定 = careerPathDb.コアバリュー設定,
            .コアバリュー = ListGrades.コアバリュー
        }

        Return v
    End Function

    Private Async Function ListCoreValueTotalsAsyncForCoreValueView(
        grades As List(Of SelectListItem),
        settingDb As 年度評価個人設定,
        careerPathDb As キャリアパス,
        mapId2Employee As Dictionary(Of Integer, ApplicationUser)
    ) As Task(Of List(Of CoreValueTotalViewModel))
        ' 評価対象ID一覧
        Dim requiredIdsWithoutSelf As List(Of Integer)
        If careerPathDb.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            requiredIdsWithoutSelf = New List(Of Integer) From {
                settingDb.一次評価者SEQ,
                settingDb.二次評価者SEQ
            }
        Else
            requiredIdsWithoutSelf = Await coreValueEvaluationSQL.ListTotal360RequiredIds(settingDb)
            requiredIdsWithoutSelf = requiredIdsWithoutSelf.FindAll(Function(m) m <> settingDb.評価対象者SEQ)
        End If

        ' コアバリュー目標一覧
        Dim コアバリュー目標一覧 = Await coreValueGoalSQL.ListCoreValueWithoutEmpty(
            careerPathDb.事業所SEQ,
            careerPathDb.年度,
            careerPathDb.評価回数)

        Dim coreValueTotals = Await ListCoreValueTotalsAsync(
            settingDb,
            grades,
            コアバリュー目標一覧,
            requiredIdsWithoutSelf,
            mapId2Employee
        )

        Return coreValueTotals
    End Function

    Private Async Function ListCoreValueTotalsAsync(
        settingDb As 年度評価個人設定,
        grades As List(Of SelectListItem),
        goals As List(Of CoreValueGoalViewModel),
        evaluatorSEQs As List(Of Integer),
        mapId2Employee As Dictionary(Of Integer, ApplicationUser)
    ) As Task(Of List(Of CoreValueTotalViewModel))
        Dim coreValues = Await coreValueEvaluationSQL.ListTotalDetailEvaluation(settingDb.Id, evaluatorSEQs, goals)

        Await coreValueGradeLib.Init(settingDb.キャリアパスId)

        Dim list = New List(Of CoreValueTotalViewModel)
        For Each coreValue In coreValues
            Dim user = userSQL.GetUserDbByUserId(db, coreValue.E.評価者SEQ)
            Dim 評価者名 = FormatUtil.UserName(user)
            Dim 評価一覧 = New List(Of CoreValueTotalScoreViewModel)
            Dim gradeModels = New List(Of CoreValueGradeModel)

            For Each detail In coreValue.Details
                Dim gName = "-"
                Dim gNo = 0
                Dim grade = grades.FirstOrDefault(Function(g) g.Value = detail.評価)
                If grade IsNot Nothing Then
                    gName = grade.Text
                    gNo = grade.Value
                End If

                gradeModels.Add(New CoreValueGradeModel With {
                    .No = gNo
                })

                評価一覧.Add(New CoreValueTotalScoreViewModel With {
                    .No = gNo,
                    .グレード = gName
                })
            Next

            Dim 最終評価 = coreValueGradeLib.GetEvaluationGrade(gradeModels).名前

            Dim v = New CoreValueTotalViewModel With {
                .評価者名 = 評価者名,
                .評価一覧 = 評価一覧,
                .最終評価 = 最終評価,
                .評価済み = coreValue.E.評価済み,
                .UserSEQ = coreValue.E.評価者SEQ
            }

            list.Add(v)
        Next

        Return list
    End Function

    Public Async Function IsLastEvaluatorAsync(loginedUserSEQ As Integer, assessmentEmployeeId As Integer) As Task(Of Boolean)
        ' 権限チェック
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)
        PolicyUtil.CanSameCorp(careerPathDb.事業所SEQ)

        If careerPathDb.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            If loginedUserSEQ = settingDb.評価対象者SEQ Then
                Return True
            End If
        End If

        Dim unevaluatedUserIds = Await List360UnevaluatedUserIds(settingDb)

        If unevaluatedUserIds.Count = 0 Then
            Return True
        End If

        Return False
    End Function

    Private Async Function List360UnevaluatedUserIds(settingDb As 年度評価個人設定) As Task(Of List(Of Integer))
        Dim unevaluatedUserIds = Await coreValueEvaluationSQL.ListTotal360UnevaluatedIds(settingDb)

        Return unevaluatedUserIds
    End Function
    Private Function IsOnlyFirstEvaluator(settingDb As 年度評価個人設定, loginedUserSEQ As Integer)
        If settingDb.一次評価者SEQ = loginedUserSEQ And settingDb.二次評価者SEQ <> loginedUserSEQ Then
            Return True
        End If

        Return False
    End Function

    Private Function IsFirstAndSecondEvaluator(settingDb As 年度評価個人設定, loginedUserSEQ As Integer)
        If settingDb.一次評価者SEQ = loginedUserSEQ And settingDb.二次評価者SEQ = loginedUserSEQ Then
            Return True
        End If

        Return False
    End Function

    Private Function IsSecondEvaluator(settingDb As 年度評価個人設定, loginedUserSEQ As Integer)
        If settingDb.二次評価者SEQ = loginedUserSEQ Then
            Return True
        End If

        Return False
    End Function

    ' [get] コアバリュー評価
    Public Async Function GetCoreValueTotalAsync(
        assessmentEmployeeId As Integer,
        loginedUserSEQ As Integer,
        Optional onlyDisplay As Boolean = False
    ) As Task(Of CoreValueTotalSheetViewModel)
        ' 権限チェック
        Await assessmentService.Can(assessmentEmployeeId)

        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim progressDb = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)

        CheckGrant(careerPathDb, settingDb, loginedUserSEQ)

        Dim mapId2Employee = Await employeeService.MapEmployeesWithDeletedAsync(settingDb.事業所SEQ)

        Dim グレード一覧 = Await gradeService.ListCoreValueOptionsAsync(settingDb.キャリアパスId)
        グレード一覧 = グレード一覧.OrderByDescending(Function(m) m.Value).ToList

        Dim Status = GetStatus(
            progressDb.コアバリュー進捗,
            progressDb.コアバリュー評価公開,
            progressDb.コアバリュー評価_1次差戻,
            progressDb.コアバリュー評価_2次差戻
        )

        Dim 評価対象者名 = FormatUtil.UserName(settingDb.評価対象者SEQ, mapId2Employee)

        ' 評価対象ID一覧
        Dim requiredIds As List(Of Integer)
        If careerPathDb.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            requiredIds = New List(Of Integer) From {
                settingDb.評価対象者SEQ,
                settingDb.一次評価者SEQ,
                settingDb.二次評価者SEQ
            }
        Else
            requiredIds = Await coreValueEvaluationSQL.ListTotal360RequiredIds(settingDb)
        End If

        ' コアバリュー目標一覧
        Dim コアバリュー目標一覧 = Await coreValueGoalSQL.ListCoreValueWithoutEmpty(
            careerPathDb.事業所SEQ,
            careerPathDb.年度,
            careerPathDb.評価回数)

        Dim coreValueTotals = Await ListCoreValueTotalsAsync(
            settingDb,
            グレード一覧,
            コアバリュー目標一覧,
            requiredIds,
            mapId2Employee
        )

        Dim 評価対象者評価 = coreValueTotals.FirstOrDefault(Function(m) m.UserSEQ = settingDb.評価対象者SEQ)
        Dim 評価者評価一覧 = coreValueTotals.FindAll(Function(m) m.UserSEQ <> settingDb.評価対象者SEQ)

        ' コメント
        Dim 一次評価者コメント = ""
        Dim 二次評価者コメント = ""
        Dim 本人コメント = ""
        Try
            Dim 評価対象者コアバリュー = Await coreValueEvaluationSQL.GetCoreValueDbAsync(
                assessmentEmployeeId,
                settingDb.評価対象者SEQ)
            一次評価者コメント = 評価対象者コアバリュー.一次評価者コメント
            二次評価者コメント = 評価対象者コアバリュー.二次評価者コメント
            本人コメント = 評価対象者コアバリュー.本人コメント
        Catch ex As ResourceNotFoundException
            ' 存在しない場合
        End Try

        ' 初期化
        Await coreValueGradeLib.Init(careerPathDb.Id)

        ' 固定評価
        Dim 一次評価者評価 As CoreValueTotalFinalViewModel = Nothing
        Dim 二次評価者評価 As CoreValueTotalFinalViewModel = Nothing
        If careerPathDb.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            If progressDb.コアバリュー進捗 >= CoreValueStatus._06_CheckEnd Then
                Dim firstEvaluator = Await userSQL.GetUserDbAsync(settingDb.一次評価者SEQ)

                ' 一次評価者と二次評価者が同じではない場合に一次評価者を表示する
                If Not settingDb.一次評価者SEQ = settingDb.二次評価者SEQ Then
                    一次評価者評価 = Await coreValueEvaluationSQL.GetFirstCoreValueFinalWithoutEmptyAsync(
                        assessmentEmployeeId,
                        careerPathDb,
                        firstEvaluator,
                        coreValueGradeLib)
                End If

                Dim secondaryEvaluator = Await userSQL.GetUserDbAsync(settingDb.二次評価者SEQ)
                二次評価者評価 = Await coreValueEvaluationSQL.GetSecondCoreValueFinalWithoutEmptyAsync(
                        assessmentEmployeeId,
                        careerPathDb,
                        secondaryEvaluator,
                        coreValueGradeLib)
            End If
        End If

        ' 360度評価の場合 未評価者名一覧
        Dim 未評価者名一覧 = New List(Of String)
        If careerPathDb.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            Dim unevaluatedUserIds = Await List360UnevaluatedUserIds(settingDb)
            For Each unevaluatedUserId In unevaluatedUserIds
                Dim 未評価者名 = FormatUtil.UserName(unevaluatedUserId, mapId2Employee)
                未評価者名一覧.Add(未評価者名)
            Next
        End If

        Dim IsShowApprove1Button = GetIsShowApprove1Button(
            未評価者名一覧.Count,
            loginedUserSEQ,
            progressDb,
            settingDb,
            careerPathDb,
            評価対象者評価
        ) And Not onlyDisplay

        Dim IsShowApprove2Button = GetIsShowApprove2Button(
            未評価者名一覧.Count,
            loginedUserSEQ,
            progressDb,
            settingDb,
            careerPathDb
        ) And Not onlyDisplay

        Dim IsShowOpenButton = GetIsShowOpenButton(
            loginedUserSEQ,
            progressDb,
            settingDb
        ) And Not onlyDisplay

        Dim IsShowSaveFinalGradeButton = GetIsShowSaveFinalGradeButton(
            loginedUserSEQ,
            progressDb,
            settingDb
        ) And Not onlyDisplay

        Dim IsShowRemand1Button = False
        Dim IsShowRemand2Button = False
        Dim 一次評価者評価入力 = False
        Dim 二次評価者評価入力 = False
        If careerPathDb.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            IsShowRemand1Button = IsShowApprove1Button
            IsShowRemand2Button = IsShowApprove2Button
            一次評価者評価入力 = IsShowApprove1Button
            二次評価者評価入力 = IsShowApprove2Button Or IsShowSaveFinalGradeButton
        End If

        'ListGrades
        Dim careerPathId = Await careerPathSQL.GetCareerPathId(assessmentEmployeeId)
        Dim ListGrades = Await evaluationGradeService.ListGradeAsync(careerPathId)

        'Total
        Dim scoreFinalEvaluate As Decimal = 0
        Await assessmentGradeLib.Init(careerPathId)
        Dim listOfTotalEvaluate = New List(Of String)
        For i As Integer = 0 To コアバリュー目標一覧.Count - 1
            Dim gradeOfCriteria As New List(Of CoreValueGradeModel)
            For j As Integer = 0 To 評価者評価一覧.Count - 1
                Dim gradeOfEvaluator As New CoreValueGradeModel()
                gradeOfEvaluator.No = 評価者評価一覧(j).評価一覧(i).No
                gradeOfCriteria.Add(gradeOfEvaluator)
            Next
            Dim totalGrade As Decimal = coreValueGradeLib.GetGradeScore(gradeOfCriteria)
            Dim totalGradeName As String = assessmentGradeLib.Score2GradeName(totalGrade)
            listOfTotalEvaluate.Add(totalGradeName)
            scoreFinalEvaluate += totalGrade
        Next

        Dim finalEvaluate = assessmentGradeLib.Score2GradeName((scoreFinalEvaluate) / (コアバリュー目標一覧.Count))

        Dim v = New CoreValueTotalSheetViewModel With {
            .AssessmentEmployeeId = settingDb.Id,
            .CareerPathId = careerPathDb.Id,
            .Status = Status,
            .評価対象者SEQ = settingDb.評価対象者SEQ,
            .評価対象者名 = 評価対象者名,
            .未評価者名一覧 = 未評価者名一覧,
            .コアバリュー目標一覧 = コアバリュー目標一覧,
            .評価対象者評価 = 評価対象者評価,
            .評価者評価一覧 = 評価者評価一覧,
            .一次評価者評価 = 一次評価者評価,
            .二次評価者評価 = 二次評価者評価,
            .グレード一覧 = グレード一覧,
            .一次評価者コメント = 一次評価者コメント,
            .二次評価者コメント = 二次評価者コメント,
            .本人コメント = 本人コメント,
            .コアバリュー設定 = careerPathDb.コアバリュー設定,
            .評価公開 = progressDb.コアバリュー評価公開,
            .一次評価者評価入力 = 一次評価者評価入力,
            .二次評価者評価入力 = 二次評価者評価入力,
            .Year = careerPathDb.年度,
            .IsShowApprove1Button = IsShowApprove1Button,
            .IsShowApprove2Button = IsShowApprove2Button,
            .IsShowRemand1Button = IsShowRemand1Button,
            .IsShowRemand2Button = IsShowRemand2Button,
            .IsShowOpenButton = IsShowOpenButton,
            .IsShowSaveFinalGradeButton = IsShowSaveFinalGradeButton,
            .IsOnlyFirstEvaluator = IsOnlyFirstEvaluator(settingDb, loginedUserSEQ),
            .OnlyDisplay = onlyDisplay,
            .コアバリュー = ListGrades.コアバリュー,
            .ListTotalCriteria = listOfTotalEvaluate,
            .Final360Evaluate = finalEvaluate
        }

        Return v
    End Function

    Private Sub CheckGrant(careerpathDb As キャリアパス, settingDb As 年度評価個人設定, loginedUserSEQ As Integer)
        If careerpathDb.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            ' 1次評価者と2次評価者のみ許可する
            If Not (settingDb.一次評価者SEQ = loginedUserSEQ Or settingDb.二次評価者SEQ = loginedUserSEQ) Then
                Throw New ErrorPageException("アクセス権限がありません。")
            End If

        ElseIf careerpathDb.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            ' 1次評価者と2次評価者のみ許可する
            If Not (settingDb.二次評価者SEQ = loginedUserSEQ) Then
                Throw New ErrorPageException("アクセス権限がありません。")
            End If
        Else
            Throw New ErrorPageException("アクセス権限がありません。")
        End If
    End Sub

    Private Function GetIsShowApprove1Button(
        unevaluatedCount As Integer,
        userSEQ As Integer,
        progress As 年度評価個人進捗,
        setting As 年度評価個人設定,
        careerPath As キャリアパス,
        評価対象者評価 As CoreValueTotalViewModel
    ) As Boolean
        ' 全員の評価が完了している
        If unevaluatedCount <> 0 Then
            Return False
        End If

        If careerPath.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            If 評価対象者評価 Is Nothing Then
                Return False
            End If

            If progress.コアバリュー評価_1次差戻 Then
                Return False
            End If

            If IsOnlyFirstEvaluator(setting, userSEQ) Then
                If progress.コアバリュー進捗 = CoreValueStatus._06_CheckEnd Then
                    Return True
                End If
            End If
        End If

        Return False

    End Function
    Private Function GetIsShowApprove2Button(
        unevaluatedCount As Integer,
        userSEQ As Integer,
        progress As 年度評価個人進捗,
        setting As 年度評価個人設定,
        careerPath As キャリアパス
    ) As Boolean
        ' 全員の評価が完了している
        If unevaluatedCount <> 0 Then
            Return False
        End If

        If careerPath.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            If progress.コアバリュー評価_1次差戻 Then
                Return False
            End If

            If progress.コアバリュー評価_2次差戻 Then
                Return False
            End If

            If IsOnlyFirstEvaluator(setting, userSEQ) Then
                Return False

            ElseIf IsFirstAndSecondEvaluator(setting, userSEQ) Then
                If progress.コアバリュー進捗 = CoreValueStatus._06_CheckEnd Or
                    progress.コアバリュー進捗 = CoreValueStatus._07_CheckApprovalEnd01 Then
                    Return True
                End If

            ElseIf IsSecondEvaluator(setting, userSEQ) Then
                If progress.コアバリュー進捗 = CoreValueStatus._07_CheckApprovalEnd01 Then
                    Return True
                End If
            End If

        ElseIf careerPath.コアバリュー設定 = G.EVALUATION_TYPE_360 Then

            If IsOnlyFirstEvaluator(setting, userSEQ) Then
                Return False

            ElseIf IsSecondEvaluator(setting, userSEQ) Then
                If progress.コアバリュー進捗 = CoreValueStatus._06_CheckEnd Or
                    progress.コアバリュー進捗 = CoreValueStatus._07_CheckApprovalEnd01 Then
                    Return True
                End If

            End If
        End If

        Return False

    End Function

    Private Function GetIsShowOpenButton(
        userSEQ As Integer,
        progress As 年度評価個人進捗,
        setting As 年度評価個人設定
    ) As Boolean
        If progress.コアバリュー評価公開 Then
            Return False
        End If

        If userSEQ = setting.一次評価者SEQ Or userSEQ = setting.二次評価者SEQ Then
            If progress.コアバリュー進捗 >= CoreValueStatus._08_CheckApprovalEnd02 Then
                Return True
            End If
        End If

        Return False
    End Function

    Private Function GetIsShowSaveFinalGradeButton(
        userSEQ As Integer,
        progress As 年度評価個人進捗,
        setting As 年度評価個人設定
    ) As Boolean
        If progress.コアバリュー評価公開 Then
            Return False
        End If

        If userSEQ = setting.二次評価者SEQ Then
            If progress.コアバリュー進捗 = CoreValueStatus._08_CheckApprovalEnd02 Then
                Return True
            End If
        End If

        Return False
    End Function

    ' [get] コアバリュー評価
    Public Async Function GetCoreValueListAsync(corpSEQ As Integer, year As Integer?, loginUserSEQ As Integer, careerPathId As Integer?, status As Integer?) As Task(Of CoreValueEvaluatorSheetViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)
        ' 年度を求める
        If year Is Nothing Then
            Dim user = Await userSQL.GetUserDbAsync(loginUserSEQ)
            Dim 評価キャリアパスId = user.評価キャリアパスId
            If 評価キャリアパスId Is Nothing Then
                year = Now.Year
            Else
                year = (Await careerPathSQL.GetCareerPathDbAsync(評価キャリアパスId)).年度
            End If
        End If

        If status Is Nothing Then
            status = 7
        End If

        ' 評価対象者名
        Dim mapId2Employee = Await employeeService.MapEmployeesWithDeletedAsync(corpSEQ)
        Dim 年度一覧 = Await careerPathSQL.ListCareerPathYearOptionsAsync(corpSEQ)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(corpSEQ, year)
        If careerPathId Is Nothing Then
            careerPathId = キャリアパス一覧(0).Value
        End If
        Dim ListGrades = Await evaluationGradeService.ListGradeAsync(careerPathId)
        Dim 評価者一覧 = Await coreValueEvaluationSQL.ListTotalEvaluators(corpSEQ, year, loginUserSEQ, careerPathId, mapId2Employee)

        Dim coreValueSheet = New CoreValueEvaluationSheetViewModel
        Dim ListCoreValueSheet = New List(Of CoreValueEvaluationSheetViewModel)
        If status = 7 Then
            For i As Integer = 0 To 評価者一覧.Count - 1
                coreValueSheet = Await GetAndCreateCoreValueAsync(評価者一覧(i).CoreValueId, 評価者一覧(i).AssessmentEmployeeId, loginUserSEQ)
                ListCoreValueSheet.Add(coreValueSheet)
                Dim isReviewed As Boolean = coreValueSheet.評価済み
                If isReviewed = True Then
                    ListCoreValueSheet(i).評価対象者名 = String.Format("{0} <br /> {1}", 評価者一覧(i).評価者名, "※評価済み")
                End If
            Next
        ElseIf status = 6 Then
            Dim NumRatedEmployee As Integer = 0
            For i As Integer = 0 To 評価者一覧.Count - 1
                coreValueSheet = Await GetAndCreateCoreValueAsync(評価者一覧(i).CoreValueId, 評価者一覧(i).AssessmentEmployeeId, loginUserSEQ)
                Dim isReviewed As Boolean = coreValueSheet.評価済み
                If isReviewed = True Then
                    ListCoreValueSheet.Add(coreValueSheet)
                    ListCoreValueSheet(NumRatedEmployee).評価対象者名 = String.Format("{0} <br /> {1}", 評価者一覧(i).評価者名, "※評価済み")
                    NumRatedEmployee += 1
                End If
            Next
        ElseIf status = 5 Then
            For i As Integer = 0 To 評価者一覧.Count - 1
                coreValueSheet = Await GetAndCreateCoreValueAsync(評価者一覧(i).CoreValueId, 評価者一覧(i).AssessmentEmployeeId, loginUserSEQ)
                Dim isReviewed As Boolean = coreValueSheet.評価済み
                If isReviewed = False Then
                    ListCoreValueSheet.Add(coreValueSheet)
                End If
            Next
        End If

        Dim v = New CoreValueEvaluatorSheetViewModel With {
        .Year = year,
        .ReviewerId = loginUserSEQ,
        .年度一覧 = 年度一覧,
        .評価者一覧 = 評価者一覧,
        .CareerPathId = careerPathId,
        .コアバリュー = ListGrades.コアバリュー,
        .キャリアパス一覧 = キャリアパス一覧,
        .Status = status,
        .ListCoreValueSheet = ListCoreValueSheet
    }
        Return v
    End Function
    Public Async Function GetAssessmentProgress(assessmentEmployeeId As Integer) As Task(Of Integer)
        Dim reviewed = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        If reviewed.コアバリュー進捗 >= CoreValueStatus._06_CheckEnd Then
            Return True
        End If
        Return False
    End Function
    ' [create] コアバリュー評価
    Public Async Function CreateCoreValueIfNotExistsAsync(assessmentEmployeeId As Integer, evaluatorId As Integer) As Task(Of コアバリュー評価)
        Dim coreValue = Await coreValueEvaluationSQL.CreateCoreValueIfNotExistsAsync(assessmentEmployeeId, evaluatorId)
        Return coreValue
    End Function

    ' [delete] コアバリュー
    Public Async Function DeleteCoreValueAsync(id As Integer) As Task
        Await coreValueEvaluationSQL.DeleteCoreValueAsync(id)
    End Function

    Public Function GetStatus(progressDb As 年度評価個人進捗) As Integer
        Dim status = GetStatus(
            progressDb.コアバリュー進捗,
            progressDb.コアバリュー評価公開,
            progressDb.コアバリュー評価_1次差戻,
            progressDb.コアバリュー評価_2次差戻
        )
        Return status
    End Function

    Private Function GetStatus(
        progress As Integer,
        isOpen As Boolean,
        firstRemand As Boolean,
        secondRemand As Boolean
    ) As Integer
        Dim status = G.COREVALUE_STATUS_00_INIT

        If isOpen Then
            status = G.COREVALUE_STATUS_10_ASSESSMENT_OPEN

        ElseIf progress = CoreValueStatus._05_Check Then
            status = G.COREVALUE_STATUS_05_CHECK
            If firstRemand Then
                status = G.COREVALUE_STATUS_05_CHECK_REMAND
            End If

        ElseIf progress = CoreValueStatus._06_CheckEnd Then
            status = G.COREVALUE_STATUS_06_CHECK_END
            If secondRemand Then
                status = G.COREVALUE_STATUS_06_CHECK_END_REMAND
            End If

        ElseIf progress = CoreValueStatus._07_CheckApprovalEnd01 Then
            status = G.COREVALUE_STATUS_07_CHECK_APPROVAL_END01

        ElseIf progress = CoreValueStatus._08_CheckApprovalEnd02 Then
            status = G.COREVALUE_STATUS_08_CHECK_APPROVAL_END02

        ElseIf progress = CoreValueStatus._09_AssessmentEnd Then
            status = G.COREVALUE_STATUS_09_ASSESSMENT_END

        End If

        Return status
    End Function
    ' [update] 通知
    Public Async Function RevertedReviewedlAsync(assessmentEmployeeId As Integer, reviewedEmployeeId As Integer) As Task
        ' 権限チェック
        Await assessmentService.Can(assessmentEmployeeId)
        Await coreValueSQL.RevertedReviewed(assessmentEmployeeId, reviewedEmployeeId)

        Await notificationService.CoreValue360SendBackAsync(assessmentEmployeeId, reviewedEmployeeId)
    End Function
End Class