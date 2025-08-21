Imports System.ComponentModel.DataAnnotations

Public Class LoginViewModel
    <Required>
    <Display(Name:="ユーザID")>
    Public Property UserName As String

    <Required>
    <DataType(DataType.Password)>
    <Display(Name:="パスワード")>
    Public Property Password As String

    <Display(Name:="このアカウントを記憶する")>
    Public Property RememberMe As Boolean
End Class