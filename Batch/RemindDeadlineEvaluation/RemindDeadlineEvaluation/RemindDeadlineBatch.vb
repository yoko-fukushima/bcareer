Imports log4net
Imports log4net.Config

Module RemindDeadlineBatch

    Private ReadOnly log As ILog = LogManager.GetLogger(GetType(RemindDeadlineBatch))
    Private Declare Auto Function ShowWindow Lib "user32.dll" (ByVal hWnd As IntPtr, ByVal nCmdShow As Integer) As Boolean
    Private Declare Auto Function GetConsoleWindow Lib "kernel32.dll" () As IntPtr
    Private Const SW_HIDE As Integer = 0

    Sub Main()
        XmlConfigurator.Configure(New System.IO.FileInfo("log4net.config"))
        log.Info("Application launched successfully!")

        Dim hWndConsole As IntPtr
        hWndConsole = GetConsoleWindow()
        ShowWindow(hWndConsole, SW_HIDE)

        Try
            Dim db = New BCareer()
            Dim today = Now
            Dim currentTimeSpanBefore = Today.TimeOfDay.Add(New TimeSpan(0, -7, 0))
            Dim currentTimeSpanAfter = today.TimeOfDay.Add(New TimeSpan(0, 7, 0))
            Dim remind1WeekDate = today.AddDays(7)
            Dim remind3DayDate = today.AddDays(3)
            Dim remind1DayDate = today.AddDays(1)
            Dim comment = String.Empty
            Dim param0 = String.Empty
            Dim param1 = String.Empty
            Dim half = 0

            Dim query = From careerpath In db.キャリアパス
                        Join deadline In db.CareerPathDeadlines On careerpath.Id Equals deadline.CareerPathId And careerpath.評価回数 Equals deadline.EvaluatingGoals
                        Join setting In db.年度評価個人設定 On careerpath.Id Equals setting.キャリアパスId
                        Join evalProgress In db.年度評価個人進捗 On setting.Id Equals evalProgress.年度評価個人設定Id
                        Join user In db.AspNetUsers On user.Id Equals setting.評価対象者SEQ And user.事業所SEQ Equals careerpath.事業所SEQ
                        Where currentTimeSpanBefore < deadline.NoticeTime AndAlso deadline.NoticeTime < currentTimeSpanAfter

            Dim remindNotices = query.ToList()

            For Each notice In remindNotices
                If notice.deadline.Remind1Week AndAlso notice.deadline.TargetDeadline.HasValue AndAlso notice.deadline.TargetDeadline.Value.Date = remind1WeekDate.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 2 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 2 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "1週間前"
                    param1 = remind1WeekDate
                    comment = String.Format("目標管理の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.Remind3Day AndAlso notice.deadline.TargetDeadline.HasValue AndAlso notice.deadline.TargetDeadline.Value.Date = remind3DayDate.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 2 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 2 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "3日前"
                    param1 = remind3DayDate
                    comment = String.Format("目標管理の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.Remind1Day AndAlso notice.deadline.TargetDeadline.HasValue AndAlso notice.deadline.TargetDeadline.Value.Date = remind1DayDate.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 2 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 2 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "1日前"
                    param1 = remind1DayDate
                    comment = String.Format("目標管理の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.RemindToday AndAlso notice.deadline.TargetDeadline.HasValue AndAlso notice.deadline.TargetDeadline.Value.Date = today.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 2 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 2 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "当日"
                    param1 = today
                    comment = String.Format("目標管理の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If

                If notice.deadline.Remind1Week AndAlso notice.deadline.TargetEvaluationDeadline.HasValue AndAlso notice.deadline.TargetEvaluationDeadline.Value.Date = remind1WeekDate.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 5 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 5 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "1週間前"
                    param1 = remind1WeekDate
                    comment = String.Format("目標管理自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.Remind3Day AndAlso notice.deadline.TargetEvaluationDeadline.HasValue AndAlso notice.deadline.TargetEvaluationDeadline.Value.Date = remind3DayDate.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 5 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 5 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "3日前"
                    param1 = remind3DayDate
                    comment = String.Format("目標管理自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.Remind1Day AndAlso notice.deadline.TargetEvaluationDeadline.HasValue AndAlso notice.deadline.TargetEvaluationDeadline.Value.Date = remind1DayDate.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 5 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 5 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "1日前"
                    param1 = remind1DayDate
                    comment = String.Format("目標管理自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.RemindToday AndAlso notice.deadline.TargetEvaluationDeadline.HasValue AndAlso notice.deadline.TargetEvaluationDeadline.Value.Date = today.Date AndAlso
                    ((notice.evalProgress.目標管理_上期進捗 <= 5 AndAlso notice.deadline.Half = 1) OrElse
                        (notice.evalProgress.目標管理_下期進捗 <= 5 AndAlso notice.deadline.Half = 2)) Then

                    param0 = "当日"
                    param1 = today
                    comment = String.Format("目標管理自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)
                    half = notice.deadline.Half

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If

                If notice.deadline.Remind1Week AndAlso notice.deadline.CmpCoreEvaluationDeadline.HasValue AndAlso notice.deadline.CmpCoreEvaluationDeadline.Value.Date = remind1WeekDate.Date AndAlso notice.deadline.Half = 1 AndAlso
                    (notice.evalProgress.コアバリュー進捗 <= 5 OrElse notice.evalProgress.コンピテンシー進捗 <= 5) Then

                    param0 = "1週間前"
                    param1 = remind1WeekDate
                    comment = String.Format("コアバリューとコンピテンシー自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.Remind3Day AndAlso notice.deadline.CmpCoreEvaluationDeadline.HasValue AndAlso notice.deadline.CmpCoreEvaluationDeadline.Value.Date = remind3DayDate.Date AndAlso notice.deadline.Half = 1 AndAlso
                    (notice.evalProgress.コアバリュー進捗 <= 5 OrElse notice.evalProgress.コンピテンシー進捗 <= 5) Then

                    param0 = "3日前"
                    param1 = remind3DayDate
                    comment = String.Format("コアバリューとコンピテンシー自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.Remind1Day AndAlso notice.deadline.CmpCoreEvaluationDeadline.HasValue AndAlso notice.deadline.CmpCoreEvaluationDeadline.Value.Date = remind1DayDate.Date AndAlso notice.deadline.Half = 1 AndAlso
                    (notice.evalProgress.コアバリュー進捗 <= 5 OrElse notice.evalProgress.コンピテンシー進捗 <= 5) Then

                    param0 = "1日前"
                    param1 = remind1DayDate
                    comment = String.Format("コアバリューとコンピテンシー自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If
                If notice.deadline.RemindToday AndAlso notice.deadline.CmpCoreEvaluationDeadline.HasValue AndAlso notice.deadline.CmpCoreEvaluationDeadline.Value.Date = today.Date AndAlso notice.deadline.Half = 1 AndAlso
                    (notice.evalProgress.コアバリュー進捗 <= 5 OrElse notice.evalProgress.コンピテンシー進捗 <= 5) Then

                    param0 = "当日"
                    param1 = today
                    comment = String.Format("コアバリューとコンピテンシー自己評価の提出期限{0}となりました。{1}までに提出してください。", param0, param1)

                    CreateNotification(db,
                                       notice.evalProgress,
                                       notice.careerpath.事業所SEQ,
                                       notice.careerpath.年度,
                                       notice.user.Id,
                                       notice.user.Id,
                                       notice.setting.一次評価者SEQ,
                                       notice.setting.二次評価者SEQ,
                                       comment,
                                       notice.careerpath.Id,
                                       notice.setting.Id,
                                       notice.deadline.Half
                    )
                End If

            Next
        Catch ex As Exception
            log.Error("Error: " & ex.Message)
        End Try

        log.Info("Application completed!")
    End Sub

    Private Sub CreateNotification(db As BCareer,
                                   evalProgress As 年度評価個人進捗,
                                   事業所SEQ As Integer,
                                   年度 As Integer,
                                   receivedId As Integer,
                                   evaluateId As Integer,
                                   firstEvaluateId As Integer,
                                   secondEvaluateId As Integer,
                                   comment As String,
                                   careerPathId As Integer,
                                   settingId As Integer,
                                   half As Integer
        )
        Dim status = GetStatus(evalProgress)

        Dim newRecord = db.お知らせ管理.Add(New お知らせ管理 With {
            .事業所SEQ = 事業所SEQ,
            .年度 = 年度,
            .お知らせ日時 = Now,
            .通知対象ユーザーSEQ = receivedId,
            .通知作成ユーザーSEQ = Nothing,
            .評価対象ユーザーSEQ = evaluateId,
            .一次評価者SEQ = firstEvaluateId,
            .二次評価者SEQ = secondEvaluateId,
            .確認済みフラグ = False,
            .手続き種別 = Nothing,
            .コメント = comment,
            .CareerPathId = careerPathId,
            .進捗コード = status,
            .AssessmentEmployeeId = settingId,
            .Half = half
        })

        db.SaveChanges()
    End Sub

    Private Function GetStatus(progressDb As 年度評価個人進捗) As Integer
        ' 進捗
        Dim 進捗 = progressDb.コンピテンシー進捗

        ' 差戻
        Dim 計画_1次差戻 = progressDb.コンピテンシー計画_1次差戻
        Dim 計画_2次差戻 = progressDb.コンピテンシー計画_2次差戻
        Dim 評価_1次差戻 = progressDb.コンピテンシー評価_1次差戻
        Dim 評価_2次差戻 = progressDb.コンピテンシー評価_2次差戻

        ' 評価公開
        Dim 評価公開 = progressDb.コンピテンシー評価公開

        Dim status = GetStatus(進捗, 計画_1次差戻, 計画_2次差戻, 評価_1次差戻, 評価_2次差戻, 評価公開)

        Return status
    End Function

    Private Function GetStatus(
        progress As Integer,
        isPlanRemand1 As Boolean,
        isPlanRemand2 As Boolean,
        isCheckRemand1 As Boolean,
        isCheckRemand2 As Boolean,
        isOpen As Boolean
    ) As Integer

        Dim status = G.COMPETENCY_STATUS_01_PLAN

        If isOpen Then
            status = G.COMPETENCY_STATUS_10_ASSESSMENT_OPEN

        ElseIf progress = CompetencyStatus._00_Init Then
            status = G.COMPETENCY_STATUS_00_INIT

        ElseIf progress = CompetencyStatus._01_Plan Then
            status = G.COMPETENCY_STATUS_01_PLAN
            If isPlanRemand1 Then
                status = G.COMPETENCY_STATUS_01_PLAN_REMAND
            End If

        ElseIf progress = CompetencyStatus._02_PlanEnd Then
            status = G.COMPETENCY_STATUS_02_PLAN_END
            If isPlanRemand2 Then
                status = G.COMPETENCY_STATUS_02_PLAN_END_REMAND
            End If

        ElseIf progress = CompetencyStatus._03_PlanApprovalEnd01 Then
            status = G.COMPETENCY_STATUS_03_PLAN_APPROVAL_END01

        ElseIf progress = CompetencyStatus._04_PlanApprovalEnd02 Then
            status = G.COMPETENCY_STATUS_04_PLAN_APPROVAL_END02

        ElseIf progress = CompetencyStatus._05_Check Then
            status = G.COMPETENCY_STATUS_05_CHECK
            If isCheckRemand1 Then
                status = G.COMPETENCY_STATUS_05_CHECK_REMAND
            End If

        ElseIf progress = CompetencyStatus._06_CheckEnd Then
            status = G.COMPETENCY_STATUS_06_CHECK_END
            If isCheckRemand2 Then
                status = G.COMPETENCY_STATUS_06_CHECK_END_REMAND
            End If

        ElseIf progress = CompetencyStatus._07_CheckApprovalEnd01 Then
            status = G.COMPETENCY_STATUS_07_CHECK_APPROVAL_END01

        ElseIf progress = CompetencyStatus._08_CheckApprovalEnd02 Then
            status = G.COMPETENCY_STATUS_08_CHECK_APPROVAL_END02

        ElseIf progress = CompetencyStatus._09_AssessmentEnd Then
            status = G.COMPETENCY_STATUS_09_ASSESSMENT_END

        End If

        Return status
    End Function

    Private Enum CompetencyStatus
        _00_Init = 0
        _01_Plan = 1
        _02_PlanEnd = 2
        _03_PlanApprovalEnd01 = 3
        _04_PlanApprovalEnd02 = 4
        _05_Check = 5
        _06_CheckEnd = 6
        _07_CheckApprovalEnd01 = 7
        _08_CheckApprovalEnd02 = 8
        _09_AssessmentEnd = 9
    End Enum
End Module
