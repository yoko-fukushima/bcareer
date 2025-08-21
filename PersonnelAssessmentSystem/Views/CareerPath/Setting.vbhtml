@ModelType CareerPathSettingPageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CorpTagActive = 2
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    <section class="l-contents-wrapp">

        <div style="display: flex; justify-content: center; margin-bottom: 20px;">
            <div>
                設定対象のキャリアパスを選択してください。
                <div class="l-explain">
                    ※ 年度を入力すると年度で絞り込みができます。<br />
                    ※ キャリアパス名を入力するとキャリアパス名で絞り込みができます。
                </div>
            </div>
        </div>

        @Using Html.CustomBeginForm("CareerPathDetail", "CareerPath", method:=FormMethod.Get)
            @<div class="flex-center">
                @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:=Nothing, clazz:="combobox", id:="career-path-dropdown")
            </div>
            @<div Class="l-xslimtable-wrapp">
                <div Class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("設定", "", id:="search-button", clazz:="mar-l-20 red")
                    @Url.ButtonJS("複製", "", id:="copy-career-path-button", clazz:="mar-l-20 grey-dark")
                </div>
            </div>
        End Using
    </section>
</div>

<!-- Form -->
@Using Html.CustomBeginForm("CopyCareerPath", "CareerPath", id:="copy-career-path-form")
    @Html.AntiForgeryToken()
    @Html.Hidden("careerPathId", Model.CareerPathId)
End Using

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath/copy-career-path.js" charset="UTF-8"></script>
End Section
