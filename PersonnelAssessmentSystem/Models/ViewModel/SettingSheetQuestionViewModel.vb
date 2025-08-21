Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations.Schema

Public Class SettingSheetQuestionViewModel
    Public Property ListQuestion As New List(Of SettingSheetQuestionListViewModel)

    Public Property Id As Integer
    <Required>
    <StringLength(1000)>
    Public Property 質問内容 As String

    <StringLength(1000)>
    Public Property メンタ一 As String

    Public Property No As Integer
    Public Property CorpSEQ As Integer
    Public Property DateFrom As String
    Public Property DateTo As String
End Class

Public Class SettingSheetQuestionListViewModel
    Public Property チェック As Boolean
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    <Key>
    <Required>
    Public Property Id As Integer
    <Required>
    <StringLength(1000)>
    Public Property 質問内容 As String

    <StringLength(1000)>
    Public Property メンタ一 As String

    <Required>
    <Index("IX_No", IsUnique:=True)>
    Public Property No As Integer
    Public Property CorpSEQ As Integer
    Public Property DateFrom As String
    Public Property DateTo As String

End Class

