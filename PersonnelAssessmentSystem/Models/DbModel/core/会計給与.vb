Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会計給与
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_Salary", 1, IsUnique:=True)>
    Public Property キャリアパスId As Integer

    <Index("IX_Salary", 2, IsUnique:=True)>
    Public Property コード As Integer

    <StringLength(40)>
    Public Property 給与体系名 As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("キャリアパスId")>
    Public Property 外部キー_キャリアパスId As キャリアパス

    Public Property 給与の形式 As Integer
    Public Property 上がり幅 As Integer
    Public Property MaxRank As Integer
End Class
