Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class CoreValueEvaluatorSheetViewModel
    Public Property 評価者一覧 As List(Of CoreValueEvaluatorViewModel)

    ' 表示データ
    Public Property ReviewerId As Integer
    Public Property 年度一覧 As List(Of SelectListItem)
    Public Property Year As Integer
    Public Property コアバリュー As EvaluationScoreGradesViewModel
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer?
    Public Property CareerPathName As String
    Public Property ListCoreValueSheet As List(Of CoreValueEvaluationSheetViewModel)
    Public Property ListAnnualEvaluationPersonal As List(Of 年度評価個人設定)
    Public Property Status As Integer?
    Public Property StatusOptions As List(Of SelectListItem) = New List(Of SelectListItem) From
        {
            New SelectListItem With {.Text = "全て", .Value = 07},
            New SelectListItem With {.Text = "評価済み", .Value = 06},
            New SelectListItem With {.Text = "評価未実施", .Value = 05}
    }
    Public Property rated As List(Of Integer)
End Class

Public Enum CoreValueEvaluatorButtonType
    Create
    Edit
End Enum

Public Class CoreValueEvaluatorViewModel
    Public Property CoreValueId As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property 評価者名 As String
    Public Property キャリアパス名 As String
    Public Property ButtonType As CoreValueEvaluatorButtonType
    Public Property IsChecked As Boolean
    Public Property Reviewed As Boolean
End Class

