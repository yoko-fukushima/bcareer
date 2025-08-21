Imports System.ComponentModel.DataAnnotations

Public Class ContactSendMailViewModel
    <Required>
    <StringLength(50)>
    Public Property 会社名 As String

    <Required>
    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    Public Property メールアドレス As String

    <Required>
    <StringLength(50)>
    Public Property お名前 As String

    <DataType(DataType.PhoneNumber)>
    <StringLength(13, ErrorMessage:=MessageValidation.Phone)>
    <RegularExpression(MessageValidation.Regex_Phone, ErrorMessage:=MessageValidation.Phone)>
    Public Property お電話番号 As String

    <Required>
    <StringLength(1000)>
    Public Property お問い合わせ内容 As String
End Class
