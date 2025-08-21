Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.Exception
Imports log4net
Imports System.Transactions

Public Class AssessmentService
    Private ReadOnly logger As ILog = LogManager.GetLogger("AssessmentService")
    Private ReadOnly assessmentSQL As AssessmentSQL
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly salarySQL As PaymentSalarySQL
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly staticAllowanceSQL As PaymentStaticAllowanceSQL
    Private ReadOnly dynamicAllowanceSQL As PaymentDynamicAllowanceSQL
    Private ReadOnly simulationSQL As PaymentSimulationSQL
    Private ReadOnly gradeSQL As GradeSQL
    Private ReadOnly evaluationGradeSQL As EvaluationGradeSQL
    Private ReadOnly corpCompetencySQL As CorpCompetencySQL
    Private ReadOnly coreValueGoalSQL As CoreValueGoalSQL
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly sectionSQL As CorpSectionSQL
    Private ReadOnly positionSQL As CorpPositionSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly paymentService As PaymentService
    Private ReadOnly competencySQL As CompetencySQL
    Private ReadOnly targetSQL As TargetSQL
    Private ReadOnly coreValueEvaluationSQL As CoreValueEvaluationSQL
    Private ReadOnly coreValueSQL As CoreValueSQL

    Sub New(db)
        assessmentSQL = New AssessmentSQL(db)
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        careerPathService = New CareerPathService(db)
        salarySQL = New PaymentSalarySQL(db)
        bonusSQL = New PaymentBonusSQL(db)
        staticAllowanceSQL = New PaymentStaticAllowanceSQL(db)
        dynamicAllowanceSQL = New PaymentDynamicAllowanceSQL(db)
        simulationSQL = New PaymentSimulationSQL(db)
        gradeSQL = New GradeSQL(db)
        evaluationGradeSQL = New EvaluationGradeSQL(db)
        corpCompetencySQL = New CorpCompetencySQL(db)
        coreValueGoalSQL = New CoreValueGoalSQL(db)
        employeeService = New EmployeeService(db)
        sectionSQL = New CorpSectionSQL(db)
        positionSQL = New CorpPositionSQL(db)
        userSQL = New UserSQL(db)
        paymentService = New PaymentService(db)
        competencySQL = New CompetencySQL(db)
        targetSQL = New TargetSQL(db)
        coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        coreValueSQL = New CoreValueSQL(db)
    End Sub

    ' [権限設定]
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(id)
        PolicyUtil.CanSameCorp(a.事業所SEQ)
        Return True
    End Function

    ' [get] 個人進捗
    Public Async Function GetPersonalProgressPageAsync(
        corpSEQ As Integer,
        careerPathId As Integer,
        userSEQ As Integer
    ) As Task(Of PersonalProgressPageViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        ' 権限チェック
        PolicyUtil.CanSameUser(userSEQ)

        ' 権限チェック
        If careerPathId = -1 Then
            Dim e = New PersonalProgressPageViewModel With {
                .Progress = Nothing,
                .CareerPathId = -1,
                .Exists = False,
                .UserSEQ = userSEQ,
                .キャリアパス一覧 = Await assessmentProgressSQL.ListCareerPathOptionByUserAsync(corpSEQ, userSEQ)
            }

            Return e
        End If

        Await careerPathService.Can(careerPathId)

        ' 評価の存在チェック
        Dim Exists = False
        Dim p = Nothing
        Try
            p = Await assessmentSQL.GetPersonalProgressAsync(careerPathId, userSEQ)
            Exists = True
        Catch ex As ResourceNotFoundException
            ' do nothing
        End Try

        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim キャリアパス一覧 = Await assessmentProgressSQL.ListCareerPathOptionByUserAsync(c.事業所SEQ, userSEQ)

        Dim v = New PersonalProgressPageViewModel With {
            .Progress = p,
            .CareerPathId = careerPathId,
            .Exists = Exists,
            .UserSEQ = userSEQ,
            .キャリアパス一覧 = キャリアパス一覧
        }

        Return v
    End Function

    ' [get] 個人進捗
    Public Async Function GetPersonalProgressAsync(
        careerPathId As Integer,
        userSEQ As Integer
    ) As Task(Of PersonalProgressViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)
        PolicyUtil.CanSameUser(userSEQ)

        Dim p = Await assessmentSQL.GetPersonalProgressAsync(careerPathId, userSEQ)

        Return p
    End Function

    ' [delete] 評価
    Public Async Function DeleteAssessmentAsync(assessmentEmployeeId As Integer) As Task(Of Integer)
        ' 権限チェック
        Await Can(assessmentEmployeeId)

        Dim c = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 年度評価個人進捗の作成、目標評価、コンピテンシー評価は同時に作成される
            ' 存在しない場合は ResourceNotFoundException が発生する
            ' ResourceNotFoundException が発生した場合に停止しないように制御する
            Try
                ' TransactionScopeがネスト構造を持つ場合
                ' TransactionScope内の処理で例外が発生して処理が停止すると、Dispose メソッドが呼び出されてトランザクションスコープが停止される。
                ' 結果としてより上位のTransactionScope内でDB操作を継続をすると
                ' 「System.Transactions.TransactionException : トランザクションの状態に対して操作が有効ではありません。」と例外がスローされる。
                '
                ' assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId) を実行することで上記が発生しないように制御している。
                Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(assessmentEmployeeId)

                Await targetSQL.DeleteTargeManagerAsync(assessmentEmployeeId, G.HALF_FIRST)
                Await targetSQL.DeleteTargeManagerAsync(assessmentEmployeeId, G.HALF_SECOND)
                Await competencySQL.DeleteListCompetencyManagerAsync(assessmentEmployeeId)
                Await assessmentProgressSQL.DeleteAssessmentAsync(assessmentEmployeeId)
            Catch ex As ResourceNotFoundException
                ' 存在しない場合は削除しない
            End Try

            ' コアバリューを削除する
            Await coreValueSQL.DeleteCoreValue360Async(assessmentEmployeeId)
            Await coreValueEvaluationSQL.DeleteCoreValueAllAsync(assessmentEmployeeId)

            Await assessmentEmployeeSQL.DeleteAssessmentEmployeeAsync(assessmentEmployeeId)

            ' コミット
            transaction.Complete()
        End Using

        Return c.キャリアパスId
    End Function

    ' [list] 社員一覧
    Public Async Function ListAssessmentEmployeesAsync(corpSEQ As Integer, careerPathId As Integer?) As Task(Of AssessmentEmployeesViewModel)
        If careerPathId IsNot Nothing Then
            ' 権限チェック
            Await careerPathService.Can(careerPathId)
        Else
            ' 権限チェック
            PolicyUtil.CanSameCorp(corpSEQ)

            ' デフォルトキャリアパスの最新を表示する
            Dim cs = Await careerPathSQL.ListCareerPathOptionsWoCurrentByCodeAsync(corpSEQ, G.DEFAULT_CAREERPATH_CODE)
            If cs.Count = 0 Then
                Return Nothing
            Else
                careerPathId = cs(0).Value
            End If
        End If

        ' テンプレートキャリアパスが指定されていた場合は、テンプレートキャリアパスから生成されたキャリアパスに変更する
        Dim キャリアパスチェック用 = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        If キャリアパスチェック用.年度 = G.DEFAULT_CAREERPATH_YEAR Then
            Dim キャリアパスチェック用一覧 = Await careerPathSQL.ListCareerPathOptionsWoCurrentByCodeAsync(corpSEQ, キャリアパスチェック用.コード)
            If キャリアパスチェック用一覧.Count <> 0 Then
                careerPathId = キャリアパスチェック用一覧(0).Value
            Else
                Throw New ErrorPageException("選択したキャリアパスの年度評価がありません。")
            End If
        End If

        Dim 社員一覧 = Await assessmentEmployeeSQL.ListAssessmentEmployeesAsync(careerPathId)

        ' 一括ボタン表示を設定
        Dim 一括ボタン表示 = True
        Dim existsAddFlg = 社員一覧.Exists(Function(m) Not m.追加フラグ)
        If existsAddFlg Then
            一括ボタン表示 = False
        End If

        Dim キャリアパス = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim キャリアパスタイトル = careerPathSQL.GetCareerPathTitle(キャリアパス)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsWoCurrentByCodeAsync(corpSEQ, キャリアパス.コード)

        ' テンプレートキャリアパスを取得する
        Dim 同一コードキャリア一覧 = Await careerPathSQL.ListCareerPathByCodeAsync(corpSEQ, キャリアパス.コード)
        Dim テンプレートキャリアパス = 同一コードキャリア一覧.Find(Function(m) m.年度 = G.DEFAULT_CAREERPATH_YEAR)
        Dim CareerPathTempleteId = 0
        If テンプレートキャリアパス IsNot Nothing Then
            CareerPathTempleteId = テンプレートキャリアパス.CareerPathId
        End If
        Dim 会社のキャリアパス一覧 = Await careerPathSQL.ListCareerPathsDbAsync(corpSEQ)
        Dim テンプレートキャリアパス一覧 = 会社のキャリアパス一覧.FindAll(Function(m) m.年度 = G.DEFAULT_CAREERPATH_YEAR)
        Dim テンプレート一覧 = New List(Of SelectListItem)
        For Each templateCareerPath In テンプレートキャリアパス一覧
            テンプレート一覧.Add(New SelectListItem With {.Text = templateCareerPath.キャリアパス名, .Value = templateCareerPath.Id})
        Next

        Dim v = New AssessmentEmployeesViewModel With {
            .CareerPathId = careerPathId,
            .CareerPathTempleteId = CareerPathTempleteId,
            .社員一覧 = 社員一覧,
            .一括ボタン表示 = 一括ボタン表示,
            .コアバリュー設定 = キャリアパス.コアバリュー設定,
            .キャリアパスタイトル = キャリアパスタイトル,
            .キャリアパス一覧 = キャリアパス一覧,
            .テンプレート一覧 = テンプレート一覧
        }

        Return v
    End Function

    ' [get] 社員
    Public Async Function GetAssessmentEmployeeDbAsync(assessmentEmployeeId As Integer) As Task(Of 年度評価個人設定)
        ' 権限チェック
        Await Can(assessmentEmployeeId)

        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Return a
    End Function

    ' [get] 社員
    Public Async Function GetAssessmentEmployeeAsync(assessmentEmployeeId As Integer) As Task(Of AssessmentEmployeePageViewModel)
        ' 権限チェック
        Await Can(assessmentEmployeeId)

        Dim employee = Await assessmentEmployeeSQL.GetAssessmentEmployeeAsync(assessmentEmployeeId)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(a.キャリアパスId)
        Dim 給与一覧 = Await salarySQL.ListSalaryOptionAsync(c.Id)
        Dim 賞与一覧 = Await bonusSQL.ListBonusOptionAsync(c.Id)
        Dim 連動手当一覧 = Await dynamicAllowanceSQL.ListDynamicAllowanceOptionAsync(c.Id)
        Dim 固定手当一覧 = Await staticAllowanceSQL.ListStaticAllowanceOptionAsync(c.Id)
        Dim 部署一覧 = Await sectionSQL.ListSectionOptionsAsync(c.事業所SEQ)
        Dim 役職一覧 = Await positionSQL.ListPositionOptionsAsync(c.事業所SEQ)
        Dim 評価者一覧 = Await userSQL.ListUserOptionsAsync(c.事業所SEQ, False)
        ' 評価対象者を除く
        評価者一覧 = 評価者一覧.FindAll(Function(m) m.Value <> a.評価対象者SEQ)
        Dim 期初ステージ一覧 = Await careerPathSQL.ListCareerPathStageOptionsAsync(c.Id, c.ステージ数)
        Dim 期初ランク一覧 = paymentService.ListRankOptions()
        Dim 調整額符号 = New List(Of SelectListItem) From {
            New SelectListItem With {.Text = "増額する", .Value = "1", .Selected = True},
            New SelectListItem With {.Text = "減額する", .Value = "2"}
        }

        ' 期初ステージの初期値を保持
        If employee.期初ステージ Is Nothing Then
            employee.初期表示_期初ステージ = -1
        Else
            employee.初期表示_期初ステージ = employee.期初ステージ
        End If

        '調整給・賞与の増減の判定と保持
        employee.調整給_符号 = G.PLUS_ADJUSTED_SALARY
        employee.調整賞与1_符号 = G.PLUS_ADJUSTED_SALARY
        employee.調整賞与2_符号 = G.PLUS_ADJUSTED_SALARY
        If employee.調整給額 < 0 Then
            employee.調整給_符号 = G.NEGATIVE_ADJUSTED_SALARY
        End If
        If employee.調整賞与1 < 0 Then
            employee.調整賞与1_符号 = G.NEGATIVE_ADJUSTED_SALARY
        End If
        If employee.調整賞与2 < 0 Then
            employee.調整賞与2_符号 = G.NEGATIVE_ADJUSTED_SALARY
        End If

        Dim v = New AssessmentEmployeePageViewModel With {
            .Employee = employee,
            .給与一覧 = 給与一覧,
            .賞与一覧 = 賞与一覧,
            .固定手当一覧 = 固定手当一覧,
            .連動手当一覧 = 連動手当一覧,
            .部署一覧 = 部署一覧,
            .役職一覧 = 役職一覧,
            .評価者一覧 = 評価者一覧,
            .期初ステージ一覧 = 期初ステージ一覧,
            .期初ランク一覧 = 期初ランク一覧,
            .調整額符号一覧 = 調整額符号
        }
        Return v
    End Function

    ' [update] 社員
    Public Async Function UpdateAssessmentEmployeeAsync(viewModel As AssessmentEmployeeViewModel) As Task
        ' 権限チェック
        Await Can(viewModel.Id)

        '調整給・賞与の増減処理
        If viewModel.調整給_符号 = G.NEGATIVE_ADJUSTED_SALARY Then
            viewModel.調整給額 *= -1
        End If
        If viewModel.調整賞与1_符号 = G.NEGATIVE_ADJUSTED_SALARY Then
            viewModel.調整賞与1 *= -1
        End If
        If viewModel.調整賞与2_符号 = G.NEGATIVE_ADJUSTED_SALARY Then
            viewModel.調整賞与2 *= -1
        End If

        Await assessmentEmployeeSQL.UpdateAssessmentEmployeeAsync(viewModel)
    End Function

    Private Function ValidateCoreValue(
        userSEQ As Integer?,
        count As Integer,
        maxCount As Integer,
        users As List(Of Integer)
    ) As Boolean
        If count <= maxCount Then
            If userSEQ Is Nothing Then
                Return False
            End If

            If users.Contains(userSEQ) Then
                Return False
            End If

            users.Add(userSEQ)
        End If

        Return True
    End Function

    ' [create] 社員
    Public Async Function CreateAssessmentEmployeeAsync(careerPathId As Integer, userSEQ As Integer) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)
        Await employeeService.Can(userSEQ)

        Await assessmentEmployeeSQL.CreateAssessmentEmployeeAsync(careerPathId, userSEQ)
    End Function

    ' [create] 社員
    Public Async Function CreateAssessmentEmployeesAllAsync(careerPathId As Integer) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await assessmentEmployeeSQL.CreateAssessmentEmployeesAsync(careerPathId)
    End Function

    ' [get] 社員
    Public Async Function GetAssessmentEmployeeCoreValueAsync(assessmentEmployeeId As Integer) As Task(Of AssessmentEmployeeCoreValuesViewModel)
        ' 権限チェック
        Await Can(assessmentEmployeeId)

        Dim v = Await assessmentEmployeeSQL.ListAssessmentEmployeeCoreValuesAsync(assessmentEmployeeId)
        Return v
    End Function

    ' [update] 社員
    Public Async Function UpdateAssessmentEmployeeCoreValueAsync(viewModel As AssessmentEmployeeCoreValuesViewModel) As Task
        ' 権限チェック
        Await Can(viewModel.AssessmentEmployeeId)

        Await assessmentEmployeeSQL.UpdateAssessmentEmployeeCoreValuesAsync(viewModel)
    End Function

    ' [list] 進捗一覧
    Public Async Function ListAssessmentProgressesAsync(corpSEQ As Integer, careerPathId As Integer?) As Task(Of AssessmentProgressesViewModel)
        If careerPathId IsNot Nothing Then
            ' 権限チェック
            Await careerPathService.Can(careerPathId)
        Else
            ' 権限チェック
            PolicyUtil.CanSameCorp(corpSEQ)
            ' デフォルトキャリアパスの最新を表示する
            Dim cs = Await careerPathSQL.ListCareerPathOptionsWoCurrentByCodeAsync(corpSEQ, G.DEFAULT_CAREERPATH_CODE)
            If cs.Count = 0 Then
                Return Nothing
            Else
                careerPathId = cs(0).Value
            End If
        End If

        ' テンプレートキャリアパスが指定されていた場合は、テンプレートキャリアパスから生成されたキャリアパスに変更する
        Dim キャリアパスチェック用 = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        If キャリアパスチェック用.年度 = G.DEFAULT_CAREERPATH_YEAR Then
            Dim キャリアパスチェック用一覧 = Await careerPathSQL.ListCareerPathOptionsWoCurrentByCodeAsync(corpSEQ, キャリアパスチェック用.コード)
            If キャリアパスチェック用一覧.Count <> 0 Then
                careerPathId = キャリアパスチェック用一覧(0).Value
            Else
                Throw New ErrorPageException("選択したキャリアパスの年度評価がありません。")
            End If
        End If

        Dim 進捗一覧 = Await assessmentProgressSQL.ListAssessmentProgressAsync(careerPathId)

        ' 一括ボタン表示を設定
        Dim 一括ボタン表示 = True
        Dim existsAddFlg = 進捗一覧.Exists(Function(m) Not m.評価開始状態 = AssessmentProgressTableViewModel.STATUS_03_WAIT_ADD)
        If existsAddFlg Then
            一括ボタン表示 = False
        End If

        Dim キャリアパス = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim キャリアパスタイトル = careerPathSQL.GetCareerPathTitle(キャリアパス)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsWoCurrentByCodeAsync(corpSEQ, キャリアパス.コード)

        ' テンプレートキャリアパスを取得する
        Dim 同一コードキャリア一覧 = Await careerPathSQL.ListCareerPathByCodeAsync(corpSEQ, キャリアパス.コード)
        Dim テンプレートキャリアパス = 同一コードキャリア一覧.Find(Function(m) m.年度 = G.DEFAULT_CAREERPATH_YEAR)
        Dim CareerPathTempleteId = 0
        If テンプレートキャリアパス IsNot Nothing Then
            CareerPathTempleteId = テンプレートキャリアパス.CareerPathId
        End If
        Dim 会社のキャリアパス一覧 = Await careerPathSQL.ListCareerPathsDbAsync(corpSEQ)
        Dim テンプレートキャリアパス一覧 = 会社のキャリアパス一覧.FindAll(Function(m) m.年度 = G.DEFAULT_CAREERPATH_YEAR)
        Dim テンプレート一覧 = New List(Of SelectListItem)
        For Each templateCareerPath In テンプレートキャリアパス一覧
            テンプレート一覧.Add(New SelectListItem With {.Text = templateCareerPath.キャリアパス名, .Value = templateCareerPath.Id})
        Next

        Dim v = New AssessmentProgressesViewModel With {
            .進捗一覧 = 進捗一覧,
            .一括ボタン表示 = 一括ボタン表示,
            .CareerPathId = careerPathId,
            .CareerPathTempleteId = CareerPathTempleteId,
            .キャリアパスタイトル = キャリアパスタイトル,
            .キャリアパス一覧 = キャリアパス一覧,
            .テンプレート一覧 = テンプレート一覧
        }

        Return v
    End Function

    ' [get] 進捗
    Public Async Function GetAssessmentProgressAsync(assessmentEmployeeId As Integer) As Task(Of AssessmentProgressPageViewModel)
        ' 権限チェック
        Await Can(assessmentEmployeeId)

        Dim progress = Await assessmentProgressSQL.GetAssessmentProgressAsync(assessmentEmployeeId)
        Dim コアバリュー進捗一覧 = ListCoreValueProgressOptions()
        Dim 進捗一覧 = ListProgressOptions()

        Dim v = New AssessmentProgressPageViewModel With {
            .Progress = progress,
            .コアバリュー進捗一覧 = コアバリュー進捗一覧,
            .進捗一覧 = 進捗一覧
        }

        Return v
    End Function

    Private Function ListProgressOptions() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem)

        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(0), .Value = 0})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(1), .Value = 1})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(2), .Value = 2})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(3), .Value = 3})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(4), .Value = 4})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(5), .Value = 5})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(6), .Value = 6})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(7), .Value = 7})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(8), .Value = 8})

        Return list
    End Function

    Private Function ListCoreValueProgressOptions() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem)

        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(5), .Value = 5})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(6), .Value = 6})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(7), .Value = 7})
        list.Add(New SelectListItem With {.Text = StatusUtil.GetStatusStr(8), .Value = 8})

        Return list
    End Function

    ' [update] 進捗
    Public Async Function UpdateAssessmentProgressAsync(viewModel As AssessmentProgressViewModel) As Task
        ' 権限チェック
        Await Can(viewModel.年度評価個人設定Id)

        Await assessmentProgressSQL.UpdateAssessmentProgressAsync(viewModel)
    End Function

    ' [update] 進捗
    Public Async Function ReAssessmentAsync(assessmentEmployeeId As Integer) As Task
        ' 権限チェック
        Await Can(assessmentEmployeeId)

        Await assessmentProgressSQL.ReAssesmentAsync(assessmentEmployeeId)
    End Function

    ' [create] 進捗
    Public Async Function CreateAssessmentProgressAsync(assessmentEmployeeId As Integer, uri As String) As Task
        ' 権限チェック
        Await Can(assessmentEmployeeId)

        Await assessmentProgressSQL.CreateAssessmentProgressAsync(assessmentEmployeeId, uri)
    End Function

    ' [create] 進捗
    Public Async Function CreateAssessmentProgressesAllAsync(careerPathId As Integer, uri As String) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await assessmentProgressSQL.CreateAssessmentProgressesAsync(careerPathId, uri)
    End Function

    ' [create] 評価
    Public Async Function CreateAssessmentAsync(
        corpSEQ As Integer,
        careerPathId As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        ' キャリアパスを取得
        Dim c = Await careerPathSQL.GetCareerPathAsync(careerPathId)

        ' 評価の開始チェック
        Dim careerPaths = Await careerPathSQL.ListCareerPathsDbAsync(corpSEQ, year)

        ' - 既に開始されているかチェック
        Dim exists = careerPaths.Find(Function(m) c.キャリアパスコード = m.コード And year = m.年度 And evaluationCount = m.評価回数)
        If exists IsNot Nothing Then
            Throw New ErrorPageException("既に評価が開始されています。")
        End If

        ' - 総合評価回数が2回の場合、1回目の評価が存在するかチェック
        If evaluationCount = 2 Then
            Dim careerPathFirstEvaluation = careerPaths.Find(Function(m) c.キャリアパスコード = m.コード And year = m.年度 And m.評価回数 = 1)
            If careerPathFirstEvaluation Is Nothing Then
                Throw New ErrorPageException("1回目の評価が開始されていません。")
            End If

            ' 総合評価が2回の場合、1回目の総合評価をコピーするためキャリアパスを変更する
            careerPathId = careerPathFirstEvaluation.Id
            c = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        End If

        ' 評価できる状態を判定
        ' - コンピテンシーが設定されているか確認
        ' - ウエイトが設定されているか確認
        Dim stages = c.ステージ一覧
        For Each stage In stages
            Dim wSum = careerPathSQL.SumWeight(
                stage.ウェイト.個人目標_上期_ウェイト,
                stage.ウェイト.個人目標_下期_ウェイト,
                stage.ウェイト.コンピテンシー_ウェイト,
                stage.ウェイト.コアバリュー_ウェイト,
                c.評価設定.評価対象.目標管理評価回数,
                c.評価設定.評価対象.コンピテンシー評価フラグ,
                c.評価設定.評価対象.コアバリュー評価フラグ,
                c.評価設定.評価対象.目標達成を評価フラグ
            )

            If wSum <> 100 Then
                Throw New ErrorPageException(String.Format("「{0}」 の ウエイトの合計が 100 ではありません。", stage.ステージ名))
            End If

            If c.評価設定.評価対象.コンピテンシー評価フラグ Then
                If stage.設定コンピテンシー数 = 0 Then
                    Throw New ErrorPageException(String.Format("「{0}」の コンピテンシーが設定されていません。", stage.ステージ名))
                End If
            End If
        Next

        ' - コアバリューが設定されているか確認

        If c.評価設定.評価対象.コアバリュー評価フラグ Then
            Dim coreValues = Await coreValueGoalSQL.ListCoreValueWithoutEmpty(c.事業所SEQ, c.年度, c.評価回数)
            If coreValues.Count = 0 Then
                Throw New ErrorPageException("コアバリューが設定されていません。")
            End If
        End If

        If Not c.評価設定.評価対象.コアバリュー評価フラグ AndAlso Not c.評価設定.評価対象.コンピテンシー評価フラグ AndAlso Not c.評価設定.評価対象.目標達成を評価フラグ Then
            Throw New ErrorPageException("評価対象が選択されていません。目標、コンピテンシー、またはコアバリューを評価対象として選択してください。")
        End If

        ' 評価の作成
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim n = Await careerPathSQL.CopyCareerPathAsync(careerPathId, year, evaluationCount)

            Await gradeSQL.CopyGradeAsync(careerPathId, n.Id)
            Await evaluationGradeSQL.CopyGradeAsync(careerPathId, n.Id)

            Await corpCompetencySQL.CopyCompetencyAsync(corpSEQ, year, evaluationCount)
            Await coreValueGoalSQL.CopyCoreValueAsync(corpSEQ, year, evaluationCount)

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
        End Using
    End Function

    ' [get] 評価
    Public Async Function GetAssessmentAsync(corpSEQ As Integer, careerPathId As Integer?) As Task(Of AssessmentViewModel)
        ' デフォルトを設定する
        If careerPathId Is Nothing Then
            Dim t = Await careerPathSQL.GetDefaultCareerPathAsync(corpSEQ)
            careerPathId = t.Id
        End If

        ' コードを取得する
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim 総合評価一覧 = Await careerPathSQL.ListCareerPathByCodeAsync(corpSEQ, c.コード)

        ' 表示対象のキャリアパスを取得
        ' - キャリアパステンプレートが存在する場合: キャリアパステンプレートを表示
        ' - キャリアパステンプレートが存在しない場合: キャリアパス過去最新を表示
        Dim キャリアパス As AssessmentYearViewModel = Nothing
        Dim キャリアパステンプレート = 総合評価一覧.Find(Function(m) m.年度 = 0)
        If 総合評価一覧.Count = 0 Then
            Throw New ResourceNotFoundException("キャリアパスが存在しません。")
        End If
        Dim キャリアパス過去最新年度 = 総合評価一覧.Max(Function(m) m.年度)
        Dim キャリアパス過去最新 = 総合評価一覧.Find(Function(m) m.年度 <> 0 And m.年度 = キャリアパス過去最新年度)
        If キャリアパステンプレート Is Nothing And キャリアパス過去最新 Is Nothing Then
            Throw New ResourceNotFoundException("キャリアパスが存在しません。")
        ElseIf キャリアパステンプレート IsNot Nothing Then
            キャリアパス = キャリアパステンプレート
        Else
            キャリアパス = キャリアパス過去最新
        End If

        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAtCodeAsync(corpSEQ)
        Dim キャリアパスタイトル = キャリアパス.キャリアパス名
        Dim 評価回数一覧 = ListEvaluationCount()
        Dim v = New AssessmentViewModel With {
            .キャリアパス一覧 = キャリアパス一覧,
            .CareerPathId = careerPathId,
            .キャリアパスタイトル = キャリアパスタイトル,
            .year = Now.Year,
            .総合評価一覧 = 総合評価一覧,
            .evaluationCount = 1,
            .評価回数一覧 = ListEvaluationCount(),
            .評価回数設定 = キャリアパス.評価回数設定
        }

        Return v
    End Function

    Private Function ListEvaluationCount() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem)
        list.Add(New SelectListItem With {.Text = "1回目", .Value = 1})
        list.Add(New SelectListItem With {.Text = "2回目", .Value = 2})
        Return list
    End Function

    Public Async Function GetAssessmentImportAsync(corpSEQ As Integer, careerPathId As Integer) As Task(Of AssessmentImportCSVViewModel)
        ' テンプレートキャリアパスが指定されていた場合は、テンプレートキャリアパスから生成されたキャリアパスに変更する
        Dim キャリアパスチェック用 = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        If キャリアパスチェック用.年度 = G.DEFAULT_CAREERPATH_YEAR Then
            Dim キャリアパスチェック用一覧 = Await careerPathSQL.ListCareerPathOptionsWoCurrentByCodeAsync(corpSEQ, キャリアパスチェック用.コード)
            If キャリアパスチェック用一覧.Count <> 0 Then
                careerPathId = キャリアパスチェック用一覧(0).Value
            Else
                Throw New ErrorPageException("選択したキャリアパスの年度評価がありません。")
            End If
        End If

        Dim 上期下期 = ListHalf()
        Dim v = New AssessmentImportCSVViewModel With {
            .CareerPathId = careerPathId,
            .上期下期 = 上期下期
        }
        Return v
    End Function

    Private Function ListHalf() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem)
        list.Add(New SelectListItem With {.Text = "上期", .Value = 1})
        list.Add(New SelectListItem With {.Text = "下期", .Value = 2})
        Return list
    End Function

    Public Function RequiredItemsIsNullOrEmpty(employs As AssessmentEmployeeTableViewModel) As Boolean

        If employs.期初ステージ Is Nothing Then
            Return True
        End If
        If employs.期初ステージ = 0 Then
            Return True
        End If
        If employs.期初ランク Is Nothing Then
            Return True
        End If
        If employs.期初ランク = 0 Then
            Return True
        End If
        If employs.評価者1 = "" Then
            Return True
        End If
        If employs.評価者2 = "" Then
            Return True
        End If

        Return False
    End Function

    Public Async Function GetAllProgress(corpSEQ As Integer, Optional year? As Integer = Nothing, Optional viewModels As PersonalProgressPageViewModel = Nothing) As Task(Of PersonalProgressPageViewModel)
        Dim listEmployee = Await employeeService.ListEmployeesAsync(corpSEQ)
        If viewModels.FilterModel IsNot Nothing Then
            If viewModels.FilterModel.氏名 IsNot Nothing Then
                listEmployee.社員一覧 = listEmployee.社員一覧.Where(Function(m) m.氏名 IsNot Nothing AndAlso m.氏名.Contains(viewModels.FilterModel.氏名)).ToList()
            End If
            If viewModels.FilterModel.部署 IsNot Nothing Then
                listEmployee.社員一覧 = listEmployee.社員一覧.Where(Function(m) m.所属部署 IsNot Nothing AndAlso m.所属部署.Contains(viewModels.FilterModel.部署)).ToList()
            End If
            If viewModels.FilterModel.役職 IsNot Nothing Then
                listEmployee.社員一覧 = listEmployee.社員一覧.Where(Function(m) m.役職 IsNot Nothing AndAlso m.役職.Contains(viewModels.FilterModel.役職)).ToList()
            End If
        End If

        Dim listAssessment = Await assessmentSQL.GetListProgressWithLatestYearAsync(corpSEQ, listEmployee, year, viewModels)
        If viewModels.SortFields.Count > 0 Then
            listAssessment.SortFields = viewModels.SortFields
            listAssessment.SortOrders = viewModels.SortOrders
            For i As Integer = 0 To viewModels.SortFields.Count - 1
                Select Case viewModels.SortFields(i)
                    Case "社員番号"
                        listAssessment.ListProgress = If(viewModels.SortOrders(i).ToLower() = "desc",
                             listAssessment.ListProgress.OrderByDescending(Function(m) m.社員番号).ToList(),
                             listAssessment.ListProgress.OrderBy(Function(m) m.社員番号).ToList())
                    Case "氏名"
                        listAssessment.ListProgress = If(viewModels.SortOrders(i).ToLower() = "desc",
                             listAssessment.ListProgress.OrderByDescending(Function(m) m.氏名).ToList(),
                             listAssessment.ListProgress.OrderBy(Function(m) m.氏名).ToList())
                    Case "部門"
                        listAssessment.ListProgress = If(viewModels.SortOrders(i).ToLower() = "desc",
                             listAssessment.ListProgress.OrderByDescending(Function(m) m.所属部署).ToList(),
                             listAssessment.ListProgress.OrderBy(Function(m) m.所属部署).ToList())
                    Case "役職"
                        listAssessment.ListProgress = If(viewModels.SortOrders(i).ToLower() = "desc",
                             listAssessment.ListProgress.OrderByDescending(Function(m) m.役職).ToList(),
                             listAssessment.ListProgress.OrderBy(Function(m) m.役職).ToList())
                End Select
            Next
        End If
        Return listAssessment
    End Function
End Class