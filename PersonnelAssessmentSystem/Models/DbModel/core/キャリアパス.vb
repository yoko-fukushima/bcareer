Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class キャリアパス
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_CareerPath", 1, IsUnique:=True)>
    Public Property 事業所SEQ As Integer

    <Index("IX_CareerPath", 2, IsUnique:=True)>
    Public Property 年度 As Integer

    <Index("IX_CareerPath", 3, IsUnique:=True)>
    Public Property 評価回数 As Integer

    <Index("IX_CareerPath", 4, IsUnique:=True)>
    Public Property コード As Integer

    <Required>
    <StringLength(30)>
    Public Property キャリアパス名 As String

    Public Property ステージ数 As Integer

    ' 表示設定1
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

    ' 表示設定2
    Public Property 個人_ステージ名表示 As Boolean
    Public Property 個人_役割_責任表示 As Boolean
    Public Property 個人_理念共感表示 As Boolean
    Public Property 個人_求める成果表示 As Boolean
    Public Property 個人_業務表示 As Boolean
    Public Property 個人_想定年齢表示 As Boolean
    Public Property 個人_組織での格付表示 As Boolean
    Public Property 個人_期間表示 As Boolean
    Public Property 個人_年収レンジ表示 As Boolean
    Public Property 個人_プレマネ比表示 As Boolean
    Public Property 個人_ステージを卒業する状態表示 As Boolean
    Public Property 個人_コンピテンシー表示 As Boolean
    Public Property 個人_拡張1表示 As Boolean
    Public Property 個人_拡張2表示 As Boolean
    Public Property 個人_拡張3表示 As Boolean
    Public Property 個人_拡張4表示 As Boolean
    Public Property 個人_拡張5表示 As Boolean

    ' 拡張タイトル
    <StringLength(100)>
    Public Property 拡張タイトル1 As String
    <StringLength(100)>
    Public Property 拡張タイトル2 As String
    <StringLength(100)>
    Public Property 拡張タイトル3 As String
    <StringLength(100)>
    Public Property 拡張タイトル4 As String
    <StringLength(100)>
    Public Property 拡張タイトル5 As String

    ' 評価フラグ設定
    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer

    ' 賞与設定 年度ごと設定
    Public Property 賞与支払い方法 As Integer
    Public Property 賞与支払い月数 As Decimal
    Public Property 賞与上期支払 As Boolean
    Public Property 賞与下期支払 As Boolean
    Public Property 賞与月数1回目支払 As Boolean
    Public Property 賞与月数2回目支払 As Boolean
    <StringLength(30)>
    Public Property 賞与1支給メモ As String
    <StringLength(30)>
    Public Property 賞与2支給メモ As String

    ' 評価期間 年度ごと設定
    Public Property 評価回数設定 As Integer
    Public Property 上期開始月_1回目 As Integer
    Public Property 上期開始月_2回目 As Integer
    Public Property 下期開始月_1回目 As Integer
    Public Property 下期開始月_2回目 As Integer

    ' グレード
    ' - 目標上期グレード数 = 目標達成基準数
    ' - 目標下期グレード数 = 目標達成基準数
    Public Property 目標上期グレード数 As Integer
    Public Property 目標下期グレード数 As Integer
    Public Property コンピテンシーグレード数 As Integer
    Public Property コアバリューグレード数 As Integer

    ' 評価グレード
    Public Property 目標評価グレード数 As Integer
    Public Property コンピテンシー評価グレード数 As Integer
    Public Property コンピテンシートータル評価グレード数 As Integer
    Public Property コアバリュー評価グレード数 As Integer
    Public Property 総合評価グレード数 As Integer

    ' コアバリュー設定
    Public Property コアバリュー設定 As Integer

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    Public Property 目標達成を評価フラグ As Boolean
End Class
