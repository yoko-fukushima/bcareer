@ModelType CareerPathCreatePageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp">

    <section class="l-page-ttl-wrapp m-green">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/sales-performance-up-2332_90325790-41db-4b28-9151-efc88471ce0b_w.svg" />キャリアパス</h5>
            </div>
            <div class="l-page-ttl_img">
                <img src="/img/illust-process.png" />
            </div>
        </div>
    </section>

    <div class="l-page-white">
        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-careerpath-wrapp">
            @Html.Partial("_MessagePartial")

            <div>
                @Using Html.CustomBeginForm("CreateCareerPath", "CareerPath", method:=FormMethod.Post)
                    @Html.AntiForgeryToken
                    @Html.ComponentDropDownListFor(Function(m) m.年度, Model.年度一覧, optionlLabel:=Nothing, clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextBoxFor(Function(m) m.キャリアパス名, clazzInputWrapp:="half", clazzLabel:="half")
                    @<div Class="flex-center l-buttons-wrapp">
                        @Url.ButtonJS("作成", "", id:="save-button", clazz:="mar-r-20 red")
                        @Url.ButtonReturn()
                    </div>
                End Using
            </div>
        </section>
    </div><!-- /l-page-white-->
</div><!-- /l-page-wrapp-->

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath/create-careerpath.js" charset="UTF-8"></script>
End Section


