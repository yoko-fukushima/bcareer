Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Transactions

Public Class TargetSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("TargetSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly gradeSQL As GradeSQL

    Sub New(db)
        Me.db = db
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        userSQL = New UserSQL(db)
        gradeSQL = New GradeSQL(db)
    End Sub

    ' [get] 目標評価管理 DB
    Public Async Function GetTargetManagementDbAsync(annualEvaluationId As Integer, half As Integer) As Task(Of 目標評価管理)
        Dim target = Await db.目標評価管理.FindAsync(annualEvaluationId, half)
        If target Is Nothing Then
            Throw New ResourceNotFoundException("目標評価管理が存在しません。")
        End If

        Return target
    End Function

    ' [get] 目標評価 DB
    Public Async Function GetTargetDbAsync(targeEvaluationtId As Integer) As Task(Of 目標評価)
        Dim target = Await db.目標評価.FindAsync(targeEvaluationtId)
        If target Is Nothing Then
            Throw New ResourceNotFoundException("目標評価が存在しません。")
        End If
        Return target
    End Function

    ' [list] 目標評価 DB
    Public Async Function ListTargetDbAsync(assessmentEvaluationId As Integer, half As Integer) As Task(Of List(Of 目標評価))
        Dim targets = Await (From a In db.目標評価 Where a.年度評価個人設定Id = assessmentEvaluationId And a.期 = half).ToListAsync
        Return targets
    End Function

    Public Async Function GetGoalTargetDbAsync(assessmentEvaluationId As Integer, half As Integer, rowNo As Integer) As Task(Of 目標評価)
        Dim targets = Await (From a In db.目標評価 Where a.年度評価個人設定Id = assessmentEvaluationId And a.期 = half And a.目標No = rowNo).FirstOrDefaultAsync
        Return targets
    End Function

    Public Async Function GetMiddleTargetDbAsync(personalSettingId As Integer) As Task(Of キャリアパス)
        Dim target = Await (From career In db.キャリアパス
                            Join setting In db.年度評価個人設定
                                 On career.Id Equals setting.キャリアパスId
                            Where setting.Id = personalSettingId
                            Select career).FirstOrDefaultAsync()
        Return target
    End Function

    Public Async Function GetTargetSavedCommentDbAsync(assessmentEvaluationId As Integer, half As Integer) As Task(Of List(Of SavedCommentViewModel))
        Dim listComment = Await (From goalEval In db.目標評価
                                 Join evalSetting In db.年度評価個人設定 On goalEval.年度評価個人設定Id Equals evalSetting.Id
                                 Join grageTarget In db.グレード目標上期 On evalSetting.キャリアパスId Equals grageTarget.キャリアパスId _
                                    And goalEval.評価対象者評価グレード Equals grageTarget.グレードNo
                                 Where goalEval.年度評価個人設定Id = assessmentEvaluationId And goalEval.期 = half
                                 Select New SavedCommentViewModel With {
                                     .目標No = goalEval.目標No,
                                     .目標設定具体的目標 = goalEval.目標設定具体的目標,
                                     .評価対象者コメント = goalEval.評価対象者コメント,
                                     .名前 = grageTarget.名前
                                 }).ToListAsync()

        Return listComment

    End Function

    ' [list] 目標評価達成基準 DB
    Public Async Function ListTargetAchievementDbAsync(targeEvaluationtId As Integer, maxNo As Integer) As Task(Of List(Of 目標評価達成基準))
        Dim targets = Await (From a In db.目標評価達成基準
                             Where a.目標評価Id = targeEvaluationtId
                             Where a.達成基準No <= maxNo).ToListAsync
        Return targets
    End Function

    ' [list] 目標評価達成基準 DB
    Public Async Function ListTargetAchievementDbAsync(targeEvaluationtIds As List(Of Integer), maxNo As Integer) As Task(Of List(Of 目標評価達成基準))
        Dim targets = Await (From a In db.目標評価達成基準
                             Where targeEvaluationtIds.Contains(a.目標評価Id)
                             Where a.達成基準No <= maxNo
                             Order By a.目標評価Id, a.達成基準No).ToListAsync
        Return targets
    End Function

    Public Function GetAchievemenName(no As Integer, グレード一覧 As List(Of SelectListItem)) As String
        ' 達成度名
        Dim s = ""
        Dim 達成度グレード = グレード一覧.Find(Function(m) m.Value = no)
        If 達成度グレード IsNot Nothing Then
            s = 達成度グレード.Text
        End If

        Return s
    End Function

    ' [get] 目標評価
    Public Async Function GetTargetAsync(id As Integer) As Task(Of TargetViewModel)
        Dim t = Await GetTargetDbAsync(id)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(t.年度評価個人設定Id)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)

        ' グレード
        Dim グレード一覧 As List(Of SelectListItem)
        Dim グレード数 = c.目標上期グレード数
        If t.期 = G.HALF_FIRST Then
            グレード一覧 = Await gradeSQL.ListTargetFirstOptionsAsync(a.キャリアパスId)
            グレード数 = c.目標上期グレード数
        Else
            グレード一覧 = Await gradeSQL.ListTargetSecondOptionsAsync(a.キャリアパスId)
            グレード数 = c.目標下期グレード数
        End If

        ' 達成目標
        Dim asDbs = Await ListTargetAchievementDbAsync(id, グレード数)
        Dim acs = New List(Of TargetAchievementViewModel)

        For Each asDb In asDbs
            acs.Add(New TargetAchievementViewModel With {
                .No = asDb.達成基準No,
                .達成基準 = asDb.目標達成基準,
                .名前 = GetAchievemenName(asDb.達成基準No, グレード一覧)
            })
        Next

        ' 達成目標を降順にする
        acs = acs.OrderByDescending(Function(m) m.No).ToList

        Dim u = Await userSQL.GetUserDbAsync(a.評価対象者SEQ)

        Dim v = New TargetViewModel With {
            .TargetId = t.Id,
            .年度評価個人設定Id = a.Id,
            .Half = t.期,
            .ウエイト = t.目標ウェイト,
            .役割 = t.役割,
            .具体的目標 = t.目標設定具体的目標,
            .目標No = t.目標No,
            .手段_手法 = t.目標達成手段_手法,
            .達成度一覧 = acs,
            .共通コメント = t.共通コメント,
            .一次評価者コメント = t.一次評価者コメント,
            .一次評価者評価グレード = t.一次評価者評価グレード,
            .二次評価者コメント = t.二次評価者コメント,
            .二次評価者評価グレード = t.二次評価者評価グレード,
            .評価対象者コメント = t.評価対象者コメント,
            .評価対象者評価グレード = t.評価対象者評価グレード,
            .評価対象者SEQ = a.評価対象者SEQ,
            .評価対象者名 = FormatUtil.UserName(u)
        }

        Return v
    End Function

    ' [get] グレード一覧
    Public Async Function GetTargetGradesAsync(assessmentEmployeeId As Integer, half As Integer) As Task(Of TargetGradesViewModel)
        Dim targetsDb = Await ListTargetDbAsync(assessmentEmployeeId, half)

        Dim selfGrades = New List(Of TargetGradeModel)
        Dim firstGrades = New List(Of TargetGradeModel)
        Dim secondGrades = New List(Of TargetGradeModel)

        For Each targetDb In targetsDb
            selfGrades.Add(New TargetGradeModel With {
                .Id = targetDb.Id,
                .No = targetDb.評価対象者評価グレード,
                .W = targetDb.目標ウェイト
            })
            firstGrades.Add(New TargetGradeModel With {
                .Id = targetDb.Id,
                .No = targetDb.一次評価者評価グレード,
                .W = targetDb.目標ウェイト
            })
            secondGrades.Add(New TargetGradeModel With {
                .Id = targetDb.Id,
                .No = targetDb.二次評価者評価グレード,
                .W = targetDb.目標ウェイト
            })
        Next

        Dim target = New TargetGradesViewModel With {
            .SelfGrades = selfGrades,
            .FirstGrades = firstGrades,
            .SecondGrades = secondGrades
        }

        Return target
    End Function

    ' [create] 目標評価管理
    Public Async Function CreateTargetManagementAsync(assessmentEmployeeId As Integer, half As Integer) As Task
        db.目標評価管理.Add(New 目標評価管理 With {
            .年度評価個人設定Id = assessmentEmployeeId,
            .期 = half,
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .自己成長コメント = "",
            .自己課題コメント = "",
            .更新者Id = ModelUpdateUtil.GetUserID,
            .更新日時 = ModelUpdateUtil.GetNowTime
        })

        Await db.SaveChangesAsync
    End Function

    ' [update/create] 目標評価
    Public Async Function UpdateOrCreateTargetAsync(viewModel As TargetViewModel) As Task
        ' 作成
        If viewModel.TargetId = 0 Then
            Dim t = Await CreateEmptyTarget(viewModel.年度評価個人設定Id, viewModel.Half)
            viewModel.TargetId = t.Id
        End If

        ' 更新
        Await UpdateTargetAsync(viewModel)

        Await db.SaveChangesAsync
    End Function

    ' [create] 目標評価 空
    Public Async Function CreateEmptyTarget(personalSettingId As Integer, half As Integer) As Task(Of 目標評価)
        ' 目標No
        Dim targesDb = Await ListTargetDbAsync(personalSettingId, half)
        Dim targetNo = 1
        If targesDb.Count <> 0 Then
            targetNo = targesDb.Max(Function(m) m.目標No) + 1
        End If

        Dim middleTargetDb = Await GetMiddleTargetDbAsync(personalSettingId)
        Dim targetNumber As Integer = 1
        If middleTargetDb IsNot Nothing Then
            If half = G.HALF_FIRST Then
                targetNumber = middleTargetDb.目標上期グレード数
            ElseIf half = G.HALF_SECOND Then
                targetNumber = middleTargetDb.目標下期グレード数
            End If

            If targetNumber Mod 2 = 0 Then
                targetNumber = (targetNumber \ 2) + 1
            Else
                targetNumber = (targetNumber + 1) \ 2
            End If
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 目標評価
            Dim target = db.目標評価.Add(New 目標評価 With {
                .年度評価個人設定Id = personalSettingId,
                .期 = half,
                .目標No = targetNo,
                .一次評価者評価グレード = targetNumber,
                .二次評価者評価グレード = targetNumber,
                .評価対象者評価グレード = targetNumber,
                .評価対象者コメント = "",
                .一次評価者コメント = "",
                .二次評価者コメント = "",
                .共通コメント = "",
                .役割 = "",
                .目標ウェイト = 0,
                .目標設定具体的目標 = "",
                .目標達成手段_手法 = "",
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })

            Await db.SaveChangesAsync

            ' 目標評価達成基準
            For no As Integer = 1 To G.MAX_TARGET_ACHIEVEMENT
                db.目標評価達成基準.Add(New 目標評価達成基準 With {
                    .目標評価Id = target.Id,
                    .目標達成基準 = "",
                    .達成基準No = no
                })
            Next

            Await db.SaveChangesAsync

            transaction.Complete()

            Return target
        End Using
    End Function

    ' [update] 目標評価
    Public Async Function UpdateTargetAsync(viewModel As TargetViewModel) As Task
        Dim targetDb = Await GetTargetDbAsync(viewModel.TargetId)
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(targetDb.年度評価個人設定Id)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(settingDb.キャリアパスId)
        Dim achievementsDb = Await ListTargetAchievementDbAsync(viewModel.TargetId, G.MAX_TARGET_ACHIEVEMENT)

        ' 目標評価
        targetDb.役割 = viewModel.役割
        targetDb.目標設定具体的目標 = viewModel.具体的目標
        targetDb.目標達成手段_手法 = viewModel.手段_手法
        targetDb.目標ウェイト = viewModel.ウエイト

        ' 目標評価達成基準
        ' - 辞書を作成
        Dim mapNo2Achievement = New Dictionary(Of Integer, 目標評価達成基準)
        For Each aDb In achievementsDb
            mapNo2Achievement(aDb.達成基準No) = aDb
        Next

        ' - 値を更新
        For Each a In viewModel.達成度一覧
            If (mapNo2Achievement.ContainsKey(a.No)) Then
                Dim aDb = mapNo2Achievement(a.No)
                aDb.目標達成基準 = a.達成基準
            End If
        Next

        Await db.SaveChangesAsync
    End Function

    ' [delete] 目標評価
    Public Async Function DeleteTargeAsync(id As Integer) As Task
        ' 目標評価達成基準
        Dim achievements = Await ListTargetAchievementDbAsync(id, G.MAX_TARGET_ACHIEVEMENT)
        For Each achievement In achievements
            db.目標評価達成基準.Remove(achievement)
        Next

        ' 目標評価
        Dim target = Await GetTargetDbAsync(id)
        db.目標評価.Remove(target)

        Await db.SaveChangesAsync
    End Function

    ' [delete] 目標評価管理
    Public Async Function DeleteTargeManagerAsync(assessmentEmployeeId As Integer, half As Integer) As Task

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim targets = Await ListTargetDbAsync(assessmentEmployeeId, half)
            For Each target In targets
                Await DeleteTargeAsync(target.Id)
            Next

            Dim manager = Await GetTargetManagementDbAsync(assessmentEmployeeId, half)
            db.目標評価管理.Remove(manager)

            Await db.SaveChangesAsync

            transaction.Complete()
        End Using
    End Function

    ' [get] 最新の目標評価
    Public Async Function GetRecentTargeManagerAsync(assessmentEMployeeId As Integer, half As Integer) As Task(Of 目標評価管理)

        Dim setting = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEMployeeId)
        Dim cNow = Await careerPathSQL.GetCareerPathDbAsync(setting.キャリアパスId)
        Dim careerPathQuery = careerPathSQL.QueryListCareerPaths(setting.事業所SEQ)

        Dim query = From t In db.目標評価管理
                    Join a In db.年度評価個人設定 On t.年度評価個人設定Id Equals a.Id
                    Join c In careerPathQuery On a.キャリアパスId Equals c.Id
                    Where a.評価対象者SEQ = setting.評価対象者SEQ
                    Where
                         (c.年度 = cNow.年度 And c.評価回数 = cNow.評価回数 And t.期 < half) Or
                         (c.年度 = cNow.年度 And c.評価回数 < cNow.評価回数) Or
                         (c.年度 < cNow.年度)
                    Order By c.年度 Descending, c.評価回数 Descending, t.期 Descending
                    Select t

        Dim target = Await query.FirstOrDefaultAsync

        Return target
    End Function

    Public Async Function BulkProcAssessmentImport(viewModels As List(Of TargetViewModel), targetLib As TargetLib) As Task

        ' トランザクションを開始する
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Try
                ' 既存データ一括削除
                Await BulkDeleteAssessmentAsync(viewModels)

                ' 一括挿入
                Await BulkInsertAssessmentAsync(viewModels, targetLib)

                ' コミットする
                transaction.Complete()

            Catch exception As ErrorPageException
                ' ロールバックする
                transaction.Dispose()
                Throw exception
            Catch exception As System.Exception
                ' ロールバックする
                transaction.Dispose()
                Throw New ErrorPageException("目標の一括登録に失敗しました。")
            End Try
        End Using
    End Function

    ' [bulk create] 目標評価
    Async Function BulkInsertAssessmentAsync(
        viewModels As List(Of TargetViewModel),
         targetLib As TargetLib
    ) As Task

        For Each viewModel In viewModels

            ' 目標評価, 達成基準 作成
            Await UpdateOrCreateTargetAsync(viewModel)

            ' DBを更新する
            Await targetLib.InitForImport(viewModel.年度評価個人設定Id, viewModel.Half)
            Await targetLib.ResetPlanAsync(True)
        Next
    End Function

    ' [bulk delete] 目標評価
    Async Function BulkDeleteAssessmentAsync(
        viewModels As List(Of TargetViewModel)
    ) As Task
        ' 重複無しリストを作成する
        Dim strAryNoDuplication As New List(Of String)
        'Dim isComplete As Boolean = False

        For Each viewModel In viewModels
            ' コレクション内に存在する場合はスキップ
            If strAryNoDuplication.Contains(viewModel.年度評価個人設定Id) Then
                Continue For
            End If

            ' 目標評価, 目標評価達成基準 削除
            Dim targets = Await ListTargetDbAsync(viewModel.年度評価個人設定Id, viewModel.Half)
            For Each target In targets
                Await DeleteTargeAsync(target.Id)
                'isComplete = True
            Next

            ' 一度削除を実行したIdを保持
            strAryNoDuplication.Add(viewModel.年度評価個人設定Id)
        Next
    End Function
End Class