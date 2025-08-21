Imports PersonnelAssessmentSystem

<TestClass()>
Public Class CalcUtilTest

    <TestInitialize>
    Public Sub TestInitialize()
    End Sub

    <TestMethod()>
    Public Sub _10の位切り上げ_360円の時400円になるか()
        Dim v = CalcUtil.Roundup100(360)

        Assert.AreEqual(400, v)
    End Sub

    <TestMethod()>
    Public Sub _10の位切り上げ_653円の時700円になるか()
        Dim v = CalcUtil.Roundup100(653)

        Assert.AreEqual(700, v)
    End Sub

    <TestMethod()>
    Public Sub _10の位切り上げ_532円の時600()
        Dim v = CalcUtil.Roundup100(532)

        Assert.AreEqual(600, v)
    End Sub

    <TestMethod()>
    Public Sub _1の位切り上げ_360円の時360円になるか()
        Dim v = CalcUtil.Roundup10(360)

        Assert.AreEqual(360, v)
    End Sub

    <TestMethod()>
    Public Sub _1の位切り上げ_354円の時360()
        Dim v = CalcUtil.Roundup10(354)

        Assert.AreEqual(360, v)
    End Sub

    <TestMethod()>
    Public Sub _1の位切り上げ_355円の時360()
        Dim v = CalcUtil.Roundup10(355)

        Assert.AreEqual(360, v)
    End Sub
End Class

