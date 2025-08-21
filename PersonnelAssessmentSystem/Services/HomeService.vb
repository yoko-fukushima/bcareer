Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension
Imports log4net

Public Class HomeService
    Private ReadOnly logger As ILog = LogManager.GetLogger("HomeService")
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly notificationService As NotificationService
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly assessmentService As AssessmentService

    Sub New(db)
        userSQL = New UserSQL(db)
        notificationService = New NotificationService(db)
        careerPathService = New CareerPathService(db)
        assessmentService = New AssessmentService(db)
    End Sub

    ' [get]
    Public Async Function GetHomeAsync(corpSEQ As Integer, userSEQ As Integer, Optional readFlg As Boolean? = Nothing) As Task(Of HomeViewModel)
        Dim n = Await notificationService.ListNewsAsync(corpSEQ, userSEQ, readFlg)
        Dim e = Await userSQL.GetUserDbAsync(userSEQ)
        Dim c As CareerPathTablePageViewModel = Nothing
        Dim p As PersonalProgressViewModel = Nothing

        If e.評価キャリアパスId IsNot Nothing Then
            Try
                p = Await assessmentService.GetPersonalProgressAsync(e.評価キャリアパスId, userSEQ)
                c = Await careerPathService.GetCareerPathTableForHomeAsync(corpSEQ, userSEQ, e.評価キャリアパスId)
            Catch ex As ErrorPageException
                ' Do nothing
            End Try
        End If

        Dim careerPathId = 0
        If p IsNot Nothing Then
            careerPathId = p.CareerPathId
        End If

        Dim v = New HomeViewModel With {
            .UserSEQ = userSEQ,
            .CareerPathId = careerPathId,
            .Notification = n,
            .CareerPath = c,
            .Progress = p
        }

        Return v
    End Function
End Class