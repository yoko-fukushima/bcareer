Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コンピテンシー目標評価
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 年度評価個人設定Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property No As Integer

    Public Property コンピテンシー会社Id As Integer?

    <StringLength(600)>
    Public Property 目標 As String

    <StringLength(600)>
    Public Property 目標コメント As String

    Public Property 評価対象者評価グレード01 As Integer
    Public Property 評価対象者評価グレード02 As Integer
    Public Property 評価対象者評価グレード03 As Integer
    Public Property 評価対象者評価グレード04 As Integer
    Public Property 評価対象者評価グレード05 As Integer

    Public Property 一次評価者評価グレード01 As Integer
    Public Property 一次評価者評価グレード02 As Integer
    Public Property 一次評価者評価グレード03 As Integer
    Public Property 一次評価者評価グレード04 As Integer
    Public Property 一次評価者評価グレード05 As Integer

    Public Property 二次評価者評価グレード01 As Integer
    Public Property 二次評価者評価グレード02 As Integer
    Public Property 二次評価者評価グレード03 As Integer
    Public Property 二次評価者評価グレード04 As Integer
    Public Property 二次評価者評価グレード05 As Integer

    <StringLength(800)>
    Public Property 評価対象者コメント As String

    <StringLength(800)>
    Public Property 一次評価者コメント As String

    <StringLength(800)>
    Public Property 二次評価者コメント As String

    <ForeignKey("年度評価個人設定Id")>
    Public Property 外部キー_年度評価個人設定Id As 年度評価個人設定

    <ForeignKey("コンピテンシー会社Id")>
    Public Property 外部キー_コンピテンシー会社Id As コンピテンシー会社
End Class
