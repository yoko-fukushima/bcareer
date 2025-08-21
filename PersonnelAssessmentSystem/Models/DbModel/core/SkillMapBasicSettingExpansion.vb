Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class SkillMapBasicSettingExpansion
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer
    <Required>
    Public Property SkillMapBasicSettingDetailId As Integer
    <Required>
    <StringLength(100)>
    Public Property ExpansionTitle As String
    <StringLength(800)>
    Public Property Content As String
    Public Property Display As Boolean
    Public Property Order As Integer
    <Required>
    Public Property 更新日時 As Date
    <Required>
    Public Property 更新者Id As Integer
End Class
