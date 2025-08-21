Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SkillMapEvaluateDetail
    <Key>
    Public Property Id As Integer

    Public Property SkillMapEvaluateId As Integer

    Public Property SkillMapSkillId As Integer

    Public Property Score As Integer

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
