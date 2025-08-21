Imports System.Data.Entity
Imports System.Data.Entity.Migrations
Imports System.Threading.Tasks
Imports log4net

Public Class SettingSheetQuestionSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("SettingSheetQuestionSQL")
    Private ReadOnly db As ApplicationDbContext
    Sub New(db)
        Me.db = db
    End Sub

    Public Async Function ListSettingSheetQuestion(corpSEQ As Integer) As Task(Of List(Of SettingSheetQuestion))
        Dim settingSheetQuestions = Await (From a In db.SettingSheetQuestion Where a.corpSEQ = corpSEQ Order By a.No).ToListAsync()
        Return settingSheetQuestions
    End Function

    Public Async Function FindSettingSheetQuestion(Optional id As Integer? = Nothing, Optional corpSEQ As Integer = 0) As Task(Of SettingSheetQuestion)
        Dim settingSheetQuestions = Await (From a In db.SettingSheetQuestion Where a.Id = id And a.CorpSEQ = corpSEQ).FirstOrDefaultAsync()
        Return settingSheetQuestions
    End Function
    Public Async Function ResetSettingSheetQuestion(corpSEQ As Integer) As Task
        Dim settingSheetQuestions = Await (From a In db.SettingSheetQuestion Where a.CorpSEQ = corpSEQ).ToListAsync()
        If settingSheetQuestions.Count > 0 Then
            For Each item As SettingSheetQuestion In settingSheetQuestions
                db.SettingSheetQuestion.Remove(item)
            Next
            Await db.SaveChangesAsync()
        End If
    End Function

    Public Async Function CreateSettingSheetQuestionAsync(v As SettingSheetQuestionViewModel, corpSEQ As Integer) As Task
        Dim entity = db.SettingSheetQuestion.Add(New SettingSheetQuestion With {
        .No = v.No,
        .質問内容 = v.質問内容,
        .メンタ一 = v.メンタ一,
        .CorpSEQ = corpSEQ
        })

        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateSettingSheetQuestionAsync(v As SettingSheetQuestionViewModel, corpSEQ As Integer) As Task
        Dim entity = Await FindSettingSheetQuestion(v.Id, corpSEQ)
        If entity Is Nothing Then Return

        entity.No = v.No
        entity.質問内容 = v.質問内容
        entity.メンタ一 = v.メンタ一
        entity.CorpSEQ = corpSEQ

        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteSettingSheetQuestionAsync(id As Integer, corpSEQ As Integer) As Task
        Dim entity = Await FindSettingSheetQuestion(id, corpSEQ)
        If entity Is Nothing Then Return

        db.SettingSheetQuestion.Remove(entity)
        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateOrderNoQuestionAsync(corpSEQ As Integer) As Task
        Dim listQuestion = Await ListSettingSheetQuestion(corpSEQ)

        If listQuestion.Count > 0 Then
            For i As Integer = 0 To listQuestion.Count - 1
                For j As Integer = i + 1 To listQuestion.Count - 1
                    If listQuestion(i).No + 1 <> listQuestion(j).No Then
                        listQuestion(j).No -= 1
                    End If
                    Exit For
                Next j
            Next i
        End If

        Await db.SaveChangesAsync()

    End Function

End Class
