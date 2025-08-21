Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class SkillBasicSettingStageNameViewModel
    Public Property Id As Integer
    <Display(Name:="俯瞰表名")>
    Public Property SkillMapBasicSettingId As Integer

    <Display(Name:="ステージ名称")>
    Public Property StageNameId As Integer

    <Display(Name:="ステージ名称")>
    <Required>
    Public Property StageName As String

End Class