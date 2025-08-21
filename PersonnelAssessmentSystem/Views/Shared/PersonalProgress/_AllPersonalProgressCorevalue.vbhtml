@ModelType PersonalProgressViewModel

<tr>
    <td class="t-item t-border">
        <img class="icon-user-all-progress" src="@Url.Action("AllImage", "EmployeeProfile", New With {.userSEQ = Model.UserSEQ})" onerror="this.src='/img/noimage.png'" />
    </td>
    <td class="t-item t-border">@Model.社員番号</td>
    <td class="t-item t-border">@Model.氏名</td>
    <td class="t-item t-border">@Model.所属部署</td>
    <td class="t-item t-border">@Model.役職</td>
    @If Model.IsReviewer OrElse PolicyUtil.IsCorevaluePermission() Then
        @<td Class="t-item t-border">
            @Html.CustomActionLink("コアバリューシート", "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = True})
        </td>
    Else
        If Model.IsSheetValue Then
            @<td Class="t-item t-border"></td>
        End If
    End If
    @If Model.IsReviewer OrElse PolicyUtil.IsManagementPermission() Then
        @<td>
            <i class="fas fa-crown crown-icon"></i>
        </td>
        @<td>
            @If CoreValueStatus._05_Check <= Model.コアバリュー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CoreValueStatus._05_Check <= Model.コアバリュー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CoreValueStatus._05_Check <= Model.コアバリュー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CoreValueStatus._05_Check <= Model.コアバリュー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CoreValueStatus._06_CheckEnd <= Model.コアバリュー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        @<td>
            @If CoreValueStatus._07_CheckApprovalEnd01 <= Model.コアバリュー進捗 Then
                @<i class="fas fa-crown crown-icon"></i>
            End If
        </td>
        If Model.IsReviewer OrElse PolicyUtil.IsEvaluationPermission() Then
            @<td>
                @If CoreValueStatus._08_CheckApprovalEnd02 <= Model.コアバリュー進捗 Then
                    @Url.IconCustomActionLink(Html.Raw("<i class='fas fa-crown crown-icon'></i>"), "CoreValueSheet", "CoreValue", New With {Model.AssessmentEmployeeId, .reviewerId = Model.UserSEQ, .d = True})
                End If
            </td>
        Else
            If Model.IsEvaluation Then
                @<td></td>
            End If
        End If
        @<td>
            @If Model.コアバリュー評価公開 AndAlso CoreValueStatus._09_AssessmentEnd = Model.コアバリュー進捗 Then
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

