Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class CompaniesViewModel
    Public Property 会社一覧 As List(Of CompanyViewModel)
End Class

Public Class CompanyViewModel

    Public Property corpSEQ As Integer

    Public Property 会社名称 As String

    Public Property 会社名称カナ As String

    Public Property 郵便番号 As String

    Public Property 住所 As String

    Public Property 住所フリガナ As String

    Public Property 電話番号 As String

    Public Property FAX番号 As String

    Public Property 代表者職名 As String

    Public Property 代表者氏名 As String

    Public Property 代表者氏名フリガナ As String

    Public Property 代表者メールアドレス As String

    Public Property 登録人数 As Integer?

    Public Property 契約プラン As Integer
    Public Property 備考1 As String
    Public Property 備考2 As String
    Public Property 個人ランク表示フラグ As Boolean = True
    Public Property 契約プラン一覧 As List(Of SelectListItem)
End Class