Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class StageDetailSettingViewModel

    <DisplayName("俯瞰表名")>
    Public Property SkillMapBasicSettingId As Integer
    Public Property Id As Integer
    Public Property ステージ名称 As String

    <Required>
    <StringLength(100)>
    Public Property スキル向上ステップ As String

    <Required>
    <Range(0, 9999.9)>
    Public Property 平均点 As Double?

    <Required>
    <Range(0, 9999)>
    Public Property 合計人数 As Integer?

    <Required>
    <StringLength(800)>
    Public Property 状態_役割 As String
    Public Property OtherSettingExpansions As New List(Of SettingExpansion)
    Public Property BasicOverviewListSelection As New List(Of SelectListItem)
    Public Property ステージ名称List As New List(Of SelectListItem)

    <DisplayName("ステージ名称")>
    Public Property StageNameId As Integer

End Class

Public Class SettingExpansion

    <Required>
    <DisplayName("タイトル")>
    <StringLength(100)>
    Public Property ColumnName As String

    <Required>
    <DisplayName("内容")>
    <StringLength(800)>
    Public Property Content As String

    Public Property IsDeleted As Boolean
End Class

Public Class ExpansionTitle_1
    <DisplayName("ステージ名称")>
    Public Property ステージ名称 As String
    <DisplayName("スキル向上ステップ")>
    Public Property スキル向上ステップ As String
    <DisplayName("平均点")>
    Public Property 平均点 As String
    <DisplayName("合計人数")>
    Public Property 合計人数 As String
    <DisplayName("状態・役割")>
    Public Property 状態役割 As String
End Class
