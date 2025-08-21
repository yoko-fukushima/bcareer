Imports System.ComponentModel.DataAnnotations

Public Class RegistAdminViewModel
    <Required>
    Public Property メールアドレス() As String

    <Required>
    Public Property ページ識別子 As String

    <Required>
    Public Property 認証キー() As String

    <Required>
    <RegularExpression("[a-zA-Z0-9]+", ErrorMessage:="半角英数字のみ入力できます。")>
    Public Property ユーザID() As String

    <Required>
    <StringLength(100, ErrorMessage:="{0} の長さは {2} 文字以上である必要があります。", MinimumLength:=8)>
    <DataType(DataType.Password)>
    Public Property パスワード As String

    <Required>
    <DataType(DataType.Password)>
    <Compare("パスワード", ErrorMessage:="パスワードと確認のパスワードが一致しません。")>
    Public Property パスワード確認 As String

    <Required>
    <StringLength(20)>
    Public Property 姓() As String

    <Required>
    <StringLength(20)>
    Public Property 名() As String

    <Required>
    <StringLength(20)>
    <RegularExpression(MessageValidation.Regex_Kana, ErrorMessage:=MessageValidation.Kana)>
    Public Property 姓カナ() As String

    <Required>
    <StringLength(20)>
    <RegularExpression(MessageValidation.Regex_Kana, ErrorMessage:=MessageValidation.Kana)>
    Public Property 名カナ() As String

    <Required>
    Public Property 契約プラン As Integer
    Public Property 契約プラン一覧 As List(Of SelectListItem)

    <Required>
    <Display(Name:="利用規約に同意する")>
    Public Property 利用規約 As Boolean
End Class
