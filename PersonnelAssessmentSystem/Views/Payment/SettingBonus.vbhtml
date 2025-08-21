@ModelType CareerPathPaymentPageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp">

        @Html.Partial("_MessagePartial")

        @Using Html.CustomBeginForm("SettingBonus", "Payment", id:="save-form")

            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.CareerPathId)
            @<text>
                <div class="form-item">
                    @Html.ComponentDropDownListFor(Function(m) m.賞与Id, FormatUtil.ConvertList(Model.賞与一覧, Model.賞与Id), clazzLabel:="half", id:="bonusCalCode", label:="賞与テーブルを選択")
                </div>

                <div class="form-item">
                    @Html.CustomLabelFor(Function(m) m.会計設定.賞与支払い方法, clazz:="half")

                    <div style="width: 50%; padding-left: 15px;">
                        <div class="mar-b-10">
                            @Html.CustomRadioButtonFor(Function(m) m.会計設定.賞与支払い方法, G.BONUS_TYPE_TABLE, clazz:="bonus-type", id:="bonus-type-table")
                            <label for="bonus-type-table">賞与テーブルを使う</label>
                        </div>
                        <div>
                            @Html.CustomRadioButtonFor(Function(m) m.会計設定.賞与支払い方法, G.BONUS_TYPE_MONTH, clazz:="bonus-type", id:="bonus-type-month")
                            <label for="bonus-type-month">基本給×月数にする</label>
                        </div>
                    </div>
                </div>

                <div id="number-month-cal-radio">
                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.評価別で月数を設定, clazzLabel:="half", clazzInputWrapp:="half", id1:="number-of-month1", id2:="number-of-month2", text1:="する", text2:="しない")
                </div>

                <div id="number-month-cal-table">
                    @Html.ComponentTextBoxFor(Function(m) m.SS, clazzLabel:="half", clazzInputWrapp:="half", labelName:="SS:")
                    @Html.ComponentTextBoxFor(Function(m) m.S, clazzLabel:="half", clazzInputWrapp:="half", labelName:="S:")
                    @Html.ComponentTextBoxFor(Function(m) m.A, clazzLabel:="half", clazzInputWrapp:="half", labelName:="A:")
                    @Html.ComponentTextBoxFor(Function(m) m.B, clazzLabel:="half", clazzInputWrapp:="half", labelName:="B:")
                    @Html.ComponentTextBoxFor(Function(m) m.C, clazzLabel:="half", clazzInputWrapp:="half", labelName:="C:")
                    <div class="flex-center">
                        ※ 小数点以下2桁まで指定できます。
                    </div>
                </div>

                <div id="number-bonus-type-table">
                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.会計設定.賞与上期支払, clazzLabel:="half", clazzInputWrapp:="half", id1:="first-bonus1", id2:="first-bonus2", text1:="有", text2:="無")
                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.会計設定.賞与下期支払, clazzLabel:="half", clazzInputWrapp:="half", id1:="second-bonus1", id2:="second-bonus2", text1:="有", text2:="無")
                </div>

                <div id="number-bonus-type-month">
                    <div id="bonus-payment-month-textbox">
                        @Html.ComponentTextBoxFor(Function(m) m.会計設定.賞与支払い月数, clazzLabel:="half", clazzInputWrapp:="half")
                        <div class="flex-center">
                            ※ 小数点以下2桁まで指定できます。
                        </div>
                    </div>

                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.会計設定.賞与月数1回目支払, clazzLabel:="half", clazzInputWrapp:="half", id1:="month1-bonus1", id2:="month1-bonus2", text1:="有", text2:="無")
                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.会計設定.賞与月数2回目支払, clazzLabel:="half", clazzInputWrapp:="half", id1:="month2-bonus1", id2:="month2-bonus2", text1:="有", text2:="無")

                    <div class="form-item-check" id="fix-allowance-table">
                        <label class="form-item_ttl ex-form-label half">各種手当を月給に含める</label>
                        <label class="form-item_ttl ex-form-label half fix-allowance">固定手当テーブル</label>

                        @If Model.ListFixedAllowance IsNot Nothing AndAlso Model.ListFixedAllowance.Count() > 0 Then
                            @<div class="checkbox-group">
                                @For i As Integer = 0 To Model.ListFixedAllowance.Count - 1
                                    @Code
                                        Dim indexI = i
                                    End Code
                                    @Html.ComponentCheckBoxFor(Function(m) Model.ListFixedAllowance(indexI).FixedAllowanceChecked, clazzLabel:="checkbox-label", labelName:=Model.ListFixedAllowance(indexI).DisplayName)
                                    @Html.HiddenFor(Function(m) Model.ListFixedAllowance(indexI).ItemId)
                                        Next
                            </div>
                        End If

                        <label class="form-item_ttl ex-form-label half work-allowance">業務(ステージ連動) 手当テーブル</label>
                        <div class="checkbox-group">
                            @Html.ComponentCheckBoxFor(Function(m) m.連動手当を含める, clazzLabel:="checkbox-label")
                        </div>
                    </div>

                    <div class="description">
                        <div class="description_item">
                            <div class="description_title">
                                1回目支払と2回目支払の両方にチェックを入れた場合
                            </div>
                            ○ 基本給×月数 が 1回目と2回目 に支払われる設定となります
                        </div>
                        <div class="description_item">
                            <div class="description_title">
                                1回目支払と2回目支払のどちらかにチェックを入れた場合
                            </div>
                            ○ 基本給×月数 が 1回で支払われる設定となります
                        </div>
                    </div>
                </div>

                <hr style="width:80%">

                @Html.ComponentTextBoxFor(Function(m) m.会計設定.賞与1支給メモ, clazzLabel:="half", clazzInputWrapp:="half")
                @Html.ComponentTextBoxFor(Function(m) m.会計設定.賞与2支給メモ, clazzLabel:="half", clazzInputWrapp:="half")

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </text>
        End Using
    </section>
</div><!-- /l-page-wrapp -->

<link rel="stylesheet" type="text/css" href="~/Content/setting-bonus.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/setting-bonus.js" charset="UTF-8"></script>
End Section


