Imports PersonnelAssessmentSystem

Public Class AssessmentUserUtil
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
End Class
