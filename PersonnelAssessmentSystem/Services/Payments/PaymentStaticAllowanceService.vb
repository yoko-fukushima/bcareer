Imports System.Threading.Tasks
Imports log4net

Public Class PaymentStaticAllowanceService
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentStaticAllowanceService")
    Private ReadOnly allowanceSQL As PaymentStaticAllowanceSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        allowanceSQL = New PaymentStaticAllowanceSQL(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [権限設定]
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim a = Await allowanceSQL.GetStaticAllowanceDbAsync(id)
        Await careerPathService.Can(a.キャリアパスId)
        Return True
    End Function

    ' [list] 固定手当 オプション
    Public Async Function ListStaticAllowanceOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim items = Await allowanceSQL.ListStaticAllowanceOptionAsync(careerPathId)

        Return items
    End Function

    ' [get] 固定手当
    Public Async Function GetStaticAllowanceAsync(id As Integer) As Task(Of StaticAllowancePageViewModel)
        ' 権限チェック
        Await Can(id)

        Dim allowance = Await allowanceSQL.GetStaticAllowanceAsync(id)

        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(allowance.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)
        Dim v = New StaticAllowancePageViewModel With {
            .Allowance = allowance,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル
        }
        Return v
    End Function

    ' [get] 固定手当 空
    Public Async Function GetEmptyStaticAllowanceAsync(careerPathId As Integer) As Task(Of StaticAllowancePageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim allowance = Await allowanceSQL.GetEmptyStaticAllowanceAsync(careerPathId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(allowance.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)
        Dim v = New StaticAllowancePageViewModel With {
            .Allowance = allowance,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル
        }
        Return v
    End Function

    ' [update/create] 固定手当
    Public Async Function UpdateOrCreateStaticAllowanceAsync(viewModel As StaticAllowanceViewModel) As Task(Of 会計固定手当)
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)
        If viewModel.Id <> 0 Then
            Await Can(viewModel.Id)
        End If

        Dim a = Await allowanceSQL.UpdateOrCreateStaticAllowanceAsync(viewModel)
        Return a
    End Function

    ' [delete] 固定手当
    Public Async Function DeleteStaticAllowanceAsync(id As Integer) As Task
        ' 権限チェック
        Await Can(id)

        Await allowanceSQL.DeleteStaticAllowanceAsync(id)
    End Function
End Class

