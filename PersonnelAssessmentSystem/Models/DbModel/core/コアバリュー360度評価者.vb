Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コアバリュー360評価者
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 年度評価個人設定Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 評価者SEQ As Integer

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("年度評価個人設定Id")>
    Public Property 外部キー_年度評価個人設定Id As 年度評価個人設定

    <ForeignKey("評価者SEQ")>
    Public Property 外部キー_評価者SEQ As ApplicationUser
End Class
