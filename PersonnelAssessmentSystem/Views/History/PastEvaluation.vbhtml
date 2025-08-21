@ModelType PastEvaluationViewModel

@Code
    ' 管理者ページではないが、CSSのレイアウトがしやすいので管理者ページとして扱う
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-pink">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5>評価履歴</h5>
            </div>
        </div>
    </section>

    @Html.Partial("Parts/_BreadCrumb")

    @Html.Partial("_MessagePartial")

    <section>
        <h6 class="l-page-subttl">過去の評価者一覧</h6>
    </section>

    <section class="l-contents-wrapp">

        <div class="l-page-midashittl mb20">@(Model.year)年度</div>

        <div class="l-year">
            @Using Html.CustomBeginForm("PastEvaluation", "History", method:=FormMethod.Get, id:="change-year-form")
                @<div class="flex-center">
                    @Html.CustomDropDownListFor(Function(m) m.year, Model.年度一覧, optionlLabel:="評価が存在しません", clazz:="")
                    @Url.ButtonJS("検索", "")
                </div>
            End Using
        </div>

        <div class="l-xlargetable-wrapp">
            <table class="t-annual-evaluation-generic">
                <thead>
                    <tr>
                        <th class="">氏名</th>
                        <th class="">評価回数</th>
                        <th class="">個人総合評価</th>
                        <th class="">目標管理<br />(上期)</th>
                        <th class="">目標管理<br />(下期)</th>
                        <th class="">コンピテンシー</th>
                        <th class="">コアバリュー</th>
                        <th class="">賞与支給<br />通知書</th>
                        <th class="">昇給・賞与<br />通知書</th>
                    </tr>
                </thead>
                <tbody>
                    @Code Dim e = 0 End Code
                    @For Each employee As HistoryViewModel In Model.List
                        @Code Dim i = 0 End Code

                        @For Each item As HistoryEvaluationViewModel In employee.評価一覧
                            @Code
                                Dim css = If(e Mod 2 = 0, "t-greycell", "")
                            End Code
                            @<tr>
                                @If i = 0 Then
                                    @<td class="@css" rowspan="@employee.評価一覧.Count">@item.氏名</td>
                                End If
                                <td class="@css" style="font-weight:unset;">@String.Format("{0}回目", item.評価回数)</td>
                                <td class="@css">
                                    @Html.CustomActionLink(item.総合評価進捗名, "Assessment", "IntegratedAssessment", New With {.year = Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.Class = "under"})
                                </td>
                                <td class="@css">
                                    @If item.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                                        @Html.CustomActionLink(item.目標管理_上期進捗名, "TargetSheet", "Target", New With {.i = item.AssessmentEmployeeId, .h = G.HALF_FIRST}, New With {.Class = "under"})
                                    Else
                                        @<text>-</text>
                                    End If
                                </td>
                                <td class="@css">
                                    @Html.CustomActionLink(item.目標管理_下期進捗名, "TargetSheet", "Target", New With {.i = item.AssessmentEmployeeId, .h = G.HALF_SECOND}, New With {.Class = "under"})
                                </td>
                                <td class="@css">
                                    @If item.コンピテンシー評価フラグ Then
                                        @Html.CustomActionLink(item.コンピテンシー進捗名, "CompetencySheet", "Competency", New With {.i = item.AssessmentEmployeeId}, New With {.class = "under"})
                                    Else
                                        @<text>-</text>
                                    End If
                                </td>
                                <td class="@css">
                                    @If item.コアバリュー評価フラグ Then
                                        @Html.CustomActionLink(item.コアバリュー進捗名, "CoreValueTotal", "CoreValue", New With {item.AssessmentEmployeeId}, New With {.class = "under"})
                                    Else
                                        @<text>-</text>
                                    End If
                                </td>

                                <!-- ボーナス -->
                                <td class="@css">
                                    @If item.二次次評価者 Then
                                        @If item.評価回数設定 = 1 And item.目標管理_上期進捗 >= TargetStatus._08_CheckApprovalEnd02 Then
                                            @Html.CustomActionLink("ダウンロード", "Bonus", "AssessmentResult", New With {item.AssessmentEmployeeId}, New With {.class = "under"})
                                        ElseIf item.評価回数設定 = 2 And item.評価回数 = 1 And item.目標管理_下期進捗 >= TargetStatus._09_AssessmentEnd Then
                                            @Html.CustomActionLink("ダウンロード", "Bonus2Times", "AssessmentResult", New With {item.AssessmentEmployeeId}, New With {.class = "under"})
                                        Else
                                            @<text>-</text>
                                        End If
                                    Else
                                            @<text>-</text>
                                    End If
                                </td>

                                <!-- 昇給・ボーナス -->
                                <td class="@css">
                                    @If item.二次次評価者 Then
                                        @If item.評価回数設定 = 1 And item.目標管理_下期進捗 >= TargetStatus._09_AssessmentEnd Then
                                            @Html.CustomActionLink("ダウンロード", "Salary", "AssessmentResult", New With {item.AssessmentEmployeeId}, New With {.class = "under"})
                                        ElseIf item.評価回数設定 = 2 And item.評価回数 = 2 And item.目標管理_下期進捗 >= TargetStatus._09_AssessmentEnd Then
                                            @Html.CustomActionLink("ダウンロード", "Salary2Times", "AssessmentResult", New With {item.AssessmentEmployeeId}, New With {.class = "under"})
                                        Else
                                            @<text>-</text>
                                        End If
                                    Else
                                        @<text>-</text>
                                    End If
                                </td>
                            </tr>
                            @Code
                                i += 1
                            End Code
                        Next
                        @Code
                            e += 1
                        End Code
                    Next
                </tbody>
            </table>
        </div>

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>
    </section>
</div><!-- /l-page-wrapp -->
