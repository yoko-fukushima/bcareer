@ModelType CorpCompetencyViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.CorpTagActive = 1
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CompetencySetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">コンピテンシーデータベース設定</h6>

    @Html.Partial("Corp/_CorpSettingFormTabPartial")

    <section class="l-contents-wrapp">

        <div Class="l-midashi">
            @If (Model.Year <> 0) Then
                @<p Class="">@(Model.Year)年度 @(Model.EvaluationCount)回目の評価</p>
            Else
                @<p>テンプレートの設定</p>
            End If
        </div>

        @Using Html.CustomBeginForm("CompetencyDetail", "CorpCompetency")

            @Html.AntiForgeryToken()

            @Html.HiddenFor(Function(m) m.Year)
            @Html.HiddenFor(Function(m) m.EvaluationCount)

            @<text>
                @Html.HiddenFor(Function(m) m.code)
                @Html.ComponentTextBoxFor(Function(m) m.コンピテンシー項目名, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentTextAreaFor(Function(m) m.コンピテンシー定義, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                @Html.ComponentTextAreaFor(Function(m) m.理想的な行動1, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                @Html.ComponentTextAreaFor(Function(m) m.理想的な行動2, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                @Html.ComponentTextAreaFor(Function(m) m.理想的な行動3, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                @Html.ComponentTextAreaFor(Function(m) m.理想的な行動4, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                @Html.ComponentTextAreaFor(Function(m) m.理想的な行動5, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </text>
        End Using
    </section>
</div>

<!-- Form -->
@Using Html.CustomBeginForm("DeleteCompetencyDetail", "CorpCompetency", id:="delete-form")
    @Html.AntiForgeryToken()
    @Html.HiddenFor(Function(m) m.Id)
    @Html.HiddenFor(Function(m) m.Year)
    @Html.HiddenFor(Function(m) m.EvaluationCount)
End Using

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/corp-competency/competency-detail.js" charset="UTF-8"></script>
End Section
