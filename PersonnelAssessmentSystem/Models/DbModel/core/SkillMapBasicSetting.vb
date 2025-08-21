Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class SkillMapBasicSetting
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer
    Public Property CorpId As Integer
    <StringLength(100)>
    Public Property Name As String
    Public Property 削除フラグ As Boolean
    Public Property 更新日時 As String
    Public Property 更新者Id As Integer
End Class
