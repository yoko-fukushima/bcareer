Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class GradeAllViewModel
    Public Property CareerPathId As Integer
    Public Property 目標上期 As GradesViewModel
    Public Property 目標下期 As GradesViewModel
    Public Property コンピテンシー As GradesViewModel
    Public Property コアバリュー As GradesViewModel
End Class

Public Class GradesViewModel
    Public Property CareerPathId As Integer
    Public Property Grades As List(Of GradeViewModel)
End Class

Public Class GradeViewModel
    Public Property No As Integer
    Public Property 名前 As String
    Public Property 点数 As Double
End Class
