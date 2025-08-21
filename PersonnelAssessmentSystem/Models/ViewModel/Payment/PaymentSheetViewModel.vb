Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class PaymentSheetViewModel
    Public Property 社員一覧 As List(Of PaymentEmployeeViewModel)
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer

    Public Property 総合評価回数設定 As Integer
End Class

Public Class PaymentEmployeeViewModel
    Public Property 年間 As Integer
    Public Property 評価一覧 As List(Of PaymentEmployeeEvaluationViewModel)
    Public Property 社員番号 As String
    Public Property 削除フラグ As Boolean
    Public Property 氏名 As String
    Public Property UserSEQ As Integer
    Public Property 部署 As String
    Public Property 所定労働時間 As Integer?
    Public Property 労働日数 As Integer?
End Class

Public Class PaymentCalculateViewModel
    Public Property 半期 As Integer
    <DisplayName("賞与(上期)")>
    Public Property 調整含む賞与_上期 As Integer
    <DisplayName("賞与(下期)")>
    Public Property 調整含む賞与_下期 As Integer
End Class

Public Class PaymentEmployeeEvaluationViewModel
    Public Property 評価回数設定 As Integer
    Public Property 評価回数 As Integer
    Public Property 賞与支払い方法 As Integer
    Public Property 賞与上期支払 As Boolean
    Public Property 賞与下期支払 As Boolean
    Public Property 賞与月数1回目支払 As Boolean
    Public Property 賞与月数2回目支払 As Boolean
    Public Property 期初ステージ As Integer?
    Public Property 期初ステージタイトル As String
    Public Property ランク As Integer?
    Public Property 月数 As Integer
    Public Property 基本給 As Integer
    Public Property 連動 As Integer
    Public Property 固定 As Integer
    Public Property 賞与支払い月数 As Integer
    Public Property 調整含まない賞与_上期 As Integer
    Public Property 調整含まない賞与_下期 As Integer
    Public Property 調整給額 As Integer
    Public Property 調整賞与1 As Integer
    Public Property 調整賞与2 As Integer
    Public Property 目標管理評価回数 As Integer
    Public Property 調整給含む給与 As Integer
    Public Property 計算支払 As PaymentCalculateViewModel
    Public Property 目標管理_上期進捗 As Integer
    Public Property 目標管理_下期進捗 As Integer
    Public Property UserSEQ As Integer
    Public Property 部署 As String
    Public Property 所定労働時間 As Integer?
    Public Property 労働日数 As Integer?
    Public Property 給与Id As Integer?
End Class
