Imports PersonnelAssessmentSystem.DictionaryExtensions
Imports System.Threading.Tasks
Imports System.Web.HttpSessionStateBase
Imports System.Web.HttpRequestBase
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception

Public Class StageRankModel
    Public Property StageNo As Integer
    Public Property Rank As Integer
End Class

Public Class AssessmentsGradeModel
    Public Property E1 As AssessmentGradeModel
    Public Property E2 As AssessmentGradeModel
    Public Property Count As Integer
End Class

Public Class AssessmentGradeModel
    Public Property RT1 As Decimal
    Public Property RT2 As Decimal
    Public Property RCP As Decimal
    Public Property RCV As Decimal

    Public Property T1 As EvaluationScoreGradeViewModel
    Public Property T2 As EvaluationScoreGradeViewModel
    Public Property CP As EvaluationScoreGradeViewModel
    Public Property CV As EvaluationScoreGradeViewModel

    Public Property WT1 As Integer
    Public Property WT2 As Integer
    Public Property WCP As Integer
    Public Property WCV As Integer

    Public Property IsCompetency As Boolean
    Public Property IsCoreValue As Boolean
    Public Property IsGoal As Boolean
    Public Property TargetEvaluationCount As Integer
End Class

Public Class AssessmentGradeLib
    Const USE_RAW_VALUE = -999
    Private ReadOnly db As ApplicationDbContext
    Private evaluationGrades As List(Of EvaluationGradeViewModel)
    Private evaluationGradesCount As Integer
    Private stageCount As Integer
    Private stages As EvaluationGradeTotalViewModel
    Private mapId2TotalGrade As Dictionary(Of Integer, EvaluationGradeViewModel)

    Sub New(db As ApplicationDbContext)
        Me.db = db
    End Sub

    Public Async Function Init(careerPathId As Integer) As Task
        Dim careerPathSQL = New CareerPathSQL(db)
        Dim gradeSQL = New GradeSQL(db)
        Dim evaluationGradeTotalSQL = New EvaluationGradeTotalSQL(db)
        Dim evaluationGradeSQL = New EvaluationGradeSQL(db)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        evaluationGradesCount = careerPath.総合評価グレード数
        stageCount = careerPath.ステージ数

        evaluationGrades = (Await evaluationGradeSQL.ListTotalAsync(careerPathId, careerPath.総合評価グレード数)).Grades
        mapId2TotalGrade = New Dictionary(Of Integer, EvaluationGradeViewModel)
        For Each e In evaluationGrades
            mapId2TotalGrade(e.No) = e
        Next

        stages = Await evaluationGradeTotalSQL.ListTotalStageAsync(
            careerPathId,
            careerPath.ステージ数,
            careerPath.総合評価グレード数,
            evaluationGrades
        )
    End Function

    Private Function Score2Index(score As Decimal) As Integer
        Dim saveI As Integer = 0
        For i = 1 To evaluationGradesCount - 1
            If score >= evaluationGrades(i).下限点数 Then
                saveI = i
            Else
                Exit For
            End If
        Next

        Return saveI
    End Function

    Public Function Score2GradeName(score As Decimal) As String

        Dim index As Integer = Score2Index(score)

        Dim gradeName = evaluationGrades(index).名前

        Return gradeName
    End Function

    Public Function GetScore(grade As EvaluationScoreGradeViewModel, r As Decimal) As Decimal
        If grade Is Nothing Then
            Return 0
        End If

        If grade.点数 = USE_RAW_VALUE Then
            Return r
        End If

        Return grade.点数
    End Function

    Public Function GetScoreWithWeight(grade As EvaluationScoreGradeViewModel, w As Integer, r As Decimal) As Decimal
        Dim s As Decimal = GetScore(grade, r)

        Return s * w / 100

        Return s
    End Function

    Public Function GetGradeScore(s As AssessmentGradeModel) As Decimal
        Dim t1 As Decimal = GetScoreWithWeight(s.T1, s.WT1, s.RT1)
        Dim t2 As Decimal = GetScoreWithWeight(s.T2, s.WT2, s.RT2)
        Dim cp As Decimal = GetScoreWithWeight(s.CP, s.WCP, s.RCP)
        Dim cv As Decimal = GetScoreWithWeight(s.CV, s.WCV, s.RCV)

        Dim sum As Decimal = GetGradeScore(
            t1, t2, cp, cv,
            s.TargetEvaluationCount,
            s.IsCompetency,
            s.IsCoreValue,
            s.IsGoal
        )

        Return sum
    End Function

    Public Function GetGradeScore(t1 As Decimal, t2 As Decimal, cp As Decimal, cv As Decimal, targetEvaluationCount As Integer, isCompetency As Boolean, isCoreValue As Boolean, isGoal As Boolean) As Decimal
        Dim sum As Decimal = 0

        If isGoal Then
            sum += t2
        End If

        If targetEvaluationCount = G.MAX_TARGET_EVALUATION_COUNT AndAlso isGoal Then
            sum += t1
        End If

        If isCompetency Then
            sum += cp
        End If

        If isCoreValue Then
            sum += cv
        End If

        sum = CalcUtil.RoundScore(sum)

        Return sum
    End Function

    Public Function GetGradeName(s As AssessmentGradeModel) As String
        Dim score As Decimal = GetGradeScore(s)
        Dim gradeName = Score2GradeName(score)

        Return gradeName
    End Function

    Public Function GetRecmmend(score As Decimal, prevStageNo As Integer, prevRank As Integer) As StageRankModel
        Dim gradeIndex As Integer = Score2Index(score)

        Dim sortedGrades = stages.グレード一覧.OrderBy(Function(m) m.No)

        ' 上げ下げ幅を求める
        Dim sortedStage = sortedGrades(gradeIndex).ステージ一覧.OrderBy(Function(m) m.ステージコード).ToList
        Dim gain As Integer = sortedStage(prevStageNo - 1).加算ランク

        ' 上げ下げ幅を現在のステージランクに加算する
        gain += prevRank + (prevStageNo * G.MAX_RANK_COUNT)

        ' 次のステージ、ランクを求める:
        Dim nextStageNo As Integer = Math.Floor(gain / G.MAX_RANK_COUNT)
        Dim nextRank As Integer = gain - nextStageNo * G.MAX_RANK_COUNT

        If nextRank = 0 Then
            nextStageNo -= 1
            nextRank = G.MAX_RANK_COUNT
        End If

        If nextStageNo > stageCount Then
            nextStageNo = stageCount
            nextRank = G.MAX_RANK_COUNT
        End If

        If nextStageNo <= 0 Then
            nextStageNo = 1
            nextRank = 1
        End If

        Dim v = New StageRankModel With {
            .StageNo = nextStageNo,
            .Rank = nextRank
        }

        Return v
    End Function
End Class

