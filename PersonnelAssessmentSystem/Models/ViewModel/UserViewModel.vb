Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class UserNameViewModel
    Public Property UserSEQ As Integer
    <DisplayName("ログインユーザ名")>
    <StringLength(50)>
    Public Property UserName As String
End Class

Public Class EmailAddressViewModel
    Public Property UserSEQ As Integer
    <DisplayName("メールアドレス")>
    <StringLength(256)>
    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    <Required>
    Public Property Email As String
End Class
