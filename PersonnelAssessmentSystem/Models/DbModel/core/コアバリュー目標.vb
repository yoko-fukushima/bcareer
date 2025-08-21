Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コアバリュー目標
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_CoreValueGoal", 1, IsUnique:=True)>
    Public Property 事業所SEQ As Integer

    <Index("IX_CoreValueGoal", 2, IsUnique:=True)>
    Public Property 年度 As Integer

    <Index("IX_CoreValueGoal", 3, IsUnique:=True)>
    Public Property 評価回数 As Integer

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class
