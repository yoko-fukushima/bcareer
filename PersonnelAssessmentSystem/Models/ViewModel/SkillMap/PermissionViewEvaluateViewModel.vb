Imports System.ComponentModel.DataAnnotations

Public Class PermissionViewEvaluateViewModel
    Public Property PermissionViewEvaluateListViewModel As New List(Of PermissionViewEvaluateListViewModel)
    Public Property CorpId As Integer
    Public Property EmployeeId As Integer
    Public Property OverallAverageScore As Boolean
    Public Property EvaluateByOther As Boolean
    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class


Public Class PermissionViewEvaluateListViewModel
    Public Property Id As Integer
    Public Property CorpId As Integer
    Public Property EmployeeId As Integer
    Public Property OverallAverageScore As Boolean
    Public Property EvaluateByOther As Boolean
    Public Property 更新日時 As Date
    Public Property 会社社員番号 As String
    Public Property 氏名 As String
End Class
