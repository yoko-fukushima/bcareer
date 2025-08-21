Imports System.Threading.Tasks
Imports log4net

Public Class CoreValueGoalService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueGoalService")
    Private ReadOnly coreValueGoalSQL As CoreValueGoalSQL

    Sub New(db)
        coreValueGoalSQL = New CoreValueGoalSQL(db)
    End Sub

    ' [list] コアバリュー目標
    Public Async Function GetCoreValueAsync(corpSEQ As Integer, year As Integer, evaluationCount As Integer) As Task(Of CoreValueGoalSheetViewModel)
        ' 権限確認
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim coreValue = Await coreValueGoalSQL.GetCoreValueViewAsync(corpSEQ, year, evaluationCount)
        Return coreValue
    End Function

    ' [update] コアバリュー目標
    Public Async Function UpdateCoreValueAsync(viewModel As CoreValueGoalSheetViewModel) As Task
        ' 権限確認
        Await Can(viewModel.Id)

        Await coreValueGoalSQL.UpdateCoreValueAsync(viewModel)
    End Function

    ' [create] コアバリュー目標
    Public Async Function CreateCoreValueAsync(corpSEQ As Integer, year As Integer, count As Integer) As Task(Of コアバリュー目標)
        ' 権限確認
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim coreValue = Await coreValueGoalSQL.CreateCoreValueAsync(corpSEQ, year, count)
        Return coreValue
    End Function

    ' [delete] コアバリュー
    Public Async Function DeleteCoreValueAsync(id As Integer) As Task
        ' 権限確認
        Await Can(id)

        Await coreValueGoalSQL.DeleteCoreValueAsync(id)
    End Function

    ' 権限確認
    Public Async Function Can(coreValueGoalId As Integer) As Task
        Dim coreValue = Await coreValueGoalSQL.GetCoreValueDbAsync(coreValueGoalId)
        PolicyUtil.CanSameCorp(coreValue.事業所SEQ)
    End Function
End Class