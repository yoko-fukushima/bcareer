Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class EvaluationCriteriaViewModel

    <DisplayName("•]‰¿Šî€ƒZƒbƒg–¼")>
    Public Property CriteriaName As String

    Public Property CriteriaId As Integer?
    Public Property EvaluationCriterias As New List(Of EvaluationCriteriaDetailViewModel)
    Public Property CriteriaNameSelectList As New List(Of SelectListItem)

End Class

Public Class EvaluationCriteriaDetailViewModel
    Public Property SkillMapEvaluationCriteriaDetailId As Integer
    Public Property IsDeleted As Boolean

    <DisplayName("Lv")>
    <Required>
    Public Property Level As Integer


    <StringLength(800)>
    <DisplayName("•]‰¿Šî€")>
    <Required>
    Public Property Content As String

    <DisplayName("“_”")>
    <Required>
    Public Property Score As Integer?
    Public Property Order As Integer

    Public Function GetDisplayName(prop As String) As String
        Dim propInfo = GetType(EvaluationCriteriaDetailViewModel).GetProperty(prop)
        Dim attr = DirectCast(propInfo.GetCustomAttributes(GetType(DisplayNameAttribute), True).FirstOrDefault(), DisplayNameAttribute)
        Return If(attr Is Nothing, prop, attr.DisplayName)
    End Function
End Class

