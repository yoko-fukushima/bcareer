Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class EvaluationResultBonusPDFViewModel
    Public Property 年度 As Integer
    Public Property ユーザ名 As String
    Public Property 会社名 As String
    Public Property 代表者職名 As String
    Public Property 代表者氏名 As String

    Public Property 目標管理_上期_自己評価 As String
    Public Property 目標管理_上期_上長評価 As String
    Public Property 目標管理_上期_最終評価 As String

    Public Property ステージタイトル As String
    Public Property ステージタイトル_備考 As String

    Public Property 賞与 As Integer
    Public Property 賞与_備考 As String
End Class

Public Class EvaluationResultBonus2TimesPDFViewModel
    Public Property 年度 As Integer
    Public Property ユーザ名 As String
    Public Property 会社名 As String
    Public Property 代表者職名 As String
    Public Property 代表者氏名 As String

    Public Property 目標管理_上期_自己評価 As String
    Public Property 目標管理_上期_上長評価 As String
    Public Property 目標管理_上期_最終評価 As String

    Public Property 目標管理_下期_自己評価 As String
    Public Property 目標管理_下期_上長評価 As String
    Public Property 目標管理_下期_最終評価 As String

    Public Property ステージタイトル As String
    Public Property ステージタイトル_備考 As String

    Public Property 賞与 As Integer
    Public Property 賞与_備考 As String
End Class

Public Class EvaluationResultSalaryPDFViewModel
    Public Property 年度 As Integer
    Public Property ユーザ名 As String
    Public Property 会社名 As String
    Public Property 代表者職名 As String
    Public Property 代表者氏名 As String

    Public Property コンピテンシー_自己評価 As String
    Public Property コンピテンシー_上長評価 As String
    Public Property コンピテンシー_最終評価 As String
    Public Property コアバリュー_自己評価 As String
    Public Property コアバリュー_最終評価 As String
    Public Property 目標管理_上期_自己評価 As String
    Public Property 目標管理_上期_上長評価 As String
    Public Property 目標管理_上期_最終評価 As String
    Public Property 目標管理_下期_自己評価 As String
    Public Property 目標管理_下期_上長評価 As String
    Public Property 目標管理_下期_最終評価 As String
    Public Property 総合評価 As String

    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer

    Public Property ステージタイトル As String
    Public Property ステージタイトル_備考 As String

    Public Property 基本給 As Integer
    Public Property 基本給_備考 As String
    Public Property 評価後基本給 As Integer
    Public Property 評価後基本給_備考 As String
    Public Property 賞与 As Integer
    Public Property 賞与_備考 As String
End Class

Public Class EvaluationResultSalary2TimesPDFViewModel
    Public Property 年度 As Integer
    Public Property ユーザ名 As String
    Public Property 会社名 As String
    Public Property 代表者職名 As String
    Public Property 代表者氏名 As String

    Public Property コンピテンシー_自己評価1 As String
    Public Property コンピテンシー_上長評価1 As String
    Public Property コンピテンシー_最終評価1 As String
    Public Property コアバリュー_自己評価1 As String
    Public Property コアバリュー_最終評価1 As String
    Public Property 目標管理_上期_自己評価1 As String
    Public Property 目標管理_上期_上長評価1 As String
    Public Property 目標管理_上期_最終評価1 As String
    Public Property 目標管理_下期_自己評価1 As String
    Public Property 目標管理_下期_上長評価1 As String
    Public Property 目標管理_下期_最終評価1 As String

    Public Property コンピテンシー_自己評価2 As String
    Public Property コンピテンシー_上長評価2 As String
    Public Property コンピテンシー_最終評価2 As String
    Public Property コアバリュー_自己評価2 As String
    Public Property コアバリュー_最終評価2 As String
    Public Property 目標管理_上期_自己評価2 As String
    Public Property 目標管理_上期_上長評価2 As String
    Public Property 目標管理_上期_最終評価2 As String
    Public Property 目標管理_下期_自己評価2 As String
    Public Property 目標管理_下期_上長評価2 As String
    Public Property 目標管理_下期_最終評価2 As String

    Public Property 総合評価 As String

    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer

    Public Property ステージタイトル As String
    Public Property ステージタイトル_備考 As String

    Public Property 基本給 As Integer
    Public Property 基本給_備考 As String
    Public Property 評価後基本給 As Integer
    Public Property 評価後基本給_備考 As String
    Public Property 賞与 As Integer
    Public Property 賞与_備考 As String
End Class


