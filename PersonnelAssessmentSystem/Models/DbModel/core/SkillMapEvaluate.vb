Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SkillMapEvaluate
    <Key>
    Public Property Id As Integer

    Public Property CorpId As Integer

    Public Property SkillMapId As Integer

    Public Property CareerPathId As Integer

    Public Property EvaluatedId As Integer

    Public Property EvaluatorId As Integer

    Public Property Status As Integer

    Public Property RejectDate As Date?

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
