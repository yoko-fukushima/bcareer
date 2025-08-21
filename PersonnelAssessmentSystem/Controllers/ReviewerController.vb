Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.IdentityExtension

<Authorize>
Public Class ReviewerController
    Inherits Controller

    Private ReadOnly reviewerService As ReviewerService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("ReviewerService")

    Sub New()
        reviewerService = New ReviewerService(db)
    End Sub

    ' [GET] 評価者社員評価
    ' [GET] /Reviewer/Reviewer
    '
    Public Async Function Reviewer(year As Integer?, type As String) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId()
        Dim corpSEQ = User.Identity.GetCorpId()
        Dim v = Await reviewerService.GetReviewerPageAsync(corpSEQ, year, userSEQ, type)
        Return View(v)
    End Function

    ' [GET] 評価者社員評価
    ' [GET] /Reviewer/ReviewerAll
    '
    Public Async Function ReviewerAll(year As Integer?) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId()
        Dim corpSEQ = User.Identity.GetCorpId()
        Dim v = Await reviewerService.GetReviewerAllPageAsync(corpSEQ, year, userSEQ)
        Return View(v)
    End Function
End Class

