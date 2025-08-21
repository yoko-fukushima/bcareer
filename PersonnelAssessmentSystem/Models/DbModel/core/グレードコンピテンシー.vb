Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class グレードコンピテンシー
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property キャリアパスId As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property グレードNo As Integer

    <StringLength(3)>
    Public Property 名前 As String
    Public Property 点数 As Double

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("キャリアパスId")>
    Public Property 外部キー_キャリアパスId As キャリアパス
End Class
