Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class PositionViewModel
    Public Property list As IEnumerable(Of PositionDetailViewModel)
End Class

Public Class PositionDetailViewModel
    Public Property Id As Integer
    <DisplayFormat(DataFormatString:="{0:0000}")>
    Public Property 役職コード As Integer
    <StringLength(40)>
    Public Property 役職名称 As String
End Class