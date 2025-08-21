Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コアバリュー最終評価詳細
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 年度評価個人設定Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property コアバリューNo As Integer

    Public Property 一次評価者評価 As Integer

    Public Property 二次評価者評価 As Integer

    <ForeignKey("年度評価個人設定Id")>
    Public Property 外部キー_年度評価個人設定Id As 年度評価個人設定
End Class
