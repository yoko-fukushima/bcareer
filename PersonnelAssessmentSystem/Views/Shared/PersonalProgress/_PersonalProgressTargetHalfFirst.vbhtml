@ModelType PersonalProgressViewModel

@Code
    Dim status01 = If(Model.目標管理_上期計画_1次差戻, G.TARGET_STATUS_01_PLAN_REMAND, G.TARGET_STATUS_01_PLAN)
    Dim status05 = If(Model.目標管理_上期評価_1次差戻, G.TARGET_STATUS_05_CHECK_REMAND, G.TARGET_STATUS_05_CHECK)
End Code
<tr class="darkbg">
    <td rowspan="2">目標管理シート</td>
    <td class="t-border">(上期)</td>
    <!-- 目標設定 -->
    <td>
        @If Model.目標管理_上期進捗 = TargetStatus._00_Init Then
            @Using Html.CustomBeginForm("TransitionPlan", "Target", id:="", routeValues:=New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST})
                @Html.AntiForgeryToken()
                @<text>
                    <div class="btn-white">
                        <a href="#" onclick="this.parentNode.parentNode.submit()">作成</a>
                    </div>
                    <p>@Model.TargetFirstDeadline</p>
                </text>
            End Using
        ElseIf TargetStatus._00_Init <= Model.目標管理_上期進捗 Then
            @Html.CustomActionLink("済", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = status01, .d = True})
        End If
    </td>

    <!-- 目標入力 -->
    <td>
        @If Model.目標管理_上期進捗 = TargetStatus._01_Plan Then
            @<div class="btn-white">
                @Html.CustomActionLink("入力・編集", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = status01})
            </div>
            @<p>@Model.TargetFirstDeadline</p>
        ElseIf TargetStatus._01_Plan <= Model.目標管理_上期進捗 Then
            @<div class="btn-white">
                @Html.CustomActionLink("目標確認", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = status01, .d = True})
            </div>
        End If
    </td>

    <!-- 目標承認 -->
    <td>
        @If TargetStatus._02_PlanEnd <= Model.目標管理_上期進捗 Then
            @Html.CustomActionLink("済", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = status01, .d = True})
        End If
    </td>

    <!-- 評価開始 -->
    <td>
        @If Model.目標管理_上期進捗 = TargetStatus._04_PlanApprovalEnd02 Then
            @Using Html.CustomBeginForm("TransitionCheck", "Target", id:="", routeValues:=New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST})
                @Html.AntiForgeryToken()
                @<text>
                    <div class="btn-white">
                        <a href="#" onclick="this.parentNode.parentNode.submit()">自己評価入力</a>
                    </div>
                    <p>@Model.TargetFirstEvaluateDeadline</p>
                </text>
            End Using
        ElseIf Model.目標管理_上期進捗 = TargetStatus._05_Check Then
            @<div class="btn-white">
                @Html.CustomActionLink("入力・編集", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = status05})
            </div>
            @<p>@Model.TargetFirstEvaluateDeadline</p>
        ElseIf TargetStatus._04_PlanApprovalEnd02 <= Model.目標管理_上期進捗 Then
            @<div class="btn-white">
                @Html.CustomActionLink("評価確認", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = status05, .d = True})
            </div>
        End If
    </td>
    <td>
        @If TargetStatus._06_CheckEnd <= Model.目標管理_上期進捗 Then
            @Html.CustomActionLink("済", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = G.TARGET_STATUS_09_ASSESSMENT_END, .d = True})
        End If
    </td>
    <td>
        @If TargetStatus._08_CheckApprovalEnd02 <= Model.目標管理_上期進捗 Then
            @Html.CustomActionLink("済", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_FIRST, .s = G.TARGET_STATUS_09_ASSESSMENT_END, .d = True})
        End If
    </td>
</tr>
