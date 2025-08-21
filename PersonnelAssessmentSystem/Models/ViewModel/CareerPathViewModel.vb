Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class CareerPathCreatePageViewModel
    Public Property キャリアパス名 As String
    Public Property 年度 As Integer
    Public Property 年度一覧 As List(Of SelectListItem)
End Class

Public Class CareerPathSettingPageViewModel
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property 年度一覧 As List(Of SelectListItem)
End Class

Public Class CareerPathViewModel
    Public Property キャリアパス名 As String
    Public Property キャリアパスId As Integer
    Public Property キャリアパスコード As Integer
    Public Property 年度 As Integer
    Public Property 評価回数 As Integer
    Public Property 事業所SEQ As Integer
    Public Property 表示設定 As CareerPathDisplayViewModel
    Public Property 評価設定 As CareerPathEvaluationViewModel
    Public Property 会計設定 As CareerPathPaymentViewModel
    Public Property 評価期間設定 As CareerPathPeriodViewModel
    Public Property グレード設定 As CareerPathGradeViewModel
    Public Property ステージ一覧 As List(Of CareerPathStageViewModel)
End Class

Public Class CareerPathDisplayViewModel
    Public Property ステージ名表示 As Boolean
    Public Property 役割_責任表示 As Boolean
    Public Property 理念共感表示 As Boolean
    Public Property 求める成果表示 As Boolean
    Public Property 業務表示 As Boolean
    Public Property 想定年齢表示 As Boolean
    Public Property 組織での格付表示 As Boolean
    Public Property 期間表示 As Boolean
    Public Property 年収レンジ表示 As Boolean
    Public Property プレマネ比表示 As Boolean
    Public Property ステージを卒業する状態表示 As Boolean
    Public Property コンピテンシー表示 As Boolean
    Public Property 拡張1表示 As Boolean
    Public Property 拡張2表示 As Boolean
    Public Property 拡張3表示 As Boolean
    Public Property 拡張4表示 As Boolean
    Public Property 拡張5表示 As Boolean

    <DisplayName("ステージ名")>
    Public Property 個人_ステージ名表示 As Boolean
    <DisplayName("役割・責任")>
    Public Property 個人_役割_責任表示 As Boolean
    <DisplayName("理念共感")>
    Public Property 個人_理念共感表示 As Boolean
    <DisplayName("求める成果")>
    Public Property 個人_求める成果表示 As Boolean
    <DisplayName("具体的なスキル例")>
    Public Property 個人_業務表示 As Boolean
    <DisplayName("想定年齢")>
    Public Property 個人_想定年齢表示 As Boolean
    <DisplayName("組織での格付")>
    Public Property 個人_組織での格付表示 As Boolean
    <DisplayName("期間")>
    Public Property 個人_期間表示 As Boolean
    <DisplayName("年収レンジ")>
    Public Property 個人_年収レンジ表示 As Boolean
    <DisplayName("プレマネ比")>
    Public Property 個人_プレマネ比表示 As Boolean
    <DisplayName("ステージを卒業する状態")>
    Public Property 個人_ステージを卒業する状態表示 As Boolean
    <DisplayName("コンピテンシー表示")>
    Public Property 個人_コンピテンシー表示 As Boolean
    <DisplayName("拡張1表示")>
    Public Property 個人_拡張1表示 As Boolean
    <DisplayName("拡張2表示")>
    Public Property 個人_拡張2表示 As Boolean
    <DisplayName("拡張3表示")>
    Public Property 個人_拡張3表示 As Boolean
    <DisplayName("拡張4表示")>
    Public Property 個人_拡張4表示 As Boolean
    <DisplayName("拡張5表示")>
    Public Property 個人_拡張5表示 As Boolean

    Public Property キャリアパス名 As String
    Public Property 拡張タイトル1 As String
    Public Property 拡張タイトル2 As String
    Public Property 拡張タイトル3 As String
    Public Property 拡張タイトル4 As String
    Public Property 拡張タイトル5 As String
End Class

' 評価設定
Public Class CareerPathEvaluationViewModel
    Public Property 評価対象 As CareerPathEvaluationTargetViewModel
    Public Property コアバリュー As CareerPathEvaluationCoreValueViewModel
End Class

' - 評価対象
Public Class CareerPathEvaluationTargetViewModel
    ' 評価対象
    <DisplayName("コンピテンシーを評価する")>
    Public Property コンピテンシー評価フラグ As Boolean
    <DisplayName("コアバリューを評価する")>
    Public Property コアバリュー評価フラグ As Boolean
    <DisplayName("目標の評価回数")>
    Public Property 目標管理評価回数 As Integer

    <DisplayName("目標を評価する")>
    Public Property 目標達成を評価フラグ As Boolean
End Class

' - コアバリュー
Public Class CareerPathEvaluationCoreValueViewModel
    ' コアバリュー設定
    Public Property コアバリュー設定 As Integer
End Class

' 賞与設定
Public Class CareerPathPaymentViewModel
    Public Property 賞与支払い方法 As Integer
    <DisplayName("月数")>
    Public Property 賞与支払い月数 As Decimal
    <DisplayName("上期支払")>
    Public Property 賞与上期支払 As Boolean
    <DisplayName("下期支払")>
    Public Property 賞与下期支払 As Boolean
    <DisplayName("1回目支払")>
    Public Property 賞与月数1回目支払 As Boolean
    <DisplayName("2回目支払")>
    Public Property 賞与月数2回目支払 As Boolean
    <DisplayName("1回目支払(PDF記載)")>
    <StringLength(30)>
    Public Property 賞与1支給メモ As String
    <DisplayName("2回目支払(PDF記載)")>
    <StringLength(30)>
    Public Property 賞与2支給メモ As String
    Public Property 賞与Id As Integer
    Public Property 評価別で月数を設定 As Boolean
    Public Property SS As Decimal
    Public Property S As Decimal
    Public Property A As Decimal
    Public Property B As Decimal
    Public Property C As Decimal
    Public Property 連動手当を含める As Boolean
End Class

' 評価期間
Public Class CareerPathPeriodViewModel
    <DisplayName("総合評価回数")>
    Public Property 評価回数設定 As Integer
    <DisplayName("1回目評価開始月")>
    Public Property 上期開始月_1回目 As Integer
    <DisplayName("1回目評価終了月")>
    Public Property 下期開始月_1回目 As Integer
    <DisplayName("2回目評価開始月")>
    Public Property 上期開始月_2回目 As Integer
    <DisplayName("2回目評価終了月")>
    Public Property 下期開始月_2回目 As Integer
    <DisplayName("1週間前")>
    Public Property 週間前 As Boolean
    <DisplayName("3日前")>
    Public Property Three日前 As Boolean
    <DisplayName("1日前")>
    Public Property One日前 As Boolean
    <DisplayName("当日")>
    Public Property 当日 As Boolean
    Public Property 通知時刻 As String
End Class

' グレード
Public Class CareerPathGradeViewModel
    <DisplayName("目標上期")>
    Public Property 目標上期グレード数 As Integer
    <DisplayName("目標下期")>
    Public Property 目標下期グレード数 As Integer
    <DisplayName("コンピテンシー")>
    Public Property コンピテンシーグレード数 As Integer
    <DisplayName("コアバリュー")>
    Public Property コアバリューグレード数 As Integer
    <DisplayName("目標")>
    Public Property 目標評価グレード数 As Integer
    <DisplayName("コンピテンシー項目")>
    Public Property コンピテンシー評価グレード数 As Integer
    <DisplayName("コンピテンシー最終")>
    Public Property コンピテンシートータル評価グレード数 As Integer
    <DisplayName("コアバリュー")>
    Public Property コアバリュー評価グレード数 As Integer
    <DisplayName("最終評価")>
    Public Property 総合評価グレード数 As Integer
End Class

Public Class CareerPathStageViewModel
    Public Property ステージコード As Integer

    <StringLength(15)>
    Public Property ステージタイトル As String

    <StringLengthBytes(48)>
    Public Property ステージ名 As String

    <StringLengthBytes(800)>
    <DisplayName("役割・責任")>
    Public Property 役割_責任 As String

    <StringLengthBytes(400)>
    Public Property 理念共感 As String

    <StringLengthBytes(400)>
    Public Property 求める成果 As String

    <StringLengthBytes(800)>
    <DisplayName("具体的なスキル例")>
    Public Property 業務 As String

    <StringLength(10)>
    Public Property 想定年齢下限 As String

    <StringLength(10)>
    Public Property 想定年齢上限 As String
    <DisplayName("役職")>
    Public Property 役職Id As Integer?

    <StringLength(10)>
    Public Property 期間下限 As String

    <StringLength(10)>
    Public Property 期間上限 As String

    <StringLength(10)>
    Public Property 年収レンジ下限 As String

    <StringLength(10)>
    Public Property 年収レンジ上限 As String

    <StringLengthBytes(48)>
    Public Property 年収備考 As String
    <DisplayName("プレマネ比")>
    Public Property プレマネ比_プレ As Integer
    Public Property プレマネ比_マネ As Integer

    <StringLengthBytes(400)>
    Public Property ステージを卒業する状態 As String

    <StringLengthBytes(800)>
    Public Property 拡張1 As String

    <StringLengthBytes(800)>
    Public Property 拡張2 As String

    <StringLengthBytes(800)>
    Public Property 拡張3 As String

    <StringLengthBytes(800)>
    Public Property 拡張4 As String

    <StringLengthBytes(800)>
    Public Property 拡張5 As String

    Public Property ウェイト As CareerPathStageWeightViewModel

    Public Property 設定コンピテンシー数 As Integer
    Public Property コンピテンシー一覧 As List(Of CareerPathStageCompetencyViewModel)
End Class

' ウェイト
Public Class CareerPathStageWeightViewModel
    ' ウェイト設定
    <DisplayName("目標上期")>
    Public Property 個人目標_上期_ウェイト As Integer
    <DisplayName("目標下期")>
    Public Property 個人目標_下期_ウェイト As Integer
    <DisplayName("コンピテンシー")>
    Public Property コンピテンシー_ウェイト As Integer
    <DisplayName("コアバリュー")>
    Public Property コアバリュー_ウェイト As Integer
End Class

Public Class CareerPathStageCompetencyViewModel
    Public Property キャリアパスId As Integer
    Public Property ステージコード As Integer
    Public Property コンピテンシーNo As Integer
    Public Property コンピテンシー項目Id As Integer?
    Public Property 項目名 As String
    Public Property 定義 As String
End Class

Public Class CareerPathDisplayOrderViewModel
    Public Property キャリアパスId As Integer
    Public Property 役割責任 As Integer
    Public Property 理念共感 As Integer
    Public Property 業務 As Integer
    Public Property 求める成果 As Integer
    Public Property コンピテンシー As Integer
    Public Property ステージを卒業する状態 As Integer
    Public Property 組織での格付 As Integer
    Public Property 習得標準期間 As Integer
    Public Property 想定年齢 As Integer
    Public Property プレマネバランス As Integer
    Public Property 年収 As Integer
    Public Property 拡張1 As Integer
    Public Property 拡張2 As Integer
    Public Property 拡張3 As Integer
    Public Property 拡張4 As Integer
    Public Property 拡張5 As Integer
    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class

Public Class SettingPaymentNoticeViewModel
    Public Property CorpId As Integer
    Public Property CareerPathId As Integer
    Public Property SequenceId As Integer
    Public Property BenefitType As String
    Public Property NoticeType As String
    Public Property DisplayName As String
    Public Property ValueString As String
End Class

Public Class StaticAllowanceCheckboxViewModel
    Public Property ItemId As Integer
    Public Property CareerPathId As Integer
    Public Property SequenceId As Integer
    Public Property DisplayName As String
    Public Property FixedAllowanceChecked As Boolean
End Class

