Imports PersonnelAssessmentSystem

Public Class PaymentUtil
    Private db As ApplicationDbContext
    Private DataSet As CompanyDataSet

    Sub New(db As ApplicationDbContext, dataSet As CompanyDataSet)
        Me.db = db
        Me.DataSet = dataSet
    End Sub

    Public Async Function 調整賞与設定(id As Integer, 調整給額 As Integer, 調整賞与1 As Integer, 調整賞与2 As Integer) As Task
        Dim a = Await db.年度評価個人設定.FindAsync(id)
        a.調整給額 = 調整給額
        a.調整賞与1 = 調整賞与1
        a.調整賞与2 = 調整賞与2
        Await db.SaveChangesAsync()
    End Function

    Public Async Function 会計連動手当設定(
        id As Integer,
        労働基準時間 As Integer,
        時間外労働時間 As Integer,
        時間外労働時間2 As Integer,
        割増率 As Decimal,
        割増率2 As Decimal
    ) As Task
        Dim a = Await db.会計連動手当.FindAsync(id)
        a.労働基準時間 = 労働基準時間
        a.時間外労働時間 = 時間外労働時間
        a.時間外労働時間2 = 時間外労働時間2
        a.割増率 = 割増率
        a.割増率2 = 割増率2
        Await db.SaveChangesAsync()
    End Function
End Class

