Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会計連動手当
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_DynamicAllowance", 1, IsUnique:=True)>
    Public Property キャリアパスId As Integer

    <Index("IX_DynamicAllowance", 2, IsUnique:=True)>
    Public Property コード As Integer

    <StringLength(40)>
    Public Property 連動手当名 As String

    Public Property 労働基準時間 As Decimal

    Public Property 時間外労働時間 As Decimal

    Public Property 時間外労働時間2 As Decimal

    Public Property 割増率 As Decimal

    Public Property 割増率2 As Decimal

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("キャリアパスId")>
    Public Property 外部キー_キャリアパスId As キャリアパス
End Class
