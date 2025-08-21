Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations.Schema
Imports iTextSharp.text

Public Class AnswerSheetViewModel
    Public Property AnswerSheet As New List(Of AnswerSheetListViewModel)


End Class

Public Class AnswerSheetListViewModel
    Public Property チェック As Boolean
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    <Key>
    <Required>
    Public Property Id As Integer
    Public Property SheetEvaluationManagementId As Integer

    <StringLength(1000)>
    Public Property Answer As String

    <StringLength(100)>
    Public Property StaffNo As String

    Public Property No As Integer
    ' Navigation Property
    Public Overridable Property SheetEvaluationManagement As SheetEvaluationManagement

End Class
