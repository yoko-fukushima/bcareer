@ModelType PersonalProgressViewModel

<table class="t-process">

    <tr>
        <th colspan="2"></th>
        <th class="arrowbg">評価準備</th>
        <th class="arrowbg">目標入力</th>
        <th class="arrowbg">承認待ち</th>
        <th class="arrowbg">自己評価<br>入力準備</th>
        <th class="arrowbg">承認待ち</th>
        <th class="arrowbg">評価確定</th>
    </tr>
    @If Model.目標達成を評価フラグ Then
        @If Model.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
            @Html.Partial("PersonalProgress/_PersonalProgressTargetHalfFirst")
            @Html.Partial("PersonalProgress/_PersonalProgressTargetHalfSecond")
        Else
            @Code ViewBag.IsOnlySecond = True End Code
            @Html.Partial("PersonalProgress/_PersonalProgressTargetHalfSecond")
        End If
    End If
    @If Model.コンピテンシー評価フラグ Then
        @Html.Partial("PersonalProgress/_PersonalProgressCompetency")
    End If
    @If Model.コアバリュー評価フラグ Then
        @Html.Partial("PersonalProgress/_PersonalProgressCorevalue")
    End If

    <tr class="darkbg evaluation">
        <td colspan="2" class="t-item t-border">総合評価</td>
        <td colspan="7">
            <a href="@Url.Action("Assessment", "IntegratedAssessment", New With {Model.Year, .userSEQ = Model.UserSEQ, .isEdit = False})">
                <div class="btn-solid">
                    総合評価シート
                </div>
            </a>
        </td>
    </tr>
</table>