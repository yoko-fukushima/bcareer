Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class NotificationSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("NotificationSQL")
    Private ReadOnly db As ApplicationDbContext
    Private userSQL As UserSQL

    Sub New(db)
        Me.db = db
        userSQL = New UserSQL(db)
    End Sub

    ' [get] 通知 DB
    Public Async Function GetNotificationDbAsync(id As Integer) As Task(Of お知らせ管理)
        Dim n = Await db.お知らせ管理.FindAsync(id)

        If n Is Nothing Then
            Throw New ResourceNotFoundException("お知らせが存在しません。")
        End If

        Return n
    End Function

    ' [get] 通知 DB
    Public Async Function GetNotificationAsync(id As Integer) As Task(Of NotificationViewModel)
        Dim n = Await db.お知らせ管理.FindAsync(id)

        ' reviewerIdが自分以外の場合は表示できない
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        If loginUserSEQ <> n.通知対象ユーザーSEQ Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Dim mapId2User = Await userSQL.DictId2UserWithDeletedAsync(n.事業所SEQ)

        Dim 評価対象者 = FormatUtil.UserName(n.評価対象ユーザーSEQ, mapId2User)
        Dim 一次評価者 = FormatUtil.UserName(n.一次評価者SEQ, mapId2User)
        Dim 二次評価者 = FormatUtil.UserName(n.二次評価者SEQ, mapId2User)
        Dim 作成者 = FormatUtil.UserName(n.通知作成ユーザーSEQ, mapId2User)

        Dim link = ""
        If n.手続き種別 IsNot Nothing Then
            link = CreateHttpParams(
                n.手続き種別,
                n.年度,
                n.Half,
                n.評価対象ユーザーSEQ,
                n.通知対象ユーザーSEQ,
                n.AssessmentEmployeeId,
                n.CareerPathId)
        End If

        Dim v = New NotificationViewModel With {
            .Id = n.Id,
            .Link = link,
            .コメント = n.コメント,
            .評価対象者 = 評価対象者,
            .一次評価者 = 一次評価者,
            .二次評価者 = 二次評価者,
            .作成者 = 作成者,
            .作成日時 = n.お知らせ日時,
            .確認表示 = n.確認済みフラグ
        }

        Return v
    End Function

    ' [create] 作成
    Public Async Function CreateNotificationAsync(
        corpSEQ As Integer,
        year As Integer,
        comment As String,
        createdUserSEQ As Integer,
        toUserSEQ As Integer,
        evaluatorSEQ As Integer?,
        firstEvaluatorSEQ As Integer?,
        secondEvaluatorSEQ As Integer?,
        procedureType As String,
        Optional assessmentEmployeeId As Integer = 0,
        Optional careerPathId As Integer = 0,
        Optional half As Integer = 0,
        Optional progress As Integer = 0
    ) As Task
        Dim m = New お知らせ管理 With {
            .コメント = comment,
            .事業所SEQ = corpSEQ,
            .年度 = year,
            .Half = half,
            .評価対象ユーザーSEQ = evaluatorSEQ,
            .一次評価者SEQ = firstEvaluatorSEQ,
            .二次評価者SEQ = secondEvaluatorSEQ,
            .通知作成ユーザーSEQ = createdUserSEQ,
            .通知対象ユーザーSEQ = toUserSEQ,
            .手続き種別 = procedureType,
            .確認済みフラグ = False,
            .進捗コード = progress,
            .AssessmentEmployeeId = assessmentEmployeeId,
            .CareerPathId = careerPathId,
            .お知らせ日時 = Now
        }

        db.お知らせ管理.Add(m)

        Await db.SaveChangesAsync()
    End Function

    ' [update] 通知 確認済みフラグ
    Public Async Function UpdateConfiremdAsync(id As List(Of Integer)) As Task
        If id IsNot Nothing AndAlso id.Count > 0 Then
            Dim notifications = db.お知らせ管理.Where(Function(n) id.Contains(n.Id)).ToList()

            For Each notification In notifications
                notification.確認済みフラグ = True
            Next

            Await db.SaveChangesAsync()
        End If
    End Function

    ' [Read] 通知 ReadFlg
    Public Async Function ReadConfiremdAsync(id As List(Of Integer)) As Task
        If id IsNot Nothing AndAlso id.Count > 0 Then
            Dim notifications = db.お知らせ管理.Where(Function(n) id.Contains(n.Id)).ToList()

            For Each notification In notifications
                notification.ReadFlg = True
            Next

            Await db.SaveChangesAsync()
        End If
    End Function

    ' [UnRead] 通知 ReadFlg
    Public Async Function UnReadConfiremdAsync(id As List(Of Integer)) As Task
        If id IsNot Nothing AndAlso id.Count > 0 Then
            Dim notifications = db.お知らせ管理.Where(Function(n) id.Contains(n.Id)).ToList()

            For Each notification In notifications
                notification.ReadFlg = False
            Next

            Await db.SaveChangesAsync()
        End If
    End Function

    ' [update] 通知 確認済みフラグ
    Public Async Function UpdateConfiremdAllAsync(assessmentEmployeeId As Integer, toUserSEQ As Integer, type As String, half As Integer?) As Task
        Dim query = From n In db.お知らせ管理
                    Where n.通知対象ユーザーSEQ = toUserSEQ
                    Where n.AssessmentEmployeeId = assessmentEmployeeId
                    Where n.手続き種別 = type

        If half IsNot Nothing Then
            query = query.Where(Function(m) m.Half = half)
        End If

        Dim ns = Await query.ToListAsync

        For Each n In ns
            n.確認済みフラグ = True
        Next

        Await db.SaveChangesAsync
    End Function

    ' [list] 通知
    Public Async Function ListNotificationAsync(corpSEQ As Integer, userSEQ As Integer, Optional selectedFilter As String = "") As Task(Of List(Of NotificationViewModel))

        Dim list = New List(Of NotificationViewModel)
        Dim uList = Await ListNotificationUserAsync(corpSEQ, userSEQ)
        Dim cList = Await ListNotificationCorpAsync(corpSEQ)

        list.AddRange(uList)
        list.AddRange(cList)

        If Not String.IsNullOrEmpty(selectedFilter) Then
            Select Case selectedFilter
                Case "approved"
                    list = list.Where(Function(m) m.手続き種別 = G.PROCEDURE_TYPE_TARGET_END OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_TARGET_OPEN OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_END OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_OPEN OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COREVALUE_END OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COREVALUE_OPEN).ToList()
                Case "reject"
                    list = list.Where(Function(m) m.手続き種別 = G.PROCEDURE_TYPE_TARGET_REMAND OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_REMAND OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COREVALUE_REMAND1 OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COREVALUE_REMAND2).ToList()
                Case "request_approval"
                    list = list.Where(Function(m) m.手続き種別 = G.PROCEDURE_TYPE_TARGET_APPROVE OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_APPROVE OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COREVALUE_APPROVE OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_TARGET_GOTO_CHECK OrElse
                                            m.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_GOTO_CHECK).ToList()
                Case Else
            End Select
            For Each item In list
                Select Case item.手続き種別
                    Case G.PROCEDURE_TYPE_TARGET_END, G.PROCEDURE_TYPE_TARGET_OPEN, G.PROCEDURE_TYPE_COMPETENCY_END, G.PROCEDURE_TYPE_COMPETENCY_OPEN, G.PROCEDURE_TYPE_COREVALUE_END, G.PROCEDURE_TYPE_COREVALUE_OPEN
                        item.Filter = "approved"
                    Case G.PROCEDURE_TYPE_TARGET_REMAND, G.PROCEDURE_TYPE_COMPETENCY_REMAND, G.PROCEDURE_TYPE_COREVALUE_REMAND1, G.PROCEDURE_TYPE_COREVALUE_REMAND2
                        item.Filter = "reject"
                    Case G.PROCEDURE_TYPE_TARGET_APPROVE, G.PROCEDURE_TYPE_COMPETENCY_APPROVE, G.PROCEDURE_TYPE_COREVALUE_APPROVE, G.PROCEDURE_TYPE_TARGET_GOTO_CHECK, G.PROCEDURE_TYPE_COMPETENCY_GOTO_CHECK
                        item.Filter = "request_approval"
                    Case Else
                        item.Filter = G.PROCEDURE_TYPE_START
                End Select
            Next
        Else
            For Each item In list
                Select Case item.手続き種別
                    Case G.PROCEDURE_TYPE_TARGET_END, G.PROCEDURE_TYPE_TARGET_OPEN, G.PROCEDURE_TYPE_COMPETENCY_END, G.PROCEDURE_TYPE_COMPETENCY_OPEN, G.PROCEDURE_TYPE_COREVALUE_END, G.PROCEDURE_TYPE_COREVALUE_OPEN
                        item.Filter = "approved"
                    Case G.PROCEDURE_TYPE_TARGET_REMAND, G.PROCEDURE_TYPE_COMPETENCY_REMAND, G.PROCEDURE_TYPE_COREVALUE_REMAND1, G.PROCEDURE_TYPE_COREVALUE_REMAND2
                        item.Filter = "reject"
                    Case G.PROCEDURE_TYPE_TARGET_APPROVE, G.PROCEDURE_TYPE_COMPETENCY_APPROVE, G.PROCEDURE_TYPE_COREVALUE_APPROVE, G.PROCEDURE_TYPE_TARGET_GOTO_CHECK, G.PROCEDURE_TYPE_COMPETENCY_GOTO_CHECK
                        item.Filter = "request_approval"
                    Case Else
                        item.Filter = G.PROCEDURE_TYPE_START
                End Select
            Next

        End If

        list = list.OrderByDescending(Function(m) m.作成日時).ToList()

        Return list
    End Function

    Private Async Function ListNotificationUserAsync(corpSEQ As Integer, userSEQ As Integer) As Task(Of List(Of NotificationViewModel))
        ' 現在からNOTIFICATION_PERIODを引いた日付を取得する
        Dim endDate = Now.AddDays(-G.NOTIFICATION_PERIOD)

        ' 事業所SEQと対象ユーザSEQの両方が指定されているコードを取得する
        Dim queryUser = userSQL.QueryListUsersWithDeletedAndAdmin(corpSEQ)

        Dim query = From n In db.お知らせ管理
                    Where n.事業所SEQ = corpSEQ
                    Where n.通知対象ユーザーSEQ = userSEQ
                    Where n.お知らせ日時 >= endDate
                    Where n.確認済みフラグ = False
                    Group Join u
                        In queryUser On n.通知作成ユーザーSEQ Equals u.Id
                        Into u = Group From uResult In u.DefaultIfEmpty()
                    Group Join t
                        In queryUser On n.評価対象ユーザーSEQ Equals t.Id
                        Into t = Group From tResult In t.DefaultIfEmpty()
                    Group Join f
                        In queryUser On n.一次評価者SEQ Equals f.Id
                        Into f = Group From fResult In f.DefaultIfEmpty()
                    Group Join s
                        In queryUser On n.二次評価者SEQ Equals s.Id
                        Into s = Group From sResult In s.DefaultIfEmpty()
                    Select New NotificationDetailViewModel With {
                        .Id = n.Id,
                        .コメント = n.コメント,
                        .作成者 = uResult.姓 + " " + uResult.名,
                        .一次評価者 = fResult.姓 + " " + fResult.名,
                        .二次評価者 = sResult.姓 + " " + sResult.名,
                        .評価対象者 = tResult.姓 + " " + tResult.名,
                        .作成日時 = n.お知らせ日時,
                        .年度 = n.年度,
                        .手続き種別 = n.手続き種別,
                        .評価対象ユーザーSEQ = n.評価対象ユーザーSEQ,
                        .通知対象ユーザーSEQ = n.通知対象ユーザーSEQ,
                        .進捗コード = n.進捗コード,
                        .確認済みフラグ = n.確認済みフラグ,
                        .期 = n.Half,
                        .AssessmentEmployeeId = n.AssessmentEmployeeId,
                        .CareerPathId = n.CareerPathId,
                        .ReadFlg = n.ReadFlg
                    }
        Dim notifications = Await query.ToListAsync

        Dim list = New List(Of NotificationViewModel)
        For Each n In notifications
            Dim link = ""
            If n.手続き種別 IsNot Nothing Then
                link = CreateHttpParams(
                    n.手続き種別,
                    n.年度,
                    n.期,
                    n.評価対象ユーザーSEQ,
                    n.通知対象ユーザーSEQ,
                    n.AssessmentEmployeeId,
                    n.CareerPathId)
            End If

            ' 通知対象者がNothingの場合: 全体通知のため削除できなくする
            Dim 確認表示 = True
            If n.通知対象ユーザーSEQ Is Nothing Then
                確認表示 = False
            End If

            list.Add(New NotificationViewModel With {
                .Id = n.Id,
                .コメント = GetComment(n),
                .作成者 = n.作成者,
                .評価対象者 = n.評価対象者,
                .一次評価者 = n.一次評価者,
                .二次評価者 = n.二次評価者,
                .作成日時 = n.作成日時,
                .Link = link,
                .確認表示 = 確認表示,
                .手続き種別 = n.手続き種別,
                .ReadFlg = n.ReadFlg
            })
        Next

        Return list
    End Function

    Private Async Function ListNotificationCorpAsync(corpSEQ As Integer) As Task(Of List(Of NotificationViewModel))
        ' 現在からNOTIFICATION_PERIODを引いた日付を取得する
        Dim endDate = Now.AddDays(-G.NOTIFICATION_PERIOD)

        ' 事業所SEQが指定されており、対象ユーザSEQが指定されていないレコードを取得する
        Dim queryUser = Await userSQL.QueryListUsersWithDeletedAsync(corpSEQ)
        Dim query = From n In db.お知らせ管理
                    Where n.事業所SEQ = corpSEQ
                    Where n.通知対象ユーザーSEQ Is Nothing
                    Where n.お知らせ日時 >= endDate
                    Where n.確認済みフラグ = False
                    Group Join u
                        In queryUser On n.通知作成ユーザーSEQ Equals u.Id
                        Into user = Group From uResult In user.DefaultIfEmpty()
                    Select New NotificationDetailViewModel With {
                        .Id = n.Id,
                        .コメント = n.コメント,
                        .作成者 = uResult.姓 + " " + uResult.名,
                        .作成日時 = n.お知らせ日時,
                        .ReadFlg = n.ReadFlg
                    }
        Dim notifications = Await query.ToListAsync

        Dim list = New List(Of NotificationViewModel)
        For Each n In notifications
            list.Add(New NotificationViewModel With {
                .Id = n.Id,
                .コメント = GetComment(n),
                .作成者 = n.作成者,
                .作成日時 = n.作成日時,
                .確認表示 = False,
                .手続き種別 = n.手続き種別,
                .ReadFlg = n.ReadFlg
            })
        Next

        Return list
    End Function

    Private Function GetComment(model As NotificationDetailViewModel) As String
        Dim comment = ""

        If model.コメント Is Nothing Then
            Return comment
        End If

        Dim length = If(model.コメント.Length <= G.MAX_NOTIFICATION_COMMENT, model.コメント.Length, G.MAX_NOTIFICATION_COMMENT)
        Dim suffix = If(model.コメント.Length <= G.MAX_NOTIFICATION_COMMENT, "", "...")
        comment += model.コメント.Substring(0, length) + suffix

        Return comment
    End Function

    Private Function CreateHttpParams(
        type As String,
        year As Integer,
        half As String,
        evaluationUserSEQ As Integer,
        notificationUserSEQ As Integer,
        assessmentEmployeeId As Integer,
        careerPathId As Integer
    ) As String

        Dim careerPath = FindCareerPath(careerPathId)

        If type = G.PROCEDURE_TYPE_TARGET_REMAND Or type = G.PROCEDURE_TYPE_TARGET_APPROVE Or type = G.PROCEDURE_TYPE_TARGET_END Then
            Return String.Format("/Target/TargetSheet?i={0}&h={1}", assessmentEmployeeId, half)

        ElseIf type = G.PROCEDURE_TYPE_TARGET_OPEN Then
            Return String.Format("/Target/TargetSheet?i={0}&h={1}&d=True", assessmentEmployeeId, half)

        ElseIf type = G.PROCEDURE_TYPE_COMPETENCY_REMAND Or type = G.PROCEDURE_TYPE_COMPETENCY_APPROVE Or type = G.PROCEDURE_TYPE_COMPETENCY_END Then
            Return String.Format("/Competency/CompetencySheet?i={0}", assessmentEmployeeId)

        ElseIf type = G.PROCEDURE_TYPE_COMPETENCY_OPEN Then
            Return String.Format("/Competency/CompetencySheet?i={0}&d=True", assessmentEmployeeId)

        ElseIf type = G.PROCEDURE_TYPE_COREVALUE_APPROVE Or type = G.PROCEDURE_TYPE_COREVALUE_END Then
            If careerPath Is Nothing OrElse G.EVALUATION_TYPE_360 = careerPath.コアバリュー設定 Then
                Return String.Format("/CoreValue/CoreValueSheet?assessmentEmployeeId={0}&reviewerId={1}&d=True", assessmentEmployeeId, notificationUserSEQ)
            Else
                Return String.Format("/CoreValue/CoreValueTotal?assessmentEmployeeId={0}&isEdit=True", assessmentEmployeeId)
            End If

        ElseIf type = G.PROCEDURE_TYPE_COREVALUE_OPEN Then
            Return String.Format("/CoreValue/CoreValueSheet?assessmentEmployeeId={0}&reviewerId={1}&d=True", assessmentEmployeeId, notificationUserSEQ)

        ElseIf type = G.PROCEDURE_TYPE_COREVALUE_REMAND1 Then
            Return String.Format("/CoreValue/CoreValueSheet?assessmentEmployeeId={0}&reviewerId={1}&d=False", assessmentEmployeeId, notificationUserSEQ)

        ElseIf type = G.PROCEDURE_TYPE_COREVALUE_REMAND2 Then
            If careerPath Is Nothing OrElse G.EVALUATION_TYPE_360 = careerPath.コアバリュー設定 Then
                Return String.Format("/CoreValue/CoreValueList?CareerPathId={0}&Status=7&year={1}", careerPathId, careerPath.年度)
            Else
                Return String.Format("/CoreValue/CoreValueTotal?assessmentEmployeeId={0}&d=False", assessmentEmployeeId)
            End If

        ElseIf type = G.PROCEDURE_TYPE_TARGET_GOTO_CHECK Or type = G.PROCEDURE_TYPE_COMPETENCY_GOTO_CHECK Then
            Return String.Format("/PersonalProgress/Progress?careerPathId={0}&userSEQ={1}", careerPathId, evaluationUserSEQ)

        ElseIf type = G.PROCEDURE_TYPE_TOTAL Or type = G.PROCEDURE_TYPE_OPEN Then
            Return String.Format("/IntegratedAssessment/Assessment?year={0}&userSEQ={1}&isEdit=False", year, evaluationUserSEQ)

        ElseIf type = G.PROCEDURE_TYPE_DECISION Then
            Return String.Format("/IntegratedAssessment/Assessment?year={0}&userSEQ={1}", year, evaluationUserSEQ)

        ElseIf type = G.PROCEDURE_TYPE_START Then
            Return String.Format("/EmployeeProfile/ChangeAssessment?careerPathId={0}&userSEQ={1}", careerPathId, evaluationUserSEQ)

        End If

        Return ""
    End Function

    Private Function FindCareerPath(careerPathId As Integer) As キャリアパス
        Return db.キャリアパス.Find(careerPathId)
    End Function
End Class
