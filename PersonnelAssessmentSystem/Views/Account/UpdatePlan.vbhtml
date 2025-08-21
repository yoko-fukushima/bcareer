@ModelType PlanViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-orange">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5>契約プランの変更</h5>
            </div>
            <div class="l-page-ttl_img_reg">
                <img src="/img/illust-conpitency.png" />
            </div>
        </div>
    </section>

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp">

        @Html.Partial("_MessagePartial")

        @Using Html.CustomBeginForm("UpdatePlan", "Account", id:="submit-form")
            @Html.AntiForgeryToken()

            @Html.ComponentDropDownListFor(Function(m) m.契約プラン, Model.契約プラン一覧, clazz:="w100")

            @<div Class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
                @MyFormHelper.CustomSubmit(value:="変更依頼をメールで送る", clazz:="mar-l-20 red", id:="submit-button")
            </div>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/account/update-plan.js" charset="UTF-8"></script>
End Section
