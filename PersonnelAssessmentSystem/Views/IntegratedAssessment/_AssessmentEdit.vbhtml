@ModelType IntegratedAssessmentPageViewModel

@Code
    Dim padding As Integer = ViewBag.IntegratedAssessmentTableColspan
End Code

@If Model.IsEdit Then
    @<tr>
        <td colspan="@(padding)" Class="t-stagelevel t-nextstage">
            推奨来期ステージ：<span>@Model.F.Edit.推奨来期ステージ名</span>
            推奨来期ランク：<span>@Model.F.Edit.推奨来期ランク</span>
        </td>
    </tr>
    @<tr>
        <td colspan="@(padding)" class="t-stagelevel t-nextstage">
            来期ステージ：@Html.CustomDropDownListFor(Function(m) m.F.Edit.来期ステージ, Model.F.Edit.ステージ一覧, optionlLabel:="-")
            来期ランク：@Html.CustomDropDownListFor(Function(m) m.F.Edit.来期ランク, Model.F.Edit.ランク一覧, optionlLabel:="-")
            <div class="form-item_validation">
                @Html.CustomValidationMessageFor(Function(m) m.F.Edit.来期ステージ)
                @Html.CustomValidationMessageFor(Function(m) m.F.Edit.来期ランク)
            </div>
        </td>
    </tr>
    @<tr>
        <td>コメント</td>
        <td colspan="@(padding - 1)" class="t-left">@Html.CustomTextAreaFor(Function(m) m.F.Edit.評価決定者コメント, rows:="5", clazz:="w100")</td>
    </tr>
Else
    @<tr>
        <td colspan="@(padding)" class="t-stagelevel t-nextstage">
            @If Model.F.評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                @<text>
                    来期ステージ：<span>@Model.F.Edit.来期ステージ名</span>
                </text>
                @If Model.F.個人ランク表示フラグ Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                    @<text>
                        来期ランク：<span>@Model.F.Edit.来期ランク</span>
                    </text>
                End If
            Else
                @<text>
                    来期ステージ：<span>-</span>
                </text>
                @If Model.F.個人ランク表示フラグ Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                    @<text>
                        来期ランク：<span>-</span>
                    </text>
                End If
            End If
        </td>
    </tr>

    @<tr>
        <td>コメント</td>
        <td colspan="@(padding - 1)" class="t-left">@Model.F.Edit.評価決定者コメント</td>
    </tr>
End If

