@ModelType IntegratedAssessmentViewModel

<div class="l-xslimtable-wrapp">
    <table class="t-evaluation">
        <tr>
            <th colspan="6" class="t-red">@(Model.年度)年度 @(Model.評価回数)回 総合評価</th>
        </tr>
        <tr>
            <td colspan="6" class="t-stagelevel">
                期初ステージ：<span>@Model.期初ステージ名</span>
                @If Model.個人ランク表示フラグ Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                    @<p style="display:inline">期初ランク：</p>@<span>@Model.期初ランク</span>
                End If
            </td>
        </tr>
        <tr>
            <th>評価項目</th>
            <th>点数</th>
            <th>評価</th>
            <th>変換点</th>
            <th>ウエイト</th>
            <th>総合点</th>
        </tr>
        @If Model.目標達成を評価フラグ Then
            @If Model.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                @<tr>
                    <td>目標達成(MBO)上期</td>
                    @If Model.目標管理_上期評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                        @<td>@Model.AssessmentGradeModel.RT1</td>
                        @<td>@Model.目標管理_上期最終評価</td>
                        @<td>@Model.目標管理_上期点数</td>
                        @<td>@Model.目標管理_上期ウエイト%</td>
                        @<td>@Model.目標管理_上期ウエイト点数</td>
                    Else
                        @<td>-</td>
                        @<td>-</td>
                        @<td>-</td>
                        @<td>@Model.目標管理_上期ウエイト%</td>
                        @<td>-</td>
                    End If
                </tr>
            End If
            @<tr>
                <td>目標達成(MBO)@If Model.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then@<text>下期</text>End If</td>
                @If Model.目標管理_下期評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                    @<td>@Model.AssessmentGradeModel.RT2</td>
                    @<td>@Model.目標管理_下期最終評価</td>
                    @<td>@Model.目標管理_下期点数</td>
                    @<td>@Model.目標管理_下期ウエイト%</td>
                    @<td>@Model.目標管理_下期ウエイト点数</td>
                Else
                    @<td>-</td>
                    @<td>-</td>
                    @<td>-</td>
                    @<td>@Model.目標管理_下期ウエイト%</td>
                    @<td>-</td>
                End If
            </tr>
        End If
        @If Model.コンピテンシー評価フラグ Then
            @<tr>
                <td>能力(コンピテンシー)</td>
                @If Model.コンピテンシー評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                    @<td>@Model.AssessmentGradeModel.RCP</td>
                    @<td>@Model.コンピテンシー_最終評価</td>
                    @<td>@Model.コンピテンシー_点数</td>
                    @<td>@Model.コンピテンシー_ウエイト%</td>
                    @<td>@Model.コンピテンシー_ウエイト点数</td>
                Else
                    @<td>-</td>
                    @<td>-</td>
                    @<td>-</td>
                    @<td>@Model.コンピテンシー_ウエイト%</td>
                    @<td>-</td>
                End If
            </tr>
        End If
        @If Model.コアバリュー評価フラグ Then
            @<tr>
                <td>価値観(コア・バリュー)</td>
                @If Model.コアバリュー評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                    @<td>@Model.AssessmentGradeModel.RCV</td>
                    @<td>@Model.コアバリュー_最終評価</td>
                    @<td>@Model.コアバリュー_点数</td>
                    @<td>@Model.コアバリュー_ウエイト%</td>
                    @<td>@Model.コアバリュー_ウエイト点数</td>
                Else
                    @<td>-</td>
                    @<td>-</td>
                    @<td>-</td>
                    @<td>@Model.コアバリュー_ウエイト%</td>
                    @<td>-</td>
                End If
            </tr>
        End If
        <tr>
            <td colspan="4"> 合計</td>
            <td>100%</td>
            @If Model.評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                @<td>@Model.総合点</td>
            Else
                @<td>-</td>
            End If
        </tr>
        <tr>
            <td colspan="5" Class="t-right">総合評価</td>
            @If Model.評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                @<td class="t-look">@Model.総合評価</td>
            Else
                @<td class="t-look">-</td>
            End If
        </tr>
    </table>

    <div Class="flex-center" style="margin: 30px;">
        @Url.ButtonReturn()
        @If Model.評価確定ボタン表示 Then
            @Using Html.CustomBeginForm("Decision", "IntegratedAssessment", id:="", clazz:="decision-form")
                @Html.AntiForgeryToken()
                @Html.Hidden("i", Model.AssessmentEmployeeId)
                @MyFormHelper.CustomSubmit("決定する", clazz:="decision-button mar-l-20 red")
            End Using
        End If

        @If Model.評価公開ボタン Then
            @Using Html.CustomBeginForm("Open", "IntegratedAssessment", id:="", clazz:="open-form")
                @Html.AntiForgeryToken()
                @Html.Hidden("i", Model.AssessmentEmployeeId)
                @MyFormHelper.CustomSubmit("評価公開", clazz:="open-button mar-l-20 red")
            End Using
        End If
    </div>
</div>

