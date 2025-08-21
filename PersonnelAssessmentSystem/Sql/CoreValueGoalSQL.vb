Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Transactions

Public Class CoreValueGoalSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueGoalSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [get] コアバリュー目標 DB
    Public Async Function GetCoreValueDbAsync(id As Integer) As Task(Of コアバリュー目標)
        Dim coreValueDb = Await db.コアバリュー目標.FindAsync(id)

        If coreValueDb Is Nothing Then
            Throw New ResourceNotFoundException("コアバリュー目標がありません。")
        End If

        Return coreValueDb
    End Function

    ' [get] コアバリュー目標 DB
    Public Async Function GetCoreValueDbAsync(
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task(Of コアバリュー目標)
        Dim coreValueDb = Await (
            From
                coreValue In db.コアバリュー目標
            Where
                coreValue.事業所SEQ = corpSEQ And
                coreValue.年度 = year And
                coreValue.評価回数 = evaluationCount
        ).FirstOrDefaultAsync()

        If coreValueDb Is Nothing Then
            Throw New ResourceNotFoundException("コアバリュー目標がありません。")
        End If

        Return coreValueDb
    End Function

    ' [list] コアバリュー目標詳細 DB
    Public Async Function ListCoreValueDetailsDbAsync(
        coreValueGoalId As Integer
    ) As Task(Of List(Of コアバリュー目標詳細))
        Dim coreValueDetailsDb = Await (From cvs In db.コアバリュー目標詳細
                                        Where cvs.コアバリュー目標Id = coreValueGoalId).ToListAsync

        Return coreValueDetailsDb
    End Function

    ' コアバリュー目標一覧
    Public Async Function ListCoreValueWithoutEmpty(
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task(Of List(Of CoreValueGoalViewModel))
        Dim goal = Await GetCoreValueViewAsync(corpSEQ, year, evaluationCount)
        Dim goals = Await ListCoreValueDetailsViewAsync(goal.Id)
        Dim activeGoals = goals.FindAll(Function(m) Not String.IsNullOrWhiteSpace(m.タイトル))
        Return activeGoals
    End Function

    ' [get] コアバリュー目標
    Public Async Function GetCoreValueViewAsync(
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task(Of CoreValueGoalSheetViewModel)
        Dim coreValueDb = Await GetCoreValueDbAsync(corpSEQ, year, evaluationCount)

        Dim details = Await ListCoreValueDetailsViewAsync(coreValueDb.Id)

        Dim view = New CoreValueGoalSheetViewModel With {
            .Id = coreValueDb.Id,
            .事業所SEQ = coreValueDb.事業所SEQ,
            .年度 = coreValueDb.年度,
            .評価回数 = coreValueDb.評価回数,
            .YearEvaluationCount = GetYearCount(coreValueDb.年度, coreValueDb.評価回数),
            .年度回数一覧 = Await careerPathSQL.ListYearCountOptionsAsync(coreValueDb.事業所SEQ),
            .コアバリュー目標一覧 = details
        }

        Return view
    End Function

    ' [list] コアバリュー目標詳細
    Public Async Function ListCoreValueDetailsViewAsync(
        coreValueGoalId As Integer
    ) As Task(Of List(Of CoreValueGoalViewModel))
        Dim coreValueDetailsDb = Await ListCoreValueDetailsDbAsync(coreValueGoalId)

        Dim list = New List(Of CoreValueGoalViewModel)
        For Each a In coreValueDetailsDb
            list.Add(New CoreValueGoalViewModel With {
                .コアバリュー目標Id = a.コアバリュー目標Id,
                .コアバリューNo = a.コアバリューNo,
                .タイトル = a.タイトル,
                .説明 = a.説明
            })
        Next

        Return list
    End Function

    ' [create] コアバリュー目標
    Public Async Function CreateCoreValueAsync(
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task(Of コアバリュー目標)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' コアバリュー目標
            Dim coreValue = db.コアバリュー目標.Add(New コアバリュー目標 With {
                .事業所SEQ = corpSEQ,
                .年度 = year,
                .評価回数 = evaluationCount,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })

            Await db.SaveChangesAsync()

            ' コアバリュー目標詳細
            Await CreateCoreValueDetailsAsync(coreValue.Id)

            ' コミット
            transaction.Complete()

            Return coreValue
        End Using
    End Function

    ' [create] コアバリュー目標詳細
    Private Async Function CreateCoreValueDetailsAsync(
        coreValueGoalId As Integer
    ) As Task
        For i As Integer = 1 To G.MAX_COREVALUE_COUNT
            db.コアバリュー目標詳細.Add(New コアバリュー目標詳細 With {
                .コアバリューNo = i,
                .コアバリュー目標Id = coreValueGoalId,
                .タイトル = "",
                .説明 = ""
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー
    Public Async Function UpdateCoreValueAsync(viewModel As CoreValueGoalSheetViewModel) As Task
        ' コアバリュー目標詳細を更新
        ' - Noとコアバリューの辞書を作成
        Dim mapNo2CoreValue = New Dictionary(Of Integer, CoreValueGoalViewModel)
        For Each detail In viewModel.コアバリュー目標一覧
            mapNo2CoreValue(detail.コアバリューNo) = detail
        Next

        ' - コアバリューを更新
        Dim detailsDb = Await ListCoreValueDetailsDbAsync(viewModel.Id)
        For Each detailDb In detailsDb
            If mapNo2CoreValue.ContainsKey(detailDb.コアバリューNo) Then
                Dim d = mapNo2CoreValue(detailDb.コアバリューNo)
                detailDb.タイトル = d.タイトル
                detailDb.説明 = d.説明
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コアバリュー
    Public Async Function DeleteCoreValueAsync(id As Integer) As Task
        ' コアバリュー目標詳細を削除
        Dim detailsDb = Await ListCoreValueDetailsDbAsync(id)
        For Each detail In detailsDb
            db.コアバリュー目標詳細.Remove(detail)
        Next

        ' コアバリュー目標を削除
        Dim coreValueDb = Await GetCoreValueDbAsync(id)
        db.コアバリュー目標.Remove(coreValueDb)

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コアバリュー目標
    Public Async Function CopyCoreValueAsync(
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task
        Dim from As コアバリュー目標 = Nothing
        Try
            ' 存在する場合は、作成しない
            from = Await GetCoreValueDbAsync(corpSEQ, year, evaluationCount)
            Return
        Catch ex As ErrorPageException
            ' 存在しない場合は、作成する
            ' Do Nothing
        End Try

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim coreValue = db.コアバリュー目標.Add(New コアバリュー目標 With {
                .事業所SEQ = corpSEQ,
                .年度 = year,
                .評価回数 = evaluationCount,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
            Await db.SaveChangesAsync()

            Await CopyCoreValueDetails(corpSEQ, coreValue.Id)

            ' コミット
            transaction.Complete()
        End Using
    End Function

    ' [copy] コアバリュー目標詳細
    Private Async Function CopyCoreValueDetails(
        corpSEQ As Integer,
        coreValueGoalId As Integer
    ) As Task
        Dim from = Await GetCoreValueDbAsync(corpSEQ, G.DEFAULT_CAREERPATH_YEAR, G.DEFAULT_CAREERPATH_EVALUATION_COUNT)
        Dim cs = Await ListCoreValueDetailsDbAsync(from.Id)
        For Each c In cs
            db.コアバリュー目標詳細.Add(New コアバリュー目標詳細 With {
                .コアバリューNo = c.コアバリューNo,
                .コアバリュー目標Id = coreValueGoalId,
                .タイトル = c.タイトル,
                .説明 = c.説明
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    Private Function GetYearCount(year As Integer, count As Integer) As String
        Return String.Format("{0}-{1}", year, count)
    End Function
End Class

