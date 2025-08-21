Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SheetMaster
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer
    <ForeignKey("SheetEvaluationManagement")>
    Public Property SheetEvaluationManagementId As Integer

    <StringLength(100)>
    Public Property StaffNo As String

    Public Property ImplementDate As Date?

    Public Property DueDate As Date

    <StringLength(2000)>
    Public Property IdealImageAfter6M As String

    <StringLength(2000)>
    Public Property MemoMeeting As String

    <StringLength(2000)>
    Public Property StaffMemo As String

    Public Property TypeSaveId As Integer
    Public Property CreateDate As Date?
    Public Property UpdateDate As Date?
    Public Property CreateBy As String
    Public Property UpdateBy As String
    ' Navigation Property
    Public Overridable Property SheetEvaluationManagement As SheetEvaluationManagement

End Class
