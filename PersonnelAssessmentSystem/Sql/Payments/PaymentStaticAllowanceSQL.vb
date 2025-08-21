Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Transactions
Imports PersonnelAssessmentSystem.CareerPathStageSQL

Public Class PaymentStaticAllowanceSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentStaticAllowanceSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    Public Async Function GetStaticAllowanceDbAsync(id As Integer) As Task(Of 会計固定手当)
        Dim staticAllowance = Await db.会計固定手当.FindAsync(id)
        If staticAllowance Is Nothing Then
            Throw New ResourceNotFoundException("固定手当は存在しません。")
        End If

        Return staticAllowance
    End Function

    ' [list] 固定手当 DB
    Public Async Function ListStaticAllowanceDbAsync(careerPathId As Integer) As Task(Of List(Of 会計固定手当))
        Dim items = Await (From allowances In db.会計固定手当
                           Where allowances.キャリアパスId = careerPathId
                           Order By allowances.コード).ToListAsync()

        Return items
    End Function

    ' [list] 固定手当 オプション
    Public Async Function ListStaticAllowanceOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        Dim allowances = Await ListStaticAllowanceDbAsync(careerPathId)

        Dim items = New List(Of SelectListItem)
        For Each allowance In allowances
            items.Add(New SelectListItem With {
                .Text = allowance.固定手当名,
                .Value = allowance.Id
            })
        Next

        Return items
    End Function


    ' [list] 固定手当
    Public Async Function ListStaticAllowanceAsync(careerPathId As Integer) As Task(Of List(Of StaticAllowanceViewModel))
        Dim list = New List(Of StaticAllowanceViewModel)
        Dim allowanceDbs = Await ListStaticAllowanceDbAsync(careerPathId)

        For Each allowanceDb In allowanceDbs
            Dim allowance = Await GetStaticAllowanceAsync(allowanceDb.Id)
            list.Add(allowance)
        Next

        Return list
    End Function

    ' [get] 固定手当
    Public Async Function GetStaticAllowanceAsync(id As Integer) As Task(Of StaticAllowanceViewModel)
        Dim allowanceDb = Await GetStaticAllowanceDbAsync(id)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(allowanceDb.キャリアパスId)

        Dim v = New StaticAllowanceViewModel With {
            .Id = allowanceDb.Id,
            .CareerPathId = allowanceDb.キャリアパスId,
            .コード = allowanceDb.コード,
            .固定手当名 = allowanceDb.固定手当名,
            .手当金額 = allowanceDb.手当金額,
            .年度 = c.年度
        }

        Return v
    End Function

    ' [get] 固定手当 Empty
    Public Async Function GetEmptyStaticAllowanceAsync(careerPathId As Integer) As Task(Of StaticAllowanceViewModel)
        Dim c = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim v = New StaticAllowanceViewModel With {
            .Id = 0,
            .コード = 0,
            .CareerPathId = careerPathId,
            .固定手当名 = "",
            .年度 = c.年度,
            .手当金額 = 0
        }

        Return v
    End Function

    ' [update/create] 固定手当
    Public Async Function UpdateOrCreateStaticAllowanceAsync(viewModel As StaticAllowanceViewModel) As Task(Of 会計固定手当)
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            ' 作成する
            If viewModel.Id = 0 Then
                Dim staticAllowance = Await CreateEmptyStaticAllowanceAsync(viewModel)
                viewModel.Id = staticAllowance.Id
            End If

            ' 更新する
            Await UpdateStaticAllowanceAsync(viewModel)

            ' コミットする
            transaction.Complete()
        End Using

        ' 会計固定手当を取得する
        Dim a = Await GetStaticAllowanceDbAsync(viewModel.Id)
        Return a
    End Function

    ' [create] 固定手当
    Private Async Function CreateEmptyStaticAllowanceAsync(viewModel As StaticAllowanceViewModel) As Task(Of 会計固定手当)
        Dim allowances = Await ListStaticAllowanceDbAsync(viewModel.CareerPathId)

        ' コードは現在のコード+1を最大値とする
        Dim maxCode = 1
        If allowances.Count <> 0 Then
            maxCode = allowances.Max(Function(s) s.コード) + 1
        End If

        Dim allowance = db.会計固定手当.Add(New 会計固定手当 With {
            .キャリアパスId = viewModel.CareerPathId,
            .コード = maxCode,
            .固定手当名 = "",
            .手当金額 = 0,
            .更新日時 = ModelUpdateUtil.GetNowTime,
            .更新者Id = ModelUpdateUtil.GetUserID
        })

        Await db.SaveChangesAsync()

        Return allowance
    End Function

    ' [update] 固定手当
    Public Async Function UpdateStaticAllowanceAsync(viewModel As StaticAllowanceViewModel) As Task
        ' 固定手当
        Dim allowanceDb = Await GetStaticAllowanceDbAsync(viewModel.Id)
        allowanceDb.固定手当名 = viewModel.固定手当名
        allowanceDb.手当金額 = viewModel.手当金額
        allowanceDb.更新日時 = ModelUpdateUtil.GetNowTime
        allowanceDb.更新者Id = ModelUpdateUtil.GetUserID

        Await db.SaveChangesAsync()
    End Function

    ' [delete] 固定手当
    Public Async Function DeleteStaticAllowanceAsync(id As Integer) As Task
        Dim allowance = Await GetStaticAllowanceDbAsync(id)
        db.会計固定手当.Remove(allowance)

        Await db.SaveChangesAsync()
    End Function

    ' [copy] 固定手当
    Public Async Function CopyStaticAllowanceAsync(careerPathIdCopyFrom As Integer, careerPathIdCopyTo As Integer) As Task
        Dim allowances = Await ListStaticAllowanceDbAsync(careerPathIdCopyFrom)

        For Each a In allowances
            db.会計固定手当.Add(New 会計固定手当 With {
                .キャリアパスId = careerPathIdCopyTo,
                .コード = a.コード,
                .固定手当名 = a.固定手当名,
                .手当金額 = a.手当金額,
                .更新日時 = ModelUpdateUtil.GetNowTime,
                .更新者Id = ModelUpdateUtil.GetUserID
            })
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function ListStaticAllowanceCheckboxDbAsync(careerPathId As Integer) As Task(Of List(Of StaticAllowanceCheckboxViewModel))
        Dim items = Await (From item In db.会計固定手当
                           Where item.キャリアパスId = careerPathId
                           Select New StaticAllowanceCheckboxViewModel With {
                            .ItemId = item.Id,
                            .CareerPathId = item.キャリアパスId,
                            .SequenceId = item.コード,
                            .DisplayName = item.固定手当名,
                            .FixedAllowanceChecked = item.FixedAllowanceChecked
                        }).ToListAsync()
        Return items
    End Function
End Class

