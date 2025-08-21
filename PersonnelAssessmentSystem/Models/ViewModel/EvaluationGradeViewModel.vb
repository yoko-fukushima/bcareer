Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class EvaluationGradeAllViewModel
    Public Property CareerPathId As Integer
    Public Property 目標上期 As EvaluationScoreGradesViewModel
    Public Property 目標下期 As EvaluationScoreGradesViewModel
    Public Property コンピテンシー As EvaluationScoreGradesViewModel
    Public Property コンピテンシートータル As EvaluationScoreGradesViewModel
    Public Property コアバリュー As EvaluationScoreGradesViewModel
    Public Property 総合 As EvaluationGradesViewModel
    Public Property 総合ステージ As EvaluationGradeTotalViewModel
End Class

Public Class EvaluationGradesViewModel
    Public Property CareerPathId As Integer
    Public Property Grades As List(Of EvaluationGradeViewModel)
End Class

Public Class EvaluationGradeViewModel
    Public Property No As Integer
    Public Property 名前 As String
    Public Property 下限点数 As Decimal
End Class

Public Class EvaluationScoreGradesViewModel
    Public Property CareerPathId As Integer
    Public Property Grades As List(Of EvaluationScoreGradeViewModel)
End Class

Public Class EvaluationScoreGradeViewModel
    Public Property No As Integer
    Public Property 名前 As String
    Public Property 下限点数 As Decimal
    Public Property 点数 As Decimal
    Public Property 定義 As String
End Class

Public Class EvaluationGradeTotalViewModel
    Public Property CareerPathId As Integer
    Public Property グレード一覧 As List(Of EvaluationGradeTotalGradeViewModel)
End Class

Public Class EvaluationGradeTotalGradeViewModel
    Public Property No As Integer
    Public Property グレード名 As String
    Public Property ステージ一覧 As List(Of EvaluationGradeTotalStageViewModel)
End Class

Public Class EvaluationGradeTotalStageViewModel
    Public Property ステージコード As Integer
    Public Property 加算ランク As Integer
End Class

Public Class EvaluationScoreGradesForCompetencyViewModel
    Public Property CareerPathId As Integer
    Public Property Grades As List(Of EvaluationScoreGradeViewModel)
    Public Property GradesTotal As List(Of EvaluationScoreGradeViewModel)
End Class


