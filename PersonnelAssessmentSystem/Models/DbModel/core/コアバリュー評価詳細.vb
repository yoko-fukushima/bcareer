Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コアバリュー評価詳細
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property コアバリュー評価Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property コアバリューNo As Integer

    Public Property 評価 As Integer

    <ForeignKey("コアバリュー評価Id")>
    Public Property 外部キー_コアバリュー評価Id As コアバリュー評価
End Class
