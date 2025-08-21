Imports PersonnelAssessmentSystem
Imports System.Web

<TestClass()>
Public Class 支払計算
    Private db As ApplicationDbContext = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private assessmentUtil As AssessmentUtil
    Private assessmentUserUtil As AssessmentUserUtil

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        assessmentUtil = New AssessmentUtil(db, dataSet)
        assessmentUserUtil = New AssessmentUserUtil(db, dataSet)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン1() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン1設定_総合評価1回_目標評価1回()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(7010000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(7020000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.半期)
        Assert.AreEqual(15842000, user.年間)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン1_調整給マイナス() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン1設定_総合評価1回_目標評価1回()
        Dim 年度評価個人設定Id = dataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Dim 調整給額 = -40000
        Dim 調整賞与1 = -1200000
        Dim 調整賞与2 = -1300000
        Await assessmentUserUtil.調整賞与設定(年度評価個人設定Id, 調整給額, 調整賞与1, 調整賞与2)

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(21900, user.評価一覧(0).連動)
        Assert.AreEqual(調整給額, user.評価一覧(0).調整給額)
        Assert.AreEqual(調整賞与1, user.評価一覧(0).調整賞与1)
        Assert.AreEqual(調整賞与2, user.評価一覧(0).調整賞与2)
        Assert.AreEqual(91900, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(5800000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(5700000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.半期)
        Assert.AreEqual(12602800, user.年間)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン1_賞与100円単位に切り上げ() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン1設定_総合評価1回_目標評価1回()

        ' - 賞与を変更
        Dim 会計賞与ステージリスト = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計賞与ステージリスト
        Dim 会計賞与ステージ = 会計賞与ステージリスト.First(Function(m) m.ステージコード = 1)
        会計賞与ステージ.賞与金額基準 = 1234567
        Await db.SaveChangesAsync()

        ' - 会計賞与ステージ係数を変更
        Dim 会計賞与ステージ係数リスト = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計賞与ステージ係数リスト
        Dim 会計賞与ステージ係数 = 会計賞与ステージ係数リスト.First(Function(m) m.ステージコード = 1 And m.グレードNo = 7)
        会計賞与ステージ係数.係数 = 1.33
        Await db.SaveChangesAsync()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(1642000, user.評価一覧(0).調整含まない賞与_上期)
        Assert.AreEqual(1642000, user.評価一覧(0).調整含まない賞与_下期)
        Assert.AreEqual(1652000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(1662000, user.評価一覧(0).計算支払.調整含む賞与_下期)
    End Function


    <TestMethod()>
    Public Async Function 支払検証_パターン2() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン2設定_総合評価1回_目標評価1回_コンピテンシー()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(7010000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(7020000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.半期)
        Assert.AreEqual(15842000, user.年間)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン3() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(7010000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(7020000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.半期)
        Assert.AreEqual(15842000, user.年間)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン3_月賞与() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(310000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(320000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.半期)
        Assert.AreEqual(2442000, user.年間)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン4() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン4設定_総合評価2回_目標評価1回_コンピテンシー_コアバリュー()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId1)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(5010000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(5020000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(10936000, user.評価一覧(0).計算支払.半期)

        Assert.AreEqual(100000, user.評価一覧(1).基本給)
        Assert.AreEqual(10000, user.評価一覧(1).固定)
        Assert.AreEqual(151000, user.評価一覧(1).調整給含む給与)
        Assert.AreEqual(5010000, user.評価一覧(1).計算支払.調整含む賞与_上期)
        Assert.AreEqual(5020000, user.評価一覧(1).計算支払.調整含む賞与_下期)
        Assert.AreEqual(10936000, user.評価一覧(1).計算支払.半期)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン5() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId1)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(5010000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(5020000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(10936000, user.評価一覧(0).計算支払.半期)

        Assert.AreEqual(100000, user.評価一覧(1).基本給)
        Assert.AreEqual(10000, user.評価一覧(1).固定)
        Assert.AreEqual(151000, user.評価一覧(1).調整給含む給与)
        Assert.AreEqual(5010000, user.評価一覧(1).計算支払.調整含む賞与_上期)
        Assert.AreEqual(5020000, user.評価一覧(1).計算支払.調整含む賞与_下期)
        Assert.AreEqual(10936000, user.評価一覧(1).計算支払.半期)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン5_テーブル_1回目上期支払なし_2回目下期支払なし() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_TABLE, 3, False, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_TABLE, 3, True, False, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId1)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(5020000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(5926000, user.評価一覧(0).計算支払.半期)

        Assert.AreEqual(100000, user.評価一覧(1).基本給)
        Assert.AreEqual(10000, user.評価一覧(1).固定)
        Assert.AreEqual(151000, user.評価一覧(1).調整給含む給与)
        Assert.AreEqual(5010000, user.評価一覧(1).計算支払.調整含む賞与_上期)
        Assert.AreEqual(0, user.評価一覧(1).計算支払.調整含む賞与_下期)
        Assert.AreEqual(5916000, user.評価一覧(1).計算支払.半期)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン5_月賞与() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        ' 上期賞与支払を0にする
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        ' 下期賞与支払を0にする
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_MONTH, 6, True, True, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId1)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(310000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(1216000, user.評価一覧(0).計算支払.半期)

        Assert.AreEqual(100000, user.評価一覧(1).基本給)
        Assert.AreEqual(10000, user.評価一覧(1).固定)
        Assert.AreEqual(151000, user.評価一覧(1).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(1).計算支払.調整含む賞与_上期)
        Assert.AreEqual(610000, user.評価一覧(1).計算支払.調整含む賞与_下期)
        Assert.AreEqual(1516000, user.評価一覧(1).計算支払.半期)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン5_月賞与_1回目支払なし() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        ' 上期賞与支払を0にする
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_MONTH, 3, True, True, False, True)
        ' 下期賞与支払を0にする
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId1)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(906000, user.評価一覧(0).計算支払.半期)

        Assert.AreEqual(100000, user.評価一覧(1).基本給)
        Assert.AreEqual(10000, user.評価一覧(1).固定)
        Assert.AreEqual(151000, user.評価一覧(1).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(1).計算支払.調整含む賞与_上期)
        Assert.AreEqual(310000, user.評価一覧(1).計算支払.調整含む賞与_下期)
        Assert.AreEqual(1216000, user.評価一覧(1).計算支払.半期)
    End Function

    <TestMethod()>
    Public Async Function 支払検証_パターン5_月賞与_2回目支払なし() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        ' 上期賞与支払を0にする
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        ' 下期賞与支払を0にする
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_MONTH, 3, True, True, True, False)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId1)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(151000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(310000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(1216000, user.評価一覧(0).計算支払.半期)

        Assert.AreEqual(100000, user.評価一覧(1).基本給)
        Assert.AreEqual(10000, user.評価一覧(1).固定)
        Assert.AreEqual(151000, user.評価一覧(1).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(1).計算支払.調整含む賞与_上期)
        Assert.AreEqual(0, user.評価一覧(1).計算支払.調整含む賞与_下期)
        Assert.AreEqual(906000, user.評価一覧(1).計算支払.半期)
    End Function
End Class

<TestClass()>
Public Class 賞与支払計算
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private assessmentUtil As AssessmentUtil

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        assessmentUtil = New AssessmentUtil(db, dataSet)
    End Function

    <TestMethod()>
    Public Async Function _1回目賞与支払_パターン3_テーブル賞与() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetFirstBonusAsync(careerPathId, userSEQ)

        ' 検証
        Assert.AreEqual(7010000, bonus)
    End Function

    <TestMethod()>
    Public Async Function _1回目賞与支払_パターン3_月賞与() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetFirstBonusAsync(careerPathId, userSEQ)

        ' 検証
        Assert.AreEqual(310000, bonus)
    End Function

    <TestMethod()>
    Public Async Function _2回目賞与支払_パターン3_テーブル賞与() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetSecondBonusAsync(careerPathId, userSEQ)

        ' 検証
        Assert.AreEqual(7020000, bonus)
    End Function

    <TestMethod()>
    Public Async Function _2回目賞与支払_パターン3_月賞与() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetSecondBonusAsync(careerPathId, userSEQ)

        ' 検証
        Assert.AreEqual(320000, bonus)
    End Function

    <TestMethod()>
    Public Async Function _1回目賞与支払_パターン5_テーブル賞与() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetFirstBonusAsync(careerPathId1, userSEQ)

        ' 検証
        Assert.AreEqual(10030000, bonus)
    End Function


    <TestMethod()>
    Public Async Function _1回目賞与支払_パターン5_月賞与() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetFirstBonusAsync(careerPathId1, userSEQ)

        ' 検証
        Assert.AreEqual(310000, bonus)
    End Function

    <TestMethod()>
    Public Async Function _2回目賞与支払_パターン5_テーブル賞与() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_TABLE, 3, True, True, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetSecondBonusAsync(careerPathId1, userSEQ)

        ' 検証
        Assert.AreEqual(10030000, bonus)
    End Function

    <TestMethod()>
    Public Async Function _2回目賞与支払_パターン5_月賞与() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim userSEQ = dataSet.ユーザデータセット.評価対象者.Id
        Dim bonus = Await paymentSQL.GetSecondBonusAsync(careerPathId1, userSEQ)

        ' 検証
        Assert.AreEqual(310000, bonus)
    End Function
End Class

<TestClass()>
Public Class 個人支払計算
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private assessmentUtil As AssessmentUtil

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        assessmentUtil = New AssessmentUtil(db, dataSet)
    End Function

    <TestMethod()>
    Public Async Function 個人年度評価_パターン3_業務手当なし_調整給無し() As Task
        ' 準備
        Dim careerPathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId = dataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.個人年度評価設定(assessmentEmployeeId, 1, 1, False, False)
        Await assessmentUtil.パターン3設定_総合評価1回_全項目()

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(110000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(300000, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(300000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.半期)
        Assert.AreEqual(1920000, user.年間)
    End Function

    <TestMethod()>
    Public Async Function 個人年度評価_パターン5_業務手当なし_調整給無し() As Task
        ' 準備
        Dim careerPathId1 = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim careerPathId2 = dataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId1 = dataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Dim assessmentEmployeeId2 = dataSet.評価2回目.アセスメントデータセット.年度評価個人設定.Id
        Await assessmentUtil.キャリアパス支払設定(careerPathId1, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.キャリアパス支払設定(careerPathId2, G.BONUS_TYPE_MONTH, 3, True, True, True, True)
        Await assessmentUtil.個人年度評価設定(assessmentEmployeeId1, 1, 1, False, False)
        Await assessmentUtil.個人年度評価設定(assessmentEmployeeId2, 1, 1, False, False)
        Await assessmentUtil.パターン5設定_総合評価2回_全項目

        ' 実行
        Dim paymentSQL = New PaymentSQL(db)
        Dim users = Await paymentSQL.ListEmployeePaymentAsync(careerPathId1)
        Dim user = users.First(Function(m) m.氏名 = "姓 評価対象者")

        ' 検証
        Assert.AreEqual(100000, user.評価一覧(0).基本給)
        Assert.AreEqual(10000, user.評価一覧(0).固定)
        Assert.AreEqual(110000, user.評価一覧(0).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(0).計算支払.調整含む賞与_上期)
        Assert.AreEqual(300000, user.評価一覧(0).計算支払.調整含む賞与_下期)
        Assert.AreEqual(960000, user.評価一覧(0).計算支払.半期)

        Assert.AreEqual(100000, user.評価一覧(1).基本給)
        Assert.AreEqual(10000, user.評価一覧(1).固定)
        Assert.AreEqual(110000, user.評価一覧(1).調整給含む給与)
        Assert.AreEqual(0, user.評価一覧(1).計算支払.調整含む賞与_上期)
        Assert.AreEqual(300000, user.評価一覧(1).計算支払.調整含む賞与_下期)
        Assert.AreEqual(960000, user.評価一覧(1).計算支払.半期)
    End Function

End Class

