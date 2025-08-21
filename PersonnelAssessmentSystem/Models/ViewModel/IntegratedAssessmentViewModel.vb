Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class IntegratedAssessmentPageViewModel
    ' 評価
    Public Property E1 As IntegratedAssessmentViewModel
    Public Property E2 As IntegratedAssessmentViewModel
    Public Property F As AnnualIntegratedAssessmentViewModel

    ' 表示
    Public Property Is1Phase As Boolean
    Public Property IsEdit As Boolean
    Public Property 評価対象者名 As String
    Public Property UserSEQ As Integer
    Public Property Year As Integer
    Public Property 年度一覧 As List(Of SelectListItem)

    Public Property CompetenciesRank As String
    Public Property CompetenciesName As String
    Public Property CoreValueRank As String
    Public Property CoreValueName As String
    Public Property SkillMapRank As String
    Public Property SkillMapName As String
End Class

Public Class IntegratedAssessmentViewModel
    Public Property 評価公開 As Boolean

    Public Property 期初ステージ名 As String
    Public Property 期初ステージ As Integer?
    Public Property 期初ランク As Integer?

    Public Property 目標管理_上期ウエイト As Integer
    Public Property 目標管理_下期ウエイト As Integer
    Public Property コンピテンシー_ウエイト As Integer
    Public Property コアバリュー_ウエイト As Integer

    Public Property 目標管理_上期点数 As Decimal
    Public Property 目標管理_下期点数 As Decimal
    Public Property コンピテンシー_点数 As Decimal
    Public Property コアバリュー_点数 As Decimal

    Public Property 目標管理_上期ウエイト点数 As Decimal
    Public Property 目標管理_下期ウエイト点数 As Decimal
    Public Property コンピテンシー_ウエイト点数 As Decimal
    Public Property コアバリュー_ウエイト点数 As Decimal
    Public Property スキルマップ_ウエイト点数 As Decimal

    Public Property 目標管理_上期評価公開 As Boolean
    Public Property 目標管理_下期評価公開 As Boolean
    Public Property コンピテンシー評価公開 As Boolean
    Public Property コアバリュー評価公開 As Boolean
    Public Property 総合評価公開 As Boolean

    Public Property 目標管理_上期最終評価 As String
    Public Property 目標管理_下期最終評価 As String
    Public Property コンピテンシー_最終評価 As String
    Public Property コアバリュー_最終評価 As String

    Public Property 目標管理_上期最終評価_1次 As String
    Public Property 目標管理_下期最終評価_1次 As String
    Public Property コンピテンシー_最終評価_1次 As String
    Public Property 目標管理_上期最終評価_自己 As String
    Public Property 目標管理_下期最終評価_自己 As String
    Public Property コンピテンシー_最終評価_自己 As String
    Public Property コアバリュー_最終評価_自己 As String

    Public Property 総合点 As Decimal
    Public Property 総合評価 As String

    Public Property 年度 As Integer
    Public Property 評価回数 As Integer

    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer
    Public Property CareerPathId As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property UserSEQ As Integer
    Public Property 評価確定ボタン表示 As Boolean
    Public Property 評価公開ボタン As Boolean
    Public Property 個人ランク表示フラグ As Boolean = True
    Public Property AssessmentGradeModel As AssessmentGradeModel
    Public Property 評価回数設定 As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    Public Property 役職 As String
    Public Property 所属部署 As String
    Public Property Period As String
    Public Property 来期ステージ As Integer?
    Public Property 来期ランク As Integer?
    Public Property コアバリュー設定 As Integer
    Public Property 役職Id As Integer?
    Public Property 部署Id As Integer?
    Public Property IsReviewer As Boolean
End Class

Public Class AnnualIntegratedAssessmentViewModel
    Public Property 期初ステージ名 As String
    Public Property 期初ランク As Integer?

    Public Property 評価公開 As Boolean

    Public Property 目標管理_上期ウエイト点数 As Decimal
    Public Property 目標管理_上期ウエイト点数1 As Decimal
    Public Property 目標管理_上期ウエイト点数2 As Decimal
    Public Property 目標管理_下期ウエイト点数 As Decimal
    Public Property 目標管理_下期ウエイト点数1 As Decimal
    Public Property 目標管理_下期ウエイト点数2 As Decimal
    Public Property コンピテンシー_ウエイト点数 As Decimal
    Public Property コンピテンシー_ウエイト点数1 As Decimal
    Public Property コンピテンシー_ウエイト点数2 As Decimal
    Public Property コアバリュー_ウエイト点数 As Decimal
    Public Property コアバリュー_ウエイト点数1 As Decimal
    Public Property コアバリュー_ウエイト点数2 As Decimal
    Public Property スキルマップ_ウエイト点数 As Decimal

    Public Property 目標管理_上期最終評価 As String
    Public Property 目標管理_下期最終評価 As String
    Public Property コンピテンシー_最終評価 As String
    Public Property コアバリュー_最終評価 As String

    Public Property 総合点 As Decimal
    Public Property 総合点1 As Decimal
    Public Property 総合点2 As Decimal
    Public Property 総合評価 As String

    Public Property 目標管理_上期評価公開 As Boolean
    Public Property 目標管理_下期評価公開 As Boolean
    Public Property コンピテンシー評価公開 As Boolean
    Public Property コアバリュー評価公開 As Boolean

    Public Property コンピテンシー評価フラグ As Boolean
    Public Property コアバリュー評価フラグ As Boolean
    Public Property 目標達成を評価フラグ As Boolean
    Public Property 目標管理評価回数 As Integer
    Public Property 個人ランク表示フラグ As Boolean = True
    Public Property Edit As AnnualIntegratedAssessmentEditViewModel
End Class

Public Class AnnualIntegratedAssessmentEditViewModel
    <Required>
    Public Property 来期ステージ As Integer?

    <Required>
    Public Property 来期ランク As Integer?

    Public Property 来期ステージ名 As String

    Public Property ステージ一覧 As List(Of SelectListItem)
    Public Property ランク一覧 As List(Of SelectListItem)
    Public Property 評価決定者コメント As String

    Public Property 推奨来期ステージ名 As String
    Public Property 推奨来期ランク As Integer?

End Class

Public Class AllIntegratedAssessmentPageViewModel
    Public Property AllAssessment As New List(Of IntegratedAssessmentViewModel)
    Public Property Year As Integer?
    Public Property 年度一覧 As New List(Of SelectListItem)
    Public Property SortFields As New List(Of String)
    Public Property SortOrders As New List(Of String)
    <DisplayName("氏名")>
    Public Property FilterName As String
    <DisplayName("部門")>
    Public Property FilterDepart As String
    <DisplayName("役職")>
    Public Property FilterPosition As String
    <DisplayName("期")>
    Public Property FilterPeriod As String
    <DisplayName("ステージ")>
    Public Property FilterCurrentStage As String
    <DisplayName("次期ステージ")>
    Public Property FilterNextStage As String

    Public ReadOnly Property IsReviewer As Boolean
        Get
            Return AllAssessment.Exists(Function(x) x.IsReviewer)
        End Get
    End Property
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
