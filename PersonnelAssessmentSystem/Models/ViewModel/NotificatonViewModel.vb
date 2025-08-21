Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class NotificationPageViewModel
    Public Property 通知一覧 As List(Of NotificationViewModel)
End Class

Public Class NotificationViewModel
    Public Property Id As Integer
    Public Property 作成日時 As Date
    Public Property 作成者 As String
    Public Property 評価対象者 As String
    Public Property 一次評価者 As String
    Public Property 二次評価者 As String
    Public Property コメント As String
    Public Property Link As String
    Public Property 手続き種別 As String
    Public Property 確認表示 As Boolean
    Public Property ReadFlg As Boolean
    Public Property Filter As String
    Public Property StatusChecked As Boolean
    Public Property StatusIcon As String
End Class

Public Class NotificationDetailViewModel
    Public Property Id As Integer
    Public Property 作成日時 As DateTime
    Public Property 作成者 As String
    Public Property 評価対象者 As String
    Public Property 一次評価者 As String
    Public Property 二次評価者 As String
    Public Property 評価対象ユーザーSEQ As Integer?
    Public Property 通知対象ユーザーSEQ As Integer?

    Public Property コメント As String

    Public Property 手続き種別 As String
    Public Property 進捗コード As String
    Public Property 年度 As Integer
    Public Property 期 As String
    Public Property 確認済みフラグ As Boolean

    Public Property CareerPathId As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property ReadFlg As String
End Class
