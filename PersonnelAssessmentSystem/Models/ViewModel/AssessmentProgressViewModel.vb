Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class AssessmentProgressPageViewModel
    Public Property Progress As AssessmentProgressViewModel

    Public Property 進捗一覧 As List(Of SelectListItem)
    Public Property コアバリュー進捗一覧 As List(Of SelectListItem)
End Class

Public Class AssessmentProgressViewModel
    Public Property 年度評価個人設定Id As Integer

    <DisplayName("目標管理 (上期)　進捗")>
    Public Property 目標管理_上期進捗 As Integer

    <DisplayName("目標管理 (下期)　進捗")>
    Public Property 目標管理_下期進捗 As Integer

    <DisplayName("コンピテンシー　進捗")>
    Public Property コンピテンシー進捗 As Integer

    <DisplayName("コアバリュー　進捗")>
    Public Property コアバリュー進捗 As Integer
    <DisplayName("公開")>
    Public Property 目標管理_上期評価公開 As Boolean
    <DisplayName("公開")>
    Public Property 目標管理_下期評価公開 As Boolean
    <DisplayName("公開")>
    Public Property コンピテンシー評価公開 As Boolean
    <DisplayName("公開")>
    Public Property コアバリュー評価公開 As Boolean
    <DisplayName("総合評価　公開")>
    Public Property 総合評価公開 As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property コンピテンシー評価フラグ As Boolean
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer

    Public isFinished As Boolean
End Class

