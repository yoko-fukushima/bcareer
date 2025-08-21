Imports System.Threading.Tasks
Imports log4net

Public Class PaymentBonusService
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentBonusService")
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        bonusSQL = New PaymentBonusSQL(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [権限設定]
    Public Async Function Can(paymentBonusId As Integer) As Task(Of Boolean)
        Dim b = Await bonusSQL.GetBonusDbAsync(paymentBonusId)
        Await careerPathService.Can(b.キャリアパスId)
        Return True
    End Function

    ' [list] 賞与 オプション
    Public Async Function ListBonusOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim items = Await bonusSQL.ListBonusOptionAsync(careerPathId)

        Return items
    End Function

    ' [get] 賞与
    Public Async Function GetBonusAsync(payamentSalaryId As Integer) As Task(Of BonusPageViewModel)
        ' 権限チェック
        Await Can(payamentSalaryId)

        Dim bonus = Await bonusSQL.GetBonusAsync(payamentSalaryId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(bonus.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)
        Dim v = New BonusPageViewModel With {
            .Bonus = bonus,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル
        }
        Return v
    End Function

    ' [get] 賞与 空
    Public Async Function GetEmptyBonusAsync(careerPathId As Integer) As Task(Of BonusPageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim bonus = Await bonusSQL.GetEmptyBonusAsync(careerPathId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(bonus.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)
        Dim v = New BonusPageViewModel With {
            .Bonus = bonus,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル
        }
        Return v
    End Function

    ' [update/create] 給与
    Public Async Function UpdateOrCreateBonusAsync(viewModel As BonusViewModel) As Task(Of 会計賞与)
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)
        If viewModel.Id <> 0 Then
            Await Can(viewModel.Id)
        End If

        Dim b = Await bonusSQL.UpdateOrCreateBonusAsync(viewModel)
        Return b
    End Function

    ' [delete] 給与
    Public Async Function DeleteBonusAsync(paymentBonusId As Integer) As Task
        ' 権限チェック
        Await Can(paymentBonusId)

        Await bonusSQL.DeleteBonusAsync(paymentBonusId)
    End Function
End Class
