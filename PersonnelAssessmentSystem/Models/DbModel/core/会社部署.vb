Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会社部署
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_Section", 1, IsUnique:=True)>
    Public Property 事業所SEQ As Integer

    <Index("IX_Section", 2, IsUnique:=True)>
    Public Property 部署コード As Integer

    <StringLength(40)>
    Public Property 部署名称 As String

    <StringLength(2)>
    Public Property 部署レベル As String

    Public Property 親部署Id As Integer?

    Public Property 所属長1SEQ As Integer?
    Public Property 所属長2SEQ As Integer?

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("親部署Id")>
    Public Property 外部キー_親部署Id As 会社部署
    Public Property 削除フラグ As Boolean
End Class
