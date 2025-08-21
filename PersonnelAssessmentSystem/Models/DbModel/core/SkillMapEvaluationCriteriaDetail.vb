Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SkillMapEvaluationCriteriaDetail
    <Key>
    Public Property Id As Integer

    Public Property EvaluationCriteriaId As Integer

    Public Property Level As Integer?

    <StringLength(800)>
    Public Property Content As String

    Public Property Score As Integer?

    Public Property Order As Integer?

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
