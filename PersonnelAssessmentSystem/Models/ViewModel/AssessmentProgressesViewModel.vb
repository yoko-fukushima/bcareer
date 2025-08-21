Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class AssessmentProgressesViewModel
    Public Property CareerPathId As Integer
    Public Property CareerPathTempleteId As Integer
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property テンプレート一覧 As List(Of SelectListItem)
    Public Property キャリアパスタイトル As String
    Public Property 進捗一覧 As List(Of AssessmentProgressTableViewModel)
    Public Property 一括ボタン表示 As Boolean
End Class

Public Class AssessmentProgressTableViewModel
    Public Const STATUS_01_WAIT_START = "wait_start"
    Public Const STATUS_02_WAIT_SETTING = "wait_setting"
    Public Const STATUS_03_WAIT_ADD = "wait_add"
    Public Const STATUS_04_START = "start"

    ' ユーザ情報
    Public Property 年度評価個人設定Id As Integer
    Public Property ユーザSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    Public Property 部署 As String

    ' 進捗
    Public Property 評価開始 As String
    <DisplayName("目標管理(上期)")>
    Public Property 目標管理_上期進捗 As String
    <DisplayName("目標管理(下期)")>
    Public Property 目標管理_下期進捗 As String
    <DisplayName("コンピテンシー")>
    Public Property コンピテンシー進捗 As String
    <DisplayName("コアバリュー")>
    Public Property コアバリュー進捗 As String
    <DisplayName("昇給査定")>
    Public Property 昇給査定進捗 As String

    Public Property 評価開始状態 As String

    Public Property 目標管理_上期進捗コード As Integer
    Public Property 目標管理_下期進捗コード As Integer
    Public Property コンピテンシー進捗コード As Integer
    Public Property コアバリュー進捗コード As Integer
End Class

