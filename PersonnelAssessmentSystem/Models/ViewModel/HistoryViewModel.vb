Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class HistoryViewModel
    Public Property UserSEQ As Integer
    Public Property 氏名 As String
    Public Property 評価一覧 As List(Of HistoryEvaluationViewModel)
End Class

Public Class HistoryEvaluationViewModel
    Public Property UserSEQ As Integer
    Public Property 氏名 As String
    Public Property キャリアパス名 As String
    Public Property 年度 As Integer
    Public Property 評価回数 As Integer
    Public Property 評価回数設定 As Integer
    Public Property 目標管理_上期進捗名 As String
    Public Property 目標管理_下期進捗名 As String
    Public Property コンピテンシー進捗名 As String
    Public Property コアバリュー進捗名 As String
    Public Property 総合評価進捗名 As String
    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property 目標管理_上期進捗 As Integer
    Public Property 目標管理_下期進捗 As Integer
    Public Property 二次次評価者 As Boolean
End Class

