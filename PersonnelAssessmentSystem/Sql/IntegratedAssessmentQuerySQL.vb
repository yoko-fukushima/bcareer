Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.Exception
Imports log4net
Imports System.Transactions
Imports System.Data.Entity
Imports Microsoft.AspNet.Identity

Public Class IntegratedAssessmentQuerySQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("IntegratedAssessmentQuerySQL")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    ' [get] 総合評価 DB
    Public Async Function GetAssessmentDbAsync(year As Integer, userSEQ As Integer) As Task(Of 年度総合評価)
        Dim a = Await db.年度総合評価.FindAsync(year, userSEQ)

        If a Is Nothing Then
            Throw New ResourceNotFoundException("総合評価が存在しません。")
        End If

        Return a
    End Function

    ' [get] 総合評価 DB
    Public Async Function GetPrevRecentAssessmentDbAsync(baseYear As Integer, userSEQ As Integer) As Task(Of 年度総合評価)
        Dim q = From ia In db.年度総合評価
                Where ia.年度 < baseYear
                Where ia.評価対象者SEQ = userSEQ
                Order By ia.年度 Descending

        Dim a = Await q.FirstOrDefaultAsync

        If a Is Nothing Then
            Throw New ResourceNotFoundException("総合評価が存在しません。")
        End If

        Return a
    End Function
End Class

