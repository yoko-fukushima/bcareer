@ModelType CareerPathPaymentPageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp">

        @Html.Partial("_MessagePartial")

        @Using Html.CustomBeginForm("SettingBonusTable", "Payment", id:="save-form")

            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.CareerPathId)
            @<text>
                <div>
                    <div style="text-align: center; font-size: 20px; font-weight: bold; margin: 10px;">賞与テーブル設定</div>
                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.会計設定.賞与上期支払, clazzLabel:="half", clazzInputWrapp:="half", id1:="first-bonus1", id2:="first-bonus2", text1:="有", text2:="無")
                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.会計設定.賞与下期支払, clazzLabel:="half", clazzInputWrapp:="half", id1:="second-bonus1", id2:="second-bonus2", text1:="有", text2:="無")
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </text>
        End Using
    </section>
</div><!-- /l-page-wrapp -->

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/setting-bonus-table.js" charset="UTF-8"></script>
End Section
