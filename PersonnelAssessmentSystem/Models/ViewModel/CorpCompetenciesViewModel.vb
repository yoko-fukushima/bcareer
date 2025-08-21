Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class CorpCompetenciesViewModel
    Public Property コンピテンシー一覧 As List(Of CorpCompetencyViewModel)

    ' 表示設定
    Public Property Year As Integer
    Public Property EvaluationCount As Integer
    Public Property YearEvaluationCount As String
    Public Property 年度回数一覧 As List(Of SelectListItem)
End Class

Public Class CorpCompetencyViewModel
    Public Property Id As Integer

    Public Property CorpSEQ As Integer

    <DisplayName("年度")>
    Public Property Year As Integer

    <DisplayName("評価回数")>
    Public Property EvaluationCount As Integer

    <DisplayName("コード")>
    Public Property Code As Integer?

    <DisplayName("項目名")>
    <StringLength(56)>
    Public Property コンピテンシー項目名 As String

    <DisplayName("定義")>
    <StringLengthBytes(600)>
    Public Property コンピテンシー定義 As String

    <StringLengthBytes(400)>
    Public Property 理想的な行動1 As String

    <StringLengthBytes(400)>
    Public Property 理想的な行動2 As String

    <StringLengthBytes(400)>
    Public Property 理想的な行動3 As String

    <StringLengthBytes(400)>
    Public Property 理想的な行動4 As String

    <StringLengthBytes(400)>
    Public Property 理想的な行動5 As String
End Class

