Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions

Public Class PaymentDynamicAllowanceSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentDynamicAllowanceSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    Public Async Function GetDynamicAllowanceDbAsync(id As Integer) As Task(Of 会計連動手当)
        Dim staticAllowance = Await db.会計連動手当.FindAsync(id)
        If staticAllowance Is Nothing Then
            Throw New ResourceNotFoundException("連動手当は存在しません。")
        End If

        Return staticAllowance
    End Function

    ' [list] 連動手当 DB
    Public Async Function ListDynamicAllowanceDbAsync(careerPathId As Integer) As Task(Of List(Of 会計連動手当))
        Dim items = Await (From allowances In db.会計連動手当
                           Where allowances.キャリアパスId = careerPathId
                           Order By allowances.コード).ToListAsync()

        Return items
    End Function

    ' [list] 連動手当 オプション
    Public Async Function ListDynamicAllowanceOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim allowances = Await ListDynamicAllowanceDbAsync(careerPathId)

        Dim items = New List(Of SelectListItem)
        For Each allowance In allowances
            items.Add(New SelectListItem With {
                .Text = allowance.連動手当名,
                .Value = allowance.Id
            })
        Next

        Return items
    End Function

    ' [list] 連動手当
    Public Async Function ListDynamicAllowanceAsync(careerPathId As Integer) As Task(Of List(Of DynamicAllowanceViewModel))
        Dim list = New List(Of DynamicAllowanceViewModel)
        Dim allowanceDbs = Await ListDynamicAllowanceDbAsync(careerPathId)

        For Each allowanceDb In allowanceDbs
            Dim allowance = Await GetDynamicAllowanceAsync(allowanceDb.Id)
            list.Add(allowance)
        Next

        Return list
    End Function

    ' [get] 連動手当
    Public Async Function GetDynamicAllowanceAsync(id As Integer) As Task(Of DynamicAllowanceViewModel)
        Dim allowanceDb = Await GetDynamicAllowanceDbAsync(id)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(allowanceDb.キャリアパスId)

        Dim v = New DynamicAllowanceViewModel With {
            .Id = allowanceDb.Id,
            .CareerPathId = allowanceDb.キャリアパスId,
            .コード = allowanceDb.コード,
            .連動手当名 = allowanceDb.連動手当名,
            .労働基準時間 = allowanceDb.労働基準時間,
            .時間外労働時間 = allowanceDb.時間外労働時間,
            .時間外労働時間2 = allowanceDb.時間外労働時間2,
            .割増率 = allowanceDb.割増率,
            .割増率2 = allowanceDb.割増率2,
            .年度 = c.年度
        }

        Return v
    End Function

    ' [get] 連動手当 Empty
    Public Async Function GetEmptyDynamicAllowanceAsync(careerPathId As Integer) As Task(Of DynamicAllowanceViewModel)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim v = New DynamicAllowanceViewModel With {
            .Id = 0,
            .コード = 0,
            .CareerPathId = careerPathId,
            .連動手当名 = "",
            .年度 = c.年度,
            .労働基準時間 = 0,
            .時間外労働時間 = 0,
            .時間外労働時間2 = 0,
            .割増率 = 1.25,
            .割増率2 = 0.00
        }

        Return v
    End Function

    ' [update/create] 連動手当
    Public Async Function UpdateOrCreateDynamicAllowanceAsync(viewModel As DynamicAllowanceViewModel) As Task(Of 会計連動手当)
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 作成する
            If viewModel.Id = 0 Then
                Dim staticAllowance = Await CreateEmptyDynamicAllowanceAsync(viewModel)
                viewModel.Id = staticAllowance.Id
            End If

            ' 更新する
            Await UpdateDynamicAllowanceAsync(viewModel)

            ' コミットする
            transaction.Complete()
        End Using

        ' 会計連動手当を取得する
        Dim a = Await GetDynamicAllowanceDbAsync(viewModel.Id)
        Return a
    End Function

    ' [create] 連動手当
    Private Async Function CreateEmptyDynamicAllowanceAsync(viewModel As DynamicAllowanceViewModel) As Task(Of 会計連動手当)
        Dim allowances = Await ListDynamicAllowanceDbAsync(viewModel.CareerPathId)

        ' コードは現在のコード+1を最大値とする
        Dim maxCode = 1
        If allowances.Count <> 0 Then
            maxCode = allowances.Max(Function(s) s.コード) + 1
        End If

        Dim allowance = db.会計連動手当.Add(New 会計連動手当 With {
            .キャリアパスId = viewModel.CareerPathId,
            .コード = maxCode,
            .連動手当名 = "",
            .労働基準時間 = 0,
            .時間外労働時間 = 0,
            .時間外労働時間2 = 0,
            .割増率 = 1.25,
            .割増率2 = 0,
            .更新日時 = ModelUpdateUtil.GetNowTime,
            .更新者Id = ModelUpdateUtil.GetUserID
        })

        Await db.SaveChangesAsync()

        Return allowance
    End Function

    ' [update] 連動手当
    Public Async Function UpdateDynamicAllowanceAsync(viewModel As DynamicAllowanceViewModel) As Task
        ' 連動手当
        Dim allowanceDb = Await GetDynamicAllowanceDbAsync(viewModel.Id)
        allowanceDb.連動手当名 = viewModel.連動手当名
        allowanceDb.労働基準時間 = viewModel.労働基準時間
        allowanceDb.時間外労働時間 = viewModel.時間外労働時間
        allowanceDb.時間外労働時間2 = viewModel.時間外労働時間2
        allowanceDb.割増率 = viewModel.割増率
        allowanceDb.割増率2 = viewModel.割増率2
        allowanceDb.更新日時 = ModelUpdateUtil.GetNowTime
        allowanceDb.更新者Id = ModelUpdateUtil.GetUserID

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 連動手当
    Public Async Function DeleteDynamicAllowanceAsync(id As Integer) As Task
        Dim allowance = Await GetDynamicAllowanceDbAsync(id)
        db.会計連動手当.Remove(allowance)

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 連動手当
    Public Async Function CopyDynamicAllowanceAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim allowances = Await ListDynamicAllowanceDbAsync(careerPathIdCopyFrom)

        For Each a In allowances
            db.会計連動手当.Add(New 会計連動手当 With {
                .キャリアパスId = careerPathIdCopyTo,
                .コード = a.コード,
                .連動手当名 = a.連動手当名,
                .労働基準時間 = a.労働基準時間,
                .時間外労働時間 = a.時間外労働時間,
                .時間外労働時間2 = a.時間外労働時間2,
                .割増率 = a.割増率,
                .割増率2 = a.割増率2,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function
End Class

