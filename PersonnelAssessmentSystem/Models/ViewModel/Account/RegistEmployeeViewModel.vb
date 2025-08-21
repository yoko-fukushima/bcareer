Imports System.ComponentModel.DataAnnotations

Public Class RegistEmployeeViewModel
    <Required>
    Public Property 認証キー As String

    <Required>
    <DataType(DataType.Password)>
    <StringLength(100, ErrorMessage:="{0} の長さは {2} 文字以上である必要があります。", MinimumLength:=8)>
    Public Property パスワード As String

    <Required>
    <DataType(DataType.Password)>
    <Compare("パスワード", ErrorMessage:="パスワードと確認のパスワードが一致しません。")>
    Public Property パスワード確認 As String
End Class
