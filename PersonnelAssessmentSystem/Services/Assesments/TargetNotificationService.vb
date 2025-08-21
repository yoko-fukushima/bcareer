Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception

Public Class TargetNotificationService
    Private ReadOnly logger As ILog = LogManager.GetLogger("TargetNotificationService")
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

    Private Async Function SendApprovalEmailAsync(
        request As HttpRequestBase,
        assessmentEmployeeId As Integer,
        half As Integer,
        autherUser As ApplicationUser,
        emailUser As ApplicationUser) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/Target/TargetSheet?i={0}&h={1}", assessmentEmployeeId, half)
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Dim autherUserName = FormatUtil.UserName(autherUser)
            Await MailUtil.SendApprovalEmailAsync(request, emailUserName, autherUserName, urlPath, emailUser.Email)
        End If
    End Function

    Private Async Function SendDecisionEvaluationEmailAsync(
        request As HttpRequestBase,
        assessmentEmployeeId As Integer,
        half As Integer,
        emailUser As ApplicationUser,
        evaluateeUser As ApplicationUser
    ) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/Target/TargetSheet?i={0}&h={1}", assessmentEmployeeId, half)
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Dim evaluateeUserName = FormatUtil.UserName(evaluateeUser)
            Await MailUtil.SendDecisionEmailAsync(request, emailUserName, evaluateeUserName, "目標評価シート", urlPath, emailUser.Email)
        End If
    End Function

    Private Async Function SendOpenEvaluationEmailAsync(
        request As HttpRequestBase,
        assessmentEmployeeId As Integer,
        half As Integer,
        emailUser As ApplicationUser) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/Target/TargetSheet?i={0}&h={1}", assessmentEmployeeId, half)
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Await MailUtil.SendOpenEmailAsync(request, emailUserName, "目標評価シート", urlPath, emailUser.Email)
        End If
    End Function

    Private Async Function SendStartEvaluationEmailAsync(
        request As HttpRequestBase,
        careerPathId As Integer,
        userSEQ As Integer,
        emailUser As ApplicationUser) As Task

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Await MailUtil.SendStartEvaluationEvaluationEmail(request, emailUserName, careerPathId, userSEQ, emailUser.Email)
        End If
    End Function


    Public Async Function RequestApprovalAsync(request As HttpRequestBase, loginedUserSEQ As Integer, v As TargetSheetViewModel) As Task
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
        Dim emailUser As ApplicationUser = Nothing
        Dim status = progress.目標管理_上期進捗
        If v.Half = G.HALF_FIRST Then
            ' do nothing
        Else
            status = progress.目標管理_下期進捗
        End If

        Select Case status
            Case TargetStatus._02_PlanEnd,
                     TargetStatus._06_CheckEnd
                emailUser = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)

            Case TargetStatus._03_PlanApprovalEnd01,
                     TargetStatus._07_CheckApprovalEnd01
                emailUser = Await userSQL.GetUserDbAsync(setting.二次評価者SEQ)

            Case Else
                Throw New ErrorPageException("目標承認依頼メールの送信に失敗しました。")

        End Select

        ' お知らせ管理レコードを追加する
        Dim targetPerson = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Dim comment = String.Empty
        Select Case status
            Case TargetStatus._02_PlanEnd
                comment = String.Format("{0}さんより{1}の承認依頼が届きました。", String.Format("{0} {1}", targetPerson.姓, targetPerson.名), "目標管理シート")
            Case TargetStatus._03_PlanApprovalEnd01
                Dim approval1 = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)
                comment = String.Format("{0}さんより{1}さんの{2}の承認依頼が届きました。", FormatUtil.UserName(approval1), FormatUtil.UserName(targetPerson), "目標")

            Case TargetStatus._06_CheckEnd
                comment = String.Format("{0}さんより{1}の自己評価の承認依頼が届きました。", FormatUtil.UserName(targetPerson), "目標")
            Case TargetStatus._07_CheckApprovalEnd01
                Dim approval1 = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)
                comment = String.Format("{0}さんより{1}さんの自己評価({2})内容の承認依頼が届きました。", FormatUtil.UserName(approval1), FormatUtil.UserName(targetPerson), "目標")
        End Select

        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            comment,
            loginedUserSEQ,
            emailUser.Id,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_TARGET_APPROVE,
            setting.Id,
            careerPath.Id,
            v.Half
        )

        ' メールを送信する
        Dim autherUser = Await userSQL.GetUserDbAsync(loginedUserSEQ)
        Await SendApprovalEmailAsync(request, setting.Id, v.Half, autherUser, emailUser)
    End Function

    Public Async Function RequestStartEvaluationtAsync(request As HttpRequestBase, loginedUserSEQ As Integer, v As TargetSheetViewModel) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.AssessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' 送信先ユーザを求める
        Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Dim approval2 As ApplicationUser = Await userSQL.GetUserDbAsync(setting.二次評価者SEQ)
        Dim approval1 As ApplicationUser = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)

        ' お知らせ管理レコードを追加する
        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            String.Format("{0}さんの{1}が{2}さんによって承認されました。", FormatUtil.UserName(emailUser), "目標", FormatUtil.UserName(approval2)),
            loginedUserSEQ,
            approval1.Id,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_TARGET_GOTO_CHECK,
            setting.Id,
            careerPath.Id,
            v.Half
        )

        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            String.Format("あなたの{0}が{1}さんによって承認されました。", "目標", FormatUtil.UserName(approval2)),
            loginedUserSEQ,
            emailUser.Id,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_TARGET_GOTO_CHECK,
            setting.Id,
            careerPath.Id,
            v.Half
        )

        ' メールを送信する
        Await SendStartEvaluationEmailAsync(request, careerPath.Id, setting.評価対象者SEQ, emailUser)
    End Function

    Public Async Function EndEvaluationtAsync(request As HttpRequestBase, loginedUserSEQ As Integer, v As TargetSheetViewModel) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' 1次評価者と2次評価者が同じ場合はメールを送らない
        If setting.一次評価者SEQ = setting.二次評価者SEQ Then
            Return
        End If

        ' お知らせ管理レコードを追加する
        Dim targetPerson = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)
        Dim approval2 = Await userSQL.GetUserDbAsync(setting.二次評価者SEQ)

        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            String.Format("{0}さんの自己評価({1})内容が{2}さんによって承認されました。", FormatUtil.UserName(targetPerson), "目標", FormatUtil.UserName(approval2)),
            loginedUserSEQ,
            setting.一次評価者SEQ,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_TARGET_END,
            setting.Id,
            careerPath.Id,
            v.Half
        )


        ' 送信先ユーザを求める
        Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(setting.一次評価者SEQ)

        ' 評価対象者を求める
        Dim evaluateeUser As ApplicationUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

        ' メールを送信する
        Await SendDecisionEvaluationEmailAsync(request, setting.Id, v.Half, emailUser, evaluateeUser)

    End Function
    Public Async Function OpenEvaluationtAsync(request As HttpRequestBase, loginedUserSEQ As Integer, v As TargetSheetViewModel) As Task
        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.AssessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)

        ' 送信先ユーザを求める
        Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(setting.評価対象者SEQ)

        ' お知らせ管理レコードを追加する
        Dim comment = String.Format("あなたの{0}の評価が公開されました。", "目標管理")
        Await notificationSQL.CreateNotificationAsync(
            careerPath.事業所SEQ,
            careerPath.年度,
            comment,
            loginedUserSEQ,
            emailUser.Id,
            setting.評価対象者SEQ,
            setting.一次評価者SEQ,
            setting.二次評価者SEQ,
            G.PROCEDURE_TYPE_TARGET_OPEN,
            setting.Id,
            careerPath.Id,
            v.Half
        )

        ' メールを送信する
        Await SendOpenEvaluationEmailAsync(request, setting.Id, v.Half, emailUser)
    End Function
End Class

