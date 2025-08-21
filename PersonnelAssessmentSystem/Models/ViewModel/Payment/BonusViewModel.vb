Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class BonusPageViewModel
    Public Property Bonus As BonusViewModel

    ' 表示
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property キャリアパスタイトル As String
End Class

Public Class BonusViewModel
    Public Property Id As Integer
    Public Property CareerPathId As Integer
    Public Property コード As Integer

    Public Property 年度 As Integer

    <StringLength(20)>
    Public Property 賞与体系名 As String

    Public Property ステージ数 As Integer
    Public Property ステージ一覧 As List(Of BonusStageViewModel)

    Public Property グレード一覧 As List(Of String)
End Class

Public Class BonusStageViewModel
    Public Property ステージタイトル As String
    Public Property ステージコード As Integer

    <RegularExpression(MessageValidation.Regex_Figure_W_C, ErrorMessage:=MessageValidation.Figure)>
    Public Property 賞与金額基準 As Integer

    Public Property グレード一覧 As List(Of BonusStageGradeViewModel)
End Class


Public Class BonusStageGradeViewModel
    Public Property グレードNo As Integer

    <RegularExpression(MessageValidation.Regex_Figure_Decimal_W_C, ErrorMessage:=MessageValidation.Figure_Decimal)>
    Public Property 係数 As Decimal
End Class