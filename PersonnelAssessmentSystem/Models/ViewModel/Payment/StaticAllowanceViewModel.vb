Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class StaticAllowancePageViewModel
    Public Property Allowance As StaticAllowanceViewModel

    ' 表示
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property キャリアパスタイトル As String
End Class

Public Class StaticAllowanceViewModel
    Public Property Id As Integer
    Public Property CareerPathId As Integer
    Public Property コード As Integer

    Public Property 年度 As Integer

    <StringLength(20)>
    Public Property 固定手当名 As String

    <RegularExpression(MessageValidation.Regex_Figure_W_C, ErrorMessage:=MessageValidation.Figure)>
    Public Property 手当金額 As Integer
End Class

