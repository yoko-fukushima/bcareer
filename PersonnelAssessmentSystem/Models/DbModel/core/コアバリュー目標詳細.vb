Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コアバリュー目標詳細
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property コアバリュー目標Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property コアバリューNo As Integer

    <StringLength(100)>
    Public Property タイトル As String

    <StringLength(1000)>
    Public Property 説明 As String

    <ForeignKey("コアバリュー目標Id")>
    Public Property 外部キーId As コアバリュー目標
End Class
