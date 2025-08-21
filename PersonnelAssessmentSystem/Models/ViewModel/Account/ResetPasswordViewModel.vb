Imports System.ComponentModel.DataAnnotations

Public Class ResetPasswordViewModel
    <Required>
    <Display(Name:="ユーザーID")>
    Public Property Id() As String

    <Required>
    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    <Display(Name:="電子メール")>
    Public Property Email() As String

    <Required>
    <Display(Name:="パスワード")>
    <DataType(DataType.Password)>
    <StringLength(100, ErrorMessage:="{0} の長さは {2} 文字以上である必要があります。", MinimumLength:=8)>
    Public Property Password() As String

    <DataType(DataType.Password)>
    <Display(Name:="パスワードの確認入力")>
    <Compare("Password", ErrorMessage:="パスワードと確認のパスワードが一致しません。")>
    Public Property ConfirmPassword() As String

    Public Property Code() As String
End Class