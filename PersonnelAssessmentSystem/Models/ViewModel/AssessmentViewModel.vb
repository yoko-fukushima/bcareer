Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class AssessmentViewModel
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property キャリアパスタイトル As String
    Public Property CareerPathId As Integer
    Public Property 評価回数設定 As Integer

    <Range(1900, 9999)>
    <RegularExpression(MessageValidation.Regex_Figure, ErrorMessage:=MessageValidation.Figure)>
    Public Property year As Integer

    <Range(1, 2)>
    <RegularExpression(MessageValidation.Regex_Figure, ErrorMessage:=MessageValidation.Figure)>
    Public Property evaluationCount As Integer
    Public Property 評価回数一覧 As List(Of SelectListItem)

    Public Property 総合評価一覧 As List(Of AssessmentYearViewModel)
End Class

Public Class AssessmentYearViewModel
    Public Property 年度 As Integer
    Public Property 評価回数 As Integer
    Public Property 評価回数設定 As Integer
    Public Property キャリアパス名 As String
    Public Property CareerPathId As Integer
    Public Property AssessmentId As Integer
    Public Property コード As Integer
End Class

Public Class AssessmentImportCSVViewModel

    Public Property CareerPathId As Integer
    Public Property 上期下期 As List(Of SelectListItem)
    Public Property 期 As Integer

    <FileUpload("csv", 1024 * 1000)>
    Public Property file As HttpPostedFileBase
End Class

