Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class SkillBasicSettingViewModel
    Public Property Id As Integer

    <Required>
    <StringLength(100)>
    <DisplayName("スキルマップ名")>
    Public Property Name As String

    <StringLength(800)>
    <DisplayName("説明")>
    Public Property Explanation As String

    <StringLength(800)>
    <DisplayName("活用例")>
    Public Property Example As String

    <DisplayName("評価基準")>
    Public Property SelectedEvaluationCriteria As Integer

    <DisplayName("俯瞰表")>
    Public Property SelectedBasicSetting As Integer
    Public Property ListSkillMapEvaluationCriteria As List(Of SelectListItem)
    Public Property ListSkillMapBasicSetting As List(Of SelectListItem)
    Public Property ListEvaluationCriteriaDetail As List(Of SkillMapEvaluationCriteriaDetail)
End Class


