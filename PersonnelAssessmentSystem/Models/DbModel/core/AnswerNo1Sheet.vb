Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class AnswerNo1Sheet
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <ForeignKey("SheetEvaluationManagement")>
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
