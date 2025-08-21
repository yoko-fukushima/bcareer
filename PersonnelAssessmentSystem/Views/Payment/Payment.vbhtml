@ModelType PaymentViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 2
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Using Html.CustomBeginForm("Payment", "Payment", method:=FormMethod.Get, id:="careerpath-select-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, clazz:="combobox")
            @Url.ButtonJS("検索", "", clazz:="btn-default mar-l-40")
        </div>
    End Using

    @Html.Partial("CareerPath/_CareerPathTabPartial", Model.CareerPathId)

    <section class="l-contents-wrapp">
        <div class="l-midashi">
            <p>@Model.キャリアパスタイトル</p>
        </div>

        <div class="l-xslimtable-wrapp">
            <table class="t-paymenttop">
                <tbody>
                    <tr>
                        <th class="" colspan="2">基本給テーブル</th>
                    </tr>

                    @For Each item In Model.SalaryList
                        @<tr>
                            <td>
                                @item.Text
                            </td>
                            <td>
                                @Url.Button("編集", "Salary", "Payment", options:=New With {.id = item.Value}, clazz:="btn-default")
                            </td>
                        </tr>
                    Next
                    <tr>
                        <td class="" colspan="2">
                            @Url.Button("新規作成", "CreateSalary", "Payment", clazz:="btn-default black", options:=New With {Model.CareerPathId})
                        </td>
                    </tr>
                </tbody>
            </table>

            <table Class="t-paymenttop">
                <tbody>
                    <tr>
                        <th Class="" colspan="2">賞与設定</th>
                    </tr>
                    <tr>
                        <td> 計算方法</td>
                        <td>
                            @If Model.キャリアパス.会計設定.賞与支払い方法 = G.BONUS_TYPE_MONTH Then
                                If Model.キャリアパス.会計設定.評価別で月数を設定 = True Then
                                    @<text>評価別で月数を設定</text>
                                Else
                                    @<text>給与の@(Model.キャリアパス.会計設定.賞与支払い月数)か月分</text>
                                End If
                            Else
                                @<text>テーブル</text>
                            End If
                        </td>
                    </tr>
                    <tr>
                        <td>賞与支払</td>
                        <td>
                            @If Model.キャリアパス.会計設定.賞与支払い方法 = G.BONUS_TYPE_MONTH Then
                                @<div style="margin-bottom: 5px">
                                    @If Model.キャリアパス.会計設定.賞与月数1回目支払 Then
                                        @<text>1回目賞与: ○</text>
                                    Else
                                        @<text>1回目賞与: ー</text>
                                    End If
                                </div>
                                @<div style="margin-bottom: 5px">
                                    @If Model.キャリアパス.会計設定.賞与月数2回目支払 Then
                                        @<text>2回目賞与: ○</text>
                                    Else
                                        @<text>2回目賞与: ー</text>
                                    End If
                                </div>
                            Else
                                @<div style="margin-bottom: 5px">
                                    @If Model.キャリアパス.会計設定.賞与上期支払 Then
                                        @<text>上期賞与: ○</text>
                                    Else
                                        @<text>上期賞与: ー</text>
                                    End If
                                </div>
                                @<div style="margin-bottom: 5px">
                                    @If Model.キャリアパス.会計設定.賞与下期支払 Then
                                        @<text>下期賞与: ○</text>
                                    Else
                                        @<text>下期賞与: ー</text>
                                    End If
                                </div>
                            End If
                        </td>
                    </tr>
                    <tr>
                        <td>賞与支払備考<br />(PDFに記載されます)</td>
                        <td>
                            <div style="margin-bottom: 5px">
                                1回目支払: @(Model.キャリアパス.会計設定.賞与1支給メモ)
                            </div>
                            <div style="margin-bottom: 5px">
                                2回目支払: @(Model.キャリアパス.会計設定.賞与2支給メモ)
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td Class="" colspan="2">
                            @If Model.キャリアパス.評価回数 = 2 And Model.キャリアパス.評価期間設定.評価回数設定 = 2 Then
                                If Model.キャリアパス.会計設定.賞与支払い方法 = G.BONUS_TYPE_TABLE Then
                                    @Url.Button("賞与設定", "SettingBonusTable", "Payment", clazz:="btn-default black", options:=New With {.CareerPathId = Model.CareerPathId})
                                Else
                                    @<text>1回目の総合評価設定のみで設定できます</text>
                                End If
                            Else
                                @Url.Button("賞与設定", "SettingBonus", "Payment", clazz:="btn-default black", options:=New With {.CareerPathId = Model.CareerPathId})
                            End If
                        </td>
                    </tr>
                </tbody>
            </table>

            <table class="t-paymenttop">
                <tbody>
                    <tr>
                        <th class="" colspan="2">賞与テーブル</th>
                    </tr>
                    @For Each item In Model.BonusList
                        @<tr>
                            <td>
                                @item.Text
                            </td>
                            <td>
                                @Url.Button("編集", "Bonus", "Payment", options:=New With {.id = item.Value}, clazz:="btn-default")
                            </td>
                        </tr>
                    Next
                    <tr>
                        <td colspan="2">
                            @Url.Button("新規作成", "CreateBonus", "Payment", clazz:="btn-default black", options:=New With {Model.CareerPathId})
                        </td>
                    </tr>
                </tbody>
            </table>

            <table class="t-paymenttop">
                <tbody>
                    <tr>
                        <th class="" colspan="2">固定手当テーブル</th>
                    </tr>
                    @For Each item In Model.StaticAllowanceList
                        @<tr>
                            <td>
                                @item.Text
                            </td>
                            <td>
                                @Url.Button("編集", "StaticAllowance", "Payment", options:=New With {.id = item.Value}, clazz:="btn-default")
                            </td>
                        </tr>
                    Next
                    <tr>
                        <td class="" colspan="2">
                            @Url.Button("新規作成", "CreateStaticAllowance", "Payment", clazz:="btn-default black", options:=New With {Model.CareerPathId})
                        </td>
                    </tr>
                </tbody>
            </table>

            <table class="t-paymenttop">
                <tbody>
                    <tr>
                        <th class="" colspan="2">業務（ステージ連動）手当テーブル</th>
                    </tr>
                    @For Each item In Model.DynamicAllowanceList
                        @<tr>
                            <td>
                                @item.Text
                            </td>
                            <td>
                                @Url.Button("編集", "DynamicAllowance", "Payment", options:=New With {.id = item.Value}, clazz:="btn-default")
                            </td>
                        </tr>
                    Next
                    <tr>
                        <td class="" colspan="2">
                            @Url.Button("新規作成", "CreateDynamicAllowance", "Payment", clazz:="btn-default black", options:=New With {Model.CareerPathId})
                        </td>
                    </tr>
                </tbody>
            </table>

            <table class="t-paymenttop">
                <tbody>
                    <tr>
                        <th class="" colspan="2">シミュレーション</th>
                    </tr>
                    @For Each item In Model.SimulationList
                        @<tr>
                            <td>
                                @item.Text
                            </td>
                            <td>
                                @Url.Button("表示", "IncomeSimulation", "Payment", clazz:="btn-default", options:=New With {.simulationId = item.Value})
                            </td>
                        </tr>
                    Next
                    <tr>
                        <td class="" colspan="2">
                            @Url.Button("新規作成", "CreateIncomeSimulation", "Payment", clazz:="btn-default black", options:=New With {Model.CareerPathId})
                        </td>
                    </tr>
                </tbody>
            </table>

            <table class="t-paymenttop">
                <tr>
                    <th class="">社員支給一覧</th>
                </tr>
                <tr>
                    <td>
                        @If Not Model.IsCurrentSetting Then
                            @Url.Button("表示", "Incomes", "Payment", clazz:="btn-default black", options:=New With {Model.CareerPathId})
                        Else
                            @<text>-</text>
                        End If
                    </td>
                </tr>
            </table>

            <div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </div>
    </section>
</div><!-- /l-page-wrapp -->

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
End Section
