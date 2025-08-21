Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class SettingSkillMapDetailViewModel
    Public Property ListReferences As New List(Of SelectListItem)

    Public Property CurrentReference As Integer

    Public Property ListMajor As New List(Of SkillMapMajorViewModel)

    <FileUpload("csv", 1024 * 500)>
    Public Property File As HttpPostedFileBase

End Class

Public Class SkillMapMajorViewModel
    Inherits SkillMapViewModel
    <DisplayName("‘å•ª—Þ")>
    Public Overloads Property Name As String
    Public Property CurrentReference As Integer
    Public Property CurrentMajor As Integer
    Public Property ListMajorSelect As New List(Of SelectListItem)
    Public Property ListMiddle As New List(Of SkillMapMiddleViewModel)
End Class

Public Class SkillMapMiddleViewModel
    Inherits SkillMapViewModel
    <DisplayName("’†•ª—Þ")>
    Public Overloads Property Name As String
    Public Property CurrentReference As Integer
    Public Property CurrentMajor As Integer
    Public Property CurrentMiddle As Integer
    Public Property ListMajorSelect As New List(Of SelectListItem)
    Public Property ListMiddleSelect As New List(Of SelectListItem)
    Public Property ListSmall As New List(Of SkillMapSmallViewModel)
End Class

Public Class SkillMapSmallViewModel
    Inherits SkillMapViewModel
    <DisplayName("¬•ª—Þ")>
    Public Overloads Property Name As String
    Public Property CurrentReference As Integer
    Public Property CurrentMajor As Integer
    Public Property CurrentMiddle As Integer
    Public Property CurrentSmall As Integer
    Public Property ListMajorSelect As New List(Of SelectListItem)
    Public Property ListMiddleSelect As New List(Of SelectListItem)
    Public Property ListSmallSelect As New List(Of SelectListItem)
    Public Property ListSkill As New List(Of SkillMapViewModel)
End Class

Public Class SkillMapViewModel
    Public Property Id As Integer

    <StringLength(100)>
    Public Property Name As String

    <StringLength(800)>
    <DisplayName("ƒXƒLƒ‹")>
    Public Property Content As String
    Public Property Order As Integer
End Class

Public Class SkillMapImportCSVViewModel
    Public Property CurrentReferenceId As Integer
    Public Property CurrentMajorName As String
    Public Property CurrentMiddleName As String
    Public Property CurrentSmallName As String
    Public Property CurrentSkillName As String
End Class
