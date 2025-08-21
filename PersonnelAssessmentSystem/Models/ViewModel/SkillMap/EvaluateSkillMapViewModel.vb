Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.SkillMapService
Imports PersonnelAssessmentSystem.SkillMapSQL

Public Class EvaluateSkillMapViewModel
    Public Property _self As Integer
    Public Property _type As Integer

    Public Sub New(self As Integer, type As Integer)
        _self = self
        _type = type
    End Sub

    Public Sub New()

    End Sub

    Public ReadOnly Property ScreenText As ScreenTextViewModel
        Get
            Return New ScreenTextViewModel(_self, _type)
        End Get
    End Property
    Public ReadOnly Property DisplayItem As DisplayItemInfo
        Get
            Return New DisplayItemInfo(_self, _type)
        End Get
    End Property
    Public Property EmployeesModal As New List(Of EmployeeListViewModel)
    Public Property Employees As New List(Of SelectListItem)
    Public Property SkillMaps As New List(Of SelectListItem)
    Public Property EvaluationPeriods As New List(Of SelectListItem)
    Public ReadOnly Property ScoreList As List(Of SelectListItem)
        Get
            Dim minScore = SkillMapSettingInfo.Criteria.Details.Min(Function(x) x.Score)
            Dim maxScore = SkillMapSettingInfo.Criteria.Details.Max(Function(x) x.Score)

            Dim result = New List(Of SelectListItem)
            For i As Integer = minScore.GetValueOrDefault(0) To maxScore.GetValueOrDefault(0)
                result.Add(New SelectListItem With {
                    .Value = i,
                    .Text = i
                })
            Next

            Return result
        End Get
    End Property

    Public Property CareerPathId As Integer?
    Public Property EmployeeId As Integer?
    Public Property SkillMapId As Integer?
    Public Property SkillMapSettingInfo As New SkillMapSettingInfo
    Public Property SkillMapEvaluationInfo As New SkillMapEvaluateInfo

End Class

Public Class ScreenTextViewModel
    Private ReadOnly _self As Integer
    Private ReadOnly _type As Integer
    Public Sub New(self As Integer, type As Integer)
        _self = self
        _type = type
    End Sub

    Public ReadOnly Property ConditionTitle As String
        Get
            If _self = Relation.Self AndAlso _type = ActionType.Confirm Then
                Return "表示するスキルマップの選択"
            ElseIf _self = Relation.Other AndAlso _type = ActionType.Confirm Then
                Return "表示するスキルマップの選択"
            ElseIf _self = Relation.Others AndAlso _type = ActionType.Confirm Then
                Return "表示するスキルマップの選択"
            ElseIf _self = Relation.Self AndAlso _type = ActionType.Evaluate Then
                Return "自分を評価する"
            ElseIf _self = Relation.Others AndAlso _type = ActionType.Evaluate Then
                Return "他者を評価する"
            ElseIf _type = ActionType.SubmitEvaluator Then
                Return "評価者を選んで確認する"
            ElseIf _type = ActionType.SubmitEvaluated Then
                Return "被評価者を選んで確認する"
            End If
            Return String.Empty
        End Get
    End Property

    Public ReadOnly Property Title As String
        Get
            If _self = Relation.Self AndAlso _type = ActionType.Confirm Then
                Return "自分のスキルマップ"
            ElseIf _self = Relation.Other AndAlso _type = ActionType.Confirm Then
                Return "他者のスキルマップ（個別）"
            ElseIf _self = Relation.Others AndAlso _type = ActionType.Confirm Then
                Return "他者のスキルマップ（一覧）"
            ElseIf _self = Relation.Self AndAlso _type = ActionType.Evaluate Then
                Return "自分を評価する"
            ElseIf _self = Relation.Others AndAlso _type = ActionType.Evaluate Then
                Return "他者を評価する"
            ElseIf _type = ActionType.SubmitEvaluator Then
                Return "評価者を選んで確認する"
            ElseIf _type = ActionType.SubmitEvaluated Then
                Return "被評価者を選んで確認する"
            End If
            Return String.Empty
        End Get
    End Property
    Public ReadOnly Property Employee As String
        Get
            If _self = Relation.Other AndAlso _type = ActionType.Confirm Then
                Return "社員"
            ElseIf _type = ActionType.SubmitEvaluator Then
                Return "評価者"
            ElseIf _type = ActionType.SubmitEvaluated Then
                Return "被評価者"
            End If
            Return String.Empty
        End Get
    End Property
End Class

Public Class DisplayItemInfo
    Private ReadOnly _self As Integer
    Private ReadOnly _type As Integer
    Public Sub New(self As Integer, type As Integer)
        _self = self
        _type = type
    End Sub

    Public ReadOnly Property 社員 As Boolean
        Get
            Select Case True
                Case _self = Relation.Other AndAlso _type = ActionType.Confirm
                    Return True
                Case Else
                    Return False
            End Select
        End Get
    End Property

    Public ReadOnly Property 評価者 As Boolean
        Get
            Select Case True
                Case _type = ActionType.SubmitEvaluator
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 被評価者 As Boolean
        Get
            Select Case True
                Case _type = ActionType.SubmitEvaluated
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 社員検索 As Boolean
        Get
            Select Case True
                Case 評価者,
                     社員,
                     被評価者
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 次の評価者を表示する As Boolean
        Get
            Select Case True
                Case _type = 2
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 次の被評価者を表示する As Boolean
        Get
            Select Case True
                Case _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 次のスキルマップを表示する As Boolean
        Get
            Select Case True
                Case _type = 2,
                    _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property スキルマップ名称 As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 0,
                     _self = 1 AndAlso _type = 0,
                     _self = 2 AndAlso _type = 0,
                     _self = 0 AndAlso _type = 1,
                     _self = 2 AndAlso _type = 1
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 説明 As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 0,
                    _self = 1 AndAlso _type = 0,
                    _self = 2 AndAlso _type = 0,
                    _self = 0 AndAlso _type = 1,
                    _self = 2 AndAlso _type = 1
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 活用例 As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 0,
                    _self = 1 AndAlso _type = 0,
                    _self = 2 AndAlso _type = 0,
                    _self = 0 AndAlso _type = 1,
                    _self = 2 AndAlso _type = 1
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property チームの総合スキルレベル俯瞰表 As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 0,
                    _self = 1 AndAlso _type = 0
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 全体の平均点 As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 0,
                     _self = 1 AndAlso _type = 0,
                     _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property ExplainText_Evaluator As Boolean
        Get
            Select Case True
                Case _type = 2
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property ExplainText_Evaluated As Boolean
        Get
            Select Case True
                Case _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property IsHideCheckbox As Boolean
        Get
            Select Case True
                Case _type = ActionType.Confirm
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 自己評価_confirm As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 0
                    Return True
            End Select
            Return False
        End Get
    End Property
    Public ReadOnly Property 自己評価_evaluate As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 1
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property Evaluate_Others As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 0,
                     _self = 1 AndAlso _type = 0,
                     _self = 2 AndAlso _type = 0,
                     _self = 2 AndAlso _type = 1,
                     _type = 2,
                     _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property Evaluate_Others_Score_confirm As Boolean
        Get
            Select Case True
                Case _self = 1 AndAlso _type = 0,
                     _self = 2 AndAlso _type = 0,
                     _type = 2,
                     _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property
    Public ReadOnly Property Evaluate_Others_Score_evaluate As Boolean
        Get
            Select Case True
                Case _self = 2 AndAlso _type = 1
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property Sort As Boolean
        Get
            Select Case True
                Case _type = 2,
                     _type = 3,
                     _type = 1 AndAlso _self = 2
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property Filter As Boolean
        Get
            Select Case True
                Case _type = 2,
                     _type = 3,
                    _type = 1 AndAlso _self = 2
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 一時保存する As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 1, _self = 2 AndAlso _type = 1
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 提出する As Boolean
        Get
            Select Case True
                Case _self = 0 AndAlso _type = 1, _self = 2 AndAlso _type = 1
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 差戻をする As Boolean
        Get
            Select Case True
                Case _type = 2, _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property

    Public ReadOnly Property 評価公開する As Boolean
        Get
            Select Case True
                Case _type = 2, _type = 3
                    Return True
            End Select
            Return False
        End Get
    End Property
End Class

Public Class SkillMapEvaluateInfo
    Private _self As Integer
    Private _type As Integer
    Public Property SkillMap As SkillMapPreferences
    Public Property SortCondition As String
    Public Property FilterCondition As String
    Public ReadOnly Property FilterConditionDisplay As String
        Get
            Return If(String.IsNullOrEmpty(FilterCondition), "未設定", FilterCondition)
        End Get
    End Property

    Public ReadOnly Property IsUsedEvaluatorList As Boolean
        Get
            Dim countEvaluator = EvaluationList.GroupBy(Function(x) x.Evaluation.EvaluatorId).Count
            Dim countEvaluated = EvaluationList.GroupBy(Function(x) x.Evaluation.EvaluatedId).Count

            Return If(_type = ActionType.SubmitEvaluated, countEvaluator >= countEvaluated, countEvaluator > countEvaluated)
        End Get
    End Property

    Public Property EvaluationList As New List(Of SkillMapEvaluateAgg)
    Public ReadOnly Property AverageScore As Single
        Get
            Return If(EvaluationList.Count = 0, 0, EvaluationList.Average(Function(x) x.AverageScore))
        End Get
    End Property

    Public Sub SetProperty(self As Integer, type As Integer)
        _self = self
        _type = type
    End Sub


    Public Property ShowTotalAverageScore As Boolean
End Class

Public Class SkillMapSettingInfo
    Public Property SkillMap As New SkillMapPreferences
    Public Property Majors As New List(Of SkillMapMajorCategoryAgg)
    Public Property Criteria As New SkillMapEvaluationCriteriaAgg
    Public Property Stage As New SkillMapBasicSettingAgg
End Class