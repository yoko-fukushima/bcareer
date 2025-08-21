Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会社役職
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_Position", 1, IsUnique:=True)>
    Public Property 事業所SEQ As Integer

    <Index("IX_Position", 2, IsUnique:=True)>
    Public Property 役職コード As Integer

    <StringLength(80)>
    Public Property 役職名称 As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class
