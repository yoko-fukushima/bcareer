@ModelType CareerPathPeriodPageViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 3
    ViewBag.CareerPathEvaluationTagActive = 1
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Using Html.CustomBeginForm("Period", "CareerPathEvaluation", method:=FormMethod.Get, id:="careerpath-select-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, clazz:="combobox")
            @Url.ButtonJS("検索", "", clazz:="btn-default mar-l-40")
        </div>
    End Using

    @Html.Partial("CareerPath/_CareerPathTabPartial", Model.CareerPathId)
    @Html.Partial("CareerPath/_CareerPathEvaluationTabPartial", Model.CareerPathId)

<section class="l-contents-wrapp">
    <div class="l-midashi">
        <p>@Model.キャリアパスタイトル</p>
    </div>
    @Using Html.CustomBeginForm("Period", "CareerPathEvaluation")
        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.CareerPathId)

        @<text>
            <div class="e-count-setting e-goals">
                @Html.ComponentDropDownListFor(Function(m) Model.評価回数設定, Model.評価回数一覧, optionlLabel:=Nothing, clazzLabel:="", clazzInputWrapp:="", id:="total-evaluation-count", clazz:="e-goals", label:="")
            </div>
            <div id="table">@Html.Partial("_periodTable", Model)</div>
            <div Class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
                @Url.ButtonJS("設定する", "", id:="save-button", clazz:="mar-l-20 red")
            </div>
        </text>
    End Using
</section>
    @Html.HiddenFor(Function(x) Model.CareerPathId, New With {.id = "init-careerPathId"})
    @Html.HiddenFor(Function(x) Model.目標管理評価回数)
    <input type="hidden" id="init-evaluation-count-value" value="@Model.評価回数設定" />
    <input type="hidden" id="notice-time-val" value="@Model.CareerPathDeadline.NoticeTime" />

</div>
<link rel="stylesheet" type="text/css" href="~/Content/period.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath-evaluation/period.js" charset="UTF-8"></script>
End Section
