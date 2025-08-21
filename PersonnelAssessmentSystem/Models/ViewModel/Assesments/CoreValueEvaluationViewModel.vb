Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class CoreValueEvaluationSheetViewModel
    ' 一覧
    Public Property コアバリュー一覧 As List(Of CoreValueEvaluationViewModel)
    Public Property コアバリュー最終評価一覧 As List(Of CoreValueEvaluationFinalViewModel)
    Public Property コアバリュー他者評価一覧 As List(Of CoreValueTotalViewModel)

    Public Property グレード一覧 As List(Of SelectListItem)

    ' 評価対象者
    Public Property 評価対象者SEQ As Integer
    Public Property 評価対象者名 As String

    Public Property 一次評価者SEQ As Integer
    Public Property 二次評価者SEQ As Integer
    Public Property 差戻中 As Boolean
    Public Property 評価公開 As Boolean

    <StringLengthBytes(1600)>
    Public Property 差戻コメント As String

    <StringLengthBytes(1600)>
    Public Property 二次評価者コメント As String

    <StringLengthBytes(1600)>
    Public Property 本人コメント As String

    ' 表示データ
    Public Property 年度 As Integer
    Public Property コアバリュー評価Id As Integer
    Public Property 評価済み As Boolean
    Public Property Status As Integer
    Public Property 年度評価個人設定Id As Integer
    Public Property CareerPathId As Integer
    Public Property OnlyDisplay As Boolean = False
    Public Property 評価 As String
    Public Property 最終評価 As String
    Public Property 二次評価者評価完了 As Boolean
    Public Property コアバリュー設定 As Integer
    Public Property コアバリュー As EvaluationScoreGradesViewModel
End Class

Public Class CoreValueEvaluationViewModel
    Public Property No As Integer
    Public Property コアバリュー目標 As CoreValueGoalViewModel
    Public Property 評価 As Integer
End Class

Public Class CoreValueEvaluationFinalViewModel
    Public Property コアバリューNo As Integer
    Public Property 評価No As Integer?
    Public Property 評価ランク As String
End Class

Public Class CoreValueGradeRequestModel
    Property CareerPathId As Integer
    Property Grades As List(Of CoreValueGradeModel)
End Class

Public Class CoreValueGradeModel
    Property No As Integer
End Class

Public Class CoreValueGradeScoreModel
    Property S As Decimal
End Class


