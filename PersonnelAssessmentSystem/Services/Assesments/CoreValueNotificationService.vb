Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception

Public Class CoreValueNotificationService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueNotificationService")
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

    Private Async Function SendApproveEmailAsync(
        request As HttpRequestBase,
        assessmentEmployeeId As Integer,
        autherUser As ApplicationUser,
        emailUser As ApplicationUser) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/CoreValue/CoreValueTotal?assessmentEmployeeId={0}&isEdit=True", assessmentEmployeeId)
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Dim autherUserName = FormatUtil.UserName(autherUser)
            Await MailUtil.SendApprovalEmailAsync(request, emailUserName, autherUserName, urlPath, emailUser.Email)
        End If
    End Function

    Private Async Function SendDecisionEvaluationEmailAsync(
        request As HttpRequestBase,
        assessmentEmployeeId As Integer,
        emailUser As ApplicationUser,
        evaluateeUser As ApplicationUser
    ) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/CoreValue/CoreValueTotal?assessmentEmployeeId={0}&isEdit=True", assessmentEmployeeId)
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Dim evaluateeUserName = FormatUtil.UserName(evaluateeUser)
            Await MailUtil.SendDecisionEmailAsync(request, emailUserName, evaluateeUserName, "コアバリューシート", urlPath, emailUser.Email)
        End If
    End Function

    Private Async Function SendOpenEvaluationEmailAsync(
        request As HttpRequestBase,
        assessmentEmployeeId As Integer,
        emailUser As ApplicationUser) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/CoreValue/CoreValueSheet?assessmentEmployeeId={0}&reviewerId={1}&d=True", assessmentEmployeeId, emailUser.Id)
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Await MailUtil.SendOpenEmailAsync(request, emailUserName, "コアバリューシート", urlPath, emailUser.Email)
        End If
    End Function

    Public Async Function RequestFirstApprovalAsync(request As HttpRequestBase, v As CoreValueEvaluationSheetViewModel) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.年度評価個人設定Id)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.年度評価個人設定Id)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' 送信先ユーザを求める
        ' コアバリューは最後に評価する人が誰か分からないので、ログインユーザによるコントロールができない
        Dim emailUser As ApplicationUser
        If careerPath.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            If setting.一次評価者SEQ <> setting.二次評価者SEQ Then
                ' 1次評価者と2次評価者が異なる場合は1次評価者に送信
                emailUser = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)
            Else
                ' 1次評価者と2次評価者が同じ場合は2次評価者に送信
                emailUser = Await userSQL.GetUserDbAsync(setting.二次評価者SEQ)
            End If
        ElseIf careerPath.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            ' どのような場合でも2次評価者に送信
            emailUser = Await userSQL.GetUserDbAsync(setting.二次評価者SEQ)
        Else
            Return
        End If

        ' お知らせ管理レコードを追加する
        Dim targetPerson = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Dim comment = String.Format("{0}さんより{1}の自己評価の承認依頼が届きました。", FormatUtil.UserName(targetPerson), "コアバリュー")
        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            comment,
            setting.評価対象者SEQ,
            emailUser.Id,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_COREVALUE_APPROVE,
            setting.Id,
            careerPath.Id
        )

        ' メールを送信する
        Dim autherUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Await SendApproveEmailAsync(request, setting.Id, autherUser, emailUser)
    End Function

    Public Async Function RequestApprovalAsync(request As HttpRequestBase, loginedUserSEQ As Integer, v As CoreValueTotalSheetViewModel) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.AssessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' 以下の場合はメールは送らない
        ' - 2次評価者の場合
        ' - 1次評価者かつ2次評価者の場合
        If loginedUserSEQ = setting.二次評価者SEQ Then
            Return
        End If

        ' 送信先ユーザを求める
        Dim emailUser = Await userSQL.GetUserDbAsync(setting.二次評価者SEQ)

        ' お知らせ管理レコードを追加する
        Dim targetPerson = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Dim approval1 = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)
        Dim comment = String.Format("{0}さんより{1}さんの自己評価 ({2}) 内容の承認依頼が届きました。", FormatUtil.UserName(approval1), FormatUtil.UserName(targetPerson), "コアバリュー")
        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            comment,
            loginedUserSEQ,
            emailUser.Id,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_COREVALUE_APPROVE,
            setting.Id,
            careerPath.Id
        )

        ' メールを送信する
        Dim autherUser = Await userSQL.GetUserDbAsync(loginedUserSEQ)
        Await SendApproveEmailAsync(request, setting.Id, autherUser, emailUser)
    End Function

    Public Async Function EndEvaluationtAsync(request As HttpRequestBase, loginedUserSEQ As Integer, v As CoreValueTotalSheetViewModel) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.AssessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' 1次評価者と2次評価者が同じ場合はメールを送らない
        If setting.一次評価者SEQ = setting.二次評価者SEQ Then
            Return
        End If

        ' お知らせ管理レコードを追加する
        Dim targetPerson = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Dim approval2 = Await userSQL.GetUserDbAsync(setting.二次評価者SEQ)
        Dim emailUser As ApplicationUser
        Dim evaluateeUser As ApplicationUser

        If careerPath.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            String.Format("{0}さんのコアバリューが{1}さんによって承認されました。", FormatUtil.UserName(targetPerson), FormatUtil.UserName(approval2)),
            loginedUserSEQ,
            setting.一次評価者SEQ,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_COREVALUE_END,
            setting.Id,
            careerPath.Id
        )

            ' 送信先ユーザを求める
            emailUser = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)

            ' 評価対象者を求める
            evaluateeUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

            ' メールを送信する
            Await SendDecisionEvaluationEmailAsync(request, setting.Id, emailUser, evaluateeUser)
        End If

        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            String.Format("あなたのコアバリューが{0}さんによって承認されました。", FormatUtil.UserName(approval2)),
            loginedUserSEQ,
            setting.評価対象者SEQ,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_COREVALUE_END,
            setting.Id,
            careerPath.Id
        )

        ' 送信先ユーザを求める
        emailUser = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)

        ' 評価対象者を求める
        evaluateeUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

        ' メールを送信する
        Await SendDecisionEvaluationEmailAsync(request, setting.Id, emailUser, evaluateeUser)
    End Function

    Public Async Function OpenEvaluationtAsync(request As HttpRequestBase, loginedUserSEQ As Integer, v As CoreValueTotalSheetViewModel) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.AssessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' お知らせ管理レコードを追加する
        Dim comment = String.Format("あなたの{0}の評価が公開されました。", "コアバリュー")
        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            comment,
            loginedUserSEQ,
            setting.評価対象者SEQ,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_COREVALUE_OPEN,
            setting.Id,
            careerPath.Id
        )

        ' 送信先ユーザを求める
        Dim emailUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Await SendOpenEvaluationEmailAsync(request, setting.Id, emailUser)
    End Function
End Class

