@ModelType IntegratedAssessmentPageViewModel

@Using Html.CustomBeginForm("Save", "IntegratedAssessment", id:="save-form")

    @Html.AntiForgeryToken()

    @<text>

        @Html.HiddenFor(Function(m) m.UserSEQ)
        @Html.HiddenFor(Function(m) m.Year)

        <div class="l-xslimtable-wrapp">
            <table class="t-annual-evaluation">
                <tr>
                    <th colspan="4" class="t-red">@(Model.Year)年度 総合評価</th>
                </tr>
                <tr>
                    <td colspan="4" class="t-stagelevel">
                        期初ステージ：<span>@Model.F.期初ステージ名</span>
                        @If Model.F.個人ランク表示フラグ Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<p style="display:inline">期初ランク：</p>@<span>@Model.F.期初ランク</span>
                        End If
                    </td>
                </tr>
                <tr>
                    <th>評価項目</th>
                    <th>1回目総合点</th>
                    <th>2回目総合点</th>
                    <th>平均点</th>
                </tr>

                @If Model.F.目標達成を評価フラグ Then
                    @If Model.F.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                        @<tr>
                            <td>目標達成(MBO)上期</td>
                            @If Model.F.目標管理_上期評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                                @<td>@Model.F.目標管理_上期ウエイト点数1</td>
                                @<td>@Model.F.目標管理_上期ウエイト点数2</td>
                                @<td>@Model.F.目標管理_上期ウエイト点数</td>
                            Else
                                @<td>-</td>
                                @<td>-</td>
                                @<td>-</td>
                            End If
                        </tr>
                    End If

                    @<tr>
                        <td>目標達成(MBO)@If Model.F.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then@<text>下期</text>End If</td>
                        @If Model.F.目標管理_下期評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<td>@Model.F.目標管理_下期ウエイト点数1</td>
                            @<td>@Model.F.目標管理_下期ウエイト点数2</td>
                            @<td>@Model.F.目標管理_下期ウエイト点数</td>
                        Else
                            @<td>-</td>
                            @<td>-</td>
                            @<td>-</td>
                        End If
                    </tr>
                End If

                @If Model.F.コンピテンシー評価フラグ Then
                    @<tr>
                        <td>能力(コンピテンシー)</td>
                        @If Model.F.コンピテンシー評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<td>@Model.F.コンピテンシー_ウエイト点数1</td>
                            @<td>@Model.F.コンピテンシー_ウエイト点数2</td>
                            @<td>@Model.F.コンピテンシー_ウエイト点数</td>
                        Else
                            @<td>-</td>
                            @<td>-</td>
                            @<td>-</td>
                        End If
                    </tr>
                End If

                @If Model.F.コアバリュー評価フラグ Then
                    @<tr>
                        <td>価値観(コア・バリュー)</td>
                        @If Model.F.コアバリュー評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                            @<td>@Model.F.コアバリュー_ウエイト点数1</td>
                            @<td>@Model.F.コアバリュー_ウエイト点数2</td>
                            @<td>@Model.F.コアバリュー_ウエイト点数</td>
                        Else
                            @<td>-</td>
                            @<td>-</td>
                            @<td>-</td>
                        End If
                    </tr>
                End If

                <tr>
                    <td>合計</td>
                    @If Model.F.評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                        @<td>@Model.F.総合点1</td>
                        @<td>@Model.F.総合点2</td>
                        @<td>@Model.F.総合点</td>
                    Else
                        @<td>-</td>
                        @<td>-</td>
                        @<td>-</td>
                    End If
                </tr>
                <tr>
                    <td colspan="3" Class="t-right">総合評価</td>
                    @If Model.F.評価公開 Or Not PolicyUtil.IsSameUser(Model.UserSEQ) Then
                        @<td class="t-look">@Model.F.総合評価</td>
                    Else
                        @<td class="t-look">-</td>
                    End If
                </tr>

                @Code
                    ViewBag.IntegratedAssessmentTableColspan = 4
                End Code
                @Html.Partial("_AssessmentEdit")
            </table>
        </div>

        <div Class="flex-center" style="margin: 30px;">
            @Url.ButtonReturn()
            @If Model.IsEdit Then
                @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
            End If
        </div>
    </text>
End Using

