Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class SkillMapSettingPermissionViewEvaluate
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer
    <Required>
    Public Property CorpId As Integer
    <Required>
    Public Property EmployeeId As Integer
    <Required>
    Public Property OverallAverageScore As Boolean
    <Required>
    Public Property EvaluateByOther As Boolean
    <Required>
    Public Property 更新日時 As DateTime
    <Required>
    Public Property 更新者Id As Integer
End Class
