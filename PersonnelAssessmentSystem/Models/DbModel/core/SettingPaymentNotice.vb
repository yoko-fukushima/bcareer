Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class SettingPaymentNotice

    <Key, Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property CorpId As Integer

    <Key, Column(Order:=2)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property CareerPathId As Integer

    <Key, Column(Order:=3)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property SequenceId As Integer

    <Key, Column(Order:=4)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    <Required>
    <StringLength(1)>
    Public Property BenefitType As String

    <Key, Column(Order:=5)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    <Required>
    <StringLength(1)>
    Public Property NoticeType As String

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer
End Class
