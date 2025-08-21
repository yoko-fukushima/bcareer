Imports System.ComponentModel.DataAnnotations

Public Class ForgotViewModel
    <Required>
    <Display(Name:="電子メール")>
    Public Property Email As String
End Class