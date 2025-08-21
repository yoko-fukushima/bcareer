Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class お知らせ管理
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    Public Property 事業所SEQ As Integer

    Public Property 年度 As Integer

    Public Property お知らせ日時 As Date

    Public Property 通知対象ユーザーSEQ As Integer?

    Public Property 通知作成ユーザーSEQ As Integer?

    Public Property 評価対象ユーザーSEQ As Integer?

    Public Property 一次評価者SEQ As Integer?

    Public Property 二次評価者SEQ As Integer?

    Public Property 確認済みフラグ As Boolean

    Public Property 手続き種別 As String

    <StringLength(800)>
    Public Property コメント As String

    ' 評価開始通知に利用する
    Public Property CareerPathId As Integer?

    ' 差戻に利用する
    Public Property 進捗コード As Integer
    ' - 差戻している場合でも削除できるように外部キーには設定しない
    Public Property AssessmentEmployeeId As Integer?
    Public Property Half As Integer?

    Public Property ReadFlg As Boolean

End Class

