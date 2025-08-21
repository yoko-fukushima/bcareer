Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会計固定手当
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_StaticAllowance", 1, IsUnique:=True)>
    Public Property キャリアパスId As Integer

    <Index("IX_StaticAllowance", 2, IsUnique:=True)>
    Public Property コード As Integer

    <StringLength(40)>
    Public Property 固定手当名 As String

    Public Property 手当金額 As Integer

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("キャリアパスId")>
    Public Property 外部キー_キャリアパスId As キャリアパス
    Public Property FixedAllowanceChecked As Boolean
End Class
