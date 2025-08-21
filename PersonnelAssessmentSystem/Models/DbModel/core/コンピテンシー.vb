Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コンピテンシー
    <Key>
    Public Property Id As Integer

    <Index("IX_Competency", IsUnique:=True)>
    Public Property コンピテンシーコード As Integer

    <StringLength(56)>
    Public Property コンピテンシー項目名 As String

    <StringLength(600)>
    Public Property コンピテンシー定義 As String

    <StringLength(400)>
    Public Property 理想的な行動1 As String

    <StringLength(400)>
    Public Property 理想的な行動2 As String

    <StringLength(400)>
    Public Property 理想的な行動3 As String

    <StringLength(400)>
    Public Property 理想的な行動4 As String

    <StringLength(400)>
    Public Property 理想的な行動5 As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class
