Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net

Public Class HistorySQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("HistorySQL")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    Class AssessmentModel
        Public Property C As キャリアパス
        Public Property A As 年度評価個人設定
        Public Property P As 年度評価個人進捗
        Public Property I As 年度総合評価
    End Class

    ' [get] 進捗
    Public Async Function GetAssessmentsAsync(corpSEQ As Integer, year As Integer, userSEQ As Integer) As Task(Of List(Of AssessmentModel))
        Dim subQuery = From c In db.キャリアパス
                       Where c.事業所SEQ = corpSEQ
                       Where c.年度 = year

        Dim query = From progress In db.年度評価個人進捗
                    Join setting In db.年度評価個人設定 On progress.年度評価個人設定Id Equals setting.Id
                    Join careerPath In subQuery On setting.キャリアパスId Equals careerPath.Id
                    Group Join
                        integrated In db.年度総合評価 On
                        setting.評価対象者SEQ Equals integrated.評価対象者SEQ And
                        careerPath.年度 Equals integrated.年度 Into
                        integrated = Group From integratedResult In integrated.DefaultIfEmpty()
                    Where setting.一次評価者SEQ = userSEQ Or setting.二次評価者SEQ = userSEQ
                    Select New AssessmentModel With {
                        .C = careerPath,
                        .A = setting,
                        .P = progress,
                        .I = integratedResult
                    }

        Dim list = Await query.ToListAsync

        list = list.
            OrderBy(Function(m) m.A.評価対象者SEQ).
            ThenBy(Function(m) m.C.年度).
            ThenBy(Function(m) m.C.評価回数).
            ToList

        Return list
    End Function
End Class

