Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception

Public Class IntegratedAssessmentNotificationService
    Private ReadOnly logger As ILog = LogManager.GetLogger("IntegratedAssessmentNotificationService")
    Private ReadOnly notificationSQL As NotificationSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly userSQL As UserSQL

    Sub New(db)
        notificationSQL = New NotificationSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        userSQL = New UserSQL(db)
    End Sub

    Private Async Function SendOpenEvaluationEmailAsync(
        request As HttpRequestBase,
        year As Integer,
        emailUser As ApplicationUser) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/IntegratedAssessment/Assessment?year={0}&userSEQ={1}&isEdit=False", year, emailUser.Id)
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Await MailUtil.SendOpenEmailAsync(request, emailUserName, "総合評価シート", urlPath, emailUser.Email)
        End If
    End Function

    Public Async Function OpenEvaluationtAsync(request As HttpRequestBase, loginedUserSEQ As Integer, assessmentEmployeeId As Integer) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' お知らせ管理レコードを追加する
        Dim comment = "総合評価が公開されました。"
        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            comment,
            loginedUserSEQ,
            setting.評価対象者SEQ,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_OPEN,
            assessmentEmployeeId,
            careerPath.Id
        )

        ' 送信先ユーザを求める
        Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        ' メールを送信する
        Await SendOpenEvaluationEmailAsync(request, careerPath.年度, emailUser)
    End Function
End Class

