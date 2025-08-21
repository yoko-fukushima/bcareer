Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class CorpService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpService")
    Private ReadOnly corpSQL As CorpSQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly coreValueSQL As CoreValueGoalSQL
    Private ReadOnly corpCompetencySQL As CorpCompetencySQL
    Private ReadOnly planService As ChargingPlanService

    Sub New(db)
        corpSQL = New CorpSQL(db)
        userSQL = New UserSQL(db)
        coreValueSQL = New CoreValueGoalSQL(db)
        corpCompetencySQL = New CorpCompetencySQL(db)
        planService = New ChargingPlanService()
    End Sub

    ' [get] 会社 DB
    Public Async Function GetCorpAsync(corpSEQ As Integer) As Task(Of 会社)
        Dim corp = Await corpSQL.GetCorpDbAsync(corpSEQ)
        Return corp
    End Function

    ' [create] 会社
    Public Async Function CreateCorpAsync(userSEQ As Integer, planCode As Integer) As Task(Of 会社)
        Dim corp = Await CreateCorpInternalAsync(userSEQ, planCode)

        ' コアバリューを作成する
        Await coreValueSQL.CreateCoreValueAsync(corp.事業所SEQ, G.DEFAULT_CAREERPATH_YEAR, G.DEFAULT_CAREERPATH_EVALUATION_COUNT)

        ' コンピテンシーをマスターからコピーする
        Await corpCompetencySQL.CopyFromMasterCompetencyAsync(corp.事業所SEQ)
        Return corp
    End Function

    Private Async Function CreateCorpInternalAsync(userSEQ As Integer, planCode As Integer, Optional maxTryCount As Integer = 10) As Task(Of 会社)
        ' 会社の3桁の番号を登録する
        ' 会社の3桁の番号が重複した場合、再登録を試みる
        ' 10回ループしたら強制的に終了する
        Dim count As Integer = 0
        Dim isContinue = True
        Dim dbModel As 会社 = Nothing
        Do While isContinue And count < maxTryCount
            Dim code = CalcUtil.RandomStringOnlyAlphabet(3)
            Try
                count += 1
                dbModel = Await corpSQL.CreateCorpAsync(code, userSEQ, planCode)
                isContinue = False
            Catch ex As Infrastructure.DbUpdateException
                logger.Warn(ex)
            End Try
        Loop

        ' アップデートに10回失敗した場合、エラーを返す
        If count >= 10 Then
            logger.Warn("更新に失敗しました。")
            Throw New ErrorPageException("更新に失敗しました。")
        End If

        Return dbModel
    End Function

    ' [get] 会社 by UserSEQ
    Public Async Function GetCorpByAdminIdAsync(userSEQ) As Task(Of RegistCompanyViewModel)

        Dim corp = Await corpSQL.GetCorpByAdminSEQDbAsync(userSEQ)

        Dim zip1 = Nothing
        Dim zip2 = Nothing
        If (Not corp.郵便番号 Is Nothing) AndAlso Regex.IsMatch(corp.郵便番号, "^[0-9]{3}-[0-9]{4}$") Then
            zip1 = corp.郵便番号.Substring(0, 3)
            zip2 = corp.郵便番号.Substring(4, 4)
        End If

        ' ビューモデルを作成する
        Dim viewModel = New RegistCompanyViewModel With {
            .FAX番号 = corp.FAX番号,
            .会社名称 = corp.事業所名称,
            .会社名称カナ = corp.事業所名称フリガナ,
            .郵便番号 = zip1,
            .郵便番号2 = zip2,
            .都道府県 = corp.都道府県,
            .電話番号 = corp.電話番号,
            .住所 = corp.住所,
            .住所フリガナ = corp.住所フリガナ,
            .代表者職名 = corp.代表者職名,
            .代表者氏名 = corp.代表者氏名,
            .代表者氏名フリガナ = corp.代表者氏名フリガナ,
            .代表者メールアドレス = corp.代表者メールアドレス,
            .個人ランク表示フラグ = corp.個人ランク表示フラグ,
            .契約プラン = ChargingPlanService.GetChargingPlanName(corp.契約プラン)
        }

        Return viewModel
    End Function

    ' [update] 会社 by UserSEQ
    Public Async Function UpdateCorpByUserIdAsync(userSEQ As Integer, model As RegistCompanyViewModel) As Task(Of 会社)
        Dim prefictureKana = GetPrefictureKana(model.都道府県)
        Dim corp = Await corpSQL.UpdateCorpByUserIdAsync(userSEQ, model, prefictureKana)

        Return corp
    End Function

    ' [list] 会社一覧
    Public Async Function ListCompaniesAsync() As Task(Of CompaniesViewModel)
        Dim viewModel = Await corpSQL.ListCompaniesAsync()
        Return viewModel
    End Function

    ' [get] 会社
    Public Async Function GetCompanyAsync(corpSEQ As Integer) As Task(Of CompanyViewModel)
        Dim viewModel = Await corpSQL.GetCompanyAsync(corpSEQ)
        viewModel.契約プラン一覧 = planService.GetChargingPlanSelectList()

        Return viewModel
    End Function

    ' [update] 会社 ノート
    Public Async Function UpdateCompanyNoteAsync(corpSEQ As Integer, note1 As String, note2 As String) As Task(Of 会社)
        Dim corp = Await corpSQL.UpdateCorpNoteAsync(corpSEQ, note1, note2)

        Return corp
    End Function

    ' [update] 会社 プラン 個人ランク表示フラグ
    Public Async Function UpdateCompanyPlanAndRankDispAsync(request As HttpRequestBase, viewModel As CompanyViewModel) As Task(Of 会社)
        Dim corp = Await corpSQL.GetCorpDbAsync(viewModel.corpSEQ)
        Dim admin = Await userSQL.GetUserDbAsync(corp.管理者SEQ)

        ' プランが更新されていた場合
        If corp.契約プラン <> viewModel.契約プラン Then
            Dim 契約プラン一覧 = planService.GetChargingPlanSelectList()
            Dim planName = 契約プラン一覧.Find(Function(m) m.Value = viewModel.契約プラン).Text

            Await MailUtil.SendChangePlanResultEmailAsync(request, planName, FormatUtil.UserName(admin), admin.Email)
        End If

        corp = Await corpSQL.UpdateCorpPlanAndRankDispAsync(viewModel.corpSEQ, viewModel.契約プラン, viewModel.個人ランク表示フラグ)

        Return corp
    End Function

    ' [get] 会社 プラン
    Public Async Function GeCompanyPlanAcync(corpSEQ As Integer) As Task(Of PlanViewModel)
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim corp = Await corpSQL.GetCorpDbAsync(corpSEQ)
        Dim viewModel = New PlanViewModel With {
            .契約プラン = corp.契約プラン,
            .契約プラン一覧 = planService.GetChargingPlanSelectList()
        }
        Return viewModel
    End Function

    Private Sub UpdateRankDispHide(viewModel As CompanyViewModel)

    End Sub

    Public Function GetPrefictureKana(preficture) As String
        Dim prefictureMap As Hashtable = New Hashtable From {
            {"北海道", "ホッカイドウ"},
            {"青森県", "アオモリ"},
            {"岩手県", "イワテ"},
            {"宮城県", "ミヤギ"},
            {"秋田県", "アキタ"},
            {"山形県", "ヤマガタ"},
            {"福島県", "フクシマ"},
            {"茨城県", "イバラキ"},
            {"栃木県", "トチギ"},
            {"群馬県", "グンマ"},
            {"埼玉県", "サイタマ"},
            {"千葉県", "チバ"},
            {"東京都", "トウキョウ"},
            {"神奈川県", "カナガワ"},
            {"新潟県", "ニイガタ"},
            {"山梨県", "ヤマナシ"},
            {"長野県", "ナガノ"},
            {"富山県", "トヤマ"},
            {"石川県", "イシカワ"},
            {"福井県", "フクイ"},
            {"岐阜県", "ギフ"},
            {"静岡県", "シズオカ"},
            {"愛知県", "アイチ"},
            {"三重県", "ミエ"},
            {"滋賀県", "シガ"},
            {"京都府", "キョウト"},
            {"大阪府", "オオサカ"},
            {"兵庫県", "ヒョウゴ"},
            {"奈良県", "ナラ"},
            {"和歌山県", "ワカヤマ"},
            {"鳥取県", "トットリ"},
            {"島根県", "シマネ"},
            {"岡山県", "オカヤマ"},
            {"広島県", "ヒロシマ"},
            {"山口県", "ヤマグチ"},
            {"徳島県", "トクシマ"},
            {"香川県", "カガワ"},
            {"愛媛県", "エヒメ"},
            {"高知県", "コウチ"},
            {"福岡県", "フクオカ"},
            {"佐賀県", "サガ"},
            {"長崎県", "ナガサキ"},
            {"熊本県", "クマモト"},
            {"大分県", "オオイタ"},
            {"宮崎県", "ミヤザキ"},
            {"鹿児島県", "カゴシマ"},
            {"沖縄県", "オキナワ"}
        }

        Dim str As String = CType(prefictureMap(preficture), String)
        If str = Nothing Then
            Return ""
        End If
        Return str
    End Function

End Class