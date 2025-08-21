Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Data.Entity.Infrastructure

Public Class CorpPositionSQL

    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpPositionSQL")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    ' [query: list] 会社役職
    Public Function QueryListPositions(corpSEQ As Integer) As IQueryable(Of 会社役職)
        Dim query = From a In db.会社役職 Where a.事業所SEQ = corpSEQ
        Return query
    End Function

    ' [list] 会社役職 DB
    Public Async Function ListPositionsDbAsync(corpSEQ As Integer) As Task(Of List(Of 会社役職))
        Dim positions = Await QueryListPositions(corpSEQ).ToListAsync
        Return positions
    End Function

    ' [get] 会社役職 DB
    Public Async Function GetPositionDbAsync(id As Integer) As Task(Of 会社役職)
        Dim position = Await (From pos In db.会社役職 Where pos.Id = id).FirstOrDefaultAsync

        If position Is Nothing Then
            Throw New ResourceNotFoundException("会社役職が存在しません。")
        End If

        Return position
    End Function

    ' [dict] 会社役職 DB
    Public Async Function DictPositionAsync(corpSEQ As Integer) As Task(Of Dictionary(Of Integer, 会社役職))
        Dim map = New Dictionary(Of Integer, 会社役職)
        Dim positions = Await ListPositionsDbAsync(corpSEQ)
        For Each p In positions
            map(p.Id) = p
        Next

        Return map
    End Function

    ' [list] 会社役職 DB
    Public Async Function ListPositionAsync(corpSEQ As Integer) As Task(Of PositionViewModel)
        Dim positionsDb = Await ListPositionsDbAsync(corpSEQ)
        Dim position = New List(Of PositionDetailViewModel)

        For Each positionDb In positionsDb
            position.Add(New PositionDetailViewModel With {
                .Id = positionDb.Id,
                .役職コード = positionDb.役職コード,
                .役職名称 = positionDb.役職名称
            })
        Next

        Dim viewModel As New PositionViewModel With {
            .list = position
        }

        Return viewModel
    End Function

    ' [list] 会社役職 オプション
    Public Async Function ListPositionOptionsAsync(corpSEQ As Integer) As Task(Of List(Of SelectListItem))
        Dim positions = Await ListPositionAsync(corpSEQ)
        Dim options = New List(Of SelectListItem)
        For Each section In positions.list
            options.Add(New SelectListItem With {.Text = section.役職名称, .Value = section.Id})
        Next

        Return options
    End Function

    ' [get] 会社役職
    Public Async Function GetPositionAsync(id As Integer) As Task(Of PositionDetailViewModel)
        Dim position = Await GetPositionDbAsync(id)

        Dim viewModel = New PositionDetailViewModel With {
            .Id = position.Id,
            .役職コード = position.役職コード,
            .役職名称 = position.役職名称
        }

        Return viewModel
    End Function

    ' [delete] 会社役職
    Public Async Function DeletePositionAsync(id As Integer) As Task
        Try
            Dim position = Await GetPositionDbAsync(id)
            db.会社役職.Remove(position)
            Await db.SaveChangesAsync()
        Catch ex As DbUpdateException
            If SQLUtil.IsForeignkeyViolaion(ex) Then
                Throw New ErrorPageException("他で参照されているため削除できません。")
            End If
            logger.Error(ex.Message)
            Throw New ErrorPageException("削除に失敗しました。")
        End Try
    End Function

    Public Async Function UpdateOrCreatePositionAsync(corpSEQ As Integer, viewModel As PositionDetailViewModel) As Task(Of 会社役職)
        Dim dbModel As 会社役職
        If viewModel.Id = 0 Then
            ' DBモデルを作成する
            dbModel = Await Me.CreatePositionAsync(corpSEQ)
        Else
            ' DBモデルを取得する
            dbModel = Await GetPositionDbAsync(viewModel.Id)
        End If

        ' DBモデルを設定する
        dbModel.役職名称 = viewModel.役職名称
        dbModel.更新者Id = ModelUpdateUtil.GetUserID()
        dbModel.更新日時 = ModelUpdateUtil.GetNowTime()

        ' DBモデルを保存する
        Await db.SaveChangesAsync()

        Return dbModel
    End Function

    Private Async Function CreatePositionAsync(corpSEQ As Integer) As Task(Of 会社役職)
        ' 最大値を取得する
        Dim records = Await ListPositionsDbAsync(corpSEQ)
        Dim codeMax = 1
        If records.Count <> 0 Then
            codeMax = records.Max(Function(m) m.役職コード) + 1
        End If

        ' DBモデルを作成する
        Dim dbModel As 会社役職 = New 会社役職 With {
            .事業所SEQ = corpSEQ,
            .役職コード = codeMax
        }
        dbModel.更新者ID = ModelUpdateUtil.GetUserID()
        dbModel.更新日時 = ModelUpdateUtil.GetNowTime()
        db.会社役職.Add(dbModel)
        Await db.SaveChangesAsync()

        ' DBモデルを返す
        Return dbModel
    End Function
End Class

