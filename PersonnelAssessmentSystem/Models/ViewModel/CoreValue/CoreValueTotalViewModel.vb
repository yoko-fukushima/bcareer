Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension


Public Class CoreValueTotalSheetViewModel
    ' 評価対象者
    Public Property 評価対象者名 As String
    Public Property 評価対象者SEQ As Integer

    ' 評価者一覧
    Public Property 未評価者名一覧 As List(Of String)

    ' 目標
    Public Property コアバリュー目標一覧 As List(Of CoreValueGoalViewModel)

    ' 評価
    ' - 評価対象者評価
    Public Property 評価対象者評価 As CoreValueTotalViewModel

    ' - その他評価一覧
    Public Property 評価者評価一覧 As List(Of CoreValueTotalViewModel)

    ' - 1次評価者評価
    Public Property 一次評価者評価 As CoreValueTotalFinalViewModel

    ' - 2次評価者評価
    Public Property 二次評価者評価 As CoreValueTotalFinalViewModel

    Public Property グレード一覧 As List(Of SelectListItem)

    <StringLengthBytes(1600)>
    Public Property 一次評価者コメント As String
    <StringLengthBytes(1600)>
    Public Property 二次評価者コメント As String
    Public Property 本人コメント As String

    ' 表示データ
    Public Property Status As Integer
    Public Property コアバリュー設定 As Integer
    Public Property 一次評価者評価入力 As Boolean
    Public Property 二次評価者評価入力 As Boolean
    Public Property OnlyDisplay As Boolean
    Public Property CareerPathId As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property IsShowApprove1Button As Boolean
    Public Property IsShowApprove2Button As Boolean
    Public Property IsShowRemand1Button As Boolean
    Public Property IsShowRemand2Button As Boolean
    Public Property IsShowOpenButton As Boolean
    Public Property IsShowSaveFinalGradeButton As Boolean
    Public Property IsOnlyFirstEvaluator As Boolean
    Public Property 評価公開 As Boolean
    Public Property Year As Integer
    Public Property コアバリュー As EvaluationScoreGradesViewModel
    Public Property ListTotalCriteria As List(Of String)
    Public Property Final360Evaluate As String
End Class

Public Class CoreValueTotalViewModel
    Public Property UserSEQ As Integer
    Public Property 評価者名 As String
    Public Property 評価一覧 As List(Of CoreValueTotalScoreViewModel)
    Public Property 評価済み As Boolean
    Public Property 最終評価 As String
End Class

Public Class CoreValueTotalScoreViewModel
    Public Property No As Integer
    Public Property グレード As String
End Class

Public Class CoreValueTotalFinalViewModel
    Public Property UserSEQ As Integer
    Public Property 評価者名 As String
    Public Property 評価一覧 As List(Of CoreValuelTotaFinallScoreViewModel)
    Public Property 最終評価 As String
End Class

Public Class CoreValuelTotaFinallScoreViewModel
    Public Property No As Integer
    Public Property 評価 As Integer
End Class

