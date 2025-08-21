Imports log4net

Public Class ChargingPlanService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CoreValueEvaluationService")

    Public Function GetChargingPlanSelectList() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem)
        Dim plans = GetChargingPlanList()
        For Each plan In plans
            list.Add(New SelectListItem With {.Text = GetChargingPlanName(plan.プランコード), .Value = plan.プランコード})
        Next

        Return list
    End Function

    Public Function GetChargingPlanList() As List(Of ChargingPlanViewModel)
        Dim list = New List(Of ChargingPlanViewModel)
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_01,
            .プラン名 = "10人プラン",
            .上限人数 = 10,
            .金額 = "25,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_02,
            .プラン名 = "20人プラン",
            .上限人数 = 20,
            .金額 = "30,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_03,
            .プラン名 = "30人プラン",
            .上限人数 = 30,
            .金額 = "35,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_04,
            .プラン名 = "40人プラン",
            .上限人数 = 40,
            .金額 = "40,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_05,
            .プラン名 = "50人プラン",
            .上限人数 = 50,
            .金額 = "45,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_06,
            .プラン名 = "60人プラン",
            .上限人数 = 60,
            .金額 = "50,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_07,
            .プラン名 = "70人プラン",
            .上限人数 = 70,
            .金額 = "55,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_08,
            .プラン名 = "80人プラン",
            .上限人数 = 80,
            .金額 = "60,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_09,
            .プラン名 = "90人プラン",
            .上限人数 = 90,
            .金額 = "65,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_10,
            .プラン名 = "100人プラン",
            .上限人数 = 100,
            .金額 = "70,000円"
         })
        list.Add(New ChargingPlanViewModel With {
            .プランコード = ChargingPlanViewModel.CHARGING_PLAN_CODE_999,
            .プラン名 = "100人超プラン",
            .上限人数 = 10000,
            .金額 = "応相談"
         })
        Return list
    End Function

    Public Function GetChargingPlanMaximum(code As Integer) As Integer
        Return GetChargingPlanList.First(Function(m) m.プランコード = code).上限人数
    End Function

    Public Shared Function GetChargingPlanName(code As Integer) As String
        Dim service = New ChargingPlanService
        Dim plan = service.GetChargingPlanList.First(Function(m) m.プランコード = code)
        Return String.Format("{0} (上限人数: {1}人、金額: {2})", plan.プラン名, plan.上限人数, plan.金額)
    End Function
End Class
