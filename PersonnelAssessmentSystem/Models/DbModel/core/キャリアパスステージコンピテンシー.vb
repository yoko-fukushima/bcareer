Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class キャリアパスステージコンピテンシー
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property キャリアパスId As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property ステージコード As Integer

    <Key>
    <Column(Order:=2)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property コンピテンシーNo As Integer

    Public Property コンピテンシー項目Id As Integer?

    <ForeignKey("キャリアパスId, ステージコード")>
    Public Property 外部キー_キャリアパスステージ As キャリアパスステージ

    <ForeignKey("コンピテンシー項目Id")>
    Public Property 外部キー_コンピテンシー項目Id As コンピテンシー会社
End Class
