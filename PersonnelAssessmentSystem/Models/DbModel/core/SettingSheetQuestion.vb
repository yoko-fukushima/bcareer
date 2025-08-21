Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SettingSheetQuestion
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Required>
    <StringLength(1000)>
    Public Property 質問内容 As String

    <StringLength(100)>
    Public Property メンタ一 As String

    <Required>
    <Index("IX_No_CorpSEQ", 1, IsUnique:=True)>
    Public Property No As Integer

    <Index("IX_No_CorpSEQ", 2, IsUnique:=True)>
    Public Property CorpSEQ As Integer

End Class
