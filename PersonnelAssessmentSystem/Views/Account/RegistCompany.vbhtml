@ModelType RegistCompanyViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-orange">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5>会社情報の設定</h5>
            </div>
            <div class="l-page-ttl_img_reg">
                <img src="/img/illust-conpitency.png" />
            </div>
        </div>
    </section>

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("RegistCompany", "Account")
            @Html.AntiForgeryToken()
            @Html.Hidden("toHome", ViewBag.ToHome)

            @Html.ComponentTextBoxFor(Function(m) m.会社名称, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.会社名称カナ, clazz:="w100")
            @Html.ComponentZipCodeFor(Function(m) m.郵便番号, Function(m) m.郵便番号2, clazz:="zipcode")
            @Html.ComponentTextBoxFor(Function(m) m.都道府県, id:="preficture", clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.住所, id:="address", clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.住所フリガナ, id:="address-kana", clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.電話番号, placeholder:="012-0123-0123", clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.FAX番号, placeholder:="012-0123-0123", clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.代表者職名, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.代表者氏名, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.代表者氏名フリガナ, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.代表者メールアドレス, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.契約プラン, clazz:="w100", isDisabled:=True)
            @Html.ComponentRadioButtonBooleanFor(Function(m) m.個人ランク表示フラグ, id1:="rank_enable", id2:="rank_disable", text1:=" 表示する　", text2:=" 表示しない", clazz:="w100")

            @<div Class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
                @MyFormHelper.CustomSubmit(value:="登録する", clazz:="mar-l-20 red")
            </div>

            If Not String.IsNullOrWhiteSpace(Model.契約プラン) Then
                @<div Class="flex-center l-buttons-wrapp">
                    @Url.Button("契約プランを変更する", "UpdatePlan", "Account")
                </div>
            End If
        End Using
    </section>

    <div id="modal-address">
        <div id="address-items">
        </div>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            submitAction.setLoadingAndSubmit();
        });
    </script>
    <script src="https://ajaxzip3.github.io/ajaxzip3.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/account/regist-company.js" charset="UTF-8"></script>
End Section
