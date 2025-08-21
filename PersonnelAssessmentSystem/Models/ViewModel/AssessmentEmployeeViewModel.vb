Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class AssessmentEmployeePageViewModel
    Public Property Employee As AssessmentEmployeeViewModel

    Public Property 部署一覧 As List(Of SelectListItem)
    Public Property 役職一覧 As List(Of SelectListItem)
    Public Property 給与一覧 As List(Of SelectListItem)
    Public Property 賞与一覧 As List(Of SelectListItem)
    Public Property 連動手当一覧 As List(Of SelectListItem)
    Public Property 固定手当一覧 As List(Of SelectListItem)
    Public Property 期初ステージ一覧 As List(Of SelectListItem)
    Public Property 期初ランク一覧 As List(Of SelectListItem)
    Public Property 評価者一覧 As List(Of SelectListItem)
    Public Property 調整額符号一覧 As List(Of SelectListItem)
End Class

Public Class AssessmentEmployeeViewModel
    Public Property Id As Integer   ' 年度評価個人設定ID

    ' 評価対象者
    Public Property 評価対象者SEQ As Integer
    Public Property 氏名 As String
    Public Property キャリアパスId As Integer
    Public Property キャリアパスタイトル As String

    ' 会社
    <DisplayName("部署")>
    Public Property 部署Id As Integer?
    <DisplayName("役職")>
    Public Property 役職Id As Integer?

    ' 給与
    Public Property 調整給 As Boolean
    Public Property 調整給_符号 As Integer
    Public Property 調整給額 As Integer
    <DisplayName("調整賞与1回目")>
    Public Property 調整賞与1 As Integer
    Public Property 調整賞与1_符号 As Integer
    <DisplayName("調整賞与2回目")>
    Public Property 調整賞与2 As Integer
    Public Property 調整賞与2_符号 As Integer
    <DisplayName("給与テーブル")>
    Public Property 給与Id As Integer?
    <DisplayName("賞与テーブル1")>
    Public Property 賞与1Id As Integer?
    <DisplayName("賞与テーブル2")>
    Public Property 賞与2Id As Integer?
    <DisplayName("賞与テーブル3")>
    Public Property 賞与3Id As Integer?
    <DisplayName("賞与テーブル4")>
    Public Property 賞与4Id As Integer?
    <DisplayName("賞与テーブル5")>
    Public Property 賞与5Id As Integer?
    <DisplayName("業務(ステージ連動)手当を適用")>
    Public Property 連動手当適用 As Boolean
    <DisplayName("連動手当テーブル")>
    Public Property 連動手当Id As Integer?
    <DisplayName("固定手当1")>
    Public Property 固定手当1Id As Integer?
    <DisplayName("固定手当2")>
    Public Property 固定手当2Id As Integer?
    <DisplayName("固定手当3")>
    Public Property 固定手当3Id As Integer?
    <DisplayName("固定手当4")>
    Public Property 固定手当4Id As Integer?
    <DisplayName("固定手当5")>
    Public Property 固定手当5Id As Integer?

    <Required>
    <Range(1, 15)>
    <RegularExpression(MessageValidation.Regex_Figure, ErrorMessage:=MessageValidation.Figure)>
    Public Property 期初ステージ As Integer?
    Public Property 初期表示_期初ステージ As Integer

    <Required>
    <Range(1, 60)>
    <RegularExpression(MessageValidation.Regex_Figure, ErrorMessage:=MessageValidation.Figure)>
    Public Property 期初ランク As Integer?

    <CustomValidation(GetType(AssessmentEmployeeViewModel), "ValidateEvaluator")>
    <DisplayName("評価者1")>
    Public Property 一次評価者SEQ As Integer?

    <CustomValidation(GetType(AssessmentEmployeeViewModel), "ValidateEvaluator")>
    <DisplayName("評価者2")>
    Public Property 二次評価者SEQ As Integer?

    <DisplayName("評価")>
    Public Property 評価必要フラグ As Boolean

    ' コアバリュー設定
    Public Property コアバリュー設定 As Integer?

    Public Shared Function ValidateEvaluator(value As Integer?, context As ValidationContext) As ValidationResult
        Dim obj As AssessmentEmployeeViewModel = context.ObjectInstance
        If obj.評価必要フラグ And value Is Nothing Then
            Return New ValidationResult("評価者は必須です。")
        End If
        Return ValidationResult.Success
    End Function
End Class
