Imports System.Threading.Tasks
Imports log4net

Public Class PaymentSalaryService
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentService")
    Private ReadOnly salarySQL As PaymentSalarySQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        salarySQL = New PaymentSalarySQL(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [権限設定]
    Public Async Function Can(paymentSalaryId As Integer) As Task(Of Boolean)
        Dim b = Await salarySQL.GetSalaryDbAsync(paymentSalaryId)
        Await careerPathService.Can(b.キャリアパスId)
        Return True
    End Function

    ' [list] 給与 オプション
    Public Async Function ListSalaryOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim items = Await salarySQL.ListSalaryOptionAsync(careerPathId)

        Return items
    End Function

    ' [get] 給与
    Public Async Function GetSalaryAsync(paymentSalaryId As Integer) As Task(Of SalaryPageViewModel)
        ' 権限チェック
        Await Can(paymentSalaryId)

        Dim salary = Await salarySQL.GetSalaryAsync(paymentSalaryId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(salary.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)

        Dim listNumberOfRank = Await salarySQL.ListNumberOfRankAsync()

        Dim v = New SalaryPageViewModel With {
            .Salary = salary,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル,
            .ListNumberOfRank = listNumberOfRank
        }

        Return v
    End Function

    ' [get] 給与 空
    Public Async Function GetEmptySalaryAsync(careerPathId As Integer) As Task(Of SalaryPageViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim salary = Await salarySQL.GetEmptySalaryAsync(careerPathId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(salary.CareerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPath.Id)
        Dim listNumberOfRank = Await salarySQL.ListNumberOfRankAsync()
        Dim v = New SalaryPageViewModel With {
            .Salary = salary,
            .CareerPathId = careerPath.Id,
            .キャリアパス一覧 = キャリアパス一覧,
            .キャリアパスタイトル = キャリアパスタイトル,
            .ListNumberOfRank = listNumberOfRank
        }

        Return v
    End Function

    ' [update/create] 給与
    Public Async Function UpdateOrCreateSalaryAsync(viewModel As SalaryViewModel) As Task(Of 会計給与)
        ' 権限チェック
        Await careerPathService.Can(viewModel.CareerPathId)
        If viewModel.Id <> 0 Then
            Await Can(viewModel.Id)
        End If

        Dim s = Await salarySQL.UpdateOrCreateSalaryAsync(viewModel)
        Return s
    End Function

    ' [delete] 給与
    Public Async Function DeleteSalaryAsync(paymentSalaryId As Integer) As Task
        ' 権限チェック
        Await Can(paymentSalaryId)

        Await salarySQL.DeleteSalaryAsync(paymentSalaryId)
    End Function
End Class
