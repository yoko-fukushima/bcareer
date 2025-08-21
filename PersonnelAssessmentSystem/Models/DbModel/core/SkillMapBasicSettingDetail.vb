Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class SkillMapBasicSettingDetail
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer
    Public Property SkillMapBasicSettingId As Integer
    <DefaultValue(999)>
    Public Property Order As Integer
    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class
