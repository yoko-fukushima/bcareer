Imports PersonnelAssessmentSystem
Imports System.Web

<TestClass()>
Public Class 年度総合評価計算
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private assessmentUtil As AssessmentUtil
    Private httpContext As HttpContext

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        assessmentUtil = New AssessmentUtil(db, dataSet)
        httpContext = CreateCurrentContextIdentity(dataSet.ユーザデータセット._2次評価者.Id, {"General", "Admin"})
    End Function

    <TestMethod()>
    Public Async Function 評価検証_パターン1() As Task
        ' 準備
        Await assessmentUtil.パターン1設定_総合評価1回_目標評価1回()
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id

        ' 実行
        Dim integratedAssessmentSQL = New IntegratedAssessmentSQL(db, httpContext)
        Dim p = Await integratedAssessmentSQL.GetAssessmentAsync(2020, userSEQ, False)

        ' 検証
        Assert.AreEqual("C", p.E1.目標管理_下期最終評価_自己)
        Assert.AreEqual("A", p.E1.目標管理_下期最終評価_1次)
        Assert.AreEqual("S+", p.E1.目標管理_下期最終評価)
        Assert.AreEqual("S+", p.E1.総合評価)
    End Function

    <TestMethod()>
    Public Async Function 評価検証_パターン2() As Task
        ' 準備
        Await assessmentUtil.パターン2設定_総合評価1回_目標評価1回_コンピテンシー()
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id

        ' 実行
        Dim integratedAssessmentSQL = New IntegratedAssessmentSQL(db, httpContext)
        Dim p = Await integratedAssessmentSQL.GetAssessmentAsync(2020, userSEQ, False)

        ' 検証
        Assert.AreEqual("C", p.E1.目標管理_下期最終評価_自己)
        Assert.AreEqual("A", p.E1.目標管理_下期最終評価_1次)
        Assert.AreEqual("S+", p.E1.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E1.コンピテンシー_最終評価_自己)
        Assert.AreEqual("A", p.E1.コンピテンシー_最終評価_1次)
        Assert.AreEqual("S+", p.E1.コンピテンシー_最終評価)
        Assert.AreEqual("S+", p.E1.総合評価)
    End Function

    <TestMethod()>
    Public Async Function 評価検証_パターン3() As Task
        ' 準備
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id

        ' 実行
        Dim integratedAssessmentSQL = New IntegratedAssessmentSQL(db, httpContext)
        Dim p = Await integratedAssessmentSQL.GetAssessmentAsync(2020, userSEQ, False)

        ' 検証
        Assert.AreEqual("C", p.E1.目標管理_下期最終評価_自己)
        Assert.AreEqual("A", p.E1.目標管理_下期最終評価_1次)
        Assert.AreEqual("S+", p.E1.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E1.コンピテンシー_最終評価_自己)
        Assert.AreEqual("A", p.E1.コンピテンシー_最終評価_1次)
        Assert.AreEqual("S+", p.E1.コンピテンシー_最終評価)
        Assert.AreEqual("C", p.E1.コアバリュー_最終評価_自己)
        Assert.AreEqual("S", p.E1.コアバリュー_最終評価)
        Assert.AreEqual("S+", p.E1.総合評価)
    End Function

    <TestMethod()>
    Public Async Function 評価検証_パターン4() As Task
        ' 準備
        Await assessmentUtil.パターン4設定_総合評価2回_目標評価1回_コンピテンシー_コアバリュー()
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id

        ' 実行
        Dim integratedAssessmentSQL = New IntegratedAssessmentSQL(db, httpContext)
        Dim p = Await integratedAssessmentSQL.GetAssessmentAsync(2020, userSEQ, False)

        ' 検証
        ' 1回目
        Assert.AreEqual("-", p.E1.目標管理_上期最終評価_自己)
        Assert.AreEqual("-", p.E1.目標管理_上期最終評価_1次)
        Assert.AreEqual("-", p.E1.目標管理_上期最終評価)
        Assert.AreEqual("C", p.E1.目標管理_下期最終評価_自己)
        Assert.AreEqual("A", p.E1.目標管理_下期最終評価_1次)
        Assert.AreEqual("S+", p.E1.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E1.コンピテンシー_最終評価_自己)
        Assert.AreEqual("A", p.E1.コンピテンシー_最終評価_1次)
        Assert.AreEqual("S", p.E1.コンピテンシー_最終評価)
        Assert.AreEqual("B", p.E1.コアバリュー_最終評価_自己)
        Assert.AreEqual("S", p.E1.コアバリュー_最終評価)
        Assert.AreEqual("S+", p.E1.総合評価)

        ' 2回目
        Assert.AreEqual("-", p.E2.目標管理_上期最終評価_自己)
        Assert.AreEqual("-", p.E2.目標管理_上期最終評価_1次)
        Assert.AreEqual("-", p.E2.目標管理_上期最終評価)
        Assert.AreEqual("C", p.E2.目標管理_下期最終評価_自己)
        Assert.AreEqual("A", p.E2.目標管理_下期最終評価_1次)
        Assert.AreEqual("S+", p.E2.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E2.コンピテンシー_最終評価_自己)
        Assert.AreEqual("A", p.E2.コンピテンシー_最終評価_1次)
        Assert.AreEqual("S", p.E2.コンピテンシー_最終評価)
        Assert.AreEqual("B", p.E2.コアバリュー_最終評価_自己)
        Assert.AreEqual("S", p.E2.コアバリュー_最終評価)
        Assert.AreEqual("S+", p.E2.総合評価)

        ' 総合評価
        Assert.AreEqual("S+", p.F.総合評価)
    End Function

    <TestMethod()>
    Public Async Function 評価検証_パターン5() As Task
        ' 準備
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id

        ' 実行
        Dim integratedAssessmentSQL = New IntegratedAssessmentSQL(db, httpContext)
        Dim p = Await integratedAssessmentSQL.GetAssessmentAsync(2020, userSEQ, False)

        ' 検証
        ' 1回目
        Assert.AreEqual("C", p.E1.目標管理_上期最終評価_自己)
        Assert.AreEqual("A", p.E1.目標管理_上期最終評価_1次)
        Assert.AreEqual("S+", p.E1.目標管理_上期最終評価)
        Assert.AreEqual("C", p.E1.目標管理_下期最終評価_自己)
        Assert.AreEqual("A", p.E1.目標管理_下期最終評価_1次)
        Assert.AreEqual("S+", p.E1.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E1.コンピテンシー_最終評価_自己)
        Assert.AreEqual("A", p.E1.コンピテンシー_最終評価_1次)
        Assert.AreEqual("S", p.E1.コンピテンシー_最終評価)
        Assert.AreEqual("B", p.E1.コアバリュー_最終評価_自己)
        Assert.AreEqual("S", p.E1.コアバリュー_最終評価)
        Assert.AreEqual("S+", p.E1.総合評価)

        ' 2回目
        Assert.AreEqual("C", p.E2.目標管理_上期最終評価_自己)
        Assert.AreEqual("A", p.E2.目標管理_上期最終評価_1次)
        Assert.AreEqual("S+", p.E2.目標管理_上期最終評価)
        Assert.AreEqual("C", p.E2.目標管理_下期最終評価_自己)
        Assert.AreEqual("A", p.E2.目標管理_下期最終評価_1次)
        Assert.AreEqual("S+", p.E2.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E2.コンピテンシー_最終評価_自己)
        Assert.AreEqual("A", p.E2.コンピテンシー_最終評価_1次)
        Assert.AreEqual("S", p.E2.コンピテンシー_最終評価)
        Assert.AreEqual("B", p.E2.コアバリュー_最終評価_自己)
        Assert.AreEqual("S", p.E2.コアバリュー_最終評価)
        Assert.AreEqual("S+", p.E2.総合評価)

        ' 総合評価
        Assert.AreEqual(New Decimal(1.25), p.F.目標管理_上期ウエイト点数)
        Assert.AreEqual(New Decimal(1.25), p.F.目標管理_上期ウエイト点数1)
        Assert.AreEqual(New Decimal(1.25), p.F.目標管理_上期ウエイト点数2)
        Assert.AreEqual(New Decimal(1.25), p.F.目標管理_下期ウエイト点数)
        Assert.AreEqual(New Decimal(1.25), p.F.目標管理_下期ウエイト点数1)
        Assert.AreEqual(New Decimal(1.25), p.F.目標管理_下期ウエイト点数2)
        Assert.AreEqual(New Decimal(1.25), p.F.コアバリュー_ウエイト点数)
        Assert.AreEqual(New Decimal(1.25), p.F.コアバリュー_ウエイト点数1)
        Assert.AreEqual(New Decimal(1.25), p.F.コアバリュー_ウエイト点数2)
        Assert.AreEqual(New Decimal(1.25), p.F.コンピテンシー_ウエイト点数)
        Assert.AreEqual(New Decimal(1.25), p.F.コンピテンシー_ウエイト点数1)
        Assert.AreEqual(New Decimal(1.25), p.F.コンピテンシー_ウエイト点数2)
        Assert.AreEqual(New Decimal(5), p.F.総合点)
        Assert.AreEqual(New Decimal(5), p.F.総合点1)
        Assert.AreEqual(New Decimal(5), p.F.総合点2)
        Assert.AreEqual("S+", p.F.総合評価)
    End Function

    <TestMethod()>
    Public Async Function 評価検証_パターン6() As Task
        ' 準備
        Await assessmentUtil.パターン6設定_総合評価2回_全項目()
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id

        ' 実行
        Dim integratedAssessmentSQL = New IntegratedAssessmentSQL(db, httpContext)
        Dim p = Await integratedAssessmentSQL.GetAssessmentAsync(2020, userSEQ, False)

        ' 検証
        ' 1回目
        Assert.AreEqual("B", p.E1.目標管理_上期最終評価_自己)
        Assert.AreEqual("A", p.E1.目標管理_上期最終評価_1次)
        Assert.AreEqual("A", p.E1.目標管理_上期最終評価)
        Assert.AreEqual("A", p.E1.目標管理_下期最終評価_自己)
        Assert.AreEqual("B", p.E1.目標管理_下期最終評価_1次)
        Assert.AreEqual("B", p.E1.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E1.コンピテンシー_最終評価_自己)
        Assert.AreEqual("C", p.E1.コンピテンシー_最終評価_1次)
        Assert.AreEqual("A", p.E1.コンピテンシー_最終評価)
        Assert.AreEqual("S", p.E1.コアバリュー_最終評価_自己)
        Assert.AreEqual("S", p.E1.コアバリュー_最終評価)
        Assert.AreEqual(New Decimal(3.2), p.E1.総合点)
        Assert.AreEqual("A", p.E1.総合評価)

        ' 2回目
        Assert.AreEqual("C", p.E2.目標管理_上期最終評価_自己)
        Assert.AreEqual("B", p.E2.目標管理_上期最終評価_1次)
        Assert.AreEqual("S+", p.E2.目標管理_上期最終評価)
        Assert.AreEqual("A", p.E2.目標管理_下期最終評価_自己)
        Assert.AreEqual("C", p.E2.目標管理_下期最終評価_1次)
        Assert.AreEqual("B", p.E2.目標管理_下期最終評価)
        Assert.AreEqual("B", p.E2.コンピテンシー_最終評価_自己)
        Assert.AreEqual("A", p.E2.コンピテンシー_最終評価_1次)
        Assert.AreEqual("B", p.E2.コンピテンシー_最終評価)
        Assert.AreEqual("A", p.E2.コアバリュー_最終評価_自己)
        Assert.AreEqual("A", p.E2.コアバリュー_最終評価)
        Assert.AreEqual(New Decimal(3.2), p.E2.総合点)
        Assert.AreEqual("A", p.E2.総合評価)

        ' 総合評価
        Assert.AreEqual(New Decimal(1.2), p.F.目標管理_上期ウエイト点数)
        Assert.AreEqual(New Decimal(0.9), p.F.目標管理_上期ウエイト点数1)
        Assert.AreEqual(New Decimal(1.5), p.F.目標管理_上期ウエイト点数2)
        Assert.AreEqual(New Decimal(0.6), p.F.目標管理_下期ウエイト点数)
        Assert.AreEqual(New Decimal(0.6), p.F.目標管理_下期ウエイト点数1)
        Assert.AreEqual(New Decimal(0.6), p.F.目標管理_下期ウエイト点数2)
        Assert.AreEqual(New Decimal(0.8), p.F.コアバリュー_ウエイト点数)
        Assert.AreEqual(New Decimal(1), p.F.コアバリュー_ウエイト点数1)
        Assert.AreEqual(New Decimal(0.6), p.F.コアバリュー_ウエイト点数2)
        Assert.AreEqual(New Decimal(0.6), p.F.コンピテンシー_ウエイト点数)
        Assert.AreEqual(New Decimal(0.7), p.F.コンピテンシー_ウエイト点数1)
        Assert.AreEqual(New Decimal(0.5), p.F.コンピテンシー_ウエイト点数2)
        Assert.AreEqual(New Decimal(3.2), p.F.総合点)
        Assert.AreEqual(New Decimal(3.2), p.F.総合点1)
        Assert.AreEqual(New Decimal(3.2), p.F.総合点2)
        Assert.AreEqual("A", p.F.総合評価)
    End Function
End Class

