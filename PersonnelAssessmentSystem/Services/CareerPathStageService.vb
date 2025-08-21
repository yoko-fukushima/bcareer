Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.CareerPathStageSQL
Imports PersonnelAssessmentSystem.Exception

Public Class CareerPathStageService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathStageService")
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly corpCompetencyService As CorpCompetencyService
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly careerPathStageSQL As CareerPathStageSQL
    Private ReadOnly positionService As CorpPositionService
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly staticAllowanceSQL As PaymentStaticAllowanceSQL
    Private ReadOnly dynamicAllowanceSQL As PaymentDynamicAllowanceSQL

    Sub New(db)
        careerPathService = New CareerPathService(db)
        corpCompetencyService = New CorpCompetencyService(db)
        careerPathSQL = New CareerPathSQL(db)
        careerPathStageSQL = New CareerPathStageSQL(db)
        positionService = New CorpPositionService(db)
        bonusSQL = New PaymentBonusSQL(db)
        staticAllowanceSQL = New PaymentStaticAllowanceSQL(db)
        dynamicAllowanceSQL = New PaymentDynamicAllowanceSQL(db)
    End Sub

    ' 権限チェック コンピテンシーの所有者確認
    Private Async Function CanIncludeCompetencies(
        corpSEQ As Integer,
        year As Integer,
        evaluationCount As Integer,
        competencyIds As List(Of Integer)
    ) As Task(Of Boolean)
        Dim competencyDb = Await corpCompetencyService.ListCompetenciesAsync(corpSEQ, year, evaluationCount)
        Dim competencyIdDbs = competencyDb.コンピテンシー一覧.Select(Function(m) m.Id)

        For Each id In competencyIds
            If Not competencyIdDbs.Contains(id) Then
                Throw New ResourceNotFoundException("コンピテンシーが存在しません。")
            End If
        Next

        Return True
    End Function

    ' [get] キャリアパス ステージ
    Public Async Function GetStageAsync(careerPathId As Integer, stageCode As Integer, corpId As Integer) As Task(Of CareerPathStagePageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)

        ' Get listSettingNoticePromo - First - Right
        Dim bonusListSetting = Await careerPathStageSQL.ListBonusSettingAsync(careerPathId, corpId, NoticeType.PromoNotice)

        Dim staticAllowanceSetting = Await careerPathStageSQL.ListStaticAllowanceSettingAsync(careerPathId, corpId)

        Dim dynamicAllowanceSetting = Await careerPathStageSQL.ListDynamicAllowanceSettingAsync(careerPathId, corpId)

        Dim defaultListSetting = Await careerPathStageSQL.ListDefaultSettingAsync(careerPathId, corpId, NoticeType.PromoNotice)

        Dim listSettingNoticePromo = New List(Of SettingPaymentNoticeViewModel)
        If defaultListSetting IsNot Nothing Then listSettingNoticePromo.AddRange(defaultListSetting)
        If bonusListSetting IsNot Nothing Then listSettingNoticePromo.AddRange(bonusListSetting)
        If staticAllowanceSetting IsNot Nothing Then listSettingNoticePromo.AddRange(staticAllowanceSetting)
        If dynamicAllowanceSetting IsNot Nothing Then listSettingNoticePromo.AddRange(dynamicAllowanceSetting)

        ' Get listNoticePromo - First - Left
        Dim sequenceIdBonusList As List(Of Integer) = bonusListSetting.Select(Function(b) b.SequenceId).ToList()
        Dim bonusList = Await careerPathStageSQL.ListBonusAsync(careerPathId, sequenceIdBonusList, corpId, NoticeType.PromoNotice)

        Dim sequenceIdStatic As List(Of Integer) = staticAllowanceSetting.Select(Function(b) b.SequenceId).ToList()
        Dim staticAllowance = Await careerPathStageSQL.ListStaticAllowancAsync(careerPathId, sequenceIdStatic, corpId)

        Dim sequenceIdDynamic As List(Of Integer) = dynamicAllowanceSetting.Select(Function(b) b.SequenceId).ToList()
        Dim dynamicAllowance = Await careerPathStageSQL.ListDynamicAllowancAsync(careerPathId, sequenceIdDynamic, corpId)

        Dim sequenceIdDefault As List(Of Integer) = defaultListSetting.Select(Function(b) b.SequenceId).ToList()
        Dim defaultList = Await careerPathStageSQL.ListDefaultSelectAsync(careerPathId, sequenceIdDefault, corpId)

        Dim listNoticePromo = New List(Of SettingPaymentNoticeViewModel)
        If defaultList IsNot Nothing Then listNoticePromo.AddRange(defaultList)
        If bonusList IsNot Nothing Then listNoticePromo.AddRange(bonusList)
        If staticAllowance IsNot Nothing Then listNoticePromo.AddRange(staticAllowance)
        If dynamicAllowance IsNot Nothing Then listNoticePromo.AddRange(dynamicAllowance)

        ' Get listSettingNoticeBonus - Second - Right
        Dim bonusListSettingSecond = Await careerPathStageSQL.ListBonusSettingAsync(careerPathId, corpId, NoticeType.BonusNotice)

        Dim defaultListSettingSecond = Await careerPathStageSQL.ListDefaultSettingAsync(careerPathId, corpId, NoticeType.BonusNotice)

        Dim listSettingNoticeBonus = New List(Of SettingPaymentNoticeViewModel)
        If defaultListSettingSecond IsNot Nothing Then listSettingNoticeBonus.AddRange(defaultListSettingSecond)
        If bonusListSettingSecond IsNot Nothing Then listSettingNoticeBonus.AddRange(bonusListSettingSecond)

        ' Get listNoticeBonus - Second - Left
        Dim sequenceIdBonusSecond As List(Of Integer) = bonusListSettingSecond.Select(Function(b) b.SequenceId).ToList()
        Dim bonusListSecond = Await careerPathStageSQL.ListBonusAsync(careerPathId, sequenceIdBonusSecond, corpId, NoticeType.BonusNotice)

        Dim sequenceIdDefaultSecond As List(Of Integer) = defaultListSettingSecond.Select(Function(b) b.SequenceId).ToList()
        Dim defaultListSecond = Await careerPathStageSQL.ListDefaultSelectSecondAsync(careerPathId, sequenceIdDefaultSecond, corpId)

        Dim listNoticeBonus = New List(Of SettingPaymentNoticeViewModel)
        If defaultListSecond IsNot Nothing Then listNoticeBonus.AddRange(defaultListSecond)
        If bonusListSecond IsNot Nothing Then listNoticeBonus.AddRange(bonusListSecond)

        Dim ステージ = careerPath.ステージ一覧.Find(Function(m) m.ステージコード = stageCode)
        If ステージ Is Nothing Then
            Throw New ResourceNotFoundException("ステージが存在しません")
        End If

        Dim コンピテンシー一覧 = Await corpCompetencyService.ListCompetencyOptionsAsync(careerPath.事業所SEQ, careerPath.年度, careerPath.評価回数)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim v = New CareerPathStagePageViewModel With {
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId),
            .表示設定 = careerPath.表示設定,
            .ステージ = ステージ,
            .ステージ数 = careerPath.ステージ一覧.Count,
            .拡張タイトル1 = careerPath.表示設定.拡張タイトル1,
            .拡張タイトル2 = careerPath.表示設定.拡張タイトル2,
            .拡張タイトル3 = careerPath.表示設定.拡張タイトル3,
            .拡張タイトル4 = careerPath.表示設定.拡張タイトル4,
            .拡張タイトル5 = careerPath.表示設定.拡張タイトル5,
            .プレマネ比一覧 = GetPlayerAndManagerRateOptions(),
            .役職一覧 = Await positionService.ListPositionOptionsAsync(careerPath.事業所SEQ),
            .年度 = careerPath.年度,
            .コンピテンシー一覧 = コンピテンシー一覧,
            .評価対象 = careerPath.評価設定.評価対象,
            .ListSettingNoticePromo = listSettingNoticePromo,
            .ListNoticePromo = listNoticePromo,
            .EvalCountSetting = careerPath.評価期間設定.評価回数設定,
            .ListSettingNoticeBonus = listSettingNoticeBonus,
            .ListNoticeBonus = listNoticeBonus
        }

        Return v
    End Function

    ' [update] キャリアパス ステージ
    Public Async Function UpdateStageAsync(careerPathId As Integer, viewModel As CareerPathStageViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await careerPathStageSQL.UpdateStageAsync(careerPathId, viewModel)
    End Function

    Public Async Function CreateOrUpdateSettingNoticeAsync(careerPathId As Integer, rightListFirst As List(Of String), rightListSecond As List(Of String), CorpId As Integer) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await careerPathStageSQL.CreateOrUpdateSettingNoticeDbAsync(careerPathId, rightListFirst, rightListSecond, CorpId)
    End Function

    ' [get] キャリアパス 表示設定
    Public Async Function GetStageDisplayAsync(careerPathId As Integer) As Task(Of CareerPathDisplayPageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim v = New CareerPathDisplayPageViewModel With {
            .CareerPathId = careerPathId,
            .表示設定 = careerPath.表示設定,
            .キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId),
            .キャリアパス一覧 = キャリアパス一覧
        }

        Return v
    End Function

    ' [update] キャリアパス 表示設定
    Public Async Function UpdateStageDisplayAsync(careerPathId As Integer, viewModel As CareerPathDisplayViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Await careerPathStageSQL.UpdateDisplayAsync(careerPathId, viewModel)
    End Function

    ' [get] キャリアパス ステージ数
    Public Async Function GetStageCountAsync(careerPathId As Integer) As Task(Of CareerPathStageCountPageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim viewModel = New CareerPathStageCountPageViewModel With {
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧,
            .ステージ数 = careerPath.ステージ数,
            .キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId),
            .ステージ数一覧 = GetStageCountOptions()
        }

        Return viewModel
    End Function

    ' [update] キャリアパス ステージ数
    Public Async Function UpdateStageCountAsync(viewModel As CareerPathStageCountPageViewModel) As Task
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)

        Await careerPathStageSQL.UpdateStageCountAsync(viewModel.CareerPathId, viewModel)
    End Function


    ' [get] キャリアパス ステージ数
    Private Function GetStageCountOptions() As List(Of SelectListItem)
        Dim stages = New List(Of SelectListItem)

        For i = 1 To 15
            stages.Add(New SelectListItem With {
                .Text = i,
                .Value = i
            })
        Next

        Return stages
    End Function

    ' [get] キャリアパス プレマネ比
    Private Function GetPlayerAndManagerRateOptions() As List(Of SelectListItem)
        Dim stages = New List(Of SelectListItem)

        For i = 0 To 15
            stages.Add(New SelectListItem With {
                .Text = String.Format("プレイヤー({0}) : マネージャー({1})", i, 15 - i),
                .Value = i
            })
        Next

        Return stages
    End Function
End Class