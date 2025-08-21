Imports System.ComponentModel.DataAnnotations

Partial Public Class SkillMapSkill
    <Key>
    Public Property Id As Integer

    Public Property SkillMapSmallCategoryId As Integer

    <StringLength(800)>
    <Required>
    Public Property Content As String

    Public Property Order As Integer

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
