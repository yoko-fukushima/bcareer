Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class MasterCompetenciesViewModel
    Public Property コンピテンシー一覧 As List(Of MasterCompetencyViewModel)
End Class

Public Class MasterCompetencyViewModel
    Public Property Id As Integer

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
