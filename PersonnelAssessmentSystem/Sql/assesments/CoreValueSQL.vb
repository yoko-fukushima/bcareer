Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports System.Transactions

Public Class CoreValueSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueSQL")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    ' [list] コアバリュー360度評価社 DB
    Public Async Function ListCoreValues360DbAsync(asessmentEvaluationId As Integer) As Task(Of List(Of コアバリュー360評価者))
        Dim query = From a In db.コアバリュー360評価者
                    Where a.年度評価個人設定Id = asessmentEvaluationId

        Dim coreValues = Await query.ToListAsync

        Return coreValues
    End Function

    ' [delete] コアバリュー360評価者
    Public Async Function DeleteCoreValue360Async(assessmentEmployeeId As Integer) As Task
        Dim evaluators = Await ListCoreValues360DbAsync(assessmentEmployeeId)

        ' コアバリュー360評価者を削除
        For Each evaluator In evaluators
            db.コアバリュー360評価者.Remove(evaluator)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コアバリュー360度評価社 DB
    Public Async Function CopyCoreValue360(assessmentEmployeeFromId As Integer, assessmentEmployeeToId As Integer) As Task
        Dim coreValues = Await ListCoreValues360DbAsync(assessmentEmployeeFromId)
        For Each c In coreValues
            db.コアバリュー360評価者.Add(New コアバリュー360評価者 With {
                .年度評価個人設定Id = assessmentEmployeeToId,
                .評価者SEQ = c.評価者SEQ,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function RevertedReviewed(assessmentEmployeeId As Integer, reviewedEmployeeId As Integer) As Task
        Dim query = From n In db.コアバリュー評価
                    Where n.年度評価個人設定Id = assessmentEmployeeId
                    Where n.評価者SEQ = reviewedEmployeeId
                    Select n

        Dim isSelfEvaluate = Await (From a In db.年度評価個人設定
                                    Where a.Id = assessmentEmployeeId AndAlso a.評価対象者SEQ = reviewedEmployeeId).AnyAsync()

        Dim coreValue = Await query.FirstOrDefaultAsync()

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            If coreValue IsNot Nothing Then
                coreValue.評価済み = False

                If isSelfEvaluate Then
                    Dim progress = Await (From a In db.年度評価個人進捗
                                          Where a.年度評価個人設定Id = assessmentEmployeeId
                                          Select a).FirstOrDefaultAsync()
                    progress.コアバリュー進捗 = CoreValueStatus._05_Check

                    Await db.SaveChangesAsync()
                End If
            End If

            Await db.SaveChangesAsync()

            transaction.Complete()
        End Using

    End Function
End Class
