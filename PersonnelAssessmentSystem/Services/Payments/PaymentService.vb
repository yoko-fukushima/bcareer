Imports System.Threading.Tasks
Imports log4net

Public Class PaymentService
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentService")

    Private ReadOnly paymentSQL As PaymentSQL
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly salarySQL As PaymentSalarySQL
    Private ReadOnly dynamicAllowanceSQL As PaymentDynamicAllowanceSQL
    Private ReadOnly staticAllowanceSQL As PaymentStaticAllowanceSQL
    Private ReadOnly simulationSQL As PaymentSimulationSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New(db)
        paymentSQL = New PaymentSQL(db)
        bonusSQL = New PaymentBonusSQL(db)
        salarySQL = New PaymentSalarySQL(db)
        dynamicAllowanceSQL = New PaymentDynamicAllowanceSQL(db)
        staticAllowanceSQL = New PaymentStaticAllowanceSQL(db)
        simulationSQL = New PaymentSimulationSQL(db)
        careerPathService = New CareerPathService(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [list] ランク一覧
    Public Function ListRankOptions() As List(Of SelectListItem)
        Dim options = paymentSQL.ListRankOptions
        Return options
    End Function

    ' [get] index
    Public Async Function GetPayment(careerPathId As Integer) As Task(Of PaymentViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim SalaryList = Await salarySQL.ListSalaryOptionAsync(careerPathId)
        Dim BonusList = Await bonusSQL.ListBonusOptionAsync(careerPathId)
        Dim DynamicAllowanceList = Await dynamicAllowanceSQL.ListDynamicAllowanceOptionAsync(careerPathId)
        Dim StaticAllowanceList = Await staticAllowanceSQL.ListStaticAllowanceOptionAsync(careerPathId)
        Dim SimulationList = Await simulationSQL.ListSimulationsOptionAsync(careerPathId)

        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId)
        Dim payment = New PaymentViewModel With {
            .SalaryList = SalaryList,
            .BonusList = BonusList,
            .DynamicAllowanceList = DynamicAllowanceList,
            .StaticAllowanceList = StaticAllowanceList,
            .SimulationList = SimulationList,
            .キャリアパス = careerPath,
            .キャリアパスタイトル = キャリアパスタイトル,
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧
        }

        Return payment
    End Function

    ' [get] income
    Public Async Function GetIncomes(careerPathId As Integer) As Task(Of PaymentSheetViewModel)
        ' 権限チェック
        Await careerPathService.Can(careerPathId)

        Dim 社員一覧 = Await paymentSQL.ListEmployeePaymentAsync(careerPathId)
        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
        Dim キャリアパス一覧 = Await careerPathSQL.ListCareerPathOptionsAsync(careerPath.事業所SEQ)
        Dim キャリアパスタイトル = careerPathService.GetCareerPathTitle(キャリアパス一覧, careerPathId)
        Dim payment = New PaymentSheetViewModel With {
            .CareerPathId = careerPathId,
            .キャリアパス一覧 = キャリアパス一覧,
            .社員一覧 = 社員一覧,
            .総合評価回数設定 = careerPath.評価期間設定.評価回数設定
        }

        Return payment
    End Function
End Class
