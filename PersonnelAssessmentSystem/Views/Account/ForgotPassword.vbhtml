@ModelType ForgotPasswordViewModel

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-red">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/orion_lock-opened.svg" />パスワード変更</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white pad">

        @Html.Partial("_MessagePartial")

        <section class="l-slimtable-wrapp">
            @Using Html.CustomBeginForm("ForgotPassword", "Account")
                @Html.AntiForgeryToken()
                @Html.ComponentTextBoxFor(Function(m) m.Id, clazzInputWrapp:="lesshalf", clazzLabel:="half")
                @Html.ComponentTextBoxFor(Function(m) m.Email, clazzLabel:="half")

                @<div class="flex-center l-buttons-wrapp">
                    @MyFormHelper.CustomSubmit(value:="パスワード変更メールを送信する")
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
