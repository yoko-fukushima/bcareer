Imports PersonnelAssessmentSystem

Public Class GradeUtil

    Public Shared Async Function SetLowerLimitGradesDB(
        db As ApplicationDbContext,
        careerPathId As Integer,
        lowerLimits As List(Of Decimal),
        Optional lowerLimitsTotal As List(Of Decimal) = Nothing
    ) As Task
        Dim evaluationGradeSQL = New EvaluationGradeSQL(db)
        Dim setGrades = EvaluationGradeAll(careerPathId, lowerLimits, lowerLimitsTotal)
        Await evaluationGradeSQL.UpdateGradeAsync(setGrades)
    End Function

    Public Shared Async Function SetGradesDB(
        db As ApplicationDbContext,
        careerPathId As Integer,
        scores As List(Of Decimal)
    ) As Task
        Dim gradeSQL = New GradeSQL(db)
        Dim allGrades = GradeUtil.GradeAll(careerPathId, scores)
        Await gradeSQL.UpdateGradeAsync(allGrades)
    End Function

    Public Shared Function GradeAll(
        careerPathId As Integer,
        scores As List(Of Decimal)
    ) As GradeAllViewModel

        Dim v = New GradeAllViewModel With {
            .CareerPathId = careerPathId,
            .コアバリュー = Grades(careerPathId, scores),
            .コンピテンシー = Grades(careerPathId, scores),
            .目標上期 = Grades(careerPathId, scores),
            .目標下期 = Grades(careerPathId, scores)
        }

        Return v
    End Function

    Private Shared Function Grades(careerPathId As Integer, scores As List(Of Decimal)) As GradesViewModel
        Dim l = New List(Of GradeViewModel)
        For i As Integer = 1 To scores.Count
            Dim a = New GradeViewModel With {
                .No = i,
                .名前 = i.ToString,
                .点数 = scores(i - 1)
            }
            l.Add(a)
        Next

        Dim v = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = l
        }

        Return v
    End Function


    Public Shared Function EvaluationGradeAll(
        careerPathId As Integer,
        scores As List(Of Decimal),
        Optional scoreCompetencyTotal As List(Of Decimal) = Nothing
    ) As EvaluationGradeAllViewModel

        If scoreCompetencyTotal Is Nothing Then
            scoreCompetencyTotal = scores
        End If

        Dim v = New EvaluationGradeAllViewModel With {
            .CareerPathId = careerPathId,
            .コアバリュー = EvaluationScoreGrades(careerPathId, scores),
            .コンピテンシー = EvaluationScoreGrades(careerPathId, scores),
            .コンピテンシートータル = EvaluationScoreGrades(careerPathId, scoreCompetencyTotal),
            .目標上期 = EvaluationScoreGrades(careerPathId, scores),
            .目標下期 = EvaluationScoreGrades(careerPathId, scores),
            .総合 = EvaluationGrades(careerPathId, scores),
            .総合ステージ = EvaluationGradeTotal(careerPathId)
        }

        Return v
    End Function

    Private Shared Function EvaluationScoreGrades(careerPathId As Integer, scores As List(Of Decimal)) As EvaluationScoreGradesViewModel
        Dim l = New List(Of EvaluationScoreGradeViewModel)
        For i As Integer = 1 To scores.Count
            Dim a = New EvaluationScoreGradeViewModel With {
                .No = i,
                .名前 = i.ToString,
                .下限点数 = scores(i - 1),
                .点数 = i
            }
            l.Add(a)
        Next

        Dim v = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = l
        }

        Return v
    End Function

    Private Shared Function EvaluationGrades(careerPathId As Integer, scores As List(Of Decimal)) As EvaluationGradesViewModel
        Dim l = New List(Of EvaluationGradeViewModel)
        For i As Integer = 1 To scores.Count
            Dim a = New EvaluationGradeViewModel With {
                .No = i,
                .名前 = i.ToString,
                .下限点数 = scores(i - 1)
            }
            l.Add(a)
        Next

        Dim v = New EvaluationGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = l
        }

        Return v
    End Function

    Private Shared Function EvaluationGradeTotal(careerPathId As Integer) As EvaluationGradeTotalViewModel
        Dim v = New EvaluationGradeTotalViewModel With {
            .CareerPathId = careerPathId,
            .グレード一覧 = New List(Of EvaluationGradeTotalGradeViewModel)
        }

        Return v
    End Function
End Class
