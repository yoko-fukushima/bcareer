Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class GradeSQL
    Private Class Grade
        Public ReadOnly No As Integer
        Public ReadOnly 名前 As String
        Public ReadOnly 点数 As Double

        Sub New(no As Integer, name As String, score As Double)
            Me.No = no
            Me.名前 = name
            Me.点数 = score
        End Sub
    End Class

    Private ReadOnly logger As ILog = LogManager.GetLogger("GradeSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly gradeTargets9 As List(Of Grade)
    Private ReadOnly grade9 As List(Of Grade)
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)

        gradeTargets9 = New List(Of Grade)
        gradeTargets9.Add(New Grade(1, "C", 1))
        gradeTargets9.Add(New Grade(2, "B", 2))
        gradeTargets9.Add(New Grade(3, "B+", 3))
        gradeTargets9.Add(New Grade(4, "A-", 4))
        gradeTargets9.Add(New Grade(5, "A", 5))
        gradeTargets9.Add(New Grade(6, "A+", 6))
        gradeTargets9.Add(New Grade(7, "S", 7))
        gradeTargets9.Add(New Grade(8, "S+", 8))
        gradeTargets9.Add(New Grade(9, "SS", 9))

        grade9 = New List(Of Grade)
        grade9.Add(New Grade(1, "C", 1))
        grade9.Add(New Grade(2, "B", 2))
        grade9.Add(New Grade(3, "B+", 3))
        grade9.Add(New Grade(4, "A-", 4))
        grade9.Add(New Grade(5, "A", 5))
        grade9.Add(New Grade(6, "A+", 6))
        grade9.Add(New Grade(7, "S", 7))
        grade9.Add(New Grade(8, "S+", 8))
        grade9.Add(New Grade(9, "SS", 9))
    End Sub

    ' [list] 目標上期 DB
    Public Async Function ListTargetFirstDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of グレード目標上期))
        Dim items = Await (From grades In db.グレード目標上期
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] 目標下期 DB
    Public Async Function ListTargetSecondDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of グレード目標下期))
        Dim items = Await (From grades In db.グレード目標下期
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] コンピテンシー DB
    Public Async Function ListCompetencyDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of グレードコンピテンシー))
        Dim items = Await (From grades In db.グレードコンピテンシー
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] コアバリュー DB
    Public Async Function ListCoreValueDbAsync(
        careerPathId As Integer,
        Optional max As Integer = G.MAX_GRADE_COUNT
    ) As Task(Of List(Of グレードコアバリュー))
        Dim items = Await (From grades In db.グレードコアバリュー
                           Where grades.キャリアパスId = careerPathId
                           Where grades.グレードNo <= max
                           Order By grades.グレードNo).ToListAsync()

        Return items
    End Function

    ' [list] 目標上期 オプション
    Public Async Function ListTargetFirstOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim grades = Await ListTargetFirstAsync(careerPathId, c.目標上期グレード数)
        Dim options = New List(Of SelectListItem)
        For Each grade In grades.Grades
            options.Add(New SelectListItem With {
                .Value = grade.No,
                .Text = grade.名前
            })
        Next

        Return options
    End Function

    ' [list] 目標下期 オプション
    Public Async Function ListTargetSecondOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim grades = Await ListTargetSecondAsync(careerPathId, c.目標下期グレード数)
        Dim options = New List(Of SelectListItem)
        For Each grade In grades.Grades
            options.Add(New SelectListItem With {
                .Value = grade.No,
                .Text = grade.名前
            })
        Next

        Return options
    End Function

    ' [list] コンピテンシー オプション
    Public Async Function ListCompetencyOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim grades = Await ListCompetencyAsync(careerPathId, c.コンピテンシーグレード数)
        Dim options = New List(Of SelectListItem)
        For Each grade In grades.Grades
            options.Add(New SelectListItem With {
                .Value = grade.No,
                .Text = grade.名前
            })
        Next

        Return options
    End Function

    ' [list] コアバリュー オプション
    Public Async Function ListCoreValueOptionsAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        Dim grades = Await ListCoreValueAsync(careerPathId, c.コアバリューグレード数)
        Dim options = New List(Of SelectListItem)
        For Each grade In grades.Grades
            options.Add(New SelectListItem With {
                .Value = grade.No,
                .Text = grade.名前
            })
        Next

        Return options
    End Function

    ' [list] グレード
    Public Async Function ListGradeAsync(careerPathId As Integer) As Task(Of GradeAllViewModel)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim 目標上期 = Await ListTargetFirstAsync(careerPathId, c.目標上期グレード数)
        Dim 目標下期 = Await ListTargetSecondAsync(careerPathId, c.目標下期グレード数)
        Dim コンピテンシー = Await ListCompetencyAsync(careerPathId, c.コンピテンシーグレード数)
        Dim コアバリュー = Await ListCoreValueAsync(careerPathId, c.コアバリューグレード数)

        Dim v = New GradeAllViewModel With {
            .CareerPathId = careerPathId,
            .目標上期 = 目標上期,
            .目標下期 = 目標下期,
            .コンピテンシー = コンピテンシー,
            .コアバリュー = コアバリュー
        }

        Return v
    End Function

    ' [list] 目標上期
    Public Async Function ListTargetFirstAsync(careerPathId As Integer, max As Integer) As Task(Of GradesViewModel)
        Dim grades = Await ListTargetFirstDbAsync(careerPathId, max)

        Dim g = New List(Of GradeViewModel)
        For Each grade In grades
            g.Add(New GradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数
            })
        Next

        Dim v = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] 目標下期
    Public Async Function ListTargetSecondAsync(careerPathId As Integer, max As Integer) As Task(Of GradesViewModel)
        Dim grades = Await ListTargetSecondDbAsync(careerPathId, max)

        Dim g = New List(Of GradeViewModel)
        For Each grade In grades
            g.Add(New GradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数
            })
        Next

        Dim v = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] コンピテンシー
    Public Async Function ListCompetencyAsync(careerPathId As Integer, max As Integer) As Task(Of GradesViewModel)
        Dim grades = Await ListCompetencyDbAsync(careerPathId, max)

        Dim g = New List(Of GradeViewModel)
        For Each grade In grades
            g.Add(New GradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数
            })
        Next

        Dim v = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [list] コアバリュー
    Public Async Function ListCoreValueAsync(careerPathId As Integer, max As Integer) As Task(Of GradesViewModel)
        Dim grades = Await ListCoreValueDbAsync(careerPathId, max)

        Dim g = New List(Of GradeViewModel)
        For Each grade In grades
            g.Add(New GradeViewModel With {
                .No = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数
            })
        Next

        Dim v = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = g
        }

        Return v
    End Function

    ' [create] グレード
    Public Async Function CreateGradeAsync(careerPathId As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await CreateTargetFirstAsync(careerPathId)
            Await CreateTargetSecondAsync(careerPathId)
            Await CreateCompetencyAsync(careerPathId)
            Await CreateCoreValueAsync(careerPathId)

            transaction.Complete()
        End Using
    End Function

    ' [create] 目標上期
    Private Async Function CreateTargetFirstAsync(careerPathId As Integer) As Task
        For Each grade In gradeTargets9
            db.グレード目標上期.Add(New グレード目標上期 With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .点数 = grade.点数,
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
                db.グレード目標上期.Add(New グレード目標上期 With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .点数 = grade.点数,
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
            db.グレード目標下期.Add(New グレード目標下期 With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .点数 = grade.点数,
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
    Public Async Function CreateTargetSecond_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In gradeTargets9
            If i > index - 1 Then
                db.グレード目標下期.Add(New グレード目標下期 With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .点数 = grade.点数,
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
        For Each grade In grade9
            db.グレードコンピテンシー.Add(New グレードコンピテンシー With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .点数 = grade.点数,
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
    Public Async Function CreateCompetency_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In gradeTargets9
            If i > index - 1 Then
                db.グレードコンピテンシー.Add(New グレードコンピテンシー With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .点数 = grade.点数,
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
        For Each grade In grade9
            db.グレードコアバリュー.Add(New グレードコアバリュー With {
                .キャリアパスId = careerPathId,
                .グレードNo = grade.No,
                .名前 = grade.名前,
                .点数 = grade.点数,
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
    Public Async Function CreateCoreValue_Extend9Async(careerPathId As Integer, index As Integer) As Task
        Dim i As Integer = 0
        For Each grade In gradeTargets9
            If i > index - 1 Then
                db.グレードコアバリュー.Add(New グレードコアバリュー With {
                    .キャリアパスId = careerPathId,
                    .グレードNo = grade.No,
                    .名前 = grade.名前,
                    .点数 = grade.点数,
                    .更新日時 = ModelUpdateUtil.GetNowTime,
                    .更新者Id = ModelUpdateUtil.GetUserID
                })
            End If
            i += 1
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] グレード
    Public Async Function UpdateGradeAsync(viewModel As GradeAllViewModel) As Task
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(viewModel.CareerPathId)

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            If c.目標達成を評価フラグ Then
                If c.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                    Await UpdateTargetFirstAsync(viewModel.目標上期, c.目標上期グレード数)
                End If
                Await UpdateTargetSecondAsync(viewModel.目標下期, c.目標下期グレード数)
            End If
            If c.コンピテンシー評価フラグ Then
                Await UpdateCompetencyAsync(viewModel.コンピテンシー, c.コンピテンシーグレード数)
            End If
            If c.コアバリュー評価フラグ Then
                Await UpdateCoreValueAsync(viewModel.コアバリュー, c.コアバリューグレード数)
            End If

            transaction.Complete()
        End Using
    End Function

    ' [update] 目標上期
    Private Async Function UpdateTargetFirstAsync(viewModel As GradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListTargetFirstDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, GradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] 目標下期
    Private Async Function UpdateTargetSecondAsync(viewModel As GradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListTargetSecondDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, GradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コンピテンシー
    Private Async Function UpdateCompetencyAsync(viewModel As GradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListCompetencyDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, GradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] コアバリュー
    Private Async Function UpdateCoreValueAsync(viewModel As GradesViewModel, max As Integer) As Task
        Dim gradesDb = Await ListCoreValueDbAsync(viewModel.CareerPathId, max)

        Dim mapNo2grade = New Dictionary(Of Integer, GradeViewModel)
        For Each grade In viewModel.Grades
            mapNo2grade(grade.No) = grade
        Next

        For Each gradeDb In gradesDb
            If mapNo2grade.ContainsKey(gradeDb.グレードNo) Then
                gradeDb.名前 = mapNo2grade(gradeDb.グレードNo).名前
                gradeDb.点数 = mapNo2grade(gradeDb.グレードNo).点数
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] グレード
    Public Async Function DeleteGradeAsync(careerPathId As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await DeleteTargetFirstAsync(careerPathId)
            Await DeleteTargetSecondAsync(careerPathId)
            Await DeleteCompetencyAsync(careerPathId)
            Await DeleteCoreValueAsync(careerPathId)

            transaction.Complete()
        End Using
    End Function

    ' [delete] 目標上期
    Private Async Function DeleteTargetFirstAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListTargetFirstDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.グレード目標上期.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 目標下期
    Private Async Function DeleteTargetSecondAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListTargetSecondDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.グレード目標下期.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コンピテンシー
    Private Async Function DeleteCompetencyAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListCompetencyDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.グレードコンピテンシー.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [delete] コアバリュー
    Private Async Function DeleteCoreValueAsync(careerPathId As Integer) As Task
        Dim gradesDb = Await ListCoreValueDbAsync(careerPathId)

        For Each gradeDb In gradesDb
            db.グレードコアバリュー.Remove(gradeDb)
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] グレード
    Public Async Function CopyGradeAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await CopyTargetFirstAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyTargetSecondAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyCompetencyAsync(careerPathIdCopyFrom, careerPathIdCopyTo)
            Await CopyCoreValueAsync(careerPathIdCopyFrom, careerPathIdCopyTo)

            transaction.Complete()
        End Using
    End Function

    ' [copy] 目標上期
    Private Async Function CopyTargetFirstAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListTargetFirstDbAsync(careerPathIdCopyFrom)

        For Each grade In grades
            db.グレード目標上期.Add(New グレード目標上期 With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 目標下期
    Private Async Function CopyTargetSecondAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListTargetSecondDbAsync(careerPathIdCopyFrom)

        For Each grade In grades
            db.グレード目標下期.Add(New グレード目標下期 With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コンピテンシー
    Private Async Function CopyCompetencyAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListCompetencyDbAsync(careerPathIdCopyFrom)

        For Each grade In grades
            db.グレードコンピテンシー.Add(New グレードコンピテンシー With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [copy] コアバリュー
    Private Async Function CopyCoreValueAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim grades = Await ListCoreValueDbAsync(careerPathIdCopyFrom)

        For Each grade In grades
            db.グレードコアバリュー.Add(New グレードコアバリュー With {
                .キャリアパスId = careerPathIdCopyTo,
                .グレードNo = grade.グレードNo,
                .名前 = grade.名前,
                .点数 = grade.点数,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function
End Class

