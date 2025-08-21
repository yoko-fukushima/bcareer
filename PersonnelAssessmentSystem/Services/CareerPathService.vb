Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Transactions
Imports Microsoft.VisualBasic.ApplicationServices
Imports iTextSharp.xmp.impl
Imports Microsoft.AspNet.Identity

Public Class CareerPathService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathService")
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly gradeSQL As GradeSQL
    Private ReadOnly evaluationGradeSQL As EvaluationGradeSQL
    Private ReadOnly paymentSimulationSQL As PaymentSimulationSQL
    Private ReadOnly coreValueGoalSQL As CoreValueGoalSQL
    Private ReadOnly corpCompetencySQL As CorpCompetencySQL
    Private ReadOnly salarySQL As PaymentSalarySQL
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly staticAllowanceSQL As PaymentStaticAllowanceSQL
    Private ReadOnly dynamicAllowanceSQL As PaymentDynamicAllowanceSQL
    Private ReadOnly simulationSQL As PaymentSimulationSQL
    Private ReadOnly integratedAssessmentSQL As IntegratedAssessmentSQL

    Sub New(db)
        careerPathSQL = New CareerPathSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        userSQL = New UserSQL(db)
        gradeSQL = New GradeSQL(db)
        evaluationGradeSQL = New EvaluationGradeSQL(db)
        paymentSimulationSQL = New PaymentSimulationSQL(db)
        coreValueGoalSQL = New CoreValueGoalSQL(db)
        corpCompetencySQL = New CorpCompetencySQL(db)
        salarySQL = New PaymentSalarySQL(db)
        bonusSQL = New PaymentBonusSQL(db)
        staticAllowanceSQL = New PaymentStaticAllowanceSQL(db)
        dynamicAllowanceSQL = New PaymentDynamicAllowanceSQL(db)
        simulationSQL = New PaymentSimulationSQL(db)
        integratedAssessmentSQL = New IntegratedAssessmentSQL(db)
    End Sub

    Public Function GetCareerPathTitle(careerPaths As List(Of SelectListItem), careerPathId As Integer) As String
        Dim title = "-"
        Dim careerPath = careerPaths.Find(Function(m) m.Value = careerPathId)
        If careerPath IsNot Nothing Then
            title = careerPath.Text
        End If

        Return title
    End Function

    ' [権限設定]
    Public Async Function Can(careerPathId As Integer) As Task(Of Boolean)
        Dim cp = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        PolicyUtil.CanSameCorp(cp.事業所SEQ)
        Return True
    End Function

    ' [get] キャリアパス 設定
    Public Async Function GetCareerPathSettingAsync(corpSEQ As Integer, careerPathId As Integer?) As Task(Of CareerPathSettingPageViewModel)
        ' デフォルトを設定する
        If careerPathId Is Nothing Then
            Dim t = Await careerPathSQL.GetDefaultCareerPathAsync(corpSEQ)
            careerPathId = t.Id
        End If

        ' 権限チェック
        Await Can(careerPathId)

        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(corpSEQ)
        Dim v = New CareerPathSettingPageViewModel With {
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧
        }
        Return v
    End Function

    ' [Get] キャリアパス テーブル
    ' 引数 userSEQ と 引数 id でユーザの設定した評価中のキャリアパスを取得する
    Public Async Function GetCareerPathTableForHomeAsync(
        corpSEQ As Integer,
        userSEQ As Integer,
        careerPathId As Integer
    ) As Task(Of CareerPathTablePageViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)
        PolicyUtil.CanSameUser(userSEQ)

        ' キャリアパスを取得する
        ' - 評価を取得する
        Dim assessmentEmployee = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbFromCareerPathAsync(careerPathId, userSEQ)

        ' - キャリアパスを取得する
        Dim careerPath = Await careerPathSQL.GetCareerPathTableAsync(careerPathId)

        ' 期初ステージを取得する
        Dim 期初ステージタイトル = ""
        Dim 期初ステージNo As Integer? = Nothing
        If assessmentEmployee.期初ステージ IsNot Nothing Then
            Dim 期初ステージ = careerPath.ステージ一覧.Find(Function(s) s.ステージコード = assessmentEmployee.期初ステージ)

            If 期初ステージ IsNot Nothing Then
                期初ステージNo = 期初ステージ.ステージコード
                期初ステージタイトル = 期初ステージ.ステージタイトル
            End If
        End If

        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(corpSEQ, careerPath.キャリアパスId)
        Dim キャリアパスタイトル = GetCareerPathTitle(キャリアパス一覧, careerPath.キャリアパスId)
        Dim viewModel = New CareerPathTablePageViewModel With {
            .期初ステージ = 期初ステージNo,
            .期初ステージタイトル = 期初ステージタイトル,
            .キャリアパス = careerPath,
            .CareerPathId = careerPath.キャリアパスId,
            .キャリアパスタイトル = キャリアパスタイトル,
            .キャリアパス一覧 = キャリアパス一覧
        }

        Return viewModel
    End Function

    ' [create] キャリアパス
    Public Async Function CreateCareerPathAsync(
        corpSEQ As Integer,
        year As Integer,
        name As String,
        Optional enforce As Boolean = False
    ) As Task(Of キャリアパス)
        ' 権限チェック
        If Not enforce Then
            PolicyUtil.CanSameCorp(corpSEQ)
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' キャリアパスを作成する
            Dim createdCarrerPath = Await careerPathSQL.CreateCareerPathAsync(corpSEQ, year, name)

            ' - グレードを作成する
            Await gradeSQL.CreateGradeAsync(createdCarrerPath.Id)

            ' - 評価グレードを作成する
            Await evaluationGradeSQL.CreateGradeAsync(createdCarrerPath.Id)

            ' - 支払いシミュレーションを作成する
            Await paymentSimulationSQL.CreateSimulationAsync(createdCarrerPath.Id)

            transaction.Complete()

            Return createdCarrerPath
        End Using

        Throw New ErrorPageException("キャリアパスの作成に失敗しました。")
    End Function

    ' [Delete] キャリアパス
    Public Async Function DeleteCareerPathAsync(careerPathId As Integer) As Task
        ' 権限チェック
        Await Can(careerPathId)

        ' デフォルトのキャリアパスは削除できない
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        If careerPath.年度 = 0 And careerPath.コード = 1 Then
            Return
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' キャリアパスを削除する
            ' - 支払いシミュレーションを削除する
            Dim sims = Await paymentSimulationSQL.ListSimulationDbAsync(careerPathId)
            For Each sim In sims
                Await paymentSimulationSQL.DeleteSimulationAsync(sim.Id)
            Next

            ' - 評価グレードを削除する
            Await evaluationGradeSQL.DeleteGradeAsync(careerPathId)

            ' - グレードを削除する
            Await gradeSQL.DeleteGradeAsync(careerPathId)

            ' - キャリアパスを削除する
            Await careerPathSQL.DeleteCareerPathAsync(careerPathId)

            transaction.Complete()
        End Using
    End Function

    ' [get] キャリアパス 作成
    Public Async Function GetEmptyCareerPath(corpSEQ As Integer, careerPathId As Integer?) As Task(Of CareerPathCreatePageViewModel)
        ' デフォルトを設定する
        If careerPathId Is Nothing Then
            Dim t = Await careerPathSQL.GetDefaultCareerPathAsync(corpSEQ)
            careerPathId = t.Id
        End If

        ' 権限チェック
        Await Can(careerPathId)

        ' キャリアパスを取得する
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim careerPaths = Await careerPathSQL.ListCareerPathsDbAsync(careerPath.事業所SEQ)

        Dim options = New List(Of SelectListItem)
        options.Add(New SelectListItem With {
            .Value = G.DEFAULT_CAREERPATH_YEAR,
            .Text = "テンプレート"
        })
        Dim 年度一覧 = options

        Dim v = New CareerPathCreatePageViewModel With {
            .キャリアパス名 = "",
            .年度 = careerPath.年度,
            .年度一覧 = 年度一覧
        }

        Return v
    End Function

    ' [get] キャリアパス テーブル
    Public Async Function GetCareerPathTableAsync(
        corpSEQ As Integer,
        careerPathId As Integer?,
        Optional isAdmin As Boolean = False) As Task(Of CareerPathTablePageViewModel)
        ' デフォルトを設定する
        If careerPathId Is Nothing Then
            Dim t = Await careerPathSQL.GetDefaultCareerPathAsync(corpSEQ)
            careerPathId = t.Id
        End If
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim listCareerpath = Await integratedAssessmentSQL.GetAllAssessmentByUserSEQAsync(HttpContext.Current.User.Identity.GetUserId())
        ' キャリアパスを取得する
        ' - キャリアパスを取得
        Dim careerPath = Await careerPathSQL.GetCareerPathTableAsync(careerPathId)

        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(corpSEQ)
        Dim キャリアパスタイトル = GetCareerPathTitle(キャリアパス一覧, careerPath.キャリアパスId)
        Dim careerPathDisplayOrder = Await careerPathSQL.GetCareerPathDisplayOrdersDbAsync(careerPathId)
        Dim flagExist As Boolean = If(careerPathDisplayOrder Is Nothing, False, True)

        Dim viewModel = New CareerPathTablePageViewModel With {
        .期初ステージ = Nothing,
        .期初ステージタイトル = "",
        .キャリアパス = careerPath,
        .CareerPathId = careerPath.キャリアパスId,
        .キャリアパスタイトル = キャリアパスタイトル,
        .キャリアパス一覧 = キャリアパス一覧,
        .CareerPathDisplayOrder = New CareerPathDisplayOrderViewModel With {
            .役割責任 = If(careerPathDisplayOrder Is Nothing, 1, careerPathDisplayOrder.役割責任),
            .理念共感 = If(careerPathDisplayOrder Is Nothing, 2, careerPathDisplayOrder.理念共感),
            .業務 = If(careerPathDisplayOrder Is Nothing, 3, careerPathDisplayOrder.業務),
            .求める成果 = If(careerPathDisplayOrder Is Nothing, 4, careerPathDisplayOrder.求める成果),
            .コンピテンシー = If(careerPathDisplayOrder Is Nothing, 5, careerPathDisplayOrder.コンピテンシー),
            .ステージを卒業する状態 = If(careerPathDisplayOrder Is Nothing, 6, careerPathDisplayOrder.ステージを卒業する状態),
            .組織での格付 = If(careerPathDisplayOrder Is Nothing, 7, careerPathDisplayOrder.組織での格付),
            .習得標準期間 = If(careerPathDisplayOrder Is Nothing, 8, careerPathDisplayOrder.習得標準期間),
            .想定年齢 = If(careerPathDisplayOrder Is Nothing, 9, careerPathDisplayOrder.想定年齢),
            .プレマネバランス = If(careerPathDisplayOrder Is Nothing, 10, careerPathDisplayOrder.プレマネバランス),
            .年収 = If(careerPathDisplayOrder Is Nothing, 11, careerPathDisplayOrder.年収),
            .拡張1 = If(careerPathDisplayOrder Is Nothing,
                            If((isAdmin AndAlso careerPath.表示設定.拡張1表示) OrElse (Not isAdmin AndAlso careerPath.表示設定.個人_拡張1表示), 12, Nothing),
                            careerPathDisplayOrder.拡張1),
            .拡張2 = If(careerPathDisplayOrder Is Nothing,
                            If((isAdmin AndAlso careerPath.表示設定.拡張2表示) OrElse (Not isAdmin AndAlso careerPath.表示設定.個人_拡張2表示), 13, Nothing),
                            careerPathDisplayOrder.拡張2),
            .拡張3 = If(careerPathDisplayOrder Is Nothing,
                            If((isAdmin AndAlso careerPath.表示設定.拡張3表示) OrElse (Not isAdmin AndAlso careerPath.表示設定.個人_拡張3表示), 14, Nothing),
                            careerPathDisplayOrder.拡張3),
            .拡張4 = If(careerPathDisplayOrder Is Nothing,
                            If((isAdmin AndAlso careerPath.表示設定.拡張4表示) OrElse (Not isAdmin AndAlso careerPath.表示設定.個人_拡張4表示), 15, Nothing),
                            careerPathDisplayOrder.拡張4),
            .拡張5 = If(careerPathDisplayOrder Is Nothing,
                            If((isAdmin AndAlso careerPath.表示設定.拡張5表示) OrElse (Not isAdmin AndAlso careerPath.表示設定.個人_拡張5表示), 16, Nothing),
                            careerPathDisplayOrder.拡張5)
        }
    }
        If Not PolicyUtil.IsViewcareerPermission() AndAlso Not PolicyUtil.IsAdmin() AndAlso (Not isAdmin OrElse Not PolicyUtil.IsAdminPermission()) Then
            viewModel.キャリアパス一覧 = キャリアパス一覧.Where(Function(c) listCareerpath.Select(Function(m) m.CareerPathId).Contains(c.Value)).ToList()
        End If

        Return viewModel
    End Function

    ' [get] キャリアパス テーブル
    Public Async Function GetCareerPathDetailAsync(
        corpSEQ As Integer,
        careerPathId As Integer?
    ) As Task(Of CareerPathDetailViewModel)
        ' デフォルトを設定する
        If careerPathId Is Nothing Then
            Dim t = Await careerPathSQL.GetDefaultCareerPathAsync(corpSEQ)
            careerPathId = t.Id
        End If

        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim careerPath = Await careerPathSQL.GetCareerPathTableAsync(careerPathId)
        Dim コアバリュー目標一覧 = Await coreValueGoalSQL.ListCoreValueWithoutEmpty(corpSEQ, careerPath.年度, careerPath.評価回数)

        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(corpSEQ)
        Dim キャリアパスタイトル = GetCareerPathTitle(キャリアパス一覧, careerPath.キャリアパスId)
        Dim viewModel = New CareerPathDetailViewModel With {
            .キャリアパス = careerPath,
            .コアバリュー目標一覧 = コアバリュー目標一覧,
            .CareerPathId = careerPath.キャリアパスId,
            .キャリアパスタイトル = キャリアパスタイトル,
            .キャリアパス一覧 = キャリアパス一覧
        }

        Return viewModel
    End Function

    Public Async Function CopyCareerPathAsync(corpSEQ As Integer, careerPathId As Integer) As Task(Of Integer)
        ' 権限チェック
        Await Can(careerPathId)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim n = Await careerPathSQL.CopyCareerPathSettingAsync(careerPathId).ConfigureAwait(False)

            Await gradeSQL.CopyGradeAsync(careerPathId, n.Id)
            Await evaluationGradeSQL.CopyGradeAsync(careerPathId, n.Id)

            Await corpCompetencySQL.CopyCompetencyAsync(corpSEQ, n.年度, n.評価回数)
            Await coreValueGoalSQL.CopyCoreValueAsync(corpSEQ, n.年度, n.評価回数)

            ' キャリアパスステージコンピテンシーをコピー
            ' - キャリアパスとコンピテンシー会社を生成した後に実施する
            Await careerPathSQL.CopyCareerStageCompetencyPathAsync(careerPathId, n.Id)

            Await staticAllowanceSQL.CopyStaticAllowanceAsync(careerPathId, n.Id)
            Await dynamicAllowanceSQL.CopyDynamicAllowanceAsync(careerPathId, n.Id)
            Await salarySQL.CopySalaryAsync(careerPathId, n.Id)
            Await bonusSQL.CopyBonusAsync(careerPathId, n.Id)

            ' - シミュレーションコピー
            ' - シミュレーションのコピーは支払に関するデータをコピーした後で実施する
            Await simulationSQL.CopySimulationAsync(careerPathId, n.Id)

            transaction.Complete()

            Return n.Id
        End Using
    End Function

    ' Create Or Update CareerPathDisplayOrder
    Public Async Function CreateOrUpdateCareerPathDisplayOrder(numberOrderList As CareerPathDisplayOrderViewModel, careerPathId As Integer) As Task
        ' 権限チェック
        Await Can(careerPathId)
        Dim careerPathDisplayOrder = Await careerPathSQL.GetCareerPathDisplayOrdersDbAsync(careerPathId)

        If careerPathDisplayOrder Is Nothing Then
            Await careerPathSQL.CreateCareerPathDisplayOrderAsync(numberOrderList, careerPathId)
        Else
            Await careerPathSQL.UpdateCareerPathDisplayOrderAsync(numberOrderList, careerPathDisplayOrder)
        End If

    End Function

    Public Async Function GetCareerPathByAssessmentIdAsync(assessmentEmployeeId As Integer) As Task(Of キャリアパス)
        Dim result = Await careerPathSQL.GetCareerPathByAssessmentIdAsync(assessmentEmployeeId)
        Await Can(result.Id)

        Return result
    End Function
End Class