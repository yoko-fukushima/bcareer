Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class EmployeeCurrentAssessmentViewModel
    Public Property 氏名 As String
    Public Property UserSEQ As Integer
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    <DisplayName("評価対象")>
    Public Property CareerPathId As Integer?
End Class

