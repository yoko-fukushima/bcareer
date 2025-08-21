Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 目標評価
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_TargetEvaluation", 1, IsUnique:=True)>
    Public Property 年度評価個人設定Id As Integer

    <Index("IX_TargetEvaluation", 2, IsUnique:=True)>
    Public Property 期 As Integer

    <Index("IX_TargetEvaluation", 3, IsUnique:=True)>
    Public Property 目標No As Integer

    <StringLength(120)>
    Public Property 役割 As String

    <StringLength(400)>
    Public Property 目標設定具体的目標 As String

    <StringLength(800)>
    Public Property 目標達成手段_手法 As String

    Public Property 目標ウェイト As Integer?

    <StringLength(400)>
    Public Property 共通コメント As String

    Public Property 評価対象者評価グレード As Integer
    Public Property 一次評価者評価グレード As Integer
    Public Property 二次評価者評価グレード As Integer

    <StringLength(800)>
    Public Property 評価対象者コメント As String

    <StringLength(800)>
    Public Property 一次評価者コメント As String

    <StringLength(800)>
    Public Property 二次評価者コメント As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("年度評価個人設定Id")>
    Public Property 外部キー_年度評価個人設定Id As 年度評価個人設定
End Class
