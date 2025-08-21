@ModelType ReviewerEmployeePageViewModel
@Code
    ViewBag.ReviewTagActive = G.REVIEW_TYPE_All
    ViewBag.ReviewTagYear = Model.Year
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_BossProgressReview")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        @Html.Partial("Reviewer/_ReviewerTabPartial")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <div class="l-year">
                @Using Html.CustomBeginForm("ReviewerAll", "Reviewer", method:=FormMethod.Get, id:="change-year-form")
                    @<div class="flex-center">
                        @Html.CustomDropDownListFor(Function(m) m.Year, Model.年度一覧, optionlLabel:="-")
                        @Url.ButtonJS("検索", "", id:="change-year-button")
                    </div>
                End Using
            </div>

            <div class="l-xlargetable-wrapp">
                <table class="t-annual-evaluation-generic">
                    <thead>
                        <tr>
                            <th class="">氏名</th>
                            <th class="">評価回数</th>
                            <th class="">キャリアパス名</th>
                            <th class="">個人総合評価</th>
                            <th class="">目標管理(上期)</th>
                            <th class="">目標管理(下期)</th>
                            <th class="">コンピテンシー</th>
                            <th class="">コアバリュー</th>
                        </tr>
                    </thead>
                    <tbody>
                        @Code Dim e = 0 End Code
                        @For Each employee As ReviewerEmployeeViewModel In Model.評価一覧
                            @Code Dim i = 0 End Code

                            @For Each item As ReviewerEmployeeEvaluationViewModel In employee.評価一覧
                                @Code
                                    Dim css = If(e Mod 2 = 0, "t-greycell", "")
                                End Code
                                @<tr>
                                    @If i = 0 Then
                                        @<td class="@css" rowspan="@employee.評価一覧.Count">@item.社員名</td>
                                    End If
                                    <td class="@css" style="font-weight:unset;">@String.Format("{0}回目", item.評価回数)</td>
                                    <td class="@css">@item.キャリアパス名</td>

                                    <!-- 総合評価 -->
                                    <td class="@css">
                                        @If item.総合評価 IsNot Nothing Then
                                            @If item.総合評価.ボタン表示 Then
                                                @Url.Button(item.総合評価.進捗, item.総合評価.アクション, item.総合評価.コントローラ, options:=item.総合評価.パラメータ, clazz:=item.総合評価.ボタンクラス)
                                            Else
                                                @item.総合評価.進捗
                                            End If
                                        Else
                                            @<text>-</text>
                                        End If
                                    </td>

                                    <!-- 目標上期 -->
                                    <td class="@css">
                                        @If item.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                                            @If item.目標上期 IsNot Nothing Then
                                                @If item.目標上期.ボタン表示 Then
                                                    @Url.Button(item.目標上期.進捗, item.目標上期.アクション, item.目標上期.コントローラ, options:=item.目標上期.パラメータ, clazz:=item.目標上期.ボタンクラス)
                                                Else
                                                    @item.目標上期.進捗
                                                End If
                                            Else
                                                @<text>-</text>
                                            End If
                                        Else
                                            @<text>-</text>
                                        End If
                                    </td>

                                    <!-- 目標下期 -->
                                    <td class="@css">
                                        @If item.目標下期 IsNot Nothing Then
                                            @If item.目標下期.ボタン表示 Then
                                                @Url.Button(item.目標下期.進捗, item.目標下期.アクション, item.目標下期.コントローラ, options:=item.目標下期.パラメータ, clazz:=item.目標下期.ボタンクラス)
                                            Else
                                                @item.目標下期.進捗
                                            End If
                                        Else
                                            @<text>-</text>
                                        End If
                                    </td>

                                    <!-- コンピテンシー -->
                                    <td class="@css">
                                        @If item.コンピテンシー評価フラグ Then
                                            @If item.コンピテンシー IsNot Nothing Then
                                                @If item.コンピテンシー.ボタン表示 Then
                                                    @Url.Button(item.コンピテンシー.進捗, item.コンピテンシー.アクション, item.コンピテンシー.コントローラ, options:=item.コンピテンシー.パラメータ, clazz:=item.コンピテンシー.ボタンクラス)
                                                Else
                                                    @item.コンピテンシー.進捗
                                                End If
                                            Else
                                                @<text>-</text>
                                            End If
                                        Else
                                            @<text>-</text>
                                        End If
                                    </td>

                                    <!-- コアバリュー　-->
                                    <td class="@css">
                                        @If item.コアバリュー評価フラグ Then
                                            @If item.コアバリュー IsNot Nothing Then
                                                @If item.コアバリュー.ボタン表示 Then
                                                    @Url.Button(item.コアバリュー.進捗, item.コアバリュー.アクション, item.コアバリュー.コントローラ, options:=item.コアバリュー.パラメータ, clazz:=item.コアバリュー.ボタンクラス)
                                                Else
                                                    @item.コアバリュー.進捗
                                                End If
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
    </div>
</div>

