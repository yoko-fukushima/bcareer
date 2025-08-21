@ModelType PersonalProgressViewModel

@Code
    Dim status01 = If(Model.目標管理_下期計画_1次差戻, G.TARGET_STATUS_01_PLAN_REMAND, G.TARGET_STATUS_01_PLAN)
    Dim status05 = If(Model.目標管理_下期評価_1次差戻, G.TARGET_STATUS_05_CHECK_REMAND, G.TARGET_STATUS_05_CHECK)
End Code
<tr>
    <td class="t-item t-border">
        <img class="icon-user-all-progress" src="@Url.Action("AllImage", "EmployeeProfile", New With {.userSEQ = Model.UserSEQ})" onerror="this.src='/img/noimage.png'" />
    </td>
    <td class="t-item t-border">@Model.社員番号</td>
    <td class="t-item t-border">@Model.氏名</td>
    <td class="t-item t-border">@Model.所属部署</td>
    <td class="t-item t-border">@Model.役職</td>
    @If Model.IsReviewer OrElse PolicyUtil.IsGoalPermission() Then
        @<td Class="t-item t-border">
            @Html.CustomActionLink("MBOシート_下期", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_SECOND, .s = status01, .d = True})
        </td>
    Else
        If Model.IsSheetValue Then
            @<td Class="t-item t-border"></td>
        End If
    End If
    @If Model.IsReviewer OrElse PolicyUtil.IsManagementPermission() Then
        @<td>
            @If TargetStatus._00_Init <= Model.目標管理_下期進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If TargetStatus._01_Plan <= Model.目標管理_下期進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If TargetStatus._02_PlanEnd <= Model.目標管理_下期進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If TargetStatus._04_PlanApprovalEnd02 <= Model.目標管理_下期進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If TargetStatus._05_Check <= Model.目標管理_下期進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If TargetStatus._06_CheckEnd <= Model.目標管理_下期進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If TargetStatus._07_CheckApprovalEnd01 <= Model.目標管理_下期進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @If Model.IsReviewer OrElse PolicyUtil.IsEvaluationPermission() Then
            @<td>
                @If TargetStatus._08_CheckApprovalEnd02 <= Model.目標管理_下期進捗 Then
                    @Url.IconCustomActionLink(Html.Raw("<i class='fas fa-crown crown-icon'></i>"), "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = G.HALF_SECOND, .s = G.TARGET_STATUS_09_ASSESSMENT_END, .d = True})
                End If
            </td>
        Else
            If Model.IsEvaluation Then
                @<td></td>
            End If
        End If
        @<td>
            @If Model.目標管理_下期評価公開 AndAlso TargetStatus._09_AssessmentEnd = Model.目標管理_下期進捗 Then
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
