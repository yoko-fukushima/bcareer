Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class ReviewerPageViewModel
    Public Property 評価一覧 As List(Of ReviewViewModel)
    Public Property 年度一覧 As List(Of SelectListItem)
    Public Property StatusCollection As List(Of SelectListItem)

    Public Property Status As Integer?
    Public Property Year As Integer
    Public Property Type As String
    Public Property Title As String
End Class

Public Class ReviewViewModel
    Public Property 社員名 As String
    Public Property 評価シート名 As String
    Public Property 進捗 As String
    Public Property アクション As String
    Public Property コントローラ As String
    Public Property パラメータ As Object
    Public Property ボタン表示 As Boolean
    Public Property ボタンクラス As String
    Public Property 年度 As Integer
    Public Property 期 As Integer
    Public Property 評価回数 As Integer
    Public Property UserSEQ As Integer
    Public Property Type As String
    Public Property キャリアパスId As Integer
End Class

Public Class ReviewerEmployeePageViewModel
    Public Property 評価一覧 As List(Of ReviewerEmployeeViewModel)
    Public Property 年度一覧 As List(Of SelectListItem)
    Public Property Year As Integer
    Public Property Title As String
End Class

Public Class ReviewerEmployeeViewModel
    Public Property 社員名 As String
    Public Property 評価回数 As Integer
    Public Property 評価一覧 As List(Of ReviewerEmployeeEvaluationViewModel)
End Class

Public Class ReviewerEmployeeEvaluationViewModel
    Public Property 社員名 As String
    Public Property キャリアパスId As Integer
    Public Property キャリアパス名 As String
    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer
    Public Property 評価回数 As Integer
    Public Property 目標上期 As ReviewViewModel
    Public Property 目標下期 As ReviewViewModel
    Public Property コンピテンシー As ReviewViewModel
    Public Property コアバリュー As ReviewViewModel
    Public Property 総合評価 As ReviewViewModel
End Class

