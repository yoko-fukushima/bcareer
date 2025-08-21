@ModelType CareerPathGradePageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 3
    ViewBag.CareerPathEvaluationTagActive = 3
    ViewBag.GradeTagActive = 1
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Using Html.CustomBeginForm("GradeCount", "CareerPathEvaluation", method:=FormMethod.Get, id:="careerpath-select-form")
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

        @Using Html.CustomBeginForm("GradeCount", "CareerPathEvaluation")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.CareerPathId)

            @<text>
                @Html.Partial("_GradeTabPartial", Model.CareerPathId)

                <h3 class="evaluation-grade-sub-title">選択評価数</h3>
                @If Model.評価対象.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                    @Html.ComponentDropDownListFor(Function(m) m.グレード設定.目標上期グレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")
                End If

                @Html.ComponentDropDownListFor(Function(m) m.グレード設定.目標下期グレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")

                @If Model.評価対象.コンピテンシー評価フラグ Then
                    @Html.ComponentDropDownListFor(Function(m) m.グレード設定.コンピテンシーグレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")
                End If

                @If Model.評価対象.コアバリュー評価フラグ Then
                    @Html.ComponentDropDownListFor(Function(m) m.グレード設定.コアバリューグレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")
                End If
        
                <h3 class="evaluation-grade-sub-title">最終評価数</h3>
                @Html.ComponentDropDownListFor(Function(m) m.グレード設定.目標評価グレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")

                @If Model.評価対象.コンピテンシー評価フラグ Then
                    @Html.ComponentDropDownListFor(Function(m) m.グレード設定.コンピテンシー評価グレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")
                    @Html.ComponentDropDownListFor(Function(m) m.グレード設定.コンピテンシートータル評価グレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")
                End If

                @If Model.評価対象.コアバリュー評価フラグ Then
                    @Html.ComponentDropDownListFor(Function(m) m.グレード設定.コアバリュー評価グレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")
                End If

                @Html.ComponentDropDownListFor(Function(m) m.グレード設定.総合評価グレード数, Model.グレード数一覧, clazzLabel:="half", clazzInputWrapp:="half")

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
    <script src="~/Scripts/page/careerpath-evaluation/evaluation-grade-count.js" charset="UTF-8"></script>
End Section
