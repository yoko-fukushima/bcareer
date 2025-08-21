@ModelType PaymentSheetViewModel
@Code ViewBag.IsAdminPage = True End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp" style="max-width: none;">

        @Html.Partial("_MessagePartial")

        <div class="l-year">
            @Using Html.CustomBeginForm("Incomes", "Payment", method:=FormMethod.Get, id:="change-year-form")

                @<div class="flex-center">
                    @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:=Nothing, clazz:="")
                    @Url.ButtonJS("検索", "")
                </div>
            End Using
        </div>

        <div class="l-largetable-wrapp" style="max-width: 2000px; padding: 0px 20px 0px 20px;">
            <table class="t-paymentsalary-list">
                <thead>
                    <tr>
                        <th rowspan="2" class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).社員番号)</th>
                        <th rowspan="2" class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).氏名)</th>
                        <th rowspan="2" class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).部署)</th>
                        <th rowspan="2" class="t-border">総合評価回数</th>
                        <th rowspan="2" class="t-border"><label for="">期初<br />ステージ</label></th>
                        <th rowspan="2" class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).評価一覧(0).ランク)</th>
                        <th rowspan="2" class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).評価一覧(0).基本給)</th>
                        <th colspan="2">手当</th>
                        <th rowspan="2" class="t-border">調整給</th>
                        <th rowspan="2" class="t-border tooltip">
                            調整含む給与<i class="far fa-question-circle"></i>
                            <div>
                                基本給＋手当＋調整給
                            </div>
                        </th>
                        <th rowspan="2" class="t-border">調整賞与<br />(上期)</th>
                        <th rowspan="2" class="t-border">調整含む賞与<br />(上期)</th>
                        <th rowspan="2" class="t-border">調整賞与<br />(下期)</th>
                        <th rowspan="2" class="t-border">調整含む賞与<br />(下期)</th>
                        @If Model.総合評価回数設定 >= 2 Then
                            @<th rowspan="2" Class="t-border tooltip">
                                半期<i class="far fa-question-circle"></i>
                                <div>
                                    (調整給を含む給与×6)<br />
                                    ＋<br />
                                    調整給含む賞与(上期)<br />
                                    ＋<br />
                                    調整給含む賞与(下期)
                                </div>
                            </th>
                        End If
                        <th rowspan="2" Class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).所定労働時間)</th>
                        <th rowspan="2" Class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).労働日数)</th>
                        <th rowspan="2" Class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).年間)</th>
                    </tr>
                    <tr>
                        <th class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).評価一覧(0).連動)</th>
                        <th class="t-border">@Html.LabelFor(Function(m) m.社員一覧(0).評価一覧(0).固定)</th>
                    </tr>
                </thead>
                <tbody>
                    @For i As Integer = 0 To Model.社員一覧.Count - 1
                        @Code
                            Dim employee = Model.社員一覧(i)
                        End Code
                        @For j As Integer = 0 To employee.評価一覧.Count - 1
                            @Code
                                Dim evaluation = employee.評価一覧(j)
                            End Code
                            @<tr class="@If i Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                                @If j = 0 Then
                                    @<td rowspan="@employee.評価一覧.Count">@employee.社員番号</td>
                                    @<td rowspan="@employee.評価一覧.Count">@employee.氏名</td>
                                    @<td rowspan="@employee.評価一覧.Count">@employee.部署</td>
                                End If
                                <td>@(evaluation.評価回数)回目</td>
                                <td>@evaluation.期初ステージタイトル</td>
                                <td>@evaluation.ランク</td>
                                <td class="delimiter-yen-element">@evaluation.基本給</td>
                                <td class="delimiter-yen-element">@evaluation.連動</td>
                                <td class="delimiter-yen-element">@evaluation.固定</td>
                                <td class="delimiter-yen-element-allow-minus">@evaluation.調整給額</td>
                                <td class="delimiter-yen-element-allow-minus">@evaluation.調整給含む給与</td>

                                <!-- 調整賞与(上期) -->
                                @If evaluation.賞与支払い方法 = G.BONUS_TYPE_MONTH And evaluation.評価回数設定 = 2 Then
                                    @<td class="delimiter-yen-element">-</td>
                                Else
                                    @<td class="delimiter-yen-element-allow-minus">@evaluation.調整賞与1</td>
                                End If

                                <!-- 上期賞与 -->
                                @If evaluation.賞与支払い方法 = G.BONUS_TYPE_MONTH And evaluation.評価回数設定 = 2 Then
                                    @<td>-</td>
                                ElseIf evaluation.賞与支払い方法 = G.BONUS_TYPE_MONTH And evaluation.評価回数設定 = 1 And Not evaluation.賞与月数1回目支払 Then
                                    @<td>-</td>
                                ElseIf evaluation.賞与支払い方法 = G.BONUS_TYPE_TABLE And Not evaluation.賞与上期支払 Then
                                    @<td>-</td>
                                ElseIf evaluation.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                                    @If evaluation.目標管理_上期進捗 >= TargetStatus._08_CheckApprovalEnd02 Then
                                        @<td class="delimiter-yen-element-allow-minus">@evaluation.計算支払.調整含む賞与_上期</td>
                                    Else
                                        @<td class="delimiter-yen-element">
                                            @If evaluation.計算支払.調整含む賞与_上期 >= 0 Then
                                                @String.Format("未評価({0:#,0})", evaluation.計算支払.調整含む賞与_上期)
                                            Else
                                                @String.Format("未評価(▲{0:#,0})", evaluation.計算支払.調整含む賞与_上期 * -1)
                                            End If
                                        </td>
                                    End If
                                Else
                                    @<td>-</td>
                                End If

                                <!-- 調整賞与(下期) -->
                                @If evaluation.賞与支払い方法 = G.BONUS_TYPE_MONTH And evaluation.評価回数設定 = 2 Then
                                    @<td class="delimiter-yen-element-allow-minus">@evaluation.調整賞与1</td>
                                Else
                                    @<td class="delimiter-yen-element-allow-minus">@evaluation.調整賞与2</td>
                                End If

                                <!-- 下期賞与 -->
                                @If evaluation.賞与支払い方法 = G.BONUS_TYPE_MONTH And evaluation.評価回数設定 = 1 And Not evaluation.賞与月数2回目支払 Then
                                    @<td>-</td>
                                ElseIf evaluation.賞与支払い方法 = G.BONUS_TYPE_MONTH And evaluation.評価回数設定 = 2 And evaluation.評価回数 = 1 And Not evaluation.賞与月数1回目支払 Then
                                    @<td>-</td>
                                ElseIf evaluation.賞与支払い方法 = G.BONUS_TYPE_MONTH And evaluation.評価回数設定 = 2 And evaluation.評価回数 = 2 And Not evaluation.賞与月数2回目支払 Then
                                    @<td>-</td>
                                ElseIf evaluation.賞与支払い方法 = G.BONUS_TYPE_TABLE And Not evaluation.賞与下期支払 Then
                                    @<td>-</td>
                                ElseIf evaluation.目標管理_下期進捗 >= TargetStatus._08_CheckApprovalEnd02 Then
                                    @<td class="delimiter-yen-element-allow-minus">@evaluation.計算支払.調整含む賞与_下期</td>
                                Else
                                    @<td class="delimiter-yen-element">
                                        @If evaluation.計算支払.調整含む賞与_下期 >= 0 Then
                                            @String.Format("未評価({0:#,0})", evaluation.計算支払.調整含む賞与_下期)
                                        Else
                                            @String.Format("未評価(▲{0:#,0})", evaluation.計算支払.調整含む賞与_下期 * -1)
                                        End If
                                    </td>
                                End If

                                @If Model.総合評価回数設定 >= 2 Then
                                    @<td class="delimiter-yen-element-allow-minus">@evaluation.計算支払.半期</td>
                                End If

                                @If j = 0 Then
                                    @<td rowspan="@employee.評価一覧.Count" class="delimiter-yen-element-allow-minus">@employee.所定労働時間</td>
                                End If

                                @If j = 0 Then
                                    @<td rowspan="@employee.評価一覧.Count" class="delimiter-yen-element-allow-minus">@employee.労働日数</td>
                                End If

                                @If j = 0 Then
                                    @<td rowspan="@employee.評価一覧.Count" class="delimiter-yen-element-allow-minus">@employee.年間</td>
                                End If
                            </tr>
                        Next
                    Next
                </tbody>
            </table>
        </div>

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>

    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/payment-sheet.js" charset="UTF-8"></script>
End Section

