Imports System.ComponentModel.DataAnnotations

Partial Public Class SkillMapMajorCategory
    <Key>
    Public Property Id As Integer

    Public Property SkillMapPreferencesId As Integer

    <StringLength(100)>
    <Required>
    Public Property Name As String

    Public Property Order As Integer

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
