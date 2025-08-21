@ModelType RegistEmailViewModel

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

    @Html.Partial("Parts/_BreadCrumb")

    <div class="l-page-white pad">

        @Html.Partial("_MessagePartial")

        <section class="l-slimtable-wrapp">
            @Using Html.CustomBeginForm("RegistEmail", "Account", FormMethod.Post)
                @Html.AntiForgeryToken()

                @Html.ComponentTextBoxFor(Function(m) m.メールアドレス, clazzLabel:="half")
                @Html.ComponentTextBoxFor(Function(m) m.メールアドレス確認, clazzLabel:="half")

                @<div class="flex-center l-buttons-wrapp">
                    @MyFormHelper.CustomSubmit(value:="送信する")
                </div>
            End Using
        </section>
    </div>
</div><!-- /l-page-wrapp -->
<!-- Form -->

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            submitAction.setLoadingAndSubmit();
        });
    </script>
End Section
