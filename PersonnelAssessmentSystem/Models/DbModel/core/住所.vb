Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 住所
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    Public Property Code As String
    Public Property PreZipCode As String
    Public Property ZipCode As String

    Public Property Kana1 As String
    Public Property Kana2 As String
    Public Property Kana3 As String

    Public Property Address1 As String
    Public Property Address2 As String
    Public Property Address3 As String

    Public Property Flg1 As Integer
    Public Property Flg2 As Integer
    Public Property Flg3 As Integer
    Public Property Flg4 As Integer
    Public Property Flg5 As Integer
    Public Property Flg6 As Integer
End Class
