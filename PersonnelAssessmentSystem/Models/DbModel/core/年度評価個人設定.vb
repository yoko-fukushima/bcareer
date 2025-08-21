Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 年度評価個人設定
    <Key>
    Public Property Id As Integer

    ' キャリアパスを初めに選択してから評価を開始するため、
    ' キャリアパスがnullになることはない
    <Index("IX_AnnualEvaluation", 1, IsUnique:=True)>
    Public Property キャリアパスId As Integer

    <Index("IX_AnnualEvaluation", 2, IsUnique:=True)>
    Public Property 評価対象者SEQ As Integer

    Public Property 事業所SEQ As Integer

    Public Property 部署Id As Integer?
    Public Property 役職Id As Integer?

    Public Property 期初ステージ As Integer?
    Public Property 期初ランク As Integer?

    Public Property 給与Id As Integer?
    Public Property 賞与1Id As Integer?
    Public Property 賞与2Id As Integer?
    Public Property 賞与3Id As Integer?
    Public Property 賞与4Id As Integer?
    Public Property 賞与5Id As Integer?
    Public Property 連動手当適用 As Boolean
    Public Property 連動手当Id As Integer?
    Public Property 固定手当1Id As Integer?
    Public Property 固定手当2Id As Integer?
    Public Property 固定手当3Id As Integer?
    Public Property 固定手当4Id As Integer?
    Public Property 固定手当5Id As Integer?

    Public Property 一次評価者SEQ As Integer?
    Public Property 二次評価者SEQ As Integer?

    Public Property 評価必要フラグ As Boolean
    Public Property 調整給利用フラグ As Boolean
    Public Property 調整給額 As Integer
    Public Property 調整賞与1 As Integer
    Public Property 調整賞与2 As Integer

    <StringLength(400)>
    Public Property 総合評価コメント As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("部署Id")>
    Public Property 外部キー_部署Id As 会社部署

    <ForeignKey("役職Id")>
    Public Property 外部キー_役職Id As 会社役職

    <ForeignKey("キャリアパスId")>
    Public Property 外部キー_キャリアパスId As キャリアパス

    <ForeignKey("給与Id")>
    Public Property 外部キー_給与Id As 会計給与

    <ForeignKey("賞与1Id")>
    Public Property 外部キー_賞与1Id As 会計賞与

    <ForeignKey("連動手当Id")>
    Public Property 外部キー_連動手当Id As 会計連動手当

    <ForeignKey("固定手当1Id")>
    Public Property 外部キー_固定手当1Id As 会計固定手当

    <ForeignKey("固定手当2Id")>
    Public Property 外部キー_固定手当2Id As 会計固定手当

    <ForeignKey("固定手当3Id")>
    Public Property 外部キー_固定手当3Id As 会計固定手当

    <ForeignKey("固定手当4Id")>
    Public Property 外部キー_固定手当4Id As 会計固定手当

    <ForeignKey("固定手当5Id")>
    Public Property 外部キー_固定手当5Id As 会計固定手当

    <ForeignKey("一次評価者SEQ")>
    Public Property 外部キー_一次評価者SEQ As ApplicationUser

    <ForeignKey("二次評価者SEQ")>
    Public Property 外部キー_二次評価者SEQ As ApplicationUser
End Class
