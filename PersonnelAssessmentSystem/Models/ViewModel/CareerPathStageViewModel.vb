Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class CareerPathDisplayPageViewModel
    ' キャリアパス選択
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer

    ' タイトル
    Public Property キャリアパスタイトル As String

    ' 表示設定
    Public Property 表示設定 As CareerPathDisplayViewModel
End Class

Public Class CareerPathStageCountPageViewModel
    ' キャリアパス選択
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer

    ' タイトル
    Public Property キャリアパスタイトル As String

    ' ステージ数
    Public Property ステージ数一覧 As List(Of SelectListItem)
    <Range(1, 15)>
    <RegularExpression(MessageValidation.Regex_Figure, ErrorMessage:=MessageValidation.Figure)>
    Public Property ステージ数 As Integer
End Class

Public Class CareerPathStagePageViewModel
    ' キャリアパス選択
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer

    ' タイトル
    Public Property キャリアパスタイトル As String

    ' ステージ
    Public Property ステージ As CareerPathStageViewModel
    Public Property ステージ数 As Integer

    ' 表示設定
    Public Property 表示設定 As CareerPathDisplayViewModel

    Public Property 評価対象 As CareerPathEvaluationTargetViewModel

    Public Property 拡張タイトル1 As String
    Public Property 拡張タイトル2 As String
    Public Property 拡張タイトル3 As String
    Public Property 拡張タイトル4 As String
    Public Property 拡張タイトル5 As String
    Public Property 役職一覧 As List(Of SelectListItem)
    Public Property プレマネ比一覧 As List(Of SelectListItem)
    Public Property コンピテンシー一覧 As List(Of SelectListItem)
    Public Property 年度 As Integer
    Public Property TabIndex As Integer
    Public Property RightListFirst As List(Of String)
    Public Property RightListFirstText As List(Of String)
    Public Property RightListSecond As List(Of String)
    Public Property RightListSecondText As List(Of String)
    Public Property ListSettingNoticePromo As List(Of SettingPaymentNoticeViewModel)
    Public Property ListNoticePromo As List(Of SettingPaymentNoticeViewModel)
    Public Property EvalCountSetting As Integer
    Public Property ListSettingNoticeBonus As List(Of SettingPaymentNoticeViewModel)
    Public Property ListNoticeBonus As List(Of SettingPaymentNoticeViewModel)

End Class


