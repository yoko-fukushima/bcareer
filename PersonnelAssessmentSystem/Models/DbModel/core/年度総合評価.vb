Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 年度総合評価
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 年度 As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 評価対象者SEQ As Integer

    Public Property 事業所SEQ As Integer

    Public Property 来期ステージ As Integer?
    Public Property 来期ランク As Integer?

    <StringLength(400)>
    Public Property 総合評価コメント As String
    Public Property IsEdit As Boolean
    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class

