Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class DynamicAllowancePageViewModel
    Public Property Allowance As DynamicAllowanceViewModel

    ' 表示
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property キャリアパスタイトル As String
End Class

Public Class DynamicAllowanceViewModel
    Public Property Id As Integer
    Public Property CareerPathId As Integer
    Public Property コード As Integer
    Public Property 年度 As Integer

    <StringLength(40)>
    Public Property 連動手当名 As String

    <RegularExpression(MessageValidation.Regex_Figure_Decimal_W_2C, ErrorMessage:="数字を入力してください。小数点は2桁まで指定できます。")>
    Public Property 労働基準時間 As Decimal

    <RegularExpression(MessageValidation.Regex_Figure_Decimal_W_2C, ErrorMessage:="数字を入力してください。小数点は2桁まで指定できます。")>
    Public Property 時間外労働時間 As Decimal

    <RegularExpression(MessageValidation.Regex_Figure_Decimal_W_2C, ErrorMessage:="数字を入力してください。小数点は2桁まで指定できます。")>
    Public Property 時間外労働時間2 As Decimal

    <RegularExpression(MessageValidation.Regex_Figure_Decimal_W_2C, ErrorMessage:="数字を入力してください。小数点は2桁まで指定できます。")>
    Public Property 割増率 As Decimal

    <RegularExpression(MessageValidation.Regex_Figure_Decimal_W_2C, ErrorMessage:="数字を入力してください。小数点は2桁まで指定できます。")>
    Public Property 割増率2 As Decimal
End Class

