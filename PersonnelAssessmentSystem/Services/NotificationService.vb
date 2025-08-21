Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class NotificationService
    Private ReadOnly logger As ILog = LogManager.GetLogger("NotificationService")
    Private ReadOnly notificationSQL As NotificationSQL
    Private ReadOnly remandSQL As RemandSQL
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly userSQL As UserSQL

    Sub New(db)
        notificationSQL = New NotificationSQL(db)
        remandSQL = New RemandSQL(db)
        employeeService = New EmployeeService(db)
        assessmentService = New AssessmentService(db)
        userSQL = New UserSQL(db)
        careerPathService = New CareerPathService(db)
    End Sub

    ' 権限チェック
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim n = Await notificationSQL.GetNotificationDbAsync(id)

        If (corpSEQ <> n.事業所SEQ) Then
            Throw New ResourceNotFoundException("お知らせ管理が存在しません。")
        End If

        Return True
    End Function

    ' [list] キャリアパス ステージ
    Public Async Function ListNewsAsync(corpSEQ As Integer, userSEQ As Integer, Optional readFlg As Boolean? = Nothing, Optional selectedFilter As String = "") As Task(Of NotificationPageViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)
        Await employeeService.Can(userSEQ)

        Dim 通知一覧 As List(Of NotificationViewModel)
        Dim filter = If("all".Equals(selectedFilter, StringComparison.CurrentCultureIgnoreCase), String.Empty, selectedFilter)

        通知一覧 = Await notificationSQL.ListNotificationAsync(corpSEQ, userSEQ, filter)

        If readFlg.HasValue Then
            通知一覧 = 通知一覧.Where(Function(x) x.ReadFlg = readFlg).ToList()
        End If

        Dim v = New NotificationPageViewModel With {
            .通知一覧 = 通知一覧
        }

        Return v
    End Function

    ' [get] 差戻 
    Public Async Function GetEmptyRemandAsync(assessmentEmployeeId As Integer, procedureType As String, half As Integer) As Task(Of RemandViewModel)
        ' 権限チェック
        Await assessmentService.Can(assessmentEmployeeId)

        Dim v = Await remandSQL.GetEmptyRemandAsync(assessmentEmployeeId, procedureType, half)

        Return v
    End Function

    ' [get] 差戻 
    Public Async Function GetEmptyRemandCoreValueAsync(
        assessmentEmployeeId As Integer,
        notificationUserSEQ As Integer
    ) As Task(Of RemandViewModel)
        ' 権限チェック
        Await assessmentService.Can(assessmentEmployeeId)
        Await employeeService.Can(notificationUserSEQ)

        Dim v = Await remandSQL.GetEmptyRemandCoreValueAsync(assessmentEmployeeId, notificationUserSEQ)

        Return v
    End Function

    ' [update] 差戻 
    Public Async Function UpdateRemandAsync(v As RemandViewModel) As Task(Of お知らせ管理)
        ' 権限チェック
        Await assessmentService.Can(v.AssessmentEmployeeId)

        Dim n = Await remandSQL.UpdateRemandAsync(v)

        Return n
    End Function

    ' [update] 差戻 
    Public Async Function UpdateRemandCoreValueAsync(v As RemandViewModel) As Task(Of お知らせ管理)
        ' 権限チェック
        Await assessmentService.Can(v.AssessmentEmployeeId)
        Await employeeService.Can(v.通知対象ユーザーSEQ)

        Dim n = Await remandSQL.UpdateRemandCoreValueAsync(v)

        Return n
    End Function

    ' [get] 通知詳細
    Public Async Function GetNotificationAsync(id As Integer) As Task(Of NotificationViewModel)
        ' 権限チェック
        Await Can(id)

        Dim v = Await notificationSQL.GetNotificationAsync(id)

        Return v
    End Function

    ' [update] 通知
    Public Async Function UpdateConfiremdAsync(id As List(Of Integer)) As Task
        ' 権限チェック
        Await notificationSQL.UpdateConfiremdAsync(id)
    End Function

    ' [read] 通知
    Public Async Function ReadNotificationAsync(id As List(Of Integer)) As Task
        ' 権限チェック
        Await notificationSQL.ReadConfiremdAsync(id)
    End Function

    ' [unRead] 通知
    Public Async Function UnReadNotificationAsync(id As List(Of Integer)) As Task
        ' 権限チェック
        Await notificationSQL.UnReadConfiremdAsync(id)
    End Function

    ' [update] 通知
    Public Async Function UpdateConfiremdAllAsync(assessmentEmployeeId As Integer, toUserSEQ As Integer, type As String, Optional half As Integer? = Nothing) As Task
        ' 権限チェック
        Await assessmentService.Can(assessmentEmployeeId)

        Await notificationSQL.UpdateConfiremdAllAsync(assessmentEmployeeId, toUserSEQ, type, half)
    End Function

    Public Async Function EmailRemandAsync(request As HttpRequestBase, dbModel As お知らせ管理) As Task
        Dim autherUser = Await userSQL.GetUserDbAsync(dbModel.通知作成ユーザーSEQ)
        Dim emailUser = Await userSQL.GetUserDbAsync(dbModel.通知対象ユーザーSEQ)

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = ""
            If dbModel.手続き種別 = G.PROCEDURE_TYPE_TARGET_REMAND Then
                urlPath = String.Format("/Target/TargetSheet?i={0}&h={1}", dbModel.AssessmentEmployeeId, dbModel.Half)
            ElseIf dbModel.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_REMAND Then
                urlPath = String.Format("/Competency/CompetencySheet?i={0}", dbModel.AssessmentEmployeeId)
            End If

            Dim emailUserName = FormatUtil.UserName(emailUser)
            Dim autherUserName = FormatUtil.UserName(autherUser)

            Await MailUtil.SendRemandEmailAsync(request, emailUserName, autherUserName, urlPath, dbModel.Id, emailUser.Email)
        End If
    End Function

    Public Async Function EmailRemandCoreValueAsync(request As HttpRequestBase, dbModel As お知らせ管理) As Task
        Dim autherUser = Await userSQL.GetUserDbAsync(dbModel.通知作成ユーザーSEQ)
        Dim emailUser = Await userSQL.GetUserDbAsync(dbModel.通知対象ユーザーSEQ)

        If emailUser.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Dim urlPath = String.Format("/CoreValue/CoreValueSheet?assessmentEmployeeId={0}&reviewerId={1}&d=False", dbModel.AssessmentEmployeeId, dbModel.通知対象ユーザーSEQ)
            If dbModel.手続き種別 = G.PROCEDURE_TYPE_COREVALUE_REMAND2 Then
                urlPath = String.Format("/CoreValue/CoreValueTotal?assessmentEmployeeId={0}&d=False", dbModel.AssessmentEmployeeId)
            End If
            Dim emailUserName = FormatUtil.UserName(emailUser)
            Dim autherUserName = FormatUtil.UserName(autherUser)

            Await MailUtil.SendRemandEmailAsync(request, emailUserName, autherUserName, urlPath, dbModel.Id, emailUser.Email)
        End If
    End Function

    Public Async Function CoreValue360SendBackAsync(assessmentEmployeeId As Integer, reviewedEmployeeId As Integer) As Task
        Dim corpId = HttpContext.Current.User.Identity.GetCorpId
        Dim userLogin = HttpContext.Current.User.Identity.GetUserId()
        Dim userLoginName = FormatUtil.UserName(Await userSQL.GetUserDbAsync(userLogin))

        Dim assessment = Await assessmentService.GetAssessmentEmployeeAsync(assessmentEmployeeId)
        Dim carrerPath = Await careerPathService.GetCareerPathByAssessmentIdAsync(assessmentEmployeeId)

        Dim procedure = If(assessment.Employee.評価対象者SEQ <> reviewedEmployeeId, G.PROCEDURE_TYPE_COREVALUE_REMAND2, G.PROCEDURE_TYPE_COREVALUE_REMAND1)

        Dim comment = String.Format("{0}さんのコアバリューが{1}さんによって差戻されました。", assessment.Employee.氏名, userLoginName)
        Await notificationSQL.CreateNotificationAsync(corpId,
                                                carrerPath.年度,
                                                comment,
                                                userLogin,
                                                reviewedEmployeeId,
                                                userLogin,
                                                assessment.Employee.一次評価者SEQ,
                                                assessment.Employee.二次評価者SEQ,
                                                procedure,
                                                assessmentEmployeeId,
                                                carrerPath.Id,
                                                carrerPath.評価回数)
    End Function
End Class