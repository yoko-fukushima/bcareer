Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class RemandViewModel
    Public Property AssessmentEmployeeId As Integer
    Public Property Half As Integer

    <StringLengthBytes(800)>
    Public Property コメント As String

    Public Property 通知対象ユーザーSEQ As Integer

    Public Property シート名 As String

    Public Property 手続き種別 As String

    Public Property 通知対象者名 As String

    Public Property ReviewComment As String

    Public Property TableViewComment As List(Of 目標評価)

End Class
