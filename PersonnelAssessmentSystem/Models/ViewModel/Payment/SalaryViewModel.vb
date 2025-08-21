Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class SalaryPageViewModel
    Public Property Salary As SalaryViewModel

    ' 表示
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property キャリアパスタイトル As String
    Public Property ListNumberOfRank As List(Of SelectListItem)
End Class

Public Class SalaryViewModel
    Public Property Id As Integer
    Public Property CareerPathId As Integer
    Public Property コード As Integer

    Public Property 年度 As Integer

    <StringLength(20)>
    Public Property 給与体系名 As String

    Public Property 給与の形式 As Integer

    Public Property ステージ数 As Integer
    Public Property ステージ一覧 As List(Of SalaryStageViewModel)
    Public Property rankMaxCount As Integer?
    Public Property 上がり幅 As Integer
End Class

Public Class SalaryStageViewModel
    Public Property ステージタイトル As String

    Public Property ステージコード As Integer

    <RegularExpression(MessageValidation.Regex_Figure_W_C, ErrorMessage:=MessageValidation.Figure)>
    Public Property ランク As Integer

    <RegularExpression(MessageValidation.Regex_Figure_W_C, ErrorMessage:=MessageValidation.Figure)>
    Public Property ピッチ As Integer
End Class
