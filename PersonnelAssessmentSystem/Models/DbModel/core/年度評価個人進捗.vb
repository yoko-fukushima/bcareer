Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class 年度評価個人進捗
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.None)>
    Public Property 年度評価個人設定Id As Integer

    ' 進捗
    Public Property 目標管理_上期進捗 As Integer
    Public Property 目標管理_下期進捗 As Integer
    Public Property コンピテンシー進捗 As Integer
    Public Property コアバリュー進捗 As Integer

    ' 公開フラグ
    Public Property 目標管理_上期評価公開 As Boolean
    Public Property 目標管理_下期評価公開 As Boolean
    Public Property コンピテンシー評価公開 As Boolean
    Public Property コアバリュー評価公開 As Boolean
    Public Property 総合評価公開 As Boolean

    ' 差戻
    Public Property 目標管理_上期計画_1次差戻 As Boolean
    Public Property 目標管理_上期計画_2次差戻 As Boolean
    Public Property 目標管理_上期評価_1次差戻 As Boolean
    Public Property 目標管理_上期評価_2次差戻 As Boolean
    Public Property 目標管理_下期計画_1次差戻 As Boolean
    Public Property 目標管理_下期計画_2次差戻 As Boolean
    Public Property 目標管理_下期評価_1次差戻 As Boolean
    Public Property 目標管理_下期評価_2次差戻 As Boolean
    Public Property コンピテンシー計画_1次差戻 As Boolean
    Public Property コンピテンシー計画_2次差戻 As Boolean
    Public Property コンピテンシー評価_1次差戻 As Boolean
    Public Property コンピテンシー評価_2次差戻 As Boolean
    Public Property コアバリュー評価_1次差戻 As Boolean
    Public Property コアバリュー評価_2次差戻 As Boolean

    <StringLength(800)>
    Public Property 目標管理_上期計画_1次差戻コメント As String

    <StringLength(800)>
    Public Property 目標管理_上期計画_2次差戻コメント As String

    <StringLength(800)>
    Public Property 目標管理_上期評価_1次差戻コメント As String

    <StringLength(800)>
    Public Property 目標管理_上期評価_2次差戻コメント As String

    <StringLength(800)>
    Public Property 目標管理_下期計画_1次差戻コメント As String

    <StringLength(800)>
    Public Property 目標管理_下期計画_2次差戻コメント As String

    <StringLength(800)>
    Public Property 目標管理_下期評価_1次差戻コメント As String

    <StringLength(800)>
    Public Property 目標管理_下期評価_2次差戻コメント As String

    <StringLength(800)>
    Public Property コンピテンシー計画_1次差戻コメント As String

    <StringLength(800)>
    Public Property コンピテンシー計画_2次差戻コメント As String

    <StringLength(800)>
    Public Property コンピテンシー評価_1次差戻コメント As String

    <StringLength(800)>
    Public Property コンピテンシー評価_2次差戻コメント As String

    Public Property 更新日時 As Date
    Public Property 更新者Id As Integer

    <ForeignKey("年度評価個人設定Id")>
    Public Property 外部キー_年度評価個人設定Id As 年度評価個人設定
End Class
