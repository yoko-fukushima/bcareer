Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会計賞与ステージ
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 会計賞与Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property ステージコード As Integer

    Public Property 賞与金額基準 As Integer

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("会計賞与Id")>
    Public Property 外部キー_会計賞与Id As 会計賞与
End Class
