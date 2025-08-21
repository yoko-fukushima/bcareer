Imports System.Threading.Tasks
Imports log4net

Public Class PaymentDynamicAllowanceService
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentDynamicAllowanceService")
    Private ReadOnly allowanceSQL As PaymentDynamicAllowanceSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        allowanceSQL = New PaymentDynamicAllowanceSQL(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [権限設定]
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim a = Await allowanceSQL.GetDynamicAllowanceDbAsync(id)
        Await careerPathService.Can(a.キャリアパスId)
        Return True
    End Function

    ' [list] 連動手当 オプション
    Public Async Function ListDynamicAllowanceOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim items = Await allowanceSQL.ListDynamicAllowanceOptionAsync(careerPathId)

        Return items
    End Function

    ' [get] 連動手当
    Public Async Function GetDynamicAllowanceAsync(id As Integer) As Task(Of DynamicAllowancePageViewModel)
        ' 権限チェック
        Await Can(id)

        Dim allowance = Await allowanceSQL.GetDynamicAllowanceAsync(id)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(allowance.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)
        Dim v = New DynamicAllowancePageViewModel With {
            .Allowance = allowance,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル
        }
        Return v
    End Function

    ' [get] 連動手当 空
    Public Async Function GetEmptyDynamicAllowanceAsync(careerPathId As Integer) As Task(Of DynamicAllowancePageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim allowance = Await allowanceSQL.GetEmptyDynamicAllowanceAsync(careerPathId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(allowance.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)
        Dim v = New DynamicAllowancePageViewModel With {
            .Allowance = allowance,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル
        }
        Return v

    End Function

    ' [update/create] 連動手当
    Public Async Function UpdateOrCreateDynamicAllowanceAsync(viewModel As DynamicAllowanceViewModel) As Task(Of 会計連動手当)
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)
        If viewModel.Id <> 0 Then
            Await Can(viewModel.Id)
        End If

        Dim a = Await allowanceSQL.UpdateOrCreateDynamicAllowanceAsync(viewModel)
        Return a
    End Function

    ' [delete] 連動手当
    Public Async Function DeleteDynamicAllowanceAsync(id As Integer) As Task
        ' 権限チェック
        Await Can(id)

        Await allowanceSQL.DeleteDynamicAllowanceAsync(id)
    End Function
End Class
