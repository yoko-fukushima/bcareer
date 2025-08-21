Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class CareerPathEvaluationPageViewModel
    ' キャリアパス選択
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer

    ' タイトル
    Public Property キャリアパスタイトル As String

    ' 評価設定
    Public Property 目標達成基準数一覧 As List(Of SelectListItem)
    Public Property 目標管理評価回数一覧 As List(Of SelectListItem)
    Public Property 評価設定 As CareerPathEvaluationViewModel
End Class

Public Class CareerPathPeriodPageViewModel
    ' キャリアパス選択
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property 総合評価回数 As Integer
    Public Property 生年月日 As DateTime
    Public Property 目標管理評価回数 As Integer
    Public Property 評価回数設定 As Integer
    ' タイトル
    Public Property キャリアパスタイトル As String

    ' 評価期間設定
    Public Property 評価回数一覧 As List(Of SelectListItem)
    Public Property 評価期間設定 As CareerPathPeriodViewModel
    Public Property CareerPathDeadline As CareerPathDeadlinePageViewModel
End Class

Public Class CareerPathDeadlinePageViewModel
    Public Property 月一覧 As List(Of SelectListItem)
    Public Property 通知時刻 As List(Of SelectListItem)

    Public Property Details As New List(Of CareerPathDeadlineViewModel)

    <DisplayName("1週間前")>
    Public Property Remind1Week As Boolean
    <DisplayName("3日前")>
    Public Property Remind3Day As Boolean
    <DisplayName("1日前")>
    Public Property Remind1Day As Boolean
    <DisplayName("当日")>
    Public Property RemindToday As Boolean
    <DisplayName("通知時刻")>
    Public Property NoticeTime As TimeSpan
End Class

Public Class CareerPathDeadlineViewModel
    Public Property CareerPathId As Integer
    <DisplayName("総合評価回数")>
    Public Property EvaluatingGoals As Integer
    '期
    Public Property Half As Integer
    '評価開始月
    Public Property StartMonth As Integer
    '評価終了月
    Public Property EndMonth As Integer
    '目標管理　提出納期
    Public Property TargetDeadline As Date?
    '目標管理　自己評価　提出納期
    Public Property TargetEvaluationDeadline As Date?
    ' コアバリュー　　コンピテンシー　　自己評価　提出納期
    Public Property CmpCoreEvaluationDeadline As Date?
End Class

Public Class CareerPathGradePageViewModel
    ' キャリアパス選択
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer

    ' タイトル
    Public Property キャリアパスタイトル As String

    ' グレード設定
    Public Property グレード設定 As CareerPathGradeViewModel
    Public Property グレード一覧 As GradeAllViewModel
    Public Property 評価グレード一覧 As EvaluationGradeAllViewModel
    Public Property グレード数一覧 As List(Of SelectListItem)
    Public Property ステージ名一覧 As List(Of String)
    Public Property 評価対象 As CareerPathEvaluationTargetViewModel

End Class

Public Class CareerPathPaymentPageViewModel
    ' キャリアパス選択
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer

    ' タイトル
    Public Property キャリアパスタイトル As String

    ' 会計設定
    Public Property 会計設定 As CareerPathPaymentViewModel

    Public Property 賞与一覧 As List(Of SelectListItem)
    Public Property 賞与Id As Integer?
    Public Property 評価別で月数を設定 As Boolean
    Public Property SS As Decimal?
    Public Property S As Decimal?
    Public Property A As Decimal?
    Public Property B As Decimal?
    Public Property C As Decimal?
    Public Property 連動手当を含める As Boolean
    Public Property ListFixedAllowance As List(Of StaticAllowanceCheckboxViewModel)
End Class
