Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SheetEvaluationManagement
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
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
    Public Property userSEQ As String

    <StringLength(100)>
    Public Property 名 As String

    Public Property 実施時間 As Date?
    Public Property CreateDate As Date?
    Public Property UpdateDate As Date?
    Public Property CreateBy As String
    Public Property UpdateBy As String
    Public Overridable Property AnswerNo1Sheets As ICollection(Of AnswerNo1Sheet)

    Public Overridable Property SettingPlans As ICollection(Of SettingPlan)
    Public Overridable Property AnswerSheets As ICollection(Of AnswerSheet)
    Public Overridable Property SheetMasters As ICollection(Of SheetMaster)

End Class