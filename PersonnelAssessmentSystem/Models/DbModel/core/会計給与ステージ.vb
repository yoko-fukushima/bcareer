Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会計給与ステージ
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 会計給与Id As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property ステージコード As Integer

    Public Property ランク As Integer

    Public Property ピッチ As Integer

    <ForeignKey("会計給与Id")>
    Public Property 外部キー_会計給与Id As 会計給与
End Class
