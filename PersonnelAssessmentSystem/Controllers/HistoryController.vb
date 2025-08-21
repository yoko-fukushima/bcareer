Imports Microsoft.AspNet.Identity
Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension

<Authorize>
Public Class HistoryController
    Inherits Controller

    Private ReadOnly historyService As HistoryService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("HistoryController")

    Sub New()
        historyService = New HistoryService(db)
    End Sub

    ' [GET] 過去の評価一覧
    ' [GET] /History/PastEvaluation
    '
    Public Async Function PastEvaluation(year As Integer?) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await historyService.GetPastHistoryAsync(corpSEQ, year, userSEQ)

        Return View(model)
    End Function
End Class
