Imports PersonnelAssessmentSystem

<TestClass()>
Public Class 総合評価計算
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private assessmentGradeLib As AssessmentGradeLib

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        assessmentGradeLib = New AssessmentGradeLib(db)
    End Function

    <TestMethod()>
    Public Async Function 最終グレード名を取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表を修正
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits)


        ' - 値を取得
        '  t1 = 0.125
        '  t2 = 0.546
        '  cp = 0.972
        '  cv = 1.284
        ' sum = 2.927

        Dim defaultAssessmentGrade = AssessmentGrade()

        ' 実行
        Await assessmentGradeLib.Init(careerPathId)
        Dim gradeName = assessmentGradeLib.GetGradeName(defaultAssessmentGrade)

        ' 検証
        Assert.AreEqual("3", gradeName)
    End Function

    <TestMethod()>
    Public Async Function 最終スコアを取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        Dim defaultAssessmentGrade = AssessmentGrade()

        ' 実行
        Await assessmentGradeLib.Init(careerPathId)
        Dim score = assessmentGradeLib.GetGradeScore(defaultAssessmentGrade)

        ' 検証
        Dim a As Decimal = 2.93
        Assert.AreEqual(score, a)
    End Function

    <TestMethod()>
    Public Async Function 下限値からウエイトを加味した点数を取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        Dim lowerLimit = New EvaluationScoreGradeViewModel With {.No = 1, .名前 = "1", .下限点数 = 3, .点数 = 3}

        ' 実行
        Dim weight = 25
        Dim rawValue = 0
        Await assessmentGradeLib.Init(careerPathId)
        Dim score = assessmentGradeLib.GetScoreWithWeight(lowerLimit, weight, rawValue)

        ' 検証
        Dim a As Decimal = 0.75
        Assert.AreEqual(score, a)
    End Function

    <TestMethod()>
    Public Async Function 下限値から点数を取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 値を取得
        Dim lowerLimit = New EvaluationScoreGradeViewModel With {.No = 1, .名前 = "1", .下限点数 = 3, .点数 = 3}

        ' 実行
        Dim rawValue = 0
        Await assessmentGradeLib.Init(careerPathId)
        Dim score = assessmentGradeLib.GetScore(lowerLimit, rawValue)

        ' 検証
        Dim predictScore As Decimal = 3
        Assert.AreEqual(predictScore, score)
    End Function

    <TestMethod()>
    Public Async Function Test_Score2GradeName() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits)

        ' 実行
        Await assessmentGradeLib.Init(careerPathId)
        Dim gradeName = assessmentGradeLib.Score2GradeName(6.9)

        ' 検証
        Assert.AreEqual("7", gradeName)
    End Function

    <TestMethod()>
    Public Async Function レコメンドを取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' 下限値値を変更
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits)

        ' - レコメンドを取得
        Dim evaluationGradeTotalSQL = New EvaluationGradeTotalSQL(db)
        Dim stages = Await evaluationGradeTotalSQL.ListTotalStageDbAsync(careerPathId)

        Dim gain = stages.Find(Function(m) m.ステージコード = 3 And m.グレードNo = 1)

        ' 実行
        Dim score = 0
        Dim stageNo = 3
        Dim rank = 1
        Await assessmentGradeLib.Init(careerPathId)
        Dim stageRank = assessmentGradeLib.GetRecmmend(score, stageNo, rank)

        ' 検証
        Assert.AreEqual(3, stageRank.StageNo)
        Assert.AreEqual(2, stageRank.Rank)
    End Function

    Private Function AssessmentGrade() As AssessmentGradeModel

        Dim v = New AssessmentGradeModel With {
            .RT1 = 1,
            .RT2 = 1,
            .RCP = 3.24,
            .RCV = 1,
            .T1 = New EvaluationScoreGradeViewModel With {.No = 1, .名前 = "1", .下限点数 = 3, .点数 = 1.25},
            .T2 = New EvaluationScoreGradeViewModel With {.No = 1, .名前 = "1", .下限点数 = 3, .点数 = 2.73},
            .CP = New EvaluationScoreGradeViewModel With {.No = 1, .名前 = "1", .下限点数 = 3, .点数 = -999},
            .CV = New EvaluationScoreGradeViewModel With {.No = 1, .名前 = "1", .下限点数 = 3, .点数 = 3.21},
            .WT1 = 10,
            .WT2 = 20,
            .WCP = 30,
            .WCV = 40,
            .TargetEvaluationCount = 2,
            .IsCompetency = True,
            .IsCoreValue = True
        }

        Return v

    End Function
End Class

