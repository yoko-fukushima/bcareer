Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会計シミュレーション
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    <Index("IX_PaymentSimulation", 1, IsUnique:=True)>
    Public Property キャリアパスId As Integer

    <Index("IX_PaymentSimulation", 2, IsUnique:=True)>
    Public Property シミュレーションNo As Integer

    Public Property 上期評価 As Integer

    Public Property 下期評価 As Integer

    Public Property 賞与支払い方法 As Integer

    Public Property 賞与支払い月数 As Decimal

    Public Property 更新日時 As Date

    Public Property 更新者Id As Integer

    <StringLength(40)>
    Public Property シミュレーション名 As String
End Class
