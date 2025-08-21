Imports System.Transactions
Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports Antlr.Runtime.Misc

Public Class CareerPathEvaluationService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathEvaluationService")
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly careerPathEvaluationSQL As CareerPathEvaluationSQL
    Private ReadOnly gradeService As GradeService
    Private ReadOnly evaluationGradeService As EvaluationGradeService
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly staticAllowanceSQL As PaymentStaticAllowanceSQL

    Sub New(db)
        gradeService = New GradeService(db)
        evaluationGradeService = New EvaluationGradeService(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
        careerPathEvaluationSQL = New CareerPathEvaluationSQL(db)
        userSQL = New UserSQL(db)
        bonusSQL = New PaymentBonusSQL(db)
        staticAllowanceSQL = New PaymentStaticAllowanceSQL(db)
    End Sub

    ' [get] キャリアパス 評価期間
    Public Async Function GetPeriodAsync(careerPathId As Integer, Optional 評価回数設定 As Integer = 0) As Task(Of CareerPathPeriodPageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        ' ビューモデルを作成する
        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        Dim listCareerPathDeadline = Await careerPathSQL.GetAllCareerPathDeadlineDbAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim 目標管理評価回数 = careerPathSQL.GetTargetManagementEvaluation(careerPathId)

        If 評価回数設定 = 0 Then
            評価回数設定 = careerPathSQL.GetEvaluationCountSetting(careerPathId)
        End If

        Dim CareerPathDeadline = New CareerPathDeadlinePageViewModel

        For year As Integer = 1 To 評価回数設定
            For half As Integer = 1 To 目標管理評価回数
                Dim detail = If(listCareerPathDeadline.Where(Function(x) x.EvaluatingGoals = year AndAlso x.Half = half).Select(Function(x) New CareerPathDeadlineViewModel With {
                    .Half = x.Half,
                    .EvaluatingGoals = x.EvaluatingGoals,
                    .StartMonth = x.StartMonth,
                    .EndMonth = x.EndMonth,
                    .TargetDeadline = x.TargetDeadline,
                    .TargetEvaluationDeadline = x.TargetEvaluationDeadline,
                    .CmpCoreEvaluationDeadline = x.CmpCoreEvaluationDeadline
                }).FirstOrDefault(), New CareerPathDeadlineViewModel With {
                        .CareerPathId = careerPathId,
                        .EvaluatingGoals = year,
                        .Half = half,
                        .StartMonth = 1,
                        .EndMonth = 12,
                        .TargetDeadline = Nothing,
                        .TargetEvaluationDeadline = Nothing,
                        .CmpCoreEvaluationDeadline = Nothing
                    })

                CareerPathDeadline.Details.Add(detail)
            Next
        Next

        CareerPathDeadline.Remind1Day = listCareerPathDeadline.Any(Function(x) x.Remind1Day)
        CareerPathDeadline.Remind1Week = listCareerPathDeadline.Any(Function(x) x.Remind1Week)
        CareerPathDeadline.Remind3Day = listCareerPathDeadline.Any(Function(x) x.Remind3Day)
        CareerPathDeadline.RemindToday = listCareerPathDeadline.Any(Function(x) x.RemindToday)
        CareerPathDeadline.NoticeTime = If(listCareerPathDeadline.FirstOrDefault()?.NoticeTime Is Nothing, New TimeSpan(0, 0, 0), listCareerPathDeadline.FirstOrDefault()?.NoticeTime)
        CareerPathDeadline.月一覧 = ListMonths()
        CareerPathDeadline.通知時刻 = ListHours()

        Dim v = New CareerPathPeriodPageViewModel With {
            .目標管理評価回数 = 目標管理評価回数,
            .評価回数設定 = 評価回数設定,
            .CareerPathId = careerPath.キャリアパスId,
            .総合評価回数 = 評価回数設定,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.キャリアパスId),
            .評価期間設定 = careerPath.評価期間設定,
            .評価回数一覧 = ListEvaluationCount(),
            .CareerPathDeadline = CareerPathDeadline
        }

        Return v
    End Function

    ' [update] キャリアパス 評価期間
    Public Async Function UpdatePeriodAsync(careerPathId As Integer, viewModel As CareerPathDeadlinePageViewModel, 評価回数設定 As Integer) As Task
        Await careerPathService.Can(careerPathId)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)

            Await careerPathSQL.DeleteCareerPathDeadline(careerPathId)
            Await careerPathSQL.InsertCareerPathDeadline(careerPathId, viewModel)
            Await careerPathSQL.UpdateCareerPath(careerPathId, viewModel, 評価回数設定)

            transaction.Complete()
        End Using
    End Function

    ' [get] キャリアパス 支払
    Public Async Function GetPaymentAsync(careerPathId As Integer) As Task(Of CareerPathPaymentPageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim 賞与一覧 = Await bonusSQL.ListBonusOptionAsync(careerPath.キャリアパスId)
        Dim listFixedAllowance = Await staticAllowanceSQL.ListStaticAllowanceCheckboxDbAsync(careerPath.キャリアパスId)

        Dim bonusCalId = If(Await careerPathEvaluationSQL.GetBonusCalDbAsync(careerPathId), New キャリアパスボーナス計算 With {
                .評価別で月数を設定 = True,
                .賞与Id = 0
            })

        Dim v = New CareerPathPaymentPageViewModel With {
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId),
            .会計設定 = careerPath.会計設定,
            .賞与一覧 = 賞与一覧,
            .賞与Id = bonusCalId.賞与Id,
            .評価別で月数を設定 = bonusCalId.評価別で月数を設定,
            .S = bonusCalId.S,
            .SS = bonusCalId.SS,
            .A = bonusCalId.A,
            .B = bonusCalId.B,
            .C = bonusCalId.C,
            .連動手当を含める = bonusCalId.連動手当を含める,
            .ListFixedAllowance = listFixedAllowance
        }

        Return v
    End Function

    ' [update] キャリアパス 支払
    Public Async Function UpdatePaymentAsync(careerPathId As Integer, viewModel As CareerPathPaymentViewModel, bonusViewModel As CareerPathPaymentPageViewModel) As Task
        ' 年度から同じコードを持つキャリアパスを取得して全てを変更する。

        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        ' 年度から同じコードを持つキャリアパスを取得する
        Dim careerPathDbs = Await careerPathSQL.ListCareerPathsDbAsync(c.事業所SEQ, c.年度)
        careerPathDbs = careerPathDbs.FindAll(Function(m) m.コード = c.コード)

        Dim bonusCalId = Await careerPathEvaluationSQL.GetBonusCalDbAsync(careerPathId)

        Dim flagBonusMethod = bonusViewModel.会計設定.賞与支払い方法

        If flagBonusMethod = G.BONUS_TYPE_TABLE Then
            bonusViewModel.SS = Nothing
            bonusViewModel.S = Nothing
            bonusViewModel.A = Nothing
            bonusViewModel.B = Nothing
            bonusViewModel.C = Nothing
            bonusViewModel.連動手当を含める = False
            bonusViewModel.評価別で月数を設定 = True
            If bonusViewModel.ListFixedAllowance IsNot Nothing AndAlso bonusViewModel.ListFixedAllowance.Count() > 0 Then
                For Each item In bonusViewModel.ListFixedAllowance
                    item.FixedAllowanceChecked = False
                Next
            End If
        Else
            Dim flagNumberEval = bonusViewModel.評価別で月数を設定
            If flagNumberEval = False Then
                bonusViewModel.SS = Nothing
                bonusViewModel.S = Nothing
                bonusViewModel.A = Nothing
                bonusViewModel.B = Nothing
                bonusViewModel.C = Nothing
            End If
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            For Each careerPathDb In careerPathDbs
                Await careerPathEvaluationSQL.UpdatePaymentWithoutBonusTableAsync(careerPathDb.Id, viewModel)
            Next

            ' 賞与テーブルは個別に設定する
            Await careerPathEvaluationSQL.UpdatePaymentBonusTableAsync(careerPathId, viewModel)

            If bonusViewModel.ListFixedAllowance IsNot Nothing AndAlso bonusViewModel.ListFixedAllowance.Count() > 0 Then
                For Each item In bonusViewModel.ListFixedAllowance
                    Await careerPathEvaluationSQL.UpdateStaticAllowanceCheckboxAsync(item.ItemId, item.FixedAllowanceChecked)
                Next
            End If

            If bonusCalId Is Nothing Then
                Await careerPathEvaluationSQL.CreateBonusCalAsync(bonusViewModel, careerPathId)
            Else
                Await careerPathEvaluationSQL.UpdateBonusCalAsync(bonusViewModel, careerPathId)
            End If

            transaction.Complete()
        End Using

    End Function

    ' [update] キャリアパス 支払 賞与テーブル
    Public Async Function UpdatePaymentBonusTableAsync(careerPathId As Integer, viewModel As CareerPathPaymentViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await careerPathEvaluationSQL.UpdatePaymentBonusTableAsync(careerPathId, viewModel)
    End Function

    ' [get] キャリアパス 評価
    Public Async Function GetEvaluationAsync(careerPathId As Integer) As Task(Of CareerPathEvaluationPageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim v = New CareerPathEvaluationPageViewModel With {
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId),
            .評価設定 = careerPath.評価設定,
            .目標達成基準数一覧 = ListTargetAchievements(),
            .目標管理評価回数一覧 = ListTargetEvaluationCounts()
        }

        Return v
    End Function

    Private Function ListTargetEvaluationCounts() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem)
        For i = 1 To G.MAX_TARGET_EVALUATION_COUNT
            list.Add(New SelectListItem With {
                .Text = String.Format("{0}回", i),
                .Value = String.Format("{0}", i)
            })
        Next

        Return list
    End Function

    ' [update] キャリアパス 評価 評価対象
    Public Async Function UpdateEvaluationTargetAsync(careerPathId As Integer, viewModel As CareerPathEvaluationTargetViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await careerPathEvaluationSQL.UpdateEvaluationTargetAsync(careerPathId, viewModel)
    End Function

    ' [update] キャリアパス 評価 コアバリュー
    Public Async Function UpdateEvaluationCoreValueAsync(careerPathId As Integer, viewModel As CareerPathEvaluationCoreValueViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await careerPathEvaluationSQL.UpdateEvaluationCoreValueAsync(careerPathId, viewModel)
    End Function

    Private Function ListGradeCount() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem)
        For i As Integer = 1 To G.MAX_GRADE_COUNT
            list.Add(New SelectListItem With {
                .Value = i,
                .Text = String.Format("{0}", i)
            })
        Next

        Return list
    End Function

    ' [get] キャリアパス グレード
    Public Async Function GetGradeAsync(careerPathId As Integer) As Task(Of CareerPathGradePageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim グレード一覧 = Await gradeService.ListGradeAsync(careerPathId)
        Dim 評価グレード一覧 = Await evaluationGradeService.ListGradeAsync(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim ステージ名一覧 As List(Of String) = careerPath.ステージ一覧.Select(Function(c) c.ステージタイトル).ToList
        Dim v = New CareerPathGradePageViewModel With {
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId),
            .グレード設定 = careerPath.グレード設定,
            .グレード一覧 = グレード一覧,
            .評価グレード一覧 = 評価グレード一覧,
            .グレード数一覧 = ListGradeCount(),
            .ステージ名一覧 = ステージ名一覧,
            .評価対象 = careerPath.評価設定.評価対象
        }

        Return v
    End Function

    ' [get] キャリアパス グレード 目標評価
    Public Async Function GetGradeForTarget(careerPathId As Integer, half As Integer) As Task(Of List(Of EvaluationScoreGradeViewModel))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim 評価グレード一覧 = Await evaluationGradeService.ListGradeAsync(careerPathId)
        If half = G.HALF_FIRST Then
            Dim Grades = 評価グレード一覧.目標上期.Grades.OrderByDescending(Function(m) m.No).ToList
            Return Grades
        ElseIf half = G.HALF_SECOND Then
            Dim Grades = 評価グレード一覧.目標下期.Grades.OrderByDescending(Function(m) m.No).ToList
            Return Grades
        End If

        Return Nothing
    End Function

    ' [get] キャリアパス グレード コンピテンシー
    Public Async Function GetGradeForCompetency(careerPathId As Integer) As Task(Of EvaluationScoreGradesForCompetencyViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim 評価グレード一覧 = Await evaluationGradeService.ListGradeAsync(careerPathId)

        Dim Grades = 評価グレード一覧.コンピテンシー.Grades.OrderByDescending(Function(m) m.No).ToList
        Dim GradesTotal = 評価グレード一覧.コンピテンシートータル.Grades.OrderByDescending(Function(m) m.No).ToList
        Dim view = New EvaluationScoreGradesForCompetencyViewModel With {
            .CareerPathId = careerPathId,
            .Grades = Grades,
            .GradesTotal = GradesTotal
        }

        Return view
    End Function

    ' [get] キャリアパス グレード コアバリュー
    Public Async Function GetGradeForCoreValue(careerPathId As Integer) As Task(Of List(Of EvaluationScoreGradeViewModel))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim 評価グレード一覧 = Await evaluationGradeService.ListGradeAsync(careerPathId)
        Dim Grades = 評価グレード一覧.コアバリュー.Grades.OrderByDescending(Function(m) m.No).ToList
        Return Grades
    End Function

    ' [update] キャリアパス グレード カウント
    Public Async Function UpdateGradeCountAsync(careerPathId As Integer, viewModel As CareerPathGradePageViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await careerPathEvaluationSQL.UpdateGradeAsync(careerPathId, viewModel.グレード設定)
    End Function

    Private Function ListEvaluationCount() As List(Of SelectListItem)
        Dim 評価回数一覧 = New List(Of SelectListItem)
        For m = 1 To 2
            評価回数一覧.Add(New SelectListItem With {
                .Text = String.Format("{0}回", m),
                .Value = m
            })
        Next
        Return 評価回数一覧
    End Function

    Private Function ListMonths() As List(Of SelectListItem)
        Dim 月一覧 = New List(Of SelectListItem)
        For m = 1 To 12
            月一覧.Add(New SelectListItem With {
                .Text = String.Format("{0}月", m),
                .Value = m
            })
        Next
        Return 月一覧
    End Function

    Private Function ListTargetAchievements() As List(Of SelectListItem)
        Dim 達成目標数一覧 = New List(Of SelectListItem)
        For m = G.MIN_TARGET_ACHIEVEMENT To G.MAX_TARGET_ACHIEVEMENT
            達成目標数一覧.Add(New SelectListItem With {
                .Text = String.Format("{0}個", m),
                .Value = m
            })
        Next
        Return 達成目標数一覧
    End Function
    Private Function ListHours() As List(Of SelectListItem)
        Dim 通知時刻 = New List(Of SelectListItem)
        Dim minutes() As String = {"00", "15", "30", "45"}
        For h As Integer = 0 To 23
            Dim hh As String = h.ToString("D2")
            For Each m As String In minutes
                Dim timeString As String = hh & ":" & m
                通知時刻.Add(New SelectListItem With {
                    .Text = timeString,
                    .Value = timeString
                })
            Next
        Next
        Return 通知時刻
    End Function

    Public Async Function CheckCareerPathCanUpdate(careerPathId As Integer) As Task(Of Boolean)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        If careerPath.年度 = 0 Then
            Return True
        End If

        Return False
    End Function
End Class