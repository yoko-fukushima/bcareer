Imports PersonnelAssessmentSystem

<TestClass()>
Public Class 支払ユーティリティ
    Private db = New ApplicationDbContext
    Private dataSet As CompanyDataSet
    Private paymentLib As PaymentLib
    Private paymentUtil As PaymentUtil

    <TestInitialize>
    Public Async Function TestInitialize() As Task
        dataSet = Await BaseDataSetCreator.CreateCompanyDataSet(db)
        paymentLib = New PaymentLib(db)
        paymentUtil = New PaymentUtil(db, dataSet)
    End Function

    <TestMethod()>
    Public Async Function 会計連動手当設定_割増率_0_割増率2_0() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim dynamicAllowanceId = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計連動手当リスト(0).Id

        ' 実行
        Await paymentUtil.会計連動手当設定(dynamicAllowanceId, 160, 40, 40, 0, 0)
        Await paymentLib.Init(careerpathId)
        Dim value = paymentLib.CalculateDynamicAllowance(True, dynamicAllowanceId, 100000, 0, 0)

        ' 検証
        Assert.AreEqual(0, value)
    End Function

    <TestMethod()>
    Public Async Function 会計連動手当設定_割増率_125_割増率2_150() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim dynamicAllowanceId = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計連動手当リスト(0).Id

        ' 実行
        Await paymentUtil.会計連動手当設定(dynamicAllowanceId, 160, 40, 40, 1.25, 1.5)
        Await paymentLib.Init(careerpathId)
        Dim value = paymentLib.CalculateDynamicAllowance(True, dynamicAllowanceId, 100000, 0, 0)

        ' 検証
        Assert.AreEqual(68800, value)
    End Function

    <TestMethod()>
    Public Async Function 会計連動手当設定_割増率_0_割増率2_150() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim dynamicAllowanceId = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計連動手当リスト(0).Id

        ' 実行
        Await paymentUtil.会計連動手当設定(dynamicAllowanceId, 160, 40, 40, 0, 1.5)
        Await paymentLib.Init(careerpathId)
        Dim value = paymentLib.CalculateDynamicAllowance(True, dynamicAllowanceId, 100000, 0, 0)

        ' 検証
        Assert.AreEqual(37500, value)
    End Function

    <TestMethod()>
    Public Async Function 会計連動手当設定_割増率_125_割増率2_0() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim dynamicAllowanceId = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計連動手当リスト(0).Id

        ' 実行
        Await paymentUtil.会計連動手当設定(dynamicAllowanceId, 160, 40, 40, 1.25, 0)
        Await paymentLib.Init(careerpathId)
        Dim value = paymentLib.CalculateDynamicAllowance(True, dynamicAllowanceId, 100000, 0, 0)

        ' 検証
        Assert.AreEqual(31300, value)
    End Function

    <TestMethod()>
    Public Async Function 会計連動手当設定_時間外労働時間_0_時間外労働時間2_0() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim dynamicAllowanceId = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計連動手当リスト(0).Id

        ' 実行
        Await paymentUtil.会計連動手当設定(dynamicAllowanceId, 160, 0, 0, 1.25, 1.5)
        Await paymentLib.Init(careerpathId)
        Dim value = paymentLib.CalculateDynamicAllowance(True, dynamicAllowanceId, 100000, 0, 0)

        ' 検証
        Assert.AreEqual(0, value)
    End Function

    <TestMethod()>
    Public Async Function 会計連動手当設定_固定手当_調整給() As Task
        ' 準備
        Dim careerpathId = dataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim dynamicAllowanceId = dataSet.評価1回目.キャリアパスデータセット.支払データセット.会計連動手当リスト(0).Id

        ' 実行
        Await paymentUtil.会計連動手当設定(dynamicAllowanceId, 160, 40, 40, 1.25, 1.5)
        Await paymentLib.Init(careerpathId)
        Dim value = paymentLib.CalculateDynamicAllowance(True, dynamicAllowanceId, 60000, 20000, 20000)

        ' 検証
        Assert.AreEqual(68800, value)
    End Function
End Class

