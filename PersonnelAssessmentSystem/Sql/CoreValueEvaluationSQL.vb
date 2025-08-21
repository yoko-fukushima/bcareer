Imports System.Data.Entity
Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Transactions

Public Class CoreValueEvaluationSQL

    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueEvaluationSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly coreValueGoalSQL As CoreValueGoalSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL

    Sub New(db)
        Me.db = db
        coreValueGoalSQL = New CoreValueGoalSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
    End Sub

    Public Class CoreValueListTmpViewModel
        Public Property UserSEQ As Integer
        Public Property AssessmentEmployeeId As Integer
        Public Property 年度 As Integer
        Public Property タイトル As String
        Public Property 評価 As Integer
        Public Property コアバリューNo As Integer
    End Class

    ' [get] コアバリュー評価 DB
    Public Async Function GetCoreValueDbAsync(id As Integer) As Task(Of コアバリュー評価)
        Dim coreValue = Await db.コアバリュー評価.FirstOrDefaultAsync(Function(m) m.Id = id)

        If coreValue Is Nothing Then
            Throw New ResourceNotFoundException("コアバリュー目標が存在しません。")
        End If

        Return coreValue
    End Function

    ' [get] コアバリュー評価 DB
    Public Async Function GetCoreValueDbAsync(assessmentEmployeeId As Integer, userSEQ As Integer) As Task(Of コアバリュー評価)
        Dim query = From e In db.コアバリュー評価
                    Where e.年度評価個人設定Id = assessmentEmployeeId
                    Where e.評価者SEQ = userSEQ
        Dim coreValue = Await query.FirstOrDefaultAsync

        If coreValue Is Nothing Then
            Throw New ResourceNotFoundException("コアバリュー目標が存在しません。")
        End If

        Return coreValue
    End Function

    Public Async Function ListOrCreateCoreValueTotalIfNotExistsAsync(assessmentEmployeeId As Integer) As Task(Of List(Of コアバリュー最終評価詳細))
        Dim coreValues = Await db.コアバリュー最終評価詳細.
            Where(Function(m) m.年度評価個人設定Id = assessmentEmployeeId).ToListAsync

        If coreValues.Count = 0 Then
            Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
                For i As Integer = 1 To G.MAX_COREVALUE_COUNT
                    ' コアバリュー評価
                    Dim final = db.コアバリュー最終評価詳細.Add(New コアバリュー最終評価詳細 With {
                        .年度評価個人設定Id = assessmentEmployeeId,
                        .一次評価者評価 = 1,
                        .二次評価者評価 = 1,
                        .コアバリューNo = i
                    })
                    coreValues.Add(final)
                Next

                Await db.SaveChangesAsync()

                ' コミット
                transaction.Complete()
            End Using
        End If

        Return coreValues
    End Function

    ' [list] コアバリュー評価 DB
    Public Async Function ListCoreValueDetailsDbAsync(id As Integer) As Task(Of List(Of コアバリュー評価詳細))
        Dim details = Await (From coreValues In db.コアバリュー評価詳細
                             Where coreValues.コアバリュー評価Id = id
                             Order By coreValues.コアバリューNo).ToListAsync()

        Return details
    End Function

    ' [list] コアバリュー評価
    Public Async Function ListCoreValue360DetailsWithoutEmptyAsync(
        assessmentEmployeeId As Integer, c As キャリアパス
    ) As Task(Of List(Of コアバリュー評価詳細))
        Dim q = From a In db.コアバリュー360評価者
                Where a.年度評価個人設定Id = assessmentEmployeeId
                Select a.評価者SEQ
        Dim ids = Await q.ToListAsync

        Dim query = From detail In db.コアバリュー評価詳細
                    Join corevalue In db.コアバリュー評価 On detail.コアバリュー評価Id Equals corevalue.Id
                    Where corevalue.年度評価個人設定Id = assessmentEmployeeId
                    Where ids.Contains(corevalue.評価者SEQ)
                    Select detail
        Dim list = Await query.ToListAsync

        Dim coreValues = Await coreValueGoalSQL.ListCoreValueWithoutEmpty(c.事業所SEQ, c.年度, c.評価回数)
        Dim mapCode2CoreValue = New Dictionary(Of Integer, CoreValueGoalViewModel)
        For Each coreValue In coreValues
            mapCode2CoreValue(coreValue.コアバリューNo) = coreValue
        Next

        Dim v = New List(Of コアバリュー評価詳細)
        For Each item In list
            If mapCode2CoreValue.ContainsKeyNullable(item.コアバリューNo) Then
                v.Add(item)
            End If
        Next

        Return v
    End Function

    ' [list] コアバリュー最終評価 一次評価者
    Public Async Function GetFirstCoreValueFinalWithoutEmptyAsync(
        assessmentEmployeeId As Integer,
        c As キャリアパス,
        firstEvaluator As ApplicationUser,
        coreValueGradeLib As CoreValueGradeLib
    ) As Task(Of CoreValueTotalFinalViewModel)
        Dim coreValues = Await coreValueGoalSQL.ListCoreValueWithoutEmpty(c.事業所SEQ, c.年度, c.評価回数)
        Dim mapCode2CoreValue = New Dictionary(Of Integer, CoreValueGoalViewModel)
        For Each coreValue In coreValues
            mapCode2CoreValue(coreValue.コアバリューNo) = coreValue
        Next

        Dim coreValueFinals = Await ListOrCreateCoreValueTotalIfNotExistsAsync(assessmentEmployeeId)

        Dim list = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim grades = New List(Of CoreValueGradeModel)
        For Each item In coreValueFinals

            If Not mapCode2CoreValue.ContainsKeyNullable(item.コアバリューNo) Then
                Continue For
            End If

            Dim coreValue = mapCode2CoreValue(item.コアバリューNo)
            If String.IsNullOrWhiteSpace(coreValue.タイトル) Then
                Continue For
            End If

            list.Add(New CoreValuelTotaFinallScoreViewModel With {
                .No = item.コアバリューNo,
                .評価 = item.一次評価者評価
            })

            grades.Add(New CoreValueGradeModel With {
                .No = item.一次評価者評価
            })
        Next

        Dim name = FormatUtil.UserName(firstEvaluator)

        Dim grade = coreValueGradeLib.GetEvaluationGrade(grades)

        Dim v = New CoreValueTotalFinalViewModel With {
            .評価一覧 = list,
            .UserSEQ = firstEvaluator.Id,
            .評価者名 = name,
            .最終評価 = grade.名前
        }

        Return v
    End Function


    ' [list] コアバリュー最終評価 二次評価者
    Public Async Function GetSecondCoreValueFinalWithoutEmptyAsync(
        assessmentEmployeeId As Integer,
        c As キャリアパス,
        secondaryEvaluator As ApplicationUser,
        coreValueGradeLib As CoreValueGradeLib
    ) As Task(Of CoreValueTotalFinalViewModel)
        Dim coreValues = Await coreValueGoalSQL.ListCoreValueWithoutEmpty(c.事業所SEQ, c.年度, c.評価回数)
        Dim mapCode2CoreValue = New Dictionary(Of Integer, CoreValueGoalViewModel)
        For Each coreValue In coreValues
            mapCode2CoreValue(coreValue.コアバリューNo) = coreValue
        Next

        Dim coreValueFinals = Await ListOrCreateCoreValueTotalIfNotExistsAsync(assessmentEmployeeId)

        Dim list = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim grades = New List(Of CoreValueGradeModel)
        For Each item In coreValueFinals

            If Not mapCode2CoreValue.ContainsKeyNullable(item.コアバリューNo) Then
                Continue For
            End If

            Dim coreValue = mapCode2CoreValue(item.コアバリューNo)
            If String.IsNullOrWhiteSpace(coreValue.タイトル) Then
                Continue For
            End If

            list.Add(New CoreValuelTotaFinallScoreViewModel With {
                .No = item.コアバリューNo,
                .評価 = item.二次評価者評価
            })

            grades.Add(New CoreValueGradeModel With {
                .No = item.二次評価者評価
            })
        Next

        Dim name = FormatUtil.UserName(secondaryEvaluator)

        Dim grade = coreValueGradeLib.GetEvaluationGrade(grades)

        Dim v = New CoreValueTotalFinalViewModel With {
            .評価一覧 = list,
            .UserSEQ = secondaryEvaluator.Id,
            .評価者名 = name,
            .最終評価 = grade.名前
        }

        Return v

    End Function

    ' コアバリュー評価 一覧
    Public Async Function ListCoreValues(corpSEQ As Integer, year As Integer, reviewerId As Integer) As Task(Of List(Of コアバリュー評価))
        Dim careerQuery = careerPathSQL.QueryListCareerPaths(corpSEQ, year)

        Dim query = From e In db.コアバリュー評価
                    Join a In db.年度評価個人設定 On e.年度評価個人設定Id Equals a.Id
                    Join c In careerQuery On a.キャリアパスId Equals c.Id
                    Where e.評価者SEQ = reviewerId
                    Select e

        Dim coreValues = Await query.ToListAsync

        Return coreValues
    End Function

    ' コアバリュー評価 一覧
    Public Async Function ListCoreValues(assessmentEmployeeId As Integer) As Task(Of List(Of コアバリュー評価))
        Dim query = From e In db.コアバリュー評価
                    Where e.年度評価個人設定Id = assessmentEmployeeId

        Dim coreValues = Await query.ToListAsync

        Return coreValues
    End Function

    ' [list] コアバリュー最終評価
    Public Async Function ListCoreValueFinalDetailsWithoutEmptyAsync(
        assessmentEmployeeId As Integer
     ) As Task(Of List(Of コアバリュー最終評価詳細))
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)

        Dim coreValueGoalDb = Await coreValueGoalSQL.GetCoreValueDbAsync(
            careerPathDb.事業所SEQ,
            careerPathDb.年度,
            careerPathDb.評価回数
        )

        ' コアバリュー目標の辞書を作成する
        Dim mapId2CoreValue = New Dictionary(Of Integer, CoreValueGoalViewModel)
        Dim coreValueGoalDetails = Await coreValueGoalSQL.ListCoreValueDetailsViewAsync(coreValueGoalDb.Id)
        For Each detail In coreValueGoalDetails
            mapId2CoreValue(detail.コアバリューNo) = detail
        Next

        ' コアバリュー目標を格納する
        ' コアバリュー目標のタイトルが空の場合は評価の対象外のため無視する
        Dim detailDbs = Await ListOrCreateCoreValueTotalIfNotExistsAsync(assessmentEmployeeId)
        Dim list = New List(Of コアバリュー最終評価詳細)
        For Each detailDb In detailDbs
            If Not mapId2CoreValue.ContainsKeyNullable(detailDb.コアバリューNo) Then
                Continue For
            End If

            Dim c = mapId2CoreValue(detailDb.コアバリューNo)

            If String.IsNullOrWhiteSpace(c.タイトル) Then
                Continue For
            End If

            list.Add(detailDb)
        Next

        Return list
    End Function

    ' [list] コアバリュー最終評価
    Public Async Function ListCoreValueFinalDetailsWithoutEmptyAsync(
        assessmentEmployeeId As Integer,
        グレード一覧 As List(Of SelectListItem)
     ) As Task(Of List(Of CoreValueEvaluationFinalViewModel))

        ' コアバリュー目標を格納する
        Dim detailDbs = Await ListCoreValueFinalDetailsWithoutEmptyAsync(assessmentEmployeeId)
        Dim list = New List(Of CoreValueEvaluationFinalViewModel)
        For Each detailDb In detailDbs
            Dim グレード = グレード一覧.FirstOrDefault(Function(a) a.Value = detailDb.二次評価者評価)
            list.Add(New CoreValueEvaluationFinalViewModel With {
                .コアバリューNo = detailDb.コアバリューNo,
                .評価No = グレード.Value,
                .評価ランク = グレード.Text
            })
        Next

        Return list
    End Function

    ' [list] コアバリュー評価
    Public Async Function ListCoreValueDetailsWithoutEmptyAsync(id As Integer) As Task(Of List(Of CoreValueEvaluationViewModel))
        Dim coreValueDb = Await GetCoreValueDbAsync(id)
        Dim detailDbs = Await ListCoreValueDetailsDbAsync(id)

        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(coreValueDb.年度評価個人設定Id)
        Dim careerPathDb = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)

        Dim coreValueGoalDb = Await coreValueGoalSQL.GetCoreValueDbAsync(
            careerPathDb.事業所SEQ,
            careerPathDb.年度,
            careerPathDb.評価回数
        )

        ' コアバリュー目標の辞書を作成する
        Dim mapId2CoreValue = New Dictionary(Of Integer, CoreValueGoalViewModel)
        Dim coreValueGoalDetails = Await coreValueGoalSQL.ListCoreValueDetailsViewAsync(coreValueGoalDb.Id)
        For Each detail In coreValueGoalDetails
            mapId2CoreValue(detail.コアバリューNo) = detail
        Next

        ' コアバリュー目標を格納する
        ' コアバリュー目標のタイトルが空の場合は評価の対象外のため無視する
        Dim list = New List(Of CoreValueEvaluationViewModel)
        For Each detailDb In detailDbs
            If Not mapId2CoreValue.ContainsKeyNullable(detailDb.コアバリューNo) Then
                Continue For
            End If

            Dim コアバリュー目標 = mapId2CoreValue(detailDb.コアバリューNo)

            If String.IsNullOrWhiteSpace(コアバリュー目標.タイトル) Then
                Continue For
            End If

            list.Add(New CoreValueEvaluationViewModel With {
                .No = detailDb.コアバリューNo,
                .評価 = detailDb.評価,
                .コアバリュー目標 = コアバリュー目標
            })
        Next

        Return list
    End Function

    ' [create] コアバリュー評価
    Public Async Function CreateCoreValueIfNotExistsAsync(annualEvaluationId As Integer, evaluatorId As Integer) As Task(Of コアバリュー評価)
        Dim c = db.コアバリュー評価.
            Where(Function(m) m.年度評価個人設定Id = annualEvaluationId).
            Where(Function(m) m.評価者SEQ = evaluatorId)

        Dim evaluation = Await c.FirstOrDefaultAsync
        If evaluation IsNot Nothing Then
            Return evaluation
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)

            ' コアバリュー評価
            Dim coreValue = db.コアバリュー評価.Add(New コアバリュー評価 With {
                .年度評価個人設定Id = annualEvaluationId,
                .評価者SEQ = evaluatorId,
                .評価済み = False,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })

            Await db.SaveChangesAsync()

            ' コアバリュー評価詳細
            Await CreateCoreValueDetailsAsync(coreValue.Id)

            ' コミット
            transaction.Complete()

            Return coreValue
        End Using
    End Function

    ' [create] コアバリュー評価詳細
    Private Async Function CreateCoreValueDetailsAsync(coreValueGoalId As Integer) As Task
        For i As Integer = 1 To G.MAX_COREVALUE_COUNT
            db.コアバリュー評価詳細.Add(New コアバリュー評価詳細 With {
                .コアバリューNo = i,
                .コアバリュー評価Id = coreValueGoalId,
                .評価 = 1
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー
    Public Async Function UpdateCoreValueAsync(viewModel As CoreValueEvaluationSheetViewModel) As Task
        ' コアバリュー目標詳細を更新
        ' - Noとコアバリューの辞書を作成
        Dim mapNo2CoreValue = New Dictionary(Of Integer, CoreValueEvaluationViewModel)
        For Each detail In viewModel.コアバリュー一覧
            mapNo2CoreValue(detail.コアバリュー目標.コアバリューNo) = detail
        Next

        ' - コアバリューを更新
        Dim detailsDb = Await ListCoreValueDetailsDbAsync(viewModel.コアバリュー評価Id)
        For Each detailDb In detailsDb
            If mapNo2CoreValue.ContainsKey(detailDb.コアバリューNo) Then
                Dim d = mapNo2CoreValue(detailDb.コアバリューNo)
                detailDb.評価 = d.評価
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー最終
    Public Async Function UpdateCoreValueFirstTotalFinalAsync(
        assessmentEmployeeId As Integer,
        list As List(Of CoreValuelTotaFinallScoreViewModel)
    ) As Task
        ' コアバリュー目標詳細を更新
        ' - Noとコアバリューの辞書を作成
        Dim mapNo2CoreValue = New Dictionary(Of Integer, CoreValuelTotaFinallScoreViewModel)
        For Each detail In list
            mapNo2CoreValue(detail.No) = detail
        Next

        ' - コアバリューを更新
        Dim detailDbs = Await ListOrCreateCoreValueTotalIfNotExistsAsync(assessmentEmployeeId)
        For Each detailDb In detailDbs
            If mapNo2CoreValue.ContainsKey(detailDb.コアバリューNo) Then
                Dim d = mapNo2CoreValue(detailDb.コアバリューNo)
                detailDb.一次評価者評価 = d.評価
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー最終
    Public Async Function UpdateCoreValueSecondTotalFinalAsync(
        assessmentEmployeeId As Integer,
        list As List(Of CoreValuelTotaFinallScoreViewModel)
    ) As Task
        ' コアバリュー目標詳細を更新
        ' - Noとコアバリューの辞書を作成
        Dim mapNo2CoreValue = New Dictionary(Of Integer, CoreValuelTotaFinallScoreViewModel)
        For Each detail In list
            mapNo2CoreValue(detail.No) = detail
        Next

        ' - コアバリューを更新
        Dim detailDbs = Await ListOrCreateCoreValueTotalIfNotExistsAsync(assessmentEmployeeId)
        For Each detailDb In detailDbs
            If mapNo2CoreValue.ContainsKey(detailDb.コアバリューNo) Then
                Dim d = mapNo2CoreValue(detailDb.コアバリューNo)
                detailDb.二次評価者評価 = d.評価
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー コメント
    Public Async Function UpdateCoreValueFirstEvaluatorCommentAsync(
        assessimentEmployeeId As Integer,
        comment As String
    ) As Task
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessimentEmployeeId)
        Dim coreValue = Await GetCoreValueDbAsync(assessimentEmployeeId, settingDb.評価対象者SEQ)
        coreValue.一次評価者コメント = comment
        coreValue.更新者Id = ModelUpdateUtil.GetUserID
        coreValue.更新日時 = ModelUpdateUtil.GetNowTime

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー コメント
    Public Async Function UpdateCoreValueSecondEvaluatorCommentAsync(
        assessimentEmployeeId As Integer,
        comment As String
    ) As Task
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessimentEmployeeId)
        Dim coreValue = Await GetCoreValueDbAsync(assessimentEmployeeId, settingDb.評価対象者SEQ)
        coreValue.二次評価者コメント = comment
        coreValue.更新者Id = ModelUpdateUtil.GetUserID
        coreValue.更新日時 = ModelUpdateUtil.GetNowTime

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー 差戻
    Public Async Function UpdateFirstCoreValueRemandAsync(
        assessimentEmployeeId As Integer,
        評価対象者SEQ As Integer,
        comment As String
    ) As Task
        Dim coreValue = Await GetCoreValueDbAsync(assessimentEmployeeId, 評価対象者SEQ)
        coreValue.一次評価者差戻コメント = comment
        coreValue.更新者Id = ModelUpdateUtil.GetUserID
        coreValue.更新日時 = ModelUpdateUtil.GetNowTime

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー 差戻
    Public Async Function UpdateSecondCoreValueRemandAsync(
        assessimentEmployeeId As Integer,
        評価対象者SEQ As Integer,
        comment As String
    ) As Task
        Dim coreValue = Await GetCoreValueDbAsync(assessimentEmployeeId, 評価対象者SEQ)
        coreValue.二次評価者差戻コメント = comment
        coreValue.更新者Id = ModelUpdateUtil.GetUserID
        coreValue.更新日時 = ModelUpdateUtil.GetNowTime

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コアバリュー
    Public Async Function DeleteCoreValueAsync(id As Integer) As Task
        ' コアバリュー評価詳細を削除
        Dim detailsDb = Await ListCoreValueDetailsDbAsync(id)
        For Each detail In detailsDb
            db.コアバリュー評価詳細.Remove(detail)
        Next

        ' コアバリュー評価を削除
        Dim coreValueDb = Await GetCoreValueDbAsync(id)
        db.コアバリュー評価.Remove(coreValueDb)

        Await db.SaveChangesAsync()
    End Function

    Private Async Function ListCoreValueFinalDetailsDbAsync(
        assessmentEmployeeId As Integer
    ) As Task(Of List(Of コアバリュー最終評価詳細))
        Dim detailsDb = Await db.コアバリュー最終評価詳細.Where(Function(m) m.年度評価個人設定Id = assessmentEmployeeId).ToListAsync
        Return detailsDb
    End Function

    ' [delete] コアバリュー最終
    Private Async Function DeleteCoreValueFinalAsync(assessmentEmployeeId As Integer) As Task
        ' コアバリュー評価詳細を削除
        Dim detailsDb = Await ListCoreValueFinalDetailsDbAsync(assessmentEmployeeId)
        For Each detail In detailsDb
            db.コアバリュー最終評価詳細.Remove(detail)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コアバリュー全て
    Public Async Function DeleteCoreValueAllAsync(assessmentEmployeeId As Integer) As Task
        Dim coreValues = Await ListCoreValues(assessmentEmployeeId)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            For Each coreValue In coreValues
                Await DeleteCoreValueAsync(coreValue.Id)
            Next

            Await DeleteCoreValueFinalAsync(assessmentEmployeeId)

            ' コミットする
            transaction.Complete()
        End Using
    End Function

    Public Class CoreValueEvaluationModel
        Public Property E As コアバリュー評価
        Public Property Details As List(Of コアバリュー評価詳細)
    End Class

    ' [get] コアバリュー評価詳細
    Public Async Function ListTotalDetailEvaluation(
        assessmentEmployeeId As Integer,
        userSEQs As List(Of Integer),
        goals As List(Of CoreValueGoalViewModel)
    ) As Task(Of List(Of CoreValueEvaluationModel))
        '
        ' コアバリュー目標 - コアバリュー目標詳細
        '

        ' - 目標のコアバリューNoを求める
        Dim goalNos = goals.Select(Function(m) m.コアバリューNo).ToList

        ' - 年度評価個人設定をキーに持つコアバリュー評価を求める
        Dim coreValuesQuery = From e In db.コアバリュー評価
                              Where e.年度評価個人設定Id = assessmentEmployeeId
                              Where userSEQs.Contains(e.評価者SEQ)
        Dim coreValues = Await coreValuesQuery.ToListAsync
        Dim coreValueIds = coreValues.Select(Function(m) m.Id).ToList

        ' - 年度評価個人設定をキーに持つコアバリュー評価詳細を求める
        Dim detailsQuery = From d In db.コアバリュー評価詳細
                           Where coreValueIds.Contains(d.コアバリュー評価Id)
                           Where goalNos.Contains(d.コアバリューNo)
        Dim details = Await detailsQuery.ToListAsync
        Dim groupId2Details = details.GroupBy(Function(m) m.コアバリュー評価Id)

        Dim list = New List(Of CoreValueEvaluationModel)
        For Each coreValue In coreValues
            Dim detail = groupId2Details.FirstOrDefault(Function(m) m.Key = coreValue.Id)
            If detail Is Nothing Then
                Continue For
            End If
            list.Add(New CoreValueEvaluationModel With {
                .E = coreValue,
                .Details = detail.ToList
            })
        Next

        Return list
    End Function

    ' 評価者ID 360度評価
    Public Async Function ListTotal360RequiredIds(settingDb As 年度評価個人設定) As Task(Of List(Of Integer))
        Dim requiredIdsQuery = From a In db.コアバリュー360評価者
                               Where a.年度評価個人設定Id = settingDb.Id
                               Select a.評価者SEQ

        Dim requiredIds = Await requiredIdsQuery.ToListAsync
        requiredIds.Add(settingDb.評価対象者SEQ)
        Return requiredIds
    End Function

    ' 未評価者ID
    Private Async Function ListTotalUnevaluatedIds(assessmentEmployeeId As Integer, requiredids As List(Of Integer)) As Task(Of List(Of Integer))
        Dim evaluatedIdsQuery = From b In db.コアバリュー評価
                                Where b.年度評価個人設定Id = assessmentEmployeeId
                                Where b.評価済み = True
                                Select b.評価者SEQ
        Dim evaluatedIds = Await evaluatedIdsQuery.ToListAsync

        Dim unevaluatedIds = New List(Of Integer)
        For Each requiredId In requiredids
            If Not evaluatedIds.Contains(requiredId) Then
                unevaluatedIds.Add(requiredId)
            End If
        Next

        Return unevaluatedIds
    End Function

    ' 未評価者ID 360度評価
    Public Async Function ListTotal360UnevaluatedIds(settingDb As 年度評価個人設定) As Task(Of List(Of Integer))
        Dim requiredIds = Await ListTotal360RequiredIds(settingDb)
        Dim unevaluatedIds = Await ListTotalUnevaluatedIds(settingDb.Id, requiredIds)
        Return unevaluatedIds
    End Function

    ' 評価者 360
    Private Async Function ListTotal360Evaluators(loginUserSEQ As Integer, corpSEQ As Integer, year As Integer, careerPathId As Integer?) As Task(Of List(Of 年度評価個人設定))
        Dim subCareerQuery = careerPathSQL.QueryListCareerPaths(corpSEQ, year).
            Where(Function(m) m.コアバリュー評価フラグ = True).
            Where(Function(m) m.コアバリュー設定 = G.EVALUATION_TYPE_360)

        Dim query = From a In db.年度評価個人設定
                    Join career In subCareerQuery On career.Id Equals a.キャリアパスId
                    Join c360 In db.コアバリュー360評価者 On c360.年度評価個人設定Id Equals a.Id
                    Join progress In db.年度評価個人進捗 On progress.年度評価個人設定Id Equals a.Id
                    Where c360.評価者SEQ = loginUserSEQ AndAlso a.キャリアパスId = careerPathId
        Dim listData = New List(Of 年度評価個人設定)
        listData = Await query.Where(Function(m) m.progress.コアバリュー進捗 <= CoreValueStatus._07_CheckApprovalEnd01).Select(Function(m) m.a).ToListAsync()
        Return listData
    End Function

    ' 評価者
    Public Async Function ListTotalEvaluators(corpSEQ As Integer, year As Integer, loginUserSEQ As Integer, careerPathId As Integer?, mapId2User As Dictionary(Of Integer, ApplicationUser)) As Task(Of List(Of CoreValueEvaluatorViewModel))
        ' 評価が必要な一覧を求める
        Dim settings = New List(Of 年度評価個人設定)
        Dim c360 = Await ListTotal360Evaluators(loginUserSEQ, corpSEQ, year, careerPathId)
        settings.AddRange(c360)
        Dim aIds = settings.Select(Function(m) m.Id).ToList

        ' 評価済み評価の一覧を求める
        Dim query = From c In db.コアバリュー評価
                    Where aIds.Contains(c.年度評価個人設定Id)
                    Where c.評価者SEQ = loginUserSEQ
        Dim coreValues = Await query.ToListAsync

        Dim mapId2CareerPath = New Dictionary(Of Integer, キャリアパス)
        Dim careerPaths = Await careerPathSQL.QueryListCareerPaths(corpSEQ, year).ToListAsync
        For Each careerPath In careerPaths
            mapId2CareerPath(careerPath.Id) = careerPath
        Next

        Dim list = New List(Of CoreValueEvaluatorViewModel)
        For Each setting In settings
            If Not mapId2CareerPath.ContainsKey(setting.キャリアパスId) Then
                Throw New ErrorPageException("整合性エラーが発生しました。")
            End If

            Dim careerPath = mapId2CareerPath(setting.キャリアパスId)

            Dim 評価者名 = FormatUtil.UserName(setting.評価対象者SEQ, mapId2User)

            ' ボタンタイプとコアバリュー評価ID設定
            Dim coreValueEvaluated = coreValues.FirstOrDefault(Function(c) c.年度評価個人設定Id = setting.Id)
            Dim buttonType = CoreValueEvaluatorButtonType.Create
            Dim coreValueId = 0
            If coreValueEvaluated IsNot Nothing Then
                coreValueId = coreValueEvaluated.Id
                ' 評価済みの場合
                If coreValueEvaluated.評価済み Then
                    buttonType = CoreValueEvaluatorButtonType.Edit
                End If
            End If

            list.Add(New CoreValueEvaluatorViewModel With {
                .CoreValueId = coreValueId,
                .AssessmentEmployeeId = setting.Id,
                .評価者名 = 評価者名,
                .キャリアパス名 = String.Format("{0}回目 {1}", careerPath.評価回数, careerPath.キャリアパス名),
                .ButtonType = buttonType
            })
        Next

        Return list
    End Function

    Public Async Function ListCoreValueWithListAssessmentId(assessmentEmployeeId As List(Of Integer)) As Task(Of List(Of CoreValueListTmpViewModel))
        Dim result = Await (From a In db.コアバリュー評価詳細
                            Join b In db.コアバリュー評価 On b.Id Equals a.コアバリュー評価Id
                            Join s In db.年度評価個人設定 On b.年度評価個人設定Id Equals s.Id
                            Join c In db.キャリアパス On c.Id Equals s.キャリアパスId
                            Join cvg In db.コアバリュー目標 On cvg.年度 Equals c.年度 And cvg.評価回数 Equals c.評価回数
                            Join cvd In db.コアバリュー目標詳細 On cvd.コアバリュー目標Id Equals cvg.Id And cvd.コアバリューNo Equals a.コアバリューNo
                            Where assessmentEmployeeId.Contains(b.年度評価個人設定Id) AndAlso cvd.タイトル IsNot Nothing
                            Select New CoreValueListTmpViewModel With {
                                .タイトル = cvd.タイトル,
                                .評価 = a.評価,
                                .UserSEQ = b.評価者SEQ,
                                .年度 = c.年度,
                                .AssessmentEmployeeId = s.Id,
                                .コアバリューNo = cvd.コアバリューNo
                            }).OrderByDescending(Function(m) m.年度).ThenBy(Function(i) i.AssessmentEmployeeId).ToListAsync()

        Return result
    End Function
End Class

