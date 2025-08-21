@ModelType PersonalProgressViewModel

@Code
    Dim status01 = If(Model.コンピテンシー計画_1次差戻, G.COMPETENCY_STATUS_01_PLAN_REMAND, G.COMPETENCY_STATUS_01_PLAN)
    Dim status05 = If(Model.コンピテンシー評価_1次差戻, G.COMPETENCY_STATUS_05_CHECK_REMAND, G.COMPETENCY_STATUS_05_CHECK)
End Code

<tr class="darkbg">
    <td colspan="2" class="t-item t-border">コンピテンシー（能力）</td>
    <!-- 目標設定 -->
    <td>
        @If Model.コンピテンシー進捗 = CompetencyStatus._00_Init Then
            @Using Html.CustomBeginForm("TransitionPlan", "Competency", id:="", routeValues:=New With {.i = Model.AssessmentEmployeeId})
                @Html.AntiForgeryToken()
                @<text>
                    <div class="btn-white">
                        <a href="#" onclick="this.parentNode.parentNode.submit()">作成</a>
                    </div>
                    <p>@Model.CompetencyEvaluateDeadline</p>
                </text>
            End Using
        ElseIf CompetencyStatus._00_Init <= Model.コンピテンシー進捗 Then
            @Html.CustomActionLink("済", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status01, .d = True})
        End If
    </td>

    <!-- 目標入力 -->
    <td>
        @If Model.コンピテンシー進捗 = CompetencyStatus._01_Plan Then
            @<div class="btn-white">
                @Html.CustomActionLink("入力・編集", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status01})
            </div>
            @<p>@Model.CompetencyEvaluateDeadline</p>
        ElseIf CompetencyStatus._01_Plan <= Model.コンピテンシー進捗 Then
            @<div class="btn-white">
                @Html.CustomActionLink("目標確認", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status01, .d = True})
            </div>
        End If
    </td>

    <!-- 目標承認 -->
    <td>
        @If CompetencyStatus._02_PlanEnd <= Model.コンピテンシー進捗 Then
            @Html.CustomActionLink("済", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status01, .d = True})
        End If
    </td>

    <!-- 評価開始 -->
    <td>
        @If CompetencyStatus._04_PlanApprovalEnd02 = Model.コンピテンシー進捗 Then
            @Using Html.CustomBeginForm("TransitionCheck", "Competency", id:="", routeValues:=New With {.i = Model.AssessmentEmployeeId})
                @Html.AntiForgeryToken()
                @<text>
                    <div class="btn-white">
                        <a href="#" onclick="this.parentNode.parentNode.submit()">自己評価入力</a>
                    </div>
                    <p>@Model.CompetencyEvaluateDeadline</p>
                </text>
            End Using
        ElseIf Model.コンピテンシー進捗 = CompetencyStatus._05_Check Then
            @<div class="btn-white">
                @Html.CustomActionLink("入力・編集", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status05})
            </div>
            @<p>@Model.CompetencyEvaluateDeadline</p>
        ElseIf CompetencyStatus._04_PlanApprovalEnd02 <= Model.コンピテンシー進捗 Then
            @<div class="btn-white">
                @Html.CustomActionLink("評価確認", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status05, .d = True})
            </div>
        End If
    </td>

    <!-- 評価承認 -->
    <td>
        @If CompetencyStatus._06_CheckEnd <= Model.コンピテンシー進捗 Then
            @Html.CustomActionLink("済", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = G.COMPETENCY_STATUS_09_ASSESSMENT_END, .d = True})
        End If
    </td>

    <!-- 評価完了 -->
    <td>
        @If CompetencyStatus._08_CheckApprovalEnd02 <= Model.コンピテンシー進捗 Then
            @Html.CustomActionLink("済", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = G.COMPETENCY_STATUS_09_ASSESSMENT_END, .d = True})
        End If
    </td>
</tr>
