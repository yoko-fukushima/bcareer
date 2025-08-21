Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SkillMapSettingTheAssessee
    <Key>
    Public Property Id As Integer

    Public Property CorpId As Integer

    Public Property EvaluatorId As Integer

    Public Property EvaluatedId As Integer

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
