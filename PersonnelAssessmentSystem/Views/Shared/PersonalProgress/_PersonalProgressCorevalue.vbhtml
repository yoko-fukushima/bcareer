@ModelType PersonalProgressViewModel

<tr class="lightbg">
    <td colspan="2" class="t-item t-border">コア・バリュー（価値観）</td>
    <!-- 目標設定 -->
    <td>
        @Html.CustomActionLink("済", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = True})
    </td>

    <!-- 評価開始 -->
    <td>
        @If CoreValueStatus._05_Check <= Model.コアバリュー進捗 Then
            @Html.CustomActionLink("済", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = True})
        End If
    </td>

    <!-- 評価開始 -->
    <td>
        @If CoreValueStatus._05_Check <= Model.コアバリュー進捗 Then
            @Html.CustomActionLink("済", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = True})
        End If
    </td>

    <!-- 評価開始 -->
    <td>
        @If Model.コアバリュー進捗 = CoreValueStatus._05_Check Then
            @<div class="btn-white">
                @Html.CustomActionLink("入力・編集", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ})
            </div>
            @<p>@Model.CompetencyEvaluateDeadline</p>
        ElseIf CoreValueStatus._06_CheckEnd <= Model.コアバリュー進捗 Then
            @<div class="btn-white">
                @Html.CustomActionLink("評価確認", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = Not Model.コアバリュー_1次差戻})
            </div>
        End If
    </td>

    <!-- 評価承認 -->
    <td>
        @If CoreValueStatus._06_CheckEnd <= Model.コアバリュー進捗 Then
            @Html.CustomActionLink("済", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = True})
        End If
    </td>

    <!-- 評価完了 -->
    <td>
        @If CoreValueStatus._08_CheckApprovalEnd02 <= Model.コアバリュー進捗 Then
            @Html.CustomActionLink("済", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = True})
        End If
    </td>
</tr>

