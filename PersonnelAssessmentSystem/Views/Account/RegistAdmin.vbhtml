@ModelType RegistAdminViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">


    <section class="l-page-ttl-wrapp m-red">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/user-registration.svg" />ユーザ登録</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white pad">

        <div class="l-mordalconfirm-wrapp_no-margin">
            @Html.Partial("_MessagePartial")
        </div>

        <section class="l-slimtable-wrapp">

            @Using Html.CustomBeginForm("RegistAdmin", "Account")

                @Html.AntiForgeryToken()

                @<text>
                    @Html.HiddenFor(Function(m) m.メールアドレス)
                    @Html.HiddenFor(Function(m) m.ページ識別子)
                    @Html.ComponentDisplayTextFor(Function(m) m.メールアドレス)
                    @Html.ComponentTextBoxFor(Function(m) m.認証キー, clazz:="w100")
                    @Html.ComponentTextBoxFor(Function(m) m.ユーザID, clazz:="w100")
                    <div class="password-explain">
                        パスワードは8文字以上を入力してください。
                    </div>
                    @Html.ComponentPasswordFor(Function(m) m.パスワード, clazz:="w100")
                    @Html.ComponentPasswordFor(Function(m) m.パスワード確認, clazz:="w100")
                    @Html.ComponentTextBoxFor2(Function(m) m.姓, Function(m) m.名, clazz:="quater", customLabel:="姓 名")
                    @Html.ComponentTextBoxFor2(Function(m) m.姓カナ, Function(m) m.名カナ, clazz:="quater", customLabel:="姓 名(カナ)")
                    @Html.ComponentDropDownListFor(Function(m) m.契約プラン, Model.契約プラン一覧, optionlLabel:=Nothing)
                    <div class='form-item'>
                        <label class="form-item_ttl">利用規約</label>
                        <div class='form-item_answer'>
                            @Html.Partial("_利用規約")
                        </div>
                    </div>

                    <div class='form-item' style=" margin-top: 30px;">
                        <div class="form-item_answer">
                            <label class="form-item_ttl" style=" margin-left: 20px;"></label>
                            @Html.CustomCheckBoxFor(Function(m) m.利用規約, id:="terms-of-use")
                            <label style="font-weight: bold;" for="terms-of-use">&ensp;利用規約に同意する</label>
                        </div>
                    </div>

                    <div class="flex-center l-buttons-wrapp">
                        @MyFormHelper.CustomSubmit(value:="登録する", clazz:="red")
                    </div>
                </text>
            End Using
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            submitAction.setLoadingAndSubmit();
        });
    </script>
End Section
