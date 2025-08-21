@ModelType UserNameViewModel

<div class="l-page-wrapp notoppad">
    <section class="l-page-ttl-wrapp m-red">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><i class="fas fa-sign-in-alt"></i> ログインユーザ名を設定</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white">
        @Html.Partial("Parts/_BreadCrumb")

        <div class="l-page-white">

            @Html.Partial("_MessagePartial")

            <section class="l-slimtable-wrapp">
                @Using Html.CustomBeginForm("UpdateUserName", "Account", id:="submit-form", method:=FormMethod.Post)
                    @Html.AntiForgeryToken()

                    @Html.HiddenFor(Function(m) m.UserSEQ)
                    @Html.ComponentTextBoxFor(Function(m) m.UserName, clazzInputWrapp:="lesshalf", clazzLabel:="half")

                    @<div Class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @MyFormHelper.CustomSubmit(value:="設定する", clazz:="mar-l-20 red", id:="submit-button")
                    </div>
                End Using
            </section>
        </div>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/account/update-username.js" charset="UTF-8"></script>
End Section


