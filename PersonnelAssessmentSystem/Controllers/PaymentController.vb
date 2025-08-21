Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception

<CustomAuthorizeAdmin>
Public Class PaymentController
    Inherits Controller

    Private ReadOnly paymentService As PaymentService
    Private ReadOnly bonusService As PaymentBonusService
    Private ReadOnly salaryService As PaymentSalaryService
    Private ReadOnly dynamicAllowanceService As PaymentDynamicAllowanceService
    Private ReadOnly staticAllowanceService As PaymentStaticAllowanceService
    Private ReadOnly simulationService As PaymentSimulationService
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathEvaluationService As CareerPathEvaluationService

    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentController")

    Sub New()
        paymentService = New PaymentService(db)
        bonusService = New PaymentBonusService(db)
        salaryService = New PaymentSalaryService(db)
        dynamicAllowanceService = New PaymentDynamicAllowanceService(db)
        staticAllowanceService = New PaymentStaticAllowanceService(db)
        simulationService = New PaymentSimulationService(db)
        careerPathService = New CareerPathService(db)
        careerPathEvaluationService = New CareerPathEvaluationService(db)
    End Sub

    ' [GET] 支給管理
    ' [GET] /Payment/Payment
    '
    Public Async Function Payment(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await paymentService.GetPayment(careerPathId)
        Return View(model)
    End Function

    ' [GET] 支給管理 給与
    ' [GET] /Payment/Salary
    '
    Public Async Function Salary(id As Integer) As Task(Of ActionResult)
        Dim model = Await salaryService.GetSalaryAsync(id)
        Return View(model)
    End Function

    ' [UPDATE] 支給管理 給与
    ' [POST] /Payment/Salary
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Salary(model As SalaryPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await salaryService.UpdateOrCreateSalaryAsync(model.Salary)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Payment", New With {model.Salary.CareerPathId})
    End Function

    ' [CREATE] 支給管理 給与
    ' [GET] /Payment/CreateSalary
    '
    Public Async Function CreateSalary(CareerPathId As Integer) As Task(Of ActionResult)
        Dim viewModel = Await salaryService.GetEmptySalaryAsync(CareerPathId)
        Return View("Salary", viewModel)
    End Function

    ' [DELETE] 支給管理 給与
    ' [POST] /Payment/DeleteSalary
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteSalary(id As Integer) As Task(Of ActionResult)
        Dim salary = Await salaryService.GetSalaryAsync(id)

        Await salaryService.DeleteSalaryAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Payment", New With {salary.CareerPathId})
    End Function

    ' [GET] 支給管理 賞与
    ' [GET] /Payment/Bonus
    '
    Public Async Function Bonus(id As Integer) As Task(Of ActionResult)
        Dim model = Await bonusService.GetBonusAsync(id)
        Return View(model)
    End Function

    ' [UPDATE] 支給管理 賞与
    ' [POST] /Payment/Bonus
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Bonus(model As BonusPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await bonusService.UpdateOrCreateBonusAsync(model.Bonus)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Payment", New With {model.Bonus.CareerPathId})
    End Function

    ' [CREATE] 支給管理 賞与
    ' [GET] /Payment/CreateBonus
    '
    Public Async Function CreateBonus(CareerPathId As Integer) As Task(Of ActionResult)
        Dim viewModel = Await bonusService.GetEmptyBonusAsync(CareerPathId)
        Return View("Bonus", viewModel)
    End Function

    ' [DELETE] 支給管理 賞与
    ' [POST] /CorpRole/DeleteBonus
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteBonus(id As Integer) As Task(Of ActionResult)
        Dim bonus = Await bonusService.GetBonusAsync(id)
        Await bonusService.DeleteBonusAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Payment", New With {bonus.CareerPathId})
    End Function

    ' [GET] 支給管理 賞与
    ' [GET] /Payment/SettingBonus
    '
    Public Async Function SettingBonus(CareerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetPaymentAsync(CareerPathId)
        Return View(model)
    End Function

    ' [UPDATE] 支給管理 賞与
    ' [POST] /Payment/SettingBonus
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function SettingBonus(model As CareerPathPaymentPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await careerPathEvaluationService.UpdatePaymentAsync(model.CareerPathId, model.会計設定, model)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Payment", New With {model.CareerPathId})
    End Function

    ' [GET] 支給管理 賞与
    ' [GET] /Payment/SettingBonusTable
    '
    Public Async Function SettingBonusTable(CareerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await careerPathEvaluationService.GetPaymentAsync(CareerPathId)
        Return View(model)
    End Function

    ' [UPDATE] 支給管理 賞与
    ' [POST] /Payment/SettingBonusTable
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function SettingBonusTable(model As CareerPathPaymentPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await careerPathEvaluationService.UpdatePaymentBonusTableAsync(model.CareerPathId, model.会計設定)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Payment", New With {model.CareerPathId})
    End Function

    ' [GET] 支給管理 固定手当
    ' [GET] /Payment/StaticAllowance
    '
    Public Async Function StaticAllowance(id As Integer) As Task(Of ActionResult)
        Dim model = Await staticAllowanceService.GetStaticAllowanceAsync(id)
        Return View(model)
    End Function

    ' [UPDATE] 支給管理 固定手当
    ' [POST] /Payment/StaticAllowance
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function StaticAllowance(model As StaticAllowancePageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await staticAllowanceService.UpdateOrCreateStaticAllowanceAsync(model.Allowance)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Payment", New With {model.Allowance.CareerPathId})
    End Function

    ' [CREATE] 支給管理 固定手当
    ' [GET] /Payment/CreateStaticAllowance
    '
    Public Async Function CreateStaticAllowance(CareerPathId As Integer) As Task(Of ActionResult)
        Dim viewModel = Await staticAllowanceService.GetEmptyStaticAllowanceAsync(CareerPathId)
        Return View("StaticAllowance", viewModel)
    End Function

    ' [DELETE] 支給管理 固定手当
    ' [POST] /CorpRole/DeleteStaticAllowance
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteStaticAllowance(id As Integer) As Task(Of ActionResult)
        Dim allowance = Await staticAllowanceService.GetStaticAllowanceAsync(id)

        Await staticAllowanceService.DeleteStaticAllowanceAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Payment", New With {allowance.CareerPathId})
    End Function

    ' [GET] 支給管理 業務手当
    ' [GET] /Payment/DynamicAllowance
    '
    Public Async Function DynamicAllowance(id As Integer) As Task(Of ActionResult)
        Dim model = Await dynamicAllowanceService.GetDynamicAllowanceAsync(id)
        Return View(model)
    End Function

    ' [UPDATE] 支給管理 業務手当
    ' [POST] /Payment/DynamicAllowance
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DynamicAllowance(model As DynamicAllowancePageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await dynamicAllowanceService.UpdateOrCreateDynamicAllowanceAsync(model.Allowance)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Payment", New With {model.Allowance.CareerPathId})
    End Function

    ' [CREATE] 支給管理 業務手当
    ' [GET] /Payment/CreateDynamicAllowance
    '
    Public Async Function CreateDynamicAllowance(CareerPathId As Integer) As Task(Of ActionResult)
        Dim viewModel = Await dynamicAllowanceService.GetEmptyDynamicAllowanceAsync(CareerPathId)
        Return View("DynamicAllowance", viewModel)
    End Function

    ' [DELETE] 支給管理 業務手当
    ' [POST] /CorpRole/DeleteStaticAllowance
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteDynamicAllowance(id As Integer) As Task(Of ActionResult)
        Dim allowance = Await dynamicAllowanceService.GetDynamicAllowanceAsync(id)

        Await dynamicAllowanceService.DeleteDynamicAllowanceAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Payment", New With {allowance.CareerPathId})
    End Function

    ' [GET] 支給管理 社員支給一覧
    ' [GET] /Payment/Incomes
    '
    Public Async Function Incomes(careerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await paymentService.GetIncomes(careerPathId)
        Return View(model)
    End Function

    ' [GET] 支給管理 支払給与シミュレーション
    ' [GET] /Payment/IncomeSimulation
    '
    Public Async Function IncomeSimulation(simulationId As Integer) As Task(Of ActionResult)
        Dim model = Await simulationService.GetSimulationAsync(simulationId)
        Return View(model)
    End Function

    ' [CREATE] 支給管理 支払給与シミュレーション
    ' [POST] /Payment/CreateIncomeSimulation
    '
    Public Async Function CreateIncomeSimulation(CareerPathId As Integer) As Task(Of ActionResult)
        Dim model = Await simulationService.CreateSimulationAsync(CareerPathId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Dim v = Await simulationService.GetSimulationAsync(model.Id)
        Return RedirectToAction("IncomeSimulation", New With {.simulationId = v.Sim.Id})
    End Function

    ' [GET] 支給管理 支払給与シミュレーション
    ' [POST] /Payment/IncomeSimulationDetail
    '
    <HttpPost>
    Public Async Function IncomeSimulationDetail(viewModel As SimulationPageViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Await simulationService.UpdateSimulationAsync(viewModel.Sim)
        Return RedirectToAction("IncomeSimulation", New With {.simulationId = viewModel.Sim.Id})
    End Function

    ' [DELETE] 支給管理 支払給与シミュレーション
    ' [POST] /Payment/IncomeSimulationDetail
    '
    <HttpPost>
    Public Async Function DeleteIncomeSimulation(id As Integer) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim model = Await simulationService.GetSimulationAsync(id)

        Await simulationService.DeleteSimulationAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Payment", New With {model.CareerPathId})
    End Function
End Class
