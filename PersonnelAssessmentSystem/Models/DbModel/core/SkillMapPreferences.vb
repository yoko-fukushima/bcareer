Imports System.ComponentModel.DataAnnotations

Partial Public Class SkillMapPreferences
    <Key>
    Public Property Id As Integer

    Public Property CorpId As Integer

    <StringLength(100)>
    <Required>
    Public Property Name As String

    <StringLength(800)>
    Public Property Explanation As String

    <StringLength(800)>
    Public Property Example As String

    Public Property SkillMapEvaluationCriteriaId As Integer?

    Public Property SkillMapBasicSettingId As Integer?

    Public Property 削除フラグ As Boolean

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
