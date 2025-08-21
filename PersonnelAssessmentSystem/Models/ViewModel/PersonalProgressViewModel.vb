Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class PersonalProgressPageViewModel
    Public Property キャリアパス一覧 As New List(Of SelectListItem)
    Public Property 年度一覧 As New List(Of SelectListItem)
    Public Property Year As Integer
    Public Property CareerPathId As Integer
    Public Property Exists As Boolean
    Public Property UserSEQ As Integer
    Public Property Progress As New PersonalProgressViewModel
    Public Property ListProgress As New List(Of PersonalProgressViewModel)
    Public Property SortFields As New List(Of String)
    Public Property SortOrders As New List(Of String)
    Public Property FilterModel As New FilterColumnModel
    Public ReadOnly Property IsReviewer As Boolean
        Get
            Return ListProgress.Exists(Function(x) x.IsReviewer)
        End Get
    End Property
End Class


Public Class PersonalProgressViewModel
    Public Property キャリアパスタイトル As String
    Public Property CareerPathId As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property UserSEQ As Integer
    Public Property Year As Integer

    Public Property ランク As Integer?
    Public Property ステージ名 As String

    Public Property 目標管理_上期進捗 As Integer
    Public Property 目標管理_下期進捗 As Integer
    Public Property コンピテンシー進捗 As Integer
    Public Property コアバリュー進捗 As Integer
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
    Public Property コアバリュー_1次差戻 As Boolean
    Public Property コアバリュー_2次差戻 As Boolean

    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer
    Public Property 個人ランク表示フラグ As Boolean = True
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 社員番号 As String
    Public Property 氏名 As String
    Public Property 役職 As String
    Public Property 所属部署 As String
    Public Property 目標管理_上期評価公開 As Boolean
    Public Property 目標管理_下期評価公開 As Boolean
    Public Property コンピテンシー評価公開 As Boolean
    Public Property コアバリュー評価公開 As Boolean
    Public Property OrderDisplaySheet As String
    Public Property CompetencyEvaluateDeadline As String
    Public Property TargetFirstEvaluateDeadline As String
    Public Property TargetSecondEvaluateDeadline As String
    Public Property TargetFirstDeadline As String
    Public Property TargetSecondDeadline As String
    Public Property 一次評価者SEQ As Integer?
    Public Property 二次評価者SEQ As Integer?
    Public Property IsReviewer As Boolean
    Public Property IsManagement As Boolean
    Public Property IsEvaluation As Boolean
    Public Property IsSheetValue As Boolean
End Class

Public Class FilterColumnModel
    <DisplayName("氏名")>
    Public Property 氏名 As String
    <DisplayName("部門")>
    Public Property 部署 As String
    <DisplayName("役職")>
    Public Property 役職 As String
    <DisplayName("シート")>
    Public Property シート As String
    <DisplayName("進捗")>
    Public Property 進捗 As String
    Public ReadOnly Property FilterCondition As String
        Get
            Dim filterDictionary As New Dictionary(Of String, String)()

            Dim properties As Reflection.PropertyInfo() = Me.GetType().GetProperties()

            For Each prop In properties
                Dim displayNameAttr As DisplayNameAttribute = CType(Attribute.GetCustomAttribute(prop, GetType(DisplayNameAttribute)), DisplayNameAttribute)

                If displayNameAttr IsNot Nothing Then
                    Dim displayName As String = displayNameAttr.DisplayName
                    Dim value As Object = prop.GetValue(Me)

                    If value IsNot Nothing AndAlso Not String.IsNullOrEmpty(value.ToString()) Then
                        filterDictionary.Add(displayName, value.ToString())
                    End If
                End If
            Next

            Dim filterValues As List(Of String) = filterDictionary.
                                                  Select(Function(x) $"{x.Key}: {x.Value}").
                                                  ToList()

            If filterValues.Count = 0 Then
                filterValues.Add("未設定")
            End If

            Return String.Join(",　", filterValues)
        End Get
    End Property
End Class