Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class CareerPathDisplayOrder
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property キャリアパスId As Integer

    Public Property 役割責任 As Integer?

    Public Property 理念共感 As Integer?

    Public Property 業務 As Integer?

    Public Property 求める成果 As Integer?

    Public Property コンピテンシー As Integer?

    Public Property ステージを卒業する状態 As Integer?

    Public Property 組織での格付 As Integer?

    Public Property 習得標準期間 As Integer?

    Public Property 想定年齢 As Integer?

    Public Property プレマネバランス As Integer?

    Public Property 年収 As Integer?

    Public Property 拡張1 As Integer?

    Public Property 拡張2 As Integer?

    Public Property 拡張3 As Integer?

    Public Property 拡張4 As Integer?

    Public Property 拡張5 As Integer?
    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer
End Class
