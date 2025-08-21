Imports System.ComponentModel.DataAnnotations

Public Class ForgotPasswordViewModel
    <Required>
    <Display(Name:="ユーザーID")>
    Public Property Id() As String

    <Required>
    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    <Display(Name:="電子メール")>
    Public Property Email() As String
End Class