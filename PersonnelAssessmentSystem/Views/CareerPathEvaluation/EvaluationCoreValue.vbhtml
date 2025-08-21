@ModelType CareerPathEvaluationPageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 3
    ViewBag.CareerPathEvaluationTagActive = 2
    ViewBag.EvaluationTagActive = 2
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Html.Partial("_MessagePartial")

    @Using Html.CustomBeginForm("EvaluationCoreValue", "CareerPathEvaluation", method:=FormMethod.Get, id:="careerpath-select-form")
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

        @Using Html.CustomBeginForm("EvaluationCoreValue", "CareerPathEvaluation")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.CareerPathId)

            @<text>
                @Html.Partial("_EvaluationTabPartial", Model.CareerPathId)

                <div class="flex-center">
                    @Html.CustomNormalLabelFor(Function(m) m.評価設定.コアバリュー.コアバリュー設定)&emsp;
                    @Html.CustomRadioButtonFor(Function(m) m.評価設定.コアバリュー.コアバリュー設定, G.EVALUATION_TYPE_FIXED, id:="evaluation-fixed", clazz:="evaluation-method")
                    <Label for="evaluation-fixed">固定評価</Label>&emsp;
                    @Html.CustomRadioButtonFor(Function(m) m.評価設定.コアバリュー.コアバリュー設定, G.EVALUATION_TYPE_360, id:="evaluation-360", clazz:="evaluation-method")
                    <Label for="evaluation-360">360度評価</Label>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("設定する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath-evaluation/evaluation-corevalue.js" charset="UTF-8"></script>
End Section

