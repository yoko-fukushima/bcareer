Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 会社
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property 事業所SEQ As Integer

    <StringLength(3)>
    <Index("Company", IsUnique:=True)>
    Public Property 会社Id As String

    <StringLength(100)>
    Public Property 事業所名称 As String

    <StringLength(100)>
    Public Property 事業所名称フリガナ As String

    <StringLength(8)>
    Public Property 郵便番号 As String

    <StringLength(10)>
    Public Property 都道府県 As String

    <StringLength(12)>
    Public Property 都道府県フリガナ As String

    <StringLength(90)>
    Public Property 住所 As String

    <StringLength(90)>
    Public Property 住所フリガナ As String

    <StringLength(13)>
    Public Property 電話番号 As String

    <StringLength(13)>
    Public Property FAX番号 As String

    <StringLength(20)>
    Public Property 代表者職名 As String

    <StringLength(20)>
    Public Property 代表者氏名 As String

    <StringLength(40)>
    Public Property 代表者氏名フリガナ As String

    <StringLength(100)>
    Public Property 代表者メールアドレス As String

    Public Property 契約プラン As Integer

    <StringLength(1000)>
    Public Property 備考1 As String

    <StringLength(1000)>
    Public Property 備考2 As String
    Public Property 個人ランク表示フラグ As Boolean

    Public Property 管理者SEQ As Integer?

    Public Property 約款同意 As Boolean
    Public Property 約款同意日時 As Date?

    Public Property 削除フラグ As Boolean
    Public Property 削除日時 As Date?
    Public Property 削除者ID As Integer?

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("管理者SEQ")>
    Public Property 外部キー管理者SEQ As ApplicationUser
End Class
