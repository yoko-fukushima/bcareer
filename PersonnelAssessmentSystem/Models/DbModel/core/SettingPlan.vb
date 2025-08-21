Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SettingPlan
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <ForeignKey("SheetEvaluationManagement")>
    Public Property SheetEvaluationManagementId As Integer

    Public Property DateFrom As Date?
    Public Property DateTo As Date?

    Public Property DueDate As Date?

    <StringLength(1000)>
    Public Property PreviousPlan As String

    <StringLength(1000)>
    Public Property Review As String

    <StringLength(1000)>
    Public Property NextPlan As String

    <StringLength(1000)>
    Public Property StaffNo As String
    ' Navigation Property
    Public Overridable Property SheetEvaluationManagement As SheetEvaluationManagement

End Class
