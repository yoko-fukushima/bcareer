Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class SectionViewModel
    Public Property list As IEnumerable(Of SectionDetailViewModel)
End Class

Public Class SectionDetailViewModel
    Public Property Id As Integer

    <DisplayFormat(DataFormatString:="{0:0000}")>
    Public Property 部署コード As Integer

    <StringLength(20)>
    Public Property 部署名称 As String

    <StringLength(2)>
    Public Property 部署レベル As String

    <DisplayName("親部署コード")>
    Public Property 親部署Id01 As Integer?

    <DisplayName("親部署コード")>
    Public Property 親部署Id02 As Integer?

    Public Property 親部署 As String

    <DisplayName("所属長1(評価者1)")>
    Public Property 所属長SEQ1 As Integer?

    <DisplayName("所属長2(評価者2)")>
    Public Property 所属長SEQ2 As Integer?

    <DisplayName("所属長")>
    Public Property 所属長1_評価者1 As String

    <DisplayName("所属長")>
    Public Property 所属長2_評価者2 As String

    Public Property 部署レベル一覧 As List(Of SelectListItem)
    Public Property 親部署コード一覧01 As List(Of SelectListItem)
    Public Property 親部署コード一覧02 As List(Of SelectListItem)
    Public Property 所属長一覧 As List(Of SelectListItem)
End Class