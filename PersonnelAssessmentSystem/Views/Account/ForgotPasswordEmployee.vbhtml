@ModelType RegistEmployeeViewModel

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-red">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/orion_lock-opened.svg" />パスワード変更</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white pad">

        <div class="l-mordalconfirm-wrapp_no-margin">
            @Html.Partial("_MessagePartial")
        </div>

        <section Class="l-slimtable-wrapp">
            @Using Html.CustomBeginForm("ForgotPasswordEmployee", "Account")
                @Html.AntiForgeryToken()

                @Html.ComponentTextBoxFor(Function(m) m.認証キー, clazzLabel:="half")

                @<div class="password-explain">
                    パスワードは8文字以上を入力してください。
                </div>
                @Html.ComponentPasswordFor(Function(m) m.パスワード, clazzLabel:="half")
                @Html.ComponentPasswordFor(Function(m) m.パスワード確認, clazzLabel:="half")

                @<div Class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @MyFormHelper.CustomSubmit(value:="変更する", clazz:="mar-l-20 red")
                </div>
            End Using
        </section>
    </div><!-- /l-page_white -->
</div><!-- /l-page-wrapp -->


@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            submitAction.setLoadingAndSubmit();
        });
    </script>
End Section
