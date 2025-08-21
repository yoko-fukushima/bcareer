Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class CoreValueGoalSheetViewModel
    Public Property Id As Integer

    Public Property 事業所SEQ As Integer

    Public Property コアバリュー目標一覧 As List(Of CoreValueGoalViewModel)

    ' 表示設定
    Public Property 年度 As Integer
    Public Property 評価回数 As Integer
    Public Property YearEvaluationCount As String
    Public Property 年度回数一覧 As List(Of SelectListItem)
End Class

Public Class CoreValueGoalViewModel
    Public Property コアバリュー目標Id As Integer

    Public Property コアバリューNo As Integer

    <StringLengthBytes(100)>
    Public Property タイトル As String

    <StringLengthBytes(1000)>
    Public Property 説明 As String
End Class


