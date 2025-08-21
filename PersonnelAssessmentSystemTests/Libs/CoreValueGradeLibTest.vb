Imports PersonnelAssessmentSystem

<TestClass()>
Public Class コアバリュー計算
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private coreValueGradeLib As CoreValueGradeLib

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        coreValueGradeLib = New CoreValueGradeLib(db)
    End Function

    <TestMethod()>
    Public Async Function スコアから下限値表を取得() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表を修正 
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerpathId, lowerLimits)

        ' 実行
        Await coreValueGradeLib.Init(careerpathId)
        Dim lowerLimitScore = coreValueGradeLib.Score2EvaluationGrade(3)

        ' 検証
        Dim predicateNo = 3
        Assert.AreEqual(predicateNo, lowerLimitScore.No)
    End Function

    <TestMethod()>
    Public Async Function グレード一覧からスコアを算出() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - スコアを修正
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetGradesDB(db, careerpathId, scores)

        Dim grades = New List(Of CoreValueGradeModel) From {
            New CoreValueGradeModel With {.No = 1},
            New CoreValueGradeModel With {.No = 2},
            New CoreValueGradeModel With {.No = 3}
        }

        ' 実行
        Await coreValueGradeLib.Init(careerpathId)
        Dim score = coreValueGradeLib.GetGradeScore(grades)

        ' 検証
        Dim predictScore As Decimal = 1.5
        Assert.AreEqual(predictScore, score)
    End Function

    <TestMethod()>
    Public Async Function グレード一覧から下限値表を取得() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id

        ' - 下限値表を修正 
        Dim lowerLimits = New List(Of Decimal) From {0, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetLowerLimitGradesDB(db, careerpathId, lowerLimits)

        ' - スコアを修正
        Dim scores = New List(Of Decimal) From {0.5, 1.5, 2.5, 3.5, 4.5, 5.5, 6.5}
        Await GradeUtil.SetGradesDB(db, careerpathId, scores)

        Dim grades = New List(Of CoreValueGradeModel) From {
            New CoreValueGradeModel With {.No = 1},
            New CoreValueGradeModel With {.No = 2},
            New CoreValueGradeModel With {.No = 3}
        }

        ' 実行
        Await coreValueGradeLib.Init(careerpathId)
        Dim lowerLimitScore = coreValueGradeLib.GetEvaluationGrade(grades)

        ' 検証
        Dim predictLowerLimitScore As Decimal = 1.5
        Assert.AreEqual(predictLowerLimitScore, lowerLimitScore.下限点数)
    End Function
End Class

