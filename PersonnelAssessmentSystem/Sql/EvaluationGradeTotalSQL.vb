Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class EvaluationGradeTotalSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("EvaluationGradeTotalSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly stagesGrades As List(Of List(Of Integer))

    Sub New(db)
        Me.db = db
        stagesGrades = New List(Of List(Of Integer)) From {
            New List(Of Integer) From {0, 1, 2, 3, 4, 5, 6, 7, 8},   ' 01
            New List(Of Integer) From {0, 1, 2, 3, 4, 5, 6, 7, 8},   ' 02
            New List(Of Integer) From {-1, 0, 2, 3, 4, 5, 6, 7, 8},  ' 03
            New List(Of Integer) From {-2, 0, 2, 3, 4, 5, 6, 7, 8},  ' 04
            New List(Of Integer) From {-3, -1, 2, 3, 4, 5, 6, 7, 8}, ' 05
            New List(Of Integer) From {-4, -2, 2, 3, 4, 5, 6, 7, 8}, ' 06
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 07
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 08
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 09
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 10
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 11
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 12
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 13
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}, ' 14
            New List(Of Integer) From {-5, -3, 2, 3, 4, 5, 6, 7, 8}  ' 15
        }
    End Sub

    ' [list] 総合 ステージ DB
    Public Async Function ListTotalStageDbAsync(
        careerPathId As Integer,
        Optional maxStage As Integer = G.MAX_STAGE_COUNT,
        Optional maxGrade As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 評価グレード総合ステージ))
        Dim items = Await (From grades In db.評価グレード総合ステージ
                           Where grades.キャリアパスId = careerPathId
                           Where grades.ステージコード <= maxStage
                           Where grades.グレードNo <= maxGrade
                           Order By grades.ステージコード, grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] 総合 ステージ グレード数 DB
    Public Async Function ListTotalStageGradeDbAsync(
        careerPathId As Integer,
        Optional maxStage As Integer = G.MAX_STAGE_COUNT,
        Optional maxGrade As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 集計結果))
        Dim items = Await (From grades In db.評価グレード総合ステージ
                           Where grades.キャリアパスId = careerPathId
                           Where grades.ステージコード <= maxStage
                           Where grades.グレードNo <= maxGrade
                           Group By grades.キャリアパスId, grades.グレードNo Into Group
                           Select New 集計結果 With {
                               .キャリアパスId = キャリアパスId,
                               .グレードNo = グレードNo,
                               .合計加算ランク = Group.Sum(Function(g) g.加算ランク)
                               }).ToListAsync()

        Return items
    End Function

    ' [list] 総合 ステージ 
    Public Async Function ListTotalStageAsync(
        careerPathId As Integer,
        maxStage As Integer,
        maxGrade As Integer,
        nameGrades As List(Of EvaluationGradeViewModel)
    ) As Task(Of EvaluationGradeTotalViewModel)
        Dim stagesGrades = Await ListTotalStageDbAsync(careerPathId, maxStage, maxGrade)
        Dim grades = stagesGrades.GroupBy(Function(s) s.グレードNo)

        Dim グレード一覧 = New List(Of EvaluationGradeTotalGradeViewModel)
        For Each grade In grades
            Dim ステージ一覧 = New List(Of EvaluationGradeTotalStageViewModel)
            For Each stage In grade
                ステージ一覧.Add(New EvaluationGradeTotalStageViewModel With {
                    .ステージコード = stage.ステージコード,
                    .加算ランク = stage.加算ランク
                })
            Next

            ' グレード名
            Dim グレード名 = ""
            Dim nameGrade = nameGrades.Find(Function(g) g.No = grade.Key)
            If nameGrade IsNot Nothing Then
                グレード名 = nameGrade.名前
            End If
            グレード一覧.Add(New EvaluationGradeTotalGradeViewModel With {
                .No = grade.Key,
                .グレード名 = グレード名,
                .ステージ一覧 = ステージ一覧
            })
        Next

        ' グレードNoの大きい順に並び替え
        グレード一覧 = グレード一覧.OrderByDescending(Function(m) m.No).ToList

        Dim v = New EvaluationGradeTotalViewModel With {
            .CareerPathId = careerPathId,
            .グレード一覧 = グレード一覧
        }

        Return v
    End Function

    ' [create] 総合 ステージ
    Public Async Function CreateTotalAsync(careerPathId As Integer) As Task
        For stageCode As Integer = 0 To stagesGrades.Count - 1
            For grade As Integer = 0 To stagesGrades(stageCode).Count - 1
                db.評価グレード総合ステージ.Add(New 評価グレード総合ステージ With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade + 1,
                    .ステージコード = stageCode + 1,
                    .加算ランク = stagesGrades(stageCode)(grade),
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            Next
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [create] 総合 ステージ 9枠へ拡張
    Public Async Function CreateTotal_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For stageCode As Integer = 0 To stagesGrades.Count - 1
            For grade As Integer = 0 To stagesGrades(stageCode).Count - 1
                If i > index - 1 Then
                    db.評価グレード総合ステージ.Add(New 評価グレード総合ステージ With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade + 1,
                    .ステージコード = stageCode + 1,
                    .加算ランク = stagesGrades(stageCode)(grade),
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                    })
                End If
            Next
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] 総合 ステージ 
    Public Async Function UpdateTotalStageAsync(viewModel As EvaluationGradeTotalViewModel, maxStage As Integer, maxGrade As Integer) As Task
        Dim stageGradesDb = Await ListTotalStageDbAsync(viewModel.CareerPathId, maxStage, maxGrade)
        Dim gradeDbs = stageGradesDb.GroupBy(Function(s) s.グレードNo)

        For Each gradeDb In gradeDbs
            Dim grade = viewModel.グレード一覧.FirstOrDefault(Function(s) s.No = gradeDb.Key)
            If grade Is Nothing Then
                Continue For
            End If

            For Each stage In grade.ステージ一覧
                Dim gDb = gradeDb.FirstOrDefault(Function(g) g.ステージコード = stage.ステージコード)
                gDb.加算ランク = stage.加算ランク
            Next
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 総合 ステージ
    Public Async Function DeleteTotalAsync(careerPathId As Integer) As Task
        Dim stageGradesDb = Await ListTotalStageDbAsync(careerPathId)

        For Each stageCodeDb In stageGradesDb
            db.評価グレード総合ステージ.Remove(stageCodeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 総合 ステージ
    Public Async Function CopyTotalAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim stageGradesDb = Await ListTotalStageDbAsync(careerPathIdCopyFrom)
        For Each g In stageGradesDb
            db.評価グレード総合ステージ.Add(New 評価グレード総合ステージ With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = g.グレードNo,
                .ステージコード = g.ステージコード,
                .加算ランク = g.加算ランク,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function GetMaxGradeGeneralEvaluation(careerPathId As Integer) As Task(Of 評価グレード総合ステージ)
        Dim maxRecord = Await db.評価グレード総合ステージ.Where(Function(x) x.キャリアパスId = careerPathId).OrderByDescending(Function(x) x.グレードNo) _
        .ThenByDescending(Function(x) x.ステージコード).FirstOrDefaultAsync()

        Return maxRecord
    End Function

    Public Async Function CreateAdditionalGradeAsync(careerPathId As Integer, addStage As Integer) As Task
        For grade As Integer = 0 To G.MAX_GRADE_COUNT - 1
            For stage As Integer = addStage To G.MAX_STAGE_COUNT - 1
                db.評価グレード総合ステージ.Add(New 評価グレード総合ステージ With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade + 1,
                .ステージコード = stage + 1,
                .加算ランク = Nothing,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
            Next
        Next

        Await db.SaveChangesAsync()
    End Function
End Class

