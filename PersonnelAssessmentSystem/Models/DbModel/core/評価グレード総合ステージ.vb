Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 評価グレード総合ステージ
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property キャリアパスId As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property グレードNo As Integer

    <Key>
    <Column(Order:=2)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property ステージコード As Integer

    Public Property 加算ランク As Integer

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("キャリアパスId")>
    Public Property 外部キー_キャリアパスId As キャリアパス
End Class

Public Class 集計結果
    Public Property キャリアパスId As Integer
    Public Property グレードNo As Integer
    Public Property 合計加算ランク As Integer
End Class
