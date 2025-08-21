Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class AssessmentEmployeesViewModel
    Public Property CareerPathId As Integer
    Public Property CareerPathTempleteId As Integer
    Public Property 社員一覧 As List(Of AssessmentEmployeeTableViewModel)
    Public Property コアバリュー設定 As Integer
    Public Property 一括ボタン表示 As Boolean
    Public Property キャリアパスタイトル As String
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property テンプレート一覧 As List(Of SelectListItem)
End Class

Public Class AssessmentEmployeeTableViewModel
    Public Property AssessmentEmployeeId As Integer

    Public Property ユーザSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    Public Property 部署 As String

    Public Property 期初ステージ As Integer?
    Public Property 期初ステージ名 As String
    Public Property 期初ランク As Integer?

    Public Property 評価者1 As String
    Public Property 評価者2 As String

    Public Property 給与Id As Integer?
    Public Property 賞与1Id As Integer?
    Public Property 連動手当適用 As Boolean
    Public Property 連動手当Id As Integer?
    Public Property 固定手当1Id As Integer?
    Public Property 固定手当2Id As Integer?
    Public Property 固定手当3Id As Integer?
    Public Property 固定手当4Id As Integer?
    Public Property 固定手当5Id As Integer?

    Public Property 評価 As String
    Public Property 追加フラグ As Boolean
End Class

