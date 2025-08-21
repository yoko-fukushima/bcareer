Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SkillMapEvaluationCriteria
    <Key>
    Public Property Id As Integer

    Public Property CorpId As Integer

    <StringLength(100)>
    Public Property Name As String

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
