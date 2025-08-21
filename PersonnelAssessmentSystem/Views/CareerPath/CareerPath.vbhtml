@ModelType CareerPathTablePageViewModel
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

            <a href="@Url.Action("CareerPathPrint", "CareerPath", New With {.CareerPathId = Model.キャリアパス.キャリアパスId})" target="_blank">
                <div class="btn-solid">
                    プリントアウト
                </div>
            </a>

            <div class="l-year">
                @Using Html.CustomBeginForm("CareerPath", "CareerPath", method:=FormMethod.Get)
                    @<div class="flex-center">
                        @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:=Nothing, clazz:="")
                        @MyFormHelper.CustomSubmit("検索", clazz:="btn-default")
                    </div>
                End Using
            </div>

            <h4 class="l-year-ttl">
                @(Model.キャリアパスタイトル)
            </h4>
        </section>

        @If Model IsNot Nothing Then
            @Using Html.CustomBeginForm("CreateOrUpdateCareerPathDisplayOrder", "CareerPath", id:="career-path-display-form")
                @Html.AntiForgeryToken()
                @Html.Hidden("careerPathId", Model.CareerPathId)
                @<section class="horizontal_scroll">
                    @Html.Partial("Parts/_CareerPath")
                </section>
            End Using
        Else
            @<section class="flex-center mar-t-40">
                評価が開始されていません。
            </section>
        End If

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>

    </div><!-- /l-page-white-->
</div><!-- /l-page-wrapp-->

<link rel="stylesheet" type="text/css" href="~/Content/display-order.css">
@section Scripts
    <script src="~/Scripts/page/careerpath/career-path-display.js" charset="UTF-8"></script>
End Section

