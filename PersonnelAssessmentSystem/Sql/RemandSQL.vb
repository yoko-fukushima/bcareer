Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class RemandSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("RemandSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly targerSQL As TargetSQL
    Private targetDb As TargetSheetViewModel

    Sub New(db)
        Me.db = db
        userSQL = New UserSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        targerSQL = New TargetSQL(db)
    End Sub

    ' [get] 差戻 
    Public Async Function GetEmptyRemandAsync(
        assessmentEmployeeId As Integer,
        procedureType As String,
        half As Integer
    ) As Task(Of RemandViewModel)
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim user = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)
        Dim name = FormatUtil.UserName(user)

        Dim tableViewCommnent = Await targerSQL.ListTargetDbAsync(assessmentEmployeeId, half)

        Dim シート名 = ""
        If procedureType = G.PROCEDURE_TYPE_TARGET_REMAND Then
            シート名 = "目標管理シート"
        ElseIf procedureType = G.PROCEDURE_TYPE_COMPETENCY_REMAND Then
            シート名 = "コンピテンシーシート"
        End If

        Dim v = New RemandViewModel With {
            .AssessmentEmployeeId = assessmentEmployeeId,
            .Half = half,
            .手続き種別 = procedureType,
            .コメント = "",
            .シート名 = シート名,
            .通知対象者名 = name,
            .TableViewComment = tableViewCommnent
        }

        Return v
    End Function

    ' [get] 差戻 
    Public Async Function GetEmptyRemandCoreValueAsync(
        assessmentEmployeeId As Integer,
        notificationUserSEQ As Integer
    ) As Task(Of RemandViewModel)
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        Dim user = Await userSQL.GetUserDbAsync(notificationUserSEQ)
        Dim name = FormatUtil.UserName(user)

        Dim シート名 = "コアバリューシート"

        Dim v = New RemandViewModel With {
            .AssessmentEmployeeId = assessmentEmployeeId,
            .Half = G.HALF_FIRST,
            .手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_APPROVE,
            .コメント = "",
            .シート名 = シート名,
            .通知対象ユーザーSEQ = notificationUserSEQ,
            .通知対象者名 = name
        }

        Return v
    End Function


    ' [get] 差戻 更新
    Public Async Function UpdateRemandAsync(v As RemandViewModel) As Task(Of お知らせ管理)
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim p = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.AssessmentEmployeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)

        Dim targetService2 = New TargetService(db)
        targetDb = Await targetService2.GetTargetManagementAsync(v.AssessmentEmployeeId, v.Half)

        Dim 通知対象ユーザーSEQ As Integer? = Nothing
        Dim status As Integer = 0
        Dim comment As String = String.Empty
        If v.手続き種別 = G.PROCEDURE_TYPE_TARGET_REMAND Then
            ' 目標管理
            Dim targetLib = New TargetLib(db)
            Await targetLib.Init(a.Id, v.Half)
            Dim targetService = New TargetService(db)
            status = targetService.GetStatus(p, v.Half)
            Select Case status
                Case G.TARGET_STATUS_02_PLAN_END,
                     G.TARGET_STATUS_02_PLAN_END_REMAND

                    通知対象ユーザーSEQ = a.評価対象者SEQ
                    Await targetLib.RemandPlanAsync(v.コメント, v.Half)

                    Dim firstReviewer As ApplicationUser = Await userSQL.GetUserDbAsync(a.一次評価者SEQ)
                    comment = String.Format("あなたの{0}が{1}さんによって差戻されました。", "目標", FormatUtil.UserName(firstReviewer))

                    If p IsNot Nothing AndAlso v.ReviewComment IsNot Nothing Then
                        If IsFirstEvaluator() Then
                            If v.Half = G.HALF_FIRST Then
                                p.目標管理_上期計画_1次差戻コメント = v.ReviewComment
                            ElseIf v.Half = G.HALF_SECOND Then
                                p.目標管理_下期計画_1次差戻コメント = v.ReviewComment
                            End If
                        End If
                    End If

                    For Each row In v.TableViewComment
                        Dim goalTarget = Await targerSQL.GetGoalTargetDbAsync(v.AssessmentEmployeeId, v.Half, row.目標No)
                        goalTarget.共通コメント = row.共通コメント
                    Next

                Case G.TARGET_STATUS_03_PLAN_APPROVAL_END01

                    If a.一次評価者SEQ = a.二次評価者SEQ Then
                        通知対象ユーザーSEQ = a.評価対象者SEQ
                    Else
                        通知対象ユーザーSEQ = a.一次評価者SEQ
                    End If
                    Await targetLib.RemandPlanAsync(v.コメント, v.Half)

                    Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)
                    Dim approval2 As ApplicationUser = Await userSQL.GetUserDbAsync(a.二次評価者SEQ)
                    comment = String.Format("{0}さんの{1}が{2}さんによって差戻されました。", FormatUtil.UserName(emailUser), "目標", FormatUtil.UserName(approval2))

                    If p IsNot Nothing AndAlso v.ReviewComment IsNot Nothing Then
                        If IsSecondEvaluator() Then
                            If v.Half = G.HALF_FIRST Then
                                p.目標管理_上期計画_2次差戻コメント = v.ReviewComment
                            ElseIf v.Half = G.HALF_SECOND Then
                                p.目標管理_下期計画_2次差戻コメント = v.ReviewComment
                            End If
                        End If
                    End If

                    For Each row In v.TableViewComment
                        Dim goalTarget = Await targerSQL.GetGoalTargetDbAsync(v.AssessmentEmployeeId, v.Half, row.目標No)
                        goalTarget.共通コメント = row.共通コメント
                    Next

                Case G.TARGET_STATUS_06_CHECK_END,
                     G.TARGET_STATUS_06_CHECK_END_REMAND

                    通知対象ユーザーSEQ = a.評価対象者SEQ
                    Await targetLib.RemandEvaluationAsync(v.コメント, v.Half)

                    comment = String.Format("あなたの自己評価({0})内容が差戻されました。", "目標")

                    If p IsNot Nothing AndAlso v.ReviewComment IsNot Nothing Then
                        If IsFirstEvaluator() Then
                            If v.Half = G.HALF_FIRST Then
                                p.目標管理_上期評価_1次差戻コメント = v.ReviewComment
                            ElseIf v.Half = G.HALF_SECOND Then
                                p.目標管理_下期評価_1次差戻コメント = v.ReviewComment
                            End If
                        End If
                    End If

                    For Each row In v.TableViewComment
                        Dim goalTarget = Await targerSQL.GetGoalTargetDbAsync(v.AssessmentEmployeeId, v.Half, row.目標No)
                        goalTarget.二次評価者コメント = row.二次評価者コメント
                        goalTarget.評価対象者コメント = row.評価対象者コメント
                    Next

                Case G.TARGET_STATUS_07_CHECK_APPROVAL_END01

                    If a.一次評価者SEQ = a.二次評価者SEQ Then
                        通知対象ユーザーSEQ = a.評価対象者SEQ
                    Else
                        通知対象ユーザーSEQ = a.一次評価者SEQ
                    End If
                    Await targetLib.RemandEvaluationAsync(v.コメント, v.Half)

                    Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)
                    comment = String.Format("{0}さんの自己評価({1})内容が差戻されました", FormatUtil.UserName(emailUser), "目標")

                    If p IsNot Nothing AndAlso v.ReviewComment IsNot Nothing Then
                        If IsSecondEvaluator() Then
                            If v.Half = G.HALF_FIRST Then
                                p.目標管理_上期評価_2次差戻コメント = v.ReviewComment
                            ElseIf v.Half = G.HALF_SECOND Then
                                p.目標管理_下期評価_2次差戻コメント = v.ReviewComment
                            End If
                        End If
                    End If

                    For Each row In v.TableViewComment
                        Dim goalTarget = Await targerSQL.GetGoalTargetDbAsync(v.AssessmentEmployeeId, v.Half, row.目標No)
                        goalTarget.二次評価者コメント = row.二次評価者コメント
                        goalTarget.評価対象者コメント = row.評価対象者コメント
                    Next

                Case Else
                    Throw New ErrorPageException("差戻の不正なステータスです。")

            End Select

        ElseIf v.手続き種別 = G.PROCEDURE_TYPE_COMPETENCY_REMAND Then
            ' コンピテンシー
            Dim competencyService = New CompetencyService(db)
            Dim competencyLib = New CompetencyLib(db)
            Await competencyLib.Init(a.Id)
            status = competencyService.GetStatus(p)
            Select Case status
                Case G.COMPETENCY_STATUS_02_PLAN_END,
                     G.COMPETENCY_STATUS_02_PLAN_END_REMAND

                    通知対象ユーザーSEQ = a.評価対象者SEQ
                    Await competencyLib.RemandPlanAsync(v.コメント)

                    Dim firstReviewer As ApplicationUser = Await userSQL.GetUserDbAsync(a.一次評価者SEQ)
                    comment = String.Format("あなたの{0}が{1} さんによって差戻されました。", "コンピテンシーシート", FormatUtil.UserName(firstReviewer))

                Case G.COMPETENCY_STATUS_03_PLAN_APPROVAL_END01

                    If a.一次評価者SEQ = a.二次評価者SEQ Then
                        通知対象ユーザーSEQ = a.評価対象者SEQ
                    Else
                        通知対象ユーザーSEQ = a.一次評価者SEQ
                    End If

                    Await competencyLib.RemandPlanAsync(v.コメント)

                    Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)
                    Dim approval2 As ApplicationUser = Await userSQL.GetUserDbAsync(a.二次評価者SEQ)
                    comment = String.Format("{0}さんの{1}が{2}さんによって差戻されました。", FormatUtil.UserName(emailUser), "コンピテンシーシート", FormatUtil.UserName(approval2))

                Case G.COMPETENCY_STATUS_06_CHECK_END,
                     G.COMPETENCY_STATUS_06_CHECK_END_REMAND

                    通知対象ユーザーSEQ = a.評価対象者SEQ
                    Await competencyLib.RemandEvaluationAsync(v.コメント)

                    comment = String.Format("あなたの自己評価({0})内容が差戻されました。", "コンピテンシーシート")

                Case G.COMPETENCY_STATUS_07_CHECK_APPROVAL_END01

                    If a.一次評価者SEQ = a.二次評価者SEQ Then
                        通知対象ユーザーSEQ = a.評価対象者SEQ
                    Else
                        通知対象ユーザーSEQ = a.一次評価者SEQ
                    End If

                    Await competencyLib.RemandEvaluationAsync(v.コメント)

                    Dim emailUser As ApplicationUser = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)
                    comment = String.Format("{0}さんの自己評価({1})内容が差戻されました。", FormatUtil.UserName(emailUser), "コンピテンシーシート")
                Case Else
                    Throw New ErrorPageException("差戻の不正なステータスです。")

            End Select
        Else
            Throw New ErrorPageException("差戻の不正なステータスです。")
        End If

        comment = If(String.IsNullOrWhiteSpace(comment), v.コメント, comment)

        Dim n = db.お知らせ管理.Add(New お知らせ管理 With {
            .お知らせ日時 = Now,
            .コメント = comment,
            .確認済みフラグ = False,
            .年度 = c.年度,
            .Half = v.Half,
            .CareerPathId = a.キャリアパスId,
            .AssessmentEmployeeId = a.Id,
            .一次評価者SEQ = a.一次評価者SEQ,
            .二次評価者SEQ = a.二次評価者SEQ,
            .事業所SEQ = a.事業所SEQ,
            .手続き種別 = v.手続き種別,
            .進捗コード = status,
            .評価対象ユーザーSEQ = a.評価対象者SEQ,
            .通知作成ユーザーSEQ = loginUserSEQ,
            .通知対象ユーザーSEQ = 通知対象ユーザーSEQ
        })

        Await db.SaveChangesAsync

        Return n
    End Function

    Private Function IsFirstEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = targetDb.一次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    Private Function IsSecondEvaluator() As Boolean
        Dim userSEQ = HttpContext.Current.User.Identity.GetUserId()
        If userSEQ = targetDb.二次評価者SEQ Then
            Return True
        End If
        Return False
    End Function

    ' [get] 差戻 コアバリュー 更新
    Public Async Function UpdateRemandCoreValueAsync(v As RemandViewModel) As Task(Of お知らせ管理)
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.AssessmentEmployeeId)
        Dim p = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(v.AssessmentEmployeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)

        ' ステータスが06, 07出ない場合、差戻できない
        If Not (p.コアバリュー進捗 = CoreValueStatus._06_CheckEnd Or
            p.コアバリュー進捗 = CoreValueStatus._07_CheckApprovalEnd01) Then
            Throw New ErrorPageException("アクセス権限がありません。")
        End If

        Dim 手続き種別 = G.PROCEDURE_TYPE_COREVALUE_REMAND2
        If loginUserSEQ <> a.一次評価者SEQ And loginUserSEQ = a.二次評価者SEQ Then
            ' 二次評価者のみ
            p.コアバリュー進捗 = CoreValueStatus._06_CheckEnd
            p.コアバリュー評価_2次差戻 = True
            手続き種別 = G.PROCEDURE_TYPE_COREVALUE_REMAND2

            Await coreValueEvaluationSQL.UpdateSecondCoreValueRemandAsync(
                v.AssessmentEmployeeId,
                a.評価対象者SEQ,
                v.コメント
            )

        ElseIf loginUserSEQ = a.一次評価者SEQ Then
            ' 一次評価者
            p.コアバリュー進捗 = CoreValueStatus._05_Check
            p.コアバリュー評価_1次差戻 = True
            手続き種別 = G.PROCEDURE_TYPE_COREVALUE_REMAND1

            Await coreValueEvaluationSQL.UpdateFirstCoreValueRemandAsync(
                v.AssessmentEmployeeId,
                a.評価対象者SEQ,
                v.コメント
            )
        End If

        Dim targetUser = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)
        ' お知らせレコードを追加する
        Dim n = db.お知らせ管理.Add(New お知らせ管理 With {
            .お知らせ日時 = Now,
            .コメント = String.Format("{0}さんの自己評価({1})内容が差戻されました。", FormatUtil.UserName(targetUser), "コアバリュー"),
            .確認済みフラグ = False,
            .年度 = c.年度,
            .Half = v.Half,
            .CareerPathId = a.キャリアパスId,
            .AssessmentEmployeeId = a.Id,
            .一次評価者SEQ = a.一次評価者SEQ,
            .二次評価者SEQ = a.二次評価者SEQ,
            .事業所SEQ = a.事業所SEQ,
            .手続き種別 = 手続き種別,
            .進捗コード = -1,
            .評価対象ユーザーSEQ = a.評価対象者SEQ,
            .通知作成ユーザーSEQ = loginUserSEQ,
            .通知対象ユーザーSEQ = v.通知対象ユーザーSEQ
        })

        Await db.SaveChangesAsync

        Return n
    End Function
End Class
