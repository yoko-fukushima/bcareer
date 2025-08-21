Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations.Schema

Public Class AnswerNo1SheetViewModel
    Public Property AnswerNo1Sheet As New List(Of AnswerNo1SheetListViewModel)


End Class

Public Class AnswerNo1SheetListViewModel
    Public Property チェック As Boolean
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    <Key>
    <Required>
    Public Property Id As Integer
    Public Property SheetEvaluationManagementId As Integer

    <StringLength(50)>
    Public Property Category As String

    <StringLength(255)>
    Public Property Experience As String


    <StringLength(255)>
    Public Property Importance As String


    <StringLength(255)>
    Public Property NextAction As String

    <StringLength(100)>
    Public Property StaffNo As String
    ' Navigation Property
    Public Overridable Property SheetEvaluationManagement As SheetEvaluationManagement

End Class
