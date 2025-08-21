Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class キャリアパスボーナス計算
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property キャリアパスId As Integer

    Public Property 賞与Id As Integer?

    Public Property 評価別で月数を設定 As Boolean

    Public Property SS As Decimal?

    Public Property S As Decimal?

    Public Property A As Decimal?

    Public Property B As Decimal?

    Public Property C As Decimal?

    Public Property 連動手当を含める As Boolean

End Class

