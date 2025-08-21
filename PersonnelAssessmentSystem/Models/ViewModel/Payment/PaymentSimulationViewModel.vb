Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class SimulationPageViewModel
    Public Property Sim As SimulationViewModel

    ' 表示
    Public Property シミュレーション一覧 As List(Of SelectListItem)
    Public Property SimulationId As Integer
    Public Property タイトル As String
    Public Property シミュレーション名 As String
    Public Property CareerPathId As Integer

    ' 選択肢
    Public Property 給与一覧 As List(Of BasicSalaryViewModel)
    Public Property 賞与一覧 As List(Of SelectListItem)
    Public Property 業績連動手当一覧 As List(Of SelectListItem)
    Public Property 固定手当一覧 As List(Of SelectListItem)
    Public Property 評価一覧 As List(Of SelectListItem)
End Class

Public Class SimulationViewModel
    Public Property Id As Integer

    Public Property ステージ一覧 As List(Of SimulationStageViewModel)

    ' - ボーナス
    Public Property BonusPaymentType As Integer
    Public Property BonusPaymentMonth As Decimal

    ' - 評価
    <DisplayName("上期評価")>
    Public Property FirstRankCode As Integer
    <DisplayName("下期評価")>
    Public Property SecondRankCode As Integer

    ' 表示
    Public Property CareerPathId As Integer
    Public Property ランクステージ一覧 As List(Of SimulationRankViewModel)
    Public Property 賞与ステージ一覧 As List(Of SimulationBonusViewModel)
    Public Property 固定手当ステージ一覧 As List(Of SimulationSaticAllowanceViewModel)
    Public Property シミュレーション名 As String
End Class

Public Class SimulationStageViewModel
    Public Property StageTitle As String
    Public Property StageCode As Integer
    Public Property SalaryId As Integer?
    Public Property Bonus1Id As Integer?
    Public Property Bonus2Id As Integer?
    Public Property Bonus3Id As Integer?
    Public Property Bonus4Id As Integer?
    Public Property Bonus5Id As Integer?
    Public Property DynamicId As Integer?
    Public Property ApplyDynamic As Boolean
    Public Property StaticId1 As Integer?
    Public Property StaticId2 As Integer?
    Public Property StaticId3 As Integer?
    Public Property StaticId4 As Integer?
    Public Property StaticId5 As Integer?
    Public Property SalaryFormatHourly As Boolean
    Public Property SalaryPerHour As Integer?
    Public Property WorkingDays As Integer?
    Public Property RankMaxCount As Integer?
End Class

Public Class SimulationRankViewModel
    Public Property ランク As Integer
    Public Property ステージ As List(Of SimulationRankStageViewModel)
End Class

Public Class SimulationRankStageViewModel
    Public Property Total As Integer
    Public Property SalaryMonth As Integer
    Public Property SalaryYear As Integer
    Public Property IncomeMonth As Integer
    Public Property IncomeYear As Integer
    Public Property DynamicAllowanceMonth As Integer
    Public Property DynamicAllowanceYear As Integer
    Public Property BonusHalf As Integer
    Public Property BonusYear As Integer
End Class

Public Class SimulationBonusViewModel
    Public Property ランク As Integer
    Public Property ステージ As List(Of SimulationBonusStageViewModel)
End Class

Public Class SimulationBonusStageViewModel
    Public Property BonusFactor As Double
    Public Property BonusHalf As Integer
    Public Property BonusYear As Integer
End Class

Public Class SimulationSaticAllowanceViewModel
    Public Property ステージ As List(Of SimulationSaticAllowanceStageViewModel)
End Class

Public Class SimulationSaticAllowanceStageViewModel
    Public Property Name As String
    Public Property SaticAllowanceMonth As Integer
    Public Property SaticAllowanceYear As Integer
End Class

Public Class BasicSalaryViewModel
    Public Property Value As String
    Public Property Text As String
    Public Property IsSalaryFormatHourly As Boolean
End Class

