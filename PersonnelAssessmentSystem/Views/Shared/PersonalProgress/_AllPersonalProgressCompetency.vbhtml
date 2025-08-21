@ModelType PersonalProgressViewModel

@Code
    Dim status01 = If(Model.コンピテンシー計画_1次差戻, G.COMPETENCY_STATUS_01_PLAN_REMAND, G.COMPETENCY_STATUS_01_PLAN)
    Dim status05 = If(Model.コンピテンシー評価_1次差戻, G.COMPETENCY_STATUS_05_CHECK_REMAND, G.COMPETENCY_STATUS_05_CHECK)
End Code

<tr>
    <td class="t-item t-border">
        <img class="icon-user-all-progress" src="@Url.Action("AllImage", "EmployeeProfile", New With {.userSEQ = Model.UserSEQ})" onerror="this.src='/img/noimage.png'" />
    </td>
    <td class="t-item t-border">@Model.社員番号</td>
    <td class="t-item t-border">@Model.氏名</td>
    <td class="t-item t-border">@Model.所属部署</td>
    <td class="t-item t-border">@Model.役職</td>
    @If Model.IsReviewer OrElse PolicyUtil.IsCompetenciesPermission() Then
        @<td Class="t-item t-border">
            @Html.CustomActionLink("コンピテンシーシート", "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status01, .d = True})
        </td>
    Else
        If Model.IsSheetValue Then
            @<td Class="t-item t-border"></td>
        End If
    End If
    @If Model.IsReviewer OrElse PolicyUtil.IsManagementPermission() Then
        @<td>
            @If CompetencyStatus._00_Init <= Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CompetencyStatus._01_Plan <= Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CompetencyStatus._02_PlanEnd <= Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CompetencyStatus._04_PlanApprovalEnd02 <= Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CompetencyStatus._05_Check <= Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CompetencyStatus._06_CheckEnd <= Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CompetencyStatus._07_CheckApprovalEnd01 <= Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        If Model.IsReviewer OrElse PolicyUtil.IsEvaluationPermission() Then
            @<td>
                @If CompetencyStatus._08_CheckApprovalEnd02 <= Model.コンピテンシー進捗 Then
                    @Url.IconCustomActionLink(Html.Raw("<i class='fas fa-crown crown-icon'></i>"), "CompetencySheet", "Competency", New With {.i = Model.AssessmentEmployeeId, .s = status05, .d = True})
                End If
            </td>
        Else
            If Model.IsEvaluation Then
                @<td></td>
            End If
        End If
        @<td>
            @If Model.コンピテンシー評価公開 AndAlso CompetencyStatus._09_AssessmentEnd = Model.コンピテンシー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
    Else
        If Model.IsManagement Then
            @<td></td>
            @<td></td>
            @<td></td>
            @<td></td>
            @<td></td>
            @<td></td>
            @<td></td>
            If (Not Model.IsReviewer OrElse Not PolicyUtil.IsEvaluationPermission()) AndAlso Model.IsEvaluation Then
                @<td></td>
            End If
            @<td></td>
        End If
    End If
</tr>
