Imports System.Threading.Tasks
Imports log4net

Public Class PaymentSimulationService
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentSimulationService")
    Private ReadOnly paymentSimulationSQL As PaymentSimulationSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly salarySQL As PaymentSalarySQL
    Private ReadOnly dynamicAllowanceSQL As PaymentDynamicAllowanceSQL
    Private ReadOnly staticAllowanceSQL As PaymentStaticAllowanceSQL
    Private ReadOnly evaluationGradeService As EvaluationGradeService


    Sub New(db)
        paymentSimulationSQL = New PaymentSimulationSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        bonusSQL = New PaymentBonusSQL(db)
        salarySQL = New PaymentSalarySQL(db)
        dynamicAllowanceSQL = New PaymentDynamicAllowanceSQL(db)
        staticAllowanceSQL = New PaymentStaticAllowanceSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        careerPathService = New CareerPathService(db)
        evaluationGradeService = New EvaluationGradeService(db)
    End Sub

    ' [権限設定]
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim s = Await paymentSimulationSQL.GetSimulationDbAsync(id)
        Await careerPathService.Can(s.キャリアパスId)
        Return True
    End Function

    ' [list] 会計シミュレーション オプション
    Public Async Function ListSimulationsOptionAsync(careerPathId As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim items = Await paymentSimulationSQL.ListSimulationsOptionAsync(careerPathId)

        Return items
    End Function

    ' [get] 会計シミュレーション
    Public Async Function GetSimulationAsync(simulationId As Integer) As Task(Of SimulationPageViewModel)
        ' 権限チェック
        Await Can(simulationId)

        Dim sim = Await paymentSimulationSQL.GetSimulationAsync(simulationId)

        Dim 固定手当一覧 = Await staticAllowanceSQL.ListStaticAllowanceOptionAsync(sim.CareerPathId)
        Dim 業績連動手当一覧 = Await dynamicAllowanceSQL.ListDynamicAllowanceOptionAsync(sim.CareerPathId)
        Dim 賞与一覧 = Await bonusSQL.ListBonusOptionAsync(sim.CareerPathId)
        Dim 給与一覧 = Await salarySQL.ListBasicSalaryOptionAsync(sim.CareerPathId)
        Dim 評価一覧 = Await evaluationGradeService.ListTotalOptionsAsync(sim.CareerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(sim.CareerPathId)
        Dim シミュレーション一覧 = Await paymentSimulationSQL.ListSimulationsOptionAsync(sim.CareerPathId)
        Dim タイトル = careerPathSQL.GetCareerPathTitle(careerPath)

        Dim v = New SimulationPageViewModel With {
            .Sim = sim,
            .SimulationId = sim.Id,
            .CareerPathId = careerPath.Id,
            .シミュレーション一覧 = シミュレーション一覧,
            .タイトル = タイトル,
            .固定手当一覧 = 固定手当一覧,
            .業績連動手当一覧 = 業績連動手当一覧,
            .給与一覧 = 給与一覧,
            .賞与一覧 = 賞与一覧,
            .評価一覧 = 評価一覧
        }

        Return v
    End Function

    ' [create] 会計シミュレーション
    Public Async Function CreateSimulationAsync(careerPathId As Integer) As Task(Of 会計シミュレーション)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim sim = Await paymentSimulationSQL.CreateSimulationAsync(careerPathId)
        Return sim
    End Function

    ' [update] 会計シミュレーション
    Public Async Function UpdateSimulationAsync(viewModel As SimulationViewModel) As Task(Of 会計シミュレーション)
        ' 権限チェック
        Await Can(viewModel.Id)

        Dim sim = Await paymentSimulationSQL.UpdateSimulationAsync(viewModel)
        Return sim
    End Function

    ' [delete] 会計シミュレーション
    Public Async Function DeleteSimulationAsync(id As Integer) As Task
        ' 権限チェック
        Await Can(id)

        Await paymentSimulationSQL.DeleteSimulationAsync(id)
    End Function
End Class
