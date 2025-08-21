Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 目標評価達成基準
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 目標評価Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 達成基準No As Integer

    <StringLength(260)>
    Public Property 目標達成基準 As String

    <ForeignKey("目標評価Id")>
    Public Property 外部キー_目標評価Id As 目標評価
End Class
