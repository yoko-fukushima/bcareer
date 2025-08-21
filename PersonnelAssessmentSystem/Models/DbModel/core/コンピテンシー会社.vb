Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class コンピテンシー会社
    <Key>
    Public Property Id As Integer

    <Index("IX_CompetencyCompany", 1, IsUnique:=True)>
    Public Property 事業所SEQ As Integer

    <Index("IX_CompetencyCompany", 2, IsUnique:=True)>
    Public Property 年度 As Integer

    <Index("IX_CompetencyCompany", 3, IsUnique:=True)>
    Public Property 評価回数 As Integer

    <Index("IX_CompetencyCompany", 4, IsUnique:=True)>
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
