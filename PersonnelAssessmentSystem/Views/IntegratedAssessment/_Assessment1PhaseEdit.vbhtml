@ModelType IntegratedAssessmentPageViewModel

@Using Html.CustomBeginForm("DecisionAndSave", "IntegratedAssessment", id:="save-form")

    @Html.AntiForgeryToken()

    @<text>

        @Html.HiddenFor(Function(m) m.UserSEQ)
        @Html.HiddenFor(Function(m) m.Year)
        @Html.Hidden("i", Model.E1.AssessmentEmployeeId)

        <div class="l-xslimtable-wrapp">
            <table class="t-evaluation">
                <tr>
                    <th colspan="6" class="t-red">@(Model.E1.年度)年度 @(Model.E1.評価回数)回 総合評価</th>
                </tr>
                <tr>
                    <td colspan="6" class="t-stagelevel">
                        期初ステージ：<span>@Model.E1.期初ステージ名</span>
                        @If Model.E1.個人ランク表示フラグ Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<p style="display:inline">期初ランク：</p>@<span>@Model.E1.期初ランク</span>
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
                @If Model.E1.目標達成を評価フラグ Then
                    @If Model.E1.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                        @<tr>
                            <td>目標達成(MBO)上期</td>
                            @If Model.E1.目標管理_上期評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                                @<td>@Model.E1.AssessmentGradeModel.RT1</td>
                                @<td>@Model.E1.目標管理_上期最終評価</td>
                                @<td>@Model.E1.目標管理_上期点数</td>
                                @<td>@Model.E1.目標管理_上期ウエイト%</td>
                                @<td>@Model.E1.目標管理_上期ウエイト点数</td>
                            Else
                                @<td>-</td>
                                @<td>-</td>
                                @<td>-</td>
                                @<td>@Model.E1.目標管理_上期ウエイト%</td>
                                @<td>-</td>
                            End If
                        </tr>
                    End If
                    @<tr>
                        <td>目標達成(MBO)@If Model.E1.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then@<text>下期</text>End If</td>
                        @If Model.E1.目標管理_下期評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<td>@Model.E1.AssessmentGradeModel.RT2</td>
                            @<td>@Model.E1.目標管理_下期最終評価</td>
                            @<td>@Model.E1.目標管理_下期点数</td>
                            @<td>@Model.E1.目標管理_下期ウエイト%</td>
                            @<td>@Model.E1.目標管理_下期ウエイト点数</td>
                        Else
                            @<td>-</td>
                            @<td>-</td>
                            @<td>-</td>
                            @<td>@Model.E1.目標管理_下期ウエイト%</td>
                            @<td>-</td>
                        End If
                    </tr>
                End If
                @If Model.E1.コンピテンシー評価フラグ Then
                    @<tr>
                        <td>能力(コンピテンシー)</td>
                        @If Model.E1.コンピテンシー評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<td>@Model.E1.AssessmentGradeModel.RCP</td>
                            @<td>@Model.E1.コンピテンシー_最終評価</td>
                            @<td>@Model.E1.コンピテンシー_点数</td>
                            @<td>@Model.E1.コンピテンシー_ウエイト%</td>
                            @<td>@Model.E1.コンピテンシー_ウエイト点数</td>
                        Else
                            @<td>-</td>
                            @<td>-</td>
                            @<td>-</td>
                            @<td>@Model.E1.コンピテンシー_ウエイト%</td>
                            @<td>-</td>
                        End If
                    </tr>
                End If
                @If Model.E1.コアバリュー評価フラグ Then
                    @<tr>
                        <td>価値観(コア・バリュー)</td>
                        @If Model.E1.コアバリュー評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<td>@Model.E1.AssessmentGradeModel.RCV</td>
                            @<td>@Model.E1.コアバリュー_最終評価</td>
                            @<td>@Model.E1.コアバリュー_点数</td>
                            @<td>@Model.E1.コアバリュー_ウエイト%</td>
                            @<td>@Model.E1.コアバリュー_ウエイト点数</td>
                        Else
                            @<td>-</td>
                            @<td>-</td>
                            @<td>-</td>
                            @<td>@Model.E1.コアバリュー_ウエイト%</td>
                            @<td>-</td>
                        End If
                    </tr>
                End If
                <tr>
                    <td colspan="4"> 合計</td>
                    <td>100%</td>
                    @If Model.E1.評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                        @<td>@Model.E1.総合点</td>
                    Else
                        @<td>-</td>
                    End If
                </tr>
                <tr>
                    <td colspan="5" Class="t-right">総合評価</td>
                    @If Model.E1.評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                        @<td class="t-look">@Model.E1.総合評価</td>
                    Else
                        @<td class="t-look">-</td>
                    End If
                </tr>

                @Code
                    ViewBag.IntegratedAssessmentTableColspan = 6
                End Code
                @Html.Partial("_AssessmentEdit")
            </table>
        </div>

        <div Class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
            @If Model.E1.評価確定ボタン表示 Then
                @Url.ButtonJS("評価決定する", "", id:="save-button", clazz:="mar-l-20 red")
            End If
        </div>
    </text>
                    End Using

<div Class="flex-center l-buttons-wrapp">
    @If Model.E1.評価公開ボタン Then
        @Using Html.CustomBeginForm("Open", "IntegratedAssessment", id:="", clazz:="open-form")
            @Html.AntiForgeryToken()
            @Html.Hidden("i", Model.E1.AssessmentEmployeeId)
            @MyFormHelper.CustomSubmit("評価公開", clazz:="open-button red")
        End Using
    End If
</div>
