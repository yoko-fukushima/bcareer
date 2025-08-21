Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class AssessmentProgressSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("AssessmentProgressSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly targetSQL As TargetSQL
    Private ReadOnly competencySQL As CompetencySQL
    Private ReadOnly notificationSQL As NotificationSQL

    Class AssessmentModel
        Public Property E As 年度評価個人設定
        Public Property P As 年度評価個人進捗
    End Class

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
        employeeSQL = New EmployeeSQL(db)
        userSQL = New UserSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        targetSQL = New TargetSQL(db)
        competencySQL = New CompetencySQL(db)
        notificationSQL = New NotificationSQL(db)
    End Sub

    ' [get] 進捗
    Public Async Function GetAssessmentProgressDbAsync(assessmentEmployeeId As Integer) As Task(Of 年度評価個人進捗)
        Dim a = Await db.年度評価個人進捗.FindAsync(assessmentEmployeeId)
        If a Is Nothing Then
            Throw New ResourceNotFoundException("年度評価個人進捗が存在しません。")
        End If

        Return a
    End Function

    ' [list] 進捗
    Public Async Function ListAssessmentProgressDbAsync(careerPathId As Integer) As Task(Of List(Of 年度評価個人進捗))
        Dim employees = Await assessmentEmployeeSQL.ListAssessmentEmployeeDbAsync(careerPathId)
        Dim ids = employees.Select(Function(m) m.Id)
        Dim list = Await db.年度評価個人進捗.Where(Function(m) ids.Contains(m.年度評価個人設定Id)).ToListAsync

        Return list
    End Function

    ' [get] 進捗一覧
    Public Async Function GetAssessmentProgressAsync(assessmentEmploeeId As Integer) As Task(Of AssessmentProgressViewModel)
        Dim p = Await GetAssessmentProgressDbAsync(assessmentEmploeeId)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmploeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)

        Dim v = New AssessmentProgressViewModel With {
            .年度評価個人設定Id = p.年度評価個人設定Id,
            .目標管理_上期進捗 = p.目標管理_上期進捗,
            .目標管理_下期進捗 = p.目標管理_下期進捗,
            .コンピテンシー進捗 = p.コンピテンシー進捗,
            .コアバリュー進捗 = p.コアバリュー進捗,
            .目標管理_上期評価公開 = p.目標管理_上期評価公開,
            .目標管理_下期評価公開 = p.目標管理_下期評価公開,
            .コンピテンシー評価公開 = p.コンピテンシー評価公開,
            .コアバリュー評価公開 = p.コアバリュー評価公開,
            .総合評価公開 = p.総合評価公開,
            .コンピテンシー評価フラグ = c.コンピテンシー評価フラグ,
            .コアバリュー評価フラグ = c.コアバリュー評価フラグ,
            .目標達成を評価フラグ = c.目標達成を評価フラグ,
            .目標管理評価回数 = c.目標管理評価回数,
            .isFinished = IsFinished(p, c)
        }

        Return v
    End Function

    ' [get] 進捗一覧
    Private Function IsFinished(p As 年度評価個人進捗, c As キャリアパス) As Boolean
        If c.目標達成を評価フラグ Then
            If p.目標管理_下期進捗 < TargetStatus._09_AssessmentEnd Then
                Return False
            End If
        End If

        If c.コンピテンシー評価フラグ Then
            If p.コンピテンシー進捗 < CompetencyStatus._09_AssessmentEnd Then
                Return False
            End If
        End If

        If c.コアバリュー評価フラグ Then
            If p.コアバリュー進捗 < CoreValueStatus._09_AssessmentEnd Then
                Return False
            End If
        End If

        Return True
    End Function

    Private Async Function ListAssessmentDbAsync(careerPathId As Integer) As Task(Of List(Of AssessmentModel))
        Dim query = From progress In db.年度評価個人進捗
                    Join employee In db.年度評価個人設定 On progress.年度評価個人設定Id Equals employee.Id
                    Where employee.キャリアパスId = careerPathId
                    Select New AssessmentModel With {
                        .E = employee,
                        .P = progress
                    }

        Dim list = Await query.ToListAsync

        Return list
    End Function

    Public Async Function ListCareerPathOptionByUserAsync(corpSEQ As Integer, userSEQ As Integer) As Task(Of List(Of SelectListItem))
        Dim query = From employee In assessmentEmployeeSQL.QueryListAssessmentEmployee(corpSEQ)
                    Join progress In db.年度評価個人進捗 On employee.Id Equals progress.年度評価個人設定Id
                    Join c In db.キャリアパス On employee.キャリアパスId Equals c.Id
                    Where employee.評価対象者SEQ = userSEQ
                    Select c

        Dim careerPaths = Await query.ToListAsync
        ' 総合評価回数が1回の場合は2回目の評価は表示しない
        careerPaths = careerPaths.FindAll(Function(m) Not (m.評価回数設定 = 1 And m.評価回数 = 2)).ToList


        Dim list = New List(Of SelectListItem)

        For Each careerPath In careerPaths
            If careerPath.年度 <> 0 Then
                list.Add(New SelectListItem With {
                    .Text = String.Format("{0}-{1}-{2}", careerPath.キャリアパス名, careerPath.年度, careerPath.評価回数),
                    .Value = careerPath.Id
                })
            End If
        Next

        Return list
    End Function


    ' [list] 進捗一覧
    Public Async Function ListAssessmentProgressAsync(careerPathId As Integer) As Task(Of List(Of AssessmentProgressTableViewModel))
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        ' ユーザを取得
        Dim employees = Await employeeSQL.ListEmployeesAsync(c.事業所SEQ, True)
        Dim mapId2User = Await employeeSQL.DictId2EmployeesWithDeletedAsync(c.事業所SEQ)

        ' 社員を取得
        Dim assessments = Await assessmentEmployeeSQL.ListAssessmentEmployeeDbAsync(careerPathId)
        Dim mapId2Assessment = New Dictionary(Of Integer, 年度評価個人設定)
        For Each a In assessments
            mapId2Assessment(a.評価対象者SEQ) = a
        Next

        ' 進捗を取得
        Dim progresses = Await ListAssessmentDbAsync(careerPathId)
        Dim mapId2Progress = New Dictionary(Of Integer, AssessmentModel)
        For Each p In progresses
            mapId2Progress(p.E.評価対象者SEQ) = p
        Next

        ' 総合評価を取得
        Dim integrateds = Await ListAssessmentDbAsync(c.事業所SEQ, c.年度)
        Dim mapUserId2Integrated = New Dictionary(Of Integer, 年度総合評価)
        For Each integrated In integrateds
            mapUserId2Integrated(integrated.評価対象者SEQ) = integrated
        Next

        ' ユーザと評価を結合
        Dim list = New List(Of AssessmentProgressTableViewModel)
        For Each employee In employees
            If mapId2Progress.ContainsKey(employee.UserSEQ) Then
                ' 進捗評価が開始されている場合
                Dim a = mapId2Progress(employee.UserSEQ)
                Dim 昇給査定進捗 = ""
                If mapUserId2Integrated.ContainsKeyNullable(employee.UserSEQ) Then
                    Dim ia = mapUserId2Integrated(employee.UserSEQ)
                    If IsEndAssessment(c, ia, a.P) Then
                        昇給査定進捗 = "〇"
                    End If
                End If

                list.Add(New AssessmentProgressTableViewModel With {
                    .年度評価個人設定Id = a.E.Id,
                    .ユーザSEQ = employee.UserSEQ,
                    .氏名 = FormatUtil.UserName(employee.UserSEQ, mapId2User),
                    .社員番号 = employee.社員番号,
                    .部署 = employee.部署,
                    .目標管理_上期進捗 = If(c.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT AndAlso c.目標達成を評価フラグ, StatusUtil.GetStatusStr(a.P.目標管理_上期進捗), "-"),
                    .目標管理_下期進捗 = If(c.目標達成を評価フラグ, StatusUtil.GetStatusStr(a.P.目標管理_下期進捗), "-"),
                    .コンピテンシー進捗 = If(c.コンピテンシー評価フラグ, StatusUtil.GetStatusStr(a.P.コンピテンシー進捗), "-"),
                    .コアバリュー進捗 = If(c.コアバリュー評価フラグ, StatusUtil.GetStatusStr(a.P.コアバリュー進捗), "-"),
                    .目標管理_上期進捗コード = a.P.目標管理_上期進捗,
                    .目標管理_下期進捗コード = a.P.目標管理_下期進捗,
                    .コンピテンシー進捗コード = a.P.コンピテンシー進捗,
                    .コアバリュー進捗コード = a.P.コアバリュー進捗,
                    .評価開始 = "〇",
                    .昇給査定進捗 = 昇給査定進捗,
                    .評価開始状態 = AssessmentProgressTableViewModel.STATUS_04_START
                })
            ElseIf mapId2Assessment.ContainsKey(employee.UserSEQ) Then
                ' 評価が開始されている場合
                Dim a = mapId2Assessment(employee.UserSEQ)
                Dim 評価開始状態 = AssessmentProgressTableViewModel.STATUS_03_WAIT_ADD
                Try
                    CheckCreateOrError(a)
                Catch ex As ErrorPageException
                    評価開始状態 = AssessmentProgressTableViewModel.STATUS_02_WAIT_SETTING
                End Try

                list.Add(New AssessmentProgressTableViewModel With {
                    .年度評価個人設定Id = a.Id,
                    .ユーザSEQ = employee.UserSEQ,
                    .氏名 = FormatUtil.UserName(employee.UserSEQ, mapId2User),
                    .社員番号 = employee.社員番号,
                    .部署 = employee.部署,
                    .評価開始状態 = 評価開始状態
                })
            Else
                ' 評価が開始されていない場合
                ' - 現在設定されているキャリアパスコードが異なる場合は、表示しない
                If employee.キャリアパスコード <> c.コード Then
                    Continue For
                End If
                ' - 削除されている場合は、表示しない
                If employee.削除フラグ Then
                    Continue For
                End If
                list.Add(New AssessmentProgressTableViewModel With {
                    .年度評価個人設定Id = 0,
                    .ユーザSEQ = employee.UserSEQ,
                    .氏名 = FormatUtil.UserName(employee.UserSEQ, mapId2User),
                    .社員番号 = employee.社員番号,
                    .評価開始状態 = AssessmentProgressTableViewModel.STATUS_01_WAIT_START
                })
            End If
        Next

        Return list
    End Function

    Private Function IsEndAssessment(c As キャリアパス, ia As 年度総合評価, p As 年度評価個人進捗) As Boolean
        If c.目標達成を評価フラグ Then
            If Not (p.目標管理_下期進捗 >= TargetStatus._09_AssessmentEnd) Then
                Return False
            End If
        End If

        If c.コンピテンシー評価フラグ Then
            If Not (p.コンピテンシー進捗 >= CompetencyStatus._09_AssessmentEnd) Then
                Return False
            End If
        End If

        If c.コアバリュー評価フラグ Then
            If Not (p.コアバリュー進捗 >= CoreValueStatus._09_AssessmentEnd) Then
                Return False
            End If
        End If

        If Not ia.IsEdit Then
            Return False
        End If

        Return True
    End Function

    Private Async Function ListAssessmentDbAsync(corpSEQ As Integer, Optional year As Integer? = Nothing) As Task(Of List(Of 年度総合評価))
        ' integratedAssessmentSQLに置きたいが、循環参照するためこちらに定義

        Dim q = db.年度総合評価.Where(Function(m) m.事業所SEQ = corpSEQ)
        If year Is Nothing Then
            q = q.Where(Function(m) m.年度 = year)
        End If

        Dim a = Await q.ToListAsync

        Return a
    End Function

    ' [create] 進捗
    Public Async Function CreateAssessmentProgressesAsync(careerPathId As Integer, uri As String) As Task
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim users = Await ListAssessmentProgressAsync(careerPathId)

        Dim mapId2User = Await userSQL.DictId2UserWithDeletedAsync(c.事業所SEQ)

        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 評価が開始できる状態
            For Each user In users
                If user.評価開始状態 = AssessmentProgressTableViewModel.STATUS_03_WAIT_ADD Then
                    Dim e = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(user.年度評価個人設定Id)
                    Await CreateAssessmentProgressDbAsync(user.年度評価個人設定Id)

                    ' お知らせ作成
                    Await CreateStartNotificationAsync(c, e)

                    ' メール送信
                    If mapId2User.ContainsKeyNullable(user.ユーザSEQ) Then
                        Dim u = mapId2User(user.ユーザSEQ)
                        If u.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
                            Await MailUtil.SendStartAnnualEvaluationEmail(uri, c.Id, c.年度, c.評価回数, user.氏名, u.Email)
                        End If
                    End If
                End If
            Next

            ' コミット
            transaction.Complete()
        End Using
    End Function

    ' [create] 進捗
    Public Async Function CreateAssessmentProgressAsync(assessmentEmployeeId As Integer, uri As String) As Task
        Dim e = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        CheckCreateOrError(e)

        Await CreateAssessmentProgressDbAsync(assessmentEmployeeId)

        ' お知らせ作成
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(e.キャリアパスId)
        Await CreateStartNotificationAsync(c, e)

        ' メール送信
        Dim user = Await userSQL.GetUserWithDeletedDbAsync(e.評価対象者SEQ)
        If user.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
            Await MailUtil.SendStartAnnualEvaluationEmail(uri, c.Id, c.年度, c.評価回数, FormatUtil.UserName(user), user.Email)
        End If
    End Function

    Private Async Function CreateStartNotificationAsync(c As キャリアパス, e As 年度評価個人設定) As Task
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        Dim message = String.Format("{0}年度{1}回目のシートの入力ができるようになりました。こちらをクリックすると該当年度のシートが確認できます。", c.年度, c.評価回数)
        Await notificationSQL.CreateNotificationAsync(
            c.事業所SEQ,
            c.年度,
            message,
            loginUserSEQ,
            e.評価対象者SEQ,
            e.評価対象者SEQ,
            e.一次評価者SEQ,
            e.二次評価者SEQ,
            G.PROCEDURE_TYPE_START,
            assessmentEmployeeId:=e.Id,
            careerPathId:=c.Id
        )
    End Function

    ' [create] 進捗
    Private Async Function CreateAssessmentProgressDbAsync(assessmentEmployeeId As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            db.年度評価個人進捗.Add(New 年度評価個人進捗 With {
                .年度評価個人設定Id = assessmentEmployeeId,
                .目標管理_上期進捗 = TargetStatus._00_Init,
                .目標管理_下期進捗 = TargetStatus._00_Init,
                .コンピテンシー進捗 = CompetencyStatus._00_Init,
                .コアバリュー進捗 = CoreValueStatus._05_Check,
                .目標管理_上期評価公開 = False,
                .目標管理_下期評価公開 = False,
                .コンピテンシー評価公開 = False,
                .コアバリュー評価公開 = False,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })

            Await targetSQL.CreateTargetManagementAsync(assessmentEmployeeId, G.HALF_FIRST)
            Await targetSQL.CreateTargetManagementAsync(assessmentEmployeeId, G.HALF_SECOND)
            Await competencySQL.CreateCompetencySheet(assessmentEmployeeId)

            Await db.SaveChangesAsync

            ' コミット
            transaction.Complete()
        End Using
    End Function

    Public Function CheckCreateOrError(e As 年度評価個人設定) As Boolean
        ' 評価必要ではない
        If Not e.評価必要フラグ Then
            Throw New ErrorPageException("評価が不要に設定されています。")
        End If

        ' 1、2次評価者が設定されていない
        If e.一次評価者SEQ Is Nothing Or e.二次評価者SEQ Is Nothing Then
            Throw New ErrorPageException("評価者が指定されていません。")
        End If

        ' 期初ステージが設定されていない
        If e.期初ステージ Is Nothing Or e.期初ランク Is Nothing Then
            Throw New ErrorPageException("期初ステージ・ランクが指定されていません。")
        End If

        Return True
    End Function

    ' [update] 進捗
    Public Async Function UpdateAssessmentProgressAsync(v As AssessmentProgressViewModel) As Task
        Dim pDb = Await GetAssessmentProgressDbAsync(v.年度評価個人設定Id)
        Dim aDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(v.年度評価個人設定Id)
        Dim cDb = Await careerPathSQL.GetCareerPathDbAsync(aDb.キャリアパスId)

        If cDb.目標達成を評価フラグ Then
            If cDb.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                pDb.目標管理_上期進捗 = v.目標管理_上期進捗
                pDb.目標管理_上期評価公開 = v.目標管理_上期評価公開
            End If

            pDb.目標管理_下期進捗 = v.目標管理_下期進捗
            pDb.目標管理_下期評価公開 = v.目標管理_下期評価公開
        End If

        If cDb.コンピテンシー評価フラグ Then
            pDb.コンピテンシー進捗 = v.コンピテンシー進捗
            pDb.コンピテンシー評価公開 = v.コンピテンシー評価公開
        End If

        If cDb.コアバリュー評価フラグ Then
            pDb.コアバリュー進捗 = v.コアバリュー進捗
            pDb.コアバリュー評価公開 = v.コアバリュー評価公開
        End If

        pDb.総合評価公開 = v.総合評価公開

        Await db.SaveChangesAsync
    End Function

    Public Async Function ReAssesmentAsync(assessmentEmployeeId As Integer) As Task
        Dim a = Await GetAssessmentProgressDbAsync(assessmentEmployeeId)

        a.目標管理_上期進捗 = 8
        a.目標管理_下期進捗 = 8
        a.コンピテンシー進捗 = 8
        a.コアバリュー進捗 = 8

        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteAssessmentAsync(assessmentEmployeeId As Integer) As Task
        Dim progress = Await GetAssessmentProgressDbAsync(assessmentEmployeeId)
        db.年度評価個人進捗.Remove(progress)
    End Function
End Class

