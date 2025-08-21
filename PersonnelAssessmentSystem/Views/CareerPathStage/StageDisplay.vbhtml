@ModelType CareerPathDisplayPageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 1
    ViewBag.CareerPathStageTagActive = 3
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Using Html.CustomBeginForm("StageDisplay", "CareerPathStage", method:=FormMethod.Get, id:="careerpath-select-form")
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

        @Using Html.CustomBeginForm("StageDisplay", "CareerPathStage")

            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.CareerPathId)

            @<text>
                <div>
                    @Html.ValidationSummary("", New With {.class = "text-danger"})
                    @Html.ComponentTextBoxFor(Function(m) m.表示設定.キャリアパス名, clazzLabel:="half", clazzInputWrapp:="half", clazz:="w100")
                    @Html.ComponentTextBoxFor(Function(m) m.表示設定.拡張タイトル1, clazzLabel:="half", clazzInputWrapp:="half", clazz:="w100")
                    @Html.ComponentTextBoxFor(Function(m) m.表示設定.拡張タイトル2, clazzLabel:="half", clazzInputWrapp:="half", clazz:="w100")
                    @Html.ComponentTextBoxFor(Function(m) m.表示設定.拡張タイトル3, clazzLabel:="half", clazzInputWrapp:="half", clazz:="w100")
                    @Html.ComponentTextBoxFor(Function(m) m.表示設定.拡張タイトル4, clazzLabel:="half", clazzInputWrapp:="half", clazz:="w100")
                    @Html.ComponentTextBoxFor(Function(m) m.表示設定.拡張タイトル5, clazzLabel:="half", clazzInputWrapp:="half", clazz:="w100")

                    <div class="form_stage-setting">
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_ステージ名表示, Function(m) m.表示設定.ステージ名表示, id:="a")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_役割_責任表示, Function(m) m.表示設定.役割_責任表示, id:="b")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_理念共感表示, Function(m) m.表示設定.理念共感表示, id:="c")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_求める成果表示, Function(m) m.表示設定.求める成果表示, id:="d")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_業務表示, Function(m) m.表示設定.業務表示, id:="e")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_想定年齢表示, Function(m) m.表示設定.想定年齢表示, id:="f")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_組織での格付表示, Function(m) m.表示設定.組織での格付表示, id:="g")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_期間表示, Function(m) m.表示設定.期間表示, id:="h")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_プレマネ比表示, Function(m) m.表示設定.プレマネ比表示, id:="i")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_ステージを卒業する状態表示, Function(m) m.表示設定.ステージを卒業する状態表示, id:="j")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_年収レンジ表示, Function(m) m.表示設定.年収レンジ表示, id:="k")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_コンピテンシー表示, Function(m) m.表示設定.コンピテンシー表示, id:="l")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_拡張1表示, Function(m) m.表示設定.拡張1表示, id:="m")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_拡張2表示, Function(m) m.表示設定.拡張2表示, id:="n")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_拡張3表示, Function(m) m.表示設定.拡張3表示, id:="o")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_拡張4表示, Function(m) m.表示設定.拡張4表示, id:="p")
                        @Html.ComponentStageSetButtonBooleanFor(Function(m) m.表示設定.個人_拡張5表示, Function(m) m.表示設定.拡張5表示, id:="q")
                    </div>

                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @Url.ButtonJS("設定する", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath-stage/stage-display.js" charset="UTF-8"></script>
End Section

