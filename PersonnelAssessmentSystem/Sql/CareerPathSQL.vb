Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Transactions
Imports PersonnelAssessmentSystem.CareerPathStageSQL

Public Class CareerPathSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly corpPositionSQL As CorpPositionSQL

    Sub New(db)
        Me.db = db
        corpPositionSQL = New CorpPositionSQL(db)
    End Sub

    ' [list] キャリアパス コード
    Public Async Function ListCareerPathOptionsAtCodeAsync(
        corpSEQ As Integer
    ) As Task(Of List(Of SelectListItem))
        Dim query = QueryListCareerPaths(corpSEQ)
        Dim careerPaths = Await query.ToListAsync

        Dim codeCheck = New Dictionary(Of Integer, Integer)

        Dim options = New List(Of SelectListItem)
        For Each c In careerPaths
            If codeCheck.ContainsKey(c.コード) Then
                Continue For
            End If
            codeCheck(c.コード) = c.コード

            options.Add(New SelectListItem With {
                .Text = c.キャリアパス名,
                .Value = c.Id
            })
        Next

        Return options
    End Function

    ' [list] キャリアパス コード
    Public Async Function ListCareerPathOptionsWoCurrentByCodeAsync(
        corpSEQ As Integer,
        code As Integer
    ) As Task(Of List(Of SelectListItem))
        Dim careerPaths = Await ListCareerPathsDbAsync(corpSEQ)
        careerPaths = careerPaths.
            FindAll(Function(m) m.コード = code And m.年度 <> 0).
            FindAll(Function(m) Not (m.評価回数設定 = 1 And m.評価回数 = 2)). ' 総合評価回数が1回の場合に2回目の評価は表示しない
            OrderByDescending(Function(m) m.年度).
            ThenByDescending(Function(m) m.評価回数).
            ToList

        Dim options = New List(Of SelectListItem)
        For Each careerPath In careerPaths
            Dim text = GetCareerPathTitle(careerPath)
            options.Add(New SelectListItem With {.Text = text, .Value = careerPath.Id})
        Next

        Return options
    End Function

    ' [list] キャリアパス オプション
    Public Async Function ListCareerPathOptionsAsync(
        corpSEQ As Integer,
        Optional year As Integer? = Nothing
    ) As Task(Of List(Of SelectListItem))
        Dim careerPaths = Await ListCareerPathsDbAsync(corpSEQ, year)
        careerPaths = careerPaths.
            FindAll(Function(m) Not (m.評価回数設定 = 1 And m.評価回数 = 2)). ' 総合評価回数が1回の場合に2回目の評価は表示しない
            OrderByDescending(Function(m) m.年度).
            ThenByDescending(Function(m) m.評価回数).
            ToList

        ' テンプレートを先頭にする
        Dim findAll = careerPaths.FindAll(Function(m) m.年度 = 0)
        If findAll.Count <> 0 Then
            careerPaths.InsertRange(0, findAll)
            careerPaths.RemoveRange(careerPaths.Count - findAll.Count, findAll.Count)
        End If

        Dim options = New List(Of SelectListItem)
        For Each careerPath In careerPaths
            Dim text = GetCareerPathTitle(careerPath)
            options.Add(New SelectListItem With {.Text = text, .Value = careerPath.Id})
        Next

        Return options
    End Function

    Public Function GetCareerPathTitle(careerPath As キャリアパス) As String
        Dim text = String.Format("{0}年度-{1}回目-{2}", careerPath.年度, careerPath.評価回数, careerPath.キャリアパス名)
        If careerPath.評価回数設定 = 1 Then
            text = String.Format("{0}年度-{1}", careerPath.年度, careerPath.キャリアパス名)
        End If
        If careerPath.年度 = 0 Then
            text = String.Format("テンプレート-{0}", careerPath.キャリアパス名)
        End If

        Return text
    End Function

    Public Function GetTargetManagementEvaluation(id As Integer) As Integer
        Dim careerPath = db.キャリアパス.Find(id)
        Return careerPath.目標管理評価回数
    End Function
    Public Function GetEvaluationCountSetting(id As Integer) As Integer
        Dim careerPath = db.キャリアパス.Find(id)
        Return careerPath.評価回数設定
    End Function

    ' [list] キャリアパス 年度 個人 オプション
    Public Async Function ListCareerPathYearOptionsByUserSEQAsync(corpSEQ As Integer, userSEQ As Integer) As Task(Of List(Of SelectListItem))
        Dim query = From a In db.年度評価個人設定
                    Join p In db.年度評価個人進捗 On p.年度評価個人設定Id Equals a.Id
                    Join c In QueryListCareerPaths(corpSEQ) On a.キャリアパスId Equals c.Id
                    Where a.評価対象者SEQ = userSEQ
                    Select c

        Dim careerPaths = Await query.ToListAsync

        Dim years = careerPaths.Select(Function(c) c.年度).Distinct.OrderBy(Function(y) y)

        Dim options = New List(Of SelectListItem)
        For Each y In years
            If y <> 0 Then
                options.Add(New SelectListItem With {
                    .Value = y,
                    .Text = String.Format("{0}年", y)
                })
            End If
        Next

        Return options
    End Function

    ' [list] キャリアパス 年度 オプション
    Public Async Function ListCareerPathYearOptionsAsync(corpSEQ As Integer, Optional includeCurrent As Boolean = False) As Task(Of List(Of SelectListItem))
        Dim careerPaths = Await ListCareerPathsDbAsync(corpSEQ)
        Dim years = careerPaths.Select(Function(c) c.年度).Distinct.OrderBy(Function(y) y)

        Dim options = New List(Of SelectListItem)
        For Each y In years
            If y <> 0 Then
                options.Add(New SelectListItem With {
                    .Value = y,
                    .Text = String.Format("{0}年", y)
                })
            Else
                If includeCurrent Then
                    options.Add(New SelectListItem With {
                        .Value = y,
                        .Text = "テンプレート"
                    })
                End If
            End If
        Next

        Return options
    End Function

    ' [query: list] キャリアパス DB
    Public Function QueryListCareerPaths(
        corpSEQ As Integer,
        Optional year As Integer? = Nothing
    ) As IQueryable(Of キャリアパス)
        Dim query = db.キャリアパス.Where(Function(m) m.事業所SEQ = corpSEQ)

        If year IsNot Nothing Then
            query = query.Where(Function(m) m.年度 = year)
        End If

        Return query
    End Function

    ' [list] キャリアパス コード オプション
    Public Async Function ListCareerPathByCodeAsync(
        corpSEQ As Integer,
        code As Integer
    ) As Task(Of List(Of AssessmentYearViewModel))
        Dim query = QueryListCareerPaths(corpSEQ).Where(Function(m) m.コード = code)
        Dim careerPaths = Await query.ToListAsync

        careerPaths = careerPaths.
            FindAll(Function(m) Not (m.評価回数設定 = 1 And m.評価回数 = 2)). ' 総合評価回数が1回の場合は2回目の評価は表示しない
            OrderByDescending(Function(m) m.年度).
            ThenByDescending(Function(m) m.評価回数).
            ToList

        Dim years = New List(Of AssessmentYearViewModel)
        For Each c In careerPaths
            years.Add(New AssessmentYearViewModel With {
                .年度 = c.年度,
                .評価回数 = c.評価回数,
                .CareerPathId = c.Id,
                .キャリアパス名 = c.キャリアパス名,
                .評価回数設定 = c.評価回数設定,
                .コード = c.コード,
                .AssessmentId = 1
            })
        Next

        Return years
    End Function

    ' [list] キャリアパス DB
    Public Async Function ListCareerPathsDbAsync(
        corpSEQ As Integer,
        Optional year As Integer? = Nothing
    ) As Task(Of List(Of キャリアパス))
        Dim careerPaths = Await QueryListCareerPaths(corpSEQ, year).ToListAsync
        Return careerPaths
    End Function

    ' [list] キャリアパスステージ DB
    Public Async Function ListCareerPathStagesDbAsync(
        careerPathId As Integer,
        Optional stageMax As Integer = G.MAX_STAGE_COUNT
    ) As Task(Of List(Of キャリアパスステージ))

        Dim careerPaths = Await (From a In db.キャリアパスステージ
                                 Where a.キャリアパスId = careerPathId
                                 Where a.ステージコード <= stageMax
                                 Order By a.ステージコード).ToListAsync
        Return careerPaths
    End Function

    ' [list] キャリアパスステージコンピテンシー DB
    Public Async Function ListCareerPathStageCompetenciesDbAsync(careerPathId As Integer) As Task(Of List(Of キャリアパスステージコンピテンシー))
        Dim careerPaths = Await (From a In db.キャリアパスステージコンピテンシー
                                 Where a.キャリアパスId = careerPathId
                                 Order By a.ステージコード, a.コンピテンシーNo).ToListAsync

        Return careerPaths
    End Function

    ' [list] キャリアパスステージコンピテンシー (ステージコードで絞り込み) DB
    Public Async Function ListCareerPathStageCompetenciesDbAsync(careerPathId As Integer, stageCode As Integer) As Task(Of List(Of キャリアパスステージコンピテンシー))
        Dim careerPaths = Await (From a In db.キャリアパスステージコンピテンシー
                                 Where a.キャリアパスId = careerPathId
                                 Where a.ステージコード = stageCode
                                 Order By a.コンピテンシーNo).ToListAsync

        Return careerPaths
    End Function

    ' [get] キャリアパスステージ DB
    Public Async Function GetCareerPathStageDbAsync(careerPathId As Integer, stageCode As Integer?) As Task(Of キャリアパスステージ)
        Dim careerPath = Await db.キャリアパスステージ.FindAsync(careerPathId, stageCode)

        If careerPath Is Nothing Then
            Throw New ResourceNotFoundException("キャリアパスステージが存在しません。")
        End If

        Return careerPath
    End Function

    ' [get] キャリアパス デフォルト DB
    Public Async Function GetDefaultCareerPathAsync(corpSEQ As Integer) As Task(Of キャリアパス)
        Dim careerPath = Await (From a In db.キャリアパス
                                Where a.事業所SEQ = corpSEQ
                                Where a.年度 = 0
                                Where a.コード = G.DEFAULT_CAREERPATH_CODE
                                Where a.評価回数 = 1).FirstOrDefaultAsync

        If careerPath Is Nothing Then
            Throw New ResourceNotFoundException("キャリアパスが存在しません。")
        End If

        Return careerPath
    End Function

    ' [list] キャリアパス ステージ オプション
    Public Async Function ListCareerPathStageOptionsAsync(careerPathId As Integer, Optional stageMax As Integer = G.MAX_STAGE_COUNT) As Task(Of List(Of SelectListItem))
        Dim stages = Await ListCareerPathStagesDbAsync(careerPathId, stageMax)

        Dim options = New List(Of SelectListItem)

        For Each stage In stages
            options.Add(New SelectListItem With {
                .Text = stage.ステージタイトル,
                .Value = stage.ステージコード
            })
        Next

        Return options
    End Function

    ' [get] キャリアパス DB
    Public Async Function GetCareerPathDbAsync(id As Integer) As Task(Of キャリアパス)
        Dim careerPath = Await db.キャリアパス.FindAsync(id)

        If careerPath Is Nothing Then
            Throw New ResourceNotFoundException("キャリアパスが存在しません。")
        End If

        Return careerPath
    End Function

    ' [get] キャリアパス DB
    Public Async Function GetCareerPathDeadlineDbAsync(id As Integer) As Task(Of CareerPathDeadline)
        Dim careerPathDeadline = Await db.CareerPathDeadline.FindAsync(id)

        Return careerPathDeadline
    End Function
    Public Async Function GetAllCareerPathDeadlineDbAsync(id As Integer) As Task(Of List(Of CareerPathDeadline))
        Dim careerPathDeadlines = Await db.CareerPathDeadline.Where(Function(x) x.CareerPathId = id).ToListAsync()

        Return careerPathDeadlines
    End Function

    ' GetMaxCodeAsync コード
    Public Async Function GetMaxCodeAsync(評価回数 As Integer, 事業所SEQ As Integer, 年度 As Integer) As Task(Of Integer?)
        Dim maxCode = Await db.キャリアパス.Where(Function(cp) cp.評価回数 = 評価回数 AndAlso cp.事業所SEQ = 事業所SEQ AndAlso cp.年度 = 年度).Select(Function(cp) cp.コード).MaxAsync()
        Return maxCode
    End Function

    ' GetCareerPathStageWithMaxCodeAsync
    Public Async Function GetCareerPathStageWithMaxCodeAsync(careerPathId As Integer) As Task(Of キャリアパスステージ)

        Dim careerPathStage = Await db.キャリアパスステージ.Where(Function(e) e.キャリアパスId = careerPathId).OrderByDescending(Function(e) e.ステージコード).FirstOrDefaultAsync()

        If careerPathStage Is Nothing Then
            Throw New ResourceNotFoundException("キャリアパスが存在しません。")
        End If

        Return careerPathStage
    End Function

    Public Async Function GetCareerPathBonusCalAsync(careerPathId As Integer) As Task(Of キャリアパスボーナス計算)

        Dim careerPathBonus = Await db.キャリアパスボーナス計算.Where(Function(e) e.キャリアパスId = careerPathId).FirstOrDefaultAsync()

        Return careerPathBonus
    End Function

    ' [get] キャリアパス
    Public Async Function GetCareerPathAsync(id) As Task(Of CareerPathViewModel)
        Dim c = Await GetCareerPathDbAsync(id)
        Dim careerPathBonusCal = Await GetCareerPathBonusCalAsync(id)

        ' キャリアパスステージを取得する
        Dim ステージ一覧 = Await ListCareerPathStagesAsync(c.Id, c.事業所SEQ, c.年度, c.評価回数, c.ステージ数)

        Dim 表示設定 = GetCareerPathDisplay(c)
        Dim 評価設定 = GetCareerPathEvaluation(c)
        Dim 会計設定 = GetCareerPathPayment(c)
        Dim 評価期間設定 = GetCareerPathPeriod(c)
        Dim グレード設定 = GetCareerPathGrade(c)

        If careerPathBonusCal IsNot Nothing Then
            会計設定.評価別で月数を設定 = careerPathBonusCal.評価別で月数を設定
        End If

        Dim v = New CareerPathViewModel With {
            .キャリアパスId = c.Id,
            .キャリアパスコード = c.コード,
            .キャリアパス名 = c.キャリアパス名,
            .事業所SEQ = c.事業所SEQ,
            .年度 = c.年度,
            .評価回数 = c.評価回数,
            .表示設定 = 表示設定,
            .評価設定 = 評価設定,
            .会計設定 = 会計設定,
            .評価期間設定 = 評価期間設定,
            .グレード設定 = グレード設定,
            .ステージ一覧 = ステージ一覧
        }

        Return v
    End Function

    ' [get] キャリアパス テーブル
    Public Async Function GetCareerPathTableAsync(id) As Task(Of CareerPathTableViewModel)
        Dim c = Await db.キャリアパス.FindAsync(id)

        If c Is Nothing Then
            Throw New ResourceNotFoundException("キャリアパスが存在しません。")
        End If

        ' キャリアパスステージを取得する
        Dim ステージ一覧 = Await ListCareerPathTableStagesAsync(c.Id, c.事業所SEQ, c.年度, c.評価回数, c.ステージ数)

        Dim 最大コンピテンシー数 = 0
        For Each stage In ステージ一覧
            If 最大コンピテンシー数 < stage.設定コンピテンシー数 Then
                最大コンピテンシー数 = stage.設定コンピテンシー数
            End If
        Next

        Dim 表示設定 = GetCareerPathDisplay(c)
        Dim 評価設定 = GetCareerPathEvaluation(c)
        Dim 会計設定 = GetCareerPathPayment(c)
        Dim 評価期間設定 = GetCareerPathPeriod(c)
        Dim グレード設定 = GetCareerPathGrade(c)

        Dim v = New CareerPathTableViewModel With {
            .キャリアパスId = c.Id,
            .キャリアパスコード = c.コード,
            .キャリアパス名 = c.キャリアパス名,
            .年度 = c.年度,
            .評価回数 = c.評価回数,
            .表示設定 = 表示設定,
            .評価設定 = 評価設定,
            .会計設定 = 会計設定,
            .評価期間設定 = 評価期間設定,
            .グレード設定 = グレード設定,
            .ステージ一覧 = ステージ一覧,
            .最大コンピテンシー数 = 最大コンピテンシー数
        }

        Return v
    End Function

    ' [get] 表示設定
    Public Function GetCareerPathDisplay(c As キャリアパス) As CareerPathDisplayViewModel
        Dim v = New CareerPathDisplayViewModel With {
            .ステージ名表示 = c.ステージ名表示,
            .役割_責任表示 = c.役割_責任表示,
            .理念共感表示 = c.理念共感表示,
            .求める成果表示 = c.求める成果表示,
            .業務表示 = c.業務表示,
            .想定年齢表示 = c.想定年齢表示,
            .組織での格付表示 = c.組織での格付表示,
            .期間表示 = c.期間表示,
            .年収レンジ表示 = c.年収レンジ表示,
            .プレマネ比表示 = c.プレマネ比表示,
            .ステージを卒業する状態表示 = c.ステージを卒業する状態表示,
            .コンピテンシー表示 = c.コンピテンシー表示,
            .拡張1表示 = c.拡張1表示,
            .拡張2表示 = c.拡張2表示,
            .拡張3表示 = c.拡張3表示,
            .拡張4表示 = c.拡張4表示,
            .拡張5表示 = c.拡張5表示,
            .個人_ステージ名表示 = c.個人_ステージ名表示,
            .個人_役割_責任表示 = c.個人_役割_責任表示,
            .個人_理念共感表示 = c.個人_理念共感表示,
            .個人_求める成果表示 = c.個人_求める成果表示,
            .個人_業務表示 = c.個人_業務表示,
            .個人_想定年齢表示 = c.個人_想定年齢表示,
            .個人_組織での格付表示 = c.個人_組織での格付表示,
            .個人_期間表示 = c.個人_期間表示,
            .個人_年収レンジ表示 = c.個人_年収レンジ表示,
            .個人_プレマネ比表示 = c.個人_プレマネ比表示,
            .個人_ステージを卒業する状態表示 = c.個人_ステージを卒業する状態表示,
            .個人_コンピテンシー表示 = c.個人_コンピテンシー表示,
            .個人_拡張1表示 = c.個人_拡張1表示,
            .個人_拡張2表示 = c.個人_拡張2表示,
            .個人_拡張3表示 = c.個人_拡張3表示,
            .個人_拡張4表示 = c.個人_拡張4表示,
            .個人_拡張5表示 = c.個人_拡張5表示,
            .キャリアパス名 = c.キャリアパス名,
            .拡張タイトル1 = c.拡張タイトル1,
            .拡張タイトル2 = c.拡張タイトル2,
            .拡張タイトル3 = c.拡張タイトル3,
            .拡張タイトル4 = c.拡張タイトル4,
            .拡張タイトル5 = c.拡張タイトル5
        }

        Return v
    End Function

    ' [get] 評価
    Public Function GetCareerPathEvaluation(c As キャリアパス) As CareerPathEvaluationViewModel
        Dim 評価対象 = New CareerPathEvaluationTargetViewModel With {
            .コンピテンシー評価フラグ = c.コンピテンシー評価フラグ,
            .コアバリュー評価フラグ = c.コアバリュー評価フラグ,
            .目標管理評価回数 = c.目標管理評価回数,
            .目標達成を評価フラグ = c.目標達成を評価フラグ
        }
        Dim コアバリュー = New CareerPathEvaluationCoreValueViewModel With {
            .コアバリュー設定 = c.コアバリュー設定
        }
        Dim v = New CareerPathEvaluationViewModel With {
            .評価対象 = 評価対象,
            .コアバリュー = コアバリュー
        }
        Return v
    End Function

    ' [get] 支払
    Public Function GetCareerPathPayment(c As キャリアパス) As CareerPathPaymentViewModel
        Dim v = New CareerPathPaymentViewModel With {
            .賞与支払い方法 = c.賞与支払い方法,
            .賞与支払い月数 = c.賞与支払い月数,
            .賞与上期支払 = c.賞与上期支払,
            .賞与下期支払 = c.賞与下期支払,
            .賞与月数1回目支払 = c.賞与月数1回目支払,
            .賞与月数2回目支払 = c.賞与月数2回目支払,
            .賞与1支給メモ = c.賞与1支給メモ,
            .賞与2支給メモ = c.賞与2支給メモ
        }

        Return v
    End Function

    Public Function GetCareerPathBonusId(c As キャリアパスボーナス計算) As CareerPathPaymentViewModel
        Dim v = New CareerPathPaymentViewModel With {
            .賞与Id = c.賞与Id
        }

        Return v
    End Function

    ' [get] 期間
    Public Function GetCareerPathPeriod(c As キャリアパス) As CareerPathPeriodViewModel
        Dim v = New CareerPathPeriodViewModel With {
            .評価回数設定 = c.評価回数設定,
            .上期開始月_1回目 = c.上期開始月_1回目,
            .下期開始月_1回目 = c.下期開始月_1回目,
            .上期開始月_2回目 = c.上期開始月_2回目,
            .下期開始月_2回目 = c.下期開始月_2回目
        }
        Return v
    End Function

    ' [get] グレード
    Public Function GetCareerPathGrade(c As キャリアパス) As CareerPathGradeViewModel
        Dim v = New CareerPathGradeViewModel With {
            .目標上期グレード数 = c.目標上期グレード数,
            .目標下期グレード数 = c.目標下期グレード数,
            .コンピテンシーグレード数 = c.コンピテンシーグレード数,
            .コアバリューグレード数 = c.コアバリューグレード数,
            .目標評価グレード数 = c.目標評価グレード数,
            .コンピテンシー評価グレード数 = c.コンピテンシー評価グレード数,
            .コンピテンシートータル評価グレード数 = c.コンピテンシートータル評価グレード数,
            .コアバリュー評価グレード数 = c.コアバリュー評価グレード数,
            .総合評価グレード数 = c.総合評価グレード数
        }

        Return v
    End Function

    Private Async Function GetMapStageCode2Competencies(careerPathId As Integer, corpSEQ As Integer, year As Integer, evaluationCount As Integer) As Task(Of Dictionary(Of Integer, List(Of CareerPathStageCompetencyViewModel)))
        Dim competencies = Await ListCareerPathStageCompetenciesAsync(careerPathId, corpSEQ, year, evaluationCount)
        Dim mapStageCode2Competencies = New Dictionary(Of Integer, List(Of CareerPathStageCompetencyViewModel))
        For Each c In competencies
            If Not mapStageCode2Competencies.ContainsKey(c.ステージコード) Then
                mapStageCode2Competencies(c.ステージコード) = New List(Of CareerPathStageCompetencyViewModel)
            End If
            mapStageCode2Competencies(c.ステージコード).Add(c)
        Next

        Return mapStageCode2Competencies
    End Function

    ' [list] キャリアパスステージ
    Private Async Function ListCareerPathStagesAsync(
        careerPathId As Integer,
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer,
        Optional stageMax As Integer = G.MAX_STAGE_COUNT
    ) As Task(Of List(Of CareerPathStageViewModel))
        Dim stagesDb = Await ListCareerPathStagesDbAsync(careerPathId, stageMax)

        ' ステージコードとコンピテンシーの辞書を作成する
        Dim mapStageCode2Competencies = Await GetMapStageCode2Competencies(careerPathId, corpSEQ, year, evaluationCount)

        Dim stages = New List(Of CareerPathStageViewModel)
        For Each stageDb In stagesDb
            Dim コンピテンシー一覧 = New List(Of CareerPathStageCompetencyViewModel)
            If mapStageCode2Competencies.ContainsKey(stageDb.ステージコード) Then
                コンピテンシー一覧 = mapStageCode2Competencies(stageDb.ステージコード)
            End If

            Dim 設定コンピテンシー数 = 0
            For Each c In コンピテンシー一覧
                If c.コンピテンシー項目Id IsNot Nothing Then
                    設定コンピテンシー数 += 1
                End If
            Next

            Dim weight = New CareerPathStageWeightViewModel With {
                .個人目標_上期_ウェイト = stageDb.個人目標_上期_ウェイト,
                .個人目標_下期_ウェイト = stageDb.個人目標_下期_ウェイト,
                .コンピテンシー_ウェイト = stageDb.コンピテンシー_ウェイト,
                .コアバリュー_ウェイト = stageDb.コアバリュー_ウェイト
            }

            stages.Add(New CareerPathStageViewModel With {
                .ステージコード = stageDb.ステージコード,
                .ステージタイトル = stageDb.ステージタイトル,
                .ステージ名 = stageDb.ステージ名,
                .役割_責任 = stageDb.役割_責任,
                .理念共感 = stageDb.理念共感,
                .求める成果 = stageDb.求める成果,
                .業務 = stageDb.業務,
                .想定年齢下限 = stageDb.想定年齢下限,
                .想定年齢上限 = stageDb.想定年齢上限,
                .役職Id = stageDb.役職Id,
                .期間下限 = stageDb.期間下限,
                .期間上限 = stageDb.期間上限,
                .年収レンジ下限 = stageDb.年収レンジ下限,
                .年収レンジ上限 = stageDb.年収レンジ上限,
                .年収備考 = stageDb.年収備考,
                .プレマネ比_プレ = stageDb.プレマネ比_プレ,
                .プレマネ比_マネ = stageDb.プレマネ比_マネ,
                .ステージを卒業する状態 = stageDb.ステージを卒業する状態,
                .拡張1 = stageDb.拡張1,
                .拡張2 = stageDb.拡張2,
                .拡張3 = stageDb.拡張3,
                .拡張4 = stageDb.拡張4,
                .拡張5 = stageDb.拡張5,
                .コンピテンシー一覧 = コンピテンシー一覧,
                .ウェイト = weight,
                .設定コンピテンシー数 = 設定コンピテンシー数
            })
        Next

        Return stages
    End Function

    ' [list] キャリアパスステージ テーブル表示
    Private Async Function ListCareerPathTableStagesAsync(careerPathId As Integer, corpSEQ As Integer, year As Integer, evaluationCount As Integer, stageCount As Integer) As Task(Of List(Of CareerPathTableStageViewModel))
        Dim careerPathDb = Await GetCareerPathDbAsync(careerPathId)
        Dim stagesDb = Await ListCareerPathStagesDbAsync(careerPathId, stageCount)

        ' ステージコードとコンピテンシーの辞書を作成する
        Dim mapStageCode2Competencies = Await GetMapStageCode2Competencies(careerPathId, corpSEQ, year, evaluationCount)

        ' 役職のIdと役職の辞書を作成する
        Dim positions = Await corpPositionSQL.ListPositionsDbAsync(corpSEQ)
        Dim mapId2Position = New Dictionary(Of Integer, 会社役職)
        For Each position In positions
            mapId2Position(position.Id) = position
        Next

        Dim stages = New List(Of CareerPathTableStageViewModel)
        For Each stageDb In stagesDb
            Dim コンピテンシー一覧 = New List(Of CareerPathStageCompetencyViewModel)
            If mapStageCode2Competencies.ContainsKey(stageDb.ステージコード) Then
                コンピテンシー一覧 = mapStageCode2Competencies(stageDb.ステージコード)
            End If

            Dim 設定コンピテンシー数 = コンピテンシー一覧.FindAll(Function(m) m.コンピテンシー項目Id IsNot Nothing).Count

            Dim 役職名 = ""
            If mapId2Position.ContainsKeyNullable(stageDb.役職Id) Then
                役職名 = mapId2Position(stageDb.役職Id).役職名称
            End If

            Dim ウエイト = New CareerPathStageWeightViewModel With {
                .個人目標_上期_ウェイト = stageDb.個人目標_上期_ウェイト,
                .個人目標_下期_ウェイト = stageDb.個人目標_下期_ウェイト,
                .コンピテンシー_ウェイト = stageDb.コンピテンシー_ウェイト,
                .コアバリュー_ウェイト = stageDb.コアバリュー_ウェイト
            }

            Dim ウエイト合計 As Integer = SumWeight(
                stageDb.個人目標_上期_ウェイト,
                stageDb.個人目標_下期_ウェイト,
                stageDb.コンピテンシー_ウェイト,
                stageDb.コアバリュー_ウェイト,
                careerPathDb.目標管理評価回数,
                careerPathDb.コンピテンシー評価フラグ,
                careerPathDb.コアバリュー評価フラグ,
                careerPathDb.目標達成を評価フラグ
            )

            stages.Add(New CareerPathTableStageViewModel With {
                .ステージコード = stageDb.ステージコード,
                .ステージタイトル = stageDb.ステージタイトル,
                .ステージ名 = stageDb.ステージ名,
                .役割_責任 = stageDb.役割_責任,
                .理念共感 = stageDb.理念共感,
                .求める成果 = stageDb.求める成果,
                .業務 = stageDb.業務,
                .想定年齢 = stageDb.想定年齢下限 + "～" + stageDb.想定年齢上限,
                .組織での格付 = 役職名,
                .標準期間 = stageDb.期間下限 + "～" + stageDb.期間上限,
                .年収レンジ = stageDb.年収レンジ下限 + "～" + stageDb.年収レンジ上限,
                .年収備考 = stageDb.年収備考,
                .プレマネ比 = String.Format("{0}:{1}", stageDb.プレマネ比_プレ, stageDb.プレマネ比_マネ),
                .ステージを卒業する状態 = stageDb.ステージを卒業する状態,
                .拡張1 = stageDb.拡張1,
                .拡張2 = stageDb.拡張2,
                .拡張3 = stageDb.拡張3,
                .拡張4 = stageDb.拡張4,
                .拡張5 = stageDb.拡張5,
                .コンピテンシー一覧 = コンピテンシー一覧,
                .設定コンピテンシー数 = 設定コンピテンシー数,
                .ウエイト = ウエイト,
                .ウエイト合計 = ウエイト合計
            })
        Next

        Return stages
    End Function
    Public Function SumWeight(WT1 As Integer, WT2 As Integer, WCP As Integer, WCV As Integer, TargetEvaluationCount As Integer, IsCompetency As Boolean, IsCoreValue As Boolean, IsGoal As Boolean)
        Dim sum = 0

        If IsGoal Then
            sum += WT2
            If TargetEvaluationCount = G.MAX_TARGET_EVALUATION_COUNT Then
                sum += WT1
            End If
        End If

        If IsCompetency Then
            sum += WCP
        End If

        If IsCoreValue Then
            sum += WCV
        End If

        Return sum
    End Function

    ' [list] キャリアパスステージコンピテンシー
    Private Async Function ListCareerPathStageCompetenciesAsync(
        careerPathId As Integer,
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer
    ) As Task(Of List(Of CareerPathStageCompetencyViewModel))
        Dim query = From c In db.コンピテンシー会社
                    Where c.事業所SEQ = corpSEQ
                    Where c.評価回数 = evaluationCount
                    Where c.年度 = year

        Dim competencies = Await (From a In db.キャリアパスステージコンピテンシー
                                  Group Join c In query
                                      On a.コンピテンシー項目Id Equals c.Id Into c = Group From cResult In c.DefaultIfEmpty()
                                  Where a.キャリアパスId = careerPathId
                                  Order By a.ステージコード, a.コンピテンシーNo
                                  Select New CareerPathStageCompetencyViewModel With {
                                     .キャリアパスId = careerPathId,
                                     .ステージコード = a.ステージコード,
                                     .コンピテンシーNo = a.コンピテンシーNo,
                                     .コンピテンシー項目Id = cResult.Id,
                                     .定義 = cResult.コンピテンシー定義,
                                     .項目名 = cResult.コンピテンシー項目名
                                 }).ToListAsync
        Return competencies
    End Function

    ' [create] キャリアパス
    Public Async Function CreateCareerPathAsync(
        corpSEQ As Integer,
        year As Integer,
        name As String
    ) As Task(Of キャリアパス)
        ' コードを求める
        ' corpとyearでキャリアパスを取得して、最大コード + 1 をコードとする
        ' 存在しない場合 1 をコードとする
        Dim code = 1
        Dim careerPaths = Await ListCareerPathsDbAsync(corpSEQ, year)
        If careerPaths.Count <> 0 Then
            code = careerPaths.Max(Function(m) m.コード) + 1
        End If

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim careerPath = db.キャリアパス.Add(New キャリアパス With {
                .事業所SEQ = corpSEQ,
                .年度 = year,
                .ステージ数 = 3,
                .コード = code,
                .キャリアパス名 = name,
                .ステージ名表示 = True,
                .役割_責任表示 = True,
                .理念共感表示 = True,
                .業務表示 = True,
                .求める成果表示 = True,
                .想定年齢表示 = True,
                .年収レンジ表示 = True,
                .期間表示 = True,
                .組織での格付表示 = True,
                .プレマネ比表示 = True,
                .ステージを卒業する状態表示 = True,
                .コンピテンシー表示 = True,
                .拡張1表示 = False,
                .拡張2表示 = False,
                .拡張3表示 = False,
                .拡張4表示 = False,
                .拡張5表示 = False,
                .個人_ステージ名表示 = True,
                .個人_役割_責任表示 = True,
                .個人_理念共感表示 = True,
                .個人_業務表示 = True,
                .個人_求める成果表示 = True,
                .個人_想定年齢表示 = True,
                .個人_年収レンジ表示 = True,
                .個人_期間表示 = True,
                .個人_組織での格付表示 = True,
                .個人_プレマネ比表示 = True,
                .個人_ステージを卒業する状態表示 = True,
                .個人_コンピテンシー表示 = True,
                .個人_拡張1表示 = False,
                .個人_拡張2表示 = False,
                .個人_拡張3表示 = False,
                .個人_拡張4表示 = False,
                .個人_拡張5表示 = False,
                .拡張タイトル1 = "",
                .拡張タイトル2 = "",
                .コンピテンシー評価フラグ = True,
                .コアバリュー評価フラグ = True,
                .目標達成を評価フラグ = True,
                .目標管理評価回数 = 2,
                .賞与支払い方法 = G.BONUS_TYPE_TABLE,
                .賞与支払い月数 = 3,
                .賞与上期支払 = True,
                .賞与下期支払 = True,
                .賞与月数1回目支払 = True,
                .賞与月数2回目支払 = True,
                .賞与1支給メモ = "",
                .賞与2支給メモ = "",
                .評価回数 = 1,
                .上期開始月_1回目 = 4,
                .下期開始月_1回目 = 7,
                .上期開始月_2回目 = 10,
                .下期開始月_2回目 = 1,
                .目標上期グレード数 = 5,
                .目標下期グレード数 = 5,
                .コンピテンシーグレード数 = 7,
                .コアバリューグレード数 = 7,
                .目標評価グレード数 = 7,
                .コンピテンシー評価グレード数 = 7,
                .コンピテンシートータル評価グレード数 = 7,
                .コアバリュー評価グレード数 = 7,
                .総合評価グレード数 = 7,
                .コアバリュー設定 = G.EVALUATION_TYPE_360,
                .評価回数設定 = 1,
                .更新日時 = ModelUpdateUtil.GetNowTime(),
                .更新者Id = ModelUpdateUtil.GetUserID()
            })

            Await db.SaveChangesAsync()

            ' キャリアパスステージの登録
            For stageCode = 1 To G.MAX_STAGE_COUNT
                Await CreateCareerPathStage(careerPath.Id, stageCode)
            Next

            ' コミット
            transaction.Complete()

            Return careerPath

        End Using
    End Function

    ' [create] キャリアパスステージ
    Private Async Function CreateCareerPathStage(
        careerPathId As Integer,
        stageCode As Integer
    ) As Task(Of キャリアパスステージ)
        Dim carrerPathStage = db.キャリアパスステージ.Add(New キャリアパスステージ With {
                .キャリアパスId = careerPathId,
                .ステージコード = stageCode,
                .ステージタイトル = "Stage" + stageCode.ToString,
                .ステージ名 = "Stage" + stageCode.ToString,
                .プレマネ比_プレ = 5,
                .プレマネ比_マネ = 5,
                .個人目標_上期_ウェイト = 25,
                .個人目標_下期_ウェイト = 25,
                .コンピテンシー_ウェイト = 25,
                .コアバリュー_ウェイト = 25
            })

        ' キャリアパスステージ コンピテンシー登録
        For competencyNo = 1 To G.MAX_COMPETENCY_COUNT
            Await CreateCareerPathStageCompetency(careerPathId, stageCode, competencyNo)
        Next

        Await db.SaveChangesAsync()

        Return carrerPathStage
    End Function

    Private Async Function CreateCareerPathStageToMaxCount(
        careerPathId As Integer,
        stageCode As Integer
    ) As Task(Of キャリアパスステージ)
        Dim carrerPathStage = db.キャリアパスステージ.Add(New キャリアパスステージ With {
                .キャリアパスId = careerPathId,
                .ステージコード = stageCode,
                .ステージタイトル = "Stage" + stageCode.ToString,
                .ステージ名 = "Stage" + stageCode.ToString,
                .プレマネ比_プレ = 5,
                .プレマネ比_マネ = 5,
                .個人目標_上期_ウェイト = 25,
                .個人目標_下期_ウェイト = 25,
                .コンピテンシー_ウェイト = 25,
                .コアバリュー_ウェイト = 25
            })

        ' キャリアパスステージ コンピテンシー登録
        For competencyNo = 1 To G.MAX_COMPETENCY_COUNT
            Await CreateCareerPathStageCompetency(careerPathId, stageCode, competencyNo)
        Next

        Await db.SaveChangesAsync()

        Return carrerPathStage
    End Function

    ' [create] キャリアパスステージコンピテンシー
    Private Async Function CreateCareerPathStageCompetency(
        careerPathId As Integer,
        stageCode As Integer,
        competencyNo As Integer
    ) As Task(Of キャリアパスステージコンピテンシー)
        Dim carrerPathStageCompetency = db.キャリアパスステージコンピテンシー.Add(New キャリアパスステージコンピテンシー With {
            .キャリアパスId = careerPathId,
            .ステージコード = stageCode,
            .コンピテンシーNo = competencyNo,
            .コンピテンシー項目Id = Nothing
        })

        Await db.SaveChangesAsync()

        Return carrerPathStageCompetency
    End Function

    ' [delete] キャリアパス
    Public Async Function DeleteCareerPathAsync(careerPathId As Integer) As Task

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' キャリアパスステージコンピテンシー
            Await DeleteCareerPathStageCompetency(careerPathId)

            ' キャリアパスステージ
            Await DeleteCareerPathStage(careerPathId)

            ' キャリアパス
            Try
                Dim careerPath = Await GetCareerPathDbAsync(careerPathId)
                db.キャリアパス.Remove(careerPath)
                Await db.SaveChangesAsync()
            Catch ex As Infrastructure.DbUpdateException
                If SQLUtil.IsForeignkeyViolaion(ex) Then
                    Throw New ErrorPageException("他で参照されているため削除できません。")
                End If
                logger.Error(ex.Message)
                Throw New ErrorPageException("削除に失敗しました。")
            End Try

            transaction.Complete()
        End Using
    End Function

    ' [delete] キャリアパスステージ
    Private Async Function DeleteCareerPathStage(careerPathId As Integer) As Task
        Dim stages = Await ListCareerPathStagesDbAsync(careerPathId)
        For Each stage In stages
            db.キャリアパスステージ.Remove(stage)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] キャリアパスステージコンピテンシー
    Private Async Function DeleteCareerPathStageCompetency(careerPathId As Integer) As Task
        Dim competencies = Await ListCareerPathStageCompetenciesDbAsync(careerPathId)
        For Each c In competencies
            db.キャリアパスステージコンピテンシー.Remove(c)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] キャリアパス

    ' [copy] キャリアパス
    Public Async Function CopyCareerPathAsync(careerPathIdCopyFrom As Integer, year As Integer, evaluationCount As Integer) As Task(Of キャリアパス)
        Dim c = Await GetCareerPathDbAsync(careerPathIdCopyFrom)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim careerPath = db.キャリアパス.Add(New キャリアパス With {
                .年度 = year,
                .評価回数 = evaluationCount,
                .事業所SEQ = c.事業所SEQ,
                .ステージ数 = c.ステージ数,
                .コード = c.コード,
                .キャリアパス名 = c.キャリアパス名,
                .ステージ名表示 = c.ステージ名表示,
                .役割_責任表示 = c.役割_責任表示,
                .理念共感表示 = c.理念共感表示,
                .業務表示 = c.業務表示,
                .求める成果表示 = c.求める成果表示,
                .想定年齢表示 = c.想定年齢表示,
                .年収レンジ表示 = c.年収レンジ表示,
                .期間表示 = c.期間表示,
                .組織での格付表示 = c.組織での格付表示,
                .プレマネ比表示 = c.プレマネ比表示,
                .ステージを卒業する状態表示 = c.ステージを卒業する状態表示,
                .コンピテンシー表示 = c.コンピテンシー表示,
                .拡張1表示 = c.拡張1表示,
                .拡張2表示 = c.拡張2表示,
                .拡張3表示 = c.拡張3表示,
                .拡張4表示 = c.拡張4表示,
                .拡張5表示 = c.拡張5表示,
                .個人_ステージ名表示 = c.個人_ステージ名表示,
                .個人_役割_責任表示 = c.個人_役割_責任表示,
                .個人_理念共感表示 = c.個人_理念共感表示,
                .個人_業務表示 = c.個人_業務表示,
                .個人_求める成果表示 = c.個人_求める成果表示,
                .個人_想定年齢表示 = c.個人_想定年齢表示,
                .個人_年収レンジ表示 = c.個人_年収レンジ表示,
                .個人_期間表示 = c.個人_期間表示,
                .個人_組織での格付表示 = c.個人_組織での格付表示,
                .個人_プレマネ比表示 = c.個人_プレマネ比表示,
                .個人_ステージを卒業する状態表示 = c.個人_ステージを卒業する状態表示,
                .個人_コンピテンシー表示 = c.個人_コンピテンシー表示,
                .個人_拡張1表示 = c.個人_拡張1表示,
                .個人_拡張2表示 = c.個人_拡張2表示,
                .個人_拡張3表示 = c.個人_拡張3表示,
                .個人_拡張4表示 = c.個人_拡張4表示,
                .個人_拡張5表示 = c.個人_拡張5表示,
                .拡張タイトル1 = c.拡張タイトル1,
                .拡張タイトル2 = c.拡張タイトル2,
                .拡張タイトル3 = c.拡張タイトル3,
                .拡張タイトル4 = c.拡張タイトル4,
                .拡張タイトル5 = c.拡張タイトル5,
                .コンピテンシー評価フラグ = c.コンピテンシー評価フラグ,
                .コアバリュー評価フラグ = c.コアバリュー評価フラグ,
                .目標達成を評価フラグ = c.目標達成を評価フラグ,
                .目標管理評価回数 = c.目標管理評価回数,
                .賞与支払い方法 = c.賞与支払い方法,
                .賞与支払い月数 = c.賞与支払い月数,
                .賞与上期支払 = c.賞与上期支払,
                .賞与下期支払 = c.賞与下期支払,
                .賞与月数1回目支払 = c.賞与月数1回目支払,
                .賞与月数2回目支払 = c.賞与月数2回目支払,
                .賞与1支給メモ = c.賞与1支給メモ,
                .賞与2支給メモ = c.賞与2支給メモ,
                .上期開始月_1回目 = c.上期開始月_1回目,
                .下期開始月_1回目 = c.下期開始月_1回目,
                .上期開始月_2回目 = c.上期開始月_2回目,
                .下期開始月_2回目 = c.下期開始月_2回目,
                .目標上期グレード数 = c.目標上期グレード数,
                .目標下期グレード数 = c.目標下期グレード数,
                .コンピテンシーグレード数 = c.コンピテンシーグレード数,
                .コアバリューグレード数 = c.コアバリューグレード数,
                .目標評価グレード数 = c.目標評価グレード数,
                .コンピテンシー評価グレード数 = c.コンピテンシー評価グレード数,
                .コンピテンシートータル評価グレード数 = c.コンピテンシートータル評価グレード数,
                .コアバリュー評価グレード数 = c.コアバリュー評価グレード数,
                .総合評価グレード数 = c.総合評価グレード数,
                .コアバリュー設定 = c.コアバリュー設定,
                .評価回数設定 = c.評価回数設定,
                .更新日時 = ModelUpdateUtil.GetNowTime(),
                .更新者Id = ModelUpdateUtil.GetUserID()
            })
            Await db.SaveChangesAsync()

            ' キャリアパスステージの登録
            Dim ss = Await ListCareerPathStagesDbAsync(careerPathIdCopyFrom)
            For Each s In ss
                Await CopyCareerPathStage(careerPathIdCopyFrom, careerPath.Id, s)
            Next

            ' キャリアパスステージ コンピテンシー登録
            Dim comps = Await ListCareerPathStageCompetenciesDbAsync(careerPathIdCopyFrom)
            For Each comp In comps
                Await CopyCareerPathStageCompetency(careerPath.Id, comp)
            Next

            ' コミット
            transaction.Complete()

            Return careerPath
        End Using
    End Function

    Public Async Function CopyCareerPathSettingAsync(careerPathIdCopyFrom As Integer) As Task(Of キャリアパス)
        Dim c = Await GetCareerPathDbAsync(careerPathIdCopyFrom)

        Dim maxCode = Await GetMaxCodeAsync(c.評価回数, c.事業所SEQ, c.年度)

        Dim careerPath = db.キャリアパス.Add(New キャリアパス With {
                .年度 = c.年度,
                .評価回数 = c.評価回数,
                .事業所SEQ = c.事業所SEQ,
                .ステージ数 = c.ステージ数,
                .コード = maxCode + 1,
                .キャリアパス名 = c.キャリアパス名 & "_コピー",
                .ステージ名表示 = c.ステージ名表示,
                .役割_責任表示 = c.役割_責任表示,
                .理念共感表示 = c.理念共感表示,
                .業務表示 = c.業務表示,
                .求める成果表示 = c.求める成果表示,
                .想定年齢表示 = c.想定年齢表示,
                .年収レンジ表示 = c.年収レンジ表示,
                .期間表示 = c.期間表示,
                .組織での格付表示 = c.組織での格付表示,
                .プレマネ比表示 = c.プレマネ比表示,
                .ステージを卒業する状態表示 = c.ステージを卒業する状態表示,
                .コンピテンシー表示 = c.コンピテンシー表示,
                .拡張1表示 = c.拡張1表示,
                .拡張2表示 = c.拡張2表示,
                .拡張3表示 = c.拡張3表示,
                .拡張4表示 = c.拡張4表示,
                .拡張5表示 = c.拡張5表示,
                .個人_ステージ名表示 = c.個人_ステージ名表示,
                .個人_役割_責任表示 = c.個人_役割_責任表示,
                .個人_理念共感表示 = c.個人_理念共感表示,
                .個人_業務表示 = c.個人_業務表示,
                .個人_求める成果表示 = c.個人_求める成果表示,
                .個人_想定年齢表示 = c.個人_想定年齢表示,
                .個人_年収レンジ表示 = c.個人_年収レンジ表示,
                .個人_期間表示 = c.個人_期間表示,
                .個人_組織での格付表示 = c.個人_組織での格付表示,
                .個人_プレマネ比表示 = c.個人_プレマネ比表示,
                .個人_ステージを卒業する状態表示 = c.個人_ステージを卒業する状態表示,
                .個人_コンピテンシー表示 = c.個人_コンピテンシー表示,
                .個人_拡張1表示 = c.個人_拡張1表示,
                .個人_拡張2表示 = c.個人_拡張2表示,
                .個人_拡張3表示 = c.個人_拡張3表示,
                .個人_拡張4表示 = c.個人_拡張4表示,
                .個人_拡張5表示 = c.個人_拡張5表示,
                .拡張タイトル1 = c.拡張タイトル1,
                .拡張タイトル2 = c.拡張タイトル2,
                .拡張タイトル3 = c.拡張タイトル3,
                .拡張タイトル4 = c.拡張タイトル4,
                .拡張タイトル5 = c.拡張タイトル5,
                .コンピテンシー評価フラグ = c.コンピテンシー評価フラグ,
                .コアバリュー評価フラグ = c.コアバリュー評価フラグ,
                .目標達成を評価フラグ = c.目標達成を評価フラグ,
                .目標管理評価回数 = c.目標管理評価回数,
                .賞与支払い方法 = c.賞与支払い方法,
                .賞与支払い月数 = c.賞与支払い月数,
                .賞与上期支払 = c.賞与上期支払,
                .賞与下期支払 = c.賞与下期支払,
                .賞与月数1回目支払 = c.賞与月数1回目支払,
                .賞与月数2回目支払 = c.賞与月数2回目支払,
                .賞与1支給メモ = c.賞与1支給メモ,
                .賞与2支給メモ = c.賞与2支給メモ,
                .上期開始月_1回目 = c.上期開始月_1回目,
                .下期開始月_1回目 = c.下期開始月_1回目,
                .上期開始月_2回目 = c.上期開始月_2回目,
                .下期開始月_2回目 = c.下期開始月_2回目,
                .目標上期グレード数 = c.目標上期グレード数,
                .目標下期グレード数 = c.目標下期グレード数,
                .コンピテンシーグレード数 = c.コンピテンシーグレード数,
                .コアバリューグレード数 = c.コアバリューグレード数,
                .目標評価グレード数 = c.目標評価グレード数,
                .コンピテンシー評価グレード数 = c.コンピテンシー評価グレード数,
                .コンピテンシートータル評価グレード数 = c.コンピテンシートータル評価グレード数,
                .コアバリュー評価グレード数 = c.コアバリュー評価グレード数,
                .総合評価グレード数 = c.総合評価グレード数,
                .コアバリュー設定 = c.コアバリュー設定,
                .評価回数設定 = c.評価回数設定,
                .更新日時 = ModelUpdateUtil.GetNowTime(),
                .更新者Id = ModelUpdateUtil.GetUserID()
            })
        Await db.SaveChangesAsync()

        ' キャリアパスステージの登録
        Dim ss = Await ListCareerPathStagesDbAsync(careerPathIdCopyFrom)
        For Each s In ss
            Await CopyCareerPathStage(careerPathIdCopyFrom, careerPath.Id, s)
        Next

        ' キャリアパスステージ コンピテンシー登録
        Dim comps = Await ListCareerPathStageCompetenciesDbAsync(careerPathIdCopyFrom)
        For Each comp In comps
            Await CopyCareerPathStageCompetency(careerPath.Id, comp)
        Next
        Return careerPath
    End Function

    ' [copy] キャリアパスステージ
    Private Async Function CopyCareerPathStage(
        careerPathIdCopyFrom As Integer,
        careerPathIdCopyTo As Integer,
        s As キャリアパスステージ
    ) As Task(Of キャリアパスステージ)
        Dim carrerPathStage = db.キャリアパスステージ.Add(New キャリアパスステージ With {
            .キャリアパスId = careerPathIdCopyTo,
            .ステージコード = s.ステージコード,
            .ステージタイトル = s.ステージタイトル,
            .ステージ名 = s.ステージ名,
            .プレマネ比_プレ = s.プレマネ比_プレ,
            .プレマネ比_マネ = s.プレマネ比_マネ,
            .年収レンジ上限 = s.年収レンジ上限,
            .年収レンジ下限 = s.年収レンジ下限,
            .ステージを卒業する状態 = s.ステージを卒業する状態,
            .年収備考 = s.年収備考,
            .役割_責任 = s.役割_責任,
            .役職Id = s.役職Id,
            .想定年齢上限 = s.想定年齢上限,
            .想定年齢下限 = s.想定年齢下限,
            .拡張1 = s.拡張1,
            .拡張2 = s.拡張2,
            .拡張3 = s.拡張3,
            .拡張4 = s.拡張4,
            .拡張5 = s.拡張5,
            .期間上限 = s.期間上限,
            .期間下限 = s.期間下限,
            .業務 = s.業務,
            .求める成果 = s.求める成果,
            .理念共感 = s.理念共感,
            .個人目標_上期_ウェイト = s.個人目標_上期_ウェイト,
            .個人目標_下期_ウェイト = s.個人目標_下期_ウェイト,
            .コンピテンシー_ウェイト = s.コンピテンシー_ウェイト,
            .コアバリュー_ウェイト = s.コアバリュー_ウェイト
        })
        Await db.SaveChangesAsync()

        Return carrerPathStage
    End Function

    ' [copy] キャリアパスステージコンピテンシー
    Private Async Function CopyCareerPathStageCompetency(
        careerPathIdCopyTo As Integer,
        c As キャリアパスステージコンピテンシー
    ) As Task(Of キャリアパスステージコンピテンシー)
        Dim carrerPathStageCompetency = db.キャリアパスステージコンピテンシー.Add(New キャリアパスステージコンピテンシー With {
            .キャリアパスId = careerPathIdCopyTo,
            .ステージコード = c.ステージコード,
            .コンピテンシーNo = c.コンピテンシーNo,
            .コンピテンシー項目Id = Nothing
        })
        Await db.SaveChangesAsync()

        Return carrerPathStageCompetency
    End Function

    Public Async Function CopyCareerStageCompetencyPathAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim corpCompetencySQL = New CorpCompetencySQL(db)
        Dim cFrom = Await GetCareerPathDbAsync(careerPathIdCopyFrom)
        Dim cTo = Await GetCareerPathDbAsync(careerPathIdCopyTo)
        Dim compsFrom = Await ListCareerPathStageCompetenciesDbAsync(careerPathIdCopyFrom)
        Dim compsTo = Await ListCareerPathStageCompetenciesDbAsync(careerPathIdCopyTo)
        Dim corpCompsFrom = Await corpCompetencySQL.QueryListCompetencies(cFrom.事業所SEQ, cFrom.年度, cFrom.評価回数).ToListAsync
        Dim corpCompsTo = Await corpCompetencySQL.QueryListCompetencies(cTo.事業所SEQ, cTo.年度, cTo.評価回数).ToListAsync

        Dim mapId2CorpCompFrom = New Dictionary(Of Integer, コンピテンシー会社)
        For Each c In corpCompsFrom
            mapId2CorpCompFrom(c.Id) = c
        Next

        Dim mapCode2CorpCompTo = New Dictionary(Of Integer, コンピテンシー会社)
        For Each c In corpCompsTo
            mapCode2CorpCompTo(c.コンピテンシーコード) = c
        Next

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' キャリアパスステージ コンピテンシー登録
            For Each compTo In compsTo
                Dim compFrom = compsFrom.Find(Function(m) m.ステージコード = compTo.ステージコード And m.コンピテンシーNo = compTo.コンピテンシーNo)
                If compFrom Is Nothing Then
                    Continue For
                End If

                If Not mapId2CorpCompFrom.ContainsKeyNullable(compFrom.コンピテンシー項目Id) Then
                    Continue For
                End If

                Dim corpCompFrom = mapId2CorpCompFrom(compFrom.コンピテンシー項目Id)

                If Not mapCode2CorpCompTo.ContainsKeyNullable(corpCompFrom.コンピテンシーコード) Then
                    Continue For
                End If

                Dim corpCompTo = mapCode2CorpCompTo(corpCompFrom.コンピテンシーコード)

                compTo.コンピテンシー項目Id = corpCompTo.Id
            Next

            ' コミット
            transaction.Complete()
        End Using
    End Function

    Class YearAndEvaluationCount
        Public Property Year As Integer
        Public Property EvaluationCount As Integer
    End Class

    ' [list] 年度回数 オプション
    Public Async Function ListYearCountOptionsAsync(corpSEQ As Integer, Optional careerPathCode As Integer? = Nothing) As Task(Of List(Of SelectListItem))
        Dim query = QueryListCareerPaths(corpSEQ)

        If careerPathCode IsNot Nothing Then
            query = query.Where(Function(m) m.コード = careerPathCode)
        End If

        Dim newQuery = From a In query
                       Select New YearAndEvaluationCount With {.Year = a.年度, .EvaluationCount = a.評価回数}
                       Distinct

        Dim cs = Await newQuery.ToListAsync
        cs = cs.
            OrderByDescending(Function(m) m.Year).
            ThenByDescending(Function(m) m.EvaluationCount).
            ToList

        ' 現在を先頭にする
        Dim findAll = cs.FindAll(Function(m) m.Year = 0)
        If findAll.Count <> 0 Then
            cs.InsertRange(0, findAll)
            cs.RemoveRange(cs.Count - findAll.Count, findAll.Count)
        End If

        Dim options = New List(Of SelectListItem)
        For Each c As YearAndEvaluationCount In cs
            options.Add(New SelectListItem With {
                .Text = GetYearCountText(c.Year, c.EvaluationCount),
                .Value = GetYearCount(c.Year, c.EvaluationCount)
            })
        Next

        Return options
    End Function

    Private Function GetYearCountText(year As Integer, count As Integer) As String
        Dim text = String.Format("{0}年度-{1}回目の評価", year, count)
        If year = 0 Then
            text = "テンプレートの設定"
        End If

        Return text
    End Function

    Public Function GetYearCount(year As Integer, count As Integer) As String
        Return String.Format("{0}-{1}", year, count)
    End Function

    ' [get] CareerPathDisplayOrders By careerPathId
    Public Async Function GetCareerPathDisplayOrdersDbAsync(careerPathId As Integer) As Task(Of CareerPathDisplayOrder)
        Dim careerPathDisplayOrder = Await db.CareerPathDisplayOrder.FindAsync(careerPathId)
        Return careerPathDisplayOrder
    End Function

    ' [create] CareerPathDisplayOrders
    Public Async Function CreateCareerPathDisplayOrderAsync(
        numberOrderList As CareerPathDisplayOrderViewModel,
        careerPathId As Integer
    ) As Task

        Dim careerPathDisplayOrder = db.CareerPathDisplayOrder.Add(New CareerPathDisplayOrder With {
               .キャリアパスId = careerPathId,
               .役割責任 = numberOrderList.役割責任,
               .理念共感 = numberOrderList.理念共感,
               .業務 = numberOrderList.業務,
               .求める成果 = numberOrderList.求める成果,
               .コンピテンシー = numberOrderList.コンピテンシー,
               .ステージを卒業する状態 = numberOrderList.ステージを卒業する状態,
               .組織での格付 = numberOrderList.組織での格付,
               .習得標準期間 = numberOrderList.習得標準期間,
               .想定年齢 = numberOrderList.想定年齢,
               .プレマネバランス = numberOrderList.プレマネバランス,
               .年収 = numberOrderList.年収,
               .拡張1 = numberOrderList.拡張1,
               .拡張2 = numberOrderList.拡張2,
               .拡張3 = numberOrderList.拡張3,
               .拡張4 = numberOrderList.拡張4,
               .拡張5 = numberOrderList.拡張5,
               .更新日時 = ModelUpdateUtil.GetNowTime(),
               .更新者Id = ModelUpdateUtil.GetUserID()
            })

        Await db.SaveChangesAsync()
    End Function

    ' [update] CareerPathDisplayOrders
    Public Async Function UpdateCareerPathDisplayOrderAsync(
        numberOrderList As CareerPathDisplayOrderViewModel,
        careerPathDisplayOrder As CareerPathDisplayOrder
    ) As Task

        careerPathDisplayOrder.役割責任 = numberOrderList.役割責任
        careerPathDisplayOrder.理念共感 = numberOrderList.理念共感
        careerPathDisplayOrder.業務 = numberOrderList.業務
        careerPathDisplayOrder.求める成果 = numberOrderList.求める成果
        careerPathDisplayOrder.コンピテンシー = numberOrderList.コンピテンシー
        careerPathDisplayOrder.ステージを卒業する状態 = numberOrderList.ステージを卒業する状態
        careerPathDisplayOrder.組織での格付 = numberOrderList.組織での格付
        careerPathDisplayOrder.習得標準期間 = numberOrderList.習得標準期間
        careerPathDisplayOrder.想定年齢 = numberOrderList.想定年齢
        careerPathDisplayOrder.プレマネバランス = numberOrderList.プレマネバランス
        careerPathDisplayOrder.年収 = numberOrderList.年収
        careerPathDisplayOrder.拡張1 = numberOrderList.拡張1
        careerPathDisplayOrder.拡張2 = numberOrderList.拡張2
        careerPathDisplayOrder.拡張3 = numberOrderList.拡張3
        careerPathDisplayOrder.拡張4 = numberOrderList.拡張4
        careerPathDisplayOrder.拡張5 = numberOrderList.拡張5
        careerPathDisplayOrder.更新日時 = ModelUpdateUtil.GetNowTime()
        careerPathDisplayOrder.更新者Id = ModelUpdateUtil.GetUserID()

        Await db.SaveChangesAsync()
    End Function
    Public Async Function GetCareerPathId(id As Integer) As Task(Of Integer)
        Dim result = Await db.年度評価個人設定 _
                         .Where(Function(a) a.Id = id) _
                         .Select(Function(a) a.キャリアパスId) _
                         .SingleOrDefaultAsync()
        Return result
    End Function
    Public Async Function Get360CareerPathId(id As Integer) As Task(Of Integer)
        Dim result = Await db.年度評価個人設定 _
                         .Where(Function(a) a.Id = id) _
                         .Select(Function(a) a.キャリアパスId) _
                         .SingleOrDefaultAsync()
        Return result
    End Function

    Public Async Function DeleteCareerPathDeadline(careerPathId As Integer) As Task
        Dim listCareerPathDeadline = Await db.CareerPathDeadline.Where(Function(x) x.CareerPathId = careerPathId).ToListAsync()

        If listCareerPathDeadline.Count() > 0 Then
            db.CareerPathDeadline.RemoveRange(listCareerPathDeadline)

            Await db.SaveChangesAsync()
        End If
    End Function

    Public Async Function InsertCareerPathDeadline(careerPathId As Integer, viewModel As CareerPathDeadlinePageViewModel) As Task(Of Integer)
        Dim listEntity = New List(Of CareerPathDeadline)

        For Each item In viewModel.Details
            Dim CmpCoreEvaluationDeadline = item.CmpCoreEvaluationDeadline
            If CmpCoreEvaluationDeadline Is Nothing AndAlso item.Half = 2 Then
                CmpCoreEvaluationDeadline = viewModel.Details.Where(Function(x) x.Half = 1 AndAlso x.EvaluatingGoals = item.EvaluatingGoals).FirstOrDefault.CmpCoreEvaluationDeadline
            End If

            Dim entity = New CareerPathDeadline With {
                 .CareerPathId = careerPathId,
                 .EvaluatingGoals = item.EvaluatingGoals,
                 .Half = item.Half,
                 .TargetDeadline = item.TargetDeadline,
                 .TargetEvaluationDeadline = item.TargetEvaluationDeadline,
                 .CmpCoreEvaluationDeadline = CmpCoreEvaluationDeadline,
                 .StartMonth = item.StartMonth,
                 .EndMonth = item.EndMonth,
                 .NoticeTime = viewModel.NoticeTime,
                 .Remind1Day = viewModel.Remind1Day,
                 .Remind1Week = viewModel.Remind1Week,
                 .Remind3Day = viewModel.Remind3Day,
                 .RemindToday = viewModel.RemindToday,
                 .更新日時 = ModelUpdateUtil.GetNowTime(),
                 .更新者Id = ModelUpdateUtil.GetUserID()
            }

            listEntity.Add(entity)
        Next

        db.CareerPathDeadline.AddRange(listEntity)
        Await db.SaveChangesAsync()

        Return careerPathId
    End Function

    Public Async Function GetCareerPathByAssessmentIdAsync(assessmentEmployeeId As Integer) As Task(Of キャリアパス)
        Return Await (From a In db.キャリアパス
                      Join b In db.年度評価個人設定 On a.Id Equals b.キャリアパスId
                      Where b.Id = assessmentEmployeeId
                      Select a
                    ).FirstOrDefaultAsync()
    End Function

    Public Async Function UpdateCareerPath(careerPathId As Integer, viewModel As CareerPathDeadlinePageViewModel, 評価回数設定 As Integer) As Task
        Dim careerPath = Await db.キャリアパス.FindAsync(careerPathId)

        For Each detail In viewModel.Details
            If detail.EvaluatingGoals = 1 Then
                If detail.Half = 1 Then
                    careerPath.上期開始月_1回目 = detail.StartMonth
                End If

                If detail.Half = careerPath.目標管理評価回数 Then
                    careerPath.下期開始月_1回目 = detail.EndMonth
                End If
            Else
                If detail.Half = 1 Then
                    careerPath.上期開始月_2回目 = detail.StartMonth
                End If

                If detail.Half = careerPath.目標管理評価回数 Then
                    careerPath.下期開始月_2回目 = detail.EndMonth
                End If
            End If
        Next

        careerPath.評価回数設定 = 評価回数設定
        careerPath.更新日時 = ModelUpdateUtil.GetNowTime()
        careerPath.更新者Id = ModelUpdateUtil.GetUserID()
        Await db.SaveChangesAsync()
    End Function
End Class