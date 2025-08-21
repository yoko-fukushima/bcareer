Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class AnswerSheet
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <ForeignKey("SheetEvaluationManagement")>
    Public Property SheetEvaluationManagementId As Integer

    <StringLength(1000)>
    Public Property Answer As String

    <StringLength(100)>
    Public Property StaffNo As String

    Public Property No As Integer
    ' Navigation Property
    Public Overridable Property SheetEvaluationManagement As SheetEvaluationManagement

End Class
