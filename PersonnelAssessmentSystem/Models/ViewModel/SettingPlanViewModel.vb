Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations.Schema

Public Class SettingPlanViewModel
    Public Property ListPlan As New List(Of SettingPlanListViewModel)


End Class

Public Class SettingPlanListViewModel
    Public Property チェック As Boolean
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    <Key>
    <Required>
    Public Property Id As Integer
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


