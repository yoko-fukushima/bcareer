Imports System.ComponentModel.DataAnnotations

Public Class RegistEmailViewModel
    <Required>
    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    Public Property メールアドレス() As String

    <Required>
    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    <Display(Name:="メールアドレス(確認用)")>
    <Compare("メールアドレス", ErrorMessage:="メールアドレスと値が一致しません。")>
    Public Property メールアドレス確認() As String
End Class