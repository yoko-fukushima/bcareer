@ModelType CompanyViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Master")

    @Html.Partial("Parts/_BreadCrumb")

    <div class="l-page-white pad">

        @Html.Partial("_MessagePartial")

        <section class="l-contents-wrapp">
            @Using Html.CustomBeginForm("CompanyDetail", "Master")

                @Html.AntiForgeryToken()

                @<text>
                    @Html.HiddenFor(Function(m) m.corpSEQ)
                    @Html.ComponentTextFor(Function(m) m.会社名称, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.会社名称カナ, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.代表者氏名, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.代表者氏名フリガナ, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.郵便番号, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.住所, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.住所フリガナ, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.電話番号, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.FAX番号, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextFor(Function(m) m.登録人数, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentDropDownListFor(Function(m) m.契約プラン, Model.契約プラン一覧, optionlLabel:=Nothing, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.個人ランク表示フラグ, text1:=" 表示する　", text2:=" 表示しない", clazzInputWrapp:="half", clazzLabel:="half")

                    <div class="flex-center l-buttons-wrapp">
                        @Url.Button("戻る", "Companies", "Master", clazz:="btn-default")
                        @Url.ButtonJS("契約プランを変更してメールで通知する", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </text>
            End Using
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/master/company-detail.js" charset="UTF-8"></script>
End Section
