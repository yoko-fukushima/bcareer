Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema
Imports Microsoft.VisualBasic.ApplicationServices

Partial Public Class CareerPathDeadline
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer
    Public Property CareerPathId As Integer
    Public Property EvaluatingGoals As Integer
    Public Property Half As Integer
    Public Property StartMonth As Integer
    Public Property EndMonth As Integer
    Public Property TargetDeadline As Date?
    Public Property TargetEvaluationDeadline As Date?
    Public Property CmpCoreEvaluationDeadline As Date?
    Public Property Remind1Week As Boolean
    Public Property Remind3Day As Boolean
    Public Property Remind1Day As Boolean
    Public Property RemindToday As Boolean
    Public Property NoticeTime As TimeSpan
    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

End Class