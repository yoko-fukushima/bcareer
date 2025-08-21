Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会計シミュレーションステージ
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 会計シミュレーションId As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property ステージコード As Integer

    Public Property 給与Id As Integer?

    Public Property 賞与1Id As Integer?
    Public Property 賞与2Id As Integer?
    Public Property 賞与3Id As Integer?
    Public Property 賞与4Id As Integer?
    Public Property 賞与5Id As Integer?

    Public Property 連動手当適用 As Boolean?

    Public Property 連動手当Id As Integer?

    Public Property 固定手当1Id As Integer?
    Public Property 固定手当2Id As Integer?
    Public Property 固定手当3Id As Integer?
    Public Property 固定手当4Id As Integer?
    Public Property 固定手当5Id As Integer?

    <ForeignKey("会計シミュレーションId")>
    Public Property 外部キー_会計シミュレーションId As 会計シミュレーション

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

    Public Property 所定労働時間 As Integer?

    Public Property 労働日数 As Integer?
End Class

