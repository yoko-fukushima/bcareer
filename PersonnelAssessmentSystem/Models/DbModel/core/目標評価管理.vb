Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 目標評価管理
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 年度評価個人設定Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 期 As Integer

    <StringLength(1600)>
    Public Property 自己成長コメント As String

    <StringLength(1600)>
    Public Property 自己課題コメント As String

    <StringLength(1600)>
    Public Property 一次評価者コメント As String

    <StringLength(1600)>
    Public Property 二次評価者コメント As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("年度評価個人設定Id")>
    Public Property 外部キー_年度評価個人設定Id As 年度評価個人設定
End Class
