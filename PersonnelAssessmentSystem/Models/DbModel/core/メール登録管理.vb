Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class メール登録管理
    <Key>
    <StringLength(32)>
    Public Property ページ識別子 As String

    <StringLength(100)>
    Public Property メールアドレス As String

    <Index("IX_AuthKey", IsUnique:=True)>
    <StringLength(10)>
    Public Property 認証キー As String
End Class
