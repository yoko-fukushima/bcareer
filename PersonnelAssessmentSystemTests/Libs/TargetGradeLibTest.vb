Imports PersonnelAssessmentSystem

<TestClass()>
Public Class 目標評価計算
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private targetGradeLib As TargetGradeLib

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        targetGradeLib = New TargetGradeLib(db)
    End Function

    <TestMethod()>
    Public Async Function 平均スコアから下限値表を求める() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 評価グレード修正(下限値)
        Dim lowerLimits = New List(Of Decimal) From {0, 15, 25, 35, 45, 55, 65}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerpathId, lowerLimits)

        ' - ライブラリを生成
        Dim target = New TargetGradeLib(db)
        Await target.Init(careerpathId, G.HALF_FIRST)

        ' 実行
        Dim lowerLimitScore = target.Score2EvaluationGrade(20)

        ' 検証
        Assert.AreEqual(lowerLimitScore.下限点数, New Decimal(15))
    End Function

    <TestMethod()>
    Public Async Function 目標評価の最終点数を取得する() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - スコアを修正
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Dim gradeSQL = New GradeSQL(db)
        Dim allGradeScore = GradeUtil.GradeAll(careerpathId, scores)
        Await gradeSQL.UpdateGradeAsync(allGradeScore)

        ' - ライブラリを生成
        Dim target = New TargetGradeLib(db)
        Await target.Init(1, G.HALF_FIRST)

        ' 0.5 * 0.25  = 0.125
        ' 1.5 * 0.25  = 0.375
        ' 2.5 * 0.25  = 0.625
        ' 3.5 * 0.25  = 0.875
        ' 2 / 5 * 100 = 40
        Dim grades = New List(Of TargetGradeModel) From {
            New TargetGradeModel With {.Id = 1, .W = 25, .No = 1},
            New TargetGradeModel With {.Id = 2, .W = 25, .No = 2},
            New TargetGradeModel With {.Id = 3, .W = 25, .No = 3},
            New TargetGradeModel With {.Id = 4, .W = 25, .No = 4}
        }

        ' 実行
        Await targetGradeLib.Init(careerpathId, G.HALF_FIRST)
        Dim score = targetGradeLib.GetGradeScore(grades)

        ' 検証
        Dim predictScore As Decimal = 40
        Assert.AreEqual(predictScore, score)
    End Function

    <TestMethod()>
    Public Async Function 目標評価の下限値表を取得する() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - スコアを修正
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Dim gradeSQL = New GradeSQL(db)
        Dim allGradeScore = GradeUtil.GradeAll(careerpathId, scores)
        Await gradeSQL.UpdateGradeAsync(allGradeScore)

        ' - 評価グレード修正(下限値)
        Dim lowerLimits = New List(Of Decimal) From {0, 15, 25, 35, 45, 55, 65}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerpathId, lowerLimits)

        ' 0.5 * 0.25  = 0.125
        ' 1.5 * 0.25  = 0.375
        ' 2.5 * 0.50  = 1.250
        ' 1.75 / 5 * 100 = 35
        Dim grades = New List(Of TargetGradeModel) From {
            New TargetGradeModel With {.Id = 1, .W = 25, .No = 1},
            New TargetGradeModel With {.Id = 2, .W = 25, .No = 2},
            New TargetGradeModel With {.Id = 3, .W = 50, .No = 3}
        }

        ' 実行
        Await targetGradeLib.Init(careerpathId, G.HALF_FIRST)
        Dim lowerLimitScore = targetGradeLib.GetEvaluationGrade(grades)

        ' 検証
        Dim predictNo As Integer = 4
        Dim predictUnderScore As Decimal = 35
        Assert.AreEqual(predictNo, lowerLimitScore.No)
        Assert.AreEqual(predictUnderScore, lowerLimitScore.下限点数)
    End Function
End Class

