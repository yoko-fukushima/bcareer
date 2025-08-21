@ModelType LoginViewModel

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-red">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><i class="fas fa-sign-in-alt"></i> ログイン</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white pad">

        <section style="text-align: center;">
            @Html.ValidationSummary
        </section>

        <section class="l-slimtable-wrapp">

            @Using Html.CustomBeginForm("Login", "Account", routeValues:=New With {.ReturnUrl = ViewBag.ReturnUrl})

                @Html.AntiForgeryToken()

                @Html.ComponentTextBoxFor(Function(m) m.UserName, clazzInputWrapp:="lesshalf", clazzLabel:="half")
                @Html.ComponentPasswordFor(Function(m) m.Password, clazzInputWrapp:="lesshalf", clazzLabel:="half")

                @<div Class="form-item_area">
                    <div Class="n1">
                        @Html.ComponentCheckBoxFor(Function(m) m.RememberMe)
                    </div>
                    <div Class="n2">
                        @Html.ActionLink("パスワードを忘れた場合", "ForgotPassword")
                    </div>
                </div>

                @<div Class="flex-center l-buttons-wrapp">
                    @MyFormHelper.CustomSubmit(value:="ログイン")
                </div>
            End Using
        </section>
    </div><!-- /l-page_white -->
</div><!-- /l-page-wrapp -->

@Section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            submitAction.setLoadingAndSubmit();
        });
    </script>
End Section
