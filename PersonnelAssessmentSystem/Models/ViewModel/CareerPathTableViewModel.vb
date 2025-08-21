Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class CareerPathTablePageViewModel
    Public Property 期初ステージ As Integer?
    Public Property 期初ステージタイトル As String

    Public Property キャリアパス As CareerPathTableViewModel

    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property キャリアパスタイトル As String
    Public Property CareerPathDisplayOrder As CareerPathDisplayOrderViewModel
End Class

Public Class CareerPathTableViewModel
    Public Property キャリアパス名 As String
    Public Property キャリアパスId As Integer
    Public Property キャリアパスコード As Integer
    Public Property 年度 As Integer
    Public Property 評価回数 As Integer
    Public Property 最大コンピテンシー数 As Integer
    Public Property 表示設定 As CareerPathDisplayViewModel
    Public Property 評価設定 As CareerPathEvaluationViewModel
    Public Property 会計設定 As CareerPathPaymentViewModel
    Public Property 評価期間設定 As CareerPathPeriodViewModel
    Public Property グレード設定 As CareerPathGradeViewModel
    Public Property ステージ一覧 As List(Of CareerPathTableStageViewModel)
End Class

Public Class CareerPathTableStageViewModel
    Public Property ステージコード As Integer
    Public Property ステージタイトル As String
    Public Property ステージ名 As String
    <DisplayName("役割・責任")>
    Public Property 役割_責任 As String
    Public Property 理念共感 As String
    Public Property 求める成果 As String
    <DisplayName("具体的なスキル例")>
    Public Property 業務 As String
    Public Property 想定年齢 As String
    Public Property 組織での格付 As String
    Public Property 標準期間 As String
    Public Property 年収レンジ As String
    Public Property 年収備考 As String
    Public Property プレマネ比 As String
    Public Property ステージを卒業する状態 As String

    Public Property 拡張1 As String
    Public Property 拡張2 As String
    Public Property 拡張3 As String
    Public Property 拡張4 As String
    Public Property 拡張5 As String

    Public Property 設定コンピテンシー数 As Integer
    Public Property コンピテンシー一覧 As List(Of CareerPathStageCompetencyViewModel)
    Public Property ウエイト As CareerPathStageWeightViewModel
    Public Property ウエイト合計 As Integer
End Class

