@ModelType CareerPathStageCountPageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 1
    ViewBag.CareerPathStageTagActive = 1
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Using Html.CustomBeginForm("StageCount", "CareerPathStage", method:=FormMethod.Get, id:="careerpath-select-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, clazz:="combobox")
            @Url.ButtonJS("検索", "", clazz:="btn-default mar-l-40")
        </div>
    End Using

    @Html.Partial("CareerPath/_CareerPathTabPartial", Model.CareerPathId)
    @Html.Partial("CareerPath/_CareerPathStageTabPartial", Model.CareerPathId)

    <section class="l-contents-wrapp">

        <div class="l-midashi">
            <p>@Model.キャリアパスタイトル</p>
        </div>

        <div class="l-xslimtable-wrapp">
            @Using Html.CustomBeginForm("StageCount", "CareerPathStage")
                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) m.CareerPathId)
                @Html.ComponentDropDownListFor(Function(m) m.ステージ数, Model.ステージ数一覧, clazzLabel:="half", clazzInputWrapp:="half")
            End Using

            <div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
                @Url.ButtonJS("設定する", "", id:="save-button", clazz:="mar-l-20 red")
            </div>
        </div>
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath-stage/stage-count.js" charset="UTF-8"></script>
End Section

