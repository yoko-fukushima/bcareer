Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class キャリアパスステージ
    <Key>
    <Column(Order:=0)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property キャリアパスId As Integer

    <Key>
    <Column(Order:=1)>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property ステージコード As Integer

    <StringLength(60)>
    Public Property ステージ名 As String

    <StringLength(15)>
    Public Property ステージタイトル As String

    <StringLength(800)>
    Public Property 役割_責任 As String

    <StringLength(400)>
    Public Property 理念共感 As String

    <StringLength(400)>
    Public Property 求める成果 As String

    <StringLength(800)>
    Public Property 業務 As String

    <StringLength(10)>
    Public Property 想定年齢下限 As String

    <StringLength(10)>
    Public Property 想定年齢上限 As String

    Public Property 役職Id As Integer?

    <StringLength(10)>
    Public Property 期間下限 As String

    <StringLength(10)>
    Public Property 期間上限 As String

    <StringLength(10)>
    Public Property 年収レンジ下限 As String

    <StringLength(10)>
    Public Property 年収レンジ上限 As String

    <StringLength(60)>
    Public Property 年収備考 As String

    Public Property プレマネ比_プレ As Integer

    Public Property プレマネ比_マネ As Integer

    <StringLength(400)>
    Public Property ステージを卒業する状態 As String

    <StringLength(800)>
    Public Property 拡張1 As String

    <StringLength(800)>
    Public Property 拡張2 As String

    <StringLength(800)>
    Public Property 拡張3 As String

    <StringLength(800)>
    Public Property 拡張4 As String

    <StringLength(800)>
    Public Property 拡張5 As String

    ' ウェイト設定
    Public Property 個人目標_上期_ウェイト As Integer
    Public Property 個人目標_下期_ウェイト As Integer
    Public Property コンピテンシー_ウェイト As Integer
    Public Property コアバリュー_ウェイト As Integer

    <ForeignKey("役職Id")>
    Public Property 外部キー_役職Id As 会社役職

    <ForeignKey("キャリアパスId")>
    Public Property 外部キー_キャリアパスId As キャリアパス
End Class
