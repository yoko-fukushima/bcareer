Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コアバリュー評価
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_CoreValueEvaluation", 1, IsUnique:=True)>
    Public Property 年度評価個人設定Id As Integer

    <Index("IX_CoreValueEvaluation", 2, IsUnique:=True)>
    Public Property 評価者SEQ As Integer

    Public Property 評価済み As Boolean

    <StringLength(800)>
    Public Property 本人コメント As String

    <StringLength(800)>
    Public Property 一次評価者差戻コメント As String

    <StringLength(800)>
    Public Property 二次評価者差戻コメント As String

    <StringLength(800)>
    Public Property 一次評価者コメント As String

    <StringLength(800)>
    Public Property 二次評価者コメント As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("年度評価個人設定Id")>
    Public Property 外部キー_年度評価個人設定Id As 年度評価個人設定

    <ForeignKey("評価者SEQ")>
    Public Property 外部キー_評価者SEQ As ApplicationUser
End Class
