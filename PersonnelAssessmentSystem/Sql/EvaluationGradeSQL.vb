Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class EvaluationGradeSQL
    Private Class Grade
        Public ReadOnly No As Integer
        Public ReadOnly 名前 As String
        Public ReadOnly 下限点数 As Double
        Public ReadOnly 点数 As Double
        Public ReadOnly 定義 As String

        Sub New(no As Integer, 名前 As String, underScore As Double, Optional score As Double = 0)
            Me.No = no
            Me.名前 = 名前
            下限点数 = underScore
            点数 = score
        End Sub
    End Class

    Private ReadOnly logger As ILog = LogManager.GetLogger("EvaluationGradeSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly grades9 As List(Of Grade)
    Private ReadOnly gradeTargets9 As List(Of Grade)
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly evaluationGradeTotalSQL As EvaluationGradeTotalSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
        evaluationGradeTotalSQL = New EvaluationGradeTotalSQL(db)

        grades9 = New List(Of Grade)
        grades9.Add(New Grade(1, "C", 0, 1))
        grades9.Add(New Grade(2, "B", 1.7, 2))
        grades9.Add(New Grade(3, "B+", 2.7, 3))
        grades9.Add(New Grade(4, "A-", 3.7, 4))
        grades9.Add(New Grade(5, "A", 4.5, 5))
        grades9.Add(New Grade(6, "A+", 5.5, 6))
        grades9.Add(New Grade(7, "S", 6.5, 7))
        grades9.Add(New Grade(8, "S+", 7.5, 8))
        grades9.Add(New Grade(9, "SS", 8.5, 9))

        gradeTargets9 = New List(Of Grade)
        gradeTargets9.Add(New Grade(1, "C", 0, 1))
        gradeTargets9.Add(New Grade(2, "B", 35, 2))
        gradeTargets9.Add(New Grade(3, "B+", 45, 3))
        gradeTargets9.Add(New Grade(4, "A-", 55, 4))
        gradeTargets9.Add(New Grade(5, "A", 65, 5))
        gradeTargets9.Add(New Grade(6, "A+", 75, 6))
        gradeTargets9.Add(New Grade(7, "S", 85, 7))
        gradeTargets9.Add(New Grade(8, "S+", 95, 8))
        gradeTargets9.Add(New Grade(9, "SS", 105, 9))
    End Sub

    ' [list] 目標上期 DB
    Public Async Function ListTargetFirstDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 評価グレード目標上期))
        Dim items = Await (From grades In db.評価グレード目標上期
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] 目標下期 DB
    Public Async Function ListTargetSecondDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 評価グレード目標下期))
        Dim items = Await (From grades In db.評価グレード目標下期
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] コンピテンシー DB
    Public Async Function ListCompetencyDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 評価グレードコンピテンシー))
        Dim items = Await (From grades In db.評価グレードコンピテンシー
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] コンピテンシートータル DB
    Public Async Function ListCompetencyTotalDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 評価グレードコンピテンシートータル))
        Dim items = Await (From grades In db.評価グレードコンピテンシートータル
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] コアバリュー DB
    Public Async Function ListCoreValueDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 評価グレードコアバリュー))
        Dim items = Await (From grades In db.評価グレードコアバリュー
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] 総合 DB
    Public Async Function ListTotalDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of 評価グレード総合))
        Dim items = Await (From grades In db.評価グレード総合
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] グレード
    Public Async Function ListGradeAsync(careerPathId As Integer) As Task(Of EvaluationGradeAllViewModel)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim maxRecord = Await evaluationGradeTotalSQL.GetMaxGradeGeneralEvaluation(careerPathId)
        If maxRecord.ステージコード < G.MAX_STAGE_COUNT Then
            Await evaluationGradeTotalSQL.CreateAdditionalGradeAsync(careerPathId, maxRecord.ステージコード)
        End If

        Dim 目標上期 = Await ListTargetFirstAsync(careerPathId, c.目標評価グレード数)
        Dim 目標下期 = Await ListTargetSecondAsync(careerPathId, c.目標評価グレード数)
        Dim コンピテンシー = Await ListCompetencyAsync(careerPathId, c.コンピテンシー評価グレード数)
        Dim コンピテンシートータル = Await ListCompetencyTotalAsync(careerPathId, c.コンピテンシートータル評価グレード数)
        Dim コアバリュー = Await ListCoreValueAsync(careerPathId, c.コアバリュー評価グレード数)
        Dim 総合 = Await ListTotalAsync(careerPathId, c.総合評価グレード数)

        Dim 総合ステージ = Await evaluationGradeTotalSQL.ListTotalStageAsync(careerPathId, c.ステージ数, c.総合評価グレード数, 総合.Grades)

        Dim v = New EvaluationGradeAllViewModel With {
            .CareerPathId = careerPathId,
            .目標上期 = 目標上期,
            .目標下期 = 目標下期,
            .コンピテンシー = コンピテンシー,
            .コンピテンシートータル = コンピテンシートータル,
            .コアバリュー = コアバリュー,
            .総合 = 総合,
            .総合ステージ = 総合ステージ
        }

        Return v
    End Function

    ' [list] 目標上期
    Public Async Function ListTargetFirstAsync(careerPathId As Integer, max As Integer) As Task(Of EvaluationScoreGradesViewModel)
        Dim grades = Await ListTargetFirstDbAsync(careerPathId, max)

        Dim g = New List(Of EvaluationScoreGradeViewModel)
        For Each grade In grades
            g.Add(New EvaluationScoreGradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義
            })
        Next

        Dim v = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] 目標下期
    Public Async Function ListTargetSecondAsync(careerPathId As Integer, max As Integer) As Task(Of EvaluationScoreGradesViewModel)
        Dim grades = Await ListTargetSecondDbAsync(careerPathId, max)

        Dim g = New List(Of EvaluationScoreGradeViewModel)
        For Each grade In grades
            g.Add(New EvaluationScoreGradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義
            })
        Next

        Dim v = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] コンピテンシー DB
    Public Async Function ListCompetencyAsync(careerPathId As Integer, max As Integer) As Task(Of EvaluationScoreGradesViewModel)
        Dim grades = Await ListCompetencyDbAsync(careerPathId, max)

        Dim g = New List(Of EvaluationScoreGradeViewModel)
        For Each grade In grades
            g.Add(New EvaluationScoreGradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義
            })
        Next

        Dim v = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] コンピテンシートータル
    Public Async Function ListCompetencyTotalAsync(careerPathId As Integer, max As Integer) As Task(Of EvaluationScoreGradesViewModel)
        Dim grades = Await ListCompetencyTotalDbAsync(careerPathId, max)

        Dim g = New List(Of EvaluationScoreGradeViewModel)
        For Each grade In grades
            g.Add(New EvaluationScoreGradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義
            })
        Next

        Dim v = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] コアバリュー
    Public Async Function ListCoreValueAsync(careerPathId As Integer, max As Integer) As Task(Of EvaluationScoreGradesViewModel)
        Dim grades = Await ListCoreValueDbAsync(careerPathId, max)

        Dim g = New List(Of EvaluationScoreGradeViewModel)
        For Each grade In grades
            g.Add(New EvaluationScoreGradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義
            })
        Next

        Dim v = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] 総合
    Public Async Function ListTotalAsync(careerPathId As Integer, max As Integer) As Task(Of EvaluationGradesViewModel)
        Dim grades = Await ListTotalDbAsync(careerPathId, max)

        Dim g = New List(Of EvaluationGradeViewModel)
        For Each grade In grades
            g.Add(New EvaluationGradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数
            })
        Next

        Dim v = New EvaluationGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    Public Async Function CreateGradeAsync(careerPathId As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await CreateTargetFirstAsync(careerPathId)
            Await CreateTargetSecondAsync(careerPathId)
            Await CreateCompetencyAsync(careerPathId)
            Await CreateCompetencyTotalAsync(careerPathId)
            Await CreateCoreValueAsync(careerPathId)
            Await CreateTotalAsync(careerPathId)
            Await evaluationGradeTotalSQL.CreateTotalAsync(careerPathId)

            transaction.Complete()
        End Using
    End Function

    ' [create] 目標上期
    Private Async Function CreateTargetFirstAsync(careerPathId As Integer) As Task
        For Each grade In gradeTargets9
            db.評価グレード目標上期.Add(New 評価グレード目標上期 With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' [create] 上期目標 9枠へ拡張
    ''' </summary>
    ''' <param name="careerPathId"></param>
    ''' <param name="index"></param>
    ''' <returns></returns>
    Public Async Function CreateTargetFirst_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In gradeTargets9
            If i > index - 1 Then
                db.評価グレード目標上期.Add(New 評価グレード目標上期 With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .下限点数 = grade.下限点数,
                    .点数 = grade.点数,
                    .定義 = grade.定義,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            End If
            i += 1
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [create] 目標下期
    Private Async Function CreateTargetSecondAsync(careerPathId As Integer) As Task
        For Each grade In gradeTargets9
            db.評価グレード目標下期.Add(New 評価グレード目標下期 With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' [create] 下期目標 9枠へ拡張
    ''' </summary>
    ''' <param name="careerPathId"></param>
    ''' <param name="index"></param>
    ''' <returns></returns>
    Public Async Function CreateTargetSecond_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In gradeTargets9
            If i > index - 1 Then
                db.評価グレード目標下期.Add(New 評価グレード目標下期 With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .下限点数 = grade.下限点数,
                    .点数 = grade.点数,
                    .定義 = grade.定義,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            End If
            i += 1
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [create] コンピテンシー
    Private Async Function CreateCompetencyAsync(careerPathId As Integer) As Task
        For Each grade In grades9
            db.評価グレードコンピテンシー.Add(New 評価グレードコンピテンシー With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' [create] コンピテンシー 9枠へ拡張
    ''' </summary>
    ''' <param name="careerPathId"></param>
    ''' <param name="index"></param>
    ''' <returns></returns>
    Public Async Function CreateCompetency_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In grades9
            If i > index - 1 Then
                db.評価グレードコンピテンシー.Add(New 評価グレードコンピテンシー With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .下限点数 = grade.下限点数,
                    .点数 = grade.点数,
                    .定義 = grade.定義,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            End If
            i += 1
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [create] コンピテンシートータル
    Private Async Function CreateCompetencyTotalAsync(careerPathId As Integer) As Task
        For Each grade In grades9
            db.評価グレードコンピテンシートータル.Add(New 評価グレードコンピテンシートータル With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' [create] コンピテンシートータル 9枠へ拡張
    ''' </summary>
    ''' <param name="careerPathId"></param>
    ''' <param name="index"></param>
    ''' <returns></returns>
    Public Async Function CreateCompetencyTotal_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In grades9
            If i > index - 1 Then
                db.評価グレードコンピテンシートータル.Add(New 評価グレードコンピテンシートータル With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .下限点数 = grade.下限点数,
                    .点数 = grade.点数,
                    .定義 = grade.定義,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            End If
            i += 1
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [create] コアバリュー
    Private Async Function CreateCoreValueAsync(careerPathId As Integer) As Task
        For Each grade In grades9
            db.評価グレードコアバリュー.Add(New 評価グレードコアバリュー With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' [create] コアバリュー 9枠へ拡張
    ''' </summary>
    ''' <param name="careerPathId"></param>
    ''' <param name="index"></param>
    ''' <returns></returns>
    Public Async Function CreateCoreValue_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In grades9
            If i > index - 1 Then
                db.評価グレードコアバリュー.Add(New 評価グレードコアバリュー With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .下限点数 = grade.下限点数,
                    .点数 = grade.点数,
                    .定義 = grade.定義,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            End If
            i += 1
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [create] 総合
    Private Async Function CreateTotalAsync(careerPathId As Integer) As Task
        For Each grade In grades9
            db.評価グレード総合.Add(New 評価グレード総合 With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' [create] 総合 9枠へ拡張
    ''' </summary>
    ''' <param name="careerPathId"></param>
    ''' <param name="index"></param>
    ''' <returns></returns>
    Public Async Function CreateTotal_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In grades9
            If i > index - 1 Then
                db.評価グレード総合.Add(New 評価グレード総合 With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .下限点数 = grade.下限点数,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            End If
            i += 1
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] グレード
    Public Async Function UpdateGradeAsync(viewModel As EvaluationGradeAllViewModel) As Task
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(viewModel.CareerPathId)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            If c.目標達成を評価フラグ Then
                If c.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                    Await UpdateTargetFirstAsync(viewModel.目標上期, c.目標評価グレード数)
                End If
                Await UpdateTargetSecondAsync(viewModel.目標下期, c.目標評価グレード数)
            End If
            If c.コンピテンシー評価フラグ Then
                Await UpdateCompetencyAsync(viewModel.コンピテンシー, c.コンピテンシー評価グレード数)
                Await UpdateCompetencyTotalAsync(viewModel.コンピテンシートータル, c.コンピテンシートータル評価グレード数)
            End If
            If c.コアバリュー評価フラグ Then
                Await UpdateCoreValueAsync(viewModel.コアバリュー, c.コアバリュー評価グレード数)
            End If
            Await UpdateTotalAsync(viewModel.総合, c.総合評価グレード数)
            Await evaluationGradeTotalSQL.UpdateTotalStageAsync(viewModel.総合ステージ, c.ステージ数, c.総合評価グレード数)

            transaction.Complete()
        End Using
    End Function

    ' [update] 目標上期
    Private Async Function UpdateTargetFirstAsync(viewModel As EvaluationScoreGradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListTargetFirstDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, EvaluationScoreGradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.下限点数 = mapNo2grade(gradeDb.グレードNo).下限点数
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
                gradeDb.定義 = mapNo2grade(gradeDb.グレードNo).定義
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] 目標下期
    Private Async Function UpdateTargetSecondAsync(viewModel As EvaluationScoreGradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListTargetSecondDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, EvaluationScoreGradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.下限点数 = mapNo2grade(gradeDb.グレードNo).下限点数
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
                gradeDb.定義 = mapNo2grade(gradeDb.グレードNo).定義
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コンピテンシー
    Private Async Function UpdateCompetencyAsync(viewModel As EvaluationScoreGradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListCompetencyDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, EvaluationScoreGradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.下限点数 = mapNo2grade(gradeDb.グレードNo).下限点数
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
                gradeDb.定義 = mapNo2grade(gradeDb.グレードNo).定義
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コンピテンシートータル
    Private Async Function UpdateCompetencyTotalAsync(viewModel As EvaluationScoreGradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListCompetencyTotalDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, EvaluationScoreGradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.下限点数 = mapNo2grade(gradeDb.グレードNo).下限点数
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
                gradeDb.定義 = mapNo2grade(gradeDb.グレードNo).定義
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー
    Private Async Function UpdateCoreValueAsync(viewModel As EvaluationScoreGradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListCoreValueDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, EvaluationScoreGradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.下限点数 = mapNo2grade(gradeDb.グレードNo).下限点数
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
                gradeDb.定義 = mapNo2grade(gradeDb.グレードNo).定義
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] 総合
    Private Async Function UpdateTotalAsync(viewModel As EvaluationGradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListTotalDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, EvaluationGradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.下限点数 = mapNo2grade(gradeDb.グレードNo).下限点数
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteGradeAsync(careerPathId As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await DeleteTargetFirstAsync(careerPathId)
            Await DeleteTargetSecondAsync(careerPathId)
            Await DeleteCompetencyAsync(careerPathId)
            Await DeleteCompetencyTotalAsync(careerPathId)
            Await DeleteCoreValueAsync(careerPathId)
            Await DeleteTotalAsync(careerPathId)
            Await evaluationGradeTotalSQL.DeleteTotalAsync(careerPathId)

            transaction.Complete()
        End Using
    End Function

    ' [delete] 目標上期
    Private Async Function DeleteTargetFirstAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListTargetFirstDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.評価グレード目標上期.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 目標下期
    Private Async Function DeleteTargetSecondAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListTargetSecondDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.評価グレード目標下期.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コンピテンシー
    Private Async Function DeleteCompetencyAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListCompetencyDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.評価グレードコンピテンシー.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コンピテンシートータル
    Private Async Function DeleteCompetencyTotalAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListCompetencyTotalDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.評価グレードコンピテンシートータル.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コアバリュー
    Private Async Function DeleteCoreValueAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListCoreValueDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.評価グレードコアバリュー.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 総合
    Private Async Function DeleteTotalAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListTotalDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.評価グレード総合.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function CopyGradeAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await CopyTargetFirstAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyTargetSecondAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyCompetencyAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyCompetencyTotalAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyCoreValueAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyTotalAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await evaluationGradeTotalSQL.CopyTotalAsync(careerPathIdCopyFrom, careerPathIdCopyTo)

            transaction.Complete()
        End Using
    End Function

    ' [copy] 目標上期
    Private Async Function CopyTargetFirstAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListTargetFirstDbAsync(careerPathIdCopyFrom, G.MAX_GRADE_COUNT)
        For Each grade In grades
            db.評価グレード目標上期.Add(New 評価グレード目標上期 With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 目標下期
    Private Async Function CopyTargetSecondAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListTargetSecondDbAsync(careerPathIdCopyFrom, G.MAX_GRADE_COUNT)
        For Each grade In grades
            db.評価グレード目標下期.Add(New 評価グレード目標下期 With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コンピテンシー
    Private Async Function CopyCompetencyAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListCompetencyDbAsync(careerPathIdCopyFrom, G.MAX_GRADE_COUNT)
        For Each grade In grades
            db.評価グレードコンピテンシー.Add(New 評価グレードコンピテンシー With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コンピテンシートータル
    Private Async Function CopyCompetencyTotalAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListCompetencyTotalDbAsync(careerPathIdCopyFrom, G.MAX_GRADE_COUNT)
        For Each grade In grades
            db.評価グレードコンピテンシートータル.Add(New 評価グレードコンピテンシートータル With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コアバリュー
    Private Async Function CopyCoreValueAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListCoreValueDbAsync(careerPathIdCopyFrom, G.MAX_GRADE_COUNT)
        For Each grade In grades
            db.評価グレードコアバリュー.Add(New 評価グレードコアバリュー With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .点数 = grade.点数,
                .定義 = grade.定義,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 総合
    Private Async Function CopyTotalAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListTotalDbAsync(careerPathIdCopyFrom)
        For Each grade In grades
            db.評価グレード総合.Add(New 評価グレード総合 With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .下限点数 = grade.下限点数,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function
End Class

