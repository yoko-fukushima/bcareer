@ModelType ResetPasswordViewModel

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-red">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/orion_lock-opened.svg" />パスワードのリセット</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white pad">

        @Html.Partial("_MessagePartial")

        <section Class="l-slimtable-wrapp">
            @Using Html.CustomBeginForm("ResetPassword", "Account")
                @Html.AntiForgeryToken()


                @Html.HiddenFor(Function(m) m.Code)
                @Html.ComponentTextBoxFor(Function(m) m.Id, clazzInputWrapp:="lesshalf", clazzLabel:="half")
                @Html.ComponentTextBoxFor(Function(m) m.Email, clazzLabel:="half")

                @<div class="password-explain">
                    パスワードは8文字以上を入力してください。
                </div>
                @Html.ComponentPasswordFor(Function(m) m.Password, clazzLabel:="half")
                @Html.ComponentPasswordFor(Function(m) m.ConfirmPassword, clazzLabel:="half")

                @<div Class="flex-center l-buttons-wrapp">
                    @MyFormHelper.CustomSubmit(value:="リセット")
                </div>
            End Using
        </section>
    </div>
</div><!-- /l-page-wrapp -->

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            submitAction.setLoadingAndSubmit();
        });
    </script>
End Section
