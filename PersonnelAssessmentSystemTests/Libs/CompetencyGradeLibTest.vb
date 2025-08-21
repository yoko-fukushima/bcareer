Imports PersonnelAssessmentSystem

<TestClass()>
Public Class コンピテンシー計算
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private competencyGradeLib As CompetencyGradeLib

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        competencyGradeLib = New CompetencyGradeLib(db)
    End Function

    <TestMethod()>
    Public Async Function 平均スコアから下限値表を取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表 
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits)

        ' 実行
        Await competencyGradeLib.Init(careerPathId)
        Dim a = competencyGradeLib.Score2EvaluationGrade(3)

        ' 検証
        Dim predictLowerLiomitScore = 3
        Assert.AreEqual(predictLowerLiomitScore, a.No)
    End Function

    <TestMethod()>
    Public Async Function グレード一覧から最終スコアを計算() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表 
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Dim lowerLimitsTotal = New List(Of Decimal) From {0, 0.5, 1.5, 2.5, 3.5, 4.5, 5.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits, lowerLimitsTotal)

        ' - スコア
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetGradesDB(db, careerPathId, scores)

        Dim grades = New List(Of CompetencyGradeModel) From {
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}},
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}},
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}},
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}}
        }
        ' 2.5, 2.5, 2.5, 2.5 => 2.5

        ' 実行
        Await competencyGradeLib.Init(careerPathId)
        Dim score = competencyGradeLib.GetGradeScore(grades)

        ' 検証
        Dim predictScore As Decimal = 2.5
        Assert.AreEqual(predictScore, score)
    End Function

    <TestMethod()>
    Public Async Function グレード一覧から最終下限値表を取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表 
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Dim lowerLimitsTotal = New List(Of Decimal) From {0, 0.5, 1.5, 2.5, 3.5, 4.5, 5.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits, lowerLimitsTotal)

        ' - スコア
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetGradesDB(db, careerPathId, scores)

        Dim grades = New List(Of CompetencyGradeModel) From {
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}},
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}},
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}},
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}}
        }
        ' 2.5, 2.5, 2.5, 2.5 => 2.5

        ' 実行
        Await competencyGradeLib.Init(careerPathId)
        Dim lowerLimitScore = competencyGradeLib.GetEvaluationGrade(grades)

        ' 検証
        Dim predictNo = 4
        Assert.AreEqual(predictNo, lowerLimitScore.No)
    End Function

    <TestMethod()>
    Public Async Function グレード名を取得() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表 
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Dim lowerLimitsTotal = New List(Of Decimal) From {0, 0.5, 1.5, 2.5, 3.5, 4.5, 5.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits, lowerLimitsTotal)

        ' - スコア
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetGradesDB(db, careerPathId, scores)

        Dim grades = New List(Of CompetencyGradeModel) From {
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}}, ' 2.5
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {5, 5, 5, 5, 5}}, ' 4.5
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 1, 1, 1, 1}}, ' 0.5
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {3, 3, 3, 3, 3}}  ' 2.5
        }

        ' 実行
        Await competencyGradeLib.Init(careerPathId)
        Dim name = competencyGradeLib.GetGradeName(grades)

        ' 検証
        Assert.AreEqual("3", name.SubNames(0))
        Assert.AreEqual("5", name.SubNames(1))
        Assert.AreEqual("1", name.SubNames(2))
        Assert.AreEqual("3", name.SubNames(3))
        Assert.AreEqual("4", name.Name)
    End Function

    <TestMethod()>
    Public Async Function グレード名を取得_閾値() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表 
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.49, 2.5, 2.51, 3, 4}
        Dim lowerLimitsTotal = New List(Of Decimal) From {0, 0.5, 1.5, 2.99, 3.00, 3.01, 4}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerPathId, lowerLimits, lowerLimitsTotal)

        ' - スコア
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetGradesDB(db, careerPathId, scores)

        Dim grades = New List(Of CompetencyGradeModel) From {
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {1, 2, 3, 4, 5}}, ' 2.5
            New CompetencyGradeModel With {.Nos = New List(Of Integer) From {2, 3, 4, 5, 6}} ' 3.5
        }

        ' 実行
        Await competencyGradeLib.Init(careerPathId)
        Dim name = competencyGradeLib.GetGradeName(grades)

        ' 検証
        Assert.AreEqual("4", name.SubNames(0))
        Assert.AreEqual("6", name.SubNames(1))
        Assert.AreEqual("5", name.Name)
    End Function

End Class

