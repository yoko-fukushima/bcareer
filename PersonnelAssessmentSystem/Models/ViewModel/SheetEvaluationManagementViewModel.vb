Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations.Schema

Public Class SheetEvaluationManagementViewModel
    Public Property SheetEvaluationManagement As New List(Of SheetEvaluationManagementListViewModel)
    Public Property SheetEvaluationManagementNoneList As SheetEvaluationManagementListViewModel


End Class

Public Class SheetEvaluationManagementListViewModel
    Public Property チェック As Boolean
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    <Key>
    <Required>
    Public Property Id As Integer

    Public Property 対象期間From As Date
    Public Property 対象期間To As Date
    Public Property 実施予定日 As Date
    Public Property 実施時間From As Date

    Public Property 実施時間To As Date

    <StringLength(100)>
    Public Property 対象者 As String

    <StringLength(100)>
    Public Property メンタ一 As String

    Public Property Status As Integer

    <StringLength(100)>
    Public Property 会社社員番号 As String

    <StringLength(100)>
    Public Property 名 As String

    Public Property 実施時間 As Date
    Public Overridable Property AnswerNo1Sheets As ICollection(Of AnswerNo1Sheet)

    Public Overridable Property SettingPlans As ICollection(Of SettingPlan)
    Public Overridable Property AnswerSheets As ICollection(Of AnswerSheet)
    Public Overridable Property SheetMasters As ICollection(Of SheetMaster)

End Class
